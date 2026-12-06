"""Publie l'export de tools/miraheze_export.py sur le wiki en ligne (Miraheze) par l'API MediaWiki, avec un mot de
passe de bot (Special:BotPasswords).

Préparation (une fois) : créer miraheze/bot.json (dossier ignoré par git, ne jamais le commiter) :
  {"api": "https://calamityfaddon.miraheze.org/w/api.php", "username": "Pseudo@nom-du-bot", "password": "..."}

Usage :
  python tools/miraheze_sync.py status                 # hors ligne : pages et fichiers changés depuis le dernier envoi
  python tools/miraheze_sync.py pages [--dry-run]      # envoie les pages changées
  python tools/miraheze_sync.py files [--dry-run]      # envoie les images et sons (convertis en vrais PNG/GIF)
  python tools/miraheze_sync.py functions              # fonctions {{#...}} utilisées mais absentes du wiki
  options : --only "Titre" (plusieurs fois), --limit N, --delay S, --workers N (files), --max-mb M (files), --force (écrase aussi les pages modifiées sur le wiki)

Sécurité des modifications faites sur le wiki : une page dont la dernière version en ligne n'est ni identique à
l'export ni celle que le bot a envoyée la dernière fois (miraheze/state.json) a été modifiée à la main ; elle est
sautée et listée dans miraheze/conflicts.md (à reporter dans wiki/ du dépôt, ou --force pour l'écraser).
"""
import argparse
import re
from collections import Counter
import hashlib
import io
import json
import os
import sys
import queue
import time
from concurrent.futures import ThreadPoolExecutor, as_completed

import requests

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "miraheze")
STATE = os.path.join(OUT, "state.json")
USER_AGENT = "CalamityFaddonSync/1.0 (MediaWiki bot; python-requests)"
SUMMARY = "Sync from the mod repository"
BATCH = 50


def sha1(data):
    return hashlib.sha1(data).hexdigest()


def load_json(path, default):
    if not os.path.isfile(path):
        return default
    with open(path, encoding="utf-8") as f:
        return json.load(f)


def save_state(state):
    # « pages » et « files » peuvent tourner en même temps : on fusionne avec l'état sur le disque au lieu de l'écraser
    disk = load_json(STATE, {"pages": {}, "files": {}})
    for kind in ("pages", "files"):
        disk.setdefault(kind, {}).update(state.get(kind, {}))
        state[kind] = disk[kind]
    tmp = STATE + ".tmp"
    with open(tmp, "w", encoding="utf-8") as f:
        json.dump(state, f, ensure_ascii=False, indent=0)
    os.replace(tmp, STATE)


# ---------------------------------------------------------------------------------------------------- fichiers
def file_bytes(title, rel):
    """Contenu à envoyer : les sprites du Fandom sont souvent du WebP sous une extension .png/.gif."""
    path = os.path.join(ROOT, rel)
    raw = open(path, "rb").read()
    ext = os.path.splitext(title)[1].lower()
    if ext not in (".png", ".gif", ".jpg", ".jpeg"):
        return raw
    from PIL import Image, ImageSequence
    img = Image.open(io.BytesIO(raw))
    real = (img.format or "").upper()
    want = {".png": "PNG", ".gif": "GIF", ".jpg": "JPEG", ".jpeg": "JPEG"}[ext]
    if real == want:
        return raw
    buf = io.BytesIO()
    if want == "GIF":
        frames, durations = [], []
        for frame in ImageSequence.Iterator(img):
            frames.append(frame.convert("RGBA"))
            durations.append(frame.info.get("duration", img.info.get("duration", 100)) or 100)
        frames[0].save(buf, "GIF", save_all=True, append_images=frames[1:], duration=durations, loop=0, disposal=2,
                       optimize=False)
    elif want == "JPEG":
        img.convert("RGB").save(buf, "JPEG", quality=95)
    else:
        img.seek(0)
        img.convert("RGBA").save(buf, "PNG", optimize=True)
    return buf.getvalue()


