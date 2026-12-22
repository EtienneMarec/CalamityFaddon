"""Page « Unfinished content » de wiki/ (13/12, demande de l'utilisateur) : tout ce que le wiki décrit et que le mod ne
fait pas encore, ou que le wiki laisse inachevé, pour savoir ce qui demandera de la réflexion :

- boss : Future bosses, boss de l'Ultimate et de la Super Ultimate Final Challenge Rush (tous, avec leur état), autres
  boss à faire ;
- biomes et lieux : pages à faire (navbox Biomes, biomes et dimensions de l'accueil) et lieux cités sans page (champ
  environment / biome des infobox, ex. The Melt de The Cauldron) ;
- événements à faire ;
- ennemis et objets : pages à faire, et noms cités sans page (avec un sprite dans fandom_sprites/ ou seulement un nom) ;
- pages marquées « stub » et lignes « WIP » (parchemins) ;
- pages en partie faites (modèle {{Todo}} ou TODO dans la classe).

État d'une page : celui du bandeau du wiki en ligne (tools/miraheze_export.py : done, game, todo...). Ne liste pas ce
qui est fait, sauf dans les listes de boss demandées en entier (état indiqué).

Usage : python tools/gen_unfinished_page.py   (réécrit wiki/Main/Unfinished content.txt)
"""
import collections
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, os.path.join(ROOT, "tools"))
import miraheze_export as mx  # noqa: E402
from textcache import read  # noqa: E402
from miraheze_banner import partial_pages  # noqa: E402

WIKI = os.path.join(ROOT, "wiki")
TITLE = "Unfinished content"
OUT = os.path.join(WIKI, "Main", TITLE + ".txt")
SPRITES = os.path.join(ROOT, "fandom_sprites")

REDIRECT = re.compile(r"\s*#REDIRECT\s*\[\[([^\]|#]+)", re.I)
ITEM = re.compile(r"\{\{\s*item\s*\|([^|{}\n]+)", re.I)
LINK = re.compile(r"\[\[(?!File:|Image:|Category:|tgc:|wikipedia:|w:|:)([^|\]#\n]+)", re.I)
DROP = re.compile(r"^\|\s*([^|=\n{}\[\]<]+?)\s*\|[^|\n]*\|[^|\n]*%", re.M)
ENV = re.compile(r"^\|\s*(?:environment|biome)\s*=\s*(.+)$", re.M | re.I)
NPC_INFOBOX_NAME = re.compile(r"\{\{\s*npc infobox.*?\|\s*name\s*=\s*([^\n|}]+)", re.I | re.S)
SPAWN = re.compile(r"(?:spawns?|spawning|summons|summoning)\b[^.\n]{0,80}?\{\{\s*item\s*\|([^|{}\n]+)", re.I)
TODO_TPL = re.compile(r"\{\{\s*Todo\s*\|", re.I)

# Pages qui listent des ennemis (tout {{item}} y est un ennemi)
ENEMY_LISTS = re.compile(r"^(Enemies|Master Template Items/.*NPCs|Template:Master Template Characters.*)$")

# Pages dont les noms cités ne sont pas du contenu (messages, sons, listes de dédicaces)
NOISE_SOURCES = {"Status messages", "List of NPCs by Hit Sound", "Dedicated content", TITLE}
# Lieux trop vagues du champ environment
VAGUE_PLACES = {"caverns", "overworld", "various", "valid house", "anywhere", "everywhere", "any", "prison"}

STATE = {None: "no page", "todo": "to do", "partial": "partly done", "done": "done", "game": "in Calamity",
         "generic": "generic enemy", "terraria": "in Terraria"}


def norm(s):
    return re.sub(r"[^a-z0-9]", "", s.replace("_", " ").lower())


def clean_name(raw):
    name = re.sub(r"<[^>]*>|\{\{[^}]*\}\}|'''?", "", raw).strip().strip(".,:;")
    return name


