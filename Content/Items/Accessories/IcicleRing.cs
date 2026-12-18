using CalamityMod.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Icicle Ring.txt — life drops by 15 HP/s down to a third of max life (rounded up); in exchange,
    /// spells no longer cost mana and magic deals 50% more damage. Dropped at 1% by Frost Imps.
    /// TODO: Frost Imp (invented enemy, not created yet): the ring has no source yet.
    /// </summary>
    public class IcicleRing : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 30;
            Item.accessory = true;
            Item.value = Item.sellPrice(platinum: 1, gold: 9, silver: 9, copper: 7);
            Item.rare = ModContent.RarityType<BurnishedAuric>();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.manaCost -= 1f;
            player.GetDamage(DamageClass.Magic) += 0.5f;
            player.GetModPlayer<IcicleRingPlayer>().Active = true;
        }
    }

    public class IcicleRingPlayer : ModPlayer
    {
        public bool Active;

        public override void ResetEffects() => Active = false;

        public override void UpdateBadLifeRegen()
        {
            // 15 HP/s while life is above a third of max life
            if (!Active || Player.statLife <= (Player.statLifeMax2 + 2) / 3)
                return;
            if (Player.lifeRegen > 0)
                Player.lifeRegen = 0;
            Player.lifeRegenTime = 0;
            Player.lifeRegen -= 30;
        }
    }
}
