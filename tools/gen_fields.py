"""Champs des infobox que gen_stats.py ne lit pas -> WikiData/fields.json, appliqué par Common/WikiData/WikiFields.cs.

Objets : attaque automatique, portée des outils, durée des potions, soins, appât, canne, recherche, portée et durée des
yoyos, pioche requise du bloc posé. PNJ : immunités et réduction de dégâts (DR).
Contenu du mod : tous les modes. Contenu de Calamity : Full Fandom seulement, sauf l'immunité à Kami Flu (notre debuff).

Part de data/ingame_FullFandom.json (python tools/selftest.py) : seuls les écarts sont écrits, et ceux qui le sont déjà
restent (une fois appliqués, ils n'apparaissent plus comme des écarts).

Usage : python tools/gen_fields.py
"""
import collections
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from check_fields import coins, frames, text, yes  # noqa: E402
from gen_stats import number  # noqa: E402
from wiki_index import ROOT, norm, pick_mode  # noqa: E402

OUT = os.path.join(ROOT, "WikiData", "fields.json")
STAGES = {"2": "AquaticScourge", "2 & 3": "AquaticScourge", "3": "Polterghast"}
# Champ laissé à Calamity ou à notre code : (page, champ)
SKIP = {
    ("Supreme Healing Potion", "heal"),  # « 2 » : à trancher avec l'utilisateur
    ("Cnidarian", "reach"), ("Cnidarian", "spin"),  # refaite par Calamity, voir docs/decisions.md
    ("Large Father", "useTime"), ("The WOBbler", "useTime"), ("Catastrophe Claybore", "useTime"),  # « 40 » contredit leur texte
    ("Unstable Calamity", "dr"),  # invulnérable par son code
}
# Leur IA change la DR à chaque phase : la valeur de la page ne tiendrait pas
DYNAMIC = {"Cryogen", "BrimstoneElemental", "Yharon", "PolterPhantom"}


# Cités comme immunités, mais aucun debuff de ce nom n'existe en jeu
# Au-delà, le total (x 1,5 en Normal, x 2,25 en Expert, plus la chance) dépasse un entier et rien ne tombe
MAX_COINS = 700_000_000
# « immuneall » seulement pour la première forme (blindée), et un bras décoratif
OWN_IMMUNITIES = {"StormWeaverHead", "StormWeaverBody", "StormWeaverTail", "SepulcherArm"}
NO_DEBUFF = {"Rancor Burn", "On Acid", "Fluorescent"}


def item_fields(f, it):
    out = {}
    auto = yes(f.get("auto"))
    if it["damage"] > 0 and auto is not None and not it["channel"] and auto != it["auto"]:
        out["auto"] = auto
    for field, key in (("bait", "bait"), ("fish", "fish"), ("hheal", "heal"), ("mheal", "healMana"), ("research", "research")):
        w = number(f.get(field))
        if w is not None and w != it[key]:
            out[key] = int(w)
    w = number(f.get("toolspeed"))
    if w and (it["pick"] or it["axe"] or it["hammer"]) and w != it["useTime"]:
        out["useTime"] = int(w)
    w = number(f.get("stack"))
    if w and w <= 9999 and w == int(w) and w != it["stack"] and (it["damage"] <= 0 or it["cls"] == "WarArrow"):
        out["stack"] = int(w)
    if it["cls"] == "WarArrow":  # munition infinie : « consumable = no », une seule par case
        out["consumable"] = False
    w = number(f.get("pickreq"))
    if w is not None and it["place"] and w != it["minPick"]:
        out["minPick"] = int(w)
    m = re.match(r"([+-]?\d+)\s*range", text(f.get("bonus")).lower())
    if m and int(m.group(1)) != it["tileBoost"]:
        out["tileBoost"] = int(m.group(1))
    w = frames(f.get("duration"))
    if w and it["buffTime"] > 1 and abs(w - it["buffTime"]) > 1:
        out["buffTime"] = int(w)
    if it["reach"] > 0:
        w = number(f.get("reach"))
        if w and abs(w - it["reach"]) > 0.06:
            out["reach"] = w
        w = frames(f.get("attduration"))
        if text(f.get("attduration")).lower() in ("infinite", "unlimited"):
            w = -60
        if w and abs(w / 60 - it["spin"]) > 0.05:
            out["spin"] = w / 60
    return out


def npc_fields(f, n, buffs):
    out = {}
    w = coins(f.get("money"))
    if w and n["coins"] and abs(w - n["coins"]) > 1:  # sans pièces en jeu : corps d'un ver, serviteur
        out["coins"] = min(w, MAX_COINS)
    raw = str(f.get("dr") or "")
    tiers = re.findall(r"([\d.]+)%? \(Tier (2 & 3|2|3)\)", raw)
    if tiers:
        out["drAfter"] = [{"after": STAGES[t], "dr": round(float(v) / 100, 4)} for v, t in tiers]
    elif (m := re.fullmatch(r"\s*([\d.]+)\s*%?\s*", raw)) and float(m.group(1)) <= 90 and abs(float(m.group(1)) - n["dr"] * 100) > 0.6:
        out["dr"] = float(m.group(1)) / 100
    if text(f.get("immuneall")) and len(n["immune"]) < 500 and n["cls"] not in OWN_IMMUNITIES:
        out["immuneAll"] = True
    have = {norm(text(b)) for b in n["immune"]}
    missing = []
    for i in range(1, 30):
        b = text(f.get(f"immune{i}"))
        if b and norm("Acid Venom" if b == "Venom" else b) not in have and b not in NO_DEBUFF:
            missing.append(b)
            buffs[b] += 1
    if missing:
        out["immune"] = missing
    return out


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    game = json.load(open(os.path.join(ROOT, "data", "ingame_FullFandom.json"), encoding="utf-8"))
    old = json.load(open(OUT, encoding="utf-8")) if os.path.exists(OUT) else {}
    data, buffs, count = {"items": {}, "npcs": {}}, collections.Counter(), collections.Counter()
    for kind, box in (("items", "item"), ("npcs", "npc")):
        table = collections.defaultdict(list)
        for e in game[kind]:
            if not e.get("hidden"):
                table[norm(e["name"])].append(e)
        for page in index.values():
            if not page.get("infobox", "").startswith(box) or not page.get("fields"):
                continue
            f = {k: pick_mode(v, "fandom") for k, v in page["fields"].items()}
            entries = table[norm(page["title"])]
            for e in [e for e in entries if e["mod"] == "CalamityFandom"] or entries:
                key = f"{e['mod']}/{e['cls']}"
                new = item_fields(f, e) if kind == "items" else npc_fields(f, e, buffs)
                kept = {k: v for k, v in old.get(kind, {}).get(key, {}).items() if k not in new}
                if "immune" in new:
                    new["immune"] = sorted(set(new["immune"]) | set(old.get(kind, {}).get(key, {}).get("immune", [])))
                new = {k: v for k, v in {**kept, **new}.items() if (page["title"], k) not in SKIP}
                if e["cls"] in DYNAMIC:
                    new.pop("dr", None)
                if new:
                    data[kind][key] = new
                    count.update(new.keys())
        data[kind] = dict(sorted(data[kind].items()))
    with open(OUT, "w", encoding="utf-8", newline="\n") as out:
        json.dump(data, out, ensure_ascii=False, indent=1)
        out.write("\n")
    print(f"{len(data['items'])} objets, {len(data['npcs'])} PNJ -> WikiData/fields.json ; {dict(count)}")


if __name__ == "__main__":
    main()
