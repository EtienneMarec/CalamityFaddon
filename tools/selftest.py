"""Lance un serveur tModLoader sans interface avec CALFANDOM_SELFTEST=1 et affiche le résultat de l'auto-test
(Common/Debug/SelfTest.cs).
Écrit aussi les bilans calculés en jeu dans reports/ (ex. reports/recipes.md). Le mod doit avoir été construit (dotnet build) et le jeu fermé.

Usage : python tools/selftest.py [--mode Minimal|FullFandom|CalamityPlus|all]   (CalamityPlus par défaut ; all = les trois couches)
Les rapports de reports/ ne sont écrits qu'en mode CalamityPlus (le mode par défaut du mod).
Code de sortie : 0 si tout passe, 1 sinon.
"""
import os
import queue
import re
import subprocess
import threading
import time
import sys

TML = r"C:\Program Files (x86)\Steam\steamapps\common\tModLoader"
WORKSHOP = r"C:\Program Files (x86)\Steam\steamapps\workshop"


MODES = ["Minimal", "FullFandom", "CalamityPlus"]


def stale_tmod():
    """Vrai si le .tmod est plus ancien qu'un fichier source : le build a échoué (souvent TML003, jeu ouvert) et
    l'auto-test testerait l'ancienne version du mod."""
    root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    tmod = os.path.join(os.path.dirname(os.path.dirname(root)), "Mods", "CalamityFandom.tmod")
    if not os.path.exists(tmod):
        return True
    built = os.path.getmtime(tmod)
    for folder in ("Common", "Content", "WikiData", "Localization", "Assets", "Balance"):
        for dirpath, _, files in os.walk(os.path.join(root, folder)):
            if any(os.path.getmtime(os.path.join(dirpath, f)) > built for f in files):
                return True
    return False


def broken_localization():
    """Premier fichier hjson qui ne se lit pas (message d'erreur), ou None. tModLoader refuse alors de charger le mod."""
    import hjson
    root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    folder = os.path.join(root, "Localization", "en-US")
    for name in sorted(os.listdir(folder)):
        if name.endswith(".hjson"):
            try:
                hjson.load(open(os.path.join(folder, name), encoding="utf-8"))
            except Exception as e:  # noqa: BLE001 — toute erreur de syntaxe
                return f"{name} : {e}"
    return None


def duplicate_classes():
    """Classes de même nom et de même famille (ModProjectile, ModItem...) : tModLoader refuse de charger le mod
    (« Cannot add two ... with the same name ») et le désactive."""
    import re
    root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    found = []  # (nom, base, fichier)
    for folder in ("Content", "Common"):
        for dirpath, _, files in os.walk(os.path.join(root, folder)):
            for f in files:
                if f.endswith(".cs"):
                    text = open(os.path.join(dirpath, f), encoding="utf-8").read()
                    for m in re.finditer(r"^\s*public (?:sealed |abstract )?class (\w+)(?:<[^>]*>)?\s*:\s*([\w.]+)", text, re.M):
                        found.append((m.group(1), m.group(2).split(".")[-1], f))
    bases = {n: b for n, b, _ in found}

    def family(base):
        seen = 0
        while base in bases and seen < 10:
            base, seen = bases[base], seen + 1
        return {"RogueWeapon": "ModItem"}.get(base, base)

    groups = {}
    for n, b, f in found:
        groups.setdefault((n, family(b)), []).append(f)
    # Contenu créé depuis les données (WikiEnemy, WikiMaterial) : mêmes noms interdits
    import json
    data = os.path.join(root, "WikiData")
    for e in json.load(open(os.path.join(data, "enemies.json"), encoding="utf-8")).get("enemies", []):
        groups.setdefault((e["name"], "ModNPC"), []).append("enemies.json")
    for m in json.load(open(os.path.join(data, "items.json"), encoding="utf-8")).get("materials", []):
        groups.setdefault((m["name"], "ModItem"), []).append("items.json")
    return [f"{n} ({fam}) : {', '.join(fs)}" for (n, fam), fs in groups.items() if len(fs) > 1]


def oversized_numbers():
    """Entiers hors des 32 bits dans WikiData/*.json : System.Text.Json refuse de les lire en int et le mod ne se charge
    pas (12/12 : quantité vandalisée de la page Amazon Prime)."""
    import json
    data = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "WikiData")
    found = []

    def walk(o, path):
        if isinstance(o, dict):
            for k, v in o.items():
                walk(v, path + [str(k)])
        elif isinstance(o, list):
            for v in o:
                walk(v, path)
        elif isinstance(o, int) and not isinstance(o, bool) and abs(o) > 2**31 - 1:
            found.append("/".join(path))

    for name in sorted(os.listdir(data)):
        if name.endswith(".json"):
            walk(json.load(open(os.path.join(data, name), encoding="utf-8")), [name])
    return found


