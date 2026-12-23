"""Données des bandeaux {{Faddon status}} du wiki en ligne (lu par tools/miraheze_export.py).

Les pages portent un bandeau sans paramètre ; Module:Faddon status lit Module:Faddon status/data, écrit ici :
changer un statut, une note de test ou une différence avec le Fandom ne réécrit que ce module.

- partial_pages : classe du mod dont le commentaire « Wiki: Page.txt » porte un TODO dans le même bloc ;
- untested_pages : titre cité dans docs/TESTS.md (qui ne garde que ce qui reste à tester en jeu) ;
- changed_parts : parties d'une page de wiki/ qui diffèrent de la page d'origine du Fandom.
"""
import glob
import json
import os
import re
import sys
from collections import Counter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TESTS = os.path.join(ROOT, "docs", "TESTS.md")
INTERLANGUAGE = re.compile(r"^\[\[(?:zh|es|ru|en|fr|de|pt|pt-br|pl|ja|ko|uk|it|vi|tr):[^\]]*\]\][ \t]*\n?", re.M)
CATEGORY_LINE = re.compile(r"^\[\[Category:[^\]]*\]\]\s*$", re.M | re.I)
HEADING = re.compile(r"^(={2,6})\s*(.+?)\s*\1\s*$", re.M)
BOLD = re.compile(r"'{2,}")
LINK_TEXT = re.compile(r"\[\[(?:[^\]|]*\|)?([^\]]*)\]\]")


def clean_for_diff(text):
    """Texte comparable : fins de ligne, espaces en fin de ligne, lignes vides en trop ; catégories et liens
    interlangues (retouches de rangement) retirés."""
    text = INTERLANGUAGE.sub("", text.replace("\r", "").replace("\ufeff", ""))
    text = CATEGORY_LINE.sub("", text)
    text = "\n".join(line.rstrip() for line in text.split("\n"))
    return re.sub(r"\n{3,}", "\n\n", text).strip()


def template_at(text, start):
    """Modèle complet qui commence à text[start] (« {{ »), accolades équilibrées."""
    depth, i = 0, start
    while i < len(text) - 1:
        if text.startswith("{{", i):
            depth += 1
            i += 2
        elif text.startswith("}}", i):
            depth -= 1
            i += 2
            if depth == 0:
                return text[start:i]
        else:
            i += 1
    return text[start:]


def template_params(tpl):
    """Paramètres d'un modèle, séparés au premier niveau (noms en minuscules, positionnels numérotés)."""
    body, parts, depth, cur, i = tpl[2:-2], [], 0, "", 0
    while i < len(body):
        two = body[i:i + 2]
        if two in ("{{", "[["):
            depth += 1
            cur += two
            i += 2
            continue
        if two in ("}}", "]]"):
            depth -= 1
            cur += two
            i += 2
            continue
        if body[i] == "|" and depth == 0:
            parts.append(cur)
            cur = ""
        else:
            cur += body[i]
        i += 1
    parts.append(cur)
    params = {}
    for n, part in enumerate(parts[1:], 1):
        k, eq, v = part.partition("=")
        # « {{item|X|note=...}} » positionnel : le = est dans un modèle imbriqué, pas un nom de paramètre
        if eq and "{{" not in k and "[[" not in k:
            params[k.strip().lower()] = v.strip()
        else:
            params[str(n)] = part.strip()
    return params


def mode_first(value):
    """Première valeur de « {{mode|a|b}} » (valeur du Full Fandom), sinon None."""
    v = value.strip()
    if not v.lower().startswith("{{mode|") or template_at(v, 0) != v:
        return None
    return template_params(v).get("1")


def split_infobox(lead):
    m = re.search(r"\{\{\s*(?!infobox wrapper)[^{}|]*infobox", lead, re.I)
    if not m:
        return None, lead
    tpl = template_at(lead, m.start())
    return tpl, lead.replace(tpl, "", 1)


def sections(text):
    """[(nom, texte)] : introduction (nom vide) puis chaque section, noms rendus uniques."""
    parts = HEADING.split(text)
    out, seen = [("", parts[0])], Counter()
    for i in range(1, len(parts), 3):
        # titre lisible dans le bandeau : sans balises (<section begin=... />, <big>), modèles ({{fantag|...}}) ni
        # guillemets, raccourci
        name = re.sub(r"\{\{[^{}]*\}\}", "", parts[i + 1]).strip() or parts[i + 1]  # titre fait d'un seul modèle : gardé
        name = re.sub(r"<[^>]*>", "", BOLD.sub("", LINK_TEXT.sub(r"\1", name))).replace('"', "").strip()
        name = re.sub(r"\s{2,}", " ", name)
        name = name if len(name) <= 50 else name[:47].rstrip() + "..."
        seen[name] += 1
        out.append((name if seen[name] == 1 else f"{name} ({seen[name]})", parts[i + 2]))
    return out


