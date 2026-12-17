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
    /// Wiki: Thunderstorm.txt — fusil magique : flot de balles de plasma vertes qui explosent sur les blocs et les ennemis ;
    /// chaque explosion fait pleuvoir cinq petites balles (pleins dégâts, traversent les blocs quelques secondes). Renommé
    /// Volterion et refait par Calamity : règle du 30/10, notre portage en Full Fandom, l'objet de Calamity sous le nom du
    /// wiki en Calamity++ (WikiData/baseline.json). Valeurs de l'infobox ; butin (Storm Weaver) par les données du wiki.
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
