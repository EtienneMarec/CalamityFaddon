// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Ranged
{
    /// <summary>
    /// Dragon's Breath (DragonsBreathRound, lot du 05/12, 141 ; retiré de Calamity) : balle très rapide qui explose à sa mort ;
    /// On Fire! 5 s (infobox ; Dragonfire 5 s dans le code de 2.0.1.005).
    /// </summary>
    public class LegacyDragonsBreathRound : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.extraUpdates = 10;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi) + MathHelper.PiOver2 * Projectile.direction;
            if (++Projectile.localAI[0] <= 4f)
                return;
            Dust dust = Dust.NewDustDirect(Projectile.position + new Vector2(4f), Projectile.width - 8, Projectile.height - 8, 127, 0f, 0f, 100, default, 2f);
            dust.noGravity = true;
            dust.velocity = dust.velocity * 0.1f + Projectile.velocity * 0.1f;
            dust.position -= Projectile.velocity / 3f;
            if (Main.rand.NextBool(20))
            {
                Dust spark = Dust.NewDustDirect(Projectile.position + new Vector2(4f), Projectile.width - 8, Projectile.height - 8, 127, 0f, 0f, 100, default, 0.6f);
                spark.velocity = spark.velocity * 0.25f + Projectile.velocity * 0.5f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyDragonsBreathBlast>(),
                    Projectile.damage, Projectile.knockBack, Projectile.owner, 0f, 0.85f + Main.rand.NextFloat() * 1.15f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 300);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 300);

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }
    }

    /// <summary>
    /// Dragon's Breath (FuckYou de 2.0.1.005, refait depuis) : petite explosion de feu, un seul coup par ennemi, On Fire! 3 s.
    /// ai[1] = taille.
    /// </summary>
    public class LegacyDragonsBreathBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Typeless/FuckYou";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 5;

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 600;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.9f, 0.8f, 0.6f);
            Projectile.ai[1] += 0.01f;
            Projectile.scale = Projectile.ai[1] * 0.5f;
            Projectile.ai[0]++;
            if (Projectile.ai[0] >= 3 * Main.projFrames[Type])
            {
                Projectile.Kill();
                return;
            }
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.hide = true;
            }
            Projectile.alpha = System.Math.Max(0, Projectile.alpha - 63);
            if (Projectile.ai[0] != 1f)
                return;

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = (int)(52f * Projectile.scale);
            Projectile.Center = Projectile.position;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            Vector2 Inside() => Projectile.Center + Vector2.UnitY.RotatedByRandom(System.Math.PI) * (float)Main.rand.NextDouble() * Projectile.width / 2f;
            Vector2 Rim() => Projectile.Center + Vector2.UnitX.RotatedByRandom(System.Math.PI).RotatedBy(Projectile.velocity.ToRotation()) * Projectile.width / 2f;
            for (int i = 0; i < 4; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 31, 0f, 0f, 100, default, 1.5f).position = Inside();
            for (int i = 0; i < 10; i++)
            {
                Dust fire = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 200, default, 2.7f);
                fire.position = Inside();
                fire.noGravity = true;
                fire.velocity *= 3f;
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 100, default, 1.5f);
                fire.position = Inside();
                fire.velocity *= 2f;
                fire.fadeIn = 2.5f;
            }
            for (int i = 0; i < 5; i++)
            {
                Dust fire = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 0, default, 2.7f);
                fire.position = Rim();
                fire.noGravity = true;
                fire.velocity *= 3f;
            }
            for (int i = 0; i < 10; i++)
            {
                Dust smoke = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 31, 0f, 0f, 0, default, 1.5f);
                smoke.position = Rim();
                smoke.noGravity = true;
                smoke.velocity *= 3f;
            }
        }

        public override bool PreDraw(ref Color lightColor) => Projectile.ai[0] > 1f;

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 127);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 180);
    }
}
