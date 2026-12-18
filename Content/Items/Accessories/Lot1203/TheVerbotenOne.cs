using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod.World;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1203
{
    /// <summary>
    /// Wiki: The Verboten One.txt — Godseeker Mode covering (Revengeance): "Provides all effects of its ingredients".
    /// The coverings of its wiki recipe give all their effects (and their defense). Cannot be worn with the Aegis Core.
    /// [choix] The page's long list is taken as the total of its ingredients: no extra effects (see
    /// docs/decisions.md). Effects only in Revengeance (page template).
    /// </summary>
    public class TheVerbotenOne : WikiCovering
    {
        /// <summary>Coverings of the wiki recipe (not the materials).</summary>
        public static readonly string[] Ingredients =
        {
            "The Godfather", "Exotic Beacon", "Core of the Blood God", "Thrower's Gauntlet", "Quiver of Madness", "Magna Core",
            "Zenith Arcanum", "Spy's Lootbox", "Occult Skull Crown", "Holy Mantle", "Asgardian Aegis", "Rampart of Deities",
            "Calamitous Soul Artifact", "Universal Stone", "Calamity", "Draedon's Heart", "Yharim's Curse", "The Community",
        };

        private static List<Item> resolved;

        /// <summary>Ingredients found in game (resolved on first use, after the recipes are loaded).</summary>
        public static List<Item> Resolved
        {
            get
            {
                if (resolved == null)
                {
                    // Name table not ready yet (before PostAddRecipes): we will try again
                    if (WikiRecipes.ResolveItem("Asgardian Aegis") <= 0)
                        return new List<Item>();
                    var list = new List<Item>();
                    foreach (string name in Ingredients)
                    {
                        int type = WikiRecipes.ResolveItem(name);
                        if (type <= 0)
                            continue; // missing ingredient: its recipe does not apply either
                        var item = new Item(type);
                        if (item.accessory)
                            list.Add(item);
                    }
                    resolved = list;
                }
                return resolved;
            }
        }

        public override void Unload() => resolved = null;

        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.HotPink>();
        protected override int SellCopper => 0;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!CalamityWorld.revenge)
                return;
            foreach (Item item in Resolved)
            {
                player.statDefense += item.defense;
                ItemLoader.UpdateAccessory(item, player, hideVisual);
            }
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
            => equippedItem.type != ModContent.ItemType<AegisCore>() && incomingItem.type != ModContent.ItemType<AegisCore>();
    }
}
