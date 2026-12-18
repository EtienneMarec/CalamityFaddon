// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Astral Bow.txt — bow that fires three arrows in a row (5 ticks each, burst of 15). Class AstralRepeater
    /// as in Calamity (old name "Astral Repeater", Trivia). Removed after 2.0.1.005. Wiki values: 99 damage,
    /// 29% crit (4 + 25), rarity 9, sells for 19 gold. [technique] Calamity's point-blank shots no longer exist.
    /// </summary>
    public class AstralRepeater : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 99;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 38;
            Item.height = 78;
            Item.scale = 0.8f; // feedback of 30/10: sprite too big in hand
            Item.useTime = 5;
            Item.reuseDelay = 15;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(gold: 19);
            Item.rare = ItemRarityID.Cyan;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 16f;
            Item.useAmmo = AmmoID.Arrow;
        }

        // High crit: added here rather than in SetDefaults (like Calamity)
        public override void ModifyWeaponCrit(Player player, ref float crit) => crit += 25;
    }
}
