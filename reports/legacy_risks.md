# Portages de l'ancien Calamity : lesquels tester en détail

Généré par `tools/legacy_risks.py`, ne pas éditer. Un portage est **à risque** quand il réutilise une classe de Calamity 2.2.2 (projectile, buff, PNJ, poussière, classe de base) qui a changé de plus de 8 lignes significatives depuis la version d'où il vient, ou qui n'existait pas alors. Les autres n'ont besoin que du test rapide (`docs/TESTS.md`).

Limite : sans commit dans l'en-tête du fichier, la version d'origine est 2.0.1.005 ; un portage plus ancien peut donc avoir des changements de 2022 non vus.

## À risque (6)

- [ ] **Diseased Pike** (`Content/Legacy/Items/Weapons/Melee/DiseasedPike.cs`, depuis `3ec8f553ed`) : `BaseSpearProjectile` (40 lignes changées) — revu : dessin recentré et itemAnimation synchronisé par ai[1] : alignement des vieux sprites à vérifier en jeu
- [ ] **Fulguration Halberd** (`Content/Legacy/Items/LegacyBatch1029f.cs`, depuis `3ec8f553ed`) : `BaseSpearProjectile` (40 lignes changées) — revu : dessin recentré et itemAnimation synchronisé par ai[1] : alignement des vieux sprites à vérifier en jeu
- [ ] **Heart Rapier** (`Content/Legacy/Items/LegacyBatch1201.cs`, depuis `3ec8f553ed`) : `BaseSpearProjectile` (40 lignes changées) — revu : dessin recentré et itemAnimation synchronisé par ai[1] : alignement des vieux sprites à vérifier en jeu
- [ ] **Marnite Spear** (`Content/Legacy/Items/LegacyBatch1029d.cs`, depuis `3ec8f553ed`) : `BaseSpearProjectile` (40 lignes changées) — revu : dessin recentré et itemAnimation synchronisé par ai[1] : alignement des vieux sprites à vérifier en jeu
- [ ] **Seabound Staff** (`Content/Legacy/Items/Weapons/Summon/SeaboundStaff.cs`, depuis `3ec8f553ed`) : `BrittleStarMinion` (151 lignes changées) — revu : sbire refait (orbite autour du joueur puis charges, se « brise » après 3 coups)
- [ ] **Urchin Spear** (`Content/Legacy/Items/LegacyOceanWeapons.cs`, depuis `3ec8f553ed`) : `BaseSpearProjectile` (40 lignes changées) — revu : dessin recentré et itemAnimation synchronisé par ai[1] : alignement des vieux sprites à vérifier en jeu, `UrchinSpikeFugu` (73 lignes changées) — revu : Venom remis par LegacyHitDebuff

## Revus, sans risque restant (35)

