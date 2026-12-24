"""Extrait le butin des infobox de PNJ du wiki vers WikiData/loot.json.

Formats rencontrés dans les infobox (paramètres sans nom, dans l'ordre) :
  | Objet | 7-14 | 100%                              -> objet, quantité, chance
  | custom | {{item|Objet|note=(Post-Golem)}} | 10%  -> objet avec condition écrite en note
  | custom | {{item|Treasure Bag (Crabulon)|...}}     -> sans chance : objet seulement cité (« listed » : sac, relique),
                                                        pas ajouté mais pas retiré en Full Fandom
  | group | One of the following 5 items... | 5     -> les 5 entrées suivantes forment un groupe
Quantités et chances en {{dv|normal|expert|...}} : valeur du mode normal, et valeur Expert (minExpert, maxExpert,
chanceExpert) quand elle diffère. Page « Treasure Bag » : contenu de chaque sac (« bags »).
L'application en jeu (Common/WikiData/WikiLoot.cs) est additive : seuls les objets que le PNJ ne lâche pas déjà sont
ajoutés, et les entrées avec une note de condition ne sont pas appliquées (listées dans le rapport).

Usage : python tools/gen_loot.py   (après wiki_index.py)
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, OUR_MAIN, INFOBOX_RE, extract_template, has_mode, pick_mode  # noqa: E402
import crate_loot  # noqa: E402
from gen_recipes import split_all, clean_name, redirect_aliases  # noqa: E402

OUT = os.path.join(ROOT, "WikiData", "loot.json")
NOTE = "@@note:"  # marqueur d'une condition « note=... » placée entre deux paramètres
REPORT = os.path.join(ROOT, "reports", "loot.md")
# Page « Treasure Bag » : tableau d'un boss, objet, ligne, cellule
TABLE_RE = r'\{\|\s*class="terraria"\s*id="([^"]+)"(.*?)\n\|\}'
ITEM_RE = r"\{\{\s*item\s*\|([^|}]+)[^}]*\}\}"
ROW_RE = r"\n\|-[^\n]*"
CELL_RE = r"\|\||\n\|"


def first_dv(raw, expert=False):
    """Valeur du mode normal d'un {{dv|normal|expert|...}} ; avec expert=True, celle de l'Expert (vide = la même)."""
    raw = re.sub(r"<!--.*?-->", "", raw or "", flags=re.S).strip()
    # « 25-68/{{expert|37-120}} » : valeur normale, puis valeur Expert (War Arrow, Warglaive)
    m = re.match(r"^([^{}/]+?)\s*/\s*\{\{\s*expert\s*\|([^{}]*)\}\}$", raw, re.I)
    if m:
        return (m.group(2) if expert else m.group(1)).strip()
    m = re.match(r"^\{\{\s*dv\s*\|([^{}]*)\}\}", raw, re.I)
    if not m:
        return raw
    values = [v.strip() for v in m.group(1).split("|")]
    return values[1] if expert and len(values) > 1 and values[1] else values[0]


INT_MAX = 2**31 - 1

def parse_qty(raw, expert=False):
    v = first_dv(raw, expert).replace(",", "")
    m = re.fullmatch(r"(\d+)\s*(?:[-–]\s*(\d+))?", v)
    if not m:
        return None
    # Bornées à un entier 32 bits (WikiLoot lit des int) : une page vandalisée (Amazon Prime : 22 milliards de Delicious
    # Meat) empêchait le mod de se charger (12/12)
    lo = min(int(m.group(1)), INT_MAX)
    return lo, min(int(m.group(2) or lo), INT_MAX)


def parse_chance(raw, expert=False):
    v = first_dv(raw, expert).replace(",", ".")
    m = re.fullmatch(r"(\d+(?:\.\d+)?)\s*%", v)
    if m:
        return min(float(m.group(1)) / 100, 1.0)
    m = re.fullmatch(r"1\s*/\s*(\d+)", v)
    return 1 / int(m.group(1)) if m else None


def parse_drops(positional):
    drops, problems = [], []
    i, group, group_left, group_id = 0, None, 0, 0
    while i < len(positional):
        tok = positional[i].strip()
        if tok.lower() == "group" and i + 2 < len(positional):
            group_id += 1
            title = positional[i + 1].strip().lower()
            # « At least one of the following... » : chaque objet a sa chance, un au moins tombe. « The following three items
            # will always drop together » : pas un tirage, chaque ligne garde sa chance
            group = {"id": group_id, "text": clean_name(positional[i + 1]), "atLeast": title.startswith("at least one"),
                     "always": "always" in title and not title.startswith("the following")}
            try:
                group_left = int(re.sub(r"\D", "", positional[i + 2]) or 0)
            except ValueError:
                group_left = 0
            i += 3
            continue
        note = hidden_note = None
        together = []
        if tok.lower() == "custom" and i + 1 < len(positional):
            m = re.search(r"\{\{\s*item\s*\|([^|}]*)(.*?)\}\}", positional[i + 1], re.I | re.S)
            name = clean_name(m.group(1)) if m else clean_name(positional[i + 1])
            if m:
                n = re.search(r"(?:note\s*=|@@note:)\s*([^|}]*)", m.group(2))
                note = clean_name(n.group(1)) if n else None
            chance = parse_chance(positional[i + 2]) if i + 2 < len(positional) else None
            if chance is None:
                # Ligne « custom » sans chance (sac, relique) : l'objet est cité, rien à tirer au sort
                drops.append({"item": name, "listed": True})
                i += 2
                continue
            # « {{item|Helm}} {{item|Chestplate}} {{item|Leggings}} » sur une seule ligne : l'ensemble tombe d'un coup
            together = [] if "•" in positional[i + 1] else [clean_name(n) for n in re.findall(r"\{\{\s*item\s*\|([^|}]*)", positional[i + 1])[1:]]
            # Quantité écrite après le modèle : « {{item|Depth Cells|...}} ({{dv|1-2|2-3}}) »
            after = positional[i + 1][m.end():] if m else ""
            qm = re.search(r"\((.*)\)", after)
            qty_raw, chance_raw = (qm.group(1).strip() if qm else "1"), positional[i + 2]
            i += 3
        elif i + 1 < len(positional) and positional[i + 1].startswith(NOTE) and i + 3 < len(positional):
            # « | Abyss Bar|note=(Post-Golem)|3-8|100% » : hors d'un {{item}}, « note= » est un paramètre nommé de
            # l'infobox, que le modèle n'affiche pas : sur le wiki affiché, il n'y a pas de condition (décision du 22/10)
            name = clean_name(tok)
            hidden_note = clean_name(positional[i + 1][len(NOTE):])
            qty_raw, chance_raw = positional[i + 2], positional[i + 3]
            i += 4
        elif i + 2 < len(positional) and parse_qty(positional[i + 1]) is not None:
            name, qty_raw, chance_raw = clean_name(tok), positional[i + 1], positional[i + 2]
            i += 3
        else:
            problems.append(tok[:60])
            i += 1
            continue
        # « {{dv|5%|6%}} (Tier 3) » : palier écrit après la chance
        tier = re.fullmatch(r"([^()]*%[^()%]*)\s*(\(Tiers? [^()]*\))\s*", chance_raw)
        if tier and not note:
            chance_raw, note = tier.groups()
        qty, chance = parse_qty(qty_raw) or (1, 1), parse_chance(chance_raw)
        if not name or chance is None:
            problems.append(name or tok[:60])
            if name and "%" in chance_raw:
                # Plusieurs chances (« 100% (Tier 2)<br/>10% (Tier 3) ») : objet cité, la règle du jeu reste en Full Fandom
                drops.append({"item": name, "listed": True, "unread": True})
            continue
        drop = {"item": name, "min": qty[0], "max": qty[1], "chance": round(chance, 6)}
        if together:
            drop["with"] = together
        # Valeurs Expert du {{dv}} (sac ou drop direct en Expert, voir WikiLoot.cs), seulement si elles diffèrent
        qty_x, chance_x = parse_qty(qty_raw, True) or qty, parse_chance(chance_raw, True)
        if qty_x != qty:
            drop["minExpert"], drop["maxExpert"] = qty_x
        if chance_x is not None and abs(chance_x - chance) > 1e-6:
            drop["chanceExpert"] = round(chance_x, 6)
        if note:
            drop["note"] = note
            condition = parse_condition(note)
            if condition:
                drop["condition"] = condition
                drop["conditionText"] = condition_text(note)
        if hidden_note:
            drop["hiddenNote"] = hidden_note  # pour le rapport seulement
        if group and group_left > 0:
            drop["group"] = group["id"]
            drop["groupAlways"] = group["always"]
            if group["atLeast"]:
                drop["groupAtLeast"] = True
            group_left -= 1
        drops.append(drop)
    return drops, problems


# Conditions de butin écrites en note (« (After defeating Golem) ») que le jeu sait vérifier : boss vaincus (noms du
# wiki, en minuscules ; le C# les relie aux indicateurs du jeu), biome du joueur, premier kill. Une note dont une partie
# n'est pas comprise reste non appliquée (rapport).
BOSSES = ["wall of flesh", "skeletron", "plantera", "golem", "moon lord", "desert scourge", "cryogen", "calamitas",
          "astrum aureus", "astrum deus", "astral deus", "providence", "polterghast", "storm weaver", "ceaseless void",
          "signus", "devourer of gods", "hydrabots invasion", "wave 7", "eye of cthulhu", "leviathan and anahita",
          "supreme calamitas", "starborn moth"]
# Conditions que le jeu applique déjà quand il donne l'objet : sa règle reste (« keep »)
KEEP = {"eye of cthulhu", "leviathan and anahita"}
BIOMES = {"sunken sea": "sunkensea", "space": "space", "jungle": "jungle", "underworld": "underworld", "ice biome": "snow"}


def condition_text(note):
    """Note du wiki lisible en jeu (bestiaire) : « (After defeating<br/>[[Golem]]) » -> « After defeating Golem »."""
    if "[[Stamina Meter" in note:
        return "Once the player has used all 3 Stamina Upgrades, in Revengeance Mode"
    t = re.sub(r"<br\s*/?>", " ", note)
    t = re.sub(r"\[\[(?:[^|\]]*\|)?([^\]]*)\]?\]?", r"\1", t)
    t = re.sub(r"\{\{.*", "", t)
    t = re.sub(r"[()\[\]]", "", t)
    t = re.sub(r"^\s*(Tiers? [23](?: & 3)?)\s*$", r"\1 of the Acid Rain", t)
    return re.sub(r"\s+", " ", t).strip()


DIFFICULTY_RE = re.compile(r"^\s*\{\{\s*(expert|revengeance|death|malice)\s*\|\s*([^{}|]*?)\s*\}\}\s*(.*)$", re.I | re.S)


def split_difficulty(raw):
    """« {{revengeance|100%}}<br>(Always on first kill) » -> ("revengeance", "100%", "<br>(Always on first kill)").
    Malice n'existe plus dans Calamity 2.2.2 : compté comme Death (20/11). Sans modèle : (None, raw, "")."""
    m = DIFFICULTY_RE.match(raw or "")
    if not m:
        return None, raw, ""
    key = m.group(1).lower()
    return ("death" if key == "malice" else key), m.group(2), m.group(3).strip()


