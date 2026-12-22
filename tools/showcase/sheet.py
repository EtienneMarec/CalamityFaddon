"""Contact sheet of the clips, to pick the good moments: a few frames per clip, with its name.

Usage: python tools/showcase/sheet.py output.jpg [clip ...] [--frames 3] [--columns 3]
"""
import argparse
import glob
import io
import os
import subprocess
from concurrent.futures import ThreadPoolExecutor

from PIL import Image, ImageDraw, ImageFont

from record import CLIPS

W, H = 426, 240


def frames(name, count):
    path = os.path.join(CLIPS, name + ".mp4")
    length = float(subprocess.run(["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", path],
                                  capture_output=True, text=True).stdout)
    row = Image.new("RGB", (W * count, H))
    for i in range(count):
        at = length * (i + 0.5) / count
        png = subprocess.run(["ffmpeg", "-loglevel", "error", "-ss", str(at), "-i", path, "-frames:v", "1", "-vf",
                              f"scale={W}:{H}", "-f", "image2pipe", "-c:v", "png", "-"], capture_output=True).stdout
        row.paste(Image.open(io.BytesIO(png)), (W * i, 0))
        ImageDraw.Draw(row).text((W * i + 6, 4), f"{name}  {at:.1f} s", fill="#ffff66", stroke_width=2, stroke_fill="black",
                                 font=ImageFont.truetype("arial.ttf", 18))
    return row


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("output")
    parser.add_argument("names", nargs="*")
    parser.add_argument("--frames", type=int, default=3)
    parser.add_argument("--columns", type=int, default=1)
    args = parser.parse_args()
    names = args.names or sorted(os.path.basename(p)[:-4] for p in glob.glob(os.path.join(CLIPS, "*.mp4")))
    with ThreadPoolExecutor(6) as pool:
        rows = list(pool.map(lambda n: frames(n, args.frames), names))
    lines = -(-len(rows) // args.columns)
    sheet = Image.new("RGB", (W * args.frames * args.columns, H * lines))
    for i, row in enumerate(rows):
        sheet.paste(row, (W * args.frames * (i % args.columns), H * (i // args.columns)))
    sheet.save(args.output, quality=80)


if __name__ == "__main__":
    main()
