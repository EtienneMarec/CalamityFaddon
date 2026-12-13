using CalamityMod.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// Route sans tuer (validé 31/10 : « le joueur doit pouvoir finir le jeu sans tuer un seul boss ») : sources des objets
    /// que demandent les méthodes de Taming quand le seul moyen de les avoir était de tuer un boss.
    /// </summary>
    public class TamingProgression : ModSystem
    {
        // King Slime : le Slime Gun ne tombe que de lui ; Queen Slime : les Sparkle Slime Balloons ne tombent que d'elle.
        // [validé 13/12] Recettes de Calamity++ seulement, sur la page Vanilla item recipes (Recipes_Iron Anvil_register :
        // Slime Gun = 30 Gel + 4 barres de fer/plomb ; [choix] 10 Sparkle Slime Balloons = 2 Pink Gel + 1 Crystal Shard),
        // appliquées par WikiRecipes.

        // Wall of Flesh : le Guide meurt en l'invoquant. Le jeu le fait revenir pendant les combats de boss (seulement les
        // invasions et les éclipses bloquent les arrivées), mais au contrôle suivant (jusqu'à 2 min) : pendant une
        // tentative, contrôle toutes les 5 s, de jour comme de nuit. Même chose pour la Brimstone Elemental (PNJ qui emménagent).
        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            var wall = TamingSystem.Active("Wall of Flesh");
            var brimstone = TamingSystem.Active("Brimstone Elemental");
            // [validé 31/10] Calamity++ : le Guide ne revient pas pendant les 3 premières minutes du Wall of Flesh (le mur
            // avance : on a le temps de traverser un peu plus d'un demi petit monde)
            if (wall != null && Main.GameUpdateCount - wall.Started < TamingSystem.WallGuideDelay * 60)
            {
                Main.checkForSpawns = 0;
                return;
            }
            if (wall != null || brimstone != null)
            {
                // Contrôle toutes les 5 s ; [validé 31/10] Calamity++ : un PNJ toutes les 30 s pendant la Brimstone Elemental
                int every = (wall != null ? 5 : TamingSystem.BrimstoneTownCheck) * 60;
                double rate = WorldGen.GetWorldUpdateRate();
                if (rate > 0)
                    Main.checkForSpawns = System.Math.Max(Main.checkForSpawns, (int)(7200 / rate) - every);
                // [technique] Terraria ne cherche les arrivées de PNJ que de jour (Main.UpdateTime) : la nuit, le Guide ne
                // revenait jamais (retour du 08/12). Pendant une tentative, on lance la même recherche la nuit.
                if (!Main.dayTime)
                    SpawnTownNPCs?.Invoke(null, null);
            }
        }

        private static readonly System.Reflection.MethodInfo SpawnTownNPCs = typeof(Main).GetMethod("UpdateTime_SpawnTownNPCs",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    }

    /// <summary>
    /// The Dragonfolly demande un Yharon Soul Fragment, qui ne tombe que de Yharon, qu'on n'invoque qu'avec les plumes du
    /// Dragonfolly. [choix] Comme les « Hellcaster Fragments » d'avant (Trivia de la page Yharon Soul Fragment : « dropped by
    /// Solar Pillar enemies »), les ennemis du Solar Pillar en lâchent un sur 20.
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
