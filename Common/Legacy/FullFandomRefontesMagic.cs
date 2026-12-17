using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityMod;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Sounds;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Magic weapons that Calamity remade after 2.0.1.005: same rule as <see cref="FullFandomRefontes"/> (Full Fandom
    /// only, behavior of 2.0.1.005 that the page describes; Calamity++ keeps the current weapon; stats: WikiStats).
    /// Projectiles in Content/Legacy/Projectiles/Magic/LegacyMagicRefontes1205.cs. Page tooltip
    /// (Mods.CalamityFandom.FullFandomRefontes.&lt;Name&gt;.Tooltip). Calamity's held weapons fire a proxy
    /// projectile that is never created (<see cref="LegacyShootProxy"/>): their CanUseItem counts that projectile.
    /// Batch of 05/12 (144):
    /// - Wiki: Downpour.txt — water stream that drops droplets (explosive sand stream in Calamity); same
    ///   projectile as our Storm Spray (Content/Legacy/Projectiles/Magic/WaterStream.cs), as in 2.0.1.005.
    /// - Wiki: Burning Sea.txt — fireball that bounces and turns into homing flames in water (held giant
    ///   fireball in Calamity); unusable underwater (page note).
    /// - Wiki: Primordial Earth.txt — large dust cloud that goes through blocks and bursts on enemies (two
    ///   sand blasts that join in Calamity).
    /// - Wiki: Wingman.txt — pistol: three stacked lasers that do not pierce (two Wingmen in orbit in Calamity).
    /// Batch of 05/12 (145):
    /// - Wiki: Ion Blaster.txt and Apoctosis Array.txt — ion balls that speed up and explode (Brimstone Flames 2 s);
    ///   damage from 20% to 160% and size from 75% to 150% depending on mana, at most 111% and 123.75% with Astral Injection
    ///   (held charge weapons in Calamity).
    /// - Wiki: Purge Guzzler.txt — three tight holy beams that pierce two enemies, fire explosion on each enemy.
    /// - Wiki: Vitriolic Viper.txt — nine fast spits and five piercing fangs (three enemies) in a tight fan.
    /// Batch of 05/12 (146):
    /// - Wiki: Primordial Ancient.txt — huge dust blast that goes through blocks and five enemies, with small
    ///   blasts in a fan (stones that give buffs in Calamity).
    /// Batch of 05/12 (148); Calamity gave them bursts (useTime &lt; useAnimation, reuseDelay): one shot per use:
    /// - Wiki: Sanguine Flare.txt — six to eight red orbs that go through blocks, wave and heal 1 HP.
    /// - Wiki: Shadowbolt Staff.txt — purple beam that bounces 8 times, stronger with each bounce and enemy.
    /// - Wiki: Viscera.txt — blood beam that bounces and heals more and more.
    /// - Wiki: Phantasmal Fury.txt — phantom soul that leaves homing phantoms and releases 8 when it bursts.
    /// - Wiki: Shadecrystal Barrage.txt (149) — one or two inaccurate crystals per shot, Frostburn 2 s, no ricochet.
    /// Batch of 05/12 (150):
    /// - Wiki: Plasma Rifle.txt — left click (5 times slower): plasma shot that explodes into toxic clouds, 88%
    ///   damage; right click (a quarter of the mana): fast plasma bolts, 115% (shots remade in Calamity).
    /// </summary>
    public class FullFandomRefontesMagic : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<Downpour>() || entity.type == ModContent.ItemType<BurningSea>()
                || entity.type == ModContent.ItemType<PrimordialEarth>() || entity.type == ModContent.ItemType<Wingman>()
                || IsIon(entity.type) || entity.type == ModContent.ItemType<PurgeGuzzler>() || entity.type == ModContent.ItemType<VitriolicViper>()
                || entity.type == ModContent.ItemType<PrimordialAncient>() || IsBurst(entity.type)
            || entity.type == ModContent.ItemType<PlasmaRifle>());

        private static readonly SoundStyle PlasmaBlast = new("CalamityMod/Sounds/Item/PlasmaBlast");
        private static readonly SoundStyle PlasmaBolt = new("CalamityMod/Sounds/Item/PlasmaBolt");

        /// <summary>Weapons of batch 148, with bursts in Calamity.</summary>
        private static bool IsBurst(int type) => type == ModContent.ItemType<SanguineFlare>() || type == ModContent.ItemType<ShadowboltStaff>()
            || type == ModContent.ItemType<Viscera>() || type == ModContent.ItemType<PhantasmalFury>()
            || type == ModContent.ItemType<ShadecrystalBarrage>();

        private static bool IsIon(int type) => type == ModContent.ItemType<IonBlaster>() || type == ModContent.ItemType<ApoctosisArray>();

        /// <summary>Ion Blaster: share of mana, capped at 65% with Astral Injection (2.0.1.005).</summary>
        private static float IonManaRatio(Player player)
        {
            float ratio = player.statManaMax2 > 0 ? (float)player.statMana / player.statManaMax2 : 0f;
            return player.Calamity().astralInjection ? MathHelper.Min(ratio, 0.65f) : ratio;
        }

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot;
            item.noUseGraphic = false;
            item.channel = false;
            item.noMelee = true;
            if (item.type == ModContent.ItemType<Downpour>())
            {
                item.shoot = ModContent.ProjectileType<WaterStream>(); // water stream of the ported Storm Spray
                item.UseSound = SoundID.Item13;
            }
            else if (item.type == ModContent.ItemType<BurningSea>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = SoundID.Item20;
            }
            else if (item.type == ModContent.ItemType<PrimordialEarth>())
            {
                item.shoot = ModContent.ProjectileType<LegacySupremeDust>();
                item.UseSound = SoundID.Item20;
            }
            else if (item.type == ModContent.ItemType<Wingman>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = SoundID.Item33;
            }
            else if (IsIon(item.type))
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = SoundID.Item91;
            }
            else if (item.type == ModContent.ItemType<PurgeGuzzler>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = CommonCalamitySounds.LaserCannonSound;
            }
            else if (item.type == ModContent.ItemType<VitriolicViper>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = SoundID.Item46;
            }
            else if (item.type == ModContent.ItemType<PrimordialAncient>())
            {
                item.shoot = ModContent.ProjectileType<LegacyAncient>();
                item.UseSound = SoundID.Item20;
            }
            else if (item.type == ModContent.ItemType<PlasmaRifle>())
            {
                item.shoot = ModContent.ProjectileType<LegacyPlasmaShot>();
                item.UseSound = PlasmaBlast;
            }
            else if (IsBurst(item.type))
            {
                // One shot per use (WikiStats keeps useTime = useAnimation, in both execution orders)
                item.useTime = item.useAnimation;
                item.reuseDelay = 0;
                item.useLimitPerAnimation = null;
                if (item.type == ModContent.ItemType<SanguineFlare>())
                {
                    item.shoot = ModContent.ProjectileType<LegacySanguineFlare>();
                    item.UseSound = SoundID.Item20;
                }
                else if (item.type == ModContent.ItemType<ShadowboltStaff>())
                {
                    item.shoot = ModContent.ProjectileType<LegacyShadowbolt>();
                    item.UseSound = SoundID.Item72;
                }
                else if (item.type == ModContent.ItemType<Viscera>())
                {
                    item.shoot = ModContent.ProjectileType<LegacyVisceraBeam>();
                    item.UseSound = SoundID.Item20;
                }
                else if (item.type == ModContent.ItemType<PhantasmalFury>())
                {
                    item.shoot = ModContent.ProjectileType<LegacyPhantasmalFury>();
                    item.UseSound = SoundID.Item43;
                }
                else
                {
                    item.shoot = ModContent.ProjectileType<LegacyShadecrystal>();
                    item.UseSound = SoundID.Item9;
                }
            }
        }

        public override Vector2? HoldoutOffset(int type)
        {
            if (type == ModContent.ItemType<IonBlaster>())
                return new Vector2(-5f, 0f);
            if (type == ModContent.ItemType<ApoctosisArray>())
                return new Vector2(-25f, 0f);
            return null;
        }

        // Purge Guzzler: Calamity refunds the mana when its held projectile does not exist (always, with the proxy)
        public override void OnConsumeMana(Item item, Player player, int manaConsumed)
        {
            if (item.type == ModContent.ItemType<PurgeGuzzler>() && player.ownedProjectileCounts[item.shoot] <= 0)
                player.statMana -= manaConsumed;
        }

        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (IsIon(item.type))
                damage = (int)(damage * (0.2f + 1.4f * IonManaRatio(player)));
            else if (item.type == ModContent.ItemType<PlasmaRifle>())
                position -= velocity.SafeNormalize(Vector2.UnitX) * 56f; // Calamity moves the firing point forward
        }

        // Burning Sea: no shooting underwater (page note); no more right click (Ion Blaster, Apoctosis Array)
        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<PlasmaRifle>())
            {
                // After Calamity's CanUseItem, which sets its own sounds
                item.UseSound = player.altFunctionUse == 2 ? PlasmaBolt : PlasmaBlast;
                return true;
            }
            return player.altFunctionUse != 2
                && (item.type != ModContent.ItemType<BurningSea>() || !(player.wet && !player.lavaWet && !player.honeyWet));
        }

        // Plasma Rifle: left click 5 times slower than the page's time, right click at the page's time (2.0.1.005);
        // cancels Calamity's ×5 on right click
        public override float UseSpeedMultiplier(Item item, Player player) => item.type == ModContent.ItemType<PlasmaRifle>() ? 0.2f : 1f;

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ModContent.ItemType<BurningSea>())
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyBrimstoneFireball>(), damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<Wingman>())
            {
                // Three stacked lasers that do not pierce
                for (int i = 0; i < 3; i++)
                {
                    Projectile laser = Projectile.NewProjectileDirect(source, position, velocity, ProjectileID.LaserMachinegunLaser, damage, knockback, player.whoAmI);
                    laser.penetrate = laser.maxPenetrate = 1;
                }
            }
            else if (IsIon(item.type))
                Projectile.NewProjectileDirect(source, position, velocity, ModContent.ProjectileType<LegacyIonBlast>(), damage, knockback, player.whoAmI).scale
                    = 0.75f + 0.75f * IonManaRatio(player);
            else if (item.type == ModContent.ItemType<PurgeGuzzler>())
            {
                // Central beam and two beams at ±0.025 rad
                for (int i = -1; i <= 1; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(0.025f * i), ModContent.ProjectileType<LegacyHolyLaser>(), damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<SanguineFlare>())
            {
                // Six to eight orbs, slightly spread speed
                int count = Main.rand.Next(6, 9);
                for (int i = 0; i < count; i++)
                    Projectile.NewProjectile(source, position, velocity + new Vector2(Main.rand.Next(-20, 21), Main.rand.Next(-20, 21)) * 0.05f, type, damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<PlasmaRifle>())
            {
                if (player.altFunctionUse == 2)
                    Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyPlasmaBolt>(), (int)(damage * 1.15f), knockback, player.whoAmI);
                else
                    Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyPlasmaShot>(), (int)(damage * 0.88f), knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<ShadecrystalBarrage>())
            {
                // One or two crystals, speed spread by ±2
                int count = Main.rand.Next(1, 3);
                for (int i = 0; i < count; i++)
                    Projectile.NewProjectile(source, position, velocity + new Vector2(Main.rand.Next(-40, 41), Main.rand.Next(-40, 41)) * 0.05f, type, damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<VitriolicViper>())
            {
                // Nine spits (165% speed, 70% damage and knockback) then five fangs, one degree apart
                for (int i = -4; i <= 4; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(i)) * 1.65f, ModContent.ProjectileType<LegacyViperSpit>(),
                        (int)(damage * 0.7f), knockback * 0.7f, player.whoAmI);
                for (int i = -2; i <= 2; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(i)), ModContent.ProjectileType<LegacyViperFang>(), damage, knockback, player.whoAmI);
            }
            else
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            string key = "Mods.CalamityFandom.FullFandomRefontes." + item.ModItem.Name + ".Tooltip";
            if (!Language.Exists(key))
                return;
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            string[] lines = Language.GetTextValue(key).Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }
}
