using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Armor.Vanity
{
    /// <summary>
    /// Wiki: Blank Stare.txt — post-Moon Lord vanity helmet dropped by the Tall Man (5%, WikiLoot): replaces the player's
    /// face and hair with a bald featureless head. Rarity 14, 32 gold.
    /// [technique] The helmet has no image: the head, eyes and hair are hidden, and a layer redraws the skin of
    /// Terraria's head (without the eyes) in the player's skin color.
    /// </summary>
    [AutoloadEquip(EquipType.Head)]
    public class BlankStare : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            if (Main.netMode == NetmodeID.Server)
                return;
            int slot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
            ArmorIDs.Head.Sets.DrawHead[slot] = false;
            ArmorIDs.Head.Sets.DrawFullHair[slot] = false;
            ArmorIDs.Head.Sets.DrawHatHair[slot] = false;
        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 18;
            Item.vanity = true;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(gold: 32);
        }
    }

    /// <summary>Bald faceless head of the Blank Stare: the head's skin, without the eyes.</summary>
    public class BlankStareLayer : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.Head);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
            => drawInfo.drawPlayer.head == EquipLoader.GetEquipSlot(Mod, nameof(BlankStare), EquipType.Head) && !drawInfo.drawPlayer.invis;

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            Texture2D skin = TextureAssets.Players[drawInfo.skinVar, 0].Value;
            Vector2 at = new Vector2(
                (int)(drawInfo.Position.X - Main.screenPosition.X - player.bodyFrame.Width / 2 + player.width / 2),
                (int)(drawInfo.Position.Y - Main.screenPosition.Y + player.height - player.bodyFrame.Height + 4f))
                + player.headPosition + drawInfo.headVect;
            drawInfo.DrawDataCache.Add(new DrawData(skin, at, player.bodyFrame, drawInfo.colorHead, player.headRotation, drawInfo.headVect, 1f, drawInfo.playerEffect)
            {
                shader = drawInfo.skinDyePacked,
            });
        }
    }
}
