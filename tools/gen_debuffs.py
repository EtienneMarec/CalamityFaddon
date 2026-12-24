"""Debuffs des armes officielles en Full Fandom -> WikiData/debuffs.json (lu par Common/Legacy/FullFandomDebuffs.cs).

Pour chaque arme de Calamity qui a une page, compare ce que ses projectiles (et sa lame) infligent dans la version 2.0.1.005,
ce qu'ils infligent aujourd'hui et ce que dit l'infobox :
  - « add » : un debuff de la page, avec la durée de la page si elle n'en donne qu'une, sinon celle de 2022 ;
  - « remove » : un debuff d'aujourd'hui que ni la page ni la version de 2022 ne connaissent.
MANUAL corrige ce qui ne se déduit pas (projectile disparu, effet propre à la frappe furtive...).
Contrôle ensuite en jeu : `python tools/selftest.py --mode FullFandom --debuffs` puis `python tools/check_debuffs.py`.

Usage : python tools/gen_debuffs.py [-v]
"""
import collections
import json
import os
import re
import subprocess
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from check_debuffs import page_debuffs  # noqa: E402
from wiki_index import CALAMITY, ROOT  # noqa: E402

BASELINE = "3ec8f553ed"
OUT = os.path.join(ROOT, "WikiData", "debuffs.json")

# Nom de la page -> nom interne (les autres : nom de classe en minuscules)
KEYS = {"onfire": "OnFire", "hellfire": "OnFire3", "frostbite": "Frostburn2", "acidvenom": "Venom", "venom": "Venom", "moonburnt": "Nightwither",
        "daybroken": "Daybreak", "marked": "MarkedforDeath", "astralinfection": "AstralInfectionDebuff", "betsyscurse": "BetsysCurse", "shadowflame": "ShadowFlame"}
SIMPLE = """Frostburn HolyFlames BrimstoneFlames Plague Irradiated GlacialState CrushDepth Electrified GodSlayerInferno Nightwither Poisoned
CursedInferno Ichor SulphuricPoisoning ArmorCrunch Confused ExoFreeze Vaporfied ElementalMix BurningBlood WarCleave HeavyBleeding
WhisperingDeath Wet Eutrophication VulnerabilityHex Dragonfire DemonFlames MiracleBlight Slow Midas Oiled""".split()
KEYS.update({n.lower(): n for n in SIMPLE})
KEYS["bleeding"] = "HeavyBleeding"  # Terraria's Bleeding does nothing to an enemy
SAME = {"Shadowflame": "ShadowFlame", "FrostBurn": "Frostburn", "CursedInfernos": "CursedInferno", "Daybroken": "Daybreak"}

# Debuff d'aujourd'hui qui a pris la place d'un autre
REPLACED = {"OnFire3": ["OnFire"], "Frostburn2": ["Frostburn"], "Frozen": ["GlacialState"], "Dragonfire": ["Daybreak", "HolyFlames", "OnFire"],
            "Voidfrost": ["Nightwither"], "BrainRot": ["CursedInferno"], "StaticDischarge": ["Electrified"], "HadopelagicPressure": ["CrushDepth"],
            "RiptideDebuff": ["Wet"], "Laceration": ["HeavyBleeding"], "Daybreak": ["HolyFlames"]}
NOT_DEBUFFS = {"RapidHealing", "WellFed", "SmashedEvil"}
EXO = {"ExoFreeze": 30, "HolyFlames": 120, "Frostburn": 150, "OnFire": 180}

