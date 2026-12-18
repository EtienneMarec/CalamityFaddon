// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Aquatic Discharge.txt — Desert Scourge shortsword, removed from Calamity. Wiki values: use 12 (18 in
    /// the old code), sells for 40 silver. Behavior from the page: electric sparks when an enemy dies (the old
    /// code threw some on every hit). Shortflurry (Electrified 5 s): Common/Shortstrike, data from the Shortstrike page.
    /// Dropped by the Desert Scourge (wiki loot), Water/Stab elements through the element system.
    /// </summary>
    public class AquaticDischarge : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.useTurn = false;
            Item.useAnimation = Item.useTime = 12;
            Item.width = 32;
            Item.height = 32;
            Item.damage = 23;
            Item.knockBack = 5.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<AquaticDischargeProj>();
            Item.shootSpeed = 2f;
            Item.value = Item.sellPrice(silver: 40);
            Item.rare = ItemRarityID.Green;
        }
    }
}