ENABLED = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))), "Mods", "enabled.json")


def mod_enabled():
    return not os.path.exists(ENABLED) or "CalamityFandom" in open(ENABLED, encoding="utf-8").read()


def main():
    if not mod_enabled():
        sys.exit("CalamityFandom n'est pas activé (Mods/enabled.json) : tModLoader le désactive après un plantage au chargement.")
    if stale_tmod():
        sys.exit("Le .tmod est plus ancien que les sources : relancer dotnet build avec le jeu fermé (erreur TML003 sinon).")
    bad = broken_localization()
    if bad:
        sys.exit("Fichier de localisation invalide (le mod ne se chargerait pas, le serveur attendrait 10 min) : " + bad)
    big = oversized_numbers()
    if big:
        sys.exit("Entiers trop grands pour un int (le mod ne se chargerait pas) : " + " ; ".join(big[:5]))
    dups = duplicate_classes()
    if dups:
        sys.exit("Classes en double (le mod ne se chargerait pas) : " + " ; ".join(dups))
    # Debuffs infligés par chaque arme et chaque ennemi (Common/Debug/DebuffDump.cs), lus par tools/check_debuffs.py
    if "--debuffs" in sys.argv:
        os.environ["CALFANDOM_DEBUFFS"] = "1"
    mode = sys.argv[sys.argv.index("--mode") + 1] if "--mode" in sys.argv else "CalamityPlus"
    results = [run(m) for m in (MODES if mode == "all" else [mode])]
    sys.exit(0 if all(results) else 1)


def run(mode):
    print(f"===== mode {mode}")
    mods = open(ENABLED, "rb").read() if os.path.exists(ENABLED) else None
    reports = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "reports")
    env = dict(os.environ, CALFANDOM_SELFTEST="1", CALFANDOM_REPORTS=reports, CALFANDOM_MODE=mode,
               CALFANDOM_DUMP=os.path.join(os.path.dirname(reports), "data"))
    # Lecture ligne à ligne : on arrête le serveur dès que le chargement du mod échoue (sinon il attendrait 10 minutes)
    proc = subprocess.Popen(
        ["dotnet", "tModLoader.dll", "-server", "-steamworkshopfolder", WORKSHOP],
        cwd=TML, env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True,
        encoding="utf-8", errors="replace")
    output, failed = [], None
    # Lecture dans un fil à part : la limite de temps s'applique même si le serveur ne dit plus rien (blocage)
    lines_q = queue.Queue()
    threading.Thread(target=lambda: [lines_q.put(l) for l in proc.stdout] + [lines_q.put(None)], daemon=True).start()
    deadline = time.time() + 600
    silent = time.time()
    while True:
        try:
            line = lines_q.get(timeout=5)
            silent = time.time()
        except queue.Empty:
            # Erreur de chargement attrapée en silence : tModLoader désactive le mod et recharge les autres sans lui
            if not mod_enabled():
                failed = "chargement du mod en erreur"
                break
            if time.time() < min(silent + 240, deadline):
                continue
            failed = "serveur bloqué (plus de 4 minutes sans sortie)" if time.time() < deadline else "délai de 10 minutes dépassé"
            break
        if line is None:
            break
        output.append(line.rstrip("\n"))
        if "An error occurred while loading" in line or "Cannot add two" in line:
            failed = line.strip()
        if failed and len(output) > 400:
            break
        if failed and "error was caused by" in line:
            failed += " / " + line.strip()
            break
        if time.time() > deadline:
            failed = "délai de 10 minutes dépassé"
            break
    if proc.poll() is None:
        proc.kill()
    proc.wait()
    if mods and not mod_enabled():
        open(ENABLED, "wb").write(mods)  # la liste des mods de l'utilisateur, telle qu'elle était
    lines = [l for l in output if "[SELFTEST]" in l]
    # tModLoader peut attraper l'erreur de chargement sans rien écrire dans la console (« Silently Caught Exception »),
    # désactiver le mod et recharger les autres : l'erreur est alors seulement dans server.log
    if not lines:
        log = os.path.join(TML, "tModLoader-Logs", "server.log")
        if os.path.exists(log):
            text = open(log, encoding="utf-8", errors="replace").read()
            i = text.find("An error occurred while loading CalamityFandom")
            if i >= 0:
                cause = re.search(r"System\.Exception: ([^\r\n]+)", text[i:])
                failed = "chargement du mod en erreur (server.log) : " + (cause.group(1) if cause else text[i:i + 200])
    if failed or not lines:
        print("\n".join(output[-40:]))
        print("Le mod n'a pas chargé : " + (failed or "aucune sortie d'auto-test") + " (voir tModLoader-Logs/server.log)")
        return False
    for l in lines:
        print(l)
    return any("RESULT PASS" in l for l in lines)


if __name__ == "__main__":
    main()
