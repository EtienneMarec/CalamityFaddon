using System;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.WikiData;
using CalamityMod.NPCs.Bumblebirb;
using CalamityMod.NPCs.DevourerofGods;
using CalamityMod.NPCs.OldDuke;
using CalamityMod.NPCs.Polterghast;
using CalamityMod.NPCs.StormWeaver;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Full Fandom: contact damage of the infoboxes of Calamity's bosses and of their servants, one value for each difficulty
    /// (WikiData/stats.json, "fullDamage"). Calamity's AIs start from defDamage, which Terraria sets from the value given here.
    /// </summary>
    public class WikiContactDamage : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
            lateInstantiation && entity.ModNPC is { Mod.Name: "CalamityMod" } && WikiStats.DamageByDifficulty.ContainsKey(entity.ModNPC.Name);

        /// <summary>Terraria never scales an NPC without contact damage in Normal Mode (Plague Mine): see DifficultyScaling.</summary>
        public override void SetStaticDefaults()
        {
            foreach (string name in WikiStats.DamageByDifficulty.Keys)
                if (ModContent.TryFind("CalamityMod", name, out ModNPC npc))
                    NPCID.Sets.NeedsExpertScaling[npc.Type] = true;
        }

        public override void SetDefaults(NPC npc) => npc.damage = WikiStats.DamageByDifficulty[npc.ModNPC.Name][0];

        public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment)
        {
            if (Main.expertMode)
                npc.damage = Current(WikiStats.DamageByDifficulty[npc.ModNPC.Name]);
        }

        /// <summary>Value of the current difficulty. Master stays 1.5 times harder than Expert, as for the other enemies.</summary>
        internal static int Current(int[] values) =>
            (int)(DifficultyScaling.Pick(values) * (Main.expertMode && Main.masterMode ? 1.5f : 1f));

        /// <summary>The two worms whose page gives another contact damage once their last phase has started.</summary>
        public override bool PreAI(NPC npc)
        {
            if (!WikiStats.DamagePhase2.TryGetValue(npc.ModNPC.Name, out int[] second) || !InSecondPhase(npc))
                return true;
            int damage = Current(second);
            if (npc.defDamage != damage)
            {
                npc.defDamage = damage;
                // A segment that deals no damage at the moment gets its new value back from its own AI
                if (npc.damage > 0)
                    npc.damage = damage;
            }
            return true;
        }

        private static bool InSecondPhase(NPC npc)
        {
            NPC head = npc.realLife >= 0 && npc.realLife < Main.maxNPCs ? Main.npc[npc.realLife] : npc;
            return head.ModNPC switch
            {
                DevourerofGodsHead devourer => devourer.Phase2Started,
                // The Storm Weaver can only be chased by homing projectiles once it has shed its armor
                StormWeaverHead => head.chaseable,
                _ => false,
            };
        }
    }

    /// <summary>Full Fandom: contact damage of the later phases and of the charges, as multipliers of the value of the first phase.</summary>
    public class WikiPhaseDamage : ModSystem
    {
        private float[] _calamity;

        public override void PostSetupContent()
        {
            if (!FandomMode.IsFull)
                return;
            _calamity = new[] { OldDuke.Phase2ContactDamageMult, OldDuke.Phase3ContactDamageMult, Polterghast.Phase2ContactDamageMult,
                Polterghast.Phase3ContactDamageMult, Dragonfolly.DashDamageMult };
            Set(new[] { 1.2f, 1.3f, 1.2f, 1.4f, 1.17f });
        }

        public override void Unload()
        {
            if (_calamity != null)
                Set(_calamity);
            _calamity = null;
        }

        private static void Set(float[] values)
        {
            OldDuke.Phase2ContactDamageMult = values[0];
            OldDuke.Phase3ContactDamageMult = values[1];
            Polterghast.Phase2ContactDamageMult = values[2];
            Polterghast.Phase3ContactDamageMult = values[3];
            Dragonfolly.DashDamageMult = values[4];
        }

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
        {
            foreach (var (name, values) in WikiStats.DamageByDifficulty)
            {
                int damage = ModContent.TryFind("CalamityMod", name, out ModNPC npc) ? ContentSamples.NpcsByNetId[npc.Type].damage : -1;
                test.Expect(damage == values[0], $"{name}: {values[0]} contact damage in Normal Mode ({damage})");
            }
            foreach (var (name, values) in WikiStats.LifeByDifficulty)
            {
                int life = ModContent.TryFind("CalamityMod", name, out ModNPC npc) ? ContentSamples.NpcsByNetId[npc.Type].lifeMax : -1;
                test.Expect(life == values[0], $"{name}: {values[0]} life in Normal Mode ({life})");
            }
            bool full = FandomMode.IsFull;
            test.Expect(Math.Abs(Polterghast.Phase3ContactDamageMult - (full ? 1.4f : 1.5f)) < 0.001f,
                $"Polterghast: contact damage of its last phase x{(full ? 1.4f : 1.5f)} ({Polterghast.Phase3ContactDamageMult})");
        });
    }
}
