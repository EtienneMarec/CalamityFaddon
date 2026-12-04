// Adapté de Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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

    /// <summary>
    /// Ion Blaster et Apoctosis Array (IonBlast, lot du 05/12, 145 ; refait par Calamity) : boule d'ions qui accélère puis
    /// explose (petite zone) ; Brimstone Flames 2 s. Taille et dégâts fixés au tir selon la mana (FullFandomRefontesMagic).
    /// </summary>
    public class LegacyIonBlast : ModProjectile
    {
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
            Projectile.alpha = 255;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 120;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.velocity *= 1.015f;
            Projectile.alpha = System.Math.Max(0, Projectile.alpha - 3);
            Lighting.AddLight(Projectile.Center, 1f, 0f, 0.2f);
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(32);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item92, Projectile.Center);
            int count = Main.rand.Next(15, 30);
            for (int i = 0; i < count; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.Center - Projectile.velocity / 2f, 0, 0, 130, 0f, 0f, 100);
                dust.velocity *= 2f;
                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 120);

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>
    /// Purge Guzzler (HolyLaser, lot du 05/12, 145 ; refait par Calamity) : rayon sacré instantané qui traverse deux ennemis,
    /// Holy Flames 3 s ; chaque ennemi touché fait une explosion de feu (On Fire! 3 s, LegacyDragonsBreathBlast rendue magique).
    /// </summary>
    public class LegacyHolyLaser : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 2;
            Projectile.extraUpdates = 100;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] <= 9f)
                return;
            Vector2 at = Projectile.position - Projectile.velocity * 0.25f;
            Dust dust = Dust.NewDustDirect(at, 1, 1, Main.rand.NextBool() ? 244 : 246, 0f, 0f, 0, default, 0.25f);
            dust.position = at;
            dust.scale = Main.rand.Next(70, 110) * 0.013f;
            dust.velocity *= 0.1f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile blast = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
                ModContent.ProjectileType<Ranged.LegacyDragonsBreathBlast>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0f, 0.85f + Main.rand.NextFloat() * 1.15f);
            blast.DamageType = DamageClass.Magic;
        }
    }

    /// <summary>Vitriolic Viper (VitriolicViperSpit, lot du 05/12, 145 ; refait par Calamity) : crachat acide, Sulphuric Poisoning 1 s.</summary>
    public class LegacyViperSpit : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Magic/VitriolicViperSpit";

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 14; i++)
                Dust.NewDustDirect(Projectile.position, 10, 10, DustID.Shadowflame).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 60);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 60);
    }

    /// <summary>
    /// Vitriolic Viper (VitriolicViperFang) : croc plus lent qui traverse trois ennemis (page ; quatre dans le code de
    /// 2.0.1.005), Sulphuric Poisoning 3 s.
    /// </summary>
    public class LegacyViperFang : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Magic/VitriolicViperFang";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
                Dust.NewDustDirect(Projectile.position, 10, 10, (int)CalamityDusts.SulphurousSeaAcid).noGravity = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 180);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 180);
    }

    /// <summary>
    /// Deathhail Staff (DeathhailBeam, lot du 05/12, 146) : le rayon de nébuleuse de Calamity, inchangé sauf ses effets :
    /// On Fire! 3 s et Frostburn 1,5 s (infobox ; God Slayer Inferno chez Calamity), huit ennemis au plus (page).
    /// </summary>
    public class LegacyDeathhailBeam : CalamityMod.Projectiles.Magic.DeathhailBeam, ILocalizedModType
    {
        public new string LocalizationCategory => "Projectiles";

        public override bool? CanHitNPC(NPC target) => Projectile.numHits >= 8 ? false : null;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.Frostburn, 90);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.Frostburn, 90);
        }
    }

    /// <summary>
    /// Primordial Ancient (Ancient, lot du 05/12, 146 ; refait par Calamity) : énorme souffle de poussière (sprite de
    /// 2.0.1.005, 6 images) qui traverse les blocs et cinq ennemis, éclate au sixième ; toutes les 30 mises à jour, trois
    /// petits souffles (LegacyAncientSmall, 50 % des dégâts) partent en éventail.
    /// </summary>
    public class LegacyAncient : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
            Projectile.penetrate = 6;
            Projectile.extraUpdates = 6;
            Projectile.timeLeft = 151;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.6f, 0.5f, 0f);
            if (Projectile.timeLeft % 30 == 0 && Projectile.owner == Main.myPlayer)
            {
                float spread = MathHelper.ToRadians(Main.rand.NextFloat(3f, 18f));
                for (int i = -1; i <= 1; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedBy(spread * i),
                        ModContent.ProjectileType<LegacyAncientSmall>(), (int)(Projectile.damage * 0.5f), Projectile.knockBack * 0.5f, Projectile.owner);
            }
            Animate(Projectile, 4, 2.0f, 1.25f, 3f, 2f, 1.5f, 1.1f, 2f, 1.5f);
        }

        /// <summary>Animation, rotation et poussière jaune (22) communes aux deux souffles (valeurs de 2.0.1.005).</summary>
        internal static void Animate(Projectile projectile, int start, float bigScale, float smallScale, float bigSpeed, float speed,
            float bigScale2, float smallScale2, float bigSpeed2, float speed2)
        {
            projectile.rotation += (System.Math.Abs(projectile.velocity.X) + System.Math.Abs(projectile.velocity.Y)) * 0.01f * projectile.direction;
            if (++projectile.frameCounter > 3)
            {
                projectile.frame = (projectile.frame + 1) % Main.projFrames[projectile.type];
                projectile.frameCounter = 0;
            }
            if (projectile.ai[0] > start && projectile.numUpdates % 2 == 0)
            {
                Dust dust = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, 22, projectile.velocity.X * 0.2f, projectile.velocity.Y * 0.2f, 100);
                if (Main.rand.NextBool(2))
                {
                    dust.noGravity = true;
                    dust.scale *= bigScale;
                    dust.velocity *= bigSpeed;
                }
                else
                    dust.scale *= smallScale;
                dust.velocity *= speed;
                // 2.0.1.005 recréait une poussière sans la garder et modifiait encore la première
                Dust.NewDust(projectile.position, projectile.width, projectile.height, 22, projectile.velocity.X * 0.2f, projectile.velocity.Y * 0.2f, 100);
                if (Main.rand.NextBool(3))
                {
                    dust.noGravity = true;
                    dust.scale *= bigScale2;
                    dust.velocity *= bigSpeed2;
                }
                else
                    dust.scale *= smallScale2;
                dust.velocity *= speed2;
            }
            projectile.ai[0]++;
            projectile.rotation += 0.3f * projectile.direction;
        }

        /// <summary>Tourbillon de poussière au bord du souffle.</summary>
        internal static void SwirlDust(Projectile projectile)
        {
            for (int i = 0; i < 20; i++)
            {
                Vector2 at = projectile.Center + Main.rand.NextVector2Circular(projectile.width / 2f, projectile.width / 2f);
                if ((at - projectile.Center).Length() <= 48f)
                    continue;
                Dust dust = Dust.NewDustDirect(at, 1, 1, 22);
                dust.noGravity = true;
                dust.fadeIn = 1f;
                Vector2 toCenter = projectile.Center - dust.position;
                dust.velocity = toCenter.SafeNormalize(Vector2.Zero).RotatedBy(-MathHelper.PiOver2) * toCenter.Length() * 0.04f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            SwirlDust(Projectile);
            return false;
        }
    }

    /// <summary>Primordial Ancient (Ancient2) : petit souffle de poussière (moitié de taille) qui traverse quatre ennemis.</summary>
    public class LegacyAncientSmall : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/Magic/LegacyAncient";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 6;

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 4;
            Projectile.extraUpdates = 12;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
            Projectile.scale = 0.5f;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.3f, 0.25f, 0f);
            LegacyAncient.Animate(Projectile, 7, 2f, 1.25f, 2f, 3f, 2.5f, 1.5f, 1.5f, 1.1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            int height = texture.Height / Main.projFrames[Type];
            Rectangle frame = new(0, height * Projectile.frame, texture.Width, height);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), frame, lightColor,
                Projectile.rotation, new Vector2(texture.Width / 2f, height / 2f), Projectile.scale, SpriteEffects.None, 0);
            LegacyAncient.SwirlDust(Projectile);
            return false;
        }
    }

    /// <summary>
    /// Thunderstorm (ThunderstormShot, lot du 05/12, 147 ; retiré de Calamity) : balle de plasma invisible très rapide
    /// (traînée de poussière verte) qui explose (petite zone, cercle vert) et fait pleuvoir cinq petites balles autour.
    /// </summary>
    public class LegacyThunderstormShot : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 25;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 9f)
                Trail(Projectile, 1f);
        }

        /// <summary>Traînée de poussières verte (107) et blanche (229).</summary>
        internal static void Trail(Projectile projectile, float scale)
        {
            for (int i = 0; i < 5; i++)
            {
                foreach (int type in new[] { 107, 229 })
                {
                    Dust dust = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, type, projectile.velocity.X, projectile.velocity.Y, 100, default, scale);
                    dust.velocity = Vector2.Zero;
                    dust.position -= projectile.velocity / 5f * i;
                    dust.noGravity = true;
                    dust.noLight = true;
                }
            }
        }

        /// <summary>Cercle décoratif de l'explosion.</summary>
        internal static void Ring(Projectile projectile, int type, float radius, float scale)
        {
            for (int i = 0; i < 36; i++)
            {
                Vector2 offset = (Vector2.Normalize(projectile.velocity) * new Vector2(projectile.width / 2f, projectile.height) * radius)
                    .RotatedBy((i - 17) * MathHelper.TwoPi / 36f);
                Dust dust = Dust.NewDustDirect(projectile.Center + offset * 2f, 0, 0, type, offset.X, offset.Y, 100, default, scale);
                dust.noGravity = true;
                dust.noLight = true;
                dust.velocity = offset;
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item125, Projectile.Center);
            if (Projectile.owner == Main.myPlayer)
                for (int i = 0; i < 5; i++)
                    CalamityUtils.ProjectileRain(Projectile.GetSource_FromThis(), Projectile.Center, 200f, 100f, 1500f, 1500f, 29f,
                        ModContent.ProjectileType<LegacyThunderstormShotSplit>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            Projectile.ExpandHitboxBy(36);
            if (Projectile.velocity != Vector2.Zero)
            {
                Ring(Projectile, 229, 1f, 1.2f);
                Ring(Projectile, 107, 0.75f, 1.2f);
            }
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
        }
    }

    /// <summary>Thunderstorm (ThunderstormShotSplit) : petite balle de plasma qui tombe, traverse les blocs pendant 3 s, puis explose.</summary>
    public class LegacyThunderstormShotSplit : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 15;
        }

        public override void AI()
        {
            if (Projectile.timeLeft < 420)
                Projectile.tileCollide = true;
            if (++Projectile.ai[0] > 6f)
                LegacyThunderstormShot.Trail(Projectile, 0.5f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item125, Projectile.position);
            Projectile.ExpandHitboxBy(16);
            if (Projectile.velocity != Vector2.Zero)
            {
                LegacyThunderstormShot.Ring(Projectile, 229, 0.75f, 0.6f);
                LegacyThunderstormShot.Ring(Projectile, 107, 0.5f, 0.6f);
            }
            Projectile.Damage();
        }
    }
}
