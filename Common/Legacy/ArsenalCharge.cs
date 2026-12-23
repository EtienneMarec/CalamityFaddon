using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Weapons.DraedonsArsenal;
using CalamityMod.Projectiles.DraedonsArsenal;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Wiki: Charge.txt — the weapons of Draedon's arsenal run on charge again, refilled at the Charging Station; Full Fandom only (Calamity
    /// removed it from its weapons, Calamity++ keeps it that way). Values of each weapon's page; Calamity still has the charge itself:
    /// consumption on use, damage formula, tooltip and station.
    /// </summary>
    public class ArsenalCharge : GlobalItem
    {
        /// <param name="Max">Maximum charge.</param>
        /// <param name="Use">Charge per use (0 for the weapons that take it while held out).</param>
        /// <param name="Alt">Charge per secondary use; 0 when it is free, -1 for the same as the primary one.</param>
        /// <param name="Frame">Charge per frame while the weapon is held out.</param>
        public readonly record struct Values(float Max, float Use, float Alt = -1f, float Frame = 0f);

        /// <summary>Below this ratio, the Phaseslayer deals 10% less damage.</summary>
        public const float PhaseslayerThreshold = 0.25f;
        public const float PhaseslayerBeam = 0.1f;

        private static Dictionary<int, Values> table;

        public static Dictionary<int, Values> Table => table ??= new()
        {
            [ModContent.ItemType<PulsePistol>()] = new(50f, 0.1f),
            [ModContent.ItemType<AqueousHunterDrone>()] = new(50f, 0.08f), // Star Swallower Containment Unit
            [ModContent.ItemType<ShortCircuit>()] = new(50f, 0.05f, 0f), // Taser
            [ModContent.ItemType<PulseGrenade>()] = new(85f, 0.004f), // Frequency Manipulator
            [ModContent.ItemType<HydraulicVoltCrasher>()] = new(85f, 0f, 0f, 0.002f),
            [ModContent.ItemType<HolofibreImmolator>()] = new(85f, 0.075f, 0f), // Matter Modulator
            [ModContent.ItemType<MountedScanner>()] = new(85f, 0.85f),
            [ModContent.ItemType<GalvanizingGlaive>()] = new(135f, 0.075f),
            [ModContent.ItemType<Nidhogg>()] = new(135f, 0.1125f, 0f), // Gauss Rifle
            [ModContent.ItemType<PulseTurretRemote>()] = new(135f, 1f),
            [ModContent.ItemType<SystemBane>()] = new(135f, 0.085f),
            [ModContent.ItemType<PhalanxSurge>()] = new(190f, 0.125f, 0f), // Heavy Laser Rifle
            [ModContent.ItemType<PlasmaCaster>()] = new(190f, 0.32f, 0.12f),
            [ModContent.ItemType<PulseDragon>()] = new(190f, 0.32f),
            [ModContent.ItemType<SnakeEyes>()] = new(190f, 1f),
            [ModContent.ItemType<WavePounder>()] = new(190f, 0.5f),
            [ModContent.ItemType<Phaseslayer>()] = new(250f, 0f, 0f, 0.005f),
            [ModContent.ItemType<PoleWarper>()] = new(250f, 1.25f),
            [ModContent.ItemType<PulseRifle>()] = new(250f, 0.24f),
            [ModContent.ItemType<TeslaCannon>()] = new(250f, 0.9f),
            [ModContent.ItemType<TheAnomalysNanogun>()] = new(250f, 0.8f, 0.375f),
        };

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override void Unload() => table = null;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem != null && Table.ContainsKey(entity.type);

        public override void SetDefaults(Item item)
        {
            Values values = Table[item.type];
            CalamityGlobalItem charge = item.Calamity();
            charge.UsesCharge = true;
            charge.MaxCharge = values.Max;
            charge.ChargePerUse = values.Use;
            charge.ChargePerAltUse = values.Alt;
        }

        // Weapons that take their charge while held out: Calamity checks nothing for a use that costs nothing
        public override bool CanUseItem(Item item, Player player) => Table[item.type].Frame is var frame && (frame == 0f || item.Calamity().Charge >= frame);

        public override void HoldItem(Item item, Player player)
        {
            float frame = Table[item.type].Frame;
            if (frame == 0f || player.whoAmI != Main.myPlayer || player.ownedProjectileCounts[item.shoot] <= 0)
                return;
            CalamityGlobalItem charge = item.Calamity();
            charge.Charge = Math.Max(0f, charge.Charge - frame);
            if (charge.Charge >= frame)
                return;
            foreach (Projectile projectile in Main.ActiveProjectiles)
                if (projectile.owner == player.whoAmI && projectile.type == item.shoot)
                    projectile.Kill();
        }

        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
        {
            if (item.ModItem is Phaseslayer && item.Calamity().ChargeRatio < PhaseslayerThreshold)
                damage *= 0.9f;
        }

        private static void Check(Debug.SelfTest test)
        {
            string[] wrong = Table.Where(p => ContentSamples.ItemsByType[p.Key].Calamity() is var c
                && !(c.UsesCharge && c.MaxCharge == p.Value.Max && c.ChargePerUse == p.Value.Use && c.ChargePerAltUse == p.Value.Alt)).Select(p => Lang.GetItemNameValue(p.Key)).ToArray();
            test.Expect(Table.Count == 21 && wrong.Length == 0, $"Charge: {Table.Count} weapons of the arsenal use it {string.Join(", ", wrong)}");

            Player player = new() { statMana = 200 };
            Item pistol = new(ModContent.ItemType<PulsePistol>());
            bool empty = ItemLoader.CanUseItem(pistol, player);
            pistol.Calamity().Charge = 50f;
            bool full = ItemLoader.CanUseItem(pistol, player);
            test.Expect(!empty && full && Math.Abs(pistol.Calamity().Charge - 49.9f) < 0.001f, $"Charge: the Pulse Pistol needs it and takes 0.1 per use ({pistol.Calamity().Charge})");

            Item blade = new(ModContent.ItemType<Phaseslayer>());
            bool unlit = ItemLoader.CanUseItem(blade, player);
            blade.Calamity().Charge = 60f;
            test.Expect(!unlit && ItemLoader.CanUseItem(blade, player) && blade.Calamity().ChargeRatio < PhaseslayerThreshold, "Charge: the Phaseslayer does not light up without it");
        }
    }

    /// <summary>Each homing beam of the Phaseslayer takes some charge too.</summary>
    public class PhaseslayerBeamCharge : GlobalProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ModContent.ProjectileType<PhaseslayerBeam>();

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.owner == Main.myPlayer && Main.player[projectile.owner].HeldItem is { ModItem: Phaseslayer } blade)
                blade.Calamity().Charge = Math.Max(0f, blade.Calamity().Charge - ArsenalCharge.PhaseslayerBeam);
        }
    }
}
