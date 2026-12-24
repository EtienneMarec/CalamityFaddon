---
paths:
  - "tools/**"
---

# Outils : liste complète des commandes

```bash
dotnet build CalamityFandom.csproj              # compile + empaquette Mods/CalamityFandom.tmod
python tools/wiki_index.py                      # régénère data/wiki_index.json et reports/*.md
# tools/textcache.py : lecture avec cache des milliers de petits fichiers, utilisée par wiki_index.py (3 min 40 -> 15 s)
python tools/import_sprite.py "Nom.png" Content/.../Nom.png [--strip] [--scale 2]
python tools/extract_calamity_dll.py            # après une mise à jour de Calamity sur le Workshop
python tools/extract_calamity_dll.py --mod SubworldLibrary   # DLL de SubworldLibrary (dimensions) -> lib/
python tools/fetch_missing_pages.py             # (re)télécharge fandom_dump_extra/ depuis l'API Fandom
python tools/gen_localization.py                # glossary.json -> textes de Calamity réécrits
python tools/gen_stats.py                       # infobox -> WikiData/stats.json (stats appliquées en jeu)
python tools/crate_loot.py                      # affiche le contenu des caisses de pêche lu sur le wiki (appliqué par gen_loot.py)
python tools/gen_recipes.py                     # Recipes_*_register -> WikiData/recipes.json
python tools/gen_element_pages.py               # code des éléments -> pages du wiki (lancé par build_data.py)
python tools/gen_spy_types.py                   # type des armes de Spy (catégories des pages) -> WikiData/spy_types.json (Shadow Potion)
python tools/gen_sprites.py                     # sprites du wiki -> Assets/Overrides/Generated/ (renommés ; Full Fandom)
python tools/gen_trophies.py                    # masques et trophées des boss du mod -> Assets/WikiTrophies/ + textes
python tools/gen_banners.py                     # bannières des ennemis du mod -> Assets/WikiBanners/ + textes
python tools/gen_void_assets.py                 # textures de The Void (Cave Entrance, Pale Moss) -> Assets/TheVoid/
python tools/gen_corn_maze_assets.py           # sprites du Bloody Corn Maze (Blood Corn, ancre du Ravager) -> Assets/CornMaze/
python tools/gen_caelus_assets.py               # sprites du Q.C.S.T.T. et de ses pièces (provisoires) -> Assets/Caelus/
python tools/gen_olistene_assets.py              # textures d'Olistene (wiki + provisoires) -> Content/NPCs/Olistene/
python tools/gen_aerie_assets.py                # portail de la Dragon's Aerie (provisoire) -> Assets/DragonsAerie/
python tools/calamity_renames.py                # objets renommés par Calamity depuis 2022 (historique git)
python tools/apply_modes.py                     # stats « Full Fandom seulement » -> {{mode}} sur les pages (à la main)
python tools/test_modes.py                      # tests de {{mode}} dans les générateurs (lancé par build_data.py)
python tools/fetch_wikigg.py                    # wiki officiel (calamitymod.wiki.gg) -> wikigg_dump/ (local, réseau)
python tools/old_tooltips.py                    # infobulles de Calamity par mois depuis 2018 -> data/old_tooltips.json
python tools/old_strings.py                     # toutes les phrases du code par date -> data/old_strings.json
python tools/compare_wikigg.py                  # Fandom / officiel / historique -> reports/wikigg_diff.md (revue : tools/diff_review.json, docs/DIFF_FANDOM.md)
python tools/check_navboxes.py                  # objets absents des grands encadrés de navigation du wiki (--add f.json pour les ranger)
python tools/check_wiki_syntax.py               # pages de wiki/ mal fermées (accolades, tableaux, balises), ~2 s
python tools/legacy_risks.py                    # portages qui réutilisent une classe de Calamity refaite depuis -> reports/legacy_risks.md (~4 min)
python tools/gen_weapons_page.py                # page Weapons de wiki/ rangée par classe, type et stade
python tools/gen_events_page.py                 # page Events de wiki/ (sections d'Invasions + événements du mod)
python tools/gen_other_content_page.py         # page Other content de wiki/ (pages de contenu qu'aucun lien ne relie à l'accueil)
python tools/gen_unfinished_page.py            # page Unfinished content de wiki/ (tout ce qui n'est pas fait ou que le wiki laisse inachevé)
python tools/gen_vanilla_recipes_page.py        # page Vanilla item recipes de wiki/ (recettes du wiki pour Terraria)
python tools/gen_crafting_trees.py              # arbres de craft de wiki/ depuis les recettes du jeu (après selftest.py --mode all)
python tools/miraheze_export.py                 # wiki/ -> miraheze/ : wiki en ligne (calamityfaddon.miraheze.org), docs/WIKI.md
python tools/miraheze_sync.py status            # ce qui a changé ; « pages » / « files » : envoi (lancé par l'utilisateur)
python tools/fetch_shared_files.py              # images du wiki Terraria affichées par le Fandom -> terraria_sprites/ (+ redirections)
python tools/fix_tgc_links.py                   # liens tgc: de wiki/ dont la casse n'existe pas sur terraria.wiki.gg (réseau ; --dry-run)
python tools/check_tooltips.py                  # infobulles de wiki/ / infobulles du jeu, par mode -> reports/tooltips.md (ce qui reste à refaire en Full Fandom)
python tools/gen_plus_tooltips.py               # infobulle de Calamity++ ajoutée aux pages qui ne donnent que celle de Full Fandom (--write) ; après selftest --mode all
python tools/gen_tooltips.py                    # infobulles du wiki reprises en Full Fandom quand seul le texte diffère (liste PAGES) -> WikiData/tooltips.json
python tools/check_infoboxes.py                 # infobox de wiki/ / vraies valeurs du jeu (exportées par l'auto-test) -> reports/infoboxes.md
python tools/check_fields.py                    # autres champs des infobox (auto, pile, durée, yoyos, pioche, immunités, DR) / jeu -> reports/fields.md
python tools/gen_fields.py                      # ces champs -> WikiData/fields.json (WikiFields.cs ; après selftest.py)
python tools/check_drops.py                     # butin des pages d'objets / butin du jeu, par mode (après selftest.py --mode all) -> reports/drops.md
python tools/selftest.py --mode M --debuffs     # tire avec chaque arme et note les debuffs infligés -> data/ingame_debuffs_<mode>.json
python tools/check_debuffs.py                   # debuffs des pages / debuffs relevés en jeu, par mode -> reports/debuffs.md
python tools/gen_debuffs.py                     # debuffs des armes et du contact des ennemis de Calamity en Full Fandom (page, puis 2.0.1.005) -> WikiData/debuffs.json (-v : détail)
python tools/check_armor.py                     # armures de Calamity : infobulles des pages / stats mesurées en jeu, par mode -> reports/armor.md (après selftest)
python tools/gen_armor.py                       # armures de Calamity en Full Fandom (page moins mesure Calamity++) -> WikiData/armor.json (-v : détail)
python tools/gen_shops.py                       # boutiques des PNJ des pages (Town NPCs/Items sold, Archmage, Sea King, Bandit) -> WikiData/shops.json (Full Fandom)
python tools/gen_debuff_modes_page.py          # page Debuffs by mode de wiki/ (debuffs qui diffèrent entre les modes ; après selftest.py --debuffs)
python tools/check_sources.py                   # objets impossibles à obtenir en jeu (après selftest.py --mode all) -> reports/sources.md
python tools/check_asset_paths.py               # chemins d'images et de sons du code qui ne mènent à aucun fichier
python tools/showcase/record.py --scenes f.json # le jeu se lance et se filme seul (vidéos, GIF, revue visuelle) ; tools/showcase/README.md
python tools/showcase/icons.py                  # icône en jeu de chaque objet -> miraheze/game_icons/ (pages sans image)
python tools/selftest.py                        # serveur sans interface + Common/Debug/SelfTest.cs (jeu fermé :
                                                # sinon TML003, le .tmod n'est pas réécrit et selftest.py refuse de tourner)
```
