"""Masques et trophées des boss du mod (pages Boss Masks et Trophies) -> Assets/WikiTrophies/.

Pour chaque nom de MASKS / TROPHIES (doit correspondre à Content/Items/WikiTrophies.cs) :
  <Nom>.png        icône de l'objet (sprite du wiki converti en vrai PNG) ;
  <Nom>_Head.png   masques : planche de tête de 20 cases de 40 x 56, le masque posé comme ceux de Calamity
                   (centré en x = 20, bas en y = 32 ; cases 7-9 et 14-16 remontées de 2 px, pas de course) ;
  <Nom>_Tile.png   trophées : l'icône 32 x 32 centrée dans 3 x 3 cases de 16 px, découpée avec 2 px d'écart (54 x 54).

Sans sprite sur le wiki (PLACEHOLDERS) : sprite provisoire tiré de l'icône de carte du boss dans le mod
(`Content/NPCs/.../<Boss>_Head_Boss.png`) : masque = l'icône ramenée à 32 px au plus ; trophée = l'icône sur une plaque
de bois dessinée ici. Listés dans docs/SPRITES.md (à remplacer par de vrais sprites).

Textes : Localization/en-US/Mods.CalamityFandom.WikiTrophies.hjson (nom affiché = nom du wiki, sans infobulle).

Usage : python tools/gen_trophies.py
"""
import os
import re

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SPRITES = os.path.join(ROOT, "fandom_sprites")
OUT = os.path.join(ROOT, "Assets", "WikiTrophies")

MASKS = ["Astrageldon", "Carcinogen", "Ceasing Void", "Cumulomenace", "Derellect", "Dihydrogen Monoxide", "Garon",
         "Grand Thunder Cnidrion", "Hydrogen", "Hypnos", "Ionogen", "Jane Wulfrum", "John Wulfrum", "Oxygen", "Pandora",
         "Pathogen", "Phytogen", "Profusion", "Pyrogen", "Sigmund", "The Cauldron", "Wall of Bronze"]
TROPHIES = ["Astrageldon", "Carcinogen", "Ceasing Void", "Cumulomenace", "Derellect", "Dihydrogen", "Empyreon", "Garon", "Goozma",
            "Grand Thunder Cnidrion", "Hydrogen", "Hypnos", "Ionogen", "Jane Wulfrum", "John Wulfrum", "Olistene",
            "Oxygen", "Pandora", "Pathogen", "Phytogen", "Profusion", "Pyrogen", "Sigmund", "Starborn Moth",
            "The Cauldron", "The Forbidden Lantern", "Wall of Bronze", "Wulfrum Excavator"]
# objet -> icône de carte du boss dans le mod (objets sans sprite sur le wiki)
NPCS = os.path.join(ROOT, "Content", "NPCs")
PLACEHOLDERS = {
    "Carcinogen Trophy": "Carcinogen/Carcinogen", "Cumulomenace Mask": "Cumulomenace/Cumulomenace",
    "Cumulomenace Trophy": "Cumulomenace/Cumulomenace", "Dihydrogen Monoxide Mask": "Hydrogen/DihydrogenMonoxide",
    "Dihydrogen Trophy": "Hydrogen/DihydrogenMonoxide", "Empyreon Trophy": "Empyreon/Empyreon",
    "Garon Mask": "Garon/Garon", "Grand Thunder Cnidrion Mask": "GrandThunderCnidrion/GrandThunderCnidrion",
    "Grand Thunder Cnidrion Trophy": "GrandThunderCnidrion/GrandThunderCnidrion", "Hydrogen Trophy": "Hydrogen/Hydrogen",
    "Ionogen Trophy": "Ionogen/Ionogen", "Olistene Trophy": "Olistene/Olistene", "Oxygen Trophy": "Oxygen/Oxygen",
    "Pandora Mask": "Pandora/Pandora", "Pathogen Trophy": "Pathogen/Pathogen", "Phytogen Trophy": "Phytogen/Phytogen",
    "Profusion Mask": "Profusion/Profusion", "Sigmund Mask": "Sigmund/Sigmund", "Sigmund Trophy": "Sigmund/Sigmund",
    "The Cauldron Mask": "TheCauldron/TheCauldron",
}


