"""Génère WikiData/stats.json : stats des infobox du wiki à appliquer aux objets et PNJ de Calamity.

- Objets : valeurs absolues (dégâts, temps d'utilisation, recul, critique, vitesse, mana, défense, rareté, prix).
- PNJ : ratios wiki / code en mode normal pour la vie et les dégâts (la montée en difficulté de Calamity est
  conservée), défense absolue.
Seules les valeurs nettes sont reprises (« 42 », « 7.5 », « 19% », « {{dv|normal|expert|...}} », « {{value|...}} ») ;
les infobox à paliers (« Tier 1 / Tier 2 », « pre-Astrum Aureus ») sont ignorées.

Modes (décidé avec l'utilisateur le 21/10, voir docs/decisions.md) :
- valeur identique au code de Calamity 2.0.1.005 -> Full Fandom seulement (ce n'est que l'ancien Calamity) ;
- valeur propre au wiki -> tous les modes ;
- écart extrême (> x5) propre au wiki -> selon tools/stats_decisions.json (everywhere / fullOnly) ; s'il n'y figure
  pas encore, Full Fandom seulement en attendant de le trancher avec l'utilisateur ;
- pages listées dans « code » de stats_decisions.json : ignorées ici, gérées en C#.

Usage : python tools/gen_stats.py   (après wiki_index.py)
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, has_mode, load_calamity_classes, pick_mode  # noqa: E402
from gen_baseline import BASELINE, BASELINE_NAME, classes_at, sources_at  # noqa: E402
from calamity_renames import load as load_renames  # noqa: E402

OUT = os.path.join(ROOT, "WikiData", "stats.json")
REPORT = os.path.join(ROOT, "reports", "stats.md")
DECISIONS = os.path.join(ROOT, "tools", "stats_decisions.json")
BOXES = os.path.join(ROOT, "tools", "npc_boxes.json")
MAX_RATIO = 5.0

PLAIN = re.compile(r"^-?[\d,]+(?:\.\d+)?%?$")
DV = re.compile(r"^\{\{\s*dv\s*\|([^{}]*)\}\}$", re.I)
VALUE = re.compile(r"^\{\{\s*value\s*\|([^{}]*)\}\}$", re.I)


def clean(raw):
    return re.sub(r"<!--.*?-->", "", raw or "", flags=re.S).strip()


def life_levels(raw):
    """Vie en Normal, Expert et Revengeance (Death comprise), si la page en donne au moins deux ; la dernière vaut pour la suite."""
    m = DV.match(clean(raw))
    if not m:
        return None
    parts = m.group(1).split("|")
    for i in range(1, len(parts)):
        parts[i] = parts[i].strip() or parts[i - 1]  # valeur absente : la précédente (Sepulcher : « 300,000||345,000 »)
    out = [number(p) for p in parts if p.strip()]
    if len(out) == 1 and not m.group(1).split("|")[0].strip():
        out *= 2  # « {{dv|||280}} » : n'existe qu'en Revengeance (Crown Jewel)
    if len(out) < 2 or None in out:
        return None
    return [int(v) for v in (out + [out[-1]] * 2)[:3]]


def npc_boxes(text):
    """Toutes les infobox de PNJ d'une page : liste de {champ: texte}."""
    out = []
    for m in re.finditer(r"\{\{\s*(?:npc|enemy|boss) infobox", text, re.I):
        depth, i = 0, m.start()
        while i < len(text):
            if text.startswith("{{", i):
                depth, i = depth + 1, i + 2
            elif text.startswith("}}", i):
                depth, i = depth - 1, i + 2
                if not depth:
                    break
            else:
                i += 1
        out.append(parse_fields(text[m.start():i]))
    return out


def parse_fields(box):
    """Champs d'une infobox ; les « | » des modeles et des liens imbriques ne separent rien."""
    inner, parts, depth, last = box[2:-2], [], 0, 0
    for m in re.finditer(r"\{\{|\}\}|\[\[|\]\]|\|", inner):
        if m.group() == "|":
            if depth == 0:
                parts.append(inner[last:m.start()])
                last = m.end()
        else:
            depth += 1 if m.group() in ("{{", "[[") else -1
    parts.append(inner[last:])
    fields = {}
    for part in parts[1:]:
        key, sep, value = part.partition("=")
        if sep:
            fields.setdefault(key.strip().lower(), value.strip())
    return fields


