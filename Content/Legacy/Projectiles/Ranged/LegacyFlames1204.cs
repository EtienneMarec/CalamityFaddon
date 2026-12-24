// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Ranged
{
    // 2.0.1.005 flames of the flamethrowers Calamity has remade since (Full Fandom, Common/Legacy/FullFandomRefontes.cs).
    // All of them reuse the dust trail of Terraria's flamethrower; only the settings change.

    /// <summary>Base: invisible flame that leaves a dust trail (shared code of the 2.0.1.005 flames).</summary>
    public abstract class LegacyFlame : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        /// <summary>Trail dust.</summary>
        protected abstract int DustType { get; }
        /// <summary>Dust per frame (once the trail has started).</summary>
        protected virtual int DustCount => 3;
        /// <summary>Only every other frame.</summary>
        protected virtual bool HalfTheTime => true;
        /// <summary>Frames before the trail (it grows over the next three).</summary>
        protected virtual int Delay => 7;
        protected virtual float DustScale => 1f;
        protected virtual Vector3 Light => Vector3.Zero;
        /// <summary>Flame that grows up to x1.5 (Essence Fire).</summary>
        protected virtual bool Grows => false;
        /// <summary>Sizes of the gravity-free dust (one in three) and of the rest.</summary>
        protected virtual float BigMult => 1.75f;
        protected virtual float SmallMult => 0.5f;

        protected void Defaults(int size, int timeLeft, int penetrate = -1, int extraUpdates = 3)
        {
            Projectile.width = Projectile.height = size;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = penetrate;
            Projectile.extraUpdates = extraUpdates;
            Projectile.timeLeft = timeLeft;
        }

        public override void AI()
        {
            if (Grows && Projectile.scale <= 1.5f)
                Projectile.scale *= 1.01f;
            if (Light != Vector3.Zero)
                Lighting.AddLight(Projectile.Center, Light);
            if (Projectile.ai[0] > Delay)
            {
                float scale = (Projectile.ai[0] - Delay) switch { 1f => 0.25f, 2f => 0.5f, 3f => 0.75f, _ => 1f };
                Projectile.ai[0] += 1f;
                if (!HalfTheTime || Main.rand.NextBool(2))
                    for (int i = 0; i < DustCount; i++)
                        TrailDust(scale);
            }
            else
                Projectile.ai[0] += 1f;
            Projectile.rotation += 0.3f * Projectile.direction;
        }

        protected virtual void TrailDust(float scale)
        {
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default, DustScale);
            if (Main.rand.NextBool(3))
            {
                dust.noGravity = true;
                dust.scale *= BigMult;
                dust.velocity *= 2f;
            }
            else
                dust.scale *= SmallMult;
            dust.velocity *= 1.2f;
            dust.scale *= scale;
            dust.velocity += Projectile.velocity;
            if (!dust.noGravity)
                dust.velocity *= 0.5f;
        }
    }

    /// <summary>Shadethrower (ShadeFire): purple shadow flame, pierces everything, short range, no debuff.</summary>
    public class LegacyShadeFire : LegacyFlame
    {
        protected override int DustType => 14;
        protected override Vector3 Light => new(0.25f, 0f, 0.35f);

        public override void SetDefaults() => Defaults(6, 80);
    }

    /// <summary>Cleansing Blaze (EssenceFire): growing cosmilite flame, God Slayer Inferno 4 s, hits very fast.</summary>
    public class LegacyEssenceFire : LegacyFlame
    {
        protected override int DustType => (int)CalamityDusts.PurpleCosmilite;
        protected override int DustCount => 1;
        protected override int Delay => 5;
        protected override bool Grows => true;
        protected override Vector3 Light => new(0.35f, 0f, 0.45f);

        public override void SetDefaults() => Defaults(6, 65);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 240);
            target.immune[Projectile.owner] = 1;
        }
    }

    /// <summary>
    /// Spark Spreader (SparkSpreaderFire): orange flame, pierces three enemies, On Fire! 1 to 3 s, goes out in water.
    /// </summary>
    public class LegacySparkSpreaderFire : LegacyFlame
    {
        protected override int DustType => 6;
        protected override int DustCount => 2;
        protected override bool HalfTheTime => false;
        protected override float DustScale => 0.75f;
        protected override Vector3 Light => new(0.05f, 0.45f, 0.05f);

        public override void SetDefaults()
        {
            Defaults(12, 60, penetrate: 3, extraUpdates: 1);
            Projectile.ignoreWater = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            if (Projectile.wet && !Projectile.lavaWet)
            {
                Projectile.Kill();
                return;
            }
            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 35, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 80, default, 0.75f);
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 55, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 50, default, 0.75f);
            }
            // 2.0.1.005 advanced ai[0] twice per frame once the trail had started
            if (Projectile.ai[0] > Delay)
                Projectile.ai[0] += 1f;
            base.AI();
        }

        protected override void TrailDust(float scale)
        {
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 10, default, DustScale);
            dust.noGravity = true;
            if (Main.rand.NextBool(3))
            {
                dust.scale *= 1.75f;
                dust.velocity *= 2f;
            }
            else
                dust.scale *= 0.5f;
            dust.velocity *= 1.2f;
            dust.scale *= scale;
            dust.velocity += Projectile.velocity;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 60 * Main.rand.Next(1, 4));

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 60 * Main.rand.Next(1, 4));
    }

    /// <summary>God's Bellows (CosmicFire): growing green and purple flame, pierces everything, hits fast.</summary>
    public class LegacyCosmicFire : LegacyFlame
    {
        protected override int DustType => Main.rand.NextBool(4) ? 61 : 62;
        protected override int DustCount => 1;
        protected override bool Grows => true;
        protected override Vector3 Light => new(0.25f, 0f, 0.1f);

        public override void SetDefaults() => Defaults(10, 100);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.immune[Projectile.owner] = 3;
    }

    /// <summary>
    /// Terra Flameburster (TerraFireGreen): long green flame that pierces everything, Cursed Inferno 1.5 s; On Fire! 1.5 s
    /// as well (page text).
    /// </summary>
    public class LegacyTerraFireGreen : LegacyFlame
    {
        protected override int DustType => 107;
        protected override float DustScale => 0.75f;
        protected override float BigMult => 2f;
        protected override float SmallMult => 0.75f;
        protected override Vector3 Light => new(0.15f, 0.45f, 0.05f);

        public override void SetDefaults() => Defaults(12, 120);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 5;
            target.AddBuff(BuffID.CursedInferno, 90);
            target.AddBuff(BuffID.OnFire, 90);
        }
    }

    /// <summary>
    /// Elemental Eruption (TerraFireGreen2): rainbow flame that pierces one enemy; Plague 2 s, Brimstone Flames 2 s,
    /// On Fire! 4 s, Frostburn 2 s (the page's "numerous debuffs") and Elemental Mix 2 s.
    /// </summary>
    public class LegacyTerraFireRainbow : LegacyFlame
    {
        protected override int DustType => 66;
        protected override int DustCount => 2;
        protected override float DustScale => 0.75f;
        protected override Vector3 Light => new(0.15f, 0.45f, 0f);

        public override void SetDefaults()
        {
            Defaults(12, 90, penetrate: 2);
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 9;
        }

        protected override void TrailDust(float scale)
        {
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB), DustScale);
            dust.noGravity = true;
            if (Main.rand.NextBool(3))
            {
                dust.scale *= 1.75f;
                dust.velocity *= 2f;
            }
            else
                dust.scale *= 0.5f;
            dust.velocity *= 1.2f;
            dust.scale *= scale;
            dust.velocity += Projectile.velocity;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<ElementalMix>(), 120);
            target.AddBuff(ModContent.BuffType<Plague>(), 120);
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 120);
            target.AddBuff(BuffID.OnFire, 240);
            target.AddBuff(BuffID.Frostburn, 120);
        }
    }

    /// <summary>
    /// Aurora Blazer (AuroraFire): astral flame that traces a star (ai[0] odd branches, 70 frames per branch),
    /// goes through blocks and enemies; Astral Infection 5 s (page; 4 s in the code).
    /// </summary>
    public class LegacyAuroraFire : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private const int FramesBeforeTurning = 70;
        private const int AstralInfectionTime = 300;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            if (Projectile.ai[0] % 2 == 0)
                Projectile.ai[0]++;
            int points = (int)Projectile.ai[0];
            if (Projectile.localAI[1] == 0f)
                Projectile.timeLeft = FramesBeforeTurning * points - 1;
            Projectile.localAI[1]++;
            if (Projectile.localAI[1] % FramesBeforeTurning == 0)
                Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.ToRadians(180 + 360 / (points * 2)));
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] > 4f)
            {
                int dustType = Main.rand.NextBool() ? ModContent.DustType<AstralBlue>() : ModContent.DustType<AstralOrange>();
                for (int i = 0; i < 5; i++)
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustType, 0f, 0f, 100, default, 0.8f);
                    dust.noGravity = true;
                    dust.velocity *= 0f;
                    dust.scale *= Main.rand.NextFloat();
                }
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), AstralInfectionTime);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), AstralInfectionTime);
    }
}
