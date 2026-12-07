"""Page Events de wiki/ (07/12, demande de l'utilisateur : la page n'existait pas sur le Fandom, 19 pages y renvoient),
rangée comme celle du wiki officiel (calamitymod.wiki.gg/wiki/Events) : une section par événement, image, premier
paragraphe et lien vers la page détaillée.

Événements vanilla : sections de la page Invasions (le nom du Fandom pour cette page). Événements de Calamity et du
Fandom : pages de la catégorie Events / Invasions qui ne sont pas des sections d'Invasions.

Usage : python tools/gen_events_page.py   (réécrit wiki/Main/Events.txt)
"""
import json
import os
import re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WIKI = os.path.join(ROOT, "wiki")
OUT = os.path.join(WIKI, "Main", "Events.txt")

# sections d'Invasions qui décrivent des événements de Terraria (les autres ont leur page ci-dessous)
VANILLA = ["Blood Moon", "Goblin Army", "Rain", "Sandstorm", "Pirate Invasion", "Frost Legion", "Solar Eclipse",
           "Frost Moon", "Pumpkin Moon", "Old One's Army", "Martian Madness", "Lunar Invasions"]
# autres noms de section visés par les redirections du Fandom (Lunar Events -> Events#Lunar Events)
ANCHORS = {"Lunar Invasions": ["Lunar Events"], "Martian Madness": ["Martian Invasion"]}
# événements propres au mod, par type : titre de la page
UNIQUE = [
    ("Weather events", ["Acid Rain", "Jelly Monsoon"]),
    ("Random events", ["Ogswarm", "Hydrabots Invasion", "Umbrus Eclipse"]),
    ("Summoned events", ["Genesis (event)", "Mechanical Horde", "22 Bullet Theory"]),
    ("Boss rushes", ["Challenge Rush", "Ultimate Challenge Rush", "Super Ultimate Final Challenge Rush"]),
]


def page_text(title):
    files = {v: k for k, v in json.load(open(os.path.join(WIKI, "index.json"), encoding="utf-8")).items()}
    return open(os.path.join(WIKI, files[title]), encoding="utf-8").read()


def first_paragraph(text):
    """Première ligne de prose (pas un modèle, une image, un tableau ou un titre)."""
    depth = 0
    for line in text.split("\n"):
        s = line.strip()
        opened = depth
        depth += s.count("{{") - s.count("}}")
        if opened > 0 or not s or s.startswith(("{{", "|", "}}", "[[File:", "[[Category:", "<", "=", "!", "*", ":")):
            continue
        return s
    return ""


def image_of(text):
    m = re.search(r"^\s*\|\s*image\s*=\s*([^|\n}]+?\.(?:png|gif|jpg))", text, re.M | re.I) \
        or re.search(r"\[\[File:([^|\]]+)", text)
    return m.group(1).strip() if m else None


def section(title, text, main):
    out = [f"=== {title} ==="]
    image = image_of(text)
    if image:
        out.append(f"[[File:{image}|right|x50px|link={main.split('#')[0]}]]")
    out.append(first_paragraph(text))
    out.append(f"''Main article: [[{main}]]''")
    out.append("{{clear}}")
    return "\n".join(out)


def main():
    invasions = page_text("Invasions")
    parts = re.split(r"^==\s*(.+?)\s*==\s*$", invasions, flags=re.M)
    sections = {re.sub(r"\s*\{\{.*", "", parts[i]).strip(): parts[i + 1] for i in range(1, len(parts) - 1, 2)}
    lines = ["The Calamity Mod adds new drops and mechanics to existing vanilla events, as well as new unique events.",
             "", "== Vanilla events =="]
    # section entière d'Invasions (butin, ennemis) : les redirections du Fandom (Blood Moon -> Events#Blood Moon)
    # visent ces sections ; lien vers la page de l'événement quand elle en a une (pas une redirection)
    for name in VANILLA:
        if name not in sections:
            print("section absente d'Invasions :", name)
            continue
        lines.append(f"=== {name} ===")
        lines += [f'<span id="{a}"></span>' for a in ANCHORS.get(name, [])]
        lines.append(sections[name].strip())
        path = os.path.join(WIKI, "Main", name + ".txt")
        if os.path.exists(path) and not open(path, encoding="utf-8").read().lstrip().upper().startswith("#REDIRECT"):
            lines.append(f"''Main article: [[{name}]]''")
        lines += ["{{clear}}", ""]
    # table des matières à deux niveaux (07/12, demande de l'utilisateur) : un type d'événement du mod = une section,
    # comme « Vanilla events »
    for kind, titles in UNIQUE:
        lines.append(f"== {kind} ==")
        for title in titles:
            lines += [section(title, page_text(title), title), ""]
    lines += ["== See Also ==", "*[[Invasions]]", "*[[Biomes]]", "*[[Challenges]]", "", "{{Game mechanics}}",
              "[[Category:Events]]", "[[Category:Game mechanics]]"]
    open(OUT, "w", encoding="utf-8").write("\n".join(lines) + "\n")
    print("wiki/Main/Events.txt :", sum(1 for x in lines if x.startswith(("=== ", "==== "))), "événements")


if __name__ == "__main__":
    main()
