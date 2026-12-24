"""Prépare le wiki en ligne du mod (Miraheze, calamityfaddon.miraheze.org) à partir de notre wiki (`wiki/`).

Usage :
  python tools/miraheze_export.py            # -> miraheze/ (ignoré par git)

Sorties :
  miraheze/pages.json   titre -> texte de chaque page à publier (lu par tools/miraheze_sync.py)
  miraheze/files.json   titre de fichier (File:...) -> chemin du sprite source dans fandom_sprites/ (ou wiki_sprites_custom/)
  miraheze/import/*.xml les mêmes pages au format d'export MediaWiki (Special:Import), par paquets
  miraheze/report.md    chiffres, extensions et préfixes interwiki à activer, pages sans attribution...

Transformations (voir docs/WIKI.md, « Wiki en ligne ») :
  - bandeau {{Faddon status}} en tête des pages de contenu : fait (contenu du mod), présent dans Calamity (ajusté
    à la page), ennemi générique (stats, butin et apparition de la page, comportement approché), à faire ;
    les pages faites qui pointent vers du contenu à faire le disent (liens en gris-bleu pointillé) ;
  - attribution Fandom (CC BY-SA) sur toutes les pages reprises du Fandom ;
  - espace « Calamity Mod Wiki: » -> « Calamity Faddon Wiki: » ; page d'accueil, avis « non officiel », CSS et JS
    du site depuis tools/miraheze/ ; liens vers les pages à faire colorés par MediaWiki:Common.css (généré).
"""
import datetime
import glob
import hashlib
import html
import json
import io
import os
import re
import sys
from collections import Counter, defaultdict

from textcache import read

import miraheze_compat
from miraheze_banner import (calamity_changes, changed_parts, known_gaps, origin_of, partial_pages, status_module,
                              untested_pages, value_gaps, DRIFT_STATS)

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WIKI = os.path.join(ROOT, "wiki")
OVERLAY = os.path.join(ROOT, "tools", "miraheze")
OUT = os.path.join(ROOT, "miraheze")
SPRITES = os.path.join(ROOT, "fandom_sprites")
CUSTOM_SPRITES = os.path.join(ROOT, "wiki_sprites_custom")
GAME_ICONS = os.path.join(OUT, "game_icons")  # tools/showcase/icons.py
TERRARIA_SPRITES = os.path.join(ROOT, "terraria_sprites")  # tools/fetch_shared_files.py
CASE_SPRITES = os.path.join(ROOT, "fandom_sprites_case")  # idem : homonymes à la casse près, écrasés par Windows
COMMONS_SPRITES = os.path.join(ROOT, "fandom_commons_sprites")  # idem : dépôt commun de Fandom (Icon-stub.png...)
FILE_REDIRECTS = os.path.join(ROOT, "fandom_dump_extra", "file_redirects.json")
LOST_PAGES = os.path.join(ROOT, "fandom_dump_extra", "lost_pages.json")

FANDOM = "https://calamitymod.fandom.com/wiki/"
OLD_PROJECT = "Calamity Mod Wiki"
NEW_PROJECT = "Calamity Faddon Wiki"
NAMESPACES = ["Main", "Category", "Template", "Module", "Guide", "Project", "Help", "MediaWiki"]
# Pages MediaWiki: du Fandom reprises (les autres sont propres à Fandom/Gamepedia : habillage, pubs, gadgets)
MEDIAWIKI_KEPT = {"MediaWiki:Common.css", "MediaWiki:Common.js"}
IMAGE_EXT = {".png", ".gif", ".jpg", ".jpeg", ".webp", ".svg"}
MEDIA_EXT = {".ogg", ".mp3", ".wav"}
CHUNK_BYTES = 1_500_000  # taille d'un paquet XML pour Special:Import

TODO_MARK = ("/* === Pages à faire (généré par tools/miraheze_export.py) === */", "/* === fin des pages à faire === */")


def norm(title):
    t = title.replace("_", " ").strip()
    t = re.sub(r"\s+", " ", t)
    return t[:1].upper() + t[1:] if t else t


def project_rename(text):
    # forme à soulignés aussi : wgPageName du Recipe Finder dans MediaWiki:Common.js (« Calamity_Mod_Wiki:Recipe_Finder »)
    text = text.replace(OLD_PROJECT + ":", NEW_PROJECT + ":").replace(OLD_PROJECT + " talk:", NEW_PROJECT + " talk:")
    return text.replace(OLD_PROJECT.replace(" ", "_") + ":", NEW_PROJECT.replace(" ", "_") + ":")


def fandom_original(rel):
    """Chemin de la page d'origine du Fandom (None si la page est à nous)."""
    ns, name = rel.split("/", 1)
    # fandom_dump_extra/Main d'abord : les pages que Windows avait écrasées dans fandom_dump_txt (Death Mode, dont le
    # fichier y contient la redirection « Death mode »)
    candidates = [os.path.join(ROOT, "fandom_dump_extra", ns, name)]
    if ns == "Main":
        candidates.append(os.path.join(ROOT, "fandom_dump_txt", name))
    return next((c for c in candidates if os.path.isfile(c)), None)


def near_redirects(out):
    """Lien vers un titre qui n'existe qu'avec d'autres majuscules ou au pluriel : une redirection dans l'export seulement
    (dans wiki/, ces titres se confondraient avec la vraie page : Windows et les outils ignorent la casse)."""
    lower = {}
    for t in out:
        lower.setdefault(t.lower(), t)
    wanted = set()
    for t, text in out.items():
        if ":" in t and not t.startswith(("Guide:", "Template:")):
            continue
        for m in re.findall(r"\[\[([^\]|#{}<>\n]+)", text):
            wanted.add(norm(m))
    added = {}
    for t in wanted:
        if t in out or ":" in t:
            continue
        low = t.lower()
        target = next((lower[c] for c in (low, low + "s", low[:-1] if low.endswith("s") else low) if c in lower), None)
        if target:
            m = REDIRECT.match(out[target])
            target = norm(m.group(1)) if m else target
            if target != t and target in out:
                added[t] = f"#REDIRECT [[{target}]]"
    out.update(added)
    return len(added)


def official_names(out):
    """Nom de Calamity d'un objet ou d'un PNJ que le Fandom a renommé (Radiance = Astral Arcanum) : redirection vers sa page, sans quoi un
    joueur qui le cherche ne trouve rien. Un titre qui existe déjà, à la casse près, n'est jamais remplacé."""
    taken = {t.lower() for t in out}
    n = 0
    for p in json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8")).values():
        for name in p.get("renamed_from") or []:
            if "{" in name or name.lower() in taken or p["title"] not in out:
                continue
            m = REDIRECT.match(out[p["title"]])
            out[name] = f"#REDIRECT [[{norm(m.group(1)) if m else p['title']}]]"
            taken.add(name.lower())
            n += 1
    return n


def load_pages():
    index = json.load(open(os.path.join(WIKI, "index.json"), encoding="utf-8"))
    data = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    by_file = {v["file"]: v for v in data.values()}
    pages = {}
    for ns in NAMESPACES:
        folder = os.path.join(WIKI, ns)
        for name in sorted(os.listdir(folder) if os.path.isdir(folder) else []):
            if not name.endswith(".txt"):
                continue
            rel = f"{ns}/{name}"
            entry = by_file.get(name) if ns == "Main" else None
            title = index.get(rel) or (entry or {}).get("title")
            if not title and ns != "Main" and name.startswith(ns + "_"):
                title = ("Calamity Mod Wiki" if ns == "Project" else ns) + ":" + name[len(ns) + 1:-4]
            if not title:
                print("Sans titre :", rel)
                continue
            pages[title] = {"rel": rel, "ns": ns, "text": read(os.path.join(folder, name)), "entry": entry,
                            "fandom": fandom_original(rel)}
    return pages


# Liens interlangues du Fandom (wikis Calamity traduits) : pas d'équivalent ici
INTERLANGUAGE = re.compile(r"^\[\[(?:zh|es|ru|en|fr|de|pt|pt-br|pl|ja|ko|uk|it|vi|tr):[^\]]*\]\][ \t]*\n?", re.M)
REDIRECT = re.compile(r"^\s*#REDIRECT\s*\[\[([^\]|#]+)", re.I)
LINK = re.compile(r"\[\[\s*([^\]|#{}<>\[]+)")
TPL_LINK = re.compile(r"\{\{\s*(?:item|npc|buff|enemy)\s*\|\s*([^|}\n]+)", re.I)


