"""Noms anglais des objets, PNJ et buffs de Terraria, lus dans tModLoader.dll -> data/vanilla_names.json.

Usage : python tools/vanilla_names.py [chemin de tModLoader.dll]
Sert à reconnaître les pages du wiki qui décrivent du contenu de Terraria (tools/miraheze_export.py).
"""
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DLL = r"C:\Program Files (x86)\Steam\steamapps\common\tModLoader\tModLoader.dll"


def block(data, start):
    """Objet JSON plat qui commence à `start` (l'accolade ouvrante)."""
    end = data.index(b"\n\t}", start)
    text = data[start:end].decode("utf-8")
    # Pas json.loads : virgules finales et commentaires dans les fichiers de Terraria
    return dict(re.findall(r'^\t\t"([^"]+)":\s*"((?:[^"\\]|\\.)*)"', text, re.M))


def main():
    data = open(sys.argv[1] if len(sys.argv) > 1 else DLL, "rb").read()
    out = {}
    for key, probe in (("ItemName", b'"IronPickaxe": "Iron Pickaxe"'), ("NPCName", b'"BlueSlime": "Blue Slime"'),
                       ("BuffName", b'"ObsidianSkin": "Obsidian Skin"')):
        for m in re.finditer(re.escape(f'"{key}": '.encode()) + rb"\{", data):
            start = m.end() - 1
            end = data.index(b"\n\t}", start)
            if probe in data[start:end]:
                out[key] = sorted(set(block(data, start).values()))
                break
        else:
            sys.exit(f"{key} introuvable")
    path = os.path.join(ROOT, "data", "vanilla_names.json")
    json.dump(out, open(path, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    print({k: len(v) for k, v in out.items()}, "->", os.path.relpath(path, ROOT))


if __name__ == "__main__":
    main()