def changed_parts(old, new):
    """Parties de la page qui diffèrent du Fandom : « Infobox (damage, sell), Notes, Trivia (removed) » ; None si identique."""
    old, new = clean_for_diff(old), clean_for_diff(new)
    if old == new:
        return None
    sa, sb = sections(old), sections(new)
    a, b = dict(sa), dict(sb)
    out = []
    for n in dict.fromkeys([x for x, _ in sb] + [x for x, _ in sa]):
        if n == "":
            ia, ra = split_infobox(a.get("", ""))
            ib, rb = split_infobox(b.get("", ""))
            if ia != ib:
                pa = template_params(ia) if ia else {}
                pb = template_params(ib) if ib else {}
                keys = [k for k in dict.fromkeys(list(pb) + list(pa)) if pa.get(k) != pb.get(k)]
                # valeur du Fandom gardée en Full Fandom, valeur Calamity++ ajoutée : {{mode|<valeur du Fandom>|...}}
                modes = [k for k in keys if pa.get(k) is not None and mode_first(pb.get(k, "")) == pa[k]]
                values = [k for k in keys if k not in modes]
                # paramètres positionnels (lignes de butin de l'infobox de PNJ) : « drops » plutôt que leur numéro
                values = list(dict.fromkeys("drops" if k.isdigit() else k for k in values))
                modes = list(dict.fromkeys("drops" if k.isdigit() else k for k in modes))
                if values:
                    out.append("Infobox (" + ", ".join(values[:6]) + (", ..." if len(values) > 6 else "") + ")")
                if modes:
                    out.append("Calamity++ values added (" + ", ".join(modes[:6]) + (", ..." if len(modes) > 6 else "") + ")")
                if not keys:
                    out.append("Infobox")
            if ra.strip() != rb.strip():
                out.append("Introduction")
        elif n not in a:
            out.append(f"{n} (new section)")
        elif n not in b:
            out.append(f"{n} (removed)")
        elif a[n].strip() != b[n].strip():
            out.append(n)
    if len(out) > 8:  # page refaite (Weapons...) : un bandeau lisible plutôt que toutes ses sections
        new = sum(1 for x in out if x.endswith("(new section)"))
        if new > len(out) / 2:
            return f"rewritten ({new} new sections" + (f", {len(out) - new} other change{'s' if len(out) - new > 1 else ''})" if len(out) > new else ")")
        return ", ".join(out[:6]) + f", and {len(out) - 6} other parts"
    return ", ".join(out) or "formatting"


def partial_pages(by_file):
    """Titres des pages dont la classe porte un TODO dans le bloc de commentaire de son « Wiki: Page.txt »."""
    out = set()
    paths = glob.glob(os.path.join(ROOT, "Content", "**", "*.cs"), recursive=True) + \
        glob.glob(os.path.join(ROOT, "Common", "**", "*.cs"), recursive=True)
    for path in paths:
        lines = open(path, encoding="utf-8-sig").read().split("\n")
        for i, line in enumerate(lines):
            if ".txt" not in line or "Wiki" not in line or not line.lstrip().startswith("//"):
                continue
            j, k = i, i
            while j > 0 and lines[j - 1].lstrip().startswith("//"):
                j -= 1
            while k + 1 < len(lines) and lines[k + 1].lstrip().startswith("//"):
                k += 1
            if "TODO" not in "\n".join(lines[j:k + 1]):
                continue
            for m in re.finditer(r"Wiki\s*:\s*([^\n]+?\.txt)", line):
                name = m.group(1).strip()
                entry = by_file.get(name) or by_file.get(re.sub(r"['().:/]", "_", name[:-4]) + ".txt")
                out.add(entry["title"] if entry else name[:-4])
    return out


