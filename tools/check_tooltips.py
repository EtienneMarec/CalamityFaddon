"""Compare les infobulles de wiki/ à celles du jeu, dans chaque mode -> reports/tooltips.md.

Les textes du jeu viennent de l'auto-test (Common/Debug/ContentDump.cs -> data/ingame_<mode>.json) : lancer d'abord
`python tools/selftest.py --mode all`, et `python tools/wiki_index.py` si des pages ont changé.
Une ligne du wiki absente du jeu est « ancienne » si Calamity l'a eue dans une de ses versions (data/old_tooltips.json), sinon
« wiki seul » : ce sont celles-là qu'il faut lire, soit le jeu oublie quelque chose, soit la page décrit autre chose.

Usage : python tools/check_tooltips.py [--mod | --calamity] [--show]   (--show : affiche aussi les lignes « wiki seul »)
"""
import difflib
import html
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, norm, pick_mode  # noqa: E402

MODES = {"fandom": "FullFandom", "plus": "CalamityPlus"}
# Lignes que le jeu ajoute et que les pages n'écrivent pas (ou ailleurs)
SKIP_GAME = re.compile(r"^(elements?:|\[c/\w+:elements|current charge|you don.t have sufficient knowledge|the .* schematic must|- .* item -|hold left(control| ?shift)|hold shift)", re.I)

# Terraria affiche déjà les effets d'un aliment ; « Equipable » et « Consumable » viennent du type de l'objet
SKIP_WIKI = re.compile(r"^(increases life regeneration|equipable|consumable|material|- .* item -|spy weapon)$")


def buff_names():
    """Classe de debuff -> nom affiché, pour les balises [cbuff:Mod/Classe] des infobulles."""
    names = {}
    for path in ("OtherMods/CalamityModPublic/Localization/en-US/Mods.CalamityMod.Buffs.hjson",
                 "Localization/en-US/Mods.CalamityMod.hjson", "Localization/en-US/Mods.CalamityFandom.hjson"):
        path = os.path.join(ROOT, path)
        if os.path.exists(path):
            text = open(path, encoding="utf-8").read()
            names.update(re.findall(r"^\s*(\w+): \{\s*DisplayName: ([^\n]+)$", text, re.M))
            names.update(re.findall(r"^\s*(?:Buffs\.)?(\w+)\.DisplayName: ([^\n]+)$", text, re.M))
    return names


BUFFS = buff_names()


def plain(text):
    """Texte comparable : sans balises, liens, modèles ni ponctuation."""
    t = html.unescape(text)
    t = re.sub(r"\[cbuff\w*:(?:\w+/)?(\w+)\]", lambda m: BUFFS.get(m[1], m[1]), t)
    t = re.sub(r"\[ceffect/\w+:([^\]]*)\]", r"\1", t)
    t = re.sub(r"\[KEY\]|\{\{\s*key\s*\|\s*(?!open\b)[^{}]*\}\}", "key", t)
    t = re.sub(r"\{\{\s*key\s*\|\s*open\s*\}\}", "right click", t, flags=re.I)
    t = re.sub(r"\{\{\s*color\s*\|([^{}|]*)\|[^{}]*\}\}", r"\1", t, flags=re.I)
    t = re.sub(r"\[c/[0-9a-fA-F]+:([^\]]*)\]", r"\1", t)
    t = re.sub(r"\[i(?:/[^:\]]*)?:[^\]]*\]", "", t)
    t = re.sub(r"\[\[(?:[^|\]]*\|)?([^\]]*)\]\]", r"\1", t)
    for _ in range(3):
        t = re.sub(r"\{\{[^{}|]*\|(?:[^{}]*\|)?([^{}|]*)\}\}", r"\1", t)
    t = re.sub(r"\{\{[^{}]*\}\}|<[^>]*>|'{2,}", "", t)
    return re.sub(r"[^a-z0-9%+]+", " ", t.lower()).strip()


def lines(text):
    parts = re.split(r"<\s*/?\s*br\s*/?\s*>|\n", text)
    return [(p.strip(), plain(p)) for p in parts if plain(p)]


