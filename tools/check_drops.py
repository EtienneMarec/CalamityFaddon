"""Butin annoncé par les pages d'objets (encadrés « item drops infobox ») / vrai butin du jeu, par mode -> reports/drops.md

Compare la source, la quantité et la chance de chaque ligne au butin exporté par tools/selftest.py --mode all
(data/ingame_sources_<mode>.json, Common/Debug/ContentDump.cs), sac du boss compris. Trois listes : la source ne lâche pas l'objet,
la chance diffère, la quantité diffère. Les butins écrits en C# (hors ItemDropRule) sortent dans la première liste.

Usage : python tools/check_drops.py
"""
import glob
import json
import os
import re
from collections import defaultdict

from textcache import read

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MODES = ("FullFandom", "CalamityPlus")


def block(text, start):
    """Le modèle qui commence à start, accolades comprises."""
    depth, i = 0, start
    while i < len(text):
        if text.startswith("{{", i):
            depth += 1
            i += 2
        elif text.startswith("}}", i):
            depth -= 1
            i += 2
            if not depth:
                break
        else:
            i += 1
    return text[start:i]


def split(text, sep="|"):
    """Découpe hors des {{ }} et des [[ ]]."""
    parts, depth, last, i = [], 0, 0, 0
    while i < len(text):
        two = text[i:i + 2]
        if two in ("{{", "[["):
            depth += 1
            i += 2
        elif two in ("}}", "]]"):
            depth -= 1
            i += 2
        else:
            if text[i] == sep and not depth:
                parts.append(text[last:i])
                last = i + 1
            i += 1
    return parts + [text[last:]]


def pick(text, mode):
    """Valeur du mode dans les {{mode|Full Fandom|Calamity++}}."""
    while True:
        m = re.search(r"\{\{mode\|", text, re.I)
        if not m:
            return text
        b = block(text, m.start())
        args = split(b[2:-2])[1:]
        text = text.replace(b, (args + [""])[0 if mode == "FullFandom" else 1], 1)


def outside(text):
    """Texte sans ses parenthèses ni ses <small>, sauf celles d'un titre [[Nom (type)]]."""
    text = re.sub(r"<small>.*?</small>", "", text, flags=re.S | re.I)
    links = []
    text = re.sub(r"\[\[.*?\]\]", lambda m: links.append(m[0]) or f"\0{len(links) - 1}\0", text)
    text = re.sub(r"\([^()]*\)", "", text)
    return re.sub("\0(\\d+)\0", lambda m: links[int(m[1])], text)


def same(page, game):
    """Chance de la page retrouvée en jeu. Les tirages groupés de Calamity en donnent au moins un du lot : 25 % y devient 27 à 38 %."""
    return abs(page - game) <= max(0.6, game * 0.06) or 20 <= page <= game <= page * 1.6


