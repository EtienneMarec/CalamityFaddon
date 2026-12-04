using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.SummonItems
{
    /// <summary>
    /// Wiki : Astral Communicator.txt — appelle Empyreon hors de la Martian Madness (« cannot be spawned [...] while the
    /// Martian Madness event is active ») ; pas consommé. Rareté 13 (Pure Green), sans valeur. Recette du wiki (Ancient
    /// Manipulator, WikiRecipes). [choix] À la surface seulement (page Empyreon : « on the Surface »).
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
