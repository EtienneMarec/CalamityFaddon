"""Compare les debuffs des infobox de wiki/ à ceux que le jeu inflige vraiment -> reports/debuffs.md.

Les debuffs du jeu viennent de l'auto-test, qui tire avec chaque arme et touche chaque ennemi (Common/Debug/DebuffDump.cs ->
data/ingame_debuffs_<mode>.json) : lancer d'abord `python tools/selftest.py --mode all --debuffs`.
Un debuff absent du relevé n'est pas toujours une erreur : effet de critique, de clic droit chargé, de projectile d'un ennemi...

Usage : python tools/check_debuffs.py [FullFandom|CalamityPlus]
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, norm, pick_mode  # noqa: E402

MODES = {"FullFandom": "fandom", "CalamityPlus": "plus"}
SECONDS = re.compile(r"(\d+(?:\.\d+)?)(?:\s*(?:-|to|,|or|/)\s*(?:or\s*)?(\d+(?:\.\d+)?))*\s*(second|minute|frame|tick)", re.I)
# Pages dont le titre diffère du nom affiché en jeu
SAME = {"venom": "acidvenom", "nightwither": "moonburnt", "astralinfectiondebuff": "astralinfection", "ichordebuff": "ichor", "slimedebuff": "slime", "wetdebuff": "wet"}


def key(name):
    name = norm(re.sub(r"\[\[(?:[^|\]]*\|)?([^\]]*)\]\]", r"\1", name))
    return SAME.get(name, name[:-6] if name.endswith("debuff") else name)


def durations(raw):
    """Toutes les durées citées, en images."""
    out = []
    for part in re.split(r"<br\s*/?>", raw or ""):
        for m in SECONDS.finditer(part):
            unit = {"s": 60, "m": 3600, "f": 1, "t": 1}[m.group(3)[0].lower()]
            out += [float(n) * unit for n in re.findall(r"\d+(?:\.\d+)?", m.group(0))]
    return out


def page_debuffs(fields, mode):
    out = {}
    for name, value in fields.items():
        m = re.fullmatch(r"debuff(\d*)", name)
        value = (pick_mode(value, mode) or "").strip() if m else ""
        if value:
            raw = pick_mode(fields.get("debuffduration" + m.group(1)) or "", mode) or ""
            out[key(value)] = (value, raw, durations(raw))
    return out


def main():
    pages = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    by_class, by_name = {}, {}
    for title, p in pages.items():
        classes = [c["class"] for c in p.get("calamity") or []]
        if p.get("fields") and p.get("infobox") in ("item infobox", "npc infobox"):
            if len(classes) == 1:
                by_class.setdefault(classes[0], (title, p))
            by_name.setdefault(norm(p.get("title") or title), (title, p))
    lines = ["# Debuffs : pages contre jeu", "", "Généré par `tools/check_debuffs.py`.", ""]
    for mode in [m for m in sys.argv[1:] if m in MODES] or MODES:
        path = os.path.join(ROOT, "data", f"ingame_debuffs_{mode}.json")
        if not os.path.exists(path):
            print(f"{mode} : pas de relevé (selftest.py --debuffs)")
            continue
        game = json.load(open(path, encoding="utf-8"))
        known, groups = {}, {"absent": [], "durée": [], "en plus": [], "arme sans effet au test": []}
        for kind in ("items", "npcs"):
            for it in game[kind]:
                found = by_class.get(it["cls"]) if it["mod"] == "CalamityMod" else by_name.get(norm(it.get("name") or ""))
                if not found:
                    continue
                title, page = found
                seen, names = {}, {}
                for r in it.get("results") or [it]:
                    for source in ("onNPC", "onPlayer"):
                        for name, time in (r.get(source) or {}).items():
                            name = game["names"].get(name, name)
                            k = key(name)
                            names[k] = name
                            seen.setdefault(k, set()).add(time)
                wanted = page_debuffs(page["fields"], MODES[mode])
                known[title] = 1
                who = f"{title} [{it['cls']}]" + ("" if kind == "items" else " (contact)")
                for k, (name, raw, times) in wanted.items():
                    if k not in seen and kind == "items" and max(r["dealt"] for r in it["results"]) <= 0:
                        groups["arme sans effet au test"].append(f"{who} : {name} {raw}".rstrip())
                    elif k not in seen:
                        groups["absent"].append(f"{who} : {name} {raw}".rstrip())
                    elif times and not any(abs(a - b) <= 1 for a in seen[k] for b in times):
                        groups["durée"].append(f"{who} : {name} page {raw}, jeu {'/'.join(f'{t / 60:g}' for t in sorted(seen[k]))} s")
                extra = [f"{names[k]} {max(seen[k]) / 60:g} s" for k in seen if k not in wanted]
                if extra:
                    groups["en plus"].append(f"{who} : {', '.join(extra)}")
        print(f"{mode} : {len(known)} pages ; " + ", ".join(f"{len(v)} {k}" for k, v in groups.items()))
        for k, v in groups.items():
            lines += [f"## {mode} : {k} ({len(v)})", ""] + ["- " + x for x in sorted(v)] + [""]
    with open(os.path.join(ROOT, "reports", "debuffs.md"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines))


if __name__ == "__main__":
    main()
