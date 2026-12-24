# Notre wiki (`wiki/`)

Décision du 21/10 : on garde une **copie complète du wiki Fandom** dans `wiki/`, éditée au fil du projet. Elle décrit
le mod tel qu'il est (les deux modes) : le jour où le mod est publié, son wiki (wiki.gg) est déjà écrit.

## Les deux sources

| Dossier | Rôle | Modifiable |
|---|---|---|
| `fandom_dump_txt/` (+ `fandom_dump_extra/`) | Le wiki Fandom d'origine : référence du **mode Full Fandom** | **jamais** |
| `wiki/` | Notre wiki : décrit le mod (Full Fandom **et** Calamity++) ; c'est lui que lisent les outils | oui |

- `wiki/` a été commité **identique** au Fandom (commit `f7063a5`, sauf les 18 pages que Windows avait écrasées) :
  `git diff f7063a5 -- wiki/` montre donc tout ce qu'on a changé. Git ne stocke pas deux fois un fichier identique.
- `wiki/Main/` : pages (mêmes noms de fichiers que le dump) ; `wiki/Template/`, `Guide/`, `Category/`, `Project/`,
  `Module/`, `MediaWiki/`, `Help/` : les autres espaces. `wiki/index.json` : fichier → titre exact.
- Les pages de discussion et d'utilisateurs ne sont pas copiées (restent dans `fandom_dump_extra/`).

## Pages propres à Calamity++ : `{{Calamity++ only}}`

Un objet cité par une page du Fandom sans page à lui (règle du 03/12) reçoit une page écrite pour le mod, marquée en tête
par `{{Calamity++ only}}`. L'objet n'existe qu'en Calamity++ (classe `ICalamityPlusOnly`) ; sa recette s'écrit
`| result = {{mode||Nom}}`. Candidats : `reports/mentioned_missing.md` (`tools/mentioned_missing.py`).

## Quand les deux modes diffèrent : `{{mode}}`

```
| damage = {{mode|68|3170}}
```

Première valeur : Full Fandom ; seconde : Calamity++ (page du modèle : `wiki/Template/Template_Mode.txt`).
Tous les générateurs le lisent : c'est une **décision explicite**, qui passe avant les règles automatiques
(« valeur 2022 → Full seulement », écarts extrêmes...). Un champ sans `{{mode}}` vaut pour les deux modes.
**Une valeur vide = absent dans ce mode.** Un `{{mode}}` tient dans un seul paramètre (pas de `|` du modèle parent dedans).

| Où | Exemple | Effet |
|---|---|---|
| Stat d'infobox | `\| damage = {{mode|68|3170}}` | 68 en Full Fandom, 3170 en Calamity++ |
| Quantité d'ingrédient | `\| Lumenyl \| {{mode|25|10}}` | 25 / 10 |
| Ingrédient | `\| {{mode|Night's Gaze|}} \| {{mode|1|}}` | ingrédient en Full Fandom seulement |
| Recette entière | `\| result = {{mode|Thing|}}` | recette en Full Fandom seulement |
| Drop d'infobox de PNJ | `\| {{mode|Skyline Wings|}}\|{{mode|1|}}\|{{mode|3%|}}` | drop en Full Fandom seulement |
| Chance de drop | `\| Aerialite Ore\|10-26\| {{mode|100%|50%}}` | 100 % / 50 % |
| Élément, affinité | `\| element2 = {{mode|Machine|}}` | élément en Full Fandom seulement |

Tests : `python tools/test_modes.py` (lancé par `build_data.py`).

## Pages générées

- `tools/gen_element_pages.py` : section « Status effects » d'« Elemental System » (entre marqueurs) et pages des
  debuffs d'éléments, depuis `Common/Elements/` et `Balance/elements.json`. Ne pas les éditer à la main.
- `tools/apply_modes.py` : écrit en `{{mode}}` les stats que les règles réservent au Full Fandom. À relancer à la main
  si de nouvelles pages ou règles en produisent (`reports/stats.md` → « valeurs 2022 »), puis vérifier le diff.

## Éditer le wiki