ITEM_SETS = {"Banana Clown armor": ["Banana Clown Mask", "Banana Clown Sleeves", "Banana Clown Pants", "Banana Clown Boots"]}


def split_inline(qty_raw, chance_raw):
    """Chances des pages d'objets : « 5% / {{expert|6.67%}} ([[Pre-Hardmode]] only) » -> (.., "{{dv|5%|6.67%}}", "(Pre-Hardmode only)") ;
    « 100%<br/><small>(After ...)</small> » et « 33.33% in [[Hardmode]] » de même. Plusieurs chances (« 5% (Tier 1)<br/>1% ») : laissé tel quel."""
    qm = re.fullmatch(r"([\d-]+)\s*/\s*(?:<br\s*/?>)?\s*\{\{\s*expert\s*\|\s*([\d-]+)\s*\}\}", qty_raw)
    if qm:
        qty_raw = "{{dv|%s|%s}}" % qm.groups()
    m = re.match(r"^([\d.]+%)\s*/\s*\{\{\s*expert\s*\|\s*([\d.]+%)\s*\}\}(.*)$", chance_raw, re.S)
    if m:
        chance_raw, rest = "{{dv|%s|%s}}" % m.group(1, 2), m.group(3)
    else:
        m = re.match(r"^([\d.]+%)(.+)$", chance_raw, re.S)
        if not m or "%" in m.group(2) or "|" in m.group(2):
            return qty_raw, chance_raw, ""
        chance_raw, rest = m.groups()
    rest = re.sub(r"</?small>|<br\s*/?>", " ", rest).strip().strip("()").strip()
    return qty_raw, chance_raw, f"({rest})" if rest else ""


