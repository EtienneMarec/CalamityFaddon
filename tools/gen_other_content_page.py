"""Page « Other content » de wiki/ (12/12) : les pages de contenu qu'aucun lien ne relie à l'accueil (en suivant les
liens et les modèles des pages, comme un lecteur qui clique), rangées par type d'infobox. Sans elle, ces pages ne se
trouvent que par la recherche.

Ne sont pas listées : sous-pages (« X/dpl », « Recipes/... », « Master Template Items/... »), homonymies, pages
d'utilisateurs. La page elle-même est reliée depuis l'accueil (section Mechanics) ; elle est ignorée du parcours, pour
que la relancer donne la même liste, comme Unfinished content (tools/gen_unfinished_page.py).

Usage : python tools/gen_other_content_page.py   (réécrit wiki/Main/Other content.txt)
"""
import collections
import json
import os
import re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WIKI = os.path.join(ROOT, "wiki")
TITLE = "Other content"
OUT = os.path.join(WIKI, "Main", TITLE + ".txt")
START = "Calamity Mod Wiki"

LINK = re.compile(r"\[\[(?!File:|Image:|Category:|tgc:|wikipedia:|w:)([^|\]#]+)", re.I)
ITEM = re.compile(r"\{\{\s*(?:item|eicons|ilink|npc)\s*\|([^|}]+)", re.I)
TPL = re.compile(r"\{\{\s*([^|{}#:]+?)\s*[|}]")
REDIRECT = re.compile(r"\s*#REDIRECT\s*\[\[([^\]|#]+)", re.I)

# Types d'infobox regroupés sous un même titre de section
GROUPS = {
    "Covering": "Coverings", "Coverings": "Coverings", "Armor": "Armor",
    "Enemy": "Enemies", "Flying Enemy": "Enemies", "Undead Enemy": "Enemies", "Boss": "Bosses",
    "Crafting material": "Crafting materials", "Soul": "Crafting materials",
    "Weapon": "Weapons", "Ammunition": "Ammunition", "Tool": "Tools",
    "Potion": "Potions", "Debuff": "Buffs and debuffs", "Buff": "Buffs and debuffs",
    "Block": "Blocks and walls", "Wall": "Blocks and walls", "Furniture": "Furniture", "Background Object": "Furniture",
    "Summoning": "Summons", "Pet Summon": "Summons", "Mount Summon": "Summons",
}


def norm(s):
    return re.sub(r"[^a-z0-9]", "", s.replace("_", " ").lower())


def main():
    titles = json.load(open(os.path.join(WIKI, "index.json"), encoding="utf-8"))
    text = {}
    for path, title in titles.items():
        try:
            text[title] = open(os.path.join(WIKI, path), encoding="utf-8").read()
        except OSError:
            pass
    by_norm = {norm(t): t for t in text}
    redirects = {t: m.group(1).strip() for t, s in text.items() if (m := REDIRECT.match(s))}

    def targets(t):
        s = text.get(t, "")
        return set(LINK.findall(s)) | {x for x in ITEM.findall(s) if "=" not in x}

    def templates(t):
        return {"Template:" + x.strip() for x in TPL.findall(text.get(t, ""))}

    cache = {}

    def template_links(t, depth=0):
        if t in cache or depth > 3:
            return cache.get(t, set())
        cache[t] = set()
        links = set(targets(t))
        for sub in templates(t):
            if norm(sub) in by_norm:
                links |= template_links(by_norm[norm(sub)], depth + 1)
        cache[t] = links
        return links

    seen = {START, TITLE, "Unfinished content"}  # cette page lie tout ce qui est à faire : ignorée aussi
    queue = collections.deque([START])
    while queue:
        t = queue.popleft()
        links = set(targets(t))
        for tp in templates(t):
            if norm(tp) in by_norm:
                links |= template_links(by_norm[norm(tp)])
        for link in links:
            k = by_norm.get(norm(link))
            if not k:
                continue
            for k2 in (k, by_norm.get(norm(redirects[k])) if k in redirects else None):
                if k2 and k2 not in seen and not k2.startswith("Template:"):
                    seen.add(k2)
                    queue.append(k2)

    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    sections = collections.defaultdict(list)
    for v in index.values():
        title = v.get("title", "")
        if v.get("kind") != "content" or title in seen or "/" in title or "(disambiguation)" in title or title.startswith("User"):
            continue
        kind = v.get("type") or ""
        if kind:
            section = GROUPS.get(kind, "Other items")
        elif "list" in title.lower() or title.lower().startswith("list"):
            section = "Lists"
        else:
            section = "Other pages"
        sections[section].append(title)

    order = ["Bosses", "Enemies", "Weapons", "Ammunition", "Tools", "Armor", "Coverings", "Potions", "Buffs and debuffs",
             "Summons", "Crafting materials", "Blocks and walls", "Furniture", "Other items", "Lists", "Other pages"]
    lines = [
        "This page lists the pages of the wiki that no other page links to from the [[Calamity Mod Wiki|main page]], "
        "sorted by the type of their infobox, so that they can still be found without the search bar.",
        "",
    ]
    total = 0
    for name in order:
        pages = sorted(sections.get(name, []), key=str.lower)
        if not pages:
            continue
        total += len(pages)
        lines.append("== %s ==" % name)
        lines.append('<div style="column-width: 16em;">')
        lines.extend("* [[%s]]" % p for p in pages)
        lines.append("</div>")
        lines.append("")
    lines.append("[[Category:Lists]]")
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")

    path = "Main/%s.txt" % TITLE
    if path not in titles:
        titles[path] = TITLE
        with open(os.path.join(WIKI, "index.json"), "w", encoding="utf-8") as f:
            json.dump(titles, f, ensure_ascii=False, indent=0)
    print("%s : %d pages en %d sections" % (OUT, total, sum(1 for n in order if sections.get(n))))


if __name__ == "__main__":
    main()
