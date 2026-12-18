using CalamityMod;
using CalamityMod.World;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Items.PermanentBoosters
{
    /// <summary>
    /// Wiki: Metabolic Converter.txt — item invented by the wiki, in The Inventors' bag in Revengeance
    /// (Treasure Bag page): permanently unlocks Rage and Adrenaline, only once. [validé 31/10] In both
    /// modes: without it, both gauges stay locked in Revengeance (except Shattered Community / Draedon's Heart,
    /// which already enable them in Calamity).
    /// </summary>
    public class MetabolicConverter : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 30;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Green;
            Item.value = 0;
        }

        public override bool CanUseItem(Player player) => !player.GetModPlayer<MetabolicPlayer>().Converted;

        public override bool? UseItem(Player player)
        {
            player.GetModPlayer<MetabolicPlayer>().Converted = true;
            if (player.whoAmI == Main.myPlayer)
                SoundEngine.PlaySound(SoundID.Item4, player.Center);
            return true;
        }
    }

    public class MetabolicPlayer : ModPlayer
    {
        public bool Converted;

        public override void SaveData(TagCompound tag) => tag["metabolicConverter"] = Converted;

        public override void LoadData(TagCompound tag) => Converted = tag.GetBool("metabolicConverter");

        // After the accessories (Shattered Community, Draedon's Heart) and before the gauges update
        public override void PostUpdateEquips()
        {
            if (Converted || !CalamityWorld.revenge)
                return;
            var cal = Player.Calamity();
            if (!cal.shatteredCommunity)
                cal.externalRageEnabled = false;
            if (!cal.draedonsHeart)
                cal.externalAdrenalineEnabled = false;
        }
    }
}
