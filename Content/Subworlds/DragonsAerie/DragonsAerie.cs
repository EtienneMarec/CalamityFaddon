using System;
using System.Collections.Generic;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;
using Terraria.WorldBuilding;

namespace CalamityFandom.Content.Subworlds.DragonsAerie
{
    /// <summary>
    /// Dragon's Aerie ("Calamity: Community Remix" addon on the Fandom): dimension where Godseeker, Yharim fights. It is entered
    /// through "the gateway, which opens up after defeating Yharon". Floating islands of calm forests with yellow flora, with
    /// the ruins of those who lived there: you arrive in a cave on a separate island, linked to the main island by a large
    /// ruined bridge; the 1st large island (forest, Auric Ore, Auric Dirt) is explored to prepare for the fights; the 2nd has
    /// small ruins; the 3rd is a set of giant ruins used as an arena, where you have Creative Shock. Almost empty:
    /// Auric Slime and a few critters.
    /// [choix] 2000 × 800 tiles, saved; islands placed at the same height; the page's 1st and 2nd islands are the same
    /// large island (forest to the west, ruins to the east); the ruined bridge has gaps of one or two tiles; between the main
    /// island and the arena, floating gold stones; the "Grave of Light" (Yharim's page) is a gold cross at the end
    /// of the arena; Terraria grass on the Auric Dirt, trees, sunflowers. World portal: 4 × 6 tiles, placed in the middle
    /// of the surface Jungle when Yharon is defeated (also on an old world), placeholder sprite
    /// (tools/gen_aerie_assets.py); the Aerie's is in the arrival cave; each sends you to the other.
    /// TODO: Godseeker, Yharim (and the island closed during his fight), the music "Where it started", what the ruins
    /// teach about dragons.
    /// Wiki: Dragon_s Aerie.txt
    /// </summary>
    public class DragonsAerie : Subworld
    {
        public const int W = 2000, H = 800;
        /// <summary>Ground height of the islands.</summary>
        public const int Ground = 420;
        // Islands: arrival, main island (forest then ruins), arena
        public const int StartLeft = 120, StartRight = 380, MainLeft = 560, MainRight = 1240, ArenaLeft = 1310, ArenaRight = 1880;
        public const int CaveX = 240, CaveY = Ground + 16;

        public override int Width => W;
        public override int Height => H;
        public override bool ShouldSave => true;
        public override bool NormalUpdates => true;

        /// <summary>Also for the worlds saved with lower layers.</summary>
        public override void OnLoad() => OpenSky.SetLayers(Main.maxTilesY);

        public override List<GenPass> Tasks => new() { new PassLegacy("Dragon's Aerie", (progress, _) => Generate(progress)) };

        public static bool Active => SubworldSystem.IsActive<DragonsAerie>();

        public override void CopyMainWorldData() => SubworldProgress.Copy();
        public override void ReadCopiedMainWorldData() => SubworldProgress.Read();
        public override void CopySubworldData() => SubworldProgress.CopyBack();
        public override void ReadCopiedSubworldData() => SubworldProgress.ReadBack();

        public static bool OnArena(Vector2 pos) => pos.X >= ArenaLeft * 16 && pos.X <= ArenaRight * 16 && pos.Y < (Ground + 80) * 16;

