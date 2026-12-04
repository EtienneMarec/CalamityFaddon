using CalamityFandom.Common.Stamina;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Debug
{
    /// <summary>
    /// Objet de debug (hors wiki, aucune source en jeu : /wikigive Debug Stamina Disabler). Équipé, il coupe la Stamina :
    /// jauge cachée et toujours pleine, aucune perte, Panic Attack retirée et Dark Statis annulé. Même effet dans tous les modes.
    /// [technique] Sprite du Stopwatch de Terraria (pas de sprite à lui).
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
