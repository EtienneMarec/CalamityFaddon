// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Buffs.StatBuffs
{
    /// <summary>
    /// Wiki: Polaris Parrotfish.txt — "Polaris Boost" (the buff page redirects to the weapon): given for 3 s by each laser
    /// of the Polaris Parrotfish that hits an enemy, in Full Fandom; defense +2, damage reduction +1%, regeneration +1
    /// (regeneration only in the 2.0.1.005 code, 8 s). Removed if the player is hit or switches items; the weapon's
    /// tiers: Common/Legacy/FullFandomRefontes.cs.
    /// </summary>
    public class PolarisBoost : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 2;
            player.endurance += 0.01f;
        }
    }
}