        public static void Generate(GenerationProgress progress)
        {
            progress.Message = "Raising the Dragon's Aerie";
            OpenSky.SetLayers(H);
            for (int x = 0; x < W; x++)
                for (int y = 0; y < H; y++)
                    Main.tile[x, y].ClearEverything();
            var rand = WorldGen.genRand;
            int dirt = Caelus.CaelusGen.TileOf("Auric Dirt"), ore = Caelus.CaelusGen.TileOf("Auric Ore");
            if (dirt < 0)
                dirt = TileID.Dirt;

            Island(StartLeft, StartRight, 45, dirt, rand);
            Island(MainLeft, MainRight, 80, dirt, rand);
            Island(ArenaLeft, ArenaRight, 60, dirt, rand);

            // Auric Ore in the main island
            if (ore >= 0)
                for (int i = 0; i < 45; i++)
                {
                    int x = rand.Next(MainLeft + 20, MainRight - 20), y = rand.Next(Ground + 8, Ground + 55);
                    if (Main.tile[x, y].HasTile)
                        WorldGen.TileRunner(x, y, rand.Next(3, 6), rand.Next(4, 9), ore, false, 0, 0, false, true);
                }

            Cave();
            Bridge(StartRight - 2, MainLeft + 2, rand);
            SteppingStones(MainRight + 6, ArenaLeft - 6, rand);
            Forest(MainLeft + 10, MainLeft + (MainRight - MainLeft) * 3 / 5, rand);
            for (int i = 0; i < 4; i++)
                SmallRuin(MainLeft + (MainRight - MainLeft) * 3 / 5 + 20 + i * 60, rand);
            Arena(rand);

            for (int x = 0; x < W; x++)
                for (int y = 0; y < H; y++)
                    if (Main.tile[x, y].HasTile)
                        WorldGen.SquareTileFrame(x, y, false);
            // Return portal in the cave, arrival next to it
            AerieGatewayTile.PlaceAt(CaveX - 14, CaveY + 5);
            Main.spawnTileX = CaveX + 2;
            Main.spawnTileY = CaveY + 11;
        }

        /// <summary>Floating island: nearly flat top (ground), pointed underside; grass on the surface.</summary>
        private static void Island(int left, int right, int depth, int dirt, Terraria.Utilities.UnifiedRandom rand)
        {
            float mid = (left + right) / 2f, half = (right - left) / 2f;
            float phase = rand.NextFloat(MathHelper.TwoPi);
            for (int x = left; x <= right; x++)
            {
                float u = (x - mid) / half;
                int top = Ground + (int)Math.Round(Math.Sin(x * 0.03f + phase) * 2f + (Math.Abs(u) > 0.85f ? (Math.Abs(u) - 0.85f) * 40f : 0f));
                int bottom = Ground + (int)(depth * Math.Sqrt(Math.Max(0, 1 - u * u)) * (0.85f + 0.15f * (float)Math.Sin(x * 0.11f + phase)));
                for (int y = top; y <= bottom; y++)
                {
                    Tile t = Main.tile[x, y];
                    t.HasTile = true;
                    t.TileType = (ushort)(y == top ? TileID.Grass : dirt);
                    if (y > top + 2 && y < bottom - 1)
                        t.WallType = WallID.DirtUnsafe;
                }
            }
        }

        /// <summary>Arrival cave in the separate island, open toward the bridge (east).</summary>
        private static void Cave()
        {
            for (int x = CaveX - 30; x <= StartRight + 2; x++)
                for (int y = CaveY - 8; y <= CaveY + 12; y++)
                {
                    float dx = (x - CaveX) / 30f, dy = (y - (CaveY + 4)) / 8f;
                    bool room = dx * dx + dy * dy < 1f && x <= CaveX + 30;
                    bool tunnel = x > CaveX && y >= CaveY + 6 && y <= CaveY + 10;
                    if (!room && !tunnel)
                        continue;
                    Tile t = Main.tile[x, y];
                    t.HasTile = false;
                    t.WallType = WallID.DirtUnsafe;
                }
            // Flat cave floor
            for (int x = CaveX - 26; x <= StartRight; x++)
            {
                Tile t = Main.tile[x, CaveY + 11];
                t.HasTile = true;
                t.TileType = TileID.GoldBrick;
            }
        }

        /// <summary>Large ruined bridge (wooden platforms, gaps of one or two tiles, slightly sagging), from the cave floor
        /// to the main island's ground.</summary>
        private static void Bridge(int from, int to, Terraria.Utilities.UnifiedRandom rand)
        {
            int len = to - from, startY = CaveY + 11, endY = Math.Max(Ground - 10, SurfaceY(to + 1));
            for (int x = from; x <= to; x++)
            {
                float u = (x - from) / (float)len;
                int y = (int)Math.Round(MathHelper.Lerp(startY, endY, u) + Math.Sin(u * Math.PI) * 6);
                if (x > from + 4 && x < to - 4 && rand.NextBool(9))
                {
                    x += rand.Next(0, 2);
                    continue;
                }
                WorldGen.PlaceTile(x, y, TileID.Platforms, true, true, style: 0);
                if ((x - from) % 20 == 0)
                    for (int dy = 1; dy <= 3; dy++)
                        WorldGen.PlaceTile(x, y + dy, TileID.Rope, true, true);
            }
        }

