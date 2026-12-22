using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Multiplayer check. Does nothing unless the game or the server was started by tools/showcase/mp_check.py, which sets CALFANDOM_MP
    /// ("server" or "client"), CALFANDOM_MP_PORT, CALFANDOM_MP_OUT (file written) and, for the server, CALFANDOM_MP_LIST (bosses).
    /// The server summons each boss, lowers its life step by step, then kills it; both sides write what they see twice a
    /// second, and the script compares: missing NPCs, projectiles that only one side has, fields of the bosses that differ.
    /// </summary>
    public class MultiplayerCheck : ModSystem
    {
        private static readonly string Side = Environment.GetEnvironmentVariable("CALFANDOM_MP");
        public static bool Enabled => !string.IsNullOrEmpty(Side);
        private static bool ServerSide => Side == "server";

        /// <summary>Length of a fight, in ticks: the life goes down at 1/4, 1/2 and 3/4 of it. A group (A+B+C) fights for a shorter time.</summary>
        private static int Fight => fought.Count > 1 ? 60 * 8 : 60 * 16;
        private const int Pause = 60 * 2;

        private static StreamWriter output;
        private static List<string> bosses;
        private static int index = -1, timer, menuTimer, ticks;
        private static bool joined, ready;
        private static readonly List<int> fought = new();
        /// <summary>Hostile projectiles created by the client itself: in multiplayer, only the server may.</summary>
        private static readonly HashSet<string> reported = new();

        public override void Load()
        {
            if (!Enabled)
                return;
            output = new StreamWriter(Environment.GetEnvironmentVariable("CALFANDOM_MP_OUT")!) { AutoFlush = true };
            if (ServerSide)
                bosses = File.ReadAllLines(Environment.GetEnvironmentVariable("CALFANDOM_MP_LIST")!).Where(l => l.Trim() != "").ToList();
            else
                On_Main.DoUpdate += Join;
            Logging("loaded");
        }

        public override void Unload()
        {
            output?.Dispose();
            output = null;
        }

        public override void PostSetupRecipes() => ready = true;

        private static void Logging(string text) => output?.WriteLine(JsonSerializer.Serialize(new { t = Now, log = text }));
        private static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        /// <summary>The client joins by itself, with the throwaway player of the showcase.</summary>
        private static void Join(On_Main.orig_DoUpdate orig, Main self, ref GameTime gameTime)
        {
            typeof(Game).GetField("INTERNAL_isActive", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(self, true);
            orig(self, ref gameTime);
            if (joined || !ready || !Main.gameMenu || Main.showSplash || ++menuTimer < 120)
                return;
            joined = true;
            Main.LoadPlayers();
            PlayerFileData file = Main.PlayerList.First(p => p.Name == "Showcase");
            file.SetAsActive();
            Netplay.ListenPort = int.Parse(Environment.GetEnvironmentVariable("CALFANDOM_MP_PORT")!);
            Netplay.SetRemoteIP("127.0.0.1");
            Main.menuMultiplayer = true;
            Main.menuMode = MenuID.Status;
            Netplay.StartTcpClient();
            Logging("joining");
        }

        public override void PostUpdateEverything()
        {
            if (!Enabled || Main.gameMenu)
                return;
            ticks++;
            if (ServerSide)
                Direct();
            else
                Watch();
            if (ticks % 30 == 0)
                Record();
        }

        private static Player Fighter => Main.player.FirstOrDefault(p => p.active && !p.dead);

        private static void Direct()
        {
            Player player = Fighter;
            if (player == null)
                return;
            timer++;
            if (index < 0)
            {
                // Everything a boss needs to use all its attacks
                if (timer == 1)
                {
                    Main.hardMode = true;
                    Main.GameMode = GameModeID.Expert;
                    CalamityWorld.revenge = true;
                    NetMessage.SendData(MessageID.WorldData);
                }
                if (timer == 200 && bosses[0].StartsWith('*'))
                    bosses = Enemies(bosses[0].Split(' '));
                if (timer > 300)
                    Next();
                return;
            }
            foreach (int type in fought)
            {
                NPC boss = Main.npc.FirstOrDefault(n => n.active && n.type == type);
                if (boss != null && (timer == Fight / 4 || timer == Fight / 2 || timer == Fight * 3 / 4))
                {
                    boss.life = Math.Max(1, (int)(boss.lifeMax * (timer == Fight / 4 ? 0.7f : timer == Fight / 2 ? 0.42f : 0.15f)));
                    boss.netUpdate = true;
                }
                if (timer == Fight)
                {
                    Logging(boss == null ? NPCLoader.GetNPC(type).Name + " gone before its end" : "killed");
                    boss?.StrikeInstantKill();
                }
            }
            if (timer >= Fight + Pause)
                Next();
        }

        /// <summary>"* part parts": every enemy that is neither a boss nor a piece of a worm, eight at a time.</summary>
        private static List<string> Enemies(string[] line)
        {
            var names = ModContent.GetInstance<CalamityFandom>().GetContent<ModNPC>().Where(n => !n.Name.Contains("Body") && !n.Name.Contains("Tail"))
                .Where(n => ContentSamples.NpcsByNetId[n.Type] is { boss: false, townNPC: false, friendly: false, lifeMax: > 5 }).Select(n => n.Name).OrderBy(n => n).ToList();
            var groups = names.Chunk(8).Select(g => string.Join('+', g)).ToList();
            Logging($"{names.Count} enemies, {groups.Count} groups");
            return groups.Where((_, i) => i % int.Parse(line[2]) == int.Parse(line[1]) - 1).ToList();
        }

        private static void Next()
        {
            foreach (NPC npc in Main.npc.Where(n => n.active))
            {
                npc.active = false;
                NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
            }
            foreach (Projectile projectile in Main.projectile.Where(p => p.active))
                projectile.Kill();
            timer = 0;
            if (++index >= bosses.Count)
            {
                fought.Clear();
                Logging("done");
                index = bosses.Count - 1;
                timer = int.MinValue / 2;
                return;
            }
            string[] parts = bosses[index].Split('@');
            Main.dayTime = parts.Contains("day");
            Main.time = Main.dayTime ? 20000 : 12000;
            NetMessage.SendData(MessageID.WorldData);
            string[] names = parts[0].Split('+');
            fought.Clear();
            Logging("boss " + parts[0]);
            Player player = Fighter;
            for (int i = 0; i < names.Length; i++)
            {
                if (!ModContent.TryFind("CalamityFandom", names[i], out ModNPC found))
                {
                    Logging(names[i] + " unknown");
                    continue;
                }
                fought.Add(found.Type);
                NPC.NewNPC(new EntitySource_WorldEvent(), (int)player.Center.X + (i % 2 == 0 ? 200 : -200) * (1 + i / 4), (int)player.Center.Y - (i % 4 < 2 ? 40 : 300),
                    found.Type, 1, Target: player.whoAmI);
            }
        }

        /// <summary>The client's player walks from side to side and doesn't die.</summary>
        private static void Watch()
        {
            Player player = Main.LocalPlayer;
            player.statLife = player.statLifeMax2;
            foreach (Projectile p in Main.projectile)
                if (p.active && p.owner == Main.myPlayer && p.hostile && !p.friendly && reported.Add(p.Name + timer / 960))
                    Logging("client-made hostile projectile: " + (p.ModProjectile?.Name ?? ProjectileID.Search.GetName(p.type)));
            timer++;
        }

        private static object Value(object value) => value switch
        {
            bool b => b ? 1 : 0,
            Enum e => Convert.ToInt32(e),
            float f => float.IsFinite(f) ? Math.Round(f, 1) : 0,
            _ => value,
        };

        private static void Record()
        {
            var npcs = Main.npc.Where(n => n.active && n.ModNPC?.Mod.Name == "CalamityFandom").Select(n => new
            {
                i = n.whoAmI,
                n = n.ModNPC.Name,
                l = n.life,
                x = (int)n.Center.X,
                y = (int)n.Center.Y,
                ai = n.ai.Select(a => Value(a)),
                f = !fought.Contains(n.type) && ServerSide ? null : n.ModNPC.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                    .Where(f => f.DeclaringType!.Assembly == typeof(MultiplayerCheck).Assembly && (f.FieldType.IsEnum || f.FieldType == typeof(int) || f.FieldType == typeof(bool)
                        || f.FieldType == typeof(float))).ToDictionary(f => f.Name, f => Value(f.GetValue(n.ModNPC))),
            });
            var projectiles = Main.projectile.Where(p => p.active && p.hostile).GroupBy(p => p.ModProjectile?.Name ?? ProjectileID.Search.GetName(p.type))
                .ToDictionary(g => g.Key, g => g.Count());
            output.WriteLine(JsonSerializer.Serialize(new { t = Now, npcs, projectiles }));
        }
    }

    public class MultiplayerCheckPlayer : ModPlayer
    {
        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource)
        {
            if (!MultiplayerCheck.Enabled)
                return true;
            Player.statLife = Player.statLifeMax2;
            return false;
        }

        public override void SetControls()
        {
            if (!MultiplayerCheck.Enabled || Player.whoAmI != Main.myPlayer)
                return;
            bool left = Main.GameUpdateCount / 90 % 2 == 0;
            Player.controlLeft = left;
            Player.controlRight = !left;
            Player.controlJump = Main.GameUpdateCount % 60 < 20;
        }
    }
}
