using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace CalamityFandom.Content.Biomes
{
    /// <summary>
    /// Wiki : Evil Island.txt — île du ciel faite de l'évil non choisi : Corruption choisie → île de la Crimson dans la moitié
    /// droite (Crimsandstone, Hardened Crimsand, Crimtane Ore, nuages ; maison de Crimtane Brick, murs de verre, table, chaise
    /// et porte de Shadewood, Crimson Chest verrouillé avec les Vampire Knives) ; Crimson choisie → île de la Corruption dans
    /// la moitié gauche (Ebonsandstone, Hardened Ebonsand, Demonite Ore, Ebonstone Brick, Ebonwood, Corruption Chest et
    /// Scourge of the Corruptor). Pas d'île si l'évil était aléatoire.
    /// [choix] À la création du monde seulement (les mondes existants n'en ont pas : on ne sait plus si l'évil était
    /// aléatoire) ; dans les deux modes ; île de 56 cases sur 18, avec 6 veines de minerai ; maison de 13 × 8.
    /// </summary>
    public class EvilIslandSystem : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int index = tasks.FindIndex(t => t.Name == "Final Cleanup");
            if (index < 0)
                index = tasks.Count;
            tasks.Insert(index, new PassLegacy("Evil Island", (progress, _) =>
            {
                if (WorldGen.WorldGenParam_Evil < 0)
                    return;
                progress.Message = "Raising the other evil";
                Generate(!WorldGen.crimson, WorldGen.genRand);
            }));
        }

        private readonly record struct Kit(int Sandstone, int Hardened, int Ore, int Brick, int BrickWall, int Table, int Chair, int Door, int Chest, int Weapon);

        private static Kit Of(bool crimson) => crimson
            ? new(TileID.CrimsonSandstone, TileID.CrimsonHardenedSand, ItemID.CrimtaneOre, ItemID.CrimtaneBrick, ItemID.CrimtaneBrickWall,
                ItemID.ShadewoodTable, ItemID.ShadewoodChair, ItemID.ShadewoodDoor, 25, ItemID.VampireKnives)
            : new(TileID.CorruptSandstone, TileID.CorruptHardenedSand, ItemID.DemoniteOre, ItemID.EbonstoneBrick, ItemID.EbonstoneBrickWall,
                ItemID.EbonwoodTable, ItemID.EbonwoodChair, ItemID.EbonwoodDoor, 24, ItemID.ScourgeoftheCorruptor);

        private static int TileOf(int item) => ContentSamples.ItemsByType[item].createTile;
        private static int StyleOf(int item) => ContentSamples.ItemsByType[item].placeStyle;

        /// <summary>Pose l'île ; renvoie l'index du coffre (-1 si aucune place).</summary>
        public static int Generate(bool crimson, Terraria.Utilities.UnifiedRandom rand)
        {
            const int W = 56, Depth = 18, HouseW = 13, HouseH = 8;
            int left = crimson ? Main.maxTilesX / 2 + 100 : 150, right = crimson ? Main.maxTilesX - 150 - W : Main.maxTilesX / 2 - 100 - W;
            int top = 110, bottom = Math.Max(top + 20, (int)(Main.worldSurface * 0.45) - Depth);
            for (int attempt = 0; attempt < 400; attempt++)
            {
                int x0 = rand.Next(left, Math.Max(left + 1, right)), y0 = rand.Next(top, bottom);
                if (Empty(x0 - 8, y0 - HouseH - 8, W + 16, Depth + HouseH + 16))
                    return Build(Of(crimson), x0, y0, W, Depth, HouseW, HouseH, rand);
            }
            return -1;
        }

        private static bool Empty(int x, int y, int w, int h)
        {
            if (x < 50 || y < 50 || x + w > Main.maxTilesX - 50 || y + h > Main.maxTilesY - 50)
                return false;
            for (int i = x; i < x + w; i += 2)
                for (int j = y; j < y + h; j += 2)
                    if (Main.tile[i, j].HasTile || Main.tile[i, j].WallType != 0 || Main.tile[i, j].LiquidAmount > 0)
                        return false;
            return true;
        }

        private static void Set(int x, int y, int type)
        {
            Tile t = Main.tile[x, y];
            t.ClearTile();
            t.HasTile = true;
            t.TileType = (ushort)type;
        }

        private static int Build(Kit s, int x0, int y0, int w, int depth, int houseW, int houseH, Terraria.Utilities.UnifiedRandom rand)
        {
            int sand = s.Sandstone, hard = s.Hardened, ore = TileOf(s.Ore), brick = TileOf(s.Brick);
            // Île : dessus plat, dessous en demi-ellipse ; bord de nuages
            float half = w / 2f;
            for (int dx = 0; dx < w; dx++)
            {
                float u = (dx - half + 0.5f) / half;
                int thick = Math.Max(2, (int)(depth * Math.Sqrt(Math.Max(0, 1 - u * u))) + rand.Next(-1, 2));
                int surf = y0 + (Math.Abs(u) > 0.85f ? 1 : 0);
                for (int dy = 0; surf + dy < y0 + thick; dy++)
                    Set(x0 + dx, surf + dy, dy < 3 ? hard : sand);
                Set(x0 + dx, y0 + thick, TileID.Cloud);
                Set(x0 + dx, y0 + thick + 1, TileID.Cloud);
            }
            for (int dy = 0; dy < 4; dy++)
            {
                Set(x0 - 1, y0 + 1 + dy, TileID.Cloud);
                Set(x0 + w, y0 + 1 + dy, TileID.Cloud);
            }
            for (int v = 0; v < 6; v++)
            {
                int cx = x0 + rand.Next(8, w - 8), cy = y0 + rand.Next(4, depth - 6);
                for (int dx = -2; dx <= 2; dx++)
                    for (int dy = -2; dy <= 2; dy++)
                        if (dx * dx + dy * dy <= 4 + rand.Next(2) && Main.tile[cx + dx, cy + dy].HasTile && Main.tile[cx + dx, cy + dy].TileType != TileID.Cloud)
                            Main.tile[cx + dx, cy + dy].TileType = (ushort)ore;
            }
            // Maison : cadre de briques, mur de verre derrière, porte à gauche
            int hx = x0 + (w - houseW) / 2, floor = y0 - 1, roof = floor - houseH + 1;
            for (int dx = 0; dx < houseW; dx++)
                for (int y = roof; y <= floor; y++)
                {
                    bool edge = dx == 0 || dx == houseW - 1 || y == roof || y == floor;
                    Tile t = Main.tile[hx + dx, y];
                    if (edge)
                        Set(hx + dx, y, brick);
                    if (!edge || y == roof || y == floor)
                        t.WallType = (ushort)(edge ? ContentSamples.ItemsByType[s.BrickWall].createWall : WallID.Glass);
                }
            // Porte (3 cases) dans le mur gauche
            for (int y = floor - 3; y <= floor - 1; y++)
                Main.tile[hx, y].ClearTile();
            WorldGen.PlaceTile(hx, floor - 1, TileOf(s.Door), true, true, -1, StyleOf(s.Door));
            WorldGen.PlaceTile(hx + 3, floor - 1, TileOf(s.Table), true, true, -1, StyleOf(s.Table));
            WorldGen.PlaceTile(hx + 5, floor - 1, TileOf(s.Chair), true, true, -1, StyleOf(s.Chair));
            int chest = WorldGen.PlaceChest(hx + houseW - 4, floor - 1, TileID.Containers, false, s.Chest);
            if (chest >= 0)
                Main.chest[chest].item[0].SetDefaults(s.Weapon);
            for (int x = x0 - 3; x < x0 + w + 3; x++)
                for (int y = roof - 2; y < y0 + depth + 4; y++)
                    WorldGen.SquareTileFrame(x, y, true);
            return chest;
        }
    }

    /// <summary>[technique] Test : /wikiisland pose l'île de l'autre évil dans le monde actuel.</summary>
    public class EvilIslandCommand : ModCommand
    {
        public override CommandType Type => CommandType.World;
        public override string Command => "wikiisland";
        public override string Usage => "/wikiisland";
        public override string Description => "Places the other evil's Evil Island in this world (testing).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            int chest = EvilIslandSystem.Generate(!WorldGen.crimson, Main.rand);
            if (chest < 0)
            {
                caller.Reply("No room for an Evil Island.");
                return;
            }
            Chest c = Main.chest[chest];
            if (Main.netMode == NetmodeID.Server)
            {
                Netplay.ResetSections();
                NetMessage.SendData(MessageID.WorldData);
            }
            caller.Reply($"Evil Island chest at {c.x}, {c.y} (tiles)");
        }
    }
}
