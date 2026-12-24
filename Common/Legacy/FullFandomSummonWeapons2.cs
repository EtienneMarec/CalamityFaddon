// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityFandom.Content.Legacy.Projectiles.Summon;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Weapons.Summon;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables;
using CalamityMod.Items.Placeables.Ores;
using CalamityMod.Projectiles.Summon;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    public class FullFandomSummonWeapons2
    {
        /// <summary>Minion slots that the other minions leave free: Saros Possession and Sirius take them all.</summary>
        private static int FreeSlots(Item item, Player player)
        {
            float taken = 0f;
            foreach (Projectile projectile in Main.ActiveProjectiles)
                if (projectile.owner == player.whoAmI && projectile.minion && projectile.type != item.shoot)
                    taken += projectile.minionSlots;
            return (int)(player.maxMinions - taken);
        }

        private class DreadmineStaffOld : OldGun<DreadmineStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyDreadmineTurret>();
                item.useTime = item.useAnimation = 25;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                //CalamityUtils.OnlyOneSentry(player, type);
                int p = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = item.damage;
                player.UpdateMaxTurrets();
                return false;
            }
        }

        private class IgneousExaltationOld : OldGun<IgneousExaltation>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyIgneousBlade>();
                item.buffType = ModContent.BuffType<LegacyIgneousBladeBuff>();
                item.useTime = item.useAnimation = 24;
            }

            /// <summary>The right click launches every blade that orbits the player.</summary>
            public override bool AltFunctionUse(Item item, Player player)
            {
                if (player.whoAmI != Main.myPlayer)
                    return false;
                foreach (Projectile projectile in Main.ActiveProjectiles)
                    if (projectile.owner == player.whoAmI && projectile.ModProjectile is LegacyIgneousBlade { Firing: false } blade)
                    {
                        projectile.velocity = projectile.SafeDirectionTo(Main.MouseWorld, Vector2.UnitY) * 22f;
                        projectile.rotation = MathHelper.PiOver2 + MathHelper.PiOver4 + projectile.velocity.ToRotation();
                        projectile.ai[0] = 180f;
                        blade.Firing = true;
                        projectile.tileCollide = true;
                        projectile.netUpdate = true;
                    }
                return false;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                float totalMinionSlots = 0f;
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    if (Main.projectile[i].active && Main.projectile[i].minion && Main.projectile[i].owner == player.whoAmI)
                    {
                        totalMinionSlots += Main.projectile[i].minionSlots;
                    }
                }
                if (player.altFunctionUse != 2 && totalMinionSlots < player.maxMinions)
                {
                    position = Main.MouseWorld;
                    int p = Projectile.NewProjectile(source, position, Vector2.Zero, type, damage, knockback, player.whoAmI);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = item.damage;
                    int swordCount = 0;
                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        if (Main.projectile[i].active && Main.projectile[i].type == type && Main.projectile[i].owner == player.whoAmI)
                        {
                            if ((Main.projectile[i].ModProjectile as LegacyIgneousBlade).Firing)
                                continue;
                            swordCount++;
                            for (int j = 0; j < 22; j++)
                            {
                                Dust dust = Dust.NewDustDirect(Main.projectile[i].position, Main.projectile[i].width, Main.projectile[i].height, 6);
                                dust.velocity = Vector2.UnitY * Main.rand.NextFloat(3f, 5.5f) * Main.rand.NextBool(2).ToDirectionInt();
                                dust.noGravity = true;
                            }
                        }
                    }
                    float angleVariance = MathHelper.TwoPi / swordCount;
                    float angle = 0f;
                    for (int i = 0; i < Main.maxProjectiles; i++)
                    {
                        if (Main.projectile[i].active && Main.projectile[i].type == type && Main.projectile[i].owner == player.whoAmI && Main.projectile[i].localAI[1] == 0f)
                        {
                            if ((Main.projectile[i].ModProjectile as LegacyIgneousBlade).Firing)
                                continue;
                            Main.projectile[i].ai[0] = angle;
                            angle += angleVariance;
                            for (int j = 0; j < 22; j++)
                            {
                                Dust dust = Dust.NewDustDirect(Main.projectile[i].position, Main.projectile[i].width, Main.projectile[i].height, 6);
                                dust.velocity = Vector2.UnitY * Main.rand.NextFloat(3f, 5.5f) * Main.rand.NextBool(2).ToDirectionInt();
                                dust.noGravity = true;
                            }
                        }
                    }
                }
                return false;
            }
        }

        private class PlantationStaffOld : OldGun<PlantationStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPlantSummon>();
                item.buffType = ModContent.BuffType<LegacyPlantSummonBuff>();
                item.useTime = item.useAnimation = 20;
                item.shootSpeed = 10f; // was: None
                item.width = 66; // was: item.width = 50;
                item.height = 70; // was: item.height = 50;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] <= 0 && player.maxMinions >= 3;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                if (player.altFunctionUse != 2)
                {
                    CalamityUtils.KillShootProjectileMany(player, new int[] { type, ModContent.ProjectileType<LegacyPlantTentacle>() });
    
                    float speed = item.shootSpeed;
                    player.itemTime = item.useTime;
                    Vector2 playerPos = player.RotatedRelativePoint(player.MountedCenter, true);
                    float directionX = (float)Main.mouseX + Main.screenPosition.X - playerPos.X;
                    float directionY = (float)Main.mouseY + Main.screenPosition.Y - playerPos.Y;
                    if (player.gravDir == -1f)
                    {
                        directionY = Main.screenPosition.Y + (float)Main.screenHeight - (float)Main.mouseY - playerPos.Y;
                    }
                    Vector2 spinningpoint = new Vector2(directionX, directionY);
                    float vectorDist = spinningpoint.Length();
                    if ((float.IsNaN(spinningpoint.X) && float.IsNaN(spinningpoint.Y)) || (spinningpoint.X == 0f && spinningpoint.Y == 0f))
                    {
                        spinningpoint.X = (float)player.direction;
                        spinningpoint.Y = 0f;
                        vectorDist = speed;
                    }
                    else
                    {
                        vectorDist = speed / vectorDist;
                    }
                    spinningpoint.X *= vectorDist;
                    spinningpoint.Y *= vectorDist;
                    playerPos.X = (float)Main.mouseX + Main.screenPosition.X;
                    playerPos.Y = (float)Main.mouseY + Main.screenPosition.Y;
                    spinningpoint = spinningpoint.RotatedBy(MathHelper.PiOver2, default);
                    int p = Projectile.NewProjectile(source, playerPos + spinningpoint, spinningpoint, type, damage, knockback, player.whoAmI, 0f, 0f);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = item.damage;
                }
                return false;
            }
        }

        private class SarosPossessionOld : OldGun<SarosPossession>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySarosAura>();
                item.buffType = ModContent.BuffType<LegacySarosAuraBuff>();
                item.useTime = item.useAnimation = 10;
                item.shootSpeed = 10f; // was: None
                item.channel = default; // was: item.channel = true;
                item.UseSound = SoundID.DD2_BetsyFlameBreath; // was: item.UseSound = null;
                item.width = 56; // was: item.width = 44;
                item.height = 56; // was: item.height = 48;
            }

            public override bool CanUseItem(Item item, Player player) => FreeSlots(item, player) >= 1;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                CalamityUtils.KillShootProjectiles(true, type, player);
                int p = Projectile.NewProjectile(source, position, Vector2.Zero, type, damage, knockback, player.whoAmI, FreeSlots(item, player));
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = item.damage;
                return false;
            }
        }

        private class SiriusOld : OldGun<Sirius>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySiriusMinion>();
                item.buffType = ModContent.BuffType<LegacySiriusMinionBuff>();
                item.useTime = item.useAnimation = 10;
                item.shootSpeed = 10f; // was: None
                item.autoReuse = default; // was: item.autoReuse = true;
                item.width = 62; // was: item.width = item.height = 62;
            }

            public override bool CanUseItem(Item item, Player player) => FreeSlots(item, player) >= 1;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                CalamityUtils.KillShootProjectiles(true, type, player);
                int p = Projectile.NewProjectile(source, position, Vector2.Zero, type, damage, knockback, player.whoAmI, FreeSlots(item, player), 30f);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = item.damage;
                return false;
            }
        }

        private class SquirrelSquireStaffOld : OldGun<SquirrelSquireStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySquirrelSquireMinion>();
                item.useTime = item.useAnimation = 35;
                item.shootSpeed = 10f; // was: item.shootSpeed = 1f;
                item.useStyle = ItemUseStyleID.Swing; // was: item.useStyle = ItemUseStyleID.Shoot;
                item.width = 52; // was: item.width = 46;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.altFunctionUse != 2)
                {
                    position = Main.MouseWorld;
                    velocity.X = 0;
                    velocity.Y = 0;
                    int p = Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI, 0f, 30f);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = item.damage;
    
                    player.UpdateMaxTurrets();
                    //projectile.ai[1] is attack cooldown.  Setting it here prevents immediate attacks
                }
                return false;
            }
        }

        private class SunSpiritStaffOld : OldGun<SunSpiritStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySolarPixie>();
                item.buffType = ModContent.BuffType<LegacySolarPixieBuff>();
                item.useTime = item.useAnimation = 35;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] <= 0;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                CalamityUtils.KillShootProjectiles(true, type, player);
                int p = Projectile.NewProjectile(source, position, Vector2.Zero, type, damage, knockback, player.whoAmI);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = item.damage;
                return false;
            }
        }

        private class VoidConcentrationStaffOld : OldGun<VoidConcentrationStaff>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyVoidConcentrationAura>();
                item.useTime = item.useAnimation = 15;
                item.shootSpeed = 10f; // was: None
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] == 0 && player.maxMinions >= 3;

            /// <summary>The right click turns the aura into a black hole.</summary>
            public override bool AltFunctionUse(Item item, Player player)
            {
                if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[ModContent.ProjectileType<LegacyVoidConcentrationBlackhole>()] == 0)
                    foreach (Projectile projectile in Main.ActiveProjectiles)
                        if (projectile.owner == player.whoAmI && projectile.ModProjectile is LegacyVoidConcentrationAura aura)
                        {
                            aura.HandleRightClick();
                            break;
                        }
                return false;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (player.altFunctionUse != 2)
                {
                    int p = Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = item.damage;
                    player.AddBuff(ModContent.BuffType<LegacyVoidConcentrationAuraBuff>(), 120);
                }
                return false;
            }
        }
    }
}
