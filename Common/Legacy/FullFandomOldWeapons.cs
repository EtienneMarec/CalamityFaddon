using System;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Weapons.DraedonsArsenal;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Projectiles.Rogue;
using CalamityMod.Sounds;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Second batch of 23/12 of weapons whose page describes an older version: Full Fandom only, same rule as <see cref="FullFandomOldShots"/>.
    /// Projectiles: Content/Legacy/Projectiles/LegacyShots1223b.cs. Tooltips: tools/gen_tooltips.py. Charge: <see cref="ArsenalCharge"/>.
    /// - Wiki: Eradicator.txt — boomerang through blocks that fires nebula lasers; its stealth strike sticks to an enemy.
    /// - Wiki: Frequency Manipulator.txt — javelin spun around the player, then thrown; homing energies on each hit.
    /// - Wiki: Gauss Rifle.txt — one high velocity blast with a large explosion.
    /// - Wiki: Heavy Laser Rifle.txt — two orange beams at once.
    /// - Wiki: Matter Modulator.txt — three to five unstable matters, at full damage once they have bounced.
    /// - Wiki: Taser.txt — a hook that electrocutes an enemy before it comes back.
    /// - Wiki: Deep Sea Dumbbell.txt — swung dumbbell that drops two weights per enemy hit; flexing does nothing.
    /// - Wiki: Death_s Ascension.txt — the slash rips souls out of enemies; right click fires an even spread of five slashes that leave rips.
    /// </summary>
    public class FullFandomOldWeapons : GlobalItem
    {
        /// <summary>Damage, use time and velocity of the right click of the Death's Ascension, compared to its left click (1350, 30 and 24).</summary>
        public const float ScytheDamage = 290f / 1350f, ScytheSpeed = 30f / 16f, ScytheVelocity = 18f / 24f;

        private static readonly SoundStyle GaussSound = new("CalamityMod/Sounds/Item/MechGaussRifle");
        private static readonly SoundStyle LaserSound = new("CalamityMod/Sounds/Item/PhalanxSurgeShoot");

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is DimensionTearingDisk or PulseGrenade
            or Nidhogg or PhalanxSurge or HolofibreImmolator or ShortCircuit or DeepSeaDumbbell or DeathsAscension;

        private static bool OldGun(Item item) => item.ModItem is Nidhogg or PhalanxSurge or HolofibreImmolator;

        public override void SetDefaults(Item item)
        {
            if (OldGun(item))
            {
                // Calamity only allows one projectile of item.shoot at a time: Shoot replaces this one
                item.shoot = ProjectileID.PurificationPowder;
                item.channel = false;
                item.noUseGraphic = false;
                item.autoReuse = true;
                item.UseSound = item.ModItem is Nidhogg ? GaussSound : item.ModItem is PhalanxSurge ? LaserSound : CommonCalamitySounds.PlasmaBoltSound;
            }
            switch (item.ModItem)
            {
                case DimensionTearingDisk:
                    item.shoot = ModContent.ProjectileType<LegacyEradicator>();
                    break;
                case PulseGrenade:
                    // Calamity empties the stealth while a projectile of item.shoot is out
                    item.shoot = ProjectileID.PurificationPowder;
                    item.channel = false;
                    item.autoReuse = true;
                    item.UseSound = SoundID.Item1;
                    break;
                case ShortCircuit:
                    item.shoot = ModContent.ProjectileType<LegacyTaserHook>();
                    item.UseSound = CommonCalamitySounds.PlasmaBoltSound;
                    break;
                case DeepSeaDumbbell:
                    item.shoot = ProjectileID.None;
                    break;
            }
        }

        public override Vector2? HoldoutOffset(int type) => type == ModContent.ItemType<PhalanxSurge>() ? new Vector2(-20, 0) : null;

        public override bool CanUseItem(Item item, Player player)
        {
            bool alt = player.altFunctionUse == 2;
            switch (item.ModItem)
            {
                case PulseGrenade:
                    return player.ownedProjectileCounts[ModContent.ProjectileType<LegacyFrequencyManipulator>()] <= 0;
                case ShortCircuit:
                    return !alt && player.ownedProjectileCounts[item.shoot] <= 0;
                case DeepSeaDumbbell:
                    // Calamity throws it: here, the dumbbell itself hits
                    item.noMelee = item.noUseGraphic = false;
                    return true;
                default:
                    return !alt || !OldGun(item);
            }
        }

        // Calamity takes the charge before it knows that the javelin already out blocks the use
        public override void HoldItem(Item item, Player player)
        {
            if (item.ModItem is PulseGrenade)
                item.Calamity().ChargePerUse = player.ownedProjectileCounts[ModContent.ProjectileType<LegacyFrequencyManipulator>()] > 0 ? 0f : ArsenalCharge.Table[item.type].Use;
        }

        public override float UseSpeedMultiplier(Item item, Player player) => item.ModItem is DeathsAscension && player.altFunctionUse == 2 ? ScytheSpeed : 1f;

        // "Purely visual, and does not affect the weapon in any way"
        public override bool? CanHitNPC(Item item, Player player, NPC target) => item.ModItem is DeepSeaDumbbell && player.altFunctionUse == 2 ? false : null;

        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.ModItem is not DeepSeaDumbbell)
                return;
            target.AddBuff(ModContent.BuffType<HadopelagicPressure>(), 120);
            SoundEngine.PlaySound(SoundID.NPCDeath43 with { Volume = 0.35f }, target.Center);
            int damage = Math.Max(1, (int)(player.GetWeaponDamage(item) * 0.05f));
            for (int i = -1; i <= 1; i += 2)
                Projectile.NewProjectile(player.GetSource_OnHit(target), target.Top, new Vector2(i * Main.rand.NextFloat(1.5f, 4f), -Main.rand.NextFloat(3f, 6f)),
                    ModContent.ProjectileType<DeepSeaDumbbellWeight>(), damage, item.knockBack * 0.25f, player.whoAmI);
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = item.CountsAsClass<RogueDamageClass>() && player.Calamity().StealthStrikeAvailable();
            void Fire<T>(Vector2 speed, float ai0 = 0f) where T : ModProjectile
                => Projectile.NewProjectile(source, position, speed, ModContent.ProjectileType<T>(), damage, knockback, player.whoAmI, ai0);
            switch (item.ModItem)
            {
                case DimensionTearingDisk:
                    // Stealth multiplier of the old disk (0.5) instead of the new one's (1.3)
                    Projectile disk = Projectile.NewProjectileDirect(source, position, velocity, item.shoot, stealth ? (int)(damage * 0.5f / 1.3f) : damage, knockback, player.whoAmI);
                    if (stealth)
                    {
                        disk.timeLeft += LegacyEradicator.StealthLifetime;
                        disk.Calamity().stealthStrike = true;
                    }
                    return false;
                case PulseGrenade:
                    // Page: 90% damage for a stealth strike; Calamity already multiplies it by 0.85
                    Projectile.NewProjectileDirect(source, position, velocity, ModContent.ProjectileType<LegacyFrequencyManipulator>(),
                        stealth ? (int)(damage * 0.9f / 0.85f) : damage, knockback, player.whoAmI).Calamity().stealthStrike = stealth;
                    return false;
                case Nidhogg:
                    Fire<LegacyGaussBlast>(velocity);
                    return false;
                case PhalanxSurge:
                    for (int i = 0; i < 2; i++)
                        Fire<LegacyHeavyLaser>(velocity.SafeNormalize(Vector2.UnitX) * 5f + new Vector2(Main.rand.Next(-1, 2), Main.rand.Next(-1, 2)) * 0.05f, i);
                    return false;
                case HolofibreImmolator:
                    for (int i = Main.rand.Next(3, 6); i > 0; i--)
                        Fire<LegacyUnstableMatter>(velocity.RotatedByRandom(0.4f) * Main.rand.NextFloat(0.8f, 1.3f));
                    return false;
                case ShortCircuit:
                    Fire<LegacyTaserHook>(velocity);
                    return false;
                case DeathsAscension when player.altFunctionUse == 2:
                    damage = (int)(damage * ScytheDamage);
                    for (int i = -2; i <= 2; i++) // [choix] 12 degrees between two slashes
                        Fire<DeathsAscensionProjectile>(velocity.RotatedBy(MathHelper.ToRadians(12f * i)) * ScytheVelocity);
                    return false;
            }
            return true;
        }

        private static void Check(Debug.SelfTest test)
        {
            static Item Of<T>() where T : ModItem => ContentSamples.ItemsByType[ModContent.ItemType<T>()];
            Item[] guns = { Of<Nidhogg>(), Of<PhalanxSurge>(), Of<HolofibreImmolator>(), Of<PulseGrenade>() };
            test.Expect(guns.All(i => !i.channel && i.useTime == i.useAnimation && i.shoot == ProjectileID.PurificationPowder), "Old weapons: one shot per use");
            test.Expect(Of<ShortCircuit>().shoot == ModContent.ProjectileType<LegacyTaserHook>() && Of<ShortCircuit>().useTime == Of<ShortCircuit>().useAnimation, "Taser: only the hook");
            test.Expect(Of<DimensionTearingDisk>().shoot == ModContent.ProjectileType<LegacyEradicator>() && Of<DeepSeaDumbbell>().shoot == 0, "Eradicator and Deep Sea Dumbbell of the pages");

            // Calamity reads its own data on the owner of each projectile: the empty player of the server has none
            Player saved = Main.player[Main.myPlayer], player = Main.player[Main.myPlayer] = new Player { whoAmI = Main.myPlayer };
            int Count(int type, Action fire)
            {
                bool[] before = Main.projectile.Select(p => p.active).ToArray();
                fire();
                int count = 0;
                foreach (Projectile projectile in Main.projectile.Where((p, i) => p.active && i < before.Length && !before[i]))
                {
                    count += projectile.type == type ? 1 : 0;
                    projectile.active = false;
                }
                return count;
            }
            int Fired<TItem, TShot>(int alt = 0) where TItem : ModItem where TShot : ModProjectile
            {
                Item item = new(ModContent.ItemType<TItem>());
                player.altFunctionUse = alt;
                int count = Count(ModContent.ProjectileType<TShot>(), () => ItemLoader.Shoot(item, player, new EntitySource_ItemUse_WithAmmo(player, item, 0), new Vector2(3200f, 1600f),
                    new Vector2(10f, 0f), item.shoot, 100, 1f));
                player.altFunctionUse = 0;
                return count;
            }
            int blast = Fired<Nidhogg, LegacyGaussBlast>(), lasers = Fired<PhalanxSurge, LegacyHeavyLaser>(), matter = Fired<HolofibreImmolator, LegacyUnstableMatter>(),
                hook = Fired<ShortCircuit, LegacyTaserHook>(), javelin = Fired<PulseGrenade, LegacyFrequencyManipulator>(), scythes = Fired<DeathsAscension, DeathsAscensionProjectile>(2);
            Main.player[Main.myPlayer] = saved;
            test.Expect(blast == 1 && lasers == 2 && matter is >= 3 and <= 5 && hook == 1 && javelin == 1 && scythes == 5,
                $"Old weapons: projectiles fired ({blast} blast, {lasers} lasers, {matter} matters, {hook} hook, {javelin} javelin, {scythes} slashes)");
        }
    }

    /// <summary>Souls and rips of the Death's Ascension instead of Calamity's rift.</summary>
    public class DeathsAscensionSouls : GlobalProjectile
    {
        /// <summary>[technique] The slash hits every enemy several times per second.</summary>
        private const int MaxSouls = 30;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => lateInstantiation && entity.ModProjectile is DeathsAscensionSwing or DeathsAscensionProjectile;

        public override bool PreAI(Projectile projectile)
        {
            // ai[2]: time before Calamity's swing can open a rift
            if (projectile.ModProjectile is DeathsAscensionSwing)
                projectile.ai[2] = 10f;
            return true;
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.owner != Main.myPlayer)
                return;
            IEntitySource source = projectile.GetSource_OnHit(target);
            if (projectile.ModProjectile is DeathsAscensionProjectile)
            {
                Projectile.NewProjectile(source, target.Center, Main.rand.NextVector2CircularEdge(0.1f, 0.1f), ModContent.ProjectileType<LegacyDeathRip>(),
                    Math.Max(1, projectile.damage / 5), 0f, projectile.owner);
                return;
            }
            int healing = ModContent.ProjectileType<LegacyHealingSoul>(), blue = ModContent.ProjectileType<PhantasmalSoulBlue>();
            Player player = Main.player[projectile.owner];
            if (player.ownedProjectileCounts[healing] + player.ownedProjectileCounts[blue] >= MaxSouls)
                return;
            // Out of the back of the enemy
            Vector2 back = new((target.Center.X > player.Center.X).ToDirectionInt(), 0f);
            for (int i = Main.rand.Next(3, 6); i > 0; i--)
            {
                bool heals = Main.rand.NextBool();
                Projectile soul = Projectile.NewProjectileDirect(source, target.Center, back.RotatedByRandom(0.6f) * Main.rand.NextFloat(6f, 10f), heals ? healing : blue,
                    heals ? 0 : Math.Max(1, projectile.damage / 10), 0f, projectile.owner);
                soul.DamageType = DamageClass.Melee;
            }
        }
    }
}
