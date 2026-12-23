using CalamityMod.NPCs.HiveMind;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki: The Hive Mind.txt — contact damage of its second phase, one value for each difficulty. Calamity only lets the boss deal
    /// contact damage in that phase, so the value of the first phase is never used.
    /// </summary>
    public class HiveMindDamage : GlobalNPC
    {
        /// <summary>Normal, Expert, Revengeance, Death.</summary>
        internal static readonly int[] Contact = { 35, 63, 81, 90 };

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
        {
            int normal = ContentSamples.NpcsByNetId[ModContent.NPCType<HiveMind>()].damage;
            test.Expect(normal == Contact[0], $"The Hive Mind: {Contact[0]} contact damage in Normal Mode ({normal})");
        });

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && entity.ModNPC is HiveMind;

        public override void SetDefaults(NPC npc) => npc.damage = Contact[0];

        public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment)
        {
            // Master mode stays 1.5 times harder than Expert, as for the other enemies
            if (Main.expertMode)
                npc.damage = (int)(DifficultyScaling.Pick(Contact) * (Main.masterMode ? 1.5f : 1f));
        }
    }
}
