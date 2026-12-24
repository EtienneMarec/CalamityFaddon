"""Génère les objets « simples » du wiki (matériaux d'artisanat) sans écrire de classe C# pour chacun.

Pour chaque page de matériau absente de Calamity :
  - sprite converti en PNG dans Assets/WikiItems/<Nom>.png (animé : frames empilées verticalement) ;
  - entrée dans WikiData/items.json (rareté, prix, pile, animation) ;
  - nom et infobulle dans Localization/en-US/Mods.CalamityFandom.WikiItems.hjson.
Content/Items/WikiMaterial.cs crée un objet par entrée au chargement du mod. Le système de recettes les trouve ensuite
par leur nom comme n'importe quel objet.

Usage : python tools/gen_items.py   (après wiki_index.py)
"""
import json
import math
import shutil
import os
import random
import re
import sys

import hjson
from PIL import Image, ImageSequence

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, SPRITES  # noqa: E402

CUSTOM = os.path.join(ROOT, "wiki_sprites_custom")
from gen_stats import number, sell_copper  # noqa: E402
from gen_localization import flatten_file  # noqa: E402

OUT = os.path.join(ROOT, "WikiData", "items.json")
ASSETS = os.path.join(ROOT, "Assets", "WikiItems")
LOC = os.path.join(ROOT, "Localization", "en-US", "Mods.CalamityFandom.WikiItems.hjson")
# Aliments (24/10) : potions du wiki dont le buff est un buff de nourriture vanilla -> objet à manger généré
FOOD_BUFFS = {"well fed": "WellFed", "plenty satisfied": "WellFed2", "exquisitely stuffed": "WellFed3"}
DURATION_UNITS = {"second": 1, "minute": 60, "hour": 3600, "day": 86400}


def duration_seconds(raw):
    """« 4 minutes », « 4 hours », « 22 days » -> secondes (None si illisible)."""
    m = re.match(r"\s*([\d.]+)\s*(second|minute|hour|day)s?", raw or "", re.I)
    return int(float(m.group(1)) * DURATION_UNITS[m.group(2).lower()]) if m else None


# Pages marquées « old content » mais inventées (créées en 2023) : traitées comme du contenu normal [validé 09/12]
INVENTED_HISTORICAL = set(json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "historical_invented.json"),
                                         encoding="utf-8"))["pages"])
# Blocs écrits à la main (classe C#, comportement propre) : jamais générés (18/12, Content/Tiles/Caelus/CaelusOres.cs)
HANDWRITTEN = {"Pitchblende", "Primordial Ore", "Frigid Bar",
               # Accessoires de Content/Items/Accessories/Lot1222/ (22/12)
               "Architect Whirlhammer", "Illucenic Eye", "Eye of Architectory", "Astral Pearl", "Glittering Astral Eye",
               "Astral Arcanoid Base", "Lunar Arcanoid Base", "Godterminal Arcanoid Base"}
MATERIAL_TYPES = {"crafting material", "crafting materials", "bar", "soul", "energy source"}  # Char Matter : énergie de Draedon
MAX_SPRITE = 96  # au-delà, réduction par un facteur entier (illustrations du wiki, ex. « Mars Bars »)
# Objets dessinés (et ramassables) en plus grand au sol, d'après une image du wiki (décision du 22/10, docs/decisions.md).
# Version détaillée facultative : wiki_sprites_custom/<titre> (world).png -> Assets/WikiItems/<Nom>_World.png
WORLD_SCALE = {
    "Yharim Bar": 16,  # « Yharimbaringame.png » (« The item in-game ») : ~480 px de large pour un sprite de 30
}


def internal_name(title, used):
    words = re.findall(r"[A-Za-z0-9]+", title.replace("'", ""))
    name = "".join(w[:1].upper() + w[1:] for w in words) or "Item"
    if name[0].isdigit():
        name = "W" + name
    base, n = name, 2
    while name.lower() in used:
        name = f"{base}{n}"
        n += 1
    used.add(name.lower())
    return name


