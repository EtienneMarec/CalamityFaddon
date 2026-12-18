using CalamityFandom.Common.Modes;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.Garon
{
    /// <summary>
    /// Wiki: Delicious Worm.txt — page written for the mod (cited by the Garon page, no page on the Fandom): Calamity++
    /// only. Bait: fished in the Baron Strait, it brings Garon (<see cref="GaronFishing"/>).
    /// [choix] Bait power 50, recipe (Master Bait + Delicious Meat, Cooking Pot), rarity and price; Master Bait image
    /// tinted red (no image on the wiki).
    /// </summary>
    public class DeliciousWorm : ModItem, ICalamityPlusOnly
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.MasterBait;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 5;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.maxStack = 9999;
            Item.consumable = true;
            Item.bait = 50;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 1);
            Item.color = new Color(255, 140, 120);
        }
    }
}
