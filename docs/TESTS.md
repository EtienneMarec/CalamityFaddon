# Checklist de test en jeu

À dérouler après chaque passe. Une section par passe ; on coche `[x]` ce qui est validé, on note `KO :` + description
sous une ligne qui ne va pas. Les tests restés ouverts des passes précédentes restent à faire.

**Périmètre** : ce fichier couvre **tout ce qui est implémenté**. Ce qui n'est pas encore fait (portage des 264 autres
contenus retirés, équilibrage Calamity++, sacs de trésor, barres posables...) est dans `docs/ROADMAP.md` et n'a rien à
tester ici. Les décisions qui t'attendent sont en bas de ce fichier.

Astuces : `/wikigive` + une ligne de test collée telle quelle (ex. `/wikigive Lot du 29/10 : Leeching Dagger, Bloody
Rupture, ...`) donne tous les objets nommés (empilables par 99, les noms introuvables sont listés) ; Cheat Sheet / Hero's
Mod pour les PNJ.

---

## Portages de l'ancien Calamity (réorganisé le 19/11)

Le code porté a déjà marché dans sa version d'origine : ce qui peut casser, c'est l'adaptation (API de tModLoader
modernisée, valeurs et recettes du wiki) et les classes de Calamity 2.2.2 qu'il réutilise telles quelles (cas de
l'Effluvium Bow et de la Mist Arrow refaite). L'auto-test vérifie déjà le chargement, les noms, les recettes, le butin,
les stats et les textures. Il reste deux choses à faire en jeu.

### Test rapide (un par lot)

Faire apparaître le lot (Cheat Sheet) et utiliser chaque objet une fois : nom et sprite corrects, l'attaque ou l'effet
se déclenche, projectiles visibles, rien d'anormal dans le chat, pas de plantage. Si quelque chose cloche : `KO :` sous
la ligne, et la description attendue est dans « Référence » plus bas.

