using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Content.NPCs.StarbornMoth;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Common.Events
{
    /// <summary>
    /// Wiki: Martian Madness.txt — after The Starborn Moth, the Martian Madness has 12 waves (points required from the page:
    /// 0, 125, 250, 375, 500, 518, 625, 750, 775, 875, 900, 1150). Wave 5: the Distortion Essence Sphere alone; wave 8: the
    /// Mechawyrm alone; wave 12: Empyreon, coming out of a portal that follows the player 6 s after the wave starts (its death
    /// ends the event). 10 enemies at most; one mini-boss at a time, outside its wave only if there are fewer than
    /// three enemies; during boss waves, the other enemies stop attacking and flee. Martian
    /// Madness enemies from before the Moth strengthened: Martian Saucer 47,250 / 94,500 HP in total and +30 damage, Cinderlamitas 60,000 /
    /// 120,000 HP and 75 damage, the others x1.5 HP and +10 / +20 damage (not the Tesla Turrets).
    /// [choix] Points: Mechawyrm 25, Distortion Essence Sphere 18, Cinderlamitas 10 (page), Martian Saucer 10, the others 1.
    /// Wave enemies without a page (Arean..., Old Shuttle, Shockskater...) are not made: each wave keeps those that
    /// exist. Choices: docs/decisions.md, "Martian Madness d'après la Moth".
    /// </summary>
    public class MartianWaves : ModSystem
    {
        public static readonly int[] Thresholds = { 0, 125, 250, 375, 500, 518, 625, 750, 775, 875, 900, 1150 };

        public static int Points;
        public static int Wave = 1;
        private static int bossWaveTimer;
        private static bool bossSpawned;

        /// <summary>The strengthened Martian Madness is in progress.</summary>
        public static bool Active => StarbornMothSystem.Downed && Main.invasionType == InvasionID.MartianMadness;
        public static bool BossWave => Active && (Wave == 5 || Wave == 8 || Wave == 12);

        private static int Find(string name) => ModContent.TryFind("CalamityFandom", name, out ModNPC n) ? n.Type : 0;
        public static int DES => Find("DistortionEssenceSphere");
        public static int Mechawyrm => Find("MechawyrmHead");
        public static int Cinderlamitas => Find("Cinderlamitas");
        public static int Empyreon => Find("Empyreon");
        public static int ProfanedEnergy => ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.ProfanedEnergyBody>();

        /// <summary>Terraria's Martian Madness enemies (strengthened).</summary>
        public static readonly HashSet<int> Vanilla = new()
        {
            NPCID.BrainScrambler, NPCID.GrayGrunt, NPCID.RayGunner, NPCID.MartianOfficer, NPCID.MartianEngineer, NPCID.MartianTurret,
            NPCID.GigaZapper, NPCID.MartianDrone, NPCID.MartianWalker, NPCID.Scutlix, NPCID.ScutlixRider, NPCID.MartianSaucer,
            NPCID.MartianSaucerCore, NPCID.MartianSaucerTurret, NPCID.MartianSaucerCannon, NPCID.ForceBubble,
        };

        /// <summary>Enemies of each wave (1 to 12) that exist in the game.</summary>
        public static int[] WaveEnemies(int wave) => wave switch
        {
            1 => new int[] { NPCID.BrainScrambler, NPCID.GrayGrunt, NPCID.RayGunner, NPCID.MartianOfficer, NPCID.MartianEngineer, NPCID.GigaZapper, NPCID.MartianDrone, NPCID.MartianWalker, NPCID.ScutlixRider },
            2 => new int[] { NPCID.RayGunner, NPCID.MartianOfficer, NPCID.MartianEngineer, NPCID.GigaZapper, NPCID.MartianDrone, NPCID.ScutlixRider, NPCID.MartianSaucerCore },
            3 => new int[] { NPCID.MartianEngineer, NPCID.GigaZapper, NPCID.ScutlixRider, NPCID.MartianSaucerCore },
            4 => new int[] { NPCID.MartianEngineer, ProfanedEnergy, NPCID.ScutlixRider, NPCID.MartianSaucerCore },
            5 => new[] { DES },
            6 => new int[] { NPCID.MartianEngineer, NPCID.ScutlixRider, Cinderlamitas, NPCID.MartianSaucerCore },
            7 => new[] { ProfanedEnergy, NPCID.ScutlixRider, NPCID.MartianSaucerCore },
            8 => new[] { Mechawyrm },
            9 => new int[] { NPCID.MartianEngineer, ProfanedEnergy, NPCID.ScutlixRider, Cinderlamitas, NPCID.RayGunner, NPCID.MartianSaucerCore },
            10 => new int[] { NPCID.MartianEngineer, ProfanedEnergy, NPCID.ScutlixRider, DES, NPCID.RayGunner, NPCID.BrainScrambler },
            11 => new int[] { NPCID.MartianEngineer, ProfanedEnergy, NPCID.MartianDrone, NPCID.ScutlixRider, DES, Mechawyrm, Cinderlamitas, NPCID.BrainScrambler, NPCID.RayGunner, NPCID.MartianSaucerCore },
            _ => new[] { Empyreon },
        };

        public static bool IsMiniboss(int type) => type > 0 && (type == DES || type == Mechawyrm || type == Cinderlamitas || type == Empyreon
            || type == NPCID.MartianSaucerCore || type == NPCID.MartianSaucer);

        /// <summary>Enemy that counts for the event (waves and limit of 10).</summary>
        public static bool IsEventEnemy(NPC npc) => npc.active && !npc.friendly && !npc.dontCountMe && npc.realLife < 0
            && (Vanilla.Contains(npc.type) || npc.type == ProfanedEnergy || IsMiniboss(npc.type));

        public static int PointsFor(int type)
        {
            if (type == Mechawyrm)
                return 25;
            if (type == DES)
                return 18;
            if (type == Cinderlamitas || type == NPCID.MartianSaucerCore)
                return 10;
            if (type == NPCID.MartianTurret || type == NPCID.ForceBubble || type == NPCID.MartianSaucerTurret || type == NPCID.MartianSaucerCannon || type == NPCID.Scutlix)
                return 0;
            return Vanilla.Contains(type) || type == ProfanedEnergy ? 1 : 0;
        }

        /// <summary>Enemies of the current wave (the pool is already empty): 10 enemies at most, one mini-boss at a time.
        /// Also used in Caelus (Content/Subworlds/Caelus/CaelusMartians.cs).</summary>
        public static void FillPool(IDictionary<int, float> pool)
        {
            if (BossWave)
                return;
            int count = 0;
            bool miniboss = false;
            foreach (NPC n in Main.ActiveNPCs)
                if (IsEventEnemy(n))
                {
                    count++;
                    miniboss |= IsMiniboss(n.type);
                }
            // "Martian Madness enemies cannot spawn while the Boss is alive" (sphere, worm)
            if (count >= 10 || NPC.AnyNPCs(DES) || NPC.AnyNPCs(Mechawyrm))
                return;
            foreach (int type in WaveEnemies(Wave))
            {
                if (type <= 0)
                    continue;
                if (IsMiniboss(type))
                {
                    // One at a time; outside its wave (waves 10 and 11 for the sphere and the worm), fewer than three enemies
                    bool ownWave = (type == DES && Wave == 5) || (type == Mechawyrm && Wave == 8);
                    if (miniboss || (!ownWave && (type == DES || type == Mechawyrm) && count >= 3))
                        continue;
                    pool[type] = 0.04f;
                }
                else
                    pool[type] = 1f;
            }
        }

        public override void ClearWorld() => Reset();

        // [technique] Saved with the world: going to a dimension reloads the main world
        public override void SaveWorldData(Terraria.ModLoader.IO.TagCompound tag)
        {
            if (Points != 0 || Wave != 1)
            {
                tag["martianPoints"] = Points;
                tag["martianWave"] = Wave;
            }
        }

        public override void LoadWorldData(Terraria.ModLoader.IO.TagCompound tag)
        {
            Points = tag.GetInt("martianPoints");
            Wave = Math.Clamp(tag.ContainsKey("martianWave") ? tag.GetInt("martianWave") : 1, 1, 12);
        }

        private static void Reset()
        {
            Points = 0;
            Wave = 1;
            bossWaveTimer = 0;
            bossSpawned = false;
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write((short)Points);
            writer.Write((byte)Wave);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Points = reader.ReadInt16();
            Wave = reader.ReadByte();
        }

        public static void AddPoints(int type)
        {
            if (!Active || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int gain = PointsFor(type);
            if (gain <= 0 || Wave >= 12)
                return;
            Points += gain;
            int newWave = Wave;
            while (newWave < 12 && Points >= Thresholds[newWave])
                newWave++;
            if (newWave != Wave)
            {
                Wave = newWave;
                bossWaveTimer = 0;
                bossSpawned = false;
                Announce(Wave);
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        private static void Announce(int wave)
        {
            Color c = new(175, 75, 255);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.MartianWaves.Wave", wave), c);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.MartianWaves.Wave", wave), c);
        }

        public override void PostUpdateInvasions()
        {
            if (!Active)
            {
                if (Main.invasionType != InvasionID.MartianMadness && (Points != 0 || Wave != 1))
                    Reset();
                return;
            }
            // The event no longer stops on Terraria's kills: only Empyreon's death ends it
            if (Main.netMode != NetmodeID.MultiplayerClient && Main.invasionSize < 10)
                Main.invasionSize = Math.Max(10, Main.invasionSizeStart);
            if (Main.netMode != NetmodeID.MultiplayerClient && BossWave && !bossSpawned)
                SpawnBossWave();
        }

        /// <summary>The mini-boss of wave 5 / 8 arrives right away; Empyreon, 6 s after wave 12 starts.</summary>
        private static void SpawnBossWave()
        {
            Player p = Main.player[Player.FindClosest(new Vector2((float)Main.invasionX * 16f, (float)Main.worldSurface * 16f), 1, 1)];
            if (!p.active || p.dead)
                return;
            if (Wave == 12)
            {
                bossWaveTimer++;
                // Portal that follows the player
                if (bossWaveTimer % 4 == 0)
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 at = p.Center + new Vector2(0f, -360f) + Main.rand.NextVector2CircularEdge(60f, 90f);
                        Dust d = Dust.NewDustPerfect(at, DustID.RainbowMk2, (p.Center + new Vector2(0f, -360f) - at) * 0.04f, 0,
                            Content.Buffs.EmbersOfDuality.Flame, 1.6f);
                        d.noGravity = true;
                    }
                if (bossWaveTimer < 360)
                    return;
            }
            bossSpawned = true;
            int type = Wave == 5 ? DES : Wave == 8 ? Mechawyrm : Empyreon;
            if (type <= 0 || NPC.AnyNPCs(type))
                return;
            Vector2 where = Wave == 12 ? p.Center + new Vector2(0f, -360f) : p.Center + new Vector2(Main.rand.NextBool() ? -900f : 900f, -500f);
            int id = NPC.NewNPC(new EntitySource_WorldEvent(), (int)where.X, (int)where.Y, type);
            if (id < Main.maxNPCs && Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: id);
            SoundEngine.PlaySound(SoundID.Item122, where);
        }

        public override void PostUpdateEverything()
        {
            if (Main.dedServ || !Active)
                return;
            int from = Thresholds[Wave - 1];
            int to = Wave < 12 ? Thresholds[Wave] : from + 1;
            Main.ReportInvasionProgress(Math.Min(Points, to) - from, Math.Max(1, to - from), InvasionID.MartianMadness + 3, Wave);
        }
    }

    /// <summary>Spawns, reinforcements, fleeing during boss waves, kill points.</summary>
    public class MartianWavesNPC : GlobalNPC
    {
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!MartianWaves.Active || !spawnInfo.Invasion)
                return;
            pool.Clear();
            MartianWaves.FillPool(pool);
        }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (!StarbornMothSystem.Downed || Main.invasionType != InvasionID.MartianMadness)
                return;
            if (npc.type == MartianWaves.Cinderlamitas)
            {
                npc.lifeMax = Dv.Dv(60000, 120000, 120000, 120000);
                npc.life = npc.lifeMax;
                npc.damage = Content.NPCs.Mechawyrm.MechawyrmHead.Boost(75, 0.125f);
                return;
            }
            if (!MartianWaves.Vanilla.Contains(npc.type) || npc.type == NPCID.MartianTurret)
                return;
            bool saucer = npc.type is NPCID.MartianSaucer or NPCID.MartianSaucerCore or NPCID.MartianSaucerTurret or NPCID.MartianSaucerCannon;
            float ratio = saucer ? 47250f / SaucerTotal : 1.5f;
            npc.lifeMax = Math.Max(1, (int)(npc.lifeMax * ratio));
            npc.life = npc.lifeMax;
            if (npc.damage > 0)
                npc.damage += saucer ? Content.NPCs.Mechawyrm.MechawyrmHead.Boost(30, 0.25f) : Dv.Dv(10, 20, 20, 20);
        }

        /// <summary>Total life of the Martian Saucer in normal mode (core, two turrets, two cannons).</summary>
        private static float SaucerTotal
        {
            get
            {
                static int Life(int type) => ContentSamples.NpcsByNetId.TryGetValue(type, out NPC n) ? n.lifeMax : 0;
                float total = Life(NPCID.MartianSaucerCore) + 2 * Life(NPCID.MartianSaucerTurret) + 2 * Life(NPCID.MartianSaucerCannon);
                return total > 0f ? total : 47250f;
            }
        }

        public override void PostAI(NPC npc)
        {
            // "During Boss waves, other enemies will stop attacking the player and will flee"
            if (!MartianWaves.BossWave || !MartianWaves.IsEventEnemy(npc) || MartianWaves.IsMiniboss(npc.type) || npc.boss)
                return;
            npc.damage = 0;
            Player p = Main.player[npc.target];
            npc.velocity.X = MathHelper.Lerp(npc.velocity.X, Math.Sign(npc.Center.X - p.Center.X + 0.01f) * 6f, 0.1f);
            if (npc.noGravity)
                npc.velocity.Y = MathHelper.Lerp(npc.velocity.Y, -3f, 0.05f);
            if (Main.netMode != NetmodeID.MultiplayerClient && npc.Distance(p.Center) > 1800f)
            {
                npc.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
            }
        }

        public override void OnKill(NPC npc) => MartianWaves.AddPoints(npc.type);
    }

    /// <summary>"all damage increased": the strengthened enemies' shots too.</summary>
    public class MartianWavesProjectile : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (!projectile.hostile || source is not EntitySource_Parent { Entity: NPC npc }
                || !StarbornMothSystem.Downed || Main.invasionType != InvasionID.MartianMadness || !MartianWaves.Vanilla.Contains(npc.type) || npc.type == NPCID.MartianTurret)
                return;
            bool saucer = npc.type is NPCID.MartianSaucer or NPCID.MartianSaucerCore or NPCID.MartianSaucerTurret or NPCID.MartianSaucerCannon;
            projectile.damage += saucer ? Dv.ProjDamage(30, 37, 45, 52) : Dv.ProjDamage(10, 20, 20, 20);
        }
    }
}
