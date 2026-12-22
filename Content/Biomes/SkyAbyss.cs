using System;
using System.IO;
using CalamityFandom.Content.NPCs.Umbrus;
using CalamityMod;
using CalamityMod.BiomeManagers;
using CalamityMod.Waters;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace CalamityFandom.Content.Biomes
{
    /// <summary>
    /// Wiki: Sky Abyss.txt — Epilogue biome in the sky above the Abyss, visible after Purgatory Arbiter, Umbrus:
    /// all blocks in that part of the sky are destroyed, it fills with water, bordered by Skylac Sand. Lower layer:
    /// structures like the Sunken Sea, in Skylac Stone and Skylac Sand, sky-blue water; upper layer: small islets
    /// of Esseric Ore, midnight-blue water. No wings in the biome. Breath and light: like layer 2 of the Abyss (lower) and
    /// layer 4 (upper).
    /// Choices: `docs/decisions.md`, "Sky Abyss" (03/12).
    /// </summary>
    public abstract class SkyAbyssBiome : ModBiome
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;

        public override string BestiaryIcon => "CalamityFandom/Content/Biomes/SkyAbyssBiome_Icon";

        protected abstract bool Upper { get; }

        public override bool IsBiomeActive(Player player) => SkyAbyssSystem.Layer(player.Center.ToTileCoordinates()) == (Upper ? 2 : 1);
    }

    public class SkyAbyssLowerBiome : SkyAbyssBiome
    {
        protected override bool Upper => false;

        public override ModWaterStyle WaterStyle => SunkenSeaShoresWater.Instance;

        public override int Music => ModContent.GetInstance<AbyssLayer2Biome>().Music;
    }

    public class SkyAbyssUpperBiome : SkyAbyssBiome
    {
        protected override bool Upper => true;

        public override ModWaterStyle WaterStyle => VoidWater.Instance;

        public override int Music => ModContent.GetInstance<AbyssLayer4Biome>().Music;
    }

    public class SkyAbyssSystem : ModSystem
    {
        public static bool Generated;
        /// <summary>The biome's rectangle (border included), in tiles.</summary>
        public static Rectangle Area;
        /// <summary>Centers (in tiles) of the 8 × 8 Esseric Ore squares near which the Esserwyrm spawns.</summary>
        public static readonly System.Collections.Generic.List<Point> Nests = new();

        public static int Middle => Area.Y + Area.Height / 2;

        /// <summary>0 outside the biome, 1 lower layer, 2 upper layer.</summary>
        public static int Layer(Point tile)
        {
            if (!Generated || !Area.Contains(tile))
                return 0;
            return tile.Y < Middle ? 2 : 1;
        }

        public static int TileOf(string name) => ModContent.TryFind<ModTile>("CalamityFandom", name + "Tile", out var t) ? t.Type : -1;

        public override void ClearWorld()
        {
            Generated = false;
            Area = Rectangle.Empty;
            Nests.Clear();
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (!Generated)
                return;
            tag["skyAbyss"] = new[] { Area.X, Area.Y, Area.Width, Area.Height };
            tag["skyAbyssNests"] = Nests.ConvertAll(p => new Vector2(p.X, p.Y));
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Generated = tag.ContainsKey("skyAbyss");
            if (Generated && tag.GetIntArray("skyAbyss") is { Length: 4 } a)
                Area = new Rectangle(a[0], a[1], a[2], a[3]);
            else
                Generated = false;
            Nests.Clear();
            foreach (Vector2 v in tag.GetList<Vector2>("skyAbyssNests"))
                Nests.Add(new Point((int)v.X, (int)v.Y));
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Generated);
            writer.Write(Area.X);
            writer.Write(Area.Y);
            writer.Write(Area.Width);
            writer.Write(Area.Height);
            writer.Write(Nests.Count);
            foreach (Point p in Nests)
            {
                writer.Write(p.X);
                writer.Write(p.Y);
            }
        }

        public override void NetReceive(BinaryReader reader)
        {
            Generated = reader.ReadBoolean();
            Area = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            Nests.Clear();
            int count = reader.ReadInt32();
            for (int k = 0; k < count; k++)
                Nests.Add(new Point(reader.ReadInt32(), reader.ReadInt32()));
        }

        // [choix] Created on Umbrus's first defeat ("only visible after Umbrus has been defeated"); worlds where Umbrus
        // is already defeated: on load
        public override void PostUpdateWorld()
        {
            if (Generated || !UmbrusSystem.Downed || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Generate(new UnifiedRandom());
            if (Main.netMode == NetmodeID.Server)
            {
                Netplay.ResetSections();
                NetMessage.SendData(MessageID.WorldData);
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.SkyAbyss.Risen"), new Color(0, 187, 255));
            }
            else
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.SkyAbyss.Risen"), new Color(0, 187, 255));
        }

        /// <summary>
        /// [choix] Rectangle 6% of the world width, at the edge on the Abyss side (45 tiles from the edge), from tile 50 to
        /// 50 + 45% of the surface height; 2-tile border of Skylac Sand.
        /// </summary>
        public static void Generate(UnifiedRandom rand)
        {
            int sand = TileOf("SkylacSand"), stone = TileOf("SkylacStone"), ore = TileOf("EssericOre"), strato = TileOf("Stratostone");
            if (sand < 0 || stone < 0 || ore < 0 || strato < 0)
                return;
            int w = Math.Max(200, (int)(Main.maxTilesX * 0.06f));
            int h = Math.Clamp((int)(Main.worldSurface * 0.45), 90, 180);
            int x0 = CalamityMod.World.Abyss.AtLeftSideOfWorld ? 45 : Main.maxTilesX - 45 - w;
            int y0 = 50;
            Area = new Rectangle(x0, y0, w, h);
            Generated = true;
            int x1 = x0 + w - 1, y1 = y0 + h - 1, mid = Middle;

            // 1. Empty space, water, border (floating island chests are left in place)
            for (int x = x0; x <= x1; x++)
                for (int y = y0; y <= y1; y++)
                {
                    Tile t = Main.tile[x, y];
                    if (t.HasTile && (Main.tileContainer[t.TileType] || TileID.Sets.BasicChest[t.TileType]))
                        continue;
                    t.ClearEverything();
                    if (x < x0 + 2 || x > x1 - 2 || y < y0 + 2 || y > y1 - 2)
                        Place(x, y, sand);
                    else
                    {
                        t.LiquidType = LiquidID.Water;
                        t.LiquidAmount = 255;
                    }
                }

            // 2. Lower layer: wavy Skylac Stone floor covered with Skylac Sand, Stratostone veins, pillars and arches
            double phase = rand.NextDouble() * 10;
            int[] floor = new int[w];
            for (int dx = 0; dx < w; dx++)
            {
                int x = x0 + dx;
                int thick = 8 + (int)(5 * Math.Sin(dx * 0.045 + phase) + 3 * Math.Sin(dx * 0.13 + phase * 2) + rand.Next(2));
                floor[dx] = y1 - 2 - Math.Max(3, thick);
                for (int y = floor[dx]; y <= y1 - 2; y++)
                    Place(x, y, y < floor[dx] + 2 ? sand : stone);
            }
            for (int v = 0; v < w / 12; v++)
                Blob(x0 + rand.Next(4, w - 4), y1 - 2 - rand.Next(2, 8), rand.Next(1, 3), 1f, strato, onlyOver: stone);
            for (int x = x0 + 12 + rand.Next(10); x < x1 - 12; x += rand.Next(18, 34))
            {
                int dx = x - x0;
                int height = rand.Next(10, Math.Max(12, (y1 - mid) - 12));
                int width = rand.Next(3, 7);
                for (int y = floor[dx] - height; y < floor[dx]; y++)
                {
                    // Pillar that tapers upward, rounded top
                    int half = width / 2 + (y > floor[dx] - height / 3 ? 1 : 0);
                    for (int px = x - half; px <= x + half; px++)
                        Place(px, y, stone);
                }
                Blob(x, floor[dx] - height, width / 2 + 2, 0.7f, stone);
                // An arch to the next pillar, one time in three
                if (rand.NextBool(3))
                {
                    int span = rand.Next(10, 18);
                    for (int k = 0; k <= span; k++)
                    {
                        int ay = floor[dx] - height / 2 - (int)(Math.Sin(k / (double)span * Math.PI) * 6);
                        for (int t2 = 0; t2 < 3; t2++)
                            Place(x + k, ay + t2, stone);
                    }
                }
            }

            // 2b. Skylac Crystal (block page, 11/12): [choix] small glowing clusters in the floor's Skylac Stone, one
            // per 20 tiles of width. Sky Abysses generated before have none (Illuminal Crystalfish only).
            int crystal = TileOf("SkylacCrystal");
            if (crystal >= 0)
                for (int v = 0; v < w / 20; v++)
                {
                    int dx = rand.Next(6, w - 6);
                    Blob(x0 + dx, Math.Min(y1 - 4, floor[dx] + 3 + rand.Next(3)), rand.Next(1, 3), 1f, crystal, onlyOver: stone);
                }

            // 3. Upper layer: small Esseric Ore islets
            for (int i = 0; i < Math.Max(6, w / 28); i++)
                Blob(x0 + rand.Next(12, w - 12), y0 + rand.Next(10, Math.Max(12, mid - y0 - 8)), rand.Next(3, 7), 0.55f, ore);

            // 4. 8 × 8 Esseric Ore squares (Esserwyrm page: it spawns near them); [choix] 3, spread across the width
            Nests.Clear();
            for (int k = 0; k < 3; k++)
            {
                int cx = x0 + w * (k + 1) / 4 + rand.Next(-10, 11);
                int cy = y0 + 12 + rand.Next(Math.Max(1, mid - y0 - 30));
                for (int x = cx - 4; x < cx + 4; x++)
                    for (int y = cy - 4; y < cy + 4; y++)
                        Place(x, y, ore);
                Nests.Add(new Point(cx, cy));
            }

            // Esseric Cake page: 5% of the ore if Umbrus was defeated on April First
            if (Common.World.EssericCakeSystem.IsAprilFirst(System.DateTime.Now))
                Common.World.EssericCakeSystem.Bake(Area, rand);

            WorldGen.RangeFrame(x0 - 1, y0 - 1, x1 + 1, y1 + 1);
        }

        private static void Place(int x, int y, int type)
        {
            if (!WorldGen.InWorld(x, y, 10) || !Area.Contains(x, y))
                return;
            Tile t = Main.tile[x, y];
            if (t.HasTile && (Main.tileContainer[t.TileType] || TileID.Sets.BasicChest[t.TileType]))
                return;
            t.HasTile = true;
            t.TileType = (ushort)type;
            t.Slope = SlopeType.Solid;
            t.IsHalfBlock = false;
            t.LiquidAmount = 0;
        }

        /// <summary>Filled ellipse (height/width ratio <paramref name="flat"/>), irregular edge.</summary>
        private static void Blob(int cx, int cy, int r, float flat, int type, int onlyOver = -1)
        {
            int ry = Math.Max(1, (int)(r * flat));
            for (int x = cx - r - 1; x <= cx + r + 1; x++)
                for (int y = cy - ry - 1; y <= cy + ry + 1; y++)
                {
                    float d = MathF.Pow((x - cx) / (r + 0.5f), 2) + MathF.Pow((y - cy) / (ry + 0.5f), 2);
                    if (d > 1f - Main.rand.NextFloat(0.15f))
                        continue;
                    if (onlyOver >= 0 && !(Main.tile[x, y].HasTile && Main.tile[x, y].TileType == onlyOver))
                        continue;
                    // The Skylac Sand border stays intact
                    if (x < Area.X + 2 || x >= Area.Right - 2 || y < Area.Y + 2 || y >= Area.Bottom - 2)
                        continue;
                    Place(x, y, type);
                }
        }
    }

    /// <summary>No wings; breath and darkness like the Abyss (layer 2 at the bottom, layer 4 at the top).</summary>
    public class SkyAbyssPlayer : ModPlayer
    {
        private int breathTimer;

        public int Layer => SkyAbyssSystem.Layer(Player.Center.ToTileCoordinates());

        public override void PostUpdateEquips()
        {
            if (Layer == 0)
                return;
            Player.wingTimeMax = 0;
            Player.wingTime = 0;
        }

        public override void PostUpdateMiscEffects()
        {
            int layer = Layer;
            if (layer == 0 || Player.whoAmI != Main.myPlayer)
                return;
            // [choix] Relative Abyss depth: 0.4 (layer 2) and 0.85 (layer 4), Calamity's formulas
            double depth = layer == 2 ? 0.85 : 0.4;
            var cal = Player.Calamity();
            cal.darknessIntensity = Math.Max(cal.darknessIntensity, (float)(depth * 3));
            if (!Collision.DrownCollision(Player.position, Player.width, Player.height, Player.gravDir) || Player.breath <= 0)
                return;
            double mult = 1 + (Player.gills ? 2 : 0) + (Player.ignoreWater ? 3 : 0) + (Player.accDivingHelm ? 5 : 0)
                + (Player.arcticDivingGear ? 5 : 0) + (Player.accMerman ? 8 : 0) + (cal.abyssalDivingSuit ? 8 : 0);
            double tick = Math.Max(1, 10 * (1 - depth)) * Math.Min(50, mult);
            if (++breathTimer >= (int)tick)
            {
                breathTimer = 0;
                Player.breath--;
            }
        }
    }
}