def shrink_gif(data, limit):
    """GIF trop gros pour Miraheze : réenregistré optimisé, puis images de plus en plus petites jusqu'à passer sous la limite."""
    from PIL import Image, ImageSequence
    img = Image.open(io.BytesIO(data))
    frames, durations = [], []
    for frame in ImageSequence.Iterator(img):
        frames.append(frame.convert("RGBA"))
        durations.append(frame.info.get("duration", img.info.get("duration", 100)) or 100)
    for scale in (1.0, 0.8, 0.65, 0.5, 0.4, 0.3):
        size = (max(1, int(frames[0].width * scale)), max(1, int(frames[0].height * scale)))
        small = [f if scale == 1.0 else f.resize(size, Image.BILINEAR) for f in frames]
        buf = io.BytesIO()
        small[0].save(buf, "GIF", save_all=True, append_images=small[1:], duration=durations, loop=0, disposal=2, optimize=True)
        if buf.tell() <= limit:
            return buf.getvalue()
    return data


def source_key(rel):
    """Empreinte du fichier source : un sprite remplacé est renvoyé."""
    return sha1(open(os.path.join(ROOT, rel), "rb").read())


def file_description(rel, title):
    name = title[len("File:"):]
    if rel.startswith("wiki_sprites_custom/"):
        return "{{Faddon file}}"
    if rel.startswith("terraria_sprites/"):
        return "{{Terraria file|" + name + "}}"
    return "{{Fandom file|" + name + "}}"


# ---------------------------------------------------------------------------------------------------- API
class Wiki:
    def __init__(self, cfg):
        self.api = cfg["api"]
        self.cfg = cfg  # pour ouvrir d'autres sessions (--workers)
        self.s = requests.Session()
        self.s.headers["User-Agent"] = USER_AGENT
        self.username = cfg["username"]
        self.user = cfg["username"].split("@")[0]
        token = self.get(action="query", meta="tokens", type="login")["query"]["tokens"]["logintoken"]
        r = self.post(action="login", lgname=cfg["username"], lgpassword=cfg["password"], lgtoken=token)
        if r.get("login", {}).get("result") != "Success":
            sys.exit("Connexion refusée : " + json.dumps(r.get("login", r))[:300])
        self.csrf = self.get(action="query", meta="tokens")["query"]["tokens"]["csrftoken"]
        print("Connecté en tant que", self.user)

    def _call(self, method, params, files=None):
        params = dict(params, format="json", formatversion="2", maxlag="5")
        # coupures de quelques minutes (SSL, DNS, 524) : jusqu'à ~40 min d'attente cumulée avant d'abandonner
        for attempt in range(16):
            try:
                if method == "GET":
                    r = self.s.get(self.api, params=params, timeout=60)
                else:
                    r = self.s.post(self.api, data=params, files=files, timeout=300)
            except requests.RequestException as e:
                print("  réseau :", str(e)[-120:], "- nouvel essai")
                time.sleep(min(15 * (attempt + 1), 300))
                continue
            if r.status_code in (429, 502, 503, 504):
                time.sleep(int(r.headers.get("Retry-After", 15 * (attempt + 1))))
                continue
            try:
                data = r.json()
            except ValueError:  # page d'erreur HTML du serveur (coupure, maintenance) : on réessaie
                print(f"  réponse non JSON (HTTP {r.status_code}) - nouvel essai")
                time.sleep(min(15 * (attempt + 1), 300))
                continue
            code = data.get("error", {}).get("code")
            if code == "maxlag":
                time.sleep(int(r.headers.get("Retry-After", 5)))
                continue
            if code == "ratelimited":
                print("  limite de débit, pause de 60 s")
                time.sleep(60)
                continue
            return data
        sys.exit("L'API ne répond plus, arrêt (relancer : le travail fait est gardé)")

    def get(self, **params):
        return self._call("GET", params)

    def post(self, files=None, **params):
        return self._call("POST", params, files)

    def revisions(self, titles):
        """titre -> (sha1, utilisateur) de la dernière version, None si la page n'existe pas."""
        out = {}
        for i in range(0, len(titles), BATCH):
            chunk = titles[i:i + BATCH]
            data = self.get(action="query", prop="revisions", rvprop="sha1|user", rvslots="main", titles="|".join(chunk))
            names = {n["from"]: n["to"] for n in data["query"].get("normalized", [])}
            found = {}
            for p in data["query"]["pages"]:
                rev = (p.get("revisions") or [None])[0]
                if rev:
                    main = rev.get("slots", {}).get("main", {})
                    sha = main.get("sha1") or rev.get("sha1")
                    if not sha:
                        print("  révision sans empreinte :", p["title"], json.dumps(rev)[:200])
                    found[p["title"]] = (sha, rev.get("user"))
                else:
                    found[p["title"]] = None
            for t in chunk:
                out[t] = found.get(names.get(t, t))
        return out

    def file_sha1(self, titles):
        out = {}
        for i in range(0, len(titles), BATCH):
            chunk = titles[i:i + BATCH]
            data = self.get(action="query", prop="imageinfo", iiprop="sha1", titles="|".join(chunk))
            names = {n["from"]: n["to"] for n in data["query"].get("normalized", [])}
            found = {p["title"]: (p.get("imageinfo") or [{}])[0].get("sha1") for p in data["query"]["pages"]}
            for t in chunk:
                out[t] = found.get(names.get(t, t))
        return out

    def edit(self, title, text):
        r = self.post(action="edit", title=title, text=text, summary=SUMMARY, bot="1", token=self.csrf)
        if r.get("edit", {}).get("result") != "Success":
            return json.dumps(r.get("error", r))[:300]
        return None

    def upload(self, title, data, text):
        name = title[len("File:"):]
        r = self.post(files={"file": (name, data)}, action="upload", filename=name, text=text, comment=SUMMARY,
                      ignorewarnings="1", token=self.csrf)
        # fileexists-no-change : l'envoi précédent est arrivé mais sa réponse s'est perdue (coupure, 524)
        if r.get("upload", {}).get("result") != "Success" and r.get("error", {}).get("code") != "fileexists-no-change":
            return json.dumps(r.get("error", r))[:300]
        return None


