# Showcase scripts

They film the mod without anyone playing, then make the GIFs and the video of the README and of the web page.

```bash
dotnet build CalamityFandom.csproj         # with the game closed
python tools/showcase/record.py            # every scene of scenes.json, about 5 minutes (Steam must be running)
python tools/showcase/record.py goozma     # or only some scenes
python tools/showcase/record.py --mode FullFandom --scenes f.json  # in Full Fandom (default: Calamity++)
python tools/showcase/sheet.py sheet.jpg   # contact sheet of the clips, to pick the good moments
python tools/showcase/render.py            # docs/media/: GIFs, faddon.mp4 and its poster, wall of sprites
```

- `record.py` starts tModLoader with its own save folder (`My Games/Terraria/CalamityFandomShowcase`): the real players,
  worlds and settings are never modified. The first run also makes a small world there. Delete the folder to start over.
- `Common/Debug/Showcase.cs` is the part inside the mod. It does nothing unless `record.py` started the game
  (`CALFANDOM_SHOWCASE`), and it sends the frames to the script through a local socket. The time step is fixed, so the
  video is smooth even when the game isn't.
- `scenes.json`: one scene per line. Every field is described in the `ShowcaseScene` class: NPCs, biome or dimension,
  equipment, path of the player, camera, time of day, duration.
- `reel.json`: what `render.py` keeps from the clips (start, length, captions).

Needs ffmpeg in the PATH and Pillow. The video has no sound: the game's music is not ours to publish.

## Checking the sprites

`checks.py` writes scenes that show every enemy (`enemies`), fire every weapon at a dummy (`weapons`), or wear every
accessory and armor (`equipment`). `record.py` then
prints an `ERROR` line for whatever is drawn outside of its sprite, and what each weapon did (uses, projectiles, damage).

```bash
python tools/showcase/checks.py weapons checks.json
python tools/showcase/record.py --scenes checks.json
```

`icons.py` starts the game the same way and saves the inventory icon of every item of the mod (`Common/Debug/ItemIcons.cs`), used by
`tools/miraheze_export.py` for the wiki pages of the items that have no picture.
