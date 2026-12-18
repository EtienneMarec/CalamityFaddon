using System;
using CalamityFandom.Content.Projectiles.Weapons1119i;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Batch L (19/11): wiki weapons that are recipe ingredients (addon pages included, decisions section 11).
// Sprites and values from the pages, recipes from the wiki (WikiRecipes).

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Onyx Gunblade.txt — sword that also deals ranged damage: with bullets, each swing fires an onyx shot
    /// (like the Onyx Blaster) and 2 to 7 bullets in a fan; without bullets, nothing more.
    /// [choix] Bullets are not consumed (the page doesn't say); ranged shots at the player's "ranged" rate.
    /// </summary>
    public class OnyxGunblade : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 25;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 60;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 80);
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 6f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Item bullet = player.ChooseAmmo(ContentSamples.ItemsByType[ItemID.Minishark]);
            if (bullet == null || bullet.IsAir)
                return false;
            int ranged = (int)player.GetTotalDamage(DamageClass.Ranged).ApplyTo(Item.OriginalDamage + bullet.damage);
            Vector2 aim = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX * player.direction) * 10f;
            Projectile.NewProjectile(source, player.Center, aim, ProjectileID.BlackBolt, (int)(ranged * 1.45f), knockback * 2f, player.whoAmI);
            int shot = bullet.shoot > ProjectileID.None ? bullet.shoot : ProjectileID.Bullet;
            for (int i = 0; i < Main.rand.Next(2, 8); i++)
                Projectile.NewProjectile(source, player.Center, aim.RotatedByRandom(0.25f) * Main.rand.NextFloat(0.9f, 1.4f), shot, ranged, knockback, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>Wiki: Onyx Staff.txt — three black bolts that make small explosions on blocks and enemies.</summary>
    public class OnyxStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 25;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 3;
            Item.useTime = Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item43;
            Item.width = 42;
            Item.height = 40;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(silver: 80);
            Item.shoot = ModContent.ProjectileType<OnyxBolt>();
            Item.shootSpeed = 14f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -1; i <= 1; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(0.12f * i), type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Thunder Bolt.txt — lightning ball in a straight line, without gravity, faint light: 4 enemies or 4 bounces off
    /// walls; Electrified 3 s.
    /// </summary>
    public class ThunderBolt : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 54;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 12;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item21;
            Item.width = 34;
            Item.height = 42;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(silver: 90);
            Item.shoot = ModContent.ProjectileType<BoltBall>();
            Item.shootSpeed = 7.5f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, (int)BoltBall.Kind.Thunder);
            return false;
        }
    }

    /// <summary>Wiki: Aero Bolt.txt — slow air ball in a straight line, without gravity: 3 enemies or 3 bounces off walls.</summary>
    public class AeroBolt : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 35;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 12;
            Item.useTime = Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item21;
            Item.width = 42;
            Item.height = 44;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 2, silver: 40);
            Item.shoot = ModContent.ProjectileType<BoltBall>();
            Item.shootSpeed = 5.5f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, (int)BoltBall.Kind.Aero);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Plasmaflash Bolt.txt — fast plasma ball in a straight line, without gravity, glowing, goes through 10 enemies;
    /// Electrified 10 s. Upgrade of the Thunder Bolt and the Aero Bolt.
    /// </summary>
    public class PlasmaflashBolt : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 45;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 13;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item21;
            Item.width = 48;
            Item.height = 44;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 2, silver: 40);
            Item.shoot = ModContent.ProjectileType<BoltBall>();
            Item.shootSpeed = 6.5f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity * 2f, type, damage, knockback, player.whoAmI, (int)BoltBall.Kind.Plasma);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Rose Bow.txt — fast stream of arrows in a small random fan; Wooden Arrows become energy
    /// arrows that slash the enemy hit 3 times (30% each); Venom 1 to 8 s.
    /// </summary>
    public class RoseBow : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 98;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 6;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item5;
            Item.width = 54;
            Item.height = 114;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 28);
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 23f;
            Item.useAmmo = AmmoID.Arrow;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity = velocity.RotatedByRandom(0.06f);
            if (type == ProjectileID.WoodenArrowFriendly)
                type = ModContent.ProjectileType<RoseArrow>();
        }
    }

    /// <summary>
    /// Wiki: Pumplerfaust.txt — hold: a white pumpkin swells at the end of the barrel (5 s, then it lights up);
    /// release: it flies towards the cursor and explodes on contact; full, huge explosion and a hurting mist; otherwise,
    /// much smaller explosion without mist. [choix] Explosion from 60 to 160 px, 5 s mist at 30%.
    /// </summary>
    public class Pumplerfaust : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 102;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 42;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.channel = true;
            Item.knockBack = 5f;
            Item.autoReuse = true;
            Item.width = 100;
            Item.height = 36;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 1);
            Item.shoot = ModContent.ProjectileType<WhitePumpkin>();
            Item.shootSpeed = 17f;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-20f, 0f);

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;
    }

    /// <summary>
    /// Wiki: Gourdler.txt — hold: charges up to 8 gourd grenades (the barrel grows); release: fires them all,
    /// affected by gravity, they explode on contact with an enemy into a spray of thorns. [choix] One more grenade every
    /// 36 frames (the "use" value), 6 thorns at 30%.
    /// </summary>
    public class Gourdler : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 86;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 36;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.channel = true;
            Item.knockBack = 3f;
            Item.autoReuse = true;
            Item.width = 54;
            Item.height = 30;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(silver: 80);
            Item.shoot = ModContent.ProjectileType<GourdlerHoldout>();
            Item.shootSpeed = 15f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;
    }
}