Classes relues à la main (`REVIEWED` dans l'outil) : les écarts sont voulus ou déjà compensés.

- **Aeries** (`Content/Legacy/Items/LegacyBatch1201.cs`) : `ShockblastRound` (42 lignes changées) — revu : API du vol de vie
- **Ancient Shiv** (`Content/Legacy/Items/Weapons/Melee/LegacyShortswords.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Aquatic Discharge** (`Content/Legacy/Items/Weapons/Melee/AquaticDischarge.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Aquatic Seeker** (`Content/Legacy/NPCs/NormalNPCs/AquaticSeeker.cs`) : `Blood` (23 lignes changées) — revu : API du vol de vie
- **Bloody Rupture** (`Content/Legacy/Items/Weapons/Melee/LegacyShortswords.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Bouncing Betty** (`Content/Legacy/Items/LegacyBatch1029h.cs`) : `TotalityFire` (25 lignes changées) — revu : Hellfire au lieu de On Fire! : remis par LegacyHitDebuff
- **Brimlash Buster** (`Content/Legacy/Items/LegacyBatch1029e.cs`) : `Brimlash2` (42 lignes changées) — revu : mêmes effets, API, `BrimlashProj` (56 lignes changées) — revu : mêmes effets, délai de touche 15
- **Caliburn** (`Content/Legacy/Items/Weapons/Melee/LegacyShortswordBeams.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Charged Dart Blaster** (`Content/Legacy/Items/LegacyReplaced1031.cs`) : `ChargedBlast` (76 lignes changées) — revu : plus rapide, durée réduite ; le guidage ne vaut que pour d'autres armes (ai[2])
- **Cosmic Shiv** (`Content/Legacy/Projectiles/Melee/CosmicShivLegacy.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Deathhail Staff** (`Content/Legacy/Items/Weapons/Magic/DeathhailStaff.cs`) : `DeathhailBeam` (10 lignes changées) — revu : LegacyDeathhailBeam remet On Fire! et Frostburn
- **Divine Retribution** (`Content/Legacy/Items/LegacyWeapons1113c.cs`) : `TeslaAura` (58 lignes changées) — revu : debuffs changés : TeslaPotionAura remet ceux de la page
- **Energy Staff** (`Content/Legacy/Items/Weapons/Summon/EnergyStaff.cs`) : `FlameBlast` (66 lignes changées) — revu : traverse les blocs, Holy Flames 3 s en plus (page muette), `FlameBurst` (48 lignes changées) — revu : Holy Flames 3 s en plus (page muette)
- **Eutrophic Shank** (`Content/Legacy/Items/Weapons/Melee/LegacyShortswords.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Galileo Gladius** (`Content/Legacy/Projectiles/Melee/GalileoGladiusLegacy.cs`) : `BaseSwordHoldoutProjectile` (n'existait pas dans la version d'origine) — revu : classe de base 2.2.2 choisie exprès (Galileo Gladius)
- **Gauss Dagger** (`Content/Legacy/Items/LegacyWeapons1102b.cs`) : `GaussFlux` (9 lignes changées) — revu : délai de touche 10 -> 15
- **Impaler** (`Content/Legacy/Items/LegacyBatch1029g.cs`) : `FuckYou` (30 lignes changées) — revu : plus de On Fire! : remis par LegacyHitDebuff pour les trois armes
- **Latcher Mine** (`Content/Legacy/Items/LegacyBatch1029i.cs`) : `BarrelShrapnel` (13 lignes changées) — revu : Hellfire au lieu de On Fire! (page muette sur les éclats), `TotalityFire` (25 lignes changées) — revu : Hellfire au lieu de On Fire! : remis par LegacyHitDebuff
- **Lazhar** (`Content/Legacy/Items/Weapons/Magic/Lazhar.cs`) : `FuckYou` (30 lignes changées) — revu : plus de On Fire! : remis par LegacyHitDebuff pour les trois armes
- **Leeching Dagger** (`Content/Legacy/Items/Weapons/Melee/LegacyShortswords.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Magna Striker** (`Content/Legacy/Items/LegacyWeapons1102b.cs`) : `OpalStrike` (41 lignes changées) — revu : tir refait (traverse 2 ennemis), le même que l'Opal Striker ; page muette
- **Night's Stabber** (`Content/Legacy/Items/Weapons/Melee/LegacyShortswords.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Phoenix Blade** (`Content/Legacy/Items/LegacyBatch1029e.cs`) : `FuckYou` (30 lignes changées) — revu : plus de On Fire! : remis par LegacyHitDebuff pour les trois armes
- **Quasar** (`Content/Legacy/Items/LegacyBatch1029i.cs`) : `RadiantExplosion` (58 lignes changées) — revu : étoiles d'autres types (vanilla), même pluie
- **Sandslasher** (`Content/Legacy/Items/Weapons/Rogue/Sandslasher.cs`) : `DuststormCloud` (56 lignes changées) — revu : nuage de 128 px qui dure 3 s (la page : disparaît peu après)
- **Shock Grenade** (`Content/Legacy/Items/Weapons/Rogue/ShockGrenade.cs`) : `ShockTeslaAura` (26 lignes changées) — revu : Electrified 1 s : remis à 3 s par LegacyHitDebuff
- **Skullmasher** (`Content/Legacy/Items/LegacyBatch1201.cs`) : `AMRShot` (38 lignes changées) — revu : Marked 5 s au lieu de 10 : SkullmasherMark remet les 10 s de la page
- **Sky Stabber** (`Content/Legacy/Items/LegacyWeapons1102.cs`) : `StickyFeatherAero` (34 lignes changées) — revu : immunité par type, mêmes effets
- **Solar Flare** (`Content/Legacy/Items/Weapons/Melee/SolarFlare.cs`) : `HolyExplosionSupreme` (41 lignes changées) — revu : zone 60 -> 90 px
- **Soul Edge** (`Content/Legacy/Items/Weapons/Melee/SoulEdge.cs`) : `GhastlySoulLarge` (104 lignes changées) — revu : refaite pour le Void Edge (explosion à la mort, guidage) ; Crush Depth remis, `GhastlySoulMedium` (104 lignes changées) — revu : refaite pour le Void Edge (explosion à la mort, guidage) ; Crush Depth remis, `GhastlySoulSmall` (103 lignes changées) — revu : refaite pour le Void Edge (explosion à la mort, guidage) ; Crush Depth remis
- **Spore Knife** (`Content/Legacy/Projectiles/Melee/SporeKnifeShortsword.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Star Cannon EX** (`Content/Legacy/Items/LegacyBatch1029g.cs`) : `AstralStar` (91 lignes changées) — revu : plus d'Astral Infection : remise par LegacyHitDebuff
- **Starfall** (`Content/Legacy/Items/Weapons/Magic/Starfall.cs`) : `AstralStarMagic` (122 lignes changées) — revu : collision avec les blocs après 30 ticks, mêmes effets
- **Tomatus** (`Content/Legacy/Items/Weapons/Melee/LegacyShortswords.cs`) : `BaseShortswordProjectile` (10 lignes changées) — revu : mise en forme seulement
- **Wulfrum Staff** (`Content/Legacy/Items/LegacyReplaced1031.cs`) : `WulfrumBolt` (29 lignes changées) — revu : API du rendu des traînées

## Test rapide seulement (158)

Acceleration Round, Acidic Rain Barrel, Aftershock, Alchemical Flask, Alpha Ray, Alpha Virus, Amidias' Spark, Ancient Crusher, Animus, Aquatic Dissolution, Arctic Arrow, Armored Digger, Asteroid Staff, Astral Blade, Astral Bow, Bittercold Staff, Blade of Enmity, Bleached Angling Kit, Blood Clot Staff, Blood Relic, Bloody Edge, Bouncy Spiky Ball, Brimstone Flameblaster, Cadance Potion, Calamitas' Brew, Carnage Ray, Catastrophe Claymore, Clamor Noctus, Coral Cannon, Corroslime Staff, Corrupted Crusher Blade, Cosmic Elemental, Cosmic Guardian, Crimsaber, Crimslime Staff, Crimson Crusher Blade, Crumbling Potion, Crystal Blade, Crystal Flare Staff, Cursed Capper, Death, Deathwind, Demonic Pitchfork, Devastation, Discordian Sigil, Disseminator, Dodu's Handcannon, Draedon's Remote, Drunk Princess, Dualpoon, Dungeon Wall Unsafe, Effluvium Bow, Elemental Eruption, Elemental Excalibur, Elysian Gar, Enhanced Nano Round, Eutrophic Scimitar, Explosive Shotgun Shell, Fish of Light, Fish of Night, Frigid Bar, Frigid Bulwark, Frostspark Bullet, Fungal Carapace, Gatling Laser, Gauss Pistol, Gehenna, Glacial Crusher, Glacial State, God's Bellows, Golden Gun, Hadopelagic Echo, Hell Burst, Hell's Sun, Holy Wrath Potion, Lazinator, Lead Core, Lightning Hawk, Luminous Striker, Magnum, Magnum Rounds, Mana Jelly, Mandible Bow, Mandible Claws, Mariana, Marked Magnum, Marnite Bayonet, Molecular Manipulator, Monkey Darts, Night's Gaze, Nychthemeron, Old Power Cell, Penumbra Potion, Phantom Debris, Phantom Lance, Plague Hive, Plague Keeper, Poison Pack, Polaris Parrotfish, Profaned Rage Potion, Psychotic Amulet, Purified Jam, Raider's Glory, Reaver Helmet, Reaver Mask, Red Bow, Redtide Spear, Redtide Sword, Regenator, Revengeance, Revivify Potion, Rusty Medallion, Sandy Angling Kit, Sea Shell, Sea Urchin, Seabow, Seashell Boomerang, Shadowdrop Staff, Shattering Potion, Shroomerang, Shroomite Visage, Spectre Rifle, Sticky Spiky Ball, Storm Dragoon, Storm Spray, Superball Bullet, Sylvan Slasher, Temporal Floe Sword, Terra Edge, Terra Flameburster, Terra Shiv, Terra-cotta, Tesla Potion, The Enforcer, The Reaper, Thunderstorm, Titan Scale Potion, Trinity, Triploon, Triumph Potion, True Bloody Edge, True Caliburn, True Night's Stabber, Tyrant's Fury, Urchin Flail, Verdant, War Cleave, Waraxe, Warbanner of the Sun, Warblade, Wrath of the Ancients, Wulfrum armor, Wulfrum Axe, Wulfrum Blade, Wulfrum Bow, Wulfrum Hammer, Yanmei's Knife, Yharim's Stimulants
