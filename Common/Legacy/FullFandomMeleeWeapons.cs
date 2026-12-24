// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Projectiles.Melee.Spears;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    public class FullFandomMeleeWeapons
    {
        private class AstralPikeOld : OldSword<AstralPike>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyAstralPikeProj>();
                item.useTime = 13;
                item.useAnimation = 13;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] <= 0;
        }

        private class AvalancheOld : OldSword<Avalanche>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.None;
                item.useTime = 35;
                item.useAnimation = 35;
                item.scale = 1.5f; // was: None
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                var source = player.GetSource_ItemUse(item);
                int totalProjectiles = 4;
                float radians = MathHelper.TwoPi / totalProjectiles;
                int type = ModContent.ProjectileType<LegacyIceBombFriendly>();
                int bombDamage = player.CalcIntDamage<MeleeDamageClass>(item.damage);
                float velocity = 4f;
                double angleA = radians * 0.5;
                double angleB = MathHelper.ToRadians(90f) - angleA;
                float velocityX = (float)(velocity * Math.Sin(angleA) / Math.Sin(angleB));
                Vector2 spinningPoint = Main.rand.NextBool() ? new Vector2(0f, -velocity) : new Vector2(-velocityX, -velocity);
                for (int k = 0; k < totalProjectiles; k++)
                {
                    Vector2 vector255 = spinningPoint.RotatedBy(radians * k);
                    Projectile.NewProjectile(source, player.Center, vector255, type, bombDamage, hit.Knockback, Main.myPlayer);
                }
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (Main.rand.NextBool(3))
                {
                    int num250 = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 67, (float)(player.direction * 2), 0f, 150, default, 1.5f);
                    Main.dust[num250].velocity *= 0.2f;
                }
            }
        }

        private class BalefulHarvesterOld : OldSword<BalefulHarvester>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.None;
                item.useTime = 22;
                item.useAnimation = 22;
                item.useStyle = ItemUseStyleID.Swing; // was: item.useStyle = ItemUseStyleID.Shoot;
                item.noMelee = default; // was: item.noMelee = true;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.UseSound = SoundID.Item1; // was: item.UseSound = null;
                item.scale = 1.5f; // was: None
                item.width = 66; // was: item.width = 92;
                item.height = 66; // was: item.height = 106;
                item.DamageType = DamageClass.Melee; // was: item.DamageType = TrueMeleeDamageClass.Instance;
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                int damage = player.GetWeaponDamage(item);
                int type = Main.rand.NextBool() ? ModContent.ProjectileType<LegacyBalefulHarvesterProjectile>() : ProjectileID.FlamingJack;
                CalamityPlayer.HorsemansBladeOnHit(player, target.whoAmI, (int)(damage * 1.5f), hit.Knockback, 0, type);
                target.AddBuff(BuffID.OnFire, 240);
            }
        }

        private class BallOFuguOld : OldSword<BallOFugu>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBallOFuguProj>();
                item.useTime = 20;
                item.useAnimation = 20;
            }
        }

        private class BladecrestOathswordOld : OldSword<BladecrestOathsword>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyBladecrestOathswordProj>();
                item.useTime = 21;
                item.useAnimation = 21;
                item.noMelee = default; // was: item.noMelee = true;
                item.channel = true; // was: None
                item.UseSound = SoundID.Item1; // was: item.UseSound = null;
                item.useTurn = true; // was: None
            }

            public override bool CanUseItem(Item item, Player player)
            {
                int bladeProjID = ModContent.ProjectileType<LegacyBladecrestOathswordProj>();
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    if (Main.projectile[i].type != bladeProjID || !Main.projectile[i].active || Main.projectile[i].owner != player.whoAmI)
                        continue;
    
                    return Main.projectile[i].ModProjectile<LegacyBladecrestOathswordProj>().PostSwingRepositionDelay <= 0f;
                }
    
                return base.CanUseItem(item, player);
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo spawnSource, Vector2 position, Vector2 velocity, int type, int damage, float knockback) => false;

            public override bool? CanHitNPC(Item item, Player player, NPC target) => false;

            public override bool CanHitPvp(Item item, Player player, Player target) => false;
        }

        private class DarklightGreatswordOld : OldSword<DarklightGreatsword>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyDarkBeam>();
                item.useTime = 36;
                item.useAnimation = 36;
                item.shootSpeed = 25f; // was: item.shootSpeed = ShootSpeed;
                item.scale = 1.5f; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                type = Main.rand.NextBool(2) ? type : ModContent.ProjectileType<LegacyLightBeam>();
                Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, (int)(damage * 0.8), knockback, player.whoAmI);
                return false;
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                target.AddBuff(BuffID.Frostburn, 180);
            }

            public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
            {
                target.AddBuff(BuffID.Frostburn, 180);
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (Main.rand.NextBool(3))
                    Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, 29);
            }
        }

        private class DragonRageOld : OldSword<DragonRage>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyDragonRageStaff>();
                item.useTime = 25;
                item.useAnimation = item.useTime = 25;
            }
        }

        private class EmpyreanKnivesOld : OldSword<EmpyreanKnives>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyEmpyreanKnife>();
                item.useTime = 15;
                item.useAnimation = 15;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float num72 = item.shootSpeed;
                Vector2 vector2 = player.RotatedRelativePoint(player.MountedCenter, true);
                Vector2 value = Vector2.UnitX.RotatedBy((double)player.fullRotation, default);
                Vector2 vector3 = Main.MouseWorld - vector2;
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
                int num146 = 4;
                if (Main.rand.NextBool(2))
                {
                    num146++;
                }
                if (Main.rand.NextBool(4))
                {
                    num146++;
                }
                if (Main.rand.NextBool(8))
                {
                    num146++;
                }
                if (Main.rand.NextBool(16))
                {
                    num146++;
                }
                for (int num147 = 0; num147 < num146; num147++)
                {
                    float num148 = num78;
                    float num149 = num79;
                    float num150 = 0.05f * (float)num147;
                    num148 += (float)Main.rand.Next(-25, 26) * num150;
                    num149 += (float)Main.rand.Next(-25, 26) * num150;
                    num80 = (float)Math.Sqrt((double)(num148 * num148 + num149 * num149));
                    num80 = num72 / num80;
                    num148 *= num80;
                    num149 *= num80;
                    float x4 = vector2.X;
                    float y4 = vector2.Y;
                    Projectile.NewProjectile(source, x4, y4, num148, num149, type, damage, knockback, player.whoAmI, 0f, 0f);
                }
                return false;
            }
        }

        private class EntropicClaymoreOld : OldSword<EntropicClaymore>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyEntropicFlechetteSmall>();
                item.useTime = 26;
                item.useAnimation = 26;
                item.UseSound = SoundID.Item1; // was: item.UseSound = new SoundStyle("CalamityMod/Sounds/Item/SwingMid") with { Volume = 0.5f, Pitch = Main.rand.NextFloat(-0.3f, -0.4f) };
                item.height = 106; // was: item.height = 130;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                int num6 = Main.rand.Next(4, 6);
                for (int index = 0; index < num6; ++index)
                {
                    float SpeedX = velocity.X + (float)Main.rand.Next(-20, 21) * 0.05f;
                    float SpeedY = velocity.Y + (float)Main.rand.Next(-20, 21) * 0.05f;
                    float damageMult = 0.5f;
                    switch (index)
                    {
                        case 0:
                            type = ModContent.ProjectileType<LegacyEntropicFlechetteSmall>();
                            break;
                        case 1:
                            type = ModContent.ProjectileType<LegacyEntropicFlechette>();
                            damageMult = 0.65f;
                            break;
                        case 2:
                            type = ModContent.ProjectileType<LegacyEntropicFlechetteLarge>();
                            damageMult = 0.8f;
                            break;
                        default:
                            break;
                    }
                    Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, (int)(damage * damageMult), knockback, player.whoAmI, 0f, 0f);
                }
                return false;
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (Main.rand.NextBool(3))
                {
                    int dust = Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, 27);
                }
            }

            public override void UseItemHitbox(Item item, Player player, ref Rectangle hitbox, ref bool noHitbox)
            {
                hitbox = CalamityUtils.FixSwingHitbox(118, 118);
            }
        }

        private class ForsakenSaberOld : OldSword<ForsakenSaber>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySandBlade>();
                item.useTime = 18;
                item.useAnimation = 18;
                item.width = 46; // was: item.width = 66;
                item.height = 56; // was: item.height = 74;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                for (int projectiles = 0; projectiles < 3; projectiles++)
                {
                    float SpeedX = velocity.X + Main.rand.Next(-40, 41) * 0.05f;
                    float SpeedY = velocity.Y + Main.rand.Next(-40, 41) * 0.05f;
                    Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, (int)(damage * 0.8), knockback, player.whoAmI);
                }
                return false;
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (Main.rand.NextBool(3))
                {
                    int dust = Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, 159);
                }
            }
        }

        private class GeliticBladeOld : OldSword<GeliticBlade>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyGelWave>();
                item.useTime = 30;
                item.useAnimation = 30;
                item.shootSpeed = 9f; // was: item.shootSpeed = 16f;
                item.UseSound = SoundID.Item1; // was: item.UseSound = UseSound;
                item.width = 62; // was: item.width = 44;
                item.height = 62; // was: item.height = 70;
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                target.AddBuff(BuffID.Slimed, 300);
            }

            public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
            {
                target.AddBuff(BuffID.Slimed, 300);
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (Main.rand.NextBool(3))
                {
                    int dust = Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, 20);
                }
            }
        }
    }
}