VANILLA = set()
OVERRIDES = {}
PAGE_NOTES = {}  # tools/miraheze/page_notes.json : titre -> {changes, partial} notés à la main
WIKIGG_FILES = {}  # titre du wiki officiel -> fichier dans wikigg_dump/
WIKIGG = {}  # titre du wiki officiel (calamitymod.wiki.gg) -> titre de sa page, redirections suivies


def in_game_names():
    """Noms affichés en jeu (en minuscules) : Calamity (localisation), nos réécritures (Mods.CalamityMod.hjson), Terraria."""
    sys.path.insert(0, os.path.join(ROOT, "tools"))
    import hjson
    from gen_localization import load_calamity_strings
    names = {v.lower() for k, v in load_calamity_strings().items() if k.endswith(".DisplayName")}

    def walk(obj, key=""):
        if isinstance(obj, dict):
            for k, v in obj.items():
                walk(v, k)
        elif isinstance(obj, str) and key.endswith("DisplayName"):
            names.add(obj.lower())
    path = os.path.join(ROOT, "Localization", "en-US", "Mods.CalamityMod.hjson")
    if os.path.exists(path):
        walk(hjson.load(open(path, encoding="utf-8-sig")))
    return names | {n.lower() for n in VANILLA}


def mainpage_fixes(portal):
    """Accueil du Fandom (07/12, l'utilisateur : « tous les textes qui décrivent Calamity ») : liens de la communauté du
    Fandom (forum, YouTube, Discord, panneaux d'administration, classement) retirés, présentation du mod et versions à
    jour, description de la page pour les moteurs de recherche."""
    fixes = [
        (r'<span class="plainlinks">\[https://forums\.terraria\.org.*?\[\[Special:WikiPoints\|Leaderboard\]\]',
         '<span class="plainlinks">[https://calamitymod.wiki.gg \'\'\'Official Calamity Mod wiki\'\'\'] • '
         '[https://calamitymod.fandom.com \'\'\'Old Fandom wiki\'\'\']</span><hr>'
         '[[Special:RecentChanges|Recent Changes]] • [[Calamity Faddon Wiki:Recipe Finder|Recipe Finder]] • '
         '[[Calamity Faddon Wiki:Sandbox|Sandbox]] • [[Special:Random|Random page]]'),
        (r"<p>Note: '''Much of the communication regarding the Calamity Mod Wiki.*?</p>", ""),
        (r"<p>The Calamity Mod is a large content mod for .*?</p>",
         "<p>The Calamity Mod is a large content mod for [[tgc:Terraria|Terraria]] which adds many hours of endgame "
         "content and dozens of [[enemies]] and [[challenges]] dispersed throughout the vanilla game's progression. As "
         "this wiki describes it, it also features several harder difficulty modes, new [[biomes]] and structures, a new "
         "[[Spy|class]], a [[Proficiency|leveling mechanic]], more than forty new [[Music|songs]], and other assorted "
         "changes to vanilla gameplay.</p><p>'''Calamity Faddon''' adds to the Calamity Mod what this wiki describes and "
         "the game lacks: every page says, in its banner, what comes from the Calamity Mod and what the addon adds or "
         "changes.</p>"),
        (r"\[https://github\.com/MountainDrew8/CalamityMod/releases/latest (<section begin=\"number\" />.*?"
         r"<section end=\"number\" />)\] [•—] \[\[\{\{#dplvar:_version:mainmod\}\}\|Changelog\]\]",
         r"[https://calamitymod.wiki.gg/wiki/Version_history \1]"),
        (r"\[https://github\.com/CalamityTeam/CalamityModMusicPublic/releases/latest (\{\{#dplvar:_version:musicmod\}\})\]"
         r" [•—] \[\[\{\{#dplvar:_version:musicmod\}\} \(music\)\|Changelog\]\]", r"\1"),
        (r"\[https://discord\.gg/RMZCqq6 tModLoader\]", "tModLoader"),
        (r"<metadesc>.*?</metadesc>",
         "<metadesc>The Calamity Faddon Wiki documents Calamity Faddon, an addon that makes the Calamity Mod for "
         "Terraria match its old Fandom wiki: items, enemies, bosses, crafting and mechanics.</metadesc>"),
    ]
    for pattern, repl in fixes:
        portal, n = re.subn(pattern, repl, portal, flags=re.S)
        if not n:
            print("  accueil : motif introuvable :", pattern[:60])
    return portal


def wikigg_title(title):
    """Titre de la page du wiki officiel pour ce titre (même titre ou redirection), sinon None. Vide si wikigg_dump/
    (local, tools/fetch_wikigg.py) n'a pas été téléchargé."""
    if not WIKIGG:
        folder = os.path.join(ROOT, "wikigg_dump")
        if not os.path.exists(os.path.join(folder, "index.json")):
            WIKIGG[None] = None
            return None
        for t, f in json.load(open(os.path.join(folder, "index.json"), encoding="utf-8")).items():
            WIKIGG[t] = t
            WIKIGG_FILES[t] = f
        redirects = json.load(open(os.path.join(folder, "redirects.json"), encoding="utf-8"))
        for src, dst in redirects.items():
            dst = dst.split("#")[0]
            if dst in WIKIGG and src not in WIKIGG:
                WIKIGG[src] = dst
    return WIKIGG.get(title)
STRUCTURAL_CATEGORIES = {"Recipes", "Crafting trees", "DPL", "Formatting templates", "Calamity Mod Wiki"}


def status_of(entry):
    """Statut d'une page de contenu : done (ajouté par le mod), generic (ennemi générique), game (dans Calamity,
    ajusté), terraria (dans Terraria), todo (à faire) ; None : pas de bandeau (redirection, changelog, page sans
    infobox ni classe : liste, mécanique, classe d'armes...)."""
    if not entry or entry.get("kind") != "content":
        return None
    if entry.get("title") in OVERRIDES:
        return OVERRIDES[entry["title"]] or None
    st = entry.get("status")
    impl = entry.get("implemented")
    if st == "new":
        if impl:
            return "generic" if impl == "WikiData/enemies.json" else "done"
        if entry.get("title") in VANILLA:
            return "terraria"
        if entry.get("type") or entry.get("infobox"):
            return "todo"
        # Sans infobox : liste, mécanique, biome... ou objet décrit sans infobox ; à faire sauf exception (overrides)
        title = entry.get("title", "")
        if "/" in title or "(disambiguation)" in title or title.startswith("List of")                 or STRUCTURAL_CATEGORIES & set(entry.get("categories", [])):
            return None
        return "todo"  # sans infobox : à faire par défaut, exceptions relevées à la main dans status_overrides.json
    if st in ("official", "renamed", "group"):
        return "game"
    return None


