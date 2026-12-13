# Tests validés en jeu

Lignes de `docs/TESTS.md` validées en jeu, rangées ici le 30/11 (puis à chaque retour de test). Rien à refaire : c'est
l'historique, et la section « Référence » décrit le comportement attendu des portages (utile pour les tests « en
détail » de `docs/TESTS.md`).

---

## Retour du 13/12 (validé le 13/12)

- [x] (13/12) **Motherbrain, mode FPV** (Options du mod → Fandom Client Config → Motherbrain bee controls) : la liste
      n'a plus que Simple et FPV ; FPV se pilote comme l'ancien Acro (gauche/droite la font tourner sans revenir à plat,
      saltos possibles, à l'envers haut la pousse vers le bas). Infobulle : « FPV flight controls can be chosen... »
- [x] (09/12) **Bloated Gel** — **revérifier (13/12)** : le combat finit 2 s après la mort (ou le départ, Taming) du
      boss, ou dès que le boss est à plus de 375 blocs de tout combattant ; l'infobulle donne entre parenthèses ce qui
      tient le combat (nom du boss, puis « ends in 2 s ») : si ça dure encore, me dire ce qu'elle affiche.
      (11/12) : la mettre ou la retirer hors combat agit tout de suite, même s'il reste des slimes de King Slime.
      (Taming de King Slime ; `/wikigive Bloated Gel`, à tester à deux en multijoueur, Calamity++) :
      King Slime apprivoisé la lâche. Avec la gelée : un boss ne vous cible pas, ne vous touche pas (corps, sbires,
      projectiles), et vous ne pouvez pas le toucher ; seul avec la gelée, le boss repart ; ennemis ordinaires et
      événements normaux. Pendant le combat, la retirer ou la mettre ne change rien avant la fin (+2 s) ; le porteur passe
      sans couleur d'équipe et ne peut plus en changer, puis retrouve la sienne. Soin du Spectre : ne va plus entre porteur
      et combattant. Full Fandom : infobulle « A keepsake... », aucun effet. Pages Bloated Gel et Aggro du wiki

## Retour du 11/12 (validé le 13/12)

- [x] (11/12) **Motherbrain, modes de pilotage** (Options du mod → Fandom Client Config → Motherbrain bee controls) :
      le mode Acro (gauche/droite la font tourner sans revenir à plat, saltos, à l'envers haut la pousse vers le bas ;
      haut/saut = plus de poussée, bas = moins ; sans touche elle tient en l'air à plat), minage et portes dans le sens de
      l'inclinaison et de la poussée, mode Simple inchangé. Le mode FPV « angle » (retour à plat) est retiré : l'Acro prend
      son nom (à revérifier dans `TESTS.md`)

## Retour du 10/12 (validé le 11/12)

- [x] (10/12) **Motherbrain** (Taming de la Queen Bee ; `/wikigive Motherbrain`, Calamity++) : la reine apprivoisée le lâche.
      **Revérifier (10/12)** : un peu moins de 2 blocs, ne rentre plus dans les sols et plafonds plats, passe dans un
      tunnel de 2 blocs ; poussée contre un bloc, elle le casse lentement (terre ~1,5 s, rien sur ce que la meilleure
      pioche ne mine pas) ; elle ouvre les portes et les referme à 4 blocs. L'utiliser lâche une grosse abeille : touches de déplacement (saut = monter) pour la piloter, caméra qui la suit,
      personnage immobile, clic gauche sans effet ; elle se cogne aux blocs, éclaire, révèle la carte ; clic droit la
      rappelle. En multijoueur : terrain chargé loin du personnage, les autres voient l'abeille bouger. Full Fandom :
      infobulle « A keepsake... », inutilisable. Page Motherbrain du wiki
- [x] (09/12) **Heaven's Crown** (`/wikigive Heaven's Crown`, Calamity++, à porter) : au pointeur, le soleil (ou la lune la
      nuit) s'attrape en maintenant le clic gauche et suit la souris ; vers la droite l'heure avance, vers la gauche elle
      recule, sans passer du jour à la nuit ; l'arme en main ne sert pas en cliquant l'astre ; seul le disque s'attrape (pas
      le halo) ; une attaque commencée ailleurs qui passe sur le soleil continue sans l'attraper. Rien pendant un boss. En
      multijoueur, l'heure change pour les autres. Full Fandom : l'objet n'existe pas. Butin du Heavenly Ogsculite (10 %)
- [x] (08/12, 3) **Fate** (Taming du Wall of Flesh ; `/wikigive Fate`) : le mur apprivoisé la lâche. Calamity++ (Revengeance) :
      Rage active → plus de bonus de dégâts, dégâts subis réduits de 35 % (60 % avec Shattered Community niveau 25, Potato
      Cat et le bonus de Shimmer) ; Adrénaline active → plus de bonus de dégâts, course 2,5 fois plus rapide 5 s, ailes
      qui s'usent 2,5 fois moins vite. Full Fandom : infobulle « A keepsake... », aucun effet. Page Fate du wiki
- [x] (08/12, 2) **Calme final** (Calamity++ : Inventors, Crabulon, Hive Mind, Skeletron...) : plus aucun message
      « Calming down... » ; le boss se bat comme avant, le toucher fait toujours échouer, puis il est apprivoisé
- [x] (08/12) **Butin des Inventors** : une arme parmi 5 (Wulfrum Screwdriver, Blunderbuss, Prosthesis, Fusion Array,
      Shock Cutter), dans le butin normal comme dans le sac ; le sac ne donne plus le Screwdriver et la Fusion Array en
      plus (33 % chacun). Page du wiki : plus de noms « Egbert » en rouge, plus la ligne du Community Content Remix

## Retour du 08/12 (2) : Taming du pré-Hardmode (validé le 08/12)

Tout le pré-Hardmode qui a une méthode est validé, sur le fonctionnement seulement : la difficulté et le temps que prend
chaque méthode seront vus pendant une partie de test complète.

- [x] (08/12, 2) **Skeletron (Calamity++)** : bras de fer plus dur (l'Old Man tire deux fois plus fort, zone plus étroite
      d'un quart, cran 30 % plus rapide au départ, mais au plus 0,7 fois la vitesse maximale d'avant ; Full Fandom inchangé). Le Simon attend 1,5 s avant d'allumer la première dalle.
      En Death : quand les bras reviennent, 4 mains (comme à l'apparition) ; sinon 2
- [x] (08/12, 2) **The Slime God** : une Blight Slime toutes les 4 s (au lieu de 1,5 s) ; Calamity++ : une de chaque
      couleur à tour de rôle
- [x] (08/12) **Wall of Flesh (Taming)** : invoqué la nuit, avec une maison libre : après les 3 min sans Guide
      (Calamity++ ; tout de suite en Full Fandom), le Guide revient en quelques secondes même de nuit ; le mener à moins
      de 50 blocs du mur l'apprivoise. Crash du 08/12 (porte qui s'ouvre près du joueur) : s'il se reproduit, le journal
      (client.log) contient une ligne « Porte (x, y) ... réparée » qui dit quelle porte : me l'envoyer
- [x] (08/12) **Inventors (Calamity++)** : après la Diamond Ring, calme 60 s (sans message depuis le 08/12) (les frapper fait échouer),
      puis apprivoisés. Full Fandom : tout de suite
- [x] (08/12) **Brain of Cthulhu (Calamity++)** : 5 problèmes, tous des mats en un (plus de mats en deux) ; une erreur en
      retire un. Après un mauvais coup, la position revient et un coup gagnant est surligné en vert 3 s, puis un autre
      problème. Mat immédiat dans un problème « en deux » (échiquier d'entraînement après le Moon Lord) : accepté
- [x] (08/12) **Skeletron (Calamity++)** : après chaque mini-jeu, la fenêtre reste 1,5 s et tout reste figé jusqu'à ce
      qu'elle disparaisse, puis le combat reprend. Les temps de combat alternent : bras de fer → tête+bras ; bonneteau →
      les bras partent en fumée (tête seule) ; Simon → les bras reviennent, puis calme 30 s, puis apprivoisé.
      Venu par la malédiction (sans bras de fer) : tête+bras, tête, tête+bras, tête (calme). Un jeu perdu change aussi
- [x] (08/12) **The Slime God** : dans la Corruption ou le Crimson, pendant la tentative, des Blight Slimes arrivent
      toutes les 1,5 s (4 s depuis le 08/12) (jusqu'à 4 de chaque sorte autour du joueur). Calamity++ : les deux couleurs dans n'importe quel
      biome du mal ; Full Fandom : seulement celle du biome
- [x] (31/10) **The Slime God** : pendant le combat, des Blight Slimes apparaissent malgré le boss (Corruption/Crimson) ;
      une Blight Slime qui touche le Paladin de sa couleur disparaît ; 20 de chaque couleur → apprivoisé (butin du noyau)
- [x] (31/10) **Skeletron (bras de fer)** : parler 3 fois à l'Old Man → texte qui propose un bras de fer, bouton « Arm
      Wrestle » (ensuite toujours là) ; le mini-jeu : la barre verte recule seule, cliquer quand le cran est dans la zone
      jaune (+5) ou orange (+10) ; spammer le clic ne marche pas. Gagné : Skeletron apparaît et est apprivoisé (donjon
      ouvert, l'Old Man devient le Clothier) ; perdu : on peut recommencer ; Échap abandonne
- [x] (31/10 soir) **Bras de fer (Skeletron)** : pendant le bras de fer, rien ne bouge et aucun ennemi n'apparaît ; un coup
      raté fait reculer de 3 (barre rouge, petit son) ; le monde repart quand la fenêtre se ferme (08/12) ; le clic gauche
      marche comme Espace

## Retour du 08/12 (validé le 08/12)

- [x] (08/12) **Level Meters et Stat Meter** en vente chez le Goblin Tinkerer : ni niveau ni bonus ni statistiques dans
      l'infobulle de la boutique ; une fois achetés, tout s'affiche
- [x] (08/12) **Redirections vers un autre wiki** : ouvrir Traveling Merchant (ou une autre page qui renvoie au wiki de
      Terraria, de Thorium ou de Shadows of Abaddon) mène directement à la page de ce wiki (réglage « Forward » des
      interwikis tgc, thm, soa), plus de page « Redirect page »
- [x] (08/12) **{{mode}} sans valeur Full Fandom** : plus de « / » devant le texte bleu de Calamity++ (ex. Taming,
      Crabulon) ; une ligne de liste propre à Calamity++ disparaît entière avec le lien « Modes » → Full Fandom (War,
      Horseman, Yharic Delight)
- [x] (08/12) **Yharic Delight** : la phrase « Yo, I'm Hungary !! » est dans les Notes de sa page (Calamity++), plus sur
      la page Taming
- [x] (08/12) **Estranged Son** : page créée (modèle du Giant Worm, format du Fandom), image du ver entier et des trois
      segments ; le lien de la page Taming n'est plus rouge
- [x] (08/12) **Calamitas' Brew** : sprite du wiki (et non plus l'actuel de Calamity). Même correctif pour 11 portages dont
      l'image du wiki allait à l'objet de Calamity qui les remplace (la recherche par classe suivait ses anciens noms) :
      `/wikigive Calamitas' Brew, Starfall, Deathwind, Seabound Staff, Thunderstorm, Gehenna` (Full Fandom : leur icône
      est celle du wiki ; en Calamity++, Flask of Brimstone, Star Shower... gardent leur image de Calamity)
- [x] (08/12) **Microcell Cut** : icône deux fois plus grande (60×80, réduite pour tenir dans la case) ; l'estoc garde
      sa taille
- [x] (08/12) **Metabolic Converter** : plus dans le sac de Crabulon (Revengeance) ; toujours dans celui de The Inventors
- [x] (08/12) **Recherche du wiki** : « BOHLDOHR », « Hive (Enemy) » et « Gel Armor » ne sont plus proposés (anciens
      titres supprimés). TitleKey activé : « astral bl » propose Astral Blade (suggestions insensibles à la casse ;
      l'index se reconstruisait encore juste après l'activation). Plus de paires à la casse près (« wulfrum a » : un seul
      Wulfrum armor ; « spell t » : Spell Tome, objet de Terraria, et Spell tomes, la classe)
- [x] (08/12) **Taming du Wulfrum Excavator** : le guider dans 10 filons de minerai (il les creuse) → apprivoisé, Wulfrum
      Lenses (le reste de la ligne du boss reste à tester)

## Retour du 07/12 (validé le 08/12)

- [x] (07/12) **Objets de lore** : nom et texte (Maj) du tableau « Lore items » — Lot du 07/12 : `/wikigive The Eater of
      Ireland, The Destroyer of Ireland, Crabulon, King Slime, Awakening`. Attendu : Eater of Worlds renommé « The Eater
      of Ireland » (texte du tableau), Destroyer « The Destroyer of Ireland » (texte « Paisley »), Crabulon « A crab
      and its mushrooms, a love story... », Awakening présent en Full Fandom (texte du tableau). Recettes des deux
      objets renommés toujours là (recherche par l'objet dans le guide).
- [x] (07/12) **Archangel Greaves** : recette 3 Divine Bar + 1 Profaned Core à l'Ancient Manipulator (faute de frappe du
      wiki corrigée : la Profaned Core manquait) — `/wikigive Divine Bar, Profaned Core`
- [x] (07/12) **Bohldohr, Hive (enemy), Gel armor** : titres du wiki corrigés (les données y étaient rangées sous
      « BOHLDOHR », « Hive (Enemy) », « Gel Armor ») ; rien ne doit changer en jeu : butin de Bohldohr (Lihzahrd Brick),
      éléments, armure Gel (`/wikispawn Bohldohr`)
- [x] (04/12) **Le mod se charge à nouveau** : deux classes en double l'en empêchaient (XB-∞ Hekate codée deux fois ;
      rayon de l'Ogsculian Burrower) ; Mirage Mallah : les Medjed ont leur image (elle était introuvable)
- [x] (03/12) **Sprites du wiki** (tous les modes), lot : `/wikigive Purified Jam, Calamitas' Brew, Astral Blade, Shadowdrop Staff`
      puis `/wikigive Corrupted Crusher Blade, Crimson Crusher Blade, Star Cannon EX` : icônes identiques à celles du wiki
- [x] (03/12) **Jauge de Shortstrike** : par défaut à la hauteur de la rage (Stamina Meter juste en dessous) ; une position
      déplacée à la main est gardée
- [x] (30/10) **Microcell Cut** (créée, sans recette : station Aquatic Hypercomputer pas encore faite) : un ennemi tué
      libère 3 étoiles à tête chercheuse (Ancient Astral Blight : particules jaunes et violettes, -52 PV/s) ; rareté C4
      violette ; Shortflurry : une étoile astrale par coup. Retour du 30/10 : sprite trop petit → image du wiki à sa
      taille d'origine (30×40, comme la Disease)
- [x] (31/10, phase 2) **Éléments des armures** : avec l'ensemble Victide complet (résiste à Water, Fire, Slash ;
      vulnérable à Unholy, Cold, Poison), un ennemi qui résiste au feu (Impious Immolator...) fait moitié moins de dégâts,
      un ennemi de glace le double ; une pièce seule ne change rien. Idem Aerospec, Desert Prowler, Statigel, Wulfrum...