def parse_condition(note):
    """« (After defeating<br/>Golem) » -> {"downed": ["golem"]} ; None si la note n'est pas entièrement comprise."""
    t = re.sub(r"<br\s*/?>", " ", note)
    t = re.sub(r"\[\[(?:[^|\]]*\|)?([^\]]*)\]?\]?", r"\1", t)  # liens, même mal fermés
    t = re.sub(r"\{\{.*", "", t)  # modèles décoratifs en fin de note ({{fantag...)
    t = re.sub(r"[()\[\]]", " ", t).lower()
    t = re.sub(r"\s+", " ", t).strip()
    cond, rest = {}, t
    if "first kill" in rest:
        cond["firstKill"] = True
        rest = rest.replace("always on first kill", "")
    if "once per player and world" in rest:
        cond["oncePerPlayerWorld"] = True
        rest = rest.replace("once per player and world", "")
    if "supercharged" in rest:
        cond["npc"], cond["keep"] = "supercharged", True
        rest = re.sub(r"\bwhile\b|supercharged", "", rest)
    if "used all stamina" in rest:  # la note est coupée au lien : « ...|Stamina Upgrades]] in Revengeance Mode »
        return {"player": "stamina", "difficulty": "revengeance"}
    if "no checklist mods" in rest:
        return {"noChecklist": True, "keep": True}
    if "calamitas or plantera" in rest:
        cond["downedAny"], cond["keep"] = ["calamitas", "plantera"], True
        rest = rest.replace("calamitas or plantera", "")
    for words in ("pre-hardmode only", "pre-hardmode", "pre-wall of flesh"):
        if words in rest:
            cond["preHardmode"] = True
            rest = rest.replace(words, "")
    # Paliers des Acid Rain, comme dans Calamity : 2 après l'Aquatic Scourge, 3 après le Polterghast
    tier = re.fullmatch(r"tiers? (2|3)(?: & 3)?", rest)
    if tier:
        return {"downed": ["polterghast" if rest == "tier 3" else "aquatic scourge"], "keep": True} if rest != "tier 2" else None
    if "before defeating providence" in rest:
        cond["notDowned"] = "providence"
        rest = rest.replace("before defeating providence", "")
    if "hardmode" in rest:
        cond.setdefault("downed", []).append("wall of flesh")
        rest = re.sub(r"hardmode(?:[- ]only)?", "", rest)
    if "godseeker mode" in rest:
        cond.setdefault("downed", []).append("moon lord")
        rest = rest.replace("godseeker mode", "")
    for name in sorted(BOSSES, key=len, reverse=True):
        if name in rest:
            cond.setdefault("downed", []).append("leviathan" if name.startswith("leviathan") else name)
            if name in KEEP:
                cond["keep"] = True
            rest = rest.replace(name, "")
    for name, key in BIOMES.items():
        if name in rest:
            cond["biome"] = key
            rest = rest.replace(name, "")
    # Ce qui reste ne doit être que des mots de liaison (« after defeating », « when defeated in the », « post- »)
    leftover = re.sub(r"\b(?:after|defeating|once|is|are|has|have|been|defeated|post|the|and|if|when|in|only|during|"
                      r"profaned|goddess)\b|[-,]", " ", rest)
    if not cond or leftover.strip():
        return None
    return cond


