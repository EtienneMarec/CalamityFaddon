// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityFandom.Content.Legacy.Projectiles.Summon;
using CalamityMod;
using CalamityMod.Items.Weapons.Summon;
using CalamityMod.Projectiles.Summon;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    public class FullFandomSummonWeapons3
    {
        private class CausticStaffOld : OldGun<CausticStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCausticStaffSummon>();
                item.buffType = ModContent.BuffType<LegacyCausticStaffSummonBuff>();
                item.useTime = 25;
                item.useAnimation = item.useTime = 25;
                item.shootSpeed = 10f; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                if (player.altFunctionUse != 2)
                {
                    int p = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI, 0f, 1f);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = item.damage;
                }
                return false;
            }
        }
    }
}