def build():
    vanilla = json.load(open(os.path.join(ROOT, "data", "vanilla_names.json"), encoding="utf-8"))
    VANILLA.update(n for names in vanilla.values() for n in names)
    OVERRIDES.update({k: v for k, v in json.load(open(os.path.join(OVERLAY, "status_overrides.json"), encoding="utf-8")).items()
                      if not k.startswith("_")})
    PAGE_NOTES.update({k: v for k, v in json.load(open(os.path.join(OVERLAY, "page_notes.json"), encoding="utf-8")).items()
                       if not k.startswith("_")})
    pages = load_pages()
    titles = {norm(t): t for t in pages}
    redirects = {}
    aliases_of = {}  # cible -> titres qui redirigent vers elle (lien vers le wiki officiel)
    for t, p in pages.items():
        m = REDIRECT.match(p["text"])
        if m:
            redirects[norm(t)] = norm(m.group(1))
            aliases_of.setdefault(norm(m.group(1)), set()).add(t)

    def resolve(target):
        t = norm(target)
        for _ in range(3):
            if t in redirects:
                t = redirects[t]
        return titles.get(t)

    status = {t: status_of(p["entry"]) for t, p in pages.items() if p["ns"] == "Main"}
    todo = {t for t, s in status.items() if s == "todo"}

    # Liens des pages faites vers des pages à faire
    todo_links = {}
    for t, p in pages.items():
        if status.get(t) in ("done", "game", "generic", "terraria"):
            targets = {resolve(x) for x in LINK.findall(p["text"]) + TPL_LINK.findall(p["text"])}
            n = len({x for x in targets if x in todo and x != t})
            if n:
                todo_links[t] = n

    # Bandeaux : statut, partiel, pas encore testé, différences avec le Fandom (Module:Faddon status/data)
    wiki_index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    by_file = {v["file"]: v for v in wiki_index.values()}
    changes = calamity_changes(wiki_index)
    gaps = known_gaps(wiki_index, changes)
    game_names = in_game_names()
    legacy_titles = {v["title"] for v in wiki_index.values()
                     if (v.get("implemented") or "").startswith(("Content/Legacy", "Common/Legacy"))}
    partial = partial_pages(by_file)
    untested = untested_pages([t for t, s in status.items() if s in ("done", "generic")],  # contenu ajouté par le mod
                              [t for t, s in status.items() if s == "game" and (t in changes or t in legacy_titles)])
    # Contenu ajouté par le mod (07/12) : une page de Calamity qui le cite hors Trivia / See also / Gallery (ennemis
    # d'un événement, source d'un debuff, objet d'un sac) décrit le jeu tel que le mod le modifie
    added = {t for t, s in status.items() if s in ("done", "generic")}
    redirect_to = {t: m.group(1).strip() for t, p in pages.items() if p["ns"] == "Main"
                   for m in [REDIRECT.match(p["text"])] if m}

    def cited_added(text):
        text = re.split(r"^==+\s*(?:Trivia|See [Aa]lso|Gallery|History|References)\s*==+\s*$", text, flags=re.M)[0]
        refs = re.findall(r"\[\[([^\]|#]+)", text)
        # {{item|mode=table|Rainbow Rod}} : premier paramètre sans « = »
        for args in re.findall(r"\{\{(?:item|i|npc|cbuff|buff)\|([^{}]+)\}\}", text):
            refs += [a for a in args.split("|") if "=" not in a][:1]
        found = []
        for r in refs:
            r = r.strip()
            r = redirect_to.get(r, r)
            if r in added and r not in found:
                found.append(r)
        return found
    banner = {}
    for t, p in pages.items():
        if p["ns"] != "Main" or REDIRECT.match(p["text"]):
            continue
        d = {}
        st = status.get(t)
        if not st and p["entry"] and p["entry"].get("kind") == "changelog":
            st = "history"
        origin = origin_of(p["entry"], st, changes.get(t))
        if origin:
            d["origin"] = origin
            if origin == "modified":
                d["changes"] = ", ".join(changes[t])
            # reworks of Common/Legacy: the old version in Full Fandom only, Calamity++ keeps the current one (21/12)
            if origin == "legacy" and ((p["entry"] or {}).get("implemented") or "").startswith("Common/Legacy"):
                d["fullonly"] = 1
        if st in ("done", "game", "generic", "terraria") and t in partial:
            d["partial"] = 1
        # Contenu de Calamity : ce que la page décrit et que le jeu ne fait pas (stats non appliquées, fonctionnement
        # différent d'après le wiki officiel), 07/12
        if st == "game" and origin in ("calamity", "modified") and gaps.get(t):
            d["partial"] = "; ".join(gaps[t])
        # Listes et mécaniques classées « dans le jeu » à la main (status_overrides.json) : rien ne relie leur contenu
        # au code, le bandeau ne dit pas « comme la page le décrit » (overview) ; écarts connus et changements du mod
        # notés à la main (page_notes.json, 07/12 : Lore, Mod Calls)
        if st == "game" and t in OVERRIDES and origin == "calamity":
            d["overview"] = 1
        if st == "game" and d.get("origin") == "calamity":
            found = cited_added(p["text"])
            if found:
                d.pop("overview", None)
                d["origin"] = "modified"
                d["changes"] = "new content: " + ", ".join(found[:3]) \
                    + (f" and {len(found) - 3} more" if len(found) > 3 else "")
        note = PAGE_NOTES.get(t, {})
        if note.get("changes"):
            d.pop("overview", None)
            d["origin"], d["changes"] = "modified", note["changes"]
        if note.get("partial"):
            d["partial"] = note["partial"]
        # Lien vers le wiki officiel (07/12) : pages gardées pour l'histoire et contenu de Calamity que le mod ne change
        # pas (même titre, ou redirection, sur calamitymod.wiki.gg ; wikigg_dump/ de tools/fetch_wikigg.py)
        # titre de la page, sinon une redirection vers elle (The Fabricational Quartet <- Exo Mechs)
        gg = None
        if st in ("history", "game"):
            gg = next((wikigg_title(x) for x in [t] + sorted(aliases_of.get(norm(t), [])) if wikigg_title(x)), None)
        if gg and (st == "history" or d.get("origin") == "calamity"):
            d["wikigg"] = gg
        entry = p["entry"] or {}
        # nom : le wiki officiel ne connaît la page que sous un autre nom, et le mod ne renomme rien (07/12)
        # (sauf titre qui est un nom du jeu : Signus, Envoy of the Devourer ; ensembles d'armure, que le wiki officiel
        # appelle « set »)
        if gg and st == "game" and gg.lower() != t.lower() and "name" not in changes.get(t, []) \
                and d.get("origin") in ("calamity", "modified") and t not in OVERRIDES \
                and t.lower() not in game_names and not t.endswith(" armor") and entry.get("infobox") \
                and (entry.get("status") != "group" or "boss" in str(entry.get("type", "")).lower()):
            gap = f"name ({gg} in the Calamity Mod)"
            d["partial"] = gap if d.get("partial") in (None, 1) else f"{d['partial']}; {gap}"
        # valeurs de l'infobox qui diffèrent du wiki officiel (07/12, l'utilisateur : « refaire une vérification pour
        # toutes ») : seulement si le mod n'applique pas les stats de la page
        if gg and st == "game" and d.get("origin") in ("calamity", "modified") and "stats" not in changes.get(t, [])                 and t not in OVERRIDES:
            path = os.path.join(ROOT, "wikigg_dump", WIKIGG_FILES.get(gg, ""))
            # objet ou PNJ seul : ses stats sont déjà comparées au code (known_gaps), plus fiable
            skip = () if entry.get("status") == "group" else DRIFT_STATS
            fields = value_gaps(p["text"], read(path), skip) if WIKIGG_FILES.get(gg) and os.path.isfile(path) else []
            if fields:
                gap = f"values ({', '.join(fields)} are different in the Calamity Mod)"
                d["partial"] = gap if d.get("partial") in (None, 1) else f"{d['partial']}; {gap}"
        if st in ("done", "game", "generic") and t in untested:
            d["untested"] = 1
        if t in todo_links:
            d["links"] = todo_links[t]
        if p["fandom"]:
            diff = changed_parts(read(p["fandom"]), p["text"])
            if diff:
                d["modified"] = diff
        else:
            d["new"] = 1
        if not st and ("modified" in d or "new" in d):
            st = "edited"
        if st:
            banner[t] = {"status": st, **d}

    out = {}
    no_attrib = []
    for t, p in pages.items():
        title = project_rename(t)
        text = INTERLANGUAGE.sub("", project_rename(p["text"]))
        ns = p["ns"]
        if ns == "MediaWiki" and t not in MEDIAWIKI_KEPT:
            continue
        if REDIRECT.match(text):
            out[title] = text
            continue
        if ns == "Main":
            # Bandeau sans paramètre : il lit Module:Faddon status/data (changer un statut ne réécrit que ce module).
            # <noinclude> : une page incluse dans une autre ({{:Shortswords/dpl}}...) ne répète pas ses bandeaux
            text = "<noinclude>{{Faddon status}}\n</noinclude>" + text
        if p["fandom"]:
            src = FANDOM + t.replace(" ", "_")
            if ns == "Module" and not t.endswith("/doc"):
                text = f"-- Adapted from {src} (Calamity Mod Fandom wiki, CC BY-SA 3.0); see that page's history for authors.\n" + text
            elif ns == "MediaWiki":
                text = f"/* Adapted from {src} (Calamity Mod Fandom wiki, CC BY-SA 3.0) */\n" + text
            elif ns == "Template":
                text = text.rstrip("\n") + "<noinclude>{{Fandom source|" + t + "}}</noinclude>\n"
            else:
                text = text.rstrip("\n") + "\n<noinclude>{{Fandom source|" + t + "}}</noinclude>\n"
        else:
            no_attrib.append(title)
        out[title] = text

    # Pages du site (tools/miraheze/) : remplacent ou complètent les pages du wiki
    overlay = json.load(open(os.path.join(OVERLAY, "pages.json"), encoding="utf-8"))
    for title, spec in overlay.items():
        text = read(os.path.join(OVERLAY, spec["file"]))
        if spec.get("mode") == "append" and title in out:
            out[title] = out[title].rstrip("\n") + "\n\n" + text
        else:
            out[title] = text

    out["Module:Faddon status/data"] = status_module(banner)
    print(f"Bandeaux : {sum(1 for d in banner.values() if 'modified' in d)} pages modifiées, "
          f"{sum(1 for d in banner.values() if 'new' in d)} nouvelles, {sum(1 for d in banner.values() if 'partial' in d)} "
          f"partielles, {sum(1 for d in banner.values() if 'untested' in d)} pas encore testées, "
          f"{sum(1 for d in banner.values() if d.get('status') == 'history')} gardées pour l'histoire ; origine : "
          + ", ".join(f"{k} {v}" for k, v in Counter(d.get("origin") for d in banner.values() if d.get("origin")).items()))

    # Accueil : la page d'accueil du Fandom (« Calamity Mod Wiki ») sous notre en-tête
    counts = Counter(s for s in status.values() if s)
    portal = out.pop(OLD_PROJECT, "")
    portal = re.sub(r"<span style=\"font-size: 180%; \">Welcome to the Fandom '''Calamity Mod''' Wiki</span>,<br/>"
                    r"a comprehensive reference written and maintained by the players\.<br/>",
                    "<span style=\"font-size: 180%; \">The '''Calamity Mod''' as described by its old Fandom wiki</span><br/>", portal)
    portal = mainpage_fixes(portal)
    header = read(os.path.join(OVERLAY, "Main_Page.txt"))
    counts.update(Counter(d.get("origin") for d in banner.values() if d.get("origin")))
    for key in ("done", "game", "generic", "todo", "terraria", "created", "legacy", "modified", "calamity"):
        header = header.replace("{{FADDON:" + key + "}}", f"{counts[key]:,}".replace(",", " "))
    header = header.replace("{{FADDON:date}}", datetime.date.today().isoformat())
    out["Main Page"] = header + "\n" + portal
    out[OLD_PROJECT] = "#REDIRECT [[Main Page]]"

    # MediaWiki:Common.css : CSS du Fandom + le nôtre + liens vers les pages à faire
    css_targets = set()
    for t in todo:
        css_targets.add(t)
    for r, target in redirects.items():
        if titles.get(target) in todo:
            css_targets.add(r)
    sel = ",\n".join('.mw-parser-output a[title="' + x.replace("\\", "\\\\").replace('"', '\\"') + '"]'
                     for x in sorted(css_targets))
    css = out.get("MediaWiki:Common.css", "")
    css += "\n\n" + TODO_MARK[0] + "\n" + sel + " {\n\tcolor: var(--faddon-todo, #8fa3bf) !important;\n\ttext-decoration: underline dotted;\n}\n" + TODO_MARK[1] + "\n"
    # logo en data URI : les fichiers d'un wiki privé passent par img_auth, illisibles pour un visiteur non connecté
    css = css.replace("{{FADDON:logo}}", logo_data_uri())
    out["MediaWiki:Common.css"] = css
    # jQuery 3 : jqXHR.error() n'existe plus
    out["MediaWiki:Common.js"] = out.get("MediaWiki:Common.js", "").replace("}).error(function", "}).fail(function") \
        .replace("{{FADDON:favicon}}", favicon_data_uri())

    # Extensions du Fandom absentes de Miraheze (ParserPower, Cargo, LuaCache) : voir tools/miraheze_compat.py
    n = miraheze_compat.apply(out, os.path.join(WIKI, "Main"))
    print(f"Compatibilité Miraheze : {n} recettes dans Module:Recipes/data")

    print(f"Redirections ajoutées pour des liens à une majuscule ou un pluriel près : {near_redirects(out)}")

    files = collect_files()
    # dépôt commun de Fandom : seulement les fichiers que nos pages utilisent (d'autres ne servaient qu'à des pages
    # d'utilisateurs, non reprises)
    alltext = "\n".join(out.values()).replace("_", " ")
    files = {t: r for t, r in files.items()
             if not r.startswith("fandom_commons_sprites/") or t[len("File:"):] in alltext
             # Template-info.svg / Template-noinfo.svg : nom composé par {{Documentation}}, absent du texte
             or t.startswith("File:Template-")}
    print(f"Sprites du mod pour les pages sans image : {mod_sprites(files, out)}")
    # redirections de fichiers du Fandom (File:Wall of Bronze.png -> File:The Wall of Bronze.png), absentes du dump
    if os.path.exists(FILE_REDIRECTS):
        n = 0
        for src, dst in json.load(open(FILE_REDIRECTS, encoding="utf-8")).items():
            if dst not in files:
                # cible absente du Fandom aussi (Victory Shard.png -> Pearl Shard.png) : image de la page vers laquelle
                # redirige le nom de la cible (Pearl Shard -> Conquest Fragment -> File:Conquest Fragment.png)
                base, ext = os.path.splitext(dst[len("File:"):])
                m = REDIRECT.match(out.get(base, ""))
                if m and f"File:{m.group(1).strip()}{ext}" in files:
                    dst = f"File:{m.group(1).strip()}{ext}"
            if dst in files and src not in files and src not in out:
                out[src] = "#REDIRECT [[" + dst + "]]"
                n += 1
        # objets de Calamity renommés par le wiki, encore cités sous leur ancien nom ({{item|Murasama}}) : image de la page
        index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
        renamed = [(old, v["title"]) for v in index.values() if v.get("status") == "renamed" for old in v.get("renamed_from", [])]
        for old, title in renamed + RENAMED_IMAGES:
            src, dst = f"File:{old}.png", f"File:{title}.png"
            if dst in files and src not in files and src not in out and (old in alltext or (old, title) in RENAMED_IMAGES):
                out[src] = "#REDIRECT [[" + dst + "]]"
                n += 1
        print(f"Redirections de fichiers du Fandom : {n}")
    # pages du Fandom perdues dans le dump (tools/fetch_shared_files.py) : un homonyme à la casse près redirige vers la
    # page gardée (Death prevention -> Death Prevention) ; les autres sont des redirections du Fandom, reprises telles quelles
    if os.path.exists(LOST_PAGES):
        lower = {t.lower(): t for t in out if not REDIRECT.match(out[t])}
        n = 0
        for t, text in json.load(open(LOST_PAGES, encoding="utf-8")).items():
            if t in out:
                continue
            if t.lower() in lower:
                out[t] = "#REDIRECT [[" + lower[t.lower()] + "]]"
            elif REDIRECT.match(text):
                out[t] = text
            else:
                print("  page perdue sans homonyme (non reprise) :", t)
                continue
            n += 1
        print(f"Pages du Fandom perdues dans le dump (redirections) : {n}")
    # noms en jeu du contenu du mod sans page à lui (parchemins, pièces d'armure, buffs, outils de debug...) -> page qui
    # le décrit (tools/miraheze/mod_redirects.json) ; jamais à la place d'une page existante
    n = 0
    for src, dst in json.load(open(os.path.join(OVERLAY, "mod_redirects.json"), encoding="utf-8")).items():
        # « File:X.png » -> image de Terraria que l'objet emprunte en jeu (texture de la Featherfall Potion...)
        page = dst.split("#")[0]  # Spy#Stealth : la page doit exister, la section suit
        if not src.startswith("_") and src not in out and src not in files and (page in out or dst in files or dst.startswith("tgc:")):
            out[src] = "#REDIRECT [[" + dst + "]]"
            n += 1
        elif not src.startswith("_") and page not in out and dst not in files and not dst.startswith("tgc:"):
            print("  redirection du mod vers une page absente :", src, "->", dst)
    print(f"Redirections des noms du mod : {n}")
    print(f"Noms de Calamity des objets renommés par le Fandom (redirections) : {official_names(out)}")
    print(f"Noms de Terraria cités sans page (redirections vers son wiki) : {vanilla_redirects(out)}")
    print(f"Pages de catégories utilisées sans page (tools/miraheze/wanted_categories.json) : {category_stubs(out)}")
    print(f"Ensembles « X coverings » (vandalisme de « armor ») : {coverings_redirects(out, files)}")
    # Miraheze refuse d'envoyer un fichier dont le nom contient « .exe » (Baby Skeletron Head.exe.png...) : fichier envoyé
    # sans le point, et l'ancien titre redirige vers lui (les modèles qui calculent le nom de l'image continuent de marcher)
    for title in [t for t in files if ".exe." in t.lower()]:
        i = title.lower().index(".exe.")
        renamed = title[:i] + " exe" + title[i + 4:]
        files[renamed] = files.pop(title)
        out[title] = "#REDIRECT [[" + renamed + "]]"
    out["Module:Item/files"], n = miraheze_compat.item_files(out, files)
    print(f"Images connues de Module:Item : {n}")
    print(f"Homonymes à la casse près retirés (suggestions de recherche) : {dedupe_case(out)}")
    print(f"Images citées sans fichier, retirées des pages : {drop_missing_files(out, files)}")
    print(f"Doubles redirections raccourcies : {fix_double_redirects(out)}")
    print(f"Modèles DPL « .default » vides : {dpl_defaults(out)}")
    write(out, files, counts, todo_links, no_attrib)


