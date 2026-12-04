// Adapté de Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Ranged
{
    // Lance-flammes de 2.0.1.005 que Calamity a renommés en les refaisant (Chromatic Eruption, Dead Sun's Wind, Wildfire
    // Bloom). Règle du 30/10 : notre portage en Full Fandom (l'objet de Calamity y est masqué), l'objet de Calamity sous le
    // nom du wiki en Calamity++ (le portage y est masqué) : WikiData/baseline.json, tools/gen_baseline.py.
    // Valeurs des infobox ; recettes et éléments par les données du wiki.

    /// <summary>Base des trois lance-flammes : gel, tir en main, part de gel économisée.</summary>
    public abstract class LegacyFlamethrower : ModItem
    {
        protected abstract float AmmoSaved { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        protected void Defaults(int damage, int useTime, int useAnimation, float knockBack, float shootSpeed, int shoot, int rare, int sellGold)
        {
            Item.damage = damage;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 64;
            Item.height = 34;
            Item.useTime = useTime;
            Item.useAnimation = useAnimation;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = knockBack;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shoot = shoot;
            Item.shootSpeed = shootSpeed;
            Item.useAmmo = AmmoID.Gel;
            Item.rare = rare;
            Item.value = Item.sellPrice(gold: sellGold);
        }

        public override Vector2? HoldoutOffset() => new Vector2(-10, 0);

        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextFloat() >= AmmoSaved;
    }

    /// <summary>
    /// Wiki : Elemental Eruption.txt — trois ou quatre flammes arc-en-ciel en gerbe, qui traversent un ennemi (Plague,
    /// Brimstone Flames, On Fire!, Frostburn : l'« Elemental Mix » de la page) ; 90 % de gel économisé. Renommé Chromatic
    /// Eruption et refait par Calamity.
    /// </summary>
    public class ElementalEruption : LegacyFlamethrower
    {
        protected override float AmmoSaved => 0.9f;

        public override void SetDefaults() =>
            Defaults(77, 14, 14, 3.5f, 10f, ModContent.ProjectileType<LegacyTerraFireRainbow>(), ItemRarityID.Purple, 22);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int streams = Main.rand.Next(3, 5);
            for (int i = 0; i < streams; i++)
            {
                Vector2 v = velocity + new Vector2(Main.rand.Next(-20, 21), Main.rand.Next(-20, 21)) * 0.05f;
                Projectile.NewProjectile(source, position, v, Item.shoot, damage, knockback, player.whoAmI);
            }
            return false;
        }
    }

    /// <summary>
    /// Wiki : God_s Bellows.txt — longue flamme verte et violette qui traverse tout (pas les blocs), trois par usage ;
    /// 70 % de gel économisé. Renommé Dead Sun's Wind et refait par Calamity.
    /// </summary>
    public class GodsBellows : LegacyFlamethrower
    {
        protected override float AmmoSaved => 0.7f;

        public override void SetDefaults()
        {
            Defaults(80, 6, 18, 3.5f, 9f, ModContent.ProjectileType<LegacyCosmicFire>(), ItemRarityID.Cyan, 19);
            Item.width = 90;
            Item.height = 40;
        }
    }

    /// <summary>
    /// Wiki : Terra Flameburster.txt — longue flamme verte qui traverse les ennemis (pas les blocs), cinq par usage,
    /// Cursed Inferno et On Fire! ; 80 % de gel économisé. Renommé Wildfire Bloom et refait par Calamity.
    /// </summary>
    public class TerraFlameburster : LegacyFlamethrower
    {
        protected override float AmmoSaved => 0.8f;

        public override void SetDefaults()
        {
            Defaults(43, 3, 15, 3.25f, 7.5f, ModContent.ProjectileType<LegacyTerraFireGreen>(), ItemRarityID.Yellow, 16);
            Item.width = 68;
            Item.height = 26;
        }
    }
}
