// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.Projectiles.Rogue;
using CalamityMod;
using CalamityMod.Particles;
using CalamityMod.Projectiles.Melee;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles
{
    /// <summary>
    /// Eradicator: disk that goes through blocks and fires nebula lasers (40% damage) at enemies in sight. Stealth strike: sticks to an enemy and
    /// fires lasers everywhere (12%), then moves on to another enemy if its target dies.
    /// </summary>
    public class LegacyEradicator : LegacyRogueBoomerang
    {
        public const int StealthLifetime = 240;
        private const int GrindTime = 90;

        public override string Texture => "CalamityFandom/Assets/Overrides/Generated/Items/DimensionTearingDisk";
        protected override int Lifetime => 350;
        protected override int ReboundTime => 40;
        protected override float ReturnSpeed => 13.65f;
        protected override float ReturnAcceleration => 0.25f;

        private bool Stealth => Projectile.Calamity().stealthStrike;
        /// <summary>0: free; n + 1: stuck to NPC n; -1: its target died, looks for another one.</summary>
        private ref float Stuck => ref Projectile.ai[1];
        private Vector2 offset;
        private float laserCharge;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 58;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.MaxUpdates = 2;
            Projectile.localNPCHitCooldown = 18;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.35f, 0f, 0.25f);
            if (Stuck > 0f)
            {
                NPC target = Main.npc[(int)Stuck - 1];
                if (target.active && !target.dontTakeDamage)
                {
                    Projectile.rotation += 0.16f * Projectile.direction;
                    Projectile.velocity = Vector2.Zero;
                    Projectile.Center = target.Center + offset;
                    Grind();
                    return;
                }
                Stuck = -1f;
            }
            if (Stuck < 0f)
            {
                Projectile.rotation += 0.16f * Projectile.direction;
                NPC next = Projectile.Center.ClosestNPCAt(600f);
                Vector2 wanted = next == null ? Vector2.Zero : Projectile.SafeDirectionTo(next.Center) * 14f;
                Projectile.velocity = (Projectile.velocity * 9f + wanted) / 10f;
                return;
            }
            base.AI();
            CalamityUtils.MagnetSphereHitscan(Projectile, 300f, 6f, Projectile.MaxUpdates * 8f, 2, ModContent.ProjectileType<NebulaShot>(), Stealth ? 0.12 : 0.4, true,
                ModContent.GetInstance<RogueDamageClass>());
        }

        private void Grind()
        {
            laserCharge += Main.rand.NextFloat(0.09f, 0.14f);
            if (laserCharge < 1f || Projectile.owner != Main.myPlayer)
                return;
            laserCharge -= 1f;
            Projectile laser = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(8f, 8f),
                ModContent.ProjectileType<NebulaShot>(), (int)(Projectile.damage * 0.12f), 0f, Projectile.owner);
            laser.DamageType = ModContent.GetInstance<RogueDamageClass>();
            laser.penetrate = -1;
            laser.usesLocalNPCImmunity = true;
            laser.localNPCHitCooldown = 120; // this projectile has many extra updates
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.Frostburn, 90);
            if (!Stealth || Stuck > 0f || !target.active)
                return;
            // A fixed time of grinding, even when it changes targets
            if (Stuck == 0f)
                Projectile.timeLeft = GrindTime;
            Stuck = target.whoAmI + 1;
            offset = (Projectile.Center - target.Center) * 0.5f;
            Projectile.netUpdate = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.Frostburn, 90);
        }
    }

    /// <summary>Frequency Manipulator: spun twice around the player, then thrown; four homing energies on each enemy or block hit.</summary>
    public class LegacyFrequencyManipulator : ModProjectile
    {
        public const int SpinTime = 30;

        public override string Texture => "CalamityFandom/Assets/Overrides/Generated/Items/PulseGrenade";

        private ref float Time => ref Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
            Projectile.penetrate = 4;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Time++;
            Player player = Main.player[Projectile.owner];
            if (Time <= SpinTime)
            {
                Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.TwoPi * 2f / SpinTime);
                Projectile.Center = player.MountedCenter + Projectile.velocity;
                player.heldProj = Projectile.whoAmI;
                player.itemTime = player.itemAnimation = Math.Max(player.itemAnimation, 2);
            }
            else if (Time == SpinTime + 1)
            {
                Projectile.tileCollide = true;
                Ring(player.MountedCenter, 1f, 5f, 2f);
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }

        private static void Ring(Vector2 center, float scale, float speed, float innerRatio)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 72; i++)
            {
                Vector2 velocity = (MathHelper.TwoPi * i / 36f).ToRotationVector2() * (i < 36 ? speed : speed * innerRatio);
                Dust dust = Dust.NewDustPerfect(center, i < 36 ? DustID.BoneTorch : DustID.ShadowbeamStaff, velocity);
                dust.scale = dust.fadeIn = scale;
                dust.noGravity = true;
            }
        }

        private void Burst()
        {
            bool stealth = Projectile.Calamity().stealthStrike;
            if (stealth)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                Ring(Projectile.Center, 1.6f, 7f, 2.6f);
            }
            if (Main.myPlayer != Projectile.owner)
                return;
            if (stealth)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyFrequencyBlast>(),
                    Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
            for (int i = 0; i < 4; i++)
            {
                Vector2 velocity = -Projectile.oldVelocity.RotatedBy(MathHelper.Lerp(-0.35f, 0.35f, i / 3f)) * 0.66f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + velocity * 1.8f, velocity, ModContent.ProjectileType<LegacyFrequencyEnergy>(),
                    Projectile.damage, Projectile.knockBack * 0.4f, Projectile.owner);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Burst();

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Burst();
            return true;
        }
    }

    /// <summary>Homing energy of the Frequency Manipulator.</summary>
    public class LegacyFrequencyEnergy : ModProjectile
    {
        private const int Lifetime = 360;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = Lifetime;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.ai[0]++;
            if (!Main.dedServ)
                for (int i = 0; i < 3; i++)
                {
                    float pulse = MathF.Sin(Projectile.ai[0] / 110f + MathHelper.TwoPi / 3f * i) * 6f;
                    Vector2 offset = (Projectile.velocity.ToRotation() + MathHelper.PiOver2 + MathHelper.TwoPi / 3f * i).ToRotationVector2() * pulse;
                    Dust.NewDustPerfect(Projectile.Center + offset, DustID.BoneTorch, Vector2.Zero).noGravity = true;
                }

            NPC target = Projectile.Center.ClosestNPCAt(920f);
            if (target == null)
                return;
            float speed = Projectile.velocity.Length();
            float inertia = MathHelper.Lerp(15f, 4f, Utils.GetLerpValue(Lifetime, Lifetime - 60f, Projectile.timeLeft, true));
            Projectile.velocity = ((Projectile.velocity * inertia + Projectile.SafeDirectionTo(target.Center, -Vector2.UnitY) * speed) / (inertia + 1f)).SafeNormalize(Vector2.UnitX) * speed;
        }
    }

    /// <summary>Explosion of a stealth strike of the Frequency Manipulator.</summary>
    public class LegacyFrequencyBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 160;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
    }

    /// <summary>Gauss Rifle: stream of blue particles that explodes on the first enemy or block.</summary>
    public class LegacyGaussBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            float time = ++Projectile.ai[0];
            Projectile.tileCollide = time > 3f;
            if (Main.dedServ)
                return;
            for (int i = 0; i < 20; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.PortalBoltTrail, (i / 20f * MathHelper.TwoPi).ToRotationVector2().RotatedByRandom(0.25f) * Main.rand.NextFloat(6f, 8f));
                dust.noGravity = true;
                dust.scale = 1.6f;
                dust.color = Color.DeepSkyBlue;
            }
            for (int i = 0; i < 4; i++)
            {
                float angle = Projectile.velocity.ToRotation() + i / 4f * MathHelper.TwoPi + time / 24f;
                Dust dust = Dust.NewDustPerfect(Projectile.Center + angle.ToRotationVector2() * (MathF.Sin(time / 7.5f) * 40f + 10f), DustID.Electric, Vector2.Zero);
                dust.noGravity = true;
                dust.scale = 1.5f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Main.myPlayer == Projectile.owner)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyGaussExplosion>(),
                    Projectile.damage, Projectile.knockBack, Projectile.owner);
        }
    }

    /// <summary>Explosion of the Gauss Rifle, 500 wide.</summary>
    public class LegacyGaussExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 500;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 20;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
        }

        public override void AI()
        {
            Projectile.ai[0]++;
            if (Main.dedServ)
                return;
            for (int i = 0; i < 30; i++)
            {
                float angle = i / 30f * MathHelper.TwoPi + Projectile.ai[0] / 60f * MathHelper.ToRadians(720f);
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.AncientLight, angle.ToRotationVector2().RotatedByRandom(0.4f) * Main.rand.NextFloat(20f, 50f));
                dust.scale = Main.rand.NextFloat(1.2f, 1.6f);
                dust.color = Color.SkyBlue;
                dust.noGravity = true;
            }
        }
    }

    /// <summary>Heavy Laser Rifle: very fast orange beam with a small explosion where it ends.</summary>
    public class LegacyHeavyLaser : ModProjectile
    {
        private const int BeamStart = 12;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 100;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.2f, 0.1f, 0f);
            if (++Projectile.localAI[0] == BeamStart)
                Burst(20);
            else if (Projectile.localAI[0] > BeamStart)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.Flare, Projectile.velocity, 160, Projectile.ai[0] == 0f ? default : new Color(255, 255, 0), 2f);
                dust.noGravity = true;
            }
        }

        private void Burst(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.Flare, Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedByRandom(0.1f) * Main.rand.NextFloat(3f, 9f), 150, default, 2.2f);
                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(60);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            Burst(30);
            for (int i = 0; i < 50; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Flare, Main.rand.NextVector2CircularEdge(4f, 4f) * Main.rand.NextFloat(0.8f, 1.3f), 100, default, 2f).noGravity = true;
        }
    }

    /// <summary>Matter Modulator: pierces everything for a third of the damage, until it bounces off a block towards an enemy; full damage then.</summary>
    public class LegacyUnstableMatter : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private bool Bounced => Projectile.ai[0] == 1f;
        private ref float Time => ref Projectile.ai[1];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 480;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Color.Lime.ToVector3() * 0.5f);
            if (++Time < 10f || Main.dedServ)
                return;
            // The faster the matter, the slower its dust: a streak rather than a cloud
            float ratio = Utils.GetLerpValue(6f, 14f, Projectile.velocity.Length(), true);
            float speed = MathHelper.Lerp(6f, 1.8f, ratio * ratio * ratio);
            if (!Bounced)
                speed += MathHelper.Lerp(-6f, 4f, Utils.GetLerpValue(10f, 150f, Time, true));
            for (int i = 0; i < (Bounced ? 5 : 12); i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.TerraBlade, Main.rand.NextVector2CircularEdge(speed, speed) - Projectile.velocity);
                dust.fadeIn = MathHelper.Lerp(0f, 0.8f, ratio);
                dust.scale = 0.9f;
                dust.noGravity = true;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!Bounced)
                modifiers.SourceDamage *= 0.33f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Bounced)
                return true;
            Projectile.ai[0] = 1f;
            Projectile.penetrate = 1;
            NPC target = Projectile.Center.ClosestNPCAt(700f, false);
            if (target != null)
                Projectile.velocity = Projectile.SafeDirectionTo(target.Center);
            else
            {
                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y;
            }
            Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitY) * 14f;
            Projectile.netUpdate = true;
            return false;
        }
    }

    /// <summary>Taser: hook that holds on to the first enemy for a second, electrocutes it and comes back.</summary>
    public class LegacyTaserHook : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/DraedonsArsenal/ShortCircuitHook";

        /// <summary>0: fired; 1: attached; 2: coming back.</summary>
        private ref float State => ref Projectile.ai[0];
        private ref float Time => ref Projectile.ai[1];
        private ref float Target => ref Projectile.ai[2];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.ownerHitCheck = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        public override void AI()
        {
            Time++;
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }
            if (State == 0f && (Projectile.Distance(player.Center) > 600f || Time >= 90f))
                ChangeState(2f);
            else if (State == 1f)
            {
                NPC target = Main.npc[(int)Target];
                if (!target.active || Time >= 60f)
                    ChangeState(2f);
                else
                    Projectile.Center = target.Center;
            }
            else if (State == 2f)
            {
                if (Projectile.Hitbox.Intersects(player.Hitbox))
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.velocity = Projectile.SafeDirectionTo(player.Center) * 25f;
            }
            Projectile.timeLeft = Math.Max(Projectile.timeLeft, 2);
            Projectile.rotation = Projectile.AngleFrom(player.Center);
            player.ChangeDir((Projectile.Center.X > player.Center.X).ToDirectionInt());
            player.itemRotation = CalamityUtils.WrapAngle90Degrees(Projectile.rotation);
            player.itemTime = player.itemAnimation = 4;
        }

        private void ChangeState(float state)
        {
            if (State == state)
                return;
            State = state;
            Projectile.tileCollide = false;
            Projectile.netUpdate = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Electrified, 120);
            if (State != 0f)
                return;
            for (int i = 0; i < 50; i++)
            {
                Vector2 direction = (MathHelper.TwoPi / 50f * i).ToRotationVector2();
                Dust.NewDustPerfect(target.Center + direction * 10f, DustID.Electric, Main.rand.NextBool(6) ? direction * 4.5f : Vector2.Zero).noGravity = true;
            }
            Target = target.whoAmI;
            Time = 0f;
            ChangeState(1f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            ChangeState(2f);
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Utils.DrawLine(Main.spriteBatch, Main.player[Projectile.owner].MountedCenter, Projectile.Center, Color.Cyan, Color.White, 4f);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, texture.Size() * 0.5f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Purple soul of the Death's Ascension: comes back to the player and heals them for 2 to 5 life.</summary>
    public class LegacyHealingSoul : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/PhantasmalSoul";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 36;
            Projectile.alpha = 100;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 300;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 100);

        public override void AI()
        {
            if (++Projectile.frameCounter > 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
            Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.7f);
            Player player = Main.player[Projectile.owner];
            if (Projectile.timeLeft < 255)
                Projectile.velocity = (Projectile.velocity * 14f + Projectile.SafeDirectionTo(player.Center) * 15f) / 15f;
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            if (Projectile.timeLeft >= 255 || !Projectile.Hitbox.Intersects(player.Hitbox))
                return;
            if (Projectile.owner == Main.myPlayer && !player.dead && !player.moonLeech)
                player.Heal(Main.rand.Next(2, 6));
            Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>Rip left by a slash of the Death's Ascension: the Exoblade's slash, purple and without its debuff.</summary>
    public class LegacyDeathRip : ExobeamSlash, ILocalizedModType
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/ExobeamSlash";
        public new string LocalizationCategory => "Projectiles";
        protected virtual Color Tint => Main.rand.NextBool() ? Color.MediumPurple : Color.DarkViolet;

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Opacity = Projectile.timeLeft / 35f;
            if (Projectile.timeLeft == 34 && !Main.dedServ)
                GeneralParticleHandler.SpawnParticle(new GlowSparkParticle(Projectile.Center, Projectile.velocity, false, 12, Main.rand.NextFloat(0.05f, 0.09f),
                    Tint * 0.8f, new Vector2(2f, 0.5f), true));
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) { }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) { }
    }
}
