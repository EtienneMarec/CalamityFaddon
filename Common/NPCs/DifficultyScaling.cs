using System;
using CalamityFandom.Content.NPCs;
using CalamityMod.World;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Terraria never scales an NPC whose contact damage is 0 (or with 5 HP or less): ApplyDifficultyAndPlayerScaling is not even
    /// called, and a boss that only hurts with its attacks would keep its Normal mode life in Expert, Revengeance and Death.
    /// Every NPC of this mod with its own scaling is therefore put in NeedsExpertScaling.
    /// </summary>
    public class DifficultyScaling : ModSystem
    {
        public override void PostSetupContent()
        {
            Type[] parameters = { typeof(int), typeof(float), typeof(float) };
            foreach (ModNPC npc in Mod.GetContent<ModNPC>())
                if (npc is WikiEnemy enemy ? enemy.HasOwnScaling
                    : npc.GetType().GetMethod(nameof(ModNPC.ApplyDifficultyAndPlayerScaling), parameters)?.DeclaringType != typeof(ModNPC))
                    NPCID.Sets.NeedsExpertScaling[npc.Type] = true;
        }

        /// <summary>Value of the current difficulty in a list of four: Normal, Expert, Revengeance, Death (wiki {{dv}} template).</summary>
        public static int Pick(int[] values) =>
            values[CalamityWorld.death ? 3 : CalamityWorld.revenge ? 2 : Main.expertMode ? 1 : 0];
    }
}