def clean_text(raw):
    t = raw or ""
    t = re.sub(r"<!--.*?-->", "", t, flags=re.S)
    t = re.sub(r"<br\s*/?>", "\n", t, flags=re.I)
    t = re.sub(r"\{\{\s*color\s*\|([^|}]*)\|\s*#?([0-9A-Fa-f]{6})\s*\}\}", r"[c/\2:\1]", t)  # couleur conservée
    t = re.sub(r"\{\{\s*color\s*\|([^|}]*)\|[^}]*\}\}", r"\1", t)
    t = re.sub(r"\[\[(?:[^\]|]*\|)?([^\]]*)\]\]", r"\1", t)
    t = re.sub(r"\{\{[^}]*\}\}", "", t)
    t = re.sub(r"'''?", "", t)
    t = re.sub(r"<[^>]+>", "", t)
    return "\n".join(line.strip() for line in t.splitlines() if line.strip())


def sprite_file(page):
    """Chemin du sprite : d'abord wiki_sprites_custom/<titre>.png (sprites faits par l'utilisateur, voir
    docs/SPRITES.md), puis l'image indiquée par l'infobox, puis celle trouvée par wiki_index.py."""
    for title in (page["title"], re.sub(r"\s*\([^)]*\)$", "", page["title"])):
        custom = os.path.join(CUSTOM, title + ".png")
        if os.path.exists(custom):
            return custom
    image = (page["fields"].get("image") or "").strip()
    if image:
        candidate = image.replace("[[File:", "").split("|")[0].strip(" ]").replace(" ", "_")
        if os.path.exists(os.path.join(SPRITES, candidate)):
            return os.path.join(SPRITES, candidate)
    return os.path.join(SPRITES, page["sprite"]) if page.get("sprite") else None


def convert(src, dest):
    """WebP (fixe ou animé) -> PNG ; renvoie (largeur, hauteur d'une frame, nombre de frames, ticks par frame)."""
    img = Image.open(src)
    frames = [f.convert("RGBA") for f in ImageSequence.Iterator(img)]
    # Les frames identiques successives (GIF ralenti) ne servent à rien
    unique = [frames[0]] + [f for prev, f in zip(frames, frames[1:]) if f.tobytes() != prev.tobytes()]
    w, h = unique[0].size
    factor = 1
    while max(w, h) / factor > MAX_SPRITE:
        factor += 1
    if factor > 1:
        w, h = w // factor, h // factor
        unique = [f.resize((w, h), Image.NEAREST) for f in unique]
    sheet = Image.new("RGBA", (w, h * len(unique)), (0, 0, 0, 0))
    for i, f in enumerate(unique):
        sheet.paste(f, (0, i * h))
    sheet.save(dest, "PNG")
    duration = img.info.get("duration") or 80
    ticks = max(1, round(duration / (1000 / 60)))
    return w, h, len(unique), ticks


TILES = os.path.join(ROOT, "Assets", "WikiTiles")
WALLS = os.path.join(ROOT, "Assets", "WikiWalls")


def placed_sprite(title):
    """Image « <titre> (placed) » du wiki : 3 × 3 blocs posés (48 × 48), ou None."""
    path = os.path.join(SPRITES, title.replace(" ", "_") + "_(placed).png")
    return path if os.path.exists(path) else None


# Cases de la planche standard des blocs (WorldGen.TileFrame, vérifié sur les planches de Calamity) -> côtés exposés
# (haut, bas, gauche, droite). Les autres cases (variantes de coins intérieurs, fusion avec la terre) reprennent le bloc
# du milieu.
FRAME_EXPOSURE = {}
for _v in range(3):
    FRAME_EXPOSURE[(1 + _v, 1)] = (0, 0, 0, 0)          # entouré
    FRAME_EXPOSURE[(1 + _v, 0)] = (1, 0, 0, 0)          # bord du haut
    FRAME_EXPOSURE[(1 + _v, 2)] = (0, 1, 0, 0)          # bord du bas
    FRAME_EXPOSURE[(0, _v)] = (0, 0, 1, 0)              # bord gauche
    FRAME_EXPOSURE[(4, _v)] = (0, 0, 0, 1)              # bord droit
    FRAME_EXPOSURE[(2 * _v, 3)] = (1, 0, 1, 0)          # coin haut gauche
    FRAME_EXPOSURE[(2 * _v + 1, 3)] = (1, 0, 0, 1)      # coin haut droit
    FRAME_EXPOSURE[(2 * _v, 4)] = (0, 1, 1, 0)          # coin bas gauche
    FRAME_EXPOSURE[(2 * _v + 1, 4)] = (0, 1, 0, 1)      # coin bas droit
    FRAME_EXPOSURE[(5, _v)] = (0, 0, 1, 1)              # colonne
    FRAME_EXPOSURE[(6 + _v, 4)] = (1, 1, 0, 0)          # ligne
    FRAME_EXPOSURE[(6 + _v, 0)] = (1, 0, 1, 1)          # haut d'une colonne
    FRAME_EXPOSURE[(6 + _v, 3)] = (0, 1, 1, 1)          # bas d'une colonne
    FRAME_EXPOSURE[(9, _v)] = (1, 1, 1, 0)              # bout gauche d'une ligne
    FRAME_EXPOSURE[(12, _v)] = (1, 1, 0, 1)             # bout droit d'une ligne
    FRAME_EXPOSURE[(9 + _v, 3)] = (1, 1, 1, 1)          # bloc seul