def dv_levels(raw):
    """{{dv|normal|expert|rev|death}} ou nombre simple -> quatre valeurs (boost : voir Template:Difficulty value)."""
    m = re.match(r"\{\{\s*dv\s*\|([^{}]*)\}\}", raw, re.I)
    if not m:
        return [int(raw.replace(",", ""))] * 4
    parts = [p.strip() for p in m.group(1).split("|")]
    boost = next((float(p.split("=")[1]) for p in parts if p.startswith("boost")), None)
    v = [int(p.replace(",", "")) if p else None for p in parts if "=" not in p][:4]
    if boost is not None:
        expert = v[1] if len(v) > 1 and v[1] is not None else v[0] * 2
        return [v[0], expert, int(expert * (1 + boost) + 1e-6), int(expert * (1 + boost * 1.6) + 1e-6)]
    v += [None] * (4 - len(v))
    if v[0] is None:  # n'existe pas en Normal d'apres la page (Cosmic Mine) : moitie de la premiere valeur, comme en Expert
        first = next(x for x in v if x is not None)
        v[0], v[1] = first // 2, v[1] if v[1] is not None else first
    out = []
    for x in v:
        out.append(x if x is not None else out[-1])
    return out


def death_levels(v):
    """Vie : trois valeurs, ou quatre si la page en donne une autre en Death Mode (d'habitude celle de Revengeance)."""
    return v[:3] if v[3] == v[2] else v


def rows(raw):
    """Lignes d'un champ : [(valeur brute, etiquette)]. L'etiquette suit la valeur, ou la precede en gras (« '''Contact:''' »)."""
    v = re.sub(r"\{\{\s*(?:element|defense damage)[^{}]*\}\}", " ", clean(raw), flags=re.I)
    v = re.sub(r"\}\}\s*/\s*\{\{\s*death\s*\|", "|", v, flags=re.I)  # « {{dv|300|600|650}} / {{death|680}} »
    v = re.sub(r"(\d)\s*/\s*\{\{\s*expert\s*\|([\d,]+)\}\}", r"\1|\2", v, flags=re.I)  # « 25 / {{expert|50}} »
    v = re.sub(r"^([\d,]+)\|([\d,]+)$", r"{{dv|\1|\2}}", v.strip())
    v = re.sub(r"\{\{\s*revengeance\s*\|([\d,]+)\}\}", r"{{dv|||\1}}", v, flags=re.I)
    out, title = [], ""
    for line in re.split(r"<br\s*/?>", v):
        line = line.strip()
        m = re.fullmatch(r"'''\s*(.*?)\s*:?\s*'''", line)
        if m:
            title = m.group(1)
            continue
        m = re.match(r"'''\s*(.*?)\s*:?\s*'''\s*(?=\{\{|\d)", line)
        if m:  # titre et valeur sur la meme ligne
            title, line = m.group(1), line[m.end():]
        m = re.match(r"(\{\{\s*dv\s*\|[^{}]*\}\}|\d[\d,]*)\s*(.*)$", line, re.I | re.S)
        if m:
            out.append((m.group(1), (title + " " + m.group(2)).strip()))
    return out


def pick_row(raw, label, contact):
    """Valeur d'une ligne : celle qui porte l'etiquette demandee, le contact pour les degats, sinon la premiere."""
    found = rows(raw)
    if label:
        found = [r for r in found if re.search(rf"\b{label}\b", r[1], re.I) and (not contact or label != "Split" or "Contact" in r[1])]
    elif contact:
        found = [r for r in found if re.search(r"contact|charge", r[1], re.I)] or (found if len(found) == 1 and not found[0][1] else [])
    return dv_levels(found[0][0]) if found else None