COVERINGS_LINK = re.compile(r"\[\[\s*([^\]|#:{}]+?\s+[Cc]overings)\s*[|\]]")
COVERINGS_FILE = re.compile(r"([^\[\]|=:{}\n]+?\s+[Cc]overings((?:\s+(?:female|male))?)\.(png|gif))")


# familles de catégories posées par les modèles sans page à elles (Special:WantedCategories) : nom -> (texte, parente)
CATEGORY_FAMILIES = [
    (r"(.+) element weapons", "Weapons whose attacks have the {0} [[Elements|element]].", "Elements"),
    (r"(.+) resistant NPCs", "Enemies and bosses that resist the {0} [[Elements|element]].", "Elements"),
    (r"(.+) vulnerable NPCs", "Enemies and bosses that are vulnerable to the {0} [[Elements|element]].", "Elements"),
    (r"(.+) resistant armors", "[[Armor]] sets that resist the {0} [[Elements|element]].", "Elements"),
    (r"(.+) vulnerable armors", "[[Armor]] sets that are vulnerable to the {0} [[Elements|element]].", "Elements"),
    (r"(.+) AI NPCs", "NPCs that use the AI of {0}.", "Enemy NPCs by AI type"),
    (r"(.+) Ai NPCs", "NPCs that use the AI of {0}.", "Enemy NPCs by AI type"),
    (r"Items crafted at (.+)", "Items crafted at the {0}.", "Items crafted at"),
    (r"Items of (.+) rarity", "Items of {0} [[rarity]].", "Items of rarity"),
    (r"Items of rarity (.+)", "Items of [[rarity]] {0}.", "Items of rarity"),
    (r"(Combat|Offensive|Defensive|Movement|Restorative|Fishing|Mining) coverings", "[[Coverings]] of the {0} type.", "Covering items"),
    (r"(.+) NPCs", "NPCs found in {0}.", "Enemy NPCs by environment"),
]
CATEGORY_FIXED = {
    "Elements": ("Pages sorted by the [[Elements|elements]] of their attacks, resistances and vulnerabilities.", ""),
    "Covering items": ("All [[Coverings|coverings]] (accessories).", ""),
    "Godseeker Mode-only items": ("Items that can only be obtained in [[Godseeker Mode]] (after the [[Moon Lord]]).", ""),
    "Godseeker Mode only NPCs": ("NPCs that only appear in [[Godseeker Mode]] (after the [[Moon Lord]]).", ""),
    "Epilogue-only items": ("Items that can only be obtained in the Epilogue.", ""),
    "Epilogue only NPCs": ("NPCs that only appear in the Epilogue.", ""),
    "Elemental debuffs": ("[[Debuffs]] tied to an [[Elements|element]].", "Elements"),
    "Calamity++ content": ("Content that only exists in the [[Fandom Accuracy|Calamity++]] mode of Calamity Faddon.", ""),
}
# catégories de suivi de MediaWiki et des extensions : cachées
CATEGORY_TRACKING = re.compile(r"^Pages (using|transcluding|with) |^Recipes table with ")