# ---------------------------------------------------------------------------------------------------- commandes
def selected(items, args):
    keys = [k for k in items if not args.only or k in args.only]
    return keys[:args.limit] if args.limit else keys


def cmd_status(args):
    state = load_json(STATE, {"pages": {}, "files": {}})
    pages = load_json(os.path.join(OUT, "pages.json"), {})
    files = load_json(os.path.join(OUT, "files.json"), {})
    changed = [t for t, x in pages.items() if state["pages"].get(t) != sha1(x.encode("utf-8"))]
    new_files = [t for t in files if state["files"].get(t) != source_key(files[t])]
    print(f"{len(pages)} pages, dont {len(changed)} à envoyer ; {len(files)} fichiers, dont {len(new_files)} à envoyer")
    for t in changed[:20]:
        print("  page :", t)


def cmd_pages(args, wiki):
    state = load_json(STATE, {"pages": {}, "files": {}})
    pages = load_json(os.path.join(OUT, "pages.json"), None)
    if pages is None:
        sys.exit("Lancer d'abord tools/miraheze_export.py")
    local = {t: sha1(x.encode("utf-8")) for t, x in pages.items()}
    todo = [t for t in selected(pages, args) if state["pages"].get(t) != local[t] or args.only]
    print(f"{len(todo)} pages à comparer avec le wiki")
    conflicts, errors, done = [], [], 0
    for i in range(0, len(todo), BATCH):
        chunk = todo[i:i + BATCH]
        remote = wiki.revisions(chunk)
        for t in chunk:
            rev = remote.get(t)
            if rev and rev[0] == local[t]:
                state["pages"][t] = local[t]
                continue
            # Dernière version envoyée par le bot lui-même : pas une modification à la main (MediaWiki normalise le texte
            # envoyé, son empreinte diffère alors de celle de l'export gardée dans state.json)
            if rev and not args.force and rev[0] != state["pages"].get(t) and rev[1] != wiki.user:
                conflicts.append((t, rev[1]))
                continue
            if args.dry_run:
                print("  à envoyer :", t, "(création)" if not rev else "")
                continue
            err = wiki.edit(t, pages[t])
            if err:
                errors.append((t, err))
                print("  ÉCHEC", t, err)
            else:
                state["pages"][t] = local[t]
                done += 1
            time.sleep(args.delay)
        save_state(state)
        print(f"  {min(i + BATCH, len(todo))}/{len(todo)} ({done} envoyées)")
    report(conflicts, errors, "pages")