STEALTH = {"when": "stealth"}
# Armes qui tirent les flèches d'autres armes : leur page ne dit rien de ces flèches
BORROWS = {"BladedgeRailbow"}
MANUAL = {
    "projectiles": {
        "AuralisBullet": {"MarkedforDeath": 420, "Ichor": 420, "CursedInferno": 420},
        "ArcticBearPawProj": {"Frostburn": 180, "GlacialState": 30, "Confused": {"time": 60, "max": 239, "chance": 3}},
        "DeepWounderProjectile": {"ArmorCrunch": 120, "MarkedforDeath": 120, "CrushDepth": {"time": 120, **STEALTH}},
        "JawsProjectile": {"Venom": 120, "ArmorCrunch": 120, "MarkedforDeath": 120, "CrushDepth": {"time": 120, **STEALTH}},
        "MythrilKnifeProjectile": {n: {"time": 300, **STEALTH} for n in ("CursedInferno", "Venom", "ArmorCrunch", "Irradiated", "GodSlayerInferno", "Poisoned")},
        "SparkSpreaderFire": {"OnFire": {"time": 60, "max": 180}},
        "DrataliornusExoArrow": {"Daybreak": 180, "HolyFlames": 180, "ExoFreeze": 30, "Frostburn": 150, "OnFire": 180},
        "FallenPaladinsHammerEcho": {"BrimstoneFlames": 240},
        "FallenExplosionSmall": {"OnFire": 180},
        "FlashRoundFlash": {"Confused": 300},
        "HolyFlame": {"HolyFlames": 300},
        "Hiveling": {"AstralInfectionDebuff": 60},
        "HydraulicVoltCrasherProjectile": {"Electrified": 180},
        "ObliteratorYoyo": {"OnFire": 180, "Frostburn": 90},
        "SicknessRound": {"Plague": 360, "Poisoned": 360, "Venom": 360},
        "Sickness": {"Plague": 180, "Poisoned": 180, "Venom": 180},
        "SicknessRound2": {"Plague": 180, "Poisoned": 180, "Venom": 180},
        "BlushieStaffProj": {"OnFire": 300, "Frostburn": 300, "HolyFlames": 300},
        "CausticStaffProjectile": {n: 60 for n in ("MarkedforDeath", "Ichor", "Venom", "CursedInferno", "OnFire")},
        "DragonsBreathFlames": {"OnFire": 300},
        "DraconicSpark": {"Daybreak": {"time": 180, "ai0": 0}, "HolyFlames": {"time": 180, "ai0": 2}},
        "HailstormBulletProj": {"GlacialState": {"time": 30, "when": "crit"}},
        "GelDartProjectile": {"Slow": {"time": 120, **STEALTH}},
        "PrismallineProj": {"Eutrophication": {"time": 15, **STEALTH}},
        "ScourgeoftheSeasProjectile": {n: {"time": 180, **STEALTH} for n in ("SulphuricPoisoning", "Venom")},
        "StellarContemptHammer": {"Nightwither": {"time": 240, "when": "night"}},
        "StellarContemptEcho": {"Nightwither": {"time": 240, "when": "night"}},
        "CosmicShivTrail": {n: 60 for n in ("BrimstoneFlames", "Frostburn", "HolyFlames", "GodSlayerInferno")},
    },
    "items": {
        "SolsticeClaymore": {"Daybreak": {"time": 180, "when": "day"}, "Nightwither": {"time": 180, "when": "night"}},
    },
}
# Un seul debuff tiré au hasard ; debuff d'aujourd'hui remplacé au moment où il est infligé (durée facultative)
PICK = {"BeastScythe"}
SWAP = {"StealthRain": {"BrainRot": "CursedInferno"}, "IcebreakerHammer": {"Frozen": "GlacialState"},
        "BurningMeteor": {"Dragonfire": "Daybreak"}, "TheBurningSky": {"Dragonfire": "Daybreak"}, "WrathwingSpear": {"Dragonfire": "Daybreak"}}
# Les pages des armes d'Astrum Deus : l'Ancient Astral Blight, un debuff du wiki, à la place de l'Astral Infection
SWAP.update({q: {"AstralInfectionDebuff": "AncientAstralBlight"} for q in ("RegulusRiotProj", "RegulusEnergy", "SputterComet", "SputterCometBig",
                                                                            "MicrowaveYoyo", "MicrowaveAura")})
# Debuff de 2022 que la page remplace par un autre (rendu par MANUAL)
DROP = {"HolyFlame": ["Dragonfire"]}
VERBOSE = "-v" in sys.argv