**Règle** : les outils ne lisent que `wiki/`, pour les deux modes. Une correction qui ne doit **pas** toucher le
Full Fandom (« le wiki à la lettre ») s'écrit `{{mode|valeur d'origine|nouvelle valeur}}` ; une modification sans
`{{mode}}` vaut pour les deux modes (réservé à ce qui est propre au mod : pages nouvelles, descriptions de mécaniques).

1. Modifier ou créer la page dans `wiki/` (jamais dans `fandom_dump_txt/`). Nouvelle page : l'ajouter à `wiki/index.json`.
2. Le **pourquoi** reste dans `docs/decisions.md` ; la page dit le **quoi** (valeurs, comportement, noms).
3. `python tools/build_data.py`, puis `dotnet build` et `python tools/selftest.py --mode all`.
4. `reports/README.md` compte les pages modifiées ou créées par rapport au Fandom.

## Étapes

- [x] 1. Copie exacte du Fandom dans `wiki/`, commitée seule (`f7063a5`)
- [x] 2. Les outils lisent `wiki/` ; `{{mode}}` pris en charge pour les stats ; `wiki_edits/` supprimé
- [x] 3. Décisions reportées sur les pages :
  - 830 stats « Full Fandom seulement » en `{{mode}}` (`tools/apply_modes.py`, données identiques avant/après) ; 30
    restent gérées par la règle (valeur actuelle calculée dans le code, ou page partagée avec une classe décidée
    autrement, comme Polterghast) ;
  - « Elemental System » (section « Status effects ») et une page par debuff d'élément, **générées depuis le code**
    (`tools/gen_element_pages.py`, lancé par `build_data.py`) ;
  - Meatmetal Sans (page Ravager) et Zweihandromeda : comportement tel qu'implémenté ;
  - nouvelle page « Fandom Accuracy » (les deux modes) et `Template:Mode`.
  - Pas sur le wiki : les outils de debug.
- [x] 4. `{{mode}}` lu par les stats, les recettes (et le Shimmer), le butin et les éléments ; tests dans
      `tools/test_modes.py`
- [ ] 5. Wiki en ligne sur Miraheze (wiki.gg n'accepte plus de nouveaux wikis) : outils prêts le 04/12, voir ci-dessous

## Wiki en ligne (Miraheze)

Décision du 04/12 : le wiki du mod est hébergé sur **Miraheze** (https://calamityfaddon.miraheze.org, « Calamity Faddon
Wiki », demande acceptée le 04/12), alimenté depuis `wiki/` par deux outils. Le mod sort sous le nom **Calamity Faddon**.

```bash
python tools/vanilla_names.py        # noms de Terraria (tModLoader.dll) -> data/vanilla_names.json (après une mise à jour de tML)
python tools/miraheze_export.py      # wiki/ -> miraheze/ (pages.json, files.json, import/*.xml, report.md)
python tools/miraheze_sync.py status # hors ligne : ce qui a changé depuis le dernier envoi
python tools/miraheze_sync.py pages  # envoie les pages changées (mot de passe de bot : miraheze/bot.json, jamais commité)
python tools/miraheze_sync.py files  # envoie les sprites (WebP du Fandom convertis en vrais PNG/GIF) ; --workers 3 : trois à la fois ;
                                     # --max-mb 8 (défaut) : plus gros fichiers signalés, pas envoyés (Miraheze coupe la connexion)
                                     # (GIF trop gros : réduits jusqu'à passer, --max-mb 16 conseillé ; noms en « .exe. »,
                                     # refusés par Miraheze : envoyés en « exe. » et l'ancien titre redirige, fait par l'export)
python tools/miraheze_sync.py functions  # fonctions {{#...}} des pages absentes du wiki (extension manquante)
```

Extensions du Fandom absentes de Miraheze (ParserPower, Cargo, LuaCache) : l'export les contourne
(`tools/miraheze_compat.py`) sans toucher à `wiki/` : `#or`/`#trim` réécrits en `#if`, `Module:Item` lit la taille des
images sur le fichier, `Module:Recipes` interroge `Module:Recipes/data` (généré depuis les pages `Recipes_*_register`)
avec un émulateur des requêtes Cargo (`tools/miraheze/RecipesCargoShim.lua`).

