using System.Collections.Generic;
using CalamityMod.Items.Accessories;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Shops
{
    /// <summary>
    /// Calamity's Stat Meter sold by the Goblin Tinkerer: only its two description lines remain, without the
    /// player's statistics (feedback of 07/12: otherwise buying it would be pointless; same rule as the Level Meters).
    /// </summary>
    public class StatMeterShopTooltip : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ModContent.ItemType<StatMeter>();

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!item.isAShopItem)
                return;
            // Tooltip0 and Tooltip1: description; the following ones carry [REV], [ITEMS], [GENERIC], [ABYSS]
            tooltips.RemoveAll(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip") && int.TryParse(t.Name[7..], out int n) && n >= 2);
        }
    }
}
