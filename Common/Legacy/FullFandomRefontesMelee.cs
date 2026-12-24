using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Weapons.Melee;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Melee weapons that Calamity remade after 2.0.1.005: same rule as <see cref="FullFandomRefontes"/> (Full Fandom
    /// only, behavior of 2.0.1.005 that the page describes; Calamity++ keeps the current weapon; stats: WikiStats).
    /// Projectiles in Content/Legacy/Projectiles/Melee/LegacyMeleeRefontes1206.cs. Page tooltip.
    /// Batch of 06/12 (168):
    /// - Wiki: Abyss Blade.txt — sword (no more thrown sword) that fires short tridents (67% damage, Crush Depth 2 s,
    ///   they explode); the sword inflicts Crush Depth 5 s.
    /// - Wiki: Depth Crusher.txt — swung hammer (70%), Crush Depth 3 s; right click: without breaking walls.
    /// Batch of 06/12 (169):
    /// - Wiki: Basher.txt — swung sword (no more held projectile nor right click), Irradiated 5 s.
    /// Batch of 06/12 (170):
    /// - Wiki: Fallen Paladin_s Hammer.txt — short-range boomerang hammer that goes through blocks, Brimstone Flames 4 s,
    ///   small explosion (On Fire! 3 s) on each hit.
    /// - Wiki: Galaxy Smasher.txt — very fast boomerang hammer, God Slayer Inferno 8 s and 5 Nebula lasers on each hit.
    /// Batch of 06/12 (171):
    /// - Wiki: Feralthorn Claymore.txt — two thorn pillars come out of the ground near the player on each hit (a thorn thrown
    ///   from the enemy in Calamity), Venom 5 s.
    /// - Wiki: Mantis Claws.txt — claws swung very fast (no more held projectile nor right click), small
    ///   visual explosion on each hit.
    /// Batch of 06/12 (172):
    /// - Wiki: Greentide.txt — sword without projectile; on each hit, teeth fall from the sky towards the cursor (Poisoned and
    ///   Venom 5 s).
    /// - Wiki: Hellkite.txt — swung greatsword (no more held sword nor right click); flame geyser on each
    ///   enemy hit (100% of base damage), On Fire! 5 s.
    /// Batch of 06/12 (173):
    /// - Wiki: Mirror Blade.txt — swung sword (no more held sword nor right click) that fires shards curving
    ///   towards the player; each sword hit sets its damage to base damage + the enemy's contact damage (750 at most).
    /// Batch of 06/12 (174): swung swords (no more thrown blade nor right-click stance); critical hits: shadow
    /// explosion on the target (direct damage); On Fire! and Shadowflame.
    /// - Wiki: Forbidden Oathblade.txt — one demon scythe.
    /// - Wiki: True Forbidden Oathblade.txt — three scythes at 50% damage (ExaltedOathblade in Calamity).
    /// - Wiki: Devil_s Devastation.txt — three large scythes and three pitchforks that rise from below the screen towards the cursor.
    /// Batch of 06/12 (175):
    /// - Wiki: Gilded Proboscis.txt — spear (no more held sword nor right click) that restores 1 HP per hit.
    /// - Wiki: Insidious Impaler.txt — spear (no more thrown harpoon) that launches a sticky, explosive harpoon.
    /// - Wiki: Lacerator.txt — yoyo without blood saw: each hit speeds up natural regeneration.
    /// Batch of 06/12 (176): classic swung swords (no more slowed big swing nor projectiles on sword hits).
    /// - Wiki: Greatsword of Judgement.txt — white orb that fires orbs sideways then leaves a white rain for 10 s.
    /// - Wiki: Greatsword of Blah.txt — rainbow sword, same principle, rainbow rain for 20 s (Orderbringer in Calamity).
    /// Batch of 06/12 (177):
    /// - Wiki: Crescent Moon.txt — flail of 2.0.1.005 that leaves homing moons (40% damage).
    /// - Wiki: Evil Smasher.txt — swung hammer-sword (no more held weapon): +10% damage, speed and knockback per enemy killed
    ///   (10 times at most), lost when switching items, -1 when hit; drops from one demon altar in three.
    /// Batch of 06/12 (178):
    /// - Wiki: Excelsus.txt — swung sword (no more held sword) that throws three spinning blades (main, blue, pink)
    ///   and makes a fountain of five lasers spring on the enemy hit (MawOfInfinity in Calamity).
    /// Batch of 06/12 (179):
    /// - Wiki: Neptune_s Bounty.txt — swung sword (no more thrown trident) that fires a trident leaving small homing
    ///   tridents; Crush Depth 5 s.
    /// - Wiki: Oblivion.txt, Pandemic.txt — yoyos of 2.0.1.005 that fire brimstone lasers / Plague Seekers.
    /// Batch of 06/12 (180):
    /// - Wiki: The Mutilator.txt — swung greatsword (no more held sword with a gauge): hit on an enemy under 20% life =
    ///   "bloodsplosion" that drops hearts.
    /// - Wiki: The Obliterator.txt — yoyo of 2.0.1.005 that fires Nebula lasers from its four corners.
    /// - Wiki: Tumbleweed.txt — flail of 2.0.1.005 that releases a tumbleweed on the first enemy hit.
    /// Batch of 06/12 (181):
    /// - Wiki: Tyrant Yharim_s Ultisword.txt — sword that fires a homing Blazing Phantom Blade (Blighted Cleaver in
    ///   Calamity); the sword inflicts Poisoned 5 s and Venom 2.5 s.
    /// - Wiki: True Tyrant_s Ultisword.txt — one random blade per hit: Blazing Phantom, Hyper or Sunlight Blade
    ///   (Defiled Greatsword); same debuffs. Tyrant's Fury: Content/Legacy/Buffs/StatBuffs/TyrantsFury.cs (both modes).
    /// </summary>
    public class FullFandomRefontesMelee : GlobalItem
    {
        public const int DepthCrusherHammer = 70;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<AbyssBlade>() || entity.type == ModContent.ItemType<DepthCrusher>()
            || entity.type == ModContent.ItemType<Basher>() || entity.type == ModContent.ItemType<FallenPaladinsHammer>()
            || entity.type == ModContent.ItemType<GalaxySmasher>() || entity.type == ModContent.ItemType<FeralthornClaymore>()
            || entity.type == ModContent.ItemType<MantisClaws>() || entity.type == ModContent.ItemType<Greentide>()
            || entity.type == ModContent.ItemType<Hellkite>() || entity.type == ModContent.ItemType<MirrorBlade>()
            || IsOathblade(entity.type) || entity.type == ModContent.ItemType<GildedProboscis>()
            || entity.type == ModContent.ItemType<InsidiousImpaler>() || entity.type == ModContent.ItemType<Lacerator>()
            || entity.type == ModContent.ItemType<GreatswordofJudgement>() || entity.type == ModContent.ItemType<Orderbringer>()
            || entity.type == ModContent.ItemType<CrescentMoon>() || entity.type == ModContent.ItemType<EvilSmasher>()
            || entity.type == ModContent.ItemType<MawOfInfinity>() || entity.type == ModContent.ItemType<NeptunesBounty>()
            || entity.type == ModContent.ItemType<Oblivion>() || entity.type == ModContent.ItemType<Pandemic>()
            || entity.type == ModContent.ItemType<TheMutilator>() || entity.type == ModContent.ItemType<TheObliterator>()
            || entity.type == ModContent.ItemType<Tumbleweed>() || IsUltisword(entity.type));

        /// <summary>Tyrant Yharim's Ultisword (BlightedCleaver) and True Tyrant's Ultisword (DefiledGreatsword).</summary>
        public static bool IsUltisword(int type) => type == ModContent.ItemType<BlightedCleaver>() || type == ModContent.ItemType<DefiledGreatsword>();

        public const int EvilSmasherMaxBoost = 10;

        /// <summary>Spear of 2.0.1.005 (useStyle Shoot, held projectile that goes forward then comes back).</summary>
        private static void Spear(Item item, int projectile, float speed)
        {
            item.useStyle = ItemUseStyleID.Shoot;
            item.noMelee = true;
            item.noUseGraphic = true;
            item.useTurn = true;
            item.channel = false;
            item.autoReuse = true;
            item.UseSound = SoundID.Item1;
            item.shoot = projectile;
            item.shootSpeed = speed;
        }

        /// <summary>Forbidden Oathblade, True Forbidden Oathblade (ExaltedOathblade) and Devil's Devastation.</summary>
        public static bool IsOathblade(int type) => type == ModContent.ItemType<ForbiddenOathblade>()
            || type == ModContent.ItemType<ExaltedOathblade>() || type == ModContent.ItemType<DevilsDevastation>();

        public const int MirrorBladeMaxDamage = 750;

        /// <summary>Swung sword or tool (2.0.1.005) instead of a thrown or held weapon.</summary>
        private static void Swing(Item item)
        {
            item.useStyle = ItemUseStyleID.Swing;
            item.noMelee = false;
            item.noUseGraphic = false;
            item.useTurn = true;
            item.channel = false;
            item.UseSound = SoundID.Item1;
            item.shoot = ProjectileID.None;
            item.shootSpeed = 0f;
        }

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<AbyssBlade>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyDepthOrb>();
                item.shootSpeed = 9f;
            }
            else if (item.type == ModContent.ItemType<DepthCrusher>())
            {
                Swing(item);
                item.hammer = DepthCrusherHammer;
            }
            else if (item.type == ModContent.ItemType<Basher>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.scale = 1.05f;
            }
            else if (item.type == ModContent.ItemType<FallenPaladinsHammer>())
                item.shoot = ModContent.ProjectileType<LegacyFallenPaladinsHammer>();
            else if (item.type == ModContent.ItemType<GalaxySmasher>())
                item.shoot = ModContent.ProjectileType<LegacyGalaxySmasher>();
            else if (item.type == ModContent.ItemType<MantisClaws>() || item.type == ModContent.ItemType<Greentide>() || item.type == ModContent.ItemType<Hellkite>())
                Swing(item);
            else if (item.type == ModContent.ItemType<MirrorBlade>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.shoot = ModContent.ProjectileType<LegacyMirrorBlast>();
                item.shootSpeed = 9f;
            }
            else if (item.type == ModContent.ItemType<GildedProboscis>())
            {
                Spear(item, ModContent.ProjectileType<LegacyGildedProboscis>(), 13f);
                item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            }
            else if (item.type == ModContent.ItemType<InsidiousImpaler>())
            {
                Spear(item, ModContent.ProjectileType<LegacyInsidiousImpaler>(), 5f);
                item.DamageType = DamageClass.Melee;
            }
            else if (item.type == ModContent.ItemType<Lacerator>())
                item.shoot = ModContent.ProjectileType<LegacyLaceratorYoyo>();
            else if (item.type == ModContent.ItemType<NeptunesBounty>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyNeptuneOrb>();
                item.shootSpeed = 12f;
            }
            else if (item.type == ModContent.ItemType<TheMutilator>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.scale = 1.5f;
            }
            else if (item.type == ModContent.ItemType<TheObliterator>())
                item.shoot = ModContent.ProjectileType<LegacyObliteratorYoyo>();
            else if (item.type == ModContent.ItemType<Tumbleweed>())
                item.shoot = ModContent.ProjectileType<LegacyTumbleweedFlail>();
            else if (IsUltisword(item.type))
                item.shoot = ModContent.ProjectileType<LegacyBlazingPhantomBlade>();
            else if (item.type == ModContent.ItemType<Oblivion>())
                item.shoot = ModContent.ProjectileType<LegacyOblivionYoyo>();
            else if (item.type == ModContent.ItemType<Pandemic>())
                item.shoot = ModContent.ProjectileType<LegacyPandemicYoyo>();
            else if (item.type == ModContent.ItemType<MawOfInfinity>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyExcelsusMain>();
                item.shootSpeed = 12f;
            }
            else if (item.type == ModContent.ItemType<CrescentMoon>())
                item.shoot = ModContent.ProjectileType<LegacyCrescentMoonFlail>();
            else if (item.type == ModContent.ItemType<EvilSmasher>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.scale = 2f;
            }
            else if (item.type == ModContent.ItemType<GreatswordofJudgement>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyJudgementOrb>();
                item.shootSpeed = 10f;
            }
            else if (item.type == ModContent.ItemType<Orderbringer>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyJudgementBlah>();
                item.shootSpeed = 6f;
            }
            else if (IsOathblade(item.type))
            {
                Swing(item);
                item.crit = 0;
                if (item.type == ModContent.ItemType<ForbiddenOathblade>())
                {
                    item.scale = 1.5f;
                    item.shoot = ModContent.ProjectileType<LegacyForbiddenScythe>();
                    item.shootSpeed = 10f;
                }
                else if (item.type == ModContent.ItemType<ExaltedOathblade>())
                {
                    item.shoot = ModContent.ProjectileType<LegacyForbiddenScythe>();
                    item.shootSpeed = 3f;
                }
                else
                {
                    item.shoot = ModContent.ProjectileType<LegacyOathblade>();
                    item.shootSpeed = 28f;
                }
            }
        }

        // Depth Crusher: right click to strike without breaking walls
        public override bool AltFunctionUse(Item item, Player player) => item.type == ModContent.ItemType<DepthCrusher>();

        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<DepthCrusher>())
                item.hammer = player.altFunctionUse == 2 ? 0 : DepthCrusherHammer;
            // Mantis Claws: no right click (charge of the current weapon)
            if (item.type == ModContent.ItemType<MantisClaws>() || item.type == ModContent.ItemType<Hellkite>() || item.type == ModContent.ItemType<MirrorBlade>())
                return player.altFunctionUse != 2;
            // Spears: only one at a time (2.0.1.005); Gilded Proboscis: no right click
            if (item.type == ModContent.ItemType<GildedProboscis>() || item.type == ModContent.ItemType<InsidiousImpaler>())
                return player.altFunctionUse != 2 && player.ownedProjectileCounts[item.shoot] <= 0;
            return true;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ModContent.ItemType<AbyssBlade>())
            {
                Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.67f), knockback, player.whoAmI);
                return false;
            }
            // True Forbidden Oathblade: three scythes (-8°, 0°, 8°) at 50%; Devil's Devastation: three scythes at 100% and three pitchforks
            if (item.type == ModContent.ItemType<ExaltedOathblade>() || item.type == ModContent.ItemType<DevilsDevastation>())
            {
                bool devil = item.type == ModContent.ItemType<DevilsDevastation>();
                for (int angle = -8; angle <= 8; angle += 8)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(angle)), type, devil ? damage : damage / 2, knockback, player.whoAmI);
                if (devil)
                    DevilsPitchforks(item, player, source, damage, knockback);
                return false;
            }
            // Ultiswords: one Blazing Phantom Blade; True Tyrant's Ultisword: one of the three blades at random, one extra
            // update (the current weapons fire several waves from the player)
            if (IsUltisword(item.type))
            {
                if (item.type == ModContent.ItemType<DefiledGreatsword>())
                {
                    int[] blades = [ModContent.ProjectileType<LegacyBlazingPhantomBlade>(), ModContent.ProjectileType<LegacyHyperBlade>(), ModContent.ProjectileType<LegacySunlightBlade>()];
                    int proj = Projectile.NewProjectile(source, position, velocity, blades[Main.rand.Next(3)], damage, knockback, player.whoAmI, 1f);
                    if (proj.WithinBounds(Main.maxProjectiles))
                        Main.projectile[proj].extraUpdates += 1;
                }
                else
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                return false;
            }
            // Excelsus: three blades (main, blue, pink) at slightly random speed
            if (item.type == ModContent.ItemType<MawOfInfinity>())
            {
                int[] blades = [ModContent.ProjectileType<LegacyExcelsusMain>(), ModContent.ProjectileType<LegacyExcelsusBlue>(), ModContent.ProjectileType<LegacyExcelsusPink>()];
                foreach (int blade in blades)
                    Projectile.NewProjectile(source, position, velocity + new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-1.5f, 1.5f)), blade, damage, knockback, player.whoAmI);
                return false;
            }
            // Insidious Impaler: the spear (the current weapon's Shoot throws the harpoon of 2.2.2); Greatswords: the Shoot of the
            // current weapons fires nothing (their waves leave during the swing)
            if (item.type == ModContent.ItemType<InsidiousImpaler>() || item.type == ModContent.ItemType<GreatswordofJudgement>()
                || item.type == ModContent.ItemType<Orderbringer>())
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                return false;
            }
            // Mirror Blade: one shard (the current weapon's Shoot, which handles its shard shield, is not called)
            if (item.type == ModContent.ItemType<MirrorBlade>())
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                return false;
            }
            return true;
        }

        public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
        {
            if (item.type == ModContent.ItemType<MantisClaws>() && Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 33);
            if (item.type == ModContent.ItemType<Greentide>() && Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, Main.rand.NextBool() ? 33 : 89);
            if (item.type == ModContent.ItemType<Hellkite>() && Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 174);
            if (IsOathblade(item.type) && Main.rand.NextBool(3))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 173);
            if (IsUltisword(item.type) && Main.rand.NextBool(5))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 106);
            if ((item.type == ModContent.ItemType<AbyssBlade>() || item.type == ModContent.ItemType<DepthCrusher>()
                || item.type == ModContent.ItemType<NeptunesBounty>()) && Main.rand.NextBool(3))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 33);
        }

        // Evil Smasher: +10% speed, damage and knockback per stack
        private static float EvilSmasherBonus(Item item, Player player) =>
            item.type == ModContent.ItemType<EvilSmasher>() ? 1f + player.GetModPlayer<FullFandomRefontesMeleePlayer>().EvilSmasherBoost * 0.1f : 1f;

        public override float UseSpeedMultiplier(Item item, Player player) => EvilSmasherBonus(item, player);

        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage) => damage *= EvilSmasherBonus(item, player);

        public override void ModifyWeaponKnockback(Item item, Player player, ref StatModifier knockback) => knockback *= EvilSmasherBonus(item, player);

        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.type == ModContent.ItemType<MawOfInfinity>() && player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(item), target.Center, Vector2.Zero, ModContent.ProjectileType<LegacyLaserFountain>(), 0, 0f, player.whoAmI);
            if (item.type == ModContent.ItemType<NeptunesBounty>())
                target.AddBuff(ModContent.BuffType<CrushDepth>(), 300);
            if (IsUltisword(item.type))
            {
                target.AddBuff(BuffID.Poisoned, 300);
                target.AddBuff(BuffID.Venom, 150);
            }
            if (item.type == ModContent.ItemType<TheMutilator>() && target.life <= target.lifeMax * 0.2f && target.canGhostHeal)
                Bloodsplosion(player, target);
            if (item.type == ModContent.ItemType<EvilSmasher>() && target.life <= 0)
            {
                var modPlayer = player.GetModPlayer<FullFandomRefontesMeleePlayer>();
                modPlayer.EvilSmasherBoost = Math.Min(EvilSmasherMaxBoost, modPlayer.EvilSmasherBoost + 1);
            }
            if (IsOathblade(item.type))
            {
                bool forbidden = item.type == ModContent.ItemType<ForbiddenOathblade>();
                int fire = forbidden ? 240 : 300;
                int shadow = forbidden ? 120 : 150;
                target.AddBuff(BuffID.ShadowFlame, hit.Crit ? shadow * 3 : shadow);
                target.AddBuff(BuffID.OnFire, hit.Crit ? fire * 3 : fire);
                if (hit.Crit)
                {
                    // Explosion: 200% (Forbidden: player's melee damage, code; True: base damage, page) or 400% of
                    // base damage (Devil's Devastation, page), without crit or knockback
                    int burst = forbidden ? player.CalcIntDamage<MeleeDamageClass>(2 * item.damage)
                        : item.type == ModContent.ItemType<ExaltedOathblade>() ? 2 * item.damage : 4 * item.damage;
                    player.ApplyDamageToNPC(target, burst, 0f, 0, false);
                    ShadowflameBurst(target);
                }
            }
            // Mirror Blade (2.0.1.005): weapon damage = base damage + contact damage of the enemy hit, 750 at most
            // (until the next hit; base = infobox value, WikiStats)
            if (item.type == ModContent.ItemType<MirrorBlade>())
            {
                int baseDamage = ContentSamples.ItemsByType[item.type].damage;
                item.damage = Math.Clamp(target.damage + baseDamage, baseDamage, Math.Max(baseDamage, MirrorBladeMaxDamage));
            }
            if (item.type == ModContent.ItemType<FallenPaladinsHammer>() || item.type == ModContent.ItemType<GalaxySmasher>())
                return;
            if (item.type == ModContent.ItemType<FeralthornClaymore>())
            {
                target.AddBuff(BuffID.Venom, 300);
                FeralthornThorns(item, player, damageDone);
                return;
            }
            if (item.type == ModContent.ItemType<MantisClaws>())
            {
                MantisExplosion(item, player, target.Center);
                return;
            }
            if (item.type == ModContent.ItemType<Greentide>())
            {
                GreentideTeeth(item, player, 3);
                return;
            }
            if (item.type == ModContent.ItemType<Hellkite>())
            {
                target.AddBuff(BuffID.OnFire, 300);
                HellkiteGeyser(item, player, target);
                return;
            }
            if (item.type == ModContent.ItemType<Basher>())
                target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.Irradiated>(), 300);
            else if (item.type == ModContent.ItemType<AbyssBlade>() || item.type == ModContent.ItemType<DepthCrusher>())
                target.AddBuff(ModContent.BuffType<CrushDepth>(), item.type == ModContent.ItemType<AbyssBlade>() ? 300 : 180);
        }

        public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
        {
            if (item.type == ModContent.ItemType<FeralthornClaymore>())
            {
                target.AddBuff(BuffID.Venom, 300);
                FeralthornThorns(item, player, hurtInfo.Damage);
            }
            if (item.type == ModContent.ItemType<MantisClaws>())
                MantisExplosion(item, player, target.Center);
            if (item.type == ModContent.ItemType<Greentide>())
                GreentideTeeth(item, player, 4);
            if (item.type == ModContent.ItemType<MawOfInfinity>() && player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(item), target.Center, Vector2.Zero, ModContent.ProjectileType<LegacyLaserFountain>(), 0, 0f, player.whoAmI);
            if (item.type == ModContent.ItemType<NeptunesBounty>())
                target.AddBuff(ModContent.BuffType<CrushDepth>(), 300);
            if (IsUltisword(item.type))
            {
                target.AddBuff(BuffID.Poisoned, 300);
                target.AddBuff(BuffID.Venom, 150);
            }
            // Oathblades: Shadowflame (Calamity's debuff for players) and On Fire! (no critical hits in PvP in 1.4.4)
            if (IsOathblade(item.type))
            {
                bool forbidden = item.type == ModContent.ItemType<ForbiddenOathblade>();
                target.AddBuff(ModContent.BuffType<Shadowflame>(), forbidden ? 120 : 150);
                target.AddBuff(BuffID.OnFire, forbidden ? 240 : 300);
            }
            if (item.type == ModContent.ItemType<Hellkite>())
            {
                target.AddBuff(BuffID.OnFire, 300);
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14, target.position);
            }
            if (item.type == ModContent.ItemType<AbyssBlade>() || item.type == ModContent.ItemType<DepthCrusher>())
                target.AddBuff(ModContent.BuffType<CrushDepth>(), item.type == ModContent.ItemType<AbyssBlade>() ? 300 : 180);
        }

        /// <summary>Feralthorn Claymore: two thorn pillars (25% of the damage dealt) that come out of the ground on each side of the player.</summary>
        private static void FeralthornThorns(Item item, Player player, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            var source = player.GetSource_ItemUse(item);
            int type = ModContent.ProjectileType<LegacyThornBase>();
            int damage = (int)(damageDone * 0.25f);
            Projectile.NewProjectile(source, player.position.X + 40f + Main.rand.Next(0, 151), player.position.Y + 36f, 0f, -18f, type, damage, 0f, player.whoAmI);
            Projectile.NewProjectile(source, player.position.X - 40f + Main.rand.Next(-150, 1), player.position.Y + 36f, 0f, -18f, type, damage, 0f, player.whoAmI);
        }

        /// <summary>Mantis Claws: small purely visual explosion (FuckYou without damage) on the enemy hit.</summary>
        private static void MantisExplosion(Item item, Player player, Vector2 position)
        {
            if (player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(item), position, Vector2.Zero, ModContent.ProjectileType<CalamityMod.Projectiles.Typeless.FuckYou>(), 0, 0f,
                    player.whoAmI, 0f, 0.85f + Main.rand.NextFloat() * 1.15f);
        }

        /// <summary>
        /// Greentide: teeth that fall from the sky (600 px above, higher and higher) towards the cursor, each with the full
        /// damage of the weapon (3 when hitting an enemy, 4 a player, as in the code of 2.0.1.005).
        /// </summary>
        private static void GreentideTeeth(Item item, Player player, int count)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            Vector2 mouse = Main.MouseWorld;
            float speed = 18f;
            float knockback = player.GetWeaponKnockback(item, item.knockBack);
            int damage = player.CalcIntDamage<MeleeDamageClass>(item.damage);
            for (int i = 0; i < count; i++)
            {
                Vector2 spawn = new Vector2(player.Center.X + Main.rand.Next(201) * -player.direction + (mouse.X - player.position.X), player.MountedCenter.Y - 600f);
                spawn.X = (spawn.X + player.Center.X) / 2f + Main.rand.Next(-200, 201);
                spawn.Y -= 100 * i;
                Vector2 toMouse = mouse - spawn;
                toMouse.Y = Math.Max(Math.Abs(toMouse.Y), 20f);
                Vector2 velocity = toMouse.SafeNormalize(Vector2.UnitY) * speed;
                velocity.Y += Main.rand.Next(-180, 181) * 0.02f;
                Projectile.NewProjectile(player.GetSource_ItemUse(item), spawn, velocity, ModContent.ProjectileType<LegacyGreenWater>(), damage, knockback, player.whoAmI, 0f, Main.rand.Next(10));
            }
        }

        /// <summary>
        /// Devil's Devastation: three pitchforks that start 600 px below the player (one per row, 100 px apart), around the
        /// midpoint between the player and the cursor, and rise towards the cursor (2.0.1.005 fired three per row; the page says
        /// "three pitchforks").
        /// </summary>
        private static void DevilsPitchforks(Item item, Player player, EntitySource_ItemUse_WithAmmo source, int damage, float knockback)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            Vector2 mouse = Main.MouseWorld;
            for (int i = 0; i < 3; i++)
            {
                Vector2 from = new(player.Center.X + Main.rand.Next(201) * -player.direction + (mouse.X - player.position.X), player.MountedCenter.Y + 600f);
                from.X = (from.X + player.Center.X) / 2f + Main.rand.Next(-200, 201);
                from.Y += 100f * i;
                Vector2 direction = mouse - from;
                direction.Y = Math.Max(Math.Abs(direction.Y), 20f);
                direction = direction.SafeNormalize(Vector2.UnitY) * item.shootSpeed;
                direction += new Vector2(Main.rand.NextFloat(-40f, 40f), Main.rand.NextFloat(-40f, 40f)) * 0.02f;
                direction.Y *= -1f;
                Projectile.NewProjectile(source, from, direction, ModContent.ProjectileType<LegacyDemonBlast>(), damage, knockback, player.whoAmI);
            }
        }

        /// <summary>
        /// The Mutilator (2.0.1.005): "bloodsplosion" on an enemy under 20% life: 1 or 2 hearts (during a boss: 1 heart,
        /// one time in two) and a spray of blood.
        /// </summary>
        private static void Bloodsplosion(Player player, NPC target)
        {
            bool boss = CalamityMod.CalPlayer.CalamityPlayer.areThereAnyDamnBosses;
            if (Main.netMode != NetmodeID.MultiplayerClient && (!boss || Main.rand.NextBool()))
            {
                int hearts = boss ? 1 : Main.rand.Next(1, 3);
                for (int i = 0; i < hearts; i++)
                    Item.NewItem(player.GetSource_OnHit(target), target.Hitbox, ItemID.Heart);
            }
            SoundEngine.PlaySound(SoundID.Item14, target.position);
            for (int i = 0; i < 30; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Blood, 0f, 0f, 100, default, 2f);
                d.velocity *= 3f;
                if (Main.rand.NextBool())
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 50; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Blood, 0f, 0f, 100, default, 3f);
                d.noGravity = true;
                d.velocity *= 5f;
                d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Blood, 0f, 0f, 100, default, 2f);
                d.velocity *= 2f;
            }
        }

        /// <summary>Shadow explosion of the Oathblades' critical hits (dust 173 of 2.0.1.005).</summary>
        private static void ShadowflameBurst(NPC target)
        {
            SoundEngine.PlaySound(SoundID.Item14, target.Center);
            Vector2 drift = (target.rotation - MathHelper.PiOver2).ToRotationVector2() * target.velocity.Length();
            for (int i = 0; i < 40; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 173, 0f, 0f, 200, default, 1.7f);
                d.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d.noGravity = true;
                d.velocity.Y -= 4.5f;
                d.velocity *= 3f;
                d.velocity += drift * Main.rand.NextFloat();
                d = Dust.NewDustDirect(target.position, target.width, target.height, 173, 0f, 0f, 100, default, 0.8f);
                d.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d.velocity.Y -= 3f;
                d.velocity *= 2f;
                d.noGravity = true;
                d.fadeIn = 1f;
                d.color = Color.Crimson * 0.5f;
                d.velocity += drift * Main.rand.NextFloat();
            }
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 173, 0f, 0f, 0, default, 2f);
                d.position = target.Center + Vector2.UnitX.RotatedByRandom(MathHelper.Pi).RotatedBy(target.velocity.ToRotation()) * target.width / 3f;
                d.noGravity = true;
                d.velocity.Y -= 1.5f;
                d.velocity *= 0.5f;
                d.velocity += drift * (0.6f + 0.6f * Main.rand.NextFloat());
            }
        }

        /// <summary>
        /// Hellkite: flame geyser on the enemy hit, which deals it 100% of base damage (without crit or knockback,
        /// page and code of 2.0.1.005).
        /// </summary>
        private static void HellkiteGeyser(Item item, Player player, NPC target)
        {
            player.ApplyDamageToNPC(target, player.CalcIntDamage<MeleeDamageClass>(item.damage), 0f, 0, false);
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14, target.position);
            Vector2 drift = (target.rotation - MathHelper.PiOver2).ToRotationVector2() * target.velocity.Length();
            for (int i = 0; i < 40; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 200, default, 1.7f);
                d.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d.noGravity = true;
                d.velocity.Y -= 6f;
                d.velocity *= 3f;
                d.velocity += drift * Main.rand.NextFloat();
                Dust d2 = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 100, default, 0.8f);
                d2.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d2.velocity.Y -= 6f;
                d2.velocity *= 2f;
                d2.noGravity = true;
                d2.fadeIn = 1f;
                d2.color = Color.Crimson * 0.5f;
                d2.velocity += drift * Main.rand.NextFloat();
            }
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 0, default, 2f);
                d.position = target.Center + Vector2.UnitX.RotatedByRandom(MathHelper.Pi).RotatedBy(target.velocity.ToRotation()) * target.width / 3f;
                d.noGravity = true;
                d.velocity.Y -= 6f;
                d.velocity *= 0.5f;
                d.velocity += drift * (0.6f + 0.6f * Main.rand.NextFloat());
            }
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            string key = "Mods.CalamityFandom.FullFandomRefontes." + item.ModItem.Name + ".Tooltip";
            if (!Language.Exists(key))
                return;
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            // "Shift" tooltip and flavor text of the current weapon (Mirror Blade): missing from the page
            tooltips.RemoveAll(l => l.Mod == "CalamityMod" && (l.Name.StartsWith("CalamityMod:HoldShift") || l.Name == "CalamityMod:FlavorTooltip"));
            string[] lines = Language.GetTextValue(key).Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }

    /// <summary>
    /// Debuffs listed in the tooltip by Calamity (CalamityItemSets.ExtraDebuffTooltip_Enemy): in Full Fandom, those of the
    /// weapons of 2.0.1.005 (the mode config requires a reload: set once at load time).
    /// </summary>
    public class FullFandomRefontesMeleeSets : ModSystem
    {
        private delegate bool orig_BasherCanUseItem(Basher self, Player player);
        private delegate void orig_FeralthornOnHitNPC(FeralthornClaymore self, Player player, NPC target, NPC.HitInfo hit, int damageDone);
        private delegate void orig_FeralthornOnHitPvp(FeralthornClaymore self, Player player, Player target, Player.HurtInfo hurtInfo);
        private delegate void orig_GreentideOnHitNPC(Greentide self, Player player, NPC target, NPC.HitInfo hit, int damageDone);
        private delegate void orig_GreentideOnHitPvp(Greentide self, Player player, Player target, Player.HurtInfo hurtInfo);

        /// <summary>
        /// Oathblades: the right-click stance (HoldItem spawns the held blade) and the refusal of use (held blade
        /// present, right click held) of the current weapon are skipped in Full Fandom.
        /// </summary>
        private static void SkipOathbladeStance<T>() where T : ModItem
        {
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.HoldItem)), (Action<Action<T, Player>, T, Player>)((orig, self, player) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.CanUseItem)), (Func<Func<T, Player, bool>, T, Player, bool>)((orig, self, player) =>
                FandomMode.IsFull || orig(self, player)));
        }

        private delegate void orig_UseItemHitbox<T>(T self, Player player, ref Rectangle hitbox, ref bool noHitbox);
        private delegate void hook_UseItemHitbox<T>(orig_UseItemHitbox<T> orig, T self, Player player, ref Rectangle hitbox, ref bool noHitbox);

        /// <summary>
        /// Greatswords: the big swing of the current weapons (hit area enlarged and limited to part of the swing, rotation and
        /// wave fired during the swing, stars or beams on the first hit) is skipped in Full Fandom.
        /// </summary>
        private static void SkipGreatswordSwing<T>() where T : ModItem
        {
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.UseItemHitbox)), (hook_UseItemHitbox<T>)((orig_UseItemHitbox<T> orig, T self, Player player, ref Rectangle hitbox, ref bool noHitbox) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, ref hitbox, ref noHitbox);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.CanHitNPC)), (Func<Func<T, Player, NPC, bool?>, T, Player, NPC, bool?>)((orig, self, player, target) =>
                FandomMode.IsFull ? null : orig(self, player, target)));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.MeleeEffects)), (Action<Action<T, Player, Rectangle>, T, Player, Rectangle>)((orig, self, player, hitbox) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, hitbox);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.OnHitNPC)), (Action<Action<T, Player, NPC, NPC.HitInfo, int>, T, Player, NPC, NPC.HitInfo, int>)((orig, self, player, target, hit, damageDone) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, target, hit, damageDone);
            }));
        }

        /// <summary>
        /// Ultiswords: the debuffs (Venom and Hellfire) and the dust of the current weapons are skipped in Full Fandom (those of
        /// 2.0.1.005 are in FullFandomRefontesMelee).
        /// </summary>
        private static void SkipHitEffects<T>() where T : ModItem
        {
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.MeleeEffects)), (Action<Action<T, Player, Rectangle>, T, Player, Rectangle>)((orig, self, player, hitbox) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, hitbox);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.OnHitNPC)), (Action<Action<T, Player, NPC, NPC.HitInfo, int>, T, Player, NPC, NPC.HitInfo, int>)((orig, self, player, target, hit, damageDone) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, target, hit, damageDone);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.OnHitPvp)), (Action<Action<T, Player, Player, Player.HurtInfo>, T, Player, Player, Player.HurtInfo>)((orig, self, player, target, hurtInfo) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, target, hurtInfo);
            }));
        }

        public override void Load()
        {
            SkipHitEffects<BlightedCleaver>();
            SkipHitEffects<DefiledGreatsword>();
            SkipGreatswordSwing<GreatswordofJudgement>();
            SkipGreatswordSwing<Orderbringer>();
            SkipOathbladeStance<ForbiddenOathblade>();
            SkipOathbladeStance<ExaltedOathblade>();
            SkipOathbladeStance<DevilsDevastation>();
            // The current Basher refuses any use (CanUseItem => false: everything goes through its held projectile)
            MonoModHooks.Add(typeof(Basher).GetMethod(nameof(Basher.CanUseItem)),
                (orig_BasherCanUseItem orig, Basher self, Player player) => FandomMode.IsFull || orig(self, player));
            // Feralthorn Claymore: in Full Fandom, its thorns of 2.0.1.005 replace the current weapon's (FullFandomRefontesMelee)
            MonoModHooks.Add(typeof(FeralthornClaymore).GetMethod(nameof(FeralthornClaymore.OnHitNPC)),
                (orig_FeralthornOnHitNPC orig, FeralthornClaymore self, Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hit, damageDone);
                });
            MonoModHooks.Add(typeof(FeralthornClaymore).GetMethod(nameof(FeralthornClaymore.OnHitPvp)),
                (orig_FeralthornOnHitPvp orig, FeralthornClaymore self, Player player, Player target, Player.HurtInfo hurtInfo) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hurtInfo);
                });
            // Greentide: in Full Fandom, its teeth of 2.0.1.005 replace the rows of teeth of the current weapon
            MonoModHooks.Add(typeof(Greentide).GetMethod(nameof(Greentide.OnHitNPC)),
                (orig_GreentideOnHitNPC orig, Greentide self, Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hit, damageDone);
                });
            MonoModHooks.Add(typeof(Greentide).GetMethod(nameof(Greentide.OnHitPvp)),
                (orig_GreentideOnHitPvp orig, Greentide self, Player player, Player target, Player.HurtInfo hurtInfo) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hurtInfo);
                });
        }

        public override void PostSetupContent()
        {
            if (!FandomMode.IsFull)
                return;
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<DepthCrusher>()] = [ModContent.BuffType<CrushDepth>()];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<MantisClaws>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<Greentide>()] = [BuffID.Poisoned, BuffID.Venom];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<MirrorBlade>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<GildedProboscis>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ShowScalingCritDamageTooltip[ModContent.ItemType<GildedProboscis>()] = false;
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<InsidiousImpaler>()] = [ModContent.BuffType<SulphuricPoisoning>(), BuffID.Venom];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<Lacerator>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<Orderbringer>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<MawOfInfinity>()] = [BuffID.OnFire, BuffID.Frostburn];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<NeptunesBounty>()] = [ModContent.BuffType<CrushDepth>()];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<TheMutilator>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<TheObliterator>()] = [BuffID.OnFire, BuffID.Frostburn];
            // Tumbleweed: Calamity 2.2.2 doubles the displayed damage for its mace; not for the flail of 2.0.1.005
            ItemID.Sets.ToolTipDamageMultiplier[ModContent.ItemType<Tumbleweed>()] = 1f;
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<BlightedCleaver>()] = [BuffID.Poisoned, BuffID.Venom];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<DefiledGreatsword>()] = [BuffID.Poisoned, BuffID.Venom];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<Pandemic>()] = [ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.Plague>()];
            foreach (int oath in new[] { ModContent.ItemType<ForbiddenOathblade>(), ModContent.ItemType<ExaltedOathblade>(), ModContent.ItemType<DevilsDevastation>() })
                CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[oath] = [BuffID.OnFire, BuffID.ShadowFlame];
        }
    }

    /// <summary>
    /// Basher in Full Fandom: Calamity spawns its held projectile (BasherHoldout) as soon as the weapon is held and there
    /// is none (CalamityPlayer.PostUpdateMiscEffects); we count one beforehand (PostUpdateEquips) so that it does not come.
    /// </summary>
    public class FullFandomRefontesMeleePlayer : ModPlayer
    {
        /// <summary>Evil Smasher stacks (Full Fandom): CalamityPlayer's evilSmasherBoost in 2.0.1.005.</summary>
        public int EvilSmasherBoost;

        public override void UpdateDead() => EvilSmasherBoost = 0;

        public override void OnHurt(Player.HurtInfo info)
        {
            if (EvilSmasherBoost > 0)
                EvilSmasherBoost--;
        }

        public override void PostUpdate()
        {
            // Lost as soon as another item is held
            if (EvilSmasherBoost > 0 && Player.HeldItem.type != ModContent.ItemType<EvilSmasher>())
                EvilSmasherBoost = 0;
        }

        public override void PostUpdateEquips()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<Basher>())
            {
                int holdout = ModContent.ProjectileType<CalamityMod.Projectiles.Melee.BasherHoldout>();
                Player.ownedProjectileCounts[holdout] = System.Math.Max(1, Player.ownedProjectileCounts[holdout]);
            }
        }
    }

    /// <summary>
    /// Evil Smasher in Full Fandom: drops from one demon (or crimson) altar in three broken in Hardmode, as in
    /// 2.0.1.005 (CalamityGlobalTile.Drop); sacrificing a Pwnhammer on an altar of Calamity 2.2.2 remains possible.
    /// </summary>
    public class FullFandomEvilSmasherAltar : GlobalTile
    {
        public override void Drop(int i, int j, int type)
        {
            if (!FandomMode.IsFull || type != TileID.DemonAltar || !Main.hardMode || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (WorldGen.altarCount % 3 == 0 && WorldGen.altarCount > 1)
                Item.NewItem(new EntitySource_TileBreak(i, j), new Vector2(i, j) * 16f, ModContent.ItemType<EvilSmasher>());
        }
    }
}
