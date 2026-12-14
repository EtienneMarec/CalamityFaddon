using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityMod;
using CalamityMod.NPCs.AquaticScourge;
using CalamityMod.NPCs.AstrumDeus;
using CalamityMod.NPCs.Bumblebirb;
using CalamityMod.NPCs.CalClone;
using CalamityMod.NPCs.CeaselessVoid;
using CalamityMod.NPCs.Crabulon;
using CalamityMod.NPCs.Cryogen;
using CalamityMod.NPCs.DesertScourge;
using CalamityMod.NPCs.DevourerofGods;
using CalamityMod.NPCs.HiveMind;
using CalamityMod.NPCs.Perforator;
using CalamityMod.NPCs.ExoMechs.Apollo;
using CalamityMod.NPCs.ExoMechs.Ares;
using CalamityMod.NPCs.ExoMechs.Artemis;
using CalamityMod.NPCs.ExoMechs.Thanatos;
using CalamityMod.NPCs.SupremeCalamitas;
using CalamityMod.NPCs.PlaguebringerGoliath;
using CalamityMod.NPCs.Polterghast;
using CalamityMod.NPCs.ProfanedGuardians;
using CalamityMod.NPCs.Providence;
using CalamityMod.NPCs.Ravager;
using CalamityMod.NPCs.Signus;
using CalamityMod.NPCs.StormWeaver;
using CalamityMod.NPCs.Yharon;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// Wiki : Taming.txt — apprivoiser les boss sans les blesser : chaque boss a sa méthode ; réussie, il « paraît
    /// heureux », disparaît et laisse son butin. Blessé, il faut le laisser partir pour réessayer ; tué, il devient
    /// inapprivoisable jusqu'à ce que le Zoologist l'apaise (Soothing, un boss par jour). Superboss exclus.
    /// Méthodes des boss qui n'existent pas encore ou qui demandent du contenu absent : TODO dans <see cref="Entries"/>.
    /// L'état des combats vit sur le serveur (ou en solo) ; les événements vus seulement par un client arrivent par paquet.
    /// </summary>
    public class TamingSystem : ModSystem
    {
        /// <summary>Un boss apprivoisable : nom de la page, types de PNJ du combat (le premier porte le butin), objectif.</summary>
        public class Entry
        {
            public string Key;
            public int[] Types;
            public float Goal;
            /// <summary>0 avant le Hardmode, 1 Hardmode, 2 après le Moon Lord (prix de l'apaisement).</summary>
            public int Tier;
            /// <summary>PNJ qui peuvent porter le combat et le butin, par ordre de préférence (le premier type par défaut).</summary>
            public int[] Leads;
            /// <summary>
            /// Calme final (ticks, Calamity++) : la méthode réussie, le boss se bat encore ce temps-là avant d'être apprivoisé ;
            /// le toucher fait échouer, comme avant.
            /// </summary>
            public int Calm;
            public int Main => Types[0];
        }

        /// <summary>Combat en cours (oublié quand le boss disparaît).</summary>
        public class Fight
        {
            public bool Harmed;
            public float Progress;
            public float A, B, C;
            public bool Flag, WasDay;
            public readonly int[] Ints = new int[4];
            public readonly Dictionary<int, int> LastLife = new();
            public readonly HashSet<int> Seen = new();
            /// <summary>Dernière maison vue de chaque PNJ de ville (Brimstone Elemental).</summary>
            public readonly Dictionary<int, Point> Homes = new();
            public int ShownQuarter;
            /// <summary>Temps passé dans le calme final.</summary>
            public int CalmTicks;
            /// <summary>Tick de début du combat (Main.GameUpdateCount).</summary>
            public uint Started;
        }

        public static readonly List<Entry> Entries = new();
        private static readonly Dictionary<string, Entry> ByKey = new();
        private static readonly Dictionary<int, Entry> ByType = new();
        public static readonly Dictionary<string, Fight> Fights = new();
        /// <summary>Boss tués (inapprivoisables jusqu'à l'apaisement), sauvegardés avec le monde.</summary>
        public static readonly HashSet<string> Untamable = new();
        /// <summary>Boss déjà apprivoisés dans ce monde (Supreme Calamitas demande tous les autres).</summary>
        public static readonly HashSet<string> Tamed = new();
        public static bool SoothedToday;
        /// <summary>Tombes posées dans le donjon (Polterghast apparaît apprivoisé à 100).</summary>
        public static int DungeonGraves;
        private static readonly HashSet<string> InstantTame = new();
        /// <summary>Vrai pendant le butin d'un boss apprivoisé (ne pas le compter comme tué).</summary>
        public static bool TamingNow;

        public const int GravesGoal = 100;
        /// <summary>
        /// [validé 31/10] Après l'avoir apprivoisée, la Queen Bee ne revient pas avant une demi-journée (43 200 ticks,
        /// 12 minutes) : les abeilles encore là la refaisaient apparaître en boucle. Sauvegardé avec le monde.
        /// </summary>
        public const int QueenBeeRestTicks = 43200;
        public static int QueenBeeRest;
        public const string SupremeCalamitasKey = "Supreme Calamitas";

        /// <summary>Tous les boss apprivoisables sauf Supreme Calamitas sont apprivoisés dans ce monde.</summary>
        public static bool AllOthersTamed() => Entries.All(e => e.Key == SupremeCalamitasKey || Tamed.Contains(e.Key));

        /// <summary>Demande d'apprivoisement immédiat au prochain combat (Supreme Calamitas après un « alt-f4 »).</summary>
        public static void TameOnSpawn(string key) => InstantTame.Add(key);
        private const float NearDistance = 1600f;

        private static void Add(string key, float goal, int tier, params int[] types)
        {
            var e = new Entry { Key = key, Types = types, Goal = goal, Tier = tier };
            Entries.Add(e);
            ByKey[key] = e;
            foreach (int type in types)
                ByType[type] = e;
        }

        public override void PostSetupContent()
        {
            // Pré-Hardmode. « Lead the Wulfrum Excavator to 10 veins of naturally spawning ore » (Content/NPCs/WulfrumExcavator)
            Add(Content.NPCs.WulfrumExcavator.WulfrumExcavatorHead.TamingKey, 10, 0, ModContent.NPCType<Content.NPCs.WulfrumExcavator.WulfrumExcavatorHead>(),
                ModContent.NPCType<Content.NPCs.WulfrumExcavator.WulfrumExcavatorBody>(), ModContent.NPCType<Content.NPCs.WulfrumExcavator.WulfrumExcavatorTail>());
            // « Give the Inventors a Diamond Ring » (Content/NPCs/Inventors : InventorsDiamondRing)
            Add(Content.NPCs.Inventors.InventorsDiamondRing.Key, 1, 0, ModContent.NPCType<Content.NPCs.Inventors.JohnWulfrum>(),
                ModContent.NPCType<Content.NPCs.Inventors.JaneWulfrum>());
            // [choix, à valider] The Calamity (absente de la page Taming) : « Is that... me? » devant un Ogscule : en tenir un à
            // moins de 50 blocs, 30 s cumulées (Content/NPCs/UnstableCalamity/TheCalamity.cs)
            Add(Content.NPCs.UnstableCalamity.TheCalamity.TamingKey, 30, 0, ModContent.NPCType<Content.NPCs.UnstableCalamity.TheCalamity>());
            Add("King Slime", 300 * 60, 0, NPCID.KingSlime);
            // [choix] Acidsighter (absent de la page Taming) : le garder dans l'Océan propre (pas la Sulphurous Sea), 20 s cumulées
            Add(Content.NPCs.Acidsighter.Acidsighter.TamingKey, 20 * 60, 0, ModContent.NPCType<Content.NPCs.Acidsighter.Acidsighter>());
            // « Perform 70 laps around polyphemalus » (page Taming ; corrigé le 30/11, la ligne avait échappé au 20/11)
            Add(Content.NPCs.Polyphemalus.Polyphemalus.TamingKey, 70, 1, ModContent.NPCType<Content.NPCs.Polyphemalus.Polyphemalus>());
            // [choix] Grand Thunder Cnidrion (absent de la page Taming) : un Cnidrion craint l'eau ; le garder 15 s dans l'Océan
            Add(Content.NPCs.GrandThunderCnidrion.GrandThunderCnidrion.TamingKey, 15 * 60, 0, ModContent.NPCType<Content.NPCs.GrandThunderCnidrion.GrandThunderCnidrion>());
            // [choix, à valider] The Starborn Moth (absente de la page Taming) : « half fae » : elle absorbe 5 fées (critters)
            // relâchées à moins de 10 blocs d'elle (Content/NPCs/StarbornMoth)
            Add(Content.NPCs.StarbornMoth.StarbornMoth.TamingKey, Content.NPCs.StarbornMoth.StarbornMoth.TamingFairies, 2,
                ModContent.NPCType<Content.NPCs.StarbornMoth.StarbornMoth>());
            // [choix, à valider] Goozma (absent de la page Taming) : lui faire absorber 100 Gel jetées sur lui (dieu des slimes ;
            // après lui, les recettes n'ont plus besoin de Gel). Content/NPCs/Goozma/Goozma.cs
            Add(Content.NPCs.Goozma.GoozmaBoss.TamingKey, Content.NPCs.Goozma.GoozmaBoss.TamingGel, 0, ModContent.NPCType<Content.NPCs.Goozma.GoozmaBoss>(),
                ModContent.NPCType<Content.NPCs.Goozma.EbonmuckVassal>(), ModContent.NPCType<Content.NPCs.Goozma.AsgeliathVassal>(),
                ModContent.NPCType<Content.NPCs.Goozma.CrimglopVassal>(), ModContent.NPCType<Content.NPCs.Goozma.DivingoopVassal>());
            Add("Desert Scourge", 180, 0, ModContent.NPCType<DesertScourgeHead>(), ModContent.NPCType<DesertScourgeBody>(), ModContent.NPCType<DesertScourgeTail>());
            Add("Eye of Cthulhu", 30, 0, NPCID.EyeofCthulhu);
            Add("Crabulon", 1, 0, ModContent.NPCType<Crabulon>());
            // « Defeat Hypnos at chess » : Holographic Chessboard, mats en deux (Chess/ChessUI.cs)
            Add(Content.NPCs.Hypnos.XP00Hypnos.TamingKey, Chess.ChessSession.DefaultNeeded, 2, ModContent.NPCType<Content.NPCs.Hypnos.XP00Hypnos>(),
                ModContent.NPCType<Content.NPCs.Hypnos.HypnosPlug>(), ModContent.NPCType<Content.NPCs.Hypnos.AergiaNeuron>());
            // « Beat the Brain of Cthulhu at chess using the Holographic Chessboard » : 3 problèmes (Chess/ChessUI.cs)
            Add("Brain of Cthulhu", Chess.ChessSession.DefaultNeeded, 0, NPCID.BrainofCthulhu, NPCID.Creeper);
            Add("Eater of Worlds", 3, 0, NPCID.EaterofWorldsHead, NPCID.EaterofWorldsBody, NPCID.EaterofWorldsTail);
            Add("The Hive Mind", 100, 0, ModContent.NPCType<HiveMind>());
            Add("The Perforators", 50, 0, ModContent.NPCType<PerforatorHive>(),
                ModContent.NPCType<PerforatorHeadSmall>(), ModContent.NPCType<PerforatorBodySmall>(), ModContent.NPCType<PerforatorTailSmall>(),
                ModContent.NPCType<PerforatorHeadMedium>(), ModContent.NPCType<PerforatorBodyMedium>(), ModContent.NPCType<PerforatorTailMedium>(),
                ModContent.NPCType<PerforatorHeadLarge>(), ModContent.NPCType<PerforatorBodyLarge>(), ModContent.NPCType<PerforatorTailLarge>());
            // « Bring 100 bees into a hive biome » : elle apparaît apprivoisée (TamingBees)
            Add(TamingBees.Key, 1, 0, NPCID.QueenBee);
            // « Arm Wrestle the Old Man » : bras de fer (OldManWrestle), Skeletron apparaît apprivoisé
            Add(OldManWrestle.Key, 1, 0, NPCID.SkeletronHead, NPCID.SkeletronHand);
            // « Have both slime gods absorb 20 of their respective Blight Slime » ; le butin est sur le noyau
            Add(TamingGlobalNPC.SlimeGodKey, 20, 0, ModContent.NPCType<CalamityMod.NPCs.SlimeGod.SlimeGodCore>(),
                ModContent.NPCType<CalamityMod.NPCs.SlimeGod.EbonianPaladin>(), ModContent.NPCType<CalamityMod.NPCs.SlimeGod.CrimulanPaladin>(),
                ModContent.NPCType<CalamityMod.NPCs.SlimeGod.SplitEbonianPaladin>(), ModContent.NPCType<CalamityMod.NPCs.SlimeGod.SplitCrimulanPaladin>());
            Add("Wall of Flesh", 1, 0, NPCID.WallofFlesh, NPCID.WallofFleshEye);
            // Hardmode
            // « Perform 100 "true melee hits" on the Derellect with a Wrench » (Content/NPCs/Derellect : DerellectWrench)
            Add(Content.NPCs.Derellect.TheDerellect.TamingKey, 100, 1, ModContent.NPCType<Content.NPCs.Derellect.TheDerellect>(),
                ModContent.NPCType<Content.NPCs.Derellect.SignalDrone>());
            Add("Queen Slime", 100, 1, NPCID.QueenSlimeBoss);
            // [choix, à valider] Aetherial Guardian, Olistene (absente de la page Taming) : la « gardienne » de Caelus est
            // apaisée quand on s'abrite : 45 s cumulées dans une pièce fermée (logement valide) de Caelus pendant le combat
            Add(Content.NPCs.Olistene.Olistene.TamingKey, Content.NPCs.Olistene.Olistene.TamingSeconds * 60, 1,
                ModContent.NPCType<Content.NPCs.Olistene.Olistene>());
            Add("Cryogen", 180, 1, ModContent.NPCType<Cryogen>());
            // « Lead Pyrogen into the Surface Snow biome » (Content/NPCs/Pyrogen, boss inventé)
            Add("Pyrogen", 180, 1, ModContent.NPCType<Content.NPCs.Pyrogen.Pyrogen>());
            // [choix, à valider] Ionogen (absent de la page Taming) : l'emmener dans le Désert (air sec, plus de conduction)
            Add(Content.NPCs.Ionogen.Ionogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Ionogen.Ionogen>());
            // [choix, à valider] Scramodogen (absent de la page Taming) : le mener dans la Jungle en surface (le Cryogen vert)
            Add(Content.NPCs.Scramodogen.Scramodogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Scramodogen.Scramodogen>(),
                ModContent.NPCType<Content.NPCs.Scramodogen.ScramodogenShield>());
            // [choix, à valider] Supreme Cryogen (absent de la page Taming) : le mener dans l'Underworld (le dieu des Cryogen fond)
            Add(Content.NPCs.SupremeCryogen.SupremeCryogen.TamingKey, 180, 2, ModContent.NPCType<Content.NPCs.SupremeCryogen.SupremeCryogen>(),
                ModContent.NPCType<Content.NPCs.SupremeCryogen.SupremeCryogenShard>());
            // [choix, à valider] Garon (absent de la page Taming) : lui faire manger 10 Delicious Meat jetées sur lui (la viande
            // le calme déjà pendant le combat, page Garon). Content/NPCs/Garon/Garon.cs
            Add(Content.NPCs.Garon.Garon.TamingKey, Content.NPCs.Garon.Garon.TamingMeat, 2, ModContent.NPCType<Content.NPCs.Garon.Garon>());
            // [choix, à valider] Oxygen (absent de la page Taming) : le mener dans la forêt en surface (« air frais »)
            Add(Content.NPCs.Oxygen.Oxygen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Oxygen.Oxygen>());
            // [choix, à valider] Pathogen (absent de la page Taming) : rester près de la Nurse (« vaccin »)
            Add(Content.NPCs.Pathogen.Pathogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Pathogen.Pathogen>());
            // [choix, à valider] Carcinogen (absent de la page Taming) : le mener dans l'eau (éteindre les cigarettes)
            Add(Content.NPCs.Carcinogen.Carcinogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Carcinogen.Carcinogen>());
            // [choix, à valider] Phytogen (absent de la page Taming) : le laisser dévorer 10 ennemis de la peste sans le toucher
            Add(Content.NPCs.Phytogen.Phytogen.TamingKey, 10, 1, ModContent.NPCType<Content.NPCs.Phytogen.Phytogen>(),
                ModContent.NPCType<Content.NPCs.Phytogen.PhytogenRoot>());
            // [choix, à valider] Hydrogen (absent de la page Taming) : rester dans l'eau du Sunken Sea près de lui (« H2O »)
            Add(Content.NPCs.Hydrogen.Hydrogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Hydrogen.Hydrogen>());
            Add(Content.NPCs.Hydrogen.DihydrogenMonoxide.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Hydrogen.DihydrogenMonoxide>());
            // « Lure Cumulomenace into a heap of cloud blocks ten times when it is charging towards a player » (Cumulomenace.PostAI)
            Add(Content.NPCs.Cumulomenace.Cumulomenace.TamingKey, 10, 1, ModContent.NPCType<Content.NPCs.Cumulomenace.Cumulomenace>(),
                ModContent.NPCType<Content.NPCs.Cumulomenace.Raincloud>(), ModContent.NPCType<Content.NPCs.Cumulomenace.RaincloudAlt>());
            // [choix, à valider] Pandora (absente de la page Taming) : briser l'hypnose en musique : jouer 30 notes d'un
            // instrument (Harp, Bell, Ivy Guitar, Drum Set, Magical Harp) à moins de 40 blocs d'elle
            Add(Content.NPCs.Pandora.Pandora.TamingKey, 30, 1, ModContent.NPCType<Content.NPCs.Pandora.Pandora>(),
                ModContent.NPCType<Content.NPCs.Pandora.BabySkeletronHead>());
            // [choix, à valider] The Forbidden Lantern (absent de la page Taming) : « le faux dieu cherche un autre fidèle » :
            // tenir une torche à moins de 40 blocs de lui pendant 60 s
            Add(Content.NPCs.ForbiddenLantern.TheForbiddenLantern.TamingKey, 60 * 60, 1, ModContent.NPCType<Content.NPCs.ForbiddenLantern.TheForbiddenLantern>(),
                ModContent.NPCType<Content.NPCs.ForbiddenLantern.SunkenLantern>());
            // « Have five new Town NPCs move into the brimstone crag while the Brimstone Elemental is alive »
            Add("Brimstone Elemental", 5, 1, ModContent.NPCType<CalamityMod.NPCs.BrimstoneElemental.BrimstoneElemental>());
            Add("The Twins", 60 * 60, 1, NPCID.Retinazer, NPCID.Spazmatism);
            Add("The Destroyer", 5, 1, NPCID.TheDestroyer, NPCID.TheDestroyerBody, NPCID.TheDestroyerTail);
            Add("Skeletron Prime", 60 * 60, 1, NPCID.SkeletronPrime, NPCID.PrimeCannon, NPCID.PrimeSaw, NPCID.PrimeVice, NPCID.PrimeLaser);
            // « Spawn 100 goldfish and allow Leviathan to kill them » (Goldfish appelant Leviathan : TamingGlobalNPC.OnSpawn)
            Add(TamingGlobalNPC.LeviathanKey, 100, 1, ModContent.NPCType<CalamityMod.NPCs.Leviathan.Leviathan>(),
                ModContent.NPCType<CalamityMod.NPCs.Leviathan.Anahita>());
            Get(TamingGlobalNPC.LeviathanKey).Leads = new[] { ModContent.NPCType<CalamityMod.NPCs.Leviathan.Leviathan>(),
                ModContent.NPCType<CalamityMod.NPCs.Leviathan.Anahita>() };
            Add("Aquatic Scourge", 180, 1, ModContent.NPCType<AquaticScourgeHead>(), ModContent.NPCType<AquaticScourgeBody>(),
                ModContent.NPCType<AquaticScourgeBodyAlt>(), ModContent.NPCType<AquaticScourgeTail>());
            Add("Plantera", 180 * 60, 1, NPCID.Plantera);
            // « Hit a beach ball 50 times while Golem is alive. Beachball hits by Golem will count towards this total »
            Add("Golem", 50, 1, NPCID.Golem, NPCID.GolemHead, NPCID.GolemHeadFree, NPCID.GolemFistLeft, NPCID.GolemFistRight);
            Add("Calamitas", 60, 1, ModContent.NPCType<CalamitasClone>());
            Add("The Plaguebringer Goliath", 200, 1, ModContent.NPCType<PlaguebringerGoliath>());
            Add("Duke Fishron", 1, 1, NPCID.DukeFishron);
            Add("Empress of Light", 1, 1, NPCID.HallowBoss);
            Add("Ravager", 1, 1, ModContent.NPCType<RavagerBody>(), ModContent.NPCType<RavagerClawLeft>(), ModContent.NPCType<RavagerClawRight>(),
                ModContent.NPCType<RavagerLegLeft>(), ModContent.NPCType<RavagerLegRight>(), ModContent.NPCType<RavagerHead>());
            // « Use Draedon's Remote while Astrum Aureus is alive » (Content/Legacy/Items/SummonItems/DraedonsRemote.cs)
            Add("Astrum Aureus", 1, 1, ModContent.NPCType<CalamityMod.NPCs.AstrumAureus.AstrumAureus>());
            Add("Astrum Deus", 1, 1, ModContent.NPCType<AstrumDeusHead>(), ModContent.NPCType<AstrumDeusBody>(), ModContent.NPCType<AstrumDeusTail>());
            Add("The Dragonfolly", 1, 1, ModContent.NPCType<Dragonfolly>());
            Add("Lunatic Cultist", 1, 1, NPCID.CultistBoss);
            Add("Moon Lord", 1, 1, NPCID.MoonLordCore, NPCID.MoonLordHead, NPCID.MoonLordHand);
            // Après le Moon Lord. TODO : XP-00 Hypnos (inventé)
            // [choix, à valider] Unstable Calamity (absente de la page Taming) : « Lv wkdw... ph? » (« Is that... me? ») devant un
            // Ogscule : en tenir un à moins de 50 blocs, 30 s cumulées (Content/NPCs/UnstableCalamity)
            Add(Content.NPCs.UnstableCalamity.UnstableCalamity.TamingKey, 30, 2, ModContent.NPCType<Content.NPCs.UnstableCalamity.UnstableCalamity>());
            // « Give the Yharim Worm a True Tyrant's Ultisword » (Content/NPCs/YharimWorm : l'épée posée que la tête avale)
            Add(Content.NPCs.YharimWorm.YharimWormHead.TamingKey, 1, 2, ModContent.NPCType<Content.NPCs.YharimWorm.YharimWormHead>(),
                ModContent.NPCType<Content.NPCs.YharimWorm.YharimWormBody>(), ModContent.NPCType<Content.NPCs.YharimWorm.YharimWormTail>());
            // « Lead the Wall of Bronze to the opposite side of the world » (Content/NPCs/WallofBronze, boss inventé)
            Add(Content.NPCs.WallofBronze.TheWallofBronze.TamingKey, 1, 2, ModContent.NPCType<Content.NPCs.WallofBronze.TheWallofBronze>());
            Add("Profaned Guardians", 1, 2, ModContent.NPCType<ProfanedGuardianCommander>(), ModContent.NPCType<ProfanedGuardianDefender>(),
                ModContent.NPCType<ProfanedGuardianHealer>());
            Add("Providence, the Profaned Goddess", 4, 2, ModContent.NPCType<Providence>());
            Add("Ceaseless Void", 50, 2, ModContent.NPCType<CeaselessVoid>());
            // [choix, à valider] Profusion (absent de la page Taming) : « god of fungal beings » : il absorbe 50 Glowing
            // Mushrooms posés au sol près de lui (Content/NPCs/Profusion)
            Add(Content.NPCs.Profusion.Profusion.TamingKey, 50, 2, ModContent.NPCType<Content.NPCs.Profusion.Profusion>());
            // [choix, à valider] Mirage Mallah (absent de la page Taming) : esquiver 6 fois la frappe renforcée qui clôt
            // les Shadow Fists (Content/NPCs/MirageMallah)
            Add(Content.NPCs.MirageMallah.MirageMallah.TamingKey, 6, 1, ModContent.NPCType<Content.NPCs.MirageMallah.MirageMallah>());
            // [choix, à valider] Bizhaarim (absent de la page Taming) : « Fed me to the sharks » : 10 Shark Fins posées au
            // sol près de lui (Content/NPCs/Bizhaarim)
            Add(Content.NPCs.Bizhaarim.Bizhaarim.TamingKey, 10, 2, ModContent.NPCType<Content.NPCs.Bizhaarim.Bizhaarim>());
            // [choix, à valider] Ceasing Void (absent de la page Taming) : le faire percuter 20 murs à pleine course
            Add(Content.NPCs.CeasingVoid.CeasingVoid.TamingKey, 20, 2, ModContent.NPCType<Content.NPCs.CeasingVoid.CeasingVoid>());
            // [choix, à valider] Sigmund (absent de la page Taming) : rester 90 s à moins de 20 blocs sans le frapper
            Add(Content.NPCs.Sigmund.Sigmund.TamingKey, 90, 2, ModContent.NPCType<Content.NPCs.Sigmund.Sigmund>());
            // [choix, à valider] Devil of Vehemence (absente de la page Taming) : la toucher avec 5 Love Potions lancées
            // (« throwing a love potion at her will make her blush », page)
            Add(Content.NPCs.Vehemence.DevilofVehemence.TamingKey, 5, 2, ModContent.NPCType<Content.NPCs.Vehemence.DevilofVehemence>(),
                ModContent.NPCType<Content.NPCs.Vehemence.CalamityLantern>(), ModContent.NPCType<Content.NPCs.Vehemence.VehementImp>());
            Add("Storm Weaver", 10, 2, ModContent.NPCType<StormWeaverHead>(), ModContent.NPCType<StormWeaverBody>(), ModContent.NPCType<StormWeaverTail>());
            Add("Signus, Envoy of the Devourer", 8 * 60 * 60, 2, ModContent.NPCType<Signus>());
            Add("Polterghast", 1, 2, ModContent.NPCType<Polterghast>());
            Add("The Devourer of Gods", 150, 2, ModContent.NPCType<DevourerofGodsHead>(), ModContent.NPCType<DevourerofGodsBody>(), ModContent.NPCType<DevourerofGodsTail>());
            Add("Jungle Dragon, Yharon", 5 * 60 * 60, 2, ModContent.NPCType<Yharon>());
            // « File Draedons Taxes » : bouton du Tax Collector pendant le combat (TamingTaxCollector)
            Add("The Fabricational Quartet", 1, 2, ModContent.NPCType<ThanatosHead>(), ModContent.NPCType<AresBody>(), ModContent.NPCType<Apollo>(),
                ModContent.NPCType<Artemis>(), ModContent.NPCType<ThanatosBody1>(), ModContent.NPCType<ThanatosBody2>(), ModContent.NPCType<ThanatosTail>(),
                ModContent.NPCType<AresLaserCannon>(), ModContent.NPCType<AresTeslaCannon>(), ModContent.NPCType<AresPlasmaFlamethrower>(),
                ModContent.NPCType<AresGaussNuke>());
            Get("The Fabricational Quartet").Leads = new[] { ModContent.NPCType<ThanatosHead>(), ModContent.NPCType<AresBody>(), ModContent.NPCType<Apollo>() };
            // « Tame all previous bosses, and then press alt-f4 once Calamitas is at 5% HP » : progrès = vie perdue (en %)
            Add(SupremeCalamitasKey, 100, 2, ModContent.NPCType<SupremeCalamitas>(), ModContent.NPCType<SupremeCataclysm>(),
                ModContent.NPCType<SupremeCatastrophe>(), ModContent.NPCType<SepulcherHead>(), ModContent.NPCType<SepulcherBody>(),
                ModContent.NPCType<SepulcherTail>(), ModContent.NPCType<SepulcherArm>(), ModContent.NPCType<SoulSeekerSupreme>(),
                ModContent.NPCType<BrimstoneHeart>());
            ApplyBalance();
        }

        private class BalanceFile
        {
            public Dictionary<string, float> Goals { get; set; } = new();
            public bool HungaryDelight { get; set; }
            public bool EaterDistinctFoods { get; set; }
            /// <summary>Calme final en secondes, par boss.</summary>
            public Dictionary<string, int> Calm { get; set; } = new();
            public int ChessMateInTwo { get; set; }
            public int ChessMissPenalty { get; set; }
            public int TaxGap { get; set; }
            public int WallGuideDelay { get; set; }
            public int BrimstoneTownCheck { get; set; } = 5;
            public int SkeletronFightGap { get; set; } = 30;
            public int QueenBeeGoal { get; set; } = 100;
            public bool QueenBeeHiveOnly { get; set; }
            public bool SlimeGodBothBlights { get; set; }
            public WrestleBalance Wrestle { get; set; } = new();
            public int TwinsResetSeconds { get; set; } = 1;
            public bool TwinsEnrage { get; set; }
        }

        private class WrestleBalance
        {
            public int Pull { get; set; } = 1;
            public float Zone { get; set; } = 0.1f;
            public float Speed { get; set; } = 1f;
            public float MaxSpeed { get; set; } = 2f;
        }

        /// <summary>Calamity++ : objectifs de Balance/taming.json (King Slime : 3 min au lieu de 5).</summary>
        private void ApplyBalance()
        {
            HungaryDelight = false;
            EaterDistinctFoods = false;
            ChessMateInTwo = ChessMissPenalty = TaxGap = WallGuideDelay = 0;
            SlimeGodBothBlights = false;
            WrestlePull = 1;
            WrestleZone = 0.1f;
            WrestleSpeed = 1f;
            WrestleMaxSpeed = 2f;
            BrimstoneTownCheck = 5;
            TamingBees.Goal = 100;
            TamingBees.HiveOnly = false;
            TwinsResetTicks = 60;
            TwinsEnrage = false;
            if (!Config.FandomMode.IsPlus || !Mod.FileExists("Balance/taming.json"))
                return;
            var balance = System.Text.Json.JsonSerializer.Deserialize<BalanceFile>(Mod.GetFileBytes("Balance/taming.json"),
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            foreach (var (key, goal) in balance.Goals)
                if (Get(key) is { } e)
                    e.Goal = goal;
            HungaryDelight = balance.HungaryDelight;
            EaterDistinctFoods = balance.EaterDistinctFoods;
            foreach (var (key, seconds) in balance.Calm)
                if (Get(key) is { } e)
                    e.Calm = seconds * 60;
            ChessMateInTwo = balance.ChessMateInTwo;
            ChessMissPenalty = balance.ChessMissPenalty;
            TaxGap = balance.TaxGap;
            WallGuideDelay = balance.WallGuideDelay;
            BrimstoneTownCheck = balance.BrimstoneTownCheck;
            SkeletronFightGap = balance.SkeletronFightGap;
            SlimeGodBothBlights = balance.SlimeGodBothBlights;
            WrestlePull = balance.Wrestle.Pull;
            WrestleZone = balance.Wrestle.Zone;
            WrestleSpeed = balance.Wrestle.Speed;
            WrestleMaxSpeed = balance.Wrestle.MaxSpeed;
            TwinsResetTicks = balance.TwinsResetSeconds * 60;
            TwinsEnrage = balance.TwinsEnrage;
            TamingBees.Goal = balance.QueenBeeGoal;
            TamingBees.HiveOnly = balance.QueenBeeHiveOnly;
        }

        public override void Unload()
        {
            Entries.Clear();
            ByKey.Clear();
            ByType.Clear();
            Fights.Clear();
        }

        public static Entry Get(string key) => ByKey.TryGetValue(key, out var e) ? e : null;

        public static Entry EntryOf(int npcType) => ByType.TryGetValue(npcType, out var e) ? e : null;

        public static NPC FindMain(Entry e)
        {
            foreach (int lead in e.Leads ?? new[] { e.Main })
                foreach (var n in Terraria.Main.ActiveNPCs)
                    if (n.type == lead && !TamingLeave.IsLeaving(n))
                        return n;
            return null;
        }

        /// <summary>Combat apprivoisable en cours pour ce boss (null sinon).</summary>
        public static Fight Active(string key) =>
            Fights.TryGetValue(key, out var f) && !f.Harmed && !Untamable.Contains(key) ? f : null;

        public override void ClearWorld()
        {
            Fights.Clear();
            Untamable.Clear();
            Tamed.Clear();
            InstantTame.Clear();
            SoothedToday = false;
            DungeonGraves = 0;
            QueenBeeRest = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["tamingQueenBeeRest"] = QueenBeeRest;
            tag["tamingUntamable"] = Untamable.ToList();
            tag["tamingSoothedToday"] = SoothedToday;
            tag["tamingGraves"] = DungeonGraves;
            tag["tamingTamed"] = Tamed.ToList();
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Untamable.Clear();
            foreach (string key in tag.GetList<string>("tamingUntamable"))
                Untamable.Add(key);
            SoothedToday = tag.GetBool("tamingSoothedToday");
            DungeonGraves = tag.GetInt("tamingGraves");
            QueenBeeRest = tag.GetInt("tamingQueenBeeRest");
            Tamed.Clear();
            foreach (string key in tag.GetList<string>("tamingTamed"))
                Tamed.Add(key);
        }

        // La liste sert à la boutique du Zoologist, côté client
        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(SoothedToday);
            writer.Write(QueenBeeRest);
            writer.Write(Untamable.Count);
            foreach (string key in Untamable)
                writer.Write(key);
        }

        public override void NetReceive(BinaryReader reader)
        {
            SoothedToday = reader.ReadBoolean();
            QueenBeeRest = reader.ReadInt32();
            Untamable.Clear();
            int count = reader.ReadInt32();
            for (int i = 0; i < count; i++)
                Untamable.Add(reader.ReadString());
        }

        private static bool wasDay;

        public override void PostUpdateWorld()
        {
            // Repos de la Queen Bee (serveur ou solo ; les clients reçoivent la valeur avec les données du monde)
            if (QueenBeeRest > 0)
                QueenBeeRest--;
            // « Only one boss can be soothed per day » : remis à zéro à l'aube
            if (Terraria.Main.dayTime && !wasDay && SoothedToday)
            {
                SoothedToday = false;
                SyncWorld();
            }
            wasDay = Terraria.Main.dayTime;
        }

        private static void SyncWorld()
        {
            if (Terraria.Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        // ---------- événements ----------

        private enum Packet : byte { Progress, Hurt, Soothe, Tamed, Grave, Chess, Wrestle, Wrestling, OldManGame, Stare }

        /// <summary>The Twins : yeux sous le curseur de ce client (bit 0 Retinazer, bit 1 Spazmatism), envoyés au serveur.</summary>
        public static void ReportStare(byte mask)
        {
            if (Terraria.Main.netMode == NetmodeID.MultiplayerClient)
            {
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)Packet.Stare);
                p.Write(mask);
                p.Send();
            }
            else
                TwinStare.Set(Terraria.Main.myPlayer, mask);
        }

        /// <summary>The Twins : ticks sans regarder un œil avant que son compteur reparte de zéro (1 s ; Calamity++ : 3 s).</summary>
        public static int TwinsResetTicks = 60;
        /// <summary>The Twins, Calamity++ : le premier œil regardé jusqu'au bout devient enragé.</summary>
        public static bool TwinsEnrage;

        /// <summary>Progrès vu par ce client (nourriture, chat, ruée...) : appliqué ici en solo, envoyé au serveur sinon.</summary>
        public static void Report(string key, float amount)
        {
            if (Terraria.Main.netMode == NetmodeID.MultiplayerClient)
            {
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)Packet.Progress);
                p.Write(key);
                p.Write(amount);
                p.Send();
            }
            else
                AddProgress(key, amount, Terraria.Main.myPlayer);
        }

        /// <summary>
        /// Crabulon : « Consume a Yharic Delight while Crabulon is passive right after spawning ». [validé 31/10] Pendant
        /// les 5 premières secondes du combat (sa phase calme de Calamity ne dure que 1 à 2 s, trop court).
        /// Full Fandom (03/12) : aussi pendant toute sa phase passive (page Crabulon, Behavior).
        /// </summary>
        public const int CrabulonWindow = 5 * 60;

        /// <summary>Calamity++ (Balance/taming.json) : le Traveling Merchant donne un Yharic Delight à « Yo, I'm Hungary !! ».</summary>
        public static bool HungaryDelight;

        /// <summary>Calamity++ (Balance/taming.json) : l'Eater of Worlds demande 3 aliments différents.</summary>
        public static bool EaterDistinctFoods;

        /// <summary>
        /// Calamity++ (Balance/taming.json, décisions du 31/10) : derniers problèmes d'échecs en mats en deux (Brain of
        /// Cthulhu), problèmes résolus perdus par mauvais coup, secondes entre deux taxes (Fabricational Quartet), secondes
        /// sans retour du Guide après l'invocation du Wall of Flesh, secondes entre deux arrivées de PNJ (Brimstone Elemental).
        /// </summary>
        public static int ChessMateInTwo, ChessMissPenalty, TaxGap, WallGuideDelay, BrimstoneTownCheck = 5;

        /// <summary>[choix 08/12, à valider] Calamity++ : les deux sortes de Blight Slime viennent dans n'importe quel biome du
        /// mal pendant le Slime God (avant le Hardmode, un monde n'a qu'un seul mal).</summary>
        public static bool SlimeGodBothBlights;

        /// <summary>Bras de fer de l'Old Man (OldManWrestle.cs) : recul par demi-seconde, demi-largeur de la zone, vitesse
        /// du cran (×1/60 par tick). [validé 08/12] Plus dur en Calamity++.</summary>
        public static int WrestlePull = 1;
        public static float WrestleZone = 0.1f, WrestleSpeed = 1f, WrestleMaxSpeed = 2f;

        /// <param name="player">Joueur à prévenir quand le geste ne compte pas (Crabulon), -1 sinon.</param>
        public static void AddProgress(string key, float amount, int player = -1)
        {
            if (Active(key) is not Fight f)
            {
                if (key == "Crabulon")
                    Tell(player, Untamable.Contains(key) ? "Untamable" : Fights.TryGetValue(key, out var hurt) && hurt.Harmed ? "Harmed" : "NoFight", key);
                return;
            }
            uint age = Terraria.Main.GameUpdateCount - f.Started;
            // Full Fandom : toute la phase passive de Crabulon compte aussi (Common/NPCs/CrabulonPassive.cs)
            if (key == "Crabulon" && age > CrabulonWindow && !Common.NPCs.CrabulonPassive.AnyPassive())
            {
                Tell(player, "TooLate", key, age / 60f, CrabulonWindow / 60);
                return;
            }
            f.Progress += amount;
        }

        /// <summary>Explique à un joueur pourquoi son geste n'a pas compté (Mods.CalamityFandom.Taming.Why.*).</summary>
        private static void Tell(int player, string why, params object[] args)
        {
            if (player < 0 || player >= Terraria.Main.maxPlayers)
                return;
            string key = "Mods.CalamityFandom.Taming.Why." + why;
            if (Terraria.Main.netMode == NetmodeID.Server)
                ChatHelper.SendChatMessageToClient(NetworkText.FromKey(key, args), Color.LightPink, player);
            else
                Terraria.Main.NewText(Language.GetTextValue(key, args), Color.LightPink);
        }

        /// <summary>Le joueur a été touché : remet à zéro les méthodes « sans prendre de dégâts » (Signus, Yharon).</summary>
        public static void ReportHurt()
        {
            if (Terraria.Main.netMode == NetmodeID.MultiplayerClient)
            {
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)Packet.Hurt);
                p.Send();
            }
            else
                Hurt();
        }

        private static void Hurt()
        {
            foreach (string key in new[] { "Signus, Envoy of the Devourer", "Jungle Dragon, Yharon" })
                if (Active(key) is Fight f)
                    f.Progress = 0;
        }

        public static void ReportGrave(int player)
        {
            if (Terraria.Main.netMode == NetmodeID.MultiplayerClient)
            {
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)Packet.Grave);
                p.Send();
            }
            else
                Grave(player);
        }

        private static void Grave(int player)
        {
            const string key = "Polterghast";
            var e = Get(key);
            if (e == null || Untamable.Contains(key) || FindMain(e) != null)
                return;
            if (++DungeonGraves < GravesGoal)
                return;
            DungeonGraves = 0;
            InstantTame.Add(key);
            NPC.SpawnOnPlayer(player, e.Main);
        }

        /// <summary>Bras de fer gagné contre l'Old Man : Skeletron apparaît et est apprivoisé aussitôt.</summary>
        public static void ReportArmWrestleWon()
        {
            if (Terraria.Main.netMode == NetmodeID.MultiplayerClient)
            {
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)Packet.Wrestle);
                p.Send();
            }
            else
                ArmWrestleWon(Terraria.Main.myPlayer);
        }

        private static void ArmWrestleWon(int player)
        {
            var e = Get(OldManWrestle.Key);
            if (e == null || Untamable.Contains(e.Key) || FindMain(e) != null)
                return;
            // [validé 31/10] Calamity++ : le bras de fer n'est que le premier des trois mini-jeux (Skeletron arrive, puis
            // bonneteau et Simon, 30 s de combat entre chacun) ; sinon il est apprivoisé aussitôt, comme le dit la page
            if (e.Goal > 1)
                skeletronWrestler = player;
            else
                InstantTame.Add(e.Key);
            // Comme la malédiction de l'Old Man : il disparaît, la tête de Skeletron apparaît à sa place
            NPC.SpawnSkeletron(player);
        }

        /// <summary>Joueur qui vient de gagner le bras de fer (le combat de Skeletron qui suit commence à 1 mini-jeu sur 3).</summary>
        private static int skeletronWrestler = -1;

        /// <summary>Secondes de combat entre deux mini-jeux de l'Old Man (Calamity++).</summary>
        public static int SkeletronFightGap = 30;

        /// <summary>Le serveur (ou le solo) ouvre le mini-jeu suivant chez ce joueur, pendant le combat contre Skeletron.</summary>
        public static void OpenOldManGame(int player, int kind)
        {
            if (Terraria.Main.netMode == NetmodeID.Server)
            {
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)Packet.OldManGame);
                p.Write((byte)kind);
                p.Send(player);
            }
            else
                WrestleUISystem.Open(kind, duringFight: true);
        }

        /// <summary>Résultat d'un mini-jeu pendant le combat (gagné : un de plus ; perdu : il reviendra 30 s plus tard).</summary>
        public static void ReportOldManGame(bool won)
        {
            if (Terraria.Main.netMode == NetmodeID.MultiplayerClient)
            {
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)Packet.OldManGame);
                p.Write(won);
                p.Send();
            }
            else
                OldManGameResult(won);
        }

        private static void OldManGameResult(bool won)
        {
            if (Active(OldManWrestle.Key) is not Fight f)
                return;
            f.Flag = false;
            f.A = 0f;
            if (won)
                f.Progress += 1f;
            // Retour du 08/12 : les temps de combat alternent Skeletron avec ses bras et sa tête seule (bras qui partent
            // après un jeu sur deux, puis reviennent) ; venu par la malédiction : tête+bras, tête, tête+bras, tête (calme)
            f.Ints[1]++;
            SkeletronHands(f, f.Ints[1] % 2 == 0);
        }

        private static void SpawnHand(NPC head, Fight f, float side, float ai3, float timer, bool extra = false)
        {
            int i = NPC.NewNPC(head.GetSource_FromAI(), (int)head.Center.X, (int)head.Center.Y, NPCID.SkeletronHand, head.whoAmI);
            if (i >= Terraria.Main.maxNPCs)
                return;
            NPC hand = Terraria.Main.npc[i];
            f.LastLife.Remove(i);
            hand.ai[0] = side;
            hand.ai[1] = head.whoAmI;
            hand.ai[3] = ai3;
            hand.Calamity().newAI[2] = timer;
            if (extra)
                hand.Calamity().newAI[0] = -1f;
            hand.target = head.target;
            hand.netUpdate = true;
        }

        /// <summary>Fait partir (sans les tuer : pas de butin, pas de « coup ») ou revenir les deux mains de Skeletron.</summary>
        private static void SkeletronHands(Fight f, bool present)
        {
            NPC head = Terraria.Main.npc.FirstOrDefault(n => n.active && n.type == NPCID.SkeletronHead);
            if (head == null)
                return;
            bool any = false;
            foreach (var hand in Terraria.Main.ActiveNPCs)
            {
                if (hand.type != NPCID.SkeletronHand)
                    continue;
                any = true;
                if (present)
                    continue;
                for (int d = 0; d < 20; d++)
                    Dust.NewDust(hand.position, hand.width, hand.height, DustID.Smoke, 0f, 0f, 100, default, 1.5f);
                hand.active = false;
                hand.netUpdate = true;
                f.LastLife.Remove(hand.whoAmI);
                if (Terraria.Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: hand.whoAmI);
            }
            if (!present || any)
                return;
            // Comme Calamity (NPCs/VanillaNPCAIOverrides/Bosses/SkeletronAI.cs, SpawnHands) : une main de chaque côté ;
            // [validé 08/12] en Death (ou Boss Rush), deux de plus aux attaques décalées, soit 4 mains
            bool death = CalamityMod.World.CalamityWorld.death || CalamityMod.Events.BossRushEvent.BossRushActive;
            float reach = death ? 1.3f : 1f;
            SpawnHand(head, f, -reach, 0f, 0f);
            SpawnHand(head, f, reach, 150f, 150f);
            if (death)
            {
                SpawnHand(head, f, -1.3f, 0f, 0f, extra: true);
                SpawnHand(head, f, 1.3f, 150f, 150f, extra: true);
            }
            SoundEngine.PlaySound(SoundID.ForceRoar, head.Center);
        }

        /// <summary>[validé 31/10] Bras de fer en cours : le monde est figé comme pendant une partie d'échecs.</summary>
        public static void ReportWrestling(bool on)
        {
            Terraria.Main.LocalPlayer.GetModPlayer<Chess.ChessPlayer>().Wrestling = on;
            if (Terraria.Main.netMode != NetmodeID.MultiplayerClient)
                return;
            var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
            p.Write((byte)Packet.Wrestling);
            p.Write(on);
            p.Send();
        }

        /// <summary>
        /// Le joueur commence ou finit une partie d'échecs face à un PNJ, à la table posée en <paramref name="table"/> :
        /// le monde est figé pendant la partie, et tous les joueurs doivent le savoir (Chess/ChessScene.cs).
        /// </summary>
        public static void ReportChess(bool open, Vector2 table = default, int preAge = 0, int opponent = -1, float reach = 0f)
        {
            Chess.ChessScene.Set(Terraria.Main.myPlayer, open, table, preAge, opponent, reach);
            if (Terraria.Main.netMode != NetmodeID.MultiplayerClient)
                return;
            var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
            p.Write((byte)Packet.Chess);
            WriteChess(p, open, table, preAge, opponent, reach);
            p.Send();
        }

        private static void WriteChess(ModPacket p, bool open, Vector2 table, int preAge, int opponent, float reach)
        {
            p.Write(open);
            p.WriteVector2(table);
            p.Write((short)preAge);
            p.Write((short)opponent);
            p.Write(reach);
        }

        public static void ReportSoothe(string key)
        {
            if (Terraria.Main.netMode == NetmodeID.MultiplayerClient)
            {
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)Packet.Soothe);
                p.Write(key);
                p.Send();
            }
            else
                Soothe(key);
        }

        private static void Soothe(string key)
        {
            if (SoothedToday || !Untamable.Remove(key))
                return;
            SoothedToday = true;
            Announce("Mods.CalamityFandom.Taming.Soothed", key);
            SyncWorld();
        }

        public static void HandlePacket(BinaryReader reader, int whoAmI)
        {
            var type = (Packet)reader.ReadByte();
            switch (type)
            {
                case Packet.Stare:
                    byte mask = reader.ReadByte();
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        TwinStare.Set(whoAmI, mask);
                    break;
                case Packet.Progress:
                    string key = reader.ReadString();
                    float amount = reader.ReadSingle();
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        AddProgress(key, amount, whoAmI);
                    break;
                case Packet.Hurt:
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        Hurt();
                    break;
                case Packet.Soothe:
                    string soothed = reader.ReadString();
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        Soothe(soothed);
                    break;
                case Packet.Grave:
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        Grave(whoAmI);
                    break;
                case Packet.Wrestle:
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        ArmWrestleWon(whoAmI);
                    break;
                case Packet.OldManGame:
                    // Serveur -> client : mini-jeu à ouvrir ; client -> serveur : résultat
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        OldManGameResult(reader.ReadBoolean());
                    else
                        WrestleUISystem.Open(reader.ReadByte(), duringFight: true);
                    break;
                case Packet.Wrestling:
                    // Client -> serveur : (en cours) ; serveur -> autres clients : + joueur
                    bool wrestling = reader.ReadBoolean();
                    int wrestler = Terraria.Main.netMode == NetmodeID.Server ? whoAmI : reader.ReadByte();
                    Terraria.Main.player[wrestler].GetModPlayer<Chess.ChessPlayer>().Wrestling = wrestling;
                    if (Terraria.Main.netMode == NetmodeID.Server)
                    {
                        var forward = ModContent.GetInstance<CalamityFandom>().GetPacket();
                        forward.Write((byte)Packet.Wrestling);
                        forward.Write(wrestling);
                        forward.Write((byte)wrestler);
                        forward.Send(-1, wrestler);
                    }
                    break;
                case Packet.Chess:
                    // Client -> serveur : (ouvert, table, avance, adversaire, recul) ; serveur -> autres clients : + joueur
                    bool open = reader.ReadBoolean();
                    Vector2 table = reader.ReadVector2();
                    int preAge = reader.ReadInt16(), opponent = reader.ReadInt16();
                    float reach = reader.ReadSingle();
                    int who = Terraria.Main.netMode == NetmodeID.Server ? whoAmI : reader.ReadByte();
                    Chess.ChessScene.Set(who, open, table, preAge, opponent, reach);
                    if (Terraria.Main.netMode == NetmodeID.Server)
                    {
                        var forward = ModContent.GetInstance<CalamityFandom>().GetPacket();
                        forward.Write((byte)Packet.Chess);
                        WriteChess(forward, open, table, preAge, opponent, reach);
                        forward.Write((byte)who);
                        forward.Send(-1, who);
                    }
                    break;
                case Packet.Tamed:
                    HappyEffects(reader.ReadVector2());
                    for (int count = reader.ReadInt16(), i = 0; i < count; i++)
                        TamingLeave.Receive(reader.ReadInt16(), reader.ReadInt32());
                    break;
            }
        }

        private static void Announce(string textKey, string boss)
        {
            if (Terraria.Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(textKey, boss), Color.HotPink);
            else
                Terraria.Main.NewText(Language.GetTextValue(textKey, boss), Color.HotPink);
        }

        // ---------- combats ----------

        public override void PostUpdateNPCs()
        {
            if (Terraria.Main.netMode == NetmodeID.MultiplayerClient)
                return;
            CultistRitual();
            HiveBees();
            foreach (var e in Entries)
            {
                NPC npc = FindMain(e);
                if (npc == null)
                {
                    if (Fights.Remove(e.Key) && e.Key == SupremeCalamitasKey)
                        SupremeCalamitasQuit.Forget();
                    continue;
                }
                if (!Fights.TryGetValue(e.Key, out var f))
                {
                    Fights[e.Key] = f = new Fight { WasDay = Terraria.Main.dayTime, Started = Terraria.Main.GameUpdateCount };
                    // Empress of Light : invoquée à l'aube (première heure du jour)
                    f.Flag = e.Key == "Empress of Light" && Terraria.Main.dayTime && Terraria.Main.time < 3600;
                    if (InstantTame.Remove(e.Key))
                        f.Progress = e.Goal;
                    // Bras de fer gagné (Calamity++) : premier mini-jeu fait, 30 s de combat avant le suivant
                    if (e.Key == OldManWrestle.Key && skeletronWrestler >= 0)
                    {
                        f.Progress = 1f;
                        f.Ints[0] = skeletronWrestler;
                        skeletronWrestler = -1;
                    }
                }
                if (Untamable.Contains(e.Key))
                    continue;
                CheckHarm(e, f);
                if (f.Harmed)
                    continue;
                TamingMethods.Tick(e, f, npc);
                ShowProgress(e, f, npc);
                if (f.Progress < e.Goal)
                    continue;
                if (f.CalmTicks < e.Calm)
                {
                    // Calme final : le boss se bat encore, il ne faut toujours pas le toucher ; [validé 08/12] sans message,
                    // comme si le combat continuait
                    f.CalmTicks++;
                    continue;
                }
                Tame(e, npc);
            }
        }

        /// <summary>
        /// Queen Bee : 100 abeilles autour d'un joueur dans une ruche. Sans combat, elle apparaît apprivoisée ; pendant un
        /// combat où elle n'a pas été blessée (ses abeilles comptent), elle est apprivoisée aussitôt.
        /// </summary>
        private static void HiveBees()
        {
            var e = Get(TamingBees.Key);
            if (e == null || Terraria.Main.GameUpdateCount % 30 != 0 || Untamable.Contains(e.Key) || InstantTame.Contains(e.Key)
                || QueenBeeRest > 0)
                return;
            NPC queen = FindMain(e);
            if (queen != null && Active(e.Key) == null)
                return;
            foreach (var p in Terraria.Main.ActivePlayers)
            {
                if (TamingBees.CountAround(p) < TamingBees.Goal)
                    continue;
                if (queen != null)
                    Fights[e.Key].Progress = e.Goal;
                else
                {
                    // [validé 31/10] Elle apparaît sur le joueur, au milieu de la ruche et de ses abeilles : son butin y tombe
                    InstantTame.Add(e.Key);
                    int queenIndex = NPC.NewNPC(NPC.GetBossSpawnSource(p.whoAmI), (int)p.Center.X, (int)p.Center.Y, e.Main);
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: queenIndex);
                }
                return;
            }
        }

        /// <summary>
        /// « Wear the Cultist set, and walk in between the two Lunatic Devotees. This will cause the Lunatic Cultist to
        /// appear, and instantly be tamed » : Lunar Cultist Hood et Robe (armure ou apparence) et passer entre les deux
        /// dévots du rituel, à l'entrée du donjon.
        /// </summary>
        private static void CultistRitual()
        {
            const string key = "Lunatic Cultist";
            var e = Get(key);
            if (e == null || Untamable.Contains(key) || InstantTame.Contains(key) || FindMain(e) != null)
                return;
            NPC left = null, right = null;
            foreach (var n in Terraria.Main.ActiveNPCs)
            {
                if (n.type != NPCID.CultistDevote)
                    continue;
                if (left == null || n.Center.X < left.Center.X)
                    left = n;
                if (right == null || n.Center.X > right.Center.X)
                    right = n;
            }
            if (left == null || left == right)
                return;
            foreach (var p in Terraria.Main.ActivePlayers)
            {
                bool hood = p.armor[0].type == ItemID.BlueLunaticHood || p.armor[10].type == ItemID.BlueLunaticHood;
                bool robe = p.armor[1].type == ItemID.BlueLunaticRobe || p.armor[11].type == ItemID.BlueLunaticRobe;
                if (p.dead || !hood || !robe || p.Center.X < left.Center.X || p.Center.X > right.Center.X
                    || System.Math.Abs(p.Center.Y - left.Center.Y) > 160f)
                    continue;
                InstantTame.Add(key);
                int boss = NPC.NewNPC(NPC.GetBossSpawnSource(p.whoAmI), (int)(left.Center.X + right.Center.X) / 2, (int)left.Center.Y - 120, e.Main);
                if (Terraria.Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: boss);
                return;
            }
        }

        /// <summary>
        /// « The player cannot harm the boss » : toute perte de PV d'un PNJ du combat (coup, debuff) compte. Les étoiles
        /// filantes (Astrum Deus) et les rochers (Ceaseless Void) des méthodes ne touchent pas le boss (TamingGlobalProjectile).
        /// </summary>
        private static void CheckHarm(Entry e, Fight f)
        {
            foreach (var n in Terraria.Main.ActiveNPCs)
            {
                if (!e.Types.Contains(n.type) || TamingLeave.IsLeaving(n))
                    continue;
                if (f.LastLife.TryGetValue(n.whoAmI, out int last) && n.life < last)
                {
                    f.Harmed = true;
                    if (e.Key == SupremeCalamitasKey)
                        SupremeCalamitasQuit.Forget();
                    return;
                }
                f.LastLife[n.whoAmI] = n.life;
            }
        }

        private static void ShowProgress(Entry e, Fight f, NPC npc)
        {
            int quarter = (int)(Math.Clamp(f.Progress / e.Goal, 0f, 1f) * 4f);
            if (quarter <= f.ShownQuarter || quarter >= 4)
                return;
            f.ShownQuarter = quarter;
            CombatText.NewText(npc.Hitbox, Color.HotPink, $"♥ {quarter * 25}%", true);
        }

        /// <summary>Le boss paraît heureux, disparaît et laisse son butin (compte comme vaincu pour la progression).</summary>
        public static void Tame(Entry e, NPC npc)
        {
            Fights.Remove(e.Key);
            Tamed.Add(e.Key);
            if (e.Key == TamingBees.Key)
            {
                QueenBeeRest = QueenBeeRestTicks;
                SyncWorld();
            }
            Vector2 pos = npc.Center;
            // [validé 31/10] Le boss et ses morceaux repartent avec leur animation d'abandon (TamingLeave), sans le
            // message « ... is no longer after you » de Boss Checklist
            var departing = new List<NPC> { npc };
            foreach (var n in Terraria.Main.ActiveNPCs)
                if (n.whoAmI != npc.whoAmI && Belongs(e, n, npc))
                    departing.Add(n);
            if (e.Key == "Eater of Worlds")
                npc.boss = true;
            TamingNow = true;
            try
            {
                npc.NPCLoot();
            }
            finally
            {
                TamingNow = false;
            }
            foreach (var n in departing)
                TamingLeave.Start(n);
            Announce("Mods.CalamityFandom.Taming.Tamed", e.Key);
            if (Terraria.Main.netMode == NetmodeID.Server)
            {
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)Packet.Tamed);
                p.WriteVector2(pos);
                p.Write((short)departing.Count);
                foreach (var n in departing)
                {
                    p.Write((short)n.whoAmI);
                    p.Write(n.type);
                }
                p.Send();
            }
            else
                HappyEffects(pos);
        }

        // Tout ce qui appartient au combat : types de l'entrée, segments, membres du Moon Lord, Estranged Sons
        private static bool Belongs(Entry e, NPC n, NPC main) =>
            e.Types.Contains(n.type) || n.realLife == main.whoAmI
            || e.Key == "Moon Lord" && (n.type == NPCID.MoonLordFreeEye || n.type == NPCID.MoonLordLeechBlob)
            // [choix] Les Estranged Sons repartent avec les Perforators apprivoisés
            || e.Key == "The Perforators" && n.ModNPC is Content.NPCs.Perforators.EstrangedSonHead;

        private static void HappyEffects(Vector2 pos)
        {
            if (Terraria.Main.dedServ)
                return;
            EmoteBubble.NewBubble(EmoteID.EmotionLove, new WorldUIAnchor(pos), 180);
            for (int i = 0; i < 12; i++)
                Gore.NewGore(null, pos + Terraria.Main.rand.NextVector2Circular(60f, 60f), Terraria.Main.rand.NextVector2Circular(3f, 3f) - Vector2.UnitY * 2f, 331); // cœur (Lovestruck)
        }

        /// <summary>Joueur le plus proche du boss (cible des méthodes « mener le boss dans un biome »).</summary>
        public static Player Nearest(NPC npc)
        {
            Player best = null;
            float bestDist = NearDistance;
            foreach (var p in Terraria.Main.ActivePlayers)
            {
                if (p.dead)
                    continue;
                float d = p.Distance(npc.Center);
                if (d < bestDist)
                {
                    best = p;
                    bestDist = d;
                }
            }
            return best;
        }
    }
}
