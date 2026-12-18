using CalamityFandom.Content.Projectiles.Melee;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Zweihandromeda.txt — giant true melee sword tied to Stratus.
    /// Alternating downward then upward swings ("back and forth"), carried by the held projectile
    /// <see cref="ZweihandromedaSwing"/>. Summons stars from the sky when it hits and inflicts
    /// Moon Burnt (= Nightwither) 3 s. Recipe provided by the wiki (WikiRecipes), Night's Gaze included.
    /// </summary>
    public class Zweihandromeda : ModItem
    {
        public const int StarsPerHit = 2;

        // Direction of the next swing: 1 = downward, -1 = upward
        private float nextSwingSide = 1f;

        public override void SetDefaults()
        {
            Item.width = 232;
            Item.height = 230;
            Item.damage = 400;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.knockBack = 1f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = Item.useTime = 19;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<ZweihandromedaSwing>();
            Item.shootSpeed = 1f;
            Item.UseSound = SoundID.Item1;
            Item.value = Item.sellPrice(gold: 26);
            Item.rare = ModContent.RarityType<PureGreen>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, player.MountedCenter, velocity, type, damage, knockback, player.whoAmI, nextSwingSide);
            nextSwingSide = -nextSwingSide;
            return false;
        }
    }
}
