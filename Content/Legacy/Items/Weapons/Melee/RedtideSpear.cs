// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Common.Elements;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static CalamityMod.CalamityUtils;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Redtide Spear.txt — lance pré-Hardmode retirée de Calamity après 2.0.1.005 : estoc normal ; en courant dans la
    /// direction visée, le joueur tient la lance devant lui (recul +35 %) ; en relâchant, coup vers le haut qui projette les
    /// ennemis, jusqu'à 50 dégâts de plus à leur chute ; Poisoned 3 s. Valeurs du wiki (33 dégâts, vente 40 argent).
    /// [choix] Recette de 2.0.1.005 (4 Sea Remains, enclume) : le registre du wiki n'en a pas.
    /// </summary>
    public class RedtideSpear : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.Spears[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = Item.height = 56;
            Item.damage = 33;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;
            Item.useTurn = true;
            Item.noUseGraphic = true;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.channel = true;
            Item.knockBack = 5f;
            Item.UseSound = null;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(silver: 40);
            Item.rare = ItemRarityID.Green;
            Item.shoot = ModContent.ProjectileType<RedtideSpearProjectile>();
            Item.shootSpeed = 4f;
        }

        public override void HoldItem(Player player) => player.Calamity().mouseWorldListener = true;

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;

        public override void AddRecipes() => CreateRecipe().AddIngredient<SeaRemains>(4).AddTile(TileID.Anvils).Register();
    }

    /// <summary>Pendant la course avec la Redtide Spear, le joueur n'est plus repoussé.</summary>
    public class RedtideChargePlayer : ModPlayer
    {
        public bool ChargingKnockbackResist;

        public override void PostUpdateMiscEffects()
        {
            if (ChargingKnockbackResist)
            {
                Player.noKnockback = true;
                ChargingKnockbackResist = false;
            }
        }
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    using global::CalamityFandom.Content.Legacy.Items.Weapons.Melee;

    /// <summary>Lance de la Redtide Spear : estoc, course (lance basse) puis coup vers le haut.</summary>
    public class RedtideSpearProjectile : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public static int Lifetime = 28;
        public int Timer => Lifetime - Projectile.timeLeft;

        private SlotId chargeWindSoundSlot;

        public int ChargeDirection => Math.Sign(Projectile.velocity.X);

        // Estoc
        public float ThrustProgress => Timer / (float)Lifetime;
        public float BaseRotation => Projectile.velocity.ToRotation();
        public float ThrustRotation => BaseRotation + Owner.direction * RotationShift;

        public CurveSegment thrust = new(EasingType.PolyIn, 0f, 0.15f, 0.85f, 3);
        public CurveSegment hold = new(EasingType.SineBump, 0.3f, 1f, 0.2f);
        public CurveSegment retract = new(EasingType.PolyOut, 0.7f, 1f, -1f, 2);
        public CurveSegment correct = new(EasingType.PolyIn, 0.85f, 0f, 0.17f);
        internal float Displacement => PiecewiseAnimation(ThrustProgress, new[] { thrust, hold, retract, correct });

        internal const float StartRotation = MathHelper.PiOver4 * 0.1f;
        internal const float DownwardsRotation = MathHelper.PiOver4 * 0.15f;
        internal const float UpwardsRotation = MathHelper.PiOver4 * -0.44f;
        internal const float LoweredTime = 0.25f;

        public CurveSegment downwards = new(EasingType.SineOut, 0f, StartRotation, DownwardsRotation, 2);
        public CurveSegment raiseback = new(EasingType.SineIn, LoweredTime, StartRotation + DownwardsRotation, UpwardsRotation);
        public CurveSegment stayUp = new(EasingType.Linear, 0.8f, StartRotation + DownwardsRotation + UpwardsRotation, 0f);
        internal float RotationShift => PiecewiseAnimation(ThrustProgress, new[] { downwards, raiseback, stayUp });
        public int InitializationTime => (int)(LoweredTime * Lifetime);

        // Course
        public static int MaxRunTime = 300;
        public bool CanRunAttack => Owner.velocity.Y >= -0.8f && Owner.velocity.Y <= 7f && Math.Abs(Owner.velocity.X) >= Owner.maxRunSpeed * 0.7f
            && Math.Sign(Owner.velocity.X) == ChargeDirection && Owner.channel && !RunBroken;
        public bool CanStartRunAttack => CanRunAttack && Math.Abs(Owner.Calamity().mouseWorld.Y - Owner.MountedCenter.Y) <= 300;
        public ref float RunTimer => ref Projectile.ai[0];
        public bool FullyRunning => RunTimer > InitializationTime;

        public bool RunBroken
        {
            get => Projectile.ai[1] > 0f;
            set => Projectile.ai[1] = value ? 1f : 0f;
        }

        public static int UpThrustLifetime = 20;
        public int UpThrustTimer => UpThrustLifetime - Projectile.timeLeft;
        public float UpThrustProgress => UpThrustTimer / (float)UpThrustLifetime;

        public float IdealSpearRotationForRun
        {
            get
            {
                float rotation = MathHelper.PiOver4 * 0.12f;
                return ChargeDirection > 0 ? rotation : MathHelper.Pi - rotation - MathHelper.TwoPi;
            }
        }

        public float ProjectileRotationButWrappedForTransition =>
            ChargeDirection < 0 && Projectile.rotation > 0 ? Projectile.rotation - MathHelper.TwoPi : Projectile.rotation;

        public CurveSegment TransitionSegment => new(EasingType.PolyInOut, 0f, ProjectileRotationButWrappedForTransition,
            IdealSpearRotationForRun - ProjectileRotationButWrappedForTransition, 2);
        internal float RunAttackRotation => PiecewiseAnimation(Math.Clamp(RunTimer / 30f, 0f, 1f), new[] { TransitionSegment });

        public CurveSegment AnticipationDown => new(EasingType.SineIn, 0f, IdealSpearRotationForRun, ChargeDirection * MathHelper.PiOver4 * 0.1f, 2);
        public CurveSegment Upthrust => new(EasingType.SineOut, 0.4f, IdealSpearRotationForRun + ChargeDirection * MathHelper.PiOver4 * 0.1f,
            ChargeDirection * MathHelper.PiOver2 * -0.75f);
        public CurveSegment Holdup => new(EasingType.Linear, 0.8f, IdealSpearRotationForRun + ChargeDirection * MathHelper.PiOver2 * -0.7f, -0.14f);
        internal float UpThrustRotation => PiecewiseAnimation(UpThrustProgress, new[] { AnticipationDown, Upthrust, Holdup });

        public CurveSegment goback = new(EasingType.SineOut, 0f, 0.68f, -0.2f);
        public CurveSegment goforwardfast = new(EasingType.PolyIn, 0.33f, 0.58f, 0.7f, 3);
        public CurveSegment gobounce = new(EasingType.Linear, 0.6f, 1.28f, 0f);
        public CurveSegment gobackagain = new(EasingType.SineOut, 0.86f, 1.28f, -0.2f);
        internal float UpThrustDisplacement => PiecewiseAnimation(UpThrustProgress, new[] { goback, goforwardfast, gobounce, gobackagain });

        public enum AttackState { ForwardThrust, RunAttack, UpwardsThrust }

        public AttackState CurrentAttackState => RunBroken && !FullyRunning ? AttackState.ForwardThrust
            : RunBroken || RunTimer > MaxRunTime ? AttackState.UpwardsThrust : AttackState.RunAttack;

        public float AppropriateRotation => !FullyRunning ? ThrustRotation
            : CurrentAttackState == AttackState.RunAttack ? RunAttackRotation
            : CurrentAttackState == AttackState.UpwardsThrust ? UpThrustRotation : ThrustRotation;

        public float AppropriateDisplacement => !FullyRunning ? Displacement
            : CurrentAttackState == AttackState.RunAttack ? MathHelper.Lerp(0.93f, 0.68f, Math.Clamp(RunTimer / 30f, 0f, 1f))
            : CurrentAttackState == AttackState.UpwardsThrust ? UpThrustDisplacement : Displacement;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 56;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = Lifetime;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.ownerHitCheck = true;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float collisionPoint = 0f;
            float bladeLength = 85 * Projectile.scale;
            float bladeWidth = 20 * Projectile.scale;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + AppropriateRotation.ToRotationVector2() * bladeLength * -0.5f,
                Projectile.Center + ThrustRotation.ToRotationVector2() * bladeLength * 0.5f, bladeWidth, ref collisionPoint);
        }

        public override void AI()
        {
            if (Projectile.timeLeft == Lifetime && RunTimer == 0 && !CanStartRunAttack)
                RunBroken = true;

            if (CurrentAttackState == AttackState.RunAttack)
            {
                Owner.GetModPlayer<RedtideChargePlayer>().ChargingKnockbackResist = true;
                if (FullyRunning)
                    Projectile.timeLeft++;
                else
                    Projectile.rotation = AppropriateRotation;

                if (!CanRunAttack)
                {
                    RunBroken = true;
                    if (FullyRunning)
                        Projectile.timeLeft = UpThrustLifetime;
                }

                if (!SoundEngine.TryGetActiveSound(chargeWindSoundSlot, out var sound) || !sound.IsPlaying)
                    chargeWindSoundSlot = SoundEngine.PlaySound(SoundID.DD2_BookStaffTwisterLoop with { IsLooped = true, Volume = SoundID.DD2_BookStaffTwisterLoop.Volume * 0.7f }, Projectile.Center);
                else
                {
                    sound.Volume = MathHelper.Lerp(0f, SoundID.DD2_BookStaffTwisterLoop.Volume * 0.7f, Math.Clamp(RunTimer / 120f, 0f, 1f));
                    sound.Position = Projectile.Center;
                }

                RunTimer++;
                if (Main.rand.NextBool())
                {
                    Vector2 dustVelocity = (AppropriateRotation + MathHelper.Pi).ToRotationVector2().RotatedByRandom(MathHelper.PiOver4) * Main.rand.NextFloat(0.5f, 5f);
                    Dust.NewDustPerfect(Projectile.Center + AppropriateRotation.ToRotationVector2() * 40f, 16, dustVelocity, Main.rand.Next(80), default, Main.rand.NextFloat(1f, 1.4f));
                }
            }
            else if (CurrentAttackState == AttackState.ForwardThrust)
            {
                if (ThrustProgress == 0.5f)
                    SoundEngine.PlaySound(SoundID.DD2_JavelinThrowersAttack, Projectile.Center);
            }
            else if (CurrentAttackState == AttackState.UpwardsThrust)
            {
                if (SoundEngine.TryGetActiveSound(chargeWindSoundSlot, out var sound))
                {
                    sound.Volume *= 0.7f;
                    sound.Position = Projectile.Center;
                    if (sound.Volume < 0.2f)
                        sound.Stop();
                }
                if (ThrustProgress == 0.5f)
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, Projectile.Center);
            }

            UpdateOwnerVars();
            Vector2 offset = AppropriateRotation.ToRotationVector2() * (AppropriateDisplacement * 40f + 5f);
            if (CurrentAttackState == AttackState.RunAttack)
                offset -= Vector2.UnitY * 2f * MathHelper.Clamp(0.5f + 0.8f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 20f), 0f, 1f);
            Projectile.Center = Owner.MountedCenter + offset;
        }

        public void UpdateOwnerVars()
        {
            Owner.direction = Math.Sign(BaseRotation.ToRotationVector2().X);
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, AppropriateRotation - MathHelper.PiOver2);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = Owner.itemAnimation = CurrentAttackState == AttackState.UpwardsThrust ? 20 : 2;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (CurrentAttackState == AttackState.RunAttack)
                modifiers.Knockback *= 1.35f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Coup vers le haut : l'ennemi s'envole et prend jusqu'à 50 dégâts en retombant (page ; avant : FallingNPC de
            // Calamity, retiré depuis : dégâts d'atterrissage de l'élément Wind, x1 à x2 selon la chute)
            if (CurrentAttackState == AttackState.UpwardsThrust)
            {
                target.velocity.Y -= 12 * (float)Math.Sqrt(target.knockBackResist);
                ElementGlobalNPC.LaunchForLanding(target, 25);
            }
            target.AddBuff(BuffID.Poisoned, 180);
            if (CurrentAttackState == AttackState.RunAttack)
                Owner.GiveUniversalIFrames(5);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, AppropriateRotation + MathHelper.PiOver2 * 1.5f - MathHelper.ToRadians(12),
                texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
