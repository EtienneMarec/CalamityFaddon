"""Types des armes de Spy (boomerangs, javelots...) d'après les catégories de leur page -> WikiData/spy_types.json.

Lu par Common/Legacy/FullFandomSmallItems.cs : la Shadow Potion donne un bonus et un projectile par type d'arme.

Usage : python tools/gen_spy_types.py   (après wiki_index.py)
"""
import json
import os
import re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TYPES = ["Boomerangs", "Javelins", "Bombs", "Spiky balls", "Daggers"]


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    names = {t: [] for t in TYPES}
    for page in index.values():
        if not re.search(r"spy|rogue", str(page.get("fields", {}).get("damagetype", "")), re.I):
            continue
        kind = next((t for t in TYPES if t.lower() in (c.lower() for c in page.get("categories") or [])), None)
        if kind:
            names[kind].append(page["title"])
    path = os.path.join(ROOT, "WikiData", "spy_types.json")
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        json.dump({t: sorted(n) for t, n in names.items()}, f, ensure_ascii=False, indent=1)
        f.write("\n")
    print(", ".join(f"{len(n)} {t}" for t, n in names.items()), "-> WikiData/spy_types.json")


if __name__ == "__main__":
    main()
