"""Objets de lore : nom et texte du wiki de chaque objet de lore de Calamity.

Sur le wiki, chaque objet de lore a une page « X (Lore) » qui redirige vers la page de groupe « Lore items » (tableau
nom / texte / source) ; les infobox de boss le citent sous ce titre (« The Desert Scourge (Lore) »). Le nom affiché est
celui du tableau (« The Desert Scourge »). Correspondance avec Calamity :
- par le nom actuel ou celui de 2.0.1.005, au « The » près (Desert Scourge, The Dragonfolly) ;
- par les [LegacyName] de Calamity (tools/calamity_renames.py) quand le lore a été réécrit sous un autre nom :
  LoreArchmage était KnowledgeCryogen (« Cryogen »), LoreRequiem KnowledgeMoonLord, LoreAzafure KnowledgeBrimstoneCrag...
- ligne au nom vandalisé (07/12) : par sa source (« The Destroyer of Ireland », lâché par The Destroyer) ou VANDALIZED ;
Les titres « X (Lore) » absents du tableau (Old Duke) comptent aussi, avec le nom X.

Utilisé par gen_localization.py (nom et texte du wiki), gen_recipes.py (noms des recettes) et gen_baseline.py (objets
de lore inconnus du wiki : masqués en Full Fandom). Usage : python tools/lore_items.py (affiche la correspondance).
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import CALAMITY, OUR_MAIN, ROOT  # noqa: E402

LORE_PAGE = os.path.join(OUR_MAIN, "Lore items.txt")
LORE_HJSON = os.path.join(CALAMITY, "Localization", "en-US", "Mods.CalamityMod.Items.Lore.hjson")

# Lignes du tableau au nom vandalisé sans source à laquelle se raccrocher (décision du 07/12 : l'objet prend le nom du
# tableau)
VANDALIZED = {"The Eater of Ireland": "LoreEaterofWorlds"}
# Lignes dont le texte est une chanson (paroles sous droit d'auteur) : le nom est repris, pas le texte (celui de Calamity
# reste). The Eater of Ireland : chanson irlandaise ; Awakening : poème d'un album de rap, à peine adapté.
TEXT_EXCLUDED = {"The Eater of Ireland", "Awakening"}

ITEM = re.compile(r"\{\{item\|([^|}]+?)(?:\|([^|}]+))?\}?\}")
LINK = re.compile(r"\[\[([^\]|#]+)")


def simple(name):
    return re.sub(r"[^a-z0-9]", "", re.sub(r"^the\s+", "", name.strip().lower()))


def table_rows():
    """[(titre, nom affiché, texte, source)] du tableau de la page « Lore items » (titre « X (Lore) », ou titre de la
    page de l'objet : Awakening)."""
    if not os.path.exists(LORE_PAGE):
        return []
    rows = []
    for row in open(LORE_PAGE, encoding="utf-8").read().split("\n|-"):
        m = ITEM.search(row)
        if not m or not row.lstrip("\n").startswith("|"):
            continue
        title = re.sub(r"\s+", " ", m.group(1)).strip()
        display = re.sub(r"\s+", " ", m.group(2) or title).strip()
        # une cellule peut aussi commencer sur une nouvelle ligne (« \n|texte », « \n|source ») : même séparateur que « || »
        cells = re.sub(r"\n\|(?![-}])", "||", row[m.end():]).split("||")
        text = cells[1] if len(cells) > 1 else ""
        src = LINK.search(cells[2]) if len(cells) > 2 else None
        rows.append((title, display, text, src.group(1).strip() if src else ""))
    return rows


def clean_text(text):
    """Texte du tableau -> texte du jeu : <br/> en retours à la ligne, liens, balises et gras retirés."""
    text = re.sub(r"<br\s*/?>", "\n", text, flags=re.I)
    text = re.sub(r"\[\[(?:[^\]|]*\|)?([^\]]*)\]\]", r"\1", text)
    text = re.sub(r"'{2,}", "", re.sub(r"<[^>]+>", "", text))
    lines = [line.strip() for line in text.split("\n")]
    return "\n".join(line for line in lines if line).strip()


def redirect_titles():
    """Titres « X (Lore) » du wiki (pages, presque toutes des redirections vers « Lore items »)."""
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    return sorted(p["title"] for p in index.values() if p["title"].endswith(" (Lore)"))


def calamity_lore():
    """{classe: nom affiché actuel} des objets de lore de Calamity."""
    text = open(LORE_HJSON, encoding="utf-8-sig").read()
    return dict(re.findall(r"^(Lore\w+): \{\s*\n\s*DisplayName: (.+?)\s*$", text, re.M))


def _by_name():
    """{nom simplifié: classe} : nom actuel, de 2.0.1.005 (renommage git ou [LegacyName]) et de la classe
    (LoreExoMechs : « The Exo Mechs (Lore) »)."""
    from calamity_renames import load as load_renames
    current = calamity_lore()
    known_as = {cls: {name, cls[len("Lore"):]} for cls, name in current.items()}
    for r in load_renames():
        if r["new"] in known_as:
            known_as[r["new"]].add(r["oldName"])
    by_name = {}
    for cls, names in sorted(known_as.items()):
        for n in names:
            by_name.setdefault(simple(n), cls)
    return by_name


def _match():
    """({classe: nom du wiki}, {classe: ligne du tableau}) : le nom du tableau d'abord, puis (lignes vandalisées) la
    source de la ligne ou VANDALIZED, puis les titres « X (Lore) » absents du tableau."""
    by_name = _by_name()
    rows = table_rows()
    result, row_of = {}, {}
    for row in rows:
        cls = by_name.get(simple(row[1]))
        if cls and cls not in result:
            result[cls], row_of[cls] = row[1], row
    used = set(row_of.values())
    for row in rows:
        if row in used:
            continue
        cls = VANDALIZED.get(row[1]) or (by_name.get(simple(row[3])) if row[3] else None)
        if cls and cls not in result:
            result[cls], row_of[cls] = row[1], row
    in_table = {r[0] for r in rows}
    for title in redirect_titles():
        cls = by_name.get(simple(title[:-len(" (Lore)")]))
        if title not in in_table and cls and cls not in result:
            result[cls] = title[:-len(" (Lore)")]
    return result, row_of


def lore_map():
    """{classe de Calamity: nom du wiki} ; les objets de lore absents du résultat sont inconnus du wiki."""
    return _match()[0]


def lore_texts():
    """{classe de Calamity: texte du tableau} (sauf TEXT_EXCLUDED et lignes sans texte)."""
    out = {}
    for cls, (title, display, text, src) in _match()[1].items():
        text = clean_text(text)
        if display not in TEXT_EXCLUDED and text:
            out[cls] = text
    return out


def wiki_lore_names():
    """{titre de la ligne du tableau ou « X (Lore) »: nom de l'objet en jeu} (recettes, butin) : une redirection
    « The Eater of Worlds (Lore) » donne le nom que le tableau a donné à l'objet (The Eater of Ireland)."""
    mapping = lore_map()
    by_name = _by_name()
    names = {row[0]: row[1] for row in table_rows()}
    for title in redirect_titles():
        if title not in names:
            cls = by_name.get(simple(title[:-len(" (Lore)")]))
            names[title] = mapping.get(cls) or title[:-len(" (Lore)")]
    return names


def main():
    current = calamity_lore()
    mapping = lore_map()
    texts = lore_texts()
    for cls in sorted(current):
        wiki = mapping.get(cls)
        mark = "  " if wiki == current[cls] else ("->" if wiki else "xx")
        print(f"{mark} {cls:28} {current[cls]!r:34} {wiki!r}" + ("  [texte du wiki]" if cls in texts else ""))
    unmatched = sorted(t for t, d in wiki_lore_names().items() if d not in mapping.values())
    print(f"\nTextes du wiki : {len(texts)} ; exclus (paroles) : {', '.join(sorted(TEXT_EXCLUDED))}")
    print(f"Pages du wiki sans objet dans Calamity ({len(unmatched)}) : {', '.join(unmatched)}")


if __name__ == "__main__":
    main()
