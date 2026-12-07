"""Fichiers que le wiki Fandom de Calamity affichait sans les héberger :

- images du wiki Terraria de Fandom (dépôt partagé « terraria_gamepedia ») : sprites de Terraria (Pearlwood.png,
  Bestiary Snow.png, Frostburn.png...) -> terraria_sprites/ (ignoré par git, comme fandom_sprites/) ;
- redirections de fichiers (File:Wall of Bronze.png -> File:The Wall of Bronze.png) -> fandom_dump_extra/file_redirects.json ;
- images du Fandom dont le nom ne diffère d'une autre que par la casse (Statigel armor.png / Statigel Armor.png) :
  Windows n'en a gardé qu'une dans fandom_sprites/ -> fandom_sprites_case/ (ignoré par git) ;
- images du dépôt commun à tout Fandom (Icon-stub.png du modèle {{Stub}}...) -> fandom_commons_sprites/ (ignoré par git) ;
- images du Fandom dont le nom porte un caractère interdit par Windows (AAMG "Disperse".png) : guillemets remplacés
  par U+FF02 (＂) dans fandom_sprites/, remis par tools/miraheze_export.py ; le CDN ne les sert qu'avec &format=original ;
- pages du Fandom absentes de wiki/ (homonymes à la casse près : Death prevention / Death Prevention, et quelques
  redirections) -> fandom_dump_extra/lost_pages.json.

tools/miraheze_export.py envoie les premiers comme les sprites du Fandom et crée les redirections sur le wiki Miraheze.

    python tools/fetch_shared_files.py            # liste et télécharge (fichiers déjà là : sautés)
    python tools/fetch_shared_files.py --dry-run  # liste seulement
"""
import argparse
import json
import os
import subprocess
import time
import urllib.parse

import requests

API = "https://calamitymod.fandom.com/api.php"
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "terraria_sprites")
SPRITES = os.path.join(ROOT, "fandom_sprites")
CASE_OUT = os.path.join(ROOT, "fandom_sprites_case")
COMMONS_OUT = os.path.join(ROOT, "fandom_commons_sprites")  # dépôt commun à tout Fandom (Icon-stub.png...)
REDIRECTS = os.path.join(ROOT, "fandom_dump_extra", "file_redirects.json")
LOST_PAGES = os.path.join(ROOT, "fandom_dump_extra", "lost_pages.json")
SESSION = requests.Session()
SESSION.headers["User-Agent"] = "CalamityFandom-dump/1.0"


def api(**params):
    params.update(format="json", formatversion="2")
    for attempt in range(6):
        try:
            r = SESSION.get(API, params=params, timeout=60)
            return r.json()
        except Exception:
            time.sleep(3 + 5 * attempt)
    raise RuntimeError(params)


def file_name(title):
    """Nom de fichier local : celui du titre, espaces en tirets bas (comme fandom_sprites/)."""
    return title.split(":", 1)[1].replace(" ", "_")