# Contact des ennemis de Calamity : (debuffs infligés, debuffs d'aujourd'hui retirés). Écrit à la main depuis les pages (les infobox ne donnent
# pas de durée et mêlent contact et projectiles) et 2.0.1.005 ; seuls les ennemis dont le contact a changé y sont.
ASTRAL = "AstralInfectionDebuff"
NPCS = {
    **{n: ({ASTRAL: 120}, []) for n in ("Aries", "AstralSlime", "AstralProbe", "AstralachneaGround", "AstralachneaWall", "FusionFeeder", "Hadarian",
                                       "Mantis", "Nova", "StellarCulex", "SightseerSpitter")},
    "SightseerCollider": ({ASTRAL: 60}, []), "AureusSpawn": ({ASTRAL: 180}, []),
    "AstrumAureus": ({ASTRAL: 480}, []), "AstrumDeusHead": ({ASTRAL: 480}, []),
    "AeroSlime": ({}, ["WindChilled"]), "CloudElemental": ({"Electrified": 180}, ["WindChilled"]),
    "AquaticAberration": ({"Bleeding": 240}, []), "MantisShrimp": ({}, ["BrokenArmor"]),
    "AuroraSpirit": ({"Frostburn": 90}, []), "CryoSlime": ({"Frostburn": 120}, []), "IceClasper": ({"Frostburn": 180}, []),
    "Cryon": ({"Frostburn": 120, "GlacialState": {"time": 60, "chance": 3}}, ["Chilled"]),
    "Cryogen": ({"Frostburn": 240, "Chilled": 120}, ["VulnerabilityHex"]),
    "BobbitWormHead": ({"CrushDepth": 300}, ["HadopelagicPressure"]), "ColossalSquid": ({"CrushDepth": 300}, ["HadopelagicPressure"]),
    "EidolonWyrmHead": ({"CrushDepth": 300}, ["HadopelagicPressure"]),
    "ReaperShark": ({"CrushDepth": 300, "Rabies": 300}, ["HadopelagicPressure"]),
    "LuminousCorvina": ({"CrushDepth": 180}, ["RiptideDebuff"]), "Viperfish": ({"CrushDepth": 120}, ["RiptideDebuff"]),
    "OarfishHead": ({"CrushDepth": 90, "Bleeding": 240}, []), "MorayEel": ({"Venom": 90}, []),
    "Cuttlefish": ({"Darkness": 120}, []), "GiantSquid": ({"Darkness": 180}, []),
    "Brimling": ({"BrimstoneFlames": 120}, []), "HeatSpirit": ({"BrimstoneFlames": 120}, []), "SoulSlurper": ({"BrimstoneFlames": 120}, []),
    "DespairStone": ({"BrimstoneFlames": 120}, []), "ScryllarRage": ({"BrimstoneFlames": 120}, []), "CalamitasClone": ({"BrimstoneFlames": 300}, []),
    "CalamityEye": ({"Weak": 120}, []), "Cnidrion": ({"Wet": 180}, []),
    "CorruptSlimeSpawn": ({"Weak": 90}, []), "CrimsonSlimeSpawn": ({"Darkness": 90}, []),
    "EarthElemental": ({"ArmorCrunch": 180}, []), "OverloadedSoldier": ({"WarCleave": 120, "ArmorCrunch": 120}, []),
    "GreatSandShark": ({"Hemorrhaging": 180}, ["HeavyBleeding"]), "Stormlion": ({"Electrified": 120}, ["StaticDischarge"]),
    "Sunskater": ({"HolyFlames": 120}, "OnFire OnFire3 CursedInferno Frostburn Frostburn2 Burning ShadowFlame Daybreak BrimstoneFlames GodSlayerInferno Dragonfire "
                                       "VulnerabilityHex HolyInferno".split()),
    "HiveMind": ({}, ["BrainRot"]), "Dragonfolly": ({"Electrified": 180}, ["VermillionFlux"]), "Yharon": ({"Dragonfire": 240}, []),
    "PlaguebringerGoliath": ({"Plague": 480}, ["SulphuricPoisoning", "Poisoned", "Venom"]),
    "OldDuke": ({"Irradiated": 480}, ["HeavyBleeding", "Rabies"]), "SupremeCalamitas": ({"VulnerabilityHex": 600}, []),
    "DevourerofGodsHead": ({"GodSlayerInferno": 300, "WhisperingDeath": 600}, []),
}


def git(*args):
    return subprocess.run(["git", "-C", CALAMITY, *args], capture_output=True, text=True, encoding="utf-8", errors="replace").stdout


