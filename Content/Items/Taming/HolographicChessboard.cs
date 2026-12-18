using CalamityFandom.Common.Taming;
using CalamityFandom.Common.Taming.Chess;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Taming
{
    /// Wiki: Holographic Chessboard.txt
    /// <summary>
    /// Holographic Chessboard: cited by the Taming page ("Beat the Brain of Cthulhu at chess using the Holographic
    /// Chessboard"), no page. [validé 31/10] Starts chess puzzles: 3 mates in one drawn from 45 against the Brain
    /// of Cthulhu, mates in two against XP-00 Hypnos (harder). Without a boss: practice. [choix] Crafted at the Work Bench
    /// (glass, wood, fallen star) so the method is doable without killing a boss; the user's sprite (14/12).
    /// [validé 31/10] Near another NPC (10 blocks, not a boss): same staging, a game for fun.
    /// </summary>
    public class HolographicChessboard : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 20);
        }

        // Not before the end of the boss's spawn roar
        public override bool CanUseItem(Player player) => ChessUISystem.Session == null && !ChessScene.BossStillRoaring(player);

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            NPC mob = null;
            foreach (var npc in Main.ActiveNPCs)
            {
                // XP-00 Hypnos (01/12): mates in two
                if (npc.type == ModContent.NPCType<NPCs.Hypnos.XP00Hypnos>() && npc.Distance(player.Center) < 3000f
                    && !TamingSystem.Untamable.Contains(NPCs.Hypnos.XP00Hypnos.TamingKey))
                {
                    ChessUISystem.Open(NPCs.Hypnos.XP00Hypnos.TamingKey, true, npc);
                    return true;
                }
                if (npc.type == NPCID.BrainofCthulhu && npc.Distance(player.Center) < 3000f && !TamingSystem.Untamable.Contains("Brain of Cthulhu"))
                {
                    ChessUISystem.Open("Brain of Cthulhu", false, npc);
                    return true;
                }
                // Another NPC within 10 blocks: a game for fun (the nearest one)
                if (ChessScene.CanPlay(npc) && npc.WithinRange(player.Center, ChessScene.MobRange)
                    && (mob == null || npc.DistanceSQ(player.Center) < mob.DistanceSQ(player.Center)))
                    mob = npc;
            }
            ChessUISystem.Open(null, NPC.downedMoonlord, mob);
            return true;
        }

        // Recipe: the wiki's Recipes_Work Bench_register page (10 Glass, 10 Any Wood, 1 Fallen Star), applied by WikiRecipes
    }
}
