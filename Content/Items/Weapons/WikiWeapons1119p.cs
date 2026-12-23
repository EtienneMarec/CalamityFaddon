using System;
using CalamityFandom.Content.Projectiles.Weapons1119p;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

// Batch T (19/11): wiki items craftable at the first stages of the Aquatic Hypercomputer (wiki recipes).

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Microhavoc.txt — flamethrower: Brimstone Flames beam (4 s) that pierces enemies and goes through 2 blocks;
    /// the fire rate does not depend on modifiers. Upgrade of the Spark Spreader. [choix] Uses gel like
    /// Terraria's flamethrowers.
    /// </summary>
    public class Microhavoc : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 40;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 6;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item34;
            Item.width = 56;
            Item.height = 24;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 1);
            Item.shoot = ModContent.ProjectileType<BrimstoneBeam>();
            Item.shootSpeed = 11f;
            Item.useAmmo = AmmoID.Gel;
        }

        public override float UseSpeedMultiplier(Player player) => 1f;

        public override bool CanConsumeAmmo(Item ammo, Player player) => player.itemAnimation >= player.itemAnimationMax - 1;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) =>
            type = ModContent.ProjectileType<BrimstoneBeam>();
    }

    /// <summary>Wiki: Frightshooter.txt — bursts of 3 very fast darts that inflict Brimstone Flames (3 s).</summary>
    public class Frightshooter : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 50;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 4;
            Item.useAnimation = 12;
            Item.reuseDelay = 12;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item98;
            Item.width = 60;
            Item.height = 30;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 5);
            Item.shoot = ProjectileID.PoisonDartBlowgun;
            Item.shootSpeed = 40f;
            Item.useAmmo = AmmoID.Dart;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int p = Projectile.NewProjectile(source, position, velocity * 0.5f, type, damage, knockback, player.whoAmI);
            if (Main.projectile.IndexInRange(p))
            {
                Main.projectile[p].extraUpdates += 1;
                Main.projectile[p].GetGlobalProjectile<BrimstoneShot>().Active = true;
            }
            return false;
        }
    }

    /// <summary>Shots that inflict Brimstone Flames 3 s (Frightshooter).</summary>
    public class BrimstoneShot : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool Active;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Active)
                target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180);
        }
    }

    /// <summary>
    /// Wiki: Crystallic Coin Gun.txt — fires coins that explode into crystal shards (20 damage each, always);
    /// page table: copper 40 / explosion 10 / 0 shards, silver 60 / 15 / 2, gold 100 / 25 / 5, platinum 200 / 50 / 10;
    /// Frostburn 5 s (silver), 10 s (gold, platinum).
    /// </summary>
    public class CrystallicCoinGun : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 20;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item11;
            Item.width = 72;
            Item.height = 32;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 5);
            Item.shoot = ProjectileID.CopperCoin;
            Item.shootSpeed = 24f;
            Item.useAmmo = AmmoID.Coin;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int tier = type switch
            {
                ProjectileID.SilverCoin => 1,
                ProjectileID.GoldCoin => 2,
                ProjectileID.PlatinumCoin => 3,
                _ => 0,
            };
            int coinDamage = (int)player.GetTotalDamage(DamageClass.Ranged).ApplyTo(new[] { 40, 60, 100, 200 }[tier]);
            int p = Projectile.NewProjectile(source, position, velocity, type, coinDamage, knockback, player.whoAmI);
            if (Main.projectile.IndexInRange(p))
                Main.projectile[p].GetGlobalProjectile<CrystallicCoin>().Tier = tier + 1;
            return false;
        }
    }

    /// <summary>Crystallic Coin Gun coin (Tier 1 to 4): explosion and shards when vanishing, Frostburn depending on the coin.</summary>
    public class CrystallicCoin : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public int Tier;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Tier >= 2)
                target.AddBuff(BuffID.Frostburn, Tier == 2 ? 300 : 600);
        }

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            if (Tier <= 0 || projectile.owner != Main.myPlayer)
                return;
            Player owner = Main.player[projectile.owner];
            int explosion = (int)owner.GetTotalDamage(DamageClass.Ranged).ApplyTo(new[] { 10, 15, 25, 50 }[Tier - 1]);
            Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, Vector2.Zero, ModContent.ProjectileType<CoinBurst>(), explosion, 0f, projectile.owner);
            int shards = new[] { 0, 2, 5, 10 }[Tier - 1];
            for (int i = 0; i < shards; i++)
                Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, Main.rand.NextVector2CircularEdge(8f, 8f), ModContent.ProjectileType<CoinCrystal>(), 20, 0f, projectile.owner);
        }
    }
}

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Landscapist Mobilite Fragment.txt — 25-block dash that sows leaves (Plague 1 s), only while touching a
    /// block and out of liquids. [choix] Double tap left/right; 1 s cooldown; 6 leaves at 30 damage.
    /// </summary>
    public class LandscapistMobiliteFragment : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<MobiliteDashPlayer>().Land = true;
    }

    /// <summary>
    /// Wiki: Seascapist Mobilite Fragment.txt — 25-block dash that creates waves (Suffocation 2 s), only when fully
    /// underwater. [choix] Like the Landscapist.
    /// </summary>
    public class SeascapistMobiliteFragment : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<MobiliteDashPlayer>().Sea = true;
    }

    /// <summary>Mobilite Fragment dashes: double tap left or right, 25 blocks in 20 frames.</summary>
    public class MobiliteDashPlayer : ModPlayer
    {
        public bool Land, Sea;
        private int cooldown, dashing, dir;

        public override void ResetEffects()
        {
            Land = Sea = false;
        }

        public override void PreUpdateMovement()
        {
            if (cooldown > 0)
                cooldown--;
            if (dashing > 0)
            {
                dashing--;
                Player.velocity.X = dir * 20f;
                Player.velocity.Y *= 0.5f;
                if (Player.whoAmI == Main.myPlayer && dashing % 4 == 0)
                    Projectile.NewProjectile(Player.GetSource_Misc("MobiliteDash"), Player.Center, new Vector2(-dir * 2f, -1f), ModContent.ProjectileType<MobiliteTrail>(), 30, 0f, Player.whoAmI, Sea ? 1f : 0f);
                return;
            }
            if (cooldown > 0 || Player.whoAmI != Main.myPlayer || !(Land || Sea))
                return;
            int tap = Player.controlRight && Player.releaseRight && Player.doubleTapCardinalTimer[2] < 15 ? 1
                : Player.controlLeft && Player.releaseLeft && Player.doubleTapCardinalTimer[3] < 15 ? -1 : 0;
            if (tap == 0)
                return;
            bool underwater = Collision.DrownCollision(Player.position, Player.width, Player.height, Player.gravDir);
            bool onGround = Player.velocity.Y == 0f && !Player.wet;
            if (!(Land && onGround) && !(Sea && underwater))
                return;
            dir = tap;
            dashing = 20;
            cooldown = 80;
            SoundEngine.PlaySound(SoundID.Item24, Player.Center);
        }
    }

    /// <summary>
    /// Wiki: Shatterspectre Tracers.txt — 10 defense, +2 HP/s, +10% speed, very fast running (30 mph), all
    /// attacks inflict Crush Depth, a fairy fires homing petals. Upgrade of the Fairy Boots and the Hellfire
    /// Treads. [choix] Crush Depth 2 s; fairy: 40 damage every 1.5 s, of the best class, without crit.
    /// Water and ice debuffs deal 50% more. No fall damage.
    /// </summary>
    public class ShatterspectreTracers : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 40;
            Item.accessory = true;
            Item.defense = 10;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 20);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.lifeRegen += 4;
            player.moveSpeed += 0.1f;
            player.accRunSpeed = Math.Max(player.accRunSpeed, 6f);
            player.noFallDmg = true;
            player.Calamity().WaterDebuffMultiplier += 0.5f;
            player.Calamity().ColdDebuffMultiplier += 0.5f;
            player.GetModPlayer<ShatterspectrePlayer>().Equipped = true;
            if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[ModContent.ProjectileType<SpectreFairy>()] < 1)
                Projectile.NewProjectile(player.GetSource_Accessory(Item), player.Center, Vector2.Zero, ModContent.ProjectileType<SpectreFairy>(), 40, 0f, player.whoAmI);
        }
    }

    public class ShatterspectrePlayer : ModPlayer
    {
        public bool Equipped;

        public override void ResetEffects() => Equipped = false;

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Equipped)
                target.AddBuff(ModContent.BuffType<CrushDepth>(), 120);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Equipped)
                target.AddBuff(ModContent.BuffType<CrushDepth>(), 120);
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Weapons1119p
{
    /// <summary>Microhavoc Brimstone Flames beam: pierces enemies, goes through 2 blocks.</summary>
    public class BrimstoneBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private int tilesCrossed;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Point t = Projectile.Center.ToTileCoordinates();
            if (WorldGen.InWorld(t.X, t.Y) && WorldGen.SolidTile(t.X, t.Y) && Projectile.localAI[0] != t.X * 10000 + t.Y)
            {
                Projectile.localAI[0] = t.X * 10000 + t.Y;
                if (++tilesCrossed > 2)
                {
                    Projectile.Kill();
                    return;
                }
            }
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.RedTorch, Projectile.velocity * 0.1f, 100, default, 1.6f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 240);
    }

    /// <summary>Crystallic Coin Gun coin explosion.</summary>
    public class CoinBurst : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (!Main.dedServ)
                for (int i = 0; i < 10; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch, 0f, 0f, 100, default, 1.3f).velocity *= 1.5f;
        }
    }

    /// <summary>Coin crystal shard: 20 damage, always.</summary>
    public class CoinCrystal : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CrystalShard;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
    }

    /// <summary>Mobilite Fragments trail: ai[0] = 0 leaves (Plague 1 s), 1 wave (Suffocation 2 s).</summary>
    public class MobiliteTrail : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 40;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.95f;
            if (!Main.dedServ)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Projectile.ai[0] == 1f ? DustID.Water : DustID.GrassBlades, 0f, 0f, 100, default, 1.2f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == 1f)
                target.AddBuff(BuffID.Suffocation, 120);
            else
                target.AddBuff(ModContent.BuffType<Plague>(), 60);
        }
    }

    /// <summary>Shatterspectre Tracers fairy: follows the player, fires a homing petal every 40 frames.</summary>
    public class SpectreFairy : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FairyQueenMagicItemShot;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !owner.GetModPlayer<Items.Accessories.ShatterspectrePlayer>().Equipped)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.Center = Vector2.Lerp(Projectile.Center, owner.Center + new Vector2(-owner.direction * 30f, -40f + 6f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f)), 0.2f);
            if (!Main.dedServ && Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.PinkFairy, Vector2.Zero, 100, default, 0.8f).noGravity = true;
            NPC target = Projectile.Center.ClosestNPCAt(600f);
            if (target != null && Projectile.owner == Main.myPlayer && ++Projectile.ai[0] % 90f == 0f)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 10f, ModContent.ProjectileType<FairyPetal>(), (int)owner.GetBestClassDamage().ApplyTo(Projectile.damage), 0f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>Fairy's homing petal.</summary>
    public class FairyPetal : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DisableCrit();

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 600f, 10f, 15f);
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, Vector2.Zero, 100, default, 1.1f).noGravity = true;
        }
    }
}
