"""Page « Debuffs by mode » de wiki/ : armes et ennemis de Calamity dont les debuffs diffèrent entre Full Fandom et Calamity++.

Lit WikiData/debuffs.json (gen_debuffs.py), le code de Calamity et les infobox des armes portées ; les noms affichés viennent de
data/ingame_debuffs_*.json (selftest.py --debuffs).

Usage : python tools/gen_debuff_modes_page.py
"""
import collections
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, norm  # noqa: E402
from check_debuffs import key, page_debuffs  # noqa: E402
from gen_debuffs import KEYS, NOT_DEBUFFS, SAME, buffs, chain, load_new, bodies  # noqa: E402

WIKI = os.path.join(ROOT, "wiki")
TITLE = "Debuffs by mode"
OUT = os.path.join(WIKI, "Main", TITLE + ".txt")
# Noms internes que ni le relevé du jeu ni un découpage par majuscules ne donnent
NAMES = {"Daybreak": "Daybroken", "OnFire": "On Fire!", "OnFire3": "Hellfire", "Frostburn2": "Frostbite", "ShadowFlame": "Shadowflame", "Venom": "Acid Venom",
         "Rabies": "Feral Bite", "Wet": "Wet", "VortexDebuff": "Distorted"}


def contact(src):
    """Debuffs du contact dans le code de Calamity : {nom: durée}."""
    out = {}
    body = re.sub(r"//[^\n]*", "", bodies(src, ("OnHitPlayer",)))
    for m in re.finditer(r"AddBuff\((?:ModContent\.)?(?:BuffType<([\w.]+)>\(\)|BuffID\.(\w+)), *(\w+)", body):
        name = (m.group(1) or m.group(2)).split(".")[-1]
        out[SAME.get(name, name)] = [int(m.group(3))] if m.group(3).isdigit() else []
    return out


def seconds(value):
    """« 2 s » pour une durée du JSON (nombre ou objet) ou une liste de durées lues dans le code."""
    if isinstance(value, dict):
        times = [value.get(k) for k in ("time", "max", "crit", "stealth")]
    else:
        times = value if isinstance(value, list) else [value]
    times = sorted({t for v in times for t in (v if isinstance(v, tuple) else (v,)) if isinstance(t, (int, float)) and t > 0})
    shown = ["%g" % round(t / 60, 2) for t in times]
    return "" if not shown else (shown[0] if len(shown) == 1 else shown[0] + "–" + shown[-1]) + " s"


