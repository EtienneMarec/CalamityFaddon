using CalamityMod;
using CalamityFandom.Content.NPCs.Lot1203;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Gem Sword.txt — 45 damage, knockback 2, 24 use time, "shoots gems at the closest mob"; dropped by the
    /// Gem Devourer. [choix] Green rarity, 1 gold; one random gem per swing at the closest enemy within
    /// 50 blocks (otherwise towards the cursor), 70% damage, speed 12.
    /// </summary>
    public class GemSword : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 45;
            Item.damage = 45;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 2f;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 1);
            Item.shoot = ModContent.ProjectileType<GemSwordGem>();
            Item.shootSpeed = 12f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            NPC target = null;
            float best = 50 * 16f;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.CanBeChasedBy() && n.Distance(player.Center) < best)
                {
                    best = n.Distance(player.Center);
                    target = n;
                }
            Vector2 dir = target != null ? player.SafeDirectionTo(target.Center) : velocity.SafeNormalize(Vector2.UnitX);
            Projectile.NewProjectile(source, player.Center, dir * Item.shootSpeed, type, (int)(damage * 0.7f), knockback, player.whoAmI, Main.rand.Next(GemDevourer.Gems));
            return false;
        }
    }

    public class GemSwordGem : GemDevourerGem
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
        }
    }
}
