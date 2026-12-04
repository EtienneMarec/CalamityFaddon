using CalamityFandom.Common.Modes;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.Garon
{
    /// <summary>
    /// Wiki : Delicious Worm.txt — page écrite pour le mod (citée par la page Garon, sans page sur le Fandom) : Calamity++
    /// seulement. Appât : pêché dans le Baron Strait, il fait venir Garon (<see cref="GaronFishing"/>).
    /// [choix] Puissance d'appât 50, recette (Master Bait + Delicious Meat, Cooking Pot), rareté et prix ; image du Master Bait
    /// teintée de rouge (pas d'image sur le wiki).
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
