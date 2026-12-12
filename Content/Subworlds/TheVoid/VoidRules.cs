using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Subworlds.TheVoid
{
    /// <summary>
    /// Règles de The Void (page The Void) et Cave Entrance du monde principal.
    /// - Lumières : toute source posée s'éteint 8 s plus tard (torches, bougies, lampes, lanternes, candélabres, lustres,
    ///   feux de camp... basculés comme par un fil) ; les blocs lumineux sont détruits.
    /// - Lave et shimmer durcissent aussitôt (obsidienne, Aetherium).
    /// - Le Magic Mirror et ses améliorations (et la Recall Potion, [choix]) font sortir de The Void.
    /// - Monde principal : un Cave Entrance caché dans la roche des cavernes, posé une fois (anciens mondes compris).
    /// </summary>
    public class VoidSystem : ModSystem
    {
        /// <summary>Coin haut gauche du Cave Entrance du monde principal (0, 0 : pas encore posé).</summary>
        public static Point Entrance;
        /// <summary>Mis par le Cave Entrance de The Void : au retour, le joueur apparaît devant celui du monde.</summary>
        public static bool ReturnToEntrance;

        private static readonly List<(Point pos, int type, uint tick)> lights = new();
        private const int LightDelay = 8 * 60;

        public override void ClearWorld()
        {
            Entrance = Point.Zero;
            lights.Clear();
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (!SubworldSystem.AnyActive() && Entrance != Point.Zero)
            {
                tag["voidEntranceX"] = Entrance.X;
                tag["voidEntranceY"] = Entrance.Y;
            }
        }

        public override void LoadWorldData(TagCompound tag)
        {
            if (tag.ContainsKey("voidEntranceX"))
                Entrance = new Point(tag.GetInt("voidEntranceX"), tag.GetInt("voidEntranceY"));
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Entrance.X);
            writer.Write(Entrance.Y);
        }

        public override void NetReceive(BinaryReader reader) => Entrance = new Point(reader.ReadInt32(), reader.ReadInt32());

        public static void QueueLight(int i, int j, int type) => lights.Add((new Point(i, j), type, Main.GameUpdateCount));

        public override void PostUpdateEverything()
        {
            if (!TheVoid.Active)
            {
                lights.Clear();
                return;
            }
            for (int k = lights.Count - 1; k >= 0; k--)
            {
                var (pos, type, tick) = lights[k];
                if (Main.GameUpdateCount - tick < LightDelay)
                    continue;
                lights.RemoveAt(k);
                Tile t = Main.tile[pos.X, pos.Y];
                if (t.HasTile && t.TileType == type)
                    PutOut(pos.X, pos.Y, t);
            }
        }

        /// <summary>Éteint la source de lumière en (i, j) comme le ferait un fil ; détruit un bloc lumineux.</summary>
        public static void PutOut(int i, int j, Tile t)
        {
            bool? off = false;
            switch (t.TileType)
            {
                case TileID.Torches: Wiring.ToggleTorch(i, j, t, off); return;
                case TileID.Candles: case TileID.PlatinumCandle: case TileID.WaterCandle: case TileID.PeaceCandle: case TileID.ShadowCandle:
                    Wiring.ToggleCandle(i, j, t, off); return;
                case TileID.Lamps: Wiring.ToggleLamp(i, j, t, off, false); return;
                case TileID.HangingLanterns: Wiring.ToggleHangingLantern(i, j, t, off, false); return;
                case TileID.ChineseLanterns: case TileID.Candelabras: case TileID.DiscoBall: case TileID.PlatinumCandelabra: case TileID.ShimmerMonolith:
                    Wiring.Toggle2x2Light(i, j, t, off, false); return;
                case TileID.Chandeliers: Wiring.ToggleChandelier(i, j, t, off, false); return;
                case TileID.Campfire: Wiring.ToggleCampFire(i, j, t, off, false); return;
                case TileID.Lampposts: Wiring.ToggleLampPost(i, j, t, off, false); return;
                case TileID.Fireplace: Wiring.ToggleFirePlace(i, j, t, off, false); return;
                case TileID.HolidayLights: Wiring.ToggleHolidayLight(i, j, t, off); return;
            }
            if (TileID.Sets.Torch[t.TileType])
            {
                Wiring.ToggleTorch(i, j, t, off);
                return;
            }
            if (TileObjectData.GetTileData(t.TileType, 0) == null && Main.tileSolid[t.TileType])
            {
                // Bloc lumineux : détruit ([choix] il rend son objet)
                WorldGen.KillTile(i, j);
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, i, j);
                return;
            }
            // Meuble lumineux d'un mod : son propre comportement de fil
            TileLoader.GetTile(t.TileType)?.HitWire(i, j);
        }

        public override void PostUpdateWorld()
        {
            if (TheVoid.Active)
            {
                if (Main.GameUpdateCount % 15 == 0)
                    HardenLiquids();
                return;
            }
            if (Entrance == Point.Zero && !SubworldSystem.AnyActive() && Main.GameUpdateCount % 60 == 0)
                PlaceMainEntrance();
        }

        /// <summary>Lave -> obsidienne, shimmer -> Aetherium, autour de chaque joueur.</summary>
        private static void HardenLiquids()
        {
            foreach (Player p in Main.ActivePlayers)
            {
                Point c = p.Center.ToTileCoordinates();
                for (int x = c.X - 70; x <= c.X + 70; x++)
                    for (int y = c.Y - 50; y <= c.Y + 50; y++)
                    {
                        if (!WorldGen.InWorld(x, y, 2))
                            continue;
                        Tile t = Main.tile[x, y];
                        if (t.LiquidAmount == 0 || t.HasTile || (t.LiquidType != LiquidID.Lava && t.LiquidType != LiquidID.Shimmer))
                            continue;
                        ushort hard = t.LiquidType == LiquidID.Lava ? TileID.Obsidian : TileID.ShimmerBlock;
                        t.LiquidAmount = 0;
                        t.HasTile = true;
                        t.TileType = hard;
                        WorldGen.SquareTileFrame(x, y);
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendTileSquare(-1, x, y);
                    }
            }
        }

        /// <summary>Cave Entrance du monde principal : 4 × 4 au milieu d'un carré de 8 × 8 de roche, dans les cavernes,
        /// hors du Dungeon, du temple et des structures (aucune tuile de meuble ni brique de donjon sur le carré).</summary>
        public static void PlaceMainEntrance()
        {
            var rand = Main.rand;
            int top = (int)Main.rockLayer + 60, bottom = Main.maxTilesY - 260;
            if (bottom <= top)
                return;
            for (int tries = 0; tries < 4000; tries++)
            {
                int x = rand.Next(150, Main.maxTilesX - 158), y = rand.Next(top, bottom);
                if (!Suitable(x, y))
                    continue;
                for (int dx = 0; dx < 8; dx++)
                    for (int dy = 0; dy < 8; dy++)
                    {
                        Tile t = Main.tile[x + dx, y + dy];
                        t.LiquidAmount = 0;
                        if (!t.HasTile)
                        {
                            t.HasTile = true;
                            t.TileType = TileID.Stone;
                        }
                    }
                CaveEntranceTile.PlaceAt(x + 2, y + 2);
                for (int dx = -1; dx < 9; dx++)
                    for (int dy = -1; dy < 9; dy++)
                        if (dx < 1 || dy < 1 || dx > 6 || dy > 6)
                            WorldGen.SquareTileFrame(x + dx, y + dy);
                Entrance = new Point(x + 2, y + 2);
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendTileSquare(-1, x, y, 8, 8);
                    NetMessage.SendData(MessageID.WorldData);
                }
                return;
            }
        }

        private static bool Suitable(int x, int y)
        {
            int solid = 0;
            for (int dx = 0; dx < 8; dx++)
                for (int dy = 0; dy < 8; dy++)
                {
                    Tile t = Main.tile[x + dx, y + dy];
                    if (Main.wallDungeon[t.WallType] || t.WallType == WallID.LihzahrdBrickUnsafe)
                        return false;
                    if (t.HasTile)
                    {
                        if (Main.tileFrameImportant[t.TileType] || Main.tileDungeon[t.TileType] || t.TileType == TileID.LihzahrdBrick
                            || !Main.tileSolid[t.TileType] || TileID.Sets.Ore[t.TileType])
                            return false;
                        solid++;
                    }
                }
            // Caché derrière des blocs : la roche est déjà presque pleine
            return solid >= 56;
        }
    }

    /// <summary>Sources de lumière posées dans The Void : mises en file pour être éteintes 8 s plus tard.</summary>
    public class VoidGlobalTile : GlobalTile
    {
        public override void PlaceInWorld(int i, int j, int type, Item item)
        {
            if (TheVoid.Active && Main.tileLighted[type])
                VoidSystem.QueueLight(i, j, type);
        }
    }

    public class VoidPlayer : ModPlayer
    {
        public override void Load() => On_Player.Spawn += OnSpawn;

        /// <summary>Magic Mirror et améliorations (rappel) dans The Void : on sort de la dimension.</summary>
        private static void OnSpawn(On_Player.orig_Spawn orig, Player self, PlayerSpawnContext context)
        {
            if (context == PlayerSpawnContext.RecallFromItem && TheVoid.Active && self.whoAmI == Main.myPlayer)
            {
                VoidSystem.ReturnToEntrance = false;
                SubworldSystem.Exit();
                return;
            }
            orig(self, context);
        }

        public override void OnEnterWorld()
        {
            if (!VoidSystem.ReturnToEntrance || SubworldSystem.AnyActive())
                return;
            VoidSystem.ReturnToEntrance = false;
            Point e = VoidSystem.Entrance;
            if (e == Point.Zero)
                return;
            Player.Teleport(new Vector2((e.X + 2) * 16 - Player.width / 2, (e.Y + 4) * 16 - Player.height - 1), TeleportationStyleID.RodOfDiscord);
        }
    }

    /// <summary>
    /// Faune de The Void (page The Void, The pure dark) : rien d'autre n'y apparaît.
    /// Overgrowth : Glowflies ; Cliffs : Chasm Beast ; The pure dark : Angry Bones, Skeleton Archer, Skeleton Sniper,
    /// Skeleton Commando (des zombies à la place avant Skeletron), PV x 2 (Angry Bones x 4) ; The Nest : rien (salle
    /// du boss). [choix] Rock Pools : aucun ennemi tant que le wiki n'en nomme pas. Secretary : rare partout sauf le Nest (Content/NPCs/Secretary/).
    /// Les drapeaux Hardmode / après le Moon Lord des pages ne s'appliquent pas ici (accessible dès le début).
    /// </summary>
    public class VoidGlobalNPC : GlobalNPC
    {
        private static readonly int[] Skeletons = { NPCID.AngryBones, NPCID.AngryBonesBig, NPCID.AngryBonesBigMuscle, NPCID.AngryBonesBigHelmet,
            NPCID.SkeletonArcher, NPCID.SkeletonSniper, NPCID.SkeletonCommando };
        private static readonly int[] Zombies = { NPCID.Zombie, NPCID.BaldZombie, NPCID.PincushionZombie, NPCID.SlimedZombie, NPCID.SwampZombie, NPCID.TwiggyZombie };

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!TheVoid.Active)
                return;
            pool.Clear();
            VoidZone zone = TheVoid.ZoneAt(spawnInfo.SpawnTileY);
            // Secretary : rare, un seul à la fois, partout sauf le Nest ; tirée au sort à chaque tentative (une zone sans
            // autre ennemi, comme les Rock Pools, ne la ferait sinon apparaître à coup sûr)
            int secretary = ModContent.NPCType<NPCs.Secretary.SecretaryHead>();
            if (zone != VoidZone.Nest && !NPC.AnyNPCs(secretary) && Main.rand.NextFloat() < (zone == VoidZone.PureDark ? 0.05f : 0.015f))
            {
                pool[secretary] = 1f;
                return;
            }
            switch (zone)
            {
                case VoidZone.Overgrowth:
                    if (ModContent.TryFind<ModNPC>("CalamityFandom/Glowflies", out var glow))
                        pool[glow.Type] = 1f;
                    break;
                case VoidZone.Cliffs:
                    if (ModContent.TryFind<ModNPC>("CalamityFandom/ChasmBeast", out var beast))
                        pool[beast.Type] = 0.4f;
                    break;
                case VoidZone.PureDark:
                    if (NPC.downedBoss3)
                    {
                        pool[NPCID.AngryBones] = 0.5f;
                        pool[NPCID.AngryBonesBig] = 0.2f;
                        pool[NPCID.AngryBonesBigMuscle] = 0.2f;
                        pool[NPCID.AngryBonesBigHelmet] = 0.2f;
                        if (NPC.downedPlantBoss)
                        {
                            pool[NPCID.SkeletonArcher] = 0.3f;
                            pool[NPCID.SkeletonSniper] = 0.15f;
                            pool[NPCID.SkeletonCommando] = 0.15f;
                        }
                        else
                            pool[NPCID.SkeletonArcher] = 0.3f;
                    }
                    else
                        // « rarement » : zombies seulement, et peu
                        foreach (int z in Zombies)
                            pool[z] = 0.05f;
                    break;
            }
        }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (!TheVoid.Active || TheVoid.ZoneAt((int)(npc.Center.Y / 16)) != VoidZone.PureDark || System.Array.IndexOf(Skeletons, npc.type) < 0)
                return;
            int mult = npc.type == NPCID.AngryBones || npc.type == NPCID.AngryBonesBig || npc.type == NPCID.AngryBonesBigMuscle || npc.type == NPCID.AngryBonesBigHelmet ? 4 : 2;
            npc.lifeMax *= mult;
            npc.life = npc.lifeMax;
        }

        public override void SetDefaults(NPC npc)
        {
            // « Rare Creatures » : le Lifeform Analyzer signale la Chasm Beast (la Secretary a sa rareté dans sa classe)
            if (npc.ModNPC?.Mod == Mod && npc.ModNPC.Name == "ChasmBeast")
                npc.rarity = 1;
        }
    }

    /// <summary>[technique] Test : /wikivoid [overgrowth|pools|cliffs|dark|nest|exit|entrance].</summary>
    public class VoidCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;
        public override string Command => "wikivoid";
        public override string Usage => "/wikivoid [overgrowth|pools|cliffs|dark|nest|exit|entrance]";
        public override string Description => "Enters The Void, moves between its zones, or goes to the main world's Cave Entrance (testing).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            string arg = args.Length > 0 ? args[0].ToLowerInvariant() : "";
            Player p = caller.Player;
            if (!TheVoid.Active)
            {
                if (arg == "entrance")
                {
                    if (VoidSystem.Entrance == Point.Zero)
                        VoidSystem.PlaceMainEntrance();
                    Point e = VoidSystem.Entrance;
                    if (e == Point.Zero)
                    {
                        caller.Reply("No room found for the Cave Entrance.", Color.Red);
                        return;
                    }
                    p.Teleport(new Vector2((e.X + 2) * 16 - p.width / 2, (e.Y + 4) * 16 - p.height - 1), TeleportationStyleID.RodOfDiscord);
                    caller.Reply($"Cave Entrance at {e.X}, {e.Y}.");
                    return;
                }
                SubworldSystem.Enter<TheVoid>();
                return;
            }
            if (arg == "exit")
            {
                VoidSystem.ReturnToEntrance = true;
                SubworldSystem.Exit();
                return;
            }
            int y = arg switch
            {
                "overgrowth" => TheVoid.OvergrowthTop + 150,
                "pools" => TheVoid.RockPoolsTop + 150,
                "cliffs" => TheVoid.CliffsTop + 150,
                "dark" => TheVoid.PureDarkTop + 150,
                "nest" => TheVoid.NestBottom - 10,
                _ => -1,
            };
            if (y < 0)
            {
                caller.Reply(Usage, Color.Yellow);
                return;
            }
            Point spot = FindAir(TheVoid.W / 2, y);
            p.Teleport(spot.ToWorldCoordinates(8, 0) - new Vector2(p.width / 2, p.height - 16), TeleportationStyleID.RodOfDiscord);
        }

        /// <summary>Case libre (2 × 3, sans liquide) la plus proche du point visé, en spirale grossière.</summary>
        private static Point FindAir(int cx, int cy)
        {
            for (int r = 0; r < 400; r += 2)
                for (int dx = -r; dx <= r; dx += 2)
                    foreach (int dy in new[] { -r, r })
                    {
                        int x = cx + dx, y = cy + dy;
                        if (Free(x, y))
                            return new Point(x, y);
                        if (Free(cx + dy, cy + dx))
                            return new Point(cx + dy, cy + dx);
                    }
            return new Point(cx, cy);
        }

        private static bool Free(int x, int y)
        {
            if (!WorldGen.InWorld(x, y, 10))
                return false;
            for (int i = 0; i < 2; i++)
                for (int j = -2; j <= 0; j++)
                {
                    Tile t = Main.tile[x + i, y + j];
                    if ((t.HasTile && Main.tileSolid[t.TileType]) || t.LiquidAmount > 0)
                        return false;
                }
            return true;
        }
    }
}