def read_boxes(classes, npcs, full_npcs, full_life, full_damage, full_damage2):
    """Boss et serviteurs decrits par les autres infobox d'une page, ou dont les degats ont une ligne par attaque."""
    todo = {k: v for k, v in json.load(open(BOXES, encoding="utf-8")).items() if not k.startswith("_")}
    for title, boxes in todo.items():
        file = os.path.basename(page_path(title))
        with open(page_path(title), encoding="utf-8") as fh:
            found = npc_boxes(fh.read())
        for index, targets in boxes.items():
            fields = {k: pick_mode(v, "fandom") for k, v in found[int(index)].items()}
            for target in targets:
                cls, _, label = target.partition("@")
                skip = set(re.findall(r"-(\w+)", cls))
                second = "+phase2" in cls
                cls = re.match(r"\w+", cls).group()
                assert cls in classes, f"npc_boxes.json : classe inconnue {cls} ({title})"
                damage = pick_row(fields.get("damage"), label, True)
                if damage and any(damage):
                    (full_damage2 if second else full_damage)[cls] = damage
                if second:
                    continue
                text = open(os.path.join(ROOT, classes[cls][0]), encoding="utf-8-sig", errors="replace").read()
                code = npc_code(text)
                if "life" not in skip and "life" in fields:
                    row = next((r for r in rows(fields["life"]) if not label or label != "Split" or "Split" in r[1]), None)
                    if row:
                        full_life[cls] = death_levels(dv_levels(row[0]))
                if "defense" not in skip and "defense" in fields:
                    raw = re.sub(r"\{\{\s*expert\s*\|\s*(\d+)([^{}]*)\}\}", r"\1\2", fields["defense"])
                    defense = pick_row(raw, label, False)
                    if defense and defense[0] != npcs.get(cls, {}).get("defense", code["defense"]):
                        full_npcs.setdefault(cls, {"page": file})["defense"] = defense[0]


# Etiquette d'une ligne -> palier (Common/WikiData/WikiStages.cs) ; la derniere qui convient l'emporte en jeu
STAGES = [(r"pre-|\bTiers? 1\b|^$", ""), (r"Astrum Aureus", "AstrumAureus"), (r"Providence", "Providence"), (r"Cryogen", "Cryogen"),
          (r"Lunatic Cultist", "LunaticCultist"), (r"Moon Lord|Godseeker", "MoonLord"), (r"Hardmode", "Hardmode"),
          (r"Tier 2", "AquaticScourge"), (r"Tier 3", "Polterghast")]


def stage_values(raw, damage):
    """[(palier, valeurs)] d'un champ a paliers ; pour les degats, le contact seulement."""
    found = rows(raw)
    if damage and any(re.search("contact", label, re.I) for _, label in found):
        found = [r for r in found if re.search("contact", r[1], re.I)]
    out = {}
    for value, label in found:
        label = re.sub(r"[()\[\]]|\bcontact\b", "", label, flags=re.I).strip()
        if re.search("Ray Phase", label):  # attaque ou Calamity multiplie deja la defense
            continue
        stage = next((name for pattern, name in STAGES if re.search(pattern, label, re.I)), None)
        if stage is None:
            print("palier inconnu :", label)
            continue
        out.setdefault(stage, dv_levels(value))
    if out and "" not in out:  # ennemi qui n'existe qu'a partir du deuxieme palier de l'Acid Rain
        out[""] = out[next(iter(out))]
    return out


def read_stages(classes):
    """Classe -> liste de paliers {after, life, damage, defense}, dans l'ordre ou ils se debloquent."""
    order = [name for _, name in STAGES]
    result = {}
    for title, boxes in json.load(open(BOXES, encoding="utf-8"))["_stages"].items():
        with open(page_path(title), encoding="utf-8") as fh:
            found = npc_boxes(fh.read())
        for index, targets in boxes.items():
            fields = {k: pick_mode(v, "fandom") for k, v in found[int(index)].items()}
            for target in targets:
                cls, *skip = target.split("-")
                assert cls in classes, f"npc_boxes.json : classe inconnue {cls} ({title})"
                stages = result.setdefault(cls, {})
                for key in ("life", "damage", "defense"):
                    if key in skip or not fields.get(key):
                        continue
                    for name, values in stage_values(fields[key], key == "damage").items():
                        value = values[0] if key == "defense" else death_levels(values) if key == "life" else values
                        if value != [0, 0, 0, 0]:
                            stages.setdefault(name, {}).setdefault(key, value)
    return {cls: [{"after": name, **stages[name]} for name in order if name in stages] for cls, stages in result.items()}