- [x] (31/10, phase 2) **Wind** : un ennemi projeté par une arme de vent prend un second chiffre de dégâts en retombant au
      sol (petit nuage), plus gros après une longue chute ; rien sur les boss ni les ennemis volants
- [x] (31/10, phase 2) **Proficiency** : le Goblin Tinkerer vend 5 Level Meters (5 or) ; taper des ennemis fait monter la
      proficiency de la classe (une fois toutes les 2 s, plus vite avec la Level Meter) ; au niveau 1 (100 points),
      message « ... proficiency level up! » et feu d'artifice ; l'infobulle de la Level Meter montre niveau et bonus ;
      les mannequins ne comptent pas ; la proficiency reste après avoir quitté et relancé le personnage
- [x] (31/10, phase 2) **Spy (Full Fandom)** : avec une armure Spy, la jauge de discrétion pleine donne +67 % de dégâts
      Spy (+25 % à moitié de jauge, 0,5 % par point) ; les ennemis ciblent moins le joueur discret.
      En Calamity++, bonus de discrétion habituel de Calamity
- [x] (31/10, phase 2) **Metabolic Converter (Revengeance, les deux modes)** : nouveau personnage sans converter → pas de
      jauges de Rage ni d'Adrenaline ; utiliser le converter (sac de Crabulon) les débloque, définitivement pour ce
      personnage ; pareil en Calamity++ (validé 31/10)
      Réponse sur les éléments d'armure : voir `docs/decisions.md` (produit par élément, borné à ×0,25 / ×4).