def lost_pages():
    """Pages du Fandom absentes de wiki/ : surtout des homonymes à la casse près (Death prevention / Death Prevention),
    que Windows a écrasés dans le dump. Wikitexte -> fandom_dump_extra/lost_pages.json ; l'export en fait des redirections."""
    titles, cont = [], {}
    while True:
        d = api(action="query", list="allpages", apnamespace=0, aplimit="max", **cont)
        titles += [p["title"] for p in d["query"]["allpages"]]
        if "continue" not in d:
            break
        cont = d["continue"]
    ours = set(json.load(open(os.path.join(ROOT, "wiki", "index.json"), encoding="utf-8")).values())
    lost = [t for t in titles if t not in ours]
    texts = {}
    for i in range(0, len(lost), 50):
        d = api(action="query", titles="|".join(lost[i:i + 50]), prop="revisions", rvprop="content", rvslots="main")
        for p in d["query"]["pages"]:
            if p.get("revisions"):
                texts[p["title"]] = p["revisions"][0]["slots"]["main"]["content"]
    json.dump(dict(sorted(texts.items())), open(LOST_PAGES, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    print(f"{len(titles)} pages du Fandom, {len(texts)} absentes de wiki/ -> {LOST_PAGES}")


WINDOWS_SAFE = {'"': "＂", "?": "？", "*": "＊", "<": "＜", ">": "＞", "|": "｜", ":": "："}


def unsafe_names():
    """Images du Fandom au nom interdit par Windows -> fandom_sprites/ (caractères remplacés, voir WINDOWS_SAFE)."""
    cont, done = {}, 0
    while True:
        d = api(action="query", list="allimages", aiprop="url", ailimit="max", **cont)
        for img in d["query"]["allimages"]:
            name = img["name"]
            if not any(c in name for c in WINDOWS_SAFE):
                continue
            path = os.path.join(SPRITES, "".join(WINDOWS_SAFE.get(c, c) for c in name))
            if os.path.exists(path):
                continue
            url = img["url"] + ("&" if "?" in img["url"] else "?") + "format=original"  # sinon 403 (guillemets)
            tmp = os.path.join(SPRITES, "_download.tmp")  # curl sous Windows ne sait pas écrire un nom non ANSI
            r = subprocess.run(["curl", "-s", "-f", "-A", SESSION.headers["User-Agent"], "--max-time", "120", "-o", tmp, url])
            if r.returncode == 0 and os.path.exists(tmp) and os.path.getsize(tmp) > 0:
                os.replace(tmp, path)
                done += 1
            else:
                print("  ÉCHEC", name)
                if os.path.exists(tmp):
                    os.remove(tmp)
        if "continue" not in d:
            break
        cont = d["continue"]
    print(done, "images au nom interdit par Windows ->", SPRITES)


def our_references():
    """Noms de fichiers cités par l'export (miraheze/pages.json : [[File:...]], {{item|X}} -> X.png) et images des
    stations des recettes du wiki (WikiData/recipes.json), absents de fandom_sprites/."""
    import re
    out = set()
    path = os.path.join(ROOT, "miraheze", "pages.json")
    if os.path.exists(path):
        for text in json.load(open(path, encoding="utf-8")).values():
            out.update(m.strip() for m in re.findall(r"\[\[\s*(?:File|Image):([^|\]\n{}]+)", text, re.I))
            out.update(m.strip() + ".png" for m in re.findall(r"\{\{\s*(?:item|npc|buff)\s*\|\s*([^|}\n{]+)", text, re.I))
    path = os.path.join(ROOT, "WikiData", "recipes.json")
    if os.path.exists(path):
        for r in json.load(open(path, encoding="utf-8")).get("recipes", []):
            out.update(s.replace(" only", "").strip() + ".png" for s in r.get("stations", []))
    on_disk = {n.lower() for n in os.listdir(SPRITES)} if os.path.isdir(SPRITES) else set()
    return {f[:1].upper() + f[1:] for f in out if f and "." in f and f.replace(" ", "_").lower() not in on_disk}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--dry-run", action="store_true")
    args = ap.parse_args()
    lost_pages()
    if not args.dry_run:
        unsafe_names()

    used, cont = [], {}
    while True:
        d = api(action="query", list="allfileusages", afunique=1, aflimit="max", **cont)
        used += ["File:" + x["title"].split(":", 1)[1] for x in d["query"]["allfileusages"]]
        if "continue" not in d:
            break
        cont = d["continue"]
    print(len(used), "fichiers utilisés sur le Fandom")
    # images que seules nos pages demandent (recettes ajoutées : « Glass Kiln.png »...) : fichiers cités, {{item|X}}, stations
    ours = our_references()
    used = sorted(set(used) | {"File:" + f for f in ours})
    print(len(ours), "fichiers cités par nos pages (miraheze/pages.json, WikiData/recipes.json)")

    shared, redirects, case, commons = {}, {}, {}, {}
    on_disk = set(os.listdir(SPRITES)) if os.path.isdir(SPRITES) else set()  # noms exacts (Windows ignore la casse)
    for i in range(0, len(used), 50):
        chunk = used[i:i + 50]
        d = api(action="query", titles="|".join(chunk), redirects=1, prop="imageinfo", iiprop="url|size")
        q = d["query"]
        for r in q.get("redirects", []):
            redirects[r["from"]] = r["to"]
        for p in q["pages"]:
            if p.get("imagerepository") == "shared" and p.get("imageinfo"):
                info = p["imageinfo"][0]
                shared[p["title"]] = (info["url"], info.get("size", 0))
            elif p.get("imagerepository") not in ("local", "shared", "", None) and p.get("imageinfo"):
                info = p["imageinfo"][0]
                commons[p["title"]] = (info["url"], info.get("size", 0))
            elif p.get("imagerepository") == "local" and p.get("imageinfo") and file_name(p["title"]) not in on_disk \
                    and file_name(p["title"]).lower() in {n.lower() for n in on_disk}:
                info = p["imageinfo"][0]
                case[p["title"]] = (info["url"], info.get("size", 0))
    total = sum(s for _, s in shared.values())
    print(f"{len(shared)} images du wiki Terraria ({total / 1048576:.1f} Mo), {len(redirects)} redirections de fichiers, "
          f"{len(case)} images du Fandom homonymes à la casse près, {len(commons)} du dépôt commun de Fandom")

    os.makedirs(os.path.dirname(REDIRECTS), exist_ok=True)
    json.dump(dict(sorted(redirects.items())), open(REDIRECTS, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    if args.dry_run:
        return
    os.makedirs(OUT, exist_ok=True)
    os.makedirs(CASE_OUT, exist_ok=True)
    os.makedirs(COMMONS_OUT, exist_ok=True)
    done = 0
    jobs = ([(t, u, OUT) for t, (u, _) in sorted(shared.items())]
            + [(t, u, CASE_OUT) for t, (u, _) in sorted(case.items())]
            + [(t, u, COMMONS_OUT) for t, (u, _) in sorted(commons.items())])
    for title, url, folder in jobs:
        path = os.path.join(folder, file_name(title))
        if file_name(title) in set(os.listdir(folder)):
            continue
        # le CDN de Fandom (static.wikia.nocookie.net) répond 403 à requests (empreinte TLS), pas à curl
        for attempt in range(4):
            r = subprocess.run(["curl", "-s", "-f", "-A", SESSION.headers["User-Agent"], "--max-time", "120", "-o", path, url])
            if r.returncode == 0 and os.path.getsize(path) > 0:
                done += 1
                break
            if os.path.exists(path):
                os.remove(path)
            time.sleep(2 + 3 * attempt)
        else:
            print("  ÉCHEC", title, urllib.parse.unquote(url))
        if done and done % 200 == 0:
            print(f"  {done} téléchargées")
    print(done, "téléchargées ->", OUT)


if __name__ == "__main__":
    main()
