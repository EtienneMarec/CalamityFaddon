"""Compare les infobox de wiki/ aux vraies valeurs du jeu, dans chaque mode -> reports/infoboxes.md.

Les valeurs du jeu viennent de l'auto-test (Common/Debug/ContentDump.cs -> data/ingame_<mode>.json) : lancer d'abord
`python tools/selftest.py --mode all`, et `python tools/wiki_index.py` si des pages ont changé.
Seules les valeurs nettes sont comparées ; une page sans objet ou PNJ du même nom en jeu est ignorée.

Usage : python tools/check_infoboxes.py [--mod]   (--mod : seulement les objets et PNJ de ce mod)
"""
import collections
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, norm, pick_mode  # noqa: E402
from gen_stats import DV, clean, number, sell_copper  # noqa: E402

MODES = {"fandom": "FullFandom", "plus": "CalamityPlus"}
ITEM = {"damage": "damage", "use": "use", "knockback": "knockback", "critical": "crit", "velocity": "velocity",
        "mana": "mana", "defense": "defense", "rare": "rare", "pick": "pick", "axe": "axe", "hammer": "hammer"}
# Sans intérêt pour un objet qui ne frappe pas (bloc posable, potion...)
COMBAT = {"damage", "use", "knockback", "critical", "velocity", "mana"}


def levels(raw):
    """Valeurs par difficulté (normal, expert, revengeance, death), ou [] si l'une d'elles n'est pas nette."""
    v = clean(raw)
    m = DV.match(v)
    parts = m.group(1).split("|") if m else [v]
    out = [number(p.strip()) for p in parts]
    return [] if None in out else out[:4]


def same(a, b, tolerance=0.0):
    return abs(a - b) <= max(0.011, tolerance)


def compare_item(f, it):
    combat = it["damage"] > 0 or (f.get("type") or "").strip().lower() in ("weapon", "tool")
    for field, key in ITEM.items():
        w = number(f.get(field))
        if w is None or (field in COMBAT and not combat):
            continue
        g = it[key]
        if field == "use" and same(w, g + it["reuseDelay"]):
            continue  # rafale : le délai avant la suivante compte dans « use »
        if field == "critical":
            if it["type"] and "Summon" in it["type"] or w == 0 and g in (4, 6):
                continue  # 4 % de base affichés par le jeu, sans effet sur une arme sans classe
            if any((f.get(k) or "").strip().lower() == "bomb" for k in ("element1", "element2", "element3", "element4")):
                w *= 1.5  # élément Bomb : critiques x 1,5
        if field == "damage" and 0 < w < 1:
            w = 1
        if not same(w, g):
            yield field, w, g
    copper = sell_copper(f.get("sell"))
    if copper is not None and not same(copper, it["value"] // 5, 1):
        yield "sell", copper, it["value"] // 5


def compare_npc(f, n):
    for field in ("life", "damage"):
        for level, (w, g) in enumerate(zip(levels(f.get(field)), n[field])):
            if not same(w, g, w * 0.01):
                yield field + ("", " (expert)", " (revengeance)", " (death)")[level], w, g
    w = number(f.get("defense"))
    if w is not None and not same(w, n["defense"]):
        yield "defense", w, n["defense"]


def load_known():
    """tools/infobox_known.json : raison -> [« champ:Classe »] (« * » = tous), écarts voulus ou expliqués, hors du rapport."""
    data = json.load(open(os.path.join(ROOT, "tools", "infobox_known.json"), encoding="utf-8"))
    return {entry for entries in data.values() for entry in entries}


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    only_mod = "--mod" in sys.argv
    found = collections.defaultdict(dict)  # (mod, titre, classe, champ) -> mode -> (wiki, jeu)
    compared = set()
    for mode, name in MODES.items():
        path = os.path.join(ROOT, "data", f"ingame_{name}.json")
        if not os.path.exists(path):
            sys.exit(f"{path} absent : lancer python tools/selftest.py --mode all")
        game = json.load(open(path, encoding="utf-8"))
        by_name = {}
        for kind in ("items", "npcs"):
            table = by_name[kind] = collections.defaultdict(list)
            for e in game[kind]:
                if not e.get("hidden"):  # remplacé par un autre objet dans ce mode
                    table[norm(e["name"])].append(e)
        for page in index.values():
            if not page.get("fields"):
                continue
            box = page.get("infobox", "")
            kind = "items" if box.startswith("item") else "npcs" if box.startswith("npc") else None
            if not kind:
                continue
            f = {k: pick_mode(v, mode) for k, v in page["fields"].items()}
            entries = by_name[kind].get(norm(page["title"]), [])
            own = [e for e in entries if e["mod"] == "CalamityFandom"]
            for e in own or ([] if only_mod else entries):
                compared.add((e["mod"], page["title"]))
                for field, w, g in (compare_item if kind == "items" else compare_npc)(f, e):
                    found[e["mod"], page["title"], e["cls"], field][mode] = (w, g)

    known = load_known()
    explained = [k for k in found if {f"{fld}:{cls}" for fld in (re.sub(r" \(.*", "", k[3]), "*") for cls in (k[2], "*")} & known]
    for k in explained:
        del found[k]
    lines = ["# Infobox du wiki et valeurs du jeu", "",
             "_Généré par `tools/check_infoboxes.py`._ Une ligne par valeur qui diffère : wiki → jeu. "
             f"{len(explained)} écarts expliqués dans `tools/infobox_known.json` ne sont pas listés.", ""]
    for mod, title in (("CalamityFandom", "Objets et PNJ du mod"), ("CalamityMod", "Objets et PNJ de Calamity")):
        rows = sorted(k for k in found if k[0] == mod)
        total = sum(1 for m, _ in compared if m == mod)
        lines += [f"## {title} : {len({r[1] for r in rows})} pages avec un écart sur {total} comparées", "",
                  "| Page | Classe | Champ | Full Fandom | Calamity++ |", "|---|---|---|---|---|"]
        for k in rows:
            cell = [("{:g} → {:g}".format(*found[k][m]) if m in found[k] else "ok") for m in MODES]
            lines.append(f"| {k[1]} | {k[2]} | {k[3]} | {cell[0]} | {cell[1]} |")
        lines.append("")
        by_field = collections.Counter(re.sub(r" \(.*", "", k[3]) for k in rows)
        print(f"{title} : {len(rows)} écarts sur {len({r[1] for r in rows})} pages (de {total}) ; {dict(by_field)}")
    with open(os.path.join(ROOT, "reports", "infoboxes.md"), "w", encoding="utf-8", newline="\n") as out:
        out.write("\n".join(lines))


if __name__ == "__main__":
    main()
