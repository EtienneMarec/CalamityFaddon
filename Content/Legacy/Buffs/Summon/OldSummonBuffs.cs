// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Common.Legacy;
using CalamityFandom.Content.Legacy.Projectiles;
using CalamityMod;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Buffs.Summon
{
    /// <summary>Wiki: Buffs.txt — Rusty Drone; page of the weapon: lights the Abyss by two levels.</summary>
    public class LegacyRustyDroneBuff : SlimeBuff<LegacyRustyDrone>
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Buffs/Summon/LegacyRustyDrone";

        public override void Update(Player player, ref int buffIndex)
        {
            player.Calamity().externalAbyssLight += 2;
            base.Update(player, ref buffIndex);
        }
    }

    /// <summary>Wiki: Buffs.txt — Star Swallower.</summary>
    public class LegacyStarSwallowerBuff : SlimeBuff<LegacyStarSwallowerSummon>
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Buffs/Summon/LegacyStarSwallower";
    }

    /// <summary>Wiki: Sun God Staff.txt — Solar God Spirit.</summary>
    public class LegacySolarGodBuff : SlimeBuff<LegacySolarGod>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/SolarGodSpiritBuff";
    }

    /// <summary>Wiki: Temporal Umbrella.txt — Magic Hat.</summary>
    public class LegacyMagicHatBuff : SlimeBuff<LegacyMagicHat>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/MagicHatBuff";
    }

    /// <summary>Wiki: Oracle Headphones.txt — Futaba.</summary>
    public class FutabaBuff : SlimeBuff<Futaba>
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Buffs/Summon/Futaba";
    }

    /// <summary>Wiki: Buffs.txt — Mini Old Duke; stays while the Mutated Truffle is worn.</summary>
    public class LegacyMiniOldDukeBuff : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Buffs/Summon/LegacyMiniOldDuke";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.GetModPlayer<OldCoveringsPlayer>().TruffleWorn)
                player.buffTime[buffIndex] = 18000;
            else
                player.DelBuff(buffIndex--);
        }
    }
}
