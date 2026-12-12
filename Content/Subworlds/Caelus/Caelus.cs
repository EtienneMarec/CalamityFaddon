using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace CalamityFandom.Content.Subworlds.Caelus
{
    /// <summary>
    /// Caelus (addon « Deimos, the Starborn Princess ») : dimension où l'on entre avec le Q.C.S.T.T. Un monde vide (le ciel)
    /// semé de structures flottantes pleines de matériaux et de minerais. Générée une fois, jamais regénérée ; à chaque
    /// entrée, de nouvelles structures apparaissent dans les espaces vides, de nouvelles sortes selon l'avancement.
    /// Gravité du haut de la couche de l'espace ; objets lâchés immobiles ; toucher le bas du monde ou un Magic Mirror
    /// ramène au monde principal. Structures : <see cref="CaelusGen"/> ; apparitions, bord, Q.C.S.T.T. : CaelusRules.cs.
    /// Wiki : Caelus.txt
    /// </summary>
    public class Caelus : Subworld
    {
        public const int W = 2100, H = 900;

        public override int Width => W;
        public override int Height => H;
        public override bool ShouldSave => true;
        public override bool NormalUpdates => true;
        public override List<GenPass> Tasks => new() { new PassLegacy("Caelus", (progress, _) => CaelusGen.Generate(progress)) };

        public static bool Active => SubworldSystem.IsActive<Caelus>();

        public override void CopyMainWorldData() => SubworldProgress.Copy();
        public override void ReadCopiedMainWorldData() => SubworldProgress.Read();
        public override void CopySubworldData() => SubworldProgress.CopyBack();
        public override void ReadCopiedSubworldData() => SubworldProgress.ReadBack();

        /// <summary>« When the subworld is entered various structures will be spawned in empty spaces ».</summary>
        public override void OnLoad()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                CaelusGen.AddStructures(new UnifiedRandom(), CaelusGen.PerEntry);
        }

        /// <summary>« Gravity is the same as the top of the space layer » (facteur 0,25 de Terraria) ; « items ... will
        /// stay in place » : sans gravité.</summary>
        public override float GetGravity(Entity entity) => entity is Item ? 0f : 0.25f;
    }

    /// <summary>Une sorte de structure : poids, condition d'avancement, constructeur (renvoie false s'il n'a rien posé).</summary>
    public record CaelusStructure(string Name, float Weight, Func<bool> Unlocked, Func<Point, UnifiedRandom, bool> Build);

    public static class CaelusGen
    {
        // [choix] Nombre de structures : 140 à la création, 10 de plus à chaque entrée (si la place le permet)
        public const int Initial = 140, PerEntry = 10;

        /// <summary>Tuile posée par l'objet du wiki de ce nom (-1 s'il n'existe pas en jeu).</summary>
        public static int TileOf(string name)
        {
            int item = WikiRecipes.ResolveItem(name);
            return item > 0 ? ContentSamples.ItemsByType[item].createTile : -1;
        }

        public static int WallOf(string name)
        {
            int item = WikiRecipes.ResolveItem(name);
            return item > 0 ? ContentSamples.ItemsByType[item].createWall : -1;
        }

        public static void Generate(GenerationProgress progress)
        {
            progress.Message = "Scattering Caelus";
            // Tout le monde est « au-dessus de la surface » : plein jour, pas de fond de grotte
            Main.worldSurface = Caelus.H - 20;
            Main.rockLayer = Caelus.H - 10;
            for (int x = 0; x < Caelus.W; x++)
                for (int y = 0; y < Caelus.H; y++)
                    Main.tile[x, y].ClearEverything();
            // Île d'arrivée : nuage au centre, en haut
            int sx = Caelus.W / 2, sy = 160;
            CloudIsland(new Point(sx, sy), WorldGen.genRand, 26, 7, false);
            Main.spawnTileX = sx;
            Main.spawnTileY = sy - 7;
            while (Main.spawnTileY < sy + 7 && !Main.tile[sx, Main.spawnTileY].HasTile)
                Main.spawnTileY++;
            AddStructures(WorldGen.genRand, Initial);
        }

        /// <summary>Pose jusqu'à <paramref name="count"/> structures débloquées dans des espaces vides.</summary>
        public static int AddStructures(UnifiedRandom rand, int count)
        {
            var kinds = Kinds.Where(k => k.Unlocked()).ToList();
            float total = kinds.Sum(k => k.Weight);
            int placed = 0;
            for (int attempt = 0; attempt < count * 25 && placed < count; attempt++)
            {
                float roll = rand.NextFloat(total);
                CaelusStructure kind = kinds[^1];
                foreach (var k in kinds)
                {
                    if ((roll -= k.Weight) <= 0f)
                    {
                        kind = k;
                        break;
                    }
                }
                var at = new Point(rand.Next(90, Caelus.W - 90), rand.Next(90, Caelus.H - 110));
                if (!Empty(at.X - 50, at.Y - 35, 100, 70))
                    continue;
                try
                {
                    if (kind.Build(at, rand))
                        placed++;
                }
                catch (Exception e)
                {
                    ModContent.GetInstance<CalamityFandom>().Logger.Warn("Caelus : structure " + kind.Name + " en erreur", e);
                }
            }
            if (Main.netMode == NetmodeID.Server && placed > 0)
                Netplay.ResetSections();
            return placed;
        }

        private static bool Empty(int x0, int y0, int w, int h)
        {
            for (int x = x0; x < x0 + w; x += 2)
                for (int y = y0; y < y0 + h; y += 2)
                {
                    if (!WorldGen.InWorld(x, y, 20))
                        return false;
                    Tile t = Main.tile[x, y];
                    if (t.HasTile || t.WallType != 0 || t.LiquidAmount > 0)
                        return false;
                }
            return true;
        }

        // Avancement : drapeaux recopiés du monde principal
        private static bool Always() => true;
        private static bool EvilBoss() => DownedBossSystem.downedHiveMind || DownedBossSystem.downedPerforator;

        /// <summary>
        /// Sortes de structures (page Caelus, « From terrain » et ses conditions). [choix] Les formes, tailles et poids ;
        /// les objets de la liste qui ne sont pas des blocs (essences, Stardust, Darksun Fragment...) sont dans les coffres
        /// des ruines et laboratoires (<see cref="ChestLoot"/>).
        /// </summary>
        public static readonly List<CaelusStructure> Kinds = new()
        {
            new("Asteroid", 5f, Always, (p, r) => Asteroid(p, r)),
            new("Cloud island", 3f, Always, (p, r) => CloudIsland(p, r, r.Next(24, 52), r.Next(6, 11), true)),
            new("Dirt island", 2f, Always, (p, r) => DirtIsland(p, r)),
            new("Ice chunk", 1.5f, Always, (p, r) => Blob(p, r, r.Next(9, 16), "Ice Block", "Ice Wall", null, 0)),
            new("Hellstone chunk", 1f, Always, (p, r) => HellChunk(p, r)),
            new("Gold ruin", 1f, Always, (p, r) => Ruin(p, r, "Gold Brick", "Gold Brick Wall")),
            new("Platinum ruin", 1f, Always, (p, r) => Ruin(p, r, "Platinum Brick", "Platinum Brick Wall")),
            new("Aetherium ruin", 1f, Always, (p, r) => AetheriumRuin(p, r)),
            new("Laboratory", 1.2f, Always, (p, r) => Laboratory(p, r)),
            new("Mana cluster", 1f, Always, (p, r) => Blob(p, r, r.Next(7, 12), "Compressed Mana", null, "Endoplate", 2)),
            new("Water pool", 0.6f, Always, (p, r) => Pool(p, r, LiquidID.Water, "Stone Block")),
            new("Lava pool", 0.4f, Always, (p, r) => Pool(p, r, LiquidID.Lava, "Hellstone")),
            new("Shimmer pool", 0.3f, Always, (p, r) => Pool(p, r, LiquidID.Shimmer, "Aetherium Block")),
            new("Aerialite asteroid", 1.2f, EvilBoss, (p, r) => Asteroid(p, r, "Aerialite Ore")),
            new("Arsenic asteroid", 1f, () => NPC.downedBoss3, (p, r) => Asteroid(p, r, "Arsenic Ore")),
            new("Astral asteroid", 1.2f, () => Main.hardMode, (p, r) => Blob(p, r, r.Next(10, 18), "Astral Stone", null, null, 0, "Astral Ore")),
            new("Hardmode asteroid", 1.5f, () => Main.hardMode, (p, r) => Asteroid(p, r, "Cobalt Ore", "Palladium Ore")),
            new("Cryonic asteroid", 1f, () => DownedBossSystem.downedCryogen, (p, r) => Blob(p, r, r.Next(9, 15), "Ice Block", null, null, 0, "Cryonic Ore")),
            new("Brimstone chunk", 1f, () => NPC.downedMechBossAny, (p, r) => Blob(p, r, r.Next(10, 16), "Brimstone Slag", null, null, 0, "Charred Ore")),
            new("Mech asteroid", 1.2f, () => NPC.downedMechBossAny, (p, r) => Asteroid(p, r, "Mythril Ore", "Orichalcum Ore")),
            new("Two-mech asteroid", 1.2f, () => MechCount() >= 2, (p, r) => Asteroid(p, r, "Adamantite Ore", "Titanium Ore")),
            new("Abyss chunk", 1f, () => NPC.downedGolemBoss, (p, r) => Blob(p, r, r.Next(10, 16), "Abyss Gravel", null, null, 0, "Scoria Ore")),
            new("Life Ore asteroid", 0.8f, () => DownedBossSystem.downedRavager, (p, r) => Asteroid(p, r, "Life Ore")),
            new("Lunar chunk", 1f, () => NPC.downedAncientCultist, (p, r) => LunarChunk(p, r)),
            new("Exodium asteroid", 1f, () => NPC.downedMoonlord, (p, r) => Blob(p, r, r.Next(10, 16), "Stone Block", null, null, 0, "Exodium Cluster", "Luminite")),
        };

        private static int MechCount() => (NPC.downedMechBoss1 ? 1 : 0) + (NPC.downedMechBoss2 ? 1 : 0) + (NPC.downedMechBoss3 ? 1 : 0);

        private static void Set(int x, int y, int tile)
        {
            if (tile < 0 || !WorldGen.InWorld(x, y, 10))
                return;
            Tile t = Main.tile[x, y];
            t.HasTile = true;
            t.TileType = (ushort)tile;
            t.LiquidAmount = 0;
        }

        private static void SetWall(int x, int y, int wall)
        {
            if (wall > 0 && WorldGen.InWorld(x, y, 10))
                Main.tile[x, y].WallType = (ushort)wall;
        }

        private static bool InBlob(int dx, int dy, int rx, int ry, UnifiedRandom r) =>
            dx * dx / (float)(rx * rx) + dy * dy / (float)(ry * ry) <= 1f + r.NextFloat(-0.12f, 0.12f);

        private static void Frame(Point p, int rx, int ry)
        {
            for (int x = p.X - rx - 2; x <= p.X + rx + 2; x++)
                for (int y = p.Y - ry - 2; y <= p.Y + ry + 2; y++)
                    if (WorldGen.InWorld(x, y, 10))
                        WorldGen.SquareTileFrame(x, y, false);
        }

        /// <summary>Bloc rond d'une matière, avec une coquille, un mur derrière et des veines de minerai.</summary>
        private static bool Blob(Point p, UnifiedRandom r, int radius, string block, string wall, string shell, int shellWidth, params string[] ores)
        {
            int tile = TileOf(block);
            if (tile < 0)
                return false;
            int wallType = wall == null ? -1 : WallOf(wall);
            int shellTile = shell == null ? -1 : TileOf(shell);
            int ry = (int)(radius * r.NextFloat(0.6f, 0.9f));
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -ry; dy <= ry; dy++)
                {
                    if (!InBlob(dx, dy, radius, ry, r))
                        continue;
                    bool inner = InBlob(dx, dy, radius - shellWidth, ry - shellWidth, r);
                    Set(p.X + dx, p.Y + dy, shellTile >= 0 && !inner ? shellTile : tile);
                    if (inner)
                        SetWall(p.X + dx, p.Y + dy, wallType);
                }
            Veins(p, r, radius, ry, ores);
            Frame(p, radius, ry);
            return true;
        }

        /// <summary>Veines de minerai dans le bloc (seulement sur des cases déjà pleines).</summary>
        private static void Veins(Point p, UnifiedRandom r, int rx, int ry, string[] ores)
        {
            var tiles = ores.Select(TileOf).Where(t => t >= 0).ToArray();
            if (tiles.Length == 0)
                return;
            int veins = Math.Max(2, rx * ry / 40);
            for (int v = 0; v < veins; v++)
            {
                int ore = tiles[r.Next(tiles.Length)];
                int cx = p.X + r.Next(-rx + 2, rx - 1), cy = p.Y + r.Next(-ry + 1, ry);
                int size = r.Next(2, 4);
                for (int dx = -size; dx <= size; dx++)
                    for (int dy = -size; dy <= size; dy++)
                    {
                        int x = cx + dx, y = cy + dy;
                        if (dx * dx + dy * dy <= size * size && WorldGen.InWorld(x, y, 10) && Main.tile[x, y].HasTile)
                            Main.tile[x, y].TileType = (ushort)ore;
                    }
            }
        }

        private static readonly string[] BaseOres = { "Copper Ore", "Tin Ore", "Iron Ore", "Lead Ore", "Silver Ore", "Tungsten Ore", "Gold Ore",
            "Platinum Ore", "Demonite Ore", "Crimtane Ore", "Meteorite" };
        private static readonly int[] Gems = { TileID.Amethyst, TileID.Topaz, TileID.Sapphire, TileID.Emerald, TileID.Ruby, TileID.Diamond };

        /// <summary>Astéroïde de pierre : minerais de base (ou ceux donnés), gemmes, parfois un Life Crystal dessus.</summary>
        private static bool Asteroid(Point p, UnifiedRandom r, params string[] ores)
        {
            var list = ores.Length > 0 ? ores : Enumerable.Range(0, 3).Select(_ => BaseOres[r.Next(BaseOres.Length)]).ToArray();
            int radius = r.Next(11, 25);
            if (!Blob(p, r, radius, "Stone Block", "Stone Wall", null, 0, list))
                return false;
            for (int g = 0; g < radius / 4; g++)
            {
                int x = p.X + r.Next(-radius / 2, radius / 2), y = p.Y + r.Next(-radius / 3, radius / 3);
                if (Main.tile[x, y].HasTile)
                    Main.tile[x, y].TileType = (ushort)Gems[r.Next(Gems.Length)];
            }
            if (r.NextBool(5))
                WorldGen.AddLifeCrystal(p.X, p.Y - radius - 3);
            return true;
        }

        /// <summary>Île de nuages : Cloud en surface, cœur de Rain Cloud ou de Snow Cloud, mur de nuage, parfois une mare.</summary>
        private static bool CloudIsland(Point p, UnifiedRandom r, int rx, int ry, bool pond)
        {
            int cloud = TileOf("Cloud"), core = TileOf(r.NextBool() ? "Rain Cloud" : "Snow Cloud"), wall = WallOf("Cloud Wall");
            for (int dx = -rx; dx <= rx; dx++)
                for (int dy = 0; dy <= ry; dy++)
                {
                    // Dessus plat, dessous arrondi
                    if (!InBlob(dx, dy, rx, ry, r))
                        continue;
                    bool inner = InBlob(dx, dy, rx - 3, ry - 2, r) && dy > 1;
                    Set(p.X + dx, p.Y + dy, inner ? core : cloud);
                    if (inner)
                        SetWall(p.X + dx, p.Y + dy, wall);
                }
            if (pond && r.NextBool(3))
            {
                int w = rx / 2;
                for (int dx = -w; dx <= w; dx++)
                    for (int dy = 0; dy < 3; dy++)
                    {
                        Tile t = Main.tile[p.X + dx, p.Y + dy];
                        t.HasTile = false;
                        t.LiquidType = LiquidID.Water;
                        t.LiquidAmount = 255;
                    }
            }
            Frame(p, rx, ry);
            return true;
        }

        /// <summary>Île de terre (ou de boue) gazonnée, pierre au fond, quelques minerais.</summary>
        private static bool DirtIsland(Point p, UnifiedRandom r)
        {
            bool mud = r.NextBool(3);
            int soil = TileOf(mud ? "Mud Block" : "Dirt Block"), stone = TileOf("Stone Block");
            int grass = mud ? TileID.JungleGrass : TileID.Grass;
            int rx = r.Next(20, 40), ry = r.Next(9, 16);
            for (int dx = -rx; dx <= rx; dx++)
                for (int dy = 0; dy <= ry; dy++)
                    if (InBlob(dx, dy, rx, ry, r))
                        Set(p.X + dx, p.Y + dy, dy > ry * 2 / 3 ? stone : soil);
            for (int dx = -rx; dx <= rx; dx++)
            {
                int x = p.X + dx;
                for (int y = p.Y - 1; y <= p.Y + ry; y++)
                    if (Main.tile[x, y].HasTile)
                    {
                        if (Main.tile[x, y].TileType == soil)
                            Main.tile[x, y].TileType = (ushort)grass;
                        break;
                    }
            }
            Veins(new Point(p.X, p.Y + ry / 2), r, rx / 2, ry / 3, new[] { BaseOres[r.Next(BaseOres.Length)] });
            Frame(p, rx, ry);
            return true;
        }

        /// <summary>Morceau de Hellstone autour d'une poche de lave.</summary>
        private static bool HellChunk(Point p, UnifiedRandom r)
        {
            int radius = r.Next(8, 13);
            if (!Blob(p, r, radius, "Hellstone", null, null, 0))
                return false;
            for (int dx = -radius / 3; dx <= radius / 3; dx++)
                for (int dy = -radius / 4; dy <= radius / 4; dy++)
                {
                    Tile t = Main.tile[p.X + dx, p.Y + dy];
                    t.HasTile = false;
                    t.LiquidType = LiquidID.Lava;
                    t.LiquidAmount = 255;
                }
            return true;
        }

        /// <summary>Bassin flottant d'un liquide (eau, lave, shimmer) dans une coupe d'un bloc.</summary>
        private static bool Pool(Point p, UnifiedRandom r, int liquid, string block)
        {
            int tile = TileOf(block);
            if (tile < 0)
                tile = TileID.Stone;
            int rx = r.Next(8, 15), depth = r.Next(4, 7);
            for (int dx = -rx; dx <= rx; dx++)
                for (int dy = 0; dy <= depth + 2; dy++)
                {
                    if (!InBlob(dx, dy, rx, depth + 2, r))
                        continue;
                    bool inside = dy < depth && Math.Abs(dx) < rx - 2 && InBlob(dx, dy, rx - 2, depth, r);
                    Tile t = Main.tile[p.X + dx, p.Y + dy];
                    if (inside)
                    {
                        t.HasTile = false;
                        t.LiquidType = liquid;
                        t.LiquidAmount = 255;
                    }
                    else
                        Set(p.X + dx, p.Y + dy, tile);
                }
            Frame(p, rx, depth + 2);
            return true;
        }

        /// <summary>Ruine de briques : salle à moitié effondrée, mur de briques troué, un coffre.</summary>
        private static bool Ruin(Point p, UnifiedRandom r, string brick, string wall)
        {
            int tile = TileOf(brick), wallType = WallOf(wall);
            if (tile < 0)
                return false;
            int w = r.Next(14, 22), h = r.Next(8, 11);
            int x0 = p.X - w / 2, y0 = p.Y - h / 2;
            for (int x = x0; x < x0 + w; x++)
                for (int y = y0; y < y0 + h; y++)
                {
                    bool edge = x == x0 || x == x0 + w - 1 || y == y0 || y == y0 + h - 1;
                    bool floor = y >= y0 + h - 2;
                    if (floor || (edge && r.Next(10) < 7))
                        Set(x, y, tile);
                    else if (r.Next(10) < 7)
                        SetWall(x, y, wallType);
                }
            Chest(x0 + r.Next(2, w - 3), y0 + h - 3, r, 0);
            Frame(p, w / 2 + 1, h / 2 + 1);
            return true;
        }

        /// <summary>Ruine d'Aetherium au-dessus d'un bassin de shimmer.</summary>
        private static bool AetheriumRuin(Point p, UnifiedRandom r)
        {
            if (!Ruin(p, r, "Aetherium Brick", "Aetherium Brick Wall"))
                return false;
            Pool(new Point(p.X, p.Y + 8), r, LiquidID.Shimmer, "Aetherium Block");
            return true;
        }

        /// <summary>Laboratoire de Draedon : panneaux, placage, chevrons de danger, tuyaux, poutres et piliers, un coffre.</summary>
        private static bool Laboratory(Point p, UnifiedRandom r)
        {
            int panels = TileOf("Laboratory Panels"), plating = TileOf("Laboratory Plating"), chevron = TileOf("Hazard Chevron Panels"),
                pipes = TileOf("Laboratory Pipe Plating");
            if (panels < 0 || plating < 0)
                return false;
            int[] walls = { WallOf("Laboratory Panel Wall"), WallOf("Laboratory Plating Wall"), WallOf("Hazard Chevron Wall"),
                WallOf("Laboratory Plate Beam"), WallOf("Laboratory Plate Pillar") };
            int w = r.Next(22, 34), h = r.Next(11, 15);
            int x0 = p.X - w / 2, y0 = p.Y - h / 2;
            for (int x = x0; x < x0 + w; x++)
                for (int y = y0; y < y0 + h; y++)
                {
                    bool edge = x == x0 || x == x0 + w - 1 || y == y0 || y == y0 + h - 1;
                    bool floor = y >= y0 + h - 2;
                    if (floor)
                        Set(x, y, y == y0 + h - 2 && chevron >= 0 && (x / 3) % 2 == 0 ? chevron : plating);
                    else if (edge)
                        Set(x, y, pipes >= 0 && y == y0 ? pipes : panels);
                    else
                    {
                        int wall = (x - x0) % 8 == 0 ? walls[3] : (x - x0) % 8 == 4 ? walls[4] : walls[(y - y0) < 3 ? 2 : 0];
                        SetWall(x, y, wall > 0 ? wall : walls[1]);
                    }
                }
            // Portes : une ouverture de 3 de chaque côté, au ras du sol
            for (int y = y0 + h - 5; y < y0 + h - 2; y++)
            {
                Tile left = Main.tile[x0, y], right = Main.tile[x0 + w - 1, y];
                left.HasTile = false;
                right.HasTile = false;
            }
            // Plaques de métal du wiki sur le toit
            int endo = TileOf("Endoplate");
            if (endo >= 0)
                for (int x = x0 + 2; x < x0 + w - 2; x += r.Next(2, 5))
                    Set(x, y0 - 1, endo);
            Chest(p.X + r.Next(-w / 4, w / 4), y0 + h - 3, r, 1);
            Frame(p, w / 2 + 1, h / 2 + 2);
            return true;
        }

        /// <summary>Blocs de fragments lunaires (après le Lunatic Cultist).</summary>
        private static bool LunarChunk(Point p, UnifiedRandom r)
        {
            string[] blocks = { "Solar Fragment Block", "Nebula Fragment Block", "Stardust Fragment Block", "Vortex Fragment Block" };
            return Blob(p, r, r.Next(7, 12), blocks[r.Next(blocks.Length)], null, null, 0);
        }

        /// <summary>
        /// Butin des coffres (style 0 : ruines, 1 : laboratoires). Les objets de la liste « From terrain » qui ne sont pas des
        /// blocs, chacun à son étape : Mana Crystal, Life Crystal toujours ; essences et Stardust en Hardmode ; Depth Cells,
        /// Lumenyl, Tenebris après Calamitas ; Meld Blob après le Lunatic Cultist ; Bloodstone après Providence ; Darksun
        /// Fragment et Endothermic Energy après le Devourer of Gods.
        /// </summary>
        public static List<(string name, int min, int max, Func<bool> unlocked)> ChestLoot => new()
        {
            ("Mana Crystal", 1, 2, Always),
            ("Life Crystal", 1, 1, Always),
            ("Meteorite Bar", 4, 10, Always),
            ("Fallen Star", 5, 12, Always),
            ("Essence of Sunlight", 3, 8, () => Main.hardMode),
            ("Essence of Chaos", 3, 8, () => Main.hardMode),
            ("Essence of Eleum", 3, 8, () => Main.hardMode),
            ("Stardust", 5, 15, () => Main.hardMode),
            ("Depth Cells", 4, 10, () => DownedBossSystem.downedCalamitasClone),
            ("Lumenyl", 3, 8, () => DownedBossSystem.downedCalamitasClone),
            ("Tenebris", 3, 8, () => DownedBossSystem.downedCalamitasClone),
            ("Meld Blob", 3, 8, () => NPC.downedAncientCultist),
            ("Bloodstone", 4, 10, () => DownedBossSystem.downedProvidence),
            ("Darksun Fragment", 3, 8, () => DownedBossSystem.downedDoG),
            ("Endothermic Energy", 3, 8, () => DownedBossSystem.downedDoG),
        };

        private static void Chest(int x, int y, UnifiedRandom r, int kind)
        {
            // La case sous le coffre doit être pleine : le sol de la salle
            int index = WorldGen.PlaceChest(x, y, TileID.Containers, false, kind == 0 ? 2 : 0);
            if (index < 0)
                return;
            var loot = ChestLoot.Where(l => l.unlocked()).Select(l => (type: WikiRecipes.ResolveItem(l.name), l.min, l.max)).Where(l => l.type > 0).ToList();
            // Les dernières étapes d'abord : elles valent le détour
            int slot = 0;
            foreach (var (type, min, max) in loot.Skip(Math.Max(0, loot.Count - 3)).Concat(loot.OrderBy(_ => r.Next()).Take(2)))
            {
                if (slot >= 5)
                    break;
                Main.chest[index].item[slot].SetDefaults(type);
                Main.chest[index].item[slot].stack = r.Next(min, max + 1);
                slot++;
            }
        }
    }
}
