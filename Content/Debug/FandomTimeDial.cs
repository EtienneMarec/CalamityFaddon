using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Debug
{
    /// Wiki: Calamity Faddon debug tools.txt
    /// <summary>
    /// Test item (no recipe, get it through Cheat Sheet): left click, skips to dawn (4:30 AM) or to
    /// dusk (7:30 PM); right click, advances one hour (the game handles the day/night switch). Used for tests
    /// that depend on the time (Empress of Light tamed from dawn to dusk, Skeletron at night...).
    /// [technique] The time is set where it is authoritative (single player or server); the server sends it back to clients.
    /// </summary>
    public class FandomTimeDial : ModItem
    {
        public override string Texture => $"Terraria/Images/Item_{ItemID.Sundial}";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = Item.useTime = 20;
            Item.UseSound = SoundID.Item4;
            Item.rare = ItemRarityID.Quest;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool? UseItem(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return true;
            if (player.altFunctionUse == 2)
                Main.time += 3600;
            else
            {
                Main.dayTime = !Main.dayTime;
                Main.time = 0;
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
            else
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.Items.FandomTimeDial.Now", Hour()), Color.LightSkyBlue);
            return true;
        }

        /// <summary>Time displayed as in the game (day starts at 4:30 AM, night at 7:30 PM).</summary>
        private static string Hour()
        {
            double hours = Main.time / 3600.0 + (Main.dayTime ? 4.5 : 19.5);
            hours %= 24;
            return $"{(int)hours}:{(int)(hours % 1 * 60):00}";
        }
    }
}
