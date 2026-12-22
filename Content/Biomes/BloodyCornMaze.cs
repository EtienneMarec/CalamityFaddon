using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.WikiData;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SubworldLibrary;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;
using Terraria.Utilities;

namespace CalamityFandom.Content.Biomes
{
    /// <summary>
    /// Wiki: Bloody Corn Maze.txt — surface biome placed after Golem in the outer third on the Jungle side: Crimson
    /// grass, no trees or plants, only Blood Corn stalks (broken by any attack, sometimes drop Carnal Corn, regrow on the
    /// biome's grass). Iron brick silos (hay, flesh furniture, Shadewood chests) and sometimes flesh barns. At the
    /// end, a large silo climbed from the inside: entering it other than through the door (digging, Rod of Discord) turns
    /// the player red, then makes them explode. Going down from it, the Judgement Hall: chests and a deactivated Ravager.
    /// Enemies: Province Pilferer and Perforator Cyst only.
    /// Choices (size, structures, loot, delays): docs/decisions.md, Bloody Corn Maze section.
    /// </summary>
    public class CornMazeSystem : ModSystem
    {
        public static CornMazeSystem Instance => ModContent.GetInstance<CornMazeSystem>();

        public bool Generated;
        public int X0, X1;
        /// <summary>Protected interiors (large silo, shaft, Judgement Hall) and the large silo's door, in tiles.</summary>
        public Rectangle Silo, Shaft, Hall, Door;

        public const string Message = "One must wonder why the farmers left in such a hurry...";

        public bool InMaze(int x, int y) => Generated && x >= X0 && x <= X1 && y < Main.worldSurface + 15;
        public bool Protected(int x, int y) => Generated && (Silo.Contains(x, y) || Shaft.Contains(x, y) || Hall.Contains(x, y));

        public override void ClearWorld()
        {
            Generated = false;
            X0 = X1 = 0;
            Silo = Shaft = Hall = Door = Rectangle.Empty;
        }

        private static int[] Pack(Rectangle r) => new[] { r.X, r.Y, r.Width, r.Height };
        private static Rectangle Unpack(int[] a) => a is { Length: 4 } ? new Rectangle(a[0], a[1], a[2], a[3]) : Rectangle.Empty;

        public override void SaveWorldData(TagCompound tag)
        {
            if (!Generated)
                return;
            tag["cornMaze"] = new[] { X0, X1 };
            tag["cornSilo"] = Pack(Silo);
            tag["cornShaft"] = Pack(Shaft);
            tag["cornHall"] = Pack(Hall);
            tag["cornDoor"] = Pack(Door);
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Generated = tag.ContainsKey("cornMaze");
            if (!Generated)
                return;
            int[] b = tag.GetIntArray("cornMaze");
            X0 = b[0];
            X1 = b[1];
            Silo = Unpack(tag.GetIntArray("cornSilo"));
            Shaft = Unpack(tag.GetIntArray("cornShaft"));
            Hall = Unpack(tag.GetIntArray("cornHall"));
            Door = Unpack(tag.GetIntArray("cornDoor"));
        }

        public override void NetSend(BinaryWriter w)
        {
            w.Write(Generated);
            w.Write(X0);
            w.Write(X1);
            foreach (Rectangle r in new[] { Silo, Shaft, Hall, Door })
            {
                w.Write(r.X);
                w.Write(r.Y);
                w.Write(r.Width);
                w.Write(r.Height);
            }
        }

        public override void NetReceive(BinaryReader r)
        {
            Generated = r.ReadBoolean();
            X0 = r.ReadInt32();
            X1 = r.ReadInt32();
            Rectangle Read() => new(r.ReadInt32(), r.ReadInt32(), r.ReadInt32(), r.ReadInt32());
            Silo = Read();
            Shaft = Read();
            Hall = Read();
            Door = Read();
        }

        public override void PostUpdateWorld()
        {
            if (Generated || Main.netMode == NetmodeID.MultiplayerClient || SubworldSystem.AnyActive() || Main.GameUpdateCount % 120 != 60 || !NPC.downedGolemBoss)
                return;
            Generated = true;
            if (!Generate(Main.rand))
            {
                // [choix] No free space: stop trying (otherwise every 2 s)
                Generated = true;
                X0 = X1 = -1;
                return;
            }
            Announce();
        }

