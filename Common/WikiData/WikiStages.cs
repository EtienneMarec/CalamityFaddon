using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using CalamityMod.World;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Full Fandom: enemies and bosses whose infobox gives other values once a boss is defeated, in Hardmode or in a later tier of the
    /// Acid Rain (WikiData/stats.json, "fullStages"). Like in Calamity, the stage is read when the NPC spawns.
    /// </summary>
    public class WikiStages : ModSystem
    {
        public class Stage
        {
            /// <summary>Name of the condition in <see cref="Conditions"/>, empty for the first stage.</summary>
            public string After { get; set; } = "";
            public int[] Life { get; set; }
            public int[] Damage { get; set; }
            public int? Defense { get; set; }
        }

        /// <summary>Stages in force: empty outside Full Fandom.</summary>
        public static Dictionary<string, Stage[]> Stages { get; internal set; } = new();

        /// <summary>Stages of the pages whatever the mode, for the export of the values in game.</summary>
        internal static Dictionary<string, Stage[]> Pages { get; set; } = new();

        private static readonly Dictionary<string, (Func<bool> Reached, Action<bool> Set)> Conditions = new()
        {
            ["AstrumAureus"] = (() => DownedBossSystem.downedAstrumAureus, v => DownedBossSystem.downedAstrumAureus = v),
            ["Providence"] = (() => DownedBossSystem.downedProvidence, v => DownedBossSystem.downedProvidence = v),
            ["Cryogen"] = (() => DownedBossSystem.downedCryogen, v => DownedBossSystem.downedCryogen = v),
            ["AquaticScourge"] = (() => DownedBossSystem.downedAquaticScourge, v => DownedBossSystem.downedAquaticScourge = v),
            ["Polterghast"] = (() => DownedBossSystem.downedPolterghast, v => DownedBossSystem.downedPolterghast = v),
            ["LunaticCultist"] = (() => NPC.downedAncientCultist, v => NPC.downedAncientCultist = v),
            ["MoonLord"] = (() => NPC.downedMoonlord, v => NPC.downedMoonlord = v),
            ["Hardmode"] = (() => Main.hardMode, v => Main.hardMode = v),
        };

        public static int[] Life(string name) => Current(name, s => s.Life) ?? WikiStats.LifeByDifficulty[name];

        public static int[] Damage(string name) => Current(name, s => s.Damage) ?? WikiStats.DamageByDifficulty[name];

        public static int? Defense(string name) => Current(name, s => s.Defense);

        /// <summary>Value of the last stage reached; a page that says nothing about a stage keeps the value of the previous one.</summary>
        private static T Current<T>(string name, Func<Stage, T> value) =>
            Stages.TryGetValue(name, out Stage[] stages) ? Current(stages, value) : default;

        internal static T Current<T>(Stage[] stages, Func<Stage, T> value)
        {
            T found = default;
            foreach (Stage stage in stages)
                if ((stage.After == "" || Conditions[stage.After].Reached()) && value(stage) is T given)
                    found = given;
            return found;
        }

        /// <summary>One bit for each condition reached: changes when a stage does.</summary>
        internal static int Reached()
        {
            int bits = 0;
            foreach (var condition in Conditions.Values)
                bits = bits << 1 | (condition.Reached() ? 1 : 0);
            return bits;
        }

        /// <summary>
        /// Goes through the stages of an enemy, with four spawned copies of it at each one: Normal, Expert, Revengeance and Death.
        /// </summary>
        internal static void Visit(int type, Stage[] stages, Action<Stage, NPC[]> action)
        {
            bool revenge = CalamityWorld.revenge, death = CalamityWorld.death;
            int gameMode = Main.GameMode;
            var before = new Dictionary<string, bool>();
            foreach (var (key, condition) in Conditions)
                before[key] = condition.Reached();
            try
            {
                foreach (var condition in Conditions.Values)
                    condition.Set(false);
                foreach (Stage stage in stages)
                {
                    if (stage.After != "")
                        Conditions[stage.After].Set(true);
                    var npcs = new NPC[4];
                    for (int level = 0; level < 4; level++)
                    {
                        Main.GameMode = level == 0 ? GameModeID.Normal : GameModeID.Expert;
                        CalamityWorld.revenge = level >= 2;
                        CalamityWorld.death = level == 3;
                        npcs[level] = new NPC();
                        npcs[level].SetDefaults(type, new NPCSpawnParams
                        {
                            gameModeData = Main.GameModeInfo,
                            playerCountForMultiplayerDifficultyOverride = 1
                        });
                    }
                    action(stage, npcs);
                }
            }
            finally
            {
                foreach (var (key, value) in before)
                    Conditions[key].Set(value);
                Main.GameMode = gameMode;
                CalamityWorld.revenge = revenge;
                CalamityWorld.death = death;
            }
        }

        /// <summary>Values in game at each stage of the pages, for the infoboxes of the wiki (data/ingame_*.json).</summary>
        internal static object Export()
        {
            var rows = new List<object>();
            foreach (var (name, stages) in Pages)
                if (ModContent.TryFind("CalamityMod", name, out ModNPC type))
                    Visit(type.Type, stages, (stage, npcs) => rows.Add(new
                    {
                        cls = name, after = stage.After, life = npcs.Select(n => n.lifeMax), damage = npcs.Select(n => n.damage), npcs[0].defense
                    }));
            return rows;
        }

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
        {
            foreach (var (name, stages) in Stages)
            {
                if (!ModContent.TryFind("CalamityMod", name, out ModNPC type))
                {
                    test.Expect(false, $"{name}: unknown enemy in the stages of the wiki");
                    continue;
                }
                int[] life = null, damage = null;
                int? defense = null;
                Visit(type.Type, stages, (stage, npcs) =>
                {
                    life = stage.Life ?? life;
                    damage = stage.Damage ?? damage;
                    defense = stage.Defense ?? defense;
                    // Death has the life of Revengeance; the health setting of Calamity only changes bosses above Normal
                    bool ok = defense == null || npcs[0].defense == defense;
                    for (int level = 0; level < 4; level++)
                        ok &= (life == null || Math.Abs(npcs[level].lifeMax - life[Math.Min(level, 2)]) <= 1)
                            && (damage == null || npcs[level].damage == damage[level]);
                    test.Expect(ok, $"{name}, {(stage.After == "" ? "first stage" : "after " + stage.After)}: "
                        + $"{Show(life)} life, {Show(damage)} contact damage, {defense} defense "
                        + $"({Show(npcs.Select(n => n.lifeMax))}; {Show(npcs.Select(n => n.damage))}; {npcs[0].defense})");
                });
            }
        });

        private static string Show(IEnumerable<int> values) => values == null ? "-" : string.Join("/", values);
    }
}
