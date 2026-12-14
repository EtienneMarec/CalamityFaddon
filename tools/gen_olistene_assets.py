"""Textures d'Aetherial Guardian, Olistene (14/12) -> Content/NPCs/Olistene/ :

  Olistene.png, Olistene_Head_Boss.png    sprites du wiki (fandom_sprites, WebP convertis)
  LuminousAltarTile.png, LuminousAltar.png  autel du wiki (48 x 34) : tuile 3 x 2 (cases de 16 px + 2 px d'écart) et objet
  Provisoires (le wiki n'en a pas), pixel art en blocs de 2 x 2 : LightBolt, OlisteneMine, IncandescentLightSpear,
  HomingLightSpear, LightSpear, OlisteneSlash, LightningOrb, LightSphere, LightPortal, LightFloater, LightCluster, LightPod.

Usage : python tools/gen_olistene_assets.py
"""
import math
import os

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "Content", "NPCs", "Olistene")
SPRITES = os.path.join(ROOT, "fandom_sprites")

WHITE = (255, 255, 240, 255)
GOLD = (255, 220, 110, 255)
AMBER = (240, 160, 60, 255)
EDGE = (150, 90, 30, 255)
CYAN = (170, 240, 255, 255)


def wiki(name):
    return Image.open(os.path.join(SPRITES, name)).convert("RGBA")


def blocks(art):
    """Dessin logique -> pixels réels (x2)."""
    return art.resize((art.width * 2, art.height * 2), Image.NEAREST)


def shape(w, h, fn):
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    px = img.load()
    for y in range(h):
        for x in range(w):
            c = fn(x, y)
            if c:
                px[x, y] = c
    return blocks(img)


def orb(r, core=WHITE, mid=GOLD, rim=AMBER):
    c = r - 0.5

    def f(x, y):
        d = math.hypot(x - c, y - c)
        if d > r:
            return None
        return core if d < r * 0.45 else mid if d < r * 0.8 else rim
    return shape(r * 2, r * 2, f)


def spear(length, width, tip=GOLD):
    def f(x, y):
        if abs(x - (width - 1) / 2) > max(0.5, width / 2 * min(1, y / 5)):
            return None
        return WHITE if y < 4 else tip if x in (width // 2, (width - 1) // 2) else AMBER
    return shape(width, length, f)


def star(r):
    c = r - 0.5

    def f(x, y):
        dx, dy = abs(x - c), abs(y - c)
        if dx + dy * 2.2 <= r or dy + dx * 2.2 <= r:
            return WHITE if dx + dy < r * 0.4 else GOLD
        return None
    return shape(r * 2, r * 2, f)


def ring(r):
    c = r - 0.5

    def f(x, y):
        d = math.hypot(x - c, y - c)
        if d > r or d < r * 0.55:
            return (255, 250, 200, 140) if d < r * 0.55 else None
        return WHITE if abs(d - r * 0.75) < 1 else GOLD if d < r * 0.9 else EDGE
    return shape(r * 2, r * 2, f)


def slash():
    w, h = 32, 16

    def f(x, y):
        u = (x - w / 2) / (w / 2)
        top = h - 2 - (1 - u * u) * (h - 4)
        if top <= y <= top + 2 + (1 - abs(u)) * 2:
            return WHITE if y < top + 1.5 else GOLD
        return None
    return shape(w, h, f)


def pod():
    """Œil de lumière (2 images : battement), 16 x 12 logiques par image."""
    frames = []
    for k in range(2):
        def f(x, y, k=k):
            dx, dy = (x - 9) / 7, (y - 6) / 5
            if dx * dx + dy * dy <= 1:
                return (40, 60, 120, 255) if math.hypot(x - 11, y - 6) < 2 else WHITE if math.hypot(x - 11, y - 6) < 3.2 else GOLD
            if x < 4 and abs(y - 6 + (1 if k else -1) * (x - 2)) < 1.5:
                return AMBER
            return None
        frames.append(shape(18, 12, f))
    sheet = Image.new("RGBA", (36, 48), (0, 0, 0, 0))
    for i, fr in enumerate(frames):
        sheet.paste(fr, (0, i * 24))
    return sheet


def main():
    os.makedirs(OUT, exist_ok=True)
    wiki("Aetherial_Guardian,_Olistene.png").save(os.path.join(OUT, "Olistene.png"))
    wiki("Olistene_map.png").save(os.path.join(OUT, "Olistene_Head_Boss.png"))
    altar = wiki("Luminous_Altar.png")  # 48 x 34
    item = Image.new("RGBA", (48, 34), (0, 0, 0, 0))
    item.paste(altar, (0, 0))
    item.save(os.path.join(OUT, "LuminousAltar.png"))
    body = altar.crop((0, altar.height - 32, 48, altar.height))
    sheet = Image.new("RGBA", (3 * 18, 2 * 18), (0, 0, 0, 0))
    for tx in range(3):
        for ty in range(2):
            sheet.paste(body.crop((tx * 16, ty * 16, tx * 16 + 16, ty * 16 + 16)), (tx * 18, ty * 18))
    sheet.save(os.path.join(OUT, "LuminousAltarTile.png"))
    orb(5).save(os.path.join(OUT, "LightBolt.png"))
    star(8).save(os.path.join(OUT, "OlisteneMine.png"))
    spear(30, 5).save(os.path.join(OUT, "IncandescentLightSpear.png"))
    spear(16, 3).save(os.path.join(OUT, "HomingLightSpear.png"))
    spear(22, 3, tip=CYAN).save(os.path.join(OUT, "LightSpear.png"))
    slash().save(os.path.join(OUT, "OlisteneSlash.png"))
    orb(10, core=WHITE, mid=CYAN, rim=(90, 160, 255, 255)).save(os.path.join(OUT, "LightningOrb.png"))
    orb(7).save(os.path.join(OUT, "LightSphere.png"))
    ring(20).save(os.path.join(OUT, "LightPortal.png"))
    star(10).save(os.path.join(OUT, "LightFloater.png"))
    orb(8, core=GOLD, mid=AMBER, rim=EDGE).save(os.path.join(OUT, "LightCluster.png"))
    pod().save(os.path.join(OUT, "LightPod.png"))
    print("Content/NPCs/Olistene : sprites du wiki et provisoires écrits")


if __name__ == "__main__":
    main()
