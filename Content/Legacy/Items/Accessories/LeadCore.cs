// Adapted from Calamity Mod (removed on 2022-04-09, commit b3837f516b), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod.Buffs.StatDebuffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Accessories
{
    /// <summary>
    /// Wiki: Lead Core.txt — covering removed from Calamity before 2.0.1.005: immunity to Irradiated. Dropped by the Irradiated
    /// Slime and Gamma Slime (infobox, WikiLoot). Rarity 5, sells for 4 gold 80 silver.
    /// </summary>
    public class LeadCore : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 4, silver: 80);
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.buffImmune[ModContent.BuffType<Irradiated>()] = true;
    }
}
