// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Buffs.StatDebuffs
{
    /// <summary>
    /// Wiki: Glacial State.txt — debuff removed from Calamity: "can no longer move and defense is broken". [choix] of
    /// 30/11: truly motionless (the 2.0.1.005 code, speed x0.9 per tick, was not visible on a walking enemy:
    /// Arctic Arrow test feedback); it can only fall; defense at 0 during the effect (the wiki gives no
    /// number); no effect on bosses (Calamity's current rule for slowdowns).
    /// Player: horizontal speed halved.
    /// </summary>
    public class GlacialState : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.velocity.X *= 0.5f;
            player.velocity.Y = MathHelper.Min(player.velocity.Y + 0.05f, 15f);
        }
    }

    public class GlacialStateNPC : GlobalNPC
    {
        public static bool Affects(NPC npc) => npc.HasBuff<GlacialState>() && !npc.boss;

        public override void PostAI(NPC npc)
        {
            if (!Affects(npc))
                return;
            npc.velocity.X = 0f;
            npc.velocity.Y = npc.noGravity ? 0f : MathHelper.Clamp(npc.velocity.Y, 0f, 15f);
            if (Main.rand.NextBool(4))
            {
                var dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, Terraria.ID.DustID.IceTorch, 0f, 0f, 100, default, 1.2f);
                dust.noGravity = true;
                dust.velocity *= 0.3f;
            }
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (Affects(npc))
                modifiers.DefenseEffectiveness *= 0f;
        }

        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (npc.HasBuff<GlacialState>())
                drawColor = Color.Cyan;
        }
    }
}