def ident(name):
    return re.sub(r"[^A-Za-z0-9]", "", name)


def fit(im, size):
    """Réduit l'image (pixels nets) pour qu'elle tienne dans size x size ; jamais agrandie."""
    w, h = im.size
    k = min(1.0, size / w, size / h)
    return im if k == 1.0 else im.resize((max(1, round(w * k)), max(1, round(h * k))), Image.NEAREST)


def plaque(icon):
    """Trophée provisoire : plaque de bois 32 x 32 (bord sombre, biseau clair) et l'icône du boss par-dessus."""
    im = Image.new("RGBA", (32, 32))
    dark, mid, light = (74, 45, 25, 255), (128, 82, 46, 255), (166, 112, 66, 255)
    for x in range(2, 30):
        for y in range(2, 30):
            edge = x in (2, 29) or y in (2, 29)
            im.putpixel((x, y), dark if edge else (light if x == 3 or y == 3 else mid))
    icon = fit(icon, 24)
    w, h = icon.size
    im.alpha_composite(icon, ((32 - w) // 2, (32 - h) // 2))
    return im


def load(name):
    if name in PLACEHOLDERS:
        head = Image.open(os.path.join(NPCS, PLACEHOLDERS[name] + "_Head_Boss.png")).convert("RGBA")
        return fit(head, 32) if name.endswith("Mask") else plaque(head)
    path = os.path.join(SPRITES, name.replace(" ", "_") + ".png")
    im = Image.open(path)
    im.seek(0)
    return im.convert("RGBA")


def head_sheet(icon):
    w, h = icon.size
    sheet = Image.new("RGBA", (40, 56 * 20))
    x = max(0, 20 - w // 2)
    for i in range(20):
        up = 2 if i in (7, 8, 9, 14, 15, 16) else 0
        y = max(0, 32 - h - up)
        sheet.alpha_composite(icon, (x, i * 56 + y))
    return sheet


def tile_sheet(icon):
    full = Image.new("RGBA", (48, 48))
    w, h = icon.size
    full.alpha_composite(icon, ((48 - w) // 2, 48 - h if h > 48 else (48 - h) // 2))
    sheet = Image.new("RGBA", (54, 54))
    for cx in range(3):
        for cy in range(3):
            sheet.alpha_composite(full.crop((cx * 16, cy * 16, cx * 16 + 16, cy * 16 + 16)), (cx * 18, cy * 18))
    return sheet


def main():
    os.makedirs(OUT, exist_ok=True)
    for boss in MASKS:
        name = boss + " Mask"
        icon = load(name)
        icon.save(os.path.join(OUT, ident(name) + ".png"))
        head_sheet(icon).save(os.path.join(OUT, ident(name) + "_Head.png"))
    for boss in TROPHIES:
        name = boss + " Trophy"
        icon = load(name)
        icon.save(os.path.join(OUT, ident(name) + ".png"))
        tile_sheet(icon).save(os.path.join(OUT, ident(name) + "_Tile.png"))
    names = sorted([b + " Mask" for b in MASKS] + [b + " Trophy" for b in TROPHIES], key=ident)
    lines = ["{"]
    for n in names:
        lines += [f"\t{ident(n)}:", "\t{", f"\t\tDisplayName: {n}", '\t\tTooltip: ""', "\t}"]
    lines.append("}")
    with open(os.path.join(ROOT, "Localization", "en-US", "Mods.CalamityFandom.WikiTrophies.hjson"), "w",
              encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")
    print(f"{len(MASKS)} masques, {len(TROPHIES)} trophées -> {os.path.relpath(OUT, ROOT)}")


if __name__ == "__main__":
    main()
