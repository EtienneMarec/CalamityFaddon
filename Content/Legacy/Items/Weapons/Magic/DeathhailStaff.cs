// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki: Deathhail Staff.txt — staff that rains nebula beams toward the cursor (two per cast, two
    /// casts per use); On Fire! 3 s and Frostburn 1.5 s. Renamed Hyperdeath Rift Scepter and remade by Calamity: rule
    /// of 30/10, our port in Full Fandom, Calamity's item under the wiki name in Calamity++ (WikiData/baseline.json).
    /// Infobox values; loot (Devourer of Gods) from the wiki data.
    /// </summary>
    public class DeathhailStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 328;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 16;
            Item.width = 80;
            Item.height = 84;
            Item.useTime = 11;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4f;
            Item.value = Item.sellPrice(gold: 28);
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>();
            Item.UseSound = SoundID.Item12;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<LegacyDeathhailBeam>();
            Item.shootSpeed = 18f;
        }

        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) =>
            Item.DrawItemGlowmaskSingleFrame(spriteBatch, rotation, ModContent.Request<Texture2D>(Texture + "Glow").Value);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 mouse = Main.MouseWorld;
            for (int i = 0; i < 2; i++)
            {
                // Start 600 px above the player, between them and the cursor, at random; the second beam 100 px higher
                Vector2 start = new(player.Center.X + Main.rand.Next(91) * -player.direction + (mouse.X - player.Center.X), player.MountedCenter.Y - 600f - 100f * i);
                start.X = (start.X + player.Center.X) / 2f + Main.rand.Next(-200, 201);
                Vector2 aim = mouse - start;
                if (aim.Y < 0f)
                    aim.Y = -aim.Y;
                if (aim.Y < 20f)
                    aim.Y = 20f;
                aim = aim.SafeNormalize(Vector2.UnitY) * Item.shootSpeed + new Vector2(Main.rand.Next(-50, 51), Main.rand.Next(-50, 51)) * 0.02f;
                Projectile.NewProjectile(source, start, aim, type, damage, knockback, player.whoAmI);
            }
            return false;
        }
    }
}