def close(a, pool, ratio=0.86):
    """Même phrase à une faute près ; un nombre qui diffère compte comme une différence."""
    if a in pool:
        return True
    figures = re.findall(r"\d+", a)
    return any(re.findall(r"\d+", b) == figures and difflib.SequenceMatcher(None, a, b).ratio() >= ratio for b in pool)


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    old = json.load(open(os.path.join(ROOT, "data", "old_tooltips.json"), encoding="utf-8"))
    ancient = {}
    for cls, versions in old["items"].items():
        ancient[cls] = {p for v in versions for _, p in lines(v[2] or "")}
    for cls, strings in old["strings"].items():
        ancient.setdefault(cls, set()).update(p for s in strings for _, p in lines(s.replace("\\n", "\n")))

    found = {}  # (mod, titre, classe) -> {mode: (seulement wiki, anciennes, seulement jeu)}
    compared = {}
    for mode, name in MODES.items():
        path = os.path.join(ROOT, "data", f"ingame_{name}.json")
        if not os.path.exists(path):
            sys.exit(f"{path} absent : lancer python tools/selftest.py --mode all")
        by_name = {}
        for it in json.load(open(path, encoding="utf-8"))["items"]:
            by_name.setdefault(norm(it["name"]), []).append(it)
        for page in index.values():
            tip = (page.get("fields") or {}).get("tooltip")
            if not tip:
                continue
            for it in by_name.get(norm(page["title"]), []):
                if it["hidden"]:
                    continue
                wiki = [(r, p) for r, p in lines(pick_mode(tip, mode)) if not SKIP_GAME.match(r) and not SKIP_WIKI.match(p)]
                game = [(r, p) for r, p in lines("\n".join(it["tooltip"])) if not SKIP_GAME.match(r.strip()) and not SKIP_GAME.match(re.sub(r"\[c/\w+:|\]", "", r))]
                key = (it["mod"], page["title"], it["cls"])
                compared.setdefault(it["mod"], set()).add(page["title"])
                gp, wp = {p for _, p in game}, {p for _, p in wiki}
                # Une phrase coupée autrement (retour à la ligne) n'est pas une différence
                gall, wall = " ".join(p for _, p in game), " ".join(p for _, p in wiki)
                missing = [(r, p) for r, p in wiki if p not in gall and not close(p, gp)]
                extra = [r for r, p in game if p not in wall and not close(p, wp)]
                if missing or extra:
                    past = ancient.get(it["cls"], set())
                    found.setdefault(key, {})[mode] = ([r for r, p in missing if not close(p, past)],
                                                       [r for r, p in missing if close(p, past)], extra)

    out = ["# Infobulles du wiki et du jeu", "", "_Généré par `tools/check_tooltips.py`._", ""]
    for mod, title in (("CalamityFandom", "Objets du mod"), ("CalamityMod", "Objets de Calamity")):
        if ("--mod" in sys.argv and mod != "CalamityFandom") or ("--calamity" in sys.argv and mod == "CalamityFandom"):
            continue
        rows = {k: v for k, v in sorted(found.items()) if k[0] == mod}
        for mode in MODES:
            only = sum(1 for v in rows.values() if v.get(mode, ([],))[0])
            past = sum(1 for v in rows.values() if mode in v and v[mode][1])
            print(f"{title}, {MODES[mode]} : {len(compared.get(mod, ()))} pages comparées ; {only} avec une ligne « wiki seul », {past} avec une ancienne ligne")
        out += [f"## {title} : {len(rows)} pages sur {len(compared.get(mod, ()))}", ""]
        for (_, page, cls), modes in rows.items():
            out.append(f"### {page} (`{cls}`)")
            same = len(modes) == 2 and modes["fandom"] == modes["plus"]
            for mode, (only, past, extra) in modes.items():
                if same and mode == "plus":
                    continue
                out.append(f"- **{'Les deux modes' if same else MODES[mode]}**")
                out += [f"  - {label} : {r}" for label, group in (("wiki seul", only), ("wiki, ancienne", past), ("jeu seul", extra)) for r in group]
                if "--show" in sys.argv and only:
                    print(f"{page} [{'2' if same else mode}] W: {' / '.join(only)} || G: {' / '.join(extra)}")
            out.append("")
    with open(os.path.join(ROOT, "reports", "tooltips.md"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(out) + "\n")


if __name__ == "__main__":
    main()
