"""Writes the scenes of a check, to be filmed by record.py: every enemy, weapon, or piece of equipment of the mod.

    python tools/showcase/checks.py enemies checks.json
    python tools/showcase/checks.py weapons checks.json [--part 1/3]
    python tools/showcase/checks.py equipment checks.json
    python tools/showcase/record.py --scenes checks.json
    python tools/showcase/sheet.py sheet.jpg e_00 e_01 --frames 1 --columns 4

record.py prints an ERROR line for an NPC or a projectile drawn outside of its sprite, and, for each weapon, its uses, its
projectiles and its damage to a dummy: 0 damage is worth a look (summons and support weapons aside).
"""
import argparse
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CLASS = re.compile(r"^\s*(?:\[.*\]\s*)?public ((?:sealed |abstract |partial )*)class (\w+)\s*(?:\([^)]*\)\s*)?:\s*(\w+)", re.M)
# Parts of a boss and summons: they disappear without their owner
NOT_ALONE = {
    "AergiaNeuron", "AngrySpirit", "AquaticParasite", "BindingWisp", "CalamityLantern", "CelestialEnergy", "ChaosConstruct",
    "GildedSpirit", "HypnosPlug", "LightPortal", "PhytogenRoot", "PlagueBee", "SanityEye", "ScramodogenShield",
    "SunkenLantern", "VehementImp",
}
EQUIPMENT_PAGES = 70


def classes(folder):
    """(modifiers, class, base class, body) of every class below the folder."""
    for path in sorted((ROOT / folder).rglob("*.cs")):
        text = path.read_text(encoding="utf-8-sig")
        found = list(CLASS.finditer(text))
        for match, following in zip(found, found[1:] + [None]):
            yield match[1], match[2], match[3], text[match.end():following.start() if following else len(text)]


def enemies():
    data = json.loads((ROOT / "WikiData/enemies.json").read_text(encoding="utf-8"))
    names = [enemy["name"] for enemy in data["enemies"]]
    names += [name for kind, name, base, _ in classes("Content/NPCs")
              if base == "ModNPC" and "abstract" not in kind and name != "WikiEnemy"
              and name not in NOT_ALONE and not name.endswith("Body")]
    return [dict(name=f"e_{i // 6:02d}", npcs=names[i:i + 6], biome="Forest", height=8, spawnX=14, spawnY=-4, radius=3,
                 warmup=1, seconds=0.7, light=0.4, focus=0, zoom=1.2) for i in range(0, len(names), 6)]


def weapons():
    names = [name for kind, name, _, body in classes("Content/Items") if "abstract" not in kind and re.search(r"Item\.damage\s*=", body)]
    return [dict(name=f"w_{name}", npcs=["CalamityMod/SuperDummyNPC"], weapon=name, x=0.5, height=3, spawnX=7, spawnY=0,
                 path="stand", warmup=2, seconds=0.5, light=0.5, zoom=1.8, hardmode=True) for name in names]


def equipment():
    """Every accessory (five at a time) and armor of the mod, worn by a player who fights: looks for exceptions.

    Showcase.cs makes the pages from the items of the mod and prints "page 3/60": extra pages start over."""
    return [dict(name=f"q_{i:02d}", npcs=["CalamityMod/SuperDummyNPC"], x=0.5, height=3, spawnX=7, spawnY=0, path="hover",
                 radius=6, warmup=2, seconds=0.5, light=0.5, zoom=1.8, hardmode=True, weapon="Hailstorm", equipPage=i)
            for i in range(EQUIPMENT_PAGES)]


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("kind", choices=["enemies", "weapons", "equipment"])
    parser.add_argument("output")
    parser.add_argument("--part", default="1/1", help="only this part of the scenes, for example 2/3")
    args = parser.parse_args()
    part, parts = map(int, args.part.split("/"))
    scenes = {"enemies": enemies, "weapons": weapons, "equipment": equipment}[args.kind]()[part - 1::parts]
    Path(args.output).write_text(json.dumps(scenes, indent=1), encoding="utf-8")
    print(f"{len(scenes)} scenes")


if __name__ == "__main__":
    main()
