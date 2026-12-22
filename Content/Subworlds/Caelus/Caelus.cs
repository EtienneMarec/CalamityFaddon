using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Tiles.Caelus;
using CalamityMod;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace CalamityFandom.Content.Subworlds.Caelus
{
    /// <summary>
    /// Caelus ("Deimos, the Starborn Princess" addon): dimension entered with the Q.C.S.T.T. An empty world dotted with
    /// structures (planetoids, stars, meteors, comets, clouds, orbs, Aetherial Diamond, Draedon station), each
    /// at its own altitudes. Generated once; on each entry, new structures appear in empty spaces,
    /// new kinds depending on progression. Same width as the main world, 10% shorter. Gravity of the top of the
    /// space layer; dropped items stay still; touching the bottom of the world or a Magic Mirror brings you back to the main
    /// world. Breath, flight, cancelled effects, wildlife by altitude, Q.C.S.T.T.: CaelusRules.cs.
    /// Luminous Altar and Aetherial Guardian, Olistene: Content/NPCs/Olistene/. Pitchblende planetoids:
    /// Content/Tiles/Caelus/CaelusOres.cs. Martian Madness shared with the main world: CaelusMartians.cs. TODO: Rendplate.
    /// Wiki: Caelus.txt
    /// </summary>
    public class Caelus : Subworld
    {
        // [technique] Main world size copied on entry (read by SubworldLibrary before generation); otherwise,
        // that of a medium world
        public override int Width => MainSize("CalamityFandom.mainW", 4200);
        public override int Height => (int)(MainSize("CalamityFandom.mainH", 1200) * 0.9f);

        private static int MainSize(string key, int fallback)
        {
            try
            {
                int v = SubworldSystem.ReadCopiedWorldData<int>(key);
                return v > 0 ? v : fallback;
            }
            catch
            {
                return fallback;
            }
        }

        public override bool ShouldSave => true;
        public override bool NormalUpdates => true;
        public override List<GenPass> Tasks => new() { new PassLegacy("Caelus", (progress, _) => CaelusGen.Generate(progress, Main.maxTilesX, Main.maxTilesY)) };

        public static bool Active => SubworldSystem.IsActive<Caelus>();

        /// <summary>Altitude of row <paramref name="y"/>: 0 at the bottom of the world, 1 at the top (table on the page).</summary>
        public static float Altitude(float y) => 1f - y / Main.maxTilesY;

        public override void CopyMainWorldData()
        {
            SubworldProgress.Copy();
            CaelusMartians.CopyIn();
            if (!SubworldSystem.AnyActive())
            {
                SubworldSystem.CopyWorldData("CalamityFandom.mainW", Main.maxTilesX);
                SubworldSystem.CopyWorldData("CalamityFandom.mainH", Main.maxTilesY);
            }
        }

        public override void ReadCopiedMainWorldData()
        {
            SubworldProgress.Read();
            CaelusMartians.ReadIn();
        }

        public override void CopySubworldData()
        {
            SubworldProgress.CopyBack();
            CaelusMartians.CopyBack();
        }

        public override void ReadCopiedSubworldData()
        {
            SubworldProgress.ReadBack();
            CaelusMartians.ReadBack();
        }

        /// <summary>"When the subworld is entered various structures will be spawned in empty spaces"; the Security
        /// Chests unlocked by progression fill up.</summary>
        public override void OnLoad()
        {
            // Also for the worlds saved with lower layers
            OpenSky.SetLayers(Main.maxTilesY);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            CaelusGen.SetSize(Main.maxTilesX, Main.maxTilesY);
            CaelusGen.AddStructures(new UnifiedRandom(), CaelusGen.PerEntry);
            CaelusSecurity.FillUnlocked();
        }

        /// <summary>"Gravity is the same as the top of the space layer" (Terraria's 0.25 factor); "items ... will
        /// stay in place": no gravity.</summary>
        public override float GetGravity(Entity entity) => entity is Item ? 0f : 0.25f;
    }

    /// <summary>A kind of structure: weight, altitudes (0 at the bottom, 1 at the top), progression condition, builder
    /// (returns false if it placed nothing).</summary>
    public record CaelusStructure(string Name, float Weight, float Low, float High, Func<bool> Unlocked, Func<Point, UnifiedRandom, bool> Build);

    public static class CaelusGen
    {
        private static int W = 4200, H = 1080;

        // [choix] One structure per 13,000 tiles at creation (about 330 in a medium world); one fourteenth more on
        // each entry (if there is room)
        public static int Initial => W * H / 13000;
        public static int PerEntry => Math.Max(10, Initial / 14);

        public static void SetSize(int w, int h)
        {
            W = w;
            H = h;
        }

        /// <summary>Tile placed by the wiki item of that name, otherwise its material block (-1 if none).</summary>
        public static int TileOf(string name)
        {
            int item = WikiRecipes.ResolveItem(name);
            int tile = item > 0 ? ContentSamples.ItemsByType[item].createTile : -1;
            return tile >= 0 ? tile : CaelusMaterialTile.TypeOf(name);
        }

        public static int WallOf(string name)
        {
            int item = WikiRecipes.ResolveItem(name);
            return item > 0 ? ContentSamples.ItemsByType[item].createWall : -1;
        }

        private static float AltY(float altitude) => (1f - altitude) * H;

        public static void Generate(GenerationProgress progress, int w, int h)
        {
            progress.Message = "Scattering Caelus";
            SetSize(w, h);
            // The whole world is "above the surface": full daylight, no cave background
            OpenSky.SetLayers(H);
            for (int x = 0; x < W; x++)
                for (int y = 0; y < H; y++)
                    Main.tile[x, y].ClearEverything();
            CaelusSecurity.Pending.Clear();
            var rand = WorldGen.genRand;
            // [choix] Arrival: a cloud in the center, below 7.5% altitude (breathable there), above the bottom edge
            int sx = W / 2, sy = H - 75;
            Cloud(new Point(sx, sy), rand, 22, 5, false);
            Main.spawnTileX = sx;
            Main.spawnTileY = sy - 6;
            while (Main.spawnTileY < sy + 6 && !Main.tile[sx, Main.spawnTileY].HasTile)
                Main.spawnTileY++;
            Main.spawnTileY--;
            // Unique structures: the Aetherial Diamond in the center, the station around 65%
            AetherialDiamond(new Point(W / 2, H / 2), rand);
            BioCenterStation(new Point(W / 2 + (rand.NextBool() ? 1 : -1) * rand.Next(W / 8, W / 4), (int)AltY(0.65f)), rand);
            AddStructures(rand, Initial);
        }

        /// <summary>Places up to <paramref name="count"/> unlocked structures in empty spaces, at their altitudes.</summary>
        public static int AddStructures(UnifiedRandom rand, int count)
        {
            var kinds = Kinds.Where(k => k.Unlocked()).ToList();
            float total = kinds.Sum(k => k.Weight);
            int placed = 0;
            for (int attempt = 0; attempt < count * 25 && placed < count; attempt++)
            {
                float roll = rand.NextFloat(total);
                CaelusStructure kind = kinds[^1];
                foreach (var k in kinds)
                {
                    if ((roll -= k.Weight) <= 0f)
                    {
                        kind = k;
                        break;
                    }
                }
                int y = (int)AltY(rand.NextFloat(kind.Low, kind.High));
                y = Math.Clamp(y, 70, H - 90);
                var at = new Point(rand.Next(80, W - 80), y);
                if (!Empty(at.X - 45, at.Y - 32, 90, 64))
                    continue;
                try
                {
                    if (kind.Build(at, rand))
                        placed++;
                }
                catch (Exception e)
                {
                    ModContent.GetInstance<CalamityFandom>().Logger.Warn("Caelus : structure " + kind.Name + " en erreur", e);
                }
            }
            if (Main.netMode == NetmodeID.Server && placed > 0)
                Netplay.ResetSections();
            return placed;
        }

        private static bool Empty(int x0, int y0, int w, int h)
        {
            for (int x = x0; x < x0 + w; x += 2)
                for (int y = y0; y < y0 + h; y += 2)
                {
                    if (!WorldGen.InWorld(x, y, 20))
                        return false;
                    Tile t = Main.tile[x, y];
                    if (t.HasTile || t.WallType != 0 || t.LiquidAmount > 0)
                        return false;
                }
            return true;
        }

        // Progression: flags copied from the main world
        private static bool Always() => true;
        public static bool EvilBoss() => DownedBossSystem.downedHiveMind || DownedBossSystem.downedPerforator;
        private static int MechCount() => (NPC.downedMechBoss1 ? 1 : 0) + (NPC.downedMechBoss2 ? 1 : 0) + (NPC.downedMechBoss3 ? 1 : 0);

        /// <summary>
        /// Structures from the page (Structures section) and altitudes from the Notes table: clouds at the bottom (below 10%),
        /// Life Crystal and ore planetoids up to 35%, meteors and comets from 12.5 to 90%, stars and orbs above
        /// 20%, Luminite planetoids up to 45%. [choix] Weights, sizes and lower bounds not given (planetoids from
        /// 10%, Luminite from 15%).
        /// </summary>
        public static readonly List<CaelusStructure> Kinds = new()
        {
            new("Cloud", 2.5f, 0.02f, 0.10f, Always, (p, r) => Cloud(p, r, r.Next(9, 18), r.Next(3, 6), true)),
            new("Life Crystal Planetoid", 0.7f, 0.10f, 0.35f, Always, (p, r) => LifeCrystalPlanetoid(p, r)),
            new("Ore Planetoid", 0.9f, 0.10f, 0.35f, Always, (p, r) => OrePlanetoid(p, r)),
            new("Meteor", 1.2f, 0.125f, 0.90f, Always, (p, r) => Meteor(p, r)),
            new("Comet", 1.2f, 0.125f, 0.90f, Always, (p, r) => Comet(p, r)),
            new("Star", 1.5f, 0.20f, 1.00f, Always, (p, r) => Star(p, r)),
            new("Orb", 1.2f, 0.20f, 1.00f, () => Main.hardMode, (p, r) => Orb(p, r)),
            new("Luminite Planetoid", 1f, 0.15f, 0.45f, () => NPC.downedMoonlord, (p, r) => LuminitePlanetoid(p, r)),
            // "After defeating the Vision of the Tyrant, smaller planetoids can rarely generate towards the top" (18/12):
            // [choix] the Vision of the Tyrant does not exist yet, the Boss Rush stands in for it (as for the Eschaton)
            new("Pitchblende Planetoid", 0.25f, 0.80f, 0.97f, () => DownedBossSystem.downedBossRush, (p, r) => PitchblendePlanetoid(p, r)),
        };

        // ------------------------------------------------------------------ outils

        private static void Set(int x, int y, int tile)
        {
            if (tile < 0 || !WorldGen.InWorld(x, y, 10))
                return;
            Tile t = Main.tile[x, y];
            t.HasTile = true;
            t.TileType = (ushort)tile;
            t.LiquidAmount = 0;
        }

        private static void SetWall(int x, int y, int wall)
        {
            if (wall > 0 && WorldGen.InWorld(x, y, 10))
                Main.tile[x, y].WallType = (ushort)wall;
        }

        private static void Liquid(int x, int y, int liquid)
        {
            if (!WorldGen.InWorld(x, y, 10))
                return;
            Tile t = Main.tile[x, y];
            t.HasTile = false;
            t.LiquidType = liquid;
            t.LiquidAmount = 255;
        }

        private static bool InBlob(int dx, int dy, float rx, float ry, UnifiedRandom r) =>
            dx * dx / (rx * rx) + dy * dy / (ry * ry) <= 1f + r.NextFloat(-0.1f, 0.1f);

        private static void Frame(Point p, int rx, int ry)
        {
            for (int x = p.X - rx - 2; x <= p.X + rx + 2; x++)
                for (int y = p.Y - ry - 2; y <= p.Y + ry + 2; y++)
                    if (WorldGen.InWorld(x, y, 10))
                        WorldGen.SquareTileFrame(x, y, false);
        }

        /// <summary>Veins from a list of tiles, only on solid tiles (and not on <paramref name="keep"/>).</summary>
        private static void Veins(Point p, UnifiedRandom r, int rx, int ry, int count, int[] tiles, int keep = -1)
        {
            tiles = tiles.Where(t => t >= 0).ToArray();
            if (tiles.Length == 0)
                return;
            for (int v = 0; v < count; v++)
            {
                int ore = tiles[r.Next(tiles.Length)];
                int cx = p.X + r.Next(-rx + 1, rx), cy = p.Y + r.Next(-ry + 1, ry);
                int size = r.Next(1, 3);
                for (int dx = -size; dx <= size; dx++)
                    for (int dy = -size; dy <= size; dy++)
                    {
                        int x = cx + dx, y = cy + dy;
                        if (dx * dx + dy * dy <= size * size + 1 && WorldGen.InWorld(x, y, 10) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType != keep)
                            Main.tile[x, y].TileType = (ushort)ore;
                    }
            }
        }

        private static int[] Tiles(params string[] names) => names.Select(TileOf).ToArray();

        // ------------------------------------------------------------------ structures

        /// <summary>"Clouds are small structures that generate towards the bottom": Cloud, Rain Cloud or Snow Cloud,
        /// Cloud Wall, sometimes water; Aerialite Ore after The Hive Mind / The Perforators.</summary>
        public static bool Cloud(Point p, UnifiedRandom r, int rx, int ry, bool pond)
        {
            int cloud = TileOf("Cloud"), core = TileOf(r.NextBool() ? "Rain Cloud" : "Snow Cloud"), wall = WallOf("Cloud Wall");
            for (int dx = -rx; dx <= rx; dx++)
                for (int dy = 0; dy <= ry; dy++)
                {
                    if (!InBlob(dx, dy, rx, ry, r))
                        continue;
                    bool inner = InBlob(dx, dy, rx - 2, ry - 1, r) && dy > 1;
                    Set(p.X + dx, p.Y + dy, inner ? core : cloud);
                    if (inner)
                        SetWall(p.X + dx, p.Y + dy, wall);
                }
            if (EvilBoss())
                Veins(new Point(p.X, p.Y + ry / 2), r, rx / 2, Math.Max(1, ry / 2), Math.Max(1, rx / 6), Tiles("Aerialite Ore"));
            if (pond && r.NextBool(3))
                for (int dx = -rx / 3; dx <= rx / 3; dx++)
                    for (int dy = 0; dy < 2; dy++)
                        Liquid(p.X + dx, p.Y + dy, LiquidID.Water);
            Frame(new Point(p.X, p.Y + ry / 2), rx, ry);
            return true;
        }

        private static readonly int[] Mosses = { TileID.GreenMoss, TileID.BrownMoss, TileID.RedMoss, TileID.BlueMoss, TileID.PurpleMoss,
            TileID.LavaMoss, TileID.KryptonMoss, TileID.XenonMoss, TileID.ArgonMoss, TileID.VioletMoss };
        private static readonly int[] Gems = { TileID.Amethyst, TileID.Topaz, TileID.Sapphire, TileID.Emerald, TileID.Ruby, TileID.Diamond };

        /// <summary>Life Crystal Planetoid: stone covered with a random moss, Life Crystal in a Gold or
        /// Platinum Brick alcove (and their wall), often a cluster of one gem.</summary>
        private static bool LifeCrystalPlanetoid(Point p, UnifiedRandom r)
        {
            int radius = r.Next(7, 11), moss = Mosses[r.Next(Mosses.Length)];
            bool gold = r.NextBool();
            int brick = TileOf(gold ? "Gold Brick" : "Platinum Brick"), brickWall = WallOf(gold ? "Gold Brick Wall" : "Platinum Brick Wall");
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                    if (InBlob(dx, dy, radius, radius, r))
                        Set(p.X + dx, p.Y + dy, TileID.Stone);
            // Moss on tiles exposed to air
            for (int dx = -radius - 1; dx <= radius + 1; dx++)
                for (int dy = -radius - 1; dy <= radius + 1; dy++)
                {
                    int x = p.X + dx, y = p.Y + dy;
                    if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.Stone
                        && (!Main.tile[x + 1, y].HasTile || !Main.tile[x - 1, y].HasTile || !Main.tile[x, y + 1].HasTile || !Main.tile[x, y - 1].HasTile))
                        Main.tile[x, y].TileType = (ushort)moss;
                }
            if (r.Next(100) < 85)
            {
                int gem = Gems[r.Next(Gems.Length)];
                Veins(new Point(p.X, p.Y + radius / 3), r, radius / 2, radius / 2, 3, new[] { gem }, moss);
            }
            // 4 × 4 alcove: bricks, wall behind, 2 × 2 Life Crystal in the middle
            for (int dx = -2; dx <= 1; dx++)
                for (int dy = -2; dy <= 1; dy++)
                {
                    bool inner = dx >= -1 && dx <= 0 && dy >= -1 && dy <= 0;
                    if (inner)
                        Main.tile[p.X + dx, p.Y + dy].ClearTile();
                    else
                        Set(p.X + dx, p.Y + dy, brick);
                    SetWall(p.X + dx, p.Y + dy, brickWall);
                }
            WorldGen.PlaceTile(p.X - 1, p.Y, TileID.Heart, true, true);
            if (!Main.tile[p.X - 1, p.Y].HasTile || Main.tile[p.X - 1, p.Y].TileType != TileID.Heart)
                for (int k = 0; k < 4; k++)
                {
                    Tile t = Main.tile[p.X - 1 + k % 2, p.Y - 1 + k / 2];
                    t.HasTile = true;
                    t.TileType = TileID.Heart;
                    t.TileFrameX = (short)(k % 2 * 18);
                    t.TileFrameY = (short)(k / 2 * 18);
                }
            Frame(p, radius + 1, radius + 1);
            return true;
        }

        /// <summary>Ore Planetoid "with extra ores": dirt outside, stone inside, many veins; ores depending on
        /// progression (list on the page).</summary>
        private static bool OrePlanetoid(Point p, UnifiedRandom r)
        {
            int radius = r.Next(11, 18);
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                    if (InBlob(dx, dy, radius, radius, r))
                        Set(p.X + dx, p.Y + dy, InBlob(dx, dy, radius - 4, radius - 4, r) ? TileID.Stone : TileID.Dirt);
            var ores = new List<string> { "Copper Ore", "Tin Ore", "Iron Ore", "Lead Ore", "Silver Ore", "Tungsten Ore", "Gold Ore", "Platinum Ore", "Demonite Ore", "Crimtane Ore" };
            if (NPC.downedBoss3) ores.Add("Arsenic Ore");
            if (Main.hardMode) ores.AddRange(new[] { "Cobalt Ore", "Palladium Ore" });
            if (MechCount() >= 1) ores.AddRange(new[] { "Mythril Ore", "Orichalcum Ore" });
            if (MechCount() >= 2) ores.AddRange(new[] { "Adamantite Ore", "Titanium Ore" });
            if (DownedBossSystem.downedRavager) ores.Add("Life Ore");
            if (NPC.downedAncientCultist) ores.Add("Meld Blob");
            if (DownedBossSystem.downedProvidence) ores.Add("Bloodstone");
            if (DownedBossSystem.downedYharon) ores.Add("Auric Ore");
            Veins(p, r, radius - 1, radius - 1, radius * radius / 12, Tiles(ores.ToArray()));
            Frame(p, radius, radius);
            return true;
        }

        /// <summary>Distance from the center to the edge of a 5-pointed star (radii <paramref name="outer"/> and
        /// <paramref name="inner"/>) in direction <paramref name="angle"/>.</summary>
        private static float StarRadius(float angle, float rotation, float outer, float inner)
        {
            float seg = MathHelper.TwoPi / 5f, half = seg / 2f;
            float phi = ((angle - rotation) % seg + seg) % seg;
            if (phi > half)
                phi = seg - phi;
            Vector2 p0 = new(outer, 0f), p1 = new(inner * MathF.Cos(half), inner * MathF.Sin(half)), e = p1 - p0;
            Vector2 dir = new(MathF.Cos(phi), MathF.Sin(phi));
            return (p0.X * e.Y - p0.Y * e.X) / (dir.X * e.Y - dir.Y * e.X);
        }

        /// <summary>Star: crust of one material, filled with another, stone wall; five variants depending on progression
        /// (Meteorite / Compressed Mana, Stardust / Astral Ore, Brimstone Slag / Charred Ore, Abyss Gravel / Scoria Ore and
        /// water, Astral Ore / Meld Blob).</summary>
        private static bool Star(Point p, UnifiedRandom r)
        {
            var variants = new List<(string crust, string fill, bool water)> { ("Meteorite", "Compressed Mana", false) };
            if (Main.hardMode) variants.Add(("Stardust", "Astral Ore", false));
            if (NPC.downedMechBossAny) variants.Add(("Brimstone Slag", "Charred Ore", false));
            if (NPC.downedGolemBoss) variants.Add(("Abyss Gravel", "Scoria Ore", true));
            if (NPC.downedAncientCultist) variants.Add(("Astral Ore", "Meld Blob", false));
            var (crustName, fillName, water) = variants[r.Next(variants.Count)];
            int crust = TileOf(crustName), fill = TileOf(fillName), wall = WallOf("Stone Wall");
            if (crust < 0 || fill < 0)
                return false;
            float outer = r.Next(11, 19), inner = outer * 0.45f, rot = r.NextFloat(MathHelper.TwoPi);
            int R = (int)outer + 1;
            for (int dx = -R; dx <= R; dx++)
                for (int dy = -R; dy <= R; dy++)
                {
                    float d = MathF.Sqrt(dx * dx + dy * dy), a = MathF.Atan2(dy, dx), edge = StarRadius(a, rot, outer, inner);
                    if (d > edge)
                        continue;
                    bool inside = d <= edge - 2f;
                    Set(p.X + dx, p.Y + dy, inside ? fill : crust);
                    if (inside)
                        SetWall(p.X + dx, p.Y + dy, wall);
                }
            if (water)
                for (int dx = -2; dx <= 2; dx++)
                    for (int dy = -1; dy <= 1; dy++)
                        Liquid(p.X + dx, p.Y + dy, LiquidID.Water);
            Frame(p, R, R);
            return true;
        }

        /// <summary>Meteor: Meteorite and Hellstone around a lava pocket, stone wall; Bloodstone after
        /// Providence.</summary>
        private static bool Meteor(Point p, UnifiedRandom r)
        {
            int radius = r.Next(6, 11), meteorite = TileOf("Meteorite"), hellstone = TileOf("Hellstone"), wall = WallOf("Stone Wall");
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                    if (InBlob(dx, dy, radius, radius * 0.85f, r))
                    {
                        Set(p.X + dx, p.Y + dy, meteorite);
                        if (InBlob(dx, dy, radius - 2, radius - 2, r))
                            SetWall(p.X + dx, p.Y + dy, wall);
                    }
            Veins(p, r, radius - 1, radius - 2, radius / 2 + 1, new[] { hellstone });
            if (DownedBossSystem.downedProvidence)
                Veins(p, r, radius - 1, radius - 2, 2, Tiles("Bloodstone"));
            for (int dx = -radius / 3; dx <= radius / 3; dx++)
                for (int dy = -radius / 4; dy <= radius / 4; dy++)
                    Liquid(p.X + dx, p.Y + dy, LiquidID.Lava);
            Frame(p, radius, radius);
            return true;
        }

        /// <summary>Comet: ice ball (Ice Wall) with a water core, with a tail; after Cryogen the water can be
        /// Cryonic Ore; after Calamitas Clone, Lumenyl, Depth Cells and Tenebris in the center of the water.</summary>
        private static bool Comet(Point p, UnifiedRandom r)
        {
            int radius = r.Next(5, 9), ice = TileID.IceBlock, wall = WallOf("Ice Wall");
            float tail = r.NextFloat(MathHelper.TwoPi);
            Vector2 dir = tail.ToRotationVector2();
            for (int k = 0; k < radius * 3; k++)
            {
                float w = radius * (1f - k / (radius * 3f)) * 0.8f;
                Vector2 c = p.ToVector2() + dir * (radius + k);
                for (int dx = -(int)w; dx <= (int)w; dx++)
                    for (int dy = -(int)w; dy <= (int)w; dy++)
                        if (dx * dx + dy * dy <= w * w && r.NextFloat() < 0.8f)
                            Set((int)c.X + dx, (int)c.Y + dy, ice);
            }
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                    if (InBlob(dx, dy, radius, radius, r))
                    {
                        Set(p.X + dx, p.Y + dy, ice);
                        SetWall(p.X + dx, p.Y + dy, wall);
                    }
            bool cryonic = DownedBossSystem.downedCryogen && r.NextBool();
            int core = Math.Max(1, radius / 2), cryo = TileOf("Cryonic Ore");
            for (int dx = -core; dx <= core; dx++)
                for (int dy = -core; dy <= core; dy++)
                    if (dx * dx + dy * dy <= core * core)
                    {
                        if (cryonic && cryo >= 0)
                            Set(p.X + dx, p.Y + dy, cryo);
                        else
                            Liquid(p.X + dx, p.Y + dy, LiquidID.Water);
                    }
            if (!cryonic && DownedBossSystem.downedCalamitasClone)
            {
                int[] abyss = Tiles("Lumenyl", "Depth Cells", "Tenebris");
                Set(p.X, p.Y, abyss[r.Next(abyss.Length)]);
            }
            Frame(p, radius * 4, radius * 4);
            return true;
        }

        /// <summary>Orb: small circle "entirely composed of various crafting materials" (a single random material among
        /// the unlocked ones).</summary>
        private static bool Orb(Point p, UnifiedRandom r)
        {
            var materials = new List<string> { "Astral Ore", "Essence of Babil", "Essence of Chaos", "Essence of Crystal", "Essence of Eleum",
                "Essence of Law", "Essence of Myst", "Essence of Rend", "Essence of Sunlight", "Essence of Surt", "Essence of Zot", "Stardust" };
            if (NPC.downedAncientCultist)
                materials.AddRange(new[] { "Meld Blob", "Nebula Fragment Block", "Solar Fragment Block", "Stardust Fragment Block", "Vortex Fragment Block" });
            if (DownedBossSystem.downedDoG)
                materials.AddRange(new[] { "Darksun Fragment", "Endothermic Energy", "Nightmare Fuel" });
            int tile = TileOf(materials[r.Next(materials.Count)]);
            if (tile < 0)
                return false;
            int radius = r.Next(4, 8);
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                    if (dx * dx + dy * dy <= radius * radius)
                        Set(p.X + dx, p.Y + dy, tile);
            Frame(p, radius, radius);
            return true;
        }

        /// <summary>Luminite planetoid (Godseeker Mode) with Cosmilite Slag, Meld Blobs, Exodium Cluster and lunar
        /// fragment blocks.</summary>
        private static bool LuminitePlanetoid(Point p, UnifiedRandom r)
        {
            int radius = r.Next(10, 17), luminite = TileID.LunarOre;
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                    if (InBlob(dx, dy, radius, radius, r))
                        Set(p.X + dx, p.Y + dy, luminite);
            Veins(p, r, radius - 1, radius - 1, radius * radius / 14, Tiles("Cosmilite Slag", "Meld Blob", "Exodium Cluster",
                "Nebula Fragment Block", "Solar Fragment Block", "Stardust Fragment Block", "Vortex Fragment Block"));
            Frame(p, radius, radius);
            return true;
        }

        /// <summary>"Smaller planetoids ... made up of a crust of Pitchblende filled with Primordial Ore". [choix] Radius 5 to 8,
        /// crust 2 tiles thick; Pitchblende is Calamity++ only: in Full Fandom the planetoid is Primordial Ore throughout.</summary>
        public static bool PitchblendePlanetoid(Point p, UnifiedRandom r)
        {
            int radius = r.Next(5, 9);
            int ore = ModContent.TileType<PrimordialOreTile>();
            int crust = FandomMode.IsFull ? ore : ModContent.TileType<PitchblendeTile>();
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                    if (InBlob(dx, dy, radius, radius, r))
                        Set(p.X + dx, p.Y + dy, dx * dx + dy * dy < (radius - 2) * (radius - 2) ? ore : crust);
            Frame(p, radius, radius);
            return true;
        }

        /// <summary>Aetherial Diamond: hollow diamond of Aetherium Brick (and their wall) filled with shimmer, in the center of the world.
        /// The Luminous Altar (Olistene) is placed at the top, on a small brick ledge.</summary>
        public static bool AetherialDiamond(Point p, UnifiedRandom r)
        {
            int brick = TileOf("Aetherium Brick"), wall = WallOf("Aetherium Brick Wall");
            if (brick < 0)
                brick = TileID.ShimmerBrick;
            const int R = 16;
            for (int dx = -R; dx <= R; dx++)
                for (int dy = -R; dy <= R; dy++)
                {
                    int d = Math.Abs(dx) + Math.Abs(dy);
                    if (d > R)
                        continue;
                    if (d > R - 2)
                        Set(p.X + dx, p.Y + dy, brick);
                    else
                    {
                        Main.tile[p.X + dx, p.Y + dy].ClearTile();
                        Liquid(p.X + dx, p.Y + dy, LiquidID.Shimmer);
                    }
                    SetWall(p.X + dx, p.Y + dy, wall);
                }
            // 5-brick ledge at the top and Luminous Altar (3 × 2) on it
            for (int dx = -2; dx <= 2; dx++)
                Set(p.X + dx, p.Y - R, brick);
            NPCs.Olistene.LuminousAltarTile.PlaceAt(p.X - 1, p.Y - R - 2);
            Frame(p, R, R);
            return true;
        }

        /// <summary>
        /// Caelus Bio-center Space Station: large Draedon laboratory (plating, panels, hazard chevrons, pipes,
        /// beams, pillars, Endoplate), laboratory furniture, a closed lava room and locked Security Chests
        /// that open with progression (<see cref="CaelusSecurity"/>). No Schematics or Draedon's Logs.
        /// [choix] 96 × 36 tiles on three floors linked by trapdoors; Rendplate missing (no page).
        /// </summary>
        public static bool BioCenterStation(Point p, UnifiedRandom r)
        {
            int plating = TileOf("Laboratory Plating"), panels = TileOf("Laboratory Panels"), chevron = TileOf("Hazard Chevron Panels"),
                pipes = TileOf("Laboratory Pipe Plating"), endo = TileOf("Endoplate");
            if (plating < 0 || panels < 0)
                return false;
            int wallPanel = WallOf("Laboratory Panel Wall"), wallPlating = WallOf("Laboratory Plating Wall"), wallChevron = WallOf("Hazard Chevron Wall"),
                beam = WallOf("Laboratory Plate Beam"), pillar = WallOf("Laboratory Plate Pillar");
            const int Wd = 96, Ht = 36, Floor = 12;
            int x0 = p.X - Wd / 2, y0 = p.Y - Ht / 2;
            for (int x = x0 - 1; x <= x0 + Wd; x++)
                for (int y = y0 - 1; y <= y0 + Ht; y++)
                    Main.tile[x, y].ClearEverything();
            for (int x = x0; x < x0 + Wd; x++)
                for (int y = y0; y < y0 + Ht; y++)
                {
                    int lx = x - x0, ly = y - y0;
                    bool hull = lx < 2 || lx >= Wd - 2 || ly < 2 || ly >= Ht - 2;
                    bool floor = ly % Floor == Floor - 1 && ly < Ht - 2;
                    if (hull)
                        Set(x, y, ly < 2 && pipes >= 0 ? pipes : plating);
                    else if (floor)
                        Set(x, y, (lx / 3) % 4 == 0 && chevron >= 0 ? chevron : plating);
                    else
                    {
                        int wall = lx % 12 == 0 ? beam : lx % 12 == 6 ? pillar : (ly % Floor < 3 ? wallChevron : wallPanel);
                        SetWall(x, y, wall > 0 ? wall : wallPlating);
                    }
                }
            // Endoplate on the roof, trapdoors between floors (alternating), doors at both ends of the ground floor
            if (endo >= 0)
                for (int x = x0 + 3; x < x0 + Wd - 3; x += 2)
                    Set(x, y0 - 1, endo);
            for (int level = 1; level < 3; level++)
            {
                int fy = y0 + level * Floor - 1, hx = level % 2 == 0 ? x0 + 8 : x0 + Wd - 12;
                for (int x = hx; x < hx + 4; x++)
                    Main.tile[x, fy].ClearTile();
            }
            int doorItem = Find("CalamityMod/LaboratoryDoorItem");
            for (int y = y0 + Ht - 5; y < y0 + Ht - 2; y++)
                for (int k = 0; k < 2; k++)
                {
                    Main.tile[x0 + k, y].ClearTile();
                    Main.tile[x0 + Wd - 1 - k, y].ClearTile();
                }
            if (doorItem > 0)
            {
                WorldGen.PlaceTile(x0 + 1, y0 + Ht - 3, ContentSamples.ItemsByType[doorItem].createTile, true, true);
                WorldGen.PlaceTile(x0 + Wd - 2, y0 + Ht - 3, ContentSamples.ItemsByType[doorItem].createTile, true, true);
            }
            // Closed lava room (bottom floor, in the middle) behind a plating window
            int lavaX = x0 + Wd / 2 - 6, lavaBottom = y0 + Ht - 3;
            for (int x = lavaX - 1; x <= lavaX + 12; x++)
                Set(x, lavaBottom - 4, plating);
            for (int y = lavaBottom - 4; y <= lavaBottom; y++)
            {
                Set(lavaX - 1, y, plating);
                Set(lavaX + 12, y, plating);
            }
            for (int x = lavaX; x < lavaX + 12; x++)
                for (int y = lavaBottom - 3; y <= lavaBottom; y++)
                    Liquid(x, y, LiquidID.Lava);
            // Furniture and chests on each floor
            string[] furniture = { "CalamityMod/LaboratoryConsoleItem", "CalamityMod/LaboratoryContainmentBoxItem", "CalamityMod/LaboratoryDisplayItem",
                "CalamityMod/LaboratoryElectricPanelItem", "CalamityMod/LaboratoryScreenItem", "CalamityMod/LaboratoryServerItem",
                "CalamityMod/LaboratoryTerminalItem", "CalamityMod/ReinforcedCrateItem" };
            int security = Find("CalamityMod/SecurityChest");
            int tier = 0;
            for (int level = 0; level < 3; level++)
            {
                int floorY = y0 + (level + 1) * Floor - 2;
                if (level == 2)
                    floorY = y0 + Ht - 3;
                for (int x = x0 + 5; x < x0 + Wd - 8; x += r.Next(5, 9))
                {
                    if (level == 2 && x >= lavaX - 3 && x <= lavaX + 14)
                        continue;
                    int item = Find(furniture[r.Next(furniture.Length)]);
                    if (item > 0)
                        WorldGen.PlaceTile(x, floorY, ContentSamples.ItemsByType[item].createTile, true, true, -1, ContentSamples.ItemsByType[item].placeStyle);
                }
                // Two Security Chests per floor, from least to most advanced
                foreach (int cx in new[] { x0 + 14 + level * 3, x0 + Wd - 18 - level * 3 })
                {
                    if (security <= 0 || tier >= CaelusSecurity.Tiers.Length)
                        break;
                    for (int x = cx; x < cx + 2; x++)
                        for (int y = floorY - 1; y <= floorY; y++)
                            Main.tile[x, y].ClearTile();
                    int c = WorldGen.PlaceChest(cx, floorY, (ushort)ContentSamples.ItemsByType[security].createTile, false, ContentSamples.ItemsByType[security].placeStyle);
                    if (c >= 0)
                        CaelusSecurity.Pending[new Point(Main.chest[c].x, Main.chest[c].y)] = tier;
                    tier++;
                }
            }
            for (int x = x0 - 2; x <= x0 + Wd + 2; x++)
                for (int y = y0 - 3; y <= y0 + Ht + 2; y++)
                    WorldGen.SquareTileFrame(x, y, false);
            CaelusSecurity.FillUnlocked();
            return true;
        }

        private static int Find(string fullName) => ModContent.TryFind<ModItem>(fullName, out var item) ? item.Type : -1;
    }

    /// <summary>
    /// The station's Security Chests: "many useful items in locked chests that can be opened as you progress".
    /// [choix] Six chests in six tiers (always, Hardmode, one Mechanical Boss, Moon Lord, Providence, Devourer of
    /// Gods); a still-locked chest closes as soon as it is opened, with a message; it fills up when entering
    /// Caelus once the tier is reached.
    /// </summary>
    public class CaelusSecurity : ModSystem
    {
        public static readonly Dictionary<Point, int> Pending = new();

        public static readonly (string stage, Func<bool> unlocked, (string item, int min, int max)[] loot)[] Tiers =
        {
            ("now", () => true, new[] { ("Mana Crystal", 2, 3), ("Life Crystal", 1, 2), ("Meteorite Bar", 10, 20), ("Fallen Star", 10, 20) }),
            ("Hardmode", () => Main.hardMode, new[] { ("Essence of Sunlight", 6, 12), ("Stardust", 10, 20), ("Soul of Flight", 8, 15), ("Greater Mana Potion", 5, 10) }),
            ("a Mechanical Boss", () => NPC.downedMechBossAny, new[] { ("Essence of Eleum", 6, 12), ("Essence of Chaos", 6, 12), ("Hallowed Bar", 8, 15), ("Super Mana Potion", 5, 10) }),
            ("the Moon Lord", () => NPC.downedMoonlord, new[] { ("Meld Blob", 10, 20), ("Exodium Cluster", 10, 20), ("Luminite Bar", 6, 12) }),
            ("Providence, the Profaned Goddess", () => DownedBossSystem.downedProvidence, new[] { ("Bloodstone", 10, 20), ("Unholy Essence", 10, 20), ("Divine Geode", 6, 12) }),
            ("the Devourer of Gods", () => DownedBossSystem.downedDoG, new[] { ("Darksun Fragment", 8, 15), ("Endothermic Energy", 8, 15), ("Nightmare Fuel", 8, 15), ("Ascendant Spirit Essence", 2, 4) }),
        };

        public override void ClearWorld() => Pending.Clear();

        public override void SaveWorldData(TagCompound tag)
        {
            if (Pending.Count > 0)
                tag["caelusSecurity"] = Pending.Select(kv => new[] { kv.Key.X, kv.Key.Y, kv.Value }).SelectMany(a => a).ToArray();
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Pending.Clear();
            if (!tag.ContainsKey("caelusSecurity"))
                return;
            int[] a = tag.GetIntArray("caelusSecurity");
            for (int i = 0; i + 2 < a.Length; i += 3)
                Pending[new Point(a[i], a[i + 1])] = a[i + 2];
        }

        public override void NetSend(BinaryWriter w)
        {
            w.Write(Pending.Count);
            foreach (var (p, t) in Pending)
            {
                w.Write(p.X);
                w.Write(p.Y);
                w.Write(t);
            }
        }

        public override void NetReceive(BinaryReader r)
        {
            Pending.Clear();
            int n = r.ReadInt32();
            for (int i = 0; i < n; i++)
                Pending[new Point(r.ReadInt32(), r.ReadInt32())] = r.ReadInt32();
        }

        /// <summary>Fills the chests whose tier is reached and removes them from the list.</summary>
        public static void FillUnlocked()
        {
            var rand = Main.rand ?? new UnifiedRandom();
            foreach (var (pos, tier) in Pending.ToList())
            {
                if (!Tiers[tier].unlocked())
                    continue;
                int c = Chest.FindChest(pos.X, pos.Y);
                if (c >= 0)
                {
                    int slot = 0;
                    foreach (var (name, min, max) in Tiers[tier].loot)
                    {
                        int type = WikiRecipes.ResolveItem(name);
                        if (type <= 0 || slot >= Chest.maxItems)
                            continue;
                        Main.chest[c].item[slot].SetDefaults(type);
                        Main.chest[c].item[slot++].stack = rand.Next(min, max + 1);
                    }
                }
                Pending.Remove(pos);
            }
        }

        /// <summary>Tier of a still-locked chest (-1 if it isn't locked).</summary>
        public static int LockedTier(int chest)
        {
            if (chest < 0 || Main.chest[chest] == null)
                return -1;
            return Pending.TryGetValue(new Point(Main.chest[chest].x, Main.chest[chest].y), out int tier) ? tier : -1;
        }
    }
}
