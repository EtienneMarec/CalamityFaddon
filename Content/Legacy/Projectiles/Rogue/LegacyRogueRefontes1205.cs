// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Rogue
{
    /// <summary>
    /// Rogue boomerangs from 2.0.1.005 (Glaive, Blazing Star; batch of 05/12, 151; remade by Calamity): spin, bounce
    /// off blocks, then come back to the player after a fixed time or after hitting 4 enemies (page; they then pierce everything on
    /// the way back). Stealth strike: pierces everything. Weapon sprite (unchanged).
    /// </summary>
    public abstract class LegacyRogueBoomerang : ModProjectile
    {
        protected abstract int Lifetime { get; }
        protected abstract int ReboundTime { get; }
        protected abstract float ReturnSpeed { get; }
        protected abstract float ReturnAcceleration { get; }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Projectile.rotation += 0.4f * Projectile.direction;
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 8;
                SoundEngine.PlaySound(SoundID.Item7, Projectile.position);
            }
            if (Projectile.timeLeft < Lifetime - ReboundTime)
                Projectile.ai[0] = 1f;
            if (Projectile.ai[0] == 0f)
                return;

            Projectile.tileCollide = false;
            float speed = ReturnSpeed, accel = ReturnAcceleration;
            if (Projectile.Calamity().stealthStrike)
            {
                speed *= StealthReturnMultiplier;
                accel *= StealthReturnMultiplier;
            }
            Player owner = Main.player[Projectile.owner];
            float distance = Projectile.Distance(owner.Center);
            if (distance > 3000f)
            {
                Projectile.Kill();
                return;
            }
            Vector2 wanted = (owner.Center - Projectile.Center) / System.Math.Max(distance, 1f) * speed;
            Projectile.velocity.X = Approach(Projectile.velocity.X, wanted.X, accel);
            Projectile.velocity.Y = Approach(Projectile.velocity.Y, wanted.Y, accel);
            if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(owner.Hitbox))
                Projectile.Kill();
        }

        /// <summary>Faster return of stealth strikes (Glaive).</summary>
        protected virtual float StealthReturnMultiplier => 1f;

        internal static float Approach(float v, float wanted, float accel)
        {
            if (v < wanted)
            {
                v += accel;
                if (v < 0f && wanted > 0f)
                    v += accel;
            }
            else if (v > wanted)
            {
                v -= accel;
                if (v > 0f && wanted < 0f)
                    v -= accel;
            }
            return v;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Four enemies hit: return (except for stealth strikes, which pierce everything)
            if (!Projectile.Calamity().stealthStrike && ++Projectile.localAI[1] >= 4f)
                Projectile.ai[0] = 1f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            Projectile.ai[0] = 1f;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>Glaive (GlaiveProj): comes back after 45 frames; stealth strike 80% faster, also on the way back.</summary>
    public class LegacyGlaive : LegacyRogueBoomerang
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/Glaive";
        protected override int Lifetime => 180;
        protected override int ReboundTime => 45;
        protected override float ReturnSpeed => 10f * 1.6f;
        protected override float ReturnAcceleration => 1.4f;
        protected override float StealthReturnMultiplier => 1.8f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 16;
            Projectile.height = 16;
            DrawOffsetX = -10;
        }
    }

    /// <summary>Blazing Star (BlazingStarProj): comes back after 40 frames, faster than the Glaive.</summary>
    public class LegacyBlazingStar : LegacyRogueBoomerang
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/BlazingStar";
        protected override int Lifetime => 1540;
        protected override int ReboundTime => 40;
        protected override float ReturnSpeed => 13f * 2.5f;
        protected override float ReturnAcceleration => 2f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 32;
            Projectile.ignoreWater = true;
        }
    }

    /// <summary>
    /// Toxicant Twister (ToxicantTwisterTwoPointZero, removed from Calamity): slows down, then after 40 frames picks the
    /// nearest target and rushes at it; goes through blocks and enemies; a third of the damage before aiming; comes back to the player after
    /// hitting its target. Stealth strike: aims faster and drops sand (LegacyToxicantDust) every 20 frames.
    /// Sulphuric Poisoning 3 s.
    /// </summary>
    public class LegacyToxicantTwister : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/ToxicantTwister";
        private int targetIndex = -1;

        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 46;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
        }

        public override void AI()
        {
            if (Projectile.Calamity().stealthStrike)
            {
                if (Projectile.timeLeft % 20 == 0 && Main.myPlayer == Projectile.owner)
                {
                    for (int i = 0; i < 2; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedByRandom(0.1f) * -0.6f,
                            ModContent.ProjectileType<LegacyToxicantDust>(), (int)(Projectile.damage * 0.35), 0f, Projectile.owner);
                }
                Projectile.rotation += 0.06f * (Projectile.velocity.X > 0).ToDirectionInt();
            }
            Projectile.rotation += 0.4f * Projectile.direction;
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 8;
                SoundEngine.PlaySound(SoundID.Item7, Projectile.position);
            }
            Projectile.ai[1]++;
            if (Projectile.ai[0] != 0f)
            {
                Player owner = Main.player[Projectile.owner];
                float distance = Projectile.Distance(owner.Center);
                if (distance > 3000f)
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 wanted = (owner.Center - Projectile.Center) / System.Math.Max(distance, 1f) * 30f;
                Projectile.velocity.X = LegacyRogueBoomerang.Approach(Projectile.velocity.X, wanted.X, 1.4f);
                Projectile.velocity.Y = LegacyRogueBoomerang.Approach(Projectile.velocity.Y, wanted.Y, 1.4f);
                if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(owner.Hitbox))
                    Projectile.Kill();
            }
            else if (Projectile.ai[1] > 40f)
            {
                NPC target = Projectile.Center.ClosestNPCAt(1769f, true, true);
                if (target != null)
                {
                    Projectile.extraUpdates = 1;
                    targetIndex = target.whoAmI;
                    float homingVelocity = Projectile.Calamity().stealthStrike ? 30f : 20f;
                    Vector2 direction = Projectile.SafeDirectionTo(target.Center, Vector2.UnitY);
                    Projectile.velocity = (Projectile.velocity * 20f + direction * homingVelocity) / 21f;
                }
            }
            else
                Projectile.velocity *= 0.985f;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[1] <= 40f && Projectile.ai[0] != 1f)
                modifiers.SourceDamage /= 3f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (targetIndex == target.whoAmI)
                Projectile.ai[0] = 1f;
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 180);
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            for (int k = 0; k < 10; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, (int)CalamityDusts.SulphurousSeaAcid,
                    Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }
    }

    /// <summary>Sand of the Toxicant Twister's stealth strikes (ToxicantTwisterDust from 2.0.1.005): Sulphuric Poisoning 2 s.</summary>
    public class LegacyToxicantDust : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            int idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 85, 0f, 0f, 100, default, 1f);
            Main.dust[idx].noGravity = true;
            Main.dust[idx].velocity *= 0f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 120);
    }

    /// <summary>
    /// Star of Destruction (DestructionStar from 2.0.1.005, remade): big slow spinning mine, goes through blocks and bursts
    /// after 5 s or on its 16th hit; one bolt (LegacyDestructionBolt, half damage) per hit landed, from 4 to 16; stealth
    /// strike: always 16.
    /// </summary>
    public class LegacyDestructionStar : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/StarofDestruction";
        private const float Radius = 47f;

        public override void SetDefaults()
        {
            Projectile.width = 94;
            Projectile.height = 94;
            Projectile.friendly = true;
            Projectile.penetrate = 16;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (Main.rand.NextBool(8))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 191, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            Projectile.rotation += Math.Sign(Projectile.velocity.X) * MathHelper.ToRadians(8f);
            if (Projectile.Calamity().stealthStrike || Projectile.localAI[0] > 16f)
                Projectile.localAI[0] = 16f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.localAI[0]++;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CalamityUtils.CircularHitboxCollision(Projectile.Center, Radius, targetHitbox);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Vector2 size = new Vector2(20f, 20f);
            for (int i = 0; i < 10; i++)
                Main.dust[Dust.NewDust(Projectile.Center - size / 2f, (int)size.X, (int)size.Y, 31, 0f, 0f, 100, default, 1.5f)].velocity *= 1.4f;
            if (Projectile.owner != Main.myPlayer)
                return;
            int bolts = Math.Clamp((int)Projectile.localAI[0], 4, 16);
            for (int i = 0; i < bolts; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, CalamityUtils.RandomVelocity(100f, 70f, 100f),
                    ModContent.ProjectileType<LegacyDestructionBolt>(), (int)(Projectile.damage * 0.5), 0f, Projectile.owner);
        }
    }

    /// <summary>Star of Destruction bolt (DestructionBolt from 2.0.1.005, remade): aims at a visible enemy within 300 px and explodes.</summary>
    public class LegacyDestructionBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/DestructionBolt";
        private const int DustType = 191;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 300;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Main.rand.NextBool(8))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            if (Projectile.alpha > 0)
                Projectile.alpha -= 8;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            const float lockDelay = 5f;
            if (Projectile.ai[1] == 0f)
                Projectile.ai[1] = 1f;
            else if (Projectile.ai[1] == 1f && Projectile.owner == Main.myPlayer)
            {
                if (Projectile.alpha < 128)
                {
                    int target = -1;
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC npc = Main.npc[i];
                        if (npc.active && npc.CanBeChasedBy(Projectile) && Vector2.Distance(npc.Center, Projectile.Center) < 300f
                            && Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1))
                        {
                            target = i;
                            break;
                        }
                    }
                    if (target != -1)
                    {
                        Projectile.ai[1] = lockDelay + 1f;
                        Projectile.ai[0] = target;
                        Projectile.netUpdate = true;
                    }
                }
            }
            else if (Projectile.ai[1] > lockDelay)
            {
                Projectile.ai[1] += 1f;
                NPC npc = Main.npc[(int)Projectile.ai[0]];
                if (!npc.active || !npc.CanBeChasedBy(Projectile))
                {
                    Projectile.ai[1] = 1f;
                    Projectile.ai[0] = 0f;
                    Projectile.netUpdate = true;
                }
                else
                {
                    Vector2 toTarget = npc.Center - Projectile.Center;
                    if (toTarget.Length() < 10f)
                    {
                        Projectile.Kill();
                        return;
                    }
                    toTarget = toTarget.SafeNormalize(Vector2.Zero) * 6f;
                    Projectile.velocity = (Projectile.velocity * 29f + toTarget) / 30f;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }

        public override bool? CanDamage() => Projectile.alpha < 128 ? null : false;

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(50);
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            for (int i = 0; i < 20; i++)
            {
                Dust smoke = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 31, 0f, 0f, 100, default, 2f)];
                smoke.velocity *= 3f;
                if (Main.rand.NextBool())
                {
                    smoke.scale = 0.5f;
                    smoke.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 45; i++)
            {
                Dust d = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100, default, 3f)];
                d.noGravity = true;
                d.velocity *= 5f;
                Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100, default, 2f)].velocity *= 2f;
            }
        }
    }

    /// <summary>
    /// Molten Amputator (MoltenAmputatorProj from 2.0.1.005, remade): scythe that comes back after 15 frames; 2 lava globs per
    /// enemy hit (4 on a stealth strike); stealth strike: one glob every 8 frames in flight. Sprite from 2.0.1.005.
    /// </summary>
    public class LegacyMoltenAmputator : ModProjectile
    {
        private const int FramesBeforeReturning = 15;
        private const int FramesPerBlob = 8;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 74;
            Projectile.height = 74;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
            Projectile.timeLeft = 180;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }

        private void SpawnBlobs(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Unit() * Main.rand.Next(70, 101) * 0.1f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<LegacyMoltenBlob>(),
                    (int)(Projectile.damage * 0.25), 0f, Projectile.owner);
            }
        }

        public override void AI()
        {
            if (Projectile.Calamity().stealthStrike && Main.myPlayer == Projectile.owner)
            {
                if (Projectile.ai[1] == 0f)
                    Projectile.ai[1] = FramesPerBlob;
                else if (--Projectile.ai[1] <= 0f)
                {
                    SpawnBlobs(1);
                    Projectile.ai[1] = FramesPerBlob;
                }
            }
            if (Projectile.ai[0] == 0f)
                Projectile.spriteDirection = Projectile.direction;
            Lighting.AddLight(Projectile.Center, 0.65f, 0.45f, 0f);
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 8;
                SoundEngine.PlaySound(SoundID.Item7, Projectile.position);
            }
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] == FramesBeforeReturning)
                Projectile.netUpdate = true;
            if (Projectile.ai[0] >= FramesBeforeReturning)
            {
                Player owner = Main.player[Projectile.owner];
                float distance = Projectile.Distance(owner.Center);
                if (distance > 3000f)
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 wanted = (owner.Center - Projectile.Center) / Math.Max(distance, 1f) * 42f;
                Projectile.velocity.X = LegacyRogueBoomerang.Approach(Projectile.velocity.X, wanted.X, 1.15f);
                Projectile.velocity.Y = LegacyRogueBoomerang.Approach(Projectile.velocity.Y, wanted.Y, 1.15f);
                if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(owner.Hitbox))
                    Projectile.Kill();
            }
            Projectile.rotation += (Projectile.spriteDirection <= 0 ? -1f : 1f) * 0.38f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner == Main.myPlayer)
                SpawnBlobs(Projectile.Calamity().stealthStrike ? 4 : 2);
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            for (int k = 0; k < 10; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 244, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }
    }

    /// <summary>Molten Amputator lava glob (MoltenBlobThrown from 2.0.1.005, removed): falls, stays on the ground for 3 s, hits once.</summary>
    public class LegacyMoltenBlob : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.velocity.X *= 0.95f;
            if (Projectile.wet || Projectile.lavaWet)
                Projectile.velocity.Y = 0f;
            else
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.1f, 5f);
            if (++Projectile.frameCounter > 6)
            {
                Projectile.frame = (Projectile.frame + 1) % 2;
                Projectile.frameCounter = 0;
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override Color? GetAlpha(Color lightColor) => new Color(250, 150, 0, Projectile.alpha);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            Projectile.ExpandHitboxBy(10);
            for (int i = 0; i < 3; i++)
            {
                Dust d = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 244, 0f, 0f, 100, default, 2f)];
                if (Main.rand.NextBool())
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 5; i++)
            {
                Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 244, 0f, 0f, 100, default, 3f)].noGravity = true;
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 244, 0f, 0f, 100, default, 2f);
            }
        }
    }

    /// <summary>
    /// Spear of Destiny (SpearofDestinyProjectile from 2.0.1.005, remade): javelin that strongly homes in on enemies within 300 px
    /// (visible ones, except on a stealth strike), Ichor 2 s, pierces once; stealth strike: goes through blocks and two more
    /// enemies (page), golden glow. Sprites from 2.0.1.005.
    /// </summary>
    public class LegacySpearofDestiny : ModProjectile
    {
        private bool initialized;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 2;
            Projectile.aiStyle = ProjAIStyleID.StickProjectile;
            Projectile.timeLeft = 600;
            AIType = ProjectileID.BoneJavelin;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (!initialized)
            {
                if (Projectile.Calamity().stealthStrike)
                {
                    Projectile.penetrate += 2;
                    Projectile.tileCollide = false;
                }
                initialized = true;
            }
            if (Main.rand.NextBool(4))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 246, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float extraDistance = npc.width / 2f + npc.height / 2f;
                bool canHit = Projectile.Calamity().stealthStrike || Collision.CanHit(Projectile.Center, 1, 1, npc.Center, 1, 1);
                if (Vector2.Distance(npc.Center, Projectile.Center) < 300f + extraDistance && canHit)
                {
                    Projectile.extraUpdates = 2;
                    Vector2 direction = Projectile.SafeDirectionTo(npc.Center, Vector2.UnitY);
                    Projectile.velocity = (Projectile.velocity * 20f + direction * 12f) / 21f;
                    break;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void PostDraw(Color lightColor)
        {
            if (!Projectile.Calamity().stealthStrike)
                return;
            Texture2D tex = ModContent.Request<Texture2D>(Texture + "Glow").Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, tex.Size() / 2, Projectile.scale, SpriteEffects.None, 0);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i <= 10; i++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 246, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Ichor, 120);
    }

    /// <summary>Central spear of the Spear of Destiny outside stealth strikes (IchorSpearProj from 2.0.1.005): non-homing javelin, Ichor 2 s.</summary>
    public class LegacyIchorSpear : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 2;
            Projectile.aiStyle = ProjAIStyleID.StickProjectile;
            Projectile.timeLeft = 600;
            AIType = ProjectileID.BoneJavelin;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (Main.rand.NextBool(4))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 246, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            if (Projectile.spriteDirection == -1)
                Projectile.rotation -= MathHelper.PiOver2;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i <= 10; i++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 246, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Ichor, 120);
    }

    /// <summary>
    /// Exorcism (ExorcismProj from 2.0.1.005, remade): cross subject to gravity whose damage rises as it falls (×1 to ×2);
    /// explodes on contact into a flash of light (LegacyExorcismShockwave). Stealth strike: charged from the start (ai[0] = 2) and
    /// 4 to 6 stars (LegacyExorcismStar) fall from the sky. ai[1] = base damage. Sprite from 2.0.1.005.
    /// </summary>
    public class LegacyExorcism : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 600;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.1f;
            Projectile.rotation += 0.05f * Projectile.direction;
            if (Projectile.velocity.Y > 0 && Projectile.ai[0] < 2f)
                Projectile.ai[0] += 0.015f;
            if (Projectile.ai[0] > 2f)
                Projectile.ai[0] = 2f;
            Projectile.damage = (int)(Projectile.ai[1] * Projectile.ai[0]);
            int dustCount = (int)(5 * (Projectile.ai[0] - 1f));
            for (int i = 0; i < dustCount; i++)
            {
                for (int arm = 0; arm < 4; arm++)
                {
                    Vector2 direction = arm switch { 0 => -Vector2.UnitX, 1 => Vector2.UnitX, 2 => -Vector2.UnitY, _ => Vector2.UnitY * 2f };
                    Dust d = Dust.NewDustDirect(Projectile.Center, 1, 1, 175, 0f, 0f);
                    d.noGravity = true;
                    d.position = Projectile.Center;
                    d.velocity = direction.RotatedBy(Projectile.rotation) * Main.rand.NextFloat(1.5f, 5f) + Projectile.velocity;
                    d.scale = Main.rand.NextFloat(0.8f, 1.4f);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyExorcismShockwave>(),
                (int)(Projectile.damage * 0.8f), 0f, Projectile.owner, Projectile.ai[0] - 1f).rotation = Projectile.rotation;
            if (!Projectile.Calamity().stealthStrike)
                return;
            int stars = Main.rand.Next(4, 7);
            for (int i = 0; i < stars; i++)
            {
                Vector2 pos = new Vector2(Projectile.Center.X + Projectile.width * 0.5f + Main.rand.Next(-201, 201), Main.screenPosition.Y - 600f - Main.rand.Next(50));
                Vector2 velocity = (Projectile.Center - pos) / 20f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), pos, velocity, ModContent.ProjectileType<LegacyExorcismStar>(), Projectile.damage / 2, 3f,
                    Projectile.owner, Main.rand.NextFloat(-3f, 3f));
            }
        }
    }

    /// <summary>Exorcism flash (ExorcismShockwave from 2.0.1.005): 100 px circle, stronger damage near the center; ai[0] = charge.</summary>
    public class LegacyExorcismShockwave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        private const float Radius = 100f;
        private static readonly int[] DustTypes = { 175, 229, 263 };

        public override void SetDefaults()
        {
            Projectile.width = (int)Radius * 2;
            Projectile.height = (int)Radius * 2;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 9;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (Projectile.timeLeft < 5)
                return;
            int numDust = (int)(40 * Projectile.ai[0]) + 10;
            for (int i = 0; i < numDust; i++)
            {
                Vector2 v = Main.rand.NextVector2Unit() * Radius / 10f;
                Dust.NewDustDirect(Projectile.Center, 1, 1, DustTypes[Main.rand.Next(3)], v.X, v.Y, 0, default, 1.5f).noGravity = true;
            }
            const int dustScale = 7;
            Vector2 dustPos = Projectile.Center - new Vector2((dustScale - 1) * 0.5f);
            int dustCount = (int)(5 * Projectile.ai[0]);
            for (int i = 0; i < dustCount; i++)
            {
                for (int arm = 0; arm < 4; arm++)
                {
                    Vector2 direction = arm switch { 0 => -Vector2.UnitX, 1 => Vector2.UnitX, 2 => -Vector2.UnitY, _ => Vector2.UnitY * 2f };
                    Dust d = Dust.NewDustDirect(dustPos, dustScale, dustScale, DustTypes[Main.rand.Next(3)], 0f, 0f);
                    d.noGravity = true;
                    d.velocity = direction.RotatedBy(Projectile.rotation) * Main.rand.NextFloat(0f, 5f);
                    d.scale = Main.rand.NextFloat(1.9f, 2.1f);
                }
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            Rectangle box = target.Hitbox;
            float distance = Math.Min(Math.Min(Vector2.Distance(Projectile.Center, box.TopLeft()), Vector2.Distance(Projectile.Center, box.TopRight())),
                Math.Min(Vector2.Distance(Projectile.Center, box.BottomLeft()), Vector2.Distance(Projectile.Center, box.BottomRight())));
            modifiers.SourceDamage *= Math.Max(1f - distance / Radius, 0f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CalamityUtils.CircularHitboxCollision(Projectile.Center, Radius, targetHitbox);
    }

    /// <summary>Star of the Exorcism's stealth strikes (ExorcismStar from 2.0.1.005, removed): falls from the sky while spinning. Sprite from 2.0.1.005.</summary>
    public class LegacyExorcismStar : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.rotation += Projectile.ai[0];
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 20 + Main.rand.Next(40);
                if (Main.rand.NextBool(5))
                    SoundEngine.PlaySound(SoundID.Item9, Projectile.position);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 255, 255, 128), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>
    /// Cinquedea (CinquedeaProj from 2.0.1.005, remade): dagger that flies straight, then falls after 80 frames; pierces one enemy.
    /// Stealth strike (ai[1] = 1): after hitting an enemy, homes in on nearby enemies for 3 s.
    /// </summary>
    public class LegacyCinquedea : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/Cinquedea";
        private float gravspin;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            DrawOriginOffsetY = 11;
            DrawOffsetX = -22;
            bool homing = Projectile.ai[1] == 1f && Projectile.penetrate == 1;
            gravspin = Projectile.velocity.Y * 0.03f * Projectile.spriteDirection;
            Projectile.ai[0]++;
            if (Projectile.ai[0] > 2f)
                Projectile.tileCollide = true;
            if (Projectile.ai[0] <= 80 || homing || Projectile.velocity.Y <= 0)
            {
                Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
                Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi)
                    + MathHelper.ToRadians(45f) * Projectile.spriteDirection;
            }
            if (homing)
                CalamityUtils.HomeInOnNPC(Projectile, true, 250f, 7f, 20f);
            else if (Projectile.ai[0] > 80)
            {
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 10f);
                if (Projectile.velocity.Y > 0)
                    Projectile.rotation += gravspin;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[1] == 1f && Projectile.penetrate == 1)
                Projectile.timeLeft = 180;
        }
    }

    /// <summary>
    /// Meteor Fist (MeteorFistProj from 2.0.1.005, remade): fist that suddenly speeds up, falls back, then explodes (On Fire! 2 s).
    /// Stealth strike (ai[1] = 4): no gravity; on each enemy hit, a new fist flies toward the nearest enemy,
    /// up to 4 times.
    /// </summary>
    public class LegacyMeteorFist : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/MeteorFistProj";

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 360;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (Projectile.velocity.Length() >= 4f)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 offset = i == 1 ? Projectile.velocity * 0.5f : Vector2.Zero;
                    Dust d = Dust.NewDustDirect(Projectile.position + new Vector2(3f) + offset - Projectile.velocity * 0.5f, Projectile.width - 8, Projectile.height - 8, 6, 0f, 0f, 100, default, 0.5f);
                    d.scale *= 2f + Main.rand.Next(10) * 0.1f;
                    d.velocity *= 0.2f;
                    d.noGravity = true;
                }
            }
            if (Projectile.velocity.Length() < 12f)
                Projectile.velocity *= 1.25f;
            else if (Main.rand.NextBool())
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 100, default, 0.5f);
                d.scale = 0.1f + Main.rand.Next(5) * 0.1f;
                d.fadeIn = 1.5f + Main.rand.Next(5) * 0.1f;
                d.noGravity = true;
                d.position = Projectile.Center + new Vector2(0f, -Projectile.height / 2f).RotatedBy(Projectile.rotation) * 1.1f;
                d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 100, default, 0.5f);
                d.scale = 1f + Main.rand.Next(5) * 0.1f;
                d.noGravity = true;
                d.position = Projectile.Center + new Vector2(0f, -Projectile.height / 2f - 6f).RotatedBy(Projectile.rotation) * 1.1f;
            }
            Projectile.ai[0] += 1f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.ai[0] > 5f)
            {
                Projectile.ai[0] = 10f;
                if (Projectile.velocity.Y == 0f && Projectile.velocity.X != 0f)
                {
                    Projectile.velocity.X *= 0.97f;
                    if (Math.Abs(Projectile.velocity.X) < 0.01f)
                    {
                        Projectile.velocity.X = 0f;
                        Projectile.netUpdate = true;
                    }
                }
                if (!Projectile.Calamity().stealthStrike)
                    Projectile.velocity.Y += 0.1f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(32);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            for (int i = 0; i < 40; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 100, default, 1f);
                d.velocity *= 3f;
                if (Main.rand.NextBool())
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 70; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 100, default, 2f);
                d.noGravity = true;
                d.velocity *= 5f;
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 100, default, 1f).velocity *= 2f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 120);
            if (!Projectile.Calamity().stealthStrike || Projectile.ai[1] <= 0f || Projectile.penetrate == -1 || Projectile.owner != Main.myPlayer)
                return;
            NPC next = null;
            float minDist = 999f;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                float dist = Projectile.Distance(npc.Center);
                if (npc != target && npc.CanBeChasedBy(Projectile) && dist < minDist)
                {
                    minDist = dist;
                    next = npc;
                }
            }
            Vector2 velocity = (next != null ? next.Center - Projectile.Center : -Projectile.velocity).SafeNormalize(Vector2.UnitY) * 10f;
            Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.position, velocity, Type, Projectile.damage, Projectile.knockBack,
                Projectile.owner, 0f, Projectile.ai[1] - 1f).Calamity().stealthStrike = true;
        }
    }

    /// <summary>
    /// Deep Wounder (DeepWounderProjectile from 2.0.1.005, remade): spinning hatchet that breaks on blocks; Armor Crunch
    /// and Marked for Death 2 s. Stealth strike: water trail (LegacyDeepWounderWater) and Crush Depth 2 s. Sprite from 2.0.1.005.
    /// </summary>
    public class LegacyDeepWounder : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f * Projectile.direction;
            if (!Projectile.Calamity().stealthStrike)
                return;
            Vector2 corner = Projectile.Center - new Vector2(26f, 24f);
            for (int i = 0; i < 30; i++)
                Dust.NewDustDirect(corner, 52, 48, 33, Projectile.velocity.X * 0.1f, Projectile.velocity.Y * 0.1f).noGravity = true;
            if (Main.rand.NextBool(5) && Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), corner, Main.rand.NextVector2Unit() * 3f, ModContent.ProjectileType<LegacyDeepWounderWater>(), 20, 1f, Projectile.owner);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.ArmorCrunch>(), 120);
            target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.MarkedforDeath>(), 120);
            if (Projectile.Calamity().stealthStrike)
                target.AddBuff(ModContent.BuffType<CrushDepth>(), 120);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale,
                Projectile.direction > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
            return false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            Projectile.Kill();
            return false;
        }
    }

    /// <summary>Water of the Deep Wounder's stealth strikes (DeepWounderWater from 2.0.1.005, remade; sprite unchanged): 20 fixed damage.</summary>
    public class LegacyDeepWounderWater : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/DeepWounderWater";

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 50;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            for (int i = 0; i < 5; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 33, Projectile.velocity.X, Projectile.velocity.Y).noGravity = true;
            Projectile.rotation += 0.2f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.2f, 16f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            Projectile.Kill();
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>
    /// Cranium Smasher disks (CraniumSmasherProj/Explosive/Stealth from 2.0.1.005, remade): subject to gravity,
    /// roll on the ground. Shared base; ai[0] = elapsed frames.
    /// </summary>
    public abstract class LegacyCraniumDiskBase : ModProjectile
    {
        protected virtual int TileCollideDelay => 5;

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (++Projectile.ai[0] >= TileCollideDelay)
                Projectile.tileCollide = true;
            Projectile.rotation += Projectile.velocity.X * 0.02f;
            Projectile.velocity.Y += 0.085f;
            Projectile.velocity.X *= 0.99f;
        }

        /// <summary>192 px explosion (explosive disks): damage, smoke and dust.</summary>
        protected void Explode()
        {
            Projectile.ExpandHitboxBy(192);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            LegacyCraniumSmash.ExplosionEffects(Projectile);
        }
    }

    /// <summary>Normal disk: pierces 4 enemies and disappears on the next one; rolls on blocks.</summary>
    public class LegacyCraniumDisk : LegacyCraniumDiskBase
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/CraniumSmasher";
        protected override int TileCollideDelay => 3;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 5;
        }

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 5, Projectile.oldVelocity.X / 2, Projectile.oldVelocity.Y / 2, 0, default, 2f);
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 6, Projectile.oldVelocity.X / 2, Projectile.oldVelocity.Y / 2, 0, default, 1f);
            }
        }
    }

    /// <summary>Explosive disk (one throw in 5, 125% damage): explodes on the first enemy or block hit.</summary>
    public class LegacyCraniumExplosive : LegacyCraniumDiskBase
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/CraniumSmasherExplosive";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 1;
            Projectile.usesLocalNPCImmunity = false;
        }

        public override void OnKill(int timeLeft) => Explode();
    }

    /// <summary>Stealth strike disk: explodes on each enemy hit (LegacyCraniumSmash, half damage), pierces 9
    /// (page; 4 in 2.0.1.005) and explodes on blocks.</summary>
    public class LegacyCraniumStealth : LegacyCraniumDiskBase
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/CraniumSmasherExplosive";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 10;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyCraniumSmash>(),
                    (int)(Projectile.damage * 0.5), Projectile.knockBack, Projectile.owner).Center = Projectile.Center;
        }

        public override void OnKill(int timeLeft) => Explode();
    }

    /// <summary>192 px explosion of the stealth disk on each enemy hit (CraniumSMASH from 2.0.1.005, remade).</summary>
    public class LegacyCraniumSmash : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 192;
            Projectile.height = 192;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -2;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 0f)
                ExplosionEffects(Projectile);
            if (Projectile.ai[0] <= 1f)
                Projectile.ai[0]++;
        }

        /// <summary>Sound, smoke (gores 61 to 63) and purple dust of the Cranium Smasher explosions.</summary>
        internal static void ExplosionEffects(Projectile projectile)
        {
            SoundEngine.PlaySound(SoundID.Item14, projectile.Center);
            if (Main.netMode != NetmodeID.Server)
            {
                Vector2 source = projectile.Center - new Vector2(24f);
                for (int i = 0; i < 3; i++)
                {
                    float mult = i == 0 ? 0.66f : i == 2 ? 1f : 0.33f;
                    foreach (Vector2 push in new[] { new Vector2(1f, 1f), new Vector2(-1f, 1f), new Vector2(1f, -1f), new Vector2(-1f, -1f) })
                    {
                        Gore gore = Main.gore[Gore.NewGore(projectile.GetSource_FromAI(), source, default, Main.rand.Next(61, 64), 1f)];
                        gore.velocity = gore.velocity * mult + push;
                    }
                }
            }
            for (int i = 0; i < 25; i++)
            {
                Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, 135, 0f, 0f, 100, default, 2f);
                d.noGravity = true;
                d.velocity *= 0f;
            }
        }
    }

    /// <summary>
    /// Contaminated Bile (ContaminatedBileFlask from 2.0.1.005, remade): flask that flies straight for 45 frames, then falls, and bursts
    /// on contact into a bile explosion (LegacyBileExplosion, 75% damage). Stealth strike: bigger explosion that lasts
    /// three times longer. Sprite from 2.0.1.005.
    /// </summary>
    public class LegacyContaminatedBile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (Projectile.ai[0]++ > 45f && Projectile.velocity.Y < 10f)
                Projectile.velocity.Y += 0.15f;
            Projectile.rotation += MathHelper.ToRadians(Projectile.velocity.Length());
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item107, Projectile.Bottom);
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile explosion = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyBileExplosion>(),
                (int)(Projectile.damage * 0.75), Projectile.knockBack, Projectile.owner);
            explosion.Calamity().stealthStrike = Projectile.Calamity().stealthStrike;
            explosion.timeLeft = explosion.Calamity().stealthStrike ? 60 : 20;
        }
    }

    /// <summary>Contaminated Bile explosion (BileExplosion from 2.0.1.005, remade): 70 px (120 on a stealth strike), Irradiated 3 s.</summary>
    public class LegacyBileExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 9;
        }

        public override void AI()
        {
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = Projectile.Calamity().stealthStrike ? 120 : 70;
            Projectile.position -= Projectile.Size / 2f;
            for (int i = 0; i < 15; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, (int)CalamityDusts.SulphurousSeaAcid);
                dust.velocity = Projectile.width / 33.333f * Vector2.One.RotatedByRandom(MathHelper.TwoPi);
                dust.scale = Projectile.width == 120 ? 3.1f : 2.2f;
                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.Irradiated>(), 180);
    }

    /// <summary>
    /// Scourge of the Desert (ScourgeoftheDesertProj from 2.0.1.005, remade): javelin that speeds up, pierces 2 enemies. Stealth
    /// strike: less gravity, pierces up to 19 enemies, +20% base damage per enemy hit (+200% at most).
    /// Sprite from 2.0.1.005.
    /// </summary>
    public class LegacyScourgeoftheDesert : ModProjectile
    {
        private int hits;
        private int baseDamage;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.aiStyle = ProjAIStyleID.StickProjectile;
            AIType = ProjectileID.BoneJavelin;
            Projectile.penetrate = 3;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Projectile.Calamity().stealthStrike)
                return;
            if (hits == 0)
                baseDamage = Projectile.damage;
            hits++;
            Projectile.damage = baseDamage + baseDamage * Math.Min(hits, 10) * 20 / 100;
        }

        public override void AI()
        {
            if (Projectile.Calamity().stealthStrike)
            {
                Projectile.penetrate = 20 - hits;
                Projectile.velocity.Y *= 1.025f;
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 32);
            }
            Projectile.velocity.X *= 1.025f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            if (Projectile.spriteDirection == -1)
                Projectile.rotation -= MathHelper.PiOver2;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }
    }

    /// <summary>
    /// Stormfront Razor (StormfrontRazorProjectile from 2.0.1.005, remade): animated dagger that pierces 4 enemies and sows
    /// sparks (LegacyStormfrontSpark); ai[1] = frequency (1, or 10 on a stealth strike). Sprite from 2.0.1.005 (4 frames).
    /// </summary>
    public class LegacyStormfrontRazor : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 5;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frame = (Projectile.frame + 1) % 4;
                Projectile.frameCounter = 0;
            }
            DrawOriginOffsetX = 50;
            DrawOriginOffsetY = 20;
            Projectile.ai[0]++;
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi) + Projectile.spriteDirection * MathHelper.ToRadians(45f);
            if (Projectile.ai[1] == 0)
                Projectile.ai[1] = 1;
            if (Projectile.ai[0] >= 125f / Projectile.ai[1])
            {
                if (Projectile.owner == Main.myPlayer)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-14f, 14f), Main.rand.NextFloat(-14f, 14f)),
                        ModContent.ProjectileType<LegacyStormfrontSpark>(), Projectile.damage, 3f, Projectile.owner);
                Projectile.ai[0] = 0;
            }
            if (Main.rand.NextBool(10))
            {
                Dust d = Dust.NewDustDirect(Projectile.Center, Projectile.width, Projectile.height, 246, 0f, 0f, 100, new Color(255, Main.DiscoG, 53), 1f);
                d.scale += Main.rand.Next(50) * 0.01f;
                d.noGravity = true;
                d.position = Projectile.Center;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>Stormfront Razor spark (Stormfrontspark from 2.0.1.005, remade): falls through everything, 4 s.</summary>
    public class LegacyStormfrontSpark : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.width = 6;
            Projectile.height = 12;
            Projectile.timeLeft = 240;
            Projectile.penetrate = -1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 246, 0f, 0f, 100, new Color(255, Main.DiscoG, 53), 1f);
            d.position += new Vector2(-2f, 2f);
            d.scale += Main.rand.Next(50) * 0.01f;
            d.noGravity = true;
            d.velocity.Y -= 2f;
            if (Main.rand.NextBool())
            {
                d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 246, 0f, 0f, 100, new Color(255, Main.DiscoG, 53), 1f);
                d.position += new Vector2(-2f, 2f);
                d.scale += 0.3f + Main.rand.Next(50) * 0.01f;
                d.noGravity = true;
                d.velocity *= 0.1f;
            }
            if (Projectile.velocity.Y < 0.25f && Projectile.velocity.Y > 0.15f)
                Projectile.velocity.X *= 0.8f;
            Projectile.rotation = -Projectile.velocity.X * 0.05f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 16f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity) => false;
    }

    /// <summary>
    /// Brackish Flask (BrackishFlaskProj from 2.0.1.005; the weapon became Whitewater): flask thrown in an arc that bursts
    /// into a water explosion and 8 brackish water jets at 50% damage (page). Venom and Poisoned 5 s (page; 1.5 s / 3 s
    /// in the code). Stealth strike: an Atlantis spear shoots upward. Weapon sprite from 2.0.1.005.
    /// </summary>
    public class LegacyBrackishFlask : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.aiStyle = ProjAIStyleID.ThrownProjectile;
            AIType = ProjectileID.ThrowingKnife;
            Projectile.timeLeft = 180;
            Projectile.ignoreWater = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        internal static void Poison(NPC target, int seconds)
        {
            target.AddBuff(BuffID.Venom, seconds * 60);
            target.AddBuff(BuffID.Poisoned, seconds * 60);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Poison(target, 5);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item107, Projectile.Center);
            for (int k = 0; k < 5; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, Main.rand.NextBool() ? 33 : 89,
                    Projectile.oldVelocity.X, Projectile.oldVelocity.Y);
            if (Projectile.owner != Main.myPlayer)
                return;
            var source = Projectile.GetSource_FromThis();
            if (Projectile.Calamity().stealthStrike)
                Projectile.NewProjectile(source, Projectile.Center, new Vector2(0f, -32f), ModContent.ProjectileType<LegacyBrackishSpear>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            Projectile.NewProjectile(source, Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyBrackishWaterBlast>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            // 8 jets: 4 angles from the 2.0.1.005 code, each in both directions
            float spread = 45f * 0.0174f;
            double startAngle = Math.Atan2(Projectile.velocity.X, Projectile.velocity.Y) - spread / 2;
            double deltaAngle = spread / 8f;
            for (int i = 0; i < 4; i++)
            {
                double angle = startAngle + deltaAngle * (i + i * i) / 2f + 32f * i;
                Vector2 v = new((float)Math.Sin(angle) * 5f, (float)Math.Cos(angle) * 5f);
                Projectile.NewProjectile(source, Projectile.Center, v, ModContent.ProjectileType<LegacyBrackishWater>(), Projectile.damage / 2, Projectile.knockBack * 0.5f, Projectile.owner);
                Projectile.NewProjectile(source, Projectile.Center, -v, ModContent.ProjectileType<LegacyBrackishWater>(), Projectile.damage / 2, Projectile.knockBack * 0.5f, Projectile.owner, 1f);
            }
        }
    }

    /// <summary>Brackish Flask brackish water jet (BrackishWater from 2.0.1.005): 1 s, bursts into a water cloud on contact.</summary>
    public class LegacyBrackishWater : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            float light = (255 - Projectile.alpha) / 255f;
            Lighting.AddLight(Projectile.Center, 0f, 0.25f * light, 0.5f * light);
            if (Projectile.localAI[0] == 0f && Projectile.ai[0] == 1f)
            {
                SoundEngine.PlaySound(SoundID.Item21, Projectile.position);
                Projectile.localAI[0] = 1f;
            }
            if (Projectile.timeLeft % 2 == 0)
            {
                Dust water = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Main.rand.NextBool() ? 33 : 89, 0f, 0f, 100, default, 1.2f);
                water.noGravity = true;
                water.velocity = water.velocity * 0.5f + Projectile.velocity * 0.1f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => LegacyBrackishFlask.Poison(target, 5);

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyBrackishWaterBlast>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
        }
    }

    /// <summary>Brackish Flask water cloud (BrackishWaterBlast from 2.0.1.005): 130 px, about 1 s, hits every 6 frames.</summary>
    public class LegacyBrackishWaterBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 130;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            float light = (255 - Projectile.alpha) / 255f;
            Lighting.AddLight(Projectile.Center, 0f, 0.5f * light, 0.75f * light);
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item21, Projectile.position);
                Projectile.localAI[0] = 1f;
            }
            // cloud that fades out after 45 frames (ai[0]: counter from the original code)
            float amount = 25f;
            if (Projectile.ai[0] > 180f)
                amount -= (Projectile.ai[0] - 180f) / 2f;
            if (amount <= 0f)
            {
                Projectile.Kill();
                return;
            }
            amount *= 0.7f;
            Projectile.ai[0] += 4f;
            for (int i = 0; i < amount; i++)
            {
                Vector2 velocity = new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)).SafeNormalize(Vector2.UnitY) * Main.rand.Next(3, 9);
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Main.rand.NextBool() ? 33 : 89, 0f, 0f, 100, default, 0.5f);
                dust.noGravity = true;
                dust.position = Projectile.Center + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                dust.velocity = velocity;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 6;
            LegacyBrackishFlask.Poison(target, 5);
        }
    }

    /// <summary>
    /// Atlantis spear of the Brackish Flask's stealth strike (BrackishSpear from 2.0.1.005): pike that grows upward
    /// through blocks (12 to 13 segments, like Atlantis), each segment drops two spikes as it fades out. Venom and
    /// Poisoned 10 s (page). Sprite of Calamity's Atlantis spear.
    /// </summary>
    public class LegacyBrackishSpear : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Magic/AtlantisSpear";
        protected virtual bool Tip => false;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 52;
            Projectile.aiStyle = ProjAIStyleID.Vilethorn;
            AIType = Tip ? ProjectileID.CrystalVileShardShaft : ProjectileID.CrystalVileShardHead;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = Tip ? 10 : 6;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + 0.785f;
            if (Projectile.ai[0] == 0f)
            {
                Projectile.alpha -= 50;
                if (Projectile.alpha <= 0)
                {
                    Projectile.alpha = 0;
                    Projectile.ai[0] = 1f;
                    if (Projectile.ai[1] == 0f)
                    {
                        Projectile.ai[1] += 1f;
                        Projectile.position += Projectile.velocity;
                    }
                    if (!Tip && Main.myPlayer == Projectile.owner)
                    {
                        int next = Projectile.ai[1] >= 12 + Main.rand.Next(2) ? ModContent.ProjectileType<LegacyBrackishSpearTip>() : Type;
                        int n = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + Projectile.velocity, Projectile.velocity, next, Projectile.damage,
                            Projectile.knockBack, Projectile.owner, 0f, Projectile.ai[1] + 1f);
                        NetMessage.SendData(MessageID.SyncProjectile, -1, -1, null, n);
                    }
                }
            }
            else
            {
                if (Projectile.alpha < 170 && Projectile.alpha + 5 >= 170)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 206, Projectile.velocity.X * 0.005f,
                            Projectile.velocity.Y * 0.005f, 200);
                        dust.noGravity = true;
                        dust.velocity *= 0.5f;
                    }
                }
                Projectile.alpha += 7;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
            if (Main.rand.NextBool(4))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 206, Projectile.velocity.X * 0.005f, Projectile.velocity.Y * 0.005f);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, Projectile.alpha);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => LegacyBrackishFlask.Poison(target, 10);

        public override void OnKill(int timeLeft)
        {
            if (!Tip && Projectile.owner == Main.myPlayer)
            {
                // two spikes at ±20°
                for (int i = 0; i < 2; i++)
                {
                    Vector2 v = Projectile.velocity.RotatedBy(MathHelper.ToRadians(i == 0 ? -20f : 20f));
                    Projectile tip = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<LegacyBrackishSpearTip>(),
                        Projectile.damage, Projectile.knockBack, Projectile.owner);
                    tip.penetrate = 1;
                }
            }
            for (int k = 0; k < 3; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 206, Projectile.oldVelocity.X * 0.005f,
                    Projectile.oldVelocity.Y * 0.005f);
        }
    }

    /// <summary>Tip of the Brackish Flask's Atlantis spear (BrackishSpear2 from 2.0.1.005): last segment, no longer grows.</summary>
    public class LegacyBrackishSpearTip : LegacyBrackishSpear
    {
        protected override bool Tip => true;
    }

    /// <summary>
    /// Duststorm in a Bottle (DuststormInABottleProj from 2.0.1.005, remade): bottle thrown in an arc that bursts into 20 to 30
    /// dust clouds (twice as many on a stealth strike, longer-lasting clouds). Weapon sprite from 2.0.1.005.
    /// </summary>
    public class LegacyDuststormBottle : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.aiStyle = ProjAIStyleID.ThrownProjectile;
            AIType = ProjectileID.ThrowingKnife;
            Projectile.timeLeft = 180;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void OnKill(int timeLeft)
        {
            bool stealth = Projectile.Calamity().stealthStrike;
            SoundEngine.PlaySound(SoundID.Item107, Projectile.Center);
            for (int k = 0; k < 15; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 85, Projectile.oldVelocity.X, Projectile.oldVelocity.Y);
            if (Projectile.owner != Main.myPlayer)
                return;
            int clouds = Main.rand.Next(20, 31) * (stealth ? 2 : 1);
            for (int i = 0; i < clouds; i++)
            {
                Projectile cloud = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, CalamityUtils.RandomVelocity(100f, 10f, 200f, 0.01f),
                    ModContent.ProjectileType<LegacyDuststormCloud>(), Projectile.damage, Projectile.knockBack * 0.5f, Projectile.owner, stealth ? 1f : 0f, Main.rand.Next(-45, 1));
                cloud.Calamity().stealthStrike = stealth;
            }
        }
    }

    /// <summary>
    /// Duststorm in a Bottle cloud (DuststormCloud / DuststormCloudStealth from 2.0.1.005, remade): drifts through
    /// blocks, disappears after about 2 s (ai[0] = 1: stealth strike, slows down and fades more slowly, hits every
    /// 4 frames instead of 5). Sprite from 2.0.1.005 (4 frames).
    /// </summary>
    public class LegacyDuststormCloud : ModProjectile
    {
        private bool Stealth => Projectile.ai[0] == 1f;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 3600;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 5;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (Stealth)
                Projectile.idStaticNPCHitCooldown = 4;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter > 6)
            {
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
                Projectile.frameCounter = 0;
            }
            Projectile.velocity *= Stealth ? 0.998f : 0.995f;
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] >= 120f)
            {
                if (Projectile.alpha < 255)
                    Projectile.alpha = Math.Min(255, Projectile.alpha + (Stealth ? 3 : 5));
                else if (Projectile.owner == Main.myPlayer)
                    Projectile.Kill();
            }
            else if (Projectile.alpha > 80)
                Projectile.alpha = Math.Max(80, Projectile.alpha - 30);
        }
    }

    /// <summary>
    /// Slick Cane (SlickCaneProjectile from 2.0.1.005; the weapon became the Walking Cane): cane swept in front of the player
    /// (Calamity's "Ghastly Glaive" spear), ignores invulnerability frames; each hit drops coins based on
    /// the enemy's value (1/15 to 1/35, 50 silver at most); stealth strike: 1 chance in 15 to add 1 to 3 gold.
    /// Sprites from 2.0.1.005.
    /// </summary>
    public class LegacySlickCane : CalamityMod.Projectiles.BaseProjectiles.BaseSpearProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/Rogue/LegacySlickCane";
        public override SpearType SpearAiType => SpearType.GhastlyGlaiveSpear;
        public override float TravelSpeed => 8f;

        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 36;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.timeLeft = 90;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.ownerHitCheck = true;
            Projectile.hide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 2;
            Projectile.alpha = 180;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 drawPosition = Projectile.Center + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition;
            Texture2D texture = ModContent.Request<Texture2D>(Projectile.spriteDirection == -1 ? Texture + "Alt" : Texture).Value;
            Vector2 origin = new(Projectile.spriteDirection == 1 ? texture.Width + 8f : -8f, -8f);
            Main.EntitySpriteDraw(texture, drawPosition, null, lightColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float angle = Projectile.rotation - MathHelper.PiOver4 * Math.Sign(Projectile.velocity.X) + (Projectile.spriteDirection == -1).ToInt() * MathHelper.Pi;
            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + angle.ToRotationVector2() * 35f,
                (TravelSpeed + 1f) * Projectile.scale, ref collisionPoint);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if ((target.damage <= 5 && !target.boss) || Projectile.owner != Main.myPlayer || target.SpawnedFromStatue)
                return;
            // 50 silver at most, not counting the stealth strike
            float money = MathHelper.Clamp((int)(target.value / Main.rand.NextFloat(15f, 35f)), 0f, 5000f);
            if (Projectile.Calamity().stealthStrike && Main.rand.NextBool(15))
                money += Item.buyPrice(0, Main.rand.Next(1, 4), Main.rand.Next(0, 100), Main.rand.Next(0, 100));
            DropCoins(target, ref money, 10000f, ItemID.GoldCoin, 3);
            DropCoins(target, ref money, 100f, ItemID.SilverCoin, 3);
            while (money > 0f)
            {
                int amount = (int)money;
                if (amount > 50 && Main.rand.NextBool(5))
                    amount /= Main.rand.Next(3) + 1;
                if (Main.rand.NextBool(5))
                    amount /= Main.rand.Next(4) + 1;
                amount = Math.Max(1, amount);
                money -= amount;
                Item.NewItem(target.GetSource_Loot(), target.Hitbox, ItemID.CopperCoin, amount);
            }
        }

        // Coins for a value: same random split as the 2.0.1.005 code
        private static void DropCoins(NPC target, ref float money, float unit, int coin, int divisor)
        {
            while (money > unit)
            {
                int amount = (int)(money / unit);
                if (amount > 50 && Main.rand.NextBool(5))
                    amount /= Main.rand.Next(divisor) + 1;
                if (Main.rand.NextBool(5))
                    amount /= Main.rand.Next(divisor) + 1;
                money -= unit * amount;
                if (amount > 0)
                    Item.NewItem(target.GetSource_Loot(), target.Hitbox, coin, amount);
            }
        }
    }

    /// <summary>
    /// Equanimity (EquanimityProj from 2.0.1.005, remade): fast-thrown disk that pierces everything and comes back when it hits a
    /// block or gets 600 px away; Confused 0.5 s. On the way out, each enemy hit releases 2 or 3 light shards (10%
    /// damage); on the way back, it sows homing dark shards (15%). Stealth strike: both kinds
    /// of shards every time. Sprites from 2.0.1.005.
    /// </summary>
    public class LegacyEquanimity : ModProjectile
    {
        private bool recall;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 36;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        private void Shard(int type, Vector2 velocity, float damageFactor) =>
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, type, (int)(Projectile.damage * damageFactor), 0f, Projectile.owner);

        private static Vector2 RandomShardVelocity() => new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f)).SafeNormalize(Vector2.UnitY) * 5f;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if ((owner.position - Projectile.position).Length() > 600f)
            {
                recall = true;
                Projectile.tileCollide = false;
            }
            Projectile.rotation += 0.4f * Projectile.direction;
            if (!recall)
                return;
            if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(10))
            {
                Vector2 velocity = RandomShardVelocity();
                Shard(ModContent.ProjectileType<LegacyEquanimityDarkShard>(), velocity, 0.15f);
                if (Projectile.Calamity().stealthStrike)
                    Shard(ModContent.ProjectileType<LegacyEquanimityLightShard>(), -velocity, 0.15f);
            }
            Vector2 toOwner = owner.position - Projectile.position;
            if (toOwner.Length() > 30f)
                Projectile.velocity = toOwner.SafeNormalize(Vector2.Zero) * 30f;
            else
                Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Confused, 30);
            if (recall || Projectile.owner != Main.myPlayer)
                return;
            int shards = Main.rand.Next(1, 3);
            for (int i = 0; i <= shards; i++)
            {
                Vector2 velocity = RandomShardVelocity();
                Shard(ModContent.ProjectileType<LegacyEquanimityLightShard>(), velocity, 0.1f);
                if (Projectile.Calamity().stealthStrike)
                    Shard(ModContent.ProjectileType<LegacyEquanimityDarkShard>(), -velocity, 0.1f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 3);
            return false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (recall)
                return false;
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            recall = true;
            Projectile.tileCollide = false;
            return false;
        }
    }

    /// <summary>Equanimity light shard (EquanimityLightShard from 2.0.1.005): falls back, pierces 3 enemies, 2 s.</summary>
    public class LegacyEquanimityLightShard : ModProjectile
    {
        protected virtual bool Homing => false;

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = Homing ? 1 : 3;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 120;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.1f;
            Projectile.rotation += 0.4f * Projectile.direction;
            if (Homing)
            {
                NPC target = Projectile.Center.ClosestNPCAt(999f);
                if (target != null)
                {
                    Projectile.velocity += (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero);
                    if (Projectile.velocity.Length() > 10f)
                        Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero) * 10f;
                }
            }
            if (Projectile.timeLeft < 51)
                Projectile.alpha += 5;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }
    }

    /// <summary>Equanimity dark shard (EquanimityDarkShard from 2.0.1.005): falls back while aiming at the nearest enemy, 2 s.</summary>
    public class LegacyEquanimityDarkShard : LegacyEquanimityLightShard
    {
        protected override bool Homing => true;
    }

    /// <summary>
    /// Profaned Partisan (ProfanedPartisanProj from 2.0.1.005, remade): fast spear (4 updates per frame) that pierces
    /// 5 enemies (page; 9 in the code) and explodes (80%) against a block or at the end; Holy Flames 3 s. Stealth strike:
    /// sows small Profaned Spears (40%) that travel with it. Weapon sprite from 2.0.1.005.
    /// </summary>
    public class LegacyProfanedPartisan : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 5;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 3;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
        }

        public override void AI()
        {
            if (Projectile.ai[0] < 0.4f)
                Projectile.ai[0] += 0.1f;
            else
                Projectile.tileCollide = true;
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi)
                + MathHelper.ToRadians(45f) * Projectile.spriteDirection;
            if (Projectile.spriteDirection == 1)
            {
                DrawOffsetX = -26;
                DrawOriginOffsetX = 13;
            }
            else
            {
                DrawOffsetX = 2;
                DrawOriginOffsetX = -13;
            }
            DrawOriginOffsetY = 2;
            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, (int)CalamityDusts.ProfanedFire, Projectile.velocity.X, Projectile.velocity.Y, 100, default, 1.1f);
                dust.position = Projectile.Center;
                dust.velocity = dust.velocity * 0.3f + Projectile.velocity * 0.85f;
            }
            Lighting.AddLight(Projectile.Center, 1f, 0.8f, 0.2f);
            if (Projectile.Calamity().stealthStrike && Projectile.timeLeft % 18 == 0 && Projectile.owner == Main.myPlayer)
            {
                Vector2 position = Projectile.Center + new Vector2(Main.rand.NextFloat(-15f, 15f), Main.rand.NextFloat(-15f, 15f));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, Projectile.velocity, ModContent.ProjectileType<LegacyProfanedPartisanSpear>(),
                    (int)(Projectile.damage * 0.4f), 1f, Projectile.owner);
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 20; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, (int)CalamityDusts.ProfanedFire, 0f, 0f, 50, default, 2.6f);
            SoundEngine.PlaySound(SoundID.Item45, Projectile.position);
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyPartisanExplosion>(),
                    (int)(Projectile.damage * 0.8f), 8f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
    }

    /// <summary>Profaned Partisan explosion (Calamity's PartisanExplosion, with the page's Holy Flames 3 s instead of 2 s).</summary>
    public class LegacyPartisanExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 100;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.friendly = true;
            Projectile.timeLeft = 10;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            for (int i = 0; i < 7; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, 33, 33, DustID.CopperCoin, Main.rand.NextFloat(-0.9f, 0.9f), Main.rand.NextFloat(-0.9f, 0.9f), 120, default, 2.6f);
                dust.position = Projectile.Center;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
    }

    /// <summary>
    /// Small Profaned Spear of the stealth strike (ProfanedPartisanSpear from 2.0.1.005, remade): travels with the spear, bounces
    /// off the first block or enemy, then aims at nearby enemies; Holy Flames 3 s. Calamity's sprite (unchanged).
    /// </summary>
    public class LegacyProfanedPartisanSpear : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/ProfanedPartisanSpear";
        private int timer;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.timeLeft = 600;
        }

        private void Rebound(Vector2 newVelocity)
        {
            if (Projectile.ai[1] == 1f)
                return;
            Projectile.velocity = newVelocity;
            Projectile.ai[1] = 1f;
            Projectile.ai[0] = 1f;
            Projectile.extraUpdates = 2;
            if (Projectile.timeLeft > 280)
                Projectile.timeLeft = 280;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Vector2 v = Projectile.velocity;
            if (v.X != oldVelocity.X)
                v.X = -oldVelocity.X;
            if (v.Y != oldVelocity.Y)
                v.Y = -oldVelocity.Y;
            Rebound(v);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
            Rebound(-Projectile.velocity);
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.ai[0] == 1f)
                timer++;
            if (timer >= 5)
                Projectile.penetrate = 1;
            if (timer >= 10)
                CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 300f, 7f, 20f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>
    /// Shard of Antumbra (AntumbraShardProjectile from 2.0.1.005, remade): consumable javelin that pierces everything, damage
    /// halved on each enemy hit, recovered one time in two. Stealth strike (150%): sows homing Empyrean
    /// stars (Calamity's Empyrean Stellar Detritus, 50%). Weapon sprite (unchanged).
    /// </summary>
    public class LegacyAntumbraShard : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/ShardofAntumbra";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.aiStyle = ProjAIStyleID.StickProjectile;
            AIType = ProjectileID.BoneJavelin;
            Projectile.timeLeft = 600;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(45f);
            if (Projectile.spriteDirection == -1)
                Projectile.rotation -= 1.57f;
            if (Main.rand.NextBool(3))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 62, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            if (Projectile.timeLeft % 12 == 0 && Projectile.owner == Main.myPlayer && Projectile.Calamity().stealthStrike)
            {
                Projectile star = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity * 0.25f,
                    ModContent.ProjectileType<CalamityMod.Projectiles.Typeless.EmpyreanStellarDetritus>(), (int)(Projectile.damage * 0.5), Projectile.knockBack, Projectile.owner);
                star.DamageType = ModContent.GetInstance<RogueDamageClass>();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(2))
                Item.NewItem(Projectile.GetSource_DropAsItem(), Projectile.Hitbox, ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.ShardofAntumbra>());
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.damage = Math.Max(1, Projectile.damage / 2);
            target.immune[Projectile.owner] = 2;
        }
    }

    /// <summary>
    /// Sealed Singularity (SealedSingularityProj from 2.0.1.005, remade): spinning flask, slows down after a little over
    /// 1 s and shatters (block, enemy or after 3 s) into a black hole and 3 falling shards (25%). Weapon sprite.
    /// </summary>
    public class LegacySealedSingularity : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/SealedSingularity";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] >= 70f)
                Projectile.velocity *= 0.96f;
            else
                Projectile.rotation += 0.3f * Projectile.direction;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            SoundEngine.PlaySound(SoundID.Shatter, Projectile.position);
            bool stealth = Projectile.Calamity().stealthStrike;
            Projectile hole = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacySingularityBlackhole>(),
                Projectile.damage, Projectile.knockBack, Projectile.owner, stealth ? -180f : 0f);
            hole.Center = Projectile.Center;
            hole.Calamity().stealthStrike = stealth;
            for (int i = 0; i < 3; i++)
            {
                Vector2 v = new(-Projectile.velocity.X * Main.rand.Next(40, 70) * 0.01f + Main.rand.Next(-20, 21) * 0.4f,
                    -Projectile.velocity.Y * Main.rand.Next(40, 70) * 0.01f + Main.rand.Next(-20, 21) * 0.4f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + v, v, ModContent.ProjectileType<LegacySingularityShard>(),
                    (int)(Projectile.damage * 0.25), 0f, Projectile.owner, i);
            }
        }
    }

    /// <summary>
    /// Sealed Singularity black hole (SealedSingularityBlackhole from 2.0.1.005, remade): 5 s (8 s on a stealth strike), then
    /// shrinks; pulls in enemies within 500 px (1000 px and 2.5 times stronger on a stealth strike); several black
    /// holes add up. Calamity's sprite (unchanged, 7 frames).
    /// </summary>
    public class LegacySingularityBlackhole : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/SealedSingularityBlackhole";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 7;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.tileCollide = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }

        public override void AI()
        {
            if (Projectile.timeLeft % 5 == 0)
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            bool stealth = Projectile.Calamity().stealthStrike;
            float maxDistance = stealth ? 1000f : 500f;
            float pull = stealth ? 0.25f : 0.1f;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile) || !Collision.CanHit(Projectile.Center, 1, 1, npc.Center, 1, 1))
                    continue;
                if (!CalamityMod.NPCs.CalamityGlobalNPC.ShouldAffectNPC(npc) && npc.type != ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.SuperDummyNPC>())
                    continue;
                if (Vector2.Distance(npc.Center, Projectile.Center) >= maxDistance + npc.width / 2 + npc.height / 2)
                    continue;
                npc.velocity.X += npc.position.X < Projectile.Center.X ? pull : -pull;
                npc.velocity.Y += npc.position.Y < Projectile.Center.Y ? pull : -pull;
            }
            if (++Projectile.ai[0] > 300f)
            {
                Projectile.scale *= 0.95f;
                Projectile.Opacity *= 0.95f;
                Projectile.height = (int)(Projectile.height * Projectile.scale);
                Projectile.width = (int)(Projectile.width * Projectile.scale);
            }
            if (Projectile.scale <= 0.05f)
                Projectile.Kill();
        }
    }

    /// <summary>Sealed Singularity shard (SealedSingularityGore from 2.0.1.005): falls back while spinning; three Calamity sprites.</summary>
    public class LegacySingularityShard : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/SealedSingularityGore";

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.width = Projectile.height = 25;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.rotation += 0.6f * Projectile.direction;
            Projectile.velocity.Y = Math.Min(16f, Projectile.velocity.Y + 0.27f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            for (int i = 0; i < 4; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 31, -Projectile.velocity.X * 0.15f, -Projectile.velocity.Y * 0.10f, 150, default, 0.9f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            string path = Projectile.ai[0] switch { 1f => Texture + "2", 2f => Texture + "3", _ => Texture };
            Texture2D texture = ModContent.Request<Texture2D>(path).Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>
    /// Phantasmal Ruin (PhantasmalRuinProj from 2.0.1.005, remade): ghost spear that ignores blocks and leaves, every
    /// 13 frames, a lost soul (25% damage); on a stealth strike, a clone of the spear instead (25%, faster).
    /// On impact: 4 phantasmal spirits (10%, each pair with a 50% chance) that come back toward the player
    /// if they move away, then hunt enemies (Calamity's PhantasmalSoul, unchanged). Weapon sprite from 2.0.1.005.
    /// </summary>
    public class LegacyPhantasmalRuin : ModProjectile
    {
        private const int Lifetime = 600;
        private const int FramesPerSubProjectile = 13;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 12;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Lifetime;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 3);
            return false;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            Dust d = Dust.NewDustDirect(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 175, Projectile.velocity.X * 0.25f, Projectile.velocity.Y * 0.25f, 0, default, 0.85f);
            d.noLight = true;
            Lighting.AddLight(Projectile.Center + Projectile.velocity * 0.1f, 0.4f, 0.7f, 0.9f);

            bool fire = (Lifetime - Projectile.timeLeft) % (Projectile.MaxUpdates * FramesPerSubProjectile) == 8;
            if (Projectile.owner == Main.myPlayer && fire)
            {
                bool stealth = Projectile.Calamity().stealthStrike;
                int type = stealth ? ModContent.ProjectileType<LegacyPhantasmalRuinGhost>() : ModContent.ProjectileType<LegacyLostSoul>();
                Vector2 velocity = stealth
                    ? (Projectile.velocity * 0.4f).RotatedBy(Main.rand.NextFloat(-0.04f, 0.04f))
                    : Projectile.velocity * 0.08f + Main.rand.NextVector2Circular(0.4f, 0.4f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, type, (int)(Projectile.damage * 0.25f),
                    Projectile.knockBack * (stealth ? 1f : 0.25f), Projectile.owner);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Burst();

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => Burst();

        private void Burst()
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            const int souls = 4;
            int type = ModContent.ProjectileType<CalamityMod.Projectiles.Rogue.PhantasmalSoul>();
            int damage = (int)(Projectile.damage * 0.1f);
            Vector2 velocity = (Vector2.UnitX * 5f).RotatedBy(Main.rand.NextFloat(-0.07f, 0.07f) + MathHelper.PiOver4);
            for (int i = 0; i < souls; i += 2)
            {
                // Each pair has its own pull back toward the player (ai[1] of PhantasmalSoul)
                float homing = Main.rand.NextFloat() + 0.5f;
                if (Main.rand.NextBool(2))
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, type, damage, 0f, Projectile.owner, 0f, homing);
                if (Main.rand.NextBool(2))
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, -velocity, type, damage, 0f, Projectile.owner, 0f, homing);
                velocity = velocity.RotatedBy(MathHelper.TwoPi / souls);
            }
        }
    }

    /// <summary>Translucent Phantasmal Ruin clone (PhantasmalRuinGhost from 2.0.1.005): fades in, hunts within 300 px, 4 s.</summary>
    public class LegacyPhantasmalRuinGhost : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            if (Projectile.timeLeft >= 207)
                Projectile.alpha += 6;
            CalamityUtils.HomeInOnNPC(Projectile, true, 300f, 12f, 40f);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(100, 200, 255, 100);

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 239)
                return false;
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>
    /// Phantasmal Ruin lost soul (LostSoulFriendly from 2.0.1.005): floats, hits nothing for 1/2 s, then hunts
    /// within 600 px; unlike the current one, it stops on blocks (video on the page). Calamity's sprite (unchanged).
    /// </summary>
    public class LegacyLostSoul : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/LostSoulFriendly";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.extraUpdates = 1;
            Projectile.alpha = 150;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override bool? CanHitNPC(NPC target) => Projectile.timeLeft < 210 && target.CanBeChasedBy(Projectile) ? null : false;

        public override void AI()
        {
            if (++Projectile.frameCounter > 8)
            {
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
                Projectile.frameCounter = 0;
            }
            Lighting.AddLight(Projectile.Center, 0.25f, 0.25f, 0.25f);
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi);
            if (Projectile.timeLeft < 210)
                CalamityUtils.HomeInOnNPC(Projectile, false, 600f, 12f, 20f);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i <= 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 175, 0f, 0f, 100, default, 1f);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(150, 150, 150, 150);

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>
    /// Supernova (SupernovaBomb from 2.0.1.005, remade): bomb that falls and explodes (block, enemy or after 200 frames):
    /// large animated explosion (full damage, ignores invincibility), 3 or 4 spikes (60%) and 6 homing
    /// energies (50%). Stealth strike: one energy (48%) every 8 frames in flight. Exo debuffs from 2.0.1.005 (page:
    /// Exo Freeze 0.5 s, Holy Flames 2 s, Frostburn 2.5 s, On Fire! 3 s). Weapon sprite from 2.0.1.005.
    /// </summary>
    public class LegacySupernovaBomb : ModProjectile
    {
        public static void ExoDebuffs(NPC target)
        {
            target.AddBuff(ModContent.BuffType<global::CalamityFandom.Content.Buffs.ExoFreeze>(), 30);
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
            target.AddBuff(BuffID.Frostburn, 150);
            target.AddBuff(BuffID.OnFire, 180);
        }

        public static void ExoDebuffs(Player target)
        {
            target.AddBuff(ModContent.BuffType<global::CalamityFandom.Content.Buffs.ExoFreeze>(), 30);
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
            target.AddBuff(BuffID.Frostburn, 150);
            target.AddBuff(BuffID.OnFire, 180);
        }

        public static int ExoDust() => Main.rand.NextBool(4) ? 269 : Main.rand.NextBool(2) ? 107 : 234;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 200;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (Main.rand.NextBool(6))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, ExoDust(), Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            Lighting.AddLight(Projectile.Center, Main.DiscoR * 0.5f / 255f, Main.DiscoG * 0.5f / 255f, Main.DiscoB * 0.5f / 255f);

            if (++Projectile.ai[0] > 10f)
            {
                Projectile.ai[0] = 10f;
                if (Projectile.velocity.Y == 0f && Projectile.velocity.X != 0f)
                {
                    Projectile.velocity.X *= 0.97f;
                    if (Math.Abs(Projectile.velocity.X) < 0.01f)
                    {
                        Projectile.velocity.X = 0f;
                        Projectile.netUpdate = true;
                    }
                }
                Projectile.velocity.Y += 0.2f;
            }
            Projectile.rotation += Projectile.velocity.X * 0.1f;

            if (Projectile.Calamity().stealthStrike && Projectile.timeLeft % 8 == 0 && Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.UnitY * 2f, ModContent.ProjectileType<LegacySupernovaEnergy>(),
                    (int)(Projectile.damage * 0.48f), Projectile.knockBack, Projectile.owner);
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 128;
            Projectile.Center = Projectile.position;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Projectile.owner == Main.myPlayer)
            {
                var source = Projectile.GetSource_FromThis();
                Projectile.NewProjectile(source, Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacySupernovaBoom>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                int spikes = Main.rand.Next(3, 5);
                for (int i = 0; i < spikes; i++)
                    Projectile.NewProjectile(source, Projectile.Center, CalamityUtils.RandomVelocity(100f, 70f, 100f), ModContent.ProjectileType<LegacySupernovaSpike>(), (int)(Projectile.damage * 0.6f), 0f, Projectile.owner);
                // 3 pairs of opposite energies (same angle spread as the original code)
                float spread = MathHelper.Pi / 3f;
                double startAngle = Math.Atan2(Projectile.velocity.X, Projectile.velocity.Y) - spread / 2;
                double deltaAngle = spread / 6f;
                for (int i = 0; i < 3; i++)
                {
                    double angle = startAngle + deltaAngle * (i + i * i) / 2f + 32f * i;
                    Vector2 velocity = new Vector2((float)Math.Sin(angle), (float)Math.Cos(angle)) * 2f;
                    int energy = ModContent.ProjectileType<LegacySupernovaEnergy>();
                    Projectile.NewProjectile(source, Projectile.Center, velocity, energy, (int)(Projectile.damage * 0.5f), Projectile.knockBack, Projectile.owner);
                    Projectile.NewProjectile(source, Projectile.Center, -velocity, energy, (int)(Projectile.damage * 0.5f), Projectile.knockBack, Projectile.owner);
                }
            }
            for (int i = 0; i < 5; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, ExoDust(), 0f, 0f, 100, default, 2f);
                d.velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 9; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 3f);
                d.noGravity = true;
                d.velocity *= 5f;
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 2f).velocity *= 2f;
            }
            if (Main.netMode != NetmodeID.Server)
            {
                Vector2 goreSource = Projectile.Center - new Vector2(24f);
                for (int i = 0; i < 3; i++)
                {
                    float speed = i == 0 ? 0.33f : i == 1 ? 0.66f : 1f;
                    for (int corner = 0; corner < 4; corner++)
                    {
                        Gore gore = Gore.NewGoreDirect(Projectile.GetSource_Death(), goreSource, default, Main.rand.Next(61, 64));
                        gore.velocity *= speed;
                        gore.velocity += new Vector2(corner % 2 == 0 ? 1f : -1f, corner < 2 ? 1f : -1f);
                    }
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ExoDebuffs(target);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => ExoDebuffs(target);

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>Supernova explosion (SupernovaBoom from 2.0.1.005): 20 frames (5 × 4), 204.5 px radius, hits 5 times. Old sprite.</summary>
    public class LegacySupernovaBoom : ModProjectile
    {
        private const int HorizontalFrames = 5;
        private const int VerticalFrames = 4;
        private const int FrameLength = 4;
        private const float Radius = 204.5f;

        public override void SetDefaults()
        {
            Projectile.width = 408;
            Projectile.height = 410;
            Projectile.scale = 2f;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = FrameLength * HorizontalFrames * VerticalFrames / 5;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        // ai[0] = image (colonne * 4 + ligne)
        public override void AI()
        {
            if (++Projectile.frameCounter % FrameLength == FrameLength - 1 && ++Projectile.ai[0] >= HorizontalFrames * VerticalFrames)
                Projectile.Kill();
            Lighting.AddLight(Projectile.Center, Main.DiscoR * 0.5f / 255f, Main.DiscoG * 0.5f / 255f, Main.DiscoB * 0.5f / 255f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CalamityUtils.CircularHitboxCollision(Projectile.Center, Radius, targetHitbox);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int width = texture.Width / HorizontalFrames;
            int height = texture.Height / VerticalFrames;
            int frame = (int)Projectile.ai[0];
            Rectangle source = new Rectangle(frame / VerticalFrames * width, frame % VerticalFrames * height, width, height);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), source, Color.White, Projectile.rotation,
                new Vector2(width / 2f, height / 2f), Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => LegacySupernovaBomb.ExoDebuffs(target);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => LegacySupernovaBomb.ExoDebuffs(target);
    }

    /// <summary>
    /// Supernova energy (SupernovaHoming from 2.0.1.005, removed): slows down for 1.5 s without dealing damage, then rushes at
    /// a visible enemy within 500 px, or disappears if there is none. Invisible (dust trail).
    /// </summary>
    public class LegacySupernovaEnergy : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (++Projectile.ai[0] % 2 == 0)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width - 28, Projectile.height - 28, LegacySupernovaBomb.ExoDust(), 0f, 0f, 100, default, 1.5f);
                d.noGravity = true;
                d.velocity = d.velocity * 0.1f + Projectile.velocity * 0.5f;
            }
            if (Projectile.ai[0] < 90)
                Projectile.velocity *= 0.98f;
            else
            {
                Projectile.extraUpdates = 1;
                NPC target = null;
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.CanBeChasedBy(Projectile) && Vector2.Distance(npc.Center, Projectile.Center) < 500f + npc.width / 2f + npc.height / 2f
                        && Collision.CanHit(Projectile.Center, 1, 1, npc.Center, 1, 1))
                    {
                        target = npc;
                        break;
                    }
                }
                if (target == null)
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.velocity = (Projectile.velocity * 20f + Projectile.SafeDirectionTo(target.Center, Vector2.UnitY) * 12f) / 21f;
            }
            Projectile.rotation += 0.25f;
        }

        public override bool? CanDamage() => Projectile.ai[0] >= 90 ? null : false;

        public override void OnKill(int timeLeft)
        {
            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitY) * new Vector2(12f, 24f) * 0.75f;
            for (int i = 0; i < 36; i++)
            {
                Vector2 offset = direction.RotatedBy((i - 17) * MathHelper.TwoPi / 36f);
                Dust d = Dust.NewDustDirect(Projectile.Center + offset * 2f, 0, 0, 234, offset.X * 0.5f, offset.Y * 0.5f, 100, default, 0.75f);
                d.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => LegacySupernovaBomb.ExoDebuffs(target);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => LegacySupernovaBomb.ExoDebuffs(target);
    }

    /// <summary>
    /// Supernova spike (SupernovaSpike from 2.0.1.005, removed): nail (Nail AI) that pierces 3 enemies, in the colors
    /// of the rainbow. Sprite of the Ballistic Poison Bomb (unchanged).
    /// </summary>
    public class LegacySupernovaSpike : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/BallisticPoisonBombSpike";

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.alpha = 255;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 3;
            Projectile.extraUpdates = 2;
            Projectile.aiStyle = ProjAIStyleID.Nail;
            AIType = ProjectileID.NailFriendly;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        private Color CurrentColor => Main.hslToRgb((Projectile.localAI[0] / 6f + Projectile.localAI[1] * 0.004f) % 1f, 1f, 0.5f);

        public override void AI()
        {
            if (Projectile.localAI[1] == 0f)
                Projectile.localAI[0] = Main.rand.Next(6);
            Projectile.alpha = Math.Max(0, Projectile.alpha - 10);
            if (++Projectile.localAI[1] > 4f)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, LegacySupernovaBomb.ExoDust(), 0f, 0f, 100, default, 0.75f);
                d.noGravity = true;
                d.velocity = Vector2.Zero;
            }
            Lighting.AddLight(Projectile.Center, 0.1f * Vector3.One + 0.05f * CurrentColor.ToVector3());
        }

        public override Color? GetAlpha(Color lightColor) => CurrentColor * Projectile.Opacity;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => LegacySupernovaBomb.ExoDebuffs(target);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => LegacySupernovaBomb.ExoDebuffs(target);

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.Center - new Vector2(16f), 32, 32, LegacySupernovaBomb.ExoDust(), 0f, 0f, 100, default, 1.2f);
                d.velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
                Dust fire = Dust.NewDustDirect(Projectile.Center - new Vector2(16f), 32, 32, DustID.Torch, 0f, 0f, 100, new Color(Main.DiscoR, 203, 103), 1.7f);
                fire.noGravity = true;
                fire.velocity *= 5f;
                Dust.NewDustDirect(Projectile.Center - new Vector2(16f), 32, 32, DustID.Torch, 0f, 0f, 100, new Color(Main.DiscoR, 203, 103), 1f).velocity *= 2f;
            }
        }
    }

    /// <summary>
    /// Eclipse's Fall (EclipsesFallMain from 2.0.1.005, remade): fast javelin that pierces everything (enemies and blocks); each
    /// hit drops 3 to 5 small spears from the sky (32 to 56% damage, 70 to 100% knockback). Weapon sprite from 2.0.1.005.
    /// </summary>
    public class LegacyEclipsesFall : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.extraUpdates = 1;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (Main.rand.NextBool(8))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 138, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => SpawnSpears(target.Center);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => SpawnSpears(target.Center);

        private void SpawnSpears(Vector2 targetPos)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            int spears = Main.rand.Next(3, 6);
            for (int i = 0; i < spears; i++)
            {
                float damage = 0.08f * Main.rand.NextFloat(4f, 7f);
                float knockback = 0.1f * Main.rand.NextFloat(7f, 10f);
                CalamityUtils.ProjectileRain(Projectile.GetSource_FromThis(), targetPos, 400f, 100f, 500f, 800f, 29f, ModContent.ProjectileType<LegacyEclipsesSmall>(),
                    (int)(Projectile.damage * damage), Projectile.knockBack * knockback, Projectile.owner);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>
    /// Eclipse's Fall stealth strike (EclipsesStealth from 2.0.1.005, removed): sticks into the first enemy hit
    /// for 10 s (without hitting it again) and drops 1, then 2 spears (22%, knockback 3) every 8 to 13 frames.
    /// </summary>
    public class LegacyEclipsesStealth : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/Rogue/LegacyEclipsesFall";

        private bool spawnTwoSpears = true;
        private bool changedTimeLeft;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 25;
            Projectile.height = 25;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 0f)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
                if (Main.rand.NextBool(8))
                    Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 138, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            }
            else
            {
                if (!changedTimeLeft)
                {
                    Projectile.timeLeft = 600;
                    changedTimeLeft = true;
                }
                if (Projectile.owner == Main.myPlayer && --Projectile.localAI[1] <= 0f)
                {
                    Projectile.localAI[1] = Main.rand.Next(8, 14);
                    int spears = spawnTwoSpears ? 2 : 1;
                    spawnTwoSpears = !spawnTwoSpears;
                    for (int i = 0; i < spears; i++)
                        CalamityUtils.ProjectileRain(Projectile.GetSource_FromThis(), Projectile.Center, 400f, 100f, 500f, 800f, 29f, ModContent.ProjectileType<LegacyEclipsesSmall>(),
                            (int)(Projectile.damage * 0.22f), 3f, Projectile.owner);
                }
            }
            Projectiles.Ranged.LegacySticky.StickyProjAI(Projectile, 10);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => Projectiles.Ranged.LegacySticky.ModifyHitNPCSticky(Projectile, 1);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
                targetHitbox.Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
            return null;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override bool? CanHitNPC(NPC target) => Projectile.ai[0] == 1f ? false : null;

        public override bool CanHitPvp(Player target) => Projectile.ai[0] != 1f;
    }

    /// <summary>
    /// Eclipse's Fall small spear (EclipsesSmol from 2.0.1.005, removed): falls from the sky, briefly aims at an enemy within
    /// 200 px if it is not hidden behind blocks (page and video), explodes at the end. Old sprite.
    /// </summary>
    public class LegacyEclipsesSmall : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 150;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            CalamityUtils.HomeInOnNPC(Projectile, false, 200f, 12f, 20f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 138, 0f, 0f, 100, default, 1.2f);
                d.velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 3; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 138, 0f, 0f, 100, default, 1.7f);
                d.noGravity = true;
                d.velocity *= 5f;
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 138, 0f, 0f, 100, default, 1f).velocity *= 2f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>
    /// Dynamic Pursuer (DynamicPursuerProjectile from 2.0.1.005, tweaked since: speeds, fire rates, bolt damage,
    /// lasers during ricochets): fast disk that comes back on the first hit, on a block or after 45 updates, while
    /// speeding up; on the way back, a bolt (25%, nearest target within 30 blocks) every 300 px traveled. Stealth strike:
    /// ricochets toward the nearest enemy (62.5 blocks) while firing bolts, plasma explosion on the 4th hit, then two
    /// random lasers (30%) with the bolts on the way back. Calamity's bolts and lasers (the area of effect of the
    /// 2.0.1.005 bolts is restored by <see cref="LegacyDynamicPursuerBolts"/>). Calamity's sprite and glowmask (unchanged).
    /// </summary>
    public class LegacyDynamicPursuer : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/DynamicPursuerProjectile";

        private const float MaxTargetSearchDistance = 480f;
        private float electricCharge;
        private float laserCharge;
        private bool ricochet;
        private NPC nextTarget;
        private int glowmaskFrame;

        private bool ReturningToPlayer
        {
            get => Projectile.ai[0] == 1f;
            set => Projectile.ai[0] = value ? 1f : 0f;
        }

        private ref float Time => ref Projectile.ai[1];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Color.Blue.ToVector3());
            Player player = Main.player[Projectile.owner];
            if (++Projectile.frameCounter > 8)
            {
                glowmaskFrame = (glowmaskFrame + 1) % 9;
                Projectile.frameCounter = 0;
            }
            Time++;
            if (!ReturningToPlayer)
            {
                if (Time >= 45f && !ricochet)
                {
                    ReturningToPlayer = true;
                    Projectile.tileCollide = false;
                    Projectile.netUpdate = true;
                }
                else if (ricochet)
                {
                    if (nextTarget != null && nextTarget.active)
                        Projectile.velocity = (float)Math.Pow(Math.E, Time / 100) * (nextTarget.Center - Projectile.Center).SafeNormalize(Vector2.One);
                    electricCharge += Projectile.velocity.Length();
                    if (electricCharge >= 300f)
                    {
                        electricCharge -= 300f;
                        FireElectricity((int)(Projectile.damage * 0.25f));
                    }
                }
            }
            else
            {
                float distance = Projectile.Distance(player.Center);
                if (distance > 3000f)
                {
                    Projectile.Kill();
                    return;
                }
                float maxSpeed = (float)Math.Pow(Math.E, Time / (Projectile.Calamity().stealthStrike ? 125f : 175f));
                Vector2 ideal = (player.Center - Projectile.Center) / Math.Max(distance, 1f) * maxSpeed;
                float acceleration = (float)Math.Pow(Math.E, Time / 300);
                Projectile.velocity.X += Math.Sign(ideal.X - Projectile.velocity.X) * acceleration;
                Projectile.velocity.Y += Math.Sign(ideal.Y - Projectile.velocity.Y) * acceleration;
                electricCharge += Projectile.velocity.Length();
                laserCharge = electricCharge;
                if (electricCharge >= 300f)
                {
                    electricCharge -= 300f;
                    FireElectricity((int)(Projectile.damage * 0.25f));
                }
                if (Projectile.Calamity().stealthStrike && laserCharge >= 300f)
                {
                    laserCharge -= 300f;
                    Projectile.velocity = Vector2.Zero;
                    FireLasers((int)(Projectile.damage * 0.3f));
                }
                if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(player.Hitbox))
                    Projectile.Kill();
            }
            Projectile.rotation += 0.25f;
        }

        private void FireElectricity(int damage)
        {
            if (Main.myPlayer != Projectile.owner)
                return;
            NPC target = Projectile.Center.ClosestNPCAt(MaxTargetSearchDistance);
            if (target == null)
                return;
            Vector2 gem = (Vector2.UnitY * -12f).RotatedBy(Projectile.rotation);
            Vector2 initialVelocity = Projectile.SafeDirectionTo(target.Center) * 2f;
            if (Main.rand.NextBool(2))
                initialVelocity = initialVelocity.RotatedByRandom(0.4f);
            Projectile bolt = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center + gem, Projectile.SafeDirectionTo(target.Center) * 3f,
                ModContent.ProjectileType<CalamityMod.Projectiles.Rogue.DynamicPursuerElectricity>(), damage, Projectile.knockBack, Projectile.owner, initialVelocity.ToRotation(), Main.rand.Next(100));
            bolt.GetGlobalProjectile<LegacyDynamicPursuerBolts>().Legacy = true;
        }

        private void FireLasers(int damage)
        {
            if (Main.myPlayer != Projectile.owner)
                return;
            int type = ModContent.ProjectileType<CalamityMod.Projectiles.Rogue.DynamicPursuerLaser>();
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 direction = new Vector2(Main.rand.Next(-10, 10), Main.rand.Next(-10, 10));
                SoundEngine.PlaySound(SoundID.Item12 with { Volume = SoundID.Item12.Volume * 0.4f }, Projectile.Center);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + new Vector2(27 * side, 7).RotatedBy(Projectile.rotation), direction * 3f, type, damage, Projectile.knockBack, Projectile.owner);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            bool stealth = Projectile.Calamity().stealthStrike;
            if ((stealth && Projectile.numHits == 4 || !stealth) && !ReturningToPlayer)
            {
                if (stealth && Projectile.numHits == 4)
                {
                    if (Main.myPlayer == Projectile.owner)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CalamityMod.Projectiles.DraedonsArsenal.MassivePlasmaExplosion>(),
                            Projectile.damage, Projectile.knockBack * 2f, Projectile.owner);
                    if (!Main.dedServ)
                    {
                        for (int i = 0; i < 220; i++)
                        {
                            int type = Main.rand.NextBool(2) ? 261 : 107;
                            Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(10f, 10f), type);
                            dust.scale = Main.rand.NextFloat(1.6f, 2.2f);
                            dust.velocity = Main.rand.NextVector2CircularEdge(75f, 75f) * (type == 261 ? 1.5f : 1f);
                            dust.noGravity = true;
                        }
                    }
                }
                ReturningToPlayer = true;
                ricochet = false;
                return;
            }
            // Ricochet toward the nearest enemy (other than the current target) within 1000 px
            ricochet = true;
            nextTarget = null;
            float closest = 1000f;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.whoAmI == target.whoAmI || !npc.CanBeChasedBy(Projectile))
                    continue;
                float d = Projectile.Distance(npc.Center);
                if (d < closest)
                {
                    closest = d;
                    nextTarget = npc;
                }
            }
            if (nextTarget == null)
                ReturningToPlayer = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            ReturningToPlayer = true;
            Projectile.tileCollide = false;
            Projectile.netUpdate = true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, ProjectileID.Sets.TrailCacheLength[Type]);
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Texture2D glowmask = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Rogue/DynamicPursuerProjectileGlowmask").Value;
            Rectangle frame = glowmask.Frame(1, 9, 0, glowmaskFrame);
            Vector2 origin = frame.Size() / 2f;
            Vector2 drawPosition = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(glowmask, drawPosition, frame, Color.White, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>
    /// Dynamic Pursuer bolts fired by <see cref="LegacyDynamicPursuer"/>: in 2.0.1.005 they hit everything around
    /// them (60 px area) as they disappeared (page: "small area of effect"); the current bolt no longer does.
    /// </summary>
    public class LegacyDynamicPursuerBolts : GlobalProjectile
    {
        public bool Legacy;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
            entity.type == ModContent.ProjectileType<CalamityMod.Projectiles.Rogue.DynamicPursuerElectricity>();

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            if (!Legacy || projectile.owner != Main.myPlayer)
                return;
            projectile.ExpandHitboxBy(60);
            projectile.maxPenetrate = projectile.penetrate = -1;
            projectile.usesLocalNPCImmunity = true;
            projectile.localNPCHitCooldown = 10;
            projectile.Damage();
        }
    }
}
