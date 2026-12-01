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
    /// Wiki : Frozen Hell.txt — biome créé par la mort de The Wall of Bronze : un carré de 600 × 600 blocs autour du point de
    /// sa mort, où les blocs de l'Underworld deviennent leurs équivalents gelés (Ash → Frozen Ash, Hellstone → Frozen
    /// Hellstone) et la lave de la fine glace ; la lave posée dans le biome devient de la glace temporaire. Compte comme un
    /// biome de glace et comme l'Underworld. Les blocs de la Brimstone Crag (et sa lave) ne sont pas touchés.
    /// Choix : `docs/decisions.md`, lot du 01/12 (2).
    /// </summary>
    public class FrozenHellBiome : ModBiome
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;

        // Sans l'addon de musique de Calamity, la page dit que « Eerie » joue
        public override int Music => MusicID.Eerie;

        public override string BestiaryIcon => "CalamityFandom/Content/Biomes/FrozenHellBiome_Icon";

        public override bool IsBiomeActive(Player player) => player.ZoneUnderworldHeight && FrozenHellSystem.FrozenTiles >= FrozenHellSystem.Threshold;

        // « counts as both an Ice Biome and The Underworld »
        public override void OnInBiome(Player player) => player.ZoneSnow = true;
    }

    public class FrozenHellSystem : ModSystem
    {
        /// <summary>[choix] Blocs gelés à l'écran pour être dans le biome.</summary>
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

        /// <summary>La lave à (x, y) est-elle celle d'une Brimstone Crag (un bloc de crag à moins de 4 blocs) ?</summary>
        private static bool NearCrag(int x, int y)
        {
            for (int i = x - 4; i <= x + 4; i++)
                for (int j = y - 4; j <= y + 4; j++)
                    if (WorldGen.InWorld(i, j) && Main.tile[i, j].HasTile && IsCrag(Main.tile[i, j].TileType))
                        return true;
            return false;
        }

        /// <summary>
        /// Gèle le carré de 600 blocs centré sur <paramref name="center"/> (monde) ; renvoie le nombre de blocs changés.
        /// [choix] La lave ne gèle que dans l'Underworld (pas dans les cavernes que le carré touche aussi).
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

        /// <summary>« A small 8x8 square of ice bricks » autour du point de mort de The Wall of Bronze (seulement dans le vide).</summary>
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

        /// <summary>Lave posée dans le biome : glace temporaire (celle de l'Ice Rod). [choix] Vérifié 3 fois par seconde autour des joueurs.</summary>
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
