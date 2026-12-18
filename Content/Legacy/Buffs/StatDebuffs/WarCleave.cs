// Adapted from Calamity Mod (debuff removed in 2022), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Buffs.StatDebuffs
{
    /// <summary>
    /// Wiki: War Cleave.txt — "Targets defense is reduced by 15 and damage reduction by 25%" (Waraxe, Warblade on a critical
    /// hit). Enemies: -15 defense, Calamity's damage reduction multiplied by 0.75 (like the old code);
    /// players: -15 defense, damage reduction x0.75.
    /// </summary>
    public class WarCleave : ModBuff
    {
        public const int DefenseReduction = 15;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense -= DefenseReduction;
            player.endurance *= 0.75f;
        }
    }

    public class WarCleaveNPC : GlobalNPC
    {
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (!npc.HasBuff(ModContent.BuffType<WarCleave>()))
                return;
            modifiers.Defense.Flat -= WarCleave.DefenseReduction;
            // Calamity's damage reduction (applied by it) brought down to 75%: we compensate on the final damage
            float dr = npc.Calamity().DR;
            if (dr > 0f && dr < 1f)
                modifiers.FinalDamage *= (1f - 0.75f * dr) / (1f - dr);
        }
    }
}
