// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityFandom.Content.Legacy.Projectiles.Summon;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Weapons.Summon;
using CalamityMod.Items.Materials;
using CalamityMod.Projectiles.Summon;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    public class FullFandomSummonWeapons
    {
        private class BelladonnaSpiritStaffOld : OldGun<BelladonnaSpiritStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBelladonnaSpirit>();
                item.buffType = ModContent.BuffType<LegacyBelladonnaSpiritBuff>();
                item.useTime = item.useAnimation = 35;
                item.shootSpeed = 10f; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                int p = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI, 0f, 0f);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = item.damage;
                return false;
            }
        }

        private class CalamarisLamentOld : OldGun<CalamarisLament>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCalamariMinion>();
                item.buffType = ModContent.BuffType<LegacyCalamariMinionBuff>();
                item.useTime = item.useAnimation = 10;
                item.shootSpeed = 10f; // was: item.shootSpeed = 1f;
                item.useStyle = ItemUseStyleID.Swing; // was: item.useStyle = ItemUseStyleID.Shoot;
                item.UseSound = SoundID.Item83; // was: item.UseSound = SoundID.Item85;
                item.width = 62; // was: item.width = 88;
                item.height = 62; // was: item.height = 108;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                if (player.altFunctionUse != 2)
                {
                    position = Main.MouseWorld;
                    velocity.X = 0;
                    velocity.Y = 0;
                    int p = Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = item.damage;
                }
                return false;
            }
        }

        private class CinderBlossomStaffOld : OldGun<CinderBlossomStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCinderBlossom>();
                item.buffType = ModContent.BuffType<LegacyCinderBlossomBuff>();
                item.useTime = item.useAnimation = 30;
                item.shootSpeed = 10f; // was: None
                item.width = 46; // was: item.width = 50;
                item.height = 46; // was: item.height = 56;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] <= 0;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                CalamityUtils.KillShootProjectiles(true, type, player);
                int p = Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI, 0f, 0f);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = item.damage;
                return false;
            }
        }

        private class CosmicImmaterializerOld : OldGun<CosmicImmaterializer>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCosmicEnergySpiral>();
                item.buffType = ModContent.BuffType<LegacyCosmicEnergySpiralBuff>();
                item.useTime = item.useAnimation = 10;
                item.shootSpeed = 10f; // was: None
                item.width = 74; // was: item.width = 170;
                item.height = 72; // was: item.height = 164;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] <= 0 && player.maxMinions >= 10;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                CalamityUtils.KillShootProjectiles(true, type, player);
                CalamityPlayer modPlayer = player.Calamity();
                bool hasSummonerSet = modPlayer.WearingPostMLSummonerSet;
                int p = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, (int)(damage * (hasSummonerSet ? 1 : 0.66)), knockback, player.whoAmI, 0f, 0f);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = (int)(item.damage * (hasSummonerSet ? 1f : 0.66f));
                return false;
            }
        }

        private class DazzlingStabberStaffOld : OldGun<DazzlingStabberStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyDazzlingStabber>();
                item.buffType = ModContent.BuffType<LegacyDazzlingStabberBuff>();
                item.useTime = item.useAnimation = 15;
                item.shootSpeed = 13f; // was: None
                item.width = 54; // was: item.width = 56;
                item.height = 52; // was: item.height = 60;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                if (player.altFunctionUse != 2)
                {
                    int p = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = item.damage;
                }
                float angleMax = MathHelper.ToRadians(45f);
                if (CalamityUtils.CountProjectiles(type) == 1)
                    angleMax = 0f;
                float index = 1f;
                if (player.ownedProjectileCounts[item.shoot] > 8)
                {
                    angleMax += MathHelper.ToRadians((player.ownedProjectileCounts[item.shoot] - 8) * 2.5f);
                }
                angleMax = angleMax > MathHelper.ToRadians(105f) ? MathHelper.ToRadians(105f) : angleMax; // More intuative than using a min function
                for (int i = 0; i < Main.projectile.Length; i++)
                {
                    if (Main.projectile[i].active && Main.projectile[i].type == type && Main.projectile[i].owner == player.whoAmI)
                    {
                        Main.projectile[i].ai[1] = (index / CalamityUtils.CountProjectiles(type)) * angleMax - angleMax / 2f;
                        Main.projectile[i].netUpdate = true;
                        index++;
                    }
                }
                return false;
            }
        }

        private class EtherealSubjugatorOld : OldGun<EtherealSubjugator>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPhantomGuy>();
                item.buffType = ModContent.BuffType<LegacyPhantomGuyBuff>();
                item.useTime = item.useAnimation = 10;
                item.shootSpeed = 10f; // was: None
                item.useStyle = ItemUseStyleID.Swing; // was: item.useStyle = ItemUseStyleID.Shoot;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                if (player.altFunctionUse != 2)
                {
                    int i = Main.myPlayer;
                    float num72 = item.shootSpeed;
                    player.itemTime = item.useTime;
                    Vector2 vector2 = player.RotatedRelativePoint(player.MountedCenter, true);
                    float num78 = (float)Main.mouseX + Main.screenPosition.X - vector2.X;
                    float num79 = (float)Main.mouseY + Main.screenPosition.Y - vector2.Y;
                    if (player.gravDir == -1f)
                    {
                        num79 = Main.screenPosition.Y + (float)Main.screenHeight - (float)Main.mouseY - vector2.Y;
                    }
                    float num80 = (float)Math.Sqrt((double)(num78 * num78 + num79 * num79));
                    if ((float.IsNaN(num78) && float.IsNaN(num79)) || (num78 == 0f && num79 == 0f))
                    {
                        num78 = (float)player.direction;
                        num79 = 0f;
                        num80 = num72;
                    }
                    else
                    {
                        num80 = num72 / num80;
                    }
                    num78 *= num80;
                    num79 *= num80;
                    vector2.X = (float)Main.mouseX + Main.screenPosition.X;
                    vector2.Y = (float)Main.mouseY + Main.screenPosition.Y;
                    Vector2 spinningpoint = new Vector2(num78, num79);
                    spinningpoint = spinningpoint.RotatedBy(1.5707963705062866, default);
                    int p = Projectile.NewProjectile(source, vector2.X + spinningpoint.X, vector2.Y + spinningpoint.Y, spinningpoint.X, spinningpoint.Y, type, damage, knockback, i, 0f, 1f);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = item.damage;
                }
                return false;
            }
        }

        private class HarvestStaffOld : OldGun<HarvestStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyFlamingPumpkin>();
                item.useTime = 23;
                item.useAnimation = 23;
                item.shootSpeed = 10f; // was: item.shootSpeed = 0.1f;
                item.UseSound = SoundID.Item20; // was: item.UseSound = SoundID.Grass with { Volume = 0.6f, Pitch = -0.4f };
                item.mana = 5; // was: item.mana = 10;
                item.scale = 0.9f; // was: None
                item.width = 46; // was: item.width = 44;
                item.height = 44; // was: item.height = 46;
                item.DamageType = DamageClass.Magic; // was: item.DamageType = DamageClass.Summon;
            }
        }

        private class HerringStaffOld : OldGun<HerringStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyHerringMinion>();
                item.buffType = ModContent.BuffType<LegacyHerringMinionBuff>();
                item.useTime = item.useAnimation = 30;
                item.shootSpeed = 10f; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                if (player.altFunctionUse != 2)
                {
                    position = Main.MouseWorld;
                    velocity.X = 0;
                    velocity.Y = 0;
                    int p = Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = item.damage;
                }
                return false;
            }
        }

        private class TundraFlameBlossomsStaffOld : OldGun<TundraFlameBlossomsStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyTundraFlameBlossom>();
                item.buffType = ModContent.BuffType<LegacyTundraFlameBlossomBuff>();
                item.useTime = item.useAnimation = 25;
                item.shootSpeed = 10f; // was: None
                item.width = 52; // was: item.width = 50;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] < 3;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                CalamityUtils.KillShootProjectiles(false, type, player);
                for (int i = 0; i < 3; i++)
                {
                    Projectile blossom = Projectile.NewProjectileDirect(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI, 0f, 0f);
                    blossom.ai[1] = (int)(MathHelper.TwoPi / 3f * i * 32f);
                    blossom.rotation = blossom.ai[1] / 32f;
                    blossom.originalDamage = item.damage;
                }
                return false;
            }
        }
    }
}
