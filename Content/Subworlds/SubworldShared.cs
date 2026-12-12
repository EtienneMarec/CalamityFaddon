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
            ("cal.HiveMind", () => DownedBossSystem.downedHiveMind, v => DownedBossSystem.downedHiveMind = v),
            ("cal.Perforator", () => DownedBossSystem.downedPerforator, v => DownedBossSystem.downedPerforator = v),
            ("cal.Cryogen", () => DownedBossSystem.downedCryogen, v => DownedBossSystem.downedCryogen = v),
            ("cal.CalamitasClone", () => DownedBossSystem.downedCalamitasClone, v => DownedBossSystem.downedCalamitasClone = v),
            ("cal.Ravager", () => DownedBossSystem.downedRavager, v => DownedBossSystem.downedRavager = v),
            ("cal.AstrumDeus", () => DownedBossSystem.downedAstrumDeus, v => DownedBossSystem.downedAstrumDeus = v),
            ("cal.Providence", () => DownedBossSystem.downedProvidence, v => DownedBossSystem.downedProvidence = v),
            ("cal.DoG", () => DownedBossSystem.downedDoG, v => DownedBossSystem.downedDoG = v),
            ("cal.Yharon", () => DownedBossSystem.downedYharon, v => DownedBossSystem.downedYharon = v),
            ("cal.ExoMechs", () => DownedBossSystem.downedExoMechs, v => DownedBossSystem.downedExoMechs = v),
            ("cal.Calamitas", () => DownedBossSystem.downedCalamitas, v => DownedBossSystem.downedCalamitas = v),
        };

        public static void Copy()
        {
            foreach (var (key, get, _) in Flags)
                SubworldSystem.CopyWorldData("CalamityFandom." + key, get());
        }

        public static void Read()
        {
            foreach (var (key, _, set) in Flags)
                set(SubworldSystem.ReadCopiedWorldData<bool>("CalamityFandom." + key));
        }
    }

    /// <summary>Règles communes aux dimensions du mod.</summary>
    public class SubworldPlayer : ModPlayer
    {
        /// <summary>Dimensions dont on sort avec le Magic Mirror et ses améliorations (et la Recall Potion, [choix]).</summary>
        public static bool MirrorExits => SubworldSystem.Current is TheVoid.TheVoid or Caelus.Caelus;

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
