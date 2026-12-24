// Adapted from Calamity Mod, version of May 2022, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System.Linq;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Magic
{
    /// <summary>Orb of the Stratus Sphere (Full Fandom): slows down to a stop, releases 5 sets of 6 crescent blades, then fades away.</summary>
    public class LegacyStratusSphereProj : ModProjectile
    {
        private const int Sets = 5;
        private int sets, ring;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.aiStyle = -1;
            Projectile.width = 314;
            Projectile.height = 198;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(230, 230, 255, Projectile.alpha);

        public override void AI()
        {
            Projectile.ai[0]++;
            if (Projectile.ai[0] < 200)
            {
                if (Projectile.ai[0] > 100)
                {
                    Projectile.velocity.X = Projectile.velocity.X * 40 / 41;
                    Projectile.velocity.Y = Projectile.velocity.Y * 45 / 46 - 0.005f;
                }
            }
            else
            {
                Projectile.velocity *= 10f / 11f;
                if (sets < Sets)
                {
                    Projectile.ai[1]++;
                    if (Projectile.ai[1] > 40 && Projectile.owner == Main.myPlayer)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Unit() * 12f, ModContent.ProjectileType<LegacyCrescent>(), Projectile.damage / 2, 0.4f, Projectile.owner, Projectile.identity);
                    if (Projectile.ai[1] >= 46)
                    {
                        Projectile.ai[1] = 0;
                        sets++;
                    }
                }
                else if (!Main.projectile.Any(p => p.active && p.owner == Projectile.owner && p.type == ModContent.ProjectileType<LegacyCrescent>() && (int)p.ai[0] == Projectile.identity))
                    Projectile.Kill();
            }
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 6;
            }
            Dust.NewDust(Projectile.Center, 0, 0, DustID.Electric, 0f, 0f, 0, Color.White, 0.72f);
            if (++ring > 22)
            {
                Ring();
                ring = 0;
            }
        }

        private void Ring()
        {
            for (int i = 0; i < 36; i++)
            {
                Vector2 offset = (Projectile.velocity.SafeNormalize(Vector2.UnitX) * new Vector2(Projectile.width / 2f, Projectile.height) * 0.375f).RotatedBy(i * MathHelper.TwoPi / 36f);
                Dust dust = Main.dust[Dust.NewDust(Projectile.Center + offset * 2f, 0, 0, DustID.Electric, offset.X * 2f, offset.Y * 2f, 0, Color.White, 0.72f)];
                dust.noGravity = true;
                dust.noLight = true;
                dust.velocity = offset.SafeNormalize(Vector2.Zero) * 3f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 25; i++)
                Dust.NewDust(Projectile.Center - new Vector2(34, 34), 68, 68, DustID.Electric, 0f, 0f, 0, Color.White, 0.72f);
            Ring();
        }
    }

    /// <summary>Blade of the Stratus Sphere: leaves its orb, then comes back to it like a boomerang.</summary>
    public class LegacyCrescent : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.timeLeft = 200;
            Projectile.aiStyle = 0;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(230, 230, 255, Projectile.alpha);

        public override void AI()
        {
            Projectile orb = Main.projectile.FirstOrDefault(p => p.active && p.owner == Projectile.owner && p.identity == (int)Projectile.ai[0] && p.type == ModContent.ProjectileType<LegacyStratusSphereProj>());
            if (orb == null)
            {
                Projectile.Kill();
                return;
            }
            Projectile.rotation += 0.7f;
            if (++Projectile.ai[1] <= 20)
                return;
            Projectile.velocity += Projectile.SafeDirectionTo(orb.Center) * 2.5f;
            if (Projectile.WithinRange(orb.Center, 75f))
                Projectile.Kill();
        }
    }
}