def main():
    data = json.load(open(os.path.join(ROOT, "WikiData", "debuffs.json"), encoding="utf-8"))
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    titles = json.load(open(os.path.join(WIKI, "index.json"), encoding="utf-8"))
    known = {norm(t): t for p, t in titles.items() if p.startswith("Main/")}
    names, seen = {}, {}
    for mode in ("FullFandom", "CalamityPlus"):
        game = json.load(open(os.path.join(ROOT, "data", f"ingame_debuffs_{mode}.json"), encoding="utf-8"))
        for k, v in game["names"].items():
            names[k.split("/")[-1]] = v
        for it in game["items"]:
            for shot in it["results"]:
                seen.setdefault((mode, it["cls"]), set()).update(key(game["names"].get(k, k)) for k in shot.get("onNPC") or {})
    new, plain = load_new(), set()

    def display(name):
        return NAMES.get(name) or names.get(name) or re.sub(r"(?<=[a-z])(?=[A-Z])", " ", name)

    def show(name, value):
        text = display(name)
        if norm(text) not in known:
            plain.add(text)
        time = seconds(value)
        return ("{{item|%s}}" % known.get(norm(text), text) if norm(text) in known else text) + (" (%s)" % time if time else "")

    full, plus = collections.defaultdict(dict), collections.defaultdict(dict)
    for kind in ("projectiles", "items"):
        for q, e in data[kind].items():
            now = buffs(new[q][1])
            for title in e["pages"]:
                for name, value in {**e.get("add", {}), **{v: None for v in (e.get("swap") or {}).values()}}.items():
                    full[title].setdefault(name, value)
                    if name in now:
                        plus[title].setdefault(name, now[name])
                for name in list(e.get("remove", [])) + list(e.get("swap") or {}):
                    plus[title].setdefault(name, now.get(name))

    # Armes au comportement refait en Full Fandom : leur page fait foi, le code de Calamity donne l'autre mode
    ours = ""
    for folder, _, files in os.walk(os.path.join(ROOT, "Common", "Legacy")):
        ours += "".join(open(os.path.join(folder, f), encoding="utf-8-sig").read() for f in files if f.endswith(".cs"))
    ported = set(re.findall(r"\b(?:OldWeapon|OldGun|OldSword)<(\w+)>", ours))
    for title, p in index.items():
        classes = [c["class"] for c in p.get("calamity") or []]
        if len(classes) != 1 or classes[0] not in ported or classes[0] not in new or p.get("infobox") != "item infobox":
            continue
        page = {KEYS.get(k, v[0]): v[2] for k, v in page_debuffs(p["fields"], "fandom").items()}
        now = {}
        for q in [classes[0]] + chain(classes[0], new):
            for name, times in buffs(new[q][1]).items():
                if name not in NOT_DEBUFFS and "Tag" not in name:
                    now.setdefault(name, []).extend(t for t in times if not isinstance(t, str))
        full.pop(title, None), plus.pop(title, None)
        full[title] = {n: v for n, v in page.items() if n not in now}
        plus[title] = {n: v for n, v in now.items() if n not in page}

    # Ce qui a été vu en jeu l'emporte : un debuff infligé aussi dans l'autre mode n'est pas une différence
    for title in {*full, *plus}:
        cls = index[title]["calamity"][0]["class"]
        for mine, other, mode in ((full, plus, "CalamityPlus"), (plus, full, "FullFandom")):
            for name in [n for n in mine[title] if n not in other[title] and key(display(n)) in seen.get((mode, cls), ())]:
                del mine[title][name]

    enemies = {}
    for title, p in index.items():
        for c in p.get("calamity") or []:
            e = data["npcs"].get(c["class"])
            path = os.path.join(ROOT, (c.get("file") or "").replace("\\", os.sep))
            if e and os.path.isfile(path):
                now = contact(open(path, encoding="utf-8-sig").read())
                a, b = enemies.setdefault(title, ({}, {}))
                a.update(e.get("add", {}))
                b.update({n: now.get(n) for n in e.get("remove", [])})
                b.update({n: now[n] for n in e.get("add", {}) if n in now})

    def table(rows):
        out = ['{| class="terraria sortable lined"', "! Name", "! Full Fandom", "! Calamity++"]
        for title, a, b in rows:
            same = [n for n in a if n in b and seconds(a[n]) == seconds(b[n])]
            a, b = {n: v for n, v in a.items() if n not in same}, {n: v for n, v in b.items() if n not in same}
            if a or b:
                out += ["|-", "| {{item|%s}}" % index[title]["title"],
                        "| " + ("<br/>".join(show(n, v) for n, v in sorted(a.items())) or "—"),
                        "| " + ("<br/>".join(show(n, v) for n, v in sorted(b.items())) or "—")]
        return out + ["|}"]

    weapons = table((t, full[t], plus[t]) for t in sorted({*full, *plus}, key=str.lower))
    foes = table((t, *enemies[t]) for t in sorted(enemies, key=str.lower))
    lines = ["This page lists the weapons and the enemies of Calamity whose [[debuffs]] are not the same in the two modes. Only the debuffs that differ "
             "are shown: a debuff that is missing from a row is the same in both modes. The infobox of each page gives the debuffs of Full Fandom.", "",
             "== Weapons ==", *weapons, "", "== Enemies (contact) ==", *foes, "", "[[Category:Lists]]"]
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")
    path = "Main/%s.txt" % TITLE
    if path not in titles:
        titles[path] = TITLE
        with open(os.path.join(WIKI, "index.json"), "w", encoding="utf-8") as f:
            json.dump(titles, f, ensure_ascii=False, indent=0)
    print(f"{TITLE} : {weapons.count('|-')} armes, {foes.count('|-')} ennemis ; sans page : {', '.join(sorted(plain)) or 'aucun'}")


if __name__ == "__main__":
    main()
