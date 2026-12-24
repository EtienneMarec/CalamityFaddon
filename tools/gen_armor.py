"""Armures de Calamity : ce que leur page (wiki/) change au jeu, pièces et bonus d'ensemble -> WikiData/armor.json (Full Fandom)

La page donne ce que la pièce doit faire ; le jeu est mesuré par l'auto-test en Calamity++, où les armures sont celles de Calamity
(data/ingame_armor_CalamityPlus.json). Common/WikiData/WikiArmor.cs ajoute la différence quand la pièce est portée ; les effets
sans chiffre ou avec une condition y sont écrits à la main. Vérification : python tools/check_armor.py.

Usage : python tools/gen_armor.py [-v]
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import check_armor  # noqa: E402
from check_drops import ROOT, pick  # noqa: E402
from textcache import read  # noqa: E402

# Valeurs de la page que check_armor.expected ne sait pas lire : {classe: {stat: valeur de la page}}
OVERRIDES = {
    "ReaverHeadTank": {"life regen": 2},  # un point de vie par seconde
    "ReaverHeadExplore": {"mining speed": -10},
    "HydrothermicHeadRogue": {"movement speed": 5},
    "HydrothermicHeadSummon": {"summon knockback": 0},  # « increased », sans chiffre
    "PrismaticGreaves": {"jump speed": 0.1},
    "VictideGreaves": {"movement speed": 8},
    "AerospecLeggings": {"movement speed": 12},
    "SulphurousLeggings": {"movement speed": 10},
    "TitanHeartMantle": {"rogue speed": -15},
}
# Jambières que la page coupe en deux pièces (jambières + bottes) : la pièce du jeu donne la somme des deux
SPLIT = {"AerospecLeggings": 6, "VictideGreaves": 4}
# Ce que la page ne dit pas mais qui reste
KEEP = {"aggro", "thorns", "mining speed", "fishing", "run speed", "run acceleration", "wing time", "whip range", "spy velocity", "stealth", "defense",
        "liquids", "lava", "gills", "mana regen"}

# Bonus d'ensemble : ce que donne la page pour chaque casque (relu à la main, la page l'écrit en prose). Les autres stats de l'ensemble restent.
SETS = {
    "AerospecHeadMagic": {"mana cost": 0}, "AerospecHeadRogue": {"stealth": 100},
    "AstralHelm": {"all damage": 35, "all crit": 25, "movement speed": 5},
    "AuricTeslaHeadSummon": {"minions": 6, "summon damage": 75},
    "BloodflareHeadSummon": {"minions": 3, "summon damage": 50},
    "BrimflameCowl": {"magic damage": 15, "magic crit": 15},
    "DaedalusHeadMelee": {"melee damage": 5}, "DaedalusHeadRanged": {"ranged damage": 5}, "DaedalusHeadMagic": {"magic damage": 5},
    "DaedalusHeadSummon": {"minions": 2, "summon damage": 20}, "DaedalusHeadRogue": {"rogue damage": 5},
    "DemonshadeHelm": {"minions": 10}, "DesertProwlerHat": {"stealth": 0, "ranged flat": 1},
    "EmpyreanMask": {"rogue damage": 9, "spy velocity": 9}, "FearmongerGreathelm": {"minions": 1, "summon damage": 20},
    "HydrothermicHeadMelee": {"melee damage": 5}, "HydrothermicHeadRanged": {"ranged damage": 5},
    "HydrothermicHeadMagic": {"magic damage": 5, "mana cost": -15}, "HydrothermicHeadSummon": {"minions": 2, "summon damage": 40},
    "HydrothermicHeadRogue": {"rogue damage": 5}, "MolluskShellmet": {"damage reduction": 0, "all damage": 10},
    "OmegaBlueHelmet": {"all armor penetration": 15, "all damage": 10, "all crit": 10}, "PlaguebringerVisor": {"minions": 3},
    "PlagueReaperMask": {"ammo saved": 25}, "PrismaticHelmet": {"max mana": 40, "mana cost": -15},
    "ReaverHeadTank": {"defense": 10, "life regen": 3, "movement speed": -20}, "SilvaHeadSummon": {"minions": 5, "summon damage": 65},
    "SnowRuffianMask": {"rogue damage": 5, "stealth": 50}, "StatigelHeadSummon": {"minions": 1, "summon damage": 18},
    "StatigelHeadRogue": {"stealth": 100}, "SulphurousHelmet": {"stealth": 95},
    "TarragonHeadSummon": {"minions": 3, "summon damage": 50}, "TitanHeartMask": {"rogue damage": 15, "rogue knockback": 15},
    "VictideHeadRogue": {"stealth": 90},
}
# Texte du bonus laissé tel quel (Gem Tech : la page a un paragraphe de 3000 signes)
NO_TEXT = {"GemTechHeadgear", *SPLIT}
# Pièces déjà refaites par Common/Legacy
DONE = {"WulfrumHat", "WulfrumJacket", "WulfrumOveralls"}
PAGES = {"AstralHelm": "Astral armor", "BrimflameCowl": "Brimflame armor", "DemonshadeHelm": "Demonshade armor", "DesertProwlerHat": "Desert Prowler armor",
         "EmpyreanMask": "Empyrean armor", "FathomSwarmerVisage": "Fathom Swarmer armor", "FearmongerGreathelm": "Fearmonger armor",
         "MolluskShellmet": "Mollusk armor", "OmegaBlueHelmet": "Omega Blue armor", "PlaguebringerVisor": "Plaguebringer armor",
         "PlagueReaperMask": "Plague Reaper armor", "PrismaticHelmet": "Prismatic armor", "SnowRuffianMask": "Snow Ruffian armor",
         "SulphurousHelmet": "Sulphurous armor", "TitanHeartMask": "Titan Heart armor", "UmbraphileHood": "Umbraphile armor"}


def difference(want, have):
    return {k: round(want.get(k, 0) - have.get(k, 0), 2) for k in sorted(set(want) | set(have)) if abs(want.get(k, 0) - have.get(k, 0)) > 0.01}


def set_page(cls):
    name = PAGES.get(cls) or re.sub(r"(?<=[a-z])(?=[A-Z])", " ", cls.split("Head")[0]) + " armor"
    return next((p for p in (os.path.join(ROOT, "wiki", "Main", f"{n}.txt") for n in (name, name.replace("armor", "Armor"))) if os.path.exists(p)), None)


def set_text(page, head):
    """Texte du bonus d'ensemble de la page pour ce casque : les lignes de sa section, puis les lignes communes."""
    m = re.search(r"\|\s*setbonus\s*=\s*([^\n]*)", pick(read(page), "FullFandom"))
    if not m:
        return None
    sections = [t.strip().lower() for t in re.findall(r"'''(.+?):?''':?", m[1])]
    mine = max((t for t in sections if head.lower().endswith(" " + t)), key=len, default=None)  # "Horned Helm" before "Helm"
    common, own, section = [], [], None
    for line in re.split(r"<br\s*/?>", m[1]):
        line = re.sub(r"\{\{key\|([^}]*)\}\}", r"<\1>", re.sub(r"<!--.*?-->", "", line)).strip()
        title = re.match(r"'''(.+?):?''':?\s*(.*)", line)
        if title:
            section, line = title[1].strip().lower(), title[2]
        line = check_armor.clean(line)
        if line:
            (common if section is None else own if section == mine else []).append(line)
    return "\n".join(own + common)


