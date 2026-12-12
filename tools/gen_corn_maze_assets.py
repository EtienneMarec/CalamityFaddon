"""Textures du Bloody Corn Maze (12/12) : Blood Corn (tuile 1 × 3, image du wiki BloodCornStalk.png de 18 × 48) et
ancre transparente du Ravager désactivé du Judgement Hall (dessiné avec la texture de Calamity).

Images du wiki (fandom_sprites/, du WebP) -> Assets/CornMaze/.
"""
import os

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "fandom_sprites")
OUT = os.path.join(ROOT, "Assets", "CornMaze")


def main():
    os.makedirs(OUT, exist_ok=True)
    stalk = Image.open(os.path.join(SRC, "BloodCornStalk.png")).convert("RGBA")
    # Cases de 18 × 16 (largeur 18 comme l'image), 2 px entre les lignes
    sheet = Image.new("RGBA", (18, 3 * 18 - 2))
    for row in range(3):
        sheet.paste(stalk.crop((0, row * 16, 18, row * 16 + 16)), (0, row * 18))
    sheet.save(os.path.join(OUT, "BloodCornTile.png"))
    Image.new("RGBA", (16, 16)).save(os.path.join(OUT, "DeactivatedRavagerTile.png"))
    print("Assets/CornMaze : Blood Corn, ancre du Ravager")


if __name__ == "__main__":
    main()
