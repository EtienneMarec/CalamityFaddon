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
    /// Wiki : Blank Stare.txt — casque de vanité post-Moon Lord lâché par le Tall Man (5 %, WikiLoot) : remplace le visage
    /// et les cheveux du joueur par une tête chauve sans traits. Rareté 14, 32 or.
    /// [technique] Le casque n'a pas d'image : on cache la tête, les yeux et les cheveux, et un calque redessine la peau de
    /// la tête de Terraria (sans les yeux) à la couleur de peau du joueur.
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

    /// <summary>Tête chauve sans visage de la Blank Stare : la peau de la tête, sans les yeux.</summary>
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
