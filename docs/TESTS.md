# Checklist de test en jeu

Ce fichier ne garde que **ce qui reste à tester**. Ce qui est validé est rangé dans `docs/TESTS_VALIDES.md`, avec la
description de référence des portages (pour comparer). On coche `[x]` ce qui marche ou on note `KO :` + description
sous la ligne ; à chaque retour, les lignes cochées partent dans `docs/TESTS_VALIDES.md`.

**Périmètre** : tout ce qui est implémenté. Ce qui n'est pas encore fait est dans `docs/ROADMAP.md`. Les décisions qui
t'attendent sont en bas de ce fichier.

**Astuces** : `/wikigive` + une ligne de test collée telle quelle (ex. `/wikigive Lot du 29/10 : Leeching Dagger, Bloody
Rupture, ...`) donne tous les objets nommés (empilables par 99, les noms introuvables sont listés) ; `/wikispawn` fait
de même pour les PNJ (titres du wiki, en solo, ex. `/wikispawn Mega Flocko, Green Phantom`) ; `/wikievent giant skeletons`
lance l'événement des Giant Skeletons. Outils de debug (Cheat Sheet, sans recette) : **Fandom Dummy Spawner** (mannequin géant immobile qui
affiche les debuffs), **Test Swords** (une par élément), **Fandom Test Vial** (clic droit : choisir un debuff, clic
gauche : l'appliquer à soi et à l'ennemi le plus proche).

---

## 1. Corrections à revérifier

- [ ] (13/12) **Taming, retour du 13/12** (nouveau monde Hardmode) :
      King Slime : Slime Gun fabricable à l'enclume en Calamity++ seulement (absent de la liste en Full Fandom) ; page
      Vanilla item recipes. Queen Slime : 10 Sparkle Slime Balloons pour 2 Pink Gel + 1 Crystal Shard à l'enclume
      (Calamity++) ; à 50 ballons elle passe en vol (phase 2) sans échec. Cumulomenace : en ruée dans un tas de nuages,
      il rebondit et s'arrête. Cryogen / Pyrogen (Calamity++) : 60 s de combat après la réussite. Twins : garder le
      curseur sur chaque œil, 1 min (Full Fandom, remise à zéro après 1 s ailleurs) ou 40 s (Calamity++, 3 s ; « ♥ »
      quand un œil est fini, « ↺ » quand un compteur repart) ; en Calamity++, le premier fini passe aussitôt en phase 2,
      sans échec. Skeletron Prime : Skull en vrai casque 1 min (2 min en Calamity++) ; en casque d'apparence, rien. Aquatic Scourge :
      s'approcher à 25 blocs le réveille ; il poursuit et ne repart plus ; le mener à l'Océan propre

## 2. Portages : à tester en détail

Tout validé le 03/12 (rangé dans `docs/TESTS_VALIDES.md`). Plus de second test pour un objet déjà testé dans son lot : le
risque relevé par `legacy_risks.py` est écrit dans la ligne du lot (règle du 03/12).

## 3. Éléments (21/10)

- [ ] Multijoueur (si possible) : les debuffs se voient chez les deux joueurs (non testé, accepté le 22/10)

## 4. Phase 2, Taming, route sans tuer et divers (30-31/10)

- [ ] (31/10, phase 2) **Taming** (en cours : validés King Slime, Desert Scourge, Eye of Cthulhu, Crabulon, Eater of Worlds,
      Brain of Cthulhu, The Hive Mind, The Perforators, Queen Bee, puis le 08/12 tout le pré-Hardmode : Skeletron, The
      Slime God, Wall of Flesh, The Inventors, Wulfrum Excavator, puis le 13/12 Cryogen, Pyrogen, The Destroyer
      — fonctionnement seulement, l'équilibre sera vu pendant
      une partie de test complète ; liste dans `docs/decisions.md`) (nouveau monde, les deux modes) : King Slime arrosé au Slime Gun grossit, cœurs et
      « ♥ 25 % » ; sans le blesser 5 min → « King Slime has been tamed! », il disparaît et laisse son butin. Plus simples
      à tester : Desert Scourge mené à la plage, Eye of Cthulhu (30 tours), Ravager dans le Shimmer, Duke Fishron près
      d'un Truffle Worm. Blesser le boss : plus aucun progrès. Tuer un boss puis aller voir le Zoologist : « Soothe:
      <boss> » en vente (2/10/50 or), un seul par jour ; l'objet acheté disparaît et le boss redevient apprivoisable.
      Polterghast : 100 tombes posées dans le donjon le font apparaître déjà apprivoisé
- [ ] (31/10) **Route sans tuer** : Slime Gun fabricable à l'enclume (30 Gel + 4 barres de fer/plomb) ; Wall of Flesh :
      avec une maison libre dans l'enfer, le Guide revient en quelques secondes après l'invocation, et mener le mur à
      moins de 50 blocs de lui l'apprivoise (le monde passe en Hardmode) ; les ennemis du Solar Pillar lâchent parfois un
      Yharon Soul Fragment (1/20)
- [ ] (31/10) **Sprites animés du wiki** : Abyss Bar (rose et bleue, fixe, centrée dans la case) dans les deux modes, Phantoplasm et Astral
      Arcanum aussi ; en Full Fandom : Astral Bar, Cosmilite Bar, Effulgent Feather... fixes, et Vodka/Baguette avec
      l'image du wiki en inventaire, en main et en buvant/mangeant (pas coupée) ; Graydron et Auric Bar gardent leur
      animation de Calamity ; repasser en Calamity++ (rechargement) rend les animations des objets officiels
- [ ] (31/10) **Desert Scourge (Calamity++)** : apprivoisé ou tué avant Golem → pas de Abyss Bar (ni dans le sac) ; après
      Golem → 3-8 (Expert 10-17) ; en Full Fandom, toujours donnée
- [ ] (31/10) **Lunatic Cultist** : après Golem, avec la Lunar Cultist Hood et la Lunar Cultist Robe, passer entre les deux
      dévots à l'entrée du donjon : le Lunatic Cultist apparaît, « has been tamed! », butin et piliers lunaires
- [ ] (31/10) **Holographic Chessboard** : fabricable à l'établi (10 Glass, 10 bois, 1 Fallen Star) ; utilisé sans boss :
      échiquier holographique, « practice », mat en un (en deux après le Moon Lord) ; cliquer une pièce montre ses coups ;
      mauvais coup → « Wrong move! » et un autre problème ; Échap ferme. Contre le Brain of Cthulhu (sans le toucher) : il
      et ses Creepers s'arrêtent pendant la partie ; 3 problèmes résolus → apprivoisé
- [ ] (31/10) **Zoologist (correctif)** : acheter un « Soothe: <boss> » fait disparaître aussitôt toutes les offres de la
      boutique ouverte ; elles reviennent à l'aube suivante
- [ ] (31/10) **The Princess** (Arch Amaryllis + Profaned Core...) : comme The Prince, boule de feu qui éclate en 6
      flammes ; Moon Burnt en plus des Holy Flames
- [ ] (31/10) **Catastrophe Clayscore / Clayspore / Claycore** : éclairs rouges, bleus ou jaunes (On Fire!, Frostburn,
      Ichor) ; la Claycore est une bombe qui éclate en 3-4 éclairs (4-8 en frappe furtive)
- [ ] (31/10) **Elemental Claymore** : rayon coloré (rose, vert, bleu ou orange) qui traverse les blocs + 4 orbes
      arc-en-ciel à tête chercheuse ; Elemental Mix
- [ ] (31/10) **Frost Blade / Flare Blade** : orbes bleues ou orange à tête chercheuse (Frostburn / On Fire!) ; elles
      se combinent en Flarefrost Blade (recette du wiki)
- [ ] (31/10) **Outils du wiki** (Cheat Sheet) : Windslasher, Gusthammer, Lithos Pickaxe (mine les Lihzahrd Bricks, feu),
      Impact Adjuster, Crayfish Pickaxe (hache + marteau), Carapace Hammer, Astral Hammer (portée +3), Astral Axe
- [ ] (31/10) **Porpoise Pistol** (Dolphins en Hardmode, ou Cheat Sheet) : trait bleu qui rebondit 3 fois et traverse
      2 ennemis, sans munition ; **The Food Chain** (Colossal Squid) : fouet ; chaque coup donne Well Fed 10 s
- [ ] (31/10) **Ensemble War** (armée gobeline, ou Cheat Sheet) : Warbow (les Wooden Arrows deviennent des War Arrows,
      War Cleave), War Staff (boule grise), Warbell (épée d'invocation : cloche, sbires +10 % 5 s), Warglaive (glaive
      soumise à la gravité ; en frappe furtive elle se plante dans le sol), War Arrows ; tous infligent War Cleave
- [ ] (31/10) **Slime Puppet Staff (Full Fandom)** : maintenir le clic : une boule de slime suit le curseur ; relâcher : elle se
      fige ; au-delà de 10, la plus ancienne disparaît ; deux boules proches sont reliées par une bande rose ; un zombie
      ne traverse ni les boules ni les liens ; aucune n'inflige de dégâts ; en Calamity++, l'arme de Calamity
- [ ] (31/10) **Matériaux posables** (Cheat Sheet) : Aeroplate, Tenebris, Thorium Ore... se posent comme des blocs pleins
      (texture du wiki, sans bordures), se cassent et redonnent l'objet ; les minerais brillent au Spelunker ; Flahium
      Bar, Verdantium Bar, Omnicidal Sludge Bar se posent comme des barres de métal (empilables)
- [ ] (31/10) **Butin générique** : les ennemis de la jungle lâchent parfois (10 %) une Accidated Reactive Essence, ceux
      de la neige une Waterfreeze, de la Corruption une Noctic... ; chaque boss lâche un Conquest Fragment ; les bestioles
      et PNJ de statue ne lâchent rien
- [ ] (31/10) **Brimstone Elemental** : préparer des maisons libres dans la Brimstone Crag ; pendant le combat, chaque PNJ qui
      y emménage (ou y revient après sa mort) fait avancer ; 5 → apprivoisé
- [ ] (31/10) **Leviathan and Anahita** : relâcher un Goldfish pendant le combat fait venir Leviathan tout de suite ; chaque
      Goldfish qu'il touche meurt et compte ; à 100, le duo est apprivoisé
- [ ] (31/10) **Golem (ballon de plage)** : pendant le combat, lancer un Beach Ball : chaque contact du ballon avec un
      joueur ou avec Golem fait avancer (« ♥ 25 % » vers 13) ; posé immobile 3 s, il saute en l'air ; il ne disparaît
      pas ; à 50, Golem est apprivoisé (temple ouvert pour la suite : le Lunatic Cultist peut apparaître)
- [ ] (31/10) **Exo Mechs** : pendant le combat, parler au Tax Collector : texte sur les impôts de Draedon et bouton
      « File Draedon's taxes » ; payer 1 platine les apprivoise (pas de bouton hors combat ; sans 1 platine, refus)
- [ ] (31/10) **Supreme Calamitas** (monde où tous les autres boss apprivoisables le sont) : sa vie baisse seule si on ne
      la touche pas ; à 5 %, message « press Alt+F4 » ; quitter le jeu puis recharger le monde : elle apparaît et est
      apprivoisée aussitôt (butin, Brimstone Witch). La toucher avant : plus rien ne se passe au rechargement
- [ ] Recettes : l'Elemental Quiver accepte n'importe quel carquois (« Any Quivers »), l'Ethereal Talisman n'importe quelle
      Mana Flower ; les recettes « Silver/Tungsten Bar » acceptent les deux barres
- [ ] (31/10 soir) **Difficulté du Taming (Calamity++)** : Skeletron : après le bras de fer, il se bat ; 30 s plus tard
      un bonneteau s'ouvre (tout figé), puis 30 s plus tard un Simon ; apprivoisé après les trois ; un jeu perdu revient 30 s
      plus tard. Crabulon, Dragonfolly, Lunatic Cultist, Polterghast : « Calming down... (60 s) » avant d'être apprivoisés
      (40 s pour le Hive Mind), le toucher pendant ce temps fait échouer. Quartet : 3 taxes, « Not so fast! » avant 60 s.
      Desert Scourge 40 s à la plage, Cryogen 20 s, Prime 2 min, Destroyer 8 ruées, Astrum Deus 3 étoiles. Brain : 5
      problèmes (en un coup depuis le 08/12), une erreur en retire un. Wall of Flesh : pas de Guide pendant 3 min.
      Brimstone Elemental : un PNJ toutes les 30 s. Les deux modes : Aquatic Scourge ramené à la vraie mer (pas la
      Sulphurous Sea), Ravager dans un bassin naturel de l'Aether seulement. Queen Bee : casser des blocs de ruche (et
      faire tomber des ruches suspendues) : les abeilles libérées comptent, pas celles du Bee Gun ; la pioche ne les tue
      pas ; à 40, la Queen Bee arrive. Full Fandom : tout comme avant
- [ ] (31/10 soir) **Message du Taming** : seulement « X has been tamed! », plus de « X has been defeated! » avant
- [ ] (31/10 soir) **The Insacred Texts** (Zombie / Demon Eye, 5 %) : clic gauche sur un groupe : portails rouges sous 3
      ennemis, bras qui monte et les tire vers le bas (450 dégâts) ; 25 s de recharge (affichée dans l'infobulle) ;
      clic droit : une phrase rose au hasard dans le chat (« ...then they kissed »), sans mana
- [ ] (31/10 soir) Infobulles de la Catastrophe Claycore et du Warglaive (vides avant)
- [ ] (31/10 soir) **Recettes du wiki pour les objets de Terraria** : Feral Claws (10 Silk), Glass en Astral Clay (le sable
      marche toujours), Angel Wings à 25 Soul of Light. Calamity++ : Cloud in a Bottle a ses deux recettes (30 Cloud, ou
      25 Feather / 12 Bottle / 50 Fallen Star), les potions ont encore leur recette en Blood Orb à l'Alchemy Table en plus de
      celle à l'Unholy Core ; Full Fandom : plus que les recettes du wiki pour ces objets (les recettes aux herbes restent).
      Exceptions à revoir au cas par cas : `Balance/recipes.json`

## 5. Passe du 02/11

- [ ] Murs du wiki : Abandoned Bronze Wall, Aeroplate Wall, Chaotic Brick Wall, Reinforced Acidplate/Freezeplate/Noctiplate/
      Redplate Wall se posent comme des murs (texture du wiki, répétée) et reviennent quand on les casse ; leurs recettes
      (4 murs pour 1 bloc) existent
- [ ] Augar of the Elements : l'Augur of the Void de Calamity porte ce nom, avec la recette du wiki (Eldritch Tome, Tome of
      Fates, Shadowflame Hex Doll, 5 Galactica Singularity, 8 Elemental Bar, 5 Luminite Bar)
- [ ] Gravitonomy Pike (recette du wiki) : la lance tire un rayon arc-en-ciel qui traverse les murs, se divise en 3 près d'un
      ennemi ; un ennemi touché par la lance attire les autres vers lui ; les ennemis touchés sont figés 0,5 s (Exo Freeze)
      et brûlent (Holy Flames, Frostburn, On Fire!)
- [ ] Recettes : Lazhar avec n'importe quel Zapinator ; Night's Edge du wiki avec le Volcano
- [ ] Ferro Claws : un Mechanical Glove jeté dans le Shimmer donne les Ferro Claws après le Moon Lord (avant : il se
      défait) ; +17 % dégâts de mêlée, -10 % vitesse, attaque auto ; une épée près d'un ennemi lance 2 éclats sombres
- [ ] Icicle Ring (pas encore de source, à donner) : la vie descend au tiers puis s'y arrête ; sorts gratuits, +50 % magie
- [ ] Gullet Worm : pendant une Blood Moon, casser des tas de cailloux fait parfois sortir un petit ver rouge, qui s'attrape
      au filet ; comme appât (puissance 120), il remonte plus souvent des ennemis de la Blood Moon
- [ ] Worm Meal (Gullet Worm + 3 Stinkfish) : avec un sbire, chaque coup lâche 1-2 vers rouges (5 au plus) qui courent vers
      les ennemis, s'accrochent, les rendent Confused et Slow, puis éclatent
- [ ] Flah Round (Draedon's Forge, 4999 par Flahium Bar) : rebondit 9 fois en petites explosions roses, puis une grande qui
      inflige Flahmes (perte de vie rapide) ; Flarrow : flèche qui tourne lentement vers un ennemi puis fonce à travers les murs

## 6. Passe du 13/11

- [ ] Aero Dynamite : la Skynamite de Calamity porte le nom du wiki (recette du wiki : 10 Dynamites + 1 Aerialite Bar)
- [ ] Disorderful Soul Artifact (recette du wiki) : réduction des dégâts à 0, course deux fois plus rapide, attaques trois
      fois plus rapides

## 7. Passe du 18/11

- [ ] Gel armor (recettes du wiki au Solidifier : Unpurified Gel + Wulfrum Bar) : 7 pièces, rendu Statigel en attendant
      les sprites ; ensemble : saut plus haut et plus rapide, saut supplémentaire en gel, invulnérable plus longtemps après
      un coup de plus de 100 ; Helm : les ennemis visent le joueur ; Hood : un Baby Slime et +1 sbire ; Mask : furtivité
      jusqu'à 50 ; Cap : +30 mana
- [ ] Les recettes de la Statigel demandent maintenant la pièce Gel correspondante (recettes du wiki)
- [ ] Bâtons écureuils (recettes du wiki en chaîne depuis le Squirrel Squire Staff) : tourelles posées au curseur qui
      tombent doucement ; Knight lance des couteaux, Baron des Prism Shards qui éclatent, Viscount des pieux qui
      traversent tout, Count des boules de feu chercheuses, Duke un flot de bulles, Prince des boules de feu qui explosent
      en trois plus petites, King des colonnes de lumière sur les ennemis
- [ ] Armes du wiki (recettes du wiki) : Terriblade (un effet au hasard par coup : feu, glaçon, éclair à l'écran,
      saignement, lancer qui se plante 5 s, éclats, lancer qui ricoche, saut vers le haut), Sea Stone Sickle, Auric Sword,
      Raito (vraie mêlée), Majestic Gar (baisse la défense de 1 par coup, soigne quand elle est à 0), Sea Stone Shuriken
      (100 par recette, traverse 2 ennemis), Dirt Clump (5 par bloc de terre ; frappe furtive : fragments), Sillyshark
      (une fois sur dix, une toux au lieu d'une balle)
- [ ] Armes du wiki (2) : Smoldering Seahorses (hippocampes chercheurs qui tombent sans cible), Aflaming Crystalliser
      (orbe qui ondule et tire des cristaux qui éclatent), Moonstone Knives et Ethereal Knives (rendent du mana ; les
      seconds explosent), Heavenwing Staff (5 chauves-souris dorées qui tombent près du curseur), Eye of Light (sbire
      qui s'accroche à l'ennemi et fait tomber des étoiles), Wooden Butterfly Staff (3 papillons sans place de sbire,
      3 charges chacun), Crustalline (dague qui tourne autour du joueur puis se plante ; éclate en frappe furtive)
- [ ] **The Inventors** (nouveau boss) : poser un Wulfrum Signal Transmitter (recette du wiki), clic droit avec une
      Draedon Power Cell → John et Jane Wulfrum apparaissent (« Your gear is no match... ») ; avec un Energy Core à la
      place : des robots Wulfrum pendant 30 s. John marche et saute ; à 75 % il fonce, à 50 % tire des éclairs au début et
      à la fin de ses ruées, à 25 % se charge, saute par-dessus le joueur et retombe. Jane tire à l'arc derrière John
      (flèches Wulfrum qui éclatent en Expert), puis couteaux en éventail, Blunderbuss, épée de près, Shock Cutters.
      Celui qui passe un seuil avant l'autre est protégé par un bouclier vert. Butin (sac en Expert) au second vaincu.
- [ ] Taming des Inventors : sans les frapper, utiliser une Diamond Ring près de l'un d'eux → apprivoisés, Wulfrum
      Hardhat dans le butin (2 défense, les pièges ne font plus de dégâts)

## 8. Passe du 19/11 et lots suivants (lots G → BK, jusqu'au 29/11)

- [ ] Bonus permanents (recettes du wiki, une seule fois chacun, gardés par le personnage) : Bagel Nuts (+25 pénétration
      d'armure), Chez (+7 % de chance et de dégâts critiques), Ham Pie (+8 défense, +8 % de réduction des dégâts, dégâts
      de défense divisés par deux), Juzie (régénération), KEX (+15 % vitesse d'attaque et de déplacement)
- [ ] Draconic Elixir (+16 défense, vol plus long et plus rapide 8 min ; avec Silva/Auric, la résurrection soigne à la
      moitié des PV puis 1 min sans élixir) ; Potion of Triboluminescence (Hunter + Spelunker + Dangersense + Omniscience) ;
      Stratus Beverage (-33 % de dégâts, deux étoiles chercheuses en plus à chaque tir)
- [ ] Outils : Anti-Moth Ointment et Anti-Starspawn Ointment (à mettre en favori), Catastrophe Claybore (foreuse 190 %),
      Dusty Axe, Rod of Misery (téléporte à l'opposé du curseur ; Chaos State 15 s), Wulfrum Mining Helmet (trésors,
      pièges sans effet, lumière devant soi), Jellyfish Cannonball (la fabriquer fait apparaître un Cannonball Jellyfish)
- [ ] Matériaux de la Flah générés (Derelah, Molten Flah, Hemorraize, Meld Flah, Empress Flah, Washed Flah) : leurs
      recettes du wiki s'appliquent
- [ ] Armes du wiki (19/11, recettes du wiki) :
      - Fakenado Staff (tornade qui tire des requins en peluche), Virid Vangar (gar au dos qui taillade devant soi),
        Catastrophe Claysiphonophore (éclairs de couleur)
      - Onyx Purge (lasers + éclats qui explosent), Interfacer Staff (rayon qui rebondit et tire sur les ennemis proches)
      - Exif Fist / Hand of God (poing qui explose en étoiles / planètes ; frappe furtive : ricochets, explosion géante
        pour le Hand of God), Stellar Kunai (se chargent au bout d'une seconde), Pastranion (bol à filaments),
        Vermillion Angel (lance très rapide, éclats chercheurs, explosion vermillon)
      - Celesticus (sans classe : lame à travers les murs, 8 cristaux), Deeepscale Bomb (flotte, explose au bout de
        5 s, ne casse que les blocs de l'Abyss)
      - Supercharged Dart Blaster (fléchettes qui explosent ; clic droit : onde électrique), Rods from God (pluie de
        fléchettes solaires ; clic droit maintenu 10 s : soleil qui explose sur tout l'écran)
      - Twentloon / Twenty-Twloon (20 / 22 harpons d'affilée), Terra Bow (3 flèches ; Wooden Arrows → traits qui
        glissent), Elemental Bow (7 flèches du ciel ; Wooden Arrows → traits arc-en-ciel chercheurs)
      - Grand Gar (explosions, traits arc-en-ciel sur les ennemis blessés, orbes de soin), Breakthrough (clic droit :
        souffle qui gèle ; frapper un ennemi gelé le brise), Summit Breaker (clic droit : la lancer, puis l'arracher)
- [ ] Ennemis du wiki générés (70, `WikiData/enemies.json`) : en voir quelques-uns apparaître dans leur zone (Wulfrum Slime
      en surface, Sun Bat sous terre en Hardmode, War Slime dans le Brimstone Crag, Famine Slime dans la Sulphurous Sea,
      Blighted Eye la nuit en Hardmode...) ; sprite, vie, debuff au contact, butin du wiki ; les autres s'invoquent avec
      Cheat Sheet
- [ ] Butin des ennemis du wiki (lot G, `WikiWeapons1119d.cs`) : Creature Capsule (Glitch ; la capsule explose et
      libère un fantôme qui tire des Lost Souls ; frappe furtive : 5 fantômes ; un critique tue net un non-boss),
      Guardians Wrath (Cuboid Curse ; lance, clic droit : lancer, le trident se plante ; clic droit encore : éclair x5 autour,
      il disparaît), Hailberd (Frigidemon ; 4-5 hallebardes en cercle autour du curseur, qui accélèrent, Frostburn),
      Pizza Wheel (Evil Animatronic ; une pizza de chaque bord de l'écran à la hauteur du curseur), Sign of the Operator
      (Tall Man ; maintenir : page devant le joueur qui lâche des tentacules, Ichor, cible des sbires), Elder Berry
      (Yggdrasil Ent, Scorn Eater... ; après l'avoir mangée, la touche « Elder Berry Dash » (F par défaut) lance un dash,
      1 s d'attente), Metamorphic Stone (Earth Elemental, Onyx Kinsman ; accessoire, Earth Elemental qui fonce, lance des
      rochers et frappe à x6 avec War Cleave et Armor Crunch).
- [ ] Lot H (`WikiWeapons1119e.cs`) : Axisdriver (rafale de 3 balles exo qui traversent tout ; clic droit : balle
      chercheuse x5 qui explose ; critique : 5 éclairs du ciel ; recette avec l'Elemental Saw Launcher), Elemental Saw
      Launcher (maintenir : scie qui tourne et tire des souffles ; relâcher : elle part et revient ; clic droit : rappel +
      explosion, 10 s), Obsidigun (Musket Balls → balles d'obsidienne qui éclatent), Onyx Minigun (8 balles + tir d'onyx),
      SDOMG (dispersion qui se resserre en 10 s ; clic droit immobile avec des Plasma Grenades : rayon, Slow/On Fire!/Oiled),
      The Generator (sceau qui attire les ennemis), Worst Prism (5 s de charge puis 7 rayons de couleur qui pulsent),
      Unending Void (anneau d'orbes, trous noirs ; à 150 coups « Void charged! », clic droit : trou noir supermassif),
      Garth (défense -1 par coup, soin, météores RGB qui éclatent en rouge/vert/bleu), Molten Piercer (couteaux qui
      éclatent ; frappe furtive : toupie de feu),
      Prehistoric Tablet (Mauler ; Sulphur Elemental : 3 nuages acides puis 5 ruées).
- [ ] **Pyrogen** (`Content/NPCs/Pyrogen/`) : en Hardmode, jeter une Cryo Key dans la lave → Pyrogen apparaît (rugissement).
      Bouclier : les projectiles qui l'approchent disparaissent (pas les sbires ni la mêlée). Phase 1 : tourne autour du
      joueur, rafales de 13 éclats, après 4 tours ruée vers le bord puis ruée visée (bouclier absent 4 s). Phase 2 : au-dessus,
      2 salves d'éclats qui retombent, se plantent et explosent ; ruées depuis le dessous ; arrêt avec anneaux de Magma Blasts.
      Phase 3 : sans bouclier, rangées de morceaux qui montent sous le joueur. Phase 4 : bouclier écarté qui tourne et blesse,
      Magma Blasts visés, téléportations annoncées par de la poussière orange. Sous 44 % (55 % en Rev.) : message « Pyrogen
      spins into a hellstorm! », il tourne, attire le joueur, anneaux d'éclats, dégâts reçus divisés par 2, puis amas qui
      éclate. Hors de l'Underworld : tout va deux fois plus vite. Butin : armes de la page (Obsidigun, Seared Shredder,
      Molten Piercer, The Generator, Hell's Bells), Soul of Pyrogen (20 %, +20 % mêlée, lances du sol en vraie mêlée).
      Taming : l'amener dans la neige en surface (3 s cumulées en Full, 20 s en Calamity++).
- [ ] Hell's Bells : la cloche suit le curseur et sonne un anneau de feu toutes les 50 images. Seared Shredder : faux de
      feu qui ralentissent et tournent sur place.
- [ ] Lot I (`WikiWeapons1119f.cs`) : Bucket of Coal (seau qui tourne et lance du charbon ; furtif : charbon qui
      grossit), Fracturing Fist (traînée rose, explose en 2 moitiés chercheuses ; furtif : 4 rebonds), 22 Hornet Round
      (une balle traverse un groupe en ricochant), Flaming Ice Bow (on perd 60 PV/s en le tenant !), Baow (2 flèches qui
      se croisent au curseur), Contaminated Dish (Plaguebringer Goliath : nuages verts, Plague). Recettes de l'Interfacer
      Staff, de l'Exif Fist, du Twenty-Twloon et de l'Elemental Bow maintenant fabricables.
- [ ] **Aquatic Hypercomputer** : poser la station (image animée sur 4 x 3 cases) ; utiliser le Static Hypermodule en la
      visant → image de l'étape 2, nouvelles recettes ; Capsule Vault Module → laser bleu qui ralentit les ennemis
      proches ; ... Abyssblast Laser Module → ennemis proches sous Evercold, la station fait Draedon's Forge. Casser la
      station rend la station et les modules. Un module ne s'utilise que sur l'étape juste avant.
- [ ] **Wulfrum Excavator** : frapper une Wulfrum Pylon avec une pioche → le ver sort du sol et la mange. Lasers du
      corps ; sous 60 % : cercle autour du joueur + hexagones ; sous 40 % : rectangle au bord de l'écran, salves aux coins ;
      sous 15 % : huit couché au-dessus du joueur, anneaux de lasers. En Expert, ennemis Wulfrum à chaque changement ; près
      d'une Wulfrum Pylon il brille en cyan (plus dur) et lâche une Wulfrum Lure s'il meurt ainsi. Taming validé le 08/12 ;
      avec les Wulfrum Lenses, le Wulfrum Mining Helmet se fabrique. Après lui : Energy
      Orbs sur les ennemis Wulfrum, Desert Medallions sur les Cnidrions. Wulfrum Fusion Array (Inventors, Excavator) :
      rafales vertes, les sbires visent l'ennemi touché.
- [ ] Lot J (`WikiWeapons1119g.cs`, avec Cheat Sheet : leurs sources n'existent pas encore) : Acid Bow (2 flèches,
      vertes avec des Wooden Arrows), Butcher (tire de plus en plus vite et droit), Talon Burst, Titanslayer (1 tir sur 3
      gros, éclate en âmes), Aspid Blaster, Caustic Claw (vrilles vertes), Steel Blade (plus fort après avoir frappé un
      ennemi qui fait mal), Swift Sword (plus fort en courant, Swiftness au kill), Calamity Sword (fragments ; x3 dans le
      Brimstone Crag), Steel Kunai.
- [ ] **Acidsighter** : Poisoned Sclera (recette du wiki) dans la Sulphurous Sea la nuit → boss. Mutated Eyes, 3 charges,
      Acid Bombs (6 gouttes), Teeth Bombs (dents chercheuses) ; sous ~50 % : rugissement, lueur verte, nouvelles attaques ;
      sous ~30 % : lueur forte, chaîne de ruées, Mutated Clusters. Le jour ou hors de la mer : beaucoup plus rapide. Butin :
      Acid Bow, Caustic Claw, Pungent Bomber, Corrosive Eye Staff, Razor Teeth. Taming (proposition) : 20 s dans l'Océan.
- [ ] Lot K (`WikiWeapons1119h.cs`) : Arngren (arrosage), Flounder Mortar (jet d'acide), Megaskeet (lumière + Sunskater
      tous les 17 tirs), Confection (gâteau → flaques de glaçage), Dual Cane (hélice noire et blanche), Ichor Dagger (rebonds),
      Heaven Piercer (foreuse ; clic droit : laser qui creuse un tunnel).
- [ ] Lot L (`WikiWeapons1119i.cs`) : Onyx Gunblade (avec des balles dans l'inventaire : tirs à chaque coup), Onyx Staff,
      Thunder/Aero/Plasmaflash Bolt (rebonds), Rose Bow (entailles roses), Pumplerfaust (maintenir 5 s : grosse explosion +
      brume), Gourdler (maintenir : jusqu'à 8 courges), Celestial Nuke (aura violette, braises, étoiles).
- [ ] Lot M (`WikiWeapons1119j.cs`) : Dark Energy Staff (2 tourelles), Jet Engine (poing), Profaned Nucleus (Providence),
      Unsealed Singularity (trous noirs qui attirent), Twisted Netherite Scythe (invincibilité au coup), Wrath of the
      Eldritch / of the Cosmos (pulsation au curseur, anneaux).
- [ ] **Grand Thunder Cnidrion** : Desert Medallion dans le désert **le jour** → ce boss (la nuit : Desert Scourge comme
      avant). Éclairs du ciel, charge après un tremblement, Storm Cnidrilings ; sous 45 % plus rapide, salves de 3 tirs ;
      caché derrière des blocs : traits qui traversent. Expert : tornades. Butin : Talon Burst, Sea Stone Bars...
- [ ] Lot N (`WikiWeapons1119k.cs`) : butin d'ennemis existants — Infected Dagger Misses No Skeptics et Varroa Hack
      (Plaguebringer Goliath), Cursed Spear (Clinger), Earthen Clicker (Earth Elemental ; frappe au curseur), Nightform
      (Wall of Flesh ; +25 % de mana la nuit), Ghast Relic (Clam ; fantômes sur les coups de sbires), Purgatory Blaster
      (Providence), Dragon Flame Barrage (Yharon).
- [ ] Lot O : Yggdrasil Core (aura dorée qui brûle), Babil Destruction Core (5 s plus rapide après un coup reçu), Spear
      of Liberty (3 lances, deux chercheuses).
- [ ] Lot P (accessoires) : Blazing Powder (boule de feu tous les 2 tirs), BFB (4 sauts puis vol 5 s, pas de dégâts de
      chute), Magna Core (potion de mana → 8 sphères), Quiver of Madness (portails rouges qui renforcent les tirs),
      Socratic Sapphire (coups x5 de temps en temps, debuffs courts), Cobalt Night / Palladium Light Circuit,
      Terraformance, Earth Destruction Core.
- [ ] Lot Q : Fracture Staff (crawler qui bondit, cristaux), Holy Mackerel Staff (poissons, demi-place), Infernum Kris
      (humain qui lance des couteaux, se téléporte), The First Fracturer (rayons qui en appellent d'autres).
- [ ] Lot R : Unloxcalibur, Aspect of the End, Gamma Ray Burst (yoyo qui frappe très vite), Dark Harvest Staff, Prominence
      (tempête au curseur), Chrononimbus, Crius Prime (clic droit : charge), Bolide Launcher (comètes).
- [ ] Lot S : First Crescent, Wrath of the Dragons (pulsation orange, tornades de feu), Rivers of Frost (1 dégât + 1 % de
      vie retiré ; clic droit : coûte de la vie et le mana, lames de givre), The Otherside (déchirures qui fusionnent),
      Ecological Collapse (mines à aura électrique).
- [ ] Lot T : Microhavoc (gel), Frightshooter, Crystallic Coin Gun (pièces qui explosent), Landscapist (double appui au sol)
      et Seascapist (sous l'eau) Mobilite Fragments, Shatterspectre Tracers (course rapide, fée).
- [ ] Lot U : Doctrine Spear (4 orbes de couleur), Chemicircle (yoyo à gaz), Nightic Blaster (étoiles ; la nuit à travers
      les blocs), Cyberlight Striker (clic droit : cible → fléchettes chercheuses), Phantasmal Rune (fantômes ou feu qui se
      propage sur les coups de sbires).
- [ ] Lot V : Coldetecht, Gluehunter (balles chercheuses), Hyperhavoc, Coldant Firestarter (clic droit : flammes autour,
      +20 défense), Abysscent Derailer (roquettes → étoiles), Noctic Weaver (toiles), Waterfrosia (pluie qui remonte),
      Nocturnal Odyssey (orbes autour d'un ennemi), Silva Module.
- [ ] Lot W : Astralence, Magnic Circularity (yoyo qui attire), Decreator, Technicate (balles qui se dédoublent), Ifflamator
      (flammes autour du curseur), Technomagica, Reactive Pickaxe, Supreme Onyx Drill.
- [ ] Lot X : Digital Cheese Spear (barrage de mini-lances), Exodimus (dagues plantées qui explosent en lasers), Endentant
      Bow (flèches en chaîne), Dethermination (entailles), Clamor Noxus (étoiles et Noxlings du ciel), Lunatic Beats
      (boomerang aux pouvoirs lunaires).
- [ ] Lot Y : Rox (éclats ; clic droit en l'air : plongée), The Archalis (caracal de temps en temps), Tenebris Tides (bâton
      qui tourne, lances), Ribbon Flintlock Rifle Cannon (clic droit : rubans), Planterror Staff (mini Guntera, 3 modes).
- [ ] Lot Z : Twin Cranes, Whipped Bouquet Blade (pétales), Cirnogenic Staff (clic droit : sbire ↔ sentinelle).
- [ ] Lot AA : Phototerminator (clic droit : étincelles), Sandstorm (Great Sand Shark ; sable en munition), Morpho
      Doomblade (clic droit : arbitre), Prism Destroyer (épée sbire ; clic droit : lancer).
- [ ] Lot AB : Quintessence Cannon (faisceaux qui se croisent, explosions au resserrement), Justice and Splendor (3 coups
      puis clic droit : ruée ; furtivité pleine : lancer), Divine Intervention (Meteor Heads ; étincelles, tête de météore,
      Holy Flame, lancer furtif avec une armure de furtivité).
- [ ] Lot AC : bonus permanents (Revengeance : JOOZ, Potato Cat, YashBrowns, Adrenaline of the Gods, Rage of the Cosmos ;
      SAUS +10 % de dégâts), Active Healing Potion (600 PV, 40 s de Potion Sickness), Cobalt Skin Potion (+14 défense),
      Sugars of Calamity (Euphoria puis Dysphoria ; 3 prises d'affilée : Anxiety), les 7 fléchettes avec une sarbacane
      (Exterminative : fléchettes planétaires ; Nighterrial : crochets ; Profaned Crystal : ricochets ; Profaned Fire :
      division après 7 blocs ; Terrestrial : plantée ; Vortex : tourne autour du joueur ; Waterfrost : bonds, stalactites).
- [ ] Lot AD : Ace's Low (balles de mousquet → piques), Skull Fracture (javelot + lames avec
      du mana), Sky Clearer (éclats), Arkflammator (faux + arcs, ennemis immobilisés par Noctactricity), Angel's Thesis
      (tourelle), Cored Line (noyau au bout du fouet), Driftorcher (torches consommées), Grarble Spear, Gluelic Blade (clic
      droit : estoc + onde), Exterminator (yoyo sans limite, anneaux), Chain Spear (clic droit : ramener ; clic gauche :
      parade), Dissfusion Disk (glaives puis explosion). Hyperhavoc : Abyssal Flames ; Phototerminator : ennemis confus.
- [ ] Lot AE : Calamitous Vortex (aspiration, tentacules), Lacelinous Nocturne, Dead Star's Laser Rifle (4 couleurs à la
      suite), Grarble Bayonet (contact), Holy Napalm Launcher (roquettes), Diminishing Victory (frappe furtive lente),
      Grand Reef (lancer en l'air : plus d'éclats), Duet Hit et Miracle Smacker (marquage avec des sbires), EXO-LOTL
      Staff, Evercoldance (tourelle).
- [ ] Lot AF : Meridian (lance tenue, épées qui tombent), Stratoctrine Spear, Tendon Tides (Shred qui cumule sur les
      critiques), Twisted Netherite Sword (tue d'un coup hors combat de boss), Wind Turbine Blade (3 estocs puis clic
      droit), Xenon Cutlass, Overloaded Combatant Blaster, Revolvin' Mc'Coy (6 coups, clic droit : recharger), Sister's
      Toy Rifle, Ram's Revenge (Wither), Shading Manual (orbe), Shadow's Descent (clic droit : effacer).
- [ ] Lot AG : Fathomless Soul Artifact (dégâts qui montent, PV max qui baissent), Mobilite Core et Ravenous Soul
      Artifact (ruées : double appui), Night Cloak (PV x3 ; avec un boss Elemental : Obstructed), Exotic Beacon
      (élémentaire), Lunarspectre Tracers (fées en courant), Dreamy Belt (papillons, touche G, onde en croissant).
- [ ] Lot AH : Braxaxe (clic droit : murs), Destinary (disques qui coupent les arbres), Grarble Obliterator, outils en
      Twisted Netherite (pelle : carré de 10 x 10), Meld Skin Potion (+22 défense), Supreme Strange Brew.
- [ ] Lot AI : poser Bronze Smelter, Scroll Press (fabriquer un objet du Loom à côté) et Advanced Void Condenser ; vérifier
      le rendu des planches (cases bien alignées).
- [ ] Lot AJ : Titan Tides (aura qui grandit), Gearwork Shield (clic droit photo, clic gauche retour en arrière, puis
      lancer), Tyrant Shield (renvoyer un projectile), The Ones Striker (chaque sorte de pièce, Cosmilite Coin), Esseric
      Skin Potion, Uncharged Flahium (devient une Flahium Bar en 60 s).
- [ ] Lot AK : Batfly Bait, Cool Item, Elemental Delight (familiers qui suivent, sautent, volent quand ils sont loin) ;
      Astralination (Astrum Aureus, Astral Infection la nuit).
- [ ] Lot AL : H.S Trident (rayon derrière), XB-∞ Hekate (geysers), Gloomy Trident (combo ; en Revengeance : activer la
      Rage en la tenant), Stringstreaker (lignes), Wrath of the Gods (pulsation), Grand Purification (clic droit :
      Supernova puis piliers), Consequences of Power (3 modes).
- [ ] Lot AN : armures Twisted Netherite (avec les bottes en accessoire : Wither), Elderstone (œil de Xeroc), Frozen
      (touche de bonus d'armure : parer un ennemi, un projectile, rien), vanités Archangel et Catarachedrae (rendu porté
      provisoire).
- [ ] Lot AO (Tainted Potions, recettes du wiki : potion + Disgusting Meat) : en boire quelques-unes et vérifier l'effet de
      la page (Archery : flèches lentes, arc rapide ; Invisibility : ennemis invisibles jusqu'au premier coup ; Water
      Walking : marcher sur l'air, mourir au sol après 3 s ; Spelunker : minerais déguisés, ramassés en passant ; Wrath :
      un ennemi meurt chaque seconde ; Shine : écran sombre, tirs chercheurs) ; une potion normale ne se boit pas pendant sa
      version Tainted (et inversement)
- [ ] Blocs du wiki (20/11) : poser Cyberlight Brick, Esseric Brick, une Flah Brick et un Compressed Stone Block (aspect
      du bloc posé, se cassent et se ramassent)
- [ ] Lot AP : Jake (messages en tuant), RGB Graydron (entailles arc-en-ciel), Totality Tides (boule au curseur ; centrée
      sur soi : tirs partout), Bazooka (deux tirs par boss ; Grenade Shells chez l'Arms Dealer avec un Bazooka), Ghoststreaker
      (4 lignes), Ogscule (rien en pré-Hardmode ; rayons en Hardmode ; Demon Eye avec 3 Ebonwood Chairs), Wisdom of
      Survival, Terreye Staff (trio ; clic droit 5 s sur un ennemi), The Dreaming Ghost (deux papillons, +10 % dégâts, +2
      régénération)
- [ ] Lot AQ : Quantum Flahium Shock Device (yoyos à deux, contrepoids, flah en vraie mêlée, Flahmes), Ejection Device
      (flahblades derrière les tirs de spy, 3 flares sur une frappe furtive), Zenith Arcanum (élémentaires, gladiateurs et
      trio de Howl invoqués ; membres squelettiques quand les sbires frappent)
- [ ] Lot AR : Klepticoin dans un Coin Gun (gros dégâts), Exo Avalon (se vend très cher), Dialup (marteau)
- [ ] Lot AS (butin du wiki, ou Cheat Sheet) : Bad Apple (Utsuho : orbes, étoiles, plongeon, rayons), Cirrhotipede et
      Profaned Whiplash (fouets : nanites ; explosions sacrées et éclats sur un ennemi tué), Plague Caller MK III (toutes les
      places : Plague Emperor), Holy Purge (lance-flammes), Holiday Halberd (sacs qui rebondissent), The Last Lightice (glace
      qui reste 3 s ; furtif : 20 morceaux), Death-Needle Stinger (aiguilles enchaînées ; clic droit : dard), Cent Striker,
      Leaves of Crabulon, Cosmic Stone, Oil Bottle (Cyn repousse les ennemis toutes les 5 s)
- [ ] Lot AT : Kos Fragment (Skeletron ; dans l'espace, le Donjon ou les Enfers : un des trois boss), Devious Aestheticus
      (plus de cristaux avec des places de sbire libres), Wakasagihime (ennemis projetés contre un mur), familiers
      Everflute et Crystallised Stiriatic Chunk
- [ ] Lot AU : Entropic Refiner (poser la station : 4 × 4 ; World Breaker se fabrique dessus), World Breaker (clic
      droit : la boule casse les blocs), Demon Core (aura violette ; furtif : nuage), Salt Booklet (Sulphurous Sand à
      l'Extractinator) puis Salt Water Bolt, Miracle Coin et Klepticoin dans The Ones Striker (chaînes de 14 et 10 pièces)
- [ ] Lot AV : Charity, Palladium Dartshooter (2 fléchettes), Frostflow Edge (1 dégât + 4 % de la vie ; clic droit avec le
      mana plein : moitié de la vie, vagues ; dans l'eau sous 40 défense : perte de vie), Omega Ray (5 rayons ; clic droit),
      Flame Boy Popsicle (ramasser l'esquimau après un coup : rang D → U affiché, explosions, tourbillon, éclats)
- [ ] Lot AW : Hornet Round armor complète : 22 nains autour du joueur (les petits foncent, les grands tirent), les balles
      deviennent des 22 Hornet Rounds (casque), touche de bonus d'armure : frelon qui vole partout, les nains disparaissent ;
      +2 de régénération à l'arrêt
- [ ] Lot AX : Shadowspectre Tracers (ailes, vol sans fin, fées), Spy's Lootbox (effets des 12 ingrédients, copie qui tombe
      du ciel à chaque tir de spy), Universal Stone (effets des 6 pierres, Cosmic Elemental très fort, bouclier violet),
      Earthshooter (2 fléchettes chercheuses)
- [ ] Lot AY : Nucleate Gello (Cragmaw Mire : un slime vert qui se colle aux ennemis ; les slimes de King Slime ne vous
      touchent plus), Assortegelatin (slime de la couleur du biome ; aucun slime, même King Slime, ne vous touche),
      Slimelgamation et The Godfather (effets de tous leurs ingrédients)
- [ ] Lot AZ (butin selon la difficulté, ou Cheat Sheet) : Arcanoid Orb (touche F : l'orbe va au curseur ; maintenue :
      elle le suit), Astral Bulwark (étoiles quand on est touché), Blood Element (morceaux de viande ; touche C), Burden
      Breaker (courir très vite, hors boss), Dread Bone (sbires qui explosent et reviennent), Fancy Flesh Skull (Adrénaline
      plus longue), Lead Wizard (deux jets de balles en V)
- [ ] Lots BA et BB : The Everquartz (barre sous le joueur ; pleine : touche V, soin de 500 PV), Hi-Scan Camera (clic droit :
      mode ; Scan prend les debuffs des ennemis, Snapshot les rend dans le viseur), Plaguecom Tablet (dessiner une ligne ;
      clic droit : défensive, qui bloque les tirs ; double appui sur Bas : recharge l'encre contre du mana)
- [ ] Blocs de biomes (20/11, Cheat Sheet) : Plagued Stone, Baronsand, Torrefied Tephra, Tanzanite Glass... se posent et se cassent
- [ ] Lot BC : Demonshade armor complète : les ennemis touchés prennent Demon Flames (perte de vie énorme, poussière violette) ;
      Shadowspectre Tracers : Umbric Fumes ; Zenith Arcanum : Demon Flames parmi les debuffs des sbires
- [ ] Lot BD : Demon Potion (les slimes en lâchent ; boire : beaucoup plus d'ennemis), Expired Medication (après 20 Life Fruits :
      +100 PV), Desolate Flah (jeter Merge Flah + Energy Core + Yharon Soul Fragment + Alloy Bar + Meld Bar dans la lave)
- [ ] Lot BE : **Polyphemalus** : Fused Eye la nuit (recette du wiki) ; phase 1 (lasers, glace, flèches, boules d'ombre,
      charges, bullet hell), puis quatre yeux ; le dernier tué donne son arme (Heterochromia, Chain-Saw, Nystagmus,
      Tetrachromancy) ; avec le Shield of Cthulhu équipé et seulement des coups de bouclier : pas de séparation, Polypebral
      Shield ; Taming : rester face à lui 20 s la nuit sans le frapper
- [ ] Lot BF : **Destroyer of Sanity** : Fleshly Horn dans le Crimson ou la Corruption ; invulnérable tant que le podium
      existe (le casser, il revient 6 s après) ; anneaux, lasers, pointes, lignes croisées ; versions renforcées ; à 50 %
      phase 2 rouge (6 podiums, écrasement qui retire les ailes, yeux sombres, 2500 PV en Expert) ; Screamers en Expert (5500 PV : vérifier que le combat reste jouable) ; une des 5 armes :
      Bleeding Influx (dents), Draftogen (gaz + clic droit qui l'enflamme en chaîne), Fleshly Megaphone (« A » qui
      rebondit, Irritated), Neural Whipper-Snapper (sbires qui choquent, Manic Seeker), Hemorr-Rang (pointes, frappe
      furtive) ; après le Wall of Flesh, le cor pourrit si le boss n'a pas été vaincu
- [ ] Lot BG : Plumage Pow (tête qui tire des cercles), Venus Flytrap, Wrecking Ball (boules du ciel), Hand Hook (ennemi
      projeté derrière, contre un mur : dégâts x2), Gel Sword, Flint (tenir 1,5 s : vague de feu), Ore Spawner Staff
      (minerai toutes les 20 s), Christmas Carol (frapper la cloche au fouet), Wrenching whip (attire), Winter Breeze,
      Dart Sun, Reactor Accelerator, Outplanetary Dartshooter, Vehement Gemstone (pas de mana sans ennemi), Neuraze
      (tenir longtemps), A M S (bombe), The Watered Pew Pew, Elusive Feather (beaucoup de debuffs)
- [ ] Lot BH : **The Wall of Bronze** : pêcher une Ancient Console dans la lave du Brimstone Crag (après Yharon), la poser,
      clic droit avec une Bloody Vein en main ; le mur traverse le monde ; armes (griffe, laser qui glisse, tourelle) ;
      bouclier avec 4 armes ; Leeches et Maws (cœurs) ; pioche sur le mur → Abandoned Bronze Plating ; derrière le mur on
      est ramené devant ; Revengeance : phase 2 à 10 % ; Taming : le laisser atteindre l'autre bout du monde ; The WOBbler
      (glacier au clic droit), Large Father (foreuse, clic droit qui creuse 7×7), Heavy Metal Trash Can (familier)
- [ ] Lot BI : The Progression (mana rendu en prenant des coups), Elementary/Calamitous Orbit (5 essences qui tirent ;
      elles partent quand on enlève l'accessoire), Bloodred Alliance (Blood Demon), Exo Gel, Treasured Family Pendant,
      lul (aucun dégât), Shattered Module (ennemis figés 1 s), âmes : Pathogen (draine un PNJ de ville), Carcinogen
      (fumée), Hydrogen (lave → eau), Oxygen (rafales avec une arme d'invocation), Ionogen (foudre en vol), Phytogen
- [ ] Lot BJ : Gem of Exodygen (50 PV + 50 mana, pas consommée), Psy Rod (téléportation + champignons), Abysscent
      Pickaxe, Ripper Shark (pêche dans l'Abyss couche 4), The Codseeker (lave ; rarement redevient Wood Fishing Pole),
      Romulus (le poser près de l'eau, clic droit : ses poissons, clic gauche : le reprendre), Honey Cooling Cell (sur The
      Codebreaker : abeilles contre les ennemis proches)
- [ ] Lot BK : créatures : Crocodile Herring (Océan après Leviathan), Minnows Prime (eau du Dungeon après le Moon Lord,
      beaucoup d'ectoplasme), Barocrab (fond de l'Océan, rare), Dust Mite (cavernes) ; les attraper au filet, les relâcher ;
      appâts (Arctic Lacewing 200...) avec Cheat Sheet

## 9. Lot du 30/11 : Stamina Meter

- [ ] Lot du 30/11 : Dust Bunny, Magma Booster, Ever Ink, Stamina of the Vengeful, Sunwitch, Cookie Bunny, Chaotic Grapes, Ashes of the Sunken Sea
- [ ] **Stamina Meter** (monde Revengeance, après le Metabolic Converter ; les deux modes) : jauge violette à 1× sous la
      jauge de Shortstrike (déplaçable, survol : « Stamina: x/100 ») ; elle baisse près des ennemis (2 fois plus vite dans
      la Brimstone Crag), plus vite pendant un boss ; parler au Stylist ou à la Zoologist la vide ; en Full Fandom parler
      aux autres PNJ la fait baisser, en Calamity++ remonter ; voler plus d'une seconde aux ailes retire 90 une fois par vie.
      À 0 : Panic Attack (écran violet fissuré et déformé, le joueur glisse, plus de dash), au moins 9 s puis tant que la jauge reste à 0
- [ ] Les objets permanents augmentent le maximum (Dust Bunny +100, Magma Booster +150, Ever Ink +250, Stamina of the
      Vengeful +500, Sunwitch +502, YashBrowns +250) ; Cookie Bunny divise les pertes par deux ; Sunwitch donne aussi
      Rage +3,1 s et Adrénaline +46 % / +15,1 % ; les sacs de Deerclops, Calamitas et Signus en Revengeance contiennent
      Dust Bunny, Magma Booster, Ever Ink
- [ ] **Dark Statis** : 3 Panic Attacks dans la même vie → 20 à 40 s plus tard il sort du sol, cercle de flammes vertes,
      vous suit, fonce sur vous si vous restez près ; on ne le blesse que le curseur posé sur lui ; énorme explosion à sa
      mort ; Plague Keeper avant le Wall of Flesh (Cheat Sheet pour le faire venir directement)
- [ ] **Chaotic Grapes** : un 8e emplacement de covering apparaît, pour toujours ; **Ashes of the Sunken Sea** (Hardmode,
      ennemis du Sunken Sea) : 2 min plus rapide et plus fort mais critique -50 % et -20 défense, puis 1 h de manque

## 10. Lot du 30/11, 2e retour : armes

- [ ] Lot du 30/11, 2e retour : Gel Wand, Pearl Gloves, Red Umbrella, Slime Gun EX, Tiny Planet, Mambel-Jambo, Midas' Handshake, Hailstorm, Electrical Discharge, Noxcalibur, Exo Dragonblade, Redtide Spear
- [ ] **Armes de Goozma** avant puis après Supreme Calamitas (Boss Checklist / Cheat Sheet pour la marquer vaincue) : les
      dégâts et la dernière ligne de l'infobulle changent. Gel Wand (parasite qui fonce et éclate en bulles ; après : plus
      gros, libère 4-5 petits parasites), Pearl Gloves (gant planté ; après : paires de gants qui frappent, clic droit =
      claquement qui étourdit), Red Umbrella (lance, gouttes de sang qui tombent ; après : clic droit = pluie de gouttes au
      bout de la lance), Slime Gun EX (lent, boules qui explosent ; après : rapide, boules collées, clic droit = toutes
      explosent), Tiny Planet (planète en orbite autour de l'ennemi touché, plus rapide à chaque coup)
- [ ] **Mambel-Jambo** (pièces qui se détachent : lame, faucille, dague plantée, pioche dorée ; furtif : toutes),
      **Midas' Handshake** (pièces de monnaie, très rapide, Midas), **Hailstorm** (maintenir : petite, moyenne après 3 s,
      grosse après 7 s qui roule), **Electrical Discharge** (fléau, explosions de sang et Cosmic Freeze), **Noxcalibur**
      (rochers qui roulent ; en l'air clic droit = plongée, explosion au sol toutes les 30 s avec un son quand elle revient),
      **Exo Dragonblade** (3 coups : montant, descendant, estoc puis ruée enflammée qui explose sur un ennemi)
- [ ] **Redtide Spear** (4 Sea Remains à l'enclume) : estoc ; en courant vers la cible, lance basse qui repousse plus fort ;
      en relâchant, coup vers le haut qui projette l'ennemi, qui prend des dégâts en retombant

## 11. Lot du 30/11 (3) : coverings

- [ ] Lot du 30/11 (3) : Slimy Wisdom Tooth, Yharim's Curse, Calamitous Soul Artifact, Catarachedrae, Drained Catarachedrae, Sanguined Catarachedrae, Eternal Pillow, Nameless Rat, Silver Heart, Quantum Flahium Transcendental Device, Thrower's Gauntlet
- [ ] **Slimy Wisdom Tooth** : frappe furtive → 4 dents qui cherchent, soignent ; **Yharim's Curse** : on prend presque
      deux fois plus de dégâts ; **Calamitous Soul Artifact** : dégâts qui montent près des ennemis, cœurs rouges à la mort
      des ennemis (on les ramasse pour 10 PV, sinon ils explosent)
- [ ] **Catarachedrae** : cercle de sang au curseur ; clic sur un ennemi : 1 dégât, Hemophilia (icône au-dessus des boss),
      défense en plus ; jetée dans le Shimmer → **Drained Catarachedrae** (clics rapides qui blessent et ralentissent dans
      le cercle) ; **Sanguined Catarachedrae** : saignement, explosion au 6e coup
- [ ] **Eternal Pillow / Nameless Rat / Silver Heart** : un compagnon apparaît (Xun'Bakyr soigne par orbes, Ash fonce sur
      les ennemis et donne un dash d'invincibilité, Eleanor retire les debuffs d'un ennemi toutes les 15 s contre des bonus)
- [ ] **Quantum Flahium Transcendental Device** (magie, mana, Mana Burn au lieu du Mana Sickness) ; **Thrower's Gauntlet**
      (mêlée, 4 debuffs à chaque coup, yoyos du Yoyo Bag)

## 12. Lot du 30/11 (4) : outils

- [ ] Lot du 30/11 (4) : Rod of Harmony, Umbren Sprayer, Aurikia-5220
- [ ] **Exhume** (Brimstone Locus de Calamity, après Supreme Calamitas) : la Rod of Discord devient la **Rod of Harmony**,
      le Yharim's Gift le **Yharim's Curse**. Rod of Harmony : refusée avant la Boss Rush ; téléportation, Chaos State, et
      parfois un effet au hasard (ver, saut, cri, dynamite qui se divise, météore, pièces doublées...)
- [ ] **Umbren Sprayer** : jet violet qui fait disparaître n'importe quel PNJ, sans butin ; **Aurikia-5220** : infos du
      Shellphone, en favori dash et défenses de l'Asgardian Aegis

## 13. Lot du 30/11 (5) : familiers et poissons-sacs

- [ ] Lot du 30/11 (5) : Celestial Clump, Cute Scales, Disgusting Seawater, Suspicious Looking Chicken Nugget, Violet Heart of Calamity, Babilfish, Contusion Fish, Robo Puffer, Shattered Carp
- [ ] Familiers : chacun suit le joueur (créature astrale à pied ; les autres volent ; le Microbial Cluster n'est qu'une
      poussière verte qui éclaire) ; poissons-sacs : pêchés en Hardmode (Jungle, Désert/Donjon, Sunken Sea, Océan), clic
      droit : Essence of Babil, Essence of Rend, Shatterite Ore, un objet d'invocation mécanique

## 14. Lot du 30/11 (6) : Ionogen

- [ ] **Ionogen** (Cheat Sheet, ou pêcher dans la Sulphurous Sea pendant un orage en Hardmode) : boss bleu entouré de 4
      batteries qu'il tire une à une ; éclairs au sol annoncés par une ligne ; toucher l'eau pendant le combat tue. Frapper
      fort d'un coup le fait passer en orange (20 % puis 40 % de réduction des dégâts : gouttes d'acide, arcs, ruées,
      impulsions qui attirent) ; un très gros burst (8 % de sa vie en 2 s) le tue d'un coup. Butin : Essence of Sunlight,
      Soul of Ionogen
- [ ] Taming d'Ionogen (proposition) : sans le frapper, le mener dans le Désert (3 s Full Fandom, 20 s Calamity++)

## 15. Lot du 30/11 (7) : ennemis

- [ ] Ennemis (Cheat Sheet → NPC ou dans leur zone) : **Cryocore** petit et grand (neige en Hardmode, foncent, givre),
      **Gilded / Glistening Spirit** (Donjon après Polterghast, en tuant des ennemis : fuient, beaucoup d'argent et de
      Phantoplasm), **Aquatic Parasite** (Sulphurous Sea, saute hors de l'eau), **Lava Squid** (Abysse en Hardmode, boules
      de feu, lumineux)

## 16. Lot du 30/11 (8) : armures

- [ ] Lot du 30/11 (8) : Corpulent Mask, Corpulent Chestplate, Corpulent Pants, Corpulent Shoes, Banana Clown Mask, Banana Clown Sleeves, Banana Clown Pants, Banana Clown Boots, Grarble Weighted Helm, Grarble Platemail, Grarble Greaves, Entropic Skull, Entropic Tunic, Entropic Boots, Animatronic Head, Animatronic Torso, Animatronic Legs, Abyssal Helmet, Abyssal Body Armor, Abyssal Greaves, Hadopelagic Helmet, Hadopelagic Body Armor, Hadopelagic Greaves
- [ ] Chaque ensemble : bonus d'ensemble affiché au survol (bottes en accessoire pour Corpulent et Banana Clown) ;
      Corpulent (Burning Blood), Banana Clown (manger une banane : mana gratuit 10 s), Grarble (défense qui monte en tirant),
      Entropic (énormes bonus, Umbric Fumes), Animatronic (spy, Springlocked dans l'eau ou sous la pluie), Abyssal /
      Hadopelagic (lent hors de l'eau, plaques qui absorbent les gros coups)

## 17. Lot du 30/11 (9) : Oxygen

- [ ] **Oxygen** (Cheat Sheet, ou un Lab Seeking Mechanism dans l'Espace un jour de vent en Hardmode) : satellites qui
      foncent, vents froids (Chilled), glace qui tombe ; à 80 % deux Diviner Valkyries ; à 60 % téléportations et
      illusions qui absorbent les tirs ; à 40 % tout à la fois ; à 20 % un souffle qui repousse. Hors de l'Espace il
      devient plus rapide. Taming proposé : le mener dans la forêt en surface

## 18. Lot du 30/11 (10) : Pathogen

- [ ] **Pathogen** (Cheat Sheet, ou deux PNJ de ville tués pendant une Blood Moon en Hardmode) : se cache dans la roche,
      possède 2 PNJ de ville (poussière de sang, ils tirent des caillots, meurent après 40 s → cellules rouges) ; les
      ennemis tués deviennent des cellules blanches qui foncent, les bestioles des plaquettes jaunes qui le soignent.
      Taming proposé : rester près de la Nurse

## 19. Lot du 30/11 (11) : Carcinogen

- [ ] **Carcinogen** (Cheat Sheet, ou casser les murs d'une maison souterraine des Cavernes en Hardmode) : Blackout pendant
      tout le combat, plus de vol ; il se cache, fume, lance des cigarettes et s'enfonce 2 s après chaque coup reçu ; aux
      deux tiers, fantômes et armures possédées ; au dernier tiers, écran gris et 2 minutes pour le tuer (compte à rebours)
- [ ] Taming proposé : rester dans l'eau avec lui à moins de 30 blocs

## 20. Lot du 30/11 (12) : Phytogen

- [ ] **Phytogen** (Cheat Sheet, ou des coups de hache sur un arbre de la Jungle souterraine en Hardmode) : d'abord neutre,
      il dévore les ennemis de la peste ; frappé, il se bat : racines à casser (phase 1), bouclier (2), il creuse (3),
      arène et soin entouré d'abeilles (4)
- [ ] Taming proposé : sans le frapper, le laisser manger 10 ennemis de la peste (Plague Charger, Viruling...)

## 21. Lot du 30/11 (13) : Hydrogen

- [ ] **Hydrogen** (Cheat Sheet, ou une minute à attaquer dans le Sunken Sea en Hardmode) : bombes qui cassent les blocs
      (certaines coulent sans exploser), bulles sous 50 %, Clams en Expert ; à 0 PV il clignote rouge 3 s puis explose
      (9999 dégâts autour : fuir avec un Magic Mirror)
- [ ] Taming proposé : rester dans l'eau du Sunken Sea près de lui

## 22. Lot du 30/11 (14) : Genesis

- [ ] **Genesis** : vendre à l'Archmage les âmes de Carcinogen, Ionogen, Hydrogen, Phytogen, Pathogen et Oxygen (Cheat Sheet
      pour les âmes) → message « And on the Seventh Day... », puis les six boss arrivent l'un après l'autre ; après Oxygen,
      message de l'Elemental Ending

## 23. Lot du 30/11 (15) : Dihydrogen Monoxide

- [ ] **Dihydrogen Monoxide** (Cheat Sheet, ou 5 minutes à attaquer dans le Sunken Sea après Hydrogen) : Hydrogen en deux
      fois plus fort, énormément de bulles, n'attaque pas l'Angler, explosion finale à 19 998 (clignote rouge et bleu)

## 24. Lot du 30/11 (16) : Cumulomenace

- [ ] **Cumulomenace** (Puffy Abomination, recette du wiki, utilisée dans le ciel en Hardmode) : intro qui absorbe des
      nuages ; téléportations et balles, ruée annoncée par une ligne, spirale, ruées latérales ; à 66 % il tourne, pluie,
      nuages de pluie et nuages en orbite ; à 33 % orage, foudre bleue, rangées de marques qui éclatent ; à 0 PV phase de
      désespoir avant de mourir ; butin : Aerialite Ore
- [ ] Taming (page) : construire un tas de blocs de nuage et le laisser foncer dedans 10 fois (avant 33 %)

## 25. Lot du 30/11 (17) : Yharim Worm

- [ ] **Yharim Worm** (après le Moon Lord : clic droit avec un Worm sur la Codebreaker ou l'Altar of the Accursed) : ver de
      100 Yharim, épées, boules de feu des segments, queue qui lance des épées partout, plus rapide sous 50 %
- [ ] Taming (page) : jeter une True Tyrant's Ultisword par terre sur son chemin, la tête l'avale

## 26. Correctif du 30/11 : Taming de Polyphemalus

- [ ] **Polyphemalus** : faire 70 tours autour de lui sans le frapper (compteur « x/70 » comme l'Eye of Cthulhu ; un tour
      dans l'autre sens remet à zéro)

## 27. Lot du 30/11 (18) : The Derellect

- [ ] **The Derellect** (Mechanical Worm avec une Bloody Vein dans l'inventaire) : cerveau robotique qui cale et crachote ;
      10 drones qui le soignent et attaquent (rangées reliées, lasers, salves, ligne qui fonce) ; à mi-drones, les drones à
      0 PV foncent et explosent ; sans drones : étincelles au sol, rayon vertical, vague de lasers
- [ ] Taming (page) : 100 coups de clé à molette (Red Wrench...) sur lui

## 28. Lot du 30/11 (19) : pistolets de Tales of the Aquatic, The General

Lot du 30/11 (19) : Shattered Pistol, Aquarel Pistol, Abysscent Pistol, Lacescent Pistol, Blobfish Plushie, Incandescent Nox, Snowgrave, Wreath of Belial, Halberd of the Holidays

- [ ] Les 4 pistolets avec des Musket Balls : balle qui éclate en éventail (6 / 8 / 4 dents qui cherchent / 3-5 pierres) ;
      debuffs (Suffocation + Wet, + Frostbite, Crush Depth, Evercold) ; autres balles : tir normal
- [ ] Blobfish Plushie : traverse 2 ennemis, Stinky ; furtive : plus rapide, cotons qui tombent lentement
- [ ] Incandescent Nox : javelot (Vaporfied) ; furtive : braises au sol (Holy Flames)
- [ ] Snowgrave : sceau 3 s, fontaine 10 s qui tue les ennemis normaux d'un coup, gros dégâts aux boss ; puis 1 min d'attente
- [ ] Wreath of Belial : grossit, explose en éclats (Glacial State) ; furtive : noire, aspire les ennemis
- [ ] Halberd of the Holidays : sacs rouges (2/3) et verts qui rebondissent, nuages, grosse explosion
- [ ] **The General** (Hardmode, en décembre-février ou après Astrum Deus vaincu dans la neige) : arrive dans une maison,
      boutique (Snowgrave, Wreath of Belial, Winter Breeze, Christmas Carol...), Halberd à 1 Cosmilite Coin après DoG ;
      répliques ; se défend au halberd. Vérifier le sens du sprite (immobile, fait d'une seule image)
- [ ] Blobfish Plushie pêché dans la Sulphurous Sea

## 29. Lot du 30/11 (20) : The Forbidden Lantern

Lot du 30/11 (20) : Lantern Shard

- [ ] **The Forbidden Lantern** (Lantern Shard dans le Sunken Sea, Hardmode) : presque immobile ; rayons annoncés du haut
      de l'écran, mines qui s'arrêtent puis éclatent en prismes, Sunken Lanterns qui tirent ; s'approcher : il se
      téléporte (une fois / 20 s), sinon onde qui repousse ; Expert : phase 2 à 50 % (vue réduite à 14 blocs) ;
      Revengeance : rafales d'ondes sonores ; Death : phase 3 à 15 % (vue à 11 blocs, séismes)
- [ ] Après la première victoire : message, Shatterite Ore dans le Sunken Sea (pioche 200)
- [ ] Taming proposé : tenir une torche près de lui 60 s

## 30. Lot du 30/11 (21) : armes exo et hypnose

Lot du 30/11 (21) : Exactory Dartshooter, Planetarium, Corrupt Hypno Flute, Quadlens Staff, Vitreomance

- [ ] Exactory Dartshooter : fléchette + 10 boules de feu en courbe qui cherchent ; clic droit : fléchette forte et lente,
      pluie de boules exo du haut de l'écran
- [ ] Planetarium : lasers vers le haut qui retombent sur des ennemis (le boss en priorité), petite explosion
- [ ] Corrupt Hypno Flute : notes rouges qui rebondissent ; un ennemi tué revient en fantôme rouge qui attaque les autres 80 s
- [ ] Quadlens Staff : masse d'yeux (4 places) ; clic droit maintenu 2 s sur un ennemi : 5 yeux + feux follets
- [ ] Vitreomance : 5 yeux (foncer, traits, pétales) ; clic droit 5 s : étoile et rayons
- [ ] Shattered Carp : plus pêché avant The Forbidden Lantern

## 31. Lot du 01/12 (1) : Pandora, the Hypnotized Witch

Lot du 01/12 : Severed Eye.exe, Fina's Gun, Pandora's Chest, Skeletron Mask, Ashen Chest

- [ ] **Pandora** (Hardmode, Blood Moon : un Skeletron Mask dans un Ashen Chest renommé « Infernal_Fire.exe ») : se
      téléporte, salves de boules d'ombre et de feu qui poursuivent ; puis murs de lasers (5 vagues), éventails de lasers,
      pluie d'étoiles ; Nebula Blazes autour d'elle qui partent toutes à 10 ; phase 2 rouge et noire (étoiles en plus, se
      met sous vous et tire en visant devant) ; Revengeance : Baby Skeletron Head.exe (quasi invincible, feu, lasers)
- [ ] Butin : Corrupt Hypno Flute, Mambel-Jambo, Severed Eye.exe, Fina's Gun, Pandora's Chest (une des cinq au moins)
- [ ] Severed Eye.exe : fléau qui crache du sang en tournant ; lancé, l'œil se détache, rebondit et crache 4 s
- [ ] Fina's Gun : 3 à 5 balles parallèles, très vite, une munition ; Pandora's Chest : coffre au-dessus de vous qui crache
      des apparitions (debuffs), rarement un oiseau bleu qui soigne
- [ ] Taming proposé : jouer 30 notes d'un instrument (Harp, Bell, Ivy Guitar, Drum Set, Magical Harp) près d'elle

## 32. Lot du 01/12 (2) : Frozen Hell

- [ ] Tuer **The Wall of Bronze** dans l'Underworld : autour du point de mort (300 blocs de chaque côté), Ash → Frozen Ash,
      Hellstone → Frozen Hellstone (pioche 280), lave → fine glace ; la Brimstone Crag reste intacte ; un petit carré de
      briques de glace là où il est mort
- [ ] Dans le biome : musique « Eerie », compte comme la neige (ennemis de la neige) ; de la lave versée devient de la glace
      qui fond ; Frigidemon, Clockwork Bat, Glacial Slime, Frost Imp y apparaissent ; critters Arctic Lacewing, Snow Fly,
      Scaly Foot Snail
- [ ] **Bronze Serpent** (Frozen Hell, rare) : ver qui creuse vers vous, s'arrête et crache de la vapeur de chaque segment ;
      Expert : salves de lasers verts ; lâche Demonic Bone Ash et Cogs

## 33. Lot du 01/12 (3) : Snowman et Black Jack

Lot du 01/12 (3) : Chip, Raggedy Plush, Complimentary Mint

- [ ] **Snowman** (après The Wall of Bronze, dans le Frozen Hell ; Cheat Sheet pour le faire venir) : bouton « Black Jack »
      qui ouvre la table du wiki ; miser des Chips, Hit / Stand ; 22 gagne, égalité au Snowman ; gagner rend le double et,
      la première fois, il demande une maison (il peut alors s'installer et sa boutique s'ouvre)
- [ ] Boutique (Chips) : Chip 10 or, Delicious Meat, Gold Ring 60, Treasure Magnet, Lucky Coin, Discount Card, Hailstorm ;
      Raggedy Plush avec le Bandit ; Complimentary Mint après 50 défaites (Somewhat Fulfilled) ; Midas' Handshake après 50
      victoires ; répliques de la page ; se défend à la mitraillette

## 34. Lot du 01/12 (4) : XP-00 Hypnos

Lot du 01/12 (4) : Aergian Technistaff, Holographic Chessboard

- [ ] **XP-00 Hypnos** (Codebreaker avec la Cooling Cell et une Bloody Vein dans l'emplacement des Power Cells, puis clic
      droit) : cerveau sous le joueur, 12 neurones reliés à 4 Plugs ; protégé tant qu'un Plug vit ; éventail, mur qui
      balaie, ruées avec neurones en cercle, neurones qui foncent ; Expert : Tesla Sphere qui suit, fils qui éclatent ;
      phase 2 : neurones reliés par l'électricité, anneaux, ruée dans un cercle électrique, mur qui traverse ;
      Revengeance : Berserk à 25 % puis rage
- [ ] Taming (page) : Holographic Chessboard près de lui → problèmes de mat en deux
- [ ] Aergian Technistaff : neurones autour de vous qui tirent ; clic droit maintenu 5 s : ils tournent vite et se relient,
      relâché : l'anneau fonce sur les ennemis

## 35. Lot du 01/12 (5) : Purgatory Arbiter, Umbrus

Lot du 01/12 (5) : Genesis

- [ ] **Umbrus** (après la Boss Rush : utiliser Genesis 3 s ; ou Cheat Sheet) : tombe du ciel, anneaux d'épines sur vous ;
      téléportations avec explosions, chute avec épines, ruée et comètes en vague, failles qui tirent ; invincible le temps
      de battre 3 Chaos Constructs ; plus tard deux attaques à la fois ; phase 2 (voile sombre) : ruées, éventail d'épines,
      pluie de comètes, mains aux bords de l'écran, tour avec fragments ; Construct invincible ; Nox Ray sous 10 % ;
      sortir de la zone (bord violet) l'enrage
- [ ] Butin : Umbren Sprayer, Eldritch Pie Recipe, Entropic Frond, Entropic Bar, Chaotic Grapes (Revengeance)

## 36. Lot du 01/12 (6) : armes (Épilogue, Chilled Soda Blade)

Lot du 01/12 (6) : Star Flare, Helios Partisan, Deicide, Chilled Soda Blade

- [ ] Star Flare : yoyo qui lâche des têtes célestes qui cherchent à travers les murs (énormes dégâts, toujours critiques)
- [ ] Helios Partisan : coup, coup (diapasons qui cherchent), estoc qui tire un rayon solaire ; Irradiated tant qu'on la tient
- [ ] Deicide : poings de plus en plus rapides, poings sacrilèges après 10 s, couronne après 30 s, on rougit, fumée à 50 s,
      mort à 60 s ; s'arrêter 1 s remet tout à zéro ; activer la Rage tire une balle .22 Hornet
- [ ] Chilled Soda Blade : clic droit = ruée vers le curseur puis coup ; en Revengeance, l'Adrénaline monte en la tenant ;
      la touche d'Adrenaline Mode lance une grande vague et donne After-School Sparring (arme plus grande, coup circulaire)

## 37. Lot du 01/12 (7) : Starborn Princess

Lot du 01/12 (7) : Divine Core, Deimos Plushie

- [ ] **Starborn Princess** (après Providence, maison libre) : boutique de la page ; bouton « Transmogrify » : liste des
      transmogrifications, en lancer une (les objets disparaissent), attendre le temps réel puis « Collect » ; les objets
      principaux brillent dans l'inventaire ; répliques ; se défend avec des lances sacrées ; après Umbrus, la tuer lâche
      la Star Flare
- [ ] Deimos Plushie se pose (3 × 3) ; Divine Core dans la recette du Profaned Soul Crystal

## 38. Lot du 01/12 (8) : objets qui bloquaient des recettes

Lot du 01/12 (8) : Plague Station, Regeterrence, Deck of Souls, Skyalcon Spallation

- [ ] Plague Station : trône volant rapide dans toutes les directions ; Maj gauche plus vite, Maj droite (touche de Calamity)
      plus lentement ; traverse l'eau et les toiles
- [ ] Regeterrence (Revengeance) : 4 points rouges au-dessus de la tête ; un coup reçu est divisé par deux et lâche des boules
      de feu ; X écrase une cartouche (boules plus fortes, furtivité) ; 20 s pour réparer
- [ ] Deck of Souls : talismans qui se collent (3 par ennemi) et lâchent des âmes ; furtive : âmes sur le trajet
- [ ] Skyalcon Spallation : drone qui tire des lasers (Miracle Blight)

## 39. Lot du 01/12 (9) : Exodygen

Lot du 01/12 (9) : Eschaton, Neutron Star

- [ ] **Exodygen** (Eschaton après la Boss Rush) : 5 phases (75 %, 50 % avec l'Omega Sighter à tuer, 25 %) : beams, ruées,
      croix de tourelles, rayons, Gauss Nukes, étoile géante, beams qui se referment, bulle (en sortir inflige Exo
      Annihilate), épées, Neutron Stars, Singularity ; vol infini pendant le combat
- [ ] Neutron Star : clic droit change d'attaque (nom affiché) : orbe qui explose, rayon tenu (Exo Slashes), orbe boomerang
      (petits orbes), rayons qui tournent, orbe qui tire des rayons vers le curseur

## 40. Lot du 01/12 (10) : Sloome

Lot du 01/12 (10) : Sloome Totem

- [ ] Tuer Exodygen : le Sloome (Bloop) apparaît là où il est mort ; boutique (Coldheart Icicle, Elusive Feather, Sloome
      Totem, Shadowspec Bar, Miracle Matter) ; répliques selon le lieu ; se défend avec des boules de slime
- [ ] Sloome Totem en apparence : le joueur prend l'apparence du Sloome

## 41. Lot du 01/12 (11) : coverings

Lot du 01/12 (11) : Determination Breaker, Brain of the Legendary, Jewel Core, Void Artifact, Butcher's Glove

- [ ] Determination Breaker : plus d'invincibilité après un coup ; la lave tue
- [ ] Brain of the Legendary : stats + petits démons de sang qui attaquent (un par place de sbire)
- [ ] Jewel Core : Evercold de temps en temps ; Void Artifact : vie doublée, Void Man qui tire des orbes (Envoidment), les
      Granite / Sand / Cosmic Elementals ne vous blessent plus
- [ ] Butcher's Glove (Revengeance) : la mêlée fait saigner jusqu'à une explosion de sang ; Q (maintenir puis relâcher) lance la
      machette qui vous tire vers le bloc, ou vous lance à travers l'ennemi (grosse explosion) ; Weak Hands au retour

## 42. Lot du 01/12 (12) : outils historiques

Lot du 01/12 (12) : Armageddon, Iron Heart, Daylight, Moonlight, Defiled Feather, Charger Test Item

- [ ] Armageddon : message, puis tout coup pendant un boss tue ; premier boss vaincu dans ce mode : 5 sacs en plus ; clic
      droit : coupe / remet les esquives
- [ ] Iron Heart (Expert) : plus de régénération, potions de soin refusées, chaque coup fait au moins 40 + 10 % de la vie max
- [ ] Daylight la nuit → jour ; Moonlight le jour → nuit (pas pendant un boss)
- [ ] Defiled Feather en favori : les ailes ne marchent plus ; Charger Test Item : recharge les armes de Draedon

## 43. Lot du 01/12 (13) : armes retirées portées

Lot du 01/12 (13) : Aeries, Skullmasher, Ancient Crusher, Crimsaber, Heart Rapier, Demonic Pitchfork, Shroomerang

- [ ] Aeries : avec des Musket Balls, balles bleues qui volent de la vie ; Skullmasher : 4 balles qui en appellent d'autres
      (Marked) ; Ancient Crusher : pointes fossiles sous l'ennemi touché ; Crimsaber : Ichor et jets d'ichor du ciel vers le
      curseur ; Heart Rapier : lance qui soigne de 5 PV par coup ; Demonic Pitchfork : fourche qui traverse 2 ennemis ;
      Shroomerang : boomerang lent ; furtif : spores et Mushy

## 44. Lot du 01/12 (14) : portages

Lot du 01/12 (14) : Frigid Bar, Frostspark Bullet, Reaver Helmet, Reaver Mask, Reaver Scale Mail, Reaver Cuisses

- [ ] Frigid Bar (Cryogen, The General) se pose ; Frostspark Bullet : gèle, brûle, petite explosion électrique
- [ ] Reaver Helmet + Scale Mail + Cuisses : orbe au-dessus de la tête qui lâche des spores près des ennemis ; Reaver Mask :
      les sorts lâchent des spores sur un ennemi touché

## 45. Lot du 01/12 (15) : murs de Donjon dangereux, Drunk Princess

Lot du 01/12 (15) : Blue Brick Wall Unsafe, Green Slab Wall Unsafe, Pink Tiled Wall Unsafe, Fluorescent Vodka

- [ ] Le Clothier vend les 9 murs « Unsafe » à 10 pièces de cuivre ; posés, ils laissent apparaître les ennemis du Donjon
      (les casser rend le mur normal)
- [ ] Drunk Princess (Cirrus) : arrive en Hardmode quand on porte de la Fluorescent Vodka, puis revient toujours ; boutique
      (alcools selon les boss vaincus, Love Potion si l'Angler ou la Princess sont là, Lifeforce à 8 or après Moon Lord) ;
      bouton « Death Count » ; se défend avec un rayon cyan et rose qui tire de petits éclairs ; pendant une Blood Moon,
      une réplique sur quatre gifle le joueur (moitié de ses PV)

## 46. Lot du 01/12 (16) : Discordian Sigil

Lot du 01/12 (16) : Discordian Sigil, Permafrost's Concoction, Fluorescent Vodka

- [ ] Alicorn : très rapide au sol, vole environ 8 s, pas de double saut ; Bas + Saut en l'air = planer ; à pleine vitesse
      au sol, touche les ennemis pour environ 800 dégâts ; immobile 20 s : piétine sur place
- [ ] Monter fait disparaître la Drunk Princess, descendre la fait réapparaître près du joueur
- [ ] The Devourer of Gods lâche le sigil si on a le Permafrost's Concoction équipé ou qu'on est sous Fluorescent Vodka

## 47. Lot du 01/12 (17) : Flah

Lot du 01/12 (17) : Flah Seeds, Flahr, Flahium Bar, Brimstone Slag, Clay Pot, Staff of Regrowth

- [ ] Flah Seeds se plantent sur la Brimstone Slag, dans un Clay Pot ou une Planter Box ; pousse → tige → fleur
- [ ] Pendant une Blood Moon ou une éclipse, la fleur brûle (flammes, lueur rouge) et donne 1 Flah + 1 à 3 graines
- [ ] Après Calamitas et Plantera, des Flah poussent seules sur la Brimstone Slag du Brimstone Crag
- [ ] Le Flahr donne aussi 5 à 15 Flah Seeds
- [ ] Une Flahium Bar affiche les minutes restantes et devient du Decayed Flahium au bout de 72 minutes (Shimmer : Alloy Bar)

## 48. Lot du 01/12 (18) : Particle Accelerator, The King's Gambit

Lot du 01/12 (18) : Particle Accelerator, The King's Gambit, Draedon's Forge

- [ ] Particle Accelerator : se pose (3 × 2, animé, lumineux), sert d'enclume et de forge de Hardmode
- [ ] The King's Gambit : yoyo sans limite de durée, lâche des boules de slime près des ennemis (Slimed) ; King Slime le lâche

## 49. Lot du 03/12 (19) : The Inflator's Controller

Lot du 03/12 (19) : The Inflator's Controller

- [ ] Tenue : Bloonarius flotte au-dessus du joueur (buff « Bloonarius' presence ») ; maintenir le clic : il grossit et
      tremble au bout de 5 s ; relâcher : il crache les bloons vers le curseur
- [ ] À pleine vie surtout des MOAB (bleus) et céramiques (marron) ; à basse vie, ZOMG (verts, nuages de peste), BFB
      (rouges, à tête chercheuse), BAD (violets, éclats) ; chaque bloon se divise en touchant un ennemi
- [ ] DDT (gris) : la cible prend +45 dégâts des sbires pendant 5 s
- [ ] The Plaguebringer Goliath lâche l'arme (25 % / 33 %)

## 50. Lot du 03/12 (20) : Wrath of the Machines

Lot du 03/12 (20) : Wrath of the Machines, Oil Bottle, Silver Heart, Nameless Rat, Eternal Pillow

- [ ] Fabriqué au Draedon's Forge ; porté : Cyn, Eleanor, Ash, Xun'Bakyr et 2 Mini Necrons, buff Entourage of Extinction
- [ ] Les ennemis faibles proches se changent en Solver Bioforms (bonds puis singularité qui aspire) ; Shadow Remnants
      violets à tête chercheuse ; Mini Necrons qui tirent (Irradiated)
- [ ] Contre un boss : Arc Snare qui le retient 5 s et électrocute les ennemis autour
- [ ] Impossible de porter en même temps le Heart of the Elements

## 51. Objets cités sans page : Calamity++ seulement (03/12)

Lot du 03/12 (21) : Death Candle, Demon Potion, Water Candle

- [ ] Calamity++ : Death Candle (Water Candle + Demon Potion à la Demon Altar), bougie rouge ; posée sur une table, près
      d'elle : buff « Death Candle », beaucoup plus d'ennemis (comme la Demon Potion)
- [ ] Full Fandom : la Death Candle n'a pas de recette

## 52. Lot du 03/12 (22) : parchemins

Lot du 03/12 (22) : Scroll Press, Blank Scroll, Aeroscript, Sticky Parchment, Scroll of Night, Scroll of Light, Abzu, Elysian Scrawl, The Voidlands, Edda, Sickly Parchment, Scroll of Rebirth, Emperor

- [ ] Utiliser un parchemin l'active (icône à gauche de la vie), le réutiliser le coupe ; deux au plus (le 3e remplace le
      plus ancien) ; à deux, effets positifs plus faibles et négatifs plus forts
- [ ] Aeroscript (saut, chute, Warped), Sticky Parchment (glisse, Slimed, -7 défense), Sickly Parchment (arrêt et départ
      immédiats, -35 % défense)
- [ ] Touche Scroll Ability (Z) : Scroll of Night (+50 % dégâts 10 s, Vaporfied), Scroll of Light (+65 défense 10 s,
      Dazed), The Voidlands (ruée invulnérable), Edda (portail puis téléportation, boules de feu, Chaos State)
- [ ] Elysian Scrawl : en courant, on accélère sans fin jusqu'à un mur ; très vite : Holy Inferno
- [ ] Abzu : grande lumière, souffle qui baisse beaucoup moins dans l'Abyss ; un coup l'éteint 25 s
- [ ] Scroll of Rebirth : un coup mortel laisse à 150 PV (une fois toutes les 2 min)

## 53. Lot du 03/12 (23) : Gift of the Red

Lot du 03/12 (23) : Gift of the Red, Drained Catarachedrae, Worm Meal, Dread Bone

- [ ] Revengeance : avec des sbires, ennemis Confused/Slow, beaucoup de critiques ; un sbire explose en 2-3 vers (rouges
      et jaunes) qui rampent, s'accrochent et mordent (Hemophilia, Ichor), puis il revient
- [ ] Clic gauche sur un ennemi : petits dégâts, les sbires l'attaquent
- [ ] Hors Revengeance : aucun effet

## 54. Lot du 03/12 (24) : Aegis Core

Lot du 03/12 (24) : Aegis Core, Asgardian Aegis, Mobilite Core, Jewel Core, Statis' Void Sash

- [ ] +34 défense (+40 de plus dans l'eau), +50 PV, grimpe aux murs, saut maintenu, pas de recul, immunités (On Fire!,
      Frostburn, Brimstone Flames...)
- [ ] Double appui gauche/droite : longue ruée qui blesse (400) et laisse des faux bleues (Reactive Flames, Evercold)
- [ ] Une esquive toutes les 40 s ; touche V : Abysscent Guard (plus de dégâts et de défense, plus lent)

## 55. Lot du 03/12 (25) : debuffs

Lot du 03/12 (25) : Fandom Test Vial

- [ ] Avec la Fandom Test Vial : Defiled One (plus d'ailes, seulement un double saut nuage), Flight Curse (plus de vol),
      Eradication (-120 PV/s), Omnislime (4 debuffs), Punishment (PV max qui baissent, lent, sans vol ; PV max qui
      remontent après)

## 56. Lot du 03/12 (26) : armes

Lot du 03/12 (26) : Li'l Mine, Bundle o' Bones, Pine's Penetrator

- [ ] Li'l Mine : la mine tombe, s'arme au bout de 2 s (son, éclair rouge) et explose sous un ennemi (Plague) ; frappe
      furtive : 3 mines, éclair rose, explosion bien plus forte
- [ ] Bundle o' Bones : grappe qui rebondit 3 fois puis laisse des os au sol ; frappe furtive : un os vers l'ennemi à
      chaque rebond ; dans les Shadow Chests (nouveau monde)
- [ ] Pine's Penetrator : chez The General, tire des ornements comme la Christmas Tree Sword

## 57. Lot du 03/12 (27) : meubles

Lot du 03/12 (27) : Condenser, Plague Torch, Astral Effigy, Hallow Effigy, Plague Cell Canister, Torch

- [ ] Condenser (8 barres de fer, 5 verre, 1 bouteille à l'enclume) : se pose, sert de station (Condensed Acid...)
- [ ] Plague Torch : lumière vert citron, étincelles vertes, tenue ou posée (au mur aussi)
- [ ] Hallow Effigy posée : gros bonus mais Chaos State ; Astral Effigy : gravité normale dans l'espace

## 58. Lot du 03/12 (28) : The Verboten One

Lot du 03/12 (28) : The Verboten One

- [ ] Revengeance : porté, il donne les effets de tous ses ingrédients (sbires de Zenith Arcanum, bouclier de l'Asgardian
      Aegis, Calamity...) ; impossible avec l'Aegis Core

## 59. Lot du 03/12 (29) : Agent

Lot du 03/12 (29) : Draedon's Remote

- [ ] Avec un Codebreaker équipé du Long Ranged Sensor Array : certaines nuits à 20 h, message et l'Agent apparaît à côté
      (Hero's Mod pour le faire venir) ; « Receive Items » donne le meilleur harpon + parfois un autre objet, une fois ;
      il part à 2 h ; il lance des javelots sur les ennemis

## 60. Lot du 03/12 (30) : Rampart of Deicide

Lot du 03/12 (30) : Rampart of Deicide, Rampart of Deities, Deicide, Catarachedrae, Bloodred Reactive Core

- [ ] Revengeance : deux auras rouges autour du curseur ; un démon au-dessus du curseur frappe (chair) ou agrippe (sang)
      les ennemis dans les auras, en alternance toutes les 4 s
- [ ] Touché : petits démons de sang qui tirent des boules de feu ; clic : explosion de sang (Hemophilia)
- [ ] Rage et Adrenaline se remplissent bien plus lentement

## 61. Lot du 03/12 (31) : Quantum Flahium Militia Device

Lot du 03/12 (31) : Quantum Flahium Militia Device

- [ ] +6 sbires, +3 tourelles, fouets plus longs et plus rapides, sbires qui infligent Flahmes, effets du Phantomic Soul
      Artifact et de la Nucleogenesis

## 62. Lot du 03/12 (32) : Aquatic Shardstone

Lot du 03/12 (32) : Aquatic Shardstone

- [ ] Arme à distance : l'ennemi touché fume (ombre) ; il meurt ou on arrête 1 s : une ombre en sort et le charge ; touché :
      une grande ombre reste à côté et tire des lasers violets

## 63. Lot du 03/12 (33) : Ceasing Void

Lot du 03/12 (33) : Kos Fragment

- [ ] Kos Fragment dans le Donjon : le Ceasing Void (roue sombre) roule vers vous de plus en plus vite, percute les murs,
      saute ; contact = Distorted ; énorme réduction des dégâts
- [ ] Taming : le laisser percuter 20 murs à pleine vitesse

## 64. Lot du 03/12 (34) : Sigmund

Lot du 03/12 (34) : Kos Fragment

- [ ] Kos Fragment dans l'Underworld : Sigmund (silhouette encapuchonnée) marche vers vous et saute ; contact = Whispering
      Death ; lâche du Nether
- [ ] Taming : rester près de lui 90 s sans le frapper

## 65. Lot du 03/12 (35) : The Magnificent Lightning Avian

Lot du 03/12 (35) : Exotic Pheromones

- [ ] Le Dragonfolly s'appelle maintenant « The Magnificent Lightning Avian » (barre de vie, message d'arrivée) ; son
      masque, son trophée et sa relique gardent « Dragonfolly »

## 66. Lot du 03/12 (36) : Devil of Vehemence

Lot du 03/12 (36) : Vehement Prayer, Altar of the Accursed, Love Potion

- [ ] Vehement Prayer près d'un Altar of the Accursed dans l'Underworld : le boss arrive avec ses lanternes ; plus
      d'ailes ni de monture ; sortir de l'Underworld tue
- [ ] À 90 % puis 30 % : rouge et invulnérable, il faut éteindre les lanternes (30 % : diablotins en plus) ; dès 60 % :
      éclairs ; 15 % : il attire ; 1 % : il fonce 15 s puis explose (butin)
- [ ] Taming : lui lancer 5 Love Potions

## 67. Lot du 03/12 (37) : Winter Soldier armor

Lot du 03/12 (37) : Winter Soldier's Visage, Winter Soldier's Chestplate, Winter Soldier's Leggings

- [ ] The General les vend après la Moon Lord (1, 2 et 1 platine) ; image provisoire de la Snow Ruffian
- [ ] Ensemble : 130 défense, +46 % de dégâts, +38 % de critique, +20 % de réduction des dégâts, +2 serviteurs,
      +12 % de vitesse ; un serviteur garde ses dégâts quand on tient une arme d'une autre classe
- [ ] Armor Set Bonus (Y) : cinq clones translucides qui portent notre équipement et tiennent notre arme ; ils tirent
      son projectile (ou foncent au contact avec une arme de mêlée), s'écartent des ennemis, ont 20 PV (chiffres de
      dégâts) ; quand le dernier meurt, 1 min de recharge

## 68. Lot du 03/12 (38) : Conclave Crossfire

Lot du 03/12 (38) : Conclave Crossfire, Tactical Shotgun, Vortex Fragment

- [ ] Recette : Tactical Shotgun + 7 Vortex Fragments à l'Ancient Manipulator
- [ ] Tir : 4 plombs de l'arme + 4 plombs qui tombent du ciel vers le curseur (arrêtés par les blocs) ; consomme environ
      une balle sur deux

## 69. Lot du 03/12 (39) : Cyber Armor

Lot du 03/12 (39) : Cyber Head, Cyber Booster, Cyber Skates, Minecart Track

- [ ] Recettes au Mythril Anvil (Mysterious Circuitry, Dubious Plating, Cobalt Bar) ; rendu porté provisoire Wulfrum
- [ ] Skates : on court jusqu'à 40 mph (Stopwatch) et on glisse sur les murs ; Booster : double tape = dash
- [ ] Head : en tombant sur un rail, on glisse dessus à 55 mph sans pouvoir s'arrêter ni tourner ; Bas pour en sortir
- [ ] Ensemble : tenir la direction pendant un dash = boost à 70 mph (jauge bleue sous le joueur), l'autre direction
      tourne lentement ; Armor Set Bonus en l'air ou sur un rail = vrille, +5 % de critique (25 % au plus) qui retombe
      à 0 en touchant le sol

## 70. Lot du 03/12 (40) : Forgotten Chest

Lot du 03/12 (40) : Sea-Imbued Key, Forgotten Chest

- [ ] Monde existant : au chargement, un Forgotten Chest fermé apparaît au centre du Sunken Sea, sous un gros amas de
      Sea Prism (Spelunker / carte : « Locked Forgotten Chest »)
- [ ] Clic droit avec la Sea-Imbued Key : il s'ouvre et la clé disparaît ; dedans : Chilled Soda Blade, Sea Prism, or et
      des potions/objets au hasard
- [ ] Recette de la clé à l'Eutrophic Shelf ; le coffre se pose et s'utilise comme un coffre normal

## 71. Lot du 03/12 (41) : Town Slimes et Strange Meteorite

Lot du 03/12 (41) : Shuriken, Abyssal Crate, Stiriatic Bar

- [ ] Strange Meteorite : la nuit dans l'Astral Infection (Hardmode), il en tombe un de temps en temps (~5 min) qui tue les
      ennemis touchés ; posé, il flotte un peu et brille ; le casser libère l'**Astro Slime**
- [ ] **Ninja Slime** : un Shuriken lancé sur un Blight Slime le transforme ; **Cataraslime** : 1 slime tué sur 20 pendant
      une Blood Moon en Revengeance ; **Toxic Slime** : ouvrir une Abyssal Crate dans le Sulphurous Sea après l'Aquatic
      Scourge ; **Stiriatic Slime** : jeter (Q) une Stiriatic Bar sur un Stiriatic Walkie ; **Threatening Slime** : un
      slime de ville qui subit Eradication (pas d'arme pour l'instant : Fandom Test Vial ne vise que les ennemis)
- [ ] Une fois débloqués : ils emménagent comme les slimes de ville (carte, caresses), noms et répliques de la page ; ils
      sautillent (une seule image sur le wiki)

## 72. Lot du 03/12 (42) : Mega Flocko et Green Phantom

`/wikispawn Mega Flocko, Green Phantom, Gilded Spirit` (pour la naissance du Green Phantom : la vraie condition).

- [ ] **Mega Flocko** (Frost Moon, neige) : énorme flocon qui erre lentement et lance 3 éclats de glace quand il voit le
      joueur ; 800 PV (1600 en Expert), 1 de défense ; immunisé à Frozen, Frostburn, Kami Flu ; butin : Snowball
- [ ] **Green Phantom** (Donjon, après Polterghast) : un Phantom Spirit tué a 0,25 % de chances (1 % en Expert) de
      faire naître un Gilded Spirit ; tuer ce Gilded Spirit-là fait apparaître le Green Phantom, fantôme vert qui erre et lance des âmes
      perdues ; 1200 PV, 23 de défense ; butin : os, crânes, Carton of Milk (500-700)

## 73. Lot du 03/12 (43) : Divine Hunters Staff, Rusty Flamethrower

Lot du 03/12 (43) : Divine Hunters Staff, Rusty Flamethrower, Piggy, Baby Flak Crab

- [ ] **Divine Hunters Staff** : invoque mini-Artemis (orange) et mini-Apollo (vert), 6 places ; réutiliser remplace la
      paire ; Artemis tire des lasers orange rapides, Apollo des boules de plasma qui explosent ; lâché par Apollo si les
      jumeaux meurent en dernier contre les Exo Mechs
- [ ] **Rusty Flamethrower** : flammes (On Fire! 1 s), use la charge de Calamity ; jauge de chaleur sous le joueur ;
      ~5 s de tir continu → surchauffe : 150 dégâts, inutilisable 15 s (fumée) ; recette : Mythril Anvil
- [ ] **Supreme Barrier** (`/wikigive Supreme Barrier`) : en Calamity++, refus de l'équiper sauf à 13:12 (ligne
      d'infobulle verte à ce moment) ; équipé : dash de l'Asgardian Aegis, 30 défense, immunités, étoiles quand on est
      touché ; recette au Draedon's Forge ; en Full Fandom : jamais équipable, pas de recette
- [ ] **Piggy** et **Baby Flak Crab** : ce sont les créatures de Calamity (plus de doublon « matériau » du mod)

## 74. Lot du 03/12 (44) : Catfish, Godslayerling, Blank Stare, Greedy Chest

Lot du 03/12 (44) : Blank Stare, Greedy Chest, Wire Cutter

`/wikispawn Catfish (enemy), Godslayerling` (le Catfish dans l'eau pour bien le voir nager)

- [ ] **Blank Stare** en vanité : tête chauve sans yeux ni cheveux, à la couleur de peau du personnage (marche, saut)
- [ ] **Greedy Chest** : clic droit sur un coffre (il se referme, l'objet est consommé) ; le rouvrir avec des pièces :
      un mimic doré surgit, « The Greedy Mimic took … », 25 % des pièces sont dans le coffre et il se referme ; Wire
      Cutter sur le coffre : piège enlevé, Greedy Chest rendue ; le Snowman la vend
- [ ] **Catfish** (eau de la Sulphurous Sea) : nage tranquille, fonce quand on approche ou qu'on le frappe, Irradiated
- [ ] **Godslayerling** (ciel, après la Moon Lord, rare) : vole au hasard ; tuée, un orbe violet grossit 3 s puis crache
      une pluie de boules de feu dans toutes les directions

## 75. Lot du 03/12 (45) : Dragon, Giant Skeleton, Dogscule

Lot du 03/12 (45) : Dogscule

`/wikispawn Dragon, Giant Skeleton` puis, en Hardmode sous la surface, `/wikievent giant skeletons`

- [ ] **Dragon** (surface, avant le Hardmode) : avance vers le joueur à travers les blocs ; lâche des Auric Souls
- [ ] **Giant Skeleton** : vole lentement vers le joueur à travers les blocs ; os et cuir. **Événement** : message violet
      « A terrible chill runs up your spine! », puis elles déferlent sous la surface pendant 2 à 5 min
- [ ] **Dogscule** : s'utilise, ne fait rien

## 76. Lot du 03/12 (46) : The Turtle et Arc

Lot du 03/12 (46) : Spectre Mask, Spectre Robe, Spectre Pants

`/wikispawn The Turtle, Arc` (ou leurs conditions : Wall of Bronze + armure Spectre ; Polterghast + Town Cat)

- [ ] **The Turtle** (Mikey) : boutique Rocket Launcher, Iron Pickaxe, Diamond Robe, Rocket I, Artisan Loaf aux prix de
      la page ; répliques « Scary! » / « Ah! Why me? Stop!. » en armure Spectre ; tire des roquettes sur les ennemis
- [ ] **Arc** (Polter) : boutique (Ectoplasm, Phantoplasm, Ruinous Soul, Shadow Key, armes du Donjon... ; Keelhaul après
      DoG) ; lance des âmes bleues qui donnent Nightwither

## 77. Lot du 03/12 (47) : Voidseer Mole

Lot du 03/12 (47) : Pwnagehammer, Copper Hammer

`/wikispawn Voidseer Mole`

- [ ] Clic droit : répliques de la page (« Whack-hoo! ... ») ; épées, arcs, magie ne la touchent pas, un marteau oui ;
      tuée, elle ne revient plus dans ce monde (le Void Biscuit attend ta réponse A/B)

## 78. Lot du 03/12 (48) : Unstable Calamity

Lot du 03/12 (48) : Awakening, Ogscule

`/wikispawn Unstable Calamity` (après la Moon Lord, clic droit sur l'Awakening fait de même ; il n'est pas consommé)

- [ ] Gribouillis noir au symbole rouge, invincible (44 PV), répliques rouges en code (0 s, 45 s, 90 s) ; tout ce qui
      touche tue, même en mode dieu (Journey) et pendant les frames d'invincibilité. Phase 1 (immobile) : Singularity
      au-dessus de vous (demi-cercle de lasers rouges), 3 salves de 8 lasers noirs, cercle de 16 lasers rouges. 1:30
      (musique change) : 5 téléportations + ruées, 5 Darkscules qui vous suivent 5 s puis explosent en croix, 3 x 3
      Singularities. 2:45 : il se place au-dessus de vous, cercle de lasers noirs fixes, 8 rayons géants qui tournent 10 s.
      3:00 : « Thank...you. », Calamitea x3 ; l'Awakening ne l'appelle plus. Tous morts : il repart avec le message de
      Boss Checklist. Taming : tenir l'Ogscule près de lui (« Lv wkdw... ph? »), 30 s cumulées

## 79. Lot du 03/12 (49) : Ogswarm et Darkscule

`/wikievent ogswarm` (en surface, de jour)

- [ ] « The Gogscules are in full bloom! » ; en surface, seulement des Burrowers (Ogsculian, Nightmare, Bloody) et des
      Darkscules, en masse ; Heavenly Ogsculite rare après Providence. Le Darkscule flotte vers vous (Meteor Head) et, à
      4 blocs, explose en 8 lasers noirs bordés de rouge ; tué de loin, rien. Au crépuscule : « The Gogscules have
      wilted. ». Sans la commande : après une Blood Moon, 1 chance sur 3 à l'aube (puis 1 sur 30)

## 80. Lot du 03/12 (50) : Burrowers de l'Ogswarm

`/wikispawn Ogsculian Burrower, Nightmare Burrower, Bloody Burrower`

- [ ] Ogsculian : hors Ogswarm, un trou au sol (intouchable) qui sort à 15 blocs ; toutes les 5 s, rayon rouge vers le
      haut qui traverse les blocs et tourne à l'opposé de vous (Vulnerability Hex 2 s) ; pendant `/wikievent ogswarm`,
      sorti d'emblée. Nightmare : creuse vers vous avec un bruit de ver, retombe en l'air en crachant des Vile Spits
      (Weak). Bloody : flotte lentement, se téléporte toutes les 3 à 5 s, lasers lents. Pendant l'Ogswarm : Nightmare
      dans un monde Corruption, Bloody dans un monde Crimson

## 81. Lot du 03/12 (51) : The Calamity, Calamitous Certificates

Lot du 03/12 (51) : Awakening, Calamitous Certificate EX

`/wikispawn The Calamity` (ou clic droit sur l'Awakening avant la Moon Lord, ou après l'Unstable Calamity)

- [ ] Grande silhouette noire à l'œil rouge, immobile, intouchable, sans dégâts de contact ; répliques (0, 25, 45, 60 s).
      Phase 1 : 2 Dark Veins autour de vous tirent 5 lasers rouges en éventail. 45 s : traits rouges d'alerte puis lasers
      noirs rapides, lasers rouges de l'œil, Darkscules qui flottent puis explosent (en 8 si vous approchez à 5 blocs) ;
      tout laser tue, même en mode dieu. 1:30 : « You have passed the test. Well done. », Calamitous Certificate
      (infobulle à votre nom ; clic droit : « Calamitous Certificate.png » dans Documents, puis « You were already mailed
      a certificate »). Taming : tenir l'Ogscule près d'elle 30 s (« Is that... me? »). Le Certificate EX (butin de
      l'Unstable Calamity) la rappelle, sans être consommé

## 82. Lot du 03/12 (52) : Sanguine Shimmer, Flower of Happiness, Deadflower

Lot du 03/12 (52) : Catarachedrae, Sunflower, Fallen Star 5, Iron Broadsword, Gel 10

- [ ] Flower of Happiness à la main (Sunflower + 5 Fallen Stars) : +5 % PV max, Happy! permanent. Catarachedrae dans le
      Shimmer : elle devient Drained et « The shimmer is tainted with blood... » (gouttes de sang au-dessus du Shimmer).
      Pendant 10 min : Flower of Happiness → Deadflower, Drained → fin et Catarachedrae, une autre Catarachedrae →
      Sanguined Catarachedrae, Iron Broadsword (blanc) → 1 Blood Orb, 10 Gels → 10 Blood Orbs ; blocs et pièces ne
      changent pas. Deadflower : +5 % de dégâts, Happy!, une goutte de sang par coup qui revient sur l'ennemi ; pas de
      La Ruga avec. Deadflower dans le Shimmer normal → Flower of Happiness

## 83. Lot du 03/12 (53) : Coco's Feather, Ha-pu Fruit

Lot du 03/12 (53) : Electrolyte Gel Pack, Infernal Blood

- [ ] En Revengeance, chacun dans le Shimmer : Electrolyte Gel Pack → Coco's Feather (Adrenaline 5,5 s au lieu de 5),
      Infernal Blood → Ha-pu Fruit (Rage +40 % au lieu de +35 %, voir le Stat Meter) ; une seule fois chacun

## 84. Lot du 03/12 (54) : Profusion, the Viral God

Lot du 03/12 (54) : Oddest Mushroom, Glowing Mushroom 50

`/wikispawn Profusion, the Viral God` (ou l'Oddest Mushroom dans un biome de champignons lumineux, à toute heure, sans
être consommé)

- [ ] Gros champignon violet, pas de dégâts de contact hors charges ; écran « trippy », temps de vol divisé par deux, plus
      de monture. Phase 1 : salves de champignons verts (Plague), arbre-champignon qui s'écrase en piliers épineux qui
      tirent, stalactites qui éclatent en spores, rayon rouge qui vous suit et laisse des champignons rouges, 2 charges
      annoncées (3 en Expert, qui brisent la défense). À 50 % (65 % en Revengeance) : plateformes en champignons, sol
      couvert de pics (dégâts si l'on reste au sol), plus de vol ; fleur qui tire des graines en cercle (Nightwither),
      volée de 4 bombes-champignons qui suivent ; en Revengeance, second rayon, roue qui rebondit 8 fois et nuke au-dessus
      d'une plateforme (seule cette plateforme protège). Plateformes retirées à la fin. Butin : 4999-9999 Mushrooms,
      5-15 Supreme Healing Potions. Taming : poser des Glowing Mushrooms au sol près de lui, il les absorbe (50)

## 85. Lot du 03/12 (55) : Steam Geyser

Aucun objet : aller sur une plage du Sulphurous Sea, près d'un Steam Geyser (petit évent brun).

- [ ] Le geyser ne fume plus tout seul ; dès que vous êtes juste au-dessus (jusqu'à 20 blocs), il crache de la vapeur qui
      vous propulse vers le haut, fait 30 dégâts (48 en Expert) et inflige Poisoned 2 s. Rien pendant un combat de boss

## 86. Lot du 03/12 (56) : Mirage Mallah

Lot du 03/12 (56) : Canopic Jar, Clay Pot, Forbidden Fragment 10, Ectoplasm 5, Lihzahrd Power Cell

`/wikispawn Mirage Mallah` (ou, en Calamity++, le Canopic Jar dans le désert : fabriqué à l'enclume de Mythril, pas
consommé ; absent en Full Fandom)

- [ ] « Twisted spirits have begun shifting the sands... » ; deux tornades de sable bornent l'arène (150 blocs) : dedans,
      Holy Flames + Hellfire + Bleeding ; au-delà ou hors du désert, halo orange et boss enragé (plus rapide, défense ×3).
      Phase 1 : deux tornades qui avancent, lancent des blocs de grès et lâchent des Sand Sharks ; mains qui encadrent votre
      position prévue puis se referment (3 fois, 4 en Revengeance ; la dernière plus vite : Stoned 3 s / 5 s en Expert) ;
      éclairs violets en zigzag ; piliers de grès qui sortent sous vous puis basculent de votre côté.
      2/3 des PV : le masque doré s'envole (visage d'ombre aux yeux rouges) ; 2 Medjed descendent au bout de fils, tirent
      des runes (Holy Flames) ; une main s'ouvre puis fonce (2 / 3 fois) : saisi, appuyer 3 fois sur la direction affichée
      (« Press LEFT! »...), sinon jeté vers la tornade ; téléportations qui laissent un clone violet tireur d'éclairs.
      1/3 des PV : nuée de criquets d'ombre, minuteur 120 s (90 Revengeance, 60 Death) ; seul le criquet aux yeux rouges
      se frappe, de près (12 blocs) ; 10 à tuer ; voile de sable de plus en plus épais, débris (squelettes de Great Sand
      Shark, palmiers qui lâchent parfois un fruit, caisses qui éclatent en trésors, gros grès, barils : Darkness) ;
      sortir de l'arène repousse (Dazed). Temps écoulé : le masque revient et tue. Butin : Forbidden Fragments (et
      Accursed Artifacts en Calamity++). Taming : ne pas le frapper et esquiver 6 fois la dernière frappe des Shadow Fists

## 87. Lot du 03/12 (57) : Twisted Tyrant, Bizhaarim

Lot du 03/12 (57) : Auric Tesla Royal Helm, Auric Tesla Body Armor, Auric Tesla Cuisses, Shark Fin 10

`/wikispawn Twisted Tyrant, Bizhaarim` (naturellement : à minuit, 30 % de chances, en portant l'Auric Tesla complète)

- [ ] Portail violet et vert, il en sort (intouchable) ; 1re fois : 5 répliques (« ...finally found you, Brother. »,
      « ...fed me to the sharks... », « YOUR CALAMITY: REIGN OF YHARIM ENDS NOW! »), ensuite 2 seulement. Ruée puis 3 coups
      d'épée (Void Edge) ; « TAKE THIS! », écran teinté, vous allez deux fois moins vite, 6 téléportations qui laissent des
      kunais immobiles, claquement de doigts : ils filent ; épée lancée derrière vous qui revient en tournoyant ;
      6 téléportations-coups d'épée au ralenti ; Devastation Ray chargé (rayon violet et vert) qui laisse des flammes
      d'ombre 10 s sur les blocs. Moqueries quand il vous touche ; répliques à 50 %, 25 %, 10 %. S'éloigner de plus de 120
      blocs : il apparaît à côté et frappe 5 fois sans esquive possible. À 0 PV : « GAH!! », à genoux, 4 répliques, bond
      vers le ciel (aucun butin, comme l'infobox). Taming : poser 10 Shark Fins au sol près de lui sans le frapper

## 88. Lot du 03/12 (58) : Tyrant's Fury, Elysian Guard

Lot du 03/12 (58) : Tyrant Yharim's Ultisword, True Tyrant's Ultisword, Elysian Aegis, Asgardian Aegis

- [ ] Frapper avec l'une des Ultiswords : une fois sur deux, buff Tyrant's Fury (3 s / 5 s pour la True), +30 % de
      dégâts de mêlée et +10 % de critique de mêlée (voir les stats). Avec un des deux Aegis : touche N (« Elysian Gar »
      dans les contrôles) : buff Elysian Gar, poussière dorée, en ~1 s : dégâts +15 %, critique +10 %, défense +40,
      plus lent (-15 %, accélération -50 %), ennemis attirés ; N de nouveau : retour progressif ; coupé en monture

## 89. Lot du 03/12 (59) : Gem Devourer, Gem Sword, Ash's Cloak

Lot du 03/12 (59) : Gem Sword, Ash's Cloak

`/wikispawn Gem Devourer` (naturellement : près du Shimmer, un à la fois)

- [ ] Gem Devourer : long ver de cristal rigide qui tourne autour de vous, fonce puis revient (15 dégâts) ou tire
      3 salves de 3 gemmes (25) ; 550 PV (880 Expert, 1220 Master) ; lâche la Gem Sword. Gem Sword : 45 dégâts, chaque
      coup lance une gemme vers l'ennemi le plus proche. Ash's Cloak : haut du corps (rendu de l'Empyrean Cloak), 8 défense
      en emplacement d'armure, vendu 4 or ; 5 % sur les Bone Serpents

## 90. Lot du 03/12 (60) : Giant Plantera Bulb

`/wikibulb` pose un bulbe sous vous (test ; sinon 3 à 6 dans la Jungle souterraine, posés aussi dans un monde existant)

- [ ] Giant Plantera Bulb : gros bulbe de la Jungle (8 × 9 cases), vert et incassable avant le Hardmode (pioche et
      explosifs), rose en Hardmode : cassé, il fait apparaître Plantera, 10 Spores et 30 nuages de spores inoffensifs ;
      doré après le Moon Lord : 10 Life Fruits et une Rare Plantera Fruit. Carte : vert, rose, doré. Ne repousse pas
- [ ] `/wikispawn Storm Cnidriling` : les petits Cnidrions tirent un trait d'eau bleu (15 dégâts) toutes les 1,5 s

## 91. Lot du 03/12 (61) : Plagued Minecart

Lot du 03/12 (61) : Plagued Minecart

- [ ] Plagued Minecart : wagonnet vert de la peste sur les rails (68 mph) ; double appui gauche/droite (ou touche de ruée
      de Calamity) : ruée d'environ 60 cases avec flamme du propulseur et 6 roquettes chercheuses (360 dégâts) ; 5 s de
      recharge, un son à la fin. 10 % sur la Plaguebringer Goliath en Revengeance

## 92. Lot du 03/12 (62) : Sky Abyss (biome)

`/wikiskyabyss` crée le biome (même sans Umbrus) et vous emmène dans la couche basse. Naturellement : à la première
défaite d'Umbrus, message « Chunks of the abyss have risen into the skies. »

- [ ] Sky Abyss : grand bassin d'eau dans le ciel au bord du monde côté Abyss, bordé de Skylac Sand. En bas : fond de
      Skylac Stone et de sable avec piliers et arches, veines de Stratostone, eau bleu clair (Sunken Sea), musique de la
      couche 2 de l'Abyss ; en haut : îlots d'Esseric Ore, eau sombre, musique de la couche 4. Ailes inutilisables ;
      obscurité et souffle qui baisse vite (plus en haut). Enchanted Jellyfish en bas, Weaverbugs en haut. Pioches :
      250 (Skylac, Stratostone), 300 (Esseric Ore) ; la Skylac Stone résiste aux explosifs

## 93. Lot du 03/12 (63) : ennemis de la couche basse du Sky Abyss

`/wikiskyabyss` puis attendre, ou `/wikispawn Illuminal Crystalfish, Sky Lacian, Skylac Dustfish, Stratosoul` (dans l'eau)

- [ ] Sky Lacian (gros poisson noir) : ne vous attaque pas ; fonce sur les Skylac Dustfish ; frappé, il vous donne Shark
      Mistake et vous attaque, avec les Illuminal Crystalfish (poissons de cristal, Moon Burnt) ; tué par un autre ennemi,
      pas de butin. Skylac Dustfish : nage de gauche à droite, frappé il lâche des nuages de sable bleu qui blessent.
      Stratosoul : petite flamme bleue qui tourne autour des Sky Lacians, puis autour de vous (rouge, Shark Mistake 20 s).
      Hors de l'eau, les poissons tombent. Death : fantômes du Crystalfish (immortels, 6 au plus, meurent avec lui),
      flammes d'Evercold du Sky Lacian (en orbite sous 30 %, +30 défense), Dustfish invisible 4 s qui fonce, Stratosouls
      par 5 qui vous immobilisent (Soul Circle). Le 1er juin, le Sky Lacian s'appelle « Baby Eater »

## 94. Lot du 03/12 (64) : couche haute du Sky Abyss

`/wikiskyabyss` puis monter, ou `/wikispawn Skyline Shark, Hyperfish` (dans l'eau) ; `/wikigive Baby Skyline Shark`

- [ ] Skyline Shark : gros requin qui chasse d'abord les poissons (les tue sans butin), puis vous : 3 ruées après un
      élan, Evercold 10 s ; descend vers la couche basse, où Sky Lacians et Crystalfish l'attaquent ; hors de l'eau il
      vole ; en Revengeance il vous tient 1 s puis vous lâche (200). Hyperfish : se bat contre les autres ennemis, vous
      attaque rarement (sauf si frappé) ; à moins de 10 cases : Wyrm Alert ; sorti de l'eau, il lui pousse des ailes et
      il s'enfuit sans attaquer. Baby Skyline Shark (pêché en haut, 6 %) : se lâche seulement dans le Sky Abyss ; les
      poissons le visent en premier, un Skyline Shark qui le voit enchaîne les ruées sur vous ; se rattrape au filet

## 95. Lot du 03/12 (65) : Esserwyrm

`/wikiskyabyss` (un monde où le Sky Abyss vient d'être créé a 3 carrés 8 × 8 d'Esseric Ore en haut), monter, puis
`/wikispawn Esserwyrm` (il part de son carré le plus proche)

- [ ] Esserwyrm : long ver bleu ; sans être frappé, il tourne deux fois autour de son carré d'Esseric Ore, s'arrête 5 s,
      fonce sur un poisson (le tue et se soigne : nombre vert), tourne autour d'un autre, revient au carré et attend 10 s ;
      il ne vous touche pas et vos sbires l'ignorent. Frappé : il finit son cycle, puis barre de vie et combat : poursuite
      avec du feu d'Evercold, spirale qui se resserre, en Revengeance 3 ruées qui laissent de la Scalar Stone (pioche 200,
      ne lâche rien). À 50 % : grossit 3 s, change d'apparence (et d'icône), très rapide : tour de vous en laissant de la
      Scalar Stone, 3 coins de l'écran avec 6 boules d'Evercold chercheuses, en Revengeance 5 s sur place puis ruée énorme.
      Butin : Esseric Scales, Voidstone, une arme sur 11. Les Hyperfish ne l'attaquent pas, les Crystalfish si

## 96. Lot du 03/12 (66) : débuffs de recharge

Lot du 03/12 (66) : Bloodflare Helm, Bloodflare Body Armor, Bloodflare Cuisses, God Slayer Chestplate

- [ ] Avec les armures de Calamity, après la capacité : débuff à côté de l'icône de recharge de Calamity, même durée
      restante. Blood Frenzy (Bloodflare mêlée) 30 s, Bloodflare Soul (Bloodflare distance) 30 s, Tarragon Cloak
      (Tarragon mêlée) 30 s, Tarragon Immunity (Tarragon voleur) 25 s, God Slayer (ruée) **35 s** au lieu de 45 s.
      Infirmière : ne les enlève pas

## 97. Lot du 03/12 (67) : Seashatter armor

Lot du 03/12 (67) : Seashatter Conch Helmet, Seashatter Snail Mask, Seashatter Breastplate, Seashatter Leggings

- [ ] Recettes (Aquatic Hypercomputer Vault) : pièce Mollusk + Shatterite Bar. Rendu porté = Mollusk armor (provisoire).
      Poitrine : respiration infinie ; jambières : +12 % de vitesse, nage libre. Ensemble (une des deux têtes) : touche du
      bonus d'ensemble = Sunken Lantern au-dessus de vous (buff « A small piece of the bigger picture... »), lumière forte
      mais vue réduite à un petit cercle ; onde bleue toutes les 2-3 s (130, jamais critique), ennemis touchés éclairés
      1 s ; avec la lanterne, les bonus « immergé » s'appliquent hors de l'eau. Retouche : la lanterne disparaît
- [ ] Conch Helmet : +15 % de vitesse d'attaque, critique × 0,75 ; toutes les 4 s, 3 ondes sonores (80) vers un ennemi
      proche ; immergé : dégâts × 1,15, +10 % de vitesse, -8 défense, -2 % de critique (onglet des stats)
- [ ] Snail Mask : +12 % de réduction des dégâts, -50 PV max, les ennemis vous visent plus, -15 % des coups reçus de dos ;
      immergé : +20 défense, -2 de régénération, -6 % de dégâts, -3 % de critique

## 98. Lot du 03/12 (68) : Prototype armor

Lot du 03/12 (68) : Prototype Dress, Prototype Springs, Prototype Siberian Helm, Prototype Turret Helm
Lot du 03/12 (68) : Prototype Knight Helm, Prototype Headphoned Helm, Amethyst Staff, Space Gun, Water Bolt

- [ ] Recettes (Aquatic Hypercomputer Vault) : Life Alloy + Plasma Drive Core + Suspicious Scrap. Rendu porté =
      Hydrothermic armor (une tête par casque). Dress : mana qui remonte de 10 % du max chaque seconde ; Springs : saut
      plus haut et plus rapide, saut automatique. Ensemble : touché → éclairs sur les 3 ennemis les plus proches (2 × les
      dégâts reçus, Electrified 6 s)
- [ ] Siberian : touche du bonus d'ensemble avec l'Amethyst Staff en main → la baguette quitte la main et tourne autour
      de vous (6 au plus, -2 défense et -3 de régénération chacune) ; à chaque attaque elle tire vers le curseur (moitié des
      dégâts, 1,5 × son mana) ; revient dans l'inventaire après 20 s (préfixe gardé), à la mort ou en quittant le monde
- [ ] Turret : Space Gun → 5-6 bulles ; avec des balles/flèches dans l'inventaire, chaque bulle en tire une (magique) sur
      l'ennemi le plus proche (rarement consommée), sinon elle le poursuit et éclate (20 % des dégâts) ; toute arme
      magique coûte 2 de mana de plus ; les munitions des armes à distance comptent comme magiques
- [ ] Knight : appui bref → roue 2 s (rapide, pas de vol, monture ni grappin ; 1 s de recharge) ; touche tenue au sol
      plus d'1 s → arrêt, étincelles, au relâchement saut 2 à 4 fois plus haut selon la charge
- [ ] Headphoned : cercle bleu de 3 cases ; touche avec un projectile ennemi dedans → +4 % de dégâts et +2 % de critique
      magiques (5 piles, une s'en va toutes les 5 s, recharge 2 s), tous les ennemis ralentis (jusqu'à 80 % de vitesse).
      Water Bolt × 1,15 avec ce casque

## 99. Lot du 03/12 (69) : XB-∞ Hekate et P.G.D.R.

Lot du 03/12 (69) : XB-∞ Hekate, P.G.D.R., Hellkite, Soul of Plight, Exo Prism

- [ ] XB-∞ Hekate : recette (Draedon's Forge) Hellkite + 20 Soul of Plight + 18 Exo Prism. Grande épée automatique,
      étincelles vertes et bleues ; chaque coup fige l'ennemi (Exo Freeze 1/2 s, pas les boss) et fait jaillir un geyser
      de flammes multicolores sur lui (1272 dégâts, jamais critique, lui seul)
- [ ] P.G.D.R. : clic maintenu → le canon charge (particules vertes qui se resserrent) ; relâché tôt → rayon vert fin et
      faible ; au bout de 3 s il part tout seul, large, 30 × les dégâts et toujours critique ; traverse les blocs.
      Exo Mechs avec Thanatos tué en dernier : le P.G.D.R. tombe (avec la Spine of Thanatos)

## 100. Lot du 03/12 (70) : Shell Speed Boost

Lot du 03/12 (70) : Giant Shell, Flame-Licked Shell, Panic Necklace

- [ ] **Full Fandom** : Giant Shell → 6 défense, -15 % de vitesse, +5 % de réduction des dégâts, infobulle du wiki ; touché
      → buff Shell Speed Boost 5 s (+90 % de vitesse). Flame-Licked Shell → 36 défense, bien plus lent, renvoie 25 % des
      dégâts, 4 s d'immunité à la lave, plus de parade ; touché → Shell Speed Boost et -18 défense les 3 premières s.
      Avec la Panic Necklace en plus : pas de Shell Speed Boost. **Calamity++** : les deux coquilles de Calamity, inchangées

## 101. Lot du 03/12 (71) : Wulfrum Armor (version du wiki)

Lot du 03/12 (71) : Wulfrum Hat & Goggles, Wulfrum Jacket, Wulfrum Overalls, Wulfrum Metal Scrap

- [ ] **Full Fandom** : infobulles du wiki ; Hat 0 défense, +10 % de dégâts des sbires ; Jacket +5 % de réduction des
      dégâts (plus de sbire en plus) ; Overalls +5 % de vitesse ; ensemble : « +1 minion slot » en tête du bonus, 1 sbire
      de plus. Bastion (coûte une scrap) : +13 défense, pas de réduction des dégâts en plus ; canon à 10 dégâts.
      **Calamity++** : l'armure de Calamity inchangée

## 102. Lot du 03/12 (72) : Fungal Clump (buff)

Lot du 03/12 (72) : Fungal Clump, Destroyer Emblem

- [ ] Fungal Clump équipé : le champignon s'accroche aux ennemis, 10 dégâts même avec un Destroyer Emblem ; les orbes
      bleus qui reviennent soignent de 2 PV chacun (deux modes)

## 103. Lot du 03/12 (73) : Goozmarie

Lot du 03/12 (73) : Goozmarie (`/wikispawn Goozmarie`, ou les six Town Slimes présents après la Moon Lord)

- [ ] Arrive dans une maison libre après la Moon Lord quand les six Town Slimes sont dans le monde (4 cases de haut : ne
      passe pas les portes). « Goozmarie the <titre> » (deux mots de la page, fixés pour le monde). Répliques selon
      l'heure / la fête / Blood Moon / Slime Rain / armures Statigel et Ninja. Contre un ennemi proche : rayon arc-en-ciel
- [ ] Bouton « Transform » : fenêtre à deux colonnes avec recherche (taper le nom) : créature (boss en orange) et
      buffs / débuffs (clic pour cocher). « Transform! » → nuage multicolore, elle devient la créature (King Slime,
      Zombie, The Devourer of Gods...) ; buffs cochés appliqués tant qu'elle est transformée ; pas d'autres ennemis, pas
      d'objet d'invocation de boss utilisable. Créature tuée : aucun butin, pas de bannière, le boss ne compte pas comme
      vaincu ; Goozmarie réapparaît là où elle est morte

## 104. Lot du 03/12 (74) : The Fallen Ascended Master, Xeroc

Lot du 03/12 (74) : Terminus, Chalice (Terraria), Infinity Orb (`/wikispawn The Fallen Ascended Master, Xeroc` sinon)

- [ ] De nuit, Terminus utilisée avec un Chalice dans la barre d'objets : Xeroc apparaît à 25 cases dans une brume qui se
      dissipe (invulnérable 4 s, réplique de la page), au lieu de la Boss Rush. Cercle de flammes dorées de 120 cases :
      en sortir fait 500 dégâts et repousse dedans ; vol infini pendant le combat. 1 / 2 / 3 / 4 M PV (x1,5 après The
      Devourer of Gods)
- [ ] Phase 1 (un Binding Wisp, lueur violette) : 6 ruées avec onde de choc du Wisp ; téléportations (fumée) puis ruée de
      20/40/60 cases ; 9 s de Guan Dao (croissants dorés) avec éventails de bolts du Wisp ; 6 ruées rapides ; enfin 25
      Angry Spirits (95 % de réduction tant qu'ils vivent, le Wisp suit et explose près du joueur). Putrid Annihilation
      (-40 PV/s, 1,1 s) sur chaque projectile
- [ ] 67 % : 2e Wisp ; ruée horizontale puis verticale qui sème des bolts tous les 6 cases, météores des Wisps ; Wisps en
      orbite qui effacent les projectiles (8 ruées courtes ou 6 longues) ; 12 s d'éclairs violets annoncés par un trait
- [ ] 33 % : 3e Wisp, aura multicolore ; Wisps en ronde à 60 cases autour du joueur (vulnérables, ils rentrent à 0 PV) ;
      22 % : trou noir autour de Xeroc qui attire et blesse, plus petit et lent avec la vie ; 10 % : silhouette noire
      invulnérable qui monte 15 s avec des rayons statiques de plus en plus larges, puis flammes, œil de Xeroc, mort.
      Infinity Orb (Expert, 10 %) : aura arc-en-ciel parfois ; un boss proche s'arrête un instant ou rit
- [ ] Full Fandom : Terminus sans Chalice refuse la Boss Rush tant que Xeroc n'est pas vaincu (message) ; Calamity++ : non

## 105. Lot du 04/12 (75) : Crabulon (apparition, phase passive), Mushroom Elemental

Lot du 04/12 (75) : Barocrab, Delicious Meat, Yharic Delight (`/wikispawn Mushroom Elemental`, `/wikispawn Barocrab`)

- [ ] Mushroom Elemental : biome champignon, seulement après être allé à l'Océan dans ce monde ; vole comme le Granite
      Elemental, lâche des spores flottantes au-dessus du joueur ; Confused 3 s (contact et spores) ; butin du wiki
      (Glowing Mushroom, Vicious/Vile Mushroom)
- [ ] Barocrab relâché à moins de 50 cases d'un Mushroom Elemental : l'élémentaire file vers lui en tournoyant, rétrécit,
      entre dans le crabe → Crabulon (« Crabulon has awoken! »), dans les deux modes
- [ ] Full Fandom : Crabulon arrive immobile, sans dégâts de contact, buff Mushy (+5 défense) à 40 cases ; le frapper le
      rend hostile (combat de Calamity). Laissé 30 s : il s'enfouit, laisse 4-7 Delicious Meat, pas de victoire (une
      fois par monde ; ensuite il reste passif jusqu'au premier coup). Taming : Yharic Delight mangé pendant toute la
      phase passive (et les 5 premières secondes, comme avant). Calamity++ : Crabulon de Calamity, Mushy +3

## 106. Lot du 04/12 (76) : Crabulon (seconde phase)

Lot du 04/12 (76) : Decapodita Sprout (Full Fandom)

- [ ] À 10 % de vie (20 % Expert, 35 % Revengeance, 50 % puis 25 % Death) : Crabulon s'enfouit en lançant des champignons,
      invulnérable et invisible sous terre, Mushy au joueur ; 5 Fungi Bombs en cercle (éclatent en 3 tirs), 10 tirs qui
      jaillissent du sol, sortie de terre et 3 ruées, 8 Fungi Bombs en triangle, 2 pluies de 30 champignons ; il ressort
      à côté du joueur et reprend ses attaques
- [ ] À 1 % : il s'enfouit et part, butin lâché, compte comme vaincu. Calamity++ : rien de tout ça

## 107. Lot du 04/12 (77) : Meatmetal Sans (attaques régulières)

Lot du 04/12 (77) : Full Fandom ; invoquer Meatmetal Sans comme d'habitude (`/wikispawn Meatmetal Sans`)

- [ ] Sans reste sur place (plus de sauts ni de piliers). Toutes les 3 s : « ! » rouges au sol sous le joueur, puis une
      rangée d'os ; parfois le joueur est jeté (bas, haut, gauche, droite ; plus de vol) et les os sortent de la surface
      qu'il touche. Gaster Blaster toutes les 20 s (tête de Skeletron provisoire) : vise 2 s, rayon blanc 5 s ; rarement un
      grand (4 s / 4 s). Metal Cogs qui rebondissent 4 fois. Lasers lents : bleu (touche si on bouge), orange (si on reste
      immobile), bordeaux, vert forêt, marron (au hasard) ; boules de feu (On Fire). Tout fait 1 dégât + Poisoned, et
      les coups s'enchaînent presque sans invincibilité
- [ ] Phase 2 (après 12 coups) : tout plus fréquent, grands Gaster Blasters 1 fois sur 2 toutes les 10 s, rouages qui se
      divisent au premier rebond, lasers à effet tiré au hasard, os géant qui fait 3 tours au centre de l'écran, os de métal
      qui explosent 5 s après être tombés, téléportation toutes les 10 s. Calamity++ : Sans de la version minimale

## 108. Lot du 04/12 (78) : Meatmetal Sans (dialogues, phase 1.5)

Lot du 04/12 (78) : Rod of Discord, Wooden Sword, Wooden Bow (Full Fandom, `/wikispawn Meatmetal Sans`)

- [ ] Boîte de dialogue noire en haut de l'écran : « Terrarian... I remember you're genocides... » au début, « ... » après
      chaque coup (la réplique d'après Providence au 1er coup si Providence est vaincue) ; pendant qu'il parle : Listening,
      pas d'attaque. Tout le combat : Aichmomania (arc refusé, épée et armes de Spy permises)
- [ ] 12e coup : plus d'attaques, discours de la page (17 lignes, celle sur Duke Fishron seulement s'il est vaincu) ; le
      frapper ensuite → phase 2 ; ne rien faire 15 s → « your sparing me? »... puis l'écran se remplit d'os qui tuent, avec
      un des 5 messages de mort de la page. Rod of Discord utilisée 4 fois pendant le combat : même chose (solo)

## 109. Lot du 04/12 (79) : Meatmetal Sans (attaques spéciales)

Lot du 04/12 (79) : Full Fandom, `/wikispawn Meatmetal Sans` ; une attaque spéciale après chaque coup compté (ou 30 s)

- [ ] Phase 1, au hasard : 10 longs os verticaux à trou qui arrivent de côté ; boîte blanche (on ne peut pas en sortir)
      avec une mer d'os en bas, une plateforme verte qui va et vient (on tient dessus) et trois os suspendus (celui du
      milieu descend) ; boîte 15 s avec de petits os par le bas depuis la gauche et de grands os par le haut depuis la droite
- [ ] Phase 2, au hasard : boîte et 40 Gaster Blasters rapides qui tournent autour (5 tours) ; 1 min de blackouts (écran
      noir un instant, puis une attaque spéciale de phase 1 de 5 s) ; lancé vers le haut puis de côté, sans vol, 30 s d'os
      qui arrivent de face

## 110. Lot du 04/12 (80) : Meatmetal Sans (Expert, Revengeance, Death)

Lot du 04/12 (80) : Full Fandom, `/wikispawn Meatmetal Sans` dans chaque difficulté

- [ ] Expert : lasers et boules de feu plus fréquents ; en phase 2, toutes les attaques ~20 % plus rapides
- [ ] Revengeance : téléportations toutes les 7,5 s en phase 2 ; parfois un obus de char rapide qui coupe la vie en deux
      (invincibilité normale, pas de poison)
- [ ] Death : les attaques font 2 dégâts ; à 18 coups, tout 25 % plus rapide ; très rarement (0,01 % par image, ~3 min en
      moyenne) un missile tombe sur Sans : joueurs morts (« caught in a Minuteman-III... »), Sans et ennemis disparus,
      sans butin

## 111. Lot du 04/12 (81) : Meatmetal Sans (attaques de plateformes)

Lot du 04/12 (81) : Full Fandom, `/wikispawn Meatmetal Sans` ; les 7 attaques spéciales de phase 1 tirées au hasard

- [ ] Boîte avec mer d'os : 3 plateformes qui arrivent de la gauche (3 os au-dessus de la 3e, puis un long os par le haut) ;
      7 plateformes depuis la droite (os au-dessus des 4e à 6e, longs os autour de la dernière) ; longues plateformes en
      bas depuis la droite et en haut depuis la gauche, avec des os ; 3 rangées de plateformes qui défilent avec des trous
      et 10 Gaster Blasters horizontaux entre les rangées. On tient debout sur les plateformes vertes et on suit leur
      mouvement ; bas pour les traverser

## 112. Lot du 04/12 (82) : Goozma (apparition, vassaux, phase 1)

Lot du 04/12 (82) : Tar Gar, Overloaded Sludge (×10, une par une), Slime Crown, Gel

- [ ] Tar Gar (clic droit) → Slime Rain ; Slime Crown → King Slime ; jeter 10 Overloaded Sludge sur lui : compteur
      « n/10 », 3 s après la dernière il devient Goozma (« has awoken »), petit (moitié de King Slime), avec 4 vassaux
- [ ] Moins de 10 sludges, ou Slime Rain naturelle / lancée autrement : message « unfulfilled », images grises, aucun
      butin à la fin ; sans Slime Rain les sludges ne sont pas absorbées
- [ ] Goozma invulnérable tant qu'un vassal vit ; il reste au-dessus, lâche des mines (cercle, explosion au bout de 3 s)
      et lance des blobs des deux côtés, de plus en plus vite à chaque vassal tué, puis en rafale
- [ ] Vassaux chacun leur tour : Ebonmuck (loin à l'horizontale, boulettes qu'un coup d'épée renvoie sur lui) ; Divingoop
      (tourne autour, boules reliées par des éclairs) ; Crimglop (tombe sur le joueur et l'enferme, 3 coups au sol, slimes
      qui tombent des lignes rouges) ; Asgeliath (étoiles et météores, puis trou noir qui suit sous 75 % de vie)
- [ ] Expert / Revengeance / Death : blobs plus rapides dès le début ; Death : le Divingoop éclate en éclairs et meurt,
      le Crimglop se téléporte au sol, l'Asgeliath lance un second trou noir vers l'arrière
- [ ] Butin complet : Auric Sludge Remnant (sprite doré provisoire), Omega Healing Potion ; après la Moon Lord : version
      Godseeker (grande, arc-en-ciel)
- [ ] Taming : jeter 100 Gel sur Goozma pendant le combat (progression affichée), il repart apprivoisé

## 113. Lot du 04/12 (83) : Goozma (phases 2 et 3)

Lot du 04/12 (83) : `/wikispawn Goozma` (ou l'apparition du lot 82) ; tuer les quatre vassaux puis le descendre

- [ ] À 50 % : attaques au hasard : 6 lasers signalés (ligne fine puis rayon), 5 Homing Blobs, 3 Servants of Goozma qui
      foncent, deux ruées (il tremble, fonce en semant de petites mines, éclate en éclats arc-en-ciel)
- [ ] À 25 % : il s'arrête, anneau de 12 Neurons reliés à lui qui tournent et tirent des lasers ; invulnérable tant
      qu'il en reste
- [ ] Ensuite en boucle : éventails de blobs + Servants qui éclatent en éclats violets + lasers ; rayon de la mort qui
      balaie et s'élargit en cône au bout de 5 s (parfois demi-tour), Servants et mines ; lasers rapides ; second rayon
      avec des Neurons. Il meurt et lâche son butin

## 114. Lot du 04/12 (84) : Goozma (après le combat, Flahium, boss vaincus)

Lot du 04/12 (84) : Wood, Gel, Torch ; une arme en Flahium Bar (Quantum Flahium Militia Device...)

- [ ] Avant Goozma : la Torch demande de la Gel ; après l'avoir vaincu (version complète) : une recette de Torch sans
      Gel apparaît (« After Goozma has been defeated »)
- [ ] Une arme faite avec des Flahium Bars ne fait que 1 % de ses dégâts à Goozma et à ses vassaux (et ses projectiles)
- [ ] Version Pre-Hardmode : plus de vie à chaque boss vaincu (+10 % par boss : avec 5 boss, 4 000 → 6 000 PV en normal)

## 115. Lot du 04/12 (85) : The Starborn Moth, Celestial Geode, Embers of Duality

Lot du 04/12 (85) : Celestial Geode, Exodium Cluster, Solar Fragment, Nebula Fragment, Prominence, Star Flare

- [ ] Celestial Geode : utilisable dans le Hallow de jour ou dans l'espace (à toute heure), pas ailleurs ; pas consommée ;
      recette de la page (10 Exodium Cluster, 5 Solar Fragment, 5 Nebula Fragment, Ancient Manipulator)
- [ ] The Starborn Moth : son du Holy Ray à l'apparition ; 419 690 PV en normal ; aucun dégât de contact en phase 1
      sauf pendant la charge aux cornes (Holy Flames 4 s de jour, Moon Burnt 4 s de nuit)
- [ ] Oreilles « dressées » (elle ne bouge plus ni n'attaque, 2 s) : elle prend nettement plus de dégâts (défense 10)
- [ ] Souffle : elle recule en battant des ailes, le joueur est repoussé, puis elle charge
- [ ] Immobile un instant, puis Fae Dust lâchée par les deux ailes (God Slayer Inferno 2 s)
- [ ] S'éloigner à plus de 100 blocs : le joueur est freiné et attiré vers elle
- [ ] Réplique à 75 % (si Providence est vaincue) ; à 50 % : réplique, image « Final Phase », dégâts de contact
      permanents (Embers of Duality 2 s), attaques plus rapides
- [ ] Embers of Duality sur le joueur : défense et DR un peu plus basses, portails toutes les 2 s qui tirent un trait lent
      ou font sortir un Celestial Spirit (image différente la nuit) ; flammes jaune/rose de jour, cyan/rose de nuit
- [ ] Embers of Duality sur un ennemi (Prominence, Star Flare) : -35 PV/s, portails amis qui tirent trois traits
- [ ] À sa mort : elle se brise, la Starborn Princess apparaît ; butin (Unholy Essence, Cosmilite Slag, Fae Dust, au
      moins une des 4 armes, Supreme Strange Brew) ; Taming : relâcher 5 fées près d'elle (filet à papillons)

## 116. Lot du 04/12 (86) : Empyreon, Astral Communicator

Lot du 04/12 (86) : Astral Communicator, Martian Distress Beacon, Arean Conduit Plating, Strange Matter

- [ ] Astral Communicator : à la surface seulement, pas pendant la Martian Madness ; pas consommé
- [ ] Empyreon : aucun dégât de contact ; une Celestial Energy toutes les 2 s (4 au plus) qui tourne autour de lui et
      inflige Embers of Duality 3 s au contact
- [ ] Les cinq attaques dans l'ordre : cercles de traits en tournant ; deux téléportations annoncées par un portail
      (au-dessus puis en dessous) avec deux grosses boules qui éclatent en flammes ; téléportation sur le côté, deux
      orbes à éclairs puis un jet de flammes ; quatre lignes qui deviennent des rayons (Embers 2 s) ; bombes autour du
      joueur
- [ ] S'éloigner à plus de 40 blocs : il attaque deux fois plus vite
- [ ] Expert sous 10 % : immobile, huit rayons en étoile (Embers 3 s) et cercles de traits, toutes les 3 s ; plus
      d'Energies
- [ ] Butin : Martian Conduit Plating, Arean Conduit Plating, Supreme Healing Potion, Strange Matter

## 117. Lot du 04/12 (87) : Mechawyrm, Interplanetary Worm Food

Lot du 04/12 (87) : Interplanetary Worm Food, Cosmilite Slag, Unholy Essence, Arean Conduit Plating

- [ ] Interplanetary Worm Food : appelle le Mechawyrm (pas pendant la Martian Madness), pas consommé
- [ ] Mechawyrm : 75 segments, aucun debuff ne prend ; tête : Embers of Duality 5 s au contact
- [ ] Attaques : poursuite rapide avec charge toutes les 5 s ; poursuite lente et gerbes de flammes célestes près du
      joueur ; au-dessus du joueur, pluie de lances sacrées et de boules de feu violettes ; cercle autour du joueur et
      traits roses depuis les segments
- [ ] Butin : Arean Conduit Plating, Martian Conduit Plating

## 118. Lot du 04/12 (88) : Cosmic Guardian (portage)

Lot du 04/12 (88) : `/wikispawn Cosmic Guardian` ; Cosmic Plushie (Chibii Devourer), Grenade, Daybreak

- [ ] Cosmic Guardian : ver violet rapide, 11 segments, transparent et inoffensif 3 s à l'apparition ; contact : God
      Slayer Inferno et Darkness ; aucun debuff ne prend (comportement suivant la page, pas le vieux code)
- [ ] Expert : une arme perçante fait moins de dégâts (Daybreak : moitié) ; grenades : -80 %
- [ ] Rare sous terre après le Moon Lord ; Cosmilite Slag seulement après The Devourer of Gods
- [ ] The Devourer of Gods en Revengeance : un Guardian à 60 %, deux à 20 % ; ils partent quand DoG passe en seconde
      phase ; trois à 30 % de la dernière phase ; ceux de DoG ne lâchent rien
- [ ] Chibii Devourer : immobile dans le noir, son coup de couteau fait venir un Cosmic Guardian (sans butin)

## 119. Lot du 04/12 (89) : Distortion Essence Sphere, Cosmic Entangler

Lot du 04/12 (89) : Cosmic Entangler, Phantoplasm, Arean Conduit Plating

- [ ] Cosmic Entangler : appelle la Distortion Essence Sphere (pas pendant la Martian Madness), pas consommé
- [ ] Attaques : un Cosmic Guardian qui tourne autour d'elle (2 au plus) puis trois ruées ; étoiles de lasers violets en
      avançant ; recul et trou noir qui suit le joueur 3 s puis éclate en lasers ; lignes qui deviennent des rayons
      tournant dans le sens des aiguilles d'une montre (Whispering Death)
- [ ] Butin : Arean Conduit Plating, Martian Conduit Plating, Cosmilite Slag, Phantoplasm ; plus d'ancienne version
      « volante » de la sphère (ennemi généré retiré)

## 120. Lot du 04/12 (90) : Martian Madness d'après la Moth (12 vagues)

Lot du 04/12 (90) : Martian Distress Beacon (après avoir vaincu The Starborn Moth)

- [ ] Avant la Moth : Martian Madness de Terraria, inchangée
- [ ] Après la Moth : « Martian Madness, wave N » dans le chat, barre de progression par vague ; 10 ennemis au plus ;
      Martiens plus résistants (x1,5) ; Martian Saucer bien plus solide
- [ ] Vague 5 : la Distortion Essence Sphere seule (les autres s'enfuient) ; vague 8 : le Mechawyrm seul ; vague 12 :
      portail au-dessus du joueur, Empyreon 6 s plus tard ; sa mort termine l'événement
- [ ] Vagues 10 / 11 : la sphère et le ver reviennent avec moins de vie ; pas d'autres apparitions pendant qu'ils sont là

## 121. Lot du 04/12 (91) : Elemental Spawns

`/wikispawn` : Primordial Ice Spawn, Primordial Hell Spawn, Primordial Wither Spawn
`/wikispawn` : Primordial Impact Spawn, Primordial Light Spawn

- [ ] Petits cristaux volants (7 500 / 15 000 PV, 35 défense) qui planent au-dessus du joueur
- [ ] Ice : croix de 4 Ice Blasts (6 en Death) ; Hell : Brimstone Hellblasts ; Wither : 2 missiles de peste (3 en Death) ;
      Impact : poursuite et charges, Armor Crunch ; Light : 3 Holy Flames qui suivent
- [ ] Butin : 3 à 5 de chaque matériau (Ice : Core of Eleum + Orb of Myst...) ; après le Moon Lord dans leurs biomes
- [ ] Éléments (bulle des dégâts) : l'Ice résiste au froid et craint le feu ; vérifier aussi un segment de ver
      (Aquatic Scourge Body) qui a maintenant ses éléments

## 122. Lot du 04/12 (92) : La Ruga, Lav'e Rugamarius, Scorinfestation

`/wikispawn` : La Ruga ; `/wikigive` : Scoria Ore

- [ ] La Ruga (110 000 / 220 000 PV) dans l'Abyss : immobile ; à 20 blocs (ou si on la frappe) elle crie et court par à-coups ;
      contact 4 % / 8 % de la vie ; 3 coups en 2 s : accrochée, 22 morsures puis lâche
- [ ] Sous 50 % : craquement + cri, Obstructed 5 s, elle flotte au lieu de courir ; contact : parfois Scorinfestation
- [ ] Scorinfestation : un objet devient Scoria toutes les 10 s (épée → Hellfire Flamberge, bloc → Chaotic Brick...) ;
      tuer La Ruga rend tout (« Scorinfestation lifted »), même après avoir quitté et relancé
- [ ] Mort : cri doux, Terminus, Scoria Ore, 22 Hornet Rounds
- [ ] Hors de l'Abyss, La Ruga apparue reste passive tant qu'on ne la frappe pas ; clic droit dessus avec du Scoria
      Ore : Lav'e Rugamarius
- [ ] Lav'e : ver de 22 segments ; les bras du segment proche s'étendent puis giflent (5 % / 9,5 %) ; sous 50 % : cri,
      monde sombre, les bras attrapent et tirent dans la bouche, 22 morsures ; vaincu : tourne, plonge, disparaît

## 123. Lot du 04/12 (93) : Crabulon intoxiqué, répliques de Crabulon

`/wikispawn` : Crabulon ; puis `/wikimeat` (Crabulon intoxiqué)

- [ ] Répliques : à l'arrivée, à 75 %, à la mort ; en Full Fandom aussi au premier coup, au départ (laissé tranquille)
      et à l'enfouissement de la seconde phase
- [ ] Manger un Yharic Delight pendant le combat (Full Fandom) : réplique, les autres Yharic Delight deviennent des Meat
- [ ] Intoxiqué : couleurs qui changent, vole, attaque tout de suite ; Falling Mushrooms + 3 ruées ; chute + lasers ;
      cercle avec spores et Pigrons puis rayon qui tourne ; missile qui suit (1 dégât, Trippy) ; bouclier de champignons
      (invulnérable tant qu'il est là) et 5 Pigrons qui explosent
- [ ] Sous 69 % : pause et réplique, attaques plus rapides ; manger une Delicious Meat : dégâts x1,3 (reçus aussi)
- [ ] Mort : explosion de Glowing Mushrooms ; ensuite `/wikispawn Crabulon` ne fait plus rien (« gone for good ») :
      **à faire dans un monde de test**, Crabulon ne revient plus jamais dans ce monde

## 124. Lot du 04/12 (94) : Yald'xoroath, Nameless Fish of Light

`/wikigive Nameless Fish of Light` puis `/wikispawn The Unimaginable Deity, Yald'xoroath`

- [ ] Nameless Fish of Light : clic droit sans Xeroc vaincu → message, rien ne se passe ; après Xeroc → le boss apparaît
      (poisson consommé) ; pêche : 1/150 dans le Hallow souterrain en Hardmode
- [ ] Arrivée : réplique, mur de poussière à 240 blocs du centre ; 20 s dehors → mort « YOU CANNOT ESCAPE »
- [ ] Phase 1 : salves de bolts entre les attaques ; formes (carré/triangle/cercle) qui se brisent ; pulsar (s'éloigner) ;
      murs de lumière ; trou noir. Répliques à 98, 92, 85, 81 et 77 % (trou noir juste après 77 %)
- [ ] Phase 2 (70 %) : planète sombre, trou blanc, explosions de lumière, cube qui éclate, lame ; ciel qui change
- [ ] Phase 3 (40 %) : message bleu, spirales, bullet hell, rayon qui tourne, plus deux attaques de la phase 2
- [ ] Sous 10 % : grand rayon final, puis il clignote 4 s et meurt ; Abyssal Light (-60 PV/s) et Total Annihilation
      (-1000 PV/s) au contact de ses tirs

## 125. Lot du 04/12 (95) : Hydra du wiki, Explosive Shotgun Shell

`/wikigive Hydra` (Full Fandom), acheter les Explosive Shotgun Shells à l'Arms Dealer avec le Hydra dans l'inventaire

- [ ] Full Fandom : infobulle de la page ; quinze balles très rapides qui explosent (feu) ; plus de têtes de serpent ni
      de clic droit ; jamais de critique ; avec un boss en vie, un seul tir jusqu'à sa défaite (ou son départ)
- [ ] Full Fandom : dégâts sur un boss nettement plus forts (0,25 % de ses PV max par balle et par explosion)
- [ ] Calamity++ : Hydra de Calamity inchangé (balles, têtes) ; l'Arms Dealer ne vend pas les Explosive Shotgun Shells

## 126. Lot du 04/12 (96) : Zeratros

`/wikispawn Zeratros` (ou : Moon Lord vaincu, un Ogscule dans l'inventaire, une maison libre)

- [ ] Toujours nommé Zeratros ; quatre répliques ; boutique : Lunatic Cultist (lore) 20 or, Moon Lord (lore) 50 or
- [ ] Se défend avec des ondes sonores cyan qui traversent 3 ennemis et infligent Crush Depth

## 127. Lot du 04/12 (97) : Wet Rat

`/wikispawn Wet Rat` (ou : The Forbidden Lantern vaincue, 4e couche de l'Abyss)

- [ ] Toujours nommé Wednesday ; vend The Watered Pew Pew 1 cuivre ; s'installe dans une maison libre une fois trouvé
- [ ] Répliques : « homeless rat noises » sans maison, « happy rat noises » dans l'Abyss, « sad rat noises » aux Enfers
- [ ] Invulnérable dans l'Abyss ; se défend avec les bulles de The Watered Pew Pew (Crush Depth)

## 128. Lot du 04/12 (98) : Profaned Birb, Provi's Blessing

`/wikispawn Profaned Birb` (ou : Providence vaincue, une maison libre) ; `/wikigive Gummy Worm`

- [ ] Toujours nommée Providence ; répliques de la page (Enfers, fête, Blood Moon, après DoG ; avec la Starborn Princess
      présente ou dans la même maison) ; plumes dorées quand on la frappe
- [ ] « Snacks » avec un Gummy Worm : il disparaît, Provi's Blessing 20 min (+10 % dégâts, +8 défense, +2 serviteurs, vol
      plus long) ; sans Gummy Worm : elle en réclame un ; « Pet » : elle rougit, cœur
- [ ] Provi's Blessing avec le Profaned Soul Artifact : +15 % / +16 / +4 et régénération, message dans l'infobulle ; avec
      le Profaned Soul Crystal : messages « too defiled » tant que les Exo Mechs et Supreme Calamitas ne sont pas vaincus

## 129. Lot du 04/12 (99) : Light Wraith

`/wikispawn Light Wraith` (ou : une maison libre, sans autre condition)

- [ ] Toujours nommé Guarian ; répliques de la page (sans maison, nuit, neige, fête, Blood Moon avant/après le Moon Lord,
      éclipse, Angler, Brimstone Witch, Profaned Birb ; avec un boss en vie : « I am not killing the boss for you »)
- [ ] « Next Target » : réplique sur le premier boss pas encore vaincu de la liste (The Calamity, Inventors, Wulfrum
      Excavator, King Slime... jusqu'au Wall of Flesh), puis une réplique de fin
- [ ] Se défend avec des orbes de lumière qui tirent des traits dorés (Holy Flames)

## 130. Lot du 04/12 (100) : objets de lore des boss du mod

`/wikigive The Inventors (Lore), Goozma (Lore), The Exosphere (Lore), Profusion (Lore)`

- [ ] Comme ceux de Calamity : flottent, ne s'utilisent pas, « Hold Shift » affiche le texte de la page Lore items (rien pour
      Profusion, The Starborn Moth, Pyrogen, Phytogen, Cumulomenace et False Deity God : la page n'en donne pas)
- [ ] Premier kill seulement : lâchés par leur boss (Inventors, Wulfrum Excavator, Destroyer of Sanity, The Forbidden Lantern,
      Pandora, The Derellect, The Wall of Bronze, Goozma, Profusion, The Starborn Moth, Pyrogen, Phytogen, Cumulomenace) ;
      l'Exosphere par le dernier Exo Mech tué ; False Deity God par Yald'xoroath (à chaque fois, la page ne dit rien)
- [ ] Recettes du wiki au Bookcase (trophée + 10 Conquest Fragment) quand le trophée existe (lot 101 : trophées de
      Profusion et The Starborn Moth ajoutés) ; Innovation (Scroll Press) avec le lore du Wulfrum Excavator

## 131. Lot du 04/12 (101) : masques et trophées des boss du mod

`/wikigive Pyrogen Mask, Hypnos Mask, John Wulfrum Mask, Wall of Bronze Mask, Carcinogen Mask`

`/wikigive Pyrogen Trophy, Goozma Trophy, Starborn Moth Trophy, Jane Wulfrum Trophy`

- [ ] 13 masques (vanité de tête, rareté Blue, 75 pièces d'argent) : le masque se voit sur la tête du joueur dans toutes
      les poses (marche, saut, la tête monte de 2 px aux mêmes cases que le corps), sans cheveux dessous ; planches faites
      depuis l'icône du wiki : vérifier le placement (centré, sur le visage)
- [ ] 13 trophées (rareté Blue, 1 pièce d'or, pile de 9999) : se posent sur un mur en 3 × 3, image du wiki agrandie à
      la tuile, reviennent en objet quand on les casse ; « Trophy » sur la carte
- [ ] Butin : masques 1 sur 7 (Derellect et Hypnos 2 sur 7), trophées 1 sur 10 (Goozma et Hypnos : toujours, valeurs de
      la page) ; John/Jane Wulfrum Mask (1 sur 7, butin normal et sac) et Trophy (1 sur 10) par le second inventeur tué ;
      Starborn Moth Trophy 1 sur 10
- [ ] The Starborn Moth (Lore) et Profusion (Lore) se fabriquent au Bookcase (trophée + 10 Conquest Fragment)

## 132. Lot du 04/12 (102) : Profaned Core Fragment

`/wikigive Profaned Core Fragment`

- [ ] Lâché par Providence au premier kill ; rareté PureGreen, sans valeur, infobulle de la page (« ...and surprisingly
      petty spite. »)
- [ ] Inutilisable avant Providence et une fois déjà utilisé dans le monde ; utilisé : le fragment monte en tournant et
      en brillant 1,5 s, éclate en poussière dorée et le Profaned Birb apparaît là (« Providence has arrived! »), puis
      emménage dans une maison libre ; pas de second Birb s'il est déjà là (le fragment est quand même consommé)
- [ ] Sans le fragment, le Birb arrive quand même après Providence, mais après sa mort il ne revient plus tant que le
      fragment n'a pas été utilisé

## 133. Lot du 04/12 (103) : Scramodogen

`/wikispawn Scramodogen`

`/wikigive Scramodogen's Soul, Cryo Key`

- [ ] Invocation : la Cryo Key s'utilise aussi dans la forêt en surface (hors neige) une fois Cryogen, Pathogen et Pyrogen
      vaincus, et fait apparaître Scramodogen (dans la neige : toujours Cryogen ; ailleurs ou avant : rien)
- [ ] Noyau vert de 15 000 PV (toutes difficultés), 45 de défense, anneau d'éclats tournant = bouclier de 500 PV à briser
      d'abord (le noyau est invulnérable tant qu'il tient) ; phase 1 : vole lentement au-dessus du joueur, 3 éclats en
      éventail (45 dégâts) toutes les 1,5 s
- [ ] Bouclier brisé (rugissement) : plus rapide, 5 flammes vertes (60, On Fire! 4 s) par seconde, anneau de 12 éclats
      toutes les 3 s ; sous 5 000 PV : un peu plus petit, tourne vite, 3 ruées puis pause, 3 cartes (100) qui suivent un
      peu le joueur toutes les 50 images
- [ ] Butin : Scramodogen's Soul (+40 PV max, ailes vertes des Leaf Wings qui tiennent 15 s, pas de dégâts de chute et
      poussière verte en tombant ; clic droit : « this soul is special a green esscence you feel », sans être consommée)
- [ ] Taming (proposition) : sans le frapper, le mener dans la Jungle en surface (3 s Full Fandom, plus en Calamity++)

## 134. Lot du 04/12 (104) : Supreme Cryogen

`/wikispawn Supreme Cryogen`

`/wikigive Cryo Key`

- [ ] Invocation : Cryo Key dans la neige, la nuit, après le Moon Lord et une fois le Genesis event fini (Elemental
      Ending) ; avant, la Cryo Key fait toujours venir Cryogen
- [ ] À l'arrivée : « Supreme Cryogen calls upon its clones! », Pathogen et Scramodogen arrivent ensemble ; Supreme
      Cryogen (ancien Cryogen, grand, translucide tant qu'il est invulnérable) reste au-dessus du joueur et lâche des
      anneaux de 8 éclats ; ses 4 éclats tournent autour de lui sans pouvoir être brisés
- [ ] Les deux clones morts : « Supreme Cryogen awakens! », les 4 éclats (25 000 PV chacun) se brisent ; il tire des
      éventails de 5 éclats qui accélèrent et des anneaux de 16 ; plus d'éclats : il devient vulnérable et vole très vite
      (5 ruées en semant des éclats de côté, anneau de 20, pause)
- [ ] {{dv|110 000|130 000|140 880}} PV ; Frostburn au contact et aux éclats ; butin : Soul of Cryogen, Cryogenic Staff,
      Super Healing Potion, ~150 pièces d'or ; premier kill : « Achievement unlocked: Its Freezing »
- [ ] Taming (proposition) : sans le frapper, le mener dans l'Underworld

## 135. Lot du 04/12 (105) : Baron Strait

`/wikievent baron strait` (côté de l'Océan le plus proche ; dans un monde de test)

- [ ] Message « The ocean has been overtaken by the Baron Strait! » ; tout l'Océan de ce côté (380 blocs depuis le bord,
      jusqu'à 80 blocs sous la surface) : sable → Baronsand, roche/terre/grès/coquillages/corail → Brinerack ; colonnes de
      Tanzanite Glass (2 de large, 8 à 24 de haut) sur le fond de la mer ; poches de Baron Brine dans le fond ; contre le
      bord du monde, 16 colonnes en bandes de 2 (plaques, Brinerack, verre) du milieu du ciel jusqu'au fond
- [ ] Dans le biome : nom « Baron Strait », musique de l'Océan ; rien d'autre (« no functional purpose »)
- [ ] En vrai : Duke Fishron qui arrive à moins de 45 blocs du bord du monde crée le biome de ce côté (une fois par côté)

## 136. Lot du 04/12 (106) : Garon

`/wikispawn Garon`

`/wikigive Delicious Worm, Delicious Meat, Garon Trophy`

- [ ] Calamity++ : Delicious Worm (appât 50 %) au Cooking Pot (Master Bait + Delicious Meat) ; pêcher avec dans le Baron
      Strait (`/wikievent baron strait`) fait venir Garon ; Full Fandom : pas de Delicious Worm (Garon par commande)
- [ ] Arrivée : rugissement, deux piliers d'acide verts à 218,75 blocs de chaque côté (187,5 en Revengeance) : les toucher
      fait très mal (+ Dragon Acid) ; en sortir ou monter à plus de 660 blocs (555 Rev) : Garon rougit, va 1,6 fois plus
      vite et fait 5 fois plus de dégâts
- [ ] Sous-phase 1 : 2 charges, ligne de 9 Acid Bombs (lentes puis accélèrent, suivent mal), charge, charge rapide (1 s
      immobile + rugissement, 40 % de réduction de dégâts, puis deux fois plus vite), 2 Acid Tornadoes en diagonale qui
      deviennent des Fishnadoes au sol ou après 1 s
- [ ] Sous-phases 2 et 3 (75 % / 62,5 % en normal) : bullet hell en cercle au-dessus du joueur (anneaux d'Acid Dust avec
      ouvertures, en étoile en sous-phase 3, pas de dégâts au contact), anneau d'Acid Dust qui file vers l'ancienne position
      du joueur, tornade qui suit le joueur (Garnado sur lui), éventails de 7 tirs (« Gun »)
- [ ] Phase 2 sous 55 % (« The air is getting fishier around you. ») : grosse tornade, mur de Fish Dust en vol horizontal,
      Acidballs qui tombent et relancent 3 boules ; sous-phases 5 et 6 (27,5 % / 13,8 %) : charges rapides, téléportations
      avant les charges en 6 ; Expert : 3 grands anneaux d'Acid Dust au début des sous-phases 4 à 6 ; Revengeance : 7e
      sous-phase (11 %) téléportation sur le côté, 2 charges rapides, bullet hell
- [ ] Manger une Delicious Meat pendant le combat : message, 5 s où Garon et les joueurs sont invulnérables, il ne fait
      rien et regagne 5 % de sa vie ; une seule fois par combat
- [ ] Mort : anneau de 24 Acid Bombs qui s'éloignent puis explosent ; butin de l'infobox (Garon Scale Fragment, Drew's Fins,
      Omega Healing Potion, Garon Trophy 10 %...) ; Dragon Acid : perte de vie et -15 % de vitesse
- [ ] Taming (proposition) : lui jeter 10 Delicious Meat qu'il mange, sans le frapper

## 137. Lot du 04/12 (107) : bannières des ennemis du mod

`/wikigive Ogsculian Burrower Banner, Armored Digger Banner, Sun Bat Banner, Wulfrum Slime Banner, Angry Dog Banner`

`/wikigive Ogscule`

- [ ] 17 bannières (Angry Dog, Aquatic Parasite, Aquatic Seeker, Armored Digger, Blighted Eye, Chasm Beast, Cosmic Elemental,
      Ogsculian Burrower, Parasea, Phantom Debris, Sand Tortoise, Sea Urchin, Side Mollusk, Sun Bat, Wulfrum Mine, Wulfrum
      Pylon, Wulfrum Slime) : infobulle « Nearby players get a bonus against: X », se posent sous un bloc ou une plateforme
      (1 × 3, se balancent au vent), image posée correcte (Chasm Beast, Ogsculian Burrower, Side Mollusk et Wulfrum Mine :
      icône agrandie, pas d'image posée sur le wiki) ; cassées, redonnent la même bannière
- [ ] Posée : le buff Banner apparaît et liste l'ennemi ; plus de dégâts contre lui et moins de dégâts reçus de lui
- [ ] Tuer 50 fois un de ces ennemis lâche sa bannière (l'Armored Digger : n'importe quel segment compte, une fois par ver)
- [ ] Ogscule : se fabrique au Solidifier avec une Ogsculian Burrower Banner (recette du wiki, jusqu'ici introuvable)

## 138. Lot du 04/12 (108) : bordures des blocs du wiki

`/wikigive Arsenic Ore, Chaotic Brick, Aeroplate, Brinerack, Baronsand, Compressed Mana`

- [ ] Les blocs posés ont des bordures sur les côtés à l'air (comme sur l'image « placed » de leur page) : bloc seul, ligne,
      colonne, coins, trou au milieu d'un mur de blocs ; les côtés collés à un autre bloc du même type n'en ont pas ;
      pentes et demi-blocs s'affichent sans trou (Brinerack et Baronsand du Baron Strait aussi, `/wikievent baron strait`)

## 139. Lot du 04/12 (109) : The Big Cheese

`/wikigive Cheese, Deep Brie, Gouda Job` puis `/wikispawn The Big Cheese`

- [ ] Calamity++ : jeter un Cheese dans l'eau de la couche la plus profonde de l'Abyss (Voidstone) : il devient du Deep
      Brie (même nombre, poussière bleue) ; avec 5 Deep Brie sur soi et une maison libre, The Big Cheese emménage
- [ ] Full Fandom : pas de Deep Brie (le Cheese ne change pas), The Big Cheese ne vient jamais (seulement par commande)
- [ ] PNJ : nom parmi Max, Alfa, Zech, Wallace, Colby, James, Jack, Gromit, Jeff, dave. ; bruit de bouche quand on le frappe ;
      répliques selon la Party Girl, la nuit (après Astrum Aureus), pluie, orage, vent, Blood Moon, fête, cimetière
- [ ] Boutique : Cheese 5 or ; Deep Brie 3 or seulement dans l'Abyss (Calamity++) ; Gouda Job 40 or après la Boss Rush
      (infobulle « it's a job that's a gouda job... ») ; se défend à l'épée (80 dégâts) contre les ennemis proches

## 140. Lot du 04/12 (110) : bordures des murs du wiki

`/wikigive Abandoned Bronze Wall, Aeroplate Wall, Chaotic Brick Wall, Mossy Gravel Wall, Reinforced Acidplate Wall`

- [ ] Murs posés : bordure (contour sombre, orange pour Chaotic Brick) sur les côtés à l'air, comme l'image « placed » de
      leur page ; pas de bordure entre deux murs du même type ; mur seul, ligne, colonne, trou au milieu

## 141. Lot du 04/12 (111) : éléments des segments de vers

`/wikispawn Desert Scourge`

- [ ] Desert Scourge : la tête prend plus de dégâts des armes Stab, le corps et la queue des armes Slash (infobulle des
      éléments / chiffres de dégâts) ; idem pour les autres vers dont la page a une infobox par segment (Aquatic Scourge,
      The Devourer of Gods, XM-05 Thanatos, Oarfish, Sea Serpent, Gulper Eel, Eidolon Wyrm, Armored Digger...)
- [ ] Éléments aussi sur Cataclysm / Catastrophe (Supreme Calamitas), les Profaned Guardians et les gardiens de Providence ;
      l'arme de Spy « Gods' Paranoia » s'appelle maintenant **God's Paranoia** (éléments Magic, Cold, Stab)

## 142. Lot du 04/12 (112) : butin des PNJ nommés autrement en jeu

`/wikispawn Goblin Warlock` (Goblin Army) ; Profaned Guardians ; The Perforators

- [ ] Goblin Warlock : Burning Strife et The First Shadowflame (20 %, 33 % en Expert), comme le « Goblin Summoner » du wiki
- [ ] Profaned Guardians : butin de leur page sur le Guardian Commander (Profaned Core 90 %, Warbanner of the Sun 2 %...) ;
      The Perforator Hive : butin de la page The Perforators ; Catastrophe : 100 à 260 Catastrophe Clay Ore

## 143. Lot du 04/12 (113) : butin des boss en plusieurs PNJ

`/wikispawn Retinazer` puis `Spazmatism` ; `/wikispawn The Leviathan` puis `Anahita`

- [ ] The Twins : Arbalest (10 %) ne peut tomber qu'au moment où le second œil meurt, jamais au premier
- [ ] Leviathan and Anahita : butin de la page (Crocodile Scale...) au dernier des deux tués, une seule fois

## 144. Lot du 04/12 (114) : Flame Cube

Lot du 04/12 (114) : Flame Cube, Exo Box, Plague Station

- [ ] Flame Cube : Brimthrone volant (51 mph au chronomètre par axe, 62 en diagonale) ; Maj gauche (Exo Chair Speed Up)
      maintenue : accélère sans fin ; toucher un bloc au-delà de 80 mph tue. Exo Box au Brimstone Locus → Flame Cube
- [ ] **Correction** Plague Station : 51 mph au chronomètre (la vitesse avait été doublée par erreur)

## 145. Lots du 04/12 (115, 117) : noms Hiveling, Jungle Dragon, Yharon et Crown Jewel

`/wikispawn Hive` (Astral Infection souterraine) ; Jungle Dragon Egg

- [ ] Les petites créatures de la Hive s'appellent **Hiveling** (plus « Hive (Enemy) ») ; Yharon s'affiche
      **Jungle Dragon, Yharon** (avec la virgule) dans la barre de vie et le message d'arrivée

## 146. Lot du 04/12 (118) : butin de The Magnificent Lightning Avian

- [ ] Full Fandom : le Dragonfolly lâche toujours son masque (14 %), son trophée (10 %) et son lore au premier kill
- [ ] (lot 119) Genesis (arme magique de Calamity) : infobulle « Elements: Magic »
- [ ] (lot 120) Slime God (les deux slimes et le noyau) et Cataclysm de Calamitas : faiblesses et résistances affichées ;
      Cataclysm de Calamitas et de Supreme Calamitas : affinités différentes

## 147. Lot du 04/12 (121) : Plague Emperor

`/wikispawn Plague Emperor` (Jungle, après le Moon Lord)

- [ ] Immobile, sans dégâts de contact ; des Plague Seekers tournent autour et attaquent les ennemis proches qui ne sont
      pas de la Peste ; s'approcher à 10 blocs ou le frapper : il s'illumine en vert, les Seekers foncent sur le joueur,
      Plague Bees et roquettes à tête chercheuse ; Plague au contact ; butin (Luminite Bar, Plague Cell Canister...)

## 148. Lot du 04/12 (122) : Yggdrasil Ent

`/wikispawn Yggdrasil Ent` (Hallow ou Underworld, après le Moon Lord)

- [ ] Immobile ; le frapper (ou avoir une Bloody Vein équipée) : longues épines claires qui arrivent de hors de l'écran,
      Holy Flames au contact ; sous la moitié de sa vie, trois Crackling ; butin : Profaned Shard, Pearlwood...
- [ ] (lot 123) Crackling : invincibles tant que l'Ent vit, immobiles quand on les regarde, avancent quand on leur
      tourne le dos ; ils meurent une seconde après l'Ent ; plus de Crackling apparus seuls dans le Hallow

## 149. Lot du 04/12 (124) : IA des ennemis génériques

`/wikispawn Boar Cat` puis `Astral Head`, `Cuboid Curse`, `Diviner Valkyrie`, `Sand Tortoise`

- [ ] Boar Cat (et Frost Hog, Angry Dog) chargent comme une licorne ; Astral Head vole à travers les blocs comme une
      Meteor Head ; Cuboid Curse et Frost Imp se téléportent et lancent des sphères ; Diviner Valkyrie vole et tire des
      plumes ; Sand Tortoise roule en carapace. Animation correcte (pas de sprite figé ni découpé de travers)

## 150. Lot du 04/12 (125) : Clamitas

`/wikispawn Clamitas` (avant puis après le Hardmode)

- [ ] Fermé et sans dégâts ; au 5e coup il s'ouvre, debuff Clamity, seuls des Clams apparaissent et attaquent.
      Toutes les 4 s : téléportation au-dessus de soi puis chute avec un éventail de fléchettes, ou il se ferme et un
      mur de Hellblasts (avec un trou) arrive du bord de l'écran. En Hardmode, en plus : Gigablast qui tombe et éclate,
      ou deux Fireblasts de chaque côté. Butin : Brimstone Sword, Brimstone Slag (+ objets Hardmode)

## 151. Lot du 04/12 (126) : Aether Valkyrie (Cloud Elemental renommé)

`/wikigive Torrential Tear` (dans l'espace, avant le Hardmode)

- [ ] Le Cloud Elemental de Calamity s'appelle Aether Valkyrie (le buff de l'Eye of the Storm garde « Cloud Elemental ») ;
      la Torrential Tear utilisée dans l'espace en fait apparaître une ; 10 000 PV ; butin : Aerialite Ore, Storm Saber,
      Eye of the Storm. Universe Splitter : 18 000 dégâts

## 152. Lot du 04/12 (127) : Angry Dog et Wulfrum Pylon (PNJ de Calamity renommés)

`/wikispawn Angry Dog` puis `Wulfrum Pylon`

- [ ] Le Rimehound de Calamity s'appelle Angry Dog (charge, se met en boule sous la moitié de sa vie, Bleeding), sa
      bannière « Angry Dog Banner », la monture de la Tundra Leash « Angry Dog » ; la Wulfrum Amplifier s'appelle Wulfrum
      Pylon ; la frapper avec une pioche invoque toujours le Wulfrum Excavator. Plus de doublons génériques

## 153. Lot du 04/12 (128) : Chaotic Brick (Scoria Brick de Calamity)

`/wikigive Chaotic Brick, Chaotic Brick Wall`

- [ ] Ce sont les Scoria Brick de Calamity renommées (icône du wiki pour la brique) ; recette au Furnace et murs au Work
      Bench ; la La Ruga transforme toujours les blocs en Chaotic Brick

## 154. Lot du 04/12 (129) : Aquatic Seeker (ver de 2022)

`/wikispawn Aquatic Seeker` (avant puis après le Hardmode)

- [ ] Petit ver de 5 segments qui vole à travers les blocs vers le joueur, en boucles ; Venom et Bleeding au contact de
      la tête ; vie commune (69 PV en normal) ; bien plus rapide en Hardmode ; bannière au 50e

## 155. Lot du 04/12 (130) : Spiked Crimson Slime Spawn

`/wikispawn The Slime God` (frapper le Crimulan Slime God)

- [ ] Les slimes à piques s'appellent « Spiked Crimson Slime Spawn » (les autres restent « Crimson Slime Spawn ») ;
      plus de slime générique de ce nom qui apparaît ailleurs

## 156. Lot du 04/12 (131) : Phantom Debris

`/wikispawn Phantom Debris` (dans les cavernes)

- [ ] Pierre qui marche vers le joueur, très vite de loin puis de plus en plus lentement en approchant, lueur magenta ;
      monte les marches et saute les murs ; 120 / 240 PV avant le Moon Lord (1600 / 3200 après), War Cleave au contact ;
      lâche Ancient Bone Dust (et Phantoplasm après le Moon Lord) ; sa bannière s'obtient après 50 kills

## 157. Debug du 04/12 : Debug Stamina Disabler

`/wikigive Debug Stamina Disabler` (Revengeance, Metabolic Converter utilisé)

- [ ] Équipé : la jauge de Stamina disparaît et ne baisse plus (ennemis proches, Stylist...), une Panic Attack en cours
      s'arrête ; retiré : la jauge revient pleine et la mécanique reprend

## 158. Lot du 04/12 (132) : Astral Infection (debuff de Calamity selon sa page)

`/wikigive Astral Pike, Hide of Astrum Deus` ; `/wikispawn Aries` (inflige Astral Infection au contact)

- [ ] Joueur sous Astral Infection : -6 de défense dans les deux modes ; en Full Fandom, -10 PV/s (au lieu de -12) et
      -15 % de vitesse ; Hide of Astrum Deus : aucune perte de vie
- [ ] Ennemi sous Astral Infection : -37,5 PV/s comme avant, et 6 de défense en moins (dégâts un peu plus forts)

## 159. Lot du 04/12 (133) : armes refaites par Calamity, version 2.0.1.005 en Full Fandom

`/wikigive Magna Cannon, Speed Blaster, Overloaded Blaster, Meowthrower, Barinade, Gel, Wooden Arrow`

- [ ] Full Fandom : Magna Cannon magique (12 de mana), trois charges bleues superposées qui grossissent ; Speed Blaster :
      rafales de six balles de peinture sans munitions, pas de ruée au clic droit (tir silencieux comme en 2.0.1.005) ;
      Overloaded Blaster : cinq boulettes de slime en éventail, un rebond puis disparition, Slimed ; Meowthrower : flammes
      bleues (Frostburn) et roses (On Fire!) qui traversent et miaulent ; Barinade : une flèche, les Wooden Arrows
      deviennent des flèches électriques qui explosent (Electrified). Infobulles de la page
- [ ] Calamity++ : les cinq armes de Calamity 2.2.2, inchangées (Magna Cannon chargée, ruée du Speed Blaster...)

## 160. Lot du 04/12 (134) : lance-flammes refaits, version 2.0.1.005 en Full Fandom

`/wikigive Aurora Blazer, Cleansing Blaze, Shadethrower, Spark Spreader, Gel`

- [ ] Full Fandom : Aurora Blazer, une flamme astrale par tir qui trace une étoile et traverse les blocs (Astral Infection
      5 s) ; Cleansing Blaze, deux ou trois flammes violettes qui grossissent (God Slayer Inferno 4 s) ; Shadethrower,
      une flamme d'ombre courte qui traverse tout ; Spark Spreader, flammes orange qui traversent trois ennemis (On Fire!)
      et s'éteignent dans l'eau. Gel économisé : 60 / 90 / 66 / 70 %. Infobulles de la page
- [ ] Calamity++ : les quatre armes de Calamity 2.2.2, inchangées

## 161. Lot du 04/12 (135) : Elemental Eruption, God's Bellows, Terra Flameburster (portés, renommés par Calamity)

`/wikigive Elemental Eruption, God's Bellows, Terra Flameburster, Gel`

- [ ] Full Fandom : nos portages de 2.0.1.005 (sprites de l'époque) ; Elemental Eruption, gerbe de trois ou quatre
      flammes arc-en-ciel (Plague, Brimstone Flames, On Fire!, Frostburn) ; God's Bellows, longue flamme verte et
      violette ; Terra Flameburster, longue flamme verte (Cursed Inferno, On Fire!). Gel économisé 90 / 70 / 80 % ;
      recettes du wiki. Chromatic Eruption, Dead Sun's Wind et Wildfire Bloom n'existent pas
- [ ] Calamity++ : `/wikigive` donne les armes de Calamity (Chromatic Eruption, Dead Sun's Wind, Wildfire Bloom) sous
      les noms du wiki ; nos portages n'existent pas

## 162. Lot du 04/12 (136) : armes à feu refaites, version 2.0.1.005 en Full Fandom

`/wikigive Leviatitan, Sulphuric Acid Cannon, Fetid Emesis, Seadragon, Musket Ball`
`/wikigive Firestorm Cannon, Flare`

- [ ] Full Fandom : Leviatitan, jets d'eau à la place des balles de mousquet (un sur quatre vert, Poisoned et Venom 5 s),
      autres balles normales, pas de clic droit ; Sulphuric Acid Cannon, sans munitions, boules acides qui traversent
      les blocs, suivent les ennemis et s'y collent 2 s ; Fetid Emesis, mitrailleuse tenue normalement, de temps en temps
      un morceau pourri lent et collant (bruit de vomi) ; Seadragon, un tir sur deux un jet d'eau (ne consomme pas de
      balle), une roquette tous les 18 tirs qui éclate en éclats de feu ; Firestorm Cannon, une ou deux fusées qui
      traversent trois ennemis, clic droit gerbe de quatre ou cinq fusées plus lente. Munitions économisées : Fetid 40 %,
      Seadragon 50 %, Firestorm 70 % (vérifier que le stock baisse). Infobulles de la page
- [ ] Calamity++ : les cinq armes de Calamity 2.2.2, inchangées

## 163. Lot du 04/12 (137) : Animosity, Svantechnical, Pearl God, version 2.0.1.005 en Full Fandom

`/wikigive Animosity, Svantechnical, Pearl God, Musket Ball`

- [ ] Full Fandom : Animosity, clic gauche lent (balle à haute vélocité, ~580 % des dégâts), clic droit rafale de trois
      balles, la moitié des munitions économisée ; Svantechnical, flot de douze balles par usage plus une gerbe de deux ou
      trois balles qui part du curseur (s'il est en vue), clic droit maintenu : la vue se décale vers le curseur
      (lunette), 70 % de munitions économisées ; Pearl God, balle bleue qui éclate en onde de choc et soigne un peu,
      avec deux à six balles en éventail qui s'élargit, le septième tir : trois grosses ondes. Infobulles de la page
- [ ] Calamity++ : les trois armes de Calamity 2.2.2, inchangées

## 164. Lot du 05/12 (138) : Polaris Parrotfish, version 2.0.1.005 en Full Fandom

`/wikigive Polaris Parrotfish` (contre des ennemis qui font des dégâts : les mannequins ne donnent pas le buff)

- [ ] Full Fandom : lasers violets sans munitions ; un laser qui touche donne le buff Polaris Boost 3 s (défense +2,
      un peu de régénération) ; après 10 coups sans perdre le buff, lasers à spirale plus forts qui se divisent en
      éclairs bleus rebondissants ; après 20, lasers à tête chercheuse qui explosent ; être touché ou changer d'objet
      retire le buff et les paliers ; pas d'accélération près des ennemis. Infobulle de la page
- [ ] Calamity++ : l'arme de Calamity 2.2.2, inchangée (pas de Polaris Boost)

## 165. Lot du 05/12 (139) : Nullification Pistol, version 2.0.1.005 en Full Fandom

`/wikigive Nullification Pistol`

- [ ] Full Fandom : balle invisible rapide (traînée de poussière), sans munitions, pas de clic droit ; chaque ennemi
      touché (pas un boss ni le mannequin) grandit, rétrécit, fait plus ou moins de dégâts de contact, devient
      insensible ou très sensible au recul, ou gagne / perd 5 de défense. Infobulle de la page
- [ ] Calamity++ : l'arme de Calamity 2.2.2, inchangée

## 166. Lot du 05/12 (140) : Deathwind (porté, renommé par Calamity)

`/wikigive Deathwind, Wooden Arrow, Hellfire Arrow`

- [ ] Full Fandom : notre portage de 2.0.1.005 (sprite et lueur de l'époque) ; gerbe de quatre flèches, les flèches en
      bois deviennent des flèches de nébuleuse roses ou bleues (On Fire!, Frostburn), les autres font 80 % des dégâts ;
      lâché par le Devourer of Gods. Thread of Eradication n'existe pas
- [ ] Calamity++ : `/wikigive Deathwind` donne le Thread of Eradication de Calamity sous le nom du wiki ; notre portage
      n'existe pas

## 167. Lot du 05/12 (141) : Dragon's Breath, version 2.0.1.005 en Full Fandom

`/wikigive Dragon's Breath, Musket Ball`

- [ ] Full Fandom : fusil tenu normalement qui tire des balles (plus de gel) ; clic gauche, rafale de deux tirs : six
      balles en éventail régulier, puis six Dragon's Breath serrées (fumée, explosions, On Fire!), pause ; clic droit
      maintenu, tir automatique un peu plus lent qui mêle trois balles et trois Dragon's Breath, 80 % des dégâts ;
      66 % de munitions économisées. Infobulle de la page
- [ ] Calamity++ : le lance-flammes de Calamity 2.2.2, inchangé

## 168. Lot du 05/12 (142) : Hellborn et Flak Toxicannon, version 2.0.1.005 en Full Fandom

`/wikigive Hellborn, Flak Toxicannon, Musket Ball`

- [ ] Full Fandom : Hellborn, pistolet tenu normalement, trois balles (balles de mousquet explosives) ; un ennemi qui
      touche le canon pendant le tir : grosse explosion de flammes, On Fire!, puis dégâts / cadence / recul nettement plus
      élevés qui retombent en 10 s ; pas de compteur de tirs de Calamity ; Flak Toxicannon, sans munitions, ne tire que
      vers le haut (curseur dans un cône de 45° au-dessus du joueur) : obus verts qui retombent et éclatent au sommet,
      parfois en gouttes qui suivent les ennemis. Infobulles de la page
- [ ] Calamity++ : les deux armes de Calamity 2.2.2, inchangées

## 169. Lot du 05/12 (143) : Flak Kraken, version 2.0.1.005 en Full Fandom

`/wikigive Flak Kraken`

- [ ] Full Fandom : sans munitions ; maintenir le tir : le canon (sprite de 2.0.1.005) suit lentement le curseur et un
      réticule jaune tournant y apparaît, minuscule puis de plus en plus gros et fort (~8 s), qui blesse tout ce qu'il
      touche et suit le curseur ; relâcher : tout disparaît. Infobulle de la page
- [ ] Calamity++ : le lance-obus de Calamity 2.2.2 (roquettes), inchangé

## 170. Lot du 05/12 (144) : armes magiques, version 2.0.1.005 en Full Fandom

`/wikigive Downpour, Burning Sea, Primordial Earth, Wingman`

- [ ] Full Fandom : Downpour, jet d'eau en arc qui laisse tomber des gouttes et traverse 3 ennemis ; Burning Sea, tenu
      comme un livre, boule de feu qui tombe, rebondit 3 fois, traverse 2 ennemis (Brimstone Flames 2 s) et, dans l'eau, se
      change en 3 ou 4 flammes qui montent puis suivent les ennemis ; ne tire pas si le joueur est dans l'eau ; Primordial Earth,
      grand nuage de sable lent qui traverse les blocs et 4 ennemis, avec un petit nuage (~1 s) sur chaque ennemi touché ;
      Wingman, pistolet tenu (sprite actuel) qui tire 3 lasers superposés, détruits au premier ennemi. Infobulles des pages
- [ ] Calamity++ : les quatre armes de Calamity 2.2.2, inchangées

## 171. Lot du 05/12 (145) : armes magiques, version 2.0.1.005 en Full Fandom

`/wikigive Ion Blaster, Apoctosis Array, Purge Guzzler, Vitriolic Viper`

- [ ] Full Fandom : Ion Blaster et Apoctosis Array, pistolets tenus (sprites actuels, plus de clic droit) : boules rouges
      qui accélèrent et explosent (Brimstone Flames 2 s), grosses et fortes mana pleine, petites mana vide (moins avec
      Astral Injection) ; Purge Guzzler : trois rayons instantanés serrés (Holy Flames 3 s) qui traversent deux ennemis,
      petite explosion de feu sur chaque ennemi touché ; la mana est bien dépensée ; Vitriolic Viper : neuf crachats
      rapides et cinq crocs plus lents qui traversent trois ennemis (Sulphuric Poisoning 1 s / 3 s). Infobulles des pages
- [ ] Calamity++ : les quatre armes de Calamity 2.2.2, inchangées

## 172. Lot du 05/12 (146) : Primordial Ancient (2.0.1.005 en Full Fandom), Deathhail Staff (porté, renommé par Calamity)

`/wikigive Primordial Ancient, Deathhail Staff`

- [ ] Full Fandom : Primordial Ancient, énorme souffle de poussière animé (sprite de 2.0.1.005) qui traverse les blocs et
      cinq ennemis, avec de petits souffles en éventail ; Deathhail Staff (sprite de 2.0.1.005, lueur) : deux fois par
      usage, deux rayons de nébuleuse tombent du ciel vers le curseur (On Fire! 3 s, Frostburn 1,5 s, 8 ennemis au plus).
      Infobulles des pages ; le Hyperdeath Rift Scepter de Calamity est masqué
- [ ] Calamity++ : Primordial Ancient de Calamity 2.2.2 ; `/wikigive Deathhail Staff` donne le Hyperdeath Rift Scepter de
      Calamity sous le nom du wiki ; notre portage est masqué

## 173. Lot du 05/12 (147) : Thunderstorm (porté, renommé par Calamity)

`/wikigive Thunderstorm`

- [ ] Full Fandom : fusil magique (sprite de 2.0.1.005, 50 de mana) : tir invisible très rapide à traînée verte qui
      explose sur les blocs et les ennemis (cercle vert), et cinq petites balles qui tombent autour et traversent les
      blocs ~3 s ; infobulle « Make it rain » ; le Volterion de Calamity est masqué
- [ ] Calamity++ : `/wikigive Thunderstorm` donne le Volterion de Calamity sous le nom du wiki ; notre portage est masqué

## 174. Lot du 05/12 (148) : armes magiques, version 2.0.1.005 en Full Fandom

`/wikigive Sanguine Flare, Shadowbolt Staff, Viscera, Phantasmal Fury, Downpour, Shadecrystal Barrage`

- [ ] Full Fandom, un tir par usage (plus de rafales ni de pause) : Sanguine Flare, six à huit orbes rouges qui traversent
      les blocs et ondulent après 3 s (Brimstone Flames 2 s, +1 PV par ennemi) ; Shadowbolt Staff, rayon violet instantané
      qui rebondit 8 fois, plus fort à chaque rebond (+15 %) et ennemi (+10 %) ; Viscera, rayon rouge qui rebondit et
      traverse 9 fois et soigne de plus en plus (1 PV ×1,4 par rebond/ennemi) ; Phantasmal Fury, âme qui sème de petits
      fantômes à tête chercheuse et en libère 8 en éclatant ; Shadecrystal Barrage (149), un ou deux cristaux violets
      imprécis par tir (Frostburn 2 s) qui se brisent sur les blocs. Downpour : toujours le jet d'eau à gouttes (même projectile
      que le Storm Spray). Infobulles des pages
- [ ] Calamity++ : les cinq armes de Calamity 2.2.2, inchangées

## 175. Lot du 05/12 (150) : Plasma Rifle, version 2.0.1.005 en Full Fandom

`/wikigive Plasma Rifle`

- [ ] Full Fandom : clic gauche lent (40 images, 40 de mana) : tir invisible à traînée verte qui explose en une vingtaine
      de nuages toxiques verts ; clic droit rapide (8 images, 10 de mana) : traits de plasma ; sons de 2.0.1.005.
      Infobulle de la page
- [ ] Calamity++ : le Plasma Rifle de Calamity 2.2.2, inchangé

## 176. Lot du 05/12 (151) : boomerangs Rogue, version 2.0.1.005 en Full Fandom

`/wikigive Glaive, Blazing Star, Toxicant Twister` (piles pleines : 3 et 4)

- [ ] Full Fandom : Glaive et Blazing Star s'empilent (3 et 4) ; autant de boomerangs en vol que d'exemplaires dans la pile ;
      ils rebondissent sur les blocs puis reviennent, ou après 4 ennemis touchés. Frappe furtive : Glaive 80 % plus rapide
      qui traverse tout ; Blazing Star, toutes les étoiles de la pile d'un coup en éventail, 155 % des dégâts, traversent
      tout. Toxicant Twister : un boomerang qui ralentit puis fonce sur la cible la plus proche (un tiers des dégâts avant),
      traverse blocs et ennemis, revient après l'avoir touchée (Sulphuric Poisoning 3 s) ; frappe furtive (135 %) : vise plus
      vite et lâche du sable (Sulphuric Poisoning 2 s). Infobulles des pages
- [ ] Calamity++ : les trois armes de Calamity 2.2.2, inchangées

## 177. Lot du 05/12 (152) : armes Rogue, version 2.0.1.005 en Full Fandom

`/wikigive Star of Destruction, Molten Amputator`

- [ ] Full Fandom : Star of Destruction, une grosse étoile lente qui tourne, traverse les blocs et éclate au bout de 5 s
      (ou à son 16e coup) en éclairs à tête chercheuse qui explosent : un par coup porté, 4 au minimum, 16 en frappe
      furtive. Molten Amputator : faux qui revient vite, 2 globes de lave par ennemi touché (ils tombent et restent au sol
      3 s), frappe furtive : un globe toutes les 8 images en vol et 4 par ennemi ; le clic droit ne fait rien (plus de
      « focus » qui vide la furtivité). Infobulles des pages
- [ ] Calamity++ : les deux armes de Calamity 2.2.2, inchangées (clic droit de la Molten Amputator compris)

## 178. Lot du 05/12 (153) : armes Rogue, version 2.0.1.005 en Full Fandom

`/wikigive Spear of Destiny, Exorcism, Cinquedea`

- [ ] Full Fandom : Spear of Destiny, trois lances (les deux extérieures visent fort les ennemis, celle du centre est une
      Ichor Spear droite), Ichor 2 s, traversent une fois ; frappe furtive : les trois visent, traversent les blocs et
      deux ennemis de plus, lueur dorée. Exorcism : croix qui tombe, de plus en plus lumineuse et forte, et explose en éclair
      (plus fort près du centre) ; frappe furtive : chargée d'emblée, 4 à 6 étoiles tombent du ciel. Cinquedea : dague qui
      file puis tombe, traverse un ennemi ; frappe furtive : vise les ennemis proches après en avoir touché un. Infobulles
      des pages
- [ ] Calamity++ : les trois armes de Calamity 2.2.2, inchangées

## 179. Lot du 05/12 (154) : armes Rogue, version 2.0.1.005 en Full Fandom

`/wikigive Meteor Fist, Deep Wounder`

- [ ] Full Fandom : Meteor Fist, poing qui accélère, retombe un peu et explose (On Fire! 2 s) ; frappe furtive : sans
      gravité, rebondit d'ennemi en ennemi jusqu'à 4 fois. Deep Wounder : hachette qui tourne, traverse les ennemis et se
      brise sur les blocs (Armor Crunch, Marked for Death 2 s) ; frappe furtive 50 % plus rapide, traîne d'eau qui tombe,
      Crush Depth en plus. Infobulles des pages
- [ ] Calamity++ : les deux armes de Calamity 2.2.2, inchangées

## 180. Lot du 05/12 (155) : armes Rogue, version 2.0.1.005 en Full Fandom

`/wikigive Cranium Smasher, Contaminated Bile`

- [ ] Full Fandom : Cranium Smasher, disques qui tombent et roulent sur le sol, traversent 4 ennemis ; un lancer sur 5
      est un disque explosif (explose au premier contact) ; frappe furtive : disque qui explose sur chaque ennemi touché,
      en traverse 9 et explose sur les blocs. Contaminated Bile : flacon qui file droit puis tombe, éclate en nuage de
      bile verte (Irradiated 3 s) ; frappe furtive : nuage plus grand et plus long. Infobulles des pages
- [ ] Calamity++ : les deux armes de Calamity 2.2.2, inchangées

## 181. Lot du 05/12 (156) : armes Rogue, version 2.0.1.005 en Full Fandom

`/wikigive Scourge of the Desert, Stormfront Razor`

- [ ] Full Fandom : Scourge of the Desert, javelot qui accélère à l'horizontale et traverse 2 ennemis ; frappe furtive :
      sable en traîne, traverse jusqu'à 19 ennemis et gagne +20 % de dégâts par ennemi touché (+200 % au plus). Stormfront
      Razor : dague animée qui traverse 4 ennemis et lâche quelques étincelles qui tombent ; frappe furtive 60 % plus
      rapide, une pluie d'étincelles. Infobulles des pages
- [ ] Calamity++ : les deux armes de Calamity 2.2.2, inchangées

## 182. Lot du 06/12 (157) : armes Rogue, version 2.0.1.005 en Full Fandom

`/wikigive Brackish Flask, Duststorm in a Bottle`

- [ ] Full Fandom : Brackish Flask, flacon lancé en cloche qui éclate en nuage d'eau et 8 jets d'eau saumâtre qui
      éclatent à leur tour en nuages (Venom + Poisoned 5 s) ; frappe furtive : une lance d'Atlantis pousse vers le haut à
      travers les blocs (Venom + Poisoned 10 s). Duststorm in a Bottle : clic simple (plus de charge), bouteille lancée en
      cloche qui éclate en 20 à 30 nuages de sable qui dérivent à travers les blocs et s'effacent en 2 s environ ; la
      furtivité se recharge normalement en la tenant ; frappe furtive : deux fois plus de nuages, plus durables.
      Infobulles des pages
- [ ] Calamity++ : Whitewater (sous le nom Brackish Flask) et Duststorm in a Bottle de Calamity 2.2.2, inchangés

## 183. Lot du 06/12 (158) : Slick Cane, version 2.0.1.005 en Full Fandom

`/wikigive Slick Cane`

- [ ] Full Fandom : canne balayée devant le joueur, touche très souvent (ignore l'invulnérabilité) ; chaque coup sur un
      ennemi qui vaut quelque chose fait tomber des pièces (50 argent au plus par coup) ; frappe furtive : parfois 1 à 3
      or en plus ; pas de bonus de vitesse en la tenant. Infobulle de la page. Le Bandit la vend 25 or en Hardmode
- [ ] Calamity++ : Walking Cane de Calamity 2.2.2 (sous le nom Slick Cane, +20 % de vitesse), vendue elle aussi par le
      Bandit 25 or en Hardmode

## 184. Lot du 06/12 (159) : Equanimity, version 2.0.1.005 en Full Fandom

`/wikigive Equanimity`

- [ ] Full Fandom : disque lancé très vite qui traverse tout, revient en touchant un bloc ou au-delà de 600 px
      (Confused 0,5 s) ; à l'aller, 2 ou 3 éclats de lumière qui retombent sur chaque ennemi touché ; au retour, éclats
      d'ombre qui visent les ennemis ; frappe furtive : les deux sortes d'éclats à chaque fois. Infobulle de la page
- [ ] Calamity++ : Equanimity de Calamity 2.2.2, inchangée

## 185. Lot du 06/12 (160) : Profaned Partisan, version 2.0.1.005 en Full Fandom

`/wikigive Profaned Partisan`

- [ ] Full Fandom : lance très rapide à traînée jaune qui traverse 5 ennemis et explose contre un bloc ou au 5e ennemi
      (Holy Flames 3 s partout) ; frappe furtive : de petites lances l'accompagnent, rebondissent sur le premier bloc ou
      ennemi puis visent les ennemis proches. Infobulle de la page
- [ ] Calamity++ : Profaned Partisan de Calamity 2.2.2, inchangée

## 186. Lot du 06/12 (161) : Shard of Antumbra, version 2.0.1.005 en Full Fandom

`/wikigive Shard of Antumbra 50`

- [ ] Full Fandom : javelots consommables (pile de 9999) lancés loin avant de retomber, traversent tout en perdant la
      moitié de leurs dégâts à chaque ennemi, un sur deux retombe en objet ; frappe furtive (150 %) : sème des étoiles
      qui avancent lentement puis visent les ennemis. Infobulle de la page
- [ ] Calamity++ : Shard of Antumbra de Calamity 2.2.2, inchangé

## 187. Lot du 06/12 (162) : Sealed Singularity, version 2.0.1.005 en Full Fandom

`/wikigive Sealed Singularity`

- [ ] Full Fandom : clic simple (plus de charge), flacon qui tourne, ralentit et se brise (bloc, ennemi ou au bout de
      3 s) en trou noir animé qui attire les ennemis proches pendant 5 s, plus 3 éclats qui retombent ; la furtivité se
      recharge normalement en le tenant ; frappe furtive : trou noir de 8 s qui attire de plus loin et plus fort.
      Infobulle de la page
- [ ] Calamity++ : Sealed Singularity de Calamity 2.2.2, inchangée

## 188. Lot du 06/12 (163) : Phantasmal Ruin, version 2.0.1.005 en Full Fandom

`/wikigive Phantasmal Ruin`

- [ ] Full Fandom : lance fantôme (ancien sprite) qui traverse les blocs et sème régulièrement des âmes perdues grises
      qui flottent, s'arrêtent sur les blocs et visent les ennemis après 1/2 s ; à l'impact, 0 à 4 esprits violets qui
      reviennent vers le joueur s'il s'éloigne puis visent les ennemis ; frappe furtive : des clones bleus translucides de
      la lance, à tête chercheuse, à la place des âmes. Infobulle de la page
- [ ] Calamity++ : Phantasmal Ruin de Calamity 2.2.2, inchangée

## 189. Lot du 06/12 (164) : Supernova, version 2.0.1.005 en Full Fandom

`/wikigive Supernova`

- [ ] Full Fandom : clic simple (plus de charge, le clic droit ne fait rien), bombe (ancien sprite) qui retombe et
      explose au contact d'un bloc ou d'un ennemi : grande explosion arc-en-ciel animée (≈ 25 blocs de diamètre, touche
      plusieurs fois), 3 ou 4 pointes multicolores et 6 traînées d'énergie qui ralentissent puis foncent sur les ennemis
      (ou disparaissent s'il n'y en a pas) ; débuffs Exo Freeze, Holy Flames, Frostburn, On Fire! ; la furtivité se
      recharge normalement en la tenant ; frappe furtive : énergies semées tout au long du vol. Infobulle de la page
- [ ] Calamity++ : Supernova de Calamity 2.2.2, inchangée

## 190. Lot du 06/12 (165) : Eclipse's Fall, version 2.0.1.005 en Full Fandom

`/wikigive Eclipse's Fall`

- [ ] Full Fandom : javelot rapide (ancien sprite) qui traverse ennemis et blocs ; chaque coup fait tomber 3 à 5 petites
      lances qui visent brièvement un ennemi proche s'il n'est pas derrière des blocs et explosent ; frappe furtive : le
      javelot se plante dans le premier ennemi pendant 10 s (sans le frapper de nouveau) et fait tomber 1 ou 2 lances
      toutes les ~1/6 s. Infobulle de la page
- [ ] Calamity++ : Eclipse's Fall de Calamity 2.2.2 (fragments de lumière), inchangée

## 191. Lot du 06/12 (166) : Dynamic Pursuer, version 2.0.1.005 en Full Fandom

`/wikigive Dynamic Pursuer`

- [ ] Full Fandom : disque rapide qui revient au premier coup, sur un bloc ou après ~0,4 s, lentement puis de plus en
      plus vite ; au retour, éclairs bleus vers l'ennemi le plus proche (30 blocs), d'autant plus fréquents qu'il va
      vite, qui touchent tout autour d'eux en disparaissant ; frappe furtive (beaucoup moins de dégâts) : ricoche d'ennemi
      en ennemi en lançant des éclairs, grosse explosion de plasma au 4e coup, puis au retour deux lasers rouges au
      hasard avec les éclairs (le disque s'arrête un instant à chaque salve). Infobulle de la page
- [ ] Calamity++ : Dynamic Pursuer de Calamity 2.2.2, inchangé

## 192. Lot du 06/12 (167) : Elephant Killer, version 2.0.1.005 en Full Fandom

`/wikigive Elephant Killer, Magnum Rounds`

- [ ] Full Fandom : pistolet tenu en main (sans classe, sans furtivité) qui tire une Magnum Round par coup (balle rapide
      qui ne traverse pas, + 1,33 % des PV max de la cible) ; clic droit sans effet ; pendant un combat de boss, 3 tirs
      seulement jusqu'à sa défaite ; l'Arms Dealer vend les Magnum Rounds quand on l'a dans l'inventaire. Infobulle de
      la page
- [ ] Calamity++ : Elephant Killer de Calamity 2.2.2 (arme Rogue lancée), inchangé ; l'Arms Dealer ne vend pas de
      Magnum Rounds pour lui

## 193. Lot du 06/12 (168) : Abyss Blade et Depth Crusher, versions 2.0.1.005 en Full Fandom

`/wikigive Abyss Blade, Depth Crusher`

- [ ] Full Fandom : Abyss Blade = épée qu'on balance (plus d'épée lancée), qui tire un trident bleu court qui explose
      (bloc ou fin de course) ; épée et trident infligent Crush Depth ; infobulle de la page
- [ ] Full Fandom : Depth Crusher = marteau qu'on balance (70 %), gouttes d'eau, Crush Depth 3 s ; clic droit : frappe
      sans casser les murs ; infobulle de la page (débuff annoncé : Crush Depth)
- [ ] Calamity++ : les deux armes lancées de Calamity 2.2.2, inchangées

## 194. Lot du 06/12 (169) : Basher, version 2.0.1.005 en Full Fandom

`/wikigive Basher`

- [ ] Full Fandom : épée ordinaire qu'on balance en continu (plus de massue tenue qui va et vient, plus de clic droit),
      Irradiated 5 s au toucher ; aucun projectile tenu n'apparaît en la tenant. Infobulle de la page
- [ ] Calamity++ : Basher de Calamity 2.2.2, inchangé

## 195. Lot du 06/12 (170) : Fallen Paladin's Hammer et Galaxy Smasher, versions 2.0.1.005 en Full Fandom

`/wikigive Fallen Paladin's Hammer, Galaxy Smasher`

- [ ] Full Fandom : Fallen Paladin's Hammer = marteau lancé en rafale qui tourne, traverse blocs et ennemis et revient
      vite (courte portée) ; à chaque coup Brimstone Flames et petite explosion de feu (On Fire!) ; infobulle de la page
- [ ] Full Fandom : Galaxy Smasher = marteau violet (ancien sprite) très rapide, même trajet ; à chaque coup God Slayer
      Inferno, gerbe de poussière violette, explosion sonore et 5 lasers qui convergent sur la cible ; infobulle de la page
- [ ] Calamity++ : les deux marteaux de Calamity 2.2.2, inchangés

## 196. Lot du 06/12 (171) : Feralthorn Claymore et Mantis Claws, versions 2.0.1.005 en Full Fandom

`/wikigive Feralthorn Claymore, Mantis Claws`

- [ ] Full Fandom : Feralthorn Claymore = à chaque coup, deux piliers d'épines poussent du sol de part et d'autre du
      joueur (plus d'épine lancée depuis l'ennemi), Venom 5 s ; infobulle de la page
- [ ] Full Fandom : Mantis Claws = griffes qu'on balance très vite, de près (plus de projectile tenu ni de clic droit),
      petite explosion sans dégâts à chaque coup, pas de débuff annoncé ; infobulle de la page
- [ ] Calamity++ : les deux armes de Calamity 2.2.2, inchangées

## 197. Lot du 06/12 (172) : Greentide et Hellkite, versions 2.0.1.005 en Full Fandom

`/wikigive Greentide, Hellkite`

- [ ] Full Fandom : Greentide = épée sans projectile au clic ; à chaque coup, 3 dents vertes tombent du ciel vers le
      curseur (Poisoned et Venom 5 s), plus de rangées de dents autour de la cible ; débuffs annoncés : Poisoned, Venom ;
      infobulle de la page
- [ ] Full Fandom : Hellkite = grande épée qu'on balance (plus d'épée tenue qui va et vient ni de clic droit) ; à chaque
      coup, geyser de flammes rouges sur l'ennemi avec un second nombre de dégâts (100 % des dégâts de base), On Fire! 5 s ;
      infobulle de la page
- [ ] Calamity++ : les deux armes de Calamity 2.2.2, inchangées

## 198. Lot du 06/12 (173) : Mirror Blade, version 2.0.1.005 en Full Fandom

`/wikigive Mirror Blade`

- [ ] Full Fandom : épée qu'on balance (plus d'épée tenue ni de clic droit pour le bouclier d'éclats), autoswing ; chaque
      coup tire un éclat bleu qui accélère et s'incurve vers le joueur au bout d'1/2 s (un ennemi) ; frapper un ennemi
      avec la lame fixe les dégâts de l'arme à 180 + ses dégâts de contact (750 au plus ; ex. Devourer of Gods), visible
      dans l'infobulle ; plus de Nightwither annoncé ni de texte « Maj » ; infobulle de la page
- [ ] Calamity++ : l'arme de Calamity 2.2.2, inchangée

## 199. Lot du 06/12 (174) : Forbidden Oathblade, True Forbidden Oathblade, Devil's Devastation (2.0.1.005, Full Fandom)

`/wikigive Forbidden Oathblade, True Forbidden Oathblade, Devil's Devastation`

- [ ] Full Fandom, les trois : épées qu'on balance (plus de lame lancée, plus de posture au clic droit ni de cooldown
      Kill Mode), autoswing, poussière violette ; coup d'épée : On Fire! et Shadowflame ; coup critique : débuffs trois
      fois plus longs, explosion violette avec un second nombre de dégâts ; débuffs annoncés : On Fire!, Shadowflame ;
      infobulles de la page
- [ ] Forbidden Oathblade : grande épée (taille x1,5), une faux violette qui tourne, s'arrête sur les blocs et perce 3
      ennemis ; explosion critique = 2 x les dégâts (avec les bonus de mêlée)
- [ ] True Forbidden Oathblade : trois faux en éventail (moitié des dégâts chacune), lentes au départ puis accélèrent ;
      explosion critique = 2 x les dégâts de base
- [ ] Devil's Devastation : trois grandes faux rapides en éventail (un ennemi chacune) et trois fourches qui montent de
      sous l'écran vers le curseur en traversant les blocs (petite explosion de poussière) ; explosion critique = 4 x les
      dégâts de base
- [ ] Calamity++ : les trois armes de Calamity 2.2.2 (lames lancées, posture au clic droit), inchangées

## 200. Lot du 06/12 (175) : Gilded Proboscis, Insidious Impaler, Lacerator (2.0.1.005, Full Fandom)

`/wikigive Gilded Proboscis, Insidious Impaler, Lacerator`

- [ ] Full Fandom : Gilded Proboscis = lance classique (plus d'épée tenue ni de clic droit), +1 PV à chaque coup (pas sur
      un mannequin), poussière dorée ; ni Vermillion Flux ni ligne de dégâts critiques annoncés ; infobulle de la page
- [ ] Full Fandom : Insidious Impaler = lance lente (vitesse 5) qui, juste avant de revenir, lance un harpon (50 %) qui se
      plante dans l'ennemi ou un bloc puis explose ; Sulphuric Poisoning et Venom 6 s (lance et harpon), annoncés ;
      infobulle de la page
- [ ] Full Fandom : Lacerator = yoyo rapide sans scie de sang ni orbes de sang, durée infinie, portée 35 cases ; chaque
      coup accélère la régénération naturelle (comme rester immobile) ; plus de Laceration annoncée ; infobulle de la page
- [ ] Calamity++ : les trois armes de Calamity 2.2.2, inchangées

## 201. Lot du 06/12 (176) : Greatsword of Judgement, Greatsword of Blah (2.0.1.005, Full Fandom)

`/wikigive Greatsword of Judgement, Greatsword of Blah`

- [ ] Full Fandom, les deux : épées balancées normalement (plus de grand coup ralenti avec traînée, ni de vague tirée
      pendant le coup, ni d'étoiles ou de rayons du ciel au premier coup porté) ; infobulles de la page (5 lignes)
- [ ] Greatsword of Judgement : traînée blanche qui file vers un ennemi proche (perce tout) et lâche des orbes blanches
      de chaque côté ; au bout d'1 s, une pluie blanche tombe 10 s de l'endroit où elle a disparu (gouttes qui
      cherchent les ennemis à travers les blocs) ; un nouveau tir déplace la pluie (un seul nuage)
- [ ] Greatsword of Blah : épée arc-en-ciel qui clignote et file vers un ennemi (un seul coup), orbes arc-en-ciel de chaque
      côté ; à sa disparition, pluie arc-en-ciel pendant 20 s ; plus d'Elemental Mix annoncé
- [ ] Calamity++ : les deux armes de Calamity 2.2.2 (Orderbringer), inchangées

## 202. Lot du 06/12 (177) : Crescent Moon, Evil Smasher (2.0.1.005, Full Fandom)

`/wikigive Crescent Moon, Evil Smasher`

- [ ] Full Fandom : Crescent Moon = fléau façon Solar Eruption (poignée, chaîne, bout) qui traverse les blocs,
      Nightwither ; il sème des lunes bleues qui tournent puis cherchent les ennemis (40 % des dégâts, Nightwither 3 s) ;
      plus de vagues de lunes ni de constellation ; infobulle de la page
- [ ] Full Fandom : Evil Smasher = grand marteau-épée (taille x2) qu'on balance (plus de coup chargé ni de Smashed Evil) ;
      chaque ennemi tué ajoute +10 % de dégâts, de vitesse et de recul (10 fois au plus, visible dans l'infobulle) ; changer
      d'objet remet à zéro, être touché retire un cran ; infobulle de la page (5 lignes)
- [ ] Full Fandom : en Hardmode, briser un autel démoniaque sur trois fait tomber un Evil Smasher (le Pwnhammer sacrifié sur
      un autel marche toujours)
- [ ] Calamity++ : les deux armes de Calamity 2.2.2, inchangées ; pas d'Evil Smasher sur les autels

## 203. Lot du 06/12 (178) : Excelsus (2.0.1.005, Full Fandom)

`/wikigive Excelsus`

- [ ] Full Fandom : épée qu'on balance (plus d'épée tenue ni de God Slayer Inferno) ; chaque coup lance trois lames
      tournoyantes (principale, bleue, rose, vitesses différentes) qui accélèrent, percent 3 ennemis et ralentissent en
      s'effaçant après le premier coup ou un bloc ; frapper un ennemi avec la lame fait jaillir 5 lasers roses retombants ;
      On Fire! et Frostburn annoncés ; infobulle de la page
- [ ] Calamity++ : Maw of Infinity de Calamity 2.2.2, inchangée

## 204. Lot du 06/12 (179) : Neptune's Bounty, Oblivion, Pandemic (2.0.1.005, Full Fandom)

`/wikigive Neptune's Bounty, Oblivion, Pandemic`

- [ ] Full Fandom : Neptune's Bounty = grande épée qu'on balance (plus de trident lancé ni d'Hadopelagic Pressure) ; tire
      un trident bleu qui perce tout et lâche vers le bas un petit trident toutes les 1/3 s (50 %, cherche les ennemis,
      explose en eau au contact) ; les tridents explosent sur les blocs ; Crush Depth 5 s à l'épée, 3 s aux tridents,
      annoncé ; infobulle de la page
- [ ] Full Fandom : Oblivion = yoyo à durée infinie (portée 25 cases) qui tire des lasers de soufre rouges (moitié des
      dégâts, Brimstone Flames 1 s) vers les ennemis proches ; plus de temps de recharge ; infobulle de la page
- [ ] Full Fandom : Pandemic = yoyo à durée infinie (portée 28 cases) qui lance des Plague Seekers (75 %) vers les
      ennemis proches ; Plague 4 s (yoyo), annoncé ; infobulle de la page
- [ ] Calamity++ : les trois armes de Calamity 2.2.2, inchangées

## 205. Lot du 06/12 (180) : The Mutilator, The Obliterator, Tumbleweed (2.0.1.005, Full Fandom)

`/wikigive The Mutilator, The Obliterator, Tumbleweed`

- [ ] Full Fandom : The Mutilator = grande épée (taille x1,5) qu'on balance (plus d'épée tenue, de jauge ni de
      Laceration) ; frapper un ennemi sous 20 % de vie : explosion de sang et 1 ou 2 cœurs (pendant un boss : 1 cœur une
      fois sur deux) ; infobulle de la page
- [ ] Full Fandom : The Obliterator = yoyo à durée infinie (portée 40 cases) entouré d'un halo, qui tire des lasers roses
      par ses quatre coins vers les ennemis proches (boss de préférence) ; On Fire! et Frostburn annoncés ; infobulle de la page
- [ ] Full Fandom : Tumbleweed = fléau classique (chaîne) qui revient sur un bloc ou au loin ; au premier ennemi touché, la
      chaîne casse et un buisson roule tout droit (8 ennemis, disparaît sur un bloc) ; dégâts affichés normaux (plus
      doublés) ; infobulle de la page
- [ ] Calamity++ : les trois armes de Calamity 2.2.2, inchangées

## 206. Lot du 06/12 (181) : Tyrant Yharim's Ultisword, True Tyrant's Ultisword (2.0.1.005, Full Fandom)

`/wikigive Tyrant Yharim's Ultisword, True Tyrant's Ultisword`

- [ ] Full Fandom : Tyrant Yharim's Ultisword = épée balancée qui tire une lame rouge (Blazing Phantom Blade) : ralentit
      jusqu'à s'arrêter, traverse les blocs, 5 coups, poursuit un peu les ennemis visibles (pas derrière un mur), On Fire!
      2 s ; l'épée inflige Poisoned et Venom (plus Hellfire) ; infobulle de la page
- [ ] Full Fandom : True Tyrant's Ultisword = une lame au hasard par coup : rouge (On Fire! 3 s), verte (Hyper Blade,
      poursuite forte, Cursed Inferno) ou jaune (Sunlight Blade, pas de poursuite, Holy Flames) ; mêmes débuffs d'épée
- [ ] Deux modes : Tyrant's Fury une fois sur deux en frappant avec l'épée (3 s / 5 s)
- [ ] Calamity++ : les armes de Calamity 2.2.2 (vagues tirées depuis le joueur), inchangées

## 207. Lot du 06/12 (182) : Starmada (2.0.1.005, Full Fandom)

`/wikigive Starmada, Fallen Star 99`

- [ ] Full Fandom : Starmada = canon tenu tant qu'on maintient le clic (plus de fusil à deux tirs ni de clic droit) ;
      salves de cinq projectiles au hasard (boule de plasma qui explose en grand, étoile astrale violette, comète, étoile
      tombée, étoile de la Starfury), un ennemi chacun ; cadence de plus en plus rapide, au bout de ~9 s anneau de
      poussière et bruit d'explosion ; une Fallen Star par salve ; infobulle de la page
- [ ] Full Fandom : comète = Frostburn et On Fire! (petite explosion) ; étoile astrale = Astral Infection
- [ ] Calamity++ : le Starmada de Calamity 2.2.2, inchangé

## 208. Lot du 06/12 (183) : Photoviscerator (2.0.1.005, Full Fandom)

`/wikigive Photoviscerator, Gel 999`

- [ ] Full Fandom : Photoviscerator = lance-flammes tenu normalement (plus de rayon tenu ; le réservoir dessiné dans le dos vient de Calamity) :
      flammes Exo (poussière violette, verte, parfois jaune) qui vont loin et traversent tout ; de temps en temps deux
      bombes de lumière qui ondulent jusqu'au curseur, y tournent puis éclatent (bloc, ennemi ou au bout de 3 s) en trois
      étincelles chercheuses ; Exo Freeze (ennemi immobile), Holy Flames, Frostburn, On Fire! ; ~1 Gel sur 10 consommé
- [ ] Full Fandom : clic droit = grappe invisible entourée de quatre fusées lumineuses, qui vire vers l'ennemi proche à
      travers les blocs et s'y colle (3 s) ; cadence fixe des deux tirs ; infobulle de la page
- [ ] Calamity++ : le Photoviscerator de Calamity 2.2.2, inchangé

## 209. Lot du 07/12 : objets renommés par le Fandom, War, Horseman of the Apocalypse

`/wikigive Vermillion Angel, Virid Vangar, War, Horseman of the Apocalypse`

- [ ] Full Fandom : une seule Vermillion Angel et un seul Virid Vangar dans la recherche (les nôtres : lance vermillon,
      gar dans le dos) ; Scarlet Devil et Virid Vanguard de Calamity introuvables (recettes et guide)
- [ ] Calamity++ : Vermillion Angel = la Scarlet Devil de Calamity (lance Gungnir, balles chercheuses), Virid Vangar = le
      Virid Vanguard de Calamity (haches et épées), sous les noms du wiki ; nos deux objets introuvables
- [ ] War, Horseman (épée courte rouge sang, l'Iron Shortsword teintée) : Full Fandom = ne s'utilise pas, infobulle
      « Has no known effect » ; Calamity++ = estoc rapide (666), War Cleave, 3 lames rouges tombent du ciel sur les
      ennemis proches quand un ennemi meurt ; jauge de Shortstrike. Recette dans les deux modes (Cosmic Anvil : Iron
      Shortsword, 13 Auric Bar, 17 Cosmilite Bar, 300 Bloodbath Dye)

## 210. Lot du 11/12 : armes « Mindustry » de l'Aquatic Hypercomputer

`/wikigive AAMG "Disperse", HPST "Malign", OPFT "Sublimate"`

- [ ] AAMG « Disperse » : tir continu très rapide de petites croix qui traversent les blocs ; dégâts bien plus forts sur
      un ennemi en l'air (×2,5) que posé au sol ; Eradication ; sans munitions
- [ ] HPST « Malign » : tenu, anneau rose animé autour du joueur, qui blesse les ennemis qui le touchent ; buff Malicious
      Ring (dégâts magiques et régénération doublés), aussi pour un autre joueur dans l'anneau ; utilisé (120 de mana),
      anneau au curseur qui suit la souris 2 s et tire des éclairs roses chercheurs (Eradication)
- [ ] OPFT « Sublimate » (gel) : long rayon rose qui traverse 8 blocs/ennemis ; clic droit : image verte dans la main,
      yeux et lueur verts, rayon vert 5× plus fort qui traverse tout, visée qui suit le curseur lentement ; après 10 s,
      Cyanocharge Cooldown 1 min (clic droit impossible). Recettes des trois à l'Aquatic Hypercomputer (fini)

## 211. Lot du 11/12 (2) : blocs inventés marqués « old content »

`/wikigive Skylac Crystal, Darksand, Reinforced Acidplate, Reinforced Noctiplate`

- [ ] Les quatre blocs se posent et se cassent (Skylac Crystal : pioche 250, pas aux explosifs, lumière bleue ; Darksand :
      pioche 350) ; l'Illuminal Crystalfish lâche 2-5 Skylac Crystal ; un nouveau Sky Abyss (`/wikiskyabyss` dans un
      monde neuf, après Umbrus) a des grappes de Skylac Crystal dans la pierre du fond

## 212. Lot du 11/12 (3) : tables et établis de Tales of the Aquatic

`/wikigive Skylac Table, Bronze Table, Meld Table, Shatterite Table, Skylac Work Bench, Bronze Work Bench`

- [ ] Ils se posent (table 3 × 2, établi 2 × 1) avec l'image du wiki, on peut marcher et poser des objets dessus ; ils
      comptent comme table pour une maison et comme Table / Work Bench pour fabriquer ; recettes : Bronze au Bronze
      Smelter, Skylac à l'Advanced Void Condenser, Meld/Shatterite au Work Bench (table) et à la main (établi)

## 213. Correction du 11/12 : schémas du Cyber Draedon

- [ ] Vaincu dans le Sunken Sea, le Cyber Draedon lâche le Schematic (Sunken Sea) ; dans l'Underworld après Providence,
      l'Encrypted Schematic (Underworld)

## 214. Lot du 12/12 : The Void (dimension, SubworldLibrary)

`/wikivoid entrance` (Cave Entrance du monde), puis clic droit ; dans The Void : `/wikivoid overgrowth|pools|cliffs|dark|nest|exit`

- [ ] Le mod demande SubworldLibrary et se charge ; un Cave Entrance existe dans les cavernes (y compris d'un ancien
      monde), caché dans la roche, indestructible (pioche, explosifs), visible avec Dangersense / Spelunker ; le clic droit
      génère puis ouvre The Void : on arrive devant son Cave Entrance, dans le noir ; son clic droit ramène devant celui
      du monde
- [ ] Zones : Overgrowth (Sallowrack couverte de Pale Moss, Glowflies), Rock Pools noyés avec des poches d'air, Cliffs
      (grand ravin, corniches, pointes ; Chasm Beast signalée comme créature rare), The pure dark (sable, maisons en ruine
      avec coffre, Angry Bones à 4 × PV), The Nest (grande salle vide) ; un chemin mène de l'arrivée au Nest
- [ ] Une torche, une bougie, un feu de camp posés s'éteignent au bout de 8 s ; un bloc lumineux posé se casse ; la lave
      et le shimmer versés durcissent ; le Magic Mirror ramène dans le monde principal ; on revient dans The Void sans
      qu'il soit regénéré (sauvegardé)
- [ ] Secretary (`/wikispawn Secretary` dans The Void) : grand ver pâle presque immobile ; miner un bloc loin de lui
      l'attire à toute vitesse vers ce bloc ; une torche en main en vue directe : il rugit et poursuit ; 1000 au contact,
      aucun debuff ne prend ; bannière

## 215. Lot du 12/12 (2) : Caelus et le Q.C.S.T.T.

`/wikigive Q.C.S.T.T., Bygone Chassis, Mana Screen Unit, Q.C.S.T.T. Power Supply` ; dans Caelus : `/wikicaelus structures 10`

Caelus refait d'après la section Structures de la page (12/12) : tester dans un **monde neuf** (un Caelus déjà créé garde
sa taille et ses anciennes structures).

- [ ] Un ennemi Wulfrum de Calamity lâche parfois une pièce ; le Q.C.S.T.T. se fabrique à l'Iron Anvil avec les sept
      pièces (et rien d'autre ne le fabrique) ; utilisé, il ouvre Caelus (génération), utilisé dans Caelus il ramène
- [ ] Caelus (aussi large que le monde, un peu moins haut) : arrivée sur un nuage en bas ; en montant, planétoïdes de
      minerai et de Life Crystal, météores (lave), comètes à traîne, étoiles ; un losange d'Aetherium plein de shimmer au
      centre, une grande station de Draedon vers les deux tiers (portes, lave, mobilier ; un Security Chest ouvert, les
      autres se referment avec « unlocks after ... ») ; gravité faible ; un objet lâché reste en l'air ; tomber tout en
      bas ou le Magic Mirror ramène au monde principal ; en revenant, de nouvelles structures sont apparues
- [ ] Au-dessus du nuage d'arrivée, le souffle baisse (même avec une Gills Potion) jusqu'à la noyade ; dans une pièce
      fermée et murée il remonte ; vol illimité avec des ailes ; Harpies seulement en bas, Cosmic Elementals plus haut ;
      à la pêche, des Enchanted Starfish
- [ ] En Hardmode, en revenant : des orbes d'un seul matériau (essences...) dont les blocs donnent ce matériau

## 216. Lot du 12/12 (3) : The Exosphere

`/wikigive Rusted Pipes, Auric Bar, Flint` (ou `/wikiexo`)

- [ ] Un cadre de Rusted Pipes de 4 × 5 (vide au milieu), une Auric Bar jetée dedans avec la Flint dans l'inventaire :
      la barre disparaît, on entre ; rangées d'Exo Platforms sous la pluie ; Draedon arrive au bout de 3 s et propose les
      Exo Mechs ; après leur défaite et la sortie, le monde principal les compte comme vaincus
- [ ] De l'eau versée donne Electrified ; mort (seul joueur) : retour au monde ; en revenant, la dimension est neuve ;
      après les Exo Mechs, des ennemis Exo y apparaissent

## 217. Lot du 12/12 (4) : Plagued Jungle, Tarragon Remains

`/wikipatch plagued` puis `/wikipatch tarragon` (ou vaincre Golem / Providence : message dans le chat)

- [ ] Des taches de Plagued Mud / Plagued Grass dans la Jungle ; dedans, beaucoup d'ennemis de la peste (Hardmode) ;
      en Death Mode, l'eau du biome donne Plague
- [ ] Des taches de Tarraground avec du Tarragon Ore dans la Jungle souterraine ; Bloom Slime y apparaît ; on y pêche
      des Rear Gar

## 218. Lot du 12/12 (5) : Evil Island

`/wikiisland` (dans un monde existant), ou un monde neuf avec un évil choisi

- [ ] Une île du ciel de l'autre évil (moitié droite si le monde est Corruption, gauche s'il est Crimson) : sandstone et
      minerai de cet évil, bord de nuages, maison avec porte, table, chaise et coffre verrouillé (clé de biome) contenant
      Vampire Knives / Scourge of the Corruptor ; un monde neuf en évil aléatoire n'en a pas

## 219. Lot du 12/12 (6) : Bloody Corn Maze

`/wikicornmaze` (donne la position de la porte du grand silo)

- [ ] Côté Jungle : herbe rouge couverte de Blood Corn (casser une tige donne parfois une Carnal Corn ; elles
      repoussent) ; silos de fer avec foin et coffre, parfois une grange de chair ; seuls Province Pilferer et Perforator
      Cyst apparaissent ; musique de la Crimson
- [ ] Le grand silo se grimpe par la porte ; son puits descend au Judgement Hall (4 coffres avec une Fleshy Geode, un
      Ravager éteint) ; y entrer en creusant ou à la Rod of Discord : le joueur rougit puis explose en sang

## 220. Lot du 14/12 (1) : Plagued Jungle (blocs), Tarragon Remains (caisses)

`/wikipatch plagued` puis `/wikipatch tarragon`, dans la Jungle

- [ ] **Plagued Jungle / Tarragon Remains** (`/wikipatch plagued` puis `/wikipatch tarragon`, dans la Jungle) :
      dans les taches, la pierre devient Plagued Stone, la mousse Overgrown Plagued Stone, l'argile, le sable et la vase
      leur version Plagued, les minerais (Chlorophyte...) du Sporezol impossible à casser (pioche, bombes). Pêcher dans les
      Tarragon Remains : les caisses deviennent des Bramble Crates

## 221. Lot du 14/12 (2) : Mechanical Horde

`/wikigive Draedon's Remote` ; dans The Exosphere : `/wikievent mechanical horde`

- [ ] **Mechanical Horde** (`/wikigive Draedon's Remote`, entrer dans The Exosphere, utiliser le Remote de
      jour ; ou `/wikievent mechanical horde` dans The Exosphere) : « Your signal has been received. », la nuit tombe, barre
      de progression ; vague 1 : Wulfrum renforcés (x3 PV) qui ne lâchent que des pièces ; 15 kills → vague 2, les
      Inventors arrivent ; chaque vague demande ses kills et son boss (un boss qui part revient) ; répliques de Draedon aux
      vagues 3, 5, 7, 8 et 10 ; vague 10 : Mechdusa ; à la fin, ses quatre répliques. Ensuite : le Remote ne marche plus
      dans The Exosphere, et La Ruga apparaît sur la veine de Scoria en bas à gauche à chaque visite. De jour hors de The
      Exosphere : message « Your signal cannot reach Draedon from here. » ; tous morts : « cancelled »

## 222. Lot du 14/12 (3) : Dragon's Aerie

`/wikigive Dragon's Aerie Gateway`

- [ ] **Dragon's Aerie** (`/wikigive Dragon's Aerie Gateway`, le poser, clic droit ; ou vaincre Yharon : message
      « The pathway to the Dragon's Aerie has opened... » et portail au milieu de la Jungle en surface) : arrivée dans une
      grotte avec un portail ; pont en ruine vers l'île principale (arbres, tournesols, Auric Ore, petites ruines d'or) ;
      pierres d'or vers l'arène (sol d'or, piliers, croix d'or au bout) où l'on a Creative Shock ; Auric Slime et
      bestioles seulement ; le portail de la grotte (ou un Magic Mirror) ramène devant celui du monde

## 223. Lot du 14/12 (4) : Abyssal Flames de Supreme Calamitas, Rusty Medallion

`/wikispawn Supreme Calamitas` ; monde neuf pour le Rusty Medallion

- [ ] **Abyssal Flames / Rusty Medallion** : les tirs de Supreme Calamitas (dards, Hellblasts, Fireblasts,
      Gigablasts, Brimstone Monster) donnent Abyssal Flames (3, 4 ou 15 s) en plus de leurs debuffs ; nouveau monde : le
      coffre rouillé du Scion's Curio (eaux profondes de la Sulphurous Sea) contient aussi un Rusty Medallion

## 224. Lot du 14/12 (5) : Sanctuaires du Hallow et de l'Astral

`/wikievent shrines`

- [ ] **Sanctuaires du Hallow et de l'Astral** (`/wikievent shrines` donne leurs coordonnées ; ou passer en
      Hardmode et attendre 10 s) : salle de Crystal Block avec un Crystal Chest (Hallow Effigy, Hallowed Key, Crystal
      Shards, torches, or, potions) ; salle de Celestial Remains avec un Monolith Chest (Astral Effigy, Stardust...)

## 225. Lot du 14/12 (6) : Sanguine Shimmer (pièces)

`/wikigive Catarachedrae`

- [ ] **Sanguine Shimmer, pièces** (`/wikigive Catarachedrae` jetée dans le Shimmer, puis des pièces) : 1 platine
      → « +20 max HP » (5 or le PV jusqu'à 20), la vie max monte de 20 et reste après sauvegarde ; ensuite 50 or le PV ;
      Cosmilite Coins à partir de 100 PV, Klepticoins à partir de 350 ; la monnaie en trop est rendue

## 226. Lot du 14/12 (7) : The Devourer of Gods, « providence »

`/wikispawn The Devourer of Gods`

- [ ] **The Devourer of Gods** : écrire « providence » dans le chat pendant le combat → rugissement, le ver
      devient rouge, plus rapide et frappe plus fort pendant 10 s (et le Taming avance de 5)

## 227. Lot du 14/12 (8) : Aetherial Guardian, Olistene

`/wikigive Rotting Eyeball` (monde neuf, Caelus)

- [ ] **Aetherial Guardian, Olistene** (nouveau monde, Caelus ; `/wikigive Rotting Eyeball`) : au centre de Caelus,
      l'Aetherial Diamond porte le Luminous Altar ; clic droit avec l'œil : Olistene arrive ; elle vole autour, fonce en
      semant des mines, puis lances qui se divisent, coups d'épée, orbe d'éclairs, sphères autour du joueur, portail de
      sbires (elle n'attaque plus tant qu'il vit), et sous 15 % seulement épée et lances ; à 1 % elle devient un
      planétoïde qui fonce et meurt au premier bloc (butin) ; ensuite l'autel se casse à la pioche. Taming : rester 45 s
      dans une maison fermée de Caelus pendant le combat

## 228. Lot du 14/12 (9) : noms secrets Jharim, YuH, Dron

Créer un personnage avec ce nom

- [ ] **Noms secrets** (créer un personnage) : « Jharim » : Auric Ore sous les pieds en marchant, Auric Tesla
      armor en apparence qui revient si on l'enlève, coffre ouvert rempli d'Auric Bars ; « YuH » : un Aero Slime, 100 PV
      max, vole en maintenant le saut, pas de double saut ; « Dron » : moitié des PV, court et saute très vite, lumière
      autour de lui, une arme de Miracle Matter à l'arrivée, faible au début

## 229. Lot du 14/12 (10) : Escape Rope, La Ruga dans Caelus

`/wikigive Escape Rope`

- [ ] **Escape Rope** (Calamity++, `/wikigive Escape Rope`) : dans The Void, l'utiliser ramène devant la Cave
      Entrance (arrivée) ; ailleurs, inutilisable ; recette 30 Rope + Recall Potion à l'établi (absente en Full Fandom).
      **La Ruga dans Caelus** : après la Mechanical Horde et une La Ruga vaincue, elle apparaît
      parfois (rarement) tout en haut de Caelus, dans le dernier dixième de la hauteur

## 230. Lot du 18/12 : ambiance de The Void et de Caelus

`/wikigive Depth Hair Dye` · `/wikivoid` · `/wikicaelus`

- [ ] **The Void, éclairage** (`/wikivoid`, éclairage Color ou White) : une torche tenue éclaire la face des blocs voisins,
      mais rien derrière un bloc (noir complet) ; avec Night Owl, pas plus clair ; les glowmasks (yeux, etc.) restent
      visibles. En sortant de The Void, l'éclairage du monde principal est normal tout de suite.
- [ ] **Caelus, soleil** (`/wikicaelus`, de jour) : à l'arrivée, soleil vanilla ; en montant, il blanchit peu à peu et
      devient le disque blanc « Caelus Sun » à 7,5 % d'altitude (là où le souffle commence à baisser) ; en éclipse,
      soleil d'éclipse normal.
- [ ] **Caelus, Depth Hair Dye** : teinture appliquée chez le Stylist, cheveux noirs au-dessus de 7,5 % d'altitude,
      couleurs habituelles en dessous et dans le monde principal ; aussi sur la carte (icône du joueur).

## 231. Lot du 18/12 (2) : Housing de Caelus

`/wikicaelus` · `/wikigive Torch` · `/wikigive Cursed Torch` · `/wikigive Lamp Post` (ou une lampe, une lanterne, une bougie)

- [ ] **Caelus, lumières sans air** : au-dessus de 7,5 % d'altitude, une torche posée à l'air libre n'éclaire pas (la
      flamme reste visible) ; une Cursed Torch posée à côté éclaire. Même chose pour une lampe, une lanterne, une bougie.
- [ ] **Caelus, maison respirable** : construire une pièce fermée et murée (murs posés) au-dessus de 7,5 % : la torche s'y
      allume (au plus une demi-seconde après), le souffle remonte ; casser un bloc du mur : la torche s'éteint.
- [ ] **Caelus, sous 7,5 %** (île d'arrivée) : les torches éclairent partout.
- [ ] **Caelus, lit** : dans la maison, dormir marche ; clic sur le bas du lit : « Spawn point set » ; mourir dans Caelus
      fait réapparaître sur ce lit ; ressortir puis revenir avec le Q.C.S.T.T. : arrivée sur le lit.

## 232. Lot du 18/12 (3) : planétoïdes de Pitchblende de Caelus

`/wikicaelus` puis, en haut de Caelus, `/wikicaelus pitchblende` · `/wikigive Heaven Piercer` · `/wikigive Braxaxe`

- [ ] **Planétoïde** (Calamity++) : boule de 5 à 8 cases de rayon, croûte de Pitchblende (bloc brun-jaune et noir),
      cœur de Primordial Ore animé, bords bien raccordés. En Full Fandom : tout en Primordial Ore.
- [ ] **Minage** : une pioche plus faible que 275 % ne les casse pas ; la Heaven Piercer oui. Pitchblende donne de la
      Pitchblende ; chaque bloc de Primordial Ore donne un minerai au hasard (cuivre, Luminite, Auric...).
- [ ] **Braxaxe** : un bloc de Primordial Ore miné avec la Braxaxe donne du Primordial Ore, qui se pose et s'anime.
- [ ] **Primordial Rainbow Slime** : en restant près du planétoïde, il finit par apparaître (un seul à la fois).

## 233. Nuit du 20/12 : Martian Madness dans Caelus

`/wikicaelus martians` (dans le monde ou dans Caelus, solo) · `/wikicaelus` pour entrer ou sortir

- [ ] **Monde → Caelus** : lancer l'événement dans le monde, tuer quelques Martiens, entrer dans Caelus : la barre de
      progression continue au même point, des Martiens apparaissent partout (pas de Harpies ni d'Astral Slimes).
- [ ] **Caelus → monde** : lancer l'événement dans Caelus, ressortir : il continue dans le monde, sans le message « The
      Martians are coming ».
- [ ] **Fin** : finir l'événement dans Caelus, ressortir : plus d'événement dans le monde.
- [ ] **Après la Starborn Moth** : la vague en cours est la même des deux côtés ; quitter et revenir dans le monde garde
      la vague (avant, elle repartait à 1).
- [ ] **Martian Probe** : après Golem, elle peut apparaître dans Caelus ; si elle s'enfuit, l'événement commence.

## 234. Nuit du 20/12 (2) : Bloody Vein, La Ruga de l'Exosphere, Primordial Rainbow Slime

`/wikigive Bloody Vein` · `/wikigive Rotting Eyeball` · `/wikicaelus` · `/wikicaelus pitchblende` · `/wikigive Exoblade`

- [ ] **Bloody Vein** : au Luminous Altar (sommet de l'Aetherial Diamond), clic droit en tenant le Bloody Vein : il est
      consommé et une foule de Barocraws apparaît autour. En tenant autre chose avec les deux objets dans l'inventaire :
      Olistene.
- [ ] **La Ruga** (Exosphere, Mechanical Horde finie) : sans le réveiller, la veine de Scoria Ore en bas à gauche perd un
      bloc toutes les 10 s (10 au plus), avec un bruit de mastication.
- [ ] **Primordial Rainbow Slime** : tué avec l'Exoblade, il lâche 20 à 52 Primordial Ore (40 à 104 en Expert) en plus de
      son minerai ; tué avec une autre arme, pas de Primordial Ore.

## 235. Nuit du 20/12 (3) : souffle de Caelus

`/wikicaelus` · `/wikigive Victide` · `/wikigive Auric Tesla` · `/wikigive Abyssal Diving Suit`

- [ ] Au-dessus de 7,5 % d'altitude, sans équipement : une bulle perdue toutes les ~7 images ; avec l'armure Auric Tesla
      complète, nettement plus lentement (82 images) ; avec l'Abyssal Diving Suit en plus, encore plus (121 images).

## 236. Nuit du 20/12 (4) : Tarragon Remains silencieuses

`/wikipatch tarragon`

- [ ] Dans une tache de Tarragon Remains (cavernes de la Jungle, après Providence) : la musique s'arrête ; elle reprend en
      sortant ; un boss appelé dans le biome a toujours sa musique.

## 237. Nuit du 20/12 (5) : Deteriorating Lens

`/wikigive Deteriorating Lens`

- [ ] Équipé : +10 % de dégâts et +4 % de critique dans l'infobulle des armes ; un ennemi à moins de 12 cases reçoit
      Irradiated (icône sur l'ennemi) ; poussière verte en cercle autour du joueur, absente si l'accessoire est masqué.
- [ ] Voile vert qui scintille sur l'écran (pas sur l'interface) : léger à pleine vie, de plus en plus fort quand la
      vie baisse ; il disparaît en retirant l'accessoire.
- [ ] Acidsighter : le Lens tombe parfois (25 %, dans le sac en Expert).

## 238. Nuit du 20/12 (6) : masques et trophées provisoires

`/wikigive Cumulomenace Mask` puis `/wikigive Sigmund Trophy` (19 objets : `docs/SPRITES.md`, section 1)

- [ ] Masque porté : l'icône du boss sur la tête, au bon endroit en marchant, en sautant et en vol (pas décalée).
- [ ] Trophée posé sur un mur (3 × 3) : plaque de bois avec l'icône du boss, pas coupée.
- [ ] Un boss (ex. Cumulomenace) : le masque ou le trophée tombe parfois (Cumulomenace : masque 2 sur 7, trophée 1 sur 10).

## 239. Nuit du 20/12 (7) : portages revus contre Calamity 2.2.2

`/wikigive Shock Grenade, Soul Edge` (les lances et la Seabound Staff ont déjà été validées les 30/11 et 03/12 : retirées)

- [ ] Shock Grenade, frappe furtive : l'ennemi dans l'aura électrique reste Electrified 3 s (plus 1 s).
- [ ] Soul Edge : les âmes infligent Crush Depth (3 s grande, 2 s moyenne, 1 s petite), se guident et explosent à leur mort.

## 240. Nuit du 20/12 (8) : butin Expert d'Exodygen et de Sigmund

- [ ] Exodygen tué en Expert : il lâche l'Exo Gel (pas en mode normal).
- [ ] Sigmund tué en Expert avec la Revengeance : il lâche l'Ever Ink ; en Expert sans Revengeance, rien.

## 241. Nuit du 21/12 (1) : défauts trouvés en filmant le mod

- [ ] The Void : verser de la lave près de soi, elle durcit en obsidienne ; le shimmer durcit en Aetherium (ne marchait
      jamais jusqu'ici). Vaut aussi pour une Void déjà créée.
- [ ] Exodygen : ses lames n'ont plus de carré sombre derrière elles.
- [ ] Arme qui lance la Totality : l'Exobeam n'a plus de carré noir.
- [ ] Yald'xoroath : plus de rectangle blanc autour de lui, ses ailes de plumes restent visibles.
- [ ] Yald'xoroath : son icône sur la carte n'a plus de carré noir.
- [ ] Sand Tortoise (désert) : on voit la tortue, plus deux barres brunes.
- [ ] Gloomy Trident : la troisième attaque lance un tourbillon bleu nuit, plus un mur de briques qui tourne.
- [ ] Devil of Vehemence : ses boules de feu, bombes, dards et crânes sont chacun une seule image animée (avant : une
      colonne de 3 à 6 images). Pareil pour les orbes et les trous noir et blanc de Yald'xoroath, les tirs de Pandora.
- [ ] P.G.D.R. : on entend le son de charge, et plus d'erreur dans le journal quand on tire.
- [ ] Secretary (The Void) : la frapper fait un son, sans erreur.

## 242. Nuit du 21/12 (2) : boss Astrageldon Slime

- [ ] Astral Chunk **le jour**, en surface de l'Astral Infection : l'Astrageldon Slime tombe du ciel. La nuit : Astrum Aureus.
- [ ] Phase 1 : bonds, étoiles de 8 boules de feu, écrasements avec ondes au sol, pluie de Nova Slimes, ceinture
      d'astéroïdes, rayons annoncés par un trait fin, mines qui éclatent. Tout se voit venir et s'esquive.
- [ ] À 0 PV : il devient doré, reprend ses PV et ferme une arène ronde. En sortir fait perdre vite des PV.
- [ ] Phase 2 : charges à travers l'arène, grille de mines, paires de Nova Slimers. Rod of Discord dans la bordure = mort.
- [ ] Mourir en phase 2, puis réutiliser l'Astral Chunk : la phase 2 directement ; clic droit : la phase 1.
- [ ] Butin : Stardust, Astral Jelly, potions, lore la première fois ; Astral Lash en Calamity++ seulement.
- [ ] Après sa défaite : des Nova Slimes dorés en surface de l'Astral Infection.
- [ ] Taming : jeter des Fallen Stars près de lui (15 en Calamity++, 30 en Full Fandom).

## 243. Nuit du 21/12 (3) : boss The Cauldron

- [ ] Burning Brand (Hellforge : 10 Hellstone, 20 Obsidian, 3 Fireblossom ; Calamity++) dans l'Underworld : le Cauldron sort du
      sol ou de la lave à côté du joueur, entouré de Melt Blobs. Hors de l'Underworld, l'objet ne s'utilise pas.
- [ ] Phase 1 : il ne bouge pas, puis s'enfonce et ressort près du joueur. En Expert, tant qu'un Molten Creeper est en vie
      (halo doré autour du boss), il ne perd presque rien.
- [ ] Phase 2 à 80 % : il dérive, charge en disparaissant, revient ailleurs. Revengeance : cercle puis charge, demi-cercle
      sous 53 %, traversée avec 10 nuages de magma sous 27 %.
- [ ] Butin (Calamity++) : au moins une arme ; Flame seulement en Hardmode. Chaque arme tire et inflige Infernal.
- [ ] Première défaite : message, puis du Molten Ore (doré) dans la cendre de l'Underworld ; 4 minerais = 1 barre.
- [ ] Après lui, en Expert : la Dryad vend la Scorched Worm Tooth.
- [ ] Taming : jeter de la Hellstone près de lui (15 en Calamity++, 30 en Full Fandom).
- [ ] Full Fandom : Mirage Mallah ne lâche plus d'Accursed Artifact (objet sans page, Calamity++ seulement).
- [ ] Sloome Totem : le joueur ressemble à Sloome (avant : invisible). Même correction : forme de frelon de l'armure Hornet
      Round et nom de joueur secret « YuH ».

## 244. Nuit du 21/12 (4) : valeurs du jeu et des pages

- [ ] En Expert ou plus, Empyreon (600 000 PV ; 725 000 en Revengeance) et Mirage Mallah (150 000 ; 175 000) ont les PV de leur page.
- [ ] Un ennemi généré suit sa page en Expert : `/wikispawn Green Demon` a 30 000 PV (avant : 40 000).
- [ ] Arctic Lacewing se vend 15 or ; Astral Axe 19 or (avant : 15 argent et 95 or).
- [ ] Calamity++ : Tome of Fates à 63 dégâts, Terra Ray et Elemental Lance aux valeurs de Calamity 2.2.2. Full Fandom : 110 dégâts.
- [ ] Large Father creuse la Frozen Hellstone.

## 245. Nuit du 21/12 (5) : butins retrouvés

- [ ] Hypnos, Supreme Calamitas et les Exo Mechs (le dernier tué) lâchent des Yharim Bars.
- [ ] Un Arapaima ou un Spiked Jungle Slime lâche de la Murky Paste ; une Mummy, de l'Essence of Rend.
- [ ] Martian Madness : les Martiens lâchent des Shock Grenades.

## 246. Nuit du 21/12 (6) : minerais du monde

- [ ] Dans un monde où Providence est vaincue : message, puis Bloodstone Ore aux Enfers et Angelinite Ore sur les îles flottantes.
- [ ] Battre Desert Scourge fait apparaître la Victide Ore dans le Désert ; une pioche en cuivre suffit pour la miner.
- [ ] Les Lunar Events font apparaître de la Meld Ore dans le sol autour des quatre piliers.
- [ ] Quitter et recharger le monde ne génère pas les minerais une deuxième fois.

## 247. Nuit du 21/12 (7) : caisses de pêche

- [ ] Ouvrir une trentaine de Jungle Crates en Hardmode : Murky Paste, Trapper Bulb, Beetle Juice et Essence of Babil en sortent.
- [ ] Ouvrir une trentaine d'Astral Crates après Astrum Aureus : une arme de temps en temps, jamais deux dans la même caisse.

## 248. Nuit du 21/12 (8) : Grimesand et sources décrites en prose

- [ ] Briser un premier Shadow Orb (ou Crimson Heart) : message, puis du Grimesand sur les îles flottantes.
- [ ] Jeter une Shadow Scale sur du Grimesand invoque The Hive Mind ; un Tissue Sample invoque The Perforators.
- [ ] Pendant le combat contre Ares, utiliser des Bottles sur les blocs qui brillent en vert donne de l'Exoplasm.
- [ ] Attraper un Microbial Cluster (Sulphurous Sea) au filet donne la Disgusting Seawater.
- [ ] Essential Essence Bar : fabricable au Mythril Anvil (sans Green Demon Head pour l'instant), puis Cosmic Anvil et Draedon's Forge.
- [ ] King Slime donne de l'Unpurified Gel (dans le sac en Expert et Calamity++).

## 249. Nuit du 21/12 (9) : Hydrabots Invasion

Commande : `/wikievent hydrabots` (surface, de nuit de préférence).

- [ ] Vague 1 : 10 Micron UFO, la barre avance à chaque robot détruit, puis la vague 2 s'annonce.
- [ ] Vague 4 : les Walkbots marchent vers toi, sautent les obstacles et donnent des coups de poing.
- [ ] Vague 7 : les Maskbots gardent leurs distances et crachent des flammes bleues ; finir la vague annonce les deux essences.
- [ ] Mourir pendant l'invasion l'arrête, et les robots s'en vont.

## 250. Nuit du 21/12 (10) : Codebreaker et Char Matter

- [ ] Codebreaker complet (5 pièces) avec 5000 cellules : poser un Desolate Flah d'une pile dans la case à schéma (un seul part, son image
      s'affiche), lancer le décodage : 3 Reclaimed Flah sortent après 15 s.
- [ ] Jeter 10 bois dans la lave : 20 Char Matter en ressortent.

## 251. Nuit du 21/12 (11) : le Collector

`/wikigive Blueprint (Flint), Blueprint (Emergency Door)`

- [ ] Après Skeletron, descendre au fond du Dungeon : le Collector s'installe dans une maison libre.
- [ ] Avec les deux Blueprints, « Shop » : il les prend et te répond ; au clic suivant, le Flint (50 or) et la porte (30 or) sont en vente.
- [ ] Emergency Door : elle se pose, s'ouvre des deux côtés et se referme.
- [ ] Un ennemi s'approche de lui : il tourne sur lui-même et le blesse.

## 252. Nuit du 21/12 (12) : Exo Enemies et butins à condition

- [ ] Après les Exo Mechs, dans The Exosphere ou à la surface de jour : les Exo Enemies attaquent chacun à leur façon (rayon, roquettes, éclairs, charge).
- [ ] Près d'un Exo Obelisk, ils passent en jaune et deviennent plus dangereux ; tués ainsi, ils lâchent un Exo Core.
- [ ] Exo Mine sous la moitié de sa vie : elle blanchit puis explose en cassant les blocs.
- [ ] En Revengeance, après avoir utilisé Dust Bunny, Magma Booster et Ever Ink : l'Elder Berry tombe (Yggdrasil Ent, 15 %).
- [ ] Umbrus battu seulement à l'Unloxcalibur : il lâche le Noxcalibur.

## 253. Nuit du 21/12 (13) : pêche et butins des pages d'objets

- [ ] Pêcher dans la Sunken Sea : Coralskin Foolfish (Titan Scale Potion) et, en Hardmode, Scarred Angelfish (Revivify Potion).
- [ ] Pêcher dans la lave du Brimstone Crag : environ une prise sur deux est un Brimstone Fish.
- [ ] Avant le Hardmode, des squelettes lâchent parfois la Waraxe (5 %).

## 254. Nuit du 21/12 (14) : ennemis du wiki

- [ ] Solar Eclipse après The Devourer of Gods : Cuboid Curse, Depressed Cephalopod, Evil Animatronic, Rodent.tmod et Glitch arrivent parmi les autres.
- [ ] Tuer un Depressed Cephalopod : il explose en morceaux qui rebondissent.
- [ ] Frozen Hell : le Glacial Slime saute haut tous les 6 sauts et laisse un glacier ; le Frigidemon envoie des vagues de glace près de toi.
- [ ] Neige en Hardmode : le Primal Aspid crache trois projectiles et te poursuit.
- [ ] La nuit avant le Hardmode : le Banana Clown lance des bananes qui cassent quelques blocs.

## 255. Nuit du 21/12 (15) : Great Sand Shark

- [ ] Sandstorm's Core dans le désert : le boss saute au-dessus de toi, sort à gauche puis à droite, et projette du sable avec sa queue.
- [ ] À 66 % de vie : il appelle des Sand Sharks et on ne peut plus le toucher. Une fois tous tués, il revient.
- [ ] À 33 % de vie : deux grandes tornades, boule de dents frappée par la queue, et lignes dorées avant la pluie de requins.
- [ ] Sortir du désert : il devient nettement plus rapide et plus fort.
- [ ] Le tuer : butin et message de victoire comme avant.

## 256. Nuit du 21/12 (16) : vie des boss en Full Fandom

- [ ] Full Fandom, Revengeance, seul : Yharon a 2 080 000 PV et le Great Sand Shark 140 000 (survoler le boss).

## 257. Nuit du 21/12 (17) : autres ennemis du wiki

- [ ] Crimson Kaiju (Solar Eclipse après The Devourer of Gods) : il s'arrête avant de saisir, on peut s'échapper.
- [ ] Blue Demon sous 40 % de vie : il ralentit, encaisse mieux, et des bras bleus sortent du sol.
- [ ] Frost Imp (Frozen Hell) : à sa troisième téléportation, la neige monte ; le tuer en moins de 20 s, sinon moitié de la vie et gel.
- [ ] Charm Gar (pêche, Blood Moon après Providence) : quatre charges, puis une bombe qui te suit et éclate en huit.

## 258. Nuit du 21/12 (18) : Jelly Monsoon

- [ ] `/wikievent jelly monsoon` : des Dollarbobs, Golden Slimes et Mother Slimes tombent avec la pluie ; en Hardmode, des slimes d'Hardmode aussi.
- [ ] Après Golem : un Chaos Slime lâche du Scoria Ore.

## 259. Nuit du 21/12 (19) : Cyber Draedon

- [ ] Bloody Vein en main, clic droit sur un Lab Hologram Projector (labos de Draedon) : il explose et Cyber Draedon apparaît.
- [ ] Son contact enlève 5 % de ta vie (10 % en Expert), quelle que soit ta défense ; sous la moitié de sa vie, il lance des lames rouges.

## 260. Journée du 22/12 (1) : Stained Mountains

- [ ] `/wikimountains` : trois pics bleu nuit enneigés apparaissent et tu arrives au-dessus. Rien de ce que tu as construit n'est touché.
- [ ] Le jour, les deux tunnels du labo sont bouchés par de la neige incassable ; la nuit, elle fond et on entre. La nuit, les ailes ne marchent pas ici.
- [ ] Sans la commande : l'invasion Hydrabots vaincue en Revengeance fait sortir les montagnes de terre (message dans le chat).
- [ ] Titanic Snow et Darksand tombent comme du sable. Le Thorium se mine avec la Supreme Onyx Drill.
- [ ] The Exosphere : dunes d'Exoterrestrial Dust tout en bas.

## 261. Vers sans corps et multijoueur (22/12)

- [ ] Yharim Worm (`/wikispawn Yharim Worm`) : le corps entier (100 morceaux) suit la tête, lance des épées et des boules de feu. Le combat est donc bien
  plus dur qu'avant : dire s'il l'est trop.
- [ ] Bronze Serpent, Esserwyrm et Secretary (`/wikispawn` + leur nom) : corps entier, et les coups sur le corps blessent la tête.
- [ ] La Ruga, phase 2 (Lave Rugamarius) : se faire attraper puis relâcher ; le joueur est projeté, sans disparaître ni perdre la caméra.
- [ ] Xeroc : le combat va jusqu'au bout, il ne disparaît plus tout seul en phase 1.
- [ ] Si tu joues à deux : Wulfrum Excavator et Cosmic Guardian ont leur corps chez l'invité ; dans The Void, la Secretary poursuit un joueur qui tient une torche.

## 262. Mastaba, Mysterious Manager, R.OST et Crown Jewel (22/12)

- [ ] Supreme Calamitas : lancer une Holy Water sur le premier Sepulcher. Il devient la Mastaba, les Brimstone Hearts disparaissent et le combat
  continue ; la main reste sur un bord, charge (bande rouge) puis traverse l'arène. Vers 8 % de vie, pas de second Sepulcher.
- [ ] Même combat sans rien au début, Holy Water sur le second Sepulcher : un éclair blanc parcourt le corps, rien d'autre.
- [ ] Mysterious Manager (`/wikispawn Mysterious Manager`) : ne bouge pas ; le toucher le fait disparaître et des blasters tirent après 2 s.
- [ ] R.OST (`/wikispawn R.OST`) : court vers le joueur, le dépasse, revient ; charge parfois à travers les blocs. Se tourne dans le bon sens.
- [ ] King Slime en Revengeance, à 50 % de vie : son joyau s'appelle Crown Jewel.

## 263. Puffs, Irate Bones et The Melter (22/12)

- [ ] `/wikispawn Dirt Puff` (puis Sand, Spore, Ice, Water, Hell) : flotte vers le joueur, gonfle, éclate en 8 projectiles. Tué avant, il n'éclate pas.
- [ ] `/wikispawn Cheese Puff` : après avoir éclaté, il rapetisse, recule et recommence.
- [ ] Dungeon en Hardmode : des Irate Bones (squelettes rouges en armure) apparaissent.
- [ ] `/wikispawn The Melter` : traverse les murs ; de loin, il saute sur le joueur ou crache du sang qui empoisonne.

## 264. Objets officiels redevenus faisables (22/12, les deux modes)

- [ ] Life Alloy (Mythril Anvil) : Cryonic, Abyss et Perennial Bar + 3 Living Shard, sans minerai introuvable.
- [ ] Shadowspec Bar (Draedon's Forge) : plus de Primordial Light Shard dans la recette.
- [ ] Normality Relocator : Rod of Discord à la place de la Psy Rod ; Aetherflux Cannon : Nano Purge à la place de l'Onyx Purge.
- [ ] Flaming Ice Bow (Mythril Anvil) : Ice Bow, 23 Living Fire Block, 23 Ice Block.

## 265. Huit accessoires qui ne faisaient rien (22/12, les deux modes)

- [ ] `/wikigive Architect Whirlhammer, Illucenic Eye, Eye of Architectory, Astral Pearl` puis
      `/wikigive Glittering Astral Eye, Astral Arcanoid Base, Lunar Arcanoid Base, Godterminal Arcanoid Base`
- [ ] Architect Whirlhammer : clic gauche = un marteau va au curseur et y tourne 4 s ; clic droit = carré 3x3 de glace, disparu après 15 s.
- [ ] Illucenic Eye : clic droit sur un zombie = il tombe au plafond et y marche ; second clic = il redescend. Rien sur un boss ou un ennemi volant.
- [ ] Eye of Architectory : clic droit sur un ennemi (marque), puis clic droit ailleurs = il y arrive la tête en bas, avec 3 boules de feu ; sans marque =
      carré 3x3 vert ; clic gauche = 2 boules de feu et 2 marteaux.
- [ ] Astral Pearl : les tirs tournent un peu vers les ennemis. Glittering Astral Eye : pareil, et un tir qui dure 2 s lâche une boule de feu.
- [ ] Astral Arcanoid Base (touche F : elle va au curseur ; tenue 1,5 s : elle le suit) : contact et étoile toutes les 2 s.
- [ ] Lunar puis Godterminal Arcanoid Base : clic gauche = la base va au curseur ; aura autour ; la seconde tire des projectiles qui éclatent en quatre.
- [ ] Recettes : Hell Burst et Blood Relic (Mythril Anvil), Gel Sword (Static Refiner). Dungeon après Plantera : Hateful Energy (5 %).

## 266. Boss Checklist (22/12, les deux modes)

- [ ] Ouvrir la liste de Boss Checklist : nos boss y sont, à leur place (The Inventors avant King Slime, Cumulomenace juste avant Cryogen, Garon après The
      Devourer of Gods...), avec image, texte d'invocation et objet.
- [ ] Image d'un boss coupée ou trop grande : me dire lequel, je lui ferai un portrait.
- [ ] Mourir contre un boss, option « Unique » des messages de disparition : Goozma = « Goozma goozed away. », Hive Mind = « The Filthy Mind has decided not to die today. »

## 267. Recettes oubliées (22/12, les deux modes)

- [ ] Recettes visibles chez le Guide : pièces Abyssal (avec un Lumenyl) et Hadopelagic (avec un Mollusk Husk), Ore Spawner Staff (avec un Antlion Bar), Plasma
      Rifle avec un Musket ou un Undertaker, Cosmic Immaterializer avec un Energy Staff.

## 268. Objets sans source (22/12, les deux modes)

- [ ] Recettes visibles chez le Guide : Aeries, Crimsaber, Daylight, Heart Rapier, Reaver Helmet (recettes « historiques » du wiki).
- [ ] Reinforced Acidplate et Noctiplate à la Hellforge, leurs murs au Work Bench ; Void Artifact et Brain of the Legendary à la Draedon's Forge.
- [ ] `/wikigive Esseric Cake` : les autres objets de l'inventaire prennent son image, son nom et son infobulle, et Evercold s'applique ;
      tout redevient normal sans lui. Le vendre retire 22 pièces de cuivre.
- [ ] Meld Gunk (long, à voir en partie) : en Hardmode, après 20 minutes, des blocs astraux des Cavernes deviennent du Meld Gunk, impossible à casser.

## 269. Boutique de la Drunk Princess (22/12, les deux modes)

- [ ] La boutique finit par quatre bougies (Weightless, Vigorous, Resilient, Spiteful) à 50 po et l'Odd Mushroom à 1 pp.

## 270. Archivist, XO-Tell et Aurikia-5220 (22/12, les deux modes)

Déjà vu à l'image (22/12) : l'Archivist, la fenêtre du XO-Tell et le cercle de l'Aurikia s'affichent.

- [ ] **Archivist** : présent dès la création d'un **nouveau monde**, près du spawn ; dans un ancien monde, il arrive dès qu'une
      maison est libre. « Ask » : liste de sujets à droite, la réponse remplace le texte. Il lance des tortues bleues
- [ ] « Fix » : `/wikigive Derelict Brick` et `/wikigive Energy Core 2`, réparer, attendre 30 s, récupérer le **XO-Tell**
- [ ] **XO-Tell** : Call (appeler l'Archivist), Message (la réponse y est gardée) ; à la souris et avec les flèches, Entrée,
      Retour arrière, Échap (sans ouvrir le chat ni l'inventaire)
- [ ] **Aurikia-5220** : clic gauche = cercle de 13 destinations (essayer Spawn, Ocean et un laboratoire) ; clic droit =
      téléphone. Une dimension reste grisée tant qu'on n'y est pas allé. Impossible à jeter à la poubelle ou à vendre

## 271. Onyx Overlord's Gunsaw (22/12, les deux modes)

Déjà vu à l'image (22/12) : lames et balles partent et touchent la cible.

- [ ] `/wikigive Onyx Overlord's Gunsaw` : garder le clic enfoncé. La tronçonneuse suit la souris et blesse au contact, des lames
      partent jusqu'au curseur (plus loin après 1,5 s) puis reviennent en tournant, des balles partent en rafale, les arbres
      traversés tombent d'un coup

## 272. Otherworldly Log (22/12, les deux modes)

Déjà vu à l'image (22/12) : la page rouge s'affiche.

- [ ] `/wikigive Otherworldly Log` : l'utiliser affiche la page rouge au milieu de l'écran ; un clic la ferme, Échap aussi (sans
      ouvrir l'inventaire). Lâché pour chaque joueur à la fin du Boss Rush, à côté du Rock

## 273. Aliments et potions du Fandom, Chum Buckets (22/12)

Déjà vu à l'image (22/12) : les quatre objets se consomment et donnent leur buff (30 min, 8 min, 15 min).

- [ ] **Full Fandom** : `/wikigive Forgotten Dragon Egg`, le manger, sortir du monde et y revenir : le buff est toujours là ; il part à la mort
- [ ] **Les deux modes** : jeter 20 Chum Buckets d'un coup dans la Sulphurous Sea : ils disparaissent, l'Aquatic Scourge arrive

## 274. Geyser Shell et Momentum Capacitor du Fandom, Full Fandom (22/12)

Déjà vu à l'image (22/12) : les balles Geyser Shell lâchent des crabes qui touchent la cible.

- [ ] Attraper des Baby Flak Crabs au filet : un sur vingt donne 28 à 76 Geyser Shells
- [ ] `/wikigive Momentum Capacitor` : bouton gauche tenu, les serviteurs vont de plus en plus vite ; relâché, vitesse normale

## 275. Neuf objets inventés par le Fandom, Full Fandom (22/12)

En Calamity++, ces objets restent ceux de Calamity.

- [ ] `/wikigive Baroclaw` : clic, puis équipé avec la touche J : deux pinces au curseur, l'ennemi proche est ramené et tenu 5 s
- [ ] `/wikigive Death Whistle` : clic gauche, des notes blessent ; clic droit, Meatmetal Sans arrive
- [ ] `/wikigive Wulfrum Scaffold Kit` et `/wikigive Wulfrum Metal Scrap` : bouton tenu, le joueur monte sur un pilier, une
      ferraille tous les 40 blocs ; les blocs disparaissent après 10 s
- [ ] `/wikigive Warloks' Moon Fist` : après un coup d'épée, buff Moon Fist 5 s ; un ennemi ordinaire meurt parfois d'un coup
- [ ] `/wikigive Quiver of Nihility` : avec un arc, une flèche d'ombre suit chaque flèche et laisse des carrés noirs et violets
- [ ] `/wikigive Relic of Ruin` : 12 flèches par paires, attirées par les ennemis
- [ ] `/wikigive Dimensional Soul Artifact` : un morceau de Cosmilite tourne autour du joueur, sans autre effet
- [ ] `/wikigive Clockwork Bow` et `/wikigive Cog` : rouages en rafale, un gros tir jaune tous les 50 coups ; deux fois plus
      fort près de la Steampunker ; un Cog posé au sol ne se tire pas
- [ ] `/wikigive Violence` : les Violence Points montent dans l'infobulle ; à 2500, « Violence! », puis un coup énorme

## 276. Nanoblack Reaper et Wulfrum Acrobatics Pack (Full Fandom)

`/wikigive Nanoblack Reaper, Wulfrum Acrobatics Pack, Energy Orb`

- [ ] **Nanoblack Reaper** : tenu en main sans cliquer, il soigne très vite. Clic gauche tenu : il tourne au-dessus du joueur
  et lâche des lames qui suivent les ennemis ; après 10 s il part, traverse chaque ennemi une fois et explose.
- [ ] Le même avec la furtivité pleine : explosion bien plus large et nuée de lames (vérifier que le jeu ne ralentit pas trop).
- [ ] **Wulfrum Acrobatics Pack** avec des Energy Orbs : rappuyer sur saut en retombant fait ressauter, de plus en plus
  difficilement ; un orbe part tous les 30 sauts ; sans orbe, rien. Le grappin redevient normal.

## 277. Tracking Disk, Yateveo Bloom, Marksman Bow, Exotic Pheromones (Full Fandom)

`/wikigive Tracking Disk, Yateveo Bloom, Marksman Bow, Midas Prime, Flare Gun, Exotic Pheromones, Wooden Arrow`

- [ ] **Tracking Disk** (à charger à une Charging Station) : il tourne autour de l'ennemi, le frappe une fois et tombe au sol ;
  ramassé, l'infobulle compte une utilisation de moins ; détruit à la quatrième, contre un bloc, ou en furtivité.
- [ ] **Yateveo Bloom** : clic gauche tenu, la lance s'abat et fait pousser des roses au sol ; clic droit, elle éclate en pétales.
- [ ] **Marksman Bow** avec des Wooden Arrows : lancer une pièce avec Midas Prime (clic droit), changer d'arme et tirer dessus :
  la flèche part vers l'ennemi, plus vite et plus fort.
- [ ] **Exotic Pheromones** : tirées au Flare Gun dans le désert, de jour, elles appellent The Magnificent Lightning Avian.

## 278. Infobulles du wiki sur des objets de Calamity (Full Fandom)

- [ ] `/wikigive Brimlance, Time Bolt, Vivid Clarity, Rune of Kos` : l'infobulle est celle de la page du wiki, sans la
  ligne « Hold LeftControl to see buff information » ; nom, dégâts et prix inchangés.

## 279. Alcools (Full Fandom)

`/wikigive Red Wine, Baguette, Caribbean Rum, Tequila Sunrise, Margarita, Fluorescent Vodka, Everclear`

- [ ] **Red Wine** : soigne 200 PV, ou 250 après une **Baguette** ; mal des potions ensuite.
- [ ] **Caribbean Rum** : sauts plus flottants, ailes 20% plus longues ; avec une Featherfall Potion et la touche haut, on monte lentement.
- [ ] **Tequila Sunrise** : +10 de défense le jour, plus rien la nuit (seule reste la perte de régénération).
- [ ] **Margarita** : soigne 200 PV et 200 de mana ; un debuff comme On Fire! défile deux fois plus vite.
- [ ] Les textes des objets et des debuffs sont ceux du wiki (le debuff de la Fluorescent Vodka s'appelle « Fluorescent »).

## 280. Accessoires du wiki (Full Fandom)

`/wikigive Blazing Core, Void of Extinction, Dark God's Sheath, Gravistar Sabaton, Raider's Talisman, Spectral Veil`

- [ ] **Blazing Core** : être touché crée un petit soleil qui dure 10 s, attire et brûle les ennemis ; un seul à la fois.
- [ ] **Void of Extinction** : boules de feu du ciel toutes les 10 s, pluie de feu quand on vient d'être touché ; refuse le Void of Calamity.
- [ ] **Dark God's Sheath** : une attaque furtive fait tomber 3 météores sombres sur le curseur ; projectiles d'espion deux fois plus rapides.
- [ ] **Gravistar Sabaton** : bas en l'air = chute rapide, explosion violette et orange à l'atterrissage, puis 8 s d'attente.
- [ ] **Raider's Talisman** : « Spy Crit Level » de l'infobulle monte à chaque critique d'espion (150 au plus), retombe à 0 à la mort.
- [ ] **Spectral Veil** : un coup est esquivé, puis 70 s d'attente (icône commune aux autres esquives).

`/wikigive Core of the Blood God, Lumenous Amulet, Vampiric Talisman`

- [ ] **Core of the Blood God** : +10% de vie max ; le premier coup au contact fait moitié moins mal, puis 20 s d'attente.
- [ ] **Lumenous Amulet** : +25% de vie max dans l'Abyss, vue plus claire ; les attaques donnent Crush Depth.
- [ ] **Vampiric Talisman** : les critiques d'espion soignent (6 PV au plus, trait rouge).

`/wikigive Astral Arcanum, Reaper Tooth Necklace, Sand Shark Tooth Necklace, Staff of the Mechworm`

- [ ] **Astral Arcanum** : la touche O ouvre 4 cercles au curseur (enfer, jungle, donjon, hasard) ; cliquer téléporte. Rien pendant un boss.
- [ ] **Colliers** : un requin attaque les ennemis proches ; il suit le curseur quand on tient une arme d'invocateur.
- [ ] La touche U rappelle le requin près du joueur ; un second appui le renvoie. Le retirer le fait disparaître.

## 281. Puissance des outils et vies (fiches du wiki)

- [ ] Full Fandom : la Spadefish lancée (34 %) ne casse plus l'Ebonstone ni le Demonite, mais creuse la pierre et l'or.
- [ ] Full Fandom : Marnite Obliterator (50 % de pioche, 30 % de hache) coupe un arbre. En Calamity++ : pas de hache.
- [ ] Full Fandom : Crystyl Crusher à 300 % de pioche ; son rayon casse toujours les blocs proches du curseur.

## 282. Anciennes armes et munitions du wiki (Full Fandom)

- [ ] `/wikigive Minigun, Terra Ray, Tome of Fates, Illustrious Knives, Old Lord Oathsword, Caustic Edge` : le Minigun tire dès le
      clic et consomme peu de balles ; le Terra Ray fait plus d'éclats de loin que de près ; tentacules courbes, parfois rouges ;
      les couteaux rendent du mana ; l'épée se manie et explose sur un critique ; Caustic Edge donne Poisoned et Venom.
- [ ] `/wikigive Terra Disk, Metal Monstrosity, Bouncing Eyeball` : trois Terra Disks au plus, petits disques près d'un ennemi. En
      furtif : petits disques en orbite ; la boule de métal sème des éclats en volant. L'œil rebondit 8 fois.
- [ ] `/wikigive Acid Round, Verium Bullet, Napalm Arrow` : la Verium Bullet se tire au fusil et revient sur l'ennemi touché ; la
      Napalm Arrow laisse trois flammes au sol ; l'Acid Round donne la Plague aux ennemis collés à la cible.

## 283. The Hive et ses roquettes (Full Fandom)

- [ ] `/wikigive The Hive, Rocket I` : chaque tir part tout de suite avec une roquette au hasard ; abeilles, nuages colorés, bombes en grappe.
- [ ] `/wikihive Stinger Nuke`, puis `Meteor`, `Blight Missile`, `Goliath RPG` : bombes puis Blight RPG ; un rebond ; suit le sol et enraye l'arme
      2 s ; les abeilles foncent sur l'ennemi au pollen.
- [ ] `/wikihive Tainted` : la roquette tombe à tes pieds, des abeilles ennemies en sortent, elle part vers la souris quand tu la touches.
      Puis `/wikihive` pour remettre le hasard.

## 284. Arsenal de Draedon : charge et anciennes armes (Full Fandom)

- [ ] `/wikigive Pulse Pistol, Phaseslayer, Hydraulic Volt Crasher` : la charge est affichée et baisse ; à 0, l'arme ne marche plus ; elle se
      recharge à la Charging Station.
- [ ] `/wikigive Gauss Rifle, Heavy Laser Rifle, Matter Modulator, Taser` : grosse explosion bleue ; deux rayons orange ; matière qui rebondit
      vers un ennemi ; grappin qui reste une seconde dans l'ennemi. Le clic droit ne fait rien.
- [ ] `/wikigive Frequency Manipulator, Eradicator` : la lance tourne deux fois autour de toi, puis part ; le disque passe les murs et tire des
      lasers. En furtif : explosion ; le disque se plante dans l'ennemi et tire partout.
- [ ] `/wikigive Deep Sea Dumbbell, Death's Ascension` : l'haltère frappe de près et lâche deux poids, clic droit sans effet ; la faux sort des
      âmes violettes (soin) et bleues (dégâts), clic droit : cinq entailles en éventail.

## 285. Munitions et armes exo de l'ancien Fandom (Full Fandom)

- [ ] `/wikigive Terra Arrow, Terra Bullet, Icy Bullet` : la flèche accélère et éclate en deux flèches qui visent l'ennemi ; la balle verte
      éclate en 2 à 4 éclats ; la balle de glace traverse deux ennemis, se casse sur le troisième.
- [ ] `/wikigive Heavenly Gale, The Maelstrom, Wooden Arrow` : l'arc se tient normalement ; 20 flèches dorées tombent au-dessus du curseur,
      filent à droite après un ennemi, puis des éclairs tombent. The Maelstrom : plus de dégâts à bout portant.
- [ ] `/wikigive Stream Gouge` : la lance lâche un clone, qui devient un portail après 15 blocs et envoie d'autres clones.
- [ ] `/wikigive Subsuming Vortex` : garder le clic : vortex autour de toi, ennemis aspirés et sans dégâts de contact ; s'arrête sans mana.

## 286. Exoblade, invocations et outils de l'ancien Fandom (Full Fandom)

- [ ] `/wikigive Exoblade` : l'épée se balance et lance 5 rayons de couleur ; vert : épées qui visent l'ennemi ; rouge et bleu : tournent
      autour de lui en tirant ; menthe : éclairs du ciel ; orange : grosse explosion. Tuer avec la lame gèle les ennemis autour.
- [ ] `/wikigive Rusty Beacon Prototype, Star Swallower Containment Unit` : le drone suit le curseur lentement, bute sur les blocs, sa zone
      grandit près du curseur ; la grenouille saute au sol, te suit et crache de l'acide.
- [ ] `/wikigive Mutated Truffle, Celestial Jewel` : ce sont deux accessoires. Le petit Old Duke fonce sur les ennemis, plus vite et avec
      des nuages sous la moitié de ta vie. Celestial Jewel : touche « Astral Teleport » (P) = téléportation au hasard, pas pendant un boss.
- [ ] `/wikigive Wulfrum Digging Turtle, Cosmolight` : la tortue marche, saute sur l'ennemi et explose ; clic droit : elle reste au sol et
      attire les ennemis ; 4 au plus. Cosmolight passe à l'aube, midi, crépuscule ou minuit suivant.

## 287. Effets de page qui manquaient (les deux modes)

- [ ] `/wikigive Polypebral Shield` : foncer sur un ennemi te renvoie en arrière ; touche de ruée juste avant le choc + une direction =
      ricochet dans cette direction, avec un son métallique. Dire si le moment à viser est trop court.
- [ ] `/wikigive Whipped Bouquet Blade` : des projectiles ennemis à moins de 12 blocs font monter les charges (points blancs qui
      tournent autour de toi, défense +20 chacune) ; clic droit : bouquets qui éclatent en fleur. Tout est perdu si tu es touché.
- [ ] `/wikigive Quiver of Madness` avec un arc : des crânes rouges apparaissent sur les ennemis ; tirer dessus fait bien plus mal.

## 288. Ailes de Calamity (Full Fandom)

- [ ] `/wikigive Drew's Wings` puis `/wikigive Starlight Wings` : l'infobulle est celle de la page (vitesse, temps de vol) et les
      deux volent normalement, la première bien plus vite et plus longtemps.
- [ ] `/wikigive Tarragon Wings` avec l'armure Tarragon complète : +15 défense dès que les ailes sont équipées, plus rien si on
      retire une pièce.
- [ ] `/wikigive Silva Wings` avec l'armure Silva complète : à la mort évitée, la vie remonte à la moitié.
- [ ] `/wikigive Soul of Cryogen` : une arme de mêlée met les ennemis en Frostburn.

## 289. Cinq invocations du Fandom (Full Fandom)

- [ ] `/wikigive Sun God Staff` : un seul esprit au-dessus de la tête, rayons jaunes qui explosent ; le bâton ne fait plus rien tant
      que l'esprit est là, et l'esprit part quand on retire le buff.
- [ ] `/wikigive Infected Remote` : l'élémentaire prend tous les emplacements de sbires libres.
- [ ] `/wikigive Cadaverous Carrion` : un geyser posé sur le sol tire des croix vertes à tête chercheuse.
- [ ] `/wikigive Oracle Headphones` : invoque une image de Futaba qui fonce sur les ennemis, une par emplacement de sbire.
- [ ] `/wikigive Temporal Umbrella` (8 emplacements de sbires, 520 de mana) : un chapeau au-dessus de la tête, qui lance fusils, haches, marteaux,
     parapluies et oiseaux de couleur dès qu'un ennemi est proche.
- [ ] `/wikigive Celestus, Vivid Clarity` : un ennemi touché se fige une demi-seconde et prend feu, sans Miracle Blight.

## 290. The Hive Mind frappe plus fort (les deux modes)

- [ ] Les deux modes, `/wikispawn The Hive Mind` : en phase 2, une ruée fait environ 35 dégâts en Normal, 63 en Expert, 81 en Revengeance, 90 en Death (avant
      la défense). En phase 1, toucher le boss ne fait rien.

## 291. Contact, vie et défense des boss de Calamity (Full Fandom)

- [ ] Full Fandom, `/wikispawn The Devourer of Gods` puis `/wikispawn Storm Weaver` : le contact de la tête fait plus mal dans la dernière phase (300 puis 350, 140 puis
      180 en Normal, avant la défense).
- [ ] Full Fandom, `/wikispawn The Slime God` : le cœur blesse au contact (40 en Normal) ; en Calamity++ il ne blesse pas.
- [ ] Les deux modes, `/wikispawn Polterghast` : son clone de la dernière phase a 35 000 PV en Full Fandom et 62 500 en Calamity++ (350 000 avant).
- [ ] Calamity++, Boss Rush : le Desert Scourge n'a plus une vie démesurée.

## 292. Paliers des ennemis et de trois boss (Full Fandom)

- [ ] Full Fandom, monde où Providence est vaincue : `/wikispawn Brimstone Elemental` a 205 000 PV en Normal et fait très mal au contact (180) ; avant Providence, 41 000 et 60.
- [ ] Full Fandom, `/wikispawn Atlas` après le Lunatic Cultist : 2400 PV en Normal (1600 avant, 1200 avant Astrum Aureus).
- [ ] Calamity++, `/wikispawn Desert Scourge` : la barre de vie reste à 350 000 en Normal, sans saut au début du combat.

## 293. Dégâts des projectiles de boss (Full Fandom)

- [ ] Full Fandom, Expert, `/wikispawn Supreme Calamitas` : une fléchette fait environ 528 avant la défense (320 en Calamity++).
- [ ] Full Fandom, Expert, `/wikispawn Calamitas` : ses projectiles font bien plus mal une fois Providence vaincue (112 puis 232 pour un Hellblast).
- [ ] Repasser en Calamity++ sans quitter le jeu : les mêmes attaques retrouvent les dégâts de Calamity.

## 294. Cinq objets inventés par le Fandom (Full Fandom)

`/wikigive Wulfrum Lure, Wulfrum Treasure Pinger, Energy Orb, Blood Orb, Abyss Shell Fossil, Chaotic Fish, Disgusting Meat`

- [ ] Wulfrum Lure : se lance comme une canne ; clic droit avec un Energy Orb = puissance 70 et ondes vertes autour du flotteur, finies après 5 lancers.
- [ ] Wulfrum Treasure Pinger : se pose ; clic droit avec un Energy Orb = une onde toutes les 5 s et une marque au-dessus des coffres, 30 s en tout.
- [ ] Abyss Shell Fossil : entrer dans l'Abysse avec l'escargot : l'Adult Eidolon Wyrm vient le manger sans blesser le joueur, puis se bat.
- [ ] Chaotic Fish : s'ouvre au clic droit (5 à 10 essences). Disgusting Meat : ne s'utilise plus.
- [ ] Calamity++ : ces cinq objets sont ceux de Calamity (l'escargot n'attire rien).

## 295. Accessoires de 2022 (Full Fandom)

`/wikigive Sand Cloak, Coin of Deceit, Trinket of Chi, Toxic Heart, Statis' Void Sash, Mana Polarizer, Alluring Bait`

- [ ] Sand Cloak, avec une armure de Spy : la touche C prend un quart de la furtivité et pose un voile de sable immobile, 15 s ; plus rien avant 30 s.
- [ ] Coin of Deceit, avec une armure de Spy : l'attaque furtive part un peu avant la jauge pleine et en laisse un peu.
- [ ] Trinket of Chi : une seconde immobile sans attaquer donne le buff ; il part en bougeant ou après une seule attaque.
- [ ] Toxic Heart : un cercle vert autour du joueur blesse les ennemis proches une fois par seconde.
- [ ] Statis' Void Sash : une ruée laisse trois faux qui poursuivent les ennemis.
- [ ] Mana Polarizer, avec une arme magique : des orbes soignent, plus fort quand la mana est haute.
- [ ] `/wikigive Luxor's Gift, Chaos Stone, Bloodflare Core, Fungal Symbiote, Moonstone Crown, Bloom Stone, Giant Pearl`
- [ ] Luxor's Gift : épée qui tire, arc, magie, arme de Spy et bâton d'invocation donnent chacun leur projectile (orbe rouge, éclair, pendentif, scorpion, signe vert).
- [ ] Chaos Stone : boire deux potions de mana montre « Mana Burn », qui brûle le joueur mais ne baisse pas les dégâts magiques.
- [ ] Bloodflare Core : un coup reçu fait baisser la défense, qui remonte vite en soignant.
- [ ] Fungal Symbiote : une épée sans projectile sème des champignons. Moonstone Crown : une attaque furtive fait tomber trois éclats de lune.
- [ ] Bloom Stone : marcher sur l'herbe fait pousser des fleurs. Giant Pearl : ralentit les ennemis proches, sauf pendant un boss.
- [ ] Alluring Bait : pêcher une trentaine de fois en surface donne quelques poissons de potion (Damselfish dans le ciel, Armored Cavefish sous terre).

## 296. Potions, bougies et petits objets de 2022 (Full Fandom)

`/wikigive Resilient Candle, Crimson Effigy, Shadow Potion, Photosynthesis Potion, Astral Injection, Bloodfin`
`/wikigive Relic of Convergence, Thief's Dime, Bleach Ball, Soaring Potion`

- [ ] Resilient Candle et Crimson Effigy posées : leur effet apparaît autour, sans clic droit, et part quand on s'éloigne.
- [ ] Shadow Potion : le joueur disparaît quand il n'attaque pas. Avec un boomerang de Spy, une âme part de l'ennemi touché ; avec une bombe, un trou noir.
- [ ] Photosynthesis Potion : immobile le jour, la vie remonte vite ; la nuit, beaucoup moins.
- [ ] Astral Injection : perd 5 PV et rend la mana très vite.
- [ ] Relic of Convergence : maintenir le clic ralentit le joueur, une aura se forme, puis 70 PV sont rendus.
- [ ] Thief's Dime : s'équipe comme accessoire ; une pièce tourne autour du joueur et fait tomber de l'argent des ennemis.
- [ ] Bleach Ball : le clic droit ne fait plus rien, il faut la mettre en favori.

## 297. Armes de Spy de 2022 (Full Fandom)

`/wikigive Lionfish, Leviathan Teeth, Snap Clam, Gel Dart, Kylie, Terror Talons, Cosmic Kunai`
`/wikigive Refraction Rotor, Burning Strife, God's Paranoia, Heavenfallen Stardisk, Frosty Flare, Hardened Honeycomb`
`/wikigive Ballistic Poison Bomb, Spear of Paleolith, Bloodsoaked Crasher, Sand Dollar, Sludge Splotch`

- [ ] Lionfish, Leviathan Teeth, Snap Clam : se plantent dans l'ennemi, qui perd de plus en plus de vie à chaque projectile planté.
- [ ] Gel Dart (attaque furtive) et Sludge Splotch : un zombie touché marche deux fois moins vite ; un boss n'est pas ralenti.
- [ ] Kylie : trois en l'air au plus ; l'attaque furtive en lance trois, rapides et à courte portée.
- [ ] Terror Talons : griffes en double vague ; l'attaque furtive lance une grande griffe qui traverse.
- [ ] Cosmic Kunai : l'attaque furtive fait sortir cinq faux autour du joueur, puis elles foncent sur les ennemis.
- [ ] Refraction Rotor : le disque éclate en 6 fusées, bien plus avec l'attaque furtive.
- [ ] Burning Strife : la boule rebondit puis explose ; Ballistic Poison Bomb : colle au sol, puis éclats et nuages.
- [ ] God's Paranoia : une boule en l'air par exemplaire de la pile (10 au plus), collée à l'ennemi ; le clic droit les efface toutes.
- [ ] Heavenfallen Stardisk : monte, puis part vers le curseur ; en sautant, il éclate en éclairs.
- [ ] Frosty Flare : grêle autour de la fusée ; Hardened Honeycomb : éclate en morceaux et donne Honey.
- [ ] Spear of Paleolith : pluie de fossiles sur le trajet ; Bloodsoaked Crasher : ralentit sur l'ennemi et rend 3 PV par coup.
- [ ] Sand Dollar : s'empile jusqu'à 2, un boomerang en l'air par exemplaire.

## 298. Butins des pages

`/wikispawn` ou combat normal. Les chances exactes sont vérifiées par l'auto-test.

- [ ] Ceasing Void ou Sigmund (tué plusieurs fois) : l'armure God Slayer tombe en entier (casque, plastron, jambières), jamais une pièce seule.
- [ ] Destroyer of Sanity ou Pandora : au moins une arme à chaque victoire, parfois deux ou trois.

## 299. Armes à distance de 2022 (Full Fandom)

`/wikigive Ace's High, Angelic Shotgun, Anti-materiel Rifle, Arbalest, Arterial Assault, Barracuda Gun`
`/wikigive Blissful Bombardier, Blood Boiler, Chicken Cannon, Condemnation, Crackshot Colt, Eternal Blizzard`
`/wikigive Flarewing Bow, Flurrystorm Cannon, Halley's Inferno, Infinity, Magnomaly Cannon, Megalodon, Norfleet`
`/wikigive Mineral Mortar, Opal Striker, P90, Pristine Annihilation, Rubico Prime, SDFMG, Scorched Earth`
`/wikigive Scorpio, Septic Skewer, Shredder, Slag Magnum, Soma Prime, Spectralstorm Cannon, Starfleet`
`/wikigive Telluric Glare, The Storm, Titanium Railgun, Tyranny's End, Ultima, Universal Genesis, Voidragon`

- [ ] Ace's High : trois cartes à la suite ; cœur : soigne, pique : traverse, carreau : explose, trèfle : se divise en trois.
- [ ] Angelic Shotgun (Musket Balls) : 8 balles, et un rayon du ciel vers le curseur ; Arbalest : volée de flèches de plus en plus grosses.
- [ ] Anti-materiel Rifle et Tyranny's End (Musket Balls) : un critique fait arriver un essaim de balles autour de l'ennemi.
- [ ] Arterial Assault et The Storm : flèches tombées du ciel vers le curseur.
- [ ] Barracuda Gun : deux barracudas qui mordent l'ennemi et y restent accrochés.
- [ ] Blood Boiler : tire en consommant de la vie, les flammes reviennent soigner ; Blissful Bombardier : fusées et poussières de feu.
- [ ] Chicken Cannon : clic droit = toutes les fusées en l'air explosent.
- [ ] Condemnation : clic gauche tenu = charge des flèches puis les lâche ; clic droit tenu = tir continu.
- [ ] Crackshot Colt : clic droit = lance une pièce de cuivre ; tirer dessus renvoie la balle vers l'ennemi le plus proche.
- [ ] Eternal Blizzard : flèche de glace en plus, qui éclate ; Flarewing Bow (Wooden Arrows) : 5 chauves-souris qui rebondissent.
- [ ] Flurrystorm Cannon : l'arme tourne et tire boules, blocs et éclats de glace ; Halley's Inferno : comète, clic droit = zoom.
- [ ] Infinity et Shredder : décharges qui se divisent ; clic droit = balles normales.
- [ ] Magnomaly Cannon : roquettes entourées d'une aura et de rayons ; Megalodon : un jet d'eau un tir sur deux.
- [ ] Mineral Mortar : bombe qui éclate en requins ; Norfleet : plusieurs comètes à la fois, forte secousse.
- [ ] Opal Striker : salve de quatre tirs ; P90 : flot continu de balles ; Rubico Prime : cinq tirs, puis une pause.
- [ ] Pristine Annihilation : hélice de flammes, clic droit = nuages qui restent en l'air.
- [ ] Scorched Earth : quatre fusées puis des grappes ; Scorpio : fusées, clic droit = bombe nucléaire.
- [ ] Septic Skewer : le harpon revient en semant des bactéries ; Slag Magnum : éclats de fossile.
- [ ] Soma Prime : l'ennemi touché saigne parfois (-750 PV par seconde) ; SDFMG : roquettes d'eau parmi les balles.
- [ ] Spectralstorm Cannon : fusées éclairantes et âmes ; Starfleet : gerbe d'éclats de plasma.
- [ ] Telluric Glare : quatre grandes flèches qui traversent les murs ; Titanium Railgun : rayon instantané, sans charge.
- [ ] Ultima : clic tenu, des rayons remplacent peu à peu les traits ; Universal Genesis : étoiles tombées du ciel ;
      Voidragon : une décharge violette un tir sur deux.

## 300. Armes de mêlée de 2022 (Full Fandom)

`/wikigive Astral Pike, Avalanche, Baleful Harvester, Ball O' Fugu, Bladecrest Oathsword, Darklight Greatsword`
`/wikigive Dragon Rage, Empyrean Knives, Entropic Claymore, Forsaken Saber, Gelitic Blade, Grand Dad, Holy Collider`
`/wikigive Monstrous Knives, Prismatic Breaker, Pwnagehammer, Rem's Revenge, Roxcalibur, Seeking Scorcher`
`/wikigive Stellar Contempt, Terratomere, The Last Mourning, True Caustic Edge, Urchin Mace, Sulphurous Grabber`
`/wikigive Triactis' True Paladinian Mage-Hammer of Might`

- [ ] Astral Pike : un critique fait arriver trois étoiles ; Avalanche : quatre bombes de glace partent du joueur quand la lame touche.
- [ ] Baleful Harvester et The Last Mourning : citrouilles et crânes arrivent du bord de l'écran, les crânes éclatent en deux orbes.
- [ ] Ball O' Fugu : le fléau sème des épines ; Bladecrest Oathsword : la lame balaie et lance des faux rouges.
- [ ] Darklight Greatsword : lame qui éclate en 3 ou 4 orbes ; Entropic Claymore : 4 ou 5 boules de tailles différentes.
- [ ] Dragon Rage : bâton qui tourne, explosion à chaque coup, anneau de boules de feu tous les dix coups.
- [ ] Empyrean Knives : couteaux qui rebondissent et soignent ; Monstrous Knives : couteaux qui retombent, soignent une fois sur trois.
- [ ] Forsaken Saber : trois lames de sable qui s'arrêtent, puis foncent vers le curseur ; Gelitic Blade : onde qui ralentit.
- [ ] Grand Dad : un ennemi ordinaire est projeté très loin ; Holy Collider : huit flammes autour de l'ennemi touché.
- [ ] Prismatic Breaker : clic tenu = charge puis grand rayon ; clic droit = coup d'épée et onde arc-en-ciel.
- [ ] Pwnagehammer : parfois un marteau à tête chercheuse, suivi d'un marteau fantôme ; Rem's Revenge : revient après quatre ennemis.
- [ ] Roxcalibur (monde Hardmode) : trois éclats vers le haut ; clic droit en l'air = plongeon, rebond et onde de choc (toutes les 15 s).
- [ ] Seeking Scorcher : passe d'un ennemi à l'autre ; Stellar Contempt : pluie de Lunar Flares ; Terratomere : quatre rayons, soin au contact.
- [ ] Triactis : le marteau traverse tout et explose sur chaque ennemi ; True Caustic Edge : rayon qui rebondit.
- [ ] Urchin Mace : tourner deux secondes puis lâcher = tourbillon vers le curseur ; Sulphurous Grabber : anneaux de sept bulles.

## 301. Taille des grandes armes

`/wikigive Banshee Hook, Exoblade, Heavenly Gale, Vivid Clarity, The Burning Sky, Photon Ripper, Phoenix Flame Barrage`
`/wikigive Malachite, Nucleosynthesis, Orderbringer, The Enforcer, Cosmic Immaterializer, Dragon's Breath`

- [ ] En Full Fandom, ces armes ont l'image du wiki à une taille normale en main (elles étaient deux fois trop petites).
- [ ] En Calamity++, de même pour Malachite, Nucleosynthesis, Orderbringer et The Enforcer.

## 302. Armes d'invocation de 2022 (Full Fandom)

`/wikigive Belladonna Spirit Staff, Calamari's Lament, Caustic Staff, Cinder Blossom Staff, Dazzling Stabber Staff`
`/wikigive Dreadmine Staff, Ethereal Subjugator, Harvest Staff, Herring Staff, Igneous Exaltation, Squirrel Squire Staff`
`/wikigive Cosmic Immaterializer, Plantation Staff, Saros Possession, Sirius, Sun Spirit Staff, Cosmilamp`
`/wikigive Tundra Flame Blossoms Staff, Void Concentration Staff, Flowers of Mortality, Tactical Plague Engine`

- [ ] Chaque créature reste tant que son buff est là et disparaît quand on l'annule (clic droit sur l'icône).
- [ ] Belladonna : trois pétales serrés, puis cinq en éventail vers le haut ; Cinder Blossom : trois braises en cloche qui restent au sol.
- [ ] Calamari's Lament : le calamar crache de l'encre et fonce sur les ennemis lointains ; Ethereal Subjugator : une demi-place chacun.
- [ ] Caustic Staff : épines qui donnent tour à tour cinq debuffs, seulement avec une arme d'invocation ou un outil en main.
- [ ] Dazzling Stabber : lames en éventail au-dessus de la tête, qui foncent en ellipse ; Herring Staff : harengs qui chargent.
- [ ] Dreadmine Staff : mines posées près des blocs, qui explosent toutes ensemble quand la tourelle disparaît.
- [ ] Harvest Staff : arme magique, citrouilles qui rebondissent ; Squirrel Squire : l'écureuil tombe doucement et lance des glands.
- [ ] Igneous Exaltation : lames en orbite ; clic droit = elles partent vers le curseur, chaque coup fait tomber trois petites lames.
- [ ] Plantation Staff (3 places) : graines, épines et spores ; sous 75 % de vie, la petite Plantera fonce sur les ennemis.
- [ ] Saros Possession et Sirius : prennent toutes les places libres et frappent plus fort avec plus de places.
- [ ] Tundra Flame Blossoms : trois fleurs, une place chacune ; Sun Spirit Staff : un seul esprit, rayons jaunes.
- [ ] Void Concentration Staff (3 places) : aura et orbes ; clic droit = trou noir qui grossit, attire les ennemis puis explose.
- [ ] Cosmic Immaterializer : demande 10 places ; Cosmilamp : 2 places ; Flowers of Mortality : 2,5 places.

## 303. Armes magiques de 2022 (Full Fandom)

`/wikigive Acid Gun, Aether's Whisper, Aetherflux Cannon, Anahita's Arpeggio, Coral Spout, Death Valley Duster`
`/wikigive Eidolic Wail, Flare Bolt, Frigidflash Bolt, Frost Bolt, Plague Staff, Plasma Rod, SHPC, Vehemence`
`/wikigive Recitation of the Beast, Seething Discharge, Shaderain Staff, Ultra Liquidator, Vesuvius`

- [ ] Acid Gun : trois jets en éventail ; Aether's Whisper : rayon qui se divise sur les blocs ; Plague Staff : 6 à 8 crocs.
- [ ] Aetherflux Cannon : une demi-seconde de montée en régime, puis paires de rayons qui se croisent et traversent les blocs.
- [ ] Anahita's Arpeggio : clés de sol lentes qui rebondissent et rendent confus ; plus aucune ne tourne autour du joueur.
- [ ] Coral Spout : boules de corail qui restent au sol comme des pièges ; Death Valley Duster : gros nuage de poussière.
- [ ] Eidolic Wail : trois ondes qui rebondissent et grossissent, de plus en plus fortes.
- [ ] Flare, Frigidflash et Frost Bolt : boules droites, sans chute, qui rebondissent sur les murs.
- [ ] Plasma Rod : contre un bloc, huit petits rayons plus forts ; sur un ennemi, Shadowflame.
- [ ] SHPC : orbes qui flottent puis explosent, sans consommer d'âmes et sans jauge sous l'icône ; clic droit = rayons rapides.
- [ ] Seething Discharge : une grosse boule et deux petits traits ; Shaderain Staff : deux nuages de pluie au plus.
- [ ] Ultra Liquidator : cinq lames, puis d'autres venues des côtés ; Recitation of the Beast : six faux en cercle.
- [ ] Vesuvius : pluie d'astéroïdes, clic droit = éventail depuis le bâton ; buff Molten en touchant ; Vehemence : Demon Flames 30 s.

## 304. Debuffs des armes (Full Fandom)

`/wikigive Winter's Fury, Hydraulic Volt Crasher, Wrathwing, Absolute Zero, Regulus Riot, Mirror Blade`
`/wikigive Phototerminator, Prism Destroyer, Endentant Bow, Elemental Eruption`

- [ ] Winter's Fury et Absolute Zero : Frostburn et Glacial State (ennemi figé un instant), plus de Frostbite.
- [ ] Hydraulic Volt Crasher : Electrified ; Wrathwing : Daybroken ; Regulus Riot : Ancient Astral Blight (particules jaunes et violettes).
- [ ] Mirror Blade : plus de Crush Depth.
- [ ] Phototerminator, Prism Destroyer, Endentant Bow, Elemental Eruption : pas d'erreur, les ennemis brûlent (deux modes).

## 305. Debuffs des ennemis au contact

Se laisser toucher par chaque ennemi et regarder les icônes de debuff.

- [ ] Full Fandom, `/wikispawn Stormlion`, `Viperfish`, `Cryon` : Electrified ; Crush Depth ; Frostburn (et parfois Glacial State).
- [ ] Full Fandom, `/wikispawn Mantis Shrimp`, `Aero Slime` : plus aucun debuff.
- [ ] Deux modes, `/wikispawn Boar Cat`, `Frost Hog`, `Glitch` : Feral Bite et Poisoned ; Frostburn et Frozen ; Vaporfied (et parfois Cursed).

## 306. Armes de Draedon's Arsenal et sans classe (Full Fandom)

`/wikigive Claret Cannon, Coldheart Icicle, Eye of Magnus, Lunic Eye, Stratus Sphere, Musket Ball`
`/wikigive Phaseslayer, Plasma Caster, Pulse Pistol, Pulse Rifle, Snake Eyes`
Les armes de la seconde ligne doivent d'abord être chargées à la Charging Station.

- [ ] Claret Cannon : rafales de 3 ; avec des Musket Balls, larmes rouges qui soignent 1 PV une fois sur deux ; plus de temps de recharge.
- [ ] Coldheart Icicle : épée courte, 1 dégât affiché, l'ennemi perd 2 % de sa vie à chaque coup ; rien sur Providence.
- [ ] Eye of Magnus et Lunic Eye : rayons qui suivent l'ennemi, explosent et infligent Marked ; le premier rend 1 PV et 25 de mana.
- [ ] Stratus Sphere : orbe dans la main ; grosse planète qui ralentit puis lâche des lames qui reviennent vers elle ; 6 au plus.
- [ ] Phaseslayer : plus elle tourne vite, plus elle fait mal ; lame plus courte quand la charge passe sous 25 %.
- [ ] Plasma Caster : grosse explosion verte, clic droit trois fois plus rapide ; Pulse Pistol et Rifle : le tir rebondit d'un ennemi à l'autre.
- [ ] Snake Eyes : la sentinelle tourne en carré autour de l'ennemi en tirant des lasers.

## 307. Munitions (Full Fandom)

`/wikigive Bloodfire Arrow, Elysian Arrow, Icicle Arrow, Vanquisher Arrow, Gold Bow`
`/wikigive Bloodfire Bullet, Flash Round, God Slayer Slug, Holy Fire Bullet, Hyperius Bullet, Handgun`

- [ ] Bloodfire Arrow : ne coûte plus de vie, rend 1 PV environ une fois sur trois.
- [ ] Elysian Arrow : une météorite tombe du ciel à chaque impact ; Icicle Arrow : vole droit et se brise en trois éclats.
- [ ] Vanquisher Arrow : traverse les blocs, un clone qui cherche les ennemis apparaît à mi-parcours.
- [ ] Bloodfire Bullet : plus on est resté longtemps sans être touché, plus elle fait mal.
- [ ] Flash Round : grand éclair blanc, ennemis confus ; Holy Fire Bullet : petite explosion à chaque impact.
- [ ] God Slayer Slug : après avoir touché, revient en bleu de derrière le joueur vers le curseur et explose.
- [ ] Hyperius Bullet : une seconde balle arrive du côté de l'écran et traverse l'ennemi.

## 308. Accessoires de Calamity (Full Fandom)

`/wikigive Asgard's Valor, Blood Pact, Deific Amulet, Draedon's Heart, Dynamo Stem Cells, Electrician's Glove`
`/wikigive Gladiator's Locket, Rover Drive, Old Die, Stress Pills, Heart of Darkness, Amalgamated Brain`
`/wikigive Elemental Gauntlet, Ethereal Extorter, Glove of Precision, Plagued Fuel Pack, Venerated Locket`
`/wikigive Void of Calamity, Yharim's Gift, Nebulous Core, The Transformer, Calamity`

- [ ] Gladiator's Locket : deux épées tournent autour du joueur en sens opposés ; Rover Drive : bouclier 10 s (15 défense), puis 20 s sans.
- [ ] Blood Pact : vie doublée ; un coup reçu sur quatre fait bien plus mal, avec un son, et donne Bloody Boost 10 s.
- [ ] Draedon's Heart : immobile sans rien utiliser, la vie remonte vite et la défense augmente ; plus de Nanomachines.
- [ ] Deific Amulet : trois étoiles tombent quand on est touché ; Amalgamated Brain : pluie sombre pendant l'invincibilité.
- [ ] Asgard's Valor : le dash fait une petite explosion dorée ; Dynamo Stem Cells : un tir sur cinq lance un mini oiseau.
- [ ] Electrician's Glove : frappe furtive, des étincelles et 1 PV rendu ; Venerated Locket : 15 couteaux en cercle sur une frappe furtive.
- [ ] Elemental Gauntlet : les coups de mêlée donnent On Fire!, Frostburn et Holy Flames.
- [ ] Plagued Fuel Pack : 3 s entre deux dashs ; Stress Pills : un coup ne retire que la moitié de l'adrénaline.
- [ ] Void of Calamity et Yharim's Gift : pluie de flammes, météores pendant l'invincibilité ; poussière de dragon en marchant (Yharim's Gift).
- [ ] Nebulous Core : à la mort, réveil avec 100 PV, puis 90 s d'attente ; étoiles autour du joueur.
- [ ] The Transformer : étincelles quand on est touché, balles ennemies renvoyées.

## 309. Butin des boss (Full Fandom)

- [ ] Tuer Signus en mode normal : 2 ou 3 Twisting Nether (Calamity++ : 10 à 12). Ouvrir son sac : 3 ou 4 (Calamity++ : 12 à 16).
- [ ] Ouvrir quelques sacs de Plantera : 8 à 11 Living Shard par sac (Calamity++ : 40 à 50).

## 310. Armures de Calamity (Full Fandom)

- [ ] `/wikigive Tarragon Horned Helm, Tarragon Breastplate, Tarragon Leggings` : casque à 3 de défense ; l'ensemble donne 3 sbires
      de plus et moins d'ennemis apparaissent. En Calamity++ : casque à 10 de défense.
- [ ] `/wikigive God Slayer Horned Greathelm, God Slayer Chestplate, God Slayer Leggings` : un coup de 80 ou moins ne fait que 1 dégât ; le dash
      se recharge en 35 s.
- [ ] `/wikigive Bloodflare Imp Mask, Bloodflare Body Armor, Bloodflare Cuisses` : +30 défense au-dessus de 80 % de vie. Dans la lave :
      encore +30 défense, et la vie remonte vite.
- [ ] `/wikigive Auric Tesla Royal Helm, Auric Tesla Body Armor, Auric Tesla Cuisses` : rester immobile 2 s augmente les dégâts affichés
      sur l'arme (+20 %), bouger les fait redescendre.

## 311. Boutiques des PNJ (Full Fandom)

- [ ] Merchant : après l'Eye of Cthulhu, vend l'Archery Potion à 2 or (4 en Hardmode, 8 après Moon Lord).
- [ ] Bandit : vend Kylie, Night Owl Potion et Dangersense Potion ; ne vend plus la Momentum Capacitor (Witch Doctor, après les trois
      boss mécaniques).
- [ ] Archmage : vend la Warmth Potion et la Coldheart Icicle ; ses pylônes sont toujours en vente quand il est heureux.

## 312. Piles d'armes de lancer

- [ ] Full Fandom : `/wikigive Cobalt Kunai, Rot Ball, Feather Knife, Titanium Shuriken`. Chaque lancer en consomme un ; environ un sur deux
      retombe au sol et se ramasse.
- [ ] Full Fandom : un Cobalt Bar donne 100 Cobalt Kunai en une seule pile.
- [ ] Calamity++ : un Cobalt Kunai se fabrique à l'unité (10 Cobalt Bar) et ne s'épuise pas.
- [ ] Delicious Meat : s'empile dans les deux modes ; en Full Fandom, elle est mangée et donne 2 h de buff.

## 313. Butin des Acid Rain

- [ ] Full Fandom : `/wikispawn Cragmaw Mire` avant le Polterghast, le tuer : Nuclear Rod, Spent Fuel Container et Nucleate Gello tombent.
- [ ] Bestiaire : le Skyfin montre les Skyfin Bombers (paliers 2 et 3) et l'Acid Eel le Vitriolic Viper (palier 3).

## 314. Objets d'invocation, Flesh Totem et lumière des abysses

Full Fandom : `/wikigive Eye of Desolation, Necroplasmic Beacon, Caustic Tear, Profaned Shard, Flesh Totem, Radiating Crystal`

- [ ] Eye of Desolation : ne marche que la nuit ; Profaned Shard : que le jour (Hallow ou Underworld).
- [ ] Necroplasmic Beacon : disparaît une fois utilisé dans le Dungeon ; Caustic Tear : reste.
- [ ] Flesh Totem : le premier contact fait moitié moins mal, puis débuff de 20 s ; pas d'effigie au-dessus de la tête.
- [ ] Un familier lumineux (Wisp, Radiator) rend les Abysses un peu moins sombres.

## 315. Crystyl Crusher, Exo Box, Hadal Stew

`/wikigive Crystyl Crusher, Exo Box, Hadal Stew`

- [ ] Full Fandom, Crystyl Crusher : clic gauche maintenu = un seul rayon qui casse les blocs ; clic droit = pioche normale. Calamity++ : l'inverse.
- [ ] Exo Box (deux modes) : Shift gauche double la vitesse du fauteuil, Shift droit la divise par deux.
- [ ] Full Fandom, Hadal Stew : 120 PV, 150 mana, Well Fed 60 minutes, 50 s de Potion Sickness.

## 316. Immunités, réduction de dégâts et autres champs des fiches

`/wikigive Bloodworm, War Arrow, Zerg Potion, Riptide, Reactive Pickaxe`

- [ ] Full Fandom : Zerg Potion 10 min, Riptide qui revient après ~4 s et va moins loin. Calamity++ : 7 min, valeurs de Calamity.
- [ ] Deux modes : War Arrow jamais consommée ; Reactive Pickaxe mine 10 blocs plus loin.
- [ ] Full Fandom : un Aero Slime ne s'empoisonne pas (Poisoned) ; un Giant Clam encaisse 30 % de dégâts en moins.
- [ ] Deux modes : armes du mod à attaque automatique (Hemorr-Rang, Infernum Kris, Snowgrave) : bouton maintenu = elles continuent.
- [ ] Full Fandom : 3 Defective Sphere empilées = 3 sphères en vol au plus (`/wikigive Defective Sphere`, plusieurs fois).

## 317. Minerais et barres qui se posent

`/wikigive Aegisalt Ore, Antlion Ore, Alloy Bar, Haunted Bar, Refined Violium, Strange Matter`

- [ ] Deux modes : chacun se pose et se reprend ; les minerais font des blocs, le reste une barre posée. L'Antlion Ore ne se casse pas avec une pioche de moins de 210 %.

## 318. Argent des ennemis et Spadefish

- [ ] Deux modes, `/wikispawn Hyperfish` : tué, il lâche ~1 or 50 (Normal) ou ~2 or 25 (Expert), plus ~2 argents.
- [ ] Full Fandom, `/wikigive Spadefish` : une pioche qu'on tient et qui creuse, sans rien lancer. Calamity++ : lancée, comme dans Calamity.
- [ ] Deux modes, `/wikispawn Blue Demon` : ni le feu ni le poison ne prennent sur lui.

## 319. Messages du wiki (Full Fandom)

- [ ] Se laisser toucher par la tête du Devourer of Gods : « THERE CAN BE ONLY LIGHT! », « YOU DEFY THE LIGHT! »... ; par sa queue : « A MERE OBJECT! ».
- [ ] Lancer le Boss Rush : une seule phrase, « Hmm? Ah, another contender. Very well, may the ritual commence! », et le premier boss arrive sans long dialogue.
- [ ] Yharon et Garon : une phrase à l'arrivée, deux à 55 % de vie, une à la mort ; en sortant de l'arène, « Are you trying to escape? ».
- [ ] Olistene et Umbrus (les deux modes) : une phrase à l'arrivée et à chaque changement de phase ; Umbrus en dit trois après sa mort.
- [ ] Parler plusieurs fois au Bandit avec une Raggedy Plush sur soi : « Hey wait, that stuffed animal, it's mine! » de temps en temps.
- [ ] Parler plusieurs fois au General pendant une invasion : « And they call this an army? How laughable... » de temps en temps.
- [ ] Mourir de la Plague : « ... didn't vaccinate. » ou « ...'s flesh was melted by the plague. ».
- [ ] XP-00 Hypnos (les deux modes) : quatre phrases de Draedon la première fois, « Proceed when ready. » s'il est déjà vaincu ; deux au début de la phase 2, quatre à sa mort.
- [ ] Adult Eidolon Wyrm (Full Fandom) : une phrase à l'arrivée, puis à 80, 60, 40, 20, 5 et 1 % de vie.
- [ ] Supreme Calamitas dans un monde For the Worthy : au cinquième bullet hell, « The problem is not your brother. The problem is your cousin. ».
- [ ] Même combat, à 6 % de vie : elle dit « Fine... things are about to get calamitous! », devient invincible 76 s (anneaux de fléchettes, Maelstrom, Sepulcher, les
      deux frères au ralenti, dix Soul Seekers, crânes), puis tout disparaît et le combat finit normalement. Arène nettement plus petite dès le début.

## Décisions en attente (pas des tests)

- [ ] (23/12) **Skyline Wings en Full Fandom** : leur page dit qu'elles ne font que planer (temps de vol 0), la page Wings leur
      donne 1,33 s de vol comme Calamity. Proposition : garder le vol (fait) et corriger la page de l'objet.

- [ ] (21/12) **Objets de Calamity cités sans page** (liens rouges les plus fréquents du wiki en ligne, venus des
      navbox et des changelogs) : Earth (30), Planetary Annihilation (20), Lunar Kunai (14),
      Celestial Claymore (12), puis des reliques, trophées et meubles Sacrilegious. Ils existent en
      jeu (cités, donc pas masqués). Proposition : leur écrire une page tirée du jeu, comme pour les objets du mod, avec
      la mention « absent de l'ancien Fandom » et `{{mode}}` là où Full Fandom diffère (recette désactivée). Ou les
      laisser en lien rouge ?
- [ ] (21/12) **Martian Madness de Caelus** : un seul événement partagé entre le monde et Caelus (fini dans l'un, fini
      dans l'autre), dans les deux modes. D'accord, ou deux événements séparés ?
- [ ] (18/12) **Pitchblende** : sans page sur le Fandom (citée par six pages), donc Calamity++ seulement ; en Full
      Fandom, les planétoïdes du haut de Caelus sont tout en Primordial Ore. Autre choix : la garder dans les deux modes,
      puisque la page Caelus du Fandom la décrit. Le Boss Rush remplace le Vision of the Tyrant (absent) en attendant.
- [ ] (18/12) **Housing de Caelus** : fait pareil dans les deux modes. Les torches éclairent aussi partout sous 7,5 %
      d'altitude (l'air y est respirable) ; concernées : torches qui s'éteignent dans l'eau, lampes, lanternes, bougies.
      D'accord, ou lumières seulement dans les maisons, même en bas ?

- [ ] (14/12) **Abyssal Flames sur Supreme Calamitas** : la page fait infliger Abyssal Flames par ses tirs (3 à 15 s) ;
      Calamity y met déjà Vulnerability Hex / Brimstone Flames. Fait dans les deux modes, en plus. Garder ainsi, ou Full
      Fandom seulement (Calamity++ plus facile) ?
- [ ] (14/12) **Taming d'Olistene** (absente de la page Taming) : proposé et fait : rester 45 s cumulées dans une maison
      fermée de Caelus pendant le combat. D'accord, ou une autre idée ?
- [ ] (14/12) **Noms secrets restants** : « Crab secret » (un Barocrab invincible poursuit le joueur ; s'il le touche, le
      personnage meurt définitivement), « Fanny » (une IA joue à la place du joueur, qui la guide par le chat), « Xeroc »
      (le jeu se ferme à la mort et le fichier du personnage est supprimé, le fond d'écran de Windows change). Proposé :
      Crab secret avec une mort « définitive » qui laisse un fantôme (pas de fichier supprimé), et rien pour les deux autres.
- [ ] (14/12) **Contenu en attente de conception** (repéré cette nuit, rien de fait) : Jelly Monsoon (sa page la fait arriver
      une fois par minute en moyenne et l'invoque avec l'Overloaded Sludge, qui appelle déjà le Slime God), Umbrus Eclipse
      (supprime le monde), Five Pebbles (biome sans gravité, ennemis absents, construction bloquée jusqu'à un boss absent),
      les quatre Biomass de la Primordial Life (une recette de 8 matériaux chacune à inventer), Malice Mode et Nightmare
      Mode (Legendary items, Sanity).
- [ ] (14/12) **Void Queen** (boss du Nest de The Void, cité par les pages The Void et Subworlds, sans page) : à concevoir
      ensemble (rien de fait). **Exo Mech Summoning Items** (Crystal Skull, Jet Rec Radio, Seismometer, Neural Activation
      Flare, Stellar Locus, Shady Gazing Skull : chaque Exo Mech séparément) : liés à la décision Codebreaker / Exosphere
      ci-dessous, et Oizys et Nortazzo n'existent pas ; en attente.

- [ ] (12/12) **Profaned Desert** : d'après le wiki, perdre contre Providence change le monde entier en Torrefied Tephra
      et détruit tous les blocs posés (fin de partie). Proposition : en Full Fandom seulement, et derrière une option de
      config désactivée par défaut (destruction du monde du joueur) ; pas en Calamity++. À trancher.

- [ ] (12/12) **Exo Mechs** : le wiki les fait combattre dans The Exosphere (portail de Rusted Pipes). Le Codebreaker de
      Calamity les appelle toujours dans le monde, dans les deux modes. Proposition : en Full Fandom, le Codebreaker ne
      les appelle plus (seulement The Exosphere) ; en Calamity++, les deux. À trancher.

- [ ] (11/12) **Nightmare Mode** (addon inventé « Tranquility Mod ») : deux objets inventés à bandeau « old content »
      n'existent que dans ce mode (Xemilumeniscent Staff, 1/250 en cassant les Bulb Trees de l'Abyss ; Deathwish, 0,05 %
      sur tout ennemi, choix d'un « cadeau » permanent avec un malus). Le mode n'existe pas dans le mod : le créer (une
      difficulté de plus, à concevoir ensemble), donner ces objets sans le mode, ou les laisser de côté (proposé pour
      l'instant) ?
- [ ] (11/12) **God Slayer Helm** (butin de Sigmund, 5 %) : la page God Slayer armor a trois casques (Horned Greathelm,
      Helmet, Mask) ; lequel, ou un au hasard ?

- [ ] (04/12) **Giant Plantera Bulb en double** : Calamity 2.2.2 en a déjà une (tuile `GiantPlanteraBulb`, 5 × 5, qui
      pousse sur la Vernal Soil ; verte, rose en Hardmode, cassée près d'un joueur : Plantera, 10 Spores, 30 nuages de
      spores) — la page la décrit, sans le stade doré. Notre version du 03/12 (8 × 9, 3 à 6 bulbes placés au chargement
      du monde, stade doré après le Moon Lord) fait doublon. Proposé : retirer la nôtre et ajouter à celle de Calamity
      le stade doré (10 Life Fruits + Rare Plantera Fruit après le Moon Lord) et l'image du wiki, dans les deux modes ;
      les bulbes déjà posés dans les mondes disparaîtraient. Ou garder les deux ?
- [ ] (04/12) **Noms vandalisés des boss officiels** : les infobox de The Slime God nomment ses slimes « Red mothafucka »,
      « Why He Ourple », « Slime LOSER » (et le boss « I would totally smash the slime god ») ; celle de Calamitas nomme
      Cataclysm « Spazmatyzm 2.0 ». Seuls leurs éléments sont appliqués pour l'instant. Renommer en jeu, en Full Fandom
      seulement (proposé), dans les deux modes, ou jamais ?

- [ ] (03/12) **Town Slimes** : la page dit « three / {{fantag}} six » sans dire lesquels sont d'un addon. Les six sont
      faits dans les deux modes ; à garder, ou trois seulement en Full Fandom (lesquels ?) ? Toxic Slime : la « Suspicious
      Crate » n'a pas de page (A/B dans `docs/OBJETS_CITES.md`, section 9).

- [ ] (03/12) **Devil of Vehemence** : Taming proposé (la toucher avec 5 Love Potions lancées ; 3 en Calamity++) ;
      recette de la Vehement Prayer inventée (5 Entropic Bar + 10 Ashes of Annihilation à l'Altar of the Accursed).

- [ ] (03/12) **Sigmund** : Taming proposé (rester 90 s à moins de 20 blocs sans le frapper ; 60 s en Calamity++).

- [ ] (03/12) **Sanguine Shimmer** : « after 10 in-game minutes » : 10 minutes réelles (choisi) ou 10 minutes de l'horloge
      du jeu (10 secondes réelles) ? Tout le Shimmer du monde change à la fois (le mod ne peut pas créer de liquide).

- [ ] (03/12) **Unstable Calamity** : (1) « All other Godseeker mode bosses are able to be summoned » après elle : bloquer
      les boss d'après la Moon Lord (Profaned Guardians, Providence, Ceaseless Void...) tant qu'elle n'est pas vaincue ?
      Rien n'est bloqué pour l'instant. (2) Calamity++ : garder la mort instantanée, ou de gros dégâts (ex. 1000 qui
      respectent les frames d'invincibilité) ? (3) Taming proposé : tenir un Ogscule près d'elle 30 s. (4) FreakyBob
      (« dial FreakyBob », 50 Depressed Cephalopods) : le Depressed Cephalopod est une référence à une creepypasta de Bob
      l'éponge (Trivia), donc exclu comme les autres références ; je propose de laisser FreakyBob de côté aussi (le
      Calamitous Certificate EX, son butin, la rappelle). (5) **The Calamity** : même question (1) (« All other challenges
      are able to be summoned » : bloquer tous les boss tant qu'elle n'est pas vaincue ?), Taming proposé (Ogscule 30 s).

- [ ] (03/12) **Profusion** : Taming proposé (poser 50 Glowing Mushrooms au sol à moins de 10 blocs, il les absorbe ;
      30 en Calamity++). Ses objets sans page (Supreme Glowing Mushroom, Mask, Trophy, Lore) : A/B dans
      `docs/OBJETS_CITES.md`.

- [ ] (03/12) **Steam Geyser** : la page décrit un jet seulement quand un joueur est au-dessus, qui propulse vers le haut
      (Calamity : jet régulier, sans propulsion). Fait dans les deux modes ; ou Calamity++ comme Calamity ?

- [ ] (03/12) **Mirage Mallah** : Taming proposé (esquiver 6 fois la frappe renforcée qui clôt les Shadow Fists ; 4 en
      Calamity++). Canopic Jar (invocation) et Accursed Artifact (butin) faits en Calamity++ seulement (option A de
      `docs/OBJETS_CITES.md` section 10) : en Full Fandom, il ne s'appelle que par `/wikispawn`. Garder A, ou B (les deux
      dans les deux modes) ?

- [ ] (03/12) **Bizhaarim** : Taming proposé (« Fed me to the sharks » : poser 10 Shark Fins au sol près de lui ; 5 en
      Calamity++). Pas de butin (l'infobox n'en donne pas ; le Bizhaarim Trophy n'a ni page ni image) : en ajouter en
      Calamity++ ?

- [ ] (03/12) **Amazon / Amazon Prime** : écartés (marques réelles, contenu grossier), comme les références à d'autres
      œuvres ; d'accord ? Astrageldon Slime sauté (page {{Historical}}).

- [ ] (03/12) **Débuffs de recharge** : en Full Fandom et en Calamity++, les 5 débuffs s'affichent en plus des icônes
      de recharge de Calamity, et la recharge de la ruée de God Slayer passe à 35 s (page) au lieu de 45 s. Proposition :
      Calamity++ garde 45 s et n'affiche que l'icône de Calamity (pas de doublon) ?
- [ ] (03/12) **Giant Shell et Flame-Licked Shell** : comportement du wiki (Shell Speed Boost au coup reçu, épines,
      lenteur) en Full Fandom seulement, Calamity++ garde la ruée ralentie et la parade de Calamity (comme la Slime
      Puppet Staff). D'accord, ou le wiki dans les deux modes ?

- [ ] (03/12) **Wulfrum Armor** : la page décrit l'armure Wulfrum de Calamity telle qu'elle était peu après 2.0.1.005
      (bonus répartis autrement, Bastion +13 défense, canon 10 dégâts) : fait en Full Fandom seulement. D'accord ?

- [ ] (03/12) **Xeroc** : (1) la Boss Rush (« Challenge-rush ») demande Xeroc vaincu : fait en Full Fandom seulement ;
      aussi en Calamity++ ? (2) butin sans page (Guan Dao, Primordial Soul, Ascension, Xeroc's Grand Rock, sac) : A/B dans
      `docs/OBJETS_CITES.md`, section 10. (3) « 120 blocks away » pour la ronde des Wisps : mis à 60 cases (bord de
      l'arène de 120 cases de large), sinon ils seraient hors de l'écran.

- [ ] (04/12) **Meatmetal Sans** : les attaques du wiki (lot 77) remplacent l'IA du Ravager en Full Fandom seulement ;
      aussi en Calamity++ (la version minimale y est déjà dans les deux modes) ?

- [ ] (04/12) **Meatmetal Sans, missile (Death)** : à 0,01 % par image (page), il tombe en moyenne au bout de 2 min 47 :
      la plupart des combats en Death finissent ainsi, sans victoire. Garder la valeur de la page ? Il retire aussi tous
      les ennemis du monde (pas les PNJ de ville ni les créatures) : « every other entity » voudrait dire les PNJ aussi.

- [ ] (04/12) **Goozma** : (1) Calamity++, version Pre-Hardmode : défense 10 et DR 10 % (au lieu de 100 et 50 %, impossibles
      à blesser avant le Hardmode) ? (2) Taming proposé : lui faire absorber 100 Gel. (3) Dégâts des vassaux au dixième
      en Pre-Hardmode (la page n'a qu'une valeur). (4) Apparition : sludges absorbées par King Slime pendant la pluie,
      transformation 3 s après la dernière.

- [ ] (04/12) **The Starborn Moth** : (1) Taming proposé : lui faire absorber 5 fées (critters) relâchées près d'elle.
      (2) Phase finale à 50 % (la page ne le dit pas). (3) La Starborn Princess apparaît à sa mort (Trivia), en plus
      d'arriver après Providence : garder l'arrivée après Providence en Full Fandom (sa page le dit) ?

- [ ] (04/12) **Martian Madness d'après la Moth** : (1) les 16 ennemis des vagues sans page (Arean..., Old Shuttle,
      Shockskater...) : les inventer (versions renforcées des Martiens) dans les deux modes, en Calamity++ seulement, ou
      pas du tout (`docs/OBJETS_CITES.md`) ? (2) Points proposés : Martian Saucer 10, les autres 1 (le tableau de la page
      n'en donne que quatre). (3) Empyreon, Mechawyrm et la sphère sans Taming (mini-boss d'événement) : d'accord ?

- [ ] (04/12) **Scorinfestation** (La Ruga) : la page dit « convertit les objets du joueur en objets Scoria jusqu'à la
      défaite de La Ruga ». J'ai fait une version réversible (originaux rendus à la défaite). Autres possibilités :
      définitive (objets perdus, fidèle mais dur), ou réversible en Calamity++ et définitive en Full Fandom.
- [ ] (04/12) **Route de la viande** (Crabulon intoxiqué) : faite dans les deux modes, avec `/wikimeat` pour la tester
      (les 2 147 483 647 Delicious Meat sont impossibles à réunir). Le remplacement des Yharic Delight par de la Meat
      (Notes) seulement en Full Fandom. Autre possibilité : la route en Full Fandom seulement.
- [ ] (04/12) **The Big Cheese** : fait avec la proposition A de OBJETS_CITES (Deep Brie en Calamity++ seulement, donc pas
      de Big Cheese en Full Fandom) ; pas de Culturing ni d'objet Cheese Cutters (pas d'image) ; deux répliques écartées
      (« WHAT THE F... », parodie de Kraft). A ou B ?
- [ ] (04/12) **Garon** : le Delicious Worm (invocation) n'a pas de page : fait en Calamity++ seulement, donc Garon ne
      s'invoque pas en Full Fandom (OBJETS_CITES : A appliqué, ou B = Delicious Worm dans les deux modes) ; Taming proposé (10
      Delicious Meat jetées sur lui) ; pas de condition « après The Devourer of Gods » (la page dit « intended ») ; Dragon
      Acid (sans page) faite d'après l'infobulle de l'infobox. À trancher.
- [ ] (04/12) **Lore et trophées des boss du mod** (lots 100 et 101) : faits dans les deux modes (pages Lore items, Trophies
      et Boss Masks) alors que OBJETS_CITES proposait A (Calamity++ seulement) ou B pour ceux de Profusion et de la Starborn
      Moth. À confirmer.
- [ ] (04/12) **Supreme Cryogen** : invocation choisie (Cryo Key dans la neige la nuit après l'Elemental Ending : la page
      ne dit pas comment) ; 4 éclats de 25 000 PV (la page ne dit pas combien ; l'image en montre 16) ; Taming proposé
      (le mener dans l'Underworld) ; même boss dans les deux modes. Supreme Calamitas « après Supreme Cryogen » (page
      Supreme Calamitas) pas appliqué : à trancher.
- [ ] (04/12) **Scramodogen** : Taming proposé (le mener dans la Jungle en surface : le Cryogen vert) ; PV fixes à 15 000
      dans toutes les difficultés (« 15000 health to be exact ») ; même boss dans les deux modes. À trancher.
- [ ] (04/12) **Hydra** : le Hydra de la page (sans classe, 15 balles explosives, un tir par combat de boss) est fait en
      Full Fandom seulement (sa page met ses stats en `{{mode}}`) ; Calamity++ garde celui de Calamity et l'Arms Dealer
      n'y vend pas les Explosive Shotgun Shells. À garder ainsi ?

- [ ] (04/12) **Yald'xoroath** : fait dans les deux modes (superboss, pas de Taming). Sa page demande Xeroc **et Zeratros**
      vaincus : Zeratros n'existe pas dans le mod (pas de page jouable), seul Xeroc est demandé. Son butin (Falsehood, The
      Lightmare, Slithering Scepter, Abyssal Reaper, Staff Of Trapped Souls, Indignation, Unbelievable Orb, lore) n'a pas
      de page : A = rien (comme maintenant), B = objets inventés en Calamity++ seulement (`docs/OBJETS_CITES.md`, section 10).

- [ ] (04/12) **Crabulon** : (1) phase passive (Mushy, départ avec la Delicious Meat) faite en Full Fandom seulement ;
      aussi en Calamity++ ? (2) Seconde phase et départ à 1 % (lot 76) : Full Fandom seulement aussi ? Pas encore faits : l'apparition avec 2 147 483 647 Delicious Meat et le
      Crabulon « intoxiqué » de la Delicious Meat Ending. (3) Note de la page « manger un Yharic Delight pendant le combat
      change tous les Yharic Delights en Delicious Meat » : contredit le Taming (même geste) ; je propose de ne la faire
      qu'en dehors de la phase passive.

- [ ] (03/12) **Ceasing Void** : Taming proposé (le faire percuter 20 murs à pleine course ; 10 en Calamity++).

- [ ] (03/12) **Parchemins et Enchanted Tumor** : la page *Scrolls* dit « deux parchemins à la fois » (fait ainsi) ; la page
      Enchanted Tumor (marquée « à supprimer » sur le wiki) dit qu'il faut ce covering pour en avoir deux. Garder 2 sans
      rien, ou 1 de base et 2 avec l'Enchanted Tumor (2 % dans les sacs de boss en Revengeance) ?

- [ ] (03/12) **Objets cités sans page** : deux fonctionnements (A/B) par objet dans `docs/OBJETS_CITES.md` (matériaux,
      armes, ensembles, groupes, parchemins WIP, anciens objets de Calamity, ennemis). Réponds A, B ou autre par ligne.
- [ ] (01/12) **Draedon's Forge** : avec le Particle Accelerator, la recette du wiki s'applique (65 536 Delicious Meat,
      Particle Accelerator...). Proposé : garder aussi l'ancienne recette en Calamity++ ?

- [ ] (01/12) **Decayed Flahium** : les Flahium Bars se décomposent en 72 min (inventaire et sol seulement). Proposé :
      dans les deux modes ; ou en Calamity++, pas de décomposition ?

- [ ] (01/12) **Après Umbrus** : la page dit que « tous les ennemis ont 50 % de vie en plus et le double de dégâts ». Pas
      appliqué : dans les deux modes, Full Fandom seulement, ou pas du tout ?
- [ ] (01/12) **Pandora** : Taming proposé (30 notes d'instrument près d'elle ; 15 en Calamity++).
- [ ] (30/11) **The Forbidden Lantern** : Taming proposé (tenir une torche à moins de 40 blocs de lui pendant 60 s).
- [ ] (30/11) **Hydrogen** : Taming proposé (rester dans l'eau du Sunken Sea près de lui).
- [ ] (30/11) **Phytogen** : Taming proposé (lui laisser manger 10 ennemis de la peste).
- [ ] (30/11) **Carcinogen** : Taming proposé (rester dans l'eau près de lui).
- [ ] (30/11) **Pathogen** : Taming proposé (rester près de la Nurse).
- [ ] (30/11) **Oxygen** : Taming proposé (le mener dans la forêt en surface).
- [ ] (30/11) **Ionogen** : Taming proposé (le mener dans le Désert) ; l'eau qui tue pendant tout le combat (page) gardée
      dans les deux modes ? Seuils de capacité choisis : 1,5 / 3 / 8 % de sa vie en 2 s.
- [ ] (30/11) **Stamina Meter** : dans les deux modes comme la page (en Calamity++, pertes plus douces ?). Et parler aux
      PNJ : la page dit que ça fait baisser la jauge sous le titre « Gaining Stamina » ; appliqué : baisse en Full Fandom,
      hausse en Calamity++. D'accord ?
- [ ] (29/11) **The Wall of Bronze** : Taming de la page (« Lead the Wall of Bronze to the opposite side of the world ») =
      il arrive à 100 blocs du bord opposé sans avoir été frappé ; l'Ancient Console se pêche (1 sur 20, lave du Crag,
      après Yharon) faute de génération du monde. À valider.
- [x] (20/11, résolu le 30/11) **Polyphemalus** : la page Taming le cite bien : « Perform 70 laps around polyphemalus » ;
      appliqué (comme les tours de l'Eye of Cthulhu), le concours de regards proposé est retiré.
- [ ] (20/11) **Seraph Tracers** : le Fandom les appelle « Celestial Tracers » (redirection, `reports/renames.md`). Renommer
      l'objet de Calamity comme Graydron / Murasama ? Pour l'instant, alias pour les recettes seulement.

- **Récompenses du Taming** (31/10) : 2 propositions par récompense dans `docs/decisions.md` (section Taming).
- **Difficulté du Taming** (31/10) : propositions boss par boss pour Calamity++ dans `docs/decisions.md` (section Taming).

- [ ] (19/11) **Grand Thunder Cnidrion** : Taming absent de la page (proposition : 15 s dans l'Océan) ; le Desert
      Medallion invoque ce boss le jour au lieu du Desert Scourge, dans les deux modes (en Calamity++, garder le Desert
      Scourge à toute heure ?). Son butin cite Thunder Talon, Storm-Cnidriling Staff et Didgeridoo, sans page (sprite du
      Thunder Talon seulement) : les créer en Calamity++ ? À trancher.
- [ ] (19/11) **Calamity Sword** : la page en fait l'amélioration du Swordsplosion sans recette. Proposition : en Calamity++,
      Swordsplosion + 10 Ashes of Calamity + 5 Ashes of Annihilation à la Cosmic Anvil ; en Full Fandom, sans recette. À trancher.
- [ ] (19/11) **Acidsighter** : la page Taming ne le cite pas ; proposition faite (20 s dans l'Océan propre). Et « Defeating
      it will unlock the Acid Rain » : dans Calamity, l'Acid Rain vient après l'Eye of Cthulhu. Proposition : en Full Fandom
      seulement, l'Acid Rain naturelle attend la défaite de l'Acidsighter. À trancher.
- [ ] (19/11) **Wulfrum Excavator, après sa défaite** : « All Vanilla Pre-Hardmode ores start to grow over time,
      expanding into nearby Stone Blocks or Ice Blocks ». Proposition : en Full Fandom seulement, une case de minerai
      pré-Hardmode s'étend de temps en temps dans la pierre ou la glace voisine (comme la Corruption). À trancher.
- [ ] (19/11) **Pyrogen, après sa défaite** (page, « Aftermath ») : « Defeating Pyrogen will free the Guide » (le Guide
      n'arriverait qu'après Pyrogen, fin du Hardmode !) et « Scoria Ore spawns in the Abyss » (Calamity la fait apparaître
      après Golem ? à vérifier). Proposition : ni l'un ni l'autre en Calamity++ ; en Full Fandom, le Guide ne vient
      qu'après Pyrogen et la Scoria apparaît à sa première défaite (en plus de la règle de Calamity). À trancher.
- [ ] (19/11) **Pyrogen, Hellstorm** : la page donne au contact pendant le Hellstorm {{dv||300|500|6666}} et Dragon Fire
      **30 minutes**. Appliqué tel quel dans les deux modes ; en Calamity++ proposer 1 min de Dragon Fire et 6666 → 700 ?
- [ ] (29/10, en partie tranché le 30/10 : Exo Gladius porté avec sa page, Microcell Cut créée d'après la Disease ;
      restent Elemental Shiv et Lucrecia) Shortstrike, dernières armes du tableau : **Exo Gladius** (ancien objet retiré en 2022 ; sa page invente
      une explosion et une **parade au clic droit**, en conflit avec le Shortflurry comme le lancer du Galileo),
      **Microcell Cut** (attribuée à Tales of the Aquatic, addon inventé : arme inventée, à créer), **Elemental Shiv**
      et **Lucrecia** (armes refaites ou remplacées par Calamity : Lightspeed). À porter, et comment ?
- [ ] (29/10) Disgusting Meat et Ha-pu Fruit : objets inventés par le Fandom, homonymes d'objets créés plus tard par
      Calamity. En Full Fandom, objet du Fandom à la place de celui de Calamity ?
- [ ] (29/10) Divine Intervention : épée inventée que l'index relie à tort au projectile HolyFlame ; à créer ?
- [ ] (29/10) Dragonfolly renommée « The Magnificent Lightning Avian » par le Fandom : à ajouter au glossaire ?
- [ ] (29/10) Portages en Full Fandom des objets refaits après 2.0.1.005 (470 candidats, `docs/DIFF_FANDOM.md`) :
      lesquels, dans quel ordre ? Et les 51 objets inventés ou en partie inventés : à refaire selon leur page ?
- [ ] Les chiffres du système d'éléments (`docs/decisions.md`) : à juger en jouant.
- [ ] Les addons : tous classés (29/10, `docs/decisions.md` section 11) ; reste à décider comment intégrer leurs pages.