        public static void Announce()
        {
            if (Main.netMode == NetmodeID.Server)
            {
                Netplay.ResetSections();
                NetMessage.SendData(MessageID.WorldData);
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(Message), new Color(200, 40, 50));
            }
            else
                Main.NewText(Message, new Color(200, 40, 50));
        }

        // ------------------------------------------------------------------ generation

        private static int Item(int id) => ContentSamples.ItemsByType[id].createTile;
        private static int Style(int id) => ContentSamples.ItemsByType[id].placeStyle;
        private static int Wall(int id) => ContentSamples.ItemsByType[id].createWall;

        /// <summary>First solid tile of the column (ground), or -1.</summary>
        public static int Surface(int x)
        {
            for (int y = Math.Max(40, (int)(Main.worldSurface * 0.35)); y < Main.worldSurface + 40 && y < Main.maxTilesY - 50; y++)
            {
                Tile t = Main.tile[x, y];
                if (t.HasTile && Main.tileSolid[t.TileType] && !Main.tileSolidTop[t.TileType] && t.TileType != TileID.Cloud
                    && t.TileType != TileID.RainCloud && t.TileType != TileID.LeafBlock && t.TileType != TileID.LivingMahoganyLeaves)
                    return y;
            }
            return -1;
        }

        /// <summary>Area free of buildings: few house walls, no chest above ground.</summary>
        private static bool Clean(int x0, int width, int[] surf)
        {
            int house = 0;
            for (int x = x0; x < x0 + width; x++)
            {
                if (surf[x - x0] < 0)
                    return false;
                for (int y = surf[x - x0] - 40; y < surf[x - x0] + 8; y++)
                {
                    Tile t = Main.tile[x, y];
                    if (t.WallType > 0 && Main.wallHouse[t.WallType])
                        house++;
                    if (t.HasTile && (TileID.Sets.BasicChest[t.TileType] || t.TileType == TileID.Beds || t.TileType == TileID.Signs))
                        return false;
                }
            }
            return house < 15;
        }

        /// <summary>Places the biome; false if there is no free space in the outer third on the Jungle side.</summary>
        public bool Generate(UnifiedRandom rand)
        {
            int width = Math.Clamp(Main.maxTilesX / 14, 260, 600);
            bool jungleRight = Main.dungeonX < Main.maxTilesX / 2;
            int lo = jungleRight ? Main.maxTilesX * 2 / 3 : 380, hi = jungleRight ? Main.maxTilesX - 380 - width : Main.maxTilesX / 3 - width;
            if (hi < lo)
                hi = lo;
            for (int attempt = 0; attempt < 40; attempt++)
            {
                int x0 = attempt == 0 ? (lo + hi) / 2 : rand.Next(lo, hi + 1);
                int[] surf = Enumerable.Range(x0, width).Select(Surface).ToArray();
                if (!Clean(x0, width, surf))
                    continue;
                Build(x0, width, surf, jungleRight, rand);
                return true;
            }
            return false;
        }

