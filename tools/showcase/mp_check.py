"""Multiplayer check: a real server and a real client on this computer, without anyone at the keyboard.

Common/Debug/MultiplayerCheck.cs makes the server summon each boss of the list in front of the client's player, lower its life
step by step and kill it. Both sides write what they see; this script compares them and prints what differs:
NPCs or projectiles that only one side has, hostile projectiles made by the client, fields of a boss that are not synchronized,
and the exceptions of both logs.

Usage: python tools/showcase/mp_check.py [Boss ...] [--part 1/3]   (class names; "Boss@day" for a fight in daylight; no name = every boss)
       python tools/showcase/mp_check.py --enemies [--part 1/4]     (every other enemy, eight at a time)
A counter that only the server uses is listed as different too: read the code before calling it a mistake.
Needs: Steam running, the mod built, the game closed, about 4 GB of free memory. About 18 s per boss, 10 s per group.
"""
import argparse
import bisect
import json
import os
import re
import shutil
import statistics
import subprocess
import sys
import time

from record import MODS, ROOT, SAVES, TML, TML_SAVES, exceptions, game_running, prepare_saves

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from selftest import WORKSHOP  # noqa: E402

SERVER = os.path.join(SAVES, "server")
PORT = 7791
START_LIMIT = 240


def boss_classes():
    """Classes of the mod with NPC.boss = true."""
    found = []
    for folder, _, files in os.walk(os.path.join(ROOT, "Content")):
        for name in files:
            if not name.endswith(".cs"):
                continue
            current = None
            for line in open(os.path.join(folder, name), encoding="utf-8"):
                m = re.search(r"\bclass (\w+)", line)
                if m:
                    current = m[1]
                    abstract = " abstract " in line
                if "NPC.boss = true" in line and current and not abstract and current not in found:
                    found.append(current)
    return sorted(found)


def lines(path):
    if not os.path.exists(path):
        return []
    rows = []
    for line in open(path, encoding="utf-8", errors="replace"):
        try:
            rows.append(json.loads(line))
        except ValueError:
            pass  # the last line of a killed process
    return rows


def play(bosses):
    prepare_saves(960, 540)
    os.makedirs(os.path.join(SERVER, "Mods"), exist_ok=True)
    os.makedirs(os.path.join(SERVER, "Worlds"), exist_ok=True)
    shutil.copy2(os.path.join(TML_SAVES, "Mods", "CalamityFandom.tmod"), os.path.join(SERVER, "Mods"))
    json.dump(MODS, open(os.path.join(SERVER, "Mods", "enabled.json"), "w", encoding="utf-8"))
    for name in ("Showcase.wld", "Showcase.twld"):
        shutil.copy2(os.path.join(SAVES, "base_world", name), os.path.join(SERVER, "Worlds"))
    listing = os.path.join(SERVER, "bosses.txt")
    open(listing, "w", encoding="utf-8").write("\n".join(bosses))
    outs = {side: os.path.join(SERVER, side + ".jsonl") for side in ("server", "client")}
    for path in outs.values():
        if os.path.exists(path):
            os.remove(path)
    processes = []
    try:
        for side in ("server", "client"):
            env = dict(os.environ, CALFANDOM_MP=side, CALFANDOM_MP_PORT=str(PORT), CALFANDOM_MP_OUT=outs[side], CALFANDOM_MP_LIST=listing, CALFANDOM_MODE="CalamityPlus")
            args = ["dotnet", "tModLoader.dll", "-tmlsavedirectory", SERVER if side == "server" else SAVES]
            if side == "server":
                args += ["-server", "-steamworkshopfolder", WORKSHOP, "-world", os.path.join(SERVER, "Worlds", "Showcase.wld"), "-port", str(PORT), "-players", "4", "-nosteam"]
            log = open(os.path.join(SERVER, side + ".log"), "w", encoding="utf-8")
            processes.append(subprocess.Popen(args, cwd=TML, env=env, stdin=subprocess.DEVNULL, stdout=log, stderr=subprocess.STDOUT))
            start = time.time()
            # The client starts once the server listens
            while side == "server" and "Listening on port" not in open(log.name, encoding="utf-8", errors="replace").read():
                if processes[0].poll() is not None or time.time() - start > START_LIMIT:
                    return outs, "the server did not start: see " + log.name
                time.sleep(1)
            print(f"{side} started ({time.time() - start:.0f} s)", flush=True)
        limit = time.time() + START_LIMIT + (19 * len(bosses) if bosses[0][0] != "*" else 1200)
        while time.time() < limit:
            time.sleep(2)
            for side, process in zip(("server", "client"), processes):
                if process.poll() is not None:
                    return outs, f"the {side} stopped by itself: see {SERVER}"
            if any(r.get("log") == "done" for r in lines(outs["server"])[-5:]):
                return outs, None
        return outs, "time limit"
    finally:
        for process in processes:  # only the two started here
            process.kill()
            process.wait()


