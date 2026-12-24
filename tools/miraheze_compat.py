"""Adapte l'export du wiki aux extensions de Miraheze (appelé par tools/miraheze_export.py).

Le Fandom avait des extensions que calamityfaddon.miraheze.org n'a pas (liste : python tools/miraheze_sync.py functions) :
- ParserPower : {{#or:a|b}} -> {{#if:a|a|b}} ; {{#trim:x}} -> {{#if:1|x}} (#if renvoie sa branche sans espaces) ;
  balises <esc></esc> retirées ;
- Cargo : {{#cargo_declare}} / {{#cargo_attach}} retirés ; Module:Item n'interroge plus son cache de tailles d'images
  (Cargo + #imgw/#imgh) mais lit la taille sur le fichier (mw.title) ; Module:Recipes interroge Module:Recipes/data (généré ici depuis les pages Recipes_*_register)
  au lieu de la table Cargo, avec l'émulateur tools/miraheze/RecipesCargoShim.lua ;
- LuaCache : require retiré de Module:Recipes (pas utilisé).
Le dossier wiki/ reste la copie fidèle du Fandom : ces changements ne touchent que miraheze/pages.json.
"""
import glob
import os
import re

from gen_recipes import split_all, extract_template

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SHIM = os.path.join(ROOT, "tools", "miraheze", "RecipesCargoShim.lua")
REGISTER = re.compile(r"\{\{\s*[Rr]ecipes/register\s*\|")


def _template_end(text, start):
    """Indice juste après le }} qui ferme le {{ ouvert en start (imbrications {{ }} comprises)."""
    depth, i = 0, start
    while i < len(text):
        two = text[i:i + 2]
        if two == "{{":
            depth += 1
            i += 2
        elif two == "}}":
            depth -= 1
            i += 2
            if depth == 0:
                return i
        else:
            i += 1
    return -1


def _split_args(body):
    """Arguments d'un appel de fonction {{#nom:a|b|...}} (corps après « : »), en ignorant les | imbriqués."""
    parts, depth, cur, i = [], 0, [], 0
    while i < len(body):
        two = body[i:i + 2]
        if two in ("{{", "[["):
            depth += 1
            cur.append(two)
            i += 2
            continue
        if two in ("}}", "]]"):
            depth -= 1
            cur.append(two)
            i += 2
            continue
        if body[i] == "|" and depth == 0:
            parts.append("".join(cur))
            cur = []
        else:
            cur.append(body[i])
        i += 1
    parts.append("".join(cur))
    return parts


def _rewrite_function(text, name, rewrite):
    """Remplace chaque {{#name:...}} par rewrite(arguments) (ou le retire si rewrite renvoie "")."""
    pattern = re.compile(r"\{\{\s*#" + name + r"\s*:")
    pos = 0
    while True:
        m = pattern.search(text, pos)
        if not m:
            return text
        end = _template_end(text, m.start())
        if end < 0:
            return text
        args = _split_args(text[m.end():end - 2])
        new = rewrite(args)
        # les arguments peuvent eux-mêmes contenir la fonction : on repart du début du remplacement
        text = text[:m.start()] + new + text[end:]
        pos = m.start()


def _or(args):
    first, rest = args[0], args[1:]
    if not rest:
        return first
    return "{{#if:" + first + "|" + first + "|" + _or(rest) + "}}"


def _loot_mode_line(line):
    """Ligne de butin d'infobox écrite en {{mode|Full Fandom|Calamity++}} champ par champ (Abyss Bar du Desert Scourge,
    lue ainsi par tools/gen_loot.py) : l'infobox ne sait pas afficher {{mode}} dans un nom d'objet (noms d'images cassés).
    Le wiki en ligne montre la version Calamity++ (mode par défaut), champs vides retirés."""
    fields = _split_args(line.strip()[1:])
    out = []
    for f in fields:
        v = f.strip()
        if v.lower().startswith("{{mode|") and _template_end(v, 0) == len(v):
            args = _split_args(v[2:-2])
            v = args[2].strip() if len(args) > 2 else ""
        if v:
            out.append(v)
    return "| " + "|".join(out)


