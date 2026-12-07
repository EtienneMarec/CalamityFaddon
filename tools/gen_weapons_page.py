"""Page « Weapons » de notre wiki (wiki/Main/Weapons.txt), rangée comme celle du wiki officiel
(calamitymod.wiki.gg/wiki/Weapons) : classe, puis type d'arme, puis stade de progression.

Les armes viennent des infobox de wiki/ (data/wiki_index.json, `type = Weapon`) : classe d'après `damagetype`, type
d'après les catégories de la page (Swords, Bows...), stade d'après la rareté (0-3 : pré-Hardmode, 4-10 : Hardmode,
11 et plus : Godseeker Mode, le nom du post-Moon Lord sur le Fandom ; raretés du Fandom « a » (Draedon's Arsenal), C1 à C4 et rainbow à part). Les phrases qui
présentent chaque type sont la première phrase de la page du type sur notre wiki (Bows, Wands...).

    python tools/gen_weapons_page.py      # après tools/wiki_index.py
"""
import json
import os
import re
from collections import defaultdict

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WIKI_MAIN = os.path.join(ROOT, "wiki", "Main")
OUT = os.path.join(WIKI_MAIN, "Weapons.txt")

# classe -> (titre de la section, page de la classe, [(catégorie, page du type, titre affiché)])
CLASSES = [
    ("Melee", "Melee weapons", [("Swords", "Swords", "Swords"), ("Shortswords", "Shortswords", "Shortswords"),
                                ("Spears", "Spears", "Spears"), ("Yoyos", "Yoyos", "Yoyos"), ("Flails", "Flails", "Flails"),
                                ("Boomerangs", "Boomerangs", "Boomerangs")]),
    ("Ranged", "Ranged weapons", [("Bows", "Bows", "Bows"), ("Repeaters", "Repeaters", "Repeaters"), ("Guns", "Guns", "Guns"),
                                  ("Launchers", "Launchers", "Launchers"), ("Flamethrowers", "Flamethrowers", "Flamethrowers"),
                                  ("Dart guns", "Dart guns", "Dart guns")]),
    ("Magic", "Magic weapons", [("Wands", "Wands", "Wands"), ("Spell tomes", "Spell tomes", "Spell tomes"),
                                ("Magic guns", "Magic guns", "Magic guns")]),
    ("Summon", "Summon weapons", [("Whips", "Whips", "Whips")]),
    ("Spy", "Spy weapons", [("Daggers", "Daggers", "Daggers"), ("Javelins", "Javelins", "Javelins"),
                            ("Spiky Balls", "Spiky Balls", "Spiky Balls"), ("Bombs", "Bombs", "Bombs"),
                            ("Boomerangs", "Boomerangs", "Boomerangs")]),
    ("Classless", "Classless weapons", []),
]
OTHER = {"Melee": "Other melee weapons", "Ranged": "Other ranged weapons", "Magic": "Staves and other magic weapons",
         "Summon": "Minions and sentries", "Spy": "Other spy weapons", "Classless": "Classless weapons"}
STAGES = [("pre", "[[Pre-Hardmode]]"), ("hm", "[[Hardmode]]"), ("gs", "[[Godseeker Mode]]"),
          ("arsenal", "Draedon's Arsenal {{rare|a}}"), ("c", "[[Rarity|C rarities]] (C1 to C4)"),
          ("rainbow", "[[Rarity|Rainbow rarity]] {{rare|rainbow}}"), ("special", "Rarity not given")]


def class_of(fields):
    t = (fields.get("damagetype") or fields.get("class") or "").strip().lower()
    t = re.sub(r"\[\[(?:[^\]|]*\|)?([^\]]*)\]\]", r"\1", t)
    for key, names in (("Melee", ("melee",)), ("Ranged", ("ranged",)), ("Magic", ("magic",)),
                       ("Summon", ("summon", "minion", "sentry", "whip")), ("Spy", ("rogue", "spy", "throwing"))):
        if any(n in t for n in names):
            return key
    return "Classless"


def stage_of(rare):
    rare = (rare or "").strip().lower()
    if rare in ("a", "arsenal"):
        return "arsenal"
    if re.fullmatch(r"c[1-4]", rare):
        return "c"
    if rare in ("rainbow", "-12"):
        return "rainbow"
    m = re.match(r"(-?\d+)$", rare)
    if not m:
        return "special"
    r = int(m.group(1))
    return "pre" if r <= 3 else "hm" if r <= 10 else "gs"


