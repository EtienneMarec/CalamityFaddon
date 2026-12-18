using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Armor
{
    /// <summary>
    /// Wiki: Wulfrum Hardhat.txt — pre-Hardmode helmet, 2 defense, immunity to traps; obtained by taming The
    /// Inventors (reward from the Taming page). [choix] Traps = projectiles flagged "trap" by the game (darts,
    /// spears, spiky balls, flames, trap explosives) and boulders.
    /// [technique] Worn sheet made from the wiki's "Equipped" image (hat copied onto each frame).
    /// </summary>
    [AutoloadEquip(EquipType.Head)]
    public class WulfrumHardhat : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 16;
            Item.defense = 2;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 32);
        }

        public override void UpdateEquip(Player player) => player.GetModPlayer<HardhatPlayer>().TrapImmune = true;
    }

    public class HardhatPlayer : ModPlayer
    {
        public bool TrapImmune;

        public override void ResetEffects() => TrapImmune = false;

        public override bool CanBeHitByProjectile(Projectile proj) =>
            !(TrapImmune && (proj.trap || proj.type == ProjectileID.Boulder || proj.type == ProjectileID.RollingCactus));
    }
}
