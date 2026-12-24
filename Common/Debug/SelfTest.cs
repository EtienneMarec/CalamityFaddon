using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Elements;
using CalamityFandom.Common.Modes;
using CalamityFandom.Common.WikiData;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Self-test started by tools/selftest.py (dedicated server, variable CALFANDOM_SELFTEST=1): checks after the
    /// full load (recipes included) that the foundations apply, writes "[SELFTEST] ..." to the console then quits.
    /// Without the variable, does nothing.
    /// </summary>
    public class SelfTest : ModSystem
    {
        public static bool Enabled => Environment.GetEnvironmentVariable("CALFANDOM_SELFTEST") == "1";

        private readonly List<string> failures = new();
        private int passed;

        // Sample of expected renames (tools/glossary.json): (content type, internal name, expected name)
        private static readonly (string kind, string name, string expected)[] NameChecks =
        {
            ("item", "Murasama", "Graydron"),
            ("item", "UelibloomBar", "Tarragon Bar"),
            ("item", "UelibloomBrick", "Uelibloom Brick"),
            ("item", "RogueEmblem", "Spy Emblem"),
            ("item", "PearlShard", "Conquest Fragment"),
            ("buff", "Nightwither", "Moon Burnt"),
            ("npc", "AstrumDeusHead", "Astral Deus"),
            ("npc", "DraconicSwarmer", "Tempest Toddler"),
            ("npc", "RavagerBody", "Meatmetal Sans"),
            ("item", "TheEtomer", "Triboluminescent Etomer"),
            ("item", "MartianDistressRemote", "Martian Distress Beacon"),
            ("item", "StarspawnHelixStaff", "Godspawn Helix Staff"),
            // Lore: name from the "Lore items" page, including when Calamity rewrote it under another name
            ("item", "LoreArchmage", "Cryogen"),
            ("item", "LoreDesertScourge", "The Desert Scourge"),
            ("item", "LoreYharon", "Jungle Dragon, Yharon"),
            ("item", "LoreRavager", "Meatmetal Sans"),
            // Chain of renames (Caustic Edge -> Tainted Blade, True Caustic Edge -> Caustic Edge), group page
            // (Draedon's Logs), tModLoader's default name in 2022 (EutrophicChair -> "Eutrophic Chair")
            ("item", "TrueCausticEdge", "True Caustic Edge"),
            ("item", "TaintedBlade", "Caustic Edge"),
            ("item", "DraedonsLogHell", "Draedon's Log - Hell"),
            ("item", "NavystoneChair", "Eutrophic Chair"),
            ("item", "SightseerSpitterBanner", "Big Sightseer Banner"),
            ("npc", "CrimulanPaladin", "Crimulan Slime God"),
            ("item", "SanguineTangerine", "Hemagrape"),
            ("item", "TaintedCloudberry", "Sambucus Fruit"),
        };

        public override void PostSetupRecipes()
        {
            if (!Enabled)
                return;

            Report($"mode : {FandomMode.Current}");
            CheckNames();
            CheckModes();
            CheckItemStats();
            CheckNPCStats();
            CheckRecipes();
            CheckElements();
            CheckMaterials();
            CheckLoot();
            CheckLegacy();
            CheckDebugItems();
            CheckRecipeConditions();
            CheckShortstrike();
            CheckCrabulonTame();
            CheckTextures();
            foreach (var check in ExtraChecks)
                check(this);

            Report($"{passed} OK, {failures.Count} échec(s)");
            foreach (string f in failures)
                Report("ÉCHEC " + f);
            Report(failures.Count == 0 ? "RESULT PASS" : "RESULT FAIL");
            Environment.Exit(failures.Count == 0 ? 0 : 1);
        }

        /// <summary>
        /// Crabulon's Taming played for real (31/10): dummy player, Crabulon spawned, Yharic Delight eaten through the
        /// game's path (ItemLoader.OnConsumeItem). Counts within 5 s, not after. Everything is restored afterwards.
        /// </summary>
        private void CheckCrabulonTame()
        {
            const string key = "Crabulon";
            int delight = WikiRecipes.ResolveItem("Yharic Delight");
            Expect(delight > 0 && ContentSamples.ItemsByType[delight].consumable, $"Yharic Delight existe et se mange ({delight})");
            if (delight <= 0)
                return;
            Player player = Main.player[0];
            bool wasActive = player.active;
            int oldMyPlayer = Main.myPlayer;
            player.active = true;
            player.dead = false;
            player.position = new Microsoft.Xna.Framework.Vector2(1600f, 1600f);
            // NPC placed by hand: NPC.NewNPC calls the other mods' OnSpawn, which crash without a world (Boss Checklist)
            int crab = Main.maxNPCs - 1;
            Main.npc[crab] = new NPC();
            Main.npc[crab].SetDefaults(ModContent.NPCType<CalamityMod.NPCs.Crabulon.Crabulon>());
            Main.npc[crab].whoAmI = crab;
            Main.npc[crab].active = true;
            Main.npc[crab].Center = new Microsoft.Xna.Framework.Vector2(1800f, 1600f);
            var taming = ModContent.GetInstance<Common.Taming.TamingSystem>();
            bool wasUntamable = Common.Taming.TamingSystem.Untamable.Remove(key);
            try
            {
                taming.PostUpdateNPCs();
                var fight = Common.Taming.TamingSystem.Fights.GetValueOrDefault(key);
                Expect(fight != null && !fight.Harmed, "Taming de Crabulon : combat suivi, pas blessé");
                if (fight == null)
                    return;
                Main.myPlayer = 0;
                ItemLoader.OnConsumeItem(new Item(delight), player);
                Expect(fight.Progress >= 1f, $"Taming de Crabulon : Yharic Delight compté dans les 5 s (progrès {fight.Progress})");
                fight.Progress = 0f;
                fight.Started -= Common.Taming.TamingSystem.CrabulonWindow + 60;
                ItemLoader.OnConsumeItem(new Item(delight), player);
                Expect(fight.Progress == 0f, "Taming de Crabulon : Yharic Delight pas compté après 5 s");
            }
            finally
            {
                Main.myPlayer = oldMyPlayer;
                Main.npc[crab].active = false;
                Common.Taming.TamingSystem.Fights.Remove(key);
                if (wasUntamable)
                    Common.Taming.TamingSystem.Untamable.Add(key);
                player.active = wasActive;
            }
        }

        /// <summary>Checks added by other systems (recipes, elements...).</summary>
        public static readonly List<Action<SelfTest>> ExtraChecks = new();

        /// <summary>Fills a dirt floor across the whole width, places the Bloody Corn Maze, counts its structures and looks for a
        /// path (non-solid tiles) from the big silo's door to the Judgement Hall; clears everything.</summary>
        private static bool CornMazeCheck(out string report)
        {
            double surface = Main.worldSurface;
            int dungeonX = Main.dungeonX, y0 = 300, y1 = 720;
            var sys = Content.Biomes.CornMazeSystem.Instance;
            try
            {
                Main.worldSurface = 450;
                Main.dungeonX = 200;
                for (int x = 40; x < Main.maxTilesX - 40; x++)
                    for (int y = y0; y < y1; y++)
                    {
                        Tile t = Main.tile[x, y];
                        t.HasTile = true;
                        t.TileType = y == y0 ? TileID.Grass : y < 330 ? TileID.Dirt : TileID.Stone;
                    }
                if (!sys.Generate(Main.rand))
                {
                    report = "pas de place";
                    return false;
                }
                int corn = ModContent.TileType<Content.Biomes.BloodCornTile>(), ravager = ModContent.TileType<Content.Biomes.DeactivatedRavagerTile>();
                int stalks = 0, ravagers = 0, hay = 0, iron = 0;
                for (int x = sys.X0 - 5; x <= sys.X1 + 5; x++)
                    for (int y = 150; y < y1; y++)
                    {
                        Tile t = Main.tile[x, y];
                        if (!t.HasTile) continue;
                        if (t.TileType == corn && t.TileFrameY == 0) stalks++;
                        else if (t.TileType == ravager) ravagers++;
                        else if (t.TileType == TileID.HayBlock) hay++;
                        else if (t.TileType == TileID.IronBrick) iron++;
                    }
                int geode = ModContent.Find<ModItem>("CalamityMod/FleshyGeode").Type;
                var chests = Main.chest.Where(c => c != null && (c.x >= sys.X0 - 5 && c.x <= sys.X1 + 5 || sys.Hall.Contains(c.x, c.y))).ToList();
                int hallChests = chests.Count(c => sys.Hall.Contains(c.x, c.y) && c.item[0].type == geode);
                // Path from the door to the Judgement Hall
                var seen = new HashSet<Point>();
                var queue = new Queue<Point>();
                Point start = sys.Door.Center, goal = sys.Hall.Center;
                queue.Enqueue(start);
                seen.Add(start);
                bool reached = false;
                while (queue.Count > 0 && !reached && seen.Count < 400000)
                {
                    Point p = queue.Dequeue();
                    foreach (Point d in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) })
                    {
                        Point n = new(p.X + d.X, p.Y + d.Y);
                        if (seen.Contains(n) || n.X < Math.Min(sys.X0, sys.Hall.X) - 10 || n.X > Math.Max(sys.X1, sys.Hall.Right) + 10 || n.Y < 150 || n.Y >= y1)
                            continue;
                        Tile t = Main.tile[n.X, n.Y];
                        if (t.HasTile && Main.tileSolid[t.TileType] && !Main.tileSolidTop[t.TileType])
                            continue;
                        if (sys.Hall.Contains(n) && n.Y > sys.Hall.Y + 3)
                            reached = true;
                        seen.Add(n);
                        queue.Enqueue(n);
                    }
                }
                Point siloMid = sys.Silo.Center;
                bool guard = sys.Protected(siloMid.X, siloMid.Y) && !sys.Protected(start.X, start.Y) && sys.Door.Intersects(new Rectangle(sys.Silo.X - 1, sys.Silo.Y, sys.Silo.Width + 2, sys.Silo.Height));
                report = $"{sys.X1 - sys.X0 + 1} cases de large, {stalks} Blood Corn, {hay} foin, {iron} briques de fer, {chests.Count} coffres dont "
                    + $"{hallChests} au Judgement Hall [{string.Join(" ", chests.Where(c => c.y > sys.Hall.Y - 5).Select(c => $"{c.x - sys.Hall.X},{c.y - sys.Hall.Y}:{c.item[0].type}"))}], Ravager {ravagers}, porte → Hall {reached}, garde {guard}";
                return stalks > 60 && hay > 0 && iron > 100 && chests.Count >= 5 && hallChests == 4 && ravagers == 1 && reached && guard;
            }
            catch (Exception e)
            {
                report = "en erreur : " + e;
                return false;
            }
            finally
            {
                for (int i = 0; i < Main.chest.Length; i++)
                    if (Main.chest[i] != null && Main.chest[i].y >= 100 && Main.chest[i].y < y1 + 10)
                        Main.chest[i] = null;
                for (int x = 0; x < Main.maxTilesX; x++)
                    for (int y = 100; y < y1 + 10; y++)
                        Main.tile[x, y].ClearEverything();
                sys.ClearWorld();
                Main.worldSurface = surface;
                Main.dungeonX = dungeonX;
            }
        }

        /// <summary>Places an Evil Island in the empty grid, checks its blocks, its door and its locked chest, then clears.</summary>
        private static bool EvilIslandCheck(bool crimson, out string report)
        {
            double surface = Main.worldSurface;
            int chest = -1;
            try
            {
                Main.worldSurface = 600;
                chest = Content.Biomes.EvilIslandSystem.Generate(crimson, Main.rand);
                if (chest < 0)
                {
                    report = (crimson ? "Crimson" : "Corruption") + " : pas de place";
                    return false;
                }
                Chest c = Main.chest[chest];
                int sandType = crimson ? TileID.CrimsonSandstone : TileID.CorruptSandstone, ore = crimson ? TileID.Crimtane : TileID.Demonite;
                int sand = 0, ores = 0, doors = 0, clouds = 0;
                for (int x = c.x - 60; x < c.x + 60; x++)
                    for (int y = c.y - 20; y < c.y + 40; y++)
                    {
                        Tile t = Main.tile[x, y];
                        if (!t.HasTile) continue;
                        if (t.TileType == sandType) sand++;
                        else if (t.TileType == ore) ores++;
                        else if (t.TileType == TileID.ClosedDoor) doors++;
                        else if (t.TileType == TileID.Cloud) clouds++;
                    }
                int weapon = crimson ? ItemID.VampireKnives : ItemID.ScourgeoftheCorruptor;
                bool locked = Chest.IsLocked(c.x, c.y), half = crimson ? c.x > Main.maxTilesX / 2 : c.x < Main.maxTilesX / 2;
                report = $"{(crimson ? "Crimson" : "Corruption")} : {sand} sandstone, {ores} minerai, {clouds} nuages, porte {doors}, coffre verrouillé {locked}, "
                    + $"arme {c.item[0].type == weapon}, bonne moitié {half}";
                return sand > 300 && ores > 0 && clouds > 40 && doors == 3 && locked && c.item[0].type == weapon && half;
            }
            catch (Exception e)
            {
                report = "en erreur : " + e;
                return false;
            }
            finally
            {
                if (chest >= 0)
                {
                    int cx = Main.chest[chest].x, cy = Main.chest[chest].y;
                    Main.chest[chest] = null;
                    for (int x = Math.Max(0, cx - 80); x < Math.Min(Main.maxTilesX, cx + 80); x++)
                        for (int y = Math.Max(0, cy - 40); y < Math.Min(Main.maxTilesY, cy + 60); y++)
                            Main.tile[x, y].ClearEverything();
                }
                Main.worldSurface = surface;
            }
        }

        /// <summary>Fills a strip of Jungle mud and grass, places the Plagued Jungle and Tarragon Remains patches on it,
        /// counts their blocks, then clears everything.</summary>
        private static bool JunglePatchCheck(out string report)
        {
            double surface = Main.worldSurface, rock = Main.rockLayer;
            int x1 = Math.Min(Main.maxTilesX - 100, 2600), y0 = 100, y1 = Math.Min(Main.maxTilesY - 100, 1300);
            try
            {
                Main.worldSurface = 300;
                Main.rockLayer = 500;
                for (int x = 100; x < x1; x++)
                    for (int y = y0; y < y1; y++)
                    {
                        Tile t = Main.tile[x, y];
                        t.HasTile = true;
                        // A few blocks of other kinds (14/12): stone, mossy stone, clay, sand, silt, ore
                        t.TileType = y % 7 == 0 ? TileID.JungleGrass : (x + y) % 11 == 0 ? TileID.Stone : (x + 2 * y) % 23 == 0 ? TileID.GreenMoss
                            : (3 * x + y) % 13 == 0 ? TileID.ClayBlock : x % 17 == 0 ? TileID.Sand : y % 19 == 0 ? TileID.Silt
                            : (x * 7 + y * 3) % 29 == 0 ? TileID.Chlorophyte : TileID.Mud;
                    }
                int Count(params string[] names)
                {
                    var types = names.Select(Content.Subworlds.Caelus.CaelusGen.TileOf).Where(t => t >= 0).ToHashSet();
                    int n = 0;
                    for (int x = 100; x < x1; x++)
                        for (int y = y0; y < y1; y++)
                            if (Main.tile[x, y].HasTile && types.Contains(Main.tile[x, y].TileType))
                                n++;
                    return n;
                }
                int plagued = ModContent.GetInstance<Content.Biomes.PlaguedJungleSystem>().Generate();
                int plaguedTiles = Count("Plagued Mud", "Plagued Grass");
                var plaguedBlocks = new[] { "Plagued Stone", "Overgrown Plagued Stone", "Plagued Clay", "Plagued Sand", "Plagued Silt", "Sporezol" }
                    .ToDictionary(n => n, n => Count(n));
                int tarra = ModContent.GetInstance<Content.Biomes.TarragonRemainsSystem>().Generate();
                int tarraTiles = Count("Tarraground"), ore = Count("Tarragon Ore");
                report = $"Plagued Jungle {plagued} cases changées ({plaguedTiles} boue et herbe, "
                    + string.Join(", ", plaguedBlocks.Select(kv => $"{kv.Value} {kv.Key}"))
                    + $"), Tarragon Remains {tarra} ({tarraTiles} Tarraground, {ore} Tarragon Ore)";
                return plaguedTiles > 1000 && plaguedBlocks.Values.All(n => n > 0) && tarraTiles > 300 && ore > 0;
            }
            catch (Exception e)
            {
                report = "en erreur : " + e;
                return false;
            }
            finally
            {
                for (int x = 0; x < x1 + 60; x++)
                    for (int y = 0; y < y1 + 60; y++)
                        Main.tile[x, y].ClearEverything();
                Main.worldSurface = surface;
                Main.rockLayer = rock;
            }
        }

        /// <summary>Generates The Exosphere in Main.tile, counts platforms and Aeroplate, then builds a 4 × 5 frame of Rusted
        /// Pipes and checks that its inside (and only that) is recognized as a portal; clears everything.</summary>
        /// <summary>Luminous Altar tiles found by the Caelus check (6 expected).</summary>
        private static int caelusAltar = -1;

        /// <summary>Hallow and Astral sanctuaries (14/12): strip of stone (and Pearlstone) at the bottom of the world, both
        /// sanctuaries placed, chests and effigies, then everything is cleared.</summary>
        private static bool ShrinesCheck(out string report)
        {
            double rock = Main.rockLayer;
            int y0 = Main.maxTilesY - 330, y1 = Main.maxTilesY - 240;
            try
            {
                Main.rockLayer = y0;
                for (int x = 100; x < Main.maxTilesX - 100; x++)
                    for (int y = y0 - 5; y < y1; y++)
                    {
                        Tile t = Main.tile[x, y];
                        t.HasTile = true;
                        t.TileType = x > Main.maxTilesX / 2 && x < Main.maxTilesX / 2 + 300 ? TileID.Pearlstone : TileID.Stone;
                    }
                bool hallow = Content.Biomes.HardmodeShrines.Place(true, out Point h), astral = Content.Biomes.HardmodeShrines.Place(false, out Point a);
                bool Effigy(Point p, int item) => Main.chest.Any(c => c != null && c.x >= p.X && c.x < p.X + 15 && c.y >= p.Y && c.y < p.Y + 9
                    && c.item[0].type == item);
                bool hallowChest = Effigy(h, ModContent.ItemType<Content.Tiles.Furniture.HallowEffigy>());
                bool astralChest = Effigy(a, ModContent.ItemType<Content.Tiles.Furniture.AstralEffigy>());
                bool inPearl = Main.tile[h.X, h.Y].TileType == TileID.CrystalBlock && h.X > Main.maxTilesX / 2 - 20 && h.X < Main.maxTilesX / 2 + 300;
                report = $"Hallow {hallow} (coffre et effigie {hallowChest}, dans la Pearlstone {inPearl}), Astral {astral} (coffre et effigie {astralChest})";
                return hallow && astral && hallowChest && astralChest && inPearl;
            }
            catch (Exception e)
            {
                report = "en erreur : " + e;
                return false;
            }
            finally
            {
                for (int i = 0; i < Main.chest.Length; i++)
                    if (Main.chest[i] != null && Main.chest[i].y >= y0 - 5 && Main.chest[i].y < y1)
                        Main.chest[i] = null;
                for (int x = 100; x < Main.maxTilesX - 100; x++)
                    for (int y = y0 - 5; y < y1; y++)
                        Main.tile[x, y].ClearEverything();
                Main.rockLayer = rock;
            }
        }

        /// <summary>Dragon's Aerie (14/12): islands, arrival cave with its portal, bridge, forest, ruins, arena.</summary>
        private static bool AerieCheck(out string report)
        {
            const int W = Content.Subworlds.DragonsAerie.DragonsAerie.W, H = Content.Subworlds.DragonsAerie.DragonsAerie.H;
            double surface = Main.worldSurface, rock = Main.rockLayer;
            int sx = Main.spawnTileX, sy = Main.spawnTileY;
            try
            {
                Content.Subworlds.DragonsAerie.DragonsAerie.Generate(new Terraria.WorldBuilding.GenerationProgress());
                int dirtType = Content.Subworlds.Caelus.CaelusGen.TileOf("Auric Dirt"), oreType = Content.Subworlds.Caelus.CaelusGen.TileOf("Auric Ore");
                int gateType = ModContent.TileType<Content.Subworlds.DragonsAerie.AerieGatewayTile>();
                int dirt = 0, grass = 0, ore = 0, gold = 0, platforms = 0, trees = 0, gate = 0, graves = 0;
                for (int x = 0; x < W; x++)
                    for (int y = 0; y < H; y++)
                    {
                        Tile t = Main.tile[x, y];
                        if (!t.HasTile) continue;
                        if (t.TileType == dirtType) dirt++;
                        else if (t.TileType == TileID.Grass) grass++;
                        else if (t.TileType == oreType) ore++;
                        else if (t.TileType == TileID.GoldBrick) gold++;
                        else if (t.TileType == TileID.Platforms) platforms++;
                        else if (t.TileType == TileID.Trees) trees++;
                        else if (t.TileType == gateType) gate++;
                        else if (t.TileType == TileID.Tombstones) graves++;
                    }
                // Preview (1 pixel = 2 × 2 tiles, island strip): tModLoader/aerie_preview.ppm
                using (var f = new System.IO.FileStream(System.IO.Path.Combine(Main.SavePath, "aerie_preview.ppm"), System.IO.FileMode.Create))
                {
                    const int top = 300, bottom = 520;
                    byte[] header = System.Text.Encoding.ASCII.GetBytes($"P6 {W / 2} {(bottom - top) / 2} 255\n");
                    f.Write(header, 0, header.Length);
                    for (int y = top; y < bottom; y += 2)
                        for (int x = 0; x < W; x += 2)
                        {
                            Tile t = Main.tile[x, y];
                            Color c = t.HasTile ? (t.TileType == TileID.Grass ? new Color(60, 180, 60) : t.TileType == TileID.GoldBrick ? new Color(230, 180, 60)
                                    : t.TileType == TileID.Trees ? new Color(120, 80, 40) : t.TileType == oreType ? new Color(255, 230, 120)
                                    : t.TileType == TileID.Platforms ? new Color(200, 140, 90) : t.TileType == gateType ? new Color(255, 90, 30) : new Color(140, 90, 50))
                                : t.WallType > 0 ? new Color(50, 40, 35) : new Color(120, 170, 230);
                            f.WriteByte(c.R); f.WriteByte(c.G); f.WriteByte(c.B);
                        }
                }
                Tile floor = Main.tile[Main.spawnTileX, Main.spawnTileY], above = Main.tile[Main.spawnTileX, Main.spawnTileY - 2];
                bool arrival = floor.HasTile && Main.tileSolid[floor.TileType] && !above.HasTile;
                report = $"{dirt} Auric Dirt, {grass} herbe, {ore} Auric Ore, {gold} briques d'or, {platforms} planches du pont, {trees} cases d'arbre, "
                    + $"portail {gate}/24, Grave of Light {graves > 0}, arrivée {arrival}";
                return dirt > 20000 && grass > 600 && ore > 0 && gold > 500 && platforms > 100 && trees > 0 && gate == 24 && graves > 0 && arrival;
            }
            catch (Exception e)
            {
                report = "en erreur : " + e;
                return false;
            }
            finally
            {
                for (int x = 0; x < W; x++)
                    for (int y = 0; y < H; y++)
                        Main.tile[x, y].ClearEverything();
                Main.worldSurface = surface;
                Main.rockLayer = rock;
                Main.spawnTileX = sx;
                Main.spawnTileY = sy;
            }
        }

        private static bool ExosphereCheck(out string report)
        {
            const int W = Content.Subworlds.Exosphere.TheExosphere.W, H = Content.Subworlds.Exosphere.TheExosphere.H;
            double surface = Main.worldSurface, rock = Main.rockLayer;
            int sx = Main.spawnTileX, sy = Main.spawnTileY;
            try
            {
                Content.Subworlds.Exosphere.TheExosphere.Generate(new Terraria.WorldBuilding.GenerationProgress());
                int platform = ModContent.Find<ModTile>("CalamityMod/ExoPlatformTile").Type, aero = Content.Subworlds.Caelus.CaelusGen.TileOf("Aeroplate");
                int platforms = 0, aeroplate = 0, scoria = 0, scoriaType = Content.Subworlds.Caelus.CaelusGen.TileOf("Scoria Ore");
                for (int x = 0; x < W; x++)
                    for (int y = 0; y < H; y++)
                    {
                        Tile t = Main.tile[x, y];
                        if (!t.HasTile) continue;
                        if (t.TileType == platform) platforms++;
                        else if (t.TileType == aero) aeroplate++;
                        else if (t.TileType == scoriaType) scoria++;
                    }
                bool spawnOnPlatform = Main.tile[Main.spawnTileX, Main.spawnTileY].TileType == platform;
                // Portal frame (and an incomplete frame next to it)
                int pipes = ModContent.Find<ModTile>("CalamityMod/RustedPipes").Type;
                void FrameAt(int x0, int y0, bool complete)
                {
                    for (int dx = 0; dx < 4; dx++)
                        for (int dy = 0; dy < 5; dy++)
                            if ((dx == 0 || dx == 3 || dy == 0 || dy == 4) && (complete || dy != 0 || dx != 1))
                            {
                                Tile t = Main.tile[x0 + dx, y0 + dy];
                                t.HasTile = true;
                                t.TileType = (ushort)pipes;
                            }
                }
                FrameAt(100, 400, true);
                FrameAt(120, 400, false);
                bool portal = Content.Subworlds.Exosphere.ExospherePortal.InPortal(101, 403) && Content.Subworlds.Exosphere.ExospherePortal.InPortal(102, 401)
                    && !Content.Subworlds.Exosphere.ExospherePortal.InPortal(104, 402) && !Content.Subworlds.Exosphere.ExospherePortal.InPortal(121, 402);
                report = $"{platforms} Exo Platforms, {aeroplate} Aeroplate, {scoria} Scoria Ore, arrivée sur une plateforme {spawnOnPlatform}, portail reconnu {portal}";
                return platforms > 7000 && aeroplate > 0 && scoria > 0 && spawnOnPlatform && portal;
            }
            catch (Exception e)
            {
                report = "en erreur : " + e;
                return false;
            }
            finally
            {
                for (int x = 0; x < W; x++)
                    for (int y = 0; y < H; y++)
                        Main.tile[x, y].ClearEverything();
                Main.worldSurface = surface;
                Main.rockLayer = rock;
                Main.spawnTileX = sx;
                Main.spawnTileY = sy;
            }
        }

        /// <summary>Generates Caelus in Main.tile (like The Void), counts blocks, chests and liquids, writes a preview
        /// tModLoader/caelus_preview.ppm, then clears everything.</summary>
        private static bool CaelusGenCheck(out string report)
        {
            // Medium world: 4200 wide, 90% of 1200 high
            const int W = 4200, H = 1080;
            double surface = Main.worldSurface, rock = Main.rockLayer;
            int sx = Main.spawnTileX, sy = Main.spawnTileY, maxY = Main.maxTilesY;
            try
            {
                if (Main.tile.Width < W || Main.tile.Height < H)
                {
                    report = "non testée (grille trop petite)";
                    return true;
                }
                Main.maxTilesY = H;
                var watch = System.Diagnostics.Stopwatch.StartNew();
                Content.Subworlds.Caelus.CaelusGen.Generate(new Terraria.WorldBuilding.GenerationProgress(), W, H);
                int more = Content.Subworlds.Caelus.CaelusGen.AddStructures(new Terraria.Utilities.UnifiedRandom(1), 10);
                // Entering Hardmode: orbs (blocks of material) are added
                bool hardMode = Main.hardMode;
                Main.hardMode = true;
                int hm = Content.Subworlds.Caelus.CaelusGen.AddStructures(new Terraria.Utilities.UnifiedRandom(2), 60);
                Main.hardMode = hardMode;
                long ms = watch.ElapsedMilliseconds;
                int solid = 0, liquid = 0, hearts = 0, aether = 0, lab = 0, materials = 0, cloudsHigh = 0, shimmer = 0, altar = 0;
                int altarType = ModContent.TileType<Content.NPCs.Olistene.LuminousAltarTile>();
                int plating = Content.Subworlds.Caelus.CaelusGen.TileOf("Laboratory Plating"), cloud = Content.Subworlds.Caelus.CaelusGen.TileOf("Cloud");
                var materialTypes = Content.Subworlds.Caelus.CaelusMaterialTile.Materials.Select(m => Content.Subworlds.Caelus.CaelusMaterialTile.TypeOf(m.name)).ToHashSet();
                var kinds = new HashSet<int>();
                for (int x = 0; x < W; x++)
                    for (int y = 0; y < H; y++)
                    {
                        Tile t = Main.tile[x, y];
                        if (t.LiquidAmount > 0) { liquid++; if (t.LiquidType == LiquidID.Shimmer) shimmer++; }
                        if (!t.HasTile) continue;
                        solid++;
                        kinds.Add(t.TileType);
                        if (t.TileType == TileID.Heart) hearts++;
                        else if (t.TileType == TileID.ShimmerBrick) aether++;
                        else if (t.TileType == plating) lab++;
                        else if (materialTypes.Contains(t.TileType)) materials++;
                        else if (t.TileType == cloud && y < H * 0.85f) cloudsHigh++;
                        else if (t.TileType == altarType) altar++;
                    }
                caelusAltar = altar;
                int chests = Main.chest.Count(c => c != null && c.x < W && c.y < H);
                int locked = Content.Subworlds.Caelus.CaelusSecurity.Pending.Count;
                bool spawnFloor = Main.tile[Main.spawnTileX, Main.spawnTileY + 1].HasTile && !Main.tile[Main.spawnTileX, Main.spawnTileY].HasTile;
                using (var f = new System.IO.FileStream(System.IO.Path.Combine(Main.SavePath, "caelus_preview.ppm"), System.IO.FileMode.Create))
                {
                    byte[] header = System.Text.Encoding.ASCII.GetBytes($"P6 {W / 4} {H / 4} 255\n");
                    f.Write(header, 0, header.Length);
                    for (int y = 0; y < H; y += 4)
                        for (int x = 0; x < W; x += 4)
                        {
                            Tile t = Main.tile[x, y];
                            Color c = t.HasTile ? Main.hslToRgb(t.TileType * 0.137f % 1f, 0.55f, 0.55f)
                                : t.LiquidAmount > 0 ? new Color(40, 80, 200) : t.WallType > 0 ? new Color(50, 50, 60) : new Color(12, 14, 30);
                            f.WriteByte(c.R); f.WriteByte(c.G); f.WriteByte(c.B);
                        }
                }
                report = $"en {ms} ms : {solid} blocs de {kinds.Count} sortes, {liquid} cases de liquide ({shimmer} shimmer), {hearts / 4} Life Crystals, "
                    + $"{aether} Aetherium Brick, {lab} placage de labo, {chests} coffres dont {locked} Security Chests verrouillés, {materials} blocs de "
                    + $"matériau, {cloudsHigh} nuages au-dessus de 15 %, +{more} structures à l'entrée (+{hm} en Hardmode), sol d'arrivée {spawnFloor}";
                // No boss defeated: 1 open chest and 5 locked ones; no cloud high up
                return solid > 60000 && hearts >= 4 && aether > 50 && shimmer > 100 && lab > 300 && chests == 6 && locked == 5
                    && materials > 0 && cloudsHigh == 0 && more > 0 && spawnFloor && altar == 6;
            }
            catch (Exception e)
            {
                report = "en erreur : " + e;
                return false;
            }
            finally
            {
                for (int x = 0; x < W; x++)
                    for (int y = 0; y < H; y++)
                        Main.tile[x, y].ClearEverything();
                for (int i = 0; i < Main.maxChests; i++)
                    Main.chest[i] = null;
                Content.Subworlds.Caelus.CaelusSecurity.Pending.Clear();
                Main.maxTilesY = maxY;
                Main.worldSurface = surface;
                Main.rockLayer = rock;
                Main.spawnTileX = sx;
                Main.spawnTileY = sy;
            }
        }

        /// <summary>Generates The Void in Main.tile (the test server has no world; the grid is allocated at the maximum
        /// size), checks that a free path links the arrival to the Nest, counts the zones, then clears everything.</summary>
        private static bool VoidGenCheck(out string report)
        {
            const int W = Content.Subworlds.TheVoid.TheVoid.W, H = Content.Subworlds.TheVoid.TheVoid.H;
            double surface = Main.worldSurface, rock = Main.rockLayer;
            int sx = Main.spawnTileX, sy = Main.spawnTileY;
            try
            {
                if (Main.tile.Width < W || Main.tile.Height < H)
                {
                    report = "non testée (grille trop petite)";
                    return true;
                }
                var watch = System.Diagnostics.Stopwatch.StartNew();
                Content.Subworlds.TheVoid.VoidGen.Generate(new Terraria.WorldBuilding.GenerationProgress());
                long ms = watch.ElapsedMilliseconds;
                int entrance = ModContent.TileType<Content.Subworlds.TheVoid.CaveEntranceTile>(), moss = ModContent.TileType<Content.Subworlds.TheVoid.PaleMossTile>();
                int water = 0, sand = 0, mossCount = 0, entranceCount = 0;
                for (int x = 0; x < W; x++)
                    for (int y = 0; y < H; y++)
                    {
                        Tile t = Main.tile[x, y];
                        if (t.LiquidAmount > 0 && t.LiquidType == LiquidID.Water) water++;
                        if (t.HasTile && t.TileType == TileID.Sand) sand++;
                        if (t.HasTile && t.TileType == moss) mossCount++;
                        if (t.HasTile && t.TileType == entrance) entranceCount++;
                    }
                int chests = Main.chest.Count(c => c != null && c.x < W && c.y < H);
                // Preview (1 pixel = 2 × 2 tiles): tModLoader/void_preview.ppm, converted by python if needed
                using (var f = new System.IO.FileStream(System.IO.Path.Combine(Main.SavePath, "void_preview.ppm"), System.IO.FileMode.Create))
                {
                    byte[] header = System.Text.Encoding.ASCII.GetBytes($"P6 {W / 2} {H / 2} 255\n");
                    f.Write(header, 0, header.Length);
                    for (int y = 0; y < H; y += 2)
                        for (int x = 0; x < W; x += 2)
                        {
                            Tile t = Main.tile[x, y];
                            (byte r, byte g, byte b) c = !t.HasTile ? (t.LiquidAmount > 0 ? ((byte)30, (byte)60, (byte)160) : ((byte)10, (byte)10, (byte)14))
                                : t.TileType == moss ? ((byte)150, (byte)170, (byte)120) : t.TileType == entrance ? ((byte)255, (byte)0, (byte)255)
                                : t.TileType == TileID.Sand ? ((byte)200, (byte)180, (byte)100) : t.TileType == TileID.GrayBrick ? ((byte)200, (byte)60, (byte)60)
                                : ((byte)110, (byte)104, (byte)100);
                            f.WriteByte(c.r); f.WriteByte(c.g); f.WriteByte(c.b);
                        }
                }
                // Free path from the arrival to the Nest (width 1, liquids included)
                var seen = new bool[W, H];
                var queue = new Queue<Microsoft.Xna.Framework.Point>();
                queue.Enqueue(new Microsoft.Xna.Framework.Point(Main.spawnTileX, Main.spawnTileY - 1));
                bool nest = false;
                int reached = 0, deepest = 0;
                while (queue.Count > 0 && !nest)
                {
                    var q = queue.Dequeue();
                    if (q.X < 1 || q.Y < 1 || q.X >= W - 1 || q.Y >= H - 1 || seen[q.X, q.Y])
                        continue;
                    Tile t = Main.tile[q.X, q.Y];
                    if (t.HasTile && Main.tileSolid[t.TileType])
                        continue;
                    seen[q.X, q.Y] = true;
                    reached++;
                    deepest = Math.Max(deepest, q.Y);
                    nest = q.Y >= Content.Subworlds.TheVoid.TheVoid.NestTop + 20 && Math.Abs(q.X - W / 2) < 40;
                    queue.Enqueue(new Microsoft.Xna.Framework.Point(q.X + 1, q.Y)); queue.Enqueue(new Microsoft.Xna.Framework.Point(q.X - 1, q.Y));
                    queue.Enqueue(new Microsoft.Xna.Framework.Point(q.X, q.Y + 1)); queue.Enqueue(new Microsoft.Xna.Framework.Point(q.X, q.Y - 1));
                }
                report = $"en {ms} ms : Nest atteint {nest}, {reached} cases parcourues (jusqu'à la ligne {deepest}), Cave Entrance {entranceCount}/16, eau {water}, sable {sand}, Pale Moss {mossCount}, coffres {chests}";
                return nest && entranceCount == 16 && water > 10000 && sand > 100 && mossCount > 1000 && chests > 0;
            }
            catch (Exception e)
            {
                report = "en erreur : " + e;
                return false;
            }
            finally
            {
                for (int x = 0; x < W; x++)
                    for (int y = 0; y < H; y++)
                        Main.tile[x, y].ClearEverything();
                for (int i = 0; i < Main.maxChests; i++)
                    Main.chest[i] = null;
                Main.worldSurface = surface;
                Main.rockLayer = rock;
                Main.spawnTileX = sx;
                Main.spawnTileY = sy;
            }
        }

        /// <summary>The reports in reports/ describe the default mode (Calamity++): nothing is written in the other modes.</summary>
        private static string ReportsFolder => FandomMode.Current == FandomAccuracy.CalamityPlus
            ? Environment.GetEnvironmentVariable("CALFANDOM_REPORTS") : null;

        private void CheckModes()
        {
            bool full = FandomMode.IsFull;
            // Extreme gap validated by the user: in all modes
            int scourge = ModContent.TryFind("CalamityMod/DesertScourgeHead", out ModNPC scourgeHead) ? ContentSamples.NpcsByNetId[scourgeHead.Type].lifeMax : 0;
            Expect(WikiStats.LifeByDifficulty.ContainsKey("GreatSandShark") == Config.FandomMode.IsFull, "vie par difficulté : Full Fandom seulement");
            Expect(scourge == 350000, $"Desert Scourge: 350,000 life in all modes ({scourge})");
            // Value that is only Calamity 2.0.1.005's: Full Fandom only
            WikiStats.Items.TryGetValue("Starfleet", out var starfleet);
            Expect((starfleet?.Damage == 68) == full, $"Starfleet à 68 dégâts (valeur 2022, Full seulement) : {starfleet?.Damage}");
            // Elements: every effect on each hit in Full (and Minimal, without balancing), chance in Calamity++
            float coldChance = ElementData.ProcChance[(int)Element.Cold];
            Expect(FandomMode.IsPlus ? coldChance == 0.15f : coldChance == 1f, $"chance de l'effet Cold : {coldChance}");
            // Ravager = Meatmetal Sans: 23 hits to kill it, in all modes
            if (ModContent.TryFind<ModNPC>("CalamityMod", "RavagerBody", out var ravager))
                Expect(ContentSamples.NpcsByNetId[ravager.Type].lifeMax == Common.NPCs.MeatmetalSans.HitsToKill,
                    $"vie de Meatmetal Sans : {ContentSamples.NpcsByNetId[ravager.Type].lifeMax}");
            Expect((FullFandomHiding.HiddenItems.Count > 400) == full, $"objets masqués : {FullFandomHiding.HiddenItems.Count}");
            // Old content: hidden if cited nowhere (The Old Reaper), kept if cited in text (Acidwood Wall)
            if (ModContent.TryFind<ModItem>("CalamityMod", "TheOldReaper", out var reaper))
                Expect(FullFandomHiding.HiddenItems.Contains(reaper.Type) == full, "The Old Reaper masqué en Full Fandom seulement");
            // Lore missing from the "Lore items" page: hidden in Full Fandom; lore cited under "X (Lore)": resolved
            if (ModContent.TryFind<ModItem>("CalamityMod", "LoreSignus", out var signusLore))
                Expect(FullFandomHiding.HiddenItems.Contains(signusLore.Type) == full, "lore de Signus masqué en Full Fandom seulement");
            if (ModContent.TryFind<ModItem>("CalamityMod", "LoreArchmage", out var cryogenLore))
            {
                Expect(!FullFandomHiding.HiddenItems.Contains(cryogenLore.Type), "lore de Cryogen jamais masqué");
                Expect(WikiRecipes.ResolveItem("Cryogen (Lore)") == cryogenLore.Type, "« Cryogen (Lore) » -> LoreArchmage");
            }
            if (ModContent.TryFind<ModItem>("CalamityMod", "LoreOldDuke", out var dukeLore))
                Expect(WikiRecipes.ResolveItem("Old Duke (Lore)") == dukeLore.Type, "« Old Duke (Lore) » -> LoreOldDuke");
            if (ModContent.TryFind<ModItem>("CalamityMod", "AcidwoodWallItem", out var acidWall))
                Expect(!FullFandomHiding.HiddenItems.Contains(acidWall.Type), "Acidwood Wall jamais masqué (cité dans un changelog)");
            if (full)
            {
                var leaks = Main.recipe.Take(Recipe.numRecipes)
                    .Where(r => !r.Disabled && FullFandomHiding.HiddenItems.Contains(r.createItem.type))
                    .Select(r => Lang.GetItemNameValue(r.createItem.type)).Distinct().ToList();
                Expect(leaks.Count == 0, $"recettes actives d'objets masqués : {string.Join(", ", leaks)}");
                Expect(WikiRecipes.DisabledNotOnWiki > 0 && WikiRecipes.Kept == 0, $"recettes hors wiki désactivées : {WikiRecipes.DisabledNotOnWiki}");
                Report($"full fandom : {FullFandomHiding.HiddenItems.Count} objets et {FullFandomHiding.HiddenNPCs.Count} PNJ masqués, "
                    + $"{FullFandomHiding.DisabledRecipes} recettes et {FullFandomHiding.RemovedDrops} règles de butin retirées ; "
                    + $"{WikiRecipes.DisabledNotOnWiki} recettes hors wiki désactivées, {WikiLoot.RemovedNotOnWiki} drops hors wiki retirés");
            }
            else
                Expect(WikiRecipes.DisabledNotOnWiki == 0 && WikiLoot.RemovedNotOnWiki == 0, "rien n'est retiré hors du mode Full");
        }

        /// <summary>
        /// Textures of all the mod's content (19/11): the server does not load images, a misplaced texture only
        /// crashes in game ("Expected resource not found", e.g. InventorsBag). The files are checked in the .tmod files.
        /// </summary>
        private void CheckTextures()
        {
            var missing = new List<string>();
            void Check(string owner, string path)
            {
                if (string.IsNullOrEmpty(path) || path.StartsWith("Terraria/"))
                    return;
                int slash = path.IndexOf('/');
                bool found = slash > 0 && ModLoader.TryGetMod(path[..slash], out Mod mod)
                    && (mod.FileExists(path[(slash + 1)..] + ".rawimg") || mod.FileExists(path[(slash + 1)..] + ".png"));
                if (!found)
                    missing.Add($"{owner} -> {path}");
            }
            foreach (var item in ModContent.GetContent<ModItem>().Where(c => c.Mod == Mod))
            {
                Check(item.FullName, item.Texture);
                foreach (var attr in item.GetType().GetCustomAttributes(typeof(AutoloadEquip), true).Cast<AutoloadEquip>())
                    foreach (EquipType equip in attr.equipTypes)
                        Check(item.FullName, item.Texture + "_" + equip);
            }
            foreach (var c in ModContent.GetContent<ModProjectile>().Where(c => c.Mod == Mod))
                Check(c.FullName, c.Texture);
            foreach (var c in ModContent.GetContent<ModNPC>().Where(c => c.Mod == Mod))
            {
                Check(c.FullName, c.Texture);
                if (c.GetType().GetCustomAttributes(typeof(AutoloadBossHead), true).Length > 0)
                    Check(c.FullName, c.BossHeadTexture);
            }
            foreach (var c in ModContent.GetContent<ModBuff>().Where(c => c.Mod == Mod))
                Check(c.FullName, c.Texture);
            foreach (var c in ModContent.GetContent<ModTile>().Where(c => c.Mod == Mod))
                Check(c.FullName, c.Texture);
            foreach (var c in ModContent.GetContent<ModWall>().Where(c => c.Mod == Mod))
                Check(c.FullName, c.Texture);
            Expect(missing.Count == 0, $"textures introuvables ({missing.Count}) : {string.Join(" ; ", missing.Take(40))}");
        }

        public void Expect(bool condition, string description)
        {
            if (condition)
                passed++;
            else
                failures.Add(description);
        }

        private static void Report(string line)
        {
            Console.WriteLine("[SELFTEST] " + line);
            ModContent.GetInstance<CalamityFandom>().Logger.Info("[SELFTEST] " + line);
        }

        private void CheckNames()
        {
            foreach (var (kind, name, expected) in NameChecks)
            {
                string actual = kind switch
                {
                    "item" => ModContent.TryFind<ModItem>("CalamityMod", name, out var i) ? Lang.GetItemNameValue(i.Type) : null,
                    "buff" => ModContent.TryFind<ModBuff>("CalamityMod", name, out var b) ? Lang.GetBuffName(b.Type) : null,
                    "npc" => ModContent.TryFind<ModNPC>("CalamityMod", name, out var n) ? Lang.GetNPCNameValue(n.Type) : null,
                    _ => null,
                };
                Expect(actual == expected, $"nom {kind} {name} : attendu « {expected} », obtenu « {actual} »");
            }
            string rogue = Language.GetTextValue("Mods.CalamityMod.DamageClasses.RogueDamageClass.DisplayName");
            Expect(rogue == "spy damage", $"classe rogue : « {rogue} »");
        }

        private void CheckItemStats()
        {
            foreach (var (name, stats) in WikiStats.Items)
            {
                if (!ModContent.TryFind<ModItem>("CalamityMod", name, out var modItem))
                {
                    failures.Add($"objet {name} introuvable dans Calamity");
                    continue;
                }
                Item item = ContentSamples.ItemsByType[modItem.Type];
                string where = $"objet {name}";
                if (stats.Damage is int d) Expect(item.damage == d, $"{where} damage {item.damage} != {d}");
                if (stats.UseAnimation is int u) Expect(item.useAnimation == u, $"{where} useAnimation {item.useAnimation} != {u}");
                if (stats.KnockBack is float k) Expect(Math.Abs(item.knockBack - k) < 0.001f, $"{where} knockBack {item.knockBack} != {k}");
                if (stats.Crit is int c) Expect(item.crit == c, $"{where} crit {item.crit} != {c}");
                if (stats.ShootSpeed is float s) Expect(Math.Abs(item.shootSpeed - s) < 0.001f, $"{where} shootSpeed {item.shootSpeed} != {s}");
                if (stats.Mana is int m) Expect(item.mana == m, $"{where} mana {item.mana} != {m}");
                if (stats.Defense is int def) Expect(item.defense == def, $"{where} defense {item.defense} != {def}");
                if (stats.Rare is int r) Expect(item.rare == WikiStats.ResolveRarity(r), $"{where} rare {item.rare} != {r}");
                if (stats.Value is int v) Expect(item.value == v, $"{where} value {item.value} != {v}");
            }
        }

        private void CheckRecipes()
        {
            foreach (var (result, wanted) in WikiRecipes.Applied)
            {
                // Every wiki recipe must exist as is (recipes missing from the wiki are kept)
                var actual = Main.recipe.Take(Recipe.numRecipes)
                    .Where(r => r.createItem.type == result && !r.Disabled)
                    .Select(WikiRecipes.Signature).ToHashSet();
                foreach (var w in wanted)
                    Expect(actual.Contains(WikiRecipes.Signature(w)), $"recette de {Lang.GetItemNameValue(result)} absente ({w.Page})");
            }
            // Terraria items (31/10): wiki recipes added or replacing in all modes, old ones
            // kept in Calamity++ case by case (Balance/recipes.json), base recipes never removed
            var recipes = Main.recipe.Take(Recipe.numRecipes).Where(r => !r.Disabled).ToList();
            bool Has(int result, int ingredient, int stack) =>
                recipes.Any(r => r.createItem.type == result && r.requiredItem.Any(i => i.type == ingredient && i.stack == stack));
            Expect(recipes.Any(r => r.createItem.type == ItemID.FeralClaws && r.requiredItem.Any(i => i.type == ItemID.Silk)),
                "Feral Claws : recette du wiki ajoutée (10 Silk)");
            Expect(recipes.Any(r => r.createItem.type == ItemID.Glass && r.requiredItem.Any(i => i.type == ItemID.SandBlock)),
                "Glass : la recette en sable reste (celle du wiki en Astral Clay s'ajoute)");
            Expect(Has(ItemID.AngelWings, ItemID.SoulofLight, 25) && !Has(ItemID.AngelWings, ItemID.SoulofLight, 15),
                "Angel Wings : 25 Soul of Light (wiki) au lieu de 15");
            Expect(Has(ItemID.CloudinaBottle, ItemID.Cloud, 30) == FandomMode.IsPlus && Has(ItemID.CloudinaBottle, ItemID.FallenStar, 50),
                "Cloud in a Bottle : recette du wiki ; ancienne gardée en Calamity++ seulement");
            Expect(WikiRecipes.VanillaApplied.Count >= 100 && (WikiRecipes.VanillaKeptOld.Count > 0) == FandomMode.IsPlus,
                $"objets de Terraria : {WikiRecipes.VanillaApplied.Count} recettes du wiki, {WikiRecipes.VanillaKeptOld.Count} anciennes gardées");
            string reports = ReportsFolder;
            if (!string.IsNullOrEmpty(reports))
                WikiRecipes.WriteReport(reports);
            Report($"recettes : {WikiRecipes.Applied.Count} objets changés, {WikiRecipes.Edited} modifiées, {WikiRecipes.Created} créées, "
                + $"{WikiRecipes.Kept} conservées hors wiki, {WikiRecipes.Unchanged} identiques, {WikiRecipes.ShimmerSet} shimmer, {WikiRecipes.Missing.Count} noms introuvables");
        }

        private void CheckElements()
        {
            Element[] ElementsOf(string mod, string name) =>
                ModContent.TryFind<ModItem>(mod, name, out var i) && ElementData.ItemElements.TryGetValue(i.Type, out var e) ? e : Array.Empty<Element>();

            var graydron = ElementsOf("CalamityMod", "Murasama");
            Expect(graydron.SequenceEqual(new[] { Element.Slash, Element.Machine }), $"éléments de Graydron : {string.Join(",", graydron)}");
            var zwei = ElementsOf("CalamityFandom", "Zweihandromeda");
            Expect(zwei.SequenceEqual(new[] { Element.Dark, Element.Magic, Element.Stab }), $"éléments de Zweihandromeda : {string.Join(",", zwei)}");

            for (int e = 0; e < ElementInfo.Count; e++)
            {
                bool hasStatus = ElementInfo.Effects[e] != null;
                Expect((ElementData.StatusBuffs[e] >= 0) == hasStatus, $"statut de l'élément {(Element)e} : buff {ElementData.StatusBuffs[e]}");
            }

            // Aero Slime: resistant to Poison/Holy, vulnerable to Fire/Dark
            if (ModContent.TryFind<ModNPC>("CalamityMod", "AeroSlime", out var slime))
            {
                Expect(ElementData.Multiplier(new[] { Element.Fire }, slime.Type) == 2f, "Aero Slime vulnérable au feu");
                Expect(ElementData.Multiplier(new[] { Element.Poison }, slime.Type) == 0.5f, "Aero Slime résistant au poison");
                Expect(ElementData.Multiplier(new[] { Element.Fire, Element.Poison }, slime.Type) == 1f, "Aero Slime feu + poison = neutre");
                Expect(NPCID.Sets.SpecificDebuffImmunity[slime.Type][ModContent.BuffType<Envenomed>()] == true, "Aero Slime immunisé contre Envenomed");
                Expect(NPCID.Sets.SpecificDebuffImmunity[slime.Type][ModContent.BuffType<Ablaze>()] != true, "Aero Slime sensible à Ablaze");
            }
            else
                Expect(false, "Aero Slime introuvable");

            Expect(ElementData.ItemElements.Count > 600, $"objets avec éléments : {ElementData.ItemElements.Count}");
            // Metabolic Converter (31/10): findable; in The Inventors' bag only since 07/12 (no longer in
            // Crabulon's, which replaced it while waiting for this boss)
            int converter = WikiRecipes.ResolveItem("Metabolic Converter");
            Expect(converter > 0 && ItemLoader.GetItem(converter)?.Mod == Mod, "Metabolic Converter créé");
            if (ModContent.TryFind<ModItem>("CalamityMod", "CrabulonBag", out var crabBag))
            {
                var crabRates = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForItemID(crabBag.Type))
                    r.ReportDroprates(crabRates, new DropRateInfoChainFeed(1f));
                Expect(!crabRates.Any(r => r.itemId == converter), "le sac de Crabulon ne contient plus le Metabolic Converter");
            }
            {
                var bagRates = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForItemID(ModContent.ItemType<Content.NPCs.Inventors.InventorsBag>()))
                    r.ReportDroprates(bagRates, new DropRateInfoChainFeed(1f));
                Expect(bagRates.Any(r => r.itemId == converter), "le sac de The Inventors contient le Metabolic Converter");
                // 08/12: one weapon among the page's 5 (Screwdriver and Fusion Array added), 20% each, no WikiLoot duplicate
                foreach (int weapon in new[] { ModContent.ItemType<CalamityMod.Items.Weapons.Melee.WulfrumScrewdriver>(),
                    ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.WulfrumBlunderbuss>(),
                    ModContent.ItemType<CalamityMod.Items.Weapons.Magic.WulfrumProsthesis>(),
                    ModContent.ItemType<Content.Items.Weapons.Summon.WulfrumFusionArray>(),
                    ModContent.ItemType<Content.Items.Weapons.Rogue.WulfrumShockCutter>() })
                {
                    var rates = bagRates.Where(r => r.itemId == weapon).ToList();
                    Expect(rates.Count == 1 && Math.Abs(rates[0].dropRate - 0.2f) < 0.01f,
                        $"sac de The Inventors : {Lang.GetItemNameValue(weapon)} une fois, 20 % ({rates.Count} entrée(s))");
                }
            }
            // Taming (31/10): 42 bosses with their method, NPCs resolved, method projectiles found
            var tames = Common.Taming.TamingSystem.Entries;
            Expect(Common.Taming.TamingSystem.EaterDistinctFoods == FandomMode.IsPlus, "Taming de l'Eater of Worlds : 3 aliments différents en Calamity++ seulement");
            Expect(Common.Taming.TamingSystem.CrabulonWindow == 300 && Common.Taming.TamingSystem.HungaryDelight == FandomMode.IsPlus,
                "Taming de Crabulon : 5 s ; Yharic Delight du Traveling Merchant en Calamity++ seulement");
            // Taming difficulty (31/10): Calamity++ harder, Full Fandom and Minimal as on the page
            bool plus = FandomMode.IsPlus;
            Expect(Common.Taming.TamingSystem.Get("The Destroyer").Goal == (plus ? 8 : 5) && Common.Taming.TamingSystem.Get("Skeletron").Goal == (plus ? 3 : 1)
                && Common.Taming.TamingSystem.Get("Crabulon").Calm == (plus ? 3600 : 0) && Common.Taming.TamingSystem.TaxGap == (plus ? 60 : 0)
                && Common.Taming.TamingBees.Goal == (plus ? 40 : 100) && Common.Taming.TamingBees.HiveOnly == plus,
                "Taming : difficulté de Calamity++ (Destroyer 8, Skeletron 3 mini-jeux, calme de Crabulon, taxes espacées)");
            // Feedback of 08/12: calm periods of the Inventors (60 s) and Skeletron (30 s), Brain without mats in two, both Blight
            // Slimes in Calamity++; the Guide comes back at night (private Terraria method called through reflection)
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.Inventors.InventorsDiamondRing.Key).Calm == (plus ? 3600 : 0)
                && Common.Taming.TamingSystem.Get("Skeletron").Calm == (plus ? 1800 : 0) && Common.Taming.TamingSystem.ChessMateInTwo == 0
                && Common.Taming.TamingSystem.SlimeGodBothBlights == plus
                && Common.Taming.TamingSystem.WrestlePull == (plus ? 2 : 1) && Common.Taming.TamingSystem.WrestleZone == (plus ? 0.075f : 0.1f)
                && Common.Taming.TamingSystem.WrestleMaxSpeed == (plus ? 1.82f : 2f),
                "Taming : calmes des Inventors et de Skeletron, Brain en mats en un, Blight Slimes, bras de fer (08/12)");
            // Sanguine Shimmer (14/12): max HP price tiers (the page's table)
            {
                int b1 = 0, b2 = 20, b3 = 100, b4 = 360, b5 = 500;
                long r1 = Common.Shimmer.SanguinePlayer.Pay(ItemID.GoldCoin, 100, ref b1);
                long r2 = Common.Shimmer.SanguinePlayer.Pay(ItemID.PlatinumCoin, 1, ref b2);
                long r3 = Common.Shimmer.SanguinePlayer.Pay(ModContent.Find<ModItem>("CalamityFandom/CosmiliteCoin").Type, 3, ref b3);
                long r4 = Common.Shimmer.SanguinePlayer.Pay(ModContent.Find<ModItem>("CalamityFandom/Klepticoin").Type, 5, ref b4);
                long r5 = Common.Shimmer.SanguinePlayer.Pay(ItemID.PlatinumCoin, 99, ref b5);
                Expect(b1 == 20 && r1 == 0 && b2 == 22 && r2 == 0 && b3 == 103 && r3 == 0 && b4 == 365 && b5 == 500 && r5 == 99000000,
                    $"Sanguine Shimmer : PV max des pièces ({b1}, {b2}, {b3}, {b4}, {b5})");
            }
            // Rusty Medallion (14/12): put back in the rusty chest holding the Scion's Curio (fake chest, then cleared)
            if (ModContent.TryFind("CalamityMod", "RustyChestTile", out ModTile rustyTile) && ModContent.TryFind("CalamityMod", "ScionsCurio", out ModItem curioItem))
            {
                int slot = Array.FindIndex(Main.chest, c => c == null);
                Tile chestTile = Main.tile[300, 300];
                chestTile.HasTile = true;
                chestTile.TileType = rustyTile.Type;
                Main.chest[slot] = new Chest { x = 300, y = 300 };
                for (int i = 0; i < Main.chest[slot].item.Length; i++)
                    Main.chest[slot].item[i] = new Item();
                Main.chest[slot].item[0] = new Item(curioItem.Type);
                int filled = Content.Legacy.Projectiles.Rogue.RustyMedallionChest.Fill();
                bool medallion = Main.chest[slot].item[1].type == ModContent.ItemType<Content.Legacy.Items.Accessories.RustyMedallion>();
                Main.chest[slot] = null;
                chestTile.ClearEverything();
                Expect(filled == 1 && medallion, "Rusty Medallion dans le coffre rouillé du Scion's Curio");
            }
            // Abyssal Flames (14/12): Supreme Calamitas' projectiles found
            Expect(new[] { "BrimstoneBarrage", "BrimstoneHellblast", "SCalBrimstoneFireblast", "SCalBrimstoneGigablast", "BrimstoneMonster" }
                .All(n => ModContent.TryFind("CalamityMod", n, out ModProjectile _)), "Abyssal Flames : tirs de Supreme Calamitas trouvés");
            // Escape Rope (14/12): item cited without a page, Calamity++ only, recipe outside Full Fandom
            int rope = ModContent.ItemType<Content.Items.CalamityPlus.EscapeRope>();
            bool ropeRecipe = Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == rope);
            Expect(WikiRecipes.ResolveItem("Escape Rope") == rope && Common.Modes.FullFandomHiding.PlusOnlyItems.Contains(rope) && ropeRecipe == !FandomMode.IsFull,
                $"Escape Rope : Calamity++ seulement, recette {ropeRecipe}");
            // Secret names (14/12): Calamity items and tiles used
            Expect(new[] { "Exoblade", "HeavenlyGale", "MagnomalyCannon", "Photoviscerator", "Celestus", "Supernova", "VividClarity", "SubsumingVortex",
                    "CosmicImmaterializer", "AuricTeslaHeadMagic", "AuricTeslaBodyArmor", "AuricTeslaCuisses", "AuricBar" }.All(n => ModContent.TryFind("CalamityMod", n, out ModItem _))
                && ModContent.TryFind("CalamityMod", "AuricOre", out ModTile _) && ModContent.TryFind("CalamityMod", "AeroSlime", out ModNPC _),
                "Noms secrets : objets de Calamity trouvés (Jharim, YuH, Dron)");
            // Aetherial Guardian, Olistene (14/12): wiki name, infobox loot, Taming, altar placed in Caelus
            int olistene = ModContent.NPCType<Content.NPCs.Olistene.Olistene>();
            bool olisteneLoot = Main.ItemDropsDB.GetRulesForNPCID(olistene, false).Count > 0;
            Expect(WikiNames.FindNPCs("Aetherial Guardian, Olistene").Contains(olistene) && olisteneLoot
                && Common.Taming.TamingSystem.Get(Content.NPCs.Olistene.Olistene.TamingKey) != null,
                $"Olistene : nom résolu, butin {olisteneLoot}, Taming");
            // Mechanical Horde (14/12): enemies and bosses of each wave found (the page's table)
            int[] hordeEnemies = { 3, 4, 5, 5, 7, 6, 7, 6, 4, 0 }, hordeBosses = { 0, 2, 1, 2, 1, 1, 1, 1, 1, 4 };
            string hordeFound = string.Join(" ", Enumerable.Range(1, 10).Select(w =>
                $"{w}:{Common.Events.MechanicalHorde.WaveEnemies(w).Length}/{Common.Events.MechanicalHorde.WaveBoss(w).Length}"));
            Expect(Enumerable.Range(1, 10).All(w => Common.Events.MechanicalHorde.WaveEnemies(w).Length == hordeEnemies[w - 1]
                    && Common.Events.MechanicalHorde.WaveBoss(w).Length == hordeBosses[w - 1]),
                "Mechanical Horde : ennemis/boss par vague " + hordeFound);
            // The user's chess pieces (14/12): 6 pieces in blue and in pink
            int chessPieces = new[] { "Pawn", "Knight", "Bishop", "Rook", "Queen", "King" }
                .Sum(n => (Mod.FileExists("Assets/Chess/" + n + "_B.rawimg") ? 1 : 0) + (Mod.FileExists("Assets/Chess/" + n + "_P.rawimg") ? 1 : 0));
            // (the server does not load textures: files of the .tmod, PNGs converted to .rawimg)
            Expect(chessPieces == 12, $"Holographic Chessboard : {chessPieces}/12 sprites de pièces");
            // Feedback of 13/12: Twins at the cursor (Calamity++ 40 s, 3 s of respite, first eye enraged), calm periods of Cryogen and
            // Pyrogen (60 s), Slime Gun and Sparkle Slime Balloons craftable outside Full Fandom only
            bool slimeGun = Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ItemID.SlimeGun);
            bool balloons = Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ItemID.GelBalloon);
            Expect(Common.Taming.TamingSystem.Get("The Twins").Goal == (plus ? 2400 : 3600)
                && Common.Taming.TamingSystem.TwinsResetTicks == (plus ? 180 : 60) && Common.Taming.TamingSystem.TwinsEnrage == plus
                && Common.Taming.TamingSystem.Get("Cryogen").Calm == (plus ? 3600 : 0) && Common.Taming.TamingSystem.Get("Pyrogen").Calm == (plus ? 3600 : 0)
                && slimeGun == !FandomMode.IsFull && balloons == !FandomMode.IsFull,
                $"Taming (13/12) : Twins, calmes de Cryogen et Pyrogen, recettes Slime Gun {slimeGun} / Sparkle Slime Balloon {balloons} (hors Full Fandom)");
            // Fate (Wall of Flesh Taming, 08/12): Rage reduction from 35% to 60%, loot of the tamed wall
            Expect(System.Math.Abs(Content.Items.Taming.FatePlayer.RageDR(0.35f) - 0.35f) < 0.001f
                && System.Math.Abs(Content.Items.Taming.FatePlayer.RageDR(1.10f) - 0.60f) < 0.001f
                && Main.ItemDropsDB.GetRulesForNPCID(NPCID.WallofFlesh, false).OfType<LeadingConditionRule>()
                    .Any(r => r.ChainedRules.Any(c => c.RuleToChain is CommonDrop d && d.itemId == ModContent.ItemType<Content.Items.Taming.Fate>())),
                "Fate : Rage 35-60 % de réduction, lâché par le Wall of Flesh apprivoisé");
            // Bloated Gel (King Slime Taming, 09/12): loot of the tamed king, spectators' team 6, boss NPC
            static NPC Fake(int type) { var n = new NPC(); n.SetDefaults(type); n.active = true; n.whoAmI = Main.maxNPCs - 1; return n; }
            Expect(Main.ItemDropsDB.GetRulesForNPCID(NPCID.KingSlime, false).OfType<LeadingConditionRule>()
                    .Any(r => r.ChainedRules.Any(c => c.RuleToChain is CommonDrop d && d.itemId == ModContent.ItemType<Content.Items.Taming.BloatedGel>()))
                && Main.teamColor.Length == Content.Items.Taming.SpectatorSystem.Team + 1
                && Content.Items.Taming.SpectatorSystem.IsBossNPC(Fake(NPCID.KingSlime))
                && Content.Items.Taming.SpectatorSystem.IsBossNPC(Fake(NPCID.SkeletronHead))
                && !Content.Items.Taming.SpectatorSystem.IsBossNPC(Fake(NPCID.BlueSlime))
                && !Content.Items.Taming.SpectatorSystem.IsBossNPC(Fake(NPCID.Pumpking))
                && !Content.Items.Taming.SpectatorSystem.IsBossNPC(Fake(NPCID.DD2Betsy)),
                "Bloated Gel : lâchée par King Slime apprivoisé, équipe 6, boss reconnus (pas les ennemis ni les événements)");
            // Feedback of 11/12: a slime born from King Slime does not prolong the fight (otherwise the holder's state stayed frozen)
            // Feedback of 13/12: a boss only keeps the fight going near a living fighter (player 0 lent for the test)
            NPC child = Fake(NPCID.BlueSlime);
            child.GetGlobalNPC<Content.Items.Taming.SpectatorNPC>().FromBoss = true;
            NPC king = Fake(NPCID.KingSlime);
            // [technique] Fresh player (the server's player 0, created before mods load, has no ModPlayer)
            Player saved = Main.player[0];
            Player fighter = new Player { whoAmI = 0 };
            bool alone = Content.Items.Taming.SpectatorSystem.IsFightNPC(king), near, far, childFight;
            try
            {
                Main.player[0] = fighter;
                fighter.active = true;
                fighter.dead = false;
                fighter.Center = king.Center + new Vector2(800f, 0f);
                near = Content.Items.Taming.SpectatorSystem.IsFightNPC(king);
                childFight = Content.Items.Taming.SpectatorSystem.IsFightNPC(child);
                fighter.Center = king.Center + new Vector2(Content.Items.Taming.SpectatorSystem.EngageRange + 500f, 0f);
                far = Content.Items.Taming.SpectatorSystem.IsFightNPC(king);
            }
            finally
            {
                Main.player[0] = saved;
            }
            Expect(!childFight && near && !far && !alone,
                $"Bloated Gel : nés d'un boss hors combat {!childFight}, boss près d'un combattant {near}, loin {!far}, sans joueur {!alone}");
            // Heaven's Crown (09/12): item cited without a page (Calamity++ only), loot of the Heavenly Ogsculite
            int crown = ModContent.ItemType<Content.Items.CalamityPlus.HeavensCrown>();
            Expect(WikiRecipes.ResolveItem("Heaven's Crown") == crown && Common.Modes.FullFandomHiding.PlusOnlyItems.Contains(crown)
                && Common.Modes.FullFandomHiding.HiddenItems.Contains(crown) == FandomMode.IsFull,
                "Heaven's Crown : résolue par son nom, Calamity++ seulement");
            // Invented blocks marked "old content" (11/12): made anyway; Skylac Crystal in the Crystalfish's loot
            int skylacCrystal = WikiRecipes.ResolveItem("Skylac Crystal");
            var fishRates = new List<DropRateInfo>();
            foreach (int t in WikiNames.FindNPCs("Illuminal Crystalfish"))
                foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(t, false))
                    r.ReportDroprates(fishRates, new DropRateInfoChainFeed(1f));
            Expect(skylacCrystal > 0 && WikiRecipes.ResolveItem("Darksand") > 0 && WikiRecipes.ResolveItem("Reinforced Acidplate") > 0
                && WikiRecipes.ResolveItem("Reinforced Noctiplate") > 0
                && fishRates.Any(r => r.itemId == skylacCrystal),
                "Skylac Crystal, Darksand, Reinforced Acidplate/Noctiplate créés ; Skylac Crystal lâchée par l'Illuminal Crystalfish");
            // Tables and workbenches of Tales of the Aquatic (11/12): 32 furniture pieces, 24 with a recipe (wiki for Bronze, [choix] otherwise)
            var ctotaRecipes = Content.Tiles.Furniture.CTotAFurniture.Sets
                .SelectMany(set => new[] { set + " Table", set + " Work Bench" })
                .Select(n => (name: n, type: WikiRecipes.ResolveItem(n))).ToList();
            int skylacTable = WikiRecipes.ResolveItem("Skylac Table");
            Expect(ctotaRecipes.All(f => f.type > 0)
                && ctotaRecipes.Count(f => Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == f.type && !r.Disabled)) == 24
                && skylacTable > 0 && TileID.Sets.RoomNeeds.CountsAsTable.Contains(ContentSamples.ItemsByType[skylacTable].createTile),
                "Tables et Work Benches de Tales of the Aquatic : 32 meubles, 24 recettes, comptent comme tables");
            // Cyber Draedon schematics (11/12): "Encrypted Schematic (Hell)" and "Schematic" = Calamity's names
            var draedonRates = new List<DropRateInfo>();
            foreach (int t in WikiNames.FindNPCs("Cyber Draedon"))
                foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(t, false))
                    r.ReportDroprates(draedonRates, new DropRateInfoChainFeed(1f));
            Expect(!ModContent.TryFind<ModItem>("CalamityMod", "EncryptedSchematicHell", out var schemHell)
                || !ModContent.TryFind<ModItem>("CalamityMod", "EncryptedSchematicSunkenSea", out var schemSea)
                || (draedonRates.Any(r => r.itemId == schemHell.Type) && draedonRates.Any(r => r.itemId == schemSea.Type)),
                "le Cyber Draedon lâche les schémas de l'Underworld et du Sunken Sea");
            // The Void (12/12): SubworldLibrary dimension, Cave Entrance, Pale Moss, fauna
            Expect(SubworldLibrary.SubworldSystem.GetIndex<Content.Subworlds.TheVoid.TheVoid>() >= 0
                && ModContent.TryFind<ModTile>("CalamityFandom/SallowrackTile", out _)
                && ModContent.TryFind<ModNPC>("CalamityFandom/Glowflies", out _) && ModContent.TryFind<ModNPC>("CalamityFandom/ChasmBeast", out _)
                && Main.tileMerge[ModContent.TileType<Content.Subworlds.TheVoid.PaleMossTile>()][ModContent.Find<ModTile>("CalamityFandom/SallowrackTile").Type]
                && Terraria.ObjectData.TileObjectData.GetTileData(ModContent.TileType<Content.Subworlds.TheVoid.CaveEntranceTile>(), 0)?.Width == 4,
                "The Void : dimension enregistrée, Sallowrack, Glowflies, Chasm Beast, Pale Moss sur la Sallowrack, Cave Entrance 4 × 4");
            int secretary = ModContent.NPCType<Content.NPCs.Secretary.SecretaryHead>();
            Expect(NPCLoader.GetNPC(secretary).BannerItem > 0 && ContentSamples.NpcsByNetId[secretary].lifeMax == 5000000
                && NPCID.Sets.ImmuneToAllBuffs[secretary] && ContentSamples.NpcsByNetId[ModContent.NPCType<Content.NPCs.Secretary.SecretaryTail>()].damage == 100,
                "Secretary : bannière, 5 000 000 PV, immunisée à tout, queue à 100 de contact");
            Expect(VoidGenCheck(out string voidReport), "The Void : génération " + voidReport);
            Report("The Void : génération " + voidReport);
            // WorldGen.UpdateWorld draws a row in [10, surface - 1[: it threw on every tick with a surface at row 1 (22/12)
            Expect(Content.Subworlds.TheVoid.TheVoid.Surface - 1 > 10, "The Void : surface assez basse pour la mise à jour du monde");
            // Caelus (12/12): dimension, Q.C.S.T.T. craftable (parts created), parts dropped by the Wulfrum
            int qcstt = ModContent.ItemType<Content.Subworlds.Caelus.QCSTT>();
            var wulfrumRates = new List<DropRateInfo>();
            if (ModContent.TryFind<ModNPC>("CalamityMod/WulfrumDrone", out var drone))
                foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(drone.Type, false))
                    r.ReportDroprates(wulfrumRates, new DropRateInfoChainFeed(1f));
            Expect(SubworldLibrary.SubworldSystem.GetIndex<Content.Subworlds.Caelus.Caelus>() >= 0
                && Main.recipe.Take(Recipe.numRecipes).Count(r => r.createItem.type == qcstt && !r.Disabled) == 1
                && Content.Subworlds.Caelus.QCSTTPart.Parts.All(n => WikiRecipes.ResolveItem(n) > 0)
                && wulfrumRates.Any(d => d.itemId == WikiRecipes.ResolveItem("Bygone Chassis")),
                "Caelus : dimension, Q.C.S.T.T. fabricable, 7 pièces, lâchées par le Wulfrum Drone");
            Expect(CaelusGenCheck(out string caelusReport), "Caelus : génération " + caelusReport);
            Report("Caelus : génération " + caelusReport);
            // The Exosphere (12/12): platforms, Rusted Pipes portal recognized
            Expect(ExosphereCheck(out string exoReport), "The Exosphere : " + exoReport);
            Report("The Exosphere : " + exoReport);
            // Hallow and Astral sanctuaries (14/12)
            Expect(ShrinesCheck(out string shrineReport), "Sanctuaires : " + shrineReport);
            Report("Sanctuaires : " + shrineReport);
            // Dragon's Aerie (14/12): generation
            Expect(AerieCheck(out string aerieReport), "Dragon's Aerie : " + aerieReport);
            Report("Dragon's Aerie : " + aerieReport);
            // Plagued Jungle / Tarragon Remains (12/12): patches placed in a test Jungle
            Expect(JunglePatchCheck(out string patchReport), "Biomes de la Jungle : " + patchReport);
            Report("Biomes de la Jungle : " + patchReport);
            // Bloody Corn Maze (12/12): test floor, structures, path from the door to the Judgement Hall
            Expect(CornMazeCheck(out string mazeReport), "Bloody Corn Maze : " + mazeReport);
            Report("Bloody Corn Maze : " + mazeReport);
            // Evil Island (12/12): both islands, locked chest and weapon
            foreach (bool crimson in new[] { true, false })
            {
                Expect(EvilIslandCheck(crimson, out string islandReport), "Evil Island : " + islandReport);
                Report("Evil Island : " + islandReport);
            }
            // "Mindustry" weapons (11/12): wiki names with quotes resolved
            Expect(WikiRecipes.ResolveItem("AAMG \"Disperse\"") == ModContent.ItemType<Content.Items.Weapons.Ranged.AAMGDisperse>()
                && WikiRecipes.ResolveItem("HPST \"Malign\"") == ModContent.ItemType<Content.Items.Weapons.Magic.HPSTMalign>()
                && WikiRecipes.ResolveItem("OPFT \"Sublimate\"") == ModContent.ItemType<Content.Items.Weapons.Ranged.OPFTSublimate>(),
                "AAMG, HPST et OPFT : résolus par leur nom du wiki");
            // Motherbrain (Queen Bee Taming, 10/12): loot of the tamed queen, piloted bee
            Expect(Main.ItemDropsDB.GetRulesForNPCID(NPCID.QueenBee, false).OfType<LeadingConditionRule>()
                    .Any(r => r.ChainedRules.Any(c => c.RuleToChain is CommonDrop d && d.itemId == ModContent.ItemType<Content.Items.Taming.Motherbrain>()))
                && Main.projFrames[ModContent.ProjectileType<Content.Items.Taming.MotherbrainDrone>()] == 4,
                "Motherbrain : lâché par la Queen Bee apprivoisée, abeille-drone animée");
            Expect(typeof(Main).GetMethod("UpdateTime_SpawnTownNPCs", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static) != null,
                "Taming du Wall of Flesh : Main.UpdateTime_SpawnTownNPCs existe (arrivées de PNJ la nuit)");
            Expect(tames.Count == 78 && tames.All(t => t.Types.All(type => type > 0)), $"Taming : {tames.Count} boss apprivoisables");
            Expect(new[] { ItemID.SlimeGun, ItemID.GelBalloon, ItemID.GreenSolution }.All(i => Common.Taming.TamingMethods.Shoot(i) > 0),
                "Taming : projectiles du Slime Gun, du Sparkle Slime Balloon et de la Green Solution : "
                + string.Join(", ", new[] { ItemID.SlimeGun, ItemID.GelBalloon, ItemID.GreenSolution }.Select(i => Common.Taming.TamingMethods.Shoot(i))));
            Expect(Common.Taming.TamingSystem.EntryOf(NPCID.Spazmatism)?.Key == "The Twins", "Taming : Spazmatism fait partie des Twins");
            // King Slime: 5 min in Full Fandom (page), 3 min in Calamity++ (Balance/taming.json)
            float slimeGoal = Common.Taming.TamingSystem.Get("King Slime").Goal;
            Expect(slimeGoal == (FandomMode.IsPlus ? 3 : 5) * 60 * 60, $"Taming : objectif de King Slime ({slimeGoal / 3600f} min)");
            // No-kill route: Yharon Soul Fragment from the Solar Pillar's enemies (Slime Gun: check of 13/12 above,
            // Calamity++-only recipe)
            var solarRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(NPCID.SolarSolenian, false))
                r.ReportDroprates(solarRates, new DropRateInfoChainFeed(1f));
            Expect(solarRates.Any(r => r.itemId == ModContent.ItemType<CalamityMod.Items.Materials.YharonSoulFragment>()),
                "Taming : Yharon Soul Fragment lâché par les Selenians");
            Expect(ModContent.NPCType<Content.NPCs.Perforators.EstrangedSonHead>() > 0, "Taming : Estranged Son");
            // Ports of 31/10: their wiki recipes apply (Terra Edge, Lightning Hawk, Plague Hive)
            foreach (int ported in new[] { ModContent.ItemType<Content.Legacy.Items.Weapons.Melee.TerraEdge>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Typeless.LightningHawk>(), ModContent.ItemType<Content.Legacy.Items.Accessories.PlagueHive>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Melee.Devastation>(), ModContent.ItemType<Content.Items.Tools.AstralHammer>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.FrostBlade>(), ModContent.ItemType<Content.Items.Weapons.Melee.ElementalClaymore>(),
                ModContent.ItemType<Content.Items.Weapons.Rogue.CatastropheClaycore>(), ModContent.ItemType<Content.Items.Weapons.Magic.ThePrincess>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.AlphaVirus>(),
                // 02/11: Gravitonomy Pike, accessories, ammunition
                ModContent.ItemType<Content.Items.Weapons.Melee.GravitonomyPike>(), ModContent.ItemType<Content.Items.Accessories.DisorderfulSoulArtifact>(),
                ModContent.ItemType<Content.Items.Accessories.WormMeal>(), ModContent.ItemType<Content.Legacy.Items.Ammo.ArcticArrow>(),
                ModContent.ItemType<Content.Legacy.Items.Ammo.EnhancedNanoRound>(), ModContent.ItemType<Content.Legacy.Items.Ammo.SuperballBullet>(),
                ModContent.ItemType<Content.Items.Ammo.FlahRound>(), ModContent.ItemType<Content.Items.Ammo.Flarrow>(),
                ModContent.ItemType<Content.Legacy.Items.Potions.HolyWrathPotion>(), ModContent.ItemType<Content.Legacy.Items.Potions.PenumbraPotion>(),
                ModContent.ItemType<Content.Legacy.Items.Potions.ProfanedRagePotion>(), ModContent.ItemType<Content.Legacy.Items.Potions.TitanScalePotion>(),
                ModContent.ItemType<Content.Legacy.Items.Potions.TriumphPotion>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.SkyStabber>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.StickySpikyBall>(), ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.BouncySpikyBall>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Melee.Verdant>(), ModContent.ItemType<Content.Legacy.Items.Weapons.Typeless.GoldenGun>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.DraedonsArsenal.GaussDagger>(), ModContent.ItemType<Content.Legacy.Items.Weapons.DraedonsArsenal.GaussPistol>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Ranged.MagnaStriker>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Melee.AstralBlade>(), ModContent.ItemType<Content.Legacy.Items.Weapons.Magic.ClamorNoctus>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Melee.PlagueKeeper>(), ModContent.ItemType<Content.Legacy.Items.Weapons.Melee.TheEnforcer>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.PoisonPack>(),
                ModContent.ItemType<Content.Legacy.Items.Potions.TeslaPotion>(), ModContent.ItemType<Content.Legacy.Items.Potions.YharimsStimulants>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Magic.DivineRetribution>(), ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.HellsSun>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Ranged.MolecularManipulator>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Typeless.YanmeisKnife>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.DraedonsArsenal.GatlingLaser>(),
                ModContent.ItemType<Content.Legacy.Items.SummonItems.OldPowerCell>(), ModContent.ItemType<Content.Legacy.Items.Armor.ShroomiteVisage>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.AcidicRainBarrel>(), ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.Nychthemeron>(),
                ModContent.ItemType<Content.Legacy.Items.Potions.CalamitasBrew>(),
                ModContent.ItemType<Content.Legacy.Items.DifficultyItems.Revenge>(), ModContent.ItemType<Content.Legacy.Items.DifficultyItems.Death>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Magic.AlphaRay>(),
                ModContent.ItemType<Content.Legacy.Items.Weapons.Melee.ElementalExcalibur>(),
                ModContent.ItemType<Content.Items.Armor.GelArmor>(), ModContent.ItemType<Content.Items.Armor.GelGreaves>(),
                ModContent.ItemType<Content.Items.Armor.GelHelm>(), ModContent.ItemType<Content.Items.Armor.GelHeadgear>(),
                ModContent.ItemType<Content.Items.Armor.GelCap>(), ModContent.ItemType<Content.Items.Armor.GelHood>(),
                ModContent.ItemType<Content.Items.Armor.GelMask>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.SquirrelKnightStaff>(), ModContent.ItemType<Content.Items.Weapons.Summon.SquirrelBaronStaff>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.SquirrelViscountStaff>(), ModContent.ItemType<Content.Items.Weapons.Summon.SquirrelCountStaff>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.SquirrelDukeStaff>(), ModContent.ItemType<Content.Items.Weapons.Summon.SquirrelPrinceStaff>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.SquirrelKingStaff>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.Terriblade>(), ModContent.ItemType<Content.Items.Weapons.Melee.SeaStoneSickle>(), ModContent.ItemType<Content.Items.Weapons.Melee.AuricSword>(), ModContent.ItemType<Content.Items.Weapons.Melee.Raito>(), ModContent.ItemType<Content.Items.Weapons.Melee.MajesticGar>(), ModContent.ItemType<Content.Items.Weapons.Rogue.SeaStoneShuriken>(), ModContent.ItemType<Content.Items.Weapons.Rogue.DirtClump>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Sillyshark>(),
                ModContent.ItemType<Content.Items.Weapons.Magic.SmolderingSeahorses>(), ModContent.ItemType<Content.Items.Weapons.Magic.AflamingCrystalliser>(), ModContent.ItemType<Content.Items.Weapons.Magic.MoonstoneKnives>(), ModContent.ItemType<Content.Items.Weapons.Magic.EtherealKnives>(), ModContent.ItemType<Content.Items.Weapons.Magic.HeavenwingStaff>(), ModContent.ItemType<Content.Items.Weapons.Summon.EyeofLight>(), ModContent.ItemType<Content.Items.Weapons.Summon.WoodenButterflyStaff>(), ModContent.ItemType<Content.Items.Weapons.Rogue.Crustalline>(),
                ModContent.ItemType<Content.Items.PermanentBoosters.BagelNuts>(), ModContent.ItemType<Content.Items.PermanentBoosters.Chez>(), ModContent.ItemType<Content.Items.PermanentBoosters.HamPie>(), ModContent.ItemType<Content.Items.PermanentBoosters.Juzie>(), ModContent.ItemType<Content.Items.PermanentBoosters.KEX>(), ModContent.ItemType<Content.Items.Potions.DraconicElixir>(), ModContent.ItemType<Content.Items.Potions.PotionofTriboluminescence>(), ModContent.ItemType<Content.Items.Potions.StratusBeverage>(),
                ModContent.ItemType<Content.Items.Tools.AntiMothOintment>(), ModContent.ItemType<Content.Items.Tools.AntiStarspawnOintment>(), ModContent.ItemType<Content.Items.Tools.CatastropheClaybore>(), ModContent.ItemType<Content.Items.Tools.DustyAxe>(), ModContent.ItemType<Content.Items.Tools.RodofMisery>(), ModContent.ItemType<Content.Items.Ammo.JellyfishCannonball>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.FakenadoStaff>(), ModContent.ItemType<Content.Items.Weapons.Rogue.HandofGod>(), ModContent.ItemType<Content.Items.Weapons.Ranged.SuperchargedDartBlaster>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.Twentloon>(), ModContent.ItemType<Content.Items.Weapons.Ranged.TerraBow>(), ModContent.ItemType<Content.Items.Weapons.Ranged.RodsfromGod>(), ModContent.ItemType<Content.Items.Weapons.Melee.GrandGar>(), ModContent.ItemType<Content.Items.Weapons.Typeless.DeeepscaleBomb>(), ModContent.ItemType<Content.Items.Weapons.Rogue.StellarKunai>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.CatastropheClaysiphonophore>(), ModContent.ItemType<Content.Items.Weapons.Summon.ViridVangar>(), ModContent.ItemType<Content.Items.Weapons.Rogue.VermillionAngel>(), ModContent.ItemType<Content.Items.Weapons.Melee.Breakthrough>(), ModContent.ItemType<Content.Items.Weapons.Melee.SummitBreaker>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.Garth>(), ModContent.ItemType<Content.Items.Weapons.Magic.WorstPrism>(), ModContent.ItemType<Content.Items.Weapons.Ranged.SDOMG>(), ModContent.ItemType<Content.Items.Weapons.Ranged.ElementalSawLauncher>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Axisdriver>(), ModContent.ItemType<Content.Items.Weapons.Magic.UnendingVoid>(),
                ModContent.ItemType<Content.Items.Weapons.Rogue.BucketofCoal>(), ModContent.ItemType<Content.Items.Weapons.Rogue.FracturingFist>(), ModContent.ItemType<Content.Items.Ammo.TwentyTwoHornetRound>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Baow>(),
                ModContent.ItemType<Content.Items.Weapons.Magic.InterfacerStaff>(), ModContent.ItemType<Content.Items.Weapons.Rogue.ExifFist>(), ModContent.ItemType<Content.Items.Weapons.Ranged.TwentyTwloon>(), ModContent.ItemType<Content.Items.Weapons.Ranged.ElementalBow>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.Butcher>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.Arngren>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Megaskeet>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Confection>(), ModContent.ItemType<Content.Items.Weapons.Magic.DualCane>(), ModContent.ItemType<Content.Items.Tools.HeavenPiercer>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.OnyxGunblade>(), ModContent.ItemType<Content.Items.Weapons.Magic.OnyxStaff>(), ModContent.ItemType<Content.Items.Weapons.Magic.ThunderBolt>(), ModContent.ItemType<Content.Items.Weapons.Magic.AeroBolt>(), ModContent.ItemType<Content.Items.Weapons.Magic.PlasmaflashBolt>(), ModContent.ItemType<Content.Items.Weapons.Ranged.RoseBow>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Pumplerfaust>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Gourdler>(), ModContent.ItemType<Content.Items.Weapons.Rogue.CelestialNuke>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.DarkEnergyStaff>(), ModContent.ItemType<Content.Items.Weapons.Summon.JetEngine>(), ModContent.ItemType<Content.Items.Weapons.Rogue.UnsealedSingularity>(), ModContent.ItemType<Content.Items.Weapons.Typeless.TwistedNetheriteScythe>(), ModContent.ItemType<Content.Items.Weapons.Magic.WrathoftheEldritch>(), ModContent.ItemType<Content.Items.Weapons.Magic.WrathoftheCosmos>(), ModContent.ItemType<Content.Items.Weapons.Rogue.SpearofLiberty>(),
                ModContent.ItemType<Content.Items.Accessories.BlazingPowder>(), ModContent.ItemType<Content.Items.Accessories.BFB>(), ModContent.ItemType<Content.Items.Accessories.MagnaCore>(), ModContent.ItemType<Content.Items.Accessories.QuiverofMadness>(), ModContent.ItemType<Content.Items.Accessories.SocraticSapphire>(), ModContent.ItemType<Content.Items.Accessories.CobaltNightCircuit>(), ModContent.ItemType<Content.Items.Accessories.PalladiumLightCircuit>(), ModContent.ItemType<Content.Items.Accessories.Terraformance>(), ModContent.ItemType<Content.Items.Accessories.EarthDestructionCore>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.FractureStaff>(), ModContent.ItemType<Content.Items.Weapons.Summon.HolyMackerelStaff>(), ModContent.ItemType<Content.Items.Weapons.Summon.InfernumKris>(), ModContent.ItemType<Content.Items.Weapons.Melee.TheFirstFracturer>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.Unloxcalibur>(), ModContent.ItemType<Content.Items.Weapons.Melee.AspectoftheEnd>(), ModContent.ItemType<Content.Items.Weapons.Melee.GammaRayBurst>(), ModContent.ItemType<Content.Items.Weapons.Magic.DarkHarvestStaff>(), ModContent.ItemType<Content.Items.Weapons.Magic.Prominence>(), ModContent.ItemType<Content.Items.Weapons.Magic.Chrononimbus>(), ModContent.ItemType<Content.Items.Weapons.Magic.CriusPrime>(), ModContent.ItemType<Content.Items.Weapons.Ranged.BolideLauncher>(),
                ModContent.ItemType<Content.Items.Weapons.Magic.FirstCrescent>(), ModContent.ItemType<Content.Items.Weapons.Magic.WrathoftheDragons>(), ModContent.ItemType<Content.Items.Weapons.Melee.RiversofFrost>(), ModContent.ItemType<Content.Items.Weapons.Melee.TheOtherside>(), ModContent.ItemType<Content.Items.Weapons.Rogue.EcologicalCollapse>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.Microhavoc>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Frightshooter>(), ModContent.ItemType<Content.Items.Weapons.Ranged.CrystallicCoinGun>(), ModContent.ItemType<Content.Items.Accessories.LandscapistMobiliteFragment>(), ModContent.ItemType<Content.Items.Accessories.SeascapistMobiliteFragment>(), ModContent.ItemType<Content.Items.Accessories.ShatterspectreTracers>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.DoctrineSpear>(), ModContent.ItemType<Content.Items.Weapons.Melee.Chemicircle>(), ModContent.ItemType<Content.Items.Weapons.Ranged.NighticBlaster>(), ModContent.ItemType<Content.Items.Weapons.Ranged.CyberlightStriker>(), ModContent.ItemType<Content.Items.Accessories.PhantasmalRune>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.Coldetecht>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Gluehunter>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Hyperhavoc>(), ModContent.ItemType<Content.Items.Weapons.Ranged.ColdantFirestarter>(), ModContent.ItemType<Content.Items.Weapons.Ranged.AbysscentDerailer>(), ModContent.ItemType<Content.Items.Weapons.Magic.NocticWeaver>(), ModContent.ItemType<Content.Items.Weapons.Magic.Waterfrosia>(), ModContent.ItemType<Content.Items.Weapons.Magic.NocturnalOdyssey>(), ModContent.ItemType<Content.Items.Accessories.SilvaModule>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.Astralence>(), ModContent.ItemType<Content.Items.Weapons.Melee.MagnicCircularity>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Decreator>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Technicate>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Ifflamator>(), ModContent.ItemType<Content.Items.Weapons.Magic.Technomagica>(), ModContent.ItemType<Content.Items.Tools.ReactivePickaxe>(), ModContent.ItemType<Content.Items.Tools.SupremeOnyxDrill>(),
                ModContent.ItemType<Content.Items.Weapons.Rogue.DigitalCheeseSpear>(), ModContent.ItemType<Content.Items.Weapons.Rogue.Exodimus>(), ModContent.ItemType<Content.Items.Weapons.Ranged.EndentantBow>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Dethermination>(), ModContent.ItemType<Content.Items.Weapons.Magic.ClamorNoxus>(), ModContent.ItemType<Content.Items.Weapons.Melee.LunaticBeats>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.Rox>(), ModContent.ItemType<Content.Items.Weapons.Melee.TheArchalis>(), ModContent.ItemType<Content.Items.Weapons.Melee.TenebrisTides>(), ModContent.ItemType<Content.Items.Weapons.Ranged.RibbonFlintlockRifleCannon>(), ModContent.ItemType<Content.Items.Weapons.Summon.PlanterrorStaff>(),
                ModContent.ItemType<Content.Items.Weapons.Magic.TwinCranes>(), ModContent.ItemType<Content.Items.Weapons.Melee.WhippedBouquetBlade>(), ModContent.ItemType<Content.Items.Weapons.Summon.CirnogenicStaff>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.Phototerminator>(), ModContent.ItemType<Content.Items.Weapons.Summon.MorphoDoomblade>(), ModContent.ItemType<Content.Items.Weapons.Summon.PrismDestroyer>(),
                ModContent.ItemType<Content.Items.Weapons.Magic.QuintessenceCannon>(), ModContent.ItemType<Content.Items.Weapons.Melee.JusticeandSplendor>() ,
                ModContent.ItemType<Content.Items.PermanentBoosters.JOOZ>(), ModContent.ItemType<Content.Items.PermanentBoosters.SAUS>(), ModContent.ItemType<Content.Items.PermanentBoosters.PotatoCat>(),
                ModContent.ItemType<Content.Items.PermanentBoosters.YashBrowns>(), ModContent.ItemType<Content.Items.PermanentBoosters.AdrenalineoftheGods>(), ModContent.ItemType<Content.Items.PermanentBoosters.RageoftheCosmos>(),
                ModContent.ItemType<Content.Items.Potions.ActiveHealingPotion>(), ModContent.ItemType<Content.Items.Potions.CobaltSkinPotion>(), ModContent.ItemType<Content.Items.Potions.SugarsofCalamity>(),
                ModContent.ItemType<Content.Items.Ammo.ExterminativeDart>(), ModContent.ItemType<Content.Items.Ammo.NighterrialDart>(), ModContent.ItemType<Content.Items.Ammo.ProfanedCrystalDart>(),
                ModContent.ItemType<Content.Items.Ammo.ProfanedFireDart>(), ModContent.ItemType<Content.Items.Ammo.TerrestrialDart>(), ModContent.ItemType<Content.Items.Ammo.VortexDart>(),
                ModContent.ItemType<Content.Items.Ammo.WaterfrostDart>() ,
                ModContent.ItemType<Content.Items.Weapons.Ranged.AcesLow>(), ModContent.ItemType<Content.Items.Weapons.Ranged.SkullFracture>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.SkyClearer>(), ModContent.ItemType<Content.Items.Weapons.Ranged.Arkflammator>(), ModContent.ItemType<Content.Items.Weapons.Summon.AngelsThesis>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.CoredLine>(), ModContent.ItemType<Content.Items.Weapons.Melee.Driftorcher>(), ModContent.ItemType<Content.Items.Weapons.Melee.GrarbleSpear>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.GluelicBlade>(), ModContent.ItemType<Content.Items.Weapons.Melee.Exterminator>(), ModContent.ItemType<Content.Items.Weapons.Melee.ChainSpear>(),
                ModContent.ItemType<Content.Items.Weapons.Rogue.DissfusionDisk>() ,
                ModContent.ItemType<Content.Items.Weapons.Magic.CalamitousVortex>(), ModContent.ItemType<Content.Items.Weapons.Magic.LacelinousNocturne>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.GrarbleBayonet>(), ModContent.ItemType<Content.Items.Weapons.Ranged.HolyNapalmLauncher>(), ModContent.ItemType<Content.Items.Weapons.Rogue.DiminishingVictory>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.GrandReef>(), ModContent.ItemType<Content.Items.Weapons.Summon.DuetHit>(), ModContent.ItemType<Content.Items.Weapons.Summon.MiracleSmacker>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.EXOLOTLStaff>(), ModContent.ItemType<Content.Items.Weapons.Summon.Evercoldance>() ,
                ModContent.ItemType<Content.Items.Weapons.Melee.Meridian>(), ModContent.ItemType<Content.Items.Weapons.Melee.StratoctrineSpear>(), ModContent.ItemType<Content.Items.Weapons.Melee.TendonTides>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.TwistedNetheriteSword>(), ModContent.ItemType<Content.Items.Weapons.Melee.WindTurbineBlade>(), ModContent.ItemType<Content.Items.Weapons.Melee.XenonCutlass>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.OverloadedCombatantBlaster>(), ModContent.ItemType<Content.Items.Weapons.Ranged.RevolvinMcCoy>(), ModContent.ItemType<Content.Items.Weapons.Ranged.SistersToyRifle>(),
                ModContent.ItemType<Content.Items.Weapons.Magic.RamsRevenge>(), ModContent.ItemType<Content.Items.Weapons.Magic.ShadingManual>(), ModContent.ItemType<Content.Items.Weapons.Rogue.ShadowsDescent>() ,
                ModContent.ItemType<Content.Items.Accessories.FathomlessSoulArtifact>(), ModContent.ItemType<Content.Items.Accessories.MobiliteCore>(), ModContent.ItemType<Content.Items.Accessories.RavenousSoulArtifact>(),
                ModContent.ItemType<Content.Items.Accessories.NightCloak>(), ModContent.ItemType<Content.Items.Accessories.ExoticBeacon>(), ModContent.ItemType<Content.Items.Accessories.LunarspectreTracers>(),
                ModContent.ItemType<Content.Items.Accessories.DreamyBelt>() ,
                ModContent.ItemType<Content.Items.Tools.Braxaxe>(), ModContent.ItemType<Content.Items.Tools.Destinary>(), ModContent.ItemType<Content.Items.Tools.GrarbleObliterator>(),
                ModContent.ItemType<Content.Items.Tools.TwistedNetheriteAxe>(), ModContent.ItemType<Content.Items.Tools.TwistedNetheritePickaxe>(), ModContent.ItemType<Content.Items.Tools.TwistedNetheriteShovel>(),
                ModContent.ItemType<Content.Items.Potions.MeldSkinPotion>(), ModContent.ItemType<Content.Items.Potions.SupremeStrangeBrew>() ,
                ModContent.ItemType<Content.Items.Placeables.BronzeSmelter>(), ModContent.ItemType<Content.Items.Placeables.ScrollPress>(), ModContent.ItemType<Content.Items.Placeables.AdvancedVoidCondenser>() ,
                ModContent.ItemType<Content.Items.Weapons.Melee.TitanTides>(), ModContent.ItemType<Content.Items.Weapons.Rogue.GearworkShield>(), ModContent.ItemType<Content.Items.Weapons.Typeless.TyrantShield>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.TheOnesStriker>(), ModContent.ItemType<Content.Items.Ammo.CosmiliteCoin>(), ModContent.ItemType<Content.Items.Potions.EssericSkinPotion>(),
                ModContent.ItemType<Content.Items.Materials.LunarFlah>(), ModContent.ItemType<Content.Items.Materials.MergeFlah>(), ModContent.ItemType<Content.Items.Materials.UnchargedFlahium>(),
                ModContent.ItemType<Content.Items.Materials.SoulContainer>() ,
                ModContent.ItemType<Content.Items.Pets.BatflyBait>(), ModContent.ItemType<Content.Items.Pets.CoolItem>(), ModContent.ItemType<Content.Items.Pets.ElementalDelight>(),
                ModContent.ItemType<Content.Items.SummonItems.Astralination>() ,
                ModContent.ItemType<Content.Items.Weapons.Melee.HSTrident>(), ModContent.ItemType<Content.Items.Weapons.Lot1203.XBHekate>(), ModContent.ItemType<Content.Items.Weapons.Melee.GloomyTrident>(),
                ModContent.ItemType<Content.Items.Weapons.Ranged.Stringstreaker>(), ModContent.ItemType<Content.Items.Weapons.Magic.WrathoftheGods>(), ModContent.ItemType<Content.Items.Weapons.Magic.GrandPurification>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.ConsequencesofPower>() ,
                ModContent.ItemType<Content.Legacy.Items.Armor.Wulfrum.WulfrumHeadMelee>(), ModContent.ItemType<Content.Legacy.Items.Armor.Wulfrum.WulfrumHeadRanged>(), ModContent.ItemType<Content.Legacy.Items.Armor.Wulfrum.WulfrumHeadMagic>(),
                ModContent.ItemType<Content.Legacy.Items.Armor.Wulfrum.WulfrumHeadRogue>(), ModContent.ItemType<Content.Legacy.Items.Armor.Wulfrum.WulfrumHeadSummon>(), ModContent.ItemType<Content.Legacy.Items.Armor.Wulfrum.WulfrumArmor>(),
                ModContent.ItemType<Content.Legacy.Items.Armor.Wulfrum.WulfrumLeggings>() ,
                ModContent.ItemType<Content.Items.Armor.TwistedNetheriteHelmet>(), ModContent.ItemType<Content.Items.Armor.TwistedNetheriteChestplate>(), ModContent.ItemType<Content.Items.Armor.TwistedNetheriteLeggings>(),
                ModContent.ItemType<Content.Items.Armor.TwistedNetheriteBoots>(), ModContent.ItemType<Content.Items.Armor.ElderstoneHeadplate>(), ModContent.ItemType<Content.Items.Armor.ElderstoneChestplate>(),
                ModContent.ItemType<Content.Items.Armor.ElderstoneLegplate>(), ModContent.ItemType<Content.Items.Armor.FrozenVisor>(), ModContent.ItemType<Content.Items.Armor.FrozenChestplate>(),
                ModContent.ItemType<Content.Items.Armor.FrozenGreaves>(), ModContent.ItemType<Content.Items.Armor.ArchangelHelm>(), ModContent.ItemType<Content.Items.Armor.ArchangelChestplate>(),
                ModContent.ItemType<Content.Items.Armor.ArchangelGreaves>(), ModContent.ItemType<Content.Items.Armor.CatarachedraeHeadset>(), ModContent.ItemType<Content.Items.Armor.CatarachedraeDress>(),
                ModContent.ItemType<Content.Items.Armor.CatarachedraeBoots>() ,
                ModContent.ItemType<Content.Items.Weapons.Ranged.AAMGDisperse>(), ModContent.ItemType<Content.Items.Weapons.Ranged.OPFTSublimate>(),
                ModContent.ItemType<Content.Items.Weapons.Magic.HPSTMalign>() })
                // hidden in this mode (Vermillion Angel, Virid Vangar in Calamity++: Calamity's item replaces it, 07/12)
                Expect(Common.Modes.FullFandomHiding.HiddenItems.Contains(ported)
                    || Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ported && !r.Disabled),
                    $"recette du wiki de {Lang.GetItemNameValue(ported)}");
            // "War" set (31/10): goblin army weapons, loot from item pages
            var archerRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(NPCID.GoblinArcher, false))
                r.ReportDroprates(archerRates, new DropRateInfoChainFeed(1f));
            Expect(archerRates.Any(r => r.itemId == ModContent.ItemType<Content.Items.Weapons.Ranged.Warbow>())
                && archerRates.Any(r => r.itemId == ModContent.ItemType<Content.Items.Ammo.WarArrow>()), "le Goblin Archer lâche le Warbow et des War Arrows");
            int alphaVirus = ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.AlphaVirus>();
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.Celestus>()
                && r.HasIngredient(alphaVirus)), "recette du wiki de Celestus (avec l'Alpha Virus)");
            // 02/11: Calamity's Augur of the Void under the wiki name, wiki walls that can be placed
            if (ModContent.TryFind<ModItem>("CalamityMod", "AuguroftheVoid", out var augur))
                Expect(WikiRecipes.ResolveItem("Augar of the Elements") == augur.Type, "Augur of the Void renommé Augar of the Elements");
            // 18/11: Statigel upgrades from the Gel armor (wiki recipe)
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ModContent.ItemType<CalamityMod.Items.Armor.Statigel.StatigelArmor>()
                && r.HasIngredient(ModContent.ItemType<Content.Items.Armor.GelArmor>())), "recette du wiki de la Statigel Armor (avec la Gel Armor)");
            // 18/11: Calamity's Rogue Emblem is the wiki's Spy Emblem
            if (ModContent.TryFind<ModItem>("CalamityMod", "RogueEmblem", out var rogueEmblem))
                Expect(WikiRecipes.ResolveItem("Spy Emblem") == rogueEmblem.Type, "Rogue Emblem renommée Spy Emblem");
            // 18/11: The Inventors (invented boss): craftable emitter, taming, loot
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ModContent.ItemType<Content.Items.Placeables.WulfrumSignalTransmitter>() && !r.Disabled),
                "recette du wiki du Wulfrum Signal Transmitter");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.Inventors.InventorsDiamondRing.Key) != null, "The Inventors apprivoisables (Diamond Ring)");
            // 19/11: enemies generated from the infoboxes, bag fish, loot of the wiki's enemies
            int wikiEnemies = Content.NPCs.WikiEnemy.All.Count(e => ModContent.TryFind<ModNPC>("CalamityFandom", e.Name, out _));
            Expect(wikiEnemies >= 60 && wikiEnemies == Content.NPCs.WikiEnemy.All.Count, $"ennemis du wiki générés : {wikiEnemies}/{Content.NPCs.WikiEnemy.All.Count}");
            Expect(Content.NPCs.WikiEnemy.FindBuff("On Fire!") == BuffID.OnFire, "ennemis du wiki : debuff trouvé par son nom");
            Expect(ModContent.ItemType<Content.Items.Fishing.TarGar>() > 0 && ModContent.ItemType<Content.Items.Fishing.FrontGar>() > 0
                && ModContent.ItemType<Content.Items.Fishing.Flahr>() > 0, "poissons-sacs du wiki (Tar Gar, Front Gar, Flahr)");
            foreach (string looted in new[] { "Creature Capsule", "Guardians Wrath", "Hailberd", "Pizza Wheel", "Sign of the Operator", "Elder Berry", "Metamorphic Stone" })
                Expect(!WikiLoot.MissingItems.ContainsKey(looted) && WikiRecipes.ResolveItem(looted) > 0, $"{looted} trouvé par le butin");
            Expect(Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<Content.NPCs.Inventors.JohnWulfrum>()).Count > 0, "butin des Inventors");
            // 19/11: Pyrogen (invented boss): the page's loot, taming, summoned by the Cryo Key
            var pyroRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<Content.NPCs.Pyrogen.Pyrogen>(), false))
                r.ReportDroprates(pyroRates, new DropRateInfoChainFeed(1f));
            foreach (int looted in new[] { ModContent.ItemType<Content.Items.Weapons.Ranged.Obsidigun>(), ModContent.ItemType<Content.Items.Weapons.Rogue.MoltenPiercer>(),
                ModContent.ItemType<Content.Items.Weapons.Magic.TheGenerator>(), ModContent.ItemType<Content.Items.Weapons.Melee.SearedShredder>(),
                ModContent.ItemType<Content.Items.Weapons.Summon.HellsBells>(), ModContent.ItemType<Content.Items.Accessories.SoulofPyrogen>() })
                Expect(pyroRates.Any(r => r.itemId == looted), $"Pyrogen lâche {Lang.GetItemNameValue(looted)}");
            Expect(Common.Taming.TamingSystem.Get("Pyrogen") != null, "Pyrogen apprivoisable (neige en surface)");
            var pbgRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<CalamityMod.NPCs.PlaguebringerGoliath.PlaguebringerGoliath>(), false))
                r.ReportDroprates(pbgRates, new DropRateInfoChainFeed(1f));
            int dishBag = ModContent.ItemType<CalamityMod.Items.TreasureBags.PlaguebringerGoliathBag>();
            foreach (var r in Main.ItemDropsDB.GetRulesForItemID(dishBag))
                r.ReportDroprates(pbgRates, new DropRateInfoChainFeed(1f));
            Expect(pbgRates.Any(r => r.itemId == ModContent.ItemType<Content.Items.Weapons.Rogue.ContaminatedDish>()), "le Plaguebringer Goliath lâche la Contaminated Dish");
            // 19/11: Wulfrum Excavator (invented boss): the page's loot, taming, Wulfrum Lenses and Fusion Array
            var excavatorRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<Content.NPCs.WulfrumExcavator.WulfrumExcavatorHead>(), false))
                r.ReportDroprates(excavatorRates, new DropRateInfoChainFeed(1f));
            foreach (int looted in new[] { ModContent.ItemType<Content.Items.Armor.WulfrumLenses>(), ModContent.ItemType<Content.Items.Weapons.Summon.WulfrumFusionArray>(),
                ModContent.ItemType<CalamityMod.Items.Tools.WulfrumTreasurePinger>() })
                Expect(excavatorRates.Any(r => r.itemId == looted), $"le Wulfrum Excavator lâche {Lang.GetItemNameValue(looted)}");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.WulfrumExcavator.WulfrumExcavatorHead.TamingKey) != null, "Wulfrum Excavator apprivoisable (filons)");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == ModContent.ItemType<Content.Items.Armor.WulfrumMiningHelmet>()),
                "recette du wiki du Wulfrum Mining Helmet (avec les Wulfrum Lenses)");
            // 19/11: Acidsighter (invented boss): the page's loot, bag, summon
            var acidRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<Content.NPCs.Acidsighter.Acidsighter>(), false))
                r.ReportDroprates(acidRates, new DropRateInfoChainFeed(1f));
            foreach (var r in Main.ItemDropsDB.GetRulesForItemID(ModContent.ItemType<Content.Items.TreasureBags.AcidsighterBag>()))
                r.ReportDroprates(acidRates, new DropRateInfoChainFeed(1f));
            foreach (int looted in new[] { ModContent.ItemType<Content.Items.Weapons.Ranged.AcidBow>(), ModContent.ItemType<Content.Items.Weapons.Magic.CausticClaw>(),
                ModContent.ItemType<Content.Items.Weapons.Melee.PungentBomber>(), ModContent.ItemType<Content.Items.Weapons.Summon.CorrosiveEyeStaff>(),
                ModContent.ItemType<Content.Items.Weapons.Rogue.RazorTeeth>() })
                Expect(acidRates.Any(r => r.itemId == looted), $"l'Acidsighter lâche {Lang.GetItemNameValue(looted)}");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == ModContent.ItemType<Content.Items.SummonItems.PoisonedSclera>()),
                "recette du wiki du Poisoned Sclera");
            // 19/11: Grand Thunder Cnidrion (invented boss): the page's loot
            var gtcRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<Content.NPCs.GrandThunderCnidrion.GrandThunderCnidrion>(), false))
                r.ReportDroprates(gtcRates, new DropRateInfoChainFeed(1f));
            Expect(gtcRates.Any(r => r.itemId == ModContent.ItemType<Content.Items.Weapons.Ranged.TalonBurst>()), "le Grand Thunder Cnidrion lâche le Talon Burst");
            // 19/11: batch N, items dropped by enemies already in the game
            var pbgLot = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<CalamityMod.NPCs.PlaguebringerGoliath.PlaguebringerGoliath>(), false))
                r.ReportDroprates(pbgLot, new DropRateInfoChainFeed(1f));
            foreach (var r in Main.ItemDropsDB.GetRulesForItemID(ModContent.ItemType<CalamityMod.Items.TreasureBags.PlaguebringerGoliathBag>()))
                r.ReportDroprates(pbgLot, new DropRateInfoChainFeed(1f));
            foreach (int looted in new[] { ModContent.ItemType<Content.Items.Weapons.Rogue.InfectedDaggerMissesNoSkeptics>(), ModContent.ItemType<Content.Items.Weapons.Typeless.VarroaHack>() })
                Expect(pbgLot.Any(r => r.itemId == looted), $"le Plaguebringer Goliath lâche {Lang.GetItemNameValue(looted)}");
            foreach (string looted in new[] { "Cursed Spear", "Earthen Clicker", "Nightform", "Ghast Relic", "Purgatory Blaster", "Dragon Flame Barrage", "Yggdrasil Core", "Spear of Liberty", "Babil Destruction Core", "Sandstorm (weapon)", "Divine Intervention" })
                Expect(!WikiLoot.MissingItems.ContainsKey(looted) && WikiRecipes.ResolveItem(looted) > 0, $"{looted} trouvé par le butin");
            // 19/11: batch AI, the Scroll Press acts as Loom, Sawmill and Dye Vat
            Expect(TileLoader.GetTile(ModContent.TileType<Content.Tiles.ScrollPressTile>()).AdjTiles.Contains(TileID.Loom), "la Scroll Press sert de Loom");
            // 19/11: batch AG, wiki dashes added to Calamity's dash system
            Expect(CalamityMod.CalPlayer.Dashes.PlayerDashManager.FindByID(Content.Items.Accessories.MobiliteDash.ID, out _)
                && CalamityMod.CalPlayer.Dashes.PlayerDashManager.FindByID(Content.Items.Accessories.RavenousDash.ID, out _), "ruées du Mobilite Core et du Ravenous Soul Artifact enregistrées");
            // 19/11: batch AE, Dead Star's Laser Rifle dropped by Astrum Deus in Death
            var deusRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<CalamityMod.NPCs.AstrumDeus.AstrumDeusHead>(), false))
                r.ReportDroprates(deusRates, new DropRateInfoChainFeed(1f));
            Expect(deusRates.Any(r => r.itemId == ModContent.ItemType<Content.Items.Weapons.Ranged.DeadStarsLaserRifle>()), "Astrum Deus lâche la Dead Star's Laser Rifle");
            // 19/11: Aquatic Hypercomputer, one tile per stage, recipes at each stage
            foreach (int stageTile in Content.Tiles.Hypercomputer.HypercomputerTile.StageTiles)
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.requiredTile.Contains(stageTile)),
                    $"recettes du wiki à l'étape {TileLoader.GetTile(stageTile).Name} de l'Aquatic Hypercomputer");
            foreach (int module in Content.Tiles.Hypercomputer.HypercomputerTile.StageItems)
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == module), $"recette du wiki de {Lang.GetItemNameValue(module)}");
            Expect(TileLoader.GetTile(ModContent.TileType<Content.Tiles.Hypercomputer.AquaticHypercomputerFinished>()).AdjTiles.Contains(ModContent.TileType<CalamityMod.Tiles.Furniture.CraftingStations.DraedonsForge>()),
                "l'Aquatic Hypercomputer complet fait Draedon's Forge");
            Expect(WikiNames.FindNPCs("Pyrogen").Contains(ModContent.NPCType<Content.NPCs.Pyrogen.Pyrogen>()), "Pyrogen trouvé par son nom");
            // 13/11: Calamity's Skynamite under the wiki name
            if (ModContent.TryFind<ModItem>("CalamityMod", "Skynamite", out var skynamite))
                Expect(WikiRecipes.ResolveItem("Aero Dynamite") == skynamite.Type, "Skynamite renommée Aero Dynamite");
            int chaoticWall = WikiRecipes.ResolveItem("Chaotic Brick Wall");
            Expect(chaoticWall > 0 && ContentSamples.ItemsByType[chaoticWall].createWall > 0, "Chaotic Brick Wall se pose (mur du wiki)");
            // The Insacred Texts (31/10): dropped by Zombies (5%); Rogue weapon tooltips are in Items.Weapons.Rogue
            var zombieRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(NPCID.Zombie, false))
                r.ReportDroprates(zombieRates, new DropRateInfoChainFeed(1f));
            Expect(zombieRates.Any(r => r.itemId == ModContent.ItemType<Content.Items.Weapons.Magic.TheInsacredTexts>()), "le Zombie lâche The Insacred Texts");
            // Phlegm, Sea Stone Shuriken: their page has no tooltip
            var emptyRogue = ModContent.GetContent<ModItem>().Where(i => i.Mod == Mod && i is CalamityMod.Items.Weapons.Rogue.RogueWeapon
                && i.Name != "Phlegm" && i.Name != "SeaStoneShuriken" && string.IsNullOrWhiteSpace(i.Tooltip.Value)).Select(i => i.Name).ToList();
            Expect(emptyRogue.Count == 0, $"infobulles des armes Rogue ({string.Join(", ", emptyRogue)})");
            Expect(Language.Exists("Mods.CalamityFandom.InsacredTexts.Fic" + (Content.Items.Weapons.Magic.TheInsacredTexts.FicCount - 1)),
                "The Insacred Texts : phrases du clic droit");
            // The page's Slime Puppet Staff (31/10): in Full Fandom, it places slime balls
            int puppetStaff = ModContent.ItemType<CalamityMod.Items.Weapons.Summon.SlimePuppetStaff>();
            Expect((ContentSamples.ItemsByType[puppetStaff].shoot == ModContent.ProjectileType<Content.Projectiles.Summon.SlimePuppetBall>()) == FandomMode.IsFull,
                "Slime Puppet Staff : boules de slime en Full Fandom seulement");
            // Placeable materials (31/10): full block and 1 x 1 bar
            int aeroplate = WikiRecipes.ResolveItem("Aeroplate"), flahium = WikiRecipes.ResolveItem("Flahium Bar");
            Expect(aeroplate > 0 && ContentSamples.ItemsByType[aeroplate].createTile > 0 && Main.tileSolid[ContentSamples.ItemsByType[aeroplate].createTile],
                "Aeroplate se pose (bloc plein)");
            Expect(flahium > 0 && ContentSamples.ItemsByType[flahium].createTile > 0 && Main.tileFrameImportant[ContentSamples.ItemsByType[flahium].createTile],
                "Flahium Bar se pose (barre)");
            // Generic sources from item pages ("any Jungle enemy", "Any Boss"): global rules (Cent Striker missing)
            // (31/10) "Any Boss": one Conquest Fragment per boss, not per worm segment (Calamity flags its segments as bosses),
            // and not twice when the boss's entry already gives it (Desert Scourge)
            int conquest = WikiRecipes.ResolveItem("Conquest Fragment");
            bool GenericDrops(int type, int realLife)
            {
                var npc = new NPC();
                npc.SetDefaults(type);
                npc.whoAmI = 1;
                npc.realLife = realLife;
                var info = new DropAttemptInfo { npc = npc, player = Main.player[0], rng = Main.rand };
                return Main.ItemDropsDB.GetRulesForNPCID(type, true).Except(Main.ItemDropsDB.GetRulesForNPCID(type, false))
                    .OfType<ItemDropWithConditionRule>().Any(r => r.itemId == conquest && r.condition.CanDrop(info));
            }
            // Quantities and chances of the generic rules as the page gives them (1 item; 100% or 10%)
            var genericRules = Main.ItemDropsDB.GetRulesForNPCID(NPCID.KingSlime, true).Except(Main.ItemDropsDB.GetRulesForNPCID(NPCID.KingSlime, false))
                .OfType<ItemDropWithConditionRule>().ToList();
            int noctic = WikiRecipes.ResolveItem("Noctic Reactive Essence");
            Expect(genericRules.Any(r => r.itemId == conquest && r.amountDroppedMinimum == 1 && r.amountDroppedMaximum == 1 && r.chanceNumerator == r.chanceDenominator)
                && genericRules.Where(r => r.itemId == noctic).All(r => r.amountDroppedMaximum == 1 && r.chanceNumerator * 10 == r.chanceDenominator),
                "butin générique : 1 Conquest Fragment à 100 %, 1 Noctic Reactive Essence à 10 %");
            Expect(!GenericDrops(ModContent.NPCType<CalamityMod.NPCs.DesertScourge.DesertScourgeBody>(), 0)
                && !GenericDrops(ModContent.NPCType<CalamityMod.NPCs.DesertScourge.DesertScourgeHead>(), -1)
                && GenericDrops(NPCID.KingSlime, -1),
                "« Any Boss » : pas de Conquest Fragment par segment ni en double (Desert Scourge), un pour King Slime");
            Expect(WikiLoot.GenericAdded.Count >= 14 && WikiLoot.GenericAdded.Any(g => g.Contains("Any Boss")),
                $"butin : {WikiLoot.GenericAdded.Count} sources génériques (« Any Boss », « any Jungle enemy »...)");
            // 24/12: armor sets that fall together, "at least one of the following", page rates in Full Fandom
            List<DropRateInfo> RatesOf(int npc)
            {
                var rates = new List<DropRateInfo>();
                foreach (var rule in Main.ItemDropsDB.GetRulesForNPCID(npc, false))
                    rule.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                return rates;
            }
            var animatronic = RatesOf(WikiNames.FindNPCs("Evil Animatronic").FirstOrDefault());
            Expect(new[] { "Animatronic Head", "Animatronic Torso", "Animatronic Legs" }.All(n => animatronic.Count(r => r.itemId == WikiRecipes.ResolveItem(n)) == 1),
                "butin : les trois pièces de l'Animatronic tombent, une seule fois chacune");
            var voidSet = RatesOf(ModContent.NPCType<Content.NPCs.CeasingVoid.CeasingVoid>());
            Expect(new[] { "God Slayer Chestplate", "God Slayer Leggings" }.All(n => voidSet.Any(r => r.itemId == WikiRecipes.ResolveItem(n) && Math.Abs(r.dropRate - 0.05f) < 0.001f)),
                "butin : l'ensemble God Slayer du Ceasing Void tombe complet (5 %)");
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("au moins un parmi")), "butin : groupes « au moins une de ces armes »");
            var staff = RatesOf(ModContent.NPCType<CalamityMod.NPCs.Abyss.EidolonWyrmHead>()).Where(r => r.itemId == ModContent.ItemType<CalamityMod.Items.Weapons.Magic.EidolonStaff>()).ToList();
            Expect(staff.Count == 1 && Math.Abs(staff[0].dropRate - (FandomMode.IsFull ? 0.1f : 1 / 3f)) < 0.001f && WikiLoot.Rerated.Count > 0 == FandomMode.IsFull,
                $"butin : chance de la page en Full Fandom seulement (Eidolon Staff {staff.FirstOrDefault().dropRate:P1}, {WikiLoot.Rerated.Count} butins)");
            // Same for a boss and its bag; the pieces of an armor set still drop together
            List<DropRateInfo> Give(IEnumerable<IItemDropRule> rules, int item)
            {
                var found = new List<DropRateInfo>();
                foreach (IItemDropRule rule in rules)
                    rule.ReportDroprates(found, new DropRateInfoChainFeed(1f));
                return found.Where(r => r.itemId == item).ToList();
            }
            int nether = ModContent.ItemType<CalamityMod.Items.Materials.TwistingNether>(), signusBag = ModContent.ItemType<CalamityMod.Items.TreasureBags.SignusBag>();
            var fromSignus = Give(Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<CalamityMod.NPCs.Signus.Signus>(), false), nether);
            var fromBag = Give(Main.ItemDropsDB.GetRulesForItemID(signusBag), nether);
            var helm = Give(Main.ItemDropsDB.GetRulesForItemID(signusBag), ModContent.ItemType<CalamityMod.Items.Armor.Vanity.AncientGodSlayerChestplate>());
            Expect(fromSignus.Any(r => r.stackMin == (FandomMode.IsFull ? 2 : 10)) && fromBag.Count == 1 && fromBag[0].stackMax == (FandomMode.IsFull ? 4 : 16)
                && helm.Count == 1 && Math.Abs(helm[0].dropRate - 0.05f) < 0.001f,
                $"butin des boss : quantités de la page en Full Fandom (Twisting Nether {fromSignus.FirstOrDefault().stackMin}, sac {fromBag.FirstOrDefault().stackMax}, plastron {helm.FirstOrDefault().dropRate:P1})");
            // Draedon's Remote (Astrum Aureus): dropped by the ported Armored Digger; Mayhem mode loot kept in Full Fandom
            int remote = WikiRecipes.ResolveItem("Draedon's Remote");
            Expect(remote == ModContent.ItemType<Content.Legacy.Items.SummonItems.DraedonsRemote>(), "Draedon's Remote porté");
            var diggerRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<Content.Legacy.NPCs.NormalNPCs.ArmoredDiggerHead>(), false))
                r.ReportDroprates(diggerRates, new DropRateInfoChainFeed(1f));
            Expect(diggerRates.Any(r => r.itemId == remote), "l'Armored Digger lâche le Draedon's Remote");
            var primeRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(NPCID.SkeletronPrime, false))
                r.ReportDroprates(primeRates, new DropRateInfoChainFeed(1f));
            Expect(primeRates.Any(r => r.itemId == ModContent.ItemType<CalamityMod.Items.Materials.DubiousPlating>()),
                "Skeletron Prime du Draedon's Remote lâche des Dubious Plating");
            // Chess (Brain of Cthulhu, XP-00 Hypnos): each puzzle has its solution according to the engine, and only one
            var mate1Bad = Common.Taming.Chess.ChessPuzzles.Mate1.Count(p => Common.Taming.Chess.ChessPosition.FromFen(p.Fen).MatesInOne().Count != 1);
            var mate2Bad = Common.Taming.Chess.ChessPuzzles.Mate2.Count(p =>
            {
                var pos = Common.Taming.Chess.ChessPosition.FromFen(p.Fen);
                return pos.MatesInOne().Count > 0 || pos.MatesInTwo().Count != 1;
            });
            // Positions possible in a real game (31/10: two white bishops on white squares had been seen)
            var implausible = Common.Taming.Chess.ChessPuzzles.Mate1.Concat(Common.Taming.Chess.ChessPuzzles.Mate2)
                .Select(p => Common.Taming.Chess.ChessPosition.FromFen(p.Fen).IsPlausible(out string why) ? null : $"{p.Fen} ({why})")
                .Where(s => s != null).ToList();
            Expect(implausible.Count == 0, $"Taming : positions d'échecs possibles ({string.Join(" ; ", implausible.Take(3))})");
            Expect(Common.Taming.Chess.ChessPuzzles.Mate1.Count >= 30 && Common.Taming.Chess.ChessPuzzles.Mate2.Count >= 30 && mate1Bad == 0 && mate2Bad == 0,
                $"Taming : problèmes d'échecs ({Common.Taming.Chess.ChessPuzzles.Mate1.Count} mats en un, {Common.Taming.Chess.ChessPuzzles.Mate2.Count} mats en deux, {mate1Bad + mate2Bad} faux)");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ModContent.ItemType<Content.Items.Taming.HolographicChessboard>()),
                "Taming : recette du Holographic Chessboard");
            // Proficiency (31/10): the page's table loaded, Level Meters sold by the Goblin Tinkerer
            var levels = Common.Proficiency.ProficiencyData.Levels;
            Expect(levels.Length == 30 && levels[^1].Required == 50000 && Common.Proficiency.ProficiencyData.LevelOf(99) == 0
                && Common.Proficiency.ProficiencyData.LevelOf(100) == 1 && Common.Proficiency.ProficiencyData.LevelOf(500000) == 30,
                $"proficiency : {levels.Length} niveaux");
            if (NPCShopDatabase.TryGetNPCShop(NPCShopDatabase.GetShopName(NPCID.GoblinTinkerer), out var goblinShop))
                Expect(goblinShop.ActiveEntries.Count(e => e.Item.ModItem is Content.Legacy.Items.Accessories.LevelMeter) == 5, "le Goblin Tinkerer vend les 5 Level Meters");
            else
                Expect(false, "boutique du Goblin Tinkerer introuvable");
            // Elemental armor sets (31/10): class prefix that designates real pieces (helmet, chestplate, leggings)
            var armorSets = ElementData.ArmorAffinity.Where(a => ItemLoader.ItemCount > 0 && Enumerable.Range(ItemID.Count, ItemLoader.ItemCount - ItemID.Count)
                .Select(ItemLoader.GetItem).Where(m => m != null && m.Name.StartsWith(a.prefix, StringComparison.Ordinal))
                .Select(m => m.Item).Count(i => i.headSlot > 0 || i.bodySlot > 0 || i.legSlot > 0) >= 3).Select(a => a.prefix).ToList();
            Expect(armorSets.Count >= 7, $"ensembles d'armure élémentaires trouvés en jeu : {string.Join(", ", armorSets)}");
            Report($"armures élémentaires : {armorSets.Count} ensembles en jeu sur {ElementData.ArmorAffinity.Count} ({string.Join(", ", armorSets)})");
            Report($"éléments : {ElementData.ItemElements.Count} objets et {ElementData.NPCAffinity.Count} PNJ en jeu ; "
                + $"{ElementData.UnresolvedItems.Count} objets et {ElementData.UnresolvedNPCs.Count} PNJ du wiki pas encore dans le jeu");
            string reports = ReportsFolder;
            if (!string.IsNullOrEmpty(reports))
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("# Éléments du wiki sans objet/PNJ en jeu").AppendLine();
                sb.AppendLine("_Généré par l'auto-test._ Contenu pas encore créé, ou nom différent.").AppendLine();
                sb.AppendLine($"## PNJ ({ElementData.UnresolvedNPCs.Count})").AppendLine();
                foreach (string name in ElementData.UnresolvedNPCs.OrderBy(x => x))
                    sb.AppendLine($"- {name}");
                sb.AppendLine().AppendLine($"## Objets ({ElementData.UnresolvedItems.Count})").AppendLine();
                foreach (string name in ElementData.UnresolvedItems.OrderBy(x => x))
                    sb.AppendLine($"- {name}");
                System.IO.File.WriteAllText(System.IO.Path.Combine(reports, "elements_missing.md"), sb.ToString());
            }
        }

        private void CheckMaterials()
        {
            int count = Mod.GetContent<Content.Items.WikiMaterial>().Count();
            Expect(count > 200, $"matériaux du wiki créés : {count}");
            if (Mod.TryFind<ModItem>("AlloyBar", out var alloy))
            {
                Expect(Lang.GetItemNameValue(alloy.Type) == "Alloy Bar", $"nom de AlloyBar : {Lang.GetItemNameValue(alloy.Type)}");
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == alloy.Type && !r.Disabled), "Alloy Bar a une recette");
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.requiredItem.Any(i => i.type == alloy.Type)),
                    "Alloy Bar sert d'ingrédient");
                // The server does not load textures: the file is checked in the .tmod (PNG converted to .rawimg)
                Expect(Mod.FileExists($"Assets/WikiItems/{alloy.Name}.rawimg") || Mod.FileExists($"Assets/WikiItems/{alloy.Name}.png"),
                    "sprite de Alloy Bar");
            }
            else
                Expect(false, "AlloyBar introuvable");
            // Wiki foods (24/10): Titan Finger = Plenty Satisfied for 4 minutes, dropped by Atlas (loot from item pages)
            if (Mod.TryFind<ModItem>("TitanFinger", out var finger))
            {
                var sample = ContentSamples.ItemsByType[finger.Type];
                Expect(sample.buffType == BuffID.WellFed2 && sample.buffTime == 240 * 60 && sample.consumable, $"Titan Finger : buff {sample.buffType}, {sample.buffTime} ticks");
                Expect(!WikiLoot.MissingItems.ContainsKey("Titan Finger"), "Titan Finger trouvé par le butin");
            }
            else
                Expect(false, "TitanFinger introuvable");
            // Wiki wings (24/10): Red Wings = speed 15, acceleration 3, 190 flight time
            if (Mod.TryFind<ModItem>("RedWings", out var redWings))
            {
                int slot = ContentSamples.ItemsByType[redWings.Type].wingSlot;
                var stats = slot > 0 ? ArmorIDs.Wing.Sets.Stats[slot] : default;
                Expect(slot > 0 && stats.FlyTime == 190 && stats.AccRunSpeedOverride == 15f, $"Red Wings : emplacement {slot}, vol {stats.FlyTime}, vitesse {stats.AccRunSpeedOverride}");
            }
            else
                Expect(false, "RedWings introuvable");
            // Giant Yharim Bar on the ground (the wiki's "The item in-game" image), pickup included: hitbox x16
            if (Mod.TryFind<ModItem>("YharimBar", out var yharim))
                Expect(ContentSamples.ItemsByType[yharim.Type].width == 480, $"largeur de Yharim Bar au sol : {ContentSamples.ItemsByType[yharim.Type].width}");
            else
                Expect(false, "YharimBar introuvable");
            Report($"matériaux : {count} objets créés depuis le wiki");
        }

        private void CheckLegacy()
        {
            // Content ported from Calamity 2.0.1.005: findable by its wiki name, part of the wiki recipes.
            // Ports of items Calamity only renamed or remade (decision of 23/10): our version in Full
            // Fandom, Calamity's current item (under the wiki name) in the other modes
            // (Starfall, Seabound Staff, Effluvium Bow: merged on 28/10 by mistake, restored on 29/10)
            var replacedByCalamity = new HashSet<string> { "Night's Gaze", "Seabound Staff", "Effluvium Bow", "Regenator", "Storm Spray",
                "Solar Flare", "Corroslime Staff", "Shock Grenade", "Mana Jelly", "Amidias' Spark", "Energy Staff", "Starfall",
                "Marnite Spear", "Cursed Capper", "Luminous Striker", "The Reaper", "Warbanner of the Sun", "Rusty Medallion",
                "Alchemical Flask", "Red Bow", "Marnite Bayonet", "Elemental Eruption", "God's Bellows", "Terra Flameburster", "Deathwind", "Deathhail Staff", "Thunderstorm",
                "Vermillion Angel", "Virid Vangar" };
            string ExpectedOwner(string name) => replacedByCalamity.Contains(name) && !FandomMode.IsFull ? "CalamityMod" : Mod.Name;
            int gaze = WikiRecipes.ResolveItem("Night's Gaze");
            Expect(gaze > 0 && ItemLoader.GetItem(gaze)?.Mod.Name == ExpectedOwner("Night's Gaze"),
                $"Night's Gaze : {ItemLoader.GetItem(gaze)?.FullName} ({ExpectedOwner("Night's Gaze")} attendu)");
            int zwei = ModContent.ItemType<Content.Items.Weapons.Melee.Zweihandromeda>();
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == zwei && r.requiredItem.Any(i => i.type == gaze)),
                "la recette de Zweihandromeda demande Night's Gaze");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == gaze), "Night's Gaze a une recette");
            // Wiki sprites (tools/gen_sprites.py): present in the .tmod (the server does not apply them)
            Expect(Mod.FileExists("Assets/Overrides/Generated/Items/PearlShard.rawimg"), "sprite du wiki de Conquest Fragment (tous les modes)");
            Expect(Mod.GetFileNames().Count(f => f.StartsWith("Assets/Overrides/Generated/Full/Items/")) > 200, "sprites du wiki réservés au Full Fandom");
            // Sandy Angling Kit: ported, dropped by the Desert Scourge (wiki loot), empties into fishing items
            int kit = WikiRecipes.ResolveItem("Sandy Angling Kit");
            Expect(kit > 0 && ItemLoader.GetItem(kit)?.Mod == Mod, "Sandy Angling Kit porté et trouvable par son nom");
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("Sandy Angling Kit")), "le Desert Scourge lâche le Sandy Angling Kit");
            Expect(kit > 0 && Main.ItemDropsDB.GetRulesForItemID(kit).Count > 0, "le Sandy Angling Kit a un contenu");
            // Ports batch of 22/10: findable by their wiki name, and dropped where the wiki says
            foreach (string name in new[] { "Bleached Angling Kit", "Seabound Staff", "Effluvium Bow", "Regenator", "Storm Spray", "Aquatic Discharge", "Solar Flare", "Diseased Pike", "Crimslime Staff", "Corroslime Staff", "Gehenna", "Shock Grenade", "Mana Jelly", "Fungal Carapace", "Amidias' Spark", "Energy Staff", "Starfall", "Storm Dragoon", "Soul Edge", "Elemental Eruption", "God's Bellows", "Terra Flameburster", "Deathwind", "Deathhail Staff", "Thunderstorm", "Vermillion Angel", "Virid Vangar" })
            {
                int type = WikiRecipes.ResolveItem(name);
                Expect(type > 0 && ItemLoader.GetItem(type)?.Mod.Name == ExpectedOwner(name), $"{name} : {ItemLoader.GetItem(type)?.FullName} ({ExpectedOwner(name)} attendu)");
            }
            // Full Fandom: our Seabound Staff (wiki loot) in the Desert Scourge's table
            if (FandomMode.IsFull && ModContent.TryFind<ModNPC>("CalamityMod", "DesertScourgeHead", out var desertScourge))
            {
                int seabound = WikiRecipes.ResolveItem("Seabound Staff");
                var scourgeRates = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(desertScourge.Type, false))
                    r.ReportDroprates(scourgeRates, new DropRateInfoChainFeed(1f));
                Expect(seabound > 0 && scourgeRates.Any(r => r.itemId == seabound), "le Desert Scourge lâche le Seabound Staff");
            }
            // Batch of 26/10: items that unlock wiki recipes or loot
            foreach (string name in new[] { "Psychotic Amulet", "Disseminator", "Wrath of the Ancients", "Astral Bow", "Lazhar", "Carnage Ray", "Phantom Lance", "Eutrophic Scimitar", "Aftershock", "Sandslasher", "Asteroid Staff", "Lead Core", "Surgical Glove", "Sulfuric Scale", "Flask of Plague", "Plague Balloon", "Microxodonta", "Sea Shell", "Mirage Jelly (item)", "Inverted Gar", "Glacial Crusher", "Trash of Magnus", "Blow Pipe", "The Needler", "Disease", "Reemergence", "Phlegm", "Toxic Wisdom", "Poison I-Bee", "Decomposition", "Metal Ball", "Sewer Brewer", "Terra-cotta", "Blood Clot Staff" })
            {
                int type = WikiRecipes.ResolveItem(name);
                Expect(type > 0 && ItemLoader.GetItem(type)?.Mod == Mod, $"{name} porté : {ItemLoader.GetItem(type)?.FullName}");
                Expect(!WikiRecipes.Missing.ContainsKey("objet : " + name) && !WikiLoot.MissingItems.ContainsKey(name), $"{name} n'est plus introuvable");
            }
            // Batch of 29/10: shortswords removed before 2.0.1.005 (Shortstrike table), ported as stabbing with their Shortflurry
            foreach (string name in new[] { "Leeching Dagger", "Bloody Rupture", "Ancient Shiv", "Eutrophic Shank", "Tomatus", "Night's Stabber", "Caliburn", "True Caliburn", "True Night's Stabber", "Terra Shiv", "Wulfrum Leech Dagger" })
            {
                int type = WikiRecipes.ResolveItem(name);
                Expect(type > 0 && ItemLoader.GetItem(type)?.Mod == Mod, $"{name} porté : {ItemLoader.GetItem(type)?.FullName}");
                Expect(type > 0 && Common.Shortstrike.ShortstrikeData.ByItem.ContainsKey(type), $"{name} a son Shortflurry du tableau");
                Expect(type > 0 && Content.Shortstrike.ShortflurryRealClone.CanClone(ContentSamples.ItemsByType[type].shoot), $"{name} : clone de Shortflurry réel (estoc)");
            }
            // Batch of 29/10 (2): simple items removed before 2.0.1.005
            foreach (string name in new[] { "Blood Relic", "Wulfrum Axe", "Wulfrum Hammer", "Waraxe", "Warblade", "Corrupted Crusher Blade", "Crimson Crusher Blade", "Mandible Claws", "Mandible Bow", "Raider's Glory", "Bittercold Staff", "Shadowdrop Staff", "Hell Burst" })
            {
                int type = WikiRecipes.ResolveItem(name);
                Expect(type > 0 && ItemLoader.GetItem(type)?.Mod == Mod, $"{name} porté : {ItemLoader.GetItem(type)?.FullName}");
            }
            // Batch of 29/10 (3): weapons removed in June-July 2022, wiki recipes; Sylvan Slasher from the Bandit
            foreach (string name in new[] { "Crystal Blade", "Temporal Floe Sword", "Marnite Spear", "Sylvan Slasher", "Animus", "Blade of Enmity", "Brimlash Buster", "Phoenix Blade", "Trinity", "Fulguration Halberd", "Mariana", "Aquatic Dissolution", "Impaler", "Spectre Rifle", "Star Cannon EX", "Hadopelagic Echo", "Crystal Flare Staff", "Marked Magnum", "Revivify Potion", "Dualpoon", "Triploon", "Exo Gladius", "Cursed Capper", "Luminous Striker", "The Reaper", "Warbanner of the Sun", "Rusty Medallion", "Alchemical Flask", "Red Bow", "Seabow", "Redtide Sword", "Seashell Boomerang", "Urchin Spear", "Urchin Flail", "Wulfrum Blade", "Wulfrum Bow", "Wulfrum Staff", "Marnite Bayonet", "Charged Dart Blaster", "Lazinator", "Acceleration Round", "Cadance Potion", "Crumbling Potion", "Shattering Potion", "Frigid Bulwark" })
            {
                int type = WikiRecipes.ResolveItem(name);
                Expect(type > 0 && ItemLoader.GetItem(type)?.Mod.Name == ExpectedOwner(name), $"{name} : {ItemLoader.GetItem(type)?.FullName} ({ExpectedOwner(name)} attendu)");
                if (!new[] { "Sylvan Slasher", "The Reaper", "Warbanner of the Sun", "Red Bow", "Urchin Flail" }.Contains(name))
                    Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == type), $"{name} a une recette");
            }
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("Crystal Blade")), "le Crystal Crawler lâche la Crystal Blade");
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("Quasar")), "Astrum Deus lâche la Quasar");
            // 30/10: Arcanum of the Void (Ceaseless Void's bag), Microcell Cut (created), Exo Gladius (wiki recipe)
            if (ModContent.TryFind<ModItem>("CalamityMod", "CeaselessVoidBag", out var voidBag))
            {
                var bagRates = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForItemID(voidBag.Type))
                    r.ReportDroprates(bagRates, new DropRateInfoChainFeed(1f));
                Expect(bagRates.Any(r => r.itemId == ModContent.ItemType<Content.Legacy.Items.Accessories.ArcanumoftheVoid>()), "le sac du Ceaseless Void contient l'Arcanum of the Void");
            }
            int microcell = WikiRecipes.ResolveItem("Microcell Cut");
            Expect(microcell > 0 && ItemLoader.GetItem(microcell)?.Mod == Mod, "Microcell Cut trouvable par son nom");
            int jam = WikiRecipes.ResolveItem("Purified Jam");
            Expect(jam > 0 && ItemLoader.GetItem(jam)?.Mod == Mod, "Purified Jam porté");
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("Purified Jam")), "The Slime God lâche la Purified Jam");
            Expect(Content.Legacy.Buffs.Potions.Invincible.Immunities.Length >= 37, $"Invincible : {Content.Legacy.Buffs.Potions.Invincible.Immunities.Length} immunités (38 attendues)");
            int flameblaster = WikiRecipes.ResolveItem("Brimstone Flameblaster");
            Expect(flameblaster > 0 && ItemLoader.GetItem(flameblaster)?.Mod == Mod, "Brimstone Flameblaster porté");
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("Brimstone Flameblaster")), "Cataclysm lâche le Brimstone Flameblaster");
            if (NPCShopDatabase.TryGetNPCShop(NPCShopDatabase.GetShopName(ModContent.NPCType<CalamityMod.NPCs.TownNPCs.SeaKing>()), out var seaKingShop))
                Expect(seaKingShop.ActiveEntries.Any(e => e.Item.type == ModContent.ItemType<Content.Legacy.Items.Weapons.Ranged.CoralCannon>()), "le Sea King vend le Coral Cannon");
            else
                Expect(false, "boutique du Sea King introuvable");
            if (ModContent.TryFind<ModNPC>("CalamityMod", "Bandit", out var bandit) && NPCShopDatabase.TryGetNPCShop(NPCShopDatabase.GetShopName(bandit.Type), out var banditShop))
            {
                int sylvan = ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.SylvanSlasher>();
                Expect(banditShop.ActiveEntries.Any(e => e.Item.type == sylvan && e.Item.shopCustomPrice == Item.buyPrice(platinum: 5)), "le Bandit vend la Sylvan Slasher (5 platine)");
                Expect(banditShop.ActiveEntries.Any(e => e.Item.type == ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.BouncingBetty>()), "le Bandit vend la Bouncing Betty");
                Expect(banditShop.ActiveEntries.Any(e => e.Item.type == ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.LatcherMine>()), "le Bandit vend la Latcher Mine");
                Expect(banditShop.ActiveEntries.Any(e => e.Item.type == ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.WalkingCane>() && e.Item.shopCustomPrice == Item.buyPrice(gold: 25)),
                    "le Bandit vend la Slick Cane (25 or)");
            }
            else
                Expect(false, "boutique du Bandit introuvable");
            // The General (30/11): shop resolved by wiki names, Halberd in Cosmilite Coins after DoG
            var generalShop = new Item[40];
            ModContent.GetInstance<Content.NPCs.TheGeneral.TheGeneral>().ModifyActiveShop(Content.NPCs.TheGeneral.TheGeneral.ShopName, generalShop);
            foreach (int t in new[] { ModContent.ItemType<Content.Items.Weapons.Lot1130.Snowgrave>(), ModContent.ItemType<Content.Items.Weapons.Lot1130.WreathofBelial>(),
                ModContent.ItemType<CalamityMod.Items.Potions.Food.DeliciousMeat>() })
                Expect(generalShop.Any(i => i != null && i.type == t), $"The General vend {Lang.GetItemNameValue(t)}");
            Expect(Content.NPCs.TheGeneral.GeneralSystem.CosmiliteCurrency >= 0, "monnaie Cosmilite Coin enregistrée");
            Expect(Terraria.Localization.Language.Exists("Mods.CalamityFandom.NPCs.TheGeneral.Dialogue.Witch"), "répliques de The General");
            // Stamina (30/11, 2nd feedback): Balance/stamina.json reliefs in Calamity++ only
            var staminaBalance = Common.Stamina.StaminaBalance.Current;
            Expect(Config.FandomMode.IsPlus
                ? staminaBalance.LossDivisor == 1.5f && staminaBalance.FlightLoss == 20f && staminaBalance.RestPerSecond > 0f && staminaBalance.Draught
                : staminaBalance.LossDivisor == 1f && staminaBalance.FlightLoss == 90f && staminaBalance.RestPerSecond == 0f && !staminaBalance.Draught,
                $"Stamina : valeurs du mode ({staminaBalance.LossDivisor}, {staminaBalance.FlightLoss})");
            // Frozen Hell (01/12): biome, frozen blocks (Frozen Hellstone at pickaxe power 280), biome enemies
            Expect(Content.Biomes.FrozenHellSystem.AshType > 0 && Content.Biomes.FrozenHellSystem.HellstoneType > 0, "Frozen Hell : Frozen Ash et Frozen Hellstone se posent");
            Expect(TileLoader.GetTile(Content.Biomes.FrozenHellSystem.HellstoneType)?.MinPick == 280, "Frozen Hellstone : pioche 280");
            Expect(WikiLoot.Added.Any(a => a.what.Contains("Demonic Bone Ash") && a.npc == ModContent.NPCType<Content.NPCs.BronzeSerpent.BronzeSerpentHead>()), "Bronze Serpent lâche de la Demonic Bone Ash");
            // Snowman (01/12): shop in Chips, Black Jack rules
            var snowShop = new Item[40];
            ModContent.GetInstance<Content.NPCs.Snowman.Snowman>().ModifyActiveShop(Content.NPCs.Snowman.Snowman.ShopName, snowShop);
            Expect(Content.NPCs.Snowman.SnowmanSystem.ChipCurrency >= 0, "monnaie Chip enregistrée");
            Expect(snowShop.Any(i => i != null && i.type == ModContent.ItemType<Content.NPCs.Snowman.Chip>()), "le Snowman vend des Chips");
            Expect(snowShop.Any(i => i != null && i.type == ItemID.GoldRing && i.shopCustomPrice == 60 && i.shopSpecialCurrency == Content.NPCs.Snowman.SnowmanSystem.ChipCurrency), "Gold Ring : 60 Chips");
            {
                Expect(Content.NPCs.Snowman.BlackjackUI.Value(new[] { 1, 10, 11 }) == 21 && Content.NPCs.Snowman.BlackjackUI.Value(new[] { 1, 1 }) == 22
                    && Content.NPCs.Snowman.BlackjackUI.Value(new[] { 1, 11 }) == 21, "Black Jack : valeur des mains (As 1 ou 11)");
                Expect(Content.NPCs.Snowman.BlackjackUI.PlayerWins(22, 21, false) && !Content.NPCs.Snowman.BlackjackUI.PlayerWins(22, 22, false)
                    && !Content.NPCs.Snowman.BlackjackUI.PlayerWins(20, 20, false) && !Content.NPCs.Snowman.BlackjackUI.PlayerWins(23, 25, false)
                    && Content.NPCs.Snowman.BlackjackUI.PlayerWins(18, 23, false) && !Content.NPCs.Snowman.BlackjackUI.PlayerWins(21, 18, true),
                    "Black Jack : règles de la page (22, sauts, égalités au Snowman)");
            }
            // Portages (01/12, lot 14)
            foreach (string w in new[] { "Frigid Bar", "Frostspark Bullet", "Reaver Helmet", "Reaver Mask" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            Expect(WikiLoot.Added.Any(a => a.what.Contains("Frigid Bar")), "Cryogen lâche des Frigid Bars");
            // Portages (01/12, lot 13)
            foreach (string w in new[] { "Aeries", "Skullmasher", "Ancient Crusher", "Crimsaber", "Heart Rapier", "Demonic Pitchfork", "Shroomerang" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            Expect(WikiLoot.Added.Any(a => a.what.Contains("Shroomerang")), "Crabulon lâche le Shroomerang");
            // Outils (01/12, lot 12)
            foreach (string w in new[] { "Armageddon", "Iron Heart", "Daylight", "Moonlight", "Defiled Feather", "Charger Test Item" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            // Coverings (01/12, lot 11)
            foreach (string w in new[] { "Determination Breaker", "Brain of the Legendary", "Jewel Core", "Void Artifact", "Butcher's Glove" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            // Devil of Vehemence (03/12): Vehement Prayer (recipe added), loot (Vehemence)
            int prayer = ModContent.ItemType<Content.NPCs.Vehemence.VehementPrayer>();
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == prayer), "recette de la Vehement Prayer");
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.Vehemence.DevilofVehemence>()) || Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<Content.NPCs.Vehemence.DevilofVehemence>(), false).Count > 0,
                "le Devil of Vehemence a un butin");
            // Sigmund (03/12): the page's loot (Nether, Steel Kunai)
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.Sigmund.Sigmund>() && a.what.Contains("Nether")), "Sigmund lâche du Nether");
            // Ceasing Void (03/12): the page's loot, Taming
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.CeasingVoid.CeasingVoid>() && a.what.Contains("Steel Blade")), "le Ceasing Void lâche la Steel Blade");
            // Aquatic Shardstone (03/12): loot of The Forbidden Lantern (the item's page)
            Expect(WikiRecipes.ResolveItem("Aquatic Shardstone") == ModContent.ItemType<Content.Items.Accessories.Lot1203.AquaticShardstone>(), "Aquatic Shardstone trouvable par son nom");
            Expect(WikiLoot.Added.Any(a => a.what.Contains("Aquatic Shardstone")), "The Forbidden Lantern lâche l'Aquatic Shardstone");
            // Quantum Flahium Militia Device (03/12): wiki recipe (Draedon's Forge)
            int militia = ModContent.ItemType<Content.Items.Accessories.Lot1203.QuantumFlahiumMilitiaDevice>();
            Expect(WikiRecipes.ResolveItem("Quantum Flahium Militia Device") == militia, "Quantum Flahium Militia Device trouvable par son nom");
            // Rampart of Deicide (03/12): wiki recipe (Rampart of Deities, Deicide, Catarachedrae, Bloodred Reactive Core)
            int rampart = ModContent.ItemType<Content.Items.Accessories.Lot1203.RampartofDeicide>();
            Expect(WikiRecipes.ResolveItem("Rampart of Deicide") == rampart, "Rampart of Deicide trouvable par son nom");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == rampart), "recette du Rampart of Deicide");
            // Agent (03/12): items given (harpoon + another one), lines
            Expect(Content.NPCs.Agent.Agent.Gifts(Main.player[0]).Count >= 1, "l'Agent donne au moins un harpon");
            Expect(Terraria.Localization.Language.Exists("Mods.CalamityFandom.NPCs.Agent.Dialogue.Storm1"), "répliques de l'Agent");
            // The Verboten One (03/12): effects of its ingredients
            var verboten = Content.Items.Accessories.Lot1203.TheVerbotenOne.Resolved;
            Report($"The Verboten One : {verboten.Count}/{Content.Items.Accessories.Lot1203.TheVerbotenOne.Ingredients.Length} ingrédients trouvés");
            Expect(verboten.Count >= 12, $"The Verboten One : au moins 12 ingrédients en jeu ({verboten.Count})");
            // Furniture of 03/12: Condenser (recipe added), Plague Torch (wiki recipe), effigies
            foreach (string w in new[] { "Condenser", "Plague Torch", "Astral Effigy", "Hallow Effigy" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            int condenser = ModContent.ItemType<Content.Tiles.Furniture.Condenser>(), plagueTorch = ModContent.ItemType<Content.Tiles.Furniture.PlagueTorch>();
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == condenser), "recette du Condenser");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == plagueTorch && r.createItem.stack == 3), "recette de la Plague Torch (3)");
            // The Condenser's only recipe: Condensed Acid, item without a page (docs/OBJETS_CITES.md): the station only
            Expect(ContentSamples.ItemsByType[condenser].createTile == ModContent.TileType<Content.Tiles.Furniture.CondenserTile>(), "le Condenser se pose");
            // Weapons of 03/12: Li'l Mine (The Plaguebringer Goliath), Bundle o' Bones, Pine's Penetrator (The General)
            foreach (string w in new[] { "Li'l Mine", "Bundle o' Bones", "Pine's Penetrator" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            Expect(WikiLoot.Added.Any(a => a.what.Contains("Li'l Mine")), "The Plaguebringer Goliath lâche la Li'l Mine");
            var generalShop1203 = new Item[40];
            ModContent.GetInstance<Content.NPCs.TheGeneral.TheGeneral>().ModifyActiveShop("Shop", generalShop1203);
            Expect(generalShop1203.Any(i => i != null && i.type == ModContent.ItemType<Content.Items.Weapons.Lot1203.PinesPenetrator>()), "The General vend le Pine's Penetrator");
            // Winter Soldier armor (03/12): sold by The General after the Moon Lord (shop resolved by name)
            foreach (string w in new[] { "Winter Soldier's Visage", "Winter Soldier's Chestplate", "Winter Soldier's Leggings" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            // Conclave Crossfire (03/12): Tactical Shotgun + 7 Vortex Fragments at the Ancient Manipulator (added to our wiki)
            int conclave = ModContent.ItemType<Content.Items.Weapons.Ranged.ConclaveCrossfire>();
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == conclave && r.HasIngredient(ItemID.TacticalShotgun)), "recette de la Conclave Crossfire");
            // Cyber armor (03/12): recipes added to our wiki (Mythril Anvil), invisible minecart mount
            foreach (int cyber in new[] { ModContent.ItemType<Content.Items.Armor.CyberHead>(), ModContent.ItemType<Content.Items.Armor.CyberBooster>(), ModContent.ItemType<Content.Items.Armor.CyberSkates>() })
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == cyber), $"recette de {Lang.GetItemNameValue(cyber)}");
            Expect(MountID.Sets.Cart[ModContent.MountType<Content.Mounts.CyberGrindMount>()], "glisse Cyber = wagonnet");
            // Forgotten Chest and Sea-Imbued Key (03/12): key crafted at the Eutrophic Shelf (wiki recipe)
            int seaKey = WikiRecipes.ResolveItem("Sea-Imbued Key");
            Expect(seaKey == ModContent.ItemType<Content.Tiles.SunkenSea.SeaImbuedKey>() && Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == seaKey), "recette de la Sea-Imbued Key");
            Expect(WikiRecipes.ResolveItem("Forgotten Chest") == ModContent.ItemType<Content.Tiles.SunkenSea.ForgottenChest>(), "Forgotten Chest trouvable par son nom");
            // Town Slimes (03/12): six town slimes and the Strange Meteorite
            foreach (var slime in new[] { ModContent.NPCType<Content.NPCs.TownSlimes.NinjaSlime>(), ModContent.NPCType<Content.NPCs.TownSlimes.Cataraslime>(),
                ModContent.NPCType<Content.NPCs.TownSlimes.AstroSlime>(), ModContent.NPCType<Content.NPCs.TownSlimes.ToxicSlime>(),
                ModContent.NPCType<Content.NPCs.TownSlimes.StiriaticSlime>(), ModContent.NPCType<Content.NPCs.TownSlimes.ThreateningSlime>() })
                Expect(NPCID.Sets.IsTownSlime[slime] && ContentSamples.NpcsByNetId[slime].townNPC, $"slime de ville {Lang.GetNPCNameValue(slime)}");
            Expect(WikiNames.FindNPCs("Stiriatic Walkie").Count > 0 && WikiRecipes.ResolveItem("Stiriatic Bar") > 0, "Stiriatic Walkie et Stiriatic Bar (Stiriatic Slime)");
            Expect(ModContent.TryFind<ModItem>("CalamityMod", "SulphurousCrate", out _), "caisse du Sulphurous Sea (Toxic Slime)");
            // Mega Flocko and Green Phantom (03/12)
            Expect(WikiNames.FindNPCs("Mega Flocko").Contains(ModContent.NPCType<Content.NPCs.Lot1203.MegaFlocko>())
                && WikiNames.FindNPCs("Green Phantom").Contains(ModContent.NPCType<Content.NPCs.Lot1203.GreenPhantom>()), "Mega Flocko et Green Phantom trouvés par leur nom");
            Expect(ModContent.TryFind<ModNPC>("CalamityMod", "PhantomSpirit", out var phantom) && phantom.Name.StartsWith("PhantomSpirit"), "Phantom Spirit de Calamity (Green Phantom)");
            // Divine Hunters Staff and Rusty Flamethrower (03/12)
            int rustyFlamethrower = WikiRecipes.ResolveItem("Rusty Flamethrower");
            Expect(rustyFlamethrower == ModContent.ItemType<Content.Items.Weapons.Ranged.RustyFlamethrower>()
                && Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == rustyFlamethrower), "recette du Rusty Flamethrower");
            Expect(WikiRecipes.ResolveItem("Divine Hunters Staff") == ModContent.ItemType<Content.Items.Weapons.Summon.DivineHuntersStaff>()
                && ContentSamples.ProjectilesByType[ModContent.ProjectileType<Content.Projectiles.Summon.Artemilite>()].minionSlots
                 + ContentSamples.ProjectilesByType[ModContent.ProjectileType<Content.Projectiles.Summon.Apollite>()].minionSlots == 6f, "Divine Hunters Staff : 6 places");
            // Supreme Barrier (03/12): recipe in Calamity++ only, Calamity's immunities found
            int supremeBarrier = ModContent.ItemType<Content.Items.Accessories.Lot1203.SupremeBarrier>();
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == supremeBarrier), "recette de la Supreme Barrier (condition Calamity++)");
            foreach (string buff in new[] { "SulphuricPoisoning", "ArmorCrunch", "BrainRot", "BurningBlood", "BrimstoneFlames", "Nightwither", "HolyFlames", "GodSlayerInferno" })
                Expect(ModContent.TryFind<ModBuff>("CalamityMod", buff, out _), $"Supreme Barrier : debuff {buff} de Calamity");
            // Catfish, Godslayerling, Blank Stare, Greedy Chest (03/12)
            Expect(WikiNames.FindNPCs("Catfish (enemy)").Contains(ModContent.NPCType<Content.NPCs.Lot1203.Catfish>())
                && WikiNames.FindNPCs("Godslayerling").Contains(ModContent.NPCType<Content.NPCs.Lot1203.Godslayerling>()), "Catfish et Godslayerling trouvés par leur page");
            Expect(WikiRecipes.ResolveItem("Blank Stare") == ModContent.ItemType<Content.Items.Armor.Vanity.BlankStare>()
                && WikiRecipes.ResolveItem("Greedy Chest") == ModContent.ItemType<Content.Items.Placeables.GreedyChest>(), "Blank Stare (Tall Man) et Greedy Chest (Snowman) trouvés par leur nom");
            // Dragon, Giant Skeleton (03/12): found by their page (WikiLoot, /wikispawn)
            Expect(WikiNames.FindNPCs("Dragon").Contains(ModContent.NPCType<Content.NPCs.Lot1203.Dragon>())
                && WikiNames.FindNPCs("Giant Skeleton").Contains(ModContent.NPCType<Content.NPCs.Lot1203.GiantSkeleton>()), "Dragon et Giant Skeleton trouvés par leur page");
            Expect(Content.NPCs.Lot1203.GiantSkeletonEvent.Odds(0) == 750_000 && Content.NPCs.Lot1203.GiantSkeletonEvent.Odds(5 * 3600) == 700_000
                && Content.NPCs.Lot1203.GiantSkeletonEvent.Odds(1_000_000) == 50_000, "chances de l'événement des Giant Skeletons");
            // The Turtle and Arc (03/12): town NPCs, shops resolved
            foreach (var (page, type) in new[] { ("The Turtle", ModContent.NPCType<Content.NPCs.Lot1203Town.TheTurtle>()), ("Arc", ModContent.NPCType<Content.NPCs.Lot1203Town.Arc>()) })
                Expect(WikiNames.FindNPCs(page).Contains(type) && ContentSamples.NpcsByNetId[type].townNPC, $"PNJ de ville {page}");
            foreach (string sold in new[] { "Rocket Launcher", "Artisan Loaf", "Phantoplasm", "Ruinous Soul", "Ancient Shiv", "Blue Moon", "Staff of Necrosteocytes", "Shinobi Blade", "Keelhaul" })
                Expect(WikiRecipes.ResolveItem(sold) > 0, $"boutique The Turtle / Arc : {sold}");
            // Voidseer Mole (03/12): Calamity's named hammers found
            Expect(WikiNames.FindNPCs("Voidseer Mole").Contains(ModContent.NPCType<Content.NPCs.Lot1203.VoidseerMole>()), "Voidseer Mole trouvée par sa page");
            foreach (string hammer in new[] { "FallenPaladinsHammer", "Pwnagehammer", "TriactisTruePaladinianMageHammerofMight" })
                Expect(ModContent.TryFind<ModItem>("CalamityMod", hammer, out _), $"Voidseer Mole : marteau {hammer} de Calamity");
            // Unstable Calamity (03/12): found by its page, Taming registered, Calamity's Awakening, Calamitea dropped
            Expect(WikiNames.FindNPCs("Unstable Calamity").Contains(ModContent.NPCType<Content.NPCs.UnstableCalamity.UnstableCalamity>()), "Unstable Calamity trouvée par sa page");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.UnstableCalamity.UnstableCalamity.TamingKey) != null, "Taming de l'Unstable Calamity");
            Expect(ModContent.TryFind<ModItem>("CalamityMod", "LoreAwakening", out _), "Awakening (invocation de l'Unstable Calamity)");
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.UnstableCalamity.UnstableCalamity>() && a.what.Contains("Calamitea")), "Unstable Calamity lâche du Calamitea");
            // Ogswarm (03/12): the event's enemies found, Darkscule by its class
            foreach (string og in new[] { "Ogsculian Burrower", "Nightmare Burrower", "Bloody Burrower", "Heavenly Ogsculite" })
                Expect(WikiNames.FindNPCs(og).Count > 0, $"Ogswarm : {og}");
            Expect(WikiNames.FindNPCs("Darkscule").Contains(ModContent.NPCType<Content.NPCs.Ogswarm.Darkscule>()), "Darkscule trouvé par sa page");
            // Burrowers (03/12): dedicated classes found by their pages
            Expect(WikiNames.FindNPCs("Ogsculian Burrower").Contains(ModContent.NPCType<Content.NPCs.Ogswarm.OgsculianBurrower>()), "Ogsculian Burrower par sa classe");
            Expect(WikiNames.FindNPCs("Bloody Burrower").Contains(ModContent.NPCType<Content.NPCs.Ogswarm.BloodyBurrower>()), "Bloody Burrower par sa classe");
            // The Calamity (03/12): found by its page, Taming, certificates found by their names
            Expect(WikiNames.FindNPCs("The Calamity").Contains(ModContent.NPCType<Content.NPCs.UnstableCalamity.TheCalamity>()), "The Calamity trouvée par sa page");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.UnstableCalamity.TheCalamity.TamingKey) != null, "Taming de The Calamity");
            Expect(WikiRecipes.ResolveItem("Calamitous Certificate EX") == ModContent.ItemType<Content.Items.Misc.CalamitousCertificateEX>(), "Calamitous Certificate EX par son nom");
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.UnstableCalamity.UnstableCalamity>() && a.what.Contains("Certificate EX")), "Unstable Calamity lâche le Certificate EX");
            // Sanguine Shimmer (03/12): special transmutations resolved, Flower of Happiness recipe
            Expect(Common.Shimmer.SanguineShimmer.Special.Count == 2, $"Sanguine Shimmer : 2 transmutations spéciales ({Common.Shimmer.SanguineShimmer.Special.Count})");
            Expect(Common.Shimmer.SanguineShimmer.Special.TryGetValue(ModContent.ItemType<Content.Items.Accessories.Lot1203.FlowerofHappiness>(), out int dead)
                && dead == ModContent.ItemType<Content.Items.Accessories.Lot1203.Deadflower>(), "Sanguine Shimmer : Flower of Happiness → Deadflower");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == ModContent.ItemType<Content.Items.Accessories.Lot1203.FlowerofHappiness>()), "recette de la Flower of Happiness");
            Expect(ItemID.Sets.ShimmerTransformToItem[ModContent.ItemType<Content.Items.Accessories.Lot1203.Deadflower>()] == ModContent.ItemType<Content.Items.Accessories.Lot1203.FlowerofHappiness>(), "Shimmer : Deadflower → Flower of Happiness");
            // Coco's Feather and Ha-pu Fruit (03/12): Shimmer transmutations of Calamity's Rage / Adrenaline items
            foreach (var (from, to) in new[] { ("Electrolyte Gel Pack", "Coco's Feather"), ("Starlight Fuel Cell", "Coco's Feather"), ("Ectoheart", "Coco's Feather"),
                ("Mushroom Plasma Root", "Ha-pu Fruit"), ("Infernal Blood", "Ha-pu Fruit"), ("Red Lightning Container", "Ha-pu Fruit") })
            {
                int a = WikiRecipes.ResolveItem(from), b = WikiRecipes.ResolveItem(to);
                Expect(a > 0 && b > 0 && ItemID.Sets.ShimmerTransformToItem[a] == b, $"Shimmer : {from} → {to}");
            }
            // Profusion (03/12): found by its page, Taming, Oddest Mushroom recipe, wiki loot
            Expect(WikiNames.FindNPCs("Profusion, the Viral God").Contains(ModContent.NPCType<Content.NPCs.Profusion.Profusion>()), "Profusion trouvé par sa page");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.Profusion.Profusion.TamingKey) != null, "Taming de Profusion");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == ModContent.ItemType<Content.Items.SummonItems.OddestMushroom>()), "recette de l'Oddest Mushroom");
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.Profusion.Profusion>() && a.what.Contains("Supreme Healing Potion")), "Profusion lâche des Supreme Healing Potions");
            // Projectiles drawn with an animated image of Terraria: without its frame count, the whole strip is drawn at once
            foreach (ModProjectile proj in ModContent.GetInstance<CalamityFandom>().GetContent<ModProjectile>())
                if (proj.Texture.StartsWith("Terraria/Images/Projectile_") && int.TryParse(proj.Texture["Terraria/Images/Projectile_".Length..], out int image)
                    && Main.projFrames[image] > 1 && Main.projFrames[proj.Type] == 1)
                    Expect(false, $"{proj.Name}: image {image} has {Main.projFrames[image]} frames, projFrames is 1");
                else if (Main.projFrames[proj.Type] == 1 && proj.Texture.StartsWith("CalamityMod/") && ModContent.TryFind("CalamityMod", proj.Texture.Split('/')[^1], out ModProjectile theirs)
                    && theirs.Texture == proj.Texture && Main.projFrames[theirs.Type] > 1)
                    Expect(false, $"{proj.Name}: {proj.Texture} has {Main.projFrames[theirs.Type]} frames, projFrames is 1");
            foreach (ModNPC npc in ModContent.GetInstance<CalamityFandom>().GetContent<ModNPC>())
                if (Main.npcFrameCount[npc.Type] == 1 && (npc.Texture.StartsWith("Terraria/Images/NPC_") && int.TryParse(npc.Texture["Terraria/Images/NPC_".Length..], out int body)
                    ? Main.npcFrameCount[body] : ModContent.TryFind("CalamityMod", npc.Texture.Split('/')[^1], out ModNPC other) && other.Texture == npc.Texture ? Main.npcFrameCount[other.Type] : 1) is int count and > 1)
                    Expect(false, $"{npc.Name}: {npc.Texture} has {count} frames, npcFrameCount is 1");
            // The Cauldron (22/12): found by its page, Taming, loot (items without a page: Calamity++ only)
            int cauldron = ModContent.NPCType<Content.NPCs.TheCauldron.TheCauldron>();
            Expect(WikiNames.FindNPCs("The Cauldron").Contains(cauldron), "The Cauldron found by its page");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.TheCauldron.TheCauldron.TamingKey) != null, "The Cauldron taming");
            // Items without a page never drop in Full Fandom (22/12: the loot of the wiki was added after FullFandomHiding)
            if (FandomMode.IsFull)
            {
                var leaked = new HashSet<string>();
                for (int n = 1; n < NPCLoader.NPCCount; n++)
                {
                    var given = new List<DropRateInfo>();
                    foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(n, false))
                        r.ReportDroprates(given, new DropRateInfoChainFeed(1f));
                    foreach (var r in given.Where(r => FullFandomHiding.PlusOnlyItems.Contains(r.itemId)))
                        leaked.Add($"{Lang.GetItemNameValue(r.itemId)} ({Lang.GetNPCNameValue(n)})");
                }
                Expect(leaked.Count == 0, $"no Calamity++ item drops in Full Fandom ({string.Join(", ", leaked)})");
            }
            var cauldronRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(cauldron, false))
                r.ReportDroprates(cauldronRates, new DropRateInfoChainFeed(1f));
            foreach (string drop in new[] { "Hellstone", "Ash Grass Seeds", "Healing Potion" })
                Expect(WikiLoot.Added.Any(a => a.npc == cauldron && a.what.Contains(drop)), "The Cauldron drops " + drop);
            foreach (string drop in new[] { "Molten Matter", "Molten Bar", "Flame", "Hellrain Staff", "Scorching Dagger", "Perfect Light", "Steamthrower",
                "Magmadrop Staff", "Melt Staff", "Hot Ball", "Cauldron's Contents", "Kevlar Glove", "Burnt Eyeball" })
                Expect(cauldronRates.Any(r => r.itemId == WikiRecipes.ResolveItem(drop)) == !FandomMode.IsFull, $"The Cauldron drops {drop} in Calamity++ only");
            foreach (int made in new[] { ModContent.ItemType<Content.Items.CalamityPlus.Cauldron.BurningBrand>(), ModContent.ItemType<Content.Items.CalamityPlus.Cauldron.MoltenBar>(),
                ModContent.ItemType<Content.Items.CalamityPlus.Cauldron.HotBall>() })
                Expect(Main.recipe.Any(r => !r.Disabled && r.createItem.type == made) == !FandomMode.IsFull, Lang.GetItemNameValue(made) + " can be crafted in Calamity++ only");
            // Astrageldon Slime (22/12): found by its page, Taming, loot, life of both phases
            Expect(WikiNames.FindNPCs("Astrageldon Slime").Contains(ModContent.NPCType<Content.NPCs.AstrageldonSlime.AstrageldonSlime>()), "Astrageldon Slime found by its page");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.AstrageldonSlime.AstrageldonSlime.TamingKey) != null, "Astrageldon Slime taming");
            foreach (string drop in new[] { "Stardust", "Astrageldon Trophy", "Astrageldon Mask" })
                Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.AstrageldonSlime.AstrageldonSlime>() && a.what.Contains(drop)), "Astrageldon Slime drops " + drop);
            // Mirage Mallah (03/12): found by its page, Taming, loot (Terraria's Forbidden Fragment), Canopic Jar depending on the mode
            Expect(WikiNames.FindNPCs("Mirage Mallah").Contains(ModContent.NPCType<Content.NPCs.MirageMallah.MirageMallah>()), "Mirage Mallah trouvé par sa page");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.MirageMallah.MirageMallah.TamingKey) != null, "Taming de Mirage Mallah");
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.MirageMallah.MirageMallah>() && a.what.Contains("Forbidden Fragment")), "Mirage Mallah lâche des Forbidden Fragments");
            {
                bool jar = Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == ModContent.ItemType<Content.Items.CalamityPlus.CanopicJar>());
                Expect(jar == !FandomMode.IsFull, $"Canopic Jar fabricable seulement en Calamity++ ({jar})");
            }
            // Bizhaarim (03/12): found by its page, Taming, immunity to Calamity's Pearl Aura
            Expect(WikiNames.FindNPCs("Twisted Tyrant, Bizhaarim").Contains(ModContent.NPCType<Content.NPCs.Bizhaarim.Bizhaarim>()), "Bizhaarim trouvé par sa page");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.Bizhaarim.Bizhaarim.TamingKey) != null, "Taming de Bizhaarim");
            Expect(NPCID.Sets.SpecificDebuffImmunity[ModContent.NPCType<Content.NPCs.Bizhaarim.Bizhaarim>()][ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.PearlAura>()] == true, "Bizhaarim immunisé à Pearl Aura");
            // Tyrant's Fury and Elysian Guard (03/12): ports, swords and shields found by their wiki names
            foreach (string sword in new[] { "Tyrant Yharim's Ultisword", "True Tyrant's Ultisword" })
                Expect(WikiRecipes.ResolveItem(sword) is int st && st > 0 && new Item(st).TryGetGlobalItem<Content.Legacy.Buffs.StatBuffs.TyrantsFuryItem>(out _), $"Tyrant's Fury : {sword}");
            foreach (string shieldName in new[] { "Elysian Aegis", "Asgardian Aegis" })
                Expect(WikiRecipes.ResolveItem(shieldName) is int ae && ae > 0 && new Item(ae).TryGetGlobalItem<Content.Legacy.Buffs.StatBuffs.ElysianGuardItem>(out _), $"Elysian Guard : {shieldName}");
            // Gem Devourer, Gem Sword, Ash's Cloak (03/12): wiki names, Ash's Cloak dropped by the Bone Serpent
            Expect(WikiRecipes.ResolveItem("Gem Sword") == ModContent.ItemType<Content.Items.Weapons.Melee.GemSword>(), "Gem Sword par son nom");
            Expect(WikiNames.FindNPCs("Gem Devourer").Contains(ModContent.NPCType<Content.NPCs.Lot1203.GemDevourer>()), "Gem Devourer trouvé par sa page");
            Expect(WikiLoot.Added.Any(a => a.npc == NPCID.BoneSerpentHead && a.what.Contains("Ash's Cloak")), "Bone Serpent lâche l'Ash's Cloak");
            // Giant Plantera Bulb (03/12): the Rare Plantera Fruit it drops golden is found by its name
            Expect(WikiRecipes.ResolveItem("Rare Plantera Fruit") > 0, "Rare Plantera Fruit (Giant Plantera Bulb doré)");
            Expect(TileObjectData.GetTileData(ModContent.TileType<Content.Tiles.GiantPlanteraBulb.GiantPlanteraBulbTile>(), 0) is { Width: 8, Height: 9 }, "Giant Plantera Bulb : 8 × 9 cases");
            // Plagued Minecart (03/12): wiki name, minecart, dropped by the Plaguebringer Goliath (Revengeance)
            Expect(WikiRecipes.ResolveItem("Plagued Minecart") == ModContent.ItemType<Content.Items.Mounts.PlaguedMinecart>(), "Plagued Minecart par son nom");
            Expect(MountID.Sets.Cart[ModContent.MountType<Content.Items.Mounts.PlagueCartMount>()], "Plague Cart est un wagonnet");
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<CalamityMod.NPCs.PlaguebringerGoliath.PlaguebringerGoliath>() && a.what.Contains("Plagued Minecart")), "Plaguebringer Goliath lâche le Plagued Minecart");
            // Sky Abyss (03/12): biome blocks found, minimum pickaxe powers from the pages
            foreach (var (block, pick) in new[] { ("SkylacSand", 250), ("SkylacStone", 250), ("Stratostone", 250), ("EssericOre", 300) })
                Expect(Content.Biomes.SkyAbyssSystem.TileOf(block) is int bt && bt > 0 && TileLoader.GetTile(bt).MinPick == pick, $"Sky Abyss : {block} (pioche {pick})");
            // Sky Abyss lower layer (03/12): enemies found by their page, infobox loot
            foreach (string fish in new[] { "Illuminal Crystalfish", "Sky Lacian", "Skylac Dustfish", "Stratosoul" })
            {
                Expect(WikiNames.FindNPCs(fish).Count > 0, $"Sky Abyss : {fish} trouvé par sa page");
                Expect(WikiLoot.Added.Any(a => Lang.GetNPCNameValue(a.npc) == fish), $"Sky Abyss : butin de {fish}");
            }
            // Sky Abyss upper layer (03/12): enemies by their page, Baby Skyline Shark item + critter
            foreach (string fish in new[] { "Skyline Shark", "Hyperfish" })
            {
                Expect(WikiNames.FindNPCs(fish).Count > 0, $"Sky Abyss : {fish} trouvé par sa page");
                Expect(WikiLoot.Added.Any(a => Lang.GetNPCNameValue(a.npc) == fish), $"Sky Abyss : butin de {fish}");
            }
            Expect(WikiRecipes.ResolveItem("Baby Skyline Shark") == ModContent.ItemType<Content.NPCs.SkyAbyss.BabySkylineShark>(), "Baby Skyline Shark par son nom");
            Expect(ContentSamples.NpcsByNetId[ModContent.NPCType<Content.NPCs.SkyAbyss.BabySkylineSharkCritter>()].catchItem == ModContent.ItemType<Content.NPCs.SkyAbyss.BabySkylineShark>(), "Baby Skyline Shark s'attrape");
            // Esserwyrm (03/12): found by its page, infobox loot (moved to the first infobox of our wiki)
            Expect(WikiNames.FindNPCs("Esserwyrm").Contains(ModContent.NPCType<Content.NPCs.SkyAbyss.EsserwyrmHead>()), "Esserwyrm trouvé par sa page");
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.SkyAbyss.EsserwyrmHead>() && a.what.Contains("Esseric Scale")), "Esserwyrm lâche des Esseric Scales");
            Expect(TileLoader.GetTile(ModContent.TileType<Content.NPCs.SkyAbyss.ScalarStone>()).MinPick == 200, "Scalar Stone : pioche 200");
            // Cooldown debuffs (03/12): each one reflects a cooldown that exists in Calamity
            foreach (var cd in Content.Buffs.Cooldowns.ArmorCooldownBuff.All)
                Expect(CalamityMod.Cooldowns.CooldownRegistry.Get(cd.CooldownID) != null, $"Recharge de Calamity : {cd.CooldownID}");
            // Seashatter armor (03/12): 4 pieces found by their name, wiki recipes (Mollusk piece + Shatterite Bar)
            foreach (string piece in new[] { "Seashatter Conch Helmet", "Seashatter Snail Mask", "Seashatter Breastplate", "Seashatter Leggings" })
                Expect(WikiRecipes.ResolveItem(piece) > 0, $"Seashatter armor : {piece} trouvé par son nom");
            Expect(Main.recipe.Any(r => r.createItem.type == ModContent.ItemType<Content.Items.Armor.Seashatter.SeashatterBreastplate>()), "Seashatter Breastplate fabricable");
            // Prototype armor (03/12): 6 pieces found by their name; magic weapon class of the helmets
            foreach (string piece in new[] { "Prototype Dress", "Prototype Springs", "Prototype Siberian Helm", "Prototype Turret Helm", "Prototype Knight Helm", "Prototype Headphoned Helm" })
                Expect(WikiRecipes.ResolveItem(piece) > 0, $"Prototype armor : {piece} trouvé par son nom");
            Expect(Main.recipe.Any(r => r.createItem.type == ModContent.ItemType<Content.Items.Armor.Prototype.PrototypeDress>()), "Prototype Dress fabricable");
            Expect(Content.Items.Armor.Prototype.PrototypePiece.KindOf(ContentSamples.ItemsByType[ItemID.AmethystStaff]) == Content.Items.Armor.Prototype.MagicKind.Wand, "Prototype : Amethyst Staff = baguette");
            // XB-∞ Hekate (03/12): found by its name, wiki recipe (Hellkite + Soul of Plight + Exo Prism); P.G.D.R.: Thanatos' loot
            Expect(WikiRecipes.ResolveItem("XB-∞ Hekate") == ModContent.ItemType<Content.Items.Weapons.Lot1203.XBHekate>(), "XB-∞ Hekate trouvée par son nom");
            Expect(Main.recipe.Any(r => r.createItem.type == ModContent.ItemType<Content.Items.Weapons.Lot1203.XBHekate>()), "XB-∞ Hekate fabricable");
            Expect(WikiRecipes.ResolveItem("P.G.D.R.") == ModContent.ItemType<Content.Items.Weapons.Lot1203.PGDR>(), "P.G.D.R. trouvé par son nom");
            Expect(Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<CalamityMod.NPCs.ExoMechs.Thanatos.ThanatosHead>(), false)
                .Any(r => { var l = new List<DropRateInfo>(); r.ReportDroprates(l, new DropRateInfoChainFeed(1f)); return l.Any(d => d.itemId == ModContent.ItemType<Content.Items.Weapons.Lot1203.PGDR>()); }), "P.G.D.R. dans le butin de Thanatos");
            // Shell Speed Boost (03/12): found by its page; wiki shells in Full Fandom only
            Expect(ModContent.TryFind<ModBuff>("CalamityFandom", "ShellSpeedBoost", out _), "Shell Speed Boost chargé");
            // Wulfrum Armor (03/12): wiki version in Full Fandom only (Hat 0 defense, cannon 10 damage)
            Expect((ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Armor.Wulfrum.WulfrumHat>()].defense == 0) == FandomMode.IsFull, "Wulfrum Hat : 0 défense en Full Fandom seulement");
            Expect((ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Armor.Wulfrum.WulfrumFusionCannon>()].damage == 10) == FandomMode.IsFull, "Fusion cannon : 10 dégâts en Full Fandom seulement");
            // Goozmarie (03/12): found by its page; arrives with the six Town Slimes
            Expect(WikiNames.FindNPCs("Goozmarie").Contains(ModContent.NPCType<Content.NPCs.Goozmarie.Goozmarie>()), "Goozmarie trouvée par sa page");
            Expect(Content.NPCs.Goozmarie.Goozmarie.TownSlimeTypes.Distinct().Count() == 6, "Goozmarie : six Town Slimes attendus");
            // Xeroc (03/12): superboss found by its page; Infinity Orb in its loot (Expert)
            Expect(WikiNames.FindNPCs("The Fallen Ascended Master, Xeroc").Contains(ModContent.NPCType<Content.NPCs.Xeroc.XerocBoss>()), "Xeroc trouvé par sa page");
            Expect(WikiRecipes.ResolveItem("Infinity Orb") == ModContent.ItemType<Content.NPCs.Xeroc.InfinityOrb>(), "Infinity Orb trouvé par son nom");
            Expect(Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<Content.NPCs.Xeroc.XerocBoss>(), false)
                .Any(r => { var l = new List<DropRateInfo>(); r.ReportDroprates(l, new DropRateInfoChainFeed(1f)); return l.Any(d => d.itemId == ModContent.ItemType<Content.NPCs.Xeroc.InfinityOrb>()); }), "Infinity Orb dans le butin de Xeroc");
            // Crabulon (04/12): Mushroom Elemental found by its page, with its wiki loot; passive phase in Full Fandom
            Expect(WikiNames.FindNPCs("Mushroom Elemental").Contains(ModContent.NPCType<Content.NPCs.MushroomElemental.MushroomElemental>()), "Mushroom Elemental trouvé par sa page");
            Expect(Common.WikiData.WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.MushroomElemental.MushroomElemental>()), "butin du wiki : Mushroom Elemental");
            Expect(ContentSamples.NpcsByNetId[ModContent.NPCType<CalamityMod.NPCs.Crabulon.Crabulon>()].TryGetGlobalNPC<Common.NPCs.CrabulonPassive>(out _), "CrabulonPassive posé sur Crabulon");
            // Crabulon, second phase (04/12, Full Fandom): set on Crabulon; Fungi Bomb loaded
            Expect(ContentSamples.NpcsByNetId[ModContent.NPCType<CalamityMod.NPCs.Crabulon.Crabulon>()].TryGetGlobalNPC<Common.NPCs.CrabulonBurrow>(out _), "CrabulonBurrow posé sur Crabulon");
            Expect(ModContent.TryFind<ModProjectile>("CalamityFandom", "FungiBomb", out _), "Fungi Bomb chargée");
            // Meatmetal Sans, wiki attacks (04/12, Full Fandom): set on Sans; Gaster Blaster loaded
            Expect(ModContent.TryFind<ModProjectile>("CalamityFandom", "SansBlaster", out _) && ModContent.TryFind<ModBuff>("CalamityFandom", "BlueDyedSoul", out _), "Gaster Blaster et BDSM chargés");
            // Meatmetal Sans, dialogues (04/12, Full Fandom): Aichmomania allows true melee and Spy
            Expect(!Common.NPCs.SansPlayer.Allowed(new Item(ItemID.WoodenBow)) && Common.NPCs.SansPlayer.Allowed(new Item(ItemID.WoodenSword)) && Common.NPCs.SansPlayer.Allowed(new Item(ItemID.Torch)), "Aichmomania : arc refusé, épée et torche permises");
            Expect(Language.Exists("Mods.CalamityFandom.MeatmetalSansTalk.Speech16") && Language.Exists("Mods.CalamityFandom.MeatmetalSansTalk.Death4"), "Meatmetal Sans : discours et messages de mort");
            // Meatmetal Sans, special attacks (04/12, Full Fandom): box and platform loaded
            Expect(ModContent.TryFind<ModProjectile>("CalamityFandom", "SansBox", out _) && ModContent.TryFind<ModProjectile>("CalamityFandom", "SansPlatform", out _), "Boîte et plateforme de Sans chargées");
            // Meatmetal Sans, modes (04/12, Full Fandom): Handheld Tank and missile loaded
            Expect(ModContent.TryFind<ModProjectile>("CalamityFandom", "SansTankShell", out _) && ModContent.TryFind<ModProjectile>("CalamityFandom", "SansMinuteman", out _), "Obus du Handheld Tank et Minuteman chargés");
            // Goozma (04/12): found by its page with its wiki loot (Auric Sludge Remnant); Taming through the Gel
            Expect(WikiNames.FindNPCs("Goozma").Contains(ModContent.NPCType<Content.NPCs.Goozma.GoozmaBoss>()), "Goozma trouvé par sa page");
            Expect(WikiRecipes.ResolveItem("Auric Sludge Remnant") == ModContent.ItemType<Content.Items.Materials.AuricSludgeRemnant>(), "Auric Sludge Remnant trouvé par son nom");
            Expect(Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<Content.NPCs.Goozma.GoozmaBoss>(), false)
                .Any(r => { var l = new List<DropRateInfo>(); r.ReportDroprates(l, new DropRateInfoChainFeed(1f)); return l.Any(d => d.itemId == ModContent.ItemType<Content.Items.Materials.AuricSludgeRemnant>()); }), "Auric Sludge Remnant dans le butin de Goozma");
            Expect(Content.NPCs.Goozma.GoozmaBoss.VassalTypes.All(t => t > 0), "Goozma : quatre vassaux chargés");
            Expect(Common.Taming.TamingSystem.Entries.Any(e => e.Key == Content.NPCs.Goozma.GoozmaBoss.TamingKey), "Goozma : méthode de Taming");
            // Goozma, phases 2 and 3 (04/12): Servants, Neurons, lasers and death ray loaded
            Expect(ModContent.TryFind<ModNPC>("CalamityFandom", "ServantOfGoozma", out _) && ModContent.TryFind<ModNPC>("CalamityFandom", "GoozmaNeuron", out _), "Servant of Goozma et Goozma Neuron chargés");
            Expect(ModContent.TryFind<ModProjectile>("CalamityFandom", "GoozmaLaser", out _) && ModContent.TryFind<ModProjectile>("CalamityFandom", "GoozmaDeathray", out _), "lasers et rayon de la mort de Goozma chargés");
            // Goozma, after the fight (04/12): copies without Gel (Torch), Flahium Bar items spotted
            Expect(Content.NPCs.Goozma.GoozmaGelRecipes.Copies > 0 && Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ItemID.Torch
                && r.requiredItem.All(i => i.type != ItemID.Gel) && r.Conditions.Any(c => c.Description.Key == "Mods.CalamityFandom.Conditions.GoozmaDowned")),
                $"Goozma : {Content.NPCs.Goozma.GoozmaGelRecipes.Copies} recettes sans Gel après lui (dont la Torch)");
            Expect(Content.NPCs.Goozma.GoozmaFlahiumResistance.FlahiumItems.Count > 0, $"Goozma : {Content.NPCs.Goozma.GoozmaFlahiumResistance.FlahiumItems.Count} objets en Flahium Bar (1 % des dégâts)");
            // The Starborn Moth (04/12): found by its page, Taming, Celestial Geode recipe, loot, Embers of Duality
            {
                int moth = ModContent.NPCType<Content.NPCs.StarbornMoth.StarbornMoth>();
                Expect(WikiNames.FindNPCs("The Starborn Moth").Contains(moth), "The Starborn Moth trouvée par sa page");
                Expect(Common.Taming.TamingSystem.Get(Content.NPCs.StarbornMoth.StarbornMoth.TamingKey) != null, "Taming de The Starborn Moth");
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ModContent.ItemType<Content.Items.SummonItems.CelestialGeode>()), "recette de la Celestial Geode");
                var drops = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(moth, false))
                    r.ReportDroprates(drops, new DropRateInfoChainFeed(1f));
                Expect(drops.Any(d => d.itemId == ModContent.ItemType<Content.Items.Weapons.Magic.Prominence>()) && drops.Any(d => d.itemId == ModContent.ItemType<Content.Items.Potions.SupremeStrangeBrew>()),
                    "butin de The Starborn Moth (Prominence, Supreme Strange Brew)");
                Expect(ModContent.TryFind<ModBuff>("CalamityFandom", "EmbersOfDuality", out _) && ModContent.TryFind<ModNPC>("CalamityFandom", "CelestialSpirit", out _), "Embers of Duality et Celestial Spirit chargés");
            }
            // Empyreon (04/12): found by its page with its wiki loot (Strange Matter), Astral Communicator recipe
            {
                int emp = ModContent.NPCType<Content.NPCs.Empyreon.Empyreon>();
                Expect(WikiNames.FindNPCs("Empyreon").Contains(emp), "Empyreon trouvé par sa page");
                Expect(WikiLoot.Added.Any(a => a.npc == emp && a.what.Contains("Strange Matter")), "Empyreon lâche de la Strange Matter");
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ModContent.ItemType<Content.Items.SummonItems.AstralCommunicator>()), "recette de l'Astral Communicator");
                Expect(ModContent.TryFind<ModNPC>("CalamityFandom", "CelestialEnergy", out _) && ModContent.TryFind<ModProjectile>("CalamityFandom", "CelestialBeam", out _), "Celestial Energy et Celestial Beam chargés");
            }
            // Mechawyrm (04/12): found by its page with its wiki loot, Interplanetary Worm Food recipe
            {
                int worm = ModContent.NPCType<Content.NPCs.Mechawyrm.MechawyrmHead>();
                Expect(WikiNames.FindNPCs("Mechawyrm").Contains(worm), "Mechawyrm trouvé par sa page");
                Expect(WikiLoot.Added.Any(a => a.npc == worm && a.what.Contains("Arean Conduit Plating")), "le Mechawyrm lâche de l'Arean Conduit Plating");
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ModContent.ItemType<Content.Items.SummonItems.InterplanetaryWormFood>()), "recette de l'Interplanetary Worm Food");
            }
            // Cosmic Guardian (04/12, port): found by its page, Cosmilite Slag only after The Devourer of Gods
            {
                int guardian = ModContent.NPCType<Content.Legacy.NPCs.DevourerofGods.CosmicGuardianHead>();
                Expect(WikiNames.FindNPCs("Cosmic Guardian").Contains(guardian), "Cosmic Guardian trouvé par sa page");
                Expect(WikiLoot.Added.Any(a => a.npc == guardian && a.what.Contains("Cosmilite Slag")), "le Cosmic Guardian lâche de la Cosmilite Slag (après DoG)");
            }
            // Distortion Essence Sphere (04/12): real fight (no longer the generated enemy), wiki loot, Cosmic Entangler recipe
            {
                int des = ModContent.NPCType<Content.NPCs.DistortionEssenceSphere.DistortionEssenceSphere>();
                Expect(WikiNames.FindNPCs("Distortion Essence Sphere").SequenceEqual(new[] { des }), "Distortion Essence Sphere : une seule, celle du combat");
                Expect(WikiLoot.Added.Any(a => a.npc == des && a.what.Contains("Phantoplasm")), "la Distortion Essence Sphere lâche du Phantoplasm");
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ModContent.ItemType<Content.Items.SummonItems.CosmicEntangler>()), "recette du Cosmic Entangler");
            }
            // Martian Madness from the Moth (04/12): 12 waves, each wave has enemies that exist; mini-boss points
            Expect(Enumerable.Range(1, 12).All(w => Common.Events.MartianWaves.WaveEnemies(w).Length > 0 && Common.Events.MartianWaves.WaveEnemies(w).All(t => t > 0))
                && Common.Events.MartianWaves.Thresholds.Length == 12, "Martian Madness d'après la Moth : 12 vagues, ennemis chargés");
            Expect(Common.Events.MartianWaves.PointsFor(Common.Events.MartianWaves.DES) == 18 && Common.Events.MartianWaves.PointsFor(Common.Events.MartianWaves.Mechawyrm) == 25,
                "Martian Madness : la sphère vaut 18 points, le Mechawyrm 25 (vagues 5 et 8)");
            // Elemental Spawns (04/12): five variants found by their name, elements of the secondary infoboxes, wiki loot
            {
                int ice = ModContent.NPCType<Content.NPCs.ElementalSpawns.PrimordialIceSpawn>();
                int light = ModContent.NPCType<Content.NPCs.ElementalSpawns.PrimordialLightSpawn>();
                Expect(WikiNames.FindNPCs("Primordial Ice Spawn").Contains(ice), "Primordial Ice Spawn trouvé par son nom");
                Expect(ElementData.NPCAffinity.TryGetValue(ice, out var iceRow) && iceRow[(int)Element.Cold] < 0 && iceRow[(int)Element.Fire] > 0,
                    "Primordial Ice Spawn : résiste au froid, vulnérable au feu (infobox secondaire)");
                Expect(ElementData.NPCAffinity.TryGetValue(light, out var lightRow) && lightRow[(int)Element.Holy] < 0 && lightRow[(int)Element.Unholy] > 0,
                    "Primordial Light Spawn : résiste au sacré, vulnérable à l'impie");
                Expect(WikiLoot.Added.Any(a => a.npc == ice && a.what.Contains("Core of Eleum")), "le Primordial Ice Spawn lâche des Core of Eleum");
                Expect(WikiLoot.Added.Any(a => a.npc == light && a.what.Contains("Orb of Law")), "le Primordial Light Spawn lâche des Orb of Law");
            }
            // La Ruga and Lav'e Rugamarius (04/12): real NPC (no longer the generated enemy), wiki loot, Scorinfestation table
            {
                int ruga = ModContent.NPCType<Content.NPCs.LaRuga.LaRuga>();
                int lave = ModContent.NPCType<Content.NPCs.LaRuga.LaveRugamariusHead>();
                Expect(WikiNames.FindNPCs("La Ruga").SequenceEqual(new[] { ruga }), "La Ruga : une seule, la vraie");
                Expect(WikiLoot.Added.Any(a => a.npc == ruga && a.what.Contains("Terminus")), "La Ruga lâche le Terminus");
                Expect(WikiNames.FindNPCs("Lav'e Rugamarius").Contains(lave), "Lav'e Rugamarius trouvé par son nom");
                Expect(ElementData.NPCAffinity.TryGetValue(lave, out var laveRow) && laveRow[(int)Element.Holy] > 0 && laveRow[(int)Element.Unholy] < 0,
                    "Lav'e Rugamarius : vulnérable au sacré, résiste à l'impie");
                static int Scoria(int type) => Content.NPCs.LaRuga.ScorinfestationPlayer.ScoriaFor(new Item(type));
                Expect(Scoria(ItemID.CopperBroadsword) == ModContent.ItemType<CalamityMod.Items.Weapons.Melee.HellfireFlamberge>()
                    && Scoria(ItemID.WoodenBow) == ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.ContinentalGreatbow>()
                    && Scoria(ItemID.CopperPickaxe) == ModContent.ItemType<CalamityMod.Items.Tools.SeismicHampick>()
                    && Scoria(ItemID.HealingPotion) == ModContent.ItemType<CalamityMod.Items.Placeables.Ores.ScoriaOre>()
                    && Scoria(ItemID.DirtBlock) == WikiRecipes.ResolveItem("Chaotic Brick") && WikiRecipes.ResolveItem("Chaotic Brick") > 0
                    && Scoria(ItemID.Gel) == ModContent.ItemType<CalamityMod.Items.Materials.ScoriaBar>(),
                    "Scorinfestation : épée, arc, pioche, potion, bloc et matériau convertis comme sur la page");
            }
            // Crabulon (04/12): the page's lines, meat route (intoxicated Crabulon), world where it is not finished
            Expect(new[] { "QuoteSummon", "QuoteAttacked", "Quote75", "Phase2", "QuoteDefeated", "QuoteLeft", "Delight" }
                .All(k => Language.Exists("Mods.CalamityFandom.CrabulonMeat." + k)), "Crabulon : toutes les répliques de la page");
            Expect(Common.NPCs.CrabulonIntoxicated.MeatNeeded == int.MaxValue && !Common.NPCs.CrabulonMeatSystem.RouteDone
                && Common.NPCs.CrabulonIntoxicated.Tier() >= 0, "Crabulon intoxiqué : 2 147 483 647 Delicious Meat, route pas encore finie");
            // Yald'xoroath (04/12): superboss found by its page, Nameless Fish of Light by its name, not yet defeated
            Expect(WikiNames.FindNPCs("The Unimaginable Deity, Yald'xoroath").Contains(ModContent.NPCType<Content.NPCs.Yaldxoroath.Yaldxoroath>()),
                "Yald'xoroath trouvé par sa page");
            Expect(WikiRecipes.ResolveItem("Nameless Fish of Light") == ModContent.ItemType<Content.NPCs.Yaldxoroath.NamelessFishofLight>()
                && !Content.NPCs.Yaldxoroath.YaldSystem.Downed, "Nameless Fish of Light trouvé par son nom");
            Expect(Content.NPCs.Yaldxoroath.Yaldxoroath.ShapePoints(0, 100f, 24).Count() == 24 && Content.NPCs.Yaldxoroath.Yaldxoroath.ShapePoints(1, 100f, 24).Count() == 24,
                "Yald'xoroath : formes géométriques complètes (carré, triangle)");
            // Hydra (04/12): Explosive Shotgun Shells and classless in Full Fandom, Calamity's bullets otherwise
            Item hydraSample = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.Hydra>()];
            Expect((hydraSample.useAmmo == ModContent.ItemType<Content.Legacy.Items.Ammo.ExplosiveShells>() && hydraSample.DamageType == DamageClass.Default) == FandomMode.IsFull
                && (hydraSample.useAmmo == AmmoID.Bullet) == !FandomMode.IsFull, "Hydra : Explosive Shotgun Shells en Full Fandom seulement");
            Expect(WikiRecipes.ResolveItem("Explosive Shotgun Shell") == ModContent.ItemType<Content.Legacy.Items.Ammo.ExplosiveShells>(), "Explosive Shotgun Shell trouvée par son nom");
            // Zeratros (04/12): town NPC, shop of the two lore items (taken by their class)
            int zeratros = ModContent.NPCType<Content.NPCs.Zeratros.Zeratros>();
            Expect(WikiNames.FindNPCs("Zeratros").Contains(zeratros) && ContentSamples.NpcsByNetId[zeratros].townNPC, "PNJ de ville Zeratros");
            Expect(NPCShopDatabase.TryGetNPCShop(NPCShopDatabase.GetShopName(zeratros), out var zeratrosShop)
                && zeratrosShop.ActiveEntries.Any(e => e.Item.type == ModContent.ItemType<CalamityMod.Items.LoreItems.LorePrelude>())
                && zeratrosShop.ActiveEntries.Any(e => e.Item.type == ModContent.ItemType<CalamityMod.Items.LoreItems.LoreRequiem>()), "boutique de Zeratros : les deux lore");
            // Wet Rat (04/12): town NPC, The Watered Pew Pew found, not yet found in this world
            int wetRat = ModContent.NPCType<Content.NPCs.WetRat.WetRat>();
            Expect(WikiNames.FindNPCs("Wet Rat").Contains(wetRat) && ContentSamples.NpcsByNetId[wetRat].townNPC
                && WikiRecipes.ResolveItem("The Watered Pew Pew") > 0, "PNJ de ville Wet Rat et sa boutique");
            // Profaned Birb and Provi's Blessing (04/12): town pet, Terraria's "Pet" button, buff texts
            int birb = ModContent.NPCType<Content.NPCs.ProfanedBirb.ProfanedBirb>();
            Expect(WikiNames.FindNPCs("Profaned Birb").Contains(birb) && ContentSamples.NpcsByNetId[birb].townNPC && Language.Exists("UI.PetTheAnimal")
                && Language.Exists("Mods.CalamityFandom.NPCs.ProfanedBirb.Dialogue.SameHouse3") && Language.Exists("Mods.CalamityFandom.Buffs.ProvisBlessing.CrystalHalf"),
                "Profaned Birb et Provi's Blessing");
            // Light Wraith (04/12): town NPC, "Next Target" line for each boss of the list
            int wraith = ModContent.NPCType<Content.NPCs.LightWraith.LightWraith>();
            Expect(WikiNames.FindNPCs("Light Wraith").Contains(wraith) && ContentSamples.NpcsByNetId[wraith].townNPC
                && Language.Exists("Mods.CalamityFandom.NPCs.LightWraith.Dialogue.Target." + Content.NPCs.LightWraith.LightWraith.NextTarget()),
                $"PNJ de ville Light Wraith (prochaine cible : {Content.NPCs.LightWraith.LightWraith.NextTarget()})");
            // Lore items of the mod's bosses (04/12): found by the title "X (Lore)", page text when it exists
            foreach (var (title, type) in new[] { ("The Inventors (Lore)", ModContent.ItemType<Content.Items.Lore.LoreInventors>()),
                ("The Wulfrum Excavator (Lore)", ModContent.ItemType<Content.Items.Lore.LoreWulfrumExcavator>()),
                ("Destroyer of Sanity (Lore)", ModContent.ItemType<Content.Items.Lore.LoreDestroyerofSanity>()),
                ("Pandora, the Hypnotized Witch (Lore)", ModContent.ItemType<Content.Items.Lore.LorePandora>()),
                ("Goozma (Lore)", ModContent.ItemType<Content.Items.Lore.LoreGoozma>()), ("The Exosphere (Lore)", ModContent.ItemType<Content.Items.Lore.LoreExosphere>()),
                ("Profusion (Lore)", ModContent.ItemType<Content.Items.Lore.LoreProfusion>()), ("The Starborn Moth (Lore)", ModContent.ItemType<Content.Items.Lore.LoreStarbornMoth>()),
                ("False Deity God (Lore)", ModContent.ItemType<Content.Items.Lore.LoreFalseDeityGod>()) })
                Expect(WikiRecipes.ResolveItem(title) == type, $"lore : {title}");
            Expect(Language.GetTextValue("Mods.CalamityFandom.Items.Lore.LoreGoozma.Lore").StartsWith("A most chilling upset"), "lore : texte de Goozma");
            // Masks and trophies of the mod's bosses (04/12): found by their name, mask worn, trophy placeable, Moth lore recipe
            foreach (string boss in Content.Items.WikiTrophyItem.Masks)
            {
                int mask = WikiRecipes.ResolveItem(boss + " Mask");
                Expect(mask > 0 && ContentSamples.ItemsByType[mask].headSlot > 0 && ContentSamples.ItemsByType[mask].vanity, $"masque {boss} Mask");
            }
            foreach (string boss in Content.Items.WikiTrophyItem.Trophies)
            {
                int trophy = WikiRecipes.ResolveItem(boss + " Trophy");
                Expect(trophy > 0 && ContentSamples.ItemsByType[trophy].createTile >= TileID.Count, $"trophée {boss} Trophy");
            }
            int mothTrophy = WikiRecipes.ResolveItem("Starborn Moth Trophy");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == ModContent.ItemType<Content.Items.Lore.LoreStarbornMoth>()
                && r.requiredItem.Any(i => i.type == mothTrophy)), "recette du lore du Starborn Moth (trophée)");
            // Profaned Core Fragment (04/12): found by its name, dropped by Providence (first kill), Birb's return blocked without it
            int coreFragment = ModContent.ItemType<Content.NPCs.ProfanedBirb.ProfanedCoreFragment>();
            Expect(WikiRecipes.ResolveItem("Profaned Core Fragment") == coreFragment, "Profaned Core Fragment trouvable par son nom");
            var proviRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<CalamityMod.NPCs.Providence.Providence>(), false))
                r.ReportDroprates(proviRates, new DropRateInfoChainFeed(1f));
            Expect(proviRates.Any(r => r.itemId == coreFragment), "Providence lâche le Profaned Core Fragment");
            {
                bool seen = Content.NPCs.ProfanedBirb.ProfanedBirbSystem.BirbSeen, used = Content.NPCs.ProfanedBirb.ProfanedBirbSystem.FragmentUsed;
                bool proviDown = CalamityMod.DownedBossSystem.downedProvidence;
                var birbNpc = ContentSamples.NpcsByNetId[ModContent.NPCType<Content.NPCs.ProfanedBirb.ProfanedBirb>()].ModNPC;
                CalamityMod.DownedBossSystem.downedProvidence = true;
                Content.NPCs.ProfanedBirb.ProfanedBirbSystem.BirbSeen = true;
                Content.NPCs.ProfanedBirb.ProfanedBirbSystem.FragmentUsed = false;
                bool blocked = !birbNpc.CanTownNPCSpawn(0);
                Content.NPCs.ProfanedBirb.ProfanedBirbSystem.FragmentUsed = true;
                bool back = birbNpc.CanTownNPCSpawn(0);
                Content.NPCs.ProfanedBirb.ProfanedBirbSystem.BirbSeen = false;
                Content.NPCs.ProfanedBirb.ProfanedBirbSystem.FragmentUsed = false;
                bool first = birbNpc.CanTownNPCSpawn(0);
                CalamityMod.DownedBossSystem.downedProvidence = proviDown;
                Content.NPCs.ProfanedBirb.ProfanedBirbSystem.BirbSeen = seen;
                Content.NPCs.ProfanedBirb.ProfanedBirbSystem.FragmentUsed = used;
                Expect(blocked && back && first, "Profaned Birb : première venue libre, retour seulement avec le fragment");
            }
            // Scramodogen (04/12): boss found by its name, shield, soul dropped, tamable, Cryo Key redirected
            int scram = ModContent.NPCType<Content.NPCs.Scramodogen.Scramodogen>();
            Expect(WikiNames.FindNPCs("Scramodogen").Contains(scram) && ContentSamples.NpcsByNetId[scram].boss
                && ContentSamples.NpcsByNetId[ModContent.NPCType<Content.NPCs.Scramodogen.ScramodogenShield>()].lifeMax == 500, "boss Scramodogen et son bouclier");
            var scramRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(scram, false))
                r.ReportDroprates(scramRates, new DropRateInfoChainFeed(1f));
            int scramSoul = ModContent.ItemType<Content.NPCs.Scramodogen.ScramodogensSoul>();
            Expect(scramRates.Any(r => r.itemId == scramSoul) && WikiRecipes.ResolveItem("Scramodogen's Soul") == scramSoul
                && ContentSamples.ItemsByType[scramSoul].wingSlot > 0, "Scramodogen lâche Scramodogen's Soul (ailes)");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.Scramodogen.Scramodogen.TamingKey) != null, "Scramodogen apprivoisable (Jungle)");
            Expect(!Content.NPCs.Scramodogen.ScramodogenSummon.CanSummon(new Player()) || Content.NPCs.Pathogen.PathogenSystem.Downed,
                "Scramodogen : pas d'invocation avant Pathogen");
            // Supreme Cryogen (04/12): boss found by its name, 25,000 HP shards, the page's loot, tamable, summon after Genesis
            int supCryo = ModContent.NPCType<Content.NPCs.SupremeCryogen.SupremeCryogen>();
            Expect(WikiNames.FindNPCs("Supreme Cryogen").Contains(supCryo) && ContentSamples.NpcsByNetId[supCryo].boss
                && ContentSamples.NpcsByNetId[ModContent.NPCType<Content.NPCs.SupremeCryogen.SupremeCryogenShard>()].lifeMax == 25000, "boss Supreme Cryogen et ses éclats");
            var supRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(supCryo, false))
                r.ReportDroprates(supRates, new DropRateInfoChainFeed(1f));
            Expect(supRates.Any(r => r.itemId == ModContent.ItemType<CalamityMod.Items.Accessories.Wings.SoulofCryogen>())
                && supRates.Any(r => r.itemId == ModContent.ItemType<CalamityMod.Items.Weapons.Summon.CryogenicStaff>()), "Supreme Cryogen lâche Soul of Cryogen et Cryogenic Staff");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.SupremeCryogen.SupremeCryogen.TamingKey) != null, "Supreme Cryogen apprivoisable (Underworld)");
            Expect(Common.Events.GenesisEvent.Completed || !Content.NPCs.SupremeCryogen.SupremeCryogenSystem.CanSummon(new Player()), "Supreme Cryogen : pas d'invocation avant l'Elemental Ending");
            // Baron Strait (04/12): biome blocks found, Ocean sides
            Expect(new[] { "Baronsand", "Brinerack", "TanzaniteGlass", "BaronBrine", "BaronauticalPlating" }.All(n => Content.Biomes.BaronStraitSystem.Tile(n) > 0)
                && Content.Biomes.BaronStraitSystem.OceanSide(10) == -1 && Content.Biomes.BaronStraitSystem.OceanSide(Main.maxTilesX - 10) == 1
                && Content.Biomes.BaronStraitSystem.OceanSide(Main.maxTilesX / 2) == 0 && ModContent.GetInstance<Content.Biomes.BaronStraitBiome>() != null,
                "Baron Strait : blocs et côtés de l'Océan");
            // Garon (04/12): boss found by its name, infobox loot, trophy, tamable, Delicious Worm (Calamity++ only)
            int garon = ModContent.NPCType<Content.NPCs.Garon.Garon>();
            Expect(WikiNames.FindNPCs("Garon").Contains(garon) && ContentSamples.NpcsByNetId[garon].boss, "boss Garon");
            var garonRates = new List<DropRateInfo>();
            foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(garon, false))
                r.ReportDroprates(garonRates, new DropRateInfoChainFeed(1f));
            Expect(garonRates.Any(r => r.itemId == WikiRecipes.ResolveItem("Garon Scale Fragment")) && garonRates.Any(r => r.itemId == WikiRecipes.ResolveItem("Garon Trophy")),
                "Garon lâche Garon Scale Fragment et Garon Trophy");
            Expect(Common.Taming.TamingSystem.Get(Content.NPCs.Garon.Garon.TamingKey) != null, "Garon apprivoisable (Delicious Meat)");
            int deliciousWorm = ModContent.ItemType<Content.NPCs.Garon.DeliciousWorm>();
            Expect(FullFandomHiding.HiddenItems.Contains(deliciousWorm) == FandomMode.IsFull
                && Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == deliciousWorm) == !FandomMode.IsFull, "Delicious Worm : Calamity++ seulement, recette du Cooking Pot");
            // Banners of the mod's enemies (04/12): each enemy drops its own, placed it gives back the same item (style)
            int bannerTile = ModContent.TileType<Content.Tiles.WikiBannerTile>();
            foreach (string enemy in Content.Items.WikiBannerItem.Enemies.Except(Content.Items.WikiBannerItem.Retired))
            {
                int bannerItem = WikiRecipes.ResolveItem(enemy + " Banner");
                var bannerNpcs = WikiNames.FindNPCs(enemy);
                Expect(bannerItem > 0 && bannerNpcs.Count > 0 && bannerNpcs.Any(n => Item.BannerToItem(Item.NPCtoBanner(ContentSamples.NpcsByNetId[n].BannerID())) == bannerItem)
                    && TileLoader.GetItemDropFromTypeAndStyle(bannerTile, ContentSamples.ItemsByType[bannerItem].placeStyle) == bannerItem, $"{enemy} Banner : lâchée par {enemy}, posée");
            }
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == WikiRecipes.ResolveItem("Ogscule")
                && r.requiredItem.Any(i => i.type == WikiRecipes.ResolveItem("Ogsculian Burrower Banner"))), "Ogscule : recette du wiki avec l'Ogsculian Burrower Banner");
            // The Big Cheese (04/12): NPC found by its name; Deep Brie (Calamity++ only); Gouda Job
            int bigCheese = ModContent.NPCType<Content.NPCs.BigCheese.TheBigCheese>();
            Expect(WikiNames.FindNPCs("The Big Cheese").Contains(bigCheese) && ContentSamples.NpcsByNetId[bigCheese].townNPC, "PNJ The Big Cheese");
            int brie = ModContent.ItemType<Content.NPCs.BigCheese.DeepBrie>();
            Expect(WikiRecipes.ResolveItem("Deep Brie") == brie && FullFandomHiding.HiddenItems.Contains(brie) == FandomMode.IsFull, "Deep Brie : Calamity++ seulement");
            Expect(WikiRecipes.ResolveItem("Gouda Job") == ModContent.ItemType<Content.NPCs.BigCheese.GoudaJob>(), "Gouda Job");
            // Worm segment elements (04/12): "X Head / Body / Tail" infoboxes applied segment by segment
            int dsHead = ModContent.NPCType<CalamityMod.NPCs.DesertScourge.DesertScourgeHead>();
            int dsBody = ModContent.NPCType<CalamityMod.NPCs.DesertScourge.DesertScourgeBody>();
            Expect(ElementData.NPCAffinity.TryGetValue(dsHead, out var dsHeadRow) && dsHeadRow[(int)Element.Stab] > 0
                && ElementData.NPCAffinity.TryGetValue(dsBody, out var dsBodyRow) && dsBodyRow[(int)Element.Slash] > 0 && dsBodyRow[(int)Element.Stab] == 0,
                "éléments par segment : Desert Scourge Head faible au Stab, Body au Slash");
            Expect(!ElementData.UnresolvedNPCs.Any(t => t.StartsWith("Desert Scourge") || t.StartsWith("Sea Serpent") || t.StartsWith("The Devourer of Gods")
                || t.StartsWith("Armored Digger") || t.StartsWith("XM-05 Thanatos")), "éléments : segments des vers trouvés");
            Expect(ElementData.NPCAffinity.ContainsKey(ModContent.NPCType<CalamityMod.NPCs.SunkenSea.SeaSerpent3>()), "éléments : Sea Serpent Body 2 (SeaSerpent3)");
            Expect(!ElementData.UnresolvedNPCs.Any(t => t.StartsWith("Supreme Cata") || t.StartsWith("The Proflamed") || t == "Profaned Guardian"
                || t == "The Guardian Defender" || t == "The Guardian Healer" || t == "Wulfrum Excavator Head"), "éléments : Cataclysm, Catastrophe, gardiens profanés, Wulfrum Excavator Head");
            Expect(WikiRecipes.ResolveItem("God's Paranoia") == ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.GodsParanoia>()
                && !ElementData.UnresolvedItems.Contains("God's Paranoia"), "God's Paranoia : nom du wiki, éléments appliqués");
            // Loot of NPCs named differently in game (04/12, glossary.json -> npcAliases): Goblin Summoner = Goblin Warlock,
            // Profaned Guardians = Guardian Commander
            bool Drops(int npcType, string item)
            {
                int it = WikiRecipes.ResolveItem(item);
                var rates = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(npcType, false))
                    r.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                return it > 0 && rates.Any(r => r.itemId == it);
            }
            Expect(Drops(NPCID.GoblinSummoner, "Burning Strife"), "Goblin Warlock (Goblin Summoner du wiki) lâche Burning Strife");
            Expect(Drops(ModContent.NPCType<CalamityMod.NPCs.ProfanedGuardians.ProfanedGuardianCommander>(), "Profaned Core"), "Guardian Commander (Profaned Guardians) lâche Profaned Core");
            Expect(!WikiLoot.MissingNPCs.Contains("Goblin Summoner") && !WikiLoot.MissingNPCs.Contains("The Perforators"), "butin : Goblin Summoner et The Perforators trouvés");
            // Bosses made of several NPCs (04/12, glossary.json -> lastStanding): the page's loot on each, given by the last one killed
            int leviathan = ModContent.NPCType<CalamityMod.NPCs.Leviathan.Leviathan>(), anahita = ModContent.NPCType<CalamityMod.NPCs.Leviathan.Anahita>();
            Expect(Drops(NPCID.Retinazer, "Arbalest") && Drops(NPCID.Spazmatism, "Arbalest"), "The Twins : Arbalest sur Retinazer et Spazmatism");
            Expect(Drops(leviathan, "Crocodile Scale") && Drops(anahita, "Crocodile Scale"), "Leviathan and Anahita : Crocodile Scale sur les deux");
            Expect(!WikiLoot.MissingNPCs.Contains("The Twins") && !WikiLoot.MissingNPCs.Contains("Leviathan and Anahita"), "butin : The Twins et Leviathan and Anahita trouvés");
            Expect(Main.ItemDropsDB.GetRulesForNPCID(NPCID.Retinazer, false).OfType<LeadingConditionRule>().Any(r => r.condition is WikiData.LastStandingCondition),
                "The Twins : butin du wiki conditionné au dernier en vie");
            // Names (04/12): an old name described in its own section keeps that name (Hiveling, not "Hive (Enemy)")
            Expect(Lang.GetNPCNameValue(ModContent.NPCType<CalamityMod.NPCs.Astral.Glomerling>()) == "Hiveling", "Glomerling = Hiveling");
            Expect(Lang.GetNPCNameValue(ModContent.NPCType<CalamityMod.NPCs.Yharon.Yharon>()) == "Jungle Dragon, Yharon", "Yharon = Jungle Dragon, Yharon");
            Expect(ElementData.UnresolvedNPCs.All(t => !t.StartsWith("Jungle Dragon")) && !WikiLoot.MissingNPCs.Any(t => t.StartsWith("Jungle Dragon")),
                "Jungle Dragon, Yharon : éléments et butin trouvés");
            // Crown Jewel (enemy): King Slime's jewel in Calamity, under the name of its page (22/12)
            Expect(!ModContent.TryFind<ModNPC>("CalamityFandom", "CrownJewelEnemy", out _)
                && Lang.GetNPCNameValue(ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.KingSlimeJewelRuby>()) == "Crown Jewel"
                && !ElementData.UnresolvedNPCs.Contains("Crown Jewel (enemy)"), "Crown Jewel (ennemi) : joyau de King Slime, éléments trouvés");
            // Loot of The Magnificent Lightning Avian (04/12): its mask, trophy and lore are the Dragonfolly's (aliases);
            // before, not found, they were removed in Full Fandom
            int folly = ModContent.NPCType<CalamityMod.NPCs.Bumblebirb.Dragonfolly>();
            Expect(Drops(folly, "Dragonfolly Mask") && Drops(folly, "Dragonfolly Trophy") && Drops(folly, "The Dragonfolly"),
                "The Magnificent Lightning Avian : masque, trophée et lore du Dragonfolly gardés");
            // Glossary aliases for elements (04/12): the wiki's "Genisis" = Calamity's Genesis
            Expect(ElementData.ItemElements.TryGetValue(ModContent.ItemType<CalamityMod.Items.Weapons.Magic.Genesis>(), out var genesisElements)
                && genesisElements.Contains(Element.Magic) && !ElementData.UnresolvedItems.Contains("Genisis"), "Genesis : éléments de la page Genisis");
            // Vandalized names of official bosses (04/12, npcAliases): infobox elements of The Slime God and of Calamitas;
            // the brothers of Calamitas and of Supreme Calamitas (same in-game name) each keep their own page's (class: alias)
            foreach (int t in new[] { ModContent.NPCType<CalamityMod.NPCs.SlimeGod.CrimulanPaladin>(), ModContent.NPCType<CalamityMod.NPCs.SlimeGod.EbonianPaladin>(),
                ModContent.NPCType<CalamityMod.NPCs.SlimeGod.SlimeGodCore>(), ModContent.NPCType<CalamityMod.NPCs.CalClone.Cataclysm>() })
                Expect(ElementData.NPCAffinity.ContainsKey(t), $"éléments de {Lang.GetNPCNameValue(t)} (nom vandalisé du wiki)");
            Expect(ElementData.NPCAffinity.TryGetValue(ModContent.NPCType<CalamityMod.NPCs.CalClone.Cataclysm>(), out var cloneRow)
                && ElementData.NPCAffinity.TryGetValue(ModContent.NPCType<CalamityMod.NPCs.SupremeCalamitas.SupremeCataclysm>(), out var scalRow)
                && !cloneRow.SequenceEqual(scalRow), "Cataclysm de Calamitas et de Supreme Calamitas : éléments distincts");
            Expect(WikiNames.FindNPCs("Supreme Catastrophe", new[] { "class:CalamityMod/SupremeCatastrophe" }).SequenceEqual(new[] { ModContent.NPCType<CalamityMod.NPCs.SupremeCalamitas.SupremeCatastrophe>() }),
                "alias class: résolu sur un seul PNJ");
            // Plague Emperor (04/12): dedicated class (no longer the generic enemy), loot and elements by name, its two minions
            int emperor = ModContent.NPCType<Content.NPCs.PlagueEmperor.PlagueEmperor>();
            Expect(WikiNames.FindNPCs("Plague Emperor").SequenceEqual(new[] { emperor }), "Plague Emperor : un seul PNJ de ce nom");
            Expect(Drops(emperor, "Luminite Bar") && Drops(emperor, "Plague Cell Canister"), "Plague Emperor : butin du wiki");
            Expect(new[] { "Plague Emperor", "Plague Seeker", "Plague Bee" }.All(t => !ElementData.UnresolvedNPCs.Contains(t)), "Plague Emperor, Seeker, Bee : éléments");
            // Yggdrasil Ent (04/12): dedicated class, loot (Profaned Shard) and elements by name
            int ent = ModContent.NPCType<Content.NPCs.YggdrasilEnt.YggdrasilEnt>();
            Expect(WikiNames.FindNPCs("Yggdrasil Ent").SequenceEqual(new[] { ent }) && Drops(ent, "Profaned Shard")
                && !ElementData.UnresolvedNPCs.Contains("Yggdrasil Ent"), "Yggdrasil Ent : PNJ unique, Profaned Shard, éléments");
            Expect(ModContent.TryFind<ModNPC>("CalamityFandom", "Crackling", out var crackling) && crackling is Content.NPCs.YggdrasilEnt.Crackling
                && !ElementData.UnresolvedNPCs.Contains("Crackling"), "Crackling : classe dédiée (renforts du Yggdrasil Ent), éléments");
            // Batch of 04/12 (124): AI of the generic enemies from their page ("ai" field or description)
            foreach (var (enemy, style) in new[] { ("BoarCat", NPCAIStyleID.Unicorn), ("AstralHead", NPCAIStyleID.Flying),
                ("DivinerValkyrie", NPCAIStyleID.Bat), ("CuboidCurse", -1), ("SandTortoise", NPCAIStyleID.GiantTortoise) })
            {
                bool found = ModContent.TryFind<ModNPC>("CalamityFandom", enemy, out var wikiEnemy);
                int ai = -2;
                if (found)
                {
                    var probe = new NPC();
                    probe.SetDefaults(wikiEnemy.Type);
                    ai = probe.aiStyle;
                }
                Expect(found && ai == style, $"ennemi du wiki {enemy} : IA {ai} (attendu {style})");
            }
            // Clamitas (04/12, batch 125): dedicated class, loot and elements by name
            int clamitas = ModContent.NPCType<Content.NPCs.Clamitas.Clamitas>();
            Expect(WikiNames.FindNPCs("Clamitas").SequenceEqual(new[] { clamitas }) && Drops(clamitas, "Brimstone Sword") && Drops(clamitas, "Brimstone Slag")
                && !ElementData.UnresolvedNPCs.Contains("Clamitas"), "Clamitas : PNJ unique, Brimstone Sword et Brimstone Slag, éléments");
            // Aether Valkyrie (04/12, batch 126): Calamity's Cloud Elemental renamed (NPC class only, not the buff)
            int cloud = ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.CloudElemental>();
            Expect(Lang.GetNPCNameValue(cloud) == "Aether Valkyrie" && WikiNames.FindNPCs("Aether Valkyrie").SequenceEqual(new[] { cloud })
                && Lang.GetBuffName(ModContent.BuffType<CalamityMod.Buffs.Summon.CloudElemental>()) == "Cloud Elemental"
                && !ModContent.TryFind<ModNPC>("CalamityFandom", "AetherValkyrie", out _) && Drops(cloud, "Storm Saber")
                && !ElementData.UnresolvedNPCs.Contains("Aether Valkyrie"), "Aether Valkyrie = Cloud Elemental : nom, buff intact, plus d'ennemi générique, Storm Saber, éléments");
            // Angry Dog and Wulfrum Pylon (04/12, batch 127): Calamity's Rimehound and Wulfrum Amplifier, renamed before 2.0.1.005
            int rimehound = ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.Rimehound>();
            int amplifier = ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.WulfrumAmplifier>();
            Expect(Lang.GetNPCNameValue(rimehound) == "Angry Dog" && WikiNames.FindNPCs("Angry Dog").SequenceEqual(new[] { rimehound })
                && Lang.GetNPCNameValue(amplifier) == "Wulfrum Pylon" && WikiNames.FindNPCs("Wulfrum Pylon").SequenceEqual(new[] { amplifier })
                && !ModContent.TryFind<ModNPC>("CalamityFandom", "AngryDog", out _) && !ModContent.TryFind<ModNPC>("CalamityFandom", "WulfrumPylon", out _)
                && !ModContent.TryFind<ModItem>("CalamityFandom", "AngryDogBanner", out _)
                && WikiRecipes.ResolveItem("Angry Dog Banner") == Item.BannerToItem(Item.NPCtoBanner(ContentSamples.NpcsByNetId[rimehound].BannerID()))
                && ModContent.GetInstance<Content.NPCs.WulfrumExcavator.ExcavatorSummon>().AppliesToEntity(ContentSamples.NpcsByNetId[amplifier], false),
                "Angry Dog = Rimehound, Wulfrum Pylon = Wulfrum Amplifier : noms, plus d'ennemis génériques, bannière de Calamity, invocation du Wulfrum Excavator");
            // Chaotic Brick (04/12, batch 128): Calamity's Scoria Brick renamed in 2022 (and its wall), no more generated items
            Expect(WikiRecipes.ResolveItem("Chaotic Brick") == ModContent.ItemType<CalamityMod.Items.Placeables.ScoriaBrick>()
                && WikiRecipes.ResolveItem("Chaotic Brick Wall") == ModContent.ItemType<CalamityMod.Items.Placeables.Walls.ScoriaBrickWall>()
                && !ModContent.TryFind<ModItem>("CalamityFandom", "ChaoticBrick", out _) && !ModContent.TryFind<ModItem>("CalamityFandom", "ChaoticBrickWall", out _),
                "Chaotic Brick = Scoria Brick de Calamity (et le mur) : plus de doublons générés");
            // Aquatic Seeker (04/12, batch 129): 2022 worm ported in place of the flying generic enemy
            int seeker = ModContent.NPCType<Content.Legacy.NPCs.NormalNPCs.AquaticSeekerHead>();
            Expect(WikiNames.FindNPCs("Aquatic Seeker").Contains(seeker) && !ModContent.TryFind<ModNPC>("CalamityFandom", "AquaticSeeker", out _)
                && ContentSamples.NpcsByNetId[seeker].BannerID() > 0 && Item.BannerToItem(Item.NPCtoBanner(ContentSamples.NpcsByNetId[seeker].BannerID())) == WikiRecipes.ResolveItem("Aquatic Seeker Banner")
                && !ElementData.UnresolvedNPCs.Contains("Aquatic Seeker"), "Aquatic Seeker : ver porté (tête, corps, queue), bannière, éléments");
            // Spiked Crimson Slime Spawn (04/12, batch 130): Calamity's CrimsonSlimeSpawn2, split from the ordinary Crimson Slime Spawn
            int spiked = ModContent.NPCType<CalamityMod.NPCs.SlimeGod.CrimsonSlimeSpawn2>();
            // Class alias (ElementData): the elements of the "Crimson Slime Spawn" page no longer go to the spiked slime
            Expect(ElementData.NPCAffinity.ContainsKey(ModContent.NPCType<CalamityMod.NPCs.SlimeGod.CrimsonSlimeSpawn>()) && !ElementData.NPCAffinity.ContainsKey(spiked),
                "Crimson Slime Spawn : éléments de sa page sur le slime ordinaire seulement");
            var spikedSample = new NPC();
            spikedSample.SetDefaults(spiked);
            Expect(spikedSample.TypeName == "Spiked Crimson Slime Spawn", $"Spiked Crimson Slime Spawn : nom affiché ({spikedSample.TypeName})");
            Expect(!ModContent.TryFind<ModNPC>("CalamityFandom", "SpikedCrimsonSlimeSpawn", out _) && !ElementData.UnresolvedNPCs.Contains("Spiked Crimson Slime Spawn"),
                "Spiked Crimson Slime Spawn : plus d'ennemi générique, éléments");
            // Phantom Debris (04/12, batch 131): 2022 phantom rock ported in place of the generic enemy
            int debris = ModContent.NPCType<Content.Legacy.NPCs.NormalNPCs.PhantomDebris>();
            Expect(WikiNames.FindNPCs("Phantom Debris").Contains(debris) && WikiNames.FindNPCs("Phantom Debris").Count() == 1
                && ContentSamples.NpcsByNetId[debris].BannerID() > 0 && Item.BannerToItem(Item.NPCtoBanner(ContentSamples.NpcsByNetId[debris].BannerID())) == WikiRecipes.ResolveItem("Phantom Debris Banner")
                && !ElementData.UnresolvedNPCs.Contains("Phantom Debris") && Drops(debris, "Ancient Bone Dust") && Drops(debris, "Phantoplasm"),
                "Phantom Debris : ennemi porté, bannière, éléments, Ancient Bone Dust et Phantoplasm");
            // Debug Stamina Disabler (04/12): debug accessory that turns Stamina off
            Expect(WikiRecipes.ResolveItem("Debug Stamina Disabler") == ModContent.ItemType<Content.Items.Debug.DebugStaminaDisabler>()
                && ContentSamples.ItemsByType[ModContent.ItemType<Content.Items.Debug.DebugStaminaDisabler>()].accessory, "Debug Stamina Disabler : accessoire, résolu par son nom");
            // Astral Infection (04/12): -6 defense in game (player, all modes), -15% speed in Full Fandom
            {
                var p = new Player { moveSpeed = 1f };
                p.statDefense = Player.DefenseStat.Default;
                p.statDefense += 10;
                int def = p.statDefense;
                float speed = p.moveSpeed;
                int idx = 0;
                ModContent.GetInstance<Common.Debuffs.AstralInfectionWiki>().Update(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.AstralInfectionDebuff>(), p, ref idx);
                Expect(def - p.statDefense == 6 && (Common.Config.FandomMode.IsFull ? speed - p.moveSpeed > 0.149f : p.moveSpeed == speed),
                    $"Astral Infection : -6 de défense, -15 % de vitesse en Full Fandom seulement ({def}→{(int)p.statDefense}, {speed}→{p.moveSpeed})");
            }
            // Batch 133 (04/12): weapons remade by Calamity, 2.0.1.005 version in Full Fandom only
            {
                Item magna = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.MagnaCannon>()];
                Item meow = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.Meowthrower>()];
                Item slime = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.OverloadedBlaster>()];
                bool full = Common.Config.FandomMode.IsFull;
                Expect(full == (magna.DamageType == DamageClass.Magic && magna.mana > 0 && magna.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyShootProxy>())
                    && full == (meow.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyMeowFire>())
                    && full == (slime.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacySlimeBolt>()),
                    $"Refontes (lot 133) : Magna Cannon magique, Meowthrower et Overloaded Blaster de 2.0.1.005 en Full Fandom seulement ({magna.DamageType.Name}, {magna.shoot}, {meow.shoot})");
            }
            // Batch 134 (04/12): remade flamethrowers, 2.0.1.005 flames in Full Fandom only
            {
                bool full = Common.Config.FandomMode.IsFull;
                bool Shoots<TItem, TProj>() where TItem : ModItem where TProj : ModProjectile =>
                    ContentSamples.ItemsByType[ModContent.ItemType<TItem>()].shoot == ModContent.ProjectileType<TProj>();
                Expect(full == Shoots<CalamityMod.Items.Weapons.Ranged.AuroraBlazer, Content.Legacy.Projectiles.Ranged.LegacyAuroraFire>()
                    && full == Shoots<CalamityMod.Items.Weapons.Ranged.CleansingBlaze, Content.Legacy.Projectiles.Ranged.LegacyEssenceFire>()
                    && full == Shoots<CalamityMod.Items.Weapons.Ranged.Shadethrower, Content.Legacy.Projectiles.Ranged.LegacyShadeFire>()
                    && full == Shoots<CalamityMod.Items.Weapons.Ranged.SparkSpreader, Content.Legacy.Projectiles.Ranged.LegacySparkSpreaderFire>(),
                    "Refontes (lot 134) : flammes de 2.0.1.005 des Aurora Blazer, Cleansing Blaze, Shadethrower et Spark Spreader en Full Fandom seulement");
            }
            // Batch 136 (04/12): remade firearms, 2.0.1.005 shots in Full Fandom only
            {
                bool full = Common.Config.FandomMode.IsFull;
                Item Sample<T>() where T : ModItem => ContentSamples.ItemsByType[ModContent.ItemType<T>()];
                int proxy = ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyShootProxy>();
                Item sac = Sample<CalamityMod.Items.Weapons.Ranged.SulphuricAcidCannon>();
                bool direct = new[] { Sample<CalamityMod.Items.Weapons.Ranged.FetidEmesis>(), Sample<CalamityMod.Items.Weapons.Ranged.Seadragon>(),
                    Sample<CalamityMod.Items.Weapons.Ranged.FirestormCannon>() }.All(i => i.shoot == proxy && !i.channel && !i.noUseGraphic);
                Expect(full == (Sample<CalamityMod.Items.Weapons.Ranged.Leviatitan>().shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyAquaBlast>())
                    && full == (sac.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacySulphuricBlast>() && sac.useAmmo == AmmoID.None)
                    && full == direct,
                    "Refontes (lot 136) : Leviatitan, Sulphuric Acid Cannon, Fetid Emesis, Seadragon et Firestorm Cannon de 2.0.1.005 en Full Fandom seulement");
            }
            // Batch 137 (04/12): 2.0.1.005 Svantechnical and Pearl God in Full Fandom only
            {
                bool full = Common.Config.FandomMode.IsFull;
                Item svan = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.Svantechnical>()];
                Item pearl = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.PearlGod>()];
                Expect(full == (svan.useLimitPerAnimation == null && svan.reuseDelay == 10)
                    && full == (pearl.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyShockblastRound>()),
                    $"Refontes (lot 137) : Svantechnical et Pearl God de 2.0.1.005 en Full Fandom seulement ({svan.useLimitPerAnimation}, {pearl.shoot})");
            }
            // Batch 138 (05/12): 2.0.1.005 Polaris Parrotfish in Full Fandom only, Polaris Boost
            {
                bool full = Common.Config.FandomMode.IsFull;
                Item polaris = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.PolarisParrotfish>()];
                Expect(full == (polaris.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyPolarStar>() && polaris.ArmorPenetration == 0),
                    $"Refontes (lot 138) : Polaris Parrotfish de 2.0.1.005 en Full Fandom seulement ({polaris.shoot})");
                var polarisPlayer = new Common.Legacy.FullFandomRefontesPlayer();
                polarisPlayer.PolarisHits = 10;
                int l1 = polarisPlayer.PolarisLevel;
                polarisPlayer.PolarisHits = 20;
                Expect(l1 == 1 && polarisPlayer.PolarisLevel == 2, "Polaris Parrotfish : paliers à 10 et 20 coups");
            }
            // Batch 139 (05/12): 2.0.1.005 Nullification Pistol in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.NullificationPistol>()].shoot
                == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyNullShot>()), "Refontes (lot 139) : Nullification Pistol de 2.0.1.005 en Full Fandom seulement");
            // Batch 141 (05/12): 2.0.1.005 Dragon's Breath (bullets, direct shot) in Full Fandom only
            {
                Item breath = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.DragonsBreath>()];
                Expect(Common.Config.FandomMode.IsFull == (breath.useAmmo == AmmoID.Bullet && !breath.channel
                    && breath.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyShootProxy>()),
                    $"Refontes (lot 141) : Dragon's Breath de 2.0.1.005 en Full Fandom seulement ({breath.useAmmo}, {breath.shoot})");
            }
            // Batch 142 (05/12): 2.0.1.005 Hellborn and Flak Toxicannon in Full Fandom only
            {
                bool full = Common.Config.FandomMode.IsFull;
                Item hellborn = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.Hellborn>()];
                Item toxicannon = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.FlakToxicannon>()];
                Expect(full == (hellborn.useAmmo == AmmoID.Bullet && !hellborn.noMelee && !hellborn.channel)
                    && full == (toxicannon.useAmmo == AmmoID.None && !toxicannon.channel),
                    $"Refontes (lot 142) : Hellborn et Flak Toxicannon de 2.0.1.005 en Full Fandom seulement ({hellborn.useAmmo}, {toxicannon.useAmmo})");
            }
            // Batch 143 (05/12): 2.0.1.005 Flak Kraken in Full Fandom only
            {
                Item kraken = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.FlakKraken>()];
                Expect(Common.Config.FandomMode.IsFull == (kraken.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyFlakKrakenGun>()
                    && kraken.useAmmo == AmmoID.None), $"Refontes (lot 143) : Flak Kraken de 2.0.1.005 en Full Fandom seulement ({kraken.shoot})");
            }
            // Batch 144 (05/12): 2.0.1.005 Downpour, Burning Sea, Primordial Earth and Wingman in Full Fandom only
            {
                bool full = Common.Config.FandomMode.IsFull;
                int Shoot(int type) => ContentSamples.ItemsByType[type].shoot;
                int proxy = ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyShootProxy>();
                Item sea = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Magic.BurningSea>()];
                Expect(full == (Shoot(ModContent.ItemType<CalamityMod.Items.Weapons.Magic.Downpour>()) == ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.WaterStream>())
                    && full == (sea.shoot == proxy && !sea.channel)
                    && full == (Shoot(ModContent.ItemType<CalamityMod.Items.Weapons.Magic.PrimordialEarth>()) == ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacySupremeDust>())
                    && full == (Shoot(ModContent.ItemType<CalamityMod.Items.Weapons.Magic.Wingman>()) == proxy),
                    $"Refontes (lot 144) : Downpour, Burning Sea, Primordial Earth et Wingman de 2.0.1.005 en Full Fandom seulement ({sea.shoot})");
            }
            // Batch 145 (05/12): 2.0.1.005 Ion Blaster, Apoctosis Array, Purge Guzzler and Vitriolic Viper in Full Fandom only
            {
                bool full = Common.Config.FandomMode.IsFull;
                int proxy = ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyShootProxy>();
                bool ok = true;
                foreach (int type in new[] { ModContent.ItemType<CalamityMod.Items.Weapons.Magic.IonBlaster>(), ModContent.ItemType<CalamityMod.Items.Weapons.Magic.ApoctosisArray>(),
                    ModContent.ItemType<CalamityMod.Items.Weapons.Magic.PurgeGuzzler>(), ModContent.ItemType<CalamityMod.Items.Weapons.Magic.VitriolicViper>() })
                {
                    Item weapon = ContentSamples.ItemsByType[type];
                    ok &= full == (weapon.shoot == proxy && !weapon.channel && !weapon.noUseGraphic);
                }
                Expect(ok, "Refontes (lot 145) : Ion Blaster, Apoctosis Array, Purge Guzzler et Vitriolic Viper de 2.0.1.005 en Full Fandom seulement");
            }
            // Batch 146 (05/12): 2.0.1.005 Primordial Ancient in Full Fandom only; Deathhail Staff ported (Calamity's beam, the page's effects)
            {
                Item ancient = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Magic.PrimordialAncient>()];
                Item deathhail = ContentSamples.ItemsByType[ModContent.ItemType<Content.Legacy.Items.Weapons.Magic.DeathhailStaff>()];
                Expect(Common.Config.FandomMode.IsFull == (ancient.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacyAncient>())
                    && deathhail.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacyDeathhailBeam>() && deathhail.useTime * 2 == deathhail.useAnimation,
                    $"Refontes (lot 146) : Primordial Ancient de 2.0.1.005 en Full Fandom seulement, Deathhail Staff ({deathhail.useTime}/{deathhail.useAnimation})");
            }
            // Batch 147 (05/12): Thunderstorm ported (renamed Volterion by Calamity)
            Expect(ContentSamples.ItemsByType[ModContent.ItemType<Content.Legacy.Items.Weapons.Magic.Thunderstorm>()].shoot
                == ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacyThunderstormShot>(), "Refontes (lot 147) : Thunderstorm porté");
            // Batches 148-149 (05/12): 2.0.1.005 Sanguine Flare, Shadowbolt Staff, Viscera, Phantasmal Fury and Shadecrystal Barrage in Full Fandom only (one shot per use)
            {
                bool ok = true;
                foreach (var (type, proj) in new[] {
                    (ModContent.ItemType<CalamityMod.Items.Weapons.Magic.SanguineFlare>(), ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacySanguineFlare>()),
                    (ModContent.ItemType<CalamityMod.Items.Weapons.Magic.ShadowboltStaff>(), ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacyShadowbolt>()),
                    (ModContent.ItemType<CalamityMod.Items.Weapons.Magic.Viscera>(), ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacyVisceraBeam>()),
                    (ModContent.ItemType<CalamityMod.Items.Weapons.Magic.PhantasmalFury>(), ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacyPhantasmalFury>()),
                    (ModContent.ItemType<CalamityMod.Items.Weapons.Magic.ShadecrystalBarrage>(), ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacyShadecrystal>()) })
                {
                    Item weapon = ContentSamples.ItemsByType[type];
                    ok &= Common.Config.FandomMode.IsFull == (weapon.shoot == proj && weapon.useTime == weapon.useAnimation && weapon.reuseDelay == 0);
                }
                Expect(ok, "Refontes (lot 148) : Sanguine Flare, Shadowbolt Staff, Viscera et Phantasmal Fury de 2.0.1.005 en Full Fandom seulement");
            }
            // Batch 150 (05/12): 2.0.1.005 Plasma Rifle in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Magic.PlasmaRifle>()].shoot
                == ModContent.ProjectileType<Content.Legacy.Projectiles.Magic.LegacyPlasmaShot>()), "Refontes (lot 150) : Plasma Rifle de 2.0.1.005 en Full Fandom seulement");
            // Batch 151 (05/12): 2.0.1.005 Glaive, Blazing Star and Toxicant Twister in Full Fandom only
            {
                bool full = Common.Config.FandomMode.IsFull;
                Item glaive = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.Glaive>()];
                Item star = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.BlazingStar>()];
                Item twister = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.ToxicantTwister>()];
                Expect(full == (glaive.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyGlaive>())
                    && full == (star.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyBlazingStar>())
                    && full == (twister.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyToxicantTwister>())
                    && (!full || glaive.maxStack == 3 && star.maxStack == 4),
                    $"Refontes (lot 151) : Glaive, Blazing Star et Toxicant Twister de 2.0.1.005 en Full Fandom seulement (piles {glaive.maxStack}/{star.maxStack})");
            }
            // Batch 152 (05/12): 2.0.1.005 Star of Destruction and Molten Amputator in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.StarofDestruction>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyDestructionStar>())
                && Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.MoltenAmputator>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyMoltenAmputator>()),
                "Refontes (lot 152) : Star of Destruction et Molten Amputator de 2.0.1.005 en Full Fandom seulement");
            // Batch 153 (05/12): 2.0.1.005 Spear of Destiny, Exorcism and Cinquedea in Full Fandom only
            {
                bool full = Common.Config.FandomMode.IsFull;
                int Shoot(int type) => ContentSamples.ItemsByType[type].shoot;
                Expect(full == (Shoot(ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.SpearofDestiny>()) == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacySpearofDestiny>())
                    && full == (Shoot(ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.Exorcism>()) == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyExorcism>())
                    && full == (Shoot(ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.Cinquedea>()) == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyCinquedea>()),
                    "Refontes (lot 153) : Spear of Destiny, Exorcism et Cinquedea de 2.0.1.005 en Full Fandom seulement");
            }
            // Batch 154 (05/12): 2.0.1.005 Meteor Fist and Deep Wounder in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.MeteorFist>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyMeteorFist>())
                && Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.DeepWounder>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyDeepWounder>()),
                "Refontes (lot 154) : Meteor Fist et Deep Wounder de 2.0.1.005 en Full Fandom seulement");
            // Batch 155 (05/12): 2.0.1.005 Cranium Smasher and Contaminated Bile in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.CraniumSmasher>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyCraniumDisk>())
                && Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.ContaminatedBile>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyContaminatedBile>()),
                "Refontes (lot 155) : Cranium Smasher et Contaminated Bile de 2.0.1.005 en Full Fandom seulement");
            // Batch 156 (05/12): 2.0.1.005 Scourge of the Desert and Stormfront Razor in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.ScourgeoftheDesert>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyScourgeoftheDesert>())
                && Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.StormfrontRazor>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyStormfrontRazor>()),
                "Refontes (lot 156) : Scourge of the Desert et Stormfront Razor de 2.0.1.005 en Full Fandom seulement");
            // Batch 157 (06/12): 2.0.1.005 Brackish Flask (Whitewater) and Duststorm in a Bottle in Full Fandom only
            Item duststorm = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.DuststormInABottle>()];
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.Whitewater>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyBrackishFlask>())
                && Common.Config.FandomMode.IsFull == (duststorm.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyDuststormBottle>())
                && Common.Config.FandomMode.IsFull != duststorm.channel,
                "Refontes (lot 157) : Brackish Flask et Duststorm in a Bottle (sans charge) de 2.0.1.005 en Full Fandom seulement");
            // Batch 158 (06/12): 2.0.1.005 Slick Cane (Walking Cane) in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.WalkingCane>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacySlickCane>()),
                "Refontes (lot 158) : Slick Cane de 2.0.1.005 en Full Fandom seulement");
            // Batch 159 (06/12): 2.0.1.005 Equanimity in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.Equanimity>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyEquanimity>()),
                "Refontes (lot 159) : Equanimity de 2.0.1.005 en Full Fandom seulement");
            // Batch 160 (06/12): 2.0.1.005 Profaned Partisan in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.ProfanedPartisan>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyProfanedPartisan>()),
                "Refontes (lot 160) : Profaned Partisan de 2.0.1.005 en Full Fandom seulement");
            // Batch 161 (06/12): 2.0.1.005 Shard of Antumbra (consumable javelins) in Full Fandom only
            Item antumbra = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.ShardofAntumbra>()];
            Expect(Common.Config.FandomMode.IsFull == (antumbra.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyAntumbraShard>())
                && Common.Config.FandomMode.IsFull == (antumbra.consumable && antumbra.maxStack == 9999),
                "Refontes (lot 161) : Shard of Antumbra de 2.0.1.005 (consommable, pile de 9999) en Full Fandom seulement");
            // Batch 162 (06/12): 2.0.1.005 Sealed Singularity (no charge) in Full Fandom only
            Item singularity = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.SealedSingularity>()];
            Expect(Common.Config.FandomMode.IsFull == (singularity.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacySealedSingularity>())
                && Common.Config.FandomMode.IsFull != singularity.channel,
                "Refontes (lot 162) : Sealed Singularity de 2.0.1.005 (sans charge) en Full Fandom seulement");
            // Batch 163 (06/12): 2.0.1.005 Phantasmal Ruin in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.PhantasmalRuin>()].shoot
                == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyPhantasmalRuin>()),
                "Refontes (lot 163) : Phantasmal Ruin de 2.0.1.005 en Full Fandom seulement");
            // Batch 164 (06/12): 2.0.1.005 Supernova (no charge) in Full Fandom only
            Item supernova = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.Supernova>()];
            Expect(Common.Config.FandomMode.IsFull == (supernova.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacySupernovaBomb>())
                && Common.Config.FandomMode.IsFull != supernova.channel,
                "Refontes (lot 164) : Supernova de 2.0.1.005 (sans charge) en Full Fandom seulement");
            // Batch 165 (06/12): 2.0.1.005 Eclipse's Fall in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.EclipsesFall>()].shoot
                == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyEclipsesFall>()),
                "Refontes (lot 165) : Eclipse's Fall de 2.0.1.005 en Full Fandom seulement");
            // Batch 166 (06/12): 2.0.1.005 Dynamic Pursuer in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.DynamicPursuer>()].shoot
                == ModContent.ProjectileType<Content.Legacy.Projectiles.Rogue.LegacyDynamicPursuer>()),
                "Refontes (lot 166) : Dynamic Pursuer de 2.0.1.005 en Full Fandom seulement");
            // Batch 167 (06/12): 2.0.1.005 Elephant Killer (classless pistol using Magnum Rounds) in Full Fandom only
            Item elephant = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Rogue.ElephantKiller>()];
            Expect(Common.Config.FandomMode.IsFull == (elephant.useAmmo == ModContent.ItemType<Content.Legacy.Items.Ammo.MagnumRounds>())
                && Common.Config.FandomMode.IsFull == (elephant.DamageType == DamageClass.Default),
                "Refontes (lot 167) : Elephant Killer à Magnum Rounds, sans classe, en Full Fandom seulement");
            // Batch 168 (06/12): 2.0.1.005 Abyss Blade (trident sword) and Depth Crusher (70% hammer) in Full Fandom only
            Item abyssBlade = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.AbyssBlade>()];
            Item depthCrusher = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.DepthCrusher>()];
            Expect(Common.Config.FandomMode.IsFull == (abyssBlade.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyDepthOrb>() && !abyssBlade.noMelee)
                && Common.Config.FandomMode.IsFull == (depthCrusher.hammer == 70 && !depthCrusher.noMelee),
                "Refontes (lot 168) : Abyss Blade et Depth Crusher de 2.0.1.005 en Full Fandom seulement");
            // Batch 169 (06/12): 2.0.1.005 Basher (swung sword) in Full Fandom only
            Item basher = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.Basher>()];
            Expect(Common.Config.FandomMode.IsFull == (!basher.noMelee && basher.shoot == ProjectileID.None && basher.useStyle == ItemUseStyleID.Swing),
                "Refontes (lot 169) : Basher de 2.0.1.005 en Full Fandom seulement");
            // Batch 170 (06/12): 2.0.1.005 Fallen Paladin's Hammer and Galaxy Smasher in Full Fandom only
            Expect(Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.FallenPaladinsHammer>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyFallenPaladinsHammer>())
                && Common.Config.FandomMode.IsFull == (ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.GalaxySmasher>()].shoot
                    == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyGalaxySmasher>()),
                "Refontes (lot 170) : Fallen Paladin's Hammer et Galaxy Smasher de 2.0.1.005 en Full Fandom seulement");
            // Batch 171 (06/12): 2.0.1.005 Mantis Claws (swung claws) in Full Fandom only; Feralthorn Claymore: hook in place
            Item mantis = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.MantisClaws>()];
            Expect(Common.Config.FandomMode.IsFull == (!mantis.noMelee && mantis.useStyle == ItemUseStyleID.Swing && mantis.shoot == ProjectileID.None),
                "Refontes (lot 171) : Mantis Claws de 2.0.1.005 en Full Fandom seulement");
            // Batch 172 (06/12): 2.0.1.005 Greentide (no projectile) and Hellkite (swung sword) in Full Fandom only
            Item greentide = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.Greentide>()];
            Item hellkite = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.Hellkite>()];
            Expect(Common.Config.FandomMode.IsFull == (greentide.shoot == ProjectileID.None)
                && Common.Config.FandomMode.IsFull == (!hellkite.noMelee && hellkite.useStyle == ItemUseStyleID.Swing && hellkite.shoot == ProjectileID.None),
                "Refontes (lot 172) : Greentide et Hellkite de 2.0.1.005 en Full Fandom seulement");
            // Batch 173 (06/12): 2.0.1.005 Mirror Blade (swung sword, LegacyMirrorBlast shards) in Full Fandom only
            Item mirror = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.MirrorBlade>()];
            Expect(Common.Config.FandomMode.IsFull == (!mirror.noMelee && mirror.useStyle == ItemUseStyleID.Swing
                && mirror.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyMirrorBlast>()),
                "Refontes (lot 173) : Mirror Blade de 2.0.1.005 en Full Fandom seulement");
            // Batch 174 (06/12): 2.0.1.005 Forbidden Oathblade, True Forbidden Oathblade (ExaltedOathblade) and Devil's Devastation
            Item forbiddenOath = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.ForbiddenOathblade>()];
            Item trueOath = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.ExaltedOathblade>()];
            Item devilsDev = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.DevilsDevastation>()];
            Expect(Common.Config.FandomMode.IsFull == (forbiddenOath.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyForbiddenScythe>() && !forbiddenOath.noMelee)
                && Common.Config.FandomMode.IsFull == (trueOath.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyForbiddenScythe>() && trueOath.useStyle == ItemUseStyleID.Swing)
                && Common.Config.FandomMode.IsFull == (devilsDev.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyOathblade>() && !devilsDev.channel),
                "Refontes (lot 174) : Oathblades et Devil's Devastation de 2.0.1.005 en Full Fandom seulement");
            // Batch 175 (06/12): 2.0.1.005 Gilded Proboscis and Insidious Impaler (spears), Lacerator (yoyo) in Full Fandom only
            Item proboscis = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.GildedProboscis>()];
            Item impaler = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.InsidiousImpaler>()];
            Item lacerator = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.Lacerator>()];
            Expect(Common.Config.FandomMode.IsFull == (proboscis.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyGildedProboscis>() && !proboscis.channel)
                && Common.Config.FandomMode.IsFull == (impaler.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyInsidiousImpaler>() && impaler.useStyle == ItemUseStyleID.Shoot)
                && Common.Config.FandomMode.IsFull == (lacerator.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyLaceratorYoyo>()),
                "Refontes (lot 175) : Gilded Proboscis, Insidious Impaler et Lacerator de 2.0.1.005 en Full Fandom seulement");
            // Batch 176 (06/12): 2.0.1.005 Greatswords of Judgement and of Blah (Orderbringer) in Full Fandom only
            Item judgement = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.GreatswordofJudgement>()];
            Item blah = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.Orderbringer>()];
            Expect(Common.Config.FandomMode.IsFull == (judgement.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyJudgementOrb>())
                && Common.Config.FandomMode.IsFull == (blah.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyJudgementBlah>()),
                "Refontes (lot 176) : Greatswords of Judgement et of Blah de 2.0.1.005 en Full Fandom seulement");
            // Batch 177 (06/12): Crescent Moon (2.0.1.005 flail) and Evil Smasher (swung, notches per enemy killed) in Full Fandom only
            Item crescent = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.CrescentMoon>()];
            Item evilSmasher = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.EvilSmasher>()];
            Expect(Common.Config.FandomMode.IsFull == (crescent.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyCrescentMoonFlail>())
                && Common.Config.FandomMode.IsFull == (!evilSmasher.noMelee && evilSmasher.useStyle == ItemUseStyleID.Swing && !evilSmasher.channel),
                "Refontes (lot 177) : Crescent Moon et Evil Smasher de 2.0.1.005 en Full Fandom seulement");
            // Batch 178 (06/12): 2.0.1.005 Excelsus (MawOfInfinity) (swung sword, three blades) in Full Fandom only
            Item excelsus = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.MawOfInfinity>()];
            Expect(Common.Config.FandomMode.IsFull == (!excelsus.noMelee && excelsus.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyExcelsusMain>()),
                "Refontes (lot 178) : Excelsus de 2.0.1.005 en Full Fandom seulement");
            // Batch 179 (06/12): 2.0.1.005 Neptune's Bounty (swung sword), Oblivion and Pandemic (yoyos) in Full Fandom only
            Item neptune = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.NeptunesBounty>()];
            Item oblivion = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.Oblivion>()];
            Item pandemic = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.Pandemic>()];
            Expect(Common.Config.FandomMode.IsFull == (!neptune.noMelee && neptune.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyNeptuneOrb>())
                && Common.Config.FandomMode.IsFull == (oblivion.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyOblivionYoyo>())
                && Common.Config.FandomMode.IsFull == (pandemic.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyPandemicYoyo>()),
                "Refontes (lot 179) : Neptune's Bounty, Oblivion et Pandemic de 2.0.1.005 en Full Fandom seulement");
            // Batch 180 (06/12): 2.0.1.005 The Mutilator (swung sword), The Obliterator (yoyo), Tumbleweed (flail) in Full Fandom only
            Item mutilator = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.TheMutilator>()];
            Item obliterator = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.TheObliterator>()];
            Item tumbleweed = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.Tumbleweed>()];
            Expect(Common.Config.FandomMode.IsFull == (!mutilator.noMelee && mutilator.useStyle == ItemUseStyleID.Swing && mutilator.shoot == ProjectileID.None)
                && Common.Config.FandomMode.IsFull == (obliterator.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyObliteratorYoyo>())
                && Common.Config.FandomMode.IsFull == (tumbleweed.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyTumbleweedFlail>()),
                "Refontes (lot 180) : The Mutilator, The Obliterator et Tumbleweed de 2.0.1.005 en Full Fandom seulement");
            // Batch 181 (06/12): Tyrant Yharim's Ultisword (BlightedCleaver) and True Tyrant's Ultisword (DefiledGreatsword) fire
            // the 2.0.1.005 blades in Full Fandom only; Tyrant's Fury in both modes
            Item ultisword = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.BlightedCleaver>()];
            Item trueUltisword = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Melee.DefiledGreatsword>()];
            int tyrantBlade = ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.LegacyBlazingPhantomBlade>();
            Expect(Common.Config.FandomMode.IsFull == (ultisword.shoot == tyrantBlade) && Common.Config.FandomMode.IsFull == (trueUltisword.shoot == tyrantBlade)
                && ModContent.GetInstance<Content.Legacy.Buffs.StatBuffs.TyrantsFuryItem>().AppliesToEntity(trueUltisword, false),
                "Refontes (lot 181) : Tyrant's Ultiswords de 2.0.1.005 en Full Fandom seulement");
            // Batch 182 (06/12): 2.0.1.005 Starmada (held cannon, star volleys) in Full Fandom only
            Item starmada = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.Starmada>()];
            Expect(Common.Config.FandomMode.IsFull == (starmada.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyStarmadaGun>() && starmada.useTime == 27),
                "Refontes (lot 182) : Starmada de 2.0.1.005 en Full Fandom seulement");
            // Batch 183 (06/12): 2.0.1.005 Photoviscerator (Exo flames, sticky rockets) in Full Fandom only
            Item photo = ContentSamples.ItemsByType[ModContent.ItemType<CalamityMod.Items.Weapons.Ranged.Photoviscerator>()];
            Expect(Common.Config.FandomMode.IsFull == (photo.shoot == ModContent.ProjectileType<Content.Legacy.Projectiles.Ranged.LegacyExoFire>() && !photo.channel),
                "Refontes (lot 183) : Photoviscerator de 2.0.1.005 en Full Fandom seulement");
            // Antlion Bar (03/12): 25 Antlion Ore at the Glass Kiln (recipe added to our wiki)
            int antlionBar = WikiRecipes.ResolveItem("Antlion Bar");
            Expect(antlionBar > 0 && Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == antlionBar), "recette de l'Antlion Bar");
            // Debuffs of 03/12: Defiled One, Eradication, Flight Curse, Omnislime, Punishment
            foreach (string b in new[] { "DefiledOne", "Eradication", "FlightCurse", "Omnislime", "Punishment" })
                Expect(ModContent.TryFind<ModBuff>("CalamityFandom", b, out _), $"debuff {b}");
            // Aegis Core (03/12): wiki recipe (Asgardian Aegis, Mobilite Core, Jewel Core, Statis' Void Sash...)
            int aegis = ModContent.ItemType<Content.Items.Accessories.Lot1203.AegisCore>();
            Expect(WikiRecipes.ResolveItem("Aegis Core") == aegis, "Aegis Core trouvable par son nom");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == aegis), "recette de l'Aegis Core");
            // Gift of the Red (03/12): wiki recipe (Demon Altar)
            int gift = ModContent.ItemType<Content.Items.Accessories.Lot1203.GiftOfTheRed>();
            Expect(WikiRecipes.ResolveItem("Gift of the Red") == gift, "Gift of the Red trouvable par son nom");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == gift), "recette du Gift of the Red");
            // Scrolls (03/12, Scrolls page): 23 items, Scroll Press recipes
            var scrolls = Mod.GetContent<ModItem>().OfType<Content.Items.Scrolls.ScrollItem>().ToList();
            Expect(scrolls.Count == 23, $"parchemins : {scrolls.Count}");
            foreach (string w in new[] { "Aeroscript", "Scroll of Night", "Scroll of Rebirth", "Writings of the Creator", "Carbon Fiber Fabric" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            int scrollRecipes = scrolls.Count(sc => Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == sc.Type));
            Report($"parchemins fabricables : {scrollRecipes}/{scrolls.Count}");
            Expect(scrollRecipes >= 10, $"au moins 10 parchemins fabricables ({scrollRecipes})");
            // Items cited without a page (rule of 03/12): Calamity++ only (Death Candle)
            int deathCandle = ModContent.ItemType<Content.Items.CalamityPlus.DeathCandle>();
            Expect(Common.Modes.FullFandomHiding.PlusOnlyItems.Contains(deathCandle), "Death Candle marquée Calamity++ seulement");
            Expect(Common.Modes.FullFandomHiding.HiddenItems.Contains(deathCandle) == FandomMode.IsFull, "Death Candle masquée en Full Fandom seulement");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == deathCandle) == !FandomMode.IsFull, "recette de la Death Candle hors Full Fandom");
            // War, Horseman of the Apocalypse (07/12): cited by a wiki recipe, in both modes; no attack in Full Fandom
            int warHorseman = ModContent.ItemType<Content.Items.Weapons.Melee.WarHorsemanoftheApocalypse>();
            Expect(WikiRecipes.ResolveItem("War, Horseman of the Apocalypse") == warHorseman, "War, Horseman of the Apocalypse trouvable par son nom");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == warHorseman), "War, Horseman a sa recette du wiki");
            Expect((ContentSamples.ItemsByType[warHorseman].damage > 0) == !FandomMode.IsFull, "War, Horseman : attaque hors Full Fandom seulement");
            // Batch 20 (03/12): Wrath of the Machines (Draedon's Forge recipe)
            int wrath = ModContent.ItemType<Content.Items.Accessories.Lot1203.WrathOfTheMachines>();
            Expect(WikiRecipes.ResolveItem("Wrath of the Machines") == wrath, "Wrath of the Machines trouvable par son nom");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == wrath && r.requiredItem.Any(i => Lang.GetItemNameValue(i.type) == "Nameless Rat")), "recette de Wrath of the Machines");
            // Batch 19 (03/12): The Inflator's Controller (The Plaguebringer Goliath)
            Expect(WikiRecipes.ResolveItem("The Inflator's Controller") == ModContent.ItemType<Content.Items.Weapons.Summon.Inflator.TheInflatorsController>(), "The Inflator's Controller trouvable par son nom");
            Expect(WikiLoot.Added.Any(a => a.what.Contains("The Inflator's Controller")), "The Plaguebringer Goliath lâche The Inflator's Controller");
            var fullLife = Content.Items.Weapons.Summon.Inflator.TheInflatorsController.Roll(30, 1f);
            Expect(fullLife.Count == 30 && fullLife.Count(k => k == Content.Items.Weapons.Summon.Inflator.Bloon.Kind.BAD) == 0
                && fullLife.Contains(Content.Items.Weapons.Summon.Inflator.Bloon.Kind.DDT), "Inflator : 30 bloons, aucun BAD à pleine vie, au moins un DDT");
            Expect(Content.Items.Weapons.Summon.Inflator.TheInflatorsController.Roll(30, 0.2f).Contains(Content.Items.Weapons.Summon.Inflator.Bloon.Kind.ZOMG), "Inflator : un ZOMG garanti sous 25 % de vie");
            // Batch 18 (01/12): Particle Accelerator (station, Draedon's Forge recipe), The King's Gambit (King Slime)
            int accel = ModContent.ItemType<Content.Tiles.Furniture.ParticleAccelerator>(), gambit = ModContent.ItemType<Content.Items.Weapons.Melee.TheKingsGambit>();
            Expect(WikiRecipes.ResolveItem("Particle Accelerator") == accel && WikiRecipes.ResolveItem("The King's Gambit") == gambit, "Particle Accelerator et The King's Gambit trouvables par leur nom");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == accel), "recette du Particle Accelerator");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && Lang.GetItemNameValue(r.createItem.type) == "Draedon's Forge" && r.requiredItem.Any(i => i.type == accel)), "le Draedon's Forge demande le Particle Accelerator");
            Expect(WikiLoot.Added.Any(a => a.npc == NPCID.KingSlime && a.what.Contains("The King's Gambit")), "King Slime lâche The King's Gambit");
            // Batch 17 (01/12): Flah (grass), Flah Seeds, Decayed Flahium
            int flahSeeds = ModContent.ItemType<Content.Tiles.Flah.FlahSeeds>(), decayed = ModContent.ItemType<Content.Tiles.Flah.DecayedFlahium>();
            Expect(WikiRecipes.ResolveItem("Flah Seeds") == flahSeeds && WikiRecipes.ResolveItem("Decayed Flahium") == decayed, "Flah Seeds et Decayed Flahium trouvables par leur nom");
            Expect(ItemID.Sets.ShimmerTransformToItem[decayed] == WikiRecipes.ResolveItem("Alloy Bar"), "Decayed Flahium → Alloy Bar au Shimmer");
            Expect(Main.ItemDropsDB.GetRulesForItemID(ModContent.ItemType<Content.Items.Fishing.Flahr>()).OfType<CommonDrop>().Any(r => r.itemId == flahSeeds && r.amountDroppedMaximum == 15), "le Flahr donne 5 à 15 Flah Seeds");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == flahSeeds), "recette des Flah Seeds");
            var bar = new Item(WikiRecipes.ResolveItem("Flahium Bar"));
            Expect(bar.TryGetGlobalItem(out Content.Tiles.Flah.FlahiumDecay _), "les Flahium Bars se décomposent");
            // Batch 16 (01/12): Discordian Sigil (Alicorn), dropped by The Devourer of Gods
            int sigilType = ModContent.ItemType<Content.Legacy.Items.Mounts.DiscordianSigil>();
            Expect(WikiRecipes.ResolveItem("Discordian Sigil") == sigilType, "Discordian Sigil trouvable par son nom");
            Expect(Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<CalamityMod.NPCs.DevourerofGods.DevourerofGodsHead>(), false)
                .OfType<ItemDropWithConditionRule>().Any(r => r.itemId == sigilType), "The Devourer of Gods lâche le Discordian Sigil (sous condition)");
            Expect(Mount.mounts[ModContent.MountType<Content.Legacy.Items.Mounts.AlicornMount>()].dashSpeed > 20f, "Alicorn : 107 mph au sol");
            // Batch 15 (01/12): dangerous Dungeon walls, Drunk Princess
            foreach (string w in new[] { "Blue Brick Wall Unsafe", "Green Slab Wall Unsafe", "Pink Tiled Wall Unsafe" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            Expect(ContentSamples.ItemsByType[ModContent.ItemType<Content.Legacy.Items.Placeables.Walls.GreenTiledWallUnsafe>()].createWall == WallID.GreenDungeonTileUnsafe, "Green Tiled Wall Unsafe pose le mur du Donjon");
            int drunkStock = Content.Legacy.NPCs.TownNPCs.DrunkPrincess.Stock().Count(e => WikiRecipes.ResolveItem(e.name) > 0);
            Expect(drunkStock >= 9 && drunkStock == Content.Legacy.NPCs.TownNPCs.DrunkPrincess.Stock().Count, $"Drunk Princess : {drunkStock} objets de la boutique trouvés");
            Expect(WikiRecipes.ResolveItem("Fluorescent Vodka") == ModContent.ItemType<CalamityMod.Items.Potions.Alcohol.PurpleHaze>(), "Fluorescent Vodka = Purple Haze");
            Expect(Content.Legacy.NPCs.TownNPCs.DrunkPrincess.DeathText(300).Contains("tenacity"), "Death Count : texte des seuils");
            // Sloome (01/12)
            var sloomeShop = new Item[40];
            ModContent.GetInstance<Content.NPCs.Sloome.Sloome>().ModifyActiveShop(Content.NPCs.Sloome.Sloome.ShopName, sloomeShop);
            Expect(sloomeShop.Any(i => i != null && i.type == ModContent.ItemType<Content.NPCs.Sloome.SloomeTotem>()), "le Sloome vend le Sloome Totem");
            Expect(Terraria.Localization.Language.Exists("Mods.CalamityFandom.NPCs.Sloome.Dialogue.Any21"), "répliques du Sloome");
            // Exodygen (01/12): loot (Neutron Star), Eschaton craftable
            Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.Exodygen.Exodygen>() && a.what.Contains("Neutron Star")), "Exodygen lâche la Neutron Star");
            Expect(WikiRecipes.ResolveItem("Eschaton") > 0, "Eschaton trouvable par son nom");
            // Batch 01/12 (8): items that blocked recipes
            foreach (string w in new[] { "Plague Station", "Regeterrence", "Deck of Souls", "Skyalcon Spallation" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            Expect(WikiLoot.Added.Any(a => a.what.Contains("Plague Station")), "The Plaguebringer Goliath lâche la Plague Station");
            // Starborn Princess (01/12): shop, Transmogrification, unlocked items
            var princessShop = new Item[40];
            ModContent.GetInstance<Content.NPCs.StarbornPrincess.StarbornPrincess>().ModifyActiveShop(Content.NPCs.StarbornPrincess.StarbornPrincess.ShopName, princessShop);
            Expect(princessShop.Any(i => i != null && i.type == ModContent.ItemType<Content.NPCs.StarbornPrincess.DivineCore>()), "la Starborn Princess vend le Divine Core");
            Expect(Content.NPCs.StarbornPrincess.TransmogUI.Available().Count >= 10, $"Transmogrification : {Content.NPCs.StarbornPrincess.TransmogUI.Available().Count} recettes possibles");
            Expect(WikiRecipes.ResolveItem("Deimos Plushie") > 0 && WikiRecipes.ResolveItem("Divine Core") > 0, "Deimos Plushie et Divine Core trouvables par leur nom");
            // Batch 01/12 (6): weapons
            foreach (string w in new[] { "Star Flare", "Helios Partisan", "Deicide", "Chilled Soda Blade" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            // Umbrus (01/12): infobox loot
            foreach (string drop in new[] { "Umbren Sprayer", "Entropic Bar", "Chaotic Grapes" })
                Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.Umbrus.Umbrus>() && a.what.Contains(drop)), $"Umbrus lâche {drop}");
            // XP-00 Hypnos (01/12): loot (Planetarium, Aergian Technistaff), chess Taming
            foreach (string drop in new[] { "Planetarium", "Aergian Technistaff", "Neuraze" })
                Expect(WikiLoot.Added.Any(a => a.npc == ModContent.NPCType<Content.NPCs.Hypnos.XP00Hypnos>() && a.what.Contains(drop)), $"XP-00 Hypnos lâche {drop}");
            // Pandora (01/12): infobox loot (Corrupt Hypno Flute, Mambel-Jambo, its weapons)
            foreach (string drop in new[] { "Corrupt Hypno Flute", "Mambel-Jambo", "Severed Eye.exe", "Fina's Gun", "Pandora's Chest" })
                Expect(WikiLoot.Added.Any(a => a.what.Contains(drop)), $"Pandora lâche {drop}");
            // The Forbidden Lantern (30/11): infobox loot, Lantern Shard craftable, Shatterite Ore at pickaxe power 200
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("Shattered Pistol")), "The Forbidden Lantern lâche le Shattered Pistol");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == ModContent.ItemType<Content.NPCs.ForbiddenLantern.LanternShard>()), "recette du Lantern Shard");
            Expect(ModContent.TryFind<ModTile>("CalamityFandom", "ShatteriteOreTile", out var shatterite) && shatterite.MinPick == 200, "Shatterite Ore : pioche 200");
            // Batch 21 (30/11): exo weapons, Quadlens Staff and Vitreomance recipes
            foreach (string w in new[] { "Exactory Dartshooter", "Planetarium", "Corrupt Hypno Flute", "Quadlens Staff", "Vitreomance" })
                Expect(WikiRecipes.ResolveItem(w) > 0, $"{w} trouvable par son nom");
            Expect(ContentSamples.ProjectilesByType[ModContent.ProjectileType<Content.Items.Weapons.Lot1130.ElementalEyeMass>()].minionSlots == 4f, "Elemental Eye Mass : 4 places");
            foreach (string pistol in new[] { "Shattered Pistol", "Aquarel Pistol", "Abysscent Pistol", "Lacescent Pistol", "Blobfish Plushie", "Incandescent Nox", "Halberd of the Holidays" })
                Expect(WikiRecipes.ResolveItem(pistol) > 0, $"{pistol} trouvable par son nom");
            // Every item of the mod has its name in the localization (a Calamity base class, RogueWeapon, changes the
            // category: Items.Weapons.Rogue)
            var unnamed = Mod.GetContent<ModItem>().Where(i => !Terraria.Localization.Language.Exists(i.DisplayName.Key)).Select(i => i.DisplayName.Key).ToList();
            Expect(unnamed.Count == 0, $"objets sans nom localisé : {string.Join(", ", unnamed)}");
            int amulet = WikiRecipes.ResolveItem("Psychotic Amulet");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.requiredItem.Any(i => i.type == amulet)
                && Lang.GetItemNameValue(r.createItem.type).StartsWith("Auric Tesla")), "les casques Auric Tesla demandent le Psychotic Amulet");
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("Psychotic Amulet")), "la Possessed Armor lâche le Psychotic Amulet");
            // The wiki's abbreviated alternatives ("Silver/Tungsten Bar") and plural groups ("Any Quivers")
            Expect(!WikiRecipes.Missing.ContainsKey("objet : Silver") && !WikiRecipes.Missing.ContainsKey("objet : Any Quivers"),
                "« Silver/Tungsten Bar » et « Any Quivers » résolus");
            // Calamity's renames since 2022: wiki name restored, no longer hidden in Full Fandom
            if (ModContent.TryFind<ModItem>("CalamityMod", "EssenceofHavoc", out var havoc))
            {
                Expect(Lang.GetItemNameValue(havoc.Type) == "Essence of Chaos", $"Essence of Havoc s'appelle {Lang.GetItemNameValue(havoc.Type)}");
                Expect(!Common.Modes.FullFandomHiding.HiddenItems.Contains(havoc.Type), "Essence of Chaos n'est pas masquée");
            }
            if (ModContent.TryFind<ModItem>("CalamityMod", "Vega", out var vega))
                Expect(Common.Modes.FullFandomHiding.HiddenItems.Contains(vega.Type) == FandomMode.IsFull, "Vega masquée en Full Fandom seulement (notre Night's Gaze la remplace)");
            Expect(Common.Modes.FullFandomHiding.HiddenItems.Contains(ModContent.ItemType<Content.Legacy.Items.Weapons.Rogue.NightsGaze>()) == !FandomMode.IsFull,
                "notre Night's Gaze masquée hors Full Fandom");
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("Bleached Angling Kit")), "l'Aquatic Scourge lâche le Bleached Angling Kit");
            int grenade = WikiRecipes.ResolveItem("Shock Grenade");
            Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == grenade && r.createItem.stack == (FandomMode.IsFull ? 100 : 1)),
                "Shock Grenade : recette du wiki (100 grenades, une seule, réutilisable, en Calamity++)");
            Expect(!WikiLoot.MissingItems.ContainsKey("Calamitas Mask"), "Calamitas Mask = Calamitas Clone Mask (alias du butin)");
            // Abyss Bar: "note=(Post-Golem)" invisible on the wiki, so no condition (decision of 22/10)
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith(Lang.GetItemNameValue(WikiRecipes.ResolveItem("Abyss Bar")) + " 3-8")),
                "le Desert Scourge lâche des Abyss Bar sans condition");
        }

        private void CheckShortstrike()
        {
            // Wiki: Shortstrike.txt — gauge (Balance/ in Calamity++) and Shortflurry of the table's shortswords
            var rules = Common.Shortstrike.ShortstrikeData.Current;
            Expect(rules.MaxPoints == 100 && rules.PointsPerDamagePercent == (FandomMode.IsPlus ? 10 : 5) && rules.PointsPerDefense == (FandomMode.IsPlus ? 6 : 3),
                $"règles du Shortstrike : {rules.PointsPerDamagePercent} points/% dégâts, {rules.PointsPerDefense} points/défense");
            var byItem = Common.Shortstrike.ShortstrikeData.ByItem;
            Expect(byItem.TryGetValue(ItemID.CopperShortsword, out var copper) && copper.Hits == 3 && copper.Effects.Any(e => e.Type == "defense" && e.Value == 5),
                "Shortflurry de la Copper Shortsword (+10 %, 3 coups, +5 défense)");
            int discharge = WikiRecipes.ResolveItem("Aquatic Discharge");
            Expect(byItem.TryGetValue(discharge, out var aquatic) && aquatic.Effects.Any(e => e.Type == "inflict" && e.BuffType == BuffID.Electrified),
                "Shortflurry de l'Aquatic Discharge : Electrified");
            int galileo = WikiRecipes.ResolveItem("Galileo Gladius");
            Expect(byItem.TryGetValue(galileo, out var gladius) && gladius.Effects.Any(e => e.Type == "immune" && e.BuffType > 0),
                "Shortflurry du Galileo Gladius : immunité à Nightwither (Moon Burnt) résolue");
            Expect(Common.Shortstrike.ShortstrikeData.IsShortsword(ContentSamples.ItemsByType[ItemID.CopperShortsword]), "la Copper Shortsword est une épée courte");
            // Hand-written effects (tools/shortstrike_extra.json → overrides): projectiles and debuffs resolved
            // Galileo Gladius and Cosmic Shiv: effects specific to each mode (2.0.1.005 in Full Fandom, Calamity's weapons otherwise)
            foreach (var (weapon, type) in new[] { ("Galileo Gladius", FandomMode.IsFull ? "spawnOnStab" : "throwClone"), ("Cosmic Shiv", "spawnOnStab"),
                ("Submarine Shocker", "cloud"), ("Spore Knife", "vine"), ("Sahara Slicers", FandomMode.IsFull ? null : "saharaQuiver"),
                ("Caliburn", "verticalBeams"), ("True Caliburn", "flurryBeam"), ("True Night's Stabber", "flurryBeam"), ("Terra Shiv", "flurryBeam") })
            {
                if (type == null)
                    continue;
                int item = WikiRecipes.ResolveItem(weapon);
                var effect = byItem.TryGetValue(item, out var attack) ? attack.Effects.FirstOrDefault(e => e.Type == type) : null;
                Expect(effect != null && (effect.Projectile == null || effect.ProjectileType > 0) && (effect.Name == null || effect.BuffType > 0)
                    && (effect.Rain == null || effect.RainType > 0), $"Shortflurry de {weapon} : effet {type} résolu");
                if (effect?.Projectile != null)
                    Expect(effect.Projectile.StartsWith("CalamityFandom/") == FandomMode.IsFull || weapon is "Submarine Shocker" or "Spore Knife" or "Sahara Slicers" or "Caliburn" or "True Caliburn" or "True Night's Stabber" or "Terra Shiv"
                        || type == "throwClone", $"Shortflurry de {weapon} : projectile du bon mode ({effect.Projectile})");
            }
            // Full Fandom: Galileo Gladius and Cosmic Shiv fire the ported 2.0.1.005 projectiles, the Spore Knife is a shortsword again
            foreach (var (weapon, legacy) in new[] { ("Galileo Gladius", ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.GalileoGladiusHeldProj>()),
                ("Cosmic Shiv", ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.CosmicShivProj>()),
                ("Spore Knife", ModContent.ProjectileType<Content.Legacy.Projectiles.Melee.SporeKnifeShortsword>()) })
            {
                var sample = ContentSamples.ItemsByType[WikiRecipes.ResolveItem(weapon)];
                Expect((sample.shoot == legacy) == FandomMode.IsFull, $"{weapon} : estoc de 2.0.1.005 en Full Fandom seulement (shoot {sample.shoot})");
            }
            Expect(!Common.Shortstrike.ShortstrikeData.IsShortsword(ContentSamples.ItemsByType[ItemID.CopperBroadsword]), "la Copper Broadsword n'en est pas une");
            int sahara = WikiRecipes.ResolveItem("Sahara Slicers");
            if (sahara > 0)
                Expect(byItem.ContainsKey(sahara) == !FandomMode.IsFull, "Shortflurry des Sahara Slicers hors Full Fandom (Calamity++ et sa couche Minimal)");
            Report($"shortstrike : {byItem.Count} épées courtes du tableau en jeu, {Common.Shortstrike.ShortstrikeData.MissingWeapons.Count} absentes ("
                + string.Join(", ", Common.Shortstrike.ShortstrikeData.MissingWeapons) + "), noms non résolus : "
                + string.Join(" ; ", Common.Shortstrike.ShortstrikeData.MissingNames));
        }

        private void CheckRecipeConditions()
        {
            // Calamity recipe locked (tier 1 of Draedon's arsenal) and modified by the wiki: the condition stays
            if (ModContent.TryFind<ModItem>("CalamityMod", "DecryptionComputer", out var computer))
            {
                var recipes = Main.recipe.Take(Recipe.numRecipes).Where(r => !r.Disabled && r.createItem.type == computer.Type).ToList();
                Expect(recipes.Count > 0 && recipes.All(r => r.Conditions.Count > 0),
                    $"Decryption Computer garde sa condition de palier : {string.Join(", ", recipes.Select(r => r.Conditions.Count))}");
            }
            // Items nothing gives yet never block another item (glossary.json → unsourcedIngredients)
            var unsourced = new[] { "Primordial Light Shard", "Psy Rod", "Onyx Purge", "Refined Aegisalt", "Refined Ferozium", "Refined Violium", "Aegisalt Ore", "Ferozium Ore", "Violium Ore" }
                .Select(WikiRecipes.ResolveItem).ToHashSet();
            var waiting = Main.recipe.Take(Recipe.numRecipes).Where(r => !r.Disabled && !unsourced.Contains(r.createItem.type) && r.requiredItem.Any(i => unsourced.Contains(i.type)))
                .Select(r => r.createItem.Name).ToList();
            Expect(!unsourced.Contains(-1) && waiting.Count == 0, $"no recipe waits for an item without a source ({string.Join(", ", waiting)})");
            var free = Main.recipe.Take(Recipe.numRecipes).Where(r => !r.Disabled && r.requiredItem.Count == 0 && r.createItem.type > 0 && r.createItem.ModItem?.Name is not ("Death" or "Revenge")).Select(r => r.createItem.Name).ToList();
            Expect(free.Count == 0, $"no recipe without ingredients ({string.Join(", ", free)})");
        }

        private void CheckDebugItems()
        {
            // One test sword per element (single element) + Moon Burnt, and the dummy
            foreach (Element e in Enum.GetValues<Element>())
            {
                bool ok = Mod.TryFind<ModItem>($"TestSword{e}", out var sword)
                    && ElementData.ItemElements.TryGetValue(sword.Type, out var els) && els.Length == 1 && els[0] == e;
                Expect(ok, $"épée de test {e}");
            }
            Expect(Mod.TryFind<ModItem>("TestSwordMoonBurnt", out _), "épée de test Moon Burnt");
            Expect(ContentSamples.NpcsByNetId[ModContent.NPCType<Content.Debug.FandomTestDummy>()].lifeMax == Content.Debug.FandomTestDummy.Life,
                "vie du mannequin de test");
        }

        private void CheckLoot()
        {
            foreach (var (npc, rule, what) in WikiLoot.Added)
                Expect(Main.ItemDropsDB.GetRulesForNPCID(npc, false).Contains(rule), $"butin de {Lang.GetNPCNameValue(npc)} absent : {what}");
            Expect(WikiLoot.Added.Count > 50, $"drops ajoutés : {WikiLoot.Added.Count}");
            // Bestiary copied again after our changes (Calamity then adds a "God Seed" drop in PostSetupRecipes,
            // missing from the bestiary as in a normal game): the modified NPCs that have an entry were copied again
            foreach (int npc in WikiLoot.Added.Select(a => a.npc).Distinct())
            {
                var entry = Main.BestiaryDB.FindEntryByNPCID(npc);
                if (!entry.Info.OfType<Terraria.GameContent.Bestiary.NPCNetIdBestiaryInfoElement>().Any(e => e.NetId == npc))
                    continue;
                int shown = entry.Info.Count(e => e is Terraria.GameContent.Bestiary.ItemDropBestiaryInfoElement);
                Expect(WikiLoot.BestiaryLines.TryGetValue(npc, out int lines) && shown == lines,
                    $"bestiaire de {Lang.GetNPCNameValue(npc)} : {shown} lignes pour {lines} drops recopiés");
            }
            // Conditions written in a note ("After defeating Calamitas", "In Hardmode"...): applied
            Expect(WikiLoot.Conditioned > 50, $"drops du wiki avec leur condition : {WikiLoot.Conditioned}");
            Expect(WikiLoot.Added.Any(a => a.what.Contains("[After defeating Calamitas]")), "Lumenyl après Calamitas (ennemis des abysses)");
            // Devil Fish: the wiki's condition replaces the game's (Depth Cells after Calamitas, Abyss Ore after Golem)
            Expect(WikiLoot.Added.Any(a => a.what.StartsWith("Depth Cells") && a.what.Contains("[After defeating Calamitas]")),
                "Devil Fish : Depth Cells après Calamitas (et non après Leviathan)");
            Expect(WikiLoot.Added.Any(a => a.what.Contains("3-9") && a.what.Contains("[After defeating Golem]")),
                "Devil Fish : Abyss Ore 3-9 après Golem, condition affichée");
            // Every endgame recipe needs these stations: their own recipe must never wait for a missing item (22/12)
            foreach (string station in new[] { "Essential Essence Bar", "Cosmic Anvil", "Draedon's Forge" })
                Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => !r.Disabled && r.createItem.type == WikiRecipes.ResolveItem(station)), $"{station} : recette active");
            // Fishing crates (22/12): what the wiki lists and Calamity removed comes back, with its condition
            Expect(WikiLoot.CrateProblems.Count == 0, "caisses de pêche : " + string.Join(" ; ", WikiLoot.CrateProblems));
            Expect(WikiLoot.AddedToCrates.Count > 40, $"objets ajoutés aux caisses de pêche : {WikiLoot.AddedToCrates.Count}");
            foreach (var (crate, item, what) in WikiLoot.AddedToCrates)
            {
                var given = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForItemID(crate))
                    r.ReportDroprates(given, new DropRateInfoChainFeed(1f));
                Expect(given.Any(r => r.itemId == item), $"{Lang.GetItemNameValue(crate)} donne : {what}");
            }
            // Treasure bag never removed (documented by the Treasure Bag page), even in Full Fandom
            if (ModContent.TryFind<ModNPC>("CalamityMod", "DesertScourgeHead", out var scourge) && ModContent.TryFind<ModItem>("CalamityMod", "DesertScourgeBag", out var bag))
            {
                var rates = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(scourge.Type, false))
                    r.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                Expect(rates.Any(r => r.itemId == bag.Type), "Desert Scourge lâche toujours son sac en Expert");
                // Expert (decision of 22/10): Parched Scale in the bag in Calamity++, directly in Full Fandom
                int scale = WikiRecipes.ResolveItem("Parched Scale");
                var bagRates = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForItemID(bag.Type))
                    r.ReportDroprates(bagRates, new DropRateInfoChainFeed(1f));
                bool direct = rates.Any(r => r.itemId == scale && r.conditions?.Any(c => c is Conditions.IsExpert) == true);
                bool inBag = bagRates.Any(r => r.itemId == scale);
                Expect(FandomMode.IsFull ? direct : inBag, $"Parched Scale en Expert (direct : {direct}, dans le sac : {inBag})");
            }
            foreach (var (bagType, rule, what) in WikiLoot.AddedToBags)
                Expect(Main.ItemDropsDB.GetRulesForItemID(bagType).Contains(rule), $"contenu de {Lang.GetItemNameValue(bagType)} absent : {what}");
            // Worm segments: same life as the head (otherwise the head aligns with the body's life)
            foreach (string segment in new[] { "DesertScourgeBody", "DesertScourgeTail" })
            {
                int life = ModContent.TryFind("CalamityMod", segment, out ModNPC part) ? ContentSamples.NpcsByNetId[part.Type].lifeMax : 0;
                Expect(life == 350000, $"{segment}: 350,000 life like its head ({life})");
            }
            string reports = ReportsFolder;
            if (!string.IsNullOrEmpty(reports))
                WikiLoot.WriteReport(reports);
            Report($"butin : {WikiLoot.Added.Count} drops ajoutés, {WikiLoot.AddedToBags.Count} dans les sacs ({WikiLoot.RemovedFromBags} retirés), {WikiLoot.AlreadyDropped} déjà présents, {WikiLoot.Conditioned} avec condition, {WikiLoot.Conditional} conditionnels ignorés, "
                + $"{WikiLoot.MissingNPCs.Count} PNJ et {WikiLoot.MissingItems.Count} objets introuvables");
        }

        private void CheckNPCStats()
        {
            foreach (var (name, stats) in WikiStats.NPCs)
            {
                if (!ModContent.TryFind<ModNPC>("CalamityMod", name, out var modNPC))
                {
                    failures.Add($"PNJ {name} introuvable dans Calamity");
                    continue;
                }
                NPC npc = ContentSamples.NpcsByNetId[modNPC.Type];
                if (stats.Defense is int def)
                    Expect(npc.defense == def, $"PNJ {name} defense {npc.defense} != {def}");
                Expect(npc.lifeMax > 0, $"PNJ {name} lifeMax {npc.lifeMax}");
            }
        }
    }
}