def untested_pages(titles, lot_titles=()):
    """Titres cités dans docs/TESTS.md (mot entier, au moins 4 caractères) ; pour lot_titles (contenu de Calamity changé
    ou remis), seulement dans une ligne de lot (« Lot du... », /wikigive) : un ingrédient cité ne compte pas."""
    if not os.path.exists(TESTS):
        return set()
    text = open(TESTS, encoding="utf-8").read()
    lots = "\n".join(line for line in text.splitlines() if "Lot du" in line or "/wikigive" in line)

    def cited(t, where):
        return len(t) >= 4 and t in where and re.search(r"(?<![\w'])" + re.escape(t) + r"(?![\w'])", where)
    return {t for t in titles if cited(t, text)} | {t for t in lot_titles if cited(t, lots)}


def lua_string(s):
    return '"' + str(s).replace("\\", "\\\\").replace('"', '\\"').replace("\n", " ") + '"'


def status_module(data):
    """Texte de Module:Faddon status/data : titre -> champs du bandeau (statut en premier, positionnel)."""
    lines = ["-- Generated by tools/miraheze_export.py (mod repository): status banner of every page. Do not edit by hand.",
             "return {"]
    for t in sorted(data):
        d = data[t]
        fields = [lua_string(d["status"])] if d.get("status") else []
        fields += [f"{k} = {lua_string(v)}" for k, v in d.items() if k != "status"]
        lines.append(f"[{lua_string(t)}] = {{ {', '.join(fields)} }},")
    lines.append("}")
    return "\n".join(lines) + "\n"


def calamity_changes(index):
    """Titre -> ce que le mod change à un contenu de Calamity : stats (WikiData/stats.json), recette (reports/recipes.md,
    « Recettes changées »), butin (reports/loot_applied.md, « Ajouts »), nom (page renommée), comportement (code dans
    Common/), éléments et résistances, sprite, Taming, textes réécrits (glossary.json), objets ajoutés au groupe."""
    import json
    by_file = {v["file"]: v["title"] for v in index.values() if v.get("file")}
    out = {}

    def add(title, what):
        if title:
            out.setdefault(title, [])
            if what not in out[title]:
                out[title].append(what)

    stats = json.load(open(os.path.join(ROOT, "WikiData", "stats.json"), encoding="utf-8"))
    for key in ("items", "npcs", "fullItems", "fullNpcs"):
        for entry in stats.get(key, {}).values():
            add(by_file.get(entry.get("page")), "stats")
    path = os.path.join(ROOT, "reports", "recipes.md")
    if os.path.exists(path):
        text = open(path, encoding="utf-8").read()
        part = text.split("## Recettes changées", 1)[-1].split("\n## ", 1)[0]
        for m in re.finditer(r"^\| ([^|]+?) \|", part, re.M):
            add(m.group(1).strip(), "recipe")
    path = os.path.join(ROOT, "reports", "loot_applied.md")
    if os.path.exists(path):
        text = open(path, encoding="utf-8").read()
        part = text.split("## Ajouts", 1)[-1].split("\n## ", 1)[0]
        for m in re.finditer(r"^- \*\*(.+?)\*\* :", part, re.M):
            add(m.group(1).strip(), "drops")
    titles = {v["title"] for v in index.values() if v.get("kind") == "content"}
    by_class = {}
    for v in index.values():
        if v.get("kind") != "content":
            continue
        for c in v.get("calamity") or []:
            by_class.setdefault(c.get("class"), v["title"])
        if v.get("status") == "renamed":
            add(v["title"], "name")
        impl = v.get("implemented") or ""
        if v.get("status") in ("official", "renamed", "group") and impl.startswith("Common/") \
                and not impl.startswith(("Common/Elements", "Common/Legacy")):
            add(v["title"], "behaviour")
        # page officielle complétée par du contenu à nous (trophées et masques des boss du mod...)
        if v.get("status") in ("official", "renamed", "group") and impl.startswith("Content/"):
            add(v["title"], "new items")
    # Éléments (07/12, l'utilisateur : « il y a maintenant le système de résistances ») : élément d'arme, affinités de
    # PNJ, résistances d'armure (WikiData/elements.json, par nom ; les alias renvoient au titre de la page)
    elements = json.load(open(os.path.join(ROOT, "WikiData", "elements.json"), encoding="utf-8"))
    alias_page = {n: page for page, names in elements.get("aliases", {}).items() for n in names}
    # nom d'un membre de la page (XF-09 Ares, XM-05 Thanatos Head, Titan Heart Mask) : redirection du wiki vers elle
    redirect = {v["title"]: v["target"].split("#")[0] for v in index.values() if v.get("kind") == "redirect"}

    def page_of(name):
        base = re.sub(r"\s+(Head|Body|Tail|Body\d*)$", "", name or "")
        return next((x for x in (name if name in titles else None, alias_page.get(name), redirect.get(name),
                                 redirect.get(base)) if x in titles), None)
    sys.path.insert(0, os.path.join(ROOT, "tools"))
    from gen_localization import load_calamity_strings
    cal_name = {k.split(".")[-2]: v for k, v in load_calamity_strings().items() if k.endswith(".DisplayName")}

    def page_of_class(cls):
        return by_class.get(cls) or page_of(cal_name.get(cls))
    for key, what in (("items", "element"), ("npcs", "resistances"), ("armors", "resistances")):
        for name in elements.get(key, {}):
            add(page_of(name), what)
    # Textes de Calamity réécrits en jeu (tools/glossary.json : Spy, coverings...) : clé Items.X.Classe.Tooltip,
    # Buffs.Classe.Description...
    path = os.path.join(ROOT, "Localization", "en-US", "Mods.CalamityMod.hjson")
    if os.path.exists(path):
        import hjson

        def walk(d, prefix=()):
            for k, x in d.items():
                if isinstance(x, dict):
                    yield from walk(x, prefix + (k,))
                else:
                    yield prefix + (k,)
        ours = hjson.load(open(path, encoding="utf-8-sig"))
        for key in walk(ours):
            if len(key) < 3 or key[0] not in ("Items", "NPCs", "Buffs", "Projectiles", "Tiles"):
                continue
            if key[-1] != "DisplayName":
                add(page_of_class(key[-2]), "text")
                continue
            # objet renommé dont le nom du wiki mène à une page de groupe (Phantoplasm Dye -> Dyes)
            node = ours
            for k in key:
                node = node[k]
            add(page_of_class(key[-2]) or page_of(node), "name")
    # Sprite du wiki à la place de celui de Calamity (tools/gen_sprites.py : tous les modes ou Full Fandom seulement)
    for sub in ("Items", os.path.join("Full", "Items")):
        folder = os.path.join(ROOT, "Assets", "Overrides", "Generated", sub)
        for name in os.listdir(folder) if os.path.isdir(folder) else []:
            add(page_of_class(name[:-4]), "sprite")
    # Taming (Common/Taming : méthode propre à un boss, citée par le titre de sa page)
    for path in glob.glob(os.path.join(ROOT, "Common", "Taming", "**", "*.cs"), recursive=True):
        for name in re.findall(r'(?:case\s+|^\s*)"([^"\n]+)"\s*(?::|=>)', open(path, encoding="utf-8-sig").read(), re.M):
            if name in titles:
                add(name, "taming")
    return out