        /// <summary>Floating gold stones between the main island and the arena.</summary>
        private static void SteppingStones(int from, int to, Terraria.Utilities.UnifiedRandom rand)
        {
            for (int x = from; x < to; x += rand.Next(9, 13))
            {
                int y = Ground - rand.Next(2, 8);
                for (int dx = 0; dx < 4; dx++)
                {
                    Tile t = Main.tile[x + dx, y];
                    t.HasTile = true;
                    t.TileType = TileID.GoldBrick;
                }
            }
        }

        /// <summary>Calm forest with yellow flora: trees, sunflowers, grass.</summary>
        private static void Forest(int from, int to, Terraria.Utilities.UnifiedRandom rand)
        {
            for (int x = from; x < to; x += rand.Next(6, 12))
            {
                int y = SurfaceY(x);
                if (y < 0 || Main.tile[x, y].TileType != TileID.Grass)
                    continue;
                WorldGen.PlaceTile(x, y - 1, TileID.Saplings, true, true);
                if (!WorldGen.GrowTree(x, y - 1) && Main.tile[x, y - 1].TileType == TileID.Saplings)
                {
                    Tile sapling = Main.tile[x, y - 1];
                    sapling.HasTile = false;
                }
            }
            for (int x = from; x < to; x++)
            {
                int y = SurfaceY(x);
                if (y < 0 || Main.tile[x, y].TileType != TileID.Grass || Main.tile[x, y - 1].HasTile)
                    continue;
                if (rand.NextBool(14))
                    WorldGen.PlaceTile(x, y - 1, TileID.Sunflower, true, true);
                else if (rand.NextBool(3))
                    WorldGen.PlaceTile(x, y - 1, TileID.Plants, true, true, style: rand.Next(6, 11));
            }
        }

        /// <summary>Small ruin: slab and broken gold pillars, back wall with holes.</summary>
        private static void SmallRuin(int x0, Terraria.Utilities.UnifiedRandom rand)
        {
            int y = SurfaceY(x0 + 6);
            if (y < 0)
                return;
            int width = rand.Next(12, 18);
            for (int dx = 0; dx < width; dx++)
            {
                Tile floor = Main.tile[x0 + dx, y];
                floor.HasTile = true;
                floor.TileType = TileID.GoldBrick;
                for (int dy = 1; dy < 8; dy++)
                    if (rand.NextBool(3) || dy < 3)
                    {
                        Tile back = Main.tile[x0 + dx, y - dy];
                        back.WallType = WallID.GoldBrick;
                    }
            }
            foreach (int px in new[] { x0, x0 + width - 1 })
            {
                int height = rand.Next(3, 10);
                for (int dy = 1; dy <= height; dy++)
                {
                    Tile t = Main.tile[px, y - dy];
                    t.HasTile = true;
                    t.TileType = TileID.GoldBrick;
                }
            }
        }

        /// <summary>Arena: flat gold floor, giant pillars, the Grave of Light at the end.</summary>
        private static void Arena(Terraria.Utilities.UnifiedRandom rand)
        {
            int left = ArenaLeft + 15, right = ArenaRight - 15;
            for (int x = left; x <= right; x++)
            {
                for (int y = Ground - 30; y < Ground; y++)
                {
                    Tile air = Main.tile[x, y];
                    air.HasTile = false;
                }
                for (int y = Ground; y <= Ground + 2; y++)
                {
                    Tile t = Main.tile[x, y];
                    t.HasTile = true;
                    t.TileType = TileID.GoldBrick;
                }
            }
            for (int x = left; x <= right; x += 45)
            {
                bool edge = x == left || x + 45 > right;
                int height = edge ? 40 : rand.Next(18, 30);
                for (int dy = 1; dy <= height; dy++)
                    for (int dx = 0; dx < 4; dx++)
                    {
                        if (dy > height - 3 && rand.NextBool(3))
                            continue;
                        Tile t = Main.tile[x + dx, Ground - dy];
                        t.HasTile = true;
                        t.TileType = TileID.GoldBrick;
                    }
            }
            // Grave of Light: gold cross on a base, at the end of the arena
            int gx = right - 25;
            for (int dx = -3; dx <= 4; dx++)
            {
                Tile t = Main.tile[gx + dx, Ground - 1];
                t.HasTile = true;
                t.TileType = TileID.GoldBrick;
            }
            WorldGen.PlaceTile(gx, Ground - 2, TileID.Tombstones, true, true, style: 6);
        }

