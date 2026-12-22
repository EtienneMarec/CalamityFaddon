using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Events;
using CalamityMod;
using CalamityMod.Items.DraedonMisc;
using CalamityMod.Items.Materials;
using CalamityMod.Schematics;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Biomes
{
    /// <summary>
    /// Wiki: Stained Mountains.txt — Epilogue biome that spawns after the Hydrabots Invasion in Revengeance Mode: very high peaks of
    /// Titanic Shale, Titanic Snow and Thorium Ore, with an Arsenal Lab inside. During the day, snow blocks both ways to the lab; it
    /// disappears at night, but wings don't work at night.
    /// Choices: `docs/decisions.md`, "Stained Mountains".
    /// </summary>
    public class StainedMountainsBiome : ModBiome
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

        public override string BestiaryIcon => "CalamityFandom/Content/Biomes/FrozenHellBiome_Icon";

        public override bool IsBiomeActive(Player player) => StainedMountainsSystem.Contains(player.Center.ToTileCoordinates());
    }

    /// <summary>Wiki: Invincible Titanic Snow.txt — "completely indestructible", no item; only there during the day.</summary>
    public class InvincibleTitanicSnow : ModTile
    {
        public override string Texture => "CalamityFandom/Assets/WikiTiles/TitanicSnow";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            TileID.Sets.DrawsWalls[Type] = false;
            MinPick = int.MaxValue;
            DustType = DustID.Snow;
            AddMapEntry(new Color(204, 221, 238));
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;
        public override bool CanReplace(int i, int j, int tileTypeBeingPlaced) => false;
        public override bool Slope(int i, int j) => false;
    }

    public class StainedMountainsSystem : ModSystem
    {
        /// <summary>Width of the range, in tiles, and half of it.</summary>
        private const int Width = 300, Half = Width / 2;
        /// <summary>Calamity's ice laboratory: 77 × 92 tiles; its doors open on rows 60 to 63 of its left and right sides.</summary>
        private const string Lab = "Ice Laboratory";
        private const int LabWidth = 77, LabHeight = 92, DoorFloor = 64;
        /// <summary>Rows of a tunnel, and columns of its snow plug.</summary>
        private const int TunnelHeight = 4, PlugLength = 8;

        /// <summary>Center, height and half width of each peak, from the center of the range.</summary>
        private static readonly (int x, int height, int half)[] Peaks = { (0, 150, 92), (-92, 88, 56), (94, 104, 54), (-50, 96, 40), (52, 84, 40) };

        public static bool Generated;
        public static Rectangle Area;
        /// <summary>Tiles of the two snow plugs: X, floor row of the tunnel at this X.</summary>
        private static readonly List<Point> plugs = new();
        private static bool noRoomTold;

        private static int plugTimer;

        public static bool Contains(Point tile) => Generated && Area.Contains(tile);

        private static int TileOf(string name) => Common.World.WikiOres.TileOf(name);

        public override void ClearWorld()
        {
            Generated = noRoomTold = false;
            Area = Rectangle.Empty;
            plugs.Clear();
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (!Generated)
                return;
            tag["stainedMountains"] = new[] { Area.X, Area.Y, Area.Width, Area.Height };
            tag["stainedMountainsPlugs"] = plugs.SelectMany(p => new[] { p.X, p.Y }).ToArray();
        }

        public override void LoadWorldData(TagCompound tag)
        {
            if (tag.GetIntArray("stainedMountains") is not { Length: 4 } a)
                return;
            Generated = true;
            Area = new Rectangle(a[0], a[1], a[2], a[3]);
            int[] saved = tag.GetIntArray("stainedMountainsPlugs");
            for (int k = 0; k + 1 < saved.Length; k += 2)
                plugs.Add(new Point(saved[k], saved[k + 1]));
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Generated);
            if (!Generated)
                return;
            writer.Write(Area.X);
            writer.Write(Area.Y);
            writer.Write(Area.Width);
            writer.Write(Area.Height);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Generated = reader.ReadBoolean();
            if (Generated)
                Area = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
        }

        // Cold land: snow background, music and weather
        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            foreach (string name in new[] { "TitanicSnow", "TitanicShale" })
                if (TileOf(name) is var type and > 0)
                    Main.SceneMetrics.SnowTileCount += tileCounts[type];
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || SubworldSystem.AnyActive())
                return;
            if (Generated)
            {
                if (++plugTimer % 12 == 0)
                    UpdatePlugs(Main.dayTime);
                return;
            }
            // Once a second is enough; without room, it tries again at each dawn
            if (Main.GameUpdateCount % 60 != 0 || !HydrabotsInvasion.Completed || !CalamityWorld.revenge || noRoomTold && !(Main.dayTime && Main.time < 60))
                return;
            bool done = Generate();
            if (!done && noRoomTold)
                return;
            noRoomTold = !done;
            string key = "Mods.CalamityFandom.StainedMountains." + (done ? "Risen" : "NoRoom");
            if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), new Color(204, 221, 238));
                if (!done)
                    return;
                Netplay.ResetSections();
                NetMessage.SendData(MessageID.WorldData);
            }
            else
                Main.NewText(Language.GetTextValue(key), new Color(204, 221, 238));
        }

        public override void SetStaticDefaults()
        {
            Language.GetOrRegister("Mods.CalamityFandom.StainedMountains.Risen", () => "The ground splits open, and mountains stained with thorium rise!");
            Language.GetOrRegister("Mods.CalamityFandom.StainedMountains.NoRoom", () => "The ground trembles, but the mountains find no wild land to rise from.");
        }

        /// <summary>One column of each plug at a time: the snow piles up at dawn and melts at dusk.</summary>
        private static void UpdatePlugs(bool day)
        {
            int snow = ModContent.TileType<InvincibleTitanicSnow>();
            foreach (IGrouping<bool, Point> side in plugs.GroupBy(p => p.X < Area.Center.X))
                foreach (Point p in side)
                {
                    bool changed = false;
                    // Never on a player
                    if (day && Main.player.Any(q => q.active && q.Hitbox.Intersects(new Rectangle(p.X * 16, (p.Y - TunnelHeight) * 16, 16, TunnelHeight * 16))))
                        continue;
                    for (int y = p.Y - TunnelHeight; y < p.Y; y++)
                    {
                        Tile tile = Main.tile[p.X, y];
                        if (day == tile.HasTile || !day && tile.TileType != snow)
                            continue;
                        tile.HasTile = day;
                        tile.TileType = day ? (ushort)snow : (ushort)0;
                        tile.Slope = SlopeType.Solid;
                        tile.IsHalfBlock = false;
                        WorldGen.SquareTileFrame(p.X, y);
                        changed = true;
                        if (Main.netMode != NetmodeID.Server)
                            Dust.NewDust(new Vector2(p.X, y) * 16f, 16, 16, DustID.Snow);
                    }
                    if (!changed)
                        continue;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendTileSquare(-1, p.X, p.Y - TunnelHeight, 1, TunnelHeight);
                    break;
                }
        }

        #region Generation

        /// <summary>Ground of a natural surface: the mountains replace these blocks, and nothing else.</summary>
        private static bool Natural(Tile tile)
        {
            int type = tile.TileType;
            if (type >= TileID.Count)
                return !Main.tileFrameImportant[type] && !Main.tileContainer[type] && !TileID.Sets.Platforms[type] && (TileID.Sets.Conversion.Grass[type] || TileID.Sets.Conversion.Stone[type]
                    || TileID.Sets.Conversion.Sand[type] || TileID.Sets.Conversion.Ice[type] || TileID.Sets.Conversion.Snow[type] || TileID.Sets.Conversion.Sandstone[type]
                    || TileID.Sets.Conversion.HardenedSand[type] || TileID.Sets.Conversion.Dirt[type] || TileID.Sets.Ore[type]);
            return TileID.Sets.Conversion.Grass[type] || TileID.Sets.Conversion.Stone[type] || TileID.Sets.Conversion.Sand[type] || TileID.Sets.Conversion.Ice[type]
                || TileID.Sets.Conversion.Snow[type] || TileID.Sets.Conversion.Sandstone[type] || TileID.Sets.Conversion.HardenedSand[type] || TileID.Sets.Ore[type]
                || TileID.Sets.IsATreeTrunk[type] || Main.tileCut[type]
                || type is TileID.Dirt or TileID.Mud or TileID.ClayBlock or TileID.Silt or TileID.Slush or TileID.Cactus or TileID.JungleGrass or TileID.MushroomGrass
                    or TileID.SmallPiles or TileID.LargePiles or TileID.LargePiles2 or TileID.Saplings or TileID.BreakableIce or TileID.Sunflower or TileID.CorruptThorns
                    or TileID.CrimsonThorns or TileID.JungleThorns or TileID.DyePlants or TileID.VanityTreeSakura or TileID.VanityTreeYellowWillow or TileID.FallenLog or TileID.Stalactite
                    or TileID.LivingWood or TileID.LeafBlock or TileID.LivingMahogany or TileID.LivingMahoganyLeaves or TileID.Hive or TileID.PalmTree or TileID.OasisPlants
                    or TileID.PlantDetritus or TileID.Bamboo or TileID.WaterDrip or TileID.LavaDrip or TileID.HoneyDrip or TileID.SandDrip or TileID.Cloud or TileID.RainCloud
                    or TileID.SnowCloud || Main.tileMoss[type] || type is >= TileID.Sapphire and <= TileID.Diamond;
        }

        private static int Surface(int x)
        {
            // Under the floating islands
            for (int y = (int)(Main.worldSurface * 0.48); y < Main.maxTilesY - 200; y++)
                if (WorldGen.SolidTile(x, y) && Main.tile[x, y].TileType is not (TileID.Cloud or TileID.RainCloud or TileID.SnowCloud or TileID.LeafBlock
                    or TileID.LivingWood or TileID.LivingMahogany or TileID.LivingMahoganyLeaves))
                    return y;
            return Main.maxTilesY - 200;
        }

        /// <summary>
        /// [choix] The emptiest strip of the surface: away from the beaches, the spawn point, the dungeon and the players, without any
        /// built block (house, floating island, chest) from the sky to the bottom of the lab. Jungle and evil land only if there is nothing else.
        /// </summary>
        private static int FindPlace()
        {
            int first = 400, last = Main.maxTilesX - 400;
            var built = new int[Main.maxTilesX + 1];
            var poor = new int[Main.maxTilesX + 1];
            for (int x = first; x < last; x++)
            {
                int surface = Surface(x), blocks = 0;
                for (int y = 45; y < surface + 45; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile && !Natural(tile))
                        blocks++;
                }
                if (Math.Abs(x - Main.spawnTileX) < 150 || Math.Abs(x - Main.dungeonX) < 110 || surface < 165 || surface > Main.worldSurface + 20
                    || Main.player.Any(p => p.active && Math.Abs(p.Center.X / 16f - x) < 100))
                    blocks += 10000;
                int ground = Main.tile[x, surface].TileType;
                bool rich = ground is TileID.JungleGrass or TileID.Mud or TileID.CorruptGrass or TileID.CrimsonGrass or TileID.Ebonstone or TileID.Crimstone || ground >= TileID.Count;
                built[x + 1] = built[x] + blocks;
                poor[x + 1] = poor[x] + (rich ? 1 : 0);
            }
            int best = -1, bestScore = int.MaxValue;
            for (int x = first; x + Width < last; x += 3)
            {
                int blocks = built[x + Width] - built[x];
                // A few blocks (a lone chest, a campfire, a torch) don't matter: they stay where they are
                if (blocks > 40)
                    continue;
                int slope = Math.Abs(Surface(x) - Surface(x + Width));
                int score = blocks * 10 + (poor[x + Width] - poor[x]) * 2 + slope;
                if (score < bestScore)
                    (best, bestScore) = (x, score);
            }
            return best;
        }

        private static void Set(int x, int y, int type)
        {
            if (!WorldGen.InWorld(x, y, 20))
                return;
            Tile tile = Main.tile[x, y];
            if (tile.HasTile && !Natural(tile) && tile.TileType < TileID.Count)
                return;
            tile.ClearTile();
            tile.LiquidAmount = 0;
            tile.HasTile = true;
            tile.TileType = (ushort)type;
        }

        /// <summary>Raises the mountains; false if there is no wild place for them.</summary>
        public static bool Generate()
        {
            int x0 = FindPlace();
            if (x0 < 0)
                return false;
            bool wasGenerating = WorldGen.gen;
            WorldGen.gen = true; // no falling snow, dust or sound while the tiles change
            try
            {
                Build(x0, WorldGen.genRand);
            }
            finally
            {
                WorldGen.gen = wasGenerating;
            }
            return true;
        }

        private static void Build(int x0, Terraria.Utilities.UnifiedRandom rand)
        {
            int shale = TileOf("TitanicShale"), snow = TileOf("TitanicSnow"), thorium = TileOf("ThoriumOre"), darksand = TileOf("Darksand");
            int left = Surface(x0), right = Surface(x0 + Width - 1), center = x0 + Half;
            double phase = rand.NextDouble() * 10;
            var tops = new int[Width];
            int ground = (left + right) / 2;
            // The highest peak stays under the top of the world
            float scale = Math.Min(1f, (ground - 60) / 150f);

            for (int dx = 0; dx < Width; dx++)
            {
                int x = x0 + dx, natural = Surface(x);
                float line = MathHelper.Lerp(left, right, dx / (Width - 1f)), height = 0f;
                foreach (var (px, peak, half) in Peaks)
                    height = Math.Max(height, peak * scale * (1f - Math.Abs(dx - Half - px) / (float)half));
                // Broken edges, softer at the foot
                if (height > 4f)
                    height += (float)(3.5 * Math.Sin(dx * 0.35 + phase) + 2.5 * Math.Sin(dx * 0.83 + phase * 3)) * Math.Min(1f, height / 40f) + rand.Next(-1, 2);
                // The lab stays covered
                if (Math.Abs(dx - Half) <= LabWidth / 2 + 4)
                    height = Math.Max(height, DoorFloor + 8);
                int top = Math.Min(natural, (int)(line - Math.Max(0f, height)));
                tops[dx] = top;
                int cap = height < 12f ? 0 : (int)MathHelper.Lerp(3f, 11f, Math.Min(1f, height / 130f)) + rand.Next(-1, 2);
                for (int y = top; y < Math.Max(natural, line) + 12; y++)
                    Set(x, y, y < top + cap ? snow : height < 4f && darksand > 0 && y < top + 4 ? darksand : shale);
            }

            // Thorium veins in the shale
            for (int veins = 46; veins > 0; veins--)
            {
                int dx = rand.Next(8, Width - 8), depth = ground + 10 - tops[dx];
                if (depth < 14)
                    continue;
                int cx = x0 + dx, cy = tops[dx] + rand.Next(8, depth), radius = rand.Next(2, 5);
                for (int x = cx - radius; x <= cx + radius; x++)
                    for (int y = cy - radius; y <= cy + radius; y++)
                        if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == shale && Vector2.Distance(new(x, y), new(cx, cy)) < radius + rand.NextFloat(-0.9f, 0.3f))
                            Main.tile[x, y].TileType = (ushort)thorium;
            }

            // The lab: its doors at the level of the ground
            Point corner = new(center - LabWidth / 2, ground - DoorFloor);
            bool first = false;
            SchematicManager.PlaceSchematic(Lab, corner, SchematicAnchor.TopLeft, ref first, new Action<Chest, int, bool>(FillChest));
            // The ice around the lab becomes the rock of the mountains
            for (int x = corner.X; x < corner.X + LabWidth; x++)
                for (int y = corner.Y; y < corner.Y + LabHeight; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile && tile.TileType is TileID.SnowBlock or TileID.IceBlock)
                        tile.TileType = (ushort)(tile.TileType == TileID.SnowBlock ? snow : shale);
                }

            // Walls behind the rock and the lab (it was drawn for the underground: its cave has none), never seen from outside
            for (int dx = 2; dx < Width - 2; dx++)
            {
                int top = Math.Max(tops[dx], Math.Max(Math.Max(tops[dx - 1], tops[dx + 1]), Math.Max(tops[dx - 2], tops[dx + 2])));
                for (int y = top + 1; y < corner.Y + LabHeight; y++)
                    if (Main.tile[x0 + dx, y].WallType == 0)
                        Main.tile[x0 + dx, y].WallType = WallID.SnowWallUnsafe;
            }

            plugs.Clear();
            Tunnel(corner.X + 3, ground, -1, x0, tops);
            Tunnel(corner.X + LabWidth - 4, ground, 1, x0, tops);

            Area = new Rectangle(x0, 40, Width, corner.Y + LabHeight - 40);
            Generated = true;
            plugTimer = 0;
            WorldGen.RangeFrame(x0 - 2, 42, x0 + Width + 2, corner.Y + LabHeight + 14);
        }

        /// <summary>From a door of the lab to the open air. The floor follows the line of the ground, one tile per column at most.</summary>
        private static void Tunnel(int start, int floor, int side, int x0, int[] tops)
        {
            var path = new List<Point>();
            for (int x = start; x > x0 && x < x0 + Width - 1; x += side)
            {
                int top = tops[x - x0];
                if (top >= floor)
                    break;
                path.Add(new Point(x, floor));
                for (int y = floor - TunnelHeight; y < floor; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile && !Main.tileContainer[tile.TileType])
                        tile.ClearTile();
                    tile.LiquidAmount = 0;
                }
                if (!Main.tile[x, floor].HasTile)
                    Set(x, floor, TileOf("TitanicShale"));
                // Up toward a higher ground outside, down toward a lower one
                int outside = tops[side < 0 ? 0 : Width - 1];
                int columns = Math.Max(1, side < 0 ? x - x0 : x0 + Width - 1 - x);
                if (Math.Abs(outside - floor) >= columns / 3 && Math.Abs(x - start) > 6)
                    floor += Math.Sign(outside - floor);
            }
            // The plug: the last columns that are still under the mountain
            plugs.AddRange(path.Where(p => tops[p.X - x0] <= p.Y - TunnelHeight - 1).TakeLast(PlugLength));
        }

        /// <summary>[choix] The page gives no treasure: the ore of the mountains and what the other labs hold.</summary>
        private static void FillChest(Chest chest, int type, bool placed)
        {
            var contents = new List<(int type, int stack)>
            {
                (ModContent.Find<ModItem>("CalamityFandom", "ThoriumOre").Type, WorldGen.genRand.Next(12, 21)),
                (ModContent.ItemType<DubiousPlating>(), WorldGen.genRand.Next(20, 41)),
                (ModContent.ItemType<MysteriousCircuitry>(), WorldGen.genRand.Next(20, 41)),
                (ModContent.ItemType<DraedonPowerCell>(), WorldGen.genRand.Next(200, 401)),
                (ItemID.SuperHealingPotion, WorldGen.genRand.Next(5, 11)),
                (ItemID.PlatinumCoin, WorldGen.genRand.Next(1, 4)),
            };
            for (int slot = 0; slot < contents.Count; slot++)
            {
                chest.item[slot].SetDefaults(contents[slot].type);
                chest.item[slot].stack = contents[slot].stack;
            }
        }

        #endregion

        public override void Load() => Common.Debug.SelfTest.ExtraChecks.Add(test =>
        {
            foreach (string name in new[] { "TitanicShale", "TitanicSnow", "ThoriumOre", "Darksand" })
                test.Expect(TileOf(name) > 0, $"Stained Mountains: the block {name} exists");
            Vector2? size = SchematicManager.GetSchematicArea(Lab);
            test.Expect(size == new Vector2(LabWidth, LabHeight), $"Stained Mountains: the lab is {LabWidth} × {LabHeight} ({size})");
        });
    }

    public class StainedMountainsPlayer : ModPlayer
    {
        // "Wings also dont work during Nighttime"
        public override void PostUpdateEquips()
        {
            if (Main.dayTime || !StainedMountainsSystem.Contains(Player.Center.ToTileCoordinates()))
                return;
            Player.wingTimeMax = 0;
            Player.wingTime = 0;
        }
    }

    /// <summary>[technique] Test: /wikimountains raises the Stained Mountains if they don't exist, and takes you to their left entrance.</summary>
    public class StainedMountainsCommand : ModCommand
    {
        public override CommandType Type => CommandType.World;
        public override string Command => "wikimountains";
        public override string Usage => "/wikimountains";
        public override string Description => "Raises the Stained Mountains if needed and teleports you above their top (testing).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (!StainedMountainsSystem.Generated)
            {
                if (!StainedMountainsSystem.Generate())
                {
                    caller.Reply("No wild place of 300 blocks on the surface.");
                    return;
                }
                if (Main.netMode == NetmodeID.Server)
                {
                    Netplay.ResetSections();
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            Rectangle area = StainedMountainsSystem.Area;
            caller.Player.Teleport(new Vector2(area.X * 16f + 16f, (area.Y + 10) * 16f), TeleportationStyleID.RodOfDiscord);
            if (Main.netMode == NetmodeID.Server)
                RemoteClient.CheckSection(caller.Player.whoAmI, caller.Player.position);
            caller.Reply($"Stained Mountains: columns {area.X} to {area.Right}");
        }
    }
}
