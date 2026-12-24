# Stats du wiki appliquées

_Généré par `tools/gen_stats.py`._ Règles : `docs/decisions.md`, section « Stats ».

- Tous les modes : 1329 objets et 39 PNJ (`items` / `npcs` de `WikiData/stats.json`).
- Full Fandom en plus : 538 objets et 98 PNJ (`fullItems` / `fullNpcs`).
- 12 valeurs identiques à Calamity 2.0.1.005 : Full Fandom seulement (ce n'est que l'ancien Calamity).
- 16 écarts extrêmes tranchés avec l'utilisateur (`tools/stats_decisions.json`).
- **1 écarts extrêmes (> x5) à trancher** : Full Fandom seulement en attendant.
- 1002 valeurs fixées sur les pages de wiki/ avec {{mode|Full Fandom|Calamity++}}.
- Gérés dans le code : Ravager.

## Écarts extrêmes à trancher

| Page | Classe | Champ | Wiki | Code actuel |
|---|---|---|---|---|
| Taser | ShortCircuit | damage | 998.2 | 11 |

## Écarts extrêmes tranchés

| Page | Classe | Champ | Wiki | Code actuel | Où |
|---|---|---|---|---|---|
| Anti-materiel Rifle | AntiMaterielRifle | damage | 324 | 1818 | tous les modes |
| Cannonball Jellyfish | CannonballJellyfish | defense | 100 | 0 | tous les modes |
| Ceaseless Void | CeaselessVoid | defense | 0 | 80 | tous les modes |
| Clockwork Bow | ClockworkBow | damage | 36 | 770 | tous les modes |
| Clockwork Bow | ClockworkBow | useAnimation | 5 | 30 | tous les modes |
| Coral Spout | CoralSpout | mana | 4 | 30 | tous les modes |
| Grand Dad | GrandDad | damage | 777 | 5577 | tous les modes |
| Halibut Cannon | HalibutCannon | damage | 1000 | 100 | tous les modes |
| Nanoblack Reaper | NanoblackReaper | damage | 36720 | 555 | tous les modes |
| Rusty Beacon Prototype | RustyBeaconPrototype | damage | 0 | 7 | tous les modes |
| Slime Puppet Staff | SlimePuppetStaff | damage | 0 | 10 | tous les modes |
| Soma Prime | SomaPrime | damage | 130 | 705 | tous les modes |
| THE LORDE | THELORDE | life | 2.5e+07 | 2.5e+06 | tous les modes |
| Temporal Umbrella | TemporalUmbrella | mana | 520 | 99 | tous les modes |
| Venusian Trident | VenusianTrident | damage | 108 | 1150 | tous les modes |
| Voidragon | Voidragon | damage | 73 | 1400 | tous les modes |

## Valeurs de Calamity 2.0.1.005 (Full Fandom seulement)

| Page | Classe | Champ | Wiki | Code actuel |
|---|---|---|---|---|
| Comet Quasher | CometQuasher | shootSpeed | 9 | - |
| Devil's Devastation | DevilsDevastation | shootSpeed | 28 | - |
| Forbidden Oathblade | ForbiddenOathblade | shootSpeed | 10 | - |
| Forgotten Apex Wand | ForgottenApexWand | shootSpeed | 12 | - |
| Herring Staff | HerringStaff | shootSpeed | 10 | - |
| Photoviscerator | Photoviscerator | useAnimation | 10 | - |
| Saros Possession | SarosPossession | shootSpeed | 10 | - |
| Seabound Staff | BrittleStarStaff | knockBack | 2 | - |
| Sirius | Sirius | shootSpeed | 10 | - |
| Stellar Striker | StellarStriker | shootSpeed | 12 | - |
| True Forbidden Oathblade | ExaltedOathblade | shootSpeed | 3 | - |
| Wulfrum Controller | WulfrumController | shootSpeed | 10 | - |

## Appliqué sans comparaison possible

| Page | Classe | Champ | Wiki |
|---|---|---|---|
| Adamantite Particle Accelerator | AdamantiteParticleAccelerator | useAnimation | 46 |
| Aero Dynamite | Skynamite | damage | 250 |
| Aetherflux Cannon | AetherfluxCannon | useAnimation | 36 |
| Belching Saxophone | BelchingSaxophone | damage | 32 |
| Biome Blade | TrueBiomeBlade | damage | 80 |
| Bonebreaker | Bonebreaker | damage | 60 |
| Broken Biome Blade | BrokenBiomeBlade | damage | 47 |
| Coldheart Icicle | ColdheartIcicle | damage | 1 |
| Coldheart Icicle | ColdheartIcicle | useAnimation | 27 |
| Death Whistle | DeathWhistle | damage | 140 |
| Eternity | Eternity | damage | 840 |
| Exoblade | Exoblade | useAnimation | 11 |
| Exotic Pheromones | ExoticPheromones | damage | 10 |
| Gael's Greatsword | GaelsGreatsword | damage | 780 |
| Galaxia | FourSeasonsGalaxia | damage | 800 |
| Geyser Shell | GeyserShell | damage | 19 |
| Heavenly Gale | HeavenlyGale | useAnimation | 11 |
| Nano Purge | NanoPurge | useAnimation | 20 |
| Oracle Headphones | OracleHeadphones | damage | 78 |
| Oracle Headphones | OracleHeadphones | useAnimation | 8 |
| Photoviscerator | Photoviscerator | useAnimation | 10 |
| Relic of Resilience | RelicOfResilience | useAnimation | 28 |
| Roxcalibur | Roxcalibur | useAnimation | 44 |
| Scorpio | Scorpio | useAnimation | 39 |
| Seashine Sword | SeashineSword | useAnimation | 19 |
| The Anomaly's Nanogun | TheAnomalysNanogun | useAnimation | 140 |
| True Biome Blade | OmegaBiomeBlade | damage | 400 |
| Valkyrie Ray | ValkyrieRay | useAnimation | 47 |
| Wulfrum Digging Turtle | WulfrumDiggingTurtle | damage | 200 |
| Wulfrum Lure | WulfrumLureItem | useAnimation | 7 |