def main():
    titles = json.load(open(os.path.join(WIKI, "index.json"), encoding="utf-8"))
    text = {}
    for path, title in titles.items():
        try:
            text[title] = read(os.path.join(WIKI, path))
        except OSError:
            pass
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    entry_of = {v["title"]: v for v in index.values()}

    # États du bandeau en ligne
    vanilla = json.load(open(os.path.join(ROOT, "data", "vanilla_names.json"), encoding="utf-8"))
    mx.VANILLA.update(n for names in vanilla.values() for n in names)
    overrides = json.load(open(os.path.join(ROOT, "tools", "miraheze", "status_overrides.json"), encoding="utf-8"))
    mx.OVERRIDES.update({k: v for k, v in overrides.items() if not k.startswith("_")})
    partial = partial_pages({v["file"]: v for v in index.values()})
    partial |= {t for t, s in text.items() if TODO_TPL.search(s) and t != TITLE}
    known = {norm(n) for n in mx.VANILLA}
    known |= {norm(n) for n in json.load(open(os.path.join(ROOT, "data", "tgc_titles.json"), encoding="utf-8"))}

    by_norm = {norm(t): t for t in text}
    redirects = {t: m.group(1).strip() for t, s in text.items() if (m := REDIRECT.match(s))}

    def resolve(name):
        t = by_norm.get(norm(name))
        for _ in range(3):
            if t in redirects:
                t = by_norm.get(norm(redirects[t]), t if t not in redirects else None)
        return t

    def state(title):
        """État d'un titre : None (pas de page), todo, partial, done, game..."""
        t = resolve(title)
        if not t:
            return "terraria" if norm(title) in known else None
        st = mx.status_of(entry_of.get(t))
        if st in ("done", "game", "generic", "terraria") and t in partial:
            return "partial"
        return st

    def link(name):
        t = resolve(name)
        if t and norm(t) != norm(name):
            return "[[%s#%s|%s]]" % (t, name, name)  # nom qui redirige vers une section (Future bosses)
        return "[[%s]]" % t if t else name

    sprite_files = {}
    for f in os.listdir(SPRITES):
        stem, ext = os.path.splitext(f)
        if ext.lower() in (".png", ".gif"):
            sprite_files.setdefault(norm(stem), f)

    def has_sprite(name):
        return norm(name) in sprite_files

    sections = []  # (titre, niveau, lignes)

    # --- Boss ---
    def boss_rows(names):
        rows = []
        for n in names:
            st = state(n)
            rows.append("* %s — %s" % (link(n), STATE.get(st, st or "")))
        return rows

    future = [h.strip() for h in re.findall(r"^===\s*([^=]+?)\s*===\s*$", text.get("Future bosses", ""), re.M)]
    sections.append(("Bosses", 2, []))
    sections.append(("Future bosses", 3, ["The six bosses of the [[Future bosses]] page, summoned with the "
                                           "[[Demon Trophy]]. They are described on that page only."] + boss_rows(future)))
    for rush in ("Ultimate Challenge Rush", "Super Ultimate Final Challenge Rush"):
        s = text.get(rush, "")
        m = re.search(r"==\s*Progression\s*==(.*?)\n\|\}", s, re.S)
        names = []
        for n in ITEM.findall(m.group(1) if m else ""):
            n = n.strip()
            if n and n not in names:
                names.append(n)
        if names:
            sections.append((rush, 3, ["All the bosses of the [[%s]], in order." % rush] + boss_rows(names)))
    listed_bosses = {norm(n) for n in future}
    other_bosses = sorted((t for t, v in entry_of.items() if v.get("kind") == "content"
                           and (v.get("type") or "") in ("Boss", "Superboss", "Challenge", "Mini-Boss", "Miniboss")
                           and state(t) == "todo" and t != "Future bosses"), key=str.lower)
    if other_bosses:
        sections.append(("Other bosses", 3, ['<div style="column-width: 18em;">']
                         + ["* [[%s]]" % t for t in other_bosses] + ["</div>"]))

    # --- Biomes et lieux ---
    biome_pages = set()
    for src in ("Template:Biomes",):
        for n in ITEM.findall(text.get(src, "")) + LINK.findall(text.get(src, "")):
            if resolve(n.strip()):
                biome_pages.add(resolve(n.strip()))
    main = text.get("Calamity Mod Wiki", "")
    m = re.search(r"'''Biomes'''(.*?)'''Subworlds'''(.*?)\{\{flexend\}\}<!--\s*-->\{\{flexend\}\}", main, re.S)
    if m:
        for n in ITEM.findall(m.group(0)):
            if resolve(n.strip()):
                biome_pages.add(resolve(n.strip()))
    # Pages qui se présentent comme un biome ou une dimension (« '''Five Pebbles''' is an surface [[biome]] »)
    intro = re.compile(r"'''[^'\n]+''' is an? [^.\n]{0,60}?\[\[(?:biome|subworld|dimension)s?[\]|]", re.I)
    for t, page in text.items():
        if entry_of.get(t, {}).get("kind") == "content" and not entry_of[t].get("type") and intro.search(page[:3000]):
            biome_pages.add(t)
    biome_rows = []
    for t in sorted(biome_pages, key=str.lower):
        st = state(t)
        if st in ("todo", "partial"):
            biome_rows.append("* [[%s]] — %s" % (t, STATE[st]))
    cited_places = collections.defaultdict(set)
    for t, s in text.items():
        if entry_of.get(t, {}).get("kind") == "changelog":
            continue
        for value in ENV.findall(s):
            parts = LINK.findall(value) or re.split(r",|<br\s*/?>|/| and ", re.sub(r"\{\{[^}]*\}\}", "", value))
            for p in parts:
                p = clean_name(p)
                if len(p) < 3 or resolve(p) or norm(p) in known or "{" in p or "=" in p or p.lower() in VAGUE_PLACES:
                    continue
                cited_places[p].add(t)
    rows = ["Biomes, subworlds and places described by the wiki that the mod does not make yet, or only in part."]
    rows += biome_rows or ["* (none)"]
    rows.append("")
    rows.append("Places named as the home of enemies or bosses, without a page of their own:")
    rows += ["* %s (named on %s)" % (p, ", ".join("[[%s]]" % x for x in sorted(src)[:4]))
             for p, src in sorted(cited_places.items(), key=lambda kv: kv[0].lower())] or ["* (none)"]
    sections.append(("Biomes and places", 2, rows))

    # --- Événements ---
    from gen_events_page import UNIQUE
    candidates = {t for t, v in entry_of.items() if "Events" in (v.get("categories") or [])}
    candidates |= {resolve(n) for _, names in UNIQUE for n in names if resolve(n)}
    events = [t for t in candidates if state(t) in ("todo", "partial") and not (entry_of.get(t, {}).get("type"))]
    sections.append(("Events", 2, ["* [[%s]] — %s" % (t, STATE[state(t)]) for t in sorted(set(events), key=str.lower)]
                     or ["* (none)"]))

    # --- Noms cités sans page : ennemis et objets ---
    enemies = collections.defaultdict(set)
    items = collections.defaultdict(set)
    for t, s in text.items():
        e = entry_of.get(t, {})
        if e.get("kind") == "changelog" or t in NOISE_SOURCES or t.startswith(("User", "Talk")):
            continue
        enemy_page = bool(ENEMY_LISTS.match(t))
        found_enemies = set(NPC_INFOBOX_NAME.findall(s)) | set(SPAWN.findall(s))
        if enemy_page:
            found_enemies |= set(ITEM.findall(s))
        # Paramètre monsters= des modèles {{biome}} / d'événement
        for m in re.finditer(r"^\|\s*(?:monsters|enemies|minibosses)\s*=(.*?)(?=^\|\s*\w+\s*=|^\}\}|\Z)", s, re.M | re.S):
            found_enemies |= set(ITEM.findall(m.group(1)))
        # Sections « Enemies », « Creatures »... d'une page (biomes, événements)
        for m in re.finditer(r"^(=+)\s*([^=\n]*?)\s*\1\s*$\n(.*?)(?=^=+[^=\n]*=+\s*$|\Z)", s, re.M | re.S):
            if re.search(r"enem|creature|mobs|npcs|fauna|wildlife", m.group(2), re.I):
                found_enemies |= set(ITEM.findall(m.group(3)))
        for n in found_enemies:
            n = clean_name(n)
            if n and norm(n) != norm(t):
                enemies[n].add(t)
        for n in set(ITEM.findall(s)) | set(DROP.findall(s)):
            items[clean_name(n)].add(t)

    rush_bosses = {norm(n) for _, lvl, rows in sections for n in re.findall(r"^\* (?:\[\[[^\]]*\|)?([^\]—]+?)(?:\]\])? —", "\n".join(rows), re.M)}

    def missing(name):
        if (len(name) < 3 or resolve(name) or norm(name) in known or norm(name) in rush_bosses
                or re.search(r"[{}=\[\]|%\"“]", name) or name.lower().startswith(("file:", "image:", "any "))
                or re.fullmatch(r"[\d.,\s-]+", name)):
            return False
        if re.fullmatch(r"[A-Z][a-z]+(?:[A-Z][a-z]*)+|[a-z]+", name):  # nom interne (BrimstoneBarrage, frostarcturus)
            return False
        m = re.fullmatch(r"(.+?) (?:Body|Head|Tail|Body Alt|Head Map|Map|Map Icon|\(Phase \d\)|Final Phase \w+)", name)
        return not (m and resolve(m.group(1)))  # morceau ou icône d'un PNJ qui a sa page

    enemies = {n: src for n, src in enemies.items() if missing(n)}
    items = {n: src for n, src in items.items() if missing(n) and n not in enemies}

    def cited_rows(names):
        out = ['<div style="column-width: 24em;">']
        for n in sorted(names, key=str.lower):
            src = sorted(names[n])
            more = " +%d" % (len(src) - 3) if len(src) > 3 else ""
            out.append("* %s <small>(%s%s)</small>" % (n, ", ".join("[[%s]]" % x for x in src[:3]), more))
        out.append("</div>")
        return out

    def grouped_rows(names):
        """Une ligne par page qui cite : celle des pages citantes qui cite le plus de ces noms."""
        weight = collections.Counter(src for srcs in names.values() for src in srcs)
        groups = collections.defaultdict(list)
        for n, srcs in names.items():
            groups[max(sorted(srcs), key=lambda x: weight[x])].append(n)
        return ["* [[%s]] : %s" % (src, ", ".join(sorted(groups[src], key=str.lower)))
                for src in sorted(groups, key=lambda x: (-len(groups[x]), x.lower()))]

    def todo_pages(kinds):
        pages = sorted((t for t, v in entry_of.items() if v.get("kind") == "content" and state(t) == "todo"
                        and kinds(v.get("type") or "")), key=str.lower)
        return ['<div style="column-width: 18em;">'] + ["* [[%s]]" % t for t in pages] + ["</div>"] if pages else ["* (none)"]

    is_enemy = lambda k: "enemy" in k.lower() or k in ("NPC", "Slime", "Aquatic", "Critter")  # noqa: E731
    is_boss = lambda k: k in ("Boss", "Superboss", "Challenge", "Mini-Boss", "Miniboss")  # noqa: E731
    sections.append(("Enemies", 2, []))
    sections.append(("Enemy pages to do", 3, todo_pages(is_enemy)))
    with_sprite = {n: s for n, s in enemies.items() if has_sprite(n)}
    sections.append(("Enemies with a sprite but no page", 3,
                     ["Enemies named by the wiki, whose sprite was uploaded to the Fandom wiki, but without a page "
                      "(pages where they are named in brackets)."] + cited_rows(with_sprite)))
    sections.append(("Enemies with only a name", 3, cited_rows({n: s for n, s in enemies.items() if n not in with_sprite})))

    sections.append(("Items", 2, []))
    sections.append(("Item pages to do", 3, todo_pages(lambda k: bool(k) and not is_enemy(k) and not is_boss(k))))
    with_sprite = {n: s for n, s in items.items() if has_sprite(n)}
    sections.append(("Items with a sprite but no page", 3, ["Grouped by the page that names them."] + grouped_rows(with_sprite)))
    sections.append(("Items with only a name", 3, grouped_rows({n: s for n, s in items.items() if n not in with_sprite})))

    # --- Travail en cours du wiki ---
    rows = ["Pages that the wiki itself marks as unfinished (<nowiki>{{stub}}</nowiki>):", '<div style="column-width: 18em;">']
    rows += ["* [[%s]]" % t for t in sorted((t for t, v in entry_of.items() if v.get("stub") and v.get("kind") == "content"),
                                            key=str.lower)]
    rows.append("</div>")
    scrolls = re.findall(r"^\|\[\[(?!File:)([^\]|]+)\]\]\n\|([^\n]*)", text.get("Scrolls", ""), re.M)
    wip = [(n, e) for n, e in scrolls if re.search(r"\bWIP\b", e)]
    if wip:
        rows.append("")
        rows.append("[[Scrolls]] whose effect is marked « WIP » (no effect yet):")
        rows += ["* [[%s]]%s" % (n, "" if e.strip() == "WIP" else " — " + e.replace("WIP", "").strip()) for n, e in wip]
    other_wip = sorted(t for t, s in text.items() if t not in ("Scrolls", TITLE)
                       and entry_of.get(t, {}).get("kind") == "content"
                       and re.search(r"(^|\|)\s*(WIP|TBA|TBD|Coming soon)\s*($|\|)", s, re.M | re.I))
    if other_wip:
        rows.append("")
        rows.append("Other pages with a value left as WIP, TBA or « coming soon »:")
        rows += ['<div style="column-width: 18em;">'] + ["* [[%s]]" % t for t in other_wip] + ["</div>"]
    sections.append(("Work in progress", 2, rows))

    # --- En partie fait par le mod ---
    rows = ["Pages whose content the mod makes, except for the parts marked like {{Todo|this}} on the page."]
    rows += ['<div style="column-width: 18em;">'] + ["* [[%s]]" % t for t in sorted(partial, key=str.lower)
                                                     if t in text and t != TITLE] + ["</div>"]
    sections.append(("Partly done", 2, rows))

    # --- Autres pages à faire ---
    shown = set(future) | set(other_bosses) | set(events) | {t for t in biome_pages}
    rest = sorted((t for t, v in entry_of.items() if v.get("kind") == "content" and state(t) == "todo"
                   and not v.get("type") and t not in shown), key=str.lower)
    sections.append(("Other pages to do", 2, ["Pages without an infobox (mechanics, places, groups...) that the mod "
                                               "does not make yet."] + ['<div style="column-width: 18em;">']
                     + ["* [[%s]]" % t for t in rest] + ["</div>"]))

    lines = [
        "This page lists everything the wiki describes that the mod does not make yet, or that the wiki itself leaves "
        "unfinished: bosses, biomes, enemies and items without a page or with a page still to do, and work in "
        "progress. These will need more thought before being made. See also [[Other content]].",
        "",
    ]
    for name, level, rows in sections:
        lines.append("%s %s %s" % ("=" * level, name, "=" * level))
        lines.extend(rows)
        lines.append("")
    lines.append("[[Category:Lists]]")
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")

    path = "Main/%s.txt" % TITLE
    if path not in titles:
        titles[path] = TITLE
        with open(os.path.join(WIKI, "index.json"), "w", encoding="utf-8") as f:
            json.dump(titles, f, ensure_ascii=False, indent=0)
    print("%s : ennemis sans page %d (%d avec sprite), objets sans page %d (%d avec sprite), lieux %d, en partie %d"
          % (OUT, len(enemies), sum(1 for n in enemies if has_sprite(n)), len(items),
             sum(1 for n in items if has_sprite(n)), len(cited_places), len(partial)))


if __name__ == "__main__":
    main()