def read_projectiles(classes):
    """« Classe.Attaque » (champ statique <Attaque>Damage de Calamity) -> {palier: degats infliges par difficulte}."""
    result = {}
    for title, boxes in json.load(open(BOXES, encoding="utf-8"))["_projectiles"].items():
        with open(page_path(title), encoding="utf-8") as fh:
            found = npc_boxes(fh.read())
        for index, attacks in boxes.items():
            raw = pick_mode(found[int(index)]["damage"], "fandom")
            for attack, fields in attacks.items():
                values = {}
                for value, label in rows(raw):
                    label = re.sub(r"[()\[\]]", "", label)
                    if not re.search(attack, label, re.I) or attack[0] != "^" and "^" + attack in attacks:
                        continue
                    rest = re.sub(attack, "", label, flags=re.I).strip(" :")
                    stage = next((name for pattern, name in STAGES if name and "pre-" not in rest and re.search(pattern, rest, re.I)), "")
                    values.setdefault(stage, dv_levels(value))
                assert "" in values, f"npc_boxes.json : attaque introuvable {attack} ({title})"
                for field in fields:
                    assert field.split(".")[0] in classes and field not in result, field
                    result[field] = [{"after": name, "damage": v} for name, v in values.items()]
    return result


def page_path(title):
    return os.path.join(ROOT, "wiki", "Main", re.sub(r"[:/]", "_", title.replace("'", "_s")).replace(", ", "_ ").replace("(", "_").replace(")", "_") + ".txt")


def number(raw):
    """Valeur nette (mode normal pour {{dv}}), sinon None."""
    v = clean(raw)
    m = DV.match(v)
    if m:
        v = m.group(1).split("|")[0].strip()
    if not PLAIN.match(v):
        return None
    return float(v.replace(",", "").rstrip("%"))


def sell_copper(raw):
    m = VALUE.match(clean(raw))
    if not m:
        return None
    parts = [p.strip() or "0" for p in m.group(1).split("|")]
    if not all(re.fullmatch(r"\d+", p) for p in parts):
        return None
    parts = (parts + ["0"] * 4)[:4]
    p, g, s, c = (int(x) for x in parts)
    return p * 1_000_000 + g * 10_000 + s * 100 + c


def literal(text, pattern):
    m = re.search(pattern, text)
    return float(m.group(1)) if m else None


def power(text, field):
    """Puissance d'un outil : nombre ou constante de la classe (Crystyl Crusher, Spadefish)."""
    m = re.search(rf"\bItem\.{field}\s*=\s*(\w+)\s*;", text)
    if not m or m.group(1).isdigit():
        return float(m.group(1)) if m else None
    return literal(text, rf"\b{m.group(1)}\s*=>?\s*(\d+)\s*;")


def own_crit(text):
    """Critique ajouté par l'arme elle-même en plus de Item.crit (Aquashard Shotgun : +6), à ne pas compter deux fois."""
    return literal(text, r"ModifyWeaponCrit\(Player player, ref float crit\)\s*=>\s*crit\s*\+=\s*(\d+)f?\s*;") or 0


def item_code(text):
    return {
        "damage": literal(text, r"\bItem\.damage\s*=\s*(\d+)\s*;"),
        "useAnimation": literal(text, r"\bItem\.useAnimation\s*=\s*(?:Item\.useTime\s*=\s*)?(\d+)\s*;")
                        or literal(text, r"\bItem\.useTime\s*=\s*Item\.useAnimation\s*=\s*(\d+)\s*;"),
        "knockBack": literal(text, r"\bItem\.knockBack\s*=\s*(\d+(?:\.\d+)?)f?\s*;"),
        "crit": literal(text, r"\bItem\.crit\s*=\s*(\d+)\s*;"),
        "shootSpeed": literal(text, r"\bItem\.shootSpeed\s*=\s*(\d+(?:\.\d+)?)f?\s*;"),
        "mana": literal(text, r"\bItem\.mana\s*=\s*(\d+)\s*;"),
        "defense": literal(text, r"\bItem\.defense\s*=\s*(\d+)\s*;"),
        "pick": power(text, "pick"),
        "hammer": power(text, "hammer"),
        "axe": (lambda a: a and a * 5)(power(text, "axe")),
    }


