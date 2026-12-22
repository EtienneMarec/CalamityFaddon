using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Events
{
    /// <summary>
    /// Wiki: Jelly Monsoon.txt — Terraria's Slime Rain once King Slime has been defeated: slimes of each stage of the game
    /// join it as the bosses fall. Left out: the slimes that Terraria's own rain already brings, and those that do not exist in the
    /// game (Beetle, Cheese, Divine, Yharon, Exo, Rust, Natrisodic and Esseric Slimes, Slimaroz).
    /// </summary>
    public class JellyMonsoon : ModSystem
    {
        private const int Interval = 100;
        private const int MaxNearby = 7;

        public static readonly (Func<bool> unlocked, string[] slimes)[] Stages =
        {
            (() => true, new[] { "Dollarbob", "Golden Slime", "Ice Slime", "Spiked Ice Slime", "Spiked Jungle Slime", "Sand Slime", "Mother Slime", "Umbrella Slime" }),
            (() => Content.NPCs.Inventors.InventorsDowned.Downed || Content.NPCs.WulfrumExcavator.ExcavatorSystem.Downed, new[] { "Wulfrum Slime" }),
            (() => NPC.downedBoss3, new[] { "Dungeon Slime", "Arsenous Slime" }),
            (() => Main.hardMode, new[] { "Astral Slime", "Corrupt Slime", "Crimslime", "Lava Slime", "Toxic Sludge" }),
            (() => Content.NPCs.Cumulomenace.CumulomenaceSystem.Downed, new[] { "Rainbow Slime" }),
            (() => NPC.downedQueenSlime, new[] { "Bouncy Slime", "Crystal Slime", "Gastropod", "Heavenly Slime", "Illuminant Slime" }),
            (() => DownedBossSystem.downedCryogen, new[] { "Cryo Slime" }),
            (() => DownedBossSystem.downedBrimstoneElemental, new[] { "Charred Slime" }),
            (() => DownedBossSystem.downedAquaticScourge, new[] { "Irradiated Slime" }),
            (() => NPC.downedPlantBoss, new[] { "Perennial Slime" }),
            (() => NPC.downedGolemBoss, new[] { "Chaos Slime", "Pestilent Slime" }),
            (() => DownedBossSystem.downedRavager, new[] { "War Slime" }),
            (() => NPC.downedMoonlord, new[] { "Side Mollusk" }),
            (() => DownedBossSystem.downedProvidence, new[] { "Bloom Slime" }),
            (() => DownedBossSystem.downedPolterghast, new[] { "Death Slime", "Gamma Slime" }),
            (() => DownedBossSystem.downedDoG, new[] { "Cosmilite Slime" }),
            (() => DownedBossSystem.downedYharon, new[] { "Auric Slime" }),
            (() => Content.NPCs.WallofBronze.WallofBronzeSystem.Downed, new[] { "Glacial Slime" }),
            (() => Content.NPCs.Umbrus.UmbrusSystem.Downed, new[] { "Accidated Slime" }),
        };

        private static int Resolve(string slime) => WikiNames.FindNPCs(slime).FirstOrDefault();

        /// <summary>Slimes that can fall now: names that this version of the game does not have are left out.</summary>
        public static List<int> Pool() =>
            Stages.Where(s => s.unlocked()).SelectMany(s => s.slimes).Select(Resolve).Where(t => t > 0).Distinct().ToList();

        public override void PostUpdateWorld()
        {
            if (!Main.slimeRain || !NPC.downedSlimeKing || Main.GameUpdateCount % Interval != 0 || SubworldLibrary.SubworldSystem.AnyActive())
                return;
            List<int> pool = Pool();
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.dead || !player.ZoneOverworldHeight && !player.ZoneSkyHeight || InTown(player))
                    continue;
                int near = 0;
                foreach (NPC npc in Main.ActiveNPCs)
                    if (pool.Contains(npc.type) && npc.Distance(player.Center) < 2000f)
                        near++;
                if (near >= MaxNearby)
                    continue;
                // Out of sight above the player, like the slimes of the rain
                int x = (int)player.Center.X + Main.rand.Next(200, 800) * (Main.rand.NextBool() ? 1 : -1);
                int y = Math.Max(200, (int)player.Center.Y - 800);
                if (WorldGen.InWorld(x / 16, y / 16, 20) && !WorldGen.SolidTile(x / 16, y / 16))
                    NPC.NewNPC(NPC.GetSource_NaturalSpawn(), x, y, Main.rand.Next(pool), Target: player.whoAmI);
            }
        }

        private static bool InTown(Player player) => player.townNPCs > 2f;

        public override void Load() => SelfTest.ExtraChecks.Add(t =>
        {
            string[] missing = Stages.SelectMany(s => s.slimes).Where(s => Resolve(s) <= 0).ToArray();
            t.Expect(missing.Length == 0, $"Jelly Monsoon : slimes introuvables : {string.Join(", ", missing)}");
        });
    }
}
