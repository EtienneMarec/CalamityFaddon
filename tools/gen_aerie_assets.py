"""Sprites provisoires de la Dragon's Aerie (14/12, aucun sur le wiki) -> Assets/DragonsAerie/ :

  AerieGatewayTile.png  portail 4 x 6 cases (arche d'or, cœur de flammes de dragon), découpé en cases de 16 px + 2 px d'écart
  AerieGateway.png      icône 32 x 32 (objet du portail, curseur)

Pixel art en blocs de 2 x 2. Usage : python tools/gen_aerie_assets.py
"""
import math
import os

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "Assets", "DragonsAerie")

OUTLINE = (74, 40, 12, 255)
GOLD_DARK = (176, 114, 32, 255)
GOLD = (236, 182, 58, 255)
GOLD_LIGHT = (255, 226, 120, 255)
FLAME = [(120, 30, 10, 255), (196, 64, 16, 255), (240, 120, 30, 255), (255, 186, 70, 255), (255, 236, 160, 255)]


def portal(w=32, h=48):
    """Dessin logique (1 pixel = bloc de 2 x 2) : arche de w x h."""
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    px = img.load()
    cx = (w - 1) / 2
    arch_top = 14  # le haut de l'arche est un demi-cercle
    for y in range(h):
        for x in range(w):
            dx = x - cx
            if y < arch_top:
                d = math.hypot(dx, (arch_top - y) * 1.0)
                outer, inner = cx + 0.5, cx - 4.5
            else:
                d = abs(dx)
                outer, inner = cx + 0.5, cx - 4.5
            if d > outer:
                continue
            if d > outer - 1:
                px[x, y] = OUTLINE
            elif d > inner + 1:
                px[x, y] = GOLD_LIGHT if (d > outer - 2 and y < h * 0.6) else (GOLD if (x + y) % 5 else GOLD_DARK)
            elif d > inner:
                px[x, y] = OUTLINE
            else:
                # Cœur : flammes, plus claires au centre et en bas
                t = 1 - d / max(1, inner)
                t = min(1, max(0, t * 0.75 + (y / h) * 0.35 + (0.08 if (x * 7 + y * 3) % 11 == 0 else 0)))
                px[x, y] = FLAME[min(len(FLAME) - 1, int(t * len(FLAME)))]
    # Socle
    for y in range(h - 3, h):
        for x in range(1, w - 1):
            px[x, y] = OUTLINE if y == h - 1 or x in (1, w - 2) else GOLD_DARK
    return img


def main():
    os.makedirs(OUT, exist_ok=True)
    art = portal()
    full = art.resize((art.width * 2, art.height * 2), Image.NEAREST)  # 64 x 96
    sheet = Image.new("RGBA", (4 * 18, 6 * 18), (0, 0, 0, 0))
    for tx in range(4):
        for ty in range(6):
            sheet.paste(full.crop((tx * 16, ty * 16, tx * 16 + 16, ty * 16 + 16)), (tx * 18, ty * 18))
    sheet.save(os.path.join(OUT, "AerieGatewayTile.png"))
    icon = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
    small = art.resize((art.width * 2 // 3 // 2 * 2, art.height * 2 // 3 // 2 * 2), Image.NEAREST)
    small = art.resize((20, 30), Image.NEAREST)
    icon.paste(small, ((32 - small.width) // 2, 1))
    icon.save(os.path.join(OUT, "AerieGateway.png"))
    print("Assets/DragonsAerie : AerieGatewayTile.png (72 x 108), AerieGateway.png (32 x 32)")


if __name__ == "__main__":
    main()
