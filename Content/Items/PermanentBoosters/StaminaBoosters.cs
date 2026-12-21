using CalamityMod.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

// Batch of 30/11: Stamina Meter (wiki page) and its permanent items. Infobox values; wiki recipes; Dust
// Bunny, Magma Booster, Ever Ink and Chaotic Grapes drop through the wiki loot (WikiLoot, Revengeance).

namespace CalamityFandom.Content.Items.PermanentBoosters
{
    /// <summary>Wiki: Dust Bunny.txt — +100 max stamina, once (Deerclops bag in Revengeance).</summary>
    public class DustBunny : WikiBooster
    {
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int SellCopper => 0;
    }

    /// <summary>Wiki: Magma Booster.txt — +150 max stamina, once (Calamitas bag in Revengeance).</summary>
    public class MagmaBooster : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 0;
    }

    /// <summary>Wiki: Ever Ink.txt — +250 max stamina, once (Signus bag in Revengeance).</summary>
    public class EverInk : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Purple;
        protected override int SellCopper => 0;
    }

    /// <summary>Wiki: Stamina of the Vengeful.txt — +500 max stamina, once (wiki recipe).</summary>
    public class StaminaoftheVengeful : WikiBooster
    {
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 0;
    }

    /// <summary>
    /// Wiki: Sunwitch.txt — Rage mode +3.1 s, Adrenaline mode damage +46%, Adrenaline damage reduction +15.1%,
    /// stamina +502, once (wiki recipe; Rage and Adrenaline effects in RipperBoosterPlayer).
    /// </summary>
    public class Sunwitch : WikiBooster
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 0;
    }

    /// <summary>Wiki: Cookie Bunny.txt — stamina losses halved, once (wiki recipe, Cooking Pot).</summary>
    public class CookieBunny : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 1;
    }

    /// <summary>
    /// Wiki: Chaotic Grapes.txt — an 8th covering slot, once per character (Purgatory Arbiter, Umbrus, in
    /// Revengeance, on the first kill; the boss does not exist yet: Cheat Sheet). [technique] Slot added by
    /// ChaoticGrapesSlot; "no effect if another mod already gives an 8th slot" (Notes) cannot be checked: it
    /// is always added.
    /// </summary>
    public class ChaoticGrapes : WikiBooster
    {
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 0;
    }

    /// <summary>8th covering slot of the Chaotic Grapes.</summary>
    public class ChaoticGrapesSlot : ModAccessorySlot
    {
        public override bool IsEnabled() => Player.GetModPlayer<WikiBoosterPlayer>().Used.Contains(nameof(ChaoticGrapes));

        public override bool IsHidden() => !IsEnabled();
    }
}

namespace CalamityFandom.Content.Items.PermanentBoosters
{
    using System.Collections.Generic;
    using System.Linq;
    using global::CalamityFandom.Common.Debug;
    using global::CalamityFandom.Content.Items.Potions;
    using global::CalamityFandom.Content.NPCs.DarkStatis;
    using Terraria.GameContent.ItemDropRules;

    public class StaminaChecks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                foreach (int type in new[] { ModContent.ItemType<StaminaoftheVengeful>(), ModContent.ItemType<Sunwitch>(), ModContent.ItemType<CookieBunny>() })
                    t.Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == type && !r.Disabled), $"recette du wiki de {Lang.GetItemNameValue(type)}");
                // Calamity++: in the bag; Full Fandom: the boss drops it directly (the item's infobox)
                foreach (var (bag, boss, item) in new[] {
                    (ItemID.DeerclopsBossBag, NPCID.Deerclops, ModContent.ItemType<DustBunny>()),
                    (ModContent.ItemType<CalamityMod.Items.TreasureBags.CalamitasCloneBag>(), ModContent.NPCType<CalamityMod.NPCs.CalClone.CalamitasClone>(), ModContent.ItemType<MagmaBooster>()),
                    (ModContent.ItemType<CalamityMod.Items.TreasureBags.SignusBag>(), ModContent.NPCType<CalamityMod.NPCs.Signus.Signus>(), ModContent.ItemType<EverInk>()) })
                {
                    var rates = new List<DropRateInfo>();
                    foreach (var rule in Main.ItemDropsDB.GetRulesForItemID(bag))
                        rule.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                    foreach (var rule in Main.ItemDropsDB.GetRulesForNPCID(boss, false))
                        rule.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                    t.Expect(rates.Any(r => r.itemId == item), $"{Lang.GetNPCNameValue(boss)} ou son sac donne {Lang.GetItemNameValue(item)}");
                }
                int statis = ModContent.NPCType<DarkStatis>();
                var statisRates = new List<DropRateInfo>();
                foreach (var rule in Main.ItemDropsDB.GetRulesForNPCID(statis, false))
                    rule.ReportDroprates(statisRates, new DropRateInfoChainFeed(1f));
                t.Expect(statisRates.Any(r => r.itemId == ModContent.ItemType<Legacy.Items.Weapons.Melee.PlagueKeeper>()), "Dark Statis lâche la Plague Keeper");
                int clam = ModContent.NPCType<CalamityMod.NPCs.SunkenSea.GhostBell>();
                var clamRates = new List<DropRateInfo>();
                foreach (var rule in Main.ItemDropsDB.GetRulesForNPCID(clam, false))
                    rule.ReportDroprates(clamRates, new DropRateInfoChainFeed(1f));
                t.Expect(clamRates.Any(r => r.itemId == ModContent.ItemType<AshesoftheSunkenSea>()), "Ghost Bell lâche les Ashes of the Sunken Sea");
                // Expert items listed under the bag line of an infobox (not read by WikiLoot): added by the boss itself
                foreach (var (npc, item) in new[] { (ModContent.NPCType<NPCs.Sigmund.Sigmund>(), ModContent.ItemType<EverInk>()),
                    (ModContent.NPCType<NPCs.Exodygen.Exodygen>(), ModContent.ItemType<Accessories.ExoGel>()) })
                {
                    var rates = new List<DropRateInfo>();
                    foreach (var rule in Main.ItemDropsDB.GetRulesForNPCID(npc, false))
                        rule.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                    t.Expect(rates.Any(r => r.itemId == item), $"{Lang.GetNPCNameValue(npc)} donne {Lang.GetItemNameValue(item)} (Expert)");
                }
            });
        }
    }
}