# Verdicts de tools/compare_wikigg.py (data/wikigg_diff.json) : l'infobulle du Fandom décrit un autre fonctionnement que
# Calamity 2.2.2 (les autres verdicts ne sont que de la formulation)
DIFFERENT_VERDICTS = {"inventée", "mélange", "ancienne version", "refonte", "modifiée", "valeurs", "mélange de versions",
                      "homonyme", "addon"}
DRIFT_STATS = {"damage": ("damage", "damageRatio"), "use": ("useAnimation",), "velocity": ("shootSpeed",),
               "knockback": ("knockBack",), "mana": ("mana",), "life": ("lifeRatio",), "defense": ("defense",),
               "critical": ("crit",)}


def known_gaps(index, changes):
    """Titre -> ce que la page décrit et que le jeu ne fait pas (07/12) : stats de l'infobox qui diffèrent du code et que
    WikiData/stats.json n'applique pas ; fonctionnement différent d'après la comparaison avec le wiki officiel
    (data/wikigg_diff.json), sauf si le mod a codé le comportement de la page."""
    stats = json.load(open(os.path.join(ROOT, "WikiData", "stats.json"), encoding="utf-8"))
    applied = {}
    for key in ("items", "npcs", "fullItems", "fullNpcs"):
        for entry in stats.get(key, {}).values():
            applied.setdefault(entry.get("page"), set()).update(entry)
    out = {}
    # Infobulle de la page reprise telle quelle : l'objet fait déjà ce qu'elle décrit (tools/gen_tooltips.py)
    same = set(json.load(open(os.path.join(ROOT, "WikiData", "tooltips.json"), encoding="utf-8"))["full"])
    same = {v["title"] for v in index.values() if any(c.get("class") in same for c in v.get("calamity") or [])}
    for v in index.values():
        # page de groupe (ensemble d'armure, boss à plusieurs parties) : l'infobox donne le total, le code une pièce
        if v.get("kind") != "content" or not v.get("drift") or v.get("status") == "group":
            continue
        done = applied.get(v.get("file"), set())
        missing = [f for f in v["drift"] if not done & set(DRIFT_STATS.get(f, (f,)))]
        if missing:
            out.setdefault(v["title"], []).append("stats (" + ", ".join(missing) + ")")
    path = os.path.join(ROOT, "data", "wikigg_diff.json")
    if os.path.exists(path):
        for d in json.load(open(path, encoding="utf-8")):
            if d.get("verdict") in DIFFERENT_VERDICTS and d["title"] not in same and "behaviour" not in changes.get(d["title"], []):
                out.setdefault(d["title"], []).append("effects (the Calamity Mod works differently now)")
    return out


