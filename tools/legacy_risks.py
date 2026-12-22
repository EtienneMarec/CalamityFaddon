"""Portages de l'ancien Calamity à tester en détail : ceux qui réutilisent une classe de Calamity modifiée depuis.

Le code porté a fonctionné dans sa version d'origine ; ce qui peut casser, ce sont les classes de Calamity 2.2.2 qu'il
réutilise telles quelles (projectiles, buffs, PNJ, poussières, classes de base) : si Calamity les a refaites depuis la
version d'où vient le portage, le comportement n'est plus celui d'origine (cas de l'Effluvium Bow et de la Mist Arrow).

Pour chaque objet porté (classe avec « /// Wiki: » dans un fichier qui a l'en-tête « Adapted from Calamity ») : classes de
Calamity atteintes depuis l'objet (en suivant nos propres classes), puis lignes changées dans leur fichier entre la
version d'origine (commit de l'en-tête, sinon 2.0.1.005) et 2.2.2, sans le bruit (textes, using, commentaires).

Usage : python tools/legacy_risks.py   ->  reports/legacy_risks.md
"""
import glob
import os
import re
import subprocess
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wiki_index import ROOT, CALAMITY, CLASS_DECL, load_calamity_classes  # noqa: E402
from gen_baseline import BASELINE  # noqa: E402

REPORT = os.path.join(ROOT, "reports", "legacy_risks.md")
THRESHOLD = 8  # lignes significatives changées au-delà desquelles un portage est « à risque »
# Seuls les projectiles comptent (et les classes de base) : les debuffs et les PNJ de Calamity sont voulus dans leur
# version actuelle (même debuff partout dans le jeu ; un PNJ cité n'est qu'une condition), les poussières sont visuelles.
CONTENT_KINDS = {"ModProjectile"}
# Classes relues à la main (diff 2.0.1.005 -> 2.2.2) : classe -> (verdict, sans risque). Sans risque : le portage
# sort de « À risque » pour « Revus » ; sinon le verdict s'affiche à côté de la raison. Revue du 21/12.
REVIEWED = {
    "AMRShot": ("Marked 5 s au lieu de 10 : SkullmasherMark remet les 10 s de la page", True),
    "AstralStar": ("plus d'Astral Infection : remise par LegacyHitDebuff", True),
    "AstralStarMagic": ("collision avec les blocs après 30 ticks, mêmes effets", True),
    "BarrelShrapnel": ("Hellfire au lieu de On Fire! (page muette sur les éclats)", True),
    "BaseShortswordProjectile": ("mise en forme seulement", True),
    "BaseSpearProjectile": ("dessin recentré et itemAnimation synchronisé par ai[1] : les cinq lances validées en jeu "
                            "les 30/11 et 03/12", True),
    "BaseSwordHoldoutProjectile": ("classe de base 2.2.2 choisie exprès (Galileo Gladius)", True),
    "Blood": ("API du vol de vie", True),
    "Brimlash2": ("mêmes effets, API", True),
    "BrimlashProj": ("mêmes effets, délai de touche 15", True),
    "BrittleStarMinion": ("sbire refait (orbite autour du joueur puis charges, se « brise » après 3 coups) : validé en jeu les 30/10 et 03/12", True),
    "ChargedBlast": ("plus rapide, durée réduite ; le guidage ne vaut que pour d'autres armes (ai[2])", True),
    "DeathhailBeam": ("LegacyDeathhailBeam remet On Fire! et Frostburn", True),
    "DuststormCloud": ("nuage de 128 px qui dure 3 s (la page : disparaît peu après)", True),
    "FlameBlast": ("traverse les blocs, Holy Flames 3 s en plus (page muette)", True),
    "FlameBurst": ("Holy Flames 3 s en plus (page muette)", True),
    "FuckYou": ("plus de On Fire! : remis par LegacyHitDebuff pour les trois armes", True),
    "GaussFlux": ("délai de touche 10 -> 15", True),
    "GhastlySoulLarge": ("refaite pour le Void Edge (explosion à la mort, guidage) ; Crush Depth remis", True),
    "GhastlySoulMedium": ("refaite pour le Void Edge (explosion à la mort, guidage) ; Crush Depth remis", True),
    "GhastlySoulSmall": ("refaite pour le Void Edge (explosion à la mort, guidage) ; Crush Depth remis", True),
    "HolyExplosionSupreme": ("zone 60 -> 90 px", True),
    "OpalStrike": ("tir refait (traverse 2 ennemis), le même que l'Opal Striker ; page muette", True),
    "RadiantExplosion": ("étoiles d'autres types (vanilla), même pluie", True),
    "ShockTeslaAura": ("Electrified 1 s : remis à 3 s par LegacyHitDebuff", True),
    "ShockblastRound": ("API du vol de vie", True),
    "StickyFeatherAero": ("immunité par type, mêmes effets", True),
    "TeslaAura": ("debuffs changés : TeslaPotionAura remet ceux de la page", True),
    "TotalityFire": ("Hellfire au lieu de On Fire! : remis par LegacyHitDebuff", True),
    "UrchinSpikeFugu": ("Venom remis par LegacyHitDebuff", True),
    "WulfrumBolt": ("API du rendu des traînées", True),
}
DEPTH = 2  # objet -> ses projectiles -> les leurs ; au-delà, on traverse des aides communes sans rapport
# Classes de Calamity que tout le code touche (joueur, utilitaires...) : modifiées à chaque version, sans rapport
# avec un objet précis. Leurs changements d'API cassent la compilation, pas le comportement en silence.
IGNORED = {"CalamityUtils", "CalamityPlayer", "CalamityGlobalNPC", "CalamityGlobalItem", "CalamityGlobalProjectile",
           "CalamityMod", "CalamityKeybinds", "CalamityConfig", "CalamityWorld", "DownedBossSystem", "BossRushEvent",
           "CommonCalamitySounds", "CalamitySounds", "ModdedRarity"}