namespace CalamityFandom.Content.Biomes
{
    /// <summary>[technique] Test: /wikiskyabyss creates the Sky Abyss if it doesn't exist (even without Umbrus) and takes you there.</summary>
    public class SkyAbyssCommand : ModCommand
    {
        public override CommandType Type => CommandType.World;
        public override string Command => "wikiskyabyss";
        public override string Usage => "/wikiskyabyss";
        public override string Description => "Creates the Sky Abyss if needed and teleports you into its lower layer (testing).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (!SkyAbyssSystem.Generated)
            {
                SkyAbyssSystem.Generate(new UnifiedRandom());
                if (Main.netMode == NetmodeID.Server)
                {
                    Netplay.ResetSections();
                    NetMessage.SendData(MessageID.WorldData);
                }
            }
            if (!SkyAbyssSystem.Generated)
            {
                caller.Reply("The Sky Abyss blocks are missing.", Color.Red);
                return;
            }
            Rectangle a = SkyAbyssSystem.Area;
            Vector2 pos = new Vector2(a.Center.X * 16, (SkyAbyssSystem.Middle + a.Height / 6) * 16);
            caller.Player.Teleport(pos, TeleportationStyleID.RodOfDiscord);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, caller.Player.whoAmI, pos.X, pos.Y, TeleportationStyleID.RodOfDiscord);
            caller.Reply("Sky Abyss: " + a.Width + " × " + a.Height + " tiles.");
        }
    }
}
