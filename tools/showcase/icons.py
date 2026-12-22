"""Save the in-game icon of every item of the mod, for the wiki pages without a picture -> miraheze/game_icons/<Class>.png

The game starts, draws the icons (tint included, Common/Debug/ItemIcons.cs) and closes: about one minute. tools/miraheze_export.py
then uses them for the items that have no picture anywhere else.

Usage: python tools/showcase/icons.py      (the mod must be built, the game closed)
"""
import json
import os
import shutil
import sys

import record

OUT = os.path.join(os.path.dirname(os.path.dirname(record.HERE)), "miraheze", "game_icons")


def main():
    if record.game_running():
        sys.exit("Terraria or tModLoader is already running: close it first.")
    record.prepare_saves(1280, 720)
    if os.path.isdir(OUT):
        shutil.rmtree(OUT)
    os.environ["CALFANDOM_ICONS"] = OUT
    scene_file = os.path.join(record.SAVES, "scenes.json")
    with open(scene_file, "w", encoding="utf-8") as f:
        json.dump([], f)
    _, messages = record.play(scene_file, 1280)
    if not os.path.exists(os.path.join(OUT, "names.json")):
        sys.exit("no icon saved")
    sys.exit(1 if any(m.startswith("ERROR") or "game" in m for m in messages) else 0)


if __name__ == "__main__":
    main()