def category_stubs(out):
    """Catégories utilisées sur le wiki en ligne sans page à elles (liste : `miraheze_sync.py categories`) : une page
    courte (phrase + catégorie parente, comme les catégories du Fandom) quand le nom suit une famille connue ; un lien
    seulement si la page existe (« NPCs that use the AI of [[Abyssal Jewel]] »). Les autres (noms vandalisés) restent
    sans page. Nombre de pages créées."""
    path = os.path.join(OVERLAY, "wanted_categories.json")
    if not os.path.exists(path):
        return 0
    def link(name):
        return f"[[{name}]]" if name in out and not name.startswith("Category:") else name
    wanted = json.load(open(path, encoding="utf-8"))
    # éléments réels : ceux du système d'éléments (Common/Elements, page Elements), pas « Colder » ou « Better Magic »
    elements = {"Cold", "Fire", "Wind", "Water", "Poison", "Acid", "Radioactive", "Electricity", "Stab", "Slash", "Smash",
                "Bomb", "Magic", "Dark", "Holy", "Unholy", "Machine"}  # enum Element de Common/Elements/Element.cs
    n = 0
    for name in wanted:
        title = "Category:" + name
        if title in out:
            continue
        if CATEGORY_TRACKING.match(name):
            out[title] = "__HIDDENCAT__\nTracking category added automatically by the wiki software.\n"
            n += 1
            continue
        text = parent = None
        if name in CATEGORY_FIXED:
            text, parent = CATEGORY_FIXED[name]
        else:
            for pattern, sentence, par in CATEGORY_FAMILIES:
                m = re.fullmatch(pattern, name)
                if m and len(m.group(1)) < 40 and (par != "Elements" or m.group(1) in elements):
                    # élément : nom seul (« Acid » est aussi un objet) ; IA et environnement : lien si la page existe
                    text, parent = sentence.format(m.group(1) if par == "Elements" else link(m.group(1))), par
                    break
        if not text or (pattern_npc(name) and m.group(1) not in out):
            continue
        out[title] = text + "\n" + (f"[[Category:{parent}]]\n" if parent else "")
        n += 1
    return n


def pattern_npc(name):
    """« X NPCs » (environnement) n'a une page que si X est une page du wiki (pas « Pretty bad ngl... NPCs »)."""
    return name.endswith(" NPCs") and not re.search(r"( AI| Ai| resistant| vulnerable) NPCs$|only NPCs$", name)


VANILLA_CITED = re.compile(r"\[\[([^\]|#{}<>:]+)|\{\{(?:item|npc|eil)\s*\|\s*([^|}{=<>:]+)[|}]|^\|\s*([A-Z][^|=\n{}<>:]+?)\s*\|\s*\d+\s*$",
                           re.I | re.M)


def vanilla_redirects(out):
    """Objet, PNJ ou buff de Terraria cité (lien, {{item}}, ingrédient d'une recette) sans page ici : redirection vers le
    wiki Terraria. Nombre de redirections créées."""
    names = set()
    for title, text in out.items():
        if not REDIRECT.match(text) and not title.startswith("User"):
            names.update(norm(next(g for g in m if g)) for m in VANILLA_CITED.findall(text) if any(m))
    wanted = {n for n in names if n and n in VANILLA and n not in out}
    out.update({n: "#REDIRECT [[tgc:" + n + "]]" for n in wanted})
    return len(wanted)


