using CalamityFandom.Common.Stamina;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Debug
{
    /// <summary>
    /// Debug item (off-wiki, no source in game: /wikigive Debug Stamina Disabler). Equipped, it turns Stamina off:
    /// gauge hidden and always full, no loss, Panic Attack removed and Dark Statis cancelled. Same effect in all modes.
    /// [technique] Terraria's Stopwatch sprite (no sprite of its own).
    /// </summary>
    public class DebugStaminaDisabler : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Stopwatch;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.Quest;
            Item.value = 0;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => StaminaPlayer.Get(player).Disabled = true;
    }
}
