using System;
using CalamityFandom.Content.Projectiles.Weapons1119j;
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

// Batch M (19/11): wiki weapons that are recipe ingredients (addon pages included, decisions section 11).

namespace CalamityFandom.Content.Items.Weapons.Summon
{
    /// <summary>
    /// Wiki: Dark Energy Staff.txt — motionless turret that quickly fires volleys of homing dark matter; two at once.
    /// [choix] A sentry (turret slot); volley of 3 every 20 frames within 700 px; "two at once" = two at
    /// most, whatever the player's turret limit.
    /// </summary>
    public class DarkEnergyStaff : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 76;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 10;
            Item.useTime = Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.UseSound = SoundID.Item78;
            Item.width = 82;
            Item.height = 88;
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = Item.sellPrice(gold: 28);
            Item.shoot = ModContent.ProjectileType<DarkEnergyTurret>();
            Item.sentry = true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Two at most: the oldest vanishes
            int count = 0, oldest = -1, oldestTime = int.MaxValue;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == player.whoAmI && p.type == type)
                {
                    count++;
                    if (p.timeLeft < oldestTime)
                    {
                        oldestTime = p.timeLeft;
                        oldest = p.whoAmI;
                    }
                }
            if (count >= 2 && oldest >= 0)
                Main.projectile[oldest].Kill();
            int s = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
            if (Main.projectile.IndexInRange(s))
                Main.projectile[s].originalDamage = Item.damage;
            player.UpdateMaxTurrets();
            return false;
        }
    }

    /// <summary>
    /// Wiki: Jet Engine.txt — a big floating onyx fist rushes at the target and bounces off when it hits; beyond 75
    /// blocks, it teleports to it.
    /// </summary>
    public class JetEngine : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 45;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 10;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.UseSound = SoundID.Item44;
            Item.width = 38;
            Item.height = 32;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 6);
            Item.buffType = ModContent.BuffType<Buffs.OnyxFistBuff>();
            Item.shoot = ModContent.ProjectileType<OnyxFist>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);
            int p = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
            if (Main.projectile.IndexInRange(p))
                Main.projectile[p].originalDamage = Item.damage;
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// Wiki: Profaned Nucleus.txt — chunk of molten profaned rock affected by gravity that pierces infinitely and explodes
    /// on enemies hit; after 10 s or on a block, bursts into homing crystals; stealth strike: leaves magma
    /// puddles. Loot of Providence. [choix] 6 crystals at 30%; 80 px explosions at 50%; 3 s puddles.
    /// </summary>
    public class ProfanedNucleus : RogueWeapon
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 367;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 10f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 59;
            Item.height = 81;
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = Item.sellPrice(gold: 16);
            Item.shoot = ModContent.ProjectileType<ProfanedRock>();
            Item.shootSpeed = 20f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int p = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (player.Calamity().StealthStrikeAvailable() && Main.projectile.IndexInRange(p))
                Main.projectile[p].Calamity().stealthStrike = true;
            return false;
        }
    }

    /// <summary>
    /// Wiki: Unsealed Singularity.txt — volley of 5 void vials that stop quickly and burst (after a moment, on a
    /// block or an enemy): 5 s black hole that pulls enemies in (stronger if there are several) and calls purple
    /// matter, and 3 shards affected by gravity (25%); stealth strike: one vial, a giant black hole.
    /// </summary>
    public class UnsealedSingularity : RogueWeapon
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 520;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 48;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 10f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item106;
            Item.width = 78;
            Item.height = 70;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(gold: 40);
            Item.shoot = ModContent.ProjectileType<VoidFlask>();
            Item.shootSpeed = 12f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.Calamity().StealthStrikeAvailable())
            {
                int p = Projectile.NewProjectile(source, position, velocity, type, damage * 2, knockback, player.whoAmI);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].Calamity().stealthStrike = true;
                return false;
            }
            for (int i = -2; i <= 2; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(0.15f * i) * Main.rand.NextFloat(0.9f, 1.1f), type, damage, knockback, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Typeless
{
    /// <summary>Wiki: Twisted Netherite Scythe.txt — swings like a sword; hitting an enemy gives 10 frames of invincibility.</summary>
    public class TwistedNetheriteScythe : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1;
            Item.DamageType = DamageClass.Default;
            Item.useTime = Item.useAnimation = 6;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 1f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 58;
            Item.height = 52;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 3);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (player.immuneTime < 10)
            {
                player.immune = true;
                player.immuneNoBlink = false;
                player.immuneTime = 10;
            }
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki: Wrath of the Eldritch.txt — a pulse at the cursor's position regularly fires two rings of 16 homing
    /// spirits and sometimes a death ray. Upgrade of the Wrath of the Ancients.
    /// [choix] 6 s pulse, rings every 90 frames, ray every 3 volleys towards the nearest enemy.
    /// </summary>
    public class WrathoftheEldritch : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 98;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 30;
            Item.useTime = Item.useAnimation = 38;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.knockBack = 6f;
            Item.UseSound = SoundID.Item117;
            Item.width = 38;
            Item.height = 44;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 26);
            Item.shoot = ModContent.ProjectileType<WrathPulse>();
            Item.shootSpeed = 11f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI, 0f);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Wrath of the Cosmos.txt — a galactic pulse at the cursor regularly fires two rings of 24 homing God Slayer
    /// fireballs (God Slayer Inferno 2 s) and sometimes two Cosmic Guardians (3 s). Upgrade of the Wrath of
    /// the Eldritch. [choix] Like it; Cosmic Guardians = two big homing balls (x2 damage, 3 s of God Slayer Inferno).
    /// </summary>
    public class WrathoftheCosmos : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 220;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 40;
            Item.useTime = Item.useAnimation = 34;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.knockBack = 6f;
            Item.UseSound = SoundID.Item117;
            Item.width = 38;
            Item.height = 44;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(gold: 28);
            Item.shoot = ModContent.ProjectileType<WrathPulse>();
            Item.shootSpeed = 12f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI, 1f);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    public class OnyxFistBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<OnyxFist>()] > 0)
                player.buffTime[buffIndex] = 18000;
            else
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Weapons1119j
{
    /// <summary>Dark energy turret: volley of 3 homing dark matter balls every 20 frames.</summary>
    public class DarkEnergyTurret : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Summon/VoidConcentrationDarkEnergy";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 1;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.sentry = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Projectile.SentryLifeTime;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Projectile.rotation += 0.05f;
            Lighting.AddLight(Projectile.Center, 0.4f, 0.1f, 0.5f);
            NPC target = Projectile.Center.MinionHoming(700f, Main.player[Projectile.owner]);
            if (target == null || Projectile.owner != Main.myPlayer || ++Projectile.ai[0] < 20f)
                return;
            Projectile.ai[0] = 0f;
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center).RotatedByRandom(0.6f) * 9f,
                    ModContent.ProjectileType<DarkMatterBolt>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            // [technique] Only the first frame of Calamity's sheet (its slicing is not regular)
            int frameHeight = Math.Min(tex.Width, tex.Height);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, tex.Width, frameHeight), Color.White, Projectile.rotation,
                new Vector2(tex.Width / 2f, frameHeight / 2f), 1.5f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Turret dark matter: homes on enemies.</summary>
    public class DarkMatterBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults() => ProjectileID.Sets.SentryShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 800f, 12f, 15f);
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 1.3f).noGravity = true;
        }
    }

    /// <summary>Jet Engine onyx fist: rushes at the target, bounces on contact; teleports if the target is beyond 75 blocks.</summary>
    public class OnyxFist : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Summon/OnyxFist";

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 18000;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.scale = 0.7f;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.dead || !owner.active)
                owner.ClearBuff(ModContent.BuffType<Buffs.OnyxFistBuff>());
            if (owner.HasBuff(ModContent.BuffType<Buffs.OnyxFistBuff>()))
                Projectile.timeLeft = 2;
            NPC target = Projectile.Center.MinionHoming(2000f, owner);
            if (target == null)
            {
                Vector2 home = owner.Center + new Vector2(-owner.direction * (50f + 30f * Projectile.minionPos), -40f);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (home - Projectile.Center) * 0.1f, 0.2f);
                if (Projectile.Distance(owner.Center) > 2000f)
                    Projectile.Center = owner.Center;
            }
            else
            {
                if (Projectile.Distance(target.Center) > 1200f)
                {
                    Projectile.Center = target.Center + Main.rand.NextVector2CircularEdge(200f, 200f);
                    Projectile.netUpdate = true;
                }
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 18f, 0.08f);
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = 1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.velocity = -Projectile.velocity * 0.8f;
    }

    /// <summary>
    /// Profaned rock: gravity, pierces infinitely, explosion on each enemy hit; after 10 s or on a block, bursts into 6
    /// homing crystals; stealthy: magma puddles.
    /// </summary>
    public class ProfanedRock : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Rogue/ProfanedNucleus";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.scale = 0.5f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 16f);
            Projectile.rotation += 0.2f;
            Lighting.AddLight(Projectile.Center, 1f, 0.6f, 0.2f);
            if (Projectile.Calamity().stealthStrike && Projectile.owner == Main.myPlayer && Projectile.timeLeft % 20 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<MagmaPatch>(), Projectile.damage / 4, 0f, Projectile.owner);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<ProfanedBlast>(), Projectile.damage / 2, 0f, Projectile.owner);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.6f }, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = 0; i < 6; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 9f, ModContent.ProjectileType<ProfanedCrystal>(),
                    (int)(Projectile.damage * 0.3f), 0f, Projectile.owner);
        }
    }

    /// <summary>Profaned rock explosion (80 px).</summary>
    public class ProfanedBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 80;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (!Main.dedServ)
                for (int i = 0; i < 15; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.SolarFlare, 0f, 0f, 100, default, 1.5f).velocity *= 2f;
        }
    }

    /// <summary>Profaned crystal: homes on enemies (Holy Flames 2 s).</summary>
    public class ProfanedCrystal : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CrystalShard;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 15f)
                CalamityUtils.HomeInOnNPC(Projectile, true, 700f, 14f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 100, 200);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
    }

    /// <summary>Magma puddle (Profaned Nucleus stealth strike): 3 s, falls and stays on the ground.</summary>
    public class MagmaPatch : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 12f);
            Projectile.velocity.X = 0f;
            if (!Main.dedServ && Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, -1f, 100, default, 1.5f).noGravity = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire3, 120);
    }

    /// <summary>
    /// Void vial: slows down quickly, bursts after 40 frames, on a block or an enemy: black hole (5 s) and 3 shards (25%).
    /// Stealthy: giant black hole.
    /// </summary>
    public class VoidFlask : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.BottledWater;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 40;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.95f;
            Projectile.rotation += 0.25f;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(150, 80, 220);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Shatter, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            bool stealth = Projectile.Calamity().stealthStrike;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<SingularityHole>(), Projectile.damage / 2, 0f, Projectile.owner, stealth ? 1f : 0f);
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-6f, -2f)),
                    ModContent.ProjectileType<VoidShard>(), Projectile.damage / 4, 0f, Projectile.owner);
        }
    }

    /// <summary>
    /// Unsealed Singularity black hole: 5 s, pulls in enemies (non-boss) within 300 px (stronger with each other black hole
    /// of the player), a homing purple matter every 30 frames; ai[0] = 1: giant (x2.5, bigger matter).
    /// </summary>
    public class SingularityHole : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Magic/EventHorizonBlackhole";

        private bool Giant => Projectile.ai[0] == 1f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Giant)
            {
                Projectile.scale = 2.5f;
                Projectile.Resize(100, 100);
            }
        }

        public override void AI()
        {
            Projectile.rotation -= 0.15f;
            int holes = 0;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.type == Type && p.owner == Projectile.owner)
                    holes++;
            float pull = 0.15f * (1f + 0.25f * (holes - 1)) * (Giant ? 2f : 1f);
            float range = Giant ? 600f : 300f;
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy() && !npc.boss && npc.knockBackResist > 0f && npc.Distance(Projectile.Center) < range)
                    npc.velocity += npc.SafeDirectionTo(Projectile.Center) * pull;
            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft % 30 == 0)
            {
                int m = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(6f, 6f), ModContent.ProjectileType<VoidMatter>(),
                    Projectile.damage, 0f, Projectile.owner);
                if (Giant && Main.projectile.IndexInRange(m))
                    Main.projectile[m].scale = 2f;
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Vial shard: gravity.</summary>
    public class VoidShard : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CrystalShard;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(160, 90, 230, 200);
    }

    /// <summary>Purple matter: homes on enemies.</summary>
    public class VoidMatter : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 700f, 12f, 15f);
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Vector2.Zero, 100, default, 1.4f * Projectile.scale).noGravity = true;
        }
    }

    /// <summary>
    /// Wrath pulse: ai[0] = 0 eldritch (2 rings of 16 spirits, ray every 3 volleys), 1 cosmos (2 rings
    /// of 24 God Slayer balls, 2 Cosmic Guardians every 3 volleys), 2 dragons (2 rings of 32 fire dusts,
    /// 2 Flare Tornadoes every 3 volleys). 6 s, one volley every 90 frames.
    /// </summary>
    public class WrathPulse : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Magic/GalacticPulse";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 6;

        private int Kind => (int)Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 38;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 360;
        }

        public override bool? CanDamage() => false;

        public override Color? GetAlpha(Color lightColor) => Kind == 2 ? new Color(255, 160, 80) : Color.White;

        public override void AI()
        {
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Lighting.AddLight(Projectile.Center, Kind >= 1 ? 0.6f : 0.3f, 0.2f, 0.6f);
            if (Projectile.owner != Main.myPlayer || ++Projectile.ai[1] % 90 != 0)
                return;
            int count = Kind switch { 1 => 24, 2 => 32, _ => 16 };
            float ringKind = Kind switch { 1 => 1f, 2 => 3f, _ => 0f };
            for (int ring = 0; ring < 2; ring++)
                for (int i = 0; i < count; i++)
                {
                    Vector2 dir = (MathHelper.TwoPi * (i + ring * 0.5f) / count).ToRotationVector2();
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, dir * (5f + ring * 2f), ModContent.ProjectileType<WrathSpirit>(),
                        Projectile.damage / 3, 0f, Projectile.owner, ringKind);
                }
            if (Projectile.ai[1] % 270 != 0)
                return;
            NPC target = Projectile.Center.ClosestNPCAt(1200f);
            if (Kind >= 1)
                for (int i = -1; i <= 1; i += 2)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(i * 6f, -4f), ModContent.ProjectileType<WrathSpirit>(),
                        Projectile.damage * 2, 0f, Projectile.owner, Kind == 2 ? 4f : 2f);
            else if (target != null)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 30f, ProjectileID.LastPrismLaser,
                    Projectile.damage, 0f, Projectile.owner);
        }
    }

    /// <summary>
    /// Wrath projectile, homes on enemies. ai[0]: 0 spirit; 1 God Slayer ball (God Slayer Inferno 2 s); 2 Cosmic
    /// Guardian (big, 3 s); 3 fire dust (Dragonfire 3 s); 4 Flare Tornado (big, Dragonfire 4 s, leaves a
    /// Flarenado on contact).
    /// </summary>
    public class WrathSpirit : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private bool Big => Projectile.ai[0] == 2f || Projectile.ai[0] == 4f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] > 20f)
                CalamityUtils.HomeInOnNPC(Projectile, true, 900f, Big ? 10f : 13f, 18f);
            if (Main.dedServ)
                return;
            int dust = Projectile.ai[0] switch { 0f => DustID.DungeonSpirit, 3f or 4f => DustID.Torch, _ => DustID.PurpleTorch };
            Dust.NewDustPerfect(Projectile.Center, dust, Vector2.Zero, 100, default, Big ? 2.5f : 1.2f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            switch ((int)Projectile.ai[0])
            {
                case 1:
                    target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 120);
                    break;
                case 2:
                    target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 180);
                    break;
                case 3:
                    target.AddBuff(ModContent.BuffType<Dragonfire>(), 180);
                    break;
                case 4:
                    target.AddBuff(ModContent.BuffType<Dragonfire>(), 240);
                    if (Projectile.owner == Main.myPlayer)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<Flarenado>(), (int)(Projectile.damage * 0.75f), 0f, Projectile.owner);
                    break;
            }
        }
    }

    /// <summary>Flarenado: motionless 3 s fire tornado (150% of the weapon's damage), Dragonfire 4 s.</summary>
    public class Flarenado : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 140;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                for (int i = 0; i < 4; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, Main.rand.NextFloat(-3f, 3f), -3f, 100, default, 1.6f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Dragonfire>(), 240);
    }
}
