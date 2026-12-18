// Adapted from Calamity Mod (shortswords removed in 2022), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Melee
{
    /// <summary>
    /// Old Calamity shortsword (removed in 2022, before 2.0.1.005), ported as a thrust: wiki values, recipe and loot
    /// through the wiki systems, Shortflurry through the Shortstrike page.
    /// </summary>
    public abstract class LegacyShortsword : ModItem
    {
        protected abstract int Damage { get; }
        protected abstract int UseTime { get; }
        protected abstract float Knockback { get; }
        protected abstract int Rarity { get; }
        protected abstract int SellSilver { get; }
        protected abstract int StabProjectile { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.useAnimation = Item.useTime = UseTime;
            Item.width = Item.height = 32;
            Item.damage = Damage;
            Item.knockBack = Knockback;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shoot = StabProjectile;
            Item.shootSpeed = 2f;
            Item.value = Item.sellPrice(silver: SellSilver);
            Item.rare = Rarity;
        }
    }

    /// <summary>Wiki: Leeching Dagger.txt — an enemy hit releases a leech that seeks an enemy and heals 2 HP.</summary>
    public class LeechingDagger : LegacyShortsword
    {
        protected override int Damage => 33;
        protected override int UseTime => 15;
        protected override float Knockback => 5.25f;
        protected override int Rarity => ItemRarityID.Orange;
        protected override int SellSilver => 80;
        protected override int StabProjectile => ModContent.ProjectileType<LeechingDaggerProj>();
    }

    /// <summary>Wiki: Bloody Rupture.txt — an enemy killed releases a blood orb that seeks an enemy and heals 2 HP.</summary>
    public class BloodyRupture : LegacyShortsword
    {
        protected override int Damage => 33;
        protected override int UseTime => 15;
        protected override float Knockback => 5.5f;
        protected override int Rarity => ItemRarityID.Orange;
        protected override int SellSilver => 80;
        protected override int StabProjectile => ModContent.ProjectileType<BloodyRuptureProj>();
    }

    /// <summary>Wiki: Ancient Shiv.txt — an enemy killed releases a blue aura cloud (5 s, half damage, pierces endlessly).</summary>
    public class AncientShiv : LegacyShortsword
    {
        protected override int Damage => 35;
        protected override int UseTime => 12;
        protected override float Knockback => 6f;
        protected override int Rarity => ItemRarityID.Orange;
        protected override int SellSilver => 80;
        protected override int StabProjectile => ModContent.ProjectileType<AncientShivProj>();
    }

    /// <summary>
    /// Wiki: Tomatus.txt — Calamity's old Flameburst Shortsword (renamed Tomutus then Tomatus by the Fandom): an enemy
    /// hit explodes (Calamity explosion, 75% of the damage, On Fire! 3 s).
    /// </summary>
    public class Tomatus : LegacyShortsword
    {
        protected override int Damage => 35;
        protected override int UseTime => 15;
        protected override float Knockback => 5.5f;
        protected override int Rarity => ItemRarityID.Orange;
        protected override int SellSilver => 80;
        protected override int StabProjectile => ModContent.ProjectileType<TomatusProj>();
    }

    /// <summary>Wiki: Night_s Stabber.txt — an enemy hit releases a dark energy that seeks another enemy (full damage).</summary>
    public class NightsStabber : LegacyShortsword
    {
        protected override int Damage => 60;
        protected override int UseTime => 15;
        protected override float Knockback => 6.5f;
        protected override int Rarity => ItemRarityID.Orange;
        protected override int SellSilver => 80;
        protected override int StabProjectile => ModContent.ProjectileType<NightsStabberProj>();
    }

    /// <summary>Wiki: Eutrophic Shank.txt — each thrust throws an electric spark that stays on the ground (40% of the damage).</summary>
    public class EutrophicShank : LegacyShortsword
    {
        protected override int Damage => 35;
        protected override int UseTime => 14;
        protected override float Knockback => 4f;
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellSilver => 40;
        protected override int StabProjectile => ModContent.ProjectileType<EutrophicShankProj>();
    }
}

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    using global::CalamityFandom.Content.Legacy.Items.Weapons.Melee;

    public class LeechingDaggerProj : LegacyShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<LeechingDagger>();
        protected override int DustType => DustID.Demonite;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // "Upon hitting an enemy with it, it will release leech orbs"
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<LegacyHealingOrb>(),
                    HalfDamage, hit.Knockback, Projectile.owner, DustID.Demonite, 2f);
        }
    }

    public class BloodyRuptureProj : LegacyShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<BloodyRupture>();
        protected override int DustType => DustID.Blood;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // "Upon killing an enemy with it" (the old code did it on every hit; the wiki is authoritative)
            if (target.life <= 0 && Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<LegacyHealingOrb>(),
                    HalfDamage, hit.Knockback, Projectile.owner, DustID.Blood, 2f);
        }
    }

    public class AncientShivProj : LegacyShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<AncientShiv>();
        protected override int DustType => DustID.MagicMirror;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // "Upon killing an enemy with this sword, they will release a small blue aura cloud"
            if (target.life <= 0 && Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<BlueAura>(),
                    HalfDamage, hit.Knockback, Projectile.owner);
        }
    }

    public class EutrophicShankProj : LegacyShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<EutrophicShank>();
        protected override int DustType => 206;
        protected override int DustChance => 3;

        // The spark leaves on each thrust (Shoot of the old code: speed 10, slight spread, 40% of the damage)
        public override System.Action<Projectile> EffectBeforePullback => proj =>
        {
            Vector2 velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 10f + new Vector2(Main.rand.Next(-60, 61), Main.rand.Next(-60, 61)) * 0.05f;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<AquaticDischargeSpark>(),
                (int)(Projectile.damage * 0.4f), Projectile.knockBack, Projectile.owner);
        };
    }

    public class TomatusProj : LegacyShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<Tomatus>();
        protected override int DustType => DustID.Torch;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            if (Projectile.owner != Main.myPlayer)
                return;
            // "Hitting an enemy will make a small explosion": Calamity explosion (FuckYou), random size as before
            var boom = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero,
                ModContent.ProjectileType<CalamityMod.Projectiles.Typeless.FuckYou>(), (int)(Projectile.damage * 0.75f), hit.Knockback,
                Projectile.owner, 0f, 0.85f + Main.rand.NextFloat() * 1.15f);
            boom.DamageType = DamageClass.Melee;
        }
    }

    public class NightsStabberProj : LegacyShortswordProj
    {
        protected override int ItemType => ModContent.ItemType<NightsStabber>();
        protected override int DustType => DustID.Demonite;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<LegacyHealingOrb>(),
                    Projectile.damage, hit.Knockback, Projectile.owner, DustID.Demonite, 0f);
        }
    }

    /// <summary>Ancient Shiv blue aura cloud: still for 5 s, pierces endlessly, hits every 10 frames.</summary>
    public class BlueAura : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            for (int i = 0; i < 3; i++)
            {
                var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.MagicMirror, 0f, 0f, 100, default, 1.3f);
                dust.noGravity = true;
                dust.velocity *= 0f;
            }
        }
    }
}
