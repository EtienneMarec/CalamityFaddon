# Objets cités sans page : propositions (A / B)

Règle du 03/12 : un objet dont parlent d'autres pages du wiki sans avoir de page reçoit une page dans `wiki/` et un objet
**en Calamity++ seulement** (`docs/decisions.md`, « Objets cités sans page »). Ce fichier propose **deux fonctionnements
par objet**, comme pour les récompenses de Taming : réponds **A**, **B** ou autre (une ligne suffit, ex. « Garic Bar : B,
Clotted Gel : A avec 30 % »). Rien n'est codé avant ta réponse, sauf la Death Candle (déjà faite en A, modifiable).

Colonnes : **Img** = image sur le wiki (✔) ou à dessiner (✘, liste `docs/SPRITES.md`). « Sert à » = recette du wiki qu'il
débloque en Calamity++. Liste brute des noms : `reports/mentioned_missing.md` (`tools/mentioned_missing.py`).

**Pas dans ce fichier** (déjà ailleurs ou autre règle) :
- Les **parchemins** (Abzu, Aeroscript, Scroll of Night...) : la page de groupe *Scrolls* les décrit → contenu normal du
  wiki, dans les deux modes. Seuls les 8 marqués « WIP » sur cette page ont besoin d'une proposition (section 5).
- Les **anciens objets de Calamity** cités seulement par des listes (Cosmic Bolter, Fabstaff, Proporse Pistol, Seared Pan,
  True Excalibur Shortsword, Planetary Annihilation, Augur of the Elements, Rogue Level Meter, Grand Guardian, Majestic
  Guard, Celestial Claymore, Lunar Kunai, Rogue Emblem, Excalibur Shortsword...) : leur vrai code existe
  (`tools/legacy_extract.py`) ; question à part en section 7.
- Ennemis, projectiles, attaques de boss, icônes : ce ne sont pas des objets (ennemis cités sans page : question en
  section 8).
- Les noms cités seulement en texte (comme la Death Candle) : deuxième passe en section 9 (premiers résultats).

---

## 0. Déjà fait

| Objet | Cité par | Img | A (fait) | B |
|---|---|---|---|---|
| Death Candle | Demon Potion (« sert à fabriquer ») | ✘ | bougie posée : près d'elle, effet de l'Evil (apparitions ×11) ; Water Candle + Demon Potion | potion-bougie consommable : 10 min d'Evil plus fort (×15), mais +10 % de dégâts subis |
| War, Horseman of the Apocalypse | recette de la Cosmic Anvil (Iron Shortsword + Auric/Cosmilite + 300 Bloodbath Dye) | ✘ (Iron Shortsword du jeu teintée) | **les deux modes** (07/12) : sans effet en Full Fandom, épée courte de fin de jeu en Calamity++ (666, War Cleave, 3 lames du ciel à chaque ennemi tué) | invocation : cavalier rouge |
| Fate | Taming (Wall of Flesh) | ✘ (provisoire) | **C** (08/12, idée de l'utilisateur) : souvenir en Full Fandom ; Calamity++ : la Rage réduit les dégâts subis (35 à 60 %) et l'Adrénaline donne de la vitesse au lieu des dégâts | non retenus : A accessoire : toutes les 3 min, survit à un coup mortel avec 1 PV ; B accessoire : sous 25 % de vie, +10 % de dégâts et 10 % d'esquive |
| Bloated Gel | Taming (King Slime) | ✘ (provisoire) | **C** (09/12, idée de l'utilisateur) : souvenir en Full Fandom ; Calamity++ : accessoire « spectateur » (les boss ignorent le porteur, qui ne peut pas les toucher ; équipe à part pendant le combat) | non retenus : A accessoire : pas de dégâts de chute ; une chute de haut fait rebondir ; B accessoire : bouclier de gelée qui absorbe un coup toutes les 30 s et rend l'agresseur Slimed |
| Heaven's Crown | Heavenly Ogsculite (butin, 10 %) | ✔ | (09/12, idée de l'utilisateur, choix A) Calamity++ seulement : covering, on attrape le soleil ou la lune au pointeur comme au menu, l'heure suit (pas pendant un boss) | B : seulement visuel (l'heure ne change pas) |
| Motherbrain | Taming (Queen Bee) | ✘ (provisoire) | **C** (10/12, idée de l'utilisateur) : souvenir en Full Fandom ; Calamity++ : drone « FPV », une grosse abeille pilotée aux touches de déplacement, caméra qui la suit (explorer, s'amuser) | non retenus : A accessoire : les abeilles du joueur deviennent des Giant Bees ; +1 abeille par essaim ; B accessoire : les abeilles du joueur vivent 2 fois plus longtemps et infligent Confused |

## 1. Matériaux qui débloquent des recettes

