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

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(t =>
        {
            // In a shop: only the two description lines; in the inventory: everything
            int Remaining(bool shop)
            {
                var item = new Item(ModContent.ItemType<StatMeter>()) { isAShopItem = shop };
                var lines = new List<TooltipLine>();
                for (int i = 0; i < 6; i++)
                {
                    // Vanilla lines carry the mod name "Terraria", which no public constructor gives
                    var line = new TooltipLine(Mod, "Tooltip" + i, "line " + i);
                    typeof(TooltipLine).GetField(nameof(TooltipLine.Mod))?.SetValue(line, "Terraria");
                    lines.Add(line);
                }
                item.GetGlobalItem<StatMeterShopTooltip>().ModifyTooltips(item, lines);
                return lines.Count;
            }
            int shop = Remaining(true), owned = Remaining(false);
            t.Expect(shop == 2 && owned == 6, $"Stat Meter : 2 lignes en boutique ({shop}), toutes une fois acheté ({owned})");
        });

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!item.isAShopItem)
                return;
            // Tooltip0 and Tooltip1: description; the following ones carry [REV], [ITEMS], [GENERIC], [ABYSS]
            tooltips.RemoveAll(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip") && int.TryParse(t.Name[7..], out int n) && n >= 2);
        }
    }
}
