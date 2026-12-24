using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityFandom.Content.Projectiles.WikiBG;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

// Batch BG (29/11): 18 wiki weapons with a short page (infobox values, behaviours from the prose).
// Sources not yet in the game (TODO with them): the Collector and its Blueprints (Hand Hook, Wrenching whip,
// Wrecking Ball, Flint), The General (Winter Breeze, Christmas Carol), the Wet Rat (The Watered Pew Pew), the Sloome
// (Elusive Feather), The Wall of Bronze (A M S), XP-00 Hypnos (Neuraze), Sodis (Reactor Accelerator).

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Plumage Pow.txt — Godseeker flail: throws Yharim's severed head, which fires circles of auric bolts.
    /// [choix] 8 bolts (30% damage) every 15 frames while the head is out; 18 frames on the way out.
    /// </summary>
    public class PlumagePow : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 400;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 10f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 32;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(platinum: 2);
            Item.shoot = ModContent.ProjectileType<PlumageHead>();
            Item.shootSpeed = 30f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;
    }

    /// <summary>
    /// Wiki: Venus Flytrap.txt — Hardmode glaive; each hit inflicts Accelerated Photosynthesis 3 s (the tooltip says
    /// "Accelerated Metamorphosis", the infobox Accelerated Photosynthesis). Page without a source.
    /// </summary>
    public class VenusFlytrap : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 225;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 44;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 15);
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.RainbowMk2, 0f, 0f, 100, Main.hslToRgb(Main.GlobalTimeWrappedHourly % 1f, 1f, 0.6f), 0.8f).noGravity = true;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Buffs.AcceleratedPhotosynthesis>(), 180);
    }

    /// <summary>
    /// Wiki: Wrecking Ball.txt — wrecking ball swung like a sword; each hit makes more balls fall from the
    /// sky, with rogue or ranged damage. [choix] 2 balls at 50%, one chance in two for each class.
    /// </summary>
    public class WreckingBall : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 247;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 48;
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = Item.sellPrice(gold: 25);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            for (int i = 0; i < 2; i++)
            {
                Vector2 from = target.Center + new Vector2(Main.rand.NextFloat(-120f, 120f), -600f);
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), from, (target.Center - from).SafeNormalize(Vector2.UnitY) * 16f,
                    ModContent.ProjectileType<FallingWreckingBall>(), Item.damage / 2, 6f, player.whoAmI, Main.rand.Next(2));
            }
        }
    }

    /// <summary>
    /// Wiki: Hand Hook.txt — enemies hit are thrown behind the player; if they hit a block during that
    /// time, they take the weapon's damage twice more. [choix] Speed 16, 1 s window, not bosses or
    /// enemies immune to knockback. [technique] Computed on the striking player's side.
    /// </summary>
    public class HandHook : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 63;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 48;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 10);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.boss || target.knockBackResist <= 0f || player.whoAmI != Main.myPlayer)
                return;
            target.velocity = new Vector2(-player.direction * 16f, -5f);
            target.netUpdate = true;
            var fling = target.GetGlobalNPC<HandHookFling>();
            fling.Time = 60;
            fling.Damage = player.GetWeaponDamage(Item) * 2;
        }
    }

    public class HandHookFling : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public int Time, Damage;

        public override void PostAI(NPC npc)
        {
            if (Time <= 0)
                return;
            Time--;
            if (npc.noTileCollide || !(npc.collideX || (npc.collideY && Time < 55)))
                return;
            Time = 0;
            npc.SimpleStrikeNPC(Damage, -Math.Sign(npc.velocity.X), false, 0f, DamageClass.Melee);
            SoundEngine.PlaySound(SoundID.NPCHit18, npc.Center);
        }
    }

    /// <summary>
    /// Wiki: Gel Sword.txt — the sword and its purple gel wave inflict Slime 5 s; the wave pierces once, goes through
    /// blocks and slows down after the first enemy. "Craftable" page without a recipe in the registers: no source.
    /// </summary>
    public class GelSword : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 14;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 29;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5.25f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 62;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 2, silver: 40);
            Item.shoot = ModContent.ProjectileType<GelSlash>();
            Item.shootSpeed = 9f;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.t_Slime, 0f, 0f, 120, new Color(170, 90, 255), 1.1f);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Slimed, 300);
    }

    /// <summary>
    /// Wiki: Flint.txt — a flame appears at the player's feet on each hit (On Fire! 5 s); held, it charges an attack at
    /// 156 damage that sends a wave of fire along the ground. Armor Crunch 2 s on contact. [choix] Charge = button held
    /// 1.5 s: the next hit is charged (damage x2 and wave), then the charge starts over; flame at 50%.
    /// The page says the Flint opens The Exosphere (not in the game yet).
    /// </summary>
    public class Flint : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 78;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 27;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 48;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 7, silver: 20);
            Item.shoot = ModContent.ProjectileType<FlintFlame>();
            Item.shootSpeed = 12f;
        }

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            if (player.GetModPlayer<FlintPlayer>().ChargedSwing)
                damage *= 2f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var fp = player.GetModPlayer<FlintPlayer>();
            Projectile.NewProjectile(source, player.Bottom - new Vector2(0f, 12f), Vector2.Zero, type, damage / 2, 0f, player.whoAmI);
            if (fp.ChargedSwing)
            {
                Projectile.NewProjectile(source, player.Bottom - new Vector2(0f, 16f), new Vector2(player.direction * 10f, 0f), ModContent.ProjectileType<FlintWave>(), damage, knockback, player.whoAmI);
                SoundEngine.PlaySound(SoundID.Item74, player.Center);
                fp.Hold = 0;
                fp.ChargedSwing = false;
            }
            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.ArmorCrunch>(), 120);
    }

    public class FlintPlayer : ModPlayer
    {
        public int Hold;
        public bool ChargedSwing;

        public override void PostUpdate()
        {
            if (Player.HeldItem.type != ModContent.ItemType<Flint>() || !Player.controlUseItem)
            {
                Hold = 0;
                return;
            }
            if (++Hold >= 90 && !ChargedSwing)
            {
                ChargedSwing = true;
                for (int i = 0; i < 12; i++)
                    Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2CircularEdge(30f, 30f), DustID.Torch, Vector2.Zero, 0, default, 1.6f).noGravity = true;
            }
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Summon
{
    /// <summary>
    /// Wiki: Ore Spawner Staff.txt — sentry: a buried antlion that deals no damage; every 20 s, it digs
    /// and comes out dropping a random ore, from any point of the progression. [choix] 3 to 8 ores;
    /// list: vanilla and Calamity ores. Wiki recipe (Antlion Bars, not in the game yet).
    /// </summary>
    public class OreSpawnerStaff : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 0;
            Item.DamageType = DamageClass.Summon;
            Item.sentry = true;
            Item.mana = 10;
            Item.useTime = Item.useAnimation = 34;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item44;
            Item.width = 18;
            Item.height = 15;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 20);
            Item.shoot = ModContent.ProjectileType<AntlionBurrower>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, 0, 0f, player.whoAmI);
            player.UpdateMaxTurrets();
            return false;
        }
    }

    /// <summary>
    /// Wiki: Christmas Carol.txt — sentry: a bell floats in place; hit by a whip, it sends a circular sound
    /// wave that grows up to 300 blocks and quickly hurts the enemies inside it. [choix] One wave per
    /// second at most; the wave reaches 300 blocks in 2 s, one hit every 6 frames.
    /// </summary>
    public class ChristmasCarol : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 205;
            Item.DamageType = DamageClass.Summon;
            Item.sentry = true;
            Item.mana = 10;
            Item.useTime = Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 10f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item44;
            Item.width = Item.height = 58;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 10);
            Item.shoot = ModContent.ProjectileType<CarolBell>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int p = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
            if (Main.projectile.IndexInRange(p))
                Main.projectile[p].originalDamage = Item.damage;
            player.UpdateMaxTurrets();
            return false;
        }
    }

    /// <summary>
    /// Wiki: Wrenching whip.txt — whip: 12 tag; pulls enemies that are not bosses towards the player.
    /// [choix] Rarity missing from the infobox: Pink (Hardmode, Collector); pull speed 12.
    /// </summary>
    public class WrenchingWhip : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<WrenchingWhipProj>(), 46, 5f, 4f, 14);
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 5);
            Item.autoReuse = true;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki: Winter Breeze.txt — automatic bow: the fired arrow and a spray of 5 ice arrows that shatter on
    /// impact (Frostburn 5 s). [choix] Spray of ±0.25 rad, ice arrows at 50%.
    /// </summary>
    public class WinterBreeze : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 120;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item5;
            Item.width = 42;
            Item.height = 98;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.buyPrice(gold: 80);
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 16f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 5; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.Lerp(-0.25f, 0.25f, i / 4f)) * Main.rand.NextFloat(0.9f, 1.05f),
                    ModContent.ProjectileType<WinterIcicle>(), damage / 2, knockback, player.whoAmI);
            return true;
        }
    }

    /// <summary>
    /// Wiki: Dart Sun.txt (Godterminal Infernatory Blaster in the recipes) — fires a dart and 5 fireballs that
    /// turn at random for 3 s then home on enemies (God Slayer Inferno 5 s). [choix] Balls at 50%; the
    /// dart fired is the ammo (no "God Slayer Dart" in the game).
    /// </summary>
    public class DartSun : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 140;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item63;
            Item.width = 76;
            Item.height = 54;
            Item.scale = 0.6f;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(platinum: 5);
            Item.useAmmo = AmmoID.Dart;
            Item.shoot = ProjectileID.PoisonDartBlowgun;
            Item.shootSpeed = 32f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 5; i++)
                Projectile.NewProjectile(source, position, velocity.SafeNormalize(Vector2.UnitX).RotatedByRandom(1.2f) * 9f, ModContent.ProjectileType<GodterminalFireball>(),
                    damage / 2, knockback / 2f, player.whoAmI, 0f, Main.rand.NextFloat(-0.05f, 0.05f));
            return true;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-10f, 0f);
    }

    /// <summary>
    /// Wiki: Reactor Accelerator.txt — bow: the fired arrow, a cyan ice arrow that circles around it and leaves
    /// a Reactive Explosion on contact (Reactive Flames 4 s), and 2 stones that circle around the ice arrow and
    /// ricochet. [choix] 80 px explosion at full damage; stones at 50%, released when the ice arrow dies,
    /// 3 bounces. Rarity "C3" = CalamityRed (like the Ghoststreaker).
    /// </summary>
    public class ReactorAccelerator : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1400;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 20f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item5;
            Item.width = 52;
            Item.height = 61;
            Item.scale = 0.7f;
            Item.rare = ModContent.RarityType<CalamityRed>();
            Item.value = Item.sellPrice(platinum: 1);
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 50f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int main = Projectile.NewProjectile(source, position, velocity * 0.5f, type, damage, knockback, player.whoAmI);
            int ice = Projectile.NewProjectile(source, position, velocity * 0.5f, ModContent.ProjectileType<WaterfreezeArrow>(), damage, knockback, player.whoAmI, main);
            for (int i = 0; i < 2; i++)
                Projectile.NewProjectile(source, position, velocity * 0.5f, ModContent.ProjectileType<ReactorStone>(), damage / 2, knockback / 2f, player.whoAmI, ice, i * MathHelper.Pi);
            return false;
        }
    }

    /// <summary>
    /// Wiki: Outplanetary Dartshooter.txt — 4 homing darts: Holy Flames, Frostburn, Plague and Brimstone Flames,
    /// plus Elemental Mix 2 s (infobox). [choix] One dart per debuff, 3 s each; spray of ±0.12 rad.
    /// </summary>
    public class OutplanetaryDartshooter : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 60;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item63;
            Item.width = 84;
            Item.height = 34;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(platinum: 1);
            Item.useAmmo = AmmoID.Dart;
            Item.shoot = ProjectileID.PoisonDartBlowgun;
            Item.shootSpeed = 32f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.Lerp(-0.12f, 0.12f, i / 3f)) * 0.5f, ModContent.ProjectileType<OutplanetaryDart>(), damage, knockback, player.whoAmI, i);
            return false;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-12f, 0f);
    }
}

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki: Vehement Gemstone.txt — fires 15 beams of every colour at enemies, up to 10 enemies within a
    /// radius of one screen; 66 mana per attack, none if there is no enemy. [choix] 1000 px radius; without an enemy, the
    /// spray goes towards the cursor. Wiki rarity "C4".
    /// </summary>
    public class VehementGemstone : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 6666;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 66;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item72;
            Item.width = 34;
            Item.height = 28;
            Item.rare = ModContent.RarityType<Rarities.RarityC4>();
            Item.value = Item.sellPrice(platinum: 66, gold: 66);
            Item.shoot = ModContent.ProjectileType<GemRay>();
            Item.shootSpeed = 1f;
        }

        public static List<NPC> Targets(Player player) => Main.npc.Where(n => n.CanBeChasedBy() && n.Distance(player.Center) < 1000f)
            .OrderBy(n => n.Distance(player.Center)).Take(10).ToList();

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (Targets(player).Count == 0)
                mult = 0f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var targets = Targets(player);
            for (int i = 0; i < 15; i++)
            {
                Vector2 aim = targets.Count > 0 ? targets[i % targets.Count].Center : Main.MouseWorld;
                Vector2 dir = (aim - position).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.Lerp(-0.3f, 0.3f, i / 14f));
                Projectile.NewProjectile(source, position, dir * 14f, type, damage, knockback, player.whoAmI, targets.Count > 0 ? targets[i % targets.Count].whoAmI : -1, i / 15f);
            }
            return false;
        }
    }

    /// <summary>
    /// Wiki: Neuraze.txt — charges while the button is held; on release, a beam whose size and damage
    /// grow with the charge, up to one minute: ~2000 times the damage and ~10 blocks wide at full charge.
    /// [choix] Damage x(1 + 1999 t/60 s), width from 16 to 160 px, linear; 20 mana at the start of the charge.
    /// </summary>
    public class Neuraze : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 125;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 20;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 8f;
            Item.UseSound = SoundID.Item13;
            Item.width = 65;
            Item.height = 30;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<NeurazeHold>();
            Item.shootSpeed = 1f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;
    }

    /// <summary>
    /// Wiki: A M S.txt — reusable bomb (same properties as a Bomb), mana only; unalterable stats, no
    /// modifier.
    /// </summary>
    public class AMS : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 100;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 12;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 0f;
            Item.UseSound = SoundID.Item1;
            Item.width = 36;
            Item.height = 34;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 30, silver: 24);
            Item.shoot = ProjectileID.Bomb;
            Item.shootSpeed = 5f;
        }

        public override bool? PrefixChance(int pre, UnifiedRandom rand) => false;

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage) => damage = StatModifier.Default;

        public override void ModifyWeaponKnockback(Player player, ref StatModifier knockback) => knockback = StatModifier.Default;

        public override void ModifyWeaponCrit(Player player, ref float crit) => crit = 0f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int p = Projectile.NewProjectile(source, position, velocity, type, 100, 0f, player.whoAmI);
            if (Main.projectile.IndexInRange(p))
                Main.projectile[p].DamageType = DamageClass.Magic;
            return false;
        }
    }

    /// <summary>
    /// Wiki: The Watered Pew Pew.txt — very quickly fires a wide spray of small short-range bubbles (Crush Depth 5 s).
    /// [choix] 3 bubbles per shot, ±0.35 rad, 20 frames of life.
    /// </summary>
    public class TheWateredPewPew : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 32;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 12;
            Item.useTime = Item.useAnimation = 2;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item85 with { Volume = 0.3f, MaxInstances = 3 };
            Item.width = 30;
            Item.height = 18;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(platinum: 25);
            Item.shoot = ModContent.ProjectileType<WateredPopPop>();
            Item.shootSpeed = 13f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.35f) * Main.rand.NextFloat(0.8f, 1.2f), type, damage, knockback, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Classless
{
    /// <summary>
    /// Wiki: Elusive Feather.txt — an aura around the player for half a second: each enemy hit receives almost
    /// every damaging debuff (5 s). [choix] use 20 (missing from the infobox); 120 px aura; debuffs: the damaging
    /// Calamity ones and the vanilla ones (fire, frost, poisons, Shadowflame...). Exo Annihilate
    /// is the one of the Slimy Wisdom Tooth.
    /// </summary>
    public class ElusiveFeather : ModItem
    {
        private static readonly string[] CalamityDebuffs =
        {
            "AstralInfectionDebuff", "BanishingFire", "BrainRot", "BrimstoneFlames", "BurningBlood", "CrushDepth", "Dragonfire", "ElementalMix",
            "GodSlayerInferno", "HolyFlames", "HolyInferno", "Irradiated", "MiracleBlight", "Nightwither", "Plague", "RiptideDebuff", "SagePoison",
            "Shadowflame", "SulphuricPoisoning", "Vaporfied", "VulnerabilityHex", "Voidfrost", "Laceration", "HeavyBleeding", "Shred", "Withered",
            "DemonicFlames", "SearingLava", "StaticDischarge", "VermillionFlux",
        };

        private static readonly int[] VanillaDebuffs =
        {
            BuffID.OnFire, BuffID.OnFire3, BuffID.Frostburn, BuffID.Frostburn2, BuffID.CursedInferno, BuffID.Poisoned, BuffID.Venom,
            BuffID.ShadowFlame, BuffID.Daybreak, BuffID.Bleeding,
        };

        public static IEnumerable<int> Debuffs()
        {
            foreach (int b in VanillaDebuffs)
                yield return b;
            foreach (string n in CalamityDebuffs)
                if (ModContent.TryFind<ModBuff>("CalamityMod", n, out var buff))
                    yield return buff.Type;
            yield return ModContent.BuffType<global::CalamityFandom.Content.Buffs.ExoAnnihilate>();
        }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1;
            Item.DamageType = DamageClass.Default;
            Item.crit = -3;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item8;
            Item.width = 34;
            Item.height = 46;
            Item.rare = ItemRarityID.Cyan;
            Item.value = 0;
            Item.shoot = ModContent.ProjectileType<ElusiveAura>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, 0f, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki: Reactive Flames.txt — no regeneration; player -45 HP/s and -50% damage reduction; enemy
    /// -350 HP/s. Inflicted for now by the Reactor Accelerator.
    /// </summary>
    public class ReactiveFlames : WikiDebuff
    {
        protected override int PlayerLoss => 45;
        protected override int NPCLoss => 350;

        protected override void UpdatePlayer(Player player) => player.endurance -= 0.5f;

        protected override void UpdateNPC(NPC npc, int buffTime)
        {
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.IceTorch, 0f, -1.5f, 100, default, 1.2f).noGravity = true;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.WikiBG
{
    /// <summary>Plumage Pow Yharim head: out, back, circles of auric bolts.</summary>
    public class PlumageHead : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.ai[0]++;
            if (Projectile.ai[0] > 18f)
            {
                Projectile.velocity = Projectile.SafeDirectionTo(owner.Center) * 30f;
                if (Projectile.Distance(owner.Center) < 30f)
                    Projectile.Kill();
            }
            else
                Projectile.velocity *= 0.93f;
            Projectile.rotation += 0.3f * owner.direction;
            owner.itemTime = owner.itemAnimation = 2;
            owner.ChangeDir(Projectile.Center.X > owner.Center.X ? 1 : -1);
            if (Projectile.owner == Main.myPlayer && Projectile.ai[0] % 15f == 1f)
                for (int i = 0; i < 8; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (i / 8f * MathHelper.TwoPi).ToRotationVector2() * 8f, ModContent.ProjectileType<AuricBolt>(),
                        (int)(Projectile.damage * 0.3f), 1f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            Vector2 diff = Projectile.Center - owner.MountedCenter;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, owner.MountedCenter - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 200, 80),
                diff.ToRotation(), new Vector2(0f, 0.5f), new Vector2(diff.Length(), 3f), SpriteEffects.None);
            return true;
        }
    }

    /// <summary>Auric bolt (Plumage Pow): slightly homing.</summary>
    public class AuricBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 400f, 10f, 30f);
            Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Vector2.Zero, 0, default, 1.2f);
            d.noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Electrified, 120);
    }

    /// <summary>Ball falling from the sky (Wrecking Ball): ai[0] = 0 rogue, 1 ranged.</summary>
    public class FallingWreckingBall : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/WreckingBall";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.scale = 0.7f;
        }

        public override void OnSpawn(IEntitySource source) => Projectile.DamageType = Projectile.ai[0] == 0f ? ModContent.GetInstance<RogueDamageClass>() : DamageClass.Ranged;

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            if (Projectile.timeLeft < 90)
                Projectile.tileCollide = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item70 with { Volume = 0.5f }, Projectile.Center);
            for (int i = 0; i < 8; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Iron);
        }
    }

    /// <summary>Gel wave (Gel Sword): pierces once, goes through blocks, slows down after the first enemy, Slime 5 s.</summary>
    public class GelSlash : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.alpha = 60;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0f, 0f, 120, new Color(170, 90, 255), 1f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Slimed, 300);
            Projectile.velocity *= 0.5f;
        }
    }

    /// <summary>Flame at the player's feet (Flint): On Fire! 5 s.</summary>
    public class FlintFlame : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 45;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            for (int i = 0; i < 2; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, -2f, 0, default, 1.5f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 300);
    }

    /// <summary>Charged Flint fire wave: runs along the ground (gravity), dies against a wall.</summary>
    public class FlintWave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 90;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.6f, 12f);
            for (int i = 0; i < 3; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, -3f, 0, default, 2f).noGravity = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                return true;
            Projectile.velocity.Y = 0f;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 300);
    }

    /// <summary>Ore Spawner Staff antlion: placed on the ground; every 20 s, digs for 1 s then comes out with an ore.</summary>
    public class AntlionBurrower : ModProjectile
    {
        private static readonly int[] VanillaOres =
        {
            ItemID.CopperOre, ItemID.TinOre, ItemID.IronOre, ItemID.LeadOre, ItemID.SilverOre, ItemID.TungstenOre, ItemID.GoldOre, ItemID.PlatinumOre,
            ItemID.Meteorite, ItemID.DemoniteOre, ItemID.CrimtaneOre, ItemID.Hellstone, ItemID.CobaltOre, ItemID.PalladiumOre, ItemID.MythrilOre,
            ItemID.OrichalcumOre, ItemID.AdamantiteOre, ItemID.TitaniumOre, ItemID.ChlorophyteOre, ItemID.LunarOre,
        };

        private static readonly string[] CalamityOres =
            { "AerialiteOre", "CryonicOre", "PerennialOre", "ScoriaOre", "AstralOre", "UelibloomOre", "AuricOre", "HallowedOre", "InfernalSuevite", "ExodiumCluster" };

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.sentry = true;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
        }

        public override bool? CanDamage() => false;

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override void AI()
        {
            Projectile.velocity.X = 0f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 10f);
            Projectile.ai[0]++;
            if (Projectile.ai[0] >= 1200f)
            {
                // Digging: vanishes for one second
                Projectile.alpha = Math.Min(255, Projectile.alpha + 20);
                if (Main.rand.NextBool(2))
                    Dust.NewDust(Projectile.BottomLeft - new Vector2(0f, 8f), Projectile.width, 8, DustID.Sand);
                if (Projectile.ai[0] >= 1260f)
                {
                    Projectile.ai[0] = 0f;
                    Projectile.alpha = 0;
                    DropOre();
                }
            }
        }

        private void DropOre()
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            var pool = new List<int>(VanillaOres);
            foreach (string n in CalamityOres)
                if (ModContent.TryFind<ModItem>("CalamityMod", n, out var ore))
                    pool.Add(ore.Type);
            int idx = Item.NewItem(Projectile.GetSource_FromThis(), Projectile.Hitbox, Main.rand.Next(pool), Main.rand.Next(3, 9));
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, idx, 1f);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
        }
    }

    /// <summary>Christmas Carol bell: hit by one of the owner's whips, sends a wave.</summary>
    public class CarolBell : ModProjectile
    {
        public override void SetStaticDefaults() => ProjectileID.Sets.MinionTargettingFeature[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 50;
            Projectile.sentry = true;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f) * 0.1f;
            if (Projectile.localAI[0] > 0f)
            {
                Projectile.localAI[0]--;
                return;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            Rectangle box = Projectile.Hitbox;
            box.Inflate(8, 8);
            var points = new List<Vector2>();
            foreach (Projectile whip in Main.ActiveProjectiles)
            {
                if (whip.owner != Projectile.owner || !ProjectileID.Sets.IsAWhip[whip.type])
                    continue;
                points.Clear();
                Projectile.FillWhipControlPoints(whip, points);
                if (points.Any(p => box.Contains(p.ToPoint())))
                {
                    Projectile.localAI[0] = 60f;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CarolPulse>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.3f }, Projectile.Center);
                    break;
                }
            }
        }
    }

    /// <summary>Christmas Carol wave: circle that grows up to 300 blocks in 2 s then fades.</summary>
    public class CarolPulse : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 140;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        private float Radius => Math.Min(4800f, (140 - Projectile.timeLeft) * 40f);

        public override void AI() => Projectile.velocity = Vector2.Zero;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => targetHitbox.Center.ToVector2().Distance(Projectile.Center) < Radius;

        public override bool PreDraw(ref Color lightColor)
        {
            float r = Radius;
            int n = 96;
            Color c = new Color(255, 230, 150) * (Projectile.timeLeft / 140f) * 0.8f;
            for (int i = 0; i < n; i++)
            {
                Vector2 pos = Projectile.Center + (i / (float)n * MathHelper.TwoPi).ToRotationVector2() * r - Main.screenPosition;
                if (pos.X < -20 || pos.Y < -20 || pos.X > Main.screenWidth + 20 || pos.Y > Main.screenHeight + 20)
                    continue;
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, pos, new Rectangle(0, 0, 1, 1), c, 0f, new Vector2(0.5f), 4f, SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Wrenching whip: 12 tag, pulls enemies that are not bosses towards the player.</summary>
    public class WrenchingWhipProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/WikiBG/Whiphook";

        public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.WhipSettings.Segments = 16;
            Projectile.WhipSettings.RangeMultiplier = 1f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player owner = Main.player[Projectile.owner];
            owner.MinionAttackTargetNPC = target.whoAmI;
            target.GetGlobalNPC<Buffs.WikiWhipTag>().Mark(12);
            if (!target.boss && target.knockBackResist > 0f)
            {
                target.velocity = target.SafeDirectionTo(owner.Center) * 12f;
                target.netUpdate = true;
            }
            Projectile.damage = (int)(Projectile.damage * 0.85f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var points = new List<Vector2>();
            Projectile.FillWhipControlPoints(Projectile, points);
            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector2 diff = points[i + 1] - points[i];
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, points[i] - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(190, 130, 70),
                    diff.ToRotation(), new Vector2(0f, 0.5f), new Vector2(diff.Length() + 1f, 3f), SpriteEffects.None);
            }
            Texture2D tip = TextureAssets.Projectile[Type].Value;
            Vector2 last = points[^1];
            float rot = (points[^1] - points[^2]).ToRotation();
            Main.EntitySpriteDraw(tip, last - Main.screenPosition, null, Lighting.GetColor(last.ToTileCoordinates()), rot, tip.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Ice arrow (Winter Breeze): Frostburn 5 s, shatters on impact.</summary>
    public class WinterIcicle : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Ammo/IcicleArrow";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.arrow = true;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 15f)
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.1f, 16f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn, 300);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.4f }, Projectile.Center);
            for (int i = 0; i < 8; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Ice, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f));
        }
    }

    /// <summary>Dart Sun fireball: turns for 3 s (ai[1] = turn per frame), then homes; God Slayer Inferno 5 s.</summary>
    public class GodterminalFireball : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 360;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] < 180f)
                Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[1]);
            else
                CalamityUtils.HomeInOnNPC(Projectile, true, 1500f, 16f, 15f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Main.rand.NextBool(2))
                Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Vector2.Zero, 0, default, 1.2f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.GodSlayerInferno>(), 300);
    }

    /// <summary>Reactor Accelerator ice arrow: circles around arrow ai[0]; Reactive Explosion on contact.</summary>
    public class WaterfreezeArrow : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Ammo/IcicleArrow";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile main = Main.projectile[(int)Projectile.ai[0]];
            Projectile.localAI[0] += 0.3f;
            if (main.active && main.owner == Projectile.owner && main.arrow)
            {
                Vector2 target = main.Center + Projectile.localAI[0].ToRotationVector2() * 24f;
                Projectile.velocity = target - Projectile.Center;
            }
            Projectile.rotation = (main.active ? main.velocity : Projectile.velocity).ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.2f, 0.7f, 0.9f);
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<WikiDarts.DartBlast>(), Projectile.damage, 8f,
                    Projectile.owner, 80f, DustID.IceTorch, ModContent.BuffType<Buffs.ReactiveFlames>());
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f }, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(120, 240, 255), Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Reactor Accelerator stone: circles around ice arrow ai[0] (angle ai[1]), then ricochets 3 times.</summary>
    public class ReactorStone : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Boulder;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 4;
            Projectile.timeLeft = 300;
            Projectile.scale = 0.35f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        private bool Free => Projectile.localAI[1] == 1f;

        public override void AI()
        {
            Projectile.rotation += 0.3f;
            if (Free)
                return;
            Projectile ice = Main.projectile[(int)Projectile.ai[0]];
            if (!ice.active || ice.type != ModContent.ProjectileType<WaterfreezeArrow>() || ice.owner != Projectile.owner)
            {
                Projectile.localAI[1] = 1f;
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 16f;
                return;
            }
            Projectile.ai[1] += 0.25f;
            Projectile.velocity = ice.Center + Projectile.ai[1].ToRotationVector2() * 36f - Projectile.Center;
            Projectile.tileCollide = false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (--Projectile.penetrate <= 0)
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Free)
                Projectile.velocity = -Projectile.velocity.RotatedByRandom(0.5f);
            else
                Projectile.tileCollide = true;
        }

        public override void PostAI()
        {
            if (Free)
                Projectile.tileCollide = true;
        }
    }

    /// <summary>Outplanetary Dartshooter dart: ai[0] = debuff (Holy Flames, Frostburn, Plague, Brimstone Flames).</summary>
    public class OutplanetaryDart : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PoisonDartBlowgun;

        private static readonly Color[] Colors = { new(255, 220, 80), new(120, 220, 255), new(120, 255, 80), new(255, 80, 60) };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] > 8f)
                CalamityUtils.HomeInOnNPC(Projectile, false, 800f, 16f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, Colors[(int)Projectile.ai[0] % 4].ToVector3() * 0.4f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int buff = (int)Projectile.ai[0] switch
            {
                0 => ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.HolyFlames>(),
                1 => BuffID.Frostburn,
                2 => ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.Plague>(),
                _ => ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.BrimstoneFlames>(),
            };
            target.AddBuff(buff, 180);
            target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.ElementalMix>(), 120);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Colors[(int)Projectile.ai[0] % 4], Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Vehement Gemstone beam: flies towards its target ai[0] (or straight), colour ai[1].</summary>
    public class GemRay : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 12;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 4;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            int t = (int)Projectile.ai[0];
            if (t >= 0 && Main.npc[t].active && Main.npc[t].CanBeChasedBy())
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(Main.npc[t].Center) * 14f, 0.1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color c = Main.hslToRgb((Projectile.ai[1] + Main.GlobalTimeWrappedHourly) % 1f, 1f, 0.65f);
            for (int i = 0; i < Projectile.oldPos.Length - 1; i++)
            {
                if (Projectile.oldPos[i + 1] == Vector2.Zero)
                    break;
                Vector2 a = Projectile.oldPos[i] + Projectile.Size / 2f, b = Projectile.oldPos[i + 1] + Projectile.Size / 2f;
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), c * (1f - i / 12f), (b - a).ToRotation(),
                    new Vector2(0f, 0.5f), new Vector2((b - a).Length() + 1f, 4f), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Neuraze charge: follows the player while the button is held; on release, the beam.</summary>
    public class NeurazeHold : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Magic/Neuraze";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (Projectile.owner == Main.myPlayer)
            {
                Vector2 aim = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX);
                if (aim != Projectile.velocity)
                    Projectile.netUpdate = true;
                Projectile.velocity = aim;
            }
            Projectile.Center = owner.MountedCenter + Projectile.velocity * 30f;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X > 0 ? 1 : -1;
            owner.ChangeDir(Projectile.direction);
            owner.heldProj = Projectile.whoAmI;
            owner.itemTime = owner.itemAnimation = 2;
            owner.itemRotation = (Projectile.velocity * owner.direction).ToRotation();
            if (owner.channel && !owner.noItems && !owner.CCed)
            {
                Projectile.timeLeft = 2;
                Projectile.ai[0] = Math.Min(3600f, Projectile.ai[0] + 1f);
                float charge = Projectile.ai[0] / 3600f;
                if (Main.rand.NextFloat() < 0.3f + charge)
                    Dust.NewDustPerfect(Projectile.Center + Projectile.velocity * 30f + Main.rand.NextVector2Circular(20f, 20f) * (1f + charge), DustID.Torch, Vector2.Zero, 0, default, 1f + charge).noGravity = true;
                return;
            }
            if (Projectile.owner == Main.myPlayer)
            {
                float t = Projectile.ai[0] / 3600f;
                int damage = (int)Math.Min(int.MaxValue / 2, Projectile.damage * (1f + 1999f * t));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, ModContent.ProjectileType<NeurazeBeam>(), damage, Projectile.knockBack,
                    Projectile.owner, MathHelper.Lerp(16f, 160f, t));
                SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.6f }, Projectile.Center);
            }
            Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation + (Projectile.spriteDirection < 0 ? MathHelper.Pi : 0f),
                tex.Size() / 2f, 0.5f, Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Neuraze beam: ai[0] = width; 2400 px, one hit per enemy.</summary>
    public class NeurazeBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private const float Length = 2400f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI() => Projectile.Center = Main.player[Projectile.owner].MountedCenter + Projectile.velocity.SafeNormalize(Vector2.UnitX) * 40f - Projectile.velocity;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + dir * Length, Projectile.ai[0], ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            float fade = Projectile.timeLeft / 30f;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 120, 40) * fade,
                dir.ToRotation(), new Vector2(0f, 0.5f), new Vector2(Length, Projectile.ai[0]), SpriteEffects.None);
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.White * fade,
                dir.ToRotation(), new Vector2(0f, 0.5f), new Vector2(Length, Projectile.ai[0] * 0.4f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>The Watered Pew Pew bubble: short range, Crush Depth 5 s.</summary>
    public class WateredPopPop : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 20;
            Projectile.alpha = 40;
        }

        public override void AI() => Projectile.velocity *= 0.97f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.CrushDepth>(), 300);

        public override void OnKill(int timeLeft) => Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Blue);
    }

    /// <summary>Elusive Feather aura: follows the player for half a second; every damaging debuff, 5 s.</summary>
    public class ElusiveAura : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 240;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.Center = Main.player[Projectile.owner].Center;
            for (int i = 0; i < 4; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(120f, 120f), DustID.RainbowMk2, Vector2.Zero, 0,
                    Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 1f).noGravity = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => targetHitbox.Center.ToVector2().Distance(Projectile.Center) < 120f + targetHitbox.Width / 2f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            foreach (int b in Items.Weapons.Classless.ElusiveFeather.Debuffs())
                target.AddBuff(b, 300);
        }
    }

    public class WikiWeapons1129Checks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                t.Expect(Items.Weapons.Classless.ElusiveFeather.Debuffs().Count() >= 30, "Elusive Feather : debuffs de Calamity trouvés par leur nom");
                foreach (string n in new[] { "AerialiteOre", "AuricOre", "ExodiumCluster" })
                    t.Expect(ModContent.TryFind<ModItem>("CalamityMod", n, out _), $"Ore Spawner Staff : minerai {n}");
                int dart = ModContent.ItemType<Items.Weapons.Ranged.OutplanetaryDartshooter>();
                t.Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == dart && !r.Disabled), "recette du wiki de l'Outplanetary Dartshooter");
            });
        }
    }
}
