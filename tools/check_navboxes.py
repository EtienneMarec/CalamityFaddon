"""Objets du wiki absents des grands encadrés de navigation (`Template:Master Template ...`).

    python tools/check_navboxes.py          # liste, par type d'infobox
    python tools/check_navboxes.py --add f.json   # range des objets : {"Weapons": {"Melee Weapons/Yoyos": ["Star Flare"]}}

Lit `miraheze/pages.json` (relancer `miraheze_export.py` avant). Dans f.json, une rangée se nomme « section/rangée », ou
« rangée » seule si ce titre est unique, ou « section/- » pour une rangée sans titre ; l'objet est inséré par ordre alphabétique."""
import argparse
import collections
import json
import os
import re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
BOXES = ["Weapons", "Equipables", "Consumables", "Tiles", "Tools", "Characters"]
SEP = "{{•}}"


def title(text):
    text = text.split("#")[0].replace("_", " ").strip().lstrip(":")
    return text[:1].upper() + text[1:]


def template_path(box):
    return os.path.join(ROOT, "wiki", "Template", f"Template_Master Template {box}.txt")


def read(path):
    with open(path, encoding="utf-8", newline="") as f:
        return f.read()


def load():
    """({titre: infobox}, objets cités par les encadrés)."""
    with open(os.path.join(ROOT, "miraheze", "pages.json"), encoding="utf-8") as f:
        pages = json.load(f)
    redirects = {t: title(m.group(1)) for t, x in pages.items() if (m := re.match(r"\s*#redirect\s*:?\s*\[\[:?([^\]|]+)", x, re.I))}
    listed = set()
    for box in BOXES:
        for name in re.findall(r"\[\[([^\]|\n{}]+)|\{\{\s*(?:trl|tr|item)\s*\|\s*([^|}\n]+)", read(template_path(box))):
            name = title(name[0] or name[1])
            listed.add(redirects.get(name, name))
    items = {}
    for t, x in pages.items():
        m = re.search(r"\{\{\s*item infobox(.*?)\n\}\}", x, re.S | re.I)
        if m and t not in redirects and ":" not in t.split(" ")[0] and "/" not in t:
            items[t] = {k.lower(): v.strip() for k, v in re.findall(r"\|\s*(\w+)\s*=\s*([^\n]*)", m.group(1))}
            items[t]["historical"] = bool(re.search(r"\{\{\s*historical content", x, re.I))
    return items, listed, pages


def rows(text):
    """[(section, rangée, début du contenu, fin du contenu)] : le contenu est la cellule qui suit le titre de la rangée."""
    found, section = [], ""
    for m in re.finditer(r"^!(.*)$|^\|-[^\n]*\n\s*(?=\|(?![-}]))", text, re.M):
        if m.group(1) is None:
            cell = re.compile(r"\|(?:\s*(?:style|class|colspan|rowspan)=\"?[^|\n]*\|)?").match(text, m.end())
            end = re.compile(r"\n\s*(?:\|-|\|\}|!)").search(text, cell.end())
            if SEP in text[cell.end():end.start() if end else len(text)]:
                found.append((section, "-", cell.end(), end.start() if end else len(text)))
            continue
        name = re.sub(r"\{\{trl\|(?:[^|}]*\|)?([^|}]*)\}\}", r"\1", m.group(1).split("|", 1)[-1] if "style=" in m.group(1) else m.group(1))
        name = re.sub(r"\[\[(?:[^\]|]*\|)?([^\]]*)\]\]", r"\1", name).strip()
        cell = re.compile(r"\s*\|(?!-|\})(?:\s*(?:style|class|colspan|rowspan)=\"?[^|\n]*\|)?").match(text, m.end())
        if not cell:
            section = name
            continue
        end = re.compile(r"\n\s*(?:\|-|\|\}|!)").search(text, cell.end())
        found.append((section, name, cell.end(), end.start() if end else len(text)))
    return found


def entry_name(entry):
    m = re.search(r"\{\{\s*(?:trl|item)\s*\|\s*([^|}]+)|\[\[([^\]|]+)", entry)
    return (m.group(1) or m.group(2)).strip().lower() if m else ""


def add(plan):
    for box, wanted in plan.items():
        path = template_path(box)
        for row, names in wanted.items():
            section, _, name = row.rpartition("/")
            for item in names:
                text = read(path)
                match = [r for r in rows(text) if r[1] == name and (not section or r[0] == section)]
                if len(match) != 1:
                    raise SystemExit(f"{box} : {len(match)} rangée(s) « {row} »")
                start, end = match[0][2:]
                entries = text[start:end].split(SEP)
                if any(entry_name(e) == item.lower() for e in entries):
                    continue
                new = "{{trl|" + item + "}}"
                at = next((i for i, e in enumerate(entries) if entry_name(e) > item.lower()), len(entries))
                if at == 0:
                    lead = entries[0][:len(entries[0]) - len(entries[0].lstrip())]
                    entries[0] = entries[0].lstrip()
                    new = lead + new
                elif at == len(entries):
                    tail = entries[-1][len(entries[-1].rstrip()):]
                    entries[-1] = entries[-1].rstrip()
                    new += tail
                entries.insert(at, new)
                with open(path, "w", encoding="utf-8", newline="") as f:
                    f.write(text[:start] + SEP.join(entries) + text[end:])


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--add", help="fichier JSON des objets à ranger")
    ap.add_argument("--rows", action="store_true", help="liste les rangées de chaque encadré")
    args = ap.parse_args()
    if args.rows:
        for box in BOXES:
            print(box, "|", " ; ".join(f"{s}/{r}" for s, r, _, _ in rows(read(template_path(box)))))
        return
    if args.add:
        with open(args.add, encoding="utf-8") as f:
            add(json.load(f))
    items, listed, _ = load()
    missing = collections.defaultdict(list)
    for t, info in items.items():
        if t not in listed and not info["historical"]:
            missing[info.get("type", "sans type")].append(t)
    for kind, names in sorted(missing.items(), key=lambda a: -len(a[1])):
        print(f"{kind} ({len(names)}) : {', '.join(names[:40])}")
    print(f"{sum(map(len, missing.values()))} objets absents de tous les encadrés")


if __name__ == "__main__":
    main()
