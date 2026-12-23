"""Pages de wiki/Main dont la syntaxe est mal fermée : accolades, crochets, tableaux, titres, balises.

Usage : python tools/check_wiki_syntax.py      (environ 5 s ; ne modifie rien)
Les pages « .../dpl » (gabarits de ligne du Fandom) sont ouvertes exprès : elles sont ignorées.
"""
import glob
import os
import re

MAIN = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "wiki", "Main")
IGNORED = re.compile(r"<!--.*?-->|<nowiki>.*?</nowiki>|<math>.*?</math>", re.S)
TAGS = ("div", "span", "small", "big", "font", "center", "ref")


def problems(text):
    text = IGNORED.sub("", text)
    for name, opened, closed in (("{{ }}", "{{", "}}"), ("[[ ]]", "[[", "]]")):
        if text.count(opened) != text.count(closed):
            yield f"{name} {text.count(opened)}/{text.count(closed)}"
    opened = len(re.findall(r"^[ \t]*:*[ \t]*\{\|", text, re.M))
    closed = len(re.findall(r"^[ \t]*\|\}(?!\})", text, re.M))
    if opened != closed:
        yield f"tableaux {opened}/{closed}"
    for m in re.finditer(r"^(=+)[^=\n].*?(=+)[ \t]*$", text, re.M):
        if len(m.group(1)) != len(m.group(2)):
            yield "titre " + m.group(0).strip()
    for tag in TAGS:
        opened = len(re.findall(rf"<{tag}\b(?![^>]*/>)", text, re.I))
        closed = len(re.findall(rf"</{tag}\s*>", text, re.I))
        if opened != closed:
            yield f"<{tag}> {opened}/{closed}"


def main():
    count = 0
    for path in sorted(glob.glob(os.path.join(MAIN, "*.txt"))):
        name = os.path.basename(path)[:-4]
        if name.endswith("_dpl"):
            continue
        with open(path, encoding="utf-8") as fh:
            found = list(problems(fh.read()))
        if found:
            count += 1
            print(f"{name} : {' ; '.join(found)}")
    print(f"{count} pages à vérifier")


if __name__ == "__main__":
    main()