## Portages : à tester en détail (validés le 03/12)

**Classes de Calamity refaites depuis** (`python tools/legacy_risks.py`, liste complète dans `reports/legacy_risks.md`) :
le portage réutilise un projectile ou une classe de base de Calamity qui a changé depuis la version d'où il vient.
Vérifier que l'effet décrit dans `docs/TESTS_VALIDES.md` (section « Référence ») est bien celui qu'on voit. Déjà validés en jeu, donc retirés : Aquatic Discharge, Cosmic Shiv, Diseased Pike, Energy Staff, Galileo Gladius, Lazhar, Sandslasher, Seabound Staff, Shock Grenade, Solar Flare, Soul Edge, Spore Knife, Starfall.

- [x] (validé 03/12) **Aeries** : `ShockblastRound` ; **Skullmasher** : `AMRShot` ; **Shroomerang** : `ShroomerangSpore` ; **Heart Rapier** :
      `BaseSpearProjectile` (lot du 01/12)
- [x] (validé 03/12) **Ancient Shiv** : `BaseShortswordProjectile`
- [x] (validé 03/12) **Bloody Rupture** : `BaseShortswordProjectile`
- [x] (validé 03/12) **Bouncing Betty** : `TotalityFire`
- [x] (validé 03/12) **Brimlash Buster** : `Brimlash2`, `BrimlashProj`
- [x] (validé 03/12) **Caliburn** : `BaseShortswordProjectile`
- [x] (validé 03/12) **Charged Dart Blaster** : `ChargedBlast`
- [x] (validé 03/12) **Divine Retribution** : `TeslaAura`
- [x] (validé 03/12) **Eutrophic Shank** : `BaseShortswordProjectile`
- [x] (validé 03/12) **Fulguration Halberd** : `BaseSpearProjectile`
- [x] (validé 03/12) **Gauss Dagger** : `GaussFlux`
- [x] (validé 03/12) **Impaler** : `FuckYou`
- [x] (validé 03/12) **Latcher Mine** : `BarrelShrapnel`, `TotalityFire`
- [x] (validé 03/12) **Leeching Dagger** : `BaseShortswordProjectile`
- [x] (validé 03/12) **Magna Striker** : `OpalStrike`
- [x] (validé 03/12) **Marnite Spear** : `BaseSpearProjectile`
- [x] (validé 03/12) **Night's Stabber** : `BaseShortswordProjectile`
- [x] (validé 03/12) **Phoenix Blade** : `FuckYou`
- [x] (validé 03/12) **Quasar** : `RadiantExplosion`
- [x] (validé 03/12) **Sky Stabber** : `StickyFeatherAero`
- [x] (validé 03/12) **Star Cannon EX** : `AstralStar`
- [x] (validé 03/12) **Tomatus** : `BaseShortswordProjectile`
- [x] (validé 03/12) **Urchin Spear** : `BaseSpearProjectile`, `UrchinSpikeFugu`
- [x] (validé 03/12) **Wulfrum Staff** : `WulfrumBolt`

