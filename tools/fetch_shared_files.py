"""Fichiers que le wiki Fandom de Calamity affichait sans les héberger :

- images du wiki Terraria de Fandom (dépôt partagé « terraria_gamepedia ») : sprites de Terraria (Pearlwood.png,
  Bestiary Snow.png, Frostburn.png...) -> terraria_sprites/ (ignoré par git, comme fandom_sprites/) ;
- redirections de fichiers (File:Wall of Bronze.png -> File:The Wall of Bronze.png) -> fandom_dump_extra/file_redirects.json.

tools/miraheze_export.py envoie les premiers comme les sprites du Fandom et crée les redirections sur le wiki Miraheze.

    python tools/fetch_shared_files.py            # liste et télécharge (fichiers déjà là : sautés)
    python tools/fetch_shared_files.py --dry-run  # liste seulement
"""
import argparse
import json
import os
import time
import urllib.parse

import requests

API = "https://calamitymod.fandom.com/api.php"
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "terraria_sprites")
REDIRECTS = os.path.join(ROOT, "fandom_dump_extra", "file_redirects.json")
SESSION = requests.Session()
SESSION.headers["User-Agent"] = "CalamityFandom-dump/1.0"


def api(**params):
    params.update(format="json", formatversion="2")
    for attempt in range(6):
        try:
            r = SESSION.get(API, params=params, timeout=60)
            return r.json()
        except Exception:
            time.sleep(3 + 5 * attempt)
    raise RuntimeError(params)


def file_name(title):
    """Nom de fichier local : celui du titre, espaces en tirets bas (comme fandom_sprites/)."""
    return title.split(":", 1)[1].replace(" ", "_")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--dry-run", action="store_true")
    args = ap.parse_args()

    used, cont = [], {}
    while True:
        d = api(action="query", list="allfileusages", afunique=1, aflimit="max", **cont)
        used += ["File:" + x["title"].split(":", 1)[1] for x in d["query"]["allfileusages"]]
        if "continue" not in d:
            break
        cont = d["continue"]
    print(len(used), "fichiers utilisés sur le Fandom")

    shared, redirects = {}, {}
    for i in range(0, len(used), 50):
        chunk = used[i:i + 50]
        d = api(action="query", titles="|".join(chunk), redirects=1, prop="imageinfo", iiprop="url|size")
        q = d["query"]
        for r in q.get("redirects", []):
            redirects[r["from"]] = r["to"]
        for p in q["pages"]:
            if p.get("imagerepository") == "shared" and p.get("imageinfo"):
                info = p["imageinfo"][0]
                shared[p["title"]] = (info["url"], info.get("size", 0))
    total = sum(s for _, s in shared.values())
    print(f"{len(shared)} images du wiki Terraria ({total / 1048576:.1f} Mo), {len(redirects)} redirections de fichiers")

    os.makedirs(os.path.dirname(REDIRECTS), exist_ok=True)
    json.dump(dict(sorted(redirects.items())), open(REDIRECTS, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    if args.dry_run:
        return
    os.makedirs(OUT, exist_ok=True)
    done = 0
    for title, (url, _) in sorted(shared.items()):
        path = os.path.join(OUT, file_name(title))
        if os.path.exists(path):
            continue
        for attempt in range(5):
            try:
                r = SESSION.get(url, timeout=120)
                if r.status_code == 200:
                    open(path, "wb").write(r.content)
                    done += 1
                    break
            except requests.RequestException:
                pass
            time.sleep(3 + 5 * attempt)
        else:
            print("  ÉCHEC", title, urllib.parse.unquote(url))
        if done and done % 200 == 0:
            print(f"  {done} téléchargées")
    print(done, "téléchargées ->", OUT)


if __name__ == "__main__":
    main()