def load_old():
    paths = [p for p in git("ls-tree", "-r", "--name-only", BASELINE, "Items/", "Projectiles/").split("\n") if p.endswith(".cs")]
    request = "".join(f"{BASELINE}:{p}\n" for p in paths).encode()
    raw = subprocess.run(["git", "-C", CALAMITY, "cat-file", "--batch"], input=request, capture_output=True, check=True).stdout
    out, i = {}, 0
    for p in paths:
        end = raw.index(b"\n", i)
        size = int(raw[i:end].split()[2])
        out.setdefault(os.path.basename(p)[:-3], (p, raw[end + 1:end + 1 + size].decode("utf-8-sig", "replace")))
        i = end + size + 2
    return out


def load_new():
    out = {}
    for root in ("Items", "Projectiles"):
        for folder, _, files in os.walk(os.path.join(CALAMITY, root)):
            for f in files:
                if f.endswith(".cs"):
                    p = os.path.join(folder, f)
                    out.setdefault(f[:-3], (os.path.relpath(p, CALAMITY).replace("\\", "/"), open(p, encoding="utf-8-sig").read()))
    return out


def chain(cls, code):
    seen, todo = [], [cls]
    while todo:
        for t in re.findall(r"ProjectileType<(\w+)>", code.get(todo.pop(), ("", ""))[1]):
            if t in code and t not in seen:
                seen.append(t)
                todo.append(t)
    return seen


def bodies(src, names):
    out = ""
    for m in re.finditer(r"void (\w+)\((?:[^()]|\([^)]*\))*\)\s*", src):
        if m.group(1) not in names:
            continue
        i = m.end()
        if src[i:i + 2] == "=>":
            out += src[i:src.index(";", i) + 1]
            continue
        depth = 0
        for j in range(i, len(src)):
            depth += (src[j] == "{") - (src[j] == "}")
            if depth == 0:
                out += src[i:j + 1]
                break
    return out


def on_hit(src):
    """Corps de OnHitNPC et des méthodes de la même classe qu'il appelle."""
    body, seen = bodies(src, ("OnHitNPC",)), set()
    for _ in range(3):
        for h in set(re.findall(r"\b([A-Z]\w+)\(", body)) - seen:
            seen.add(h)
            body += bodies(src, (h,))
    return re.sub(r"//[^\n]*", "", body)


def buffs(src):
    """{debuff: [durées]} ; une durée calculée reste en texte."""
    out = {}
    for m in re.finditer(r"arget\.AddBuff\((?:ModContent\.)?(?:BuffType<([\w.]+)>\(\)|BuffID\.(\w+)), *([^;]+)\);", on_hit(src)):
        name = (m.group(1) or m.group(2)).split(".")[-1]
        try:
            time = int(eval(m.group(3).split(", ")[0], {}, {}))
        except Exception:
            stealth = re.fullmatch(r".*stealthStrike \? (\d+) : (\d+)", m.group(3))
            time = (int(stealth.group(2)), int(stealth.group(1))) if stealth else re.sub(r"\s+", " ", m.group(3))
        if time not in out.setdefault(SAME.get(name, name), []):
            out[SAME.get(name, name)].append(time)
    return out


def choose(times, page):
    """Durée de la page si elle n'en donne qu'une, sinon celle du code (deux durées dans le code : la seconde pour un critique)."""
    if times and isinstance(times[0], tuple):
        return {"time": times[0][0], "stealth": times[0][1]}
    known = [t for t in times if isinstance(t, int)]
    time = known[0] if known else None
    if len(page) == 1 and (time is None or max(page[0], time) <= 5 * min(page[0], time)):
        return int(page[0])
    if len(known) == 2:
        return {"time": min(known), "crit": max(known)}
    return time if time else (int(page[0]) if page else None)


