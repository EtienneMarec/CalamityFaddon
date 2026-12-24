"""Boutiques des PNJ en Full Fandom : WikiData/shops.json, appliqué par Common/WikiData/WikiShops.cs.

Lit les tableaux des pages « Town NPCs/Items sold » (marchands de Terraria), Archmage, Sea King et Bandit (boutique complète).
Prix en cuivre, un seul ou trois (avant le Hardmode, Hardmode, après Moon Lord) ; conditions : noms compris par WikiShops.cs."""
import json, os, re

from check_drops import pick, split

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WHOLE = ["Archmage", "Sea King", "Bandit"]  # la page donne toute la boutique
UNITS = {"cc": 1, "sc": 100, "gc": 10000, "pc": 1000000}

# Phrase de la page (sans liens) -> conditions, comprises par WikiShops.Met. « Shadow Orb » / « Crimson Heart » : objets de l'autre
# monde, vendus une fois l'orbe ou le cœur du monde détruit.
BOSS2 = "BossTwo"
CONDITIONS = {
    "": "", "Always available": "", "Always Available": "", "In Hardmode": "Hardmode",
    "After Eye of Cthulhu has been defeated": "Eye", "After Eater of Worlds or Brain of Cthulhu has been defeated": BOSS2,
    "After Brain of Cthulhu or Eater of Worlds has been defeated": BOSS2, "After Skeletron has been defeated": "Skeletron",
    "After Queen Bee has been defeated": "QueenBee", "After The Slime God has been defeated": "SlimeGod",
    "After Eater of Worlds has been defeated in Expert Mode": BOSS2 + " Corruption Expert",
    "After Brain of Cthulhu has been defeated in Expert Mode": BOSS2 + " Crimson Expert",
    "After The Hive Mind has been defeated in Expert Mode": "HiveMind Expert",
    "After The Perforators have been defeated in Expert Mode": "Perforators Expert",
    "After destroying a Shadow Orb": "Orb Corruption", "After destroying a Crimson Heart": "Orb Crimson",
    "After defeating any Mechanical Boss": "AnyMech", "After defeating all Mechanical Bosses": "AllMechs",
    "After all three Mechanical Bosses have been defeated": "AllMechs", "After Plantera has been defeated": "Plantera",
    "After Golem has been defeated": "Golem", "After the Golem has been defeated": "Golem", "After Duke Fishron is defeated": "Fishron",
    "After Calamitas has been defeated": "Calamitas", "After defeating the Frost Moon": "FrostMoon",
    "After the Pirate Invasion has been defeated": "Pirates", "After the Acid Rain is defeated": "AcidRain",
    "After the Moon Lord has been defeated": "MoonLord", "After Providence has been defeated": "Providence",
    "After Polterghast has been defeated": "Polterghast", "After The Devourer of Gods has been defeated": "DevourerOfGods",
    "After defeating Jungle Dragon, Yharon": "Yharon", "In Revengeance Mode": "Revengeance", "In Death Mode": "Death", "During a Full moon": "FullMoon",
    "When spoken to in a Hallow or Underground Hallow": "Hallow", "If there is a Bandit in the world": "npc:Bandit",
    "If there is a Snowman in the world": "npc:Snowman",
    "If the player has a maximum Spy stealth value greater than zero": "Stealth", "If the player has a maximum flight time greater than zero": "Wings",
    "When the player possesses a Firestorm Cannon or Spectralstorm Cannon": "has:Firestorm Cannon;Spectralstorm Cannon",
    "When the player possesses an Impaler": "has:Impaler", "When the player possesses a Bazooka": "has:Bazooka",
    "When the player possesses a Hydra": "has:Hydra", "When the player possesses an Ice Barrage": "has:Ice Barrage",
    "When the player possesses a Magnum, Lightning Hawk, or Elephant Killer": "has:Magnum;Lightning Hawk;Elephant Killer",
}
ADDON = "If the player has the Calamity Community Remix"  # le contenu de cet addon du wiki fait partie du mod : toujours vendu