        private void Build(int x0, int width, int[] surf, bool outerRight, UnifiedRandom rand)
        {
            Generated = true;
            X0 = x0;
            X1 = x0 + width - 1;
            // Ground: no more plants or trees; Crimson grass, dirt, Crimstone below
            for (int i = 0; i < width; i++)
            {
                int x = x0 + i, s = surf[i];
                for (int y = s - 60; y < s; y++)
                {
                    Tile t = Main.tile[x, y];
                    t.ClearTile();
                    t.WallType = 0;
                    t.LiquidAmount = 0;
                }
                for (int y = s; y < s + 30; y++)
                {
                    Tile t = Main.tile[x, y];
                    if (!t.HasTile || !Main.tileSolid[t.TileType] || TileID.Sets.BasicChest[t.TileType])
                        continue;
                    if (y == s)
                        t.TileType = TileID.CrimsonGrass;
                    else if (y < s + 6)
                        t.TileType = TileID.Dirt;
                    else if (t.TileType == TileID.Stone || t.TileType == TileID.Mud || t.TileType == TileID.Sand)
                        t.TileType = TileID.Crimstone;
                }
                if (Main.tile[x, s].HasTile && !Main.tile[x, s + 1].HasTile)
                    Main.tile[x, s].TileType = TileID.Crimstone;
            }

            // Large silo at the outer end; silos and barns along the rest
            const int BigW = 14;
            int bigX = outerRight ? X1 - BigW - 6 : X0 + 6;
            BigSilo(bigX, Flatten(bigX - 2, BigW + 4, surf, x0), BigW, !outerRight, rand);
            int count = Math.Max(2, width / 90), barns = rand.Next(0, 3);
            var spots = new List<int>();
            for (int k = 0; k < count + barns; k++)
            {
                for (int tries = 0; tries < 30; tries++)
                {
                    int x = rand.Next(X0 + 8, X1 - 26);
                    if (Math.Abs(x - bigX) < BigW + 26 || spots.Any(o => Math.Abs(o - x) < 30))
                        continue;
                    spots.Add(x);
                    if (k < count)
                        SmallSilo(x, Flatten(x - 1, 12, surf, x0), rand);
                    else
                        Barn(x, Flatten(x - 1, 20, surf, x0), rand);
                    break;
                }
            }

            // Blood Corn wherever there is room
            int corn = ModContent.TileType<BloodCornTile>();
            for (int x = X0; x <= X1; x++)
            {
                int s = Surface(x);
                if (s > 0 && rand.NextFloat() < 0.6f)
                    BloodCornTile.Grow(x, s - 1, corn);
            }
            for (int x = X0 - 2; x <= X1 + 2; x++)
                for (int y = (int)(Main.worldSurface * 0.35); y < Hall.Bottom + 4 && y < Main.maxTilesY - 20; y++)
                    if (x >= Shaft.Left - 8 && x <= Shaft.Right + 8 || y < Main.worldSurface + 40 || Hall.Contains(x, y))
                        WorldGen.SquareTileFrame(x, y, false);
        }

        /// <summary>Flattens [x, x + w) to the average ground level; returns the ground row (first solid tile).</summary>
        private static int Flatten(int x, int w, int[] surf, int x0)
        {
            int baseY = (int)Math.Round(Enumerable.Range(x, w).Select(c => surf[Math.Clamp(c - x0, 0, surf.Length - 1)]).Average());
            for (int c = x; c < x + w; c++)
            {
                for (int y = baseY - 60; y < baseY; y++)
                    Main.tile[c, y].ClearTile();
                for (int y = baseY; y < baseY + 8; y++)
                {
                    Tile t = Main.tile[c, y];
                    if (!t.HasTile || !Main.tileSolid[t.TileType])
                    {
                        t.ClearTile();
                        t.HasTile = true;
                        t.TileType = y == baseY ? TileID.CrimsonGrass : TileID.Dirt;
                    }
                    else if (y == baseY)
                        t.TileType = TileID.CrimsonGrass;
                }
            }
            return baseY;
        }

        private static void Solid(int x, int y, int type)
        {
            Tile t = Main.tile[x, y];
            t.ClearTile();
            t.HasTile = true;
            t.TileType = (ushort)type;
        }

        private static void Clear(int x, int y) => Main.tile[x, y].ClearTile();

        private static void Place(int x, int y, int item) => WorldGen.PlaceTile(x, y, Item(item), true, true, -1, Style(item));

