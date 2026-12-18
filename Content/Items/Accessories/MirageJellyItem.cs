using CalamityMod;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Mirage Jelly _item_.txt — covering invented by the wiki, dropped by Mirage Jellies (WikiLoot): stealth
    /// attacks cost 5% less stealth, stacks with the Coin of Deceit. Rarity 7, sells for 1 gold. Used for the
    /// Grand Gelatin. [choix] Done through Calamity's stealth loss reduction (flatStealthLossReduction): the threshold
    /// to trigger the stealth strike does not change, only the stealth consumed goes down.
    /// </summary>
    public class MirageJellyItem : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 32;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 1);
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<MirageJellyPlayer>().Equipped = true;
    }

    public class MirageJellyPlayer : ModPlayer
    {
        public bool Equipped;

        public override void ResetEffects() => Equipped = false;

        // After the armors (which set the max stealth): 5% of the max stealth, in points (x100)
        public override void PostUpdateEquips()
        {
            if (Equipped)
                Player.Calamity().flatStealthLossReduction += (int)(Player.Calamity().rogueStealthMax * 100f * 0.05f);
        }
    }
}