def parse_bags(text):
    """Page « Treasure Bag » : un tableau par boss (id = titre du boss), en-tête = le sac, lignes = objet || chance ||
    quantité. Renvoie {boss: {"bag": nom du sac, "drops": [...]}}."""
    bags = {}
    for boss, body in re.findall(TABLE_RE, text, re.S):
        head = re.search(ITEM_RE, body)
        if not head:
            continue
        drops = []
        for row in re.split(ROW_RE, body)[1:]:
            m = re.search(ITEM_RE, row)
            if not m:
                continue
            cells = [c.strip() for c in re.split(CELL_RE, row[m.end():]) if c.strip()]
            chance = parse_chance(cells[0]) if cells else None
            if chance is None:
                continue
            qty = (parse_qty(cells[1]) if len(cells) > 1 else None) or (1, 1)
            drops.append({"item": clean_name(m.group(1)), "min": qty[0], "max": qty[1], "chance": round(chance, 6)})
        bags[boss] = {"bag": clean_name(head.group(1)), "drops": drops}
    return bags


def bags_by_mode(text):
    """Sacs avec {{mode}} : chaque objet qui diffère entre les deux modes est marqué de son mode (comme le butin)."""
    if not has_mode(text):
        return parse_bags(text)
    views = {mode: parse_bags(pick_mode(text, mode)) for mode in ("fandom", "plus")}
    bags = {}
    key = lambda d: json.dumps(d, sort_keys=True)
    for boss in dict.fromkeys([*views["fandom"], *views["plus"]]):
        f, p = views["fandom"].get(boss, {"drops": []}), views["plus"].get(boss, {"drops": []})
        fk, pk = {key(d) for d in f["drops"]}, {key(d) for d in p["drops"]}
        drops = [d if key(d) in fk else {**d, "modes": ["plus"]} for d in p["drops"]]
        drops += [{**d, "modes": ["fandom"]} for d in f["drops"] if key(d) not in pk]
        bags[boss] = {"bag": p.get("bag") or f.get("bag"), "drops": drops}
    return bags


def drops_by_mode(positional):
    """Butin d'une infobox ; avec {{mode|Full Fandom|Calamity++}} dans un paramètre, chaque drop qui n'est pas le même
    dans les deux modes est marqué de son mode (« modes »). Un {{mode|...|}} vide retire le paramètre dans ce mode."""
    if not any(has_mode(p) for p in positional):
        return parse_drops(positional)
    views = {}
    bad = []
    for mode in ("fandom", "plus"):
        tokens = [t for t in (pick_mode(p, mode) for p in positional) if t.strip()]
        views[mode], b = parse_drops(tokens)
        bad += b
    key = lambda d: json.dumps(d, sort_keys=True)
    fandom_keys = {key(d) for d in views["fandom"]}
    plus_keys = {key(d) for d in views["plus"]}
    drops = [d if key(d) in fandom_keys else {**d, "modes": ["plus"]} for d in views["plus"]]
    drops += [{**d, "modes": ["fandom"]} for d in views["fandom"] if key(d) not in plus_keys]
    return drops, sorted(set(bad))


