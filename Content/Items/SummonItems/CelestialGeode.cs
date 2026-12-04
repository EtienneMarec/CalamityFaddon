using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.SummonItems
{
    /// <summary>
    /// Wiki : Celestial Geode.txt — appelle The Starborn Moth dans le Hallow de jour, ou dans l'espace à toute heure ; pas
    /// consommé. Rareté 12 (Turquoise), sans valeur. Recette du wiki (Ancient Manipulator, WikiRecipes).
    /// </summary>
    public class CelestialGeode : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 18;
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 28;
            Item.useAnimation = Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.Turquoise>();
            Item.value = 0;
        }

        public static bool CanSummonAt(Player player) => player.ZoneSkyHeight || (player.ZoneHallow && Main.dayTime);

        public override bool CanUseItem(Player player)
            => CanSummonAt(player) && !NPC.AnyNPCs(ModContent.NPCType<NPCs.StarbornMoth.StarbornMoth>());

        public override bool? UseItem(Player player)
        {
            int type = ModContent.NPCType<NPCs.StarbornMoth.StarbornMoth>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }
}
