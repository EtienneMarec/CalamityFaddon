using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Content.NPCs.Umbrus;
using CalamityMod;
using CalamityMod.Tiles.Abyss;
using CalamityMod.Tiles.Astral;
using CalamityMod.Tiles.Crags;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.World
{
    /// <summary>
    /// Ores that the wiki makes the world generate when a boss is defeated (or from the start). One line per ore: when, where, in which
    /// blocks, how many veins ([choix]: the pages give no number). Checked every second, so that a world where the boss is
    /// already defeated receives its ore too; Taming counts, since it sets the same flags.
    /// Wiki: Victide Ore.txt, Catastrophe Clay Ore.txt, Verdantium Ore.txt, Life Ore.txt, Elemental Ore.txt, Bloodstone Ore.txt,
    /// Angelinite Ore.txt, Debris Ore.txt, Haunted Ore.txt, Shadowspec Ore.txt, Arsenic Ore.txt, Silicon Ore.txt, Meld Ore.txt
    /// </summary>
    public class WikiOres : ModSystem
    {
        /// <param name="Name">Class name of the wiki material.</param>
        /// <param name="Place">Key of the place in the chat message; null = silent (there from the start).</param>
        /// <param name="Hosts">Blocks that the ore replaces.</param>
        /// <param name="Area">Tiles where veins are tried.</param>
        /// <param name="Where">Extra condition on the center of the vein.</param>
        /// <param name="Veins">Number of veins in a small world (4200 blocks wide).</param>
        public record Ore(string Name, string Place, Func<bool> When, Func<int[]> Hosts, Func<Rectangle> Area, Func<int, int, bool> Where,
            int Veins, int MinRadius, int MaxRadius);

        private static int[] Dungeon() => new int[] { TileID.BlueDungeonBrick, TileID.GreenDungeonBrick, TileID.PinkDungeonBrick };
        private static int[] Ash() => new int[] { TileID.Ash };
        private static Rectangle Layers(double top, double bottom) =>
            new(50, (int)top, Main.maxTilesX - 100, (int)(bottom - top));
        private static Rectangle Underworld() => Layers(Main.UnderworldLayer + 10, Main.maxTilesY - 20);
        private static Rectangle Underground() => Layers(Main.worldSurface, Main.UnderworldLayer);
        private static bool OceanSide(int x) => x < 380 || x > Main.maxTilesX - 380;

        public static readonly Ore[] All =
        {
            new("ArsenicOre", null, () => true, Dungeon, Underground, null, 60, 1, 2),
            new("SiliconOre", null, () => true,
                () => new int[] { TileID.Sand, TileID.HardenedSand, TileID.Sandstone, TileID.ShellPile, ModContent.TileType<SulphurousSand>(),
                    ModContent.TileType<SulphurousSandstone>(), ModContent.TileType<HardenedSulphurousSandstone>() },
                () => Layers(Main.worldSurface * 0.5, Main.rockLayer),
                (x, y) => OceanSide(x) || Main.tile[x, y].TileType >= TileID.Count, 60, 1, 2),
            new("Grimesand", "Islands", () => WorldGen.shadowOrbSmashed,
                () => new int[] { TileID.Cloud, TileID.RainCloud, TileID.SnowCloud, TileID.Dirt, TileID.Stone, TileID.Sand },
                () => Layers(50, Main.worldSurface * 0.6), (x, y) => Near(x, y, 30, TileID.Cloud), 40, 2, 4),
            new("VictideOre", "Desert", () => DownedBossSystem.downedDesertScourge,
                () => new int[] { TileID.Sand, TileID.HardenedSand, TileID.Sandstone, TileID.Ebonsand, TileID.CorruptHardenedSand, TileID.CorruptSandstone,
                    TileID.Crimsand, TileID.CrimsonHardenedSand, TileID.CrimsonSandstone, TileID.Pearlsand, TileID.HallowHardenedSand, TileID.HallowSandstone },
                () => Layers(Main.worldSurface * 0.5, Main.UnderworldLayer), (x, y) => !OceanSide(x), 120, 2, 3),
            new("CatastropheClayOre", "Crag", () => DownedBossSystem.downedCalamitasClone,
                () => new[] { ModContent.TileType<BrimstoneSlag>(), ModContent.TileType<ScorchedRemains>() },
                () => Layers(Main.UnderworldLayer - 50, Main.maxTilesY - 20), null, 90, 2, 3),
            new("VerdantiumOre", "Jungle", () => NPC.downedFishron,
                () => new int[] { TileID.Dirt, TileID.Mud, TileID.Stone, ModContent.TileType<AstralDirt>(), ModContent.TileType<AstralStone>(),
                    Content.Biomes.BaronStraitSystem.Tile("Brinerack") },
                () => Layers(Main.worldSurface * 0.5, Main.UnderworldLayer),
                (x, y) => Main.tile[x, y].TileType == Content.Biomes.BaronStraitSystem.Tile("Brinerack") || Near(x, y, 40, TileID.JungleGrass), 250, 2, 3),
            new("LifeOre", "Cavern", () => DownedBossSystem.downedRavager,
                () => new int[] { TileID.Stone, TileID.Ebonstone, TileID.Crimstone, TileID.Pearlstone, ModContent.TileType<AstralStone>() },
                () => Layers(Main.rockLayer, Main.UnderworldLayer), null, 30, 5, 7),
            new("ElementalOre", "Surface", () => NPC.downedMoonlord, () => new int[] { TileID.Dirt },
                () => Layers(Main.worldSurface * 0.5, Math.Min(420, Main.worldSurface)), null, 200, 1, 2),
            new("BloodstoneOre", "Underworld", () => DownedBossSystem.downedProvidence, Ash, Underworld, null, 150, 2, 3),
            new("AngeliniteOre", "Islands", () => DownedBossSystem.downedProvidence,
                () => new int[] { TileID.Cloud, TileID.RainCloud, TileID.SnowCloud, TileID.Dirt, TileID.Stone },
                () => Layers(50, Main.worldSurface * 0.6), (x, y) => Near(x, y, 30, TileID.Cloud), 40, 2, 3),
            new("DebrisOre", "Underworld", () => DownedBossSystem.downedSignus, Ash, Underworld, null, 150, 2, 3),
            new("HauntedOre", "Dungeon", () => DownedBossSystem.downedPolterghast, Dungeon, Underground, null, 120, 1, 3),
            new("ShadowspecOre", "Underworld", () => UmbrusSystem.Downed, Ash, Underworld, null, 80, 1, 2),
        };

        private const string Meld = "MeldOre";

        /// <summary>Ores already generated in this world.</summary>
        public static readonly HashSet<string> Generated = new();

        /// <summary>The Meld Ore of the current Lunar Events is there.</summary>
        private static bool pillarsDone;

        public static int TileOf(string name) => ModContent.TryFind<ModTile>("CalamityFandom", name + "Tile", out var tile) ? tile.Type : -1;

        // The self-test has no world: tools/showcase/record.py generates the ores in a real one ("ores" in a scene)
        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
        {
            foreach (string name in All.Select(o => o.Name).Append(Meld))
                test.Expect(TileOf(name) > 0, $"{name}: the block that the world generates exists");
        });

        /// <summary>Generates everything now and tells what was placed (tools/showcase).</summary>
        public static IEnumerable<string> GenerateAll()
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            foreach (Ore ore in All)
            {
                clock.Restart();
                int placed = Generate(ore);
                yield return $"{ore.Name}: {placed} blocks in {clock.ElapsedMilliseconds} ms";
            }
            yield return $"{Meld}: {GenerateAround(Main.spawnTileX)} blocks around a pillar";
        }

        public override void SetStaticDefaults()
        {
            foreach (string key in All.Select(o => o.Place).Append("Pillars").Where(p => p != null).Distinct())
                Message(key);
        }

        private static LocalizedText Message(string place) => Language.GetOrRegister("Mods.CalamityFandom.OreGenerated." + place, () => "{0} has formed.");

        public override void ClearWorld()
        {
            Generated.Clear();
            pillarsDone = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Generated.Count > 0)
                tag["wikiOres"] = Generated.ToList();
            if (pillarsDone)
                tag["wikiOresPillars"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Generated.UnionWith(tag.GetList<string>("wikiOres"));
            pillarsDone = tag.GetBool("wikiOresPillars");
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % 60 != 0 || SubworldSystem.AnyActive())
                return;
            // One ore per second at most: no long freeze when an old world receives several
            Ore next = All.FirstOrDefault(o => !Generated.Contains(o.Name) && o.When());
            if (next != null)
            {
                Generated.Add(next.Name);
                if (Generate(next) > 0 && next.Place != null)
                    Announce(next.Name, next.Place);
            }

            // "Generates around the Celestial Pillars": at each Lunar Events
            if (!NPC.LunarApocalypseIsUp)
                pillarsDone = false;
            else if (!pillarsDone)
            {
                var pillars = Main.npc.Where(n => n.active && n.type is NPCID.LunarTowerSolar or NPCID.LunarTowerVortex or NPCID.LunarTowerNebula or NPCID.LunarTowerStardust).ToList();
                if (pillars.Count == 0)
                    return;
                pillarsDone = true;
                if (pillars.Sum(p => GenerateAround(p.Center.ToTileCoordinates().X)) > 0)
                    Announce(Meld, "Pillars");
            }
        }

        private static void Announce(string ore, string place)
        {
            var name = NetworkText.FromKey($"Mods.CalamityFandom.Items.{ore}.DisplayName");
            var color = new Color(50, 255, 130);
            if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Message(place).Key, name), color);
            else
                Main.NewText(Message(place).Format(name.ToString()), color);
        }

        /// <summary>Places the veins of an ore. Returns the number of blocks replaced.</summary>
        public static int Generate(Ore ore)
        {
            int type = TileOf(ore.Name), placed = 0;
            if (type < 0)
                return 0;
            var hosts = ore.Hosts().Where(t => t >= 0).ToHashSet();
            Rectangle area = ore.Area();
            int veins = (int)(ore.Veins * (Main.maxTilesX / 4200f) * (Main.maxTilesY / 1200f));
            // Most tries fall outside a small biome: reading one tile is cheap
            for (int tries = veins * 4000; tries > 0 && veins > 0; tries--)
            {
                int x = area.X + WorldGen.genRand.Next(area.Width), y = area.Y + WorldGen.genRand.Next(area.Height);
                if (!WorldGen.InWorld(x, y, 30) || !Main.tile[x, y].HasTile || !hosts.Contains(Main.tile[x, y].TileType) || ore.Where?.Invoke(x, y) == false)
                    continue;
                placed += Vein(x, y, WorldGen.genRand.Next(ore.MinRadius, ore.MaxRadius + 1), type, hosts);
                veins--;
            }
            return placed;
        }

        /// <summary>[choix] Meld Ore: 14 veins in the first 25 blocks of ground, up to 60 blocks on each side of the pillar.</summary>
        public static int GenerateAround(int center)
        {
            int type = TileOf(Meld), placed = 0;
            var hosts = new HashSet<int> { TileID.Dirt, TileID.Stone, TileID.Mud, TileID.ClayBlock, TileID.Sand, TileID.HardenedSand, TileID.Sandstone, TileID.SnowBlock, TileID.IceBlock,
                TileID.Ebonstone, TileID.Crimstone, TileID.Pearlstone, TileID.Ebonsand, TileID.Crimsand, TileID.Pearlsand, TileID.CorruptIce, TileID.FleshIce, TileID.HallowedIce,
                ModContent.TileType<AstralDirt>(), ModContent.TileType<AstralStone>() };
            for (int vein = 0; vein < 14; vein++)
            {
                int x = center + WorldGen.genRand.Next(-60, 61);
                if (!WorldGen.InWorld(x, 100, 30))
                    continue;
                int y = (int)(Main.worldSurface * 0.4);
                while (y < Main.rockLayer && !WorldGen.SolidTile(x, y))
                    y++;
                placed += Vein(x, y + WorldGen.genRand.Next(3, 25), WorldGen.genRand.Next(2, 4), type, hosts);
            }
            return placed;
        }

        private static int Vein(int x, int y, int radius, int type, HashSet<int> hosts)
        {
            int placed = 0;
            for (int i = x - radius; i <= x + radius; i++)
                for (int j = y - radius; j <= y + radius; j++)
                {
                    if (!WorldGen.InWorld(i, j, 10))
                        continue;
                    Tile tile = Main.tile[i, j];
                    if (!tile.HasTile || !hosts.Contains(tile.TileType)
                        || Vector2.Distance(new Vector2(i, j), new Vector2(x, y)) > radius + WorldGen.genRand.NextFloat(-0.8f, 0.4f))
                        continue;
                    tile.TileType = (ushort)type;
                    placed++;
                }
            if (placed == 0)
                return 0;
            WorldGen.RangeFrame(x - radius - 1, y - radius - 1, x + radius + 1, y + radius + 1);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, x - radius, y - radius, radius * 2 + 1, radius * 2 + 1);
            return placed;
        }

        /// <summary>Is there a block of this type nearby? Reads one tile out of 16.</summary>
        private static bool Near(int x, int y, int distance, int type)
        {
            for (int i = x - distance; i <= x + distance; i += 4)
                for (int j = y - distance; j <= y + distance; j += 4)
                    if (WorldGen.InWorld(i, j) && Main.tile[i, j].HasTile && Main.tile[i, j].TileType == type)
                        return true;
            return false;
        }
    }
}