def framed_block(blocks, exposure):
    """Case 16 × 16 d'un bloc aux côtés exposés donnés, faite de quatre quarts de 8 px : chaque quart vient du bloc de
    l'image 3 × 3 du wiki qui a les mêmes côtés exposés de ce côté-là (coin, bord ou milieu)."""
    top, bottom, left, right = exposure
    cell = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
    for qx, qy, vert, horiz in ((0, 0, top, left), (1, 0, top, right), (0, 1, bottom, left), (1, 1, bottom, right)):
        bx = (0 if qx == 0 else 2) if horiz else 1
        by = (0 if qy == 0 else 2) if vert else 1
        cell.paste(blocks[by][bx].crop((qx * 8, qy * 8, qx * 8 + 8, qy * 8 + 8)), (qx * 8, qy * 8))
    return cell


def build_tile(src, dest, bar):
    """Texture de tuile tirée de l'image « (placed) » du wiki (3 × 3 blocs posés, avec leurs bordures).
    Barre : le bloc du milieu, image 16 × 16 (tuile 1 × 1 comme les barres de métal). Bloc : planche standard 288 × 270
    (cases de 18 px) ; chaque case est recomposée avec les bordures de l'image (coins, bords) selon ses côtés exposés
    (FRAME_EXPOSURE), les cases sans équivalent reprennent le bloc du milieu. Renvoie la couleur moyenne (carte)."""
    img = Image.open(src)
    img = next(ImageSequence.Iterator(img)).convert("RGBA")
    tw, th = img.width // 3, img.height // 3
    blocks = [[img.crop((x * tw, y * th, (x + 1) * tw, (y + 1) * th)).resize((16, 16), Image.NEAREST) for x in range(3)]
              for y in range(3)]
    center = blocks[1][1]
    if bar:
        center.save(dest, "PNG")
    else:
        sheet = Image.new("RGBA", (288, 270), (0, 0, 0, 0))
        for x in range(16):
            for y in range(15):
                exposure = FRAME_EXPOSURE.get((x, y))
                sheet.paste(framed_block(blocks, exposure) if exposure else center, (x * 18, y * 18))
        sheet.save(dest, "PNG")
    pixels = [p for p in center.getdata() if p[3] > 128] or [(128, 128, 128, 255)]
    return [sum(p[i] for p in pixels) // len(pixels) for i in range(3)]


def provisional_blocks(icon, frame_height, kind, dest):
    """Image « (placed) » provisoire d'un objet « placeable » que le wiki ne montre pas posé, tirée de son icône :
    barre = icône réduite à 16 × 16, posée en bas ; brique = rangs de briques ; minerai = pierre aux couleurs de l'icône."""
    img = Image.open(icon).convert("RGBA")
    img = img.crop((0, 0, img.width, frame_height))
    img = img.crop(img.getbbox())
    out = Image.new("RGBA", (48, 48), (0, 0, 0, 0))
    if kind == "bar":
        scale = min(16 / img.width, 16 / img.height, 1)
        small = img.resize((max(1, round(img.width * scale)), max(1, round(img.height * scale))), Image.NEAREST)
        cell = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
        cell.paste(small, ((16 - small.width) // 2, 16 - small.height))
        for x in range(3):
            for y in range(3):
                out.paste(cell, (x * 16, y * 16))
    elif kind == "brick":
        # Rangs de briques de 16 × 8 px décalés, aux couleurs de l'icône
        palette = sorted((p[:3] for p in img.getdata() if p[3] > 128), key=sum)
        shade = lambda q: palette[int(q * (len(palette) - 1))]  # noqa: E731
        for x in range(24):
            for y in range(24):
                bx, by = (x + 4 * (y // 4 % 2)) % 8, y % 4
                color = shade(0.12) if bx == 7 or by == 3 or x in (0, 23) or y in (0, 23) else shade(0.9 if by == 0 else 0.6)
                out.paste((*color, 255), (2 * x, 2 * y, 2 * x + 2, 2 * y + 2))
    else:
        palette = sorted((p[:3] for p in img.getdata() if p[3] > 128), key=sum)
        shade = lambda q: palette[min(len(palette) - 1, int(q * len(palette)))]  # noqa: E731
        rock = [tuple((c + 2 * g) // 3 for c in shade(0.3)) for g in (52, 60, 70)]
        rng = random.Random(os.path.basename(dest))
        # Un ou deux éclats par bloc : le bloc du milieu sert à l'intérieur des filons
        spots = [(8 * bx + rng.uniform(1.5, 6.5), 8 * by + rng.uniform(1.5, 6.5), rng.choice((2, 2.4, 2.8)))
                 for bx in range(3) for by in range(3) for _ in range(rng.choice((1, 2)))]
        for x in range(24):
            for y in range(24):
                near = min(math.hypot(x - sx, y - sy) / r for sx, sy, r in spots)
                color = shade(0.95 - 0.5 * near + rng.uniform(-0.08, 0.04)) if near < 1 else rng.choice(rock)
                if x in (0, 23) or y in (0, 23):
                    color = tuple(c // 2 for c in color)
                out.paste((*color, 255), (2 * x, 2 * y, 2 * x + 2, 2 * y + 2))
    out.save(dest, "PNG")
    return dest


def framed_wall(img, n, exposure):
    """Case 32 × 32 d'un mur aux côtés exposés donnés. L'image du wiki montre n × n murs posés (16 px chacun) entourés de
    leur débord de 8 px : chaque quart de 16 px de la case (8 px de débord + 8 px de mur) vient du mur de l'image qui a le
    même côté exposé (bord) ou un voisin de ce côté (intérieur) ; le débord n'est gardé que du côté exposé (vers un voisin,
    c'est lui qui se dessine), comme dans les planches de murs de Terraria."""
    top, bottom, left, right = exposure
    cell = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    for qx, qy, vert, horiz in ((0, 0, top, left), (1, 0, top, right), (0, 1, bottom, left), (1, 1, bottom, right)):
        gx = (0 if horiz else 1) if qx == 0 else (n - 1 if horiz else n - 2)
        gy = (0 if vert else 1) if qy == 0 else (n - 1 if vert else n - 2)
        x0, y0 = 16 * gx + 16 * qx, 16 * gy + 16 * qy
        quad = img.crop((x0, y0, x0 + 16, y0 + 16))
        for y in range(16):
            for x in range(16):
                overhang_y = y < 8 if qy == 0 else y >= 8
                overhang_x = x < 8 if qx == 0 else x >= 8
                if (overhang_y and not vert) or (overhang_x and not horiz):
                    quad.putpixel((x, y), (0, 0, 0, 0))
        cell.alpha_composite(quad, (qx * 16, qy * 16))
    return cell


def build_wall(src, dest):
    """Planche de mur (468 × 180, cases de 32 px espacées de 36, même disposition que les blocs : FRAME_EXPOSURE) tirée
    de l'image « (placed) » du wiki (n × n murs posés + 8 px de débord autour : 64 px pour 3 × 3, 48 px pour 2 × 2) :
    chaque case est recomposée avec les bords de l'image selon ses côtés exposés (framed_wall) ; les cases sans équivalent
    reprennent un mur entouré. Renvoie la couleur moyenne (carte)."""
    img = next(ImageSequence.Iterator(Image.open(src))).convert("RGBA")
    n = max(2, round((max(img.width, img.height) - 16) / 16))
    size = 16 * n + 16
    if img.size != (size, size):
        padded = Image.new("RGBA", (size, size), (0, 0, 0, 0))
        padded.alpha_composite(img, ((size - img.width) // 2, (size - img.height) // 2))
        img = padded
    center = framed_wall(img, n, (0, 0, 0, 0))
    sheet = Image.new("RGBA", (468, 180), (0, 0, 0, 0))
    for x in range(13):
        for y in range(5):
            exposure = FRAME_EXPOSURE.get((x, y))
            sheet.paste(framed_wall(img, n, exposure) if exposure else center, (x * 36, y * 36))
    sheet.save(dest, "PNG")
    center = img.crop((8, 8, size - 8, size - 8))
    pixels = [p for p in center.getdata() if p[3] > 128] or [(128, 128, 128, 255)]
    return [sum(p[i] for p in pixels) // len(pixels) for i in range(3)]


def convert_world(src, dest, size):
    """Version géante dessinée au sol (wiki_sprites_custom/<titre> (world).png, détourée par l'utilisateur) : recadrée
    sur sa partie visible et mise à la taille de la hitbox au sol."""
    img = Image.open(src).convert("RGBA")
    img = img.crop(img.getchannel("A").getbbox())
    img.resize(size, Image.LANCZOS).save(dest, "PNG")


# Matériaux qui ont leur propre classe (TheBigCheese.cs, CaelusRules.cs)
OWN_CLASS = {"Gouda Job", "Bygone Chassis"}


def group_pages(index):
    """Pages à plusieurs infobox d'objets (Flah Bricks, Compressed Stone Blocks, 20/11) : une fausse page par infobox,
    pour les objets qui n'ont pas leur propre page (leurs titres redirigent vers la page de groupe)."""
    out = []
    for page in index.values():
        if page.get("kind") != "content" or page.get("status") != "new":
            continue
        text = open(os.path.join(ROOT, "wiki", "Main", page["file"]), encoding="utf-8", errors="replace").read()
        boxes = re.findall(r"\{\{item infobox\n(.*?)\n\}\}", text, re.S)
        if len(boxes) < 2:
            continue
        for box in boxes:
            fields = dict((m.group(1).strip(), m.group(2).strip()) for m in re.finditer(r"^\|\s*(\w+)\s*=\s*(.*)$", box, re.M))
            name = fields.get("name")
            if not name or (name in index and index[name].get("kind") == "content"):
                continue
            fields.setdefault("image", name + ".png")  # sans image dans l'infobox : celle du nom
            out.append({"title": name, "status": "new", "kind": "content", "infobox": "item infobox",
                        "type": fields.get("type", ""), "fields": fields, "file": page["file"]})
    return out


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    os.makedirs(ASSETS, exist_ok=True)
    shutil.rmtree(TILES, ignore_errors=True)
    os.makedirs(TILES)
    shutil.rmtree(WALLS, ignore_errors=True)
    os.makedirs(WALLS)
    used ={"zweihandromeda", "stratusstar", "zweihandromedaswing", "wikimaterial"}
    # Les barres sont des « Block » sur le wiki (elles se posent) : prises comme matériaux si une recette les utilise
    recipes = json.load(open(os.path.join(ROOT, "WikiData", "recipes.json"), encoding="utf-8"))["recipes"]
    ingredients = {n.lower() for r in recipes for i in r["ingredients"] for n in i["items"]}
    # Blocs qu'une recette du wiki fabrique (briques, 20/11) : posables si le wiki montre le bloc posé
    crafted = {r["result"].lower() for r in recipes}
    # ... ou si le butin du wiki les donne (Antlion Ore, lâché par les Antlions), sauf contenu historique
    loot_path = os.path.join(ROOT, "WikiData", "loot.json")
    dropped = set()
    if os.path.exists(loot_path):
        loot = json.load(open(loot_path, encoding="utf-8"))
        dropped = {d["item"].lower() for v in loot["npcs"].values() for d in v["drops"]}
        dropped |= {d["item"].lower() for d in loot.get("generic", [])}
    items, loc = [], {}
    for page in sorted(list(index.values()) + group_pages(index), key=lambda p: p["title"]):
        if page["title"] in OWN_CLASS:
            continue
        if page.get("status") != "new" or page.get("kind") != "content" or not page.get("infobox", "").startswith("item") \
                or page["title"] in HANDWRITTEN:
            continue
        kind = (page.get("type") or "").strip().lower().rstrip(".")
        food = FOOD_BUFFS.get(clean_text(page["fields"].get("buff")).lower()) if kind == "potion" else None
        seconds = duration_seconds(page["fields"].get("duration")) if food else None
        if food and not seconds:
            food = None
        title_lower = page["title"].lower()
        from_loot = kind == "block" and title_lower not in ingredients and title_lower in dropped
        # Murs du wiki (02/11) : tous ceux dont le wiki montre le mur posé
        wall = kind == "wall" and placed_sprite(re.sub(r"\s*\([^)]*\)$", "", page["title"])) is not None
        # Objets « Item » de la chaîne de la Flah (19/11) : matériaux s'ils servent à une recette ou se disent matériau
        plain_item = kind == "item" and ("crafting material" in (page["fields"].get("type2") or "").lower() or title_lower in ingredients)
        crafted_block = kind == "block" and title_lower in crafted and placed_sprite(re.sub(r"\s*\([^)]*\)$", "", page["title"])) is not None
        # Barre fabriquée sans image posée (Antlion Bar, 03/12) : matériau qui ne se pose pas
        crafted_bar = kind == "block" and "bar" in (page["fields"].get("type2") or "").lower() and title_lower in crafted
        # Blocs de biomes que le mod ne génère pas encore (Plagued Jungle, Baron Strait..., 20/11) : posables, sans source
        # pour l'instant ; pas les blocs d'anciennes versions
        page_text = open(os.path.join(ROOT, "wiki", "Main", page["file"]), encoding="utf-8", errors="replace").read().lower()
        # Bandeau « old content » sur une page inventée en 2023 (Skylac Crystal, Darksand...) : se fait quand même (09/12)
        historical = "{{historical" in page_text and page["title"] not in INVENTED_HISTORICAL
        biome_block = kind == "block" and not historical and placed_sprite(re.sub(r"\s*\([^)]*\)$", "", page["title"])) is not None
        if kind not in MATERIAL_TYPES and not food and not (kind == "block" and title_lower in ingredients) and not from_loot and not wall and not plain_item and not crafted_block and not crafted_bar and not biome_block:
            continue
        if from_loot and historical:
            continue  # bloc d'une ancienne version (Frigid Bar), seulement cité par le butin : pas recréé
        sprite = sprite_file(page)
        if not sprite and not wall:
            continue
        f = page["fields"]
        title = re.sub(r"\s*\([^)]*\)$", "", page["title"])  # « Stardust (material) » -> « Stardust »
        name = internal_name(title, used)
        if sprite:
            w, h, frames, ticks = convert(sprite, os.path.join(ASSETS, name + ".png"))
        else:
            # Mur sans icône sur le wiki (Mossy Gravel Wall) : carré de 24 px pris au milieu du mur posé, comme les icônes
            # de murs du jeu
            img = next(ImageSequence.Iterator(Image.open(placed_sprite(title)))).convert("RGBA")
            left, top = (img.width - 24) // 2, (img.height - 24) // 2
            img.crop((left, top, left + 24, top + 24)).save(os.path.join(ASSETS, name + ".png"), "PNG")
            w, h, frames, ticks = 24, 24, 1, 5
        rare = number(f.get("rare"))
        stack = number(f.get("stack"))
        copper = sell_copper(f.get("sell"))
        items.append({
            "name": name,
            "displayName": title,
            "page": page["file"],
            "width": w, "height": h, "frames": frames, "ticksPerFrame": ticks,
            "rare": int(rare) if rare is not None and -13 <= rare <= 17 else 0,
            "maxStack": int(min(max(stack or 9999, 1), 9999)),
            "value": copper * 5 if copper is not None else 0,
        })
        # Bloc ou barre qui se pose (« Block » sur le wiki) : tuile générée si le wiki montre le bloc posé
        types = f"{kind} {(f.get('type2') or '').lower()}"
        placeable = (f.get("placeable") or "").strip().lower() == "yes" and not food and not wall
        placed = placed_sprite(title) if "block" in types or placeable else None
        bar = "bar" in types or title.lower().endswith(" bar") or title.startswith("Refined ") or title == "Strange Matter"
        if placeable and not placed:
            look = "bar" if bar else "brick" if title.endswith(" Brick") else "ore"
            placed = provisional_blocks(os.path.join(ASSETS, name + ".png"), h, look, os.path.join(TILES, name + ".png"))
        if placed:
            items[-1]["tile"] = "bar" if bar else "block"
            items[-1]["mapColor"] = build_tile(placed, os.path.join(TILES, name + ".png"), bar)
        if wall:
            items[-1]["wall"] = True
            items[-1]["mapColor"] = build_wall(placed_sprite(title), os.path.join(WALLS, name + ".png"))
        if food:
            use = number(f.get("use"))
            items[-1].update({"foodBuff": food, "foodSeconds": seconds, "useTime": int(use) if use else 17})
        if title in WORLD_SCALE:
            items[-1]["worldScale"] = WORLD_SCALE[title]
            world = os.path.join(CUSTOM, title + " (world).png")
            if os.path.exists(world):
                scale = WORLD_SCALE[title]
                convert_world(world, os.path.join(ASSETS, name + "_World.png"), (w * scale, h * scale))
                items[-1]["worldTexture"] = True
        entry = {"DisplayName": title}
        tooltip = clean_text(f.get("tooltip"))
        if food and tooltip:
            # Terraria ajoute lui-même cette ligne aux aliments en Expert (le wiki l'a recopiée d'une capture Expert)
            tooltip = "\n".join(l for l in tooltip.split("\n") if l.strip().lower() != "increases life regeneration")
        entry["Tooltip"] = tooltip if tooltip else ""
        loc[name] = entry

    wings = build_wings(index, used, loc)

    with open(OUT, "w", encoding="utf-8") as fh:
        json.dump({"_generated_by": "tools/gen_items.py", "materials": items, "wings": wings}, fh, ensure_ascii=False, indent=1)
    # tModLoader reformate ce fichier à son chargement : on ne le réécrit que si le contenu change vraiment
    if not os.path.exists(LOC) or flatten_file(LOC) != {f"{k}.{f}": v for k, e in loc.items() for f, v in e.items()}:
        with open(LOC, "w", encoding="utf-8") as fh:
            fh.write(hjson.dumps(loc, indent="\t", ensure_ascii=False) + "\n")
    # Sprites d'objets qui ne sont plus générés
    names = {i["name"] + ".png" for i in items} | {i["name"] + "_World.png" for i in items if i.get("worldTexture")}
    names |= {w["name"] + ".png" for w in wings} | {w["name"] + "_Wings.png" for w in wings}
    for stale in set(os.listdir(ASSETS)) - names:
        os.remove(os.path.join(ASSETS, stale))
    print(f"{len(items)} matériaux générés ({sum(i['frames'] > 1 for i in items)} animés, {sum(1 for i in items if i.get('tile'))} posables, {sum(1 for i in items if i.get('wall'))} murs), {len(wings)} ailes "
          f"({sum(1 for w in wings if not w['equipSprite'])} sans image portée)")


# Ailes (24/10) : coverings du wiki dont l'infobulle donne les stats de vol. Vitesse verticale : mots du wiki traduits en
# réglages de VerticalWingSpeeds dans Content/Items/WikiWings.cs ([choix], docs/decisions.md).
WING_STAT = {
    "horizontal": r"horizontal speed:\s*([\d.]+)",
    "acceleration": r"acceleration multiplier:\s*([\d.]+)",
    "flight": r"flight time:\s*([\d.]+|\{\{infinity\}\})",
    "vertical": r"(average|good|great|excellent) vertical speed",
}
# Lignes de stats en plus, traduites quand elles sont simples ; les autres restent dans « todo »
WING_EXTRAS = [
    (r"^\+?(\d+)% (?:increased )?movement speed$", "moveSpeed"),
    (r"^(\d+)% increased jump speed$", "jumpSpeed"),
    (r"^(\d+)% increased damage$", "damage"),
    (r"^(\d+) defense$", "defense"),
]


# Ailes portées : les images « (equipped) » du wiki montrent le personnage avec ses ailes. On l'efface (sa palette, autour
# de sa position trouvée par comparaison avec un personnage de référence) et on recentre l'image sur le point où Terraria
# accroche les ailes : 9 px derrière le centre du joueur, 19 px au-dessus du sol (PlayerDrawLayers.DrawPlayer_09_Wings).
_player_ref = None


def player_reference():
    """Personnage seul (30×48) : pixel le plus fréquent des images « (equipped) » de cette taille, et sa palette."""
    global _player_ref
    if _player_ref is None:
        import collections
        import glob
        images = []
        for path in glob.glob(os.path.join(SPRITES, "*_(equipped).png")):
            try:
                images.append(Image.open(path).convert("RGBA"))
            except OSError:
                continue
        same = [im for im in images if im.size == (30, 48)]
        ref = Image.new("RGBA", (30, 48), (0, 0, 0, 0))
        for y in range(48):
            for x in range(30):
                color, count = collections.Counter(im.getpixel((x, y)) for im in same).most_common(1)[0]
                if count >= len(same) // 2:
                    ref.putpixel((x, y), color)
        palette = {c for c in ref.getdata() if c[3]}
        seen = collections.Counter()
        for im in images:
            seen.update({c for c in im.getdata() if c[3]})
        palette |= {c for c, k in seen.items() if k >= 15}
        _player_ref = (ref, palette)
    return _player_ref


# Point d'accroche des ailes dans l'image de référence : centre du joueur x = 16, pieds sur la ligne 47
WING_ANCHOR = (16 - 9, 48 - 19)


def strip_player(frame):
    """Efface le personnage d'une image d'ailes portées et la recentre sur le point d'accroche des ailes."""
    ref, palette = player_reference()
    R, P = ref.load(), frame.load()
    W, H = frame.size
    best = (-1, 0, 0)
    for dy in range(-10, H - 38):
        for dx in range(-10, W - 20):
            match = sum(1 for y in range(0, 48, 2) for x in range(0, 30, 2)
                        if R[x, y][3] and 0 <= x + dx < W and 0 <= y + dy < H and P[x + dx, y + dy] == R[x, y])
            if match > best[0]:
                best = (match, dx, dy)
    _, dx, dy = best
    out = frame.copy()
    O = out.load()
    for y in range(max(0, dy - 4), min(H, dy + 52)):
        for x in range(max(0, dx - 4), min(W, dx + 34)):
            if P[x, y][3] and P[x, y] in palette:
                O[x, y] = (0, 0, 0, 0)
    cx, cy = dx + WING_ANCHOR[0], dy + WING_ANCHOR[1]
    half_w, half_h = max(cx, W - cx), max(cy, H - cy)
    centered = Image.new("RGBA", (2 * half_w, 2 * half_h), (0, 0, 0, 0))
    centered.paste(out, (half_w - cx, half_h - cy))
    return centered


def build_wings(index, used, loc):
    wings = []
    for page in sorted(index.values(), key=lambda p: p["title"]):
        f = page.get("fields") or {}
        tooltip = f.get("tooltip") or ""
        if page.get("status") != "new" or not page.get("infobox", "").startswith("item") or "flight time" not in tooltip.lower():
            continue
        stats = {k: re.search(p, tooltip, re.I) for k, p in WING_STAT.items()}
        if not (stats["horizontal"] and stats["acceleration"] and stats["flight"]):
            continue
        sprite = sprite_file(page)
        if not sprite:
            continue
        title = page["title"]
        name = internal_name(title, used)
        w, h, _, _ = convert(sprite, os.path.join(ASSETS, name + ".png"))
        # Image portée (une seule pose sur le wiki, personnage effacé) : planche de 4 images identiques, comme les ailes de Terraria
        base = os.path.splitext(os.path.basename(sprite))[0]
        equipped = os.path.join(SPRITES, base + "_(equipped).png")
        equip_sprite = os.path.exists(equipped)
        frame = strip_player(Image.open(equipped).convert("RGBA")) if equip_sprite else Image.new("RGBA", (2, 2), (0, 0, 0, 0))
        sheet = Image.new("RGBA", (frame.width, frame.height * 4), (0, 0, 0, 0))
        for i in range(4):
            sheet.paste(frame, (0, i * frame.height))
        sheet.save(os.path.join(ASSETS, name + "_Wings.png"), "PNG")
        flight = stats["flight"].group(1)
        extras, todo = [], []
        for line in re.split(r"<br\s*/?>", tooltip):
            line = clean_text(line).strip()
            low = line.lower()
            if not line or any(re.search(p, line, re.I) for p in WING_STAT.values()):
                continue
            for pattern, kind in WING_EXTRAS:
                m = re.match(pattern, low)
                if m:
                    extras.append({"type": kind, "value": int(m.group(1))})
                    break
            else:
                todo.append(line)
        rare, copper = number(f.get("rare")), sell_copper(f.get("sell"))
        wings.append({
            "name": name, "displayName": title, "page": page["file"], "width": w, "height": h,
            "rare": int(rare) if rare is not None and -13 <= rare <= 17 else 0,
            "value": copper * 5 if copper is not None else 0,
            "horizontal": float(stats["horizontal"].group(1)), "acceleration": float(stats["acceleration"].group(1)),
            "flightTime": -1 if "infinity" in flight else int(float(flight)),
            "vertical": stats["vertical"].group(1).lower() if stats["vertical"] else "average",
            "extras": extras, "todo": todo, "equipSprite": equip_sprite,
        })
        loc[name] = {"DisplayName": title, "Tooltip": clean_text(tooltip) or ""}
    return wings


if __name__ == "__main__":
    main()