def cmd_files(args, wiki):
    state = load_json(STATE, {"pages": {}, "files": {}})
    files = load_json(os.path.join(OUT, "files.json"), None)
    if files is None:
        sys.exit("Lancer d'abord tools/miraheze_export.py")
    source = {t: source_key(files[t]) for t in selected(files, args)}
    todo = [t for t in source if state["files"].get(t) != source[t] or args.only]
    print(f"{len(todo)} fichiers à comparer avec le wiki")
    errors, done = [], 0
    workers = max(1, args.workers)
    free = queue.Queue()  # sessions libres : une session (requests.Session) ne sert qu'un envoi à la fois
    for w in [wiki] + [Wiki(wiki.cfg) for _ in range(workers - 1)]:
        free.put(w)

    def send(t, data):
        w = free.get()
        try:
            err = w.upload(t, data, file_description(files[t], t))
            time.sleep(args.delay)
            return err
        finally:
            free.put(w)

    for i in range(0, len(todo), BATCH):
        chunk = todo[i:i + BATCH]
        remote = wiki.file_sha1(chunk)
        uploads = []
        for t in chunk:
            try:
                data = file_bytes(t, files[t])
                if len(data) > args.max_mb * 1024 * 1024 and t.lower().endswith(".gif"):
                    data = shrink_gif(data, int(args.max_mb * 1024 * 1024))
            except Exception as e:  # image illisible : on la signale et on continue
                errors.append((t, f"conversion : {e}"))
                continue
            if remote.get(t) == sha1(data):
                state["files"][t] = source[t]
                continue
            if args.dry_run:
                print("  à envoyer :", t)
                continue
            if len(data) > args.max_mb * 1024 * 1024:  # Miraheze coupe la connexion sur les très gros envois
                errors.append((t, f"trop gros ({len(data) / 1048576:.1f} Mo > --max-mb {args.max_mb}), non envoyé"))
                print("  IGNORÉ (trop gros)", t)
                continue
            uploads.append((t, data))
        # envois en parallèle : une session connectée par fil (--workers)
        with ThreadPoolExecutor(workers) as pool:
            futures = {pool.submit(send, t, data): t for t, data in uploads}
            for fut in as_completed(futures):
                t = futures[fut]
                err = fut.result()  # SystemExit (API muette) remonte ici
                if err:
                    errors.append((t, err))
                    print("  ÉCHEC", t, err)
                else:
                    state["files"][t] = source[t]
                    done += 1
        save_state(state)
        print(f"  {min(i + BATCH, len(todo))}/{len(todo)} ({done} envoyés)")
    report([], errors, "fichiers")


def report(conflicts, errors, kind):
    path = os.path.join(OUT, "conflicts.md")
    lines = [f"# Dernier envoi ({kind}, {time.strftime('%Y-%m-%d %H:%M')})", ""]
    if conflicts:
        lines += ["## Pages modifiées sur le wiki (non écrasées)", "",
                  "Reporter la modification dans `wiki/` du dépôt, ou relancer avec `--force --only \"Titre\"`.", ""]
        lines += [f"- {t} (dernière modification : {u})" for t, u in conflicts]
        lines.append("")
    if errors:
        lines += ["## Échecs", ""] + [f"- {t} : {e}" for t, e in errors] + [""]
    with open(path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines))
    print(f"{len(conflicts)} conflit(s), {len(errors)} échec(s) -> {os.path.relpath(path, ROOT)}")