def coverings_redirects(out, files):
    """Le Fandom a remplacé « armor » par « coverings » partout (Coverings : « Meteor coverings », « File:Meteor
    coverings.png ») : un lien ou une image « X coverings » absent redirige vers « X armor » (notre page, sinon celle du
    wiki Terraria pour un ensemble de Terraria) et vers l'image « X armor.png ». Nombre de redirections créées."""
    lower = {t.lower(): t for t in out}
    flower = {t.lower(): t for t in files}
    vanilla_prefixes = {n.rsplit(" ", 1)[0].lower() for n in VANILLA if " " in n}
    n = 0
    texts = [v for v in out.values() if "coverings" in v.lower() and not REDIRECT.match(v)]
    for text in texts:
        for src in COVERINGS_LINK.findall(text):
            src = norm(src)
            if src in out:
                continue
            base = src[:-len("coverings")].strip()
            # homonyme à la casse près (« Statigel Coverings » existe, le lien dit « Statigel coverings »)
            dst = lower.get(src.lower()) or lower.get((base + " armor").lower())
            if not dst and base.lower() in vanilla_prefixes:
                dst = "tgc:" + base + " armor"
            if dst:
                out[src] = "#REDIRECT [[" + dst + "]]"
                lower[src.lower()] = src
                n += 1
        for name, gender, ext in COVERINGS_FILE.findall(text):
            src = "File:" + norm(name.strip())
            if src in files or src in out or src.lower() in flower:
                continue
            base = name.strip()[:-len(f"coverings{gender}.{ext}")].strip()
            dst = flower.get(f"file:{base} armor{gender}.{ext}".lower()) or flower.get(f"file:{base} armor.{ext}".lower())
            if dst:
                out[src] = "#REDIRECT [[" + dst + "]]"
                flower[src.lower()] = src
                n += 1
    return n


def dpl_defaults(out):
    """« include = {npc infobox¦:NPC resistances/dpl} » : pour une page sans ce modèle, DPL appelle
    « NPC resistances/dpl.default », absent du Fandom aussi (lien rouge dans le tableau chez nous seulement) : page vide."""
    n = 0
    for title, text in list(out.items()):
        for m in re.finditer(r"\{[^{}¦\n]*¦([^{}\n]+)\}", text):
            name = m.group(1).strip()
            if name.startswith("/"):
                name = title + name
            name = norm(name.lstrip(":"))
            if name in out and not name.startswith(("Template:", "Module:")) and name + ".default" not in out:
                out[name + ".default"] = ("<includeonly></includeonly><noinclude>Empty row for pages without the template "
                                          f"read by [[{name}]] (DPL <code>.default</code>).</noinclude>")
                n += 1
    return n


CASE_LINK = re.compile(r"\[\[(\s*)([^\]|#{}\n]+?)(\s*)(#[^\]|\n]*)?(\|[^\]\n]*)?\]\]")


# titre déjà en ligne entre deux redirections à égalité près : sans cette liste, un lien de plus dans wiki/ inverse le choix et
# le titre gardé n'existe pas en ligne (23/12)
CASE_KEPT = {"Apprentice armor", "Ataxia armor", "Eidolon Wyrm (adult)", "Eidolon Wyrm (juvenile)", "Fishing power", "Grarble Armor",
             "Light pet", "Mechanical bosses", "Music box", "Stardust armor"}


def dedupe_case(out):
    """Titres qui ne diffèrent que par la casse (« Wulfrum Armor » / « Wulfrum armor », redirections du Fandom, pages
    perdues, « X coverings »...) : TitleKey (08/12) rend les suggestions de recherche insensibles à la casse, les deux
    s'y affichaient côte à côte. Seul un titre reste : la vraie page s'il y en a une ; entre deux redirections, la plus
    utilisée (liens et paramètres de modèles : « station = Aquatic Hypercomputer Capsules »), puis celle dont la casse
    suit celle de sa cible, puis celle qui a le moins de majuscules. Les liens vers les titres retirés sont réécrits vers
    le titre gardé, avec le texte affiché d'origine. miraheze_sync.py ne supprime rien : les titres retirés sont listés dans
    miraheze/case_removed.json pour être supprimés en ligne. Nombre de titres retirés."""
    groups = {}
    for title in out:
        groups.setdefault(title.lower(), []).append(title)
    # usages : liens, mais aussi paramètres de modèles ({{item|X}}, « station = X » des recettes)
    candidates = [x for titles in groups.values() if len(titles) > 1 for x in titles]
    uses = {}
    if candidates:
        # première lettre indifférente, comme dans MediaWiki (« [[spell tome]] » = Spell tome)
        alternatives = (f"[{x[0].upper()}{x[0].lower()}]" + re.escape(x[1:]) for x in sorted(candidates, key=len, reverse=True))
        used = re.compile(r"(\[\[|\||=)[ \t]*(" + "|".join(alternatives) + r")[ \t]*(\]\]|\||\}\}|\n|#)")
        for text in out.values():
            for m in used.finditer(text):
                if m.group(1) == "|" and m.group(3) == "]]":
                    continue  # texte affiché d'un lien ([[Spell tomes|spell tome]]), pas un usage du titre
                uses[norm(m.group(2))] = uses.get(norm(m.group(2)), 0) + 1

    def pattern(title):
        return [w[:1].isupper() for w in re.split(r"[\s(]+", title) if w]

    def score(title):
        m = REDIRECT.match(out[title])
        target = re.split(r"[#|]", m.group(1))[0].split(":")[-1] if m else ""
        same = pattern(title)[1:] == pattern(target)[1:len(pattern(title))]
        return (title in CASE_KEPT, uses.get(title, 0), same, -sum(c.isupper() for c in title))

    removed = {}
    for titles in groups.values():
        if len(titles) < 2:
            continue
        pages = [x for x in titles if not REDIRECT.match(out[x])]
        if len(pages) > 1:
            print("  homonymes à la casse près, deux vraies pages (gardées) :", pages)
            continue
        keep = pages[0] if pages else max(sorted(titles), key=score)
        for x in titles:
            if x != keep:
                removed[x] = keep
    for x in removed:
        del out[x]
    # liens rouges qui ne diffèrent d'un titre existant que par la casse (« Silva Armor » dans les changelogs, page
    # « Silva armor ») : réécrits vers ce titre comme les titres retirés, mais absents de case_removed.json (rien en ligne)
    lower = {t.lower(): t for t in out}
    relinked = dict(removed)
    for text in list(out.values()):
        for m in CASE_LINK.finditer(text):
            target = norm(m.group(2))
            if ":" not in target and target not in out and target.lower() in lower:
                relinked[target] = lower[target.lower()]
    print(f"  liens rouges à la casse près réécrits : {len(relinked) - len(removed)}")

    def relink(m):
        target = norm(m.group(2))
        if target not in relinked:
            return m.group(0)
        label = m.group(5) or ("" if REDIRECT.match(m.string) else "|" + m.group(2).strip())
        return "[[" + relinked[target] + (m.group(4) or "") + label + "]]"

    for title, text in out.items():
        out[title] = CASE_LINK.sub(relink, text)
    # modèles qui calculent leur lien ({{item}}, {{trl}}, recettes : {{tr|X|link=y}}) : le titre retiré renvoie au gardé
    en = "-->{{{1}}}<!-- en, no need to translate"
    if relinked and en in out.get("Template:Tr", ""):
        table = "|".join(f"{x}={k}" for x, k in sorted(relinked.items()) if "=" not in x + k)
        out["Template:Tr"] = out["Template:Tr"].replace(
            en, "-->{{#if:{{{link|}}}|{{#switch:{{{1}}}|" + table + "|#default={{{1}}}}}|{{{1}}}}}<!-- en, no need to translate"
            + " (link : titres retirés à la casse près, tools/miraheze_export.py)")
    else:
        print("  Template:Tr sans branche anglaise attendue : liens des modèles non redirigés")
    json.dump(dict(sorted(removed.items())), open(os.path.join(OUT, "case_removed.json"), "w", encoding="utf-8"),
              ensure_ascii=False, indent=0)
    return len(removed)


def fix_double_redirects(out):
    """Redirection vers une redirection (Fishing rod -> Fishing Poles -> Fishing poles, souvent déjà sur le Fandom) :
    MediaWiki n'en suit qu'une, la page s'arrêterait sur la seconde. Pointe vers la cible finale (ancre gardée)."""
    full = re.compile(r"^(\s*#REDIRECT\s*\[\[)([^\]|#]+)(#[^\]|]*)?((?:\|[^\]]*)?\]\].*)$", re.I | re.S)
    n = 0
    for title in list(out):
        m = full.match(out[title])
        if not m:
            continue
        target, anchor, seen = norm(m.group(2)), m.group(3) or "", {title}
        while target in out and target not in seen:
            nxt = full.match(out[target])
            if not nxt:
                break
            seen.add(target)
            target, anchor = norm(nxt.group(2)), nxt.group(3) or anchor
        if target != norm(m.group(2)) and target not in seen:
            out[title] = m.group(1) + target + anchor + m.group(4)
            n += 1
    return n


