"""Sprites de Caelus et du Q.C.S.T.T. (12/12) -> Assets/Caelus/.

Q.C.S.T.T. et Bygone Chassis : images du wiki (fandom_sprites/, du WebP). Les cinq pièces du Q.C.S.T.T. et la Mana
Screen Unit n'ont pas d'image : provisoires dessinés ici (grille de 12 × 12 agrandie × 2, couleurs du Q.C.S.T.T.),
listés dans docs/SPRITES.md. Un PNG déposé dans wiki_sprites_custom/ sous le titre de la page les remplace.
"""
import os

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "fandom_sprites")
CUSTOM = os.path.join(ROOT, "wiki_sprites_custom")
OUT = os.path.join(ROOT, "Assets", "Caelus")

# Couleurs : . vide, D bord sombre, G gris, L gris clair, P violet, B bleu mana, C cyan, Y jaune
PALETTE = {"D": (24, 20, 30), "G": (58, 54, 66), "L": (104, 98, 112), "P": (140, 60, 220), "B": (70, 110, 255),
           "C": (90, 220, 240), "Y": (250, 210, 70)}

PARTS = {
    "Q.C.S.T.T. Cooling Unit": [
        "..DDDDDDDD..", ".DGGGGGGGGD.", "DGLDDDDDDLGD", "DGDCCGGCCDGD", "DGDGCCCCGDGD", "DGDGCDDCGDGD",
        "DGDGCDDCGDGD", "DGDGCCCCGDGD", "DGDCCGGCCDGD", "DGLDDDDDDLGD", ".DGGGGGGGGD.", "..DDDDDDDD.."],
    "Q.C.S.T.T. Mana Data Reclaimer": [
        "............", ".DDDDDDDDDD.", ".DGGGGGGGGD.", ".DGBBBBBBGD.", ".DGBDDDDBGD.", ".DGBDPPDBGD.",
        ".DGBDPPDBGD.", ".DGBDDDDBGD.", ".DGBBBBBBGD.", ".DGGGGGGGGD.", ".DDDDDDDDDD.", "..L.L..L.L.."],
    "Q.C.S.T.T. Mana Supply Reclaimer": [
        "....DDDD....", "...DLLLLD...", "..DDDDDDDD..", "..DGBBBBGD..", "..DGBBCBGD..", "..DGBBBBGD..",
        "..DGBCBBGD..", "..DGBBBBGD..", "..DGBBBBGD..", "..DDDDDDDD..", "...DPPPPD...", "....DDDD...."],
    "Q.C.S.T.T. Power Supply": [
        "............", "DDDDDDDDDDDD", "DGGGGGGGGGGD", "DGGGGYYGGGGD", "DGGGYYGGGGGD", "DGGYYYYYGGGD",
        "DGGGGGYYGGGD", "DGGGGYYGGGGD", "DGGGGYGGGGGD", "DGPGGGGGGPGD", "DDDDDDDDDDDD", ".L........L."],
    "Q.C.S.T.T. Processor Reclaimer": [
        "..L.L..L.L..", "..L.L..L.L..", "LLDDDDDDDDLL", "..DPPPPPPD..", "LLDPDDDDPDLL", "..DPDLLDPD..",
        "..DPDLLDPD..", "LLDPDDDDPDLL", "..DPPPPPPD..", "LLDDDDDDDDLL", "..L.L..L.L..", "..L.L..L.L.."],
    "Mana Screen Unit": [
        "............", "DDDDDDDDDDDD", "DLLLLLLLLLLD", "DLBBBBBBBBLD", "DLBCBBBBBBLD", "DLBBCBBBBBLD",
        "DLBBBBBBBBLD", "DLBBBBBCBBLD", "DLLLLLLLLLLD", "DDDDDDDDDDDD", "....DGGD....", "..DDDDDDDD.."],
}


def ident(title):
    return "".join(ch for ch in title if ch.isalnum())


def wiki_sprite(title, dest):
    custom = os.path.join(CUSTOM, title + ".png")
    src = custom if os.path.exists(custom) else os.path.join(SRC, title.replace(" ", "_") + ".png")
    Image.open(src).convert("RGBA").save(dest)


def main():
    os.makedirs(OUT, exist_ok=True)
    wiki_sprite("Q.C.S.T.T.", os.path.join(OUT, "QCSTT.png"))
    wiki_sprite("Bygone Chassis", os.path.join(OUT, "BygoneChassis.png"))
    for title, rows in PARTS.items():
        dest = os.path.join(OUT, ident(title) + ".png")
        custom = os.path.join(CUSTOM, title + ".png")
        if os.path.exists(custom):
            Image.open(custom).convert("RGBA").save(dest)
            continue
        img = Image.new("RGBA", (12, 12))
        for y, row in enumerate(rows):
            for x, ch in enumerate(row):
                if ch in PALETTE:
                    img.putpixel((x, y), PALETTE[ch] + (255,))
        img.resize((24, 24), Image.NEAREST).save(dest)
    print("Assets/Caelus : Q.C.S.T.T., Bygone Chassis, " + str(len(PARTS)) + " pièces")


if __name__ == "__main__":
    main()
