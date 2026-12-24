using CalamityFandom.Common.Config;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Items.Weapons.Summon;
using CalamityMod.Projectiles.Summon;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Minion slots given by the pages, Full Fandom only.
    /// - Wiki: Cosmilamp.txt: 2 slots (Calamity: 1).
    /// - Wiki: Flowers of Mortality.txt: half a slot for each of the five flowers (Calamity: 3 slots in all).
    /// - Wiki: Void Concentration Staff.txt: 3 slots (Calamity: 4).
    /// </summary>
    public class FullFandomMinionSlots : GlobalProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => lateInstantiation && entity.ModProjectile is CosmilampMinion or FlowersOfMortalityPetal;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.StaffMinionSlotsRequired[ModContent.ItemType<Cosmilamp>()] = 2f;
            ItemID.Sets.StaffMinionSlotsRequired[ModContent.ItemType<FlowersOfMortality>()] = 2.5f;
            ItemID.Sets.StaffMinionSlotsRequired[ModContent.ItemType<VoidConcentrationStaff>()] = 3f;
        }

        public override void SetDefaults(Projectile projectile) => projectile.minionSlots = projectile.ModProjectile is CosmilampMinion ? 2f : 0.5f;

        private static void Check(Debug.SelfTest test)
        {
            float lamp = ContentSamples.ProjectilesByType[ModContent.ProjectileType<CosmilampMinion>()].minionSlots, petal = ContentSamples.ProjectilesByType[ModContent.ProjectileType<FlowersOfMortalityPetal>()].minionSlots;
            test.Expect(lamp == 2f && petal == 0.5f, $"minion slots of the pages: Cosmilamp {lamp}, flower of mortality {petal}");
        }
    }

    /// <summary>
    /// Wiki: Tactical Plague Engine.txt: the jet has a 66% chance not to consume its ammo (Calamity: 50%). Calamity already spares one shot out
    /// of two before this hook; the jet fires with a hidden P90 that deals summon damage.
    /// </summary>
    public class FullFandomPlagueJetAmmo : GlobalItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool CanConsumeAmmo(Item weapon, Item ammo, Player player) =>
            weapon.type != ModContent.ItemType<P90>() || !weapon.CountsAsClass(DamageClass.Summon) || Main.rand.NextFloat() < 0.68f;
    }
}
