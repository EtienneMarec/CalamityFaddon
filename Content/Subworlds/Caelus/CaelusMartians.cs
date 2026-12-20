using System;
using CalamityMod;
using System.Collections.Generic;
using CalamityFandom.Common.Events;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Subworlds.Caelus
{
    /// <summary>
    /// "Martian Madness events will occur in Caelus and the main world" (Caelus page, Notes): one event shared by both.
    /// [choix] Its state (Terraria's invasion, and the waves after the Starborn Moth) is copied into Caelus on entry and back
    /// into the main world on leaving: started in one, it goes on in the other; finished in one, it is finished in the other.
    /// In Caelus its enemies replace the wildlife wherever the player is (there is no front moving toward the spawn point),
    /// and the Martian Probe can appear there (after Golem, no invasion in progress), so the event can also start in Caelus.
    /// Same in both modes. Choices: docs/decisions.md, section Caelus.
    /// </summary>
    public static class CaelusMartians
    {
        private const string Key = "CalamityFandom.martians.";

        /// <summary>The Martian Madness is in progress in Caelus.</summary>
        public static bool InCaelus => Caelus.Active && Main.invasionType == InvasionID.MartianMadness && Main.invasionSize > 0;

        /// <summary>The event was in progress in Caelus at some point of this visit (to end it in the world when it was
        /// finished in Caelus, and only then).</summary>
        private static bool seenThisVisit;

        private static bool Running => Main.invasionType == InvasionID.MartianMadness && Main.invasionSize > 0;

        private static T Read<T>(string key, T fallback)
        {
            try
            {
                return SubworldSystem.ReadCopiedWorldData<T>(Key + key);
            }
            catch
            {
                return fallback;
            }
        }

        private static void Write(string prefix)
        {
            bool on = Running;
            SubworldSystem.CopyWorldData(Key + prefix + "on", on);
            SubworldSystem.CopyWorldData(Key + prefix + "size", on ? Main.invasionSize : 0);
            SubworldSystem.CopyWorldData(Key + prefix + "start", on ? Main.invasionSizeStart : 0);
            SubworldSystem.CopyWorldData(Key + prefix + "points", on ? MartianWaves.Points : 0);
            SubworldSystem.CopyWorldData(Key + prefix + "wave", on ? MartianWaves.Wave : 1);
        }

        private static void Adopt(string prefix)
        {
            Main.invasionType = InvasionID.MartianMadness;
            Main.invasionSize = Math.Max(1, Read(prefix + "size", 1));
            Main.invasionSizeStart = Math.Max(Main.invasionSize, Read(prefix + "start", Main.invasionSize));
            // Already arrived: no "The Martians are coming" warnings, no front crossing the world
            Main.invasionDelay = 0;
            Main.invasionX = Main.spawnTileX;
            MartianWaves.Points = Read(prefix + "points", 0);
            MartianWaves.Wave = Math.Clamp(Read(prefix + "wave", 1), 1, 12);
        }

        private static void End()
        {
            Main.invasionType = 0;
            Main.invasionSize = 0;
            Main.invasionDelay = 0;
            MartianWaves.Points = 0;
            MartianWaves.Wave = 1;
        }

        /// <summary>Main world, before entering Caelus.</summary>
        public static void CopyIn() => Write("");

        /// <summary>Caelus, after entering: same state as the world (an event left over in Caelus's file is dropped).</summary>
        public static void ReadIn()
        {
            if (Read("on", false))
                Adopt("");
            else if (Main.invasionType == InvasionID.MartianMadness)
                End();
            seenThisVisit = Running;
        }

        /// <summary>Caelus, before leaving.</summary>
        public static void CopyBack()
        {
            Write("back.");
            SubworldSystem.CopyWorldData(Key + "back.seen", seenThisVisit || Running);
        }

        /// <summary>Main world, after coming back from Caelus.</summary>
        public static void ReadBack()
        {
            if (Read("back.on", false))
                Adopt("back.");
            else if (Read("back.seen", false) && Main.invasionType == InvasionID.MartianMadness)
                End();
        }

        /// <summary>Called every tick in Caelus (server or single player).</summary>
        public static void Update()
        {
            if (!Running)
                return;
            seenThisVisit = true;
            Main.invasionDelay = 0;
            Main.invasionX = Main.spawnTileX;
        }

        /// <summary>Terraria's Martian Madness enemies, before the Starborn Moth. [choix] Weights; the Martian Saucer once
        /// half of the event is done, one at a time (as in Terraria).</summary>
        private static readonly (int type, float weight)[] Vanilla =
        {
            (NPCID.GrayGrunt, 1f), (NPCID.RayGunner, 1f), (NPCID.BrainScrambler, 1f), (NPCID.MartianOfficer, 0.6f),
            (NPCID.MartianEngineer, 0.6f), (NPCID.GigaZapper, 0.6f), (NPCID.MartianDrone, 0.5f), (NPCID.ScutlixRider, 0.4f),
            (NPCID.MartianWalker, 0.3f),
        };

        /// <summary>Spawn pool of Caelus while the event is in progress (already emptied by CaelusGlobalNPC).</summary>
        public static void FillPool(IDictionary<int, float> pool)
        {
            if (MartianWaves.Active)
            {
                MartianWaves.FillPool(pool);
                return;
            }
            foreach (var (type, weight) in Vanilla)
                pool[type] = weight;
            if (Main.invasionSize < Main.invasionSizeStart / 2 && !NPC.AnyNPCs(NPCID.MartianSaucerCore))
                pool[NPCID.MartianSaucerCore] = 0.05f;
        }
    }

    /// <summary>Keeps the Caelus side of the event in place every tick.</summary>
    public class CaelusMartiansSystem : ModSystem
    {
        public override void Load()
        {
            Common.Debug.SelfTest.ExtraChecks.Add(t =>
            {
                var pool = new Dictionary<int, float>();
                if (!MartianWaves.Active)
                {
                    CaelusMartians.FillPool(pool);
                    t.Expect(pool.ContainsKey(NPCID.GrayGrunt) && pool.ContainsKey(NPCID.MartianWalker) && !pool.ContainsKey(NPCID.Harpy),
                        "Caelus : ennemis de la Martian Madness à la place de la faune pendant l'événement");
                }
                t.Expect(!CaelusMartians.InCaelus, "Caelus : pas de Martian Madness de Caelus hors de Caelus");
                // Breath loss rate table (CaelusRules.BreathBonus)
                var dummy = new Player();
                int none = CaelusPlayer.BreathBonus(dummy);
                dummy.Calamity().auricSet = dummy.Calamity().tarraSet = dummy.Calamity().godSlayer = true;
                dummy.arcticDivingGear = dummy.accDivingHelm = true;
                int auric = CaelusPlayer.BreathBonus(dummy);
                t.Expect(none == 0 && auric == (CalamityMod.World.CalamityWorld.death ? 85 : 95),
                    $"Caelus : souffle, 0 sans équipement ({none}), Auric Tesla + Arctic Diving Gear = 75 + 20 ({auric})");
                t.Expect(SubworldProgress.HasFlag("downedMartians") && SubworldProgress.HasFlag("mod." + typeof(NPCs.StarbornMoth.StarbornMothSystem).FullName),
                    "Dimensions : Martian Madness et Starborn Moth recopiés dans les dimensions");
                // Waves saved with the world (going to a dimension reloads it)
                int points = MartianWaves.Points, wave = MartianWaves.Wave;
                var system = ModContent.GetInstance<MartianWaves>();
                var tag = new Terraria.ModLoader.IO.TagCompound();
                MartianWaves.Points = 137;
                MartianWaves.Wave = 3;
                system.SaveWorldData(tag);
                MartianWaves.Points = 0;
                MartianWaves.Wave = 1;
                system.LoadWorldData(tag);
                t.Expect(MartianWaves.Points == 137 && MartianWaves.Wave == 3, "Martian Madness : vagues gardées avec le monde");
                MartianWaves.Points = points;
                MartianWaves.Wave = wave;
            });
        }

        public override void PreUpdateInvasions()
        {
            if (Caelus.Active && Main.netMode != NetmodeID.MultiplayerClient)
                CaelusMartians.Update();
        }
    }
}
