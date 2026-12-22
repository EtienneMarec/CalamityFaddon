using CalamityFandom.Content.Legacy;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Projectiles.Melee;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Elemental Claymore.txt — fires an Eon Beam of a random color (pink, green, blue, orange) that pierces 2
    /// enemies and ignores blocks, with an invulnerability of 6, 5, 4 or 3 ticks depending on the color, and a column of 4
    /// elemental orbs thrown loosely towards the cursor (go through blocks, homing, 50% of the
    /// damage). The blade, beams and orbs inflict Elemental Mix 2 s. [choix] The orbs are Calamity's Eon Bolts
    /// (same effect: colored trail, homing, ignore blocks).
    /// </summary>
    public class ElementalClaymore : ModItem
    {
        public static readonly float[] Hues = { 0.9f, 0.33f, 0.6f, 0.08f };

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 54;
            Item.damage = 115;
            Item.crit = 10;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.knockBack = 8.5f;
            Item.UseSound = SoundID.Item1;
            Item.shoot = ModContent.ProjectileType<Projectiles.Melee.EonBeam>();
            Item.shootSpeed = 16f;
            Item.value = Item.sellPrice(gold: 22);
            Item.rare = ItemRarityID.Purple;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, Main.rand.Next(4));
            // Column of 4 orbs towards the cursor, inaccurate
            Vector2 side = Vector2.Normalize(velocity).RotatedBy(MathHelper.PiOver2) * 18f;
            for (int i = 0; i < 4; i++)
            {
                Vector2 dir = velocity.RotatedByRandom(0.25f) * Main.rand.NextFloat(0.6f, 0.8f);
                int p = Projectile.NewProjectile(source, position + side * (i - 1.5f), dir, ModContent.ProjectileType<EonBolt>(),
                    damage / 2, knockback * 0.5f, player.whoAmI, Hues[i], 0.15f);
                if (p.WithinBounds(Main.maxProjectiles))
                    LegacyHitDebuff.Give(Main.projectile[p], ModContent.BuffType<ElementalMix>(), 120);
            }
            return false;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.RainbowTorch, 0f, 0f, 0, Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f));
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
            target.AddBuff(ModContent.BuffType<ElementalMix>(), 120);
    }
}

namespace CalamityFandom.Content.Projectiles.Melee
{
    /// <summary>
    /// Elemental Claymore Eon Beam (ai[0] = color: 0 pink, 1 green, 2 blue, 3 orange): tinted sword beam, pierces
    /// 2 enemies, ignores blocks, local invulnerability of 6 / 5 / 4 / 3 ticks; Elemental Mix 2 s.
    /// </summary>
    public class EonBeam : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.TerraBeam;

        private int Shade => (int)Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            AIType = ProjectileID.TerraBeam;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
        }

        public override void OnSpawn(IEntitySource source) => Projectile.localNPCHitCooldown = 6 - Shade;

        public override void AI()
        {
            Projectile.localNPCHitCooldown = 6 - Shade;
            Vector3 light = Main.hslToRgb(Items.Weapons.Melee.ElementalClaymore.Hues[Shade], 1f, 0.5f).ToVector3() * 0.6f;
            Lighting.AddLight(Projectile.Center, light);
        }

        public override Color? GetAlpha(Color lightColor) =>
            Main.hslToRgb(Items.Weapons.Melee.ElementalClaymore.Hues[Shade], 1f, 0.65f) * ((255 - Projectile.alpha) / 255f);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<ElementalMix>(), 120);
    }
}