        private static void Chest(int x, int y, UnifiedRandom rand, bool hall)
        {
            int c = WorldGen.PlaceChest(x, y, (ushort)Item(ItemID.ShadewoodChest), false, Style(ItemID.ShadewoodChest));
            if (c < 0)
                return;
            int slot = 0;
            void Add(int type, int min, int max)
            {
                if (type > 0 && slot < Terraria.Chest.maxItems)
                {
                    Main.chest[c].item[slot].SetDefaults(type);
                    Main.chest[c].item[slot++].stack = rand.Next(min, max + 1);
                }
            }
            // [choix] Butin
            if (hall)
            {
                Add(ModContent.TryFind<ModItem>("CalamityMod/FleshyGeode", out var geode) ? geode.Type : -1, 1, 1);
                Add(new[] { ItemID.RagePotion, ItemID.WrathPotion, ItemID.LifeforcePotion }[rand.Next(3)], 2, 4);
                Add(ItemID.GreaterHealingPotion, 4, 8);
                Add(ItemID.GoldCoin, 5, 12);
            }
            else
            {
                Add(rand.NextBool() ? ItemID.IronBar : ItemID.LeadBar, 5, 12);
                Add(ItemID.HealingPotion, 2, 5);
                Add(ItemID.Hay, 20, 50);
                Add(ItemID.GoldCoin, 1, 3);
            }
            Add(WikiRecipes.ResolveItem("Carnal Corn"), hall ? 5 : 2, hall ? 10 : 5);
        }

        /// <summary>Silo: 10 wide, 24 high, iron bricks, lead brick roof, hay, platform, flesh furniture,
        /// Shadewood chest; opening on the left at ground level.</summary>
        private static void SmallSilo(int x, int baseY, UnifiedRandom rand)
        {
            const int W = 10, H = 24;
            int top = baseY - H, iron = Item(ItemID.IronBrick), lead = Item(ItemID.LeadBrick);
            for (int dx = 0; dx < W; dx++)
                for (int y = top; y < baseY; y++)
                {
                    bool edge = dx == 0 || dx == W - 1;
                    if (edge)
                        Solid(x + dx, y, iron);
                    else
                    {
                        Clear(x + dx, y);
                        Main.tile[x + dx, y].WallType = (ushort)Wall(ItemID.IronBrickWall);
                    }
                }
            for (int row = 0; row < 3; row++)
                for (int dx = row; dx < W - row; dx++)
                    Solid(x + dx, top - row, lead);
            for (int y = baseY - 3; y < baseY; y++)
                Clear(x, y);
            // Hay (right half, 4 rows), platform at mid-height
            for (int dx = W / 2; dx < W - 1; dx++)
                for (int y = baseY - 4; y < baseY; y++)
                    Solid(x + dx, y, TileID.HayBlock);
            int mid = baseY - 12;
            for (int dx = 1; dx < W - 1; dx++)
                Place(x + dx, mid, ItemID.ShadewoodPlatform);
            for (int y = mid + 1; y < baseY - 4; y++)
                Solid(x + 1, y, TileID.Chain);
            Place(x + 3, mid - 1, ItemID.FleshTable);
            Place(x + 6, mid - 1, ItemID.FleshChair);
            for (int y = top + 1; y < mid - 4; y++)
                Solid(x + W / 2, y, TileID.Chain);
            Chest(x + W / 2 + 1, baseY - 5, rand, false);
        }

        /// <summary>Flesh barn: 18 × 9, flesh walls, Stone Slab floor, flesh bed, chair, table and candle.</summary>
        private static void Barn(int x, int baseY, UnifiedRandom rand)
        {
            const int W = 18, H = 9;
            int top = baseY - H, flesh = TileID.FleshBlock;
            for (int dx = 0; dx < W; dx++)
                for (int y = top; y < baseY; y++)
                {
                    bool edge = dx == 0 || dx == W - 1 || y == top;
                    if (edge)
                        Solid(x + dx, y, flesh);
                    else
                    {
                        Clear(x + dx, y);
                        Main.tile[x + dx, y].WallType = (ushort)Wall(ItemID.FleshBlockWall);
                    }
                }
            for (int dx = 0; dx < W; dx++)
                Solid(x + dx, baseY, TileID.StoneSlab);
            for (int y = baseY - 3; y < baseY; y++)
            {
                Clear(x, y);
                Clear(x + W - 1, y);
            }
            Place(x + 3, baseY - 1, ItemID.FleshBed);
            Place(x + 8, baseY - 1, ItemID.FleshTable);
            Place(x + 8, baseY - 3, ItemID.FleshCandle);
            Place(x + 11, baseY - 1, ItemID.FleshChair);
            if (rand.NextBool())
                Chest(x + 14, baseY - 1, rand, false);
        }

