// Adapted from Calamity Mod (removed on 2022-06-11, commit 538b602700), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Accessories
{
    /// <summary>
    /// Wiki: Sea Shell.txt — covering removed from Calamity before 2.0.1.005: 3 defense; in a liquid, +3 defense,
    /// +5% damage reduction, +15% speed (wiki; 10% in the old code) and free movement. Dropped by the
    /// Sea Snail (WikiLoot). Rarity 2, sells for 40 silver.
    /// </summary>
    public class SeaShell : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.defense = 3;
            Item.width = 20;
            Item.height = 24;
            Item.value = Item.sellPrice(silver: 40);
            Item.rare = ItemRarityID.Green;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!player.wet)
                return;
            player.statDefense += 3;
            player.endurance += 0.05f;
            player.moveSpeed += 0.15f;
            player.ignoreWater = true;
        }
    }
}
