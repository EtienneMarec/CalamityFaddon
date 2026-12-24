"""Infobulles des pièces d'armure (pages « ... armor » de wiki/) / stats mesurées en jeu, par mode -> reports/armor.md

Les stats viennent de l'auto-test, qui fait porter chaque pièce à un joueur (Common/Debug/ArmorDump.cs, data/ingame_armor_<mode>.json).
Seules les phrases chiffrées sont comparées ; celles que le script ne comprend pas sortent à part.

Usage : python tools/selftest.py --mode all, puis python tools/check_armor.py [--mode FullFandom] [--all]
"""
import glob
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from check_drops import ROOT, block, pick, split  # noqa: E402
from textcache import read  # noqa: E402

CLASSES = {"": "all", "melee": "melee", "ranged": "ranged", "magic": "magic", "minion": "summon", "summon": "summon", "summoner": "summon",
           "spy": "rogue", "rogue": "rogue", "true melee": "true melee"}
KIND = r"(true melee|melee|ranged|magic|minions?|summon(?:er)?|spy|rogue)"


def clean(text):
    text = re.sub(r"\[\[(?:[^|\]]*\|)?([^\]]*)\]\]", r"\1", text)
    text = re.sub(r"\{\{(?:mode|dv|expert)\|([^|}]*)[^}]*\}\}", r"\1", text)
    return re.sub(r"'''?|\{\{[^}]*\}\}", "", text).strip()


FILLER = (r"\b(?:increase[sd]?|decrease[sd]?|lower(?:ed|s)?|reduce[sd]?|reduction|your|by|the|to|in|of|more|less|boost(?:s|ed)?|extra|additional|grants?|gain|provides?|also|a)\b"
          r"|[+-]?\d+(?:\.\d+)?|%|\+")
CONDITION = r"\b(?:while|when|if|per|below|above|during|chance to|after|every|each|near|occur|for \d)\b"


def expected(line):
    """{stat: valeur} d'une ligne d'infobulle ; {} si elle n'a pas de chiffre, None si une partie chiffrée n'est pas comprise."""
    text = clean(line).lower().rstrip(".")
    flags = {}
    if re.search(r"freely through liquids", text):
        flags["liquids"] = 1
    if re.search(r"temporary immunity to lava", text):
        flags["lava"] = 240
    if re.search(r"underwater breathing|breathing (?:and light )?underwater", text):
        flags["gills"] = 1
    if not re.search(r"\d", text):
        return flags
    saved = re.search(r"(\d+)% chance to not consume (?:ranged )?ammo|ammo cost by (\d+)%", text)
    if saved:
        flags["ammo saved"] = float(saved[1] or saved[2])
        text = text.replace(saved[0], "")
    text = re.sub(r"critical strike chance|critical chance|crit chance|critical strike", "crit", text)
    text = re.sub(r"damage reduction|reduced damage taken|damage resistance", "endurance", text)
    if re.search(r"\b(?:while|when|if|less than|during)\b|for flamethrowers", text):
        return {**flags, "?": 1}
    text = re.sub(r"\band\b|\bbut\b|&|,(?=\s)", ",", text)
    out, value, name, bad = flags, None, "all", False
    for part in [p.strip() for p in text.split(",") if p.strip()]:
        m = re.search(r"([+-]?\d+(?:\.\d+)?)\s*(%)?", part)
        if m:
            value = float(m[1])
            if re.search(r"reduc|decreas|less|lower", part):
                value = -abs(value)
        if re.search(CONDITION, part) or value is None:
            bad = bad or bool(m)
            continue
        rest = " ".join(re.sub(FILLER, " ", part).split())
        kind = re.search(KIND, rest)
        if m and not kind and "damage" in rest:
            name = "all"
        if "non-magic damage" in rest:  # less for every class but one
            out["all damage"], out["magic damage"] = value, out.get("magic damage", 0) - value
            continue
        if kind:
            name = CLASSES[kind[1] if kind[1] in CLASSES else kind[1].rstrip("s")]
        if re.search(r"max(?:imum)? (?:number )?(?:minions?|summons?)|minion slots?|minion capacity|^minions?$", rest):
            out["minions"] = value
        elif re.search(r"max(?:imum)? sentr|sentry slot", rest):
            out["sentries"] = value
        elif re.search(r"mana (?:usage|cost|consumption)", rest):
            out["mana cost"] = -abs(value)
        elif re.search(r"max(?:imum)? mana|^mana$", rest):
            out["max mana"] = value
        elif re.search(r"max(?:imum)? (?:life|health|hp)|^(?:life|health|hp)$", rest):
            out["max life"] = value
        elif re.search(r"life regen", rest):
            out["life regen"] = value
        elif re.search(r"endurance|damage taken", rest):
            out["damage reduction"] = abs(value)
        elif re.search(r"mov(?:e|ement) speed", rest):
            out["movement speed"] = value
        elif re.search(r"jump speed", rest):
            out["jump speed"] = value * 0.05
        elif re.search(r"stealth", rest):
            out["stealth"] = value
        elif re.search(r"armor pen", rest):
            out[name + " armor penetration"] = value
        elif re.search(r"velocity", rest) and name == "rogue":
            out["spy velocity"] = value
        elif re.search(r"\bdefense", rest):
            out["defense"] = value
        elif re.search(r"\bcrit\b", rest):
            out[name + " crit"] = value
        elif re.search(r"\bdamage\b", rest) or rest in CLASSES and rest:
            out[name + " damage"] = value
        elif re.search(r"(?:melee|attack|swing|summon|whip) speed", rest):
            out[("melee" if "melee" in rest else name) + " speed"] = value
        elif re.search(r"knockback", rest):
            out[name + " knockback"] = value
        else:
            bad = bad or bool(m)
    return None if bad and not out else {**out, "?": 1} if bad else out


