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
    /// Cave Entrance : tuile 4 × 4 cachée dans la roche souterraine (une par monde), indestructible, repérée par la
    /// Dangersense. Clic droit : entre dans The Void (on arrive devant son Cave Entrance), et inversement (on revient
    /// devant celui du monde).
    /// Wiki : Cave Entrance.txt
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
            // Aucun appui : elle tient seule dans la roche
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

        /// <summary>Pose les 16 cases (coin haut gauche en x, y), sans vérifier le terrain.</summary>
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

    /// <summary>[choix] Objet du Cave Entrance : sans recette ni butin (la tuile est indestructible), pour les tests
    /// (/wikigive) et l'icône du curseur.</summary>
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
    /// Pale Moss : mousse de The Void, seulement sur la Sallowrack et qui ne se propage pas (page Plants). Bloc posé à
    /// la génération sur la Sallowrack exposée de l'Overgrowth ; miné, il rend de la Sallowrack (comme les mousses de
    /// Terraria rendent leur pierre).
    /// (page Plants, section Pale Moss : elle ne coche pas toute la page)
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
