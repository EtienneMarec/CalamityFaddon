"""Turns the clips of record.py into the files shown on the README and on the web page (docs/media/).

Usage: python tools/showcase/render.py [gifs] [reel] [wall]   (no name = everything)
  gifs   one light GIF per entry of "gifs" in reel.json
  reel   the captioned video (faddon.mp4) and its poster (faddon.jpg)
  wall   a loop scrolling over the mod's sprites (sprites.gif), made from Content/ without the game
Needs: ffmpeg in the PATH, Pillow.
"""
import json
import math
import os
import random
import subprocess
import sys
import tempfile
from concurrent.futures import ThreadPoolExecutor

from PIL import Image, ImageDraw, ImageFont

from record import CLIPS, HERE, ROOT

OUT = os.path.join(ROOT, "docs", "media")
FONT_BOLD = r"C:\Windows\Fonts\seguibl.ttf"
FONT = r"C:\Windows\Fonts\seguisb.ttf"
SIZE = (1280, 720)
FPS = 30
FADE = 0.4  # seconds of crossfade between two shots


def ffmpeg(*args):
    result = subprocess.run(["ffmpeg", "-y", "-loglevel", "error", *map(str, args)], capture_output=True, text=True)
    if result.returncode:
        raise RuntimeError(result.stderr.strip()[-800:])


def clip(name):
    path = os.path.join(CLIPS, name + ".mp4")
    if not os.path.exists(path):
        raise FileNotFoundError(f"{name}: not recorded yet (python tools/showcase/record.py {name})")
    return path


def make_gif(entry):
    """Two passes: a palette made for this shot, then the GIF with a light ordered dither (smaller than the default)."""
    out = os.path.join(OUT, entry["file"] + ".gif")
    width, fps, colors = entry.get("width", 560), entry.get("fps", 15), entry.get("colors", 128)
    crop = f"crop={entry['crop']}," if "crop" in entry else ""
    chain = (f"{crop}fps={fps},scale={width}:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors={colors}:stats_mode=diff[p];"
             "[b][p]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle")
    ffmpeg("-ss", entry.get("start", 0), "-t", entry.get("seconds", 4), "-i", clip(entry["clip"]),
           "-filter_complex", chain, "-loop", 0, out)
    return f"{entry['file']}.gif {os.path.getsize(out) / 1e6:.1f} MB"