def favicon_data_uri():
    """Favicon (wiki_sprites_custom/Calamity Faddon favicon.png) en PNG 64 x 64 : le fichier envoyé sur le wiki passe par
    img_auth (wiki privé), que Firefox ne relit pas toujours pour l'icône d'onglet ; /favicon.ico reste celui de Miraheze."""
    import base64
    from PIL import Image
    buf = io.BytesIO()
    Image.open(os.path.join(CUSTOM_SPRITES, "Calamity Faddon favicon.png")).convert("RGBA").resize(
        (64, 64), Image.LANCZOS).save(buf, "PNG", optimize=True)
    return "data:image/png;base64," + base64.b64encode(buf.getvalue()).decode("ascii")


def logo_data_uri():
    """Logo du wiki (wiki_sprites_custom/Calamity Faddon logo.png) en PNG 256 couleurs, encodé pour le CSS."""
    import base64
    from PIL import Image
    buf = io.BytesIO()
    Image.open(os.path.join(CUSTOM_SPRITES, "Calamity Faddon logo.png")).quantize(256, method=Image.FASTOCTREE).save(
        buf, "PNG", optimize=True)
    return "data:image/png;base64," + base64.b64encode(buf.getvalue()).decode("ascii")


# images d'ennemis du mod sans fichier sur le Fandom : nom -> (texture, images de la planche)
BUFF_ICONS = {"Evil": "Battle"}  # buff du mod -> icône de Terraria (terraria_sprites/)
NPC_SPRITES = {
    "Light Cluster": ("Olistene/LightCluster", 1), "Light Floater": ("Olistene/LightFloater", 1),
    "Light Pod": ("Olistene/LightPod", 2), "Light Portal": ("Olistene/LightPortal", 1),
    "Ebonmuck Vassal": ("Goozma/EbonmuckVassal", 1), "Asgeliath Vassal": ("Goozma/AsgeliathVassal", 1),
    "Crimglop Vassal": ("Goozma/CrimglopVassal", 1), "Divingoop Vassal": ("Goozma/DivingoopVassal", 1),
    "Mechawyrm Head": ("Mechawyrm/MechawyrmHead", 1), "Mechawyrm Body": ("Mechawyrm/MechawyrmBody", 1),
    "Mechawyrm Tail": ("Mechawyrm/MechawyrmTail", 1),
}
# anciens noms que les pages emploient encore, sans que l'index les voie comme des renommages
RENAMED_IMAGES = [("Auric Tesla Bar", "Auric Bar"), ("Chaos Amulet", "Spelunker's Amulet"), ("Meatmetal Sans", "Ravager"),
                  ("Providence", "Providence, the Profaned Goddess"), ("The Rot", "The rot"), ("Draedons Remote", "Draedon's Remote"),
                  ("God Slayer Helm", "God Slayer armor"),
                  # nouveaux noms dont le Fandom n'a que l'ancienne image
                  ("Aether Valkyrie Banner", "Cloud Elemental Banner"),
                  ("Aether Valkyrie Banner (placed)", "Cloud Elemental Banner (placed)"),
                  ("Astral Deus (Lore)", "Astrum Deus (Lore)"), ("Astral Deus map", "Astrum Deus map")]


FILE_LINK = re.compile(r"\[\[\s*(?:File|Image)\s*:\s*([^|\]{}%\n]+?)\s*(?=\||\]\])", re.I)
SOUND_PARAM = re.compile(r"(\|\s*(?:hurt|killed|sound\d*)\s*=[ \t]*)([^|{}\[\]\n]*\.(?:wav|ogg|mp3))(?=\s*(?:\||\}\}|\n))", re.I)


def drop_missing_files(out, files):
    """Images et sons cités par une page mais jamais mis en ligne sur le Fandom : retirés à l'export (sinon lien rouge vers
    l'envoi de fichiers). wiki/ ne change pas : l'image revient d'elle-même dès que son fichier existe."""
    known = {"File:" + norm(t[5:]) for t in [*files, *out] if t.startswith("File:")}

    def missing(name):
        return "File:" + norm(name.replace("\u200e", "")) not in known

    def sound(m):
        names = [n.strip() for n in m.group(2).split(",") if n.strip()]
        kept = [n for n in names if not missing(n)]
        if len(kept) == len(names):
            return m.group(0)
        return m.group(1) + ",".join(kept) if kept else ""

    dropped = 0
    for title, text in out.items():
        if title.startswith(("Template:", "Module:", "MediaWiki:", "User:")) or REDIRECT.match(text):
            continue
        new, pos = [], 0
        for m in FILE_LINK.finditer(text):
            if m.start() < pos or not missing(m.group(1)):
                continue
            # fin du lien : la légende peut contenir d'autres liens
            depth, end = 0, m.start()
            while end < len(text):
                if text.startswith("[[", end):
                    depth, end = depth + 1, end + 2
                elif text.startswith("]]", end):
                    depth, end = depth - 1, end + 2
                    if not depth:
                        break
                else:
                    end += 1
            if depth:
                continue
            new.append(text[pos:m.start()])
            pos = end
            dropped += 1
        text2 = "".join(new) + text[pos:]
        if new:
            text2 = re.sub(r"\{\{float file box\|\s*\|[^{}]*\}\}\n?", "", text2)
        if "<gallery" in text2:
            text2 = re.sub(r"(<gallery[^>]*>)(.*?)(</gallery>)", lambda g: g.group(1) + "\n".join(
                line for line in g.group(2).split("\n")
                if not line.strip() or not missing(re.sub(r"^\s*(?:File|Image):", "", line.split("|")[0], flags=re.I))) + g.group(3),
                text2, flags=re.S)
            text2 = re.sub(r"<gallery[^>]*>\s*</gallery>", "", text2)
        text2 = SOUND_PARAM.sub(sound, text2)
        if text2 != text:
            out[title] = text2
    return dropped