def main():
    verbose = "-v" in sys.argv
    pieces = {c: v for c, v in check_armor.pages("FullFandom", "CalamityPlus").items() if v[0]["mod"] == "CalamityMod" and c not in DONE}
    full = {}
    for cls, (piece, lines, defense) in sorted(pieces.items()):
        want, unknown = check_armor.wanted(lines)
        want.update(OVERRIDES.get(cls, {}))
        delta = {k: v for k, v in difference(want, check_armor.measured(piece["stats"])).items()
                 if k in want or not (k in KEEP or "knockback" in k)}
        entry = {}
        defense = SPLIT.get(cls, defense)
        if defense is not None and defense != piece["defense"]:
            entry["defense"] = defense
        if delta:
            entry["stats"] = delta
        if verbose and (entry or unknown):
            print(f"{cls} [{piece['defense']}] {json.dumps(entry)[:260]}" + (f"  ?? {' / '.join(unknown)}" if unknown else ""))
        if cls not in SPLIT:
            entry["text"] = "\n".join(check_armor.clean(line) for line in lines)
        if not entry:
            continue
        full[cls] = entry

    data = json.load(open(os.path.join(ROOT, "data", "ingame_armor_CalamityPlus.json"), encoding="utf-8"))
    names = {p["cls"]: p["name"] for p in data["pieces"]}
    sets = {}
    for s in data["sets"]:
        cls = s["head"]
        page = set_page(cls)
        if s["mod"] != "CalamityMod" or cls in sets or cls in DONE or cls not in names or not page:
            continue
        have, want = check_armor.measured(s["stats"]), SETS.get(cls, {})
        entry = {}
        if stats := difference(want, {k: v for k, v in have.items() if k in want}):
            entry["stats"] = stats
        if text := cls not in NO_TEXT and set_text(page, names[cls]):
            entry["text"] = text
        sets[cls] = entry
        if verbose:
            print("SET", cls, json.dumps(entry, ensure_ascii=False)[:220])
    with open(os.path.join(ROOT, "WikiData", "armor.json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump({"_doc": "Generated by tools/gen_armor.py: what the wiki page changes in each Calamity armor piece (defense: value, stats: difference, "
                           "text: tooltip) and in its set bonus, Full Fandom only", "full": full, "fullSets": sets}, f, indent=1, ensure_ascii=False)
        f.write("\n")
    missing = sorted(set(SETS) - set(sets))
    print(f"{len(full)} pièces, {len(sets)} ensembles" + (f", absents : {', '.join(missing)}" if missing else ""))


if __name__ == "__main__":
    main()
