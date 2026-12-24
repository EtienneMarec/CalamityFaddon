"""Autres champs des infobox (attaque automatique, buff et durée, yoyos, pioche requise, cannes, appâts, immunités, DR)
comparés aux valeurs du jeu, dans chaque mode -> reports/fields.md.

Complète check_infoboxes.py (dégâts, vie, prix...). Mêmes sources : `python tools/selftest.py --mode all`, puis
`python tools/wiki_index.py` si des pages ont changé.

Usage : python tools/check_fields.py
"""
import collections
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, norm, pick_mode  # noqa: E402
from gen_stats import clean, number, sell_copper  # noqa: E402

MODES = {"fandom": "FullFandom", "plus": "CalamityPlus"}
NUMBERS = {"stack": "stack", "pickreq": "minPick", "reach": "reach", "bait": "bait", "fish": "fish", "hheal": "heal", "mheal": "healMana", "research": "research"}
UNITS = {"second": 60, "sec": 60, "minute": 3600, "min": 3600, "hour": 216000}


def text(raw):
    v = re.sub(r"\[\[(?:[^\]|]*\|)?([^\]]*)\]\]", r"\1", str(raw or ""))
    return re.sub(r"\s*\((?:buff|debuff)\)", "", re.sub(r"<[^>]+>.*", "", v)).strip().rstrip("!").strip()


def frames(raw):
    m = re.fullmatch(r"([\d.]+)\s*(second|sec|minute|min|hour)s?", text(raw).lower())
    return float(m.group(1)) * UNITS[m.group(2)] if m else None


def yes(raw):
    return {"yes": True, "true": True, "no": False, "false": False}.get(text(raw).lower())


def coins(raw):
    """Argent en cuivre : {{value|platine|or|argent|cuivre}}, {{gc|20}}, {{sc|2}}{{cc|50}} ; première valeur d'un {{dv}} (mode normal)."""
    raw = re.sub(r"^\{\{(?:dv|expert|revengeance)\|([^{}|]*(?:\{\{[^{}]*\}\})?)\|.*$", r"\1", clean(raw or "").strip())
    parts = re.findall(r"\{\{([pgsc])c\|([\d.]+)\}\}", raw.lower())
    if parts:
        return round(sum(float(n) * {"p": 1e6, "g": 1e4, "s": 100, "c": 1}[k] for k, n in parts))
    return sell_copper(raw)


CLASSES = {"spy": "Rogue", "rogue": "Rogue", "melee": "Melee", "ranged": "Ranged", "magic": "Magic", "summon": "Summon", "true melee": "Melee"}


def compare_item(f, it):
    kind = CLASSES.get(text(f.get("damagetype")).lower())
    if it["damage"] > 0 and kind and kind not in it["type"]:
        yield "damagetype", kind, it["type"]
    w = number(f.get("toolspeed"))
    if w and (it["pick"] or it["axe"] or it["hammer"]) and w != it["useTime"]:
        yield "toolspeed", w, it["useTime"]
    for field, key in NUMBERS.items():
        w = number(f.get(field))
        if w is not None and abs(w - it[key]) > 0.06:
            yield field, w, it[key]
    # Une arme maintenue (channel) continue seule tant que le bouton est enfoncé
    if it["damage"] > 0 and not it["channel"] and yes(f.get("auto")) not in (None, it["auto"]):
        yield "auto", yes(f.get("auto")), it["auto"]
    if yes(f.get("consumable")) not in (None, it["consumable"]):
        yield "consumable", yes(f.get("consumable")), it["consumable"]
    if yes(f.get("placeable")) not in (None, it["place"]):
        yield "placeable", yes(f.get("placeable")), it["place"]
    if it["buffTime"] > 1 and it["buff"]:
        w = frames(f.get("duration"))
        if w is not None and abs(w - it["buffTime"]) > 1:
            yield "duration", f"{w / 60:g} s", f"{it['buffTime'] / 60:g} s"
        if f.get("buff") and norm(text(f["buff"])) != norm(text(it["buff"])):
            yield "buff", text(f["buff"]), it["buff"]
    if it["reach"] > 0:
        w, g = frames(f.get("attduration")), it["spin"]
        if text(f.get("attduration")).lower() in ("infinite", "unlimited") and g != -1 or w is not None and abs(w / 60 - g) > 0.05:
            yield "attduration", text(f["attduration"]), g
    bonus = re.match(r"([+-]?\d+)\s*range", text(f.get("bonus")).lower())
    if bonus and int(bonus.group(1)) != it["tileBoost"]:
        yield "bonus", int(bonus.group(1)), it["tileBoost"]


def compare_npc(f, n):
    w = coins(f.get("money"))
    if w is not None and n["coins"] and abs(w - n["coins"]) > 1:
        yield "money", w, n["coins"]
    w = re.fullmatch(r"\s*([\d.]+)\s*%?\s*", clean(f.get("dr") or ""))
    if w and abs(float(w.group(1)) - n["dr"] * 100) > 0.6:
        yield "dr", clean(f["dr"])[:40], round(n["dr"] * 100, 1)
    if text(f.get("immuneall")) and len(n["immune"]) < 500:
        yield "immuneall", "oui", len(n["immune"])
    have = {norm(text(b)) for b in n["immune"]}
    for i in range(1, 30):
        b = text(f.get(f"immune{i}"))
        if b and norm("Acid Venom" if b == "Venom" else b) not in have:
            yield "immune", b, "non"


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    lines = ["# Autres champs des infobox", "", "_Généré par `tools/check_fields.py`._ wiki → jeu.", ""]
    for mode, name in MODES.items():
        game = json.load(open(os.path.join(ROOT, "data", f"ingame_{name}.json"), encoding="utf-8"))
        found = collections.defaultdict(list)
        table = {k: collections.defaultdict(list) for k in ("items", "npcs")}
        for kind in table:
            for e in game[kind]:
                if not e.get("hidden"):
                    table[kind][norm(e["name"])].append(e)
        for page in index.values():
            box = page.get("infobox", "")
            kind = "items" if box.startswith("item") else "npcs" if box.startswith("npc") else None
            if not kind or not page.get("fields"):
                continue
            f = {k: pick_mode(v, mode) for k, v in page["fields"].items()}
            entries = table[kind].get(norm(page["title"]), [])
            for e in [e for e in entries if e["mod"] == "CalamityFandom"] or entries:
                if mode == "plus" and kind == "npcs" and e["mod"] == "CalamityMod":
                    continue  # immunités et DR de Calamity++ : une phrase sur la page (Notes)
                for field, w, g in (compare_item if kind == "items" else compare_npc)(f, e):
                    found[field].append(f"- {page['title']} [{e['mod'][8:]}/{e['cls']}] : {w} → {g}")
        print(name, {k: len(v) for k, v in found.items()})
        for field in sorted(found):
            lines += [f"## {name} : {field} ({len(found[field])})", "", *sorted(found[field]), ""]
    with open(os.path.join(ROOT, "reports", "fields.md"), "w", encoding="utf-8", newline="\n") as out:
        out.write("\n".join(lines))


if __name__ == "__main__":
    main()