def page_exists(title):
    """Page de wiki/Main qui existe et ne redirige pas vers une page absente (Whips n'existe pas : Whip y redirige)."""
    path = os.path.join(WIKI_MAIN, title + ".txt")
    if not os.path.exists(path):
        return False
    m = re.match(r"\s*#redirect\s*\[\[([^\]|#]+)", open(path, encoding="utf-8").read(), re.I)
    return not m or os.path.exists(os.path.join(WIKI_MAIN, m.group(1).strip() + ".txt"))


def sort_key(name):
    return re.sub(r"^The ", "", name).lower()


def first_sentence(title):
    path = os.path.join(WIKI_MAIN, title + ".txt")
    if not os.path.exists(path):
        return None
    text = open(path, encoding="utf-8").read()
    text = re.sub(r"\{\{[^{}]*\}\}", "", text)
    text = re.sub(r"\{\|.*?\|\}", "", text, flags=re.S)
    for line in text.split("\n"):
        line = line.strip()
        if line and not line.startswith(("[[File", "[[Image", "{", "|", "!", "=", "*", "<", "__")) and "'''" in line:
            m = re.match(r"(.+?[.!?])(\s|$)", line)
            return (m.group(1) if m else line).replace("'''", "")
    return None


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    groups = defaultdict(lambda: defaultdict(list))  # (classe, type) -> stade -> [noms]
    # images du wiki en ligne (sprites du mod compris, tools/miraheze_export.py) : une page sans sprite du Fandom peut en avoir une
    path = os.path.join(ROOT, "miraheze", "files.json")
    exported = json.load(open(path, encoding="utf-8")) if os.path.exists(path) else {}
    count, no_sprite = 0, set()  # pages sans sprite (Bloodinator 1...) : nom seul, pas d'image rouge
    for page in index.values():
        f = page.get("fields") or {}
        if page.get("kind") != "content" or not f.get("type", "").strip().lower().startswith("weapon"):
            continue
        title = page["title"]
        if "/" in title:
            continue
        cls = class_of(f)
        cats = set(page.get("categories", []))
        # « Swords » en dernier : les pages des épées courtes portent aussi la catégorie Swords
        kinds = sorted(dict((c[0], c) for c in CLASSES)[cls][2], key=lambda k: k[0] == "Swords")
        kind = next((label for cat, _, label in kinds if cat in cats), None)
        groups[(cls, kind or OTHER[cls])][stage_of(f.get("rare"))].append(title)
        if not page.get("sprite") and f"File:{title}.png" not in exported:
            no_sprite.add(title)
        count += 1

    old = open(OUT, encoding="utf-8").read() if os.path.exists(OUT) else ""
    intro = old.split("{{toc limit")[0].rstrip() if "{{toc limit" in old else ""
    lines = [intro, "", "{{toc limit|3}}",
             "{{itemlist/options|width=18em|css=margin: 3px auto;|boxcss=margin: 0.5em auto;|class=terraria}}<!--",
             "-->{{item/options|class=break multi-line}}"]
    for cls, page, kinds in CLASSES:
        labels = [label for _, _, label in kinds] + [OTHER[cls]]
        if not any(groups.get((cls, label)) for label in labels):
            continue
        lines.append(f"== [[{page}]] ==" if page_exists(page) else f"== {page} ==")
        for cat, kind_page, label in kinds + [(None, None, OTHER[cls])]:
            stages = groups.get((cls, label))
            if not stages:
                continue
            if cls != "Classless" or label != OTHER[cls]:
                lines.append(f"=== [[{kind_page}]] ===" if kind_page and page_exists(kind_page) else f"=== {label} ===")
                sentence = first_sentence(kind_page) if kind_page else None
                if sentence:
                    lines.append(sentence)
            for key, heading in STAGES:
                names = sorted(set(stages.get(key, [])), key=sort_key)
                if not names:
                    continue
                lines.append(f"==== {heading} ====")
                lines.append("{{itemlist")
                lines += [f"|{{{{item|{n}|mode=text}}}}" if n in no_sprite else f"|{{{{item|{n}}}}}" for n in names]
                lines.append("}}")
                lines.append("")
    lines += ["== See Also ==", "*[[tgc:Weapons|Weapons]] on the vanilla wiki.", "", "{{Master Template Weapons}}",
              "[[Category:Weapon items|*]]", "[[zh:武器]]", ""]
    open(OUT, "w", encoding="utf-8", newline="\n").write("\n".join(lines))
    print(f"{count} armes -> {OUT}")


if __name__ == "__main__":
    main()
