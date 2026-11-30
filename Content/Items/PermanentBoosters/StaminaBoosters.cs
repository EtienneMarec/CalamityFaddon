using CalamityMod.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

// Lot du 30/11 : Stamina Meter (page du wiki) et ses objets permanents. Valeurs des infobox ; recettes du wiki ; Dust
// Bunny, Magma Booster, Ever Ink et Chaotic Grapes tombent par le butin du wiki (WikiLoot, Revengeance).

namespace CalamityFandom.Content.Items.PermanentBoosters
{
    /// <summary>Wiki : Dust Bunny.txt — +100 d'endurance maximale, une fois (sac de Deerclops en Revengeance).</summary>
    public class DustBunny : WikiBooster
    {
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int SellCopper => 0;
    }

    /// <summary>Wiki : Magma Booster.txt — +150 d'endurance maximale, une fois (sac de Calamitas en Revengeance).</summary>
    public class MagmaBooster : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 0;
    }

    /// <summary>Wiki : Ever Ink.txt — +250 d'endurance maximale, une fois (sac de Signus en Revengeance).</summary>
    public class EverInk : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Purple;
        protected override int SellCopper => 0;
    }

    /// <summary>Wiki : Stamina of the Vengeful.txt — +500 d'endurance maximale, une fois (recette du wiki).</summary>
    public class StaminaoftheVengeful : WikiBooster
    {
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 0;
    }

    /// <summary>
    /// Wiki : Sunwitch.txt — mode Rage +3,1 s, dégâts du mode Adrénaline +46 %, réduction des dégâts de l'Adrénaline +15,1 %,
    /// endurance +502, une fois (recette du wiki ; effets de Rage et d'Adrénaline dans RipperBoosterPlayer).
    /// </summary>
    public class Sunwitch : WikiBooster
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 0;
    }

    /// <summary>Wiki : Cookie Bunny.txt — pertes d'endurance divisées par deux, une fois (recette du wiki, Cooking Pot).</summary>
    public class CookieBunny : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 1;
    }

    /// <summary>
    /// Wiki : Chaotic Grapes.txt — un 8e emplacement de covering, une fois par personnage (Purgatory Arbiter, Umbrus, en
    /// Revengeance, au premier kill ; le boss n'existe pas encore : Cheat Sheet). [technique] Emplacement ajouté par
    /// ChaoticGrapesSlot ; sans effet si un autre mod donne déjà un 8e emplacement (Notes) n'est pas vérifiable : il
    /// s'ajoute toujours.
    /// </summary>
    public class ChaoticGrapes : WikiBooster
    {
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 0;
    }

    /// <summary>8e emplacement de covering des Chaotic Grapes.</summary>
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
                // Calamity++ : dans le sac ; Full Fandom : le boss le lâche directement (infobox de l'objet)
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
            });
        }
    }
}
