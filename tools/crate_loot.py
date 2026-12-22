"""Contenu des caisses de pêche décrit par le wiki (page Crates et page de chaque caisse de Calamity).

Calamity a vidé ces caisses après 2022 (Murky Paste, Trapper Bulb, barres, matériaux de Hardmode...) : les pages donnent
toujours l'objet, la quantité, la chance et la condition. Appelé par gen_loot.py, appliqué par WikiLoot.cs (ApplyCrates).
Un tableau du wiki vaut pour la caisse de base et pour sa version Hardmode, que Calamity et Terraria ont ajoutée ensuite.
"""
import os
import re

# Page (ou en-tête de tableau de la page Crates) -> objets du jeu qui reçoivent ce contenu
CRATES = {
    "Wooden Crate": ["Terraria/WoodenCrate", "Terraria/WoodenCrateHard"],
    "Iron Crate": ["Terraria/IronCrate", "Terraria/IronCrateHard"],
    "Corrupt Crate": ["Terraria/CorruptFishingCrate", "Terraria/CorruptFishingCrateHard"],
    "Crimson Crate": ["Terraria/CrimsonFishingCrate", "Terraria/CrimsonFishingCrateHard"],
    "Hallowed Crate": ["Terraria/HallowedFishingCrate", "Terraria/HallowedFishingCrateHard"],
    "Jungle Crate": ["Terraria/JungleFishingCrate", "Terraria/JungleFishingCrateHard"],
    "Sky Crate": ["Terraria/FloatingIslandFishingCrate", "Terraria/FloatingIslandFishingCrateHard"],
    "Dungeon Crate": ["Terraria/DungeonFishingCrate", "Terraria/DungeonFishingCrateHard"],
    "Astral Crate": ["CalamityMod/MonolithCrate", "CalamityMod/AstralCrate"],
    "Brimstone Crate": ["CalamityMod/SlagCrate", "CalamityMod/BrimstoneCrate"],
    "Sunken Crate": ["CalamityMod/EutrophicCrate", "CalamityMod/PrismCrate"],
    "Abyssal Crate": ["CalamityMod/SulphurousCrate", "CalamityMod/HydrothermalCrate"],
}
# Mots d'une condition -> clé de WikiLootCondition.cs (le plus long d'abord)
KEYS = {
    "jungle dragon, yharon": "yharon", "providence, the profaned goddess": "providence", "providence": "providence", "calamitas": "calamitas", "plantera": "plantera",
    "duke fishron": "duke fishron", "golem": "golem", "polterghast": "polterghast", "the perforators": "perforators",
    "the hive mind": "hive mind", "astrum aureus": "astrum aureus", "astrum deus": "astrum deus",
    "brimstone elemental": "brimstone elemental", "desert scourge": "desert scourge", "giant clam": "giant clam",
    "the slime god": "slime god", "wall of flesh": "wall of flesh", "in hardmode": "wall of flesh",
}


def condition(raw):
    """Condition d'une cellule de chance -> (données, texte lisible) ; (None, texte) si elle n'est pas comprise."""
    note = re.sub(r"^[^%]*%", "", raw)
    note = re.sub(r"<br\s*/?>", " ", note)
    note = re.sub(r"\{\{item\|[^{}]*?link=([^|{}]*)[^{}]*\}\}", r"\1", note)
    note = re.sub(r"\[\[(?:[^|\]]*\|)?([^\]]*)\]\]", r"\1", note)
    note = re.sub(r"</?\w+[^>]*>", "", note)
    text = re.sub(r"\s+", " ", re.sub(r"[()]", "", note)).strip()
    text = re.sub(r"\bPost ?- ?", "Post-", text)
    t = text.lower()
    if not t:
        return {}, ""
    data = {}
    tier = re.search(r"\bt([12]) acid rain", t)
    if tier:
        return {"downed": [f"acid rain {tier.group(1)}"]}, text
    found = []
    for word, key in KEYS.items():
        if word in t:
            found.append(key)
            t = t.replace(word, "")
    if "giant clam" in found:  # « Post - HM Giant Clam »
        t = re.sub(r"\bhm\b", "", t)
    if found:
        data["downedAny" if "/" in t else "downed"] = found
        t = re.sub(r"[/+]", " ", t)
    world = re.search(r"\b(corrupt|crimson) worlds", t)
    if world:
        data["world"] = world.group(1)
        t = t.replace(world.group(0), "")
    if "while a wyvern is alive" in t:
        data["alive"] = "wyvern"
        t = t.replace("while a wyvern is alive", "")
    left = re.sub(r"\b(?:post|only|in)\b|-", " ", t).strip()
    return (None if left or not data else data), text


