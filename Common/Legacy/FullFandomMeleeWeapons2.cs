// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Tools;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.NPCs.DevourerofGods;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CalamityMod.CalPlayer;
using CalamityMod.NPCs;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.NPCs.Polterghast;
using CalamityMod.NPCs.Signus;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    public class FullFandomMeleeWeapons2
    {
        private class HolyColliderOld : OldSword<HolyCollider>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.None;
                item.useTime = 22;
                item.useAnimation = 22;
                item.noMelee = default; // was: item.noMelee = true;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.UseSound = SoundID.Item1; // was: None
                item.scale = 1.5f; // was: None
                item.width = 94; // was: item.width = 114;
                item.height = 80; // was: item.height = 146;
                item.DamageType = DamageClass.Melee; // was: item.DamageType = TrueMeleeDamageClass.Instance;
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                var source = player.GetSource_ItemUse(item);
                SoundEngine.PlaySound(SoundID.Item14, target.position);
                float spread = 45f * 0.0174f;
                double startAngle = Math.Atan2(item.shootSpeed, item.shootSpeed) - spread / 2;
                double deltaAngle = spread / 8f;
                double offsetAngle;
                int i;
                int holyFireDamage = player.CalcIntDamage<MeleeDamageClass>(0.3f * item.damage);
                for (i = 0; i < 4; i++)
                {
                    offsetAngle = startAngle + deltaAngle * (i + i * i) / 2f + 32f * i;
                    Projectile.NewProjectile(source, target.Center.X, target.Center.Y, (float)(Math.Sin(offsetAngle) * 5f), (float)(Math.Cos(offsetAngle) * 5f), ModContent.ProjectileType<LegacyHolyColliderHolyFire>(), holyFireDamage, hit.Knockback, Main.myPlayer);
                    Projectile.NewProjectile(source, target.Center.X, target.Center.Y, (float)(-Math.Sin(offsetAngle) * 5f), (float)(-Math.Cos(offsetAngle) * 5f), ModContent.ProjectileType<LegacyHolyColliderHolyFire>(), holyFireDamage, hit.Knockback, Main.myPlayer);
                }
            }
        }

        private class MonstrousKnivesOld : OldSword<MonstrousKnives>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyMonstrousKnife>();
                item.useTime = 21;
                item.useAnimation = 21;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                float speed = item.shootSpeed;
                Vector2 playerPos = player.RotatedRelativePoint(player.MountedCenter, true);
                float xDist = Main.mouseX + Main.screenPosition.X - playerPos.X;
                float yDist = Main.mouseY + Main.screenPosition.Y - playerPos.Y;
                if (player.gravDir == -1f)
                {
                    yDist = Main.screenPosition.Y + Main.screenHeight - Main.mouseY - playerPos.Y;
                }
                Vector2 vector = new Vector2(xDist, yDist);
                float speedMult = vector.Length();
                if ((float.IsNaN(xDist) && float.IsNaN(yDist)) || (xDist == 0f && yDist == 0f))
                {
                    xDist = player.direction;
                    yDist = 0f;
                    speedMult = speed;
                }
                else
                {
                    speedMult = speed / speedMult;
                }
                xDist *= speedMult;
                yDist *= speedMult;
                int knifeAmt = 3;
                if (Main.rand.NextBool(2))
                {
                    knifeAmt++;
                }
                if (Main.rand.NextBool(4))
                {
                    knifeAmt++;
                }
                if (Main.rand.NextBool(8))
                {
                    knifeAmt++;
                }
                for (int i = 0; i < knifeAmt; i++)
                {
                    float xVec = xDist;
                    float yVec = yDist;
                    float spreadMult = 0.05f * i;
                    xVec += Main.rand.NextFloat(-25f, 25f) * spreadMult;
                    yVec += Main.rand.NextFloat(-25f, 25f) * spreadMult;
                    Vector2 directionToShoot = new Vector2(xVec, yVec);
                    speedMult = directionToShoot.Length();
                    speedMult = speed / speedMult;
                    xVec *= speedMult;
                    yVec *= speedMult;
                    directionToShoot = new Vector2(xVec, yVec);
                    Projectile.NewProjectile(source, playerPos, directionToShoot, type, damage, knockback, player.whoAmI, 0f, 0f);
                }
                return false;
            }
        }

        private class PrismaticBreakerOld : OldSword<PrismaticBreaker>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPrismaticBeam>();
                item.useTime = item.useAnimation = 13;
                item.useStyle = ItemUseStyleID.Swing; // was: item.useStyle = ItemUseStyleID.Shoot;
                item.noMelee = default; // was: item.noMelee = true;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.reuseDelay = default; // was: item.reuseDelay = 30;
                item.UseSound = SoundID.Item1; // was: None
                item.autoReuse = true; // was: None
                item.useTurn = true; // was: None
                item.DamageType = DamageClass.Melee; // was: item.DamageType = MeleeRangedHybridDamageClass.Instance;
            }

            public override bool CanUseItem(Item item, Player player)
            {
                if (player.altFunctionUse == 2)
                {
                    item.UseSound = SoundID.Item1;
                    item.useStyle = ItemUseStyleID.Swing;
                    item.useTurn = true;
                    item.autoReuse = true;
                    item.noMelee = false;
                    item.channel = false;
                }
                else
                {
                    item.UseSound = CrystylCrusher.ChargeSound;
                    item.useStyle = ItemUseStyleID.Shoot;
                    item.useTurn = false;
                    item.autoReuse = false;
                    item.noMelee = true;
                    item.channel = true;
                }
                return base.CanUseItem(item, player);
            }

            public override bool AltFunctionUse(Item item, Player player) => true;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.altFunctionUse == 2)
                {
                    Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyPrismaticWave>(), damage, knockback, player.whoAmI);
                }
                else
                {
                    Projectile.NewProjectile(source, position.X, position.Y, velocity.X * 0.5f, velocity.Y * 0.5f, type, damage, knockback, player.whoAmI);
                }
                return false;
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                target.AddBuff(ModContent.BuffType<Nightwither>(), 300);
                target.AddBuff(BuffID.Daybreak, 300);
            }

            public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
            {
                target.AddBuff(ModContent.BuffType<Nightwither>(), 300);
                target.AddBuff(BuffID.Daybreak, 300);
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (Main.rand.NextBool(4))
                {
                    Dust rainbow = Main.dust[Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, 267, 0f, 0f, 50, Main.rand.Next(LegacyPrismaticBeam.Colors), 0.8f)];
                    rainbow.noGravity = true;
                }
            }

            public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
            {
                StatModifier halfMelee = damage.Scale(0.5f);
                damage = halfMelee.CombineWith(player.GetTotalDamage<RangedDamageClass>().Scale(0.5f));
            }
        }

        private class PwnagehammerOld : OldSword<Pwnagehammer>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPwnagehammerProj>();
                item.useTime = 48;
                item.useAnimation = item.useTime = 48;
                item.shootSpeed = 24.4f; // was: item.shootSpeed = 22f;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Vector2 yeetOffset = Vector2.Normalize(velocity) * 40f;
                if (Collision.CanHit(position, 0, 0, position + yeetOffset, 0, 0))
                {
                    position += yeetOffset;
                }
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, Main.rand.NextBool(5) ? 1f : -1f);
                return false;
            }
        }

        private class RemsRevengeOld : OldSword<RemsRevenge>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyRemsRevengeProj>();
                item.useTime = 15;
                item.useAnimation = 15;
            }
        }

        private class RoxcaliburOld : OldSword<Roxcalibur>
        {
            private static int Roxcooldown = 901;
            private static int RoxCanUse = 0;
            private static int RoxCanAlt = 0;
            private static bool RoxAlt = false;
            private static bool Didrefresh = false;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyRox1>();
                item.useTime = 45;
                item.useAnimation = 45;
                item.shootSpeed = 10f; // was: item.shootSpeed = 4f;
                item.useStyle = ItemUseStyleID.Swing; // was: item.useStyle = ItemUseStyleID.Shoot;
                item.noMelee = default; // was: item.noMelee = true;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.channel = default; // was: item.channel = true;
                item.reuseDelay = default; // was: item.reuseDelay = 10;
                item.autoReuse = true; // was: item.autoReuse = false;
            }

            public override void UpdateInventory(Item item, Player player)
            {
                //Timers for the cooldown and usage of the weapon
                Roxcooldown++;
                RoxCanUse++;
                RoxCanAlt++;
                if (Roxcooldown == 900)
                {
                    for (int i = 0; i < 50; i++)
                    {
                        int d = Dust.NewDust(player.Center, player.width, player.height, 191, Main.rand.Next(-8, 9), Main.rand.Next(-8, 9), 100, default, 1);
                        Main.dust[d].noGravity = true;
                        Main.dust[d].position = player.Center;
                    }
                    SoundEngine.PlaySound(SoundID.Item70, player.position);
                }
                bool diving = player.ownedProjectileCounts[ModContent.ProjectileType<LegacyRoxSlam>()] > 0;
                // Resets the weapon usage if the alt fire collides with the ground
                if (RoxAlt && !diving)
                {
                    player.itemAnimation = 0;
                    player.itemTime = 0;
                    RoxCanUse = 0;
                    RoxAlt = false;
                    Didrefresh = false;
                }
                // Controls what happens when the alt fire is active
                if (RoxAlt && diving)
                {
                    if (player.mount.Active)
                        player.mount.Dismount(player);
                    player.maxFallSpeed = 22f;
                    player.controlJump = false;
                    player.controlUp = false;
                    player.dashDelay = 60;
                }
            }

            public override bool CanUseItem(Item item, Player player)
            {
                //Only useable in hardmode and if a second has passed after the alt fire ended
                return Main.hardMode && RoxCanUse >= 60;
            }

            public override bool AltFunctionUse(Item item, Player player)
            {
                return RoxCanAlt >= item.useAnimation + 5 && player.position.Y != player.oldPosition.Y && !player.mount.Active && player.gravDir != -1;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (item.useStyle == ItemUseStyleID.HoldUp)
                {
                    //Spawns a projectile on the tip of the sword in the alt fire
                    float positionx;
                    float positiony = position.Y + (item.height / 2) + 23;
    
                    int cooldown = 0;
                    //Check if the entire cooldown has passed
                    if (Roxcooldown >= 900)
                    {
                        cooldown = 1;
                    }
                    // Makes the projectile spawn in the proper position on the X axis
                    if (player.direction == 1)
                    {
                        positionx = position.X + 6;
                    }
                    else
                    {
                        positionx = position.X - 8;
                    }
                    Projectile.NewProjectile(source, positionx, positiony - (player.height / 10f), player.velocity.X, player.velocity.Y, ModContent.ProjectileType<LegacyRoxSlam>(), 0, 0, player.whoAmI, cooldown);
                    //Resets the cooldown after shooting
                    if (Roxcooldown >= 900)
                    {
                        Roxcooldown = 0;
                        //"Why yes i did refresh the cooldown whatcha gonna do about it?" -continues on OnHitNPC
                        Didrefresh = true;
                    }
                    return false;
                }
                else
                {
                    for (int i = 0; i < 3; i++)
                    {
                        //Else shoot the spread of rock shards
                        int rotation = Main.rand.Next(-10, 11);
                        Vector2 pertubedspeed = new Vector2(velocity.X / 2, -10f * player.gravDir).RotatedBy(MathHelper.ToRadians(rotation));
                        Projectile.NewProjectile(source, position.X, position.Y, pertubedspeed.X, pertubedspeed.Y, ModContent.ProjectileType<LegacyRox1>(), (int)(damage * 0.4), 1f, player.whoAmI, Main.rand.Next(3));
                    }
                    RoxCanAlt = 0;
    
                    return false;
                }
            }

            public override float UseSpeedMultiplier(Item item, Player player)
            {
                //If you use alt fire it can hold the sword for way longer
                if (player.altFunctionUse == 2)
                {
                    //Use animation 40/0.1 = 400
                    return 0.1f;
                }
                else
                {
                    return 1f;
                }
            }

            public override void UseStyle(Item item, Player player, Rectangle heldItemFrame)
            {
                //Modifies the altfire use style and the location of the sprite of the weapon
                if (player.altFunctionUse == 2)
                {
                    player.itemLocation.X -= 32f * player.direction;
                    player.itemLocation.Y -= 60f;
                    item.useStyle = ItemUseStyleID.HoldUp;
                    RoxAlt = true;
                }
                //Modifies to use style and hold out of the main fire mode
                else
                {
                    player.itemLocation += new Vector2(-7.5f * player.direction, 8.5f * player.gravDir).RotatedBy(player.itemRotation);
                    item.useStyle = ItemUseStyleID.Swing;
                    RoxAlt = false;
                }
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                if (item.useStyle == ItemUseStyleID.HoldUp)
                {
                    if (player.whoAmI == Main.myPlayer)
                    {
                        //"Well you did refresh the cooldown but like i dont want it to be wasted on an enemy hit so imma ask you for a refund"
                        if (Didrefresh)
                        {
                            Roxcooldown = 900;
                            Didrefresh = false;
                        }
                        //End the alt attack
                        player.itemAnimation = 0;
                        player.itemTime = 0;
                        RoxAlt = false;
                        RoxCanUse = 0;
                        player.velocity.Y = -16f;
                        player.fallStart = (int)(player.position.Y / 16f);
                    }
                }
            }

            public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
            {
                if (item.useStyle == ItemUseStyleID.HoldUp)
                {
                    if (player.whoAmI == Main.myPlayer)
                    {
                        //"Well you did refresh the cooldown but like i dont want it to be wasted on a player hit so imma ask you for a refund"
                        if (Didrefresh)
                        {
                            Roxcooldown = 900;
                            Didrefresh = false;
                        }
                        //End the alt attack
                        player.itemAnimation = 0;
                        player.itemTime = 0;
                        RoxAlt = false;
                        RoxCanUse = 0;
                        player.velocity.Y = -16f;
                        player.fallStart = (int)(player.position.Y / 16f);
                    }
                }
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (player.altFunctionUse == 2)
                {
                    //Prevents the player from getting stuck on tiles like platforms
                    if (player.position.Y == player.oldPosition.Y)
                    {
                        player.itemAnimation = 0;
                        player.itemTime = 0;
                        RoxAlt = false;
                        RoxCanUse = 0;
                        if (Didrefresh)
                        {
                            Roxcooldown = 900;
                            Didrefresh = false;
                        }
                    }
                    // Makes the player forcefully dive down
                    if (CalamityUtils.CountHookProj() <= 0)
                        player.velocity.Y = player.maxFallSpeed;
                    //Rotates the sprite of the item on alt fire to have it point downwards
                    player.itemRotation = player.direction * MathHelper.ToRadians(135f);
                    //Dust trail
                    int dusty = hitbox.Y + (hitbox.Height / 2);
                    Dust.NewDust(new Vector2(hitbox.X, dusty), hitbox.Width, hitbox.Height / 2, 191, player.velocity.X * 0.25f, player.velocity.Y * 0.25f, 160, default, 0.7f);
                }
                else
                {
                    Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, 191, 0f, 0f, 160, default, 0.7f);
                }
            }

            public override void UseItemHitbox(Item item, Player player, ref Rectangle hitbox, ref bool noHitbox)
            {
                //Changes the hitbox of the alt fire to fit the sprite
                if (player.altFunctionUse == 2)
                {
                    if (player.direction == 1)
                    {
                        hitbox.X = (int)player.position.X - 9;
                    }
                    else
                    {
                        hitbox.X = (int)player.position.X - 22;
                    }
                    hitbox.Y = (int)player.position.Y + 20;
                    hitbox.Width = 52;
                }
                //Why did i need to fix this hitbox i have no clue
                else
                {
                    if (player.direction == -1)
                    {
                        hitbox.X += 16;
                    }
                    hitbox.Width -= 15;
                }
            }
        }

        private class SeekingScorcherOld : OldSword<SeekingScorcher>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyDivineHatchetBoomerang>();
                item.useTime = 17;
                item.useAnimation = 17;
                item.shootSpeed = 14f; // was: item.shootSpeed = 12f;
                item.UseSound = SoundID.Item1; // was: None
                item.width = 60; // was: item.width = 86;
                item.height = 62; // was: item.height = 64;
            }
        }

        private class StellarContemptOld : OldSword<StellarContempt>
        {
            public static int BaseDamage = 300;
            public static float Speed = 18f;
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyStellarContemptHammer>();
                item.useTime = 13;
                item.useAnimation = 13;
            }
        }

        private class TerratomereOld : OldSword<Terratomere>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyTerratomereProjectile>();
                item.useTime = 21;
                item.useAnimation = 21;
                item.shootSpeed = 20f; // was: item.shootSpeed = 60f;
                item.noMelee = default; // was: item.noMelee = true;
                item.noUseGraphic = default; // was: item.noUseGraphic = true;
                item.UseSound = SoundID.Item1; // was: None
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                for (int index = 0; index < 4; ++index)
                {
                    float SpeedX = velocity.X + Main.rand.Next(-40, 41) * 0.05f;
                    float SpeedY = velocity.Y + Main.rand.Next(-40, 41) * 0.05f;
                    Projectile.NewProjectile(source, position.X, position.Y, SpeedX, SpeedY, type, (int)(damage * 0.5), knockback, player.whoAmI, 0f, 0f);
                }
    
                return false;
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                target.AddBuff(ModContent.BuffType<global::CalamityFandom.Content.Legacy.Buffs.StatDebuffs.GlacialState>(), 30);
    
                if (!target.canGhostHeal || player.moonLeech)
                    return;
    
                int healAmount = Main.rand.Next(3) + 2;
                player.statLife += healAmount;
                player.HealEffect(healAmount);
            }

            public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
            {
                target.AddBuff(ModContent.BuffType<global::CalamityFandom.Content.Legacy.Buffs.StatDebuffs.GlacialState>(), 30);
    
                if (player.moonLeech)
                    return;
    
                int healAmount = Main.rand.Next(3) + 2;
                player.statLife += healAmount;
                player.HealEffect(healAmount);
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (Main.rand.NextBool(3))
                    Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, 107);
            }
        }

        private class TheLastMourningOld : OldSword<TheLastMourning>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.None;
                item.useTime = 20;
                item.useAnimation = 20;
                item.scale = 1.5f; // was: None
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                int damage = player.GetWeaponDamage(item);
                target.AddBuff(BuffID.OnFire, 300);
                bool isDoGSegment = target.type == ModContent.NPCType<DevourerofGodsBody>();
                if (!isDoGSegment || Main.rand.NextBool(3))
                {
                    CalamityPlayer.HorsemansBladeOnHit(player, target.whoAmI, damage, hit.Knockback, 0, ModContent.ProjectileType<LegacyMourningSkull>());
                    CalamityPlayer.HorsemansBladeOnHit(player, target.whoAmI, damage, hit.Knockback, 1);
                }
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (Main.rand.NextBool(5))
                {
                    int dustType = 5;
                    switch (Main.rand.Next(3))
                    {
                        case 0:
                            dustType = 5;
                            break;
                        case 1:
                            dustType = 6;
                            break;
                        case 2:
                            dustType = 174;
                            break;
                        default:
                            break;
                    }
                    int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, dustType, (float)(player.direction * 2), 0f, 150, default, 1.3f);
                    Main.dust[dust].velocity *= 0.2f;
                }
            }
        }

        private class TrueCausticEdgeOld : OldSword<TrueCausticEdge>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyTrueCausticEdgeProjectile>();
                item.useTime = 28;
                item.useAnimation = 28;
                item.shootSpeed = 16f; // was: item.shootSpeed = 12f;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, (int)(damage * 0.75), knockback, player.whoAmI, 0f, 0f);
                return false;
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                target.AddBuff(BuffID.Poisoned, 150);
                target.AddBuff(BuffID.Venom, 150);
            }

            public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
            {
                target.AddBuff(BuffID.Poisoned, 150);
                target.AddBuff(BuffID.Venom, 150);
            }

            public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
            {
                if (Main.rand.NextBool(3))
                {
                    int dust = Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, 74);
                }
            }
        }

        private class UrchinMaceOld : OldSword<UrchinMace>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyUrchinMaceProjectile>();
                item.useTime = 19;
                item.useAnimation = 19;
            }

            public override bool CanUseItem(Item item, Player player)
            {
                return !Main.projectile.Any(n => n.active && n.owner == player.whoAmI && n.type == ModContent.ProjectileType<LegacyUrchinMaceProjectile>());
            }

            public override void HoldItem(Item item, Player player)
            {
                player.Calamity().mouseWorldListener = true;
            }
        }

        private class TriactisOld : OldSword<TriactisTruePaladinianMageHammerofMight>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyTriactisHammer>();
                item.useTime = 10;
                item.useAnimation = 10;
                item.knockBack = 50f; // was: item.knockBack = 14f;
                item.UseSound = SoundID.Item1; // was: a pitched swing
            }
        }

        // Removed from 2.0.1.005, back later as a held projectile: written from the page and the May 2022 class
        private class GrandDadOld : OldSword<GrandDad>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ProjectileID.None;
                item.useTime = 30;
                item.useAnimation = 30;
                item.useStyle = ItemUseStyleID.Swing;
                item.noMelee = false;
                item.noUseGraphic = false;
                item.channel = false;
                item.UseSound = SoundID.Item1;
                item.DamageType = DamageClass.Melee;
            }

            public override void UseStyle(Item item, Player player, Rectangle heldItemFrame) =>
                player.itemLocation += new Vector2(-12f * player.direction, 12f * player.gravDir).RotatedBy(player.itemRotation);

            public override void ModifyHitNPC(Item item, Player player, NPC target, ref NPC.HitModifiers modifiers)
            {
                if (target.type == ModContent.NPCType<Polterghast>() || target.type == ModContent.NPCType<Signus>())
                    modifiers.FinalDamage *= 0.75f;
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                if (!CalamityGlobalNPC.ShouldAffectNPC(target))
                    return;
                target.knockBackResist = 7f;
                target.defense = 0;
            }
        }
    }
}
