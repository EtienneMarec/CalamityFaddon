"""Lecture de milliers de petits fichiers (pages du wiki, code de Calamity) : la première fois normale, ensuite depuis un cache.

Windows met plusieurs millisecondes à ouvrir chaque fichier ; un fichier inchangé (date et taille) est repris du cache
(dossier temporaire, un fichier par script appelant ; le supprimer ne fait que ralentir le lancement suivant).

    from textcache import read
    text = read(chemin)                        # utf-8, erreurs remplacées, comme open(...).read()
"""
import atexit
import os
import pickle
import sys
import tempfile

_PATH = os.path.join(tempfile.gettempdir(), "calamityfandom_textcache_" + os.path.basename(sys.argv[0] or "x") + ".pickle")
_cache, _used, _dirty = None, {}, False


def read(path, encoding="utf-8"):
    global _cache, _dirty
    if _cache is None:
        try:
            with open(_PATH, "rb") as f:
                _cache = pickle.load(f)
        except (OSError, EOFError, pickle.UnpicklingError, ValueError):
            _cache = {}
    st = os.stat(path)
    key, stamp = (os.path.abspath(path), encoding), (st.st_mtime_ns, st.st_size)
    hit = _cache.get(key)
    if hit is None or hit[0] != stamp:
        with open(path, encoding=encoding, errors="replace") as f:
            hit = (stamp, f.read())
        _dirty = True
        _cache[key] = hit
    _used[key] = hit
    return hit[1]


@atexit.register
def _save():
    if not _dirty:
        return
    temp = _PATH + ".tmp"
    with open(temp, "wb") as f:
        pickle.dump(_used, f, pickle.HIGHEST_PROTOCOL)
    os.replace(temp, _PATH)
