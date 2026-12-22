"""Records gameplay shots of the mod, without anyone at the keyboard.

Starts tModLoader with an isolated save folder (the real players, worlds and settings are never touched), lets
Common/Debug/Showcase.cs play the scenes of scenes.json, and encodes the frames it sends with ffmpeg: one lossless-looking
MP4 per scene in <save folder>/clips. render.py turns the clips into the GIFs and the video.

Usage: python tools/showcase/record.py [scene ...] [--size 1280x720] [--scenes other.json]   (no name = every scene)
Needs: Steam running, ffmpeg in the PATH, the mod built (dotnet build) and the game closed.
"""
import argparse
import json
import os
import queue
import re
import shutil
import socket
import struct
import subprocess
import sys
import threading
import time

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))
TML_SAVES = os.path.dirname(os.path.dirname(ROOT))
SAVES = os.path.join(os.path.dirname(TML_SAVES), "CalamityFandomShowcase")
CLIPS = os.path.join(SAVES, "clips")
TML = r"C:\Program Files (x86)\Steam\steamapps\common\tModLoader"
MODS = ["CalamityFandom", "CalamityMod", "SubworldLibrary"]
STARTUP_LIMIT = 300  # seconds to load the mods
SILENCE_LIMIT = 90  # seconds without a message: Showcase.cs sends one every 5 s, a crash dialog sends nothing


def prepare_saves(width, height):
    """Isolated save folder: only the needed mods, no sound, a window of the wanted size, a clean copy of the world."""
    os.makedirs(os.path.join(SAVES, "Mods"), exist_ok=True)
    os.makedirs(CLIPS, exist_ok=True)
    shutil.copy2(os.path.join(TML_SAVES, "Mods", "CalamityFandom.tmod"), os.path.join(SAVES, "Mods"))
    with open(os.path.join(SAVES, "Mods", "enabled.json"), "w", encoding="utf-8") as f:
        json.dump(MODS + [m for m in os.environ.get("SHOWCASE_MODS", "").split(",") if m], f)  # e.g. BossChecklist
    # Copy of the real settings (only read): without them the game waits for a click on its first-launch message
    path = os.path.join(SAVES, "config.json")
    config = json.load(open(os.path.join(TML_SAVES, "config.json"), encoding="utf-8"))
    config.update({
        "Language": "en-US", "VolumeSound": 0.0, "VolumeAmbient": 0.0, "VolumeMusic": 0.0, "Fullscreen": False,
        "WindowMaximized": False, "WindowBorderless": False, "DisplayWidth": width, "DisplayHeight": height,
        "GraphicsQuality": 1, "FrameSkipMode": 1, "LightingMode": 0, "BackgroundEnabled": True, "AutoSave": False,
        "UseStormEffect": True, "UseHeatDistortion": True, "Support4K": False, "UIScale": 1.0, "Zoom": 1.0,
        "ResetDefaultUIScale": False, "ThrottleWhenInactive": False})
    with open(path, "w", encoding="utf-8") as f:
        json.dump(config, f, indent=2)
    # The game saves the world when it enters a dimension: start from the untouched copy every time
    base, worlds = os.path.join(SAVES, "base_world"), os.path.join(SAVES, "Worlds")
    if os.path.isdir(base):
        shutil.rmtree(worlds, ignore_errors=True)
        shutil.copytree(base, worlds)


def game_running():
    """A game or a test server: tModLoader runs as "dotnet tModLoader.dll". (tasklist /v takes over a minute.)"""
    query = ("(Get-CimInstance Win32_Process -Filter \"Name='Terraria.exe' or "
             "(Name='dotnet.exe' and CommandLine like '%tModLoader.dll%')\" | Measure-Object).Count")
    out = subprocess.run(["powershell", "-NoProfile", "-Command", query], capture_output=True, text=True).stdout
    return out.strip() != "0"


def exceptions(since, side="client"):
    """Exceptions of the game's log since this time that go through the mod's code: {"exception, first line of ours": count}."""
    path = os.path.join(TML, "tModLoader-Logs", side + ".log")
    if not os.path.exists(path) or os.path.getmtime(path) < since:
        return {}
    found = {}
    with open(path, encoding="utf-8", errors="replace") as f:
        lines = f.read().splitlines()
    for i, line in enumerate(lines):
        if re.search(r"Exception[:\s]", line) and not line.startswith("   at "):
            for frame in lines[i + 1:i + 40]:
                if not frame.startswith("   at "):
                    break
                if "at CalamityFandom." in frame and "Common.Debug.Showcase" not in frame:
                    key = line.split("]: ")[-1][:150] + " <- " + frame.strip()[3:].split(" in ")[0][:150]
                    found[key] = found.get(key, 0) + 1
                    break
    return found


def load_failure(since):
    """Why a mod did not load, from the game's log; None while everything goes well."""
    path = os.path.join(TML, "tModLoader-Logs", "client.log")
    if not os.path.exists(path) or os.path.getmtime(path) < since:
        return None
    text = open(path, encoding="utf-8", errors="replace").read()
    i = text.find("An error occurred while loading")
    return " / ".join(line.strip() for line in text[i:i + 1500].splitlines() if "error" in line.lower() or "--->" in line)[:600] if i >= 0 else None


