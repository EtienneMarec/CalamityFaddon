// Adapté de Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Magic
{
    /// <summary>
    /// Downpour (WaterStream, lot du 05/12, 144 ; retiré de Calamity) : jet d'eau qui retombe et traverse trois ennemis ;
    /// toutes les 20 mises à jour, il laisse une goutte (LegacyWaterStreamDrip) qui tombe.
    /// </summary>
    public class LegacyWaterStream : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 3;
            Projectile.extraUpdates = 2;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.ai[1] >= 4f)
                Projectile.tileCollide = true;
            if (Projectile.timeLeft % 20 == 0 && Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyWaterStreamDrip>(),
                    Projectile.damage, Projectile.knockBack, Projectile.owner);
            LegacyWaterStreamDrip.WaterAI(Projectile);
        }
    }

    /// <summary>Downpour (WaterStream2) : goutte d'eau qui tombe, un ennemi.</summary>
    public class LegacyWaterStreamDrip : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 80;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override void AI() => WaterAI(Projectile);

        /// <summary>Lumière, rétrécissement, gravité et poussière d'eau communs aux deux jets.</summary>
        internal static void WaterAI(Projectile projectile)
        {
            Lighting.AddLight(projectile.Center, 0f, 0.15f * (255 - projectile.alpha) / 255f, 0.25f * (255 - projectile.alpha) / 255f);
            projectile.scale -= 0.002f;
            if (projectile.scale <= 0f)
            {
                projectile.Kill();
                return;
            }
            if (projectile.ai[0] <= 3f)
            {
                projectile.ai[0]++;
                return;
            }
            projectile.velocity.Y += 0.075f;
            for (int i = 0; i < 3; i++)
            {
                Dust dust = Dust.NewDustDirect(projectile.position + new Vector2(14f), projectile.width - 28, projectile.height - 28, 14, 0f, 0f, 100, new Color(0, 255, 255), 1f);
                dust.noGravity = true;
                dust.velocity = dust.velocity * 0.1f + projectile.velocity * 0.5f;
                dust.position -= projectile.velocity / 3f * i;
            }
            if (Main.rand.NextBool(8))
            {
                Dust dust = Dust.NewDustDirect(projectile.position + new Vector2(16f), projectile.width - 32, projectile.height - 32, 14, 0f, 0f, 100, new Color(0, 255, 255), 0.5f);
                dust.velocity = dust.velocity * 0.25f + projectile.velocity * 0.5f;
            }
        }
    }

    /// <summary>
    /// Burning Sea (BrimstoneFireball, lot du 05/12, 144 ; refait par Calamity) : boule de feu qui tombe, rebondit trois fois,
    /// traverse deux ennemis et dure 5 s ; Brimstone Flames 2 s. Dans l'eau, elle devient trois ou quatre flammes à tête
    /// chercheuse à 135 % des dégâts (valeurs de la page ; 2.0.1.005 : deux ou trois à 85 %, une seule réserve de 4 pour
    /// les rebonds et les ennemis).
    /// </summary>
    public class LegacyBrimstoneFireball : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.25f, 0f, 0f);
            if (Projectile.wet && !Projectile.lavaWet && !Projectile.honeyWet)
            {
                if (Projectile.owner == Main.myPlayer)
                {
                    int count = Main.rand.Next(3, 5);
                    for (int i = 0; i < count; i++)
                    {
                        Vector2 velocity = new(Main.rand.NextFloat(-100f, 100f), Main.rand.NextFloat(-100f, -50f));
                        if (velocity.X == 0f)
                            velocity.X = 1f;
                        velocity = Vector2.Normalize(velocity) * Main.rand.NextFloat(7f, 10f);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.oldPosition + Projectile.Size / 2f, velocity,
                            ModContent.ProjectileType<LegacyBrimstoneHomer>(), (int)(Projectile.damage * 1.35f), 0f, Projectile.owner);
                    }
                }
                Projectile.Kill();
                return;
            }
            if (++Projectile.localAI[0] > 4f)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, (int)CalamityDusts.Brimstone, 0f, 0f, 100, default, 2f);
                dust.noGravity = true;
                dust.velocity *= 0f;
            }
            if (++Projectile.ai[0] > 5f)
            {
                Projectile.ai[0] = 5f;
                if (Projectile.velocity.Y == 0f && Projectile.velocity.X != 0f)
                {
                    Projectile.velocity.X *= 0.97f;
                    if (System.Math.Abs(Projectile.velocity.X) < 0.01f)
                    {
                        Projectile.velocity.X = 0f;
                        Projectile.netUpdate = true;
                    }
                }
                Projectile.velocity.Y += 0.2f;
                Projectile.rotation += (System.Math.Abs(Projectile.velocity.X) + System.Math.Abs(Projectile.velocity.Y)) * 0.1f * Projectile.direction;
            }
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            // Trois rebonds (localAI[1]), indépendants des ennemis traversés
            if (++Projectile.localAI[1] > 3f)
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            Projectile.velocity *= 0.8f;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnKill(int timeLeft) => SoundEngine.PlaySound(SoundID.Item20, Projectile.position);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 120);
    }

    /// <summary>Burning Sea (BrimstoneHomer) : petite flamme qui monte puis cherche les ennemis ; Brimstone Flames 2 s.</summary>
    public class LegacyBrimstoneHomer : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 180;
        }

        public override bool? CanHitNPC(NPC target) => Projectile.timeLeft < 150 && target.CanBeChasedBy(Projectile) ? null : false;

        public override void AI()
        {
            Projectile.rotation += 0.7f * Projectile.direction;
            Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, (int)CalamityDusts.Brimstone, 0f, 0f, 100).noGravity = true;
            if (Projectile.timeLeft < 150)
                CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 200f, 8f, 20f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 120);
    }

    /// <summary>
    /// Primordial Earth (SupremeDustProjectile, lot du 05/12, 144 ; refait par Calamity) : grand nuage de poussière qui
    /// traverse les blocs et quatre ennemis ; chaque ennemi touché fait éclater un petit nuage (LegacySupremeDustBurst).
    /// </summary>
    public class LegacySupremeDust : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 4;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 200;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6 * 4;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.95f, 0.85f, 0.01f);
            DustAI(Projectile, false);
        }

        /// <summary>Poussière de sable (32) des deux nuages, plus discrète pour l'éclat.</summary>
        internal static void DustAI(Projectile projectile, bool burst)
        {
            if (projectile.ai[0] > 7f)
            {
                float scale = projectile.ai[0] switch { 8f => 0.25f, 9f => 0.5f, 10f => 0.75f, _ => 1f };
                projectile.ai[0]++;
                for (int i = 0; i < (burst ? 4 : 2); i++)
                {
                    Dust dust = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, DustID.Sand, projectile.velocity.X * 0.2f, projectile.velocity.Y * 0.2f, 100);
                    bool big = Main.rand.NextBool(burst ? 3 : (i == 0 ? 2 : 3));
                    if (big)
                    {
                        dust.noGravity = !burst;
                        dust.scale *= burst ? (i < 2 ? 1f : 1.5f) : (i == 0 ? 4f : 6f);
                        dust.velocity *= 2f;
                    }
                    else
                        dust.scale *= burst ? (i < 2 ? 0.5f : 0.25f) : 2.5f;
                    dust.velocity *= 1.2f;
                    dust.scale *= scale;
                }
            }
            else
                projectile.ai[0]++;
            projectile.rotation += 0.3f * projectile.direction;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacySupremeDustBurst>(),
                    Projectile.damage, Projectile.knockBack, Projectile.owner);
        }
    }

    /// <summary>
    /// Primordial Earth (SupremeDustFlakProjectile) : éclat de poussière qui reste sur place environ une seconde (page ; 25
    /// images dans le code de 2.0.1.005) et blesse deux ennemis.
    /// </summary>
    public class LegacySupremeDustBurst : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6 * 4;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.35f, 0.3f, 0.01f);
            LegacySupremeDust.DustAI(Projectile, true);
        }
    }
}
