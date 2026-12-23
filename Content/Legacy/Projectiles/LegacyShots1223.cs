// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.Projectiles.Rogue;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using CalamityMod.Projectiles.BaseProjectiles;
using CalamityMod.Projectiles.Rogue;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles
{
    /// <summary>Verium Bullet: pierces once, then homes in on the enemy it just hit; the second hit deals half damage.</summary>
    public class LegacyVeriumBullet : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/Ranged/LegacyVeriumBullet";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(1f, 1f, 1f, 0f);

        public override bool PreAI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.spriteDirection = Projectile.direction;
            if (++Projectile.localAI[0] > 4f && Main.rand.NextBool())
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, 1, 1, DustID.PurpleTorch, 0f, 0f, 0, default, 0.5f);
                dust.velocity = Vector2.Zero;
                dust.noGravity = true;
            }
            if (Projectile.localAI[1] == 0f)
                Projectile.localAI[1] = Projectile.velocity.Length();
            // ai[0]: time before the bullet can hit again
            if (Projectile.ai[0] > 0f)
                Projectile.ai[0]--;
            if (Projectile.penetrate != 1 || Projectile.ai[0] > 0f)
                return true;

            NPC target = Main.npc[(int)Projectile.ai[1]];
            if (!Reachable(target))
                target = Projectile.Center.ClosestNPCAt(300f);
            if (target != null && Reachable(target))
                Projectile.velocity = (Projectile.velocity * 15f + Projectile.SafeDirectionTo(target.Center, Vector2.UnitY) * Projectile.localAI[1]) / 16f;
            return false;
        }

        private bool Reachable(NPC npc) => npc.CanBeChasedBy(Projectile)
            && Projectile.WithinRange(npc.Center, 300f + (npc.width + npc.height) / 2f) && Collision.CanHit(Projectile.Center, 1, 1, npc.Center, 1, 1);

        public override bool? CanHitNPC(NPC target) => Projectile.ai[0] > 0f ? false : null;

        public override bool CanHitPvp(Player target) => Projectile.ai[0] <= 0f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.ai[0] = 10f;
            Projectile.damage /= 2;
            Projectile.ai[1] = target.whoAmI;
            Projectile.netUpdate = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesFromEdge(Projectile, 0, lightColor);
            return false;
        }
    }

    /// <summary>Napalm Arrow: explodes into three lingering flames (30% damage) that set enemies on fire.</summary>
    public class LegacyNapalmArrow : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Ammo/CinderArrow";

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.arrow = true;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            if (Main.rand.NextBool(5))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.Torch, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(32);
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            for (int i = 0; i < 25; i++)
            {
                Dust fire = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, i % 2 == 0 ? 3f : 2f);
                fire.noGravity = i % 2 == 0;
                fire.velocity *= i % 2 == 0 ? 5f : 2.5f;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = 0; i < 3; i++)
            {
                Projectile flame = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, CalamityUtils.RandomVelocity(100f, 70f, 100f, 0.1f),
                    ModContent.ProjectileType<LegacyNapalmFlame>(), (int)(Projectile.damage * 0.3), 0f, Projectile.owner);
                flame.netUpdate = true;
            }
        }
    }

    /// <summary>Flame of the Napalm Arrow (the one of the Totality Breakers): three hits, On Fire! for 3 to 6 seconds (page).</summary>
    public class LegacyNapalmFlame : TotalityFire
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/TotalityFire";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 3;
            Projectile.usesLocalNPCImmunity = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, Main.rand.Next(180, 361));

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, Main.rand.Next(180, 361));
    }

    /// <summary>
    /// Terra Disk: comes back after 45 frames or after its first enemy; six smaller disks while an enemy is near. Stealth strike: comes back after
    /// 90 frames or five hits, and smaller disks orbit around it all along.
    /// </summary>
    public class LegacyTerraDisk : LegacyRogueBoomerang
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/SamsaraSlicer";
        protected override int Lifetime => 180;
        protected override int ReboundTime => 45;
        protected override float ReturnSpeed => 16f;
        protected override float ReturnAcceleration => 1.4f;

        private bool Stealth => Projectile.Calamity().stealthStrike;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 46;
            Projectile.height = 46;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            // Twice as long for a stealth strike: the base class counts from Lifetime
            if (Stealth && Projectile.localAI[0] == 0f)
                Projectile.timeLeft += ReboundTime;
            Projectile.localAI[0]++;
            base.AI();
            if (Projectile.ai[0] == 1f)
                Projectile.extraUpdates = 1;

            Lighting.AddLight(Projectile.Center, 0f, 0.75f, 0f);
            if (Main.rand.NextBool(5))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.TerraBlade, Projectile.velocity.X, Projectile.velocity.Y);
            if (Projectile.owner != Main.myPlayer)
                return;

            int small = ModContent.ProjectileType<LegacySmallTerraDisk>();
            if (Stealth && Projectile.localAI[0] % 8f == 0f)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, small, Projectile.damage / 4,
                    Projectile.knockBack / 4f, Projectile.owner, Projectile.identity + 1, Main.rand.NextFloat(0.05f, 0.1f));
            if (Main.player[Projectile.owner].miscCounter % 50 == 0 && Projectile.numUpdates == -1 && EnemyNear())
            {
                float start = Projectile.velocity.ToRotation() - MathHelper.ToRadians(30f);
                for (int i = 0; i < 6; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (start + MathHelper.TwoPi / 6f * i).ToRotationVector2() * 5f, small,
                        Projectile.damage / 4, Projectile.knockBack / 4f, Projectile.owner);
            }
        }

        private bool EnemyNear()
        {
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy(Projectile) && Projectile.WithinRange(npc.Center, 300f + (npc.width + npc.height) / 2f)
                    && Collision.CanHit(Projectile.Center, 1, 1, npc.Center, 1, 1))
                    return true;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Stealth || ++Projectile.localAI[1] > 4f)
                Projectile.ai[0] = 1f;
        }
    }

    /// <summary>Smaller disk of the Terra Disk: a boomerang of its own, or (ai[0]: identity + 1 of the disk) an orbit around the stealth strike.</summary>
    public class LegacySmallTerraDisk : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/Rogue/LegacySmallTerraDisk";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.alpha = 75;
            Projectile.ignoreWater = true;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 8;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.rotation += 0.4f * (Projectile.direction == 0 ? 1 : Projectile.direction);
            Lighting.AddLight(Projectile.Center, 0f, 0.75f, 0f);
            if (Main.rand.NextBool(5))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustID.TerraBlade, Projectile.velocity.X, Projectile.velocity.Y);

            if (Projectile.ai[0] <= 0f)
            {
                // Goes out, then comes back towards the player
                if (++Projectile.localAI[0] < 25f)
                    return;
                Vector2 wanted = Projectile.SafeDirectionTo(Main.player[Projectile.owner].Center) * 14f;
                Projectile.velocity.X = LegacyRogueBoomerang.Approach(Projectile.velocity.X, wanted.X, 0.6f);
                Projectile.velocity.Y = LegacyRogueBoomerang.Approach(Projectile.velocity.Y, wanted.Y, 0.6f);
                return;
            }

            if (Projectile.localAI[0]++ == 0f)
                Projectile.timeLeft = 120;
            foreach (Projectile disk in Main.ActiveProjectiles)
            {
                if (disk.owner != Projectile.owner || disk.identity != (int)Projectile.ai[0] - 1 || disk.type != ModContent.ProjectileType<LegacyTerraDisk>())
                    continue;
                Projectile.Center = disk.Center + new Vector2(80f, 0f).RotatedBy(Projectile.localAI[1]);
                Projectile.localAI[1] += Projectile.ai[1];
                Projectile.velocity = Vector2.Zero;
                return;
            }
            Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }
    }

    /// <summary>Beam of the Terra Ray: hits several times, and gives one to three energy bolts per hit depending on the distance.</summary>
    public class LegacyTerraBeam : BaseLaserbeamProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        public override float MaxScale => 1f;
        public override float MaxLaserLength => 1200f;
        public override float Lifetime => 30f;
        public override Color LightCastColor => Color.White;
        public override Texture2D LaserBeginTexture => Laser("Start");
        public override Texture2D LaserMiddleTexture => Laser("Mid");
        public override Texture2D LaserEndTexture => Laser("End");

        private static Texture2D Laser(string part) => ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/Lasers/UltimaRay" + part, AssetRequestMode.ImmediateLoad).Value;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 10;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
            Projectile.tileCollide = false;
            Projectile.timeLeft = (int)Lifetime;
        }

        public override void ExtraBehavior()
        {
            if (Projectile.localAI[1] > 0f)
                Projectile.localAI[1]--;
            if (Main.dedServ || Time != 5f)
                return;
            // Six-pointed star and circle of terra dust
            for (int i = 0; i < 72; i++)
            {
                float along = i % 12 / 12f;
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.TerraBlade, (MathHelper.TwoPi * (i / 12) / 6f).ToRotationVector2() * MathHelper.Lerp(1f, 7f, along));
                dust.color = Color.Lerp(Color.White, Color.YellowGreen, along);
                dust.scale = MathHelper.Lerp(1.6f, 0.85f, along);
                dust.noGravity = true;
            }
            for (int i = 0; i < 42; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.TerraBlade, (MathHelper.TwoPi * i / 42f).ToRotationVector2() * 6f);
                dust.scale = 1.1f;
                dust.noGravity = true;
            }
        }

        public override void DetermineScale() => Projectile.scale = Projectile.timeLeft / Lifetime * MaxScale;

        public override bool PreDraw(ref Color lightColor)
        {
            DrawBeamWithColor(Color.Lime * 1.1f, Projectile.scale);
            DrawBeamWithColor(Color.Yellow * 1.1f, Projectile.scale * 0.5f);
            return false;
        }

        /// <summary>One bolt near the player, up to three far away (page).</summary>
        public static int Bolts(float distance, float length) => Math.Min(3, (int)MathHelper.Lerp(1f, 4f, MathHelper.Clamp(distance / length * 1.4f, 0f, 1f)));

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.localAI[1] > 0f || Projectile.owner != Main.myPlayer)
                return;
            Projectile.localAI[1] = 3f;
            int bolts = Bolts(Projectile.Distance(target.Center), MaxLaserLength);
            for (int i = 0; i < bolts; i++)
            {
                Vector2 position;
                int tries = 0;
                do
                    position = target.Center + Main.rand.NextVector2CircularEdge(target.width * 0.5f + 40f, target.height * 0.5f + 40f);
                while (Collision.SolidCollision(position, 4, 4) && ++tries < 10);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, Main.rand.NextVector2CircularEdge(6f, 6f), ModContent.ProjectileType<LegacyTerraBolt>(),
                    (int)(Projectile.damage * 0.6), Projectile.knockBack, Projectile.owner);
            }
        }
    }

    /// <summary>Homing energy bolt of the Terra Ray.</summary>
    public class LegacyTerraBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.timeLeft = 60;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override void AI()
        {
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.Center, 1, 1, DustID.TerraBlade, 0f, 0f, 0, default, 0.42f);
                dust.velocity *= 0.1f;
            }
            CalamityUtils.HomeInOnNPC(Projectile, false, 500f, 15f, 20f);
        }
    }

    /// <summary>Tentacle of the Tome of Fates: curves (ai[0], ai[1]) and thins out, like the Shadowflame Hex Doll's.</summary>
    public class LegacyCosmicTentacle : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected virtual int DustType => DustID.PurpleTorch;

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.penetrate = 5;
            Projectile.MaxUpdates = 3;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override void AI()
        {
            Projectile.localAI[1]++;
            Vector2 center = Projectile.Center;
            Projectile.scale = 1f - Projectile.localAI[0];
            Projectile.width = Projectile.height = Math.Max(2, (int)(20f * Projectile.scale));
            Projectile.Center = center;
            Projectile.localAI[0] += Projectile.localAI[0] < 0.1f ? 0.01f : 0.025f;
            if (Projectile.localAI[0] >= 0.95f)
            {
                Projectile.Kill();
                return;
            }
            Projectile.velocity += new Vector2(Projectile.ai[0], Projectile.ai[1]) * 1.5f;
            if (Projectile.velocity.Length() > 16f)
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 16f;
            Projectile.ai[0] *= 1.05f;
            Projectile.ai[1] *= 1.05f;
            if (Projectile.scale >= 1f || Projectile.localAI[1] <= 5f)
                return;
            for (int i = 0; i < Projectile.scale * 10f; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, Projectile.velocity.X, Projectile.velocity.Y, 100, default, 1.1f);
                dust.position = (dust.position + Projectile.Center) / 2f;
                dust.noGravity = true;
                dust.velocity = dust.velocity * 0.1f - Projectile.velocity * (1.3f - Projectile.scale);
                dust.fadeIn = 100 + Projectile.owner;
                dust.scale += Projectile.scale * 0.75f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.immune[Projectile.owner] = 5;
    }

    /// <summary>Brimstone tentacle of the Tome of Fates: Brimstone Flames for 3 seconds.</summary>
    public class LegacyBrimstoneTentacle : LegacyCosmicTentacle
    {
        protected override int DustType => (int)CalamityDusts.Brimstone;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180);
        }
    }

    /// <summary>Ball of the Metal Monstrosity: breaks into three spiky balls and three spikes; a stealth strike also throws spikes as it travels.</summary>
    public class LegacyMetalChunk : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/MetalMonstrosity";

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.11f, 16f);
            Projectile.rotation += 0.14f * Projectile.direction;
            if (!Projectile.Calamity().stealthStrike || ++Projectile.ai[0] < 10f)
                return;
            Projectile.ai[0] = 0f;
            Spike(Main.rand.NextVector2Square(-6f, 6f));
        }

        private void Spike(Vector2 velocity)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<MetalShard>(), (int)(Projectile.damage * 0.3), 0f, Projectile.owner);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCHit42, Projectile.Center);
            for (int i = 0; i < 15; i++)
                Dust.NewDust(Projectile.Center, 1, 1, DustID.Lead, 0f, 0f, 0, default, 1.1f);
            for (int i = 0; i < 3; i++)
            {
                Spike(-Vector2.UnitY.RotatedByRandom(MathHelper.PiOver4) * 3f);
                if (Projectile.owner != Main.myPlayer)
                    continue;
                Projectile ball = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver4) * 4.5f,
                    ProjectileID.SpikyBall, (int)(Projectile.damage * 0.3), 0f, Projectile.owner);
                ball.DamageType = ModContent.GetInstance<RogueDamageClass>();
                ball.timeLeft = 600;
                ball.usesLocalNPCImmunity = true;
                ball.localNPCHitCooldown = 20;
            }
        }
    }
}