NOISE = re.compile(r"^\s*(//|///|using |\[|$|[{}();]+$|.*(SetDefault|DisplayName|Tooltip|SacrificeTotal|ResearchUnlockCount"
                   r"|LocalizationCategory|Language\.GetText))")
HEADER = re.compile(r"^// Adapted from Calamity Mod(.*)$", re.M)
HASH = re.compile(r"\b([0-9a-f]{10,40})\b")
WIKI = re.compile(r"///.*Wiki\s*: ([^.\n]+)\.txt")
IDENT = re.compile(r"(?<![.\w])[A-Z]\w+\b")  # pas après un point : DustID.Blood n'est pas la classe Blood
STRIP = re.compile(r'//[^\n]*|/\*.*?\*/|@?"(?:\\.|[^"\\])*"', re.S)  # commentaires et chaînes


def git(*args):
    return subprocess.run(["git", "-C", CALAMITY, *args], capture_output=True, text=True,
                          encoding="utf-8", errors="replace").stdout


def blocks(text):
    """[(classe, base, code)] des classes du fichier (du « class » jusqu'à la classe suivante)."""
    found = [(m.start(), m.group(1), m.group(2)) for m in CLASS_DECL.finditer(text)]
    out = []
    for i, (start, name, base) in enumerate(found):
        end = found[i + 1][0] if i + 1 < len(found) else len(text)
        # le commentaire /// juste au-dessus fait partie de la classe
        head = text.rfind("\n\n", 0, start)
        doc = text[head if head >= 0 else 0:start]
        out.append((name, base, doc + text[start:end]))
    return out


def source_commit(header):
    m = HASH.search(header)
    if m:
        commit = m.group(1)
        # « retiré le ..., commit X » : la dernière version où l'objet existait est le parent
        if "retiré" in header:
            commit += "^"
        return commit
    return BASELINE


