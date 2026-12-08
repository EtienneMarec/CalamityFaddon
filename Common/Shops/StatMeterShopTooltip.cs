using System.Collections.Generic;
using CalamityMod.Items.Accessories;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Shops
{
    /// <summary>
    /// Stat Meter de Calamity en vente chez le Goblin Tinkerer : seules ses deux lignes de description restent, sans les
    /// statistiques du joueur (retour du 07/12 : sinon l'acheter ne servirait à rien ; même règle que les Level Meters).
    /// </summary>
    public class StatMeterShopTooltip : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ModContent.ItemType<StatMeter>();

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!item.isAShopItem)
                return;
            // Tooltip0 et Tooltip1 : description ; les suivantes portent [REV], [ITEMS], [GENERIC], [ABYSS]
            tooltips.RemoveAll(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip") && int.TryParse(t.Name[7..], out int n) && n >= 2);
        }
    }
}