def npc_code(text):
    life = literal(text, r"LifeMaxNERB\(\s*(\d+)") or literal(text, r"\bNPC\.lifeMax\s*=\s*(?:[^;?\n]+\?\s*\d+\s*:\s*)?(\d+)\s*;")
    return {
        "life": life,
        "damage": literal(text, r"\bNPC\.damage\s*=\s*(\d+)\s*;"),
        "defense": literal(text, r"\bNPC\.defense\s*=\s*(\d+)\s*;"),
    }


# Champ C# -> champ d'infobox du wiki
ITEM_WIKI_FIELD = {"damage": "damage", "useAnimation": "use", "knockBack": "knockback", "crit": "critical",
                   "shootSpeed": "velocity", "mana": "mana", "defense": "defense", "rare": "rare", "value": "sell",
                   "pick": "pick", "hammer": "hammer", "axe": "axe"}


def item_value(k, raw):
    """Valeur C# d'un champ d'objet à partir du texte de l'infobox (mêmes conversions que pour le cas général)."""
    if k == "value":
        copper = sell_copper(raw)
        return None if copper is None else copper * 5
    v = number(raw)
    if v is not None and k == "crit":
        v = max(0.0, v - 4)
    return v


def to_game(k, value):
    """Valeur du wiki -> valeur en jeu. Des dégâts entre 0 et 1 (Stormjaw Staff : 0,1) deviennent 1 : à 0, l'arme ne fait
    plus rien et Terraria retire la ligne « Damage » de l'infobulle, ce qui dérange les lignes ajoutées par Calamity
    (test du 22/10, [technique])."""
    if k in ("knockBack", "shootSpeed"):
        return value
    if k == "damage" and 0 < value < 1:
        return 1
    return int(value)