def text_image(path, title, subtitle, card):
    """Transparent caption (bottom left), or a full card (centered) for the start and the end."""
    image = Image.new("RGBA", SIZE, (14, 10, 22, 255) if card else (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    big = ImageFont.truetype(FONT_BOLD, 84 if card else 46)
    small = ImageFont.truetype(FONT, 32 if card else 25)
    if card:
        y = 250
        for text, font, color in ((title, big, "#ffffff"), (subtitle, small, "#c9b8e8")):
            widest = max(draw.textlength(line, font) for line in text.split("\n"))
            if widest > SIZE[0] - 120:
                font = font.font_variant(size=int(font.size * (SIZE[0] - 120) / widest))
            for line in text.split("\n"):
                draw.text(((SIZE[0] - draw.textlength(line, font)) / 2, y), line, font=font, fill=color)
                y += font.size * 1.35
    else:
        for i in range(190):  # dark gradient under the caption
            draw.line([(0, SIZE[1] - i), (SIZE[0], SIZE[1] - i)], fill=(0, 0, 0, int(190 * (1 - i / 190))))
        draw.text((44, SIZE[1] - 122), title, font=big, fill="#ffffff", stroke_width=2, stroke_fill="#000000")
        draw.text((46, SIZE[1] - 62), subtitle, font=small, fill="#e6dcf7", stroke_width=1, stroke_fill="#000000")
    image.save(path)


def make_reel(reel):
    with tempfile.TemporaryDirectory() as work:
        def part(job):
            i, shot = job
            caption, out = os.path.join(work, f"{i}.png"), os.path.join(work, f"{i}.mp4")
            seconds = shot.get("seconds", 4)
            text_image(caption, shot["title"], shot.get("subtitle", ""), "clip" not in shot)
            encode = ["-r", FPS, "-c:v", "libx264", "-preset", "fast", "-crf", 14, "-pix_fmt", "yuv420p", "-an", out]
            if "clip" in shot:
                ffmpeg("-ss", shot.get("start", 0), "-t", seconds, "-i", clip(shot["clip"]), "-i", caption,
                       "-filter_complex", f"[0]scale={SIZE[0]}:{SIZE[1]},setsar=1[v];[v][1]overlay", *encode)
            else:
                ffmpeg("-loop", 1, "-t", seconds, "-i", caption, "-vf", "setsar=1", *encode)
            return out, seconds

        with ThreadPoolExecutor(4) as pool:
            parts = list(pool.map(part, enumerate(reel)))
        inputs, chain, last, offset = [], [], "[0]", 0.0
        for i, (path, seconds) in enumerate(parts):
            inputs += ["-i", path]
            if i:
                chain.append(f"{last}[{i}]xfade=transition=fade:duration={FADE}:offset={offset:.3f}[x{i}]")
                last = f"[x{i}]"
            offset += seconds - FADE
        out = os.path.join(OUT, "faddon.mp4")
        ffmpeg(*inputs, "-filter_complex", ";".join(chain), "-map", last, "-c:v", "libx264", "-preset", "slow",
               "-crf", 28, "-pix_fmt", "yuv420p", "-movflags", "+faststart", out)
        poster = next(s for s in reel if s.get("poster"))
        ffmpeg("-ss", poster.get("start", 0) + poster.get("seconds", 4) / 2, "-i", clip(poster["clip"]), "-frames:v", 1,
               "-q:v", 4, os.path.join(OUT, "faddon.jpg"))
        return f"faddon.mp4 {offset + FADE:.0f} s, {os.path.getsize(out) / 1e6:.1f} MB"


def make_wall(width=880, rows=4, cell=44, seconds=8, fps=10):
    """Rows of item sprites sliding in opposite directions. Loops: each row moves by exactly one half of its strip."""
    paths = []
    for folder, _, files in os.walk(os.path.join(ROOT, "Content", "Items")):
        paths += [os.path.join(folder, f) for f in files if f.endswith(".png") and "_" not in f]
    paths.sort()
    random.Random(2022).shuffle(paths)
    strips, taken, moved = [], iter(paths), cell * 4
    for _ in range(rows):
        strip = Image.new("RGB", (width + moved, cell), (22, 16, 34))
        for x in range(0, width + moved, cell):
            sprite = None
            while sprite is None or sprite.height > sprite.width * 3 or max(sprite.size) < 14:  # skips animation sheets
                sprite = Image.open(next(taken)).convert("RGBA")
            sprite.thumbnail((cell - 8, cell - 8), Image.NEAREST)
            strip.paste(sprite, (x + (cell - sprite.width) // 2, (cell - sprite.height) // 2), sprite)
        strips.append(strip)
    frames, count = [], seconds * fps
    for n in range(count):
        # Back and forth with a sine: no visible jump at the loop
        shift = int((1 - math.cos(2 * math.pi * n / count)) / 2 * moved)
        frame = Image.new("RGB", (width, rows * cell))
        for r, strip in enumerate(strips):
            frame.paste(strip, (-shift if r % 2 == 0 else shift - moved, r * cell))
        frames.append(frame)
    palette = frames[0].quantize(128)
    frames = [f.quantize(palette=palette, dither=Image.Dither.NONE) for f in frames]
    out = os.path.join(OUT, "sprites.gif")
    frames[0].save(out, save_all=True, append_images=frames[1:], duration=1000 // fps, loop=0, optimize=True)
    return f"sprites.gif {os.path.getsize(out) / 1e6:.1f} MB ({len(paths)} item sprites in the mod)"


def main():
    os.makedirs(OUT, exist_ok=True)
    wanted = sys.argv[1:] or ["gifs", "reel", "wall"]
    config = json.load(open(os.path.join(HERE, "reel.json"), encoding="utf-8"))
    if "gifs" in wanted:
        with ThreadPoolExecutor(4) as pool:
            for line in pool.map(make_gif, config["gifs"]):
                print(line, flush=True)
    if "reel" in wanted:
        print(make_reel(config["reel"]), flush=True)
    if "wall" in wanted:
        print(make_wall(), flush=True)


if __name__ == "__main__":
    main()
