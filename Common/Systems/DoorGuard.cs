using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Systems
{
    /// <summary>
    /// [technique] Crash du 08/12 (taming du Wall of Flesh) : une porte qui s'ouvre toute seule devant le joueur a laissé
    /// des tuiles d'un type inexistant. Ensuite, tout ce qui lit le type de ces tuiles plante (fusion des tuiles de
    /// Calamity, carte, dégâts des tuiles, dessin), jusqu'au crash. WorldGen.OpenDoor relit le type de la porte ouverte
    /// APRÈS avoir cassé les tuiles voisines : si la porte a disparu entre-temps, il pose le type 65535. Après chaque
    /// ouverture, on remet le type de porte ouverte attendu (ou on retire la tuile) et on écrit les détails dans le journal.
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

        // L'exception part de l'intérieur de OpenDoor (TileFrame des tuiles posées) : réparé même dans ce cas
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
