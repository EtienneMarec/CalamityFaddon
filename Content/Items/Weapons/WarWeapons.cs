using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod;
using CalamityMod.Items.Weapons.Rogue;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// The wiki's "War" set ({{War}} template): weapons dropped by the goblin army, which inflict War Cleave (ported with
// the Waraxe and the Warblade, Content/Legacy/). Stats from the infoboxes; behaviours from the pages' prose.

namespace CalamityFandom.Content.Items.Ammo
{
    /// <summary>Wiki: War Arrow.txt — arrow that inflicts War Cleave 4 s (Goblin Archer).</summary>
    public class WarArrow : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 99;

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 36;
            Item.damage = 9;
            // [choix] The infobox says "spy": an arrow fired by a bow deals ranged damage
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 1.5f;
            Item.maxStack = 9999;
            Item.consumable = true;
            Item.ammo = AmmoID.Arrow;
            Item.shoot = ModContent.ProjectileType<Projectiles.Ranged.WarArrowProj>();
            Item.shootSpeed = 13f;
            Item.value = 1; // sells for 1.5 copper on the wiki: rounded
            Item.rare = ItemRarityID.Blue;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>Wiki: Warbow.txt — "Converts wooden arrows into war arrows which crumble enemy defenses" (War Cleave 10 s).</summary>
    public class Warbow : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 56;
            Item.damage = 26;
            Item.DamageType = DamageClass.Ranged;
            Item.crit = 19 - 4;
            Item.knockBack = 6f;
            Item.useTime = Item.useAnimation = 70;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item5;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            // "velocity = 1.5" on the wiki: the bow's speed, added to the arrow's
            Item.shootSpeed = 1.5f;
            Item.value = Item.sellPrice(silver: 40);
            Item.rare = ItemRarityID.Blue;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (type == ProjectileID.WoodenArrowFriendly)
                type = ModContent.ProjectileType<Projectiles.Ranged.WarArrowProj>();
        }

        public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);
    }
}

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>Wiki: War Staff.txt — grey energy ball, medium speed, War Cleave 10 s.</summary>
    public class WarStaff : ModItem
    {
        public override void SetStaticDefaults() => Item.staff[Type] = true;

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 40;
            Item.damage = 12;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 10;
            Item.knockBack = 2.5f;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item8;
            Item.shoot = ModContent.ProjectileType<Projectiles.Magic.WarStaffBall>();
            Item.shootSpeed = 11f;
            Item.value = Item.sellPrice(silver: 20);
            Item.rare = ItemRarityID.Blue;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Summon
{
    /// <summary>
    /// Wiki: Warbell.txt — swung like a sword (summon damage); a hit rings a bell, gives minions 10%
    /// damage for 5 s and inflicts War Cleave 5 s. [choix] The bonus has no buff icon (the page does not
    /// name one).
    /// </summary>
    public class Warbell : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 42;
            Item.damage = 16;
            Item.DamageType = DamageClass.Summon;
            Item.knockBack = 4f;
            Item.useTime = Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.value = Item.sellPrice(silver: 40);
            Item.rare = ItemRarityID.Blue;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<WarCleave>(), 5 * 60);
            player.GetModPlayer<WarbellPlayer>().Boost = 5 * 60;
            SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.2f }, target.Center);
        }
    }

    /// <summary>Warbell bonus: +10% summon damage for 5 s after a hit.</summary>
    public class WarbellPlayer : ModPlayer
    {
        public int Boost;

        public override void PostUpdateEquips()
        {
            if (Boost <= 0)
                return;
            Boost--;
            Player.GetDamage(DamageClass.Summon) += 0.1f;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// Wiki: Warglaive.txt — thrown glaive, affected by gravity, that pierces 3 enemies and vanishes on the 4th, inflicting
    /// War Cleave 5 s; as a stealth strike, it sticks in blocks and stays 10 s or up to 4 hits.
    /// </summary>
    public class Warglaive : RogueWeapon
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 99;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.damage = 15;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.knockBack = 2f;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.shoot = ModContent.ProjectileType<Projectiles.Rogue.WarglaiveProj>();
            Item.shootSpeed = 10f;
            Item.value = Item.sellPrice(copper: 4);
            Item.rare = ItemRarityID.Blue;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int p = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (player.Calamity().StealthStrikeAvailable() && p.WithinBounds(Main.maxProjectiles))
                Main.projectile[p].Calamity().stealthStrike = true;
            return false;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Ranged
{
    /// <summary>War Arrow in flight: War Cleave 4 s (Warbow arrow: 10 s, ai[2] = 1).</summary>
    public class WarArrowProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Ammo/WarArrow";

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.WoodenArrowFriendly);
            AIType = ProjectileID.WoodenArrowFriendly;
            Projectile.width = Projectile.height = 10;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_ItemUse_WithAmmo use && use.Item.type == ModContent.ItemType<Items.Weapons.Ranged.Warbow>())
                Projectile.ai[2] = 1f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            target.AddBuff(ModContent.BuffType<WarCleave>(), Projectile.ai[2] == 1f ? 10 * 60 : 4 * 60);

        // The sprite points down: rotated in the direction of flight
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor),
                Projectile.velocity.ToRotation() - MathHelper.PiOver2, texture.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Magic
{
    /// <summary>War Staff grey energy ball (grey dust trail, no sprite on the wiki).</summary>
    public class WarStaffBall : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ShadowBeamFriendly;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 180;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            for (int i = 0; i < 2; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.Smoke, Projectile.velocity * 0.1f, 80, Color.LightGray, 1.3f);
                dust.noGravity = true;
            }
            Lighting.AddLight(Projectile.Center, 0.25f, 0.25f, 0.28f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<WarCleave>(), 10 * 60);

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 80, Color.LightGray);
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Rogue
{
    /// <summary>Thrown glaive: gravity, 4 hits at most; stealth strike: sticks in blocks (10 s or 4 hits).</summary>
    public class WarglaiveProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Rogue/Warglaive";

        private bool Stuck => Projectile.ai[0] == 1f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 4;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            if (Stuck)
            {
                Projectile.velocity = Vector2.Zero;
                return;
            }
            Projectile.rotation += 0.35f * Projectile.direction;
            Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.25f, 16f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!Projectile.Calamity().stealthStrike)
                return true;
            // Stuck: stays 10 s or up to 4 hits
            Projectile.ai[0] = 1f;
            Projectile.timeLeft = 10 * 60;
            Projectile.velocity = Vector2.Zero;
            Projectile.netUpdate = true;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<WarCleave>(), 5 * 60);
    }
}
