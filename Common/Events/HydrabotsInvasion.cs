using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Content.NPCs.Hydrabots;
using CalamityFandom.Content.NPCs.Umbrus;
using CalamityMod.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Events
{
    /// <summary>
    /// Wiki: Hydrabots Invasion.txt — eleven waves of robots, each with an exact number of enemies to destroy. One chance in 12
    /// each night, stops when the player dies or leaves the world. Enemies have 50% more life and damage from wave 8.
    /// Finishing wave 7 lets Hallowed enemies drop Flashing Light Essences and Underworld enemies Pulsing Night Essences;
    /// finishing the invasion lets Astral Infection enemies drop Lethal Disease Canisters (WikiLootCondition).
    /// Sodis and the Ancient Cutter do not exist yet: unlocked by Umbrus, wave 11 without its boss (docs/decisions.md).
    /// </summary>
    public class HydrabotsInvasion : ModSystem
    {
        private const int MaxAlive = 8;
        private const string Key = "Mods.CalamityFandom.HydrabotsInvasion.";

        public static bool Active;
        public static int Wave = 1;
        /// <summary>Saved in the world.</summary>
        public static bool Wave7Done, Completed;

        private static readonly Dictionary<int, int> remaining = new();
        private static int total, left, target, spawnTimer;
        private static bool wasDay;

        public static (int type, int count)[] WaveEnemies(int wave)
        {
            int mu = ModContent.NPCType<MicronUFO>(), mt = ModContent.NPCType<MicronTesseracta>();
            int au = ModContent.NPCType<AdvanctoryUFO>(), at = ModContent.NPCType<AdvanctoryTesseracta>();
            int hu = ModContent.NPCType<HydrastaticUFO>(), ht = ModContent.NPCType<HydrastaticTesseracta>();
            int walk = ModContent.NPCType<Walkbot>(), mask = ModContent.NPCType<Maskbot>();
            return wave switch
            {
                1 => new[] { (mu, 10) },
                2 => new[] { (mu, 8), (mt, 4) },
                3 => new[] { (mu, 6), (au, 6) },
                4 => new[] { (mt, 6), (walk, 2) },
                5 => new[] { (mu, 8), (mt, 4), (at, 4) },
                6 => new[] { (au, 8), (at, 6), (walk, 4) },
                7 => new[] { (at, 8), (mask, 6) },
                8 => new[] { (hu, 12), (mask, 2) },
                9 => new[] { (hu, 6), (at, 10), (walk, 6) },
                10 => new[] { (ht, 6), (mu, 20) },
                _ => new[] { (hu, 6), (at, 6), (mask, 6), (ht, 6), (au, 6) },
            };
        }

        public static float Progress => total <= 0 ? 0f : MathHelper.Clamp(1f - left / (float)total, 0f, 1f);

        public static bool Start(Player player)
        {
            if (Active || player.dead || Main.netMode == NetmodeID.MultiplayerClient || SubworldSystem.AnyActive())
                return false;
            Active = true;
            target = player.whoAmI;
            Announce("Start");
            BeginWave(1);
            return true;
        }

        private static void BeginWave(int wave)
        {
            Wave = wave;
            remaining.Clear();
            foreach (var (type, count) in WaveEnemies(wave))
                remaining[type] = count;
            total = left = remaining.Values.Sum();
            spawnTimer = -120;
            Announce("Wave", wave);
            Sync();
        }

        private static void Stop(string message)
        {
            Active = false;
            remaining.Clear();
            total = left = 0;
            Wave = 1;
            if (message != null)
                Announce(message);
            Sync();
        }

        public static void Killed(int type)
        {
            if (!Active || Main.netMode == NetmodeID.MultiplayerClient || !remaining.TryGetValue(type, out int count) || count <= 0)
                return;
            remaining[type] = count - 1;
            left = remaining.Values.Sum();
            if (left > 0)
            {
                Sync();
                return;
            }
            if (Wave == 7 && !Wave7Done)
            {
                Wave7Done = true;
                Announce("Essences");
            }
            if (Wave < 11)
            {
                BeginWave(Wave + 1);
                return;
            }
            bool first = !Completed;
            Completed = true;
            Stop("End");
            if (first)
                Announce("Canisters");
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            bool dusk = wasDay && !Main.dayTime;
            wasDay = Main.dayTime;
            if (!Active)
            {
                if (!dusk || !UmbrusSystem.Downed || SubworldSystem.AnyActive() || Main.invasionType != 0 || Main.bloodMoon || Main.pumpkinMoon
                    || Main.snowMoon || Main.CurrentFrameFlags.AnyActiveBossNPC || !Main.rand.NextBool(12))
                    return;
                var able = Main.player.Where(p => p.active && !p.dead && p.position.Y < Main.worldSurface * 16.0).ToList();
                if (able.Count > 0)
                    Start(Main.rand.Next(able));
                return;
            }

            Player player = Main.player[target];
            if (!player.active || player.dead)
            {
                Player other = Main.player.FirstOrDefault(p => p.active && !p.dead && p.Distance(player.Center) < 3200f);
                if (other == null)
                {
                    Stop("Stopped");
                    return;
                }
                target = other.whoAmI;
                player = other;
            }
            if (++spawnTimer < 40)
                return;
            spawnTimer = 0;
            SpawnOne(player);
        }

        private static void SpawnOne(Player player)
        {
            var alive = new Dictionary<int, int>();
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.ModNPC is Hydrabot)
                {
                    // Lost behind: it comes back near the player
                    if (npc.Distance(player.Center) > 2600f)
                    {
                        npc.active = false;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
                        continue;
                    }
                    alive[npc.type] = alive.GetValueOrDefault(npc.type) + 1;
                }
            if (alive.Values.Sum() >= MaxAlive)
                return;
            var pool = remaining.Where(r => r.Value > alive.GetValueOrDefault(r.Key)).Select(r => r.Key).ToList();
            if (pool.Count == 0)
                return;
            int type = Main.rand.Next(pool);
            bool ground = ((Hydrabot)NPCLoader.GetNPC(type)).OnGround;
            int side = Main.rand.NextBool() ? -1 : 1;
            Vector2 where = player.Center + new Vector2(side * Main.rand.NextFloat(850f, 1100f), Main.rand.NextFloat(-520f, -180f));
            if (ground)
            {
                if (FindGround(player, side) is not Vector2 spot)
                    return; // another try in 40 updates
                where = spot;
            }
            int id = NPC.NewNPC(new EntitySource_WorldEvent(), (int)where.X, (int)where.Y, type, Target: player.whoAmI);
            if (id < Main.maxNPCs && Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: id);
        }

        /// <summary>Feet of a free place to stand, 45 to 65 tiles away from the player.</summary>
        private static Vector2? FindGround(Player player, int side)
        {
            for (int attempt = 0; attempt < 12; attempt++)
            {
                int x = (int)(player.Center.X / 16f) + (attempt % 2 == 0 ? side : -side) * Main.rand.Next(45, 66);
                int middle = (int)(player.Center.Y / 16f);
                for (int y = middle - 25; y < middle + 45; y++)
                    if (WorldGen.InWorld(x, y, 10) && WorldGen.SolidTile(x, y) && !Collision.SolidTiles(x - 1, x + 1, y - 4, y - 1))
                        return new Vector2(x * 16 + 8, y * 16);
            }
            return null;
        }

        private static void Announce(string key, params object[] args)
        {
            Color color = new(60, 190, 255);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(Key + key, args), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Key + key, args), color);
        }

        private static void Sync()
        {
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void ClearWorld()
        {
            Active = Wave7Done = Completed = false;
            Wave = 1;
            total = left = spawnTimer = 0;
            wasDay = false;
            remaining.Clear();
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Wave7Done)
                tag["hydrabotsWave7"] = true;
            if (Completed)
                tag["hydrabotsDone"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Wave7Done = tag.GetBool("hydrabotsWave7");
            Completed = tag.GetBool("hydrabotsDone");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(new BitsByte(Active, Wave7Done, Completed));
            writer.Write((byte)Wave);
            writer.Write((byte)total);
            writer.Write((byte)left);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            (Active, Wave7Done, Completed) = (flags[0], flags[1], flags[2]);
            Wave = reader.ReadByte();
            total = reader.ReadByte();
            left = reader.ReadByte();
        }

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
        {
            int[] expected = { 10, 12, 12, 8, 16, 18, 14, 14, 22, 26, 30 };
            for (int wave = 1; wave <= 11; wave++)
                test.Expect(WaveEnemies(wave).Sum(e => e.count) == expected[wave - 1] && WaveEnemies(wave).All(e => NPCLoader.GetNPC(e.type) is Hydrabot),
                    $"Hydrabots Invasion, wave {wave}: {expected[wave - 1]} enemies");
            // The whole invasion, kill after kill
            Active = true;
            BeginWave(1);
            int kills = 0;
            bool seventh = false;
            while (Active && kills < 500)
            {
                Killed(remaining.First(r => r.Value > 0).Key);
                kills++;
                seventh |= Wave7Done && !Completed && kills == expected.Take(7).Sum();
            }
            test.Expect(kills == expected.Sum() && Completed && seventh, $"Hydrabots Invasion: over after {expected.Sum()} kills, essences after wave 7 ({kills})");
            ModContent.GetInstance<HydrabotsInvasion>().ClearWorld();
            test.Expect(!Active && !Completed && !Wave7Done, "Hydrabots Invasion: nothing left for the next world");
        });
    }

    /// <summary>Nothing else spawns during the invasion.</summary>
    public class HydrabotsSpawns : GlobalNPC
    {
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (HydrabotsInvasion.Active && player.position.Y < Main.worldSurface * 16.0)
                maxSpawns = 0;
        }
    }

    public class HydrabotsScene : ModSceneEffect
    {
        public override int Music => MusicID.MartianMadness;
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override bool IsSceneEffectActive(Player player) => HydrabotsInvasion.Active && player.position.Y < Main.worldSurface * 16.0;
    }

    [Autoload(Side = ModSide.Client)]
    public class HydrabotsProgress : InvasionProgressUI
    {
        public override bool IsActive => HydrabotsInvasion.Active;
        public override float CompletionRatio => HydrabotsInvasion.Progress;
        public override string InvasionName => Language.GetTextValue("Mods.CalamityFandom.HydrabotsInvasion.Bar", HydrabotsInvasion.Wave);
        public override Color InvasionBarColor => new(60, 190, 255);
        // [choix] The page's icon was never uploaded: the head of the invasion's main enemy
        public override Texture2D IconTexture => ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/Hydrabots/MicronUFO", AssetRequestMode.ImmediateLoad).Value;
    }
}
