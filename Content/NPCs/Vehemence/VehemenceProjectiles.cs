using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.Vehemence
{
    /// <summary>Projectile ennemi du Devil of Vehemence : Brimstone Flames 3 s au contact ; images de Calamity.</summary>
    public abstract class VehProjectile : ModProjectile
    {
        protected virtual int Size => 20;
        protected virtual int Life => 360;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = Size;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Life;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180);

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        protected void Spawn(Vector2 velocity, int type, float ai0 = 0f, float ai1 = 0f, float damageMult = 1f)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, type, (int)(Projectile.damage * damageMult), 0f, Main.myPlayer, ai0, ai1);
        }
    }

    /// <summary>Fléchette de brimstone : cherche le joueur (ai[0] = 1) puis accélère.</summary>
    public class VehDart : VehProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/BrimstoneBarrage";
        protected override int Size => 14;

        public override void AI()
        {
            if (Projectile.ai[0] == 1f && ++Projectile.localAI[0] < 60)
            {
                Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(p.Center) * Projectile.velocity.Length(), 0.06f);
            }
            if (Projectile.ai[1] == 1f)
                Projectile.velocity.Y += 0.2f; // fléchettes soumises à la gravité
            else if (Projectile.velocity.Length() < 18f)
                Projectile.velocity *= 1.025f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }
    }

    /// <summary>Sphère d'énergie : suit le joueur ai[0] pendant 3 s puis éclate en 8 éclairs.</summary>
    public class VehEnergySphere : VehProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/BrimstoneHellfireball";
        protected override int Size => 30;
        protected override int Life => 180;

        public override void AI()
        {
            Player p = Main.player[(int)Projectile.ai[0]];
            if (p.active && !p.dead)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(p.Center) * 7f, 0.04f);
            Projectile.rotation += 0.2f;
            Lighting.AddLight(Projectile.Center, 1f, 0.2f, 0.2f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item94, Projectile.Center);
            for (int i = 0; i < 8; i++)
                Spawn((MathHelper.TwoPi * i / 8f).ToRotationVector2() * 10f, ModContent.ProjectileType<VehLightning>(), 0f, 0f, 0.8f);
        }
    }

    /// <summary>Éclair (sphères, lanternes) : rapide, en zigzag léger.</summary>
    public class VehLightning : VehProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected override int Size => 10;
        protected override int Life => 120;

        public override void AI()
        {
            if (Projectile.localAI[0]++ % 8 == 0)
                Projectile.velocity = Projectile.velocity.RotatedBy(Main.rand.NextFloat(-0.4f, 0.4f));
            Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Vector2.Zero, 0, default, 1.3f).noGravity = true;
            Dust.NewDustPerfect(Projectile.Center, DustID.LifeDrain, Vector2.Zero, 0, default, 0.8f).noGravity = true;
        }
    }

    /// <summary>Boule de feu qui tourne (ai[0] = courbure par image).</summary>
    public class VehFireball : VehProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/BrimstoneHellfireball";

        public override void AI()
        {
            Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[0]);
            Projectile.rotation += 0.15f;
        }
    }

    /// <summary>Bombe : ralentit, puis éclate en 4 fléchettes en + (ai[0] = 0) ou en X (1).</summary>
    public class VehBomb : VehProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/BrimstoneHellblast2";
        protected override int Size => 24;
        protected override int Life => 100;

        public override void AI()
        {
            Projectile.velocity *= 0.96f;
            Projectile.rotation += 0.1f;
            if (Projectile.timeLeft < 30 && Projectile.timeLeft % 6 < 3)
                Projectile.alpha = 120;
            else
                Projectile.alpha = 0;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            float offset = Projectile.ai[0] == 1f ? MathHelper.PiOver4 : 0f;
            for (int i = 0; i < 4; i++)
                Spawn((offset + MathHelper.PiOver2 * i).ToRotationVector2() * 6f, ModContent.ProjectileType<VehDart>());
        }
    }

    /// <summary>Hellblast : éclate au bout de 1 s en 8 tirs qui partent en spirale.</summary>
    public class VehHellblast : VehProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/BrimstoneHellblast";
        protected override int Size => 30;
        protected override int Life => 60;

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
                Spawn((MathHelper.TwoPi * i / 8f).ToRotationVector2() * 6f, ModContent.ProjectileType<VehFireball>(), 0.02f);
        }
    }

    /// <summary>
    /// Rayon de brimstone : trait d'avertissement pendant 0,75 s dans la direction de départ, puis rayon (ai[0] = 0 : petit,
    /// lanternes ; 1 : moyen, boss).
    /// </summary>
    public class VehRay : VehProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected override int Size => 16;
        protected override int Life => 45 + 40;
        private const float Length = 1600f;

        public override bool? CanDamage() => Projectile.timeLeft <= 40 ? null : false;

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
                Projectile.localAI[0] = Projectile.velocity.ToRotation() + 10f;
            Projectile.velocity = Vector2.Zero;
            Vector2 dir = (Projectile.localAI[0] - 10f).ToRotationVector2();
            bool firing = Projectile.timeLeft <= 40;
            float width = Projectile.ai[0] == 1f ? 2f : 1f;
            for (int i = 0; i < 12; i++)
            {
                Vector2 at = Projectile.Center + dir * Main.rand.NextFloat(Length);
                Dust d = Dust.NewDustPerfect(at, firing ? DustID.LifeDrain : DustID.RedTorch, Vector2.Zero, 0, default, firing ? 1.4f * width : 0.6f);
                d.noGravity = true;
            }
            if (Projectile.timeLeft == 40)
                SoundEngine.PlaySound(SoundID.Item33, Projectile.Center);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 dir = (Projectile.localAI[0] - 10f).ToRotationVector2();
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + dir * Length,
                Projectile.ai[0] == 1f ? 40f : 20f, ref point);
        }
    }

    /// <summary>Onde de choc : anneau qui grandit (ai[0] = 0,5 : petite).</summary>
    public class VehShockwave : VehProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected override int Life => 40;

        private float Radius => (40 - Projectile.timeLeft) * (Projectile.ai[0] == 0.5f ? 8f : 22f);

        public override void AI()
        {
            for (int i = 0; i < 20; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(Radius, Radius), DustID.LifeDrain, Vector2.Zero, 0, default, 1.2f).noGravity = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float d = Vector2.Distance(targetHitbox.Center.ToVector2(), Projectile.Center);
            return Math.Abs(d - Radius) < 30f;
        }
    }

    /// <summary>La Vehemence lancée : tourne vers le joueur puis éclate en 6 crânes chercheurs.</summary>
    public class VehemenceThrow : VehProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Vehemence/VehemenceThrow";
        protected override int Size => 40;
        protected override int Life => 70;

        public override void AI()
        {
            Projectile.rotation += 0.4f;
            Projectile.velocity *= 0.985f;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath52, Projectile.Center);
            for (int i = 0; i < 6; i++)
                Spawn((MathHelper.TwoPi * i / 6f).ToRotationVector2() * 5f, ModContent.ProjectileType<VehSkull>());
        }
    }

    /// <summary>Crâne chercheur (Vehemence).</summary>
    public class VehSkull : VehProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BookOfSkullsSkull;
        protected override int Life => 240;

        public override void AI()
        {
            Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
            if (++Projectile.localAI[0] > 20)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(p.Center) * 9f, 0.04f);
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 100, 100) * Projectile.Opacity;
    }

    /// <summary>Éclair qui frappe l'arène (dès 60 %) : avertissement 1 s puis colonne de foudre.</summary>
    public class VehLightningStrike : VehProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected override int Life => 80;

        public override bool? CanDamage() => Projectile.timeLeft <= 20 ? null : false;

        public override void AI()
        {
            bool strike = Projectile.timeLeft <= 20;
            for (int i = 0; i < (strike ? 20 : 4); i++)
            {
                Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-900f, 300f));
                Dust.NewDustPerfect(at, strike ? DustID.Electric : DustID.RedTorch, Vector2.Zero, 0, default, strike ? 1.5f : 0.6f).noGravity = true;
            }
            if (Projectile.timeLeft == 20)
                SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
            => targetHitbox.Intersects(new Rectangle((int)Projectile.Center.X - 20, (int)Projectile.Center.Y - 900, 40, 1200));
    }
}