def mod_sprites(files, titles):
    """Pages d'objets du mod sans image sur le Fandom (pages à nous, objets sans sprite) : texture de la classe dans le mod
    (Content/**/Items/<Classe>.png, après le commentaire « Wiki: Page.txt »). Planches d'animation ignorées."""
    from PIL import Image
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    by_file = {v["file"]: v["title"] for v in index.values() if v.get("file")}
    added = 0
    for path in glob.glob(os.path.join(ROOT, "Content", "**", "*.cs"), recursive=True):
        if os.sep + "Items" + os.sep not in path:
            continue
        text = read(path, "utf-8-sig")
        # « Wiki: Page de groupe.txt (Nom de l'objet) » : l'image porte le nom de l'objet ({{item|Cosmic Entangler}})
        for m in re.finditer(r"Wiki\s*:\s*([^\n]+?\.txt)(?:[ \t]*\(([^)\n]+)\))?[\s\S]*?\bclass\s+(\w+)", text):
            title = by_file.get(m.group(1).strip())
            png = os.path.join(os.path.dirname(path), m.group(3) + ".png")
            # la parenthèse est parfois une note (« contenu historique ») : nom d'objet seulement s'il est sur la page
            item = (m.group(2) or "").strip()
            name = f"File:{item if item and title in titles and item in titles[title] else title}.png"
            if not title or title not in titles or name in files or not os.path.exists(png):
                continue
            with Image.open(png) as img:
                if img.height > img.width * 2:  # planche d'animation
                    continue
            files[name] = os.path.relpath(png, ROOT).replace("\\", "/")
            added += 1
    os.makedirs(os.path.join(OUT, "npc_sprites"), exist_ok=True)
    for npc, (texture, frames) in NPC_SPRITES.items():
        path = os.path.join(ROOT, "Content", "NPCs", texture + ".png")
        if f"File:{npc}.png" in files:
            continue
        if frames > 1:
            with Image.open(path) as img:
                path = os.path.join(OUT, "npc_sprites", os.path.basename(texture) + ".png")
                img.crop((0, 0, img.width, img.height // frames)).save(path)
        files[f"File:{npc}.png"] = os.path.relpath(path, ROOT).replace("\\", "/")
        added += 1
    # Buffs du mod dont le jeu affiche une icône de Terraria
    for name, png in BUFF_ICONS.items():
        if files.setdefault(f"File:{name}.png", f"terraria_sprites/{png}.png") == f"terraria_sprites/{png}.png":
            added += 1
    # Objets sans fichier à eux (image de Terraria teintée...) : icône dessinée par le jeu (tools/showcase/icons.py)
    names = os.path.join(GAME_ICONS, "names.json")
    if os.path.exists(names):
        alltext = "\n".join(titles.values())
        for cls, item in json.load(open(names, encoding="utf-8-sig")).items():
            name = f"File:{norm(item)}.png"
            # seulement les objets cités par une page (pas les objets de test), et pas les textes de lore, qui portent le
            # nom de leur boss
            if name not in files and item in alltext and not cls.startswith(("Lore", "Fandom", "Debug")):
                files[name] = os.path.relpath(os.path.join(GAME_ICONS, cls + ".png"), ROOT).replace("\\", "/")
                added += 1
    return added


def collect_files():
    files = {}
    # ordre de priorité croissante : images du wiki Terraria (dépôt partagé du Fandom), sprites du Fandom, sprites faits à la main
    for folder in (COMMONS_SPRITES, TERRARIA_SPRITES, SPRITES, CASE_SPRITES, CUSTOM_SPRITES):
        if not os.path.isdir(folder):
            continue
        for name in os.listdir(folder):
            ext = os.path.splitext(name)[1].lower()
            if ext in IMAGE_EXT or ext in MEDIA_EXT:
                # caractères interdits par Windows remplacés à l'enregistrement (tools/fetch_shared_files.py, WINDOWS_SAFE)
                real = name.translate({0xFF02: '"', 0xFF1F: "?", 0xFF0A: "*", 0xFF1C: "<", 0xFF1E: ">", 0xFF5C: "|", 0xFF1A: ":"})
                files["File:" + norm(real)] = os.path.relpath(os.path.join(folder, name), ROOT).replace("\\", "/")
    return files


def model_of(title):
    if title.startswith("Module:") and not title.endswith("/doc"):
        return "Scribunto", "text/plain"
    if title.startswith("MediaWiki:") and title.endswith(".css"):
        return "css", "text/css"
    if title.startswith("MediaWiki:") and title.endswith(".js"):
        return "javascript", "text/javascript"
    return "wikitext", "text/x-wiki"


def write(out, files, counts, todo_links, no_attrib):
    os.makedirs(os.path.join(OUT, "import"), exist_ok=True)
    json.dump(out, open(os.path.join(OUT, "pages.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=0)
    json.dump(files, open(os.path.join(OUT, "files.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=1)

    for old in os.listdir(os.path.join(OUT, "import")):
        os.remove(os.path.join(OUT, "import", old))
    stamp = datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")
    head = '<mediawiki xmlns="http://www.mediawiki.org/xml/export-0.11/" version="0.11" xml:lang="en">'
    chunks, current, size = [], [], 0
    for t in sorted(out):
        model, fmt = model_of(t)
        text = out[t]
        page = (f"<page><title>{html.escape(t, quote=False)}</title><revision><timestamp>{stamp}</timestamp>"
                f"<contributor><username>Calamity Faddon export</username></contributor>"
                f"<comment>Import from the mod repository</comment><model>{model}</model><format>{fmt}</format>"
                f"<text xml:space=\"preserve\" bytes=\"{len(text.encode('utf-8'))}\">{html.escape(text, quote=False)}</text>"
                f"<sha1>{hashlib.sha1(text.encode('utf-8')).hexdigest()}</sha1></revision></page>")
        n = len(page.encode("utf-8"))
        if current and size + n > CHUNK_BYTES:
            chunks.append(current)
            current, size = [], 0
        current.append(page)
        size += n
    if current:
        chunks.append(current)
    for i, chunk in enumerate(chunks, 1):
        with open(os.path.join(OUT, "import", f"pages-{i:02d}.xml"), "w", encoding="utf-8") as f:
            f.write("\n".join([head] + chunk + ["</mediawiki>\n"]))

    # Ce que le wiki doit savoir faire
    allt = "\n".join(out.values())
    funcs = Counter(re.findall(r"\{\{\s*#([a-z_]+)\s*:", allt))
    tags = Counter(m.lower() for m in re.findall(r"<(tabber|gallery|dpl|math|templatestyles|poem|ref|references|inputbox|section|infobox|choose|syntaxhighlight|imagemap)\b", allt, re.I))
    known_ns = {"file", "image", "category", "template", "module", "help", "mediawiki", "special", "user", "media",
                "project", "guide", "talk", NEW_PROJECT.lower(), "user talk", "category talk", "template talk"}
    prefixes = Counter(p.strip().lower() for p in re.findall(r"\[\[\s*:?\s*([A-Za-z][\w ]*?)\s*:", allt)
                       if p.strip().lower() not in known_ns)
    ext_of = {
        "if": "ParserFunctions", "ifeq": "ParserFunctions", "switch": "ParserFunctions", "expr": "ParserFunctions",
        "ifexpr": "ParserFunctions", "ifexist": "ParserFunctions", "iferror": "ParserFunctions", "time": "ParserFunctions",
        "sub": "ParserFunctions (string functions)", "pos": "ParserFunctions (string functions)",
        "explode": "ParserFunctions (string functions)", "replace": "ParserFunctions (string functions)",
        "len": "ParserFunctions (string functions)", "rpos": "ParserFunctions (string functions)",
        "var": "Variables", "vardefine": "Variables", "vardefineecho": "Variables", "varexists": "Variables",
        "dpl": "DynamicPageList4", "dplvar": "DynamicPageList4", "dplreplace": "DynamicPageList4",
        "lst": "DynamicPageList4 / LabeledSectionTransclusion", "lsth": "DynamicPageList4 / LabeledSectionTransclusion",
        "invoke": "Scribunto", "forargs": "Loops", "fornumargs": "Loops", "loop": "Loops",
        "arraydefine": "Arrays", "arrayprint": "Arrays", "arrayindex": "Arrays", "arrayslice": "Arrays",
        "tag": "(core)", "or": "?", "trim": "?",
    }
    needed = defaultdict(int)
    for f, n in funcs.items():
        needed[ext_of.get(f, "? (#" + f + ")")] += n
    for tag, ext in (("ref", "Cite"), ("references", "Cite"), ("math", "Math"), ("inputbox", "InputBox"),
                     ("tabber", "TabberNeue"), ("templatestyles", "TemplateStyles"), ("infobox", "PortableInfobox"),
                     ("poem", "Poem"), ("syntaxhighlight", "SyntaxHighlight"), ("section", "LabeledSectionTransclusion")):
        if tags.get(tag):
            needed[ext] += tags[tag]

    total = Counter("redirect" if REDIRECT.match(v) else "page" for v in out.values())
    lines = [
        "# Export Miraheze",
        "",
        f"_Généré par `tools/miraheze_export.py` le {datetime.date.today().isoformat()}._",
        "",
        f"- {len(out)} pages ({total['page']} pages, {total['redirect']} redirections), {len(files)} fichiers",
        f"- Contenu : {counts['done']} faites, {counts['game']} présentes dans Calamity, {counts['terraria']} dans Terraria, "
        f"{counts['generic']} ennemis génériques, "
        f"{counts['todo']} à faire ; {len(todo_links)} pages faites qui pointent vers du contenu à faire",
        f"- {len(no_attrib)} pages sans attribution Fandom (pages à nous)",
        "",
        "## Extensions à activer (ManageWiki → Extensions)",
        "",
        "| Extension | Utilisations |",
        "|---|---|",
    ]
    lines += [f"| {e} | {n} |" for e, n in sorted(needed.items(), key=lambda x: -x[1])]
    lines += ["", "## Préfixes interwiki utilisés (Special:Interwiki)", "", "| Préfixe | Liens |", "|---|---|"]
    lines += [f"| {p} | {n} |" for p, n in prefixes.most_common(30)]
    lines += ["", "## Pages sans attribution (créées pour le mod)", ""]
    lines += [f"- {t}" for t in sorted(no_attrib)[:300]]
    if len(no_attrib) > 300:
        lines.append(f"- ... et {len(no_attrib) - 300} autres")
    with open(os.path.join(OUT, "report.md"), "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")
    print("\n".join(lines[:8]))


if __name__ == "__main__":
    build()
