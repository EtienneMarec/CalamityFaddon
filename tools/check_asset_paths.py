"""Check the sound and picture paths written in the C# code: a missing sound makes the game stop on an error in play.

Looks at every literal "CalamityMod/...", "CalamityFandom/..." and "Terraria/Images|Sounds/..." of Common/ and Content/, and at the
paths of Mod.Assets.Request (our mod: a port of Calamity code often forgets to change them), and at the
Calamity files in OtherMods/CalamityModPublic (same version as the mod). Paths built at run time are skipped.

Usage: python tools/check_asset_paths.py
"""
import glob
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FOLDERS = {"CalamityMod": os.path.join(ROOT, "OtherMods", "CalamityModPublic"), "CalamityFandom": ROOT}
EXTENSIONS = (".png", ".rawimg", ".ogg", ".wav", ".mp3", ".xnb", ".fx", ".fxc")
LITERAL = re.compile(r'(\$?)"((?:CalamityMod|CalamityFandom)/[^"\r\n]+)"(\s*\+)?')
OWN = re.compile(r'(?<!\w)(?:Mod\.)?Assets\.Request<\w+>\(\s*"([^"\r\n]+)"\s*[,)]')


def exists(path):
    mod, rest = path.split("/", 1)
    base = os.path.join(FOLDERS[mod], *rest.split("/"))
    return any(os.path.exists(base + e) for e in EXTENSIONS)


def variants(path):
    """Sounds with NumVariants: the code gives the name without its number."""
    mod, rest = path.split("/", 1)
    return glob.glob(glob.escape(os.path.join(FOLDERS[mod], *rest.split("/"))) + "[0-9]*.*")


def main():
    missing, count = [], 0
    for top in ("Common", "Content"):
        for folder, _, files in os.walk(os.path.join(ROOT, top)):
            for name in files:
                if not name.endswith(".cs"):
                    continue
                path = os.path.join(folder, name)
                with open(path, encoding="utf-8-sig") as f:
                    for number, line in enumerate(f, 1):
                        for dollar, literal, plus in LITERAL.findall(line.split("///")[0]):
                            # A single "/" is the full name of an item or a tile, not a file
                            if literal.count("/") < 2 or plus or literal.endswith("/") or (dollar and "{" in literal):
                                continue
                            count += 1
                            if not exists(literal) and not variants(literal):
                                missing.append(f"{os.path.relpath(path, ROOT)}:{number}: {literal}")
                        for literal in OWN.findall(line.split("///")[0]):
                            count += 1
                            if not exists("CalamityFandom/" + literal):
                                missing.append(f"{os.path.relpath(path, ROOT)}:{number}: Mod.Assets {literal}")
    print(f"{count} paths checked, {len(missing)} missing")
    print("\n".join(missing))
    return 1 if missing else 0


if __name__ == "__main__":
    sys.exit(main())