def wanted(lines):
    """({stat: valeur} de toutes les lignes, lignes non comprises)"""
    want, unknown = {}, []
    for line in lines:
        e = expected(line)
        if e is None or e.pop("?", None):
            unknown.append(clean(line))
        for k, v in (e or {}).items():
            want[k] = want.get(k, 0) + v
    return want, unknown


def measured(stats):
    """Stats relevées en jeu, sans les immunités ; la classe Spy hérite de ce que reçoit la classe de jet."""
    have = {}
    for k, v in stats.items():
        if not k.startswith("immune "):
            k = k.replace("throwing", "rogue")
            have[k] = have.get(k, 0) + v
    return have


def pages(mode, measures=None):
    """{classe: (mesure, lignes de l'infobulle, défense de la page ou None)} des pièces qui ont une infobulle sur une page"""
    data = json.load(open(os.path.join(ROOT, "data", f"ingame_armor_{measures or mode}.json"), encoding="utf-8"))
    names = {p["name"].lower(): p for p in data["pieces"]}
    out = {}
    for path in sorted(glob.glob(os.path.join(ROOT, "wiki", "Main", "*.txt"))):
        raw = read(path)
        if "item infobox" not in raw.lower():
            continue
        text = pick(raw, mode)
        for m in re.finditer(r"\{\{\s*item infobox", text, re.I):
            fields = {}
            for part in split(block(text, m.start())[2:-2])[1:]:
                k, eq, v = part.partition("=")
                if eq:
                    fields[k.strip().lower()] = v.strip()
            piece = names.get(clean(fields.get("name") or os.path.basename(path)[:-4].replace("_s", "'s")).lower())
            if not piece or piece["cls"] in out or "tooltip" not in fields:
                continue
            defense = re.match(r"\d+", fields.get("defense", ""))
            lines = [part for part in re.split(r"<br\s*/?>", fields["tooltip"]) if clean(part)]
            out[piece["cls"]] = piece, lines, int(defense[0]) if defense else None
    return out


def main():
    out = ["# Armures : pages / stats mesurées en jeu", "", "Généré par `tools/check_armor.py`, ne pas éditer.", ""]
    for mode in ("FullFandom", "CalamityPlus"):
        if "--mode" in sys.argv and mode not in sys.argv:
            continue
        found, rows = pages(mode), []
        for cls, (piece, lines, defense) in found.items():
            want, unknown = wanted(lines)
            have = measured(piece["stats"])
            diff = [f"{k} page {want.get(k, 0):g}, jeu {have.get(k, 0):g}" for k in sorted(set(want) | set(have)) if abs(want.get(k, 0) - have.get(k, 0)) > 0.4]
            if defense is not None and defense != piece["defense"]:
                diff.insert(0, f"défense page {defense}, jeu {piece['defense']}")
            if diff or unknown:
                rows.append(f"{piece['name']} : {' ; '.join(diff) or 'rien'}" + (f" (non compris : {' / '.join(unknown)})" if unknown else ""))
        data = json.load(open(os.path.join(ROOT, "data", f"ingame_armor_{mode}.json"), encoding="utf-8"))
        absent = [p["name"] for p in data["pieces"] if p["cls"] not in found]
        print(f"{mode}: {len(found)} pièces comparées, {len(rows)} avec un écart, {len(absent)} sans infobulle sur une page")
        out += [f"## {mode} : écarts ({len(rows)})", ""] + [f"- {r}" for r in rows] + ["", f"## {mode} : pièces sans infobulle sur une page ({len(absent)})", "", ", ".join(absent), ""]
    with open(os.path.join(ROOT, "reports", "armor.md"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(out))


if __name__ == "__main__":
    main()