**Comportement changé d'après la page** (pas celui du vieux code, voir `docs/decisions.md`) :

- [x] (validé 03/12) Mariana (bulles)
- [x] (validé 03/12) Hadopelagic Echo (ondes)
- [x] (validé 03/12) Animus (dégâts au hasard)
- [x] (validé 03/12) Temporal Floe Sword (horloge)
- [x] (validé 03/12) Impaler (Vampires tués d'un coup)
- [x] (validé 03/12) Purified Jam (une fois par personnage et par monde, Invincible)
- [x] (validé 03/12) Cursed Capper, Luminous Striker (ne traverse pas), The Reaper
- [x] (validé 03/12) Draedon's Remote (Taming d'Astrum Aureus)
- [x] (validé 03/12) Sticky Spiky Ball (Slimed, 7 balles)
- [x] (validé 03/12) Yanmei's Knife (effets Kami réécrits)
- [x] (validé 03/12) Elemental Excalibur (13e couleur : gris)

## Portages : test rapide (un par lot)

- [x] (validé 30/11) Lot du 29/10 : Leeching Dagger, Bloody Rupture, Ancient Shiv, Eutrophic Shank, Tomatus, Night's Stabber, Spore Knife, Caliburn, True Caliburn, True Night's Stabber, Terra Shiv, Blood Relic, Wulfrum Axe, Wulfrum Hammer, Waraxe, Warblade, Corrupted Crusher Blade, Crimson Crusher Blade, Mandible Claws, Mandible Bow, Raider's Glory, Bittercold Staff, Shadowdrop Staff, Hell Burst, Crystal Blade, Marnite Spear, Temporal Floe Sword, Sylvan Slasher, Animus, Blade of Enmity, Brimlash Buster, Phoenix Blade, Trinity, Fulguration Halberd, Mariana, Aquatic Dissolution, Impaler, Spectre Rifle, Star Cannon EX, Brimstone Flameblaster, Hadopelagic Echo, Crystal Flare Staff, Bouncing Betty, Latcher Mine, Quasar, Marked Magnum, Revivify Potion, Purified Jam, Dualpoon, Triploon.
      Retour du 30/11 : tout bon sauf True Caliburn, True Night's Stabber, Terra Shiv, Bittercold Staff, Hell Burst, Fulguration Halberd, Crystal Flare Staff, Dualpoon, Triploon → corrigés, à revérifier (section 1 de `docs/TESTS.md`)
