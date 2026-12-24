using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.WikiData;
using CalamityMod.NPCs.Ravager;
using CalamityMod.World;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Full Fandom: damage that the infoboxes of Calamity's bosses give to their projectiles, one value for each difficulty
    /// (WikiData/stats.json, "fullProjectiles"). Calamity keeps the damage of each attack in a static field of the boss, a single value
    /// that Terraria doubles in Normal Mode and multiplies by four in Expert: the field is rewritten when the difficulty or the progress
    /// of the world changes.
    /// </summary>
    public class WikiProjectileDamage : ModSystem
    {
        /// <summary>"Class.Attack" to the damage of the page, whatever the mode.</summary>
        internal static Dictionary<string, WikiStages.Stage[]> Pages { get; set; } = new();

        private static readonly List<(string Name, FieldInfo Field, int Calamity)> Fields = new();
        private static int _state = -1;

        /// <summary>After Providence, Calamity adds this to the flames of the pillars: the page already counts it.</summary>
        private static int _flameBuff;

        public override void PostSetupContent()
        {
            Fields.Clear();
            _state = -1;
            foreach (string name in Pages.Keys)
            {
                string[] parts = name.Split('.');
                FieldInfo field = ModContent.TryFind("CalamityMod", parts[0], out ModNPC npc)
                    ? npc.GetType().GetField(parts[1] + "Damage", BindingFlags.Public | BindingFlags.Static) : null;
                if (field?.FieldType == typeof(int) && !field.IsLiteral && !field.IsInitOnly)
                    Fields.Add((name, field, (int)field.GetValue(null)));
                else
                    Mod.Logger.Warn($"Boss projectile damage: no field for {name}");
            }
            _flameBuff = FlamePillar.PostProviFlameBuff;
            if (FandomMode.IsFull)
                FlamePillar.PostProviFlameBuff = 0;
        }

        public override void Unload()
        {
            if (FandomMode.IsFull && Fields.Count > 0)
            {
                foreach (var (_, field, calamity) in Fields)
                    field.SetValue(null, calamity);
                FlamePillar.PostProviFlameBuff = _flameBuff;
            }
            Fields.Clear();
        }

        public override void PreUpdateNPCs()
        {
            if (FandomMode.IsFull)
                Update();
        }

        private static void Update()
        {
            int state = WikiStages.Reached() << 3 | (CalamityWorld.death ? 4 : 0) | (CalamityWorld.revenge ? 2 : 0) | (Main.expertMode ? 1 : 0);
            if (state == _state)
                return;
            _state = state;
            // Master: Terraria multiplies by six, which keeps it 1.5 times harder than Expert
            float multiplier = Main.expertMode ? 4f : 2f;
            foreach (var (name, field, _) in Fields)
                field.SetValue(null, Math.Max(1, (int)Math.Round(DifficultyScaling.Pick(WikiStages.Current(Pages[name], s => s.Damage)) / multiplier)));
        }

        /// <summary>Values of the fields in game, for the infoboxes of the wiki (data/ingame_*.json).</summary>
        internal static object Export() => Fields.ToDictionary(f => f.Name, f => (int)f.Field.GetValue(null));

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
        {
            foreach (string name in Pages.Keys)
                test.Expect(Fields.Any(f => f.Name == name), $"{name}: damage field found in Calamity");
            if (!FandomMode.IsFull)
            {
                test.Expect(Fields.All(f => (int)f.Field.GetValue(null) == f.Calamity), "boss projectiles keep the damage of Calamity");
                return;
            }
            bool revenge = CalamityWorld.revenge, death = CalamityWorld.death;
            int gameMode = Main.GameMode;
            try
            {
                for (int level = 0; level < 4; level++)
                {
                    Main.GameMode = level == 0 ? GameModeID.Normal : GameModeID.Expert;
                    CalamityWorld.revenge = level >= 2;
                    CalamityWorld.death = level == 3;
                    Update();
                    foreach (var (name, field, _) in Fields)
                    {
                        int page = WikiStages.Current(Pages[name], s => s.Damage)[level];
                        int dealt = (int)field.GetValue(null) * (level == 0 ? 2 : 4);
                        test.Expect(Math.Abs(dealt - page) <= 2, $"{name}: {page} damage at difficulty {level} ({dealt})");
                    }
                }
            }
            finally
            {
                Main.GameMode = gameMode;
                CalamityWorld.revenge = revenge;
                CalamityWorld.death = death;
                _state = -1;
            }
        });
    }
}
