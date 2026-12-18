using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Conclave Crossfire.txt — shotgun, upgrade of the Tactical Shotgun: two volleys, one from the weapon and one
    /// falling from the sky towards the cursor (which does not go through blocks); 50% chance not to consume ammo.
    /// 35 damage, knockback 4.5, speed 26, velocity 12, rarity 8, sells for 12 gold. "Historical content" page, with no old code
    /// (removed before 2018): written from the page.
    /// [choix] 4 pellets per volley; the sky volley starts 600 px above the cursor (±160 px) with the same damage.
    /// Recipe: the one from the historical register at the Ancient Manipulator (Tactical Shotgun + 7 Vortex Fragments), added to the
    /// station's register.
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
            // Sky volley, towards the cursor (normal collision with blocks)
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
