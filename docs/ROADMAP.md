# Feuille de route

Ordre pensé pour avoir vite un résultat jouable et pour que chaque phase serve aux suivantes.
Chiffres : `reports/README.md`, `reports/recipes.md`, `reports/loot_applied.md` (à régénérer).

## Phase 0 — Fondations techniques (fait)

- [x] Squelette du mod, référence à `CalamityMod.dll`, build propre (référence exclue du `.tmod`)
- [x] Indexeur du wiki : statut par page, renommages, écarts de stats, suivi d'avancement, vrais titres via l'API
- [x] Dump complété (`fandom_dump_extra/` : pages écrasées par Windows, modèles, guides...)
- [x] Conversion des sprites WebP → PNG
- [x] Auto-test en serveur sans interface (`tools/selftest.py`) + checklist en jeu (`docs/TESTS.md`)
- [x] Démo : Zweihandromeda (épée tenue à coups alternés)

## Phase 1 — « Ça ressemble au wiki » (fait, nuit du 21/10)

- [x] Renommages et vocabulaire (Graydron, Tarragon, Spy, Coverings...) — `tools/glossary.json`
- [x] Stats des infobox sur 1033 objets et 67 PNJ — écarts extrêmes tranchés (`tools/stats_decisions.json`)
- [x] Recettes du wiki : 900 objets (Calamity + matériaux du wiki), Shimmer
- [x] Matériaux du wiki générés automatiquement (218)
- [x] Butin du wiki ajouté (additif)

## Phase 2 — Systèmes inventés par le wiki

