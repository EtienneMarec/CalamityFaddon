"""Objets du mod qu'aucun joueur ne peut obtenir -> reports/sources.md

Part des vraies recettes, butins, boutiques et transformations du jeu (data/ingame_sources_<mode>.json, exportées par
tools/selftest.py --mode all, Common/Debug/ContentDump.cs). Un objet est obtenable s'il a une source directe, ou une recette dont
tous les ingrédients et stations sont obtenables. Les sources écrites en C# (coffres, tuiles, pêche, événements) sont repérées dans
le code : ModContent.ItemType<Classe>() ailleurs que dans une recette ou dans la classe de l'objet.

Usage : python tools/check_sources.py
"""
import glob
import json
import os
import re

from textcache import read

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CALAMITY = os.path.join(ROOT, "OtherMods", "CalamityModPublic")
MODES = ("FullFandom", "CalamityPlus")
# lignes où nommer un objet ne le donne pas au joueur
NOT_A_SOURCE = re.compile(r"AddIngredient|AddRecipeGroup|RecipeGroup|HasItem|\.type\s*[!=]=|useAmmo|AddTile|CountItem|ConsumeItem|"
                          r"ItemID\.Sets|ResearchUnlock|GetSource_Misc|DisplayName\.SetDefault|LegacyName|Expect\(|foreach \((?:int|string) \w+ in new|Request<|TextureAssets|GetInstance|CreateRecipe|HasIngredient|cursorItemIcon")
USE = re.compile(r"ItemType<(?:[\w.]+\.)?(\w+)>")
FIND = re.compile(r'(?:(?:TryFind|Find<ModItem>)\("Calamity(?:Fandom|Mod)/(\w+)"|\bDrop<(\w+)>\()')
TEXT = re.compile(r'"([A-Z][\w\' .,:&-]{3,50})"')
CLASS = re.compile(r"\bclass\s+(\w+)")


def norm(s):
    return re.sub(r"[^a-z0-9]", "", s.lower())


def code_sources(folder, mod):
    """{mod/Classe: "fichier:ligne"} des objets nommés dans le code hors des recettes."""
    found = {}
    # Seulement les dossiers de code : parcourir toute la racine prend des minutes (OtherMods/)
    parts = [os.path.join(ROOT, d, "**", "*.cs") for d in ("Content", "Common")] if folder == ROOT else [os.path.join(folder, "**", "*.cs")]
    for path in sorted(p for part in parts for p in glob.glob(part, recursive=True)):
        rel = os.path.relpath(path, ROOT)
        if os.sep + "Debug" + os.sep in rel:
            continue
        current = ""
        check = None  # retrait d'un contrôle d'auto-test en cours : les objets y sont cités, pas donnés
        for n, line in enumerate(read(path, "utf-8-sig").split("\n"), 1):
            m = CLASS.search(line)
            if m and not line.strip().startswith("//"):
                current = m.group(1)
            indent = len(line) - len(line.lstrip())
            if check is not None:
                if line.strip().startswith("}") and indent <= check:
                    check = None
                continue
            if "ExtraChecks.Add(" in line and line.count("{") > line.count("}") or re.search(r"ExtraChecks\.Add\(\w+ =>\s*$", line):
                check = indent
                continue
            if line.strip().startswith("//") or NOT_A_SOURCE.search(line) and not re.search(r"QuickSpawnItem|Item\.NewItem", line):
                continue
            for text in TEXT.findall(line):  # objets nommés par leur titre (ResolveItem("Flahium Bar"), tableaux)
                found.setdefault(norm(text), f"{rel}:{n}".replace("\\", "/"))
            for cls in [a or b for a, b in FIND.findall(line)] + USE.findall(line):
                if cls != current:
                    found.setdefault(cls, f"{rel}:{n}".replace("\\", "/"))
    return found


def load(mode):
    return json.load(open(os.path.join(ROOT, "data", f"ingame_sources_{mode}.json"), encoding="utf-8-sig"))


