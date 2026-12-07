"""Données des bandeaux {{Faddon status}} du wiki en ligne (lu par tools/miraheze_export.py).

Les pages portent un bandeau sans paramètre ; Module:Faddon status lit Module:Faddon status/data, écrit ici :
changer un statut, une note de test ou une différence avec le Fandom ne réécrit que ce module.

- partial_pages : classe du mod dont le commentaire « Wiki : Page.txt » porte un TODO dans le même bloc ;
- untested_pages : titre cité dans docs/TESTS.md (qui ne garde que ce qui reste à tester en jeu) ;
- changed_parts : parties d'une page de wiki/ qui diffèrent de la page d'origine du Fandom.
"""
import glob
import os
import re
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
        # titre lisible dans le bandeau : sans balises (<section begin=... />, <big>) ni guillemets, raccourci
        name = re.sub(r"<[^>]*>", "", BOLD.sub("", LINK_TEXT.sub(r"\1", parts[i + 1]))).replace('"', "").strip()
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
    """Titres des pages dont la classe porte un TODO dans le bloc de commentaire de son « Wiki : Page.txt »."""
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
        return len(t) >= 4 and re.search(r"(?<![\w'])" + re.escape(t) + r"(?![\w'])", where)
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
    Common/). Les éléments (appliqués à toutes les armes) ne comptent pas."""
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
    for v in index.values():
        if v.get("kind") != "content":
            continue
        if v.get("status") == "renamed":
            add(v["title"], "name")
        impl = v.get("implemented") or ""
        if v.get("status") in ("official", "renamed", "group") and impl.startswith("Common/") \
                and not impl.startswith(("Common/Elements", "Common/Legacy")):
            add(v["title"], "behaviour")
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
