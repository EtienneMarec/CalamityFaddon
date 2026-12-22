using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Projectiles of the Astrageldon Slime (22/12). Only the fireball has a picture on the wiki (Astrageldon Laser.gif); the others
// use tinted Terraria images.

namespace CalamityFandom.Content.NPCs.AstrageldonSlime
{
    /// <summary>Base: hostile projectile that gives Astral Infection for 4 s, like the boss.</summary>
    public abstract class AstrageldonProjectile : ModProjectile
    {
        protected virtual Color Tint => new Color(230, 190, 255, 160);
        protected virtual int Size => 22;
        protected virtual int Time => 300;

        public override void SetDefaults()
        {
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Time;
            Projectile.width = Projectile.height = Size;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 4 * 60);

        protected void Animate(int ticks)
        {
            if (++Projectile.frameCounter < ticks)
                return;
            Projectile.frameCounter = 0;
            Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
        }

        /// <summary>The boss that shot it (ai0), or null.</summary>
        protected NPC Boss()
        {
            int i = (int)Projectile.ai[0];
            return i >= 0 && i < Main.maxNPCs && Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<AstrageldonSlime>() ? Main.npc[i] : null;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle src = tex.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, src, Tint * Projectile.Opacity, Projectile.rotation, src.Size() / 2f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Astrageldon Laser.gif: the fireball of both phases.</summary>
    public class AstrageldonFireball : AstrageldonProjectile
    {
        protected override Color Tint => new Color(255, 255, 255, 120);
        protected override int Size => 14;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

        public override void AI()
        {
            Animate(5);
            Projectile.scale = 1.4f;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.8f, 0.5f, 0.1f);
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.YellowStarDust, -Projectile.velocity * 0.2f, 0, default, 0.9f).noGravity = true;
        }
    }

    /// <summary>Star of the floral pattern: slows down, then speeds up again.</summary>
    public class AstrageldonStar : AstrageldonProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.HallowStar;

