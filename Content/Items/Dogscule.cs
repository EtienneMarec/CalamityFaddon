using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items
{
    /// <summary>
    /// Wiki: Dogscule.txt — pre-Hardmode item; "Using it will do nothing". Sells for 1 copper.
    /// [choix] Usable (swing, no effect), white (no rarity on the page); the page does not say where it comes from:
    /// no source.
    /// </summary>
    public class Dogscule : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 54;
            Item.height = 78;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(copper: 1);
        }

        public override bool? UseItem(Player player) => true;
    }
}
