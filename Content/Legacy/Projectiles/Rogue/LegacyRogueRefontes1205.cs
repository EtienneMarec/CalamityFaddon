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

namespace CalamityFandom.Content.Legacy.Projectiles.Rogue
{
    /// <summary>
    /// Boomerangs Rogue de 2.0.1.005 (Glaive, Blazing Star ; lot du 05/12, 151 ; refaits par Calamity) : tournent, rebondissent
    /// sur les blocs puis reviennent au joueur après un temps fixe ou après 4 ennemis touchés (page ; traversent alors tout au
    /// retour). Frappe furtive : traverse tout. Sprite de l'arme (inchangé).
    /// </summary>
    public abstract class LegacyRogueBoomerang : ModProjectile
    {
        protected abstract int Lifetime { get; }
        protected abstract int ReboundTime { get; }
        protected abstract float ReturnSpeed { get; }
        protected abstract float ReturnAcceleration { get; }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Projectile.rotation += 0.4f * Projectile.direction;
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 8;
                SoundEngine.PlaySound(SoundID.Item7, Projectile.position);
            }
            if (Projectile.timeLeft < Lifetime - ReboundTime)
                Projectile.ai[0] = 1f;
            if (Projectile.ai[0] == 0f)
                return;

            Projectile.tileCollide = false;
            float speed = ReturnSpeed, accel = ReturnAcceleration;
            if (Projectile.Calamity().stealthStrike)
            {
                speed *= StealthReturnMultiplier;
                accel *= StealthReturnMultiplier;
            }
            Player owner = Main.player[Projectile.owner];
            float distance = Projectile.Distance(owner.Center);
            if (distance > 3000f)
            {
                Projectile.Kill();
                return;
            }
            Vector2 wanted = (owner.Center - Projectile.Center) / System.Math.Max(distance, 1f) * speed;
            Projectile.velocity.X = Approach(Projectile.velocity.X, wanted.X, accel);
            Projectile.velocity.Y = Approach(Projectile.velocity.Y, wanted.Y, accel);
            if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(owner.Hitbox))
                Projectile.Kill();
        }

        /// <summary>Retour plus rapide des frappes furtives (Glaive).</summary>
        protected virtual float StealthReturnMultiplier => 1f;

        internal static float Approach(float v, float wanted, float accel)
        {
            if (v < wanted)
            {
                v += accel;
                if (v < 0f && wanted > 0f)
                    v += accel;
            }
            else if (v > wanted)
            {
                v -= accel;
                if (v > 0f && wanted < 0f)
                    v -= accel;
            }
            return v;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Quatre ennemis touchés : retour (hors frappe furtive, qui traverse tout)
            if (!Projectile.Calamity().stealthStrike && ++Projectile.localAI[1] >= 4f)
                Projectile.ai[0] = 1f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            Projectile.ai[0] = 1f;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>Glaive (GlaiveProj) : revient après 45 images ; frappe furtive 80 % plus rapide, aussi au retour.</summary>
    public class LegacyGlaive : LegacyRogueBoomerang
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/Glaive";
        protected override int Lifetime => 180;
        protected override int ReboundTime => 45;
        protected override float ReturnSpeed => 10f * 1.6f;
        protected override float ReturnAcceleration => 1.4f;
        protected override float StealthReturnMultiplier => 1.8f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 16;
            Projectile.height = 16;
            DrawOffsetX = -10;
        }
    }

    /// <summary>Blazing Star (BlazingStarProj) : revient après 40 images, plus vite que la Glaive.</summary>
    public class LegacyBlazingStar : LegacyRogueBoomerang
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/BlazingStar";
        protected override int Lifetime => 1540;
        protected override int ReboundTime => 40;
        protected override float ReturnSpeed => 13f * 2.5f;
        protected override float ReturnAcceleration => 2f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 32;
            Projectile.ignoreWater = true;
        }
    }

    /// <summary>
    /// Toxicant Twister (ToxicantTwisterTwoPointZero, retiré de Calamity) : ralentit, puis après 40 images choisit la cible la
    /// plus proche et fonce dessus ; traverse blocs et ennemis ; un tiers des dégâts avant de viser ; revient au joueur après
    /// avoir touché sa cible. Frappe furtive : vise plus vite et lâche du sable (LegacyToxicantDust) toutes les 20 images.
    /// Sulphuric Poisoning 3 s.
    /// </summary>
    public class LegacyToxicantTwister : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/ToxicantTwister";
        private int targetIndex = -1;

        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 46;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
        }

        public override void AI()
        {
            if (Projectile.Calamity().stealthStrike)
            {
                if (Projectile.timeLeft % 20 == 0 && Main.myPlayer == Projectile.owner)
                {
                    for (int i = 0; i < 2; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedByRandom(0.1f) * -0.6f,
                            ModContent.ProjectileType<LegacyToxicantDust>(), (int)(Projectile.damage * 0.35), 0f, Projectile.owner);
                }
                Projectile.rotation += 0.06f * (Projectile.velocity.X > 0).ToDirectionInt();
            }
            Projectile.rotation += 0.4f * Projectile.direction;
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 8;
                SoundEngine.PlaySound(SoundID.Item7, Projectile.position);
            }
            Projectile.ai[1]++;
            if (Projectile.ai[0] != 0f)
            {
                Player owner = Main.player[Projectile.owner];
                float distance = Projectile.Distance(owner.Center);
                if (distance > 3000f)
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 wanted = (owner.Center - Projectile.Center) / System.Math.Max(distance, 1f) * 30f;
                Projectile.velocity.X = LegacyRogueBoomerang.Approach(Projectile.velocity.X, wanted.X, 1.4f);
                Projectile.velocity.Y = LegacyRogueBoomerang.Approach(Projectile.velocity.Y, wanted.Y, 1.4f);
                if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(owner.Hitbox))
                    Projectile.Kill();
            }
            else if (Projectile.ai[1] > 40f)
            {
                NPC target = Projectile.Center.ClosestNPCAt(1769f, true, true);
                if (target != null)
                {
                    Projectile.extraUpdates = 1;
                    targetIndex = target.whoAmI;
                    float homingVelocity = Projectile.Calamity().stealthStrike ? 30f : 20f;
                    Vector2 direction = Projectile.SafeDirectionTo(target.Center, Vector2.UnitY);
                    Projectile.velocity = (Projectile.velocity * 20f + direction * homingVelocity) / 21f;
                }
            }
            else
                Projectile.velocity *= 0.985f;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[1] <= 40f && Projectile.ai[0] != 1f)
                modifiers.SourceDamage /= 3f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (targetIndex == target.whoAmI)
                Projectile.ai[0] = 1f;
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 180);
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            for (int k = 0; k < 10; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, (int)CalamityDusts.SulphurousSeaAcid,
                    Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }
    }

    /// <summary>Sable des frappes furtives de la Toxicant Twister (ToxicantTwisterDust de 2.0.1.005) : Sulphuric Poisoning 2 s.</summary>
    public class LegacyToxicantDust : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            int idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 85, 0f, 0f, 100, default, 1f);
            Main.dust[idx].noGravity = true;
            Main.dust[idx].velocity *= 0f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 120);
    }
}
