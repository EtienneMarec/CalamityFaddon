// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityMod;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables;
using CalamityMod.Items.Placeables.Ores;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Projectiles;
using CalamityMod.Projectiles.Ranged;
using CalamityMod.Projectiles.Rogue;
using CalamityMod.Rarities;
using CalamityMod.Sounds;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CalamityFandom.Content.Legacy.Projectiles.Rogue;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    public class FullFandomRangedWeapons2
    {
        private class OpalStrikerOld : OldGun<OpalStriker>
        {
            public static readonly SoundStyle FireSound = new("CalamityFandom/Content/Legacy/Sounds/OpalStrike");
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyOpalStrike>();
                item.useTime = 5;
                item.useAnimation = 20;
                item.shootSpeed = 6f; // was: item.shootSpeed = 12f;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.reuseDelay = 25; // was: None
                item.UseSound = FireSound; // was: item.UseSound = null;
                item.autoReuse = true; // was: item.autoReuse = false;
                item.useAmmo = AmmoID.Bullet; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyOpalStrike>(), damage, knockback, player.whoAmI);
                return false;
            }
        }

        private class P90Old : OldGun<P90>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.Bullet;
                item.useTime = 2;
                item.useAnimation = 2;
                item.shootSpeed = 7f; // was: item.shootSpeed = 9f;
                item.UseSound = SoundID.Item11; // was: item.UseSound = SoundID.Item11 with { Volume = 0.6f };
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float SpeedX = velocity.X + Main.rand.Next(-15, 16) * 0.05f;
                float SpeedY = velocity.Y + Main.rand.Next(-15, 16) * 0.05f;
                Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }

            protected override float AmmoSaved => 0.5f;
        }

        private class PristineFuryOld : OldGun<PristineFury>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPristineFire>();
                item.useTime = 3;
                item.useAnimation = 15;
            }

            public override bool CanUseItem(Item item, Player player)
            {
                if (player.altFunctionUse == 2)
                {
                    item.useTime = 5;
                    item.useAnimation = 20;
                }
                else
                {
                    item.useTime = 3;
                    item.useAnimation = 15;
                }
                return true;
            }

            public override bool AltFunctionUse(Item item, Player player) => true;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                // Page: five flame helices, or four dust clouds dealing 120% damage.
                if (player.altFunctionUse == 2)
                    Projectile.NewProjectile(source, position, velocity + Main.rand.NextVector2Square(-1.25f, 1.25f), ModContent.ProjectileType<LegacyPristineSecondary>(), (int)(damage * 1.2f), knockback, player.whoAmI);
                else
                    Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyPristineFire>(), damage, knockback, player.whoAmI);
                return false;
            }
        }

        private class RealmRavagerOld : OldGun<RealmRavager>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyRealmRavagerBullet>();
                item.useTime = 22;
                item.useAnimation = 22;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int numBullets = Main.rand.NextBool() ? 4 : 3;
                for (int index = 0; index < numBullets; ++index)
                {
                    float SpeedX = velocity.X + Main.rand.Next(-75, 76) * 0.05f;
                    float SpeedY = velocity.Y + Main.rand.Next(-75, 76) * 0.05f;

                    if (type == ProjectileID.Bullet)
                        Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, ModContent.ProjectileType<LegacyRealmRavagerBullet>(), damage, knockback, player.whoAmI);
                    else
                        Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI);
                }
                return false;
            }
        }

        private class RubicoPrimeOld : OldGun<RubicoPrime>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.PurificationPowder;
                item.useTime = 30;
                item.useAnimation = 300;
                item.reuseDelay = default; // was: item.reuseDelay = BaseReuseDelay;
                item.autoReuse = false; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyImpactRound>(), damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }
        }

        private class SDFMGOld : OldGun<SDFMG>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.PurificationPowder;
                item.useTime = 2;
                item.useAnimation = 2;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float SpeedX = velocity.X + Main.rand.Next(-5, 6) * 0.05f;
                float SpeedY = velocity.Y + Main.rand.Next(-5, 6) * 0.05f;
                // Page: a water rocket instead of a bullet, 20% of the time.
                if (Main.rand.NextBool(5))
                    type = ModContent.ProjectileType<LegacyFishronRPG>();
                Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI);
                return false;
            }

            protected override float AmmoSaved => 0.5f;
        }

        private class ScorchedEarthOld : OldGun<ScorchedEarth>
        {
            public static readonly SoundStyle ShootSound = new("CalamityMod/Sounds/Item/ScorchedEarthShot", 3);
            private static int counter = 0;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyScorchedEarthRocket>();
                item.useTime = 8;
                item.useAnimation = 32;
                item.shootSpeed = 12.6f; // was: item.shootSpeed = 15f;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.reuseDelay = 60; // was: None
                item.UseSound = default; // was: item.UseSound = new SoundStyle("CalamityMod/Sounds/Item/DudFire") with { Volume = .4f, Pitch = -.9f, PitchVariance = 0.1f };
                item.autoReuse = true; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyScorchedEarthRocket>(), damage, knockback, player.whoAmI);

                if (counter == 0)
                {
                    SoundEngine.PlaySound(ShootSound, position);
                }

                counter++;
                if (counter == 4)
                    counter = 0;
                return false;
            }

            public override bool CanConsumeAmmo(Item item, Item ammo, Player player) => counter % 2 == 0;
        }

        private class ScorpioOld : OldGun<Scorpio>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyMiniRocket>();
                item.useTime = 13;
                item.useAnimation = 13;
                item.shootSpeed = 20f; // was: item.shootSpeed = 15f;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.UseSound = null; // was: item.UseSound = new SoundStyle("CalamityMod/Sounds/Item/DudFire") with { Volume = .4f, Pitch = -.9f, PitchVariance = 0.1f };
                item.autoReuse = true; // was: None
            }

            public override bool CanUseItem(Item item, Player player)
            {
                return true;
            }

            public override bool AltFunctionUse(Item item, Player player)
            {
                return true;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.altFunctionUse == 2)
                {
                    Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyBigNuke>(), (int)(damage * 1.25), knockback * 2f, player.whoAmI);
                    return false;
                }
                else
                {
                    Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyMiniRocket>(), damage, knockback, player.whoAmI);
                    return false;
                }
            }

            public override float UseSpeedMultiplier(Item item, Player player)
            {
                if (player.altFunctionUse == 2)
                    return 1 / 3f;
                return 1f;
            }
        }

        private class SepticSkewerOld : OldGun<SepticSkewer>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySepticSkewerHarpoon>();
                item.useTime = 12;
                item.useAnimation = 12;
                item.shootSpeed = 20f; // was: item.shootSpeed = 18f;
                item.UseSound = SoundID.Item10; // was: item.UseSound = null;
            }
        }

        private class ShredderOld : OldGun<Shredder>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.Bullet;
                item.useTime = 3;
                item.useAnimation = 32;
                item.shootSpeed = 12f; // was: item.shootSpeed = 5f;
                item.reuseDelay = 12; // was: item.reuseDelay = 35;
            }

            public override bool AltFunctionUse(Item item, Player player) => true;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int bulletAmt = 4;
                if (player.altFunctionUse == 2)
                {
                    for (int index = 0; index < bulletAmt; ++index)
                    {
                        float SpeedX = velocity.X + Main.rand.Next(-30, 31) * 0.05f;
                        float SpeedY = velocity.Y + Main.rand.Next(-30, 31) * 0.05f;
                        int shot = Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI, 0f, 0f);
                        Main.projectile[shot].timeLeft = 180;
                    }
                    return false;
                }
                else
                {
                    for (int index = 0; index < bulletAmt; ++index)
                    {
                        float SpeedX = velocity.X + Main.rand.Next(-30, 31) * 0.05f;
                        float SpeedY = velocity.Y + Main.rand.Next(-30, 31) * 0.05f;
                        int shredderBoltDamage = (int)(0.85f * damage);
                        int shot = Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, ModContent.ProjectileType<LegacySplittingBlast>(), shredderBoltDamage, knockback, player.whoAmI, 0f, 0f);
                        Main.projectile[shot].timeLeft = 180;
                    }
                    return false;
                }
            }
        }

        private class SlagMagnumOld : OldGun<SlagMagnum>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySlagRound>();
                item.useTime = 15;
                item.useAnimation = 15;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (type == ProjectileID.Bullet)
                    Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacySlagRound>(), damage, knockback, player.whoAmI);
                else
                    Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI);

                return false;
            }
        }

        private class SomaPrimeOld : OldGun<SomaPrime>
        {
            private static readonly float XYInaccuracy = 0.32f;
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.BulletHighVelocity;
                item.useTime = item.useAnimation = 5;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (type == ProjectileID.Bullet) {
                    type = ProjectileID.BulletHighVelocity;
                    damage += 4; // in 1.4, HVBs deal 11 damage and Musket Balls deal 7
                }

                velocity.X += Main.rand.NextFloat(-XYInaccuracy, XYInaccuracy);
                velocity.Y += Main.rand.NextFloat(-XYInaccuracy, XYInaccuracy);
                Vector2 vel = velocity;
                Projectile shot = Projectile.NewProjectileDirect(source, position, vel, type, damage, knockback, player.whoAmI);
                shot.GetGlobalProjectile<SomaPrimeBullet>().shreds = true;
                return false;
            }

            protected override float AmmoSaved => 0.5f;
        }

        private class SpectralstormCannonOld : OldGun<SpectralstormCannon>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.Flare;
                item.useTime = 4;
                item.useAnimation = 12;
                item.shootSpeed = 9.5f; // was: item.shootSpeed = 10f;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.UseSound = SoundID.Item11; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float SpeedX = velocity.X + (float)Main.rand.Next(-40, 41) * 0.05f;
                float SpeedY = velocity.Y + (float)Main.rand.Next(-40, 41) * 0.05f;
                int flare = Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI);
                if (flare.WithinBounds(Main.maxProjectiles))
                {
                    Main.projectile[flare].timeLeft = 200;
                    Main.projectile[flare].DamageType = DamageClass.Ranged;
                }

                float SpeedX2 = velocity.X + (float)Main.rand.Next(-20, 21) * 0.05f;
                float SpeedY2 = velocity.Y + (float)Main.rand.Next(-20, 21) * 0.05f;
                int soul = Projectile.NewProjectile(source, position.X, position.Y, SpeedX2, SpeedY2, ModContent.ProjectileType<LegacyLostSoulFriendly>(), damage, knockback, player.whoAmI, 2f, 0f);
                if (soul.WithinBounds(Main.maxProjectiles))
                {
                    Main.projectile[soul].timeLeft = 600;
                    Main.projectile[soul].DamageType = DamageClass.Ranged;
                    Main.projectile[soul].frame = Main.rand.Next(4);
                }
                return false;
            }

            protected override float AmmoSaved => 0.7f;
        }

        private class StarfleetOld : OldGun<Starfleet>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPlasmaBlast>();
                item.useTime = 55;
                item.useAnimation = 55;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.UseSound = SoundID.Item92; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                for (int index = 0; index < 5; ++index)
                {
                    float SpeedX = velocity.X + Main.rand.Next(-40, 41) * 0.05f;
                    float SpeedY = velocity.Y + Main.rand.Next(-40, 41) * 0.05f;
                    Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI, 0.0f, 0.0f);
                }
                return false;
            }
        }

        private class TelluricGlareOld : OldGun<TelluricGlare>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyTelluricGlareArrow>();
                item.useTime = 5;
                item.useAnimation = 20;
                item.reuseDelay = 23; // was: None
                item.UseSound = SoundID.Item102; // was: item.UseSound = null;
            }

            public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
            {
                // Always fires Radiant Arrows regardless of ammo used
                type = item.shoot;

                // The arrow appears from a random location "on the bow".
                // They are also moved backwards so that they have some time to build up past positions. This helps make them not appear out of thin air.

                Vector2 offset = Vector2.Normalize(velocity.RotatedBy(MathHelper.PiOver2));
                position += offset * Main.rand.NextFloat(-19f, 19f);
                position -= 3f * velocity;
            }
        }

        private class TheStormOld : OldGun<TheStorm>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBolt>();
                item.useTime = 7;
                item.useAnimation = 14;
                item.shootSpeed = 28f; // was: item.shootSpeed = 12f;
                item.UseSound = SoundID.Item122; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int i = Main.myPlayer;
                float num72 = Main.rand.Next(25, 30);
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

                int num107 = 3;
                for (int num108 = 0; num108 < num107; num108++)
                {
                    vector2 = new Vector2(player.position.X + (float)player.width * 0.5f + (float)(Main.rand.Next(201) * -(float)player.direction) + ((float)Main.mouseX + Main.screenPosition.X - player.position.X), player.MountedCenter.Y - 600f);
                    vector2.X = (vector2.X + player.Center.X) / 2f + (float)Main.rand.Next(-200, 201);
                    vector2.Y -= (float)(100 * num108);
                    num78 = (float)Main.mouseX + Main.screenPosition.X - vector2.X;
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
                    float speedX4 = num78 + (float)Main.rand.Next(-120, 121) * 0.01f;
                    float speedY5 = num79 + (float)Main.rand.Next(-120, 121) * 0.01f;
                    if (CalamityUtils.CheckWoodenAmmo(type, player))
                    {
                        Projectile.NewProjectile(source, vector2.X, vector2.Y, speedX4, speedY5 * 0.9f, ModContent.ProjectileType<LegacyBolt>(), damage, knockback, i);
                        Projectile.NewProjectile(source, vector2.X, vector2.Y, speedX4, speedY5 * 0.8f, ModContent.ProjectileType<LegacyBolt>(), damage, knockback, i);
                        Projectile.NewProjectile(source, vector2.X, vector2.Y, speedX4, speedY5 * 0.7f, ModContent.ProjectileType<LegacyBolt>(), damage, knockback, i);
                    }
                    else
                    {
                        int num121 = Projectile.NewProjectile(source, vector2.X, vector2.Y, speedX4, speedY5 * 0.9f, type, damage, knockback, i);
                        Main.projectile[num121].noDropItem = true;
                        int num122 = Projectile.NewProjectile(source, vector2.X, vector2.Y, speedX4, speedY5 * 0.8f, type, damage, knockback, i);
                        Main.projectile[num122].noDropItem = true;
                        int num123 = Projectile.NewProjectile(source, vector2.X, vector2.Y, speedX4, speedY5 * 0.7f, type, damage, knockback, i);
                        Main.projectile[num123].noDropItem = true;
                    }
                }
                return false;
            }
        }

        private class TitaniumRailgunOld : OldGun<TitaniumRailgun>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyTitRail>();
                item.useTime = item.useAnimation = 25;
                item.shootSpeed = 6f;
                item.UseSound = SoundID.Item72;
                item.autoReuse = true;
                item.channel = false;
                item.noUseGraphic = false;
            }

            public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) => velocity *= 2f;
        }

        private class TyrannysEndOld : OldGun<TyrannysEnd>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.BulletHighVelocity;
                item.useTime = 55;
                item.useAnimation = 55;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyPiercingBullet>(), damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }

            public override void HoldItem(Item item, Player player) => player.scope = true;
        }

        private class UltimaOld : OldGun<Ultima>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyUltimaBowProjectile>();
                item.useTime = item.useAnimation = 8;
                item.UseSound = SoundID.Item33; // was: item.UseSound = SoundID.Item158;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position, velocity.SafeNormalize(Vector2.UnitX * player.direction), ModContent.ProjectileType<LegacyUltimaBowProjectile>(), 0, 0f, player.whoAmI);
                return false;
            }

            protected override float AmmoSaved => 0.9f;
        }

        private class UniversalGenesisOld : OldGun<UniversalGenesis>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.Bullet;
                item.useTime = item.useAnimation = 26;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Vector2 shootVelocity = velocity;
                Vector2 shootDirection = shootVelocity.SafeNormalize(Vector2.UnitX * player.direction);
                Vector2 gunTip = position + shootDirection * item.scale * 100f;
                gunTip.Y -= 10f;
                float tightness = 1f;
                if (type == ProjectileID.Bullet)
                    type = ModContent.ProjectileType<LegacyUniversalGenesisStarcaller>();
                for (float i = -tightness * 5f; i <= tightness * 5f; i += tightness * 2f)
                {
                    Vector2 perturbedSpeed = shootVelocity.RotatedBy(MathHelper.ToRadians(i));
                    Projectile.NewProjectile(source, gunTip, perturbedSpeed, type, damage, knockback, player.whoAmI);
                }

                // Stars from above
                float speed = item.shootSpeed;
                Vector2 spawnPos = player.RotatedRelativePoint(player.MountedCenter, true);
                int starAmt = 6;
                int starDmg = (int)(damage * 0.4);
                for (int i = 0; i < starAmt; i++)
                {
                    spawnPos = new Vector2(player.Center.X + (Main.rand.Next(201) * -(float)player.direction) + (Main.mouseX + Main.screenPosition.X - player.position.X), player.MountedCenter.Y - 600f);
                    spawnPos.X = (spawnPos.X + player.Center.X) / 2f + Main.rand.Next(-200, 201);
                    spawnPos.Y -= 100 + i;
                    float xDist = Main.mouseX + Main.screenPosition.X - spawnPos.X;
                    float yDist = Main.mouseY + Main.screenPosition.Y - spawnPos.Y;
                    if (yDist < 0f)
                    {
                        yDist *= -1f;
                    }
                    if (yDist < 20f)
                    {
                        yDist = 20f;
                    }
                    float travelDist = (float)Math.Sqrt(xDist * xDist + yDist * yDist);
                    travelDist = speed / travelDist;
                    xDist *= travelDist;
                    yDist *= travelDist;
                    float xVel = xDist + Main.rand.NextFloat(-0.6f, 0.6f);
                    float yVel = yDist + Main.rand.NextFloat(-0.6f, 0.6f);
                    int star = Projectile.NewProjectile(source, spawnPos.X, spawnPos.Y, xVel, yVel, ModContent.ProjectileType<LegacyUniversalGenesisStar>(), starDmg, knockback, player.whoAmI, i, 1f);
                    Main.projectile[star].extraUpdates = 2;
                    Main.projectile[star].localNPCHitCooldown = 30;
                }
                return false;
            }

            protected override float AmmoSaved => 0.5f;
        }

        private class VoidragonOld : OldGun<Voidragon>
        {
            private static int shotType = 1;
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.PurificationPowder;
                item.useTime = 5;
                item.useAnimation = 5;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.UseSound = SoundID.Item11; // was: item.UseSound = null;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float SpeedX = velocity.X + (float)Main.rand.Next(-5, 6) * 0.05f;
                float SpeedY = velocity.Y + (float)Main.rand.Next(-5, 6) * 0.05f;

                if (shotType > 2)
                    shotType = 1;

                if (shotType == 1)
                    Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI, 0.0f, 0.0f);
                else
                    Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, ModContent.ProjectileType<LegacyVoidragon>(), damage, knockback, player.whoAmI, 0f, 0f);

                shotType++;

                Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, ModContent.ProjectileType<LegacyVoidragonTentacle>(), damage, knockback, player.whoAmI, (Main.rand.Next(-160, 160) * 0.001f), (Main.rand.Next(-160, 160) * 0.001f));

                return false;
            }

            public override bool CanConsumeAmmo(Item item, Item ammo, Player player)
            {
                if (Main.rand.Next(0, 100) < 50 || shotType % 2 == 0)
                    return false;
                return true;
            }
        }
    }
}