def fix_wikitext(text):
    if "\n| {{mode|" in text or "\n|{{mode|" in text:
        # Dans un tableau, « | {{mode|...}} » est une cellule : elle garde ses deux valeurs
        lines, depth = text.split("\n"), 0
        for i, l in enumerate(lines):
            start = re.sub(r"^(?:[:*\s]|</?\w+[^<>]*>)+", "", l)  # « </noinclude>{| »
            if start.startswith("{|"):
                depth += 1
            elif start.startswith("|}") and not start.startswith("|}}"):
                depth = max(0, depth - 1)
            elif not depth and re.match(r"\|\s*\{\{mode\|", l):
                lines[i] = _loot_mode_line(l)
        text = "\n".join(lines)
    # ParserPower : <esc>...</esc> protège | et = dans un argument ; aucun texte protégé du wiki n'en contient au premier
    # niveau (vérifié le 07/12 : Modifier/l10n, Schematic/l10n), les balises sont donc simplement retirées
    text = text.replace("<esc>", "").replace("</esc>", "")
    if "{{#" not in text and "{{ #" not in text:
        return text
    text = _rewrite_function(text, "or", _or)
    text = _rewrite_function(text, "trim", lambda a: "{{#if:1|" + "|".join(a) + "}}")
    text = _rewrite_function(text, "cargo_declare", lambda a: "")
    text = _rewrite_function(text, "cargo_attach", lambda a: "")
    return text


def _replace_once(text, old, new, title):
    if text.count(old) != 1:
        raise SystemExit(f"miraheze_compat : « {old[:60]} » introuvable ou multiple dans {title} (module modifié ?)")
    return text.replace(old, new)


def fix_module_item(text):
    title = "Module:Item"
    text = _replace_once(text, "local function getInfoFromCargo(image)\n",
                         "local function getInfoFromCargo(image)\n\tdo return nil end -- Miraheze : pas de Cargo\n", title)
    # Taille lue sur le fichier (mw.title : fonction coûteuse, 500 par page au plus ; au-delà, cadre maxsize ci-dessous)
    text = _replace_once(text, "local function storeInfoToCargo(image)\n", """local function storeInfoToCargo(image)
	do -- Miraheze : ni Cargo ni #imgw/#imgh, taille lue sur le fichier
		local ok, w, h = pcall(function()
			local f = mw.title.new(image, 'File')
			f = f and f.file
			if f and f.exists then
				return f.width, f.height
			end
		end)
		if ok then
			return w, h
		end
		return nil
	end
""", title)
    # taille inconnue (fichier absent, limite atteinte) : l'image tient dans le cadre maxsize au lieu de sa taille réelle
    text = _replace_once(text, "\t\twidth, height = getSizeInfo(image)\n",
                         "\t\twidth, height = getSizeInfo(image)\n"
                         "\t\tif not width and not height then width, height = maxwidth, maxheight end -- Miraheze\n", title)
    # image absente : seul le texte est affiché, même avec mode=image (sinon le nom apparaît deux fois, dont une en lien rouge vers le fichier)
    text = _replace_once(text, "\t\timage_output = images(image_arg, _link,",
                         "\t\tif not hasImage(image_arg) then\n\t\t\toutput_image, output_text = false, true\n"
                         "\t\t\tif text == '' then text = hovertext end\n\t\tend\n"
                         "\t\timage_output = not output_image and '' or images(image_arg, _link,", title)
    text = _replace_once(text, "\nlocal getIdText = function(_type)\n", '''
-- Miraheze: Module:Item/files is the list of the pictures sent to the wiki (written by tools/miraheze_export.py)
local function hasImage(image)
	if image:find('/') then
		return true
	end
	image = mw.text.decode(image):gsub('_', ' ')
	return mw.loadData('Module:Item/files')[mw.getContentLanguage():ucfirst(image)] ~= nil
end

local getIdText = function(_type)
''', title)
    return text


