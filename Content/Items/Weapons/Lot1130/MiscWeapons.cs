using System;
using System.Collections.Generic;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod;
using CalamityMod.Buffs.StatBuffs;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

// Batch of 30/11 (continued): wiki weapons whose source does not exist yet (Cheat Sheet; TODO with them): Pandora, the
// Hypnotized Witch (Mambel-Jambo), the Snowman (Midas' Handshake, Hailstorm), the Wulfrum Megamechwyrm (Electrical
// Discharge), Purgatory Arbiter, Umbrus (Noxcalibur), XB-10 Nortazzo (Exo Dragonblade).

namespace CalamityFandom.Content.Items.Weapons.Lot1130
{
    /// <summary>
    /// Wiki: Mambel-Jambo.txt — spy weapon made of 4 assembled blades: it flies for a while then homes on an enemy, and
    /// 1 or 2 pieces come off in a random direction (50% of the damage): Iron Sword blade (pierces, Bleeding),
    /// sickle (homes, Armor Crunch), cobalt dagger blade (sticks and hurts for a while), gold pickaxe (Midas,
    /// Ichor). Stealth strike: all pieces come off right away and home.
    /// </summary>
    public class MambelJambo : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 60;
            Item.height = 64;
            Item.damage = 60;
            Item.crit = 8;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 4f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 20);
            Item.shoot = ModContent.ProjectileType<MambelJamboProj>();
            Item.shootSpeed = 9f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var proj = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (player.Calamity().StealthStrikeAvailable())
                proj.Calamity().stealthStrike = true;
            return false;
        }
    }

    /// <summary>
    /// Wiki: Midas_ Handshake.txt — coin submachine gun (like the Coin Gun: coin damage x3), very fast and
    /// inaccurate; 95% chance not to consume a coin; enemies hit get Midas (more coins on death)
    /// and drop a purely visual spray of coins; no modifier. Sold for 100,000 Chips by the Snowman (TODO).
    /// </summary>
    public class MidasHandshake : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 74;
            Item.height = 24;
            Item.damage = 0;
            Item.crit = 74;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 3;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item11;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(platinum: 50);
            Item.useAmmo = AmmoID.Coin;
            Item.shoot = ProjectileID.CopperCoin;
            Item.shootSpeed = 20f;
        }

        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextFloat() >= 0.95f;

        public override bool AllowPrefix(int pre) => false;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            damage *= 3;
            velocity = velocity.RotatedByRandom(MathHelper.ToRadians(9f));
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var coin = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            coin.GetGlobalProjectile<MidasCoin>().Midas = true;
            return false;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);
    }

    /// <summary>
    /// Wiki: Hailstorm.txt — snowball rifle that charges while fire is held: under 3 s, small fast
    /// ball (100); 3 to 7 s, medium ball (250, big recoil); over 7 s, large ball (500) that rolls on the ground and
    /// pierces 10 enemies. Sold by the Snowman (TODO).
    /// </summary>
    public class Hailstorm : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 40;
            Item.damage = 100;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.channel = true;
            Item.knockBack = 3f;
            Item.autoReuse = false;
            Item.UseSound = SoundID.Item11;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 20);
            Item.useAmmo = AmmoID.Snowball;
            Item.shoot = ModContent.ProjectileType<HailstormHoldout>();
            Item.shootSpeed = 20f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[ModContent.ProjectileType<HailstormHoldout>()] <= 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<HailstormHoldout>(), damage, knockback, player.whoAmI);
            return false;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-10f, 0f);
    }

    /// <summary>
    /// Wiki: Electrical Discharge.txt — flail that throws a spiked ball without gravity, through blocks; it
    /// comes back after a certain distance or 4 enemies; Withered 3 s (-20 defense, Calamity's WitherDebuff), Frostburn
    /// 3 s, Glacial State 1 s one time in three; the first 5 hits make a blood explosion (50%) and give
    /// Cosmic Freeze 5 s. Dropped by the Wulfrum Megamechwyrm (TODO).
    /// </summary>
    public class ElectricalDischarge : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 34;
            Item.damage = 400;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 0.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(gold: 28);
            Item.shoot = ModContent.ProjectileType<ElectricalDischargeBall>();
            Item.shootSpeed = 24f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;
    }

    /// <summary>
    /// Wiki: Noxcalibur.txt — upgrade of the Roxcalibur: each swing throws a nox boulder towards the cursor, affected by
    /// gravity, which bounces and rolls then disappears after 10 s. In the air, right click: dive; when touching a block or a
    /// boulder, entropic explosion (100,000 base damage, once every 30 s, sound when it is ready) and big
    /// bounce; enemies also make it bounce. Obtained by beating Umbrus with only the Unloxcalibur (Umbrus.cs).
    /// </summary>
    public class Noxcalibur : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 110;
            Item.height = 112;
            Item.damage = 20000;
            Item.crit = 8;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 44;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 20f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(platinum: 5, gold: 1, silver: 20);
            Item.shoot = ModContent.ProjectileType<NoxBoulder>();
            Item.shootSpeed = 10f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse != 2)
                return true;
            // Dive: only in the air
            if (player.velocity.Y != 0f && !player.mount.Active)
                player.GetModPlayer<NoxDivePlayer>().StartDive();
            return false;
        }
    }

    /// <summary>
    /// Wiki: Exo Dragonblade.txt — three-hit combo: upward slash, large downward slash, then thrust
    /// (150% damage); after the thrust the player dashes towards the blade in a flaming aura that explodes on contact with an
    /// enemy (120% damage) and gives 1/6 s of invincibility. Dropped by XB-10 Nortazzo (TODO).
    /// </summary>
    public class ExoDragonblade : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 158;
            Item.height = 197;
            Item.scale = 0.6f;
            Item.damage = 10500;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = false;
            Item.knockBack = 10f;
            Item.autoReuse = true;
            Item.UseSound = null;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<ExoDragonbladeSwing>();
            Item.shootSpeed = 1f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var combo = player.GetModPlayer<DragonbladePlayer>();
            int step = combo.NextStep();
            Projectile.NewProjectile(source, player.MountedCenter, velocity.SafeNormalize(Vector2.UnitX * player.direction), type, damage, knockback, player.whoAmI, step);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Lot1130
{
    /// <summary>Main blade of the Mambel-Jambo: flies 20 frames then homes on an enemy (600 px).</summary>
    public class MambelJamboProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/MambelJambo";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.scale = 0.7f;
        }

        public override void AI()
        {
            Projectile.rotation += 0.35f * Math.Sign(Projectile.velocity.X == 0f ? 1f : Projectile.velocity.X);
            bool stealth = Projectile.Calamity().stealthStrike;
            if (Projectile.localAI[0] == 0f && stealth)
            {
                Projectile.localAI[0] = 1f;
                BreakPieces(4, true);
            }
            if (++Projectile.ai[0] < 20f)
                return;
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                BreakPieces(Main.rand.Next(1, 3), false);
            }
            NPC target = Projectile.FindTargetWithinRange(600f);
            if (target != null)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 14f, 0.1f);
        }

        /// <summary>Detached pieces: different random kinds (all of them on a stealth strike).</summary>
        private void BreakPieces(int count, bool all)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            var kinds = new List<int> { 0, 1, 2, 3 };
            for (int i = 0; i < count && kinds.Count > 0; i++)
            {
                int kind = all ? kinds[0] : kinds[Main.rand.Next(kinds.Count)];
                kinds.Remove(kind);
                var piece = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(9f, 9f),
                    ModContent.ProjectileType<MambelPiece>(), Projectile.damage / 2, Projectile.knockBack / 2f, Projectile.owner, kind, all ? 1f : 0f);
                piece.DamageType = Projectile.DamageType;
            }
        }
    }

    /// <summary>
    /// Mambel-Jambo piece. ai[0]: 0 Iron Sword (pierces 3, Bleeding), 1 sickle (homes, Armor Crunch), 2 cobalt
    /// dagger (sticks and hurts for 3 s), 3 gold pickaxe (Midas, Ichor); ai[1] = 1: homes (stealth strike).
    /// </summary>
    public class MambelPiece : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.IronBroadsword;

        private static readonly int[] Sprites = { ItemID.IronBroadsword, ItemID.Sickle, ItemID.CobaltSword, ItemID.GoldPickaxe };

        private int Kind => (int)Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Kind == 0)
                Projectile.penetrate = 3;
            if (Kind == 2)
                Projectile.penetrate = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] > 0f)
            {
                // Stuck dagger
                NPC stuck = Main.npc[(int)Projectile.localAI[0] - 1];
                if (!stuck.active)
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.Center = stuck.Center + new Vector2(Projectile.localAI[1], Projectile.localAI[2]);
                Projectile.velocity = Vector2.Zero;
                return;
            }
            Projectile.rotation += 0.3f;
            if (Kind == 1 || Projectile.ai[1] == 1f)
            {
                NPC target = Projectile.FindTargetWithinRange(500f);
                if (target != null)
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 12f, 0.12f);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            switch (Kind)
            {
                case 0:
                    target.AddBuff(BuffID.Bleeding, 300);
                    break;
                case 1:
                    target.AddBuff(ModContent.BuffType<ArmorCrunch>(), 180);
                    break;
                case 2:
                    if (Projectile.localAI[0] == 0f)
                    {
                        Projectile.localAI[0] = target.whoAmI + 1;
                        Projectile.localAI[1] = (Projectile.Center.X - target.Center.X) * 0.5f;
                        Projectile.localAI[2] = (Projectile.Center.Y - target.Center.Y) * 0.5f;
                        Projectile.timeLeft = 180;
                        Projectile.localNPCHitCooldown = 20;
                    }
                    break;
                case 3:
                    target.AddBuff(BuffID.Midas, 300);
                    target.AddBuff(BuffID.Ichor, 300);
                    break;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int item = Sprites[Math.Clamp(Kind, 0, 3)];
            Main.instance.LoadItem(item);
            Texture2D texture = TextureAssets.Item[item].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, texture.Size() / 2f, 0.9f, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>Midas' Handshake coin: Midas and visual coin spray on impact.</summary>
    public class MidasCoin : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public bool Midas;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Midas)
                return;
            target.AddBuff(BuffID.Midas, 600);
            for (int i = 0; i < 6; i++)
                Dust.NewDustDirect(target.position, target.width, target.height, Main.rand.NextBool() ? DustID.GoldCoin : DustID.SilverCoin, 0f, -2f).velocity *= 1.5f;
        }
    }

    /// <summary>
    /// Hailstorm charge (invisible): while fire is held, counts the time; on release, fires the ball
    /// of the size reached. Stronger and stronger white dust at the muzzle.
    /// </summary>
    public class HailstormHoldout : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private const int Medium = 3 * 60;
        private const int Large = 7 * 60;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<Hailstorm>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.ai[0]++;
            Vector2 aim = Projectile.owner == Main.myPlayer ? (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX * owner.direction) : Projectile.velocity.SafeNormalize(Vector2.UnitX);
            if (Projectile.owner == Main.myPlayer && aim != Projectile.velocity.SafeNormalize(Vector2.Zero))
            {
                Projectile.velocity = aim;
                Projectile.netUpdate = true;
            }
            owner.ChangeDir(aim.X > 0f ? 1 : -1);
            owner.heldProj = Projectile.whoAmI;
            owner.itemTime = owner.itemAnimation = 2;
            owner.itemRotation = (float)Math.Atan2(aim.Y * owner.direction, aim.X * owner.direction);
            Projectile.Center = owner.MountedCenter;
            Vector2 muzzle = owner.MountedCenter + aim * 50f;
            int stage = Projectile.ai[0] >= Large ? 2 : Projectile.ai[0] >= Medium ? 1 : 0;
            if (Main.rand.NextBool(3 - stage))
                Dust.NewDustPerfect(muzzle + Main.rand.NextVector2Circular(6f + 6f * stage, 6f + 6f * stage), DustID.Snow, Vector2.Zero, 0, default, 1f + 0.4f * stage).noGravity = true;
            if (Projectile.ai[0] == Medium || Projectile.ai[0] == Large)
                SoundEngine.PlaySound(SoundID.Item30, muzzle);
            if (owner.channel)
            {
                Projectile.timeLeft = 2;
                return;
            }
            if (Projectile.owner == Main.myPlayer)
            {
                int type = stage switch { 2 => ModContent.ProjectileType<BigSnowball>(), 1 => ModContent.ProjectileType<MediumSnowball>(), _ => ModContent.ProjectileType<SmallSnowball>() };
                float speed = stage switch { 2 => 10f, 1 => 15f, _ => 20f };
                float damageMult = stage switch { 2 => 5f, 1 => 2.5f, _ => 1f };
                float knockback = stage switch { 2 => 60f, 1 => 25f, _ => 3f };
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), muzzle, aim * speed, type, (int)(Projectile.damage * damageMult), knockback, Projectile.owner);
                SoundEngine.PlaySound(SoundID.Item11, muzzle);
            }
            Projectile.Kill();
        }
    }

    /// <summary>Hailstorm snowball (small): slight arc, shatters.</summary>
    public class SmallSnowball : ModProjectile
    {
        protected virtual float Gravity => 0.12f;

        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/" + Name;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + Gravity, 16f);
            Projectile.rotation += 0.1f * Math.Sign(Projectile.velocity.X == 0f ? 1f : Projectile.velocity.X);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn, 120);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item51, Projectile.Center);
            for (int i = 0; i < 6 + Projectile.width / 6; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Snow);
        }
    }

    /// <summary>Medium ball: shorter range (stronger gravity).</summary>
    public class MediumSnowball : SmallSnowball
    {
        protected override float Gravity => 0.28f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 40;
        }
    }

    /// <summary>Large ball: rolls on the ground after the shot and pierces 10 enemies before shattering ([choix] 6 s at most).</summary>
    public class BigSnowball : SmallSnowball
    {
        protected override float Gravity => 0.3f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 80;
            Projectile.penetrate = 10;
            Projectile.timeLeft = 360;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // Rolls: keeps its horizontal speed on the ground, shatters against a wall
            if (Projectile.velocity.X != oldVelocity.X)
                return true;
            Projectile.velocity.Y = 0f;
            Projectile.velocity.X = oldVelocity.X == 0f ? 0f : Math.Sign(oldVelocity.X) * Math.Max(Math.Abs(oldVelocity.X), 7f);
            Projectile.rotation += Projectile.velocity.X / 40f;
            return false;
        }
    }

    /// <summary>
    /// Electrical Discharge ball: flies without gravity through blocks, comes back after 30 frames or 4 enemies, linked
    /// to the player by a chain.
    /// </summary>
    public class ElectricalDischargeBall : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/ElectricalDischargeFlail";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            owner.heldProj = Projectile.whoAmI;
            owner.itemTime = owner.itemAnimation = 2;
            Projectile.rotation += 0.4f;
            Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.9f);
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 0f, 0f, 100, default, 0.8f).noGravity = true;
            if (Projectile.ai[0] == 0f)
            {
                if (++Projectile.ai[1] >= 30f || Projectile.localAI[0] >= 4f)
                    Projectile.ai[0] = 1f;
                return;
            }
            Vector2 toOwner = owner.MountedCenter - Projectile.Center;
            if (toOwner.Length() < 24f)
            {
                Projectile.Kill();
                return;
            }
            Projectile.velocity = toOwner.SafeNormalize(Vector2.Zero) * 26f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.localAI[0]++;
            target.AddBuff(ModContent.BuffType<WitherDebuff>(), 180);
            target.AddBuff(BuffID.Frostburn, 180);
            if (Main.rand.NextBool(3))
                target.AddBuff(ModContent.BuffType<GlacialState>(), 60);
            Player owner = Main.player[Projectile.owner];
            // The first 5 hits of a throw: blood explosion (50%) and Cosmic Freeze
            if (Projectile.localAI[1]++ < 5f)
            {
                owner.AddBuff(ModContent.BuffType<CosmicFreeze>(), 300);
                if (Projectile.owner == Main.myPlayer)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<DischargeBloodBurst>(),
                        Projectile.damage / 2, 0f, Projectile.owner);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            Texture2D chain = TextureAssets.Chain.Value;
            Vector2 from = Projectile.Center;
            Vector2 to = owner.MountedCenter - from;
            float rotation = to.ToRotation() - MathHelper.PiOver2;
            int links = (int)(to.Length() / chain.Height);
            Vector2 step = to.SafeNormalize(Vector2.Zero) * chain.Height;
            for (int i = 1; i < links; i++)
            {
                Vector2 link = from + step * i;
                Main.EntitySpriteDraw(chain, link - Main.screenPosition, null, Lighting.GetColor(link.ToTileCoordinates()), rotation, chain.Size() / 2f, 1f, SpriteEffects.None, 0);
            }
            return true;
        }
    }

    /// <summary>Electrical Discharge blood explosion: 100 px, once per enemy.</summary>
    public class DischargeBloodBurst : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 100;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 6;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ != 0f)
                return;
            SoundEngine.PlaySound(SoundID.NPCDeath1, Projectile.Center);
            for (int i = 0; i < 25; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, 0f, 0f, 0, default, 1.6f).velocity *= 2f;
        }
    }

    /// <summary>Noxcalibur nox boulder: gravity, bounces then rolls, disappears after 10 s.</summary>
    public class NoxBoulder : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/NoxBoulder";

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 46;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 16f);
            Projectile.rotation += Projectile.velocity.X / 25f;
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0f, 0f, 100).noGravity = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.6f;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = Math.Abs(oldVelocity.Y) > 3f ? -oldVelocity.Y * 0.5f : 0f;
            Projectile.velocity.X *= 0.99f;
            return false;
        }
    }

    /// <summary>Noxcalibur entropic explosion (300 px, once per enemy).</summary>
    public class NoxExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 300;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 8;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ != 0f)
                return;
            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.5f, Volume = 1.3f }, Projectile.Center);
            for (int i = 0; i < 80; i++)
            {
                var dust = Dust.NewDustPerfect(Projectile.Center, i % 2 == 0 ? DustID.Shadowflame : DustID.PurpleTorch, Main.rand.NextVector2Circular(14f, 14f), 0, default, 2f);
                dust.noGravity = true;
            }
        }
    }

    /// <summary>Noxcalibur dive: fast fall, bounce on a block, an enemy or a nox boulder; explosion every 30 s.</summary>
    public class NoxDivePlayer : ModPlayer
    {
        public const int ExplosionCooldown = 30 * 60;

        private bool diving;
        private int cooldown;

        public void StartDive()
        {
            diving = true;
            Player.velocity.Y = Math.Max(Player.velocity.Y, 18f);
        }

        public override void PostUpdate()
        {
            if (cooldown > 0 && --cooldown == 0 && Player.whoAmI == Main.myPlayer)
                SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);
            if (!diving)
                return;
            if (Player.dead || Player.mount.Active || Player.HeldItem.type != ModContent.ItemType<Noxcalibur>())
            {
                diving = false;
                return;
            }
            Player.velocity.Y = Math.Max(Player.velocity.Y, 18f);
            Player.maxFallSpeed = 20f;
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Shadowflame, 0f, -3f).noGravity = true;
            Rectangle feet = new((int)Player.position.X, (int)Player.Bottom.Y - 4, Player.width, 24);
            bool onBoulder = false;
            foreach (var projectile in Main.ActiveProjectiles)
            {
                if (projectile.type == ModContent.ProjectileType<NoxBoulder>() && projectile.owner == Player.whoAmI && projectile.Hitbox.Intersects(feet))
                {
                    onBoulder = true;
                    break;
                }
            }
            bool onEnemy = false;
            foreach (var npc in Main.ActiveNPCs)
            {
                if (!npc.friendly && npc.lifeMax > 5 && npc.Hitbox.Intersects(feet))
                {
                    onEnemy = true;
                    break;
                }
            }
            bool onGround = Collision.SolidCollision(Player.BottomLeft, Player.width, 8) || Player.velocity.Y == 0f;
            if (!onBoulder && !onEnemy && !onGround)
                return;
            diving = false;
            // Bounce, much higher with the explosion (blocks and boulders only)
            bool explode = (onGround || onBoulder) && cooldown <= 0;
            Player.velocity.Y = explode ? -16f : -11f;
            if (explode && Player.whoAmI == Main.myPlayer)
            {
                cooldown = ExplosionCooldown;
                int damage = (int)Player.GetTotalDamage(DamageClass.Melee).ApplyTo(100000);
                Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), Player.Bottom, Vector2.Zero, ModContent.ProjectileType<NoxExplosion>(),
                    damage, 12f, Player.whoAmI);
            }
        }
    }

    /// <summary>Exo Dragonblade combo: 0 rising slash, 1 large falling slash, 2 thrust; reset to 0 after 1.5 s without a swing.</summary>
    public class DragonbladePlayer : ModPlayer
    {
        private int step;
        private int idle;
        public int DashTime;
        public Vector2 DashVelocity;

        public int NextStep()
        {
            int current = idle > 90 ? 0 : step;
            step = (current + 1) % 3;
            idle = 0;
            return current;
        }

        public override void PostUpdate()
        {
            idle++;
            if (DashTime <= 0)
                return;
            DashTime--;
            Player.velocity = DashVelocity;
            Player.maxFallSpeed = 40f;
            // Flaming aura: explosion (120%) on the first enemy hit, 1/6 s of invincibility
            for (int i = 0; i < 3; i++)
                Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Torch, 0f, 0f, 100, default, 2f).noGravity = true;
            Lighting.AddLight(Player.Center, 1f, 0.5f, 0.1f);
            if (Player.whoAmI != Main.myPlayer)
                return;
            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.friendly || npc.dontTakeDamage || npc.lifeMax <= 5 || !npc.Hitbox.Intersects(Player.Hitbox))
                    continue;
                int damage = (int)(Player.GetWeaponDamage(Player.HeldItem) * 1.2f);
                Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), npc.Center, Vector2.Zero, ModContent.ProjectileType<DragonbladeExplosion>(),
                    damage, 10f, Player.whoAmI);
                Player.GiveUniversalIFrames(10);
                DashTime = 0;
                Player.velocity *= 0.3f;
                break;
            }
        }
    }

    /// <summary>
    /// Exo Dragonblade swing: the blade turns around the player (ai[0] = 0 rising, 1 falling and wider) or goes into a
    /// thrust (2: 150% damage, then the player dashes towards the blade). Collision along the blade.
    /// </summary>
    public class ExoDragonbladeSwing : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/ExoDragonblade";

        private const int SwingTime = 24;
        private const float BladeLength = 150f;

        private int Step => (int)Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.timeLeft = SwingTime;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        private float Progress => 1f - Projectile.timeLeft / (float)SwingTime;

        /// <summary>Blade angle: 160° arc (rising), 220° (falling), fixed for the thrust.</summary>
        private float BladeAngle(Player owner)
        {
            float aim = Projectile.velocity.ToRotation();
            float eased = 1f - (float)Math.Pow(1f - Progress, 3);
            return Step switch
            {
                0 => aim + owner.direction * MathHelper.ToRadians(MathHelper.Lerp(80f, -80f, eased)),
                1 => aim + owner.direction * MathHelper.ToRadians(MathHelper.Lerp(-110f, 110f, eased)),
                _ => aim,
            };
        }

        private float Reach => Step == 2 ? MathHelper.Lerp(0.6f, 1.25f, (float)Math.Sin(Progress * MathHelper.Pi)) : 1f;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                SoundEngine.PlaySound(Step == 2 ? SoundID.Item74 : SoundID.Item71, owner.Center);
                if (Step == 1)
                    Projectile.scale = 1.25f;
            }
            owner.ChangeDir(Projectile.velocity.X > 0f ? 1 : -1);
            owner.heldProj = Projectile.whoAmI;
            owner.itemTime = owner.itemAnimation = 2;
            float angle = BladeAngle(owner);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, angle - MathHelper.PiOver2);
            Projectile.Center = owner.MountedCenter;
            Projectile.rotation = angle;
            Vector2 tip = owner.MountedCenter + angle.ToRotationVector2() * BladeLength * Projectile.scale * Reach;
            Dust.NewDustPerfect(tip, DustID.Torch, Vector2.Zero, 0, default, 1.6f).noGravity = true;
            Lighting.AddLight(tip, 1f, 0.6f, 0.2f);
            // End of the thrust: the player dashes towards the blade
            if (Step == 2 && Projectile.timeLeft == 1 && Projectile.owner == Main.myPlayer)
            {
                var dash = owner.GetModPlayer<DragonbladePlayer>();
                dash.DashVelocity = Projectile.velocity.SafeNormalize(Vector2.UnitX * owner.direction) * 22f;
                dash.DashTime = 14;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Step == 2)
                modifiers.SourceDamage *= 1.5f;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Player owner = Main.player[Projectile.owner];
            float point = 0f;
            Vector2 tip = owner.MountedCenter + BladeAngle(owner).ToRotationVector2() * BladeLength * Projectile.scale * Reach;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), owner.MountedCenter, tip, 30f, ref point);
        }

        /// <summary>Item sprite (tip at the top right), handle on the player, at 0.75.</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            float angle = BladeAngle(owner);
            float scale = BladeLength * Projectile.scale * Reach / texture.Size().Length();
            Vector2 origin = new(0f, texture.Height);
            Main.EntitySpriteDraw(texture, owner.MountedCenter - Main.screenPosition, null, Color.Lerp(lightColor, Color.White, 0.5f),
                angle + MathHelper.PiOver4, origin, scale * 1.4f, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>Exo Dragonblade aura explosion (200 px).</summary>
    public class DragonbladeExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 200;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 6;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ != 0f)
                return;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 50; i++)
            {
                var dust = Dust.NewDustPerfect(Projectile.Center, i % 3 == 0 ? DustID.Torch : DustID.SolarFlare, Main.rand.NextVector2Circular(10f, 10f), 0, default, 2f);
                dust.noGravity = true;
            }
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Lot1130
{
    using System.Linq;
    using global::CalamityFandom.Common.Debug;

    public class Lot1130Checks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                int spear = ModContent.ItemType<Legacy.Items.Weapons.Melee.RedtideSpear>();
                t.Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == spear && !r.Disabled), "recette de la Redtide Spear (4 Sea Remains)");
                foreach (int type in new[] { ModContent.ItemType<GelWand>(), ModContent.ItemType<PearlGloves>(), ModContent.ItemType<RedUmbrella>(),
                    ModContent.ItemType<SlimeGunEX>(), ModContent.ItemType<TinyPlanet>(), ModContent.ItemType<MambelJambo>(), ModContent.ItemType<MidasHandshake>(),
                    ModContent.ItemType<Hailstorm>(), ModContent.ItemType<ElectricalDischarge>(), ModContent.ItemType<Noxcalibur>(), ModContent.ItemType<ExoDragonblade>() })
                    t.Expect(ContentSamples.ItemsByType[type].damage >= 0 && !string.IsNullOrEmpty(Lang.GetItemNameValue(type)), $"objet {Lang.GetItemNameValue(type)} chargé");
                t.Expect(Language.GetTextValue("Mods.CalamityFandom.Items.GelWand.PostSCal").StartsWith("Summons"), "infobulle après Supreme Calamitas de la Gel Wand");
            });
        }
    }
}