- [ ] Lot du 29/10 : Leeching Dagger, Bloody Rupture, Ancient Shiv, Eutrophic Shank, Tomatus, Night's Stabber, Spore Knife, Caliburn, True Caliburn, True Night's Stabber, Terra Shiv, Blood Relic, Wulfrum Axe, Wulfrum Hammer, Waraxe, Warblade, Corrupted Crusher Blade, Crimson Crusher Blade, Mandible Claws, Mandible Bow, Raider's Glory, Bittercold Staff, Shadowdrop Staff, Hell Burst, Crystal Blade, Marnite Spear, Temporal Floe Sword, Sylvan Slasher, Animus, Blade of Enmity, Brimlash Buster, Phoenix Blade, Trinity, Fulguration Halberd, Mariana, Aquatic Dissolution, Impaler, Spectre Rifle, Star Cannon EX, Brimstone Flameblaster, Hadopelagic Echo, Crystal Flare Staff, Bouncing Betty, Latcher Mine, Quasar, Marked Magnum, Revivify Potion, Purified Jam, Dualpoon, Triploon.
- [ ] Lot du 30/10 : Arcanum of the Void, Exo Gladius, Seabow, Redtide Sword, Seashell Boomerang, Urchin Spear, Urchin Flail. Armes de l'océan : **dans les deux modes**, à côté des armes actuelles de Calamity.
- [ ] Lot du 31/10 : Cursed Capper, The Reaper, Warbanner of the Sun, Alchemical Flask, Red Bow, Luminous Striker, Wulfrum Blade, Lazinator, Charged Dart Blaster, Acceleration Round, Cadance Potion, Shattering Potion, Frigid Bulwark, Marnite Bayonet, Bloody Edge, True Bloody Edge, Terra Edge, Magnum, Lightning Hawk, Magnum Rounds, Plague Hive, Catastrophe Claymore, Devastation, Armored Digger, Draedon's Remote, Alpha Virus. **Full Fandom** : nos portages des objets remplacés (Cursed Capper, Luminous Striker, The Reaper, Warbanner of the Sun, Rusty Medallion, Alchemical Flask, Red Bow, Marnite Spear, Marnite Bayonet) ; **Calamity++** : les objets actuels de Calamity sous ces noms.
- [ ] Lot du 02/11 : Arctic Arrow, Enhanced Nano Round, Superball Bullet, Holy Wrath, Penumbra, Profaned Rage, Titan Scale, Triumph, Monkey Darts, Sky Stabber, Sticky Spiky Ball, Bouncy Spiky Ball, Verdant, Golden Gun, Gauss Dagger, Gauss Pistol, Magna Striker.
- [ ] Lot du 13/11 : Astral Blade, Coral Cannon, Clamor Noctus, Plague Keeper, Poison Pack, The Enforcer, Tesla Potion, Yharim's Stimulants, Divine Retribution, Hell's Sun, Fish of Light, Fish of Night, Molecular Manipulator, Dodu's Handcannon, Yanmei's Knife, Gatling Laser, Old Power Cell, Shroomite Visage, Acidic Rain Barrel, Nychthemeron, Sea Urchin, Cosmic Elemental, Calamitas' Brew, Revengeance et Death (objets de difficulté), Alpha Ray, Elemental Excalibur.
- [ ] Lot du 19/11 : ancienne Wulfrum armor (5 casques, plastron, jambières ; rendu porté, bonus d'ensemble).

### À tester en détail

**Classes de Calamity refaites depuis** (`python tools/legacy_risks.py`, liste complète dans `reports/legacy_risks.md`) :
le portage réutilise un projectile ou une classe de base de Calamity qui a changé depuis la version d'où il vient.
Vérifier que l'effet décrit dans « Référence » est bien celui qu'on voit. Déjà validés en jeu, donc retirés : Aquatic Discharge, Cosmic Shiv, Diseased Pike, Energy Staff, Galileo Gladius, Lazhar, Sandslasher, Seabound Staff, Shock Grenade, Solar Flare, Soul Edge, Spore Knife, Starfall.

- [ ] **Ancient Shiv** : `BaseShortswordProjectile`
- [ ] **Bloody Rupture** : `BaseShortswordProjectile`
- [ ] **Bouncing Betty** : `TotalityFire`
- [ ] **Brimlash Buster** : `Brimlash2`, `BrimlashProj`
- [ ] **Caliburn** : `BaseShortswordProjectile`
- [ ] **Charged Dart Blaster** : `ChargedBlast`
- [ ] **Divine Retribution** : `TeslaAura`
- [ ] **Eutrophic Shank** : `BaseShortswordProjectile`
- [ ] **Fulguration Halberd** : `BaseSpearProjectile`
- [ ] **Gauss Dagger** : `GaussFlux`
- [ ] **Impaler** : `FuckYou`
- [ ] **Latcher Mine** : `BarrelShrapnel`, `TotalityFire`
- [ ] **Leeching Dagger** : `BaseShortswordProjectile`
- [ ] **Magna Striker** : `OpalStrike`
- [ ] **Marnite Spear** : `BaseSpearProjectile`
- [ ] **Night's Stabber** : `BaseShortswordProjectile`
- [ ] **Phoenix Blade** : `FuckYou`
- [ ] **Quasar** : `RadiantExplosion`
- [ ] **Sky Stabber** : `StickyFeatherAero`
- [ ] **Star Cannon EX** : `AstralStar`
- [ ] **Tomatus** : `BaseShortswordProjectile`
- [ ] **Urchin Spear** : `BaseSpearProjectile`, `UrchinSpikeFugu`
- [ ] **Wulfrum Staff** : `WulfrumBolt`

**Comportement changé d'après la page** (pas celui du vieux code, voir `docs/decisions.md`) :

- [ ] Mariana (bulles)
- [ ] Hadopelagic Echo (ondes)
- [ ] Animus (dégâts au hasard)
- [ ] Temporal Floe Sword (horloge)
- [ ] Impaler (Vampires tués d'un coup)
- [ ] Purified Jam (une fois par personnage et par monde, Invincible)
- [ ] Cursed Capper, Luminous Striker (ne traverse pas), The Reaper
- [ ] Draedon's Remote (Taming d'Astrum Aureus)
- [ ] Sticky Spiky Ball (Slimed, 7 balles)
- [ ] Yanmei's Knife (effets Kami réécrits)
- [ ] Elemental Excalibur (13e couleur : gris)

### Référence : comportement attendu des portages

Descriptions des passes précédentes, gardées pour comparer (ce ne sont plus des cases à cocher ; « (validé) » = déjà vu
en jeu).


**Lot du 29/10**

- Portages du 29/10 (nuit, Cheat Sheet) : épées courtes retirées avant 2.0.1.005, en estoc, avec jauge Shortstrike et
      Shortflurry du tableau (clones = l'estoc lui-même) :
  - **Leeching Dagger** (Hive Mind) : un ennemi touché lâche une sangsue violette qui cherche un ennemi et soigne de
        2 PV ; Shortflurry : +5 PV par coup
  - **Bloody Rupture** (Perforators) : un ennemi **tué** lâche un orbe de sang qui soigne de 2 PV ; Shortflurry :
        explosions de sang
  - **Ancient Shiv** (Dark Caster) : un ennemi **tué** laisse un nuage bleu 5 s qui blesse ; Shortflurry : +5 %
        vitesse de mêlée
  - **Eutrophic Shank** (Eutrophic Ray, après Desert Scourge) : chaque estoc projette une étincelle qui reste au sol ;
        Shortflurry : Eutrophication
  - **Tomatus** (l'ancienne Flameburst Shortsword, recette du wiki) : un ennemi touché explose (On Fire! 3 s) ;
        Shortflurry : Hellfire
  - **Night's Stabber** (recette : Leeching Dagger ou Bloody Rupture, Ancient Shiv, Spore Knife, Tomatus) : un ennemi
        touché libère une énergie sombre qui cherche un autre ennemi ; Shortflurry : +3 PV par coup, épines de 5 blocs,
        Cursed Inferno, +5 % vitesse de mêlée
  - **Caliburn** (ancienne Excalibur Shortsword) : estoc qui scintille ; **True Caliburn** (Caliburn + Broken Hero
        Sword) : chaque estoc tire un rayon violet à l'horizontale ; **True Night's Stabber** (Night's Stabber + Broken
        Hero Sword) : rayon vert ; **Terra Shiv** (les deux « True » + Living Shards) : lame verte qui perce trois fois.
        Les rayons partent aussi des clones du Shortflurry. Shortflurry (29/10) : Caliburn, un coup fait jaillir un rayon
        vers le haut et un vers le bas ; True Caliburn, un rayon de 20 blocs qui lâche des colonnes de lumière tous les 4
        blocs ; True Night's Stabber, un rayon de 15 blocs qui perce tout, soigne de 5 PV par coup et lance des boules de
        feu maudites tous les 5 blocs ; Terra Shiv, un rayon de 30 blocs qui se divise en 3 (20 % des dégâts), Ichor 20 s
        et +5 PV par coup
  - **Wulfrum Leech Dagger** (inventée, recette à l'enclume en fer) : se consomme à chaque coup (pile de 999),
        toujours 1 dégât sans critique, plus 0,5 % de la vie max de l'ennemi (tête des vers seulement) ; Shortflurry : plus
        consommée pendant 3 s
- Portages du 29/10 (2) (Cheat Sheet) : **Blood Relic** (la nuit, Blood Moon immédiate ; reste dans l'inventaire) ;
      **Wulfrum Axe** / **Wulfrum Hammer** (outils) ; **Waraxe** (hache) et **Warblade** : un coup critique inflige War
      Cleave (icône du debuff, l'ennemi prend nettement plus de dégâts) ; **Corrupted Crusher Blade** (Cursed Inferno,
      critique : -10 défense) ; **Crimson Crusher Blade** (Ichor, critique : contact de l'ennemi -5) ; **Mandible Claws**
      (très rapides) ; **Mandible Bow** (arc)
- **Raider's Glory** (arc : flèches d'Ichor plus rapides, les ennemis touchés ont Midas et lâchent plus d'argent) ;
      **Bittercold Staff** (bâton : 2 à 5 pics de glace à tête chercheuse, Frostburn)
- **Shadowdrop Staff** (Hive Mind : pluie de gouttes sombres vers le curseur, un ennemi par goutte) ; **Hell Burst**
      (chaîne de pointes de feu comme la Crystal Vile Shard, On Fire!, la dernière plus grosse)
- **Crystal Blade** (épée : lent nuage de poussière de cristal qui traverse 3 ennemis ; lâchée par le Crystal
      Crawler) ; **Marnite Spear** (lance de vrai corps à corps, pré-Hardmode)
- **Temporal Floe Sword** : rayon de glace qui se divise en deux sur un ennemi ou un bloc ; à midi les deux rayons
      partent vers le haut, à 12 h 30 l'un vers le bas, à 18 h 00 l'autre vers la droite ; Glacial State et Frostburn
- **Sylvan Slasher** : vendue 5 platine par le Bandit après Providence ; entailles au curseur tant qu'on maintient
      le clic, la discrétion monte (armure rogue), des vagues partent parfois du joueur à l'opposé du curseur
- **Animus** : les dégâts affichés changent après chaque coup (800 à 10 000) ; Brimstone Flames. **Blade of Enmity** :
      très rapide, Brimstone Flames, un bonus de vitesse de mêlée ne compte qu'au quart
- **Brimlash Buster** : un coup sur deux environ fait le triple de dégâts ; à chaque coup, soit le grand trait vers le
      curseur (il se divise), soit quatre traits autour du joueur (gauche, droite, diagonales hautes)
- **Phoenix Blade** : tuer un ennemi le fait exploser (On Fire! autour) et laisse deux flammes qui rendent 10 PV au
      contact et disparaissent après ~3 s ou sur un bloc
- **Trinity** : 4 traits de gemme de la même couleur (rouge, bleu ou violet) qui s'arrêtent au premier ennemi ou bloc ;
      **Fulguration Halberd** : épée au clic gauche, lance au clic droit, Burning Blood
- **Mariana** : chaque coup fait éclater 4 ou 5 bulles qui rebondissent partout, touchent 3 ennemis, vivent ~2 s ;
      **Aquatic Dissolution** : 3 lances tombent au-dessus du curseur, traversent le sol 1 s puis rebondissent deux fois
- **Impaler** (pieux enflammés, un sur trois explose ; un Vampire meurt en un coup) ; **Spectre Rifle** (balles de
      mousquet → âmes à tête chercheuse, clic droit maintenu = zoom)
- **Star Cannon EX** (étoiles astrales roses avec Astral Infection, étoiles de Starfury, étoiles tombées) ;
      **Brimstone Flameblaster** (lâché par Cataclysm, consomme du gel, boules qui rebondissent 5 fois)
- **Hadopelagic Echo** : rafale de 4 ondes qui grossissent pendant 1 s (dégâts aussi), rebondissent ; deux échos
      arrivent de côté au plus toutes les 2 s ; Crush Depth. **Crystal Flare Staff** : flammes de givre qui explosent
- **Bouncing Betty** : vendue 4 argent par le Bandit après un boss mécanique ; la grenade rebondit sur les ennemis en
      explosant et explose au sol ; en attaque furtive, éclats et étincelles (On Fire!)
- **Latcher Mine** : vendue 3 argent par le Bandit après un boss mécanique ; la mine colle à l'ennemi et explose 3 s
      plus tard (6 flammes) ; en attaque furtive, elle reste au sol 14 s et lâche aussi des éclats
- **Quasar** (Astrum Deus, 10 %) : le couteau attire les ennemis (pas pendant un boss), éclate en 3 couteaux et une
      explosion astrale avec pluie d'étoiles ; en attaque furtive, chaque couteau éclaté explose aussi
- **Marked Magnum** (pré-Hardmode, sans munitions, jamais de critique, Marked 8 s) ; **Revivify Potion** (3 min :
      chaque coup reçu rend 1/15 des dégâts)
- **Purified Jam** : The Slime God en lâche 6 à 8 **une seule fois** par personnage et par monde (un second kill
      avec le même personnage n'en donne plus ; un autre personnage en reçoit) ; 10 s sans dégâts ni la plupart des
      debuffs (5 s en Death Mode), Potion Sickness 30 s
- **Dualpoon** / **Triploon** : 2 ou 3 harpons en éventail, sans chaîne, qui reviennent au joueur après ~350 px

**Lot du 30/10**

- (30/10) **Arcanum of the Void** (sac du Ceaseless Void, Expert) : poussière violette autour du joueur quand la
      barrière est prête ; un coup est annulé, explosion et 4 énergies sombres qui cherchent les ennemis 4 s ; recharge
      90 s affichée comme l'esquive de Calamity (partagée avec les autres esquives)
- (30/10) **Exo Gladius** (Draedon's Forge) : estoc rapide qui fait exploser l'ennemi (image du wiki), sprite du wiki à sa
      taille (64×68, plus de sprite rapetissé) ;
      plus de clic droit ; pendant le Shortflurry, les projectiles ennemis proches sont renvoyés vers le curseur (solo),
      et tous les 5 estocs une salve de 8 comètes exo qui soignent de 2 PV chacune
- (30/10) Armes de l'océan d'avant la refonte de mai 2022, **dans les deux modes**, à côté de Reed Blowgun, Urchin
      Mace et Fishbone Boomerang (le wiki a une page pour chacun) : **Seabow** (flèche + gerbe d'eau lente), **Redtide Sword**
      (tourbillon qui grossit puis éclate), **Seashell Boomerang** (boomerangs sans limite ; furtif : coquillages),
      **Urchin Spear** (lance + dard, Poisoned 10 s), **Urchin Flail**
      (vendu 2 or par le Sea King, boule qui revient et lance une épine)

**Lot du 31/10**

- (31/10) Objets remplacés par Calamity que le wiki ne connaît pas — **Full Fandom** : nos portages ; **Calamity++** :
      l'objet actuel sous le nom du wiki (Thermocline Blaster s'appelle « Cursed Capper », Reality Rupture « Luminous
      Striker », The Old Reaper « The Reaper », Warbanner of the Righteous « Warbanner of the Sun », Scion's Curio « Rusty
      Medallion », Alchemical Decanter « Alchemical Flask », Ghost Bracelet « Red Bow », Marnite Deconstructor « Marnite
      Spear »). Portages : **Cursed Capper** (balles maudites), **Luminous Striker** (javelot qui ne traverse pas, éclats
      qui montent), **The Reaper** (Reaper Shark 10 % ; faux qui frappe 12 fois, Crush Depth ; furtif : 4 faux),
      **Warbanner of the Sun** (Profaned Guardians ; +20 % mêlée au contact des ennemis, animé, ballon porté), **Rusty
      Medallion** (tirs à distance : parfois 3 gouttes d'acide du ciel), **Alchemical Flask** (Plague sur soi, +2 % de
      dégâts), **Red Bow** (pêché dans le Dungeon avant Skeletron : +10 discrétion, +3 défense, moins d'aggro)
- (31/10) Dans les deux modes : **Wulfrum Blade / Bow / Staff** (à côté du Wulfrum Screwdriver, Blunderbuss,
      Prosthesis), **Lazinator** (lasers violets ou verts qui traversent 2 ennemis), **Charged Dart Blaster** (gerbe de
      fléchettes + trait qui se divise ; clic droit : trait rebondissant qui explose, Plague), **Acceleration Round**
      (balle qui accélère), **Cadance Potion** (+25 % vie max, +5 régénération, moins d'ennemis, Regeneration et Lifeforce
      bloqués), **Crumbling / Shattering Potion** (Armor Crunch en mêlée et spy, +5 / +8 %), **Frigid Bulwark** (+13
      défense, pas de recul, protège l'équipe au-dessus de 25 % de vie, Ice Barrier sous 50 %). **Marnite Bayonet** :
      Full Fandom (le canon blesse au contact) ; Calamity++ : le Marnite Repulsion Shield s'appelle « Marnite Bayonet »
- (31/10) **Portages** : Bloody Edge (soin 50 %), True Bloody Edge (lame jaune), Terra Edge (rayon vert, soin) se
      fabriquent d'après le wiki ; Magnum / Lightning Hawk : avec un boss, 3 tirs puis plus rien jusqu'à sa défaite ;
      Magnum Rounds chez l'Arms Dealer avec un des pistolets ; Plague Hive : abeilles quand on est touché, ennemis
      proches infectés de Plague
      ; Catastrophe Claymore (éclairs rouges, bleus ou jaunes qui explosent) et Devastation (décharges qui tombent du
      ciel vers le curseur)
- (31/10) **Armored Digger** (après Plantera, cavernes ; Cheat Sheet pour le faire venir) : grand ver mécanique, lance
      des débris ; butin : Demonic Bone Ash, Mysterious Circuitry, Dubious Plating, parfois le Draedon's Remote
- (31/10) **Draedon's Remote** : la nuit avant Plantera, appelle les trois boss mécaniques ensemble, plus résistants
      (Destroyer plus gros), dégâts subis +20 % ; chacun lâche des Mysterious Circuitry et Dubious Plating (en Full
      Fandom aussi) ; utilisé pendant Astrum Aureus (sans l'avoir touché) : Astrum Aureus est apprivoisé
- (30/10) L'estoc des épées courtes portées qui ont un sprite du wiki (Caliburn, Leeching Dagger, Night's Stabber,
      Bloody Rupture, Aquatic Discharge...) dessine maintenant ce sprite, comme leur icône
- (31/10 soir) **Alpha Virus** (Ancient Manipulator : Epidemic Shredder, 5 Luminite Bar, 25 Plague Cell Canister) :
      cellule lente avec une aura verte qui touche à travers les blocs, 6 seekers à l'impact ; frappe furtive : seekers
      qui tournent autour. La recette de Celestus du wiki le demande

**Lot du 02/11**

- Munitions portées (recettes du wiki) : Arctic Arrow (gèle 0,5 s), Enhanced Nano Round (Confused, 2 nanomachines à la
      mort de l'ennemi), Superball Bullet (lente, accélère à chaque rebond ou ennemi traversé)
- Potions portées (recettes du wiki) : Holy Wrath (+12 % dégâts, Holy Flames, enlève Wrath), Penumbra (discrétion plus
      rapide, plus la nuit et pendant une éclipse), Profaned Rage (+12 % critique, enlève Rage), Titan Scale (+5 défense, et
      +25 pendant 10 s après un coup d'épée), Triumph (moins de dégâts de contact des ennemis blessés)
- Armes portées (recettes du wiki) : Monkey Darts (Venom ; frappe furtive : 3 fléchettes qui rebondissent), Sky Stabber
      (4 boules flottantes au plus, clic droit les supprime, plumes en frappe furtive), Sticky Spiky Ball (colle aux ennemis
      et aux blocs, Slimed), Bouncy Spiky Ball (ricoche d'ennemi en ennemi), Verdant (yoyo qui lance des feuilles de
      cristal), Golden Gun (trait d'ichor, Ichor 8 s)
- Gauss Dagger (charge ; deux coups rapprochés sur un ennemi font apparaître un flux magnétique), Gauss Pistol (charge ;
      le tir reste en place une demi-seconde en se chargeant puis part très vite, gros recul), Magna Striker (rafales au
      hasard d'éclats d'opale et de frappes magna qui grossissent) : recettes du wiki

**Lot du 13/11**

- Astral Blade (recette du wiki) : frappe plus fort, recule plus et critique plus souvent sur un ennemi en pleine vie
      (x2 à 100 %, x1 à 0 %) ; explosion de poussière bleue et orange au-dessus de 50 % de vie ; Astral Infection ;
      presque insensible aux bonus de vitesse de mêlée (25 %)
- Coral Cannon (Sea King, 2 or) : petits coraux sans munitions, un sur cinq gros (deux fois plus de dégâts) qui
      immobilise brièvement un ennemi normal (pas pendant un boss)
- Clamor Noctus (recette du wiki : 10 exemplaires) : trois projectiles tombent du ciel vers le curseur ; les étoiles
      se collent 2 s à l'ennemi ou au sol puis explosent (Moon Burnt) ; parfois un Night Wyvern, très puissant
- Plague Keeper (recette du wiki) : chaque coup lance un nuage vert qui traverse les blocs, sème des abeilles et
      s'efface au bout d'une seconde ; trois abeilles au contact ; Plague
- Poison Pack (recette du wiki, pile de 3) : autant de boules que la pile, qui roulent au sol (Poisoned) ; frappe
      furtive : la boule relâche des nuages de spores ; clic droit : toutes les boules disparaissent
- The Enforcer (recette du wiki) : chaque coup fait apparaître cinq flammes au-dessus de l'ennemi, qui foncent sur
      les ennemis proches (God Slayer Inferno) ; lame lumineuse posée au sol
- Tesla Potion (recettes du wiki, 8 min) : aura électrique du Tesla's Amulet autour du joueur ; les ennemis touchés
      ralentissent (Galvanic Corrosion) et prennent Static Discharge 3 s
- Yharim's Stimulants (recettes du wiki, 30 min) : +6 % dégâts, +2 % critique, +8 défense, +6 % réduction des
      dégâts, +15 % vitesse, minage plus rapide
- Divine Retribution (recette du wiki) : cinq lances jaillissent d'en dessous vers le curseur, traversent les blocs,
      cherchent les ennemis et explosent (Holy Flames, Crush Depth)
- Hell's Sun (recette du wiki, pile de 10) : boules qui traversent les blocs, s'arrêtent puis lâchent de petits
      soleils explosifs ; frappe furtive : deux fois plus de soleils, boule plus durable ; clic droit : supprime les boules
- Fish of Light / Fish of Night : pêchés en Hardmode dans le Hallow souterrain / la Corruption ou le Crimson
      souterrains (prise peu commune) ; clic droit : 2 à 5 âmes de lumière / de nuit
- Molecular Manipulator (recette du wiki, avec le Nullification Pistol) : chaque balle change l'ennemi touché (taille,
      dégâts de contact, recul, défense, petite poussée) ; jamais les boss
- Dodu's Handcannon (pas de recette utilisable : voir décisions) : coques de cacahuète très rapides qui explosent,
      quelle que soit la balle
- Yanmei's Knife (recette du wiki) : entaille verte devant soi, puis 3 s d'attente ; sur un boss, un mini-boss ou un
      ennemi pendant un boss : son de l'Adrenaline, Kami Injection (plus rapide, plus de dégâts, traînée verte) et Kami
      Flu sur la cible (lueur verte, perd de la vie, encaisse plus)
- Gatling Laser (recette du wiki) : maintenir le clic ; après un court chargement, rafale de lasers rouges imprécis
      (On Fire!) ; s'arrête sans mana ou sans charge (la charge baisse en tirant)
- Old Power Cell (recette du wiki) : invoque Golem dans le temple (devant un mur du temple), même avant Plantera ;
      pas consommée ; refusée hors du temple
- Shroomite Visage (recettes du wiki) : 11 défense, lance-flammes plus forts ; avec le plastron et les jambières en
      shroomite : furtivité à l'arrêt
- Acidic Rain Barrel (recette du wiki) : tonneau qui roule à travers les ennemis et éclate contre un mur en éclats
      et gouttes acides ; frappe furtive : rebondit trois fois, plus de gouttes
- Nychthemeron (recette du wiki, pile de 10) : boules qui flottent et ralentissent, deux orbes (lumière et ténèbres)
      tournent autour du joueur par boule puis foncent sur les ennemis quand la boule casse ; clic droit : rappel ;
      frappe furtive : toutes les boules d'un coup
- Sea Urchin : ennemi de l'océan (pas dans la Sulphurous Sea) qui bondit vers le joueur, Venom au contact, lâche
      15 à 25 Urchin Stingers
- Cosmic Elemental : ennemi rare des cavernes (comme un Granite Elemental, se roule en boule), Confused au contact ;
      épées rares (Bone Sword, Starfury, Enchanted Sword, Arkhalis)
- Calamitas' Brew (recettes du wiki, 15 min) : +5 % de vitesse, flammes autour de la lame ; les coups de mêlée et
      de spy infligent Abyssal Flames (ennemi assombri, particules rouge sang, perd de la vie, -6 défense)
- Revengeance et Death (à un autel, sans ingrédient ; dans le Starter Bag en Expert) : Revengeance active ou
      désactive le mode (seulement en Expert), Death de même (seulement en Revengeance) ; refusé pendant un boss ; l'icône
      de difficulté de Calamity suit
- Alpha Ray (recette du wiki, avec la Genesis de Calamity) : clic gauche, trois rayons parallèles et des lasers ;
      clic droit, un rayon qui se sépare en deux au bout de sa course ; tout traverse les blocs
- Elemental Excalibur (recette du wiki, Draedon's Forge) : un rayon de couleur différente à chaque coup (13 couleurs
      dans l'ordre : rouge, orange qui revient, jaune qui se sépare, vert clair qui suit le joueur, vert qui cherche les
      ennemis, turquoise qui accélère à travers les blocs, cyan qui appelle trois rayons, bleu clair qui ralentit, bleu qui
      rebondit, violet qui accélère et ralentit, fuchsia, rose qui sème des rayons, gris qui traverse tout) ; soigne au
      contact ; clic droit : coup direct à dégâts doublés ; nom en arc-en-ciel

**Lot du 19/11**

- Lot AM : ancienne Wulfrum armor (5 casques, plastron, jambières) : rendu porté, bonus d'ensemble (+5 défense sous
      50 % de vie).

---

## Passe 0 — Démo : Zweihandromeda

- [x] L'objet apparaît, nom « Zweihandromeda », sprite correct dans l'inventaire
- [x] L'épée est tenue par la poignée, dans la main
- [x] Coups alternés : un vers le bas, le même vers le haut, orientés vers le curseur
- [x] Des étoiles (Stratus Star) tombent du ciel sur l'ennemi touché
- [x] L'ennemi touché reçoit le debuff Moon Burnt (= Nightwither de Calamity), 3 s, particules violettes
- [x] L'icône du debuff Moon Burnt est celle du wiki (flamme bleue), plus celle de Calamity (`Assets/Overrides/`)
      KO (21/10) : l'icône au-dessus des boss venait de l'affichage de Calamity, qui ne passait pas par le remplacement.
      Corrigé et validé le 21/10
- [x] Recette au Cosmic Anvil : Stratus Sphere, Galileo Gladius, Crescent Moon, **Night's Gaze**, 25 Lumenyl,
      37 Depth Cells, 4 Ascendant Spirit Essence, 8 Auric Bar (recette du wiki, voir 2.1)

---

## Passe 1 — Fondations (nuit du 21/10)

### 1.1 Vocabulaire et renommages du wiki (`Localization/en-US/Mods.CalamityMod.hjson`)

- [x] Le mod se charge sans erreur de localisation (pas de fichier renommé en `.legacy` dans `Localization/`)
- [x] Murasama s'appelle **Graydron**
- [x] Uelibloom Bar/Ore → **Tarragon Bar/Ore** ; Uelibloom Brick garde son nom
- [x] Astrum Deus (boss, barre de vie, sac, trophée, masque) → **Astral Deus** ; Hide of Astrum Deus garde son nom
- [x] Nightwither → **Moon Burnt** : le jeu n'affiche pas les debuffs d'un ennemi au survol. Prendre la
      **Fandom Test Vial** (Cheat Sheet, objet de debug) : clic droit pour choisir « Moon Burnt », clic gauche pour
      se l'appliquer → nom « Moon Burnt », icône bleue du wiki et description dans ta barre de buffs
- [x] Rogue Emblem → **Spy Emblem** ; infobulles des armes rogue : « spy damage », « Spy » au lieu de « Rogue »
- [x] Contrôles : « Covering Ability 1..7 » au lieu de « Accessory Ability »
- [x] Draconic Swarmer (invoqué par la Dragonfolly) → **Tempest Toddler**
- [x] Les textes réécrits gardent leurs mises en forme : survoler **Chalice of the Blood God** → la ligne
      « Grants immunity to Bleeding, Burning Blood... » montre les noms de debuffs en couleur (pas de texte brut
      du genre `[cbuffplr:Bleeding]`), et la phrase dit « this covering » au lieu de « this accessory »

### 1.2 Stats du wiki (`WikiData/stats.json`, 1204 objets, 67 PNJ)

Contrôlé automatiquement par `tools/selftest.py` (toutes les valeurs du JSON). En jeu, vérifier surtout le ressenti :
- [x] Graydron (Murasama) : 50 % de critique ; dégâts **2200 en Calamity++** (validé 21/10), **3001 en Full Fandom**
      (3001 était sa valeur dans Calamity 2022 : Full Fandom seulement, page `{{mode|3001|2200}}`) — à vérifier en Full
- [x] Ark of the Cosmos : 2000 dégâts
- [x] Un objet modifié en vitesse (ex. Absolute Zero, `use` 20 → 19) frappe à la bonne cadence, sans bug d'animation
- [x] Une arme à plusieurs tirs par usage (ex. Clockwork Bow) tire toujours correctement
- [x] Un ennemi modifié (ex. Aero Slime, défense 10) : PV et défense cohérents avec le wiki (`/` Cheat Sheet → NPC)
- [x] Rien de cassé côté prix de vente (pas d'exemple précis testé, semble bon)
- [x] Une arme de spy (rogue) a aussi les stats du wiki : Garnet (ex-Malachite) 65 dégâts, Cinquedea 36 ; et une
      épée « tenue » : Galileo Gladius `use` 10 (ces objets étaient oubliés avant la correction du 21/10)

### 1.3 Recettes du wiki (`WikiData/recipes.json`, bilan dans `reports/recipes.md`)

Chaque recette changée est vérifiée par l'auto-test ; en jeu, contrôler surtout le comportement :
- [x] Aerospec Breastplate : 11 Aerialite Bar, 10 Cloud, 5 Rain Cloud, 2 Feather au **Sky Mill**
- [x] Abyss Candle : Lumenyl au lieu de Torch
- [x] Une recette avec groupe « A/B » accepte les deux objets. Exemple : **Crystal of the Wicked** (« Shadow Scale /
      Tissue Sample ») : le jeu n'affiche que l'objet représentatif du groupe (Shadow Scale), comme « Any Iron Bar ».
      Tester : avoir des **Tissue Sample** et aucune Shadow Scale (+ le reste) → la recette doit être fabricable ; le
      survol de l'ingrédient affiche « Shadow Scale / Tissue Sample »
- [x] **En Calamity++** : une recette d'origine absente du wiki est toujours là (ex. Acidwood depuis Acidwood Wall).
      (En Full Fandom elle disparaît : vérifié le 21/10.)
- [x] Les recettes de Calamity à condition gardent leur condition. Exemple : **Decryption Computer** (recette modifiée
      par le wiki : 10 Dubious Plating, 10 Any Copper Bar, 15 Glass à l'enclume) est verrouillée au palier 1 de
      l'arsenal de Draedon : dans un monde neuf, la recette affiche sa condition et n'est pas fabricable ; après
      avoir utilisé une **Schematic (Sunken Sea)** (Cheat Sheet), elle le devient
- [x] Shimmer : une transmutation du wiki fonctionne (Unpurified Gel) (liste dans `WikiData/recipes.json` → `shimmer`)
- [x] Le guide (« Guide → objets craftables ») ne plante pas et affiche les nouvelles recettes

### 1.4 Système d'éléments (`Common/Elements/`, `WikiData/elements.json`)

Données et immunités vérifiées par l'auto-test ; en jeu :
- [x] Infobulle de Graydron : ligne « Elements: Slash, Machine » colorée, sous les dégâts
- [x] Zweihandromeda : « Elements: Dark, Magic, Stab »
- [x] Frapper un Aero Slime (vulnérable Fire/Dark) avec une arme Fire : dégâts doublés, **chiffre de dégâts jaune**, plus
      de texte « Vulnerable! » (changé le 22/10)
- [x] Avec une arme Poison sur l'Aero Slime : **chiffre gris**, pas de texte « Resisted », pas de debuff Envenomed
- [x] Noms des debuffs d'éléments (Fandom Test Vial) : Numbed, Ablaze, Waterlogged, Envenomed, Corroded, Radiation Sickness,
      Shocked, Punctured, Lacerated, Discombobulated, Hexed, Incapacitated, Smitten, Damned, Malfunctioning
      (aucun effet sur le joueur : normal, le wiki ne décrit les effets que sur les ennemis)
- [x] Effets d'éléments sans icône au-dessus des ennemis : particules propres à l'élément (glace pour Cold, sang pour
      Stab/Slash, étincelles pour Electricity, fumée sombre pour Dark...) et légère teinte de l'ennemi
- [x] Full Fandom : chaque coup applique tous les effets ; Calamity++ : seulement de temps en temps (25 % / 15 %)
- [x] Un ennemi Chilled/Shocked est visiblement ralenti ; un boss l'est moins
- [x] Les projectiles d'une arme élémentaire (arc, bâton) appliquent aussi les effets
- [ ] Multijoueur (si possible) : les debuffs se voient chez les deux joueurs (non testé, accepté le 22/10)

### 1.5 Matériaux du wiki générés (218, `WikiData/items.json`)

- [x] Alloy Bar, Yharim Bar, Crystal of the Cyborg existent (Cheat Sheet), avec leur sprite et leur infobulle
      (pas encore posables : pas de tuiles, normal)
- [x] Un matériau animé (Essential Essence Bar, Galactica Singularity) s'anime dans l'inventaire et flotte au sol
- [x] Alloy Bar se fabrique (recette du wiki) et sert dans d'autres recettes (guide)
- [x] Le prix de vente et la rareté (couleur du nom) sont cohérents
- [x] Aucun sprite n'est énorme ou décalé dans l'inventaire
- [x] **Yharim Bar jeté au sol** : géant (x16, comme l'image de sa page), posé sur le sol, ramassable en touchant
      n'importe quelle partie ; taille normale dans l'inventaire (ajouté le 22/10, les deux modes)
- [x] Yharim Bar au sol : version **détaillée** (celle de l'image du wiki), plus le sprite agrandi

### 1.6 Butin du wiki (bilan dans `reports/loot_applied.md`)

- [x] Aero Slime peut lâcher Skyline Wings (3 %)
- [x] Desert Scourge (mode **normal**, monde Classic) lâche Parched Scale, Profaned Shard, Ocean Crest ; **pas** d'Abyss
      Bar (condition Post-Golem ignorée)
- [x] Desert Scourge en **Expert**, Full Fandom comme Calamity++ : lâche son **sac** (corrigé le 22/10 : le Full Fandom
      retirait le sac, absent de l'infobox du boss mais documenté par la page Treasure Bag)
- [x] Desert Scourge : apparaît avec toute sa vie (barre pleine), pas 5 000 sur 750 000 (corrigé le 22/10 : les
      segments du ver n'avaient pas le ratio de vie de la tête)
- [x] **Calamity++, Expert** : le sac du Desert Scourge contient en plus Parched Scale (10-16), Profaned Shard, Coral /
      Seashell / Starfish (7-11), Aero Stone... (drops de sa page + page Treasure Bag) ; rien ne tombe en double
- [x] **Full Fandom, Expert** : le Desert Scourge lâche **directement** Parched Scale (10-16), Profaned Shard, Ocean
      Crest, une arme... **et** son sac, qui ne contient que ce que liste la page Treasure Bag (Ocean Crest, masque,
      armes à 33 %, Aero Stone, Sand Cloak, Coral / Seashell / Starfish ; pas de Victory Shard, objet introuvable)
- [x] En Expert, un boss ne lâche pas en double ce qui est déjà dans son sac
- [x] Le bestiaire affiche les nouveaux drops (Skyline Wings sur l'Aero Slime, Parched Scale sur le Desert Scourge) et,
      en Full Fandom, plus ceux qui ont été retirés (corrigé le 22/10)
- [x] Un ver (Eater of Worlds) ne lâche son butin qu'une fois
- [x] Desert Scourge (mode normal) lâche aussi **3-8 Abyss Bar** (la condition « Post-Golem » n'est pas affichée sur
      le wiki : supprimée le 22/10) et un **Sandy Angling Kit** (porté le 22/10) ; Conquest Fragment : 25-30
- [x] Sandy Angling Kit : clic droit = objets de pêche (Tackle Box, Angler Hat, potions de pêche...), Golden Bug Net
      seulement après Skeletron ; sprite de 2022
- [x] **Conditions de butin** (nuit du 22/10) : dans le bestiaire, des drops affichent leur condition (ex. Devil Fish,
      Gulper Eel : Lumenyl « After defeating Calamitas » ; Heat Spirit : Essence of Chaos « In Hardmode ») ; avant
      Calamitas, un Devil Fish ne lâche pas de Lumenyl de ce drop, après oui (Boss Checklist / Cheat Sheet pour marquer
      le boss vaincu)
- [x] **Butin des pages d'objets** (nuit du 22/10) : le Wall of Flesh lâche aussi 3-5 Twisted Tendril, Plantera 4-8
      Essence of Babil, les Zombies parfois de la Disgusting Meat (visible dans le bestiaire) ; en Full Fandom, le Wall
      of Flesh garde tout son butin vanilla
- [x] **Portages de la nuit du 22/10** (Cheat Sheet) : Bleached Angling Kit (clic droit, lâché par l'Aquatic Scourge),
      Seabound Staff (une étoile de mer sbire au curseur), Effluvium Bow (2 flèches, flèches en bois → Mist Arrow),
      Regenator (vie max divisée par 2, régénération rapide), Storm Spray (jet d'eau qui goutte), Aquatic Discharge
      (estoc, étincelles au sol quand un ennemi meurt)
- [x] Second lot : Solar Flare (yoyo, explosions sacrées), Diseased Pike (lance, Plague Seekers), Crimslime Staff et
      Corroslime Staff (un slime sbire chacun, le buff disparaît quand le slime meurt)
- [x] Troisième lot : Gehenna (deux boules de feu tombent du ciel toutes les 10 s, explosion rouge persistante),
      Shock Grenade (explose en éclairs ; furtive : aura électrique et éclairs à tête chercheuse ; se fabrique par 100)
- [x] Quatrième lot : Mana Jelly (+20 mana, régénération à l'arrêt), Fungal Carapace (spores quand on est touché),
      Amidias' Spark (étincelles quand on est touché), Energy Staff (tourelle), Beetle Juice ; le Starspawn Helix Staff
      s'appelle **Godspawn Helix Staff**
- [x] Cinquième lot : Starfall (5 étoiles tombent sur le curseur), Storm Dragoon (rafale, consomme peu de balles),
      Soul Edge (âmes fantomatiques, Crush Depth)
- [x] Devil Fish (bestiaire) : Depth Cells « After defeating Calamitas » (1-2), Abyss Ore « After defeating Golem » (3-9),
      une seule ligne d'Abyss Ore (corrigé le 22/10)
- [x] Diseased Pike : la lance pointe dans la bonne direction (corrigé le 22/10)
- [x] Energy Staff : la tourelle reste là où on la pose (corrigé le 22/10 : ancienne tourelle immobile)
- [x] Desert Scourge (mode normal) : peut aussi lâcher Seabound Staff, Storm Spray ou Aquatic Discharge (25 % chacun)
- [x] Conquest Fragment (Pearl Shard) : sprite du wiki (éclat bleu et doré) dans l'inventaire et au sol, **dans les
      deux modes** ; idem Victide Bar, Divine Bar, Parched Scale (liste : `reports/sprites.md`)
- [x] **Full Fandom** : des objets au sprite refait depuis 2022 reprennent celui du wiki (ex.
      The Ballista, Purified Gel, Exoblade, Radiant Star) ; **Calamity++** : sprites actuels
- [x] Aucun sprite remplacé n'est coupé, décalé ou énorme dans l'inventaire (en Full Fandom, parcourir Cheat Sheet)

---

## Passe 2 — Modes de fidélité (`docs/MODES.md`)

Contrôlé par `python tools/selftest.py --mode all`. En jeu :
- [x] Config « Calamity Fandom » : « Fandom accuracy » à 2 choix (Full Fandom / Calamity++, Calamity++ par défaut) +
      option de debug « Disable Calamity++ balancing » ; changer demande un rechargement
- [x] Monde créé en Calamity++ puis ouvert en Full Fandom : message orange à l'entrée (pas de message entre
      Calamity++ et son option de debug)
- [x] Full Fandom : un objet récent de Calamity n'a plus de recette. Exemple : **Acidwood Sword** (établi, Acidwood) ;
      en Calamity++ elle se fabrique
- [x] Desert Scourge : 350 000 PV du wiki (ratio x87,5) **dans tous les modes** (validé le 21/10)
- [x] Full Fandom : Acidwood ne se fabrique plus depuis Acidwood Wall (recette absente du wiki)
- [x] Full Fandom : un PNJ récent masqué n'apparaît plus naturellement. Exemple : **Slab Crab** (couches de l'Abysse)
- [x] Full Fandom : les marchands ne vendent plus d'objet masqué. Exemple : la **Dryad** ne vend plus d'**Astral Grass
      Seeds** en Hardmode (Calamity++ : oui) ; un objet masqué déjà dans l'inventaire reste utilisable
- [x] (28/10) Les objets masqués ne laissent plus de **case vide** au milieu du magasin : les suivants remontent
- [x] Full Fandom : les boss récents ne s'invoquent plus — sans objet : le seul boss récent sans page est le Horrible
      Hog, qui naît d'un cochon ; les autres « nouveaux » boss sont des renommages (23/10)
- [x] Full Fandom : Starfleet à 68 dégâts (valeur de 2022) ; en Calamity++ elle garde ses dégâts actuels
- [x] Retour en Calamity++ : tout revient comme avant

### 2.1 Premier contenu porté : Night's Gaze

- [x] Night's Gaze existe (Cheat Sheet), sprite + glowmask, infobulle du wiki, « Elements: Dark, Magic, Stab »
- [x] Lancer : la lance part, se brise sur un ennemi en étoiles et étincelles, Moon Burnt sur la cible
- [x] Attaque furtive : la lance sème des étoiles à tête chercheuse
- [x] Recette à l'Ancient Manipulator : Daybreak, 7 Lumenyl, 4 Ruinous Soul, 12 Exodium Cluster
- [x] Zweihandromeda : la recette demande maintenant aussi Night's Gaze

### 2.2 Décisions du 21/10 : stats par mode, Meatmetal Sans, outils de test

**Outils de debug** (Cheat Sheet, sans recette) : **Fandom Dummy Spawner** (clic gauche : pose au curseur un mannequin
géant immobile, 1 million de PV, ne meurt jamais, neutre à tous les éléments ; clic droit : les retire) et 18
**Test Swords** (une par élément + Moon Burnt, de la couleur de l'élément, 10 dégâts).

- [x] Le mannequin se pose, ne bouge pas, ne fait pas de dégâts, se régénère quand il descend sous 10 % de ses PV
- [x] Test Sword: Moon Burnt sur le mannequin → icône bleue du wiki au-dessus de lui
- [x] Chaque Test Sword d'élément (Cold, Fire, Water, Poison, Acid, Radioactive, Electricity, Stab, Slash, Smash, Magic,
      Dark, Holy, Unholy, Machine) : particules de l'élément et teinte sur le mannequin, pas d'icône ; infobulle
      « Elements: X » ; en Full Fandom à chaque coup, en Calamity++ seulement de temps en temps
- [x] Test Sword: Wind repousse plus fort (sans effet sur le mannequin, qui ne recule pas : tester sur un ennemi normal)
- [x] Test Sword: Bomb : coups critiques plus fréquents et plus forts

- [x] **Fandom Test Vial** (Cheat Sheet) : clic droit = debuff suivant (nom affiché), clic gauche = appliqué à toi et à
      l'ennemi le plus proche (message dans le chat). Liste : Moon Burnt, Marked, puis les 15 statuts d'éléments
- [x] Sur un boss : Moon Burnt garde son icône du wiki au-dessus de lui, mais **pas** d'icône d'élément

- [x] Ravager (Meatmetal Sans) : barre de vie à **23** (deuxième correction du 28/10 : c'était la barre propre au Ravager
      de Calamity) ; exactement 23 coups pour le tuer
- [x] (28/10) Sprite de **Sans** (squelette en sweat bleu) pendant les 12 premiers coups, sans jambes ni tête du Ravager
      autour, et les coups ne touchent que lui ; au 12e coup il se téléporte (poussière bleue) et prend le sprite du
      Ravager refait du wiki pour les 11 derniers ; dans les deux modes
- [x] (28/10, 2e passe) Sans à peu près à taille humaine (un peu plus grand que le joueur), touchable seulement sur son
      sprite
- [x] (28/10, 3e passe) Ravager refait de la phase 2 réduit encore (x0,64 de l'image du wiki)
- [x] (28/10) « MISS » entre les coups, 1 PV par coup ; attaques et piliers : 1 dégât + poison
- [x] (28/10) Chaque coup compté affiche « **MISS** », projette le joueur loin de Sans, puis 1,5 s pendant lesquelles les
      coups passent à travers ; les debuffs (feu, poison...) ne lui retirent rien
- [x] (28/10) Ses attaques (contact, projectiles) **et ses piliers** font exactement 1 dégât et empoisonnent (avant : 0 dégât
      à cause de la réduction de dégâts de Calamity, et 200 pour les piliers)
- [x] Temporal Umbrella : fonctionne (test du 28/10). 520 mana + 8 emplacements de sbires (le wiki en demande 8) en même
      temps : armure Demonshade (plastron +200 mana ; casque +2 et bonus d'ensemble +8 emplacements) + 200 des Mana
      Crystals + Comet Shard, Ethereal Core et Phantom Heart (+60 chacun) = 580 mana et 11 emplacements, sans aucun
      accessoire. Avec l'Ethereal Talisman (+60, -8 % de coût) il reste de la marge
- [x] Relic of Ruin (validée) et Stormjaw Staff gardent leurs dégâts en Calamity++ ; en Full Fandom **1** (0,1 du wiki arrondi
      à 1 le 23/10) : les étincelles du sbire font 1 dégât, l'infobulle est dans le bon ordre
- [x] Le Ravager s'appelle **Meatmetal Sans** (boss, masque, trophée, relique, sac)
- [x] Ceaseless Void : 0 de défense (plus les 50 % de réduction de dégâts de Calamity, cohérents
      avec la page : 9 dégâts → 4)

### 2.3 Décision du 21/10 : contenu ancien cité nulle part

- [x] Full Fandom : **The Old Reaper** (ancienne arme de spy, citée nulle part sur le wiki) n'a plus de recette ni de
      drop ; les **Astral / Sulphurous / Sunken Pylon** ne sont plus vendus (liste complète : `reports/baseline.md`,
      section « Antérieurs, cités nulle part »)
- [x] Full Fandom : Acidwood Wall existe toujours (cité dans un changelog du wiki)
- [x] Renommages trouvés au passage : The Etomer → **Triboluminescent Etomer**, Martian Distress Remote → **Martian
      Distress Beacon** (dans tous les modes)

### 2.5 Renommages de Calamity (23/10)

- [x] **Essence of Havoc** s'appelle **Essence of Chaos** (deux modes) ; en Full Fandom elle existe toujours (recettes, butin)
- [x] Le sac de **Calamitas** (Calamitas Clone) s'appelle « Treasure Bag (Calamitas) » et tombe en Expert en Full Fandom
- [x] Calamity++ : la **Vega** s'appelle **Night's Gaze** (c'est elle qui est utilisée) ; notre ancienne version n'a plus de
      recette ; Full Fandom : c'est notre Night's Gaze de 2022, la Vega est masquée. Idem Star Shower → Starfall, Burning
      Revelation → Solar Flare, Sandstream Scepter → Storm Spray, Doomsday Device → Shock Grenade...
- [x] (29/10, fusion du 28/10 annulée) **Starfall**, **Seabound Staff** et **Effluvium Bow** en Full Fandom : nos portages
      (Starfall : 5 étoiles tombent sur le curseur ; Seabound Staff : une étoile de mer sbire ; Effluvium Bow : 2 flèches,
      flèches en bois → Mist Arrow), Star Shower / Brittle Star Staff / Hoarfrost Bow introuvables ; le Desert Scourge lâche
      notre Seabound Staff. En Calamity++ : les armes actuelles de Calamity sous ces noms, nos portages introuvables.
      (Retour du 30/10 : Starfall et Seabound Staff bons ; aucune différence visible pour l'Effluvium Bow → corrigé, voir
      la ligne suivante.)
- [x] (30/10, validé 19/11) **Effluvium Bow** en Full Fandom : ses Mist Arrows sont celles de 2.0.1.005, qui **ne se divisent plus**
      en brumes (Frostburn et Glacial State au contact) ; en Calamity++ (Hoarfrost Bow), elles se divisent toujours
- [x] Crimulan Paladin / Ebonian Paladin s'appellent Crimulan / Ebonian Slime God
- [x] Calamitas Clone s'appelle **Calamitas**, Cataclysmic Construct **Cataclysm**, Signus **Signus, Envoy of the Devourer**
- [x] La Silva Basin s'appelle **Effulgent Manipulator** et fabrique les meubles Silva
- [x] La Purple Haze s'appelle **Fluorescent Vodka** ; **Energy Orb** existe (matériau, Cheat Sheet)

### 2.4 Shortstrike (page Shortstrike, 22/10)

- [x] Avec une **Copper Shortsword** : la jauge dessinée apparaît à droite de la jauge de vol, sans couvrir le texte des
      PNJ ; elle se remplit en frappant
      (survol : « Shortstrike: N/100 »), les épées sortent quand elle est pleine ; on peut la déplacer si les jauges de
      Calamity ne sont pas verrouillées ; taille comparable aux jauges de Calamity (2×) ; pendant le Shortflurry, elle se
      vide en tremblant ; changer d'arme la garde ; elle reste après avoir quitté et relancé le personnage
- [x] En tenant une épée courte : dégâts et défense augmentent avec la jauge (Full Fandom : +20 % / +33 à 100 points ;
      Calamity++ : +10 % / +16) ; avec une autre arme, plus de bonus
- [x] Jauge pleine : son, aura orange pulsante ; **clic droit** = Shortflurry : 3 clones orange frappent en 1 s, la
      jauge retombe à 0, buff « Shortflurry », +5 défense pendant la durée (Copper)
- [x] **Aquatic Discharge** : Shortflurry de 5 coups, les ennemis touchés sont Electrified
- [x] **Galileo Gladius** : 7 coups, immunité à Moon Burnt 20 s, +30 % de critique au corps à corps pendant 3 s
- [x] **Cosmic Shiv** : 20 coups en 6 s, buff Cosmic Freeze 20 s
- [x] Calamity++ : **Sahara Slicers** ont leur Shortflurry (éclats de sable) ; Full Fandom : l'arme est masquée
- [x] Une Copper Broadsword n'affiche pas la barre et ne déclenche rien au clic droit
- [x] Aliments du wiki (Cheat Sheet) : **Titan Finger** se mange, donne Plenty Satisfied 4 minutes
- [x] Autres aliments : Cheese, Clam Chowder, Crimtato... ; les ennemis astraux lâchent parfois des Titan Fingers (24/10)
- [x] **Ailes du wiki** (Cheat Sheet : Red Wings, Archangel Wings, Holy Mantle...) : s'équipent, se voient (une seule pose,
      pas de battement), sans double du personnage, accrochées au dos
- [x] Shortflurry du **Galileo Gladius** : des lunes apparaissent sur les ennemis touchés (24/10)
- [x] (28/10) Submarine Shocker : nuages de la Toxic Flask ; Spore Knife : épine verte qui sort du sol
- [x] (28/10, 2e retour) **Submarine Shocker** : nuages plus transparents ; **Cosmic Shiv** : le second rayon part avec un
      angle visible (pas superposé au premier)
- [x] (28/10) Full Fandom, **Galileo Gladius** : animation de Calamity (épée tenue, lame lumineuse) mais bien plus courte,
      arme plus avancée dans la main ; un coup direct fait tomber une planète bleue qui explose (Moon Burnt), sans
      croissant ; un estoc dans le vide tire un croissant de lune qui cherche les ennemis ; rien au clic droit sauf le
      Shortflurry (chaque clone tire un croissant, et les croissants font tomber des planètes). Dégâts : ceux du wiki (110)
- [x] (28/10) Full Fandom, **Cosmic Shiv** : orbe violet, lames et étoiles
- [x] (28/10) Full Fandom, **Spore Knife** : épée courte de mêlée (estoc, plus de lancer), nuage de spores sur l'ennemi
      touché, jauge Shortstrike ; Calamity++ : couteau de lancer de Calamity, qui a quand même la jauge et le Shortflurry
- [x] (28/10) Calamity++, Shortflurry du **Galileo** : un clone orange file vers le curseur et se plante dans le premier
      ennemi (3 étoiles), un fil le relie au joueur qui est tiré jusqu'à lui (invulnérable), coup final x5 avec 3 étoiles
      et rebond en arrière ; sans ennemi, le clone revient ; les 7 coups habituels en même temps ; ne coûte pas de
      Stardust (Stratus)
- [x] (28/10) Calamity++, Shortflurry des **Sahara Slicers** : image de l'attaque, carquois vidé pendant la durée
- [x] (28/10, 3e retour) **Sahara Slicers** : plus d'éclat à chaque estoc des clones, seulement le carquois
- [x] (28/10, 3e retour) Calamity++ : les clones du Galileo ont la lame lumineuse
- [x] (28/10, 4e retour) Clones sans teinte orange
- [x] (28/10, 5e retour) Clam Chowder et Crimtato : « Increases life regeneration » une seule fois (en Expert)
- [x] (28/10, 6e retour) Clones réels écartés du joueur (comme les anciens), et ils touchent bien là où on les voit
- [x] (28/10) Full Fandom : tenir le Galileo Gladius n'affiche plus le compteur Starburst en haut à gauche (Calamity++ :
      toujours là)
- [x] (28/10, 5e retour) Les clones sont l'attaque elle-même : Submarine Shocker (étincelles), Cosmic Shiv (rayon violet de
      l'arme + parfois un second), Aquatic Discharge, Disease, Spore Knife Full Fandom (spores), Sahara Slicers (images
      d'attaque), Galileo dans les deux modes (épée tenue avec sa vraie lame lumineuse : courte en Full Fandom, longue en
      Calamity++) ; l'attaque normale du joueur n'est pas perturbée pendant le Shortflurry (arme visible, direction) ;
      épées vanilla : clone dessiné comme avant
- [x] (28/10, 3e retour) **Spore Knife** : 1 à 3 épines par coup, qui partent de l'ennemi dans des directions au hasard
      (4 blocs) et touchent sur toute leur longueur
- [x] (28/10) La jauge pleine ne clignote plus ; son du Shortflurry au choix (Silva retenu, désormais par défaut)
- [x] (28/10) Les projectiles tirés par une épée courte remplissent la jauge ; ceux des clones, non
- [x] (28/10) **Aquatic Discharge** : un seul coup par estoc, aussi sur le Fandom Test Dummy
- [x] (28/10) **Fandom Test Dummy** : l'image couvre toute la hitbox
- [x] **Objets de lore** (26/10, Cheat Sheet, recherche « Lore » ou par nom) : le lore de Cryogen s'appelle « Cryogen »
      (texte de l'Archmage), celui du Desert Scourge « The Desert Scourge », de Yharon « Jungle Dragon, Yharon », du
      Ravager « Meatmetal Sans », du Moon Lord « Moon Lord » (texte de Requiem) ; Full Fandom : pas de lore de Signus,
      Storm Weaver, Queen Slime ni Empress of Light, mais celui de Cryogen et de Meatmetal Sans existent
- [x] Premier kill de Cryogen : lâche le lore « Cryogen » (une seule fois, pas de doublon)
- [x] Noms corrigés (26/10) : **Caustic Edge** (l'ancienne, pré-Hardmode) et **True Caustic Edge** sont deux objets
      distincts ; les 5 journaux de Draedon ont chacun leur nom (« Draedon's Log - Hell »...) ; meubles **Eutrophic**
      (Eutrophic Chair, Bathtub...) au lieu de « EutrophicChair » ; bannières Big/Small Sightseer, Flounder, Catfish...
- [x] Fruits de vie : la Sanguine Tangerine s'appelle **Hemagrape**, la Tainted Cloudberry **Sambucus Fruit** (+25 PV max
      chacune, message en cas de deuxième usage avec le nouveau nom) ; la recette de Keg Fireball / Screwdriver demande la
      Hemagrape
- [x] Le sac d'Astral Deus et celui de Meatmetal Sans reçoivent leur contenu du wiki (page Treasure Bag) : trophée à 10 %
      dans le sac d'Astral Deus, Greater Healing Potion...
- [x] Portages du 26/10 (Cheat Sheet) :
  - [x] **Psychotic Amulet** : +5 % dégâts/critique spy et ranged ; immobile, on devient invisible (comme la Shroomite) et
        les bonus montent ; se fabrique dans les casques Auric Tesla ; lâché par la Possessed Armor
  - [x] **Disseminator** : salve de l'arme + une salve tombée d'au-dessus et une montée d'en dessous vers le curseur, qui
        traversent les blocs ; une munition sur deux n'est pas consommée
  - [x] **Wrath of the Ancients** : pose une pulsation au curseur qui libère des esprits à tête chercheuse ; une seule à la
        fois ; lâché par les Necromancer
  - [x] **Astral Bow** (rafale de 3 flèches), **Lazhar** (rayons qui rebondissent et explosent, On Fire!), **Carnage Ray**
        (rayon de sang), **Phantom Lance** (javelots qui sèment des âmes, se fabriquent par 100), **Eutrophic Scimitar**
        (deux décharges qui étourdissent, lâché par le Blinded Angler)
        (30/10 : tous bons ; Astral Bow réduit à 0,8, validé)
  - [x] **Aftershock** (un rocher tombe du ciel à chaque coup, Armor Crunch ; lâché par les Earth Elemental),
        **Sandslasher** (shuriken qui accélère à l'horizontale ; furtif : nuages de sable), **Asteroid Staff** (3 astéroïdes
        verts vers le curseur, qui explosent)
        (30/10 : Sandslasher et Asteroid Staff bons ; le rocher de l'Aftershock vise maintenant l'ennemi touché, validé)
  - [x] **Lead Core** (immunité Irradiated, Irradiated/Gamma Slime), **Surgical Glove** (+12 % vitesse et dégâts de
        mêlée, ennemis touchés en mêlée : Plague ; lâché par le Plaguebringer Goliath), **Sulfuric Scale** (immunité
        Poisoned/Venom/Sulphuric Poisoning ; dégâts en hausse quand on perd de la vie ou sous 75/50/25 % de vie ; Nuclear
        Terror)
  - [x] **Flask of Plague** (lâchée par le Plaguebringer Goliath) : buff « Weapon Imbue: Plague » 20 min, remplace les
        autres flasks ; un coup d'épée, de fouet ou d'arme spy inflige la Plague
  - [x] **Plague Balloon** (vanité, Plaguebringer Goliath) : le ballon se voit sur le joueur (vérifier sa position) ; à la
        mort, nuée verte
        (30/10 : la mort lâche maintenant une nuée d'abeilles vertes purement visuelles, en plus de la poussière, validé)
  - [x] **Microxodonta** (Nuclear Terror) : course bien plus rapide ; en volant avec des ailes, des grappes vertes
        restent derrière et infligent 300 aux ennemis
  - [x] **Sea Shell** (Sea Snail) : +3 défense, dans l'eau +3 de plus et on nage librement ; **Mirage Jelly** (covering,
        lâché par les Mirage Jelly) : une attaque furtive vide un peu moins la jauge ; **Inverted Gar** (pêche dans
        l'Abysse) : touché par un ennemi, la magie ne coûte rien pendant 1 s (buff Gar Mana Boost)
  - [x] **Glacial Crusher** (Cryogen) : iceberg lent qui gèle (ennemi bleuté, presque immobile) ; un coup d'épée sur un
        ennemi gelé fait double dégâts
  - [x] **Trash of Magnus** et **Blow Pipe** (Plaguebringer Goliath) : éclairs verts qui infligent la Plague, pas de
        reforge possible ; sarbacane avec graines/fléchettes, clic droit plus lent qui inflige la Plague
        (30/10 : Blow Pipe bon ; le Trash of Magnus est tenu comme un bâton, pointé vers la cible, validé)
  - [x] **The Needler** (Plaguebringer Goliath) : comme la Needler, mais les aiguilles infligent la Plague
  - [x] **Disease** (épée courte, Plaguebringer Goliath) : un ennemi tué libère 3 Plague Seekers ; elle a sa jauge
        Shortstrike, et sa Shortflurry lance une Plague Seeker à chaque coup
  - [x] **Reemergence** (Plaguebringer Goliath) : avec des flèches en bois, flèches de peste qui éclatent en abeilles
  - [x] **Phlegm** (javelot du Plaguebringer) : tête chercheuse, traînée verte qui ralentit (Slow) et inflige la Plague ;
        attaque furtive : éternuement (glaires projetées devant) ; **Toxic Wisdom** : tirs verts et roses alternés
        (30/10 : Phlegm et Toxic Wisdom bons)
  - [x] **Poison I-Bee** (Plaguebringer) : disque boomerang, épines au contact ; en furtif, graines en tous sens
        (30/10 : bon ; on ne peut plus avoir que 3 disques en vol à la fois, avant ils s'empilaient sans fin, validé)
  - [x] **Decomposition** (tourelle, Plaguebringer) : ruche posée au curseur, tombe au sol, lâche des abeilles de peste
        vers les ennemis proches
        (30/10 : la ruche se pose maintenant aussi sur les plateformes, validé)
  - [x] **Metal Ball** (Plaguebringer) : bouton tenu, boule au bout d'une chaîne qui pend et suit les mouvements (courir en
        rond la fait tourner) ; **Sewer Brewer** : bouton tenu = charge (son à pleine charge), relâcher = foret plus gros
        et plus fort selon la charge, qui cherche les ennemis à pleine charge
  - [x] **Terra-cotta** (Dune Splicer après Plantera) : chaque coup fait une petite explosion dorée ; un ennemi tué
        libère 3 orbes qui soignent de 9 PV quand on les touche (attirées avec Heartreach)
  - [x] **Blood Clot Staff** : caillot de sang qui fonce sur les ennemis ; buff « Blood Clot »
        (30/10 : bon ; en Full Fandom il a maintenant le sprite du wiki, violet, comme 17 autres portages → voir la ligne des sprites)
- [x] (30/10, validé 19/11) **Sprites du wiki** : nos portages ont le sprite du wiki **dans les deux modes** quand il diffère de celui de
      2022 (Blood Clot Staff violet, Seabound Staff, Starfall, Carnage Ray, Storm Spray, Storm Dragoon, Effluvium Bow,
      Gehenna, Glacial Crusher, Caliburn, Crimslime / Corroslime Staff... : liste dans `reports/sprites.md`) ; environ
      120 objets de Calamity en plus reçoivent aussi leur sprite du wiki en Full Fandom (recolorations que l'outil
      ratait) ; en Calamity++ ces objets de Calamity gardent leur sprite.
- [ ] (30/10) **Microcell Cut** (créée, sans recette : station Aquatic Hypercomputer pas encore faite) : un ennemi tué
      libère 3 étoiles à tête chercheuse (Ancient Astral Blight : particules jaunes et violettes, -52 PV/s) ; rareté C4
      violette ; Shortflurry : une étoile astrale par coup. Retour du 30/10 : sprite trop petit → image du wiki à sa
      taille d'origine (30×40, comme la Disease)
- [ ] (31/10, phase 2) **Éléments des armures** : avec l'ensemble Victide complet (résiste à Water, Fire, Slash ;
      vulnérable à Unholy, Cold, Poison), un ennemi qui résiste au feu (Impious Immolator...) fait moitié moins de dégâts,
      un ennemi de glace le double ; une pièce seule ne change rien. Idem Aerospec, Desert Prowler, Statigel, Wulfrum...
- [ ] (31/10, phase 2) **Wind** : un ennemi projeté par une arme de vent prend un second chiffre de dégâts en retombant au
      sol (petit nuage), plus gros après une longue chute ; rien sur les boss ni les ennemis volants
- [ ] (31/10, phase 2) **Proficiency** : le Goblin Tinkerer vend 5 Level Meters (5 or) ; taper des ennemis fait monter la
      proficiency de la classe (une fois toutes les 2 s, plus vite avec la Level Meter) ; au niveau 1 (100 points),
      message « ... proficiency level up! » et feu d'artifice ; l'infobulle de la Level Meter montre niveau et bonus ;
      les mannequins ne comptent pas ; la proficiency reste après avoir quitté et relancé le personnage
- [ ] (31/10, phase 2) **Spy (Full Fandom)** : avec une armure Spy, la jauge de discrétion pleine donne +67 % de dégâts
      Spy (+25 % à moitié de jauge, 0,5 % par point) ; les ennemis ciblent moins le joueur discret.
      En Calamity++, bonus de discrétion habituel de Calamity
- [ ] (31/10, phase 2) **Metabolic Converter (Revengeance, les deux modes)** : nouveau personnage sans converter → pas de
      jauges de Rage ni d'Adrenaline ; utiliser le converter (sac de Crabulon) les débloque, définitivement pour ce
      personnage ; pareil en Calamity++ (validé 31/10)
- [x] (31/10, validé) **King Slime (correctif)** : le sprite grossit avec la hitbox, jusqu'à ×1,5 ; le progrès avance tant qu'il
      est Slimed par le Slime Gun (debuff au-dessus de lui), même entre deux jets ; apprivoisé après 3 min Slimed en
      Calamity++, 5 min en Full Fandom
- [ ] (31/10, phase 2) **Taming** (en cours : validés King Slime, Desert Scourge, Eye of Cthulhu, Crabulon, Eater of Worlds,
      Brain of Cthulhu, The Hive Mind, The Perforators, Queen Bee ; liste dans `docs/decisions.md`) (nouveau monde, les deux modes) : King Slime arrosé au Slime Gun grossit, cœurs et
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
- [x] (31/10 soir, validé) **Brain of Cthulhu, échecs (suite)** : plus de position impossible (deux fous d'un camp toujours sur des
      couleurs différentes) ; pendant la partie, rien ne bouge (joueur, boss et tentacules, Creepers, autres ennemis,
      projectiles) et le joueur ne prend pas de dégâts ; à l'ouverture : table, chaise du joueur, chaise du boss une par
      une, le joueur va à sa chaise, puis le boss à la sienne (assez loin pour ne pas chevaucher la table), un Creeper
      vient serrer la main du joueur (1 s), puis le plateau ; la table reste jusqu'à la fin du combat
- [x] (31/10 soir, validé) **Holographic Chessboard près d'un autre PNJ** (moins de 10 blocs : Zombie, Slime, lapin, Guide...) :
      même mise en scène (le PNJ sautille pendant la poignée de main, chaise reculée selon sa taille), partie
      d'entraînement, la table disparaît en fermant ; près d'un boss autre que le Brain : il ne joue pas. Personne à
      portée : même mise en scène, « Sit at the chessboard and play with yourself » au-dessus de la chaise vide.
      Le joueur est toujours bien assis sur sa chaise (même s'il marchait sur un terrain en pente) ; la chaise du Brain of
      Cthulhu est nettement plus loin ; la phrase « play with yourself » est dorée ; le plateau ne s'utilise pas pendant
      les 2 s du cri d'apparition du Brain of Cthulhu ; la table apparaît à 7 blocs devant le joueur, posée sur le sol ;
      joueur et PNJ assis à la même hauteur ; une Wyvern (ou un ver) vient s'asseoir en entier
- [x] (31/10 soir, validé) **Butin générique** : un ennemi de la corruption donne parfois (10 %) une seule Noctic Reactive Essence,
      King Slime un seul Conquest Fragment (avant : des centaines ou des milliers) ; Desert Scourge, Devourer of Gods... ne donnent qu'un Conquest Fragment par combat
      (les Twins aussi : un pour les deux) ; les essences réactives ne tombent plus des boss, de leurs morceaux et
      serviteurs, ni de chaque segment des vers ennemis (une chance de 10 % par ennemi)
- [ ] (31/10) **Zoologist (correctif)** : acheter un « Soothe: <boss> » fait disparaître aussitôt toutes les offres de la
      boutique ouverte ; elles reviennent à l'aube suivante
- [x] (31/10, validé) **Eye of Cthulhu (correctif)** : tourner autour de l'œil affiche « 1/30 », « 2/30 »... ; faire un tour
      entier dans l'autre sens affiche « ↺ 0/30 » et repart de zéro ; ses charges seules ne font pas avancer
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
- [ ] (31/10) **The Slime God** : pendant le combat, des Blight Slimes apparaissent malgré le boss (Corruption/Crimson) ;
      une Blight Slime qui touche le Paladin de sa couleur disparaît ; 20 de chaque couleur → apprivoisé (butin du noyau)
- [ ] (31/10) **Brimstone Elemental** : préparer des maisons libres dans la Brimstone Crag ; pendant le combat, chaque PNJ qui
      y emménage (ou y revient après sa mort) fait avancer ; 5 → apprivoisé
- [ ] (31/10) **Leviathan and Anahita** : relâcher un Goldfish pendant le combat fait venir Leviathan tout de suite ; chaque
      Goldfish qu'il touche meurt et compte ; à 100, le duo est apprivoisé
- [ ] (31/10) **Golem (ballon de plage)** : pendant le combat, lancer un Beach Ball : chaque contact du ballon avec un
      joueur ou avec Golem fait avancer (« ♥ 25 % » vers 13) ; posé immobile 3 s, il saute en l'air ; il ne disparaît
      pas ; à 50, Golem est apprivoisé (temple ouvert pour la suite : le Lunatic Cultist peut apparaître)
- [ ] (31/10) **Skeletron (bras de fer)** : parler 3 fois à l'Old Man → texte qui propose un bras de fer, bouton « Arm
      Wrestle » (ensuite toujours là) ; le mini-jeu : la barre verte recule seule, cliquer quand le cran est dans la zone
      jaune (+5) ou orange (+10) ; spammer le clic ne marche pas. Gagné : Skeletron apparaît et est apprivoisé (donjon
      ouvert, l'Old Man devient le Clothier) ; perdu : on peut recommencer ; Échap abandonne
- [ ] (31/10) **Exo Mechs** : pendant le combat, parler au Tax Collector : texte sur les impôts de Draedon et bouton
      « File Draedon's taxes » ; payer 1 platine les apprivoise (pas de bouton hors combat ; sans 1 platine, refus)
- [ ] (31/10) **Supreme Calamitas** (monde où tous les autres boss apprivoisables le sont) : sa vie baisse seule si on ne
      la touche pas ; à 5 %, message « press Alt+F4 » ; quitter le jeu puis recharger le monde : elle apparaît et est
      apprivoisée aussitôt (butin, Brimstone Witch). La toucher avant : plus rien ne se passe au rechargement
- [x] (31/10 soir, validé) **Perforators** : les vers relâchés ne meurent plus pendant le combat ; les Estranged Sons font la
      moitié de leur taille d'avant ; 50 vers peuvent être relâchés (chaque Estranged Son n'occupe plus qu'une place de
      PNJ) ; les segments blessent toujours au contact
- [x] (31/10, validé) **Perforators** : pendant le combat, relâcher des Worms (ou une Worm Statue) : chacun devient un Estranged
      Son (ver violet qui creuse vers le joueur) au bout de 5 s, « ♥ 25 % » à 13 ; en tuer un fait échouer la tentative ;
      à 50, les Perforators et les Estranged Sons disparaissent
- [ ] Recettes : l'Elemental Quiver accepte n'importe quel carquois (« Any Quivers »), l'Ethereal Talisman n'importe quelle
      Mana Flower ; les recettes « Silver/Tungsten Bar » acceptent les deux barres
- [x] (31/10 soir, validé) **Queen Bee** : dans une ruche, tirer au Bee Gun (ou Beenade, Bee's Knees) : les abeilles rebondissent
      sur les murs sans disparaître et vivent ~15 s ; compteur « x/100 bees » au-dessus du joueur ; à 100, la Queen Bee
      apparaît et est apprivoisée aussitôt. Hors ruche, les abeilles meurent comme avant (2,5 s, 3e rebond)
- [ ] (31/10 soir) **Difficulté du Taming (Calamity++)** : Skeletron : après le bras de fer, il se bat ; 30 s plus tard
      un bonneteau s'ouvre (tout figé), puis 30 s plus tard un Simon ; apprivoisé après les trois ; un jeu perdu revient 30 s
      plus tard. Crabulon, Dragonfolly, Lunatic Cultist, Polterghast : « Calming down... (60 s) » avant d'être apprivoisés
      (40 s pour le Hive Mind), le toucher pendant ce temps fait échouer. Quartet : 3 taxes, « Not so fast! » avant 60 s.
      Desert Scourge 40 s à la plage, Cryogen 20 s, Prime 2 min, Destroyer 8 ruées, Astrum Deus 3 étoiles. Brain : 5
      problèmes (les 2 derniers en deux coups), une erreur en retire un. Wall of Flesh : pas de Guide pendant 3 min.
      Brimstone Elemental : un PNJ toutes les 30 s. Les deux modes : Aquatic Scourge ramené à la vraie mer (pas la
      Sulphurous Sea), Ravager dans un bassin naturel de l'Aether seulement. Queen Bee : casser des blocs de ruche (et
      faire tomber des ruches suspendues) : les abeilles libérées comptent, pas celles du Bee Gun ; la pioche ne les tue
      pas ; à 40, la Queen Bee arrive. Full Fandom : tout comme avant
- [ ] (31/10 soir) **Bras de fer (Skeletron)** : pendant le bras de fer, rien ne bouge et aucun ennemi n'apparaît ; un coup
      raté fait reculer de 3 (barre rouge, petit son) ; le monde repart dès la victoire ou la défaite ; le clic gauche
      marche comme Espace
- [ ] (31/10 soir) **Message du Taming** : seulement « X has been tamed! », plus de « X has been defeated! » avant
- [x] (31/10 soir, validé) **Brain of Cthulhu, échecs (fin)** : le plateau ne s'ouvre pas avant la fin de l'apparition du boss
      (tremblement, sortie, cri) ; pendant une longue partie, aucun ennemi n'apparaît, et pas de vague à la fermeture
- [x] (31/10 soir, validé une fois) **Départ des boss apprivoisés** : après « has been tamed! », le butin tombe et le boss repart comme
      quand il abandonne (Eye of Cthulhu vers le haut, Desert Scourge sous terre, Queen Bee...), sans blesser ni prendre de
      dégâts, et disparaît en 6 s au plus ; pas de message « ... is no longer after you » (Boss Checklist) ; il ne
      relance pas de nouveau combat et ne devient pas inapprivoisable
- [x] (31/10 soir, validé) **Queen Bee (suite)** : le compte s'affiche à 5, 10, 15... abeilles ; à 100, la Queen Bee apparaît sur
      le joueur et son butin tombe là ; elle ne revient pas pendant 12 minutes (« The Queen Bee is resting (x min) »),
      même en gardant les abeilles ; après, elle peut revenir
- [x] (31/10 soir, validé) **Queen Bee** en combat (sans la toucher) : ses petites abeilles comptent ; à 100 autour du joueur, apprivoisée
- [ ] (31/10 soir) **The Insacred Texts** (Zombie / Demon Eye, 5 %) : clic gauche sur un groupe : portails rouges sous 3
      ennemis, bras qui monte et les tire vers le bas (450 dégâts) ; 25 s de recharge (affichée dans l'infobulle) ;
      clic droit : une phrase rose au hasard dans le chat (« ...then they kissed »), sans mana
- [ ] (31/10 soir) Infobulles de la Catastrophe Claycore et du Warglaive (vides avant)
- [x] (31/10 soir, validé) **Eater of Worlds** : manger un aliment pendant le combat : rien tout de suite, « X digested! » à la
      fin de son Well Fed ; retirer le Well Fed d'un clic droit : message, ne compte pas. Calamity++ : le même aliment
      deux fois ne compte qu'une fois (message en le mangeant et à la fin du Well Fed) ; Full Fandom : il compte
- [x] (31/10 soir, validé) **Crabulon** : manger un Yharic Delight dans les 5 s après son apparition l'apprivoise ; après 5 s, rien
- [x] (31/10 soir, validé) **Calamity++** : taper « Yo, I'm Hungary !! » à côté du Traveling Merchant : réponse en vert et un Yharic
      Delight ; une 2e fois pendant la même visite : rien ; à sa visite suivante : de nouveau un. En Full Fandom : rien
- [ ] (31/10 soir) **Recettes du wiki pour les objets de Terraria** : Feral Claws (10 Silk), Glass en Astral Clay (le sable
      marche toujours), Angel Wings à 25 Soul of Light. Calamity++ : Cloud in a Bottle a ses deux recettes (30 Cloud, ou
      25 Feather / 12 Bottle / 50 Fallen Star), les potions ont encore leur recette en Blood Orb à l'Alchemy Table en plus de
      celle à l'Unholy Core ; Full Fandom : plus que les recettes du wiki pour ces objets (les recettes aux herbes restent).
      Exceptions à revoir au cas par cas : `Balance/recipes.json`

---

## Passe du 02/11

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

## Passe du 13/11

- [ ] Aero Dynamite : la Skynamite de Calamity porte le nom du wiki (recette du wiki : 10 Dynamites + 1 Aerialite Bar)
- [ ] Disorderful Soul Artifact (recette du wiki) : réduction des dégâts à 0, course deux fois plus rapide, attaques trois
      fois plus rapides

## Passe du 18/11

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

## Passe du 19/11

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

---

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
      d'une Wulfrum Pylon il brille en cyan (plus dur) et lâche une Wulfrum Lure s'il meurt ainsi. Taming : le guider dans
      10 filons de minerai (il les creuse) → Wulfrum Lenses ; puis le Wulfrum Mining Helmet se fabrique. Après lui : Energy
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
      phase 2 rouge (6 podiums, écrasement qui retire les ailes, yeux sombres) ; Screamers en Expert ; une des 5 armes :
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

## Décisions en attente (pas des tests)

- [ ] (29/11) **The Wall of Bronze** : Taming de la page (« Lead the Wall of Bronze to the opposite side of the world ») =
      il arrive à 100 blocs du bord opposé sans avoir été frappé ; l'Ancient Console se pêche (1 sur 20, lave du Crag,
      après Yharon) faute de génération du monde. À valider.
- [ ] (20/11) **Polyphemalus** : la page Taming ne le cite pas ; proposition faite (concours de regards : 20 s la nuit, face à
      lui, à moins de 600 px).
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
- [x] Écarts de stats extrêmes : tous tranchés (`tools/stats_decisions.json`)
- [ ] Les chiffres du système d'éléments (`docs/decisions.md`) : à juger en jouant.
- [x] Full Fandom : anciens objets dont le wiki ne parle nulle part → masqués aussi (tranché le 21/10, tests en 2.3)
- [ ] Les addons : tous classés (29/10, `docs/decisions.md` section 11) ; reste à décider comment intégrer leurs pages.
- [x] (26/10, tranché le 30/10 : oui) Objets que Calamity a **remplacés** par un autre (`[LegacyName]`, `python tools/calamity_renames.py`) :
      les traiter comme les refontes du 23/10 (portage en Full Fandom, objet actuel sous le nom du wiki en Calamity++) ?
      Probables : Warbanner of the Sun → Warbanner of the Righteous, Urchin Flail → Urchin Mace, Rusty Medallion → Scions
      Curio, Luminous Striker → Reality Rupture, Cursed Capper → Thermocline Blaster, Alchemical Flask → Alchemical
      Decanter (bloque Plague Hive). Déjà portés dans les deux modes : Gehenna (→ Slagsplitter Pauldron), Aquatic
      Discharge (→ Sahara Slicers), Soul Edge (→ Void Edge), Crimslime Staff (→ Blighted Slime Staff). Fusions, à garder
      à part : Holy Wrath / Profaned Rage Potion → Flask of Holy Flames, Bloodstone Core → Bloodstone. Trouvés le 29/10
      (renommage git du fichier) : Seabow → Reed Blowgun, Redtide Sword → Urchin Mace, Seashell Boomerang → Fishbone
      Boomerang, Urchin Spear → Redtide Spear (retiré depuis : rien ne le remplace aujourd'hui), Shroomerang → Infested
      Clawmerang (simple renommage ?). Aussi renommés ou remplacés dans Calamity, d'après le commit qui a retiré leur
      fichier : Acceleration Round, Cadance Potion, Charged Dart Blaster, Lazinator, Marnite Bayonet, Frigid Bulwark
      (→ Frozen Shield), Shattering Potion (fusion des flasques), Aero Dynamite, The Reaper (→ The Old Reaper).
- [x] (26/10, tranché le 30/10 : oui, refonte = portage en Full Fandom) Renommages/refontes de Calamity **antérieurs à 2.0.1.005** dont le wiki a encore la page sous l'ancien nom
      (`[LegacyName]`) : appliquer la même règle (nom du wiki partout, refonte = portage en Full) ? Même objet renommé :
      The Reaper = The Old Reaper (aujourd'hui masqué en Full !), Calamitas' Brew = Flask of Brimstone, Chaotic Brick
      (Wall) = Scoria Brick (Wall), Aero Dynamite = Skynamite, Seashell Boomerang = Fishbone Boomerang, Conclave Crossfire
      = Conference Call. Refontes : Redtide Sword → Urchin Mace, Red Bow → Ghost Bracelet, Moonlight → Bakidon, Aeries →
      Arietes 41, Seabow → Reed Blowgun, Marnite Spear/Bayonet, Wulfrum Blade/Bow/Staff/armor → nouveaux objets Wulfrum.
      Liste complète : `python tools/calamity_renames.py` (dernière section).