ITEM_DROPS_RE = re.compile(r"\{\{\s*item drops infobox", re.I)


# Sources génériques des infobox « item drops » (« any Jungle enemy », « Any Boss in Revengeance Mode ») : lieu (biome du
# joueur ou événement) -> clé connue du C# (WikiLootCondition). Les lieux inventés (Exosphere, Pot of Pain, Sky Abyss)
# et les événements inventés (vagues, Hydrabots) ne sont pas reconnus : drop laissé de côté (rapport).
GENERIC_PLACES = {"jungle": "jungle", "mushroom": "mushroom", "desert": "desert", "crimson": "crimson",
                  "corruption": "corruption", "underworld": "underworld", "dungeon": "dungeon", "snow biome": "snow",
                  "ocean": "ocean", "space": "space", "abyss": "abyss", "surface": "surface", "hallowed": "hallow",
                  "astral infection": "astral", "brimstone crag": "crag", "blood moon": "bloodmoon", "sky abyss": "skyabyss", "lunar events": "pillars"}


def parse_generic(source):
    """« Any Jungle enemy » -> ({"target": "enemy", "condition": {"biome": "jungle"}}, None) ; (None, raison) sinon."""
    t = re.sub(r"\[\[(?:[^|\]]*\|)?([^\]]*)\]\]", r"\1", source)
    t = re.sub(r"\s+", " ", t).strip().lower()
    m = re.match(r"^(?:any|all) (.*?)\b(enem(?:y|ies)|boss)\b(.*)$", t)
    if not m:
        return None, f"source non comprise « {source} »"
    place, target, rest = m.group(1).strip(), "boss" if m.group(2) == "boss" else "enemy", m.group(3).strip()
    entry, cond = {"target": target}, {}
    if place:
        if place not in GENERIC_PLACES:
            return None, f"lieu inconnu « {place} »"
        cond["biome"] = GENERIC_PLACES[place]
    if "revengeance" in rest:
        entry["revengeance"] = True
        rest = re.sub(r"in revengeance mode", "", rest).strip()
    if rest:
        more = parse_condition(f"({rest})")
        if not more or "biome" in more:
            return None, f"condition non comprise « {rest} »"
        cond.update(more)
    if cond:
        entry["condition"] = cond
    return entry, None


# PNJ à part dont le titre redirige vers une page qui en décrit plusieurs : leur butin reste le leur
OWN_NPC = {"Catastrophe", "Cataclysm", "Supreme Catastrophe", "Supreme Cataclysm", "Exo Sphere", "Primordial Hell Spawn",
           "Primordial Ice Spawn", "Primordial Impact Spawn", "Primordial Light Spawn", "Primordial Wither Spawn"}


# Titre employé par les pages d'objets -> entrée du butin. Les Exo Mechs ont la leur (glossary.json, npcAliases et lastStanding) :
# le tableau de leur page reprend celui de Calamity, le jeu garde le sien.
NPC_PAGES = {"Ravager": "Meatmetal Sans", "The Fabricational Quartet": "Exo Mechs"}
# Titre de groupe -> ennemis
GROUPS = {"Lunar Events Enemies": ["Any Lunar Events enemy"], "Exo Enemies": ["Exo Armada", "Exo Cube", "Exo Landmaster", "Exo Obelisk", "Exo Sentry", "Exo Sphere"]}


def split_sources(source, titles):
    """Case d'une infobox « item drops » -> [source] : « [[Arapaima]]<br/>[[Spiked Jungle Slime]] » donne deux ennemis.
    Une partie entièrement entre parenthèses (« <br/>(After [[Calamitas]] has been defeated) ») vaut pour ceux qui la précèdent. Les virgules et
    « and » ne séparent que si la case entière n'est pas un titre de page (« Signus, Envoy of the Devourer »)."""
    text = re.sub(r"\[\[(?:[^|\]]*\|)?([^\]]*)\]\]", r"\1", source)
    parts = []
    for part in re.split(r"<br\s*/?>", text):
        part = part.strip().strip(",").strip()
        if part.startswith("(") and part.endswith(")"):
            parts = [p if "(" in p else f"{p} {part}" for p in parts]
        elif part:
            bare = re.sub(r"\s*\(.*\)\s*$", "", part)
            pieces = re.split(r",\s+(?:and\s+)?|\s+and\s+", bare)
            if bare in GROUPS:
                parts += [p + part[len(bare):] for p in GROUPS[bare]]
            elif len(pieces) > 1 and norm_name(bare) not in titles and all(norm_name(p) in titles for p in pieces):
                parts += [p + part[len(bare):] for p in pieces]
            else:
                parts.append(part)
    # « [[Boss (While X is equipped]] » : parenthèse jamais refermée
    parts = [p + ")" if p.count("(") > p.count(")") else p for p in parts]
    # un ennemi attrapé au filet (« X when hit with Bug Net ») n'est pas un butin
    return [p for p in parts if "when hit with" not in p]


