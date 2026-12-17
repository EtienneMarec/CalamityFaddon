using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// [validé 31/10] A tamed boss leaving: its loot drops at once, then it plays its own leaving
    /// animation (the Eye of Cthulhu flies away, worms burrow...) instead of vanishing all at once. For that, during
    /// its update, it believes all players are dead (its own AI, or the one Calamity gives it, makes it leave).
    /// It no longer hurts anyone and no longer takes damage. [choix] After 6 s, it fades out in 1.5 s if it is
    /// still there. Its HP are set to 0 when it disappears: Boss Checklist then does not show "... is no longer after
    /// you" (that message only appears for a boss that leaves alive).
    /// </summary>
    public class TamingLeave : ModSystem
    {
        public const int MaxTicks = 6 * 60, FadeTicks = 90;

        /// <summary>Leaving NPCs (index): type, so as not to mistake them for an NPC that would take the slot, and age.</summary>
        private static readonly Dictionary<int, (int type, int age)> leaving = new();
        private static readonly bool[] wasDead = new bool[Main.maxPlayers];

        public static bool IsLeaving(NPC npc) =>
            leaving.TryGetValue(npc.whoAmI, out var l) && l.type == npc.type && npc.active;

        public static void Start(NPC npc)
        {
            leaving[npc.whoAmI] = (npc.type, 0);
            npc.dontTakeDamage = true;
            npc.netUpdate = true;
        }

        public static IEnumerable<int> Indices => leaving.Keys;

        public override void Load() => On_NPC.UpdateNPC += UpdateLeaving;

        public override void ClearWorld() => leaving.Clear();

        private static void UpdateLeaving(On_NPC.orig_UpdateNPC orig, NPC self, int i)
        {
            if (!leaving.TryGetValue(i, out var l))
            {
                orig(self, i);
                return;
            }
            if (!self.active || self.type != l.type)
            {
                leaving.Remove(i);
                orig(self, i);
                return;
            }
            // Nobody is alive for it: it leaves as when it loses its target
            for (int p = 0; p < Main.maxPlayers; p++)
            {
                wasDead[p] = Main.player[p].dead;
                if (Main.player[p].active)
                    Main.player[p].dead = true;
            }
            try
            {
                orig(self, i);
            }
            finally
            {
                for (int p = 0; p < Main.maxPlayers; p++)
                    Main.player[p].dead = wasDead[p];
            }
            self.dontTakeDamage = true;
            int age = l.age + 1;
            leaving[i] = (l.type, age);
            if (age > MaxTicks - FadeTicks)
                self.alpha = System.Math.Max(self.alpha, (int)(255f * (age - (MaxTicks - FadeTicks)) / FadeTicks));
            if (age >= MaxTicks && Main.netMode != NetmodeID.MultiplayerClient)
            {
                self.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: i);
            }
            if (!self.active)
            {
                // Gone (by itself or after the time): HP at 0, no Boss Checklist message
                self.life = 0;
                leaving.Remove(i);
            }
        }

        /// <summary>Clients: the leaving NPCs, received with the Taming packet.</summary>
        public static void Receive(int index, int type)
        {
            if (index >= 0 && index < Main.maxNPCs)
                leaving[index] = (type, 0);
        }
    }

    /// <summary>A leaving boss no longer touches anyone.</summary>
    public class TamingLeaveNPC : GlobalNPC
    {
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !TamingLeave.IsLeaving(npc);

        public override bool CanHitNPC(NPC npc, NPC target) => !TamingLeave.IsLeaving(npc);
    }
}