def plain(text):
    text = re.sub(r"\[\[(?:[^|\]]*\|)?([^\]]*)\]\]", r"\1", text)
    return re.sub(r"\s+", " ", re.sub(r"<br\s*/?>", " ", text)).strip().rstrip(".")


def prices(text):
    """Les prix de la cellule, en cuivre."""
    found = []
    for m in re.finditer(r"\{\{value\|([\d|]*)\}\}", text):  # platine, or, argent, cuivre
        found.append(sum(int(v or 0) * 100 ** (3 - i) for i, v in enumerate(m[1].split("|")[:4])))
    if not found and (parts := re.findall(r"\{\{(cc|sc|gc|pc)\|(\d+)\}\}", text)):
        found.append(sum(UNITS[u] * int(n) for u, n in parts))
    return found


def rows():
    """(PNJ, objet, texte du prix, texte de la condition)"""
    table = open(os.path.join(ROOT, "wiki", "Main", "Town NPCs_Items sold.txt"), encoding="utf-8").read()
    table = pick(table, "FullFandom")
    npc = None
    for row in table.split("|-")[1:]:
        cells = [c.strip().removesuffix("|}").strip() for c in re.split(r"^\s*\|(?!\})", row, flags=re.M)[1:]]
        if cells and ("rowspan" in cells[0] or len(cells) == 4):
            npc = re.search(r"\{\{item\|([^|}]*)", cells.pop(0))[1]
        if len(cells) >= 3:
            yield npc, re.search(r"\{\{item\|([^|}]*)", cells[0])[1] if "{{item" in cells[0] else plain(cells[0]), cells[1], cells[2]
    for npc in WHOLE:
        page = open(os.path.join(ROOT, "wiki", "Main", npc + ".txt"), encoding="utf-8").read()
        for line in re.search(r"\{\{inventory\s*\n(.*?)^\}\}", page, re.S | re.M)[1].splitlines():
            cells = [pick(c, "FullFandom").strip() for c in split(line.strip())]
            if len(cells) == 4:
                yield npc, *cells[1:]
            elif line.strip():
                print("ligne non lue :", npc, line)


def main():
    shops = {}
    for npc, item, price, when in rows():
        if item == "Dungeon Brick Wall Unsafe":  # neuf murs, vendus par DungeonWallsUnsafe.cs dans tous les modes
            continue
        when = plain(when)
        condition = "" if when.startswith(ADDON) else CONDITIONS.get(when)
        if condition is None:
            print(f"condition inconnue : {npc}, {item} : {when}")
            continue
        entry = {"item": item, "price": prices(price)}
        if not any(entry["price"]) or len(entry["price"]) > 3:
            print(f"prix non lu : {npc}, {item} : {price}")
            continue
        if len(entry["price"]) == 2:  # « in Hardmode / Post Moon Lord » : objet de marchand Hardmode
            entry["price"].insert(0, entry["price"][0])
        if condition:
            entry["when"] = condition.split(" ") if not condition.startswith("has:") else [condition]
        npc = {"Traveling Merchant": "Travelling Merchant"}.get(npc, npc)  # nom interne de Terraria
        shops.setdefault(npc, {"whole": npc in WHOLE, "items": []})["items"].append(entry)
    with open(os.path.join(ROOT, "WikiData", "shops.json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump({"_doc": "Generated by tools/gen_shops.py: what town NPCs sell on their wiki page (Full Fandom, Common/WikiData/WikiShops.cs). "
                           "price: copper, or before Hardmode / Hardmode / after Moon Lord.", "full": shops}, f, ensure_ascii=False, indent=1)
        f.write("\n")
    print(len(shops), "PNJ,", sum(len(s["items"]) for s in shops.values()), "objets")


if __name__ == "__main__":
    main()
