using System.Collections.Generic;
using CalamityFandom.Common.Debug;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Subworlds.Caelus
{
    /// <summary>
    /// Wiki: Caelus.txt, "Housing" — "various light sources including normal Torches and most Lamps, Lanterns, and
    /// Candles will only work in breathable housing".
    /// - Breathable: below 7.5% altitude (open air, like the breath rule), or inside a closed room filled with walls (the
    ///   same room test as breath and as vanilla spawn points: <see cref="WorldGen.StartRoomCheck"/>).
    /// - [choix] Flame lights concerned: vanilla torches that go out in water (all styles but Cursed, Ichor and Ultrabright
    ///   Torch, read from <see cref="TileObjectData.WaterDeath"/>), every Lamp, Lantern (hanging) and Candle (Platinum
    ///   Candle included). Water, Peace and Shadow Candles, chandeliers, candelabras and modded lights are not.
    ///   Only placed lights: a held torch still shines.
    /// - Out of breathable housing, those tiles give no light; their flame is still drawn.
    /// "The player can sleep and set their spawn in the subworld": vanilla already allows both in Caelus (setting a spawn
    /// point needs a closed room, like any world).
    /// [technique] Tile lighting runs on several threads (TileLightScanner), while the room test uses WorldGen's static
    /// fields: the tests run on the main thread every 30 frames around the screen, and the light hook only reads the
    /// resulting set (replaced as a whole, never modified once published).
    /// </summary>
    public class CaelusHousing : ModSystem
    {
        /// <summary>Margin, in tiles, scanned around the screen (the lighting area reaches past its edges).</summary>
        private const int Margin = 40;

        private static volatile HashSet<int> unlit = new();
        private static volatile bool active;
        private int timer;

        /// <summary>Whether this tile type and style is a flame light that needs air in Caelus.</summary>
        public static bool IsFlameLight(int type, int style)
        {
            if (type == TileID.Torches)
                return TileObjectData.GetTileData(type, style)?.WaterDeath ?? true;
            return type == TileID.Lamps || type == TileID.HangingLanterns || type == TileID.Candles || type == TileID.PlatinumCandle;
        }

        /// <summary>Style of the torch or light tile at this position (torches stack their styles vertically).</summary>
        private static int StyleAt(Tile tile) => tile.TileType == TileID.Torches ? tile.TileFrameY / 22 : 0;

        /// <summary>
        /// Whether the air is breathable at this tile in Caelus: below 7.5% altitude, or in a closed, fully walled room.
        /// Main thread only (the room test writes WorldGen's static fields).
        /// </summary>
        public static bool IsBreathable(int x, int y)
        {
            if (Caelus.Altitude(y) <= CaelusAmbience.WhiteAltitude)
                return true;
            return WorldGen.InWorld(x, y, 10) && Main.tile[x, y].WallType > WallID.None && WorldGen.StartRoomCheck(x, y);
        }

        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                t.Expect(IsFlameLight(TileID.Torches, 0) && IsFlameLight(TileID.Torches, 1), "Caelus : les torches ordinaires ont besoin d'air");
                t.Expect(!IsFlameLight(TileID.Torches, 8) && !IsFlameLight(TileID.Torches, 11) && !IsFlameLight(TileID.Torches, 17),
                    "Caelus : Cursed, Ichor et Ultrabright Torch brûlent sans air (comme sous l'eau)");
                t.Expect(IsFlameLight(TileID.Lamps, 0) && IsFlameLight(TileID.HangingLanterns, 0) && IsFlameLight(TileID.Candles, 0) && IsFlameLight(TileID.PlatinumCandle, 0),
                    "Caelus : lampes, lanternes et bougies ont besoin d'air");
                t.Expect(!IsFlameLight(TileID.WaterCandle, 0) && !IsFlameLight(TileID.Chandeliers, 0), "Caelus : Water Candle et lustres ne sont pas concernés");
            });
        }

        public override void OnWorldUnload()
        {
            unlit = new();
            active = false;
        }

        public override void PostUpdateEverything()
        {
            if (Main.dedServ)
                return;
            if (!Caelus.Active)
            {
                if (active)
                {
                    unlit = new();
                    active = false;
                }
                return;
            }
            active = true;
            if (++timer < 30)
                return;
            timer = 0;
            Rescan();
        }

        /// <summary>Tests every flame light around the screen; one room test per multi-tile object.</summary>
        private static void Rescan()
        {
            int x0 = Utils.Clamp((int)(Main.screenPosition.X / 16f) - Margin, 10, Main.maxTilesX - 10);
            int y0 = Utils.Clamp((int)(Main.screenPosition.Y / 16f) - Margin, 10, Main.maxTilesY - 10);
            int x1 = Utils.Clamp((int)((Main.screenPosition.X + Main.screenWidth) / 16f) + Margin, 10, Main.maxTilesX - 10);
            int y1 = Utils.Clamp((int)((Main.screenPosition.Y + Main.screenHeight) / 16f) + Margin, 10, Main.maxTilesY - 10);
            var set = new HashSet<int>();
            var objects = new Dictionary<int, bool>();
            for (int x = x0; x < x1; x++)
            {
                for (int y = y0; y < y1; y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (!tile.HasTile || !IsFlameLight(tile.TileType, StyleAt(tile)))
                        continue;
                    Point16 topLeft = TileObjectData.TopLeft(x, y);
                    int origin = Key(topLeft.X, topLeft.Y);
                    if (!objects.TryGetValue(origin, out bool breathable))
                    {
                        breathable = IsBreathable(x, y);
                        objects[origin] = breathable;
                    }
                    if (!breathable)
                        set.Add(Key(x, y));
                }
            }
            unlit = set;
        }

        private static int Key(int x, int y) => y * Main.maxTilesX + x;

        /// <summary>Called from the lighting threads: reads the published set only.</summary>
        public static bool IsUnlit(int x, int y) => active && unlit.Contains(Key(x, y));
    }

    /// <summary>Flame lights out of breathable housing give no light in Caelus (see <see cref="CaelusHousing"/>).</summary>
    public class CaelusHousingLight : GlobalTile
    {
        public override void ModifyLight(int i, int j, int type, ref float r, ref float g, ref float b)
        {
            if (CaelusHousing.IsUnlit(i, j))
                r = g = b = 0f;
        }
    }
}
