using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Tiles.Furniture
{
    /// <summary>
    /// Wiki : Particle Accelerator.txt — ancienne station de fabrication de Hardmode (3 × 2), qui compte comme une forge et
    /// une enclume de Hardmode. Sert à fabriquer le Draedon's Forge (recette du wiki).
    /// [choix] Recette : celle du registre historique (seule existante), recopiée dans notre wiki. Les recettes
    /// historiques faites sur cette station ne sont pas reprises (registre historique ignoré).
    /// </summary>
    public class ParticleAccelerator : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 32;
            Item.maxStack = 99;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 14;
            Item.useTime = 14;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = ModContent.TileType<ParticleAcceleratorTile>();
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(gold: 10);
        }
    }

    public class ParticleAcceleratorTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileLighted[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.addTile(Type);
            AdjTiles = new int[] { TileID.MythrilAnvil, TileID.AdamantiteForge, TileID.Anvils, TileID.Furnaces, TileID.Hellforge };
            AddMapEntry(new Color(200, 200, 200), Language.GetText("Mods.CalamityFandom.Items.ParticleAccelerator.DisplayName"));
            AnimationFrameHeight = 38;
            DustType = DustID.Electric;
        }

        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 6)
            {
                frameCounter = 0;
                frame = (frame + 1) % 6;
            }
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.25f;
            g = 0.45f;
            b = 0.6f;
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
}
