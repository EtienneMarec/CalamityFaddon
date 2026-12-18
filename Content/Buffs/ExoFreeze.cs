using CalamityMod.Events;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki: Exo Freeze.txt — debuff removed from Calamity (only its text remains): "makes the target completely unable
    /// to move for its duration", no effect during the Boss Rush. [choix] Bosses are immune (the page says
    /// "some bosses" without naming them); the target keeps its AI, only its velocity is cancelled.
    /// </summary>
    public class ExoFreeze : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex) => npc.GetGlobalNPC<ExoFreezeNPC>().Frozen = true;
    }

    public class ExoFreezeNPC : GlobalNPC
    {
        public bool Frozen;

        public override bool InstancePerEntity => true;

        public override void ResetEffects(NPC npc) => Frozen = false;

        // After the AI, before the velocity moves the NPC
        public override void PostAI(NPC npc)
        {
            if (Frozen && !npc.boss && !BossRushEvent.BossRushActive)
                npc.velocity = Vector2.Zero;
        }
    }
}