def norm_name(t):
    return re.sub(r"[^a-z0-9]", "", t.lower())


def add_item_page_drops(index, npcs, problems, generic_drops, generic_skipped):
    """Infobox « item drops » des pages d'objets (« | [[Devil Fish]] (After Golem has been defeated) | 3-9 | 100% ») :
    ajoute au butin des PNJ ce que leur propre page ne cite pas. Un PNJ connu seulement par ces infobox (Wall of Flesh,
    Plantera...) est marqué « itemPagesOnly » : le Full Fandom ne lui retire rien (sa page ne liste pas tout son butin).
    Sources génériques (« any Jungle enemy », « Any Boss ») ignorées pour l'instant."""
    norm = lambda t: re.sub(r"[^a-z0-9]", "", t.lower())
    redirects = {norm(p["title"]): p.get("target", "").split("#")[0] for p in index.values() if p.get("kind") == "redirect"}
    # « ??? » n'a ni lettre ni chiffre : sans ce filtre, toute source inconnue lui était attribuée (nom vide)
    by_norm = {norm(t): t for t in npcs if norm(t)}
    # Un objet peut avoir deux noms sur le wiki (« Scoria Ore » sur la page du Devil Fish, « Abyss Ore » sur sa propre
    # page) : on compare les noms ramenés au même objet (redirections, puis renommages du glossaire)
    renames = {norm(k): v for k, v in json.load(open(os.path.join(ROOT, "tools", "glossary.json"), encoding="utf-8"))["renames"].items()}

    def canon(name):
        target = redirects.get(norm(name)) or name
        return norm(renames.get(norm(target), target))

    known = {(norm(t), canon(d["item"])) for t, v in npcs.items() for d in v["drops"]}
    titles = {norm(p["title"]) for p in index.values()} - {""}
    added, generic = 0, 0
    for page in sorted(index.values(), key=lambda p: p.get("title", "")):
        if page.get("kind") != "content" or not page.get("infobox", "").startswith("item"):
            continue
        text = open(os.path.join(OUR_MAIN, page["file"]), encoding="utf-8", errors="replace").read()
        m = ITEM_DROPS_RE.search(text)
        if not m:
            continue
        body = extract_template(text, m.start())
        item = page["title"]

        def read_cells(view):
            tokens = [t for t in (t.strip() for t in split_all(view)[0]) if t]
            return [(source, tokens[i + 1], tokens[i + 2]) for i in range(0, len(tokens) - 2, 3)
                    for source in split_sources(tokens[i], titles)]

        # {{mode|Full Fandom|Calamity++}} : une ligne qui diffère entre les deux modes est marquée du sien
        if has_mode(body):
            fandom, plus = (read_cells(pick_mode(body, mode)) for mode in ("fandom", "plus"))
            cells = [(*c, None if c in fandom else ["plus"]) for c in plus] + [(*c, ["fandom"]) for c in fandom if c not in plus]
        else:
            cells = [(*c, None) for c in read_cells(body)]
        mine = set()
        for source, qty_raw, chance_raw, modes in cells:
            cm = re.match(r"^(.*?)\s*\((.*)\)\s*$", source)
            name, cond_raw = (cm.group(1), cm.group(2)) if cm else (source, None)
            name = clean_name(name)
            if not name or name.lower().startswith(("any ", "all ")):
                generic += 1
                entry, why = parse_generic(source)
                qty, chance = parse_qty(qty_raw), parse_chance(chance_raw)
                if entry and (qty is None or chance is None):
                    entry, why = None, f"quantité ou chance non comprise « {qty_raw} | {chance_raw} »"
                # « Any Boss in Revengeance Mode » sur un objet de Calamity : déjà dans ses sacs (Laudanum, Stress Pills...)
                if entry and entry.get("revengeance") and page.get("status") in ("official", "renamed"):
                    entry, why = None, "déjà donné par les sacs de Calamity (page de l'objet)"
                # « All Solar Pillar enemies » sur un objet de Calamity : déjà donné par Calamity (Meld Blob, Titan Finger)
                if entry and source.lower().startswith("all ") and page.get("status") in ("official", "renamed"):
                    entry, why = None, "déjà donné par Calamity (page de l'objet)"
                if not entry:
                    generic_skipped.append((item, source, why))
                    continue
                if modes == ["fandom"]:  # sources génériques : pas encore de valeur par mode en jeu
                    continue
                entry.update({"item": item, "min": qty[0], "max": qty[1], "chance": round(chance, 6),
                              "source": source, "itemPage": page["file"]})
                generic_drops.append(entry)
                continue
            # Le PNJ sous son titre du wiki (redirections suivies : « Plaguebringer Goliath » -> « The Plaguebringer Goliath »)
            name = NPC_PAGES.get(name, name)
            target = "" if name in OWN_NPC else redirects.get(norm(name), "")
            title = by_norm.get(norm(name)) or by_norm.get(norm(target)) or name
            key = (norm(title), canon(item))
            if key in known and key not in {k[:2] for k in mine} or (*key, str(modes)) in mine:
                continue
            mine.add((*key, str(modes)))
            difficulty, chance_raw, after = split_difficulty(chance_raw)
            # « {{revengeance|7-10|}} » dans la quantité : le butin entier est réservé à cette difficulté
            qm = re.fullmatch(r"\{\{\s*(expert|revengeance|death)\s*\|([^{}|]+)\|?\s*\}\}", qty_raw)
            if qm:
                difficulty, qty_raw = qm.group(1).lower(), qm.group(2).strip()
            qty_raw, chance_raw, extra = split_inline(qty_raw, chance_raw)
            after = after or extra
            qty, chance = parse_qty(qty_raw), parse_chance(chance_raw)
            if not chance and chance is not None:
                continue
            if qty is None or chance is None:
                problems.setdefault(item + " (page d'objet)", []).append(f"{name} | {qty_raw} | {chance_raw}"[:80])
                continue
            if after and not cond_raw:
                cm2 = re.search(r"\((.*)\)", re.sub(r"<br\s*/?>", " ", after))
                cond_raw = cm2.group(1) if cm2 else None
            drop = {"item": item, "min": qty[0], "max": qty[1], "chance": round(chance, 6), "itemPage": page["file"]}
            qty_x, chance_x = parse_qty(qty_raw, True) or qty, parse_chance(chance_raw, True)
            if qty_x != qty:
                drop["minExpert"], drop["maxExpert"] = qty_x
            if chance_x is not None and abs(chance_x - chance) > 1e-6:
                drop["chanceExpert"] = round(chance_x, 6)
            if modes:
                drop["modes"] = modes
            if cond_raw:
                note = f"({cond_raw})"
                drop["note"] = note
                condition = parse_condition(note)
                if condition:
                    if extra:  # le jeu donne souvent déjà l'objet, avec la même condition
                        condition["keep"] = True
                    drop["condition"] = condition
                    drop["conditionText"] = condition_text(note)
            # Chance réservée à une difficulté (« {{revengeance|100%}} ») : condition de difficulté, en plus de la note
            if difficulty:
                drop["condition"] = dict(drop.get("condition") or {}, difficulty=difficulty)
                label = {"expert": "Expert", "revengeance": "Revengeance", "death": "Death"}[difficulty]
                drop["conditionText"] = (drop.get("conditionText", "") + " " + label).strip()
            if title not in npcs:
                target = index.get(title + ".txt") or {}
                npcs[title] = {"page": None, "boss": "boss" in (target.get("type") or "").lower(), "drops": [],
                               "itemPagesOnly": True}
                by_norm[norm(title)] = title
            # « Banana Clown armor | 33% (per piece) » : chaque pièce a sa chance
            pieces = ITEM_SETS.get(item)
            if pieces:
                drop = {k: v for k, v in drop.items() if k != "note"}
            for piece in pieces or [item]:
                npcs[title]["drops"].append(dict(drop, item=piece))
                known.add((norm(title), canon(piece)))
                added += 1
    nameless = [d["item"] for t, v in npcs.items() if not norm(t) for d in v["drops"] if d.get("itemPage")]
    if nameless:
        raise SystemExit("butins attribués à un PNJ sans nom : " + ", ".join(nameless))
    return {"added": added, "generic": generic}


