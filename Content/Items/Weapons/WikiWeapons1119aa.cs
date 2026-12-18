using System;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Projectiles.Weapons1119aa;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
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
using Dart = CalamityFandom.Content.Projectiles.WikiDarts.WikiDartProj;
using Blast = CalamityFandom.Content.Projectiles.WikiDarts.DartBlast;

// Batch AF (19/11): craftable wiki weapons (wiki recipes) and the Wither and Shred debuffs. "C2" rarities → 0.

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Meridian.txt — a spear that spins and goes towards the cursor, dropping stars (20%); on each hit,
    /// void essences burst out of the enemy and a row of swords falls from the sky. [choix] Held spear (click held), one
    /// star every 10 frames; 4 essences at 30%; 5 swords at 50% (once every 20 frames at most).
    /// </summary>
    public class Meridian : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 3600;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 6f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 146;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(gold: 40);
            Item.shoot = ModContent.ProjectileType<MeridianSpear>();
            Item.shootSpeed = 13f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;
    }

    /// <summary>
    /// Wiki: Stratoctrine Spear.txt — spear: each hit creates 2 flying blades (3 s) that rush at enemies; Moon
    /// Burnt (Nightwither) 3 s. [choix] Blades at 50%.
    /// </summary>
    public class StratoctrineSpear : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.Spears[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 340;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 12f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 72;
            Item.height = 78;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<StratoctrineSpearProj>();
            Item.shootSpeed = 14f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            for (int i = -1; i <= 1; i += 2)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.6f), ModContent.ProjectileType<StctrineBlade>(), damage / 2, 2f, player.whoAmI);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Tendon Tides.txt — throws disks that pierce 10 times then burst (harmless debris); Shred 6 s (10%),
    /// which stacks on each critical hit, up to 64 times. [choix] Shred: 5 HP/s per stack; a critical hit always adds
    /// a stack.
    /// </summary>
    public class TendonTides : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 240;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 110;
            Item.height = 108;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 48);
            Item.shoot = ModContent.ProjectileType<TendonDisk>();
            Item.shootSpeed = 9f;
        }
    }

    /// <summary>
    /// Wiki: Twisted Netherite Sword.txt — sword: a non-boss enemy, hit while no boss is alive,
    /// turns to ashes and dies on the spot (with its loot). [choix] "use 1.6" = 1.6 swings per second like Minecraft's
    /// netherite sword (38 frames); worm segments and friendly NPCs are not affected.
    /// </summary>
    public class TwistedNetheriteSword : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 2031;

        public override void SetDefaults()
        {
            Item.damage = 8;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 38;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 1f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 46;
            Item.height = 60;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 3);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.boss || target.realLife >= 0 || target.friendly || target.life <= 0 || CalamityMod.CalPlayer.CalamityPlayer.areThereAnyDamnBosses)
                return;
            if (!Main.dedServ)
                for (int i = 0; i < 30; i++)
                    Dust.NewDustDirect(target.position, target.width, target.height, DustID.Ash, 0f, -1f, 0, default, 1.5f);
            player.ApplyDamageToNPC(target, target.life + target.defense * 2 + 10, 0f, 0, false);
        }
    }

    /// <summary>
    /// Wiki: Wind Turbine Blade.txt — thrust towards the cursor; after 3 thrusts, 1 s wait; a right click during
    /// the wait: big swing (blade +200%) and a homing tornado that ignores invulnerability. [choix] 3 s tornado
    /// at 100%, hitting every 5 frames.
    /// </summary>
    public class WindTurbineBlade : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 90;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 102;
            Item.height = 100;
            Item.rare = ItemRarityID.Cyan;
            Item.value = Item.sellPrice(gold: 10);
            Item.shoot = ModContent.ProjectileType<WindTurbineThrust>();
            Item.shootSpeed = 5f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            var mp = player.GetModPlayer<WikiWeaponsAAPlayer>();
            if (player.altFunctionUse == 2)
            {
                if (mp.TurbineCooldown <= 0)
                    return false;
                mp.TurbineCooldown = 0;
                mp.TurbineStabs = 0;
                Item.useStyle = ItemUseStyleID.Swing;
                Item.noMelee = Item.noUseGraphic = false;
                Item.useTime = Item.useAnimation = 24;
                Item.shoot = ModContent.ProjectileType<TurbineTornado>();
                return true;
            }
            if (mp.TurbineCooldown > 0)
                return false;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = Item.noUseGraphic = true;
            Item.useTime = Item.useAnimation = 10;
            Item.shoot = ModContent.ProjectileType<WindTurbineThrust>();
            if (++mp.TurbineStabs >= 3)
            {
                mp.TurbineStabs = 0;
                mp.TurbineCooldown = 60 + Item.useAnimation;
            }
            return true;
        }

        public override void ModifyItemScale(Player player, ref float scale)
        {
            if (player.altFunctionUse == 2 && player.itemAnimation > 0)
                scale *= 3f;
        }
    }

    /// <summary>
    /// Wiki: Xenon Cutlass.txt — sword that throws a stream of light blue slashes (~40 blocks), which go through blocks and
    /// pierce infinitely; Holy Flames 3 s. [choix] Slashes at 100%.
    /// </summary>
    public class XenonCutlass : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 112;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2.25f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 50;
            Item.height = 120;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 20);
            Item.shoot = ModContent.ProjectileType<XenonSlash>();
            Item.shootSpeed = 13f;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
    }
}

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Overloaded Combatant Blaster.txt — very high speed bullets, 15° spread; one onyx shot every 10
    /// bullets; Nightclear, Holy Flames, Evercold 5 s. [choix] Fire rate of 2 frames (the wiki says 1); onyx shot at 300%,
    /// 96 px explosion.
    /// </summary>
    public class OverloadedCombatantBlaster : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 200;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 2;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item11 with { Volume = 0.4f };
            Item.width = 112;
            Item.height = 50;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(platinum: 50);
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 30f;
            Item.useAmmo = AmmoID.Bullet;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var mp = player.GetModPlayer<Melee.WikiWeaponsAAPlayer>();
            Projectile.NewProjectile(source, position, velocity.RotatedByRandom(MathHelper.ToRadians(7.5f)), ModContent.ProjectileType<OverloadedBullet>(), damage, knockback, player.whoAmI);
            if (++mp.BlasterShots >= 10)
            {
                mp.BlasterShots = 0;
                Projectile.NewProjectile(source, position, velocity * 0.6f, ModContent.ProjectileType<OnyxBlast>(), damage * 3, knockback, player.whoAmI);
            }
            return false;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-20f, 0f);
    }

    /// <summary>
    /// Wiki: Revolvin' Mc'Coy.txt — 6 shots then it must reload; close shots grow stronger and stronger (x1.2; 1.4; 1.8;
    /// 2.2; 2.8; 3.5); bullets become cactus bullets that burst into thorns (45%); the last 2 are made of
    /// stone: Armor Crunch 5 s, burst into rocks (150%). [choix] Reload: right click or automatic 1.5 s after
    /// the 6th shot; "close" = less than 1 s between two shots, otherwise the series restarts at x1.2; 4 thorns / 3 rocks.
    /// </summary>
    public class RevolvinMcCoy : ModItem
    {
        private static readonly float[] Multipliers = { 1.2f, 1.4f, 1.8f, 2.2f, 2.8f, 3.5f };

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 865;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item41;
            Item.width = 56;
            Item.height = 36;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(platinum: 10);
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 20f;
            Item.useAmmo = AmmoID.Bullet;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            var mp = player.GetModPlayer<Melee.WikiWeaponsAAPlayer>();
            if (player.altFunctionUse == 2)
            {
                if (mp.McCoyShots > 0 && mp.McCoyReload <= 0)
                {
                    mp.McCoyReload = 60;
                    SoundEngine.PlaySound(SoundID.Item149, player.Center);
                }
                return false;
            }
            return mp.McCoyReload <= 0 && mp.McCoyShots < 6;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var mp = player.GetModPlayer<Melee.WikiWeaponsAAPlayer>();
            if (mp.McCoyChain <= 0)
                mp.McCoyStreak = 0;
            float mult = Multipliers[Math.Min(mp.McCoyStreak, 5)];
            bool stone = mp.McCoyShots >= 4;
            Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<CactusBullet>(), (int)(damage * mult), knockback, player.whoAmI, stone ? 1f : 0f);
            mp.McCoyShots++;
            mp.McCoyStreak++;
            mp.McCoyChain = 60;
            if (mp.McCoyShots >= 6)
                mp.McCoyReload = 90;
            return false;
        }
    }

    /// <summary>
    /// Wiki: Sister's Toy Rifle.txt — foam bullets that keep the effect of the bullet used; reloads after 6 shots;
    /// after a reload, the first 3 shots bounce to 5 enemies at most; 30% chance not to consume the
    /// ammo. [technique] The fired bullet is the real ammo (to keep its effect), drawn as foam.
    /// [choix] 1.5 s reload.
    /// </summary>
    public class SistersToyRifle : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 48;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 36;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 1f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item11;
            Item.width = 136;
            Item.height = 64;
            Item.scale = 0.6f;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 1, silver: 50);
            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 10f;
            Item.useAmmo = AmmoID.Bullet;
        }

        public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(10, 33);

        public override bool CanUseItem(Player player) => player.GetModPlayer<Melee.WikiWeaponsAAPlayer>().ToyReload <= 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var mp = player.GetModPlayer<Melee.WikiWeaponsAAPlayer>();
            var p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            var foam = p.GetGlobalProjectile<ToyRifleFoam>();
            foam.Foam = true;
            if (mp.ToyShots < 3)
            {
                foam.Bounces = 5;
                p.penetrate = Math.Max(p.penetrate, 1) + 5;
                p.usesLocalNPCImmunity = true;
                p.localNPCHitCooldown = -1;
            }
            if (++mp.ToyShots >= 6)
            {
                mp.ToyShots = 0;
                mp.ToyReload = 90;
            }
            return false;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-24f, 0f);
    }
}

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki: Ram's Revenge.txt — wand: a magic bolt; on an enemy, Wither 4 s (-20 defense); on an enemy or a
    /// block, a blood explosion (Burning Blood 1 s). [choix] 80 px explosion at 50%.
    /// </summary>
    public class RamsRevenge : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 375;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 12;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 10f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item72;
            Item.width = Item.height = 48;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 20);
            Item.shoot = ModContent.ProjectileType<RamBolt>();
            Item.shootSpeed = 12f;
        }
    }

    /// <summary>
    /// Wiki: Shading Manual.txt — creates an orb that circles the player in 2 s firing beams at enemies, then
    /// it must be cast again; Nightclear, Holy Flames, Evercold 5 s. [choix] One orb at a time; one beam every 12 frames.
    /// </summary>
    public class ShadingManual : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 440;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 35;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.knockBack = 0f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item8;
            Item.width = 40;
            Item.height = 56;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(platinum: 50);
            Item.shoot = ModContent.ProjectileType<ShadingOrb>();
            Item.shootSpeed = 0f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;
    }
}

