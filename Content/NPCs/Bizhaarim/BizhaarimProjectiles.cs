using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.Bizhaarim
{
    public abstract class BizhaarimProjectile : ModProjectile
    {
        public const string Sword = "CalamityMod/Items/Weapons/Melee/VoidEdge";
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        protected NPC Boss
        {
            get
            {
                int i = (int)Projectile.ai[0];
                return i >= 0 && i < Main.maxNPCs && Main.npc[i].active && Main.npc[i].ModNPC is Bizhaarim ? Main.npc[i] : null;
            }
        }
    }

    /// <summary>Distortion portal Bizhaarim comes out of.</summary>
    public class BizhaarimPortal : BizhaarimProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 200;
        }

        public override void AI()
        {
            float grow = Math.Min(1f, (200 - Projectile.timeLeft) / 40f) * Math.Min(1f, Projectile.timeLeft / 40f);
            for (int i = 0; i < 6; i++)
            {
                float a = Main.GlobalTimeWrappedHourly * 4f + MathHelper.TwoPi * i / 6f;
                Vector2 at = Projectile.Center + new Vector2((float)Math.Cos(a) * 50f, (float)Math.Sin(a) * 90f) * grow;
                Dust d = Dust.NewDustPerfect(at, i % 2 == 0 ? DustID.Shadowflame : DustID.CursedTorch, Vector2.Zero, 0, default, 1.6f);
                d.noGravity = true;
            }
            Lighting.AddLight(Projectile.Center, 0.6f * grow, 0.2f * grow, 0.8f * grow);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float grow = Math.Min(1f, (200 - Projectile.timeLeft) / 40f) * Math.Min(1f, Projectile.timeLeft / 40f);
            Texture2D glow = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, new Color(90, 20, 140, 0) * grow, Main.GlobalTimeWrappedHourly * 2f,
                glow.Size() / 2f, new Vector2(1.2f, 2f) * grow, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Sword swing in an arc in front of Bizhaarim (direction = unit velocity; ai1: alternating side; 3 = big swing).</summary>
    public class BizhaarimSlash : BizhaarimProjectile
    {
        private const int Life = 14;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Life;
        }

        private float Reach => Projectile.ai[1] == 3f ? 170f : 130f;

        public override void AI()
        {
            if (Projectile.localAI[1] == 0f)
            {
                Projectile.localAI[1] = 1f;
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.velocity = Vector2.Zero;
            }
            if (Boss is NPC b)
                Projectile.Center = b.Center;
        }

        private float Swing
        {
            get
            {
                float k = 1f - Projectile.timeLeft / (float)Life;
                float side = Projectile.ai[1] % 2 == 0 ? 1f : -1f;
                return Projectile.rotation + side * MathHelper.Lerp(-1.6f, 1.6f, k);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Swing.ToRotationVector2() * Reach, 40f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Sword).Value;
            float scale = Reach / (tex.Width * 1.41f);
            // The sword points up-right: +π/4
            for (int i = 3; i >= 0; i--)
            {
                float rot = Swing - i * 0.25f * (Projectile.ai[1] % 2 == 0 ? 1f : -1f);
                Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, (i == 0 ? Color.White : new Color(170, 80, 255, 0) * (0.5f - i * 0.12f)),
                    rot + MathHelper.PiOver4, new Vector2(0f, tex.Height), scale, SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Kunai left after a teleport: motionless (time slowed), then flies straight on the snap (ai1 = 1).</summary>
    public class BizhaarimKunai : BizhaarimProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/CosmicKunai";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            if (Projectile.localAI[1] == 0f)
            {
                Projectile.localAI[1] = 1f;
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.velocity = Vector2.Zero;
            }
            if (Projectile.ai[1] == 1f && Projectile.localAI[0]++ == 0f)
            {
                Projectile.velocity = Projectile.rotation.ToRotationVector2() * 26f;
                Projectile.timeLeft = 120;
            }
            if (Boss == null && Projectile.ai[1] == 0f)
                Projectile.Kill();
        }

        public override bool CanHitPlayer(Player target) => Projectile.ai[1] == 1f;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Color c = Projectile.ai[1] == 1f ? Color.White : new Color(200, 160, 255) * 0.8f;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, c, Projectile.rotation + MathHelper.PiOver4, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Sword thrown behind the player (ai1, ai2), which comes back at them spinning then rejoins Bizhaarim.</summary>
    public class BizhaarimBlade : BizhaarimProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 70;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 400;
        }

        public override void AI()
        {
            Projectile.rotation += 0.45f;
            NPC b = Boss;
            if (b == null)
            {
                Projectile.Kill();
                return;
            }
            Player p = Main.player[b.target];
            Vector2 behind = new(Projectile.ai[1], Projectile.ai[2]);
            switch ((int)Projectile.localAI[0])
            {
                case 0:
                    if (Projectile.Distance(behind) < 40f)
                        Projectile.localAI[0] = 1f;
                    break;
                case 1:
                    // Comes back at the player in an arc
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 20f, 0.05f);
                    if (++Projectile.localAI[1] >= 70)
                        Projectile.localAI[0] = 2f;
                    break;
                default:
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(b.Center) * 26f, 0.1f);
                    if (Projectile.Distance(b.Center) < 50f)
                        Projectile.Kill();
                    break;
            }
            if (Main.GameUpdateCount % 10 == 0)
                SoundEngine.PlaySound(SoundID.Item7, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Sword).Value;
            for (int i = 3; i >= 0; i--)
                Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, i == 0 ? Color.White : new Color(170, 80, 255, 0) * (0.4f - i * 0.1f),
                    Projectile.rotation - i * 0.35f, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Devastation Ray: fixed ray (direction = velocity); leaves Shadowflames on the blocks it crosses.</summary>
    public class BizhaarimRay : BizhaarimProjectile
    {
        public const float Length = 3200f;
        private const int Life = 70;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Life;
        }

        public override void AI()
        {
            if (Projectile.localAI[1] == 0f)
            {
                Projectile.localAI[1] = 1f;
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.velocity = Vector2.Zero;
                SoundEngine.PlaySound(SoundID.Zombie104, Projectile.Center);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    LeaveFlames();
            }
            if (Boss is NPC b)
                Projectile.Center = b.Center;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.9f);
        }

        private void LeaveFlames()
        {
            Vector2 dir = Projectile.rotation.ToRotationVector2();
            Vector2 last = new(-9999f);
            int count = 0;
            for (float d = 0f; d < Length && count < 40; d += 8f)
            {
                Vector2 at = Projectile.Center + dir * d;
                int x = (int)(at.X / 16f), y = (int)(at.Y / 16f);
                if (!WorldGen.InWorld(x, y, 2) || !WorldGen.SolidTile(x, y))
                    continue;
                // On top of the block if it is free, otherwise on the block itself
                Vector2 spot = WorldGen.SolidTile(x, y - 1) ? new Vector2(x * 16 + 8, y * 16 + 8) : new Vector2(x * 16 + 8, y * 16 - 10);
                if (Vector2.Distance(spot, last) < 40f)
                    continue;
                last = spot;
                count++;
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), spot, Vector2.Zero, ModContent.ProjectileType<BizhaarimShadowflame>(),
                    Bizhaarim.FlameDamage, 0f, Main.myPlayer);
            }
        }

        private float Width => 60f * (float)Math.Sin(MathHelper.Pi * Math.Min(1f, (Life - Projectile.timeLeft + 4) / (float)Life));

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.rotation.ToRotationVector2() * Length, Math.Max(10f, Width), ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 at = Projectile.Center - Main.screenPosition;
            Rectangle r = new(0, 0, 1, 1);
            Main.EntitySpriteDraw(px, at, r, new Color(140, 40, 220, 0), Projectile.rotation, new Vector2(0f, 0.5f), new Vector2(Length, Width), SpriteEffects.None);
            Main.EntitySpriteDraw(px, at, r, new Color(90, 255, 120, 0) * 0.8f, Projectile.rotation, new Vector2(0f, 0.5f), new Vector2(Length, Width * 0.45f), SpriteEffects.None);
            Main.EntitySpriteDraw(px, at, r, new Color(255, 255, 255, 0), Projectile.rotation, new Vector2(0f, 0.5f), new Vector2(Length, Width * 0.15f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Shadowflames left by the Devastation Ray (10 s).</summary>
    public class BizhaarimShadowflame : BizhaarimProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0f, -2f, 0, default, 1.5f);
                d.noGravity = true;
            }
            Lighting.AddLight(Projectile.Center, 0.4f, 0.1f, 0.6f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.ShadowFlame, 120);
    }
}
