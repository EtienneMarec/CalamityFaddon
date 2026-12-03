using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Projectiles de Profusion, the Viral God (03/12). Images de Terraria teintées : la page n'en donne pas.

namespace CalamityFandom.Content.NPCs.Profusion
{
    /// <summary>Base : projectile hostile de Profusion (dégâts de Spore Soul), image de Terraria teintée.</summary>
    public abstract class ProfusionProjectile : ModProjectile
    {
        protected abstract int VanillaTexture { get; }
        protected virtual Color Tint => Color.White;
        protected virtual float DrawScale => 1f;
        public override string Texture => "Terraria/Images/Projectile_" + VanillaTexture;

        public override void SetDefaults()
        {
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.width = Projectile.height = 20;
        }

        protected static Player Closest(Projectile p) => Main.player[Player.FindClosest(p.position, p.width, p.height)];

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            int frames = Main.projFrames[Type];
            Rectangle src = tex.Frame(1, frames, 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, src, Tint * Projectile.Opacity, Projectile.rotation, src.Size() / 2f,
                Projectile.scale * DrawScale, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Green Mushroom Shot : Plague 3 s.</summary>
    public class ProfusionShot : ProfusionProjectile
    {
        protected override int VanillaTexture => ProjectileID.Mushroom;
        protected override Color Tint => new Color(120, 255, 120);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            Lighting.AddLight(Projectile.Center, 0.1f, 0.4f, 0.1f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Plague>(), 3 * 60);
    }

    /// <summary>Pilier d'arbre-champignon épineux : pousse du sol (ai0 : hauteur), tire deux champignons de son bulbe (ai1 : délai).</summary>
    public class ProfusionThorn : ProfusionProjectile
    {
        protected override int VanillaTexture => ProjectileID.VilethornBase;
        private const int Life = 200;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 24;
            Projectile.timeLeft = Life;
        }

        private float Height => Projectile.ai[0] * Math.Clamp((Life - Projectile.timeLeft - Projectile.ai[1]) / 20f, 0f, 1f)
            * Math.Min(1f, Projectile.timeLeft / 20f);
        private Vector2 Base => Projectile.Center;

        public override void AI()
        {
            int age = Life - Projectile.timeLeft - (int)Projectile.ai[1];
            if (age == 0)
                SoundEngine.PlaySound(SoundID.Item42, Projectile.Center);
            if ((age == 60 || age == 120) && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 top = Base - new Vector2(0f, Height);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), top, (Closest(Projectile).Center - top).SafeNormalize(Vector2.UnitY) * 9f,
                    ModContent.ProjectileType<ProfusionShot>(), Projectile.damage, 0f, Main.myPlayer);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
            => Height > 8f && targetHitbox.Intersects(new Rectangle((int)Base.X - 12, (int)(Base.Y - Height), 24, (int)Height));

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D body = TextureAssets.Projectile[ProjectileID.VilethornBase].Value;
            Texture2D tip = TextureAssets.Projectile[ProjectileID.VilethornTip].Value;
            Color c = new Color(110, 140, 255);
            float h = Height;
            for (float y = 0f; y < h - tip.Height; y += body.Height)
                Main.EntitySpriteDraw(body, Base - new Vector2(0f, y + body.Height / 2f) - Main.screenPosition, null, c, 0f, body.Size() / 2f, 1f, SpriteEffects.None);
            if (h > 8f)
            {
                Main.EntitySpriteDraw(tip, Base - new Vector2(0f, h - tip.Height / 2f) - Main.screenPosition, null, c, 0f, tip.Size() / 2f, 1f, SpriteEffects.None);
                // Bulbe
                Texture2D bulb = TextureAssets.Projectile[ProjectileID.Mushroom].Value;
                Main.EntitySpriteDraw(bulb, Base - new Vector2(0f, h) - Main.screenPosition, null, c, 0f, bulb.Size() / 2f, 1.6f, SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Stalactite : pend ai0 images, tombe, éclate en 5 nuages de spores.</summary>
    public class ProfusionStalactite : ProfusionProjectile
    {
        protected override int VanillaTexture => ProjectileID.VilethornTip;
        protected override Color Tint => new Color(120, 150, 255);
        protected override float DrawScale => 2.4f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 28;
            Projectile.height = 56;
            Projectile.timeLeft = 400;
        }

        public override void AI()
        {
            Projectile.rotation = MathHelper.Pi;
            if (++Projectile.localAI[0] < Projectile.ai[0])
            {
                Projectile.velocity = Vector2.Zero;
                if (Main.rand.NextBool(6))
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom);
                return;
            }
            Projectile.tileCollide = Projectile.localAI[0] > Projectile.ai[0] + 20;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.45f, 18f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < 5; i++)
                Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Main.rand.NextVector2Circular(3f, 3f) - Vector2.UnitY,
                    ModContent.ProjectileType<ProfusionSpore>(), Projectile.damage, 0f, Main.myPlayer);
        }
    }

