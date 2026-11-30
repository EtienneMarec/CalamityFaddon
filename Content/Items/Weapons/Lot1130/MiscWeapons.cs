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

// Lot du 30/11 (suite) : armes du wiki dont la source n'existe pas encore (Cheat Sheet ; TODO avec elles) : Pandora, the
// Hypnotized Witch (Mambel-Jambo), le Snowman (Midas' Handshake, Hailstorm), le Wulfrum Megamechwyrm (Electrical
// Discharge), Purgatory Arbiter, Umbrus (Noxcalibur), XB-10 Nortazzo (Exo Dragonblade).

namespace CalamityFandom.Content.Items.Weapons.Lot1130
{
    /// <summary>
    /// Wiki : Mambel-Jambo.txt — arme de spy faite de 4 lames assemblées : elle file un moment puis cherche un ennemi, et
    /// 1 ou 2 pièces se détachent dans une direction au hasard (50 % des dégâts) : lame d'Iron Sword (traverse, Bleeding),
    /// faucille (cherche, Armor Crunch), lame de dague en cobalt (se plante et blesse un moment), pioche en or (Midas,
    /// Ichor). Frappe furtive : toutes les pièces se détachent tout de suite et cherchent.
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
    /// Wiki : Midas_ Handshake.txt — mitraillette à pièces (comme le Coin Gun : dégâts de la pièce x3), très rapide et
    /// imprécise ; 95 % de chances de ne pas consommer de pièce ; les ennemis touchés ont Midas (plus de pièces à leur mort)
    /// et lâchent une gerbe de pièces purement visuelle ; pas de modificateur. Vendue 100 000 Chips par le Snowman (TODO).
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
    /// Wiki : Hailstorm.txt — fusil à boules de neige qui se charge en maintenant le tir : moins de 3 s, petite boule
    /// rapide (100) ; 3 à 7 s, boule moyenne (250, gros recul) ; plus de 7 s, grosse boule (500) qui roule au sol et
    /// traverse 10 ennemis. Vendu par le Snowman (TODO).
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
    /// Wiki : Electrical Discharge.txt — fléau qui lance une boule à pointes sans gravité, à travers les blocs ; elle
    /// revient après une certaine distance ou 4 ennemis ; Withered 3 s (-20 défense, WitherDebuff de Calamity), Frostburn
    /// 3 s, Glacial State 1 s une fois sur trois ; les 5 premiers coups font une explosion de sang (50 %) et donnent
    /// Cosmic Freeze 5 s. Lâché par le Wulfrum Megamechwyrm (TODO).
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
    /// Wiki : Noxcalibur.txt — amélioration de la Roxcalibur : chaque coup lance vers le curseur un rocher de nox soumis à la
    /// gravité, qui rebondit et roule puis disparaît après 10 s. En l'air, clic droit : plongée ; en touchant un bloc ou un
    /// rocher, explosion entropique (100 000 dégâts de base, une fois toutes les 30 s, son quand elle est prête) et grand
    /// rebond ; les ennemis font aussi rebondir. Obtenue en battant Umbrus avec la seule Unloxcalibur (TODO).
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
            // Plongée : seulement en l'air
            if (player.velocity.Y != 0f && !player.mount.Active)
                player.GetModPlayer<NoxDivePlayer>().StartDive();
            return false;
        }
    }

    /// <summary>
    /// Wiki : Exo Dragonblade.txt — combo de trois coups : entaille vers le haut, grande entaille vers le bas, puis estoc
    /// (150 % des dégâts) ; après l'estoc le joueur fonce vers la lame dans une aura enflammée qui explose au contact d'un
    /// ennemi (120 % des dégâts) et donne 1/6 s d'invincibilité. Lâchée par XB-10 Nortazzo (TODO).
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
    /// <summary>Lame principale de la Mambel-Jambo : file 20 images puis cherche un ennemi (600 px).</summary>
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
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 14f, 0.1f);
        }

        /// <summary>Pièces détachées : kinds différents au hasard (toutes en frappe furtive).</summary>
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
    /// Pièce de la Mambel-Jambo. ai[0] : 0 Iron Sword (traverse 3, Bleeding), 1 faucille (cherche, Armor Crunch), 2 dague
    /// en cobalt (se plante et blesse 3 s), 3 pioche en or (Midas, Ichor) ; ai[1] = 1 : cherche (frappe furtive).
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
                // Dague plantée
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
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 12f, 0.12f);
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

    /// <summary>Pièce de la Midas' Handshake : Midas et gerbe de pièces visuelle à l'impact.</summary>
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
    /// Charge de la Hailstorm (invisible) : tant que le tir est maintenu, compte le temps ; au relâchement, tire la boule
    /// de la taille atteinte. Poussière blanche de plus en plus forte au bout du canon.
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

    /// <summary>Boule de neige de la Hailstorm (petite) : arc léger, se brise.</summary>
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

    /// <summary>Boule moyenne : portée plus courte (gravité plus forte).</summary>
    public class MediumSnowball : SmallSnowball
    {
        protected override float Gravity => 0.28f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 40;
        }
    }

    /// <summary>Grosse boule : roule au sol après le tir et traverse 10 ennemis avant de se briser ([choix] 6 s au plus).</summary>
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
            // Roule : garde sa vitesse horizontale au sol, se brise contre un mur
            if (Projectile.velocity.X != oldVelocity.X)
                return true;
            Projectile.velocity.Y = 0f;
            Projectile.velocity.X = oldVelocity.X == 0f ? 0f : Math.Sign(oldVelocity.X) * Math.Max(Math.Abs(oldVelocity.X), 7f);
            Projectile.rotation += Projectile.velocity.X / 40f;
            return false;
        }
    }

    /// <summary>
    /// Boule de l'Electrical Discharge : file sans gravité à travers les blocs, revient après 30 images ou 4 ennemis, reliée
    /// au joueur par une chaîne.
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
            // Les 5 premiers coups d'un lancer : explosion de sang (50 %) et Cosmic Freeze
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

    /// <summary>Explosion de sang de l'Electrical Discharge : 100 px, une fois par ennemi.</summary>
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

    /// <summary>Rocher de nox de la Noxcalibur : gravité, rebondit puis roule, disparaît après 10 s.</summary>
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

    /// <summary>Explosion entropique de la Noxcalibur (300 px, une fois par ennemi).</summary>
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

    /// <summary>Plongée de la Noxcalibur : chute rapide, rebond sur un bloc, un ennemi ou un rocher de nox ; explosion toutes les 30 s.</summary>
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
            // Rebond, bien plus haut avec l'explosion (blocs et rochers seulement)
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

    /// <summary>Combo de l'Exo Dragonblade : 0 entaille montante, 1 grande entaille descendante, 2 estoc ; remis à 0 après 1,5 s sans coup.</summary>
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
            // Aura enflammée : explosion (120 %) au premier ennemi touché, 1/6 s d'invincibilité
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
    /// Coup de l'Exo Dragonblade : la lame tourne autour du joueur (ai[0] = 0 montante, 1 descendante plus large) ou part en
    /// estoc (2 : 150 % des dégâts, puis le joueur fonce vers la lame). Collision le long de la lame.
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

        /// <summary>Angle de la lame : arc de 160° (montant), 220° (descendant), fixe pour l'estoc.</summary>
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
            // Fin de l'estoc : le joueur fonce vers la lame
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

        /// <summary>Sprite de l'objet (pointe en haut à droite), poignée sur le joueur, à 0,75.</summary>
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

    /// <summary>Explosion de l'aura de l'Exo Dragonblade (200 px).</summary>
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
