using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.SummonItems
{
    /// <summary>
    /// Wiki : Oddest Mushroom.txt — appelle Profusion, the Viral God dans un biome de champignons lumineux, à toute heure ;
    /// pas consommé. Rareté 13 (Pure Green), sans valeur. Recette du wiki (Ancient Manipulator, WikiRecipes).
    /// </summary>
    public class OddestMushroom : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 18;
        }

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 48;
            Item.useAnimation = Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.PureGreen>();
            Item.value = 0;
        }

        public override bool CanUseItem(Player player)
            => player.ZoneGlowshroom && !NPC.AnyNPCs(ModContent.NPCType<NPCs.Profusion.Profusion>());

        public override bool? UseItem(Player player)
        {
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Roar, player.Center);
            int type = ModContent.NPCType<NPCs.Profusion.Profusion>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }
}
