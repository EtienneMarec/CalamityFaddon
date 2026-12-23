using System;
using System.Linq;
using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Ammo;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Projectiles.Ranged;
using CalamityMod.Projectiles.Rogue;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Weapons and ammo whose page describes an older version (batch of 23/12): Full Fandom only, Calamity++ keeps Calamity's. Same rule as
    /// <see cref="FullFandomRefontes"/>. Projectiles: Content/Legacy/Projectiles/LegacyShots1223.cs. Tooltips: tools/gen_tooltips.py.
    /// - Wiki: Acid Round.txt — more damage the higher the target's defense (formula of the page); Plague for 3 seconds, around the target too.
    /// - Wiki: Verium Bullet.txt — a bullet (arrow in Calamity) that comes back on the enemy it hit, for half the damage.
    /// - Wiki: Napalm Arrow.txt — bursts into three lingering flames.
    /// - Wiki: Terra Disk.txt — up to three disks, smaller disks near enemies; stealth strike with orbiting disks.
    /// - Wiki: Terra Ray.txt — ray that hits several times, one to three bolts depending on the distance.
    /// - Wiki: Tome of Fates.txt — curved tentacles, one in seven of brimstone (150% damage).
    /// - Wiki: Old Lord Oathsword.txt — swung sword; critical hits cause a lava explosion on the target.
    /// - Wiki: Minigun.txt — fires bullets directly, 80% ammo saved.
    /// - Wiki: Metal Monstrosity.txt — stealth strikes throw spikes as they travel.
    /// - Wiki: Caustic Edge.txt — Venom on top of Poisoned.
    /// - Wiki: Bouncing Eyeball.txt — critical chance doubled during a Blood Moon; pierces 3 enemies, bounces 8 times.
    /// - Wiki: Illustrious Knives.txt — the knives restore mana and inflict God Slayer Inferno.
    /// </summary>
    public class FullFandomOldShots : GlobalItem
    {
        public const float MinigunAmmoSaved = 0.8f;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is BubonicRound or VeriumBolt or CinderArrow
            or SamsaraSlicer or Photosynthesis or Apathanull or OldLordClaymore or Kingsbane or MetalMonstrosity or TaintedBlade or BouncingEyeball;

        public override void SetDefaults(Item item)
        {
            switch (item.ModItem)
            {
                case VeriumBolt:
                    item.ammo = AmmoID.Bullet;
                    item.shoot = ModContent.ProjectileType<LegacyVeriumBullet>();
                    break;
                case CinderArrow:
                    item.shoot = ModContent.ProjectileType<LegacyNapalmArrow>();
                    break;
                case SamsaraSlicer:
                    item.shoot = ModContent.ProjectileType<LegacyTerraDisk>();
                    item.UseSound = SoundID.Item1;
                    break;
                case Photosynthesis:
                    item.shoot = ModContent.ProjectileType<LegacyTerraBeam>();
                    break;
                case Apathanull:
                    item.shoot = ModContent.ProjectileType<LegacyCosmicTentacle>();
                    item.UseSound = SoundID.Item103;
                    break;
                case MetalMonstrosity:
                    item.shoot = ModContent.ProjectileType<LegacyMetalChunk>();
                    break;
                case OldLordClaymore:
                    item.useStyle = ItemUseStyleID.Swing;
                    item.noMelee = false;
                    item.noUseGraphic = false;
                    item.channel = false;
                    item.UseSound = SoundID.Item1;
                    item.shoot = ProjectileID.None;
                    break;
                case Kingsbane:
                    item.channel = false;
                    item.noUseGraphic = false;
                    item.UseSound = SoundID.Item41;
                    item.shoot = ProjectileID.PurificationPowder; // replaced by the bullet
                    break;
            }
        }

        public override Vector2? HoldoutOffset(int type) => type == ModContent.ItemType<Kingsbane>() ? new Vector2(-10, 0) : null;

        // Three disks at a time; stealth strikes do not count
        public override bool CanUseItem(Item item, Player player) => item.ModItem is not SamsaraSlicer
            || Main.projectile.Count(p => p.active && p.owner == player.whoAmI && p.type == item.shoot && !p.Calamity().stealthStrike) < 3;

        public override void ModifyWeaponCrit(Item item, Player player, ref float crit)
        {
            if (item.ModItem is BouncingEyeball && Main.bloodMoon)
                crit *= 2f;
        }

        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            // Critical chance of the page instead of Calamity's triple knockback
            if (item.ModItem is BouncingEyeball && Main.bloodMoon)
                knockback /= 3f;
            if (item.ModItem is SamsaraSlicer && player.Calamity().StealthStrikeAvailable())
            {
                damage = (int)(damage * 0.9f);
                velocity *= 0.75f;
            }
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            switch (item.ModItem)
            {
                case SamsaraSlicer:
                case MetalMonstrosity:
                    bool stealth = player.Calamity().StealthStrikeAvailable();
                    Projectile.NewProjectileDirect(source, position, velocity, item.shoot, damage, knockback, player.whoAmI).Calamity().stealthStrike = stealth;
                    return false;
                case Photosynthesis:
                    Projectile.NewProjectile(source, position + velocity * 8f, velocity, item.shoot, damage, knockback, player.whoAmI);
                    return false;
                case Apathanull:
                    Vector2 aim = (velocity.SafeNormalize(Vector2.UnitX) * 4f + Main.rand.NextVector2Unit()).SafeNormalize(Vector2.UnitX) * velocity.Length();
                    static float Curve() => Main.rand.Next(10, 160) * 0.001f * Main.rand.NextBool().ToDirectionInt();
                    bool brimstone = Main.rand.NextBool(7);
                    Projectile.NewProjectile(source, position, aim, brimstone ? ModContent.ProjectileType<LegacyBrimstoneTentacle>() : item.shoot,
                        brimstone ? (int)(damage * 1.5f) : damage, knockback, player.whoAmI, Curve(), Curve());
                    return false;
                case Kingsbane:
                    // Calamity only consumes ammo while its held gun is out
                    FullFandomRefontes.ConsumeAmmo(player, item, MinigunAmmoSaved);
                    Vector2 spread = new Vector2(Main.rand.Next(-15, 16), Main.rand.Next(-15, 16)) * 0.05f;
                    Projectile.NewProjectile(source, position, velocity + spread, type, damage, knockback, player.whoAmI);
                    return false;
            }
            return true;
        }

        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.ModItem is TaintedBlade)
                target.AddBuff(BuffID.Venom, 240);
            else if (item.ModItem is OldLordClaymore && hit.Crit)
            {
                // Page: exactly the base damage of the weapon, no critical hit, only the target
                target.AddBuff(BuffID.OnFire, 600);
                SoundEngine.PlaySound(SoundID.Item14, target.Center);
                for (int i = 0; i < 30; i++)
                {
                    Dust dust = Dust.NewDustPerfect(target.Center, i % 3 == 0 ? DustID.Lava : DustID.Torch, Main.rand.NextVector2Circular(8f, 8f), 0, default, 2f);
                    dust.noGravity = i % 3 != 0;
                }
                if (target.active)
                    target.SimpleStrikeNPC(ContentSamples.ItemsByType[item.type].damage, hit.HitDirection);
            }
        }

        public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
        {
            if (item.ModItem is TaintedBlade)
                target.AddBuff(BuffID.Venom, 240);
        }
    }

    /// <summary>Projectiles of Calamity that only need their page's effect on top.</summary>
    public class FullFandomOldShotsProjectile : GlobalProjectile
    {
        /// <summary>[choix] "A significant amount" of mana per knife; the Moonstone Knives restore 3.</summary>
        public const int KnifeMana = 10;

        private static readonly FieldInfo Bounces = typeof(BouncingEyeballProjectile).GetField("Bounces", BindingFlags.Instance | BindingFlags.NonPublic);

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => lateInstantiation
            && entity.ModProjectile is BubonicRoundProj or IllustriousKnife or BouncingEyeballProjectile or BouncingEyeballProjectileStealthStrike;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override void SetDefaults(Projectile projectile)
        {
            if (projectile.ModProjectile is BouncingEyeballProjectile)
            {
                projectile.penetrate = 4;
                Bounces?.SetValue(projectile.ModProjectile, 8);
            }
            else if (projectile.ModProjectile is BouncingEyeballProjectileStealthStrike)
                projectile.timeLeft = 420;
        }

        /// <summary>Bonus damage of the Acid Round (formula of the page).</summary>
        public static float AcidBonus(int defense, int damage, int useTime) => Math.Max(0, defense) * 0.05f * (damage / 50f) * (useTime / 20f);

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (projectile.ModProjectile is not BubonicRoundProj)
                return;
            modifiers.ScalingArmorPenetration += -0.1f; // Calamity's own bonus, replaced by the page's
            modifiers.FlatBonusDamage += AcidBonus(target.defense, projectile.damage, Main.player[projectile.owner].HeldItem.useTime);
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.ModProjectile is BubonicRoundProj)
            {
                // [choix] The acid reaches enemies three blocks around
                foreach (NPC npc in Main.ActiveNPCs)
                    if (npc == target || npc.CanBeChasedBy(projectile) && npc.WithinRange(projectile.Center, 48f + npc.width / 2f))
                        npc.AddBuff(ModContent.BuffType<Plague>(), 180);
            }
            else if (projectile.ModProjectile is IllustriousKnife)
            {
                target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 600);
                Player owner = Main.player[projectile.owner];
                if (projectile.owner != Main.myPlayer || owner.statMana >= owner.statManaMax2)
                    return;
                owner.statMana = Math.Min(owner.statMana + KnifeMana, owner.statManaMax2);
                owner.ManaEffect(KnifeMana);
            }
        }

        private static void Check(Debug.SelfTest test)
        {
            static Item Of<T>() where T : ModItem => ContentSamples.ItemsByType[ModContent.ItemType<T>()];
            test.Expect(Of<VeriumBolt>().ammo == AmmoID.Bullet && Of<VeriumBolt>().shoot == ModContent.ProjectileType<LegacyVeriumBullet>(), "Verium Bullet: a bullet");
            Item[] weapons = { Of<CinderArrow>(), Of<SamsaraSlicer>(), Of<Photosynthesis>(), Of<Apathanull>(), Of<MetalMonstrosity>() };
            test.Expect(weapons.All(i => ProjectileLoader.GetProjectile(i.shoot)?.Mod is CalamityFandom), "Old shots: projectiles of the pages in place");
            test.Expect(Of<OldLordClaymore>() is { noMelee: false, shoot: 0, useStyle: ItemUseStyleID.Swing }, "Old Lord Oathsword: swung sword");
            test.Expect(Of<Kingsbane>() is { channel: false, useAmmo: > 0 }, "Minigun: fires bullets directly");
            Projectile eye = ContentSamples.ProjectilesByType[ModContent.ProjectileType<BouncingEyeballProjectile>()];
            test.Expect(eye.penetrate == 4 && Bounces?.GetValue(eye.ModProjectile) is 8, "Bouncing Eyeball: 3 enemies pierced, 8 bounces");
            test.Expect(Math.Abs(AcidBonus(100, 50, 20) - 5f) < 0.001f, "Acid Round: bonus damage of the page");
            test.Expect(LegacyTerraBeam.Bolts(0f, 1200f) == 1 && LegacyTerraBeam.Bolts(1200f, 1200f) == 3, "Terra Ray: one to three bolts");
        }
    }
}
