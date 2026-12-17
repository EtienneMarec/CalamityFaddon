using CalamityMod;
using CalamityMod.NPCs.AquaticScourge;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// The Twins (feedback of 13/12): "Stare at each twin" = keep the mouse cursor on the eye. The cursor only exists
    /// on the client: each client sends the server the eyes it hovers (TamingSystem.ReportStare).
    /// </summary>
    public static class TwinStare
    {
        /// <summary>Eyes hovered per player: bit 0 Retinazer, bit 1 Spazmatism.</summary>
        private static readonly byte[] masks = new byte[Main.maxPlayers + 1];

        public static void Set(int player, byte mask)
        {
            if (player >= 0 && player < masks.Length)
                masks[player] = mask;
        }

        /// <summary>A living player keeps the cursor on this eye (0 Retinazer, 1 Spazmatism).</summary>
        public static bool Seen(int twin)
        {
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead && (masks[p.whoAmI] & (1 << twin)) != 0)
                    return true;
            return false;
        }

        /// <summary>Calamity++ [validé 13/12]: the first eye stared at to the end goes to phase 2 (life under 40%).</summary>
        public const float Phase2Life = 0.4f;
    }

    public class TwinStarePlayer : ModPlayer
    {
        private byte last;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Main.dedServ)
                return;
            byte mask = 0;
            if (!Player.dead)
            {
                Point mouse = Main.MouseWorld.ToPoint();
                foreach (NPC n in Main.ActiveNPCs)
                {
                    int bit = n.type == NPCID.Retinazer ? 1 : n.type == NPCID.Spazmatism ? 2 : 0;
                    if (bit == 0)
                        continue;
                    // [choix] A margin of one block around the eye (it moves fast)
                    Rectangle box = n.Hitbox;
                    box.Inflate(16, 16);
                    if (box.Contains(mouse))
                        mask |= (byte)bit;
                }
            }
            if (mask != last)
            {
                last = mask;
                TamingSystem.ReportStare(mask);
            }
        }
    }

    /// <summary>
    /// Aquatic Scourge (feedback of 13/12): Calamity spawns it passive, and while passive it leaves as soon as it exits the ocean;
    /// it only turns hostile once hit, which makes the Taming fail. [choix] During an attempt, it wakes up
    /// (chases the player, contact damage) as soon as a player is within 25 blocks of its head, as if it had been
    /// hit: it can then be led to the ocean.
    /// </summary>
    public class AquaticScourgeTaming : GlobalNPC
    {
        public const float WakeRange = 25 * 16f;

        private static bool IsScourge(int type) =>
            type == ModContent.NPCType<AquaticScourgeHead>() || type == ModContent.NPCType<AquaticScourgeBody>()
            || type == ModContent.NPCType<AquaticScourgeBodyAlt>() || type == ModContent.NPCType<AquaticScourgeTail>();

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => IsScourge(entity.type);

        public override bool PreAI(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.type != ModContent.NPCType<AquaticScourgeHead>()
                || npc.Calamity().newAI[0] != 0f || TamingSystem.Active("Aquatic Scourge") == null)
                return true;
            foreach (Player p in Main.ActivePlayers)
            {
                if (p.dead || p.Distance(npc.Center) > WakeRange)
                    continue;
                foreach (NPC seg in Main.ActiveNPCs)
                {
                    if (!IsScourge(seg.type))
                        continue;
                    // What Calamity does when it is hit for the first time
                    var g = seg.Calamity();
                    g.newAI[0] = 1f;
                    seg.npcSlots = 16f;
                    seg.damage = seg.defDamage;
                    seg.chaseable = true;
                    if (seg.whoAmI == npc.whoAmI)
                    {
                        seg.timeLeft *= 20;
                        seg.boss = true;
                    }
                    seg.netUpdate = true;
                }
                break;
            }
            return true;
        }

        // Woken up without being hit: its AI resets its damage to 0 while it has full life
        public override void PostAI(NPC npc)
        {
            if (npc.Calamity().newAI[0] == 1f && npc.damage == 0)
                npc.damage = npc.defDamage;
        }
    }
}
