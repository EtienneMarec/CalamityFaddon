using CalamityMod;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Items.PermanentBoosters
{
    /// <summary>Permanent upgrade obtained through Shimmer (Coco's Feather, Ha-pu Fruit pages): only once per player.</summary>
    public abstract class ShimmerBooster : ModItem
    {
        protected abstract bool Used(ShimmerBoosterPlayer p);
        protected abstract void Use(ShimmerBoosterPlayer p);
        protected virtual int UseStyle => ItemUseStyleID.HoldUp;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 30;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = UseStyle;
            Item.consumable = true;
            Item.rare = ItemRarityID.Expert;
            Item.value = 0;
        }

        public override bool CanUseItem(Player player) => !Used(player.GetModPlayer<ShimmerBoosterPlayer>());

        public override bool? UseItem(Player player)
        {
            Use(player.GetModPlayer<ShimmerBoosterPlayer>());
            if (player.whoAmI == Main.myPlayer)
                SoundEngine.PlaySound(SoundID.Item4, player.Center);
            return true;
        }
    }

    /// <summary>
    /// Wiki: Coco's Feather.txt — "Permanently increases the duration of Adrenaline Mode by 0.5 seconds"; Shimmer of
    /// the Electrolyte Gel Pack, the Starlight Fuel Cell or the Ectoheart (WikiRecipes). Rarity -12 (Expert), no value.
    /// [choix] Only once per player.
    /// </summary>
    public class CocosFeather : ShimmerBooster
    {
        protected override bool Used(ShimmerBoosterPlayer p) => p.CocosFeather;
        protected override void Use(ShimmerBoosterPlayer p) => p.CocosFeather = true;
    }

    /// <summary>
    /// Wiki: Ha-pu Fruit.txt — "Permanently increases Rage Mode damage by 5%"; Shimmer of the Mushroom Plasma Root,
    /// the Infernal Blood or the Red Lightning Container (WikiRecipes). Rarity -12 (Expert), no value.
    /// [choix] Only once per player.
    /// </summary>
    public class HapuFruit : ShimmerBooster
    {
        protected override int UseStyle => ItemUseStyleID.EatFood;
        protected override bool Used(ShimmerBoosterPlayer p) => p.HapuFruit;
        protected override void Use(ShimmerBoosterPlayer p) => p.HapuFruit = true;
    }

    public class ShimmerBoosterPlayer : ModPlayer
    {
        public bool CocosFeather, HapuFruit;

        public override void SaveData(TagCompound tag)
        {
            tag["cocosFeather"] = CocosFeather;
            tag["hapuFruit"] = HapuFruit;
        }

        public override void LoadData(TagCompound tag)
        {
            CocosFeather = tag.GetBool("cocosFeather");
            HapuFruit = tag.GetBool("hapuFruit");
        }

        // Calamity resets both values in ResetEffects; the Draedon's Heart changes the duration in its effects
        public override void PostUpdateEquips()
        {
            var cal = Player.Calamity();
            if (CocosFeather)
                cal.AdrenalineDuration += 30;
            if (HapuFruit)
                cal.RageDamageBoost += 0.05f;
        }
    }
}
