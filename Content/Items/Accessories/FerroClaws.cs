using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Ferro Claws.txt — +17% melee damage, -10% melee speed, autoswing; each hit
    /// of a true melee weapon throws 2 homing ferrofluid shards when an enemy is near (30 blocks
    /// range, 25% of the hit's damage; nothing for whips). Obtained by throwing a Mechanical Glove into the Shimmer after
    /// the Moon Lord (before: the Mechanical Glove decrafts as usual).
    /// [choix] "Enemy near": within 30 blocks; "hit": the start of each swing of a melee weapon that strikes
    /// by itself (not the weapons that throw a projectile instead).
    /// </summary>
    public class FerroClaws : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 36;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 22, silver: 50);
            Item.rare = ItemRarityID.Red;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += 0.17f;
            player.GetAttackSpeed(DamageClass.Melee) -= 0.10f;
            player.autoReuseGlove = true;
            player.GetModPlayer<FerroClawsPlayer>().Active = true;
        }
    }

    /// <summary>
    /// Shimmer page: Mechanical Glove → Ferro Claws "After defeating Moon Lord" (the page's table is not read by
    /// gen_recipes.py); before, the glove decrafts as in the base game.
    /// </summary>
    public class FerroClawsShimmer : ModSystem
    {
        public override void PostUpdateEverything() =>
            ItemID.Sets.ShimmerTransformToItem[ItemID.MechanicalGlove] = NPC.downedMoonlord ? ModContent.ItemType<FerroClaws>() : -1;
    }

    public class FerroClawsPlayer : ModPlayer
    {
        public const float Range = 30 * 16f;
        public bool Active;

        public override void ResetEffects() => Active = false;

        public override void PostItemCheck()
        {
            Item item = Player.HeldItem;
            if (!Active || Player.whoAmI != Main.myPlayer || !Player.ItemAnimationJustStarted || item.damage <= 0 || item.noMelee
                || !item.CountsAsClass(DamageClass.Melee) || ProjectileID.Sets.IsAWhip[item.shoot])
                return;
            NPC target = null;
            foreach (var n in Main.ActiveNPCs)
                if (n.CanBeChasedBy() && n.WithinRange(Player.Center, Range) && (target == null || n.DistanceSQ(Player.Center) < target.DistanceSQ(Player.Center)))
                    target = n;
            if (target == null)
                return;
            int damage = (int)(Player.GetWeaponDamage(item) * 0.25f);
            Vector2 toward = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction);
            for (int i = 0; i < 2; i++)
                Projectile.NewProjectile(Player.GetSource_Accessory(Player.armor[0]), Player.Center, toward.RotatedBy(i == 0 ? -0.4f : 0.4f) * 12f,
                    ModContent.ProjectileType<FerroShrapnel>(), damage, 2f, Player.whoAmI);
        }
    }

    /// <summary>Ferro Claws ferrofluid shard: homes on an enemy, vanishes after 30 blocks.</summary>
    public class FerroShrapnel : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = (int)(FerroClawsPlayer.Range / 12f);
            Projectile.tileCollide = true;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, false, FerroClawsPlayer.Range, 12f, 14f);
            for (int i = 0; i < 2; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * i * 0.5f, DustID.Smoke, Vector2.Zero, 60, new Color(40, 40, 50), 1.1f);
                dust.noGravity = true;
            }
        }
    }
}
