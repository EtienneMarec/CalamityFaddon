// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Disseminator.txt — shotgun, upgrade of the Conference Call: three volleys, one from the weapon, one
    /// falling from above and one rising from below, both toward the cursor, which go through blocks and are less
    /// accurate (page text and gif; the 2.0.1.005 code aimed at up to 8 enemies, which the wiki does not describe).
    /// 50% chance not to consume ammo. Wiki values: 52 damage, knockback 4.5, speed 23, velocity 13,
    /// rarity 10, sells for 20 gold. Removed from Calamity after 2.0.1.005; recipe from the wiki data.
    /// </summary>
    public class Disseminator : ModItem
    {
        /// <summary>Pellets per volley and share of the damage of the volleys from above and below (2.0.1.005 code).</summary>
        private const int BulletsPerBlast = 4;
        private const float ExtraDamage = 0.7f;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 52;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 66;
            Item.height = 24;
            Item.useTime = Item.useAnimation = 23;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4.5f;
            Item.value = Item.sellPrice(gold: 20);
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item38;
            Item.autoReuse = true;
            Item.shootSpeed = 13f;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.useAmmo = AmmoID.Bullet;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-10, 0);

        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextBool();

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < BulletsPerBlast; i++)
            {
                Vector2 spread = velocity + new Vector2(Main.rand.Next(-15, 16), Main.rand.Next(-15, 16)) * 0.05f;
                Main.projectile[Projectile.NewProjectile(source, position, spread, type, damage, knockback, player.whoAmI)].extraUpdates += 2;
            }

            // Volleys from above and below, toward the cursor
            Vector2 cursor = Main.MouseWorld;
            int extraDamage = (int)(damage * ExtraDamage);
            foreach (float side in new[] { -1f, 1f })
            {
                Vector2 origin = new Vector2((cursor.X + player.Center.X) / 2f + Main.rand.Next(-200, 201), player.MountedCenter.Y + side * 600f);
                for (int i = 0; i < BulletsPerBlast; i++)
                {
                    Vector2 aim = Vector2.Normalize(cursor - origin) * Item.shootSpeed
                        + new Vector2(Main.rand.Next(-25, 26), Main.rand.Next(-25, 26)) * 0.05f;
                    var proj = Main.projectile[Projectile.NewProjectile(source, origin, aim, type, extraDamage, knockback, player.whoAmI)];
                    proj.extraUpdates += 2;
                    proj.tileCollide = false;
                    proj.timeLeft /= 2;
                }
            }
            return false;
        }
    }
}
