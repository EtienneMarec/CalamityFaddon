using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Subworlds.TheVoid
{
    /// <summary>
    /// Cave Entrance: 4 × 4 tile hidden in underground rock (one per world), indestructible, revealed by
    /// Dangersense. Right click: enters The Void (you arrive in front of its Cave Entrance), and back (you return
    /// in front of the world's).
    /// Wiki: Cave Entrance.txt
    /// </summary>
    public class CaveEntranceTile : ModTile
    {
        public override string Texture => "CalamityFandom/Assets/TheVoid/CaveEntranceTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileSpelunker[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileReplaceIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.Origin = new Point16(1, 3);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16 };
            // No anchor: it holds on its own in the rock
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(58, 44, 66), CreateMapEntryName());
            MinPick = int.MaxValue;
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;
        public override bool CanReplace(int i, int j, int tileTypeBeingPlaced) => false;
        public override bool Slope(int i, int j) => false;
        public override bool IsTileDangerous(int i, int j, Player player) => true;

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<CaveEntranceItem>();
        }

        public override bool RightClick(int i, int j)
        {
            if (TheVoid.Active)
            {
                VoidSystem.ReturnToEntrance = true;
                SubworldSystem.Exit();
            }
            else
                SubworldSystem.Enter<TheVoid>();
            return true;
        }

        /// <summary>Places the 16 tiles (top-left corner at x, y), without checking the terrain.</summary>
        public static void PlaceAt(int x, int y)
        {
            int type = ModContent.TileType<CaveEntranceTile>();
            for (int dx = 0; dx < 4; dx++)
                for (int dy = 0; dy < 4; dy++)
                {
                    Tile t = Main.tile[x + dx, y + dy];
                    t.ClearTile();
                    t.LiquidAmount = 0;
                    t.HasTile = true;
                    t.TileType = (ushort)type;
                    t.TileFrameX = (short)(dx * 18);
                    t.TileFrameY = (short)(dy * 18);
                }
        }
    }

    /// <summary>[choix] Cave Entrance item: no recipe or loot (the tile is indestructible), for tests
    /// (/wikigive) and the cursor icon.</summary>
    public class CaveEntranceItem : ModItem
    {
        public override string Texture => "CalamityFandom/Assets/TheVoid/CaveEntrance";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<CaveEntranceTile>());
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.White;
            Item.value = 0;
        }
    }

    /// <summary>
    /// Pale Moss: moss of The Void, only on Sallowrack and does not spread (Plants page). Block placed at
    /// generation on the exposed Sallowrack of the Overgrowth; mined, it gives back Sallowrack (like Terraria's mosses
    /// give back their stone).
    /// (Plants page, Pale Moss section: it doesn't check off the whole page)
    /// </summary>
    public class PaleMossTile : ModTile
    {
        public override string Texture => "CalamityFandom/Assets/TheVoid/PaleMossTile";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = false;
            AddMapEntry(new Color(125, 116, 115));
            HitSound = SoundID.Grass;
            DustType = DustID.Stone;
            if (ModContent.TryFind<ModTile>("CalamityFandom/SallowrackTile", out var rock))
            {
                Main.tileMerge[Type][rock.Type] = true;
                Main.tileMerge[rock.Type][Type] = true;
            }
        }

        public override System.Collections.Generic.IEnumerable<Item> GetItemDrops(int i, int j)
        {
            if (ModContent.TryFind<ModItem>("CalamityFandom/Sallowrack", out var rock))
                yield return new Item(rock.Type);
        }
    }
}