def reader(conn, messages):
    """Messages of Showcase.cs: one letter, a 4-byte length, the content."""
    f = conn.makefile("rb", buffering=1 << 22)
    try:
        while True:
            head = f.read(5)
            if len(head) < 5:
                break
            messages.put((chr(head[0]), f.read(struct.unpack("<i", head[1:])[0])))
    except OSError:
        pass
    messages.put(("X", b""))


def encoder(path, width, height, fps):
    return subprocess.Popen(
        ["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb0", "-s", f"{width}x{height}",
         "-r", str(fps), "-i", "-", "-c:v", "libx264", "-preset", "veryfast", "-crf", "14", "-pix_fmt", "yuv420p", path],
        stdin=subprocess.PIPE)


def play(scene_file, width, mode="CalamityPlus"):
    """Starts the game, returns the names of the recorded scenes and the errors."""
    server = socket.create_server(("127.0.0.1", 0))
    env = dict(os.environ, CALFANDOM_SHOWCASE=scene_file, CALFANDOM_SHOWCASE_PORT=str(server.getsockname()[1]),
               CALFANDOM_MODE=mode)
    log = open(os.path.join(SAVES, "game.log"), "w", encoding="utf-8")
    game = subprocess.Popen(["dotnet", "tModLoader.dll", "-tmlsavedirectory", SAVES], cwd=TML, env=env,
                            stdin=subprocess.DEVNULL, stdout=log, stderr=subprocess.STDOUT)
    done, errors, video, scene = [], [], None, None
    try:
        server.settimeout(5)
        start, conn = time.time(), None
        while conn is None:
            try:
                conn, _ = server.accept()
            except socket.timeout:
                if game.poll() is not None or time.time() - start > STARTUP_LIMIT:
                    return done, ["the game stopped or never loaded the mod: see " + log.name]
                failure = load_failure(start)  # the game would show its error message and wait
                if failure:
                    return done, [failure]
        print(f"mod loaded ({time.time() - start:.0f} s)", flush=True)
        messages = queue.Queue(maxsize=30)
        threading.Thread(target=reader, args=(conn, messages), daemon=True).start()
        while True:
            try:
                kind, data = messages.get(timeout=SILENCE_LIMIT)
            except queue.Empty:
                errors.append("the game stopped answering (crash?): see tModLoader-Logs/client.log")
                break
            if kind == "F":
                video.stdin.write(data)
            elif kind == "S":
                scene, w, h, fps = data.decode().split("|")
                video = encoder(os.path.join(CLIPS, scene + ".mp4"), w, h, fps)
            elif kind == "E":
                video.stdin.close()
                if video.wait():
                    errors.append(f"{scene}: ffmpeg failed")
                else:
                    done.append(scene)
                print(f"[{time.time() - start:4.0f} s] {scene}: {data.decode()}", flush=True)
                video = None
            elif kind == "W":
                shutil.copytree(os.path.join(SAVES, "Worlds"), os.path.join(SAVES, "base_world"), dirs_exist_ok=True)
                print(f"[{time.time() - start:4.0f} s] world made", flush=True)
            elif kind == "H":
                pass
            elif kind == "L":
                errors.append(data.decode())
                print(data.decode()[:600], flush=True)
            else:  # Q: every scene played; X: connection lost
                if kind == "X":
                    errors.append("connection lost: the game crashed? see " + log.name)
                break
    finally:
        if video:
            video.stdin.close()
            video.wait()
        game.kill()  # only the game started here; nothing to save
        game.wait()
        server.close()
        log.close()
    return done, errors


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("names", nargs="*")
    parser.add_argument("--size", default="1280x720")
    parser.add_argument("--mode", default="CalamityPlus", choices=("CalamityPlus", "FullFandom"), help="accuracy mode of the game")
    parser.add_argument("--scenes", default=os.path.join(HERE, "scenes.json"))
    args = parser.parse_args()
    width, height = map(int, args.size.split("x"))
    scenes = json.load(open(args.scenes, encoding="utf-8"))
    if args.names:
        unknown = set(args.names) - {s["name"] for s in scenes}
        if unknown:
            sys.exit("unknown scenes: " + ", ".join(sorted(unknown)))
        scenes = [s for s in scenes if s["name"] in args.names]
    if game_running():
        sys.exit("Terraria or tModLoader is already running: close it first.")
    prepare_saves(width, height)
    scene_file = os.path.join(SAVES, "scenes.json")
    with open(scene_file, "w", encoding="utf-8") as f:
        json.dump(scenes, f)
    start = time.time()
    done, errors = play(scene_file, width, args.mode)
    errors += [f"exception x{count}: {key}" for key, count in exceptions(start).items()]
    print(f"{len(done)}/{len(scenes)} scenes recorded in {CLIPS}")
    for e in errors:
        print("ERROR", e.splitlines()[0])
    sys.exit(1 if errors else 0)


if __name__ == "__main__":
    main()
