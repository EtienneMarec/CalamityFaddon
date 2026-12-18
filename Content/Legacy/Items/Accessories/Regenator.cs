// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Accessories
{
    /// <summary>
    /// Wiki: Regenator.txt — covering removed from Calamity: max life halved, much stronger regeneration.
    /// The effect is gone from the current CalamityPlayer: taken here as in 2.0.1.005 (max life x0.5, lifeRegen +12,
    /// lifeRegenTime +6). Defense 10, rarity 7, sells for 9 gold 60 silver (infobox). Dropped by Calamitas (wiki).
    /// </summary>
    public class Regenator : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 56;
            Item.value = Item.sellPrice(gold: 9, silver: 60);
            Item.rare = ItemRarityID.Lime;
            Item.defense = 10;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<RegenatorPlayer>().Active = true;
    }

    public class RegenatorPlayer : ModPlayer
    {
        public bool Active;

        public override void ResetEffects() => Active = false;

        public override void PostUpdateEquips()
        {
            if (Active)
                Player.statLifeMax2 = (int)(Player.statLifeMax2 * 0.5);
        }

        public override void UpdateLifeRegen()
        {
            if (!Active)
                return;
            Player.lifeRegenTime += 6;
            Player.lifeRegen += 12;
        }
    }
}