| Objet | Sert à | Img | A | B |
|---|---|---|---|---|
| Alien Biomass | Primordial Life (avec Floral, Aquatic, Insect, Visceral Biomass) | ✔ | lâché par les ennemis de Martian Madness et de l'Astral (5 %) | fabriqué : 5 Stardust + 1 Mysterious Circuitry → 5, Alchemy Table |
| Aquatic Biomass | Primordial Life | ✔ | lâché par les ennemis de l'océan, du Sunken Sea et de l'Abyss (5 %) | pêché (caisse de l'Abyss) |
| Insect Biomass | Primordial Life | ✘ | lâché par les ennemis de la Jungle souterraine et de la ruche (5 %) | fabriqué : Bee Wax + Stinger + Vile/Vertebra, Alchemy Table |
| Visceral Biomass | Primordial Life | ✘ | lâché par les ennemis de la Corruption et du Crimson (5 %) | lâché par les boss du monde maléfique (Eater of Worlds, Brain of Cthulhu, Hive Mind, Perforators : 5 à 10) |
| Clotted Gel | Absolute Gel | ✘ | sa recette du wiki (30 de chaque gel, Static Refiner) ; aucun effet | même recette + consommable : soigne 50 PV et Slimed 5 s |
| Onyx Gun Parts | Onyx Purge, Onyx Minigun, Onyx Overlord's Gunsaw | ✔ | lâché par Onyx (Onyx Overlord, 100 %) quand il existera | fabriqué : 10 Onyxia (fragments) + 5 Exo Prism, Draedon's Forge |
| Garic Bar | (ingrédient de fin de jeu) | ✘ | sa recette du wiki (60 Auric Ore, 1 Garon Scale Fragment, 1 Yharim Bar), barre seule | même recette, et bloc posable qui brille (comme les barres du jeu) |
| Condensed Acid | (résultat seul) | ✘ | sa recette du wiki (6 objets de l'Acid Rain, Condenser) : munition, 30 balles d'acide (Irradiated) | accessoire : immunité à l'Acid Rain et Sulphuric Poisoning sur les coups |
| Green Demon Head | Essential Essence Bar | ✔ | lâché par le Green Demon (100 %, page du Green Demon) — l'objet existe en Full Fandom aussi ? | idem, Calamity++ seulement (règle) |
| Exotic Bundle of Balloons | BFB | ✔ | fabriqué : Bundle of Balloons + 5 Exodium Cluster, Tinkerer's Workshop (accessoire : 3 sauts en plus) | matériau seul, lâché par les ennemis volants du Caelus |
| Broken Skull | Edgeterrence | ✘ | lâché par le Skeletron Prime en Death (25 %) ; matériau | accessoire : +10 % de critique, les coups critiques infligent Bleeding |
| Spirit of the Nightmare | Dead Star's Laser Rifle | ✘ | lâché par les ennemis de l'Astral Infection la nuit après la Moon Lord (5 %) | lâché par les Nightmare (ennemis du Frost Moon / Pumpkin Moon) |
| Tectonite | (butin de Poobis Prime) | ✘ | matériau, minerai posable | rien tant que Poobis Prime n'existe pas (le boss n'a pas de page) |
| Pitchblende | (minerai du Caelus, après le Vision of the Tyrant) | ✔ | minerai des planétoïdes du Caelus | minerai + barre (Pitchblende Bar) pour une armure plus tard |
| Rendplate / Strangeplate / Surtplate | Shimmer (chaîne Zotplate → Rendplate → Surtplate → Bloodplate) | ✘ | blocs : Essence of Rend / Strange Matter / Essence of Surt + Obsidienne (3), Hellforge, comme le tableau *Blocks* | idem + murs assortis |
| Galactic Dye | — | ✔ | teinture (10 or, rareté 14 d'après *Dyes*) : couleurs d'espace qui défilent | teinture vendue par la Starborn Princess |
| Bloodstone Dye | Sacrificial Writings | ✘ | teinture : Bloodstone + Bottled Water, Dye Vat | lâchée par les ennemis de la Blood Moon après Providence (2 %) |
| Essence Reformational Station | (meuble) | ✔ | sa recette du wiki ; station qui transforme une essence en une autre (comme le Shimmer, 1 pour 1) | meuble décoratif qui compte comme Hellforge |
| Saucer Scrap | (attaque de l'Empyreon) | ✘ | matériau lâché par l'Empyreon et les Martian Saucers | rien : c'est une attaque, pas un objet |

## 2. Armes et outils issus de recettes

| Objet | Recette du wiki | Img | A | B |
|---|---|---|---|---|
| Cosmicpopper | Vortexpopper + Effervescence, Ancient Manipulator | ✔ | fusil : bulles qui éclatent en étoiles | fusil : salve de 3 balles cosmiques qui percent |
| Deislab | Apoctolith + Exorcism | ✔ | arme de lancer (Rogue) : dalle sacrée qui explose en éclats | grand marteau de mêlée qui fait tomber des colonnes de lumière |
| Gootured Saddle | Slimy Saddle + Gelatinous Pillion | ✘ | monture : slime géant, saut très haut, rebondit sur les ennemis | monture volante en gelée (comme le Queen Slime) |
| Space Render | Laser Drill + Grarble Obliterator | ✔ | foreuse-laser (pioche 275) | arme : rayon laser qui creuse et blesse |
| The Transmogrifier | The Transformer | ✔ | arme : transforme les ennemis faibles en lapins | accessoire : change l'apparence du joueur en ennemi tué au hasard |
| Wall of Celestial Cannon | Electrosphere Launcher | ✔ | lance-grenades : sphères électriques en mur | tourelle : canon céleste posé qui tire seul |
| Hyperian | Durendal + ..., Hypercomputer | ✘ | épée : la Durendal améliorée, rayons hyperions | lance : charge en ligne droite |
| Spectrum Starblast | Kaleidoscope + ... | ✘ | fouet : étoiles de toutes les couleurs | baguette magique : faisceau arc-en-ciel |
| Lacerang | 20 Esseric Bar | ✔ | boomerang Rogue qui lacère (Bleeding) | boomerang qui se divise en 3 |
| Staff of the Esserwyrm | 20 Esseric Bar | ✘ | invocation : petit Esserwyrm (ver) | bâton magique : ver de magie qui serpente |
| Listenant | 20 Bloodred Reactive Essence | ✔ | arme magique : sons qui rebondissent | accessoire : révèle les ennemis proches |
| Massacre Chain | 20 Bloodred Reactive Essence | ✔ | fléau : chaîne qui vole la vie | fouet : marque la cible (+dégâts des sbires) |
| Bubblebringer | Effervescence + Natrisodic Alloy | ✘ | arme magique : bulles géantes | invocation : poisson-bulle |
| Cellar Violence | Malevolence + Lethal Disease Canister | ✔ | lance-flammes de peste | fusil à pompe infecté |
| Cellkiller | Grand Reef + Natrisodic Alloy | ✘ | lance : cellules qui explosent | arme Rogue : javelots |
| Cor Scorpii | Cirrhotipede + Lethal Disease Canister | ✘ | fouet scorpion (venin) | invocation : scorpion |
| Deadly Bombardier | The Hive + Lethal Disease Canister | ✔ | lance-roquettes de peste (abeilles) | invocation : bombardier qui largue des bombes |
| LPW "Lustre" | Sign of the Operator + Square Striker + ... | ✘ | fusil laser (LPW = laser à impulsions) | canon à particules qui charge |
| Matter Beacon | Guidelight of Oblivion + Natrisodic Alloy | ✘ | invocation : balise qui tire de la matière | outil : téléporte au dernier point de mort |
| Quadripike | Poison I-Bee + Lethal Disease Canister | ✔ | lance à 4 pointes | arme Rogue : 4 lances lancées |
| Square Striker | The Food Chain + Cored Line + Hyperian | ✘ | arme de mêlée : carrés d'énergie | yoyo carré |
| Staff of Lethality | Plague Staff + Lethal Disease Canister | ✔ | bâton magique de peste (Plague) | invocation de peste |
| Relative Hook | Anti-Gravity Hook + Static Hook | ✔ | grappin : anti-gravité, 3 crochets | grappin qui ralentit le temps autour |
| Acid Engine Code / Axidance Staff / Preaccider Staff | 20 Accidated Reactive Essence | ✔ | trois armes acides (Code : outil qui fait tomber l'Acid Rain ; Axidance : bâton ; Preaccider : invocation) | trois armes acides au hasard de classe (à décider une par une) |
| Bloodseeker | 20 Bloodred Reactive Essence | ✔ | arc : flèches de sang à tête chercheuse | pistolet : balles vampiriques |
| Darkvision / Somniphobia | 20 Noctic Reactive Essence | ✔ | Darkvision : accessoire (voir dans le noir, ennemis révélés) ; Somniphobia : arme de cauchemar | les deux armes |
| Frosthrower | 20 Waterfreeze Reactive Essence | ✔ | lance-flammes de glace (Frostburn) | lance-glaçons |
| Losbaf's Razor | 3 objets d'invocation des boss mécaniques + Exo Core | ✔ | épée exo : lames mécaniques | rasoir Rogue |
| Molten Cog Staff | Flahium Bar + Sawmill + ... | ✘ | invocation : engrenages en fusion qui tournent | bâton : scies brûlantes |
| Thanatos Head | Medusa Head + Exo Core + ... | ✔ | arme magique : tête de Thanatos qui tire des lasers (comme la Medusa Head) | objet d'invocation d'un Thanatos seul |
| Apocalyptic Blaster / Endbow / Omnicide Blade / The God's End / Eschatome / Horseslime Staff | Entropic Refiner (Life Alloy, Quark-Gluon Sludge, Omnicidal Sludge Bar) | ✔/✘ | version « fin du monde » de l'arme d'origine (même tir, plus fort, ajoute du sludge) | arme nouvelle par objet (à décider une par une) |

## 3. Ensembles

| Ensemble | Objets | Img | A | B |
|---|---|---|---|---|
| Verdantium | Bloombow, Chain Mail, Chakram, Greataxe, Greatblade, Guise, Jetpack, Leggings, Mask, Pickaxe, Piercer, Spinner, Warhelm (Verdantium Bar, Mythril Anvil) | ✔ pour certains | armure de Hardmode de la Jungle (3 casques : mêlée, distance, Rogue) + outils et armes de rang Mythril | idem, un seul casque |
| Sea Stone | Axe, Combat Helmet, Combat Pants, Combat Vest, Crossbow, Hammer, Naginata, Pickaxe (Sea Stone Bar, Iron Anvil) | ✔ pour certains | armure et outils d'avant le Hardmode de l'océan (rang Gold) ; bonus : respiration sous l'eau | idem, bonus : +vitesse dans l'eau |

## 4. Groupes (une décision pour tout le groupe)

| Groupe | Exemples | A | B |
|---|---|---|---|
| Sacs de trésor de boss qui existent chez nous | Treasure Bag (Pandora), (Garon), (Sigmund)... | sac Expert normal avec le butin de la page du boss | pas de sac (butin direct) |
| Objets « Lore » | Caelus (Lore), Pandora (Lore), The Forbidden Lantern (Lore)... | objet de lore lâché à la 1re mort du boss, texte écrit à partir de la page | idem + effet passif léger dans l'inventaire (comme les lore de Calamity) |
| Trophées, masques, reliques, boîtes à musique | Goozma Trophy, Poobis Prime Mask, Music Box (The Swamp)... | trophée/masque/relique comme ceux du jeu (10 % / 14 % / Master) ; boîtes à musique sans musique (aucune n'est sur le wiki) | trophées et masques seulement |
| Meubles de *Furniture Sets (CTotA)* | Bronze Chair, Aeroplate Table... (305) | meubles normaux (image du wiki si elle existe, sinon à dessiner) | seulement les ensembles dont le wiki a les images |

## 5. Parchemins « WIP » (page *Scrolls*)

| Parchemin | Associé à | A | B |
|---|---|---|---|
| Innovation | Wulfrum Excavator | +15 % de vitesse de minage, -3 défense | les tirs touchés posent un petit drone Wulfrum qui tire 3 fois |
| Woven Fragments of the Clone | Calamitas | Brimstone Flames sur les coups ; -5 défense | une fois par minute, un clone d'ombre répète votre attaque |
| Troposphere | Plantera | +2 PV/s à la surface le jour ; -4 défense | des épines poussent sous vos pieds (contact) |
| The Black Death | The Plaguebringer Goliath | les ennemis tués propagent la Plague ; -5 défense | aura de peste (dégâts autour) mais -1 PV/s |
| Main Sequence | Astrum Deus | +10 % de dégâts la nuit, -10 % le jour | toutes les 10 s, une étoile tombe sur l'ennemi le plus proche |
| Selene | Blood Moon | pendant la Blood Moon : +15 % de dégâts et vol de vie léger ; -4 défense | lumière de lune : visibilité accrue et ennemis révélés la nuit |
| Sacrificial Writings | Ravager | +20 % de dégâts, -20 PV max | tuer un ennemi rend 5 PV mais blesse de 2 PV par coup donné |
| Viral Paper | Profusion | les coups infligent un virus qui se propage d'un ennemi à l'autre | +1 sbire, les sbires infligent Poisoned |
| Infested Paper (sans page ; icône « InfesInd » ; sert à la Viral Paper) | Profusion ? | parchemin : les ennemis tués lâchent un nuage infecté (Poisoned) ; -3 défense | simple matériau (Calamity++ seulement) |

**Desolace** (cité seulement par la recette de l'Emperor ; le wiki a son icône d'interface « DesInd ») :
- **A** : c'est The Voidlands sous un autre nom → on corrige la recette de l'Emperor dans notre wiki (The Voidlands à la
  place) : l'Emperor devient fabricable dans les deux modes (sa page dit déjà « effets d'Aeroscript, The Voidlands et
  Innovation »).
- **B** : parchemin à part, Calamity++ seulement : ruée vers le bas qui fait trembler le sol (dégâts autour), recharge 10 s.

**Objets « Lore » des boss qui n'existent pas encore** (Goomageddon, Goozma, Profusion, The Exosphere, The Starborn Moth,
The Wulfrum Excavator) : avec Desolace et Infested Paper, ils bloquent 7 parchemins sur 23 (Sickly Parchment, Writings
of the Creator, Viral Paper, Emperor, Carbon Fiber Fabric, Innovation, Woven Fragments of Destruction). Décision du
groupe « Objets Lore » (section 4), ou les faire tomber du boss quand il existera.

## 6. Divers

| Objet | Cité par | Img | A | B |
|---|---|---|---|---|
| Jewel Stand, Orb Stand, Profaned Stand | Apocalyptic Jewel, Lost Shrine, Profaned Domain | ✘ | meubles décoratifs | supports qui exposent un objet (comme un présentoir) |
| Holy Grass, Sacred Soil, Sacrosanct Rose, Sanctified Flower Seeds | Profaned Domain | ✘ | blocs et plantes du Profaned Domain (biome) | rien tant que le biome n'existe pas |
| Plagued Hive, Plagued Vine Wall | Plagued Jungle | ✘ | bloc et mur de la Plagued Jungle | idem |
| Tapehook | Hooks | ✘ | grappin court (bande adhésive) qui colle aux ennemis | grappin normal, portée 20 |
| Movie Sign | Furniture | ✘ | panneau décoratif | panneau qui affiche un texte choisi |
| Dawn Bulb, Mud Ball, Sickweed | The Swamp | ✘ | plantes et munitions du Swamp (biome) | rien tant que le biome n'existe pas |
| Fossilized Acorn, Tarrablossom, Tarragrass Seeds, Tarravine | Tarragon Remains | ✘ | plantes et graines des Tarragon Remains (biome) | idem |

## 7. Anciens objets de Calamity cités seulement par des listes

(07/12) Virid Vanguard retiré de cette liste : il est toujours dans Calamity 2.2.2, et c'est l'objet que le Fandom a
renommé Virid Vangar (remplacement, `tools/glossary.json`).

Cosmic Bolter, Fabstaff, Proporse Pistol, Seared Pan (✔ image), True Excalibur Shortsword, Excalibur Shortsword,
Planetary Annihilation, Augur of the Elements, Rogue Level Meter, Grand Guardian, Majestic Guard,
Celestial Claymore, Lunar Kunai, Rogue Emblem, Blood Fountain of Revengeance, Satanic Scepter of Death...

- **A** : les porter depuis le vieux code de Calamity (comme les autres portages), en Calamity++ seulement.
- **B** : les porter dans les deux modes (le wiki les cite, comme les pages historiques déjà portées).

## 8. Ennemis cités sans page (pas des objets)

Environ 300 (Ogswarm, Martian Madness, Jelly Monsoon, Hydrabots Invasion, The Hive, The Aether...). La règle vaut-elle
aussi pour eux ?

- **A** : oui, ennemis inventés en Calamity++ (comportement d'un ennemi proche du jeu, butin léger).
- **B** : non, seulement les objets.

## 9. Deuxième passe : objets cités dans le texte des pages

| Objet | Cité par | A | B |
|---|---|---|---|
| Meaty Worm | Nether, Sigmund (« Nether sert à fabriquer le Meaty Worm ») | appât de pêche (puissance 50) qui attire des poissons de l'Underworld | objet d'invocation : un ver de viande géant (mini-boss) dans l'Underworld |
| Aerial Abysscent Crate | Skyline Attractor (« obtenu dans les Aerial Abysscent Crates ») | caisse de pêche du ciel (Space) après Umbrus : Skyline Attractor, Esseric Bar, or | caisse de l'Abyss rare (1 %) avec les mêmes objets |
| Angelinite Bar | Angelinite Ore (« sert à fabriquer des Angelinite Bars ») | barre : 4 Angelinite Ore à l'Adamantite Forge, matériau | idem + armure Angelinite plus tard |
| Bandits Gift | Raggedy Plush (récompense de la quête du Bandit) | sac : or, Raggedy Plush en vanité, 1 objet du Bandit au hasard | accessoire : +10 % de chances de vol d'argent sur les ennemis |
| Bloodflare Rod | Challenges, Charm Gar (lâché par le Charm Gar) | canne à pêche (puissance 65) qui pêche pendant la Blood Moon des Blood Orbs | idem, ses bouchons sont des boules de feu qui blessent |
| Calamitous Infinity Crown / Interdimensional Fanny Pack | Super Ultimate Final Challenge Rush (récompenses) | couronne : +10 % de tout, 1 vie de réserve ; sac : inventaire en plus (Void Bag) | rien tant que le défi n'existe pas |
| Charged Amulet | Wulfrum Megamechwyrm (le Bandit le vend après) | accessoire : les coups font une étincelle électrique (Electrified) | accessoire : +1 sbire Wulfrum |
| Delicious Key | Delicious Meat Ending (Crabulon la lâche) | clé qui ouvre la porte du Shroom Garden | objet de collection sans usage |
| Essence of the Upgrade | Portative Forging Station (sert aux améliorations) | matériau lâché par les boss (1 à 3) après le Crazed Mechanic | fabriqué au Portative Forging Station |
| Gar Scales | Garon (le Bandit les vend ensuite) | matériau (écailles) pour des armes de Gar | consommable : +10 défense 5 min |
| Genesis Auric Soul | Goozma (lâchée) | amélioration permanente : +1 place d'accessoire | matériau de fin de jeu |
| Lacelic Soul | Lacoplasm (« obtenu des Lacelic Souls ») | ennemi-âme du froid qui lâche le Lacoplasm | matériau (âme) lâché par les ennemis de la neige après Umbrus |
| Perfectly Generic Object | Fatal Circuit (le Cyborg le vend) | objet sans effet (clin d'œil) | bloc décoratif cube |
| Roomba Staff | Challenges (lâché par Amazon Prime) | bâton d'invocation permanent : un aspirateur qui ramasse les objets et frappe | rien tant qu'Amazon Prime n'existe pas |
| Scorched Worm Tooth (fait le 22/12) | The Cauldron (la Dryad le vend ensuite, Expert) | accessoire : Worm Tooth amélioré (On Fire! sur les coups) | matériau |
| Spooky Skull | Challenges (invoque Bob, the Scary) | objet d'invocation de Bob (si on fait le boss) | rien tant que le boss n'existe pas |
| Void Biscuit | Voidseer Mole (lâché) | nourriture : Well Fed 10 min + immunité au Void | familier : petite taupe |
| Dimensional Communication Transfer Device / Emergency Transfer Machine / Emergency Cortex Transfer Machine | AX-P03 (procédure d'invocation) | avec le boss AX-P03 | rien avant le boss |
| Honey Splashers | The Plaguebringer Goliath (conseil) | accessoire : bottes qui laissent du miel (comme les Honey Balloons) | rien |
| Suspicious Crate | Town Slimes (l'ouvrir dans le Sulphurous Sea après l'Aquatic Scourge libère le Toxic Slime) | caisse de pêche rare du Sulphurous Sea (après l'Aquatic Scourge), butin de l'Abyssal Crate + le Toxic Slime | pas d'objet : n'importe quelle Abyssal Crate ouverte là-bas suffit (fait ainsi en attendant) |

**[validé 09/12]** Références à d'autres œuvres : Defender's Crest et Isma's Grove (Dung Defender = Hollow Knight) **se
font**, comme les autres références à d'autres jeux, adaptées à Terraria (sprites à nous : les images de la page Dung
Defender viennent de Hollow Knight). **[validé 09/12]** Amazon et Amazon Prime **se font** aussi (pastiche de marques
réelles : Alexa, Kindle Fire, Walmart, produits de ménage ; à adapter : butin Golden Shower et Poo, « gyatt », Skibidi Toilets, Yharim's Bodypillow, Pride Flag et
Pronoun Badge en butin moqueur, phase 3 avec de vraies personnes, Jeff Bezos et Elon Musk). **[validé 09/12]** Astrageldon Slime **se fait** (voir section 13) ; fait le 22/12.

## 10. Boss dont l'invocation et le butin n'ont pas de page

Le boss a sa page, mais l'objet qui l'invoque et/ou son biome n'en ont pas : avec la règle « objets sans page =
Calamity++ seulement », le boss ne pourrait être appelé qu'en Calamity++.

| Boss | Sans page | A | B |
|---|---|---|---|
| The Cauldron (22/12, boss fait ; A appliquée en attendant) | The Melt (biome), Burning Brand (invocation), Molten Matter, Molten Bar, Melt Blob, Molten Creeper, Meltwyrm, Burner, armes du butin | boss dans les deux modes ; Burning Brand et le reste du butin en Calamity++ seulement (en Full Fandom, le boss n'est pas appelable) | tout l'ensemble (biome, ennemis, objets) inventé dans les deux modes, puisque la page du boss le décrit |
| Mirage Mallah (03/12, boss fait ; A appliquée en attendant) | Canopic Jar (invocation), Accursed Artifact, Forbidden Fragment, Medjed puppets | idem A | Canopic Jar et butin dans les deux modes (la page du boss les décrit assez) |
| Yald'xoroath (04/12, boss fait ; A appliquée en attendant) | Falsehood, False Deity God (Lore), The Lightmare, Slithering Scepter, Abyssal Reaper, Staff Of Trapped Souls, Indignation, Unbelievable Orb (butin ; l'invocation, Nameless Fish of Light, a sa page) | boss sans ce butin | butin inventé en Calamity++ seulement |
| Profusion, the Viral God (03/12, boss fait dans les deux modes) | Supreme Glowing Mushroom (butin 10-22, et récolte des Glowing Mushrooms après lui), Profusion Mask, Profusion Trophy (sprite sur le wiki), Profusion (Lore) | les quatre en Calamity++ seulement | Mask, Trophy et Lore dans les deux modes (objets standard de boss, leur rôle est évident) ; Supreme Glowing Mushroom en Calamity++ (effet à inventer : soin ? ingrédient ?) |
| The Fallen Ascended Master, Xeroc (03/12, boss fait dans les deux modes ; Infinity Orb seul au butin) | Xeroc's Guan Dao (son arme), Primordial Soul (10-25), Ascension, Xeroc's Grand Rock, Boss Bag | butin sans page en Calamity++ seulement (effets à inventer) | Guan Dao (mêlée, lance des Shadowspec Slashes) et sac dans les deux modes ; Primordial Soul, Ascension et Grand Rock en Calamity++ |
| Goozma (04/12, boss fait dans les deux modes ; butin de l'infobox qui a une page : Auric Sludge Remnant, Omega Healing Potion, Red Umbrella) | Sewage Slime Cannon, Contagion Gauntlet, Reformed Slime Staff, Splatterspit Kunai, Vassal's Royal Litter, Super Slime Soaker, Aristocratic Dainty, Dignified Jelly, Treasure Trunk (Goozma), Goozma Trophy, Goozma (Lore), Genesis Auric Soul | butin sans page en Calamity++ seulement (effets à inventer, un par vassal tué en dernier) | armes (une par vassal), sac, trophée et Lore dans les deux modes ; Genesis Auric Soul : voir section 9 |
| The Starborn Moth (04/12, boss fait dans les deux modes ; butin qui a une page fait) | Starborn Moth Trophy (liste *Trophies*, sprite sur le wiki), The Starborn Moth (Lore) | les deux en Calamity++ seulement | trophée et Lore dans les deux modes |
| Empyreon (04/12, mini-boss fait dans les deux modes) | Empyreon Trophy (butin de la page, sprite absent), Rust Slime (« begin to spawn in the Space layer » après Providence, DoG et Empyreon) | trophée en Calamity++ seulement ; pas de Rust Slime | trophée dans les deux modes ; Rust Slime en Calamity++ (slime de l'espace, image de slime teintée rouille) |
| Martian Madness d'après la Moth (04/12, 12 vagues faites dans les deux modes) | 16 ennemis des vagues : Old Shuttle, Arean Scrambler / Engineer / Probe / Gunner / Pyro / Drone / Cannon / Pylon / Chaingunner, Celestial Turret, Shockskater, Cosmic Automaton, Sundial's Nimbus, Celestial Starfury, Celestial Heavenfire (sprites sur le wiki pour quelques-uns ; butin cité : Strange Matter, The Transformer, Essence of Sunlight...) | aucun (chaque vague garde les ennemis qui existent) | tous dans les deux modes, versions renforcées des Martiens de Terraria (Arean = Martiens améliorés, IA de leur modèle ; Celestial = tirs célestes), 1 point chacun |
| Garon (04/12, boss fait dans les deux modes ; butin de l'infobox qui a une page : Garon Scale Fragment, Drew's Fins, Omega Healing Potion, Garon Trophy, Yharim Bar...) | Delicious Worm (invocation : pêché dans le Baron Strait), Garon's Fishnado Staff, The Final Dusk, Gar Breath, Gar Splash Barrage, The Burning Gar, Wrathfin, Gar Rage, Gar Cannon, Gar Fin Barrage (sprites sur le wiki pour certains), Garon's Gift, Crystalized Gar, Forgotten Gar Egg, Garon Mask, Garon (Lore), Treasure Bag (Garon), Fish Drive | Delicious Worm et butin sans page en Calamity++ seulement (appliqué pour le Delicious Worm : en Full Fandom, Garon ne s'invoque pas) | Delicious Worm dans les deux modes (sinon Garon est inaccessible en Full Fandom) |
| The Big Cheese (PNJ, 03/12 ; fait le 04/12 avec A, sans le Culturing ni l'objet Cheese Cutters) | Deep Brie (condition d'arrivée : 5 dans l'inventaire ; « Cheese jeté au fond de l'Abyss »), Cheese Cutters (son arme), Culturing (mini-jeu à la Cookie Clicker), Bacteria Samples, Emmental Alloy, Charcoal Cheddar, Blue Cheese | PNJ dans les deux modes ; Deep Brie (Cheese jeté dans la couche 4 de l'Abyss) et Cheese Cutters en Calamity++ seulement ; boutique : Cheese, Gouda Job (après la Boss Rush), Deep Brie (dans l'Abyss) ; pas de Culturing (en Full Fandom, il n'arrive jamais) | tout dans les deux modes sauf le Culturing et ses trois fromages (à part, plus tard) |

## 11. Butin des infobox de PNJ (08/12)

Ces noms manquaient : `tools/mentioned_missing.py` ne lisait que les liens, les `{{item}}` et les recettes, pas les lignes
de butin des infobox de PNJ (`| Objet|quantité|chance`). Corrigé le 08/12 : 148 noms de plus dans
`reports/mentioned_missing.md`. Tri :

- **The Inventors** : les noms « Egbert » sont du vandalisme des objets Wulfrum. La page *Treasure Bag* donne les vrais
  noms (Wulfrum Grappling Gun, Wulfrum Metal Scrap, Energy Core, Energy Orb, Wulfrum Screwdriver / Blunderbuss /
  Prosthesis / Fusion Array / Shock Cutter, John/Jane Wulfrum Mask/Trophy) : l'infobox de notre page les reprend, et le
  butin donne maintenant une arme parmi les 5 (Screwdriver et Fusion Array manquaient). Reste le **Wulfrum Grappling
  Gun** (100 %, ligne de la page *Hooks* : portée 17,5, vitesse 26, 1 crochet, 10 argent, rareté 2) : objet des deux
  modes (le wiki le décrit), **sprite à dessiner**.
- **Objets de Terraria**, déjà donnés par WikiLoot : Carton of Milk (Green Phantom), Torch God's Favor (Lava Squid).
- **Masques et trophées sans sprite** de boss déjà faits (règle des trophées : faits quand le sprite existe,
  `docs/SPRITES.md`) : Carcinogen, Hydrogen, Ionogen, Oxygen, Pathogen, Phytogen Trophy ; Ceasing Void, Dihydrogen
  Monoxide, Grand Thunder Cnidrion, Magnificent Lightning Avian, Sigmund Mask et Trophy.
- **PNJ pas encore dans le mod** (attendent leur PNJ ; voir aussi la section 10) : butin de The Cauldron, Monstro,
  Amazon / Amazon Prime (écartés le 03/12), Wulfrum Megamechwyrm, Nihil, Sodis, Olistene, Cyrogen, Dron, Abyssal Jewel,
  Poobis Prime, The True Jewel, The Wall of Gifts, The Scrapyard Ensemble, Disassembly Drone...
- **Erreurs de la page** : « A » (Serial Designation N), « Wing Ding Gaster » (le Mysterious Manager « lâche » 6 fois
  son propre nom), « Sloome PaintIng » (vendu par Sloome, pas lâché), « Treasure Bag(Abyssal Jewel) » (espace manquant).

Objets lâchés par des PNJ **déjà dans le mod**, sans page (règle du 03/12 : page + objet en Calamity++ seulement ; aucun
n'a de sprite sur le wiki, tous ✘) :

| Objet | Lâché par | A | B |
|---|---|---|---|
| A Lamp | Sigmund (une arme parmi 4, avec Steel Kunai) | arme magique : lampe tenue qui projette un cône de lumière brûlante (Nether, comme son butin) | accessoire : lampe portée qui éclaire autour du joueur et révèle les ennemis invisibles |
| Better Sea Prism | Dihydrogen Monoxide (4-8 / 5-9) | matériau : vaut une Sea Prism dans toutes ses recettes (groupe « Any Sea Prism ») | bloc de lumière posable, deux fois plus lumineux que la Sea Prism, qui donne l'effet de Sea Prism aux PNJ proches |
| Surf Clam but Better | Dihydrogen Monoxide (100 %) | poisson de quête amélioré : rendu à l'Angler, il compte pour 3 quêtes | consommable : 2 min de respiration sous l'eau et de nage rapide |
| Soul of Dihydrogen Monoxide | Dihydrogen Monoxide (100 % ; « doit être vendue à l'Archmage », partie secrète de sa quête) | accessoire de la famille des Souls (Soul of Hydrogen...) : l'eau touchée autour du joueur soigne 1 PV/s, et vendue à l'Archmage elle valide la quête | objet de quête seul : sans effet, l'Archmage l'achète cher (5 or) |
| Didgeridoo | Grand Thunder Cnidrion (25 %, une arme parmi 4) | arme magique : souffle une onde sonore qui traverse et repousse | sbire : invoque un petit Cnidrion qui suit le joueur et frappe en rythme |
| Storm-Cnidriling Staff | Grand Thunder Cnidrion (25 %) | bâton d'invocation : petit Cnidrion d'orage qui tire des éclairs | bâton magique : appelle un éclair sur le curseur |
| Thunder Talon | Grand Thunder Cnidrion (25 %) | arme de mêlée (griffe) : chaque coup électrocute (Electrified) | lancer (rogue) : griffe qui revient et fait tomber un éclair en frappe furtive |
| Eye of Excavator | Armored Digger (une arme parmi 3) | bâton d'invocation : œil mécanique qui fore vers les ennemis | arme magique : rayon de forage continu |
| Reloadable Rapid-Fire Shooter | Armored Digger | arme à distance : rafale rapide, à recharger tous les 30 tirs | idem A sans rechargement, plus lente |
| Energized Scrap Spikes | Armored Digger | lancer (rogue) : pointes de ferraille électrifiées qui restent au sol (piège) | arme de mêlée : gantelet à pointes, coups électrifiés |
| Exo Dogtooth | Blockhound (12,5 %) | accessoire : morsure, les coups critiques infligent Bleeding | matériau : 3 Exo Dogtooth + Bone → sifflet qui invoque un petit Blockhound familier |
| Onyx Shiv | Onyx Kinsman (50 % / 100 %) | dague (rogue) qui traverse 2 ennemis, frappe furtive : éclats d'onyx | épée courte (Shortstrike) qui baisse la défense de la cible |
| Squidbeak Shotgun | Depressed Cephalopod (12 %) | fusil à pompe qui tire de l'encre (Confused, aveugle les ennemis) | fusil à pompe : salve de 5 balles et une flaque d'encre qui ralentit |

## 12. Récompenses du Taming (page *Taming*)

Déplacées ici le 09/12 depuis `docs/decisions.md` (section Taming, proposées le 31/10). Règle **[validé 31/10]** : même
objet dans les deux modes, souvenir sans effet en Full Fandom (infobulle « A keepsake... »), vrai effet en Calamity++.
Aucun sprite sur le wiki (✘, `docs/SPRITES.md`). Wulfrum Hardhat et Wulfrum Lenses ont une page (effets décrits, dans les
deux modes) et viennent avec leurs boss. A = proposition du 31/10, B = proposition suivante. Les récompenses faites
(Fate, Bloated Gel, Motherbrain) sont passées en section 0, « Déjà fait » (10/12).

| Récompense | Boss | A | B |
|---|---|---|---|
| Hydrated Pendant | Desert Scourge | accessoire : souffle ×2 ; immunité à On Fire! et aux tempêtes de sable ; +10 % de vitesse dans le désert | accessoire : toujours Wet (immunité au feu) ; +1 PV/s dans l'eau ; les attaques mouillent (Wet) |
| Dizzy Lens | Eye of Cthulhu | accessoire : les ennemis qui vous touchent sont Confused 3 s ; +3 % de critique | accessoire : tourner autour d'un ennemi (rester près de lui en bougeant) monte le critique jusqu'à +10 % |
| Blessed Fungus | Crabulon | accessoire : +1 PV/s (+2 dans le biome champignon) | accessoire : les potions de soin rendent 15 % de plus et font pousser un champignon qui soigne 10 PV |
| Worm Platter | Eater of Worlds | nourriture qui ne se consomme pas : Exquisitely Stuffed 30 min, recharge 30 min | nourriture : chaque aliment mangé ensuite allonge le buff au lieu de le remplacer (3 fois au plus) |
| En Passant | Brain of Cthulhu | accessoire : esquive un coup toutes les 20 s par un pas de côté | accessoire : riposte, +10 % de dégâts contre un ennemi qui vous a touché dans les 5 dernières secondes |
| Blighted Tome | The Hive Mind | arme magique : nuages de Shade (zone, Brain Rot), ~18 dégâts | accessoire : +5 % de dégâts magiques, les sorts ont 10 % de chances d'infliger Brain Rot |
| Ball of Worms | The Perforators | familier : un petit Estranged Son suit le joueur | arme d'invocation : un Estranged Son sbire qui creuse vers les ennemis |
| Skeletron's Fist | Skeletron | arme de mêlée : gant qui lance une main osseuse qui revient | accessoire : +12 % de vitesse de mêlée et de recul ; vrai corps-à-corps +10 % de dégâts |
| Melting Ice Cube | Cryogen | accessoire : immunité à Chilled, Frozen et Frostburn ; les attaques infligent Frostburn | accessoire : aura de froid qui ralentit de 15 % les ennemis proches ; +10 % de vitesse dans la chaleur (enfer, Crag) |
| Frozen Heater | Pyrogen | accessoire : immunité à On Fire!, Burning et 2 s de lave ; les attaques infligent Brimstone Flames | accessoire : +2 PV/s dans la neige et immunité à Chilled ; dégâts de lave divisés par 2 |
| Shiny Lipstick | The Destroyer | accessoire : aura, les ennemis à moins de 15 blocs font 10 % de dégâts en moins | accessoire : les dashs rendent invincible 0,5 s de plus ; les ennemis traversés sont Lovestruck |
| Worship 101 | Lunatic Cultist | accessoire : +1 sbire et +10 % de dégâts d'invocation | accessoire : +1 tourelle et les sbires attaquent 15 % plus vite |

## 13. Pages marquées « old content » (bandeau {{historical content}}, 09/12)

141 pages du Fandom portent le bandeau. Classées avec l'historique du code de Calamity (`data/old_tooltips.json`,
`data/old_strings.json`, depuis 2018-12) et, pour les pages introuvables dans le code, la date de création de la page sur
le Fandom (API) : les pages créées à partir d'avril 2023 (après le départ de la communauté vers wiki.gg) sont inventées,
même avec le bandeau. **[validé 09/12]** Une page inventée marquée « old content » se fait quand même, comme le reste
du contenu inventé (exemple de l'utilisateur : Abyssal Jewel). Sans bandeau mais avec la seule navbox `{{Historical}}` en
bas : Astrageldon Slime, Goozmageldon, Holiday Halberd, Malice Mode, Tormented Mind of Malice, Unobtainable features.

- **Vrai contenu retiré avant 2.0.1.005** (objets, trouvés dans le code) : 29 pages — Aeries (2018-12→2021-03); Ancient Crusher (2018-12→2018-12); Armageddon (2018-12→2021-12); Astral Bulwark (2018-12→2019-09); Bloodletting Essence (2018-12→2018-12); Burden Breaker (2018-12→2021-05); Charger Test Item (2020-08→2020-10); Cloaking Gland (2018-12→2018-12); Conclave Crossfire (2018-12→2019-08); Crimsaber (2018-12→2018-12); Daylight (2018-12→2018-12); Defiled Feather (2021-03→2022-01); Demonic Pitchfork (2018-12→2018-12); Determination Breaker (2018-12→2018-12); Ectoblood (2018-12→2018-12); Fetid Essence (2018-12→2018-12); Frigid Bar (2018-12→2018-12); Frostspark Bullet (2018-12→2018-12); Gypsy Powder (2018-12→2018-12); Heart Rapier (2018-12→2019-08); IOU an item (2018-12→2018-12); Iron Heart (2018-12→2020-12); Lead Wizard (2019-06→2021-05); Maneater Bulb (2018-12→2018-12); Moonlight (2018-12→2018-12); Murky Sludge (2018-12→2018-12); Reaver Helmet (2018-12→2019-02); Reaver Mask (2018-12→2019-08); Skullmasher (2019-06→2021-05).
- **Noms trouvés dans le code** (PNJ, debuffs, projectiles, tuiles) : 15 pages — Absolute Rage; Angery Flame; Astrum Deus Probe; Defense damage; Detonating Flame; Dried Seeker; Drunk Princess; Field Generator; Freezing Weather; Heat Exhaustion; Life Seeker; Silva Stun; Siren Clone; Spectral Feather; Stasis Probe.
- **Encore dans Calamity 2.2.2** (bandeau faux ou ancienne version d'un objet qui existe) : 11 pages — Abyssal Diving Gear; Abyssal Diving Suit; Grand Dad; NO U; Resilient Candle; SYNTAX ERROR; Spiteful Candle; THE LORDE; The Old Duke; Vigorous Candle; Weightless Candle.
- **Absentes du code depuis 2018-12, pages créées de 2017 à 2021** (vrai contenu plus ancien, ou mécaniques) : 24 pages — Ancient Feather; Ashen Key; Brimstone Key; Calamity Spawner; Challenges; Crystallite; Devourer Spawn; Diamond Dust; Horror; Ice Tomb; Living Dew Droplet; Mossy Gravel Wall; Particle Accelerator; Perforator Mini; Phantom Turret; Planetoid; Prepare to Die\Cry; Rare item variants; Rusty Lockpick; Stress; Superbosses; Town NPCs; Ungodly Serpent; Wyvern Feather.
- **Inventées** (pages créées en 2023, absentes du code) : 63 pages — Abyssal Jelly; Abyssal Jewel; Allies; Anahita's Soul; Apocalyptic Jewel; Arid Temple; Brain of the Legendary; Brimstone Elemental (Town NPC); Brimstone Elemental Soul Container; Brimstone Elemental's Soul; Cloud Elemental's Soul; Cloud Outpost; Compressed Void Chunk; Crazed Mechanic; Cryoglass Brick; Cutscenes; Darksand; Dead Star's Laser Rifle; Deadlock; Deathwish; Dialogues; Elemental Souls; Envoidment; Esserfish; Esseric Slime; Flashing Light Essence; Flight Curse; Holy Purge; Jewel Core; Laceline; Lacoplasm; Lost Shrine; Nightmare Mode; Omnislime; Portative Forging Station; Profaned Domain; Profaned Whiplash; Protective Shield; Providence's Soul; Reinforced Acidplate; Reinforced Acidplate Wall; Reinforced Freezeplate Wall; Reinforced Noctiplate; Reinforced Noctiplate Wall; Reinforced Redplate Wall; Royal Palace; Sand Elemental's Soul; Sealed One; Seasons; Shattered Court; Sigil of the Nightmare; Skylac Crystal; Skyline Tooth; Soul Container; Stratostone; The True Jewel; Ultimate Soul; Void Artifact; Void Man; Voidant Substance; Voidwave Ink; Weaver Lac; Xemilumeniscent Staff.

**Astrageldon Slime** : ce n'est pas un boss retiré, c'est l'**ancien nom d'Astrum Aureus** (commit « RIP Astrageldon »
du 17/10/2019 : `NPCs/Astrageldon/Astrageldon.cs` → `AstrumAureus.cs`, même boss). Le vieux code est donc celui
d'Astrum Aureus, qui existe toujours. La page décrit autre chose (deux phases, Nova Slimes, Metanova Ore, Astral
Communicator, Interstellar Corruption) : c'est l'Astrageldon du mod Catalyst (sans dépôt public, et pas de code d'autres
mods de toute façon). **[validé 09/12]** On le fait ; **[choix]** comme un boss inventé, écrit d'après la page, puisqu'il n'y a rien à
porter (à confirmer).
