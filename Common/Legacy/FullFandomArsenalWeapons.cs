// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityFandom.Content.Legacy.Projectiles.DraedonsArsenal;
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityMod;
using CalamityMod.Items.Weapons.DraedonsArsenal;
using CalamityMod.Items.Weapons.Typeless;
using CalamityMod.NPCs.Providence;
using CalamityMod.Projectiles.DraedonsArsenal;
using CalamityMod.Projectiles.Ranged;
using CalamityMod.Projectiles.Typeless;
using CalamityMod.Sounds;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Weapons of Draedon's Arsenal and classless weapons whose pages describe the 2022 behavior (Full Fandom only). Their charge is handled by
    /// <see cref="ArsenalCharge"/>.
    /// </summary>
    public class FullFandomArsenalWeapons
    {
        private class ClaretCannonOld : OldGun<ClaretCannon>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyClaretCannonProj>();
                item.useTime = 3;
                item.useAnimation = 9;
                item.shootSpeed = 24f;
                item.reuseDelay = 10;
                item.useAmmo = AmmoID.Bullet;
                item.DamageType = DamageClass.Ranged;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (type == ProjectileID.Bullet)
                    Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, ModContent.ProjectileType<LegacyClaretCannonProj>(), damage, knockback, player.whoAmI);
                else
                    Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, knockback, player.whoAmI);

                return false;
            }
        }

        private class EyeofMagnusOld : OldClassless<EyeofMagnus>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyMagnusBeam>();
                item.useTime = 20;
                item.useAnimation = 20;
                item.UseSound = CommonCalamitySounds.LaserCannonSound;
            }
        }

        private class LunicEyeOld : OldClassless<LunicEye>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyLunicBeam>();
                item.useTime = 15;
                item.useAnimation = 15;
                item.UseSound = CommonCalamitySounds.LaserCannonSound;
            }
        }

        /// <summary>Magnus eyes: every class adds its whole damage bonus, no critical hit nor modifier.</summary>
        private abstract class OldClassless<T> : OldGun<T> where T : ModItem
        {
            public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage) => damage += ClasslessBonus(player);

            public override void ModifyWeaponCrit(Item item, Player player, ref float crit) => crit = 0f;

            public override bool AllowPrefix(Item item, int pre) => false;

            public override bool CanReforge(Item item) => false;
        }

        /// <summary>
        /// Eye of Magnus.txt, "Notes": the bonuses of the 5 classes add up. Calamity's class already counts a fifth of each of them.
        /// </summary>
        public static float ClasslessBonus(Player player)
        {
            float sum = 0f;
            foreach (DamageClass type in new[] { DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon, ModContent.GetInstance<RogueDamageClass>() })
                sum += player.GetDamage(type).Additive - 1f;
            return 0.8f * sum;
        }

        private class PulsePistolOld : OldGun<PulsePistol>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPulsePistolShot>();
                item.useTime = item.useAnimation = 20;
                item.shootSpeed = 5.2f;
                item.UseSound = PulseRifle.FireSound;
                item.mana = 6;
                item.width = 62;
                item.height = 22;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyPulsePistolShot>(), damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }
        }

        private class PulseRifleOld : OldGun<PulseRifle>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPulseRifleShot>();
                item.useTime = 35;
                item.useAnimation = 35;
                item.width = 62;
                item.height = 22;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (velocity.Length() > 5f)
                {
                    velocity.Normalize();
                    velocity *= 5f;
                }

                float SpeedX = velocity.X + (float)Main.rand.Next(-1, 2) * 0.05f;
                float SpeedY = velocity.Y + (float)Main.rand.Next(-1, 2) * 0.05f;

                Projectile.NewProjectile(source, position, new Vector2(SpeedX, SpeedY), ModContent.ProjectileType<LegacyPulseRifleShot>(), damage, knockback, player.whoAmI, 0f, 0f);
                return false;
            }
        }

        private class SnakeEyesOld : OldGun<SnakeEyes>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacySnakeEyesSummon>();
                item.buffType = ModContent.BuffType<LegacySnakeEyesSummonBuff>();
                item.useTime = item.useAnimation = 14;
                item.shootSpeed = 10f;
            }

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                player.AddBuff(item.buffType, 2);
                int watcher = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
                if (Main.projectile.IndexInRange(watcher))
                    Main.projectile[watcher].originalDamage = item.damage;

                return false;
            }
        }

        private class PlasmaCasterOld : OldGun<PlasmaCaster>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPlasmaCasterShot>();
                item.useTime = 45;
                item.useAnimation = 45;
                item.mana = 24;
            }

            public override bool AltFunctionUse(Item item, Player player) => true;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                if (velocity.Length() > 5f)
                {
                    velocity.Normalize();
                    velocity *= 5f;
                }

                float SpeedX = velocity.X + Main.rand.Next(-3, 4) * 0.05f;
                float SpeedY = velocity.Y + Main.rand.Next(-3, 4) * 0.05f;
                float damageMult = 1f;
                float kbMult = 1f;
                if (player.altFunctionUse == 2)
                {
                    SpeedX = velocity.X + Main.rand.Next(-15, 16) * 0.05f;
                    SpeedY = velocity.Y + Main.rand.Next(-15, 16) * 0.05f;
                    damageMult = 0.3333f;
                    kbMult = 3f / 7f;
                }

                Projectile.NewProjectile(source, position, new Vector2(SpeedX, SpeedY), ModContent.ProjectileType<LegacyPlasmaCasterShot>(), (int)(damage * damageMult), knockback * kbMult, player.whoAmI, 0f, 0f);
                return false;
            }

            public override float UseSpeedMultiplier(Item item, Player player)
            {
                if (player.altFunctionUse == 2)
                    return 3f;
                return 1f;
            }
        }

        private class PhaseslayerOld : OldGun<Phaseslayer>
        {
            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyPhaseslayerProjectile>();
                item.useTime = item.useAnimation = 24;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] <= 0;

            protected override bool Fire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
            {
                Projectile blade = Projectile.NewProjectileDirect(source, position, Vector2.Zero, type, damage, knockback, player.whoAmI);
                blade.rotation = blade.AngleTo(Main.MouseWorld);
                blade.netUpdate = true;
                return false;
            }
        }

        /// <summary>Magic weapon again: planetary orbs that release crescent blades, no black hole nor shield.</summary>
        private class StratusSphereOld : OldGun<StratusSphere>
        {
            public const int MaxOrbs = 6;

            public override void SetDefaults(Item item)
            {
                item.shoot = ModContent.ProjectileType<LegacyStratusSphereProj>();
                item.shootSpeed = 7f;
                item.DamageType = DamageClass.Magic;
                item.useTime = item.useAnimation = 45;
                item.useLimitPerAnimation = null;
                item.mana = 30;
                item.UseSound = SoundID.Item20;
                item.useTurn = true;
                item.holdStyle = ItemHoldStyleID.HoldUp;
                item.width = 22;
                item.height = 24;
            }

            public override bool CanUseItem(Item item, Player player) => player.ownedProjectileCounts[item.shoot] < MaxOrbs;
        }

        /// <summary>Shortsword again: 1 damage, never a critical hit, and 2% of the life of its target.</summary>
        private class ColdheartIcicleOld : OldSword<ColdheartIcicle>
        {
            private delegate void HoldStyle(ColdheartIcicle self, Player player, Rectangle heldItemFrame);
            private delegate void HoldFrame(ColdheartIcicle self, Player player);

            public override void Load()
            {
                base.Load();
                Replace(nameof(ModItem.HoldStyle), (HoldStyle _, ColdheartIcicle _, Player _, Rectangle _) => { });
                Replace(nameof(ModItem.HoldItemFrame), (HoldFrame _, ColdheartIcicle _, Player _) => { });
            }

            public override void SetDefaults(Item item)
            {
                item.damage = 1;
                item.DamageType = DamageClass.Melee;
                item.width = item.height = 24;
                item.useTime = item.useAnimation = 27;
                item.autoReuse = true;
                item.holdStyle = ItemHoldStyleID.None;
                item.useStyle = ItemUseStyleID.Thrust;
                item.UseSound = SoundID.Item1;
                item.useTurn = true;
                item.knockBack = 3f;
            }

            public override void ModifyHitNPC(Item item, Player player, NPC target, ref NPC.HitModifiers modifiers)
            {
                modifiers.DisableCrit();
                modifiers.SetMaxDamage(1);
            }

            public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
            {
                // Worm heads only; neither target dummies nor what cannot take damage
                bool segment = target.realLife >= 0 && target.realLife != target.whoAmI;
                if (player.whoAmI != Main.myPlayer || segment || target.immortal || target.dontTakeDamage || !target.active || target.type == ModContent.NPCType<Providence>())
                    return;
                // Past defense and damage reduction: the strike is given its damage directly
                NPC.HitInfo drain = target.CalculateHitInfo(1, player.direction);
                drain.Damage = Math.Max(1, (int)(target.lifeMax * 0.02));
                drain.Knockback = 0f;
                drain.HideCombatText = true;
                target.StrikeNPC(drain);
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendStrikeNPC(target, drain);
            }

            public override void ModifyHitPvp(Item item, Player player, Player target, ref Player.HurtModifiers modifiers)
            {
                int drained = Math.Max(1, target.statLifeMax2 * 2 / 100);
                modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) => info.Damage = drained;
            }
        }
    }

    /// <summary>Numbers of the pages that the shared shooting test cannot see.</summary>
    public class ArsenalWeaponsCheck : ModSystem
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        private static void Check(Debug.SelfTest test)
        {
            Player saved = Main.player[Main.myPlayer];
            Vector2 start = new(Main.maxTilesX * 8f, 3200f);

            // Coldheart Icicle: 2% of the life of a target with a very high defense, 1 for Providence
            Item icicle = new(ModContent.ItemType<ColdheartIcicle>());
            Player player = Main.player[Main.myPlayer] = new Player { whoAmI = Main.myPlayer, active = true, Center = start };
            int[] lost = new int[2];
            for (int i = 0; i < 2; i++)
            {
                NPC target = new();
                target.SetDefaults(i == 0 ? NPCID.Zombie : ModContent.NPCType<Providence>());
                target.active = true;
                target.dontTakeDamage = false;
                target.life = target.lifeMax = 100000;
                target.defense = 5000;
                ItemLoader.OnHitNPC(icicle, player, target, default, 1);
                lost[i] = target.lifeMax - target.life;
            }
            NPC.HitModifiers modifiers = new NPC().GetIncomingStrikeModifiers(DamageClass.Melee, 1);
            ItemLoader.ModifyHitNPC(icicle, player, new NPC(), ref modifiers);
            int shown = modifiers.ToHitInfo(500f, true, 0f).Damage;
            test.Expect(lost[0] == 2000 && lost[1] == 0 && shown == 1 && icicle.useStyle == ItemUseStyleID.Thrust, $"Coldheart Icicle: 2% of the life ({lost[0]}), nothing on Providence ({lost[1]}), {shown} damage");

            // Classless weapons: +10% of melee and +30% of magic add up
            Item eye = new(ModContent.ItemType<LunicEye>());
            player.inventory[0] = eye;
            player.GetDamage(DamageClass.Melee) += 0.1f;
            player.GetDamage(DamageClass.Magic) += 0.3f;
            float bonus = player.GetTotalDamage(eye.DamageType).Additive + FullFandomArsenalWeapons.ClasslessBonus(player);
            test.Expect(Math.Abs(bonus - 1.4f) < 0.001f && player.GetWeaponCrit(eye) == 0 && !eye.Prefix(PrefixID.Demonic), $"Lunic Eye: the bonuses of the classes add up (x{bonus}), {player.GetWeaponCrit(eye)}% crit, no modifier");

            // Stratus Sphere: 5 sets of 6 blades
            foreach (Projectile projectile in Main.projectile)
                projectile.active = false;
            int blade = ModContent.ProjectileType<LegacyCrescent>();
            int orb = Projectile.NewProjectile(new EntitySource_WorldEvent(), start, new Vector2(7f, 0f), ModContent.ProjectileType<LegacyStratusSphereProj>(), 251, 2f, Main.myPlayer);
            int blades = 0, ticks = 0;
            for (; ticks < 900 && Main.projectile[orb].active; ticks++)
                for (int i = 0; i < Main.maxProjectiles; i++)
                    if (Main.projectile[i].active)
                    {
                        Main.projectile[i].Update(i);
                        if (Main.projectile[i].type == blade && Main.projectile[i].active && Main.projectile[i].ai[1] == 1f)
                            blades++;
                    }
            test.Expect(blades == 30 && ticks < 900, $"Stratus Sphere: {blades} blades, gone after {ticks} ticks");
            foreach (Projectile projectile in Main.projectile)
                projectile.active = false;
            Main.player[Main.myPlayer] = saved;
        }
    }

    /// <summary>The orb of the Stratus Sphere in the hand of its owner.</summary>
    public class StratusSphereOrbLayer : PlayerDrawLayer
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.ArmOverItem);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.shadow == 0f && !drawInfo.drawPlayer.dead && drawInfo.drawPlayer.HeldItem.ModItem is StratusSphere;

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            SpriteEffects effects = player.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (player.gravDir != 1f)
                effects |= SpriteEffects.FlipVertically;
            foreach (string name in new[] { "LegacyStratusSphereHold", "LegacyStratusSphereHoldGlow" })
            {
                Texture2D texture = ModContent.Request<Texture2D>("CalamityFandom/Content/Legacy/Projectiles/Magic/" + name).Value;
                int step = Math.Clamp((int)(Math.Sin(player.miscCounter / 20f * MathHelper.TwoPi) * 2f + 2f), 0, 3);
                Rectangle frame = texture.Frame(1, 4, 0, step);
                Vector2 offset = new(frame.Width / 2 * player.direction, 0f);
                drawInfo.DrawDataCache.Add(new DrawData(texture, (player.Center - Main.screenPosition + offset).Floor(), frame, Color.White, player.itemRotation, frame.Size() / 2f, player.HeldItem.scale, effects));
            }
        }
    }
}
