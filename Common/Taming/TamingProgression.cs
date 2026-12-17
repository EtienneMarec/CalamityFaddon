using CalamityMod.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// No-kill route (validated on 31/10: "the player must be able to finish the game without killing a single boss"): sources of the items
    /// that the Taming methods ask for when the only way to get them was to kill a boss.
    /// </summary>
    public class TamingProgression : ModSystem
    {
        // King Slime: the Slime Gun only drops from him; Queen Slime: the Sparkle Slime Balloons only drop from her.
        // [validé 13/12] Calamity++-only recipes, on the Vanilla item recipes page (Recipes_Iron Anvil_register:
        // Slime Gun = 30 Gel + 4 iron/lead bars; [choix] 10 Sparkle Slime Balloons = 2 Pink Gel + 1 Crystal Shard),
        // applied by WikiRecipes.

        // Wall of Flesh: the Guide dies when summoning it. The game brings him back during boss fights (only
        // invasions and eclipses block arrivals), but at the next check (up to 2 min): during an
        // attempt, check every 5 s, by day and by night. Same for the Brimstone Elemental (NPCs moving in).
        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            var wall = TamingSystem.Active("Wall of Flesh");
            var brimstone = TamingSystem.Active("Brimstone Elemental");
            // [validé 31/10] Calamity++: the Guide does not come back during the first 3 minutes of the Wall of Flesh (the wall
            // moves: there is time to cross a little more than half a small world)
            if (wall != null && Main.GameUpdateCount - wall.Started < TamingSystem.WallGuideDelay * 60)
            {
                Main.checkForSpawns = 0;
                return;
            }
            if (wall != null || brimstone != null)
            {
                // Check every 5 s; [validé 31/10] Calamity++: one NPC every 30 s during the Brimstone Elemental
                int every = (wall != null ? 5 : TamingSystem.BrimstoneTownCheck) * 60;
                double rate = WorldGen.GetWorldUpdateRate();
                if (rate > 0)
                    Main.checkForSpawns = System.Math.Max(Main.checkForSpawns, (int)(7200 / rate) - every);
                // [technique] Terraria only looks for NPC arrivals by day (Main.UpdateTime): at night, the Guide
                // never came back (feedback of 08/12). During an attempt, the same search is run at night.
                if (!Main.dayTime)
                    SpawnTownNPCs?.Invoke(null, null);
            }
        }

        private static readonly System.Reflection.MethodInfo SpawnTownNPCs = typeof(Main).GetMethod("UpdateTime_SpawnTownNPCs",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    }

    /// <summary>
    /// The Dragonfolly asks for a Yharon Soul Fragment, which only drops from Yharon, who is only summoned with the
    /// Dragonfolly's feathers. [choix] Like the former "Hellcaster Fragments" (Trivia of the Yharon Soul Fragment page: "dropped by
    /// Solar Pillar enemies"), Solar Pillar enemies drop one in 20.
    /// </summary>
    public class SolarSoulFragments : GlobalNPC
    {
        private static readonly int[] SolarEnemies =
        {
            NPCID.SolarCorite, NPCID.SolarCrawltipedeHead, NPCID.SolarDrakomire, NPCID.SolarDrakomireRider,
            NPCID.SolarSroller, NPCID.SolarSolenian, NPCID.SolarSpearman,
        };

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => System.Array.IndexOf(SolarEnemies, entity.type) >= 0;

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot) =>
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<YharonSoulFragment>(), 20));
    }
}
