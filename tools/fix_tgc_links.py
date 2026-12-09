"""Liens et redirections vers le wiki de Terraria (tgc:) dont la casse ne correspond à aucune page -> corrigés dans wiki/.

Le Fandom (insensible à la casse pour ses redirections inter-wikis) écrit souvent [[tgc:Nebula Armor]] alors que la page
de terraria.wiki.gg s'appelle « Nebula armor » : le lien mène à une page vide (retour du 09/12). Cet outil :
  1. relève toutes les cibles tgc: de wiki/ (redirections et liens) ;
  2. demande à l'API de terraria.wiki.gg lesquelles existent (cache : data/tgc_titles.json, `--refresh` pour le refaire) ;
  3. pour une cible absente, essaie la casse « phrase » (« Nebula armor ») puis la recherche de titres du wiki
     (insensible à la casse) et garde un titre identique à la casse près ;
  4. réécrit la cible dans les fichiers de wiki/ (`--dry-run` : liste seulement). Les cibles introuvables sont listées.
"""
import json
import os
import re
import sys
import time
import urllib.parse
import urllib.request

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT  # noqa: E402

API = "https://terraria.wiki.gg/api.php"
WIKI = os.path.join(ROOT, "wiki")
CACHE = os.path.join(ROOT, "data", "tgc_titles.json")
# Cibles sans page sur terraria.wiki.gg, corrigées à la main (fautes de frappe du Fandom, anciens noms ; 09/12)
MANUAL = {
    "Hermes Boot": "Hermes Boots",
    "Red Admrial Butterfly": "Red Admiral Butterfly",
    "Magic Regeneration Potion": "Mana Regeneration Potion",
    "Underground Mushroom": "Glowing Mushroom biome",
    "Scutlix Rider": "Scutlix Gunner",
    "Slowness": "Slow",
    "Giga Zapper": "Gigazapper",
    "Night%27s Edge": "Night's Edge",
    "Coverings": "Accessories",
}
# « Lunar Hamaxe » : chaque page de hamaxe lunaire renvoie à sa propre page (Nebula Hamaxe...)
PER_PAGE = {"Lunar Hamaxe"}
TGC = re.compile(r"\[\[(\s*tgc\s*:\s*)([^\]|#\n]+?)(\s*)(?=[\]|#])", re.I)


def api(**params):
    params.update(format="json", formatversion="2")
    req = urllib.request.Request(API + "?" + urllib.parse.urlencode(params), headers={"User-Agent": "CalamityFandom-links/1.0"})
    for attempt in range(4):
        try:
            return json.load(urllib.request.urlopen(req, timeout=60))
        except Exception:
            if attempt == 3:
                raise
            time.sleep(3)


def norm(title):
    t = title.replace("_", " ").strip()
    return t[:1].upper() + t[1:]


def wiki_files():
    for sub, _, files in os.walk(WIKI):
        for f in files:
            if f.endswith(".txt"):
                yield os.path.join(sub, f)


def existing(titles, cache):
    """Remplit cache[titre] = True/False (page ou redirection présente sur terraria.wiki.gg)."""
    todo = [t for t in titles if t not in cache]
    for i in range(0, len(todo), 50):
        batch = todo[i:i + 50]
        data = api(action="query", titles="|".join(batch))
        q = data.get("query", {})
        back = {n["to"]: n["from"] for n in q.get("normalized", [])}
        for page in q.get("pages", []):
            title = back.get(page["title"], page["title"])
            cache[title] = not page.get("missing", False) and not page.get("invalid", False)
        for t in batch:
            cache.setdefault(t, False)
        time.sleep(0.3)
        print(f"  {min(i + 50, len(todo))}/{len(todo)}", file=sys.stderr)


def main():
    dry = "--dry-run" in sys.argv
    cache = {}
    if os.path.exists(CACHE) and "--refresh" not in sys.argv:
        cache = json.load(open(CACHE, encoding="utf-8"))
    targets = set()
    for path in wiki_files():
        text = open(path, encoding="utf-8").read()
        targets.update(norm(m.group(2)) for m in TGC.finditer(text) if m.group(2).strip())
    print(f"{len(targets)} cibles tgc:")
    existing(sorted(targets), cache)
    fixes, unknown = {}, []
    for t in sorted(x for x in targets if not cache.get(x)):
        if t in MANUAL or t in PER_PAGE:
            if t in MANUAL:
                fixes[t] = MANUAL[t]
            continue
        candidates = [t[:1] + t[1:].lower()]
        existing(candidates, cache)
        found = next((c for c in candidates if cache.get(c)), None)
        if not found:
            # Recherche de titres (insensible à la casse) : un résultat identique à la casse près
            res = api(action="opensearch", search=t, limit=10, namespace=0)
            found = next((r for r in (res[1] if len(res) > 1 else []) if r.lower() == t.lower()), None)
            time.sleep(0.3)
        if found and found != t:
            fixes[t] = found
        elif not found:
            unknown.append(t)
    json.dump(cache, open(CACHE, "w", encoding="utf-8"), ensure_ascii=False, indent=0, sort_keys=True)
    print(f"{len(fixes)} cibles à corriger, {len(unknown)} introuvables")
    for a, b in sorted(fixes.items()):
        print(f"  {a} -> {b}")
    changed = 0
    for path in wiki_files():
        raw = open(path, encoding="utf-8", newline="").read()

        page = os.path.basename(path)[:-4]

        def repl(m):
            t = norm(m.group(2))
            if t in PER_PAGE and page.endswith("Hamaxe"):
                return "[[" + m.group(1) + page + m.group(3)
            return "[[" + m.group(1) + fixes[t] + m.group(3) if t in fixes else m.group(0)

        new = TGC.sub(repl, raw)
        if new != raw:
            changed += 1
            if not dry:
                open(path, "w", encoding="utf-8", newline="").write(new)
    print(f"{changed} fichiers {'à modifier' if dry else 'modifiés'}")
    if unknown:
        print("Introuvables sur terraria.wiki.gg :")
        for t in unknown:
            print("  " + t)


if __name__ == "__main__":
    main()
