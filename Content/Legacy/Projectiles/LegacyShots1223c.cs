// Terra Arrow, Terra Bullet, Icy Bullet: adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Items.Weapons.Melee;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityFandom.Content.Projectiles.Weapons1119z;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Projectiles.BaseProjectiles;
using CalamityMod.Projectiles.Ranged;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles
{
    /// <summary>Terra Arrow: speeds up until it explodes into two homing arrows (25% of the damage).</summary>
    public class LegacyTerraArrow : ModProjectile
    {
        /// <summary>Speed that makes it explode.</summary>
        private const float Limit = 22f;

        public override string Texture => "CalamityFandom/Assets/Overrides/Generated/Items/SproutingArrow";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.arrow = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // Page: shot from a Daedalus Stormbow, it only explodes on collision
            if (source is EntitySource_ItemUse_WithAmmo { Item.type: ItemID.DaedalusStormbow })
                Projectile.ai[0] = 1f;
            Projectile.velocity *= 0.5f;
        }

        public override void AI()
        {
            if (Projectile.FinalExtraUpdate() && Projectile.ai[0] == 0f)
            {
                // Page: explodes after about fifty blocks, sooner through a liquid
                Projectile.velocity *= Projectile.wet ? 1.07f : 1.036f;
                if (Projectile.velocity.Length() >= Limit)
                    Projectile.Kill();
            }
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item60, Projectile.Center);
            for (int i = 0; i < 3; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.TerraBlade, 0f, 0f, 100, default, 1.5f).velocity *= 1.2f;
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = 0; i < 2; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, CalamityUtils.RandomVelocity(100f, 70f, 100f), ModContent.ProjectileType<LegacyTerraArrowSplit>(),
                    Math.Max(1, (int)(Projectile.damage * 0.25f)), 0f, Projectile.owner);
        }
    }

    /// <summary>Short-lived homing arrow of the Terra Arrow.</summary>
    public class LegacyTerraArrowSplit : ModProjectile
    {
        public override string Texture => "CalamityFandom/Assets/Overrides/Generated/Items/SproutingArrow";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.arrow = true;
            Projectile.penetrate = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 120;
        }

        public override bool? CanHitNPC(NPC target) => Projectile.timeLeft < 90 && target.CanBeChasedBy(Projectile) ? null : false;

        public override void AI()
        {
            Projectile.alpha = Math.Max(0, Projectile.alpha - 10);
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            if (Projectile.timeLeft < 90)
                CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 450f, 12f, 20f);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 2; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.TerraBlade, 0f, 0f, 100, default, 1.2f).noGravity = true;
        }
    }

    /// <summary>Terra Bullet: splits into two to four homing shards (30% of the damage) on impact.</summary>
    public class LegacyTerraBullet : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 2;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 3;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0.4f, 0f);
            if (++Projectile.localAI[0] <= 4f)
                return;
            Projectile.alpha = Math.Max(0, Projectile.alpha - 17);
            Dust dust = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * 0.1f, DustID.GreenFairy, Vector2.Zero, 0, default, 0.8f);
            dust.noGravity = dust.noLight = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesFromEdge(Projectile, 0, lightColor);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item118, Projectile.position);
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = Main.rand.Next(2, 5); i > 0; i--)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, CalamityUtils.RandomVelocity(100f, 70f, 100f), ModContent.ProjectileType<LegacyTerraShard>(),
                    Math.Max(1, (int)(Projectile.damage * 0.3f)), 0f, Projectile.owner);
        }
    }

    /// <summary>Homing shard of the Terra Bullet.</summary>
    public class LegacyTerraShard : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/LegacyTerraBullet";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
        }

        public override bool? CanHitNPC(NPC target) => Projectile.timeLeft < 90 && target.CanBeChasedBy(Projectile) ? null : false;

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.alpha = Math.Max(0, Projectile.alpha - 85);
            Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * 0.1f, DustID.GreenFairy, Vector2.Zero, Projectile.alpha, default, 0.8f).noGravity = true;
            if (Projectile.localAI[0] == 0f)
                Projectile.localAI[0] = Projectile.velocity.Length();
            if (Projectile.timeLeft < 90)
                CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 450f, Projectile.localAI[0], 12f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesFromEdge(Projectile, 0, lightColor);
            return false;
        }
    }

    /// <summary>Icy Bullet: hits up to three enemies, then breaks into three to five ice shards (half of the damage).</summary>
    public class LegacyIcyBullet : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Ranged/HailstormBulletProj";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
            Projectile.timeLeft = 600;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.coldDamage = true;
            Projectile.penetrate = 3;
            Projectile.extraUpdates = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] > 4f && Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GemSapphire, Projectile.velocity.X, Projectile.velocity.Y).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<GlacialState>(), 30);

        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, Projectile.alpha);

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesFromEdge(Projectile, 0, lightColor);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = Main.rand.Next(3, 6); i > 0; i--)
            {
                Vector2 velocity = -Projectile.velocity * Main.rand.NextFloat(0.4f, 0.7f) + Main.rand.NextVector2Square(-8f, 8f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + velocity, velocity, ProjectileID.CrystalShard, Math.Max(1, Projectile.damage / 2), 0f, Projectile.owner);
            }
        }
    }

    /// <summary>
    /// Gilded exo arrow of the Heavenly Gale: falls faster and faster, then gusts to the right from its first enemy with a slash, and calls
    /// heavenly lightning on its trail 1.67 seconds later.
    /// </summary>
    public class LegacyGildedArrow : ModProjectile
    {
        private const int LightningDelay = 100;
        /// <summary>[technique] Twenty arrows fall per use, five times per second.</summary>
        private const int MaxBolts = 12, MaxSlashes = 12;

        public override string Texture => "CalamityMod/Projectiles/Ranged/ExoCrystalArrow";

        private bool Gusting => Projectile.ai[0] == 1f;
        private ref float Time => ref Projectile.ai[1];
        private Vector2 start;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.arrow = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.6f, 0.55f, 0.2f);
            if (!Gusting)
            {
                if (Projectile.velocity.Y < 26f)
                    Projectile.velocity.Y *= 1.03f;
                return;
            }
            if (++Time == 30f * Projectile.MaxUpdates)
            {
                // The gust is over: only its trail remains, until the lightning
                Projectile.velocity = Vector2.Zero;
                Projectile.friendly = false;
                Projectile.hide = true;
            }
            if (Time < LightningDelay * Projectile.MaxUpdates)
                return;
            int bolt = ModContent.ProjectileType<ExoLightningBolt>();
            if (Projectile.owner == Main.myPlayer && Main.player[Projectile.owner].ownedProjectileCounts[bolt] < MaxBolts)
            {
                Vector2 target = Vector2.Lerp(start, Projectile.Center, Main.rand.NextFloat());
                Vector2 from = target - Vector2.UnitY.RotatedByRandom(0.1f) * 1000f, velocity = (target - from).SafeNormalize(Vector2.UnitY) * 14f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, velocity, bolt, (int)(Projectile.damage * HeavenlyGale.LightningDamageFactor), 0f, Projectile.owner,
                    velocity.ToRotation(), Main.rand.Next(100));
            }
            Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Gusting)
                return;
            Projectile.ai[0] = 1f;
            Projectile.timeLeft = (LightningDelay + 5) * Projectile.MaxUpdates;
            Projectile.velocity = new Vector2(16f, 0f);
            start = Projectile.Center;
            Projectile.netUpdate = true;
            int slash = ModContent.ProjectileType<LegacyGaleSlash>();
            if (Main.player[Projectile.owner].ownedProjectileCounts[slash] < MaxSlashes)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, new Vector2(0.1f, 0f), slash, Projectile.damage / 2, 0f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], new Color(255, 225, 120, 60), 1);
            return false;
        }
    }

    /// <summary>Slash of an arrow of the Heavenly Gale that starts to gust.</summary>
    public class LegacyGaleSlash : LegacyDeathRip
    {
        protected override Color Tint => Main.rand.NextBool() ? Color.Gold : Color.Aquamarine;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => GravitonomyPike.Inflict(target);
    }

    /// <summary>Stream Gouge held in hand: ignores immunity frames and shoots a clone of itself.</summary>
    public class LegacyStreamGouge : BaseSpearProjectile, ILocalizedModType
    {
        public new string LocalizationCategory => "Projectiles";
        public override string Texture => "CalamityMod/Projectiles/Melee/Spears/StreamGougeProj";

        public override float InitialSpeed => 3f;
        public override float ReelbackSpeed => 2.4f;
        public override float ForwardSpeed => 0.95f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 90;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        public override Action<Projectile> EffectBeforeReelback => spear => Projectile.NewProjectile(spear.GetSource_FromThis(), spear.Center, spear.velocity.SafeNormalize(Vector2.UnitX) * 15f,
            ModContent.ProjectileType<LegacyEssenceSpear>(), spear.damage, spear.knockBack * 0.5f, spear.owner);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 300);
    }

    /// <summary>Spear clone of the Stream Gouge: pierces up to nine enemies; the first one (ai[0] = 0) turns into a portal after fifteen blocks.</summary>
    public class LegacyEssenceSpear : ModProjectile
    {
        private const float PortalDistance = 15 * 16f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 9;
            Projectile.timeLeft = 90;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 80) * Utils.GetLerpValue(0f, 20f, Projectile.timeLeft, true);

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 + MathHelper.PiOver4;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.1f, 0.6f);
            Projectile.ai[1] += Projectile.velocity.Length();
            if (Projectile.ai[0] != 0f || Projectile.ai[1] < PortalDistance)
                return;
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyEssencePortal>(), Projectile.damage,
                    Projectile.knockBack, Projectile.owner, Projectile.velocity.ToRotation());
            Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 300);
    }

    /// <summary>Portal of the Stream Gouge: sends clones at the nearest enemy, or straight ahead.</summary>
    public class LegacyEssencePortal : ModProjectile
    {
        private const int Lifetime = 40, FireRate = 10;

        public override string Texture => "CalamityMod/Projectiles/Melee/StreamGougePortal";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 60;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Lifetime;
        }

        public override void AI()
        {
            Projectile.Opacity = Utils.GetLerpValue(Lifetime, Lifetime - 6f, Projectile.timeLeft, true) * Utils.GetLerpValue(0f, 8f, Projectile.timeLeft, true);
            if (Projectile.owner != Main.myPlayer || Projectile.timeLeft % FireRate != 0)
                return;
            NPC target = Projectile.Center.ClosestNPCAt(800f);
            Vector2 direction = target == null ? Projectile.ai[0].ToRotationVector2().RotatedByRandom(0.3f) : Projectile.SafeDirectionTo(target.Center);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, direction * 18f, ModContent.ProjectileType<LegacyEssenceSpear>(), Projectile.damage,
                Projectile.knockBack, Projectile.owner, 1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            for (int i = 0; i < 2; i++)
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, (i == 0 ? Color.Cyan : Color.Fuchsia) with { A = 0 } * Projectile.Opacity,
                    Main.GlobalTimeWrappedHourly * (i == 0 ? 6f : -7f), texture.Size() * 0.5f, 1.3f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Vortex of the Subsuming Vortex: the one of the Calamitous Vortex, whose page describes the same effect.</summary>
    public class LegacySubsumingField : CalamitousVortexField
    {
        protected override int WeaponType => ModContent.ItemType<SubsumingVortex>();
    }
}