def main():
    old, new = load_old(), load_new()
    pages = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    ours = ""
    for root, _, files in os.walk(os.path.join(ROOT, "Common", "Legacy")):
        ours += "".join(open(os.path.join(root, f), encoding="utf-8-sig").read() for f in files if f.endswith(".cs"))
    ported = set(re.findall(r"\b(?:OldWeapon|OldGun|OldSword)<(\w+)>", ours))
    exo = set(re.findall(r'"(\w+)"', ours.split("class FullFandomExoDebuffs")[1].split("};")[0]))

    wanted, users = {}, collections.defaultdict(set)
    for title, p in pages.items():
        classes = [c["class"] for c in p.get("calamity") or []]
        if len(classes) != 1 or p.get("infobox") != "item infobox" or not p.get("fields") or classes[0] not in new:
            continue
        cls = classes[0]
        if "/Weapons/" not in new[cls][0] and "/Ammo/" not in new[cls][0]:
            continue
        wanted[cls] = (title, {KEYS.get(k, "~" + v[0]): v[2] for k, v in page_debuffs(p["fields"], "fandom").items()})
        for q in [cls] + ([] if cls in BORROWS else chain(cls, new) + chain(cls, old)):
            users[q].add(cls)

    result, left = {"projectiles": {}, "items": {}}, []
    for q, classes in sorted(users.items()):
        kind = "items" if q in wanted else "projectiles"
        if q not in new or q in exo or kind == "items" and q in ported:
            continue
        manual = MANUAL[kind].get(q)
        now, then = buffs(new[q][1]), buffs(old[q][1]) if q in old else {}
        page, lists = {}, collections.defaultdict(list)
        for c in sorted(classes):
            for b, t in wanted[c][1].items():
                lists[b].append(t)
        for b, all_times in lists.items():
            # Projectile de plusieurs armes : la page ne tranche que si elles disent toutes la même chose
            page[b] = all_times[0] if all(t == all_times[0] for t in all_times) else sorted({x for t in all_times for x in t} | {0})
        add = dict(manual or {})
        if not manual:
            for b, times in then.items():
                if b in page and (b not in now or now[b] != times or len(page[b]) == 1 and page[b][0] not in times and isinstance(times[0], int)):
                    add[b] = choose(times, page[b])
            for b, times in now.items():
                if b in page and b not in then and isinstance(times[0], int) and choose(times, page[b]) not in times + [None] and len(times) == 1:
                    add[b] = choose(times, page[b])
                if b not in page and b not in then:
                    for r in REPLACED.get(b, []):
                        if r == "OnFire" and b == "Dragonfire" and ("Daybreak" in page or "HolyFlames" in page):
                            continue
                        if r in page and r not in now and r not in then and r not in add:
                            add[r] = choose(times, page[r])
                    if b == "MiracleBlight" and "ExoFreeze" in page:
                        add.update(EXO)
        swap = SWAP.get(q, {})
        add = {b: v for b, v in add.items() if b not in swap.values()}
        remove = sorted(b for b in now if b not in page and b not in then and b not in add and b not in swap and b not in NOT_DEBUFFS and "Tag" not in b)
        remove = sorted({*remove, *DROP.get(q, [])})
        if any(v is None for v in add.values()):
            left.append(f"{q} : durée calculée {add}")
            add = {b: v for b, v in add.items() if v is not None}
        if add or remove or swap:
            entry = {"pages": sorted(wanted[c][0] for c in classes)}
            if add:
                entry["add"] = add
            if q in PICK:
                entry["pick"] = True
            if swap:
                entry["swap"] = swap
            if remove:
                entry["remove"] = remove
            result[kind][q] = entry
    result["npcs"] = {n: {k: v for k, v in (("add", add), ("remove", remove)) if v} for n, (add, remove) in sorted(NPCS.items())}
    for kind in MANUAL:
        for q in MANUAL[kind]:
            if q not in new:
                left.append(f"{q} : absent de Calamity")
    if VERBOSE:
        for kind, entries in result.items():
            for q, e in entries.items() if kind != "npcs" else []:
                print(f"{q} ({', '.join(e['pages'][:3])}) + {e.get('add', '')} - {e.get('remove', '')} | 2022 {buffs(old[q][1]) if q in old else 'x'} | now {buffs(new[q][1])}")
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        json.dump(result, f, ensure_ascii=False, indent=2)
        f.write("\n")
    print(f"{len(result['projectiles'])} projectiles, {len(result['items'])} lames, {len(result['npcs'])} ennemis ; {sum(len(e.get('add', {})) for k in result.values() for e in k.values())} "
          f"debuffs rendus, {sum(len(e.get('remove', [])) for k in result.values() for e in k.values())} retirés")
    for line in left:
        print("À la main :", line)


if __name__ == "__main__":
    main()