def numbers(text):
    return [float(n) for n in re.findall(r"(\d+(?:\.\d+)?)\s*%", text)]


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    loot = json.load(open(os.path.join(ROOT, "WikiData", "loot.json"), encoding="utf-8"))
    titles = {p.get("title", "").lower(): p for p in index.values()}
    out = ["# Butin des pages d'objets / butin du jeu", "", "Généré par `tools/check_drops.py`, ne pas éditer.", ""]
    records = []
    for mode in MODES:
        data = json.load(open(os.path.join(ROOT, "data", f"ingame_sources_{mode}.json"), encoding="utf-8"))
        items = defaultdict(set)
        for key, name in data["names"].items():
            items[name.lower()].add(key)
        npcs, rates = defaultdict(set), defaultdict(list)
        for d in data["drops"]:
            rates[d["id"] if d["from"] == "npc" else "item:" + d["id"]] += d["rates"]
            if d["from"] == "npc":
                npcs[d.get("name", d["id"]).lower()].add(d["id"])

        def resolve_item(title):
            keys = set(items.get(title.lower(), ()))
            alias = loot["itemAliases"].get(title)
            if alias:
                keys |= items.get(alias.lower(), set())
            for c in (titles.get(title.lower()) or {}).get("calamity") or []:
                keys.add("CalamityMod/" + c["class"])
            return keys

        def resolve_npc(title, depth=0):
            keys = set(npcs.get(title.lower(), ()))
            for alias in [loot["aliases"].get(title)] if isinstance(loot["aliases"].get(title), str) else loot["aliases"].get(title) or []:
                keys |= npcs.get(alias.lower(), set())
            page = titles.get(title.lower()) or {}
            for c in page.get("calamity") or []:
                folder = os.path.basename(os.path.dirname(c["file"].replace("\\", "/")))
                keys.add("CalamityMod/" + c["class"])
                if page.get("status") != "group" and folder not in ("NormalNPCs", "NPCs"):
                    siblings = glob.glob(os.path.join(ROOT, os.path.dirname(c["file"].replace("\\", "/")), "*.cs"))
                    if len(siblings) < 25:
                        keys |= {"CalamityMod/" + os.path.basename(s)[:-3] for s in siblings}
            if page.get("kind") == "redirect" and depth < 3:
                keys |= resolve_npc(re.sub(r"^\w+:", "", page["target"].split("#")[0]), depth + 1)
            return keys

        if data.get("rerated"):
            out += [f"## {mode} : chances et quantités de la page à la place de celles du jeu ({len(data['rerated'])})", ""] + [f"- {r}" for r in sorted(data["rerated"])] + [""]
        missing, chances, amounts, unknown, count = [], [], [], [], 0
        for path in sorted(glob.glob(os.path.join(ROOT, "wiki", "Main", "*.txt"))):
            text = pick(read(path), mode)
            title = None
            for m in re.finditer(r"\{\{\s*item drops infobox", text, re.I):
                title = title or next((p["title"] for p in [index.get(os.path.basename(path)[:-4])] if p and p.get("title")), os.path.basename(path)[:-4])
                keys = resolve_item(title)
                body = block(text, m.start())
                parts = [re.sub(r"^\s*\d\s*=", "", p).strip() for p in split(body[2:-2])[1:]]
                parts = [p for p in parts if not re.match(r"^\w+\s*=", p)]
                while parts and not parts[0]:
                    parts.pop(0)
                for k in range(0, len(parts) - 2, 3):
                    source, amount, chance = parts[k:k + 3]
                    # « Boss (après [[autre boss]]) » : seul le premier est la source
                    for name in re.findall(r"\[\[(?:tgc:)?([^|\]#]+)", outside(source)):
                        name = name.strip()
                        ids = [i for i in resolve_npc(name) if i in rates]
                        if not keys or not ids:
                            unknown.append(f"{title} ← {name}" + ("" if keys else " (objet inconnu)"))
                            continue
                        count += 1
                        bags = {"item:" + r[0] for i in ids for r in rates[i] if "item:" + r[0] in rates}
                        found = [r for i in [*ids, *bags, "every NPC"] for r in rates[i] if r[0] in keys]
                        records.append({"mode": mode, "path": path, "item": title, "npc": name, "source": source, "amount": amount, "chance": chance, "found": found, "boss": bool(bags)})
                        if not found:
                            missing.append(f"{title} ← {name} ({chance[:60]})")
                            continue
                        real = sorted({round(r[3] * 100, 2) for r in found})
                        wrong = [n for n in numbers(chance) if not any(same(n, x) for x in real)]
                        if wrong:
                            chances.append(f"{title} ← {name} : page {'/'.join(map(str, numbers(chance)))} %, jeu {'/'.join(map(str, real))} %")
                        ranges = {(int(a), int(b or a)) for a, b in re.findall(r"(?<![\d.])(\d+)(?:\s*[-–]\s*(\d+))?(?![\d%.])", re.sub(r"<[^>]*>", " ", amount))}
                        have = {(r[1], r[2]) for r in found}
                        if ranges and not ranges & have:
                            amounts.append(f"{title} ← {name} : page {sorted(ranges)}, jeu {sorted(have)}")
        print(f"{mode}: {count} lignes, {len(missing)} sans butin, {len(chances)} chances, {len(amounts)} quantités, {len(unknown)} non résolues")
        for label, rows in (("Source qui ne lâche pas l'objet", missing), ("Chance différente", chances), ("Quantité différente", amounts), ("Non résolu", unknown)):
            out += [f"## {mode} : {label} ({len(rows)})", ""] + [f"- {r}" for r in dict.fromkeys(rows)] + [""]
    with open(os.path.join(ROOT, "reports", "drops.md"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(out))
    return records


if __name__ == "__main__":
    main()
