using CalamityFandom.Content.Buffs;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityMod;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Potions
{
    /// <summary>
    /// Wiki: Flask of Plague.txt — flask invented by the wiki, modelled on Calamity's (Flask of Brimstone...):
    /// Weapon Imbue: Plague 20 min, melee, whip and spy attacks inflict Plague for 3 s. Dropped by the
    /// Plaguebringer Goliath (WikiLoot). Wiki values: use 17, stack 9999, research 20, rarity 7, sells for 40 silver.
    /// Jungle and Bramble Crates give 1 or 2 of them, 15% of the time, once that boss is defeated (PlagueFlaskCrates).
    /// </summary>
    public class FlaskOfPlague : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 20;
            ItemID.Sets.DrinkParticleColors[Type] = new[] { new Color(150, 200, 40), new Color(90, 160, 30), new Color(60, 110, 40) };
        }

        public override void SetDefaults()
        {
            Item.DefaultToFood(18, 40, ModContent.BuffType<WeaponImbuePlague>(), 60 * 60 * 20, true);
            Item.useTime = Item.useAnimation = 17;
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 40);
            Item.rare = ItemRarityID.Lime;
        }
    }

    /// <summary>Flask of Plague in the Jungle and Bramble Crates (Notes of its page).</summary>
    public class PlagueFlaskCrates : GlobalItem
    {
        public override void Load() => SelfTest.ExtraChecks.Add(t =>
        {
            foreach (int crate in new[] { ItemID.JungleFishingCrate, ItemID.JungleFishingCrateHard })
            {
                var rates = new List<DropRateInfo>();
                foreach (IItemDropRule rule in Main.ItemDropsDB.GetRulesForItemID(crate))
                    rule.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                t.Expect(rates.Any(r => r.itemId == ModContent.ItemType<FlaskOfPlague>() && Math.Abs(r.dropRate - 0.15f) < 0.001f && r.stackMin == 1 && r.stackMax == 2),
                    $"Flask of Plague : 15 % dans la caisse {crate}");
            }
        });

        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type == ItemID.JungleFishingCrate || item.type == ItemID.JungleFishingCrateHard)
                itemLoot.Add(ItemDropRule.ByCondition(new PlaguebringerDefeated(), ModContent.ItemType<FlaskOfPlague>(), 20, 1, 2, 3));
        }
    }

    public class PlaguebringerDefeated : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info) => DownedBossSystem.downedPlaguebringer;
        public bool CanShowItemDropInUI() => true;
        public string GetConditionDescription() => null;
    }
}
