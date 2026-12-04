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
    /// Wiki : Baron Strait.txt — biome de Hardmode créé quand Duke Fishron passe le bord du monde : il recouvre aussitôt tout
    /// l'Océan de ce côté. Grands cristaux de Tanzanite Glass, petites poches de Baron Brine ; dans le coin supérieur, contre le
    /// bord du monde, des bandes verticales de blocs (les Far Lands de Minecraft). Purement décoratif ; musique : Ocean Day
    /// (sans l'addon de musique). Blocs du biome : matériaux générés du wiki (WikiTile).
    /// Choix : `docs/decisions.md`, « Baron Strait ».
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
        /// <summary>[choix] Blocs du biome à l'écran pour y être.</summary>
        public const int Threshold = 250;
        /// <summary>Largeur de l'Océan (celle de Player.ZoneBeach).</summary>
        public const int OceanWidth = 380;
        /// <summary>[choix] Duke Fishron « passe le bord » : à moins de 45 blocs du bord du monde.</summary>
        public const int EdgeTrigger = 45;

        public static int StraitTiles;
        public static bool Left, Right;

        public static int Tile(string name) => ModContent.TryFind<ModTile>("CalamityFandom", name + "Tile", out var t) ? t.Type : -1;

        /// <summary>-1 : Océan de gauche, 1 : de droite, 0 : ailleurs.</summary>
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
        /// Recouvre l'Océan du côté <paramref name="side"/> (-1 gauche, 1 droite) ; renvoie le nombre de blocs changés.
        /// [choix] Du haut du monde jusqu'à 80 blocs sous la surface : sable → Baronsand, roche, terre, grès, coquillages et
        /// corail → Brinerack ; une colonne de Tanzanite Glass (2 de large, 8 à 24 de haut) tous les 12 à 24 blocs sur le fond ;
        /// 14 poches de Baron Brine dans le fond ; 16 colonnes contre le bord, en bandes de 2 (Baronautical Plating, Brinerack,
        /// Tanzanite Glass), de la moitié du ciel jusqu'au fond.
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
            // Cristaux de Tanzanite Glass sur le fond de la mer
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
            // Poches de Baron Brine dans le fond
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
            // Bandes verticales contre le bord du monde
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

    /// <summary>Duke Fishron qui passe le bord du monde (en Hardmode) crée le Baron Strait de ce côté.</summary>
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
