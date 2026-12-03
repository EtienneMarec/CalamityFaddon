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
    /// Wiki : The Verboten One.txt — covering de Godseeker Mode (Revengeance) : « Provides all effects of its ingredients ».
    /// Les coverings de sa recette du wiki donnent tous leurs effets (et leur défense). Ne se porte pas avec l'Aegis Core.
    /// [choix] La longue liste de la page est prise comme le total de ses ingrédients : pas d'effets en plus (voir
    /// docs/decisions.md). Effets seulement en Revengeance (modèle de la page).
    /// </summary>
    public class TheVerbotenOne : WikiCovering
    {
        /// <summary>Coverings de la recette du wiki (pas les matériaux).</summary>
        public static readonly string[] Ingredients =
        {
            "The Godfather", "Exotic Beacon", "Core of the Blood God", "Thrower's Gauntlet", "Quiver of Madness", "Magna Core",
            "Zenith Arcanum", "Spy's Lootbox", "Occult Skull Crown", "Holy Mantle", "Asgardian Aegis", "Rampart of Deities",
            "Calamitous Soul Artifact", "Universal Stone", "Calamity", "Draedon's Heart", "Yharim's Curse", "The Community",
        };

        private static List<Item> resolved;

        /// <summary>Ingrédients trouvés en jeu (résolus au premier usage, après le chargement des recettes).</summary>
        public static List<Item> Resolved
        {
            get
            {
                if (resolved == null)
                {
                    // Table des noms pas encore prête (avant PostAddRecipes) : on réessaiera
                    if (WikiRecipes.ResolveItem("Asgardian Aegis") <= 0)
                        return new List<Item>();
                    var list = new List<Item>();
                    foreach (string name in Ingredients)
                    {
                        int type = WikiRecipes.ResolveItem(name);
                        if (type <= 0)
                            continue; // ingrédient absent : sa recette ne s'applique pas non plus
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
