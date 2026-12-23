"""Écrit dans wiki/ l'infobulle de Calamity++ quand la page ne donne que celle de Full Fandom.

Une page est concernée quand l'objet de Calamity affiche bien le texte de la page en Full Fandom, mais un autre en Calamity++
(relevé de l'auto-test, data/ingame_*.json). Le champ devient {{mode|texte de la page|<br/>texte du jeu en Calamity++}}.
Une page qui a déjà un {{mode}} dans ce champ n'est pas touchée.

Usage : python tools/selftest.py --mode all, puis python tools/gen_plus_tooltips.py [--write] [--show N]
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from check_tooltips import MODES, SKIP_GAME, SKIP_WIKI, close, lines  # noqa: E402
from wiki_index import ROOT, norm, pick_mode  # noqa: E402

WIKI = os.path.join(ROOT, "wiki", "Main")


def load(*path):
    with open(os.path.join(ROOT, *path), encoding="utf-8") as f:
        return json.load(f)


def buff_names(index):
    """Classe de debuff -> titre de sa page."""
    names = {}
    for page in index.values():
        for c in page.get("calamity") or []:
            names.setdefault(c["class"], page["title"])
    return names


def display_names():
    """Classe -> nom affiché par Calamity (fichiers de localisation), pour un debuff sans page."""
    names = {}
    folder = os.path.join(ROOT, "OtherMods", "CalamityModPublic", "Localization")
    for base, _, files in os.walk(folder):
        for name in files:
            if "en-US" not in base + name or not name.endswith(".hjson"):
                continue
            with open(os.path.join(base, name), encoding="utf-8-sig") as f:
                for m in re.finditer(r"^\s*(\w+)\s*:?\s*\{\s*\n\s*DisplayName:\s*(.+)$|^\s*(\w+)\.DisplayName:\s*(.+)$", f.read(), re.M):
                    names.setdefault(m.group(1) or m.group(3), (m.group(2) or m.group(4)).strip())
    return names


def to_wikitext(tooltip, pages, titles, names, unknown):
    def buff(m):
        cls = m.group(1)
        if cls in pages:
            return f"[[{pages[cls]}]]"
        if "/" not in m.group(0):
            # Debuff de Terraria
            name = {"OnFire": "On Fire!", "OnFire3": "Hellfire", "CursedInferno": "Cursed Inferno", "Frostburn2": "Frostbite"}.get(
                cls, re.sub(r"(?<=[a-z])(?=[A-Z])", " ", cls))
            return f"[[{name}]]" if name in titles else name
        if cls not in names:
            unknown.add(cls)
        return names.get(cls, cls)

    out = []
    for line in "\n".join(tooltip).split("\n"):
        if line.startswith("Current ") or SKIP_GAME.match(line.strip()) or SKIP_GAME.match(re.sub(r"\[c/\w+:|\]", "", line)):
            continue
        t = re.sub(r"\[cbuff(?:plr)?:(?:\w+/)?(\w+)\]", buff, line)
        t = re.sub(r"\[ceffect/\w+:([^\]]*)\]", r"\1", t)
        t = re.sub(r"\[i(?:/[^:\]]*)?:[^\]]*\]\s*", "", t)
        for _ in range(3):
            t = re.sub(r"\[c/[0-9a-fA-F]+:((?:[^\[\]]|\[\[[^\]]*\]\])*)\]", r"\1", t)
        # Touche choisie par le joueur et valeur du moment : rien à écrire sur une page
        t = re.sub(r"\s*\(Current[^)]*\)", "", t.replace("[KEY]", "the assigned hotkey"))
        t = re.sub(r"\s+", " ", t).strip()
        if t:
            out.append(t)
    return "<br/>".join(out)


def main():
    index = load("data", "wiki_index.json")
    pages, names, unknown = buff_names(index), display_names(), set()
    titles = {p["title"] for p in index.values()}
    items = {}
    for mode, name in MODES.items():
        for it in load("data", f"ingame_{name}.json")["items"]:
            if not it["hidden"]:
                items.setdefault((mode, norm(it["name"])), []).append(it)

    done, skipped = [], []
    for page in sorted(index.values(), key=lambda p: p["title"]):
        tip = (page.get("fields") or {}).get("tooltip")
        found = {mode: items.get((mode, norm(page["title"])), []) for mode in MODES}
        if not tip or any(len(v) != 1 for v in found.values()):
            continue
        # Un objet porté remplace celui de Calamity en Full Fandom seulement (Night's Gaze = Vega) ; visible dans les deux modes, c'est le nôtre
        if found["plus"][0]["mod"] != "CalamityMod":
            continue

        def missing(mode):
            """Lignes de la page que le jeu n'affiche pas dans ce mode."""
            game = {p for _, p in lines("\n".join(found[mode][0]["tooltip"]))}
            text = " ".join(p for _, p in lines("\n".join(found[mode][0]["tooltip"])))
            return [r for r, p in lines(pick_mode(tip, mode)) if not SKIP_GAME.match(r) and not SKIP_WIKI.match(p) and p not in text and not close(p, game)]

        if missing("fandom") or not missing("plus"):
            continue
        plus = to_wikitext(found["plus"][0]["tooltip"], pages, titles, names, unknown)
        path = os.path.join(WIKI, page["file"])
        with open(path, encoding="utf-8", newline="") as f:
            raw = f.read()
        fields = list(re.finditer(r"^(\|[ \t]*tooltip[ \t]*=[ \t]*)([^\r\n]*?)([ \t]*)(?=\r?$)", raw, re.M))
        value = fields[0].group(2) if len(fields) == 1 else ""
        reason = ("champ introuvable ou répété" if len(fields) != 1 or not value else "déjà {{mode}}" if "{{mode" in value.lower()
                  else "texte vide en Calamity++" if not plus else "signe = ou |" if "=" in value + plus or "|" in plus
                  else "champ sur plusieurs lignes" if value.count("{{") != value.count("}}") else None)
        if reason:
            skipped.append(f"{page['title']} : {reason}")
            continue
        # Une barre verticale hors lien et hors modèle couperait le paramètre
        if "|" in re.sub(r"\[\[[^\]]*\]\]|\{\{[^{}]*\}\}", "", value):
            skipped.append(f"{page['title']} : barre verticale")
            continue
        start, end = fields[0].span(2)
        new = raw[:start] + "{{mode|" + value + "|<br/>" + plus + "}}" + raw[end:]
        done.append((page["title"], value, plus))
        if "--write" in sys.argv:
            with open(path, "w", encoding="utf-8", newline="") as f:
                f.write(new)

    show = int(sys.argv[sys.argv.index("--show") + 1]) if "--show" in sys.argv else 0
    for title, value, plus in done[::max(1, len(done) // show)] if show else []:
        print(f"== {title}\n  FF  {value}\n  C++ {plus}")
    print(f"{len(done)} pages {'écrites' if '--write' in sys.argv else 'à écrire'}, {len(skipped)} laissées")
    print("\n".join("  " + s for s in skipped))
    if unknown:
        print("Debuffs sans nom :", ", ".join(sorted(unknown)))


if __name__ == "__main__":
    main()
