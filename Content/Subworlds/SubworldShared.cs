using System;
using System.Collections.Generic;
using CalamityMod;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Subworlds
{
    /// <summary>
    /// Avancement du monde principal recopié dans les dimensions (ce qui y règle les apparitions et le terrain) : drapeaux
    /// de Terraria et de Calamity. Calamity ignore les dimensions : sans cette copie, tout y serait « jamais vaincu ».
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
            ("fandom.mechanicalHorde", () => Common.Events.MechanicalHorde.Done, v => Common.Events.MechanicalHorde.Done = v),
            ("fandom.olistene", () => NPCs.Olistene.OlisteneSystem.Downed, v => NPCs.Olistene.OlisteneSystem.Downed = v),
            // La Ruga vaincue au moins une fois (le nombre exact reste dans le monde principal)
            ("fandom.laruga", () => NPCs.LaRuga.LaRugaSystem.Defeats > 0, v => { if (v && NPCs.LaRuga.LaRugaSystem.Defeats == 0) NPCs.LaRuga.LaRugaSystem.Defeats = 1; }),
        };

        /// <summary>Tous les drapeaux booléens de DownedBossSystem (boss et événements de Calamity) et TalkedToDraedon.</summary>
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
        }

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

        /// <summary>Dimension -> monde principal (en sortant) : un boss vaincu dans une dimension (Exo Mechs dans The
        /// Exosphere) l'est aussi dans le monde. Seulement des drapeaux qui passent à vrai.</summary>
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

    /// <summary>Règles communes aux dimensions du mod.</summary>
    public class SubworldPlayer : ModPlayer
    {
        /// <summary>Dimensions dont on sort avec le Magic Mirror et ses améliorations (et la Recall Potion, [choix]).</summary>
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