def item_files(out, files):
    """Module:Item/files : images envoyées (et leurs redirections) que {{item}} peut afficher."""
    names = {t[len("File:"):] for t in list(files) + list(out) if t.startswith("File:")}
    names = sorted(n for n in names if n.lower().endswith((".png", ".gif", ".jpg", ".jpeg", ".webp", ".svg"))
                   and not re.search(r"\((equipped|placed|Map icon)\)|( female| male)\.", n))
    return "return {\n" + "".join(f"[{_lua(n)}]=1,\n" for n in names) + "}\n", len(names)


def fix_module_recipes(text):
    title = "Module:Recipes"
    text = _replace_once(text, "local cache = require 'mw.ext.LuaCache'\n", "-- (LuaCache retiré : absent de Miraheze, inutilisé)\n", title)
    text = text.replace("mw.ext.cargo.query('Recipes', ", "cargoQuery(")
    if "mw.ext.cargo.query" in text:
        raise SystemExit("miraheze_compat : requête Cargo non convertie dans Module:Recipes")
    shim = open(SHIM, encoding="utf-8").read()
    text = _replace_once(text, "\nlocal p = {}\n", "\n" + shim + "\nlocal p = {}\n", title)
    text = _replace_once(text, "p.register = function(frame)\n",
                         "p.register = function(frame)\n\tdo return '' end -- Miraheze : rien à enregistrer (Module:Recipes/data)\n", title)
    return text


def _lua(s):
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"').replace("\n", "\\n").replace("\r", "") + '"'


def _mode_value(v):
    """« {{mode|Full Fandom|Calamity++}} » -> une seule valeur pour Module:Recipes/data (un nom d'objet, pas du HTML) :
    celle de Calamity++ (mode par défaut), ou celle du Full Fandom si la recette n'existe qu'en Full Fandom."""
    v = v.strip()
    if v.lower().startswith("{{mode|") and _template_end(v, 0) == len(v):
        args = [a.strip() for a in _split_args(v[2:-2])] + ["", ""]
        return args[2] or args[1]
    return v


def recipes_data(wiki_main):
    """Module:Recipes/data : un enregistrement par {{recipes/register}} des pages Recipes_*_register, dans l'ordre."""
    lines = ["-- Généré par tools/miraheze_compat.py depuis les pages Recipes_*_register (ne pas modifier à la main).",
             "-- Lu par Module:Recipes à la place de la table Cargo « Recipes » (Miraheze n'a pas Cargo).", "return {"]
    count = 0
    for path in sorted(glob.glob(os.path.join(wiki_main, "Recipes_*egister.txt"))):
        text = open(path, encoding="utf-8", errors="replace").read()
        text = re.sub(r"<!--.*?-->", "", text, flags=re.S)
        for m in REGISTER.finditer(text):
            positional, named = split_all(extract_template(text, m.start()))
            positional = [_mode_value(x) for x in positional]
            named = {k: _mode_value(v) for k, v in named.items()}
            if len(positional) % 2:
                positional.append("")
            ings = ", ".join("{" + _lua(positional[i]) + ", " + _lua(positional[i + 1]) + "}"
                             for i in range(0, len(positional), 2))
            fields = [f"result = {_lua(named.get('result', ''))}", f"amount = {_lua(named.get('amount', ''))}",
                      f"station = {_lua(named.get('station', ''))}"]
            if named.get("image"):
                fields.append(f"image = {_lua(named['image'])}")
            if named.get("text"):
                fields.append(f"text = {_lua(named['text'])}")
            if named.get("historical", "n").strip()[:1].lower() == "y":
                fields.append("historical = true")
            lines.append("\t{" + ", ".join(fields) + ", ings = {" + ings + "}},")
            count += 1
    lines.append("}")
    return "\n".join(lines) + "\n", count


def apply(out, wiki_main):
    """Adapte en place le dictionnaire titre -> texte de l'export ; renvoie le nombre de recettes de Module:Recipes/data."""
    for title in list(out):
        text = out[title]
        if title.startswith("Module:"):
            if title == "Module:Item":
                text = fix_module_item(text)
            elif title == "Module:Recipes":
                text = fix_module_recipes(text)
        else:
            text = fix_wikitext(text)
        out[title] = text
    out["Module:Recipes/data"], count = recipes_data(wiki_main)
    return count
