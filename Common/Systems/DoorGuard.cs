using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Systems
{
    /// <summary>
    /// [technique] Crash of 08/12 (Wall of Flesh taming): a door opening by itself in front of the player left
    /// tiles of a nonexistent type. After that, everything that reads the type of these tiles fails (Calamity's
    /// tile merging, map, tile damage, drawing), up to the crash. WorldGen.OpenDoor reads the open door's type again
    /// AFTER breaking the neighboring tiles: if the door has disappeared in the meantime, it places type 65535. After each
    /// opening, the expected open door type is put back (or the tile is removed) and the details are written to the log.
    /// </summary>
    public class DoorGuard : ModSystem
    {
        public override void Load() => On_WorldGen.OpenDoor += GuardOpenDoor;

        private static bool GuardOpenDoor(On_WorldGen.orig_OpenDoor orig, int i, int j, int direction)
        {
            int before = WorldGen.InWorld(i, j) ? Main.tile[i, j].TileType : -1;
            int open = WorldGen.InWorld(i, j) ? TileLoader.OpenDoorID(Main.tile[i, j]) : -1;
            try
            {
                return orig(i, j, direction);
            }
            finally
            {
                Repair(i, j, direction, before, open);
            }
        }

        // The exception comes from inside OpenDoor (TileFrame of the placed tiles): repaired even in that case
        private static void Repair(int i, int j, int direction, int before, int open)
        {
            for (int x = i - 2; x <= i + 2; x++)
                for (int y = j - 4; y <= j + 4; y++)
                {
                    if (!WorldGen.InWorld(x, y))
                        continue;
                    Tile t = Main.tile[x, y];
                    if (t.TileType < TileLoader.TileCount)
                        continue;
                    ModContent.GetInstance<DoorGuard>().Mod.Logger.Warn($"Porte ({i}, {j}) dir {direction} : tuile ({x}, {y}) de type {t.TileType} invalide (porte {before}, ouverte {open}), réparée.");
                    if (open >= 0 && open < TileLoader.TileCount)
                        t.TileType = (ushort)open;
                    else
                    {
                        t.TileType = 0;
                        t.HasTile = false;
                    }
                }
        }
    }
}
