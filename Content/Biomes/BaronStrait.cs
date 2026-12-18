using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Biomes
{
    /// <summary>
    /// Wiki: Baron Strait.txt — Hardmode biome created when Duke Fishron passes the edge of the world: it immediately covers
    /// the whole Ocean on that side. Large Tanzanite Glass crystals, small Baron Brine pockets; in the upper corner, against
    /// the world edge, vertical strips of blocks (Minecraft's Far Lands). Purely decorative; music: Ocean Day
    /// (without the music addon). Biome blocks: generated wiki materials (WikiTile).
    /// Choices: `docs/decisions.md`, "Baron Strait".
    /// </summary>
    public class BaronStraitBiome : ModBiome
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;

        public override int Music => MusicID.Ocean;

        public override string BestiaryIcon => "CalamityFandom/Content/Biomes/BaronStraitBiome_Icon";

        public override bool IsBiomeActive(Player player) =>
            BaronStraitSystem.StraitTiles >= BaronStraitSystem.Threshold && BaronStraitSystem.OceanSide(player.Center.ToTileCoordinates().X) != 0;
    }

    public class BaronStraitSystem : ModSystem
    {
        /// <summary>[choix] Biome blocks on screen to be in it.</summary>
        public const int Threshold = 250;
        /// <summary>Width of the Ocean (the one of Player.ZoneBeach).</summary>
        public const int OceanWidth = 380;
        /// <summary>[choix] Duke Fishron "passes the edge": within 45 blocks of the world edge.</summary>
        public const int EdgeTrigger = 45;

        public static int StraitTiles;
        public static bool Left, Right;

        public static int Tile(string name) => ModContent.TryFind<ModTile>("CalamityFandom", name + "Tile", out var t) ? t.Type : -1;

        /// <summary>-1: left Ocean, 1: right Ocean, 0: elsewhere.</summary>
        public static int OceanSide(int x) => x < OceanWidth ? -1 : x > Main.maxTilesX - OceanWidth ? 1 : 0;

        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            StraitTiles = 0;
            foreach (string name in new[] { "Baronsand", "Brinerack", "TanzaniteGlass", "BaronBrine", "BaronauticalPlating" })
            {
                int type = Tile(name);
                if (type > 0)
                    StraitTiles += tileCounts[type];
            }
        }

        public override void ClearWorld() => Left = Right = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Left)
                tag["baronStraitLeft"] = true;
            if (Right)
                tag["baronStraitRight"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Left = tag.ContainsKey("baronStraitLeft");
            Right = tag.ContainsKey("baronStraitRight");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Left);
            writer.Write(Right);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Left = reader.ReadBoolean();
            Right = reader.ReadBoolean();
        }

        private static bool Solid(int x, int y) => WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tileSolid[Main.tile[x, y].TileType];

        private static void Set(int x, int y, int type)
        {
            Tile t = Main.tile[x, y];
            t.HasTile = true;
            t.TileType = (ushort)type;
            t.Slope = SlopeType.Solid;
            t.IsHalfBlock = false;
        }

        /// <summary>
        /// Covers the Ocean on side <paramref name="side"/> (-1 left, 1 right); returns the number of blocks changed.
        /// [choix] From the top of the world down to 80 blocks below the surface: sand → Baronsand, stone, dirt, sandstone,
        /// seashells and coral → Brinerack; a Tanzanite Glass column (2 wide, 8 to 24 high) every 12 to 24 blocks on the floor;
        /// 14 Baron Brine pockets in the floor; 16 columns against the edge, in strips of 2 (Baronautical Plating, Brinerack,
        /// Tanzanite Glass), from halfway up the sky down to the floor.
        /// </summary>
        public static int Generate(int side)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return 0;
            int sand = Tile("Baronsand"), rack = Tile("Brinerack"), glass = Tile("TanzaniteGlass"), brine = Tile("BaronBrine"), plating = Tile("BaronauticalPlating");
            if (sand <= 0 || rack <= 0 || glass <= 0 || brine <= 0 || plating <= 0)
                return 0;
            int x0 = side < 0 ? 10 : Main.maxTilesX - OceanWidth, x1 = side < 0 ? OceanWidth : Main.maxTilesX - 11;
            int y0 = 10, y1 = Math.Min(Main.maxTilesY - 10, (int)Main.worldSurface + 80);
            int changed = 0;
            for (int x = x0; x <= x1; x++)
                for (int y = y0; y <= y1; y++)
                {
                    Tile t = Main.tile[x, y];
                    if (!t.HasTile)
                        continue;
                    int type = t.TileType;
                    if (type == TileID.Sand || type == TileID.Pearlsand || type == TileID.Ebonsand || type == TileID.Crimsand)
                        t.TileType = (ushort)sand;
                    else if (type == TileID.Stone || type == TileID.Dirt || type == TileID.HardenedSand || type == TileID.Sandstone
                        || type == TileID.ShellPile || type == TileID.Coral || type == TileID.Grass || type == TileID.Mud)
                        t.TileType = (ushort)rack;
                    else
                        continue;
                    changed++;
                }
            var rand = new Random(Main.ActiveWorldFileData.Seed ^ (side < 0 ? 0x5A17 : 0x7B21));
            // Tanzanite Glass crystals on the sea floor
            for (int x = x0 + 30; x < x1 - 30; x += rand.Next(12, 25))
            {
                int floor = -1;
                for (int y = (int)(Main.worldSurface * 0.35); y < y1; y++)
                    if (Solid(x, y) && Solid(x + 1, y))
                    {
                        floor = y;
                        break;
                    }
                if (floor < 0 || Main.tile[x, floor - 1].LiquidAmount == 0)
                    continue;
                int height = rand.Next(8, 25);
                for (int h = 1; h <= height; h++)
                    for (int dx = 0; dx < (h > height - 3 ? 1 : 2); dx++)
                    {
                        int px = x + dx, py = floor - h;
                        if (Main.tile[px, py].HasTile)
                            continue;
                        Set(px, py, glass);
                        changed++;
                    }
            }
            // Baron Brine pockets in the floor
            for (int i = 0; i < 14; i++)
            {
                int cx = rand.Next(x0 + 20, x1 - 20);
                int cy = -1;
                for (int y = (int)(Main.worldSurface * 0.35); y < y1; y++)
                    if (Solid(cx, y))
                    {
                        cy = y + rand.Next(3, 15);
                        break;
                    }
                if (cy < 0)
                    continue;
                int r = rand.Next(2, 5);
                for (int x = cx - r; x <= cx + r; x++)
                    for (int y = cy - r; y <= cy + r; y++)
                        if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r && WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile
                            && (Main.tile[x, y].TileType == sand || Main.tile[x, y].TileType == rack))
                        {
                            Main.tile[x, y].TileType = (ushort)brine;
                            changed++;
                        }
            }
            // Vertical strips against the world edge
            int[] stripes = { plating, rack, glass };
            int top = (int)(Main.worldSurface * 0.5);
            for (int i = 0; i < 16; i++)
            {
                int x = side < 0 ? 41 + i : Main.maxTilesX - 42 - i;
                int type = stripes[i / 2 % stripes.Length];
                for (int y = top; y < y1; y++)
                {
                    if (Solid(x, y) && y > Main.worldSurface * 0.8)
                        break;
                    Main.tile[x, y].LiquidAmount = 0;
                    Set(x, y, type);
                    changed++;
                }
            }
            WorldGen.RangeFrame(x0, y0, x1, y1);
            if (side < 0)
                Left = true;
            else
                Right = true;
            if (Main.netMode == NetmodeID.Server)
            {
                for (int sx = x0 / 200; sx <= x1 / 200; sx++)
                    for (int sy = y0 / 150; sy <= y1 / 150; sy++)
                        for (int client = 0; client < Main.maxPlayers; client++)
                            if (Netplay.Clients[client].IsActive)
                                NetMessage.SendSection(client, sx, sy);
                NetMessage.SendData(MessageID.WorldData);
            }
            var color = new Color(250, 178, 220);
            if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.Biomes.BaronStraitBiome.Formed"), color);
            else
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.Biomes.BaronStraitBiome.Formed"), color);
            return changed;
        }
    }

    /// <summary>Duke Fishron passing the world edge (in Hardmode) creates the Baron Strait on that side.</summary>
    public class BaronStraitFishron : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.DukeFishron;

        public override void PostAI(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !Main.hardMode)
                return;
            float edge = BaronStraitSystem.EdgeTrigger * 16f;
            if (npc.Center.X < edge && !BaronStraitSystem.Left)
                BaronStraitSystem.Generate(-1);
            else if (npc.Center.X > Main.maxTilesX * 16f - edge && !BaronStraitSystem.Right)
                BaronStraitSystem.Generate(1);
        }
    }
}
