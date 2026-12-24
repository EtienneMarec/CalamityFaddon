"""Ennemis inventés par le wiki -> WikiData/enemies.json (+ sprites dans Assets/WikiEnemies/).

Chaque page « new » avec une infobox de PNJ de type Enemy, Flying Enemy ou Slime (et un sprite) devient un ennemi
instancié par Content/NPCs/WikiEnemy.cs, sans classe dédiée : vie, dégâts de contact, défense, résistance au recul,
argent, debuff au contact, IA vanilla la plus proche (slime, zombie, Demon Eye, chauve-souris), zone d'apparition
d'après « environment » et les drapeaux hardmode / postml. Le butin et les éléments viennent de loot.json et
elements.json par le nom. Les vers (Burrowing Enemy), boss et PNJ ne sont pas traités ici.

Usage : python tools/gen_enemies.py
"""
import hjson
import json
import os
import re
import sys

from PIL import Image, ImageSequence

sys.path.insert(0, os.path.dirname(__file__))
from wiki_index import ROOT, SPRITES  # noqa: E402
from gen_stats import number  # noqa: E402
from gen_items import internal_name, sprite_file, clean_text  # noqa: E402

ASSETS = os.path.join(ROOT, "Assets", "WikiEnemies")
OUT = os.path.join(ROOT, "WikiData", "enemies.json")
LOC = os.path.join(ROOT, "Localization", "en-US", "Mods.CalamityFandom.WikiEnemies.hjson")
TYPES = {"enemy": "fighter", "flying enemy": "flier", "slime": "slime"}

# Zones d'apparition : mots de « environment » -> clés lues par WikiEnemy.cs
ZONES = [
    ("frozen hell", "frozenhell"), ("brimstone", "crags"), ("sulphur", "sulphur"), ("abyss", "abyss"), ("sunken sea", "sunkensea"), ("astral", "astral"),
    ("corruption", "corruption"), ("crimson", "crimson"), ("hallow", "hallow"), ("jungle", "jungle"), ("desert", "desert"),
    ("snow", "snow"), ("tundra", "snow"), ("ice", "snow"), ("ocean", "ocean"), ("underworld", "hell"), ("hell", "hell"),
    ("dungeon", "dungeon"), ("space", "space"), ("sky", "space"), ("cavern", "cavern"), ("underground", "underground"),
    ("surface", "surface"), ("forest", "surface"), ("mushroom", "mushroom"), ("temple", "temple"), ("aether", "aether"),
]


def ai_of(kind, ai, text=""):
    """IA vanilla : slime, zombie (fighter), Demon Eye, chauve-souris, licorne (charge), Meteor Head, harpie, lanceur de
    sorts, tortue ; d'après le champ « ai », sinon la description de la page, sinon le type."""
    ai = (ai or "").lower()
    if "slime" in ai:
        return "slime"
    for word, style in (("unicorn", "unicorn"), ("harpy", "harpy"), ("caster", "caster"), ("tortoise", "tortoise")):
        if word in ai:
            return style
    # 04/12 : description de la page (« behave similarly to Meteor Heads », « charges and rams into the player »)
    if "meteor head" in text:
        return "meteor"
    if kind == "enemy" and re.search(r"\bcharges? (at|and|toward|into)\b", text) and "fighter" not in ai:
        return "unicorn"
    if "bat" in ai:
        return "bat"
    if "eye" in ai or "flying" in ai or "hover" in ai:
        return "flier"
    if "fighter" in ai or "zombie" in ai or "walk" in ai:
        return "fighter"
    return TYPES[kind]


def zones_of(env):
    env = clean_text(env).lower()
    found = []
    for word, zone in ZONES:
        if word in env and zone not in found:
            found.append(zone)
    # « Frozen Hell » n'est pas l'Underworld ordinaire (biome créé par la mort de The Wall of Bronze)
    if "frozenhell" in found and "hell" in found and "underworld" not in env.replace("frozen hell", ""):
        found.remove("hell")
    return found


def first_number(raw):
    """Premier nombre (mode normal du {{dv}}) d'un champ comme « {{dv|90|180}} (Contact)<br/>... »."""
    if not raw:
        return None
    raw = raw.split("<br")[0]
    m = re.search(r"\{\{dv\|([^|}]+)", raw)
    if m:
        raw = m.group(1)
    m = re.search(r"[\d,]+(\.\d+)?", raw.replace("{{element|", " "))
    return float(m.group(0).replace(",", "")) if m else None


def by_difficulty(raw):
    """Les quatre valeurs (normal, expert, revengeance, death) d'un {{dv}} ; la dernière donnée vaut pour les suivantes.
    [] sans {{dv}} : Terraria garde alors sa mise à l'échelle habituelle."""
    m = re.search(r"\{\{dv\|([^{}]+)\}\}", (raw or "").split("<br")[0])
    parts = [p.strip().replace(",", "") for p in m.group(1).split("|")] if m else []
    if len(parts) < 2 or not all(re.fullmatch(r"\d+(\.\d+)?", p) for p in parts):
        return []
    values = [int(float(p)) for p in parts[:4]]
    return values + values[-1:] * (4 - len(values))


def money_copper(raw):
    raw = raw or ""
    total = 0
    for tag, mult in (("pc", 1000000), ("gc", 10000), ("sc", 100), ("cc", 1)):
        for m in re.finditer(r"\{\{" + tag + r"\|([\d.]+)", raw):
            total += float(m.group(1)) * mult
    m = re.search(r"\{\{value\|([^}]*)\}\}", raw)
    if m:
        parts = [p.strip() for p in m.group(1).split("|")]
        for p, mult in zip(parts, (1000000, 10000, 100, 1)):
            if p:
                try:
                    total += float(p) * mult
                except ValueError:
                    pass
    return int(total)


