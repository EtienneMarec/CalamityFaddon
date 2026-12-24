// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityMod;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables;
using CalamityMod.Items.Placeables.Ores;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.Items.Weapons.Typeless;
using CalamityMod.Projectiles.Ranged;
using CalamityMod.Rarities;
using CalamityMod.Sounds;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    public class FullFandomRangedWeapons
    {
        private class AcesHighOld : OldGun<AcesHigh>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCardHeart>();
                item.useTime = 4; // Page: a line of 3 cards.
                item.useAnimation = 12;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int card = Utils.SelectRandom(Main.rand, new int[]
                {
                    ModContent.ProjectileType<LegacyCardHeart>(),
                    ModContent.ProjectileType<LegacyCardSpade>(),
                    ModContent.ProjectileType<LegacyCardDiamond>(),
                    ModContent.ProjectileType<LegacyCardClub>()
                });

                Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, card, damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }
        }

        private class AngelicShotgunOld : OldGun<AngelicShotgun>
        {
            private static float BulletSpeed = 12f;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyIlluminatedBullet>();
                item.useTime = 24;
                item.useAnimation = 24;
                item.shootSpeed = BulletSpeed; // was: item.shootSpeed = 12f;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                const int NumBullets = 8; // Page: eight bullets.
                Vector2 baseVelocity = velocity.SafeNormalize(Vector2.Zero) * BulletSpeed;

                // Fire a shotgun spread of bullets.
                for (int i = 0; i < NumBullets; ++i)
                {
                    float dx = Main.rand.NextFloat(-1.3f, 1.3f);
                    float dy = Main.rand.NextFloat(-1.3f, 1.3f);
                    Vector2 randomVelocity = baseVelocity + new Vector2(dx, dy);

                    if (type == ProjectileID.Bullet)
                        Projectile.NewProjectile(source, position, randomVelocity, ModContent.ProjectileType<LegacyIlluminatedBullet>(), damage, knockback, player.whoAmI);
                    else
                        Projectile.NewProjectile(source, position, randomVelocity, type, damage, knockback, player.whoAmI);
                }

                // Spawn a beam from the sky ala Deathhail Staff or Lunar Flare
                float laserSpeed = 8f;
                int laserDamage = 5 * damage; // Page: five times the damage of a bullet.
                float laserKB = 5f;

                Vector2 rrp = player.RotatedRelativePoint(player.MountedCenter, true);
                float mouseDX = (float)Main.mouseX - Main.screenPosition.X - rrp.X;
                float mouseDY = (float)Main.mouseY - Main.screenPosition.Y - rrp.Y;

                // Correct for grav potion
                if (player.gravDir == -1f)
                    mouseDY = Main.screenPosition.Y + (float)Main.screenHeight - (float)Main.mouseY - rrp.Y;

                // Unnecessary NaN checks
                float mouseDist = (float)Math.Sqrt((double)(mouseDX * mouseDX + mouseDY * mouseDY));
                if ((float.IsNaN(mouseDX) && float.IsNaN(mouseDY)) || (mouseDX == 0f && mouseDY == 0f))
                {
                    mouseDX = (float)player.direction;
                }
                else
                {
                    mouseDist = laserSpeed / mouseDist;
                }

                rrp = new Vector2(player.Center.X + (Main.rand.NextFloat(200f) * -player.direction) + (Main.mouseX + Main.screenPosition.X - player.position.X), player.MountedCenter.Y - 600f);
                rrp.X = (rrp.X + player.Center.X) / 2f + Main.rand.NextFloat(-200f, 200f);
                rrp.Y -= 100f;
                mouseDX = (float)Main.mouseX + Main.screenPosition.X - rrp.X;
                mouseDY = (float)Main.mouseY + Main.screenPosition.Y - rrp.Y;
                if (mouseDY < 0f)
                {
                    mouseDY *= -1f;
                }
                if (mouseDY < 20f)
                {
                    mouseDY = 20f;
                }
                mouseDist = (float)Math.Sqrt((double)(mouseDX * mouseDX + mouseDY * mouseDY));
                mouseDist = laserSpeed / mouseDist;
                mouseDX *= mouseDist;
                mouseDY *= mouseDist;
                Projectile.NewProjectile(source, rrp, new Vector2(mouseDX, mouseDY + Main.rand.NextFloat(-0.8f, 0.8f)), ModContent.ProjectileType<LegacyAngelicBeam>(), laserDamage, laserKB, player.whoAmI);

                // Play the sound of the laser beam
                SoundEngine.PlaySound(SoundID.Item72, player.Center);

                return false;
            }
        }

        private class AntiMaterielRifleOld : OldGun<AntiMaterielRifle>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.Bullet;
                item.useTime = 60;
                item.useAnimation = 60;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (type == ProjectileID.Bullet)
                    Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyAMRShot>(), damage, knockback, player.whoAmI);
                else
                    Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 1.3f), knockback, player.whoAmI); // Page: 130% damage.

                return false;
            }

            public override void HoldItem(Item item, Player player) => player.scope = true;
        }

        private class ArbalestOld : OldGun<Arbalest>
        {
            private static int totalProjectiles = 1;
            private static float arrowScale = 0.5f;
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.PurificationPowder;
                item.useTime = 7;
                item.useAnimation = 28;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                SoundEngine.PlaySound(SoundID.Item5, player.Center);

                if (totalProjectiles > 4)
                {
                    totalProjectiles = 1;

                    if (arrowScale < 1.5f)
                        arrowScale += 0.05f;
                }

                float spreadScale = arrowScale * arrowScale;
                int spread = (int)(30f * spreadScale);
                for (int i = 0; i < totalProjectiles; i++)
                {
                    float SpeedX = velocity.X + Main.rand.Next(-spread, spread + 1) * 0.05f;
                    float SpeedY = velocity.Y + Main.rand.Next(-spread, spread + 1) * 0.05f;
                    int proj = Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, (int)(damage * arrowScale), knockback * arrowScale, player.whoAmI);
                    Main.projectile[proj].scale = arrowScale;
                    Main.projectile[proj].extraUpdates += 1;
                    Main.projectile[proj].noDropItem = true;
                }

                totalProjectiles++;

                if (arrowScale >= 1.5f)
                    arrowScale = 0.5f;

                return false;
            }
        }

        private class ArterialAssaultOld : OldGun<ArterialAssault>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBloodfireArrowProj>();
                item.useTime = 3;
                item.useAnimation = 15;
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

                vector2 = new Vector2(player.position.X + (float)player.width * 0.5f + (-(float)player.direction) + ((float)Main.mouseX + Main.screenPosition.X - player.position.X), player.MountedCenter.Y - 600f);
                vector2.X = (vector2.X + player.Center.X) / 2f;
                vector2.Y -= 100f;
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
                float speedX4 = num78;
                float speedY5 = num79;
                if (CalamityUtils.CheckWoodenAmmo(type, player))
                {
                    int bloodfire = Projectile.NewProjectile(source, vector2.X, vector2.Y, speedX4, speedY5, ModContent.ProjectileType<LegacyBloodfireArrowProj>(), damage, knockback, player.whoAmI, 0f, 80f);
                    Main.projectile[bloodfire].tileCollide = false;
                }
                else
                {
                    int num121 = Projectile.NewProjectile(source, vector2.X, vector2.Y, speedX4, speedY5, type, damage, knockback, player.whoAmI);
                    Main.projectile[num121].noDropItem = true;
                }
                return false;
            }
        }

        private class AstrealDefeatOld : OldGun<AstrealDefeat>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyAstrealArrow>();
                item.useTime = 4;
                item.useAnimation = 20;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {

                float speed = velocity.Length();
                if (speed > 8f)
                    velocity *= 8f / speed;

                // Always fires Astreal Arrows, regardless of ammo chosen.
                // Normally we like to allow bows to fire normal arrows but this weapon is incredibly overpowered when that is allowed.
                type = item.shoot;
                float aiVar = Main.rand.Next(4);

                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, aiVar);
                return false;
            }
        }

        private class BarracudaGunOld : OldGun<BarracudaGun>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyMechanicalBarracuda>();
                item.useTime = 20;
                item.useAnimation = 20;
                item.UseSound = SoundID.Item10; // was: item.UseSound = new SoundStyle("CalamityMod/Sounds/Item/GunShotBig") with { Volume = 0.5f, Pitch = Main.rand.NextFloat(0.2f, 0.3f) };
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int numProj = 2;
                float rotation = MathHelper.ToRadians(3);
                for (int i = 0; i < numProj; i++)
                {
                    Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (float)(numProj - 1)));
                    Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI);
                }
                return false;
            }
        }

        private class BlissfulBombardierOld : OldGun<BlissfulBombardier>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyNuke>();
                item.useTime = 15;
                item.useAnimation = 15;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.UseSound = SoundID.Item11; // was: item.UseSound = new SoundStyle("CalamityMod/Sounds/Item/DudFire") with { Volume = 0.4f, Pitch = -0.5f, PitchVariance = 0.1f };
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyNuke>(), damage, knockback, player.whoAmI);
                return false;
            }
        }

        private class BloodBoilerOld : OldGun<BloodBoiler>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBloodBoilerFire>();
                item.useTime = 5;
                item.useAnimation = 15;
                item.shootSpeed = 12f; // was: item.shootSpeed = 9.5f;
                item.UseSound = default; // was: item.UseSound = Heartbeat;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (Main.rand.NextFloat() > 0.75f)
                    --player.statLife;
                if (player.statLife <= 0)
                {
                    PlayerDeathReason pdr = PlayerDeathReason.ByCustomReason(Main.rand.NextBool(2) ? player.name + " suffered from severe anemia." : player.name + " was unable to obtain a blood transfusion.");
                    player.KillMe(pdr, 1000.0, 0, false);
                    return false;
                }
                return true;
            }
        }

        private class ChickenCannonOld : OldGun<ChickenCannon>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyChickenRocket>();
                item.useTime = item.useAnimation = 33;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[ModContent.ProjectileType<LegacyChickenCannonHeld>()] <= 0 || player.altFunctionUse == 2;

            public override bool AltFunctionUse(Item item, Player player) => true;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                // Play a sound and detonate all in-flight rockets, but don't shoot anything.
                if (player.altFunctionUse == 2)
                {
                    SoundEngine.PlaySound(SoundID.Item110, position);
                    // All rockets explode on the next frame.
                    foreach (Projectile rocket in Main.ActiveProjectiles)
                    {
                        if (rocket.owner != player.whoAmI || rocket.type != item.shoot)
                            continue;
                        rocket.timeLeft = 1;
                        rocket.netUpdate = true;
                        rocket.netSpam = 0;
                    }
                    return false;
                }

                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyChickenCannonHeld>(), 0, 0f, player.whoAmI, 1);
                // Otherwise just play a grenade launcher sound and fire a rocket.
                //Main.PlaySound(SoundID.Item61, position);
                //Projectile.NewProjectile(source, position, velocity, item.shoot, damage, knockback, player.whoAmI);
                return false;
            }

            public override float UseSpeedMultiplier(Item item, Player player) => player.altFunctionUse == 2 ? 5f : 1f;

            public override void HoldItem(Item item, Player player)
            {
                item.channel = player.altFunctionUse != 2;
                item.noUseGraphic = player.altFunctionUse != 2;
            }

            public override bool CanConsumeAmmo(Item item, Item ammo, Player player) => player.altFunctionUse != 2;
        }

        private class CondemnationOld : OldGun<Condemnation>
        {
            public const int MaxLoadedArrows = 8;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCondemnationArrow>();
                item.useTime = item.useAnimation = 23;
                item.shootSpeed = 14.5f; // was: item.shootSpeed = 16f;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[ModContent.ProjectileType<LegacyCondemnationHoldout>()] <= 0;

            public override bool AltFunctionUse(Item item, Player player) => true;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Vector2 shootVelocity = velocity;
                Vector2 shootDirection = shootVelocity.SafeNormalize(Vector2.UnitX * player.direction);



                // Single arrow firing.
                if (player.Calamity().mouseRight)
                {
                    Vector2 tipPosition = position + shootDirection * 110f;
                    Projectile.NewProjectile(source, tipPosition, shootVelocity, item.shoot, damage, knockback, player.whoAmI);
                }

                // Charge-up. Done via a holdout projectile.
                else
                    Projectile.NewProjectile(source, position, shootDirection, ModContent.ProjectileType<LegacyCondemnationHoldout>(), 0, 0f, player.whoAmI);
                return false;
            }

            public override void HoldItem(Item item, Player player)
            {
                if (Main.myPlayer == player.whoAmI)
                    player.Calamity().rightClickListener = true;

                if (player.Calamity().mouseRight && player.ownedProjectileCounts[ModContent.ProjectileType<LegacyCondemnationHoldout>()] <= 0)
                {
                    item.noUseGraphic = false;
                }
                else
                {
                    item.noUseGraphic = true;
                }
            }
        }

        private class CrackshotColtOld : OldGun<CrackshotColt>
        {
            public static readonly SoundStyle ShootSound = new("CalamityMod/Sounds/Item/CrackshotColtShot") { PitchVariance = 0.1f };
            public static readonly SoundStyle BlingSound = new("CalamityMod/Sounds/Custom/Ultrabling") { PitchVariance = 0.5f };
            public static float MaxDownwardsAngle4Coin = MathHelper.PiOver4;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyCrackshotBlast>();
                item.useTime = 35;
                item.useAnimation = 35;
                item.UseSound = ShootSound with { Volume = 0.6f}; // was: item.UseSound = ShootSound;
            }

            public override bool CanUseItem(Item item, Player player)
            {
                if (player.altFunctionUse == 2)
                    return player.CanAfford(1); //Breaks if the player has > 999 plat. Ask tml people to fix that?
                return true;
            }

            public override bool AltFunctionUse(Item item, Player player) => true;

            public override bool? UseItem(Item item, Player player)
            {
                if (player.altFunctionUse == 2)
                {
                    player.BuyItem(1);
                }

                return null;
            }

            public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
            {

                //Override every projectile
                type = ModContent.ProjectileType<LegacyCrackshotBlast>();

                if (player.altFunctionUse == 2)
                {
                    damage = 0;
                    type = ModContent.ProjectileType<LegacyCrackshotCoin>() ;

                    //Ok the velocity is flipped because the in world coordinates have 0 at the top, so to do the typical trigo stuff we flip it, you get me.
                    float shootAngle = (player.Calamity().mouseWorld - player.MountedCenter).ToRotation() * -1;

                    if (shootAngle > -MathHelper.Pi + MaxDownwardsAngle4Coin && shootAngle < -MathHelper.PiOver2)
                        shootAngle = -MathHelper.Pi + MaxDownwardsAngle4Coin;

                    else if (shootAngle < -MaxDownwardsAngle4Coin && shootAngle >= -MathHelper.PiOver2)
                        shootAngle = -MaxDownwardsAngle4Coin;

                    velocity = (shootAngle * -1).ToRotationVector2() * 1.3f - Vector2.UnitY * 1.12f + player.velocity / 4f;
                }
            }

            public override float UseSpeedMultiplier(Item item, Player player)
            {
                if (player.altFunctionUse == 2)
                    return 1.3f;
                return 1f;
            }

            public override void HoldItem(Item item, Player player) => player.Calamity().mouseWorldListener = true;

            public override void UseItemFrame(Item item, Player player)
            {
                player.direction = Math.Sign((player.Calamity().mouseWorld - player.Center).X);

                float animProgress = 1 - player.itemTime / (float)player.itemTimeMax;
                float rotation = (player.Center - player.Calamity().mouseWorld).ToRotation() * player.gravDir + MathHelper.PiOver2;
                if (animProgress < 0.4f)
                    rotation += -0.45f * (float)Math.Pow((0.4f - animProgress) / 0.4f, 2) * player.direction;

                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, rotation);
            }

            public override void UseStyle(Item item, Player player, Rectangle heldItemFrame)
            {
                player.direction = Math.Sign((player.Calamity().mouseWorld - player.Center).X);
                float itemRotation = player.compositeFrontArm.rotation + MathHelper.PiOver2 * player.gravDir;

                Vector2 itemPosition = player.MountedCenter + itemRotation.ToRotationVector2() * 7f;
                Vector2 itemSize = new Vector2(40, 20);
                Vector2 itemOrigin = new Vector2(-15, 1);

                CalamityUtils.CleanHoldStyle(player, itemRotation, itemPosition, itemSize, itemOrigin);
            }

            public override void UseAnimation(Item item, Player player)
            {
                item.UseSound = ShootSound with { Volume = 0.6f};
                if (player.altFunctionUse == 2)
                    item.UseSound = BlingSound;
            }

            public override bool CanConsumeAmmo(Item item, Item ammo, Player player) => player.altFunctionUse != 2;
        }

        private class EternalBlizzardOld : OldGun<EternalBlizzard>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyIcicleArrowProj>();
                item.useTime = 18;
                item.useAnimation = 18;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float SpeedX = velocity.X + (float)Main.rand.Next(-10, 11) * 0.05f;
                float SpeedY = velocity.Y + (float)Main.rand.Next(-10, 11) * 0.05f;
                int index = Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, ModContent.ProjectileType<LegacyIcicleArrowProj>(), (int)(damage * 0.7f), knockback, player.whoAmI);
                Main.projectile[index].noDropItem = true;

                return true;
            }
        }

        private class FlarewingBowOld : OldGun<FlarewingBow>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.WoodenArrowFriendly;
                item.useTime = 30;
                item.useAnimation = 30;
                item.shootSpeed = 16f; // was: item.shootSpeed = 18f;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Vector2 vector2 = player.RotatedRelativePoint(player.MountedCenter, true);
                float num117 = 0.314159274f;
                int num118 = 5; // Page: 5 arrows.
                Vector2 vector7 = velocity;
                vector7.Normalize();
                vector7 *= 50f;
                bool flag11 = Collision.CanHit(vector2, 0, 0, vector2 + vector7, 0, 0);
                for (int num119 = 0; num119 < num118; num119++)
                {
                    float num120 = (float)num119 - ((float)num118 - 1f) / 2f;
                    Vector2 value9 = vector7.RotatedBy((double)(num117 * num120), default);
                    if (!flag11)
                    {
                        value9 -= vector7;
                    }
                    if (CalamityUtils.CheckWoodenAmmo(type, player))
                    {
                        int num123 = Projectile.NewProjectile(source, vector2.X + value9.X, vector2.Y + value9.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyFlareBat>(), damage, knockback, player.whoAmI);
                        Main.projectile[num123].noDropItem = true;
                    }
                    else
                    {
                        int num123 = Projectile.NewProjectile(source, vector2.X + value9.X, vector2.Y + value9.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI);
                        Main.projectile[num123].noDropItem = true;
                    }
                }
                return false;
            }
        }

        private class FlurrystormCannonOld : OldGun<FlurrystormCannon>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyFlurrystormCannonShooting>();
                item.useTime = 16;
                item.useAnimation = 16;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] <= 0;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyFlurrystormCannonShooting>(), damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }

            protected override float AmmoSaved => 0.5f;
        }

        private class HalleysInfernoOld : OldGun<HalleysInferno>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyHalleysComet>();
                item.useTime = item.useAnimation = 30;
                item.shootSpeed = 14.6f; // was: item.shootSpeed = 12f;
                item.reuseDelay = default; // was: item.reuseDelay = 39;
                item.UseSound = SoundID.Item34; // was: item.UseSound = ShootSound;
            }

            protected override float AmmoSaved => 0.5f;

            public override void HoldItem(Item item, Player player) => player.scope = true;
        }

        private class InfinityOld : OldGun<Infinity>
        {
            private static int rotation;
            private static bool limit = true;

            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.PurificationPowder;
                item.useTime = 2;
                item.useAnimation = 18;
                item.shootSpeed = 12f; // was: item.shootSpeed = 6f;
                item.reuseDelay = 6; // was: None
            }

            public override bool AltFunctionUse(Item item, Player player)
            {
                return true;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.altFunctionUse == 2)
                {
                    //If you right click, shoots an helix of normal bullets
                    Vector2 num7 = velocity.RotatedBy(MathHelper.ToRadians(rotation));
                    Vector2 num8 = velocity.RotatedBy(MathHelper.ToRadians(-rotation));
                    int shot1 = Projectile.NewProjectile(source, position.X, position.Y, num7.X, num7.Y, type, damage, knockback, player.whoAmI, 0f, 0f);
                    Main.projectile[shot1].timeLeft = 180;
                    int shot2 = Projectile.NewProjectile(source, position.X, position.Y, num8.X, num8.Y, type, damage, knockback, player.whoAmI, 0f, 0f);
                    Main.projectile[shot2].timeLeft = 180;
                    //Code to constantly make the shooting go side to side to make the helix
                    if (limit)
                    {
                        rotation += 2;
                    }
                    else
                    {
                        rotation -= 2;
                    }
                    if (rotation >= 15)
                    {
                        limit = false;
                    }
                    else if (rotation <= -15)
                    {
                        limit = true;
                    }
                    return false;
                }
                else
                {
                    //If left click, do the same as above but spawn Charged Blasts instead
                    Vector2 num7 = velocity.RotatedBy(MathHelper.ToRadians(rotation));
                    Vector2 num8 = velocity.RotatedBy(MathHelper.ToRadians(-rotation));
                    int shot1 = Projectile.NewProjectile(source, position.X, position.Y, num7.X, num7.Y, ModContent.ProjectileType<LegacySplittingBlast>(), damage, knockback, player.whoAmI, 0f, 0f);
                    Main.projectile[shot1].timeLeft = 180;
                    int shot2 = Projectile.NewProjectile(source, position.X, position.Y, num8.X, num8.Y, ModContent.ProjectileType<LegacySplittingBlast>(), damage, knockback, player.whoAmI, 0f, 0f);
                    Main.projectile[shot2].timeLeft = 180;
                    if (limit)
                    {
                        rotation += 2;
                    }
                    else
                    {
                        rotation -= 2;
                    }
                    if (rotation >= 15)
                    {
                        limit = false;
                    }
                    else if (rotation <= -15)
                    {
                        limit = true;
                    }
                    return false;
                }
            }
        }

        private class MagnomalyCannonOld : OldGun<MagnomalyCannon>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyMagnomalyRocket>();
                item.useTime = 15;
                item.useAnimation = 15;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyMagnomalyRocket>(), damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }

            protected override float AmmoSaved => 0.66f;
        }

        private class MegalodonOld : OldGun<Megalodon>
        {
            private static int shotType = 0;
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.PurificationPowder;
                item.useTime = 6;
                item.useAnimation = 6;
                item.shootSpeed = 16f; // was: item.shootSpeed = 2f;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.UseSound = SoundID.Item11; // was: item.UseSound = null;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float SpeedX = velocity.X + Main.rand.Next(-10, 11) * 0.05f;
                float SpeedY = velocity.Y + Main.rand.Next(-10, 11) * 0.05f;

                if (shotType > 2)
                    shotType = 1;

                if (shotType == 1)
                    Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, damage, knockback, player.whoAmI, 0.0f, 0.0f);
                else
                    Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, ModContent.ProjectileType<LegacyArcherfishShot>(), damage, knockback, player.whoAmI, 0f, 0f);

                shotType++;

                return false;
            }

            public override bool CanConsumeAmmo(Item item, Item ammo, Player player)
            {
                if (shotType == 2)
                    return false;
                return true;
            }
        }

        private class MineralMortarOld : OldGun<MineralMortar>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyOnyxSharkBomb>();
                item.useTime = 33;
                item.useAnimation = 33;
                item.shootSpeed = 14f; // was: item.shootSpeed = 25f;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.UseSound = SoundID.Item11; // was: item.UseSound = new SoundStyle("CalamityMod/Sounds/Item/DudFire") with { Volume = .4f, Pitch = -.9f, PitchVariance = 0.1f };
                item.autoReuse = true; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyOnyxSharkBomb>(), damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }
        }

        private class NorfleetOld : OldGun<Norfleet>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyNorfleetCannon>();
                item.useTime = 75;
                item.useAnimation = 75;
                item.reuseDelay = 0; // was: None
                item.UseSound = SoundID.Item92; // was: item.UseSound = null;
                item.useAmmo = AmmoID.FallenStar; // was: None
                item.useTurn = false; // was: None
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] <= 0;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyNorfleetCannon>(), 0, 0f, player.whoAmI);
                return false;
            }
        }
    }
}
