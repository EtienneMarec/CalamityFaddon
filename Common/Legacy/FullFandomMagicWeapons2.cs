// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod;
using CalamityMod.Items.Placeables;
using CalamityMod.Projectiles.Magic;
using CalamityMod.Rarities;
using CalamityMod.Sounds;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    public class FullFandomMagicWeapons2
    {
        private class PlagueStaffOld : OldGun<PlagueStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPlagueFang>();
                item.useTime = 21;
                item.useAnimation = 21;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Vector2 vector2 = player.RotatedRelativePoint(player.MountedCenter, true);
                float num72 = item.shootSpeed;
                float num78 = (float)Main.mouseX + Main.screenPosition.X - vector2.X;
                float num79 = (float)Main.mouseY + Main.screenPosition.Y - vector2.Y;
                float num80 = (float)Math.Sqrt((double)(num78 * num78 + num79 * num79));
                int num130 = 6;
                if (Main.rand.NextBool(3))
                {
                    num130++;
                }
                if (Main.rand.NextBool(4))
                {
                    num130++;
                }
                for (int num131 = 0; num131 < num130; num131++)
                {
                    float num132 = num78;
                    float num133 = num79;
                    float num134 = 0.05f * (float)num131;
                    num132 += (float)Main.rand.Next(-120, 121) * num134;
                    num133 += (float)Main.rand.Next(-120, 121) * num134;
                    num80 = (float)Math.Sqrt((double)(num132 * num132 + num133 * num133));
                    num80 = num72 / num80;
                    num132 *= num80;
                    num133 *= num80;
                    float x2 = vector2.X;
                    float y2 = vector2.Y;
                    Projectile.NewProjectile(source, x2, y2, num132, num133, ModContent.ProjectileType<LegacyPlagueFang>(), damage, knockback, Main.myPlayer, 0f, 0f);
                }
                return false;
            }
        }

        private class PlasmaRodOld : OldGun<PlasmaRod>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPlasmaRay>();
                item.useTime = 20;
                item.useAnimation = 20;
            }
        }

        private class SHPCOld : OldGun<SHPC>
        {
            private delegate void Mana(SHPC self, Player player, ref float reduce, ref float mult);
            private delegate bool? Use(SHPC self, Player player);
            private delegate bool Ask(SHPC self);
            private delegate void Draw(SHPC self, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale);

            /// <summary>No souls as ammo, no gauge under the item.</summary>
            public override void Load()
            {
                base.Load();
                Replace(nameof(ModItem.ModifyManaCost), (Mana _, SHPC _, Player _, ref float _, ref float _) => { });
                Replace(nameof(ModItem.UseItem), (Use _, SHPC _, Player _) => (bool?)null);
                Replace(nameof(ModItem.CanRightClick), (Ask _, SHPC _) => false);
                Replace(nameof(ModItem.PostDrawInInventory), (Draw _, SHPC _, SpriteBatch _, Vector2 _, Rectangle _, Color _, Color _, Vector2 _, float _) => { });
            }

            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySHPB>();
                item.useTime = item.useAnimation = 50;
                item.UseSound = SoundID.Item92;
                item.mana = 20;
            }

            public override void ModifyManaCost(Item item, Player player, ref float reduce, ref float mult)
            {
                if (player.altFunctionUse == 2)
                    mult *= 0.3f;
            }

            public override bool CanUseItem(Item item, Player player)
            {
                if (player.altFunctionUse == 2)
                {
                    item.UseSound = CommonCalamitySounds.LaserCannonSound;
                }
                else
                {
                    item.UseSound = SoundID.Item92;
                }
                return true;
            }

            public override bool AltFunctionUse(Item item, Player player) => true;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.altFunctionUse == 2)
                {
                    for (int shootAmt = 0; shootAmt < 3; shootAmt++)
                    {
                        float SpeedX = velocity.X + (float)Main.rand.Next(-20, 21) * 0.05f;
                        float SpeedY = velocity.Y + (float)Main.rand.Next(-20, 21) * 0.05f;
                        Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, ModContent.ProjectileType<LegacySHPL>(), damage, knockback * 0.5f, player.whoAmI, 0f, 0f);
                    }
                    return false;
                }
                else
                {
                    for (int shootAmt = 0; shootAmt < 3; shootAmt++)
                    {
                        float SpeedX = velocity.X + (float)Main.rand.Next(-40, 41) * 0.05f;
                        float SpeedY = velocity.Y + (float)Main.rand.Next(-40, 41) * 0.05f;
                        Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, ModContent.ProjectileType<LegacySHPB>(), (int)(damage * 1.1), knockback, player.whoAmI, 0f, 0f);
                    }
                    return false;
                }
            }

            public override float UseSpeedMultiplier(Item item, Player player)
            {
                return player.altFunctionUse == 2 ? 7.14f : 1f;
            }
        }

        private class SeethingDischargeOld : OldGun<SeethingDischarge>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySeethingDischargeBrimstoneBarrage>();
                item.useTime = 24;
                item.useAnimation = 24;
                item.shootSpeed = 12f;
                item.UseSound = CommonCalamitySounds.FlareSound;
                item.mana = 15;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float SpeedX = velocity.X + 10f * 0.05f;
                float SpeedY = velocity.Y + 10f * 0.05f;
                float SpeedX2 = velocity.X - 10f * 0.05f;
                float SpeedY2 = velocity.Y - 10f * 0.05f;
                float SpeedX3 = velocity.X + 0f * 0.05f;
                float SpeedY3 = velocity.Y + 0f * 0.05f;
                Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI, 0f, 0f);
                Projectile.NewProjectile(source, position.X, position.Y, SpeedX2, SpeedY2, ModContent.ProjectileType<LegacySeethingDischargeBrimstoneHellblast>(), damage, knockback, player.whoAmI, 0f, 0f);
                Projectile.NewProjectile(source, position.X, position.Y, SpeedX3, SpeedY3, type, damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }
        }

        private class ShaderainStaffOld : OldGun<ShaderainStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyShadeNimbus>();
                item.useTime = 25;
                item.useAnimation = 25;
                item.shootSpeed = 16f;
                item.useStyle = ItemUseStyleID.Swing;
                item.autoReuse = false;
                item.mana = 10;
                item.width = 42;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float num72 = item.shootSpeed;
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
                int num154 = Projectile.NewProjectile(source, vector2.X, vector2.Y, num78, num79, ModContent.ProjectileType<LegacyShadeNimbusCloud>(), damage, knockback, player.whoAmI, 0f, 0f);
                Main.projectile[num154].ai[0] = (float)Main.mouseX + Main.screenPosition.X;
                Main.projectile[num154].ai[1] = (float)Main.mouseY + Main.screenPosition.Y;
                return false;
            }
        }

        private class UltraLiquidatorOld : OldGun<UltraLiquidator>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyLiquidBlade>();
                item.useTime = 3;
                item.useAnimation = 15;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo projSource, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Vector2 playerPos = player.RotatedRelativePoint(player.MountedCenter, true);
                float speed = item.shootSpeed;
                float xVec = Main.mouseX + Main.screenPosition.X - playerPos.X;
                float yVec = Main.mouseY + Main.screenPosition.Y - playerPos.Y;
                float f = Main.rand.NextFloat() * MathHelper.TwoPi;
                float lowerBoundOffset = 20f;
                float upperBoundOffset = 60f;
                Vector2 source = playerPos + f.ToRotationVector2() * MathHelper.Lerp(lowerBoundOffset, upperBoundOffset, Main.rand.NextFloat());
                for (int i = 0; i < 50; i++)
                {
                    source = playerPos + f.ToRotationVector2() * MathHelper.Lerp(lowerBoundOffset, upperBoundOffset, Main.rand.NextFloat());
                    if (Collision.CanHit(playerPos, 0, 0, source + (source - playerPos).SafeNormalize(Vector2.UnitX) * 8f, 0, 0))
                    {
                        break;
                    }
                    f = Main.rand.NextFloat() * MathHelper.TwoPi;
                }
                Vector2 velocityReal = Main.MouseWorld - source;
                Vector2 upperVelocityLimit = new Vector2(xVec, yVec).SafeNormalize(Vector2.UnitY) * speed;
                velocityReal = velocityReal.SafeNormalize(upperVelocityLimit) * speed;
                velocityReal = Vector2.Lerp(velocityReal, upperVelocityLimit, 0.25f);
                Projectile.NewProjectile(projSource, source, velocityReal, type, damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }
        }

        private class VesuviusOld : OldGun<Vesuvius>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyAsteroidMolten>();
                item.useTime = 15;
                item.useAnimation = item.useTime = 15;
                item.mana = 6;
            }

            public override bool AltFunctionUse(Item item, Player player) => true;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.altFunctionUse == 2)
                {
                    int meteorAmt = Main.rand.Next(4, 6);
                    for (int i = 0; i < meteorAmt; ++i)
                    {
                        float SpeedX = velocity.X + (float)Main.rand.Next(-30, 31) * 0.05f;
                        float SpeedY = velocity.Y + (float)Main.rand.Next(-30, 31) * 0.05f;
                        float ai0 = (float)Main.rand.Next(6);
                        Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI, ai0, 0.5f + (float)Main.rand.NextDouble() * 0.9f);
                    }
                    return false;
                }
                else
                {
                    float num72 = item.shootSpeed;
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

                    for (int num113 = 0; num113 < 4; num113++)
                    {
                        vector2 = new Vector2(player.position.X + (float)player.width * 0.5f + (float)(Main.rand.Next(201) * -(float)player.direction) + ((float)Main.mouseX + Main.screenPosition.X - player.position.X), player.MountedCenter.Y - 600f);
                        vector2.X = (vector2.X + player.Center.X) / 2f + (float)Main.rand.Next(-200, 201);
                        vector2.Y -= (float)(100 * num113);
                        num78 = (float)Main.mouseX + Main.screenPosition.X - vector2.X + (float)Main.rand.Next(-40, 41) * 0.03f;
                        num79 = (float)Main.mouseY + Main.screenPosition.Y - vector2.Y;
                        if (num79 < 0f)
                        {
                            num79 *= -1f;
                        }
                        if (num79 < 20f)
                        {
                            num79 = 20f;
                        }
                        num80 = (float)Math.Sqrt((double)(num78 * num78 + num79 * num79));
                        num80 = num72 / num80;
                        num78 *= num80;
                        num79 *= num80;
                        float num114 = num78;
                        float num115 = num79 + (float)Main.rand.Next(-40, 41) * 0.02f;
                        float ai0 = (float)Main.rand.Next(6);
                        Projectile.NewProjectile(source, vector2.X, vector2.Y, num114 * 0.75f, num115 * 0.75f, type, damage, knockback, player.whoAmI, ai0, 0.5f + (float)Main.rand.NextDouble() * 0.9f); //0.3
                    }
                    return false;
                }
            }

            public override float UseSpeedMultiplier(Item item, Player player)
            {
                if (player.altFunctionUse != 2)
                    return 1f;
                return 1.33f;
            }
        }

        private class RecitationoftheBeastOld : OldGun<RecitationoftheBeast>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBeastScythe>();
                item.useTime = 18;
                item.useAnimation = 18;
                item.mana = 24;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float spread = 60f * 0.0174f;
                double startAngle = Math.Atan2(velocity.X, velocity.Y) - spread / 2;
                double deltaAngle = spread / 6f;
                double offsetAngle;
                int i;
                for (i = 0; i < 3; i++)
                {
                    offsetAngle = startAngle + deltaAngle * (i + i * i) / 2f + 32f * i;
                    Projectile.NewProjectile(source, player.Center.X, player.Center.Y, (float)(Math.Sin(offsetAngle) * 2f), (float)(Math.Cos(offsetAngle) * 2f), type, damage, knockback, Main.myPlayer, 0f, 0f);
                    Projectile.NewProjectile(source, player.Center.X, player.Center.Y, (float)(-Math.Sin(offsetAngle) * 2f), (float)(-Math.Cos(offsetAngle) * 2f), type, damage, knockback, Main.myPlayer, 0f, 0f);
                }
                return false;
            }
        }

        private class AetherfluxCannonOld : OldGun<AetherfluxCannon>
        {
            public const int UseTime = 36;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyAetherfluxCannonHoldout>();
                item.useTime = item.useAnimation = UseTime;
                item.mana = 8;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] <= 0;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Vector2 shootVelocity = velocity;
                Vector2 shootDirection = shootVelocity.SafeNormalize(Vector2.UnitX * player.direction);
                Projectile.NewProjectile(source, position, shootDirection, type, damage, knockback, player.whoAmI);
                return false;
            }
        }
    }
}
