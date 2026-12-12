"""Bannières des ennemis du mod (page Banners) -> Assets/WikiBanners/.

Pour chaque nom de ENEMIES (même liste et même ordre que Content/Items/WikiBanners.cs : l'ordre donne le style posé) :
  <Nom>Banner.png      icône de l'objet (sprite « X Banner.png » du wiki converti en vrai PNG) ;
  WikiBannerTile.png   toutes les bannières posées côte à côte, une colonne de 18 px par style, 3 cases de 16 px
                       séparées de 2 px (54 px de haut), d'après « X Banner (placed).png » (16 x 48). Sans image posée
                       sur le wiki : l'icône agrandie (plus proche voisin) à 16 px de large, collée en haut.

Textes : Localization/en-US/Mods.CalamityFandom.WikiBanners.hjson (nom = nom du wiki, infobulle de la page :
« Nearby players get a bonus against: [enemy name] », texte de Terraria).

Usage : python tools/gen_banners.py
"""
import os
import re

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SPRITES = os.path.join(ROOT, "fandom_sprites")
OUT = os.path.join(ROOT, "Assets", "WikiBanners")

ENEMIES = ["Angry Dog", "Aquatic Parasite", "Aquatic Seeker", "Armored Digger", "Blighted Eye", "Chasm Beast",
           "Cosmic Elemental", "Ogsculian Burrower", "Parasea", "Phantom Debris", "Sand Tortoise", "Sea Urchin",
           "Side Mollusk", "Sun Bat", "Wulfrum Mine", "Wulfrum Pylon", "Wulfrum Slime", "Secretary"]


def ident(name):
    return re.sub(r"[^A-Za-z0-9]", "", name)


def load(name):
    path = os.path.join(SPRITES, name.replace(" ", "_") + ".png")
    if not os.path.exists(path):
        return None
    im = Image.open(path)
    im.seek(0)
    return im.convert("RGBA")


def placed(enemy, icon):
    im = load(enemy + " Banner (placed)")
    if im is not None and im.size == (16, 48):
        return im
    full = Image.new("RGBA", (16, 48))
    w, h = icon.size
    big = icon.resize((16, min(48, round(h * 16 / w))), Image.NEAREST)
    full.alpha_composite(big, (0, 0))
    return full


def main():
    os.makedirs(OUT, exist_ok=True)
    sheet = Image.new("RGBA", (18 * len(ENEMIES), 54))
    generated = []
    for i, enemy in enumerate(ENEMIES):
        icon = load(enemy + " Banner")
        icon.save(os.path.join(OUT, ident(enemy) + "Banner.png"))
        if load(enemy + " Banner (placed)") is None:
            generated.append(enemy)
        p = placed(enemy, icon)
        for c in range(3):
            sheet.alpha_composite(p.crop((0, c * 16, 16, c * 16 + 16)), (i * 18, c * 18))
    sheet.save(os.path.join(OUT, "WikiBannerTile.png"))
    lines = ["{"]
    for enemy in ENEMIES:
        lines += [f"\t{ident(enemy)}Banner:", "\t{", f"\t\tDisplayName: {enemy} Banner",
                  f'\t\tTooltip: "{{$CommonItemTooltip.BannerBonus}}{enemy}"', "\t}"]
    lines.append("}")
    with open(os.path.join(ROOT, "Localization", "en-US", "Mods.CalamityFandom.WikiBanners.hjson"), "w",
              encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")
    print(f"{len(ENEMIES)} bannières -> {os.path.relpath(OUT, ROOT)} ; posées refaites depuis l'icône : {', '.join(generated)}")


if __name__ == "__main__":
    main()
