using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Taming;
using CalamityFandom.Content.Subworlds.Exosphere;
using Microsoft.Xna.Framework;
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
    /// Wiki: Mechanical Horde.txt — event of The Exosphere started by the Draedon's Remote used during the day (Remote's page:
    /// "When used in day ... it will summon the Mechanical Horde"). 9 waves of strengthened mechanical enemies, each (except
    /// the 1st) with a challenge boss to defeat; final wave: Mechdusa. No loot other than coins; all players
    /// dead: cancelled; a wave boss that left comes back. Finished: the Remote no longer works in The Exosphere, and La Ruga appears there
    /// (on the Scoria vein, ExosphereSystem). Draedon's lines from the page (waves 1, 3, 5, 7, 8, final, end).
    /// [choix] 10 + 5 × wave enemies to kill per wave (and the boss); enemies x3 HP, x2 damage (shots included); 12 at most at
    /// once, placed off screen; the dimension switches to night during the event (mechanical bosses leave by day);
    /// wave bosses keep their loot. TODO: Encrypted Schematic (Exosphere) given by Draedon at the end (and the
    /// Auric Quantum Cooling Cell it unlocks), Draedon present at the end.
    /// </summary>
    public class MechanicalHorde : ModSystem
    {
        public const int FinalWave = 10, MaxEnemies = 12, SpawnEvery = 30, QuoteGap = 150;
        public const float EnemyLife = 3f, EnemyDamage = 2f, ChallengeLife = 1.5f;
        public static readonly Color DraedonColor = new(155, 255, 255);

        public static bool Active;
        public static int Wave;
        public static int Kills;
        /// <summary>Event finished once (main world, copied into the dimension): no more Remote in The Exosphere, La Ruga.</summary>
        public static bool Done;

        private static bool bossSpawned, bossDefeated, bossHit;
        private static int bossTimer, spawnTimer, quoteTimer;
        private static readonly Queue<string> quotes = new();

        public static int KillsFor(int wave) => wave >= FinalWave ? 0 : 10 + 5 * wave;

        private static int Calamity(string name) => ModContent.TryFind("CalamityMod", name, out ModNPC n) ? n.Type : 0;
        private static int Ours(string name) => ModContent.TryFind("CalamityFandom", name, out ModNPC n) ? n.Type : 0;

        /// <summary>Enemies of each wave (the page's table).</summary>
        public static int[] WaveEnemies(int wave)
        {
            int gyrator = Calamity("WulfrumGyrator"), hover = Calamity("WulfrumHovercraft"), rover = Calamity("WulfrumRover"),
                drone = Calamity("WulfrumDrone"), pylon = Calamity("WulfrumAmplifier"), shuttle = Calamity("ShockstormShuttle"),
                melter = Calamity("Melter"), slime = Calamity("PestilentSlime"), charger = Calamity("PlagueCharger"),
                shell = Calamity("Plagueshell"), viruling = Calamity("Viruling"), digger = Ours("ArmoredDiggerHead"),
                plaguebringer = Calamity("PlaguebringerMiniboss");
            int[] list = wave switch
            {
                1 => new[] { gyrator, hover, rover },
                2 => new[] { gyrator, hover, rover, drone },
                3 => new[] { gyrator, hover, rover, drone, pylon },
                4 => new[] { hover, drone, pylon, NPCID.Probe, shuttle },
                5 => new[] { NPCID.Probe, shuttle, melter, slime, charger, shell, viruling },
                6 => new[] { melter, slime, charger, shell, viruling, digger },
                7 => new[] { melter, slime, charger, shell, viruling, digger, plaguebringer },
                8 => new[] { melter, shell, viruling, digger, plaguebringer, NPCID.SantaNK1 },
                9 => new[] { digger, plaguebringer, NPCID.SantaNK1, NPCID.MartianSaucerCore },
                _ => Array.Empty<int>(),
            };
            return list.Where(t => t > 0).ToArray();
        }

        /// <summary>NPCs that make up the wave's challenge boss (empty: no boss).</summary>
        public static int[] WaveBoss(int wave) => (wave switch
        {
            1 => Array.Empty<int>(),
            2 => new[] { Ours("JohnWulfrum"), Ours("JaneWulfrum") },
            3 => new[] { Ours("WulfrumExcavatorHead") },
            4 => new int[] { NPCID.Retinazer, NPCID.Spazmatism },
            5 => new int[] { NPCID.TheDestroyer },
            6 => new int[] { NPCID.SkeletronPrime },
            7 => new[] { Ours("TheDerellect") },
            8 => new[] { Calamity("AstrumAureus") },
            9 => new[] { Calamity("PlaguebringerGoliath") },
            FinalWave => new int[] { NPCID.TheDestroyer, NPCID.Retinazer, NPCID.Spazmatism, NPCID.SkeletronPrime },
            _ => Array.Empty<int>(),
        }).Where(t => t > 0).ToArray();

        /// <summary>"1.5x health": Wulfrum Excavator (wave 3) and Skeletron Prime (wave 6).</summary>
        public static bool ChallengeBoost(int type) =>
            (Wave == 3 && type == Ours("WulfrumExcavatorHead")) || (Wave == 6 && type == NPCID.SkeletronPrime);

        public static bool CanStart(Player player) => TheExosphere.Active && Main.dayTime && !Active && !Done
            && !Main.npc.Any(n => n.active && n.boss);

        /// <summary>Started by the Draedon's Remote (server or single player).</summary>
        public static bool Start(Player player)
        {
            if (!TheExosphere.Active || Active || Done)
                return false;
            Active = true;
            Wave = 1;
            Kills = 0;
            NewWave();
            Main.dayTime = false;
            Main.time = 0;
            Sync();
            return true;
        }

        private static void NewWave()
        {
            bossSpawned = bossDefeated = bossHit = false;
            bossTimer = 0;
            Kills = 0;
            string[] lines = Wave switch
            {
                1 => new[] { "Start1", "Start2" },
                3 => new[] { "Wave3_1", "Wave3_2" },
                5 => new[] { "Wave5_1", "Wave5_2" },
                7 => new[] { "Wave7_1", "Wave7_2", "Wave7_3", "Wave7_4" },
                8 => new[] { "Wave8_1", "Wave8_2", "Wave8_3" },
                FinalWave => new[] { "Final1", "Final2", "Final3", "Final4" },
                _ => Array.Empty<string>(),
            };
            foreach (string l in lines)
                quotes.Enqueue(l);
            Say(Wave == FinalWave ? "Mods.CalamityFandom.MechanicalHorde.Final" : "Mods.CalamityFandom.MechanicalHorde.Wave",
                new Color(175, 75, 255), Wave);
        }

        private static void Say(string key, Color color, params object[] args)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key, args), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key, args), color);
        }

        private static void Sync()
        {
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        private static void Reset()
        {
            Active = false;
            Wave = Kills = 0;
            bossSpawned = bossDefeated = bossHit = false;
            bossTimer = spawnTimer = quoteTimer = 0;
            quotes.Clear();
        }

        public override void ClearWorld()
        {
            Reset();
            Done = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Done)
                tag["mechanicalHorde"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Done = tag.ContainsKey("mechanicalHorde");

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte(Active, Done);
            writer.Write(flags);
            writer.Write((byte)Wave);
            writer.Write((short)Kills);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            Active = flags[0];
            Done = flags[1];
            Wave = reader.ReadByte();
            Kills = reader.ReadInt16();
        }

        /// <summary>An event enemy died (server or single player).</summary>
        public static void CountKill()
        {
            if (!Active || Wave >= FinalWave)
                return;
            Kills++;
            Sync();
        }

        /// <summary>An NPC of the wave boss died (or leaves tamed).</summary>
        public static void BossHit(int type)
        {
            if (Active && WaveBoss(Wave).Contains(type))
                bossHit = true;
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !Active)
                return;
            if (!TheExosphere.Active)
            {
                Reset();
                return;
            }
            // "If all players die during the event, it is automatically canceled"
            if (!Main.player.Any(p => p.active && !p.dead))
            {
                Say("Mods.CalamityFandom.MechanicalHorde.Failed", new Color(255, 120, 80));
                Reset();
                Sync();
                return;
            }
            // Night during the event (mechanical bosses leave by day)
            if (Main.dayTime)
            {
                Main.dayTime = false;
                Main.time = 0;
                Sync();
            }
            if (quotes.Count > 0 && ++quoteTimer >= QuoteGap)
            {
                quoteTimer = 0;
                Say("Mods.CalamityFandom.MechanicalHorde.Quote." + quotes.Dequeue(), DraedonColor);
            }
            UpdateBoss();
            SpawnEnemies();
            if (Kills >= KillsFor(Wave) && (WaveBoss(Wave).Length == 0 || bossDefeated) && quotes.Count == 0)
            {
                if (Wave >= FinalWave)
                {
                    Finish();
                    return;
                }
                Wave++;
                NewWave();
                Sync();
            }
        }

        /// <summary>Wave boss: called after the lines; if it left without being defeated, it comes back.</summary>
        private static void UpdateBoss()
        {
            int[] boss = WaveBoss(Wave);
            if (boss.Length == 0 || bossDefeated)
                return;
            bool alive = Main.npc.Any(n => n.active && boss.Contains(n.type) && !TamingLeave.IsLeaving(n));
            if (Main.npc.Any(n => n.active && boss.Contains(n.type) && TamingLeave.IsLeaving(n)))
                bossHit = true;
            if (bossSpawned)
            {
                if (alive)
                    return;
                if (bossHit)
                {
                    bossDefeated = true;
                    return;
                }
                // "If a wave boss despawns before the wave is completed, it will automatically spawn back in"
                bossSpawned = false;
                bossTimer = 0;
            }
            if (quotes.Count > 0 || ++bossTimer < 180)
                return;
            Player p = Main.player[Player.FindClosest(new Vector2(TheExosphere.W * 8f, TheExosphere.H * 8f), 1, 1)];
            if (!p.active || p.dead)
                return;
            bossSpawned = true;
            bossHit = false;
            if (Wave == FinalWave)
                NPC.SpawnMechQueen(p.whoAmI);
            else
                NPC.SpawnOnPlayer(p.whoAmI, boss[0]);
        }

        private static void SpawnEnemies()
        {
            int[] pool = WaveEnemies(Wave);
            if (pool.Length == 0 || quotes.Count > 0 || Kills >= KillsFor(Wave) || ++spawnTimer < SpawnEvery)
                return;
            spawnTimer = 0;
            if (Main.npc.Count(n => n.active && n.GetGlobalNPC<MechanicalHordeNPC>().Horde && n.realLife < 0) >= MaxEnemies)
                return;
            var players = Main.player.Where(pl => pl.active && !pl.dead).ToList();
            if (players.Count == 0)
                return;
            Player p = players[Main.rand.Next(players.Count)];
            int type = pool[Main.rand.Next(pool.Length)];
            float x = p.Center.X + (Main.rand.NextBool() ? -1 : 1) * Main.rand.NextFloat(700f, 1100f);
            float y = p.Center.Y - Main.rand.NextFloat(200f, 480f);
            x = MathHelper.Clamp(x, 400f, Main.maxTilesX * 16f - 400f);
            y = MathHelper.Clamp(y, 400f, Main.maxTilesY * 16f - 400f);
            int id = NPC.NewNPC(new EntitySource_WorldEvent(), (int)x, (int)y, type);
            if (id >= Main.maxNPCs)
                return;
            MechanicalHordeNPC.Empower(Main.npc[id]);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: id);
        }

        private static void Finish()
        {
            foreach (string l in new[] { "End1", "End2", "End3", "End4" })
                Say("Mods.CalamityFandom.MechanicalHorde.Quote." + l, DraedonColor);
            SoundEngine.PlaySound(SoundID.Item122);
            Reset();
            Done = true;
            Sync();
        }

        public override void PostUpdateEverything()
        {
            if (Main.dedServ || !Active || !TheExosphere.Active)
                return;
            int need = KillsFor(Wave);
            int max = Math.Max(1, need) + (WaveBoss(Wave).Length > 0 ? 1 : 0);
            int done = Math.Min(Kills, need) + (WaveBoss(Wave).Length > 0 && bossDefeated ? 1 : 0);
            Main.ReportInvasionProgress(done, max, InvasionID.MartianMadness + 3, Wave);
        }
    }

    /// <summary>Event enemies: strengthened, coins only, counted.</summary>
    public class MechanicalHordeNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool Horde;
        private bool applied;

        /// <summary>Strengthens an enemy placed by the event (server or single player; clients redo it when receiving the NPC).</summary>
        public static void Empower(NPC npc)
        {
            var g = npc.GetGlobalNPC<MechanicalHordeNPC>();
            g.Horde = true;
            g.Apply(npc);
        }

        private void Apply(NPC npc)
        {
            if (applied)
                return;
            applied = true;
            npc.lifeMax = Math.Max(1, (int)(npc.lifeMax * MechanicalHorde.EnemyLife));
            npc.life = npc.lifeMax;
            npc.damage = (int)(npc.damage * MechanicalHorde.EnemyDamage);
            npc.netUpdate = true;
        }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (!MechanicalHorde.Active)
                return;
            // Segments of an event worm (Armored Digger): strengthened like the head
            if (source is EntitySource_Parent { Entity: NPC parent } && parent.TryGetGlobalNPC(out MechanicalHordeNPC p) && p.Horde)
                Empower(npc);
            // "1.5x health" of the challenge bosses
            if (MechanicalHorde.ChallengeBoost(npc.type))
            {
                npc.lifeMax = (int)(npc.lifeMax * MechanicalHorde.ChallengeLife);
                npc.life = npc.lifeMax;
            }
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(Horde);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Horde = bitReader.ReadBit();
            if (Horde)
                Apply(npc);
        }

        /// <summary>"No enemies spawned during the Mechanical Horde drop loot other than coins".</summary>
        public override bool PreKill(NPC npc)
        {
            if (!Horde)
                return true;
            if (npc.realLife < 0 || npc.realLife == npc.whoAmI)
            {
                MechanicalHorde.CountKill();
                DropCoins(npc);
            }
            return false;
        }

        public override void OnKill(NPC npc) => MechanicalHorde.BossHit(npc.type);

        private static void DropCoins(NPC npc)
        {
            int value = (int)npc.value;
            foreach (var (id, unit) in new[] { (ItemID.PlatinumCoin, 1000000), (ItemID.GoldCoin, 10000), (ItemID.SilverCoin, 100), (ItemID.CopperCoin, 1) })
            {
                int n = value / unit;
                value %= unit;
                if (n > 0)
                    Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, id, n);
            }
        }

        // During the event, only its own enemies come
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (MechanicalHorde.Active && TheExosphere.Active)
                pool.Clear();
        }
    }

    /// <summary>"All enemies in the event have massively increased ... damage": their shots too.</summary>
    public class MechanicalHordeProjectile : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.hostile && source is EntitySource_Parent { Entity: NPC npc }
                && npc.TryGetGlobalNPC(out MechanicalHordeNPC g) && g.Horde)
                projectile.damage = (int)(projectile.damage * MechanicalHorde.EnemyDamage);
        }
    }
}