def extreme(wiki, code):
    if code is None or wiki is None:
        return False
    if code == 0 or wiki == 0:
        return code != wiki and max(code, wiki) > 5
    r = wiki / code
    return r > MAX_RATIO or r < 1 / MAX_RATIO


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    classes = load_calamity_classes()
    decisions = json.load(open(DECISIONS, encoding="utf-8"))
    everywhere, full_only, by_code = (set(decisions.get(k, [])) for k in ("everywhere", "fullOnly", "code"))

    # Code de Calamity à l'abandon du wiki : une valeur du wiki identique n'est que « l'ancien Calamity »
    old_classes = classes_at(BASELINE)
    old_texts = sources_at(BASELINE, [path for _, path in old_classes.values()])
    old_name = {r["new"]: r["old"] for r in load_renames() if r["new"] != r["old"]}  # classe renommée depuis

    items, npcs, full_items, full_npcs, full_life = {}, {}, {}, {}, {}
    era, pending, decided, unverified, explicit = [], [], [], [], []
    full_only_fields = []  # champs « Full Fandom seulement » par règle : à écrire en {{mode}} (tools/apply_modes.py)

    def place(cls, page, k, value, target, layer_all, layer_full):
        layer = layer_full if target == "full" else layer_all
        layer.setdefault(cls, {"page": page["file"]})[k] = value

    for page in sorted(index.values(), key=lambda p: p["title"]):
        # Classified as "group" because of its redirects (its three buffs), but the page describes a single item
        single = page.get("title") == "Phantomic Soul Artifact"
        if page.get("status") not in ("official", "renamed") and not single or not page.get("fields"):
            continue
        if page["title"] in by_code:
            continue  # comportement géré dans le code C# (ex. Ravager / Meatmetal Sans)
        raw_fields = page["fields"]
        f = {k: pick_mode(v, "plus") for k, v in raw_fields.items()}
        for match in page.get("calamity", []):
            cls = match["class"]
            if cls not in classes or cls == "PolterPhantom":  # clone du Polterghast : sa propre infobox (npc_boxes.json)
                continue
            path, kind = classes[cls]
            # Une infobox de PNJ ne s'applique qu'à un ModNPC, une infobox d'objet qu'à un ModItem
            box = page.get("infobox", "")
            if (kind == "ModItem") != box.startswith("item"):
                continue
            text = open(os.path.join(ROOT, path), encoding="utf-8-sig", errors="replace").read()
            old_text = old_texts.get(old_classes.get(cls, old_classes.get(old_name.get(cls), (None, None)))[1])

            def target_for(k, w, c, o):
                """« full » (Full Fandom seulement) ou « all » (tous les modes) : voir docs/decisions.md."""
                if o is not None and abs(o - w) < 1e-6:
                    era.append((page["title"], cls, k, w, c))
                    full_only_fields.append({"file": page["file"], "title": page["title"], "class": cls, "kind": kind,
                                             "field": k, "wiki": w, "code": c, "why": "valeur 2022"})
                    return "full"
                if k in ("damage", "useAnimation", "mana", "defense", "life") and extreme(w, c):
                    if page["title"] in everywhere:
                        decided.append((page["title"], cls, k, w, c, "tous les modes"))
                        return "all"
                    if page["title"] in full_only:
                        decided.append((page["title"], cls, k, w, c, "Full Fandom seulement"))
                        full_only_fields.append({"file": page["file"], "title": page["title"], "class": cls, "kind": kind,
                                                 "field": k, "wiki": w, "code": c, "why": "décision"})
                    else:
                        pending.append((page["title"], cls, k, w, c))
                    return "full"
                return "all"

            if kind == "ModItem":
                code = item_code(text)
                old = item_code(old_text) if old_text else {}
                wiki = {
                    "damage": number(f.get("damage")),
                    "useAnimation": number(f.get("use")),
                    "knockBack": number(f.get("knockback")),
                    "crit": (lambda c: None if c is None else max(0.0, c - 4 - own_crit(text)))(number(f.get("critical"))),
                    "shootSpeed": number(f.get("velocity")),
                    "mana": number(f.get("mana")),
                    "defense": number(f.get("defense")),
                    # Puissance d'un outil : seulement si l'objet de Calamity en est un
                    "pick": number(f.get("pick")) if code["pick"] else None,
                    "hammer": number(f.get("hammer")) if code["hammer"] else None,
                    # Hache : seulement si la page la donne par mode (le jeu l'affiche par pas de 5 %)
                    "axe": number(f.get("axe")) if has_mode(raw_fields.get("axe")) else None,
                    "rare": number(f.get("rare")),
                }
                # Stats de combat seulement pour ce qui se manie (les blocs ont un « use » sans intérêt)
                kind_of_item = (page.get("type") or "").strip().lower()
                if kind_of_item == "covering" and code["damage"]:
                    for k in ("useAnimation", "knockBack", "crit", "shootSpeed", "mana"):
                        wiki[k] = None  # accessoire qui frappe (Mutated Truffle) : ses dégâts seulement
                elif kind_of_item not in ("weapon", "tool", "ammunition"):
                    for k in ("damage", "useAnimation", "knockBack", "crit", "shootSpeed", "mana"):
                        wiki[k] = None
                copper = sell_copper(f.get("sell"))
                if copper is not None:
                    wiki["value"] = copper * 5
                for k, w in wiki.items():
                    if w is None:
                        continue
                    c = code.get(k)
                    raw = raw_fields.get(ITEM_WIKI_FIELD[k])
                    if has_mode(raw):
                        # {{mode|Full Fandom|Calamity++}} : décision écrite sur la page, prioritaire sur les règles
                        explicit.append((page["title"], cls, k))
                        if c is None or abs(c - w) > 1e-6:
                            items.setdefault(cls, {"page": page["file"]})[k] = to_game(k, w)
                        full = item_value(k, pick_mode(raw, "fandom"))
                        if full is not None and abs(full - w) > 1e-6:
                            full_items.setdefault(cls, {"page": page["file"]})[k] = to_game(k, full)
                        continue
                    if c is not None and abs(c - w) < 1e-6:
                        continue  # identique au code : rien à faire
                    if c is None and k in ("damage", "useAnimation"):
                        unverified.append((page["title"], cls, k, w))
                    value = to_game(k, w)
                    place(cls, page, k, value, target_for(k, w, c, old.get(k)), items, full_items)

            elif kind == "ModNPC":
                code = npc_code(text)
                old = npc_code(old_text) if old_text else {}
                by_level = life_levels(pick_mode(raw_fields.get("life"), "fandom"))
                if by_level:
                    full_life[cls] = by_level
                for k in ("life", "damage"):
                    # The page gives one damage per phase: Common/NPCs/HiveMindDamage.cs
                    if cls == "HiveMind" and k == "damage":
                        continue
                    w, c = number(f.get(k)), code.get(k)
                    if has_mode(raw_fields.get(k)) and w is not None and c:
                        explicit.append((page["title"], cls, k))
                        if abs(w - c) > 1e-6:
                            npcs.setdefault(cls, {"page": page["file"]})[k + "Ratio"] = round(w / c, 4)
                        full = number(pick_mode(raw_fields.get(k), "fandom"))
                        if full is not None and abs(full - w) > 1e-6:
                            full_npcs.setdefault(cls, {"page": page["file"]})[k + "Ratio"] = round(full / c, 4)
                        continue
                    if w is None or c is None or c == 0 or abs(w - c) < 1e-6:
                        continue
                    place(cls, page, k + "Ratio", round(w / c, 4), target_for(k, w, c, old.get(k)), npcs, full_npcs)
                w, c = number(f.get("defense")), code.get("defense")
                if has_mode(raw_fields.get("defense")) and w is not None:
                    explicit.append((page["title"], cls, "defense"))
                    if c is None or abs(w - c) > 1e-6:
                        npcs.setdefault(cls, {"page": page["file"]})["defense"] = int(w)
                    full = number(pick_mode(raw_fields.get("defense"), "fandom"))
                    if full is not None and abs(full - w) > 1e-6:
                        full_npcs.setdefault(cls, {"page": page["file"]})["defense"] = int(full)
                elif w is not None and (c is None or abs(w - c) > 1e-6):
                    place(cls, page, "defense", int(w), target_for("defense", w, c, old.get("defense")), npcs, full_npcs)

    full_damage, full_damage2 = {}, {}
    read_boxes(classes, npcs, full_npcs, full_life, full_damage, full_damage2)

    # Segments de ver (et variantes) qui reprennent le nom d'un autre PNJ (GetText("NPCs.XHead.DisplayName")) : même
    # ratio de vie que lui. Sinon le corps garde sa vie d'origine et la tête, qui s'aligne sur le segment suivant,
    # apparaît avec 5 000 PV sur 350 000 (Desert Scourge, passe 1.6).
    shares_name, code_life = {}, {}
    for cls, (path, kind) in classes.items():
        if kind != "ModNPC":
            continue
        text = open(os.path.join(ROOT, path), encoding="utf-8-sig", errors="replace").read()
        m = re.search(r'GetText\("NPCs\.(\w+)\.DisplayName"\)', text)
        if m and m.group(1) != cls:
            shares_name[cls] = m.group(1)
            code_life[cls] = npc_code(text)["life"]
    def near(cls, owner):
        """Vie de la tête / vie du segment dans le code, si elles sont presque égales (segment qui la suit), sinon None."""
        path = classes.get(owner, (None,))[0]
        if not path or not re.search(r"Body|Tail|Arm|Segment|Serpent\d", cls):
            return None
        head = npc_code(open(os.path.join(ROOT, path), encoding="utf-8-sig", errors="replace").read())["life"]
        if code_life[cls] == head:
            return 1
        return head / code_life[cls] if code_life[cls] and head and abs(code_life[cls] / head - 1) <= 0.3 else None

    for layer in (npcs, full_npcs):
        for cls, owner in shares_name.items():
            ratio = layer.get(owner, {}).get("lifeRatio")
            if ratio is not None and "lifeRatio" not in layer.get(cls, {}):
                layer.setdefault(cls, {"page": layer[owner]["page"]})["lifeRatio"] = round(ratio * (near(cls, owner) or 1), 5)

    for cls, owner in shares_name.items():
        # Un segment dont le code donne presque la même vie que la tête la suit ; une variante avec sa propre vie la garde
        if owner in full_life and near(cls, owner):
            full_life.setdefault(cls, full_life[owner])

    with open(os.path.join(ROOT, "data", "stats_full_only.json"), "w", encoding="utf-8") as fh:
        json.dump(full_only_fields, fh, ensure_ascii=False, indent=0)

    stages = read_stages(classes)
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    with open(OUT, "w", encoding="utf-8") as fh:
        json.dump({"_generated_by": "tools/gen_stats.py", "items": items, "npcs": npcs,
                   "fullItems": full_items, "fullNpcs": full_npcs, "fullLife": full_life,
                   "fullDamage": full_damage, "fullDamagePhase2": full_damage2, "fullStages": stages, "fullProjectiles": read_projectiles(classes)}, fh, indent=1, ensure_ascii=False)

    def fmt(v):
        return "-" if v is None else f"{v:g}"

    def table(rows, extra=None):
        head = "| Page | Classe | Champ | Wiki | Code actuel |" + (f" {extra} |" if extra else "")
        lines = [head, "|" + "---|" * (head.count("|") - 1)]
        for r in rows:
            t, cls, k, w, c = r[:5]
            lines.append(f"| {t} | {cls} | {k} | {fmt(w)} | {fmt(c)} |" + (f" {r[5]} |" if extra else ""))
        return "\n".join(lines) + "\n"

    with open(REPORT, "w", encoding="utf-8") as fh:
        fh.write("# Stats du wiki appliquées\n\n_Généré par `tools/gen_stats.py`._ Règles : `docs/decisions.md`, section « Stats ».\n\n")
        fh.write(f"- Tous les modes : {len(items)} objets et {len(npcs)} PNJ (`items` / `npcs` de `WikiData/stats.json`).\n")
        fh.write(f"- Full Fandom en plus : {len(full_items)} objets et {len(full_npcs)} PNJ (`fullItems` / `fullNpcs`).\n")
        fh.write(f"- {len(era)} valeurs identiques à Calamity {BASELINE_NAME} : Full Fandom seulement (ce n'est que l'ancien Calamity).\n")
        fh.write(f"- {len(decided)} écarts extrêmes tranchés avec l'utilisateur (`tools/stats_decisions.json`).\n")
        fh.write(f"- **{len(pending)} écarts extrêmes (> x{MAX_RATIO:g}) à trancher** : Full Fandom seulement en attendant.\n")
        fh.write(f"- {len(explicit)} valeurs fixées sur les pages de wiki/ avec {{{{mode|Full Fandom|Calamity++}}}}.\n")
        fh.write(f"- Gérés dans le code : {', '.join(sorted(by_code)) or 'aucun'}.\n\n")
        fh.write("## Écarts extrêmes à trancher\n\n" + (table(pending) if pending else "Aucun.\n"))
        fh.write("\n## Écarts extrêmes tranchés\n\n" + table(decided, "Où"))
        fh.write(f"\n## Valeurs de Calamity {BASELINE_NAME} (Full Fandom seulement)\n\n" + table(era))
        fh.write("\n## Appliqué sans comparaison possible\n\n| Page | Classe | Champ | Wiki |\n|---|---|---|---|\n")
        for t, cls, k, w in unverified:
            fh.write(f"| {t} | {cls} | {k} | {fmt(w)} |\n")
    print(f"tous modes : {len(items)} objets, {len(npcs)} PNJ ; Full en plus : {len(full_items)} objets, {len(full_npcs)} PNJ ; "
          f"{len(era)} valeurs 2022 ; {len(decided)} extrêmes tranchés ; {len(pending)} à trancher")


if __name__ == "__main__":
    main()
