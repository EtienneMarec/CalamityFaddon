"""Compare les arbres de craft du wiki (pages « <Objet>/Crafting tree ») aux recettes appliquées en jeu.

Diagnostic seulement (phase finale de docs/ROADMAP.md) : rien n'est modifié, le rapport va dans
reports/crafting_trees.md. Pour chaque arbre : objets fabriqués de l'arbre dont la recette (WikiData/recipes.json)
demande un ingrédient absent de l'arbre, ou une autre quantité, et objets de l'arbre qu'aucune de ces recettes ne
demande. Un nœud « | CLÉ = {{item|Objet}} × N » donne l'objet et la quantité ; les {{item|mode=image|...}} entre
parenthèses (sources, stations) ne comptent pas comme ingrédients.
"""
import json
import os
import re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MAIN = os.path.join(ROOT, "wiki", "Main")
NODE = re.compile(r"^\|\s*(\w+)\s*=\s*(.*?)(?=^\|\s*\w+\s*=|^\}\}|\Z)", re.M | re.S)
ITEM = re.compile(r"\{\{item\|([^{}]*)\}\}(\s*[×xX*]\s*([\d,]+))?", re.I)


def norm(s):
    return re.sub(r"[^a-z0-9]", "", s.lower())


def item_name(params):
    """Nom d'un {{item|...}} (premier paramètre sans « = »), ou None si c'est une image (mode=image)."""
    parts = [p.strip() for p in params.split("|")]
    if any(re.fullmatch(r"mode\s*=\s*image", p) for p in parts):
        return None
    names = [p for p in parts if "=" not in p and p]
    return names[0] if names else None


def tree_nodes(text):
    """(objet, quantité) de chaque nœud du diagramme."""
    nodes = []
    for key, body in NODE.findall(text):
        if key.endswith(("_cols", "_rows")) or "crafting tree" in body.lower():
            continue
        for m in ITEM.finditer(body):
            name = item_name(m.group(1))
            if name:
                nodes.append((name, int(m.group(3).replace(",", "")) if m.group(3) else 1))
                break
    return nodes


def main():
    data = json.load(open(os.path.join(ROOT, "WikiData", "recipes.json"), encoding="utf-8"))
    aliases = {norm(k): v for k, v in data.get("aliases", {}).items()}
    groups = {norm(k) for k in data.get("groups", {})}
    stations = {norm(s) for r in data["recipes"] for s in r["stations"]}
    by_result = {}
    for r in data["recipes"]:
        by_result.setdefault(norm(r["result"]), []).append(r)
    titles = json.load(open(os.path.join(ROOT, "wiki", "index.json"), encoding="utf-8"))

    def canon(name):
        n = norm(name)
        return norm(aliases[n]) if n in aliases else n

    out = ["# Arbres de craft du wiki comparés aux recettes appliquées", "",
           "_Généré par `tools/check_crafting_trees.py` (diagnostic de la phase finale, rien n'est modifié)._", ""]
    total = 0
    for path in sorted(p for p in os.listdir(MAIN) if p.endswith("_Crafting tree.txt")):
        title = titles.get("Main/" + path, path[:-4]).split("/")[0]
        text = open(os.path.join(MAIN, path), encoding="utf-8").read()
        if text.lstrip().lower().startswith("#redirect"):
            continue
        nodes = tree_nodes(text)
        # Renvois vers l'arbre d'un autre objet : présent, détaillé sur sa propre page
        linked = {canon(m) for m in re.findall(r"\[\[([^\]|/]+)/Crafting tree", text)} - {canon(title)}
        qty = {}
        for name, q in nodes:
            qty.setdefault(canon(name), set()).add(q)
        present = set(qty) | linked
        for n in linked:
            qty.setdefault(n, set())
        issues, used, seen = [], {canon(title)} | linked, set(linked)
        # Quantités de l'arbre = totaux pour un objet final (20 Sea Prism -> 100 Prism Shard) : on les recalcule
        todo, done = [(canon(title), 1)], set()
        while todo:
            res, need = todo.pop()
            if (res, need) in done or res in linked or res not in by_result:
                continue
            done.add((res, need))
            seen.add(res)
            best = None
            for r in by_result[res]:
                crafts = -(-need // max(1, r.get("amount", 1)))
                found = []
                for ing in r["ingredients"]:
                    alts = [canon(i) for i in ing["items"]]
                    hit = next((a for a in alts if a in present), None)
                    want = ing["stack"] * crafts
                    if hit is None:
                        if not any(a in groups or a.startswith("any") for a in alts):
                            found.append(f"{r['result']} : {ing['stack']} {ing['items'][0]} absent de l'arbre")
                    elif qty[hit] and want not in qty[hit]:
                        found.append(f"{r['result']} : {ing['items'][0]} × {want} en jeu, "
                                     f"× {'/'.join(map(str, sorted(qty[hit])))} sur l'arbre")
                if best is None or len(found) < len(best[1]):
                    best = (r, found, crafts)
            r, found, crafts = best
            issues += [f for f in found if f not in issues]
            for ing in r["ingredients"]:
                for a in (canon(i) for i in ing["items"]):
                    used.add(a)
                    if a in present:
                        todo.append((a, ing["stack"] * crafts))
        extra = sorted({name for name, _ in nodes if canon(name) not in used and canon(name) not in stations
                        and canon(name) not in seen})
        if not issues and not extra:
            continue
        total += 1
        out += [f"## {title}", ""]
        out += [f"- {i}" for i in issues]
        if extra:
            out.append("- Sur l'arbre mais demandé par aucune recette en jeu : " + ", ".join(extra))
        out.append("")
    out.insert(4, f"{total} arbres avec des écarts.\n")
    os.makedirs(os.path.join(ROOT, "reports"), exist_ok=True)
    with open(os.path.join(ROOT, "reports", "crafting_trees.md"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(out))
    print(f"{total} arbres avec des écarts -> reports/crafting_trees.md")


if __name__ == "__main__":
    main()
