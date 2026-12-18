using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Biomes
{
    /// <summary>
    /// Wiki: Frozen Hell.txt — biome created by the death of The Wall of Bronze: a 600 × 600 block square around the point
    /// where it died, where Underworld blocks become their frozen counterparts (Ash → Frozen Ash, Hellstone → Frozen
    /// Hellstone) and lava becomes thin ice; lava placed in the biome turns into temporary ice. Counts as an ice
    /// biome and as the Underworld. Brimstone Crag blocks (and its lava) are not affected.
    /// Choices: `docs/decisions.md`, batch of 01/12 (2).
    /// </summary>
    public class FrozenHellBiome : ModBiome
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;

        // Without Calamity's music addon, the page says "Eerie" plays
        public override int Music => MusicID.Eerie;

        public override string BestiaryIcon => "CalamityFandom/Content/Biomes/FrozenHellBiome_Icon";

        public override bool IsBiomeActive(Player player) => player.ZoneUnderworldHeight && FrozenHellSystem.FrozenTiles >= FrozenHellSystem.Threshold;

        // "counts as both an Ice Biome and The Underworld"
        public override void OnInBiome(Player player) => player.ZoneSnow = true;
    }

    public class FrozenHellSystem : ModSystem
    {
        /// <summary>[choix] Frozen blocks on screen to be in the biome.</summary>
        public const int Threshold = 300;
        public const int HalfSize = 300;

        public static int FrozenTiles;
        public static bool Generated;

        public static int AshType => ModContent.TryFind<ModTile>("CalamityFandom", "FrozenAshTile", out var t) ? t.Type : -1;
        public static int HellstoneType => ModContent.TryFind<ModTile>("CalamityFandom", "FrozenHellstoneTile", out var t) ? t.Type : -1;

        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            int ash = AshType, stone = HellstoneType;
            FrozenTiles = (ash > 0 ? tileCounts[ash] : 0) + (stone > 0 ? tileCounts[stone] : 0);
        }

        public override void ClearWorld() => Generated = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Generated)
                tag["frozenHell"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Generated = tag.ContainsKey("frozenHell");
        public override void NetSend(BinaryWriter writer) => writer.Write(Generated);
        public override void NetReceive(BinaryReader reader) => Generated = reader.ReadBoolean();

        private static bool IsCrag(int type) =>
            type == ModContent.TileType<CalamityMod.Tiles.Crags.BrimstoneSlag>() || type == ModContent.TileType<CalamityMod.Tiles.Crags.ScorchedRemains>()
            || type == ModContent.TileType<CalamityMod.Tiles.Crags.ScorchedRemainsGrass>();

        /// <summary>Is the lava at (x, y) part of a Brimstone Crag (a crag block within 4 blocks)?</summary>
        private static bool NearCrag(int x, int y)
        {
            for (int i = x - 4; i <= x + 4; i++)
                for (int j = y - 4; j <= y + 4; j++)
                    if (WorldGen.InWorld(i, j) && Main.tile[i, j].HasTile && IsCrag(Main.tile[i, j].TileType))
                        return true;
            return false;
        }

        /// <summary>
        /// Freezes the 600-block square centered on <paramref name="center"/> (world); returns the number of blocks changed.
        /// [choix] Lava only freezes in the Underworld (not in the caverns the square also reaches).
        /// </summary>
        public static int Generate(Vector2 center)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return 0;
            int ash = AshType, stone = HellstoneType;
            if (ash <= 0 || stone <= 0)
                return 0;
            Point c = center.ToTileCoordinates();
            int x0 = Math.Max(5, c.X - HalfSize), x1 = Math.Min(Main.maxTilesX - 6, c.X + HalfSize);
            int y0 = Math.Max(5, c.Y - HalfSize), y1 = Math.Min(Main.maxTilesY - 6, c.Y + HalfSize);
            int changed = 0;
            for (int x = x0; x <= x1; x++)
                for (int y = y0; y <= y1; y++)
                {
                    Tile t = Main.tile[x, y];
                    if (t.HasTile)
                    {
                        if (t.TileType == TileID.Ash || t.TileType == TileID.AshGrass)
                        {
                            t.TileType = (ushort)ash;
                            changed++;
                        }
                        else if (t.TileType == TileID.Hellstone)
                        {
                            t.TileType = (ushort)stone;
                            changed++;
                        }
                    }
                    else if (t.LiquidAmount > 0 && t.LiquidType == LiquidID.Lava && y >= Main.UnderworldLayer && !NearCrag(x, y))
                    {
                        t.LiquidAmount = 0;
                        t.HasTile = true;
                        t.TileType = TileID.BreakableIce;
                        changed++;
                    }
                }
            WorldGen.RangeFrame(x0, y0, x1, y1);
            Generated = true;
            if (Main.netMode == NetmodeID.Server)
            {
                for (int sx = x0 / 200; sx <= x1 / 200; sx++)
                    for (int sy = y0 / 150; sy <= y1 / 150; sy++)
                        for (int client = 0; client < Main.maxPlayers; client++)
                            if (Netplay.Clients[client].IsActive)
                                NetMessage.SendSection(client, sx, sy);
                NetMessage.SendData(MessageID.WorldData);
            }
            return changed;
        }

        /// <summary>"A small 8x8 square of ice bricks" around The Wall of Bronze's death point (only in empty space).</summary>
        public static void IceBox(Vector2 center)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Point c = center.ToTileCoordinates();
            for (int x = c.X - 4; x < c.X + 4; x++)
                for (int y = c.Y - 4; y < c.Y + 4; y++)
                {
                    bool edge = x == c.X - 4 || x == c.X + 3 || y == c.Y - 4 || y == c.Y + 3;
                    if (!edge || !WorldGen.InWorld(x, y) || Main.tile[x, y].HasTile)
                        continue;
                    WorldGen.PlaceTile(x, y, TileID.IceBrick, true, true);
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendTileSquare(-1, x, y, 1);
                }
        }

        /// <summary>Lava placed in the biome: temporary ice (the Ice Rod's). [choix] Checked 3 times per second around players.</summary>
        public override void PostUpdateWorld()
        {
            if (!Generated || Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % 20 != 0)
                return;
            foreach (Player p in Main.ActivePlayers)
            {
                if (p.dead || !p.InModBiome<FrozenHellBiome>())
                    continue;
                Point c = p.Center.ToTileCoordinates();
                for (int x = c.X - 40; x <= c.X + 40; x++)
                    for (int y = c.Y - 25; y <= c.Y + 25; y++)
                    {
                        if (!WorldGen.InWorld(x, y, 5))
                            continue;
                        Tile t = Main.tile[x, y];
                        if (t.HasTile || t.LiquidAmount == 0 || t.LiquidType != LiquidID.Lava || NearCrag(x, y))
                            continue;
                        t.LiquidAmount = 0;
                        WorldGen.PlaceTile(x, y, TileID.MagicalIceBlock, true, true);
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendTileSquare(-1, x, y, 1);
                    }
            }
        }
    }
}
