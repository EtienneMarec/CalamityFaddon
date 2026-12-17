// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Deathwind.txt — arc qui tire une gerbe de quatre flèches ; les flèches en bois deviennent des flèches de
    /// nébuleuse (On Fire! 3 s, Frostburn 1,5 s), les autres font 80 % des dégâts. Renommé Thread of Eradication et refait
    /// par Calamity (rayon chargé) : règle du 30/10, notre portage en Full Fandom, l'objet de Calamity sous le nom du wiki
    /// en Calamity++ (WikiData/baseline.json). Valeurs de l'infobox ; butin (Devourer of Gods) par les données du wiki.
    /// </summary>
    public class Deathwind : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 248;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 40;
            Item.height = 82;
            Item.useTime = Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(gold: 28);
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>();
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<DWArrow>();
            Item.shootSpeed = 20f;
            Item.useAmmo = AmmoID.Arrow;
        }

        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) =>
            Item.DrawItemGlowmaskSingleFrame(spriteBatch, rotation, ModContent.Request<Texture2D>(Texture + "Glow").Value);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 spread = velocity + new Vector2(Main.rand.Next(-20, 21), Main.rand.Next(-20, 21)) * 0.05f;
                if (CalamityUtils.CheckWoodenAmmo(type, player))
                    Projectile.NewProjectile(source, position, spread, ModContent.ProjectileType<DWArrow>(), damage, knockback, player.whoAmI);
                else
                    Projectile.NewProjectileDirect(source, position, spread, type, (int)(damage * 0.8), knockback, player.whoAmI).noDropItem = true;
            }
            return false;
        }
    }
}
