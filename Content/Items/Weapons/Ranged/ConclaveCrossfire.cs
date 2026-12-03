using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki : Conclave Crossfire.txt — fusil à pompe, amélioration du Tactical Shotgun : deux salves, une de l'arme et une
    /// tombée du ciel vers le curseur (qui ne traverse pas les blocs) ; 50 % de chances de ne pas consommer de munition.
    /// 35 dégâts, recul 4,5, vitesse 26, vélocité 12, rareté 8, vente 12 or. Page « historical content », sans vieux code
    /// (retirée avant 2018) : écrite d'après la page.
    /// [choix] 4 plombs par salve ; la salve du ciel part de 600 px au-dessus du curseur (±160 px) avec les mêmes dégâts.
    /// Recette : celle du registre historique à l'Ancient Manipulator (Tactical Shotgun + 7 Vortex Fragments), ajoutée au
    /// registre de la station.
    /// </summary>
    public class ConclaveCrossfire : ModItem
    {
        public const int BulletsPerBlast = 4;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 35;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 68;
            Item.height = 26;
            Item.useTime = Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4.5f;
            Item.value = Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item36;
            Item.autoReuse = true;
            Item.shootSpeed = 12f;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.useAmmo = AmmoID.Bullet;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-8, 0);

        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextBool();

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < BulletsPerBlast; i++)
            {
                Vector2 spread = velocity.RotatedByRandom(MathHelper.ToRadians(9f)) * Main.rand.NextFloat(0.92f, 1.08f);
                Projectile.NewProjectile(source, position, spread, type, damage, knockback, player.whoAmI);
            }
            // Salve du ciel, vers le curseur (collision avec les blocs normale)
            Vector2 cursor = Main.MouseWorld;
            Vector2 origin = new(cursor.X + Main.rand.Next(-160, 161), cursor.Y - 600f);
            Vector2 aim = Vector2.Normalize(cursor - origin) * Item.shootSpeed;
            for (int i = 0; i < BulletsPerBlast; i++)
            {
                Vector2 spread = aim.RotatedByRandom(MathHelper.ToRadians(9f)) * Main.rand.NextFloat(0.92f, 1.08f);
                Projectile.NewProjectile(source, origin, spread, type, damage, knockback, player.whoAmI);
            }
            return false;
        }
    }
}