def ticks(raw):
    """Durée en images ; s'il y en a plusieurs, celle du contact, puis celle qui n'a pas de précision."""
    parts = [clean_text(p).lower() for p in re.split(r"<br ?/?>", raw or "")]
    parts.sort(key=lambda p: 0 if "contact" in p else 2 if "(" in p else 1)
    m = re.search(r"([\d.]+)\s*(second|s\b|minute|hour)", parts[0])
    return int(float(m.group(1)) * {"m": 3600, "h": 216000}.get(m.group(2)[0], 60)) if m else 0


def debuffs(f):
    """Debuffs du contact : nom, durée, chance. Une chance avec une précision (« 25% (glacier) ») est celle d'un projectile."""
    out = []
    for n in ("", "2", "3", "4"):
        name, chance = clean_text(f.get("debuff" + n) or "").replace("(debuff)", "").strip(), f.get("debuffchance" + n) or "100%"
        time = ticks(f.get("duration" + n))
        if name and time and ("(" not in chance or "contact" in chance.lower()):
            out.append({"name": name, "ticks": time, "chance": round(first_number(chance) or 100, 2)})
    return out


def convert(src, dest):
    """WebP/GIF -> planche PNG verticale ; renvoie (largeur, hauteur d'une image, nombre d'images)."""
    img = Image.open(src)
    frames = [f.convert("RGBA") for f in ImageSequence.Iterator(img)]
    unique = [frames[0]] + [f for prev, f in zip(frames, frames[1:]) if f.tobytes() != prev.tobytes()]
    w, h = unique[0].size
    sheet = Image.new("RGBA", (w, h * len(unique)), (0, 0, 0, 0))
    for i, f in enumerate(unique):
        sheet.paste(f, (0, i * h))
    sheet.save(dest, "PNG")
    return w, h, len(unique)


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    pages = index if isinstance(index, dict) else {p["title"]: p for p in index}
    os.makedirs(ASSETS, exist_ok=True)
    used, enemies = set(), []
    for page in sorted(pages.values(), key=lambda p: p["title"]):
        if page.get("status") != "new" or page.get("kind") != "content" or not page.get("infobox", "").lower().startswith("npc"):
            continue
        if page.get("implemented") and page.get("implemented") != "WikiData/enemies.json":
            continue
        kind = (page.get("type") or "").strip().lower()
        if kind not in TYPES:
            continue
        f = page["fields"]
        life = first_number(f.get("life"))
        sprite = sprite_file(page)
        if not life or not sprite or not os.path.exists(sprite):
            continue
        if "{{historical" in open(os.path.join(ROOT, "wiki", "Main", page["file"]), encoding="utf-8", errors="replace").read().lower():
            continue
        name = internal_name(page["title"], used)
        w, h, frames = convert(sprite, os.path.join(ASSETS, name + ".png"))
        kb_value = first_number(f.get("knockback") or "")
        resist = 0.0
        if kb_value is not None:
            # « 100 » ou « 35% » : résistance au recul en %
            resist = min(1.0, kb_value / 100.0)
        text = clean_text(open(os.path.join(ROOT, "wiki", "Main", page["file"]), encoding="utf-8", errors="replace").read()).lower()
        enemies.append({
            "name": name,
            # Nom affiché sans la parenthèse de désambiguïsation du titre (« Crown Jewel (enemy) » -> « Crown Jewel ») ;
            # le titre reste résolu par glossary.json -> npcAliases
            "displayName": re.sub(r"\s*\((enemy|npc|boss)\)$", "", page["title"], flags=re.I),
            "page": page["file"],
            "width": w, "height": h, "frames": frames,
            "ai": ai_of(kind, f.get("ai"), text),
            "life": int(life),
            "lifeDv": by_difficulty(f.get("life")),
            "damage": int(first_number(f.get("damage")) or 0),
            "damageDv": by_difficulty(f.get("damage")),
            "defense": int(first_number(f.get("defense")) or 0),
            "knockBackResist": round(1.0 - resist, 3),
            "money": money_copper(f.get("money")),
            "debuffs": debuffs(f),
            "zones": zones_of(f.get("environment") or ""),
            "hardmode": (f.get("hardmode") or "").strip().lower() == "yes",
            "postml": (f.get("postml") or "").strip().lower() == "yes",
            "night": " at night" in text or "during the night" in text,
        })
        e = enemies[-1]
        # [choix] Pas d'apparition naturelle pour les ennemis manifestement mal classés : plus de 2000 PV sans « hardmode »,
        # plus de 30 000 PV sans « postml » (ennemis d'événements ou de boss inventés)
        # (sauf le Frozen Hell : il n'existe qu'après The Wall of Bronze, ce qui suffit comme garde)
        if e["zones"] != ["frozenhell"] and ((e["life"] > 2000 and not e["hardmode"]) or (e["life"] > 30000 and not e["postml"])):
            e["zones"] = []
    json.dump({"_doc": "Généré par tools/gen_enemies.py depuis wiki/, ne pas éditer.", "enemies": enemies},
              open(OUT, "w", encoding="utf-8", newline="\n"), ensure_ascii=False, indent=1)
    loc = {e["name"]: {"DisplayName": e["displayName"]} for e in enemies}
    with open(LOC, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(hjson.dumps(loc, indent="\t", ensure_ascii=False) + "\n")
    print(f"{len(enemies)} ennemis générés ({sum(1 for e in enemies if not e['zones'])} sans zone d'apparition)")


if __name__ == "__main__":
    main()
