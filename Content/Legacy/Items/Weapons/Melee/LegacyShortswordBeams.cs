// Adapted from Calamity Mod (shortswords removed in 2022), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Melee
{
    /// <summary>Wiki: Caliburn.txt — Calamity's old Excalibur Shortsword, renamed by the Fandom; sparkling thrust.</summary>
    public class Caliburn : LegacyShortsword
    {
        protected override int Damage => 70;
        protected override int UseTime => 10;
        protected override float Knockback => 5.25f;
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellSilver => 720;
        protected override int StabProjectile => ModContent.ProjectileType<CaliburnProj>();
    }

    /// <summary>
    /// Wiki: True Caliburn.txt — the old True Excalibur Shortsword: each thrust fires a horizontal beam (left or
    /// right) that pierces twice.
    /// </summary>
    public class TrueCaliburn : LegacyShortsword
    {
        protected override int Damage => 130;
        protected override int UseTime => 12;
        protected override float Knockback => 5.75f;
        protected override int Rarity => ItemRarityID.Yellow;
        protected override int SellSilver => 1600;
        protected override int StabProjectile => ModContent.ProjectileType<TrueCaliburnProj>();
    }

    /// <summary>Wiki: True Night_s Stabber.txt — each thrust fires a horizontal night beam that pierces twice.</summary>
    public class TrueNightsStabber : LegacyShortsword
    {
        protected override int Damage => 310;
        protected override int UseTime => 16;
        protected override float Knockback => 6.25f;
        protected override int Rarity => ItemRarityID.Yellow;
        protected override int SellSilver => 1600;
        protected override int StabProjectile => ModContent.ProjectileType<TrueNightsStabberProj>();
    }

    /// <summary>Wiki: Terra Shiv.txt — each thrust fires a horizontal green blade that pierces three times.</summary>
    public class TerraShiv : LegacyShortsword
    {
        protected override int Damage => 140;
        protected override int UseTime => 13;
        protected override float Knockback => 6.5f;
        protected override int Rarity => ItemRarityID.Yellow;
        protected override int SellSilver => 1600;
        protected override int StabProjectile => ModContent.ProjectileType<TerraShivProj>();
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    using global::CalamityFandom.Content.Legacy.Items.Weapons.Melee;

    public class CaliburnProj : LegacyShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<Caliburn>();
        protected override int DustType => DustID.Enchanted_Gold;
    }

    /// <summary>Thrust that fires a horizontal beam on each hit (speed of the old shootSpeed, in the player's direction).</summary>
    public abstract class LegacyBeamShortswordProj : LegacyShortswordProj
    {
        protected abstract int BeamType { get; }
        protected abstract float BeamSpeed { get; }

        public override System.Action<Projectile> EffectBeforePullback => proj =>
        {
            Player owner = Main.player[Projectile.owner];
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.MountedCenter, new Vector2(BeamSpeed * owner.direction, 0f), BeamType,
                Projectile.damage, Projectile.knockBack, Projectile.owner);
        };
    }

    public class TrueCaliburnProj : LegacyBeamShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<TrueCaliburn>();
        protected override int DustType => DustID.Enchanted_Gold;
        protected override int BeamType => ModContent.ProjectileType<ShortBeam>();
        protected override float BeamSpeed => 16f;
    }

    public class TrueNightsStabberProj : LegacyBeamShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<TrueNightsStabber>();
        protected override int DustType => DustID.Shadowflame;
        protected override int BeamType => ModContent.ProjectileType<ShortNightBeam>();
        protected override float BeamSpeed => 25f;
    }

    public class TerraShivProj : LegacyBeamShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<TerraShiv>();
        protected override int DustType => DustID.TerraBlade;
        protected override int BeamType => ModContent.ProjectileType<ShortTerraBeam>();
        protected override float BeamSpeed => 12f;
    }

    /// <summary>
    /// Shortsword beam (AI of the vanilla blade beams: Light Beam, Terra Beam), drawn after a few frames, with its own
    /// light and dust; 7 frames between two hits on the same enemy (old "immune = 7").
    /// </summary>
    public abstract class LegacyShortBeam : ModProjectile
    {
        protected abstract int Pierce { get; }
        protected abstract int Lifetime { get; }
        protected abstract int BeamAI { get; }
        protected abstract int DustType { get; }
        protected abstract Vector3 Light { get; }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            AIType = BeamAI;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = Pierce;
            Projectile.timeLeft = Lifetime;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 7;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Light * ((255 - Projectile.alpha) / 255f));
            if (Main.rand.NextBool(5))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > Lifetime - 5)
                return false;
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation,
                texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 5; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }
    }

    /// <summary>True Caliburn beam (old True Excalibur Shortsword): pierces twice, stops on the third enemy.</summary>
    public class ShortBeam : LegacyShortBeam
    {
        protected override int Pierce => 3;
        protected override int Lifetime => 60;
        protected override int BeamAI => ProjectileID.LightBeam;
        protected override int DustType => 73;
        protected override Vector3 Light => new(0.2f, 0f, 0.2f);
    }

    /// <summary>True Night's Stabber beam: pierces twice.</summary>
    public class ShortNightBeam : LegacyShortBeam
    {
        protected override int Pierce => 3;
        protected override int Lifetime => 60;
        protected override int BeamAI => ProjectileID.TerraBeam;
        protected override int DustType => 21;
        protected override Vector3 Light => new(0f, 0.5f, 0.1f);
    }

    /// <summary>Terra Shiv blade: pierces three times, burst of green dust at the end.</summary>
    public class ShortTerraBeam : LegacyShortBeam
    {
        protected override int Pierce => 4;
        protected override int Lifetime => 120;
        protected override int BeamAI => ProjectileID.TerraBeam;
        protected override int DustType => 107;
        protected override Vector3 Light => new(0f, 0.75f, 0f);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            for (int i = 4; i < 31; i++)
            {
                Vector2 back = Projectile.oldVelocity * (30f / i);
                var dust = Dust.NewDustDirect(Projectile.oldPosition - back, 8, 8, 107, Projectile.oldVelocity.X, Projectile.oldVelocity.Y, 100, default, 1.8f);
                dust.noGravity = true;
                dust.velocity *= 0.5f;
                dust = Dust.NewDustDirect(Projectile.oldPosition - back, 8, 8, 107, Projectile.oldVelocity.X, Projectile.oldVelocity.Y, 100, default, 1.4f);
                dust.velocity *= 0.05f;
            }
        }
    }
}