def compare(outs):
    server, client = lines(outs["server"]), lines(outs["client"])
    samples = [r for r in client if "npcs" in r]
    times = [r["t"] for r in samples]
    fights, name = {}, None
    for row in server:
        if row.get("log", "").startswith("boss "):
            name = row["log"][5:]
            fights[name] = {"start": row["t"], "rows": [], "notes": []}
        elif name and "log" in row:
            fights[name]["notes"].append(row["log"])
        elif name:
            fights[name]["rows"].append(row)
    for name, fight in fights.items():
        problems = [n for n in fight["notes"] if n not in ("killed", "done")]
        pairs = []
        for row in fight["rows"]:
            k = bisect.bisect_left(times, row["t"])
            near = [samples[j] for j in (k - 1, k) if 0 <= j < len(samples)]
            if near:
                pairs.append((row, min(near, key=lambda r: abs(r["t"] - row["t"]))))
        fields, far, missing, extra, shots = {}, [], {}, {}, {}
        for s, c in pairs:
            mine = {(n["i"], n["n"]): n for n in c["npcs"]}
            theirs = {(n["i"], n["n"]): n for n in s["npcs"]}
            for key, n in theirs.items():
                other = mine.get(key)
                if other is None:
                    missing[key[1]] = missing.get(key[1], 0) + 1
                    continue
                far.append(((n["x"] - other["x"]) ** 2 + (n["y"] - other["y"]) ** 2) ** 0.5)
                for f, v in list((n["f"] or {}).items()) + [(f"ai[{i}]", a) for i, a in enumerate(n["ai"])]:
                    w = (other["f"] or {}).get(f) if not f.startswith("ai[") else other["ai"][int(f[3])]
                    if w is not None:
                        fields.setdefault((key[1], f), []).append((v, w))
            for key in mine:
                if key not in theirs:
                    extra[key[1]] = extra.get(key[1], 0) + 1
            for p in set(s["projectiles"]) | set(c["projectiles"]):
                shots.setdefault(p, []).append((s["projectiles"].get(p, 0), c["projectiles"].get(p, 0)))
        total = max(1, len(pairs))
        problems += [f"NPC missing on the client: {n} ({k}/{total} samples)" for n, k in missing.items() if k > 3 and k > total * 0.1]
        problems += [f"NPC only on the client: {n} ({k}/{total} samples)" for n, k in extra.items() if k > 3 and k > total * 0.1]
        if far and statistics.median(far) > 250:
            problems.append(f"positions differ by {statistics.median(far):.0f} px (median)")
        for (npc, f), values in fields.items():
            # A timer may be a few ticks ahead; a field that stays different is not synchronized
            wrong = [(a, b) for a, b in values if abs(a - b) > (20 if max(abs(a), abs(b)) > 20 else 0.5 if max(abs(a), abs(b)) <= 12 else 12)]
            if len(values) > 5 and len(wrong) > len(values) * 0.35:
                problems.append(f"{npc}.{f} differs in {len(wrong)}/{len(values)} samples, for example {wrong[len(wrong) // 2]}")
        for p, counts in shots.items():
            a, b = sum(x for x, _ in counts), sum(y for _, y in counts)
            if max(a, b) >= 12 and (min(a, b) < max(a, b) * 0.6):
                problems.append(f"projectile {p}: {a} seen by the server, {b} by the client")
        end = fight["rows"][-1]["t"] if fight["rows"] else fight["start"]
        problems += sorted({r["log"] for r in client if "log" in r and fight["start"] <= r["t"] <= end and "client-made" in r["log"]})
        print(f"{'OK  ' if not problems else 'LOOK'} {name}")
        for p in problems:
            print("      " + p)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("names", nargs="*")
    parser.add_argument("--enemies", action="store_true", help="every enemy that is not a boss, eight at a time")
    parser.add_argument("--part", default="1/1", help="only this part of the bosses, for example 2/3")
    args = parser.parse_args()
    part, parts = map(int, args.part.split("/"))
    bosses = args.names or boss_classes()
    bosses = [f"* {part} {parts}"] if args.enemies else bosses[part - 1::parts]  # the server makes the list of the enemies
    if game_running():
        sys.exit("Terraria or tModLoader is already running: close it first.")
    start = time.time()
    outs, error = play(bosses)
    compare(outs)
    for side in ("client", "server"):
        for key, count in exceptions(start, side).items():
            print(f"EXCEPTION on the {side}, x{count}: {key}")
    if error:
        sys.exit("ERROR " + error)


if __name__ == "__main__":
    main()