        public override void AI()
        {
            Projectile.velocity *= Projectile.timeLeft > 250 ? 0.975f : 1.018f;
            Projectile.rotation += 0.15f;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.7f);
        }
    }

    /// <summary>Wave that runs along the ground after a crush (ai0: reach, 1 = 40 blocks).</summary>
    public class AstrageldonShockwave : AstrageldonProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected override int Size => 48;
        protected override int Time => 71;

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
                Projectile.timeLeft = (int)(Time * Projectile.ai[0]);
            // Follows the ground, one block at a time
            if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height - 4))
                Projectile.position.Y -= 16f;
            else if (!Collision.SolidCollision(Projectile.position + new Vector2(0f, 16f), Projectile.width, Projectile.height, true))
                Projectile.position.Y += 12f;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.2f, 0.9f);
            for (int i = 0; i < 4; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, 0f, -4f, 0, default, 2.2f).noGravity = true;
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>Rock thrown by a crush when the life of the boss is low.</summary>
    public class AstrageldonRock : AstrageldonProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Meteor2;
        protected override Color Tint => new Color(210, 160, 255);

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 14f);
            Projectile.rotation += Projectile.velocity.X * 0.04f;
        }
    }

    /// <summary>Asteroid Belt: turns around the boss (ai0), start angle ai1; the circle opens to 28 blocks, then closes.</summary>
    public class AstrageldonAsteroid : AstrageldonProjectile
    {
        public const int Life = 300;
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Meteor1;
        protected override Color Tint => new Color(210, 160, 255);
        protected override int Size => 34;
        protected override int Time => Life;

        public override void AI()
        {
            NPC boss = Boss();
            if (boss == null)
            {
                Projectile.Kill();
                return;
            }
            float t = 1f - Projectile.timeLeft / (float)Life;
            float radius = 110f + 340f * MathF.Sin(t * MathF.PI);
            Projectile.velocity = Vector2.Zero;
            Projectile.Center = boss.Center + (Projectile.ai[1] + t * 9f).ToRotationVector2() * radius;
            Projectile.rotation += 0.08f;
            // The rocks appear around the boss: no damage during the first half second
            Projectile.Opacity = MathHelper.Clamp((Life - Projectile.timeLeft) / 30f, 0f, 1f);
        }

        public override bool CanHitPlayer(Player target) => Projectile.Opacity >= 1f;
    }

    /// <summary>Laser spoke: thin line for 50 frames, then beam for 60; turns slowly. ai0: boss, ai1: angle (its sign: direction).</summary>
    public class AstrageldonSpoke : AstrageldonProjectile
    {
        private const int Warning = 50, Beam = 60;
        private const float Length = 2200f;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected override int Time => Warning + Beam;

        private bool Firing => Projectile.timeLeft <= Beam;
        private float Angle => Projectile.ai[1] + Math.Sign(Projectile.ai[1]) * (Time - Projectile.timeLeft) * 0.0035f;

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 3000;

        public override void AI()
        {
            NPC boss = Boss();
            if (boss == null)
            {
                Projectile.Kill();
                return;
            }
            Projectile.velocity = Vector2.Zero;
            Projectile.Center = boss.Center;
            if (Projectile.timeLeft == Beam)
                SoundEngine.PlaySound(SoundID.Item122 with { MaxInstances = 1 }, Projectile.Center);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            return Firing && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Angle.ToRotationVector2() * Length, 22f, ref point);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float width = Firing ? 24f * MathHelper.Clamp(Projectile.timeLeft / 12f, 0f, 1f) : 2f;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            var origin = new Vector2(0f, 0.5f);
            Vector2 at = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(pixel, at, new Rectangle(0, 0, 1, 1), new Color(180, 70, 255, 0) * (Firing ? 0.8f : 0.5f), Angle, origin, new Vector2(Length, width), SpriteEffects.None);
            if (Firing)
                Main.EntitySpriteDraw(pixel, at, new Rectangle(0, 0, 1, 1), new Color(255, 220, 160, 0), Angle, origin, new Vector2(Length, width * 0.4f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Nebula Residue Mine: slows down, waits, then bursts into 4 fireballs.</summary>
    public class NebulaResidueMine : AstrageldonProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.NebulaSphere;
        protected override int Size => 28;
        protected override int Time => 170;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.NebulaSphere];

        public override void AI()
        {
            Animate(5);
            Projectile.velocity *= 0.95f;
            Projectile.rotation += 0.06f;
            // Swells just before it bursts
            Projectile.scale = 1.2f + (Projectile.timeLeft < 30 ? (30 - Projectile.timeLeft) * 0.015f : 0f);
            Lighting.AddLight(Projectile.Center, 0.6f, 0.2f, 0.6f);
        }

        public override void OnKill(int timeLeft)
        {
            // Cleared by the change of phase: no burst
            if (timeLeft > 0)
                return;
            SoundEngine.PlaySound(SoundID.Item14 with { MaxInstances = 3 }, Projectile.Center);
            for (int i = 0; i < 14; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.6f).noGravity = true;
            if (Projectile.owner == Main.myPlayer)
                for (int i = 0; i < 4; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.PiOver4 + MathHelper.PiOver2 * i).ToRotationVector2() * 8f,
                        ModContent.ProjectileType<AstrageldonFireball>(), Projectile.damage, 0f, Projectile.owner);
        }
    }

    /// <summary>Mine of the grid: harmless for 70 frames (it glows), then explodes on the spot.</summary>
    public class AstrageldonGridMine : AstrageldonProjectile
    {
        private const int Blast = 14;
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.NebulaSphere;
        protected override int Size => 90;
        protected override int Time => 70 + Blast;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.NebulaSphere];

        public override void AI()
        {
            Animate(5);
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation += 0.05f;
            bool blast = Projectile.timeLeft <= Blast;
            Projectile.Opacity = blast ? Projectile.timeLeft / (float)Blast : MathHelper.Lerp(0.25f, 0.9f, 1f - (Projectile.timeLeft - Blast) / 70f);
            Projectile.scale = blast ? 3f : 1.5f;
            if (Projectile.timeLeft != Blast)
                return;
            SoundEngine.PlaySound(SoundID.Item14 with { MaxInstances = 2, Volume = 0.6f }, Projectile.Center);
            if (!Main.dedServ)
                for (int i = 0; i < 6; i++)
                    Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.8f).noGravity = true;
        }

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft <= Blast;
    }

    /// <summary>Nova Slimer: crosses the arena in a straight line; its touch gives Interstellar Corruption.</summary>
    public class NovaSlimer : AstrageldonProjectile
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.Slimer;
        protected override Color Tint => new Color(255, 215, 255, 220);
        protected override int Size => 34;
        protected override int Time => 260;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.npcFrameCount[NPCID.Slimer];

        public override void AI()
        {
            Animate(5);
            Projectile.scale = 1.3f;
            Projectile.velocity *= 1.004f;
            Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
            Lighting.AddLight(Projectile.Center, 0.7f, 0.4f, 0.2f);
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, -Projectile.velocity * 0.2f, 0, default, 1.5f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);
            target.AddBuff(ModContent.BuffType<InterstellarCorruption>(), 3 * 60);
        }
    }
}