namespace CalamityFandom.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// Wiki: Shadow's Descent.txt — shadow balls (5 at most) that ignore gravity and blocks, slow down then
    /// stop; once stopped, they release homing spirits and cover an area of shadow with growing damage;
    /// vanish after 50 hits or a long time; right click: clears all balls; Shadowflame 10 s. Stealth strike:
    /// the ball also emits pulses (Demon Flames 5 s, God Slayer Inferno 10 s, Nightwither 20 s, Shadowflame 30 s).
    /// [choix] 20 s lifetime; spirit (50%) every 30 frames; 160 px area at 10% then +10% per second (up to 100%);
    /// pulse (100%, 240 px) every 60 frames.
    /// </summary>
    public class ShadowsDescent : RogueWeapon
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 52;
            Item.damage = 212;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.knockBack = 4f;
            Item.useTime = Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = Item.noUseGraphic = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.shoot = ModContent.ProjectileType<ShadowBall>();
            Item.shootSpeed = 5f;
            Item.value = Item.sellPrice(gold: 40);
            Item.rare = ModContent.RarityType<HotPink>();
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.type == Item.shoot && p.owner == player.whoAmI)
                        p.Kill();
                return false;
            }
            return player.ownedProjectileCounts[Item.shoot] < 5;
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

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    public class WikiWeaponsAAPlayer : ModPlayer
    {
        public int TurbineStabs, TurbineCooldown, BlasterShots, McCoyShots, McCoyStreak, McCoyChain, McCoyReload, ToyShots, ToyReload;

        public override void PostUpdate()
        {
            if (TurbineCooldown > 0)
                TurbineCooldown--;
            if (McCoyChain > 0)
                McCoyChain--;
            if (McCoyReload > 0 && --McCoyReload == 0)
                McCoyShots = 0;
            if (ToyReload > 0)
                ToyReload--;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wither (Ram's Revenge; the wiki's "Wither" page redirects elsewhere): from the tooltips "Withered... Defense
    /// reduced by 20" and "Losing life...": -20 defense and 4 HP/s. [choix]
    /// </summary>
    public class Wither : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/Wither";

        public override void SetStaticDefaults() => Main.debuff[Type] = true;

        public override void Update(NPC npc, ref int buffIndex) => npc.GetGlobalNPC<WikiDebuffsAANPC>().Wither = true;
    }

    /// <summary>Shred (Tendon Tides): 5 HP/s per stack, 64 stacks at most; stacks drop with the debuff.</summary>
    public class TendonShred : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/TendonShred";

        public override void SetStaticDefaults() => Main.debuff[Type] = true;

        public override void Update(NPC npc, ref int buffIndex)
        {
            var g = npc.GetGlobalNPC<WikiDebuffsAANPC>();
            g.Shredded = true;
            if (npc.buffTime[buffIndex] <= 1)
                g.ShredStacks = 0;
        }
    }

    public class WikiDebuffsAANPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool Wither, Shredded;
        public int ShredStacks;

        public override void ResetEffects(NPC npc) => Wither = Shredded = false;

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            int loss = (Wither ? 8 : 0) + (Shredded ? 10 * Math.Max(1, ShredStacks) : 0);
            if (loss == 0)
                return;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            npc.lifeRegen -= loss;
            damage = Math.Max(damage, loss / 8);
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (Wither)
                modifiers.Defense.Flat -= 20f;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Weapons1119aa
{
    /// <summary>Meridian spear: held, goes towards the cursor spinning, drops stars; hits: essences and swords.</summary>
    public class MeridianSpear : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Melee/MeridianSpear";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 90;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
            Projectile.scale = 0.7f;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.channel || owner.dead || owner.noItems || owner.CCed)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            owner.itemTime = owner.itemAnimation = 2;
            if (Projectile.owner == Main.myPlayer)
            {
                Vector2 want = (Main.MouseWorld - Projectile.Center) * 0.15f;
                if (want.Length() > 26f)
                    want = want.SafeNormalize(Vector2.Zero) * 26f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.3f);
                Projectile.netUpdate = Projectile.ai[1]++ % 10 == 0;
            }
            Projectile.rotation += 0.45f;
            owner.ChangeDir(Projectile.Center.X > owner.Center.X ? 1 : -1);
            if (Projectile.owner == Main.myPlayer && ++Projectile.ai[0] % 10 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(6f, 6f), ModContent.ProjectileType<GalaxianStar>(),
                    Projectile.damage / 5, 1f, Projectile.owner);
            if (Projectile.localAI[0] > 0f)
                Projectile.localAI[0]--;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            var source = Projectile.GetSource_FromThis();
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(source, target.Center, Main.rand.NextVector2CircularEdge(14f, 14f), ModContent.ProjectileType<VoidEssence>(), (int)(Projectile.damage * 0.3f), 1f, Projectile.owner);
            if (Projectile.localAI[0] > 0f)
                return;
            Projectile.localAI[0] = 20f;
            for (int i = -2; i <= 2; i++)
                Projectile.NewProjectile(source, target.Center + new Vector2(i * 70f, -600f), Vector2.UnitY * 24f, ModContent.ProjectileType<MeridianSword>(), Projectile.damage / 2, 2f, Projectile.owner);
        }
    }

    /// <summary>Meridian galactic star (20%): slows down and homes on enemies.</summary>
    public class GalaxianStar : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Melee/GalaxianStar";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Dart.Home(Projectile, Dart.Closest(Projectile.Center, 600f), 14f, 18f);
            Projectile.rotation += 0.2f;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 150);
    }

    /// <summary>Meridian void essence (30%): flies straight, pierces 2 times.</summary>
    public class VoidEssence : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Melee/VoidEssence";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.scale = 0.7f;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override Color? GetAlpha(Color lightColor) => new Color(200, 150, 255, 120);
    }

    /// <summary>Sword falling from the sky (Meridian, 50%): goes through blocks.</summary>
    public class MeridianSword : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/Meridian";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.scale = 0.4f;
            Projectile.alpha = 80;
        }

        public override void AI() => Projectile.rotation = MathHelper.PiOver4 * 3f;
    }

    public class StratoctrineSpearProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/StratoctrineSpear";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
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

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 180);
    }

    /// <summary>Stratoctrine Spear flying blade: 3 s, rushes at enemies, Nightwither 3 s.</summary>
    public class StctrineBlade : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Melee/StctrineBlade";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 10f)
                Dart.Home(Projectile, Dart.Closest(Projectile.Center, 700f), 16f, 12f);
            Projectile.rotation += 0.3f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 180);
    }

    /// <summary>Tendon Tides disk: pierces 10 times then bursts; Shred 6 s (10%, or on each critical hit, which stacks).</summary>
    public class TendonDisk : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/TendonTides";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 10;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
            Projectile.scale = 0.5f;
        }

        public override void AI() => Projectile.rotation += 0.4f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            var g = target.GetGlobalNPC<WikiDebuffsAANPC>();
            if (hit.Crit || Main.rand.NextBool(10))
            {
                target.AddBuff(ModContent.BuffType<TendonShred>(), 360);
                g.ShredStacks = Math.Min(64, g.ShredStacks + 1);
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
                for (int i = 0; i < 15; i++)
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, 0f, 0f, 0, default, 1.5f).velocity *= 2f;
        }
    }

    /// <summary>Wind Turbine Blade thrust: the blade goes towards the cursor and comes back (10 frames).</summary>
    public class WindTurbineThrust : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/WindTurbineBlade";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.scale = 0.6f;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            float t = 1f - Math.Abs(Projectile.timeLeft - 5f) / 5f;
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX * owner.direction);
            Projectile.Center = owner.MountedCenter + dir * (20f + 60f * t);
            Projectile.rotation = dir.ToRotation() + MathHelper.PiOver4;
            owner.ChangeDir(dir.X > 0 ? 1 : -1);
            owner.heldProj = Projectile.whoAmI;
        }
    }

    /// <summary>Wind Turbine Blade tornado: 3 s, homes on enemies, hits every 5 frames.</summary>
    public class TurbineTornado : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 80;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override void AI()
        {
            Dart.Home(Projectile, Dart.Closest(Projectile.Center, 700f), 8f, 20f);
            if (!Main.dedServ)
                for (int i = 0; i < 3; i++)
                {
                    float h = Main.rand.NextFloat();
                    Vector2 pos = Projectile.Bottom - new Vector2((float)Math.Sin(Main.GlobalTimeWrappedHourly * 12f + h * 10f) * 20f * h, h * 80f);
                    Dust.NewDustPerfect(pos, DustID.Cloud, Vector2.Zero, 100, default, 1.2f).noGravity = true;
                }
        }
    }

    /// <summary>Xenon Cutlass slash: goes through blocks, pierces infinitely, ~40 blocks; Holy Flames 3 s.</summary>
    public class XenonSlash : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.LightBeam;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 50;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

        public override Color? GetAlpha(Color lightColor) => new Color(120, 220, 255, 100);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
    }

    public class OverloadedBullet : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BulletHighVelocity;

        public static void Debuffs(NPC target)
        {
            target.AddBuff(ModContent.BuffType<Nightclear>(), 300);
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 300);
            target.AddBuff(ModContent.BuffType<Evercold>(), 300);
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 2;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Debuffs(target);
    }

    /// <summary>Overloaded Combatant Blaster onyx shot (300%): explodes over 96 px.</summary>
    public class OnyxBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 1.6f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => OverloadedBullet.Debuffs(target);

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            var p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<Blast>(), Projectile.damage / 2, 0f,
                Projectile.owner, 96f, DustID.Shadowflame, ModContent.BuffType<Nightclear>());
            p.DamageType = DamageClass.Ranged;
        }
    }

    /// <summary>Revolvin' Mc'Coy cactus bullet: ai[0] 1 = stone (Armor Crunch 5 s, 3 rocks at 150%), otherwise 4 thorns at 45%.</summary>
    public class CactusBullet : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BulletHighVelocity;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 1;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override Color? GetAlpha(Color lightColor) => Projectile.ai[0] == 1f ? new Color(150, 150, 150) : new Color(100, 200, 80);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] == 1f)
                target.AddBuff(ModContent.BuffType<ArmorCrunch>(), 300);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f }, Projectile.Center);
            if (Projectile.owner != Main.myPlayer)
                return;
            bool stone = Projectile.ai[0] == 1f;
            int n = stone ? 3 : 4;
            // Weapon damage (without the series multiplier): the projectile already carries that multiplier
            int baseDamage = Projectile.damage;
            for (int i = 0; i < n; i++)
            {
                var p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(8f, 8f),
                    ModContent.ProjectileType<CactusSpine>(), (int)(baseDamage * (stone ? 1.5f : 0.45f)), 2f, Projectile.owner, stone ? 1f : 0f);
                p.scale = stone ? 1.6f : 1f;
            }
        }
    }

    /// <summary>Revolvin' Mc'Coy thorn (ai[0] = 0) or sharp rock (ai[0] = 1, drawn grey and bigger).</summary>
    public class CactusSpine : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PineNeedleFriendly;

        public override Color? GetAlpha(Color lightColor) => Projectile.ai[0] == 1f ? new Color(140, 140, 140) : null;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.15f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }
    }

    /// <summary>Sister's Toy Rifle bullets: drawn as foam; the first 3 after a reload bounce towards another enemy.</summary>
    public class ToyRifleFoam : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool Foam;
        public int Bounces;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Bounces <= 0)
                return;
            Bounces--;
            NPC next = Dart.Closest(projectile.Center, 500f, target.whoAmI);
            if (next != null)
                projectile.velocity = (next.Center - projectile.Center).SafeNormalize(Vector2.UnitX) * projectile.velocity.Length();
        }

        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            if (!Foam)
                return true;
            Texture2D tex = ModContent.Request<Texture2D>("CalamityFandom/Content/Projectiles/Ranged/FoamDart").Value;
            Main.EntitySpriteDraw(tex, projectile.Center - Main.screenPosition, null, lightColor, projectile.velocity.ToRotation(), tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Ram's Revenge bolt: Wither 4 s; blood explosion (80 px, 50%, Burning Blood 1 s) on an enemy or a block.</summary>
    public class RamBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.Blood, Vector2.Zero, 0, default, 1.4f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Wither>(), 240);

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            var p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<Blast>(), Projectile.damage / 2, 0f,
                Projectile.owner, 80f, DustID.Blood, ModContent.BuffType<BurningBlood>());
            p.DamageType = DamageClass.Magic;
        }
    }

    /// <summary>Shading Manual orb: one turn around the player in 2 s, one beam every 12 frames.</summary>
    public class ShadingOrb : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Magic/ShadingOrb";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            float angle = MathHelper.TwoPi * (120 - Projectile.timeLeft) / 120f;
            Projectile.Center = owner.Center + angle.ToRotationVector2() * 90f;
            Lighting.AddLight(Projectile.Center, 0.4f, 0.3f, 0.7f);
            if (Projectile.owner != Main.myPlayer || Projectile.timeLeft % 12 != 0)
                return;
            NPC target = Dart.Closest(Projectile.Center, 900f);
            if (target != null)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 18f,
                    ModContent.ProjectileType<ShadingBeam>(), Projectile.damage, 0f, Projectile.owner);
        }
    }

    public class ShadingBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 3;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Vector2.Zero, 100, default, 1.1f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => OverloadedBullet.Debuffs(target);
    }

    /// <summary>
    /// Shadow's Descent shadow ball: slows down and stops; once stopped: spirits (50%) every 30 frames, 160 px area
    /// with growing damage, pulses as a stealth strike; 50 hits or 20 s. Shadowflame 10 s.
    /// </summary>
    public class ShadowBall : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ShadowFlame;

        private int hits;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1200;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
            => Projectile.ai[0] >= 60f ? Vector2.Distance(targetHitbox.Center.ToVector2(), Projectile.Center) < 80f : projHitbox.Intersects(targetHitbox);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[0] >= 60f)
                modifiers.SourceDamage *= Math.Min(1f, 0.1f + 0.1f * (Projectile.ai[0] - 60f) / 60f);
        }

        public override void AI()
        {
            Projectile.ai[0]++;
            if (Projectile.ai[0] < 60f)
                Projectile.velocity *= 0.96f;
            else
                Projectile.velocity = Vector2.Zero;
            if (!Main.dedServ)
            {
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 1.4f).noGravity = true;
                if (Projectile.ai[0] >= 60f)
                    Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(80f, 80f), DustID.Shadowflame, Vector2.Zero, 150, default, 1f).noGravity = true;
            }
            if (Projectile.ai[0] < 60f || Projectile.owner != Main.myPlayer)
                return;
            var source = Projectile.GetSource_FromThis();
            if (Projectile.ai[0] % 30 == 0)
                Projectile.NewProjectile(source, Projectile.Center, Main.rand.NextVector2CircularEdge(6f, 6f), ModContent.ProjectileType<ShadowSpirit>(), Projectile.damage / 2, 1f, Projectile.owner);
            if (Projectile.Calamity().stealthStrike && Projectile.ai[0] % 60 == 0)
                Projectile.NewProjectile(source, Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ShadowPulse>(), Projectile.damage, 0f, Projectile.owner);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 600);
            if (++hits >= 50)
                Projectile.Kill();
        }
    }

    /// <summary>Shadow spirit (50%): homes on enemies, Shadowflame 10 s.</summary>
    public class ShadowSpirit : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Dart.Home(Projectile, Dart.Closest(Projectile.Center, 700f), 11f, 14f);
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 1.2f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.ShadowFlame, 600);
    }

    /// <summary>Dark pulse (stealth strike): 240 px; Demon Flames 5 s, God Slayer Inferno 10 s, Nightwither 20 s, Shadowflame 30 s.</summary>
    public class ShadowPulse : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 240;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f && !Main.dedServ)
                for (int i = 0; i < 40; i++)
                    Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Main.rand.NextVector2CircularEdge(10f, 10f), 100, default, 1.6f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<DemonicFlames>(), 300);
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 600);
            target.AddBuff(ModContent.BuffType<Nightwither>(), 1200);
            target.AddBuff(BuffID.ShadowFlame, 1800);
        }
    }
}