namespace CalamityFandom.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// Wiki: Celestial Nuke.txt — pocket bomb that explodes on contact and leaves a big starry aura (55%), God Slayer
    /// embers (40%, Embers of Duality 5 s) and celestial bolts (80%); stealth strike: deadlier.
    /// [choix] 300 px aura for 3 s; 8 embers, 4 homing bolts; "Embers of Duality" = Calamity's God Slayer Inferno;
    /// stealth strike: everything x1.5 and twice as many embers and bolts.
    /// </summary>
    public class CelestialNuke : RogueWeapon
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 175;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 65;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 3f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 44;
            Item.height = 26;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 10);
            Item.shoot = ModContent.ProjectileType<CelestialNukeProj>();
            Item.shootSpeed = 13f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = player.Calamity().StealthStrikeAvailable();
            int p = Projectile.NewProjectile(source, position, velocity, type, stealth ? (int)(damage * 1.5f) : damage, knockback, player.whoAmI);
            if (stealth && Main.projectile.IndexInRange(p))
                Main.projectile[p].Calamity().stealthStrike = true;
            return false;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Weapons1119i
{
    /// <summary>Onyx Staff onyx bolt: small explosion (60 px, half damage) on a block or an enemy.</summary>
    public class OnyxBolt : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BlackBolt;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 1f).noGravity = true;
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.3f }, Projectile.Center);
            Projectile.ExpandHitboxBy(60);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.damage /= 2;
            Projectile.Damage();
            if (!Main.dedServ)
                for (int i = 0; i < 10; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0f, 0f, 100, default, 1.3f).velocity *= 1.5f;
        }
    }

    /// <summary>Tome ball: ai[0] = Kind. Thunder: 4 enemies / 4 bounces, Electrified 3 s; Aero: 3 / 3; Plasma: 10 enemies, Electrified 10 s.</summary>
    public class BoltBall : ModProjectile
    {
        public enum Kind { Thunder, Aero, Plasma }

        public override string Texture => "CalamityFandom/Content/Projectiles/Magic/PlasmaflashBall";

        private Kind K => (Kind)(int)Projectile.ai[0];
        private int bounces;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 4;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.penetrate = K switch { Kind.Aero => 3, Kind.Plasma => 10, _ => 4 };
            if (K == Kind.Plasma)
                Projectile.tileCollide = true;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            Color c = K switch { Kind.Aero => new Color(150, 230, 255), Kind.Plasma => new Color(255, 120, 220), _ => new Color(255, 240, 120) };
            Lighting.AddLight(Projectile.Center, c.ToVector3() * (K == Kind.Plasma ? 0.6f : 0.3f));
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, K == Kind.Aero ? DustID.Cloud : DustID.Electric, Main.rand.NextVector2Circular(1f, 1f), 100, c, 1f).noGravity = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (K == Kind.Plasma || ++bounces > (K == Kind.Aero ? 3 : 4))
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (K != Kind.Aero)
                target.AddBuff(BuffID.Electrified, K == Kind.Plasma ? 600 : 180);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (K != Kind.Plasma)
                return false;
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, tex.Size() / 2f, 0.7f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Rose Bow energy arrow: slashes the enemy hit 3 times (30% each), Venom 1 to 8 s.</summary>
    public class RoseArrow : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ChlorophyteArrow;

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.WoodenArrowFriendly);
            AIType = ProjectileID.WoodenArrowFriendly;
            Projectile.arrow = true;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 120, 170, 200);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Venom, Main.rand.Next(60, 481));
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<RoseSlash>(), (int)(Projectile.damage * 0.3f), 0f, Projectile.owner, target.whoAmI);
        }
    }

    /// <summary>Rose Bow slash: 3 hits on enemy ai[0], 8 frames apart.</summary>
    public class RoseSlash : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 24;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;

        public override void AI()
        {
            NPC n = Main.npc[(int)Projectile.ai[0]];
            if (!n.active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = n.Center;
            if (!Main.dedServ && Projectile.timeLeft % 8 == 0)
                for (int i = 0; i < 8; i++)
                    Dust.NewDustPerfect(n.Center + new Vector2(i * 6 - 24, i * 6 - 24).RotatedBy(Projectile.timeLeft), DustID.PinkTorch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
        }
    }

    /// <summary>Pumplerfaust white pumpkin: grows at the end of the barrel while held (5 s), then flies towards the cursor.</summary>
    public class WhitePumpkin : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Pumpkin;

        private const int FullCharge = 300;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
        }

        public override bool? CanDamage() => Projectile.ai[1] == 1f ? null : false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (Projectile.ai[1] == 0f)
            {
                if (owner.channel && !owner.dead && owner.HeldItem.type == ModContent.ItemType<Items.Weapons.Ranged.Pumplerfaust>())
                {
                    Projectile.timeLeft = 2;
                    owner.itemTime = owner.itemAnimation = 2;
                    owner.heldProj = Projectile.whoAmI;
                    Vector2 aim = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX * owner.direction);
                    if (Projectile.owner == Main.myPlayer)
                    {
                        Projectile.velocity = aim;
                        if (Projectile.ai[0] % 10f == 0f)
                            Projectile.netUpdate = true;
                    }
                    owner.ChangeDir(Projectile.velocity.X > 0 ? 1 : -1);
                    owner.itemRotation = (Projectile.velocity * owner.direction).ToRotation();
                    if (Projectile.ai[0] < FullCharge && ++Projectile.ai[0] == FullCharge)
                        SoundEngine.PlaySound(SoundID.Item29, Projectile.Center);
                    Projectile.scale = 0.6f + Projectile.ai[0] / FullCharge;
                    Projectile.Center = owner.MountedCenter + Projectile.velocity * (60f + 12f * Projectile.scale);
                    return;
                }
                // Released: flies towards the cursor
                Projectile.ai[1] = 1f;
                Projectile.timeLeft = 240;
                Projectile.tileCollide = true;
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 17f;
                Projectile.netUpdate = true;
            }
            Projectile.velocity.Y += 0.1f;
            Projectile.rotation += 0.1f;
        }

        public override Color? GetAlpha(Color lightColor) => Projectile.ai[0] >= FullCharge ? Color.White : new Color(235, 235, 235) * (lightColor.A / 255f);

        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[1] != 1f)
                return;
            bool full = Projectile.ai[0] >= FullCharge;
            SoundEngine.PlaySound(full ? SoundID.Item62 : SoundID.Item14, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            float charge = Projectile.ai[0] / FullCharge;
            int size = (int)MathHelper.Lerp(60f, 160f, charge);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PumpkinBlast>(), (int)(Projectile.damage * (1f + charge)), 6f, Projectile.owner, size);
            if (full)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PumpkinMist>(), (int)(Projectile.damage * 0.3f), 0f, Projectile.owner);
        }
    }

    /// <summary>Pumpkin explosion (size ai[0]).</summary>
    public class PumpkinBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 60;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.ExpandHitboxBy((int)Projectile.ai[0]);
            if (!Main.dedServ)
                for (int i = 0; i < Projectile.ai[0] / 3; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 2f).velocity *= 2.5f;
        }
    }

    /// <summary>White mist after a full pumpkin: 5 s, 200 px, hits every 20 frames.</summary>
    public class PumpkinMist : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 200;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                for (int i = 0; i < 3; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, -0.3f, 160, Color.White, 2f).noGravity = true;
        }
    }

    /// <summary>Gourdler barrel: charges one more grenade every 36 frames (8 at most), fires them all on release.</summary>
    public class GourdlerHoldout : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Ranged/Gourdler";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            int loaded = 1 + (int)(Projectile.ai[0] / 36f);
            if (owner.channel && !owner.dead && owner.HeldItem.type == ModContent.ItemType<Items.Weapons.Ranged.Gourdler>())
            {
                Projectile.timeLeft = 2;
                owner.itemTime = owner.itemAnimation = 2;
                owner.heldProj = Projectile.whoAmI;
                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.velocity = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX * owner.direction);
                    if (Projectile.ai[0] % 10f == 0f)
                        Projectile.netUpdate = true;
                }
                owner.ChangeDir(Projectile.velocity.X > 0 ? 1 : -1);
                owner.itemRotation = (Projectile.velocity * owner.direction).ToRotation();
                Projectile.Center = owner.MountedCenter + Projectile.velocity * 24f;
                Projectile.rotation = Projectile.velocity.ToRotation();
                if (Projectile.ai[0] < 36f * 7f)
                {
                    Projectile.ai[0]++;
                    if (Projectile.ai[0] % 36f == 0f)
                        SoundEngine.PlaySound(SoundID.Item149, Projectile.Center);
                }
                Projectile.scale = 1f + 0.04f * (loaded - 1);
                return;
            }
            if (Projectile.owner == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Item61, Projectile.Center);
                for (int i = 0; i < loaded; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedByRandom(0.2f) * 15f * Main.rand.NextFloat(0.85f, 1.1f),
                        ModContent.ProjectileType<GourdGrenade>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
            Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            SpriteEffects fx = Projectile.velocity.X < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() / 2f, Projectile.scale, fx);
            return false;
        }
    }

    /// <summary>Gourd grenade: gravity, explodes on contact with an enemy into 6 thorns (30%).</summary>
    public class GourdGrenade : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Pumpkin;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.scale = 0.6f;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
            Projectile.rotation += 0.15f;
        }

        public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(120, 200, 80), 0.5f);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f }, Projectile.Center);
            for (int i = 0; i < 6; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 8f, ProjectileID.SharpTears,
                    (int)(Projectile.damage * 0.3f), 0f, Projectile.owner, 0f, 0.5f);
        }
    }

    /// <summary>Celestial bomb: explodes on contact into a starry aura (55%), God Slayer embers (40%) and celestial bolts (80%).</summary>
    public class CelestialNukeProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Rogue/CelestialNuke";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 14f);
            Projectile.rotation = Projectile.velocity.ToRotation();
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item62, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            bool stealth = Projectile.Calamity().stealthStrike;
            var source = Projectile.GetSource_FromThis();
            Projectile.NewProjectile(source, Projectile.Center, Vector2.Zero, ModContent.ProjectileType<StarlitAura>(), (int)(Projectile.damage * 0.55f), 0f, Projectile.owner);
            for (int i = 0; i < (stealth ? 16 : 8); i++)
                Projectile.NewProjectile(source, Projectile.Center, Main.rand.NextVector2Circular(6f, 6f), ModContent.ProjectileType<GodSlayerEmber>(), (int)(Projectile.damage * 0.4f), 0f, Projectile.owner);
            for (int i = 0; i < (stealth ? 8 : 4); i++)
                Projectile.NewProjectile(source, Projectile.Center, Main.rand.NextVector2CircularEdge(9f, 9f), ModContent.ProjectileType<CelestialBolt>(), (int)(Projectile.damage * 0.8f), 0f, Projectile.owner);
        }
    }

    /// <summary>Celestial Nuke starry aura: 300 px, 3 s.</summary>
    public class StarlitAura : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 300;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Vector2.Distance(Projectile.Center, targetHitbox.ClosestPointInRect(Projectile.Center)) < 150f;

        public override void AI()
        {
            if (!Main.dedServ)
                for (int i = 0; i < 4; i++)
                    Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(150f, 150f), DustID.PurpleTorch, Vector2.Zero, 100, default, 1.3f).noGravity = true;
        }
    }

    /// <summary>God Slayer ember: floats a bit then falls, Embers of Duality (God Slayer Inferno) 5 s.</summary>
    public class GodSlayerEmber : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.97f;
            Projectile.velocity.Y += 0.03f;
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Vector2.Zero, 100, default, 1.4f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<global::CalamityFandom.Content.Buffs.EmbersOfDuality>(), 300);
    }

    /// <summary>Celestial bolt: homes on enemies.</summary>
    public class CelestialBolt : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.HallowStar;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 700f, 14f, 15f);
            Projectile.rotation += 0.2f;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 160, 255, 200);
    }
}
