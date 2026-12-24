// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Common.Legacy;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.LuxorsGift
{
    /// <summary>Luxor's Gift as it was in 2022: projectiles that fade in and out, with a ring of dust when they appear.</summary>
    public abstract class LuxorShot : ModProjectile
    {
        /// <summary>Dust of the ring; -1 for none.</summary>
        protected abstract int RingDust { get; }
        private bool fadingIn = true;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Projectile.alpha = Math.Clamp(Projectile.alpha + (fadingIn ? -15 : 15), 0, 255);
            Projectile.scale += fadingIn ? 0.01f : -0.01f;
            if (Projectile.alpha is 0 or 255)
                fadingIn = !fadingIn;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.localAI[1] == 3f && RingDust >= 0)
                Ring();
        }

        protected void Ring()
        {
            for (int i = 0; i < 12; i++)
            {
                Vector2 offset = (-Vector2.UnitY.RotatedBy(i * MathHelper.Pi / 6f) * new Vector2(8f, 16f) - Vector2.UnitX * Projectile.width / 2f)
                    .RotatedBy(Projectile.velocity.ToRotation());
                Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, RingDust, null, 160, default, 1.1f);
                dust.noGravity = true;
                dust.velocity = (Projectile.Center - Projectile.velocity * 3f - dust.position).SafeNormalize(Vector2.Zero) * 1.25f;
            }
        }

        protected void Bounce(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            if (Projectile.timeLeft >= 85)
                return new Color(255, 255, 255, 100);
            byte light = (byte)(Projectile.timeLeft * 3);
            return new Color(light, light, light, (byte)(100f * light / 255f));
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }
    }

    /// <summary>Melee: "ricochet off blocks and dissipate after 5 seconds".</summary>
    public class RedOrb : LuxorShot
    {
        protected override int RingDust => DustID.LifeDrain;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 20;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 300;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            Ring();
            Bounce(oldVelocity);
            return false;
        }
    }

    /// <summary>Ranged: "hit twice", the second time with the explosion.</summary>
    public class BlueLightningBolt : LuxorShot
    {
        protected override int RingDust => DustID.IceTorch;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 14;
            Projectile.usesLocalNPCImmunity = false;
            Projectile.timeLeft = 180;
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(16);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item92, Projectile.Center);
            for (int i = 0; i < 15; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.Center, 0, 0, DustID.IceTorch, 0f, 0f, 100, default, 2f);
                dust.velocity *= 2f;
                dust.noGravity = true;
            }
        }
    }

    /// <summary>Magic: "pierce once and slow down dramatically".</summary>
    public class OrangePendant : LuxorShot
    {
        protected override int RingDust => DustID.CopperCoin;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 2;
            Projectile.timeLeft = 240;
        }

        public override Color? GetAlpha(Color lightColor) => null;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.velocity *= 0.25f;
    }

    /// <summary>Spy: "affected by gravity which bounce".</summary>
    public class PurpleScorpion : LuxorShot
    {
        protected override int RingDust => DustID.ShadowbeamStaff;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 4;
            Projectile.timeLeft = 300;
            Projectile.aiStyle = ProjAIStyleID.ThrownProjectile;
            AIType = ProjectileID.ThrowingKnife;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (--Projectile.penetrate <= 0)
                return true;
            Bounce(oldVelocity);
            return false;
        }
    }

    /// <summary>Summoner: "a green hieroglyph summon which dashes into enemies"; no slot and no buff, one at a time.</summary>
    /// Wiki: Green Sign (minion).txt
    public class GreenSign : LuxorShot
    {
        private const float Reach = 700f, Leash = 1000f, Teleport = 2200f, DashReach = 200f, DashSpeed = 9f;
        private const int DashTime = 40;

        protected override int RingDust => -1;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 14;
            Projectile.netImportant = true;
            Projectile.ignoreWater = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead || !player.GetModPlayer<ReworkedCoveringPlayer>().Luxor)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 600;
            base.AI();
            Move(player);
        }

        /// <summary>Follows its owner, and dashes at a nearby enemy every 40 frames.</summary>
        private void Move(Player player)
        {
            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0]--;
                return;
            }
            NPC target = player.HasMinionAttackTargetNPC ? Main.npc[player.MinionAttackTargetNPC] : null;
            if (target is null || !target.WithinRange(player.Center, Leash))
                target = player.WithinRange(Projectile.Center, Leash) ? Projectile.Center.ClosestNPCAt(Reach) : null;
            Vector2 goal = target?.Center ?? player.Center - Vector2.UnitY * 60f;
            float distance = Projectile.Distance(goal);
            if (target is not null && distance < DashReach)
            {
                Projectile.velocity = Projectile.SafeDirectionTo(goal, -Vector2.UnitY) * DashSpeed;
                Projectile.ai[0] = DashTime;
                Projectile.netUpdate = true;
            }
            else if (target is null && distance > Teleport)
                Projectile.Center = player.Center;
            else if (distance > 20f)
                Projectile.velocity = (Projectile.velocity * 20f + Projectile.SafeDirectionTo(goal) * (target is null ? Math.Max(DashSpeed, player.velocity.Length() + 2f) : DashSpeed)) / 21f;
        }
    }
}
