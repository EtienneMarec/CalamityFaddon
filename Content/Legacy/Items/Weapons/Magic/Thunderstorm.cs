// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using Terraria.Audio;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki: Thunderstorm.txt — magic rifle: stream of green plasma balls that explode on blocks and enemies;
    /// each explosion rains five small balls (full damage, go through blocks for a few seconds). Renamed
    /// Volterion and remade by Calamity: rule of 30/10, our port in Full Fandom, Calamity's item under the
    /// wiki name in Calamity++ (WikiData/baseline.json). Infobox values; loot (Storm Weaver) from the wiki data.
    /// </summary>
    public class Thunderstorm : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 132;
            Item.mana = 50;
            Item.DamageType = DamageClass.Magic;
            Item.width = 48;
            Item.height = 22;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(gold: 24);
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.Turquoise>();
            Item.UseSound = new SoundStyle("CalamityMod/Sounds/Item/PlasmaBlast");
            Item.autoReuse = true;
            Item.shootSpeed = 6f;
            Item.shoot = ModContent.ProjectileType<LegacyThunderstormShot>();
        }

        public override Vector2? HoldoutOffset() => new Vector2(-10f, 0f);
    }
}
