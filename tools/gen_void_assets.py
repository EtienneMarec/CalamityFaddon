"""Textures de The Void (12/12) : Cave Entrance (tuile 4 × 4 + objet) et Pale Moss (mousse posée sur la Sallowrack).

Images du wiki (fandom_sprites/, du WebP) -> Assets/TheVoid/. La planche de la Pale Moss reprend la découpe des blocs
de tools/gen_items.py (bordures de l'image « (placed) » 3 × 3).
"""
import os
import sys

from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gen_items import build_tile  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "fandom_sprites")
OUT = os.path.join(ROOT, "Assets", "TheVoid")


def main():
    os.makedirs(OUT, exist_ok=True)
    entrance = Image.open(os.path.join(SRC, "Cave_Entrance.png")).convert("RGBA")
    sheet = Image.new("RGBA", (4 * 18, 4 * 18))
    for x in range(4):
        for y in range(4):
            sheet.paste(entrance.crop((x * 16, y * 16, x * 16 + 16, y * 16 + 16)), (x * 18, y * 18))
    sheet.save(os.path.join(OUT, "CaveEntranceTile.png"))
    entrance.resize((32, 32), Image.NEAREST).save(os.path.join(OUT, "CaveEntrance.png"))
    color = build_tile(os.path.join(SRC, "Pale_Moss_(placed).png"), os.path.join(OUT, "PaleMossTile.png"), False)
    Image.open(os.path.join(SRC, "Pale_Moss.png")).convert("RGBA").save(os.path.join(OUT, "PaleMoss.png"))
    print("Assets/TheVoid : Cave Entrance, Pale Moss (couleur de carte %s)" % color)


if __name__ == "__main__":
    main()