    /// <summary>Nuage de spores : flotte 2 s.</summary>
    public class ProfusionSpore : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.96f;
            for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom, 0f, 0f, 100, default, 1.4f);
                d.noGravity = true;
                d.velocity *= 0.3f;
            }
            Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.6f);
        }
    }

    /// <summary>
    /// Agaric Laser : alerte puis rayon rouge qui tourne vers le joueur (ai0 : Profusion, ai1 : angle, ai2 : vitesse de rotation) ;
    /// laisse des champignons rouges là où il touche le sol.
    /// </summary>
    public class ProfusionLaser : ModProjectile
    {
        public const int Warning = 50, Firing = 100;
        public const float MaxLength = 2000f, Width = 26f;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Warning + Firing;
        }

        private int Age => Warning + Firing - Projectile.timeLeft;
        private float length = MaxLength;

        public override void AI()
        {
            NPC boss = Main.npc[(int)Projectile.ai[0]];
            if (!boss.active || boss.type != ModContent.NPCType<Profusion>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = boss.Center;
            Player p = Main.player[boss.target];
            float want = (p.Center - Projectile.Center).ToRotation();
            float turn = Age < Warning ? 0.05f : Projectile.ai[2];
            Projectile.ai[1] = Projectile.ai[1].AngleTowards(want, turn);
            Vector2 dir = Projectile.ai[1].ToRotationVector2();
            // Le rayon s'arrête au premier bloc
            length = MaxLength;
            for (float d = 0f; d < MaxLength; d += 16f)
            {
                Point t = (Projectile.Center + dir * d).ToTileCoordinates();
                if (WorldGen.InWorld(t.X, t.Y, 2) && WorldGen.SolidTile(t.X, t.Y))
                {
                    length = d;
                    break;
                }
            }
            if (Age == Warning)
                SoundEngine.PlaySound(SoundID.Zombie104, Projectile.Center);
            if (Age >= Warning)
            {
                DelegateMethods.v3_1 = new Vector3(0.9f, 0.1f, 0.1f);
                Utils.PlotTileLine(Projectile.Center, Projectile.Center + dir * length, Width, DelegateMethods.CastLight);
                if (length < MaxLength && Age % 12 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + dir * (length - 12f), Vector2.Zero,
                        ModContent.ProjectileType<ProfusionRedMushroom>(), Projectile.damage, 0f, Main.myPlayer);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Age < Warning)
                return false;
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.ai[1].ToRotationVector2() * length, Width, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle src = new Rectangle(0, 0, 1, 1);
            Vector2 pos = Projectile.Center - Main.screenPosition;
            if (Age < Warning)
            {
                Main.EntitySpriteDraw(pixel, pos, src, new Color(255, 40, 40, 0) * 0.5f, Projectile.ai[1], new Vector2(0f, 0.5f), new Vector2(length, 2f), SpriteEffects.None);
                return false;
            }
            float fade = Math.Min(1f, Projectile.timeLeft / 10f);
            Main.EntitySpriteDraw(pixel, pos, src, new Color(255, 40, 40, 0) * fade, Projectile.ai[1], new Vector2(0f, 0.5f), new Vector2(length, Width), SpriteEffects.None);
            Main.EntitySpriteDraw(pixel, pos, src, new Color(255, 210, 210, 0) * fade, Projectile.ai[1], new Vector2(0f, 0.5f), new Vector2(length, Width * 0.35f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Champignon rouge laissé par l'Agaric Laser : 3 s.</summary>
    public class ProfusionRedMushroom : ProfusionProjectile
    {
        protected override int VanillaTexture => ProjectileID.Mushroom;
        protected override float DrawScale => 1.4f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Projectile.alpha = Projectile.timeLeft < 30 ? 255 - Projectile.timeLeft * 8 : 0;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.1f, 0.1f);
        }
    }

    /// <summary>Corrupted Blossom : fleur immobile 5 / 7 / 9 s, graines en cercle (Moon Burnt = Nightwither) ; plus vite en Expert.</summary>
    public class ProfusionBlossom : ProfusionProjectile
    {
        protected override int VanillaTexture => ProjectileID.FlowerPow;
        protected override Color Tint => new Color(200, 110, 255);
        protected override float DrawScale => 1.6f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 40;
            Projectile.timeLeft = 9 * 60;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
                Projectile.timeLeft = (CalamityMod.World.CalamityWorld.death ? 9 : Main.expertMode ? 7 : 5) * 60;
            Projectile.rotation += 0.03f;
            Lighting.AddLight(Projectile.Center, 0.4f, 0.1f, 0.5f);
            int rate = Main.expertMode ? 28 : 40;
            if (Projectile.localAI[0] % rate == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                for (int i = 0; i < 8; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, (MathHelper.TwoPi * i / 8f + Projectile.rotation).ToRotationVector2() * 6f,
                        ModContent.ProjectileType<ProfusionSeed>(), Projectile.damage, 0f, Main.myPlayer);
        }

        public override bool? CanDamage() => false;
    }

    /// <summary>Graine de la Corrupted Blossom : Moon Burnt (Nightwither) 3 s.</summary>
    public class ProfusionSeed : ProfusionProjectile
    {
        protected override int VanillaTexture => ProjectileID.SeedPlantera;
        protected override Color Tint => new Color(220, 140, 255);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 12;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Nightwither>(), 3 * 60);
    }

    /// <summary>Champignon explosif : suit le joueur, explose à 4 blocs de lui (ou au bout de 5 s).</summary>
    public class ProfusionBomb : ProfusionProjectile
    {
        protected override int VanillaTexture => ProjectileID.Mushroom;
        protected override Color Tint => new Color(255, 170, 90);
        protected override float DrawScale => 1.8f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 28;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Player p = Closest(Projectile);
            if (++Projectile.localAI[0] > 20)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(p.Center) * 10f, 0.05f);
            else
                Projectile.velocity *= 0.95f;
            Projectile.rotation += 0.15f;
            if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.Distance(p.Center) < 64f)
                Projectile.Kill();
        }

        public override bool? CanDamage() => false;

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 30; i++)
                Dust.NewDust(Projectile.Center - new Vector2(50f), 100, 100, DustID.GlowingMushroom, 0f, 0f, 0, default, 1.8f);
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ProfusionExplosion>(),
                    Projectile.damage, 0f, Main.myPlayer);
        }
    }

    /// <summary>Explosion d'un champignon : 100 px de rayon, quelques images.</summary>
    public class ProfusionExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 200;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 8;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
            => Vector2.Distance(Projectile.Center, targetHitbox.ClosestPointInRect(Projectile.Center)) < 100f;
    }

    /// <summary>Myocordical Wheel : roule et rebondit 8 fois, spores de plus en plus nombreuses ; en Death, une fleur à chaque rebond (ai0 = 1).</summary>
    public class ProfusionWheel : ProfusionProjectile
    {
        protected override int VanillaTexture => ProjectileID.ThornBall;
        protected override Color Tint => new Color(120, 150, 255);
        protected override float DrawScale => 2.5f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 50;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 900;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 14f);
            Projectile.rotation += Projectile.velocity.X * 0.03f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.localAI[1]++;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -Math.Max(Math.Abs(oldVelocity.Y) * 0.9f, 9f);
            SoundEngine.PlaySound(SoundID.Item42, Projectile.Center);
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int n = 4 + (int)Projectile.localAI[1] * 2;
                for (int i = 0; i < n; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, (MathHelper.TwoPi * i / n).ToRotationVector2() * 7f,
                        ModContent.ProjectileType<ProfusionShot>(), Projectile.damage, 0f, Main.myPlayer);
                if (Projectile.ai[0] == 1f)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center - new Vector2(0f, 40f), Vector2.Zero,
                        ModContent.ProjectileType<ProfusionBlossom>(), Projectile.damage, 0f, Main.myPlayer);
            }
            return Projectile.localAI[1] >= 8;
        }
    }

    /// <summary>
    /// Psychedelic Nuke : 3 s de mèche, puis touche tout le monde sauf sur la plateforme de Profusion (ai0, ai1 : centre du
    /// dessus de la plateforme).
    /// </summary>
    public class ProfusionNuke : ProfusionProjectile
    {
        public const int Fuse = 180;
        protected override int VanillaTexture => ProjectileID.Mushroom;
        protected override float DrawScale => 4f;
        protected override Color Tint => Main.DiscoColor;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 60;
            Projectile.timeLeft = Fuse + 6;
        }

        private bool Detonating => Projectile.timeLeft <= 6;

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;
            Projectile.scale = 1f + 0.08f * (float)Math.Sin(Projectile.timeLeft * 0.3f);
            Lighting.AddLight(Projectile.Center, Main.DiscoColor.ToVector3());
            if (Projectile.timeLeft == 6)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 1.5f, Pitch = -0.5f }, Projectile.Center);
                for (int i = 0; i < 120; i++)
                    Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(30f, 30f), 0, Main.DiscoColor, 2f).noGravity = true;
            }
        }

        private bool Safe(Rectangle target)
        {
            Vector2 top = new Vector2(Projectile.ai[0], Projectile.ai[1]);
            return Math.Abs(target.Bottom - top.Y) < 32 && Math.Abs(target.Center.X - top.X) < ProfusionPlatforms.Width * 8 + 16;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
            => Detonating && Vector2.Distance(Projectile.Center, targetHitbox.Center.ToVector2()) < 2400f && !Safe(targetHitbox);

        public override bool PreDraw(ref Color lightColor) => !Detonating && base.PreDraw(ref lightColor);
    }
}