- [x] (validé 30/11) Lot du 30/10 : Arcanum of the Void, Exo Gladius, Seabow, Redtide Sword, Seashell Boomerang, Urchin Spear, Urchin Flail. Anciennes armes de l'océan : présentes **dans les deux modes**, en plus de celles qui les ont remplacées dans Calamity en 2022 (Reed Blowgun, Urchin Mace, Fishbone Boomerang).
      Retour du 30/11 : tout bon sauf Urchin Spear → corrigés, à revérifier (section 1 de `docs/TESTS.md`)
- [x] (validé 30/11) Lot du 31/10 : Cursed Capper, The Reaper, Warbanner of the Sun, Alchemical Flask, Red Bow, Luminous Striker, Wulfrum Blade, Lazinator, Charged Dart Blaster, Acceleration Round, Cadance Potion, Shattering Potion, Frigid Bulwark, Marnite Bayonet, Bloody Edge, True Bloody Edge, Terra Edge, Magnum, Lightning Hawk, Magnum Rounds, Plague Hive, Catastrophe Claymore, Devastation, Armored Digger, Draedon's Remote, Alpha Virus. **Full Fandom** : nos portages des objets remplacés (Cursed Capper, Luminous Striker, The Reaper, Warbanner of the Sun, Rusty Medallion, Alchemical Flask, Red Bow, Marnite Spear, Marnite Bayonet) ; **Calamity++** : les objets actuels de Calamity sous ces noms.
      Retour du 30/11 : tout bon sauf Plague Hive, Devastation → corrigés, à revérifier ; Draedon's Remote de jour : plus tard (section 1 de `docs/TESTS.md`)
