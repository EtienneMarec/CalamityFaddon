using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Typeless
{
    /// <summary>
    /// Wiki: Trash of Magnus.txt — classless weapon invented by the wiki (the Eye of Magnus' "trash"), dropped by the
    /// Plaguebringer Goliath (WikiLoot): fast plague bolts that inflict Plague 8 s; benefits from all damage bonuses
    /// at once (Calamity's AverageDamageClass, like the Eye of Magnus); no modifiers; 0% crit.
    /// Wiki values: 24 damage, knockback 2, velocity 12, use 20, rarity 8, sells for 6 gold.
    /// </summary>
    public class TrashofMagnus : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            // Sprite drawn diagonally: held like a staff, pointed at the target (feedback of 30/10)
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 56;
            Item.damage = 24;
            Item.crit = -4;
            Item.DamageType = ModContent.GetInstance<AverageDamageClass>();
            Item.useTime = Item.useAnimation = 20;
            Item.knockBack = 2f;
            Item.shoot = ModContent.ProjectileType<TrashofMagnusBolt>();
            Item.shootSpeed = 12f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Yellow;
        }

        public override bool AllowPrefix(int pre) => false;

        // The whole bonus of each class, as in the "Notes" of its page
        public override void ModifyWeaponDamage(Player player, ref StatModifier damage) => damage += Common.Legacy.FullFandomArsenalWeapons.ClasslessBonus(player);

        public override void ModifyWeaponCrit(Player player, ref float crit) => crit = 0f;

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
            => itemGroup = (ContentSamples.CreativeHelper.ItemGroup)CalamityResearchSorting.ClasslessWeapon;
    }

    /// <summary>Trash of Magnus plague bolt: invisible, green trail, Plague 8 s.</summary>
    public class TrashofMagnusBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<AverageDamageClass>();
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 200;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.1f);
            for (int i = 0; i < 2; i++)
            {
                var dust = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * (i * 0.5f), DustID.GreenFairy);
                dust.velocity = Vector2.Zero;
                dust.noGravity = true;
                dust.scale = 1.1f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Plague>(), 480);
    }
}
