// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Ranged
{
    /// <summary>
    /// Flak Toxicannon (ToxicannonShot, lot du 05/12 ; refait par Calamity) : obus d'acide qui retombe et éclate au sommet de
    /// sa course (moitié des dégâts autour, Irradiated et Sulphuric Poisoning 4 s), une fois sur trois en une à trois
    /// gouttes. Sulphuric Poisoning : infobox (absent du code de 2.0.1.005).
    /// </summary>
    public class LegacyToxicannonShot : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Enemy/FlakAcid";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.timeLeft = 480;
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override void AI()
        {
            if (Projectile.ai[0]++ <= 30f)
                Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, Projectile.ai[0] / 30f);
            if (Projectile.velocity.Y < 20f)
                Projectile.velocity.Y += 0.3f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (System.Math.Sign(Projectile.velocity.Y) != System.Math.Sign(Projectile.oldVelocity.Y) && Projectile.ai[0] >= 5f)
                Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Irradiated>(), 240);
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 240);
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(180);
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.damage /= 2;
            Projectile.Damage();
            for (int i = 0; i <= 40; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, 230, 230, 75, 0, 0, 0, default, 0.75f);
                dust.noGravity = true;
                dust.velocity = Vector2.One.RotatedByRandom(MathHelper.TwoPi) * (dust.position - Projectile.Center).Length() / 25f;
                dust.scale = 2.5f;
            }
            for (int i = 0; i <= 90; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.Center, 0, 0, 75);
                dust.velocity = Vector2.One.RotatedByRandom(MathHelper.TwoPi) * 12f;
                dust.scale = 3f;
                dust.noGravity = true;
            }
            if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(3))
            {
                int count = Main.rand.Next(1, 4);
                for (int i = 0; i < count; i++)
                {
                    float angle = MathHelper.TwoPi * i / count + Main.rand.NextFloat(0.1f, 0.35f) * Main.rand.NextBool(2).ToDirectionInt();
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, angle.ToRotationVector2() * Main.rand.NextFloat(4f, 16f),
                        ModContent.ProjectileType<LegacyToxicannonDrop>(), Projectile.damage, 2.5f, Projectile.owner);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>Flak Toxicannon (ToxicannonDrop) : goutte d'acide qui se dirige vers les ennemis, Irradiated 3 s.</summary>
    public class LegacyToxicannonDrop : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Environment/AcidDrop";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.timeLeft = 420;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 17;
        }

        public override void AI()
        {
            NPC target = Projectile.Center.ClosestNPCAt(600f, !Projectile.tileCollide);
            if (target is not null)
            {
                float speed = System.Math.Max(5f, Projectile.velocity.Length());
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * speed, 0.085f);
            }
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            Projectile.tileCollide = Projectile.timeLeft <= 300;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position - Projectile.velocity, 2, 2, 154, 0f, 0f, 0, new Color(112, 150, 42, 127), 1f);
                dust.position.X -= 2f;
                dust.alpha = 38;
                dust.velocity = dust.velocity * 0.1f - Projectile.velocity * 0.025f;
                dust.scale = 2f;
            }
            return true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Irradiated>(), 180);

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], new Color(255, 255, 255, 127), 2);
            return false;
        }
    }
}
