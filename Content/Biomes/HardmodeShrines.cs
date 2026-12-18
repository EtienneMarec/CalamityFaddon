using System;
using System.Collections.Generic;
using CalamityFandom.Content.Tiles.Furniture;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Biomes
{
    /// <summary>
    /// Hallow and Astral shrines (Shrine page): "the Hallow and Astral shrines ... generate as the player enters
    /// Hardmode", in the caverns; Hallow: Crystal Block and Crystal Chest, with the Hallow Effigy; Astral: Celestial
    /// Remains and Monolith Chest, with the Astral Effigy.
    /// [choix] Small 15 × 9 tile room (Calamity builds them from drawn layouts, which it doesn't have for these two):
    /// shell of the material, back wall, chest in the middle of the floor. Placed 10 s after entering Hardmode (the Hallow
    /// and the evil spread first; also on a world already in Hardmode), in the caverns, preferably in the underground Hallow
    /// and in the Astral Infection if there is one, away from the dungeon, the temple and the Sunken Sea. Contents, in the
    /// style of Calamity's other shrines: the effigy, a key or a biome material, torches, gold, potions.
    /// (Shrine.txt: the whole page is not checked off)
    /// </summary>
    public class HardmodeShrines : ModSystem
    {
        public const int RoomW = 15, RoomH = 9, Delay = 600;
        public static bool HallowPlaced, AstralPlaced;
        private static int timer;

        public override void ClearWorld()
        {
            HallowPlaced = AstralPlaced = false;
            timer = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (SubworldSystem.AnyActive())
                return;
            if (HallowPlaced)
                tag["hallowShrine"] = true;
            if (AstralPlaced)
                tag["astralShrine"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            HallowPlaced = tag.ContainsKey("hallowShrine");
            AstralPlaced = tag.ContainsKey("astralShrine");
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || SubworldSystem.AnyActive() || !Main.hardMode || (HallowPlaced && AstralPlaced))
                return;
            if (++timer < Delay)
                return;
            timer = 0;
            if (!HallowPlaced)
                HallowPlaced = Place(true, out _);
            if (!AstralPlaced)
                AstralPlaced = Place(false, out _);
        }

        private static (int tile, int style) ChestOf(int itemType)
        {
            Item sample = ContentSamples.ItemsByType[itemType];
            return (sample.createTile, sample.placeStyle);
        }

        /// <summary>Places the Hallow (hallow) or Astral shrine; <paramref name="where"/>: top-left corner.</summary>
        public static bool Place(bool hallow, out Point where)
        {
            where = Point.Zero;
            var rand = WorldGen.genRand;
            int shell, wall, chestItem;
            if (hallow)
            {
                shell = TileID.CrystalBlock;
                wall = WallID.PearlstoneBrick;
                chestItem = ItemID.CrystalChest;
            }
            else
            {
                if (!ModContent.TryFind("CalamityMod", "CelestialRemains", out ModTile remains) || !ModContent.TryFind("CalamityMod", "MonolithChest", out ModItem monolith))
                    return true; // nothing to do without Calamity
                shell = remains.Type;
                wall = ModContent.TryFind("CalamityMod", "CelestialRemainsWall", out ModItem remainsWall) ? ContentSamples.ItemsByType[remainsWall.Type].createWall : WallID.Stone;
                chestItem = monolith.Type;
            }
            int top = (int)Main.rockLayer + 20, bottom = Main.maxTilesY - 260;
            if (bottom <= top + 20)
                return false;
            Point best = Point.Zero;
            int bestScore = -1;
            for (int attempt = 0; attempt < 4000; attempt++)
            {
                int x = rand.Next(150, Main.maxTilesX - 150 - RoomW), y = rand.Next(top, bottom - RoomH);
                int score = Score(x, y, hallow);
                if (score < 0)
                    continue;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = new Point(x, y);
                }
                if (score >= RoomW * RoomH / 2)
                    break;
            }
            if (bestScore < 0)
                return false;
            Build(best.X, best.Y, shell, wall, chestItem, hallow);
            where = best;
            return true;
        }

        /// <summary>-1: forbidden (dungeon, temple, Sunken Sea, liquid, chest); otherwise, tiles of the right biome around.</summary>
        private static int Score(int x, int y, bool hallow)
        {
            int astralStone = ModContent.TryFind("CalamityMod", "AstralStone", out ModTile st) ? st.Type : -1;
            int good = 0, solid = 0;
            for (int dx = -2; dx < RoomW + 2; dx++)
                for (int dy = -2; dy < RoomH + 2; dy++)
                {
                    Tile t = Main.tile[x + dx, y + dy];
                    if (t.LiquidAmount > 0 || t.TileType is TileID.BlueDungeonBrick or TileID.GreenDungeonBrick or TileID.PinkDungeonBrick
                        or TileID.LihzahrdBrick or TileID.Containers or TileID.Containers2 or TileID.DemonAltar
                        || t.WallType is WallID.LihzahrdBrickUnsafe)
                        return -1;
                    if (t.HasTile && t.TileType >= TileID.Count && TileLoader.GetTile(t.TileType)?.Mod.Name == "CalamityMod"
                        && (TileLoader.GetTile(t.TileType).Name.Contains("Navystone") || TileLoader.GetTile(t.TileType).Name.Contains("Eutrophic")))
                        return -1;
                    if (!t.HasTile)
                        continue;
                    if (Main.tileSolid[t.TileType])
                        solid++;
                    if (hallow ? t.TileType is TileID.Pearlstone or TileID.HallowedIce or TileID.Pearlsand or TileID.HallowSandstone
                        : t.TileType == astralStone)
                        good++;
                }
            // Buried in rock (not in mid-air in a large cavern)
            return solid * 10 < (RoomW + 4) * (RoomH + 4) * 4 ? -1 : good;
        }

        private static void Build(int x0, int y0, int shell, int wall, int chestItem, bool hallow)
        {
            for (int dx = 0; dx < RoomW; dx++)
                for (int dy = 0; dy < RoomH; dy++)
                {
                    Tile t = Main.tile[x0 + dx, y0 + dy];
                    t.ClearEverything();
                    bool edge = dx == 0 || dx == RoomW - 1 || dy == 0 || dy == RoomH - 1;
                    if (edge)
                    {
                        t.HasTile = true;
                        t.TileType = (ushort)shell;
                    }
                    else
                        t.WallType = (ushort)wall;
                }
            // Chest (2 × 2) in the middle of the floor
            var (chestTile, style) = ChestOf(chestItem);
            int cx = x0 + RoomW / 2 - 1, cy = y0 + RoomH - 2;
            int id = WorldGen.PlaceChest(cx, cy, (ushort)chestTile, false, style);
            for (int dx = 1; dx < RoomW - 1; dx++)
                for (int dy = 1; dy < RoomH - 1; dy++)
                    WorldGen.SquareTileFrame(x0 + dx, y0 + dy, false);
            for (int dx = -1; dx <= RoomW; dx++)
                for (int dy = -1; dy <= RoomH; dy++)
                    WorldGen.SquareTileFrame(x0 + dx, y0 + dy, false);
            if (id >= 0)
                Fill(Main.chest[id], hallow);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, x0 - 1, y0 - 1, RoomW + 2, RoomH + 2);
        }

        private static void Fill(Chest chest, bool hallow)
        {
            var rand = WorldGen.genRand;
            var contents = new List<(int type, int stack)>();
            if (hallow)
            {
                contents.Add((ModContent.ItemType<HallowEffigy>(), 1));
                contents.Add((ItemID.HallowedKey, 1));
                contents.Add((ItemID.CrystalShard, rand.Next(15, 21)));
                contents.Add((ItemID.HallowedTorch, rand.Next(100, 111)));
            }
            else
            {
                contents.Add((ModContent.ItemType<AstralEffigy>(), 1));
                if (ModContent.TryFind("CalamityMod", "Stardust", out ModItem stardust))
                    contents.Add((stardust.Type, rand.Next(15, 21)));
                if (ModContent.TryFind("CalamityMod", "AstralTorch", out ModItem torch))
                    contents.Add((torch.Type, rand.Next(100, 111)));
            }
            contents.Add((ItemID.GoldCoin, rand.Next(8, 11)));
            contents.Add((ItemID.GreaterHealingPotion, rand.Next(5, 9)));
            contents.Add((Utils.SelectRandom(rand, ItemID.LifeforcePotion, ItemID.EndurancePotion, ItemID.RagePotion), rand.Next(3, 6)));
            for (int i = 0; i < contents.Count && i < chest.item.Length; i++)
            {
                chest.item[i] = new Item(contents[i].type);
                chest.item[i].stack = contents[i].stack;
            }
        }
    }
}
