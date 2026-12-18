using System;
using CalamityFandom.Content.Projectiles.Weapons1119q;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

// Batch U (19/11): wiki items craftable at the "Capsules" stage of the Aquatic Hypercomputer (wiki recipes).

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Doctrine Spear.txt — spear that creates 4 homing orbs with different debuffs (3 s each): Plague, Brimstone
    /// Flames, Frostburn and a 4th (cut off on the page). [choix] 4th orb: Ichor; orbs at 50%, created on each thrust.
    /// </summary>
    public class DoctrineSpear : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.Spears[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 160;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 12f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 76;
            Item.height = 82;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<DoctrineSpearProj>();
            Item.shootSpeed = 12f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.Lerp(-0.4f, 0.4f, i / 3f)) * 0.8f, ModContent.ProjectileType<DoctrineOrb>(), damage / 2, 2f, player.whoAmI, i);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Chemicircle.txt — yoyo that constantly releases gases (120% damage) that inflict "Cancer".
    /// [choix] A gas cloud every 20 frames; "Cancer" (half of a random stat, 550 to 900 random
    /// damage) doesn't exist: Poisoned 5 s instead. The tooltip's luck and crit rules are not done.
    /// </summary>
    public class Chemicircle : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.Yoyo[Type] = true;
            ItemID.Sets.GamepadExtraRange[Type] = 15;
            ItemID.Sets.GamepadSmartQuickReach[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 80;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.useTime = Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 2.5f;
            Item.UseSound = SoundID.Item1;
            Item.width = 30;
            Item.height = 36;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 20);
            Item.shoot = ModContent.ProjectileType<ChemicircleYoyo>();
            Item.shootSpeed = 14f;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Nightic Blaster.txt — dart that makes stars fall from the sky (200%), which shatter on first contact;
    /// at night, they go through blocks. [choix] 2 stars per shot on the cursor.
    /// </summary>
    public class NighticBlaster : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 100;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item98;
            Item.width = 68;
            Item.height = 34;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 50);
            Item.shoot = ProjectileID.PoisonDartBlowgun;
            Item.shootSpeed = 22f;
            Item.useAmmo = AmmoID.Dart;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            for (int i = 0; i < 2; i++)
            {
                Vector2 from = new(Main.MouseWorld.X + Main.rand.Next(-200, 201), Main.screenPosition.Y - 40f);
                Projectile.NewProjectile(source, from, (Main.MouseWorld - from).SafeNormalize(Vector2.UnitY) * 18f, ModContent.ProjectileType<NighticStar>(), damage * 2, knockback, player.whoAmI,
                    Main.dayTime ? 0f : 1f);
            }
            return false;
        }
    }

    /// <summary>
    /// Wiki: Cyberlight Striker.txt — very fast dart that fires a bullet in a random direction every 0.1 s; right
    /// click: a target; a bullet that hits the target becomes 5 homing darts (80%). [choix] Bullets at 30%,
    /// 5 s target at the cursor (one at a time).
    /// </summary>
    public class CyberlightStriker : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 60;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item98;
            Item.width = 70;
            Item.height = 22;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(platinum: 1);
            Item.shoot = ModContent.ProjectileType<CyberlightDart>();
            Item.shootSpeed = 32f;
            Item.useAmmo = AmmoID.Dart;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            Item.useAmmo = player.altFunctionUse == 2 ? AmmoID.None : AmmoID.Dart;
            Item.useTime = Item.useAnimation = player.altFunctionUse == 2 ? 20 : 60;
            return true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.owner == player.whoAmI && p.type == ModContent.ProjectileType<Bullseye>())
                        p.Kill();
                Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<Bullseye>(), damage, 0f, player.whoAmI);
                return false;
            }
            Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<CyberlightDart>(), damage, knockback, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Phantasmal Rune.txt — on each minion hit, 5% chance: a ghost that chases and goes through enemies
    /// (100 damage per second), or a fire (15 damage per second) that throws orbs that spread the fire. Upgrade of
    /// the Ghast Relic. [choix] Fire = this mod's "Phantasmal Fire" debuff, 10 s (infobox); an orb every 2 s to an enemy within 25 blocks.
    /// </summary>
    public class PhantasmalRune : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 30;
            Item.accessory = true;
            Item.rare = ItemRarityID.Cyan;
            Item.value = Item.sellPrice(gold: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<PhantasmalRunePlayer>().Equipped = true;
    }

    public class PhantasmalRunePlayer : ModPlayer
    {
        public bool Equipped;

        public override void ResetEffects() => Equipped = false;

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Equipped || Player.whoAmI != Main.myPlayer || !(proj.minion || ProjectileID.Sets.MinionShot[proj.type]) || !Main.rand.NextBool(20))
                return;
            if (Main.rand.NextBool())
                Projectile.NewProjectile(Player.GetSource_Accessory(Player.HeldItem), target.Center, Main.rand.NextVector2Circular(3f, 3f), ModContent.ProjectileType<Projectiles.Weapons1119k.RelicGhast>(),
                    100, 0f, Player.whoAmI);
            else
                target.AddBuff(ModContent.BuffType<PhantasmalSpreadFire>(), 600);
        }
    }

    /// <summary>Phantasmal Rune fire: 15 damage per second; every 2 s, an orb that carries the fire to a nearby enemy.</summary>
    public class PhantasmalSpreadFire : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.ShadowFlame;

        public override void SetStaticDefaults() => Main.debuff[Type] = true;

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<PhantasmalFireNPC>().Burning = true;
            if (Main.netMode != NetmodeID.MultiplayerClient && npc.buffTime[buffIndex] % 120 == 0)
                foreach (NPC other in Main.ActiveNPCs)
                    if (other.whoAmI != npc.whoAmI && other.CanBeChasedBy() && other.Distance(npc.Center) < 400f && !other.HasBuff(Type))
                    {
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, npc.SafeDirectionTo(other.Center) * 8f, ModContent.ProjectileType<PhantasmalFireOrb>(), 0, 0f, Main.myPlayer, other.whoAmI);
                        break;
                    }
        }
    }

    public class PhantasmalFireNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool Burning;

        public override void ResetEffects(NPC npc) => Burning = false;

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (!Burning)
                return;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            npc.lifeRegen -= 30;
            damage = Math.Max(damage, 5);
        }

        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (Burning && Main.rand.NextBool(4))
                Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.DungeonSpirit, 0f, -1f, 100, default, 1.2f).noGravity = true;
        }
    }

    /// <summary>Orb that carries the Phantasmal Rune fire to enemy ai[0].</summary>
    public class PhantasmalFireOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (!target.active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.velocity = Projectile.SafeDirectionTo(target.Center) * 8f;
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.DungeonSpirit, Vector2.Zero, 100, default, 1.2f).noGravity = true;
            if (Projectile.Hitbox.Intersects(target.Hitbox))
            {
                target.AddBuff(ModContent.BuffType<PhantasmalSpreadFire>(), 600);
                Projectile.Kill();
            }
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Weapons1119q
{
    /// <summary>Held Doctrine Spear.</summary>
    public class DoctrineSpearProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/DoctrineSpear";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Spear;
            AIType = ProjectileID.Trident;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
            Projectile.hide = true;
            Projectile.scale = 0.8f;
        }
    }

    /// <summary>Doctrine Spear orb (ai[0] = 0 Plague, 1 Brimstone Flames, 2 Frostburn, 3 Ichor; 3 s): 3 s, homing.</summary>
    public class DoctrineOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] > 10f)
                CalamityUtils.HomeInOnNPC(Projectile, true, 700f, 12f, 15f);
            if (Main.dedServ)
                return;
            int dust = (int)Projectile.ai[0] switch { 0 => DustID.GreenTorch, 1 => DustID.RedTorch, 2 => DustID.IceTorch, _ => DustID.YellowTorch };
            Dust.NewDustPerfect(Projectile.Center, dust, Vector2.Zero, 100, default, 1.5f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            switch ((int)Projectile.ai[0])
            {
                case 0: target.AddBuff(ModContent.BuffType<Plague>(), 180); break;
                case 1: target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180); break;
                case 2: target.AddBuff(BuffID.Frostburn, 180); break;
                default: target.AddBuff(BuffID.Ichor, 180); break;
            }
        }
    }

    /// <summary>Chemicircle yoyo: releases a gas cloud (120%) every 20 frames.</summary>
    public class ChemicircleYoyo : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Yelets;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = 12f;
            ProjectileID.Sets.YoyosMaximumRange[Type] = 280f;
            ProjectileID.Sets.YoyosTopSpeed[Type] = 14f;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
        }

        public override void PostAI()
        {
            if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[1] % 20 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Circular(2f, 2f), ModContent.ProjectileType<CarcinogenicGas>(),
                    (int)(Projectile.damage * 1.2f), 0f, Projectile.owner);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 160, 90, 220);
    }

    /// <summary>Carcinogenic gas: 1.5 s, hits each enemy once (Poisoned 5 s).</summary>
    public class CarcinogenicGas : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 90;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.95f;
            if (!Main.dedServ)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, -0.5f, 150, new Color(160, 150, 90), 1.5f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 300);
    }

    /// <summary>Nightic Blaster star: shatters on first contact; ai[0] = 1 (night): goes through blocks.</summary>
    public class NighticStar : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Starfury;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
        }

        public override void OnSpawn(IEntitySource source) => Projectile.tileCollide = Projectile.ai[0] != 1f;

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            if (!Main.dedServ && Main.rand.NextBool(2))
                Dust.NewDustPerfect(Projectile.Center, DustID.YellowStarDust, Vector2.Zero, 100, default, 1f).noGravity = true;
        }
    }

    /// <summary>Cyberlight Striker dart: very fast, fires a bullet in a random direction every 6 frames (30%).</summary>
    public class CyberlightDart : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CursedDartFlame;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Vector2.Zero, 100, default, 0.8f).noGravity = true;
            if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] % 12 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Unit() * 14f, ModContent.ProjectileType<CyberBullet>(), (int)(Projectile.damage * 0.3f), 0f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>Cyberlight Striker bullet: on a target (Bullseye), becomes 5 homing darts (80% of the weapon).</summary>
    public class CyberBullet : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Vector2.Zero, 100, default, 0.6f).noGravity = true;
            if (Projectile.owner != Main.myPlayer)
                return;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == Projectile.owner && p.type == ModContent.ProjectileType<Bullseye>() && p.Hitbox.Intersects(Projectile.Hitbox))
                {
                    for (int i = 0; i < 5; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), p.Center, Main.rand.NextVector2CircularEdge(10f, 10f), ModContent.ProjectileType<HomingCyberDart>(),
                            (int)(p.damage * 0.8f), 0f, Projectile.owner);
                    SoundEngine.PlaySound(SoundID.Item93, p.Center);
                    Projectile.Kill();
                    break;
                }
        }
    }

    /// <summary>Cyberlight Striker target: 5 s at the cursor.</summary>
    public class Bullseye : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                for (int i = 0; i < 2; i++)
                    Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(20f, 20f), DustID.RedTorch, Vector2.Zero, 100, default, 1f).noGravity = true;
        }
    }

    /// <summary>Target's homing dart.</summary>
    public class HomingCyberDart : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CursedDartFlame;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 900f, 16f, 10f);
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.RedTorch, Vector2.Zero, 100, default, 1f).noGravity = true;
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}
