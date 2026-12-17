// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Buffs.StatBuffs
{
    /// <summary>
    /// Wiki: Polaris Parrotfish.txt — « Polaris Boost » (la page du buff redirige vers l'arme) : donné 3 s par chaque laser
    /// du Polaris Parrotfish qui touche un ennemi, en Full Fandom ; défense +2, réduction des dégâts +1 %, régénération +1
    /// (régénération seule dans le code de 2.0.1.005, 8 s). Retiré si le joueur est touché ou change d'objet ; les paliers
    /// de l'arme : Common/Legacy/FullFandomRefontes.cs.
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