- [x] (validé 30/11) Lot du 02/11 : Arctic Arrow, Enhanced Nano Round, Superball Bullet, Holy Wrath, Penumbra, Profaned Rage, Titan Scale, Triumph, Monkey Darts, Sky Stabber, Sticky Spiky Ball, Bouncy Spiky Ball, Verdant, Golden Gun, Gauss Dagger, Gauss Pistol, Magna Striker.
      Retour du 30/11 : tout bon sauf Arctic Arrow → corrigés, à revérifier (section 1 de `docs/TESTS.md`)
- [x] (validé 30/11) Lot du 13/11 : Astral Blade, Coral Cannon, Clamor Noctus, Plague Keeper, Poison Pack, The Enforcer, Tesla Potion, Yharim's Stimulants, Divine Retribution, Hell's Sun, Fish of Light, Fish of Night, Molecular Manipulator, Dodu's Handcannon, Yanmei's Knife, Gatling Laser, Old Power Cell, Shroomite Visage, Acidic Rain Barrel, Nychthemeron, Sea Urchin, Cosmic Elemental, Calamitas' Brew, Revengeance et Death (objets de difficulté), Alpha Ray, Elemental Excalibur.
      Retour du 30/11 : tout bon sauf Molecular Manipulator, Calamitas' Brew → corrigés ; Sea Urchin et Cosmic Elemental (ennemis) pas encore vus : section 1 de `docs/TESTS.md`
