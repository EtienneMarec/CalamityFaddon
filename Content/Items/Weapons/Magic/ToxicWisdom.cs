using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki: Toxic Wisdom.txt — tome invented by the wiki, dropped by the Plaguebringer Goliath (WikiLoot): fires
    /// poisoned hieroglyphs and Pigron swirls that inflict Plague 5 s. Wiki values: 64 damage, knockback
    /// 5.5, mana 18, speed 15, velocity 5.5, rarity 8, sells for 16 gold. [choix] The two shots alternate: green hieroglyph
    /// that flies straight, pink swirl that waves; neither has an image on the wiki (dust).
    /// </summary>
    public class ToxicWisdom : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 33;
            Item.height = 34;
            Item.damage = 64;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 18;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5.5f;
            Item.value = Item.sellPrice(gold: 16);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<ToxicWisdomBolt>();
            Item.shootSpeed = 5.5f;
        }

        private bool wisp;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            wisp = !wisp;
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, wisp ? 1f : 0f);
            return false;
        }
    }

    /// <summary>Toxic Wisdom shot: ai[0] = 0 hieroglyph (straight, green), 1 Pigron swirl (waves, pink).</summary>
    public class ToxicWisdomBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            bool wisp = Projectile.ai[0] == 1f;
            if (wisp)
                Projectile.velocity = Projectile.velocity.RotatedBy(System.Math.Sin(++Projectile.localAI[0] * 0.1f) * 0.03f);
            var dust = Dust.NewDustPerfect(Projectile.Center, wisp ? DustID.PinkTorch : DustID.GreenTorch, Vector2.Zero, 100, default, 1.4f);
            dust.noGravity = true;
            Lighting.AddLight(Projectile.Center, wisp ? new Vector3(0.5f, 0.2f, 0.4f) : new Vector3(0.2f, 0.5f, 0.1f));
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Plague>(), 300);
    }
}