def main():
    calamity = load_calamity_classes()  # classe -> (chemin relatif à ROOT, type)
    # notre code : classe -> (code, fichier) ; nos classes masquent celles de Calamity du même nom
    ours, ported = {}, []
    for path in glob.glob(os.path.join(ROOT, "Content", "**", "*.cs"), recursive=True) + \
            glob.glob(os.path.join(ROOT, "Common", "**", "*.cs"), recursive=True):
        text = open(path, encoding="utf-8-sig", errors="replace").read()
        rel = os.path.relpath(path, ROOT).replace("\\", "/")
        header = HEADER.search(text)
        for name, base, code in blocks(text):
            ours[name] = (STRIP.sub("", code), base)
            wiki = WIKI.search(code)
            if header and wiki:
                ported.append((name, wiki.group(1), rel, source_commit(header.group(1))))

    def calamity_refs(root):
        """Classes de Calamity atteintes depuis une de nos classes : {classe: chemin}."""
        seen, todo, refs = {root}, [(root, 0)], {}
        while todo:
            current, depth = todo.pop()
            code, base = ours[current]
            for ident in set(IDENT.findall(code)) | {base.split(".")[-1]}:
                if ident in ours:
                    if ident not in seen and depth < DEPTH:
                        seen.add(ident)
                        todo.append((ident, depth + 1))
                elif ident in calamity and ident not in IGNORED:
                    path, kind = calamity[ident]
                    if kind in CONTENT_KINDS or ident == base.split(".")[-1]:
                        refs[ident] = os.path.relpath(os.path.join(ROOT, path), CALAMITY).replace("\\", "/")
        return refs

    old_paths = {}  # (commit, classe) -> chemin à ce commit

    def path_at(commit, cls, current):
        key = (commit, cls)
        if key not in old_paths:
            if subprocess.run(["git", "-C", CALAMITY, "cat-file", "-e", f"{commit}:{current}"],
                              capture_output=True).returncode == 0:
                old_paths[key] = current
            else:
                hit = git("grep", "-l", "-E", rf"class {cls}\b", commit, "--", "*.cs").splitlines()
                old_paths[key] = hit[0].split(":", 1)[1] if hit else None
        return old_paths[key]

    changes = {}  # (commit, chemin actuel) -> lignes significatives changées (None : classe absente à l'origine)

    def changed(commit, cls, current):
        key = (commit, current)
        if key not in changes:
            old = path_at(commit, cls, current)
            if old is None:
                changes[key] = None
            else:
                diff = git("diff", "-w", "-U0", f"{commit}:{old}", f"HEAD:{current}")
                changes[key] = sum(1 for line in diff.splitlines()
                                   if line[:1] in "+-" and not line.startswith(("+++", "---")) and not NOISE.match(line[1:]))
        return changes[key]

    by_page = {}  # page -> (fichier, commit, {classe: raison}) ; l'objet et ses projectiles citent la même page
    for name, page, rel, commit in ported:
        page = re.sub(r"_(?= |$)", "'", re.sub(r"_s\b", "'s", page))  # nom de fichier du dump -> titre
        entry = by_page.setdefault(page, (rel, commit, {}))
        for cls, path in calamity_refs(name).items():
            n = changed(commit, cls, path)
            if n is None:
                entry[2][cls] = f"`{cls}` (n'existait pas dans la version d'origine)"
            elif n >= THRESHOLD:
                entry[2][cls] = f"`{cls}` ({n} lignes changées)"
    risky, reviewed, safe = [], [], []
    for page in sorted(by_page, key=str.lower):
        rel, commit, reasons = by_page[page]
        if not reasons:
            safe.append((page, rel, commit, []))
            continue
        notes = [reasons[c] + (f" — revu : {REVIEWED[c][0]}" if c in REVIEWED else "") for c in sorted(reasons)]
        done = all(c in REVIEWED and REVIEWED[c][1] for c in reasons)
        (reviewed if done else risky).append((page, rel, commit, notes))

    lines = ["# Portages de l'ancien Calamity : lesquels tester en détail", "",
             "Généré par `tools/legacy_risks.py`, ne pas éditer. Un portage est **à risque** quand il réutilise une classe "
             "de Calamity 2.2.2 (projectile, buff, PNJ, poussière, classe de base) qui a changé de plus de "
             f"{THRESHOLD} lignes significatives depuis la version d'où il vient, ou qui n'existait pas alors. "
             "Les autres n'ont besoin que du test rapide (`docs/TESTS.md`).", "",
             "Limite : sans commit dans l'en-tête du fichier, la version d'origine est 2.0.1.005 ; un portage plus ancien "
             "peut donc avoir des changements de 2022 non vus.", "",
             f"## À risque ({len(risky)})", ""]
    for page, rel, commit, reasons in risky:
        lines.append(f"- [ ] **{page}** (`{rel}`, depuis `{commit}`) : " + ", ".join(reasons))
    lines += ["", f"## Revus, sans risque restant ({len(reviewed)})", "",
              "Classes relues à la main (`REVIEWED` dans l'outil) : les écarts sont voulus ou déjà compensés.", ""]
    for page, rel, commit, reasons in reviewed:
        lines.append(f"- **{page}** (`{rel}`) : " + ", ".join(reasons))
    lines += ["", f"## Test rapide seulement ({len(safe)})", ""]
    lines.append(", ".join(page for page, *_ in safe))
    os.makedirs(os.path.dirname(REPORT), exist_ok=True)
    open(REPORT, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
    print(f"{len(risky)} à risque, {len(reviewed)} revus, {len(safe)} test rapide -> {os.path.relpath(REPORT, ROOT)}")


if __name__ == "__main__":
    main()
