using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityMod.Items.SummonItems;
using CalamityMod.Items.SummonItems.Invasion;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Items that summon bosses and events, used as their page says in Full Fandom:
    /// Eye of Desolation at night only, Profaned Shard during the day only, Necroplasmic Beacon consumed, Caustic Tear kept.
    /// </summary>
    public class FullFandomSummonItems : GlobalItem
    {
        public override void Load() => SelfTest.ExtraChecks.Add(Check);

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull
            && (entity.type == ModContent.ItemType<EyeofDesolation>() || entity.type == ModContent.ItemType<ProfanedShard>()
                || entity.type == ModContent.ItemType<NecroplasmicBeacon>() || entity.type == ModContent.ItemType<CausticTear>());

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<NecroplasmicBeacon>())
                item.consumable = true;
            else if (item.type == ModContent.ItemType<CausticTear>())
            {
                item.consumable = false;
                item.maxStack = 1;
            }
        }

        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<EyeofDesolation>())
                return !Main.dayTime;
            return item.type != ModContent.ItemType<ProfanedShard>() || Main.dayTime;
        }

        private static void Check(SelfTest test)
        {
            bool full = FandomMode.IsFull;
            Item beacon = new(ModContent.ItemType<NecroplasmicBeacon>()), tear = new(ModContent.ItemType<CausticTear>());
            test.Expect(beacon.consumable == full, "Necroplasmic Beacon consommé en Full Fandom seulement");
            test.Expect(tear.consumable == !full && tear.maxStack == 1 == full, "Caustic Tear gardé en Full Fandom");
            bool day = Main.dayTime;
            foreach (bool now in new[] { true, false })
            {
                Main.dayTime = now;
                bool Allowed(int type) => !new Item(type).TryGetGlobalItem(out FullFandomSummonItems rule) || rule.CanUseItem(new Item(type), null);
                test.Expect(Allowed(ModContent.ItemType<EyeofDesolation>()) == (!full || !now), "Eye of Desolation, " + (now ? "jour" : "nuit"));
                test.Expect(Allowed(ModContent.ItemType<ProfanedShard>()) == (!full || now), "Profaned Shard, " + (now ? "jour" : "nuit"));
            }
            Main.dayTime = day;
        }
    }
}
