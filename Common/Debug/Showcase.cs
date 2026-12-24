using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>One shot of the showcase, read from tools/showcase/scenes.json (see tools/showcase/README.md).</summary>
    public class ShowcaseScene
    {
        public string Name { get; set; } = "scene";
        /// <summary>NPCs to spawn: class name of this mod, "CalamityMod/Class", or wiki page title.</summary>
        public string[] Npcs { get; set; } = Array.Empty<string>();
        /// <summary>Spawn position from the player, in tiles.</summary>
        public float SpawnX { get; set; } = 22f;
        public float SpawnY { get; set; } = -12f;
        /// <summary>Life left on the first NPC when the recording starts (1 = full), to show a later phase.</summary>
        public float Life { get; set; } = 1f;
        /// <summary>Subworld class to enter first (Caelus, TheVoid, TheExosphere, DragonsAerie); null = main world.</summary>
        public string Subworld { get; set; }
        /// <summary>Position in the world as a fraction of its width, and height in tiles above the ground there.</summary>
        public float X { get; set; } = 0.42f;
        public float Height { get; set; } = 30f;
        /// <summary>Position as a fraction of the world's height instead of a height above the ground (-1 = unused).</summary>
        public float Y { get; set; } = -1f;
        /// <summary>Tile to start from (class name of this mod, or "Mod/Class"): the first one found, X and Y are ignored.</summary>
        public string Find { get; set; }
        /// <summary>Event of /wikievent to start with the scene (Common/Debug/SpawnCommands.cs).</summary>
        public string Event { get; set; }
        /// <summary>Generates every ore of the wiki first (Common/World/WikiOres.cs) and reports their number.</summary>
        public bool Ores { get; set; }
        /// <summary>Surface to start above: Forest, Snow, Jungle, Desert or Corruption (middle of the widest one), instead of X.</summary>
        public string Biome { get; set; }
        /// <summary>Offset from the start, in tiles (mostly with Find).</summary>
        public float OffsetX { get; set; }
        /// <summary>Extra light on the whole screen (0 = the game's own lighting), for the dark places.</summary>
        public float Light { get; set; }
        public bool Night { get; set; }
        /// <summary>Vanilla hour of the day, in ticks.</summary>
        public double Time { get; set; } = 27000;
        public bool Hardmode { get; set; } = true;
        public bool Revengeance { get; set; }
        /// <summary>Starting ai[0] of the NPCs (some bosses read it to start in another phase).</summary>
        public float Ai0 { get; set; }
        /// <summary>Time played before the recording starts, then recorded time, in seconds.</summary>
        public float Warmup { get; set; } = 3f;
        public float Seconds { get; set; } = 6f;
        /// <summary>Player movement: "orbit" (wide loop around the start), "hover", "pan" (straight line), "stand".</summary>
        public string Path { get; set; } = "orbit";
        public float Radius { get; set; } = 24f;
        /// <summary>Speed of the "pan" path, in tiles per second.</summary>
        public float PanX { get; set; } = 14f;
        public float PanY { get; set; }
        public string Weapon { get; set; }
        /// <summary>Ammo of the weapon (item class); null = the basic one.</summary>
        public string Ammo { get; set; }
        public string[] Armor { get; set; } = Array.Empty<string>();
        public string[] Accessories { get; set; } = Array.Empty<string>();
        /// <summary>Wears this page of the mod's accessories (5 per page) and armor instead (see <see cref="Showcase.EquipPage"/>).</summary>
        public int EquipPage { get; set; } = -1;
        /// <summary>Camera position between the player (0) and the first NPC (1).</summary>
        public float Focus { get; set; } = 0.5f;
        public float Zoom { get; set; } = 1f;
        /// <summary>Right clicks on the target every second (accessories with a right click).</summary>
        public bool RightClick { get; set; }
        /// <summary>Minion slots of the player. A summon weapon is then used only until its minion is there.</summary>
        public int Minions { get; set; }
        /// <summary>Buff given at the start (class name), mostly for a pet or a minion.</summary>
        public string Buff { get; set; }
        /// <summary>Furniture placed on the ground under the start, between two chests, then right clicked with this item in the inventory.</summary>
        public string Place { get; set; }
        public string PlaceItem { get; set; }
        public bool HidePlayer { get; set; }
        public bool Ui { get; set; }
    }

    /// <summary>
    /// Records the shots of the README and of the web page. Does nothing unless the game was started by
    /// tools/showcase/record.py, which sets CALFANDOM_SHOWCASE (scene file) and CALFANDOM_SHOWCASE_PORT.
    /// Makes a throwaway player and world in the isolated save folder, plays each scene with a fixed time step (the video
    /// stays smooth even when the game is slow) and sends the raw frames to the script through a local socket.
    /// </summary>
    public class Showcase : ModSystem
    {
        private const string SaveName = "Showcase";
        /// <summary>Game updates per recorded frame: 60 updates per second, 30 frames per second.</summary>
        private const int UpdatesPerFrame = 2;
        private const int SceneTimeout = 60 * 90;

        private static readonly string Script = Environment.GetEnvironmentVariable("CALFANDOM_SHOWCASE");
        public static bool Enabled => !string.IsNullOrEmpty(Script) && !Main.dedServ;

        private enum Step { Boot, Generating, Loading, Prepare, Travel, Warmup, Record, Done }

        private static readonly FieldInfo ActiveField =
            typeof(Game).GetField("INTERNAL_isActive", BindingFlags.Instance | BindingFlags.NonPublic);

        private static List<ShowcaseScene> scenes;
        private static TcpClient client;
        private static NetworkStream stream;
        private static byte[] pixels;
        private static Step step;
        private static int index;
        private static int timer;
        private static int sceneTimer;
        private static int updatesSinceFrame;
        private static int framesLeft;
        private static long totalUpdates;
        private static bool loaded;
        private static Task generation;
        private static Vector2 anchor;
        private static Vector2 camera;
        private static int target = -1;
        private static int targetType;

        public static ShowcaseScene Current => Enabled && step is Step.Warmup or Step.Record ? scenes[index] : null;
        public static bool Playing => Current != null;
        public static float SceneTime => sceneTimer / 60f;
        public static Vector2 Anchor => anchor;

        /// <summary>First NPC of the scene; found again by type if the fight replaced it.</summary>
        public static NPC Target
        {
            get
            {
                if (target >= 0 && Main.npc[target].active && Main.npc[target].type == targetType)
                    return Main.npc[target];
                target = targetType > 0 ? NPC.FindFirstNPC(targetType) : -1;
                return target >= 0 ? Main.npc[target] : null;
            }
        }

        public override void Load()
        {
            if (!Enabled)
                return;
            scenes = JsonSerializer.Deserialize<List<ShowcaseScene>>(File.ReadAllText(Script),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip });
            client = new TcpClient("127.0.0.1", int.Parse(Environment.GetEnvironmentVariable("CALFANDOM_SHOWCASE_PORT")!));
            stream = client.GetStream();
            step = Step.Boot;
            On_Main.DoUpdate += Update;
            Main.OnPostDraw += CaptureFrame;
        }

        public override void Unload()
        {
            if (stream == null)
                return;
            Main.OnPostDraw -= CaptureFrame;
            stream = null;
            client?.Dispose();
        }

        public override void PostSetupRecipes() => loaded = true;

        /// <summary>Message to the script: one letter, a 4-byte length, the content.</summary>
        private static void Send(char kind, byte[] data, int length)
        {
            if (stream == null)
                return;
            stream.WriteByte((byte)kind);
            stream.Write(BitConverter.GetBytes(length), 0, 4);
            stream.Write(data, 0, length);
        }

        private static void Send(char kind, string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            Send(kind, data, data.Length);
        }

        private static void Update(On_Main.orig_DoUpdate orig, Main self, ref GameTime gameTime)
        {
            // Exactly UpdatesPerFrame updates between two recorded frames, however slow the capture is
            if (step == Step.Record && updatesSinceFrame >= UpdatesPerFrame)
                return;
            // The game pauses when its window loses the focus: it must keep running behind other windows
            ActiveField?.SetValue(self, true);
            // The time before the shot is not filmed: played 4 times faster, except its last second
            int repeat = step == Step.Warmup && sceneTimer < scenes[index].Warmup * 60f - 60f ? 4 : 1;
            for (int i = 0; i < repeat; i++)
            {
                totalUpdates++;
                gameTime = new GameTime(TimeSpan.FromSeconds(totalUpdates / 60.0), TimeSpan.FromSeconds(1 / 60.0));
                orig(self, ref gameTime);
                updatesSinceFrame++;
                try
                {
                    if (totalUpdates % 300 == 0)
                        Send('H', "");
                    Advance();
                }
                catch (Exception e)
                {
                    Send('L', $"ERROR {step} {(index < scenes.Count ? scenes[index].Name : "")}: {e}");
                    if (step is Step.Boot or Step.Generating or Step.Loading)
                        Quit();
                    else
                        NextScene();
                    return;
                }
            }
        }

        private static void Go(Step next)
        {
            step = next;
            timer = 0;
        }

        private static void Quit()
        {
            Go(Step.Done);
            Send('Q', "");
        }

        private static void Advance()
        {
            timer++;
            switch (step)
            {
                case Step.Boot when loaded && Main.gameMenu && !Main.showSplash && timer > 120 && !string.IsNullOrEmpty(ItemIcons.Folder):
                    var errors = new List<string>();
                    int saved = ItemIcons.Save(ModContent.GetInstance<CalamityFandom>(), errors);
                    foreach (string error in errors)
                        Send('L', "ERROR " + error);
                    Send('L', $"{saved} icons saved");
                    Quit();
                    break;
                case Step.Boot when loaded && Main.gameMenu && !Main.showSplash && timer > 120:
                    MakePlayer();
                    Main.LoadWorlds();
                    WorldFileData world = Main.WorldList.FirstOrDefault(w => w.Name == SaveName);
                    if (world == null)
                    {
                        MakeWorld();
                        Go(Step.Generating);
                    }
                    else
                        Play(world);
                    break;
                case Step.Generating when generation.IsCompleted:
                    Main.LoadWorlds();
                    Send('W', "world generated");
                    Play(Main.WorldList.First(w => w.Name == SaveName));
                    break;
                case Step.Loading when !Main.gameMenu && timer > 90 && Main.LocalPlayer.active:
                    Main.autoSave = false;
                    Go(Step.Prepare);
                    break;
                case Step.Prepare:
                    Prepare(scenes[index]);
                    break;
                case Step.Travel when !Main.gameMenu && timer > 90 && InRightWorld(scenes[index]):
                    Setup(scenes[index]);
                    break;
                case Step.Travel when timer > SceneTimeout:
                    Send('L', $"ERROR {scenes[index].Name}: could not reach {scenes[index].Subworld ?? "the main world"}");
                    NextScene();
                    break;
                case Step.Warmup:
                    sceneTimer++;
                    if (sceneTimer >= scenes[index].Warmup * 60f)
                        StartRecording(scenes[index]);
                    break;
                case Step.Record:
                    sceneTimer++;
                    break;
            }
        }

        private static void MakePlayer()
        {
            Main.LoadPlayers();
            PlayerFileData file = Main.PlayerList.FirstOrDefault(p => p.Name == SaveName);
            if (file == null)
            {
                var player = new Player { name = SaveName, difficulty = PlayerDifficultyID.SoftCore, hair = 15 };
                player.hairColor = new Color(92, 52, 38);
                player.statLifeMax = player.statLife = 500;
                player.statManaMax = player.statMana = 200;
                PlayerFileData.CreateAndSave(player);
                // Read back from the disk: loading fills fields (journey powers) that spawning needs
                Main.LoadPlayers();
                file = Main.PlayerList.First(p => p.Name == SaveName);
            }
            file.SetAsActive();
        }

        private static void MakeWorld()
        {
            Main.maxTilesX = 4200;
            Main.maxTilesY = 1200;
            WorldGen.setWorldSize();
            Main.GameMode = GameModeID.Normal;
            WorldGen.WorldGenParam_Evil = 0;
            Main.worldName = SaveName;
            Main.ActiveWorldFileData = WorldFile.CreateMetadata(SaveName, false, Main.GameMode);
            Main.ActiveWorldFileData.SetSeed("20222022");
            generation = WorldGen.CreateNewWorld();
        }

        private static void Play(WorldFileData world)
        {
            world.SetAsActive();
            WorldGen.playWorld();
            Go(Step.Loading);
        }

        private static bool InRightWorld(ShowcaseScene scene) => scene.Subworld == null
            ? SubworldSystem.Current == null
            : SubworldSystem.Current?.Name == scene.Subworld;

        private static void Prepare(ShowcaseScene scene)
        {
            ClearEntities();
            if (InRightWorld(scene))
                Setup(scene);
            else
            {
                if (scene.Subworld == null)
                    SubworldSystem.Exit();
                else if (!SubworldSystem.Enter("CalamityFandom/" + scene.Subworld))
                    throw new InvalidOperationException("unknown subworld " + scene.Subworld);
                Go(Step.Travel);
            }
        }

        private static void ClearEntities()
        {
            foreach (NPC npc in Main.npc)
                npc.active = false;
            foreach (Projectile projectile in Main.projectile)
                projectile.active = false;
            foreach (Item item in Main.item)
                item.active = false;
            foreach (Dust dust in Main.dust)
                dust.active = false;
            foreach (Gore gore in Main.gore)
                gore.active = false;
            foreach (CombatText text in Main.combatText)
                text.active = false;
        }

        private static void Setup(ShowcaseScene scene)
        {
            Player player = Main.LocalPlayer;
            ClearEntities();
            Main.hardMode = scene.Hardmode;
            // Revengeance only exists in an Expert world
            Main.GameMode = scene.Revengeance ? GameModeID.Expert : GameModeID.Normal;
            CalamityMod.World.CalamityWorld.revenge = scene.Revengeance;
            Main.dayTime = !scene.Night;
            Main.time = scene.Time;
            Main.StopRain();
            Main.hideUI = !scene.Ui;
            Main.playerInventory = false;
            Dress(player, scene);
            if (scene.Ores)
                foreach (string line in World.WikiOres.GenerateAll())
                    Send('L', line);

            int x = scene.Biome != null ? BiomeCenter(scene.Biome) : Math.Clamp((int)(Main.maxTilesX * scene.X), 100, Main.maxTilesX - 100);
            int y = scene.Y >= 0f ? (int)(Main.maxTilesY * scene.Y) : Ground(x) - (int)scene.Height;
            if (scene.Find != null)
                (x, y) = FindTile(scene.Find, (int)scene.Height);
            anchor = new Vector2(x + scene.OffsetX, Math.Clamp(y, 60, Main.maxTilesY - 60)) * 16f;
            player.Teleport(anchor, TeleportationStyleID.DebugTeleport);
            player.velocity = Vector2.Zero;
            camera = anchor;

            if (scene.Buff != null)
                player.AddBuff(ModContent.Find<ModBuff>(scene.Buff.Contains('/') ? scene.Buff : "CalamityFandom/" + scene.Buff).Type, 36000);
            if (scene.Place != null)
                PlaceFurniture(player, scene, x);

            target = -1;
            targetType = 0;
            float side = 1f;
            foreach (string name in scene.Npcs)
            {
                int type = FindNpc(name);
                if (type <= 0)
                    throw new InvalidOperationException("unknown NPC " + name);
                Vector2 at = anchor + new Vector2(scene.SpawnX * side, scene.SpawnY) * 16f;
                int spawned = NPC.NewNPC(new EntitySource_Misc("Showcase"), (int)at.X, (int)at.Y, type, ai0: scene.Ai0, Target: player.whoAmI);
                side = -side;
                if (target < 0)
                {
                    target = spawned;
                    targetType = type;
                }
            }
            if (scene.Event != null)
                EventCommand.Events[scene.Event]();
            sceneTimer = 0;
            Uses = MaxProjectiles = 0;
            DamageDone = 0;
            Go(Step.Warmup);
        }

        /// <summary>First solid tile of the surface at this column, in tiles (below the floating islands).</summary>
        private static int Ground(int x)
        {
            for (int y = Math.Max(60, (int)(Main.worldSurface * 0.55)); y < Main.maxTilesY - 60; y++)
                if (WorldGen.SolidTile(x, y))
                    return y;
            return Main.maxTilesY / 2;
        }

        private static int BiomeCenter(string biome)
        {
            // Raised in the test world the first time
            if (biome == "StainedMountains")
            {
                if (!Content.Biomes.StainedMountainsSystem.Generated)
                    Send('L', "Stained Mountains: " + Content.Biomes.StainedMountainsSystem.Generate());
                return Content.Biomes.StainedMountainsSystem.Area.Center.X;
            }
            int[] ground = biome switch
            {
                "Forest" => new int[] { TileID.Grass },
                "Snow" => new int[] { TileID.SnowBlock, TileID.IceBlock },
                "Jungle" => new int[] { TileID.JungleGrass },
                "Desert" => new int[] { TileID.Sand },
                "Corruption" => new int[] { TileID.CorruptGrass },
                _ => throw new InvalidOperationException("unknown biome " + biome),
            };
            // Widest run of this ground, away from the beaches; a gap of 15 columns (pond, hole) doesn't end it
            int best = 0, center = 0, start = -1, last = -100;
            for (int x = 400; x < Main.maxTilesX - 400; x++)
            {
                if (!ground.Contains(Main.tile[x, Ground(x)].TileType))
                    continue;
                if (x - last > 15)
                    start = x;
                last = x;
                if (x - start > best)
                    (best, center) = (x - start, (start + x) / 2);
            }
            return best > 0 ? center : throw new InvalidOperationException("no surface " + biome);
        }

        private static (int x, int y) FindTile(string name, int height)
        {
            int type = ModContent.Find<ModTile>(name.Contains('/') ? name : "CalamityFandom/" + name).Type;
            for (int x = 50; x < Main.maxTilesX - 50; x++)
                for (int y = 50; y < Main.maxTilesY - 50; y++)
                    if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == type)
                        return (x, y - height);
            throw new InvalidOperationException($"no {name} tile in this world");
        }

        private static void PlaceFurniture(Player player, ShowcaseScene scene, int x)
        {
            int y = Ground(x);
            for (int i = x - 14; i <= x + 14; i++)
                for (int j = y - 12; j <= y; j++)
                {
                    if (j < y)
                        WorldGen.KillTile(i, j, noItem: true);
                    else
                        WorldGen.PlaceTile(i, j, TileID.GrayBrick, mute: true, forced: true);
                }
            foreach (int offset in new[] { -10, 9 })
                WorldGen.PlaceChest(x + offset, y - 1);
            int type = ModContent.Find<ModTile>(scene.Place.Contains('/') ? scene.Place : "CalamityFandom/" + scene.Place).Type;
            WorldGen.PlaceObject(x, y - 1, type, mute: true);
            bool placed = Main.tile[x, y - 1].HasTile && Main.tile[x, y - 1].TileType == type;
            if (scene.PlaceItem != null)
                player.inventory[1].SetDefaults(FindItem(scene.PlaceItem));
            bool clicked = placed && TileLoader.RightClick(x, y - 1);
            Send('L', $"{scene.Place}: placed {placed}, right click {clicked}, item left {!player.inventory[1].IsAir}");
        }

        private static int FindNpc(string name)
        {
            if (ModContent.TryFind(name.Contains('/') ? name : "CalamityFandom/" + name, out ModNPC npc))
                return npc.Type;
            return WikiNames.FindNPCs(name).FirstOrDefault();
        }

        private static int FindItem(string name)
        {
            if (string.IsNullOrEmpty(name))
                return 0;
            if (ModContent.TryFind(name.Contains('/') ? name : "CalamityFandom/" + name, out ModItem item))
                return item.Type;
            int type = WikiRecipes.ResolveItem(name);
            if (type <= 0)
                throw new InvalidOperationException("unknown item " + name);
            return type;
        }

        private static void Dress(Player player, ShowcaseScene scene)
        {
            foreach (Item item in player.inventory)
                item.TurnToAir();
            foreach (Item item in player.armor)
                item.TurnToAir();
            for (int i = 0; i < player.buffType.Length; i++)
                player.buffType[i] = player.buffTime[i] = 0;
            for (int i = 0; i < scene.Armor.Length && i < 3; i++)
                player.armor[i].SetDefaults(FindItem(scene.Armor[i]));
            for (int i = 0; i < scene.Accessories.Length && i < 5; i++)
                player.armor[3 + i].SetDefaults(FindItem(scene.Accessories[i]));
            if (scene.EquipPage >= 0)
                EquipPage(player, scene.EquipPage);
            player.selectedItem = 0;
            player.statLifeMax = 500;
            // tModLoader computes the maximum mana from the crystals: statManaMax alone goes back to 20
            player.ConsumedManaCrystals = Player.ManaCrystalMax;
            player.statManaMax = 200;
            if (scene.Weapon != null)
            {
                player.inventory[0].SetDefaults(FindItem(scene.Weapon));
                player.inventory[0].stack = player.inventory[0].maxStack;
                player.inventory[0].Calamity().Charge = player.inventory[0].Calamity().MaxCharge;
                int ammo = player.inventory[0].useAmmo;
                if (ammo > 0)
                {
                    player.inventory[54].SetDefaults(scene.Ammo == null ? ammo : FindItem(scene.Ammo));
                    player.inventory[54].stack = 9999;
                }
            }
        }

        private static string equipped = "";

        /// <summary>5 accessories of the mod and one piece per armor slot; the pages start over after the last accessory.</summary>
        private static void EquipPage(Player player, int page)
        {
            Item[] items = ModContent.GetInstance<CalamityFandom>().GetContent<ModItem>().Select(m => ContentSamples.ItemsByType[m.Type]).ToArray();
            Item[] accessories = items.Where(i => i.accessory).ToArray();
            Item[][] armor =
            {
                items.Where(i => i.headSlot > 0).ToArray(), items.Where(i => i.bodySlot > 0).ToArray(), items.Where(i => i.legSlot > 0).ToArray(),
            };
            int pages = Math.Max((accessories.Length + 4) / 5, armor.Max(a => a.Length));
            for (int i = 0; i < armor.Length; i++)
                if (armor[i].Length > 0)
                    player.armor[i].SetDefaults(armor[i][page % armor[i].Length].type);
            for (int i = 0; i < 5; i++)
                player.armor[3 + i].SetDefaults(accessories[(page * 5 + i) % accessories.Length].type);
            equipped = $"; page {page + 1}/{pages}: " + string.Join(", ", player.armor.Take(8).Select(i => i.ModItem?.Name));
        }

        private static void StartRecording(ShowcaseScene scene)
        {
            if (scene.Npcs.Length > 0 && Target == null)
                throw new InvalidOperationException("the NPC disappeared before the recording");
            framesLeft = (int)(scene.Seconds * 60f / UpdatesPerFrame);
            updatesSinceFrame = 0;
            var buffer = Main.instance.GraphicsDevice.PresentationParameters;
            pixels = new byte[buffer.BackBufferWidth * buffer.BackBufferHeight * 4];
            Send('S', $"{scene.Name}|{buffer.BackBufferWidth}|{buffer.BackBufferHeight}|{60 / UpdatesPerFrame}");
            Go(Step.Record);
        }

        private static void CaptureFrame(GameTime gameTime)
        {
            if (step != Step.Record || updatesSinceFrame < UpdatesPerFrame)
                return;
            Main.instance.GraphicsDevice.GetBackBufferData(pixels);
            Send('F', pixels, pixels.Length);
            CheckFrames();
            updatesSinceFrame = 0;
            if (--framesLeft <= 0)
            {
                Player player = Main.LocalPlayer;
                ShowcaseScene scene = scenes[index];
                Send('E', $"player {(player.Center - anchor) / 16f} from the start, dead {player.dead}"
                    + (scene.Weapon == null ? "" : $"; {scene.Weapon}: {Uses} uses, {MaxProjectiles} projectiles, {DamageDone} damage")
                    + (scene.EquipPage < 0 ? "" : equipped)
                    + (Target == null ? "" : $"; {Target.FullName} {Target.life}/{Target.lifeMax} at {(Target.Center - anchor) / 16f}"));
                NextScene();
            }
        }

        /// <summary>What the weapon of the scene did, warm-up included: uses, damage to the NPCs, most projectiles at once.</summary>
        public static int Uses, MaxProjectiles;
        public static long DamageDone;

        private static readonly HashSet<int> badFrames = new();
        private static readonly HashSet<int> badProjectiles = new();

        /// <summary>Reports, once per type, the NPCs drawn with a frame outside of their sprite (stretched pixels in the footage).</summary>
        private static void CheckFrames()
        {
            foreach (Projectile projectile in Main.ActiveProjectiles)
                if (projectile.ModProjectile?.Mod is CalamityFandom && projectile.frame >= Main.projFrames[projectile.type] && badProjectiles.Add(projectile.type))
                    Send('L', $"ERROR {projectile.ModProjectile.Name}: frame {projectile.frame} of {Main.projFrames[projectile.type]}");
            foreach (NPC npc in Main.ActiveNPCs)
            {
                Texture2D texture = TextureAssets.Npc[npc.type].Value;
                if ((npc.frame.Bottom > texture.Height || npc.frame.Right > texture.Width) && badFrames.Add(npc.type))
                    Send('L', $"ERROR {npc.ModNPC?.Name ?? npc.TypeName}: frame {npc.frame} outside of its sprite {texture.Width}x{texture.Height}");
            }
        }

        /// <summary>Reports the sprites of the mod whose height is not a multiple of their number of frames.</summary>
        private static void CheckSprites()
        {
            Mod mod = ModContent.GetInstance<CalamityFandom>();
            foreach (ModNPC npc in mod.GetContent<ModNPC>())
                CheckSprite(npc.Name, npc.Texture, Main.npcFrameCount[npc.Type]);
            foreach (ModProjectile projectile in mod.GetContent<ModProjectile>())
                CheckSprite(projectile.Name, projectile.Texture, Main.projFrames[projectile.Type]);
        }

        private static void CheckSprite(string name, string path, int frames)
        {
            int height = ModContent.Request<Texture2D>(path, ReLogic.Content.AssetRequestMode.ImmediateLoad).Value.Height;
            // Calamity's own sprites sometimes have 1 or 2 more lines
            if (frames > 1 && height % frames > 2)
                Send('L', $"ERROR {name}: height {height} for {frames} frames");
        }

        private static void NextScene()
        {
            ClearEntities();
            if (++index < scenes.Count)
                Go(Step.Prepare);
            else
            {
                CheckSprites();
                Quit();
            }
        }

        /// <summary>Where the player should be at this moment of the scene.</summary>
        public static Vector2 PlayerPath(ShowcaseScene scene)
        {
            float t = SceneTime;
            switch (scene.Path)
            {
                case "orbit":
                    // Around the start, not around the boss: bosses that stay above the player would climb forever
                    return anchor + new Vector2(MathF.Cos(t * 0.7f + MathF.PI), MathF.Sin(t * 1.4f) * 0.35f) * scene.Radius * 16f;
                case "pan":
                    return anchor + new Vector2(scene.PanX, scene.PanY) * t * 16f;
                case "stand":
                    return anchor;
                default:
                    return anchor + new Vector2(MathF.Sin(t * 0.8f) * scene.Radius * 0.5f, MathF.Sin(t * 1.7f) * 3f) * 16f;
            }
        }

        public override void PostUpdateEverything()
        {
            if (Current == null || Current.Light <= 0f)
                return;
            for (int x = -64; x < Main.screenWidth + 64; x += 48)
                for (int y = -64; y < Main.screenHeight + 64; y += 48)
                    Lighting.AddLight(Main.screenPosition + new Vector2(x, y), new Vector3(Current.Light));
        }

        public override void ModifyScreenPosition()
        {
            ShowcaseScene scene = Current;
            if (scene == null)
                return;
            Vector2 wanted = Main.LocalPlayer.Center;
            if (Target != null)
                wanted = Vector2.Lerp(wanted, Target.Center, scene.Focus);
            camera = sceneTimer < 5 || scene.Path == "pan" ? wanted : Vector2.Lerp(camera, wanted, 0.12f);
            Main.screenPosition = camera - new Vector2(Main.screenWidth, Main.screenHeight) / 2f;
        }

        public override void ModifyTransformMatrix(ref SpriteViewMatrix transform)
        {
            if (Current != null)
                transform.Zoom = new Vector2(Current.Zoom);
        }
    }

    /// <summary>Moves the showcase player along the scene's path, aims at the boss and attacks.</summary>
    public class ShowcasePlayer : ModPlayer
    {
        public override bool IsLoadingEnabled(Mod mod) => Showcase.Enabled;

        public override void PostUpdateEquips()
        {
            if (Showcase.Playing && Showcase.Current.Minions > 0)
                Player.maxMinions = Showcase.Current.Minions;
        }

        public override void SetControls()
        {
            if (!Showcase.Playing)
                return;
            NPC target = Showcase.Target;
            // Mana does not come back while attacking
            Player.statMana = Player.statManaMax2;
            // A weapon without auto reuse needs a new click each time
            bool summoned = Showcase.Current.Minions > 0 && Player.ownedProjectileCounts[Player.HeldItem.shoot] > 0;
            Player.controlUseItem = Showcase.Current.Weapon != null && target != null && !summoned
                && (Player.HeldItem.autoReuse || Player.releaseUseItem || Player.itemAnimation > 0);
            if (target != null)
            {
                Vector2 aim = target.Center - Main.screenPosition;
                Main.mouseX = (int)aim.X;
                Main.mouseY = (int)aim.Y;
                // Calamity's own copy of the cursor, read by weapons that follow it
                Player.Calamity().mouseWorldDeltaFromPlayer = target.Center - Player.MountedCenter;
            }
            if (Showcase.Current.RightClick)
            {
                Main.mouseRight = Main.mouseRightRelease = Main.GameUpdateCount % 60 == 0;
                // An attack on right click replaces the normal one
                if (ItemLoader.AltFunctionUse(Player.HeldItem, Player))
                {
                    Player.controlUseTile = Player.controlUseItem && Player.HeldItem.autoReuse || Main.GameUpdateCount % 2 == 0;
                    Player.controlUseItem = false;
                }
            }
        }

        private Vector2 last;

        /// <summary>Next position on the path, at most 2 tiles further: a boss that dashes doesn't drag the player along.</summary>
        private Vector2 Step()
        {
            if (Showcase.SceneTime < 0.05f)
                last = Player.Center;
            Vector2 move = Showcase.PlayerPath(Showcase.Current) - last;
            float speed = move.Length();
            return speed > 32f ? move * (32f / speed) : move;
        }

        public override void PreUpdateMovement()
        {
            if (!Showcase.Playing)
                return;
            // Only for the animations (legs, wings): the position is set in PostUpdate, through the tiles
            Vector2 move = Step();
            Player.velocity = new Vector2(MathHelper.Clamp(move.X, -12f, 12f), MathHelper.Clamp(move.Y, -8f, 8f));
            Player.fallStart = (int)(Player.position.Y / 16f);
            if (Showcase.Target != null)
                Player.direction = Showcase.Target.Center.X > Player.Center.X ? 1 : -1;
        }

        public override void PostUpdate()
        {
            if (!Showcase.Playing)
                return;
            last += Step();
            Player.Center = last;
            Player.statLife = Player.statLifeMax2;
            Player.statMana = Player.statManaMax2;
            Player.breath = Player.breathMax;
            if (Player.itemAnimation > 0 && Player.itemAnimation == Player.itemAnimationMax)
                Showcase.Uses++;
            int count = 0;
            foreach (Projectile projectile in Main.ActiveProjectiles)
                if (projectile.owner == Player.whoAmI && !projectile.hostile)
                    count++;
            Showcase.MaxProjectiles = Math.Max(Showcase.MaxProjectiles, count);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Showcase.DamageDone += damageDone;

        public override bool ImmuneTo(PlayerDeathReason damageSource, int cooldownCounter, bool dodgeable) => true;

        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource)
        {
            Player.statLife = Player.statLifeMax2;
            return false;
        }

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if (!Showcase.Playing || !Showcase.Current.HidePlayer)
                return;
            foreach (PlayerDrawLayer layer in PlayerDrawLayerLoader.Layers)
                layer.Hide();
        }
    }

    /// <summary>Only the scene's own NPCs, which cannot die during the shot.</summary>
    public class ShowcaseNPC : GlobalNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => Showcase.Enabled;

        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) => maxSpawns = 0;

        public override void PostAI(NPC npc)
        {
            ShowcaseScene scene = Showcase.Current;
            if (scene == null || npc != Showcase.Target)
                return;
            int wanted = Math.Max(1, (int)(npc.lifeMax * scene.Life));
            if (npc.life < wanted * 0.9f || npc.life > wanted)
                npc.life = wanted;
            npc.timeLeft = Math.Max(npc.timeLeft, 600);
        }
    }
}