def main():
    sources = {f: OUR_MAIN for f in os.listdir(OUR_MAIN) if f.endswith(".txt")}
    index = {p["file"]: p for p in json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8")).values()}

    npcs, problems, conditional, kept = {}, {}, [], {}
    for fname in sorted(sources):
        page = index.get(fname)
        if not page or page.get("kind") != "content" or not page.get("infobox", "").startswith("npc"):
            continue
        text = open(os.path.join(sources[fname], fname), encoding="utf-8", errors="replace").read()
        m = INFOBOX_RE.search(text)
        if not m:
            continue
        # « |note=... » est un paramètre nommé pour MediaWiki, mais il qualifie le drop qui le précède : on le garde
        body = re.sub(r"\|\s*note\s*=", "|" + NOTE, extract_template(text, m.start()))
        positional, _ = split_all(body)
        drops, bad = drops_by_mode(positional)
        if bad:
            problems[page["title"]] = bad
        unread = [d for d in drops if d.pop("unread", False)]
        drops = [d for d in drops if d not in unread]
        if drops:
            kept[page["title"]] = unread
            npcs[page["title"]] = {"page": fname, "boss": "boss" in (page.get("type") or "").lower(), "drops": drops}
            conditional += [(page["title"], d["item"], d["note"]) for d in drops if d.get("note")]

    generic_drops, generic_skipped = [], []
    item_page_stats = add_item_page_drops(index, npcs, problems, generic_drops, generic_skipped)
    for title, unread in kept.items():
        have = {d["item"] for d in npcs[title]["drops"]}
        npcs[title]["drops"] += [d for d in unread if d["item"] not in have]
    conditional += [(t, d["item"], d["note"]) for t, v in npcs.items() for d in v["drops"] if d.get("note") and d.get("itemPage")]

    # Alias de noms de PNJ (comme pour les éléments) : redirections, glossaire, nom de l'infobox
    elements = json.load(open(os.path.join(ROOT, "WikiData", "elements.json"), encoding="utf-8"))
    aliases = {t: a for t, a in elements.get("aliases", {}).items() if t in npcs}

    bag_page = os.path.join(OUR_MAIN, "Treasure Bag.txt")
    bags = bags_by_mode(open(bag_page, encoding="utf-8").read()) if os.path.exists(bag_page) else {}

    crates, crate_problems = crate_loot.read(OUR_MAIN, clean_name)
    for p in crate_problems:
        print("Caisse de pêche -", p)

    # Noms d'objets du butin qui sont d'anciens noms (« Victory Shard » -> Pearl Shard) : redirections du wiki, puis
    # renommages du glossaire (Pearl Shard -> Conquest Fragment, le nom en jeu)
    names = ({d["item"] for v in npcs.values() for d in v["drops"]} | {d["item"] for b in bags.values() for d in b["drops"]}
             | {b["bag"] for b in bags.values() if b.get("bag")} | {d["item"] for drops in crates.values() for d in drops})
    renames = json.load(open(os.path.join(ROOT, "tools", "glossary.json"), encoding="utf-8"))["renames"]
    item_aliases = {k: renames.get(v, v) for k, v in redirect_aliases(names).items()}

    with open(OUT, "w", encoding="utf-8") as f:
        glossary = json.load(open(os.path.join(ROOT, "tools", "glossary.json"), encoding="utf-8"))
        last_standing = [t for t in glossary.get("lastStanding", {}).get("pages", []) if t in npcs]
        json.dump({"_generated_by": "tools/gen_loot.py", "npcs": npcs, "bags": bags, "crates": crates, "aliases": aliases,
                   "lastStanding": last_standing,
                   "itemAliases": item_aliases, "generic": generic_drops},
                  f, ensure_ascii=False, indent=1)
    total = sum(len(v["drops"]) for v in npcs.values())
    with open(REPORT, "w", encoding="utf-8") as f:
        f.write("# Butin du wiki\n\n_Généré par `tools/gen_loot.py`._ Le bilan appliqué en jeu est dans `reports/loot_applied.md`.\n\n")
        f.write(f"- {len(npcs)} PNJ, {total} entrées de butin\n- {len(conditional)} entrées avec condition en note "
                "(appliquées quand `parse_condition` la comprend, voir `reports/loot_applied.md`)\n")
        f.write(f"- Pages d'objets (infobox « item drops ») : {item_page_stats['added']} drops ajoutés aux PNJ, "
                f"{len(generic_drops)} sources génériques appliquées (« any Jungle enemy »...), {len(generic_skipped)} laissées de côté\n")
        f.write(f"- {len(problems)} infobox avec des paramètres non compris\n\n## Entrées conditionnelles\n\n")
        f.write("| PNJ | Objet | Condition |\n|---|---|---|\n")
        for npc, item, note in conditional:
            f.write(f"| {npc} | {item} | {note} |\n")
        f.write(f"\n## Sources génériques ({len(generic_drops)} appliquées, {len(generic_skipped)} laissées de côté)\n\n")
        for d in generic_drops:
            f.write(f"- {d['item']} : {d['source']} ({d['chance']:.2%})\n")
        for item, source, why in generic_skipped:
            f.write(f"- ~~{item} : {source}~~ — {why}\n")
        f.write("\n## Paramètres non compris\n\n")
        for npc, bad in sorted(problems.items()):
            f.write(f"- {npc} : {', '.join(bad)}\n")
    print(f"{len(npcs)} PNJ, {total} entrées ({len(conditional)} conditionnelles), {len(problems)} infobox avec restes ; "
          f"{len(bags)} sacs ({sum(len(b['drops']) for b in bags.values())} objets) ; pages d'objets : "
          f"{item_page_stats['added']} drops ajoutés, {len(generic_drops)} sources génériques appliquées, {len(generic_skipped)} laissées de côté")


if __name__ == "__main__":
    main()