**Images.** Le Fandom affichait aussi des images qu'il n'hébergeait pas : celles du wiki Terraria de Fandom (dépôt
partagé `terraria_gamepedia` : Pearlwood.png, Bestiary Snow.png...) et des redirections de fichiers (File:Wall of
Bronze.png -> File:The Wall of Bronze.png). `python tools/fetch_shared_files.py` les récupère (`terraria_sprites/`, ignoré
par git, et `fandom_dump_extra/file_redirects.json`), ainsi que les 13 images du Fandom homonymes d'une autre à la casse
près (*Statigel armor.png* / *Statigel Armor.png*), dont Windows n'avait gardé qu'une (`fandom_sprites_case/`) ; l'export les envoie (description `{{Terraria file}}`, priorité
la plus basse) et crée les redirections. **InstantCommons est désactivé** (ManageWiki → Media, 06/12) : il remplaçait
les images absentes par des photos homonymes de Wikimedia Commons sans rapport (pied gelé pour Frostbite.png...).
`python tools/miraheze_sync.py missing` liste les fichiers utilisés mais absents (`miraheze/missing_files.md`).
`python tools/miraheze_sync.py audit` compare le rendu de chaque page à celui du Fandom (erreurs, liens et images
rouges, wikitexte brut que le Fandom n'a pas) -> `miraheze/audit.md` (reprise possible : `miraheze/audit.json`).
Icône d'onglet (ManageWiki, `$wgFavicon`, 07/12) : `wiki_sprites_custom/Calamity Faddon favicon.png`, appelée par
`Special:Redirect/file/...` (adresse valable que le wiki soit privé ou public).

`miraheze/` est ignoré par git (généré, plus `bot.json` et `state.json`). Les pages propres au site sont dans
`tools/miraheze/` (`pages.json` : titre -> fichier ; `append` = ajouté à la fin de la page du Fandom).

### Ce que fait l'export

- **Bandeau `{{Faddon status}}`** (sans paramètre) en tête de chaque page principale : `Module:Faddon status` lit
  `Module:Faddon status/data`, généré par l'export (`tools/miraheze_banner.py`) ; changer un statut ou une note ne réécrit
  que ce module. En plus du statut : `partial` (TODO dans le bloc de commentaire `/// Wiki :` de la classe), `untested`
  (titre d'une page faite cité dans `docs/TESTS.md`), `modified` (parties qui diffèrent de la page du Fandom : champs de
  l'infobox, « Calamity++ values added » pour les `{{mode}}`, sections), `new` (page sans original sur le Fandom),
  statut `history` (changelogs et pages gardées pour l'histoire), `edited` (page sans statut mais modifiée).
  `fullonly` (21/12) : refonte de `Common/Legacy`, ancienne version en Full Fandom seulement (Calamity++ garde l'actuelle).
  Statut, d'après `data/wiki_index.json` :
  `done` (contenu ajouté par le mod, classe avec `/// Wiki :` ou données générées), `game` (contenu de Calamity ajusté
  à la page : pages officielles, renommées, groupes), `terraria` (nom présent dans Terraria, `data/vanilla_names.json`),
  `generic` (ennemi générique de `WikiData/enemies.json` : stats, butin et zone de la page, comportement approché),
  `todo` (rien dans le mod : page avec infobox, et par défaut toute page sans infobox).
  Pas de bandeau : redirections, changelogs, sous-pages, homonymies, listes, catégories de recettes.
  **[validé 07/12]** Page sans infobox = `todo` par défaut ; les exceptions (listes et mécaniques de Calamity → `game`,
  contenu du mod → `done`, pages méta ou historiques → pas de bandeau) et toute correction : `tools/miraheze/status_overrides.json`.
  Pages qu'aucune classe ne relie au code : ce que le mod change (`changes`) et ce qui manque (`partial`) s'écrivent à la
  main dans `tools/miraheze/page_notes.json` (07/12). Les listes et mécaniques `game` de `status_overrides.json` disent
  que leurs détails n'ont pas tous été comparés au jeu (`overview`). Pages `history` et contenu de Calamity inchangé :
  lien vers la page du wiki officiel (`wikigg`, d'après `wikigg_dump/` de `tools/fetch_wikigg.py`, local).
  Changements et écarts détectés automatiquement (`calamity_changes`, `known_gaps`, `value_gaps` de
  `tools/miraheze_banner.py`, nouveau contenu cité par la page dans `tools/miraheze_export.py`) : liste et règles dans
  `docs/decisions.md`, section 10 (07/12).
- **Contenu pas fait dans les pages** : tout lien vers une page `todo` (ou une redirection vers elle) est en gris-bleu
  pointillé, couleur distincte de l'orange des liens normaux (sélecteurs générés à la fin de `MediaWiki:Common.css`) ; le bandeau d'une page faite compte ses liens vers
  du contenu à faire (catégorie « Faddon: partly done »). Pour une partie de texte qui n'est pas un lien :
  `{{Todo|...}}` (à écrire dans `wiki/`).
- **Noms de Calamity** (24/12) : un objet que le Fandom a renommé se trouve aussi sous son nom officiel (Radiance -> Astral Arcanum),
  117 redirections faites à l'export (`official_names`, d'après `renamed_from` de `data/wiki_index.json`).
- **Réparations faites à l'export** (07/12, `wiki/` inchangé) : doubles redirections pointées vers la cible finale ;
  pages vides `X/dpl.default` pour les modèles de lignes DPL (sinon lien rouge dans le tableau pour une page sans
  l'infobox lue) ; image d'un objet du mod sans image sur le Fandom = sa texture dans `Content/` (nom de l'objet si le
  commentaire est « Wiki: Page de groupe.txt (Nom) ») ou redirection vers l'image de Terraria qu'il emprunte
  (`File:` dans `tools/miraheze/mod_redirects.json`) ; `{{mode}}` dans une ligne de butin d'infobox ou une recette :
  valeur Calamity++ (`tools/miraheze_compat.py`) ; lien « X coverings » absent (vandalisme de « armor ») → « X armor »
  (notre page, sinon le wiki Terraria), image « X coverings.png » → « X armor.png ». catégories posées par les modèles sans page à elles (`python tools/miraheze_sync.py categories` → `tools/miraheze/wanted_categories.json`, à relancer de temps en temps) : page courte générée par famille (éléments, IA, environnement, stations, raretés, types de coverings ; catégories de suivi cachées), les noms vandalisés restent sans page. `python tools/miraheze_sync.py present` vérifie que toutes les pages
  et tous les fichiers de l'export sont en ligne.
- **Attribution** (licence CC BY-SA du Fandom) : `{{Fandom source|Titre}}` en bas de chaque page reprise (dans
  `<noinclude>` pour les modèles, en commentaire pour les modules Lua et le CSS/JS) ; `{{Fandom file}}` sur les images.
- **Avis « non officiel »** sur toutes les pages (`MediaWiki:Sitenotice`), lien vers le wiki officiel de Calamity.
- Espace `Calamity Mod Wiki:` -> `Calamity Faddon Wiki:` ; liens interlangues du Fandom retirés ; seules
  `MediaWiki:Common.css` et `Common.js` du Fandom sont reprises (les autres sont propres à Fandom/Gamepedia).
- **Accueil** : notre en-tête (présentation, les deux modes, avancement chiffré) au-dessus de la page d'accueil du
  Fandom ; `Calamity Mod Wiki` redirige vers `Main Page`.
- **Apparence** : **[choix]** thème sombre pour le skin Vector (legacy), proche de wiki.gg sans reprendre son logo ni
  son nom ; valeurs des modes en couleur (violet Full Fandom, bleu Calamity++) et lien « Modes » dans la barre
  latérale pour n'en afficher qu'un (`{{mode}}` met le « / » dans un `span.mode-sep`).
- **Logo** : dessiné par l'utilisateur (06/12), `wiki_sprites_custom/Calamity Faddon logo.png` (recadré, 160 px de haut,
  pour le cadre 520×166 du CSS du Fandom), posé par `faddon.css` (`.mw-wiki-logo`) plutôt que par ManageWiki.
  **[technique]** Wiki privé : ses fichiers passent par img_auth (illisibles sans connexion), donc `miraheze_export.py`
  intègre le logo au CSS en data URI (`{{FADDON:logo}}`). Le contenu commence sous les onglets, que le CSS du Fandom
  descend à 186 px.

### Envoi : sécurité

Le bot n'écrase pas une page modifiée sur le wiki depuis son dernier envoi (`miraheze/conflicts.md` la liste) : reporter
la modification dans `wiki/`, ou `--force --only "Titre"`. **[validé]** (04/12) Compte « Calamity Faddon Bot » (groupes bot, sysop,
interface-admin, member, bureaucrat pour ManageWiki), mot de passe de bot « sync » dans `miraheze/bot.json` écrit par
l'utilisateur ; Claude lance l'export et l'envoi (`pages`, `files`) après chaque lot, sans lire ce fichier.

### Mise en place sur Miraheze (une fois, par l'administrateur du wiki)

1. **Special:ManageWiki/extensions** (liste de Miraheze au 04/12) : DynamicPageList4 (remplace DPL3, même syntaxe ;
   pas « DynamicPageList » de Wikimedia, incompatible), Labeled Section Transclusion, Arrays, Loops, TabberNeue, Math,
   InputBox, Variables (rubrique « Others »), TimedMediaHandler (sons des PNJ) ; Cite et Portable Infobox sont déjà
   actives ; facultatif : EmbedVideo (2 vidéos). ParserFunctions et Scribunto ne sont pas dans la liste : actives
   d'office sur Miraheze. Ne pas activer DarkMode (inverse notre thème) ni Cargo (2 utilisations, réservé aux stewards).
   Le décompte des besoins est dans `miraheze/report.md`.
2. **Special:ManageWiki/settings** : fonctions de chaînes de ParserFunctions activées (`#sub`, `#pos`, `#explode`,
   `#replace`, `#len`) ; skin par défaut **Vector (legacy)** ; extensions de fichiers autorisées : ajouter `wav`, `ogg`,
   `mp3`, `webp` ; wiki public quand on veut l'ouvrir.
   **Accès [validé]** (22/12) : le wiki reste **privé** pour l'instant ; « non répertorié » (lecture avec le lien) envisagé. `$wgDefaultRobotPolicy` =
   `noindex,nofollow` enregistré, mais les pages ne portaient pas encore la balise : à revérifier **avant** de décocher
   « privé » (ManageWiki/core), et retirer d'abord aux visiteurs (`*`) `edit`, `createpage`, `createtalk`.
3. **Special:Interwiki** : `tgc` -> `https://terraria.wiki.gg/wiki/$1` (2800 liens vers le wiki de Terraria),
   `thm` -> `https://thoriummod.wiki.gg/wiki/$1`.
4. **Compte du bot** : de préférence un compte à part (ex. « Calamity Faddon Bot ») mis dans le groupe `bot` par
   Special:UserRights (ses modifications ne remplissent pas les modifications récentes). Puis Special:BotPasswords :
   droits « High-volume editing », « Edit existing pages », « Create, edit, and move pages », « Upload new files »,
   « Upload, replace, and move files », « Edit the MediaWiki namespace and sitewide/user JSON », « Edit sitewide and
   user CSS/JS ». Écrire `miraheze/bot.json` : `{"api": "https://calamityfaddon.miraheze.org/w/api.php",
   "username": "Calamity Faddon Bot@sync", "password": "..."}`.
5. **Premier envoi** : `python tools/miraheze_export.py`, puis `python tools/miraheze_sync.py pages` (~9700 pages,
   quelques heures à 0,5 s par page ; relançable, le travail fait est gardé dans `miraheze/state.json`), puis `files`
   (~8500 fichiers). Autre voie pour les pages : Special:Import avec `miraheze/import/pages-*.xml` (paquets de 1,5 Mo),
   puis `pages` ne réenvoie que ce qui diffère.
6. Ensuite, après chaque lot : `miraheze_export.py` puis `miraheze_sync.py pages` (et `files` si des sprites ont changé).
