using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityMod;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Items of Calamity that stack on their wiki page and no longer do in the game.
    /// Thrown weapons: consumable stacks in Full Fandom, recovered like on their page; in Calamity++ they stay reusable, so they are crafted,
    /// dropped and asked for by recipes one at a time.
    /// Materials: they stack in both modes, since the wiki recipes ask for dozens or thousands of them.
    /// </summary>
    public class PageStacks : GlobalItem
    {
        /// <summary>Weapon → chance of getting it back once thrown.</summary>
        private static readonly Dictionary<string, float> Thrown = new()
        {
            ["AdamantiteThrowingAxe"] = 0.5f, ["CobaltKunai"] = 0.5f, ["CrystalPiercer"] = 0.5f, ["FantasyTalisman"] = 0f, ["FeatherKnife"] = 0.5f,
            ["FrostyFlare"] = 0f, ["GelDart"] = 0.5f, ["HardenedHoneycomb"] = 0.5f, ["IceStar"] = 0f, ["InfernalKris"] = 0.25f, ["IronFrancisca"] = 0.25f,
            ["LeadTomahawk"] = 0.25f, ["MythrilKnife"] = 0.5f, ["NastyCholla"] = 0f, ["OrichalcumSpikedGemstone"] = 0.5f, ["PalladiumJavelin"] = 0.5f,
            ["Plaguenade"] = 0f, ["RotBall"] = 0.5f, ["SludgeSplotch"] = 0f, ["TarragonThrowingDart"] = 0.5f, ["TitaniumShuriken"] = 0.5f,
            ["ToothBall"] = 0.5f, ["UrchinStinger"] = 0.5f, ["WebBall"] = 0f, ["WulfrumKnife"] = 0.5f
        };

        /// <summary>Same, but their stack in Full Fandom is handled elsewhere or belongs to another item.</summary>
        private static readonly HashSet<string> OtherThrown = new() { "ShardofAntumbra", "DoomsdayDevice", "WulfrumScrewdriver" };

        private static readonly HashSet<string> Materials = new() { "DeliciousMeat", "ProfanedCore", "FishofEleum", "SunbeamFish" };

        private static bool IsThrown(Item item) => item.ModItem?.Mod is CalamityMod.CalamityMod && Thrown.ContainsKey(item.ModItem.Name);

        public override void Load() => SelfTest.ExtraChecks.Add(Check);

        public override bool AppliesToEntity(Item item, bool lateInstantiation) => lateInstantiation
            && (IsThrown(item) && FandomMode.IsFull || item.ModItem?.Mod is CalamityMod.CalamityMod && Materials.Contains(item.ModItem.Name));

        public override void SetDefaults(Item item)
        {
            item.maxStack = Item.CommonMaxStack;
            if (IsThrown(item))
                item.consumable = true;
            else if (FandomMode.IsFull && item.ModItem.Name == "DeliciousMeat")
            {
                item.consumable = true;
                item.buffTime = 2 * 60 * 60 * 60;
            }
        }

        /// <summary>Weapon that the wiki counts by the stack and that is a single reusable item in this mode.</summary>
        public static bool IsSingle(int type) => ItemLoader.GetItem(type) is { } item && item.Mod is CalamityMod.CalamityMod
            && (Thrown.ContainsKey(item.Name) || OtherThrown.Contains(item.Name)) && new Item(type).maxStack == 1;

        /// <summary>Quantity of the page, or one for a weapon that does not stack in this mode.</summary>
        public static int Quantity(int type, int quantity) => IsSingle(type) ? 1 : quantity;

        private static readonly FieldInfo DropId = StackField("itemID"), DropMin = StackField("minQuantity"), DropMax = StackField("maxQuantity");

        private static FieldInfo StackField(string name) =>
            typeof(WeightedItemStack).GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        /// <summary>Quantity of a weapon in a grouped roll of Calamity ("at least one of these weapons"); false: not in this rule.</summary>
        public static bool SetGroupQuantity(IEnumerable<Terraria.GameContent.ItemDropRules.IItemDropRule> rules, int item, int min, int max)
        {
            bool found = false;
            foreach (var rule in rules)
            {
                if (rule is DropHelper.AllOptionsAtOnceWithPityDropRule group)
                    for (int i = 0; i < group.stacks.Length; i++)
                    {
                        object stack = group.stacks[i];
                        if ((int)DropId.GetValue(stack) != item)
                            continue;
                        DropMin.SetValue(stack, min);
                        DropMax.SetValue(stack, max);
                        group.stacks[i] = (WeightedItemStack)stack;
                        found = true;
                    }
                found |= SetGroupQuantity(rule.ChainedRules.Select(c => c.RuleToChain), item, min, max);
            }
            return found;
        }

        /// <summary>Balls that these bosses drop directly, in the same roll as their other weapons (bags: WikiLoot).</summary>
        public static void SetBossQuantities()
        {
            if (!FandomMode.IsFull)
                return;
            foreach (var (boss, ball) in new[] { ("HiveMind", "RotBall"), ("PerforatorHive", "ToothBall") })
                SetGroupQuantity(Main.ItemDropsDB.GetRulesForNPCID(ModContent.Find<ModNPC>("CalamityMod", boss).Type, false), ModContent.Find<ModItem>("CalamityMod", ball).Type, 30, 50);
        }

        private static void Check(SelfTest test)
        {
            bool full = FandomMode.IsFull;
            foreach (string name in Thrown.Keys)
            {
                bool known = ModContent.TryFind("CalamityMod", name, out ModItem found);
                Item weapon = new(known ? found.Type : 0);
                test.Expect(known && weapon.consumable == full && weapon.maxStack == (full ? 9999 : 1), $"piles : {name}, consommable {weapon.consumable}, pile {weapon.maxStack}");
            }
            if (full)
                foreach (string boss in new[] { "HiveMind", "PerforatorHive" })
                    test.Expect(Main.ItemDropsDB.GetRulesForNPCID(ModContent.Find<ModNPC>("CalamityMod", boss).Type, false).SelectMany(r =>
                    {
                        var rates = new List<Terraria.GameContent.ItemDropRules.DropRateInfo>();
                        r.ReportDroprates(rates, new(1f));
                        return rates;
                    }).Any(d => d.stackMin == 30 && d.stackMax == 50), $"piles : {boss} lâche 30 à 50 boules");
            var bad = Main.recipe.Where(r => !r.Disabled && (r.createItem.stack > 1 && IsSingle(r.createItem.type) || r.requiredItem.Any(i => i.stack > 1 && IsSingle(i.type))))
                .Select(r => r.createItem.Name).Distinct().ToList();
            test.Expect(bad.Count == 0, $"piles : recettes par lots d'une arme qui ne s'empile pas : {string.Join(", ", bad)}");
        }

        /// <summary>Gives a thrown weapon back when its projectile dies, like its page says. The projectiles of 2022 already do it themselves.</summary>
        private class Recovery : GlobalProjectile
        {
            private int weapon;
            private static uint lastThrow;

            public override bool InstancePerEntity => true;

            public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

            public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation) => lateInstantiation && projectile.ModProjectile?.Mod is CalamityMod.CalamityMod;

            public override void OnSpawn(Projectile projectile, IEntitySource source)
            {
                // One item at most per throw, even when a stealth strike throws several
                if (projectile.owner != Main.myPlayer || source is not EntitySource_ItemUse use || use.Item?.ModItem == null || !IsThrown(use.Item)
                    || projectile.type != use.Item.shoot || lastThrow == Main.GameUpdateCount)
                    return;
                lastThrow = Main.GameUpdateCount;
                weapon = use.Item.type;
            }

            public override void OnKill(Projectile projectile, int timeLeft)
            {
                if (weapon <= 0 || projectile.owner != Main.myPlayer || projectile.noDropItem || Main.rand.NextFloat() >= Chance(projectile))
                    return;
                int item = Item.NewItem(projectile.GetSource_DropAsItem(), projectile.Hitbox, weapon);
                if (Main.netMode == NetmodeID.MultiplayerClient && item >= 0)
                    NetMessage.SendData(MessageID.SyncItem, number: item, number2: 1f);
            }

            private float Chance(Projectile projectile)
            {
                string name = ItemLoader.GetItem(weapon).Name;
                bool stealth = projectile.Calamity().stealthStrike;
                return stealth && name == "TitaniumShuriken" ? 1f : stealth && name == "PalladiumJavelin" ? 0f : Thrown[name];
            }
        }
    }
}
