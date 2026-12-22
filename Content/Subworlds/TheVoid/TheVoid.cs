using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace CalamityFandom.Content.Subworlds.TheVoid
{
    /// <summary>Zones of The Void, from top to bottom (The Void page).</summary>
    public enum VoidZone { Overgrowth, RockPools, Cliffs, PureDark, Nest }

    /// <summary>
    /// The Void: dimension (SubworldLibrary) entered through a Cave Entrance. A huge Sallowrack cave in
    /// four zones linked by winding tunnels (Overgrowth, Rock Pools, Cliffs, The pure dark), with many
    /// dead ends and a single path to The Nest, the empty room at the bottom. Generation: <see cref="VoidGen"/>; rules
    /// (lights out, liquids, mirrors, enemies): VoidRules.cs.
    /// TODO: total darkness outside direct light (even with raised brightness), the Void Queen.
    /// Wiki: The Void.txt
    /// Wiki: The pure dark.txt
    /// </summary>
    public class TheVoid : Subworld
    {
        public const int W = 1200, H = 1800;
        // [choix] Zone heights (tile rows)
        public const int OvergrowthTop = 40, RockPoolsTop = 400, CliffsTop = 760, PureDarkTop = 1120, NestTop = 1560, NestBottom = 1690;
        public const int NestHalfWidth = 180;

        public override int Width => W;
        public override int Height => H;
        public override bool ShouldSave => true;
        public override bool NormalUpdates => true;
        public override List<GenPass> Tasks => new() { new PassLegacy("The Void", (progress, _) => VoidGen.Generate(progress)) };

        /// <summary>
        /// Rows of the surface and of the caverns: as high as possible (everything is underground), but Terraria's world
        /// update picks a random row between 10 and the surface - 1. Below 12, it threw on every tick, so PostUpdateWorld
        /// never ran here (liquids didn't harden).
        /// </summary>
        public const int Surface = 12, Rock = 13;

        /// <summary>Also for the Voids saved before with a surface at row 1.</summary>
        public override void OnLoad()
        {
            Main.worldSurface = Surface;
            Main.rockLayer = Rock;
        }

        public override void OnEnter() => SubworldSystem.hideUnderworld = true;
        public override void OnExit() => SubworldSystem.hideUnderworld = false;

        /// <summary>Main world progression (SubworldProgress): used by The pure dark's spawns.</summary>
        public override void CopyMainWorldData() => SubworldProgress.Copy();
        public override void ReadCopiedMainWorldData() => SubworldProgress.Read();
        public override void CopySubworldData() => SubworldProgress.CopyBack();
        public override void ReadCopiedSubworldData() => SubworldProgress.ReadBack();

        public static bool Active => SubworldSystem.IsActive<TheVoid>();

        public static VoidZone ZoneAt(int tileY) => tileY < RockPoolsTop ? VoidZone.Overgrowth
            : tileY < CliffsTop ? VoidZone.RockPools
            : tileY < PureDarkTop ? VoidZone.Cliffs
            : tileY < NestTop - 30 ? VoidZone.PureDark
            : VoidZone.Nest;
    }

    public static class VoidGen
    {
        private static UnifiedRandom rand;
        private static ushort rock;

        public static void Generate(GenerationProgress progress)
        {
            progress.Message = "Carving the Void";
            rand = WorldGen.genRand;
            rock = (ushort)ModContent.Find<ModTile>("CalamityFandom/SallowrackTile").Type;
            // Everything is underground: no sky, no ambient light
            Main.worldSurface = TheVoid.Surface;
            Main.rockLayer = TheVoid.Rock;
            for (int x = 0; x < TheVoid.W; x++)
                for (int y = 0; y < TheVoid.H; y++)
                {
                    Tile t = Main.tile[x, y];
                    t.ClearEverything();
                    t.HasTile = true;
                    t.TileType = rock;
                }

            // Arrival room and Cave Entrance (the player appears in front of it)
            int ex = TheVoid.W / 2, ey = 54;
            CarveRect(ex - 16, ey - 11, 32, 12);
            Main.spawnTileX = ex + 4;
            Main.spawnTileY = ey + 1;

            // Main path: only one, down to the Nest
            int chasmX = rand.Next(320, TheVoid.W - 320);
            var path = new List<Point>
            {
                new(ex, ey),
                new(rand.Next(250, TheVoid.W - 250), rand.Next(TheVoid.OvergrowthTop + 150, TheVoid.RockPoolsTop - 60)),
                new(rand.Next(250, TheVoid.W - 250), rand.Next(TheVoid.RockPoolsTop + 90, TheVoid.CliffsTop - 90)),
                new(chasmX, TheVoid.CliffsTop + 10),
                new(chasmX, TheVoid.PureDarkTop - 10),
                new(rand.Next(250, TheVoid.W - 250), rand.Next(TheVoid.PureDarkTop + 90, TheVoid.NestTop - 140)),
                new(TheVoid.W / 2 + rand.Next(-60, 61), TheVoid.NestTop + 5),
            };
            var trail = new List<Point>();
            mainPath = new List<Point>();
            for (int i = 0; i < path.Count - 1; i++)
                trail.AddRange(Tunnel(path[i], path[i + 1], 3, 5, int.MaxValue, mainPath));

            progress.Message = "Growing the Overgrowth";
            Caves(trail, TheVoid.OvergrowthTop + 30, TheVoid.RockPoolsTop - 15, 28, 14, 30, 9, 18, false);
            progress.Message = "Flooding the Rock Pools";
            var pools = Caves(trail, TheVoid.RockPoolsTop + 10, TheVoid.CliffsTop - 15, 18, 12, 26, 10, 18, false);
            Flood(pools);
            progress.Message = "Splitting the Cliffs";
            Cliffs(chasmX);
            progress.Message = "Darkening the pure dark";
            var dark = Caves(trail, TheVoid.PureDarkTop + 15, TheVoid.NestTop - 70, 20, 12, 24, 8, 14, true);
            PureDark(dark);
            progress.Message = "Hollowing the Nest";
            Nest();
            // The main path stays open despite the ledges, spikes and houses placed over it
            foreach (Point p in mainPath)
                CarveCircle(p.X, p.Y, 2);
            PaleMoss();
            // Cave Entrance last (the tunnels would have cut into it), placed on the arrival room's floor
            CarveRect(ex - 16, ey - 11, 32, 12);
            CaveEntranceTile.PlaceAt(ex - 2, ey - 3);
        }

        private static List<Point> mainPath;

        private static bool InWorld(int x, int y) => x > 8 && y > 8 && x < TheVoid.W - 8 && y < TheVoid.H - 8;

        private static void Clear(int x, int y)
        {
            if (!InWorld(x, y))
                return;
            Tile t = Main.tile[x, y];
            t.HasTile = false;
            t.LiquidAmount = 0;
        }

        private static void CarveCircle(int cx, int cy, int r)
        {
            for (int x = cx - r; x <= cx + r; x++)
                for (int y = cy - r; y <= cy + r; y++)
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                        Clear(x, y);
        }

        private static void CarveEllipse(int cx, int cy, int rx, int ry)
        {
            for (int x = cx - rx; x <= cx + rx; x++)
                for (int y = cy - ry; y <= cy + ry; y++)
                {
                    float dx = (x - cx) / (float)rx, dy = (y - cy) / (float)ry;
                    if (dx * dx + dy * dy <= 1f + rand.NextFloat(-0.08f, 0.08f))
                        Clear(x, y);
                }
        }

        private static void CarveRect(int x0, int y0, int w, int h)
        {
            for (int x = x0; x < x0 + w; x++)
                for (int y = y0; y < y0 + h; y++)
                    Clear(x, y);
        }

        /// <summary>Winding tunnel from a to b (random walk drawn toward the target); returns the points visited.</summary>
        private static List<Point> Tunnel(Point a, Point b, int rMin, int rMax, int maxY = int.MaxValue, List<Point> everyStep = null)
        {
            var points = new List<Point>();
            Vector2 pos = a.ToVector2(), target = b.ToVector2();
            Vector2 dir = (target - pos).SafeNormalize(Vector2.UnitY);
            for (int step = 0; step < 8000 && Vector2.Distance(pos, target) > 3f; step++)
            {
                Vector2 want = (target - pos).SafeNormalize(Vector2.UnitY);
                dir = Vector2.Normalize(dir * 0.8f + want * 0.3f + new Vector2(rand.NextFloat(-0.7f, 0.7f), rand.NextFloat(-0.7f, 0.7f)));
                pos += dir * 1.6f;
                pos.X = MathHelper.Clamp(pos.X, 30, TheVoid.W - 30);
                pos.Y = MathHelper.Clamp(pos.Y, 30, Math.Min(maxY, TheVoid.H - 30));
                CarveCircle((int)pos.X, (int)pos.Y, rand.Next(rMin, rMax + 1));
                everyStep?.Add(pos.ToPoint());
                if (step % 6 == 0)
                    points.Add(pos.ToPoint());
            }
            return points;
        }

        /// <summary>Caves of a zone, each linked to the main path by a branch (which can end in a dead end).</summary>
        private static List<Rectangle> Caves(List<Point> trail, int top, int bottom, int count, int rxMin, int rxMax, int ryMin, int ryMax, bool deadEnds)
        {
            var caves = new List<Rectangle>();
            var local = trail.FindAll(p => p.Y >= top && p.Y <= bottom);
            if (local.Count == 0)
                return caves;
            for (int i = 0; i < count; i++)
            {
                Point from = local[rand.Next(local.Count)];
                var to = new Point(Math.Clamp(from.X + rand.Next(-260, 261), 60, TheVoid.W - 60), rand.Next(top, bottom));
                Tunnel(from, to, 2, 4, bottom);
                int rx = rand.Next(rxMin, rxMax + 1), ry = rand.Next(ryMin, ryMax + 1);
                CarveEllipse(to.X, to.Y, rx, ry);
                caves.Add(new Rectangle(to.X - rx, to.Y - ry, rx * 2, ry * 2));
                // Dead ends: branches that lead nowhere
                if (deadEnds || rand.NextBool(2))
                    Tunnel(to, new Point(Math.Clamp(to.X + rand.Next(-120, 121), 60, TheVoid.W - 60), rand.Next(top, bottom)), 2, 3, bottom);
            }
            return caves;
        }

        /// <summary>Rock Pools: the whole zone is flooded, except the top of each cave (coves to catch your breath).</summary>
        private static void Flood(List<Rectangle> pools)
        {
            for (int x = 10; x < TheVoid.W - 10; x++)
                for (int y = TheVoid.RockPoolsTop; y < TheVoid.CliffsTop; y++)
                {
                    Tile t = Main.tile[x, y];
                    if (t.HasTile)
                        continue;
                    t.LiquidType = LiquidID.Water;
                    t.LiquidAmount = 255;
                }
            foreach (var r in pools)
                for (int x = r.Left; x <= r.Right; x++)
                    for (int y = r.Top; y < r.Top + r.Height * 3 / 10; y++)
                        if (InWorld(x, y) && !Main.tile[x, y].HasTile)
                            Main.tile[x, y].LiquidAmount = 0;
        }

        /// <summary>Cliffs: a vertical ravine with irregular walls, with ledges, stalagmites and stalactites.</summary>
        private static void Cliffs(int cx)
        {
            float center = cx;
            for (int y = TheVoid.CliffsTop; y < TheVoid.PureDarkTop; y++)
            {
                center = MathHelper.Clamp(center + rand.NextFloat(-0.8f, 0.8f), 200, TheVoid.W - 200);
                int half = (int)(34 + 22 * Math.Sin(y * 0.021) + 10 * Math.Sin(y * 0.077)) + rand.Next(-2, 3);
                for (int x = (int)center - half; x <= (int)center + half; x++)
                    Clear(x, y);
            }
            // Ledges hanging from one wall (a passage stays free on the other side)
            for (int y = TheVoid.CliffsTop + 30; y < TheVoid.PureDarkTop - 30; y += rand.Next(30, 55))
            {
                bool left = rand.NextBool();
                int x = cx;
                while (InWorld(x, y) && !Main.tile[x, y].HasTile)
                    x += left ? -1 : 1;
                int length = rand.Next(14, 34), thick = rand.Next(2, 5);
                for (int i = 0; i < length; i++)
                    for (int j = 0; j < thick; j++)
                        Fill(left ? x + i : x - i, y + j);
                // Stalagmites dessus, stalactites dessous
                for (int s = 0; s < 3; s++)
                {
                    int sx = left ? x + rand.Next(2, length - 2) : x - rand.Next(2, length - 2);
                    Spike(sx, y - 1, -1, rand.Next(4, 10));
                    Spike(sx + rand.Next(-3, 4), y + thick, 1, rand.Next(4, 12));
                }
            }
            // Stalactites from the ceiling of the walls
            for (int i = 0; i < 70; i++)
            {
                int x = rand.Next(60, TheVoid.W - 60), y = rand.Next(TheVoid.CliffsTop, TheVoid.PureDarkTop);
                if (Main.tile[x, y].HasTile && !Main.tile[x, y + 1].HasTile)
                    Spike(x, y + 1, 1, rand.Next(5, 16));
                else if (Main.tile[x, y].HasTile && !Main.tile[x, y - 1].HasTile)
                    Spike(x, y - 1, -1, rand.Next(5, 14));
            }
        }

        private static void Fill(int x, int y)
        {
            if (!InWorld(x, y))
                return;
            Tile t = Main.tile[x, y];
            t.HasTile = true;
            t.TileType = rock;
            t.LiquidAmount = 0;
        }

        /// <summary>Vertical triangular spike (dir = -1 upward, 1 downward).</summary>
        private static void Spike(int x, int y, int dir, int length)
        {
            for (int k = 0; k < length; k++)
            {
                int half = (length - k) / 4;
                for (int dx = -half; dx <= half; dx++)
                    Fill(x + dx, y + k * dir);
            }
        }

        /// <summary>The pure dark: caves, sand patches and ruined houses (chests).</summary>
        private static void PureDark(List<Rectangle> caves)
        {
            foreach (var c in caves)
            {
                // Sand placed on the floor rock (stable)
                if (rand.NextBool(2))
                    for (int x = c.Left; x <= c.Right; x++)
                        for (int y = c.Center.Y; y <= c.Bottom + 3; y++)
                            if (InWorld(x, y) && Main.tile[x, y].HasTile && !Main.tile[x, y - 1].HasTile && rand.Next(4) != 0)
                            {
                                Main.tile[x, y].TileType = TileID.Sand;
                                if (InWorld(x, y + 1) && Main.tile[x, y + 1].HasTile)
                                    Main.tile[x, y + 1].TileType = TileID.Sand;
                            }
            }
            int houses = 0;
            foreach (var c in caves)
            {
                if (houses >= 7 || c.Width < 26)
                    continue;
                RuinedHouse(c.Center.X - 8, c.Center.Y - 4);
                houses++;
            }
        }

        private static void RuinedHouse(int x0, int y0)
        {
            const int w = 16, h = 9;
            CarveRect(x0 - 2, y0 - 2, w + 4, h + 3);
            for (int x = x0; x < x0 + w; x++)
                for (int y = y0; y < y0 + h; y++)
                {
                    bool edge = x == x0 || x == x0 + w - 1 || y == y0 || y == y0 + h - 1;
                    Tile t = Main.tile[x, y];
                    if (!edge && rand.Next(10) < 6)
                        t.WallType = WallID.GrayBrick;
                    if (edge && (y == y0 + h - 1 || rand.Next(10) < 6))
                    {
                        t.HasTile = true;
                        t.TileType = y == y0 + h - 1 ? TileID.GrayBrick : (rand.NextBool(3) ? TileID.WoodBlock : TileID.GrayBrick);
                    }
                }
            // Chest placed on the house floor
            int cx = x0 + rand.Next(3, w - 5), cy = y0 + h - 2;
            int index = WorldGen.PlaceChest(cx, cy, TileID.Containers, false, 0);
            if (index < 0)
                return;
            // [choix] Modest loot, useful in the dark
            var loot = new List<(int type, int min, int max)>
            {
                (ItemID.NightOwlPotion, 2, 4), (ItemID.ShinePotion, 1, 3), (ItemID.SpelunkerPotion, 1, 2),
                (ItemID.TrapsightPotion, 1, 2), (ItemID.GreaterHealingPotion, 2, 5), (ItemID.GoldCoin, 3, 12),
                (ItemID.Glowstick, 10, 25), (ItemID.Bone, 10, 30),
            };
            int slot = 0;
            for (int i = 0; i < 4; i++)
            {
                var (type, min, max) = loot[rand.Next(loot.Count)];
                Main.chest[index].item[slot].SetDefaults(type);
                Main.chest[index].item[slot].stack = rand.Next(min, max + 1);
                slot++;
            }
        }

        /// <summary>The Nest: large, nearly empty room at the bottom of the world, arena of The Void's boss.</summary>
        private static void Nest()
        {
            int cx = TheVoid.W / 2;
            for (int x = cx - TheVoid.NestHalfWidth; x <= cx + TheVoid.NestHalfWidth; x++)
                for (int y = TheVoid.NestTop; y < TheVoid.NestBottom; y++)
                {
                    // Coins arrondis
                    float dx = Math.Abs(x - cx) / (float)TheVoid.NestHalfWidth, dy = (TheVoid.NestBottom - y) / (float)(TheVoid.NestBottom - TheVoid.NestTop);
                    if (dx > 0.85f && dy > 0.75f && (dx - 0.85f) / 0.15f + (dy - 0.75f) / 0.25f > 1.2f)
                        continue;
                    Clear(x, y);
                }
        }

        /// <summary>Overgrowth: exposed Sallowrack gets covered in Pale Moss.</summary>
        private static void PaleMoss()
        {
            if (!ModContent.TryFind<ModTile>("CalamityFandom/PaleMossTile", out var moss))
                return;
            for (int x = 10; x < TheVoid.W - 10; x++)
                for (int y = TheVoid.OvergrowthTop; y < TheVoid.RockPoolsTop; y++)
                {
                    Tile t = Main.tile[x, y];
                    if (!t.HasTile || t.TileType != rock || rand.Next(100) >= 65)
                        continue;
                    if (!Main.tile[x - 1, y].HasTile || !Main.tile[x + 1, y].HasTile || !Main.tile[x, y - 1].HasTile || !Main.tile[x, y + 1].HasTile)
                        t.TileType = moss.Type;
                }
        }
    }
}