        /// <summary>Large silo (14 × 70, double walls), staggered platforms, door on the biome side, shaft down to the
        /// Judgement Hall (70 × 22, flesh, 4 chests, deactivated Ravager).</summary>
        private void BigSilo(int x, int baseY, int w, bool doorRight, UnifiedRandom rand)
        {
            const int H = 70;
            int top = baseY - H, iron = Item(ItemID.IronBrick), lead = Item(ItemID.LeadBrick);
            for (int dx = 0; dx < w; dx++)
                for (int y = top; y < baseY; y++)
                {
                    bool edge = dx < 2 || dx >= w - 2 || y < top + 2;
                    if (edge)
                        Solid(x + dx, y, iron);
                    else
                    {
                        Clear(x + dx, y);
                        Main.tile[x + dx, y].WallType = (ushort)Wall(ItemID.IronBrickWall);
                    }
                }
            for (int row = 0; row < 4; row++)
                for (int dx = row; dx < w - row; dx++)
                    Solid(x + dx, top - row, lead);
            int doorX = doorRight ? x + w - 2 : x;
            for (int y = baseY - 3; y < baseY; y++)
            {
                Clear(doorX, y);
                Clear(doorX + 1, y);
            }
            for (int y = top + 8; y < baseY - 4; y += 7)
            {
                bool left = (y - top) / 7 % 2 == 0;
                for (int dx = left ? 2 : w / 2; dx < (left ? w / 2 + 1 : w - 2); dx++)
                    Place(x + dx, y, ItemID.ShadewoodPlatform);
            }
            int cx = x + w / 2 - 2;
            for (int y = top + 2; y < baseY; y++)
                Solid(cx + 1, y, TileID.Chain);
            Silo = new Rectangle(x + 2, top + 2, w - 4, H - 2);
            Door = new Rectangle(doorRight ? doorX - 0 : doorX - 2, baseY - 3, 4, 3);

            // Shaft: 4 wide, iron bricks, chain in the middle
            int hallTop = Math.Max(baseY + 70, (int)Main.worldSurface + 40), hallH = 22, hallW = 70;
            hallTop = Math.Min(hallTop, Main.maxTilesY - 260);
            for (int y = baseY; y < hallTop + 3; y++)
                for (int dx = -2; dx < 6; dx++)
                {
                    bool edge = dx < 0 || dx >= 4;
                    if (edge)
                        Solid(cx + dx, y, iron);
                    else
                    {
                        Clear(cx + dx, y);
                        Main.tile[cx + dx, y].WallType = (ushort)Wall(ItemID.IronBrickWall);
                        Main.tile[cx + dx, y].LiquidAmount = 0;
                    }
                }
            for (int y = baseY; y < hallTop + 3; y++)
                Solid(cx + 1, y, TileID.Chain);
            Shaft = new Rectangle(cx, baseY, 4, hallTop + 3 - baseY);

            // Judgement Hall
            int hx = cx + 2 - hallW / 2;
            for (int dx = -3; dx < hallW + 3; dx++)
                for (int y = hallTop - 3; y < hallTop + hallH + 3; y++)
                {
                    bool inside = dx >= 0 && dx < hallW && y >= hallTop && y < hallTop + hallH;
                    Tile t = Main.tile[hx + dx, y];
                    if (inside)
                    {
                        t.ClearTile();
                        t.LiquidAmount = 0;
                        t.WallType = (ushort)Wall(ItemID.FleshBlockWall);
                    }
                    else if (y < hallTop || y >= hallTop + hallH || dx < 0 || dx >= hallW)
                        Solid(hx + dx, y, y >= hallTop + hallH ? TileID.StoneSlab : TileID.FleshBlock);
                }
            for (int y = hallTop - 3; y < hallTop; y++)
                for (int dx = 0; dx < 4; dx++)
                    Clear(cx + dx, y);
            for (int y = hallTop - 3; y < hallTop + hallH - 1; y++)
                if (y < hallTop + 6)
                    Solid(cx + 1, y, TileID.Chain);
            int floor = hallTop + hallH - 1;
            foreach (int dx in new[] { 6, 16, hallW - 18, hallW - 8 })
                Chest(hx + dx, floor, rand, true);
            foreach (int dx in new[] { 11, hallW - 13 })
            {
                Place(hx + dx, floor, ItemID.FleshTable);
                Place(hx + dx, floor - 2, ItemID.FleshCandle);
            }
            WorldGen.PlaceTile(hx + hallW / 2 + 12, floor, ModContent.TileType<DeactivatedRavagerTile>(), true, true);
            Hall = new Rectangle(hx, hallTop - 3, hallW, hallH + 3);
        }
    }

    // ------------------------------------------------------------------ tuiles

    /// <summary>Wiki: Plants.txt (Blood Corn Stalks) — 1 × 3 stalk on Crimson grass, broken by any attack;
    /// [choix] one chance in 5 to drop a Carnal Corn; no item to place it.</summary>
    public class BloodCornTile : ModTile
    {
        public override string Texture => "CalamityFandom/Assets/CornMaze/BloodCornTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileCut[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.SwaysInWindBasic[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1xX);
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateWidth = 18;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, 1, 0);
            TileObjectData.newTile.AnchorValidTiles = new int[] { TileID.CrimsonGrass };
            TileObjectData.addTile(Type);
            HitSound = SoundID.Grass;
            DustType = DustID.Blood;
            AddMapEntry(new Color(170, 40, 50));
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            // Wiki: Crimtato.txt — "rarely found growing within the Bloody Corn Maze" ([choix] 1 stalk in 50 hides one)
            int crimtato = WikiRecipes.ResolveItem("Crimtato");
            if (crimtato > 0 && Main.rand.NextBool(50))
                Terraria.Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 48, crimtato);
            if (!Main.rand.NextBool(5))
                return;
            int corn = WikiRecipes.ResolveItem("Carnal Corn");
            if (corn > 0)
                Terraria.Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 48, corn);
        }

        /// <summary>Places a stalk whose bottom tile is (x, bottom), if the 3 tiles are free and the ground is Crimson
        /// grass.</summary>
        public static bool Grow(int x, int bottom, int type)
        {
            Tile ground = Main.tile[x, bottom + 1];
            if (!ground.HasTile || ground.TileType != TileID.CrimsonGrass || ground.IsHalfBlock || ground.Slope != SlopeType.Solid)
                return false;
            for (int k = 0; k < 3; k++)
            {
                Tile t = Main.tile[x, bottom - k];
                if (t.HasTile || t.LiquidAmount > 0)
                    return false;
            }
            for (int k = 0; k < 3; k++)
            {
                Tile t = Main.tile[x, bottom - 2 + k];
                t.HasTile = true;
                t.TileType = (ushort)type;
                t.TileFrameX = 0;
                t.TileFrameY = (short)(k * 18);
            }
            return true;
        }
    }

    /// <summary>Deactivated Ravager of the Judgement Hall: an invisible, indestructible tile that draws Calamity's Ravager
    /// body, darkened. [choix] No fight.</summary>
    public class DeactivatedRavagerTile : ModTile
    {
        public override string Texture => "CalamityFandom/Assets/CornMaze/DeactivatedRavagerTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(120, 70, 70), Language.GetText("Mods.CalamityFandom.Tiles.DeactivatedRavagerTile.MapEntry"));
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;

        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (!ModContent.RequestIfExists<Texture2D>("CalamityMod/NPCs/Ravager/RavagerBody", out var asset))
                return;
            Texture2D tex = asset.Value;
            int frameH = tex.Height / 7;
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
            Vector2 pos = new Vector2(i * 16 + 8, j * 16 + 16) - Main.screenPosition + zero;
            Color c = Lighting.GetColor(i, j - 4).MultiplyRGB(new Color(110, 100, 100));
            spriteBatch.Draw(tex, pos, new Rectangle(0, 0, tex.Width, frameH), c, 0f, new Vector2(tex.Width / 2f, frameH), 1f, SpriteEffects.None, 0f);
        }
    }

    // ------------------------------------------------------------------ biome, joueurs, PNJ

    public class BloodyCornMazeBiome : ModBiome
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
        public override int Music => MusicID.Crimson;
        public override string BestiaryIcon => "CalamityFandom/Assets/CornMaze/BloodCornTile";
        public override string MapBackground => "Terraria/Images/MapBG7";

        public override bool IsBiomeActive(Player player)
        {
            Point p = player.Center.ToTileCoordinates();
            return CornMazeSystem.Instance.InMaze(p.X, p.Y) || CornMazeSystem.Instance.Hall.Contains(p);
        }
    }

    public class CornMazeGlobalTile : GlobalTile
    {
        /// <summary>Blood Corn regrows on the biome's Crimson grass ([choix] one chance in 30 per update).</summary>
        public override void RandomUpdate(int i, int j, int type)
        {
            if (type != TileID.CrimsonGrass || !CornMazeSystem.Instance.InMaze(i, j) || !Main.rand.NextBool(30))
                return;
            if (BloodCornTile.Grow(i, j - 1, ModContent.TileType<BloodCornTile>()) && Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j - 3, 1, 3);
        }
    }

    public class CornMazePlayer : ModPlayer
    {
        private bool entered;
        public int Bleed;
        public const int BleedTime = 180;

        public override void PostUpdate()
        {
            var sys = CornMazeSystem.Instance;
            if (!sys.Generated || Player.dead)
            {
                Bleed = 0;
                return;
            }
            Point p = Player.Center.ToTileCoordinates();
            bool inside = sys.Protected(p.X, p.Y);
            if (sys.Door.Contains(p))
                entered = true;
            else if (!inside)
                entered = false;
            if (!inside || entered)
            {
                Bleed = Math.Max(0, Bleed - 3);
                return;
            }
            // Entered by digging or teleported: turns red, then explodes into blood
            Bleed++;
            if (Main.rand.NextFloat() < Bleed / (float)BleedTime)
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.Blood);
            if (Bleed >= BleedTime && Player.whoAmI == Main.myPlayer)
            {
                for (int k = 0; k < 60; k++)
                    Dust.NewDust(Player.position, Player.width, Player.height, DustID.Blood, Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-6f, 6f), 0, default, 1.6f);
                Player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.CornMaze.Explode", Player.name)), 9999, 0);
                Bleed = 0;
            }
        }

        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            if (Bleed <= 0)
                return;
            float k = 1f - 0.8f * Bleed / BleedTime;
            g *= k;
            b *= k;
        }
    }

    public class CornMazeGlobalNPC : GlobalNPC
    {
        private static int pilferer = -2;

        public override void Unload() => pilferer = -2;

        /// <summary>"Mostly devoid of enemies aside from Province Pilferers and Perforator Cysts". [choix] Weights 0.25 and 0.15.</summary>
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            Point p = spawnInfo.Player.Center.ToTileCoordinates();
            if (!CornMazeSystem.Instance.InMaze(p.X, p.Y) || spawnInfo.Invasion)
                return;
            pool.Clear();
            if (pilferer == -2)
                pilferer = WikiNames.FindNPCs("Province Pilferer").FirstOrDefault(t => t > 0, -1);
            if (pilferer > 0)
                pool[pilferer] = 0.25f;
            if (ModContent.TryFind<ModNPC>("CalamityMod/PerforatorCyst", out var cyst) && !NPC.AnyNPCs(cyst.Type))
                pool[cyst.Type] = 0.15f;
        }
    }

    /// <summary>[technique] Test: /wikicornmaze places the biome right away (and returns the large silo's position).</summary>
    public class CornMazeCommand : ModCommand
    {
        public override CommandType Type => CommandType.World;
        public override string Command => "wikicornmaze";
        public override string Usage => "/wikicornmaze";
        public override string Description => "Generates the Bloody Corn Maze now (testing).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            var sys = CornMazeSystem.Instance;
            if (!sys.Generate(Main.rand))
            {
                caller.Reply("No free room for the Bloody Corn Maze.");
                return;
            }
            CornMazeSystem.Announce();
            caller.Reply($"Bloody Corn Maze: tiles {sys.X0}-{sys.X1}, big silo door at {sys.Door.X}, {sys.Door.Y}");
        }
    }
}