- [x] Elemental System (17 éléments, statuts, résistances/vulnérabilités de 127 PNJ, 688 armes)
- [x] Éléments des armures → résistances du joueur (31/10 ; ensemble complet, élément d'un ennemi = ses résistances, à valider)
- [x] Proficiency et Level Meters (31/10, toutes les classes, page Proficiency)
- [x] Classe Spy : discrétion de la page (31/10, Full Fandom) ; Rage/Adrenaline débloquées par le Metabolic Converter (Full Fandom)
- [x] Wind : dégâts à l'atterrissage (31/10)
- [x] **Shortstrike / Shortflurry** (22/10) — reste : 2 effets (Lucrecia, Elemental Shiv : armes refaites par Calamity, décision en attente)
- [x] Taming (31/10) : 41 boss sur 50 (les autres attendent leur boss ou du contenu), Soothing chez le Zoologist ;
      récompenses sans page à trancher
- [x] Autres pages « Game mechanics » triées (31/10) : historiques (Stress, Iron Heart, Armageddon, Defiled Feather),
      événements et boss de la phase 4 (Jelly Monsoon, Ogswarm, Umbrus Eclipse, Challenge Rushes), déjà dans Calamity
      (Aggro, Charge, Defense damage, Death Prevention...), addons (Stamina, Nightmare Mode)

## Phase 3 — Compléter les fondations de données

- [x] **Conditions de butin** en note : 177 notes comprises (boss vaincus, biome, premier kill), 19 drops encore en
      attente (boss inventés, « While supercharged »...) — nuit du 22/10
- [x] **Sacs de trésor** (Expert) : page « Treasure Bag » + drops des boss selon le mode (22/10)
- [x] Infobox « item drops » des pages d'objets : 322 drops ajoutés (nuit du 22/10)
- [x] Sources génériques de ces infobox (31/10 : 15 sur 27, les autres citent des lieux ou événements inventés)
- [x] Variantes d'un même nom (31/10 : Zombie, Demon Eye... 5 pages)
- [x] **Matériaux posables** (31/10) : 47 « Block » avec image posée sur le wiki (44 blocs sans bordures, 3 barres)
- [x] Bordures des blocs posés (04/12, d'après les coins et bords de l'image 3 × 3 du wiki) , des murs le même jour ; reste :
      meubles du wiki (tables et établis de Tales of the Aquatic faits le 11/12 ; les autres n'ont pas d'image posée)
- [ ] Recettes vanilla modifiées par le wiki : 162 différences listées par l'auto-test (`reports/recipes.md`, 31/10), non appliquées — à trancher
- [ ] Infobulles du wiki sur les objets officiels (quand le comportement correspond)

## Reworks demandés par les pages (comportement différent de Calamity)

- [x] **Meatmetal Sans** (page Ravager) : vrai combat façon Sans (os, Gaster Blasters, écran noir, Handheld Tank),
      2 phases, apparence ; version minimale déjà en place
      **04/12** : attaques régulières des deux phases, dialogues, phase 1.5 (Full Fandom). Tout fait le 04/12 (attaques
      spéciales, plateformes, Handheld Tank, missile, modes) ; musiques non reprises. **Reste** : tests en jeu
- [x] **Crabulon** (page Crabulon, sections Spawn et Behavior ; noté le 31/10 à la demande de l'utilisateur) : apparition
      inventée (un Mushroom Elemental amené près d'un Barocrab entre dans le crabe : petite animation) ; autre apparition
      avec 2 147 483 647 Delicious Meat près d'un Barocrab, seulement s'il a déjà été apprivoisé (Crabulon « intoxiqué »
      qui saute la phase passive, change de teinte) ; **phase passive** au début (immobile, sans dégâts, buff Mushy :
      +5 défense, +1 régénération), hostile si on l'attaque, sinon lâche 4-7 Delicious Meat et s'enfouit (une seule
      fois, sans victoire). À ce moment, revoir le Taming (« passive right after spawning » = cette phase, au lieu des 5 s)
      **Fait le 04/12** : apparition par le Mushroom Elemental, phase passive (Full Fandom), Taming. Seconde phase et départ à
      1 % le même jour (Full Fandom). Crabulon intoxiqué (route de la viande, `/wikimeat`) et répliques le même jour (lot 93).
      **Reste** : tests en jeu ; Delicious Key et Shroom Garden (sans page)
- [x] **Goozma** (page Goozma ; boss en trois versions, addon Calamity Hunt d'après le Fandom) : **04/12** apparition
      (Overloaded Sludge sur King Slime pendant une pluie du Tar Gar), versions, quatre vassaux et phase 1, Taming.
      Phases 2 et 3, plus de Gel après lui, résistance au Flahium, bonus par boss vaincu le même jour. **Reste** : tests
      en jeu ; butin sans page (`docs/OBJETS_CITES.md`)
- [x] **The Starborn Moth** (page The Starborn Moth ; addon Deimos) : **04/12** boss, Celestial Geode, Embers of Duality
      (portails, Celestial Spirits ; remplace le God Slayer Inferno provisoire des armes), Taming. **Reste** : tests en
      jeu ; Martian Madness renforcée (aucun ennemi nommé) ; trophée et Lore (`docs/OBJETS_CITES.md`)
- [x] **Empyreon** (page Empyreon ; addon Deimos) : **04/12** mini-boss, Astral Communicator, Celestial Energies.
      Martian Madness d'après la Moth (12 vagues) le même jour (lot 90). **Reste** : Rust Slime ; les ennemis des vagues
      sans page (Arean..., voir `docs/decisions.md`)
- [x] **Mechawyrm** (page Mechawyrm ; addon Deimos) : **04/12** mini-boss, Interplanetary Worm Food. **Reste** : vagues de
      la Martian Madness d'après la Moth
- [x] **Distortion Essence Sphere** (page ; addon Deimos) : **04/12** vrai combat (remplace l'ennemi généré), Cosmic
      Entangler, Cosmic Guardian porté (lot 88). **Reste** : vagues de la Martian Madness d'après la Moth
- [x] **Aetherial Guardian, Olistene** : **14/12** boss, Luminous Altar de Caelus, Taming. **Reste** : tests en jeu ;
      Radiant Paladin (sans page), trophée, objet de lore, sprites définitifs des projectiles et sbires
- [x] **Slime Puppet Staff** (31/10, Full Fandom) : boules de slime qui servent de barrières reliées entre elles (0 dégât, 10 max)

## Portage du contenu retiré de Calamity (en cours)

91 objets portés au 30/10 (`Content/Legacy/`, choix dans `docs/decisions.md`). Les retraits « nets » (fichier supprimé
sans remplaçant) sont épuisés. Restent : les objets que Calamity a **remplacés ou renommés** (`LegacyName`, renommages
git : Seabow → Reed Blowgun, Lazinator, Frigid Bulwark...), en attente de décision (`docs/TESTS.md`), Arcanum of the
Void (effet de la page inventé ?), Exo Gladius, Microcell Cut, et l'Agent (PNJ inventé qui donne Dualpoon/Triploon).
Base commune quand plusieurs objets se ressemblent (kits de pêche, épées courtes, harpons). Effets disparus du code
actuel : repris du vieux CalamityPlayer dans un ModPlayer.

## Phase 4 — Nouveau contenu (`reports/new_content.md`)

Fait le 31/10 (objets qui débloquent une recette ou un drop du wiki) : ensemble War (Warbow, War Staff, Warbell,
Warglaive, War Arrow), Porpoise Pistol, The Food Chain, 8 outils (Windslasher, Astral Hammer...), Frost Blade et Flare
Blade ; portages Bloody Edge → True Bloody Edge → Terra Edge, Magnum → Lightning Hawk, Plague Hive, Catastrophe
Claymore → Devastation, Armored Digger, Draedon's Remote ; matériaux posables (47) et Block du butin (Antlion Ore...).

Prioriser avec `reports/recipes.md` → « Noms introuvables » et `reports/loot_applied.md` → « Objets introuvables » :
ce qui débloque le plus de recettes et de drops d'abord. Ensuite : debuffs → ennemis → armes/coverings → boss → biomes.
Chaque boss du wiki entraîne butin, sac, musique, invocation. Les biomes (Exosphere, Abyssphere...) sont les plus
coûteux (génération de monde).

Dimensions et événements (12-14/12, choix et restes détaillés dans `docs/decisions.md`) :

- [x] The Void, Caelus, The Exosphere, Dragon's Aerie (SubworldLibrary) ; Plagued Jungle, Tarragon Remains, Evil Island,
      Bloody Corn Maze ; sanctuaires du Hallow et de l'Astral ; Mechanical Horde
- [ ] The Void : la Void Queen (décision en attente). Fait le 18/12 : noir total hors de la lumière directe
- [x] Caelus : Martian Madness partagée avec le monde (21/12). Fait le 18/12 : soleil qui blanchit, Depth Hair Dye, lumières seulement dans l'air
      respirable (page, « Housing »), planétoïdes de Pitchblende et Primordial Ore avec le Primordial Rainbow Slime
      (Boss Rush à la place du Vision of the Tyrant ; Primordial Ore du slime avec une arme de Miracle Matter, Bloody Vein dans le Luminous Altar (21/12))
- [ ] The Exosphere : schéma et Auric Quantum Cooling Cell à la fin de la Horde (Draedon présent), musique (La Ruga qui mange la Scoria : fait le 21/12)
- [ ] Dragon's Aerie : Godseeker, Yharim et l'île fermée pendant son combat, musique, lore des ruines, sprite du portail
- [ ] Noms secrets : Crab secret, Fanny et Xeroc (décision en attente)

## Phase 5 — Les cas « addon »

778 pages attribuent leur contenu à des addons (`reports/addons.md`) : Tranquility, Community Remix, Tales of the
Aquatic, Fargo's DLC... dont certains existent vraiment. État de chaque addon, licences des sources de `OtherMods/`
et règle générale (le Fandom se trompe sur les addons) : `docs/decisions.md`, section 11. Reste à trancher : comment
intégrer leurs pages (ici, ou en sous-mods), et les addons pas encore classés.

## Phase finale — Polir les pages de guide du wiki (demande du 07/12, « à la fin »)

- [ ] **Arbres de craft** (37 pages `* Crafting tree`, ex. Alluvion) : ils datent du Fandom et ne suivent plus
      toutes les recettes appliquées (`WikiData/recipes.json`, Calamity++ `Balance/recipes.json`) ni les noms du mod.
      Idée : les comparer automatiquement aux recettes du jeu (ingrédients, quantités, station), lister les écarts,
      puis corriger la page ou la générer (`{{mode}}` si les deux modes diffèrent). Comparaison faite le 12/12 :
      `python tools/check_crafting_trees.py` → `reports/crafting_trees.md` (34 arbres sur 37 avec des écarts :
      54 quantités, 254 ingrédients absents de l'arbre ; les quantités de l'arbre sont des totaux). Reste : corriger.
- [ ] **Un guide de stratégie par boss** (`Guide:<Boss> strategies`) : 36 guides existent (Fandom), environ 60 boss
      du wiki n'en ont pas (comptage par l'infobox, à affiner : boss inventés, de blague ou d'addon compris), d'où des
      liens « manquants ». Écrire au moins un guide court (apparition, attaques, conseils, équipement) pour chaque boss
      implémenté ; mettre à jour les guides existants dont le combat a changé (Meatmetal Sans / Ravager et Crabulon : faits le 21/12).
      Faits (21/12) : The Starborn Moth, Empyreon, Aetherial Guardian, Olistene, Goozma, Cumulomenace (ajoutés à
      `Template:Guides`), puis Polyphemalus, Wulfrum Excavator, Adult Eidolon Wyrm ; nuit du 20 au 21/12 : les six -gen,
      Garon, Sigmund, Supreme Cryogen, Grand Thunder Cnidrion, Pandora, Profusion, Acidsighter, Mechawyrm, Bizhaarim,
      Xeroc, Yald'xoroath, Umbrus, The Calamity, Unstable Calamity, Exodygen, Scramodogen, Mirage Mallah, Ceasing Void,
      Devil of Vehemence, The Forbidden Lantern, Destroyer of Sanity, Distortion Essence Sphere (tous les boss du mod
      ont maintenant le leur). Reste : Great Sand Shark, dont la page
      décrit des attaques que le Great Sand Shark de Calamity n'a pas (Tooth Bomb, Sandnado, trois phases) : rendre le boss
      conforme d'abord (lot de mod), ou corriger la page.
- [ ] Relire les autres pages `Guide:` (progression, classes) une fois le contenu stabilisé.

## Idées de l'utilisateur à placer

À reprendre dès qu'une page du wiki (objet sans effet clair, objet « troll », objet cité sans page) peut les accueillir.
**Règle du 09/12** : ces idées vont d'abord sur les objets du wiki qui n'existent pas encore en jeu (pages sans objet,
récompenses du Taming sans effet...), pas sur de nouveaux objets : il y en a déjà assez sans page.

- ~~(03/12) **Objet troll de fin de jeu**~~ : **fait le 09/12** sur la Heaven's Crown (choix A, l'heure suit).  (un covering plutôt) : permet d'attraper le soleil ou la lune avec le pointeur et
  de les déplacer dans le ciel, comme dans le menu principal de Terraria. **Proposé le 09/12 : Heaven's Crown** (cité
  sans page, butin à 10 % du Heavenly Ogsculite, mini-boss de l'Ogswarm après Providence ; Calamity++ seulement, règle
  des objets cités), en attente de réponse (objet et : temps changé ou seulement visuel).
- ~~(03/12) **Objet troll qui change de mode**~~ : **abandonné le 08/12** par l'utilisateur. Le mode est fixé au
  chargement (il faut recharger les mods), donc pas de bascule « à chaud » : l'idée perd son intérêt.
- ~~(09/12) **Accessoire « spectateur » (multijoueur)**~~ : **fait le 09/12** sur la Bloated Gel (King Slime).  : les boss ne ciblent plus le joueur, le considèrent comme absent,
  et il ne peut pas leur faire de dégâts (pour faire autre chose pendant que les amis combattent). Pas pour les
  événements ni les ennemis ordinaires. À vérifier : qu'on ne puisse pas s'en servir pour faire du « support » pendant
  les combats. **Réponses du 09/12** : Calamity++ seulement ; **pas un nouvel objet** : le mettre sur un objet du wiki
  qui n'existe pas encore en jeu et qui s'obtient tôt (proposé : Bloated Gel, récompense du Taming de King Slime, dans
  l'esprit de la Royal Gel ; sinon En Passant, Brain of Cthulhu ; Dracula's Charm écarté : page vide mais recette de fin
  de jeu) ; état verrouillé pendant tout un combat, même avec un délai ou une animation
  d'apparition du boss ; le joueur ne compte pas dans la vie du boss ; soins et buffs d'équipe (Nebula, healers et bardes
  de Thorium) bloqués en changeant l'équipe du joueur sans que ça se voie ; les objets qui absorbent les dégâts des
  coéquipiers (Paladin's Shield...) restent permis (une stratégie). Place sur le wiki : page de l'objet + tableau de la
  page Aggro.
- ~~(10/12) **Drone FPV**~~ : **fait le 10/12** sur le Motherbrain (Queen Bee), une grosse abeille, sans explosion ni portée.  objet qui fait piloter un drone (le joueur reste immobile, la caméra suit le drone, affichage
  façon FPV : signal, batterie, neige à la limite de portée). Faisable. Usage à choisir (kamikaze qui explose à
  l'impact, reconnaissance, ou les deux) et objet à choisir : proposé Eye of Excavator (arme du Armored Digger, cité sans
  page), sinon Cannon Remote (schéma de l'Exosphere, fin de jeu, tag d'addon). En attente de réponse.

## Ennemis d'addons imaginaires (08/12)

Les navbox du Fandom (*Master Template Characters*...) listent beaucoup d'ennemis d'addons inventés, sans page ou avec
une page minimale (liens rouges en bas des pages d'ennemis : Moa, Ogscule, Arean..., Aether). Décision de l'utilisateur :
les **faire de zéro en Calamity++**, en y réfléchissant **ensemble** au moment de les faire. Gros blocs repérés : les
événements (plusieurs sprites déjà sur les pages), l'Aether (quelques ennemis manquants), et des trous un peu partout.

## Décisions en attente (pour l'utilisateur)

Voir aussi `docs/TESTS.md` → « Décisions en attente » et les marqueurs **[choix]** de `docs/decisions.md`.

1. ~~Les écarts de stats extrêmes~~ : tous tranchés (`tools/stats_decisions.json`).
2. Les choix d'équilibrage du système d'éléments (`docs/decisions.md`) : à valider en jeu.
3. Le sort des addons (phase 5).