def origin_of(entry, status, changes):
    """Origine du contenu d'une page : legacy (ancien contenu de Calamity remis : Content/Legacy, Common/Legacy),
    created (ajouté par le mod), modified (contenu de Calamity changé), calamity (inchangé), terraria ; None sinon."""
    impl = (entry or {}).get("implemented") or ""
    if impl.startswith(("Content/Legacy", "Common/Legacy")):
        return "legacy"
    if status in ("done", "generic"):
        return "created"
    if status == "game":
        return "modified" if changes else "calamity"
    if status == "terraria":
        return "terraria"
    return None


# Champs d'infobox comparés au wiki officiel (07/12) : nom affiché dans le bandeau ; playereffects (wiki officiel) =
# effects (Fandom)
VALUE_FIELDS = {"defense": "defense", "damage": "damage", "use": "use time", "duration": "duration",
                "effects": "effects", "setbonus": "set bonus", "life": "life", "knockback": "knockback",
                "velocity": "velocity", "mana": "mana", "critical": "critical chance", "buffduration": "buff duration",
                "debuffduration": "debuff duration", "dr": "damage reduction", "rare": "rarity", "buy": "buy price",
                "sell": "sell value"}
COIN = {"cc": 1, "sc": 100, "gc": 10000, "pc": 1000000}


def _infobox_values(text):
    m = re.search(r"\{\{\s*[^{}|]*infobox", text or "", re.I)
    if not m:
        return {}
    out = {}
    for k, v in template_params(template_at(text, m.start())).items():
        k = "effects" if k == "playereffects" else k
        if k in VALUE_FIELDS:
            out[k] = out.get(k, "") + " " + v
    return out


def _numbers(v):
    """Nombres d'un champ (prix ramenés en pièces de cuivre, {{dv}} réduit au mode normal, liens et images ignorés)."""
    v = re.sub(r"(?<=\d),(?=\d{3})", "", v)
    v = re.sub(r"\{\{dv\|([^|}]*)[^}]*\}\}", lambda m: m.group(1), v)
    v = re.sub(r"\{\{value\|([^}]*)\}\}", lambda m: str(sum(int(x or 0) * 100 ** (3 - i) for i, x in enumerate(
        (m.group(1).split("|") + ["0"] * 4)[:4]) if x.strip().isdigit())), v)
    v = re.sub(r"\{\{(cc|sc|gc|pc)\|(\d+)\}\}", lambda m: str(int(m.group(2)) * COIN[m.group(1)]), v)
    v = re.sub(r"\[\[File:[^\]]*\]\]|\{\{(?:item|cbuff|buff|key|sound)\|[^}]*\}\}|<[^>]+>", " ", v)
    return sorted(re.findall(r"\d+(?:\.\d+)?", v))


def value_gaps(ours, official, skip=()):
    """Champs de l'infobox dont les nombres diffèrent entre notre page et celle du wiki officiel (qui décrit Calamity
    2.2.2) : la page donne des valeurs que le jeu n'a pas. « Varies » et champs absents d'un côté : pas comparés ;
    `skip` : champs déjà comparés au code (stats d'un objet ou d'un PNJ, known_gaps)."""
    a, b = _infobox_values(ours), _infobox_values(official)
    return [VALUE_FIELDS[k] for k in VALUE_FIELDS
            if k in a and k in b and k not in skip and _numbers(a[k]) and _numbers(a[k]) != _numbers(b[k])]
