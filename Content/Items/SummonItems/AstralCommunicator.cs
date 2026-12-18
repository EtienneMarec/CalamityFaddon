using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.SummonItems
{
    /// <summary>
    /// Wiki: Astral Communicator.txt — summons Empyreon outside the Martian Madness ("cannot be spawned [...] while the
    /// Martian Madness event is active"); not consumed. Rarity 13 (Pure Green), no value. Wiki recipe (Ancient
    /// Manipulator, WikiRecipes). [choix] On the surface only (Empyreon page: "on the Surface").
    /// </summary>
    public class AstralCommunicator : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 18;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 60;
            Item.useAnimation = Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.PureGreen>();
            Item.value = 0;
        }

        public override bool CanUseItem(Player player)
            => player.ZoneOverworldHeight && Main.invasionType != InvasionID.MartianMadness
            && !NPC.AnyNPCs(ModContent.NPCType<NPCs.Empyreon.Empyreon>());

        public override bool? UseItem(Player player)
        {
            int type = ModContent.NPCType<NPCs.Empyreon.Empyreon>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }
}