def analyse(data, code):
    """(objets obtenables, objets sans aucune source, {objet: ingrédients qui bloquent})."""
    names = data["names"]
    direct = {k for k in names if k.startswith("Terraria/")}  # les objets de Terraria : supposés obtenables
    for group in data["drops"]:
        direct.update(group["items"])
    for shop in data["shops"]:
        direct.update(shop["items"])
    direct.update(k for k in names if k.split("/")[1] in code or norm(names[k]) in code)
    direct.update(k for k in names if k.endswith("Banner"))  # bannières : données par le jeu au fil des ennemis tués
    recipes = {}
    for r in data["recipes"]:
        recipes.setdefault(r["result"], []).append(r)
    stations = data.get("stations", {})
    ok = set(direct)
    changed = True
    while changed:
        changed = False
        for item, options in recipes.items():
            if item not in ok and any(not blocked(r, ok, stations) for r in options):
                ok.add(item)
                changed = True
        for s in data["shimmer"]:
            if s["item"] in ok and s["result"] not in ok:
                ok.add(s["result"])
                changed = True
    hidden = set(data["hidden"])
    lost = [k for k in names if k not in ok and k not in hidden]
    # Recettes infaisables d'objets qui ont une autre source (butin, marchand, ou simple nom cité dans le code : à vérifier)
    dead = {k: sorted({b for r in options for b in blocked(r, ok, stations)}) for k, options in recipes.items()
            if k in ok and k not in hidden and not k.startswith("Terraria/") and all(blocked(r, ok, stations) for r in options)}
    return ok, [k for k in lost if k not in recipes], {k: sorted({b for r in recipes[k] for b in blocked(r, ok, stations)}) for k in lost if k in recipes}, dead


def blocked(recipe, ok, stations):
    groups = [set(g) for g in recipe["groups"]]
    out = []
    for need in recipe["needs"]:
        options = next((g for g in groups if need["item"] in g), {need["item"]})
        if not options & ok:
            out.append(need["item"])
    # Station qu'aucun objet obtenable ne pose (une tuile que rien ne pose est naturelle : autels, eau...)
    for tile in recipe["tiles"]:
        placers = stations.get(tile)
        if placers and not ok.intersection(placers):
            out.append(placers[0])
    return out


# Sources réelles que ce script ne sait pas lire (vérifiées à la main le 22/12) : Shimmer après Moon Lord, Shimmer sanguin,
# blocs posés par la génération du monde
VERIFIED = {"Ferro Claws", "Deadflower", "Sanguined Catarachedrae", "Aether Dirt", "Frozen Ash", "Overgrown Gravel", "Torrefied Tephra"}


def main():
    code = code_sources(ROOT, "CalamityFandom")
    code.update({k: v for k, v in code_sources(CALAMITY, "CalamityMod").items() if k not in code})
    lines = ["# Objets impossibles à obtenir", "", "_Généré par `tools/check_sources.py` après `tools/selftest.py --mode all`._", ""]
    for mode in MODES:
        data = load(mode)
        names = data["names"]
        _, nothing, stuck, dead = analyse(data, code)
        ours = [k for k in nothing if k.startswith("CalamityFandom/") and names[k] not in VERIFIED]
        theirs = [k for k in nothing if k.startswith("CalamityMod/")]
        print(f"{mode} : {len(ours)} objets du mod et {len(theirs)} de Calamity sans source ; {len(stuck)} recettes bloquées ; {len(dead)} infaisables d'objets qui ont une autre source")
        lines += [f"## {mode}", "", f"### Objets du mod sans aucune source ({len(ours)})", ""]
        lines += [f"- {names[k]} (`{k.split('/')[1]}`)" for k in sorted(ours, key=names.get)] + [""]
        lines += [f"### Objets de Calamity sans aucune source ({len(theirs)})", ""]
        lines += [f"- {names[k]} (`{k.split('/')[1]}`)" for k in sorted(theirs, key=names.get)] + [""]
        lines += [f"### Recettes bloquées par un ingrédient sans source ({len(stuck)})", ""]
        lines += [f"- {names[k]} (`{k}`) : {', '.join(names[b] for b in v)}" for k, v in sorted(stuck.items(), key=lambda x: names[x[0]])] + [""]
        lines += [f"### Recettes infaisables d'objets qui ont une autre source ({len(dead)})", "",
                  "Butin, marchand, ou seulement un nom cité dans le code : à vérifier.", ""]
        lines += [f"- {names[k]} (`{k}`) : {', '.join(names[b] for b in v)}" for k, v in sorted(dead.items(), key=lambda x: names[x[0]])] + [""]
    with open(os.path.join(ROOT, "reports", "sources.md"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines))


if __name__ == "__main__":
    main()
