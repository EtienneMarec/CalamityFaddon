using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Subworlds
{
    /// <summary>
    /// Main world progression copied into the dimensions (it drives spawns and terrain there): Terraria and
    /// Calamity flags. Calamity ignores dimensions: without this copy, everything there would be "never defeated".
    /// </summary>
    public static class SubworldProgress
    {
        private static readonly (string key, Func<bool> get, Action<bool> set)[] Flags =
        {
            ("hardMode", () => Main.hardMode, v => Main.hardMode = v),
            ("downedBoss1", () => NPC.downedBoss1, v => NPC.downedBoss1 = v),
            ("downedBoss2", () => NPC.downedBoss2, v => NPC.downedBoss2 = v),
            ("downedBoss3", () => NPC.downedBoss3, v => NPC.downedBoss3 = v),
            ("downedQueenBee", () => NPC.downedQueenBee, v => NPC.downedQueenBee = v),
            ("downedMechBoss1", () => NPC.downedMechBoss1, v => NPC.downedMechBoss1 = v),
            ("downedMechBoss2", () => NPC.downedMechBoss2, v => NPC.downedMechBoss2 = v),
            ("downedMechBoss3", () => NPC.downedMechBoss3, v => NPC.downedMechBoss3 = v),
            ("downedMechBossAny", () => NPC.downedMechBossAny, v => NPC.downedMechBossAny = v),
            ("downedPlantBoss", () => NPC.downedPlantBoss, v => NPC.downedPlantBoss = v),
            ("downedGolemBoss", () => NPC.downedGolemBoss, v => NPC.downedGolemBoss = v),
            ("downedAncientCultist", () => NPC.downedAncientCultist, v => NPC.downedAncientCultist = v),
            ("downedMoonlord", () => NPC.downedMoonlord, v => NPC.downedMoonlord = v),
            ("downedMartians", () => NPC.downedMartians, v => NPC.downedMartians = v),
            ("fandom.mechanicalHorde", () => Common.Events.MechanicalHorde.Done, v => Common.Events.MechanicalHorde.Done = v),
            ("fandom.olistene", () => NPCs.Olistene.OlisteneSystem.Downed, v => NPCs.Olistene.OlisteneSystem.Downed = v),
            // La Ruga defeated at least once (the exact count stays in the main world)
            ("fandom.laruga", () => NPCs.LaRuga.LaRugaSystem.Defeats > 0, v => { if (v && NPCs.LaRuga.LaRugaSystem.Defeats == 0) NPCs.LaRuga.LaRugaSystem.Defeats = 1; }),
        };

        /// <summary>All boolean flags of DownedBossSystem (Calamity bosses and events) and TalkedToDraedon.</summary>
        private static IEnumerable<(string key, Func<bool> get, Action<bool> set)> AllFlags()
        {
            foreach (var f in Flags)
                yield return f;
            const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;
            foreach (var prop in typeof(DownedBossSystem).GetProperties(all))
                if (prop.PropertyType == typeof(bool) && prop.CanRead && prop.CanWrite)
                    yield return ("cal." + prop.Name, () => (bool)prop.GetValue(null), v => prop.SetValue(null, v));
            foreach (var field in typeof(DownedBossSystem).GetFields(all))
                if (field.FieldType == typeof(bool) && !field.IsInitOnly)
                    yield return ("cal." + field.Name, () => (bool)field.GetValue(null), v => field.SetValue(null, v));
            yield return ("cal.TalkedToDraedon", () => CalamityMod.World.CalamityWorld.TalkedToDraedon, v => CalamityMod.World.CalamityWorld.TalkedToDraedon = v);
            // The mod's own bosses: every "public static bool Downed" (Starborn Moth for the Martian Madness waves...)
            downedFields ??= typeof(SubworldProgress).Assembly.GetTypes()
                .Select(t => t.GetField("Downed", all))
                .Where(f => f != null && f.FieldType == typeof(bool) && !f.IsInitOnly)
                .ToArray();
            foreach (var field in downedFields)
                yield return ("mod." + field.DeclaringType.FullName, () => (bool)field.GetValue(null), v => field.SetValue(null, v));
        }

        private static System.Reflection.FieldInfo[] downedFields;

        /// <summary>For the self-test: whether this flag is copied into the dimensions.</summary>
        public static bool HasFlag(string key) => AllFlags().Any(f => f.key == key);

        /// <summary>Monde principal -> dimension (en entrant).</summary>
        public static void Copy()
        {
            foreach (var (key, get, _) in AllFlags())
                SubworldSystem.CopyWorldData("CalamityFandom." + key, get());
        }

        public static void Read()
        {
            foreach (var (key, _, set) in AllFlags())
                set(SubworldSystem.ReadCopiedWorldData<bool>("CalamityFandom." + key));
        }

        /// <summary>Dimension -> main world (when leaving): a boss defeated in a dimension (Exo Mechs in The
        /// Exosphere) is also defeated in the world. Only flags that turn true.</summary>
        public static void CopyBack()
        {
            foreach (var (key, get, _) in AllFlags())
                SubworldSystem.CopyWorldData("CalamityFandom.back." + key, get());
        }

        public static void ReadBack()
        {
            foreach (var (key, get, set) in AllFlags())
                if (SubworldSystem.ReadCopiedWorldData<bool>("CalamityFandom.back." + key) && !get())
                    set(true);
        }
    }

    /// <summary>Dimensions entirely "above the surface" (daylight, no cave background): Caelus, Exosphere, Dragon's Aerie.</summary>
    public static class OpenSky
    {
        /// <summary>
        /// Surface and caverns at the very bottom, but no lower: WorldGen.PlantAlch draws a row between
        /// (caverns + height) / 2 and height - 20, and throws (skipping the end of the world update) if they cross.
        /// </summary>
        public static void SetLayers(int height)
        {
            Main.worldSurface = height - 44;
            Main.rockLayer = height - 42;
        }
    }

    /// <summary>Rules shared by the mod's dimensions.</summary>
    public class SubworldPlayer : ModPlayer
    {
        /// <summary>Dimensions left with the Magic Mirror and its upgrades (and the Recall Potion, [choix]).</summary>
        public static bool MirrorExits => SubworldSystem.Current is TheVoid.TheVoid or Caelus.Caelus or Exosphere.TheExosphere or DragonsAerie.DragonsAerie;

        public override void Load() => On_Player.Spawn += OnSpawn;

        private static void OnSpawn(On_Player.orig_Spawn orig, Player self, PlayerSpawnContext context)
        {
            if (context == PlayerSpawnContext.RecallFromItem && MirrorExits && self.whoAmI == Main.myPlayer)
            {
                TheVoid.VoidSystem.ReturnToEntrance = false;
                SubworldSystem.Exit();
                return;
            }
            orig(self, context);
        }
    }
}
