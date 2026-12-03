using CalamityFandom.Content.NPCs.Lot1203;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki : Gem Sword.txt — 45 dégâts, recul 2, 24 d'utilisation, « shoots gems at the closest mob » ; lâchée par le
    /// Gem Devourer. [choix] Rareté verte, 1 or ; une gemme au hasard par coup vers l'ennemi le plus proche à moins de
    /// 50 blocs (sinon vers le curseur), 70 % des dégâts, vitesse 12.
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
            Vector2 dir = target != null ? player.DirectionTo(target.Center) : velocity.SafeNormalize(Vector2.UnitX);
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
