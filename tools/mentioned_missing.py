"""Objets cités par des pages du wiki mais sans page à eux -> reports/mentioned_missing.md.

Règle du 03/12 : un objet dont parlent d'autres pages sans avoir de page reçoit une page dans wiki/ et un objet, en
Calamity++ seulement. Cet outil liste les candidats : liens [[...]] et {{item|...}} vers une page absente de wiki/Main,
ingrédients et résultats des registres de recettes sans page, avec le nombre de pages qui les citent et un extrait.
Le tri (objet ou simple notion, objet de Terraria...) se fait à la main.
"""
import os
import re
import sys
from collections import defaultdict

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, file_to_title, norm  # noqa: E402

MAIN = os.path.join(ROOT, "wiki", "Main")
LINK = re.compile(r"\[\[([^\]\|#:]+)(?:#[^\]\|]*)?(?:\|[^\]]*)?\]\]")
ITEM = re.compile(r"\{\{\s*item\s*\|([^}\|]+)", re.I)
REGISTER_LINE = re.compile(r"^\|\s*(?:result\s*=\s*)?([^|=\n]+?)\s*\|", re.M)
# butin des infobox de PNJ : « | Objet|quantité|chance » (08/12 : les objets « Egbert » des Inventors n'étaient pas lus)
DROP_LINE = re.compile(r"^\|\s*([^|={}\[\]\n]+?)\s*\|[^|\n]*\|", re.M)
NPC_INFOBOX = re.compile(r"\{\{\s*npc infobox(.*?)^\}\}", re.I | re.S | re.M)


def main():
    known = set()
    texts = {}
    for f in os.listdir(MAIN):
        if not f.endswith(".txt"):
            continue
        stem = f[:-4]
        known.add(norm(stem))
        known.add(norm(file_to_title(stem)))
        texts[stem] = open(os.path.join(MAIN, f), encoding="utf-8", errors="replace").read()
    for sub in ("Template", "Guide", "Category"):
        d = os.path.join(ROOT, "wiki", sub)
        if os.path.isdir(d):
            known.update(norm(f[:-4]) for f in os.listdir(d))

    cited = defaultdict(set)
    snippets = {}
    for stem, text in texts.items():
        if text.lstrip().lower().startswith("#redirect"):
            continue
        title = file_to_title(stem)
        # Pages de versions (« 1.4.2.102 ») : objets retirés depuis longtemps, cités dans les journaux de modifications
        if re.match(r"^\d+\.\d", title):
            continue
        is_register = stem.startswith("Recipes_")
        names = [m.group(1) for m in LINK.finditer(text)] + [m.group(1) for m in ITEM.finditer(text)]
        for box in NPC_INFOBOX.finditer(text):
            names += [m.group(1) for m in DROP_LINE.finditer(box.group(1))
                      if m.group(1).strip().lower() not in ("group", "custom")]
        if is_register:
            names += [m.group(1) for m in REGISTER_LINE.finditer(text) if not m.group(1).strip().startswith(("station", "{{"))]
        for raw in names:
            name = raw.strip().replace("_", " ")
            if not name or "=" in name or not name[0].isupper() or re.fullmatch(r"[A-Z][a-z]+(?:[A-Z][a-z0-9]+)+", name) or len(name) > 60 or norm(name) in known or name.lower().startswith(("file", "image", "category", "w:", "wikipedia", "tgc")):
                continue
            key = norm(name)
            if not key or key.isdigit():
                continue
            cited[name].add(file_to_title(stem))
            if name not in snippets and not is_register:
                i = text.find(raw)
                snippets[name] = re.sub(r"\s+", " ", text[max(0, i - 120):i + 120])

    rows = sorted(cited.items(), key=lambda kv: (-len(kv[1]), kv[0].lower()))
    out = ["# Objets cités sans page (`tools/mentioned_missing.py`)", "",
           f"{len(rows)} noms cités par des pages sans avoir de page dans `wiki/Main/`. Liste brute : beaucoup sont des "
           "notions, des objets de Terraria ou des fautes de frappe. Règle du 03/12 : un **objet** cité reçoit une page "
           "et un objet en Calamity++ seulement.", ""]
    for name, pages in rows:
        out.append(f"- **{name}** ({len(pages)}) : {', '.join(sorted(pages)[:6])}{' ...' if len(pages) > 6 else ''}")
        if name in snippets:
            out.append(f"  > …{snippets[name]}…")
    path = os.path.join(ROOT, "reports", "mentioned_missing.md")
    open(path, "w", encoding="utf-8").write("\n".join(out) + "\n")
    print(f"{len(rows)} noms -> {path}")


if __name__ == "__main__":
    main()