        /// <summary>Highest solid block of a column (-1 if no block).</summary>
        private static int SurfaceY(int x)
        {
            for (int y = 100; y < H - 50; y++)
                if (Main.tile[x, y].HasTile && Main.tileSolid[Main.tile[x, y].TileType])
                    return y;
            return -1;
        }
    }

    /// <summary>
    /// Dragon's Aerie portal: 4 × 6 indestructible tiles. Right click: enters the Aerie (in the arrival
    /// cave), or leaves it (in front of the world portal).
    /// (Dragon_s Aerie.txt)
    /// </summary>
    public class AerieGatewayTile : ModTile
    {
        public override string Texture => "CalamityFandom/Assets/DragonsAerie/AerieGatewayTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 6;
            TileObjectData.newTile.Origin = new Point16(1, 5);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(236, 182, 58), CreateMapEntryName());
            MinPick = int.MaxValue;
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override bool CanExplode(int i, int j) => false;
        public override bool CanReplace(int i, int j, int tileTypeBeingPlaced) => false;
        public override bool Slope(int i, int j) => false;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) => (r, g, b) = (0.9f, 0.55f, 0.15f);

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<AerieGatewayItem>();
        }

        public override bool RightClick(int i, int j)
        {
            if (DragonsAerie.Active)
            {
                AerieGatewaySystem.ReturnToGateway = true;
                SubworldSystem.Exit();
            }
            else
                SubworldSystem.Enter<DragonsAerie>();
            return true;
        }

        /// <summary>Places the 24 tiles (top-left corner at x, y), without checking the terrain.</summary>
        public static void PlaceAt(int x, int y)
        {
            int type = ModContent.TileType<AerieGatewayTile>();
            for (int dx = 0; dx < 4; dx++)
                for (int dy = 0; dy < 6; dy++)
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

    /// <summary>[choix] Portal item: no recipe or loot (indestructible tile), for tests and the cursor icon.</summary>
    public class AerieGatewayItem : ModItem
    {
        public override string Texture => "CalamityFandom/Assets/DragonsAerie/AerieGateway";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AerieGatewayTile>());
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Red;
            Item.value = 0;
        }
    }

    /// <summary>
    /// World portal: "opens up after defeating Yharon" (Yharon's page: "The Pathway to the Dragon's Aerie opens
    /// up"). [choix] Placed once, in the middle of the surface Jungle, as soon as Yharon is defeated (also on an old world),
    /// with a message. Position saved (return in front of it when leaving the Aerie).
    /// </summary>
    public class AerieGatewaySystem : ModSystem
    {
        public static Point Gateway;
        /// <summary>Set by the Aerie portal: on return, the player appears in front of the world's.</summary>
        public static bool ReturnToGateway;

        public override void ClearWorld() => Gateway = Point.Zero;

        public override void SaveWorldData(TagCompound tag)
        {
            if (!SubworldSystem.AnyActive() && Gateway != Point.Zero)
            {
                tag["aerieGatewayX"] = Gateway.X;
                tag["aerieGatewayY"] = Gateway.Y;
            }
        }

        public override void LoadWorldData(TagCompound tag)
        {
            if (tag.ContainsKey("aerieGatewayX"))
                Gateway = new Point(tag.GetInt("aerieGatewayX"), tag.GetInt("aerieGatewayY"));
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || SubworldSystem.AnyActive() || Gateway != Point.Zero
                || !DownedBossSystem.downedYharon || Main.GameUpdateCount % 60 != 0)
                return;
            if (!Place())
                return;
            const string key = "Mods.CalamityFandom.DragonsAerie.Opened";
            var color = new Color(255, 190, 70);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key), color);
            else
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
        }

        /// <summary>Places the portal in the middle of the columns whose surface ground is Jungle grass.</summary>
        public static bool Place()
        {
            var columns = new List<(int x, int y)>();
            for (int x = 100; x < Main.maxTilesX - 100; x += 2)
                for (int y = 50; y < (int)Main.worldSurface; y++)
                {
                    Tile t = Main.tile[x, y];
                    if (!t.HasTile || !Main.tileSolid[t.TileType])
                        continue;
                    if (t.TileType == TileID.JungleGrass)
                        columns.Add((x, y));
                    break;
                }
            (int gx, int gy) = columns.Count > 0 ? columns[columns.Count / 2] : (Main.spawnTileX, Main.spawnTileY);
            if (gx < 10 || gy < 10)
                return false;
            int left = gx - 1, top = gy - 6;
            for (int dx = -1; dx <= 4; dx++)
            {
                for (int dy = 0; dy < 6; dy++)
                {
                    Tile t = Main.tile[left + dx, top + dy];
                    t.ClearTile();
                    t.LiquidAmount = 0;
                }
                // Solid ground under the portal
                Tile floor = Main.tile[left + dx, gy];
                if (!floor.HasTile || !Main.tileSolid[floor.TileType])
                {
                    floor.ClearTile();
                    floor.HasTile = true;
                    floor.TileType = TileID.Mud;
                }
            }
            AerieGatewayTile.PlaceAt(left, top);
            Gateway = new Point(left, top);
            for (int dx = -2; dx <= 5; dx++)
                for (int dy = -1; dy <= 7; dy++)
                    WorldGen.SquareTileFrame(left + dx, top + dy, false);
            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendTileSquare(-1, left - 2, top - 1, 8, 9);
                NetMessage.SendData(MessageID.WorldData);
            }
            SoundEngine.PlaySound(SoundID.Item119, new Vector2(left * 16 + 32, top * 16 + 48));
            return true;
        }
    }

    /// <summary>Aerie rules: Creative Shock in the arena, return in front of the world portal.</summary>
    public class AeriePlayer : ModPlayer
    {
        public override void PostUpdateBuffs()
        {
            // "you gain creative shock on it"
            if (DragonsAerie.Active && DragonsAerie.OnArena(Player.Center))
                Player.AddBuff(BuffID.NoBuilding, 2);
        }

        public override void OnEnterWorld()
        {
            if (!AerieGatewaySystem.ReturnToGateway || SubworldSystem.AnyActive())
                return;
            AerieGatewaySystem.ReturnToGateway = false;
            Point g = AerieGatewaySystem.Gateway;
            if (g != Point.Zero)
                Player.Teleport(new Vector2((g.X + 5) * 16 - Player.width / 2, (g.Y + 6) * 16 - Player.height - 1), TeleportationStyleID.RodOfDiscord);
        }
    }

    /// <summary>"mostly barren of all NPCs with the occasional critter": Auric Slime and critters only.</summary>
    public class AerieSpawns : GlobalNPC
    {
        private static int auricSlime = -2;
        private static int AuricSlime
        {
            get
            {
                if (auricSlime == -2)
                {
                    int found = WikiNames.FindNPCs("Auric Slime").Find(n => n > 0);
                    auricSlime = found > 0 ? found : -1;
                }
                return auricSlime;
            }
        }

        public override void Unload() => auricSlime = -2;

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!DragonsAerie.Active)
                return;
            pool.Clear();
            if (AuricSlime > 0)
                pool[AuricSlime] = 0.5f;
            pool[NPCID.Bird] = 0.15f;
            pool[NPCID.Butterfly] = 0.15f;
            pool[NPCID.GoldButterfly] = 0.01f;
        }

        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (!DragonsAerie.Active)
                return;
            spawnRate *= 3;
            maxSpawns = Math.Min(maxSpawns, 4);
        }
    }
}
