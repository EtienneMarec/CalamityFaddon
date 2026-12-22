# Sprites à faire ou à revoir

Quand un contenu n'a pas de sprite sur le wiki, ou que l'image est inutilisable (photo, mauvais format), on le note
ici et l'utilisateur essaie de le faire. **Déposer le PNG dans `wiki_sprites_custom/` sous le titre exact de la page**
(ex. `wiki_sprites_custom/Mars Bars.png`), puis cocher : les outils le prennent en priorité sur l'image du wiki.
Format Terraria : pixel art en blocs de 2×2 pixels, fond transparent ; animation = images empilées verticalement.

## Tailles attendues

Tailles en pixels réels du fichier (un « pixel » du dessin = un bloc de 2×2). Pour les planches, on dessine **tourné
vers la droite** (le jeu retourne l'image) ; le plus simple est de décalquer une texture de Terraria du même type.

**Tailles fixes**

| Élément | Taille du fichier | Détail |
|---|---|---|
| Icône de buff / debuff | **32 × 32** | une seule image |
| Casque, masque porté (`_Head`) | **40 × 1120** | 20 images de 40 × 56 l'une sous l'autre (poses du corps) |
| Plastron porté (`_Body`) | **360 × 224** | 9 colonnes × 4 lignes d'images de 40 × 56 (torse, bras, épaules) |
| Jambières portées (`_Legs`) | **40 × 1120** | 20 images de 40 × 56 |
| Accessoire porté (`_Back`, `_Front`, `_Neck`, `_Face`, `_Waist`, `_Shoes`, `_HandsOn`, `_HandsOff`, `_Shield`) | **40 × 1120** | 20 images de 40 × 56 : 0 debout, 1-4 utilisation, 5 saut, 6-19 marche |
| Bloc (tuile qui se raccorde) | **288 × 270** | planche de raccords : 16 × 15 cases de 16 × 16, séparées de 2 px |
| Mur | **468 × 180** | planche de raccords : 13 × 5 cases de 32 × 32, séparées de 4 px |
| Objet posé (meuble) | **18 px par case** | chaque case de 16 × 16 + 2 px d'écart ; ex. 2 × 3 cases = 36 × 54 par style |
| Bannière posée | **18 × 54** | 1 × 3 cases (image visible 16 × 48) |
| Trophée posé | **54 × 54** | 3 × 3 cases |
| Boîte à musique posée | **36 × 36** par image | 2 × 2 cases |

**Tailles libres, avec un ordre de grandeur**

| Élément | Habituel | Détail |
|---|---|---|
| Objet (inventaire et en main) | 20 à 40 px de côté (accessoires ~28 × 28, matériaux ~22 × 22, épées 40 à 60, fusils ~50 × 24) | au-delà de ~32 px, l'inventaire le réduit pour qu'il tienne dans la case |
| Trophée, masque, bannière (objet) | ~32 × 32, ~24 × 24, ~12 × 28 | |
| Icône de carte d'un boss (`_Head_Boss`) | ~26 à 32 px de côté | une seule image |
| Tête de PNJ de ville (`_Head`, carte et logement) | ~26 × 26 | une seule image |
| Ailes portées (`_Wings`) | ~ 80 × 60 par image | 4 images l'une sous l'autre (battement) |
| Ballon porté (`_Balloon`) | ~ 20 × 30 | une seule image, au-dessus du joueur |
| Ennemi, boss, projectile | selon le dessin | animation : images de même taille l'une sous l'autre |

Trois listes : **1. inexistants** (rien sur le wiki : provisoire de Claude ou rien du tout), **2. repris ailleurs**
(on affiche la texture d'autre chose), **3. améliorables** (le sprite du wiki est utilisé mais il manque quelque chose).
Mise à jour : 31/10.

## 1. Inexistants

### En jeu avec un provisoire (priorité)

- [ ] **Masques et trophées de boss** (21/12, `tools/gen_trophies.py`, `PLACEHOLDERS`) — provisoire : icône de carte du
      boss, posée sur une plaque de bois pour les trophées. Masques : Cumulomenace, Dihydrogen Monoxide, Garon, Grand
      Thunder Cnidrion, Pandora, Profusion, Sigmund ; trophées : Carcinogen, Cumulomenace, Dihydrogen, Empyreon, Grand
      Thunder Cnidrion, Hydrogen, Ionogen, Olistene, Oxygen, Pathogen, Phytogen, Sigmund. Taille : icône 32 × 32 (masque
      porté : planche de tête de 40 × 56 × 20 cases, générée).
- [ ] **Deteriorating Lens** (accessoire de l'Acidsighter, 21/12) — provisoire : la Lens de Terraria
      (`Content/Items/Accessories/DeterioratingLens.cs`, propriété `Texture`). Le Fandom n'a pas d'image.
- [ ] **Olistene : projectiles et sbires** (14/12) — provisoires de Claude (`Content/NPCs/Olistene/`, `tools/gen_olistene_assets.py`) :
      Light Bolt, mine, Incandescent Light Spear et ses lances, Light Spear, coup d'épée, Lightning Orb, Light Sphere,
      Light Portal, Light Pod (2 images), Light Floater, Light Cluster. Le boss, sa tête de carte et l'autel viennent du wiki.
- [ ] **Dragon's Aerie Gateway** (portail de la Dragon's Aerie, 14/12) — provisoire de Claude (`Assets/DragonsAerie/`,
      `tools/gen_aerie_assets.py` : arche d'or et flammes). Attendu : tuile 4 × 6 cases (planche 72 × 108, cases de 16 px
      séparées de 2 px) et icône 32 × 32. Fichier : `wiki_sprites_custom/Dragon's Aerie Gateway.png`
- [x] **Holographic Chessboard** (Taming du Brain of Cthulhu et de XP-00 Hypnos) — sprite de l'utilisateur (14/12,
      32×32, échiquier vert) dans `Content/Items/Taming/HolographicChessboard.png` et `wiki_sprites_custom/` ; le grand
      échiquier de la partie reprend ses couleurs.
- [x] **Pièces d'échecs du Holographic Chessboard** — slimes de l'utilisateur (14/12), bleus (`_B`, les « blancs ») et
      roses (`_P`, les « noirs »), un fichier par pièce dans `Assets/Chess/<Pièce>_B|P.png` (28-32 × 30-36).
- [ ] **The Food Chain (fouet en action)** — planche provisoire de Claude (`Content/Projectiles/Summon/TheFoodChainProj.png`,
      10 × 92 : manche 26 px, 3 maillons de 16 px, pointe 18 px, format de l'ExampleWhip). Attendu : même format,
      chaîne d'anneaux de calamar comme l'icône du wiki. Fichier : `wiki_sprites_custom/The Food Chain (whip).png`
- [ ] **Mars Bars** (matériau) — le wiki n'a qu'une photo de 360×280, réduite automatiquement en 90×70. Attendu :
      sprite de matériau ~24×24 à 32×32. Fichier : `wiki_sprites_custom/Mars Bars.png`
- [ ] **Bellwings (portées)** — pas d'image « (equipped) » sur le wiki : invisibles une fois portées. Attendu : planche
      verticale de 4 images (battement), comme les ailes de Terraria. Fichier : `wiki_sprites_custom/Bellwings (equipped).png`

- [ ] **Pièces du Q.C.S.T.T.** (12/12, Caelus) — provisoires 24×24 de Claude (`tools/gen_caelus_assets.py`, couleurs du
      Q.C.S.T.T.) : Mana Screen Unit, Q.C.S.T.T. Cooling Unit, Q.C.S.T.T. Mana Data Reclaimer, Q.C.S.T.T. Mana Supply
      Reclaimer, Q.C.S.T.T. Power Supply, Q.C.S.T.T. Processor Reclaimer. Attendu : matériaux ~24×24, pièces de machine
      sombres à reflets violets. Fichiers : `wiki_sprites_custom/<titre>.png`, puis `python tools/gen_caelus_assets.py`

### Projectiles sans image sur le wiki (en poussière pour l'instant)

Rendus avec des particules : jouables tels quels, mais un sprite serait plus lisible.

- [ ] **Boule du War Staff** (« Gray Energy », poussière grise) — `wiki_sprites_custom/War Staff (projectile).png`, ~16×16
- [ ] **Orbes de la Frost Blade et de la Flare Blade** (poussière bleue / orange) — ~14×14 chacune
- [ ] **Éclairs de la famille Catastrophe** (Claymore, Clayscore, Clayspore, Claycore : rouge, bleu, jaune) — comme le vieux
      code de Calamity, en poussière ; ~20×20 par couleur
- [ ] **Décharges galactiques de la Devastation** (3 couleurs, poussière)

### Récompenses du Taming (pas de page ni d'image sur le wiki)

Même objet dans les deux modes (sans effet en Full Fandom). Propositions de noms et d'effets : `docs/decisions.md`,
section Taming. Fichiers : `wiki_sprites_custom/<Nom>.png`.

- [ ] Les 15 nommées par la page : ~~Bloated Gel~~ (fait), **Hydrated Pendant** (Desert Scourge), **Dizzy Lens**
      (Eye of Cthulhu), **Blessed Fungus** (Crabulon), **Worm Platter** (Eater of Worlds, nourriture), **En Passant**
      (Brain of Cthulhu), **Blighted Tome** (Hive Mind), **Ball of Worms** (Perforators ; le familier peut reprendre
      l'Estranged Son), ~~Motherbrain~~ (fait), **Skeletron's Fist** (Skeletron), ~~Fate~~ (fait),
      **Melting Ice Cube** (Cryogen), **Frozen Heater** (Pyrogen, boss inventé), **Shiny Lipstick** (Destroyer),
      **Worship 101** (Lunatic Cultist)
- [x] **Fate** (Wall of Flesh) — sprite de l'utilisateur (13/12, 40×40, ankh) dans `Content/Items/Taming/Fate.png` et
      `wiki_sprites_custom/Fate.png`.
- [x] **Bloated Gel** (King Slime) — sprite de l'utilisateur (13/12, 38×36) dans `Content/Items/Taming/BloatedGel.png`
      et `wiki_sprites_custom/Bloated Gel.png` ; pas de rendu porté (choix de l'utilisateur).
- [x] **Motherbrain** (Queen Bee) — sprite de l'utilisateur (13/12, 40×40, télécommande) dans
      `Content/Items/Taming/Motherbrain.png` et `wiki_sprites_custom/Motherbrain.png`.
- [ ] **Abeille du Motherbrain** — l'abeille pilotée reprend la Giant Bee de Terraria ; une abeille à elle serait mieux
      (4 images d'animation l'une sous l'autre, ~30×30 chacune).
- [ ] Les ~33 boss dont la case est vide sur la page : objet à choisir d'abord (propositions dans `docs/decisions.md`)
- [ ] **Wulfrum Hardhat** et **Wulfrum Lenses** (casques ; ont une page mais pas d'image ; viendront avec leurs boss inventés)

- [ ] **Mirage Mallah** (03/12) — provisoires de Claude dans `Content/NPCs/MirageMallah/` : vraie forme sous le masque
      (phase 2 : tête du sprite du wiki repeinte en ombre violette aux yeux rouges, 2e image de `MirageMallah.png`),
      Medjed (`MirageMallahMedjed.png`, 26×40), criquet d'ombre (`MirageMallahLocust.png`, 2 images de 22×14), palmier des
      débris (`MallahPalm.png`), bloc de grès (`MallahSandstone.png`), rune (`MallahRune.png`). Le corps et les mains viennent
      de l'image du wiki (mains découpées). Fichiers : `wiki_sprites_custom/Mirage Mallah (true form).png`, etc.

### Contenu bloqué par un sprite

- (Gel Armor implémentée le 18/11 avec les planches Statigel : voir section 2.)
- [ ] **Wulfrum Grappling Gun** (08/12) : grappin lâché à 100 % par The Inventors (ligne de la page *Hooks*, pas de
  page ni d'image). Il faut l'objet (pistolet-grappin Wulfrum, vert et gris) ; la chaîne et le crochet peuvent reprendre
  le `WulfrumHook` de Calamity (Wulfrum Acrobatics Pack).

## 2. Repris ailleurs (texture d'autre chose)

### Choisis par nous (pas de sprite sur le wiki)

| Contenu | Texture utilisée | Attendu |
|---|---|---|
| Seashatter armor : rendu porté (03/12) | Mollusk armor de Calamity | planches portées (Conch Helmet, Snail Mask, Breastplate, Leggings) |
| Prototype armor : rendu porté (03/12) | Hydrothermic armor de Calamity (une tête par casque) | planches portées des 6 pièces (l'aperçu « Prototype Armor.png » du wiki montre l'allure) |
| Armures du wiki : rendu porté (lot AN) | Twisted Netherite = Fearmonger, Elderstone = Marnite Architect, Frozen = Daedalus, Archangel = Aerospec, Catarachedrae = Bloodflare | planches portées (tête, corps, jambes) de chaque ensemble : `wiki_sprites_custom/<Pièce> (equipped).png` |
| Armures du wiki : rendu porté (30/11) | Corpulent = Bloodflare, Banana Clown = Prismatic, Grarble = Marnite Architect, Entropic = Demonshade, Animatronic = Lunic Corps, Abyssal = Fathom Swarmer, Hadopelagic = Omega Blue | planches portées (tête, corps, jambes) de chaque ensemble : `wiki_sprites_custom/<Pièce> (equipped).png` |
| Cyber Armor (03/12) : rendu porté | Wulfrum (icônes du wiki) | planches portées (tête, corps, jambes) : `wiki_sprites_custom/Cyber <Pièce> (equipped).png` |
| Winter Soldier armor (03/12) : aucune image sur le wiki | icônes et rendu porté de la Snow Ruffian | icônes des 3 pièces + planches portées : `wiki_sprites_custom/Winter Soldier's <Pièce>.png` et `(equipped).png` |
| Elderstone : œil de Xeroc (sbire) | Demon Eye de Terraria teinté violet (le wiki n'a qu'une illustration de 658×879) | œil ~30×30, 2 images : `wiki_sprites_custom/Xeroc Eye's Clone.png` |
| Bad Apple : buff d'Utsuho Reiuji | icône du buff du Plague Emperor (pas d'icône d'Utsuho sur le wiki) | icône 32×32 : `wiki_sprites_custom/Utsuho Reiuji (buff).png` |
| Hornet Round armor : rendu porté | armure Auric Tesla de Calamity (le wiki n'a que les icônes) | `wiki_sprites_custom/Hornet Round Helm (head).png`, `... Mantleplate (body).png`, `... Leggings (legs).png` |
| Shadowspectre Tracers : ailes | planche d'ailes des Seraph Tracers de Calamity | `wiki_sprites_custom/Shadowspectre Tracers (wings).png` (format des ailes de Terraria) |
| The Insacred Texts : portail | portail démoniaque de Calamity (`DemonPortal`), teinté rouge et aplati | grand portail rouge vu de côté, ~96×32 |
| The Insacred Texts : bras | main du Sepulcher de Supreme Calamitas, teintée et étirée | bras qui sort du portail, ~26×80 (étiré en jeu) |
| Elemental Claymore : Eon Beams | rayon de la Terra Blade vanilla, teinté en 4 couleurs | rayon d'épée en 4 couleurs (rose, vert, bleu, orange) |
| Elemental Claymore : orbes | Eon Bolts de Calamity | à garder (même effet sur la page) |
| The Princess : flammes | flammes du Prince de Calamity (`PrinceFlameLarge/Small`) | à garder ou à refaire en version « sainte » |
| Microxodonta : nuées | ennemi Microbial Cluster de Calamity | à garder (la page parle de Microbial Clusters) |
| Wulfrum Hardhat : rendu porté | chapeau découpé dans l'image « Equipped » du wiki, recopié sur les 20 images | planche Head à 20 images : `wiki_sprites_custom/Wulfrum Hardhat (head).png` |
| Wulfrum Lenses : rendu porté | icône réduite posée sur les yeux | planche Head à 20 images (lunettes Wulfrum) |
| Wulfrum Mining Helmet : rendu porté | casque découpé dans l'image « Equipped » du wiki | planche Head à 20 images |
| Gel armor : rendu porté (7 pièces) | planches Statigel de Calamity (Helm = mêlée, Headgear = distance, Cap = magie, Hood = invocation, Mask = spy) | planches Head / Body / Legs plus pâles (gel non purifié) : `wiki_sprites_custom/Gel <pièce> (head\|body\|legs).png` |
| Plague Balloon : abeilles | abeille vanilla | abeille de la peste (verte) ~10×10 |
| Blow Pipe : dards | dard vanilla | dard de peste |
| Microcell Cut : étoiles | Hallow Star vanilla | à garder (c'est l'image de la page) |
| Glacial Crusher : icebergs | Ice Bomb de Cryogen | iceberg ~30×30 |
| Profaned Energy Turret | ennemi Impious Immolator de Calamity | tourelle profanée |
| Outils de debug (mannequin, fiole, cadran, épée) | sprites vanilla | rien à faire |

| Canopic Jar, Accursed Artifact (03/12, Calamity++) | Clay Pot teinté d'or, Forbidden Fragment teintée de violet | objets ~24×28 : `wiki_sprites_custom/Canopic Jar.png`, `Accursed Artifact.png` |
| Butin de The Cauldron (22/12, Calamity++) : Burning Brand, Molten Matter / Bar / Ore, Perfect Light, Scorching Dagger, Steamthrower, Hellrain / Magmadrop / Melt Staff, Hot Ball, Cauldron's Contents, Kevlar Glove, Scorched Worm Tooth, Burnt Eyeball | images de Terraria teintées | objets ~24×28 à 48×48 : `wiki_sprites_custom/<Nom>.png` |
| Meltwyrm, Beating Flame, The Cauldron Mask (22/12) | Bone Serpent et Angry Nimbus teintés, icône de carte | ver : tête, corps, queue ; nuage : 3 images ; masque 32×32 |
| Ash's Cloak (03/12) : rendu porté | Empyrean Cloak de Calamity | planche portée (haut du corps) : `wiki_sprites_custom/Ash's Cloak (equipped).png` (l'image du wiki n'est qu'une vue de face) |
### Repris du vieux code de Calamity (portages)

Ces armes retirées de Calamity utilisaient déjà la texture d'autre chose en 2022 ; à refaire seulement si on veut mieux
que l'original : pics de glace de la Bittercold Staff (`IceRain` de Cryogen), ondes de la Hadopelagic Echo (`Eidolic
Wail`), tirs de la Marked Magnum et du Charged Dart Blaster (`LaserProj`), gouttes du Flak Toxicannon (`AcidDrop`), lunes
de la Galileo Gladius (`CrescentMoonProj`), lames de Cosmic Shiv, Galileo Gladius et Spore Knife (icône de l'objet).

## 3. Améliorables

- [ ] **Gaster Blaster** (04/12, Meatmetal Sans) — provisoire : tête de Skeletron du jeu ; os, lasers et rayons dessinés en aplats.
- [ ] **The Fallen Ascended Master, Xeroc** (03/12) — image fixe du wiki (806×321, dessinée à 1/2), Guan Dao comprise :
      pas d'animation. Binding Wisp, Shadowspec Bolt/Meteor/Slash, éclairs, rayons statiques, trou noir : dessinés à la
      lueur (pas de sprite sur le wiki). Angry Spirit : Dungeon Spirit teinté.
- [ ] **Infinity Orb** (03/12) — provisoire : l'œil de Xeroc réduit (pas d'image sur sa page).
- [ ] **Goozma** (04/12) — images fixes du wiki (Pre-Hardmode, Godseeker, Unfulfilled ; vassaux et leurs versions
      Unfulfilled) : pas d'animation. Mines, blobs, boules de lumière, trou noir : cercles teintés ; éclairs et lignes
      d'avertissement dessinés ; étoiles et météores du jeu.
      Servants of Goozma et Goozma Neurons : images fixes du wiki. Lasers et rayon de la mort en aplats ; Chromatic /
      Entropic Shards : éclat de Crystal Storm teinté.
- [ ] **Auric Sludge Remnant** (04/12) — provisoire : la Quark-Gluon Sludge recolorée en or (pas d'image sur la page).
      Remplacer `Content/Items/Materials/AuricSludgeRemnant.png` (20×30 environ).
- [ ] **The Starborn Moth** (04/12) — images fixes du wiki (phase 1 et Final Phase, 496×318) : pas d'animation (ailes,
      oreilles dressées). Celestial Portal / Celestial Spirit : images du wiki. Fae Dust (projectile) : image de l'objet ;
      traits célestes en poussière.
- [ ] **Empyreon** (04/12) — image fixe du wiki (210×94) ; Celestial Energy : image du wiki. Celestial Blast / Flare /
      Bomb / Fire : projectiles de Providence (version de nuit) ; rayons en aplats.
- [ ] **Mechawyrm** (04/12) — image du ver entier découpée (tête, un anneau, queue) ; pas d'image de la bouche ouverte
      (« Mechawyrm mouth.png » est identique). Deimian Fire, Holy Spear, Celestial Beam : images de Calamity / Terraria ;
      God Slayer Fireball en poussière.
- [ ] **Distortion Essence Sphere** (04/12) — image fixe du wiki (162×108). Black Hole : cercle ; lasers teintés ; rayons en aplats.
- [ ] **Goozmarie** (03/12) — image fixe du wiki (66×97) : pas d'animation de marche ni d'assise. Attendu : planche de PNJ de ville (marche, assise).
- [ ] **Blocs posés sans bords** (49 matériaux du wiki qui se posent, plus 24 blocs fabriqués du 20/11 : briques, Flah Bricks,
      Compressed Stone Blocks : 44 blocs, 3 barres, minerais...,
      `Assets/WikiTiles/`) : texture = carré tiré de l'image « (placed) » du wiki, répété sans bords ni jonctions.
      Attendu : planche de tuile Terraria (288×270, format des blocs vanilla) par bloc. Fichiers :
      `wiki_sprites_custom/<Nom> (tile).png`. Liste : Abandoned Bronze Plating, Aeroplate, Angelinite Ore, Apocalyptic
      Ore, Arean Conduit Plating, Arsenic Ore, Ashplate, Bloodplate, Bloodstone Ore, Catastrophe Clay Ore, Chaotic Brick,
      Compressed Mana, Cosmilite Slag, Crystalplate, Curseplate, Debris Ore, Dustplate, Elemental Ore, Endoplate, Esseric
      Ore, Flahium Bar, Flahium Slag, Frozen Hellstone, Fuelplate, Haunted Ore, Ichorplate, Lawplate, Life Ore, Meld Ore,
      Mystplate, Natrisodic Cluster, Omnicidal Sludge Bar, Proviplate, Sallowrack, Shadowspec Ore, Shatterite Ore, Silicon
      Ore, Skylac Sand, Skylac Stone, Smooth Skylac Stone, Stiriatic Ore, Stratostone, Stratus Star Brick, Tenebris,
      Thorium Ore, Verdantium Bar, Verdantium Ore, Victide Ore, Zotplate
- [ ] **Icônes de murs** (14 : Abyss Gravel Wall, Aerialite Brick Wall, Astral Stone Wall, Cosmilite Brick Wall, Eutrophic
      Sand Wall, Navystone Wall, Smooth Abyss Gravel Wall, Smooth Navystone Wall, Smooth Voidstone Wall, Statigel Wall,
      Sulphurous Sand Wall, Unsafe Eutrophic Sand Wall, Unsafe Navystone Wall, Voidstone Wall) — le wiki montre le mur
      posé, pas l'objet : ils gardent l'icône de Calamity. Attendu : icône 32×32.
- [ ] **Illustrations trop grandes** (4 : Adamantite Particle Accelerator 142×85, Cosmic Immaterializer 108×108, Dragon's
      Breath 149×72, The Maelstrom 109×153) — gardent le sprite de Calamity ; une version à taille d'objet ferait le lien.
- [ ] **Animation coupée** (27 objets animés chez Calamity dont le wiki montre un autre dessin fixe : Abyss Bar, Astral
      Bar, Blood Orb, Cosmilite Bar, Phantoplasm, Unholy Essence...) — liste dans `reports/sprites.md`. Une planche
      animée dans le style du wiki leur rendrait l'animation. Fichiers : `wiki_sprites_custom/<Nom>.png` (images empilées).
- [ ] **Aliments** (22 boissons et plats : planche de 3 images refaite automatiquement avec l'image du wiki, qui ne montre
      qu'une pose) — liste dans `reports/sprites.md` ; les poses « tenu » et « posé » sont des copies de l'icône.
- [ ] **Ailes du wiki** (10 paires) : une seule pose sur le wiki (pas de battement) ; une planche de 4 images par paire
      les animerait (`wiki_sprites_custom/<Nom> (equipped).png`, le code est à brancher)
- [x] **Yharim Bar au sol** (fait le 22/10 : détourage de l'image du wiki, réduit en 480×384 par `gen_items.py`)

- [ ] **The General** (PNJ) : le wiki n'a qu'une image fixe ; la feuille de 25 images de `Content/NPCs/TheGeneral/TheGeneral.png`
      est faite de cette image répétée (sans marche ni attaque). Une vraie feuille animée serait la bienvenue.

- [ ] **Light Wraith** (PNJ, 04/12) : idem (image 32×52 répétée ; tête = icône de carte).
- **Masques et trophées des boss du mod** (04/12, `tools/gen_trophies.py`) : planches de tête et tuiles 3 × 3 générées depuis les icônes du wiki (aucune image portée ou posée) ; à redessiner si possible. Sans aucun sprite : Cumulomenace, Dihydrogen (Monoxide), Empyreon, Grand Thunder Cnidrion, Magnificent Lightning Avian, Sigmund.
- [ ] **Profaned Birb** (PNJ, 04/12) : idem (image 41×28 répétée ; tête = icône de carte).
- [ ] **Wet Rat** (PNJ, 04/12) : idem (image 30×18 du wiki répétée ; tête = l'image entière).
- [ ] **The Big Cheese** (PNJ, 04/12) : image fixe du wiki répétée sur 25 images ; arme Cheese Cutters (image de la
      Cutlass) ; **Deep Brie** (image du Cheese teintée de bleu).
- [ ] **Zeratros** (PNJ, 04/12) : même cas que The Turtle et Arc ci-dessous (image fixe répétée sur 25 images ; tête = icône de carte).
- [ ] **Archivist** (PNJ, 22/12) : idem (image 40×50 du wiki répétée ; tête découpée dans l'image ; tortue = Wulfrum Digging
      Turtle de Calamity teintée de bleu).
- [ ] **The Turtle** et **Arc** (PNJ, 03/12) : comme The General, une image fixe du wiki répétée sur 25 images
      (`Content/NPCs/Lot1203Town/`).

- [ ] **Stamina Draught** (potion inventée pour Calamity++, sans page) : pour l'instant l'image de la Featherfall Potion du
      jeu. Une image à elle serait la bienvenue (thème : la plume, « The feather falls... »).

- [ ] **Snowman** (PNJ) : comme The General, une seule image fixe sur le wiki ; feuille de 25 images faite de cette image
      (`Content/NPCs/Snowman/Snowman.png`).

- [ ] **Starborn Princess** (PNJ) : image fixe du wiki, feuille de 25 images faite de cette image.

- [ ] **Deck of Souls** : pas d'icône d'objet sur le wiki ; provisoirement l'image du Phantom Talisman.

- [ ] **Sloome** (PNJ) : image fixe du wiki, feuille de 25 images faite de cette image.

- [ ] **The Inflator's Controller** : pas d'image des bloons sur le wiki ; ballon et dirigeable dessinés en blanc puis
      teintés (`Content/Items/Weapons/Summon/Inflator/BloonSmall.png`, `BloonBlimp.png`). Images bienvenues pour :
      céramique, MOAB, BFB, ZOMG, DDT, BAD (style Bloons).

- [ ] **Wrath of the Machines** : pas d'image des Solver Bioforms (Cyn en petit), des Mini Necrons (Xun'Bakyr en petit), des
      Shadow Remnants et des Arc Snares (particules).

- [ ] **Death Candle** (Calamity++, page écrite pour le mod) : image de la Water Candle du jeu teintée de rouge (objet et
      bougie posée).

## Images du wiki impossibles à récupérer

- [x] `AAMG "Disperse"`, `HPST "Malign"`, `OPFT "Sublimate"` : récupérées (guillemets pleine chasse), armes faites le 11/12.
- [ ] `Moai.jpg` (sans fichier).
      Pas encore utilisées : à faire si on implémente les pages qui les montrent.

## Contenu du wiki sans sprite (82 pages, à faire quand on l'implémentera)

Certaines sont des pages d'objets ou debuffs vanilla (On Fire, Poisoned...) qui ont déjà leur sprite en jeu : rien à faire pour celles-là.

- **Debuff** (15) : Bleeding, Chaos State, Confused, Cursed Inferno, Darkness, Deadlock, Electrified, Frostburn, Ichor (debuff), Oiled, On Fire, Poisoned, Slow, Venom, Webbed
- **Boss** (14) : Artificial Sentience System, AX-P03, Birdest Up, Kulu-Yharon-Ku, Cyrogen, Dihidrogen Monoxide, Fatal Circuit, Goozmageldon, Horseslimes of the Goopocalypse, Mechanical Horde, Necron, Pandora, the Hypnotized Witch, The Scrapyard Ensemble, The Wall of Gifts, Void Hydra, XB-10 HuY
- **?** (7) : Charge, Mud Cannon, Sanity, Spy, Stamina Meter, Stress, Vanilla changes
- **Weapon** (7) : AAMG "Disperse", Bloodinator 1, Deck of Souls, HPST "Malign", OPFT "Sublimate", UserGrahkon/Sandbox, Vehicle-Borne Improvised Explosive Device
- **Block** (6) : Arena Block, Bars, Compressed Stone Blocks, Invincible Titanic Snow, Ores, Pew
- **Furniture** (6) : Banners, Effigies, Portative Forging Station, Pots, Tables (CTotA), Work Benches (CTotA)
- **NPC** (5) : Soul of the Eternal Intellect of Infinite Verboten Knowledge, The Observer, Town NPCs, Town Slimes, Youkai Miko
- **Covering** (4) : Deteriorating Lens (provisoire en jeu, voir plus haut), Level Meters, Music Boxes, Wings
- **Tool** (3) : Fishing Poles, Protective Shield, Sigil of the Nightmare
- **Enemy** (1) : Crazed Mechanic
- **Potion** (2) : Fluorescent Vodka, Sacred Meat
- **Superboss** (2) : Nihil, the Fathomless Seeker, Poobis Prime
- **Wall** (2) : Dungeon Wall Unsafe, Mossy Gravel Wall
- **Aquatic** (1) : Sealed One
- **Armor** (1) : Horseslime armor
- **Challenge** (1) : Future bosses
- **Grab bag** (1) : Crates
- **Miscellaneous** (1) : Draedon's Logs
- **Undead Enemy** (1) : Irate Bones (provisoire en jeu : Armored Skeleton en rouge)
- **basic Enemy** (1) : The Melter (provisoire en jeu : Blood Zombie sombre)

**Provisoires faites par Claude (22/12)** : les six `Blueprint (...)` du Collector (34 × 34, `Content/NPCs/Collector/*Blueprint.png`), à garder ou à refaire.
