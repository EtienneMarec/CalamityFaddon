using CalamityFandom.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Potions
{
    /// <summary>
    /// Wiki: Flask of Plague.txt — flask invented by the wiki, modelled on Calamity's (Flask of Brimstone...):
    /// Weapon Imbue: Plague 20 min, melee, whip and spy attacks inflict Plague for 3 s. Dropped by the
    /// Plaguebringer Goliath (WikiLoot). Wiki values: use 17, stack 9999, research 20, rarity 7, sells for 40 silver.
    /// [choix] The jungle crates (Notes) are not done yet.
    /// </summary>
    public class FlaskOfPlague : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 20;
            ItemID.Sets.DrinkParticleColors[Type] = new[] { new Color(150, 200, 40), new Color(90, 160, 30), new Color(60, 110, 40) };
        }

        public override void SetDefaults()
        {
            Item.DefaultToFood(18, 40, ModContent.BuffType<WeaponImbuePlague>(), 60 * 60 * 20, true);
            Item.useTime = Item.useAnimation = 17;
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 40);
            Item.rare = ItemRarityID.Lime;
        }
    }
}
