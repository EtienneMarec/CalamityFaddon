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
    /// Wiki: Taming.txt — taming bosses without hurting them: each boss has its method; once it succeeds, it "seems
    /// happy", disappears and leaves its loot. Hurt, it must be let go to try again; killed, it becomes
    /// untamable until the Zoologist soothes it (Soothing, one boss per day). Superbosses excluded.
    /// Methods of bosses that do not exist yet or that need missing content: TODO in <see cref="Entries"/>.
    /// The fight state lives on the server (or in single player); events seen only by a client arrive by packet.
    /// </summary>
    public class TamingSystem : ModSystem
    {
        /// <summary>A tamable boss: page name, NPC types of the fight (the first one carries the loot), goal.</summary>
        public class Entry
        {
            public string Key;
            public int[] Types;
            public float Goal;
            /// <summary>0 before Hardmode, 1 Hardmode, 2 after the Moon Lord (price of the soothing).</summary>
            public int Tier;
            /// <summary>NPCs that can carry the fight and the loot, in order of preference (the first type by default).</summary>
            public int[] Leads;
            /// <summary>
            /// Final calm period (ticks, Calamity++): once the method succeeds, the boss keeps fighting for that long before being tamed;
            /// hitting it makes the attempt fail, as before.
            /// </summary>
            public int Calm;
            public int Main => Types[0];
        }

        /// <summary>Fight in progress (forgotten when the boss disappears).</summary>
        public class Fight
        {
            public bool Harmed;
            public float Progress;
            public float A, B, C;
            public bool Flag, WasDay;
            public readonly int[] Ints = new int[4];
            public readonly Dictionary<int, int> LastLife = new();
            public readonly HashSet<int> Seen = new();
            /// <summary>Last house seen for each town NPC (Brimstone Elemental).</summary>
            public readonly Dictionary<int, Point> Homes = new();
            public int ShownQuarter;
            /// <summary>Time spent in the final calm period.</summary>
            public int CalmTicks;
            /// <summary>Tick when the fight started (Main.GameUpdateCount).</summary>
            public uint Started;
        }

        public static readonly List<Entry> Entries = new();
        private static readonly Dictionary<string, Entry> ByKey = new();
        private static readonly Dictionary<int, Entry> ByType = new();
        public static readonly Dictionary<string, Fight> Fights = new();
        /// <summary>Killed bosses (untamable until soothed), saved with the world.</summary>
        public static readonly HashSet<string> Untamable = new();
        /// <summary>Bosses already tamed in this world (Supreme Calamitas asks for all the others).</summary>
        public static readonly HashSet<string> Tamed = new();
        public static bool SoothedToday;
        /// <summary>Graves placed in the dungeon (Polterghast appears tamed at 100).</summary>
        public static int DungeonGraves;
        private static readonly HashSet<string> InstantTame = new();
        /// <summary>True during the loot of a tamed boss (do not count it as killed).</summary>
        public static bool TamingNow;

        public const int GravesGoal = 100;
        /// <summary>
        /// [validé 31/10] After being tamed, the Queen Bee does not come back before half a day (43,200 ticks,
        /// 12 minutes): the bees still around kept spawning her in a loop. Saved with the world.
        /// </summary>
        public const int QueenBeeRestTicks = 43200;
        public static int QueenBeeRest;
        public const string SupremeCalamitasKey = "Supreme Calamitas";

        /// <summary>Every tamable boss except Supreme Calamitas is tamed in this world.</summary>
        public static bool AllOthersTamed() => Entries.All(e => e.Key == SupremeCalamitasKey || Tamed.Contains(e.Key));

        /// <summary>Request for an immediate taming at the next fight (Supreme Calamitas after an "alt-f4").</summary>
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
            // Pre-Hardmode. "Lead the Wulfrum Excavator to 10 veins of naturally spawning ore" (Content/NPCs/WulfrumExcavator)
            Add(Content.NPCs.WulfrumExcavator.WulfrumExcavatorHead.TamingKey, 10, 0, ModContent.NPCType<Content.NPCs.WulfrumExcavator.WulfrumExcavatorHead>(),
                ModContent.NPCType<Content.NPCs.WulfrumExcavator.WulfrumExcavatorBody>(), ModContent.NPCType<Content.NPCs.WulfrumExcavator.WulfrumExcavatorTail>());
            // "Give the Inventors a Diamond Ring" (Content/NPCs/Inventors: InventorsDiamondRing)
            Add(Content.NPCs.Inventors.InventorsDiamondRing.Key, 1, 0, ModContent.NPCType<Content.NPCs.Inventors.JohnWulfrum>(),
                ModContent.NPCType<Content.NPCs.Inventors.JaneWulfrum>());
            // [choix, to be validated] The Calamity (missing from the Taming page): "Is that... me?" in front of an Ogscule: hold one
            // within 50 blocks, 30 s in total (Content/NPCs/UnstableCalamity/TheCalamity.cs)
            Add(Content.NPCs.UnstableCalamity.TheCalamity.TamingKey, 30, 0, ModContent.NPCType<Content.NPCs.UnstableCalamity.TheCalamity>());
            Add("King Slime", 300 * 60, 0, NPCID.KingSlime);
            // [choix] Acidsighter (missing from the Taming page): keep it in the clean Ocean (not the Sulphurous Sea), 20 s in total
            Add(Content.NPCs.Acidsighter.Acidsighter.TamingKey, 20 * 60, 0, ModContent.NPCType<Content.NPCs.Acidsighter.Acidsighter>());
            // "Perform 70 laps around polyphemalus" (Taming page; fixed on 30/11, the line had been missed on 20/11)
            Add(Content.NPCs.Polyphemalus.Polyphemalus.TamingKey, 70, 1, ModContent.NPCType<Content.NPCs.Polyphemalus.Polyphemalus>());
            // [choix] Grand Thunder Cnidrion (missing from the Taming page): a Cnidrion fears water; keep it 15 s in the Ocean
            Add(Content.NPCs.GrandThunderCnidrion.GrandThunderCnidrion.TamingKey, 15 * 60, 0, ModContent.NPCType<Content.NPCs.GrandThunderCnidrion.GrandThunderCnidrion>());
            // [choix, to be validated] The Starborn Moth (missing from the Taming page): "half fae": she absorbs 5 fairies (critters)
            // released within 10 blocks of her (Content/NPCs/StarbornMoth)
            Add(Content.NPCs.StarbornMoth.StarbornMoth.TamingKey, Content.NPCs.StarbornMoth.StarbornMoth.TamingFairies, 2,
                ModContent.NPCType<Content.NPCs.StarbornMoth.StarbornMoth>());
            // [choix, to be validated] Goozma (missing from the Taming page): make it absorb 100 Gel thrown at it (god of slimes;
            // after it, recipes no longer need Gel). Content/NPCs/Goozma/Goozma.cs
            Add(Content.NPCs.Goozma.GoozmaBoss.TamingKey, Content.NPCs.Goozma.GoozmaBoss.TamingGel, 0, ModContent.NPCType<Content.NPCs.Goozma.GoozmaBoss>(),
                ModContent.NPCType<Content.NPCs.Goozma.EbonmuckVassal>(), ModContent.NPCType<Content.NPCs.Goozma.AsgeliathVassal>(),
                ModContent.NPCType<Content.NPCs.Goozma.CrimglopVassal>(), ModContent.NPCType<Content.NPCs.Goozma.DivingoopVassal>());
            Add("Desert Scourge", 180, 0, ModContent.NPCType<DesertScourgeHead>(), ModContent.NPCType<DesertScourgeBody>(), ModContent.NPCType<DesertScourgeTail>());
            Add("Eye of Cthulhu", 30, 0, NPCID.EyeofCthulhu);
            Add("Crabulon", 1, 0, ModContent.NPCType<Crabulon>());
            // "Defeat Hypnos at chess": Holographic Chessboard, mates in two (Chess/ChessUI.cs)
            Add(Content.NPCs.Hypnos.XP00Hypnos.TamingKey, Chess.ChessSession.DefaultNeeded, 2, ModContent.NPCType<Content.NPCs.Hypnos.XP00Hypnos>(),
                ModContent.NPCType<Content.NPCs.Hypnos.HypnosPlug>(), ModContent.NPCType<Content.NPCs.Hypnos.AergiaNeuron>());
            // "Beat the Brain of Cthulhu at chess using the Holographic Chessboard": 3 puzzles (Chess/ChessUI.cs)
            Add("Brain of Cthulhu", Chess.ChessSession.DefaultNeeded, 0, NPCID.BrainofCthulhu, NPCID.Creeper);
            Add("Eater of Worlds", 3, 0, NPCID.EaterofWorldsHead, NPCID.EaterofWorldsBody, NPCID.EaterofWorldsTail);
            Add("The Hive Mind", 100, 0, ModContent.NPCType<HiveMind>());
            Add("The Perforators", 50, 0, ModContent.NPCType<PerforatorHive>(),
                ModContent.NPCType<PerforatorHeadSmall>(), ModContent.NPCType<PerforatorBodySmall>(), ModContent.NPCType<PerforatorTailSmall>(),
                ModContent.NPCType<PerforatorHeadMedium>(), ModContent.NPCType<PerforatorBodyMedium>(), ModContent.NPCType<PerforatorTailMedium>(),
                ModContent.NPCType<PerforatorHeadLarge>(), ModContent.NPCType<PerforatorBodyLarge>(), ModContent.NPCType<PerforatorTailLarge>());
            // "Bring 100 bees into a hive biome": she appears tamed (TamingBees)
            Add(TamingBees.Key, 1, 0, NPCID.QueenBee);
            // "Arm Wrestle the Old Man": arm wrestle (OldManWrestle), Skeletron appears tamed
            Add(OldManWrestle.Key, 1, 0, NPCID.SkeletronHead, NPCID.SkeletronHand);
            // "Have both slime gods absorb 20 of their respective Blight Slime"; the loot is on the core
            Add(TamingGlobalNPC.SlimeGodKey, 20, 0, ModContent.NPCType<CalamityMod.NPCs.SlimeGod.SlimeGodCore>(),
                ModContent.NPCType<CalamityMod.NPCs.SlimeGod.EbonianPaladin>(), ModContent.NPCType<CalamityMod.NPCs.SlimeGod.CrimulanPaladin>(),
                ModContent.NPCType<CalamityMod.NPCs.SlimeGod.SplitEbonianPaladin>(), ModContent.NPCType<CalamityMod.NPCs.SlimeGod.SplitCrimulanPaladin>());
            Add("Wall of Flesh", 1, 0, NPCID.WallofFlesh, NPCID.WallofFleshEye);
            // Hardmode
            // "Perform 100 "true melee hits" on the Derellect with a Wrench" (Content/NPCs/Derellect: DerellectWrench)
            Add(Content.NPCs.Derellect.TheDerellect.TamingKey, 100, 1, ModContent.NPCType<Content.NPCs.Derellect.TheDerellect>(),
                ModContent.NPCType<Content.NPCs.Derellect.SignalDrone>());
            Add("Queen Slime", 100, 1, NPCID.QueenSlimeBoss);
            // [choix, to be validated] Aetherial Guardian, Olistene (missing from the Taming page): Caelus' "guardian" is
            // soothed when one takes shelter: 45 s in total in a closed room (valid housing) of Caelus during the fight
            Add(Content.NPCs.Olistene.Olistene.TamingKey, Content.NPCs.Olistene.Olistene.TamingSeconds * 60, 1,
                ModContent.NPCType<Content.NPCs.Olistene.Olistene>());
            Add("Cryogen", 180, 1, ModContent.NPCType<Cryogen>());
            // "Lead Pyrogen into the Surface Snow biome" (Content/NPCs/Pyrogen, invented boss)
            Add("Pyrogen", 180, 1, ModContent.NPCType<Content.NPCs.Pyrogen.Pyrogen>());
            // [choix, to be validated] Ionogen (missing from the Taming page): take it into the Desert (dry air, more conduction)
            Add(Content.NPCs.Ionogen.Ionogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Ionogen.Ionogen>());
            // [choix, to be validated] Scramodogen (missing from the Taming page): lead it into the surface Jungle (the green Cryogen)
            Add(Content.NPCs.Scramodogen.Scramodogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Scramodogen.Scramodogen>(),
                ModContent.NPCType<Content.NPCs.Scramodogen.ScramodogenShield>());
            // [choix, to be validated] Supreme Cryogen (missing from the Taming page): lead it into the Underworld (the god of the Cryogens melts)
            Add(Content.NPCs.SupremeCryogen.SupremeCryogen.TamingKey, 180, 2, ModContent.NPCType<Content.NPCs.SupremeCryogen.SupremeCryogen>(),
                ModContent.NPCType<Content.NPCs.SupremeCryogen.SupremeCryogenShard>());
            // [choix, to be validated] Garon (missing from the Taming page): make it eat 10 Delicious Meat thrown at it (the meat
            // already calms it during the fight, Garon page). Content/NPCs/Garon/Garon.cs
            Add(Content.NPCs.Garon.Garon.TamingKey, Content.NPCs.Garon.Garon.TamingMeat, 2, ModContent.NPCType<Content.NPCs.Garon.Garon>());
            // [choix, to be validated] Oxygen (missing from the Taming page): lead it into the surface forest ("fresh air")
            Add(Content.NPCs.Oxygen.Oxygen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Oxygen.Oxygen>());
            // [choix, to be validated] Pathogen (missing from the Taming page): stay near the Nurse ("vaccine")
            Add(Content.NPCs.Pathogen.Pathogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Pathogen.Pathogen>());
            // [choix, to be validated] Carcinogen (missing from the Taming page): lead it into water (put out the cigarettes)
            Add(Content.NPCs.Carcinogen.Carcinogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Carcinogen.Carcinogen>());
            // [choix, to be validated] Phytogen (missing from the Taming page): let it devour 10 plague enemies without hitting it
            Add(Content.NPCs.Phytogen.Phytogen.TamingKey, 10, 1, ModContent.NPCType<Content.NPCs.Phytogen.Phytogen>(),
                ModContent.NPCType<Content.NPCs.Phytogen.PhytogenRoot>());
            // [choix, to be validated] Hydrogen (missing from the Taming page): stay in Sunken Sea water near it ("H2O")
            Add(Content.NPCs.Hydrogen.Hydrogen.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Hydrogen.Hydrogen>());
            Add(Content.NPCs.Hydrogen.DihydrogenMonoxide.TamingKey, 180, 1, ModContent.NPCType<Content.NPCs.Hydrogen.DihydrogenMonoxide>());
            // "Lure Cumulomenace into a heap of cloud blocks ten times when it is charging towards a player" (Cumulomenace.PostAI)
            Add(Content.NPCs.Cumulomenace.Cumulomenace.TamingKey, 10, 1, ModContent.NPCType<Content.NPCs.Cumulomenace.Cumulomenace>(),
                ModContent.NPCType<Content.NPCs.Cumulomenace.Raincloud>(), ModContent.NPCType<Content.NPCs.Cumulomenace.RaincloudAlt>());
            // [choix, to be validated] Pandora (missing from the Taming page): break the hypnosis with music: play 30 notes of an
            // instrument (Harp, Bell, Ivy Guitar, Drum Set, Magical Harp) within 40 blocks of her
            Add(Content.NPCs.Pandora.Pandora.TamingKey, 30, 1, ModContent.NPCType<Content.NPCs.Pandora.Pandora>(),
                ModContent.NPCType<Content.NPCs.Pandora.BabySkeletronHead>());
            // [choix, to be validated] The Forbidden Lantern (missing from the Taming page): "the false god seeks another follower":
            // hold a torch within 40 blocks of it for 60 s
            Add(Content.NPCs.ForbiddenLantern.TheForbiddenLantern.TamingKey, 60 * 60, 1, ModContent.NPCType<Content.NPCs.ForbiddenLantern.TheForbiddenLantern>(),
                ModContent.NPCType<Content.NPCs.ForbiddenLantern.SunkenLantern>());
            // "Have five new Town NPCs move into the brimstone crag while the Brimstone Elemental is alive"
            Add("Brimstone Elemental", 5, 1, ModContent.NPCType<CalamityMod.NPCs.BrimstoneElemental.BrimstoneElemental>());
            Add("The Twins", 60 * 60, 1, NPCID.Retinazer, NPCID.Spazmatism);
            Add("The Destroyer", 5, 1, NPCID.TheDestroyer, NPCID.TheDestroyerBody, NPCID.TheDestroyerTail);
            Add("Skeletron Prime", 60 * 60, 1, NPCID.SkeletronPrime, NPCID.PrimeCannon, NPCID.PrimeSaw, NPCID.PrimeVice, NPCID.PrimeLaser);
            // "Spawn 100 goldfish and allow Leviathan to kill them" (Goldfish calling Leviathan: TamingGlobalNPC.OnSpawn)
            Add(TamingGlobalNPC.LeviathanKey, 100, 1, ModContent.NPCType<CalamityMod.NPCs.Leviathan.Leviathan>(),
                ModContent.NPCType<CalamityMod.NPCs.Leviathan.Anahita>());
            Get(TamingGlobalNPC.LeviathanKey).Leads = new[] { ModContent.NPCType<CalamityMod.NPCs.Leviathan.Leviathan>(),
                ModContent.NPCType<CalamityMod.NPCs.Leviathan.Anahita>() };
            Add("Aquatic Scourge", 180, 1, ModContent.NPCType<AquaticScourgeHead>(), ModContent.NPCType<AquaticScourgeBody>(),
                ModContent.NPCType<AquaticScourgeBodyAlt>(), ModContent.NPCType<AquaticScourgeTail>());
            Add("Plantera", 180 * 60, 1, NPCID.Plantera);
            // "Hit a beach ball 50 times while Golem is alive. Beachball hits by Golem will count towards this total"
            Add("Golem", 50, 1, NPCID.Golem, NPCID.GolemHead, NPCID.GolemHeadFree, NPCID.GolemFistLeft, NPCID.GolemFistRight);
            Add("Calamitas", 60, 1, ModContent.NPCType<CalamitasClone>());
            Add("The Plaguebringer Goliath", 200, 1, ModContent.NPCType<PlaguebringerGoliath>());
            Add("Duke Fishron", 1, 1, NPCID.DukeFishron);
            Add("Empress of Light", 1, 1, NPCID.HallowBoss);
            Add("Ravager", 1, 1, ModContent.NPCType<RavagerBody>(), ModContent.NPCType<RavagerClawLeft>(), ModContent.NPCType<RavagerClawRight>(),
                ModContent.NPCType<RavagerLegLeft>(), ModContent.NPCType<RavagerLegRight>(), ModContent.NPCType<RavagerHead>());
            // "Use Draedon's Remote while Astrum Aureus is alive" (Content/Legacy/Items/SummonItems/DraedonsRemote.cs)
            Add("Astrum Aureus", 1, 1, ModContent.NPCType<CalamityMod.NPCs.AstrumAureus.AstrumAureus>());
            Add("Astrum Deus", 1, 1, ModContent.NPCType<AstrumDeusHead>(), ModContent.NPCType<AstrumDeusBody>(), ModContent.NPCType<AstrumDeusTail>());
            Add("The Dragonfolly", 1, 1, ModContent.NPCType<Dragonfolly>());
            Add("Lunatic Cultist", 1, 1, NPCID.CultistBoss);
            Add("Moon Lord", 1, 1, NPCID.MoonLordCore, NPCID.MoonLordHead, NPCID.MoonLordHand);
            // After the Moon Lord. TODO: XP-00 Hypnos (invented)
            // [choix, to be validated] Unstable Calamity (missing from the Taming page): "Lv wkdw... ph?" ("Is that... me?") in front of an
            // Ogscule: hold one within 50 blocks, 30 s in total (Content/NPCs/UnstableCalamity)
            Add(Content.NPCs.UnstableCalamity.UnstableCalamity.TamingKey, 30, 2, ModContent.NPCType<Content.NPCs.UnstableCalamity.UnstableCalamity>());
            // "Give the Yharim Worm a True Tyrant's Ultisword" (Content/NPCs/YharimWorm: the placed sword that the head swallows)
            Add(Content.NPCs.YharimWorm.YharimWormHead.TamingKey, 1, 2, ModContent.NPCType<Content.NPCs.YharimWorm.YharimWormHead>(),
                ModContent.NPCType<Content.NPCs.YharimWorm.YharimWormBody>(), ModContent.NPCType<Content.NPCs.YharimWorm.YharimWormTail>());
            // "Lead the Wall of Bronze to the opposite side of the world" (Content/NPCs/WallofBronze, invented boss)
            Add(Content.NPCs.WallofBronze.TheWallofBronze.TamingKey, 1, 2, ModContent.NPCType<Content.NPCs.WallofBronze.TheWallofBronze>());
            Add("Profaned Guardians", 1, 2, ModContent.NPCType<ProfanedGuardianCommander>(), ModContent.NPCType<ProfanedGuardianDefender>(),
                ModContent.NPCType<ProfanedGuardianHealer>());
            Add("Providence, the Profaned Goddess", 4, 2, ModContent.NPCType<Providence>());
            Add("Ceaseless Void", 50, 2, ModContent.NPCType<CeaselessVoid>());
            // [choix, to be validated] Profusion (missing from the Taming page): "god of fungal beings": it absorbs 50 Glowing
            // Mushrooms placed on the ground near it (Content/NPCs/Profusion)
            Add(Content.NPCs.Profusion.Profusion.TamingKey, 50, 2, ModContent.NPCType<Content.NPCs.Profusion.Profusion>());
            // [choix, to be validated] The Cauldron (missing from the Taming page): it leaves "smelting its desired materials":
            // 30 Hellstone placed on the ground near it (Content/NPCs/TheCauldron)
            Add(Content.NPCs.TheCauldron.TheCauldron.TamingKey, 30, 1, ModContent.NPCType<Content.NPCs.TheCauldron.TheCauldron>());
            // [choix, to be validated] Astrageldon Slime (missing from the Taming page): it "consumed many universes": 30 Fallen
            // Stars placed on the ground near it (Content/NPCs/AstrageldonSlime)
            Add(Content.NPCs.AstrageldonSlime.AstrageldonSlime.TamingKey, 30, 1, ModContent.NPCType<Content.NPCs.AstrageldonSlime.AstrageldonSlime>());
            // [choix, to be validated] Mirage Mallah (missing from the Taming page): dodge 6 times the empowered strike that ends
            // the Shadow Fists (Content/NPCs/MirageMallah)
            Add(Content.NPCs.MirageMallah.MirageMallah.TamingKey, 6, 1, ModContent.NPCType<Content.NPCs.MirageMallah.MirageMallah>());
            // [choix, to be validated] Bizhaarim (missing from the Taming page): "Fed me to the sharks": 10 Shark Fins placed on
            // the ground near him (Content/NPCs/Bizhaarim)
            Add(Content.NPCs.Bizhaarim.Bizhaarim.TamingKey, 10, 2, ModContent.NPCType<Content.NPCs.Bizhaarim.Bizhaarim>());
            // [choix, to be validated] Ceasing Void (missing from the Taming page): make it crash into 20 walls at full speed
            Add(Content.NPCs.CeasingVoid.CeasingVoid.TamingKey, 20, 2, ModContent.NPCType<Content.NPCs.CeasingVoid.CeasingVoid>());
            // [choix, to be validated] Sigmund (missing from the Taming page): stay 90 s within 20 blocks without hitting him
            Add(Content.NPCs.Sigmund.Sigmund.TamingKey, 90, 2, ModContent.NPCType<Content.NPCs.Sigmund.Sigmund>());
            // [choix, to be validated] Devil of Vehemence (missing from the Taming page): hit her with 5 thrown Love Potions
            // ("throwing a love potion at her will make her blush", page)
            Add(Content.NPCs.Vehemence.DevilofVehemence.TamingKey, 5, 2, ModContent.NPCType<Content.NPCs.Vehemence.DevilofVehemence>(),
                ModContent.NPCType<Content.NPCs.Vehemence.CalamityLantern>(), ModContent.NPCType<Content.NPCs.Vehemence.VehementImp>());
            Add("Storm Weaver", 10, 2, ModContent.NPCType<StormWeaverHead>(), ModContent.NPCType<StormWeaverBody>(), ModContent.NPCType<StormWeaverTail>());
            Add("Signus, Envoy of the Devourer", 8 * 60 * 60, 2, ModContent.NPCType<Signus>());
            Add("Polterghast", 1, 2, ModContent.NPCType<Polterghast>());
            Add("The Devourer of Gods", 150, 2, ModContent.NPCType<DevourerofGodsHead>(), ModContent.NPCType<DevourerofGodsBody>(), ModContent.NPCType<DevourerofGodsTail>());
            Add("Jungle Dragon, Yharon", 5 * 60 * 60, 2, ModContent.NPCType<Yharon>());
            // "File Draedons Taxes": Tax Collector's button during the fight (TamingTaxCollector)
            Add("The Fabricational Quartet", 1, 2, ModContent.NPCType<ThanatosHead>(), ModContent.NPCType<AresBody>(), ModContent.NPCType<Apollo>(),
                ModContent.NPCType<Artemis>(), ModContent.NPCType<ThanatosBody1>(), ModContent.NPCType<ThanatosBody2>(), ModContent.NPCType<ThanatosTail>(),
                ModContent.NPCType<AresLaserCannon>(), ModContent.NPCType<AresTeslaCannon>(), ModContent.NPCType<AresPlasmaFlamethrower>(),
                ModContent.NPCType<AresGaussNuke>());
            Get("The Fabricational Quartet").Leads = new[] { ModContent.NPCType<ThanatosHead>(), ModContent.NPCType<AresBody>(), ModContent.NPCType<Apollo>() };
            // "Tame all previous bosses, and then press alt-f4 once Calamitas is at 5% HP": progress = life lost (in %)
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
            /// <summary>Final calm period in seconds, per boss.</summary>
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

        /// <summary>Calamity++: goals from Balance/taming.json (King Slime: 3 min instead of 5).</summary>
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

        /// <summary>Tamable fight in progress for this boss (null otherwise).</summary>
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

        // The list is used by the Zoologist's shop, on the client side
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
            // Queen Bee's rest (server or single player; clients receive the value with the world data)
            if (QueenBeeRest > 0)
                QueenBeeRest--;
            // "Only one boss can be soothed per day": reset at dawn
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

        // ---------- events ----------

        private enum Packet : byte { Progress, Hurt, Soothe, Tamed, Grave, Chess, Wrestle, Wrestling, OldManGame, Stare }

        /// <summary>The Twins: eyes under this client's cursor (bit 0 Retinazer, bit 1 Spazmatism), sent to the server.</summary>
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

        /// <summary>The Twins: ticks without staring at an eye before its counter starts over from zero (1 s; Calamity++: 3 s).</summary>
        public static int TwinsResetTicks = 60;
        /// <summary>The Twins, Calamity++: the first eye stared at to the end becomes enraged.</summary>
        public static bool TwinsEnrage;

        /// <summary>Progress seen by this client (food, chat, dash...): applied here in single player, sent to the server otherwise.</summary>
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
        /// Crabulon: "Consume a Yharic Delight while Crabulon is passive right after spawning". [validé 31/10] During
        /// the first 5 seconds of the fight (its calm phase in Calamity only lasts 1 to 2 s, too short).
        /// Full Fandom (03/12): also during its whole passive phase (Crabulon page, Behavior).
        /// </summary>
        public const int CrabulonWindow = 5 * 60;

        /// <summary>Calamity++ (Balance/taming.json): the Traveling Merchant gives a Yharic Delight on "Yo, I'm Hungary !!".</summary>
        public static bool HungaryDelight;

        /// <summary>Calamity++ (Balance/taming.json): the Eater of Worlds asks for 3 different foods.</summary>
        public static bool EaterDistinctFoods;

        /// <summary>
        /// Calamity++ (Balance/taming.json, decisions of 31/10): last chess puzzles as mates in two (Brain of
        /// Cthulhu), solved puzzles lost by a wrong move, seconds between two taxes (Fabricational Quartet), seconds
        /// without the Guide coming back after summoning the Wall of Flesh, seconds between two NPC arrivals (Brimstone Elemental).
        /// </summary>
        public static int ChessMateInTwo, ChessMissPenalty, TaxGap, WallGuideDelay, BrimstoneTownCheck = 5;

        /// <summary>[choix 08/12, to be validated] Calamity++: both kinds of Blight Slime come in any evil
        /// biome during the Slime God (before Hardmode, a world has only one evil).</summary>
        public static bool SlimeGodBothBlights;

        /// <summary>The Old Man's arm wrestle (OldManWrestle.cs): push-back per half second, half-width of the zone, speed
        /// of the notch (×1/60 per tick). [validé 08/12] Harder in Calamity++.</summary>
        public static int WrestlePull = 1;
        public static float WrestleZone = 0.1f, WrestleSpeed = 1f, WrestleMaxSpeed = 2f;

        /// <param name="player">Player to notify when the action does not count (Crabulon), -1 otherwise.</param>
        public static void AddProgress(string key, float amount, int player = -1)
        {
            if (Active(key) is not Fight f)
            {
                if (key == "Crabulon")
                    Tell(player, Untamable.Contains(key) ? "Untamable" : Fights.TryGetValue(key, out var hurt) && hurt.Harmed ? "Harmed" : "NoFight", key);
                return;
            }
            uint age = Terraria.Main.GameUpdateCount - f.Started;
            // Full Fandom: Crabulon's whole passive phase counts too (Common/NPCs/CrabulonPassive.cs)
            if (key == "Crabulon" && age > CrabulonWindow && !Common.NPCs.CrabulonPassive.AnyPassive())
            {
                Tell(player, "TooLate", key, age / 60f, CrabulonWindow / 60);
                return;
            }
            f.Progress += amount;
        }

        /// <summary>Explains to a player why their action did not count (Mods.CalamityFandom.Taming.Why.*).</summary>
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

        /// <summary>The player was hit: resets the "without taking damage" methods (Signus, Yharon).</summary>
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

        /// <summary>Arm wrestle won against the Old Man: Skeletron appears and is tamed at once.</summary>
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
            // [validé 31/10] Calamity++: the arm wrestle is only the first of three minigames (Skeletron arrives, then
            // shell game and Simon, 30 s of fighting between each); otherwise he is tamed at once, as the page says
            if (e.Goal > 1)
                skeletronWrestler = player;
            else
                InstantTame.Add(e.Key);
            // Like the Old Man's curse: he disappears, Skeletron's head appears in his place
            NPC.SpawnSkeletron(player);
        }

        /// <summary>Player who just won the arm wrestle (the Skeletron fight that follows starts at 1 minigame out of 3).</summary>
        private static int skeletronWrestler = -1;

        /// <summary>Seconds of fighting between two Old Man minigames (Calamity++).</summary>
        public static int SkeletronFightGap = 30;

        /// <summary>The server (or single player) opens the next minigame for this player, during the fight against Skeletron.</summary>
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

        /// <summary>Result of a minigame during the fight (won: one more; lost: it comes back 30 s later).</summary>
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
            // Feedback of 08/12: the fight periods alternate Skeletron with his hands and his head alone (hands that leave
            // after every other game, then come back); come through the curse: head+hands, head, head+hands, head (calm)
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

        /// <summary>Makes Skeletron's two hands leave (without killing them: no loot, no "hit") or come back.</summary>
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
            // Like Calamity (NPCs/VanillaNPCAIOverrides/Bosses/SkeletronAI.cs, SpawnHands): one hand on each side;
            // [validé 08/12] in Death (or Boss Rush), two more with offset attacks, so 4 hands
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

        /// <summary>[validé 31/10] Arm wrestle in progress: the world is frozen as during a chess game.</summary>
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
        /// The player starts or ends a chess game against an NPC, at the table placed at <paramref name="table"/>:
        /// the world is frozen during the game, and every player must know it (Chess/ChessScene.cs).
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
                    // Server -> client: minigame to open; client -> server: result
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        OldManGameResult(reader.ReadBoolean());
                    else
                        WrestleUISystem.Open(reader.ReadByte(), duringFight: true);
                    break;
                case Packet.Wrestling:
                    // Client -> server: (in progress); server -> other clients: + player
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
                    // Client -> server: (open, table, step, opponent, push-back); server -> other clients: + player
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
                    // Empress of Light: summoned at dawn (first hour of the day)
                    f.Flag = e.Key == "Empress of Light" && Terraria.Main.dayTime && Terraria.Main.time < 3600;
                    if (InstantTame.Remove(e.Key))
                        f.Progress = e.Goal;
                    // Arm wrestle won (Calamity++): first minigame done, 30 s of fighting before the next one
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
                    // Final calm period: the boss still fights, it still must not be hit; [validé 08/12] without a message,
                    // as if the fight went on
                    f.CalmTicks++;
                    continue;
                }
                Tame(e, npc);
            }
        }

        /// <summary>
        /// Queen Bee: 100 bees around a player in a hive. Without a fight, she appears tamed; during a
        /// fight where she has not been hurt (her bees count), she is tamed at once.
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
                    // [validé 31/10] She appears on the player, in the middle of the hive and its bees: her loot drops there
                    InstantTame.Add(e.Key);
                    int queenIndex = NPC.NewNPC(NPC.GetBossSpawnSource(p.whoAmI), (int)p.Center.X, (int)p.Center.Y, e.Main);
                    if (Terraria.Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: queenIndex);
                }
                return;
            }
        }

        /// <summary>
        /// "Wear the Cultist set, and walk in between the two Lunatic Devotees. This will cause the Lunatic Cultist to
        /// appear, and instantly be tamed": Lunar Cultist Hood and Robe (armor or vanity) and walk between the two
        /// devotees of the ritual, at the dungeon entrance.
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
        /// "The player cannot harm the boss": any HP loss of an NPC of the fight (hit, debuff) counts. The falling
        /// stars (Astrum Deus) and boulders (Ceaseless Void) of the methods do not hurt the boss (TamingGlobalProjectile).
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

        /// <summary>The boss seems happy, disappears and leaves its loot (counts as defeated for progression).</summary>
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
            // [validé 31/10] The boss and its pieces leave with their leaving animation (TamingLeave), without
            // Boss Checklist's "... is no longer after you" message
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

        // Everything that belongs to the fight: the entry's types, segments, Moon Lord's limbs, Estranged Sons
        private static bool Belongs(Entry e, NPC n, NPC main) =>
            e.Types.Contains(n.type) || n.realLife == main.whoAmI
            || e.Key == "Moon Lord" && (n.type == NPCID.MoonLordFreeEye || n.type == NPCID.MoonLordLeechBlob)
            // [choix] The Estranged Sons leave with the tamed Perforators
            || e.Key == "The Perforators" && n.ModNPC is Content.NPCs.Perforators.EstrangedSonHead;

        private static void HappyEffects(Vector2 pos)
        {
            if (Terraria.Main.dedServ)
                return;
            EmoteBubble.NewBubble(EmoteID.EmotionLove, new WorldUIAnchor(pos), 180);
            for (int i = 0; i < 12; i++)
                Gore.NewGore(null, pos + Terraria.Main.rand.NextVector2Circular(60f, 60f), Terraria.Main.rand.NextVector2Circular(3f, 3f) - Vector2.UnitY * 2f, 331); // heart (Lovestruck)
        }

        /// <summary>Player nearest to the boss (target of the "lead the boss into a biome" methods).</summary>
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