def cells_of(table):
    """Lignes d'un tableau de trois colonnes, rowspan résolus : [(objet, quantité brute, chance brute, taille du groupe)]."""
    rows, pending = [], {}
    for block in re.split(r"\n\|-[^\n]*", table)[1:]:
        cells = [c for c in re.split(r"\n\|(?!\})", "\n" + block.strip()) if c.strip()]
        if not cells or cells[0].strip().startswith("!"):
            continue
        out = []
        cells = iter(cells)
        for col in range(3):
            if pending.get(col, (0,))[0] > 0:
                left, value, span = pending[col]
                pending[col] = (left - 1, value, span)
                out.append((value, span))
                continue
            cell = next(cells, None)
            if cell is None:
                break
            m = re.match(r'\s*((?:(?:row|col)span\s*=\s*"?\d+"?|style\s*=\s*"[^"]*")\s*)*\|(?!\|)', cell)
            span = int((re.search(r'rowspan\s*=\s*"?(\d+)', m.group(0)) or [0, 1])[1]) if m else 1
            value = (cell[m.end():] if m else cell).strip()
            pending[col] = (span - 1, value, span)
            out.append((value, span))
        if len(out) == 3:
            rows.append((out[0][0], out[1][0], out[2][0], out[2][1]))
    return rows


def drops_of(table, problems, crate, clean_name):
    drops, group, last = [], 0, None
    for item, qty, chance, span in cells_of(table):
        name = re.search(r"\{\{item\|([^{}|]*)", item)
        c = re.search(r"([\d.]+)\s*%", chance)
        q = re.search(r"(\d+)(?:\s*[-–]\s*(\d+))?", qty)
        if not (name and c and q):
            problems.append(f"{crate} : ligne non lue ({item[:40]})")
            continue
        data, text = condition(chance)
        if data is None:
            problems.append(f"{crate} : condition non comprise pour {name.group(1)} ({text})")
            continue
        drop = {"item": clean_name(name.group(1)), "min": int(q.group(1)), "max": int(q.group(2) or q.group(1)),
                "chance": round(float(c.group(1)) / 100, 6)}
        if data:
            drop["condition"], drop["conditionText"] = data, text
        # Une chance commune à plusieurs objets donnés à l'unité (armes, accessoires) : un seul d'entre eux tombe,
        # comme dans le code de Calamity de 2022 (OneFromOptionsDropRule). Matériaux et potions : chacun son tirage.
        if span > 1 and drop["max"] == 1:
            if last is None or last[1] == 0:
                group += 1
                last = [group, span]
            drop["group"] = last[0]
            last[1] -= 1
        else:
            last = None
        drops.append(drop)
    return drops


def read(folder, clean_name):
    """({clé de l'objet caisse: [butin]}, [problèmes])"""
    tables, problems = {}, []
    page = open(os.path.join(folder, "Crates.txt"), encoding="utf-8").read()
    for name, body in re.findall(r'\{\| class="terraria lined"\s*\n! colspan="3" \| \{\{item\|([^{}|]*)\}\}(.*?)\n\|\}', page, re.S):
        tables[name.strip()] = drops_of(body, problems, name.strip(), clean_name)
    for name in CRATES:
        path = os.path.join(folder, name + ".txt")
        text = open(path, encoding="utf-8").read()
        m = re.search(r'\{\| class="terraria lined"(.*?)\n\|\}', text, re.S)
        if m and name not in tables:
            tables[name] = drops_of(m.group(1), problems, name, clean_name)
    for name in CRATES:
        if not tables.get(name):
            problems.append(f"{name} : aucun contenu lu")
    return {key: tables[name] for name, keys in CRATES.items() for key in keys if tables.get(name)}, problems


if __name__ == "__main__":
    import sys
    sys.stdout.reconfigure(encoding="utf-8")
    result, issues = read(os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "wiki", "Main"), str.strip)
    for key, drops in result.items():
        print("##", key, len(drops))
        for d in drops:
            print("  ", d)
    print("\n".join(issues) or "aucun problème")
