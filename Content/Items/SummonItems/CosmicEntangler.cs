using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.SummonItems
{
    /// <summary>
    /// Wiki: Martian Boss Summoning Items.txt (Cosmic Entangler) — summons the Distortion Essence Sphere outside the Martian Madness,
    /// with its full life ("as if they were in their own waves"); not consumed. Wiki recipe (Ancient Manipulator,
    /// WikiRecipes). [choix] Rarity 13 and no value, like the Astral Communicator (no infobox); usable anywhere.
    /// </summary>
    public class CosmicEntangler : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 18;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 32;
            Item.useAnimation = Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.PureGreen>();
            Item.value = 0;
        }

        public override bool CanUseItem(Player player)
            => Main.invasionType != InvasionID.MartianMadness && !NPC.AnyNPCs(ModContent.NPCType<NPCs.DistortionEssenceSphere.DistortionEssenceSphere>());

        public override bool? UseItem(Player player)
        {
            int type = ModContent.NPCType<NPCs.DistortionEssenceSphere.DistortionEssenceSphere>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }
}