- [x] (validé 30/11) Lot du 19/11 : ancienne Wulfrum armor (5 casques, plastron, jambières ; rendu porté, bonus d'ensemble).
      Retour du 30/11 : la page « Wulfrum armor » décrit l'armure actuelle, mais les pages des anciennes pièces ont encore leur recette : les deux armures restent

## Corrections du 30/11, 3e retour (validées le 03/12)

- [x] (validé 03/12) **Cosmic Elemental** : IA refaite (l'IA vanilla du Granite Elemental le bloquait) : vole
      doucement vers vous à travers les murs en ondulant ; en Expert, frappé, il se roule en boule 1,5 s
- [x] (validé 03/12) **Panic Attack** : au moins 9 s, puis tant que la jauge est à 0 (elle ne repart plus pleine) ;
      s'arrête quand on regagne de la Stamina (parler à un PNJ en Calamity++, The General, mourir) ; l'écran est
      maintenant aussi **fortement déformé** (il faut l'éclairage « Color » ou « White »)
- [x] (validé 03/12) **Stamina en Calamity++** : pertes plus lentes (÷1,5) ; voler retire 20 (pas 90) ; le Stylist et
      la Zoologist font baisser de 3/s (au lieu de tout vider) ; le ÷1,5 ne s'applique pas à ces pertes déjà réduites (ni
      aux poussières : 1 toutes les 5 s) ; sans ennemi proche ni boss, la jauge remonte (2/s, 5/s
      assis, couché ou près d'un feu de camp). En Full Fandom : rien de tout ça
- [x] (validé 03/12) **Stamina Draught** (Calamity++ seulement : Bottled Water + Feather + Blinkroot sur une
      bouteille ; image provisoire de la Featherfall Potion) : rend la moitié de la jauge, puis Stamina Sickness 1 min

## Corrections du 30/11 (validées le 30/11, 2e retour)

- [x] (validé 30/11, 2e retour) **Bittercold Staff** : 2 à 5 pics de glace en éventail bien ouvert (environ 36°) autour du curseur
- [x] (validé 30/11, 2e retour) **Hell Burst** : tenu comme un bâton, pointé vers le curseur
- [x] (validé 30/11, 2e retour) **Fulguration Halberd** (clic droit), **Urchin Spear**, **Marnite Spear** : la lance pointe vers le curseur des deux
      côtés (même défaut que la Diseased Pike le 22/10 ; la Marnite Spear l'avait aussi)
- [x] (validé 30/11, 2e retour) **Crystal Flare Staff** : flammes de givre bien visibles (plus grandes, lumineuses, traînée de glace) puis explosion
- [x] (validé 30/11, 2e retour) **Plague Hive** en Calamity++ : l'infobulle décrit l'aura (20 blocs), la Plague et les Plague Seekers, les abeilles
      fortes et l'immunité à la Plague ; en Full Fandom : l'infobulle de la page
- [x] (validé 30/11, 2e retour) **Devastation** : les décharges explosent au contact ou près d'un ennemi, puis disparaissent (plus de décharges
      immobiles qui blessent jusqu'à la fin de leur durée)
- [x] (validé 30/11, 2e retour) **Arctic Arrow** : un zombie, un slime, un ennemi du Crimson touchés sont figés 0,5 s (teinte cyan, poussière de
      glace) puis repartent ; les boss ne sont pas figés. Même debuff (Glacial State), donc plus fort aussi pour la
      Temporal Floe Sword, la Mist Arrow de l'Effluvium Bow (Full Fandom), le Glacial Crusher...
- [x] (validé 30/11, 2e retour) **Molecular Manipulator** : un ennemi grandi ou rapetissé a une hitbox à sa nouvelle taille (les coups le touchent
      sur tout le sprite, ses pieds restent au sol)
- [x] (validé 30/11, 2e retour) **Calamitas' Brew** : l'icône d'Abyssal Flames s'affiche au-dessus du mannequin. Nos autres debuffs aussi, au-dessus
      des boss et du mannequin (War Cleave, Glacial State, Kami Flu, Demon Flames...) ; jamais ceux des éléments
- [x] (validé 30/11, 2e retour) **True Caliburn, True Night's Stabber, Terra Shiv** : le rayon part dans la direction de l'estoc
      (reste : partir du bout de l'épée, section 1 de `docs/TESTS.md`)
- [x] (validé 30/11, 2e retour) **Dualpoon, Triploon** : harpons visibles contre un ennemi collé (reste : tirs parallèles et sans
      chaîne, section 1 de `docs/TESTS.md`)
- [x] (validé 30/11, 2e retour) **Sea Urchin** : ennemi de l'océan, bondit, Venom, Urchin Stingers
- [x] (validé 30/11, 3e retour) **True Caliburn, True Night's Stabber, Terra Shiv** : le rayon part du bout de l'épée
- [x] (validé 30/11, 3e retour) **Dualpoon, Triploon** : harpons parallèles, sans chaîne
- [x] (validé 30/11, 3e retour) **Stamina Meter** : taille 1×, sous la jauge de Shortstrike

## Référence : comportement attendu des portages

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

### 2.4 Shortstrike (page Shortstrike, 22/10), puis passes du 24/10 au 31/10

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
- [x] (31/10, validé) **King Slime (correctif)** : le sprite grossit avec la hitbox, jusqu'à ×1,5 ; le progrès avance tant qu'il
      est Slimed par le Slime Gun (debuff au-dessus de lui), même entre deux jets ; apprivoisé après 3 min Slimed en
      Calamity++, 5 min en Full Fandom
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
- [x] (31/10, validé) **Eye of Cthulhu (correctif)** : tourner autour de l'œil affiche « 1/30 », « 2/30 »... ; faire un tour
      entier dans l'autre sens affiche « ↺ 0/30 » et repart de zéro ; ses charges seules ne font pas avancer
- [x] (31/10 soir, validé) **Perforators** : les vers relâchés ne meurent plus pendant le combat ; les Estranged Sons font la
      moitié de leur taille d'avant ; 50 vers peuvent être relâchés (chaque Estranged Son n'occupe plus qu'une place de
      PNJ) ; les segments blessent toujours au contact
- [x] (31/10, validé) **Perforators** : pendant le combat, relâcher des Worms (ou une Worm Statue) : chacun devient un Estranged
      Son (ver violet qui creuse vers le joueur) au bout de 5 s, « ♥ 25 % » à 13 ; en tuer un fait échouer la tentative ;
      à 50, les Perforators et les Estranged Sons disparaissent
- [x] (31/10 soir, validé) **Queen Bee** : dans une ruche, tirer au Bee Gun (ou Beenade, Bee's Knees) : les abeilles rebondissent
      sur les murs sans disparaître et vivent ~15 s ; compteur « x/100 bees » au-dessus du joueur ; à 100, la Queen Bee
      apparaît et est apprivoisée aussitôt. Hors ruche, les abeilles meurent comme avant (2,5 s, 3e rebond)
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
- [x] (31/10 soir, validé) **Eater of Worlds** : manger un aliment pendant le combat : rien tout de suite, « X digested! » à la
      fin de son Well Fed ; retirer le Well Fed d'un clic droit : message, ne compte pas. Calamity++ : le même aliment
      deux fois ne compte qu'une fois (message en le mangeant et à la fin du Well Fed) ; Full Fandom : il compte
- [x] (31/10 soir, validé) **Crabulon** : manger un Yharic Delight dans les 5 s après son apparition l'apprivoise ; après 5 s, rien
- [x] (31/10 soir, validé) **Calamity++** : taper « Yo, I'm Hungary !! » à côté du Traveling Merchant : réponse en vert et un Yharic
      Delight ; une 2e fois pendant la même visite : rien ; à sa visite suivante : de nouveau un. En Full Fandom : rien

## Décisions tranchées

- [x] Écarts de stats extrêmes : tous tranchés (`tools/stats_decisions.json`)
- [x] Full Fandom : anciens objets dont le wiki ne parle nulle part → masqués aussi (tranché le 21/10, tests en 2.3)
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