def cmd_functions(args, wiki):
    """Fonctions d'analyseur ({{#nom:...}}) utilisées dans pages.json et absentes du wiki (extension non installée)."""
    pages = load_json(os.path.join(OUT, "pages.json"), None) or {}
    used = Counter()
    for text in pages.values():
        used.update(m.lower() for m in re.findall(r"\{\{\s*#([A-Za-z_]+)\s*:", text))
    data = wiki.get(action="query", meta="siteinfo", siprop="functionhooks|extensions")["query"]
    hooks = {h.lower() for h in data.get("functionhooks", [])}
    missing = {f: n for f, n in used.items() if f not in hooks}
    print(f"{len(used)} fonctions utilisées, {len(missing)} absentes du wiki :")
    for f, n in sorted(missing.items(), key=lambda x: -x[1]):
        print(f"  #{f} ({n})")
    print("Extensions :", ", ".join(sorted(e.get("name", "?") for e in data.get("extensions", []))))


def cmd_missing(args, wiki):
    """Fichiers utilisés par des pages mais absents du wiki (rouges), ou pris sur Wikimedia Commons (InstantCommons)."""
    used, cont = [], {}
    while True:
        data = wiki.get(action="query", list="allfileusages", afunique=1, aflimit="max", **cont)
        used += ["File:" + x["title"].split(":", 1)[1] for x in data["query"]["allfileusages"]]
        if "continue" not in data:
            break
        cont = data["continue"]
    missing, shared = [], []
    for i in range(0, len(used), BATCH):
        chunk = used[i:i + BATCH]
        data = wiki.get(action="query", prop="imageinfo", iiprop="size", titles="|".join(chunk))
        for pg in data["query"]["pages"]:
            repo = pg.get("imagerepository", "")
            if repo == "local":
                continue
            (shared if repo == "shared" else missing).append(pg["title"])
    path = os.path.join(OUT, "missing_files.md")
    with open(path, "w", encoding="utf-8") as f:
        lines = [f"# Fichiers utilisés mais pas sur le wiki", "", f"{len(used)} fichiers utilisés.", "",
                 f"## Pris sur Wikimedia Commons (InstantCommons) : {len(shared)}", ""]
        lines += [f"- {t}" for t in sorted(shared)]
        lines += ["", f"## Absents : {len(missing)}", ""]
        lines += [f"- {t}" for t in sorted(missing)]
        f.write("\n".join(lines) + "\n")
    print(f"{len(used)} fichiers utilisés : {len(shared)} pris sur Commons, {len(missing)} absents -> {path}")


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("command", choices=["status", "pages", "files", "functions", "missing"])
    ap.add_argument("--only", action="append", help="titre exact (plusieurs fois possible)")
    ap.add_argument("--limit", type=int, default=0)
    ap.add_argument("--delay", type=float, default=0.5, help="pause entre deux envois (secondes)")
    ap.add_argument("--dry-run", action="store_true", help="compare avec le wiki sans rien envoyer")
    ap.add_argument("--workers", type=int, default=1, help="fichiers envoyés en même temps (une session par envoi)")
    ap.add_argument("--max-mb", type=float, default=8, help="taille maximale d'un fichier envoyé (Mo) ; au-delà : signalé, pas envoyé")
    ap.add_argument("--force", action="store_true", help="écrase aussi les pages modifiées sur le wiki")
    args = ap.parse_args()
    if args.command == "status":
        return cmd_status(args)
    cfg = load_json(os.path.join(OUT, "bot.json"), None)
    if not cfg:
        sys.exit("Créer miraheze/bot.json (voir l'aide : python tools/miraheze_sync.py -h)")
    wiki = Wiki(cfg)
    {"pages": cmd_pages, "files": cmd_files, "functions": cmd_functions, "missing": cmd_missing}[args.command](args, wiki)


if __name__ == "__main__":
    main()
