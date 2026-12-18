// Adapted from Calamity Mod (removed on 2022-06-11, commit 7124134610), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Accessories
{
    /// <summary>
    /// Wiki: Psychotic Amulet.txt — covering removed from Calamity before 2.0.1.005: +5% spy and ranged damage and
    /// crit; when motionless, the player becomes invisible as with the Shroomite armor (vanilla stealth, which gives the
    /// ranged part: +60% damage, +10% crit, +50% knockback, -750 aggro) and the spy part is added on top
    /// (+20% damage, +10% crit, +50% knockback: the page's totals). Rarity 5, sells for 4 gold 80 silver.
    /// Used for the Auric Tesla helmets; dropped by the Possessed Armor (infobox, WikiLoot).
    /// </summary>
    public class PsychoticAmulet : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.value = Item.sellPrice(gold: 4, silver: 80);
            Item.rare = ItemRarityID.Pink;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var rogue = ModContent.GetInstance<RogueDamageClass>();
            player.GetDamage(rogue) += 0.05f;
            player.GetCritChance(rogue) += 5;
            player.GetDamage(DamageClass.Ranged) += 0.05f;
            player.GetCritChance(DamageClass.Ranged) += 5;

            // Vanilla stealth: does not stack with the Shroomite armor (same flag)
            player.shroomiteStealth = true;
            float hidden = 1f - player.stealth;
            player.GetDamage(rogue) += hidden * 0.2f;
            player.GetCritChance(rogue) += (int)(hidden * 10f);
            player.GetKnockback(rogue) += hidden * 0.5f;
        }
    }
}
