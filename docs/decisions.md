# Registre des décisions hors wiki

Tout ce qui, dans le mod, ne vient pas directement d'une page du wiki : choix faits quand le wiki est muet,
incohérent ou irréaliste, et contraintes techniques. **Toute nouvelle décision de ce genre doit être ajoutée ici.**

Marqueurs :
- **[validé]** : tranché ou validé avec l'utilisateur (date) ;
- **[choix]** : le wiki ne dit rien ou se contredit, décision prise par Claude, **à valider** en jeu ;
- **[technique]** : imposé par l'implémentation (tModLoader, Calamity), sans effet de design voulu.

Une page corrigée ou créée l'est directement dans `wiki/` (notre wiki, `docs/WIKI.md`) ; ce registre garde le pourquoi.

---

## 1. Modes de fidélité (`docs/MODES.md`)

- **[validé 21/10]** Un seul mod. Deux modes joueurs : **Full Fandom** et **Calamity++** (défaut). **Minimal** = Calamity++
  sans `Balance/`, option de debug seulement (« ni fidèle ni équilibré »).
- **[validé 21/10]** Réglage dans la config serveur, rechargement obligatoire ; chaque monde mémorise son mode.
- **[choix — écart à confirmer]** « Monde verrouillé » est implémenté comme un **avertissement** à l'entrée (message orange),
  pas comme un blocage : charger un monde dans l'autre mode reste possible. Seul le passage Full Fandom ↔ Calamity++
  avertit (l'équilibrage ne change que des nombres).
- **[validé 21/10]** Référence « abandon du wiki » = **Calamity 2.0.1.005** (commit `3ec8f553ed`, 30/12/2022) : des 29
  objets ajoutés juste avant, 19 ont une page ; des 77 ajoutés par 2.0.2.001, un seul.
- **[validé 21/10]** En Calamity++, on garde ce dont le wiki ne parle pas : recettes et butin du jeu absents du wiki,
  contenu Calamity d'après 2022. Seul Full Fandom les retire.
- **[validé 21/10]** Contenu retiré de Calamity depuis 2.0.1.005 et documenté sur le wiki : porté depuis le vieux code,
  présent dans tous les modes.
- **[choix]** Full Fandom « masque » le contenu récent : plus de recette, de butin, d'apparition naturelle, de vente.
  Un objet masqué déjà dans un inventaire reste utilisable. Une règle de butin n'est retirée que si **tout** ce qu'elle
  donne est masqué.
- **[choix]** Les PNJ masqués créés en combat (sbires de boss) ne sont jamais supprimés : un boss retravaillé peut en
  dépendre.
- **[choix]** Un objet récent n'est pas masqué si le wiki le connaît d'une façon ou d'une autre : page, redirection
  (« Aerospec Hat » → « Aerospec armor ») ou recette du wiki qui le produit (cas des objets de lore).
- **[validé 21/10]** Full Fandom masque aussi le contenu **plus ancien** (déjà là en 2.0.1.005) quand le wiki n'en parle
  **nulle part** : ni page, ni redirection, ni recette, ni simple mention dans le texte d'une page (tous espaces de noms,
  changelogs compris ; les références internes ne sont pas toujours des liens). Cité seulement en texte (ex. Acidwood
  Wall, dans un changelog) → gardé. Noms cherchés : nom actuel, nom de 2.0.1.005, renommages et alias du glossaire.
  Liste : `reports/baseline.md`, section « Antérieurs, cités nulle part ».
- **[technique]** Classes de base abstraites (BaseDye, HeldOnlyItem) ignorées : ce ne sont pas des objets.
- **[validé 21/10]** Calamity 2.2.2 est la version finale (développement arrêté) : cible figée.

## 2. Noms et vocabulaire (`tools/glossary.json`, `Localization/en-US/Mods.CalamityMod.hjson`)

- **[validé 23/10]** **Objets renommés par Calamity depuis 2.0.1.005** (historique git, `tools/calamity_renames.py` :
  170 connus du wiki sous l'ancien nom, dont ~147 avec un nom affiché différent : Essence of Chaos → Essence of Havoc,
  Crimulan Slime God → Crimulan Paladin, sac/masque/trophée de Calamitas, Elemental/Terra X...) : même objet. Il reprend
  le nom de sa page **dans les deux modes** (le nom seul, pas une substitution dans tous les textes : beaucoup de
  nouveaux noms sont des mots courants) et n'est plus masqué en Full Fandom. Un renommage ne compte que si la page du
  wiki est du bon type (objet / PNJ). Un nouveau nom qui a sa propre page est gardé.
  Aussi les changements de **nom affiché** sans changement de classe (24, ex. Calamitas Clone → Calamitas, Cataclysmic
  Construct → Cataclysm, Signus → Signus, Envoy of the Devourer, journaux de Draedon) ; ancien nom lu dans le vieux code
  (un fichier qui déclarait plusieurs objets ne compte pas). **[choix]** Silva Basin → Effulgent Manipulator ajouté à la
  main au glossaire (le vieux code n'avait pas de nom déclaré) : débloque la station des meubles Silva (24 recettes).
  **[technique]** Le nom rendu est le titre de la page (redirections suivies : Fabsol's Vodka → Fluorescent Vodka), sauf
  redirection vers une page de groupe (Treasure Bag (Calamitas) → Treasure Bag : l'ancien nom reste).
- **[technique 26/10]** Corrections des renommages : (1) **chaîne** Caustic Edge → Tainted Blade et True Caustic Edge →
  Caustic Edge : la page « Caustic Edge » appartient à l'autre objet, elle ne protège pas le nouveau nom (avant, les deux
  s'appelaient « Caustic Edge ») ; (2) plusieurs objets envoyés vers **la même page** (les 5 Draedon's Logs, Crimulan /
  Ebonian Slime God vers The Slime God) : page de groupe, chacun garde son ancien nom (avant : tous « Draedon's Logs »,
  « The Slime God ») ; (3) **ancien nom non déclaré** dans le vieux code : c'est le nom de classe découpé que tModLoader
  affichait (« Eutrophic Bathtub », « Big Sightseer Banner » ; avant : « EutrophicBathtub », « Banners ») ; (4) **nom de
  classe repris** par un autre objet (NavystoneWallSafe → NavystoneWall) : pas un changement de nom de la même classe.
- **[technique 04/12]** (5) Ancien nom décrit dans **sa propre section** de la page cible (`| name = Hiveling` ou
  `== Hiveling ==`) : il reste le nom (Glomerling = **Hiveling** ; avant : « Hive (Enemy) », la redirection Hiveling →
  Hive (Enemy) visant la section). Effet de bord voulu : le boss Yharon s'appelle maintenant **Jungle Dragon, Yharon**
  (nom de l'infobox et vrai titre de la page ; avant : « Jungle Dragon Yharon », titre reconstruit sans la virgule depuis
  le nom de fichier du dump ; titre corrigé dans `wiki/index.json`, les données sont maintenant rangées sous
  « Jungle Dragon, Yharon »).
  Même correction (04/12) pour les autres pages de contenu dont une redirection donne le vrai titre : « On Fire! »,
  « Drunk Princess' Drinks », « Trash Can (pet) », « 1.5.0.001 (music) » (rapports seulement, aucune donnée de jeu).
- **[technique 04/12]** Ennemis du wiki générés (`gen_enemies.py`) : nom affiché sans la parenthèse de désambiguïsation
  du titre (« Crown Jewel (enemy) » → **Crown Jewel**, comme dans son infobox) ; le titre reste résolu par
  `glossary.json` → `npcAliases`.
- **[choix 26/10]** Fruits de vie : **Hemagrape** = Blood Orange de 2022 = Sanguine Tangerine de Calamity, **Sambucus
  Fruit** = Elderberry = Tainted Cloudberry (infobulles identiques mot pour mot ; un changelog cite `[[Hemagrape|Blood
  Orange]]`). Renommages ajoutés au glossaire. La page « Elder Berry » (redirection d'Elderberry) décrit un autre objet,
  inventé (un dash).
- **[choix 26/10]** Renommages aussi lus dans les attributs **`[LegacyName]`** de Calamity (la sauvegarde garde l'objet),
  que l'historique git rate quand le fichier a été réécrit. Comme c'est souvent un objet différent (Gehenna → Slagsplitter
  Pauldron, Soul Edge → Void Edge, Holy Wrath Potion → Flask of Holy Flames), seulement quand le nom affiché de 2022
  (déclaré dans le vieux code) est le même au « The » près, et pour les **objets de lore**. Les autres sont listés par
  `python tools/calamity_renames.py` (« non retenus ») ; parmi eux, des renommages probables à trancher : Warbanner of the
  Sun → Warbanner of the Righteous, Urchin Flail → Urchin Mace, et des portages déjà faits dont Calamity a fait un autre
  objet (Gehenna, Aquatic Discharge, Soul Edge, Crimslime Staff : gardés dans les deux modes).
- **[choix 26/10]** **Objets de lore** (`tools/lore_items.py`) : le wiki les connaît par la page de groupe « Lore items »
  (pages « X (Lore) » = redirections) et les boss les lâchent sous ce titre. Nom affiché = celui du tableau, dans les deux
  modes, puis le glossaire (Meatmetal Sans) : The Desert Scourge, Old Duke, Jungle Dragon, Yharon... Quand Calamity a
  réécrit le lore sous un autre nom ([LegacyName]), l'objet reprend le nom de 2022 : The Archmage → Cryogen, Requiem → Moon
  Lord, Prelude → Lunatic Cultist, Azafure → Brimstone Crag, The Abyss → The Ocean, Blood Moon → The Red Moon, Ceaseless
  Void → The Sentinels of the Devourer (le lore commun des trois sentinelles en 2022). ~~Le texte reste celui de
  Calamity.~~ Objets de lore absents du tableau (Signus, Storm Weaver, Empress of Light, Queen Slime, Cynosure) : masqués
  en Full Fandom. ~~Les lignes vandalisées « The Eater of Ireland » / « The Destroyer of Ireland » ne renomment rien.~~
- **[validé 07/12]** Objets de lore, suite (demande du 07/12) : les lignes vandalisées renomment l'objet, comme les
  autres : **The Eater of Ireland** (Eater of Worlds ; ligne sans source, rattachée à la main : `VANDALIZED` de
  `tools/lore_items.py`) et **The Destroyer of Ireland** (rattachée par sa source, The Destroyer). Les recettes et le butin
  qui citent « The Eater of Worlds (Lore) » / « The Destroyer (Lore) » suivent le nouveau nom. **Texte du lore** (affiché
  par Calamity avec Maj) : celui du tableau, dans les deux modes (**[choix]** comme les noms), pour les 45 objets reliés.
  ~~**[choix]** Exceptions : The Eater of Ireland et Awakening, dont le texte du tableau est une chanson (paroles sous droit
  d'auteur, jamais recopiées dans le mod) : ils gardent le texte de Calamity.~~ **[validé 07/12]** L'utilisateur a vidé
  `TEXT_EXCLUDED` (paroles modifiées pour Calamity, « au pire cas on backtrack ») : ces deux objets prennent aussi le
  texte du tableau (47 textes). The Destroyer of Ireland reçoit « Paisley »
  (texte du tableau). **Awakening** est désormais reconnu dans le tableau (ligne sans « (Lore) ») : il n'est plus masqué
  en Full Fandom (il l'était, alors qu'il appelle l'Unstable Calamity).
- **[technique]** Recettes : « Silver/Tungsten Bar » = Silver Bar ou Tungsten Bar (un mot seul reprend la fin du dernier
  nom). Alias ajoutés : Any Quivers / Any Mana Flowers → groupes de Calamity au singulier (le changelog 2.0.0.003 dit que
  le pluriel était une faute), Dirt → Dirt Block, Ancient Cultist Trophy → Lunatic Cultist Trophy (nom de vanilla 1.4).
- **[technique]** Alias de noms du butin et des recettes : le glossaire est aussi appliqué aux noms du wiki (« Treasure Bag
  (Astrum Deus) » → Treasure Bag (Astral Deus), « Rogue Emblem » → Spy Emblem), comme aux textes du jeu.
- **[technique]** Une page d'objet ne se relie qu'à un objet de Calamity, une page de PNJ qu'à un PNJ (Energy Orb,
  Shroomerang, Spectral Feather... étaient reliés à un projectile ou un buff homonyme ; Energy Orb est maintenant un
  matériau généré).
- **[validé 23/10]** Objets **portés** alors que Calamity les avait seulement renommés ou refaits (12 : Night's Gaze =
  Vega, Starfall = Star Shower, Solar Flare = Burning Revelation, Effluvium Bow = Hoarfrost Bow, Energy Staff = Sanctified
  Spark, Amidias' Spark = Ilmeris' Spark, Regenator = Regenerator, Corroslime Staff = Blighted Slime Staff ; refontes :
  Storm Spray = Sandstream Scepter, Seabound Staff = Brittle Star Staff, Shock Grenade = Doomsday Device, Mana Jelly =
  Cleansing Jelly) : **Full Fandom** = notre portage (2022, ce que décrit le wiki), l'objet actuel masqué ;
  **Calamity++** = l'objet actuel sous le nom du wiki, notre portage masqué (`plusHidden` de `WikiData/baseline.json`).
  **[technique]** La recherche par nom (recettes, butin...) passe l'objet masqué dans le mode en cours après son homonyme.
- **[validé 29/10, annule la fusion du 28/10]** Starfall, Seabound Staff et Effluvium Bow avaient été fusionnés le
  28/10 avec Star Shower, Brittle Star Staff et Hoarfrost Bow, présentés à tort comme identiques : Calamity les a refaits
  après 2.0.1.005 (`docs/DIFF_FANDOM.md`). Les portages sont rétablis et suivent la règle commune : **Full Fandom** = notre
  portage (version 2.0.1.005 décrite par le wiki), l'arme actuelle masquée ; **Calamity++** = l'arme actuelle sous le nom
  du wiki, le portage masqué. Tous les portages d'objets renommés sont donc en double : Night's Gaze, Starfall, Seabound
  Staff, Effluvium Bow, Solar Flare, Storm Spray, Shock Grenade, Energy Staff, Regenator, Mana Jelly, Amidias' Spark,
  Corroslime Staff.
- **[validé 30/10]** Seabound Staff : même sbire que le Brittle Star Staff actuel (seul le mode d'attaque a changé
  depuis), gardé tel quel. **[validé 19/11]** (30/10) L'Effluvium Bow tirait la Mist Arrow de Calamity 2.2.2, qui porte la
  refonte (division en brumes) : il tire maintenant la Mist Arrow de 2.0.1.005 (`LegacyMistArrow`, Frostburn 3 s et
  Glacial State 0,5 s de l'infobox). Le Hoarfrost Bow de Calamity++ garde la sienne.
- **[technique]** Les stats d'une page renommée s'appliquent à l'objet actuel ; 9 écarts extrêmes viennent d'objets
  refaits (Taser 998 dégâts au wiki contre 11, Deathhail Staff 328 contre 4100...) : Full Fandom seulement en attendant
  (`reports/stats.md`, à trancher).

- **[choix]** Renommages retenus après lecture de chaque page cible (`reports/renames.md`) : Scoria → Abyss Bar/Ore,
  Astrum Deus → Astral Deus, Brimstone Crags → Brimstone Crag, Pearl Shard → Conquest Fragment, Dark Spark → Cruel Jewel,
  Divine Geode → Divine Bar, Malachite → Garnet, Murasama → Graydron, Marked for Death → Marked, Nightwither → Moon Burnt,
  Grand Scale → Parched Scale, Pristine Fury → Pristine Annihilation, Uelibloom → Tarragon, Draconic Swarmer → Tempest
  Toddler, Sea Remains → Victide Bar, Wulfrum Metal Scrap → Wulfrum Bar.
- **[choix]** Faux renommages écartés (la redirection pointe vers une autre chose ou un regroupement) : Holy Flame →
  Divine Intervention, Hiveling → Hive, Star Swallower, Cosmilite Sconce → Sconce, Rage/Adrenaline Mode → Meter,
  Astral Chest → Biome Chest, Danny Devito → Trash Can, et les pages de regroupement (Beds, Chairs, armures...).
- **[choix]** Renommages trouvés sans redirection (le wiki a une page « nouvelle » qui décrit un objet officiel :
  même infobulle, même usage) : The Etomer → Triboluminescent Etomer, Martian Distress Remote → Martian Distress
  Beacon. Le sac de la Leviathan est connu du wiki sous « Treasure Bag (The Leviathan) » : simple alias (le renommage
  en jeu ne passe pas, le nom finit par une parenthèse).
- **[choix]** (test du 23/10) Meatmetal Sans : la tête, les griffes et les jambes du Ravager de Calamity sont retirées dès
  leur apparition (sans butin) : le wiki n'en parle pas (« he will stand in place ») et, vivantes, elles rendaient le corps
  invulnérable (barre à 210 023 PV). En attendant le vrai combat (feuille de route).
- **[validé 21/10]** Ravager → **Meatmetal Sans** partout (boss, masque, trophée, relique, sac, lore). Un renommage décidé
  passe avant la protection ci-dessous.
- **[choix]** Vocabulaire appliqué à tous les textes de Calamity : rogue → spy, accessory → covering, post-Moon Lord →
  Godseeker Mode (mot entier, casse respectée).
- **[choix]** Un nom officiel qui a encore sa propre page n'est pas modifié : Hide of Astrum Deus, Uelibloom Brick (Wall),
  Realm Ravager. Idiomes gardés : « going rogue » et variantes.
- **[choix]** Les infobulles des objets officiels restent celles de Calamity (avec le vocabulaire ci-dessus), sauf les 55 du
  23/12 en Full Fandom (« Infobulles du wiki sur les objets officiels ») : les infobulles du wiki décrivent souvent un comportement de 2022 que le jeu n'a plus.
- **[choix]** Alias de noms quand le jeu et le wiki diffèrent : Sand → Sand Block, Vertebrae → Vertebra,
  Supreme Witch, Calamitas → Supreme Calamitas, Yharon, Dragon of Rebirth / Resplendent Phoenix → Jungle Dragon, Yharon.
  Sinon, les redirections du wiki servent d'alias.

## 3. Stats (`tools/gen_stats.py`, `tools/stats_decisions.json`)

- **[validé 21/10]** Valeur du wiki identique au code de Calamity 2.0.1.005 → **Full Fandom seulement** (ce n'est que
  l'ancien Calamity : Starfleet 68 → 3170 depuis). 858 valeurs.
- **[validé 21/10]** Valeur propre au wiki → tous les modes.
- **[validé 21/10]** Écarts extrêmes (> x5) propres au wiki, au cas par cas :
  - tous les modes : Desert Scourge (350 000 PV, « impossible avant le Hardmode, dans l'esprit du Fandom »),
    Anti-materiel Rifle, Clockwork Bow, Coral Spout, Halibut Cannon, Soma Prime, Voidragon, Grand Dad, Nanoblack Reaper,
    Shadecrystal Barrage, Venusian Trident, Cannonball Jellyfish, Great Sand Shark, Polterghast, THE LORDE,
    Ceaseless Void (0 de défense : wiki.gg aussi), Rusty Beacon Prototype et Slime Puppet Staff (0 dégât : normal
    d'après leurs pages), Temporal Umbrella (520 mana : atteignable, pas de plafond à 400 dans tModLoader) ;
  - Full Fandom seulement : Relic of Ruin (garder ses dégâts), Stormjaw Staff (0,1 rendrait ses étincelles inutiles),
    Exorcism (`use` 19).
  - Tout nouvel écart extrême reste en Full Fandom seulement et apparaît « à trancher » dans `reports/stats.md`.
- **[choix]** Seules les valeurs nettes sont lues ; les infobox à paliers (« Tier 1 / Tier 2 », « pre-Astrum Aureus »)
  sont ignorées. `{{dv}}` → valeur du mode normal.
- **[choix]** `critical` du wiki = `Item.crit` + 4 (le wiki affiche la chance totale, avec les 4 % de base ; vérifié sur
  27 objets). `use` = `useAnimation` ; `useTime` suit (égal s'il l'était, proportionnel sinon).
- **[choix]** Stats de combat (dégâts, vitesse, recul, critique, mana, vitesse de tir) seulement pour les types Weapon,
  Tool, Ammunition : les accessoires et blocs ne reçoivent que défense, rareté et prix.
- **[choix]** PNJ : vie et dégâts appliqués en **ratio** wiki / code (mode normal), pour garder la montée en difficulté
  de Calamity (Expert, Revengeance, Death) ; défense en valeur absolue.
- **[technique]** Segments de ver et variantes qui reprennent le nom d'un autre PNJ (`GetText("NPCs.XHead.DisplayName")`) :
  même ratio de vie que lui. Sans ça, la tête du Desert Scourge s'aligne sur la vie du segment suivant (5 000 PV sur
  350 000 en jeu, passe 1.6). Concerne aussi Aquatic Scourge, Devourer of Gods, Storm Weaver (Full Fandom), Profaned Energy.
- **[choix 22/12]** Full Fandom : quand la page donne la vie en Expert et en Revengeance (`{{dv}}`), c'est elle qui compte, pas l'échelle de
  Calamity (`fullLife` de `WikiData/stats.json`, `WikiLifeGlobalNPC`). 113 PNJ. Exemples en Revengeance : Yharon 2 080 000 (avant 2 708 160), Great Sand
  Shark 140 000 (191 305), Supreme Calamitas 1 840 000 (2 208 000). Une valeur absente reprend la précédente ; Master = 1,5 fois l'Expert ; les segments
  suivent la tête. Joueurs multiples et réglage de vie des boss de Calamity : gardés. **Calamity++ ne change pas** (à trancher).
- **[technique 22/12]** 22 pages montrent maintenant les deux valeurs (`{{mode}}`) quand la règle « valeurs 2022 » laisse Calamity++ sur celle de
  Calamity (défense de 14 accessoires, The Reaper, Vermillion Angel, Virid Vangar...). Rien ne change en jeu.
- **[technique 22/12]** `tools/check_infoboxes.py` compare les infobox aux vraies valeurs du jeu (exportées par l'auto-test).
  Corrigé grâce à lui :
  - **PV des boss sans dégâts de contact** (Empyreon, Mirage Mallah, The Starborn Moth, Bizhaarim, Hypnos) : Terraria ne met
    pas à l'échelle un PNJ à 0 dégât, ils gardaient leurs PV du mode Normal en Expert et au-delà (`Common/NPCs/DifficultyScaling.cs`).
    Dihydrogen Monoxide avait les PV et le contact de Hydrogen en Normal ; le corps du Yharim Worm suit sa tête.
  - **Ennemis générés** : vie et dégâts de chaque difficulté lus dans le `{{dv}}` (avant : le double du Normal). La dernière
    valeur donnée vaut pour les difficultés suivantes ; Master = 1,5 fois l'Expert **[choix]**.
  - **Prix à trois nombres ou moins** : la première position de `{{value}}` est le platine (`{{value|0|15|00}}` = 15 or, pas
    15 argent) : 30 objets. Outils de `WikiTools.cs` : prix multipliés deux fois par 5.
  - Critiques oubliés (Astral Axe et Hammer, Digital Cheese Spear, Elemental Claymore, Gluelic Blade, Rox, The Archalis,
    H.S Trident, Destinary) ; Large Father : pioche 280.
  - **Classes renommées depuis 2022** : la règle « valeur de 2.0.1.005 → Full Fandom seulement » les manquait (ancien nom de
    classe). Une cinquantaine d'armes (Tome of Fates, Terra Ray, Elemental Lance...) reprennent leurs stats de Calamity 2.2.2 en
    Calamity++ ; les pages le disent avec `{{mode}}`.
  - Pages mal associées (`tools/glossary.json` → `classOf`) : Caustic Edge = Tainted Blade (ses stats allaient à la True Caustic
    Edge), Signus = `Signus` (elles allaient à la Cosmic Lantern).
  - Puissance de pioche et de marteau des outils de Calamity appliquée, et dégâts des accessoires qui frappent (Infected Remote 234,
    Mutated Truffle 1200) ; raretés Quest, Expert et Master (-11 à -13).
- **[choix 22/12]** Coquilles des pages : Frigidemon et Province Pilferer 21 000 PV (« 21,00 »), Frost Imp 13 000 (« 13,00 »).
- **[choix 22/12]** Laissé tel quel : la vitesse des projectiles (souvent répartie entre `extraUpdates` et `shootSpeed`), le prix de la
  Demon Potion (1 or au lieu de 1 platine : elle tombe des slimes), Exo Avalon, Klepticoin et Miracle Coin (maximum du jeu).
- **[technique 23/12]** Écarts expliqués entre fiches et jeu : `tools/infobox_known.json` (raison -> champ:classe), hors du rapport.
  Corrigé dans le même lot :
  - Puissances de pioche, de marteau et de hache propres au Full Fandom : la fusion des deux couches de `WikiStats` les oubliait
    (Gelpick 100, Skyfringe Pickaxe 75, Marnite Obliterator 50 et hache 30). La Spadefish lancée creuse avec la valeur de la page (34).
  - Vie Expert du Chaotic Puffer (11 250) : Terraria ne met pas à l'échelle un PNJ sans dégâts de contact.
  - Aquashard Shotgun : 10 % de critiques au lieu de 16 (le bonus de l'arme était compté deux fois), les deux modes.
  - The WOBbler : hache 300 et marteau 250, comme sur sa page. Spiked Crimson Slime Spawn : stats de la page en Full Fandom.
  - Star Swallower Containment Unit : page reliée à la vraie classe (`AqueousHunterDrone`).
  - `{{dv|300,000||345,000}}` : une valeur vide reprend la précédente (Sepulcher : 300 000 en Expert).
- **[choix 23/12]** Crystyl Crusher 300 et Spadefish 34 de pioche en Full Fandom seulement ; Calamity++ garde 1000 et 50.
- **[technique 23/12]** 60 pages de PNJ donnent la vie de Calamity++ dans chaque difficulté (avant : Normal seulement, ou rien).
- **[choix]** Rareté du wiki : 0-11 vanilla, 12 Turquoise, 13 Pure Green, 14 Cosmic Purple, 15 Burnished Auric,
  16 Hot Pink, 17 Calamity Red ; rareté inventée (« C2 »...) → 0. Prix d'achat = prix de vente du wiki × 5.

## 4. Recettes (`tools/gen_recipes.py`, `Common/WikiData/WikiRecipes.cs`)

- **[choix]** Une recette existante qui diffère du wiki est **modifiée sur place** (ses conditions et effets spéciaux
  de Calamity sont conservés) ; on choisit la recette existante la plus proche (ingrédients ou station en commun).
- **[validé 21/10]** Recettes du jeu absentes du wiki : conservées en Calamity++, désactivées en Full Fandom.
- **[technique]** (24/10) Groupes « Any X » : ceux de la page « Alternative crafting ingredients » que le jeu n'a pas sous ce
  nom sont créés depuis la liste de la page (Any Evil Flesh = Shadow Scale / Tissue Sample, Any Hardmode Evil Component =
  Cursed Flame / Ichor...). Un groupe que le jeu connaît déjà n'est pas touché.
- **[choix]** Rien n'est changé si un ingrédient ou une station du wiki n'existe pas encore en jeu.
- **[choix]** Recettes vandalisées illisibles (« sqrt(-1) » Alloy Bars, « -1 ») : ignorées, le jeu garde la sienne.
- **[choix 07/12]** Faute de frappe du Fandom corrigée dans `wiki/` : la recette des **Archangel Greaves**
  (`Recipes_Ancient Manipulator_register`) écrivait « Profaned Core 1 » sans séparateur ; `gen_recipes.py` l'ignorait
  sans le signaler (recette en jeu : 3 Divine Bar seulement). Maintenant 3 Divine Bar + 1 Profaned Core, comme les
  autres pièces Archangel. Seule ligne de ce genre dans les recettes (vérifié).
- **[choix]** Recette en double sur deux pages du wiki : comptée une fois.
- **[choix]** « A/B » = au choix (groupe de recettes, réutilise un groupe existant s'il contient exactement ces objets).
- **[choix]** Stations : « Iron Anvil » = enclumes fer/plomb, « Mythril Anvil » = enclumes Hardmode, « Alchemy Table only »
  = table d'alchimie, « Placed Bottle » = bouteille posée, « By Hand » = sans station, « Water » = près de l'eau ;
  les autres par le nom de l'objet qui pose la station.
- **[validé 31/10]** **Objets de Terraria** : les recettes du wiki s'appliquent aussi, **dans les deux modes**. Pour celles
  qui cassent la progression ou sont trop pénibles, Calamity++ garde l'ancienne recette en plus, **au cas par cas**
  (`Balance/recipes.json`, avec la raison de chaque objet ; Minimal suit donc le wiki).
  **[choix]** Comment : une recette du wiki **remplace** la recette du jeu qui partage au moins un ingrédient avec elle
  (la plus proche, station comprise : Angel Wings 15 → 25 Soul of Light, potions de l'Alchemy Table en Blood Orb →
  Unholy Core) ; sans ingrédient commun, elle **s'ajoute** (Glass en Astral Clay à côté du Glass en sable, Feral Claws
  en Silk). Les recettes de base de Terraria absentes du wiki ne sont **jamais retirées**, même en Full Fandom : le wiki
  de Calamity ne liste que les recettes qu'il ajoute ou change, pas toutes celles du jeu.
  **[choix]** Exceptions Calamity++ proposées par Claude (47) : les 42 potions dont la recette en Blood Orb (avant le
  Hardmode) devient de l'Unholy Core (Hardmode) ; Starfury et Enchanted Sword (Essence of Law, Hardmode, pour des épées
  d'avant le Hardmode) ; Sandstorm in a Bottle (Desert Feather, Hardmode) ; Cloud in a Bottle (25 Feather, 12 Bottle,
  50 Fallen Star) ; Obsidian Rose (20 seaux de lave). Remplacés sans exception : ailes (25 âmes), forges (+15 Alloy
  Bar), Hallowed Bar (+5 Pixie Dust), Life Crystal, Life Fruit, Magic Mirror, armures Turtle, Lava Charm, Muramasa
  (+22 Alloy Bar), Terra Blade (sans Broken Hero Sword), etc. : liste complète dans `reports/recipes.md`.
- **[choix]** Shimmer : seules les pages « Shimmer » / « Shimmer Transmutation », et seulement si l'objet de départ ou
  d'arrivée vient de Calamity ou de ce mod. « Sanguine Shimmer » est une mécanique inventée, ignorée pour l'instant.

- **[technique]** Avant le 31/10 au soir, les 163 recettes du wiki pour des objets de Terraria étaient seulement comparées
  au jeu (63 recettes que le jeu n'a pas, 42 potions, 58 recettes changées).

- **[choix]** (02/11) Alias de recettes : « Fiery Greatsword » = le Volcano de Terraria (ancien nom ; Night's Edge et
  Hellkite du wiki), « Elemental Bars » = Elemental Bar (Augar of the Elements). Groupe « Any Zapinator » (Gray ou
  Orange Zapinator, recette de la Lazhar) ajouté à notre page « Alternative crafting ingredients ». Laissé : « Crab »
  (Baroclaw, Delicious Meat), un ennemi et non un objet.
- **Ingrédient cité mais pas encore créé** (22/12, `pendingIngredients` de `tools/glossary.json`) **[choix]** provisoire : l'Essential Essence Bar
  marche sans la Green Demon Head tant que l'objet n'existe pas (question ouverte dans `docs/OBJETS_CITES.md`). Sans cela, 28 recettes étaient
  impossibles, dont la Cosmic Anvil et la Draedon's Forge, donc toute la fin du jeu. L'ingrédient revient de lui-même quand l'objet est créé.
- **Ingrédient créé mais que rien ne donne** (22/12, `unsourcedIngredients` de `tools/glossary.json`) **[choix]** provisoire, dans les deux modes :
  son boss n'existe pas encore, il est retiré des recettes des autres objets, ou remplacé. Retirés : Aegisalt, Ferozium et Violium (minerais et
  lingots, Fatal Circuit), Primordial Light Shard (Godseeker, Yharim). Remplacés : Psy Rod → Rod of Discord, Onyx Purge → Nano Purge (les
  ingrédients de Calamity). Sans cela, la Life Alloy, la Shadowspec Bar, le Normality Relocator et l'Aetherflux Cannon étaient infaisables.
  À retirer de la liste quand l'objet a une source ; l'auto-test vérifie qu'aucune recette n'attend un de ces objets.
- **Flaming Ice Bow** **[choix]** (22/12) : sa recette demande « Sharanga », qui n'existe nulle part ; elle marche sans (`pendingIngredients`), donc
  l'Elemental Bow aussi.

## 5. Système d'éléments (`Common/Elements/`, `Balance/elements.json`)

Source : `Elemental System.txt` (17 éléments, une phrase d'effet chacun ; résistant = 50 % des dégâts et immunité à
l'effet, vulnérable = 200 %). Tout le reste est un choix, réglable dans `Common/Elements/Element.cs`.

- **[choix]** Nature des effets : un **debuff** de 2 s par élément (sauf Wind et Bomb, qui agissent au coup). Noms tirés
  des verbes de la page, descriptions écrites par Claude :

  | Élément | Debuff | Effet (pré-HM / HM / après Moon Lord pour les dégâts par seconde) |
  |---|---|---|
  | Cold | Numbed | ralenti 20 %, dégâts de contact -10 % |
  | Fire | Ablaze | 6 / 20 / 60 par s, défense -10 % |
  | Wind | — | recul x1,5 au coup ; à l'atterrissage (31/10), 25 % des dégâts du coup, jusqu'à 50 % selon la vitesse de chute (pas les boss, ni les ennemis sans gravité ou sans recul ; dégâts appliqués par le serveur : en multijoueur, TODO le coup est vu par le client qui frappe) |
  | Water | Waterlogged | 3 / 10 / 30 par s, ralenti 10 % |
  | Poison | Envenomed | 5 / 15 / 45 par s, dégâts de contact -10 % |
  | Acid | Corroded | 3 / 10 / 30 par s, ralenti 10 %, dégâts -10 %, défense -10 % |
  | Radioactive | Radiation Sickness | 8 / 25 / 80 par s, défense -15 %, pas de régénération |
  | Electricity | Shocked | 6 / 20 / 60 par s, ralenti 15 % |
  | Stab | Punctured | 4 / 12 / 40 par s, ralenti 10 % |
  | Slash | Lacerated | 8 / 25 / 80 par s |
  | Smash | Discombobulated | confusion vanilla, défense -15 % |
  | Bomb | — | critiques x2 en dégâts et x1,5 en chance ; +10 % par ennemi déjà touché dans le même tick (max x2) |
  | Magic | Hexed | 4 / 12 / 40 par s, dégâts de contact -10 % |
  | Dark | Incapacitated | 20 % de chances de rater le contact |
  | Holy | Smitten | 10 / 30 / 100 par s |
  | Unholy | Damned | 10 / 30 / 100 par s |
  | Machine | Malfunctioning | dégâts de contact -10 % ; et pour le joueur : +5 % dégâts et critique pendant l'usage |

- **[choix]** Debuffs d'éléments renommés (21/10) pour ne pas porter le nom d'un autre debuff : Chilled → **Numbed**
  (vanilla), Drowning → **Waterlogged** (mécanique vanilla), Irradiated → **Radiation Sickness** (Calamity),
  Cursed → **Damned** (vanilla, et l'effet est tout autre). À valider.
- **[choix]** Effets cumulés plafonnés : ralentissement 50 % (moitié sur les boss), affaiblissement 50 %, défense 50 %,
  ratés 50 %.
- **[choix]** Plusieurs éléments sur une arme : multiplicateurs multipliés (feu vulnérable + poison résistant = neutre),
  bornés entre x0,25 et x4.
- **[validé 21/10]** Full Fandom : tous les effets à chaque coup. Calamity++ : une chance par coup, **25 %** pour les
  dégâts sur la durée, **15 %** pour les contrôles (Cold, Smash, Dark, Machine) — valeurs proposées par Claude, à ajuster
  après les tests.
- **[validé 21/10]** Pas d'icône d'élément au-dessus des ennemis (trop chargé) ; **[choix]** à la place : particules propres
  à l'élément (glace, flammes, eau, poison, acide, vert radioactif, électricité, sang pour Stab/Slash, pierre pour
  Smash, rose pour Magic, ombre pour Dark, or pour Holy, rouge sombre pour Unholy, métal pour Machine) et teinte de
  l'ennemi de 35 % vers la couleur de l'élément (mélangée si plusieurs).
- **[validé 22/10]** Pas de texte en plus quand l'attaque est multipliée (« Vulnerable! »/« Resisted » jugé trop lourd à
  l'écran) : le chiffre de dégâts du coup change de couleur. **[validé 22/10]** jaune (255, 235, 70) = vulnérable, gris =
  résisté (l'orange se confondrait avec la couleur normale des dégâts).
  **[technique]** Le chiffre est retrouvé parmi les textes de combat tout juste créés (même nombre, sur l'ennemi) : rien
  ne change chez les autres joueurs, qui voient la couleur normale.
- **[choix]** Infobulle « Elements: ... » colorée, placée sous la ligne de dégâts.
- **[choix]** Les projectiles héritent des éléments de l'arme (ou du projectile parent).
- **[choix]** Affinités contradictoires (même élément résistant et vulnérable) ignorées ; valeurs hors des 17 éléments
  (« My Heart is Cold », « Better Magic », « Colder ») ignorées.
- **[choix]** Les éléments des armures (« Elements » des Coverings) ne sont pas encore gérés.

- **[choix]** (31/10, phase 2) **Éléments des armures** : les pages d'ensembles (« Aerospec armor »...) ont des champs
  `resistance1..n` / `vulnerable1..n` ; `gen_elements.py` les écrit dans `armors` (WikiData/elements.json) avec le
  préfixe de classe des pièces (« Aerospec », « DesertProwler »...). Le joueur qui porte l'**ensemble complet** (casque,
  plastron et jambières au préfixe de l'ensemble) prend 50 % des dégâts des attaques d'un élément résisté et 200 % d'un
  élément vulnérable (produit borné à 25 %-400 %, comme pour les PNJ). **Élément d'une attaque ennemie** : le wiki n'en
  donne pas ; on prend les éléments auxquels le PNJ résiste (la page « Elemental System » : un ennemi de feu résiste au
  feu), pour son contact et ses projectiles. Mêmes règles dans les deux modes, à valider. 8 ensembles en jeu (Aerospec,
  Desert Prowler, Fearmonger, Snow Ruffian, Statigel, Sulphurous, Victide, Wulfrum) ; 5 sont des armures inventées pas
  encore créées (Banana Clown, Corpulent, Gel, Grarble, Horseslime). Les debuffs élémentaires du joueur ne changent pas.

- **[choix]** (04/12) **Segments des vers** : les pages de vers ont souvent une infobox pour le ver entier puis une par
  segment (« Desert Scourge Head / Body / Tail », « Sea Serpent Body 1 »...) aux affinités différentes ; en jeu tous les
  segments portent le nom du ver, donc ces infobox n'étaient pas appliquées. Maintenant : celle du ver entier d'abord,
  puis celle de chaque segment par-dessus (la plus précise gagne). **[technique]** Segment reconnu à son nom interne
  (…Head, …Body, …BodyAlt, …Body1/2, …Tail) ; sans ces mots (Sea Serpent : SeaSerpent1 à 5), par ordre des noms internes.
- **[choix]** (04/12) Noms de PNJ du wiki retrouvés en jeu (`tools/glossary.json` → `npcAliases`) : Supreme Cataclysm /
  Catastrophe = Cataclysm / Catastrophe ; The Proflamed Guardian, The Guardian Defender, The Guardian Healer = Guardian
  Commander / Defender / Healer ; « Profaned Guardian » (invocations de Providence) = Providence Offense / Defender / Healer.
  Pas d'équivalent : The Guardian Archer (gardien « en bois » inventé), Necroghast et Necroplasm (phases 2 et 3 de
  Polterghast : un seul PNJ en jeu, affinités par phase non gérées), Hiveling, Plague Seeker, Plague Bee, Glacier.
- (04/12) Gods' Paranoia renommé **God's Paranoia** (titre de la page ; `glossary.json` → `renames`) : son nom ne
  correspondait pas, ses éléments du wiki (Magic, Cold, Stab) n'étaient pas appliqués.

## 5 bis. Proficiency (`tools/gen_proficiency.py`, `Common/Proficiency/`, pages Proficiency et Level Meters)

- **[choix]** (31/10, phase 2) Mécanique retirée de Calamity le 18/09/2022 (avant 2.0.1.005), décrite par le wiki :
  rétablie d'après la **page** et non l'ancien code. Tableau des 30 niveaux (seuils jusqu'à 50 000, bonus non cumulés)
  en données (`WikiData/proficiency.json`) ; l'ancien code plafonnait à 12 500 (15 niveaux) et bridait avant le
  Hardmode et avant le Moon Lord : la page n'en parle pas, pas de bride. Gain de 1 par coup de plus de 5 dégâts (ou sur
  un boss), pas sur les ennemis de statue ni les mannequins ; recharge commune de 2 s, moitié avec la Level Meter de la
  classe, qui donne aussi 10 % de chances de double gain si la valeur n'est pas un multiple de 100 ; valeur max 500 000.
  Spy = rogue. Bonus : dégâts et critique de la classe ; mêlée : vitesse ; distance : chance de ne pas consommer la
  munition ; magie : coût de mana réduit ; invocation : recul des sbires (+X) et emplacements (pas de critique, la page
  ne le liste pas pour l'invocation) ; spy : vitesse des projectiles. Montée de niveau : message (textes de l'ancien
  Calamity) et feu d'artifice. Gardée par personnage. Mêmes règles dans les deux modes, à valider.
- **[choix]** **Level Meters** (5, sprites de 2022) : vendues 5 or par le Goblin Tinkerer (« buy »), infobulle avec le
  niveau, la valeur, le prochain seuil et les bonus.

## 5 ter. Discrétion Spy et Rage/Adrenaline (`Common/Spy/`, `Content/Items/PermanentBoosters/`)

- **[validé 31/10]** Discrétion de la page « Spy » (section Stealth) **en Full Fandom seulement** : chaque
  point (1 % de la jauge) donne +0,5 % de dégâts Spy, +0,67 % par point jauge pleine, et -4 d'aggro par point (Calamity
  en retire déjà 3). Remplace le bonus de Calamity 2.2.2 (fonction de la vitesse de l'arme). Calamity++ garde le système
  actuel, mieux équilibré. Les frappes furtives, la vitesse de remplissage et l'Elephant Killer ne changent pas.
  Page Spy (21/12) : paragraphe après les valeurs de la section Stealth, qui dit qu'elles sont celles de Full Fandom et
  résume le calcul de Calamity pour Calamity++ (temps d'utilisation de l'arme, temps de remplissage, -3 d'aggro par point).
- **Metabolic Converter** (objet inventé, sac de The Inventors d'après la page Treasure Bag ; la page de l'objet
  écrit `[[Crabulon|The Inventors]]`) : ajouté aussi au sac de Crabulon dans notre page Treasure Bag tant que The Inventors
  (boss inventé, phase 4) n'existe pas, sinon Rage et Adrenaline seraient inaccessibles en Full Fandom. Objet
  consommable unique, gardé par personnage. **[validé 31/10] Dans les deux modes**, en Revengeance, Rage et Adrenaline
  restent verrouillées tant qu'il n'a pas été utilisé (les sources de Calamity qui les débloquent déjà, Shattered
  Community et Draedon's Heart, les laissent actives).
- **[choix]** Stamina : page de l'addon Catalyst, ignorée (voir section 11).

## 5 quater. Taming (`Common/Taming/`, page Taming)

- **[validé 31/10]** Actif **dans les deux modes**. Chaque nouveau boss du mod reçoit sa méthode (pas les superboss, en
  Full Fandom en tout cas). **Le jeu doit pouvoir se finir sans tuer un seul boss** : aucune méthode ne doit demander
  un objet qui ne tombe que d'un boss qu'il faut tuer avant (voir « Route sans tuer » plus bas).
- 43 boss sur 50 ont leur méthode (The Inventors le 18/11) ; les 7 autres attendent leur boss, inventé par le wiki (Wulfrum
  Excavator, Cumulomenace, Pyrogen, The Derellect, Polyphemalus, Yharim Worm, The Wall of Bronze ; XP-00 Hypnos a déjà
  sa méthode, les échecs, prête pour son boss). Liste en TODO dans `TamingSystem.PostSetupContent`.
- **[validé 08/12]** Toutes les méthodes du pré-Hardmode sont validées en jeu, **sur le fonctionnement seulement** :
  les réglages de difficulté (objectifs, calmes, mini-jeux) sont imaginés, et la difficulté comme le temps que prend
  chaque méthode seront jugés plus tard, pendant une partie de test complète.
- **[validé 31/10]** **Départ du boss apprivoisé** (`Common/Taming/TamingLeave.cs`) : au lieu de disparaître d'un coup, le
  boss et ses morceaux jouent leur animation d'abandon (celle du jeu ou de Calamity : le Eye of Cthulhu s'envole, les vers
  s'enfouissent...) : pendant leur mise à jour, ils croient tous les joueurs morts. Ils ne blessent plus et ne prennent
  plus de dégâts ; le butin est déjà tombé. **[choix]** Effacés en 1,5 s s'ils sont encore là au bout de 6 s.
  **[validé 31/10]** Plus de « ... has been defeated! » (annoncé par le jeu quand le butin tombe) : seulement « ... has
  been tamed! ».
  **[technique]** Le message « ... is no longer after you » vient du mod **Boss Checklist** (activé chez l'utilisateur),
  pour tout boss qui disparaît avec des PV : les PV du boss qui part sont mis à 0 au moment où il disparaît, le message
  ne sort plus.
- **Difficulté du Taming : propositions (31/10)**, tranchées plus bas. Remarque de l'utilisateur : apprivoiser doit rester
  difficile (battre Skeletron avec le seul bras de fer est trop facile). **[choix]** Principe proposé : Full Fandom suit
  la page telle qu'écrite ; Calamity++ durcit les méthodes trop faciles, par des données (`Balance/taming.json`).
  Levier commun proposé, le **calme final** : quand la méthode est réussie, le boss n'est pas apprivoisé tout de suite,
  il continue de se battre pendant 30 à 60 s (selon le moment du jeu) et il faut survivre sans le toucher ; les cœurs
  montent pendant ce temps. Il vise surtout les méthodes « instantanées ».

  | Boss | Méthode actuelle | Difficulté | Proposition Calamity++ |
  |---|---|---|---|
  | King Slime | Slimed 3 min | moyenne | garder |
  | Desert Scourge | 3 s à la plage | trop facile | 20 s cumulées à la plage |
  | Eye of Cthulhu | 30 tours | moyenne | garder |
  | Crabulon | Yharic Delight dans les 5 s (Traveling Merchant) | facile | + calme final 30 s |
  | Brain of Cthulhu | 3 mats en un, monde figé | facile si on sait jouer | 5 problèmes dont 2 mats en deux, ou une erreur relâche les Creepers 5 s |
  | Eater of Worlds | 3 aliments différents digérés | longue (15-30 min) | garder |
  | The Hive Mind | 100 livres posés | moyenne | garder |
  | The Perforators | 50 vers, Estranged Sons à protéger | dure | garder |
  | Queen Bee | 100 abeilles, apprivoisée à l'apparition | facile | elle apparaît non apprivoisée + calme final 45 s |
  | Skeletron | bras de fer, apprivoisé à l'apparition | trop facile | 3 manches de plus en plus dures (zone plus étroite, Old Man qui tire plus fort) ; entre deux manches, Skeletron attaque 30 s sans qu'on puisse le toucher |
  | The Slime God | 20 Blight Slimes chacun | moyenne | garder |
  | Wall of Flesh | mener au Guide (50 blocs) | presque automatique | garder le Guide en vie à moins de 50 blocs pendant 20 s |
  | Queen Slime | 100 ballons | moyenne | garder |
  | Cryogen | 3 s dans la Brimstone Crag | trop facile | 20 s cumulées |
  | Brimstone Elemental | 5 PNJ qui emménagent | dure (logistique) | garder |
  | The Twins | 1 min de regard chacun | dure | garder |
  | The Destroyer | 5 ruées dans la tête | moyenne | 10 ruées |
  | Skeletron Prime | Skull porté 1 min | facile | 3 min |
  | Aquatic Scourge | 3 s à la plage (il apparaît à côté) | trop facile | 30 s cumulées |
  | Leviathan and Anahita | 100 poissons rouges | moyenne à dure | garder |
  | Plantera | 3 min à la surface (enragée) | dure | garder |
  | Golem | 50 touches du ballon | moyenne | garder |
  | Calamitas | câlin de 1 s | facile | 5 s de contact cumulées |
  | The Plaguebringer Goliath | 200 Green Solution | moyenne | garder |
  | Duke Fishron | un Truffle Worm naturel | moyenne | garder |
  | Empress of Light | de l'aube au crépuscule | très dure | garder |
  | Ravager | chute dans le Shimmer | moyenne | garder |
  | Astrum Aureus | Draedon's Remote (3 boss mécaniques renforcés) | dure | garder |
  | Astrum Deus | une étoile filante | hasard | 3 étoiles |
  | The Dragonfolly | donner un Yharon Soul Fragment | facile | + calme final 45 s |
  | Lunatic Cultist | passer entre les dévots, apprivoisé à l'apparition | trop facile | + calme final 60 s |
  | Moon Lord | abysse + Colossal Squid | dure | garder |
  | Profaned Guardians | invoquer Providence pendant leur combat | dure | garder |
  | Providence | 4 coins du monde | très dure | garder |
  | Ceaseless Void | 50 rochers | moyenne | garder |
  | Storm Weaver | 10 Wyverns nourries | moyenne | garder |
  | Signus | 8 min sans dégâts | très dure | garder |
  | Polterghast | 100 tombes, apprivoisé à l'apparition | facile | + calme final 60 s |
  | The Devourer of Gods | 150 messages pendant le combat | dure | garder |
  | Jungle Dragon, Yharon | 5 min sans dégâts | très dure | garder |
  | The Fabricational Quartet | payer 1 platine au Tax Collector | trop facile | une taxe par Exo Mech (3), la suivante 60 s après la précédente |
  | Supreme Calamitas | 5 min jusqu'à 5 % puis alt-f4 | dure | garder |

  **[validé 31/10] Tranché par l'utilisateur** (Calamity++, `Balance/taming.json`, sauf mention) :
  - **Skeletron** : 3 mini-jeux différents avec 30 s de combat entre chacun : le bras de fer (avant, qui fait venir
    Skeletron), puis un **bonneteau** (l'Old Man cache une clé sous un des 3 crânes et les mélange 10 fois, de plus en plus
    vite ; un essai) et un **Simon** (4 dalles de couleur, une suite de 6 à refaire ; une erreur et c'est perdu). Un jeu
    perdu revient 30 s plus tard ; le monde est figé pendant chaque jeu ; toucher Skeletron fait échouer, comme avant.
    **[choix]** Les deux nouveaux jeux et leurs réglages (Claude) ; Échap pendant le combat = jeu perdu.
    **[validé 08/12]** Le monde reste figé jusqu'à ce que la fenêtre du jeu disparaisse (1,5 s après le résultat ; avant,
    le combat reprenait dessous). Les temps de combat alternent tête+bras et tête seule : à chaque jeu terminé (gagné ou
    perdu), les bras partent en fumée (sans mourir : ni butin ni « coup ») ou reviennent (deux mains, comme Calamity les
    fait apparaître). Venu par la malédiction : tête+bras, tête, tête+bras, tête (calme) ; après le bras de fer :
    tête+bras, tête, tête+bras (calme). Pas de nouveau jeu pendant le calme final. **[validé 08/12]** En Death (ou Boss
    Rush), les bras reviennent à 4, comme Calamity les fait apparaître (deux mains de plus aux attaques décalées).
    **[validé 08/12]** Le Simon attend 1,5 s avant d'allumer sa première dalle. **[validé 08/12]** Bras de fer plus dur en
    Calamity++ (`wrestle` de `Balance/taming.json`) : **[choix]** l'Old Man tire de 2 par demi-seconde (1), zone de
    demi-largeur 0,075 (0,1), cran 1,3 fois plus rapide ; **[validé 08/12]** vitesse maximale du cran 1,82/60 par tick (au lieu de
    2 × 1,3 = 2,6 : × 0,7, trop rapide) ; Full Fandom inchangé (maximum 2) (le bras de fer y apprivoise seul).
  - **The Slime God** (**[validé 08/12]**, Calamity++) : les deux sortes de Blight Slime viennent dans n'importe
    quel biome du mal pendant la tentative (`slimeGodBothBlights`), car avant le Hardmode un monde n'a qu'un seul mal (la
    seule autre voie : les graines de l'autre mal que la Dryad vend dans un Graveyard, puis 300 blocs à faire pousser).
    Full Fandom : seulement celle du biome, comme la page. **[technique 08/12]** Le noyau du Slime God compte pour
    10 ennemis (`npcSlots`) : le plafond d'apparitions était atteint et aucune Blight Slime ne venait. Les deux modes :
    pendant une tentative, `BlightSlimeSpawner` en fait apparaître une toutes les 4 s (**[validé 08/12]**, 1,5 s était
    trop rapide) à 35-55 blocs d'un joueur dans un biome du mal, tant qu'il y en a moins de 4 de cette sorte autour de
    lui ; en Calamity++, une de chaque couleur à tour de rôle.
  - **Calme final** : Crabulon 60 s, The Hive Mind 40 s (proposition de l'utilisateur), The Dragonfolly 60 s, Lunatic
    Cultist 60 s, Polterghast 60 s, The Inventors 60 s (**[validé 08/12]**), Skeletron 30 s après le Simon
    (**[validé 08/12]**). ~~Message « Calming down... don't attack (x s) » toutes les 5 s~~ : **[validé 08/12]** plus
    aucun message, comme si le combat continuait.
  - **Fabricational Quartet** : 3 taxes, au moins 60 s entre deux (« Not so fast! ... » sinon, sans payer).
  - **Desert Scourge** 40 s à la plage, **Cryogen** 20 s dans la Crag, **Skeletron Prime** 2 min, **The Destroyer** 8
    ruées, **Astrum Deus** 3 étoiles (chaque étoile compte, dans les deux modes ; 1 en Full Fandom).
  - **Brain of Cthulhu** : 5 problèmes ; un mauvais coup retire un problème résolu. ~~Les 2 derniers en mats en deux~~ :
    **[validé 08/12]** plus de mats en deux (`chessMateInTwo` 0) après le retour « trop compliqués, ou ne
    fonctionnent pas ». Vérifié : le jeu acceptait déjà tout coup qui force le mat (pas une solution unique), et aucun
    problème n'exige de sous-promotion (`dotnet run --project tools/chess_puzzles -- check`) ; mais le générateur ne
    garde que les positions à un seul coup clé silencieux, donc des problèmes durs. XP-00 Hypnos garde ses mats en deux.
    **[choix 08/12]** Les deux modes : après un mauvais coup, la position revient et un coup gagnant est surligné en vert
    3 s ; un mat immédiat règle aussi un problème « en deux ».
  - **Wall of Flesh** : le Guide ne peut pas revenir pendant les 3 premières minutes (le mur avance : un peu plus d'un
    demi petit monde à traverser) ; ensuite, contrôle toutes les 5 s comme avant. **[technique 08/12]** Terraria ne
    cherche les arrivées de PNJ que de jour (`Main.UpdateTime_SpawnTownNPCs`, appelé seulement dans la branche du jour
    de `UpdateTime`) : le Guide ne revenait jamais la nuit. Pendant la tentative (et pendant la Brimstone Elemental), la
    nuit, `TamingProgression` appelle cette méthode privée par réflexion, chaque tick (elle a son propre compteur).
    **[technique 08/12]** Crash pendant ce test (milieu du monde) : une porte ouverte automatiquement près du joueur a
    laissé des tuiles d'un type inexistant, puis tout ce qui lit ces tuiles a planté (fusion des tuiles de Calamity,
    carte, dégâts des tuiles, dessin). `WorldGen.OpenDoor` relit le type de porte ouverte après avoir cassé les tuiles
    voisines (type 65535 si la porte a disparu entre-temps). Cause exacte non trouvée : notre code ne pose ni ne casse
    de tuile pendant ce combat. `Common/Systems/DoorGuard.cs` répare, après chaque ouverture (même interrompue par une
    exception), les tuiles invalides autour de la porte, et écrit dans le journal quelle porte c'était.
  - **Brimstone Elemental** (proposition de l'utilisateur) : un PNJ au plus toutes les 30 s (contrôle des arrivées toutes
    les 30 s au lieu de 5).
  - **Aquatic Scourge** (les deux modes, sens de la page) : la mer « classique », pas la Sulphurous Sea où il apparaît ;
    toujours 3 s. Même règle pour le Desert Scourge.
  - **Ravager** (les deux modes) : seulement un bassin naturel de l'Aether, pas un bassin fait à la main. **[choix]** au
    moins 30 blocs d'Aetherium à moins de 30 blocs.
  - **Gardés tels quels** : Calamitas (contact trop difficile à tenir vu ses déplacements), Aquatic Scourge 3 s, les autres
    marqués « garder ».
  - **Twins** (question de l'utilisateur) : il faut être tourné vers chaque jumeau, ligne de vue dégagée, 1 min chacun en
    même temps ; plus d'1 s hors de vue remet son compte à zéro.
  - **Queen Bee** : **40** abeilles en même temps, seulement les petites abeilles des ruches : blocs de ruche cassés (le
    jeu en libère 1 ou 2 une fois sur deux, quand le bloc ne se change pas en miel ; l'utilisateur avait raison, Claude
    l'avait raté) et ruches suspendues qui tombent (2 à 5). Ni celles du joueur (Beenade, Bee Gun...), ni celles de la
    Queen Bee. Les outils (pioches, haches, marteaux, foreuses) ne blessent pas ces abeilles, sinon on les tue en creusant.
- **Méthodes testées et validées en jeu par l'utilisateur** (31/10, dans l'ordre de ses tests) : King Slime, Desert
  Scourge, Eye of Cthulhu, Crabulon, Eater of Worlds, Brain of Cthulhu, The Hive Mind (« Place 100 books during the
  fight »), The Perforators, Queen Bee.
- **[validé 31/10, testé]** **Eater of Worlds** (« Consume 3 Food items... the Well Fed buff must run out ») : un aliment
  mangé pendant le combat compte **quand son Well Fed s'achève de lui-même** (il restait 1 ou 2 ticks au tick d'avant) ;
  retiré d'un clic droit, il ne compte pas (message). **Calamity++** (`Balance/taming.json`, `eaterDistinctFoods`) :
  3 aliments **différents** : un aliment déjà compté le dit dès qu'on le mange et à la fin de son Well Fed (validé 31/10). **[choix]** Remanger pendant un Well Fed : c'est le dernier
  aliment qui compte ; un aliment mangé avant le combat ne compte pas ; « X digested! » au-dessus du joueur.
- **[validé 31/10, testé]** **Crabulon** (« Consume a Yharic Delight while Crabulon is passive right after spawning ») : pendant
  les **5 premières secondes** du combat, vérifiées là où le combat est suivi (serveur ou solo). La phase calme de
  Calamity (`ai[0] == 0`, utilisée avant) ne dure que 2 s en normal, 1 s en Death, 15 ticks en Death collé au boss :
  trop court, et elle revenait après chaque série de sauts. **Calamity++** (`Balance/taming.json`, `hungaryDelight`) :
  le Yharic Delight (Yharim Bar, donc fin de jeu) s'obtient plus tôt en tapant exactement « Yo, I'm Hungary !! » dans le
  chat à moins de 10 blocs du Traveling Merchant, qui répond « Hi Hungary, I'm the Traveling Merchant... » et en donne
  **un seul par passage en ville** (tous joueurs confondus). **[choix]** Apostrophe typographique acceptée, espaces
  autour ignorés, majuscules exigées ; réponse du marchand écrite par Claude. À revoir avec le rework de Crabulon
  (`docs/ROADMAP.md` : sa page invente une phase passive au début du combat, qui remplacera les 5 s).
  **[choix]** Un Yharic Delight qui ne compte pas l'explique au joueur, en rose dans le chat : boss tué dans ce monde
  (« The Zoologist can soothe it »), blessé pendant ce combat, absent, ou trop tard (secondes écoulées). L'auto-test
  joue la scène (joueur factice, Crabulon, Yharic Delight mangé par le chemin du jeu, dans les 5 s puis après).
- **[validé 31/10]** **Queen Bee** (« Bring 100 bees into a hive biome ») : comptent les petites abeilles ennemies et
  celles du joueur (Bee Gun, Beenade, Bee's Knees, Hive Pack...). Dans une ruche (mur de ruche derrière l'abeille, ou
  joueur dans le biome), les abeilles du joueur rebondissent sur les blocs sans s'user (au lieu de mourir au 3e
  rebond). **[choix]** 100 abeilles **en même temps** à moins de 100 blocs d'un joueur dans une ruche (vérifié toutes
  les 30 ticks) ; elles vivent 15 s au lieu de 2,5 s dans une ruche, sinon 100 est hors d'atteinte ; compteur
  « x/100 bees » au-dessus du joueur, **[validé 31/10]** à chaque palier de 5 (5, 10, 15...). Sans Queen Bee : elle apparaît apprivoisée, **[validé 31/10]** sur le joueur
  (au milieu de la ruche et des abeilles : son butin y tombe, et non plus à l'écart). **[validé 31/10]** Ensuite, pas de
  nouvelle Queen Bee avant une demi-journée (12 minutes ; les abeilles restantes la refaisaient apparaître en boucle) ; le
  palier affiche alors « The Queen Bee is resting (x min) ». Pendant un combat où
  elle n'a pas été blessée (ses abeilles comptent) : apprivoisée aussitôt. (`Common/Taming/TamingBees.cs`)
- **[validé 31/10]** **Récompenses** : la page en nomme 17. Les 15 sans page : même objet dans les deux modes, sans effet
  en Full Fandom (infobulle « souvenir »), vrai effet en Calamity++. Pas encore créées : le boss apprivoisé laisse pour
  l'instant seulement son butin. Sprites : aucun sur le wiki (liste dans `docs/SPRITES.md`). Wulfrum Hardhat et Wulfrum
  Lenses ont une page (effets décrits, dans les deux modes) et viendront avec leurs boss (The Inventors, Wulfrum
  Excavator). **Propositions en Calamity++ (à trancher : 2 par récompense, A ou B ou autre)** :

  **Propositions A/B des 15 récompenses** : déplacées le 09/12 dans `docs/OBJETS_CITES.md`, section 12 (avec les autres
  objets sans page en attente de décision). Fate y est tranchée (C, ci-dessous).

  **Fate [validé 08/12]** (`Content/Items/Taming/Fate.cs`, page `wiki/Main/Fate.txt` créée) : accessoire, **Calamity++
  seulement** (Full Fandom : souvenir sans effet). La Rage et l'Adrénaline ne donnent plus de dégâts (crochet sur
  `CalamityUtils.ApplyRippersToDamage`, et le bonus d'Adrénaline du wiki de `RipperBoosterPlayer`), pour servir au Taming :
  - **Rage** : même durée ; réduction des dégâts subis **linéaire de 35 % à 60 %** (plutôt qu'un plafond, pour que chaque
    amélioration compte) : 35 % au bonus de base (+35 %), 60 % au bonus le plus fort possible (+110 % : Shattered
    Community niveau 25 +25 %, Potato Cat +45 %, bonus de Shimmer +5 %). **[choix]** Bornée à 95 % si un autre mod en
    ajoute.
  - **Adrénaline** (**[validé 08/12]** la vitesse, « si j'ai d'autres idées on changera plus tard ») : son bonus de dégâts
    (+150 %, +20 % par amélioration de Calamity, + ceux du wiki) devient autant de vitesse de course (vitesse max,
    accessoires de course, accélération) et de temps de vol (les ailes s'usent 1 + bonus fois moins vite). Sa réduction
    des dégâts quand elle est pleine reste.
  - **[choix]** Rareté 4 (Light Red), vente 2 or ; sprite provisoire de Claude (pendentif de chair à l'œil).

  **Bloated Gel [validé 09/12, idée de l'utilisateur]** (`Content/Items/Taming/BloatedGel.cs`, page
  `wiki/Main/Bloated Gel.txt` créée, ligne dans le tableau de la page Aggro) : accessoire « spectateur » pour le
  multijoueur, **Calamity++ seulement** (Full Fandom : souvenir sans effet). Placé sur la récompense de King Slime parce
  qu'une idée « à chaud » va sur un objet du wiki qui n'existe pas encore, obtenu tôt (règle du 09/12), et dans l'esprit
  de la Royal Gel.
  - **[validé 09/12]** Les boss, leurs morceaux, leurs sbires et leurs projectiles font comme si le porteur n'existait pas ;
    il ne peut pas les toucher. Pas les événements (ni leurs mini-boss, ni la Boss Rush), pas les ennemis ordinaires.
  - **[validé 09/12]** État figé pendant tout le combat, même avec un délai ou une animation d'apparition ; **[choix]** le
    verrou dure encore 2 s après le dernier boss (5 s jusqu'au 13/12 ; changements de phase, boss qui en appelle un autre ;
    Draedon compte comme boss pour les Exo Mechs).
  - **[validé 09/12]** Équipe à part pendant le combat : équipe 6 (Terraria en a 6, de 0 à 5 ; `Main.teamColor` agrandi,
    blanche comme « aucune équipe », donc invisible). Elle coupe les effets d'équipe (boosters Nebula, effets des autres
    mods qui suivent l'équipe) entre porteurs et combattants ; l'équipe d'avant revient après. Changer d'équipe est
    bloqué pendant ce temps. **[technique]** Le soin du Spectre ne regarde pas les équipes quand personne n'a le PvP
    (`(!owner.hostile && !target.hostile) || même équipe`) : le soin (Spirit Heal) entre un porteur et un combattant
    revient à celui qui l'a produit. PvP coupé pour le porteur.
  - **[validé 09/12]** Le porteur n'est pas compté dans la vie des boss en multijoueur (`NPC.GetActivePlayerCount`
    pendant `ScaleStats` d'un boss).
  - **[validé 09/12]** Les objets qui absorbent les dégâts des coéquipiers (Paladin's Shield...) restent permis : une
    stratégie, non signalée.
  - **[technique]** Pendant la mise à jour d'un PNJ de boss ou d'un de ses projectiles, les porteurs sont marqués morts
    (puis remis) : toutes les IA savent ignorer un joueur mort (ciblage, debuffs de zone comme la brûlure de Providence,
    départ du boss s'il ne reste personne). « Né d'un boss » : source `EntitySource_Parent` d'un PNJ ou projectile de
    boss, synchronisé avec le PNJ ou projectile (un bit). Pour Calamity, le porteur n'est pas en combat de boss
    (`areThereAnyDamnBosses` faux pendant sa mise à jour : adrénaline, temps de réapparition, plancher de défense).
  - **[choix]** Mini-boss d'événements exclus : Mourning Wood, Pumpking, Headless Horseman, Everscream, Santa-NK1, Ice
    Queen, Martian Saucer, Betsy, Dark Mage, Ogre, Flying Dutchman, Goblin Warlock, et tout ce qui appartient à une
    invasion (`NPCID.Sets.BelongsToInvasion*`).
  - **[choix]** Rareté 1 (Blue), vente 50 argent ; sprite provisoire de Claude (gelée bleue gonflée).
  - **[technique, retour du 11/12]** Le combat (qui fige l'état) ne dure que tant qu'un vrai boss ou un de ses morceaux
    est en vie (+5 s) : les PNJ nés d'un boss (slimes de King Slime) n'en font plus partie, sinon ceux qui survivaient au
    boss figeaient l'état pour de bon. Ils ne comptent comme « du boss » que pendant le combat. L'état est recalculé à
    chaque tick hors combat. **[choix]** Pendant un combat, l'infobulle de la gelée dit si l'on est spectateur ou non.
  - **[technique, retour du 13/12]** Le combat durait encore bien après sa fin : un boss apprivoisé qui part (jusqu'à 6 s
    d'animation, `TamingLeave`), ou un boss qui fuit ou attend loin, le faisait durer. Un boss ne tient plus le combat
    que s'il ne part pas (Taming) et qu'un combattant (vivant, sans la gelée) est à moins de 6000 px (375 blocs) ; délai
    ramené à 2 s. **[choix]** L'infobulle donne ce qui tient le combat : le nom du boss, ou « ends in N s » pendant le
    délai (pour trouver la cause si le problème revient).

  **[technique, 11/12]** Les effets des récompenses du Taming (Fate, Bloated Gel, Motherbrain) agissent hors Full
  Fandom, donc aussi en Minimal (Calamity++ sans `Balance/`), comme les objets « Calamity++ seulement ».

  **Motherbrain [validé 10/12, idée de l'utilisateur]** (`Content/Items/Taming/Motherbrain.cs`, page
  `wiki/Main/Motherbrain.txt` créée) : drone « FPV » pour explorer et s'amuser (« comme le golf »), **Calamity++
  seulement** (Full Fandom : souvenir sans effet). L'utilisateur a choisi l'objet (récompense de la Queen Bee) et la
  forme (une grosse abeille).
  - **[validé 10/12]** Utiliser l'objet lâche l'abeille ; les touches de déplacement (et le saut pour monter) la
    pilotent, la caméra la suit, le joueur reste immobile et n'utilise rien. **[choix]** Clic droit pour la rappeler.
  - **[validé 10/12]** Pour l'instant ni explosion, ni limite de portée, ni batterie.
  - **[choix]** Vol libre avec inertie (accélération 0,45/tick, vitesse max 11, freinage ×0,94 sans touche), se cogne aux
    blocs sans disparaître, lumière de miel (pour regarder dans les grottes), léger flottement ; ne touche rien et ne
    peut pas être touchée. Image de la Giant Bee de Terraria. **[validé 10/12]** Un peu moins de 2 blocs de haut et de
    long (dessin 30 px, collision 28 px : passe dans un tunnel de 2 blocs). **[technique]** Dessinée centrée sur sa
    collision et flottement seulement dessiné : à ×1,6, le dessin débordait de la collision et l'abeille semblait
    traverser les sols et plafonds plats (retour du 10/12).
  - **[validé 10/12]** Elle casse les blocs lentement et passe les portes. **[choix]** Le bloc qu'elle pousse reçoit un
    coup de pioche toutes les 30 ticks, avec la meilleure pioche de l'inventaire (35 au moins, Copper Pickaxe) : la
    terre cède en ~1,5 s, ce que la pioche ne peut pas miner reste. Une porte fermée (de Terraria ou d'un mod) s'ouvre
    quand elle fonce dedans, et se referme quand elle est à 4 blocs. Pas les trappes ni les grandes portes (Tall Gate).
  - **[validé 13/12]** Mode de pilotage **FPV** au choix (réglage client `MotherbrainControls` : Simple, par défaut, ou
    FPV) : gauche/droite font tourner l'abeille sans limite ni retour à plat (saltos), haut/bas règlent la poussée, la
    gravité agit. C'est l'ancien mode Acro sous le nom FPV ; le mode FPV « angle » du 11/12 (retour à plat quand on lâche)
    est retiré à la demande de l'utilisateur. **[choix]** 0,09 rad/tick, gravité 0,25, poussée 0,55 en haut, 0,25 sans
    touche (vol stationnaire à plat), 0,08 en bas, toujours depuis le dessus de l'abeille (même à l'envers), freinage de
    l'air ×0,985, vitesse max 16. Minage et portes dans le sens de l'inclinaison (au-delà de ~11°) et de la poussée.
  - **[technique]** En multijoueur, le serveur envoie au pilote le terrain autour de l'abeille
    (`RemoteClient.CheckSection`), sinon il ne le reçoit qu'autour du personnage.
  - **[choix]** Outil, rareté 3 (Orange), vente 1 or ; sprite provisoire de Claude (cerveau rayé de miel).

  **Les 34 boss dont la case est vide** (objet à inventer : nom, type, effet ; le nom rappelle la méthode) :

  | Boss | A | B |
  |---|---|---|
  | The Slime God | **Paladin's Truce** (accessoire) : les slimes ne vous attaquent plus (Royal Gel) ; tuer un slime soigne 5 PV | **Blight Slime Jar** (familier) : une petite Blight Slime suit le joueur |
  | Queen Slime | **Balloon Bouquet** (accessoire) : +1 saut, chute ralentie | **Sparkle Crown** (accessoire) : sauts 15 % plus hauts, les chutes font rebondir |
  | Cumulomenace | **Cloud Pillow** (accessoire) : pas de dégâts de chute ; +1 PV/s à l'arrêt | **Thundercloud in a Bottle** (accessoire) : double saut qui laisse un nuage électrique (Electrified) |
  | The Twins | **Staring Contest Trophy** (accessoire) : +10 % de critique contre l'ennemi le plus proche du curseur | **Twin Monocle** (accessoire) : vision nocturne et ennemis invisibles révélés |
  | Skeletron Prime | **Skull Polish** (accessoire) : +6 défense, immunité à Bleeding | **Brass Jaw** (casque d'apparence + accessoire) : +10 % de dégâts des sbires et tourelles |
  | Aquatic Scourge | **Seashell Necklace** (accessoire) : souffle ×2 et immunité à Irradiated dans la Sulphurous Sea | **Scourge Scale Scarf** (accessoire) : 5 % de réduction de dégâts dans l'eau |
  | Brimstone Elemental | **Housewarming Gift** (accessoire) : +1 PV/s et +5 % de dégâts près de 3 PNJ de la ville | **Brimstone Welcome Mat** (meuble) : posé, la Brimstone Crag compte comme un bon voisinage pour les PNJ |
  | Plantera | **Sunflower Crown** (accessoire) : à la surface le jour, +2 PV/s et +5 % de dégâts | **Potted Bulb** (familier) : un petit bulbe de Plantera suit le joueur |
  | Calamitas | **Warm Hug** (accessoire) : Brimstone Flames dure 2 fois moins ; +5 défense | **Calamitas' Scarf** (apparence + accessoire) : immunité à Brimstone Flames |
  | The Derellect | **Rusty Wrench** (arme de mêlée) : clé à molette de vrai corps-à-corps | **Salvaged Gear** (accessoire) : +15 % de vitesse de minage et de pose |
  | Polyphemalus | **Lap Counter** (accessoire) : la vitesse de course monte quand on tourne autour d'un ennemi | **Eye Patch** (accessoire) : +5 % de critique, -5 % de dégâts subis |
  | Leviathan and Anahita | **Goldfish Bowl** (familier) : un poisson rouge flotte autour du joueur | **Siren's Lullaby** (accessoire) : les ennemis aquatiques ne vous attaquent pas tant que vous ne les frappez pas |
  | Astrum Aureus | **Spare Remote** (outil) : Draedon's Remote réutilisable (une fois par nuit) | **Astral Shock Absorber** (accessoire) : pas de dégâts de chute, sauts plus hauts dans l'Astral |
  | Golem | **Beach Ball** (arme de lancer) : ballon qui rebondit sur les ennemis | **Sunbathing Towel** (accessoire) : le jour, +4 défense et +1 PV/s |
  | The Plaguebringer Goliath | **Clean Stinger** (accessoire) : immunité à Plague, +5 % de dégâts | **Green Solution Flask** (accessoire) : les ennemis atteints de Plague prennent 10 % de dégâts en plus |
  | Duke Fishron | **Truffle Worm Plush** (familier) | **Duke's Fishing Hat** (accessoire) : +15 de puissance de pêche |
  | Empress of Light | **Dawn-to-Dusk Charm** (accessoire) : le jour +8 % de dégâts, la nuit +4 défense | **Prismatic Parasol** (accessoire) : chute lente qui laisse un arc-en-ciel |
  | Ravager | **Shimmered Heart** (accessoire) : +20 PV max | **Flesh Golem Plush** (familier) |
  | The Dragonfolly | **Feather of Friendship** (accessoire) : chute lente, vol 10 % plus rapide | **Folly Nest** (familier) : un oisillon suit le joueur |
  | Astrum Deus | **Wishing Star** (accessoire) : plus d'étoiles filantes près du joueur ; +20 mana | **Starstruck Collar** (accessoire) : la nuit, régénération de mana +50 % |
  | Moon Lord | **Squid Ink Lens** (accessoire) : lumière et vision dans l'Abyss | **Eldritch Eye Patch** (accessoire) : Hunter et Spelunker |
  | Yharim Worm | **Ultisword Sheath** (accessoire) : +10 % de dégâts et de vitesse de mêlée | **Tyrant's Gift Ribbon** (accessoire) : +5 % à tous les dégâts |
  | Profaned Guardians | **Guardian's Escort Badge** (accessoire) : +6 défense quand un boss est en vie | **Profaned Bell** (familier lumineux) |
  | Providence, the Profaned Goddess | **Travel Mug of Holy Flames** (accessoire) : +15 % de vitesse, immunité à Holy Flames | **World Corner Compass** (outil) : téléporte au coin du monde le plus proche |
  | Ceaseless Void | **Void Vacuum** (accessoire) : ramasse les objets de très loin | **Boulder Collection** (accessoire) : les rochers ne vous blessent plus |
  | Storm Weaver | **Wyvern Treat Bag** (accessoire) : les Wyverns ne vous attaquent plus | **Weaver's Kite** (accessoire) : chute lente, +20 % de vitesse par vent fort |
  | Signus, Envoy of the Devourer | **Untouchable Cloak** (accessoire) : après 30 s sans dégâts, +10 % de dégâts | **Envoy's Mask** (accessoire) : esquive un coup toutes les 45 s |
  | Polterghast | **Gravestone Bouquet** (accessoire) : les fantômes du donjon ne vous attaquent plus | **Ectoplasm Lantern** (familier lumineux) |
  | The Devourer of Gods | **Fan Mail** (accessoire) : +6 % de dégâts et de vitesse | **Devourer's Pillow** (familier) : un petit Devourer of Gods |
  | Jungle Dragon, Yharon | **Fireproof Feather** (accessoire) : immunité à Dragonfire et Burning, +1 saut | **Dragon Egg Nightlight** (familier lumineux) |
  | The Wall of Bronze | **Bronze Odometer** (accessoire) : +15 % de vitesse de course | **World Map Scroll** (outil) : révèle la carte autour du joueur |
  | The Fabricational Quartet | **Tax Refund** (consommable) : rend 1 platine, 10 % de remise chez les marchands pendant 1 jour | **Draedon's Receipt** (accessoire) : 15 % de remise chez les marchands |
  | XP-00 Hypnos | **Grandmaster's Pin** (accessoire) : +5 % de critique et de vitesse d'attaque | **Hypnotic Pendulum** (accessoire) : 10 % de chances d'infliger Confused |
  | Supreme Calamitas | **Alt+F4 Key** (accessoire) : une fois par jour, survit à un coup mortel et revient au point d'apparition | **Brimstone Teacup** (nourriture) : 20 min, +2 PV/s et immunité à Vulnerability Hex |
- **[technique]** « Cannot harm the boss » : toute perte de PV d'un PNJ du combat (coups, debuffs) fait échouer la
  tentative jusqu'à ce que le boss disparaisse. Les projectiles des méthodes (Slime Gun, Sparkle Slime Balloon, Green
  Solution, étoile filante, rochers) ne touchent pas le boss. Apprivoisé : cœurs, émoticône, message ; le boss laisse son
  butin (**[validé 31/10]** puis repart avec sa propre animation d'abandon, voir `TamingLeave` plus bas), ce qui compte
  comme une victoire (drapeaux de progression, Hardmode après le Wall of Flesh).
  Tué, il devient inapprivoisable (liste sauvegardée avec le monde). Progrès affiché par quart (♥ 25 %...).
- **[choix]** Méthodes interprétées : « lead to » un biome = 3 s cumulées avec le joueur le plus proche dans le biome
  (Desert Scourge et Aquatic Scourge : océan ; Cryogen : Brimstone Crag) ; Eye of Cthulhu : tours comptés autour de
  l'œil (**[validé 31/10]** seul le mouvement du joueur compte, pas celui de l'œil ; « 3/30 » à chaque tour, « ↺ 0/30 »
  à la remise à zéro), un tour entier en arrière remet à zéro (**[validé 31/10]**, un quart de tour était trop
  sensible aux esquives des charges) ; Twins : regarder un jumeau = être tourné vers lui avec la ligne de
  vue ; Skeletron Prime : Skull équipé une minute d'affilée ; Plantera : 3 min d'affilée en surface ; Calamitas
  (le clone) : « hug » = 1 s au contact ; Wall of Flesh : le Guide à 50 blocs ou moins de la bouche ou d'un œil ;
  Duke Fishron : à 10 blocs d'un Truffle Worm non relâché par un joueur ; Empress of Light : en vie au lever du jour
  (ou invoquée dans la première heure) et jusqu'au coucher ; Dragonfolly : le Yharon Soul Fragment lâché au sol doit
  toucher l'oiseau ; Destroyer : une ruée (dashDelay < 0) qui touche la tête compte une fois ; Moon Lord : un Colossal
  Squid apparu pendant le combat et un joueur dans la 4e couche de l'Abyss ; Providence : coins = 250 blocs des bords,
  espace ou enfer ; Ceaseless Void : Boulder, Bouncy, Life Crystal, Moon et Mini Boulder ; Storm Weaver : une wyverne
  dont la tête touche celle du Storm Weaver est « mangée » ; Signus/Yharon : dégâts reçus = compteur à zéro ;
  Devourer of Gods : chaque message compte 1, +1 par mot de la liste, 5 s'il contient « providence » (l'enragement
  n'est pas fait) ; Polterghast : 100 tombes posées sur des murs de donjon (compteur du monde) ; Queen Slime : pas de
  passage forcé en phase 2 à 50 ballons. King Slime et Queen Slime grandissent jusqu'à **+50 %** (**[validé 31/10]**
  au lieu des +100 % de la page, trop gros à l'écran : King Slime est déjà dessiné jusqu'à ×1,5 par Calamity ; page
  de notre wiki corrigée) (synchronisé en
  multijoueur ; **[technique]** agrandissement appliqué au dessin et à la hitbox de King Slime, pas à `NPC.scale`, que
  l'IA de Calamity recalcule à chaque tick avant nos hooks ; Queen Slime : dessin seulement). Ordre vérifié dans
  tModLoader (31/10) : PreAI de Calamity (IA de King Slime, qui ne remet la hitbox à 98×92×scale que si scale change)
  → notre PostAI (hitbox agrandie par le bas) → collisions → PreDraw (dessin agrandi) → PostDraw (scale rendu).
- **King Slime** : **[validé 31/10]** 5 minutes en Full Fandom, **3 minutes en Calamity++** (`Balance/taming.json`, objectifs
  par boss, notés `{{mode|5|3}}` sur notre page Taming). Elles comptent le temps où il est Slimed, quand ce Slimed vient du Slime
  Gun (un Slimed d'une autre source ne compte pas tant qu'aucun jet ne l'a touché). **[choix]** Chaque jet qui le touche
  pose au moins 3 s de Slimed (le jeu garde la durée la plus longue si celle du Slime Gun l'est).
- **[choix]** « Ignore boss zen » : pendant ces combats, la réduction d'apparitions de Calamity est annulée pour le
  Colossal Squid (Abyss) et pour les apparitions vanilla de l'espace (wyvernes, harpies).
- **The Perforators** : « spawn 50 worms » = Worms (critters) relâchés par le joueur ou sortis d'une Worm Statue
  pendant la tentative ; 5 s plus tard chacun devient un **Estranged Son** (`Content/NPCs/Perforators/`, sans page) et
  compte 1. **[validé 31/10]** Les vers sont invincibles tant que les Perforators sont là (leurs attaques les tuaient
  avant la transformation). **[validé 31/10]** Sprites : resprite du Giant Worm par l'utilisateur, réduit de moitié (il
  paraissait deux fois trop gros ; hitbox 16, segments espacés de 20 px) ; **[technique]** un seul PNJ qui dessine ses
  segments (un PNJ par segment : 50 Estranged Sons = 400 PNJ, le jeu en accepte 200, les vers suivants n'apparaissaient
  plus) ; les segments blessent quand même au contact. Taille : le Giant Worm de Terraria fait 18×30 par segment, les
  sprites de l'utilisateur 54×72 (tête), 42×54 (corps), 42×66 (queue) en blocs de 2 : à moitié, encore ~1,5× plus
  larges ; **[validé 31/10]** on garde la moitié ; IA de ver fouisseur du Giant Worm,
  plus vive. **[choix]** Valeurs : tête + 6 segments + queue, 60 PV partagés, dégâts 14/10/8, défense 2/4/6, vitesse 8
  et accélération 0,1 (Giant Worm ≈ 6 et 0,07). Tuer un Estranged Son fait échouer la tentative ; ils disparaissent
  avec les Perforators apprivoisés.
- **Retour du 13/12** (tests du Taming en Hardmode) :
  - **[validé 13/12]** Slime Gun (King Slime) : recette de **Calamity++ seulement**, écrite sur la page Vanilla item recipes
    (`Recipes_Iron Anvil_register`, `result = {{mode||Slime Gun}}`). En Full Fandom, il ne tombe que de King Slime : le
    Taming de King Slime n'y a plus de route sans tuer (décision de l'utilisateur).
  - **[validé 13/12]** Sparkle Slime Balloons (Queen Slime : ils ne tombent que d'elle) : 10 pour 2 Pink Gel + 1
    Crystal Shard à l'enclume, Calamity++ seulement comme le Slime Gun.
  - **[technique]** Queen Slime : à 50 ballons, sa vie est mise juste sous la moitié (son IA, de Terraria ou de Calamity,
    passe en vol à la moitié), sans compter comme une blessure.
  - **[validé 13/12]** Cumulomenace : un tas d'au moins 12 blocs de nuage l'arrête pendant une ruée : il rebondit (vitesse
    renvoyée à 30 %), dans toutes les phases ; seules les phases 1 et 2 comptent pour le Taming.
  - **[validé 13/12]** Cryogen et Pyrogen : calme final de 60 s en Calamity++ (`Balance/taming.json`).
  - **[validé 13/12]** The Twins : « stare » = garder le curseur de la souris sur l'œil (marge d'un bloc) ; Full Fandom
    1 min chacun, compteur remis à zéro après 1 s sans le regarder ; Calamity++ 40 s chacun, 3 s de répit, et le premier
    œil fini passe aussitôt en phase 2 (« enragé » = phase 2, précision de l'utilisateur) : sa vie est mise juste sous
    40 % (seuil de Terraria ; l'IA de Calamity change de phase plus tôt, donc aussi), sans compter comme une blessure.
    Un œil fini le reste. **[technique]** Le curseur n'existe que chez le client : chaque client envoie au serveur les
    yeux qu'il survole (paquet `Stare`).
  - **[validé 13/12]** Skeletron Prime : le Skull compte seulement porté en vrai casque (case de tête de l'armure), pas
    en apparence : il faut se séparer du bonus d'ensemble de son armure. (Avant : seules les cases d'accessoires étaient
    regardées, il n'était jamais vu.)
  - **[choix]** Aquatic Scourge : Calamity le fait apparaître passif, il ne devient hostile qu'une fois touché (ce qui
    fait échouer le Taming), et passif il repart hors de l'océan. Pendant une tentative, il se réveille (poursuite,
    dégâts de contact) dès qu'un joueur est à moins de 25 blocs de sa tête (`AquaticScourgeTaming`), dans les deux modes.
- **Route sans tuer** (`Common/Taming/TamingProgression.cs`) : ~~**[choix]** Slime Gun (King Slime) fabriqué à l'enclume :
  30 Gel + 4 Iron/Lead Bar~~ (Calamity++ seulement depuis le 13/12, voir plus haut). **[technique]** Wall of Flesh : le jeu de base fait revenir les PNJ pendant les combats de
  boss (seules les invasions et éclipses bloquent les arrivées, vérifié dans le code de tModLoader), mais au contrôle
  suivant (jusqu'à 2 min) : pendant une tentative (Wall of Flesh, et Brimstone Elemental plus tard), contrôle toutes
  les 5 s. Il faut une maison libre près du passage du Wall of Flesh pour que le Guide y revienne. **[choix]** The
  Dragonfolly demande un Yharon Soul Fragment, que seul Yharon lâche (invoqué avec les plumes du Dragonfolly) : comme
  les « Hellcaster Fragments » d'avant (Trivia de la page), les ennemis du Solar Pillar en lâchent un sur 20, dans les
  deux modes.
- **Lunatic Cultist** : le « Cultist set » (redirection vers le wiki de Terraria) = Lunar Cultist Hood + Lunar Cultist
  Robe du jeu de base (aussi lâchées par les Eidolists d'après le wiki), en armure ou en apparence. **[choix]** Passer
  entre les deux Lunatic Devotees (horizontalement, à 10 blocs de hauteur au plus) fait apparaître le Lunatic Cultist
  au-dessus d'eux, apprivoisé aussitôt : les piliers arrivent comme après une victoire.
- **[validé 31/10]** **Bras de fer (Skeletron)** : tout est figé pendant le bras de fer, comme aux échecs (joueurs,
  ennemis, projectiles, apparitions) ; un coup raté fait reculer de 3 (**[choix]** 3 dans les « -3/4 » demandés). Le monde
  repart dès le résultat (affiché encore 1,5 s).
- **Échecs** (Brain of Cthulhu, XP-00 Hypnos) : **[validé 31/10]** le **Holographic Chessboard** (sans page) lance des
  problèmes : 3 à réussir, tirés au hasard ; mats en un contre le Brain of Cthulhu, mats en deux (plus durs) contre
  Hypnos (boss à créer). **[choix]** 45 problèmes de chaque sorte, générés par `tools/chess_puzzles` (positions tirées
  au hasard, roi en défense abrité derrière ses pions, pas plus de pièces qu'au départ ; gardées si une seule solution ;
  mats en deux : coup clé unique, silencieux, au moins deux réponses), la moitié avec les Noirs au trait ; moteur
  vérifié par les comptes « perft » de référence, et l'auto-test revérifie chaque problème. Pas de problèmes repris
  d'un site (droits) : générés par notre code. Un mauvais coup fait perdre le problème (un autre est tiré, sans
  compter) ; promotion toujours en dame ; dans un mat en deux, l'adversaire répond au hasard. Le Brain of Cthulhu et
  ses Creepers attendent pendant la partie (ils jouent). Sans boss proche : entraînement (mats en deux après le Moon
  Lord). Fabriqué à l'établi : 10 Glass, 10 bois, 1 Fallen Star. Sprite et pièces provisoires (`docs/SPRITES.md`).
  **[validé 31/10, testé]** Fonctionnement de base. Puis, à la demande de l'utilisateur :
  - **Positions possibles** dans une vraie partie sans promotion (`ChessPosition.IsPlausible`, utilisé par le générateur
    et l'auto-test) : deux fous d'un camp sur des cases de couleurs différentes (10 des 90 anciens problèmes avaient deux
    fous sur la même couleur), pas plus de pièces qu'au départ, pas de pion sur les rangées 1 et 8, rois non adjacents,
    camp qui ne joue pas hors d'échec. Les 90 problèmes ont été régénérés.
  - **Tout s'arrête** pendant une partie contre un boss : mise à jour des PNJ (boss, Creepers, autres ennemis,
    animations comprises) et des projectiles sautée, joueurs sans contrôles, immobiles, et que rien ne touche (pas
    l'invulnérabilité du jeu, qui fait clignoter le joueur).
    **[choix]** Tout le monde est figé, aussi en multijoueur (l'état de chaque joueur est envoyé à tous) ; rien n'est
    figé à l'entraînement (sans boss).
  - **Table et chaises** (sens des chaises validé le 31/10) : une table et deux chaises en bois (textures des meubles de
    Terraria) dessinées sous les pieds du joueur, par-dessus le décor (projectile `ChessTable`, sans dégâts).
    **[validé 31/10]** Mise en scène dans l'ordre : clic ; la table, la chaise du joueur, puis celle de l'adversaire
    apparaissent une par une (bruit et poussière de bois) ; le joueur glisse jusqu'à sa chaise ; l'adversaire glisse
    jusqu'à la sienne, **reculée selon la largeur de son sprite** ; poignée de main (le Creeper le plus proche, « œil »
    du Brain of Cthulhu, vient à la main du joueur ; un autre adversaire sautille face au bras tendu) ; puis le plateau.
    **[choix]** Durées : un meuble toutes les 0,25 s, joueur 1 s, adversaire 0,83 s, poignée de main 1 s (3,6 s en
    tout). **[validé 31/10]** La scène se pose à **7 blocs devant le joueur** (5 à 10 demandés), sur le premier sol
    trouvé (sinon en l'air) ; joueur et adversaire sont posés à la même hauteur, sur l'assise (12 px) ; les ennemis en
    plusieurs morceaux (Wyvern, vers) se déplacent en entier (morceaux liés par `realLife`). Rouvrir le plateau face au même adversaire réutilise la table sans reposer les meubles.
  - **[validé 31/10]** **N'importe quel PNJ à moins de 10 blocs**, **PNJ de la ville compris**, mais **pas les boss** (sauf
    le Brain of Cthulhu et, plus tard, XP-00 Hypnos, pour leur Taming) ni les morceaux de boss du Taming : même mise en
    scène et monde figé, partie d'entraînement pour le plaisir (ne fait rien). La table disparaît à la fin de la partie
    (face au Brain of Cthulhu : à la fin du combat). **[choix]** Le plus proche ; bestioles comprises.
  - **[validé 31/10]** **Personne à portée** : même mise en scène, mais à la place de l'adversaire, « Sit at the
    chessboard and play with yourself » s'affiche au-dessus de la chaise vide ; pas de poignée de main.
  - **[validé 31/10]** Plateau inutilisable avant la fin de l'**apparition** du boss : Calamity joue une animation
    d'apparition (état 0 ou 1 de son IA, cri au bout de 4 s, fin vers 7 s) ; les 2 s d'abord choisies (son Roar_0 de
    1,98 s) ne suffisaient pas, elles restent seulement si l'IA de Calamity n'est pas active. **[validé 31/10]** Plus
    d'apparition d'ennemis pendant une partie (sinon une vague arrivait à la fin) ; phrase « play with yourself » en doré (le bleu se perdait dans le ciel).
  - **[validé 31/10]** Chaise du **Brain of Cthulhu** reculée de 7,5 blocs de plus que sa largeur (son aura rouge et rose
    cachait la scène). **[choix]** 7,5 blocs, dans la fourchette de 5 à 10 demandée.
  - **[technique]** Le joueur est placé sur sa chaise avant et après le mouvement du jeu, et le décalage de marche
    (`gfxOffY`, resté figé) est remis à zéro : il apparaissait parfois au-dessus ou en dessous de la chaise.
- **The Slime God** (« Have both slime gods absorb 20 of their respective Blight Slime. Note that blight slimes will
  ignore boss zen while the Slime God is alive ») : une Ebonian Blight Slime qui touche l'Ebonian Paladin (ou une
  Crimulan contre le Crimulan Paladin) disparaît et compte pour lui ; il en faut 20 de chaque ; butin du noyau.
  Pendant la tentative, la réduction d'apparitions de Calamity est annulée pour les Blight Slimes (Corruption ou
  Crimson). À vérifier en jeu : un monde n'a qu'une corruption, il faut créer un coin de l'autre (graines ou poudres
  de l'autre corruption) pour trouver l'autre Blight Slime.
- **Brimstone Elemental** (« Have five new Town NPCs move into the brimstone crag ») : un PNJ de ville qui prend une
  maison dans la Brimstone Crag pendant la tentative compte (une fois par PNJ, un PNJ mort qui revient compte de
  nouveau ; ceux qui y vivaient au début ne comptent pas) ; il en faut 5. **[technique]** « Dans la Crag » : maison
  en enfer avec plus de 500 blocs de Brimstone Slag ou d'Infernal Suevite dans 120 × 80 blocs autour (règle de
  Calamity pour le joueur). Arrivées de PNJ contrôlées toutes les 5 s pendant la tentative (comme pour le Wall of
  Flesh).
- **Astrum Aureus** (« Use Draedon's Remote while Astrum Aureus is alive ») : utiliser le Draedon's Remote (porté, voir
  section 8) pendant qu'il est en vie l'apprivoise ; **[choix]** le remote n'appelle alors pas les boss mécaniques.
- **Leviathan and Anahita** (« Spawn 100 goldfish and allow Leviathan to kill them. Spawning a goldfish during the fight
  will cause Leviathan to awaken early ») : un Goldfish (relâché, sorti d'une statue, ou qui marche sous la pluie) qui
  apparaît pendant la tentative fait appeler Leviathan par Anahita (projectile LeviathanSpawner de Calamity, comme à
  40 % de vie) ; **[choix]** un Goldfish touché par Leviathan meurt et compte ; à 100, le duo est apprivoisé.
- **Golem** (« Hit a beach ball 50 times while Golem is alive. Beachball hits by Golem will count ») : **[validé 31/10]**
  un coup = un Beach Ball qui entre en contact avec un joueur ou avec Golem (corps, tête, poings ; le ballon ignore
  les ennemis dans le jeu de base, le contact est donc détecté par notre code) ; pas de rebond ajouté. **[choix]** Au
  plus un coup par ballon toutes les demi-secondes (sinon un ballon posé contre Golem compterait en continu). Le
  ballon ne doit pas rester bloqué : pendant une tentative il ne disparaît pas, et immobile 3 s il est relancé en
  l'air. Il ne fait pas de dégâts dans le jeu de base.
- **Skeletron** (« Arm Wrestle the Old Man ») : **[validé 31/10]** mini-jeu de l'utilisateur : un cran fait des
  allers-retours sur une barre ; cliquer (ou Espace) quand il est dans la zone fait avancer le bras de fer de 5, de 10
  dans la zone ×2 (deux fois plus étroite, au milieu) ; l'Old Man tire de 1 toutes les demi-secondes. **[choix]** Gagné
  à +50, perdu à -50 (on peut recommencer) ; 1/3 s sans recliquer après chaque clic (sinon cliquer en continu gagne à
  coup sûr), un clic raté ne coûte rien d'autre ; après chaque coup réussi, la zone change de place et le cran accélère
  de 5 % (jusqu'à ×2) ; zone large de 20 % de la barre, cran qui la traverse en 1 s au départ. « Going down 3 options,
  permanently revealing it » : le bouton « Arm Wrestle » apparaît à la 3e conversation avec l'Old Man, pour toujours
  (par personnage). Gagner fait apparaître Skeletron comme la malédiction (l'Old Man disparaît), apprivoisé aussitôt :
  donjon ouvert, Clothier, à toute heure.
- **The Fabricational Quartet** (Exo Mechs) : **[validé 31/10]** « File Draedons Taxes » : pendant le combat seulement,
  le Tax Collector a un second bouton « File Draedon's taxes » qui fait payer 1 platine (texte de dialogue changé
  aussi) ; **[technique]** tModLoader ne permet de changer les boutons que des PNJ du mod : détour sur
  `NPCLoader.SetChatButtons`. Le butin tombe du mech qui se bat (Thanatos, Ares ou Apollo).
- **Supreme Calamitas** : **[validé 31/10]** si tous les autres boss apprivoisables sont apprivoisés dans ce monde, sa
  vie baisse d'elle-même tant qu'on ne la touche pas (**[choix]** de 100 % à 5 % en 5 min ; message « press Alt+F4 »
  à 5 %). Quitter le jeu à ce moment (alt-f4, ou Save & Exit) l'apprivoise : au chargement suivant du monde, elle
  apparaît et est apprivoisée aussitôt (butin, Brimstone Witch). **[technique]** Le départ est noté dans
  `CalamityFandom_SupremeCalamitasTamed.txt` (dossier de sauvegarde de Terraria, avec l'identifiant du monde) dès les
  5 %, effacé si le combat finit autrement (coup, mort, départ du boss). À tester : ses phases (frères, Sepulcher)
  quand sa vie baisse sans dégâts.
- **Soothing** : le Zoologist vend « Soothe: <boss> » pour chaque boss inapprivoisable, un par jour (remis à l'aube).
  **[validé 31/10]** Après un achat, toutes les offres disparaissent aussitôt de la boutique ouverte, jusqu'à l'aube.
  **[validé 31/10, à revoir en test]** Prix (la page n'en donne pas) : 2 or avant le Hardmode, 10 or en Hardmode,
  50 or après le Moon Lord.

## 6. Matériaux générés (`tools/gen_items.py`)

- **[choix]** Portée : pages absentes de Calamity de type Crafting material / Bar / Soul, plus les « Block » qui servent
  d'ingrédient dans une recette (les barres sont des blocs sur le wiki). 218 objets.
- **[choix]** Barres et blocs **non posables** pour l'instant (pas de tuiles).
- **[choix]** Pile = champ `stack` (9999 par défaut) ; objet de recherche (Journey) : 25.
- **[choix]** Animation : frames identiques successives fusionnées, vitesse tirée du GIF du wiki ; les matériaux animés
  flottent au sol comme les âmes.
- **[choix]** Un matériau dont le nom existe déjà en vanilla n'est pas créé.
- **[choix]** (24/10) Type « Energy Source » (Char Matter) traité comme un matériau simple.
- **[choix]** (24/10) **Ailes** du wiki générées (11, `WikiWings`) : stats de l'infobulle ; vitesse verticale Average/Good/
  Great/Excellent = réglages choisis ; image portée = la pose unique du wiki répétée (pas de battement) ; Bellwings sans image
  portée (invisible). Bonus d'armure de set et phrases d'ambiance non traduits.
- **[technique]** (28/10) Les images « (equipped) » du wiki montrent le personnage avec ses ailes : `gen_items.py` l'efface
  (palette d'un personnage de référence, moyenne des images du wiki, autour de sa position retrouvée) et recentre l'image
  sur le point d'accroche des ailes de Terraria (9 px derrière le centre du joueur, 19 px au-dessus du sol).
- **[choix]** (24/10) **Aliments** générés comme les matériaux : potion du wiki dont le buff est Well Fed / Plenty Satisfied /
  Exquisitely Stuffed, avec la durée de l'infobox (11 : Titan Finger, Clam Chowder, Cheese, Crimtato, Yharic Delight...).
  Leurs effets en plus écrits en prose (Yharic Delight « Instantly heals the user to full health ») ne sont pas encore faits.
- **[technique]** (28/10) Aliments : la ligne « Increases life regeneration » des infobulles du wiki est retirée, Terraria
  l'ajoute lui-même aux aliments en Expert (doublon vu en jeu sur Clam Chowder et Crimtato).
- **[validé 22/10]** **Yharim Bar géant au sol** (x16, d'après l'image « The item in-game » de sa page : ~480 px de large
  pour un sprite de 30), **dans les deux modes**, zone de ramassage comprise (hitbox x16). Taille normale dans
  l'inventaire. Données : `WORLD_SCALE` dans `tools/gen_items.py` → `worldScale` de `WikiData/items.json`.
  Au sol, version détaillée détourée par l'utilisateur dans l'image du wiki (`wiki_sprites_custom/Yharim Bar (world).png`,
  ramenée à 480×384) ; sans elle, le sprite normal agrandi.
  **[technique]** Un objet si grand qui tombe dans un tunnel étroit peut rester coincé dans les blocs.
- **[validé 21/10]** Sprite absent ou inutilisable → demandé à l'utilisateur (`docs/SPRITES.md`). Provisoire en attendant :
  « Mars Bars » (photo réduite à 90×70).

- **[choix]** (31/10) Un « Block » du wiki est aussi généré comme matériau s'il est dans le butin du wiki (Antlion Ore,
  Angelinite Ore, Sallowrack...), sauf s'il est seulement historique (Frigid Bar, « Historical content »).
- **[choix]** (31/10) **Matériaux qui se posent** (`Content/Tiles/WikiTile.cs`, `Assets/WikiTiles/`) : les matériaux
  « Block » dont le wiki montre le bloc posé (image « (placed) », 3 × 3 blocs) se posent : 47 (44 blocs, 3 barres :
  Flahium, Omnicidal Sludge, Verdantium). Texture = bloc du milieu de cette image ; les barres sont des tuiles 1 × 1
  posées comme les barres de métal du jeu (brillantes). Minerais (« Ore », « Slag », « Cluster ») visibles au
  Spelunker et au détecteur de métaux ; pas de pioche minimale (rien n'est généré dans le monde). Les 22 autres
  « Block » (Alloy Bar, Yharim Bar...) n'ont pas d'image posée sur le wiki : ils restent des matériaux (faits le 24/12, voir « Matériaux « placeable » »).
- **[choix]** (04/12) **Bordures des blocs posés** (`tools/gen_items.py`, `build_tile`) : la planche de chaque bloc est
  recomposée depuis l'image 3 × 3 du wiki, qui montre les vrais coins et bords : chaque case de la planche standard de
  Terraria est faite de quatre quarts de 8 px, pris au bloc de l'image qui a les mêmes côtés exposés (coin, bord ou
  milieu). Les blocs seuls, colonnes, lignes et trous ont donc leurs bordures. Une seule variante par case (l'image n'en
  montre qu'une) ; les motifs qui couvrent les 3 × 3 blocs (Aeroplate, Chaotic Brick) se répètent par quarts ; pas de
  coins intérieurs ni de fusion avec la terre (cases du bloc du milieu).
- **[choix]** (04/12) **Bordures des murs** (`build_wall`) : même méthode avec l'image « (placed) » des murs (n × n murs
  et leur débord de 8 px autour : 3 × 3, ou 2 × 2 pour Reinforced Acidplate ; Chaotic Brick Wall, 64 × 62, complétée
  au milieu) : chaque case de 32 px (même disposition que les blocs) est faite de quatre quarts pris au mur de l'image
  qui a le même côté exposé, le débord n'étant gardé que vers l'air (vers un voisin, c'est lui qui se dessine), comme les
  planches de murs de Terraria et de Calamity. Couleur de carte = moyenne de l'intérieur de l'image (les 8 murs).

- **[choix]** (02/11) **Murs du wiki** (`Content/Tiles/WikiWall.cs`, `Assets/WikiWalls/`) : tout mur dont le wiki montre
  l'image « (placed) » devient un objet qui pose un mur (8 : Abandoned Bronze Wall, Aeroplate Wall, Chaotic Brick Wall, Mossy Gravel Wall,
  Reinforced Acidplate, Freezeplate, Noctiplate et Redplate Wall). Bordures : voir « Bordures des murs » (04/12). Mossy Gravel Wall n'a pas d'icône d'objet sur
  le wiki : carré de 24 px pris au milieu du mur posé.
- **Minerais générés par le monde** (22/12, `Common/World/WikiOres.cs`, dans tous les modes) : les pages disaient où et quand, rien ne les
  générait. Une seule fois par monde, dès que le boss est vaincu ou apprivoisé, y compris dans un monde où il l'était déjà ; un minerai par
  seconde au plus ; message dans le chat **[choix]** ; seuls des blocs naturels sont remplacés.
  - Dès le début : Arsenic Ore (Donjon), Silicon Ore (Océan, Sulphurous Sea). Desert Scourge : Victide (Désert). Calamitas : Catastrophe
    Clay (Brimstone Crag). Duke Fishron : Verdantium (Jungle, Brinerack du Baron Strait). Ravager : Life (Cavernes, grandes poches rares).
    Moon Lord : Elemental (terre de la surface, hauteur 420 au plus). Providence : Bloodstone (cendre des Enfers) et Angelinite (îles
    flottantes). Signus : Debris (Enfers). Polterghast : Haunted (briques du Donjon). Umbrus : Shadowspec (Enfers).
  - Meld Ore : autour de chaque Celestial Pillar, à chaque Lunar Events **[choix]** (60 blocs de chaque côté, 25 de profondeur).
  - **[choix]** Nombre et taille des filons (les pages n'en donnent pas) : table du fichier, proportionnelle à la taille du monde.
  - Pioche minimale : `pickreq` de la page ; Catastrophe Clay 180 (Adamantite Pickaxe). Life et Shadowspec résistent aux explosifs ; Life brille.
  - TODO : Aegisalt, Ferozium et Violium (boss Fatal Circuit), Natrisodic Cluster (Sodis), Thorium (Stained Mountains), Stiriatic (Abyssphere,
    couche 3) attendent leur boss ou leur biome.
- **Sources écrites en prose** (22/12, `Common/World/WikiSources.cs`, dans tous les modes) :
  - Grimesand : îles flottantes, dès qu'un Shadow Orb ou un Crimson Heart est brisé (`WikiOres`, avec message **[choix]**), et Corrupt Crates.
    Un ennemi qui le touche meurt sur le coup (particules violettes) ; 10 % : une pièce de Fearmonger armor au hasard. **[choix]** Exclus : boss,
    parties de boss et segments, invocations sans valeur, PNJ, petits animaux. Le butin normal de l'ennemi tombe aussi.
  - Shadow Scale jetée sur du Grimesand = The Hive Mind ; Tissue Sample = The Perforators (une unité consommée, n'importe quel biome).
  - La Fearmonger armor garde aussi la recette de Calamity **[choix]**.
  - Exoplasm : une Bottle utilisée sur un bloc touché par une boule de plasma d'Ares ; **[choix]** 10 s, 1 par bloc, 2 blocs autour de l'impact.
  - Eternal Pillow : prise « very rare » de la Sulphurous Sea après Providence, 1 chance sur 4 **[choix]** (« a chance »).
  - Esserfish : 60 % des prises dans le Sky Abyss après Umbrus. Disgusting Seawater : filet sur un Microbial Cluster.
  - Unpurified Gel : 15 à 20 par King Slime **[choix]** (la page ne donne pas de quantité). Shattered Message Block : Pandora en Revengeance.
  - Meld Chip Ice Cream : 3 %, ennemis tués près d'un Celestial Pillar. Recettes de Calamity Sword, Calamitous Orbit et Wakasagihime : elles
    étaient dans un modèle ({{Crafting recipe}}) que les outils ne lisaient pas, reportées dans les registres.

### Sources de quatre matériaux et d'une arme (22/12, dans tous les modes)

- **Reclaimed Flah** (`Common/World/CodebreakerFlah.cs`) : comme la page, un Desolate Flah dans la case à schéma d'un Codebreaker complet
  (les 5 pièces) + 5000 cellules = 3. **[technique]** Un seul Flah à la fois ; 15 s, la durée de Calamity avec l'Auric Quantum Cooling Cell.
- **Char Matter** (`Common/World/CharMatterBurning.cs`) : la page donne deux quantités sans dire comment. **[choix]** « Burning » = jeté dans la
  lave, il ressort ; « collecting » = recette à la Furnace, 1 bois → 1. Objet « en bois » = une recette faite seulement de bois.
- **Crimtato** : **[choix]** 1 tige de Blood Corn sur 50 (« rarely found growing »).
- **Voidwave Ink** : la page dit Voidstone + Laceline. **[choix]** 5 + 1 à la Draedon's Forge (station de la Voidant Substance). Le Voidwave
  Squid n'a pas de page : pas créé.
- **Skyalcon Spallation** : recette vide sur la page. **[choix]** Calamari's Lament (dont elle est l'amélioration) + 1 Miracle Matter, Draedon's Forge.

## 7. Butin (`tools/gen_loot.py`, `Common/WikiData/WikiLoot.cs`)

- **[choix]** Additif : seuls les objets que le PNJ ne lâche pas déjà sont ajoutés ; chances existantes inchangées en Calamity++ ; en Full Fandom, voir « Chances de la page » plus bas.
  **[validé 21/10]** En Full Fandom, les drops du jeu absents de la page sont en plus retirés.
- **[choix]** (24/12) Chance et quantité : celles du mode normal, et celles de l'Expert quand la page les donne (`{{dv}}`), pour les ennemis
  comme pour les boss (avant : ennemis au mode normal seulement). Deux modes.
- **[choix]** (24/12) **Chances de la page** : en Full Fandom, un objet que Calamity donne déjà prend la chance et la quantité de la page (65 butins,
  liste dans `reports/drops.md`) ; une condition du jeu (après Plantera...) reste. Pas touchés : ennemis du mod, objets cités deux fois,
  pages de variantes (Phantom Spirit, Plague Charger), tirages groupés de Calamity (Slag Magnum et Earthen Pike : 53 % au lieu de 25 %).
- **[choix]** (24/12) **Boss et sacs** : même règle en Full Fandom (`UsePageRatesOfBoss`, 60 lignes environ). Les matériaux reviennent aux quantités de
  2022, celles des recettes du wiki : 2-3 Twisting Nether au lieu de 10-12, 6-9 Living Shard au lieu de 30-40. Calamity++ garde celles de Calamity.
  La page « Treasure Bag » s'applique d'abord au sac, puis la page du boss, qui a le dernier mot. Pièces d'un ensemble (Ancient God
  Slayer) et armes tirées ensemble : inchangées. Pages de boss, d'objets et Treasure Bag : `{{mode|page|jeu en Calamity++}}`.
- **[technique]** Pas suivis : Rose Stone (tirage groupé) et les armes que la page donne par 30-50 (Hardened Honeycomb, Tooth Ball, Rot Ball) : un seul
  exemplaire en jeu, elles ne se consomment plus. (Suivies depuis le 24/12 en Full Fandom : « Piles d'armes de lancer ».)
- **[choix]** (24/12) « At least one of the following N weapons will always drop » : chaque arme a sa chance, et une au moins tombe (règle de Calamity).
  Avant : une seule, toujours. Si une seule arme du groupe existe dans le mod (Goozma, Olistene), elle tombe à chaque fois.
- **[choix]** (24/12) « The following three items will always drop together » : un seul tirage pour tout l'ensemble (Ceasing Void, Sigmund, Calamitas,
  Evil Animatronic). Avant : la première pièce seule.
- **[choix]** (24/12) Page d'objet et page d'ennemi en désaccord : celle de l'ennemi gagne, c'est elle qui est appliquée ; pages d'objets corrigées
  (15, dont Giant Pearl 66,67 %, Tree-Crown Wings et Spectral Veil 100 %). `tools/check_drops.py` liste les écarts qui restent.
- **[choix]** Conditions écrites en note (`{{item|X|note=(After defeating Golem)}}`) : appliquées quand le jeu sait les
  vérifier (`tools/gen_loot.py` → `parse_condition`, `Common/WikiData/WikiLootCondition.cs`) : boss vaincus (vanilla et
  Calamity ; « Hardmode » = Wall of Flesh, « Godseeker Mode » = Moon Lord, « Calamitas » = le clone), biome du joueur
  (Sunken Sea, Space, Jungle, Underworld, Ice), premier kill (compteur du bestiaire, qui compte le kill avant le butin).
  Les autres (boss inventés comme The Starborn Moth, « While supercharged », « Tiers 2 & 3 », « Pacifist Drop »...)
  restent non appliquées. Un drop à condition dans un groupe « One of... » : non appliqué.
  **[choix]** (retour de test du 22/10) Quand le jeu donne déjà l'objet avec une autre condition (Devil Fish : Depth
  Cells après Leviathan dans Calamity, après Calamitas sur le wiki ; Abyss Ore après Golem sans texte), la version du
  wiki remplace la règle du jeu, si cette règle ne donne que cet objet. Dans les deux modes (valeur propre au wiki).
  **[technique]** Lignes `custom` : la quantité écrite après le modèle (« {{item|Depth Cells|...}} (1-2) ») est lue ; un
  objet cité sous deux noms (Scoria Ore / Abyss Ore) n'est plus compté deux fois.
- **[technique]** Valeurs de dégâts du wiki entre 0 et 1 (Stormjaw Staff 0,1) arrondies à 1 : à 0, l'arme ne fait plus
  rien et l'infobulle se dérègle (test du 23/10).
- **[technique]** Premier kill et biome ne se vérifient pas à l'ouverture d'un sac : ces drops tombent directement en
  Expert, même en Calamity++.
- **[choix]** (remarque de l'utilisateur, 22/10) Une condition écrite `| Objet|note=(...)|...` **hors** d'un `{{item}}` est
  un paramètre nommé de l'infobox que le modèle n'affiche pas : sur le wiki affiché il n'y a pas de condition, le drop
  s'applique. Un seul cas : **Abyss Bar** du Desert Scourge (« Post-Golem » invisible), donc 3-8 Abyss Bar dès le
  premier Desert Scourge, dans les deux modes (valeur propre au wiki). Les 210 autres conditions sont dans des
  `{{item|...|note=...}}`, affichées, et restent non appliquées.
- **[technique]** Anciens noms d'objets dans le butin (« Victory Shard » sur la page Treasure Bag) : redirections du
  wiki puis renommages du glossaire (→ Conquest Fragment).
- **[validé 22/10]** Boss en Expert (le wiki se contredit : la page du boss donne des quantités Expert `{{dv}}` sans
  citer de sac, la page « Treasure Bag » donne un autre contenu) :
  - **Calamity++** : le sac reçoit les drops de la page du boss (quantités/chances Expert) et ce que liste la page
    Treasure Bag, en plus de son contenu actuel ;
  - **Full Fandom** : les drops de la page du boss tombent aussi **directement** en Expert (quantités Expert), et le sac
    reste. **[choix]** Son contenu = la section de la page Treasure Bag seulement (le reste du sac est retiré, même
    règle que le butin des PNJ).
  En mode normal, rien ne change : drops de la page du boss, directement.
- **[choix]** Infobox « item drops » des **pages d'objets** (« Twisted Tendril : Wall of Flesh 3-5 100 % ») : ajoutées au
  butin du PNJ quand sa page ne les cite pas (322 drops), même règles (conditions entre parenthèses, Expert, sacs).
  Un PNJ connu **seulement** par ces infobox (Wall of Flesh, Plantera, Zombie...) n'est jamais vidé en Full Fandom :
  ces pages ne listent pas tout son butin. Sources génériques (« any Jungle enemy », « Any Boss ») : pas encore
  appliquées (27). Un nom partagé par plusieurs PNJ (Zombie) : le drop va à une seule variante, celle qui a déjà le plus
  de butin.
- **[choix]** Boss sans sac (mini-boss) : les drops du wiki tombent directement en Expert aussi, dans les deux modes.
- **[technique]** « Déjà donné en normal / en Expert » se lit dans les conditions des règles du jeu (NotExpert / IsExpert).
  Le sac d'une section de la page Treasure Bag est trouvé par son nom, sinon par le boss de la section (« Treasure Coffer »).
- **[choix]** « One of the following N items » : un objet au hasard parmi le groupe, sauf si le jeu en donne déjà un.
- **[choix]** Un seul PNJ par page, celui qui a déjà le plus de butin (vers, alias) ; titres sans nom (« ??? ») ignorés.
- **[choix]** Full Fandom : le **sac au trésor** d'un boss n'est jamais retiré, même si l'infobox du boss ne le cite pas
  (Desert Scourge, Cryogen...) : la page « Treasure Bag » documente le sac de chaque boss et son contenu. Sans ça, un
  boss en Expert ne lâchait plus rien (passe 1.6).
- **[technique]** Lignes `custom` sans chance (sac, relique : « Crabulon Relic ») : objet seulement cité, ni ajouté ni
  retiré. Avant, elles étaient mal lues et avalaient la ligne suivante.
- **[technique]** Le bestiaire est recopié depuis la base de butin après nos changements (tModLoader le remplit avant
  les recettes, donc avant nos ajouts et retraits).

- **[validé 31/10]** **Abyss Bar du Desert Scourge** : la page écrit `note=(Post-Golem)`, paramètre que l'infobox
  n'affiche pas (donc pas de condition sur le wiki affiché, décision du 22/10). En Calamity++, la condition s'applique
  (« After defeating Golem ») : sinon le Taming (mener le Desert Scourge à l'océan, malgré sa vie immense) donnait des
  Abyss Bars (Scoria Bars, post-Golem) dès le début. Full Fandom inchangé. Écrit avec `{{mode}}` sur notre page.

- **[choix]** (31/10) **Sources génériques des pages d'objets** (« any Jungle enemy », « Any Boss ») : règles de butin
  globales, dans les deux modes (comme le reste du butin, additif). « Enemy » = PNJ hostile, ni boss, ni de statue, ni
  bestiole ; « Boss » = boss ; le lieu est le biome du joueur au moment du kill (Blood Moon : l'événement). 15
  appliquées (14 en jeu : le Cent Striker n'existe pas encore) : essences réactives (10 %), Cent Striker (surface,
  0,5 %), Conquest Fragment (un par boss : les anciens
  Victory Shards, qui servent aux objets de lore). Laissées de côté (`reports/loot.md`) : lieux et événements inventés
  (Exosphere, Pot of Pain, Sky Abyss, vagues, Hydrabots), « Any Boss in Revengeance Mode » pour Laudanum, Stress Pills
  et Heart of Darkness (déjà dans les sacs de Calamity, comme l'explique leur page), Catarachedrae (« Hive Mind ou
  Perforators », et objet absent). **[technique]** Pas affichées dans le bestiaire (chaque fiche les listerait).
  **[technique]** Correctif du 31/10 (4000 Noctic Reactive Essences et 1100 Conquest Fragments signalés) : les
  arguments de `ItemDropRule.ByCondition` étaient dans le mauvais ordre (le dénominateur vient avant les quantités) :
  chaque règle générique tombait à 100 %, en 1 à 1000 exemplaires (1 à 10 000 pour le Conquest Fragment). Arguments
  nommés désormais, et l'auto-test vérifie quantités et chances. Autre correctif du même jour : chaque segment d'un ver passe
  par la distribution du butin à sa mort, et Calamity marque « boss » les segments de ses vers boss (Desert Scourge,
  Devourer of Gods, Storm Weaver, Astrum Deus) : un Conquest Fragment par segment, et une chance d'essence réactive par
  segment des vers ennemis. Désormais : jamais les segments (`realLife` vers un autre PNJ) ; « Any Boss » une seule
  fois par combat, au dernier boss qui meurt (Twins, Gardiens, Exo Mechs : un seul), et pas en plus quand la fiche du
  boss donne déjà l'objet (Desert Scourge : un seul fragment) ; « any enemy » exclut aussi les morceaux et serviteurs
  de boss (rangés avec le boss dans le bestiaire, ou parties d'un boss du Taming : Creepers, Perforators...).

- **[choix]** (31/10) **Variantes d'un même nom** (Zombie, Demon Eye...) : le butin d'une page va à toutes les variantes
  qui portent ce nom (5 pages : Zombie 14 variantes, Demon Eye 8, Plague Charger, Necromancer, Crimson Slime Spawn),
  quand ce sont des PNJ
  indépendants : ni boss, ni segments (dontCountMe, IA de ver), et sans compter les parties cachées du bestiaire
  (segment du Bobbit Worm, lanterne du Profaned Energy, et par prudence les variantes cachées comme le Goldfish qui
  marche), qui feraient tomber le butin deux fois. Sinon, un seul PNJ
  (celui qui a déjà le plus de butin, puis pas un segment). Liste : `reports/loot_applied.md`.

- **[choix]** (20/11) Chances écrites en modèle de difficulté sur les pages d'objets (« {{expert|5%}} »,
  « {{revengeance|100%}} », « {{death|10%}} », « {{malice|100%}} ») : la chance devient une condition de difficulté
  (Expert, Revengeance, Death). Malice n'existe plus dans Calamity 2.2.2 : comptée comme Death. Avant, ces lignes étaient
  laissées de côté (`reports/loot.md`) ; 32 drops lus en plus, la plupart pour des objets pas encore faits.

- **[choix]** (04/12) **PNJ nommés autrement en jeu** (`tools/glossary.json` → `npcAliases`, lu par `gen_elements.py`
  puis `gen_loot.py`) : Goblin Summoner = Goblin Warlock (nom de Terraria 1.4.4 : Burning Strife et The First
  Shadowflame ne tombaient pas) ; pages de groupe → le PNJ qui porte le butin dans Calamity : Profaned Guardians =
  Guardian Commander, The Perforators = The Perforator Hive ; Supreme Catastrophe = Catastrophe. Pas faits : Sad / Angry / Happy
  Phantom Spirit (un seul Phantom Spirit en jeu). La liste des PNJ introuvables est maintenant dans
  `reports/loot_applied.md`. Conséquence en Full Fandom : la règle « drops hors wiki retirés » s'applique aussi à ces
  PNJ (4 drops de plus retirés).
- **[choix]** (04/12) **Noms vandalisés des boss officiels** dans les infobox (The Slime God : « Red mothafucka » =
  Crimulan Slime God, « Why He Ourple » = Ebonian Slime God, « Slime LOSER » = The Slime God (noyau) ; Calamitas :
  « Spazmatyzm 2.0 » = Cataclysm) : leurs éléments s'appliquent par `npcAliases`. Les boss gardent leur nom en jeu (un
  renommage serait à décider avec toi). **[technique]** Alias `class:Mod/Classe`, prioritaire sur le nom : les frères de
  Calamitas et ceux de Supreme Calamitas s'appellent tous « Cataclysm » / « Catastrophe » en jeu ; chacun prend
  maintenant les éléments (et le butin) de sa propre page (avant, « Supreme Cataclysm / Catastrophe » touchaient les
  quatre par le nom).
- **[technique]** (04/12) Éléments : les alias manuels du glossaire (`aliases`, nom du wiki → nom en jeu) servent aussi
  dans ce sens pour les pages d'objets officiels (avant, seulement à l'envers) : la Genesis de Calamity reçoit les
  éléments de la page « Genisis » (Magic).
- **[choix]** (04/12) **The Magnificent Lightning Avian** : sa page liste « Magnificent Lightning Avian Mask / Trophy » et
  « The Magnificent Lightning Avian (Lore) », sans pages ; ce sont les Dragonfolly Mask / Trophy et le lore « The
  Dragonfolly » (le boss seul a changé de nom, `nameOnly`) : alias dans `glossary.json` → `aliases`. Avant, introuvables,
  ces trois drops étaient retirés en Full Fandom.
- **[choix]** (04/12) **Boss en plusieurs PNJ** (`tools/glossary.json` → `lastStanding`) : The Twins (Retinazer,
  Spazmatism) et Leviathan and Anahita (The Leviathan, Anahita). Le butin de la page est ajouté aux deux PNJ, chaque drop
  conditionné à « aucun autre PNJ du groupe en vie » (`LastStandingCondition`, comme MissingTwin de Terraria et
  `LastAnLStanding` de Calamity) : il tombe une seule fois, sur le dernier tué. Le sac au trésor reste celui du jeu. En Full Fandom, les drops du Leviathan et d'Anahita absents de
  la page sont retirés comme ailleurs (6 de plus) ; The Twins n'a pas de page (butin tiré des pages d'objets) : rien retiré.

- (11/12) Butin du Cyber Draedon : « Encrypted Schematic (Hell) » et « Schematic » (Sunken Sea) renvoyaient à la page
  Schematics ; ce sont les schémas de Calamity « Encrypted Schematic (Underworld) » et « Schematic (Sunken Sea) »
  (`tools/glossary.json` → aliases). « God Slayer Helm » (Sigmund, 5 %) reste introuvable : la page God Slayer armor a
  trois casques, aucun ne porte ce nom.
- **[technique]** (12/12) Quantités bornées à 2 147 483 647 (entier 32 bits) par `gen_loot.py` : la page Amazon Prime
  (22 milliards de Delicious Meat en Expert) empêchait le mod de se charger. `tools/selftest.py` refuse désormais de
  lancer le serveur si un fichier de `WikiData/` contient un entier trop grand.
- **[technique 22/12]** **Butins des pages d'objets perdus** : la page de boss « ??? » a un titre sans lettre ni chiffre, et toute source
  sans page de butin lui était attribuée (151 butins ignorés en jeu). Corrigé dans `gen_loot.py`, avec un contrôle qui arrête le script si
  cela revient. Les cases à plusieurs ennemis (`[[Arapaima]]<br/>[[Spiked Jungle Slime]]`) sont découpées ; une parenthèse seule sur sa
  ligne vaut pour les ennemis qui la précèdent. Résultat : environ 140 butins de plus, dont Yharim Bar (Exo Mechs, Hypnos, Supreme
  Calamitas), Murky Paste, Essence of Rend, Shock Grenade. Chances jusqu'à 0,001 % (Oil Bottle).
- **[choix 22/12]** Exo Mechs : seuls les butins des pages d'objets s'ajoutent, au dernier des trois en vie ; le tableau de la page The
  Fabricational Quartet n'est toujours pas appliqué (le jeu garde le butin de Calamity, y compris en Full Fandom).
- **[choix 22/12]** Catastrophe, Cataclysm et les Primordial Spawns ont leur propre butin, même si leur titre redirige vers la page de leur
  boss. « All Sky Abyss enemies » = tout ennemi tué quand le joueur est dans le Sky Abyss.
- **[technique 22/12]** `tools/check_sources.py` liste les objets qu'on ne peut pas obtenir en jeu (`reports/sources.md`).
- **Caisses de pêche** (22/12, `tools/crate_loot.py`, `WikiLoot.ApplyCrates`, dans les deux modes) : Calamity a vidé ces caisses après 2022, les
  pages Crates, Astral / Brimstone / Sunken / Abyssal Crate les décrivent toujours. On ajoute ce que la caisse ne donne pas déjà, avec sa condition ;
  rien n'est retiré, même en Full Fandom (la page Crates ne liste que les ajouts de Calamity) **[choix]**.
  - **[choix]** Un tableau vaut pour la caisse de base et pour sa version Hardmode (Corrupt et Defiled, Monolith et Astral...), créée après le wiki.
  - **[technique]** Une chance commune à plusieurs objets donnés à l'unité (« 10 % » sur 7 armes) = un seul d'entre eux, comme dans le code de
    Calamity de 2022. Matériaux et potions : un tirage chacun.
  - T1 Acid Rain = pluie acide vaincue après Eye of Cthulhu, T2 = après Aquatic Scourge. Dragonfruit : Wyvern en vie n'importe où dans le monde.

## 8. Contenu créé ou porté

### Tests en jeu des portages (`docs/TESTS.md`, `tools/legacy_risks.py`)
- **[validé 19/11]** Le contenu porté du vieux Calamity n'est plus testé objet par objet : un test rapide par lot (l'objet
  apparaît, s'utilise, son effet se déclenche, rien ne plante). Test détaillé seulement pour deux cas : le portage
  réutilise un projectile ou une classe de base de Calamity 2.2.2 qui a changé depuis sa version d'origine (liste
  générée), ou son comportement a été changé d'après la page (liste tenue à la main dans TESTS.md).
- **[technique]** `legacy_risks.py` : pour chaque classe « /// Wiki : » d'un fichier « Adapté de Calamity », classes de
  Calamity atteintes (projectiles et classes de base seulement, sur deux niveaux de nos classes), lignes changées dans
  leur fichier entre le commit d'origine (en-tête, sinon 2.0.1.005) et 2.2.2, sans les textes, `using` et commentaires ;
  à risque au-delà de 8 lignes. Les debuffs et PNJ de Calamity ne comptent pas : on veut leur version actuelle (même
  debuff partout dans le jeu, un PNJ cité n'est qu'une condition). Les portages déjà validés en jeu sont retirés de la
  liste à la main.
- **[choix 21/12]** Revue à la main des 41 portages « à risque » (diff de chaque classe de Calamity entre 2.0.1.005 et
  2.2.2) : verdict par classe dans `REVIEWED` de `legacy_risks.py`, qui range les portages entièrement revus dans une
  section « Revus ». La plupart des écarts étaient de l'API, de la mise en forme, ou des debuffs déjà remis par
  `LegacyHitDebuff`. Trois debuffs de la page que Calamity 2.2.2 n'inflige plus ont été remis : l'aura de la frappe
  furtive de la Shock Grenade (Electrified 3 s au lieu de 1 s), les âmes de la Soul Edge (Crush Depth 3 / 2 / 1 s pour la
  grande, la moyenne et la petite). Gardés tels quels, la page n'en disant rien : l'explosion des âmes de la Soul Edge à
  leur mort et leur guidage (refaites pour le Void Edge), Holy Flames 3 s des tirs de la tourelle de l'Energy Staff,
  Hellfire au lieu de On Fire! sur les éclats furtifs des Latcher Mines, le tir de la Magna Striker (le même que l'Opal
  Striker de 2.2.2). Restent à voir en jeu : le sbire de la Seabound Staff (Brittle Star de 2.2.2 : orbite puis charges,
  se brise après 3 coups ; la page : suit le joueur et attaque par petites charges) et l'alignement des cinq lances portées
  avec le nouveau dessin de `BaseSpearProjectile` (TESTS.md, section 239).

### Zweihandromeda (`Content/Items/Weapons/Melee/`)
- **[validé 21/10]** « Back and forth pattern » : un coup vers le bas, le même vers le haut, en alternance.
- **[choix]** Coup orienté vers le curseur, arc de ~220° (±1,9 rad), accélération puis ralentissement ; épée tenue par le
  bas de la poignée (point (14, 216) du sprite), validé visuellement ; zone de dégâts = toute la lame (~306 px, 40 px
  de large) ; un ennemi n'est touché qu'une fois par coup ; traînée bleue.
- **[choix]** « Summons fallen stars from the sky on a successful attack » : 2 **Stratus Stars** par ennemi touché,
  demi-dégâts, qui tombent de 800 px au-dessus de la cible (±200 px), vitesse 22, traversent les blocs, Moon Burnt 3 s.
- **[technique]** Le swing vanilla place un sprite de 232×230 loin de la main : projectile tenu à la place.

### Night's Gaze (`Content/Legacy/`)
- **[choix]** Code de Calamity 2.0.1.005, valeurs du wiki là où elles diffèrent : `use` 19, vente 26 or, Moon Burnt 5 s
  sur la lance (l'ancien code utilisait le temps de vie restant du projectile).

### Meatmetal Sans (page « Ravager », `Common/NPCs/MeatmetalSans.cs`)
- **[validé 21/10]** 1 PV « à la Sans » dans tous les modes, avec sa mécanique.
- **[choix]** Version minimale : 23 PV (= 23 coups, 12 + 10 + 1 de la page), chaque coup retire 1 PV, défense 0, attaques
  (contact, projectiles, piliers) à 1 dégât exactement + Poisoned 5 s.
- **[choix 28/10]** Après chaque coup compté : « MISS » au lieu des dégâts, le joueur est projeté loin de Sans (vitesse
  12, le « BDSM » de la page), puis 1,5 s d'esquive (0,5 s était trop court au test). Les debuffs et les coups qui ne
  passent pas par une attaque (dégâts directs) ne comptent pas. Tête, griffes et jambes ne sont plus créées (la barre de
  vie de Calamity les comptait : 21 023). La barre « vanilla » propre au Ravager (qui ajoute toujours la vie des 5
  parties) est remplacée par la barre standard du jeu.
- **[validé 28/10]** Sprites du wiki dans **les deux modes** : Sans (`MeatmetalPhase1.png`) pour les 12 premiers coups,
  puis le Ravager refait (`Ravaj-removebg-preview.png`) pour les suivants (`Assets/Bosses/`). Taille (28/10) : Sans
  réduit à x0,35 (presque taille humaine, demandé), le Ravager refait à x0,64 (x0,8 puis encore x0,8, tests du 28/10). Hitbox de 40 x 60
  en phase 1 (celle du Ravager en phase 2) ; au 12e coup, Sans se téléporte 600 px à l'opposé du joueur (la page dit
  qu'il se téléporte pour s'éloigner, sans distance). [technique] Jambes, tête et lueur que le corps de Calamity dessine
  lui-même sont remplacées par une texture vide pendant son dessin. [technique] Le 1 dégât est fixé après la réduction de dégâts de Calamity, qui
  le faisait tomber à 0. Pas encore fait : ignorer
  l'invincibilité du joueur, os, Gaster Blasters, écran noir, Handheld Tank (`docs/ROADMAP.md`).

### Meatmetal Sans : attaques (04/12, `Common/NPCs/MeatmetalSansFight.cs`)

Page Ravager, Attacks (attaques régulières). Full Fandom seulement (décision en attente) : l'IA du Ravager de Calamity
ne tourne plus, Sans reste sur place (gravité normale) ; Calamity++ garde la version minimale.
- **[choix]** Fréquences (« every few seconds ») : os du sol toutes les 3 s (1,7 s en phase 2), dont 20 % (50 % en phase 2)
  précédés d'un lancer BDSM (vitesse 18 dans une des 4 directions, 2 s au plus, puis os depuis la surface touchée) ;
  rouages toutes les 4 s (2,5 s), lasers ou boules de feu (1 sur 3) toutes les 2,7 s (1,8 s) ; os géant toutes les 15 s ;
  3 os de métal toutes les 3,3 s ; premier Gaster Blaster après 5 s. Marques « ! » 1 s, rangée de 9 os de 110 px.
- **[choix]** Lasers : bordeaux = 1 chance sur 2 de suivre la règle du bleu, sinon inoffensif ; vert forêt = 1 chance sur 2
  de toucher toujours, sinon règle de l'orange ; marron = une des quatre règles ; « bouger » = vitesse > 0,5. En phase 2,
  la règle est celle d'une couleur tirée à part (la couleur affichée ne dit plus rien).
- **[choix]** « ignore the player's invulnerability frames » : après un coup de ces attaques, l'invincibilité tombe à 6 images.
- **[choix]** BDSM (buff Blue Dyed Soul Mode) : pas de vol, d'ailes ni de monture, gravité x1,5, tant que dure le lancer.
- **[choix]** Gaster Blaster : tête de Skeletron du jeu en attendant un sprite (docs/SPRITES.md), placée à 24 cases (33 pour
  un grand) du joueur ; rayon de 3000 px. Os dessinés en blanc (rectangles), Metal Cog = Cog du jeu, boules de feu du jeu.
- **[choix]** Téléportation de la phase 2 : au sol, jusqu'à 56 cases à gauche ou à droite du joueur.
- Pas encore faits (lots suivants) : attaques spéciales (boîtes, plateformes), dialogues après chaque coup et Listening,
  Aichmomania, phase 1.5 (discours, épargner, trahison et messages de mort), Megalovania.

### Meatmetal Sans : dialogues et phase 1.5 (04/12, `Common/NPCs/MeatmetalSansTalk.cs`)

Page Ravager (Spawn, Behavior, Phase 1.5, Tips). Full Fandom seulement, comme les attaques.
- **[choix]** Boîte de dialogue noire bordée de blanc en haut de l'écran, une ligne toutes les 2,5 s, lettre par lettre.
  La page ne donne pas les répliques d'après chaque coup : « ... », et au premier coup celle d'après Providence quand
  elle est vaincue. Textes de la page tels quels (fautes voulues, d'après la page).
- **[choix]** Listening : pas d'arme (dégâts > 0) tant qu'une ligne s'affiche. Aichmomania : seuls les objets sans dégâts,
  les armes de mêlée directe (« true melee » de Calamity, ou mêlée qui frappe sans projectile) et de Spy (rogue). Tous deux à 3000 px de Sans.
- **[choix]** Phase 1.5 = 12 coups comptés : pas d'attaques régulières ; le coup suivant ouvre la phase 2 (13e des 23).
  Épargner : 15 s sans coup après le discours. Trahison : 3 anneaux de 40 os qui se referment sur chaque joueur, mort
  immédiate avec un des messages de la page ; ensuite Sans n'attaque plus et part quand plus personne n'est là.
- **[choix]** Rod of Discord (et Rod of Harmony) utilisée plus de 3 fois près de Sans : trahison (Tips). [technique] En
  multijoueur, seul ce cas n'est vu que par le client (pas de trahison côté serveur).
- **[technique]** Le discours et l'épargne sont suivis sur chaque machine à partir de la vie de Sans (synchronisée).

### Meatmetal Sans : attaques spéciales (04/12, `Common/NPCs/MeatmetalSansSpecials.cs`)

Page Ravager, Special Attacks. Full Fandom seulement. Pas d'attaque spéciale pendant la phase 1.5 et la trahison.
- **[choix]** Boîte : 560 x 360 px autour du joueur, bord blanc ; le joueur y est retenu (vitesse annulée contre les bords,
  grappins décrochés), pas les ennemis. Plateformes : on s'y tient en tombant dessus (bas pour traverser).
- **[choix]** Faites en phase 1 : os à trou (10 os de 1 200 px, trou de 100 px, 6 px/image, espacés de 16 cases) ; « petite
  plateforme » (10 s : os de 46 px tous les 20 px en bas, plateforme de 100 px, trois os de 110 px) ; os par le bas et par
  le haut (15 s : un petit toutes les 0,5 s, un grand toutes les 1,25 s). Parcours de plateformes (lot 81) : plateformes de
  100 px (220 px pour les longues, 120 px pour les rangées) à 2-2,5 px/image ; 3 plateformes espacées de 55 images ; 7
  plateformes espacées de 60 images sur 3 hauteurs ; longues plateformes toutes les 1,7 s (bas, puis haut) avec un os
  chacune ; rangées à 90 px d'écart, 30 % de trous, un Gaster Blaster fixe (charge 2/3 s) toutes les 70 images.
- **[choix]** Phase 2 : cercle = 8 Gaster Blasters par tour (rayon 330 px, un tous les 1/4 s ; charge 2/3 s, rayon 1/2 s) ;
  blackouts = noir 0,4 s toutes les 5 s pendant 1 min, chaque fois une attaque de phase 1 de 4,6 s autour du joueur ;
  chute en BDSM = lancers haut puis côté, puis 30 s d'os à trou et d'os horizontaux venant du côté du lancer (la gravité
  de côté n'est pas faisable : le joueur reste sur place, les os défilent).

### Meatmetal Sans : modes (04/12, `Common/NPCs/MeatmetalSansModes.cs`, `MeatmetalSansFight.Every`)

Page Ravager, sections Expert, Revengeance et Death. Full Fandom seulement.
- **[choix]** Expert : phase 2 « speed increase » = intervalles divisés par 1,2 ; lasers et boules de feu : par 1,3.
  Death : 2 dégâts au lieu de 1 (aussi contact et piliers), et intervalles divisés encore par 1,25 à partir de 18 coups
  (moitié de la phase 2). Revengeance : téléportation de phase 2 toutes les 7,5 s au lieu de 10.
- **[choix]** Handheld Tank : 10 % à chaque créneau de tir des yeux (cadence des lasers), obus de Calamity
  (HandheldTankShell, 52 px/image) ; dégâts = moitié de la vie actuelle, après la défense.
- **[choix]** Minuteman-III : 1 chance sur 10 000 par image (une fois par combat), roquette du jeu agrandie qui tombe sur Sans
  en 1 s ; tue chaque joueur, retire Sans et tous les ennemis (pas les PNJ de ville ni les créatures), sans butin.
  Megalovania et Open Frenzy (musiques) : pas reprises (œuvres protégées), Sans garde la musique de Calamity.
- **[technique 21/12]** Auto-test des intervalles (`MeatmetalSansFight.Load`) : normal, Expert phase 1 et 2, lasers, Death
  avant et après 18 coups, sur un NPC de test (seule sa vie compte) ; mode du monde remis ensuite. Dégâts : 2 en Death Full Fandom.

### Portages du 26/10 (`Content/Legacy/`, objets qui débloquent des recettes ou du butin)

- **[choix]** **Psychotic Amulet** : retiré de Calamity en juin 2022, avant 2.0.1.005 (porté depuis le commit qui le
  supprimait). Furtivité de la Shroomite armor de vanilla (même drapeau : ne se cumule pas avec elle, donne la partie
  ranged) + partie spy du vieux code (+20 % de dégâts, +10 % de critique) et +50 % de recul spy (totaux de la page).
  Le ralentissement du vieux code (vitesse divisée par deux pendant la furtivité) n'est pas porté : le wiki n'en parle pas.
  [technique] L'interdiction du bonus de la Vortex armor décrite par la page n'est pas codée (à vérifier en jeu).
- **[choix]** **Disseminator** : comportement du texte et du gif de la page (salve de l'arme + salves d'au-dessus et d'en
  dessous vers le curseur, qui traversent les blocs) plutôt que celui du code de 2.0.1.005 (jusqu'à 8 ennemis visés).
  4 plombs par salve et 70 % des dégâts pour les salves extérieures : chiffres du vieux code, le wiki n'en donne pas.
- **[choix]** **Lazhar** : le wiki dit que l'explosion inflige On Fire! 3 s ; l'explosion réutilisée de Calamity ne le fait
  pas, c'est donc le rayon qui l'inflige à l'ennemi touché.
- **[technique]** **Eutrophic Scimitar** : Eutrophication 0,5 s (infobox) au lieu de 1 s (vieux code). **Astral Bow** :
  classe AstralRepeater (nom de 2.0.1.005), les tirs à bout portant de Calamity n'existent plus.
- **[technique]** **Lead Core** : retiré de Calamity en avril 2022 (porté depuis le commit qui le supprimait).
- **[choix]** **Surgical Glove** et **Sulfuric Scale** : coverings inventés par le wiki, écrits d'après la page
  (`Content/Items/Accessories/`). Surgical Glove : « ne se cumule pas avec la Titan Glove et ses améliorations » = pas de
  bonus true melee quand l'effet de recul de la Titan Glove est actif ; Plague sur les attaques de mêlée et leurs
  projectiles (durées des Notes). Sulfuric Scale : « debuff qui fait perdre de la vie » = régénération négative ; sprite
  du wiki (`Sulfuric_Scale.png`).
- **[choix]** **Flask of Plague** : inventée par le wiki, faite comme les flasks de Calamity (un seul buff de flask à la
  fois) ; Plague 3 s sur les coups de mêlée, de fouet et spy (y compris leurs projectiles). Texte gardé tel quel
  (« Rogue », comme la page). Dans les caisses de jungle depuis le 23/12.
- **[choix]** **Microxodonta** (inventé) : « en vol » = ailes en cours d'utilisation ; la Microbial Cluster amicale reprend
  la texture et le mouvement du PNJ de Calamity, dure 5 s, 300 dégâts fixes (ni bonus, ni critique, ni défense).
  **Plague Balloon** (inventé) : l'image portée est celle de l'objet, la nuée d'abeilles à la mort est de la poussière
  verte.
- **[technique]** **Sea Shell** : retiré de Calamity en juin 2022 (porté) ; +15 % de vitesse (wiki, 10 % dans le vieux code),
  bonus dans n'importe quel liquide (« submerged in liquid »).
- **[choix]** **Mirage Jelly (item)** (inventé) : -5 % de furtivité consommée par attaque furtive (réduction de perte de
  Calamity, qui se cumule avec la Coin of Deceit) ; le seuil de déclenchement ne change pas.
- **[choix]** **Inverted Gar** (inventé) : pêché dans l'Abysse à 5 % (remplace la prise) ; Gar Mana Boost 1 s quand un PNJ
  ou un projectile touche le joueur (pas les pics), mana gratuite pendant ce temps.
- **[choix]** **Glacial Crusher** (retiré en juin 2022, porté) et son debuff **Glacial State** (retiré depuis 2.0.1.005,
  porté) : mouvement du vieux code (x0,9 par tick), défense ignorée pendant l'effet (« defense is shattered », sans
  chiffre), aucun effet sur les boss (règle actuelle de Calamity pour les ralentissements).
- **[choix]** **Trash of Magnus** (inventé) : AverageDamageClass de Calamity (« scales with all your damage stats »,
  comme l'Eye of Magnus), aucun modificateur, éclairs de peste invisibles à traînée verte. **Blow Pipe** (inventée) :
  munition Dart (fléchettes et graines, comme le Blowgun), clic droit = dard de peste à vitesse moitié.
- **[choix]** **The Needler** (inventée) : code de la Needler de Calamity, Plague 1,5 s (durée du Venom de la Needler) ;
  classe ranged de l'infobox (le texte dit « magic gun »). **Disease** (inventée) : épée courte sur la base de celles
  de Calamity ; 3 Plague Seekers à 60 % des dégâts par ennemi tué (le wiki ne donne pas de nombre).
- **[choix]** **Phlegm** (inventé) : non consommable ; flaque de glaires toutes les 6 ticks (2 s, 30 % des dégâts) ;
  éternuement de l'attaque furtive = 6 glaires projetées. **Toxic Wisdom** (inventé) : hiéroglyphe et volute de Pigron
  alternés, faits de poussière (le wiki n'a pas leur image). **Reemergence** : Plague Arrow de Calamity (Malevolence).
- **[choix]** **Poison I-Bee** (inventé) : 3 épines par coup, une graine toutes les 8 ticks en furtif, vélocité 14 (absente
  de l'infobox).
- **[choix]** **Decomposition** (inventée) : ruche-tourelle qui tombe au sol, une abeille de la Plaguenade toutes les
  40 ticks vers un ennemi à moins de 600 px (Plague 3 s des abeilles de Calamity ; le wiki dit 1 s).
- **[choix]** **Metal Ball** (inventée) : boule tant que le bouton est tenu, chaîne de 160 px, pendule simple.
  **Sewer Brewer** (inventée) : charge complète en 1,5 s, foret de vitesse 8 à 20 et taille x1 à x2 ; modificateurs de
  taille interdits (Notes).
- **[technique]** **Terra-cotta** : retirée de Calamity en juin 2022 (portée) ; l'orbe de soin est réécrite (l'outil
  de Calamity est `internal`) : 9 PV au contact, attirée seulement avec Heartreach (Notes).
- **[choix]** (nuit du 29/10) Objets retirés de Calamity avant 2.0.1.005 : portés seulement si leur page les décrit comme
  présents ; une page `{{historical content}}` (30, dont Daylight, Crimsaber, Heart Rapier...) décrit un objet retiré,
  qui ne l'est pas (`legacy_extract.py --list` les signale). Les 9 matériaux historiques déjà générés (Ectoblood,
  Cloaking Gland...) restent : ils servent aux recettes du wiki.
- **[choix]** (nuit du 29/10) **Leeching Dagger**, **Bloody Rupture**, **Ancient Shiv**, **Eutrophic Shank** : épées courtes
  retirées avant 2.0.1.005 (code de 2022-06, `legacy_extract.py` sur la dernière version mensuelle), portées en estoc
  (Rapier + projectile, base commune `LegacyShortswordProj`) au lieu de la hitbox d'objet (Thrust) d'origine : jauge
  Shortstrike et vrais clones de Shortflurry. Wiki plutôt que vieux code : orbes de la Bloody Rupture et nuage de
  l'Ancient Shiv à la **mort** de l'ennemi (le code le faisait à chaque coup) ; orbes qui soignent de 2 PV (le Blood
  actuel de Calamity vole 7,5 % des dégâts : orbe porté, `LegacyHealingOrb`). Étincelle de l'Eutrophic Shank = celle de
  l'Aquatic Discharge (même code). Projectiles de soutien : moitié des dégâts de l'estoc.
- **[choix]** (nuit du 29/10) **Tomatus** = l'ancienne Flameburst Shortsword de Calamity : le Fandom l'a renommée Tomutus
  puis Tomatus (redirections ; le tableau Shortstrike dit « Tomutus »), nom affiché = titre de la page. Explosion = celle
  de Calamity (`FuckYou`), 75 % des dégâts. **Night's Stabber** : énergie sombre = l'orbe commun sans soin, pleins dégâts
  (vieux code) ; Shortflurry : « 5 tile long nightshade vines » = épines de 5 blocs (effet `vine`, mêmes images vertes que
  la Spore Knife) et Cursed Inferno 5 s (`tools/shortstrike_extra.json`).
- **[choix]** (nuit du 29/10) **Caliburn** et **True Caliburn** = les anciennes Excalibur Shortsword et True Excalibur
  Shortsword de Calamity (infobulle identique ; la page True Caliburn dit encore « True Excalibur Shortsword »), portées
  avec **True Night's Stabber** et **Terra Shiv** : rayons horizontaux tirés à chaque estoc (ancien `Shoot` : vitesse de
  l'objet dans la direction du joueur), rayons de lame vanilla (Light Beam, Terra Beam), 7 frames entre deux coups sur un
  même ennemi.
- **[choix]** (nuit du 29/10) Effets de Shortflurry de ces armes (phrases de la page Shortstrike, en données dans
  `tools/shortstrike_extra.json`) : « vertical beams of holy light » (Caliburn) = un rayon de la True Caliburn vers le
  haut et un vers le bas depuis l'ennemi touché, moitié des dégâts ; « Hits spawn a beam » (True Caliburn, True Night's
  Stabber, Terra Shiv) = rayon `ShortflurryBeam` qui part du bout de l'épée (30/11, 2e retour) dans le prolongement du coup, perce sans
  fin, à la longueur de la page (20, 15, 30 blocs), avec l'image du rayon de l'arme ; en route : colonnes de lumière
  tous les 4 blocs (True Caliburn, « as it travels » sans distance : [choix]), boules de feu maudites vanilla tous les
  5 blocs (True Night's Stabber) ; « heals nearby players » = soigne le joueur qui l'a lancé ; Terra Shiv : 3 rayons à
  ±25° au bout, moitié de la longueur, 20 % des dégâts, Ichor 20 s (durée de la page), +5 PV par coup. Projectiles
  lâchés : moitié des dégâts du rayon.
- **[choix]** (nuit du 29/10) Objets simples retirés avant 2.0.1.005, portés tels quels avec les valeurs du wiki : Blood
  Relic (non consommable comme le dit son infobulle, bien que l'infobox dise « consumable = yes »), Wulfrum Axe, Wulfrum
  Hammer, Waraxe, Warblade, Corrupted Crusher Blade, Crimson Crusher Blade, Mandible Claws, Mandible Bow (sans le tir à
  bout portant, mécanique retirée de Calamity et absente de la page). Debuff **War Cleave** porté : -15 défense, réduction
  de dégâts de Calamity x0,75 (compensée sur les dégâts finaux, `WarCleaveNPC`). `use` du wiki = useAnimation, useTime
  de l'ancien code pour les outils.
  **Raider's Glory** : « These arrows also cause enemies to drop more money » = Midas 10 s sur les flèches (l'ancien code
  ne tirait que des flèches d'Ichor accélérées ; le wiki fait foi). **Bittercold Staff** porté du code 1.3 (2022-02).
  **Shadowdrop Staff** : gouttes qui ne percent pas (« cannot pierce enemies », la page ; le code les faisait percer),
  tir réécrit plus simplement (3 gouttes au-dessus de l'écran, entre le joueur et le curseur). **Hell Burst** : pointes en
  chaîne (IA Vilethorn), immunité par type (8 frames) au lieu de l'ancien `immune = 8`.
- **[choix]** (29/10, lot 3) **Crystal Blade** : `use` 24 du wiki (25 dans le code). **Temporal Floe Sword** : la page
  décrit une horloge où l'aiguille des heures tourne de 15° par heure (cadran de 24 h, midi en haut) et celle des minutes
  de 6° par minute ; le code de 2022 utilisait un cadran de 12 h. Le wiki fait foi. Glacial State et Frostburn aux durées
  de l'infobox. **Sylvan Slasher** : boutique du Bandit de Calamity (`LegacyBanditShop`), 5 platine après Providence ;
  `CanUseItem` empêche deux entailles à la fois (arme canalisée) ; poussières et tir du code de 2022. **Marnite Spear** :
  lance de Calamity (`BaseSpearProjectile`) en `TrueMeleeDamageClass`.
- **[technique]** (29/10, lot 3) Mis de côté parce que **remplacés** dans le même commit de Calamity (renommage git du
  fichier, objet refait) : Seabow → Reed Blowgun, Redtide Sword → Urchin Mace, Seashell Boomerang → Fishbone Boomerang,
  Urchin Spear → Redtide Spear (lui-même retiré depuis), et Shroomerang **renommé** Infested Clawmerang. À traiter avec
  les remplacements `LegacyName` (décision en attente dans `docs/TESTS.md`).
- **[choix]** (29/10, lot 4) **Animus** : probabilités exactes de la page (l'ancien code tirait sur 195 valeurs, à peu
  près les mêmes) ; Brimstone Flames 5 s de l'infobox (le texte dit 100 s). Multiplicateur dans `AnimusPlayer` (le champ de
  CalamityPlayer n'existe plus). **Blade of Enmity** : « 25 % des bonus de vitesse de mêlée » par `UseSpeedMultiplier`.
  **Brimlash Buster** : l'infobulle (« 50% chance to do triple damage ») passe avant l'ancien code (x2 une fois sur 3,
  sur le coup suivant) ; le second tir du texte (« four brimstone bolts to the left, right, and diagonals ») n'a jamais
  existé dans le code de Calamity : ajouté tel quel (traits `Brimlash2` à gauche, à droite et en diagonale vers le haut).
  **Phoenix Blade** : flammes de soin de 3 s (page ; 1,75 s dans le code), explosion `FuckYou` de Calamity avec On Fire!
  3 s (`LegacyHitDebuff`, l'explosion de Calamity n'en inflige pas).
- **[choix]** (29/10, lot 4) Recettes ajoutées à **notre wiki** : la page de l'arme affiche une recette, mais aucun
  registre ne la contient (Brimlash Buster, Phoenix Blade), ou seul `Recipes_Historical_register` l'a, avec la station
  disparue Particle Accelerator (Blade of Enmity). On reprend la recette du code de 2022 (ingrédients et station), inscrite
  dans `Recipes_Hardmode Anvil_register` (Blade of Enmity, Phoenix Blade) et `Recipes_Ancient Manipulator_register`
  (Brimlash Buster). Le registre historique reste ignoré par `gen_recipes.py`. Même chose pour la **Fulguration Halberd**
  et la **Mariana** (lot 5, `Recipes_Hardmode Anvil_register` ; Lumenite = Lumenyl, son nom affiché en 2022).
- **[choix]** (29/10, lot 5) **Mariana** : la page passe avant le code (4 ou 5 bulles au lieu de 2 ou 3, 3 ennemis au lieu
  d'un, ~2 s au lieu de 3) ; la tête chercheuse de l'ancien code est retirée, la page n'en parle pas (« travel for a long
  distance »). **Aquatic Dissolution** : traverse les blocs pendant 1 s comme le dit la page (l'ancien code : 20 frames).
  **Trinity** : les 4 traits ont la même couleur, tirée au hasard (ancien code), en dégâts de mêlée. **Fulguration
  Halberd** : vrai corps à corps (`TrueMeleeDamageClass`) pour l'épée et la lance, immunité locale de 8 frames pour la lance.
- **[choix]** (29/10, lot 6) **Impaler** : « instantly kills vampires » = mort immédiate (`SetInstantKill`) ; explosion
  `FuckYou` avec On Fire! 3 s. **Spectre Rifle** : le zoom au clic droit est celui de la lunette de visée (`player.scope`).
  **Star Cannon EX** : l'étoile astrale de Calamity n'inflige pas Astral Infection quand elle fait des dégâts à distance ;
  on l'ajoute (2 s, infobox). Les tirs à bout portant de Calamity 2022 (`canFirePointBlankShots`) ne sont pas repris,
  la page n'en parle pas. Recette de l'Impaler ajoutée à notre wiki (code de 2022 ; Cruptix Bar = Scoria Bar, appelée
  Abyss Bar par le wiki). [technique] `LegacyHitDebuff` : debuff ajouté par le wiki à un projectile réutilisé qui n'en
  inflige pas (explosions, étoiles).
- **[choix]** (29/10, lot 7) **Hadopelagic Echo** : la page passe avant le code. L'onde va de 5 % à 100 % des dégâts et
  de la taille en 1 s (le code : de 0 à 100 % en 1/6 s) ; la recharge des échos est de 2 s (le code : 1 s, à cause des
  mises à jour doubles). Rareté 16 (Hot Pink) de l'infobox. **Bouncing Betty** : boutique du Bandit après un boss
  mécanique (`LegacyBanditShop`, prix de l'objet) ; les étincelles (`TotalityFire` de Calamity) gardent leur Hellfire et
  reçoivent On Fire! 3 à 6 s (infobox).
- **[choix]** (29/10, lot 8) **Latcher Mine** : explosion 3 s après s'être collée (page et infobulle ; le code : 2 s) ;
  6 flammes projetées comme le dit la page (le code : 4, ou 7 en attaque furtive), dont la moitié environ deviennent des
  éclats en attaque furtive ; On Fire! 10 s sur les flammes (infobox). Collage réécrit (la fonction de Calamity est
  interne). Vendue par le Bandit (`LegacyBanditShop`). **Quasar** : l'attraction vient des couteaux, comme dans le code
  (la page l'attribue à l'explosion) ; explosion `RadiantExplosion` de la Radiant Star actuelle, qui fait déjà pleuvoir
  les étoiles ; couteaux éclatés sans tête chercheuse (page).
- **[choix]** (29/10, lot 9) **Purified Jam** : Invincible = esquive de tous les coups (`FreeDodge`) et immunité aux
  debuffs du modèle « Immunity item debuffs » du wiki (« Distorted » n'existe plus ; « Oozed » = Ogre Spit).
  [technique] Nouvelle condition de butin « Once per player and world » (`gen_loot.py`, `WikiLootCondition`) : clé PNJ +
  note + nom du personnage, enregistrée avec le monde (`WikiLootOnceSystem`), pour que le serveur la vérifie.
  **Revivify Potion** : soin de 1/15 des dégâts après le coup (`OnHurt`), donc rien sur un coup mortel (Notes).
  **Marked Magnum** : `AverageDamageClass` de Calamity (« scales with all your damage stats »), critique forcé à 0.
- **[choix]** (30/10, retours de test) **Aftershock** : le rocher tombe vers l'ennemi touché (le code de 2022 visait le
  curseur ; la page dit seulement qu'il tombe du ciel). **Astral Bow** : taille 0,8 en main. **Trash of Magnus** : tenu
  comme un bâton (`Item.staff`), son sprite étant dessiné en diagonale. **Poison I-Bee** : 3 disques en vol au plus
  (« rapidly throws disks » ; sans limite, ils s'empilaient à l'infini). **Decomposition** : la ruche se pose sur les
  plateformes. **Plague Balloon** : la mort lâche une nuée d'abeilles vanilla teintées de vert, sans dégâts
  (`PlagueBalloonBee`), en plus de la poussière.
- **[validé 30/10]** Objets que Calamity a **remplacés ou renommés en les refaisant** (`LegacyName`, renommage git du
  fichier, avant comme après 2.0.1.005 : Seabow → Reed Blowgun, Lazinator, Frigid Bulwark → Frozen Shield, Warbanner of
  the Sun...) : **notre portage en Full Fandom, l'objet actuel de Calamity sous le nom du wiki en Calamity++** (règle des
  refontes du 23/10). Un simple renommage sans refonte reste l'objet de Calamity sous le nom du wiki, dans les deux modes.
- **[validé 30/10]** **Arcanum of the Void** : effet décrit par la page (barrière du vide, énergie sombre), pas celui de
  2022. **Exo Gladius** : porté avec sa page (suite à voir avec l'utilisateur). **Microcell Cut** : créée, d'après la
  Disease dont elle s'inspire.
- **[choix]** (30/10) **Arcanum of the Void** (effet de la page) : barrière = poussière violette autour du joueur
  quand elle est prête ; coup annulé (`FreeDodge`), explosion de 200 dégâts (160 px) et 4 énergies sombres de 25 dégâts
  qui touchent toutes les 0,5 s (4 × 50 = « ~200 DPS ») et cherchent les ennemis 4 s ; dégâts génériques ; recharge
  `GlobalDodge` de Calamity (90 s, partagée avec les esquives) ; ajouté au sac du Ceaseless Void sur la page Treasure Bag
  de notre wiki (sa page dit qu'il s'y trouve ; en Full Fandom, le contenu des sacs vient de cette page).
  **Exo Gladius** : **[validé 30/10]** pas d'attaque au clic droit (la parade de la page est retirée) ; le renvoi des
  projectiles ennemis à moins de 64 px vers le curseur se fait seulement pendant le Shortflurry (solo seulement : TODO
  multijoueur) ; les lignes de parade de l'infobulle sont remplacées par « Shortflurry attacks deflect projectiles ».
  Shortflurry : « every 5th strike... 8 healing exo comets » = nouveau paramètre `every` des effets `spawnOnStab`
  (compteur d'estocs remis à zéro à chaque Shortflurry) ; **[choix]** 8 comètes (`ExoGladComet` de 2022) à 50 % des
  dégâts, dispersion 0,35 rad, 2 PV rendus par comète qui touche. Explosion = dégâts de l'estoc, 96 px, image du wiki ;
  Miracle Blight 0,5 s. Sprite du wiki à sa taille (64×68 ; réduit de moitié par erreur le 30/10, il paraissait plus petit). **Microcell Cut** : créée d'après la Disease (estoc,
  3 étoiles à 75 % par ennemi tué) ; sprite du wiki à sa taille d'origine, recadré (30×40, taille de la Disease :
  réduit de moitié, il était trop petit) ; rareté « C4 » du wiki créée (`RarityC4`, violet de son image) ; debuff **Ancient
  Astral Blight** créé d'après sa page (Astrum Deus et ses armes ne l'infligent pas encore).
- **[choix]** (30/10) Précision de la règle des objets remplacés : quand le wiki a **aussi** une page pour l'objet qui
  remplace (Reed Blowgun, Urchin Mace, Fishbone Boomerang), il connaît les deux ; ancien et nouvel objet existent alors
  dans les deux modes (rien n'est masqué). La règle « portage en Full, objet actuel sous le nom du wiki en Calamity++ »
  ne vaut que si le nouvel objet n'a pas de page.
  Armes de l'océan d'avant la refonte de mai 2022, dans les deux modes : **Seabow** (gerbe
  d'eau à 40 % et à demi-vitesse de la flèche), **Redtide Sword** (tourbillon de 2022, `LegacyRedtideWhirlpool` :
  celui de Calamity a changé), **Seashell Boomerang** (coquillage de Calamity tiré toutes les 20 frames vers l'ennemi le
  plus proche en furtif ; la fonction d'origine est interne), **Urchin Spear** (Poisoned 10 s de l'infobox, le dard de
  Calamity reçoit Venom 3 s), **Urchin Flail** (Sea King, 2 or ; l'épine ne colle plus aux ennemis : fonction interne).
  Shroomerang = Infested Clawmerang et Aero Dynamite = Skynamite : même infobulle, simples renommages, rien à porter.
- **[technique]** (31/10) Remplacements que le wiki ne connaît pas : liste explicite `replacements` de
  `tools/glossary.json` (page du wiki → classe actuelle de Calamity). `gen_baseline.py` masque l'objet actuel en Full
  Fandom et notre portage en Calamity++ ; `gen_localization.py` donne le nom du wiki à l'objet actuel. La Marnite Spear,
  remplacée par le Marnite Deconstructor (sans page), y entre : elle suit désormais cette règle.
- **[choix]** (31/10) Portages de cette liste, page avant code : **Cursed Capper** 35 dégâts ; **Luminous Striker** ne
  traverse pas (« doesn't pierce » ; 4 ennemis dans le code), 149 dégâts ; **The Reaper** : faux de 2.0.1.005
  (`LegacyReaperProjectile`, celle de Calamity a été refaite), 12 coups puis disparaît, Crush Depth 10 s ;
  **Warbanner of the Sun** : code de 2022 (480 px) ; **Rusty Medallion** : 20 % de chances par tir de 3 gouttes à 30 %
  des dégâts de base, adoucies au-delà de 30, recharge de 25 frames du code, gouttes du Flak Toxicannon de 2022
  (`ToxicannonDrop`) ; TODO coffres rouillés ; **Alchemical Flask** : effet de la page (Plague sur le porteur, +2 %
  de dégâts), pas celui de 2022 ; **Red Bow** : absent du code de 2.0.1.005 (déjà le Ghost Bracelet), recréé d'après
  la page (+10 discrétion max, +3 défense, aggro -200, pêche dans le Dungeon avant Skeletron, 1 chance sur 20).
- **[choix]** (31/10) Objets retirés ou remplacés par un objet que le wiki connaît aussi, dans les deux modes :
  **Wulfrum Blade / Bow / Staff** (Bow 11 dégâts de la page), **Lazinator** (lasers vanilla, 3 contacts, le vert à
  95 % de vitesse), **Charged Dart Blaster** (trait de Calamity `ChargedBlast` ; clic droit porté, `ChargedBlast3`),
  **Acceleration Round** (accélération plafonnée à 20 mises à jour), **Cadance Potion** (spawn -56 % = intervalle
  ÷ 0,44, max ×0,56 ; Heartreach = portée des cœurs), **Crumbling Potion** (page existante, ingrédient de la Shattering)
  et **Shattering Potion** (Armor Crunch 2, 4 ou 6 s au hasard ; « Spy » = rogue), **Frigid Bulwark** (Paladin's Shield
  et Ice Barrier vanilla ; -5 % de plus sous 15 % de vie ; recette de 2022 ajoutée à notre wiki). **Marnite Bayonet** :
  dans `replacements` (le Marnite Repulsion Shield n'a pas de page).
- **[technique]** (29/10, lot 9) **Arcanum of the Void** mis de côté : la page décrit une barrière du vide qui explose
  en énergie sombre à tête chercheuse ; le code de 2022 renvoyait les projectiles. Effet inventé ou refait, à trancher.
- **[choix]** (29/10, lot 10) **Dualpoon**, **Triploon** : code de 2022 en une base commune (`MultiHarpoon`) ; recettes
  de 2022 ajoutées à notre wiki (`Recipes_Hardmode Anvil_register`). TODO : l'**Agent**, PNJ inventé par le wiki, les
  donne aussi (pas encore créé).
- **[choix]** (nuit du 29/10) **Wulfrum Leech Dagger** (objet inventé par le Fandom) : épée courte consommable en estoc,
  1 dégât (plafond), pas de critique, retrait de 0,5 % de la vie max par un second coup sans défense (`SimpleStrikeNPC`,
  comme la Coldheart Icicle de Calamity) ; pas sur les segments de ver ni les mannequins (page) ; Shortflurry : effet
  `unconsumable` 3 s. Sprite du wiki.
- **[à trancher]** Plague Hive : demande Alchemical Flask, que Calamity a remplacé par l'Alchemical Decanter
  (`[LegacyName]`) ; dépend de la décision sur les remplacements `[LegacyName]` (section 2).

### Portages du 31/10 (`Content/Legacy/Items/LegacyBatch1031b.cs`) : objets qui débloquent des recettes du wiki

- **[choix]** **Bloody Edge → True Bloody Edge → Terra Edge**, **Magnum → Lightning Hawk** (+ Magnum Rounds) et
  **Plague Hive** (l'Alchemical Flask dont il dépend est porté depuis le 30/10). Pages actuelles, recettes du wiki.
  Valeurs des pages : Bloody Edge soigne 2-3 PV à 50 % (le code : à chaque coup) ; True Bloody Edge 1-6 PV à 50 %
  (le code : 3-5) ; Terra Edge 2-3 PV à chaque coup, rayon à 75 % ; usages 22/19/16 du wiki.
- **[technique]** Magnum et Lightning Hawk : armes sans classe, 3 tirs par combat de boss (compteur de Calamity
  `timesUsed` disparu : refait sur l'objet, partagé par les exemplaires du même pistolet), coups critiques fixes 46 % et
  56 % sans bonus (page), +1,33 % des PV max de la cible par balle ; son du revolver du jeu (celui de Calamity a
  disparu). Magnum Rounds vendues par l'Arms Dealer quand on a l'un des deux pistolets (page).
- **[choix]** Plague Hive : effets de la page ; attaques qui infligent Plague et Plague Seekers par l'effet `alchFlask`
  de Calamity (celui de l'Alchemical Decanter) ; abeilles quand on est touché (Hive Pack) ; aura de 40 blocs de diamètre
  qui inflige Plague (« 20 damage per tick » lu comme les dégâts de Plague, posée toutes les demi-secondes) ; immunité
  à Plague du code de 2022 gardée.
- **[choix]** **Catastrophe Claymore → Devastation** (`LegacyBatch1031c.cs`) : éclairs d'énergie (Claymore) et décharges
  galactiques (Devastation : une depuis la lame, 4 salves de trois depuis le ciel à moitié des dégâts), invisibles
  (poussière), debuffs et durées des infobox ; usages 22 et 23 du wiki (23 et 24 dans le code).
- Laissé de côté : Holiday Halberd (page « historique »).
- **[choix]** **Alpha Virus** (`Content/Legacy/Items/Weapons/Rogue/AlphaVirus.cs`, porté le 31/10 au soir) : code de
  2022 (cellule à aura de 100 px qui touche à travers les blocs à 1/5 des dégâts sans recul, 6 seekers à la mort, frappe
  furtive qui ralentit et sème des seekers accrochés ; dégâts / 5 contre Storm Weaver, comme le vieux code), valeurs de
  l'infobox (242 dégâts, use 30, rareté 11, 24 or). Recette du wiki (Epidemic Shredder, 5 Luminite Bar, 25 Plague Cell
  Canister) : le Bloodstone Core n'était que dans la recette du vieux code, et l'avoir noté comme bloquant (31/10)
  était une erreur. Débloque la recette du wiki de Celestus.
- **[validé 31/10]** **The Insacred Texts** (`Content/Items/Weapons/Magic/TheInsacredTexts.cs`) : le clic droit n'ouvre
  pas de fanfiction AO3 classée « E » (AO3 n'est plus là pour Calamity, et l'explicite n'est pas le but) : il affiche en
  rose (HotPink) dans le chat, pour le joueur seul, une des 12 phrases écrites par Claude qui finissent par « ...then they
  kissed » (couples de boss et de PNJ de Calamity, `InsacredTexts.Fic0..11` dans la localisation) ; sans mana ni
  recharge. Page du wiki et infobulle modifiées en conséquence. Dans les deux modes (contenu nouveau).
  **[choix]** Clic gauche : vise les 3 ennemis les plus proches du curseur (à moins de 50 blocs du joueur) ; inutilisable
  sans cible (pas de mana perdue) ; le portail suit la cible 0,5 s, le bras la touche une fois (450 dégâts) puis la tire
  vers le portail 40 ticks (ni les boss, ni les ennemis sans recul) ; recharge de 25 s par joueur, affichée dans
  l'infobulle. Portail et bras : textures de Calamity teintées (`docs/SPRITES.md`).
- **[technique]** Les armes Rogue (`RogueWeapon` de Calamity) ont leurs textes sous `Items.Weapons.Rogue` : ceux de la
  Catastrophe Claycore et du Warglaive avaient été écrits sous `Items` et n'apparaissaient pas (infobulle vide). Corrigé,
  et l'auto-test vérifie qu'aucune arme Rogue du mod n'a d'infobulle vide.

### Aquatic Seeker (04/12, `Content/Legacy/NPCs/NormalNPCs/AquaticSeeker.cs`)

- Petit ver du Sulphurous Sea retiré de Calamity le 11/06/2022 (avant 2.0.1.005) ; la page le décrit en trois segments
  (Head / Body / Tail). Il n'était qu'un ennemi générique volant : porté depuis la version du 27/05/2022 (`git show`,
  `legacy_extract.py` ne remonte avant 2.0.1.005 que pour les objets), les deux modes. Valeurs des infobox de segments
  (69 / 264 PV ; tête 20 « boost=0.25 » = 20 / 25 / 30 / 35, Venom et Bleeding 2 s au lieu de l'Irradiated de 2022 ;
  corps 15 / 30, queue 5 / 10 ; défense 5 / 10 / 20 ; 5 pièces d'argent). IA de 2022 (vitesse × 3 en Hardmode).
- **[choix]** Apparition de 2022 : eau du Sulphurous Sea, poids 0,01, un seul à la fois ; 3 corps (le code de 2022 en
  prévoyait 3 ou 4). **[technique]** Pas de morceaux à la mort (gores de 2022 non repris) ; bannière du mod.

### Phantom Debris (04/12, `Content/Legacy/NPCs/NormalNPCs/PhantomDebris.cs`)

Ennemi retiré de Calamity le 11/06/2022 (avant 2.0.1.005), porté depuis le code de cette date à la place de l'ennemi
générique. Stats de la page : 120 / 240 PV et 30 / 60 de contact avant le Moon Lord, 1600 / 3200 et 60 / 120 après
(le vieux code disait 1200) ; 20 défense, 10 % de DR, War Cleave 2 s (notre buff porté), immunisée à Kami Flu,
2 pièces d'argent. Butin et éléments par le nom (WikiLoot : Phantoplasm seulement après le Moon Lord).
- [choix] IA de 2022 : marche vers le joueur, vitesse max 1,2 + 0,005 × distance et accélération 0,12 + 0,0005 ×
  distance (×1,5 en Death), ce que la page décrit (« très vite, puis plus lentement en approchant ») ; lueur magenta.
  Condensée : marches par `Collision.StepUp`, saut de 5 / 6 / 8 devant un mur selon sa hauteur ; le code des portes
  de 2022 ne s'exécutait jamais et n'est pas repris.
- [choix] Apparition de 2022 : Underground et Cavern en Hardmode, 2 % du poids de base, hors Abyss et Sunken Sea.
- [technique] Poussière violette de Terraria (ShadowbeamStaff) à la place de la poussière Phantoplasm de 2022, qui
  n'existe plus.

### Armored Digger et Draedon's Remote (`Content/Legacy/`, 31/10, pour le Taming d'Astrum Aureus)

- **[choix]** **Armored Digger** porté (retiré de Calamity en 2022, code de 3ec8f553ed) : ver de 30 segments, mini-boss
  des cavernes après Plantera, IA de 2022. Stats des infobox du wiki (tête 90 dégâts / défense 15 / 15 % de réduction,
  corps 70 / 40 / 25 %, queue 55 / 55 / réduction de 2022 30 %, absente de l'infobox ; 20 000 PV partagés) ; débris
  (Saucer Scrap) du corps. Apparition de la page (« Notes ») : 1 sur 100 000 par tick et par joueur, multiplicateurs
  de la page (dont Death x1,33, absent du code) ; **60 s** de délai (page) au lieu des 10 min du code ; zones exclues du
  code (jungle, Sunken Sea, Abyss, enfer, donjon) plus le temple de la page. Butin de l'infobox (Draedon's Remote 1/3,
  Demonic Bone Ash, Mysterious Circuitry, Dubious Plating) ; les 3 armes du groupe n'ont pas de page : pas portées.
  Pas de bannière (celle de 2022 dépend de la table des bannières de Calamity). **[technique]** `WikiLoot` choisit,
  entre PNJ du même nom sans butin, celui qui n'est pas un segment (sinon le butin allait sur le corps).
- **[choix]** **Draedon's Remote** porté (avril 2022) : non consommé ; la nuit avant Plantera, appelle les trois boss
  mécaniques à la fois, renforcés d'après la page (Twins et Destroyer x1,8 PV, Destroyer x1,5 en taille, Probes x1,6
  PV et x1,2, tête de Prime x1,45, bras x0,8 ; +20 % de dégâts subis tant qu'un d'eux vit ; 8-16 Mysterious Circuitry
  et Dubious Plating chacun, le dernier des Twins seulement). **[technique]** Le « mode Mayhem » de Calamity n'existe
  plus : refait (`DraedonMayhem`) ; ce butin, donné par la page du remote et pas par celles des boss, est protégé du
  nettoyage du Full Fandom (`WikiLoot.Keep`). Rareté et usage du wiki (Orange, 45). TODO : de jour, la Mechanical
  Horde (événement inventé). Rien ne se passe si un boss mécanique est déjà là.

### Ensemble « War » (`Content/Items/Weapons/WarWeapons.cs`, 31/10)

- Créés d'après leurs pages (modèle {{War}}, armée gobeline ; Waraxe, Warblade et War Cleave étaient déjà portés) :
  **Warbow** (Goblin Archer : convertit les Wooden Arrows en War Arrows, War Cleave 10 s), **War Staff** (Goblin
  Sorcerer : boule d'énergie grise, War Cleave 10 s), **Warbell** (Goblin Peon : se manie comme une épée, dégâts
  d'invocation ; un coup fait sonner une cloche, +10 % de dégâts d'invocation 5 s et War Cleave 5 s), **Warglaive**
  (Goblin Thief : glaive lancée soumise à la gravité, 4 coups, War Cleave 5 s ; frappe furtive plantée dans les blocs
  10 s ou 4 coups), **War Arrow** (Goblin Archer : War Cleave 4 s). Stats des infobox, sprites du wiki.
- **[choix]** War Arrow : l'infobox dit « spy », mais une flèche tirée par un arc fait des dégâts à distance ; la
  vitesse 1,5 du Warbow est celle de l'arc (elle s'ajoute à celle de la flèche) ; le bonus de la Warbell n'a pas
  d'icône (la page ne nomme pas de buff) ; la boule du War Staff n'a pas de sprite sur le wiki (poussière grise).

### Autres objets du butin du wiki (31/10)

- **Porpoise Pistol** (Dolphins en Hardmode) : trait d'énergie bleu (« Proporse Bolt », sprite du wiki) qui rebondit
  et traverse 2 ennemis en ignorant une partie de leur invulnérabilité. **[choix]** Pas de munition (l'infobox n'en
  donne pas), 3 rebonds, 3 ennemis touchés, invulnérabilité locale de 10 ticks.
- **The Food Chain** (Colossal Squids) : fouet ; un coup donne Well Fed 10 s au joueur. **[choix]** Planche des
  segments provisoire (anneaux de calamar dessinés par Claude, `docs/SPRITES.md`) ; dessin et réglages de l'ExampleWhip
  de tModLoader (18 segments, portée x1,1, dégâts -20 % par ennemi traversé).
- **[technique]** `gen_loot.py` lit les quantités « 25-68/{{expert|37-120}} » (War Arrow, Warglaive et 6 autres).

### Frost Blade et Flare Blade (`Content/Items/Weapons/Melee/ElementBlades.cs`, 31/10)

- Épées du wiki qui servent à fabriquer la Flarefrost Blade : orbe à tête chercheuse (Frostburn ou On Fire! 2 s), la
  lame inflige le même debuff 3 s ; stats des infobox (la page de la Flare Blade recopie le texte de la Flarefrost
  Blade : infobox prise). **[choix]** Orbe inspirée du projectile Flarefrost de Calamity (poussière, 3 s, tête
  chercheuse à 250 px), réduite à un élément.

### The Princess (`Content/Items/Weapons/Magic/ThePrincess.cs`, 31/10)

- Doublon du wiki de The Prince (arme de Calamity, page séparée) avec ses propres valeurs (166 dégâts, 12 mana, Turquoise,
  24 or) et Moon Burnt en plus (3 s boule, 1 s flammes). **[choix]** Projectiles de The Prince réutilisés (comportement
  identique à la page), marqués quand ils viennent de The Princess pour ajouter Moon Burnt.

### Famille Catastrophe (`Content/Items/Weapons/CatastropheClayWeapons.cs`, 31/10)

- **Catastrophe Clayscore** (arc), **Clayspore** (baguette), **Claycore** (bombe rogue) : tirent les éclairs d'énergie
  de la Catastrophe Claymore portée (rouge, bleu ou jaune, mêmes debuffs), dans leur propre classe de dégâts.
  **[choix]** Clayscore sans munition (infobox) ; Claycore non consommée (pile de 1), bombe soumise à la gravité qui
  explose à l'impact en 3-4 éclairs (4-8 en frappe furtive) d'une même couleur, à 50 % des dégâts chacun (la page ne
  donne pas de valeur). Claybore et Claysiphonophore (autres membres) : pas encore faits.

### Elemental Claymore (`Content/Items/Weapons/Melee/ElementalClaymore.cs`, 31/10)

- Eon Beam d'une couleur au hasard (rose, vert, bleu, orange : invulnérabilité locale 6, 5, 4, 3 ticks), traverse 2
  ennemis et les blocs ; 4 orbes élémentaires peu précises vers le curseur (50 % des dégâts, tête chercheuse,
  traversent les blocs) ; Elemental Mix 2 s partout. **[choix]** Les orbes sont les Eon Bolts de Calamity (même
  comportement) ; le rayon reprend la forme du rayon de la Terra Blade, teinté de sa couleur.

### Outils du wiki (`Content/Items/Tools/WikiTools.cs`, 31/10)

- Créés d'après leurs infobox parce qu'ils débloquent une recette du wiki : Windslasher, Gusthammer, Lithos Pickaxe,
  Impact Adjuster, Crayfish Pickaxe (hache et marteau malgré son nom), Carapace Hammer, Astral Hammer, Astral Axe.
  « toolspeed » = vitesse d'utilisation (useTime), « use » = animation ; puissance de hache du wiki / 5 dans le jeu.
  **[choix]** Astral Hammer : portée +3 (« un bloc de moins que les Lunar Hamaxes », +4) ; Lithos Pickaxe et Impact
  Adjuster : On Fire! 3 s au contact (la page ne donne pas de durée). Large Father laissé de côté (lâché par The Wall
  of Bronze, boss inventé, et attaque spéciale à faire).

### Slime Puppet Staff (`Content/Projectiles/Summon/SlimePuppetBall.cs`, rework de la page, 31/10)

- **[choix]** **Full Fandom seulement** (Calamity++ garde les marionnettes de Calamity) : bouton maintenu, une boule de
  slime suit le curseur (12 px/tick, comme un Magic Missile) ; relâché, elle se fige ; 10 au plus (la plus ancienne
  disparaît), sans emplacement de sbire ; boules figées à 2,5 blocs ou moins (bord à bord) reliées par une bande de
  slime. Boules et liens : 0 dégât ; un ennemi qui marche (soumis aux blocs, pas un boss) qui y entre est arrêté
  (position horizontale d'avant). Elles disparaissent si le joueur meurt ou s'éloigne de plus de 190 blocs. Sprite du
  wiki (« Slime Puppet » : boule avec yeux quand elle suit, sans une fois figée). Dégâts 0 et mana 5 : infobox.

### Augar of the Elements (renommage, 02/11)

- **[technique]** « Augar of the Elements » (orthographe du wiki) est l'Augur of the Elements de Calamity, renommé
  Augur of the Void par le commit « Elemental weapon renames, EXCEPT Lance and Disk » : l'index ne le reliait pas à cause
  de l'orthographe. Ajouté aux renommages (`tools/glossary.json`) : il reprend le nom, les stats, le sprite et la recette du
  wiki comme les autres objets renommés.

### Exo Freeze et Gravitonomy Pike (02/11)

- **[choix]** **Exo Freeze** (`Content/Buffs/ExoFreeze.cs`) : debuff retiré de Calamity (son texte est resté). La cible
  ne peut plus bouger (sa vitesse est annulée après son IA) ; rien pendant la Boss Rush (page) ; les boss n'y sont pas
  sensibles (la page dit « some bosses » sans les nommer).
- **[choix]** **Gravitonomy Pike** (`Content/Items/Weapons/Melee/GravitonomyPike.cs`) : lance des valeurs de l'infobox
  (257 dégâts, use 18, rareté 15). Chaque coup tire un rayon qui traverse les murs et cherche faiblement ; à moins de 8 blocs
  d'un ennemi ou en le touchant, il se divise une fois en 3 rayons à 50 % qui cherchent les ennemis ; la lance attire les
  ennemis à moins de 25 blocs vers celui qu'elle touche (pas les boss). Les quatre debuffs de la page ; invulnérabilité
  propre à chaque projectile (« ignores immunity frames »). Recette du wiki (WikiRecipes).

### Accessoires du 02/11 (`Content/Items/Accessories/`)

- **[choix]** **Ferro Claws** : valeurs de l'infobulle ; les éclats (2, à tête chercheuse, 30 blocs, 25 % des dégâts) partent
  au début de chaque coup d'une arme de mêlée qui frappe elle-même (ni fouets, ni armes qui ne font que lancer un
  projectile), s'il y a un ennemi à moins de 30 blocs ; éclats sans sprite (fumée sombre). Obtenues dans le Shimmer avec
  un Mechanical Glove après le Moon Lord (code : la table de la page Shimmer n'est pas lue par le générateur).
- **[choix]** **Icicle Ring** : -15 PV/s tant que la vie dépasse le tiers de la vie maximale (arrondi au-dessus), mana à
  0, +50 % de dégâts magiques (page). Sans source tant que le Frost Imp n'existe pas (TODO).
- **[choix]** **Disorderful Soul Artifact** : réduction des dégâts mise à 0 après tous les autres effets ; vitesse
  (course, accélération, bottes) ×2 ; vitesse d'attaque +200 % pour toutes les classes. Recette du wiki.

### Gullet Worm (`Content/NPCs/Critters/GulletWorm.cs`, 02/11)

- **[choix]** Bestiole de la Blood Moon (page) : 10 % de chances en cassant un tas de cailloux ou de débris naturel (petit
  ou grand) pendant une Blood Moon (« Objects that have a chance to spawn critters » : interprété ainsi) ; IA du ver ; un
  seul dessin (celui de l'objet). Objet : appât de puissance 120, pile de 999 (page). « Higher chance to catch enemies
  during a Blood Moon » : 1 chance sur 6 de plus de remonter un ennemi de la Blood Moon du jeu (Zombie Merman, Wandering
  Eye Fish ; en Hardmode aussi Goblin Shark et Blood Eel). Cage (Gullet Worm Cage) pas encore faite.
- **[choix]** **Worm Meal** (`Content/Items/Accessories/WormMeal.cs`) : valeurs de la page ; les vers parasites (sprite du
  Gullet Worm, l'image de la page) sortent des coups des sbires et de leurs projectiles, courent et sautent, s'accrochent
  et mordent toutes les 40 ticks pendant 2 s puis « explosent » sans dégâts (la page n'en donne pas) ; 5 s sans cible :
  même fin. 5 vers au plus.

### Munitions portées (`Content/Legacy/Items/LegacyAmmo1102.cs`, 02/11)

- **[choix]** **Arctic Arrow**, **Enhanced Nano Round** (et ses Nanomachines), **Superball Bullet** : code de 2.0.1.005,
  valeurs des infobox (dégâts, pile de 9999, prix, rareté), recettes du wiki. **[technique]** Le bonus « point blank » du
  vieux code n'existe plus dans Calamity 2.2.2 : retiré. Laissées : Explosive Shotgun Shell (seulement pour l'ancienne
  Hydra, qui n'en utilise plus), Frostspark Bullet (page « historique »), Grenade Shells (pas dans les candidats).

### Flahmes, Flah Round, Flarrow (02/11)

- **[choix]** **Flahmes** (`Content/Buffs/Flahmes.cs`) : -500 PV/s (page) ; « damage reduction reduced by 35% » lu comme 35
  points de réduction en moins (jamais sous 0), appliqué par-dessus le calcul de Calamity.
- **[choix]** **Flah Round** (`Content/Items/Ammo/FlahAmmo.cs`) : explose et rebondit sur un ennemi ou un bloc, 9 fois ;
  petites explosions de 3 blocs à 33 % des dégâts, grande explosion finale de 8 blocs à 150 % avec Flahmes 3 s (page).
  **Flarrow** : cherche lentement 2 s puis fonce à 30 vers sa cible à travers les blocs ; sans cible, continue tout droit.
  Valeurs des infobox (rareté 16), recettes du wiki (4999 par Flahium Bar, Draedon's Forge).

### Potions portées (`Content/Legacy/Items/LegacyPotions1102.cs`, 02/11)

- **[choix]** **Holy Wrath**, **Penumbra**, **Profaned Rage**, **Titan Scale**, **Triumph** : effets du vieux CalamityPlayer
  (les buffs n'y mettaient qu'un drapeau), corrigés par la page quand elle diffère : Penumbra +15 % de discrétion en
  bougeant, +15 % à l'arrêt la nuit, 20 % pendant une éclipse (le vieux code : +10 % / +15 %) ; Profaned Rage +5 % de
  vitesse pendant le vol (absent du vieux code) ; Titan Scale : 10 s de bonus après un coup de vrai corps-à-corps (vieux
  code) ; Triumph : -15 % × la vie manquante de l'ennemi. Valeurs des infobox, recettes du wiki. Tesla Potion pas encore
  portée (aura et debuff Galvanic Corrosion).

### Armes portées (`Content/Legacy/Items/LegacyWeapons1102.cs`, 02/11)

- **[choix]** **Monkey Darts**, **Sky Stabber**, **Sticky Spiky Ball**, **Bouncy Spiky Ball**, **Verdant**, **Golden Gun** :
  code de 2.0.1.005, valeurs des infobox, recettes du wiki. D'après la page : Sticky Spiky Ball Slimed 5 s et sept balles en
  frappe furtive (vieux code : 2 s, quatre) ; Bouncy Spiky Ball : en frappe furtive un seul ballon au bonus plus fort à
  chaque ricochet (+25 % au lieu de +10 %, chiffre choisi) ; Golden Gun : Ichor 8 s (absent du vieux code) ; Monkey Darts
  vendues 4 argent par le Bandit après Plantera, une chance sur deux de casser (vieux code : trois sur quatre).
  **[technique]** Le comportement collant de Calamity (CommonProjectileAI) est interne : la Sticky Spiky Ball se fixe à
  l'ennemi touché ou s'arrête contre un bloc avec un code simple. Le Sky Stabber supprime ses boules au clic droit
  directement (le drapeau killSpikyBalls de Calamity n'existe plus).
- **[choix]** **Gauss Dagger**, **Gauss Pistol**, **Magna Striker** (`LegacyWeapons1102b.cs`) : code de 2.0.1.005, valeurs des
  infobox (Gauss Dagger use 23, Gauss Pistol 110 dégâts au lieu de 150), recettes du wiki. Les deux armes Gauss utilisent la
  charge de Calamity (50 et 85). **[technique]** Le compteur de flux de Calamity (GaussFluxTimer) n'existe plus : un compteur
  par ennemi le remplace (+50 par coup, -1 par tick, flux à 60 : deux coups en moins d'environ une seconde) ; le son Gauss
  n'existe plus non plus : Gauss Pistol avec le son de tir plasma de Calamity, Magna Striker avec celui de l'Opal Striker.
- **[choix]** **Astral Blade**, **Coral Cannon**, **Clamor Noctus** (`LegacyWeapons1113.cs`, 13/11) : code de 2.0.1.005,
  valeurs des infobox et du texte (Astral Blade use 8 au lieu de 12 ; Coral Cannon use 30 au lieu de 20, Eutrophication
  0,25 s au lieu de 0,5 s ; Clamor Noctus : étoiles à 15 %, explosion à 135 %, Night Wyvern à 375 % au lieu de 100 % /
  100 % / 2500 % dans le vieux code). Chiffres choisis : chance de critique de l'Astral Blade = second tirage avec
  chance × (multiplicateur - 1) ; gros corail à 90 % de la vitesse (« slightly slower velocity ») ; une chance sur dix
  d'un Night Wyvern par projectile (vieux code) ; rayon d'explosion de l'étoile 40 px. Coral Cannon vendu par le Sea
  King sans condition (page). **[technique]** Le petit corail de Calamity est devenu un projectile de spy : copie à
  distance (SmallCoralShot) avec sa texture ; les étoiles se collent avec un code simple (comme la Sticky Spiky Ball) ;
  les débris du Night Wyvern (gores de 2.0.1.005) n'existent plus, remplacés par de la poussière.
  Laissés de côté : **Bazooka** (le système d'armes à usage limité et les Grenade Shells n'existent plus, recette avec
  Essential Essence Bar introuvable) et **Alpha Ray** (demande Genisis et Galactica Singularity, retirés aussi).
- **[choix]** **Plague Keeper**, **Poison Pack**, **The Enforcer** (`LegacyWeapons1113b.cs`, 13/11) : code de 2.0.1.005,
  valeurs des infobox (Plague Keeper use 19 au lieu de 20 ; Poison Pack use 18 au lieu de 19 ; The Enforcer use 16 au
  lieu de 17, rareté 14 au lieu de Dark Blue). Ajouts d'après les pages : nuage de la Plague Keeper à -40 % une seule
  fois en s'effaçant (le vieux code retirait 40 % à chaque mise à jour) ; God Slayer Inferno 5 s par les flammes de The
  Enforcer (absent du vieux code). Chiffres choisis : cinq flammes (vieux code), apparues au-dessus de l'ennemi touché
  (jusqu'à 200 px de côté, 60 px plus haut chacune) au lieu de près du curseur, pour suivre « near the enemy ».
  **[technique]** Nuage et flammes avec les textures actuelles de Calamity (VirulentWave, EssenceFlame).
- **[choix]** **Tesla Potion**, **Yharim's Stimulants**, **Divine Retribution**, **Hell's Sun** (`LegacyWeapons1113c.cs`,
  13/11) : code de 2.0.1.005, valeurs des infobox (Hell's Sun 85 dégâts au lieu de 240, use 14 au lieu de 15, multiplicateur
  de frappe furtive x0,12 gardé). Yharim's Stimulants : les sept effets de la page (le vieux code en avait d'autres :
  +10 défense, +25 % recul, +7,5 % vitesse de mêlée...). **[technique]** Tesla Potion : le drapeau `tesla` du Tesla's
  Amulet de Calamity existe toujours et donne l'aura (12 dégâts de la meilleure classe, pas 15 sans classe comme la
  page) ; quand le joueur a le buff de la potion, ses coups donnent en plus Static Discharge 3 s (l'« Electrified » du
  wiki) et Galvanic Corrosion 0,5 s (l'amulette seule : 1,5 s et 0,1 s, inchangé).
- **[choix]** **Fish of Light**, **Fish of Night**, **Molecular Manipulator** (`LegacyItems1113d.cs`, 13/11) : pêche des
  poissons selon 2.0.1.005 (Hardmode, couche des cavernes, prise peu commune, une chance sur sept ; jamais à la place
  d'une caisse, d'un poisson de quête ou d'une créature), pile de 9999 (page). Molecular Manipulator : les dix effets de
  la page à chances égales ; poussée de 1,875 bloc par seconde ajoutée à la vitesse, vers le haut ou sur le côté (Notes
  de la page ; le vieux code fixait la vitesse à 30 px par image, vers le haut ou le bas) ; dégâts de contact ±20 sans
  la mise à l'échelle par difficulté que décrit la page (jamais sous 0). **[technique]** Les changements de taille, de
  dégâts et de défense ne sont faits que chez le tireur (comme le vieux code) : pas synchronisés en multijoueur.
- **[choix]** **Dodu's Handcannon**, **Yanmei's Knife** (`LegacyWeapons1113e.cs`, 13/11) : code de 2.0.1.005, valeurs des
  infobox (Handcannon : vitesse 24 au lieu de 13). **À trancher** : la recette du wiki de Dodu's Handcannon demande le
  Pumplerfaust, objet de l'addon Community Remix qui n'existe pas dans le mod : l'arme n'est pas fabricable pour
  l'instant (proposition : recette de 2022 en Calamity++ avec la Pearl God, ou créer le Pumplerfaust).
  Yanmei's Knife : tous les effets Kami ont disparu de Calamity et sont réécrits d'après la page : Kami Injection = +15 %
  de vitesse de déplacement (et de vitesse max) et +15 % de dégâts, Kami Flu = réduction des dégâts x0,8 (sauf
  Dragonfolly, Polterghast, Providence) et 125 PV/s, 10 s chacun ; 3 s d'attente après chaque coup ; son de l'Adrenaline
  Mode (page). Chiffres choisis : traînée et lueur vertes faites de poussière et de teinte (la page parle d'images
  rémanentes) ; cibles = boss sauf segments de vers, mini-boss de la barre de vie de Calamity et de l'Acid Rain, et tout
  ennemi pendant qu'un boss est vivant (« serviteurs » : Calamity n'a plus sa liste).
- **[choix]** **Gatling Laser** (`LegacyWeapons1113f.cs`, 13/11) : code de 2.0.1.005, valeurs de l'infobox (43 dégâts au
  lieu de 50 ; rareté « a » de la page illisible : Dark Orange comme le vieux code). **[technique]** Les trois sons du
  Gatling Laser (début, boucle, fin) n'existent plus dans Calamity : sons de laser vanilla (Item157 au début, Item91
  toutes les 6 images, Item158 à la fin).
- **[choix]** **Old Power Cell**, **Shroomite Visage** (`LegacyItems1113g.cs`, 13/11) : code de 2.0.1.005, valeurs des
  infobox (Old Power Cell use 45 au lieu de 10 ; Shroomite Visage vendu 6 or). Lance-flammes = armes à distance qui
  utilisent du gel (Calamity n'a plus sa liste de lance-flammes) ; texte du bonus d'ensemble : celui de la shroomite
  vanilla.
- **[choix]** **Acidic Rain Barrel**, **Nychthemeron** (`LegacyWeapons1113h.cs`), **Sea Urchin** (`SeaUrchin.cs`) (13/11) :
  code de 2.0.1.005, valeurs des infobox et des pages. Acidic Rain Barrel : use 21 au lieu de 22 ; gouttes avec les trois
  debuffs de la page (Irradiated 3 à 5 s ; Poisoned 1 à 3 s une fois sur deux ; Sulphuric Poisoning 1 à 2 s une fois sur
  huit ; le vieux code ne donnait qu'Irradiated 3 s). Nychthemeron : use 19 au lieu de 20 ; la boule casse aussi quand
  elle s'arrête (page) ; rappel par clic droit comme le vieux code (la page décrit un rappel lent en maintenant le clic,
  rapide en le relâchant : pas fait). Sea Urchin : Venom 2 s au contact (vieux code, absent de la page), insensible à
  Kami Flu (page). **[technique]** Pas de bannière pour le Sea Urchin (la tuile de bannières de Calamity a changé).
- **[choix]** **Cosmic Elemental** (`CosmicElemental.cs`, 13/11) : code de 2.0.1.005 (IA du Granite Elemental, **traverse les
  murs** comme lui : ajouté le 30/11, 2e retour, il restait bloqué ; une chance
  sur cent du taux des cavernes), butin de la page (Bone Sword 4 %, Starfury 2 %, Enchanted Sword 1 %, Arkhalis 0,5 % ; le
  vieux code donnait 5 %, 2 %, 2 % et un Terragrim), immunités de la page (Confused, Poisoned, Kami Flu). Cosmic Stone et
  Arcanoid Orb pas encore dans le mod (TODO). Pas de bannière, comme le Sea Urchin. Écartés : **Astral Ice** (existe
  encore dans Calamity, déplacé : faux positif de legacy_extract) et **Drunk Princess** (PNJ toujours là sous un autre nom).
- **[choix]** **Calamitas' Brew** (`LegacyPotions1113.cs`, 13/11) : potion de 2022-10, valeurs de la page (Lime, 15 min).
  Le buff Abyssal Weapon inflige **Abyssal Flames** (`Content/Buffs/AbyssalFlames.cs`), debuff créé d'après sa page (en
  2022, la potion donnait déjà les Brimstone Flames de Calamity, et Abyssal Flames n'existe plus) : pas de régénération,
  -6 défense, joueur -8 PV/s, ennemi -62,5 PV/s (78,5 avec Oiled), ennemi teinté de noir avec des particules rouge
  sang. Durées de la page : 6 s une fois sur quatre, 4 s ou 2 s sinon. Icônes des deux buffs : images du wiki. TODO :
  Supreme Calamitas, ses frères, Sepulcher et les Soul Seekers devraient l'infliger au joueur (page).
- **[choix]** **Aero Dynamite** = la Skynamite actuelle (même projectile AeroExplosive,
  renommée par Calamity) : renommage ajouté au glossaire, pas de portage.
- **[choix]** **Revengeance**, **Death** (`DifficultyItems.cs`, 13/11) : objets de 2022 portés dans les deux modes ; ils
  passent par le sélecteur de difficulté de Calamity (qui les a remplacés), donc l'icône et les messages restent
  cohérents. Désactiver Revengeance revient en Expert, désactiver Death revient en Revengeance. Recette « à un autel,
  sans ingrédient » codée à la main (WikiRecipes ne lit pas une recette vide) ; dans le Starter Bag en Expert (pages).
- **[choix]** **Alpha Ray** (`LegacyWeapons1113i.cs`, 13/11) : code de 2.0.1.005, valeurs de l'infobox et de la page (rareté
  14 au lieu de Dark Blue). Finalement portable : la « Genisis » du wiki est la Genesis renommée de Calamity et la
  Galactica Singularity est déjà un matériau généré (correction de la note du lot précédent).
  **[technique]** Alias de recette « Genisis » -> Genesis (glossaire) : l'arme de Calamity n'est pas renommée, car le wiki
  a aussi une page Genesis (objet de l'addon Catalyst).
- **[choix]** **Elemental Excalibur** (`LegacyWeapons1113j.cs`, 13/11) : code de 2.0.1.005, valeurs de l'infobox et de la
  page (use 13 au lieu de 14 ; soin de 10 à 19 PV au lieu de 10 à 12 ; rareté arc-en-ciel = celle des objets Expert sans
  être un objet Expert, comme le dit la page). Ajout d'après la page : 13e couleur, le **gris**, absent du vieux code
  (12 couleurs) : traverse blocs et ennemis ; chiffre choisi : une chance sur cent de lâcher une pièce de platine à
  l'impact. Greatsword of Blah : l'arme renommée de Calamity sert à la recette.

### Gel armor (`Content/Items/Armor/GelArmor.cs`, 18/11)

- **[choix]** Ensemble inventé par le wiki (page Gel Armor), dans les deux modes : valeurs des infobox de chaque pièce
  (le texte de la page dit 4 % de critique sur les casques, les infobulles 3 % : infobulles retenues), rareté 4, prix de
  vente des infobox. Bonus d'ensemble de la page : saut plus haut (+1/3 comme la Statigel, « 3 blocs »), +6 % de vitesse
  de saut, saut supplémentaire de la Statigel (particules de gel), 30 images d'invulnérabilité de plus après un coup de
  plus de 100 dégâts ; Helm +200 d'aggro ; Hood +6 % de dégâts des sbires, +1 sbire et un Baby Slime vanilla à 13
  dégâts ; Mask : furtivité de spy jusqu'à 50. Chiffre choisi : recul des sbires +50 % pour le Hood (« increased »).
  Mask : 15 % de chance de ne pas consommer une arme de spy consommable.
- **[technique]** Pas de planches portées sur le wiki : rendu des pièces Statigel de Calamity en attendant des sprites
  (`docs/SPRITES.md`, section 2).

### Bâtons écureuils (`Content/Items/Weapons/Summon/SquirrelStaves.cs`, 18/11)

- **[choix]** Sept tourelles inventées par le wiki (Knight, Baron, Viscount, Count, Duke, Prince, King), dans les deux
  modes, sprites du wiki (tourelles et bâtons, une image chacune, sans animation). Valeurs des infobox (dégâts, recul,
  mana 12, use 34, rareté ; la pile de 4 du Baron est ignorée). Attaques d'après les pages, avec des chiffres choisis :
  tir toutes les 40 images (Duke toutes les 8, King toutes les 50), portée 960 px comme le Squirrel Squire ; Knight :
  couteau qui perce une fois ; Baron : Prism Shard qui perce une fois puis 2 ou 3 éclats à moitié des dégâts ; Viscount :
  pieu qui perce sans fin ; Count : boule de feu chercheuse, explosion de 64 px, On Fire! 3 s ; Duke : bulles chercheuses
  à moitié des dégâts ; Prince : explosion de 160 px puis trois boules de feu du Count à moitié des dégâts, Holy Flames ;
  King : colonne de lumière de 480 px sur la cible, Holy Flames. Chute lente (2,5 px par image au plus) ; posées au
  curseur à 600 px au plus. **[technique]** Projectiles avec les textures vanilla (couteau, pieu, boule de feu, bulle,
  Inferno) et le Prism Shard de Calamity.

### Spy Emblem (renommage, 18/11)

- **[choix]** La **Spy Emblem** du wiki est la Rogue Emblem de Calamity (même effet, même butin du Wall of Flesh ; le
  vocabulaire « rogue → spy » l'affichait déjà ainsi) : renommage ajouté au glossaire pour que l'index la relie et que
  les valeurs de l'infobox s'appliquent (rareté 4, vente 2 or 40).

### Armes du wiki du 18/11 (`Content/Items/Weapons/WikiWeapons1118.cs`)

- **[choix]** **Terriblade**, **Sea Stone Sickle**, **Auric Sword**, **Raito**, **Majestic Gar**, **Sea Stone Shuriken**,
  **Dirt Clump**, **Sillyshark** : objets inventés par le wiki, dans les deux modes, sprites et valeurs des infobox.
  Chiffres choisis : Terriblade — l'effet est tiré à chaque coup (9 à chances égales) ; glaçon à moitié des dégâts ;
  éclair = colonne de 600 px à un endroit au hasard de la moitié basse de l'écran ; « Electrified » = Static Discharge de
  Calamity ; Bleeding vanilla (sans effet sur les ennemis) ; 8 éclats à 20 % ; la lame lancée revient au joueur
  (boomerang : se plante jusqu'à 5 s ; ricochet : 4 rebonds, rebondit sur l'eau) ; saut vers le haut à 14 px par
  image. Majestic Gar : « très grande portée » = taille x1,5, la baisse de défense est permanente pour l'ennemi.
  Raito : vraie mêlée, taille x1,4. Sea Stone Shuriken : une chance sur quatre de le récupérer. Dirt Clump : 5 fragments
  qui cherchent les ennemis à 200 px. Sillyshark : 3 à 5 crottes de nez (poussière verte, sans dégâts), Vaporfied 1,5 s
  par les balles, taille d'affichage x0,75 (sprite du wiki très grand).

- **[choix]** (suite, `WikiWeapons1118b.cs`) **Smoldering Seahorses**, **Aflaming Crystalliser**, **Moonstone Knives**,
  **Ethereal Knives**, **Heavenwing Staff**, **Eye of Light**, **Wooden Butterfly Staff**, **Crustalline** : sprites et
  valeurs des pages. Chiffres choisis : hippocampe chercheur à 500 px (On Fire! 2 s, élément Fire de la page) ; orbe
  d'améthyste qui tire un cristal toutes les 20 images (projectiles en poussière et cristaux vanilla teintés : pas de
  sprite sur le wiki) ; 3 éclats ricochants par cristal ; Ethereal Knives : 8 couteaux par utilisation (use 3, 24 images),
  explosion de 80 px à moitié des dégâts ; chauves-souris (texture de la Hellwing, teinte dorée) apparues 60 à 160 px
  au-dessus du curseur ; Eye of Light : une étoile toutes les 12 images, portée 800 px ; papillons : suivent le joueur,
  portée 600 px, s'éloignent après chaque charge ; Crustalline : un tour de 40 images à 70 px, se plante 2 s,
  5 fragments à moitié des dégâts en frappe furtive, bruit de verre brisé (le son de Providence n'est pas repris).
  **Wulfrum Shock Cutter** (ingrédient du Crustalline) : rafale de 3 (use 4, 12 images), clic droit maintenu = retour
  des cutters ; frappe furtive : 1,6 fois plus rapides, deux coups chacun ; pas encore obtenable : son butin vient de
  **The Inventors**, boss inventé pas encore dans le mod (le Crustalline ne se fabrique donc pas encore).

### The Inventors (`Content/NPCs/Inventors/`, `Content/Tiles/WulfrumSignalTransmitter.cs`, 18/11)

- **[choix]** Boss inventé par le wiki (page The Inventors), dans les deux modes : John et Jane Wulfrum, vie et dégâts
  par difficulté de la page (450/520/564/640 chacun, 10/16/20/25), défense 10 et 4, réduction des dégâts 5 %, sprites
  du wiki (une image chacun, pas d'animation). Invoqués par une Draedon Power Cell (consommée) sur le Wulfrum Signal
  Transmitter ; l'Energy Core (consommé) passe avant et lance un signal de 30 s (1 à 4 robots Wulfrum toutes les 4 s).
  Attaques de la page avec des chiffres choisis : marche 2,4 (3,6 à 75 %), ruée de 30 images à 12 px/image toutes les
  200/160/120 images (normal/Expert/Revengeance), 3 Wulfrum Bolts en éventail au début et à la fin des ruées (50 %),
  saut chargé 1 s puis retombée à 18 px/image toutes les 7 s (25 %) ; Jane : flèche toutes les 75/60/45 images (Death
  ÷1,3), éventail de 5 couteaux ou Blunderbuss (5 plombs) toutes les 210 images (150 en Revengeance), épée à moins de
  90 px. Death : une série d'attaques d'avance et vitesse x1,4. Bouclier : celui qui a passé plus de seuils que l'autre
  est invincible. Celui qui est le plus loin du joueur saute vers l'autre au bout de 3 s à plus de 900 px. Dégâts des
  projectiles ramenés à ceux de la page malgré le multiplicateur Expert du jeu.
  Butin : le sac (Expert) ou le butin normal tombe avec le second vaincu ; les noms « Egbert » de la page sont du
  vandalisme des objets Wulfrum : Wulfrum Metal Scrap 16 à 26, Energy Core 1 à 2, Energy Orb, Conquest Fragment, une
  arme parmi Wulfrum Blunderbuss, Wulfrum Prosthesis, Wulfrum Shock Cutter ; Lesser Healing Potion 8 à 14 ; Metabolic
  Converter dans le sac en Revengeance. Pas encore faits : masques, trophées, relique, lore, et l'« Aftermath » de la page (Energy Orbs des robots Wulfrum, minerais qui poussent, Desert Medallions des
  Cnidrions, Hive Mind invocable seulement après).
- **[choix]** **Wulfrum Hardhat** (`Content/Items/Armor/WulfrumHardhat.cs`) : récompense du Taming des Inventors (tombe
  quand ils sont apprivoisés), 2 défense, immunité aux pièges = projectiles « trap » du jeu et rochers ; planche portée
  fabriquée depuis l'image « Equipped » du wiki (à refaire : `docs/SPRITES.md`).
- **[choix]** Taming (page Taming : « Give the Inventors a Diamond Ring ») : la Diamond Ring s'utilise (tenue en l'air)
  à moins de 15 blocs de John ou de Jane, elle est consommée et ils sont apprivoisés ; mêmes règles que les autres
  (ne pas les blesser). Mêmes conditions dans les deux modes (à trancher : difficulté de Calamity++).

### Objets du wiki du 19/11 (`Content/Items/PermanentBoosters/WikiBoosters.cs`, `Content/Items/Tools/WikiTools1119.cs`)

- **[choix]** Bonus permanents **Bagel Nuts**, **Chez**, **Ham Pie**, **Juzie**, **KEX** : une fois par personnage (comme
  le Life Fruit), valeurs des pages. Chiffres choisis : Juzie « 40 % faster life regen ramping » = +0,4 au compteur de
  régénération par image ; Ham Pie : dégâts de défense de Calamity x0,5 (une Meld Blob une fois sur mille, page).
- **[choix]** **Draconic Elixir** : +20 % de temps de vol, +15 % de vitesse et d'accélération en vol, +16 défense ; la
  résurrection de Calamity (Silva, Auric) détectée au démarrage de son compte à rebours soigne à la moitié des PV, retire
  le buff, 1 min de Draconic Surge Cooldown et +30 s de Potion Sickness. **Potion of Triboluminescence** : Hunter,
  Spelunker, Dangersense et l'Omniscience de Calamity (la mise en valeur des projectiles amis n'est pas faite).
  **Stratus Beverage** : -33 % de dégâts ; chaque tir d'une arme à projectiles ajoute deux étoiles Stratus chercheuses
  (aux dégâts de l'arme, classe la plus forte du joueur) ; ne compte pas encore comme deux alcools.
- **[choix]** **Anti-Starspawn Ointment** : armes et accessoires lâchés par un ennemi supprimés si le joueur le plus proche
  est dans l'Astral Infection avec l'ointment en favori. **Rod of Misery** : symétrie en X, en Y ou les deux (un tiers
  chacun), pas de téléportation dans les blocs. **Wulfrum Mining Helmet** : trésors (Spelunker), immunité aux pièges du
  Hardhat, lumière bleue devant le joueur ; planche portée découpée dans l'image « Equipped » du wiki. **Jellyfish
  Cannonball** : la fabriquer donne un Cannonball Jellyfish au lieu de l'objet (page) ; TODO : munition du Cannon.
- **[choix]** Armes du 19/11 (`WikiWeapons1119.cs`, `1119b`, `1119c`), sprites et valeurs des infobox ; chiffres choisis :
  Fakenado : un requin toutes les 30 images, portée 700 px. Onyx Purge : 3 lasers + 1 éclat par tir (explosion 80 px).
  Interfacer Staff : 5 rebonds, un petit rayon (1/3 des dégâts) toutes les 12 images vers un ennemi à 300 px. Exif Fist
  / Hand of God : explosion en 4 à 6 étoiles à moitié des dégâts ; explosion finale du Hand of God réduite à 100 blocs
  (la page dit 300) à x3 dégâts. Celesticus : classe « moyenne » de Calamity (tous les bonus), pas de reforge, cristaux
  à 25 % des dégâts de base. Supercharged Dart Blaster : sans munition ; onde qui grandit 1,5 s puis 9 ondes à moitié.
  Twentloon / Twenty-Twloon : harpons d'affilée (un par image) avec le harpon du Triploon porté. Terra Bow : Lunar Bolts
  du Lunarian Bow de Calamity. Elemental Bow : 7 couleurs dans un ordre au hasard. Rods from God : soleil à x5 dégâts,
  perdu s'il est relâché avant 10 s ; explosion de 100 blocs. Grand Gar : explosion de 120 px, traits à 1/3 des dégâts,
  orbe de soin de 5 PV. Deeepscale Bomb : explosion de 200 px qui blesse aussi le joueur ; casse dans un rayon de 3
  blocs l'Abyss Gravel, la Voidstone, le Pyre Mantle et la Planty Mush. Stellar Kunai : chargés au bout de 60 images,
  explosion de 64 px. Catastrophe Claysiphonophore : éclairs de couleur de la Catastrophe Clay en dégâts d'invocation.
  Virid Vangar : un coup toutes les 20 images, Poisoned 4 s. Pastranion : filament toutes les 20 images (8 en frappe
  furtive), 320 px (640). Vermillion Angel : éclat tous les 12 pas, Vermillion Blast de 160 px (6 coups), hexagramme de
  12 éclats en frappe furtive. Breakthrough : « Frozen » = Glacial State 2 s ; ennemi gelé frappé = x3 et éclats de
  glace. Summit Breaker : arracher = x4 dégâts ; la traînée de plasma de son animation n'est pas faite.
  Pas encore faites : Garth, Justice and Splendor, Worst Prism (plus complexes).
- **[technique]** `gen_items.py` génère aussi les objets de type « Item » qui servent à une recette ou se disent matériau
  (chaîne de la Flah : Derelah, Molten Flah, Hemorraize, Meld Flah, Empress Flah, Washed Flah).

### Poissons-sacs du wiki (`Content/Items/Fishing/WikiFishBags.cs`, 19/11)

- **[choix]** **Front Gar**, **Rear Gar**, **Side Gar**, **Flahr** : 10 % des prises peu communes dans leur zone, après le
  boss de la page (pas à la place d'une caisse, d'un poisson de quête ou d'une créature) ; contenu des pages (Flah Seeds
  du Flahr : TODO, pas encore dans le mod). **Tar Gar** : « commonly » = une prise commune sur quatre dans la Corruption
  ou le Crimson la nuit ; clic droit : Slime Rain (refusé si elle est déjà en cours).

### Ennemis générés (`tools/gen_enemies.py`, `Content/NPCs/WikiEnemy.cs`, 19/11)

- **[choix]** Les ennemis inventés par le wiki (pages « new » à infobox de PNJ de type Enemy, Flying Enemy ou Slime, avec
  un sprite, hors vers, boss et pages historiques ; les pages d'addon comptent comme les autres, section 11 : 91) sont créés depuis leur infobox, dans les deux modes, sans
  classe dédiée : vie, dégâts de contact (premier nombre), défense, résistance au recul, argent, debuff au contact
  (trouvé par son nom affiché, ignoré s'il n'existe pas), sprite du wiki. IA vanilla la plus proche de la page :
  slime (« Slime AI » ou type Slime), chauve-souris (« Bat AI »), Demon Eye (yeux et volants), zombie sinon. Le butin
  vient de WikiLoot et les éléments d'ElementData, par le nom ; les comportements décrits seulement dans le texte
  (tirs, phases, Death Mode) ne sont pas faits : à donner à ceux qui le méritent une classe dédiée.
- **[choix]** Apparition : zones tirées de « environment » (Surface, Underground, Cavern, Snow, Desert, Jungle, Ocean,
  Underworld, Dungeon, Space, Hallow, Corruption, Crimson, Mushroom, Temple, Brimstone Crag, Sulphurous Sea, Abyss,
  Sunken Sea, Astral Infection), Hardmode / après le Moon Lord d'après l'infobox, la nuit si le texte le dit ; 5 % du
  taux normal (1 % au-delà de 5 000 PV), jamais en zone sûre ni pendant une invasion. Pas d'apparition naturelle pour
  les ennemis sans zone (41 : ennemis d'événements ou de boss inventés) ni pour ceux manifestement mal classés (plus de
  2 000 PV sans « hardmode », plus de 30 000 PV sans « postml », comme les ennemis Exo).
- **[choix 04/12]** IA vanilla élargie (lot 124) : licorne (Unicorn AI, charge) quand le champ « ai » dit « Unicorn »
  ou que la page dit qu'il « charge(s) at / and / toward / into » le joueur (Boar Cat, Frost Hog, Angry Dog, R.OST,
  Blockhound, Everquartz, Exoquartz) ; Meteor Head quand la page le cite (Astral Head : vole à travers les blocs) ;
  harpie (« Harpy AI », Diviner Valkyrie : tire les plumes de la Harpy), lanceur de sorts (« Caster AI », Cuboid Curse,
  Frost Imp : se téléporte et tire les sphères du Dark Caster), tortue (« Tortoise AI », Sand Tortoise). Les tirs
  repris de l'ennemi vanilla gardent leurs dégâts vanilla. « Charge up » (Exo Obelisk) ne compte pas.

### Textures du wiki sur Calamity (`Assets/Overrides/`)
- **[validé 21/10]** Icône du wiki pour Moon Burnt (au lieu de celle de Nightwither), y compris dans l'affichage de
  debuffs de Calamity au-dessus des boss.
- **[validé 31/10]** **Objets animés** (77 sautés jusqu'ici par `gen_sprites.py`) : l'image du wiki est comparée à
  chaque image de la planche (recadrées). 25 en sont une : animation de Calamity gardée. 27 montrent un autre dessin
  (Abyss Bar, Astral Bar, Cosmilite Bar...) : image fixe du wiki, animation coupée en jeu (`Generated/static.json`,
  rétablie au déchargement). 22 aliments et boissons (Vodka, Baguette...) : leur planche de 3 images (inventaire, en
  main, consommation) est refaite avec l'image du wiki, sans rien couper. **[technique]** 3 objets qui découpent
  eux-mêmes leur planche ou rechargent leur texture par son chemin gardent leur sprite et leur animation : Graydron
  (Murasama), Telluric Glare, Auric Bar (sinon image invisible, ou plantage du dessin de la lueur). Mêmes règles de
  mode qu'avant : objets renommés (Abyss Bar, Phantoplasm, Astral Arcanum, Core of the Blood God) dans les deux modes,
  officiels en Full Fandom seulement. Liste complète : `reports/sprites.md`.
  **[technique]** Ceux qui se dessinent eux-mêmes dans l'inventaire avec un décalage réglé pour leur sprite (Abyss Bar
  +5/-12 px, Dynamo Stem Cells, Soul of Cryogen, The First Shadowflame, Shattered Community) : leur dessin propre est
  sauté quand l'image du wiki est appliquée, le jeu la dessine centrée (détour sur leur PreDrawInInventory).

- **[choix]** **Sandy Angling Kit** porté depuis 2.0.1.005 (retiré de Calamity, lâché par le Desert Scourge sur le
  wiki) : chances du vieux code, identiques à la page ; pile 9999 et sans valeur (infobox).

- **[validé 22/10]** **Sprites du wiki** pour les objets de Calamity dont l'image diffère (`tools/gen_sprites.py`,
  `reports/sprites.md`) : objets **renommés** (Conquest Fragment, Divine Bar, Victide Bar...) → sprite du wiki dans
  **tous les modes**, comme leur nom ; objets **officiels** au sprite refait par Calamity depuis 2022 → sprite du wiki en
  **Full Fandom** seulement (Calamity++ garde le sprite actuel).
- **[validé 30/10]** Nos propres objets (portages, créations) dont le wiki montre un autre sprite reçoivent le sprite
  du wiki **dans tous les modes** (« plus logique » : ces objets n'existent que par le wiki) :
  `gen_sprites.py` → `Generated/Items/`, `TextureOverrides` cherche la classe dans Calamity puis dans ce mod
  (une classe de Calamity du même nom est ignorée). 17 objets au 30/10, dont le Blood Clot Staff (retour de test).
  **[technique]** Les sprites de Terraria et de Calamity sont dessinés en blocs de 2×2 pixels : une image du wiki qui
  semble « agrandie x2 exactement » est en général à sa vraie taille ; ne la réduire que si elle dépasse 96 px (règle de
  `gen_sprites.py` et `gen_items.py`), jamais à la main avec `--scale 2` sans comparer à l'ancien sprite (erreur du 30/10 sur
  l'Exo Gladius et la Microcell Cut).
  **[technique]** Correction de la comparaison des images : `getbbox()` d'une image RGBA ne regarde que la transparence,
  et l'écart moyen incluait le fond transparent, si bien que des recolorations entières passaient pour « identiques ».
  Nouvelle règle : même image si même forme (≤ 2 % de pixels dont la transparence change) et ≤ 3 % des pixels visibles
  nettement différents (un canal à plus de 48). Résultat : ~120 objets de Calamity en plus reçoivent leur sprite du wiki.
  **[technique]** Icône seulement (la hitbox garde sa taille). Images « presque identiques » (compression WebP, x2)
  comptées comme identiques. Ignorés : objets animés de Calamity (76, dont Abyss Bar, Cruel Jewel, Graydron : le wiki
  n'a qu'une image fixe, et Graydron dessine ses propres textures), murs (le wiki montre le mur posé), illustrations
  de plus de 96 px. Une image faite à la main dans `Assets/Overrides/Items/` passe avant.
  **[technique] (03/12)** Nos objets : l'image du code est cherchée là où tModLoader la charge (chemin du namespace, ou
  `Texture =>` de la classe), et plus à côté du `.cs` : les portages rangés sous `Content/Legacy/` dans un fichier commun
  étaient sautés sans message (retour sur la Purified Jam). Seules les classes d'objets non abstraites sont comparées (pas
  les tuiles Flah / Hypercomputer). 7 objets reçoivent ainsi le sprite du wiki : Purified Jam, Calamitas' Brew, Astral
  Blade, Corrupted et Crimson Crusher Blade, Shadowdrop Staff, Star Cannon EX.
  **[technique] (03/12)** `wiki_index.py` suit les noms de Calamity qui renvoient à une autre clé
  (`{$NPCs.SeaMinnow.DisplayName}`) : Bloodworm, Sea Minnow, Twinkler, Piggy et Baby Flak Crab sont reconnus comme
  officiels (stats et sprites du wiki comme les autres) ; Piggy et Baby Flak Crab n'existent plus en double comme
  matériaux générés.

- **[choix]** Portages de la nuit du 22/10 (vieux code de 2.0.1.005, valeurs du wiki là où elles diffèrent) :
  **Bleached Angling Kit** (table de sa page), **Seabound Staff** (réutilise le sbire et le buff du Brittle Star
  Staff actuel), **Effluvium Bow** (Mist Arrow de Calamity ; l'option « tir à bout portant » n'existe plus),
  **Regenator** (effet disparu du code actuel : repris de 2.0.1.005, vie max x0,5, régénération +12), **Storm Spray**,
  **Aquatic Discharge** (use 12 ; étincelles quand le coup **tue**, comme le dit la page, au lieu de chaque coup).
  **[technique]** « Calamitas Mask » = l'actuel Calamitas Clone Mask : simple alias.
  Second lot : **Solar Flare** (yoyo de Providence), **Diseased Pike** (lance de la Plaguebringer Goliath),
  **Crimslime Staff** / **Corroslime Staff** (The Slime God ; use 29 du wiki ; leurs indicateurs du vieux
  CalamityPlayer remplacés par le buff du sbire). Valeurs identiques au vieux code sauf mention.
  Troisième lot : **Gehenna** (Brimstone Flames 10 s du wiki au lieu de 4 s ; compte à rebours dans un ModPlayer),
  **Shock Grenade** (use 17, pile 9999, recette du wiki : 2 Grenade, 1 Bomb, 5 Stratus Brick → 100).
  Quatrième lot : **Mana Jelly**, **Fungal Carapace**, **Amidias' Spark** (effets « quand on est touché » repris du
  vieux CalamityPlayer dans un ModPlayer), **Energy Staff** (remplacé par la Sanctified Spark en 2023 ; réutilise sa
  tourelle Profaned Energy ; remplacé le 22/10 par la tourelle **immobile** de 2.0.1.005, la version actuelle suit le
  joueur). **Beetle Juice** : matériau simple, généré par `gen_items.py` comme les autres.
  Cinquième lot : **Starfall** (50 dégâts du wiki au lieu de 57), **Storm Dragoon**, **Soul Edge** (use 22).
  **[choix]** Renommage : Starspawn Helix Staff → **Godspawn Helix Staff** (Calamity l'a seulement renommé).
  **[technique]** L'index ignore les noms restés dans la localisation de Calamity sans classe derrière (Beetle Juice,
  Cosmic Guardian, Exo Freeze passaient pour « officiels » alors qu'ils sont à porter).
- **[choix]** Groupe « One of the following N items » dont le jeu ne donne qu'une partie (Desert Scourge : Calamity a
  gardé Barinade et Scourge of the Desert, remplacé les autres) : les objets absents sont ajoutés un par un avec leur
  chance de la page (Seabound Staff, Storm Spray, Aquatic Discharge à 25 %), en plus du groupe du jeu.
- **À faire** : Gravistar Sabaton et Blazing Core (effets à recréer). Le Shortstrike est fait (section 8 bis).

- **[validé 28/10]** **Galileo Gladius** et **Cosmic Shiv** refaits par Calamity après 2.0.1.005 : en Full Fandom, ils
  retrouvent leur fonctionnement de 2.0.1.005, que décrit leur page (`Common/Legacy/FullFandomLegacyWeapons.cs`,
  projectiles portés dans `Content/Legacy/Projectiles/Melee/`) ; Calamity++ garde les armes actuelles. Cosmic Shiv : orbe
  cosmique ondulant puis à tête chercheuse, qui appelle 3 lames et 6 à 10 étoiles. **[choix]** Durées de debuff de la page
  (planètes : Moon Burnt 5 s au lieu de 4) ; un coup par estoc (le vieux code touchait à l'aller et au retour) ;
  l'explosion de l'orbe agrandit sa hitbox au lieu de frapper à la main.
- **[validé 28/10]** Galileo Gladius en Full Fandom : l'animation de l'arme actuelle de Calamity (épée tenue, lame
  lumineuse), réduite (portée 84 px au lieu de 192, lame lumineuse 0,65 au lieu de 1,55, arme plus avancée dans la main),
  avec les dégâts de 2.0.1.005 ; un coup direct fait tomber une planète (15 frames entre deux) sans croissant, un estoc
  dans le vide tire le croissant de lune (un tiers des dégâts) ; pas de lancer ni de Stratus Starburst (le compteur
  « Starburst » en haut à gauche n'apparaît plus en le tenant). **[choix]** Les
  chiffres de la réduction, à ajuster en jeu.
  Notre page Galileo Gladius décrit ce comportement sans `{{mode}}` : c'est le Full Fandom voulu, le texte du Fandom
  (croissant à chaque coup, pluie de planètes) reste dans `fandom_dump_txt/`.
- **[validé 28/10]** **Spore Knife** : la page décrit l'épée courte de mêlée que Calamity a retirée en juin 2022 (avant
  2.0.1.005) puis refaite en couteau de lancer rogue. Full Fandom : épée courte (estoc, true melee, nuage de spores vanilla
  au coup, moitié des dégâts de base) ; Calamity++ : l'arme rogue de Calamity, qui garde le Shortstrike (clin d'œil).

### Butin des ennemis du wiki (`Content/Items/Weapons/WikiWeapons1119d.cs`, 19/11)

Valeurs des infobox ; les objets tombent par WikiLoot (pages des ennemis).

- **[choix]** **Creature Capsule** : explosion (son et poussière) ; fantôme de 6 s, tire une Lost Soul alliée (un quart des
  dégâts) toutes les 30 images sur l'ennemi le plus proche à 600 px. « Capture » = mort instantanée d'un non-boss sur un
  critique de la capsule (les fantômes ne capturent pas) ; la capsule elle-même ne fait plus de critique normal.
- **[choix]** **Guardians Wrath** : clic gauche = estoc (IA du Trident) ; clic droit = trident lancé (gravité légère) qui
  se plante dans un bloc ou un ennemi ; clic droit à nouveau = éclair de 5 x les dégâts sur 160 px (Electrified 2 s) et le
  trident disparaît (« revient » : l'arme ne quitte jamais l'inventaire, on ne peut juste plus l'utiliser tant qu'il est lancé).
- **[choix]** **Hailberd** : cercle de 220 px autour du curseur, accélération x1,06 jusqu'à 26 px/image, 3 ennemis
  traversés, Frostburn 3 s.
- **[choix]** **Pizza Wheel** : une pizza (texture de la Pizza vanilla) part de chaque bord de l'écran à la hauteur du
  curseur, 14 px/image, frappe chaque ennemi une fois.
- **[choix]** **Sign of the Operator** : arme maintenue (canalisée) ; la page flotte à 50 px vers le curseur et lâche une
  tentacule toutes les 6 images (portée courte, 2 ennemis) qui désigne la cible des sbires comme un fouet.
  « Operator Sickness » n'existe pas : **Ichor 3 s** à la place (TODO si la page du debuff est faite).
- **[choix]** **Elder Berry** : bonus permanent (WikiBooster) ; touche « Elder Berry Dash » (F par défaut) : vitesse
  horizontale 14 dans la direction tenue, 1 s d'attente.
- **[choix]** **Metamorphic Stone** : sbire sans place (accessoire), sprite de l'Earth Elemental réduit à 35 % ; toutes les
  2 s une attaque à tour de rôle : ruée (contact pendant la ruée), 4 rochers du Staff of Earth (un tiers des dégâts),
  coup de bras à x6 sur 90 px (War Cleave et Armor Crunch 3 s).

### Lot H du 19/11 (`Content/Items/Weapons/WikiWeapons1119e.cs`)

Valeurs des infobox. Molten Piercer, Obsidigun et The Generator tombent de **Pyrogen** (boss fait plus tard le 19/11).

- **[choix]** **Axisdriver** : rafale = 3 tirs à 4 images puis 27 d'attente (39 en tout, la valeur `use`) ; balles
  exo à 4 mises à jour par image, 10 ennemis ; clic droit 39 images ; explosion de 130 px (moitié des dégâts de la balle
  chercheuse) avec l'image de l'explosion de prisme de Calamity ; éclairs élémentaires à un tiers des dégâts.
- **[choix]** **Elemental Saw Launcher** : charge jusqu'à 2 s (vitesse de lancer 18 à 30), lancée 45 images puis retour ;
  souffles à la moitié des dégâts ; explosion du rappel x3 ; Light Disc vanilla en guise de scie (pas de sprite).
- **[choix]** **Obsidigun** : vitesse 28 avec 2 mises à jour (le `velocity = 56` du wiki) ; 4 éclats à un tiers des dégâts.
- **[choix]** **Onyx Minigun** : tir d'onyx = Black Bolt vanilla (comme l'Onyxia de Calamity) à 170 %, 4 paires de balles. Sa seule recette est à l'Aquatic Hypercomputer ERM (page d'addon, station pas encore faite) : pas fabricable pour l'instant.
- **[choix]** **SDOMG** : 2 balles par tir ; dispersion de 0,3 à 0,02 rad en 600 images de tir (remise à zéro après 0,5 s
  sans tirer) ; « immobile » = vitesse < 0,1 ; rayon de 2000 px, x3 dégâts, une Plasma Grenade (Draedon's Arsenal de
  Calamity) au départ puis toutes les 5 s.
- **[choix]** **The Generator** : sceau à 8 px/image (le `velocity = 25` ferait traverser l'écran en une seconde), 2,5 s,
  attire les non-boss à 240 px.
- **[choix]** **Worst Prism** : 7 rayons (rouge On Fire!, orange Hellfire, jaune Ichor, vert Poisoned, cyan Frostburn,
  bleu Confused, violet Shadowflame ; Vaporfied 1,5 s pour tous), longueur 1600 px qui varie de ±240 px par image entre 0
  et 3200 ; mana prise toutes les 12 images.
- **[choix]** **Unending Void** : 8 orbes ; trou noir sur un coup = texture de l'Event Horizon de Calamity ; trou noir
  supermassif au curseur, 3 s, un orbe attiré toutes les 8 images depuis 600 px ; explosion sur 400 px, 12 orbes.
- **[choix]** **Garth** : soin = 5 % des dégâts, entre 1 et 68 ; 3 météores RGB à la moitié des dégâts depuis le haut de
  l'écran autour du curseur, éclatement après 1 s ; météores colorés au quart ; explosion rouge 100 px.
- **[choix]** **Molten Piercer** : vitesse 16 (au lieu de 28) ; 3 éclats au tiers ; frappe furtive : 3 s, un éclat
  toutes les 5 images dans la direction de la rotation.
- **[technique]** **Large Father** retiré (19/11, comme le 30/10) : sa recette du wiki remplace celle de la Crystyl
  Crusher de Calamity, qui ne serait plus fabricable tant que The Wall of Bronze (seule source) n'existe pas. Sprite gardé
  dans `Content/Items/Tools/LargeFather.png`. À refaire avec le boss (clic droit : coup qui mine 7 x 7 blocs).
- **[choix]** **Prehistoric Tablet** : comme le Metamorphic Stone (sbire d'accessoire sans place) ; nuages 2 s après le
  repérage, gouttes toutes les 10 images au tiers des dégâts ; 5 ruées à 30 images d'intervalle ; Sulphuric Poisoning
  12 s (gouttes et ruées).
- **[technique]** Recettes du wiki qui ne peuvent pas encore se faire, faute d'ingrédient : Onyx Purge (Onyx Gun Parts,
  sans page), Celesticus (Ogscule : son unique recette demande la bannière de l'Ogsculian Burrower, ennemi pas encore
  fait), Flaming Ice Bow (Ice Bow et Sharanga : ni page, ni objet de
  Terraria ou de Calamity) ; Pastranion à vérifier (Spaghetti). Le Wulfrum Mining Helmet se fait depuis le Wulfrum
  Excavator (Wulfrum Lenses). Retirées du contrôle « recette du wiki » de l'auto-test. Les autres ingrédients manquants (Bucket of
  Coal, Fracturing Fist, 22 Hornet Round, Flaming Ice Bow, Baow, Contaminated Dish) sont faits au lot I.
- **[choix]** **Pizza Wheel** (lot G) : infobulle inventée « Summons pizzas that roll across the screen » (pas sur le wiki).

### Pyrogen (`Content/NPCs/Pyrogen/`, 19/11)

Boss inventé par la page Pyrogen (dans Calamity, « Pyrogen » n'est que le nom de Cryogen sur la graine Zenith). Valeurs de
l'infobox : vie {{dv|44 000|52 000|66 600}}, contact {{dv|70|130|145|172}}, Magma Blast {{dv|46|80|96|108}}, éclats
{{dv|42|54|78|112}}, défense 24, DR 20 %, 20 or, immunités et debuffs de l'infobox ; butin par WikiLoot.

- **[choix]** Invocation : une Cryo Key **qui touche la lave** en Hardmode (n'importe où), consumée ; Pyrogen apparaît
  près du joueur le plus proche (`NPC.SpawnOnPlayer`). Pas de condition de zone.
- **[choix]** Bouclier : détruit les projectiles des joueurs à 110 px du centre (pas les sbires, sentinelles, lances et
  projectiles tenus : la mêlée le traverse, comme le dit la page) ; dessiné avec l'image du bouclier de Cryogen en
  obsidienne. Absent quand il est « séparé » (4 s après la ruée de la phase 1, 3 s à la fin de la phase 2), en phase 3
  (les morceaux montent du sol) et pendant le Hellstorm ; écarté en phase 4 (8 morceaux à 180 px qui blessent et
  arrêtent les projectiles qui les touchent, le centre est touchable).
- **[choix]** Rythme : vitesse x(1 + 0,5 x vie perdue), x1,1 en Expert, x1,15 en Revengeance, **x2 hors de l'Underworld
  et du Brimstone Crag** (« enrage »). Phase 1 : un tour en 3 s à 450 px, 13 éclats tous les 4 s, 4 tours ; phase 2 :
  2 salves de 10 éclats (plantés 1,5 s puis 6 éclats), 3 ruées (4 en Rev.), 12 Magma Blasts tous les 45 images pendant
  3 s ; phase 3 : 8 s, rangées de 9 morceaux tous les 170 px ; phase 4 : 10 s, Magma Blast toutes les 30 images,
  téléportation toutes les 5 s (endroit annoncé 2 s avant, devant la trajectoire du joueur). Death Mode : téléportations
  dans toutes les phases.
- **[choix]** Hellstorm : une fois, sous 44 % (55 % en Revengeance) ; 8 s ; attire le joueur (0,3 par image à moins de
  100 blocs) ; anneau de 16 éclats à 750 px toutes les 40 images ; amas final de 30 éclats. Le bouclier revient ensuite.
  Contact : {{dv||300|500|6666}} et Dragon Fire 30 min (valeurs de la page, voir « décisions en attente » de TESTS.md).
- **[choix]** Musique : celle de la Pumpkin Moon (la page : « If the Calamity Music add-on mod is disabled »). Icône de
  carte : `Pyrogen-IconT2.png` du wiki.
- **[choix]** Taming : « Lead Pyrogen into the Surface Snow biome » = neige **et** hauteur de surface ; 3 s cumulées en
  Full Fandom (comme Cryogen), 20 s en Calamity++ (`Balance/taming.json`, comme Cryogen). Récompense (Frozen Heater) : pas
  d'objet, comme les autres récompenses en attente.
- **[technique]** Pas de sac au trésor (pas de page) : en Expert, le butin tombe directement (règle de WikiLoot pour un
  boss sans sac). Pyrogen Mask, Trophy, Lore, Pyro Stone, Hell Flare, Heated Profanity : pas de page, pas d'objet.
- **[choix]** Soul of Pyrogen : lances = épines Sharp Tears vanilla en orange, 5 sous la cible, au plus une salve toutes
  les 20 images. Seared Shredder : faux = texture de la Death Sickle en orange, ralentit après 20 images. Hell's Bells :
  1 place de sbire, carillon de 160 px toutes les 50 images, icône du buff = sprite de l'arme.

### Lot I du 19/11 (`Content/Items/Weapons/WikiWeapons1119f.cs`)

Pages d'addon (Community Remix selon le Fandom), traitées comme les autres (section 11) : ingrédients des recettes de
l'Interfacer Staff, de l'Exif Fist, du Twenty-Twloon, de l'Elemental Bow et du Pastranion. Valeurs des infobox.

- **[choix]** **Bucket of Coal** : charbon = Coal vanilla réduit, lancé dans le sens de rotation du seau ; explosion
  noire de 60 px à la moitié des dégâts ; en frappe furtive, taille plafonnée à x4.
- **[choix]** **Fracturing Fist** : vitesse 5 avec 1 mise à jour de plus (valeurs de la page) ; explosion de 80 px aux
  dégâts du poing, immunité locale (« ignores immunity frames ») ; moitiés lancées en arrière à 40 % ; frappe furtive :
  3 Crystal Shards vanilla à 10 % par rebond, ennemi suivant cherché à 600 px.
- **[choix]** **22 Hornet Round** : ricochet vers l'ennemi le plus proche à 62 blocs pas encore touché ; tracé jaune.
- **[choix]** **Flaming Ice Bow** : -1 PV par image tenu (60 PV/s, rien ne l'empêche, mort « burned their hands »), sauf
  pendant l'invincibilité sans clignotement ; Frostburn 3 s sur les flèches tirées avec lui.
- **[choix]** **Baow** : la seconde flèche part du symétrique du joueur par rapport au curseur, vers le curseur.
- **[choix]** **Contaminated Dish** : 3 nuages de 50 px (1 s) à 65 % ; 5 éclats de verre (sans dégâts ; en frappe
  furtive 10 % et Bleeding 5 s) ; frappe furtive lancée x1,6.

### Aquatic Hypercomputer (`Content/Tiles/Hypercomputer/`, 19/11)

Page d'addon (« Tales of the Aquatic », inventé) traitée comme les autres (section 11) : 154 recettes du wiki se font à
ses 6 étapes. La station (recette : Iron Anvil) se pose, puis chaque module (recettes du wiki) s'utilise sur elle pour
passer à l'étape suivante : Static Hypermodule, Capsule Vault Module, Elemental Capsule Box, Enchanted Reconstruction
Module, Abyssblast Laser Module.

- **[technique]** Une tuile par étape (`AquaticHypercomputer`, `...Static`, `...Vault`, `...Capsules`, `...ERM`,
  `...Finished`) ; chaque étape compte aussi comme les précédentes, la dernière comme Draedon's Forge (et ce qu'elle
  remplace). Les pages des étapes redirigent toutes vers *Aquatic Hypercomputer* : WikiRecipes cherche d'abord une tuile
  de ce mod au nom de la station (lettres seulement), avant les redirections.
- **[technique]** Tuile de 4 x 3 (infobox) ; l'image de chaque étape (82 x 74, l'étape 1 animée en 6 images) est
  dessinée entière, posée sur le sol et centrée.
- **[choix]** Un module s'utilise en visant la station à portée de pose, à l'étape juste avant ; il est consommé. Casser
  la station rend la station et tous ses modules.
- **[choix]** Capsule Vault Module et après : laser de 20 dégâts (Slow 2 s) toutes les 40 images vers l'ennemi visible le
  plus proche à 25 blocs. Abyssblast Laser Module : Evercold 2 s chaque seconde aux ennemis dans le carré de 20 x 20 blocs
  centré sur la station.
- **[choix]** Prix de vente de la station : {{value|27|50}} de l'infobox (27 platine 50 or), gardé tel quel ; modules sans
  prix (le tableau n'en donne pas). Raretés du tableau.
- **[choix]** Evercold (page du debuff) : sur un ennemi, -200 PV/s, +20 % de dégâts reçus (« -20 % de réduction des
  dégâts ») et -20 % de vitesse (pas sur les boss).

### Wulfrum Excavator (`Content/NPCs/WulfrumExcavator/`, 19/11)

Boss pré-Hardmode inventé (ver). Valeurs de l'infobox : vie {{dv|2 000|3 500|5 000}}, dégâts tête {{dv|20|28|34|40}},
corps {{dv|10|16|20|25}}, queue {{dv|5|8|16|20}}, défense 0 / 4 / 6, DR 5 % (queue), 10 or, immunités ; butin WikiLoot.

- **[choix]** Invocation : frapper une **Wulfrum Pylon** (ennemi généré) avec une pioche ; il surgit 600 px sous elle et la
  mange. La page du boss demande en plus « an Ogscule in the player's inventory », celle de l'Ogscule dit l'inverse (« no
  Ogscule ») : condition ignorée (l'Ogscule n'existe pas encore). À trancher si l'Ogscule est fait.
- **[choix]** 8 segments de corps (d'après l'image du ver entier) ; écarts 38 px (corps) et 44 px (queue).
- **[choix]** « Cran de difficulté » : normal 0, Expert 1, Revengeance 2, Death 3 ; supercharged = +1 (« boosting its AI to
  the next difficulty stage »), 12 s (comme les ennemis de Calamity), à 495 px d'une Wulfrum Pylon ou d'un Wulfrum
  Amplifier ; reflet cyan sur les segments. Seuils de vie, lasers d'anneau ({{dv|6|8|10|12}}) et ennemis appelés aux
  changements de mouvement ({{dv|0|2|3|4}}) lus à ce cran.
- **[choix]** Mouvements : ver (fonce dans le sol, retombe hors des blocs) ; cercle de 160 px de rayon, hexagone de lasers
  toutes les 120 images ; rectangle de 1640 x 840 px autour du joueur (le serveur ne connaît pas l'écran), salve de 5 lasers
  à chaque coin ; lemniscate de 360 px, 300 px au-dessus du joueur. Rev. à 5 % : change de mouvement toutes les 5 s.
  Death : x1,4 de vitesse, lasers x1,2.
- **[choix]** Lasers du corps : chaque segment tous les 300 images (x 1 / 0,8 / 0,65 / 0,55 selon le cran), une chance sur
  3, s'il est à moins de 900 px ; dégâts {{dv|20|30|40|56}} (la page ne donne que Rev. et Death).
- **[choix]** Résistances de la page : grenades -80 % ; en Expert, projectiles qui percent : dégâts / nombre de percées
  (50 % pour l'infini), sauf sbires.
- **[choix]** Taming : la tête creuse tout filon de minerai qu'elle touche (cases du même minerai qui se touchent, 200 au
  plus ; les minerais tombent) ; 10 filons. Tout minerai compte (le jeu ne distingue pas un minerai naturel). Récompense :
  Wulfrum Lenses (« Pacifist Drop »).
- **[choix]** Aftermath : Energy Orb à 1 % sur les ennemis Wulfrum (Calamity et générés), Desert Medallion à 10 % sur les
  Cnidrions (chance non donnée). La pousse des minerais pré-Hardmode est en attente (TESTS.md). Wulfrum Lure seulement
  s'il meurt « supercharged ».
- **[choix]** Wulfrum Lenses : lumière bleue devant le joueur et effet Spelunker. **[technique]** Rendu porté provisoire
  (icône réduite), sprite demandé. Wulfrum Fusion Array : rafale de 3 tirs (use 10), portée ~25 blocs, 3 ennemis
  traversés, tag de 4 dégâts pendant 4 s pour sbires et sentinelles, 6 de pénétration d'armure.

### Lot J du 19/11 (`Content/Items/Weapons/WikiWeapons1119g.cs`)

Valeurs des infobox. Sources pas encore dans le jeu : Acidsighter (Acid Bow, Caustic Claw), Ceasing Void (Steel Blade),
Sigmund (Steel Kunai), Grand Thunder Cnidrion (Talon Burst), XB-10 Nortazzo (Titanslayer), le Collector (Swift Sword,
avec son Blueprint) : ces armes ne s'obtiennent pas encore (TODO avec eux). Butcher : recette du wiki.

- **[choix]** Acid Bow : 2 flèches à ±0,04 rad ; flèche sulfurique = Venom Arrow vanilla teintée en vert.
- **[choix]** Butcher : cadence x1 → x6 et dispersion 0,25 → 0 rad en 4 s de tir continu ; remise à zéro dès qu'on lâche.
- **[choix]** Talon Burst : vitesse 10 (la page n'en donne pas), Storm Bolts à vitesse x2, 2 coups (4 images d'écart).
- **[choix]** Titanslayer : 8 traits par utilisation (use 40 = 8 x 5 images), vitesse 14 ; une utilisation sur 3 :
  dégâts x6 (« +500 % »), taille x2, +20 % de critique, 4 âmes (Spectre Wrath vanilla) à 25 %.
- **[choix]** Aspid Blaster : 3 orbes à ±0,18 rad (Ball of Fire vanilla en orange), gravité 0,15.
- **[technique]** Caustic Claw : vrilles de la Shadowflame Hex Doll vanilla (comme dit la page), Irradiated 3 s en plus.
- **[choix]** Steel Blade : éclats = Throwing Knife vanilla, 2 ennemis, 1 s, déplacés avec le joueur ; bonus = dégâts de
  contact du dernier ennemi touché par la lame (gardé jusqu'au prochain coup).
- **[choix]** Swift Sword : bonus proportionnel à la vitesse, maximum à 20 px/image ; Swiftness vanilla 10 s par ennemi tué.
- **[technique]** Calamity Sword : « direct upgrade to the Swordsplosion », recette de sa page (Swordsplosion à
  l'Altar of the Accursed), appliquée depuis le 22/12.
- **[choix]** Calamity Sword : x3 partout dans le Brimstone Crag (« up to ») ; 5 fragments, chercheurs après 40 images.
- **[choix]** Steel Kunai : 15 images de vol, légère attirance à 200 px ; frappe furtive : 2 s, chercheur, explosion de 70 px.

### Acidsighter (`Content/NPCs/Acidsighter/`, 19/11)

Boss pré-Hardmode inventé. Valeurs de l'infobox : vie {{dv|4 000|6 200|8 760}}, contact {{dv|25|30|35|40}} (+25 % en
phase 3), Acid Bomb {{dv|15|20|22|25}}, Acid Shot {{dv|20|23|30}}, Teeth Bomb et dents {{dv|30|33|36|40}}, défense 10,
20 or, immunités, Irradiated 3 s au contact ; Mutated Eye : vie {{dv|30|45|55}}, dégâts {{dv|14|28|36|44}}, défense 3.
Butin par WikiLoot ; sac en Expert (Treasure Bag (Acidsighter), sprite du wiki).

- **[choix]** Invocation : Poisoned Sclera (pas consommé) dans la Sulphurous Sea, la nuit.
- **[choix]** Attaques jouées à tour de rôle, dans l'ordre de la page, avec les seuils de phase du {{dv}} ; phase 1 sous
  {{dv|65|70|75}} % : un tour + charge toutes les 3 attaques. Charges : 0,5 s de visée, ruée à 16 (x1,3 en Death),
  freinage. Expert : charge avec un souffle d'Acid Venom (Venom vanilla {{dv||3|4}} s, 1 dégât) ajoutée à chaque phase.
- **[choix]** Fureur : x1,5 hors de la Sulphurous Sea et de l'Océan, x1,5 le jour (cumulés), x1,1 en Revengeance.
- **[choix]** Death : le nuage d'acide des Mutated Eyes n'est pas fait (seulement la vitesse des charges).
- **[choix]** Taming : **absent de la page Taming** ; proposition : le garder 20 s (cumulées) dans l'Océan propre (pas la
  Sulphurous Sea), dans les deux modes. À valider.
- **[choix]** Armes : Pungent Bomber (bombe posée sur l'ennemi frappé, inactive 20 images, 4 gouttes à 50 %), Corrosive
  Eye Staff (yeux en cercle de 70 px, une goutte toutes les 50 images à 500 px), Razor Teeth (rareté verte, 2 gouttes à
  50 % par coup ; furtif : 3 dents chercheuses plantées 2 s, Venom 2 s pour « Acid Venom »).
- **[choix 21/12]** Deteriorating Lens (`Content/Items/Accessories/DeterioratingLens.cs`, butin 25 % / 33,33 % en Expert
  par WikiLoot) : +10 % de dégâts, +4 % de critique ; aura de 12 cases qui inflige Irradiated 2 s (renouvelé toutes les
  0,5 s, poussière verte en bord d'aura sauf accessoire masqué) ; « AWFUL screen shader » = voile vert maladif qui
  scintille sur le monde (sous l'interface), opaque à 8 % à pleine vie jusqu'à 50 % près de la mort, même accessoire
  masqué (c'est la contrepartie). Les deux modes. Sprite provisoire : la Lens de Terraria (`docs/SPRITES.md`).

### Lot K du 19/11 (`Content/Items/Weapons/WikiWeapons1119h.cs`)

Armes qui sont des ingrédients de recettes du wiki (pages d'addon comprises). Valeurs des infobox.

- **[choix]** Arngren : dispersion de ±22,5° (« 45 degree random spread »).
- **[choix]** Flounder Mortar : jet d'acide en poussière verte, 2 ennemis, 3 mises à jour par image.
- **[choix]** Megaskeet : 1 tir sur 2 = jet de lumière (x1,3 de vitesse, perce tout), 1 sur 17 = Sunskater (sprite du
  wiki, x2 dégâts) qui vise la position future de l'ennemi le plus proche ; 2-3 éclats au tiers, Holy Flames 3 à 6 s ;
  ces tirs ne consomment rien, les autres 50 %.
- **[choix]** Confection : utilise des flèches mais tire toujours le gâteau (Slice of Cake vanilla) ; 5 globes au tiers
  (texture du Slime Gun), 10 s, 40 par joueur au plus.
- **[choix]** Dual Cane : hélice de 36 px d'amplitude, 2 ennemis par orbe ; orbes dessinés en poussière.
- **[choix]** Ichor Dagger : gravité 0,35 ; frappe furtive : un jet d'ichor (Golden Shower vanilla) toutes les 8 images à un tiers.
- **[choix]** Heaven Piercer : hache 180 % ; laser du clic droit : 40 images à 4 mises à jour (~ 40 blocs), casse ce qu'une
  pioche de 275 % casse, pas les coffres.

### Lot L du 19/11 (`Content/Items/Weapons/WikiWeapons1119i.cs`)

Ingrédients de recettes du wiki (pages d'addon comprises). Valeurs des infobox.

- **[choix]** Onyx Gunblade : avec des balles (cherchées comme une arme à feu, non consommées), chaque coup tire un Black
  Bolt (145 %, comme l'Onyx Blaster de Calamity) et 2 à 7 balles en éventail vers le curseur, en dégâts à distance.
- **[choix]** Onyx Staff : 3 traits à ±0,12 rad, explosion de 60 px à la moitié des dégâts.
- **[choix]** Thunder Bolt / Aero Bolt / Plasmaflash Bolt : même projectile ; 4 / 3 / 10 ennemis, 4 / 3 / 0 rebonds ;
  Plasmaflash à vitesse x2 (« fast-moving ») avec l'image du wiki ; Electrified 3 s / rien / 10 s.
- **[choix]** Rose Bow : éventail de ±0,06 rad ; flèche d'énergie = Chlorophyte Arrow rose ; 3 entailles à 8 images.
- **[choix]** Pumplerfaust : citrouille vanilla blanchie, pleine en 5 s ; explosion de 60 à 160 px, dégâts x1 à x2 ;
  pleine : brume de 200 px pendant 5 s à 30 %.
- **[choix]** Gourdler : une grenade de plus toutes les 36 images (8 au plus) ; grenades = citrouille verte ; 6 épines
  (Sharp Tears vanilla) à 30 % au contact d'un ennemi.
- **[choix]** Celestial Nuke : aura de 300 px pendant 3 s (55 %), 8 braises (40 %, God Slayer Inferno de Calamity 5 s pour
  « Embers of Duality »), 4 traits chercheurs (80 %) ; frappe furtive : dégâts x1,5, deux fois plus de braises et de traits.

### Lot M du 19/11 (`Content/Items/Weapons/WikiWeapons1119j.cs`)

Ingrédients de recettes du wiki. Valeurs des infobox.

- **[choix]** Dark Energy Staff : tourelle (image d'énergie noire de la Void Concentration de Calamity), 3 boules chercheuses
  toutes les 20 images à 700 px ; deux au plus (la plus ancienne disparaît).
- **[choix]** Jet Engine : poing (sprite du wiki) qui fonce à 18, rebondit au contact ; téléporté près de la cible au-delà
  de 1200 px (75 blocs).
- **[choix]** Profaned Nucleus : explosion de 80 px à 50 % par ennemi touché, Holy Flames 3 s ; 6 cristaux à 30 % ;
  frappe furtive : une flaque de magma (25 %, 3 s) toutes les 20 images.
- **[choix]** Unsealed Singularity : fioles qui éclatent après 40 images ; trou noir (moitié des dégâts, texture de l'Event
  Horizon) qui attire les non-boss à 300 px (+25 % par autre trou noir), matière violette toutes les 30 images ; frappe
  furtive : une fiole x2, trou noir x2,5 (600 px), matière x2.
- **[choix]** Twisted Netherite Scythe : dégâts sans classe ; 10 images d'invincibilité au coup.
- **[choix]** Wrath of the Eldritch / of the Cosmos : pulsation de 6 s (image du wiki), salves de 2 anneaux toutes les
  90 images (esprits au tiers / boules de God Slayer au tiers, God Slayer Inferno 2 s) ; toutes les 3 salves, rayon (Last
  Prism vanilla) vers l'ennemi le plus proche / deux Cosmic Guardians (grosses boules x2, 3 s).

### Grand Thunder Cnidrion (`Content/NPCs/GrandThunderCnidrion/`, 19/11)

Boss pré-Hardmode inventé, « alternative au Desert Scourge ». Valeurs de l'infobox : vie {{dv|1750|2300|2800}}, contact
{{dv|50|70|90}}, éclairs du ciel {{dv|24|48|72}}, tirs {{dv|30|60|90}}, défense 6, DR 5 %, 50 argent ; butin WikiLoot.

- **[technique]** Le champ `name` de l'infobox et une note des « Tips » sont du vandalisme offensant visant une personne
  réelle : ignorés (nom affiché = titre de la page, rien d'autre de fait). Notre page wiki/ est nettoyée (nom, nom
  de l'IA, « bags of fent » → « lightning bolts », note retirée).
- **[choix]** Invocation : le Desert Medallion de Calamity, **le jour**, dans le désert, invoque le Grand Thunder Cnidrion
  au lieu du Desert Scourge (page du médaillon : « Grand Thunder Cnidrion during the day and the Desert Scourge at
  night ») ; dans les deux modes. La nuit, rien ne change.
- **[choix]** Attaques en boucle : éclairs du ciel (12 en 2 s autour du joueur), charge horizontale (tremble 0,5 s), 3 Storm
  Cnidrilings, et sous 45 % des salves de 3 tirs ; vitesse x1,4 sous 45 %. Sans ligne de vue : un trait électrique qui
  traverse les blocs toutes les secondes (x2 dégâts de tir). Expert : chaque éclair du ciel fait naître deux tornades au sol.
- **[choix]** Storm Cnidriling : vie 60, dégâts 20, défense 2, fonce sur le joueur ; sprite du wiki. Sa page (*Storm
  Cnidrilings*, 03/12) ajoute des « waterbolts » bleus de 15 dégâts : **[choix]** un Water Bolt hostile (sans rebond)
  toutes les 1,5 s, à moins de 600 px et en vue, vitesse 8.
- **[choix]** Taming : **absent de la page Taming** ; proposition : 15 s cumulées dans l'Océan (un Cnidrion craint l'eau,
  infobox : vulnérable à l'eau). À valider. Aftermath (Cactus Person) : PNJ pas encore fait.

### Lot N du 19/11 (`Content/Items/Weapons/WikiWeapons1119k.cs`)

Objets lâchés par des ennemis déjà dans le jeu (obtenables tout de suite par WikiLoot) : Infected Dagger Misses No Skeptics
et Varroa Hack (Plaguebringer Goliath), Cursed Spear (Clinger), Earthen Clicker (Earth Elemental), Nightform (Wall of
Flesh), Ghast Relic (Clam), Purgatory Blaster (Providence), Dragon Flame Barrage (Yharon). Valeurs des infobox. Les autres
armes du Plaguebringer Goliath (Plaguecom Tablet : dessin à l'écran ; Death-Needle Stinger : aiguilles enchaînées ;
Cirrhotipede : fouet ; Hi-Scan Camera : modes non décrits) attendent : systèmes trop longs pour cette passe.

- **[choix]** Infected Dagger : chercheuse à 600 px, perce à l'infini (30 images entre deux coups sur un même ennemi),
  repart vers l'ennemi le plus proche ; frappe furtive : 4 dagues en éventail, vitesse x1,4.
- **[choix]** Cursed Spear : vole droit 30 images puis tombe ; frappe furtive : une boule de feu maudite (vanilla) toutes les
  6 images au tiers.
- **[choix]** Varroa Hack : consommable, sans classe ; accrochée 3 s (un coup toutes les 15 images), puis explosion de 80 px
  à 150 %.
- **[technique]** Earthen Clicker : pas de classe « clicker » (autre mod) ; dégâts sans classe au curseur, à 30 blocs et
  en ligne de vue, un clic par utilisation. Infobulle inventée (la page n'en a pas) : « Click to damage the enemy under
  your cursor ».
- **[choix]** Ghast Relic : 10 % par coup de sbire, fantôme de 5 s (Spectre Wrath vanilla), 3 au plus, 20 dégâts par
  seconde (un coup de 20 par seconde).
- **[choix]** Purgatory Blaster : utilise les fléchettes ; 3 boules de feu à 50 % qui tournent de ±0,04 rad par image.
- **[choix]** Dragon Flame Barrage : 8 flammes depuis le haut de l'écran au curseur, explosion de 90 px 30 images après
  l'arrivée.

### Lot O du 19/11 (`Content/Items/Weapons/WikiWeapons1119l.cs`)

- **[choix]** Yggdrasil Core (Yggdrasil Ent) : 10 défense, aura de 12 blocs, Holy Flames 2 s toutes les 30 images.
- **[choix]** Babil Destruction Core (Floating Biomass) : 5 s après chaque coup reçu (« every time you take damage »).
- **[choix]** Spear of Liberty (recette du wiki, Diviner Valkyrie, Corruption) : lance du milieu = Cursed Spear ; les deux
  autres à vitesse x1,3, chercheuses à 700 px ; frappe furtive : toutes chercheuses, à travers les blocs, 4 ennemis.
- Pas faits : Devious Aestheticus (Moon Lord ; page trop vague : tirs, « split », mêlée non décrits), The Last Lightice
  (Snow Balla absent), Wakasagihime (Harpy ; système de « Karma » qui appelle des boss).

### Lot P du 19/11 (`Content/Items/Accessories/WikiCoverings1119.cs`)

« Coverings » fabricables (recettes du wiki, dont l'Aquatic Hypercomputer). Valeurs et effets des pages.

- **[choix]** Blazing Powder : une attaque à distance sur deux (compteur par joueur) lance une boule de feu astrale vers le
  curseur, 25 dégâts x bonus à distance, Hellfire 5 s.
- **[technique]** BFB : 3 sauts en plus (Cloud, Blizzard, Sandstorm in a Bottle) = quadruple saut ; ensuite 5 s de poussée
  vers le haut en tenant Saut (rendues au sol) au lieu d'ailes (pas d'image d'ailes) ; pas de dégâts de chute, sauts
  boostés, saut automatique.
- **[choix]** Magna Core : sphères de granite chercheuses (20 000 x bonus magiques), lancées par toute potion qui rend du
  mana ; 20 s d'attente.
- **[choix]** Quiver of Madness : munitions jamais consommées ; 4 portails à 90 px ; projectile à distance passé par un
  portail : dégâts x3 une fois, chercheur à 900 px. Cibles-crânes faites le 23/12.
- **[choix]** Socratic Sapphire : critique total et réduction des dégâts divisés par deux ; « coup sauvage » = dégâts
  critiques x5 (au lieu de x2), chance 10 % + (critique + réduction x 100) / 2, au plus 75 % ; debuffs 3,33 fois plus
  courts (sauf ceux que l'infirmière ne peut pas retirer).
- **[choix]** Cobalt Night Circuit : « flotter » = tenir Saut en tombant à moins de 5 blocs du sol ; aura de 5 blocs, 60
  dégâts toutes les 30 images (120/s). Palladium Light Circuit : stats de la page. Pas d'apparence de mech (pas d'image).
- **[technique]** Terraformance : la page recopie le texte de la Nightform ; +25 % de mana tout le temps (son infobulle ne
  parle pas de la nuit).
- **[choix]** Earth Destruction Core : comme la Babil Destruction Core (même compteur de 5 s), valeurs plus fortes.

### Lot Q du 19/11 (`Content/Items/Weapons/WikiWeapons1119m.cs`)

Armes fabricables à l'enclume (recettes du wiki). Valeurs des infobox, sprites des sbires du wiki.

- **[choix]** Fracture Staff : le Fractal Crawler bondit vers la cible toutes les 35 images (gravité entre deux) ; 3
  cristaux (Crystal Shard vanilla) à 20 % par coup.
- **[choix]** Holy Mackerel Staff : demi-place ; fonce à 16, frappe toutes les 10 images, Holy Flames 2 s ; en solo, ignore
  les cibles hors de l'écran (page) — en multijoueur l'écran du serveur n'existe pas, la règle est ignorée.
- **[choix]** Infernum Kris : 2 places, un seul ; couteau rouge (Throwing Knife vanilla) toutes les 12 images ; au-delà de
  600 px, téléportation 160 px au-dessus de la cible, 8 couteaux en cercle et un coup vers le bas x2.
- **[technique]** The First Fracturer : estoc à l'ancienne (Thrust) ; rayon bleu ; au contact, 3 à 5 rayons à 50 %
  arrivent de 900 px autour de l'ennemi (eux ne se multiplient pas).

### Lot R du 19/11 (`Content/Items/Weapons/WikiWeapons1119n.cs`)

Armes fabricables à l'Ancient Manipulator (recettes du wiki). Valeurs des infobox ; « Embers of Duality » = God Slayer
Inferno de Calamity jusqu'au 04/12, puis le vrai debuff (lot 85 : Gamma Ray Burst 3 s, Prominence 1 s, Chrononimbus 3 s,
Bolide Launcher 2 s ; la comète de la Galactica Singularity garde son God Slayer Inferno, d'après sa page).

- Unloxcalibur, Aspect of the End : épées sans effet (pages).
- **[choix]** Gamma Ray Burst : yoyo (texture du Kraken teintée), immunité locale de 4 images, portée 320 ; infobulle inventée
  (« Ignores enemy immunity frames », la page n'en a pas).
- **[choix]** Dark Harvest Staff : citrouille vanilla assombrie, rebonds (x0,8), 2 à 4 morceaux à 20 %.
- **[choix]** Prominence : 4 lasers droits et 2 lances chercheuses depuis 500 px autour du curseur.
- **[choix]** Chrononimbus : 5 lames en éventail ; 2 flammes chercheuses à 30 % par coup.
- **[choix]** Crius Prime : clic droit = charge jusqu'à 2 s (2 mana / 10 images), dégâts x1 à x5, 5 rebonds.
- **[choix]** Bolide Launcher : 2 Galactica Comets (sprite du wiki) à 250 % par tir.

### Lot S du 19/11 (`Content/Items/Weapons/WikiWeapons1119o.cs`)

Armes fabricables à la Cosmic Anvil (recettes du wiki). Valeurs des infobox ; « Moon Burnt » = Nightwither.

- **[choix]** First Crescent : croissant de 2 s (3 ennemis), un fragment à 50 % toutes les 8 images dans un sens au hasard.
- **[choix]** Wrath of the Dragons : même pulsation que les Wrath du lot M (teintée orange) ; 2 anneaux de 32 poussières
  de feu (tiers des dégâts, Dragonfire 3 s) ; deux Flare Tornadoes (x2) toutes les 3 salves (« seven rounds » sur la page,
  mais la pulsation n'en fait que 4) ; Flarenado de 3 s au contact (frappe toutes les 15 images).
- **[choix]** Rivers of Frost : coup = 1 dégât + 1 % de la vie max retiré directement (2 % imprégnée, 0,5 % sur
  Providence) ; le retrait ne tue jamais seul (le coup d'1 dégât s'en charge) ; clic droit : 6,5 % de la vie max (coup non
  esquivable), tout le mana, 1 min d'imprégnation ; lame de givre : 3 ennemis, 0,5 %, n'atteint pas Providence.
- **[choix]** The Otherside : déchirure de 60 px au bout de la lame à chaque coup, 10 s, 5 au plus ; fusion des déchirures
  qui se touchent (+30 px, +15 % par fusion, 100 % au plus).
- **[choix]** Ecological Collapse : mines (sprite de l'arme) ; aura de 320 px : 10 % des dégâts toutes les 10 images
  (immunité locale), Electrified 1 s ; éclats à 50 % ; frappe furtive : au-delà de 10 mines, 8 s, 20 à 30 éclats.

### Lot T du 19/11 (`Content/Items/Weapons/WikiWeapons1119p.cs`)

Objets fabricables aux premières étapes de l'Aquatic Hypercomputer (recettes du wiki). Valeurs des infobox.

- **[choix]** Microhavoc : utilise du gel (comme les lance-flammes), une consommation par utilisation ; cadence fixe (page) ;
  rayon qui perce les ennemis et s'arrête au 3e bloc traversé, Brimstone Flames 4 s.
- **[choix]** Frightshooter : salve de 3 tirs (4 images) puis 12 d'attente ; fléchettes à 2 mises à jour par image.
- **[choix]** Crystallic Coin Gun : dégâts des pièces, des explosions (50 px) et nombre d'éclats de la table de la page, avec
  les bonus à distance ; éclats à 20 dégâts fixes.
- **[choix]** Landscapist / Seascapist Mobilite Fragment : double appui gauche ou droite, ruée de 20 images à 20 px/image
  (~25 blocs), 80 images d'attente ; Landscapist au sol et hors des liquides, Seascapist sous l'eau ; traînée de 30 dégâts
  (Plague 1 s / Suffocation 2 s).
- **[choix]** Shatterspectre Tracers : Crush Depth 2 s sur tous les coups. Vitesse, fée et debuffs d'eau et de glace :
  valeurs de la page depuis le 23/12.

### Lot U du 19/11 (`Content/Items/Weapons/WikiWeapons1119q.cs`)

Objets fabricables à l'étape « Capsules » de l'Aquatic Hypercomputer. Valeurs des infobox.

- **[choix]** Doctrine Spear : 4 orbes chercheurs (50 %, 3 s) à chaque estoc ; le 4e debuff est coupé sur la page : Ichor.
- **[choix]** Chemicircle : yoyo (texture du Yelets teintée), un nuage de gaz (120 %, 1,5 s) toutes les 20 images ;
  « Cancer » n'existe pas : Poisoned 5 s ; les règles de chance et de critique de l'infobulle ne sont pas faites (infobulle
  raccourcie aux deux premières lignes).
- **[choix]** Nightic Blaster : 2 étoiles (Starfury vanilla) à 200 % sur le curseur par tir ; la nuit, à travers les blocs.
- **[choix]** Cyberlight Striker : une balle à 30 % toutes les 6 images dans un sens au hasard ; clic droit : cible de 5 s au
  curseur (une seule) ; balle sur la cible → 5 fléchettes chercheuses à 80 %.
- **[choix]** Phantasmal Rune : 5 % par coup de sbire, moitié fantôme (100 dégâts, comme la Ghast Relic), moitié feu
  « Phantasmal Fire » (debuff de ce mod, 15 PV/s, 10 s, se propage par un orbe toutes les 2 s à 25 blocs).
- Pas faits : Duet Hit (deux fouets à la fois), The Ones Striker (pièces de Calamity et de ce mod en munitions).

### Lot V du 19/11 (`Content/Items/Weapons/WikiWeapons1119r.cs`)

Objets fabricables à l'étape « ERM » de l'Aquatic Hypercomputer. Valeurs des infobox ; raretés « C1 »/« C2 » → 0 (règle
de la section 3) ; Evercold = debuff de ce mod (5 s).

- **[choix]** Coldetecht : dispersion de ±5° (« 10 degree spread »). Gluehunter : balles chercheuses à 900 px.
- **[choix]** Hyperhavoc : comme le Microhavoc (gel, cadence fixe), 3 blocs traversés ; Holy Flames et Abyssal Flames
  (`Content/Buffs/AbyssalFlames.cs`) 4 s (corrigé le 19/11 : Abyssal Flames existait déjà dans ce mod).
- **[choix]** Coldant Firestarter : clic droit = flammes qui tournent à 80 px ; +20 défense tant qu'il y en a une.
- **[choix]** Abysscent Derailer : utilise des roquettes, toujours la même bombe ; 5 étoiles (Hallow Star vanilla bleuie)
  qui cherchent lentement.
- **[choix]** Noctic Weaver : toile collée 5 s (50 %, un coup par seconde), ralentit les non-boss (x0,9 par image).
- **[choix]** Waterfrosia : 2 gouttes par utilisation au-dessus du curseur ; demi-tour à 1,5 bloc d'un sol solide.
- **[choix]** Nocturnal Odyssey : il faut un ennemi à 25 blocs du curseur ; cercle de 160 px qui rétrécit de 28 px/s ;
  explosions de 60 px.
- Pas faits : Cored Line (fouet), Evercoldance (sentinelle aux debuffs « abyssaux » non définis), Gluelic Blade (deux modes,
  page incohérente : « Cutter's Gift »).

### Lot W du 19/11 (`Content/Items/Weapons/WikiWeapons1119s.cs`)

Objets fabricables à la dernière étape de l'Aquatic Hypercomputer. Valeurs des infobox ; raretés inventées → 0 ;
« Ancient Astral Blight » (sans effet défini) = Astral Infection de Calamity.

- **[choix]** Astralence : tranchants à 200 %, 2 ennemis. Magnic Circularity : yoyo (Terrarian teinté), attire les
  non-boss à 300 px.
- **[choix]** Decreator : 1 tir sur 100 à x10. Technicate : chaque balle tirée fait 2 copies toutes les 30 images (les
  copies ne se copient pas) ; sprite réduit à 60 %.
- **[choix]** Ifflamator : flammes qui tournent autour du curseur en s'en éloignant (3 px par image), disparaissent à 10
  blocs ; gel toujours consommé ; infobulle inventée (la page n'en a pas).
- **[choix]** Technomagica : 3 arcs qui zigzaguent. Reactive Pickaxe (pioche 350 %) et Supreme Onyx Drill (foreuse 400 %) :
  « Reactive Flames » sans page, non fait ; infobulle du Supreme Onyx Drill inventée.
- Pas faits : Arkflammator et Night Cloak (debuffs « Noctactricity », « Obstructed » et conditions « Elemental » non
  définis), Dissfusion Disk et Wisdom of Survival (pages sans description), Stringstreaker (lignes de tir).

### Lot X du 19/11 (`Content/Items/Weapons/WikiWeapons1119t.cs`)

Armes fabricables à Draedon's Forge (recettes du wiki). Valeurs des infobox.

- **[choix]** Digital Cheese Spear : 12 mini-lances depuis 600 px (65 %) ; frappe furtive : 12 lances chercheuses en plus,
  6 mini-lances (56 %) par coup de celles-ci.
- **[choix]** Exodimus : 5 dagues en éventail ; après 0,5 s, foncent vers l'ennemi le plus proche (ou le curseur), se
  plantent 10 s (coup toutes les 20 images, 20 par ennemi au plus), puis 4 lasers (Last Prism vanilla, 50 %), 8 en
  furtif. Vulnerability Hex fait le 23/12. Infobulle inventée (la page n'en a pas).
- **[choix]** Endentant Bow : 3 flèches depuis 300 px derrière l'ennemi à chaque coup, 4 générations au plus ; les copies
  disparaissent au tir suivant (page).
- **[choix]** Dethermination : vitesse 30 avec 3 mises à jour (« INSANELY fast ») ; entaille de 40 px toutes les 8 images
  de vol, 200 %, 5 s.
- **[choix]** Clamor Noxus : 3 tirs du ciel, une chance sur deux étoile (25 %, se plante 2 s puis explose à 135 % de
  l'arme) ou Noxling (100 %, puis 4 traits Exo à 50 % et un trou noir de 2 s de l'Unsealed Singularity).
- **[choix]** Lunatic Beats : demi-tour après 40 images ou 10 ennemis ; un pouvoir céleste au hasard toutes les 12 images
  (40 %) : explosion solaire, roquette Vortex, sous-tir de Nebula Arcanum, étoile Star Wrath sur l'ennemi le plus proche ;
  x1,5 au retour.
- Pas faits (pages trop longues ou systèmes à part) : Consequences of Power, Destinary, Diminishing Victory (sans
  description), EXO-LOTL Staff, Exotic Beacon, Grand Purification, Helios Partisan, Meridian, Quintessence Cannon, RGB
  Graydron.

### Lot Y du 19/11 (`Content/Items/Weapons/WikiWeapons1119u.cs`)

Armes fabricables à l'Ancient Manipulator et à la Cosmic Anvil (recettes du wiki). Valeurs des infobox.

- **[choix]** Rox : 3 éclats par coup (sprite du wiki) ; plongée au clic droit (en l'air seulement), invincible, 12 rochers à
  10 % à l'impact. Prix de vente : 1 cuivre (infobox).
- **[choix]** The Archalis : une entaille de 70 px vers le curseur par coup ; caracal = lapin vanilla teinté (pas de sprite),
  4 s, 30 %.
- **[choix]** Tenebris Tides : lances depuis 600 px sous le curseur (« 100 blocs » : hors de vue, trop loin pour toucher) ;
  3 lances à 33 % par coup du bâton.
- **[choix]** Ribbon Flintlock Rifle Cannon : clic droit ne tire pas et ne consomme rien ; chaque balle en vol lance un ruban
  (200 %, 3 ennemis) et repart vers l'ennemi le plus proche.
- **[choix]** Planterror Staff : munition choisie à l'invocation (comme une arme à feu), jamais consommée ; dégâts
  d'invocation ; gerbe de 8 (100 %), flot (25 %, 6 images), sniper (x3, 2 s).
- Pas faits : Gearwork Shield (retour dans le temps des ennemis), Grand Reef (fléau).

### Lot Z du 19/11 (`Content/Items/Weapons/WikiWeapons1119v.cs`)

- **[choix]** Twin Cranes : 4 rayons blancs/noirs en éventail + une balle ronde (75 %) et un losange en vagues (45 %) par
  carré et par utilisation ; la barrière (touche non nommée) n'est pas faite ; infobulle inventée (la page n'en a pas).
- **[choix]** Whipped Bouquet Blade : 4 perles (White Pearl vanilla, 80 %), 6 à 8 pétales (10 %, tableau de la page). « Cream points »
  et charges de dessert faits le 23/12.
- **[choix]** Cirnogenic Staff : étoile de glace (sprite du wiki), 1 place ; clic droit : bascule sbire / sentinelle pour
  toutes les étoiles ; pics toutes les 40 / 10 images (50 %), rayon endo toutes les 3 s en sentinelle.
- Pas faits : Tyrant Shield (cadavre de Yharim qui renvoie ennemis et projectiles), Gloomy Trident (page sans description).

### Lot AA du 19/11 (`Content/Items/Weapons/WikiWeapons1119w.cs`)

Armes déjà obtenables (recette du wiki, ou Great Sand Shark pour le Sandstorm). Valeurs des infobox.

- **[choix]** Phototerminator : rayon comme le Hyperhavoc (5 blocs) ; Nightclear 5 s (debuff du lot AD ; d'abord remplacé par Holy Flames) ;
  clic droit : étincelles chercheuses à ±45°, 10 %.
- **[choix]** Sandstorm : sable en munition (50 % gardé), explosion de 50 px à 50 %, Slow 2 s ; le tir ne pose pas de sable.
- **[choix]** Morpho Doomblade : épée d'invocation (dégâts d'invocation au corps à corps) ; croissants (3 ennemis) ; clic
  droit (100 mana) : un arbitre de 20 s qui fonce et tire un croissant à 50 % toutes les 30 images. Valfrey Burn : debuff de
  ce mod, 200 PV/s et +5 % de dégâts reçus.
- **[choix]** Prism Destroyer : sbire à 260 px de la cible, 3 étoiles (50 %) toutes les 40 images pour 4 mana ; clic
  droit : le sbire disparaît, épée lancée (dégâts de voleur) qui revient ; frappe furtive : 20 Wooden Arrows (non prises
  dans l'inventaire) à 200 % sur l'ennemi touché.
- Justice and Splendor : fait au lot AB.

### Lot AB du 19/11 (`Content/Items/Weapons/WikiWeapons1119x.cs`)

Quintessence Cannon et Justice and Splendor (recettes du wiki), Divine Intervention (Meteor Head, 5 %, butin de la page ;
ingrédient de Justice and Splendor). Valeurs des infobox.

- **[choix]** Quintessence Cannon : arme tenue comme le Last Prism, deux faisceaux de 6 rayons de 1200 px qui s'inversent en
  3 s (l'un se resserre quand l'autre s'écarte) ; dégâts x0,5 (écarté) à x1,5 (serré) ; à chaque resserrement complet :
  explosions exo à 350 % au bout du rayon, sur l'arme (sans blesser le joueur) et sur chaque ennemi touché ; 20 mana toutes
  les 10 images ; aucun recul.
- **[choix]** Justice and Splendor : combo de 3 coups ordinaires (l'animation propre n'est pas faite) ; clic droit moins
  d'une seconde après le 3e coup : ruée de 15 images (300 %, invulnérable) ; si elle touche : +25 % de dégâts et lame
  agrandie 10 s ; furtivité pleine : l'épée est lancée (500 %, cherche les ennemis, explosion de 160 px) ; renforcée, on
  peut frapper pendant le lancer (= les copies spectrales).
- **[choix]** Holy Flame (buff de ce mod, pas le debuff Holy Flames de Calamity) : +15 % de vitesse de mêlée, furtivité 5 %
  plus rapide (immobile et en mouvement), 5 s aux coups de vraie mêlée.
- **[choix]** Divine Intervention : 3 à 5 étincelles soumises à la gravité (10 %) à chaque coup ; une seule tête de météore
  à la fois (200 %, arrive de 1100 px sur le côté et 500 px au-dessus, cherche les ennemis) ; furtivité pleine : l'épée est
  lancée et revient comme un boomerang (le wiki ne dit pas comment elle revient). Hell Judgement : debuff de ce mod, 3 PV/s
  et -3 de défense sur les coups reçus.
- **[technique]** Les lancers furtifs des armes de mêlée consomment la furtivité (`ConsumeStealthByAttacking`).

### Lot AC du 19/11 (`Content/Items/PermanentBoosters/WikiConsumables1119.cs`, `Content/Items/Ammo/WikiDarts1119.cs`)

Bonus permanents, potions et fléchettes du wiki, tous fabricables (recettes du wiki). Valeurs des infobox.

- **[choix]** Bonus de Rage et d'Adrénaline (JOOZ, Potato Cat, YashBrowns, Adrenaline of the Gods, Rage of the Cosmos) :
  ajoutés à ceux de Calamity. Rage : `RageDamageBoost` +0,45 (Potato Cat), `RageDuration` +2 s / +3 s. Dégâts du mode
  Adrénaline : +25 % / +45 % ajoutés au bonus de Calamity (x(1 + bonus de Calamity + nôtre) au lieu de x(1 + bonus de
  Calamity)). Réduction des dégâts de l'Adrénaline pleine : +7 % / +15 %, mêmes conditions que Calamity. JOOZ : chaque
  gain d'Adrénaline (hors mode Adrénaline) est augmenté de 10 % ; en combat de boss, la moitié de l'Adrénaline perdue
  sur un coup est rendue. Les pages disent « Revengeance seulement » : l'objet s'utilise partout, mais la Rage et
  l'Adrénaline n'existent qu'en Revengeance.
- **[technique]** YashBrowns « +250 d'endurance (stamina) » : Calamity n'a pas d'endurance (c'est un addon), non fait.
- **[choix]** Potato Cat : rareté « a » → 0. Adrenaline of the Gods, Rage of the Cosmos : « No value » → prix 0.
- **[choix]** Active Healing Potion : 600 PV, Potion Sickness ramenée à 40 s juste après l'utilisation.
- **[choix]** Sugars of Calamity : les « -30 % / -20 % / -90 % de chances de critique » sont des points ; « -40 % de vitesse
  de minage » = +0,4 au temps de minage ; la 3e prise d'affilée (pendant l'Euphoria ou la Dysphoria) donne l'Anxiety à la
  place de l'Euphoria ; la Dysphoria (45 min) arrive quand l'Euphoria ou l'Anxiety se termine (pas à la mort).
- **[choix]** Fléchettes : explosions (Exterminative 80 px, Waterfrost 64 px) ; fléchettes planétaires lancées de 10 blocs
  de chaque côté de la cible ; vortex -2 %/cumul de vitesse = la cible recule de 2 % de sa vitesse par image (pas sur les
  boss) ; solaire = +1 %/cumul de dégâts reçus ; poussière d'étoile : 50 PV/s par cumul. Crochets spectraux (Nighterrial) :
  texture du crochet du Polterghast, -30 % de vitesse sauf sur les boss. Vortex Dart : 10 s de vie, cercle de 100 px autour
  du joueur. Terrestrial Dart : l'énergie de vie est un projectile qui cherche l'ennemi le plus proche (pas un soin).
  Waterfrost Dart : le bond vise où sera l'ennemi dans 20 images ; les stalactites visent 10 images en avance ; Reactive
  Flames (sans page) non fait ; rareté « C1 » → 0. Profaned Fire Dart : étincelles à 10 % (le wiki dit 5 % du dégât de la
  fléchette = 10 % de celui des boules de feu).

### Lot AD du 19/11 (`Content/Items/Weapons/WikiWeapons1119y.cs`)

Armes fabricables (recettes du wiki) et debuffs Noctactricity et Nightclear d'après leurs pages. Valeurs des infobox ;
raretés « C2 »/« C3 »/« C4 » → 0.

- **[choix]** Noctactricity : pas de régénération ; immobilise les ennemis (les boss gardent la moitié de leur vitesse) ;
  défense et réduction des dégâts de Calamity divisées par deux sur les coups reçus.
- **[technique]** Nightclear : sur un ennemi, Obstructed n'a pas d'effet ; seul Confused est appliqué, immunités ignorées.
  Le Phototerminator (lot AA) l'inflige maintenant à la place des Holy Flames.
- **[choix]** Ace's Low : rafale de 3 tirs (une munition), les balles de mousquet deviennent des piques (percent 3 ennemis,
  On Fire! 2 s).
- **[choix]** Skull Fracture : javelot sans munition (frappe toutes les 4 images, 5 ennemis) ; 3 à 6 lames de lumière à 50 %
  pour 8 mana. Sky Clearer : balles chercheuses (remplacent la munition), 3 éclats à 33 % qui ne se divisent plus ;
  Nightclear, Holy Flames, Evercold 5 s.
- **[choix]** Arkflammator : cadence de 2 images comme l'Ifflamator (le wiki dit 1) ; faux de 1,5 s qui percent tout ;
  arc (50 %, Noctactricity) vers un ennemi à moins de 240 px toutes les 20 images ; les arcs sautent 3 fois au plus (300 px).
- **[choix]** Angel's Thesis : tourelle ; 12 fragments noirs et blancs en anneau toutes les 3 s, l'anneau tourne d'un
  demi-pas à chaque salve. [technique] Le buff « Animated Statue » n'est pas fait (une tourelle n'a pas de buff).
- **[choix]** Cored Line : noyau d'1 s au bout du fouet tendu ; 4 lignes de 400 px au hasard à 50 %, à 0,25 s ; Evercold.
- **[choix]** Driftorcher : la torche est prise au premier emplacement de l'inventaire ; debuff (6 s) selon la torche :
  maudite Cursed Inferno, ichor Ichor, glace Frostburn, démoniaque Shadowflame, os/ultrabrillante Confused, sinon On Fire!.
- **[choix]** Gluelic Blade : une étoile toutes les 4 images du coup (80 %, 3 s, frappe toutes les 0,5 s) ; clic droit :
  estoc de 40 images, onde de choc (200 %) et zone d'estoc devant le joueur (130 %). Evercold 5 s partout. (La page parle
  d'un « Cutter's Gift » : vandalisme du nom, ignoré.)
- **[choix]** Exterminator : portée « infinie » = 4000 px, durée infinie ; anneaux à 80 % ; arc à 50 % du yoyo.
- **[choix]** Chain Spear : clic droit = lance au bout d'une chaîne (va 50 images puis revient) ; un ennemi touché est
  ramené (pas les boss, les vers ni les ennemis sans recul : la lance revient) ; clic gauche avec un ennemi ramené à moins
  de 10 blocs : explosion de sang (150 %, 120 px) et plus de dégâts de contact pendant 2 s. Abyssal Flames 3 s, Burning
  Blood 2 s.
- **[choix]** Dissfusion Disk : noyau qui ralentit (x0,9 par image), 2 glaives à 50 % qui tournent à 80 px pendant 2 s,
  explosion de 200 px à 300 % ; frappe furtive : 4 glaives, 320 px.
- Corrigé : Hyperhavoc (lot X) inflige aussi Abyssal Flames, qui existait déjà dans ce mod.
- **[technique]** `tools/selftest.py` : arrête le serveur après 4 minutes sans sortie (un plantage au chargement désactive
  le mod, et le serveur suivant attendait alors au menu sans fin) et refuse de tourner si deux classes de même famille ont
  le même nom.

### Lot AE du 19/11 (`Content/Items/Weapons/WikiWeapons1119z.cs`)

Armes fabricables (recettes du wiki). Valeurs des infobox ; rareté « C2 » → 0.

- **[choix]** Calamitous Vortex (« comme l'ancien Subsuming Vortex ») : vortex autour du joueur tant qu'on tient le clic ;
  78 mana par seconde ; aspire les ennemis à moins de 20 blocs (pas les boss), qui ne font plus de dégâts de contact ;
  4 tentacules qui frappent à moins de 10 blocs toutes les 15 images. Exo Freeze, Holy Flames, Frostburn, On Fire!.
- **[choix]** Lacelinous Nocturne : triangle de 4 s qui perce ; une balle (50 %) vers l'arrière toutes les 8 images,
  explosion de 64 px ; Evercold 50 %. « Lacelic Web » (sans page) non fait.
- **[choix]** Dead Star's Laser Rifle : couleurs dans l'ordre bleu, orange, jaune, vert ; orange = frappe à chaque image
  et Hellfire 5 s ; explosions de 160 px à 100 % ; 3 étincelles à 80 % ; vert : +5 de régénération 3 s, 1 chance sur 3
  de soigner 10 PV (directement, sans orbe). Lâchée à 100 % par Astrum Deus (dernier ver) en Death ; la recette du
  wiki demande une « Spirit of the Nightmare » sans page ni sprite : elle ne s'applique pas.
- **[choix]** Grarble Bayonet : zone de contact de 40 px devant le joueur pendant le tir.
- **[choix]** Holy Napalm Launcher : roquettes (remplacées par le napalm) ; une flamme (25 %, 2 s) toutes les 6 images ;
  le napalm explose aussi au contact ; explosion de 320 px à 300 %.
- **[choix]** Diminishing Victory : vitesse 20 (le wiki dit 100) ; normal : perce 3 fois, revient après 0,5 s ou au
  premier coup ; furtif : vitesse 8, perce tout, revient après 4 s, lentement. Brimstone Flames 5 s.
- **[choix]** Grand Reef : bloc soumis à la gravité au bout d'une chaîne ; éclats à 5 % (2 s, percent une fois) ; « s'il
  retombe » = touche en descendant après être monté ; revient au-delà de 900 px.
- **[choix]** Fouets (Duet Hit, Miracle Smacker) : dessinés en lignes de couleur (pas de planche de fouet sur le wiki) ;
  marquage de 4 s pour les sbires et tourelles. Duet Hit : un flocon de feu et un de givre au plus (chassent à 500 px).
  Miracle Smacker : explosions des sbires sur la cible rouge (64 px, 50 % du coup, une toutes les 10 images au plus) ;
  bonus du bleu (+5 défense, +2 % de réduction des dégâts) pendant 5 s.
- **[choix]** EXO-LOTL Staff : sbire au sol qui saute vers la cible et tire un laser (Exo Freeze 3 s) toutes les 30
  images ; 1 dégât et 500 mana comme sur l'infobox.
- **[choix]** Evercoldance : tourelle ; un rayon (110 %) sur les 2 ennemis les plus proches (800 px) toutes les 30
  images ; Evercold, Moon Burnt (Nightwither) et Crush Depth à 25 % chacun.

### Lot AF du 19/11 (`Content/Items/Weapons/WikiWeapons1119aa.cs`)

Armes fabricables (recettes du wiki) et debuffs Wither et Shred. Valeurs des infobox ; rareté « C2 » → 0.

- **[choix]** Wither : la page « Wither » redirige vers une autre page ; d'après les infobulles (« Defense reduced by 20 »,
  « Losing life... ») : -20 défense sur les coups reçus et 4 PV/s.
- **[choix]** Shred (Tendon Tides, `TendonShred`) : ce n'est pas le Shred de Calamity (Soma Prime, 600 PV/s par cumul ; la
  page « Shred » redirige vers Soma Prime mais l'infobox dit « debufflink = no ») : 5 PV/s par cumul, 64 au plus, ajouté
  à 10 % des coups et à chaque coup critique ; les cumuls tombent avec le debuff (6 s).
- **[choix]** Meridian : lance tenue (clic maintenu) qui va vers le curseur ; une étoile (20 %) toutes les 10 images ;
  à chaque coup 4 essences du vide (30 %) ; une rangée de 5 épées (50 %) tombe du ciel, une fois toutes les 20 images.
- **[choix]** Stratoctrine Spear : 2 lames volantes à 50 % par coup (3 s, Nightwither). Xenon Cutlass : entailles à
  100 % (~40 blocs).
- **[choix]** Twisted Netherite Sword : « use 1.6 » = 1,6 coup par seconde (38 images, comme l'épée de Minecraft) ; tue
  sur le coup un ennemi qui n'est pas un boss ni un segment de ver quand aucun boss n'est en vie (avec son butin).
- **[choix]** Wind Turbine Blade : estoc de 10 images ; après 3 estocs, 1 s d'attente ; clic droit pendant l'attente :
  coup x3 de taille et tornade (100 %, 3 s, frappe toutes les 5 images, cherche les ennemis).
- **[choix]** Overloaded Combatant Blaster : cadence de 2 images (le wiki dit 1), ±7,5° ; un tir d'onyx (300 %, explosion
  de 96 px) toutes les 10 balles ; Nightclear, Holy Flames, Evercold.
- **[choix]** Revolvin' Mc'Coy : 6 coups ; rechargement au clic droit (1 s) ou tout seul 1,5 s après le 6e ; série x1,2
  → x3,5 si moins d'1 s entre deux tirs ; balles-cactus : 4 épines à 45 % ; 2 dernières en pierre : Armor Crunch 5 s, 3
  rochers à 150 % (calculés sur le tir, multiplicateur compris).
- **[technique]** Sister's Toy Rifle : la balle tirée est la vraie munition (pour garder son effet), dessinée en mousse.
  **[choix]** Recharge de 1,5 s après 6 tirs ; les 3 premiers tirs suivants rebondissent vers un autre ennemi (500 px).
- **[choix]** Ram's Revenge : 12 mana (l'infobox n'en donne pas) ; Wither 4 s ; explosion de sang de 80 px à 50 %
  (Burning Blood 1 s) sur un ennemi ou un bloc.
- **[choix]** Shading Manual : un orbe à la fois, qui fait le tour du joueur (90 px) en 2 s et tire un rayon toutes les
  12 images.
- **[choix]** Shadow's Descent : 5 boules au plus, 20 s ; arrêtées au bout d'1 s ; esprit (50 %) toutes les 30 images ;
  zone de 160 px de 10 % à 100 % des dégâts en 10 s ; frappe furtive : pulsation (100 %, 240 px) toutes les secondes.

### Lot AG du 19/11 (`Content/Items/Accessories/WikiCoverings1119b.cs`)

« Coverings » fabricables (recettes du wiki). Valeurs des infobox ; rareté « C4 » → 0.

- **[choix]** Fathomless Soul Artifact : +15 % de dégâts et -20 PV max par seconde portée (jusqu'à 1 PV max), sans
  limite de dégâts ; tout repart de zéro si on l'enlève ou qu'on meurt.
- **[technique]** Ruées : ajoutées au système de ruées de Calamity (`PlayerDashEffect`). Mobilite Core : coup de
  bouclier, vitesse 26 puis 20, 100 dégâts de mêlée. Ravenous Soul Artifact : rebond (ShieldBonk) vers l'ennemi le plus
  proche à l'horizontale (40 blocs), 500 dégâts ; projectiles à -90 % pendant 20 images ; +500 d'aggro (« +500 % »).
- **[choix]** Night Cloak : PV et mana x3, dégâts +100 % ; « un Élémentaire en vie » = un boss dont le nom contient
  « Elemental » : Obstructed, dégâts +300 %, Holy Flames 5 s sur toutes les attaques. Immunité aux Holy Flames ;
  « Umbrus Fumes » n'existe pas encore. Prix : 0 (l'infobox a un modèle de prix à 5 valeurs).
- **[choix]** Exotic Beacon : un Élémentaire Exo (sans emplacement de sbire, comme les élémentaires des accessoires de
  Calamity) qui alterne toutes les 3 s : 3 cristaux chercheurs (50 %, toutes les 40 images) qui se divisent en 3 éclats
  à 33 %, puis une charge (= les lianes) ; Elemental Mix 2 s.
- **[choix]** Lunarspectre Tracers : +32 % de vitesse de saut = +1,6 dans
  l'échelle de Terraria ; fée toutes les 2 s de course au sol, 120 dégâts de la meilleure classe, sans critique ;
  Nightwither 3 s sur toutes les attaques. « Debuffs +33 % et +50 % de durée » non fait (aucun crochet pour les debuffs
  des autres objets).
- **[choix]** Dreamy Belt : un papillon toutes les 3 s, 5 au plus, qui tirent une balle (150 dégâts magiques) toutes les
  40 images ; touche « Butterfly Release » (G par défaut) : ils foncent vers le curseur (1,5 s) puis disparaissent ;
  avec les 5 papillons, un coup de vraie mêlée lance l'onde (dégâts de l'arme, 1,5 s), recharge 5 s.

### Lot AH du 19/11 (`Content/Items/Tools/WikiTools1119b.cs`)

Outils et potions fabricables (recettes du wiki). Puissance de hache de Terraria = valeur du wiki / 5.

- **[choix]** Braxaxe : clic gauche pioche 299 % + hache, clic droit hache + marteau ; marteau ramené à 300 % (au-delà
  rien ne change) ; cadence 1 ; +20 de portée. « Primordial Ore sous sa forme d'objet » non fait (pas de Primordial Ore).
- **[choix]** Destinary : tronçonneuse (hache 600 = « infinie ») ; un disque (10 %, frappe à chaque image) toutes les 20
  images, qui revient au curseur ou à 600 px et abat le bloc d'arbre qu'il traverse.
- Grarble Obliterator : foreuse (pioche 50 %, hache 30 %), cadence de minage 6 (« toolspeed »).
- **[choix]** Twisted Netherite Shovel : un carré de 10 x 10 blocs au curseur (à portée d'outil) par coup, avec la
  pioche de 60 % (les blocs plus durs ou protégés restent).
- **[choix]** Supreme Strange Brew : 200 PV puis 0 à 125 de plus au hasard ; Potion Sickness tirée entre 40 et 70 s.
  La durée de Potion Sickness des potions du wiki (Active Healing Potion comprise) est maintenant fixée exactement.

### Lot AI du 19/11 (`Content/Items/Placeables/WikiStations1119.cs`)

Stations d'artisanat du wiki (recettes du wiki), posables ; les recettes qui les demandent les trouvent par le nom de
l'objet. Planches de tuiles faites par `tools/import_sprite.py --tile LxH` depuis l'image « (placed) » du wiki (complétée
jusqu'à L × H cases, centrée en largeur et posée en bas, puis découpée en cases de 16 px espacées de 2 px).

- Bronze Smelter (3 × 3) et Advanced Void Condenser (3 × 3) : sources de lumière (couleur de leur infobox) ; ce qu'ils
  fabriquent (mobilier Bronze et Skylac) n'existe pas encore. Rareté « C1 » → 0 ; « No value » → 0.
- Scroll Press (3 × 2) : sert aussi de Loom, Sawmill, Dye Vat et de source d'eau ; les parchemins n'existent pas encore.
- Pas fait : Plague Torch (pas d'image posée sur le wiki).

### Lot AJ du 19/11 (`Content/Items/Weapons/WikiWeapons1119ab.cs`)

Armes, munition, potion et matériaux fabricables (recettes du wiki). Rareté « C1 » → 0.

- **[choix]** Titan Tides : aura tenue, pleine puissance en 6 s (taille x3, rotation x5, dégâts x1 → x3) ; 3 lames de God
  Slayer à 20 % par coup (God Slayer Inferno 1 s) ; Shred (celui de Tendon Tides) à 10 % après 4,5 s.
- **[choix]** Gearwork Shield : la photo garde position, vitesse, PV et ai[] des ennemis qu'on peut viser ; le retour en
  arrière est une frappe furtive si la furtivité est pleine (20 fois les dégâts, la furtivité est consommée) ; pendant la
  recharge (1 min), le bouclier se lance (boomerang) et chaque coup retire 1 s. **[technique]** En multijoueur, le retour
  en arrière ne se fait pas (il faudrait passer par le serveur).
- **[choix]** Tyrant Shield : cadavre tenu devant le joueur, tourné vers le curseur ; un ennemi ou un projectile ennemi qui
  le touche en venant vers lui à l'horizontale (> 0,5 de vitesse) : 5980 dégâts sans classe (avec les bonus) ou renvoi
  (le projectile devient ami, 5980 dégâts, vitesse x1,5) ; les projectiles de plus de 64 px (rayons) ne sont pas renvoyés ;
  ensuite 1 min sans pouvoir le tenir.
- **[choix]** The Ones Striker : pièces en chaîne (écart de 0,15 tir) ; dégâts du tableau de la page, avec les bonus à
  distance ; Midas : argent 1 s, or 10 s, platine 100 s, Cosmilite 1000 s (le cuivre n'en donne pas). Klepticoin et
  Miracle Coin n'existent pas encore.
- **[choix]** Cosmilite Coin : munition de The Ones Striker seulement (la note de la page, avec Tales of the Aquatic) ; pas
  d'échange automatique avec les pièces de platine.
- **[choix]** Uncharged Flahium : 60 minutes de jeu = 60 s dans l'inventaire, puis tout le paquet devient des Flahium
  Bars. Merge Flah : la transformation dans la lave n'est pas faite. Soul Container : sans effet (pas encore d'âmes).

### Lot AK du 19/11 (`Content/Items/Pets/WikiPets1119.cs`)

Familiers et un objet d'invocation fabricables (recettes du wiki).

- **[choix]** Familiers (Green Lizard, InxieRatZey, Cynthian Serpent) : image fixe du wiki retournée selon le sens (pas
  d'animation sur le wiki) ; au sol, ils sautent devant un obstacle et volent quand ils sont à plus de 500 px du joueur
  (comme ceux de Terraria) ; InxieRatZey fonce quand il est à plus de 250 px (« peut sauter et foncer »). **[technique]**
  InxieRatZey n'a pas d'icône de buff sur le wiki : celle du lézard de compagnie de Terraria.
- Astralination : comme l'Astral Chunk de Calamity, la nuit seulement ; non consommée.
- Pas faits : les autres objets d'invocation du wiki (Astral Communicator, Celestial Geode, Draedon Power Pie, Eschaton,
  Fleshly Horn, Fused Eye, Gooz Sayer's Coin, Lantern Shard, Oddest Mushroom, Puffy Abomination, Artificial Reactive
  Matter) : leurs boss n'existent pas encore.

### Lot AL du 19/11 (`Content/Items/Weapons/WikiWeapons1119ac.cs`)

Armes fabricables (recettes du wiki). Rareté « C3 » → 0.

- **[choix]** H.S Trident : un rayon de lumière (100 %, perce tout, 1 s) part derrière le joueur à chaque coup.
- ~~XB-∞ Hekate~~ : **remplacée le 04/12** par la version du 03/12 (section « XB-∞ Hekate et P.G.D.R. ») : les deux
  classes portaient le même nom et empêchaient le mod de se charger.
- **[choix]** Gloomy Trident : combo coup / coup inversé / estoc ; 5 perles noires à 50 % par coup ; estoc : maelström de 2 s
  qui avance et fait tomber un éclair (50 %, Electrified 2 s) toutes les 15 images. Revengeance : +1 % de Rage par seconde
  en la tenant ; quand la Rage s'active (recharge 60 s), elle est annulée (Rage à 0) et remplacée par le maelström du
  mirage (5 s, x2 dégâts, 400 px, aspire les ennemis non-boss, 5 éclairs à la fois) ; Terror of the Abyss 5 s aux ennemis
  à moins de 1400 px. Terror of the Abyss : -50 % de réduction des dégâts, -30 % de dégâts infligés, -60 défense. Le
  mirage lui-même n'est pas dessiné.
- **[choix]** Stringstreaker : 2 lignes de 800 px à ±4° vers le curseur tant qu'on tire (une frappe toutes les 6 images à
  10 % = 1200/s) ; une balle à 150 % par ligne et par tir ; utilise des balles.
- **[choix]** Wrath of the Gods : une pulsation à la fois (20 s) ; un anneau de 48 boules de feu (25 %) par seconde ;
  tous les 10 anneaux, hexagramme de 36 orbes (75 %) et rayon rouge (500 %, 1 s) qui suit l'ennemi le plus proche.
- **[choix]** Grand Purification : « Open » = clic droit ; flammes d'1 s (frappe toutes les 5 images, dégâts x1 → x2,5) ;
  Supernova de 480 px à 500 % (Betsy's Curse 10 s), recharge 2 min, pendant laquelle le clic droit fait un pilier de
  lumière (75 %, 1 s).
- **[choix]** Consequences of Power : PW-MK1 (1 emplacement), 4 s par mode : 4 missiles chercheurs à 50 % toutes les 20
  images ; 3 tirs de railgun à 150 % (percent) toutes les 40 images ; ruée vers l'ennemi en posant une mine (aura de
  120 px à 30 %, 3 s) toutes les 30 images.
- **[technique]** Grand Purification : « {and purify} » de l'infobulle écrit « (and purify) » (les accolades sont des
  emplacements de format pour tModLoader).
- Pas faits : Wisdom of Survival (page sans description), Palladium Dartshooter (redirige vers la Cobadium Rifle).

### Lot AM du 19/11 : ancienne Wulfrum armor (`Content/Legacy/Items/Armor/Wulfrum/`)

Les pages Wulfrum Helm, Headgear, Visage, Mask, Helmet et Leggings redirigent vers « Wulfrum armor » (qui décrit l'armure
actuelle de Calamity, Hat & Goggles / Jacket / Overalls) mais ont toujours leurs recettes dans le registre de l'Iron
Anvil, comme la « Wulfrum Armor » (plastron). Portées depuis la version de 2022-07 de Calamity (avec leurs sprites portés) :
valeurs de cette version, recettes du wiki (Wulfrum Bar = Wulfrum Metal Scrap, Energy Core). Ensemble : +3 défense, +5
sous 50 % de vie ; Helm (mêlée) +100 d'aggro, Mask (spy) furtivité de 50, Helmet (invocation) +1 sbire. Les deux
Wulfrum armors existent côte à côte (la page « Wulfrum Hood » n'a pas de recette : non portée).

- Wiki corrigé : la recette du Wulfrum Mask avait une ligne « Alloy Bar | -1 » (vandalisme) qui la rendait illisible ;
  retirée. (Restent illisibles : Desert Medallion « Wulfrum Bar | 0 », Victide Breastplate « Alloy Bar | sqrt(-1) ».)

### Lot AN du 19/11 (`Content/Items/Armor/WikiArmorSets1119.cs`)

Ensembles d'armure fabricables (recettes du wiki). **[technique]** Le wiki n'a que les icônes : rendu porté provisoire repris
d'armures de Calamity (listé dans `docs/SPRITES.md`) : Twisted Netherite = Fearmonger, Elderstone = Marnite Architect,
Frozen = Daedalus (mêlée), Archangel = Aerospec (mêlée), Catarachedrae = Bloodflare (mêlée).

- **[choix]** Twisted Netherite : les bottes sont un accessoire (pas d'emplacement de bottes dans Terraria) ; le bonus
  d'ensemble (Wither 10 s sur toutes les attaques) demande les 3 pièces et les bottes. « Les objets lâchés ne disparaissent
  plus » : la page dit que ça ne marche pas (bug), donc non fait.
- **[choix]** Elderstone : clone de l'œil de Xeroc sans emplacement de sbire, rayon de 1000 dégâts d'invocation toutes les
  40 images ; texture provisoire d'un Demon Eye teinté (le wiki n'a qu'une illustration).
- **[choix]** Frozen : touche de bonus d'armure de Calamity ; fenêtre de parade de 20 images ; parer un ennemi annule le
  coup, lui fait 100 dégâts de mêlée et donne 1 s d'invulnérabilité ; parer un projectile divise ses dégâts par deux ;
  recharge 5 s ; ne rien parer : Frozen 1 s et recharge 10 s. « Froid » = Frostburn, Frostbite, Chilled, Frozen, Glacial
  State ; « vous visent plus » = +400 d'aggro ; « +20 % de taille en vraie mêlée » = +20 % de taille des armes de mêlée.
- **[technique]** Catarachedrae « fabricable seulement en Revengeance » : pas de condition sur les recettes du wiki.

### Lot AO du 20/11 : Tainted Potions (`Content/Items/Potions/TaintedPotions.cs`)

Les 38 potions de la page qui ont une recette (potion vanilla + Disgusting Meat, Placed Bottle). Une classe d'objet et une
de buff, une instance par potion ; icône du buff vanilla (celle du tableau). Les 4 lignes « DESCRIPTION » de la page
(Anechoic Coating, Aureus Cell, Bounding, Cadence) n'ont pas de recette : pas faites. Les deux modes.

- **[choix]** Rareté, prix et animation de la potion vanilla d'origine. Potion normale et Tainted s'excluent (Notes).
- **[choix]** Chiffres que la page ne donne pas : Archery -10 % dégâts de flèche, -20 % vitesse, +30 % cadence des arcs ;
  Battle : apparitions divisées par 2, ennemis apparus près du joueur +30 % vie et dégâts, butin résolu deux fois (pas
  les boss) ; Builder : -25 % vitesse de pose, -2 de portée, 20 % de blocs (1 × 1) non consommés, qui ne lâchent rien une
  fois cassés (**[technique]** positions non sauvegardées) ; Calming : apparitions x2, « banner weakness » = +50 % de
  dégâts infligés et -25 % de dégâts reçus de tous les ennemis ; Crate : une caisse sur deux devient une prise normale,
  caisses en double ; Dangersense : toutes les 2 s, plaques de pression et pièges à 30 blocs déclenchés ; Endurance : la
  réduction de dégâts (DR de Calamity) des ennemis baisse de 10 points ; Featherfall : ennemis au sol blessés après 25
  blocs de chute, 10 par bloc (comme le joueur) ; Fishing : -20 de pêche, 1 prise sur 6 hors Blood Moon = ennemi de Blood
  Moon (ceux du Hardmode après le Wall of Flesh) ; Gills : souffle deux fois plus court, aucun dégât sous l'eau tant qu'il
  reste du souffle ; Gravitation : toutes les 2 à 6 s, une chance sur deux d'inverser la gravité (on peut aussi l'inverser
  soi-même, comme avec le Gravity Globe) ; Heartreach : cœurs à 500 px d'un ennemi foncent sur lui (40 dégâts) ; Inferno :
  On Fire! sur soi et sur tous les ennemis à 2500 px ; Invisibility : ennemis invisibles et inoffensifs (contact) jusqu'au
  premier coup reçu ; Ironskin : -8 défense, dégâts de défense divisés par 2 ; Lifeforce : -20 % de vie max convertis en
  mana max ; Love : ennemis qui se touchent se blessent (leurs dégâts de contact, 0,5 s entre deux coups) ; Luck : 2 % de
  chances d'Astral Pearl par ennemi ; Magic Power : -10 % dégâts magiques, +100 % de recul ; Mana Regeneration : « mana
  drains twice as quickly » = sorts deux fois plus chers ; 1 coup magique sur 10 fait tomber une étoile (Starfury, demi-
  dégâts) ; Mining : -25 % vitesse de minage, +50 de puissance de pioche ; Night Owl : écran assombri à 50 % le jour,
  Confused 2 s à chaque coup ; Obsidian Skin : la lave tue, les ennemis y perdent 5 % de vie toutes les 0,5 s ; Rage : pas
  de critique, +30 % de dégâts ; Regeneration : plus de régénération, 1 coup sur 20 fait tomber un cœur ; Shine : écran
  noirci à 85 % (pour rester jouable), tirs à tête chercheuse (500 px ; pas les sbires, lances et armes tenues) ; Sonar :
  la prise est tirée au hasard parmi 30 poissons, caisses et déchets ; Spelunker : minerais dessinés comme un bloc voisin,
  ramassés à moins de 4 blocs ; Stink : ennemis (pas les boss) à moins de 320 px s'enfuient ; Summoning : 999 sbires,
  qui disparaissent au bout de 5 s ; Swiftness : -25 % de vitesse, accélération et freinage immédiats ; Thorns : 25 % des
  tirs renvoyés par l'ennemi touché (le tir renvoyé peut toucher les autres) ; Titan : plus aucun recul ; Warmth : dégâts
  de lave -50 %, des ennemis de l'élément Fire -25 %, brûlures deux fois moins fortes ; Water Walking : on marche sur l'air
  (bas pour descendre), toucher le sol tue (3 s de grâce après avoir bu) ; Wrath : dégâts à 0, chaque seconde un ennemi
  proche (pas un boss) meurt en lâchant son butin.

### Lot AP du 20/11 : armes (`Content/Items/Weapons/WikiWeapons1120.cs`)

- **[choix]** Jake : épée sans projectile (« no unique animations and shoots no projectiles ») ; messages de la page en
  texte de combat au-dessus du joueur à chaque ennemi tué.
- **[choix]** RGB Graydron : entaille de la Murasama de Calamity (classe héritée), recolorée en arc-en-ciel ; 50 % de
  critique (46 + 4 de base).
- **[choix]** Totality Tides : boule au curseur, un des cinq tirs exo au hasard toutes les 8 images vers boule - joueur ;
  « parfaitement centrée » = moins de 24 px ; textures de projectiles de Calamity (Exobeam, Exo Crystal Arrow, Cosmic
  Energy Spiral, Blazing Phantom Blade) ; éclair = poussière arc-en-ciel.
- **[choix]** Bazooka : +1 % de la vie actuelle de la cible ; explosion de 80 px ; deux tirs par combat (compteur remis à
  zéro quand il n'y a plus de boss). Grenade Shells vendues par l'Arms Dealer avec un Bazooka dans l'inventaire.
- **[choix]** Ghoststreaker : comme la Stringstreaker, 4 lignes à ±2° et ±6°, 90 par frappe toutes les 6 images ; rareté
  « C3 » de l'addon = CalamityRed.
- **[choix]** Ogscule : un rayon toutes les 12 images, 40 images de vie, qui tourne vers le curseur de 0,03 rad par image ;
  ne fait rien en pré-Hardmode (Notes). Source : Demon Eye 10 % avec au moins 3 Ebonwood Chairs dans l'inventaire et les
  emplacements d'apparence d'armure vides (des chaises ne s'équipent pas) ; sa recette du wiki demande la bannière d'un
  ennemi qui n'existe pas.
- **[choix]** Wisdom of Survival (page sans description) : grande orbe d'eau lente qui traverse tout, 6 gouttes
  chercheuses à sa disparition.
- **[choix]** Terreye Staff : trio de 4 places (4/3 chacun) ; sigil (texture du Terra Sigil de Calamity) en 300 images de
  clic droit maintenu ; convergence en 20 images, impact à 500 % ; cœurs terra = Living Shard, 10 PV.
- **[choix]** The Dreaming Ghost : 2 places par papillon ; violet : charge toutes les 25 images, 3 Crystal Shards au
  contact ; rose : immobile, une balle sakura chercheuse toutes les 8 images.

### Lot AQ du 20/11 : coverings composés (`Content/Items/Accessories/WikiCoverings1120.cs`)

- **[technique]** « Grants the effects of X » : l'UpdateAccessory de l'objet de Calamity est appelé tel quel (Fungal
  Symbiote, Warbanner of the Righteous, Dragon Scales, Ethereal Extorter, Heart of the Elements, Gladiator's Locket, Howl's
  Heart).
- **[choix]** Quantum Flahium Shock Device : Warbanner de Calamity (celui que Calamity++ appelle Warbanner of the Sun) ;
  Yoyo Bag = gant, ficelle et contrepoids noir vanilla ; 4 éclats de flah (25 % du coup) au plus toutes les 10 images en
  vraie mêlée.
- **[choix]** Quantum Flahium Ejection Device : flahblade toutes les 30 images par tir de spy (7 au plus) ; 3 flares
  (300) au premier instant d'une frappe furtive. **[technique]** Ruée « Booster Dash » (texte coupé sur la page) non faite.
- **[choix]** Zenith Arcanum : « +20 % de défense » = un cinquième de la défense ajouté ; un membre squelettique au plus
  toutes les 30 images. Demon Flames : le debuff du wiki (lot BC ; Brimstone Flames avant). **[technique]** Plague, Sulphur Elemental et Young Duke
  n'existent pas dans Calamity : absents.

### Lot AR du 20/11 : objets simples (`Content/Items/WikiItems1120.cs`)

- **[technique]** Klepticoin et Exo Avalon : valeur au maximum du jeu (10 000 platine ne tient pas dans un entier ;
  l'Exo Avalon est « vendu » exactement ce maximum). Klepticoin : munition du Coin Gun à 6000.
- **[choix]** Dialup (« a hammer i think », sans chiffres) : marteau 250 %, 300 dégâts, 8 images.

### Lot AS du 20/11 : butin du wiki de PNJ existants (`Content/Items/Weapons/WikiWeapons1120b.cs`)

Objets que le butin du wiki donne à des PNJ qui existent (Plaguebringer Goliath, Providence, Crabulon, Present Mimic, Snow
Balla, Cosmic Elemental, ennemis de surface, ennemis mécaniques) : WikiLoot les ajoute dès que l'objet existe.

- **[choix]** Holiday Halberd : nuage toutes les 10 images, 25 % des dégâts, 1 s, même debuff que le sac.
- **[choix]** The Last Lightice : pas de vraie tuile posée (pour ne pas abîmer le monde) ; la glace s'arrête et reste 3 s.
- **[choix]** Death-Needle Stinger : aiguille plantée 2 s, portée 600 px, dard 250 px ; traction de 8 px par image.
- **[choix]** Cirrhotipede : 3 nanites au bout du fouet au milieu du coup, 25 % des dégâts, 3 s.
- **[choix]** Plague Caller MK III : dégâts x places prises ; missile / 20 images, abeille / 10, mini-Plaguebringer / 90.
- **[choix]** Bad Apple : une attaque du cycle toutes les 2 s ; 8 flammèches par étoile ; icône du buff du Plague Emperor
  (pas d'icône d'Utsuho sur le wiki, listé dans `docs/SPRITES.md`).
- **[choix]** Oil Bottle (Cyn) : repousse à 16 px par image les ennemis qui ont un recul (pas les boss).
- **[choix]** Cosmic Stone : sbire sans place (accessoire), sprite de notre Cosmic Elemental.

### Lot AT du 20/11 : suite du butin du wiki (`Content/Items/WikiItems1120b.cs`)

- **[choix]** Kos Fragment (Skeletron) : mêmes règles que la Mark of Providence de Calamity (= Rune of Kos), mais dès le
  pré-Hardmode : dans l'espace la Storm Weaver, au Donjon le Ceaseless Void, aux Enfers Signus (les « Cloud Pusher »,
  « Ceasing Void » et « Sigmund » de la page).
- **[choix]** Devious Aestheticus (Moon Lord) : un cristal + un par place de sbire vide (8 au plus), éventail de 10° ; le
  cristal principal éclate en 3 cristaux de l'Aestheticus ; l'arme frappe aussi au contact (Vaporfied 4 s).
- **[choix]** Wakasagihime : -2 défense et +10 % de recul subi par coup ; choc contre un mur dans la seconde = 12 x
  vitesse. **[technique]** Le « Karma » (boss appelés en tuant dans l'océan) n'est pas fait.
- **[choix]** Familiers Everflute (Weird Bird) et Crystallised Stiriatic Chunk : au sol, ils volent pour rattraper le joueur.

### Lot AU du 20/11 : objets qui débloquent une recette (`Content/Items/WikiItems1120c.cs`)

- **[choix]** Miracle Coin et Klepticoin dans The Ones Striker : valeurs du tableau de sa page (560 x 10, 9999 x 14),
  Midas sans fin ; la Miracle Coin n'est la munition que de cette arme (Notes).
- **[choix]** Salt Booklet : 1 chance sur 50 par Sulphurous Sand à l'Extractinator (la page ne donne pas la chance).
- **[choix]** Demon Core : cœur qui traverse 2 ennemis, 2 s ; aura Shadowflame toutes les 10 images ; nuage de 3 s. Sa
  recette demande « Bundle o' Bones », sans page : alias vers le Bone de Terraria (`tools/glossary.json`), comme les
  autres armes « Night's » (une arme par biome : maléfique, jungle, enfers, Donjon).
- **[choix]** World Breaker : la boule casse ce qu'une pioche peut casser (pas les meubles ni les coffres), 5 s.
- **[technique]** Entropic Refiner : 4 × 4 cases comme l'image du bloc posé (la page dit 3 × 3) ; Static Refiner, Crystal
  Ball, sources d'eau, de lave, de miel et de Shimmer.

### Lot AV du 20/11 : armes (`Content/Items/Weapons/WikiWeapons1120c.cs`)

- **[choix]** Charity : dégâts du tableau ajoutés à ceux de la pièce (cuivre 15, argent 60 ; or 240 et platine 960 en
  continuant la progression, la page s'arrête à l'argent) ; Midas 10 s (argent) et 20 s (or).
- **[choix]** Cobadium Rifle : affiché « Palladium Dartshooter », le nom de l'infobox, du texte et des recettes ; écart de 4°.
- **[choix]** Frostflow Edge : la perte de vie du clic droit ne tue pas (1 PV au moins) ; une vague glaciale par coup
  pendant le renfort ; les 4 % / 2 % sont une frappe directe (ni défense ni réduction), tête des vers seulement.
- **[choix]** Omega Ray : un laser par tir à gauche ; le rayon du clic droit se divise au bout de 20 images en 5 lasers.
- **[choix]** Flame Boy Popsicle : un esquimau à la fois, perdu (rang remis à zéro) s'il n'est pas ramassé en 5 s ;
  tourbillon de 200 px (300 en S+) ; 6 éclats au rang U ; dégâts et critique du rang en cours (tableau de la page).

### Lot AW du 20/11 : Hornet Round armor (`Content/Items/Armor/WikiArmorSets1120.cs`)

- **[technique]** Rendu porté provisoire : armure Auric Tesla de Calamity (le wiki n'a que les icônes, `docs/SPRITES.md`).
- **[choix]** 22 nains auriques sans place de sbire, 300 dégâts d'invocation de base, en cercle autour du joueur ; les grands
  tirent un 22 Hornet Round toutes les 45 images. Frelon (touche de bonus d'armure) : 20 px par image dans la direction
  des touches, sans gravité ni dégâts de chute ; le joueur est dessiné en frelon (image « Hornet » de la page).
  **[technique]** Forme de frelon non synchronisée en multijoueur.

### Lot AX du 20/11 : coverings composés et Earthshooter (`Content/Items/Accessories/WikiCoverings1120b.cs`)

- **[technique]** Spy's Lootbox (12 ingrédients), Universal Stone (6 pierres) et Shadowspectre Tracers (Seraph Tracers +
  Lunarspectre Tracers) : les UpdateAccessory des ingrédients sont appelés tels quels.
- **[choix]** Shadowspectre Tracers : planche d'ailes des Seraph Tracers en attendant un sprite ; vol infini ; fées et Moon
  Burnt des Lunarspectre Tracers. **[technique]** Pas faits : plongeon, ruée en ombre, Umbrus Fumes (pas de page),
  debuffs renforcés.
- **[choix]** Spy's Lootbox : la copie qui tombe = le même tir à 30 %, depuis 800 px au-dessus du curseur. **[technique]**
  Pas faits : éclats de la copie, tornades, aura de la touche Spectral Veil, explosion quand on est touché.
- **[choix]** Universal Stone : le Cosmic Conflict Construct = le Cosmic Elemental de la Cosmic Stone à 4002 dégâts (pas
  d'image du construct) ; bouclier de 120 px, God Slayer Inferno 3 s toutes les 30 images. **[technique]** Cosmichid et
  Mana Burn non faits.
- **[choix]** « Celestial Tracers » (nom du Fandom des Seraph Tracers, `reports/renames.md`) : alias pour les recettes
  seulement (`tools/glossary.json`), sans renommer l'objet de Calamity (à trancher, voir `docs/TESTS.md`).

### Lot AY du 20/11 : chaîne des gelées (`Content/Items/Accessories/WikiCoverings1120c.cs`)

Nucleate Gello (Cragmaw Mire) → Assortegelatin → Slimelgamation → The Godfather : chaque objet reprend les effets de ses
ingrédients (Royal Gel et Volatile Gelatin de Terraria, The Amalgam, The Sponge, Abyssal Diving Suit, Nebulous Core, Hide
of Astrum Deus, Deep Diver, The Transformer, Luxor's Gift de Calamity).

- **[choix]** Nucleate Gello : butin de sa page (pas de celle du Cragmaw Mire) : 100 % avant Polterghast (Acid Rain de
  niveau 2), 10 % après (niveau 3), gardé en Full Fandom.
- **[choix]** Slime d'accessoire (Nucleate 40, slime du biome de l'Assortegelatin 400) : saute sur l'ennemi, s'y colle 2 s ;
  texture du slime bleu teinte selon le biome. « Pacifiés » = ils ne vous touchent plus (les servants des quatre boss pour
  le Nucleate Gello ; tous les slimes, boss compris, pour l'Assortegelatin et ses améliorations).
- **[technique]** Pas faits : les slimes sauvages qui se battent pour vous ; la ruée Plague Pack et les mini-projectiles
  de The Godfather.

### Lot AZ du 20/11 : butin selon la difficulté (`Content/Items/Accessories/WikiCoverings1120d.cs`)

Objets que les pages d'objets font tomber en Expert, Revengeance ou Death (lus depuis le 20/11, voir section 7).

- **[choix]** Arcanoid Orb : touche « Arcanoid Orb » (F) ; en la maintenant, 1 mana toutes les 3 images ; dégâts
  d'invocation, sans place.
- **[choix]** Astral Bulwark : 5 étoiles à 50 dégâts vers l'ennemi le plus proche ; objet Expert.
- **[choix]** Blood Element : touche « Consume » (C) ; 10 morceaux au plus, +15 % de dégâts par morceau sur la prochaine
  attaque magique ; un morceau au plus toutes les 30 images. **[technique]** Contenants de viande à la place du mana : non fait.
- **[choix]** Burden Breaker : vitesse maximale ramenée à 60 px par image (la page dit 2557 mph) pour que les blocs
  arrêtent encore le joueur.
- **[choix]** Dread Bone : sbire absent 3 s après l'explosion.
- **[technique]** Dust Bunny, Magma Booster, Ever Ink (+100 Stamina) : pas faits, la Stamina (addon Catalyst) n'existe pas.

### Lots BA et BB du 20/11 : The Everquartz, Hi-Scan Camera, Plaguecom Tablet

- **[choix]** The Everquartz : « régénération rapide » à l'arrêt = +10 ; touche « Piezoelectricity Mode » (V) ; barre de la
  page dessinée sous le joueur ; soin de 500 PV en 2 s = 25 PV toutes les 6 images.
- **[choix]** Hi-Scan Camera : clic droit change de mode ; flash centré sur le curseur ; « organique » = bruit de chair
  (NPCHit1), « spectral » = bruit de fantôme (NPCHit36, NPCHit54) ; « les debuffs que l'ennemi inflige » = ceux qu'il
  porte (3 au plus, retirés) ; debuffs rendus 10 s ; viseur de 20 x 12 blocs ; aucun modificateur.
- **[choix]** Plaguecom Tablet : clic droit change de forme ; un segment toutes les 3 images, contact toutes les 10 ; chaque
  ennemi touché par une ligne offensive subit 3 petites explosions (135 % au total) quand on relâche.
- **[technique]** La recette du Plague Caller MK III demande deux objets sans page (The Inflator's Controller, Li'l
  Mine) : il ne s'obtient que par le butin de la Plaguebringer Goliath.

### Lot BC du 20/11 : debuffs du wiki (`Content/Buffs/WikiDebuffs1120.cs`)

Demon Flames, Embers of Civilization, Hemophilia, Umbric Fumes, Lunar Aura, Accelerated Photosynthesis, Hemorrhaging,
Horror, Silva Stun : effets de l'infobox sur le joueur et sur les ennemis (perte de vie par seconde, défense, dégâts).

- **[choix]** Demon Flames infligé par toutes les armes avec la Demonshade armor (page du debuff), 5 s ; remplace Brimstone
  Flames dans le Zenith Arcanum. Umbric Fumes (« Umbrus Fumes » de la page) : toutes les attaques avec les Shadowspectre
  Tracers, 3 s.
- **[choix]** Embers of Civilization sur un ennemi : « -15 % de réduction des dégâts » = +15 % de dégâts reçus. Silva
  Stun et Accelerated Photosynthesis n'arrêtent pas les boss.
- **[technique]** Pas fait : déformation de la vision d'Umbric Fumes.
- **[technique]** Pages de debuffs qui décrivent des mécaniques de Calamity sous un autre nom (temps de recharge des
  armures, Elysian Guard...) ou d'anciennes versions (Freezing Weather, Heat Exhaustion) : laissées de côté.

### Lot BD du 20/11 : Demon Potion, Expired Medication, Desolate Flah (`Content/Items/WikiItems1120d.cs`)

- **[choix]** Demon Potion : « lâchée souvent par les slimes » = 1 chance sur 10 pour les slimes qui ne sont pas des boss
  (gardé en Full Fandom) ; Evil : apparitions et maximum d'ennemis x11 (+1000 %) ; icône du buff Battle.
- **[choix]** Expired Medication : -3 PV/s de régénération, +25 % sur le temps de recharge des potions. Butin : la page de la
  Plaguebringer Goliath la cite sans chance ; 100 % en Death, sur le boss, gardé en Full Fandom.
- **[choix]** Desolate Flah : les cinq objets à moins de 4 blocs les uns des autres, dans la lave ; une Flah, Washed, Blessed
  ou Cosmic Flah à la place de la Merge Flah détruit tout (Notes de la page).

### Lot BE du 20/11 : Polyphemalus (`Content/NPCs/Polyphemalus/`)

Boss Hardmode de la page : phase 1 (les quatre attaques des yeux à tour de rôle, 4 charges, bullet hell), puis les quatre
yeux séparés, chacun avec son cycle ; le dernier tué donne son objet (Heterochromia, Chain-Saw, Nystagmus, Tetrachromancy)
et l'Eye Mask de l'infobox. Mode défi (Shield of Cthulhu comme ruée) : coups du bouclier à 1000 critiques, pas de
séparation, Polypebral Shield. Fused Eye (recette du wiki) la nuit. Les deux modes.

- **[choix]** « ? » de l'infobox en Expert et plus : vie de 50 000 (et 17 000 / 25 000 par œil) mise à l'échelle par le jeu,
  dégâts des tirs à la moitié des dégâts de contact ({{dv}} des Inventors) ; furieux le jour (défense 80 de l'infobox, 50 %
  plus rapide) ; pas de contact les 2 premières secondes (Trivia).
- **[choix]** Attaques : 3 salves de 3 lasers prédictifs, 3 gerbes de glace (3 au centre, 4 sur les côtés), 3 volées de 8
  flèches en arc, 3 éventails de 5 boules d'ombre ; charges de 40 images, la 4e prédictive et suivie de 12 lasers + 8 vagues ;
  bullet hell de 4 s (une fois en orbite, une fois sur place). Yeux : 3 s d'orbite commune puis cycles de 10 s.
- **[choix]** Apparition naturelle « comme l'Eye of Cthulhu » : début de nuit, Hardmode après un boss mécanique, pas encore
  vaincu, une nuit sur 10, joueurs à 400 PV max ou plus ; message « You feel many evil presences watching you... ».
- **[choix]** Apprivoisé : un des quatre objets au hasard (pas d'œil tué en dernier) ; ne compte pas comme vaincu pour son
  drapeau, comme l'Acidsighter.
- **[choix]** **Taming** (absent de la page Taming) : concours de regards, 20 s cumulées la nuit, tourné vers lui à moins
  de 600 px (proposition, voir `docs/TESTS.md`). Le compte des boss apprivoisables passe à 48 (Supreme Calamitas
  demande de tous les apprivoiser).
- **[choix]** Objets : Heterochromia (arc de 15°, salve toutes les 12 images) ; Chain-Saw (balancée comme une épée, un œil
  par tranche de 100 d'obscurité au clic droit) ; Nystagmus (15 mana la spirale) ; Tetrachromancy (10 mana).
  **[technique]** Polypebral Shield : ricochets faits le 23/12, recharge des ruées de Calamity.

### Lot BF du 29/11 : Destroyer of Sanity (`Content/NPCs/DestroyerofSanity/`)

Super-défi pré-Hardmode de la page (Brain of Cthulhu devenu méconnaissable), invoqué par le Fleshly Horn (recette du wiki)
dans le Crimson ou la Corruption. Vie, défense, dégâts : infobox ({{dv}}). Podium protecteur, phases 1 et 2, attaques
renforcées, écrasement, yeux sombres, Sacrumentic Screamers (Expert) : prose de la page. Les deux modes.

- **[choix]** Chaotic Podium : 2000 PV ({{dv}} 2000/2500/3000), immobile ; tant qu'il existe, le boss a +9999 de défense
  et ne subit que 1 % des dégâts. Sacrumentic Screamer : leur onde fait 15 % de la vie max. **[technique 23/12]** Sacrumentic
  Screamers et Dark Eyes ont la vie, les dégâts et la défense de leur infobox (avant : 600 et 400 PV, valeurs choisies par erreur).
- **[choix]** Phase 2 : défense 45 (la page ne la donne pas pour la phase 2).
- **[choix]** Chaos Tendril : -20 PV/s, s'arrête à 1 % de la vie max (« until player hits 1% HP »).
- **[choix]** Fleshly Horn : non consommé ; après le Wall of Flesh, inutilisable (pourri, teinte verdâtre) si le boss n'a
  pas été vaincu avant. Pas de Taming : c'est un superboss.
- **[choix]** Écrasement : le joueur est privé d'ailes quelques instants (`SanityPlayer.NoWings`).
- **[choix]** Armes (une sur cinq tombe toujours, butin du wiki) :
  - Bleeding Influx : épée de sang chercheuse ; 6 dents réparties sur 3 ennemis à moins de 500 px, à 85 % ; contact avec
    un tir ennemi aussi.
  - Draftogen : au plus 12 bouffées (la plus vieille disparaît) ; bouffée à 1/6 des dégâts toutes les 30 images, grossit
    jusqu'à x3 ; explosion à 18 fois les dégâts de la bouffée + ceux du tir de feu, en chaîne sur le gaz à moins de 140 px ;
    « feu » = l'étincelle et les tirs de feu vanilla connus (flèches de feu, Flamethrower, Flower of Fire...).
  - Fleshly Megaphone : le « A » vit 2 s ; Irritated 3 s (+50 % de dégâts reçus et infligés).
  - Neural Whipper-Snapper : 5 chocs par marque, chacun retire 3 défense (cumulés, sans limite) ; excitation +1 par
    coup de fouet, Manic Seeker à 150.
  - Hemorr-Rang : 5 pointes, une charge toutes les 30 images ; pointe plantée 5 s, 50 % des dégâts par seconde ; frappe
    furtive : 3 boomerangs en orbite 10 s, puis partent 1 s avant de charger.
- **[technique]** Pulsating Flesh, Destroyer of Sanity (Lore) et son Treasure Bag n'existent pas encore : non lâchés.

### Lot BG du 29/11 : 18 armes à page courte (`Content/Items/Weapons/WikiWeapons1129.cs`)

Valeurs des infobox, comportements de la prose, dans les deux modes. Recettes du wiki : Outplanetary Dartshooter, Dart Sun
(« Godterminal Infernatory Blaster » dans les registres, redirection), Vehement Gemstone, Ore Spawner Staff (Antlion Bar
pas encore dans le jeu). Sources pas encore dans le jeu (TODO avec elles) : Collector et Blueprints (Hand Hook, Wrenching
whip, Wrecking Ball, Flint), The General (Winter Breeze, Christmas Carol), Wet Rat (The Watered Pew Pew), Sloome (Elusive
Feather), The Wall of Bronze (A M S), XP-00 Hypnos (Neuraze), Sodis (Reactor Accelerator). Venus Flytrap, Gel Sword et
Plumage Pow n'ont aucune source sur le wiki. Reactive Flames (debuff) d'après sa page.

- **[choix]** Plumage Pow : la tête sort 18 images puis revient ; 8 traits auriques (30 %, légèrement chercheurs,
  Electrified 2 s) toutes les 15 images.
- **[choix]** Wrecking Ball : 2 boules à 50 % tombent de 600 px au-dessus de l'ennemi, lanceur ou distance à pile ou face.
- **[choix]** Hand Hook : projeté à 16 vers l'arrière, fenêtre de 1 s pour heurter un bloc ; pas les boss ni les ennemis
  insensibles au recul. **[technique]** Calculé chez le joueur qui frappe (multijoueur approximatif).
- **[choix]** Flint : bouton tenu 1,5 s → le coup suivant est chargé (dégâts x2 = 156, vague de feu qui court sur le sol),
  puis la charge repart ; flamme aux pieds à 50 % (On Fire! 5 s). L'accès à The Exosphere n'existe pas encore.
- **[choix]** Ore Spawner Staff : 3 à 8 minerais (vanilla de cuivre à Luminite, et ceux de Calamity, jusqu'à l'Exodium).
- **[choix]** Christmas Carol : une onde par seconde au plus ; elle atteint 300 blocs en 2 s, un coup toutes les 6 images.
- **[choix]** Wrenching whip : rareté Pink (absente) ; traction à 12 vers le joueur.
- **[choix]** Winter Breeze : 5 flèches de glace à 50 % sur ±0,25 rad (Frostburn 5 s).
- **[choix]** Dart Sun : 5 boules de feu à 50 % qui tournent 3 s puis cherchent ; la fléchette est la munition tirée.
- **[choix]** Reactor Accelerator : explosion de 80 px aux dégâts pleins ; 2 pierres à 50 % lâchées à la mort de la flèche
  de glace, 3 rebonds. Rareté « C3 » = CalamityRed.
- **[choix]** Outplanetary Dartshooter : une fléchette par debuff (3 s), Elemental Mix 2 s, ±0,12 rad.
- **[choix]** Vehement Gemstone : ennemis à moins de 1000 px ; sans ennemi, la gerbe part vers le curseur (sans mana).
- **[choix]** Neuraze : dégâts x(1 + 1999 × charge), largeur 16 à 160 px, linéaires sur 60 s ; rayon de 2400 px.
- **[choix]** The Watered Pew Pew : 3 bulles par tir (±0,35 rad), 20 images de vie.
- **[choix]** Elusive Feather : use 20 ; aura de 120 px ; les debuffs de Calamity qui font des dégâts et ceux du jeu de
  base (feu, givre, poisons, Shadowflame, Daybreak). Exo Annihilate n'existe pas : pas infligé.
- **[choix]** Reactive Flames : le « -50 % de réduction des dégâts » = -0,5 d'endurance.

### Lot BH du 29/11 : The Wall of Bronze (`Content/NPCs/WallofBronze/`)

Boss Godseeker de la page (Wall of Flesh mécanique), dans les deux modes : Ancient Console + Bloody Vein, traversée du
monde, armes toutes les 30/25/20 s, bouclier du visage (4/3/2 armes), salves de Plasma Lasers {{dv|2|3|4|5}}, Mechanical
Leech et Metal Maw, rayon du visage en Expert, phase 2 de Revengeance à 10 %. Vie, défense, DR et dégâts : infobox. Butin
du wiki par WikiLoot (Large Father, A M S, The WOBbler, Omega Healing Potion, Heavy Metal Trash Can). **[technique]** Le Heavy Metal Trash Can tombe aussi en mode normal :
la note `{{expert|100%}}` est sur une ligne `custom` que `gen_loot.py` ne lit pas (à corriger). Taming de
la page : « Lead the Wall of Bronze to the opposite side of the world » (49 boss apprivoisables).

- **[choix]** Vitesse 3 px/image (+30 % en phase 2, x3 après 10 s sans joueur à moins de 2400 px) ; il suit la hauteur
  du joueur ; départ 1200 px derrière le joueur, vers le côté le plus loin du monde ; disparaît à 40 blocs du bord.
- **[choix]** Taming : réussi quand il arrive à 100 blocs du bord opposé sans avoir été frappé.
- **[choix]** Armes : 3 à la fois (griffe, laser, tourelle ; griffes seulement en phase 2), à ±100–420 px du visage.
  Griffe : 2 s de repos, ruée à 18 vers la position prévue (20 images d'avance), retour après un bloc ou 700 px ; phase 2 :
  invulnérable, 27, 1 s. Laser : charge 3 s (1,5 s Expert), rayon droit devant tant qu'il glisse vers le visage (1 ou
  1,5 px/image), puis recommence ailleurs. Tourelle : salve toutes les 2,5 s sur ±0,3 rad.
- **[choix]** Visage : salves de 5 lasers (±0,3 rad) toutes les 4 s (2,5 s en phase 2), 12 images entre deux salves ;
  un sbire toutes les 10 s (6 s en Revengeance), 6 au plus ; rayon Expert toutes les 15 s (5 s en phase 2, en arc).
  Rayons : 3000 px, 3 s ; celui du visage inflige Brimstone Flames 6 s, celui des Bronze Lasers Embers of Civilization
  10 s (« Plasma Ray »).
- **[choix]** Mechanical Leech : un seul PNJ dessiné avec sa traîne (pas de segments), vitesse 14, laser toutes les 2 s
  en Expert. Metal Maw : boule de plasma toutes les 2,5 s en Expert, 3 rebonds. Tous deux : 1 ou 2 cœurs.
- **[choix]** Joueur derrière le mur (moins de 300 blocs) : poussé devant ; à plus de 600 px derrière, replacé devant.
  Le Horrified de Terraria ne marche qu'avec le Wall of Flesh : pas d'icône de debuff. La mort par téléportation hors des
  Enfers n'est pas faite.
- **[choix]** Pioche : 1 Abandoned Bronze Plating par coup, un coup compté toutes les 20 images.
- **[choix]** Spikecrag Staff (sentinelle ou ses pointes) : tue le visage sans butin ni Frozen Hell.
- **[technique]** Pas faits : Frozen Hell, boîte de glace du butin, nouveaux critters des statues, armes « haywire » en
  Malice/Death, graine For the Worthy ; Wall of Bronze Mask, Trophy et Lore (pas encore d'objets).
- **[choix]** Ancient Console : meuble 3×3 (pioche 300, insensible aux explosifs, Spelunker) ; la Bloody Vein tenue est
  consommée et reste dans la console (rendue si on la casse). Se pêche dans la lave du Brimstone Crag, 1 prise sur 20,
  Yharon vaincu ou apprivoisé. Pas de console dans les mondes existants (génération du monde pas faite).
- **[choix]** The WOBbler : « toolspeed 40 » contredit la cadence (use 8) : cadence 4, hache 200 %, marteau 200 ; glacier
  au clic droit (3 au plus), Frozen 5 s = Exo Freeze (gel des PNJ). Large Father : « deuxième pioche la plus rapide » →
  cadence 2, pioche 250 % ; clic droit : coup lent (30 images) qui creuse 7×7 blocs devant.
- **[technique]** `tools/selftest.py` vérifie aussi les noms de `enemies.json` et `items.json` (Metal Maw existait déjà
  comme ennemi générique : le mod ne se chargeait plus) ; les pages Metal Maw et Mechanical Leech sont maintenant cochées
  par la classe du boss et sortent de `gen_enemies.py`.

### Lot BI du 29/11 : 14 « coverings » (`Content/Items/Accessories/WikiCoverings1129.cs`)

Valeurs des infobox et effets de la prose, dans les deux modes. **[technique]** The Progression : Storm Weaver, 10 %, ajouté à la
main (`gen_loot.py` ne lit que la première `npc infobox` d'une page ; lire les suivantes a été essayé le 29/11 mais
les redirections envoyaient alors le butin de PNJ précis vers leurs pages de groupe : Supreme Catastrophe, Phantom Spirits).
Sources ajoutées depuis : Exodygen (Exo Gel), The Forbidden Lantern (Shattered Module), les six Elementals (leurs âmes) ;
lul, Calamitous Orbit (recette en modèle « Crafting recipe », hors registres), Elementary Orbit et Bloodred Alliance (pas de
recette dans les registres) n'ont pas de source. Quête Elemental, Archmage et effets sur Permafrost pas faits.

- **[choix]** Orbites : 5 essences (Sunlight, Eleum, Havoc, Ascendant Spirit, Unholy) tournent à 70 px ; traits de 11
  dégâts sans défense, toutes les 12 images (Elementary, ~55 DPS) ou 15 (Calamitous, ~44 DPS) ; Vaporfied 10 %, 1,5 s
  et 1 s (infobox, le texte de la Calamitous dit 4 s).
- **[choix]** Bloodred Alliance : Blood Demon (sans emplacement) qui frappe toutes les 10 images à 200 (Heavy Bleeding
  3 s pour « Bleeding ») ; régénération +25 % de la régénération positive ; rareté « C2 » → 0.
- **[choix]** Exo Gel : « +50 stealth » = +50 % de furtivité max ; vol infini = temps d'ailes toujours plein.
- **[technique 21/12]** Objets Expert écrits sous la ligne du sac dans l'infobox (`: • {{item|...}}|{{expert|100%}}`) : `gen_loot.py`
  ne les lit pas (ils ne sont pas des paramètres de l'infobox). Pour nos boss sans sac, le boss les ajoute lui-même : Exo Gel
  (Exodygen, Expert) et Ever Ink (Sigmund, Expert et Revengeance, la note de la page). Les autres lignes de ce genre sont des
  objets qui n'existent pas encore (Fox Drive, Fish Drive, Dignified Jelly, Intertwined Soul, Unbelievable Orb, Suspicious
  Looking Jelly Bean) ou déjà donnés (Infinity Orb de Xeroc). Règles dans `WikiLoot.Keep` (sinon retirées en Full Fandom,
  absentes de l'infobox lue). Contrôle d'auto-test dans `StaminaChecks`.
- **[choix]** Treasured Family Pendant : x1,5 accélération et décélération ; -8 % sur les dégâts finaux ; 1 coffre d'or
  souterrain sur 30, à la génération du monde.
- **[technique]** lul : esquive tout ce qui passe par Player.Hurt (la noyade n'y passe pas, comme sur la page).
- **[choix]** Shattered Module : Shattered Mechanism 1 s, pas réappliqué avant la fin ; immobilise (gel des PNJ du mod)
  sauf les boss, ralentis ; recul x1,5 sauf boss.
- **[choix]** Soul of Pathogen : PNJ de ville seulement, à moins de 50 blocs, 2 PV toutes les 20 images (soigne autant).
  Soul of Carcinogen : fumée près de la tête. Soul of Hydrogen : lave et miel touchés (± 1 bloc) → eau. Soul of Oxygen :
  3 rafales vers le curseur à chaque utilisation d'une arme d'invocation, recul 14 x résistance, pas les boss.
  Soul of Ionogen : toutes les 3 s de vol (ailes, en surface ou dans le ciel), foudre sur les ennemis de l'écran aux dégâts
  de base de l'objet tenu (Electrified 1 s), joueur indemne. Soul of Phytogen : minerai miné à moins de 25 blocs → +20 %
  aux outils de pioche 10 s.

### Lot BJ du 29/11 : 7 outils (`Content/Items/Tools/WikiTools1129.cs`)

Valeurs des infobox, effets de la prose, dans les deux modes. Romulus et Honey Cooling Cell : butin du wiki (Plaguebringer
Goliath). Sources pas encore dans le jeu : Exodygen (Gem of Exodygen), Plaguebringer Goliath « Mucormycotic » (Psy Rod) ;
Abysscent Pickaxe et The Codseeker : recettes du wiki.

- **[choix]** Gem of Exodygen : use 20 ; soin direct (pas de Potion Sickness, pas de soin rapide).
- **[choix]** Psy Rod : 16 champignons ; 2 % de la vie max, sans défense, au plus 1000 contre un boss (sinon des millions) ;
  inutilisable sous Chaos State (comme la Rod of Discord sans dégâts).
- **[choix]** Ripper Shark : puissance 59 (« relativement faible », comme la Reaver Shark) ; 1 prise sur 50 dans la couche 4
  de l'Abyss. Abysscent Pickaxe : rareté « C2 » → 0.
- **[choix]** The Codseeker : ligne qui ne casse pas (Fishing Line tenue) ; 1 lancer sur 222 la change en Wood Fishing Pole
  avec un cri (Scary Scream).
- **[choix]** Romulus : posé, il quitte l'inventaire ; eau cherchée à moins de 25 blocs ; une prise toutes les 15 s (99 au
  plus), poissons communs de surface ou des cavernes, 1 caisse en bois sur 20 ; clic gauche : on le reprend avec ses
  poissons ; clic droit : poissons seulement ; 500 dégâts de contact d'ennemis cumulés : il meurt (ses poissons tombent).
- **[choix]** Honey Cooling Cell : clic sur The Codebreaker (consommée) ; ennemis à moins de 50 blocs ; 30 abeilles au plus ;
  abeille de la peste = PlagueBeeSmall de Calamity ; perdue si la machine est cassée. **[technique]** Positions des
  machines gardées dans le monde, paquet 204 du client au serveur.

### Lot BK du 29/11 : 13 créatures et leurs appâts (`Content/NPCs/Critters/WikiCritters1129.cs`)

Stats des infobox ; IA d'une créature de Terraria reprise telle quelle (papillon, luciole, escargot, gerris, poisson rouge,
lapin, oiseau), image fixe du wiki retournée selon le sens. Butin des infobox par WikiLoot. Les deux modes.

- **[choix]** Apparitions : Crocodile Herring 0,1 dans l'eau de l'Océan après Leviathan ; Minnows Prime 0,05 dans l'eau du
  Dungeon après le Moon Lord ; Barocrab 0,005 sous l'eau de l'Océan ; Dust Mite 0,05 dans les cavernes. Les biomes
  Frozen Hell, Aether et Sky Abyss n'existent pas encore : Arctic Lacewing, Snow Fly, Scaly Foot Snail, Shimmer Skimmer,
  Aerbunny, Aerwhale, Phyg, Enchanted Jellyfish et Weaverbug n'apparaissent pas (ni les statues après The Wall of Bronze).
- **[choix]** Barocrab et Dust Mite attrapés : objets sans page (Green 2 or, White 1 cuivre). Aerbunny, Aerwhale, Phyg,
  Enchanted Jellyfish et Weaverbug ne s'attrapent pas (pas de page d'objet ; l'Aerwhale est trop grande d'après sa page).
- **[choix]** Aerwhale : dérive lentement, sans gravité. Phyg et Weaverbug : IA de l'oiseau (s'envolent quand on approche).
- **[choix]** Enchanted Jellyfish : en Death, Jellified (-10 défense, 10 s) = Broken Armor au joueur le plus proche.
- **[technique] TODO** Le butin de l'infobox du Crocodile Herring (Crocodile Scale) et du Minnows Prime (Ectoplasm,
  Phantoplasm) n'est pas encore ajouté par WikiLoot (celui du Barocrab l'est) : à chercher.
- **[technique]** Pas de filet résistant à la lave exigé pour les créatures du Frozen Hell ; pas de retour vers le Shimmer
  du Shimmer Skimmer ; pas de Crabulon de la fin « Delicious Meat ».

### Retours de test du 30/11 (lots du 29/10 au 19/11)

- **[validé]** (30/11) Shortflurry de la True Caliburn, du True Night's Stabber et de la Terra Shiv : le rayon part
  **dans la direction de l'estoc** du clone (avant : direction joueur → ennemi), **[validé]** (30/11, 2e retour) **du bout de l'épée**
  (avant : de l'ennemi touché ; bout = centre du clone + demi-diagonale du sprite de l'arme).
- **[validé]** (30/11) Bittercold Staff : pics plus dispersés. **[choix]** éventail de 36° autour du curseur (±4° de hasard,
  vitesse 85-110 %) ; le nombre de pics (2 à 5) ne change pas.
- **[validé]** (30/11) Hell Burst tenu comme un bâton, pointé vers le curseur (avant : balancé comme une épée).
- **[technique]** Fulguration Halberd, Urchin Spear, Marnite Spear : plus d'aiStyle de lance vanilla, qui tournait en plus de
  l'IA de lance de Calamity et retournait le sprite vers la droite (même correctif que la Diseased Pike le 22/10).
- **[choix]** Crystal Flare Staff : les flammes de givre sont dessinées en pleine lumière, 1,4 fois plus grandes, jamais
  plus transparentes qu'à moitié, avec une traînée de poussière de glace (avant : elles apparaissaient peu à peu et
  explosaient presque invisibles).
- Dualpoon / Triploon :
  - **[choix]** un ennemi touché fait revenir le harpon au lieu de le détruire (chaque ennemi touché une fois par harpon), le
    harpon n'est plus invisible au départ et ne disparaît qu'arrivé à la main ; les harpons partent en éventail de la
    main ;
  - **[validé]** (30/11, 2e retour) tirs **parallèles** comme dans le code d'origine (départs en éventail autour de la main, même
    direction, 40 / 30 px par image) : l'éventail de directions essayé le 30/11 était trop écarté ;
  - **[validé]** (30/11, 2e retour) **pas de chaîne**, dans les deux modes (Trivia : « no visible chains » ; la chaîne du Harpoon
    essayée en Calamity++ le 30/11 est retirée).
- **[validé]** (30/11) Plague Hive : en Calamity++, infobulle qui décrit tout l'effet (aura de 20 blocs, Plague et Plague
  Seekers, abeilles fortes, immunité à la Plague ; clé `PlusTooltip`) ; en Full Fandom, celle de la page.
- **[technique]** Devastation : les décharges restaient sur place et blessaient jusqu'à la fin de leur durée (l'IA de flèche
  vanilla plafonne `ai[0]` à 15, l'explosion attendait 18) ; compteur à part, explosion de 3 images qui touche chaque
  ennemi une fois ; un contact direct déclenche aussi l'explosion (mannequin, ennemis qu'on ne peut pas cibler).
- **[choix]** Glacial State (Arctic Arrow, Temporal Floe Sword, Mist Arrow...) : l'ennemi est **immobile** (il peut seulement
  tomber) et lâche de la poussière de glace ; le code de 2.0.1.005 (vitesse x0,9 par image) ne se voyait pas sur un
  ennemi qui marche. La page : « cannot move ». Toujours sans effet sur les boss.
- **[validé]** (30/11) Molecular Manipulator : grandir ou rapetisser change aussi la hitbox, les pieds au même endroit.
  **[technique]** échelle bornée à 0,02-25, hitbox à 2-1200 px.
- **[technique]** Icônes de debuffs au-dessus des boss, mini-boss et du Fandom Test Dummy : tous nos debuffs sont inscrits dans
  l'affichage de Calamity (`Common/Debuffs/DebuffDisplay.cs`), sauf les statuts d'éléments (sans icône depuis le 22/10).
  Abyssal Flames (Calamitas' Brew) ne s'affichait pas.
- **[validé]** (30/11) Wulfrum armor : la page décrit l'armure actuelle de Calamity, mais les pages des anciennes pièces
  (Helm, Headgear, Visage, Mask, Helmet, Leggings, Armor) gardent leur recette : **les deux armures restent** (lot AM).
- TODO : Draedon's Remote utilisé **de jour** : la page le fait appeler la **Mechanical Horde** (événement pas encore
  créé) ; pour l'instant il ne fait rien de jour. À revérifier quand l'événement existera.

### Lot du 30/11 : Stamina Meter (`Common/Stamina/`, `Content/Items/PermanentBoosters/StaminaBoosters.cs`)

Page Stamina Meter (rattachée à l'addon Catalyst par `{{fantag}}` sur les pages Rage / Adrenaline Meter : traitée comme
une page ordinaire, règle des addons). **Dans les deux modes**, en Revengeance, débloquée par le Metabolic Converter
comme la Rage et l'Adrénaline. Base 100 ; +100 Dust Bunny (sac de Deerclops), +150 Magma Booster (sac de Calamitas),
+250 Ever Ink (sac de Signus), +250 YashBrowns, +500 Stamina of the Vengeful, +502 Sunwitch = 1852 (le maximum de la
page). Cookie Bunny : pertes divisées par deux (sauf Stylist / Zoologist, qui vident tout).

- Pertes appliquées telles que la page les donne ; interprétations :
  - **[choix]** « close proximity to enemies » = un ennemi hostile à moins de 20 blocs ;
  - **[choix]** « hitting the dust cap of 1000 » = 1000 poussières actives ou plus (compté toutes les demi-secondes) ;
  - **[choix]** « Flying for more than 1 second decreases Stamina by 90 points per life » = -90 une seule fois par vie,
    après 1 s de vol aux ailes ;
  - « Underworld, Ice biome, or Space » : 1 point toutes les 80 s si l'on est dans l'un des trois (pas cumulé) ;
  - Dormant Brimseeker : 1 point par minute par Brimseeker quand il y en a plus d'un ; **[technique]** le doublement
    pour les Brimseekers « enragés » n'est pas fait (Calamity n'expose pas cet état) ;
  - TODO : « Standing still in any Arsenal Lab » (Calamity ne donne pas de zone « laboratoire » au joueur).
- **[choix, à valider]** Parler à un PNJ : la page dit « decreasing » sous le titre « Gaining Stamina ». Full Fandom :
  -5 par seconde, tel quel ; Calamity++ : +5 par seconde (le sens de la section). Page corrigée avec `{{mode}}`.
  The General (qui remplit tout) n'existe pas encore.
- **[validé]** (30/11, 2e retour) Panic Attack : au moins 9 s (infobox), puis **tant que la jauge reste à 0**, dans les
  deux modes ; elle s'arrête dès qu'on regagne de la Stamina (PNJ, The General, mort, reconnexion ; en Calamity++ aussi le
  repos et la Stamina Draught). Avant : la jauge repartait pleine au bout des 9 s ([choix] retiré). Les gains marchent
  pendant la Panic Attack, les pertes non.
- Panic Attack : frottement horizontal à 15 %, plus aucun dash (Calamity et vanilla), écran violet sombre pulsé avec des
  fissures dessinées, et **fortement déformé** (30/11, 2e retour) : **[technique]** shader de distorsion de chaleur du jeu
  (`FilterHeatDistortion`, celui du désert et de l'Underworld), **[choix]** intensité 16 au lieu de 4 ; il n'agit qu'avec
  les effets d'écran du jeu (éclairage « Color » ou « White »). Jauge : image « Stamina bar » du wiki à 1×
  (**[validé]** 30/11, 2e retour : à 2× elle était trop grande ; de la largeur de la jauge de Shortstrike, juste dessous, Y par
  défaut 9,75 % au lieu de 11,5 %, une ancienne position par défaut est remplacée), déplaçable comme les autres
  (position dans la config client).
- **Dark Statis** (remplace l'ennemi généré sans comportement) : 20 à 40 s après la 3e Panic Attack d'une vie.
  - **[choix]** Sort du sol à 25 blocs du joueur ; cercle de 12 flammes de peste (0,5 % de la vie maximale) ;
    poursuite (16 / 9 / 4 / 0,4 px par image selon la distance) ; 1,5 s à moins de 14 blocs → arrêt de 0,66 s, son,
    ruée de 0,5 s à 22 px par image qui laisse des flammes (10 / 20 dégâts, Plague 2 s) ; les ennemis touchés perdent
    5 % de leur vie maximale (au plus 5 000) ;
  - contact 0,01 % de la vie maximale (au moins 1), Plague 2 s ; explosion de mort 5 % sur 75 blocs de large ;
  - **[technique]** « damageable as long as the player's cursor is on him » : chaque joueur ne le touche que son propre
    curseur dessus ; sinon il détruit les projectiles ennemis qui le touchent ;
  - vie : 2 000 / 20 000 / 200 000 (après le Moon Lord) / 2 000 000 (**[choix]** Épilogue = Supreme Calamitas et Exo
    Mechs vaincus), doublée en Expert ; Plague Keeper avant le Wall of Flesh.
- **Calamity++** (`Balance/stamina.json`, demandé le 30/11, 2e retour : « embêtant pour le joueur ») :
  - **[validé]** pertes divisées par 1,5 (cumulé avec le Cookie Bunny : ÷3) ; **[validé 03/12]** pas sur les pertes déjà
    réduites ci-dessous (vol, Stylist et Zoologist, poussières) ;
  - **[validé]** pertes « absurdes » réduites ; **[choix]** valeurs : vol de plus d'1 s = -20 une fois par vie (au lieu de
    -90) ; Stylist et Zoologist = -3 par seconde de discussion (au lieu de tout vider) ; plafond de poussières = -1 toutes
    les 5 s (au lieu de 0,5 s) ;
  - **[validé]** récupération au repos, sans ennemi à moins de 20 blocs ni boss ; **[choix]** +2 par seconde, +5 assis,
    couché dans un lit ou sous l'effet d'un feu de camp ;
  - **[validé]** idée d'une potion qui rend de la Stamina contre un debuff ; **[choix]** **Stamina Draught** (objet
    inventé, sans page, fabricable seulement en Calamity++) : rend la moitié de la Stamina maximale, puis Stamina
    Sickness 60 s (pas d'autre gorgée) ; recette Bottled Water + Feather + Blinkroot sur une bouteille posée (« The
    feather falls... ») ; sprite provisoire de la Featherfall Potion (`docs/SPRITES.md`).
- **Sunwitch** : Rage +3,1 s, dégâts de l'Adrénaline +46 %, réduction des dégâts +15,1 %.
- **Chaotic Grapes** : 8e emplacement de covering (ModAccessorySlot), une fois par personnage ; tombe d'Umbrus (pas encore
  fait, le butin s'appliquera quand il existera).
- **Ashes of the Sunken Sea** : **[choix]** lâchées 1 fois sur 50 par les ennemis du Sunken Sea de Calamity (hors
  bestioles) en Hardmode ; Sunken Withdrawal **1 heure** (infobox ; le texte dit 2 heures) ; en reprendre retire le
  manque. **[technique]** Le flou d'écran n'est pas fait.
- Pas fait : Demon Trophy (les « Future bosses » n'existent pas), Coco's Feather (pas de page).
- **[technique] Debug Stamina Disabler** (04/12, demande de l'utilisateur, `Content/Items/Debug/`) : accessoire de debug
  hors wiki, sans source en jeu (`/wikigive Debug Stamina Disabler`). Équipé, la Stamina est coupée dans tous les modes :
  jauge cachée et pleine, aucune perte, Panic Attack retirée, Dark Statis annulé. Sprite du Stopwatch de Terraria.

### Lot du 30/11, 2e retour : armes (`Content/Items/Weapons/Lot1130/`, Redtide Spear dans `Content/Legacy/`)

Valeurs des infobox ; les deux modes. Sources absentes (TODO avec elles) : Goozma, le Snowman, Pandora, le Wulfrum
Megamechwyrm, Umbrus, XB-10 Nortazzo. Pages `{{historical content}}` laissées de côté (règle du 29/10) : Aeries, Ancient
Crusher, Conclave Crossfire, Crimsaber, Demonic Pitchfork, Heart Rapier, Skullmasher.

- **Armes de Goozma** (Gel Wand, Pearl Gloves, Red Umbrella, Slime Gun EX) : dégâts et comportement « Post-SCal » dès
  que Supreme Calamitas est vaincue (infobulle propre à l'étape : clés `PreSCal` / `PostSCal`). Tiny Planet : ne change pas.
  - **[choix]** Gel Wand : « quadrupled in size » = 2 fois plus large (4 fois la surface) ; petits parasites libérés à la
    moitié des dégâts ; textures vanilla (Volatile Gelatin, bulle) faute de sprite.
  - **[choix]** Pearl Gloves : les paires frappent toutes les 14 images pendant 6 s ; l'étourdissement arrête l'IA de
    l'ennemi (5 s, 2 s pour un boss) ; le claquement ne coûte pas de mana.
  - **[choix]** Red Umbrella : « maximum range » = début du retour de la lance ; gouttes faites de poussière de sang (pas de
    sprite) qui tombent de 14 à 20 blocs au-dessus de l'ennemi ; ouverture : cône de 50°.
  - **[choix]** Slime Gun EX : boule collée = 20 % des dégâts toutes les 20 images pendant 10 s ; explosion de 80 px de
    rayon ; texture de la Unstable Ebonian Glob de Calamity.
  - **[choix]** Tiny Planet : orbite de 20 s ; petites planètes (frappe furtive) à 0,6 de taille, orbite en sens inverse.
- **[choix]** Mambel-Jambo : file 20 images avant de chercher (600 px) ; pièces dessinées avec les objets vanilla (Iron
  Broadsword, Sickle, Cobalt Sword pour la « Cobalt Dagger », Gold Pickaxe) ; frappe furtive : les 4 pièces (la page dit
  « all 5 pieces » mais n'en décrit que 4). **[technique]** « Bleeding » : le debuff vanilla, qui ne fait que saigner
  visuellement un ennemi.
- Midas' Handshake : dégâts de la pièce x3, critique 78 %, 3 images, imprécision ±9°, 95 % de chances de ne pas consommer
  la pièce, Midas 10 s, pas de modificateur. Rareté de l'infobox (15).
- **[choix]** Hailstorm : petite boule (20, arc léger), moyenne (15, plus lourde), grosse (10, roule au sol à 7 px par image
  au moins, 10 ennemis, 6 s au plus) ; Frostburn 2 s (non écrit, logique de la neige : **[choix]**).
- **[choix]** Electrical Discharge : boule qui revient après 30 images (720 px) ou 4 ennemis ; explosion de sang de 100 px ;
  chaîne du Harpoon ; Cosmic Freeze de Calamity (5 s).
- **[choix]** Noxcalibur : rocher (gravité 0,35, rebond 50 %) ; plongée à 18 px par image ; rebond -16 avec l'explosion
  (300 px, 100 000 x bonus de dégâts de mêlée), -11 sans ; un ennemi fait rebondir sans exploser.
- **[choix]** Exo Dragonblade : entailles de 160° puis 220° (plus grande), estoc qui allonge la lame ; 24 images par coup ;
  combo remis à zéro après 1,5 s ; ruée de 14 images à 22 px ; explosion de 200 px.
- **Redtide Spear** (portée de 2.0.1.005, procédure du CLAUDE.md) : valeurs du wiki (33 dégâts, 40 argent) ; **[choix]**
  recette de 2.0.1.005 (4 Sea Remains à l'enclume), le registre du wiki n'en ayant pas ; **[technique]** la chute qui
  blesse (« up to 50 bonus damage ») passe par les dégâts d'atterrissage de l'élément Wind (25, x1 à x2 selon la chute)
  : l'outil de Calamity (`FallingNPC`) n'existe plus. Sprite de l'objet : celui du wiki.

### Lot du 30/11 (3) : coverings (`Content/Items/Accessories/Lot1130/`)

Pages d'addons traitées comme les autres ; les deux modes ; valeurs des infobox.

- **[choix]** Slimy Wisdom Tooth : dents chercheuses (500 px) en éventail de 30° ; Infectious Breaks = pertes de vie x2
  et +15 % de dégâts subis (icône vanilla de Rabies, pas d'image sur le wiki) ; Exo Annihilate (« Your existence is
  quickly fading », sans chiffre) = -100 PV/s.
- Yharim's Curse : dégâts subis x1,9, dégâts infligés x1,2.
- **[technique]** La Phantomic Artifact de Calamity s'appelle **Phantomic Soul Artifact** (page du wiki, sans redirection
  détectée ; `tools/glossary.json` → `renames`, les deux modes) : sa recette du wiki manquait à la Calamitous Soul
  Artifact.
- Calamitous Soul Artifact : **[choix]** bonus de proximité linéaire, de x1 à 40 blocs à x7 au contact (« cap of 700% ») ;
  Brimstone Heart (sprite du wiki) : 6666 dégâts au plus, 80 px de rayon ; **[technique]** la suppression des effets
  négatifs des autres coverings n'est pas faite.
- Catarachedrae : clic gauche n'importe où (en plus de l'arme tenue) ; **[technique]** « grants defense equal to the
  defense lost » : somme des secondes d'Hemophilia des 3 premiers ennemis marqués. Lâchée à 1 % par n'importe quel
  ennemi tué pendant une Blood Moon en Revengeance après le Hive Mind ou les Perforators (**[choix]** « Blood Moon
  enemy » lu ainsi) ; Shimmer → Drained Catarachedrae. TODO : pêche (« legendary catch »), Sanguine Shimmer.
- Drained Catarachedrae : 12 dégâts x le meilleur bonus de classe, un clic toutes les 2 images au plus (30 par seconde).
- Sanguined Catarachedrae : saignement compté à part (pas un debuff), 6 dégâts par seconde et par cumul (5 au plus) ;
  explosion de 64 px ; vraie mêlée = arme tenue qui frappe elle-même.
- Élémentales (Eternal Pillow, Nameless Rat, Silver Heart) : sbires sans emplacement tant que le covering est porté,
  sprites du wiki réduits. **[choix]** Xun'Bakyr : aura de 20 blocs (-5 défense, celle de la Catarachedrae), orbe de 5 PV
  toutes les 3 s ; Ash : ruée toutes les 2 s (100 dégâts x bonus d'invocation, étourdit 0,5 s), dash du Tabi avec 1 s
  d'invincibilité à son départ ; Eleanor : bonus de 20 s tirés parmi ceux qui ne sont pas actifs. Sources : Silver
  Heart 1 sur 1000 en ramassant une âme ou une essence de Calamity (**[technique]** celles lâchées par un joueur ne sont
  pas distinguées) ; Nameless Rat 1 sur 1000 par coup sur un ennemi à IA de fighter après Golem (**[choix]**, la page ne
  donne pas de chance) ; Eternal Pillow : pêche dans la Sulphurous Sea après Providence (fait le 22/12, `WikiSources.cs`).
- Quantum Flahium Transcendental Device : Chaos Stone de Calamity (Mana Burn) ; **[choix]** régénération de mana +1 par
  pour-cent de vie manquant ; Flahmes 3 s sur les coups magiques (debuff de l'infobox).
- Thrower's Gauntlet : **[technique]** yoyos du Yoyo Bag (2 yoyos, contrepoids, Yoyo String) au lieu de 3 yoyos, 5
  contrepoids et une portée x4 ; immunité à la lave de 7 s (comme le Lava Charm).

### Lot du 30/11 (4) : outils (`Content/Items/Tools/Lot1130/`)

- **[technique]** `WikiRecipes.ResolveItem` ne marche qu'à partir de `PostAddRecipes` (table des noms) : l'appeler plus tôt
  (`PostSetupContent`, `ModifyItemLoot`, `ModifyNPCLoot`) faisait planter le chargement et bloquait le serveur de
  l'auto-test (30/11). Il renvoie maintenant -1 trop tôt ; pour le butin, utiliser le nom interne
  (`ModContent.TryFind<ModItem>("CalamityFandom", "EssenceOfBabil", ...)`). Les formes Exhume s'ajoutent en
  `PostSetupRecipes`.

- **Exhume** (page Enchantment) : les formes manquantes sont ajoutées à la liste de Calamity (Brimstone Locus) quand les
  deux objets existent : Rod of Discord → **Rod of Harmony**, Reassembled Electronics → Broken Modem, Yharim's Gift →
  Yharim's Curse (Exo Box → Flame Cube attend la Flame Cube). Les deux modes.
- Rod of Harmony : après la Boss Rush, Chaos State 15 s ; **[choix]** pendant ce Chaos State : -30 % de dégâts, gravité
  x1,6 ; un effet au hasard une fois sur cinq parmi les 15 de la page. **[technique]** The Devourer of Gods arrive en
  combat normal (pas directement sa phase 2) ; « Distorted » = le debuff vanilla de ce nom (Vortex) ; dans l'Abysse, la
  mort sans l'image ni la musique de la Trivia. **[choix]** Changement de difficulté : seulement en Expert/Master, hors
  boss, entre Expert seul, Revengeance et Death (message dans le chat) ; météore : 260 dégâts (le jeu double en Expert) ;
  rafale : 15 balles de mousquet de 30 dégâts ; solutions : 12 jets au hasard.
- Umbren Sprayer : brume de 40 blocs ; tout PNJ touché disparaît sans butin (vers entiers compris), même les PNJ de ville.
- Aurikia-5220 : **[technique]** informations du Shellphone dans l'inventaire, effets de l'Asgardian Aegis en favori ;
  menu de téléportation, téléphone et limite d'un exemplaire faits le 22/12 (section Archivist).
- Pas faits : Skyline Attractor (gros bouchon qui stocke 90 prises : à faire avec un vrai système de pêche), Tormented Mind
  of Malice, Armageddon, Daylight, Moonlight, Deathwish, Defiled Feather, Iron Heart, Charger Test Item (pages
  « historical »), Onyx Overlord's Gunsaw, Q.C.S.T.T., Spawn blockers (pas de fichier de page).

### Lot du 30/11 (5) : familiers et poissons-sacs (`Content/Items/Pets/Lot1130/`)

- Familiers (base `WikiPet`, sprites du wiki) : Celestial Clump (créature astrale à pied), Cute Scales (Essewwywm volant),
  Disgusting Seawater (Microbial Cluster : familier de lumière **sans image**, poussière verte, comme la Trivia),
  Suspicious Looking Chicken Nugget (Nugget volant), Violet Heart of Calamity (Belling volant, fonce vers le joueur au-delà
  de 25 blocs). **[technique]** L'Essewwywm est un familier volant d'une seule image (pas un ver à segments).
- Poissons-sacs (base `WikiFishBag`) : **[choix]** 8 % des prises communes ou peu communes en Hardmode, comme les pages
  (Babilfish : Jungle ; Contusion Fish : Désert et Donjon ; Shattered Carp : Sunken Sea, en attendant The Forbidden
  Lantern ; Robo Puffer : Océan, la page ne donne pas de chance). Robo Puffer : un des trois objets d'invocation des boss
  mécaniques (pas l'Ocram's Razor du seed « Get fixed boi »).

### Lot du 30/11 (6) : Ionogen (`Content/NPCs/Ionogen/`)

Boss inventé de la route élémentaire (Sulphurous Sea, Hardmode) ; les deux modes ; vie, dégâts et défense de l'infobox
(`{{dv}}`), butin par WikiLoot (Essence of Sunlight, Soul of Ionogen ; masque et trophée sans page ni objet : TODO).

- **[choix]** Invocation : la page veut une pêche « sans appât » (impossible dans Terraria) pendant un orage, « after the
  Angler has been fed to the Trasher » : une prise sur dix dans la Sulphurous Sea pendant un orage en Hardmode fait sortir
  Ionogen ; la condition du Trasher n'est pas faite.
- **[choix]** Capacité : fenêtre de 2 s (1,33 s en Expert, page) ; dégâts reçus dans la fenêtre ≥ 1,5 % de la vie max →
  20 % de réduction, ≥ 3 % → 40 %, ≥ 8 % → 100 % : il tombe mort (avec son butin). Le niveau vaut pour la fenêtre suivante.
- **[choix, à valider]** « Electrifies and instantly kills any players or NPCs in contact with water for the entire
  fight » : appliqué tel quel dans les deux modes (joueurs à moins de 250 blocs, Electrified 20 s ; PNJ non-boss tués).
- **[choix]** Attaques : 4 batteries en orbite tirées une à une (une revient toutes les 2 s) ; éclair au sol annoncé 1 s
  avant, toutes les 2 s (0,75 s à 40 %) ; à 20 % : gerbe de 12 gouttes d'acide (Irradiated 3 s) et 3 arcs au hasard ; à
  40 % : ruée qui tourne mal (14 px par image), impulsion qui attire toutes les 2,5 s ; Death : téléportation toutes les
  10 s. Dégâts des éclairs : Expert 300, Revengeance 500, Death 6666 (page), normal 200 (pas de valeur sur la page).
  Pas fait : le bouclier qui fonce en Revengeance sous 25 %.
- **[choix, à valider]** Taming (absent de la page) : le mener dans le Désert (air sec), 3 s en Full Fandom, 20 s en
  Calamity++ (`Balance/taming.json`), comme Pyrogen.
- Sprite du wiki ; batteries : sprite de la Charged Wulfrum Battery ; icône de carte : le sprite réduit.

### Lot du 30/11 (7) : ennemis à variantes (`Content/NPCs/Lot1130/`)

Pages à plusieurs infobox (que `gen_enemies.py` / `gen_loot.py` ne lisent qu'à moitié) : classes écrites à la main, butin
des infobox des variantes ajouté dans les classes ; les deux modes.

- **[choix]** Cryocore (petit et grand) : Hardmode, neige (surface 8 %, cavernes 5 % des apparitions) ; accélère vers le
  joueur sans freiner (9 px par image au plus).
- Gilded / Glistening Spirit : après Polterghast, 0,25 % (1 % en Expert) par ennemi tué dans le Donjon, 10 % de
  Glistening ; fuient, disparaissent à 110 blocs ; **[choix]** argent : le milieu des fourchettes de l'infobox.
- **[choix]** Aquatic Parasite : 30 % des apparitions dans l'eau de la Sulphurous Sea ; saut de 14 px par image quand le
  joueur est hors de l'eau au-dessus (une fois toutes les 1,5 s).
- **[choix]** Lava Squid : « près de la Scoria Ore » simplifié en « eau de l'Abysse, Hardmode » (8 %) ; boule de feu
  vanilla toutes les 1,5 s sur un joueur en vue (40 dégâts, 60 en Expert, pas de valeur sur la page).

### Lot du 30/11 (8) : armures (`Content/Items/Armor/Lot1130/`)

Valeurs des infobox des pièces ; recettes du wiki ; les deux modes. **[technique]** Rendu porté provisoire repris de
Calamity (comme le lot AN, à lister dans `docs/SPRITES.md`) : Corpulent = Bloodflare, Banana Clown = Prismatic, Grarble =
Marnite Architect, Entropic = Demonshade, Animatronic = Lunic Corps, Abyssal = Fathom Swarmer, Hadopelagic = Omega Blue.
Bottes (Corpulent Shoes, Banana Clown Boots) : accessoires, l'ensemble les demande en plus des trois pièces.

- Corpulent : Burning Blood 10 s sur toutes les attaques ; **[technique]** pas de plafond de vitesse de mêlée à retirer
  dans Calamity 2.2.2.
- Banana Clown : **[choix]** « fruits » = les 19 fruits vanilla ; effet compté à la fin de l'animation de l'objet mangé.
- Grarble : **[choix]** +1 défense par seconde de coups à distance enchaînés (pause de plus de 1,5 s : retour à 0), 10 au plus.
- Entropic : Umbric Fumes (page « Umbrus Fumes ») 3 s ; **[technique]** mana : -40 % de coût par pièce au lieu d'une chance.
  Umbrus n'existe pas encore (TODO : sa chute de 50 %).
- Animatronic : **[choix]** dash du Tabi à discrétion pleine (0,5 s d'invincibilité, **[technique]** sans traverser les
  murs) ; Confused 3 s à 15 blocs en sortant de la discrétion ; pluie : dehors, sans mur de fond ; 10 % par pièce sur
  l'Evil Animatronic ; Springlocked : -30 PV/s jusqu'à 1 PV, 60 s.
- Abyssal / Hadopelagic : souffle via le Depth Charm de Calamity, Anechoic Plating pour le corps Hadopelagic ;
  **[technique]** saignement des couches et dégâts sans souffle non changés (effets internes de Calamity) ; plaques
  Hadopelagic : 15 %, 12 %, 9 % selon l'usure, 3 min pour revenir.
- Pas faits : Prototype Armor, Seashatter Armor (lanterne), Reaver Helmet / Mask (pages « historical »). Cyber Armor et
  Winter Soldier armor : faites le 03/12 (sections plus bas).

### Lot du 30/11 (9) : Oxygen (`Content/NPCs/Oxygen/`)

Boss inventé de la route élémentaire (Espace, Hardmode) ; les deux modes ; valeurs de l'infobox, butin par WikiLoot
(Essence of Babil, Soul of Oxygen ; masque et trophée sans objet : TODO).

- **[choix]** Invocation : n'importe quel Lab Seeking Mechanism de Calamity utilisé dans l'Espace en Hardmode avec un vent
  d'au moins 40 % (« Windy Day »).
- **[choix]** Phases par tranches de 20 % de vie ; satellites dessinés avec la Probe vanilla (pas de sprite), un lancé
  toutes les 2 s ; vent froid : 5 lignes de brume qui traversent l'écran toutes les 2,3 s (Chilled 20 s) ; 3 blocs de
  glace toutes les 1,8 s ; phase 2 : 2 Diviner Valkyries (ennemis générés), une fois sur trois une Aether Valkyrie et
  2 Sunskaters ; phase 3 : téléportation toutes les 2,5 s et 3 illusions (absorbent les projectiles, sans dégâts) ; phase
  4 : les trois motifs tour à tour (10 s chacun) ; **[technique]** la distorsion du son n'est pas faite ; phase 5 :
  souffle qui repousse. Hors de l'Espace : deux fois plus rapide. Revengeance : à plus de 60 blocs, le souffle baisse et
  le joueur perd 20 PV toutes les 1/3 s sans souffle. Death : téléportation toutes les 10 s.
- **[choix, à valider]** Taming (absent de la page) : le mener dans la forêt en surface (« air frais », alors qu'il est
  furieux hors de l'Espace), 3 s en Full Fandom, 20 s en Calamity++.

### Lot du 30/11 (10) : Pathogen (`Content/NPCs/Pathogen/`)

Boss inventé de la route élémentaire (Blood Moon, Hardmode) ; les deux modes ; valeurs de l'infobox, butin par WikiLoot.

- Invocation : deux PNJ de ville morts pendant la même Blood Moon, en Hardmode (le compte repart à zéro avec la Blood Moon).
- **[choix]** « hides from the player behind blocks » : un nouveau point toutes les 5 s à environ 25 blocs du joueur, dans
  la roche si l'un des 20 essais tombe dedans ; il y est à moitié transparent. Il part au lever du jour.
- **[choix]** Possession : 2 PNJ de ville (3 en Expert), pas le Wizard ni l'Archmage ; ils lancent un caillot de sang
  toutes les 1,5 s ; après 40 s ils meurent et deviennent des Red Blood Cells. **[technique]** La poussière de sang des
  possédés ne se voit qu'en solo (état non synchronisé).
- **[choix]** Cellules (pas de sprite : bulle vanilla teintée) : Red Blood Cell 500 PV, tourne autour du joueur, caillot
  toutes les 2 s ; White Blood Cell 400 PV, fonce comme un Cryocore (dégâts de l'infobox) ; Platelet 100 PV, soigne Pathogen
  de 2 % de sa vie si elle l'atteint.
- **[choix, à valider]** Taming (absent de la page) : rester à moins de 15 blocs de la Nurse (« vaccin »), 3 s en Full
  Fandom, 20 s en Calamity++.
- Death : téléportation une fois sur deux au changement de cachette.

### Lot du 30/11 (11) : Carcinogen (`Content/NPCs/Carcinogen/`)

Boss inventé de la route élémentaire (Cavernes, Hardmode) ; les deux modes ; valeurs de l'infobox, butin par WikiLoot.

- Invocation : casser un mur de maison souterraine (Planked Wall ou Wood Wall) dans les Cavernes en Hardmode, 10 % par mur ;
  **[choix]** 20 % avec l'armure en plomb complète (« chances are improved »).
- Joueur à moins de 250 blocs : Blackout, plus de vol (ailes et bottes), **[technique]** « UseTime +2 » appliqué comme une
  vitesse d'utilisation réduite d'autant.
- **[choix]** Phases par tiers de vie ; le cœur se cache à 20-35 blocs (dans la roche si possible), souffle une fumée
  (sans dégâts ; Cursed 2 s en Expert) toutes les 0,8 s et lance 3 cigarettes (On Fire! 3 s) toutes les 1,7 s ; touché, il
  s'enfonce 2 s plus tard (une fois sur deux en Death) ; phase 2 : 2 Possessed Armors / Wraiths / Ghosts toutes les 6 s ;
  phase 3 : voile gris qui ondule (**[technique]** pas de vrai shader) et compte à rebours de 2 minutes, puis mort du joueur.
- **[choix, à valider]** Taming (absent de la page) : rester dans l'eau avec Carcinogen à moins de 30 blocs (« éteindre les
  cigarettes »), 3 s en Full Fandom, 20 s en Calamity++.

### Lot du 30/11 (12) : Phytogen (`Content/NPCs/Phytogen/`)

Boss inventé de la route élémentaire (Jungle souterraine, Hardmode) ; les deux modes ; valeurs de l'infobox, butin par
WikiLoot. La page décrit 4 phases (l'introduction en annonce 5) : 4 phases, par quarts de vie.

- Invocation : **[choix]** chaque coup de hache sur un arbre de la Jungle (sous la surface), 2 % ; apparition naturelle avec
  3 ennemis de la peste de Calamity à l'écran dans la Jungle (une chance sur 6 toutes les 5 s). Neutre tant qu'on ne le
  touche pas : il dévore les ennemis de la peste au contact.
- **[choix]** Phase 1 : 4 racines (liane vanilla) accrochées au premier bloc dans 4 directions, même vie que le boss, qu'on
  frappe à sa place ; elles lâchent une à une entre 95 % et 75 % ; pétales et brume : apparitions de la Jungle x3,3, 2 fois
  plus d'ennemis ; sève (bulle teintée : Oozed 5 s, Poisoned 5 s) toutes les 1,8 s.
- **[choix]** Phase 2 : poursuite, bouclier de 1/6 de sa vie qui prend les dégâts (un coup sur douze fait venir un Derpling
  ou une Jungle Bat) ; frapper sans bouclier : sève une fois sur quatre. Phase 3 : creuse comme un Giant Worm, le bouclier
  plus fin prend les dégâts en double. Phase 4 : arène de 30 blocs (sortir : repoussé, dégâts du bouclier), enterré il se
  soigne de 0,4 % de sa vie par seconde, abeilles toutes les 0,8 s ; repasse en phase 3 s'il remonte au-dessus de 25 %.
- Furieux (deux fois plus rapide) à la surface ; toutes les 20 s à la surface, 0,1 % : Yharon l'avale (message, sans
  butin). Expert : Venom et Armor Crunch ; Death : téléportation toutes les 10 s.
- **[choix, à valider]** Taming (absent de la page) : le laisser dévorer 10 ennemis de la peste (20 en Calamity++) sans le
  toucher.

### Lot du 30/11 (13) : Hydrogen (`Content/NPCs/Hydrogen/`)

Boss inventé de la route élémentaire (Sunken Sea, Hardmode) ; les deux modes ; valeurs de l'infobox, butin par WikiLoot
(Sea Prism, Soul of Hydrogen ; Surf Clam, masque et trophée sans objet).

- **[choix]** Invocation : une minute cumulée à attaquer (arme tenue en usage) dans le Sunken Sea en Hardmode (la page
  ajoute des réserves de gaz percées par les tirs et un délai d'un jour : non faits).
- **[choix]** Bombes toutes les 1,2 s (bombe, bombe rouillée, obus au hasard ; une bombe rouillée ou un obus sur deux est
  un raté qui coule) ; explosion de 3 à 6 blocs de rayon qui **casse les blocs** (page : « destroy tiles easily ») ; il
  vise un PNJ des environs (pas du Sunken Sea) 3 s toutes les 10 s ; phase 2 sous 50 % : bulles qui remontent (16 à
  l'annonce, 4 par explosion) ; Expert : une Clam toutes les 8 s ; Death : téléportation toutes les 10 s.
- Phase 3 : à 0 PV il ne meurt pas tout de suite : 3 s de clignotement rouge, puis 9999 dégâts aux joueurs et PNJ à moins
  de 1000 blocs, puis il meurt (butin). **[technique]** « destroying the Sunken Sea » : les blocs ne sont pas détruits (le
  biome entier).
- **[choix, à valider]** Taming (absent de la page) : rester dans l'eau du Sunken Sea à moins de 30 blocs de lui (« H2O »),
  3 s en Full Fandom, 20 s en Calamity++.

### Lot du 30/11 (14) : événement Genesis (`Common/Events/GenesisEvent.cs`)

Page « Genesis (event) » et section « Elemental ending » de la page Endings ; les deux modes.

- Vendre à l'Archmage les âmes de Carcinogen, Ionogen, Hydrogen, Phytogen, Pathogen et Oxygen (gardé par monde) lance
  l'événement : message, puis les six boss l'un après l'autre (ordre de la page), 5 s après la mort du précédent, sur le
  joueur le plus proche du point d'apparition ; un boss qui part (tous les joueurs morts, jour pour Pathogen) revient 10 s
  plus tard. Après Oxygen : message de l'Elemental Ending (gardé par monde).
- **[choix]** Origen (7e boss de la page) n'a pas de page : non fait, l'événement s'arrête à Oxygen. La page Endings
  demande aussi les âmes de Cryogen, Pyrogen et Dihydrogen Monoxide : la page de l'événement, plus précise, n'en demande que
  six (choix de la page de l'événement). Supreme Cryogen (boss final optionnel) : pas encore fait.

### Lot du 30/11 (15) : Dihydrogen Monoxide (`Content/NPCs/Hydrogen/`)

Page manifestement parodique, appliquée comme les autres (le wiki est la spécification) ; sous-classe d'Hydrogen.

- Valeurs de l'infobox (vie, contact, bombes, obus, défense 48, DR 40 %, une pièce de cuivre) ; 10 fois plus de bulles ;
  épargne l'Angler ; explosion finale de 19 998 sur 2000 blocs ; clignote rouge et bleu ; Death : téléportation toutes
  les 1,5 s. **[choix]** Invocation : cinq minutes cumulées à attaquer dans le Sunken Sea, une fois Hydrogen vaincu (« More
  Sunkener Sea » n'existe pas). Butin : objets sans page, rien n'est donné.
- **[choix, à valider]** Taming : comme Hydrogen (dans l'eau du Sunken Sea près de lui).

### Lot du 30/11 (16) : Cumulomenace (`Content/NPCs/Cumulomenace/`)

Boss du wiki (page dédiée à The ExiIed FeIIow, pas d'addon) ; les deux modes ; valeurs de l'infobox, sprites du wiki (trois
apparences, balles, orbe, marque de foudre, nuages de pluie), butin par WikiLoot (Aerialite Ore ; les armes, le masque et le
trophée n'ont pas de page). Invocation : Puffy Abomination (recette du wiki) à l'altitude des îles flottantes, en Hardmode.

- Attaques A à G selon la page, avec les variantes Expert / Revengeance / Death décrites ; **[choix]** durées : A une
  téléportation toutes les 2/3 s ; B annonce 1 s, ruée de 24 px par image ; C 3 s de volée (une balle toutes les 5 images) ;
  D cycles de 1 s (0,9 s en phase 2+) ; E 2 s, un nuage toutes les 1/3 s ; F 5 s, un tir toutes les 1,5 s ; G 11 marques
  écartées de 70 px. Malice et « For the worthy » : non faits (pas de Malice dans Calamity 2.2.2, seed non géré).
- Phase 2 (66 %) : pluie ; phase 3 (33 %) : orage (pluie forte, vent à 80 %), la foudre bleue remplace les balles (sauf la
  volée C). **[technique]** Foudre bleue : poussière électrique (pas le projectile du Shockstorm Shuttle) ; jets d'eau des
  nuages : Water Bolt vanilla ; gouttes : pluie du Nimbus Rod.
- Désespoir à 0 PV : 3 s d'absorption de balles, 3 s de flot de foudre, 4 s de marques au hasard, puis mort.
- Taming (page) : pendant une ruée (B ou D), traverser au moins 12 blocs de nuage (Cloud, Rain Cloud, Snow Cloud) compte
  une fois ; 10 fois, pas en phase 3. Les deux modes.

### Lot du 30/11 (17) : Yharim Worm (`Content/NPCs/YharimWorm/`)

Boss secret après le Moon Lord ; les deux modes ; vie et dégâts de l'infobox (Death = Revengeance, pas de 4e valeur),
argent de l'infobox (90 platine...).

- Invocation : clic droit sur la Codebreaker ou l'Altar of the Accursed en tenant un Worm (consommé), après le Moon Lord.
- **[choix]** 100 segments (sprite du wiki, même image pour tous, queue assombrie) ; tête : 17 px par image (26 sous 50 %),
  virage 0,04 (0,07) ; épée vers le joueur toutes les 70 images (45) ; après 5 s, un segment sur cinq tire une petite boule de
  feu du Lunatic Cultist (On Fire! 3 s) en vague toutes les 4 s ; queue : une épée au hasard toutes les 50 images.
- Taming (page) : « Give the Yharim Worm a True Tyrant's Ultisword » (la Defiled Greatsword renommée) : l'épée jetée au sol que
  la tête touche est avalée et le ver est apprivoisé.
- TODO : « the ability to fight Godseeker, Yharim » (le boss n'existe pas encore).

- (30/11) **Polyphemalus** : la page Taming le cite (« Perform 70 laps around polyphemalus ») ; le concours de regards
  proposé le 20/11 est remplacé par 70 tours, même règle que l'Eye of Cthulhu (code commun `TamingMethods.Laps`).

### Lot du 30/11 (18) : The Derellect (`Content/NPCs/Derellect/`)

Page d'addon (Community Remix) traitée comme les autres ; écrit d'après la page seule. Les deux modes ; valeurs de
l'infobox ; butin par WikiLoot (Soul of Plight, Hallowed Bar ; Neuralink, Lobotomy, masque, trophée sans page).

- Invocation : utiliser un Mechanical Worm avec une Bloody Vein (le familier de Calamity) équipée ou dans l'inventaire (le Worm
  est consommé, pas de Destroyer).
- **[choix]** Signal Drones : 10 (12 en Revengeance ; « 0 » en Expert lu comme une coquille), 1500 PV (2200 / 2700 / 3000),
  dégâts des étincelles ; tant qu'il en reste, chaque drone soigne le boss de 0,05 % de sa vie par seconde.
- **[choix]** Attaques des drones (phases 1-2) : rangées autour du joueur reliées par une impulsion (Electrified) puis ruée
  du boss ; le drone de tête tire 2 lasers, les autres derrière (le ricochet sur les drones n'est pas fait) ; salves
  depuis le bas de l'écran (2 / 3 / 4 fois) ; ligne qui tourne puis fonce ; Revengeance : deux anneaux et lasers vers
  l'intérieur. Phase 2 : lasers +25 %, un drone à 0 PV devient invincible, fonce et explose au contact ou sur un bloc.
- Phase 3 : 16 étincelles qui restent 10 s au sol (20 s en Revengeance), Signal Beam vertical 2 s avec lasers latéraux,
  vague de 15 lasers qui descend avec un trou de deux colonnes. Expert : téléportation toutes les 8 s ; Revengeance :
  furieux sous 25 %. **[technique]** La phase des prises de Death Mode n'est pas faite.
- Taming (page) : 100 coups avec une clé à molette (Red, Blue, Green, Yellow, Multicolor Wrench) dont l'arc touche le boss
  (un par coup) ; les clés ne blessent pas, donc pas d'échec du Taming.

### Lot du 30/11 (19) : pistolets de Tales of the Aquatic, The General (`Content/Items/Weapons/Lot1130/AquaticPistols.cs`, `GeneralWeapons.cs`, `Content/NPCs/TheGeneral/`)

Pages d'addon traitées comme les autres ; les deux modes ; valeurs des infobox, recettes par WikiRecipes.

- Shattered / Aquarel / Abysscent / Lacescent Pistol : avec des Musket Balls, balle qui éclate après 8 / 9 / 12 / 5 blocs
  en 6 / 8 / 4 / 3 à 5 morceaux à 25 % des dégâts (pierre de skylac à 150 %) ; ni la balle ni les morceaux ne traversent ;
  les autres munitions tirent normalement. Requin faucheur et ses dents : cherchent les ennemis.
- **[choix]** La balle n'éclate qu'à la distance prévue (si elle touche avant, elle disparaît) ; éventail de 12° ; sprites
  des projectiles : balle vanilla teintée, Baby Reaper Shark et Reaper Tooth réduits (pas d'image ReaperShullet sur le
  wiki), Skylac Stone. Lacescent Pistol : rareté « C1 » inventée → 0 (règle des stats).
- **[choix]** Blobfish Plushie : pêché dans la Sulphurous Sea (5 % des prises hors caisses) ; frappe furtive : 6 cotons à
  25 % des dégâts, 4 s. Incandescent Nox : 5 braises à 30 %, 3 s ; Olistene (qui le lâche) n'existe pas encore.
- **[choix]** Snowgrave : utilisation de 30 images (le « use = 1480 » bloquerait le joueur 25 s) ; sceau posé sur le sol
  sous le curseur ; fontaine de 8 × 75 blocs, un coup toutes les 10 images, mort instantanée des ennemis qui ne sont ni
  boss ni segments de boss ; la minute d'attente commence quand la fontaine s'éteint.
- **[choix]** Wreath of Belial : taille 0,5 → 2 en 10 s, traverse les ennemis (un coup / 20 images), éclats à 50 % ; furtive :
  aspire les ennemis non-boss à 25 blocs et les garde au centre.
- **[choix]** Halberd of the Holidays : explosion de 10 blocs de rayon aux dégâts du sac ; nuages immobiles de 1 s. Prix
  « {{value|0|0|0|0|1}} » = 1 Cosmilite Coin (5e paramètre du modèle) : monnaie de boutique (Cosmilite Coin du mod).
- The General : PNJ de Hardmode (30 000 PV, 25 de défense), arrive en décembre-février, ou après Astrum Deus vaincu dans
  la neige (**[choix]** sa cible y est au moment de sa mort) ; boutique de la page, noms résolus en jeu (Frigid Bar, Pine's
  Penetrator et l'armure Winter Soldier n'existent pas encore : sautés) ; parler avec lui remplit la Stamina quand elle
  est active. **[choix]** Coups de halberd à 100 dégâts ; feuille d'animation faite de l'image unique du wiki (immobile,
  `docs/SPRITES.md`) ; les répliques « Nishikiyama » (nom absent de la liste) ne sont pas reprises. TODO : The General
  (mini-boss), 22 Bullet Theory (Fluorescent Vodka).

### Lot du 30/11 (20) : The Forbidden Lantern (`Content/NPCs/ForbiddenLantern/`)

Page d'addon (Tales of the Aquatic) ; écrit d'après la page seule ; les deux modes ; valeurs de l'infobox ; butin par
WikiLoot (le sac de Expert n'a pas de page : pas fait, comme pour Hydrogen).

- Invocation : Lantern Shard (non consommable, seulement dans le Sunken Sea ; recette par WikiRecipes), ou seul dans le
  Sunken Sea après un boss mécanique. **[choix]** Une chance sur 600 par seconde passée dans le Sunken Sea (~ toutes les
  10 min), sans autre boss ; il apparaît près du joueur (pas près de la géode centrale : Calamity ne la garde pas).
- **[choix]** Rayons de lumière : ligne d'annonce 40 images, un rayon toutes les 30 images, visés vers le joueur à ±5 blocs ;
  mines lancées à 10-14 de vitesse ; 5 Sunken Lanterns au plus ; téléportation quand le joueur est à moins de 8 blocs ;
  onde de recul toutes les 0,75 s pendant l'attente (vitesse 15 à l'opposé du regard, Dazed 0,66 s) ; ondes sonores et
  phases : étourdissement = Frozen (0,75 s), séisme : secousse et Frozen 0,5 s au sol. Ondes sonores (Revengeance) : dégâts
  des mines (la page n'en donne pas). Vue réduite : noir autour d'un cercle de 14 blocs (11 en phase 3) jusqu'à la fin du
  combat. Part après 3 s hors du Sunken Sea.
- Première victoire : message « The walls of the Sunken Sea are shattering! » et filons de Shatterite Ore dans la Navystone
  (**[choix]** une tentative pour 2000 blocs du monde, filons de 3 à 6) ; Shatterite Ore à la pioche 200 (infobox).
- Taming **[choix, à valider]** (absent de la page) : « le faux dieu cherche un autre fidèle » : tenir une torche à moins de
  40 blocs de lui pendant 60 s (30 s en Calamity++).

### Lot du 30/11 (21) : armes exo et hypnose (`Content/Items/Weapons/Lot1130/ExoWeapons.cs`)

Exactory Dartshooter, Planetarium, Corrupt Hypno Flute, Quadlens Staff, Vitreomance ; les deux modes ; recettes par
WikiRecipes. Sources absentes : XP-00 Hypnos (Planetarium), Pandora, the Hypnotized Witch (Corrupt Hypno Flute).

- **[choix]** Exactory Dartshooter : boules de feu à 20 % des dégâts (courbe + recherche), pluie du clic droit : 12 boules
  à 50 % autour du curseur (la page : 8 à 16 « selon le zoom ») ; debuffs de feu 3 s (On Fire!, Hellfire, Cursed Inferno,
  Brimstone Flames, Holy Flames, God Slayer Inferno, Dragonfire).
- **[choix]** Planetarium : lasers dessinés (pas d'image du laser) ; écart de 6° ; sans ennemi à l'écran, le laser disparaît ;
  explosion de 96 px (3 blocs de rayon) ; le sprite du wiki (192 px) est tenu à l'échelle 0,6.
- **[choix]** Corrupt Hypno Flute : « ennemi de Godseeker Mode » = plus de 5000 PV de base (pas d'autre repère) ; le fantôme
  garde son IA (il suit encore le joueur), est 40 % plus lent, frappe les ennemis qu'il touche à 75 % des dégâts de base
  de la flûte (une fois par 20 images), ses projectiles deviennent amicaux ; aucun butin. Corrupt Hypnotization : aussi
  60 PV/s sur un joueur (PvP).
- **[choix]** Sceau (Quadlens Staff, Vitreomance) : clic droit maintenu avec l'arme en main sur un ennemi, 2 s pour le
  Quadlens Staff (la page ne le dit pas), 5 s pour la Vitreomance (page) ; assaut de 10 s. Quadlens : tir toutes les 25
  images, 4 éléments à tour de rôle (On Fire!, Frostburn, Poisoned, Electrified, 2 s ; la page ne nomme que des « Booster »
  comme projectiles) ; assaut : 5 yeux autour de la cible, un tir chacun toutes les 20 images, un feu follet (50 %) toutes
  les 30. Vitreomance : un mode toutes les 4 s (foncer, traits exo, pétales) ; rayons de 600 px à 200 % toutes les 40 images.
- Shattered Carp : pêché seulement après The Forbidden Lantern (page), maintenant que le boss existe.

### Lot du 01/12 (1) : Pandora, the Hypnotized Witch (`Content/NPCs/Pandora/`, `Content/Items/Weapons/Lot1201/`)

Page d'addon (Community Remix) ; écrit d'après la page seule ; les deux modes ; valeurs de l'infobox ; butin par WikiLoot
(Corrupt Hypno Flute et Mambel-Jambo existaient déjà ; masque, trophée, lore, sac : pas faits, comme pour les autres boss).

- Invocation (page) : un Skeletron Mask dans un Ashen Chest renommé « Infernal_Fire.exe », pendant une Blood Moon, en
  Hardmode ; le masque est consommé. **[choix]** Coffres vérifiés toutes les secondes ; elle apparaît au-dessus du joueur le
  plus proche du coffre.
- **[choix]** Déroulé : une salve = 5 tirs (4 en Expert) toutes les 50 images, après une téléportation près du joueur ;
  après chaque salve, à tour de rôle : murs de lasers, lasers concentrés, pluie d'étoiles (5 s). Murs : 30 lasers espacés
  de 40 px qui traversent l'écran (vitesse 5, 8 en Expert), un trou de 4 lasers par mur ; une vague toutes les 100 images
  (70 en Expert). Lasers concentrés : éventail de 30°, vitesse 14 (20 en Expert). Boules qui poursuivent 1,5 s.
- **[choix]** Nebula Blazes : à partir de 80 % de vie (« after reaching a certain threshold »), 1 (2 en Expert) par salve,
  tournent autour d'elle ; à 10, elles partent toutes et poursuivent le joueur au bout d'1 s ; dégâts des boules de feu.
- Phase 2 à 50 / 60 / 70 % (sprite rouge et noir) : étoiles pendant les murs et les lasers, et la 3e attaque devient
  « sous le joueur » (2/3 éventails qui visent devant lui). Revengeance : Baby Skeletron Head.exe après la 1re salve de
  phase 2 (1 à la fois, 2 en Death) ; lasers concentrés pendant les murs (**[choix]** un par seconde).
- Baby Skeletron Head.exe (remplace l'ennemi généré) : **[choix]** feu grégeois toutes les 8 images à moins de 300 px, laser
  toutes les 1,5 s au-delà de 500 px ; **[technique]** la priorité des projectiles à tête chercheuse n'est pas faite.
- Projectiles dessinés en poussières et en traits (pas d'images sur le wiki) ; étoiles : image de la Falling Star du jeu.
- **[choix]** Severed Eye.exe : fléau (IA de fléau du jeu), nerf dessiné ; jet de sang toutes les 20 images vers l'ennemi le
  plus proche (500 px) ; l'œil détaché dure 4 s. Fina's Gun : balles espacées de 6 px. Pandora's Chest : une apparition
  toutes les 20 images (25 blocs), dessinées en poussières de couleur ; l'oiseau bleu vole vers le joueur et le soigne.
- Taming **[choix, à valider]** (absente de la page) : briser l'hypnose en musique : 30 notes d'instrument (Harp, Bell, Ivy
  Guitar, Drum Set, Magical Harp) à moins de 40 blocs d'elle (15 en Calamity++).

### Lot du 01/12 (2) : Frozen Hell (`Content/Biomes/FrozenHell.cs`)

Page Frozen Hell (et l'Aftermath de The Wall of Bronze) ; les deux modes.

- À chaque mort de The Wall of Bronze (pas avec le Spikecrag Staff ni pendant un Taming) : carré de 600 × 600 blocs centré
  sur le point de mort ; Ash (et Ash Grass) → Frozen Ash, Hellstone → Frozen Hellstone, lave → fine glace (Thin Ice du
  jeu) ; blocs et lave de la Brimstone Crag intacts (**[choix]** lave à moins de 4 blocs d'un bloc de crag). **[choix]** La
  lave ne gèle que dans l'Underworld (le carré déborde dans les cavernes). Carré de briques de glace de 8 × 8 au point de
  mort (« which contains the Wall of Bronze's drops »), posé seulement dans le vide.
- Biome : dans l'Underworld avec au moins **[choix]** 300 blocs gelés à l'écran ; compte comme un biome de glace (les
  ennemis et boss de la neige y viennent) et comme l'Underworld ; musique « Eerie » (la page, sans l'addon de musique).
  **[choix]** La lave posée dans le biome devient la glace temporaire de l'Ice Rod (vérifié 3 fois par seconde à 40 × 25
  blocs autour des joueurs). Frozen Hellstone : pioche 280 (« Large Father or higher »).
- Ennemis générés du biome (Frigidemon, Clockwork Bat, Glacial Slime, Frost Imp) : zone « frozenhell » (`gen_enemies.py`),
  sans la garde « trop de PV pour leur palier » (le biome n'existe qu'après The Wall of Bronze). Bronze Serpent : pas
  encore fait. Critters : **[choix]** Arctic Lacewing 0,05, Snow Fly 0,15 (0,5 sous la pluie, « blizzards »), Scaly Foot
  Snail 0,15.
- Pêche : le biome compte comme la neige, donc le jeu y donne ses prises de la neige (Atlantic Cod, Frost Minnow, Frozen
  Crate, Boreal Crate en Hardmode), comme la page.
- **Bronze Serpent** (`Content/NPCs/BronzeSerpent/`, 01/12) : ver qui creuse vers le joueur (retombe hors des blocs), s'arrête
  et chaque segment crache de la vapeur des deux côtés (son ThanatosVent de Calamity), Expert : salves de lasers à plasma
  si le joueur est en vue. **[choix]** 20 segments, arrêt de 2 s toutes les 8 à 12 s, salve de 3 lasers toutes les 4 s,
  apparition 0,02 (un seul). Butin de l'infobox par WikiLoot.
- Pas encore faits : blizzards, Frozen Chest, boîte à musique, bannières, conversion des blocs posés plus tard, Snowman
  (marchand ambulant du biome).

### Lot du 01/12 (3) : Snowman et Black Jack (`Content/NPCs/Snowman/`)

Page Snowman (Chip, Raggedy Plush, Complimentary Mint) ; les deux modes.

- Après The Wall of Bronze, il apparaît dans le Frozen Hell comme marchand ambulant (**[choix]** 0,05, sans maison) et ne
  s'installe dans une maison qu'une fois battu au Black Jack (drapeau du monde, envoyé au serveur par paquet). 250 PV,
  15 de défense, mitraillette (**[choix]** balles de 40 dégâts, image de l'Uzi) ; noms et répliques de la page (les
  répliques « quand on perd / gagne » s'affichent sur la table).
- **Black Jack** : table et cartes du wiki ; mise de 1 à 999 Chips (boutons ±1/10/100) ; gagner double la mise. Règles de la
  page (22 gagne, plus haut gagne, plus de 22 = saut, égalité et double saut au Snowman ; 4 cartes de chaque valeur ; 5
  cartes au plus, une 6e fait sauter). **[choix]** As 1 ou 11 (deux As = 22) et figures 10 (les cartes du wiki) ; deux cartes chacun au
  départ, celles du Snowman cachées jusqu'à la fin ; il tire tant qu'il a moins de 18 ; la table se ferme si on s'éloigne.
  Parties gagnées / perdues comptées par joueur.
- Boutique : Chip 10 or ; le reste en Chips (monnaie de boutique) : Delicious Meat 1, Raggedy Plush 10 (Bandit installé ;
  **[choix]** pas tant qu'on en a une), Complimentary Mint 20 (50 parties perdues), Gold Ring 60, Treasure Magnet 100, Lucky
  Coin 100, Discount Card 500, Greedy Chest 1000 (pas encore fait : sauté), Hailstorm 1000, Midas' Handshake 100 000
  (50 parties gagnées ; il faut plusieurs piles de Chips, banques comprises, comme la page le veut).
- **[choix]** Somewhat Fulfilled (Complimentary Mint, 1 min) : la moitié du Well Fed (+1 défense, +1 % critique, +2,5 %
  dégâts et vitesse de mêlée, +0,25 recul des sbires, +10 % vitesse, +2,5 % vitesse de minage) ; icône du Well Fed. TODO :
  le Bandits Gift (récompense de la Raggedy Plush) n'a pas de page.
- Feuille d'animation du Snowman faite de l'image unique du wiki (`docs/SPRITES.md`).

### Lot du 01/12 (4) : XP-00 Hypnos (`Content/NPCs/Hypnos/`, `Content/Items/Weapons/Lot1201/AergianTechnistaff.cs`)

Page XP-00 Hypnos ; écrit d'après la page seule ; les deux modes ; valeurs de l'infobox ; butin par WikiLoot (Planetarium,
Aergian Technistaff, Neuraze, Exo Prism...).

- Invocation (page) : Codebreaker avec l'Auric Quantum Cooling Cell et une Bloody Vein dans l'emplacement de la Draedon Power
  Cell. **[choix]** Un clic droit sur la Codebreaker dans cet état l'appelle (l'interface de Calamity s'ouvre aussi) ; pas
  de Draedon ni de monologue, pas de Rotting Eyeball pour revenir aux Exo Mechs, pas de Neural Activation Flare (sans page).
- 4 Plugs (2 de chaque côté, 250 000 / 400 000 / 525 000 PV) de 3 neurones (2 en For the worthy) ; neurones invulnérables ;
  tant qu'un Plug vit, champ de force sur le cerveau. Contact du cerveau seulement pendant ses ruées (« Hostile Contact »).
- **[choix]** Durées et rythmes non donnés : 30 à 50 images entre deux attaques (moins en Revengeance, Death, rage) ; éventail
  : arc de 190 px ; mur : 60 px entre neurones, balayage de ±420 px ; ruées : 3 (25 images de visée, vitesse 22) ; neurones
  qui foncent : un toutes les 20 images depuis un coin ; éclats des fils (Expert) : un neurone toutes les 15 images.
  Phase 2 : points au hasard dans 1300 × 760 px ; anneaux de 300 px ; mur qui traverse en 80 images ; Berserk : spirale de
  650 px en 90 images, explosion de 480 px (dégâts des lasers rouges × 1,5). Électricité entre neurones : dégâts de contact
  des neurones, Electrified 2 s. Rage : vitesse × 1,25, durées × 0,7, lasers rouges.
- **[technique]** Pas fait : ciel gris et éclairs, enrage par la Rod of Discord, Draedon.
- **[choix]** Aergian Technistaff : une place de sbire par neurone, tir toutes les 30 images ; charge complète en 5 s ;
  anneau lancé 3 s, contact à 300 %.
- Taming (page) : « Defeat Hypnos at chess » : le Holographic Chessboard près de lui, problèmes de mat en deux (prévus depuis
  le 31/10 dans le module d'échecs).

### Lot du 01/12 (5) : Purgatory Arbiter, Umbrus (`Content/NPCs/Umbrus/`)

Page d'Umbrus ; écrit d'après la page seule ; les deux modes ; valeurs de l'infobox ; butin par WikiLoot (Umbren Sprayer,
Eldritch Pie Recipe, Entropic Frond / Bar, Chaotic Grapes... ; l'armure Entropic n'existe pas encore). Superboss : pas de
Taming.

- Invocation : Genesis (arme de Calamity) après la Boss Rush ; **[choix]** 3 s d'utilisation continue (poussière violette),
  puis il tombe 40 blocs au-dessus du joueur.
- **[choix]** Zone de combat : cercle de 150 blocs (110 en Death) autour du point d'apparition, bord marqué par de la
  poussière ; hors de la zone, il est enragé (dégâts × 2, « All damage 2x (Enraged) »). Death : +33 % de dégâts.
  Revengeance : vitesse × 1,3, projectiles × 1,15 ; For the worthy : 45 % plus petit, projectiles × 1,25 et 15 % plus
  grands, Astral Infection et God Slayer Inferno.
- **[choix]** Rythmes non donnés : 3 téléportations (45 images) ; chute annoncée 1 s avec 7 trajets d'épines ; ruée 2,5 s,
  comète toutes les 15 images ; 3 failles (4 en Revengeance) qui tirent toutes les 40 images ; phase 2 : 3 ruées de 1 s,
  éventail de 15 épines (19) sur ±60°, pluie de comètes 3,3 s, mains aux bords de l'écran (épine et boule de feu toutes
  les 25 images ; boules qui explosent après 600 px), tour du joueur à 520 px avec un fragment toutes les 12 images.
  « Deux attaques à la fois » : une seconde attaque tirée au hasard ajoute sa traînée (explosions, comètes, anneaux
  d'épines, fragments). Nox Ray : chargé 1,5 s, 2400 px, suit lentement le joueur, écran qui tremble (pas de vrai
  « écran brisé ») ; il revient une fois par cycle sous le palier.
- Chaos Constructs : sauts, écrasement toutes les 6 s, 9 épines toutes les 4 s, épines vers le joueur de plus en plus vite ;
  **[technique]** pas de plateformes de brume. Master : un de plus et +33 % de vie (les autres détails Master non faits).
- Voile de phase 2 : **[choix]** écran assombri de violet à 35 %. « Rock » (25 % de dégâts en plus dans les deux sens) :
  pas fait (TODO).
- Aftermath pas faits : Shadowspec Ore, Shadowspec Slimes, Sky Abyss (Esseric Ore) ; « tous les ennemis ont 50 % de vie en
  plus et le double de dégâts » : en attente de ta décision (TESTS.md).

### Lot du 01/12 (6) : Star Flare, Helios Partisan, Deicide, Chilled Soda Blade (`Content/Items/Weapons/Lot1201/EpilogueWeapons.cs`, `ChilledSodaBlade.cs`)

Les deux modes ; recettes par WikiRecipes. « Embers of Duality » = God Slayer Inferno de Calamity (décision du lot BH),
remplacé par le vrai debuff le 04/12 (lot 85) : Star Flare = Holy Flames 2 s, God Slayer Inferno 2 s, Embers of Duality 6 s
(page de l'arme).

- **[choix]** Star Flare : portée de 50 blocs, durée infinie ; une tête céleste toutes les 20 images (2000 × les dégâts,
  toujours critique, traverse les blocs). Source absente : la Starborn Princess (après Umbrus).
- **[choix]** Helios Partisan : cycle de 3 utilisations (coup, coup, estoc) ; 3 diapasons à 50 % par coup ; estoc : rayon
  de 1200 px qui suit le curseur 30 images ; Irradiated tant qu'elle est tenue. Rareté « C1 » inventée : 0. Sunscreamed
  (sans page) : 150 PV/s, -20 défense (ennemi). L'animation de coup vers le haut n'est pas faite (coup normal).
- **[choix]** Deicide : vitesse de 1 à 14 fois en 8 s de coups continus ; couronne : +30 % de dégâts de mêlée (la prose ; le
  tooltip dit 22 %) ; mort à 60 s (« burst into soup ») ; tout repart à zéro après 1 s sans aucune arme utilisée ; balle
  .22 Hornet à 22 × les dégâts quand la Rage s'active, arme en main.
- Chilled Soda Blade : « {{key|open}} » = clic droit (le modèle Key : « Right Click ... Open / Activate »). **[choix]** Ruée de
  400 px au plus (22 px/image, invulnérable pendant la ruée), arrêt à 80 px d'un ennemi, coup de 110 px à 150 % ;
  Revengeance : Adrénaline pleine en 10 s tant qu'on la tient (bloquée 3 s après un coup reçu, à 0 quand on change
  d'arme) ; la touche d'Adrenaline Mode annule le mode de Calamity et lance une vague à 300 % (3 s à pleine Adrénaline,
  au moins 20 %) et After-School Sparring (8 s à pleine Adrénaline : taille × 1,5, dégâts +25 %, vitesse +25 %, coup
  circulaire de 220 px) ; 30 s de recharge. Source : le Forgotten Chest (fait le 03/12).

### Lot du 01/12 (7) : Starborn Princess (`Content/NPCs/StarbornPrincess/`)

Page Starborn Princess (et Divine Core, Deimos Plushie, Star Flare) ; les deux modes.

- PNJ après Providence, toujours nommée Deimos, 200 000 PV, 60 de défense ; lances sacrées (Holy Flames 3 s, God Slayer
  Inferno 3,5 s ; **[choix]** 150 dégâts, image du Daybreak) ; répliques de la page (sauf celles du Profaned Birb, absent).
- Boutique de la page, noms résolus en jeu. **[choix]** Bloodstone après Polterghast (« Charm Gar et Necromantic Geode »
  n'existent pas) ; Darksun Fragment après The Devourer of Gods (éclipse améliorée de Calamity) ; Rune of Kos si le joueur a
  l'Elysian Aegis, l'Asgardian Aegis ou le Rampart of Deities ; Profaned Soul Crystal : 10 Cosmilite Coins (5e paramètre
  de `{{value}}`) après Supreme Calamitas et les Exo Mechs.
- **Transmogrification** (second bouton) : table de la page. **[choix]** Une liste cliquable des recettes au lieu
  d'emplacements (vert quand on a tout) ; une seule à la fois par joueur ; horloge réelle (le temps passe aussi jeu
  fermé), résultat à récupérer auprès d'elle ; les objets principaux brillent dans l'inventaire pendant que la fenêtre
  est ouverte. La ligne sans objet principal (Light God's Brilliance) n'est pas reprise ; les recettes dont un objet
  manque sont cachées.
- Star Flare : lâchée à sa mort une fois Umbrus vaincu (page de l'arme).
- Divine Core (sert au Profaned Soul Crystal) ; Deimos Plushie : meuble de 3 × 3 (image posée du wiki découpée en tuiles).
- Feuille d'animation faite de l'image unique du wiki (`docs/SPRITES.md`).

### Lot du 01/12 (8) : objets qui bloquaient des recettes (`Content/Items/Lot1201b/MissingItems1201.cs`)

Plague Station, Regeterrence, Deck of Souls, Skyalcon Spallation (noms introuvables de `reports/recipes.md`) ; les deux modes.

- Plague Station : trône volant, 51 mph ≈ 10 px par image dans toutes les directions (20 jusqu'au 04/12 : erreur de
  conversion, 1 px par image ≈ 5,11 mph) ; **[technique]** « Exo Chair Slow
  Down » = la touche de Calamity, « Exo Chair Speed Up » = touche de ce mod (Calamity n'a que la première) ; traverse les
  liquides et les toiles. Lâché par The Plaguebringer Goliath (WikiLoot).
- **[choix]** Regeterrence (Revengeance seulement) : 4 cartouches d'un huitième de la vie doublée chacune — la vie maximale
  ne change donc pas ; tant qu'une cartouche est intacte, un coup est divisé par deux et l'ouvre (4 boules à 300 + 50 % du
  coup) ; touche « Destroy » (X) : écrase une cartouche (8 boules à 2 × (300 + 10 % de la vie max), +25 % de furtivité) ;
  réparation en 20 s ; cartouches affichées en points rouges au-dessus de la tête. Sources (Hemogoblin Shark, Blood Eel) :
  TODO.
- **[choix]** Deck of Souls : une âme toutes les 40 images pendant 6 s (deux en frappe furtive) ; âmes de trajet toutes les
  6 images ; icône : l'image du talisman (pas d'icône sur le wiki, `docs/SPRITES.md`).
- **[choix]** Skyalcon Spallation : la page n'a pas d'infobox ; 420 dégâts, 10 de mana, rareté 15, 30 or, une place ; drone
  dessiné avec l'image de l'objet, laser toutes les 20 images, Miracle Blight 3 s.

### Lot du 01/12 (9) : Exodygen et la Neutron Star (`Content/NPCs/Exodygen/`)

Page d'Exodygen (addon Sloome) ; écrit d'après la page seule ; les deux modes ; butin par WikiLoot (Neutron Star, Gem of
Exodygen, Suspicious Looking Chicken Nugget...). Superboss : pas de Taming.

- Invocation : Eschaton (non consommable, recette par WikiRecipes). **[choix]** La page demande la Vision of the Tyrant (pas
  encore faite) : en attendant, après la Boss Rush (« meant after the Boss Rush »).
- Vie : **[choix]** les 4 premières valeurs du `{{dv}}` à 6 valeurs (10 / 10,5 / 11 / 15,5 millions). Exo Annihilate : le debuff
  déjà fait pour la Slimy Wisdom Tooth (100 PV/s), 1,1 s sur tous les projectiles ; vol infini pendant le combat.
- **[choix]** Rythmes non donnés : phase 1 : 4 téléportations avec 7 beams qui accélèrent, 6 ruées alternées (cercle de 16
  Exolights autour du joueur qui partent après 40 images), éventails de 8 toutes les 20 images. Phase 2 : croix droite puis
  croix en X annoncées 1 s / 2 s, puis flots de balles des « tourelles » le long des traits ; 3 rayons horizontaux puis
  verticaux, 4 ruées avec cercles de 12 ; Gauss Nuke lente (géante, 24 éclats) puis rapides. Phase 3 : l'Omega Sighter
  (à tuer, Exodygen invulnérable) suit un cycle de 6 s (haut / bas avec beams, 4 ruées verticales pendant qu'Exodygen fonce à
  l'horizontale, bombes d'Exolights). Phase 4 : étoile géante (5 salves de 12 grosses Exolights + 5 vers le joueur) ;
  12 beams qui se referment puis souffle, en haut puis en bas ; bulle de 600 px pendant 5 s (hors de la bulle : Exo
  Annihilate). Phase 5 : épées qui cherchent puis accélèrent ; rayon diagonal et 4 ruées qui laissent des épées ; 4 Neutron
  Stars (rayons de 900 px) pendant qu'il prend 30 % de réduction des dégâts ; Singularity invincible de 7 s (aspiration 2 s,
  rayon fin 1 s puis géant). Projectiles dessinés avec les textures de Calamity (BloomCircle, Exobeam, Exoblade) et la
  Gauss Nuke du wiki.
- **[technique]** Pas faits : la teinte du monde et les éclairs, For the worthy / Get fixed boi (Absolute Exodygen), la
  transformation en Sloome (PNJ pas encore fait).
- **[choix]** Neutron Star : utilisation de 20 images ; explosion de 600 px à 300 % ; Exo Slash à 30 % (une chance sur deux
  par coup du rayon) ; petits orbes à 25 % ; rayons de l'attaque 4 pendant 3 s ; rayons de l'attaque 5 à 50 % ; Exo
  Annihilate 0,5 s ; le nom de l'attaque s'affiche quand on change.

### Lot du 01/12 (10) : Sloome (`Content/NPCs/Sloome/`)

Page Sloome (et Sloome Totem) ; les deux modes.

- PNJ toujours nommé Bloop (10 000 PV, 10 000 de défense), après Exodygen ; Exodygen « se transforme » en Sloome : à la mort
  du boss, le Sloome apparaît à sa place s'il n'est pas déjà là. **[choix]** Boules de sloome de 200 dégâts (image du Slime
  Gun) ; répliques de la page, les rares 10 fois moins fréquentes ; pas celles qui dépendent du Disassembly Drone, de
  Catalyst ou de Draedon. Feuille d'animation faite de l'image unique du wiki.
- Boutique de la page ; Infinity Egg, Exodygen Music Box, Sloome Plush et Sloome Painting n'ont pas de page : sautés.
- Sloome Totem : en apparence, le joueur devient l'image « Sloome Vanity » du wiki (**[technique]** le corps du joueur n'est
  plus dessiné).

### Lot du 01/12 (11) : coverings (`Content/Items/Accessories/Lot1201/Coverings1201.cs`)

Determination Breaker, Brain of the Legendary, Jewel Core, Void Artifact (historiques, recettes du wiki), Butcher's Glove ; les
deux modes.

- Determination Breaker : plus d'invincibilité après un coup, la lave tue d'un coup.
- **[choix]** Brain of the Legendary : un Little Blood Demon par place de sbire maximale (sans prendre de place), 40 dégâts
  de contact, tourne autour du joueur et fonce sur l'ennemi proche ; « Adrenaline mode damage +20 % » = +20 % de dégâts
  pendant le mode Adrénaline.
- Jewel Core : 20 % de chances d'Evercold 3 s ; l'Esserwyrm (qui le lâche) n'existe pas encore.
- **[choix]** Void Artifact : « elementals » = Granite, Sand et Cosmic Elementals, qui ne blessent plus le joueur ; « double
  xp » sans équivalent (pas fait) ; Void Man : orbe toutes les 40 images, 200 dégâts, Nullified = **Envoidment** (redirection
  du wiki : défense et réduction des dégâts à 0, puis perte de vie qui monte d'un point par image après 3 s, 900 PV/s au
  plus).
- **[choix]** Butcher's Glove (Revengeance) : saignement par coup de mêlée = 30 × (temps d'utilisation / 20), seuil =
  150 × 20 / temps d'utilisation (au moins 60) ; touche « Machete » (Q) : maintenir jusqu'à 2 s puis relâcher ; image de la
  Blade of Grass pour la machette (pas d'image sur le wiki).
- Gift of the Red (les sbires qui explosent et reviennent) et les coverings composés (Aegis Core, Edgeterrence, Rampart of
  Deicide, The Verboten One, Quantum Flahium Militia Device, Wrath of the Machines) : plus tard.

### Lot du 01/12 (12) : outils historiques (`Content/Items/Tools/Lot1201/Tools1201.cs`)

Armageddon, Iron Heart, Daylight, Moonlight, Defiled Feather, Charger Test Item (pages historiques) ; les deux modes.

- **[choix]** Armageddon et Iron Heart valent pour tout le monde (état du monde, message à tous, envoyé au serveur par paquet) ;
  les esquives coupées par le clic droit d'Armageddon sont propres au joueur (sauvegardées avec lui). Armageddon : les 5 sacs
  de plus sont ceux que la table de butin du boss connaît (sacs Expert), une seule fois par boss et par monde.
- Iron Heart (Expert seulement) : régénération naturelle bloquée à 0, potions de soin refusées, plancher de 40 + 10 % de la
  vie maximale par coup direct.
- Daylight / Moonlight : passent au jour / à la nuit (heure remise au début), pas pendant un boss.
- Defiled Feather : en favori dans l'inventaire, les ailes ne volent plus. Charger Test Item : remplit la charge des armes à
  charge de Calamity dans l'inventaire.
- Pas faits : Tormented Mind of Malice (Calamity 2.2.2 n'a pas de Malice Mode), Skyline Attractor (canne à pêche à 8
  bouchons), Spawn blockers (page de groupe), Onyx Overlord's Gunsaw.

### Lot du 01/12 (13) : armes retirées portées (`Content/Legacy/Items/LegacyBatch1201.cs`)

Aeries, Skullmasher, Ancient Crusher, Demonic Pitchfork (code de 2022-01), Crimsaber (2019-04), Heart Rapier (2020-05),
Shroomerang (2022-06), extraits par `tools/legacy_extract.py` ; valeurs du wiki ; recettes du wiki (pas d'AddRecipes) ; les
deux modes.

- Projectiles de Calamity réutilisés : ShockblastRound (Aeries), AMRShot (Skullmasher), ShroomerangSpore et le buff Mushy
  (Shroomerang). **[choix]** Skullmasher : Marked 10 s (infobox) ajouté aux AMRShots qu'il tire ; la Malice Mode (source de
  la page) n'existe pas dans Calamity 2.2.2. Crimsaber : les jets d'ichor (Golden Shower du jeu) traversent 5 ennemis et
  infligent Ichor 10 s (la page) ; le vieux code n'en avait que la base. Heart Rapier : IA de lance de Calamity sans
  aiStyle vanilla (même correctif que la Marnite Spear).
- Shroomerang : lâché par Crabulon (WikiLoot) ; projectile renommé LegacyShroomerangProj (pas de conflit de nom).
- Conclave Crossfire : pas porté (n'est pas dans les candidats de `legacy_extract.py`) ; écrite d'après la page le 03/12
  (section « Conclave Crossfire » plus bas).

### Lot du 01/12 (14) : portages (`Content/Legacy/Items/LegacyBatch1201b.cs`)

Frigid Bar (code de 2021-03), Frostspark Bullet (2021-12), Reaver Helmet et Reaver Mask (2020-12), par `tools/legacy_extract.py` ;
valeurs du wiki ; les deux modes.

- Frigid Bar : lâchée par Cryogen (WikiLoot), se pose, vendue par The General (sa boutique la trouve maintenant).
- Frostspark Bullet : durées de l'infobox ; **[choix]** +25 % contre les ennemis insensibles au gel (boss compris).
- Reaver Helmet / Mask : ensembles avec le Reaver Scale Mail et les Reaver Cuisses de Calamity. Les drapeaux de 2020
  (reaverOrb, reaverBurst) n'existent plus : orbe et gaz refaits ici. **[choix]** Masque : 3 nuages de Spore Gas à 30 % du
  coup, une fois par 30 images.
- Écartés : Clock Gatlignum, Elemental Blaster, Bloodstone Core, Cirrus' Dress, Meld Construct (redirections du wiki vers
  d'autres objets : renommés) ; Explosive Shotgun Shell (munition du Hydra de Calamity, qui ne l'accepte pas).

### Murs de Donjon dangereux et Drunk Princess (01/12, lot 15)

- **Dungeon Wall Unsafe** : 9 objets (« Blue/Green/Pink Brick/Slab/Tiled Wall Unsafe », noms des redirections du wiki),
  vendus par le Clothier 10 pièces de cuivre, sans valeur de revente ; ils posent les murs naturels du Donjon de Terraria.
  [technique] Icônes : celles des murs normaux de Terraria. Pile de 999 (page).
- **Drunk Princess** (page historique) : portage du code de Calamity (FAP). 20 000 PV, 15 de défense, rayon de 15
  dégâts toutes les 3 à 4 s. Arrive en Hardmode si un joueur a de la Fluorescent Vodka (Purple Haze de Calamity), puis
  revient toujours. Boutique : exactement celle de la page (bougies à 50 po et Odd Mushroom à 1 pp ajoutés le 22/12, oubliés jusque-là ; pas
  l'Empress Butterfly du vieux code, absent de la page) ; Love Potion seulement si l'Angler ou la Princess sont là (page).
  - **[choix] Contenu de la page volontairement écarté** : la page est vandalisée avec des propos haineux
    (transphobes), des insinuations sur des mineurs et un surnom diffamatoire visant une personne réelle (section
    *Names*). Le nom (Cirrus) et les répliques viennent du code d'origine de Calamity, à l'identique. Rien de ce
    vandalisme n'est repris, dans aucun mode. Page du wiki réécrite le 22/12 avec les répliques du jeu (elle était encore
    en ligne, wiki privé) ; infobox du PNJ collée par le même vandale retirée des quatre pages de bougies.
  - [choix] Répliques du vieux code retirées : la liste des donateurs (absente de Calamity 2.2.2). Les répliques sur la
    « special bottle » apparaissent si le joueur a le **Discordian Sigil** (la page Fabsol redirige vers lui).
  - [technique] Death Count : compteur propre au mod (celui de Calamity n'existe plus), qui part de 0 sur un personnage
    existant. Seuils et textes du vieux code.
  - [technique] Rayon et éclairs redessinés en segments (le vieux code utilisait les primitives de Calamity).
  - Les deux modes sont identiques.

### Discordian Sigil (01/12, lot 16)

- Mount de l'ancien objet « Princess Spirit in a Bottle » de Calamity (page Fabsol → Discordian Sigil), valeurs de la
  page : 19 d'utilisation, 60 or, rareté 14, vol 8,33 s (500 ticks), pas de double saut, planer avec Bas + Saut.
  - [choix] Vitesses : 107 mph au sol = vitesse de course 20,9 (1 pixel/tick ≈ 5,11 mph) ; 61 mph en montée = vitesse de
    saut 11,9.
  - [choix] Charge : 800 dégâts d'invocateur (bonus du joueur appliqués) au contact, au sol et à au moins 90 % de la
    vitesse maximale ; un même ennemi est touché au plus toutes les 0,5 s.
  - **[choix] Butin contradictoire** : la page du sigil dit « Permafrost's Concoction équipé », celle de The Devourer of
    Gods « sous Fabsol's Vodka » (ancien nom de la Fluorescent Vodka). Les deux conditions marchent (100 %).
  - [choix] Code d'origine gardé (le wiki n'en dit rien) : monter fait disparaître Cirrus (Drunk Princess), descendre la
    fait revenir près du joueur ; +10 % de dégâts sous Fluorescent Vodka.
  - [choix] Prance après 20 s immobile (Trivia) : la feuille n'a pas d'image dédiée, ce sont les pas de la course, sur
    place et au ralenti.
  - Les deux modes sont identiques.

### Flah, Flah Seeds, Decayed Flahium (01/12, lot 17)

- **Flah** (herbe) : pousse sur la Brimstone Slag après Calamitas (Calamitas Clone) et Plantera, se plante avec des Flah
  Seeds sur la Brimstone Slag, les Clay Pots et les Planter Boxes. Fleurit pendant une Blood Moon ou une éclipse
  (flammes de brimstone, lueur rouge vif). Page.
  - [choix] Trois images du wiki : pousse, tige, fleur. Seule la fleur se récolte (1 Flah) ; en floraison, ou cueillie
    avec la Staff of Regrowth / l'Axe of Regrowth, elle donne aussi 1 à 3 Flah Seeds. La page réserve la Staff of Regrowth
    aux plantes « naturelles » : pas de distinction faite.
  - [choix] Croissance : pousse → tige 1 chance sur 3, tige → fleur 1 chance sur 6, par mise à jour aléatoire.
  - [choix] Pousse naturelle : 1 chance sur 400 par mise à jour aléatoire d'un bloc de Brimstone Slag découvert (pas de
    liquide au-dessus), sans autre Flah à moins de 4 blocs.
- **Flah Seeds** : 90 pièces d'argent, rareté 7 (page) ; le Flahr en donne 5 à 15 (TODO résolu).
- **Decayed Flahium** : les Flahium Bars deviennent du Decayed Flahium 72 minutes après leur fabrication (page).
  - [choix] Le temps ne passe que dans l'inventaire du joueur et au sol, pas dans les coffres ; deux piles fusionnées
    gardent l'âge de la plus vieille ; l'infobulle indique les minutes restantes. Dans les deux modes en attendant la
    décision de l'utilisateur.

### Particle Accelerator, The King's Gambit (01/12, lot 18)

- **Particle Accelerator** (page historique) : station 3 × 2 animée (6 images du wiki), compte comme enclume et forge de
  Hardmode. [choix] Recette du registre historique (seule existante) recopiée dans `Recipes_Hardmode Anvil_register` de
  notre wiki ; les recettes historiques faites sur cette station ne sont pas reprises. Elle débloque la recette du wiki du
  **Draedon's Forge** (dont 65 536 Delicious Meat), appliquée dans tous les modes (règle par défaut : au plus près du
  Fandom ; décision proposée dans TESTS.md).
- **The King's Gambit** (page d'addon) : yoyo, 16 dégâts, 21 d'utilisation, durée infinie, King Slime 50 % / 66,66 %
  (butin de la page de l'objet). [choix] Portée 15 blocs, vitesse 13 ; une boule de slime toutes les 20 images si un
  ennemi est à moins de 15 blocs (moitié des dégâts, Slimed 10 s ; le yoyo : Slimed 2 s) ; le projectile reprend l'image
  de l'objet. Les deux modes.

### The Inflator's Controller (03/12, lot 19)

Page d'addon (Community Remix, écrite depuis la page seule). 150 dégâts d'invocation, 10 d'utilisation, 50 de mana,
rareté 8, 20 or ; The Plaguebringer Goliath (butin de la page). Bloonarius flotte au-dessus du joueur tant que l'arme est
tenue (buff « Bloonarius' presence »). Multiplicateurs de dégâts, divisions, limites et chances de la page.

- [choix] Charge : un bloon toutes les 10 images (temps d'utilisation), 30 au plus (5 s) ; relâché avant, Bloonarius
  crache ce qu'il a stocké. Bloonarius grossit en se remplissant et tremble une fois plein. 50 de mana au début de la
  charge.
- [choix] Chances entre deux colonnes du tableau (100/75/50/25 % de vie) : interpolées ; sous 25 %, la colonne 25 %. Les
  types rares sont tirés d'abord (BAD, ZOMG, DDT, BFB, MOAB) ; sinon céramique. Au moins un DDT ; au moins un ZOMG à
  25 % de vie ou moins.
- [choix] Divisions seulement quand le bloon touche un ennemi (pas un bloc) ; plus de petits bloons au-delà de 250 bloons
  du joueur (limite de projectiles). Céramique → 3 petits bloons de couleur (50 %).
- [choix] ZOMG : 4 nuages de peste (80 %, 2 s) ; BAD : 10 éclats qui ralentissent et restent 3 s (90 %).
- [choix] DDT : +45 dégâts des sbires et de leurs tirs contre la cible pendant 5 s.
- [technique] Images des bloons : dessins provisoires teintés (ballon, dirigeable), `docs/SPRITES.md`.
- Les deux modes.

### Wrath of the Machines (03/12, lot 20)

Covering de la page : les quatre élémentales des machines (Cyn de l'Oil Bottle, Eleanor du Silver Heart, Ash du Nameless
Rat, Xun'Bakyr de l'Eternal Pillow) avec leurs pouvoirs d'origine, à 550 dégâts de base (bonus d'invocateur), buff
« Entourage of Extinction », rareté arc-en-ciel, 16 or. Recette du wiki (Draedon's Forge).

- [choix] Cyn : toutes les 4 s, l'ennemi faible le plus proche (pas un boss, PV ≤ 2 × 550 avec bonus, 30 blocs) devient un
  Solver Bioform (l'ennemi meurt et lâche son butin). Le Bioform bondit 3 fois sur des ennemis (8 s au plus) puis devient
  une mini singularité de 2 s qui aspire les ennemis (pas les boss) dans 15 blocs.
- [choix] Eleanor : 4 Shadow Remnants toutes les 3 s si un ennemi est à moins de 50 blocs ; ils ignorent la défense et la
  DR de Calamity.
- [choix] Ash : un Arc Snare toutes les 10 s sur le boss le plus proche (60 blocs) ; accroché 5 s, le boss ne peut pas
  s'éloigner de plus de 6 blocs du point touché ; aura électrique de 10 blocs (une touche toutes les 0,5 s).
- [choix] Xun'Bakyr : 2 Mini Necrons qui tirent toutes les 1,5 s (Irradiated 20 s, infobox).
- [choix] Heart of the Elements : les deux ne se portent pas ensemble (« ne marche pas avec »).
- [technique] Images absentes du wiki : Solver Bioform = Cyn en petit et teinté, Mini Necron = Xun'Bakyr en petit, Shadow
  Remnant et Arc Snare en particules.
- Les deux modes.

### Objets cités sans page : Calamity++ seulement (03/12)

- **[validé 03/12]** Un objet dont parlent d'autres pages du wiki sans qu'il ait de page (ex. : la Death Candle de la page
  Demon Potion) reçoit une page dans `wiki/Main/` (modèle `{{Calamity++ only}}`, `wiki/Template/Template_Calamity++
  only.txt`) et un objet en jeu, **en Calamity++ seulement**.
- [technique] Les classes de ces objets portent `ICalamityPlusOnly` (`Common/Modes/FullFandomHiding.cs`) : en Full
  Fandom elles sont masquées (pas de recette, de butin ni de vente), et les recettes du wiki qui les demandent ne
  s'appliquent pas (comme un nom introuvable : un objet officiel ne devient pas infabricable). Leurs recettes s'écrivent
  `| result = {{mode||Nom}}`.
- [technique] Candidats : `python tools/mentioned_missing.py` → `reports/mentioned_missing.md` (liens et registres de
  recettes vers une page absente, hors pages de versions). Liste brute : le tri objet / notion / ennemi se fait à la main.
- **Death Candle** [choix] : bougie (image de la Water Candle teintée de rouge) ; posée, près d'elle, buff « Death Candle »
  = l'Evil de la Demon Potion (apparitions ×11, sans cumul) ; Water Candle + Demon Potion à la Demon Altar ; 20 argent,
  rareté 4.
- **Heaven's Crown [validé 09/12, idée de l'utilisateur]** (`Content/Items/CalamityPlus/HeavensCrown.cs`, page
  `wiki/Main/Heaven_s Crown.txt` créée) : citée sans page (butin à 10 % du Heavenly Ogsculite, Ogswarm après
  Providence), donc Calamity++ seulement ; reçoit l'idée « attraper le soleil et la lune » (règle : idée « à chaud »
  sur un objet du wiki qui n'existe pas encore). Covering : en la portant, on attrape le soleil (ou la lune) au pointeur
  comme au menu de Terraria. **[validé 09/12, choix A]** L'heure suit : vers la droite le temps avance, vers la gauche il
  recule (même formule que le menu : position horizontale = heure), sans passer du jour à la nuit ; pour tout le monde
  en multijoueur (paquet au serveur 10 fois par seconde au plus et au lâcher, puis `WorldData`). La hauteur ne change que
  le dessin, pour celui qui tient l'astre (`sunModY` / `moonModY`, comme au menu). **[choix]** Impossible pendant un
  combat de boss (garder la nuit pour un boss de nuit, éviter le jour de l'Empress...) ; rareté 12 (Turquoise), vente
  15 or ; image du wiki (`Heaven's_Crown.png`).
  - **[validé 09/12]** L'astre ne s'attrape que si le clic commence dessus : un clic commencé ailleurs (attaque en cours)
    qui passe sur le soleil continue l'attaque et n'attrape rien. Un clic commencé sur l'astre ne sert pas l'objet en main.
  - **[validé 09/12]** Rayon d'attrape réduit : **[choix]** disque de 40 % de la taille de l'astre dessiné (le menu de
    Terraria prend tout le carré de l'image, halo compris).

### Parchemins (03/12, page *Scrolls*, `Content/Items/Scrolls/Scrolls.cs`)

Page de groupe (addon Deimos, inventé par le Fandom : rien dans le code d'EverquartzAdventure) : 23 parchemins,
fabriqués à la Scroll Press (recettes du wiki), activés ou coupés à l'usage, deux au plus ; à deux, les effets positifs
×0,85 et les négatifs ×1,3 (les valeurs entre crochets de la page suivent ces facteurs). Deux indicateurs (images du
wiki) à gauche de la barre de vie. Touche « Scroll Ability » (Z). Les deux modes.

- Effets de la page : Aeroscript, Sticky Parchment, Scroll of Night, Scroll of Light, Abzu, Elysian Scrawl, The
  Voidlands, Edda, Sickly Parchment, Scroll of Rebirth ; parchemins composés = union des effets (Emperor, Carbon Fiber
  Fabric, Stratosphere, Woven Fragments of Destruction, Writings of the Creator).
- Les 8 effets « WIP » (Innovation, Woven Fragments of the Clone, Troposphere, The Black Death, Main Sequence, Selene,
  Sacrificial Writings, Viral Paper) : objets sans effet (infobulle « work in progress »), propositions A/B dans
  `docs/OBJETS_CITES.md`, section 5.
- [choix] Un troisième parchemin remplace le plus ancien. Actifs sauvegardés avec le joueur.
- [choix] Aeroscript : vitesse de saut +13 %, chute +30 blocs, Warped (debuff de Calamity) en continu.
- [choix] Sticky Parchment : au sol, glisse comme sur le Frozen Slime Block ; Slimed en continu.
- [choix] Scroll of Night / Light : l'effet dure 10 s (la durée du debuff), recharge 1 min chacun ; « all natural life
  regen » = régénération positive à 0 ; Light : +2 de régénération (Honey).
- [choix] Abzu : dans l'Abyss, 2 points de souffle rendus sur 3 perdus ; lumière forte ; un coup l'éteint 25 s.
- [choix] Elysian Scrawl : en courant dans une direction, la vitesse ×1,0125 par image (×1,010625 à deux) jusqu'à
  1 500 mph (1 050) ; arrêt au premier bloc, au premier coup ou en lâchant la direction. Au-delà de 850 mph (595) :
  Holy Inferno de Calamity (dégâts qui montent tant qu'il dure, jusqu'à 100 PV/s), au lieu de dégâts qui montent avec
  la vitesse.
- [choix] The Voidlands : ruée de 0,2 s à 24 px/image vers le curseur, invulnérable.
- [choix] Edda : 8 boules de feu (150 dégâts, bonus du joueur) à l'arrivée ; Chaos State de Terraria (celle de la Rod of
  Discord) 20 s (26 à deux).
- [choix] Sickly Parchment : accélération et freinage ×50 (départ et arrêt immédiats), -35 % de défense (multiplicateur).
- [choix] Scroll of Rebirth : avant la mort, remonte à 150 PV (128 à deux), invincible 2 s ; recharge 120 s (156).
- [choix] Prix : rareté × 2 or (pas dans la page).

### Gift of the Red (03/12, `Content/Items/Accessories/Lot1203/GiftOfTheRed.cs`)

Page (Revengeance) : +12 % de dégâts d'invocation ; sbires : Confused 25 % 3 s, Slow 2 s, critique 50 % (double) ;
après un critique ou 4 attaques, le sbire explose en Gluttonous Worms (16 au plus) puis revient ; clic sur un ennemi :
3 dégâts (bonus d'invocation) et cible des sbires. Recette du wiki. Images des vers : Gullet Worm et Ichor Gullet Worm du
wiki.

- [choix] Effets seulement en Revengeance (modèle « Revengeance mode only », comme le Butcher's Glove).
- [choix] « 2-3 vers » : sang, ichor, puis un 3e une fois sur deux (sang ou ichor au hasard).
- [choix] Sbire « mort » : invisible et inoffensif tant que ses vers vivent (12 s au plus) ; sbires sans place
  (minionSlots 0, comme les élémentales des coverings) non concernés.
- [choix] Vers : au sol (gravité), sautent les obstacles ; volent seulement vers une cible au-dessus et proche (10 blocs)
  ou très loin ; morsure = dégâts du sbire à la cible et jusqu'à 4 ennemis collés ; 7 s sans cible ou 3 s de morsures :
  explosion sans dégâts.
- [choix] Clic : clic gauche sur un ennemi, au plus une fois toutes les 20 images.
- Les deux modes.

### Aegis Core (03/12, `Content/Items/Accessories/Lot1203/AegisCore.cs`)

Page : 34 défense (+40 dans un liquide), immunité au recul et aux debuffs des Notes, +50 PV max, +1 PV/s, +20 % de
vitesse de saut, grimpe aux murs, saut constant, esquive, ruée de 50 blocs (400 dégâts, faux : Reactive Flames et
Evercold 5 s), touche Abysscent Guard. Recette du wiki. Rareté « C2 » → 0 (règle).

- [choix] Esquive : 40 s de recharge (texte de la page ; l'infobulle dit 20 s), propre à l'objet (pas partagée avec les
  esquives de Calamity, qui la coupent seulement par `disableAllDodges`).
- [choix] Ruée : double appui gauche/droite, 24 px/image pendant 34 images (≈ 50 blocs), recharge 1 s ; 400 dégâts
  (bonus génériques) une fois par ennemi et par ruée ; une faux toutes les 4 images (100 dégâts, 1 s).
- [choix] Abysscent Guard (bascule, touche V) : +15 % de dégâts, +10 % de critique, +20 défense ; -30 % de vitesse de
  déplacement, vitesse de course ×0,8, +1000 d'aggro ; reste actif en monture (Notes).
- [technique] Glacial State absente de Calamity 2.2.2 : pas d'immunité correspondante.
- « Ne se porte pas avec The Verboten One » : à faire avec The Verboten One.
- Les deux modes.

### Debuffs du 03/12 (`Content/Buffs/WikiDebuffs1203.cs`)

Defiled One, Eradication, Flight Curse, Omnislime, Punishment : effets des pages ; leurs sources (DWN-∞ Zero, Nightmare
Mode, Goopocalypse, Profaned Desert...) ne sont pas encore faites (utilisables avec la Fandom Test Vial).

- [choix] Defiled One : plus d'ailes ni de sauts multiples de Terraria ; le « nouveau double saut » = celui de la Cloud in a
  Bottle. [technique] Les sauts multiples d'autres mods ne sont pas coupés.
- [choix] Eradication : valeurs de l'infobox (-120 PV/s joueur, -1000 PV/s ennemi ; le texte dit 80 et 600) ; DR à 0.
- [choix] Omnislime : applique ses quatre debuffs tant qu'il dure.
- [choix] Punishment : -1 PV max par seconde (au plus -90 %), vitesse ×0,5, plus de vol ; les PV max reviennent à 1 par
  seconde après (sauvegardé avec le joueur, remis à zéro à la mort).
- Laissés de côté : Freezing Weather et Heat Exhaustion (mécanique de température du Death Mode d'avant, la liste de
  l'équipement protecteur n'est pas sur le wiki), Embers of Duality (fait le 04/12 avec The Starborn Moth), Astral
  Infection (debuff de Calamity existant), cooldowns (système de Calamity).
- Les deux modes.

### Lot du 04/12 (132) : Astral Infection (`Common/Debuffs/AstralInfectionWiki.cs`)

Debuff de Calamity ; sa page (« Astral Infection (debuff) ») : joueur -10 PV/s, -6 défense, -15 % de vitesse ; ennemis
-37,5 PV/s, -6 défense. Calamity 2.2.2 : joueur -12 PV/s seulement, ennemis -37,5 PV/s.

- [choix] Règle des stats du 21/10 : -6 de défense (joueur et ennemis) propre au wiki → tous les modes ; -10 PV/s et -15 %
  de vitesse = Calamity 2.0.1.005 → Full Fandom seulement. Le -10 % de dégâts du joueur de 2.0.1.005 n'est pas sur la
  page : pas repris.
- [technique] Full Fandom : +4 de régénération rendus après Calamity (x1,25 en Death), sauf avec la Hide of Astrum Deus ;
  les réductions des dégâts dans le temps (Reaver, Tequila Sunrise) s'appliquent encore aux 24 de Calamity.

### Lot du 04/12 (133) : armes refaites, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

Suite de la règle du Galileo Gladius (validée le 28/10) pour les armes que Calamity a refaites après 2.0.1.005 sans les
renommer (`docs/DIFF_FANDOM.md`, « Refontes ») : Magna Cannon, Speed Blaster, Overloaded Blaster, Meowthrower, Barinade.
Full Fandom = fonctionnement de 2.0.1.005 décrit par la page, sur l'objet de Calamity ; Calamity++ = l'arme actuelle.
Projectiles de 2.0.1.005 portés (`Content/Legacy/Projectiles/Ranged/LegacyRefonteProjectiles1204.cs`) : les classes de
Calamity du même nom (SlimeBolt, MeowFire, BoltArrow) ont changé depuis.

- [choix] Valeurs de la page plutôt que du vieux code : Meowthrower 50 % de gel économisé (85 % en 2.0.1.005), temps
  d'utilisation des infobox (WikiStats) ; Speed Blaster : six tirs par usage quel que soit ce temps.
- [technique] Infobulle de la page en Full Fandom (`FullFandomRefontes.<Classe>.Tooltip`), comme le Hydra.
- [technique] Magna Cannon : Calamity n'autorise un tir que si aucun Item.shoot n'est en vol ; Item.shoot est un
  projectile jamais créé (`LegacyShootProxy`), les trois charges partent de Shoot.
- [technique] Speed Blaster : 2.0.1.005 lançait la balle avec l'écart au curseur non normalisé (bug) ; vitesse de l'arme
  ici. Tir sans son (UseSound null en 2.0.1.005). Overloaded Blaster : 33 % de gel économisé = notre tirage combiné aux
  25 % de Calamity. Le tir à bout portant (« point blank ») de la Barinade n'existe plus dans Calamity 2.2.2.

### Lot du 04/12 (134) : lance-flammes refaits, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

Même règle que le lot 133 : Aurora Blazer, Cleansing Blaze, Shadethrower, Spark Spreader. Flammes de 2.0.1.005 portées
(`Content/Legacy/Projectiles/Ranged/LegacyFlames1204.cs`, une base commune : traînée du lance-flammes de Terraria).

- [choix] Nombre de tirs par usage de 2.0.1.005 (Aurora Blazer et Shadethrower 1, Spark Spreader 3, Cleansing Blaze 4),
  avec le temps d'utilisation de la page (WikiStats) : Calamity a changé ses useTime depuis. Astral Infection de l'Aurora
  Blazer : 5 s de la page (4 s dans le code).
- [technique] Elemental Eruption, God's Bellows et Terra Flameburster : Calamity les a renommés en les refaisant (Chromatic
  Eruption, Dead Sun's Wind, Wildfire Bloom) ; règle du 30/10 : notre portage en Full Fandom, l'objet de Calamity en
  Calamity++ → objets séparés, lot suivant.

### Lot du 04/12 (135) : Elemental Eruption, God's Bellows, Terra Flameburster (`Content/Legacy/Items/Weapons/Ranged/LegacyFlamethrowers1204.cs`)

Renommés par Calamity en les refaisant (Chromatic Eruption, Dead Sun's Wind, Wildfire Bloom) : règle du 30/10, notre
portage de 2.0.1.005 en Full Fandom, l'objet de Calamity sous le nom du wiki en Calamity++ (`WikiData/baseline.json`,
masquage automatique par `tools/gen_baseline.py`). Sprites de 2.0.1.005 ; valeurs des infobox (Terra Flameburster : 43
de dégâts, 55 dans le code) ; recettes du wiki.

- [choix] Terra Flameburster : On Fire! 1,5 s en plus du Cursed Inferno (le texte de la page cite les deux, l'infobox et
  le code seulement le second).
- [choix] Elemental Eruption : l'« Elemental Mix » de la page = les quatre debuffs du code (Plague 2 s, Brimstone Flames
  2 s, On Fire! 4 s, Frostburn 2 s), que la page décrit d'ailleurs ensemble.

### Lot du 04/12 (136) : armes à feu refaites, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

Même règle que le lot 133 : Leviatitan, Sulphuric Acid Cannon, Fetid Emesis, Seadragon, Firestorm Cannon. Projectiles de
2.0.1.005 portés (`Content/Legacy/Projectiles/Ranged/LegacyGunProjectiles1204.cs`), valeurs des pages là où elles
diffèrent du vieux code.

- [choix] Leviatitan : jet empoisonné une fois sur quatre (page ; une sur trois dans le code), Poisoned et Venom 5 s
  (infobox ; 3 s et 1,5 s dans le code), 150 % des dégâts (code). Clic droit (météore) et aberrations de Calamity retirés.
- [choix] Sulphuric Acid Cannon : collée deux secondes (page ; ~2,7 s dans le code), deux boules au plus par ennemi.
- [choix] Seadragon : éclats de feu On Fire! 3 à 6 s (infobox ; 2 s dans le code, Daybreak et Oiled chez Calamity
  aujourd'hui) ; jet d'eau Wet 4 s (code). Les « 50 % » de la page = un tir sur deux sans munition (code).
- [technique] Fetid Emesis, Seadragon, Firestorm Cannon sont des armes à projectile tenu chez Calamity, qui ne consomment
  des munitions que si ce projectile existe : tir mandataire jamais créé et munition consommée à la main (part économisée
  de la page, puis Ammo Box, Ammo Reservation Potion et réductions d'armure de Terraria).
- [technique] Firestorm Cannon : Calamity refuse l'usage clic droit enfoncé ; en Full Fandom, son état « clic droit » est
  remis à faux avant l'usage quand on tient l'arme (`FullFandomRefontesPlayer.PreItemCheck`). Fusées de la munition
  choisie (Calamity remplaçait le type par son projectile tenu).
- [technique] `StickyProjAI` / `ModifyHitNPCSticky` sont internes à Calamity 2.2.2 : copiés dans `LegacySticky`.

### Lot du 04/12 (137) : Animosity, Svantechnical, Pearl God, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

Même règle que le lot 133. Projectiles de Pearl God portés (`LegacyShockblastRound`, `LegacyShockblast` dans
`Content/Legacy/Projectiles/Ranged/LegacyGunProjectiles1204.cs`) ; Animosity et Svantechnical tirent des balles de Terraria.

- [choix] Animosity : temps fixes de 2.0.1.005, que décrivent les notes de la page (35 au clic gauche ; rafale de 12, 4
  par balle, au clic droit), quel que soit le temps d'utilisation de l'infobox (12) ; Calamity ralentit son clic droit
  de moitié, compensé.
- [technique] Svantechnical : 2.0.1.005 lançait la balle du flot avec l'écart au curseur non normalisé (vitesse
  énorme) : vitesse de l'arme ici ; munitions consommées à la main (Calamity en économise 80 %, la page 70 %).
  Lunette : `Player.scope` quand on la tient (liste des armes à lunette de 2.0.1.005).
- [technique] Pearl God : vol de vie par le système actuel de Calamity (5 % des dégâts, plafond et réserve de vol de
  vie), traînée TransfusionTrail actuelle.

### Lot du 05/12 (138) : Polaris Parrotfish, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

Même règle que le lot 133. Laser (PolarStar) et éclairs (ChargedBlast2, retiré de Calamity) portés dans
`LegacyGunProjectiles1204.cs` ; buff Polaris Boost retiré de Calamity, porté (`Content/Legacy/Buffs/StatBuffs/PolarisBoost.cs`).

- [choix] Polaris Boost : défense +2, réduction des dégâts +1 % et régénération +1 (page ; le code de 2.0.1.005 ne
  donnait que la régénération), 3 s (infobox ; 8 s dans le code).
- [choix] Être touché retire le buff et les paliers (page : « Buffs are removed on hit » ; 2.0.1.005 retirait un
  palier).
- [technique] Calamity accélère le tir près des ennemis (UseSpeedMultiplier de l'arme) : compensé en Full Fandom ;
  pénétration d'armure de Calamity (15) retirée.

### Lot du 05/12 (139) : Nullification Pistol, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

Même règle que le lot 133 ; balle nulle portée (`LegacyNullShot`).

- [choix] Huit effets à chances égales (page) : le code de 2.0.1.005 tirait un nombre sur sept, et la baisse de défense
  ne sortait jamais. +10 / -10 de dégâts de contact bruts (la note de la page sur la difficulté n'est pas reprise).
- [technique] Calamity règle la vitesse de tir selon son mode de tir : compensé en Full Fandom. Les changements de
  l'ennemi restent sur la machine du tireur en multijoueur, comme en 2.0.1.005.

### Lot du 05/12 (140) : Deathwind (`Content/Legacy/Items/Weapons/Ranged/Deathwind.cs`)

Renommé Thread of Eradication et refait par Calamity (rayon chargé) : règle du 30/10, notre portage de 2.0.1.005 en
Full Fandom, l'objet de Calamity sous le nom du wiki en Calamity++ (`WikiData/baseline.json`). Flèche de nébuleuse
(DWArrow, retirée de Calamity) portée avec ses deux textures ; valeurs de l'infobox (rareté 14 = Cosmic Purple, vente
28 or), identiques au code.

### Lot du 05/12 (141) : Dragon's Breath, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

Même règle que le lot 133. Calamity en a fait un lance-flammes à gel tenu en main ; la page décrit le fusil à balles de
2.0.1.005 : munitions Bullet, tir mandataire et munitions consommées à la main (lot 136). Balle et explosion portées
(`Content/Legacy/Projectiles/Ranged/LegacyDragonsBreath1205.cs`, texture de l'explosion de Calamity, inchangée).

- [choix] Balle : On Fire! 5 s (infobox ; Dragonfire 5 s dans le code de 2.0.1.005) ; explosion On Fire! 3 s (code et
  infobox).

### Lot du 05/12 (142) : Hellborn et Flak Toxicannon, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

Même règle que le lot 133 ; armes à projectile tenu chez Calamity (tir mandataire, lot 136). Obus et gouttes du Flak
Toxicannon portés (`Content/Legacy/Projectiles/Ranged/LegacyToxicannon1205.cs`, textures de Calamity inchangées).

- [choix] Hellborn : un seul coup au contact à 600 % des dégâts (2.0.1.005 : coup à 500 % plus un second coup des
  dégâts de l'arme ; la page parle de « 10 fois » les dégâts des balles, chiffre du JcJ dans le code), bonus de 10 s
  remis à zéro à la mort. Compteur de tirs de Calamity (icône de recharge) retiré.
- [choix] Flak Toxicannon : Sulphuric Poisoning 4 s à l'explosion (infobox ; absent du code de 2.0.1.005), en plus
  d'Irradiated 4 s ; gouttes Irradiated 3 s.

### Lot du 05/12 (143) : Flak Kraken, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

Même règle que le lot 133. Canon tenu et réticule portés (`Content/Legacy/Projectiles/Ranged/LegacyFlakKraken1205.cs`,
canon dessiné avec le sprite de l'arme en 2.0.1.005, que Calamity a changé) ; plus de roquettes. Le réticule commence à
presque 0 % des dégâts et atteint 100 % en ~8 s (code de 2.0.1.005, « becomes more powerful over time » de la page).

### Lot du 05/12 (144) : Downpour, Burning Sea, Primordial Earth, Wingman, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMagic.cs`)

Même règle que le lot 133, pour des armes magiques (GlobalItem à part). Projectiles portés dans
`Content/Legacy/Projectiles/Magic/LegacyMagicRefontes1205.cs` (WaterStream/WaterStream2, BrimstoneFireball/BrimstoneHomer,
SupremeDustProjectile/SupremeDustFlakProjectile, retirés de Calamity ; Wingman : trois LaserMachinegunLaser de Terraria).
Burning Sea et Wingman tirent le projectile mandataire (`LegacyShootProxy`) car le CanUseItem de Calamity compte leur
projectile tenu.

- [choix] Burning Sea, valeurs de la page plutôt que du code : 3 ou 4 flammes (2 ou 3), 135 % des dégâts (85 %), 3 rebonds
  et 2 ennemis comptés à part (une réserve commune de 4). « Ne tire pas sous l'eau » (note) : joueur dans l'eau (pas la lave
  ni le miel).
- [choix] Primordial Earth : l'éclat de poussière dure ~1 s (page ; 25 images dans le code). Les deux nuages sont
  invisibles (sprites vides en 2.0.1.005) : seulement de la poussière.
- [technique] Wingman : les lasers ne traversent pas (page) ; le sprite reste celui de Calamity 2.2.2 (44×42 au lieu de
  42×22) faute de pouvoir changer la texture d'un objet par mode.
- [technique] Immunité par projectile au lieu de `target.immune` (Burning Sea 8 images, poussières 6 images).

### Lot du 05/12 (145) : Ion Blaster, Apoctosis Array, Purge Guzzler, Vitriolic Viper, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMagic.cs`)

Même règle que le lot 144. Projectiles portés à la suite (IonBlast avec son sprite de 2.0.1.005, HolyLaser,
VitriolicViperSpit/Fang avec les sprites actuels, inchangés). Mana : formules de la page (= code de 2.0.1.005).

- [choix] Vitriolic Viper : les crocs traversent trois ennemis (page ; 4 dans le code).
- [technique] Purge Guzzler : l'explosion de 2.0.1.005 (FuckYou) est celle du Dragon's Breath (`LegacyDragonsBreathBlast`),
  rendue magique ; Calamity rend la mana de l'arme quand son projectile tenu n'existe pas : on la reprend aussitôt.
- [technique] Ion Blaster et Apoctosis Array gardent leurs sprites actuels (plus grands) avec les décalages de 2.0.1.005.

### Lot du 05/12 (146) : Primordial Ancient (`Common/Legacy/FullFandomRefontesMagic.cs`), Deathhail Staff (`Content/Legacy/Items/Weapons/Magic/DeathhailStaff.cs`)

Primordial Ancient : même règle que le lot 144 ; souffles Ancient/Ancient2 portés avec le sprite de 2.0.1.005 (retiré de
Calamity). Deathhail Staff : renommé Hyperdeath Rift Scepter et refait par Calamity, même règle que Deathwind (lot 140) ;
sprite et lueur de 2.0.1.005, valeurs de l'infobox (identiques au code, rareté 14 = Cosmic Purple, vente 28 or).

- [technique] Le rayon de nébuleuse est celui de Calamity (`DeathhailBeam`, presque inchangé depuis 2.0.1.005) dont on
  hérite (`LegacyDeathhailBeam`) pour remettre On Fire! 3 s et Frostburn 1,5 s (infobox et code de 2.0.1.005 ; Calamity
  met God Slayer Inferno).
- [choix] La page dit aussi « Frostburn 10 secondes » et « 80 % d'immunité en moins » : non repris (l'infobox dit 1,5 s ;
  chaque rayon ne touche qu'une fois un ennemi). « Traverse huit cibles » : chaque rayon blesse au plus 8 ennemis.

### Lot du 05/12 (147) : Thunderstorm (`Content/Legacy/Items/Weapons/Magic/Thunderstorm.cs`)

Renommé Volterion et refait par Calamity : même règle que Deathwind (lot 140). Sprite de 2.0.1.005, tirs
ThunderstormShot/ThunderstormShotSplit portés (retirés de Calamity) ; valeurs de l'infobox (identiques au code, rareté 12
= Turquoise, vente 24 or) ; la page décrit exactement le code.

### Lot du 05/12 (148) : Sanguine Flare, Shadowbolt Staff, Viscera, Phantasmal Fury, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMagic.cs`)

Même règle que le lot 144 ; Calamity leur a donné des rafales (useTime plus court que useAnimation, pause, limite de
tirs) : en Full Fandom, un tir par usage au temps de la page. Projectiles de 2.0.1.005 portés (sprites de Calamity
quand ils n'ont pas changé : orbe, âme et fantôme).

- [choix] Shadowbolt Staff : 8 rebonds comptés à part des ennemis (6, code), +15 % par rebond et +10 % par ennemi (page ;
  +15 % pour les deux et une réserve commune de 6 dans le code).
- [choix] Viscera : soin ×1,4 par rebond ou ennemi (page ; ×1,25 dans le code), 9 rebonds ou ennemis en tout.
- [choix] Shadecrystal Barrage (lot 149, même traitement) : le cristal se brise sur les blocs (page : « ne ricoche
  jamais » ; il rebondissait dans le code de 2.0.1.005).
- [technique] Downpour reprend le jet d'eau déjà porté pour le Storm Spray (même projectile en 2.0.1.005) ; le doublon
  du lot 144 est retiré.

### Lot du 05/12 (150) : Plasma Rifle, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMagic.cs`)

Même règle que le lot 144. Tirs PlasmaShot/PlasmaBolt portés (refaits chez Calamity). Temps de la page (8) : clic droit
à 8, clic gauche 5 fois plus lent (40), comme en 2.0.1.005 ; le ×5 de Calamity au clic droit et son point de tir avancé
sont annulés. Mana : 40, un quart au clic droit (déjà le cas chez Calamity).

- [technique] Les nuages toxiques (ceux du Toxic Flask de Terraria) sont rendus magiques.

### Lot du 05/12 (151) : Glaive, Blazing Star et Toxicant Twister, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 144, pour les armes Rogue : nouveau GlobalItem `FullFandomRefontesRogue`. Les frappes furtives
restent consommées par Calamity ; les multiplicateurs furtifs de l'arme actuelle (`RogueWeapon.ModifyShootStats`) sont
annulés puis remplacés par ceux de 2.0.1.005 (Glaive : vitesse ×1,8 ; Blazing Star : dégâts ×1,55 ; Toxicant Twister :
dégâts ×1,35). Projectiles portés dans `Content/Legacy/Projectiles/Rogue/LegacyRogueRefontes1205.cs` (sprite de l'arme,
inchangé).

- [choix] Glaive et Blazing Star : piles de 3 et 4 (`stack` des pages) ; on peut lancer autant de boomerangs que la pile
  compte d'exemplaires (« The amount of boomerangs thrown is dependent on stack size »).
- [choix] « Return to the player after hitting four enemies » : le boomerang traverse tout (pas de `penetrate` qui le
  détruirait comme en 2.0.1.005) et revient au 4e ennemi touché ; il revient aussi en touchant un bloc (rebond), ou après
  45 (Glaive) / 40 (Blazing Star) images, comme en 2.0.1.005. Frappe furtive : jamais de retour sur ennemi.
- [choix] Blazing Star furtive : une étoile par exemplaire de la pile, en éventail de ±8° (2.0.1.005 lançait une étoile de
  plus par exemplaire à des angles aléatoires) ; toutes marquées furtives. Pile de 1 : une seule étoile.
- [technique] Toxicant Twister : ToxicantTwisterTwoPointZero (retiré de Calamity) et ToxicantTwisterDust (refait) portés ;
  un seul boomerang (Calamity 2.2.2 en lance quatre). Les stats viennent de la page (WikiStats).

### Lot du 05/12 (152) : Star of Destruction et Molten Amputator, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles DestructionStar, DestructionBolt et MoltenAmputatorProj (refaits) et
MoltenBlobThrown (retiré) portés ; multiplicateurs furtifs de 2.0.1.005 : dégâts ×0,8 (Star of Destruction), ×1,07
(Molten Amputator).

- [choix] Star of Destruction : « the amount of bolts equal to the amount of enemies hit » ; on garde le minimum de
  4 éclairs de 2.0.1.005 quand la mine ne touche presque rien (sinon l'arme ne ferait rien sans cible).
- [technique] Molten Amputator : l'arme actuelle a un clic droit (« focus » : consomme la furtivité et accélère les
  lancers) codé dans son HoldItem, qu'un GlobalItem ne peut pas sauter ; un ModPlayer efface le clic droit lu par
  Calamity (`mouseRight`) dans PreItemCheck quand on la tient en Full Fandom.
- [technique] Sprite de 2.0.1.005 pour la faux lancée et les globes (l'objet garde le sprite du wiki).

### Lot du 05/12 (153) : Spear of Destiny, Exorcism et Cinquedea, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles SpearofDestinyProjectile, IchorSpearProj, ExorcismProj, ExorcismShockwave,
CinquedeaProj (refaits) et ExorcismStar (retiré) portés ; multiplicateur furtif de 2.0.1.005 : dégâts ×1,15 (Exorcism),
aucun pour les deux autres.

- [choix] Spear of Destiny furtive : « pierce two additional times » (page) ; 2.0.1.005 n'en ajoutait qu'une.
- [technique] Sprites de 2.0.1.005 pour les lances (Spear of Destiny, Ichor Spear, lueur furtive), la croix et les étoiles
  de l'Exorcism (sprites refaits depuis) ; la Cinquedea garde le sien (inchangé).

### Lot du 05/12 (154) : Meteor Fist et Deep Wounder, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles MeteorFistProj, DeepWounderProjectile et DeepWounderWater (refaits) portés ;
multiplicateur furtif de 2.0.1.005 : vitesse ×1,5 (Deep Wounder), aucun pour le Meteor Fist.

- [technique] Sprite de 2.0.1.005 pour la hachette lancée (refait depuis) ; le poing et l'eau gardent les leurs (inchangés).
- [technique] « 500% damage to Amazon and Amazon Prime » (Deep Wounder) : ces boss n'existent pas dans le mod ; à faire
  avec eux.

### Lot du 05/12 (155) : Cranium Smasher et Contaminated Bile, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles CraniumSmasherProj/Explosive/Stealth, CraniumSMASH, ContaminatedBileFlask et
BileExplosion (refaits) portés ; multiplicateur furtif de 2.0.1.005 : dégâts ×1,75 (Cranium Smasher), aucun pour la
Contaminated Bile.

- [choix] Cranium Smasher furtive : « can pierce nine enemies » (page) ; 2.0.1.005 s'arrêtait à 4.
- [choix] Disque explosif : un lancer sur 5 au hasard à 125 % des dégâts (2.0.1.005 ; Calamity 2.2.2 alterne un sur deux).
- [technique] Explosion de bile : immunité locale de 9 images au lieu de l'immunité globale de 2.0.1.005 (même cadence,
  sans bloquer les autres armes). Sprite de 2.0.1.005 pour le flacon lancé.

### Lot du 05/12 (156) : Scourge of the Desert et Stormfront Razor, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles ScourgeoftheDesertProj, StormfrontRazorProjectile et Stormfrontspark (refaits)
portés ; multiplicateurs furtifs de 2.0.1.005 : aucun (Scourge of the Desert), dégâts ×1,1 et vitesse ×1,6 (Stormfront
Razor).

- [technique] Sprites de 2.0.1.005 pour le javelot et la dague lancés (refaits depuis ; la dague a 4 images).

### Lot du 06/12 (157) : Brackish Flask et Duststorm in a Bottle, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles BrackishFlaskProj, BrackishWater, BrackishWaterBlast, BrackishSpear(2) (retirés :
l'arme est devenue Whitewater en 2.1.0) et DuststormInABottleProj, DuststormCloud(Stealth) (refaits en 2.2.0) portés ;
multiplicateurs furtifs de 2.0.1.005 : dégâts ×0,85 (Brackish Flask), aucun (Duststorm in a Bottle).

- [choix] Brackish Flask : Venom et Poisoned 5 s pour le flacon, les jets et les nuages, 10 s pour la lance (page ; le
  code donnait 1,5 s et 3 s partout). La page ne parle pas de l'explosion d'eau au point d'impact du flacon : gardée
  comme dans le code, à 100 % des dégâts (les 8 jets et leurs nuages à 50 %, comme le dit la page).
- [technique] Lance d'Atlantis : code de 2.0.1.005 tel quel (IA « Vilethorn » de Terraria + IA propre), sprite de la
  lance d'Atlantis de Calamity (toujours là) ; flacon, jets et nuages de Duststorm avec les sprites de 2.0.1.005.
- [technique] Duststorm in a Bottle : l'arme actuelle se tient pour charger (`channel`, retiré en Full) et remet la
  furtivité à zéro tant que son projectile tenu n'existe pas (son HoldItem, qu'on ne peut pas sauter) : en Full, un
  ModPlayer compte une bouteille en vol juste avant ce test, la furtivité se recharge donc normalement.
- La Shock Grenade de la même liste était déjà portée (objet à part, 23/10) : rien à faire.

### Lot du 06/12 (158) : Slick Cane, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectile SlickCaneProjectile porté (l'arme est devenue la Walking Cane en 2.2.2, refaite) ;
aucun multiplicateur furtif. Pièces lâchées : valeur de l'ennemi / 15 à 35, 50 argent au plus, +1 à 3 or une fois sur
15 en frappe furtive (code de 2.0.1.005, que résume la page).

- [technique] La canne reste une lance « Ghastly Glaive » de Calamity (`BaseSpearProjectile`, toujours là) ; sprites de
  2.0.1.005 (deux sens). Le bonus de vitesse de la Walking Cane (+20 %, ajouté par Calamity quand on la tient) est retiré
  en Full.
- [choix] Le Bandit la vend 25 or en Hardmode (page du Bandit) **dans les deux modes** : en Calamity++, c'est la Walking
  Cane sous le nom du wiki (ajout, son butin de Deerclops reste).

### Lot du 06/12 (159) : Equanimity, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles EquanimityProj, EquanimityLightShard, EquanimityDarkShard (refaits) portés ;
aucun multiplicateur furtif.

- [choix] Éclats de l'aller à 10 % des dégâts (la page et le code) ; éclats d'ombre du retour à 15 % comme dans le code
  (la page ne chiffre que les premiers).
- [technique] Sprites de 2.0.1.005 (disque et éclats, refaits depuis).

### Lot du 06/12 (160) : Profaned Partisan, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles ProfanedPartisanProj et ProfanedPartisanSpear (refaits) portés, explosion
PartisanExplosion recopiée ; aucun multiplicateur furtif.

- [choix] La lance traverse 5 ennemis (page : « after piercing 5 enemies » ; 9 dans le code) ; Holy Flames 3 s pour tous
  les projectiles (page ; l'explosion donnait 2 s, d'où sa copie au lieu de celle de Calamity).
- [technique] Sprite de la lance de 2.0.1.005 (refait) ; petites lances avec le sprite de Calamity (inchangé).

### Lot du 06/12 (161) : Shard of Antumbra, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectile AntumbraShardProjectile (refait) porté, étoiles EmpyreanStellarDetritus de
Calamity (toujours là) ; multiplicateur furtif de 2.0.1.005 : dégâts ×1,5. En Full, l'arme redevient consommable (pile
de 9999 de la page ; 999 dans le code de l'époque), récupérée une fois sur deux comme le dit la page.

- [technique] Sprite de l'arme inchangé depuis 2.0.1.005 : celui de Calamity.

### Lot du 06/12 (162) : Sealed Singularity, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles SealedSingularityProj, SealedSingularityBlackhole, SealedSingularityGore (refaits)
portés ; multiplicateur furtif de 2.0.1.005 : dégâts ×0,72. Durées de la page (5 s, 8 s en frappe furtive) = celles du
code.

- [technique] Sprites de Calamity, inchangés depuis 2.0.1.005. Comme pour le Duststorm in a Bottle, l'arme actuelle se
  charge (`channel`, retiré en Full) et remet la furtivité à zéro sans son projectile tenu : même contournement.

### Lot du 06/12 (163) : Phantasmal Ruin, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles PhantasmalRuinProj (refait), PhantasmalRuinGhost (retiré) et LostSoulFriendly
portés ; PhantasmalSoul de Calamity réutilisé (seul écart : traque après 35 images au lieu de 40). Multiplicateur
furtif de 2.0.1.005 : dégâts ×1,22. Chiffres de la page (âmes 25 %, esprits 10 %, 4 esprits) = ceux du code (chaque
paire d'esprits apparaît à 50 % : 0 à 4 en pratique).

- [technique] La lance utilise l'ancien sprite de l'arme (celui de Calamity a changé) ; le clone, l'ancien sprite du
  PhantasmalRuinGhost. Les âmes perdues de Calamity traversent désormais les blocs : la nôtre s'y arrête, comme dans
  2.0.1.005 et la vidéo de la page.
- La « cadence plus rapide » des clones (page) : même intervalle que les âmes dans le code (13 images), mais les clones
  vont 5 fois plus vite ; pas d'autre changement.

### Lot du 06/12 (164) : Supernova, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles SupernovaBomb, SupernovaBoom (refaits), SupernovaHoming, SupernovaSpike (retirés)
portés ; multiplicateur furtif de 2.0.1.005 : dégâts ×1,08. Chiffres de la page (pointes 60 %, énergies 50 %, 6
énergies, durées des débuffs) = ceux du code ; « trois pointes » : 3 ou 4 dans le code (gardé).

- [technique] Bombe et explosion : anciens sprites (ceux de Calamity ont changé) ; pointes : sprite de la Ballistic
  Poison Bomb. Couleur des pointes : arc-en-ciel calculé (`hslToRgb`) au lieu de l'outil interne de Calamity, même rendu.
  Débuffs Exo de 2.0.1.005 (Exo Freeze : notre buff, Calamity l'a retiré).
- [technique] L'arme actuelle se charge (`channel`, retiré en Full), remet la furtivité à zéro sans son projectile tenu
  (même contournement que le Duststorm in a Bottle) et a un clic droit (bloqué en Full : `CanUseItem`).

### Lot du 06/12 (165) : Eclipse's Fall, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. Projectiles EclipsesFallMain, EclipsesStealth, EclipsesSmol (retirés en 2.2.0) portés ; pas
de multiplicateur furtif en 2.0.1.005. Chiffres de la page (3 à 5 lances, 32 à 56 %, recul 70 à 100 %, 10 s, 22 %) =
ceux du code.

- [technique] Anciens sprites de l'arme et de la petite lance (celui de l'arme a changé). Collage : copie interne de
  `StickyProjAI` / `ModifyHitNPCSticky` (`LegacySticky`, lot 136).
- [choix] Les petites lances ne visent pas un ennemi caché derrière des blocs (page et légende de la vidéo) ; le code
  de 2.0.1.005 les faisait viser à travers.
- « toutes les 1/12 s » (page) : 8 à 13 images dans le code (≈ 1/6 s), alternativement 1 et 2 lances ; gardé.

### Lot du 06/12 (166) : Dynamic Pursuer, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Même règle que le lot 151. DynamicPursuerProjectile de 2.0.1.005 porté (Calamity l'a retouché : vitesses de retour,
cadences, éclairs à 40 %, lasers pendant les ricochets, frappe une fois toutes les 160 images) ; multiplicateurs furtifs
de 2.0.1.005 : dégâts ×0,15, vitesse ×1,2. Éclairs et lasers : projectiles actuels de Calamity (seuls la traînée, la
durée et le temps entre deux coups des lasers ont changé), plus la zone d'effet de 60 px des éclairs à leur disparition
(2.0.1.005 et page, `LegacyDynamicPursuerBolts`, pour les seuls éclairs de notre disque).

- [technique] L'arme de 2.0.1.005 utilisait la charge de l'arsenal de Draedon (320) ; la page n'en parle pas (« non
  consumable ») et l'arme actuelle n'en a plus : pas de charge.
- Pourcentages furtifs de la page (éclairs 3 %, lasers 3,6 %, disque et explosion 12 %) : environ ceux du code (15 % des
  dégâts × 25 % / 30 %) ; on garde le code.

### Lot du 06/12 (167) : Elephant Killer, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesRogue.cs`)

Page : arme sans classe de la famille du Magnum (Magnum Rounds, 3 tirs par combat de boss) ; Calamity en a fait une arme
Rogue lancée qui tire au clic droit. En Full Fandom, l'objet de Calamity devient un pistolet comme notre Magnum et
notre Lightning Hawk (lot du 31/10, `FiniteUseGun`) : classe par défaut, Magnum Rounds, critique fixe de 66 %, même
compteur de tirs ; Calamity++ garde l'arme actuelle (stats : `{{mode}}` de la page).

- [technique] Le tir est celui de la munition ; `Item.shoot` reste une balle ordinaire jamais tirée, parce que l'arme
  actuelle refuse de servir tant qu'un de ses projectiles `Item.shoot` est en vol. Clic droit bloqué (`CanUseItem`).
- L'Arms Dealer vend les Magnum Rounds quand on a l'Elephant Killer (page des Magnum Rounds, note de version 1.5.0.001),
  en Full Fandom seulement (en Calamity++, l'arme n'en tire pas).

### Lot du 06/12 (168) : Abyss Blade et Depth Crusher, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

Même règle que les autres refontes (lot 133), pour la mêlée (nouveau fichier). Calamity 2.0.4.001 en a fait des armes
lancées qui ricochent ; la page décrit les versions de 2.0.1.005 : épée à tridents (DepthOrb porté) et marteau.

- [choix] Trident à 67 % des dégâts (page) au lieu de 75 % (code de 2.0.1.005).
- [technique] Sprites des armes inchangés ; trident : ancien sprite du DepthOrb. Vitesse du Depth Crusher : `use` de la
  page (21) pour `useTime` et `useAnimation` (`toolspeed = 22` de la page ignoré ; 17/22 dans le code).
- [technique] Débuff annoncé par l'infobulle de Calamity (`ExtraDebuffTooltip_Enemy`) : Crush Depth au lieu de Riptide
  pour le Depth Crusher en Full Fandom (réglé au chargement : le changement de mode recharge le mod).

### Lot du 06/12 (169) : Basher, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

Calamity 2.1.0 en a fait une massue tenue (projectile `BasherHoldout`, clic droit pour frapper plus fort) ; la page
décrit l'épée de 2.0.1.005 : balancée, Irradiated 5 s, mêlée ordinaire (Calamity : True Melee), taille 1,05.

- [technique] L'arme actuelle refuse toute utilisation (`CanUseItem => false`) : crochet MonoMod sur sa méthode
  (`MonoModHooks.Add`), qui l'autorise en Full Fandom. Calamity fait apparaître le projectile tenu dès qu'on tient l'arme
  (`CalamityPlayer.PostUpdateMiscEffects`) : on en compte un plus tôt (`PostUpdateEquips`) pour qu'il ne vienne pas.
- Grand Dad (même mécanisme) : page historique (« was », absent de 2.0.1.005), laissé de côté.

### Lot du 06/12 (170) : Fallen Paladin's Hammer et Galaxy Smasher, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

Calamity (2.0.3.001 et après) en a fait des marteaux lourds qui ralentissent et invoquent un marteau spectral ; les
pages décrivent les marteaux-boomerangs de 2.0.1.005 (projectiles portés, base commune `LegacyReturningHammer`).

- [choix] Galaxy Smasher : 5 lasers et God Slayer Inferno 8 s (page) au lieu de 3 et 4 s (code de 2.0.1.005).
- [technique] Explosion (`FuckYou`) et lasers (`NebulaShot`) : projectiles actuels de Calamity, qui n'infligent plus les
  débuffs de 2.0.1.005 (On Fire! 3 s ; On Fire! 3 s et Frostburn 1,5 s) : ajoutés par `LegacyHitDebuffs` quand nos
  marteaux les lancent. Les lasers actuels infligent en plus God Slayer Inferno 1,5 s (gardé, sans effet face aux 8 s
  du marteau).
- [technique] Fallen Paladin's Hammer : sprite de Calamity (inchangé) ; Galaxy Smasher : ancien sprite (changé depuis).

### Lot du 06/12 (171) : Feralthorn Claymore et Mantis Claws, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Feralthorn Claymore : épée inchangée, mais Calamity lance une épine depuis l'ennemi au lieu des deux piliers d'épines
  de 2.0.1.005 qui sortent du sol près du joueur (page). [technique] Le coup de l'arme actuelle est sauté en Full Fandom
  par un crochet MonoMod (`OnHitNPC` / `OnHitPvp`), nos piliers (ThornBase / ThornTip portés, sprites de Calamity) et le
  Venom 5 s le remplacent. Dégâts des piliers : 25 % des dégâts infligés (code).
- Mantis Claws : Calamity 2.1.0 en a fait des griffes tenues (entailles, Heavy Bleeding, clic droit) ; page : griffes
  qu'on balance avec une explosion visuelle sans dégâts. Clic droit bloqué ; débuff annoncé (Heavy Bleeding) retiré.

### Lot du 06/12 (172) : Greentide et Hellkite, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Greentide : Calamity tire des dents en éventail au clic et fait apparaître des rangées de dents autour de la cible ;
  page : épée dont les coups font tomber des dents du ciel vers le curseur (GreenWater porté). [choix] Poisoned et Venom
  5 s (page) au lieu de 3 s et 1,5 s (code). Dégâts de chaque dent : ceux de l'arme (code). [technique] Coup de l'arme
  actuelle sauté par crochet MonoMod comme la Feralthorn Claymore ; débuffs annoncés : Poisoned et Venom.
- Hellkite : Calamity 2.1.0 en a fait une épée tenue (va-et-vient, clic droit) ; page : grande épée balancée, geyser de
  flammes sur l'ennemi (`ApplyDamageToNPC`, 100 % des dégâts de base, sans critique, code et page), On Fire! 5 s.
  [technique] Sprite actuel de Calamity (refait depuis 2.0.1.005), comme pour les autres objets refaits : seuls les
  projectiles reprennent l'ancien sprite.

### Lot du 06/12 (173) : Mirror Blade, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Calamity en a fait une épée tenue dont les coups font naître jusqu'à 10 éclats en orbite (bouclier au clic droit,
  Nightwither) ; page : épée balancée qui tire des « mirror » projectiles qui « se déplacent selon les mouvements du
  joueur », et dont les dégâts deviennent base + dégâts de contact de l'ennemi frappé (750 au plus). Code de 2.0.1.005
  porté (MirrorBlast → `LegacyMirrorBlast`, ancien sprite). [choix] L'éclat s'incurve vers son propriétaire (le joueur le
  plus proche en 2.0.1.005 : identique en solo). [technique] Base = dégâts de l'objet après WikiStats (180) ; la valeur
  reste jusqu'au coup suivant ou au rechargement (comme en 2.0.1.005, qui modifiait `Item.damage`). Infobulle « Maj » et
  texte d'ambiance de l'arme actuelle retirés (absents de la page) ; sprite de l'objet actuel.

### Lot du 06/12 (174) : Forbidden Oathblade, True Forbidden Oathblade, Devil's Devastation, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Calamity en a fait des lames lancées qui s'empalent, avec une posture « Kill Mode » au clic droit ; pages : épées
  balancées qui tirent des faux démoniaques (et des fourches pour le Devil's Devastation), explosions d'ombre sur coup
  critique, On Fire! et Shadowflame. Code de 2.0.1.005 porté : `LegacyForbiddenScythe` (sprite resté dans Calamity),
  `LegacyOathblade` et `LegacyDemonBlast` (anciens sprites). Durées des débuffs : celles des pages (= code).
- [choix] Explosion critique : Forbidden Oathblade 2 x dégâts de l'arme avec bonus de mêlée (code ; la page ne dit rien) ;
  True Forbidden Oathblade 2 x et Devil's Devastation 4 x les dégâts de base, non modifiables (pages, alors que le code
  prenait les dégâts du joueur).
- [choix] Devil's Devastation : trois fourches par coup (« three pitchforks », page) au lieu de neuf (trois par rangée
  dans le code). Bonus de vitesse de mêlée à 33 % de 2.0.1.005 non repris (absent de l'infobulle de la page).
- [choix] Chance de critique de l'objet ramenée à 0 (21/31/41 chez Calamity, rien dans les infobox ni en 2.0.1.005).
- [technique] HoldItem (posture) et CanUseItem (refus pendant la posture) des armes actuelles sautés par crochets MonoMod
  en Full Fandom. JcJ : Shadowflame de Calamity et On Fire!, sans effet critique (pas de critique en JcJ dans 1.4.4).

### Lot du 06/12 (175) : Gilded Proboscis, Insidious Impaler, Lacerator, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Gilded Proboscis : Calamity en a fait une épée tenue à clic droit (Vermillion Flux) ; page : lance qui soigne 1 PV par
  coup. Lance de 2.0.1.005 portée (`LegacyGildedProboscis`, sprite resté dans Calamity), classe True Melee (2.2.2 :
  True Melee sans vitesse). [technique] Ligne « dégâts critiques » de Calamity masquée en Full Fandom.
- Insidious Impaler : Calamity lance désormais le harpon (nuages toxiques) ; page Full Fandom : vitesse 5, infobulle
  « Fires a harpoon that sticks to enemies and explodes » = lance de 2.0.1.005 qui lance un harpon collant et explosif
  (`LegacyInsidiousImpaler`, ancien sprite ; `LegacyInsidiousHarpoon`). [choix] Sulphuric Poisoning et Venom 6 s sur la
  lance et le harpon (page) au lieu de 3 s (lance) et 2 s / 1 s (harpon) dans le code ; pas de nuages (la prose de la
  page décrit l'arme actuelle, l'infobulle et les chiffres Full Fandom l'ancienne).
- Lacerator : Calamity a ajouté la scie de sang (Laceration) et les orbes de soin ; page : yoyo « sans projectile »,
  « +2 life regeneration » par coup, remis à zéro quand on est touché = code de 2.0.1.005 (`lifeRegenTime += 2`, le
  compteur de régénération naturelle). Yoyo de 2.0.1.005 porté (`LegacyLaceratorYoyo`, sprite resté dans Calamity).

### Lot du 06/12 (176) : Greatsword of Judgement, Greatsword of Blah, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Calamity en a fait de grandes épées à coup ralenti qui tirent une vague pendant le coup (étoiles / rayons du ciel au
  premier coup porté, Elemental Mix pour l'Orderbringer) ; pages : épées qui tirent une orbe blanche (Judgement) ou une
  épée arc-en-ciel (Blah), avec orbes latérales et pluie à leur disparition. Code de 2.0.1.005 porté (`LegacyJudgementOrb`,
  `LegacyJudgementBlah` avec son ancien sprite, orbes, nuages et pluies invisibles à traînée de poussière).
- [technique] UseItemHitbox, CanHitNPC, MeleeEffects et OnHitNPC des armes actuelles sautés par crochets MonoMod en Full
  Fandom (UseAnimation et ModifyItemScale, sans effet visible, laissés). Les pages décrivent la pluie « toutes les 1/10 s » :
  le code en fait tomber une toutes les 13 images, gardé.

### Lot du 06/12 (177) : Crescent Moon, Evil Smasher, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Crescent Moon : Calamity a refait son fléau (vagues de lunes, constellation de Scorpius) ; page : fléau façon Solar
  Eruption qui laisse des lunes chercheuses = code de 2.0.1.005 porté (`LegacyCrescentMoonFlail`, `LegacyCrescentMoonProj`,
  sprites restés dans Calamity), avec sa base de fléau retirée depuis (`Content/Legacy/Projectiles/BaseProjectiles/
  LegacyWhipProjectile.cs`, BaseWhipProjectile de 2.0.1.005). [choix] Lunes à 40 % des dégâts (page) au lieu de 18 % (code).
- Evil Smasher : Calamity en a fait un coup chargé tenu (Smashed Evil, toutes classes) obtenu en sacrifiant un Pwnhammer ;
  page : arme balancée à crans (+10 % dégâts / vitesse / recul par ennemi tué, 10 au plus, remis à zéro en changeant
  d'objet, -1 quand on est touché), obtenue en brisant 3 autels = code de 2.0.1.005 (crans dans
  `FullFandomRefontesMeleePlayer`, perdus aussi à la mort ; un autel sur trois en Hardmode via `FullFandomEvilSmasherAltar`).
  [choix] Le sacrifice du Pwnhammer de 2.2.2 reste possible en Full Fandom (la page ne l'interdit pas, et il ne gêne pas).

### Lot du 06/12 (178) : Excelsus, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Calamity l'a renommée Maw of Infinity et en a fait une épée tenue (God Slayer Inferno) ; page : épée balancée qui lance
  trois lames tournoyantes et fait jaillir une fontaine de cinq lasers sur l'ennemi frappé = code de 2.0.1.005 porté
  (`LegacyExcelsusMain/Blue/Pink` avec anciens sprites et halos, `LegacyLaserFountain` qui tire des NebulaShot de Calamity).
- [choix] Débuffs de l'infobox (= code : On Fire! 3 s / Frostburn 1,5 s pour la lame principale, Frostburn 3 s pour la
  bleue, On Fire! 4 s pour la rose) plutôt que la prose (« Frostburn pendant 10 s » pour tous). Lasers à 350 dégâts de base
  avec bonus de mêlée (code).

### Lot du 06/12 (179) : Neptune's Bounty, Oblivion, Pandemic, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Neptune's Bounty : Calamity en a fait un trident lancé (Hadopelagic Pressure) ; page : épée balancée qui tire un trident
  semant de petits tridents chercheurs qui explosent en eau = code de 2.0.1.005 porté (`LegacyNeptuneOrb`,
  `LegacyDepthOrb2`, sprite du trident de l'Abyss Blade comme en 2.0.1.005). Crush Depth 5 s (épée) / 3 s (tridents).
- Oblivion et Pandemic : Calamity a refait leurs yoyos ; pages : yoyos qui tirent des lasers de soufre (50 %) / des Plague
  Seekers (75 %) sur les ennemis proches = code de 2.0.1.005 porté (`LegacyOblivionYoyo` et `LegacyBrimstoneLaserFriendly`
  avec l'ancien sprite du laser, `LegacyPandemicYoyo` qui lance le PlagueSeeker toujours présent dans Calamity).
  [technique] Le temps de recharge de l'Oblivion de 2.2.2 (oblivionCooldown) n'est jamais déclenché par l'ancien yoyo.

### Lot du 06/12 (180) : The Mutilator, The Obliterator, Tumbleweed, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- The Mutilator : Calamity en a fait une épée tenue à jauge (Laceration) ; page : épée balancée, « bloodsplosion » qui fait
  tomber des cœurs sur un ennemi sous 20 % de vie = code de 2.0.1.005 (1 ou 2 cœurs, pendant un boss 1 cœur une fois sur
  deux ; pas sur les ennemis qui ne soignent pas). La jauge de 2.2.2 ne se remplit jamais (elle venait de l'épée tenue).
- The Obliterator : yoyo de 2.0.1.005 porté (`LegacyObliteratorYoyo` : lasers NebulaShot à 50 % par ses quatre coins,
  boss visés 5 fois plus souvent), au lieu de celui de 2.2.2 (God Slayer Inferno).
- Tumbleweed : fléau de 2.0.1.005 porté (`LegacyTumbleweedFlail`, ancien sprite ; `LegacyTumbleweedRolling`) au lieu de la
  masse de 2.2.2. [technique] Multiplicateur de dégâts affichés x2 de la masse remis à 1 ; le buisson roulant n'a pas de
  gravité et disparaît sur un bloc (le code de rebond de 2.0.1.005 ne se déclenchait jamais) ; immunité locale de 5 images
  au lieu de `target.immune[owner] = 5`.

### Lot du 06/12 (181) : Tyrant Yharim's Ultisword, True Tyrant's Ultisword, versions 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontesMelee.cs`)

- Blighted Cleaver / Defiled Greatsword de Calamity (renommés). Calamity 2.2.2 : vagues tirées depuis le joueur, Venom et
  Hellfire. Pages : une lame chercheuse (Blazing Phantom Blade) / une lame au hasard parmi trois, Poisoned 5 s et Venom
  2,5 s = code de 2.0.1.005 (lames portées : `LegacyBlazingPhantomBlade`, `LegacyHyperBlade`, `LegacySunlightBlade`,
  anciens sprites ; une mise à jour de plus pour celles de la True). Débuffs, poussière et Shoot de 2.2.2 sautés
  (MonoMod). Tyrant's Fury (50 %) : déjà en place dans les deux modes (`TyrantsFury.cs`).
- [choix] Les lames ne poursuivent pas un ennemi derrière un mur (page de la True Tyrant's Ultisword) alors que le vieux
  code les faisait chercher à travers les blocs.
- [choix] On Fire! de la Blazing Phantom Blade : 2 s tirée par la Tyrant Yharim's Ultisword (sa page), 3 s par la True
  (sa page, et le vieux code pour les deux).

### Lot du 06/12 (182) : Starmada, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

- Calamity 2.1.0 en a fait un fusil tenu à deux tirs (étoiles en éventail, salve courte au clic droit, bonus de cadence).
  Page : barrage de cinq étoiles au hasard, de plus en plus rapide (anneau de particules au maximum, ~10 s) = code de
  2.0.1.005 (`LegacyStarmadaGun` : cadence de 27 à 15 images, un cran toutes les 1,5 s ; projectiles portés
  `LegacyPlasmaBlast`/`LegacyPlasmaExplosion`, `LegacyAstralStar`, `LegacyGalacticaComet` avec leurs anciens sprites ;
  `FallenStarProj` de la Star Cannon EX réutilisé ; étoile de la Starfury de Terraria). Tous à un seul coup, 5 s.
- [technique] Le fusil tenu de Calamity (créé dès qu'on tient l'arme) est bloqué et le `CanUseItem` du Starmada actuel
  (toujours faux) sauté par MonoMod en Full Fandom. Infobulle de la page.
- [choix] Comète : Frostburn et On Fire! 5 s (page du Starmada) au lieu de Holy Flames 3 s (vieux code).

### Lot du 06/12 (183) : Photoviscerator, version 2.0.1.005 en Full Fandom (`Common/Legacy/FullFandomRefontes.cs`)

- Calamity en a fait un rayon tenu (Miracle Blight). Page : flammes Exo, bombes de lumière en étincelles chercheuses,
  fusées collantes au clic droit = code de 2.0.1.005 (`LegacyPhotoviscerator1206.cs` : `LegacyExoFire`, `LegacyExoLight`,
  `LegacyExoSpark` avec son ancien sprite, `LegacyExoFlareCluster`, `LegacyExoFlare`). Temps fixes 2/10 et 27 images,
  90 % de chances de ne pas consommer de gel ; débuffs Exo (Exo Freeze de `Content/Buffs/ExoFreeze.cs`).
- [choix] Bombes de lumière : deux, une fois sur huit par tir (page : « 12.5% chance per set ») au lieu du dernier tir de
  chaque utilisation (vieux code, une fois sur cinq).
- [technique] Exo Freeze seulement sur les PNJ (notre débuff n'agit pas sur les joueurs) ; les fusées sont créées par le
  propriétaire seul (le vieux code les créait sur chaque client) ; étincelles toujours absentes en multijoueur (page,
  vieux code). `CanConsumeAmmo` de l'arme actuelle sauté par MonoMod.

### Antlion Bar (03/12)

- [choix] La page dit « 25 Antlion Ore au Glass Kiln » mais aucun registre ne contient la recette : ajoutée à notre wiki
  (`wiki/Main/Recipes_Glass Kiln_register.txt`, nouveau registre). [technique] `gen_items.py` prend aussi les barres
  fabriquées sans image posée (matériau qui ne se pose pas).
- Steam Geyser : tuile de Calamity (`Tiles/Abyss/SteamGeyser`), déjà dans le jeu. Field Generator : page historique
  sans source ni recette, laissé de côté. Primordial Ore : avec le Caelus. Darksand, Skylac Crystal, Reinforced
  Acidplate/Noctiplate : faits le 11/12 (pages inventées marquées « old content », voir « Blocs inventés marqués old
  content »).

### Armes du 03/12 (`Content/Items/Weapons/Lot1203/WeaponsLot1203.cs`)

Li'l Mine (The Plaguebringer Goliath, butin de la page), Bundle o' Bones (Shadow Chests), Pine's Penetrator (vendu par The
General). Valeurs des infobox ; les deux modes.

- [choix] Li'l Mine : mine posée 30 s au plus, 10 par joueur (la plus vieille saute) ; explosion de 4 blocs, Plague 3 s.
- [choix] Bundle o' Bones : 4 os restent 3 s après la grappe ; 1 Shadow Chest sur 3 en contient 15 à 30 (mondes neufs).
- [technique] Pine's Penetrator : copie de la Christmas Tree Sword (la page dit « identique »), stats de l'infobox.
- **Monstro** (boss) : laissé de côté — personnage de The Binding of Isaac, pas recréé.
- **The Sludge** : plus tard (biome The Swamp, objet d'invocation et butin sans page).

### Meubles du 03/12 (`Content/Tiles/Furniture/FurnitureLot1203.cs`)

- **Condenser** : station 2 × 4 (image posée du wiki). [choix] La page n'a pas de recette : 8 Any Iron Bar, 5 Glass,
  1 Bottle à l'Iron Anvil, ajoutée à `wiki/Main/Recipes_Iron Anvil_register.txt`. Débloque les recettes de
  `Recipes/Condenser` (Condensed Acid...).
- **Plague Torch** : recette du wiki (3 Torch + 1 Plague Cell Canister → 3) ; lumière vert citron, étincelles vertes.
  [technique] Tuile = torche du jeu teintée (pas d'image posée sur le wiki).
- **Astral Effigy / Hallow Effigy** : effets de la page ; [choix] « joueurs proches » = l'effigie est à l'écran.
  Source (sanctuaires de l'Astral Infection et du Hallow) pas encore générée : TODO.
- Laissés de côté : Strange Meteorite (événement de l'Astral Infection, Astro Slime), Forgotten Chest (centre du Sunken
  Sea, Sea-Imbued Key), Emergency Door (Collector), Anomaly 109 (Monstro, référence à The Binding of Isaac).

### The Verboten One (03/12, `Content/Items/Accessories/Lot1203/TheVerbotenOne.cs`)

- « Provides all effects of its ingredients » : les coverings de sa recette du wiki (The Godfather, Exotic Beacon, Core of
  the Blood God, Zenith Arcanum, Asgardian Aegis, Rampart of Deities, Calamity, Draedon's Heart...) donnent leurs effets et
  leur défense. Recette du wiki (Shadowspec Bar, 22 Hornet Round...). Ne se porte pas avec l'Aegis Core (Notes).
- [choix] La très longue liste de la page (+105 % de dégâts, 120 défense, portails, cibles rouges, éclairs à 40 000...)
  est prise comme le total de ses ingrédients : pas d'effets en plus. Une liste d'effets propres pourra venir ensuite si
  tu le souhaites.
- [choix] Effets seulement en Revengeance (modèle « Revengeance mode only »).
- [technique] Ingrédients introuvables en jeu (pas de page : Thrower's Gauntlet, Spy's Lootbox selon les noms) : sautés.

### Agent (03/12, `Content/NPCs/Agent/Agent.cs`)

Page : vient une nuit près de The Codebreaker quand il a le Long Ranged Sensor Array (5 % à 20 h, 10 % en Blood Moon,
pas pendant un autre événement), repart à 2 h ; pas un PNJ de la ville ; « Receive Items » : meilleur harpon possible
(Harpoon → Dualpoon → Triploon → Twentloon → Twenty-Twloon) + un autre objet de la liste (Portabulb, Ocram's Razor,
Picksaw, Eidolon Tablet selon les conditions) ; noms et répliques de la page.

- [choix] Une fois par visite et par joueur (réplique inventée « You already got your share tonight » sinon).
- [choix] Se défend avec un javelot toutes les 1,5 s (30, 80 après la Moon Lord, 150 après les Exo Mechs) : les harpons
  du mod sont attachés à un joueur.
- [choix] Message à son arrivée « Someone is watching the Codebreaker... ».
- [technique] Image fixe du wiki répétée sur les 25 images (comme le Sloome).
- Arc (Neco-Arc de Tsukihime) et The Turtle (Mikey des vidéos de Maizen), Collector (Dead Cells) : personnages d'autres
  œuvres, pas recréés.
- Les deux modes.

### Rampart of Deicide (03/12, `Content/Items/Accessories/Lot1203/RampartofDeicide.cs`)

Effets de la page (Revengeance) : 25 défense, 10 % de DR, pas de recul, +0,5 s d'invincibilité, +50 % de DR 0,5 s après
une invincibilité (10 % de moins par coup d'affilée, remis à zéro après 1 s sans coup), 3 à 5 Little Blood Demons au coup
(2 boules de feu de 350 chacun, moyenne des bonus de classe, cherchent, traversent les blocs, sans critique), auras
(ovale 12 × 5 blocs : -15 défense ; cercle de 5 blocs : -40), démon de chair et de sang (valeurs de la page), clic
(explosion de 50, 4 blocs, Hemophilia +2 s jusqu'à 20 s), Rage et Adrenaline 3 fois plus lentes. Recette du wiki. Rareté
« C2 » → 0.

- [choix] Démon : au-dessus du curseur ; poings toutes les 1 s (0,5 s en Rage), à vue seulement ; sang : saisit les ennemis
  dans les auras (7 au plus, sans limite en Adrenaline), 200/s (450 toutes les 0,5 s en Adrenaline) ; « soigne 5 % de la
  saisie » ; « -4 % de DR » enlevé à la DR de Calamity, à chaque coup.
- [choix] Rage 3 fois plus lente : chaque gain de Rage (sauf les poings) est réduit des deux tiers ; Adrenaline : temps
  de charge ×3 (`AdrenalineChargeTime`).
- **Pas fait** : la refonte des jauges en sections (Gael skulls, éclairs, etc.) et la remise à zéro à l'équipement ; à
  faire si tu veux tout le texte de la page.
- [choix] Clic gauche, au plus toutes les 0,5 s (comme les autres coverings à clic).
- Les deux modes.

### Quantum Flahium Militia Device (03/12, `Content/Items/Accessories/Lot1203/QuantumFlahiumMilitiaDevice.cs`)

Page : effets du Phantomic Soul Artifact et de la Nucleogenesis, +6 sbires, +3 tourelles, +55 % de dégâts d'invocation,
recul des sbires +167 %, portée des fouets +50 %, vitesse +25 %, Flahmes 3 s sur les coups des sbires. Recette du wiki.

- [choix] Les +55 % comptent les 15 % de la Nucleogenesis ; recul +167 % (au lieu des +300 % de la Nucleogenesis).
- [choix] « 10 % de critique quand un fouet a marqué l'ennemi » : quand l'ennemi est la cible désignée des sbires.
- Étincelles à 120 : celles de la Nucleogenesis de Calamity, telles quelles.
- Les deux modes.

### Aquatic Shardstone (03/12, `Content/Items/Accessories/Lot1203/AquaticShardstone.cs`)

Page : les dégâts à distance font grossir une ombre dans l'ennemi, qui jaillit à sa mort (+15 %) ou après 1 s sans coup
(boss et mini-boss : dès 2 % de leurs PV max) ; charges à 33 % de sa « vie » (= dégâts accumulés), sans critique, 4 au
plus ; touché : ombre forte (150 % des dégâts reçus) près du joueur, lasers à 50 % qui traversent 3 ennemis, charge à
100 % les ennemis proches, 2 au plus. Butin de The Forbidden Lantern (page de l'objet).

- [choix] Les ennemis ne peuvent pas frapper les ombres (« vie », défense, DR de la page non utilisées) : une ombre
  disparaît après 3 charges, une ombre forte après 10 s ; une charge au plus toutes les 0,5 s.
- [choix] « Mini-boss » = ennemi de plus de 20 000 PV max.
- [choix] Ombre forte : charge les ennemis à moins de 10 blocs du joueur ; laser toutes les 40 images.
- Les deux modes.

### Ceasing Void (03/12, `Content/NPCs/CeasingVoid/CeasingVoid.cs`)

Boss de sa page : appelé par le Kos Fragment dans le Donjon (le Kos Fragment y appelait jusqu'ici le Ceaseless Void de
Calamity, [choix] du 20/11 : corrigé, la page du Ceasing Void le dit), roule vers le joueur en accélérant jusqu'à percuter
un mur, saute à sa hauteur ; 123 648 PV, 10 défense, 80 % de DR, 1 dégât de contact + Distorted 1 s (le debuff Distorted
de Terraria, redirection du wiki). Butin de l'infobox (WikiLoot ; Concentration Staff, The Unchanging, masque, trophée et sac
n'ont pas de page).

- [choix] Accélération 0,15 par image jusqu'à 24 px/image ; un mur percuté au-dessus de 10 l'arrête net ; saut calculé
  pour atteindre la hauteur du joueur (au plus 22).
- [choix] Image du wiki tournée comme une roue (le wiki n'a qu'une image).
- [choix, à valider] Taming : le faire percuter 20 murs à pleine course (10 en Calamity++).
- Pas fait : les règles de la graine « For the Worthy » (vandalisme manifeste : 123 456 789 PV, ×10 par coup), les
  résistances aux projectiles perçants et grenades.
- Les deux modes.

### Sigmund (03/12, `Content/NPCs/Sigmund/Sigmund.cs`)

Boss de sa page : appelé par le Kos Fragment dans l'Underworld (au lieu de Signus de Calamity jusqu'ici, comme pour le
Ceasing Void) ; marche vers le joueur et saute pour l'atteindre ; contact : Whispering Death 7 s ; 297 000 / 475 200 /
570 240 PV, 60 défense ; immunités de la page ; Steel Kunai à 90 %. Butin de l'infobox (Nether, Steel Kunai, Ever Ink...).

- [choix] 150 dégâts de contact (pas dans la page) ; vitesse 6 ; Death = valeur Revengeance.
- [choix] Les sons de la page (téléportation, mines, faux) n'ont pas de comportement décrit : pas faits.
- [choix] Image fixe du wiki ; icône de boss tirée de sa tête (pas d'icône de carte sur le wiki).
- [choix, à valider] Taming : rester 90 s à moins de 20 blocs de lui sans le frapper depuis 5 s (60 s en Calamity++).
- Le texte d'introduction de la page (vandalisé, insultant) n'est pas repris.
- Les deux modes.

### The Magnificent Lightning Avian = The Dragonfolly (03/12)

- « The Dragonfolly » redirige vers « The Magnificent Lightning Avian » : c'est le boss de Calamity renommé par le wiki.
  [technique] Le renommage global du glossaire aurait aussi changé les objets qui gardent leur page sous l'ancien nom
  (Dragonfolly Mask, Trophy, Relic, lore « The Dragonfolly ») : nouvelle section `nameOnly` de `tools/glossary.json`, qui
  ne renomme que les classes données (PNJ `Dragonfolly`, ancienne clé `Bumblefuck`).
- Son butin de la page (WikiLoot, additif) s'applique désormais au boss.

### Aether Valkyrie = Cloud Elemental (04/12, `Common/Renames/AetherValkyrie.cs`)

- **[choix]** La page « Aether Valkyrie » décrit le Cloud Elemental de Calamity sans le nommer : Trivia « ThiccWaifu »
  (son ancienne classe), mêmes 38 dégâts de contact, Eye of the Storm et apparition dans le ciel sous la pluie. Comme
  pour la Dragonfolly : le PNJ prend le nom de la page (`nameOnly`, avec la catégorie `NPCs.CloudElemental` pour ne pas
  renommer le buff Cloud Elemental ni la Cloud Elemental Banner / Soul, qui gardent leurs pages), ses stats (vie × 1,67),
  son butin et ses éléments viennent de la page ; l'ennemi générique « Aether Valkyrie » est retiré. Les deux modes.
  `docs/DIFF_FANDOM.md` le classait comme ennemi inventé.
- **[choix]** Invocation de la page : Torrential Tear utilisée à hauteur du ciel (pré-Hardmode compris), qu'elle lance ou
  arrête la pluie, s'il n'y en a pas déjà une. L'apparition naturelle de Calamity (Hardmode, ciel, pluie) reste ; le
  bonus après le Moon Lord (+37 % de vitesse, +24 % de cadence) n'est pas fait (l'IA reste celle de Calamity).
- **[technique]** `wiki_index.py` : deux classes de Calamity du même nom (le PNJ et le buff CloudElemental) gardaient la
  première trouvée ; le PNJ ou l'objet l'emporte désormais. Effet de bord : les stats de leur page s'appliquent enfin à
  Astral Ice, Ink Bomb, Nebulous Core, Sand Cloak et Universe Splitter (9 000 → 18 000 dégâts, règles habituelles de
  `gen_stats.py`), et la vie de The Magnificent Lightning Avian (× 1,06), qui passe de « nouveau » à « renommé ».

### Angry Dog = Rimehound, Wulfrum Pylon = Wulfrum Amplifier (04/12)

- **[choix]** Calamity a renommé ces deux PNJ en 2022 (`AngryDog` → `Rimehound` le 29/04, `WulfrumPylon` →
  `WulfrumAmplifier` le 11/09), avant 2.0.1.005 : `tools/calamity_renames.py`, qui part de 2.0.1.005, ne les voyait pas,
  et leurs pages faisaient des ennemis génériques en double. Le wiki garde partout l'ancien nom (Angry Dog Banner,
  « Angry Dog (Mount) / (buff) » de la Tundra Leash, Wulfrum Pylon Banner) : renommage global du glossaire
  (`renames`), les deux modes, comme Graydron. Butin et éléments de la page par les règles habituelles ; stats de
  Calamity gardées (`gen_stats.py` ignore les champs à deux valeurs « pre- / post-Cryogen » de l'Angry Dog, qui
  correspondent d'ailleurs aux deux paliers du code, et la vie de la Wulfrum Amplifier est conditionnelle dans le code).
- **[technique]** Wulfrum Excavator : invocation à la pioche, renforts en Expert et surcharge passent par la Wulfrum
  Amplifier de Calamity. Nos bannières « Angry Dog » et « Wulfrum Pylon » ne sont plus chargées (`Retired`) : celles de
  Calamity prennent le nom ; les entrées restent dans la liste pour garder le style des autres bannières posées.
- Repéré en cherchant les fichiers de PNJ renommés dans l'historique de Calamity avant 2.0.1.005 : le seul autre cas
  qui a une page est Astrageldon Slime (`AstrageldonSlime` → `AureusSpawn`, 2019), page historique laissée de côté.

### Chaotic Brick = Scoria Brick (04/12)

- **[choix]** Calamity a renommé `ChaoticBrick` / `ChaoticBrickWall` en `ScoriaBrick` / `ScoriaBrickWall` le 17/09/2022,
  avant 2.0.1.005 : le wiki les connaît sous l'ancien nom (« crafted with Scoria Ore and Stone Blocks »), et
  `gen_items.py` en faisait des objets en double. Renommage global du glossaire (`Scoria Brick (Wall)` → `Chaotic
  Brick (Wall)`), les deux modes ; recettes du wiki (Furnace, Work Bench) appliquées aux objets de Calamity, sprite de la
  page pour la brique (renommée : tous les modes), tuile et mur de Calamity. Les objets générés, leurs tuiles et leur mur
  disparaissent (un monde qui en contenait perd ces blocs). Trouvé avec la même recherche que l'Angry Dog (fichiers
  d'objets renommés avant 2.0.1.005) ; les autres cas étaient déjà des portages (The Reaper, Wulfrum Blade...).

### Spiked Crimson Slime Spawn = CrimsonSlimeSpawn2 (04/12, `Common/Renames/SpikedCrimsonSlimeSpawn.cs`)

- **[choix]** Le slime à piques du Crimulan Slime God existe dans Calamity (`CrimsonSlimeSpawn2`, piques vers le haut
  quand le joueur approche), mais sous le nom du Crimson Slime Spawn ordinaire (pas de clé de nom à lui) ; sa page en
  faisait un ennemi générique en double. Il prend le nom de la page (GlobalNPC `ModifyTypeName`), les deux modes ;
  alias de classe dans `glossary.json` → `npcAliases` pour les deux pages (éléments et butin de chacune sur le bon slime).
  Stats (23/12) : celles de la page en Full Fandom (160 / 320 PV, 45 de contact, 10 de défense) ; Calamity++ garde celles de
  Calamity (130 PV, 28, 6). Posées dans la classe : `gen_stats.py` ne voit pas ce PNJ.

### Devil of Vehemence (03/12, `Content/NPCs/Vehemence/`)

Boss de l'Epilogue de sa page : Vehement Prayer sacrifiée à l'Altar of the Accursed dans l'Underworld ; ailes et montures
coupées (Flight Curse, démonte) ; quitter l'Underworld tue ; 1 750 000 / 3 500 000 / 5 220 220 / 8 000 000 PV, 125
défense, 70 % de DR ; 10/12/15/20 Calamity Lanterns ; invulnérable à 90 % et 30 % tant que les lanternes ne sont pas
éteintes (30 % : Vehement Imps) ; éclairs dès 60 % ; attire le joueur à 15 % ; à 1 % se jette sur le joueur 15 s puis
explose ; Revengeance : ruées plus rapides qui tournent vers le joueur ; Death : 10 % plus rapide. Butin de la page
(Vehemence).

- [choix] Dégâts (la page dit « # ») : contact 400 (+ Brimstone Flames 3 s), projectiles 250/300/350/400.
- [choix] Attaques regroupées en 8 : sphère d'énergie qui suit puis éclate en éclairs (+ fléchettes des lanternes),
  rayons des lanternes en ligne au-dessus du joueur (+ rayon moyen du boss), boules de feu qui tournent, bombes en + ou X,
  hellblast en 8 tirs en spirale, attraction + onde de choc + bombes, Vehemence lancée qui éclate en crânes chercheurs,
  ruées (3 à 6) suivies d'une onde de choc. Une attaque toutes les 2,5 s.
- [choix] Lanternes : 1 % des PV du boss chacune ; « détruites », elles restent éteintes et reviennent à la phase
  suivante ; Vehement Imps : 20 000 PV, 200 au contact (image du Fire Imp teintée).
- Pas fait : auras mobiles, esprits errants, vrilles, blocs carbonisés attirés, arène qui se brise, explosion de tout
  l'écran (parade), réplique de la graine « Getfixedboi ».
- [choix] Vehement Prayer : utilisée à moins de 15 blocs d'un Altar of the Accursed, consommée à chaque combat. La page
  la dit fabricable sans recette : 5 Entropic Bar + 10 Ashes of Annihilation à l'Altar of the Accursed (ajoutée à
  `wiki/Main/Recipes_Altar of the Accursed_register.txt`).
- [choix, à valider] Taming : la toucher avec 5 Love Potions lancées (3 en Calamity++), d'après la page (« elle rougit »).
- Les deux modes.

### Winter Soldier armor (03/12, `Content/Items/Armor/WinterSoldierArmor.cs`)

Vendue par The General après la Moon Lord (1/2/1 platine). Visage 19 défense, +12 % de dégâts, +8 % de critique ;
Chestplate 28, +2 serviteurs, +12 %, +8 % ; Leggings 22, +12 % de vitesse, +12 % de dégâts et de critique. Rareté 11,
revente 35 or / 38 or / 35 or 25 argent. Ensemble : +20 % de réduction des dégâts, pas de pénalité d'invocateur de
Calamity, Armor Set Bonus = cinq clones.

- [choix] La section « Stats » (130 défense, +46 % de dégâts, +38 % de critique, ensemble compris) dépasse la somme des
  pièces : le bonus d'ensemble ajoute la différence (+61 défense, +10 % de dégâts, +10 % de critique).
- [choix] Clones : 20 PV, apparence du joueur (translucide) et arme tenue à l'appel (dessinée à la main). Ils errent près
  du joueur (30 blocs au plus, sautent pour le suivre), s'écartent de l'ennemi ou du projectile hostile le plus proche (8
  blocs). Arme à projectile : ils le tirent vers l'ennemi le plus proche (50 blocs) à la cadence de l'arme, avec les
  dégâts de l'arme ; arme sans projectile, à canaliser, lance ou fouet : ils foncent sur l'ennemi et frappent au contact.
  Dégâts reçus : dégâts du coup (projectiles hostiles ×2, ×4 en Expert, comme sur un joueur) − la moitié de la défense
  du joueur, au moins 1 ; 1/2 s d'invulnérabilité. Ils disparaissent si le joueur meurt ou retire l'armure.
- [choix] Recharge d'1 min qui démarre à la mort du dernier clone (la page) ; remise à zéro quand le joueur réapparaît.
- [technique] Pénalité d'invocateur : on annule le ×0,75 de Calamity (`BalancingConstants.SummonerCrossClassNerf`,
  interne) sur les coups des projectiles d'invocation.
- [technique] Le wiki n'a aucune image : icônes et rendu porté de la Snow Ruffian de Calamity (docs/SPRITES.md).
- Les deux modes.

### Conclave Crossfire (03/12, `Content/Items/Weapons/Ranged/ConclaveCrossfire.cs`)

Page « historical content » ; retirée de Calamity avant 2018, donc sans vieux code à porter : écrite d'après la page.
35 dégâts à distance, recul 4,5, vitesse 26, vélocité 12, tir automatique, rareté 8, vente 12 or ; 50 % de chances de
ne pas consommer de munition ; une salve de l'arme et une salve tombée du ciel vers le curseur, qui ne traverse pas les
blocs.

- [choix] 4 plombs par salve (dispersion ±9°) ; la salve du ciel part de 600 px au-dessus du curseur (±160 px), avec les
  mêmes dégâts. Sous terre, elle naît souvent dans la roche et disparaît : c'est ce que dit la page.
- [choix] Recette : le registre historique en a deux (Particle Accelerator : Life Alloy, Tactical Shotgun, Core of
  Calamity, Xenopopper ; Ancient Manipulator : Tactical Shotgun + 7 Vortex Fragments). La seconde, la plus récente, est
  ajoutée à `Recipes_Ancient Manipulator_register.txt`.
- Les deux modes.

### Cyber Armor (03/12, `Content/Items/Armor/CyberArmor.cs`)

Ensemble Hardmode : Cyber Head (9 défense, +3 % de critique, glisse sur les rails), Cyber Booster (5, +5 %, dash en
tapant deux fois une direction), Cyber Skates (6, +2 %, course et glissade sur les murs) ; rareté 4, revente 2 or 10
argent chacune. Ensemble : boost en tenant une direction après un dash, figures (Armor Set Bonus) : +5 % de critique
chacune (25 % au plus) et un peu de boost ; ce critique retombe à 0 au sol hors rail. Vitesses des Notes : course 40 mph,
rails 55 mph, boost 70 mph (5,11 mph = 1 pixel par image).

- [choix] Recettes (la page dit « craftable », aucun registre ne la contient), ajoutées à
  `Recipes_Hardmode Anvil_register.txt` (Mythril Anvil) : Head = 8 Mysterious Circuitry, 10 Dubious Plating, 8 Cobalt
  Bar ; Booster = 12, 15, 12 ; Skates = 10, 12, 10.
- [choix] Chaque pièce garde son effet propre (infobulles des pièces) ; Booster = dash vanilla des Tabi ; Skates = course
  façon Hermes Boots jusqu'à 40 mph et glissade des Climbing Claws.
- [technique] Rails : la Cyber Head pose une monture-wagonnet invisible (`CyberGrindMount`, 55 mph) quand on tombe sur
  un rail ; elle tombe quand on quitte le rail (règle des wagonnets). Les contrôles sont forcés vers l'avant (ni arrêt ni
  demi-tour, Notes) ; Bas : on quitte le rail (1/2 s avant de pouvoir y revenir).
- [choix] Boost : jauge de 100 sous le joueur, -1 par image (1,7 s) ; il démarre pendant un dash si l'on tient une
  direction et dure tant qu'on la tient ; l'autre direction fait tourner lentement (0,35 px/image²) ; 5 s après la fin
  du boost, la jauge remonte de 0,4 par image (4 s).
- [choix] Figure : vrille d'1/3 s, en l'air ou sur un rail ; +15 de boost ; texte « +N% » au-dessus du joueur.
- [technique] Rendu porté provisoire : la Wulfrum de Calamity (icônes du wiki ; docs/SPRITES.md).
- Les deux modes.

### Forgotten Chest et Sea-Imbued Key (03/12, `Content/Tiles/ForgottenChest/ForgottenChest.cs`)

Coffre fermé au centre du Sunken Sea, sous la plus grande géode ; la Sea-Imbued Key (rareté 9, revente 5 or, recette du
wiki à l'Eutrophic Shelf) l'ouvre et est consommée. Il contient toujours la Chilled Soda Blade, puis le butin de la page :
Seafood, Zerg Potion, Ashes of the Sunken Sea, Revivify Potion, Evergreen Gin, Cream Soda, Barolegs, Cobalt Skin Potion,
Wrath Potion, Rage Potion (5-15, 50 % chacun), 50-99 Sea Prism, 10-20 pièces d'or. Objet posable (rareté 0, 1 argent).

- [choix] « 50 % » de la page lu comme une chance par objet. Les noms introuvables en jeu sont sautés.
- [choix] Emplacement : centre = moyenne des blocs Navystone et Eutrophic Sand ; « géode » = plus forte densité de Sea
  Prism à moins de 60 blocs de ce centre ; le coffre se pose au premier sol libre en dessous (recherche en anneaux).
- [technique] Posé à la génération du monde, ou une fois au premier chargement d'un monde créé avant (indicateur
  sauvegardé dans le monde) ; monde sans Sunken Sea : rien.
- [technique] Feuille de tuile tirée des deux icônes du wiki (ouvert / fermé), sans animation d'ouverture ; le coffre
  fermé se casse en Forgotten Chest.
- Les deux modes.

### Town Slimes et Strange Meteorite (03/12, `Content/NPCs/TownSlimes/TownSlimes.cs`)

Six slimes de ville (Ninja Slime, Cataraslime, Astro Slime, Toxic Slime, Stiriatic Slime, Threatening Slime) : PNJ de
ville comme ceux de Terraria (maison, carte, caresses), noms et répliques de la page ; débloqués une fois par monde par
l'événement de la page, puis ils reviennent comme les autres PNJ. Strange Meteorite : tombe la nuit dans l'Astral
Infection (pas pendant un boss), 9999 dégâts aux ennemis touchés, flotte un peu au-dessus du sol ; le casser libère
l'Astro Slime.

- [choix, à valider] Les six dans les deux modes (la page dit « three / {{fantag}} six » sans dire lesquels).
- [choix] L'événement fait apparaître le slime sur place, ou transforme la créature visée (Blight Slime touché par un
  Shuriken, Stiriatic Walkie, slime de ville sous Eradication), s'il n'existe pas déjà.
- [choix] Cataraslime : 1 chance sur 20 par slime (IA de slime) tué pendant une Blood Moon en Revengeance.
- [choix] Toxic Slime : la « Suspicious Crate » n'a pas de page ; en attendant la décision (`docs/OBJETS_CITES.md`), toute
  Abyssal Crate (Sulphurous Crate de Calamity) ouverte dans le Sulphurous Sea après l'Aquatic Scourge.
- [choix] Stiriatic Slime : une Stiriatic Bar au sol (jetée) qui touche un Stiriatic Walkie, consommée.
- [choix] Threatening Slime : Eradication sur un slime de ville, quelle qu'en soit la source ; aucune arme du wiki faite
  ne l'inflige pour l'instant (AAMG « Disperse », OPFT « Sublimate » : pas de sprite). Mise à jour 11/12 : les trois
  armes « Mindustry » (AAMG, HPST, OPFT) sont faites et infligent Eradication.
- [choix] Strange Meteorite : 1 chance sur 20 000 par image et par joueur dans l'Astral Infection la nuit, un seul en vol,
  aucun autre posé à moins de 200 blocs ; tombe à 40-70 blocs du joueur ; se pose en tuile 2×2 lumineuse (sans objet,
  cassable à la main) ; s'il ne trouve pas de place, il disparaît.
- [technique] Une seule image par slime sur le wiki : dessinée écrasée au sol et étirée en l'air ; icônes de carte du
  wiki ; PNJ de 250 PV, 15 défense.

### Mega Flocko et Green Phantom (03/12, `Content/NPCs/Lot1203/WanderingShooters.cs`)

Les deux pages disent la même chose : l'ennemi « moves slowly in random patterns, launching X at players if it spots
them ». Stats, sons, immunités et butin des infobox ; les deux modes.

- **[choix]** Errance : nouveau cap au hasard toutes les 2 à 4 s (2 px/image pour le Mega Flocko, 1,6 pour le Green
  Phantom), retour vers le joueur au-delà de 40 blocs ; vol à travers les blocs. Tir toutes les 2 s sur un joueur en vue
  à moins de 50 blocs ; dégâts des projectiles : la moitié des dégâts de contact.
- **[choix]** Mega Flocko : 3 éclats de glace de l'Ice Queen en éventail ; apparition pendant la Frost Moon dans la neige
  (poids 0,1). Hitbox 260×220 pour un sprite du wiki de 370×313 (gros flocon).
- **[choix]** Green Phantom : âmes perdues du Ragged Caster (« ghost skulls »), teinte verte et lumière verte. Il naît de
  la mort d'un Gilded / Glistening Spirit qui est lui-même né de la mort d'un Phantom Spirit (Calamity) ; la page ajoute
  « Phantom Spirit né d'un Dungeon Spirit », ce que Calamity ne fait jamais : pas exigé.
- **[technique]** Bannière « yes » sur les pages : pas de bannières pour nos ennemis (comme les autres lots).

### Divine Hunters Staff et Rusty Flamethrower (03/12)

- **Divine Hunters Staff** (`Content/Items/Weapons/Summon/DivineHuntersStaff.cs`) : valeurs de l'infobox ; les deux modes.
  **[choix]** Une invocation donne la paire Artemilite + Apollite (3 places chacun, 6 en tout) et remplace la paire
  précédente ; ils suivent le joueur, puis tournent face à face autour de la cible (220 px du bord) ; Artemilite : laser
  orange toutes les 20 images ; Apollite : boule de plasma toutes les 45 images, explosion de 100 px à la moitié des dégâts.
  Sprites du wiki (image des deux minions coupée en deux), dessinés à la moitié (88×100 → 44×50, « miniature clones »).
  Butin : 100 % sur Apollo quand Artemis et Apollo meurent en dernier (`AresBody.CanDropLoot`), dans tous les modes, hors
  du sac (Calamity ne sait pas, à l'ouverture du sac, quelle machine est morte en dernier).
- **Rusty Flamethrower** (`Content/Items/Weapons/Ranged/RustyFlamethrower.cs`) : 60 dégâts, use 10, vitesse 7, On Fire!
  1 s, charge de Calamity (0,025 par tir, 90 au plus), 4 or 80 ; recette de la page ajoutée au registre du Mythril Anvil
  (la page la donnait avec `{{Crafting recipe}}`, que `gen_recipes.py` ne lit pas) ; les deux modes. **[choix]** Rareté
  « a » → Pink ; pas de munition ; chaleur +1 par image de tir, surchauffe après 5 s de tir continu (inutilisable 15 s,
  150 dégâts au joueur, sans esquive ni défense), refroidit de 2 par image ; jauge sous le joueur ; infobulle écrite
  (la page n'en a pas) : « Sprays a barrage of fire / Overheats if used for too long ».
- **Supreme Barrier** (`Content/Items/Accessories/Lot1203/SupremeBarrier.cs`) : **[validé 03/12]** Full Fandom : la
  malédiction de la page, jamais équipable, pas de recette (aucune autre page n'en parle) ; Calamity++ : équipable
  seulement quand l'horloge affiche 13:12 (une minute du jeu, une seconde réelle), il reste ensuite équipé ; recette.
  **[choix]** Recette : Asgardian Aegis + Rampart of Deities + 5 Shadowspec Bar au Draedon's Forge (modèle des autres
  accessoires Shadowspec ; ses effets sont ceux de ces deux objets) ; 30 de défense (infobox, le texte dit 12) ; dash de
  l'Asgardian Aegis de Calamity (son explosion fait 300, la page dit 1000) ; étoiles, carapace et bouclier de paladin :
  effets du Rampart of Deities ; coup de plus de 200 : 2 s d'invincibilité. Pas de bouclier porté (pas de sprite).
- Écarté pour l'instant : **Explosive Shotgun Shell** (munition
  de la Hydra du wiki, très différente de celle de Calamity : rework de la Hydra à décider d'abord).

### Catfish, Godslayerling, Blank Stare, Greedy Chest (03/12)

Valeurs des infobox ; butin par WikiLoot (Diving Helmet du Catfish, Blank Stare du Tall Man) ; les deux modes.

- **Catfish** (`Content/NPCs/Lot1203/SeaAndSkyCreatures.cs`) : **[choix]** « knockback 20 % / 28 % » lu comme la part de
  recul subie ; nage en va-et-vient, remarque le joueur à 15 blocs s'il le voit (ou quand on le frappe) et fonce sur lui
  sans quitter l'eau ; apparition : eau de la Sulphurous Sea, poids 0,15.
- **Godslayerling** : **[choix]** 1 % des apparitions dans le ciel après la Moon Lord ; compte comme une créature, pas
  attrapable ; morte, un orbe attend 3 s puis crache 2 boules de feu toutes les 3 images pendant 2 s (vitesse 9, God
  Slayer Inferno 2 s, dégâts {{dv|200|300|400|500}} de la page). Sprite « Essence Fireball » du wiki.
- **Blank Stare** (`Content/Items/Armor/Vanity/BlankStare.cs`) : **[technique]** pas d'image portée sur le wiki : la tête,
  les yeux et les cheveux sont cachés et la peau de la tête de Terraria est redessinée à la couleur du joueur.
- **Greedy Chest** (`Content/Items/Placeables/GreedyChest.cs`) : vendue par le Snowman (sa boutique l'attendait déjà).
  **[choix]** Le piège reste jusqu'aux Wire Cutters (qui rendent l'objet) ; chaque ouverture : morsure (Mimic de Terraria
  doré, sans dégâts), 25 % des pièces de l'inventaire passent dans le coffre (le surplus tombe au pied d'un coffre plein),
  le coffre se referme. Le clic qui pose le piège ne déclenche pas de morsure.

### Dragon, Giant Skeleton, Dogscule (03/12)

Valeurs des infobox ; butin par WikiLoot (Auric Soul, os, cuir) ; les deux modes.

- **Dragon** (`Content/NPCs/Lot1203/DragonAndGiantSkeleton.cs`) : « walking through blocks » : **[choix]** sans gravité ni
  collision, 2 px/image vers le joueur ; surface avant le Hardmode, poids 0,05.
- **Giant Skeleton** : **[choix]** 1,5 px/image à travers les blocs. **Événement** : chaque image, pour chaque joueur sous
  la surface en Hardmode, 1 chance sur 750 000 ; « the chance increasing by 50,000 every 5 minutes » lu comme 50 000 de
  moins au dénominateur toutes les 5 min passées sous la surface (compteur remis à zéro en remontant), 1 sur 50 000 au
  mieux. Durée 2 à 5 min ; pendant l'événement, apparitions x4 et deux fois plus d'ennemis sous la surface, Giant
  Skeleton à poids 1 (seulement pendant l'événement).
- **Dogscule** (`Content/Items/Dogscule.cs`) : s'utilise sans effet ; **[choix]** blanc ; pas de source (la page n'en
  donne pas).
- **[technique]** Commandes de test (solo) : `/wikispawn` (PNJ par titre du wiki), `/wikievent giant skeletons`.

### The Turtle et Arc (03/12, `Content/NPCs/Lot1203Town/TownVendors1203.cs`)

PNJ de ville des pages (PV, défense, recul, nom fixe, conditions d'arrivée, boutique aux prix de la page) ; les deux modes.
Feuilles de 25 images faites de l'unique image du wiki (`docs/SPRITES.md`) ; têtes : icônes de carte (celle d'Arc réduite
de moitié).

- **The Turtle** (Mikey) : après The Wall of Bronze, si un joueur porte une armure Spectre complète **[choix]** (masque
  ou capuche, robe, pantalon) ; répliques de la page, celles « Spectre » seulement quand on la porte. **[choix]** Rocket I
  de 40 dégâts toutes les 30 images.
- **Arc** (Polter) : après Polterghast, avec un Town Cat. **[choix]** Phantom Blast : âme perdue de Terraria, 120 dégâts,
  Moon Burnt (Nightwither) 15 s ; Keelhaul (après DoG) à 1 cuivre (« {{value|0|0|0|0|1}} ») ; la page n'a pas de
  répliques : trois écrites ici. Les objets qui n'existent pas encore dans la boutique sont sautés.

### Voidseer Mole (03/12, `Content/NPCs/Lot1203/VoidseerMole.cs`)

Valeurs de l'infobox, répliques de la page et leurs conditions (Boss Rush, Skeletron, Adult Eidolon Wyrm) ; les deux modes.
**[choix]** Apparition : poids 0,05 dans le Void (4e couche de l'Abysse) tant qu'elle n'a jamais été tuée et qu'il n'y en
a pas déjà une ; ne prend des dégâts que des marteaux (outil avec puissance de marteau, ou les trois marteaux de Calamity
nommés), projectiles compris s'ils viennent du marteau tenu ; immunisée aux debuffs ; les minions ne la ciblent pas.
**TODO** : Void Biscuit (objet sans page, A/B dans `docs/OBJETS_CITES.md` section 9) : rien n'est lâché en attendant.

### Unstable Calamity (03/12, `Content/NPCs/UnstableCalamity/UnstableCalamity.cs`)

Boss de survie de la page : 44 PV, insensible à tout (dégâts et debuffs), vaincu quand les joueurs ont survécu 3 minutes ;
attaques, phases (1:30, 2:45), répliques et message de départ (Boss Checklist) de la page ; les deux modes pour l'instant.
Invocation : clic droit sur l'Awakening (lore item de Calamity) après la Moon Lord, sans le consommer (« non-renewable »).
- **[technique]** « bypasses invincibility frames, death prevention, and even godmode » : tout contact (boss, lasers,
  Singularities, Giga Beams) appelle `KillMe` sur le joueur local (pas `Hurt`, donc ni frames ni esquives) et coupe le
  mode dieu de Journey ; une prévention de mort d'un autre mod qui annule `KillMe` est retouchée à l'image suivante.
- **[choix]** Rythme : phase 1 en cycles de 6 s (Singularity à 0 s, lasers en 8 directions à 2,5 / 3 / 3,5 s, cercle de 16
  à 4,5 s) ; phase 2 : 5 ruées de 70 images (téléportation à 360 px, ruée à 24 px/image), 5 Darkscules (projectiles, ne
  se tuent pas, pas de dégâts de contact : seuls leurs lasers tuent), 3 vagues de 3 Singularities toutes les 140 images ;
  fin : bordure = cercle de 64 Calamity Lasers fixes à 45 blocs, 8 Giga Beams (1 s d'alerte sans danger, puis 10 s à
  0,01 rad/image). Death Laser = laser rouge de Terraria ; Calamity Laser = le même, noir bordé de rouge.
- **[choix]** « all players have survived 3 minutes » : au moins un joueur en vie à 3:00 ; tous morts, il repart. La réplique
  « after 225 seconds » ne peut pas sortir (combat fini à 180 s) ; celle des 180 s sort juste avant « Thank...you. ».
- **[choix]** Musiques : Otherworldly Boss 1 puis 2 de Terraria (Trivia : « Otherworldly Space » / « Otherworldly
  Calamity »). Icône de boss : l'icône de carte de la page réduite.
- **[choix, à valider]** Taming (absente de la page Taming) : « Lv wkdw... ph? » (César -3 : « Is that... me? ») quand un
  joueur tient un Ogscule : en tenir un à moins de 50 blocs, 30 s cumulées (l'Ogscule tombe des Demon Eyes : aucun boss).
  Vaincue ou apprivoisée, l'Awakening ne l'appelle plus.
- **En attente** : blocage des autres boss Godseeker avant elle, variante Calamity++, FreakyBob, The Calamity (voir
  `docs/TESTS.md`, décisions en attente). Calamitous Certificate EX : lâché (WikiLoot), il la rappelle (lot suivant).

### The Calamity et Calamitous Certificates (03/12, `Content/NPCs/UnstableCalamity/TheCalamity.cs`, `Content/Items/Misc/`)

Boss de survie de la page (22 PV, insensible, immobile, 1:30), attaques et répliques de la page ; les deux modes pour
l'instant ; tue comme l'Unstable Calamity (voir plus haut). L'Awakening l'appelle avant la Moon Lord et après l'Unstable
Calamity ; le Calamitous Certificate EX rappelle l'Unstable Calamity (page EX).
- **[choix]** Phase 2 à 45 s (réplique « Things are about to get Calamitous! ») ; Dark Veins par 2 toutes les 2,5 s à
  20-30 blocs (5 Death Lasers sur 60°) ; phase 2 : 2 Calamity Lasers annoncés toutes les 1,5 s (trait d'alerte 0,67 s,
  16 px/image), Death Laser de l'œil toutes les 50 images, 3 Darkscules toutes les 2 s à 15-28 blocs, qui flottent 3 s
  puis explosent en 4 Calamity Lasers, ou en 8 tout de suite si un joueur passe à 5 blocs.
- **[choix]** Sprite (1000 px de haut) à l'échelle 0,6, l'œil au centre ; musique Boss 3 de Terraria.
- **[choix, à valider]** Taming : comme l'Unstable Calamity (« Is that... me? » devant un Ogscule), 30 s cumulées.
- **[choix]** Calamitous Certificate : l'image complète de la galerie est écrite dans Documents (« Calamitous
  Certificate.png ») au clic droit ; message de réussite inventé ; pas consommé. EX : pas consommé non plus.
- **[technique]** Butin de The Calamity posé dans sa classe (`gen_loot.py` ne lit pas son infobox, dont le nom est du HTML).
- **TODO** : Secret Encounter (Finality : Shimmer, Unknown Space, Echoes) ; « All other challenges are able to be
  summoned » (en attente, voir `docs/TESTS.md`).

### Sanguine Shimmer, Flower of Happiness, Deadflower (03/12, `Common/Shimmer/SanguineShimmer.cs`, `Content/Items/Accessories/Lot1203/FlowerofHappiness.cs`)

Page Sanguine Shimmer : Catarachedrae jetée dans le Shimmer → Shimmer sanguin (elle devient Drained Catarachedrae, sa
page) ; Drained Catarachedrae jetée dedans → fin et Catarachedrae ; transmutations spéciales de son registre (Flower of
Happiness → Deadflower, Catarachedrae → Sanguined Catarachedrae), sinon Blood Orbs selon la rareté (tableau de la page,
raretés de Calamity Turquoise à Hot Pink pour 12 à 16 ; rien pour -1 et moins, Draedon's Arsenal, Calamity Red) ; les deux modes.
- **[choix, à valider]** Durée : 10 minutes réelles ; tout le Shimmer du monde change (pas de liquide moddé possible),
  signalé par des gouttes de sang au-dessus du Shimmer à l'écran et deux messages inventés.
- **[choix]** Objets qui posent un bloc ou un mur, pièces et Blood Orbs : rien (« most common blocks and walls » ; les
  Blood Orbs se multiplieraient) ; Blood Orbs par objet de la pile.
- **[technique]** Pas de crochet de transmutation pour les GlobalItem dans cette version de tModLoader : l'objet est changé
  dès qu'il touche le Shimmer (avant la transmutation de Terraria) et marqué « shimmered ».
- **TODO** : pièces (PV max permanents, tableau de la page), entités.
- **[choix]** Flower of Happiness : « crafted from Sunflowers and Fallen stars » → 1 Sunflower + 5 Fallen Stars à la main
  (ajoutée à `Recipes_By Hand_register`). Happy! = buff Sunflower de Terraria, renouvelé tant qu'on la porte.
- **[choix]** Deadflower : une goutte par coup (pas par ses propres gouttes), 33 % des dégâts, sans classe ; elle s'écarte
  1/4 s puis revient sur l'ennemi touché ; La Ruga retirée des apparitions tant qu'un joueur la porte.

### Coco's Feather et Ha-pu Fruit (03/12, `Content/Items/PermanentBoosters/ShimmerBoosters.cs`)

Améliorations permanentes des pages : +0,5 s d'Adrenaline Mode, +5 % de dégâts de Rage Mode ; Shimmer des trois objets de
chaque page (WikiRecipes) ; les deux modes. **[choix]** Une seule fois par joueur ; s'ajoutent après les effets des
accessoires (Draedon's Heart compris).

### Profusion, the Viral God (03/12, `Content/NPCs/Profusion/`, `Content/Items/SummonItems/OddestMushroom.cs`)

- Stats, attaques et effets de la page (voir le commentaire de la classe). **[choix]** Rythme et vitesses des attaques ;
  tous les projectiles font les dégâts de Spore Soul ({{dv|200|300|400|1000}}), la nuke le double, les pics du sol la
  moitié (toutes les 30 ticks au sol en phase 2) ; contact seulement pendant les charges (« 0 (Contact) »).
- **[choix]** Ordre des attaques : phase 1 Virulent → Thorns → Stalactites → Laser → Charge ; phase 2 ajoute Blossom et
  Bombs, et Wheel et Nuke en Revengeance. Plateformes : vraies plateformes Mushroom (style 18) de 7 blocs posées dans
  l'espace libre et retirées à la fin du combat (mort, fuite ou disparition).
- **[choix]** « Odd Mushroom effect without the damage boost » : l'effet visuel `trippy` de Calamity ; vol : moitié du
  temps de vol en phase 1, zéro en phase 2 ; la monture est retirée à chaque tick.
- **[choix]** « {{pc|50}} » : 50 pièces de platine ; musique Boss 2 de Terraria (la Trivia parle d'un morceau « Suliman »
  sans fichier).
- **[technique]** Butin de l'infobox (WikiLoot) : Mushroom, Supreme Healing Potion ; Supreme Glowing Mushroom, Mask,
  Trophy et Lore n'ont pas de page (A/B dans `docs/OBJETS_CITES.md`).
- **[choix, à valider]** Taming (absent de la page Taming) : il absorbe les Glowing Mushrooms posés au sol à moins de
  10 blocs ; 50 au total en Full Fandom, 30 en Calamity++ (`Balance/taming.json`). Les Glowing Mushrooms ne demandent
  aucun boss.
- Oddest Mushroom : recette du wiki (Ancient Manipulator) ; utilisable seulement dans un biome de champignons lumineux,
  **[choix]** à toute heure et non consommé (comme les autres appels de boss Godseeker du mod).

### Steam Geyser (03/12, `Common/Systems/SteamGeyserWiki.cs`)

- Tuile officielle de Calamity (`SteamGeyser1/2/3`) que le rapport comptait comme nouvelle (page de tuile sans objet).
  La page : jet « when directly below a player », {{dv|30|48}} dégâts, Poisoned 2 s, « launch the player upwards ».
- **[choix, à valider]** Les deux modes. « Juste au-dessus » : le joueur dans la largeur du geyser plus un bloc de chaque
  côté, jusqu'à 20 blocs plus haut, en ligne de vue ; une bouffée tous les trois ticks en moyenne (comme Calamity) ;
  rien pendant un boss (comme Calamity) ; propulsion : vitesse verticale d'au moins 12 vers le haut à chaque coup.
- **[technique]** Les bouffées périodiques de Calamity (source WorldEvent sans contexte) sont supprimées à leur création ;
  dégâts convertis comme pour nos boss (`InventorBase.ProjDamage`) ; Poisoned ramené de 3 à 2 s après le coup.
- **[technique 21/12]** Auto-test : une bouffée sans contexte disparaît à sa création, la nôtre reste.

### Mirage Mallah (03/12, `Content/NPCs/MirageMallah/`, `Content/Items/CalamityPlus/MirageMallahItems.cs`)

- Stats, arène, attaques et phase 3 de la page (voir le commentaire de la classe). « Great Sand Shark (boss) » redirige
  vers sa page : aucun effet sur le Great Sand Shark de Calamity.
- **[choix]** Seuils : phase 2 à 2/3 des PV, phase 3 à 1/3 (la page n'en donne pas) ; la vie ne descend sous 1/3 que par
  les criquets (un dixième de la vie restante par criquet). Arène : 150 blocs de large centrée sur le joueur à l'appel,
  tornades de 6 blocs d'épaisseur ; « huge amount of DOTs » : Holy Flames, Hellfire et Bleeding tant qu'on est dedans.
- **[choix]** Enragé (hors du désert ou au-delà des tornades) : défense ×3, vitesses ×1,6, halo orange.
- **[choix]** Dégâts des attaques sans chiffre sur la page : {{dv|60|110|140|165}} (éclairs, grès, runes, tornades,
  débris légers), {{dv|90|160|200|240}} (piliers, squelettes de Great Sand Shark, qui brisent la défense) ; les poings :
  ceux de l'infobox. « Stun » = Stoned de Terraria. Éclairs : Electrified 2 s.
- **[choix]** Ordre : phase 1 Sandnado → Fists → Shock → Pillar ; phase 2 Fists → Puppets (12 s, le boss tire aussi des
  éclairs) → Grab → Clone (3 téléportations ; clone de 3 à 6 s, un éclair toutes les 0,75 à 0,4 s selon les PV) → Shock →
  Pillar. Medjed : {{dv|3000|4500|5500|6500}} PV, une rune toutes les 1,25 s, repartent à la fin de l'attaque.
- **[choix]** Shadow Grab : 3 directions à presser, 1,25 s chacune ; mauvaise touche ou temps écoulé : jeté vers la
  tornade la plus proche avec les dégâts des poings. **[technique]** La saisie et les coups des mains sont gérés par le
  client du joueur touché (mains calculées de la même façon partout).
- **[choix]** Phase 3 : 40 criquets de décor (sans dégâts) et un criquet possédé à la fois (1/30 des PV max du boss),
  frappable à 12 blocs ; débris de plus en plus fréquents (toutes les 0,9 s à 0,3 s), un fruit (Coconut, Banana, Mango)
  une fois sur trois quand un palmier passe ; trésors des caisses : pièces d'or, gemmes, Gold Bars (projectiles).
  Échec : le masque revient et tue tous les joueurs de l'arène (comme le Dungeon Guardian, même en mode dieu).
- **[choix]** Musique Otherworldly Boss 2 ; potion de soin : Greater Healing Potion ; « vraie forme » et Medjed dessinés
  pour le mod (docs/SPRITES.md).
- **[choix, à valider]** Taming (absent de la page Taming) : esquiver la frappe renforcée des Shadow Fists 6 fois
  (4 en Calamity++, `Balance/taming.json`).
- Canopic Jar et Accursed Artifact (sans page) : Calamity++ seulement (option A de `docs/OBJETS_CITES.md`, en attente) ;
  pages écrites dans `wiki/Main/`. **[choix]** Recette du Canopic Jar : Clay Pot, 10 Forbidden Fragments, 5 Ectoplasm,
  Lihzahrd Power Cell à l'enclume de Mythril (rien ne demande de tuer un boss) ; utilisable dans le désert, pas consommé.
  Accursed Artifact : matériau sans usage pour l'instant. « Forbidden Fragment » (lien vers le wiki de Terraria) = le
  matériau de Terraria.

### Twisted Tyrant, Bizhaarim (03/12, `Content/NPCs/Bizhaarim/`)

- Stats, apparition (minuit, Auric Tesla complète : 30 %, puis 5 %), attaques, répliques et fin de la page (voir le
  commentaire de la classe). Musique : Duke Fishron (« si l'addon de musique est désactivé »).
- **[choix]** Ordre : Dash → Kunai → Throw → Dash → Slashes → Ray ; intro de 5 répliques la première fois, 2 ensuite
  (« When spawned for the first time » ne vise que la première) ; répliques 50 / 25 / 10 % une fois chacune ; moqueries
  au hasard quand un joueur est touché, au plus toutes les 5 s.
- **[choix]** « Time slows down » : les joueurs à moins de 150 blocs avancent deux fois moins vite (**[technique]** la
  moitié du déplacement est retirée après chaque mise à jour) et l'écran se teinte de violet ; rien d'autre n'est ralenti.
- **[choix]** Fuite : plus de 120 blocs entre lui et sa cible ; 5 coups de Slash qui ignorent l'esquive et l'invincibilité.
- **[choix]** Coups d'épée : arcs de 130 px (170 au ralenti) ; épée lancée à 450 px derrière le joueur, retour en arc
  pendant ~1 s ; Devastation Ray : charge de 100 ticks, rayon fixe de 3200 px pendant 70 ticks, à travers les blocs ;
  Shadowflames (40 au plus, une tous les 40 px de bloc touché) : Shadowflame 2 s.
- **[choix]** Textures : épée = Void Edge, kunai = Cosmic Kunai (pas d'image sur le wiki) ; portail en particules ;
  icône de carte = la tête du sprite (l'image « Bizhaarim map.png » n'existe pas).
- **[choix]** Aucun butin (infobox vide, argent 0) ; potion : Supreme Healing Potion ; la mort à genoux puis le bond
  remplacent la mort normale (le butin éventuel tombe là où il s'est agenouillé).
- **[choix, à valider]** Taming (absent de la page Taming) : 10 Shark Fins posées au sol à moins de 10 blocs (5 en
  Calamity++).

### Tyrant's Fury et Elysian Guard (03/12, `Content/Legacy/Buffs/StatBuffs/`)

- Buffs retirés de Calamity depuis 2.0.1.005, portés (tous les modes, comme les autres portages). Tyrant's Fury : sur
  les épées renommées par Calamity (Blighted Cleaver = Tyrant Yharim's Ultisword, Defiled Greatsword = True Tyrant's
  Ultisword) ; 50 % de chances par coup (page) au lieu de chaque coup (vieux code) ; coups de l'épée seulement (pas de
  ses projectiles, comme le vieux code).
- Elysian Guard : nom affiché « Elysian Gar » (titre de la page, et nom de la touche dans l'infobulle de l'Aegis) ;
  montée et descente progressives du vieux code (~1 s) ; accélération -50 % ajoutée d'après la page.
  **[technique]** Touche N par défaut, celle de Calamity en 2022.

### Gem Devourer, Gem Sword, Ash's Cloak (03/12, `Content/NPCs/Lot1203/GemDevourer.cs`, `Content/Items/...`)

- Gem Devourer (page sans infobox) : **[choix]** biome du Shimmer de Terraria ; un seul à la fois ; poids d'apparition
  0,15 (≈ 13 % des apparitions) ; « Legendary » = Master ; dégâts fixes ; corps rigide (image d'un seul tenant) ;
  défense 10, 2 or ; Gem Sword à 100 % (« drops the Gem Sword »).
- Gem Sword (page sans infobox) : **[choix]** rareté verte, 1 or ; une gemme par coup, 70 % des dégâts, vers l'ennemi le
  plus proche à moins de 50 blocs (sinon le curseur).
- Ash's Cloak : **[choix]** rendu porté de l'Empyrean Cloak (docs/SPRITES.md) ; objet d'apparence qui garde ses
  8 de défense en emplacement d'armure.

### Giant Plantera Bulb (03/12, `Content/Tiles/GiantPlanteraBulb/GiantPlanteraBulbTile.cs`)

Page : objet de décor de la Jungle, vert et indestructible avant le Hardmode, rose après le Wall of Flesh (cassé :
Plantera, 10 Spores, 30 nuages de spores inoffensifs), doré après le Moon Lord (cassé : 10 Life Fruits et une Rare
Plantera Fruit), cassable à la pioche ou aux explosifs, ne repousse pas. Carte : #6B7D21, #F352AB (Hardmode),
#F7B538 (après le Moon Lord). Mêmes règles dans les deux modes (contenu du wiki).

- **[choix]** Taille : 8 × 9 cases, image du wiki dessinée à 2× (elle ne fait que 3,5 cases de large, à peine plus que le
  bulbe de Plantera ; la page dit « Giant »). Pas de solidité (objet de décor), pas d'ancrage : il reste en place si le sol
  dessous est creusé.
- **[choix]** Nombre et lieu : 3 / 4 / 6 bulbes (petit / moyen / grand monde), sur l'herbe ou la boue de la Jungle
  souterraine, hors du Temple, à 80 cases au moins les uns des autres. Les mondes existants en reçoivent au premier
  chargement (une seule fois, drapeau sauvegardé).
- **[choix]** Rose : Plantera apparaît au centre du bulbe (pas de second Plantera s'il y en a déjà un), avec l'annonce
  habituelle ; les « Spores » sont les Spores de Plantera ; les 30 nuages sont de la poussière de spores (décor).
- **[choix]** Le stade suit l'état du monde au moment où on regarde le bulbe : Moon Lord vaincu → doré, sinon Hardmode →
  rose, sinon vert. Un bulbe gardé jusqu'après le Moon Lord ne fait donc plus apparaître Plantera.
- **[technique]** Commande `/wikibulb` (pose un bulbe sous le joueur, n'importe quel sol plein) pour les tests.

### Plagued Minecart (03/12, `Content/Items/Mounts/PlaguedMinecart.cs`)

Page : wagonnet (Revengeance, 10 % sur la Plaguebringer Goliath) ; sur les rails, ruée de 60 cases qui lâche des roquettes
de la peste chercheuses (360 dégâts de base), 5 s de recharge avec un son à la fin ; flamme du propulseur décorative ;
68 mph, accélération 15 cases/s² ; saute comme les autres wagonnets. Mêmes règles dans les deux modes.

- **[choix]** Ruée : double appui gauche/droite, ou la touche de ruée de Calamity ; 24 px/tick pendant 40 ticks (≈ 60 cases).
- **[choix]** Salve : 6 roquettes en éventail vers l'arrière et le haut, chercheuses après 1/4 s (800 px), dégâts
  génériques ; image du missile de la Plaguebringer Goliath.
- **[technique]** 68 mph = 13,6 px/tick, même vitesse avec ou sans l'amélioration Minecart Upgrade Kit.

### Sky Abyss (03/12, `Content/Biomes/SkyAbyss.cs`)

Page : biome d'Epilogue dans le ciel au-dessus de l'Abyss, « visible » après Umbrus ; tous les blocs de cette zone du ciel
sont détruits, elle est remplie d'eau, bordée de Skylac Sand (indestructible et infranchissable par téléportation avant
Umbrus). Couche basse : structures comme la Sunken Sea en Skylac Stone et Skylac Sand, eau #00BBFF ; couche haute : îlots
d'Esseric Ore (Esseric Cake le 1er avril, 5 %), eau #000644. Pas d'ailes. Souffle et lumière : couche 2 (bas) et
couche 4 (haut) de l'Abyss. Mêmes règles dans les deux modes.

- **[choix]** Créé à la première défaite d'Umbrus (ou au chargement d'un monde où il est déjà vaincu), pas à la création du
  monde : c'est la façon la plus simple de le rendre « visible seulement après Umbrus ». La bordure n'a donc pas besoin
  d'être indestructible avant. Message : la citation de la page.
- **[choix]** Taille et place : 6 % de la largeur du monde (200 cases au moins), au bord du côté de l'Abyss (à 45 cases du
  bord), des cases 50 à 50 + 45 % de la hauteur de la surface (90 à 180 cases) ; bordure de 2 cases. Les coffres des îles
  volantes prises dans la zone restent en place.
- **[choix]** « bottom-left/bottom-right half » lu comme la moitié basse ; couche haute = moitié haute.
- **[choix]** Couche basse : fond ondulé de 3 à 16 cases (2 cases de sable dessus), piliers tous les 18 à 34 cases (3 à
  6 de large, sommet arrondi), une arche sur trois vers la droite, veines de Stratostone dans la pierre. Couche haute :
  6 îlots au moins (largeur/28), rayon 3 à 6. Pas encore d'Esseric Cake (1er avril) ni de Skylac Crystal (bloc sans objet).
- **[choix]** Eau : la Sunken Sea (rivages) de Calamity en bas, l'eau du Void (couche 4 de l'Abyss) en haut ; musique des
  couches 2 et 4 de l'Abyss.
- **[choix]** Souffle et lumière : formules de l'Abyss de Calamity avec une profondeur relative de 0,4 (bas) et 0,85
  (haut) : perte d'un point de souffle en plus toutes les 6 / 1,5 images × bonus d'équipement (Gills, Diving Helmet,
  Neptune's Shell, Abyssal Diving Suit...) ; obscurité 1,2 / 2,55. Pas la perte de défense de l'Abyss (la page ne
  parle que du souffle et de la lumière).
- **[choix]** Skylac Sand : pas de gravité (la page dit « affected by gravity ») : la bordure doit tenir l'eau.
- Pioches des pages : Skylac Stone / Sand / Stratostone 250, Esseric Ore 300 ; Skylac Stone insensible aux explosifs.
- **[choix]** Bestioles : Enchanted Jellyfish dans la couche basse, Weaverbug dans la couche haute (listes de la page).
  Ennemis (Illuminal Crystalfish, Stratosoul, Sky Lacian, Skylac Dustfish, Skyline Shark, Hyperfish) et Esserwyrm :
  lots suivants.
- **[technique]** Commande `/wikiskyabyss` (crée le biome et y téléporte) pour les tests.

### Ennemis du Sky Abyss : couche basse (03/12, `Content/NPCs/SkyAbyss/LowerSkyAbyss.cs`)

Pages : Illuminal Crystalfish, Sky Lacian, Skylac Dustfish, Stratosoul, et le tableau « Enemy Fighting » de *Sky Abyss*
(les ennemis se battent entre eux ; tués par un ennemi, pas de butin ; Crystalfish et Sky Lacian n'attaquent pas le
joueur, sauf s'il est pris pour un requin). Butin des infobox (WikiLoot ; la Skylac Crystal n'existe pas encore).

- **[choix]** Valeurs Expert et Revengeance absentes des infobox (seules Normal et Death sont données) : interpolées
  linéairement entre les deux (ex. Crystalfish 4 000 / 6 666 / 9 333 / 12 000 PV).
- **[choix]** « Pris pour un requin » = débuff **Shark Mistake** (pas de page ; description de l'infobox) : les Sky Lacians
  et Crystalfish ne touchent que les joueurs qui l'ont. Frapper un Sky Lacian le donne tant que ce poisson vit (renouvelé
  2 s chaque seconde) ; un Stratosoul le donne 20 s.
- **[choix]** Combats entre ennemis : coup au contact (dégâts de contact, une fois par 1/2 s) ; le Sky Lacian chasse les
  Skylac Dustfish, le Crystalfish les requins ; les requins (Skyline Shark) et l'Hyperfish / l'Esserwyrm viendront avec
  leurs lots (listes `SharkNPCs`, `CrystalfishPrey`).
- **[choix]** Crystalfish : nage vite vers sa cible (11 px/image) ; Death : un fantôme toutes les 5 s, 6 au plus.
- **[choix]** Sky Lacian : ruée (12 px/image, 16 en Death) toutes les 50 images ; Death : flamme d'Evercold vers un joueur
  toutes les 1,5 s, 3 flammes en orbite (70 px) sous 30 %.
- **[choix]** Skylac Dustfish : 3 nuages (3 s, lents) par coup, une fois par 1/2 s ; pas de dégâts de contact.
- **[choix]** Stratosoul : voit un joueur à 25 cases en ligne de vue ; orbite de 80 px ; pas de dégâts de contact ; Death :
  Slow et **Soul Circle** (immobile, renouvelé tant qu'une âme tourne à moins de 140 px), groupes de 5 à 25 cases de la
  frontière des couches.
- **[choix]** Kami Flu (immunité des infobox) n'existe pas dans Calamity 2.2.2 : ignorée.
- Apparition (lot du biome) : dans l'eau de la couche basse ; Crystalfish 0,15, Sky Lacian 0,2, Dustfish 0,2,
  Stratosoul 0,25.

### Ennemis du Sky Abyss : couche haute (03/12, `Content/NPCs/SkyAbyss/UpperSkyAbyss.cs`)

Pages : Skyline Shark, Hyperfish, Baby Skyline Shark, tableau « Enemy Fighting » de *Sky Abyss*.

- **[choix]** Skyline Shark : cible un Baby Skyline Shark, sinon le petit poisson le plus proche (tous les poissons du Sky
  Abyss, 40 cases), sinon le joueur (60 cases) ; approche puis 3 ruées (élan 1/2 s, 16 px/image, 25 images) ; sans cible,
  descend vers la couche basse. Valeurs : 22 000 / 26 000 / 30 000 / 30 000 PV (Expert interpolé), contact 220 / 330 /
  440 / 440. « Shark Alert » (page) : les ennemis de la couche basse l'attaquent (liste `SharkNPCs`), sans débuff à part.
- **[choix]** Mains (Revengeance) : une ruée qui touche tient le joueur 1 s, puis 200 dégâts au lâcher.
- **[choix]** Bébé en vue (40 cases) : enragé 10 s, élan de 12 images, ruées à 20 px/image sans pause sur le joueur le plus
  proche.
- **[choix]** Hyperfish : attaque le PNJ hostile le plus proche (25 cases, pas l'Esserwyrm ni les bestioles) ; le joueur
  seulement 5 s après l'avoir frappé, ou au hasard (1 chance sur 1 200 par image). Ailé hors de l'eau : file à
  l'horizontale loin du Sky Abyss et disparaît à 200 cases du bord. Les Fries de l'infobox (« while in winged form »)
  tombent toujours (les conditions en note du butin sont ignorées).
- **[choix]** Wyrm Alert : à moins de 10 cases d'un Hyperfish ; dure tant qu'un Hyperfish vit à moins de 60 cases. Effet
  sur l'Esserwyrm (×3) : avec son lot.
- **[choix]** Baby Skyline Shark : « post-Noxus » sur la page, Noxus n'existe pas encore → pêché dès que le biome existe
  (couche haute, 6 % des prises communes ou peu communes) ; ne se lâche que dans le Sky Abyss (curseur) ; rareté « C1 »
  → blanche (comme « C2 »).

### Esserwyrm (03/12, `Content/NPCs/SkyAbyss/Esserwyrm.cs`)

Page : superboss-ver du Sky Abyss (pas de Taming : superboss). Comportement, attaques, soins et valeurs de la page ;
butin de l'infobox de la phase 2. **Wiki corrigé** : le butin et l'argent sont déplacés dans la première infobox de
`wiki/Main/Esserwyrm.txt` (celle de la phase 1), la seule que lit `gen_loot.py` (le faire lire la première infobox *avec*
butin changeait le butin de 25 autres pages, dont des boss de Calamity).

- **[choix]** Apparition : rare (0,004 dans l'eau de la couche haute, ×3 avec Wyrm Alert, un seul à la fois), placé à
  300 px sous le carré d'Esseric Ore le plus proche (à 200 cases au plus). La génération du Sky Abyss pose maintenant
  3 carrés 8 × 8 d'Esseric Ore dans la couche haute (les biomes déjà créés n'en ont pas : il part alors d'où il apparaît).
- **[choix]** 24 segments ; cycle tranquille : 2 tours du carré (rayon 240 px, 6 s), 5 s ralenti, ruée de 1 s sur la
  créature la plus proche, 3 s autour d'une autre, ruée vers le carré, 10 s d'attente. « Lacelineous creatures » = tous
  les ennemis non-boss sauf les Hyperfish (« it will even attack enemies that arent a part of sky abyss »).
- **[choix]** « summons will not attack it if not commanded by tagging » : ni cible des sbires ni boss tant qu'un joueur
  ne l'a pas frappé (le marquage au fouet ne suffit donc pas, limite technique) ; un coup d'un autre ennemi ne le provoque pas.
- **[choix]** Phase 1 : poursuite à 10 px/image avec un feu toutes les 3/4 s (5 s), spirale de 650 à 160 px (4 s), en
  Revengeance 3 ruées (élan 1/2 s, 28 px/image) qui laissent de la Scalar Stone (3 × 3 cases vides toutes les 2 images).
- **[choix]** Phase 2 : tour de 380 px à 32 px/image (4 s, Scalar Stone), 3 coins de l'écran (±900, ±500 px) avec 6 boules
  chercheuses lentes, en Revengeance 5 s sur place puis ruée à 42 px/image (dégâts de « Dash »). Taille ×1,35 pendant
  la croissance, puis les images de la phase 2 (plus grandes) et des segments plus espacés.
- **[choix]** Soins : à chaque créature tuée par morsure (table de la page ; « Abyss Enemies » = tout autre ennemi) ;
  joueur tué par un contact : +10 000 / +100 000. Les valeurs « 0 » de la page en Expert et Revengeance sont lues comme
  absentes (interpolées).
- **[choix]** Scalar Stone (pas de page) : image de la Scalar Esseric Brick ; posée seulement sur des cases vides du Sky
  Abyss, hors de la bordure ; pioche 200, rien ne tombe.
- **[choix]** Musique : celle de la couche 4 de l'Abyss, seulement pendant le combat.

### Débuffs de recharge (03/12, `Content/Buffs/Cooldowns/ArmorCooldowns.cs`)

Pages : Blood Frenzy Cooldown (30 s), Bloodflare Soul Cooldown (30 s), God Slayer Cooldown (35 s), Tarragon Cloak
Cooldown (30 s), Tarragon Immunity Cooldown (25 s), Flesh Totem Cooldown (20 s) : débuffs qui empêchent de réutiliser
une capacité d'armure.

- **[technique]** Calamity 2.2.2 gère ces recharges lui-même (icônes au-dessus des buffs). Les débuffs du wiki reflètent
  la recharge de Calamity (même durée restante, retirés quand elle finit) et n'ont pas d'autre effet ; l'Infirmière ne les
  enlève pas.
- **[choix]** God Slayer : 45 s dans Calamity, ramené à 35 s (page) dans les deux modes (à trancher, « Décisions en attente »).
  Les autres durées sont celles de Calamity.
- **[choix]** Flesh Totem Cooldown : fait le 24/12, en Full Fandom seulement (voir « Objets d'invocation, Flesh Totem et lumière des abysses »).

### Seashatter armor (03/12, `Content/Items/Armor/Seashatter/SeashatterArmor.cs`)

Page : Seashatter Armor (addon Tales of the Aquatic) : amélioration de la Mollusk armor, deux casques au choix.

- **[choix]** Jambières : « Seashatter Leggings » (nom de la recette, du sprite et du texte) plutôt que « Seashatter
  Scalecrosses » de l'infobox (simple redirection, comme Scalemask et Scaledress).
- **[choix]** Rendu porté : celui de la Mollusk armor de Calamity (le wiki n'a que les icônes). Rareté 7, 10 or chacune.
- **[choix]** « Immergé » : `wet` (tout liquide) ou Sunken Lantern sortie. Les malus/bonus immergés s'ajoutent aux stats
  de l'ensemble ; la multiplication des dégâts du Conch Helmet (× 1,15) s'applique après les bonus additifs.
- **[choix]** Sunken Lantern : sbire sans emplacement, basculé par la touche du bonus d'ensemble (disparaît si l'ensemble
  est retiré). Onde : anneau de 12 cases en 1/2 s, 130 dégâts sans type ni critique, une fois par ennemi. « Shine » :
  l'ennemi touché émet de la lumière 1 s. Vue réduite : effet `headcovered` du jeu (celui de l'Obstructed).
- **[choix]** Ondes sonores : toutes les 4 s s'il y a un ennemi à moins de 37 cases, 3 projectiles un peu décalés en
  vitesse (« in rapid succession »), 80 dégâts sans type ni critique, un ennemi chacun.
- **[choix]** « De dos » (Snail Mask) : coup dont la direction est celle où regarde le joueur (venu de derrière).
- **[choix]** « Increases breath loss rate in the Abyss by 10 » : pas fait (Calamity gère seul la respiration de l'Abyss).

### Prototype armor (03/12, `Content/Items/Armor/Prototype/PrototypeArmor.cs`)

Page : Prototype Armor (addon Tales of the Aquatic) : ensemble mage, Dress + Springs + 4 casques au choix.

- **[choix]** Valeurs des infobox des pièces (les totaux de « Stats » ne tombent pas juste : +20 % de critique annoncés
  pour 12 + 6). Le tableau de la page *Coverings* (« Prototype Coverings », 44 défense, esquive, PV en plus) est une autre
  version : ignoré, la page de l'ensemble fait foi (règle des Coverings).
- **[choix]** Headphoned Helm : bonus de dégâts sur les **grimoires** (infobulle) ; la section Stats dit « magic guns »,
  ce qui ferait doublon avec le Turret Helm.
- **[choix]** Classement des armes magiques : baguette = `Item.staff` ; « unique » = sans image en main, canalisée ou
  autre style d'usage (Hadal Urn) ; sinon arme à feu si son image est au moins 1,2 fois plus large que haute, grimoire sinon.
- **[choix]** Rendu porté : Hydrothermic armor (Siberian = tête d'invocateur, Turret = distance, Knight = mêlée,
  Headphoned = mage). Prix 5 or chaque pièce, rareté 7.
- **[choix]** Springs : « 4 increased jump height » = +4 à `jumpHeight` ; +12 % de vitesse de saut = +0,6 (12 % de 5,01).
  « Bouncy! » : texte seulement.
- **[choix]** Éclairs : sur les 3 ennemis les plus proches à moins de 50 cases, dégâts sans classe.
- **[choix]** Siberian : la baguette quitte la main (rendue dans l'inventaire ou au sol, préfixe gardé ; aussi à la
  mort, en quittant le monde ou en retirant le casque). Elle tire le projectile de base de la baguette (sans son effet de
  tir spécial) quand le joueur commence une attaque avec n'importe quelle arme ; pas de tir si le mana manque.
  Baguettes canalisées refusées.
- **[choix]** Turret : la bulle tire la première munition des emplacements de munitions (puis de l'inventaire), dégâts
  = 20 % de l'arme + ceux de la munition, consommée 1 fois sur 10. « All ammo deals magic damage » : tout projectile tiré
  avec une munition par le joueur devient magique (les bonus de l'arme restent ceux de la distance).
- **[choix]** Knight : appui bref (< 1 s) = roue ; « jump height -6 » = -6 à `jumpHeight`, « -8 % » = -0,4 de vitesse de
  saut ; recharge des ruées ×2 plus rapide (`dashDelay`). Saut chargé : hauteur 2 × à 4 × celle d'un saut de 6 cases.
- **[choix]** Headphoned : chaque frôlement prend un projectile ennemi dans le cercle (il n'est pas détruit). Le
  ralentissement est un débuff invisible « Grazed » (nom inventé) sur tous les ennemis, synchronisé : 4 % par tranche de
  5 s restante, 5 au plus ; les boss compris (« every hostile NPC »).

### XB-∞ Hekate et P.G.D.R. (03/12, `Content/Items/Weapons/Lot1203/ExoWeapons1203.cs`)

Pages : XB-∞ Hekate (épée, addon Community Remix), P.G.D.R. (arme à distance des Exo Mechs).

- **[choix]** Hekate : mêlée « vraie » (catégorie True melee), taille × 1,6 (« larger than most other swords »). Exo Freeze
  1/2 s (durée absente de la page). Geyser : 120 % des dégâts de base de l'objet (1272), sans critique ni bonus, sur la
  seule cible touchée (la défense de la cible compte encore).
- **[choix]** P.G.D.R. : dégâts × 1 à × 30 linéairement avec la charge (3 s) ; largeur du rayon 8 à 48 px selon la
  charge ; rayon de 150 cases qui traverse les blocs pendant 1/3 s, chaque ennemi touché une fois. Pas de munitions (la
  page n'en cite pas). Rayon dessiné avec l'image du « Gamma Laser » de la page étirée.
- **[choix]** Butin : Thanatos quand il meurt en dernier (même condition que la Spine of Thanatos), directement aussi en
  Expert (comme la Divine Hunter's Staff), pas dans le sac.

### Shell Speed Boost (03/12, `Content/Buffs/ShellSpeedBoost.cs`)

Pages : Shell Speed Boost (buff), Giant Shell, Flame-Licked Shell : deux accessoires que Calamity 2.2.2 a refaits (Giant
Shell : ruée ralentie de 10 % jusqu'au premier coup ; Flame-Licked Shell : parade).

- **[choix]** **Full Fandom seulement** (comme la Slime Puppet Staff ; à trancher) : les coquilles perdent l'effet de
  Calamity et reprennent la page. Giant Shell : -15 % de vitesse, +5 % de réduction des dégâts. Flame-Licked Shell :
  vitesse maximale, vitesse de ruée et accélération × 0,65 (« movement speed and acceleration by 35% »), renvoi de 25 %
  des dégâts (`thorns`), 4 s d'immunité à la lave ; le « no knockback » de Calamity est gardé. Défense : WikiStats.
  Infobulles de leurs pages (remplacent celles de Calamity).
- **[choix]** Buff : 5 s (infobox), +90 % de vitesse ; avec la Flame-Licked Shell, -18 défense pendant les 3 premières
  secondes (infobulle : « for 3 seconds »). Pas de buff si un accessoire donne Panic! (`player.panic`).

### Wulfrum Armor, version du wiki (03/12, `Content/Items/Armor/WulfrumFandom.cs`)

Page « Wulfrum Armor » (la nouvelle armure de Calamity ; les anciennes pièces sont le lot AM) : ses valeurs sont celles
d'une version de Calamity d'après 2.0.1.005 (infobulles de `data/old_tooltips.json`).

- **[choix]** **Full Fandom seulement** (à trancher) : Hat & Goggles 0 défense et +10 % de dégâts des sbires, Jacket
  +5 % de réduction des dégâts (au lieu d'un sbire), Overalls +5 % de vitesse (au lieu de +5 % de dégâts des sbires) ;
  ensemble +1 sbire ; Bastion +13 défense sans les +10 % de réduction des dégâts ; Experimental Wulfrum Fusion Array 10
  dégâts. Infobulles des pièces remplacées par celles du wiki ; « +1 minion slot » ajouté en tête du bonus d'ensemble.
- **[technique]** Activation du Bastion : celle de Calamity (touche du bonus d'ensemble ou double appui vers le bas
  selon sa configuration ; une Wulfrum Metal Scrap consommée, comme la page).

### Fungal Clump (buff) (03/12, `Content/Buffs/FungalClumpFandom.cs`)

- **[choix]** Dans les deux modes (valeurs propres au wiki) : le sbire garde ses 10 dégâts de base (Calamity les
  recalcule avec la meilleure classe du joueur ; le malus d'invocation de Revengeance reste celui de Calamity) ; ses orbes
  soignent de 2 PV (Calamity : 1 ; le compteur de vol de vie du joueur ne baisse toujours que de 1). The Amalgam
  (250 de base) : il n'invoque plus le sbire dans Calamity 2.2.2, non fait.

### Goozmarie (03/12, `Content/NPCs/Goozmarie/Goozmarie.cs`)

Page Goozmarie : PNJ de ville « Godseeker Mode » qui prend la forme de n'importe quel ennemi ou boss.

- **[choix]** Arrivée : après la Moon Lord (« Godseeker Mode »), quand les six Town Slimes de notre page *Town Slimes*
  sont vivants dans le monde. Image fixe du wiki (pas d'animation de marche, docs/SPRITES.md), dessinée aux 3/4 ;
  hitbox de 4 cases de haut (« impossible to leave through regular doors »). 20 000 PV, 15 défense (infobox).
- **[choix]** Titre : deux mots tirés au sort une fois par monde (`ModifyTypeName`). Répliques : celles de la page ; les
  conditions sur le Collector et Goozma (pas encore dans le jeu) ne sont pas faites. « Statigel » : plastron, jambières et
  un casque Statigel.
- **[choix]** Rayon chromatique (dégâts absents de la page) : 150, toutes les 3/4 s, ennemi à moins de 25 cases et en vue,
  trait arc-en-ciel de 1/4 s qui traverse les ennemis.
- **[choix]** Transformation : fenêtre à recherche par nom ; un type par nom (pour les vers, la tête). Les phases et la
  difficulté choisies de la page (« any phase, any difficulty ») ne sont pas faites : la créature apparaît normalement.
  Les sbires et segments qu'elle crée sont marqués aussi (sans butin). Pas de butin, pas de bannière, pas de boss vaincu
  (la mort ne passe pas par `NPCLoot`). Curses de la Boss Rush (Community Remix) : non (addon).
- **[choix]** Buffs et débuffs : tous les buffs du jeu qui ont un nom, appliqués au joueur qui les a cochés tant qu'une
  Goozmarie est transformée, puis oubliés. Pendant une transformation : aucune apparition d'ennemi, objets d'invocation de
  boss (tri « boss spawns » du jeu) inutilisables.

### Crabulon : seconde phase (04/12, `Common/NPCs/CrabulonBurrow.cs`)

Page Crabulon, Attacks. Full Fandom seulement (décision en attente pour Calamity++).
- **[choix]** Seuils de la page : 10 % (normal), 20 % (Expert), 35 % (Revengeance), 50 % et 25 % (Death) ; Malice Mode (3e
  salve à 10 %) : pas fait. Pendant toute la salve, Crabulon est invulnérable ; sous terre il est invisible et sans
  contact, et suit le joueur par en dessous.
- **[choix]** Durées et distances (absentes de la page) : enfouissement 1,5 s, un Fungal Blast (MushBomb de Calamity) toutes
  les 1/6 s ; Fungi Bombs (projectile nouveau, image du MushBomb agrandie) en cercle de 16 cases, 2,5 s avant d'éclater ;
  10 Mushroom Shots lancés depuis 22 cases sous le joueur ; sortie à 22 cases du joueur puis 3 ruées à 16 px/image ;
  triangle de 19 cases de rayon, 1 s ; deux pluies de 30 Falling Mushrooms (MushBombFall) à 1,5 s d'intervalle, sur 112
  cases de large. Dégâts : ceux des champignons dans l'infobox. Il ressort sur le sol, à 15 cases du joueur.
- **[choix]** « much more aggressive » ensuite : pas fait à part (Calamity accélère déjà Crabulon quand sa vie baisse).
- **[choix]** 1 % : il meurt sur place après une gerbe de terre (butin, Lore, victoire), au lieu d'une animation de départ.

### Goozma : apparition, versions, vassaux, phase 1 (04/12, `Content/NPCs/Goozma/Goozma.cs`)

Page Goozma (Spawn, The Slime Vassals, Phase 1, Expert/Revengeance/Death, Summons) ; page Tar Gar. Le Fandom l'attribue
à Calamity Hunt (addon qui n'en fait qu'une version) : écrit depuis la page seule, sans le code de Calamity Hunt. Les
phases 2 et 3, l'« Aftermath » (Gel), la résistance aux armes en Flahium Bar et la note sur les boss vaincus viendront
dans les lots suivants.
- **[choix]** Apparition : pendant une Slime Rain, King Slime absorbe les Overloaded Sludge jetées sur lui (compteur
  « n/10 » au-dessus de lui) ; 3 s après la dernière, il devient Goozma. Complet si au moins 10 sludges **et** une pluie
  lancée par un Tar Gar (retenue par le monde jusqu'à la fin de la pluie) ; sinon version Unfulfilled. Sans Slime Rain,
  rien ne se passe. Un seul Goozma à la fois.
- **[choix]** Versions : Pre-Hardmode tant que la Moon Lord n'est pas vaincue, Godseeker Mode après (glossaire :
  Godseeker = après la Moon Lord). Unfulfilled : mêmes stats que la version du moment, images « Unfulfilled » de la page,
  aucun butin (ni Goozma ni vassaux) et Goozma n'est pas compté comme vaincu.
- **[choix]** Taille : « about half the size of King Slime » → Goozma dessiné à 0,5 (hitbox 80×120), vassaux à 0,45 ;
  « over twice the size of the King » → 1,3 (hitbox 210×210) et 1,6.
- Vie et défense de la page : 4 000 / 6 000 / 8 000 (Death = Revengeance) ou 5 / 7,5 / 10 millions, défense 100 ; vassaux :
  même vie, défense 100, DR 50 %. Goozma : immunisé à tous les debuffs ; vassaux : immunités de leurs infobox (On Fire!,
  Ichor, Cursed Inferno, Poisoned, Confused, Pearl Aura, Flahmes). Affinités : `elements.json` (page).
- **[choix, à valider]** Calamity++, version Pre-Hardmode seulement : défense 10 (Goozma et vassaux), DR 10 % : avec 100 de
  défense et 50 % de DR, rien de Pre-Hardmode ne les blesse. Full Fandom : valeurs de la page.
- **[choix]** Dégâts : Goozma {{dv|10|20}} / {{dv|300|600}} (page, mines et blobs ; 0 au contact). Les vassaux n'ont qu'une
  valeur sur la page : prise pour Godseeker Mode, au dixième en Pre-Hardmode (Ebonmuck 5/10 contact et 10/20 boulettes,
  Asgeliath 6/12, étoiles 2/4, trou noir 35/70, Crimglop 20/40, éclairs du Divingoop 11/22).
- **[choix]** Tours : 50 ticks après la fin d'une attaque, Goozma tire un vassal vivant au hasard (jamais le même deux fois
  de suite s'il en reste plusieurs) ; les autres attendent autour de lui.
- **[choix]** Goozma : plane 300 px (420 en Godseeker) au-dessus du joueur ; une mine toutes les 4 s (3 s une fois les
  vassaux morts), qui ralentit puis explose au bout de 3 s sur 20 cases (cercle d'avertissement). Blobs lancés en cloche à
  180-380 px à gauche puis à droite du joueur : un toutes les 50 / 36 / 24 / 14 ticks selon le nombre de vassaux morts
  (Expert +1, Revengeance +2, Death +3, plafonné à 3) ; un tous les 5 ticks quand les quatre sont morts (page).
- **[choix]** Ebonmuck : 5,5 s ; se tient à 600 px (Expert 520, Revengeance 450, Death 900 : « greatly increased ») du
  joueur, du côté où il est ; boulette à 12 de vitesse toutes les 24 ticks (20 en Expert). Renvoi : un coup d'arme de
  mêlée en cours qui couvre la boulette (zone devant le joueur, portée de l'arme) ou un projectile du joueur la retourne
  vers l'Ebonmuck, 4× ses dégâts, ne blesse que lui.
- **[choix]** Divingoop : 7 s ; tourne à 380 px (520 en Godseeker) à 0,03 rad/tick (Expert 0,04, Revengeance 0,05) ; une
  boule de lumière toutes les 20 ticks (5 s de vie), reliée à la précédente par un éclair qui blesse (la boule non).
  Death : 40 ticks après son apparition, il éclate en 16 éclairs et meurt (compte comme vassal tué).
- **[choix]** Crimglop : monte à 500 px au-dessus du joueur (0,75 s) puis tombe à 14 (Expert 15,5, Revengeance 17 : « slightly /
  somewhat faster ») ; le joueur touché pendant la chute est tenu dedans jusqu'au sol. Puis trois coups au sol (petits
  sauts) : chacun signale 3 lignes rouges dans le ciel (1 s), d'où tombent des Crimulan Blight Slimes (Crimson Slime
  Spawn de Calamity ; 12 au plus). Death : il se téléporte au sol sous le joueur au lieu de tomber.
- **[choix]** Asgeliath : se place à 320 px de côté et 260 px au-dessus, puis 5 s de salves toutes les 18 ticks : 3 étoiles
  (Expert 4, Revengeance 6) dans des directions au hasard, un météore toutes les 50 ticks. Puis, sous 75 % de vie, un trou
  noir (70 px, 150 en Godseeker) qui suit mollement le joueur 5 s avant de dériver et disparaître ; Death : un second
  vers l'arrière.
- **[choix, à valider]** Taming (absent de la page) : lui faire absorber 100 Gel jetées sur lui pendant le combat (le dieu
  des slimes ; après lui les recettes n'ont plus besoin de Gel). Les deux modes.
- **[choix]** Death : « Goozma can randomly delete System32 » n'est pas reproduit (s'en prendrait à l'ordinateur du
  joueur). « During the Boss Rush » : Goozma n'est pas dans la Boss Rush, pas fait.
- **[choix]** Butin : celui de l'infobox, par WikiLoot (Auric Sludge Remnant, Omega Healing Potion, Red Umbrella). Les
  autres objets n'ont pas de page (`docs/OBJETS_CITES.md`, section 10). « depending on which slime vassal was killed
  last » : la page ne dit pas quel vassal donne quoi, pas fait.
- **[choix]** Auric Sludge Remnant : la page ne contenait que « meow » ; infobox réécrite dans notre wiki (matériau, rareté
  15 comme l'Auric Bar, vente 50 argent, recherche 25) à partir de ce que disent les autres pages (butin de Goozma,
  recettes de la Shadowspec Bar et des Writings of the Creator, Shimmer). Sprite provisoire (`docs/SPRITES.md`).
- **[technique]** Sons de la page repris du jeu quand ils existent (Item 155 mines, Item 20 blobs, Item 33 boulettes,
  Item 60 boules de lumière, Item 62 coups au sol, Item 9/28/15 étoiles, météores, trou noir). Musique : Boss 1 du jeu
  (Boss 3 en Godseeker) ; Mucilaginous Monstrosity n'est pas reprise.
- **[technique]** Corrigé en passant (le mod ne se chargeait plus) : deux classes `XBHekate` (19/11 et 03/12, même page :
  celle du 19/11 est retirée) ; deux `OgsculianRay` (celui de l'Ogsculian Burrower devient `OgsculianBurrowerRay`) ; le
  Mushroom Elemental était aussi dans `enemies.json` (régénéré).

### Goozma : phases 2 et 3 (04/12, `Content/NPCs/Goozma/GoozmaPhases.cs`)

Page Goozma (Phase 2, Phase 3, Summons). Les deux modes.
- **[choix]** Phase 2 quand les quatre vassaux sont morts et que Goozma est à 50 % ; phase 3 à 25 %. Un coup qui fait passer
  les deux seuils enchaîne les deux phases.
- **[choix]** Phase 2 : une attaque au hasard (jamais deux fois la même), 40 ticks de pause entre deux. Lasers : 6 lasers
  depuis Goozma dans des directions au hasard, un tous les 15 ticks ; chaque laser est une ligne fine 45 ticks puis un
  rayon de 2 400 px de long et 26 de large pendant 25 ticks. Homing Blobs : 5, un tous les 12 ticks, qui suivent le joueur
  2 s. Servants : 3 à la fois (8 au plus). Ruée : deux ruées (22 de vitesse, 30 en Godseeker) après 0,5 s de
  tremblement ; une Goozma Mine tous les 6 ticks sur le trajet ; 12 Chromatic Shards en étoile à la fin (« like Cryogen »).
- **[choix]** Goozma Mines (ruée, rayon de la mort) : 6 cases, 1,5 s (la page ne donne que le rayon des mines de slime de la
  phase 1, 20 cases).
- **[choix]** Phase 3 : Goozma s'arrête (il revient vers le joueur s'il est à plus de 150 cases) ; anneau de 12 Neurons à
  170 px (330 en Godseeker) qui tournent avec lui, reliés par un fil ; il est invulnérable tant qu'il en reste ; chaque
  Neuron tire un laser signalé vers le joueur toutes les 1 à 4 s. Ensuite, en boucle : (1) 10 s : éventail de 7 blobs vers
  le joueur toutes les 40 ticks, 2 Servants qui éclatent en 8 Entropic Shards (près du joueur ou au bout de 5 s) toutes les
  2 s, un laser par seconde ; (2) rayon de la mort 10 s : part vers le joueur et balaie à 0,007 rad/tick, s'élargit en cône
  (0,32 rad de chaque côté) au bout de 5 s ; une fois sur deux il repart dans l'autre sens à mi-chemin ; un Servant à
  Chromatic Shards toutes les 1,5 s et une Goozma Mine près du joueur toutes les 0,75 s ; (3) 7 s : un laser tous les
  20 ticks (« faster pace ») ; (4) rayon de la mort avec un Neuron (hors anneau) toutes les 100 ticks, 6 au plus. Il
  meurt quand sa vie est épuisée, à n'importe quelle étape.
- **[choix]** Dégâts : lasers, blobs, éclats de la ruée et rayon de la mort de Goozma = dégâts de Goozma de la page
  ({{dv|10|20}} / {{dv|300|600}}). Servants : vie et dégâts de la page en Godseeker (75/150 contact, 50/100 éclats), au
  dixième en Pre-Hardmode (même règle que les vassaux, la page ne donne pas les deux) ; vie Pre-Hardmode de la page
  (10/15/20). Neurons : vie de la page (200/300/400 ou 20 000/30 000/40 000), DR 25 %, lasers 250/500 (au dixième en
  Pre-Hardmode). Servants et Neurons : aucun butin, immunisés à tous les debuffs (« immuneall »).
- **[technique]** Images de la page (Pre-Hardmode, Hardmode = Godseeker, Unfulfilled) pour les Servants et les Neurons ;
  Chromatic / Entropic Shards : éclat de Crystal Storm du jeu teinté ; lasers et rayon dessinés en aplats.

### Goozma : après le combat, Flahium, boss vaincus (04/12, `Content/NPCs/Goozma/GoozmaAftermath.cs`)

Page Goozma (Aftermath, Resistances, Notes). Les deux modes.
- **[choix]** « All crafting recipes that involve Gel no longer require Gel » : chaque recette qui demande de la Gel et au
  moins un autre ingrédient reçoit une copie sans Gel (mêmes stations et conditions, plus « After Goozma has been
  defeated »), disponible une fois Goozma vaincu dans sa version complète (pas l'Unfulfilled, pas apprivoisé). Les
  recettes faites uniquement de Gel ne sont pas copiées (l'objet viendrait de rien). Les copies ne se défont pas au
  Shimmer.
- **[choix]** « only take 1% damage from any item crafted with Flahium Bars » : objets dont une recette demande une
  Flahium Bar (directement), et les projectiles qu'ils tirent (y compris les projectiles de ces projectiles). Goozma et
  ses quatre vassaux ; pas les Servants ni les Neurons.
- **[choix]** « the stat buffs after defeating a boss make it significantly harder » : version Pre-Hardmode seulement
  (en Godseeker, tous les boss d'avant sont vaincus), +10 % de vie et de dégâts par boss vaincu : King Slime, Eye of
  Cthulhu, Eater of Worlds / Brain of Cthulhu, Skeletron, Queen Bee, Deerclops, Wall of Flesh, Queen Slime, les trois
  Mechs, Plantera, Golem, Duke Fishron, Empress of Light, Lunatic Cultist, et ceux de Calamity jusqu'à Astrum Deus
  (Desert Scourge, Crabulon, Hive Mind / Perforators, Slime God, Cryogen, Aquatic Scourge, Brimstone Elemental,
  Calamitas, Leviathan, Astrum Aureus, Plaguebringer Goliath, Ravager, Astrum Deus). Goozma, vassaux, Servants, Neurons.
- **[technique]** Les copies sans Gel sont faites en PostAddRecipes de `GoozmaGelRecipes` : les systèmes sont chargés par
  nom complet, `CalamityFandom.Content...` passe après `CalamityFandom.Common...` (donc après les recettes du wiki).

### The Starborn Moth, Celestial Geode, Embers of Duality (04/12, `Content/NPCs/StarbornMoth/`, `Content/Buffs/EmbersOfDuality.cs`)

Pages The Starborn Moth, Celestial Geode et Embers of Duality (avec l'infobox du Celestial Spirit). Les deux modes.
- Valeurs des pages : 419 690 / 641 880 / 775 000 PV (Death = Revengeance), 50 défense, 30 % DR, immunités de l'infobox
  (Moon Burnt = Nightwither), une pièce de cuivre ; Celestial Geode (rareté 12, 45, non consommée, Hallow de jour ou
  espace) ; recette du wiki. Butin de l'infobox fait dans le boss (`WikiLoot` ne lit pas l'infobox à deux volets) :
  Unholy Essence, Cosmilite Slag, Fae Dust, une arme au moins sur 4 (1/3 chacune, 1/2 en Expert, `DropHelper.CalamityStyle`),
  Supreme Strange Brew 5-15, Deimos Plushie 10 %, Celestial Clump 10 %.
- **[choix]** Rythme : vol au-dessus du joueur, puis au hasard : écoute (2 s sans attaquer, défense 50 → 10), souffle puis
  charge (le joueur est repoussé ~1,2 s ; charge à 26 px/image), immobilité 0,8 s puis ailes déployées (Fae Dust des
  deux ailes pendant 1,7 s). Joueur à plus de 100 blocs : il est freiné et attiré (1,2 px/image²) jusqu'à 37 blocs.
- **[choix]** Dégâts : contact 360 / 480 / 560 / 640 (×1,5 pendant la charge en phase finale) ; Fae Dust 200 / 260 / 300 /
  340, God Slayer Inferno 2 s. Phase 1 : contact seulement pendant la charge, Holy Flames 4 s de jour, Nightwither 4 s de
  nuit. Phase finale à 50 % (la page ne dit pas quand) : image « Final Phase », contact permanent, Embers of Duality 2 s,
  tout 35 % plus rapide, réplique de la page ; réplique des 75 % seulement si Providence est vaincue.
- **[choix]** Mort : elle se brise (poussière de pierre et de cristal) et la Starborn Princess apparaît à sa place si elle
  n'est pas déjà là ; la Princess arrive aussi après la Moth (en plus de Providence, condition déjà faite). Supreme
  Healing Potion. Musique Boss 3 de Terraria (la musique « Starborn » d'Evobyte n'est pas sur le wiki). Son d'apparition :
  le Holy Ray de Providence (infobox).
- **[choix]** Taming (absente de la page Taming) : « half fae » : elle absorbe les fées (Fairy critters, les trois
  couleurs) relâchées à moins de 10 blocs d'elle ; 5 au total. Palier « après le Moon Lord ».
- **[choix]** Embers of Duality : -7 % de défense (de la défense du moment) et -7 points de DR pour le joueur ; un portail
  à 260 × 200 px autour de lui toutes les 2 s, qui au bout de 0,5 s tire un trait lent (5 px/image, 65 dégâts) ou fait
  sortir un Celestial Spirit (une chance sur deux, 4 esprits au plus). Ennemis : -35 PV/s (-44 avec Oiled), 10 points de
  DR de Calamity en moins (compensé dans les dégâts reçus) ; un portail ami toutes les 2 s, trois traits (9 px/image,
  70 dégâts sans classe, un par seconde). Flammes : poussière arc-en-ciel jaune/rose de jour, cyan/rose de nuit ; icône
  de nuit dans la barre des buffs.
- **[choix]** Celestial Spirit : IA du Dungeon Spirit, 2 500 PV (3 000 en Death), 80 / 105 dégâts, 0 défense ; Holy
  Flames (jour) ou Nightwither (nuit) 1,5 s, God Slayer Inferno 1 s ; image de nuit. Pas de butin.
- « Martian Madness will become more powerful with many new enemies » : fait le 04/12 (lot 90, « Martian Madness d'après
  la Moth »). Starborn Moth
  Trophy et The Starborn Moth (Lore) : objets cités sans page (`docs/OBJETS_CITES.md`).
- **[technique]** Images fixes du wiki (496×318, dessinées à 0,75), sans animation des ailes ni des oreilles.

### Empyreon, Astral Communicator (04/12, `Content/NPCs/Empyreon/Empyreon.cs`)

Pages Empyreon et Astral Communicator. Les deux modes. Butin de la page par WikiLoot (Martian Conduit Plating, Arean
Conduit Plating, Supreme Healing Potion, Strange Matter ; Empyreon Trophy sans page). Recette du wiki (Martian Distress
Beacon = Martian Distress Remote de Calamity).
- Valeurs de la page : PV, 75 défense, 25 % DR, 35 platine, aucun dégât de contact, immunités (Moon Burnt = Nightwither),
  dégâts de chaque projectile (« boost » de Celestial Fire lu +12,5 % par difficulté : 95 / 107 / 119 / 131), nombres
  de traits, de flares et de Saucer Scraps par difficulté, Celestial Energy (PV, dégâts, Embers 3 s), musique Otherworldly
  Boss 1, sons de l'infobox quand Terraria les a.
- **[choix]** Astral Communicator : à la surface (« on the Surface »), hors Martian Madness, s'il n'y a pas déjà un
  Empyreon. Vague 12 de la Martian Madness d'après la Moth : lot 90.
- **[choix]** Ordre fixe des cinq attaques (celui de la page), en boucle. Traits : trois cercles (un par seconde) en
  tournant à 460 px du joueur ; roquettes (Martian Rockets = `SaucerMissile` de Terraria) toutes les 0,5 s en
  Revengeance. Téléportations : portail 1 s, au-dessus puis en dessous (380 px), Celestial Blasts à 11 px/image qui
  éclatent en 5 / 6 / 7 / 8 flares ; six roquettes en cercle en Expert. Lightning : portail 1 s à 520 px sur le côté,
  orbes à 3,5 px/image qui lancent un éclair du Lunatic Cultist par seconde, puis 2,5 s de Celestial Fire. Lignes :
  annonce 2 s, rayon 1/3 s, trois flares chercheuses le long de chaque rayon ; un trait toutes les 0,4 s en Expert.
  Bombs : cinq bombes autour du joueur (une toutes les 1/3 s). Les Celestial Blasts appliquent aussi Embers of Duality
  1,5 s (comme les Holy Blasts de Providence appliquent Holy Flames).
- **[choix]** Phase 2 (Expert, sous 10 %) : huit lignes annoncées 1 s, Celestial Deathbeams 0,5 s, puis trois cercles de
  douze traits ; toutes les 3 s (2 s en Death).
- **[choix]** Enragé : l'attaque en cours avance deux fois par image (déplacements compris).
- **[choix]** À sa mort, si la Martian Madness est en cours, elle s'arrête (et compte comme vaincue). Supreme Healing
  Potion (déjà dans le butin de la page). Texte du bestiaire inventé (pas de citation sur la page).
- **[choix]** Pas de Taming : mini-boss d'événement, comme ceux de Terraria (la page Taming n'en a aucun).
- Pas fait : « Rust Slimes will begin to spawn in the Space layer » (pas de page Rust Slime : `docs/OBJETS_CITES.md`) ;
  le drapeau `EmpyreonSystem.Downed` est prêt.
- **[technique]** Image fixe du wiki (210×94) ; Celestial Blast / Flare / Bomb / Fire : textures de nuit (cyan) des
  projectiles de Providence ; rayons dessinés en aplats ; portail de téléportation : celui des Embers of Duality.

### Mechawyrm, Interplanetary Worm Food (04/12, `Content/NPCs/Mechawyrm/Mechawyrm.cs`)

Pages Mechawyrm et Martian Boss Summoning Items. Les deux modes. Butin de la page par WikiLoot ; recette du wiki.
- Valeurs de la page : 75 segments, vie commune (700 000 / 950 000 ; 450 000 / 600 500 après la vague 8 : drapeau
  `MechawyrmHead.SpawnReduced` pour la Martian Madness), défense et DR par segment, insensible à tous les debuffs
  (« immuneall »), 25 platine, Embers of Duality au contact de la tête (5 s), debuffs des projectiles.
- **[choix]** « {{dv|150|boost=0.25}} » lu 150 / 187 / 225 / 262 (+25 % par difficulté au-dessus du normal) ; idem pour les
  « boost=0.125 » (contact des segments, Deimian Fire, Fireball, Holy Spear, Celestial Beam).
- **[choix]** Attaques en boucle : poursuite rapide 10 s (20 px/image, charge à 34 px/image toutes les 5 s) ; poursuite
  lente 8 s (10 px/image), gerbe de onze Deimian Fire toutes les 50 images à moins de 30 blocs (pas de bouche ouverte :
  les deux images du wiki sont identiques) ; pluie 8 s au-dessus du joueur (560 px, va-et-vient de 900 px), un segment
  sur neuf tire à tour de rôle toutes les 12 images, Holy Spear ou God Slayer Fireball ; cercle 9 s (760 px), un segment
  sur sept tire un Celestial Beam toutes les 45 images. Musique Otherworldly Boss 1. Supreme Healing Potion.
- **[choix]** Interplanetary Worm Food (pas d'infobox) : rareté 13, sans valeur, utilisable partout hors Martian Madness.
- **[choix]** Pas de Taming : mini-boss d'événement.
- **[technique]** Image du wiki (ver entier, 436×106) découpée en tête (126 px), un anneau du corps (60 px) et queue (70 px),
  tournés de 180° (ils regardent vers la gauche). Projectiles : Holy Spear de Calamity, flammes de nuit de Providence,
  laser de Terraria teinté, boule de feu en poussière.

### Cosmic Guardian (04/12, portage, `Content/Legacy/NPCs/DevourerofGods/CosmicGuardian.cs`)

Page Cosmic Guardian (retiré de Calamity, sprites de 2022). Les deux modes.
- Valeurs de la page : 50 000 / 100 000 PV, 0 défense (le vieux code : 40 / 60), contact et debuffs par segment (God
  Slayer Inferno et Darkness 3 / 2 / 1,5 s), insensible à tous les debuffs, 25 or 50 argent, 3 s sans dégâts ni
  blessures, résistances aux projectiles perçants (Expert) et aux grenades, coup de plus de la moitié de sa vie annulé,
  apparitions avec The Devourer of Gods (Revengeance 60 % / 20 %, dernière phase 30 %), coup du Chibii Devourer.
- **[choix]** IA : pilotage de ver du vieux code (accélère vers la cible, demi-tours plus serrés), 18 px/image, accélération
  0,35 (la Wyvern de Terraria va moins vite) ; avec DoG 23 px/image (comme la vieille IA en Revengeance). 10 segments de
  corps et une queue (vieux code).
- **[choix]** « spawns rarely underground » : après le Moon Lord (Godseeker), couches de terre et de roche (pas l'Abyss,
  la Sunken Sea ni l'Underworld), 0,004, un seul à la fois.
- **[choix]** Ceux de DoG suivent la cible de DoG ; ceux de la première phase s'envolent et disparaissent quand elle
  passe à sa seconde phase, tous quand DoG disparaît. Aucun butin ni argent (ceux du Chibii Devourer non plus).
- **[choix]** Chibii Devourer : le coup de 500 du familier de Calamity (joueur dans le noir et immobile) fait venir un
  Cosmic Guardian de côté et d'en bas. « If the player's name is Terry » (DoG dernière phase) : pas fait.
- **[choix]** Grenades (la liste de la page est un modèle absent du dump) : toutes les grenades de Terraria (à main, de
  lance-roquettes, Beenade, Party Girl, Dry/Wet/Lava/Honey) et le Molotov.
- **[choix]** « Cosmilite Slag » après The Devourer of Gods : note ajoutée à l'infobox de notre wiki (la page le dit dans le
  texte) pour que WikiLoot la lise.
- Mode « autour d'un PNJ » prêt pour la Distortion Essence Sphere (lot suivant).
- **[technique]** Paquet `GuardianFromPet` : le coup du familier se voit sur le client du joueur, le serveur fait venir le ver.

### Distortion Essence Sphere, Cosmic Entangler (04/12, `Content/NPCs/DistortionEssenceSphere/`)

Pages Distortion Essence Sphere et Martian Boss Summoning Items. Les deux modes. Remplace l'ennemi généré
(`WikiData/enemies.json`, vol simple). Butin de la page par WikiLoot ; recette du wiki.
- Valeurs de la page : vie (125 000 / 175 000 ; 70 000 / 100 000 après la vague 5, drapeau
  `DistortionEssenceSphere.SpawnReduced`), 35 défense, 33,33 % DR, pas de contact, 15 platine, immunités, nombres de lasers,
  de lignes, délai des Deathbeams (1,5 / 1 s), 2 Cosmic Guardians au plus, debuffs.
- **[choix]** « 5 attacks » mais quatre décrites : les quatre, en boucle. Guardian : un Cosmic Guardian (mode « autour d'un
  PNJ », 320 px) puis trois ruées à 22 px/image ; Lasers : cinq étoiles (une toutes les 0,75 s) en avançant à 6 px/image ;
  Black Hole : recul 0,5 s, trou noir qui suit le joueur (jusqu'à 9 px/image) 3 s ; Deathbeams : lignes décalées d'un
  demi-intervalle par rapport au joueur, rayons de 4 s qui tournent de 0,012 rad/image, approche à 2,5 px/image.
- **[choix]** Dégâts « boost=0.25 » lus +25 % par difficulté (75 / 93 / 112 / 131 pour les Laser Beams...). God Slayer
  Inferno 3 s sur les Laser Beams (seule source sans précision), Whispering Death 2 s sur les Deathbeams et le Black Hole.
- **[choix]** Cosmic Entangler (pas d'infobox) : rareté 13, sans valeur, utilisable partout hors Martian Madness.
- **[choix]** Pas de Taming : mini-boss d'événement. Musique Otherworldly Boss 1. Supreme Healing Potion.
- **[technique]** Image fixe du wiki (162×108) qui « respire » ; Black Hole : cercle de Calamity ; lasers de Terraria teintés.

### Martian Madness d'après la Moth (04/12, `Common/Events/MartianWaves.cs`)

Page Martian Madness (addon Deimos). Les deux modes. Après The Starborn Moth seulement ; avant, l'événement de Terraria.
- Valeurs de la page : 12 vagues et leurs seuils, vague 5 = Distortion Essence Sphere, 8 = Mechawyrm, 12 = Empyreon
  (portail qui suit le joueur, 6 s), points de la sphère (18), du ver (25), de Cinderlamitas (10) ; 10 ennemis au plus,
  un mini-boss à la fois ; pas d'apparitions pendant que la sphère ou le ver sont là ; fuite des autres pendant les
  vagues de boss ; renforts (Martian Saucer, Cinderlamitas, les autres x1,5 PV et +10 / +20, pas les Tesla Turrets) ;
  vie réduite de la sphère et du ver dans les vagues suivantes ; la mort d'Empyreon termine l'événement.
- **[choix]** Points des ennemis absents du tableau (vandalisé) : Martian Saucer 10, les autres 1 (Shockskater : 1,
  page), tourelles, canons, bulles et Scutlix sans cavalier 0. Seuils atteints dans l'ordre (un kill peut passer
  plusieurs vagues). Annonce « Martian Madness, wave N » dans le chat ; barre de progression de Terraria (vague N).
- **[choix]** Ennemis des vagues sans page (Old Shuttle, Arean Scrambler / Engineer / Probe / Gunner / Pyro / Drone /
  Cannon / Pylon / Chaingunner, Celestial Turret, Shockskater, Cosmic Automaton, Sundial's Nimbus, Celestial Starfury /
  Heavenfire) : pas faits, chaque vague garde ceux qui existent (Terraria, Profaned Energy de Calamity, Cinderlamitas,
  mini-boss). Leurs points et leur butin (Strange Matter...) attendent ces ennemis.
- **[choix]** Mini-boss dans les vagues ordinaires : poids 0,04 ; la sphère et le ver hors de leur vague seulement s'il y a
  moins de trois ennemis (page) ; Martian Saucer et Cinderlamitas aussi un à la fois.
- **[choix]** Fuite : plus de dégâts de contact, ils s'éloignent du joueur et disparaissent à 110 blocs.
- **[choix]** « +30 » de la Martian Saucer lu 30 / 37 / 45 / 52 (boost 0,25) ; dégâts des tirs augmentés d'autant (« all
  damage »). Vie totale de la Saucer : cœur, deux tourelles et deux canons multipliés pour faire 47 250 en normal.
- **[technique]** La taille de l'invasion de Terraria est maintenue tant qu'Empyreon n'est pas mort (sinon elle
  s'arrêterait aux kills) ; points et vague envoyés avec les données du monde.
- Pas fait : le filtre rouge du ciel (Notes) ; la musique « Martian Madness » (Trivia, absente du jeu : celle de Terraria).

### Elemental Spawns (04/12, `Content/NPCs/ElementalSpawns/ElementalSpawns.cs`)

Page Elemental Spawns (addon Deimos), cinq variantes en infobox secondaires. Les deux modes.
- Valeurs de la page : PV, défense, DR, dégâts, argent, debuffs de contact et leurs chances, durées 2 s (3 s en Death),
  immunités, biomes, attaques (croix de 4 / 6 Ice Blasts, Brimstone Hellblasts, 2 / 3 missiles de peste, charges, Holy
  Flames à tête chercheuse), éléments et butin des infobox.
- **[choix]** Apparition : après le Moon Lord (« Godseeker Mode »), poids 0,04 dans ses biomes, hors zone sûre et hors
  invasion. Ice : Ocean, Snow, Sunken Sea, Frozen Hell ; Hell : Underworld, Crimson, Corruption, Brimstone Crag ;
  Wither : Jungle, Sulphurous Sea, Abyss ; Impact : Dungeon, Desert (The Exosphere n'existe pas) ; Light : Hallow,
  Space (ciel), Astral Infection.
- **[choix]** Vol : plane à ~15 blocs au-dessus du joueur en se balançant ; l'Impact poursuit à 14 et charge à 22
  toutes les 2,5 s. Attaques : Ice toutes les 3 s (Ice Blasts droits), Hell toutes les 2 s, Wither toutes les 4 s (Plague
  Homing Missiles du Plaguebringer Goliath, au plus 6), Light toutes les 2,5 s (3 HolyFire2 de Providence en éventail).
  Projectiles à la moitié des dégâts de contact, seulement à moins de 60 blocs.
- **[choix]** Sprites du wiki à leur taille (20 x 28), lumière de la couleur de l'élément.
- **[choix]** Éléments : `gen_elements.py` lit désormais les infobox de PNJ secondaires des pages de groupe (champ
  `name`) quand ce nom n'a pas déjà ses propres valeurs : 143 variantes du wiki (segments de vers, Catastrophe, Anahita,
  Profaned Guardians, Exo Mechs, Brimstone Heart...) reçoivent leurs résistances / vulnérabilités, donc aussi
  l'immunité aux debuffs de statut des éléments résistés (règle du système). Les noms qui ne correspondent à aucun PNJ
  en jeu restent dans `reports/elements_missing.md`.

### La Ruga, Lav'e Rugamarius, Scorinfestation (04/12, `Content/NPCs/LaRuga/LaRuga.cs`)

Pages La Ruga et Lav'e Rugamarius (addon Polyphemalus). Les deux modes. La Ruga remplace l'ennemi généré.
- Valeurs des pages : PV, défense, DR, immunité totale, dégâts en % de la vie du joueur (contact, morsures, gifle,
  traction), queue à 22, Scorinfestation à 5 % pendant 5 min, 22 morsures, 22 segments, Obstructed 5 s, réveil à 20
  blocs ou quand on le touche, accroche après 3 coups en 2 s, cri à 50 %, Lav'e qui tourne, plonge et disparaît au lieu
  de mourir (pas de butin), tableau des conversions de Scorinfestation, transformation au Scoria Ore.
- **[choix]** Apparition de La Ruga : 4e couche de l'Abyss après le Moon Lord (« Godseeker Mode », The Exosphere et
  Caelus n'existent pas), poids 0,01 ; à la surface la nuit après sa première défaite ou The Hive Mind, poids 0,002,
  passive tant qu'on ne la frappe pas ; une seule à la fois. La Deadflower bloque l'apparition quand elle est équipée
  (choix du 03/12, la page dit « dans l'inventaire »).
- **[choix]** La Ruga : course à 7 par à-coups, vol à 4 pendant Obstructed ; se craque le cou toutes les 10 s sous 50 %,
  Obstructed jusqu'à 60 blocs ; ne fait pas de dégâts de contact quand elle est passive ou qu'elle crie. Dégâts en % de
  la vie max, sans tenir compte de la défense (comme le Destroyer of Sanity). 22 cuivre.
- **[choix]** Transformation : clic droit à moins de 25 blocs sur une La Ruga encore passive, un Scoria Ore consommé.
- **[choix]** Lav'e : vitesse 15 (17 sous 50 %) ; bras dessinés repliés (60 % de largeur) puis étendus en 0,4 s avant
  la frappe ; portée 9 blocs, une attaque toutes les 1,5 s, seulement si le joueur n'est pas collé à la tête ; prise :
  40 instants de traction vers la bouche puis une morsure tous les 6 instants. Segments sans contact (bras seulement).
  Sprite « Weak » des segments sous 50 %. « Light sources burn out » = luminosité réduite de 55 % et ciel assombri tant
  qu'il est sous 50 % (les torches ne sont pas éteintes). Le Taming ne concerne pas les mini-boss.
- **[choix]** Scorinfestation : un objet converti toutes les 10 s (inventaire et équipement porté, sauf pièces, objet
  tenu et objets déjà Scoria). « Until La Ruga is defeated » lu comme réversible : les originaux sont sauvegardés avec
  le personnage et rendus à la prochaine défaite de La Ruga ou de Lav'e dans ce monde (à leur place si l'objet Scoria
  y est encore, sinon l'objet Scoria est repris ailleurs dans l'inventaire et l'original donné). Casque : un des cinq
  Hydrothermic au hasard. Arme = dégâts, pas munition, pas consommable ; « Sword » = mêlée qui frappe en arc.
- **[technique]** Prises gérées par le client du joueur pris (position et vie), dégâts directs sans invincibilité entre
  les morsures. Défaites comptées dans les données du monde.
- Pas fait : l'ambiance sonore (Trivia, fichier absent), la salle des moniteurs de l'Exosphere Lab (n'existe pas).

### Crabulon intoxiqué et répliques (04/12, `Common/NPCs/CrabulonMeat.cs`)

Pages Crabulon (Spawn, « In Delicious Meat Ending route », Notes, Quotes) et Delicious Meat Ending.
- Valeurs des pages : appel à 15 cases d'un Barocrab dans un champ de champignons avec 2 147 483 647 Delicious Meat
  (inventaire et coffres personnels), seulement si Crabulon a déjà été apprivoisé ; pas de phase passive ; vol ; teinte
  changeante ; Pigrons ; cinq attaques au-dessus de 69 % (ordre de la page) ; pause et réplique sous 69 % ; Delicious
  Meat pendant le combat = dégâts infligés et reçus x1,3 ; missile à 1 dégât avec Trippy qui déclenche les esquives ;
  explosion en Glowing Mushrooms ; Crabulon ne peut plus être appelé ensuite ; Yharic Delight remplacés par de la
  Delicious Meat (Notes) ; répliques.
- **[choix]** Les deux modes pour la route de la viande (variante nouvelle, inaccessible sans tricher : même avec les
  quatre coffres personnels, on tient au plus quelques centaines de milliers de Delicious Meat). Commande de test
  `/wikimeat`. Le remplacement des Yharic Delight seulement en Full Fandom (Calamity++ garde l'objet de fin de jeu).
- **[choix]** Progression : un palier par étape (Hardmode, un Mech, Plantera, Golem, Moon Lord, Providence, Polterghast,
  Devourer of Gods, Yharon, Exo Mechs ou Calamitas) ; vie x(1 + 0,8 palier)², dégâts x(1 + 0,5 palier), +6 défense par
  palier ; mêmes règles pour les Pigrons (vie et dégâts x(1 + 0,5 palier)) et le Mushroom Shield (2 000 PV, 20 défense).
- **[choix]** Attaques : 14 Falling Mushrooms (+3 Fungi Bombs en Expert) puis trois ruées à 19 ; chute avec deux Mushroom
  Shots toutes les 6 images, deux cercles de 16 lasers, il s'enfouit et ressort à 30 blocs ; 4 s de cercle (rayon 26
  blocs, un Spore Cloud toutes les 0,25 s, trois Pigrons) puis Mushy Deathray de 3 s qui tourne de 1,5 radian avec des
  salves de 5 Falling Mushrooms ; missile + 16 Spore Clouds qui reviennent vers le point de départ ; bouclier : Crabulon
  invulnérable tant que le Mushroom Shield (anneau de Glowing Mushrooms) n'est pas détruit, cinq Pigrons qui tournent et
  explosent (Delicious Meat). Sous 69 % (« cycles through new attacks: » vide sur la page) : les mêmes, 25 % plus vite.
- **[choix]** La réplique de la seconde phase (« giant mushroom pig flying fish ») sert aussi à la pause sous 69 %.
  Delicious Meat : x1,3 par Meat mangée, cumulable 5 fois, jusqu'à la fin du combat. Explosion : 40 à 80 Glowing
  Mushrooms. Delicious Key, Shroom Garden, Sacred Meat et Heavenly Limbo pas faits (sans page ou trop destructeurs :
  personnage enfermé pour toujours).
- **[choix]** Répliques dans le chat en bleu. Les deux modes : arrivée (1 % de chances le 1er avril : la publicité), 75 %,
  défaite ; Full Fandom : attaqué (fin de la phase passive), laissé tranquille (départ), seconde phase (enfouissement).

### The Big Cheese (04/12, `Content/NPCs/BigCheese/`)

- Pages The Big Cheese, Cheese (Notes), Gouda Job, Town NPCs : PNJ vendeur (500 000 PV, 60 de défense, recul 20 %),
  arrive avec 5 Deep Brie dans l'inventaire d'un joueur ; Cheese jeté dans la couche la plus profonde de l'Abyss → Deep
  Brie ; boutique Cheese 5 or, Deep Brie 3 or (Abyss), Gouda Job 40 or (après la Boss Rush) ; noms et répliques de la page.
- [choix] Deep Brie (sans page, Calamity++ seulement, proposition A de OBJETS_CITES, page écrite dans notre wiki) :
  matériau, rareté 3 et 30 pièces d'argent, image du Cheese teintée de bleu ; « couche la plus profonde » = Cheese dans
  l'eau avec au moins 20 Voidstone à moins de 10 blocs (bloc de la couche 4 de Calamity), vérifié toutes les 30 images.
  En Full Fandom, The Big Cheese n'arrive donc jamais.
- [choix] Défense : coups d'épée de 80 dégâts, recul 6, image de la Cutlass (Cheese Cutters sans image ni page) ;
  l'objet Cheese Cutters n'est pas fait.
- [choix] Répliques écartées : « WHAT THE FUCK???? » (Blood Moon) et « Buy Jraft mac n' cheese. » (parodie de marque).
- [choix] Gouda Job : objet sans effet (la page n'a qu'une phrase, reprise en infobulle), rareté violette, empilable.
- Pas faits : le Culturing (mini-jeu sans page) et ses fromages (Emmental Alloy, Charcoal Cheddar, Blue Cheese).

### Bannières des ennemis du mod (04/12, `Content/Items/WikiBanners.cs`, `tools/gen_banners.py`)

- Page Banners : infobox commune (rare 1, 2 pièces d'argent, use 14, 1 × 3, « Nearby players get a bonus against: »),
  une bannière par ennemi ; la liste de la page sert de référence. Mêmes règles dans les deux modes.
- [choix] Faites seulement pour les ennemis du mod qui ont un sprite de bannière sur le wiki (17) ; les ennemis de Calamity
  ont déjà la leur. Pas faites faute de sprite : Aether Valkyrie et les autres ennemis du mod (la Trivia de la page dit que
  presque tous en ont une : à faire si on dessine les sprites).
- [choix] 50 victimes par bannière (valeur de Terraria, la page n'en donne pas) ; Armored Digger : la tête et les segments
  partagent la bannière.
- [choix] Image posée de Chasm Beast, Ogsculian Burrower, Side Mollusk et Wulfrum Mine (absente du wiki) : l'icône agrandie
  au plus proche voisin à 16 px de large.
- [technique] Une seule tuile (ModBannerTile, copie des bannières de Terraria), un style par bannière dans l'ordre de la liste ;
  l'ennemi la reçoit dans son SetDefaults (`WikiBannerItem.Apply`, par son nom du wiki, donc aussi les ennemis générés de
  WikiData/enemies.json).
- Débloque la recette du wiki de l'Ogscule (Solidifier).

### Garon (04/12, `Content/NPCs/Garon/`)

- Page Garon (infobox, Spawn, Behavior, Expert, Revengeance, Death) : boss du Baron Strait pêché avec un Delicious Worm ;
  {{dv|1 085 000|1 736 000|2 080 000}} PV, 90 de défense, 22 % de réduction ; dégâts de chaque attaque de l'infobox ; Dragon
  Acid 3 s (5 s Fishnado, 7 s Garnado) ; piliers d'arène à {{dv|218,75||187,5}} blocs, hauteur d'enrage 660 (555 Rev),
  enrage = beaucoup plus vite et dégâts x5 ; Delicious Meat : trêve de 5 s une fois par combat (invulnérables, 5 % de vie
  rendus) ; seuils des sous-phases de la page ; anneau d'Acid Bombs à la mort. Mêmes règles dans les deux modes.
- [choix] Attaques simplifiées en 9 types : charge (vitesse selon la distance), charge lente, charge rapide (1 s de
  préparation, réduction de 40 %, vitesse x2), ligne de 9 Acid Bombs, tornades (Fishnado / Garnado), bullet hell en cercle
  (24 tirs par anneau avec une ouverture de 2 à 4, étoile à 5 branches en sous-phases 3 et 6), anneau d'Acid Dust à
  retardement, éventail de 7 tirs pour le « Gun », vol horizontal (mur de Fish Dust ou Acidballs). Ordre des attaques de
  chaque sous-phase d'après la page ; Death : délais x0,75 et départ en sous-phase 2 et 5 ; enrage x1,6 en vitesse ; piliers :
  {{dv|600|900|1000|1100}} dégâts au contact (« massive damage ») ; Garnado de la phase 2 x1,4 et 10 s (« smaller, longer ») ;
  musique Boss 4 ; Fishnado = image du Sharknado de Terraria teintée de vert, Acid Dust / Acidballs / tornades en poussière.
- [choix] Dragon Acid (sans page, infobulle de l'infobox) : -20 PV/s, -15 % de vitesse, icône du Venom.
- [choix] Delicious Worm (sans page, Calamity++ seulement, page écrite dans notre wiki) : appât 50 %, Master Bait + Delicious
  Meat au Cooking Pot ; image du Master Bait teintée. Pas de condition « après The Devourer of Gods » pour la pêche.
- [technique] La trêve est vue par l'animation d'utilisation de la Delicious Meat (synchronisée en multijoueur).
- [choix, à valider] Taming (absent de la page) : lui faire manger 10 Delicious Meat jetées sur lui.
- Garon Trophy : sprite du wiki, ajouté aux trophées générés (Content/Items/WikiTrophies.cs).
- Pas faits : les armes et objets du butin sans page (OBJETS_CITES), Garon Mask (sans sprite), sac de trésor.

### Baron Strait (04/12, `Content/Biomes/BaronStrait.cs`)

- Page : biome de Hardmode créé quand Duke Fishron passe le bord du monde, qui recouvre aussitôt tout l'Océan ; grands
  cristaux de Tanzanite Glass, petites poches de Baron Brine ; bandes verticales de blocs dans le coin supérieur contre le
  bord ; décoratif ; musique Ocean Day sans l'addon. Blocs : Baron Brine, Baronautical Plating, Baronsand, Brinerack,
  Tanzanite Glass (matériaux générés du wiki). Mêmes règles dans tous les modes.
- [choix] « Passe le bord » = Duke Fishron à moins de 45 blocs du bord du monde ; une fois par côté (gardé par monde).
  Zone : les 380 blocs de l'Océan (largeur de ZoneBeach), du haut du monde à 80 blocs sous la surface. Sable (toutes
  couleurs) → Baronsand ; roche, terre, herbe, boue, sable durci, grès, coquillages, corail → Brinerack. Une colonne de
  Tanzanite Glass (2 de large, 8 à 24 de haut, pointe d'un bloc) tous les 12 à 24 blocs sur le fond immergé ; 14 poches de
  Baron Brine (rayon 2 à 4) dans le fond ; 16 colonnes contre le bord du monde en bandes de 2 (Baronautical Plating,
  Brinerack, Tanzanite Glass) du milieu du ciel jusqu'au sol. Message « The ocean has been overtaken by the Baron Strait! ».
- [choix] Biome actif dans l'Océan avec 250 blocs du biome à l'écran ; icône du bestiaire = Tanzanite Glass.
- [technique] `/wikievent baron strait` le crée du côté le plus proche (tests).

### Supreme Cryogen (04/12, `Content/NPCs/SupremeCryogen/SupremeCryogen.cs`)

- Pages Supreme Cryogen, Challenges et Endings : « dieu des Cryogen », boss final optionnel de la route élémentaire (après
  le Genesis event), après le Moon Lord et avant Providence ; l'ancien Cryogen (image 1.1.5.0948) entouré d'éclats ;
  {{dv|110 000|130 000|140 880}} PV ; fait venir deux clones de Cryogen à la fois, Pathogen et Scramodogen ; une fois les
  clones morts, chaque éclat a 25 000 PV ; tous détruits, il vole très vite ; butin : Soul of Cryogen, Cryogenic Staff,
  150 pièces d'or, succès « its freezing ».
- [choix] Invocation (la page n'en parle pas) : la Cryo Key dans la neige, la nuit, après le Moon Lord et l'Elemental Ending
  (`GenesisEvent.Completed`), à la place de Cryogen (même détour que Scramodogen).
- [choix] 4 éclats (PNJ de 25 000 PV qui tournent autour de lui, invulnérables tant que les clones vivent) ; Supreme
  Cryogen invulnérable tant qu'il reste un clone ou un éclat ; les clones gardent leur propre IA (pas de vol en cercle).
  Attaques : anneaux de 8 éclats (clones), éventails de 5 éclats qui accélèrent et anneaux de 16 (éclats), puis 5 ruées en
  semant des éclats de côté, anneau de 20 et pause ; Frostburn ; 50 de défense, 150 au contact, éclats {{dv|90|110|125|140}} ;
  musique Frost Moon ; Super Healing Potion ; succès = message au premier kill (pas de succès de ce nom dans Calamity).
- [technique] Image du wiki réduite de moitié (agrandie x2) et découpée : noyau (PNJ) et un éclat (PNJ éclat et projectile).
- [choix, à valider] Taming (absent de la page) : le mener dans l'Underworld.
- Pas fait : Supreme Calamitas « après Supreme Cryogen » (page Supreme Calamitas).

### Scramodogen (04/12, `Content/NPCs/Scramodogen/Scramodogen.cs`)

- Pages Scramodogen, Scramodogens soul et Challenges : Cryogen vert entouré d'éclats verts, 15 000 PV, 45 de défense,
  bouclier de 500 PV ; invoqué avec une Cryo Key dans la forêt en surface après Cryogen, Pathogen et Pyrogen ; phase 1
  lente, scram shards (45) ; phase 2 (bouclier brisé) plus rapide, scramo flames (60, « fire debuff ») ; phase 3 (« health
  lowered to 5000 ») bien plus rapide, un peu plus petit, scam cards (100) ; lâche son âme.
- [choix] Phase 3 au tiers de la vie (5 000 sur 15 000) ; PV identiques dans toutes les difficultés ; 50 de dégâts au
  contact (+ Frostburn 3 s) ; cadences : 3 éclats / 1,5 s, 5 flammes / s et anneau de 12 éclats / 3 s, 3 ruées puis pause et
  3 cartes un peu guidées / 50 images ; « fire debuff » = On Fire! 4 s ; musique Boss 2 ; Greater Healing Potion.
- [technique] Sprite du wiki découpé : noyau (PNJ), anneau d'éclats (bouclier, PNJ de 500 PV qui suit le noyau, rend le
  noyau invulnérable), un éclat (projectile) ; cartes dessinées en rectangles (pas d'image) ; flammes en poussière verte.
  Cryo Key : `CanUseItem` et `UseItem` de Calamity détournés (MonoModHooks) pour l'autoriser dans la forêt.
- [choix, à valider] Taming (absent de la page) : le mener dans la Jungle en surface (le « Cryogen vert »).
- **Scramodogen's Soul** : +40 PV max (« 2 extra hearts »), ailes vertes 15 s, orbes vertes qui protègent des chutes, texte
  au clic droit. [choix] Ailes = celles des Leaf Wings (vertes) avec 15 s de vol ; « protect your fall » = pas de dégâts
  de chute (poussière verte en chute) ; rareté Lime, 4 pièces d'or ; infobulle écrite d'après la page ; nom « Scramodogen's
  Soul » (texte des pages) au lieu du titre « Scramodogens soul ».

### Profaned Core Fragment (04/12, `Content/NPCs/ProfanedBirb/ProfanedCoreFragment.cs`)

- Page : lâché par Providence (infobox de Providence : « Always on first kill », loot.json), une utilisation par monde,
  seulement après Providence ; il s'envole en brillant puis fait apparaître le Profaned Birb, qui emménage. Trivia : si le
  Birb est venu autrement avant, il ne revient plus (après sa mort) tant que le fragment n'a pas été utilisé.
- [choix] Les deux pages réconciliées : le Birb vient seul après Providence la première fois (page Profaned Birb) ; une
  fois venu, son retour après sa mort demande le fragment (état « déjà venu » et « fragment utilisé » sauvegardés avec le
  monde). Montée de 1,5 s en ralentissant, poussière dorée, éclat, apparition sur place sans maison ; pas de second Birb
  s'il est déjà là (fragment consommé quand même) ; message « Providence has arrived! » (inventé). Mêmes règles dans tous
  les modes.
- Rareté 13 (PureGreen), use 20, pas de valeur ; sprite du wiki réduit de moitié (agrandi x2 sur le wiki).

### Masques et trophées des boss du mod (04/12, `Content/Items/WikiTrophies.cs`, `tools/gen_trophies.py`)

- Pages Boss Masks (« rare = 1 », vanité de tête) et Trophies (« rare = 1 », « sell = 1 gold », « use = 14 », pile 9999,
  3 × 3 sur un mur) : 13 masques (Carcinogen, Ceasing Void, Derellect, Hydrogen, Hypnos, Ionogen, Jane/John Wulfrum,
  Oxygen, Pathogen, Phytogen, Pyrogen, Wall of Bronze) et 13 trophées (Ceasing Void, Derellect, Goozma, Hypnos,
  Jane/John Wulfrum, Pandora, Profusion, Pyrogen, Starborn Moth, The Forbidden Lantern, Wall of Bronze, Wulfrum
  Excavator) : ceux qui ont un sprite sur le wiki et sont cités par une page (butin, recette, liste).
- [choix] Masques : 75 pièces d'argent (pas de prix sur la page, valeur des masques de Calamity), taille 28 × 20.
- [technique] Planche de tête générée depuis l'icône du wiki (pas d'image portée) : centrée en x = 20, bas en y = 32,
  remontée de 2 px aux cases 7-9 et 14-16, comme les masques de Calamity ; cheveux masqués. Tuile des trophées : l'icône
  32 × 32 centrée dans 48 × 48 et découpée en 3 × 3 cases (pas d'image « placed »). À refaire si des sprites portés ou
  posés sont dessinés (docs/SPRITES.md).
- Butin : celui des infobox (loot.json, WikiLoot) ; [choix] Inventors : la page dit « John/Jane Egbert Mask/Trophy »
  (même vandalisme que le reste de leur butin) : John/Jane Wulfrum Mask (1 sur 7, butin normal et sac) et Trophy (1 sur 10,
  dernier inventeur tué), noms des pages Boss Masks et Trophies ; Starborn Moth Trophy 1 sur 10 ajouté à la main (butin
  du Moth fait à la main).
- [choix 21/12] Masques et trophées cités par le butin d'un boss du mod mais sans sprite sur le wiki (« Objets
  introuvables » de `reports/loot_applied.md`) : 7 masques (Cumulomenace, Dihydrogen Monoxide, Garon, Grand Thunder
  Cnidrion, Pandora, Profusion, Sigmund) et 12 trophées (Carcinogen, Cumulomenace, Dihydrogen, Empyreon, Grand Thunder
  Cnidrion, Hydrogen, Ionogen, Olistene, Oxygen, Pathogen, Phytogen, Sigmund), avec un sprite provisoire tiré de
  l'icône de carte du boss (`<Boss>_Head_Boss.png`) : masque = l'icône (32 px au plus), trophée = l'icône sur une plaque
  de bois dessinée par `gen_trophies.py` (`PLACEHOLDERS`). Noms, chances et sacs : ceux des infobox (« Dihydrogen
  Trophy » à côté de « Dihydrogen Monoxide Mask », comme sur la page). Pas faite : la relique d'Exodygen
  (« ExodygenRelic », nom écrit sans espace sur la page ; une relique demande un socle animé).
- Pas faits : masques et trophées sans sprite (Cumulomenace, Dihydrogen, Empyreon, Grand Thunder Cnidrion, Magnificent
  Lightning Avian, Sigmund...), Goozma Mask (le wiki n'en parle pas).

### Objets de lore des boss du mod (04/12, `Content/Items/Lore/WikiLore.cs`)

- 15 objets dérivés du `LoreItem` de Calamity (même affichage) : nom = titre de la page sans « (Lore) » (le titre complet se
  résout en enlevant la parenthèse) ; texte de la page Lore items pour Inventors, Wulfrum Excavator, Destroyer of Sanity,
  The Forbidden Lantern, Pandora, The Derellect, The Wall of Bronze, Goozma et The Exosphere (raretés de la page).
- [choix] Profusion, The Starborn Moth, Pyrogen, Phytogen, Cumulomenace, False Deity God : pas de texte sur le wiki (texte
  vide) ; raretés choisies d'après la place du boss (Turquoise, Purple, Pink, Lime, Orange, CalamityRed).
- Butin « Always on first kill » des infobox (loot.json) ; [choix] ajouté à la main pour The Forbidden Lantern, The Starborn
  Moth (infobox non lues) et l'Exosphere (dernier Exo Mech tué, tant que les Exo Mechs n'ont jamais été vaincus).
- Pas encore : lore des boss non faits (Goomageddon, Dihidrogen Monoxide, The Magnificent Lightning Avian sans image...).
- Les deux modes.

### Light Wraith (04/12, `Content/NPCs/LightWraith/`)

- PNJ de ville de la page (1 000 000 PV, 0 défense, pas de recul), toujours nommé Guarian, sans condition d'arrivée ;
  répliques de la page ; bouton « Next Target » avec les répliques de la page, dans l'ordre de sa liste.
- [choix] Next Target : saute Monstro et The Scrapyard Ensemble (pas faits) ; EoW/BoC et Hive Mind/Perforators selon le
  mal du monde ; la liste s'arrête au Wall of Flesh (fin de la page) : réplique de fin écrite ici.
- [choix] Purified n'a pas de page : les traits infligent Holy Flames 3 s. Orbe : 2 s, un trait de 60 dégâts toutes les
  20 images vers l'ennemi le plus proche (moins de 600 px). Réplique Nightmare Mode non faite (mode absent).
- Les deux modes.

### Profaned Birb et Provi's Blessing (04/12, `Content/NPCs/ProfanedBirb/`)

- PNJ de la page (1 000 PV, 60 défense), toujours nommée Providence, après Providence ; Snacks = un Gummy Worm contre
  Provi's Blessing 20 min ; répliques de la page, dont celles avec la Starborn Princess (présente / même maison).
- [choix] Ni logement partagé ni place pour dormir ; « Pet » = réplique qui rougit + émote cœur (pas d'animation des
  animaux de Terraria, une seule image sur le wiki) ; ne se défend pas ; pas de bonheur (animal de ville).
- [choix] Provi's Blessing : « +4 wing time » = 4 secondes ; régénération +2 PV/s ; l'Artifact et le Crystal ne se cumulent
  pas (Crystal purifié, sinon Artifact). L'icône ne tremble pas.
- Les répliques « Calamity's Vanities » et « Storm Weaver Mod » sont des TODO sur la page : rien.
- Les deux modes.

### Wet Rat (04/12, `Content/NPCs/WetRat/`)

- PNJ vendeur de la page (30 000 PV, 5 défense), toujours nommé Wednesday ; boutique : The Watered Pew Pew à 1 cuivre.
- [choix] « Found in the 4th layer of the Abyss after The Forbidden Lantern » : apparaît là (poids 0,05) tant qu'il n'a pas été
  trouvé ; trouvé une fois = retenu par le monde, il revient ensuite comme tout PNJ de ville.
- [choix] « Ne prend pas de dégâts dans l'Abyss » : invulnérable quand le joueur le plus proche (moins de 60 blocs) est dans
  l'Abyss. Logement partagé « comme un animal » non fait (règles de logement de Terraria). Répliques de bonheur (Abyss /
  Enfers) dites selon l'endroit où il se trouve. Tirs : bulles de The Watered Pew Pew, 32 dégâts.
- Les deux modes.

### Zeratros (04/12, `Content/NPCs/Zeratros/`)

- PNJ vendeur de la page (2 000 PV, 90 défense), toujours nommé Zeratros ; après le Moon Lord avec un Ogscule chez un
  joueur ; boutique : les lore de Calamity du Lunatic Cultist (`LorePrelude`, 20 or) et du Moon Lord (`LoreRequiem`, 50 or).
- [choix] Onde sonore : 90 dégâts, traverse 3 ennemis, Crush Depth 15 s, toutes les 40 images (+0 à 20).
- [choix] Répliques écrites ici (la page demande « fully written dialogue ») d'après le lore : roi des dragons réfugié sous
  une forme inoffensive. Feuille d'animation = l'image du wiki répétée sur 25 images (comme The Turtle).
- Les deux modes. Ce n'est pas le « Dragon God Zeratros » que la page de Yald'xoroath demande (boss futur, sans page).

### Hydra et Explosive Shotgun Shell (04/12, `Common/Legacy/FullFandomHydra.cs`, `Content/Legacy/Items/LegacyExplosiveShells.cs`)

- [choix] Full Fandom seulement (à valider) : arme sans classe, Explosive Shotgun Shells (portées de 2.0.1.005), 15 balles
  (Calamity en tire 3 avec `Item.shoot`, on ajoute les 12 autres avec la même dispersion), +0,25 % des PV max de la cible par
  balle et par explosion (« up to 7.5% »), critique à 0, un tir par combat de boss (compteur remis à zéro quand plus aucun
  boss n'est en vie). Têtes de serpent et clic droit de Calamity coupés. Infobulle de la page.
- [technique] Les têtes ne naissent plus : le minuteur public `Hydra.HeadSpawnTimer` est remis à 0 à chaque image.
- [choix] Les Explosive Shotgun Shells ne sont vendues qu'en Full Fandom (inutiles au Hydra de Calamity++).

### The Cauldron (22/12, `Content/NPCs/TheCauldron/`, `Content/Items/CalamityPlus/Cauldron/`)

- **[validé 09/12]** le boss se fait. **[choix]** proposition A de `docs/OBJETS_CITES.md` (section 10) : boss dans les deux modes,
  tout ce qui n'a pas de page en Calamity++ seulement. En Full Fandom il existe donc sans pouvoir être appelé (comme Garon).
- **[choix]** The Melt n'a pas de page : c'est l'**Underworld**. En phase 1, le boss se pose sur le sol ou sur la lave.
- **[choix]** « 6,240 / 7,800 » PV : le premier nombre est ce qui reste à 80 %, début de la phase 2. 7 800 / 12 480 / 14 976 PV.
- **[choix]** La page le dit « Hardmode », mais ses PV, ses Healing Potions et « Flame (in Hardmode) » sont ceux d'un boss
  d'avant : il s'appelle à tout moment (page corrigée).
- **[choix]** Vitesses, distances, durée des attaques ; au plus 6 Burners et 2 Meltwyrms appelés par les coups ; musique Boss 2.
- **[choix]** Burner 60 / 100 PV, contact 22 / 44 / 52 / 58 ; Meltwyrm 150 / 250 PV, contact 30 / 50 / 60 / 66 (pas d'infobox).
  **[technique]** Le Meltwyrm est un seul PNJ : sa tête touche et est touchée, son corps est dessiné sur sa trace.
- **[choix]** Infernal (« Losing life », sans page) : 10 PV par seconde, joueurs et ennemis ; icône `Molten.png` du wiki.
- **[choix]** Burning Brand : 10 Hellstone, 20 Obsidian, 3 Fireblossom à la Hellforge ; non consommée.
- **[choix]** Molten Ore : environ une veine toutes les 10 colonnes, dans la cendre de l'Underworld, pioche 65 % ; pas après un
  Taming. 4 minerais = 1 Molten Bar. « Melt Crate » = caisses de lave (33 %, 4 à 9 barres).
- **[choix]** Usages : 50 Hot Balls = 1 Molten Bar + 1 Molten Matter ; 2 Flames remplacent les barres de la Flask of Fire.
- **[choix]** Valeurs des armes (niveau de la Hellstone) et des accessoires : pages du wiki. Cauldron's Contents : 5 % de dégâts, 10 %
  sous la moitié des PV, 5 gouttes de magma quand on est blessé. Kevlar Glove : 8 % rogue, 10 % de vitesse, 2 défense.
  Scorched Worm Tooth : On Fire! 3 s, 5 % de réduction, 5 % de vitesse, 10 or chez la Dryad en Expert.
- **[choix, à valider]** Taming : 30 Hellstone jetées près de lui (15 en Calamity++), d'après son message de départ (« smelting its
  desired materials »).

### Butin réservé à Calamity++ (22/12, `Common/WikiData/WikiLoot.cs`)

- **[technique]** Le butin du wiki s'ajoute après le masquage de Full Fandom : les objets sans page (`ICalamityPlusOnly`) y
  tombaient quand même (Accursed Artifact...). Ils sont maintenant écartés à l'ajout ; contrôle général dans l'auto-test.

### Formes du joueur (22/12)

- **[technique]** Sloome Totem, forme de frelon (Hornet Round) et « YuH » cachaient toutes les couches du joueur, dont la
  parente de leur propre dessin : joueur invisible. Leur couche est maintenant après la dernière de Terraria.

### Astrageldon Slime (22/12, `Content/NPCs/AstrageldonSlime/`)

Boss inventé, **[validé 09/12]** (`docs/OBJETS_CITES.md`), écrit d'après sa page. Aucun code de Catalyst. Identique dans les
deux modes sauf mention contraire. Tout ce qui suit est **[choix 22/12]**, à valider.

- Invocation : l'**Astral Chunk** (sa page : « Summons the Astrageldon Slime when used in the astral infection during
  daytime »), le jour, en surface. La nuit ou sous terre, il invoque toujours Astrum Aureus. La page du boss parle d'un
  « Astral Communicator » lâché par des « Ascended Astral Slimes » : le nôtre invoque déjà Empyreon et ces slimes n'ont pas
  de page. Première phase déjà battue : clic gauche = deuxième phase, clic droit = première.
- Verrou après le Moon Lord si le boss n'a jamais été battu : message au moment de sa mort, puis l'Astral Chunk ne donne
  plus qu'Astrum Aureus, à toute heure.
- PV : 105 000 / 156 000 / 200 000 (page). La page Superbosses dit 61 000 / 97 600 / 129 720 : ignoré. Deuxième phase :
  336 000 en Revengeance (page), même rapport ailleurs (176 000 / 262 000).
- Dégâts de contact : la fourchette de l'infobox suit les PV perdus. Boules de feu 90 / 140 / 210, rayons, astéroïdes,
  grille et Nova Slimers 120 / 180 / 200 / 240.
- Après le Moon Lord : Full Fandom = boules de feu à 10 500 en Death (infobox) ; Calamity++ = PV x2,5 et dégâts x1,75
  (« major stat boost » de la page Superbosses).
- Ordre des attaques, arène de 72 blocs, réduction de dégâts de la phase 2 (jusqu'à 65 % contre ce qui la finirait en moins
  de 70 s), 1 Astral Slime tous les 10 % de PV perdus.
- Interstellar Corruption : 30 PV perdus par seconde, mort immédiate avec Chaos State (« would instantly kill »).
- Nova Slime : Astral Slime de Calamity teinté en or, 800 PV, 80 dégâts ; en surface de l'Astral Infection après le boss.
- Deuxième phase dessinée avec l'image du wiki « 1.1.7.905 » (dorée). Musiques : Otherworldly Boss 1, puis Moon Lord (page).
- Astral Lash : fouet sans page, donc Calamity++ seulement ; 120 dégâts, 30 images, Astral Infection 3 s.
- Taming : 30 Fallen Stars posées près de lui (15 en Calamity++), « consumed many universes ».
- Pas fait : Metanova Ore, Metanova Slime, Ascended Astral Slime (cités, sans page ni image).
- [technique] `Astral Blight` de l'infobox = Astral Infection de Calamity.
- [technique 22/12] `Common/Systems/ProjectileFrames.cs` : 31 projectiles réutilisaient une image animée (Terraria ou Calamity)
  sans dire combien d'étapes elle a, et affichaient toute la bande. Ils reçoivent le compte du projectile d'origine et
  jouent l'animation (sauf éclats de givre et graines, dont les étapes sont des variantes). Vérifié par l'auto-test.
- [technique 22/12] `tools/check_asset_paths.py` : un chemin de son ou d'image faux ne se voit pas à la compilation.

### Yald'xoroath (04/12, `Content/NPCs/Yaldxoroath/`)
- [choix 22/12] Icône de carte de Yald'xoroath : fond noir rendu transparent, comme le sprite du boss.
- [choix 22/12] Tourbillon du Gloomy Trident : `GreyscaleVortex` de Calamity (référencé, pas copié), teinté en bleu nuit.
  L'image utilisée avant était un tableau décoratif du wiki sans rapport.

- [choix 22/12] Sprite détouré : l'image du wiki a un fond blanc opaque, visible en jeu comme un rectangle. Le blanc
  relié au bord (et celui des boucles de tentacules) devient transparent, progressivement pour garder les plumes.
- [choix] PV et dégâts de l'infobox (16 000 000 / 25 666 000 / 38 666 000 / 47 666 000 ; contact 380/500/620 ; DR 6,6 %,
  défense 100). Dégâts des tirs : Blacklight Bolt 120/240/360, explosions 320/532/643, rayon 600/700/1000, failles 666/742/850,
  trous noir/blanc 213/582/698 (les nombres de la page, attribués aux attaques qui leur ressemblent).
- [choix] Phases à 70 % et 40 % (la page donne trois phases sans seuils) ; sous 10 %, le grand rayon final, puis il clignote
  4 s avant de mourir (« fades away »). Attaques tirées au hasard dans la phase, sans répétition ; vol avec salves de 3 bolts
  (1 sur 3 qui suivent) entre deux attaques. Phase 3 = ses quatre attaques + deux de la phase 2 au hasard.
- [choix] Pas de système de parade : le pulsar se survit en s'éloignant. Formes de la phase 1 : carré, triangle ou cercle de
  24 bolts qui se brisent vers le joueur.
- [choix] Arène : mur à 240 blocs du point d'apparition (poussière blanche) ; 20 s dehors → mort « YOU CANNOT ESCAPE »
  (la page parle d'une arène sans en donner la taille).
- [choix] Abyssal Light : -60 PV/s, 50 % des tirs ; Total Annihilation : -1000 PV/s (rayon final, failles). Valeurs inventées,
  les pages des debuffs ne donnent pas de chiffre.
- [choix] Ciel teinté par phase (bleu nuit, violet, blanc), tonnerre ; aurore une fois vaincu (`YaldSystem.Aurora`).
- [choix] Nameless Fish of Light : pêché 1/150 dans le Hallow souterrain en Hardmode ; appel seulement après Xeroc (la page
  demande aussi Zeratros, absent du mod) ; non consommé si l'appel échoue. Superboss : pas de Taming. Butin sans page non
  fait (section 10 de `docs/OBJETS_CITES.md`).

### Crabulon : apparition et phase passive (04/12, `Content/NPCs/MushroomElemental/`, `Common/NPCs/CrabulonPassive.cs`)

Pages Crabulon (Spawn, Behavior), Mushroom Elemental et Mushy.
- **[choix]** Mushroom Elemental : IA du Granite Elemental, image du wiki réduite de moitié (une seule image, pas
  d'animation). Apparition 0,12 dans le biome champignon (surface ou souterrain) une fois qu'un joueur est entré dans
  l'Océan dans ce monde (drapeau du monde). Spores : une toutes les 2,5 s quand le joueur est sous lui (moins de 15 cases
  à côté), 1/4 des dégâts de contact, Confused 3 s. Bannière (« banner = yes ») : pas faite.
- **[choix]** Fusion : un Mushroom Elemental à moins de 50 cases d'un Barocrab (vérifié deux fois par seconde) vole vers lui
  sans attaquer, rétrécit et y entre (10 s au plus) ; le crabe disparaît et Crabulon apparaît à sa place, s'il n'y en a pas
  déjà un. Les deux modes (apparition en plus de la Decapodita Sprout). Le Barocrab vit au fond de l'Océan : il faut
  l'attraper au filet et le relâcher dans le biome champignon.
- **[choix]** Phase passive (Full Fandom) : immobile, aucun dégât de contact, Mushy à 40 cases ; hostile au premier dégât
  reçu. Délai avant de partir : 30 s (la page n'en donne pas) ; il lâche 4-7 Delicious Meat et disparaît, sans butin ni
  victoire. « Only occurs once » : une fois par monde ; les fois suivantes, il reste passif jusqu'à ce qu'on le frappe.
- **[choix]** Mushy (Full Fandom) : +5 défense (page ; Calamity +3) ; « life regen by 1 » lu comme +1 PV/s, la valeur de
  Calamity (inchangée). Infobulle de la page.
- **[choix]** Taming (Full Fandom) : le Yharic Delight compte pendant toute la phase passive, en plus des 5 premières secondes.

### The Fallen Ascended Master, Xeroc (03/12, `Content/NPCs/Xeroc/Xeroc.cs`)

Superboss de la page (pas de Taming). Image du wiki (806×321) dessinée à 1/2, regard vers la gauche ; les deux modes.
- **[choix]** Invocation : Terminus utilisée la nuit avec le Chalice de Terraria (`ItemID.SteampunkCup`) dans la barre ;
  Xeroc apparaît à 25 cases devant le joueur ; la Boss Rush n'est alors pas lancée. Full Fandom : la Boss Rush demande
  Xeroc vaincu (décision en attente pour Calamity++). Zeratros, Noxus, Yald'xoroath, Nameless Deity : pas dans le jeu.
- **[choix]** Arène : cercle de 60 cases de rayon autour du point d'apparition ; hors du cercle, 500 dégâts toutes les
  1/3 s et repoussé vers le centre. Vol infini (`infiniteFlight` de Calamity) à moins de 500 cases de Xeroc.
- **[choix]** Vie x1,5 si The Devourer of Gods a déjà été vaincu (« he gets a large health buff ») ; la 5e valeur de
  l'infobox (5,1 M, sans mode correspondant) est ignorée. Réduction des dégâts 5,6 %, 95 % tant que des Angry Spirits vivent.
- **[choix]** Putrid Annihilation (infobox, sans page) : -40 PV/s, 1,1 s, posé par tous les projectiles ; icône de Shadowflame.
- **[choix]** Vitesses, délais et nombres non donnés : ruées 36 (44 en phase 2+) px/image, une par seconde ; Guan Dao :
  Shadowspec Slash toutes les 1 s (3/4 s en phase 2+), éventails de 5 bolts sur 35° toutes les 50 images, un sur trois
  s'incurve ; « versions plus fortes » = ruées et coups plus rapides. Cycles : phase 1, les 4 attaques au hasard (ruées
  rapides parfois deux fois), jamais deux fois de suite, puis les esprits ; phases 2-3, 5 attaques au hasard parmi toutes.
- **[choix]** Angry Spirits : texture du Dungeon Spirit teintée, 15 000 / 22 000 / 30 000 / 36 000 PV, 200 dégâts de
  contact, un bolt rapide toutes les ~3-5 s ; ils viennent tourner à 30 cases du joueur. Binding Wisp : 100 000 à 250 000
  PV, invulnérable sauf pendant la ronde de la phase 3, ne meurt jamais (rentre auprès de Xeroc).
- **[choix]** Phase 3 : ronde des Wisps à 60 cases (la page dit 120 cases, mais l'arène fait 120 cases de large) ; trou
  noir de 420 à 120 px de rayon entre 22 % et 10 %, qui attire le joueur et le blesse au contact. 10 % : la vie s'écoule
  en 15 s, rayons statiques toutes les secondes (30 à 260 px de large) ; l'écran « staticky » n'est pas fait.
- **[choix]** Musique : celle des boss lunaires de Terraria. Projectiles sans sprite (dessinés à la lueur), voir SPRITES.
- **[choix]** Butin : Infinity Orb (page) en Expert à 10 % ; le reste n'a pas de page (OBJETS_CITES, section 10).
- **[choix]** Infinity Orb (page joke, aucun effet réel) : nom de la page (« Orb of Infinity » dans son texte), rareté
  Calamity Red ; aura arc-en-ciel de 2 s de temps en temps ; près d'un boss, parfois celui-ci s'arrête 2/3 s ou « rit »
  (Trivia). La rumeur des objets en « I » n'est pas faite.

### Ogswarm et Darkscule (03/12, `Content/NPCs/Ogswarm/Ogswarm.cs`)

Paliers, chances et message de la page ; les deux modes. Ennemis : ceux de la page qui existent (Ogsculian, Nightmare et
Bloody Burrower, Darkscule ; Heavenly Ogsculite au 3e palier).
- **[choix]** Durée : une journée, de l'aube (tirage des chances) au crépuscule ; en surface, apparitions x5 et maximum
  x3, seulement les ennemis de l'Ogswarm ; Heavenly Ogsculite à poids 0,05, un seul à la fois. Message de fin inventé
  (« The Gogscules have wilted. »).
- **[choix]** « after the Blood Moon has happened at least once » : une Blood Moon vue dans ce monde avec le mod (Terraria
  ne garde pas cette information). 2e palier (Pandemic Panic, absente) : TODO, le 3e se débloque avec Providence seule.
  Ogbait (sans page) et musiques (Trivia) : rien.
- **[choix]** Darkscule : IA de la Meteor Head ; « too close » = 4 blocs : 8 Calamity Lasers de 30 / 60 dégâts à
  8 px/image et il disparaît ; tué avant, rien. Sort de la génération (`WikiData/enemies.json`) : classe dédiée.

### Burrowers de l'Ogswarm (03/12, `Content/NPCs/Ogswarm/Burrowers.cs`)

Valeurs des infobox (5 % de DR, immunités, debuffs de contact) et comportements des pages ; les deux modes. Sortis de la
génération (`WikiData/enemies.json`). Pendant l'Ogswarm, Nightmare Burrower dans un monde Corruption et Bloody Burrower
dans un monde Crimson (pages).
- **[choix]** Ogsculian Burrower : sort à 15 blocs (toujours pendant l'Ogswarm) ; caché, il est intouchable et ne blesse
  pas ; rayon toutes les 5 s pendant 2 s (0,012 rad/image à l'opposé du joueur, 75 blocs, Vulnerability Hex 2 s, mêmes
  dégâts que le contact) ; « uncommon » dans le Désert = poids 0,05 en surface (pas pendant l'Ogswarm, qui a sa liste).
- **[choix]** Nightmare Burrower : une seule pièce (le sprite n'a pas de corps), 7 px/image dans les blocs, chute en l'air ;
  Vile Spit (image du PNJ de Terraria) 1 chance sur 60 par image en l'air, 15 / 30 dégâts.
- **[choix]** Bloody Burrower : 1,5 px/image, téléportation toutes les 3 à 5 s à 8-20 blocs du joueur (hors des blocs),
  laser lent (3 px/image) 1 chance sur 90 par image, 15 / 30 dégâts.

### Blocs fabriqués (20/11, `tools/gen_items.py`)

- **[technique]** Les blocs qu'une recette du wiki fabrique et dont le wiki montre le bloc posé sont générés comme les
  autres matériaux posables (9 briques). Les pages à plusieurs infobox (Flah Bricks, Compressed Stone Blocks) donnent un
  objet par infobox (15 de plus) ; sans image dans l'infobox, celle du nom.
- **[choix]** (20/11, plus tard dans la nuit) Blocs des biomes que le mod ne génère pas encore (Plagued Jungle, Baron Strait,
  Dragon's Aerie, Profaned Desert, Frozen Hell...) : 25 blocs posables, sans source tant que leur biome n'existe pas
  (Cheat Sheet). Pas les blocs d'anciennes versions (« Historical » : Frigid Bar, Cryoglass Brick) ni les tuiles à effet
  (Steam Geyser, Field Generator).

### Blocs inventés marqués « old content » (11/12, `tools/gen_items.py`, `tools/historical_invented.json`)

- **[technique]** `gen_items.py` écartait tout bloc à bandeau {{historical content}}. Les pages inventées en 2023 (liste
  de la section 13 de `docs/OBJETS_CITES.md`, copiée dans `tools/historical_invented.json`) se font quand même
  **[validé 09/12]** : 4 blocs de plus (Darksand, Reinforced Acidplate, Reinforced Noctiplate, Skylac Crystal). Les
  Reinforced plates (« craftable » mais sans recette sur le wiki) et la Darksand (Stained Mountains pas encore générées)
  sont posables sans source pour l'instant, comme les autres blocs de biomes. Cryoglass Brick et les murs « Reinforced » :
  pas d'image posée sur le wiki, pas générés.
- Pioches des pages : Skylac Crystal 250 (Blossom Pickaxe), Darksand 350 (Reactive Pickaxe) ; Skylac Crystal insensible
  aux explosifs et lumineuse (couleur de l'infobox #00aaff, **[choix]** intensité 0,8). **[choix]** Darksand sans gravité
  (comme la Skylac Sand).
- **[choix]** Skylac Crystal générée dans le Sky Abyss : grappes de rayon 1 à 2 dans la Skylac Stone du fond, une pour 20
  cases de largeur. **[technique]** Un Sky Abyss déjà généré n'en reçoit pas : la Skylac Crystal y vient alors de
  l'Illuminal Crystalfish (2-5, son infobox), dont le butin se résout maintenant.

### Tables et établis de Tales of the Aquatic (11/12, `Content/Tiles/Furniture/CTotAFurniture.cs`)

Pages « Tables (CTotA) » et « Work Benches (CTotA) » : 16 ensembles (Skylac, Bronze, Meld, Aeroplate, Chaosplate,
Cinderplate, Crystalplate, Elumplate, Lawplate, Mystplate, Zotplate, Miracle, Hypermonolith, Stiriatic, Shatterite,
Repaired Shatterite), table 3 × 2 et établi 2 × 1, use 14, sans valeur ; ce sont les seuls meubles de la page « Furniture
Sets (CTotA) » dont le wiki montre l'image posée (les autres attendent leur sprite posé).

- [technique] Tuiles tirées des images « Placed ... » du wiki (`tools/gen_ctota_furniture.py`, découpe en cases de 16 px).
  Comme les tables et établis du jeu : dessus solide, comptent comme table pour les maisons et comme station Table /
  Work Bench.
- Recettes du Bronze : celles du wiki (Bronze Smelter, 8 et 10 Abandoned Bronze Plating).
- [choix] Recettes des autres ensembles, sur le modèle du Bronze et du jeu : établi = 10 blocs de l'ensemble à la main,
  table = 8 blocs au Work Bench (Meld Brick, Aeroplate, Chaosplate, Cinderplate, Crystalplate, Elumplate, Lawplate,
  Mystplate, Zotplate, Shatterite Brick) ; Skylac : 10 / 8 Smooth Skylac Stone à l'Advanced Void Condenser (sa station de
  meubles d'après la page). Ajoutées aux registres du wiki (By Hand, Work Bench, nouvelle page Advanced Void Condenser).
  Les stations propres aux ensembles (Meld Constructory, Essence Reformational Station, Shatterite Crucible...) ne sont
  pas faites : elles reprendront ces recettes quand elles existeront.
- Miracle, Hypermonolith, Stiriatic, Repaired Shatterite : leur bloc n'existe pas (pas d'image posée), donc pas de recette.
- [choix] Rareté « Varies » : blanc.

### Yggdrasil Ent (04/12, `Content/NPCs/YggdrasilEnt/YggdrasilEnt.cs`)

- Classe dédiée à la place de l'ennemi générique ; les deux modes. Valeurs de l'infobox ; immobile, en colère quand on le
  frappe ou si le joueur a une Bloody Vein ; épines venues de hors de l'écran ; 3 Crackling sous 50 % (une fois).
- **[choix]** Apparition : Hallow ou Underworld après le Moon Lord, poids 0,01, un seul à la fois. Bloody Vein comme pour
  The Derellect (emplacement de familier ou inventaire), joueur à moins de 100 blocs. Une épine toutes les 0,75 s
  (0,5 s sous 50 %), lancée à 16 px/image d'un point au hasard à 69 blocs du joueur, longue de 15 blocs, Holy Flames 2 s ;
  il se calme si le joueur meurt ou s'éloigne à plus de 250 blocs.
- **[technique]** Épines : textures de la Vilethorn teintées couleur Pearlwood (pas d'image sur le wiki), dégâts sur
  toute la longueur.
- **Crackling** (lot 123, `Crackling.cs`, classe dédiée à la place de l'ennemi générique qui apparaissait seul) :
  seulement appelé par l'Ent ; flotte vers le joueur, s'arrête quand celui-ci est tourné vers lui ; invincible tant que
  son Ent vit (légèrement doré), meurt 1 s après lui. **[choix]** 4 px/image à travers les blocs.

### Clamitas (04/12, `Content/NPCs/Clamitas/Clamitas.cs`)

- Classe dédiée à la place de l'ennemi générique (qui marchait sans attaquer et n'apparaissait pas) ; les deux modes.
  Valeurs de l'infobox (pré-Hardmode / Hardmode lus d'après `Main.hardMode`, « boost=0.2 » = +20 % par difficulté :
  70 / 84 / 98 / 112 et 120 / 144 / 168 / 192). Passif et fermé (9 999 défense, pas de dégâts de contact) ; au 5e coup,
  agressif et Clamity (le debuff de Calamity, celui de la Giant Clam : Clams agressifs, apparitions accélérées).
  Butin et éléments par le nom (WikiLoot, ElementData).
- **[choix]** Apparition : Brimstone Crag, poids 0,01, un seul à la fois. Une attaque toutes les 4 s : écrasement 2 fois
  sur 3 (téléportation à 20 blocs au-dessus du joueur, 1 s à le suivre — 0,5 s en Hardmode —, chute à 12 px/image —
  18 en Hardmode — à travers les blocs tant qu'il est au-dessus du joueur, fléchettes en éventail vers le haut à
  l'impact), sinon il se ferme 1,5 s puis 9 Hellblasts arrivent d'un côté au hasard à 60 blocs, espacées de 4 blocs,
  avec un trou de deux places. Hardmode, toutes les 3 s : une Gigablast tombe de 40 blocs au-dessus du joueur et éclate
  à sa hauteur en 7 fléchettes vers le bas, ou deux Fireblasts horizontales (10 px/image, 2 s) qui éclatent en
  4 fléchettes. Clamity donné aux joueurs à moins de 150 blocs tant qu'il est agressif ; pendant ce temps seuls des
  Clams apparaissent autour d'eux. Il se referme si le joueur meurt ou s'éloigne à plus de 250 blocs.
- **[technique]** Projectiles : BrimstoneBarrage (fléchettes) et BrimstoneHellblast de Calamity ; Gigablast et Fireblast
  refaites en simple (textures et sons de Supreme Calamitas, dont les projectiles dépendent du boss). Pas d'image
  fermée : coquille assombrie et tassée. L'immunité à Rancor Burn est ignorée (debuff inexistant).

### Plague Emperor (04/12, `Content/NPCs/PlagueEmperor/PlagueEmperor.cs`)

- Classe dédiée à la place de l'ennemi générique (qui marchait sans attaquer) ; les deux modes. Valeurs de l'infobox,
  sbires de la section Summons (Plague Seeker, Plague Bee). Butin et éléments par le nom (WikiLoot, ElementData).
- **[choix]** Apparition : Jungle après le Moon Lord, poids 0,01, un seul à la fois. Immobile ; 1 Seeker par seconde
  (10 au plus) qui tourne autour de lui et attaque les ennemis non « de la Peste » à moins de 10 blocs (dégâts du
  Seeker + Plague 2 s, deux fois par seconde au plus ; sans dégâts au joueur tant qu'il est calme). En colère (joueur
  à moins de 10 blocs ou coup reçu) : Seekers sur le joueur (9 px/image, virage doux), 1 Plague Bee toutes les 2,5 s
  (6 au plus, 5 px/image), 1 roquette toutes les 1,7 s ; il se calme si le joueur meurt ou s'éloigne à plus de 250 blocs.
  « De la Peste » : ces trois PNJ et les PNJ de Calamity dont l'espace de noms contient « Plague ».
- **[technique]** Roquettes = PlagueHomingMissile de The Plaguebringer Goliath (140 / 280 dégâts) ; yeux allumés =
  sprite repassé en vert qui pulse ; Seeker = sprite du Microbial Cluster (image de la page) agrandi × 1,5, Bee =
  Plaguenade Bee × 1,6.

### Flame Cube (04/12, `Content/Items/Mounts/FlameCube.cs`)

- Forme exhumée de l'Exo Box (Brimstone Locus, liste Exhume déjà en place) ; les deux modes. Brimthrone : chaise volante,
  51 mph par axe (10 px par image), 62 mph au plus en diagonale ; « Exo Chair Speed Up » (la touche de ce mod, comme la
  Plague Station) fait monter la vitesse sans plafond ; un bloc touché au-delà de 80 mph tue (« crashed the Brimthrone »).
- **[choix]** Speed Up : × 1,02 par image (80 mph après ~0,4 s), retour à 51 mph à × 0,95 par image une fois lâchée.
- **[technique]** Plafond réel de 200 px par image (~1 000 mph) pour que le jeu suive ; le crash est vérifié sur tout le
  trajet de l'image, pour qu'on ne traverse pas un mur à grande vitesse.

### Armes « Mindustry » (11/12, `Content/Items/Weapons/WikiWeapons1211.cs`)

AAMG « Disperse », HPST « Malign », OPFT « Sublimate » (addon Tales of the Aquatic, dernière étape de l'Aquatic
Hypercomputer), laissées de côté faute d'image jusqu'à la récupération des fichiers au nom entre guillemets. Stats des
infobox ; rareté « C4 » (`RarityC4`) ; prix `{{value|0|0|0|0|5}}` : 5e pièce inconnue, **[choix]** vente 0 (lecture de
`gen_stats.py`). Recettes du wiki.
- **AAMG** : croix de tungstène (image du wiki) qui traversent les blocs, ×2,5 sur une cible qui ne touche aucun bloc
  solide (hitbox élargie de 2 px), Eradication 5 s. **[choix]** Sans munitions (la page n'en donne pas) ; dispersion
  0,04 rad ; son une fois sur trois (utilisation de 1 image).
- **HPST** : tenu, anneau du joueur (GIF du wiki, 82 px) : contact aux dégâts de l'arme ; Malicious Ring (dégâts magiques
  ×2, régénération ×2 : bonus et naturelle) à chaque joueur dont le centre est dans l'anneau (chaque client se l'applique).
  Utilisé : anneau au curseur (GIF du wiki, 54 px) qui suit la souris. **[choix]** Contact toutes les 20 images par
  ennemi ; l'anneau du curseur dure 2 s (jusqu'à l'utilisation suivante), tire un éclair toutes les 20 images vers
  l'ennemi le plus proche (50 blocs), à 1/4 des dégâts (400 sur 1600) ; éclairs chercheurs qui traversent les blocs.
- **OPFT** : rayon (image du wiki) qui traverse 8 blocs solides et 8 ennemis ; clic droit : Cyanocharged 10 s (image
  Cyanocharged dans la main et l'inventaire), rayon qui traverse tout, 500 % ; Eradication 5 s. **[choix]** Consomme du
  gel ; le Cyanocharge Cooldown (1 min) commence à la fin de la charge ; « plus dur à orienter » = la visée chargée
  tourne vers le curseur à 0,035 rad par image ; lueur verte = yeux verts, lumière et poussière vertes. Le « tank
  équipé » de la page est une capture du joueur : pas repris.

### Hydrabots Invasion (22/12, `Common/Events/HydrabotsInvasion.cs`, `Content/NPCs/Hydrabots/`, dans tous les modes)

- D'après la page : 1 chance sur 12 chaque nuit, 11 vagues au nombre exact d'ennemis, +50 % de vie et de dégâts dès la vague 8, fin si le joueur
  meurt ou quitte (rien n'est gardé, sauf « vague 7 finie » et « invasion finie », sauvés dans le monde).
- **[choix]** provisoire : débloquée par Umbrus tant que Sodis n'existe pas (les pages de ses matériaux disent « post-Umbrus ») ; vague 11 sans
  l'Ancient Cutter (boss cité, sans page ni image : à concevoir avec l'utilisateur).
- **[choix]** Statistiques (aucune sur le wiki), à l'échelle du Skyline Shark : Micron 9 000 PV, Advanctory 18 000, Hydrastatic 26 000, Walkbot
  28 000, Maskbot 22 000 (x1,3 / 1,5 / 1,7 par difficulté) ; détail sur la page de chacun, créée ce jour.
- **[choix]** Un tir par rang (1, 2, 3) pour les UFO et les Tesseractas ; Maskbot : 1,5 s de flammes, 1 s de repos, arrêtées par les blocs.
- **[choix]** 8 ennemis à la fois ; aucun autre ennemi n'apparaît à la surface ; un robot à plus de 160 blocs revient près du joueur.
- **[choix]** Electrolyte Matter : 1 à 3, 50 %, tous les robots ; Hydrastatic Energy : 1 à 2, 100 %, les Hydrastatic.
- Les deux essences tombent après la vague 7 (page de l'événement ; celle de Pulsing Night Essence, contradictoire, est corrigée).
- **[technique]** Icône de la page jamais mise en ligne : Micron UFO à la place. Musique de Martian Madness. TODO : Aerial Abysscent Crate (pas de page).

### Le Collector et ses Blueprints (22/12, `Content/NPCs/Collector/`, dans tous les modes)

- D'après la page : après Skeletron, un joueur doit être allé au fond du Dungeon ; il vend 6 objets, chacun débloqué par son Blueprint, repris
  dans l'inventaire au clic sur « Shop » (sa réponse d'abord, la boutique au clic suivant). Débloqué = sauvé dans le monde, ne tombe plus.
- **Pourquoi c'était urgent** : le Flint, qu'il est seul à vendre, est exigé pour entrer dans The Exosphere.
- **[choix]** Fond du Dungeon = sous le début de la couche Cavern (« voided dungeon enemies » n'existent pas).
- **[choix]** Sources des Blueprints, chances (les pages disent « rarely ») : Swift Sword 10 % (« Puff enemies » = Chaotic Puffer, tué avec
  l'Aspect of the End en main) ; Wrenching whip 2 % (tête des vers, après Ravager) ; Flint 0,5 % (silt à l'Extractinator ; aussi la slush, même
  type pour le jeu) ; Wrecking Ball 100 % (Guardian Defender en dernier) ; Emergency Door : porte Cosmilite dans le Shimmer.
- **[choix]** Hand Hook : sa page ne donne pas de source ; ennemis du Dungeon en Hardmode, 1 %. Écrit sur la page.
- **[choix]** Nouvelle page « Blueprint » ; noms « Blueprint (Swift Sword) » ; images à nous, à valider (`docs/SPRITES.md`).
- **[choix]** Pas de bonheur (la page n'en dit rien) ; flasque sous la moitié de sa vie, toutes les 30 s ; attaque en tournant, 30 dégâts.
- **[technique]** Une seule image sur le wiki : il glisse en se balançant au lieu de marcher. Emergency Door faite avec l'image posée du wiki.

### Exo Enemies et butins à condition (22/12, `Content/NPCs/ExoEnemies/`, `WikiLootCondition.cs`, dans tous les modes)

- Les sept Exo Enemies (Armada, Cube, Landmaster, Mine, Obelisk, Sentry, Sphere) ont les attaques de leurs pages au lieu de l'IA de zombie.
- **[choix]** Aura de l'Obelisk : 35 blocs, il s'active à 56 blocs d'un joueur ; rayon toutes les 5 s (visée 1,2 s, tir 1,2 s, dégâts de la page).
  Supercharged : Landmaster et Sphere +40 de défense (« energy shield »), Sphere et Armada plus rapides, Sentry à 180 px au lieu de 380.
- **[choix]** Exo Mine : sous la moitié de sa vie, elle explose après 7 s. « 39,916,800 block radius » est une blague : 11 blocs, mêmes blocs
  protégés que les explosifs du jeu. Elle ne lâche rien si elle explose. Pas de dégâts de contact (la page n'en donne pas), ni pour l'Obelisk.
- **[choix]** « Found on the Surface during daytime » : à la surface (forêt, jour) et sous terre pour la Mine, seulement après les Exo Mechs,
  poids 0,01, comme dans The Exosphere. Écrit sur les sept pages.
- Conditions de butin maintenant vérifiées : supercharged, après The Starborn Moth / Supreme Calamitas / Leviathan / Eye of Cthulhu, après
  Calamitas ou Plantera, Pre-Hardmode (IOU an item, avec le butin normal), pas de Boss Checklist (Genesis du Wulfrum Megamechwyrm).
- Elder Berry : page = « all 3 Stamina Upgrades » : Dust Bunny, Magma Booster et Ever Ink utilisés, en Revengeance.
- **[technique]** Quand le jeu donne déjà l'objet avec la même condition (Energy Core, Solar Veil, Keelhaul...), sa règle reste (`keep`).
- Noxcalibur : 100 % si Umbrus n'est touché qu'avec l'Unloxcalibur en main et sans projectile (les debuffs ne comptent pas). **[technique]** En
  multijoueur le serveur ne voit que l'arme tenue.

### Arbres de craft du wiki (22/12, `tools/gen_crafting_trees.py`)

- **[choix]** Les diagrammes dessinés à la main (34 sur 37 étaient faux) deviennent des listes en arbre, écrites depuis les recettes du jeu.
  Un objet qui a sa propre page d'arbre y renvoie ; un objet répété n'est détaillé qu'une fois ; un objet de Terraria ne se déplie que par
  une recette de Terraria ; plusieurs recettes : la première. Total des matériaux de base en bas de page.

### Butins des pages d'objets et pêche (22/12, dans tous les modes)

- Les chances écrites avec leur condition (« 100% (After ...) », « 5% / {{expert|6.67%}} (Pre-Hardmode only) ») sont maintenant lues : Waraxe,
  Banana Clown armor (33 % par pièce), geodes de Meatmetal Sans, Mutated Truffle, Essences de Babil et de Rend. Si le jeu donne déjà l'objet, sa règle
  reste. Pas encore lues : chances par palier d'Acid Rain (Calamity les donne), Ogscule avec l'armure Ebonwood, Soma Prime de l'Exo Cube.
- Brimstone Fish : lave du Brimstone Crag, chance de la page (40 %, -10 Crate Potion, +10 avant Providence, +11 avant le Hardmode).
- **[choix]** Coralskin Foolfish et Scarred Angelfish (Hardmode) : Sunken Sea, une prise peu commune sur 3 (les pages ne donnent pas de chance).

### Attaques et apparitions des ennemis générés (22/12, `Content/NPCs/WikiEnemyAttacks.cs`, dans tous les modes)

- 16 ennemis reçoivent les attaques de leur page en plus de leur IA de Terraria (slimes à fléchettes, Life et Glacial Slime, Primal Aspid, Clockwork
  Bat, Side Mollusk, Frigidemon, Asura, Tenryu, Diviner Valkyrie, Banana Clown, Depressed Cephalopod, Evil Animatronic, Tall Man). Dégâts des
  projectiles : infobox. **[choix]** Cadences, portées, vitesses ; images de Terraria teintées (le wiki n'en a pas) ; glacier = projectile de 5 s,
  pas un PNJ ; Diviner Valkyrie : lances et vent seulement (pas les griffes, la foudre ni la quête). Le Tall Man n'a pas son effet d'écran.
- 12 ennemis qui n'apparaissaient jamais apparaissent où leur texte le dit : Banana Clown (nuit, avant le Hardmode), Mosquito, Death Slime (Dungeon
  après Polterghast), et pendant la Solar Eclipse après The Devourer of Gods : Cuboid Curse, Depressed Cephalopod, Evil Animatronic, Rodent.tmod,
  Glitch, Tall Man, Crimson Kaiju, Blue Demon ; Green Demon après Leviathan (sans la Green Demon Head, à trancher). **[choix]** Poids 0,004 à 0,08.
- Charm Gar : pêche pendant une Blood Moon après Providence ; **[choix]** une prise rare sur 6.
- Crown Jewel, Mastaba, Mysterious Manager et R.OST : faits le 22/12 (leur section plus bas).
- Deuxième lot : Everquartz (magie arc-en-ciel en chargeant), Glitch (7 corruptions au plus, en morceaux d'images de Terraria), Cuboid Curse et
  Frost Imp (IA à nous : téléportation, tirs, piliers de feu ou blizzard), Charm Gar (4 charges anticipées puis bombe), Blue Demon, Crimson Kaiju.
  **[choix]** Le blizzard ne s'arrête qu'en tuant le Frost Imp (pas de sort à détruire à part). Le Crimson Kaiju tue d'un coup, comme sa page :
  il s'arrête 0,7 s avant de saisir, portée de 8 blocs ; sa mâchoire tue aussi. Blue Demon : bras = main d'ombre de Terraria en bleu, immobilise
  1 s ; dents = os, ralentit 3 s ; pas de musique de poursuite.

### Great Sand Shark (22/12, `Content/NPCs/GreatSandShark/GreatSandSharkFight.cs`, dans tous les modes)

- Le combat de la page remplace l'IA de Calamity (GlobalNPC, `PreAI`) : trois phases (66 % et 33 % de vie), horde de Sand Sharks entre les deux
  premières, neuf attaques. Stats, butin, dessin et apparition ne changent pas. Dégâts des projectiles : infobox.
- **[choix]** Horde : 5 / 6 / 8 Sand Sharks, boss intouchable et sous le sable tant qu'il en reste, 45 s au plus. Hors du désert : attaques deux fois
  plus rapides, dégâts doublés (la page dit « drastically »). Cadences, vitesses, nombre de projectiles, Sandnado de 56 blocs qui suit les dunes et
  s'arrête à un mur de 7 blocs, attente du tir de dents de 25 % à 100 % du maximum selon la distance.
- **[choix]** Images : dents de Calamity, Tooth Bomb et Tooth Ball = boule de dents de l'Old Duke teintée, Sandnado de Terraria assombri.
- Pas fait : l'animation de mort (le corps s'efface dans la tempête, il reste les os). Pas de méthode de Taming.

### Modèles cassés du wiki (22/12)

- **[technique]** `Template:NPC debuffs/dpl`, appelé par 36 pages de debuffs, n'existait pas sur le Fandom : écrit sur le modèle de `Item debuffs/dpl`
  (durée lue dans `duration` ou `debuffduration`, « ? » si la page n'en donne pas). Appels à des modèles absents retirés de 13 pages ; Dung Defender :
  le succès « Honour » (Hollow Knight) est retiré, il n'existe pas dans le mod.

### Jelly Monsoon (22/12, `Common/Events/JellyMonsoon.cs`, dans tous les modes)

- **[choix]** C'est la Slime Rain de Terraria une fois King Slime vaincu : toutes les 1,7 s, un slime de la liste de la page tombe près de chaque
  joueur en surface (7 au plus autour de lui, pas dans un village). La liste s'allonge à chaque boss vaincu, comme sur la page.
- Absents, car ils n'existent pas en jeu : Beetle, Cheese, Divine, Yharon, Exo, Rust, Natrisodic et Esseric Slime, Slimaroz.
- Pas repris : 1 chance sur 3 600 par image (une pluie par minute en moyenne) et l'Overloaded Sludge qui la lance, car il appelle déjà The Slime
  God. La page le dit. `/wikievent jelly monsoon` pour tester (King Slime compte alors comme vaincu dans ce monde).

### Cyber Draedon (22/12, `Content/NPCs/CyberDraedon.cs`, dans tous les modes)

- Clic droit sur un Lab Hologram Projector avec le Bloody Vein en main : le projecteur explose (rien n'est rendu) et le mini-boss apparaît. Vie selon
  l'avancement, dégâts en part de la vie du joueur, répliques : la page. **[choix]** Le Bloody Vein est consommé ; un seul Cyber Draedon à la fois ;
  cycle de 3 s : deux coups puis une charge ; lame = onde de Terraria teintée en rouge.

### Stained Mountains (22/12, `Content/Biomes/StainedMountains.cs`, dans les deux modes)

- Page : biome de l'Epilogue, créé quand l'invasion Hydrabots est vaincue en Revengeance ; hauts pics de Titanic Shale, Titanic Snow et Thorium Ore ;
  labo de Draedon ; le jour, de la neige ferme les deux entrées, elle disparaît la nuit ; pas d'ailes la nuit.
- **[choix]** Il suffit que l'invasion ait été vaincue et que le monde soit en Revengeance (même activé après).
- **[choix]** Emplacement : la bande de 300 blocs la plus vide de la surface, à plus de 150 blocs du point de départ, loin des plages, du donjon et des
  joueurs. Rien de construit n'est remplacé (seulement les blocs naturels) ; bande refusée au-delà de 40 blocs construits. Aucune place : un message, puis
  un nouvel essai à chaque aube. Montagnes posées sur le sol, racines de 12 blocs.
- **[choix]** Labo : celui de la glace de Calamity (77 × 92, `SchematicManager`), portes au niveau du sol, un tunnel par côté. Bouchon de 8 colonnes
  d'Invincible Titanic Snow, posé ou retiré colonne par colonne, jamais sur un joueur. Coffres : Thorium, pièces de labo, cellules, potions, platine
  (la page ne donne aucun trésor).
- **[choix]** Compte comme un biome de neige (fond, musique, ennemis). Horizon, Shielded Flare et Merui n'ont pas de page : pas faits.
- Pioches des pages : Titanic Snow et Darksand 350, Titanic Shale et Thorium 400. **[choix]** Insensibles aux explosifs, sinon la pioche ne sert à rien.
- « Affected by gravity » : Titanic Snow, Darksand et Exoterrestrial Dust tombent (`Content/Tiles/FallingWikiBlock.cs`). **[technique]** Pas la Skylac Sand
  ni la Grimesand : le bord du Sky Abyss et les îles volantes s'écrouleraient.
- Exoterrestrial Dust : dunes au fond de The Exosphere (page), pioche 250 (Blossom Pickaxe). **[technique]** Sol d'Aeroplate caché dessous.

### Pages spéciales du wiki en ligne (22/12)

- **[technique]** `Module:Item` ne lit la taille d'une image que si aucune taille n'est donnée : cet appel est « coûteux » pour
  MediaWiki (99 au plus par page). Main Page, Enemies et Challenges passent de 231, 263 et 106 appels à 0.
  `tools/miraheze_compat.py` suit la nouvelle ligne.
- **[technique]** Redirections en boucle du Fandom (Rogue, Rogue Class, Rogue Stealth, Rogue weapon(s), Throwing weapon) : elles mènent à
  *Spy*, *Spy stealth* et *Spy weapons*, les pages qui décrivent la classe.
- **[choix]** *Whips* et *Whip* se renvoyaient l'une à l'autre : *Whips* devient une vraie page, avec le tableau des neuf fouets (son
  modèle de ligne, `Whips/dpl`, existait déjà). Catégories Whips, Darts, Dart guns et Soul items créées.
- **[choix]** Dung Defender : le modèle absent `Stagger` est remplacé par une liste, avec les intitulés du wiki de Hollow Knight.

### Vers sans corps et multijoueur (22/12, `tools/showcase/mp_check.py`, `Common/Debug/MultiplayerCheck.cs`)

- **[technique]** `mp_check.py` lance un vrai serveur et un vrai client sur le PC, invoque chaque boss (16 s) ou tous les ennemis par groupes de
  huit (`--enemies`), et compare ce que voient les deux côtés. Un compteur utilisé par le serveur seul est signalé aussi : lire le code.
- **[technique]** Bronze Serpent, Secretary, Esserwyrm et Yharim Worm n'avaient plus de corps depuis leur création, même en solo : leurs
  segments étaient créés avec des paramètres décalés d'un cran. Contrôle ajouté à l'auto-test (`Common/Debug/WormCheck.cs`, dix vers).
- **[technique]** `Content/NPCs/WormSegment.cs` : le jeu n'envoie pas `realLife` aux clients, et un segment reçu avant sa tête se
  supprimait chez le joueur (Wulfrum Excavator, Cosmic Guardian invisibles sauf la tête). Le segment attend sa tête ; le serveur décide de sa mort.
- **[technique]** `DirectionTo` / `DirectionFrom` de Terraria donnent NaN entre deux points identiques : Lave Rugamarius tenait le joueur en son
  centre et, en le lâchant, lui faisait perdre sa position pour de bon. Tous les appels du mod passent par `SafeDirectionTo`.
- **[technique]** Secretary : la lumière d'un joueur n'est connue que de son écran ; chaque joueur l'envoie au serveur (The Void seulement), qui
  choisit la proie. Xeroc : le serveur choisit seul ses téléportations et la longueur de ses charges. Racines de Phytogen : pas de lecture hors du monde.
- **[technique]** 66 sons d'attaque n'étaient joués que par le serveur, donc muets en multijoueur : `Common/ServerSound.cs` les envoie aux
  joueurs. À utiliser à la place de `SoundEngine.PlaySound` dans tout code réservé au serveur.
- **[technique]** Xeroc : en phase 1, une fois ses quatre attaques tirées, il pouvait ne plus avoir de choix pour la cinquième ; l'erreur le
  faisait disparaître, même en solo (environ un cycle sur dix). Le tirage recommence alors parmi toutes sauf la dernière.
- **[technique]** Wiki en ligne : `{{item}}` n'affiche que le texte quand l'image n'est pas dans `Module:Item/files` (liste écrite par l'export) ;
  avant, le nom apparaissait deux fois, dont une en lien rouge vers le fichier (481 pages).

### Mastaba, Mysterious Manager, R.OST et Crown Jewel (22/12, `Content/NPCs/Mastaba.cs`, `WikiEnemyAttacks.cs`)

Les quatre derniers ennemis du wiki qui n'apparaissaient jamais. Pareil dans les deux modes.

- **Mastaba** : Holy Water lancée sur le premier Sepulcher de Supreme Calamitas. Le Sepulcher et ses Brimstone Hearts disparaissent, la main
  apparaît, le second Sepulcher (8 % de vie) ne vient pas. Lancée sur le second : un éclair blanc parcourt ses segments, rien d'autre.
  Intangible, sur un bord de l'arène à la hauteur du joueur ; 10 / 7 / 5 s de repos, 3 s de charge (1,5 s en Revengeance), puis traverse
  l'arène. Dégâts 300 / 450 / 500 / 525 et Abyssal Flames 5 s, pendant le coup seulement. Part avec Supreme Calamitas.
  **[choix]** Taille x1,6 ; coup à 52 px par image ; bande rouge sur le trajet pendant la charge ; hauteur figée la dernière demi-seconde.
- **Mysterious Manager** : Underworld (hors Brimstone Crag), immobile ; touché, il disparaît et laisse 2-3 blasters (+1 par difficulté) autour
  du joueur, qui tirent après 2 s dans la direction où ils regardent. Moon Burnt 2 s, une fois sur deux. **[choix]** Poids 0,02, un à la fois ;
  blasters à 300 px, tournés vers la position du joueur au moment où il touche ; rayon d'une seconde ; dégâts 25 / 29 / 33 / 38.
  Pas d'Anomaly 109 : ce meuble ne sert qu'à invoquer Monstro, laissé de côté.
- **R.OST** : surface, à toute heure, après Moon Lord (poids 0,02), et avant le Hardmode très rarement (0,0005). PV et dégâts x2 après The
  Devourer of Gods, x4 dans l'Epilogue (Supreme Calamitas et Exo Mechs vaincus). Un coup sur dix : dégâts doublés, brise la défense, Dazed 1 s.
  **[choix]** Court à 9 px par image ; toutes les 8 s, une fois sur trois ou s'il ne voit pas le joueur, charge à travers les blocs.
- **Crown Jewel (enemy)** : c'est le Ruby Jewel de King Slime dans Calamity ; il prend le nom et les valeurs de sa page (l'ennemi en double,
  qui n'apparaissait pas, est supprimé).

### Puffs, Irate Bones et The Melter (22/12, `Content/NPCs/Puffs/`, `Content/NPCs/DungeonAndVoidWalkers.cs`)

Pareil dans les deux modes. Images, butin et valeurs : pages ; ce qui suit n'y est pas.

- **Puffs** (7) : **[choix]** gonflent à moins de 15 cases, pendant 1,5 s, jusqu'à 3 fois leur taille, puis 8 projectiles (ceux de Terraria :
  boue, sable, spores, glace, eau, feu, fromage). Tué à temps, il n'éclate pas ; s'il éclate, il ne donne rien. Poids 0,03, un de chaque à la fois.
- **Cheese Puff** : espace, après Moon Lord (poids 0,01). Vie de la page appliquée telle quelle : 940 000 / 9,4 millions / 94 millions.
  **[choix]** Il se dégonfle et recommence au lieu de mourir, sinon personne n'aurait le temps de le tuer pour son Cheese.
- **Irate Bones** : Dungeon dès le Hardmode (poids 0,08). **[choix]** Pas d'image : Armored Skeleton de Terraria en rouge, comme le décrit sa page.
- **The Melter** : Pure Dark de The Void, après Plantera, un à la fois (poids 0,04). **[choix]** La page ne donne ni dégâts ni image : 140 au
  contact, 100 pour le sang (Poisoned 10 s) ; Blood Zombie sombre et plus grand ; à plus de 30 cases ou trop haut, saut ou salve au hasard.

### Huit accessoires qui n'étaient que des matériaux (22/12, `Content/Items/Accessories/Lot1222/`)

Type « Crafting material » et type2 « Covering » : `gen_items.py` en faisait des matériaux sans effet. Ils sont maintenant dans son
`HANDWRITTEN`. Pareil dans les deux modes ; effets, dégâts et prix : pages. Ce qui suit n'y est pas.

- **[choix] Recettes que le wiki ne donne pas** (écrites dans les registres de `wiki/`) : Illucenic Eye = 10 Gravitation Potion, 6 Lens,
  8 Luminite Bar ; Eye of Architectory = Illucenic Eye, Architect Whirlhammer, 10 Nebula Fragment, 8 Luminite Bar (Ancient Manipulator) ;
  Godterminal Arcanoid Base = Lunar Arcanoid Base, 10 Cosmilite Bar (Cosmic Anvil) ; Gel Sword = 12 Purified Gel, 30 Gel (Static Refiner) ;
  Hell Burst = son ancienne recette de Calamity ; Blood Relic = 5 Unholy Core, 2 Soul of Night (Mythril Anvil).
- **[choix] Butin que le wiki ne donne pas** (écrit dans l'infobox des pages, lu par `gen_loot.py`) : Venus Flytrap 10 % sur Plantera, Plumage Pow
  10 % sur Yharon ; Hateful Energy 5 % sur les ennemis du Dungeon après Plantera (la page dit « various enemies », sans chance).
- **Illucenic Eye** : **[choix]** un second clic droit remet l'ennemi à l'endroit. Ennemis à icône sur la carte = minibosses, pas touchés.
- **Eye of Architectory** : **[choix]** clic gauche toutes les 0,75 s ; marque perdue si l'ennemi meurt ou si l'accessoire est retiré ; « babilplate » =
  Elumplate teintée en vert. Portée des blocs : 50 cases ; ils durent 15 s (page de l'Architect Whirlhammer), ne remplacent rien et ne donnent rien.
- **Lunar et Godterminal Arcanoid Base** : **[choix]** aura de 15 cases ; un cluster toutes les 1,5 s, jusqu'à 50 cases. Les bases ne prennent pas de place de
  serviteur, comme l'Arcanoid Orb.
- **Astral Pearl, Glittering Astral Eye** : **[choix]** guidage léger (au plus 1,7 degré par image, à 20 cases, en vue directe) ; ni serviteurs, ni
  tourelles, yoyos, fléaux, lances, fouets ou objets tenus. 30 boules de feu au plus.

### Boss Checklist et guide de progression (22/12, `Common/Compat/BossChecklistSupport.cs`)

- Les 44 boss et mini-boss du mod sont déclarés au mod Boss Checklist, s'il est installé : le guide de progression le conseille et 47 pages en citent
  les messages. Pareil dans les deux modes, sauf The Cauldron et Mirage Mallah, cachés en Full Fandom (leur objet d'invocation n'existe qu'en Calamity++).
- **[choix]** Ordre : celui de la page Challenges et des phrases « intended to be fought after... », sur l'échelle de Calamity (Skeletron 6, Plantera 12,
  Moon Lord 18). Textes d'invocation : résumés des pages. Mastaba, Mysterious Manager et R.OST n'y sont pas (serviteurs d'un autre combat ou PNJ).
- Messages de disparition : ceux des pages, pour 20 de nos boss et 26 de Calamity, qui a réécrit les siens depuis (`despawnMessages` de `glossary.json`, lus par
  `gen_localization.py`). **[choix]** La couleur de Calamity est gardée.
- **[technique]** Pendant l'auto-test, les vers ne sont pas déclarés : Boss Checklist y cherche les records d'un monde qui n'existe pas. Vérifié en vraie partie (film).
- `Guide:Mod progression` : ajout de nos boss, de Caelus, de The Void, du Taming et de Genesis à leur étape ; Noxus y devient Umbrus, comme sur les autres pages.

### Relecture de `Guide:Mod progression` (22/12)

- Corrigé d'après le mod : classe Spy (nom en jeu), Umbrus appelé par le Genesis après le Boss Rush (la Vision of the Tyrant n'existe pas), Godseeker Yharim et l'Eschaton
  signalés comme pas encore dans le mod, fin de page (le développement de Calamity est terminé). Redirection Rogue Emblem → Spy Emblem.
- **[technique]** `{{guide header}}` ne fait plus de lien vers un numéro de version sans page (24 liens rouges).
- Liens rouges du wiki : 502 liens à une majuscule ou à un pluriel près corrigés dans `wiki/` ; 72 liens « X coverings » de la page Coverings remis sur « X armor ».
  **[technique]** `miraheze_export.py` (`vanilla_redirects`) : un objet, PNJ ou buff de Terraria cité sans page redirige vers le wiki Terraria (196). Masques, trophées, sacs,
  tables et établis du mod sans page : `mod_redirects.json`. Restent rouges les objets et ennemis cités sans page (décision en attente) et les noms de projectiles.
- Les guides de combat des boss de Calamity, écrits pour les versions 1.4.5 à 2.0.2, ne sont pas relus : leur bandeau donne la version.

### Recettes oubliées par les registres (22/12, les deux modes)

- Armures Abyssal et Hadopelagic : leurs pages donnent les ingrédients de l'ensemble entier (25 Hallowed Bar, 20 Lumenyl, 30 Depth Cells, 5 Living Shard ;
  20 Luminite Bar, 25 Abyss Bar, 10 Tarragon Bar, 35 Mollusk Husk), mais aucun registre n'avait les recettes. **[choix]** Partage entre les pièces (le corps en
  prend le plus) et stations : Mythril Anvil et Ancient Manipulator, comme Fathom Swarmer et Omega Blue.
- Ore Spawner Staff : « can be crafted with Antlion Bars ». **[choix]** 10 Antlion Bar à l'Iron Anvil.
- Plasma Rifle : « Musket/The Undertaker » était lu « Musket Undertaker », la recette du wiki ne s'appliquait pas. Cosmic Immaterializer : le registre disait
  Sanctified Spark, nom que Calamity a donné depuis à l'Energy Staff du wiki.
- Laissés sans source : tables et établis Miracle, Hypermonolith, Stiriatic et Repaired
  Shatterite (leurs blocs n'ont pas de page) ; Absolute Gel, Something et Essence of Absolute (cinq ingrédients sans page).

### Objets sans source : recettes historiques, Esseric Cake, Meld Gunk (22/12, les deux modes)

- **[choix]** Douze objets que le mod a remis en jeu ne se trouvaient nulle part : leur recette n'est que dans `Recipes_Historical_register`, que l'outil ignorait.
  Elle s'applique maintenant pour eux seuls (`historicalRecipes` de `tools/glossary.json`) : Aeries (deux recettes, comme sa page), Ancient Crusher, Crimsaber,
  Daylight, Moonlight, Defiled Feather, Demonic Pitchfork, Determination Breaker, Frostspark Bullet (deux recettes), Heart Rapier, Reaver Helmet, Reaver Mask.
  « Altar » = Demon Altar ou Crimson Altar. Restent sans recette les matériaux qui ne servent plus à rien : Ancient Feather, Ashen Key, Crystallite, Diamond Dust.
- **[choix]** « Craftable » d'après leur page, mais sans recette nulle part, post-Umbrus : Reinforced Acidplate et Noctiplate (Hellforge, 25 pour 1 Entropic Bar,
  25 Obsidian et 1 Corroded Fossil ou 1 Noctic Reactive Essence), leurs murs (4 par bloc, Work Bench), Void Artifact (15 Entropic Bar, 20 Entropic Frond,
  5 Auric Bar) et Brain of the Legendary (Brain of Confusion, 10 Entropic Bar, 5 Auric Bar) à la Draedon's Forge. Ajoutées aux registres de `wiki/`.
  Murs Reinforced Freezeplate et Redplate : leurs blocs ont été renommés sur le wiki (redirections) ; 1 Freezing ou Scorching Mindustrial Plating
  → 4 murs, et l'inverse (Work Bench).
- **Esseric Cake** (`Common/World/EssericCake.cs`) : 5 % de l'Esseric Ore du Sky Abyss si celui-ci apparaît un 1er avril (date de l'ordinateur ou du serveur).
  En avoir un dans l'inventaire donne Evercold et change l'image, le nom et l'infobulle de tous les autres objets de l'inventaire ; le vendre coûte 22 pièces de cuivre.
  **[technique]** Seul l'affichage change : les objets gardent leur vrai nom et leurs effets.
- **Meld Gunk** (`Common/World/MeldGunk.cs`) : remplace au hasard les blocs astraux des Cavernes, en Hardmode, 20 minutes après l'arrivée de l'infection ; indestructible,
  explosifs compris. **[choix]** Une seule horloge par monde (pas une par bloc), lancée par le premier bloc astral des Cavernes ; un bloc sur quinze à chaque mise à jour
  aléatoire, soit quelques heures de jeu pour une zone entière. L'Astral Ore n'est pas touché. L'objet reste introuvable, comme le dit la page.

### Wiki : pages au passé d'objets remis en jeu (22/12)

- **[choix]** Le bandeau `{{historical content}}` (« removed or replaced », « does not apply to the current version ») est retiré des 54 pages dont l'objet, l'ennemi
  ou l'effet existe dans le mod et s'obtient, et leur texte passe au présent (Aeries, Armageddon, Iron Heart, Skullmasher, Frigid Bar...). L'historique et les
  anecdotes sur les anciennes versions restent au passé.
- **[technique]** Dans le même lot : 25 pages aux liens, modèles ou tableaux mal fermés réparées ; Crumbling (page vide dans le dump) redirige vers Armor Crumbling.
- Gardent le bandeau : ce qui n'a pas de source en jeu (Ancient Feather, Ashen Key, Crystallite, Diamond Dust, Lacoplasm,
  Charger Test Item, Mossy Gravel Wall, âmes des élémentaires et Ultimate Soul), Silva Stun et Omnislime.

## Archivist, XO-Tell, Derelict Brick et Aurikia-5220 (22/12, `Content/NPCs/Archivist/`, `AurikiaMenu.cs`)

Pages de l'addon inventé « Distorted Memories », faites comme le reste du contenu inventé, pareil dans les deux modes. Il
manquait le XO-Tell pour que l'Aurikia-5220 soit fabricable.

- **Archivist** : créé avec le monde (page) ; **[choix]** dans un monde plus ancien, il arrive dès qu'une maison est libre.
  « knockback = 35 » lu comme 35 % de résistance. **[choix]** Tortues : 30 dégâts, une par seconde environ, sautent vers
  l'ennemi le plus proche (30 blocs), explosion de 80 px.
- **[choix]** Sujets de conversation : ceux d'un boss (Scourge, Crabulon, Cryogen, Calamitas Clone) après sa défaite, puisque
  les réponses en parlent au passé.
- **[choix]** Réparations : une à la fois par joueur, temps réel (même jeu fermé), objet à reprendre chez lui. Des six lignes de
  la page, seule celle du Derelict Brick existe : les cinq autres citent des objets sans page (Fusion Fueler, Step Enhancer...).
  Elles s'ajouteront d'elles-mêmes si ces objets sont créés.
- **Derelict Brick** : un dans chaque Starter Bag (la page le réservait à l'addon). **XO-Tell** : rareté « a » sur la page →
  **[choix]** 1 (bleue).
- **[choix]** Appel : une réplique habituelle du PNJ, gardée dans les messages (40 au plus). Contacts de la page déjà rencontrés ;
  « Beautician » = Stylist, « Bartender » = Tavernkeep, « Auric Veteran » n'existe pas (retiré de la page). L'Archivist écrit de
  lui-même au passage en Hardmode, après le Calamitas Clone et The Devourer of Gods (ses répliques de la page). Pas de sonnerie :
  l'origine du fichier `ExoPhoneRingtone.mp3` n'est pas connue.
- **Aurikia-5220** : menu en cercle (13 destinations). **[choix]** Une dimension n'est proposée qu'après y être déjà allé (sinon elle
  saute la progression) ; depuis une dimension, seul Spawn marche et en fait sortir. Clic droit : téléphone. Plans et lore du
  journal de messages : pas faits, retirés de la page. **[choix]** « 1 par joueur » : pas fabricable tant qu'on en possède un.
  **[technique]** Laboratoires : position gardée par Calamity ; vide dans les mondes d'avant 1.5 (page). En multijoueur, le serveur
  fait la téléportation (paquet `LabTeleport`).

### Onyx Overlord's Gunsaw (22/12, `Content/Items/Weapons/Melee/OnyxOverlordsGunsaw.cs`, dans tous les modes)

- Page : 6514 dégâts au contact, critique 23 %, hache 9001 % (le jeu affiche 9000 %, multiple de 5), lames de 8 % à 20,56 % des dégâts en 1,5 s de charge, retour des lames
  en cercle après le curseur ou la portée maximale, arbres coupés net, rafales de balles.
- **[choix]** Portée des lames de 15 à 55 blocs selon la charge ; une lame toutes les 0,1 s ; rafale de 4 balles toutes les 0,3 s, à
  8 % des dégâts chacune (la page ne donne pas leurs dégâts), sans consommer de munitions (la page n'en cite pas). Le contact touche toutes les 8 images.
- **[choix, provisoire]** Recette sans les Onyx Gun Parts (objet cité sans page, question ouverte dans `docs/OBJETS_CITES.md`) : 1 Onyx
  Gunblade, 1 Photon Ripper, 20 Shadowspec Bar, Draedon's Forge. La recette complète de la page revient dès que l'objet existe.
- **[technique]** Écrite d'après la page seulement (sa page la dit issue de CalRemix, dont aucun code n'a été lu ni repris).

### Bandeaux d'état du wiki (22/12, `tools/miraheze/status_overrides.json`)

- **[choix]** 44 pages ne portent plus « à faire » : contenu présent dans le mod ou le jeu (Astral Lash, Exo Enemies, Venom, Effigies...),
  listes sans bandeau (Bars, Ores, Whips, Wings...), contenu retiré raconté au passé en « historique » (Brimstone Key, Stress, Life Seeker...).

### Otherworldly Log (22/12, `Content/Items/DraedonMisc/OtherworldlyLog.cs`, dans tous les modes)

- Page : utilisé, il affiche la page en langue de Draedon (image du wiki). Clic ou Échap pour fermer.
- **[choix, provisoire]** Sa source, l'Ultimate Boss Rush, demande 21 boss qui n'existent pas : en attendant, la fin du Boss Rush le donne à
  chaque joueur, avec le Rock de Calamity. Rareté « a » de la page (illisible) → 16 (Epilogue).
- **[technique]** Challenge Progress Bar et Arena Block existent dans Calamity (barre de vie des boss, arène de Supreme Calamitas) : bandeau « dans le jeu ».

### Aliments et potions du Fandom (22/12, `Common/Legacy/FullFandomFoods.cs`, Full Fandom seulement ; Chum Bucket dans tous les modes)

- Suite de la liste « inventions qui changent la nature d'un objet » de `docs/DIFF_FANDOM.md` : en Full Fandom, Seafood (Well Fed 15 min) et Forgotten
  Dragon Egg (Exquisitely Stuffed jusqu'à la mort) se mangent, The Syringe (Plagued Wrath 30 min) et Wulfrum Screwdriver (débuff 8 min) se
  boivent. En Calamity++, objets de Calamity inchangés (invocation, familier Akato, seringue lancée, épée courte).
- Aquatic Scourge : 20 Chum Buckets dans la Sulphurous Sea l'appellent (page du boss), dans tous les modes ; en Full Fandom c'est le seul appel,
  avec l'apparition naturelle. **[choix]** Comptent les seaux utilisés comme appât et ceux jetés dans l'eau, à moins de 120 blocs du joueur.
- **[choix]** « Jusqu'à la mort » = 1000 heures, durée cachée dans l'infobulle (l'icône du buff affiche « 42 d »). L'œuf ne s'empile pas (page).
- **[choix]** Plagued Wrath : -8 % de défense sur le total. Screwdriver : +1 ennemi traversé pour les projectiles qui en ont un nombre limité ; icône
  « Screwdriver (debuff) » du wiki (le débuff n'a pas d'image à lui).
- The Syringe tombe du Plaguebringer Goliath par 15 à 30 (50 %) en Full Fandom ; **[technique]** en plus de l'unique seringue du tirage d'armes de
  Calamity.
- Restent dans la liste : Death Whistle (arme), Warloks' Moon Fist, Baroclaw, Wulfrum Scaffold Kit...

### Geyser Shell et Momentum Capacitor du Fandom (22/12, `Common/Legacy/FullFandomOddities.cs`, Full Fandom seulement)

- Geyser Shell : balle à tête chercheuse (19 dégâts), 28 à 76 par Baby Flak Crab attrapé (5 %). **[choix]** Départ à 40 % de la vitesse, +4 % par image,
  30 au plus, virage limité ; image du familier de Calamity, nuage de vapeur derrière.
- Momentum Capacitor : tant que le bouton est tenu, les serviteurs accélèrent de 2 % par image, 500 % au plus. **[choix]** Ils parcourent plusieurs
  fois leur propre vitesse par image, leur IA n'est pas touchée ; un serviteur immobile ne change pas. L'accélération du joueur (Calamity) est retirée.

### Sept objets inventés par le Fandom (22/12, `Common/Legacy/FullFandomInventions.cs`, Full Fandom seulement)

Suite de la liste « inventions » de `docs/DIFF_FANDOM.md`. En Calamity++, objets de Calamity inchangés ; chaque page dit ce que fait l'autre mode.

- **Death Whistle** : arme sans classe (page) à 10 mana, notes de musique ; Temporal Sadness et Confused 3 s, jamais sur un boss. **[choix]** Le clic
  droit appelle toujours Meatmetal Sans, sans mana : l'objet que la page du boss donne pour le rappeler (Suspicious Looking Fan Theory) n'a pas de
  page. Les notes ondulent et touchent 2 ennemis (images de Calamity). Cri du sifflet à 35 % du volume, un seul à la fois.
- **Warloks' Moon Fist** : accessoire de mêlée (valeurs de la page). **[choix]** Nightwither 4 s, buff Moon Fist 5 s, immunité à la lave 7 s. La mise
  à mort (10 %) épargne les boss et leurs parties. Pas fait : l'effet sur les coups des PNJ, et le non-cumul avec le Fire Gauntlet.
- **Wulfrum Scaffold Kit** : le joueur monte de 5 blocs par seconde sur un pilier de blocs qui durent 10 s ; une ferraille tous les 40 blocs (page).
  **[choix]** La montée dure tant que le bouton est tenu ; plafond, monture ou grappin l'arrêtent. Blocs : tuyaux temporaires de Calamity.
- **Quiver of Nihility** : +30 % de dégâts des flèches ; chaque flèche tirée est suivie d'une flèche d'ombre (mêmes dégâts, tête chercheuse après
  2,67 s). **[choix]** Elle traverse les blocs ; particules de vide : un quart des dégâts, 40 au plus par joueur, carrés noirs et violets.
- **Relic of Ruin** : 12 flèches par paires plus ou moins écartées, vitesse qui pulse ; Ichor et Marked for Death. **[choix]** 5 s, tête chercheuse à
  20 blocs, sans mana ; 1 dégât (page).
- **Dimensional Soul Artifact** : seulement un morceau de Cosmilite qui tourne autour du joueur. **[choix]** Image de la Cosmilite Bar.
- **Baroclaw** : +10 défense ; l'objet ou la touche (**[choix]** J) appelle deux pinces au curseur, qui attrapent l'ennemi le plus proche et le tiennent
  5 s là où elles sont apparues (**[choix]** relâché dans des blocs, il revient où il a été attrapé). **[choix]** Portée 50 blocs, une paire à la fois, un coup de 15 toutes les demi-secondes (la démonstration du wiki
  montre des coups répétés). **[technique]** Image des pinces découpée dans l'animation de la page.
- Restent dans la liste (les quatre premiers faits le 23/12, plus bas) : Tracking Disk, Yateveo Bloom, Marksman Bow, Eye of the Storm, colliers de requin...

### Encadrés de navigation du wiki (22/12, `tools/check_navboxes.py`)

- 349 pages d'objets n'étaient citées dans aucun des cinq grands encadrés (`Template:Master Template ...`) : rangées par type et par époque, d'après la page
  « Weapons » pour les armes et l'introduction des pages pour le reste. Les objets de The Cauldron sont en Pre-Hardmode. L'outil liste ce qui manque.
- Pages « Weapons » (10 armes) et « Pets » (2 familiers) complétées ; introductions qui nommaient un autre objet corrigées (Flint, Flare Blade,
  Tetrachromancy), Zweihandromeda remise en forme.

### Clockwork Bow et Violence du Fandom (22/12, `Common/Legacy/FullFandomMechanics.cs`, Full Fandom seulement)

- **Clockwork Bow** : tire des Cogs (munition, vendus par la Steampunker), tir automatique ; Precision Blast tous les 50 coups au but ; dégâts, recul et
  vitesse doublés à 100 blocs de la Steampunker (page). **[choix]** Dispersion de 15° de chaque côté. La formule de la page (dégâts de base à la
  puissance du nombre de coups) donne des nombres absurdes : le n-ième coup met en réserve 2n/50 de ses dégâts, le Precision Blast fait donc 51 fois
  les dégâts d'un rouage. Il part du joueur vers le dernier ennemi touché.
- **Violence** : **[choix]** 10 Violence Points par coup de la fourche qui tourne, donc 250 coups pour les 2500 de la page ; le coup suivant fait 425 fois
  les dégâts et est un coup critique (+340 % de chance = toujours). Le lancer du clic droit, que la page ne décrit pas, ne donne ni n'utilise de points.
  L'infobulle affiche le total. Les points sont perdus en quittant le monde.

### Listes Debuffs et Enemies du wiki (22/12)

- **[choix]** Page Debuffs : les 15 debuffs du système d'éléments ont leur propre tableau (« From the Elemental System »),
  et 12 autres debuffs du mod absents de la page sont rangés dans les tableaux existants. Effets et infobulles recopiés
  de l'infobox de chaque page ; la colonne « From » vient des pages qui les citent. Envoidment, que rien n'inflige, n'y est pas.
- **[choix]** Page Enemies : 9 ennemis ajoutés à leur stade (Estranged Son, Giant Skeleton, Irate Bones, Mega Flocko,
  Tempest Toddler, Crackling, Elemental Spawns, Green Phantom, Blue Demon). Les serviteurs de boss retirés n'y sont pas.
- **[technique]** `wiki_index.py` inscrit seul dans `wiki/index.json` les pages de `wiki/Main` qui n'y sont pas.

### Nanoblack Reaper et Wulfrum Acrobatics Pack du Fandom (22/12), Full Fandom seulement

Code : `Common/Legacy/FullFandomReaper.cs`. En Calamity++, les deux gardent le fonctionnement de Calamity.

- **Nanoblack Reaper** (page) : bouton tenu 10 s, 75 lames par seconde, puis lancer qui traverse une fois chaque ennemi à
  75 blocs et explose à 50 % des dégâts ; soin de 93 PV par seconde tenu sans charger ; attaque furtive : 575 lames et rayon triplé.
  - **[choix]** Une lame fait 5 % des dégâts de l'arme (la page ne dit rien) ; rayon de l'explosion 20 blocs (60 en furtif).
  - **[choix]** Relâché avant 10 s, il n'est pas lancé. Le clic droit de Calamity (Focus Flurry) n'existe plus.
- **Wulfrum Acrobatics Pack** (page) : sauts en l'air, fenêtre de 30 images divisée par deux à chaque saut (1 au moins),
  30 sauts par Energy Orb. Les grappins et la vitesse du sac de Calamity n'existent plus.
  - **[choix]** La fenêtre s'ouvre quand le joueur commence à tomber ; ratée, il faut toucher le sol pour recommencer.

### Tracking Disk, Yateveo Bloom, Marksman Bow, Exotic Pheromones en Full Fandom (23/12)

`Common/Legacy/FullFandomArsenal.cs`. En Calamity++, objets de Calamity avec les valeurs du wiki, comme les lots précédents.
- **Tracking Disk** : le disque reste dans l'inventaire pendant le vol (quitter le monde ne le fait pas perdre), puis tombe usé
  après sa frappe ; 4 frappes, un bloc ou une furtivité le détruisent pour de bon, comme le dit la page. Charge 50, 0,08 par
  lancer. **[choix]** : détection à 25 blocs, une seconde d'orbite, retour intact sans cible, usure affichée dans l'infobulle ;
  les blocs ne le cassent qu'en ligne droite (sinon il casserait sur presque chaque ennemi au sol).
- **Yateveo Bloom** : lance abattue devant le joueur, une rose au sol par coup ; clic droit, lance jetée qui éclate en 12
  pétales. **[choix]** : sol cherché à 6 blocs sous la pointe, 3 roses au plus, 3 s, un tiers des dégâts deux fois par
  seconde, une chance sur deux de deux pétales toutes les 45 images ; pétales de Terraria (Flower Petal).
- **Marksman Bow** : 3 flèches à la fois. **[choix]** : 5° de dispersion, vitesse de 80 à 120 % ; sur une pièce de Midas Prime,
  mêmes bonus de dégâts que les Marksman Shots de Calamity, vitesse doublée.
- **Exotic Pheromones** : munition du Flare Gun, dans le désert, de jour. La page dit « désert », son infobulle « jungle » :
  le texte et le boss disent désert, donc infobulle corrigée en Full Fandom (page et jeu). **[choix]** : le boss n'est en
  colère ni dans le désert ni dans la jungle (son infobox garde la jungle) ; appel après une demi-seconde de vol.
- Eye of the Storm : rien à faire, la valkyrie de Calamity fonce déjà sur les ennemis (20 images d'immunité, comme la page).

### Infobulles du wiki sur les objets officiels (23/12)

- **[choix]** En Full Fandom, 55 objets de Calamity qui font déjà ce que dit leur page en prennent le texte (phrases d'ambiance, invocations, stations,
  fruits de vie, armes décrites avec d'autres mots) : liste `PAGES` de `tools/gen_tooltips.py`. En Calamity++, le texte de Calamity reste.
- L'auto-test relève les infobulles réellement affichées (Calamity et notre mod) ; `tools/check_tooltips.py` les compare aux pages :
  `reports/tooltips.md` donne ce qui reste à refaire en Full Fandom (« wiki seul », « wiki, ancienne »).
- Un objet dont le jeu fait plus ou autre chose que sa page (Dragon Rage, Helium Flash, Illustrious Knives, Nucleogenesis...) garde
  le texte de Calamity tant que son fonctionnement n'est pas refait.
- **[technique]** Une infobulle remplacée perd aussi le détail des debuffs (Left Control) que Calamity ajoute pour son propre texte.
- **[choix]** 269 pages donnaient l'infobulle de Full Fandom comme si elle valait partout. Quand le jeu en affiche une autre en Calamity++, la page
  donne maintenant les deux : `{{mode|texte de la page|<br/>texte du jeu}}`, écrit par `tools/gen_plus_tooltips.py` d'après le relevé de l'auto-test
  (touche = « the assigned hotkey », valeurs du moment retirées). Un objet porté pour Full Fandom (Night's Gaze) prend en Calamity++ le texte de l'objet
  de Calamity qui le remplace (Vega). Les pages où le jeu diffère aussi en Full Fandom ne sont pas touchées : l'objet y reste à refaire.
- **[technique]** `wiki_index.py` ignore les champs de plus de 300 caractères : la limite porte sur la valeur Full Fandom seule.
- Lignes de nos objets qui manquaient : Jewel Core, Uncharged Flahium, Digital Cheese Spear.

### Alcools (23/12)

- En Full Fandom, les 20 boissons de la Drunk Princess et du Keg ont les effets, la durée et les soins de leur page
  (`Common/Legacy/FullFandomAlcohols.cs`) ; en Calamity++, les effets de Calamity 2.2 restent. L'empoisonnement à l'alcool
  (plus de 3 doses, Everclear en compte 2) est déjà celui de la page.
- **[choix]** Le prix (défense, régénération) se paie toujours ; seul le bonus de la Bloody Mary, de la Tequila et de la Tequila
  Sunrise dépend de la Blood Moon ou du jour.
- **[choix]** Grape Beer, Red Wine et Margarita soignent : elles ne sont donc pas bues par la touche Quick Buff.
- **[choix]** Fluorescent Vodka : -10% de défense (infobulle), pas -20 (texte de la page, corrigé dans `wiki/`).
- **[choix]** Margarita : « most debuffs » = la liste de la page, partagée avec la Purified Jam. L'immunité au froid du Death Mode
  n'est pas faite (ce froid n'existe plus dans Calamity).
- **[choix]** Caribbean Rum avec Featherfall et la touche haut : montée lente, 2 pixels par image au plus.
- **[choix]** Baguette : son buff (5 minutes) est toujours donné et ne fait rien seul ; il porte le Red Wine à 250 PV et -4 de régénération.
- L'accessoire IV Drip, absent du wiki, garde les effets de Calamity dans les deux modes.

### Accessoires de Calamity refaits en Full Fandom (23/12)

24 accessoires dont la page décrit d'autres effets que Calamity 2.2 (`Common/Legacy/FullFandomAccessories.cs`, `FullFandomSharks.cs`). Calamity++ garde ceux de Calamity
(une note le dit sur chaque page). Valeurs de la page, sauf :

- **[choix]** **Eldritch Soul Artifact** : 2 sbires (infobulle et version 2022) ; le texte de la page disait 1, corrigé.
- **[choix]** « Moderate amount of light in the Abyss » (**Lumenous Amulet**, **Blazing Core**) : autant qu'une Night Owl Potion.
- **[choix]** **Blazing Core** : le soleil n'attire pas les boss ni les ennemis insensibles au recul ; portée 600 px, un coup toutes les 10 ticks.
- **[choix]** **Core of the Blood God** : le délai de 20 s du contact divisé par deux n'a pas d'icône.
- **[choix]** **Dark God's Sheath** : 3 météores par attaque furtive, moitié des dégâts de l'arme chacun, du ciel vers le curseur. La phrase de la
  page Vampiric Talisman (« 100% de critique sur les attaques furtives ») n'est pas reprise : la page de l'objet ne le dit pas.
- **[choix]** **Void of Extinction** : 2 boules de feu toutes les 10 s, qui laissent un brasier de 1,5 s ; Brimstone Flames 3 s.
- **[choix]** **Gravistar Sabaton** : explosion de 300 px, Astral Infection 4 s ; les dégâts de chute restent.
- **[choix]** **Grand Gelatin** : « 5% reduced stealth cost » = 5 points de furtivité rendus par attaque furtive.
- **[choix]** **Raider's Talisman** : les coups critiques comptés se perdent à la mort et en changeant de monde.
- **[choix]** **Vampiric Talisman** : pas de soin sous Moon Bite.
- **[technique]** Les lignes « N defense » des infobulles du wiki sont retirées : le jeu affiche déjà la défense.
- **[choix]** **Sand Shark** et **Reaper Tooth Necklace**, « all stats » : dégâts, critique, vitesse de mêlée, déplacement, vie et mana max, défense.
- **[choix]** Leur requin ne prend pas d'emplacement de sbire ; il voit à 800 px et mord 3 fois par seconde. Requin des sables : 70 de dégâts
  (la page n'en donne pas ; 200 pour l'autre). La touche Shark Recall (U) le rappelle, un second appui le renvoie.
- **[choix]** **Astral Arcanum** : menu ouvert par la touche O, au curseur ; la jungle est cherchée en surface, au milieu du biome. Sous l'effet
  d'un alcool, la régénération est de 2, comme sur la page. Pas de menu en multijoueur ni pendant un boss (page).
- **[technique]** Bandeau du wiki : les pages dont l'infobulle vient de `WikiData/tooltips.json` ne sont plus « Partly done ».

### Accessoires de 2022 rendus en Full Fandom (24/12)

54 accessoires de plus font ce que dit leur page (`Common/Legacy/FullFandomCoverings.cs` et `ReworkedCoverings.cs`), plus l'Affliction (13 de défense). Calamity++ garde
ceux de Calamity (note et seconde infobulle sur chaque page). Quand la page ne donne pas de chiffre, valeur de la version 2022 (2.0.1.005). Sauf :

- **[choix]** **Alluring Bait** : poissons de potion par biome choisis d'après les pages (lave, Sunken Sea, Astral, surface/ciel, souterrain, corruption,
  carmin, hallow, neige, jungle, Brimstone Crag) ; ni caisse, ni poisson de quête, ni prise dans le miel remplacés.
- **[choix]** **Coin of Deceit** : une attaque furtive part dès 85 % de la jauge et n'en prend que 85 % ; une autre réduction de coût passe avant.
- **[choix]** **Crown Jewel** : 2 de régénération, 4 de plus sous un debuff qui blesse : total 6 (la page disait 5, corrigé). L'alcool coupe la
  régénération, pas la défense.
- **[choix]** **Sand Cloak** : touche « Sand Cloak Effect » (C) ; voile immobile de 15 s, 7 de dégâts que rien n'augmente ; le délai de 30 s part avec le voile.
- **[choix]** **Statis' Void Sash** : trois faux par ruée (375 de dégâts, meilleure classe du joueur), God Slayer Inferno 1 s.
- **[choix]** **Toxic Heart** : aura de 300 px, 50 de dégâts par seconde, Plague 2 s.
- **[choix]** **Trinket of Chi** : le bonus couvre toute l'attaque qui le consomme ; une attaque avant la fin de la seconde remet le compte à zéro.
- **[choix]** **Mana Polarizer** : soin de 20 % des dégâts x part de mana restante, réduit à chaque ennemi traversé ; délai de vol de vie de Calamity.
- **[choix]** **Bloodstained Glove** : 1 PV par attaque furtive, au premier ennemi touché.
- **[choix]** **Necklace of Vexation** : avec l'armure Reaver complète (n'importe quel casque), Cursed Inferno 1,5 s et Venom 2 s.
- **[choix]** **Honey Dew** : liste d'abeilles et frelons de la page List of Bee resistances ; l'effet du miel ne s'ajoute pas au vrai buff Honey pour les
  dégâts dans le temps.
- **[choix]** **Voltaic Jelly**, **Nucleogenesis** : Electrified 1 s ; **Statis' Blessing**, **Statis' Curse**, **Nucleogenesis** : Holy Flames 3 s. Pas par les fouets.
- **[choix]** **Iron Boots** : chute à 9 au lieu de la vitesse du liquide, rien d'autre (ni onde de choc, ni immunité aux chutes).
- **[technique]** Les deux ceintures de Statis gardent le clic droit de Calamity qui coupe l'escalade des murs.
- **[choix]** **Bloom Stone** : 3 de régénération au sol la nuit, 6 le jour (page) ; fleurs et plantes à teinture comme en 2022.
- **[choix]** **Chaos Stone** : le Mana Sickness garde sa durée mais prend le nom et l'icône de Mana Burn ; jusqu'à 36 PV par seconde (page ; 18 en 2022).
- **[choix]** **Luxor's Gift** : projectiles de 2022 (sprites de l'époque) ; le Green Sign suit le joueur et fonce toutes les 40 images.
- **[choix]** **Corrosive Spine** : Venom 4 s (page ; Poisoned en 2022), nuages à 30 de dégâts au coup, 100 quand le joueur est touché.
- **[choix]** **Fungal Symbiote** : cinq champignons par coup d'épée, un toutes les 6 images pour les projectiles de vraie mêlée, 15 au plus.
- **[choix]** **Moonstone Crown** : l'emporte sur la Feather Crown ; sigils de 45 de dégâts qui traversent tout, 5 au plus.
- **[choix]** **Abaddon** : moitié des dégâts de Brimstone Flames, l'ancien et le faible.
- **[choix]** **Bloodflare Core** : défense perdue = dégâts reçus, jusqu'à la moitié de la défense ; elle revient de 40 points par seconde (page ; 15 en
  2022), 1 PV par point. Plus d'immunité au recul.
- **[choix]** **Giant Pearl** : rayon de 120 px, 7,5 blocs (la page disait 3, corrigé) ; éteinte pendant un boss.
- **[technique]** Pas refait : Seraph Tracers, déjà traités comme les « Celestial Tracers » du Fandom (section des ailes).

### Potions, bougies, effigies et petits objets de 2022 en Full Fandom (24/12)

`Common/Legacy/FullFandomSmallItems.cs` : une trentaine d'objets font ce que dit leur page. Calamity++ garde les effets de Calamity 2.2.

- **[technique]** Bougies et effigies : donnent leur effet autour d'elles (120 x 86 blocs, zone de Terraria), sans clic droit ni durée. Valeurs de la page :
  5 % de défense utile, 5 % de dégâts en plus, 5 % d'accélération, effigies à 5 % de réduction perdue ou 15 % de dégâts et 10 de défense.
- **[choix]** **Photosynthesis Potion** : 6 de régénération immobile la nuit, 34 le jour (page), même pendant un boss (2022 la réduisait).
- **[choix]** **Shadow Potion** : invisible sans attaquer et hors boss, 400 d'agressivité en moins (non chiffré par la page). Type d'arme lu dans les
  catégories des pages (`tools/gen_spy_types.py` -> `WikiData/spy_types.json`). Trou noir : 1 s sur place, n'attire pas les ennemis.
- **[choix]** **Bloodfin** : 5 de régénération, 10 sous un effet de dégâts continus, 4 de plus sous 75 % de vie.
- **[choix]** **Relic of Convergence** : cristal de 2022, soigne 70 PV au seul porteur après 4 s ; vitesse divisée par deux (page).
- **[choix]** **Thief's Dime** : redevient un accessoire (pièce de 100 de dégâts de Spy qui vole de l'argent) ; familier en Calamity++.
- **[technique]** Objets qui bloquent un spawn : il faut les mettre en favori, plus de clic droit. Cœurs de mana : 50 au lieu de 60 ; cœurs
  d'Adrenaline : 15 % au lieu de 20 %. Cœurs ramassés contre Supreme Calamitas : 10 PV.
- **[choix]** Laissés : **Profaned Shard** (la page se contredit : « Underground » dans l'infobulle, Hallow ou Underworld dans le texte), **Rift Reeler**
  (trois à cinq lignes, quatre dans le jeu), **Hermit's Box** (Calamity fait déjà réapparaître tout le monde avec toute sa vie), **MOAB**.

### Taille des grandes images du wiki (24/12)

- **[technique]** `tools/gen_sprites.py` réduisait de moitié toute image de plus de 96 px : 29 armes (Dragon Rage, Exoblade, Heavenly Gale,
  Banshee Hook, Malachite, Orderbringer, Nucleosynthesis...) étaient deux fois trop petites en main, et leur lame portait moins loin.
  Une image pas plus grande que 1,4 fois celle de Calamity garde maintenant sa taille.
- Quatre images écartées à tort comme « illustrations » sont reprises : The Enforcer (tous les modes), Cosmic Immaterializer, Dragon's
  Breath et The Maelstrom (Full Fandom) ; et trois qui manquaient en Full Fandom : Aqueous Hunter Drone, Vigorous Candle, Weightless Candle.

### Armes de Draedon's Arsenal et sans classe en Full Fandom (24/12)

- **[choix]** Dix armes se comportent de nouveau comme sur leur page en Full Fandom (`Common/Legacy/FullFandomArsenalWeapons.cs`, base `OldGun<T>`) :
  Claret Cannon, Coldheart Icicle, Eye of Magnus, Lunic Eye, Phaseslayer, Plasma Caster, Pulse Pistol, Pulse Rifle, Snake Eyes, Stratus Sphere.
  Calamity++ garde les armes de Calamity. La charge reste gérée par `ArsenalCharge.cs`.
- **Version reprise** : Calamity 2.0.1.005, sauf Stratus Sphere (magique, retirée le 11/06/2022, commit `a159624571`) et Coldheart Icicle (épée
  courte, retirée le même jour, commit `47024abf15`), que les pages décrivent telles qu'elles étaient avant leur retrait.
- **La page passe avant le vieux code** : Stratus Sphere lâche 5 séries de 6 lames (7 dans le code) et 6 orbes au plus (7) ; Eye of Magnus et Lunic Eye
  additionnent les bonus des 5 classes (le code en faisait la moyenne), n'ont aucune chance de critique et refusent les modificateurs. Trash of
  Magnus, objet du wiki avec la même note, suit cette règle dans les deux modes (elle comptait la moyenne).
- **[technique]** Coldheart Icicle : 1 dégât affiché, puis 2 % de la vie maximale par un second coup qui ignore défense et réduction ; ni Providence,
  ni segments de ver, ni mannequins. Le buff Invincible ne fait plus rien tant qu'elle est en main (page, Full Fandom).
- **[choix]** Phaseslayer : dégâts selon la vitesse de la page (53,5 % à l'arrêt, 100 % à 360°/s), rayons à 15 %, et lame courte sous 25 % de charge.
  En Calamity++, la courbe de Calamity (100 % à l'arrêt, 146,5 % à 360°/s) est maintenant écrite sur la page.
- Laissé : l'Hydraulic Volt Crasher n'électrise que 3 ennemis voisins à la fois (la page : tous ceux à portée).

### Munitions de 2022 en Full Fandom (24/12)

- **[choix]** Neuf munitions se comportent de nouveau comme sur leur page (`Common/Legacy/FullFandomAmmo.cs`, projectiles repris de Calamity
  2.0.1.005 dans `Content/Legacy/Projectiles/Ranged/LegacyAmmo1224.cs`) : Bloodfire Arrow et Bullet, Elysian Arrow, Flash Round, God Slayer Slug,
  Holy Fire Bullet, Hyperius Bullet, Icicle Arrow, Vanquisher Arrow. Calamity++ garde celles de Calamity.
- **La page passe avant le code de 2022** (valeur du code entre parenthèses) :
  - Bloodfire Bullet : bonus fixe (1 + 0,1 × régénération) × temps sans coup / 100 (0,05), et rien si la régénération est négative ;
  - Icicle Arrow : éclats à 60 % des dégâts (33 %), aussi pour ceux de l'Eternal Blizzard qui tire la même flèche ;
  - Vanquisher Arrow : 1,5 s de vol et un seul clone à 0,75 s (0,75 s de vol, clones au départ et au milieu).
- Même flèche, deux pages : 3 s de debuff tirée comme munition, durée de l'arc pour l'Arterial Assault (6 s) et l'Eternal Blizzard (5 s).
- **[technique]** Le clone de la Vanquisher Arrow ne fait jamais de critique (page : dégâts sans classe).
- Laissé : « la Vanquisher Arrow frappe deux fois en fin de vie » (ni le code de 2022 ni celui d'avant ne le font clairement) ; la Flash Round
  éclate à l'impact ou en fin de vol, comme en 2022 (la page : « après une courte distance », sans chiffre).

### Accessoires de Calamity en Full Fandom, deuxième passe (24/12)

- **[choix]** 26 accessoires ont de nouveau l'effet de leur page (`Common/Legacy/FullFandomAccessories2.cs` et `FullFandomAccessories3.cs`) ; Calamity++
  garde ceux de Calamity. Quatre autres ne changent que d'infobulle ou de valeur : Dragon Scales (boules de feu 80, infernado 550), Enchanted Pearl,
  Jelly-Charged Battery, The First Shadowflame.
- **La page passe avant le code de 2022** (valeur du code entre parenthèses) :
  - Amalgamated Brain : pluie de 60 dégâts magiques fixes, « ne peut pas être augmentée » (bonus appliqués) ;
  - Blood Pact : coup critique subi à 2,25 fois les dégâts finaux, Bloody Boost avec aussi 10 % de réduction (rien) ;
  - Dynamo Stem Cells : 20 % de chance (5 %), 70 % des dégâts au plus, plafond adouci à 1000 ;
  - Electrician's Glove : étincelles de 20 (10), 1 PV rendu par coup furtif (2) ; Glove of Precision : 12 % / 12 % / 25 % ;
  - Elemental Gauntlet : 20 % de dégâts de vraie mêlée (10 %) ; Ethereal Extorter : aussi 1 de régénération en moins ;
  - Spirit Glyph : +10 défense et 5 %, +5 régénération, +20 % ; Hallowed Rune : +8 et 4 %, +3, étoile de 30 ;
  - Heart of Darkness : 1 % de la jauge de Rage par seconde (Calamity : 2 %) ; Nebulous Core : étoiles de 1500 (250), 100 PV au réveil ;
  - The Transformer : étincelles de 8 (48) ; balles renvoyées à 800 % ; Venerated Locket : 15 couteaux de 35, copies à 6,5 % ;
  - Void of Calamity : 15 % (12 %) et 10 % de réduction en moins ; Yharim's Gift : météores de 750 (375) ; Calamity : 212 par coup.
- **[choix]** « Moyenne des bonus de dégâts » : moyenne des cinq classes (mêlée, distance, magie, invocation, Spy).
- **[choix]** Draedon's Heart : la régénération rapide à l'arrêt est celle de la Shiny Stone ; les dégâts infligés sont réduits de moitié à l'arrêt même
  en attaquant, la défense et la régénération seulement sans utiliser d'objet. Plus de Nanomachines en Full Fandom.
- **[choix]** Old Die : jet entre -7,85 % et +12,05 % à la place de la variation de Terraria ; le meilleur de deux jets avec une arme de Spy (porter un
  accessoire de Spy ne compte pas). Il ne donne plus de chance.
- **[choix]** Stress Pills : la moitié de la jauge maximale d'adrénaline perdue par coup, jamais plus que ce que Calamity retire.
- **[choix]** Rover Drive : le bouclier démarre dès qu'on l'équipe ; il ne dépend pas des coups reçus.
- **[technique]** Rover Drive affiche le bouclier de l'emplacement de vanité ; les trois debuffs de l'Elemental Gauntlet remplacent Elemental Mix sur la même
  attaque. La réduction des Brimstone Flames par Asgard's Valor rend 15 des 30 points de vie par 2 secondes.
- Laissé : bonus de poissons rares du Supreme Bait Tackle Box avec l'Enchanted Pearl et la Crate Potion (sans chiffre) ; The Community (infobulle calculée par
  Calamity), Rose Stone et Seraph Tracers (seul le texte diffère), Anechoic Plating.

### Debuffs des ennemis au contact : pages contre jeu (24/12)

- **[choix]** En Full Fandom, 56 ennemis et boss de Calamity infligent au contact les debuffs de leur page (table `NPCS` de
  `tools/gen_debuffs.py` → section `npcs` de `WikiData/debuffs.json`, appliquée par `Common/Legacy/FullFandomDebuffs.cs`). Calamity++ ne change pas.
- **Règle** : les infobox ne donnent presque jamais de durée, c'est donc celle de Calamity 2.0.1.005 qui sert. Un debuff ajouté depuis et inconnu de
  la page disparaît (Broken Armor de la Mantis Shrimp, Brain Rot du Hive Mind, Heavy Bleeding et Feral Bite de l'Old Duke...).
- Durées sans source, choisies : Glacial State de la Cryon 1 s (la page : 33 % de chance), Feral Bite du Reaper Shark 5 s, Weak du Calamity Eye 2 s,
  Wet du Cnidrion 3 s, Brimstone Flames du Brimling 2 s, Hemorrhaging du Great Sand Shark 3 s, Electrified du Magnificent Lightning Avian 3 s.
- Bleeding de l'Aquatic Aberration et de l'Oarfish : celui de Terraria (il agit sur les joueurs), 4 s comme en 2022.
- Non repris, car ils viennent d'un projectile ou d'une aura et non du contact : Eidolist, Flak Crab, Providence, Shockstorm Shuttle, Radiator,
  Glacial State de Cryogen (Ice Bomb), Abyssal Flames de Supreme Calamitas (déjà sur ses projectiles).
- **Ennemis générés depuis les pages** (`tools/gen_enemies.py`, `Content/NPCs/WikiEnemy.cs`), tous les modes : tous les debuffs de l'infobox sont
  infligés (seul le premier l'était), avec leur chance (ignorée jusqu'ici) et leur durée exacte (2,5 s était arrondi à 2 s). Une chance ou une durée
  notée pour un projectile (« 25% (glacier) ») ne compte pas pour le contact.
- Wiki : la page *Debuffs by mode* (`tools/gen_debuff_modes_page.py`) liste les 311 armes et 55 ennemis dont les debuffs changent selon le mode ;
  les infobox gardent ceux de Full Fandom (un `{{mode}}` dans leur champ debuff casserait le lien et l'icône).
- **[choix]** Suivi à la lettre malgré sa dureté : Blockhound, Glacial State 20 s ; Exoquartz, Vaporfied 1 heure.

### Debuffs des armes : pages contre jeu (24/12)

- **[choix]** En Full Fandom, les armes de Calamity infligent les debuffs de leur page : 453 projectiles et 28 lames, 445 debuffs rendus, 336
  retirés (`WikiData/debuffs.json`, écrit par `tools/gen_debuffs.py` ; `Common/Legacy/FullFandomDebuffs.cs`). Calamity++ ne change pas.
- **Règle** : la page d'abord (sa durée si elle n'en donne qu'une et qu'elle reste à moins de cinq fois celle du code), sinon la durée de
  Calamity 2.0.1.005. Un debuff ajouté depuis par Calamity et inconnu de la page comme du code de 2022 disparaît ; un debuff de 2022 que la page
  oublie reste. Projectile partagé par plusieurs armes : la page ne tranche que si elles disent toutes la même chose.
- **[choix]** Remplacements : Hellfire → On Fire!, Frostbite → Frostburn, Frozen → Glacial State, Dragonfire → Daybroken ou Holy Flames, Voidfrost →
  Moon Burnt, Brain Rot → Cursed Inferno, Static Discharge → Electrified, Hadopelagic Pressure → Crush Depth, Riptide → Wet, Laceration →
  Bleeding, Miracle Blight → les quatre debuffs Exo. « Bleeding » d'une page = Heavy Bleeding (celui de Terraria ne fait rien aux ennemis).
- **[choix]** Ancient Astral Blight (page avec un vrai effet) remplace l'Astral Infection pour Regulus Riot, Star Sputter, The Microwave,
  Astralence, Magnic Circularity et l'Ifflamator. Starfall garde l'Astral Infection : son étoile sert aussi à Alula Australis, dont la page
  donne l'Astral Infection.
- **[technique]** Seul l'effet de frappe de l'arme est filtré : les debuffs des accessoires, potions et enchantements passent toujours.
- Armes du mod corrigées dans les deux modes : Phototerminator (Nightclear, Holy Flames et Evercold 5 s), Prism Destroyer (Moon Burnt en plus),
  Endentant Bow (Reactive Flames 2 s), Reactor Accelerator (4 s), Chrononimbus (flammes : God Slayer Inferno 2,5 s), Elusive Feather (Exo
  Annihilate), Elemental Eruption (Elemental Mix), Bolide Launcher (5 s), Clamor Noxus (Moon Burnt 7 s), Bittercold Staff (4 s), Raider's Glory
  (Midas 5 s), Impact Adjuster et Lithos Pickaxe (5 s).
- Laissés : Exo Freeze 30 s de l'Exoblade (0,5 s gardée), Venom de la Plantation Staff, orbes de la Doctrine Spear (l'infobox et le texte de la
  page se contredisent, le texte est suivi).
- Corrigé : en Full Fandom, dix épées (Mirror Blade, Oathblades, Ultiswords, Excelsus, The Mutilator...) infligeaient Crush Depth par erreur.

### Armes magiques de 2022 en Full Fandom (24/12)

- **[choix]** 18 armes magiques se comportent de nouveau comme sur leur page (`Common/Legacy/FullFandomMagicWeapons.cs` et `2`, une classe
  par arme, base `OldGun<T>`), avec leurs projectiles repris de Calamity 2.0.1.005 (`Content/Legacy/Projectiles/Magic/LegacyMagic1224.cs`
  et `b`). Calamity++ garde les armes de Calamity.
- **La page passe avant le code de 2022** quand les deux diffèrent (valeur du code entre parenthèses) :
  - Acid Gun : éventail centré sur le curseur (décalé d'un côté) ; Plague Staff : 6 à 8 crocs (jusqu'à 9), Plague 5 s (3 s) ;
  - Anahita's Arpeggio : clés de sol dans un angle de 30° autour du curseur (petit écart), traversent tous les ennemis (5) ;
  - Eidolic Wail : trois ondes à 17 images d'écart (12), de 2 % à 100 % des dégâts en 0,83 s (0,42 s) ;
  - SHPC : 50 images entre deux orbes, clic droit 7 fois plus rapide et 30 % du mana (2022) ; plus d'âmes consommées ni de jauge ;
  - Recitation of the Beast : On Fire! et un seul debuff au hasard parmi trois.
- **[choix]** Coral Spout : la page décrit l'arme d'avant juin 2022 (commit `2c54714311` de Calamity), c'est celle-là qui est reprise : boules
  de corail qui s'arrêtent et restent au sol.
- **[choix]** Buff Molten de Vesuvius : même effet que la Warmth Potion (`resistCold` du jeu de base), comme le dit la page.
- **[choix]** Vehemence garde l'arme actuelle, presque identique : Demon Flames 30 s au contact du trait (page ; le jeu n'en inflige plus), 2 s par
  les crânes, qui font 8 % des dégâts (11 %) comme en 2022 (`FullFandomMagicDetails.cs`).
- **[technique]** Shaderain Staff : le nuage s'arrêtait seulement après avoir dépassé le curseur sur les deux axes ; un tir parfaitement
  horizontal ou vertical compte maintenant l'axe immobile comme atteint.
- Alula Australis, Night's Ray, Parasitic Scepter, Tactician's Trump Card et Waywasher font déjà ce que dit leur page : infobulle seulement.

### Armes d'invocation de 2022 en Full Fandom (24/12)

- **[choix]** 18 armes d'invocation se comportent de nouveau comme sur leur page (`Common/Legacy/FullFandomSummonWeapons.cs`, `2` et `3`,
  une classe par arme, base `OldGun<T>`), avec leurs créatures reprises de Calamity 2.0.1.005
  (`Content/Legacy/Projectiles/Summon/LegacySummon1224.cs`, `b` et `c`). Calamity++ garde les armes de Calamity.
- **La page passe avant le code de 2022** quand les deux diffèrent (valeur du code entre parenthèses) :
  - Cinder Blossom Staff : salve de trois braises lancées en cloche, qui retombent sur l'ennemi et restent au sol (une braise en ligne
    droite, sans chute) ; durée du vol de 40 à 60 images, valeur choisie ;
  - Plantation Staff : seulement Poisoned, 5 s au contact (tentacules comprises), 3 s pour la graine verte, la boule d'épines et la spore,
    1 s pour la graine rose (Venom en plus) ;
  - Saros Possession : le multiplicateur 1 + log3(places) n'est plus adouci au-dessus de 3 (la page dit que seule la limite de
    10 000 dégâts existe) ;
  - Exo Freeze 0,5 s, Holy Flames 2 s, Frostburn 2,5 s et On Fire! 3 s pour Cosmic Immaterializer (le double).
- **[choix]** Places de créature données par les pages (`FullFandomSummonDetails.cs`) : Cosmilamp 2 (1), Flowers of Mortality une demi-place
  par fleur (3 en tout), Void Concentration Staff 3 (4). Tactical Plague Engine : 66 % de munitions épargnées (50 %).
- **[technique]** Chaque créature a son propre buff (`Content/Legacy/Buffs/Summon/LegacyMinionBuffs1224.cs`) : ceux de Calamity surveillent la
  créature actuelle. Le +5 % de dégâts de Void Concentration vient de son buff ; l'aura est dessinée par la créature.
- **[technique]** Clic droit de Igneous Exaltation et de Void Concentration Staff : repris de `CalamityGlobalItem` 2.0.1.005, qui l'a perdu.
- Treize autres invocations font déjà ce que dit leur page et n'en reçoivent que l'infobulle. Cnidarian garde celle de Calamity : sa page
  décrit la canne à pêche actuelle dans le texte, mais un ancien yoyo dans l'infobulle.

### Armes de mêlée de 2022 en Full Fandom (24/12)

- **[choix]** 25 armes de mêlée frappent de nouveau comme sur leur page (`Common/Legacy/FullFandomMeleeWeapons.cs` et
  `FullFandomMeleeWeapons2.cs`, une classe par arme ; base `OldSword<T>` de `Common/Legacy/OldWeapon.cs`, qui coupe aussi les effets de
  contact de Calamity), avec leurs projectiles repris de Calamity 2.0.1.005 (`Content/Legacy/Projectiles/Melee/LegacyMelee1224.cs` et
  `LegacyMelee1224b.cs`). Calamity++ garde les armes de Calamity.
- **La page passe avant le code de 2022** quand les deux diffèrent (valeur du code entre parenthèses) :
  - Avalanche : les bombes partent du joueur (de l'ennemi) ; Baleful Harvester : orbes à 50 % (52 %), On Fire! 4 s partout ;
  - Bladecrest Oathsword : la faux traverse un ennemi (aucun) ; Darklight Greatsword : 3 ou 4 orbes (3), Frostburn pour les deux lames ;
  - Dragon Rage : Daybroken (Dragonfire), anneau tous les 10 coups exactement, sans délai (plus de 10 coups et 1 s d'attente) ;
  - Gelitic Blade : l'onde perd la moitié de sa vitesse au premier ennemi (valeur choisie, la page dit « ralentit ») ;
  - Monstrous Knives : 3 à 6 couteaux (3 à 7) ; Roxcalibur : éclats à 40 % (50 %), onde de choc toutes les 15 s (10 s) ;
  - Seeking Scorcher : Holy Flames 6 s (3 s) ; Stellar Contempt : Moon Burnt la nuit seulement (toujours) ;
  - Terratomere : Glacial State 1 s par projectile (0,5 s) ; The Last Mourning : la lame met aussi On Fire! 5 s ;
  - Triactis' Hammer : explosion sans type de dégâts (mêlée) ; True Caustic Edge : Poisoned et Venom 2,5 s au contact, 2 s par rayon.
- **[choix]** Grand Dad n'existait plus en 2.0.1.005 : écrit d'après la page et la classe de mai 2022 (un simple coup d'épée).
- **[choix]** Air Spinner, Riptide et Sulphurous Grabber (`FullFandomYoyoShots.cs`) : seules les valeurs changent, plumes à 50 % (25 %),
  jets à 22,22 % (100 %), sept bulles à 25 % (trois à 50 %). Dix autres armes de mêlée ne reçoivent que l'infobulle de leur page.
- **[technique]** Entre joueurs, Avalanche, Baleful Harvester, Holy Collider et The Last Mourning ne créent pas leurs projectiles : ils
  cherchent un ennemi, et le code de 2022 plantait sans cible.
- **[technique]** Grand Dad et Starfleet : le joueur de Calamity fait apparaître leur version actuelle dès qu'on les tient ;
  `OldHeldWeapons.cs` l'en empêche (corrige aussi le Starfleet du lot précédent, qui tirait les deux versions à la fois).
- **[technique]** Bladecrest Oathsword : la lame suit le joueur dès que l'arme est en main ; elle n'est enregistrée qu'en Full Fandom.
- Lucrecia n'est pas faite : même question que Elemental Shiv (`docs/TESTS.md`, « Décisions en attente »).

### Armes à distance de 2022 en Full Fandom (24/12)

- **[choix]** 42 armes à distance tirent de nouveau comme sur leur page (`Common/Legacy/FullFandomRangedWeapons.cs` et
  `FullFandomRangedWeapons2.cs`, une classe par arme ; base `OldGun<T>` de `Common/Legacy/OldWeapon.cs`), avec leurs
  projectiles repris de Calamity 2.0.1.005 (`Content/Legacy/Projectiles/Ranged/LegacyRanged1224.cs` et `LegacyRanged1224b.cs`).
  Calamity++ garde les armes de Calamity.
- **La page passe avant le code de 2022** quand les deux diffèrent (valeur du code entre parenthèses) :
  - Ace's High : une ligne de 3 cartes ; Angelic Shotgun : 8 balles (5 à 7), rayon à 500 % (300 %) ;
  - Anti-materiel Rifle : les balles autres que Musket Ball font 130 % ; Flarewing Bow : 5 flèches (4) ;
  - Arterial Assault : Brimstone Flames 6 s (3 s) ; Eternal Blizzard : Frostburn 5 s (3 s) ; Telluric Glare : Holy Flames 2 s (3 s) ;
  - Blissful Bombardier : Holy Flames (Dragonfire) ; Blood Boiler : Burning Blood seul (et Brimstone Flames) ;
  - Chicken Cannon : 15 % des dégâts aux Soul Seekers ; Pristine Annihilation : 50 % à Storm Weaver ;
  - Crackshot Colt : ricochet à 200 % (250 %) ; Ultima : rayons à 150 % (100 %), leurs étincelles ne changent pas ;
  - Opal Striker : quatre balles par salve, aucune économisée ; Soma Prime : 50 % de munitions économisées (80 %) ;
  - Pristine Annihilation : flammes à 100 % (94 %), quatre nuages à 120 % (trois à 96 %) ;
  - SDFMG : 20 % de chance de tirer la roquette d'eau à la place de la balle (en plus) ; P90 : un tir toutes les 2 images ;
  - Scorched Earth : la roquette explose après 5 s (2,5 s) ; Shredder : 3 images entre deux tirs (4) ; Tyranny's End : use 55 (60) ;
  - Septic Skewer : bactéries à 40 % (17,5 %), Sulphuric Poisoning (Venom) 3 s, durée **[choix]** ;
  - Universal Genesis : les étoiles ne donnent plus God Slayer Inferno.
- Soma Prime : Shred de sa page (`Content/Buffs/SomaShred.cs`), 750 PV par seconde pendant 6 s, 10 % de chance par balle. Celui de
  Calamity se cumule et grandit avec le joueur.
- Titanium Railgun : la page (« Fires a laser ») décrit la version d'avant juin 2022, reprise telle quelle : rayon instantané qui
  traverse 5 ennemis, sans charge.
- **[choix]** Voidragon : les tentacules restent (la page n'en parle pas), sans leur Demon Flames.
- **[technique]** L'auto-test tire une fois avec chaque arme, clic gauche puis clic droit, avec sa munition de base.

### Armes de Spy de 2022 en Full Fandom (24/12)

- **[choix]** 31 armes de Spy tirent de nouveau comme sur leur page (`Common/Legacy/FullFandomRogueWeapons.cs`, une classe
  par arme ; base commune `Common/Legacy/OldWeapon.cs`), avec 58 projectiles repris de Calamity 2.0.1.005
  (`Content/Legacy/Projectiles/Rogue/LegacyRogue1224.cs`). Calamity++ garde les armes de Calamity.
- **[technique]** `OldWeapon<T>` empêche le tir actuel de Calamity de partir et corrige le bonus de l'attaque furtive : valeur de
  2022 divisée par la valeur actuelle. Les critiques viennent de `stats.json` ou de la classe actuelle, pas de l'ancien code.
- **La page passe avant le code de 2022** quand les deux diffèrent :
  - Adamantite Throwing Axe, Iron Francisca et Lead Tomahawk (attaque furtive) : traversent sans limite (6 et 7 dans le code) ;
  - Bloodsoaked Crasher : 3 PV rendus à chaque coup (1 PV un coup sur deux) ;
  - Gilded et Gleaming Dagger : +20 % par ricochet (5 %) ;
  - God's Paranoia : God Slayer Inferno 5 s (2 s), pile de 10, une boule en l'air par exemplaire ;
  - Terror Talons : attaque furtive à 325 % (487,5 %) ;
  - Cosmic Kunai : kunai furtif à 321 %, chaque faux à 256,8 % (100 % et 321 %) ;
  - Frostcrush Valari : glaçons de l'attaque furtive à 44 % (36,7 %) ;
  - Urchin Stinger : Venom (Poisoned) ;
  - Kylie : l'attaque furtive part plus vite, x1,5 **[choix]** (la page ne dit que « higher velocity », le code ralentissait) ;
  - dégâts par seconde des projectiles plantés : Lionfish 50 chacun (300 à 6), Leviathan Teeth 12 (216 à 18, et non 6 dents),
    Snap Clam 30 (60 à 2), attaque furtive 15 (75 à 5).
- **[choix]** Mythril Knife : l'attaque furtive donne les cinq debuffs de la page (Cursed Inferno, Venom, Armor Crunch, Irradiated,
  God Slayer Inferno, 5 s) en plus de ceux de Calamity. Sludge Splotch : Slow 4 s (2 s pour les éclats). Sand Dollar : pile de 2.
- **[technique]** Slow ne fait rien à un ennemi dans Terraria. En Full Fandom, il retire la moitié du déplacement horizontal (page Gel
  Dart : « halved »), sauf aux boss et aux PNJ de ville.
- Texte de la page repris sans changer l'arme (elle fait déjà ce qui est écrit) : Defective Sphere, Stellar Knife, Throwing Brick,
  Totality Breakers, Turbulance, Web Ball, Sacrifice, Grave Grimreaver, Tarragon Throwing Dart, Utensil Poker.

## 8 bis. Shortstrike (`tools/gen_shortstrike.py`, `Common/Shortstrike/`, page Shortstrike)

- **[validé 22/10]** Système créé d'après la page : jauge de 100 points (1 point tous les 10 dégâts d'épée courte et par
  coup qui touche), bonus en tenant une épée courte, Shortflurry au clic droit quand elle est pleine. Le tableau de la page
  est lu par le générateur ; chaque effet écrit en anglais devient une donnée (défense, réduction de dégâts, vitesses,
  critique, debuff au coup, soin par coup, vol de vie, buff, immunités, projectile au coup). 17 effets pas encore traduits
  (rayons, lianes, lunes, nuages... : `reports/shortstrike.md`), surtout pour des armes qui n'existent pas encore.
- **[validé 22/10]** Calamity++ : bonus de la jauge divisés par deux (`Balance/shortstrike.json` : +1 % tous les 10 points,
  +1 défense tous les 6) ; Shortflurry identiques au wiki.
- **[validé 22/10]** Armes du tableau absentes du jeu (Tomutus, Night's Stabber, Terra Shiv...) : créées plus tard, une
  par une ; leur ligne est prête.
- **[choix]** Épées courtes hors tableau : un Shortflurry générique (+10 %, 3 coups, 1 s) pour les autres mods ; un seul
  sur mesure, **Sahara Slicers** (Calamity++, l'arme est masquée en Full Fandom) : +25 %, 5 coups, 2 s, chaque coup relance
  ses éclats de sable (`tools/shortstrike_extra.json`). Toutes les épées courtes vanilla et de Calamity sont déjà dans le
  tableau, la liste n'a donc pas de doublon.
- **[choix]** « Épée courte » = arme du tableau, ou arme maniée en estoc (useStyle Rapier) ou qui tire un projectile
  d'épée courte de Calamity.
- **[choix]** Clones magiques : l'épée part du joueur vers le curseur (écart aléatoire de ±20°) et revient (sans teinte
  depuis le 28/10, voir plus bas) ; les coups sont répartis sur la durée ; un coup par clone et par ennemi. Les clones ne remplissent pas la
  jauge. Effets de stats actifs pendant la durée du Shortflurry ; buffs et immunités « for N seconds » à leur propre durée.
- **[choix]** « Attacks inflict X » sans durée : 5 s. « Hits drain 3% health » : 3 % de la vie restante de l'ennemi, au plus
  5 fois les dégâts du coup. Projectile « au coup » : moitié des dégâts du coup.
- **[validé 22/10]** Affichage : jauge dessinée par l'utilisateur (`Assets/UI/ShortstrikeMeter.png`, source x6 dans
  `wiki_sprites_custom/`), placée comme les jauges de Calamity (par défaut à droite de sa jauge de vol, à la hauteur de
  la rage depuis le 03/12, Stamina Meter juste en dessous ; sous l'adrénaline elle couvrait le texte des PNJ ; déplaçable
  sauf si Calamity verrouille ses jauges, position dans la config client du mod). **[choix]** Visible en tenant une épée
  courte ; les épées sortent quand elle devient pleine. **[validé 22/10]** Dessinée à 2× ; pendant un Shortflurry elle
  se vide sur la durée de l'attaque en tremblant (amplitude « RipperMeterShake » de Calamity), comme ses jauges. Aura orange pulsante autour du joueur. Points sauvegardés.
- **[choix]** (nuit du 24/10) Effets des phrases non traduites, pour les armes qui existent (`tools/shortstrike_extra.json` →
  `overrides`) : Galileo Gladius « Crescent hits spawn moons » = `GalileosMoon` de Calamity à chaque coup ; Cosmic Shiv « 20%
  chance to shoot a second beam » = son rayon `CosmicShivTrail`, tiré vers le curseur ; Submarine Shocker « stationary clouds »
  = nuage immobile de 4 blocs, 3 s, Sulphuric Poisoning, quart des dégâts ; Spore Knife « 4 tile long vines » = épines de 4
  blocs (voir plus bas). Reste Lucrecia (portée de son ADN) et les armes absentes.
- **[choix]** (28/10, retour de test) Les projectiles tirés par une épée courte, et leurs enfants, remplissent la jauge
  (« damage dealt using a shortsword ») : rayons du Cosmic Shiv, éclats des Sahara Slicers... Pas ceux des clones.
- **[choix]** (28/10) Cosmic Shiv : « a second identical beam » suppose un premier rayon ; chaque clone tire donc le rayon
  de l'arme (`CosmicShivTrail`) à chaque estoc, plus un second à 20 % (effet `spawnOnStab`, remplace le rayon « au coup »).
- **[choix]** (28/10) Nuages du Submarine Shocker dessinés avec ceux de la Toxic Flask vanilla ; liane de la Spore Knife
  = épine de jungle verticale qui sort du sol (images `ThornBase`/`ThornTip` de Calamity), à plat elle ne se voyait pas.
- **[validé 28/10]** La jauge pleine ne clignote plus ; son de départ du Shortflurry : Silva Activation (2,4 s) par défaut,
  les autres restent au choix dans la config client. Nuages du Submarine Shocker à 30 % d'opacité. Second rayon du Cosmic
  Shiv dévié de ±0,6 rad (il se superposait au premier). **[validé]** Effets du tableau plutôt que ceux des pages d'armes
  quand ils diffèrent (Galileo : +30 % de critique, pas +50 % de vitesse).
- **[validé 28/10]** Calamity++ : les épées courtes qui ont déjà une attaque au clic droit (Galileo Gladius, Sahara Slicers)
  ont un Shortflurry sur mesure, version renforcée de cette attaque ; jauge pleine ou Shortflurry en cours, le clic droit
  appartient au Shortflurry (`ShortstrikeAltBlock`). Galileo (**[validé]** au 2e retour) : grappin + traction gratuits
  (sans Stratus Starburst) en plus des 7 coups : un clone file vers le curseur, se plante dans le premier ennemi (3 étoiles
  Vega), tire le joueur jusqu'à lui, frappe une dernière fois et le joueur rebondit en arrière. **[choix]** Coup final x5,
  second éclat de 3 étoiles, traction 40 frames au plus, retour seul sans ennemi à 700 px. Sahara (**[validé]**) : tout le
  carquois (éclats dans le dos) part vers le curseur pendant la durée (l'éclat par estoc en plus : trop, retiré) ; les clones ont
  l'image de l'attaque (`SaharaSlicersBlade`/`Alt`) au lieu de l'icône. L'ancien « éclat au coup » laissait des éclats
  collés au dos du joueur (mode carquois) : retiré.
- **[choix]** (28/10) Full Fandom, effets des pages Galileo Gladius et Cosmic Shiv sur leur arme de 2.0.1.005 : chaque clone
  tire le projectile de l'arme (croissant de lune, un tiers des dégâts ; orbe cosmique, moitié des dégâts) ; les croissants
  des clones font pleuvoir des planètes (« crescent moons will drop down planetoids on enemy hits », même délai de 15
  frames) ; le Cosmic Shiv tire un second orbe à 20 %. Calamity++ : rayon `CosmicShivTrail`, et lunes au coup (tableau).
- **[validé 28/10]** Clones du Shortflurry = l'attaque elle-même (`Content/Shortstrike/ShortflurryEffects.cs`,
  `ShortflurryRealClone`) : pour une arme dont l'attaque est un projectile d'estoc (BaseShortswordProjectile) ou une épée
  tenue (BaseSwordHoldoutProjectile) de Calamity ou de ce mod, le clone est ce projectile, avec ses images, particules,
  lame lumineuse et effets au coup (étincelles du Submarine Shocker, rayon du Cosmic Shiv, spores de la Spore Knife...).
  **[technique]** Son AI est remplacé par une copie sans ce qui touche au joueur (arme tenue, direction, temps
  d'utilisation) ; dessiné comme un projectile normal ; un coup par ennemi ; dégâts figés à ceux du Shortflurry ;
  **[choix]** décalé de 40 px vers l'extérieur avec sa zone de coup (à la portée de l'arme, il restait collé au joueur). Les
  autres armes (épées courtes vanilla, Umbrella, Spore Knife rogue...) gardent le clone dessiné : l'objet, opaque, sans
  teinte, éclairé par le décor (l'attaque vanilla n'a pas de particules). Sahara Slicers : un de ses deux projectiles
  d'estoc au hasard (`cloneProjectile`). Cosmic Shiv : le premier rayon vient du clone réel, le second (20 %) reste un
  effet du Shortflurry ; Galileo (Full Fandom) : le croissant à chaque estoc reste un effet du Shortflurry (avec ses
  planètes), le croissant « estoc dans le vide » de l'arme est coupé pour les clones. **[choix]** Fil du grappin du
  Galileo en bleu ciel.
- **[validé 28/10]** Spore Knife : comme dit la page, les épines partent de l'ennemi touché dans une direction au hasard
  (4 blocs, touchent sur toute leur longueur). **[choix]** 1 à 3 par coup (nombre demandé par l'utilisateur), quart des
  dégâts du coup, Poisoned 2 s.
- **[technique]** Les points ne sont pas synchronisés en multijoueur : les autres joueurs ne voient pas l'aura (les clones,
  eux, sont synchronisés).

## 9. Outils de debug (`Content/Debug/`, sans recette)

- **[choix]** Fandom Test Vial : applique 10 s le debuff choisi au joueur et à l'ennemi le plus proche (Moon Burnt,
  Marked, 15 statuts d'éléments).
- **[choix]** Fandom Test Dummy : 1 000 000 PV (sans mise à l'échelle de difficulté), immobile, taille x2, aucun dégât,
  neutre aux éléments, revient à fond sous 10 % de ses PV, affiche les debuffs de Calamity.
- **[technique]** (28/10) Fandom Test Dummy : image dessinée à la taille de la hitbox (36×96) ; il ne force plus les coups
  (`CanBeHitBy...` à `true` passait outre l'immunité : un estoc touchait 4 fois par passage).
- **[choix]** Test Swords : 18 (une par élément + Moon Burnt), 10 dégâts, `use` 15, autoswing, couleur de l'élément ;
  suivent les règles du mode (chances en Calamity++).
- **[choix]** (31/10) Fandom Time Dial : clic gauche, lever du jour (4 h 30) ou tombée de la nuit (19 h 30) ; clic droit,
  une heure plus tard. Réglé en solo ou par le serveur (pas depuis un client).
- **[technique]** Sprites vanilla réutilisés (bouteille d'eau, mannequin, épée de cuivre, cadran solaire) : pas de
  sprite à faire.

### Vidéo et GIF de présentation (22/12, `tools/showcase/`, `Common/Debug/Showcase.cs`)

- [technique] Le jeu est filmé par lui-même : `record.py` lance tModLoader avec un dossier de sauvegarde à part
  (`-tmlsavedirectory`), `Showcase.cs` joue les scènes et envoie les images par une connexion locale, ffmpeg encode. Rien
  ne s'active sans la variable `CALFANDOM_SHOWCASE`. Pas de temps fixe : 2 mises à jour par image (30 images/s).
- [technique] Joueur invulnérable, PNJ de la scène qui ne peut pas mourir, aucune apparition naturelle : seulement
  pendant ces enregistrements.
- [choix] Sans son (la musique de Calamity n'est pas à nous), interface masquée, mode Calamity++.
- [technique] Textures de Calamity à fond noir opaque (Exobeam, BloomCircle) : toujours les dessiner en additif (`A = 0`).

## 10. Notre wiki (`wiki/`, `docs/WIKI.md`)

- **[validé 21/10]** Copie complète du wiki Fandom dans `wiki/`, éditée au fil du projet ; le dump d'origine reste la
  référence du Full Fandom. Remplace `wiki_edits/`.
- **[validé 21/10]** Notre wiki décrit les deux modes, avec `{{mode|Full Fandom|Calamity++}}` quand ils diffèrent.
- **[choix]** Pas copiés : discussions et pages utilisateur. Les 18 pages écrasées par Windows remplacent leur
  redirection homonyme (la redirection à la casse près est perdue).
- **[choix 07/12]** Correction de 8 titres de `wiki/index.json` : les fichiers du dump écrasés par Windows contenaient
  la vraie page sous le titre de sa redirection homonyme. **BOHLDOHR** → Bohldohr, Community Modifications → Community
  modifications, Crafting Stations → Crafting stations, Death Prevention → Death prevention, Fishing Poles → Fishing
  poles, Gel Armor → Gel armor, Hive (Enemy) → Hive (enemy), Hydrothermic Armor → Hydrothermic armor (titres vérifiés
  sur le Fandom : l'ancien titre y est la redirection). Les anciens titres redirigent (`fandom_dump_extra/lost_pages.json`).
  Effet en jeu : aucun (noms résolus sans tenir compte de la casse) ; données régénérées sous les bons titres. Le
  sprite de la page Bohldohr, introuvable sous « BOHLDOHR.png », s'affiche désormais.
- **[technique 07/12]** Valeurs `{{mode|a|b}}` dans les modèles (`wiki/`) : l'infobox d'objet et les 17 modèles de
  lignes DPL (`*_dpl.txt` : Spy weapons, Melee weapons...) ne calculent plus la vitesse effective d'une valeur qui n'est
  pas un nombre, et la trient comme 0 (`data-sort-value`), au lieu d'afficher « Expression error » et de casser le
  tableau (Meteor Fist sur Bombs). Même règle que Kb/Knockback/Use time (06/12).
- **[technique 07/12]** Wiki Miraheze (export seulement, `wiki/` inchangé) : la ligne de butin du Desert Scourge écrite en
  `{{mode}}` champ par champ (lue ainsi par `tools/gen_loot.py`) s'affiche sous sa forme Calamity++ ; un résultat ou
  ingrédient de recette en `{{mode}}` (Delicious Worm, Death Candle, Canopic Jar) prend une seule valeur dans
  `Module:Recipes/data` (Calamity++, ou Full Fandom si la recette n'existe qu'en Full Fandom). Les objets du mod sans
  image sur le Fandom prennent leur texture du mod, ou redirigent vers l'image de Terraria qu'ils empruntent.
- **[technique 07/12]** Les 3 images du Fandom au nom entre guillemets (`AAMG "Disperse".png`...) sont gardées dans
  `fandom_sprites/` avec des guillemets pleine chasse (＂), seuls acceptés par Windows ; l'export remet les vrais.
- **[choix]** Un `{{mode}}` sur une page passe avant les règles automatiques des stats.
- **[choix]** Les pages des debuffs d'éléments et la section « Status effects » sont générées depuis le code ; les
  autres pages de notre wiki s'éditent à la main.
- **[choix]** Une stat partagée par plusieurs classes d'une même page n'est écrite en `{{mode}}` que si la règle vaut
  pour toutes ces classes (sinon la règle continue de s'appliquer, cas de Polterghast).
- **[choix]** Dans `{{mode}}`, une valeur vide veut dire « absent dans ce mode » (ingrédient, recette entière, drop,
  élément). Une page dont les deux vues sont identiques produit une seule entrée de données, valable dans les deux modes.
- **[validé 06/12]** Wiki Miraheze : les marqueurs d'addon du Fandom (`{{Fantag}}`, `{{Addon}}`, `{{Dei}}`, `{{Ccr}}`,
  `{{Tota}}`, flamme « community content ») n'affichent plus rien : ils attribuaient à un addon du contenu qui fait partie
  du mod (demande de l'utilisateur : « fausse » appartenance). Les modèles sont vidés dans `wiki/Template/`, les appels
  restent dans les pages.
- **[choix 07/12]** Page The Void (`wiki/`) : retrait des entrées vides du tableau de contenu (`{{item|}}` sans nom et
  « From [[]]s », affichés en « File:.png » et lien vide, déjà cassés sur le Fandom) ; texte et autres entrées inchangés.
- **[choix 07/12]** Page Weapons (`wiki/`, générée par `tools/gen_weapons_page.py`) rangée comme celle du wiki officiel
  (demande du 07/12) : classe, type d'arme (catégories des pages : Swords, Bows...), stade d'après la rareté de l'infobox
  (0-3 pré-Hardmode, 4-10 Hardmode, 11+ « Godseeker Mode », nom du post-Moon Lord sur le Fandom ; « a » = Draedon's
  Arsenal, C1-C4 et rainbow à part). Introduction du Fandom gardée ; phrases de présentation tirées de nos pages de type.
  Remplace les listes DPL par catégorie, sans ordre.
- **[choix 07/12]** Pages écrites pour le contenu du mod qui n'en avait pas (`wiki/`) : Stamina Draught, Holographic
  Chessboard, Calamity Faddon debug tools (outils de test). Les autres noms en jeu sans page à eux (22 parchemins, pièces
  des armures Abyssal / Hadopelagic / Cyber, objets de lore sans texte, Town Slimes, quelques buffs : Stamina Sickness,
  Panic Attack, Gar Mana Boost, Weapon Imbue: Plague...) redirigent vers la page qui les décrit
  (`tools/miraheze/mod_redirects.json`). Les buffs de sbires et de familiers restent sans page (rattachement incertain).
- **[validé 07/12]** Wiki Miraheze, origine du contenu (demande du 07/12), couleur du bandeau et catégorie : de Calamity
  inchangé (bleu), de Calamity changé (cyan : stats de `WikiData/stats.json`, recette de « Recettes changées » de
  `reports/recipes.md`, butin des « Ajouts » de `reports/loot_applied.md`, nom renommé, comportement codé dans `Common/`),
  ancien contenu de Calamity remis (ambre : code dans `Content/Legacy` ou `Common/Legacy` ; le bandeau dit qu'il existait
  quand le wiki a été écrit), ajouté par le mod (vert). ~~**[choix]** Les éléments (toutes les armes) ne comptent pas comme
  un changement.~~ (renversé le 07/12, voir plus bas : éléments, résistances, sprite, Taming et textes comptent.) Couleur des liens selon l'origine : à faire plus tard (« à terme »).
- **[validé 07/12]** Wiki Miraheze, bandeaux (demande du 07/12) : les pages hors sujet (Community Modifications,
  Community Games, Concept Art, Latest Versions, Caeles Mod, Voidmaster's Threnody) et le contenu retiré décrit au passé
  (Ice Tomb, Prepare to Die\Cry, Rare item variants), ainsi que les 222 changelogs, sont gardés avec un bandeau « Kept
  for history ». Chaque page dit en quoi elle diffère du Fandom, si elle est nouvelle, partielle ou pas encore testée.
  **[choix]** Partiel = TODO dans le commentaire `/// Wiki :` de la classe ; pas testé = titre d'un contenu ajouté par le
  mod (fait ou ennemi basique) cité dans `docs/TESTS.md` (qui ne garde que ce qui reste à tester), ou contenu de Calamity
  changé ou remis cité dans une ligne de lot (`Lot du...`, `/wikigive`).
- **[validé 07/12]** Wiki Miraheze : une page sans infobox est « à faire » par défaut (avant : « non classée », en orange
  comme les liens normaux, d'où trop de pages qui semblaient faites). Exceptions relevées à la main dans
  `tools/miraheze/status_overrides.json` : listes, classes d'armes, biomes et mécaniques de Calamity → « dans le jeu » ;
  Proficiency, Delicious Meat Ending, Fandom Accuracy, The Voidlands → « fait » ; pages méta (Community Modifications,
  Concept Art, Latest Versions...) et contenu retiré au passé (Ice Tomb, Rare item variants, Prepare to Die\Cry) → sans
  bandeau. Les pages de blague (Hatred, Verity...) restent « à faire ».
- **[technique 22/12]** Wiki Miraheze : un lien vers un titre qui existe à une majuscule ou un « s » près (« Damage reduction », « Wyverns »)
  reçoit une redirection créée par `miraheze_export.py`, jamais dans `wiki/` : les outils et Windows ignorent la casse, la redirection y
  cacherait la vraie page. Catégories sans page : une page par catégorie du Fandom, même farfelue ; les fautes de frappe sont corrigées
  dans les infobox (Crafting Material, Misc, Miscellanous...).
- **[choix]** Wiki Miraheze : les liens vers du contenu pas encore fait sont en gris-bleu pointillé (`#8fa3bf`) et non
  plus en orange, qui est la couleur normale des liens du thème du Fandom (tout paraissait « à faire »).
- **[validé 06/12]** Wiki Miraheze : les images que le Fandom affichait depuis le wiki Terraria de Fandom sont reprises
  telles quelles (« prends celles qui sont sur le wiki fandom »), pas celles de terraria.wiki.gg ; InstantCommons
  désactivé (ManageWiki).

- **[choix 07/12]** Wiki, liens morts relevés par l'audit final : Stratus Star (Zweihandromeda) et Sahara Slicers
  (Shortstrike), sans page, ne sont plus des liens ; Glass Kiln et Gray Zapinator (objets de Terraria sans page chez
  nous) redirigent vers le wiki Terraria (`tgc:`, `tools/miraheze/mod_redirects.json`) ; Rogue redirige vers Spy. Page
  Weapons (`tools/gen_weapons_page.py`) : une arme sans sprite ni image exportée est listée par son nom
  (`{{item|X|mode=text}}`) plutôt qu'avec une image cassée (Bloodinator 1, Vehicle-Borne Improvised Explosive Device).
- **[technique 07/12]** `Template:Value total` (clé de tri de la colonne de prix des tableaux DPL) : chaque champ est
  préfixé par 0 (`0{{#invoke:String|match...}}`), sinon un prix au champ vide (`{{value|0|15|30||0|0}}`) donnait une
  erreur `#expr` dans la cellule (Bombs, Melee weapons) ; prix absent → 0 (`#if`), `String|match` refusant une chaîne vide
  (Elusive Feather, Dirt Clump...).
- **[validé 07/12]** Wiki, objets de lore (demande du 07/12) : toutes les pages « X (Lore) » redirigent vers **Lore
  items** (avant : Lore, Lore#Lore Items, Lore items selon la page) ; les 7 titres du tableau sans page (The Eater of
  Ireland, Destroyer of Sanity, The Destroyer of Ireland, The Forbidden Lantern, Pandora, Fatal Circuit, The
  Fabricational Quartet) ont maintenant leur redirection ; un objet de lore qui a sa page (Awakening) est lié vers elle.
  Images : The Eater/Destroyer of Ireland reprennent celles de The Eater of Worlds / The Destroyer, The Fabricational
  Quartet celle des Exo Mechs (`mod_redirects.json`). Ligne du Destroyer of Ireland réparée (accolade manquante).
- **[validé 07/12]** Wiki, bandeaux : **Mod Calls** est « Kept for history » (17 de ses fonctions n'existent pas dans
  Calamity 2.2.2 : celles « Spy », que Calamity nomme Rogue, et d'autres retirées depuis ; le mod ne les ajoute pas).
  Les pages gardées pour l'histoire et le contenu de Calamity que le mod ne change pas renvoient à la page du **wiki
  officiel** (calamitymod.wiki.gg) quand elle existe : même titre, ou titre d'une redirection vers la page (The
  Fabricational Quartet → Exo Mechs) ; lu dans `wikigg_dump/` (local).
- **[choix 07/12]** Wiki, bandeaux : « From the Calamity Mod » ne dit plus « as this page describes it » (rien ne
  vérifiait que la page décrit le jeu) mais « Calamity Faddon does not change it ». Les 135 listes et mécaniques classées
  « dans le jeu » à la main ajoutent que leurs détails, venus du Fandom, n'ont pas tous été comparés au jeu. Notes par
  page écrites à la main (`tools/miraheze/page_notes.json` : ce que le mod change, ce qui manque) : Lore, Lore items,
  Vanilla item recipes. Une passe complète page par page reste à faire (comparaison avec le wiki officiel).
- **[technique 07/12]** Wiki : le **Recipe Finder** ne marchait pas (le script de `MediaWiki:Common.js` ne se lançait
  que sur « Calamity_Mod_Wiki:Recipe_Finder » ; l'export renomme aussi la forme à soulignés). **Vanilla item recipes**
  (lien rouge sur le Fandom aussi : la page n'y existe plus) : page refaite par `tools/gen_vanilla_recipes_page.py`
  (recettes des objets de Terraria de nos pages « Recipes_*_register », rangées comme sur le wiki officiel).
- **[technique 07/12]** Wiki : le Fandom a remplacé « armor » par « coverings » (page Coverings : « Meteor coverings »,
  « File:Meteor coverings.png ») ; à l'export, un lien « X coverings » absent redirige vers « X armor » (notre page, sinon
  celle du wiki Terraria) et l'image vers « X armor.png » quand nous l'avons (106 redirections). Les 22 images d'ensembles
  de Terraria qui manquaient (Meteor, Cobalt, Molten...) ont été téléchargées dans `terraria_sprites/` (accord de
  l'utilisateur, 07/12).
- **[validé 07/12]** Wiki, bandeaux « From the Calamity Mod » revérifiés (demande du 07/12 : « pour les exo mech le nom
  est changé, le sprite est changé, il y a maintenant le système de résistances »). Comptent comme un changement du mod
  (bandeau cyan, `tools/miraheze_banner.py`, `calamity_changes`) : stats, recette, butin, nom (page renommée, ou objet
  renommé en jeu dont le nom du wiki redirige vers la page de groupe : Phantoplasm Dye → Dyes), comportement codé dans
  `Common/`, **élément** d'arme et **résistances** de PNJ ou d'armure (`WikiData/elements.json`), **sprite** du wiki
  (`Assets/Overrides/Generated/`), méthode de **Taming** propre au boss, **textes** de Calamity réécrits en jeu
  (`Mods.CalamityMod.hjson` : Spy, coverings...), objets à nous ajoutés à une page de groupe (trophées), et
  **nouveau contenu** : la page cite (hors Trivia, See also, Gallery, History, References) une page de contenu ajouté
  par le mod (ennemis de l'Acid Rain, sources d'un debuff, objets d'un sac...). **[choix]** Ce qui manque (`partial`) :
  stats de l'infobox qui diffèrent du code et ne sont pas appliquées ; fonctionnement différent d'après
  `data/wikigg_diff.json` ; nom (le wiki officiel ne connaît la page que sous un autre nom) ; **valeurs** de l'infobox
  dont les nombres diffèrent de la page du wiki officiel (`value_gaps` : set bonus, durées, effets de debuff, prix,
  temps d'utilisation... ; pour un objet ou un PNJ seul, seulement les champs que la comparaison au code ne couvre pas) ;
  notes écrites à la main d'après le code de Calamity (`tools/miraheze/page_notes.json` : Extreme Gravity, Temporal
  Sadness, Vaporfied, Elemental Mix, Crumbling, Dyes). Résultat : 94 pages restent « From the Calamity Mod » sans
  écart, dont 62 listes ou mécaniques (`overview`) et 14 pages vérifiées une à une (Daybroken, Tarra Life, Frozen
  Lungs, Modifiers, Hair Dyes...). Limite : un sprite de PNJ différent du wiki (Exo Mechs) n'est pas détectable
  automatiquement, seuls les sprites d'objets remplacés le sont.
- **[choix 07/12]** Page **Vanilla changes** comparée au wiki officiel (demande du 07/12) : c'est la page du Fandom telle
  quelle (Calamity ~2.0.x, aucune modification depuis `f7063a5`), plus courte et rangée autrement que celle de
  calamitymod.wiki.gg. Inventions du Fandom qui n'existent pas en jeu : Malice Mode, l'Aether dans le ciel et son rituel
  de Shimmer (Astral Ore), les Weak Points. Bandeau : « game », changé (recettes de Vanilla item recipes, objets
  Revengeance et Death, Spy), partiel pour ces inventions et les détails datés (`page_notes.json`).
- **[choix 07/12]** Wiki, passe de relecture (demande du 07/12 : « tous les textes qui décrivent Calamity », pages à
  retirer, page Events, image de Mars Bars). Accueil (`mainpage_fixes` de `tools/miraheze_export.py`) : liens de la
  communauté du Fandom retirés (forum, YouTube, Discord, panneaux d'administration, classement `Special:WikiPoints`)
  au profit du wiki officiel et du Fandom d'origine ; « The Mod » dit que la description est celle du wiki et ce
  qu'ajoute Calamity Faddon ; `<metadesc>` réécrit ; versions (`wiki/Main/Latest Versions.txt`, 1.5.1.006 sur le
  Fandom) : Calamity 2.2.4 (version chargée par le jeu), Music 2.1.0, tModLoader 2026.6.3.4, Terraria 1.4.4.9.
  34 pages de gestion du Fandom/Gamepedia retirées de `wiki/` (noticeboards, administrateurs, bureaucrates, Version
  History, Help:Gadget-HotCat..., copie de l'accueil `Calamity Mod Wiki/editcopy`) ; le bot n'a pas le droit de
  supprimer : à supprimer à la main sur Miraheze. Gardées pour décision : About, Copyrights, General disclaimer,
  Rules and guidelines, Sandbox. Page **Events** créée (`tools/gen_events_page.py`, modèle du wiki officiel) : les
  redirections du Fandom (Blood Moon -> Events#Blood Moon...) la visaient déjà ; sections vanilla reprises d'Invasions,
  événements du mod résumés avec lien. Infobox dont l'image est plus large qu'elle : élargie par `faddon.js` (600 px
  au plus) ; images des tableaux de recettes limitées à 64 px de haut (`faddon.css`). Barre latérale : Coverings (et
  non Accessories, page absente), section World (Biomes, Events, Challenges). Redirections de noms renommés par le
  Fandom (`mod_redirects.json` : Rogue weapons -> Spy weapons, Corpulent armor -> Corpulent coverings, Ultimate Boss
  Rush -> Ultimate Challenge Rush...). Catégories de suivi DPL4 cachées (`__HIDDENCAT__`).
- **[choix 07/12]** Redirections cassées corrigées dans `wiki/` : Noxus, Entropic God, Noxus et Chaos Construct visaient
  « The Entropic God, Noxus », page absente (le Fandom a renommé le boss Purgatory Arbiter, Umbrus : mêmes Chaos
  Constructs, Umbren Sprayer pour Noxus Sprayer) -> Purgatory Arbiter, Umbrus, plus une redirection depuis l'ancien
  nom ; Ash Block (`tgc : Ash Block`, espaces). 32 pages avaient des liens externes vers calamitymod.fandom.com :
  liens internes quand la page existe (script ponctuel, `?so=search` / `?veaction=edit` retirés). Liens externes
  entre doubles crochets (Ancient Console, Divine Intervention) réparés ; `gphelp:` (Gamepedia) -> `mw:` dans 3 docs
  de modèles. Table des matières d'Events à deux niveaux (un type d'événement du mod = une section). Restent : `soa:`
  (Shadows of Abaddon, 4 redirections) à déclarer dans Special:Interwiki ; Scarlet Devil -> Scarlet Angel et Virid
  Vanguard (buff) -> Virid Vanguard (objets de Calamity sans page) ; War, Horseman of the Apocalypse (Weapon) (objet
  du Fandom cité dans une recette, sans page).
- **[validé 07/12]** **Scarlet Devil = Vermillion Angel** et **Virid Vanguard = Virid Vangar** : le Fandom a renommé
  ces deux objets de Calamity (Scarlet Devil -> Scarlet Angel -> Vermillion Angel, redirection jamais mise à jour ;
  Virid Vanguard déplacé sans redirection, ses listes le citent encore). Leurs pages décrivent la version de
  2.0.1.005 : Vermillion Angel = infobulle, recette (Wrathwing, Phantasmal Ruin, Shadowspec Bar) et +20 % de critique de
  Scarlet Devil ; Virid Vangar = Ancient Manipulator, 8 barres, mana 10, use 14, recul 5, Turquoise de Virid Vanguard
  (Empress Blade -> Blade Staff, Rear Gar et le gar : vandalisme). Nos deux objets (`WikiWeapons1119c.cs`, écrits
  d'après les pages) faisaient doublon. Règle commune des objets renommés et refaits (23/10, 29/10) par
  `tools/glossary.json` -> `replacements` : Full Fandom = notre objet, celui de Calamity masqué ; Calamity++ = l'objet
  de Calamity sous le nom du wiki, le nôtre masqué. **[technique]** `gen_baseline.py` cherche l'objet au nom de la page
  dans tout `Content/` pour ces remplacements (avant : `Content/Legacy/` seulement). Redirections de `wiki/` : Scarlet
  Devil -> Vermillion Angel, Virid Vanguard et Virid Vanguard (buff) -> Virid Vangar.
- **[validé 07/12]** **War, Horseman of the Apocalypse** (cité seulement par une recette de la Cosmic Anvil) : proposition
  A, mais dans **les deux modes** (règle du 29/10, rappelée le 07/12 : un objet que le wiki connaît sans lui donner
  d'effet n'en a pas en Full Fandom, seulement en Calamity++). Full Fandom : objet sans attaque, infobulle « Has no known
  effect », fabricable par la recette du wiki. Calamity++ **[choix]** : épée courte (estoc, true melee) 666 dégâts, use
  8, recul 6,5, rareté 15, War Cleave 5 s ; chaque ennemi tué fait tomber 3 lames rouges du ciel (à 10 blocs au-dessus,
  tête chercheuse 700 px, moitié des dégâts, War Cleave). Image : Iron Shortsword du jeu teintée rouge sang au dessin
  (pas de sprite). Page créée dans `wiki/` (`{{mode}}`).
- **[validé 08/12]** Retour de tests du 07/12 :
  - **[technique]** Sprites du wiki de nos objets : `TextureOverrides` cherchait d'abord un objet de Calamity par
    `ModContent.TryFind`, qui suit les `[LegacyName]` ; la Flask of Brimstone (« CalamitasBrew ») et 11 objets de Calamity
    qui remplacent nos portages (Star Shower pour Starfall, Thread of Eradication pour Deathwind...) prenaient l'image du
    wiki de nos objets. Nom de classe exact exigé.
  - **[validé]** Microcell Cut : icône agrandie x2 (60×80, image faite à la main dans `Assets/Overrides/Items/`, qui
    passe avant l'image générée) ; l'estoc garde l'image du wiki (30×40).
  - **[validé]** Level Meters et Stat Meter de Calamity : en vente (`Item.isAShopItem`), l'infobulle ne montre ni niveau,
    ni bonus, ni statistiques (`Common/Shops/StatMeterShopTooltip.cs`). Auto-test (21/12) : 2 lignes en boutique, 6 sur 6
    hors boutique.
  - **[validé]** Metabolic Converter retiré du sac de Crabulon (ajouté dans notre page Treasure Bag en attendant The
    Inventors, qui existent) ; la page de l'objet lie [[The Inventors]] (le Fandom écrivait `[[Crabulon|The Inventors]]`).
  - Éléments d'armure (question de l'utilisateur) : les attaques d'un ennemi ont pour éléments ceux auxquels il résiste
    ([choix] du 31/10) ; pour chacun, x0,5 si l'ensemble y résiste, x2 s'il y est vulnérable ; produit, borné entre
    x0,25 et x4. Une résistance et une vulnérabilité s'annulent (x1) ; deux résistances : x0,25 ; deux vulnérabilités : x4.
  - Recherche du wiki : liens à l'ancienne casse corrigés (`[[BOHLDOHR]]` -> `[[Bohldohr]]`, `[[Hive (Enemy)|...]]`),
    les redirections que l'export créait pour eux (et « Gel Armor ») sont supprimées en ligne (`CASE_FIXED` de
    `miraheze_export.py`). **[validé 08/12]** Suggestions sensibles à la casse après la première lettre (recherche de
    base de MediaWiki) : extension TitleKey activée dans ManageWiki → Extensions (incompatible avec CirrusSearch, qui
    demande de toute façon un steward de Miraheze). Index reconstruit par Miraheze à l'activation.
  - **[validé 08/12]** Doublons à la casse près (57 paires, ex. « Wulfrum Armor » / « Wulfrum armor », redirections du
    Fandom, pages perdues, « X coverings ») : avec TitleKey, ils s'affichaient côte à côte dans les suggestions. L'export
    (`dedupe_case` de `miraheze_export.py`, remplace la liste `CASE_FIXED`) n'en garde qu'un : la vraie page s'il y en a
    une ; entre deux redirections, la plus utilisée (liens et paramètres de modèles, textes affichés exclus), puis celle
    dont la casse suit sa cible, puis celle qui a le moins de majuscules. Les liens vers les titres retirés sont réécrits
    (texte affiché conservé) et Template:Tr reçoit une table titre retiré → titre gardé pour les liens calculés
    (`{{item}}`, `{{trl}}`, recettes). Titres retirés : `miraheze/case_removed.json`, supprimés en ligne par le bot.
    Dans `wiki/` : les 56 `[[spell tome]]` (classe d'armes) visent `[[Spell tomes|...]]` et les 3 « Spell Tome » des
    pages de versions (objet de Terraria) `tgc:Spell Tome`, « Spell Tome » restant l'objet de Terraria ; le lien « Music
    Boxes on the vanilla wiki » de Music Boxes vise `tgc:`.
  - **[technique 23/12]** Entre deux redirections, le titre déjà en ligne est gardé (`CASE_KEPT`, 10 titres) : un lien de plus dans `wiki/`
    inversait le choix et le titre gardé n'existait pas en ligne.
  - **[technique 21/12]** Même réécriture pour les liens rouges `[[...]]` qui ne diffèrent d'un titre existant que par
    la casse (« Silva Armor », « Statigel Armor », « Hydrothermic Armor » des changelogs → « ... armor ») : 8 liens. Ils
    ne vont pas dans `case_removed.json` (rien à supprimer en ligne). Lien rouge « Augur of the Elements » de Template:Master
    Template Weapons → « Augar of the Elements » (orthographe de notre page).
  - **[technique 21/12]** Modèles cassés relevés par Special:WantedTemplates : `Template:Value` appelait « Template:4 »
    et « Template:5 » sur ~2 400 pages (accolade manquante du Fandom, `{{{4|}}` au lieu de `{{{4|}}}`, séparateurs des
    prix faussés) : corrigé. `{{Modifier|rogue}}` (98 pages) affichait « Template:Error » : le Fandom avait renommé la clé
    en `spy` dans `Template:Modifier/l10n`, `rogue` ajouté comme alias ; `Template:Error` créé (message en rouge).
    `Template:Absolute` (appelé par 16 matériaux de la chaîne Absolute sans avoir jamais existé) créé : navbox de ces
    16 pages. `{{kbauto|25}}` (Crabulon) et `{{99999}}` (Crackling) remplacés par la valeur. Reste `Template:HK CP Icon
    Mini` (Dung Defender, blague Hollow Knight), laissé. Pages orphelines (Special:Lonelypages) : le guide « King Slime
    (Calamity Changes) » ajouté à Template:Guides (King Slime redirige vers le wiki Terraria), liens « crafting tree »
    ajoutés sur Overloaded Combatant Blaster, Clockwork Bar et Elemental Gauntlet ; les autres sont des pages techniques.
  - **[choix 21/12]** Catégories sans page (Special:WantedCategories : 402, posées surtout par les infobox, ex.
    « Godseeker Mode-only items » sur 856 pages, « Fire element weapons ») : `miraheze_sync.py categories` en garde la
    liste, l'export (`category_stubs`) leur écrit une phrase et une catégorie parente (format des catégories du Fandom :
    parente seule) quand le nom suit une famille : éléments (17 éléments de `Common/Elements`, parente « Elements »), « X AI
    NPCs » (lien vers X s'il existe), « X NPCs » seulement si X est une page, « Items crafted at X », raretés, types de
    coverings, plus une liste fixe (Godseeker / Epilogue only, Calamity++ content...). Catégories de suivi de MediaWiki :
    `__HIDDENCAT__`. Restent sans page 63 noms vandalisés ou sans cible (« Pretty bad ngl... NPCs », « Idk NPCs »...).
  - **[technique 21/12]** Paramètres d'infobox en double (MediaWiki garde le dernier, la catégorie « Pages using duplicate
    arguments in template calls » en comptait 101) : 19 pages corrigées sans changer ce que lit le mod. Doublons identiques
    retirés ; drapeaux contradictoires (`hardmode = no` puis `yes`) : la valeur gardée est celle que le wiki affichait
    déjà, sauf Oil Bottle (son texte dit « Pre-Hardmode covering ») ; deux debuffs → `debuff2`/`duration2` (Blockhound :
    Sunscreamed reste le premier, c'est lui que `gen_enemies.py` applique au contact) ; immunités → `immune4` ; Aflaming
    Crystalliser : `proj3`, et les légendes s'écrivent `proj2caption` (le modèle ne lit pas `projcaption2`). Éléments :
    Aquatic Shardstone perd « slash » et The Wall of Bronze « resistant4 = Cold », que le mod n'applique pas (il lisait le
    dernier). `elements.json` régénéré : Amazon Prime y gagne les éléments de son infobox corrigée le 09/12 (bb1a3d0e).
  - **[technique 21/12]** Balises de section des infobox : l'éditeur du Fandom avait réécrit `<section begin=npc
    infobox />` en `begin="npc" infobox=""` (section « npc »), si bien que les `{{#lst:Boss|npc infobox}}` des guides ne
    trouvaient rien (catégorie « Pages transcluding nonexistent sections »). 143 balises de 75 pages ramenées à
    `<section begin="npc infobox" />` ; balise de début ou de fin ajoutée sur 7 pages (The Old Duke, The Wall of Bronze,
    Provig...). Guides : Astrum Deus → Astral Deus, Dragonfolly → The Magnificent Lightning Avian (cibles des
    redirections) ; celui des Exo Mechs n'inclut plus rien (la page des Exo Mechs n'a pas d'infobox). Aussi : `expectedrows`
    retiré de Creation Bar et Flah Bricks (contrôle du modèle Recipes qui les classait en erreur), `<source>` →
    `<syntaxhighlight>` dans Module:Arguments/doc. Laissés tels quels : les noms de blague des infobox (« Supa Evil
    Creepie Crawlie Guy (TM) » de The Slime God, `ai = idk`...), qui donnent des catégories sans page.
  - **[choix 21/12]** Illumifern, Welkinbell et leurs graines (plantes de *Shadows of Abaddon*, données par le Stuffed
    Fish de Calamity quand ce mod est chargé) : sur le Fandom, des redirections vers `soa:`, préfixe interwiki absent de
    notre wiki (Special:BrokenRedirects). Remplacées par une page de deux phrases (plante d'un autre mod, absente de
    Calamity Faddon). Ajouter le préfixe `soa` serait une modification de Special:Interwiki : à l'utilisateur.
  - **[choix 21/12]** Guides de stratégie des six « -gen » de l'Elemental route (Carcinogen, Hydrogen, Ionogen, Oxygen,
    Pathogen, Phytogen ; le Fandom n'en avait aucun) : écrits d'après ce que fait le mod (PV `{{dv}}`, attaques, délais
    lus dans `Content/NPCs/<Boss>/`), plan des guides du Fandom (terrain, équipement, combat, conseils). Ajoutés à
    `Template:Guides` (Hardmode, après Cryogen) avec Pyrogen, dont le guide existait sans y figurer ; icône = masque du
    boss ; `{{dablink}}` vers le guide en tête de « Behavior » sur chaque page de boss.
    Même nuit : guide de Garon (lien rouge depuis sa page), guide de Sigmund (le Fandom n'avait que « Git good », gardé
    en première ligne), tous deux au navbox ; liens vers des guides au mauvais nom corrigés (Astral Deus → Astrum Deus,
    The Magnificent Lightning Avian → The Dragonfolly, Wall of Bronze → The Wall of Bronze) ; 9 guides de la nuit
    ajoutés à `wiki/index.json` (l'export les trouvait déjà par leur nom de fichier).
    Puis guides de Supreme Cryogen (page écrite comme un message d'enfant, laissée telle quelle, lien vers le guide
    ajouté en bas) et du Grand Thunder Cnidrion (sans rien reprendre du vandalisme de sa page).
    Puis Distortion Essence Sphere (après The Starborn Moth), The Forbidden Lantern (après Brimstone Elemental), Destroyer of Sanity (rangée Superbosses), Ceasing Void, Devil of Vehemence, Scramodogen (après Phytogen dans le navbox), Mirage Mallah (le guide dit que le Canopic Jar n'existe qu'en Calamity++), Pandora, Profusion, Acidsighter, Mechawyrm, Bizhaarim (titre court du lien rouge de sa page) Xeroc, Yald'xoroath, Umbrus et Exodygen (rangée Superbosses du navbox) ; Umbrus : écrit d'abord sous « Guide:Purgatory Arbiter, Umbrus strategies », puis fusionné dans le
    « Guide:Umbrus strategies » du Fandom (sa liste d'équipement gardée en « Suggested gear »), l'autre titre devenu une redirection, The Calamity et Unstable Calamity (« Guide:Unstable Calamity strategies », nom que Challenges utilisait déjà ; le lien de sa page, « The Unstable Calamity », corrigé) (méthodes de Taming [choix, à valider] citées telles que le mod les fait).
  - **[choix 21/12]** Guides du Fandom mis à jour pour les combats que le mod change : Crabulon (phase passive de Full
    Fandom, seconde phase sous terre, Crabulon intoxiqué ; apparition par fusion Mushroom Elemental + Barocrab) et Ravager
    (« The Fight » réécrit pour Meatmetal Sans : 23 coups comptés, Calamity++ puis Full Fandom avec phase 1.5, phase 2 et
    modes ; conseil de ne pas l'épargner, la page en fait une trahison mortelle). Équipement du Fandom laissé tel quel, avec
    une phrase qui dit qu'il compte peu. Les autres boss ne changent que par leurs stats ou le Taming : guides inchangés.
    Page Crabulon : note (Notes) sur ce qui est propre à Full Fandom, comme celle de la page Ravager. À revoir si la
    seconde phase passe aussi en Calamity++ (décision en attente).
- **[choix 21/12]** Liens rouges les plus fréquents : page « Permanent Power-ups » créée (19 liens et deux redirections du
  Fandom pointaient vers elle sans qu'elle existe), rédigée d'après les pages de chaque objet (pas de valeurs de vie : les
  pages n'en donnent pas) ; redirection « The Entropic God, Umbrus » → « Purgatory Arbiter, Umbrus » (15 pages l'utilisent) ; redirections Rogue → Rogue Class,
  Rogue weapons → Rogue weapon, Corpulent armor → Corpulent coverings, Whips → Whip.
  `Template:Guides` : « The Great Sand Shark » sans lien tant que son guide n'existe pas (lien rouge sur les 34 pages qui
  portent le navbox ; le guide attend la décision sur son combat, `docs/ROADMAP.md`).
  49 redirections vers terraria.wiki.gg (`#REDIRECT [[tgc:...]]`, comme les ~1000 du Fandom) pour les objets vanilla que
  nos pages citent sans page : teintures, armures de chlorophyte, de tortue et de spectre de « Vanilla item recipes », plus
  Glass Kiln, Gray Zapinator et Rope. Liens rouges laissés : ceux des navbox du Fandom (Lacelic Tonic, Lunar Kunai...), le
  navbox des personnages sur Estranged Son (même liste que sur les autres pages d'ennemis), un projectile (Stratus Star). Puis « Noxus Sprayer » (Challenges) → redirection vers [[Umbren Sprayer]], son nom après le renommage Noxus → Umbrus.
  **[technique]** Supreme Cryogen : les trois images du Fandom (Hydrogen, Oxygen, Scramodogen) étaient imbriquées l'une
  dans la légende de l'autre ; notre MediaWiki affiche alors le wikitexte brut. Séparées en trois vignettes, mêmes légendes.
  **[technique]** Page d'accueil : icônes de The Scrapyard Ensemble, Cyrogen et The Wall of Gifts prises dans les fichiers
  existants (Scrapyard Ensemble.png, Cryogen map.png, Wall of Gifts.png) ; Necron, Seeker et Void Hydra n'ont aucune image,
  ni chez nous ni sur le Fandom (liens d'image rouges laissés). Bandeau « Edited for Calamity Faddon » : les modèles des
  titres de section ({{fantag|...}}) en sont retirés, ils s'affichaient en wikitexte brut (`miraheze_banner.py`).
  **[choix 21/12]** Bandeau « Old Calamity content, brought back » des refontes de `Common/Legacy` (93 pages, Hydra, Magna
  Cannon...) : paramètre `fullonly`, qui ajoute que cette ancienne version n'existe qu'en Full Fandom et que Calamity++ garde
  celle de Calamity 2.2.2. Les textes de ces pages ne décrivent que l'ancienne version (seules les stats ont `{{mode}}`).
  Mêmes nuits : notes de mode sur les pages Crabulon et Spy (section Stealth).
- **[validé 08/12] Retour de tests du 08/12** (wiki) :
  - Interwikis tgc, thm, soa marqués « Forward » (`iw_local`, Special:Interwiki) : MediaWiki ne suit une redirection
    vers un autre wiki que pour un préfixe local ; avant, Traveling Merchant affichait une page « Redirect page ».
  - Template:Mode : le « / » n'apparaît que si les deux valeurs existent ; une valeur seule porte la classe `mode-only`
    et `faddon.css` masque la ligne de liste entière (`li:has(> .mode-only:first-child)`) quand l'autre mode est choisi.
    Écriture d'une ligne propre à un mode : `* {{mode||texte}}` (et non `{{mode||* texte}}`, qui cassait la liste).
  - Phrase « Yo, I'm Hungary !! » (Calamity++) déplacée de la page Taming vers les Notes de Yharic Delight.
  - **[choix 21/12]** Page Taming : tableau « Other bosses » (avant Epilogue) avec les 22 méthodes des boss que la page
    oubliait (Acidsighter, Goozma, les six Elementals, Garon, Sigmund...), écrites d'après le code et les guides, valeurs
    `{{mode}}` de `Balance/taming.json`. Ces méthodes restent « [choix, à valider] » chacune dans sa section. À trancher :
    garder un tableau à part ou ranger chaque ligne dans le tableau de sa période (Pre Hardmode, Hardmode...).
  - **Estranged Son** : page créée (`wiki/Main/Estranged Son.txt`) d'après celle du Giant Worm du wiki de Terraria, au
    format des pages de vers du Fandom (Dried Seeker : infobox + segments). Valeurs du code (`EstrangedSon.cs`) ;
    Expert = double des PV et des dégâts (règle de Terraria). Images composées depuis les sprites du mod
    (`wiki_sprites_custom/Estranged Son*.png` : ver entier à l'horizontale, tête à droite, segments espacés de 20 px).
  - Page `AI` créée (redirection vers `tgc:AI`) : l'en-tête « AI Type » de l'infobox de PNJ y renvoie, lien rouge sur
    toutes les pages d'ennemis (absente du Fandom aussi).
- **[validé 08/12] Retour de tests du 08/12 (2)** :
  - Ligne « In the Community Content Remix Mod, the Wulfrum Excavator acts as an alternative boss fight » retirée de The
    Inventors et de son guide (demande de l'utilisateur ; le Wulfrum Excavator est un boss du mod).
  - **The Inventors** : les noms « Egbert » de l'infobox (vandalisme) sont remplacés dans `wiki/` par les vrais noms, ceux
    de la page Treasure Bag (Wulfrum Grappling Gun, Metal Scrap, Energy Core, Energy Orb, Screwdriver, Blunderbuss,
    Prosthesis, Fusion Array, Shock Cutter, John/Jane Wulfrum Mask/Trophy). **[choix]** Butin : une arme parmi les 5 de
    la page (Screwdriver et Fusion Array manquaient ; WikiLoot les ajoutait au sac à 33 % chacun, à part). Le Wulfrum
    Grappling Gun (100 %) attend son sprite (`docs/SPRITES.md`).
  - `tools/mentioned_missing.py` lit aussi le butin des infobox de PNJ (148 noms de plus) ; tri et propositions dans
    `docs/OBJETS_CITES.md`, section 11.
  - **À trancher** : le Fandom fait du **Wulfrum Screwdriver** une potion (copie de la page Screwdriver), alors que celui
    de Calamity est une épée courte (ex-Wulfrum Blade, refaite en 2.0.1.001). La rareté 6, le prix et la recette de la
    potion (5 Screwdriver + 30 Blood Orb, Alchemy Table) s'appliquent aujourd'hui à l'épée courte. Règle des objets
    refaits proposée : potion en Full Fandom, épée courte en Calamity++.
- **[technique 07/12]** `build.txt` : `terraria_sprites/`, `fandom_commons_sprites/` et `fandom_sprites_case/` ajoutés à
  `buildIgnore`. Les images du wiki partaient dans le `.tmod` (38 Mo, 2164 avertissements « unknown image type », un
  empaquetage de plusieurs heures) ; il fait maintenant 7,8 Mo et se construit en 17 s.

### Liens vers le wiki de Terraria (09/12)

- **[technique 09/12]** Le Fandom écrit des liens et redirections `tgc:` avec une casse que terraria.wiki.gg ne
  connaît pas (`[[tgc:Nebula Armor]]`, la page s'appelle « Nebula armor ») : on arrivait sur une page vide du wiki de
  Terraria. `tools/fix_tgc_links.py` relève les 2188 cibles, demande à l'API de terraria.wiki.gg lesquelles existent
  (cache `data/tgc_titles.json`), corrige la casse (casse « phrase » puis recherche de titres) et réécrit `wiki/`.
  12 cibles corrigées ainsi, 9 à la main (fautes de frappe et anciens noms du Fandom : Hermes Boot, Red Admrial
  Butterfly, Magic Regeneration Potion → Mana Regeneration Potion, Underground Mushroom → Glowing Mushroom biome,
  Scutlix Rider → Scutlix Gunner, Slowness → Slow, Giga Zapper → Gigazapper, Night%27s Edge, Coverings →
  Accessories), les « Lunar Hamaxe » vers la page de chaque hamaxe. Restent sans page : Confetti Grenade (redirection
  du Fandom vers un objet qui n'existe pas), Poobium Bar (inventé), Template:Hint.
- **[technique 09/12]** Amazon Prime : `imagealt = [[File:...|thumb]]|<nowiki>280px]]</nowiki>` ajoutait un paramètre sans
  nom à l'infobox, ce qui décalait toutes les lignes de butin (images cassées, quantités et chances mélangées, retour de
  l'utilisateur). Remplacé par `[[File:Amazon Prime.png|280px]]` ; même nettoyage sur Amazon (`[[[[File:...]]|280px]]`).
  Aucune autre page n'a de lien déséquilibré dans un champ d'infobox.
- **[technique 22/12]** Objets sans image dans le dump (provisoires, trophées et masques générés...) : `tools/showcase/icons.py`
  lance le jeu, qui dessine l'icône d'inventaire de chaque objet (teinte comprise, `Common/Debug/ItemIcons.cs`) dans
  `miraheze/game_icons/`. L'export du wiki s'en sert en dernier recours, pour les objets cités par une page ; pas pour les textes
  de lore, qui portent le nom de leur boss.

## 11. Addons (« community modifications », `reports/addons.md`) et sources de `OtherMods/`

- **[validé 29/10]** Règle générale : ce que le Fandom attribue à un addon est **faux ou erroné**. Soit c'est inventé de
  toutes pièces, soit c'est du contenu qui n'appartient pas à l'addon nommé. Une page « addon » se traite donc comme les
  autres pages du Fandom. Elle ne vaut pas description d'un mod réel.
- **[validé 29/10]** État de chaque addon (selon l'utilisateur) :

  | Addon | Réalité | Source dans `OtherMods/` |
  |---|---|---|
  | Calamity: Community Remix | existe ; une partie du contenu du Fandom y a été ajoutée, modifiée pour être jouable ; beaucoup de pages décrivent du contenu qui n'y est pas. Contient aussi Hypnos et Polyphemalus | `CalRemix/` |
  | Calamity Hunt | existe : ajoute Goozma, en **une** version ; le Fandom en décrit plusieurs, nous en ferons **3** | `CalamityHunt/` |
  | Deimos, the Starborn Princess | = **Everquartz' Adventure** ; beaucoup de contenu du Fandom n'y est pas | `EverquartzAdventure/` |
  | Cataclysm | existe, ajoute une partie du contenu du Fandom ; beaucoup de contenu du Fandom n'y est pas | `CataclysmMod/` |
  | Infernum | existe ; l'essentiel de son contenu n'est pas sur le Fandom (référence au cas où) | `InfernumMode/` |
  | Catalyst | existe, sans dépôt public : version très modifiée d'Astrageldon, éloignée de ce que nous ferons (pour le boss du moins) | — |
  | Sloome | existe, sans dépôt public | — |
  | Apotheosis & Friends | existe, sans dépôt public | — |
  | Calamity: Tales of the Aquatic | **inventé** en totalité | — |
  | Calamity's Souls | **inventé** | — |
  | Calamity's Plantation | **inventé** (pas de page, seulement évoqué) | — |
  | Legendaries+ | **inventé** | — |
  | Emphatic Untamed Calamity | **inventé** | — |
  | Fargo's Souls DLC (Fargo Souls Mod x Calamity) | le DLC n'a pas de dépôt (simples liens avec d'autres mods) ; Fargo's Souls existe, idées reprises du Fandom inconnues | `FargosSoulsMod/` |
  | Wrath of the Gods | existe (Avatar of Emptiness, Nameless Deity) | `WrathOfTheGodsPublic/` |
  | Calamity Loot Swap | existe, mais ne fait qu'échanger du butin : n'ajoute rien | — |
  | Hypnos in Calamity, Polyphemalus, Calamity's Vanities | existent ; Hypnos et Polyphemalus ont une version dans CalRemix (dépôts d'origine disponibles chez l'utilisateur si besoin) | — |
  | Wakasagihime | selon le Fandom, mod séparé d'Artienia ; l'utilisateur pense qu'elle est dans CalRemix (introuvable dans `CalRemix/` le 29/10) | — |
  | Tranquility / Caeles Mod, Distorted Memories, Voidmaster's Threnody, Profaned Birb, Yharim Worm, Calamitous Absolution, Bloop's Items, Calamitous Journeys, Buh Deez, Add-on content, « terraria fan ideas wiki (not) », Wrath of the Mammoth | **inventés** | — |

  Variantes d'écriture de `reports/addons.md` ramenées au même addon : Sloome (« Sloome addon », « Calamity: Sloome
  Mod », « Sloome Mod »), Community Remix (« Calamity Community Remix », « Communiy Remix », « Community Content
  Remix »), Tales of the Aquatic, Catalyst, Infernum, Wrath of the Gods (« Wrath Of The God's »...), Fargo's (« Fargo's
  Soul Mod »). La page *Community Modifications* cite aussi Bad Apple (Goozma Boss), Unofficial Calamity Mod Music,
  Bags, Calamity Texture Pack et des traductions : ils ne sont rattachés à aucune page de contenu.
- **[choix]** Licences des sources de `OtherMods/` (lues le 29/10). Ce n'est pas un avis juridique :
  - **CalamityModPublic** : propriétaire (Azafure). La reprise de code est permise avec le crédit habituel ; elle
    n'autorise ni les sprites ni la redistribution.
  - **CataclysmMod** (MIT, © 2020 Stevie), **InfernumMode** (MIT, © 2025 Javyz) et **FargosSoulsMod** (MIT, © 2024
    Fargo Team) : code réutilisable en gardant la
    mention de copyright et la licence MIT dans le fichier repris. Vérifier les sprites un par un : les artistes ne
    sont pas forcément couverts.
  - **CalamityHunt** et **EverquartzAdventure** (GPL v3) : code réutilisable (décision ci-dessous).
  - **CalRemix** et **WrathOfTheGodsPublic** : aucune licence dans le dépôt, donc tous droits réservés par défaut :
    **inspiration seulement**.
- **[validé 29/10]** Licences du dépôt séparées fichier par fichier (`LICENSE.md`, `REUSE.toml`, `LICENSES/`) :
  - notre code : **GPL v3 ou ultérieure** ;
  - code repris : sa licence d'origine (GPL v3 pour Calamity Hunt et Everquartz' Adventure, MIT, ou
    `LicenseRef-Calamity` pour le code d'Azafure dans `Content/Legacy/`, avec en-têtes SPDX) ;
  - wiki : **CC BY-NC-SA 3.0**, d'après la page « Calamity Mod Wiki:Copyrights » du Fandom. Elle interdit l'usage
    commercial, ce qui ne pose pas de problème pour un mod gratuit.

  **À revoir plus tard** (reporté par l'utilisateur) :
  - le mod compilé réunit dans une seule DLL du code GPL et du code adapté de Calamity, que la GPL ne permet pas de
    combiner tel quel ;
  - les sprites de Calamity et du wiki, qu'aucune licence ne permet de redistribuer.
- **[validé 29/10]** Contenu sans page ou à page vide (objet seulement cité, page sans contenu) : en Full Fandom,
  probablement absent, ou un objet sans effet. En **Calamity++**, on crée du vrai contenu (« plus de contenu = plus
  cool »). C'est à décider au cas par cas avec l'utilisateur, selon `docs/MODES.md`.
- **[validé 29/10]** Des pages du wiki n'apparaissent dans aucune liste de la page principale (exemple : le biome
  **Aether**). Pour savoir ce que le wiki contient, ne jamais s'en tenir aux navbox ni aux listes de la page d'accueil :
  partir de l'index de toutes les pages (`data/wiki_index.json`).

## 12. Dimensions (`Content/Subworlds/`, SubworldLibrary)

- [choix] (12/12) Les dimensions du wiki (« subworld » : The Void, Dragon's Aerie, Caelus, Pot of Pain, The Exosphere...)
  passent par **SubworldLibrary** (2.3.0.1, Workshop), ajoutée aux `modReferences` : le mod en dépend désormais. C'est
  une bibliothèque (son API seulement, pas de code repris). DLL de compilation : `python tools/extract_calamity_dll.py
  --mod SubworldLibrary` → `lib/`. À valider (alternative : dimensions faites à la main, beaucoup plus lourd).
- [technique] Une dimension est un monde à part, sauvegardé à côté du monde principal (sauf The Exosphere). L'avancement
  est recopié en entrant : drapeaux de Terraria et tous ceux de `DownedBossSystem` de Calamity (par réflexion), plus
  `TalkedToDraedon`. En sortant, l'inverse : un drapeau passé à vrai dans la dimension (Exo Mechs vaincus dans The
  Exosphere) l'est aussi dans le monde principal (`Content/Subworlds/SubworldShared.cs`, SubworldProgress).

### The Void (12/12, `Content/Subworlds/TheVoid/`)

- [technique 22/12] Surface à la ligne 12, cavernes à la ligne 13 (`TheVoid.Surface`, `Rock`), au lieu de 1 et 2 :
  `WorldGen.UpdateWorld` tire une ligne entre 10 et la surface - 1 et plantait à chaque tick, sans message visible.
  `PostUpdateWorld` ne tournait donc jamais dans The Void (durcissement de la lave et du shimmer). Remis à chaque entrée
  (`OnLoad`) pour les mondes déjà créés.
- [technique 22/12] Caelus, Exosphere, Dragon's Aerie : surface à H - 44, cavernes à H - 42 (`OpenSky.SetLayers`), au lieu de
  H - 20 / H - 10 (Aerie : H - 40 / H - 20) : même défaut, plus rare (la pousse des herbes de `WorldGen.PlantAlch`).
Pages The Void, Cave Entrance, The pure dark, Plants (Pale Moss). Contenu existant réutilisé : Sallowrack (matériau
généré), Glowflies et Chasm Beast (ennemis générés).

- Entrée : un **Cave Entrance** (4 × 4, indestructible, repéré par la Dangersense, visible au Spelunker) caché dans la
  roche ; clic droit : on entre dans The Void devant son Cave Entrance ; celui de The Void ramène devant celui du monde.
- [choix] Monde principal : **un** Cave Entrance par monde, posé au premier chargement (anciens mondes compris), dans les
  cavernes (sous la couche de roche + 60, au-dessus de l'Underworld - 260), au milieu d'un carré de 8 × 8 presque plein de
  roche, hors Dungeon, temple, minerais et structures ; les trous du carré sont bouchés à la pierre (« hidden behind
  blocks »). Position gardée dans le monde.
- [choix] Objet Cave Entrance : sans recette ni butin (pour les tests et l'icône du curseur), un par pile.
- [choix] Taille : 1200 × 1800 cases, tout souterrain (aucun ciel). Zones de haut en bas : Overgrowth (lignes 40-400),
  Rock Pools (400-760), Cliffs (760-1120), The pure dark (1120-1530), The Nest (1560-1690, 360 cases de large).
- Génération : roche pleine de Sallowrack ; **un seul chemin** sinueux de l'arrivée au Nest, qui traverse les quatre
  zones ; des grottes accrochées au chemin par des branches, dont beaucoup finissent en impasse (« occasionally branch
  off into other biomes or dead ends »).
  - Overgrowth : la Sallowrack exposée se couvre de Pale Moss (65 %). [choix] Pas encore de vignes ni de plantes
    lumineuses (pas de sprite ni de page).
  - Rock Pools : toute la zone est noyée, sauf le haut de chaque grotte (les « coves » pour respirer).
  - Cliffs : un ravin vertical de 4 à 130 cases de large, corniches accrochées à une paroi, stalagmites et stalactites
    (pointes de roche).
  - The pure dark : grottes, taches de sable sur le sol, jusqu'à 7 maisons en ruine (Gray Brick, bois, murs troués)
    avec un coffre ; [choix] butin du coffre : 4 tirages parmi Night Owl, Shine, Spelunker, Trapsight, Greater Healing
    Potion, Gold Coin, Glowstick, Bone.
  - The Nest : grande salle vide (l'arène du boss de The Void : la page ne le décrit pas, donc pas de boss).
- Lumières : toute source de lumière posée dans The Void s'éteint 8 s plus tard, comme par un fil (torches, bougies,
  lampes, lanternes, candélabres, lustres, feux de camp, cheminées, lampadaires, guirlandes ; meubles lumineux des mods :
  leur propre réaction au fil) ; [choix] un bloc lumineux est cassé et rend son objet.
- Lave et shimmer durcissent aussitôt (obsidienne, Aetherium), dans un rayon de 70 × 50 cases autour des joueurs.
- Magic Mirror et ses améliorations : on sort de The Void (règle commune aux dimensions, `Content/Subworlds/SubworldShared.cs`) (au point d'apparition du monde) ; [choix] la Recall Potion
  aussi (même effet de rappel). L'Escape Rope n'existe pas dans le jeu : rien.
- Faune (rien d'autre n'y apparaît) : Glowflies dans l'Overgrowth, Chasm Beast dans les Cliffs ; The pure dark : Angry
  Bones (PV × 4), Skeleton Archer, et après Plantera Skeleton Sniper / Commando (PV × 2), ou rarement des zombies avant
  Skeletron. Les drapeaux Hardmode / Moon Lord des pages d'ennemis ne s'appliquent pas ici (« accessed from the very
  beginning »). [choix] Rock Pools : aucun ennemi tant que le wiki n'en nomme pas ; « higher drop rates » des squelettes
  non appliqué (sans chiffre). Secretary : voir plus bas.
- La Chasm Beast compte comme créature rare (Lifeform Analyzer), comme l'image « RAREDETECTED » de la page.
- [technique] Non fait : les boîtes à musique (sans page).
- Éclairage (18/12, `VoidLighting.cs`) : un bloc qui arrête la lumière (`Main.tileBlockLight`) est éclairé sur sa face, puis
  la lumière s'arrête : derrière, noir complet. Night Owl n'éclaircit plus rien. Les glowmasks restent visibles (ce n'est
  pas de l'éclairage). Identique dans les deux modes ([validé] 18/12 : au plus près du Fandom).
  - [technique] Moyen : `Player.solidLightDecay = 0` à chaque mise à jour du joueur local (le moteur multiplie par cette
    valeur l'atténuation dans les blocs, appliquée quand la lumière quitte la case), remis à 1 en sortant ; Night Owl
    annulé par `ModifyLightingBrightness` (échelle 1 / 1,03, ou 0,97 dans l'ancien moteur soustractif).
  - [technique] Limites : en éclairage Retro ou Trippy (ancien moteur, qui ignore `solidLightDecay`), la lumière traverse
    les blocs comme en vanilla, seul Night Owl est annulé ; la lumière contourne encore les angles par l'air (pas de test
    de ligne de vue, trop coûteux à chaque image).
- [technique] Auto-test : la génération tourne dans la grille du serveur de test, vérifie que l'arrivée mène au Nest
  (cases libres, liquides compris), compte eau / sable / mousse / coffres et écrit un aperçu `tModLoader/void_preview.ppm`.

### Secretary (12/12, `Content/NPCs/Secretary/Secretary.cs`)

Ver de The Void : 5 000 000 PV partagés (toutes difficultés), défense 45, 20 % de réduction, immunisé à tout ; contact
1000 (tête, corps) et 100 (queue) ; 15 cuivre ; bannière (sprite du wiki) ; signalé comme créature rare.

- Vibrations : chaque coup de pioche sur un bloc de The Void (pas les murs), n'importe où, devient sa destination ; il y
  file puis s'y arrête. Il voit un joueur éclairé sans bloc entre eux et le poursuit (rugissement au début de la chasse).
- [choix] 24 segments ; repos presque immobile ; vitesse 16 vers une vibration, 13 en chasse ; vue jusqu'à 90 cases ;
  perdu de vue 3 s : il s'arrête. « Éclairé » : torche ou bâton lumineux en main, familier lumineux, ou (hors serveur)
  lumière vive sur le joueur. Ne disparaît pas tant qu'on est dans The Void.
- [choix] Apparition : 1,5 % des tentatives d'apparition dans The Void (5 % dans The pure dark, « highest spawn rate »),
  jamais dans le Nest, un seul à la fois.

### Caelus (12/12, `Content/Subworlds/Caelus/`)

Page Caelus (addon « Deimos, the Starborn Princess »), entrée par le Q.C.S.T.T.

- Même largeur que le monde principal, 90 % de sa hauteur (« the same width as the main world and is roughly 10%
  shorter ») ; [technique] taille recopiée en entrant, lue par SubworldLibrary avant la génération (4200 × 1080 à
  défaut). Un Caelus déjà créé garde sa taille. Plein jour. Générée une fois, jamais regénérée.
- [choix] Arrivée : île de nuages au centre, à 75 cases du bas (sous 7,5 % d'altitude : on y respire).
- Structures de la section Structures, à leurs altitudes (0 en bas, 1 en haut, tableau des Notes) : nuages sous 10 %
  (Cloud, cœur de Rain / Snow Cloud, Cloud Wall, parfois de l'eau ; Aerialite Ore après Hive Mind / Perforators) ;
  planétoïdes de Life Crystal (pierre couverte d'une mousse au hasard, Life Crystal dans une loge de Gold ou Platinum
  Brick et leur mur, amas d'une gemme 85 % du temps) et de minerai (terre et pierre, beaucoup de veines, minerais de la
  page selon l'avancement) jusqu'à 35 % ; météores (Meteorite, Hellstone, poche de lave, mur de pierre ; Bloodstone après
  Providence) et comètes (glace, Ice Wall, cœur d'eau, traîne ; Cryonic Ore une fois sur deux après Cryogen ; Lumenyl,
  Depth Cells ou Tenebris au centre après Calamitas Clone) de 12,5 à 90 % ; étoiles à 5 branches (croûte / remplissage :
  Meteorite / Compressed Mana, Stardust / Astral Ore en Hardmode, Brimstone Slag / Charred Ore après un boss mécanique,
  Abyss Gravel / Scoria Ore et eau après Golem, Astral Ore / Meld Blob après le Lunatic Cultist) et orbes (Hardmode : un
  seul matériau, Astral Ore, essences, Stardust ; Meld Blob et fragments lunaires après le Cultist ; Darksun Fragment,
  Endothermic Energy, Nightmare Fuel après le Devourer of Gods) au-dessus de 20 % ; planétoïdes de Luminite (Moon Lord :
  Cosmilite Slag, Meld Blob, Exodium, fragments lunaires) jusqu'à 45 %. Uniques : Aetherial Diamond au centre (losange
  creux d'Aetherium Brick, mur, shimmer) et Caelus Bio-center Space Station vers 65 %.
- [choix] Bornes basses non données : planétoïdes dès 10 %, Luminite dès 15 % ; tailles et poids ; une structure pour
  13 000 cases à la création (environ 330 dans un monde moyen), un quatorzième de plus à chaque entrée (au moins 10).
- [choix] Blocs de matériau (`CaelusMaterialTile`) : les matériaux qui ne se posent pas (Meld Blob, Bloodstone, essences,
  Stardust, Depth Cells, Lumenyl, Tenebris, Darksun Fragment, Endothermic Energy, Nightmare Fuel, Cosmilite Slag...) ont
  un bloc chacun, texture de la pierre teintée, qui donne le matériau.
- [choix] Station : 96 × 36 cases sur trois étages reliés par des trappes, placage, panneaux, chevrons, tuyaux, poutres,
  piliers, Endoplate sur le toit, portes de laboratoire, salle de lave fermée, mobilier de laboratoire et Reinforced
  Crates au hasard. Six Security Chests en six paliers (toujours, Hardmode, un boss mécanique, Moon Lord, Providence,
  Devourer of Gods) : un coffre encore verrouillé se referme dès qu'on l'ouvre (« This Security Chest unlocks after X. ») ;
  il se remplit en entrant dans Caelus une fois le palier atteint (contenus : `CaelusSecurity.Tiers`). Rendplate : sans
  page, absent.
- Martian Madness (21/12, `CaelusMartians.cs`), identique dans les deux modes ([choix, à valider]) : « Martian Madness
  events will occur in Caelus and the main world » = un seul événement partagé.
  - [choix] Son état (invasion de Terraria : taille, taille de départ ; vagues d'après la Starborn Moth : points, vague)
    est recopié dans Caelus en entrant et dans le monde en revenant : commencé dans l'un, il continue dans l'autre ; fini
    dans Caelus, il est fini dans le monde (seulement s'il a eu lieu dans Caelus pendant la visite, pour ne pas effacer en
    multijoueur un événement commencé ailleurs). Un événement resté dans le fichier de Caelus est retiré en entrant si le
    monde n'en a plus.
  - [choix] Dans Caelus, ses ennemis remplacent la faune partout (pas de front qui avance vers le point d'apparition :
    `invasionX` est gardé sur le point d'apparition, sans les messages « The Martians are coming »). Avant la Moth :
    ennemis de Terraria, poids Gray Grunt, Ray Gunner, Brain Scrambler 1 ; Martian Officer, Engineer, Gigazapper 0,6 ;
    Martian Drone 0,5 ; Scutlix Gunner 0,4 ; Martian Walker 0,3 ; Martian Saucer 0,05 une fois la moitié faite, un seul.
    Après la Moth : les 12 vagues (même pool que le monde). Taux d'apparition des invasions de Terraria (20, 10 ennemis
    au moins).
  - [choix] Martian Probe dans Caelus (poids 0,05, après Golem, sans invasion, une seule) : l'événement peut aussi y
    commencer.
  - [technique] Les vagues (points, vague) sont maintenant enregistrées avec le monde : aller dans une dimension recharge
    le monde principal, elles repartaient à zéro. Les drapeaux `Downed` des boss du mod (Starborn Moth, Empyreon...) et
    `downedMartians` sont recopiés dans les dimensions et en revenant, comme ceux de Calamity.
  - Test : `/wikicaelus martians` (solo) lance l'événement.
- Planétoïdes de Pitchblende (18/12, `Caelus.cs` `PitchblendePlanetoid`, `Content/Tiles/Caelus/CaelusOres.cs`) :
  - [choix] Le Vision of the Tyrant n'existe pas encore : le Boss Rush le remplace (comme pour l'Eschaton). Poids 0,25
    (« rarely », contre 0,7 à 2,5 pour les autres), altitude 80 à 97 % (« towards the top »), rayon 5 à 8 (« smaller »),
    croûte de 2 cases.
  - [choix, à valider] Pitchblende : citée par six pages, sans page à elle, donc Calamity++ seulement (règle du 03/12) ; page
    écrite pour le mod (`wiki/Main/Pitchblende.txt`). En Full Fandom, le planétoïde est tout en Primordial Ore. Pioche
    275 comme le Primordial Ore (« Heaven Piercer or World Breaker »), rareté 16, vente 50 pièces d'argent ; images du
    Fandom.
  - Primordial Ore (page) : pioche 275, rareté 16, vente 33 or 33 argent 33 cuivre. Miné, il donne un minerai au hasard du
    tableau de la page (38 noms, ceux qui n'existent pas dans le mod sont ignorés) ; avec la Braxaxe, il se donne
    lui-même. [choix] Un minerai par bloc ; icône et bloc animés (une image sur quatre des GIF du wiki : 10 et 11 images).
    [technique] Le joueur qui mine = le joueur le plus proche du bloc qui tient la Braxaxe.
  - Primordial Rainbow Slime (« can rarely spawn around Pitchblende planetoids ») : [choix] poids 0,1 quand le point
    d'apparition est à moins de 30 cases d'un bloc de Pitchblende ou de Primordial Ore, un seul à la fois.
    Son butin du wiki en Primordial Ore (« killed with any weapon crafted with Miracle Matter », 20-52, Expert 40-104) :
    fait le 21/12 (`Content/Tiles/Caelus/PrimordialSlimeLoot.cs`). [technique] L'arme est celle du dernier coup (l'objet
    pour un coup de mêlée, l'objet tenu par le propriétaire pour un projectile) ; « faite de Miracle Matter » = résultat
    d'une recette qui en demande. En multijoueur, le coup n'est connu que du client qui frappe : le butin peut manquer.
- Housing (18/12, `CaelusHousing.cs`), identique dans les deux modes ([choix, to be validated]) :
  - « light sources ... will only work in breathable housing » : hors de l'air respirable, ces lumières posées n'éclairent
    plus (la flamme reste dessinée). [choix] Air respirable = sous 7,5 % d'altitude (comme le souffle) ou dans une pièce
    fermée et murée (même test que le souffle et que le point de réapparition vanilla : `WorldGen.StartRoomCheck`).
  - [choix] Lumières concernées : torches vanilla qui s'éteignent dans l'eau (toutes sauf Cursed, Ichor et Ultrabright
    Torch, lu dans `TileObjectData.WaterDeath`), toutes les lampes, lanternes suspendues et bougies (Platinum Candle
    comprise) ; pas les Water / Peace / Shadow Candles, lustres, candélabres ni les lumières des mods. Une torche tenue
    éclaire toujours.
  - « The player can sleep and set their spawn in the subworld » : rien à faire, le vanilla le permet déjà dans Caelus
    (point de réapparition seulement dans une pièce fermée, comme partout). [technique] Le point est rangé sous le nom
    « Caelus » et l'identifiant du monde, propres au fichier de Caelus : en entrant avec le Q.C.S.T.T. ou en mourant dans
    Caelus, le joueur apparaît sur son lit plutôt que sur l'île d'arrivée.
  - [technique] L'éclairage des blocs tourne sur plusieurs threads ; le test des pièces écrit dans les champs statiques de
    `WorldGen` : il est fait sur le thread principal toutes les 30 images autour de l'écran (marge de 40 cases), un test
    par objet, et le hook de lumière ne lit qu'un ensemble remplacé d'un bloc.
- Soleil et Depth Hair Dye (18/12, `CaelusAmbience.cs`), selon l'altitude du joueur local, identiques dans les deux modes
  ([validé] 18/12) :
  - [choix] le soleil vanilla se fond linéairement dans « Caelus Sun » (blanc) de 0 à 7,5 % ; tout blanc au-dessus. Pendant
    une éclipse, soleil d'éclipse vanilla. [technique] Hook `On_Main.DrawSunAndMoon` appelé deux fois (soleil vanilla,
    puis texture remplacée), l'opacité passe par `tempMushroomInfluence`.
  - [validé] 18/12, Depth Hair Dye : au-dessus de 7,5 %, cheveux noirs (RVB 25, 25, 25, pour garder un peu de relief), toujours
    soumis à la lumière ; en dessous, couleurs vanilla selon la profondeur. [technique] Hook `On_Player.GetHairColor`
    (couvre le dessin du joueur, la carte et les icônes).
  Luminous Altar, Olistene et La Ruga au sommet : faits le 14/12 (sections plus bas).
- Gravité du haut de la couche de l'espace (facteur 0,25) ; objets lâchés sans gravité (« items ... will stay in place »).
  [technique] Les liquides et les blocs qui tombent ne sont pas figés.
- Toucher le bas du monde (60 dernières lignes) ou un Magic Mirror : retour au monde principal.
- Faune (rien d'autre n'y apparaît, [choix] poids relatifs) : Cosmic Elemental, Harpy, Meteor Head, Wulfrum Pylon (Wulfrum
  Amplifier) ; Aero Slime (Hive Mind / Perforators) ; Astral Probe, Astral Slime, Aether Valkyrie, Shockstorm Shuttle,
  Sunskater, Wyvern (Hardmode) ; Asura, les cinq Primordial Spawns, Side Mollusk (Moon Lord) ; Exo Obelisk (Exo Mechs).
  Altitudes du tableau : Harpy, Wyvern, Sunskater, Aether Valkyrie sous 7,5 %, Aero Slime sous 10 %, Wulfrum Pylon et
  Side Mollusk sous 45 %, Cosmic Elemental, Astral Probe, Astral Slime, Asura, Shockstorm Shuttle, Exo Obelisk sous 90 %,
  Primordial Spawns au-dessus de 80 %, Primordial Rainbow Slime près des planétoïdes de Pitchblende. Pas encore en jeu :
  Wulfrum Scouter, Rust Slime, Exo Scouter, Cosmilite Slime (addon).
- Vol illimité (ailes et bottes rechargées en permanence). Distorted, Effigy of Decay, Frozen Lungs, Gravity Normalizer
  ne s'appliquent plus (joueur et ennemis) ; l'effet des Gills est retiré.
- Souffle : au-dessus de 7,5 % d'altitude on le perd comme sous l'eau, malgré les Gills. [choix] Une bulle toutes les
  7 images + les images du tableau « Breath loss rate » (tout le tableau depuis le 21/12, `CaelusPlayer.BreathBonus`,
  seconde valeur en Death) ; à zéro, -2 PV par perte (noyade). [choix] Les bonus s'additionnent, sauf : tenue de plongée
  (la meilleure : Abyssal Diving Suit 39, Arctic/Abyssal Diving Gear 20, les autres 10), armure (la meilleure seulement :
  l'Auric Tesla allume aussi les drapeaux God Slayer, Silva, Bloodflare et Tarragon ; Reaver = l'un de ses trois bonus
  d'ensemble) et parchemins (Alien Carbon Fiber Fabric 30, sinon tout parchemin à effet Abzu 14). Dans une
  pièce fermée et murée (test du logement des PNJ : 60 à 750 cases, refait toutes les 30 images), on le reprend.
- [choix] Pêche : une prise sur trois est une Enchanted Starfish ; après le Moon Lord, une sur six un Side Gar.
- [technique] Soleil propre à Caelus (image « Caelus Sun », `Assets/Caelus/CaelusSun.png`) : fait le 18/12 (plus haut).

### Q.C.S.T.T. et ses pièces (12/12, `Content/Subworlds/Caelus/CaelusRules.cs`)

- Q.C.S.T.T. : utilisé, il ouvre Caelus ; utilisé dans une dimension du mod, il ramène au monde principal. Recette du
  wiki (Iron Anvil). Sans valeur (« cannot be sold »), rareté Expert (-12). [choix] Pas encore posable ni améliorable
  (plans « Blueprints » et interface non faits) ; ne pas pouvoir le jeter ni le décrafter n'est pas fait.
- [choix] **Source des pièces** (le wiki n'en donne aucune : page Bygone Chassis vide, les cinq pièces redirigent vers
  le Q.C.S.T.T., la Mana Screen Unit aussi) : les ennemis Wulfrum de Calamity (Drone, Gyrator, Hovercraft, Rover,
  Amplifier) lâchent une des sept pièces au hasard une fois sur trois. Matériaux, pile de 9999, rareté bleue, 20 argent.
  À valider.
- [technique] Les pages « Q.C.S.T.T. Blueprint (...) » et « Mana Blueprint » redirigent vers le Q.C.S.T.T. : leurs
  recettes devenaient des recettes du Q.C.S.T.T. `tools/glossary.json` → `noRedirect` : `gen_recipes.py` ne suit pas
  leur redirection.

### The Exosphere (12/12, `Content/Subworlds/Exosphere/TheExosphere.cs`)

- Entrée : une Auric Bar jetée au milieu d'un cadre de Rusted Pipes de 4 × 5 cases (intérieur libre de 2 × 3), avec une
  Flint dans l'inventaire : la barre est consommée, le joueur entre. Jamais sauvegardée (« will go back to its default
  state »).
- [choix] 1400 × 520 cases ; 8 rangées d'Exo Platforms de 1000 cases, toutes les 28 lignes ; ancres d'Aeroplate (3 × 3)
  aux bouts de chaque rangée (« From terrain : Aeroplate ») ; petite veine de Scoria Ore en bas à gauche (fantag
  Polyphemalus ; La Ruga n'y est pas posée : d'après la page Mechanical Horde, il vient après l'événement).
- Orage éternel : pluie et nuages permanents. Liquides : Electrified (celui de Terraria) même immunisé.
- Draedon (le PNJ de Calamity, son dialogue et son choix d'Exo Mech) apparaît 3 s après l'entrée, une fois par visite.
  La victoire sur les Exo Mechs est renvoyée au monde principal en sortant.
- Tous les joueurs morts : retour au monde principal. [choix] Le Magic Mirror et le Q.C.S.T.T. font aussi sortir.
- PNJ : seuls Draedon, les Exo Mechs (tout `CalamityMod.NPCs.ExoMechs`), Asura et les ennemis Exo de la page restent ;
  les autres disparaissent aussitôt. [choix] Apparitions : Asura dès le début (poids 0,3), les ennemis Exo (Blockhound,
  Exo Landmaster, Exo Sentry, Exo Sphere, Exo Armada, Exo Obelisk, Exo Cube, Exo Mine, Exoquartz) après les Exo Mechs ;
  rien pendant un combat de boss. Mechanical Horde, Wulfrum Megamechwyrm, Abyssphere (addon) : pas faits.
- [technique] La musique de la page (morceau de la Calamity Music) n'est pas jouée.

### Plagued Jungle et Tarragon Remains (12/12, `Content/Biomes/JunglePatchBiomes.cs`)

- [choix] Les deux biomes existent dans les deux modes (contenu nouveau, sans équivalent dans Calamity).
- Taches posées une seule fois dans le monde principal quand le boss est vaincu (Golem / Providence), aussi au chargement
  d'un monde où il l'est déjà, avec un message (celui de la page pour les Tarragon Remains, [choix] « The jungle festers
  with a mechanical plague... » pour la Plagued Jungle). `/wikipatch plagued|tarragon` les pose pour tester.
- [choix] Plagued Jungle : 8 taches (grand monde ; 4 au moins), rayon 28 à 45, de 120 lignes au-dessus de la surface au
  début des cavernes +150 ; la boue devient Plagued Mud, l'herbe Plagued Grass, plantes et lianes retirées. 150 blocs à
  l'écran (et être dans la Jungle) pour y être. Ennemis de la peste (Plague Charger, Plagueshell, Melter, Viruling,
  Pestilent Slime, Plaguebringer, Plague Emperor) × 4 dans le biome. Death Mode : l'eau donne Plague (2 s, renouvelé).
  Pas de Plagued Firefly (sans page). Plaguebringer Goliath : appelé comme dans Calamity (pas limité au biome).
- [choix] Tarragon Remains : 4 taches (grand monde ; 2 au moins), rayon 18 à 30, dans les cavernes de la Jungle ; boue,
  herbe et pierre deviennent du Tarraground, avec des veines de Tarragon Ore (Uelibloom). 100 blocs à l'écran (Jungle,
  couche des cavernes). Bloom Slime × 4 (poids minimum 0,4). Pêche : une prise sur quatre est un Rear Gar. Pas encore :
  Tarragon Trapper, Tarragon Eater, Tarragon Hopper (sans page), Fossilized Acorn, Tarragrass, Tarrablossom, Tarravine,
  Tarragon Carp.
- (21/12) Tarragon Remains « completely silent, spare for some ambient insect noises » : pas de musique dans le biome
  (musique 0 ; les boss et événements, de priorité plus haute, gardent la leur). [choix] Pas de bruits d'insectes ajoutés
  (seuls ceux du jeu) ; pas de Music Box (« reflected in its Music Box » : ni page ni sprite).

### Evil Island (12/12, `Content/Biomes/EvilIsland.cs`)

- Île du ciel de l'évil non choisi, à la création du monde, seulement si l'évil a été choisi (pas aléatoire) : Crimson à
  droite si Corruption choisie, Corruption à gauche si Crimson. Sandstone et Hardened Sand de l'évil, minerai (Crimtane /
  Demonite), nuages au bord et dessous ; maison de briques (Crimtane / Ebonstone) avec murs de verre, porte, table et
  chaise (Shadewood / Ebonwood), coffre verrouillé (Crimson / Corruption Chest) avec Vampire Knives / Scourge of the
  Corruptor.
- [choix] Dans les deux modes ; mondes existants : pas d'île (on ne sait plus si l'évil était aléatoire ;
  `/wikiisland` en pose une pour tester). Île de 56 × 18 cases, 6 veines de minerai, maison de 13 × 8, entre 110 cases
  sous le haut du monde et 45 % de la surface.

### Bloody Corn Maze (12/12, `Content/Biomes/BloodyCornMaze.cs`)

- Posé une fois dans le monde principal après Golem (aussi au chargement d'un monde où il l'est), avec la phrase de la
  page. `/wikicornmaze` le pose pour tester. [choix] Dans les deux modes.
- [choix] Emplacement : tiers extérieur du côté de la Jungle (côté opposé au Dungeon), à 380 cases du bord ; largeur =
  largeur du monde / 14 (260 à 600). Zone refusée si elle a plus de 15 murs de maison ou un coffre, un lit ou un panneau
  au-dessus du sol (constructions du joueur) ; 40 essais, sinon pas de biome.
- [choix] Sol : plus rien au-dessus (arbres, plantes, murs), herbe de la Crimson, terre sur 5 cases, pierre/boue/sable
  → Crimstone sur 30 cases (le biome compte donc aussi comme Crimson). Blood Corn sur 60 % des cases d'herbe.
- Blood Corn (`Plants.txt`) : tige 1 × 3 (sprite du wiki), cassée par toute attaque ; [choix] Carnal Corn 1 fois sur 5 ;
  repousse sur l'herbe de la Crimson du biome (1 chance sur 30 par mise à jour aléatoire).
- [choix] Silos : largeur / 90 (au moins 2), 10 × 24, briques de fer, toit de briques de plomb, foin, plateforme de
  Shadewood, chaînes, table et chaise de chair, un coffre de Shadewood (barres de fer ou de plomb 5-12, Healing Potion
  2-5, Hay 20-50, 1-3 or, Carnal Corn 2-5). Granges : 0 à 2, 18 × 9, Flesh Block, mur de chair, sol de Stone Slab, lit,
  table, bougie et chaise de chair, un coffre une fois sur deux. Pas de Flesh Prison (n'existe pas dans Terraria).
- [choix] Grand silo au bout extérieur : 14 × 70, murs doubles, plateformes en quinconce toutes les 7 lignes, chaîne au
  milieu, porte au ras du sol côté biome ; un puits de 4 cases (chaîne) descend jusqu'au Judgement Hall, à 70 cases sous le
  sol (au moins 40 sous la surface) : salle de 70 × 22 en chair, sol de Stone Slab, 4 coffres (Fleshy Geode, 2-4 Rage /
  Wrath / Lifeforce Potion, 4-8 Greater Healing Potion, 5-12 or, 5-10 Carnal Corn), tables et bougies de chair.
- Entrée interdite : l'intérieur du grand silo, du puits et du Hall est protégé ; un joueur qui y est sans être passé
  par la porte rougit puis, [choix] au bout de 3 s, explose en sang (« X exploded into blood. »). Ressortir efface
  le passage par la porte.
- [choix] Ravager désactivé : décor indestructible qui dessine le corps du Ravager de Calamity, assombri ; pas de combat.
- Ennemis : la liste d'apparition est vidée dans le biome (surface) ; [choix] Province Pilferer (poids 0,25) et
  Perforator Cyst (0,15, un seul à la fois). Musique : celle de la Crimson.

### Wiki : dimensions et biomes (12/12)

- Pages mises à jour pour décrire le mod (les deux modes) : notes ajoutées à The Exosphere (arrivée de Draedon, boss
  comptés dans le monde principal, sorties, apparitions), Caelus (arrivée, Security Chests, blocs de matériau), Q.C.S.T.T.
  (usage, pièces lâchées par les ennemis Wulfrum), Cave Entrance, Plagued Jungle, Tarragon Remains, Bloody Corn Maze,
  Evil Island (mondes créés avec le mod seulement), Plants (Blood Corn : 1 chance sur 5).
- Ce que le mod ne fait pas encore est entouré de `{{Todo}}` (lumière de The Void, La Ruga dans The Exosphere,
  planétoïdes de Pitchblende, logement et lumières, soleil, Depth Hair Dye, Martian Madness, objets du souffle dans
  Caelus, plans et améliorations du Q.C.S.T.T., blocs de la Plagued Jungle, caisses et silence des Tarragon Remains) ; les
  classes ont le `TODO` correspondant (bandeau « partly done »).
- Bygone Chassis : la page du Fandom ne disait rien (« Idk what to put here... ») ; remplacée par sa description, la
  phrase d'origine gardée en Trivia.
- Surcharges de statut retirées (`tools/miraheze/status_overrides.json`) : The Void (« todo ») et Plagued Jungle
  (« game ») sont maintenant faites par le mod.
- Nouvelle page **Other content** (`tools/gen_other_content_page.py`), reliée depuis l'accueil : les pages de contenu
  qu'aucun lien ne relie à l'accueil, rangées par type d'infobox (sous-pages, homonymies et pages d'utilisateurs exclues).
  Pas de bandeau.
- **[validé 13/12, demande de l'utilisateur]** Nouvelle page **Unfinished content** (`tools/gen_unfinished_page.py`),
  reliée depuis l'accueil, sans bandeau : tout ce que le wiki décrit et que le mod ne fait pas, ou que le wiki laisse
  inachevé, pour préparer ce qui demandera de la réflexion. Sections : boss (Future bosses ; tous les boss de l'Ultimate
  et de la Super Ultimate Final Challenge Rush avec leur état ; autres boss à faire), biomes et lieux (pages à faire ou
  en partie faites de la navbox Biomes et de l'accueil ; lieux du champ environment/biome sans page, ex. The Melt de The
  Cauldron), événements, ennemis et objets (pages à faire ; noms cités sans page, avec un sprite dans `fandom_sprites/`
  ou seulement un nom, objets groupés par la page qui les cite), travail en cours (pages `{{stub}}`, parchemins « WIP »,
  valeurs WIP/TBA), pages en partie faites (`{{Todo}}` ou TODO dans la classe), autres pages à faire. État = celui du
  bandeau en ligne. **[choix]** Repérage des noms cités : ennemi si nommé dans une infobox de PNJ d'une autre page,
  dans une liste d'ennemis (Enemies, Master Template Items/*NPCs), dans le paramètre `monsters=` d'un biome, une section
  « Enemies/Creatures » ou une phrase « spawns/summons {{item|...}} » ; objet sinon ({{item}} ou ligne de butin).
  Écartés : noms de Terraria, messages de statut, sons, noms internes (BrimstoneBarrage), morceaux et icônes d'un PNJ
  qui a sa page. Les pages Other content et Unfinished content sont ignorées du parcours d'Other content.

### Plagued Jungle et Tarragon Remains : compléments (14/12)

- Plagued Jungle : dans les taches, Stone → Plagued Stone, pierres moussues → Overgrown Plagued Stone, Clay → Plagued Clay,
  Sand → Plagued Sand, Silt → Plagued Silt, minerais (tous, Chlorophyte compris) → Sporezol (pages des blocs). Sporezol :
  incassable et insensible aux explosifs (« impossible to break »). Pas de Plagued Hive (sans page) : les ruches restent.
  **[technique]** La page Sporezol commençait par « '''Plagued Stone''' is an unobtainable... » (copié de la page voisine) :
  corrigé en « Sporezol » dans `wiki/`.
- Tarragon Remains : toute caisse pêchée dans le biome devient une Bramble Crate (`JungleFishingCrateHard`), avant le
  tirage du Rear Gar.

### Mechanical Horde (`Common/Events/MechanicalHorde.cs`, 14/12)

- Lancée par le Draedon's Remote utilisé de jour dans The Exosphere (page du Remote et page de l'événement) ; de jour
  ailleurs : message « Your signal cannot reach Draedon from here » ; plus utilisable dans The Exosphere une fois finie.
- Vagues et boss de défi du tableau de la page (Inventors, Wulfrum Excavator x1,5 PV, Twins, Destroyer, Skeletron Prime
  x1,5 PV, The Derellect, Astrum Aureus, Plaguebringer Goliath, puis Mechdusa avec `NPC.SpawnMechQueen` de Terraria).
  Répliques de Draedon de la page (sans « I see you have already defeated this once... », Mechdusa n'étant pas suivie, ni
  « Now, please take this », le schéma n'étant pas fait).
- **[choix]** 10 + 5 × vague ennemis à tuer par vague (15 à 55), et le boss de défi ; le boss arrive 3 s après les
  répliques. Ennemis x3 PV, x2 dégâts (tirs compris), 12 au plus, posés à 700-1100 px du joueur, en hauteur. La
  dimension passe à la nuit pendant l'événement (les boss mécaniques partent de jour). Les boss de défi gardent leur butin
  (« No enemies ... drop loot other than coins » appliqué aux ennemis des vagues seulement). Barre de progression : celle
  des invasions de Terraria (icône de la Martian Madness).
- **[choix]** Fini : drapeau du monde, copié entre le monde et The Exosphere (`SubworldProgress`). La Ruga apparaît alors
  une fois par visite sur la veine de Scoria (« with La Ruga on top of it »).
- La Ruga qui mange le minerai (21/12, `TheExosphere.cs`, « eating some of the ore ») : [choix] tant qu'il est passif, un
  bloc de Scoria Ore à moins de 8 cases toutes les 10 s, 10 au plus par visite (la dimension n'est jamais sauvegardée :
  la veine est entière à la visite suivante). Deux modes.
- TODO : Encrypted Schematic (Exosphere) et Auric Quantum Cooling Cell, Draedon présent à la fin (décision de mode :
  le Codebreaker en dépend, voir « Décisions en attente » de `docs/TESTS.md`).

### Dragon's Aerie (`Content/Subworlds/DragonsAerie/`, 14/12)

- Dimension de la page (addon Calamity: Community Remix sur le Fandom) : îles flottantes, grotte d'arrivée sur une île
  à part reliée par un grand pont en ruine, île principale (forêt calme, flore jaune, Auric Ore et Auric Dirt, petites
  ruines), arène de ruines géantes avec Creative Shock ; Auric Slime et quelques bestioles seulement.
- **[choix]** 2000 × 800 cases, sauvegardée ; îles à la même hauteur ; les deux premières grandes îles de la page n'en
  font qu'une (forêt à l'ouest, ruines à l'est) ; le pont a des trous d'une ou deux cases et monte de la grotte au sol de
  l'île ; pierres d'or flottantes vers l'arène (on peut y aller sans ailes) ; ruines en Gold Brick ; Grave of Light =
  croix d'or au bout de l'arène ; herbe de Terraria sur l'Auric Dirt, arbres, tournesols. Apparitions : Auric Slime
  0,5, Bird et Butterfly 0,15, Gold Butterfly 0,01, taux ÷3, 4 au plus.
- **[choix]** « the gateway, which opens up after defeating Yharon » : portail 4 × 6 posé une fois au milieu de la Jungle
  en surface quand Yharon est vaincu (aussi sur un ancien monde), avec le message « The pathway to the Dragon's Aerie has
  opened... » ; clic droit pour entrer ; le portail de la grotte ramène devant lui ; Magic Mirror aussi. Objet « Dragon's
  Aerie Gateway » (sans recette, pour les tests et l'icône du curseur). Sprite provisoire (`tools/gen_aerie_assets.py`).
- TODO : Godseeker, Yharim et l'île fermée pendant son combat, musique « Where it started », lore des ruines.

### Abyssal Flames et Rusty Medallion : sources (14/12)

- **[choix, à valider]** Abyssal Flames infligé au joueur par les tirs de Supreme Calamitas et de sa suite (infobox des
  pages Supreme Calamitas, Sepulcher, Soul Seeker) : Brimstone Dart (BrimstoneBarrage) et Hellblast 3 s, Fireblast et
  Gigablast 4 s, Brimstone Monster 15 s ; dans les deux modes, en plus des debuffs de Calamity (Vulnerability Hex,
  Brimstone Flames). Brimstone Flame Skull : n'existe plus dans Calamity.
- **[choix]** Rusty Medallion (« can be found in Rusty Chests ») : Calamity l'a remplacé par le Scion's Curio dans le
  coffre rouillé des eaux profondes de la Sulphurous Sea ; une passe de génération le remet dans ce coffre (première case
  libre), dans les deux modes ; mondes déjà créés : rien.

### Sanctuaires du Hallow et de l'Astral (`Content/Biomes/HardmodeShrines.cs`, 14/12)

- Page Shrine : générés au passage en Hardmode, dans les cavernes ; Hallow : Crystal Block, Crystal Chest, Hallow Effigy ;
  Astral : Celestial Remains, Monolith Chest, Astral Effigy.
- **[choix]** Salle de 15 × 9 (coquille du matériau, mur de fond : Pearlstone Brick / Celestial Remains Wall), coffre au
  milieu du sol ; posés 10 s après le passage en Hardmode (aussi sur un monde déjà en Hardmode) ; de préférence dans le
  Hallow souterrain / l'Astral Infection, enfouis (40 % de blocs autour), loin du donjon, du temple, du Sunken Sea, des
  liquides et des autres coffres. Contenu : l'effigie ; Hallowed Key et Crystal Shards (Hallow), Stardust (Astral) ;
  torches du biome ; 8-10 or ; 5-8 Greater Healing Potions ; 3-5 Lifeforce, Endurance ou Rage Potions.

### Sanguine Shimmer : pièces (`Common/Shimmer/SanguineShimmer.cs`, 14/12)

- Tableau de la page : PV max permanents achetés en jetant des pièces, par paliers (5 or l'unité jusqu'à 20, 50 or
  jusqu'à 40, 1 platine jusqu'à 60, 15 platine jusqu'à 80, 75 platine jusqu'à 100, 1 Cosmilite Coin jusqu'à 200, 50
  Cosmilite Coins jusqu'à 350, 1 Klepticoin jusqu'à 500), puis plus rien.
- **[choix]** Chaque palier a sa monnaie (pièces de Terraria jusqu'à 100, Cosmilite Coins de 100 à 350, Klepticoins de
  350 à 500) ; le reste de la pile est rendu (en pièces de Terraria pour celles-ci) ; une pile qui ne paie rien reste
  telle quelle (le Shimmer de Terraria fait son effet habituel) ; PV donnés au lanceur (sinon au joueur le plus proche),
  sauvegardés avec le personnage, « +N max HP » au-dessus de lui. Les deux modes. Entités : la page n'en donne aucune
  transformation (TODO).

### Taming de The Devourer of Gods : « providence » l'enrage (14/12)

- **[choix]** Calamity n'a pas d'enragement à déclencher : écrire « providence » dans le chat (5 points de Taming) enrage
  le ver 10 s (relancé par chaque nouveau « providence ») : tête 35 % plus rapide, contact +25 %, teinte rouge. Les deux
  modes, tentative de Taming ou non (`Common/Taming/TamingHooks.cs`, DevourerEnrage).

### Aetherial Guardian, Olistene (`Content/NPCs/Olistene/`, 14/12)

- Boss de la page (addon Deimos sur le Fandom) : Rotting Eyeball dans le Luminous Altar, posé au sommet de l'Aetherial
  Diamond au centre de Caelus (palier de 5 briques). Valeurs et phases de la page : 30 000 / 50 000 / 60 000 PV, défense
  15, 15 % de RD, contact Vaporfied 2 s et Holy Flames 0,5 s ; phases à 80 / 60 / 40 / 15 % (85 / 70 / 55 / 30 % en
  Revengeance) ; vol 3 s (1,5 s en Rev.) ; mines (3 Light Bolts après 3 / 2 s) ; Incandescent Light Spear (4 / 6 lances
  chercheuses après 1,5 s) ; Lightning Orb (3 éclairs ; Rev. : deux orbes de 2) ; 3 / 4 Light Spheres ; Light Portal
  (elle n'attaque plus) ; phase 5 : coups d'épée moyenne portée et deux salves de 3 Light Spears ; à 1 % : planétoïde qui
  fonce, fin au premier bloc. Expert : salves de Light Spears pendant le vol (1 / 0,75 / 0,5 s), portail qui éclate en 6
  / 8 / 14 Light Bolts, +15 % de vitesse (+30 % en Rev.) ; Rev. : le portail tire 5 Light Bolts toutes les 2,5 s (2 s en
  Death). Butin : WikiLoot (infobox). L'autel ne se casse qu'après sa mort (pioche 100), jamais aux explosifs.
- **[choix]** Vitesses, cadences et portées ; sbires du portail (100 PV) : Light Pod (IA du Demon Eye), Light Floater (à
  distance, lance toutes les 2 s), Light Cluster (boule qui fonce, sans corps : la page dit « Worm AI ») ; 6 sbires au
  plus ; sprites provisoires sauf Olistene, sa tête de carte et l'autel (`tools/gen_olistene_assets.py`) ; phase de
  désespoir dessinée avec la météorite de Terraria ; la vie s'arrête à 1 % (CheckDead) ; musique Boss 3.
- **[choix, à valider]** Taming (absente de la page) : 45 s cumulées dans une pièce fermée (logement valide) de Caelus
  pendant le combat, sans la blesser.
- Bloody Vein dans l'autel (21/12) : « will instead summon as many Barocraws as can be spawned ». [choix] Quand le joueur
  a les deux objets, celui qu'il tient décide (sinon le Rotting Eyeball) ; les Barocraws (ennemi généré `WikiEnemy`)
  remplissent tous les emplacements de PNJ libres sauf 20, autour du joueur (cercle de 600 × 360 px). Deux modes.
- TODO : Radiant Paladin (PNJ sans page), trophée, objet de lore.

### Noms secrets (`Common/Systems/SecretPlayerNames.cs`, 14/12)

- Page Secret player names, les deux modes : « Jungle Jyrant Jharim » / « Jharim » (traînée d'Auric Ore, coffres remplis
  d'Auric Bars, Auric Tesla armor en apparence, impossible à retirer), « YuH » (Aero Slime : vol infini, peu de PV,
  accessoires de mouvement sans effet), « Dron » (PV ÷ 2, très rapide, lueur de 10 cases, arme de Miracle Matter qui
  gagne en puissance avec les boss).
- **[choix]** Jharim : une case d'Auric Ore sous les pieds si elle est vide, pas dans les dimensions ; casque de mage ;
  coffres remplis à l'ouverture ; un vêtement d'apparence remplacé revient dans l'inventaire. YuH : PV max 100, vol en
  maintenant le saut (vitesse de montée 7), doubles sauts, dash et Rocket Boots bloqués, pas de dégâts de chute ; sprite
  de l'Aero Slime à la place du joueur. Dron : vitesse et saut x2 ; arme donnée une fois par personnage (au hasard parmi
  9 armes de Miracle Matter de Calamity), dégâts de 10 % à 100 % selon la part de 20 boss principaux vaincus.
- **En attente de l'utilisateur** : « Crab secret » (mort définitive du personnage), « Fanny » (une IA joue à la place du
  joueur), « Xeroc » (le jeu se ferme, le personnage est supprimé, le fond d'écran de Windows change) : pas faits ; corps
  sans torse de Dron : pas fait.

### Escape Rope et La Ruga dans Caelus (14/12)

- Escape Rope (citée par la page The Void, sans page) : page écrite et objet en Calamity++ seulement (règle du 03/12).
  **[choix]** Consommée (piles de 30), seulement dans The Void, ramène devant sa Cave Entrance (point d'arrivée) ;
  recette 30 Rope + 1 Recall Potion à l'établi (`Recipes_Work Bench_register`, `{{mode||Escape Rope}}`) ; image du Rope
  Coil de Terraria teintée.
- La Ruga dans le haut de Caelus (au-dessus de 90 %) une fois la Mechanical Horde finie et une La Ruga vaincue (page
  Caelus). **[choix]** Poids 0,03 ; « vaincue au moins une fois » copié entre le monde et les dimensions.

### Anciennes armes et munitions du wiki (`Common/Legacy/FullFandomOldShots.cs`, 23/12)

Full Fandom seulement ; Calamity++ garde l'objet de Calamity (note ajoutée sur les 12 pages). Projectiles : `Content/Legacy/Projectiles/LegacyShots1223.cs`,
adaptés de 2.0.1.005. Infobulles tirées des pages (`PAGES` de `tools/gen_tooltips.py`).

- Acid Round : formule de la page, `défense × 0,05 × (dégâts / 50) × (temps d'usage / 20)`, ajoutée au coup à la place des 10 % de défense ignorée.
  **[choix]** Défense actuelle de l'ennemi, dégâts du projectile, temps d'usage de l'arme tenue ; le Plague (3 s) touche aussi les ennemis à 3 cases (« explodes into acid »).
- Verium Bullet : redevient une balle (flèche dans Calamity). Revient sur l'ennemi touché après 10 images, à 300 px au plus, moitié des dégâts.
- Napalm Arrow : trois flammes à 30 % des dégâts, On Fire! 3 à 6 s. **[technique]** `LegacyNapalmFlame` hérite de `TotalityFire`.
- Terra Disk : 3 disques à la fois (les attaques furtives ne comptent pas), 6 petits disques à 25 % des dégâts quand un ennemi est à moins de 300 px.
  Furtif : 90 % des dégâts, 75 % de la vitesse, revient après 5 coups ou 90 images, petits disques en orbite à 80 px.
- Terra Ray : 1 à 3 éclats par coup selon la distance (60 % des dégâts), un coup sur trois images au plus.
- Tome of Fates : une chance sur 7 de tentacule de brimstone (150 % des dégâts, Brimstone Flames 3 s).
- Old Lord Oathsword : épée maniée ; un critique cause une explosion égale aux dégâts de base de l'arme, sur la cible seulement, sans critique.
  **[choix]** On Fire! 10 s (texte de la page) et non 4 s (fiche) : la fiche est corrigée.
- Minigun : tire directement les balles, 80 % de munitions économisées. **[technique]** Munitions retirées à la main : Calamity n'en consomme que si son arme tenue existe.
- Metal Monstrosity : une attaque furtive lance un éclat toutes les 10 images et ne se plante plus dans l'ennemi.
- Caustic Edge : Venom 4 s en plus de Poisoned. **[choix]** Même durée que Poisoned.
- Bouncing Eyeball : chance de critique doublée pendant une Blood Moon (au lieu du recul triplé), traverse 3 ennemis, 8 rebonds ; furtif 7 s.
- Illustrious Knives : God Slayer Inferno 10 s. **[choix]** 10 points de mana par couteau (« a significant amount » ; 3 pour les Moonstone Knives).
- Huit autres objets font déjà ce que dit leur page : infobulle du wiki seulement (Onyxia, Azathoth, Eye of the Storm, Elemental Axe, Godspawn Helix
  Staff, Terra Lance, Rare Elemental in a Bottle, Staff of the Mechworm). Oracle Headphones : invocation ajoutée le 23/12, plus bas.
- The Hive (51 types de roquettes sur la page) : gardé pour un lot à part.

### The Hive : 52 roquettes (`Common/Legacy/FullFandomHive.cs`, `Content/Projectiles/Hive/`, 23/12)

Full Fandom seulement ; Calamity++ garde le lanceur à charge de Calamity. Chaque tir choisit au hasard une ligne du tableau « Rocket Types » de la page.
Données : `HiveRockets.cs` ; images des roquettes : `fandom_sprites/`, réunies dans `HiveRocket.png` (13 × 4 cases de 28 × 46, ordre de la page).

- **[choix]** Vitesses (la page ne donne que des mots), en multiple des 13 de l'arme : nulle 0, très lente 0,35, lente 0,6, moyenne 1, rapide 1,5, très rapide 2,
  « incredibly high » 3. Débuffs 3 s (fiche), nuages 3 s, pollen 5 s, explosion de 120 px (Blight RPG 40, Hive Nuke et Goliath Mortar 200).
- **[choix]** Silver Rocket dans un monde à argent, Goliath Missile dans un monde à tungstène ; avant le Hardmode, seulement pendant une Blood Moon. Hive Mortar
  jamais tirée (« unused »). Golgotha : description vide sur la page, simple roquette sans nuage.
- **[choix]** Plague Warhead : « permanently locks » = jusqu'à ce que le joueur quitte le monde, rien n'est enregistré sur l'arme. À trancher.
- **[choix]** Disease Bomb : détruit les blocs à 3 cases, comme une Rocket II. Hive Grenade (Corruption) et Pestilent Warhead (Hallow, puis Crimson) : 3 cases aussi.
- **[choix]** Blight Nuke : trois lapins au plus par nuage, sans butin. La page décrit une fuite de mémoire et des sauvegardes corrompues : jamais reproduit, la page le dit au passé.
- **[choix]** Tainted Bee RPG : tombe au sol, attire des abeilles ennemies (20 au plus dans le monde) ; le joueur qui la touche la lance vers la souris. Les abeilles
  ennemies sont celles de la Queen Bee.
- Bee Warhead : +0,02 % de vitesse des abeilles alliées par tir, compté et enregistré par monde (`HiveSystem.BeeWarheads`).
- Stinger Mortar : le bonus de Luck « arrondi à 0 » ne fait rien. Nuages roses : **[choix]** -0,1 de Luck tant qu'il y en a un.
- **[technique]** L'explosion s'arrête aux murs, sauf celle du Goliath Mortar. En multijoueur, l'écho de la Pestilent Ordnance ne reprend pas les abeilles ennemies ni la
  propagation des biomes (faites par le serveur, qui ne connaît pas les tirs précédents).
- **[technique]** `/wikihive <nom>` choisit la roquette pour les tests ; `/wikihive` seul remet le hasard.

### Corrections du wiki en ligne (23/12)

- Modèle `Modifier` : `Spy` et `Rogue` avec majuscule sont acceptés (47 pages d'armes affichaient « Please input a valid value »).
- `UserGrahkon/Sandbox` : brouillon d'un utilisateur du Fandom, resté parmi les pages, qui s'affichait dans les listes d'épées. **[choix]** Redirigé vers
  Zweihandromeda, l'objet qu'il décrivait. Sa suppression en ligne revient à l'utilisateur.

### Ailes de Calamity en Full Fandom (`Common/Legacy/FullFandomWings.cs`, 23/12)

Full Fandom seulement ; Calamity++ garde les ailes de Calamity. Valeurs lues dans l'infobulle des pages (`tools/gen_wings.py` →
`WikiData/wings.json`) : temps de vol, vitesse, accélération de 12 ailes.

- Bonus avec l'armure complète, retirés de Calamity depuis : Skyline (Aerospec, +10 % de saut), Aureate Booster (Reaver, +10 % de
  déplacement), Starlight (Daedalus, +5 % dégâts et critique), Hadal Mantle (Hydrothermic, +5 % dégâts), Hadarian (Astral, +10 %
  déplacement et saut), Tarragon (+15 défense, +2 régénération), Silva (la résurrection remonte à la moitié de la vie), Exodus
  (Empyrean, +5 % dégâts et critique d'Espion, à la place d'Empyrean Wrath permanent).
- Elysian Wings : +15 % de déplacement et 4 s d'immunité à la lave. La page Wings dit 10 % : la page de l'objet l'emporte.
- Soul of Cryogen : +7 % de dégâts, Frostburn en mêlée (6, 4 ou 2 s). Éclats à 25 dégâts au lieu de 32.
- **[choix]** Vitesse verticale : Good 2,5, Great 3, Excellent 3,25 (celles de l'ancien Calamity) ; Average = inchangée.
- **[choix]** Skyline Wings : sa page dit « Flight time: 0 » (planer seulement), la page Wings dit 1,33 s comme le jeu. Vol gardé, à
  trancher.
- **[choix]** Celestial Tracers = les Seraph Tracers du jeu (haut de gamme), Elysian Tracers = Void Striders. La page Seraph Tracers
  (140 de vol) n'est appliquée à rien : le nom des trois paires est encore à trancher. Moon Walkers inchangées.

### Invocations de l'ancien Fandom en Full Fandom (`Common/Legacy/FullFandomOldSummons.cs`, 23/12)

- **Sun God Staff** : l'esprit de Calamity 2.0.1.005 (`LegacySolarGod`), au-dessus de la tête, un seul à la fois, un rayon toutes les
  20 frames à moins de 700 px. Le rayon explose, comme le dit la page (l'ancien code n'explosait pas) : carré de 80 px **[choix]**,
  un ennemi touché par le rayon n'est pas touché par l'explosion. Calamity++ garde le Vengeful Sun, qui grandit à chaque emplacement.
- **Infected Remote** : prend tous les emplacements libres (1 au minimum), au lieu de 3. La page dit « puissance selon le nombre
  d'emplacements » sans chiffre : 100 % jusqu'à 3 emplacements, puis emplacements / 3 **[choix]** (mêmes dégâts par emplacement que
  Calamity). Ordre des attaques et nombre de charges : ceux de Calamity, le cycle est le même. Calamity++ : 3 emplacements.

- **Cadaverous Carrion** : geyser (le Flak Crab caché, comme le montre la page) qui tire 5 croix à tête chercheuse par seconde, à 845 px
  **[choix]** (la page dit « rapidly » et « nearby » ; portée de la sentinelle de Calamity). Pas de debuff, la page n'en donne pas.
  Calamity++ : tête de l'Old Duke.
- **Oracle Headphones** (`FullFandomFutaba.cs`, `Content/Legacy/Projectiles/Futaba.cs`) : arme d'invocation, comme sur la page, avec
  l'image et le buff du Fandom ; Calamity n'en a jamais fait qu'un costume. La page dit seulement « se bat pour le joueur » : elle fonce
  sur les ennemis à moins de 1000 px du joueur, à travers les murs, toutes les 30 frames, à la moitié de la taille de l'image
  **[choix]**. En Full Fandom, l'objet ne se porte plus **[choix]**. Calamity++ garde le costume.
- **Rare Elemental in a Bottle** : ses orbes soignent 15 PV en Full Fandom (page), 10 en Calamity++ (Calamity).
- **Armes Exo** (`FullFandomExoDebuffs.cs`) : en Full Fandom, celles qui utilisent encore les projectiles de Calamity (Vivid Clarity, Celestus,
  Magnomaly Cannon, Cosmic Immaterializer...) donnent les quatre debuffs de leur page au lieu de Miracle Blight **[technique]** : la cible y est
  immunisée le temps du coup, le Miracle Blight d'une autre arme reste. Calamity++ garde Miracle Blight.
- **Temporal Umbrella** (`Content/Legacy/Projectiles/LegacyMagicHat.cs`) : le chapeau de Calamity 2.0.1.005, un seul à la fois, pour 8 emplacements
  (page ; 5 dans l'ancien code). Un outil au hasard toutes les 5 frames tant qu'un ennemi est à moins de 1500 px : fusil, hache, marteau,
  parapluie (une touche sur quatre fait tomber 1 ou 2 battes), oiseau. Balles : War Cleave de la page à la place de Marked for Death.
  Calamity++ : l'ensemble d'outils de Calamity, 5 emplacements.
- **The Community** (`FullFandomAccessories.cs`) : sous un alcool, sa régénération contre les dégâts sur la durée tombe à 1, comme le dit
  la note de sa page **[technique]** (le surplus est retiré après le calcul de Calamity). Calamity++ : pas de réduction.

### Liens rouges du wiki (23/12)

- 83 liens vers d'anciens noms : Grand Guardian → Grand Gar, Majestic Guard → Majestic Gar, Elysian Guard → Elysian Gar, Cloud Elemental →
  Aether Valkyrie, Dragonfire → Dragon Fire. Les pages de versions gardent l'ancien nom affiché.
- 122 redirections vers terraria.wiki.gg pour des objets et ennemis de Terraria cités sans page (surtout versions 2.0.0 et 2.0.1).
- Dung Defender : 44 liens vers des pages du wiki de Hollow Knight, sans équivalent ici, remis en texte simple.
- Laissés rouges : objets d'addons ou inventés cités sans page (`docs/OBJETS_CITES.md`). Aucune page n'est orpheline.

### Effets de page qui manquaient sur huit objets du mod (23/12)

Les deux modes. Effets notés « pas faits » dans le code, repris de leur page. Les Shadowspectre Tracers prennent aussi ceux des Lunarspectre.

- Polypebral Shield : un coup renvoie le joueur d'où il vient ; touche de ruée juste avant = ricochet vers la direction tenue, +40 dégâts
  par ricochet déjà fait ; un ennemi n'est touché qu'une fois par ruée. **[choix]** « Juste avant » = 12 images ; sans touche de ruée
  réglée, une pression sur une direction compte. Trois sons vanilla : réussi (Item37), trop tôt (MenuClose, jusqu'à 35 images avant), trop
  tard (MenuTick, 12 images après).
- Whipped Bouquet Blade : +5 points par projectile ennemi à moins de 12 blocs (une fois chacun), une charge tous les 120 points (+20
  défense, +5 % dégâts), 6 au plus. **[choix]** « open » = clic droit, qui dépense tout : un bouquet à 150 %, plus un par charge ; rien sans
  charge. « Hors combat trop longtemps » = 10 s sans frôler ni toucher. Bouquet : 20 pétales en fleur. Image vanilla (Flower of Frost).
- Quiver of Madness : crânes sur le contour des ennemis proches, boss d'abord. **[choix]** 3 au plus, un par seconde, à 1000 px ; 500 %
  au total, même si le tir est passé par un portail (300 %). Image vanilla (Skull) teintée en rouge.
- Exodimus : 2e et 4e dagues, Vulnerability Hex après Supreme Calamitas. **[choix]** 3 s.
- Shatterspectre Tracers : fée à 40 dégâts de la meilleure classe toutes les 1,5 s, sans critique ; debuffs d'eau et de glace +50 % ; pas de
  dégâts de chute. Lunarspectre Tracers : tous les debuffs +33 % et 50 % plus longs (ceux reçus par l'ennemi pendant un coup du porteur).
  **[choix]** 30 mph de la page = vitesse 6 (Hermes Boots) pour les deux ; avant, 6,75 et 10,3 (erreur de calcul : 38 blocs/s).
- Hemophilia : perte de vie +1 PV/s par seconde restante ; la défense volée va au dernier joueur qui a frappé l'ennemi. **[technique]** Le
  jeu ne garde pas qui a posé le debuff. Avec les Catarachedrae, qui la donnent déjà, rien de plus.
- Flask of Plague : 1 ou 2 à 15 % dans les Jungle et Bramble Crates après le Plaguebringer Goliath.

### Exoblade, invocations et outils refaits (`Common/Legacy/FullFandomOldWeapons3.cs`, 23/12)

Full Fandom seulement ; Calamity++ garde les objets de Calamity. Projectiles : `Content/Legacy/Projectiles/LegacyShots1223d.cs`, buffs :
`Content/Legacy/Buffs/Summon/OldSummonBuffs.cs`.

- Exoblade : épée balancée, 5 rayons par coup, un effet par couleur (page). **[choix]** Rayon à 50 % des dégâts de l'arme ; puis, en part du rayon :
  2 épées à 30 % (entaille : un tiers de l'épée), 3 éclairs lunaires à 30 %, explosion à 60 % sur 25 blocs, boules de feu et glaçons à 25 %.
  Rouge : 1,3 fois la vitesse, un tir toutes les 18 images ; bleu : 0,6 fois, un tir toutes les 24 ; orbite de 2 s à 13 blocs, pendant laquelle le
  rayon ne blesse pas lui-même. La lame cause les cinq effets à 230 % des dégâts de l'arme. Tué par la lame : Exo Freeze 30 s à 40 blocs, sans dégâts.
  Clic droit (ruée de Calamity) : rien, la page n'en parle pas.
- Rusty Beacon Prototype : Irradiated 1 s, renouvelé 3 fois par seconde, à 5 blocs, 20 si le drone est à 2 blocs du curseur. **[choix]** Un seul drone
  (un second ne ferait que répéter la zone), un emplacement de serviteur, 15 blocs par seconde. Il éclaire les Abysses de 2 niveaux.
  Les éclats de rouille (cités dans l'infobox seulement, l'arme a 0 dégât) ne sont pas refaits.
- Star Swallower : code de Calamity 2.0.1.005 adapté, 5 gouttes par salve. **[choix]** La grenouille vise aussi les ennemis plus bas qu'elle
  (l'ancien code ne visait que ceux du dessus). 1 emplacement de serviteur.
- Mutated Truffle : redevient un accessoire, 1200 dégâts. **[choix]** Sous la moitié de la vie, chaque coup laisse 2 nuages à 25 % des dégâts, 3 s.
- Wulfrum Digging Turtle : mine de 200 dégâts, 4 au plus, explosion sur 11 blocs ; le leurre (clic droit) est consommé aussi. **[technique]** Il attire par
  la case « tankPet » du jeu : les ennemis qui visent directement la position du joueur (beaucoup de boss) l'ignorent. **[choix]** Durée 60 s, puis explosion.
- Cosmolight : aube, midi, crépuscule, minuit ; impossible pendant un boss. La lune change et les événements se tirent comme d'habitude.
- Celestial Jewel : régénération +2 (Calamity), 4 sous un débuff qui blesse, +11 de défense sous ce débuff ; l'effet de l'Infected Jewel (dégâts dans le
  temps réduits) disparaît. Touche « Astral Teleport » (P par défaut), sans délai, comme une Teleportation Potion. **[technique]** L'effet des alcools de la
  Drunk Princess sur sa régénération n'est pas fait.

### Munitions et armes exo refaites (`Common/Legacy/FullFandomOldWeapons2.cs`, 23/12)

Full Fandom seulement ; Calamity++ garde les objets de Calamity. Projectiles : `Content/Legacy/Projectiles/LegacyShots1223c.cs`.

- Terra Arrow, Terra Bullet, Icy Bullet : code de Calamity 2.0.1.005 adapté, valeurs de la page (2 à 4 éclats à 30 %, 3 à 5 éclats de glace à 50 %,
  2 flèches à 25 %). **[choix]** Accélération 3,6 % par image (7 % dans un liquide), choisie pour les « cinquante blocs » de la page.
  Tirée au Daedalus Stormbow, la flèche n'éclate qu'au contact.
- The Maelstrom : bonus à bout portant de l'ancien Calamity (+50 % au départ, nul après 18 images).
- Heavenly Gale : 20 flèches par tir au-dessus du curseur ; seules les Wooden Arrows deviennent dorées ; débuffs sur toutes. **[choix]** Entaille à
  50 % des dégâts ; éclair à 36 % (valeur de Calamity), 100 images (1,67 s) après le début de la rafale. **[technique]** 12 éclairs et
  12 entailles au plus à la fois. La charge de Calamity (bouton maintenu) disparaît.
- Stream Gouge : clone à 15 pixels par image, portail après 15 blocs. **[choix]** Le portail dure 40 images et envoie un clone toutes les
  10 images vers l'ennemi le plus proche (50 blocs), sinon tout droit ; ces clones ne font pas de portail.
- Subsuming Vortex : même vortex que le Calamitous Vortex, dont la page décrit le même effet. Clic droit : rien. Les boss ne sont pas aspirés.

### Arsenal de Draedon : charge et huit armes refaites (`Common/Legacy/ArsenalCharge.cs`, `FullFandomOldWeapons.cs`, 23/12)

Full Fandom seulement ; Calamity++ garde les armes de Calamity, sans charge. **À confirmer par l'utilisateur** : Calamity a retiré la charge de ses armes.

- Charge : 21 armes, maximum et coût de la page de chaque arme (la page Charge, qui se trompait pour Pulse Pistol, Frequency Manipulator et Pulse Rifle, est corrigée).
  Le reste (formule de dégâts, infobulle, station) existe toujours dans Calamity. Une arme fabriquée est vide ; `/wikigive` la donne pleine.
- Pulse Turret Remote : 1 par usage (page Charge ; la page de l'arme ne donnait pas de chiffre).
- Hydraulic Volt Crasher et Phaseslayer : coût par image tant que l'arme est sortie ; l'arme se range quand la charge est vide.
- **[technique]** Phaseslayer sous 25 % : -10 % de dégâts, mais la lame ne rétrécit pas (`{{Todo}}` sur la page).
- Gauss Rifle, Heavy Laser Rifle, Matter Modulator, Taser, Frequency Manipulator, Eradicator : code de Calamity 2.0.1.005 adapté, valeurs de la page.
  **[choix]** Le clic droit de Calamity (charge, lance, grappin) ne fait rien : aucune de ces pages n'en parle.
- **[choix]** Heavy Laser Rifle et Gauss Rifle : son du Phalanx Surge (l'ancien n'existe plus) et `MechGaussRifle`.
- Deep Sea Dumbbell : frappe de près, 2 poids à 5 % des dégâts par ennemi touché, Crush Depth 2 s. **[choix]** Crush Depth = `HadopelagicPressure`, le débuff
  que Calamity donne déjà aux poids. Clic droit : aucun dégât, aucun bonus.
- Death's Ascension : 3 à 5 âmes par coup, violettes (2 à 5 PV) ou bleues (10 % des dégâts), une chance sur deux. **[choix]** 30 âmes au plus à la fois ;
  12 degrés entre deux entailles du clic droit ; entaille du même genre que l'Exoblade, violette, sans son débuff (20 % des dégâts du clic droit).

### The Hive Mind : dégâts de contact (`Common/NPCs/HiveMindDamage.cs`, 23/12)

Dans les deux modes. La page donne 20/36/45/54 en phase 1 et 35/63/81/90 en phase 2 ; le mod réduisait de moitié les dégâts de Calamity d'après la phase 1.
Or Calamity n'inflige des dégâts de contact qu'en phase 2 : le boss faisait 20 au lieu de 35 (32 partout en Expert et au-delà).
- **[technique]** Les valeurs de la phase 2 sont écrites dans la classe, `gen_stats.py` saute ce boss. Master : 1,5 fois la difficulté en cours.
- **[choix]** La phase 1 reste sans dégât de contact, comme dans Calamity, bien que la page donne 20/36/45/54 (à trancher).

### Boss de Calamity et leurs serviteurs : dégâts de contact, vie, défense (`tools/npc_boxes.json`, `Common/NPCs/WikiContactDamage.cs`, 24/12)

Full Fandom seulement. `gen_stats.py` ne lisait que la première infobox d'une page, et jamais une ligne « X (Contact) » : aucun boss n'avait les dégâts de contact de
sa page, et leurs serviteurs n'avaient rien. `npc_boxes.json` dit quelle infobox décrit quelle classe.
- **[choix]** Toutes ces valeurs restent en Full Fandom, même celles qui ne sont pas de 2022 (à trancher) : Calamity a baissé le contact en refaisant les
  attaques de ses boss. Calamity++ garde celles de Calamity. Les pages donnent les deux avec `{{mode}}`.
- Une valeur par difficulté, exactement celle de la page. Master : 1,5 fois la difficulté en cours.
- Phases : Storm Weaver sans armure et dernière phase du Devourer of Gods ont leurs propres valeurs ; Old Duke x1,2 et x1,3, Polterghast x1,2 et x1,4, charge du
  Dragonfolly x1,17 (multiplicateurs de Calamity réglés d'après la page).
- **[choix]** Une valeur unique sur la page (Cryogen's Shield : 1400 de vie) vaut dans toutes les difficultés. Une valeur absente en Normal (Cosmic Mine) : la moitié
  de la première donnée.
- Brimstone Elemental, Calamitas et ses frères, Astrum Aureus : voir la section suivante (paliers).
- **[technique]** Pas repris : la vie du cœur du Slime God (intouchable), celle des morceaux du Perforator moyen (la page donne le total), Dark Heart (blague), le Ravager.
- **Boss Rush** (tous les modes) : la vie de la page ne s'y applique plus. Calamity y donne une autre vie à ses boss, et le ratio de la page la multipliait (87,5 fois
  pour le Desert Scourge).
- **Clone du Polterghast** (tous les modes) : il recevait la vie du boss entier (x5,6) parce qu'il porte son nom. Calamity++ : 62 500 comme Calamity ; Full : 35 000.

### Paliers des ennemis et de trois boss (`npc_boxes.json` → `_stages`, `Common/WikiData/WikiStages.cs`, 24/12)

Full Fandom seulement. Une trentaine de pages donnent d'autres valeurs (vie, contact, défense) après un boss, en Hardmode ou à un Tier plus avancé de l'Acid Rain.
`gen_stats.py` n'en lisait aucune. Comme dans Calamity, le palier est lu à l'apparition de l'ennemi.
- Boss : Brimstone Elemental, Calamitas, Cataclysm et Catastrophe après Providence ; Astrum Aureus (vie) et Aureus Spawn après le Moon Lord. Calamity a retiré ces
  paliers depuis 2022, Full Fandom les retrouve.
- Atlas : troisième palier après le Lunatic Cultist (2400 de vie, 150 de contact, 75 de défense), inventé par le Fandom.
- Une ligne absente à un palier garde la valeur du palier précédent. « Tier 2 » = Aquatic Scourge vaincu, « Tier 3 » = Polterghast vaincu, comme dans Calamity.
- **[choix]** Tout reste en Full Fandom, comme pour les boss (à trancher avec eux). Les pages donnent les deux valeurs avec `{{mode}}`.
- **[technique]** Pas repris : la défense « Ray Phase » du Brimstone Elemental (Calamity multiplie déjà la sienne pendant l'attaque), le contact du Prism-Back (il change
  dès qu'on le touche), le Ravager (valeurs de blague), les dégâts des projectiles, le recul.
- **Segments de ver** (tous les modes) : le ratio d'un segment tient compte de l'écart avec sa tête dans le code. Le corps du Desert Scourge avait 367 500 PV en
  Calamity++ pour 350 000 à la tête.

### Dégâts des projectiles de boss (`npc_boxes.json` → `_projectiles`, `Common/NPCs/WikiProjectileDamage.cs`, 24/12)

Full Fandom seulement. Les infobox donnent une valeur par attaque et par difficulté ; Calamity n'a plus qu'un champ par attaque, que Terraria multiplie par deux en
Normal et par quatre en Expert. Le mod réécrit ces champs (91) quand la difficulté ou l'avancement du monde change, et les remet au déchargement.
- **[technique]** L'écart avec la page est de 2 points au plus (division par deux ou quatre). Master : 1,5 fois la difficulté en cours.
- **[choix]** Une attaque que la page ne nomme pas garde la valeur de Calamity.
- **[choix]** Attaques dont le nom a changé : Sand Blast du corps du Desert Scourge → crachat de la tête ; Spark du Dragonfolly → plumes ; Meteor du Leviathan → rocher ;
  Laser Portal et Dark Energy Ball → les deux projectiles du Ceaseless Void ; Laser Wall du Devourer of Gods → aussi le rayon du milieu.
- **[choix]** Yharon : Calamity a un seul champ pour les tornades. La page donne 200 au Flarenado et 300 à l'Infernado ; valeur du Flarenado partout.
- **[choix]** Une attaque absente en Normal sur la page (Ice Bomb, Sand Blast, Brimstone Ray) : la moitié de la première valeur donnée.
- Ravager : les têtes gardent les dégâts de Calamity (la page dit 9999, blague) ; le pilier de pierre et les flammes prennent les valeurs de la page.
- Fire Orb du Guardian Healer : 32 dans toutes les difficultés, comme la page.

### Cinq objets inventés par le Fandom, suite (24/12, `Common/Legacy/FullFandomInventions2.cs`, Full Fandom seulement)

En Calamity++, objets de Calamity inchangés ; chaque page dit ce que fait l'autre mode. Infobulles : `tools/gen_tooltips.py`.

- **Disgusting Meat** : simple matériau (32 cuivres), il ne retire plus les améliorations. Pas fait : la phrase de *Trivia* sur le vomissement.
- **Wulfrum Lure** : canne à pêche de puissance 30, 70 une fois chargée pour 5 lancers. **[choix]** La page parle d'un Blood Orb, puis d'un Energy Orb :
  les deux chargent (l'Energy Orb d'abord), seul l'Energy Orb donne les ondes ; ondes chaque seconde dans l'eau, 20 dégâts, 10 blocs autour du flotteur.
  Un lancer compte quand le flotteur est ramené. La charge est au joueur, pas à l'objet.
- **Wulfrum Treasure Pinger** : meuble 2 × 2 ; un Energy Orb = une onde toutes les 5 s pendant 30 s, marque au-dessus de chaque coffre touché.
  **[choix]** Portée 100 blocs. **[technique]** Sprite de 36 × 38 dessiné entier par-dessus les cases.
- **Chaotic Fish** : sac de 5 à 10 Essence of Chaos, 8 % en pêchant dans la lave du Brimstone Crag en Hardmode ; l'Angler ne le demande plus.
- **Abyss Shell Fossil** : dans l'Abysse, l'Adult Eidolon Wyrm arrive à 100 blocs, fonce sur l'escargot, le mange (buff retiré), puis combat.
  Il ne blesse pas le joueur pendant ce temps (page). **[choix]** 10 s de chasse au plus.
- Laissé de côté, à trancher : **Profaned Core** (40 Cores dans 40 cases pour appeler Providence, voir le compte rendu de nuit du 24/12).

### Armures de Calamity (24/12, `Common/WikiData/WikiArmor.cs`, Full Fandom seulement)

En Calamity++, armures de Calamity inchangées. En Full Fandom, défense, stats, infobulles et bonus d'ensemble des pages (120 pièces, 65 casques).

- **[technique]** L'auto-test mesure ce que chaque pièce et chaque ensemble donne (`Common/Debug/ArmorDump.cs`) ; `tools/gen_armor.py` écrit la
  différence avec la page dans `WikiData/armor.json`, ajoutée à ce que donne Calamity. Comparaison : `tools/check_armor.py`.
- **[choix]** La page écrit la défense de la Fearmonger à 2/8/6 (total 16, écrit aussi 16) : suivie telle quelle.
- **[choix]** Desert Prowler : cases à 11/22/15 (48), mais total et texte à 6. Le total est suivi : 1/3/2, comme en 2.0.1.005. Page corrigée.
- **[choix]** Aerospec et Victide : la page coupe les jambières en deux pièces (jambières et bottes). Le jeu n'en a qu'une, qui donne la somme (6 et 4 de défense).
- **[choix]** Auric Tesla garde les effets Tarragon, Bloodflare et God Slayer listés plus bas ; immobile, jusqu'à +20 % de dégâts, +10 % de critique et
  +50 % de recul, en 2 s (la page dit « gradually »).
- Effets conditionnels, valeurs de 2.0.1.005 quand la page ne donne pas de chiffre : Bloodflare Spy (vie > 80 % : +30 défense et +5 % critique, sinon
  +10 % dégâts ; critique : 1 chance sur 2 de soigner 1), Bloodflare Summoner (vie ≥ 90 % : +10 % dégâts ; ≤ 50 % : +2 régénération), Bloodflare melee
  (coups directs : soin de 1 ou 2), Tarragon Mage (soin de 10 % des dégâts, 80 au plus, toutes les 1,5 s), Tarragon Spy (+10 % de dégâts par
  debuff, 25 critiques pour 3 s d'immunité, 30 s de recharge), God Slayer melee (dégâts de 80 ou moins réduits à 1), dash God Slayer
  (35 s de recharge), Statigel (coup de plus de 100 : +0,5 s d'invincibilité), Silva (8 s), Hydrothermic Spy (volée toutes les 2,5 s).
- **[choix]** Bloodflare Body Armor dans la lave : +30 défense et +5 points de vie par seconde (« quickly »).
- **[choix]** Objets de Spy non consommés : Hydrothermic Hood 50 %, Titan Heart Mantle 45 %, Statigel Mask 34 % ; la plus forte chance compte.
- Laissés comme Calamity : texte de la Gem Tech, pourcentages des dégâts continus d'Omega Blue et de Reaver, 25 % de régénération de la Tarragon
  melee, détail des flammes Hydrothermic.

### Boutiques des PNJ (24/12, `Common/WikiData/WikiShops.cs`, `WikiData/shops.json`, Full Fandom seulement)

En Calamity++, boutiques de Calamity inchangées. En Full Fandom, 161 objets de 20 PNJ sont vendus au prix et aux conditions des pages « Town NPCs/Items
sold », Archmage, Sea King et Bandit (tableaux de Calamity 2.0.1.005, plus quelques ajouts du Fandom).

- **[technique]** Appliqué à l'ouverture de la boutique : certains prix changent en Hardmode et après Moon Lord. Pour les marchands de Terraria, les
  objets s'ajoutent. Pour l'Archmage, le Sea King et le Bandit, la page donne toute la boutique : les autres objets de Calamity disparaissent ; pylônes et objets
  de notre mod restent.
- **[choix]** Bandit : son tableau donnait des prix fous (Dragon Scales 1 Klepticoin, Venerated Locket 20 Cosmilite Coins, Celestial Reaper 20 platine,
  Ethereal Extorter 10, Sylvan Slasher 50, gants 1). Les pages des objets donnent les prix de 2022 : elles sont suivies, le tableau est corrigé.
- **[choix]** « After destroying a Shadow Orb / Crimson Heart » : objets de l'autre monde, donc vendus dans un monde Corruption / Crimson une fois un
  orbe ou un cœur détruit (les deux dans un monde « drunk »). Même règle pour Brain of Confusion et Worm Scarf.
- **[choix]** Coldheart Icicle chez l'Archmage : la page demande l'addon « Community Remix », dont le contenu fait partie du mod ; toujours vendu.
- **[choix]** Truffle Worm après Duke Fishron, Bloodworm sans condition (page du Sea King).

### Piles d'armes de lancer et de matériaux (24/12, `Common/WikiData/PageStacks.cs`)

Vingt-cinq armes de lancer (Cobalt Kunai, Infernal Kris, Rot Ball...) sont des piles consommables sur leur page et des armes uniques dans Calamity 2.2.
Les recettes du wiki en donnaient pourtant 100 d'un coup, dans les deux modes.

- **[choix]** Full Fandom : piles de 9999, consommées, avec les recettes, le butin et les prix de la page (même règle que la Shard of Antumbra). Chance de
  récupérer l'arme : celle de la page (50 %), sinon celle de 2022 (25 % pour Infernal Kris, Iron Francisca et Lead Tomahawk). Au plus un objet rendu
  par lancer, même si une attaque furtive en tire plusieurs. Titanium Shuriken furtif : toujours rendu ; Palladium Javelin furtif : jamais (2022).
- **[choix]** Calamity++ : armes uniques et réutilisables, comme dans Calamity. Leur recette est celle de Calamity (10 Cobalt Bar pour un Cobalt Kunai).
  Sans recette dans Calamity (Rot Ball, Tooth Ball, Hardened Honeycomb, Shock Grenade) : celle du wiki, pour un seul exemplaire. Butin et ingrédients :
  un seul aussi (l'armure Sulphurous demandait jusqu'à 50 Urchin Stinger).
- **[choix]** Delicious Meat, Profaned Core, Fish of Eleum et Sunbeam Fish s'empilent dans les deux modes : les recettes du wiki en demandent des
  dizaines ou des milliers. Delicious Meat : consommée, 2 h de buff en Full Fandom ; inépuisable en Calamity++, comme dans Calamity.
- **[choix]** Plasma Grenade : reste réutilisable (déjà le cas en 2022) ; sa recette n'en donne qu'une, pour des lingots de fin de jeu. Page corrigée.
- **[choix]** Recettes de 2022 ajoutées au wiki : Fantasy Talisman (100, la page la dit fabricable) et Gel Dart (333, en plus du Bandit).
- **[technique]** Rot Ball, Tooth Ball et Hardened Honeycomb restent dans le tirage groupé de Calamity (sa chance), avec la quantité de la page.

### Butins à deux chances et paliers des Acid Rain (24/12, `tools/gen_loot.py`, `Common/WikiData/WikiLoot.cs`)

- **[technique]** Un objet de la page dont l'outil ne sait pas lire la chance (« 33.33% (Tier 2) / 6.67% (Tier 3) ») est maintenant noté « cité » dans
  `loot.json`. Avant, le Full Fandom le retirait de l'ennemi comme s'il n'était pas sur la page : Corroded Fossil (Flak Crab, Orthocera, Sulphurous Skater,
  Trilobite), Caustic Croaker Staff (Nuclear Toad), Nuclear Rod et Spent Fuel Container (Cragmaw Mire). La règle de Calamity reste.
- **[choix]** « Tier 2 » d'un butin = après l'Aquatic Scourge, « Tier 3 » = après le Polterghast, comme dans le code de Calamity. Suivi dans tous les modes :
  Skyfin Bombers (Skyfin), Vitriolic Viper (Acid Eel) ; Cadaverous Carrion, Toxicant Twister et Septic Skewer attendent le palier 3.
- **[choix]** Cragmaw Mire en Full Fandom : Nuclear Rod et Spent Fuel Container à 100 % au palier 2, 10 % au palier 3 (page, 2022). Calamity++ : 100 %.
- **[choix]** Stellar Cannon et Starbuster Core : 14,29 % en Full Fandom (page), 10 % en Calamity++. La condition du jeu reste (après Astrum Aureus) ; la collision
  avec une Unicorn, écrite sur la page du Stellar Culex, n'est pas faite.

### Objets d'invocation, Flesh Totem et lumière des abysses (24/12, `FullFandomSummonItems.cs`, `FullFandomAbyssLight.cs`)

Tout ceci en Full Fandom ; Calamity++ garde les objets de Calamity.
- Eye of Desolation : la nuit seulement. Necroplasmic Beacon : consommé. Caustic Tear : gardé après usage, ne s'empile plus.
- **[choix]** Profaned Shard : le jour seulement, dans le Hallow ou l'Underworld. L'infobulle de la page disait « Underground », le texte « The Hallow or The
  Underworld » (comme 2.0.1.005) : l'infobulle est corrigée. **Profaned Core** (40 cases) attend toujours une réponse.
- Flesh Totem : dégâts de contact divisés par deux, puis débuff Flesh Totem Cooldown de 20 s, partagé avec le Core of the Blood God. Les effets de Calamity
  (mana, effigie) ne s'appliquent pas.
- **[choix]** L'esquive d'un ennemi avec un bouclier (Notes de la page) ne lance pas la recharge.
- **[choix]** Familiers lumineux dans les Abysses (page Pets) : +1 = 0,1 d'obscurité en moins, +2 = 0,2, +3 = 0,4 (0,4 = Little Light de Calamity). Ceux que la page
  ne cite pas suivent 2.0.1.005 (Chromatic Orb +1 ; familiers du Pumpking, du Golem et de l'Empress +3).
- **[technique]** 17 infobulles de pages reprises, l'objet faisant déjà ce qu'elles disent ; la ligne « Consumable », que le jeu affiche seul, est retirée.

### Crystyl Crusher, Exo Box et Hadal Stew (24/12, `Common/Legacy/PageControls.cs`)

- Crystyl Crusher, Full Fandom : clic gauche = rayon, clic droit = pioche (page). Calamity++ garde l'inverse, comme Calamity. **[technique]** le code de Calamity tourne
  avec les deux boutons échangés.
- Exo Box, tous les modes : « Exo Chair Speed Up » (déjà la touche de la Plague Station, Shift gauche) double la vitesse ; « Slow Down » la divise par deux, déjà dans Calamity.
- Hadal Stew, Full Fandom : 120 PV, 150 mana, Well Fed 60 min. Calamity++ : 100 PV, Exquisitely Stuffed 4 min.
- Infobulles reprises : Galileo Gladius, Spore Knife, Submarine Shocker, The Oracle, Graydron, The Community. Les touches de la Normality Relocator et du Plagued Fuel
  Pack s'affichent (avant : « [Normality Relocator] » tel quel).
- **À trancher** : Supreme Healing Potion, la page dit partout « heals 2 health » (250 dans Calamity). Le jeu garde 250 dans les deux modes.

### Butin de Calamity++ affiché sur les pages (24/12)

- 21 pages donnent maintenant, en Calamity++, les chances et quantités du jeu (Ashen Stalactite, oathswords, jellies, Ink Bomb, Shock Grenade, Giant Clam...). Le jeu ne change pas,
  sauf une chose : en Calamity++, le Martian Engineer lâche la Shock Grenade à 1 % comme les autres Martiens (avant : 20-25 % d'une ancienne page). **[choix]**
- Pour une arme de boss tirée dans un groupe, la page affiche 25 % / 33,33 %, comme les autres pages d'armes de Calamity, et non la chance réelle du tirage groupé.

### Autres champs des infobox (24/12, `tools/gen_fields.py` → `WikiData/fields.json`, `Common/WikiData/WikiFields.cs`)

- Champs jamais comparés jusqu'ici : attaque automatique, pile, portée des outils, durée des potions, soins, appât, canne, recherche, portée et durée des yoyos, pioche
  requise, immunités et DR des PNJ. `tools/check_fields.py` → `reports/fields.md` les compare au jeu.
- Contenu du mod : tous les modes. Contenu de Calamity : Full Fandom seulement (**[choix]** : ce sont presque toujours les valeurs de 2.0.1.005). Exception : l'immunité à
  Kami Flu, notre debuff, vaut dans tous les modes.
- DR à paliers de l'Acid Rain (Tier 2 = après l'Aquatic Scourge, Tier 3 = après le Polterghast). Laissées à Calamity : Cryogen, Brimstone Elemental, Yharon (leur IA change la DR
  à chaque phase) et les « Dynamic ».
- War Arrow : pile de 1, non consommée (page) : flèche infinie. Bloodworm : appât à 2200 % en Full Fandom.
- Defective Sphere : pile de 5 en Full Fandom, autant de sphères en vol que d'exemplaires (2.0.1.005). **[choix]** Kos Fragment : pile de 15 (« 15.53 »).
- **[choix]** Pas faits : piles de l'Arkflammator (2) et du Squirrel Baron Staff (4), elles leur feraient perdre leurs modificateurs ; immunités à Rancor Burn, On Acid et Fluorescent (aucun debuff de ce nom).

### Argent des PNJ, vitesse de minage, Spadefish (24/12, mêmes fichiers)

- Champ `money` : 112 PNJ prennent l'argent de leur page (mod : tous les modes ; Calamity : Full Fandom). Beaucoup de nos boss et ennemis n'en donnaient qu'un cinquième.
  **[technique]** La page donne la valeur de base ; Calamity la multiplie par 1,5 en Normal et 2,25 en Expert, comme pour tous les PNJ. THE LORDE (2000 platines) est plafonné à 700 :
  au-delà, le total dépasse un entier et rien ne tombe.
- Champ `toolspeed` = `useTime` des outils. La cadence de la page (`use`) ne change plus la vitesse de minage (elle la baissait d'un cran sur une dizaine d'outils de Calamity).
  Gardés : Large Father, The WOBbler, Catastrophe Claybore (« 40 » contredit leur texte), Axe of Purity (14).
- Spadefish : pioche de mêlée ordinaire en Full Fandom (2.0.1.005) ; en Calamity++ l'arme de Spy lancée de Calamity, à sa cadence (40).
- Champ `immuneall` : 8 PNJ du mod (Armored Digger, Blue Demon, Green Demon, Ceasing Void, Cyber Draedon, Primordial Rainbow Slime, The Melter, Volcanic Reaper Shark) et la
  tête du Devourer of Gods (Full Fandom) sont immunisés à tous les debuffs. **[choix]** Sauf les marques de fouet, comme les boss de Calamity. Storm Weaver : la page ne le dit
  que de sa forme blindée, laissé à Calamity.
- Champ `buy` : prix de Calamity++ ajouté sur 17 pages (Full Fandom suivait déjà les pages des vendeurs). Martian Distress Beacon corrigé à 50 or (sa fiche disait 2 platines 50 ; Town NPCs/Items sold, Starborn Princess et 2.0.1.005 disent 50 or).
- `gen_stats.py` plantait depuis le lot des vies de Death Mode (deux fonctions du même nom) : corrigé.

### Matériaux « placeable » sans image posée (24/12, `tools/gen_items.py`)

- 18 matériaux dont la fiche dit `placeable = yes` se posent dans tous les modes : 4 minerais, 7 barres, les 3 Refined, Strange Matter, Essence of Rend et of Surt (image du
  wiki), Lightly Weathered Waxed Copper Brick. **[choix]** Texture provisoire tirée de l'icône : barre = icône réduite, minerai = pierre avec des éclats, brique = rangs.
- Pioche des pages : 200 (Aegisalt, Ferozium, Violium), 210 (Antlion). Toujours pas générés dans le monde (aucune page ne le dit).
- **[choix]** Cheese reste une nourriture (un objet mangé ne se pose pas) ; Greedy Chest garde son usage (posé sur un coffre) ; Q.C.S.T.T. se lance depuis l'inventaire.

### Bandeau « partly done » (24/12)

- **[technique]** 14 pages étaient encore marquées « en partie faites » à cause d'un `TODO` périmé dans le commentaire de leur classe (sources arrivées depuis : Umbrus, Pandora,
  XP-00 Hypnos, Snowman, Starborn Princess, Inventors, Olistene, Esserwyrm, Frost Imp...). `TODO` retirés. Règle : en ajoutant un boss ou un PNJ, chercher son nom dans les `TODO`.

### Messages du chat (24/12, `WikiData/messages.json`, `Common/WikiData/WikiMessages.cs`)

- Page Status messages : en **Full Fandom**, les textes que Calamity a réécrits depuis reprennent ceux de la page (progression, clone de Calamitas, Providence, Draedon, morts). Calamity++ : textes de Calamity.
- **[choix]** Une mort qui a aujourd'hui trois ou quatre variantes n'a plus que celles de la page (les autres variantes répètent la première). « The ocean depths are trembling » suit
  le déclencheur actuel de Calamity (Leviathan), pas Calamitas.
- Devourer of Gods : la section Quotes de **sa** page l’emporte sur la liste de Status messages (deux jeux de phrases différents sur le wiki) ; liste corrigée. Phrases ajoutées à la première mort du Lunatic Cultist et du Moon Lord.
- Messages de départ des boss (Boss Checklist) : la page du boss l’emporte sur la liste, alignée le 24/12 ; Ravager reprend celui de la liste en Full Fandom.
- Boss Rush : les cinq dialogues courts de la page **remplacent** ceux de Calamity (le boss suivant n'attend plus la fin du texte, comme en 2022).
- **[technique]** Valeur des `LocalizedText` changée dans `OnLocalizationsLoaded`, en anglais seulement. Pas fait : « Something is approaching... » (boss qui apparaît seul en Death Mode),
  refus de l'Astral Beacon de jour, tentative de tuer le Devourer d'un coup, « Death is active » (l'annonce de Calamity ne se coupe pas), Malice.

### Répliques des boss (24/12, `WikiData/boss_quotes.json`, `Common/WikiData/WikiBossQuotes.cs`)

- Sections Quotes que le jeu ne disait pas. Olistene, Umbrus, Garon : dans les deux modes. Yharon, Devourer of Gods, fin de Supreme Calamitas : Full Fandom.
- **[choix]** XP-00 Hypnos (deux modes) : c'est Draedon qui parle. Comme il n'apparaît pas, ses phrases « When Draedon is spawned » sont dites à l'arrivée
  du boss ; « première fois » = Hypnos jamais vaincu dans ce monde. « In Phase 2 » = premier coup reçu en phase 2 (invulnérable avant). 25 % de vie :
  Revengeance et Death seulement.
- **[choix]** Adult Eidolon Wyrm (Full Fandom) : phases du code de Calamity (80, 60, 40, 20 et 5 % de vie), puis 1 % (page).
- **[choix]** Seuils de vie : ceux de la page de chaque boss, chaque phrase une fois par combat ; un gros coup qui passe plusieurs seuils ne dit que la dernière. Rage : 30 s au moins entre deux phrases.
  Rien pendant la Boss Rush ni quand le boss est apprivoisé. « After the first attack » d'Umbrus : 10 s. Couleurs choisies. Les trois phrases de mort d'Umbrus se suivent à 3 s.
- Pas fait : voix d'Umbrus (aucun son), phrase de Yharon pour le Yharic Orb, rage du Devourer (Calamity n'a pas cet état).
- Supreme Calamitas dans un monde For the Worthy (Full Fandom, `worthy` de `WikiData/messages.json`) : les deux phrases du cinquième bullet hell sont dites.
- Supreme Calamitas dans un monde For the Worthy (Full Fandom, `Common/Legacy/SupremeCalamitasWorthy.cs`), section « On the For the worthy seed » :
  - Attaque de 6 % de vie : étapes et durées de la page (76 s). **[technique]** L'IA de Calamity reste dans son état d'incantation (arène,
    invincibilité), les tirs viennent de nous. Sepulcher meurt sans cœur : un cœur invisible et intouchable le garde en vie.
  - **[choix]** Anneaux de 12 Brimstone Darts ; tirs du ciel au rythme du cinquième bullet hell ; ses propres tirs : un Hellblast visé toutes les 80 images,
    au-dessus du joueur ; frères : une image sur deux (tout à demi-vitesse). Un gros coup qui la passe sous 6 % la remonte à 6 %. Pas pendant le Boss Rush.
  - Projectiles tirés par elle et ses serviteurs : vitesse x 1,5 (pas les éclats des Fireblasts et Gigablasts). Arène de 91 x 88 blocs, agrandie ou réduite selon la phase
    comme chez Calamity. Champ de force 30 % plus petit, taille normale pendant une charge.
  - Écarté : « only if you have Yharim's eye equipped » (le combat ne pourrait plus finir) : phrase retirée de la page.

### Répliques des PNJ de ville (24/12, `WikiData/town_quotes.json`, `Common/WikiData/WikiTownLines.cs`)

- Phrases des sections Quotes que le Bandit, le Sea King, le Sloome et The Big Cheese ne disaient pas. **[choix]** Une discussion sur quatre prend une de ces phrases quand sa condition est remplie.
- Phrases qui ne parlent que du contenu de Calamity : Full Fandom. Celles qui parlent du contenu du mod (Hydrogen, Raggedy Plush, Spy's Lootbox, The Derellect, Drunk Princess) : les deux modes.
- Pas fait : remise de la Raggedy Plush au Bandit (Bandits Gift sans page), Disassembly Drone (absent), Metanova (autre mod), humeurs du Sloome, insulte de The Big Cheese.
- The General (les deux modes) : dix phrases de plus. **[choix]** « Constant world » = graine « The Constant » ; « Guide jamais venu » = mondes
  qui commencent avec un autre PNJ (Drunk, For the Worthy, Celebrationmk10, Not the Bees) et pas de Guide en vie ; « alcool » = Tipsy ou un alcool de Calamity ;
  « Draedon encore là » = Exo Mechs déjà vaincus, aucun en vie. Pas fait : phrases de « Nishikiyama » (nom absent de sa liste).
