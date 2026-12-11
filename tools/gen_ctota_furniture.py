"""Tables et établis de « Furniture Sets (CTotA) » : images du wiki -> Assets/WikiFurniture/.

Pour chaque ensemble : <Nom>.png (icône de l'objet) et <Nom>_Tile.png (image posée découpée en cases de 16 px,
avec les marges de 2 px que Terraria attend entre les cases). Les .png du dump sont du WebP : Pillow les lit.
Liste des ensembles : Content/Tiles/Furniture/CTotAFurniture.cs (même ordre).
"""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "fandom_sprites"
OUT = ROOT / "Assets" / "WikiFurniture"
SETS = ["Skylac", "Bronze", "Meld", "Aeroplate", "Chaosplate", "Cinderplate", "Crystalplate", "Elumplate", "Lawplate",
        "Mystplate", "Zotplate", "Miracle", "Hypermonolith", "Stiriatic", "Shatterite", "Repaired Shatterite"]
KINDS = {"Table": (3, 2), "Work Bench": (2, 1)}


def tile_sheet(img, w, h):
    """Centre l'image posée sur w x h cases, puis recopie chaque case de 16 px à sa place (pas de 18 px)."""
    img = img.convert("RGBA")
    canvas = Image.new("RGBA", (w * 16, h * 16))
    canvas.alpha_composite(img, ((w * 16 - img.width) // 2, h * 16 - img.height))
    sheet = Image.new("RGBA", (w * 18, h * 18))
    for x in range(w):
        for y in range(h):
            sheet.paste(canvas.crop((x * 16, y * 16, x * 16 + 16, y * 16 + 16)), (x * 18, y * 18))
    return sheet


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    for s in SETS:
        for kind, (w, h) in KINDS.items():
            stem = f"{s} {kind}".replace(" ", "_")
            name = f"{s}{kind}".replace(" ", "")
            Image.open(SRC / f"{stem}.png").convert("RGBA").save(OUT / f"{name}.png")
            tile_sheet(Image.open(SRC / f"Placed_{stem}.png"), w, h).save(OUT / f"{name}_Tile.png")
    print(f"{len(SETS) * len(KINDS)} meubles -> {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
