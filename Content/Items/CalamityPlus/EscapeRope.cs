using CalamityFandom.Common.Modes;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.CalamityPlus
{
    /// <summary>
    /// Wiki: Escape Rope.txt — page written for the mod (cited by The Void page, no page on the Fandom): Calamity++
    /// only. "Using an Escape Rope will teleport the player to the Cave Entrance": in The Void, brings you back in front
    /// of its Cave Entrance (the arrival). [choix] Consumed, 30 per stack, usable only in The Void; recipe 30 Rope + 1
    /// Recall Potion at the workbench; Terraria's Rope Coil image tinted (no image on the wiki).
    /// </summary>
    public class EscapeRope : ModItem, ICalamityPlusOnly
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.RopeCoil;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 5;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 30;
            Item.consumable = true;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = Item.useAnimation = 30;
            Item.UseSound = SoundID.Item6;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 10);
            Item.color = new Color(230, 200, 150);
        }

        public override bool CanUseItem(Player player) => Subworlds.TheVoid.TheVoid.Active;

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                Vector2 at = new(Main.spawnTileX * 16 + 8 - player.width / 2, Main.spawnTileY * 16 - player.height);
                player.Teleport(at, TeleportationStyleID.RecallPotion);
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.TeleportEntity, number: 0, number2: player.whoAmI, number3: at.X, number4: at.Y, number5: TeleportationStyleID.RecallPotion);
            }
            return true;
        }
    }
}
