using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Condition of a wiki drop written in a note ("(After defeating Golem)", "(When defeated in Space during
    /// Hardmode)", "(Always on first kill)"), read by tools/gen_loot.py. A note naming a boss unknown here
    /// ("The Starborn Moth") gives no condition: the drop stays unapplied.
    /// </summary>
    public class WikiLootCondition : IItemDropRuleCondition
    {
        public class Data
        {
            /// <summary>Bosses to have defeated, wiki names in lowercase ("wall of flesh" = Hardmode).</summary>
            public List<string> Downed { get; set; } = new();
            /// <summary>One of these bosses is enough ("Post-The Perforators / The Hive Mind").</summary>
            public List<string> DownedAny { get; set; } = new();
            /// <summary>World evil: "corrupt" or "crimson" (Hallowed Crate).</summary>
            public string World { get; set; }
            /// <summary>Enemy that must be alive somewhere: "wyvern" (Dragonfruit of the Sky Crate).</summary>
            public string Alive { get; set; }
            public bool FirstKill { get; set; }
            /// <summary>"Once per player and world" (Purified Jam): once per character and per world.</summary>
            public bool OncePerPlayerWorld { get; set; }
            public string Biome { get; set; }
            /// <summary>Chance reserved to a difficulty ("{{revengeance|100%}}": expert, revengeance, death; Malice = death).</summary>
            public string Difficulty { get; set; }
            /// <summary>State of the enemy killed: "supercharged" (Wulfrum Pylon, Exo Obelisk).</summary>
            public string Npc { get; set; }
            /// <summary>What the player has done: "stamina" (the 3 Stamina Upgrades are used).</summary>
            public string Player { get; set; }
            public bool PreHardmode { get; set; }
            /// <summary>Boss that must not be defeated yet ("Before defeating Providence").</summary>
            public string NotDowned { get; set; }
            /// <summary>"Provided no checklist mods are activated" (Genesis).</summary>
            public bool NoChecklist { get; set; }
            /// <summary>The game's own rule for this item stays if there is one: it already has this condition.</summary>
            public bool Keep { get; set; }
        }

        private static readonly Dictionary<string, Func<bool>> Difficulties = new()
        {
            ["expert"] = () => Main.expertMode,
            ["revengeance"] = () => CalamityMod.World.CalamityWorld.revenge,
            ["death"] = () => CalamityMod.World.CalamityWorld.death,
        };

        private static readonly Dictionary<string, Func<bool>> Bosses = new()
        {
            ["wall of flesh"] = () => Main.hardMode,
            ["skeletron"] = () => NPC.downedBoss3,
            ["eye of cthulhu"] = () => NPC.downedBoss1,
            ["leviathan"] = () => DownedBossSystem.downedLeviathan,
            ["supreme calamitas"] = () => DownedBossSystem.downedCalamitas,
            ["starborn moth"] = () => Content.NPCs.StarbornMoth.StarbornMothSystem.Downed,
            ["plantera"] = () => NPC.downedPlantBoss,
            ["golem"] = () => NPC.downedGolemBoss,
            ["moon lord"] = () => NPC.downedMoonlord,
            ["desert scourge"] = () => DownedBossSystem.downedDesertScourge,
            ["cryogen"] = () => DownedBossSystem.downedCryogen,
            // The wiki's "Calamitas" (2022) = Calamity's current clone; Supreme Calamitas has its own name
            ["calamitas"] = () => DownedBossSystem.downedCalamitasClone,
            ["astrum aureus"] = () => DownedBossSystem.downedAstrumAureus,
            ["astrum deus"] = () => DownedBossSystem.downedAstrumDeus,
            ["astral deus"] = () => DownedBossSystem.downedAstrumDeus,
            ["providence"] = () => DownedBossSystem.downedProvidence,
            ["aquatic scourge"] = () => DownedBossSystem.downedAquaticScourge,
            ["polterghast"] = () => DownedBossSystem.downedPolterghast,
            ["storm weaver"] = () => DownedBossSystem.downedStormWeaver,
            ["ceaseless void"] = () => DownedBossSystem.downedCeaselessVoid,
            ["signus"] = () => DownedBossSystem.downedSignus,
            ["devourer of gods"] = () => DownedBossSystem.downedDoG,
            // Hydrabots Invasion (Common/Events/HydrabotsInvasion.cs)
            ["wave 7"] = () => Events.HydrabotsInvasion.Wave7Done,
            ["hydrabots invasion"] = () => Events.HydrabotsInvasion.Completed,
            // Fishing crates
            ["duke fishron"] = () => NPC.downedFishron,
            ["perforators"] = () => DownedBossSystem.downedPerforator,
            ["hive mind"] = () => DownedBossSystem.downedHiveMind,
            ["slime god"] = () => DownedBossSystem.downedSlimeGod,
            ["brimstone elemental"] = () => DownedBossSystem.downedBrimstoneElemental,
            ["yharon"] = () => DownedBossSystem.downedYharon,
            ["giant clam"] = () => DownedBossSystem.downedCLAMHardMode,
            ["acid rain 1"] = () => DownedBossSystem.downedEoCAcidRain,
            ["acid rain 2"] = () => DownedBossSystem.downedAquaticScourgeAcidRain,
        };

        private static readonly Dictionary<string, Func<Player, bool>> Biomes = new()
        {
            ["sunkensea"] = p => p.GetModPlayer<CalamityPlayer>().ZoneSunkenSea,
            ["space"] = p => p.ZoneSkyHeight,
            ["jungle"] = p => p.ZoneJungle,
            ["underworld"] = p => p.ZoneUnderworldHeight,
            ["snow"] = p => p.ZoneSnow,
            // Generic sources from item pages ("any Jungle enemy"): player biome, or event
            ["mushroom"] = p => p.ZoneGlowshroom,
            ["desert"] = p => p.ZoneDesert,
            ["crimson"] = p => p.ZoneCrimson,
            ["corruption"] = p => p.ZoneCorrupt,
            ["dungeon"] = p => p.ZoneDungeon,
            ["ocean"] = p => p.ZoneBeach,
            ["surface"] = p => p.ZoneOverworldHeight,
            ["hallow"] = p => p.ZoneHallow,
            ["abyss"] = p => p.GetModPlayer<CalamityPlayer>().ZoneAbyss,
            ["astral"] = p => p.GetModPlayer<CalamityPlayer>().ZoneAstral,
            ["crag"] = p => p.GetModPlayer<CalamityPlayer>().ZoneCalamity,
            ["bloodmoon"] = p => Main.bloodMoon,
            ["pillars"] = p => p.ZoneTowerSolar || p.ZoneTowerVortex || p.ZoneTowerNebula || p.ZoneTowerStardust,
            ["skyabyss"] = p => Content.Biomes.SkyAbyssSystem.Layer(p.Center.ToTileCoordinates()) > 0,
        };

        private static readonly Dictionary<string, Func<NPC, bool>> NpcStates = new()
        {
            ["supercharged"] = IsSupercharged,
        };

        private static readonly Dictionary<string, Func<Player, bool>> PlayerStates = new()
        {
            ["stamina"] = p => p.GetModPlayer<Content.Items.PermanentBoosters.WikiBoosterPlayer>().Used
                .IsSupersetOf(new[] { "DustBunny", "MagmaBooster", "EverInk" }),
        };

        /// <summary>Calamity's Wulfrum enemies each have their own "Supercharged" property; the Exo Enemies are ours.</summary>
        public static bool IsSupercharged(NPC npc) => npc.TryGetGlobalNPC(out Content.NPCs.ExoEnemies.ExoEnemy exo) ? exo.Supercharged
            : npc.ModNPC?.GetType().GetProperty("Supercharged")?.GetValue(npc.ModNPC) is true;

        private readonly Func<bool>[] downed;
        private Func<NPC, bool> npcState;
        private Func<Player, bool> playerState;

        /// <summary>The game's own rule stays if it already gives the item.</summary>
        public bool Keep { get; private set; }

        private readonly bool firstKill;
        private readonly bool oncePerPlayerWorld;
        private readonly Func<Player, bool> biome;
        private readonly string description;

        private WikiLootCondition(Func<bool>[] downed, bool firstKill, bool oncePerPlayerWorld, Func<Player, bool> biome, string description)
        {
            this.downed = downed;
            this.firstKill = firstKill;
            this.oncePerPlayerWorld = oncePerPlayerWorld;
            this.biome = biome;
            this.description = description;
        }

        /// <summary>Condition checkable without a specific NPC or player: usable in a treasure bag.</summary>
        public bool WorksInBag => !firstKill && biome == null && npcState == null && playerState == null;

        /// <summary>Game condition for this data, or null if a boss or biome is unknown.</summary>
        public static WikiLootCondition TryCreate(Data data, string text)
        {
            if (data == null)
                return null;
            var checks = new List<Func<bool>>();
            foreach (string name in data.Downed ?? new())
            {
                if (!Bosses.TryGetValue(name, out var check))
                    return null;
                checks.Add(check);
            }
            if (data.DownedAny is { Count: > 0 })
            {
                if (data.DownedAny.Any(name => !Bosses.ContainsKey(name)))
                    return null;
                var any = data.DownedAny.Select(name => Bosses[name]).ToArray();
                checks.Add(() => any.Any(check => check()));
            }
            if (data.World != null)
            {
                bool crimson = data.World == "crimson";
                checks.Add(() => WorldGen.crimson == crimson);
            }
            if (data.Alive != null)
            {
                if (data.Alive != "wyvern")
                    return null;
                checks.Add(() => NPC.AnyNPCs(NPCID.WyvernHead));
            }
            if (data.Difficulty != null)
            {
                if (!Difficulties.TryGetValue(data.Difficulty, out var difficulty))
                    return null;
                checks.Add(difficulty);
            }
            Func<Player, bool> biome = null;
            if (data.Biome != null && !Biomes.TryGetValue(data.Biome, out biome))
                return null;
            Func<NPC, bool> npcState = null;
            if (data.Npc != null && !NpcStates.TryGetValue(data.Npc, out npcState))
                return null;
            Func<Player, bool> playerState = null;
            if (data.Player != null && !PlayerStates.TryGetValue(data.Player, out playerState))
                return null;
            if (data.NotDowned != null)
            {
                if (!Bosses.TryGetValue(data.NotDowned, out var done))
                    return null;
                checks.Add(() => !done());
            }
            if (data.PreHardmode)
                checks.Add(() => !Main.hardMode);
            if (data.NoChecklist)
                checks.Add(() => !Terraria.ModLoader.ModLoader.HasMod("BossChecklist"));
            return new WikiLootCondition(checks.ToArray(), data.FirstKill, data.OncePerPlayerWorld, biome, text)
            {
                npcState = npcState, playerState = playerState, Keep = data.Keep,
            };
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            if (downed.Any(check => !check()))
                return false;
            // The kill is counted in the bestiary before the loot (NPC.NPCLoot): first kill = 1
            if (firstKill && (info.npc == null || Main.BestiaryTracker.Kills.GetKillCount(info.npc) > 1))
                return false;
            if (biome != null && (info.player == null || !biome(info.player)))
                return false;
            if (npcState != null && (info.npc == null || !npcState(info.npc)))
                return false;
            if (playerState != null && (info.player == null || !playerState(info.player)))
                return false;
            // Only once per character in this world: recorded in the world when the drop happens
            if (oncePerPlayerWorld)
                return info.player != null && WikiLootOnceSystem.TryTake($"{info.npc?.type ?? -1}|{description}|{info.player.name}");
            return true;
        }

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() => description;
    }

    /// <summary>"Once per character and per world" drops already given (saved with the world).</summary>
    public class WikiLootOnceSystem : Terraria.ModLoader.ModSystem
    {
        private static readonly HashSet<string> Taken = new();

        public static bool TryTake(string key) => Taken.Add(key);

        public override void ClearWorld() => Taken.Clear();

        public override void SaveWorldData(Terraria.ModLoader.IO.TagCompound tag) => tag["wikiLootOnce"] = Taken.ToList();

        public override void LoadWorldData(Terraria.ModLoader.IO.TagCompound tag)
        {
            Taken.Clear();
            foreach (string key in tag.GetList<string>("wikiLootOnce"))
                Taken.Add(key);
        }
    }
}
