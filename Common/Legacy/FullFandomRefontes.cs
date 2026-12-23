using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityMod;
using CalamityMod.Items.Weapons.Ranged;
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
    /// Weapons that Calamity remade after 2.0.1.005: in Full Fandom, they get back the behavior of 2.0.1.005 that
    /// their page describes (Galileo Gladius rule, validated on 28/10; list in docs/DIFF_FANDOM.md); Calamity++ keeps
    /// the current weapon. Stats: WikiStats (page values, {{mode}}). Projectiles ported in
    /// Content/Legacy/Projectiles/Ranged/LegacyRefonteProjectiles1204.cs and LegacyFlames1204.cs. Page tooltip in Full Fandom.
    /// Batch of 04/12 (133):
    /// - Wiki: Magna Cannon.txt — magic weapon (12 mana): three stacked blue charges that grow, one enemy.
    /// - Wiki: Speed Blaster.txt — bursts of six paint balls (Paintball Gun), without ammo.
    /// - Wiki: Overloaded Blaster.txt — five slime pellets in a fan, one bounce, Slimed 3 s; 33% gel saved.
    /// - Wiki: Meowthrower.txt — blue (Frostburn) and pink (On Fire!) flames that pierce and meow; 50% gel
    ///   saved (85% in the code of 2.0.1.005: page value).
    /// - Wiki: Barinade.txt — one arrow; wooden arrows become electric arrows that explode.
    /// Batch of 04/12 (134), flamethrowers (flames in LegacyFlames1204.cs):
    /// - Wiki: Aurora Blazer.txt — an astral flame that draws a star (5 to 11 points), Astral Infection 5 s; 60%
    ///   gel saved.
    /// - Wiki: Cleansing Blaze.txt — two or three cosmilite flames, God Slayer Inferno 4 s; 90% gel saved.
    /// - Wiki: Shadethrower.txt — shadow flame that pierces everything, short range; 66% gel saved.
    /// - Wiki: Spark Spreader.txt — orange flame that pierces three enemies, On Fire! 1 to 3 s; 70% gel saved.
    /// Batch of 04/12 (136), guns (projectiles in LegacyGunProjectiles1204.cs):
    /// - Wiki: Leviatitan.txt — musket balls become water jets, one in four poisoned (Poisoned and Venom
    ///   5 s, 150% damage); no more right click nor aberrations.
    /// - Wiki: Sulphuric Acid Cannon.txt — acid ball without ammo that goes through blocks, homes in on enemies and
    ///   sticks to them for two seconds (rocket launcher in Calamity).
    /// - Wiki: Fetid Emesis.txt — machine gun (no more held projectile): one chance in eight of a sticky rotten chunk
    ///   (Sulphuric Poisoning 1 s) instead of the bullet; 40% ammo saved.
    /// - Wiki: Seadragon.txt — every other shot is a water jet (Wet 4 s) that consumes nothing, a homing
    ///   rocket every 18 shots (500% damage) that bursts into fire shards (On Fire! 3 to 6 s).
    /// - Wiki: Firestorm Cannon.txt — one or two piercing flares (3 enemies); right click: spread of four or
    ///   five flares at 140% damage, three times slower; 70% flares saved.
    /// Batch of 04/12 (137):
    /// - Wiki: Animosity.txt — slow left click (35): high velocity bullet at 580% damage; right click: burst of
    ///   three bullets (12, 4 per bullet); 50% ammo saved.
    /// - Wiki: Svantechnical.txt — stream of bullets (twelve per use) and a spread of two or three bullets from the cursor;
    ///   right click: scope (zoom); 70% ammo saved.
    /// - Wiki: Pearl God.txt — shockwave bullet that steals life, with extra bullets in a fan that widens
    ///   with each shot; the seventh shot: three big shockwaves at 200% damage.
    /// Batch of 05/12 (138):
    /// - Wiki: Polaris Parrotfish.txt — lasers without ammo; each enemy hit gives the Polaris Boost
    ///   (Content/Legacy/Buffs/StatBuffs/PolarisBoost.cs); 10 hits in a row: stronger lasers (125%) that split,
    ///   20: homing lasers that explode; everything is lost if the player is hit or switches items.
    /// - Wiki: Nullification Pistol.txt — null bullet without ammo that randomly changes one of the enemy's stats.
    /// - Wiki: Dragon_s Breath.txt (141) — bullet rifle (held gel flamethrower in Calamity): left click, burst of
    ///   two shots of six bullets (normal, then exploding Dragon's Breath, tight); right click, automatic fire that
    ///   mixes three of each, 80% damage; spreads without randomness; 66% ammo saved.
    /// Batch of 05/12 (142):
    /// - Wiki: Hellborn.txt — three bullets (musket balls become explosive); the barrel hurts on contact:
    ///   big explosion, On Fire! 6 s, then damage, fire rate and knockback increased for 10 s, gradually decreasing.
    /// - Wiki: Flak Toxicannon.txt — acid shells without ammo, upwards only (45° cone); they burst at the
    ///   top of their course, sometimes into homing drops.
    /// Batch of 05/12 (143):
    /// - Wiki: Flak Kraken.txt — without ammo: held cannon while firing is held, and a yellow reticle at the cursor that
    ///   hurts everything it touches, bigger and stronger over time (rocket flak launcher in Calamity).
    /// Batch of 06/12 (182) (projectiles in LegacyStarmada1206.cs):
    /// - Wiki: Starmada.txt — held cannon while firing is held: salvos of five random stars (Plasma Blast,
    ///   Astral Star, Galactica Comet, Fallen Star, Starfury star), faster and faster (held shotgun with
    ///   two shots in Calamity).
    /// Batch of 06/12 (183) (projectiles in LegacyPhotoviscerator1206.cs):
    /// - Wiki: Photoviscerator.txt — flamethrower: Exo flames and light bombs that spin at the cursor then burst
    ///   into homing sparks; right click: cluster of flares that sticks to enemies (held beam in Calamity).
    /// </summary>
    public class FullFandomRefontes : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<MagnaCannon>() || entity.type == ModContent.ItemType<SpeedBlaster>()
                || entity.type == ModContent.ItemType<OverloadedBlaster>() || entity.type == ModContent.ItemType<Meowthrower>()
                || entity.type == ModContent.ItemType<Barinade>() || entity.type == ModContent.ItemType<AuroraBlazer>()
                || entity.type == ModContent.ItemType<CleansingBlaze>() || entity.type == ModContent.ItemType<Shadethrower>()
                || entity.type == ModContent.ItemType<SparkSpreader>() || entity.type == ModContent.ItemType<Leviatitan>()
                || entity.type == ModContent.ItemType<SulphuricAcidCannon>() || entity.type == ModContent.ItemType<FetidEmesis>()
                || entity.type == ModContent.ItemType<Seadragon>() || entity.type == ModContent.ItemType<FirestormCannon>()
                || entity.type == ModContent.ItemType<Animosity>() || entity.type == ModContent.ItemType<Svantechnical>()
                || entity.type == ModContent.ItemType<PearlGod>() || entity.type == ModContent.ItemType<PolarisParrotfish>()
                || entity.type == ModContent.ItemType<NullificationPistol>() || entity.type == ModContent.ItemType<DragonsBreath>()
                || entity.type == ModContent.ItemType<Hellborn>() || entity.type == ModContent.ItemType<FlakToxicannon>()
                || entity.type == ModContent.ItemType<FlakKraken>() || entity.type == ModContent.ItemType<Starmada>()
                || entity.type == ModContent.ItemType<Photoviscerator>());

        /// <summary>Held-projectile weapons in Calamity that become direct-fire weapons again (ammo consumed by hand).</summary>
        private static bool WasHoldout(int type) => type == ModContent.ItemType<FetidEmesis>() || type == ModContent.ItemType<Seadragon>()
            || type == ModContent.ItemType<FirestormCannon>() || type == ModContent.ItemType<DragonsBreath>()
            || type == ModContent.ItemType<Hellborn>() || type == ModContent.ItemType<FlakToxicannon>();

        /// <summary>Shots per use in 2.0.1.005 (useTime = useAnimation / shots), whatever the page's use time.</summary>
        private static int ShotsPerUse(int type)
        {
            if (type == ModContent.ItemType<SpeedBlaster>())
                return 6;
            if (type == ModContent.ItemType<CleansingBlaze>())
                return 4;
            if (type == ModContent.ItemType<SparkSpreader>())
                return 3;
            if (type == ModContent.ItemType<Svantechnical>())
                return 12;
            if (type == ModContent.ItemType<DragonsBreath>())
                return 2;
            if (type == ModContent.ItemType<AuroraBlazer>() || type == ModContent.ItemType<Shadethrower>())
                return 1;
            return 0;
        }

        /// <summary>Gel saved according to the page (0: nothing changed).</summary>
        private static float AmmoSaved(int type)
        {
            if (type == ModContent.ItemType<Meowthrower>())
                return 0.5f;
            if (type == ModContent.ItemType<AuroraBlazer>())
                return 0.6f;
            if (type == ModContent.ItemType<CleansingBlaze>())
                return 0.9f;
            if (type == ModContent.ItemType<Shadethrower>())
                return 0.66f;
            if (type == ModContent.ItemType<SparkSpreader>())
                return 0.7f;
            if (type == ModContent.ItemType<Animosity>())
                return 0.5f;
            if (type == ModContent.ItemType<Photoviscerator>())
                return 0.9f;
            return 0f;
        }

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<MagnaCannon>())
            {
                // Ranged charge weapon in Calamity (held projectile): becomes the page's magic cannon again
                item.DamageType = DamageClass.Magic;
                item.mana = 12;
                item.useStyle = ItemUseStyleID.Shoot;
                item.noUseGraphic = false;
                item.channel = false;
                item.UseSound = SoundID.Item117;
                item.autoReuse = true;
                item.shootSpeed = 12f;
                // Calamity only allows use with no Item.shoot in flight: the real shot comes from Shoot
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
            }
            else if (item.type == ModContent.ItemType<SpeedBlaster>())
            {
                item.shoot = ProjectileID.PainterPaintball;
                item.shootSpeed = 20f;
                item.reuseDelay = 9;
                item.UseSound = null;
                item.useAmmo = AmmoID.None;
            }
            else if (item.type == ModContent.ItemType<OverloadedBlaster>())
            {
                item.shoot = ModContent.ProjectileType<LegacySlimeBolt>();
                item.UseSound = SoundID.Item9;
            }
            else if (item.type == ModContent.ItemType<Meowthrower>())
            {
                item.shoot = ModContent.ProjectileType<LegacyMeowFire>();
                item.UseSound = SoundID.Item34;
            }
            else if (item.type == ModContent.ItemType<Barinade>())
                item.shoot = ModContent.ProjectileType<LegacyBoltArrow>();
            else if (item.type == ModContent.ItemType<AuroraBlazer>())
                item.shoot = ModContent.ProjectileType<LegacyAuroraFire>();
            else if (item.type == ModContent.ItemType<CleansingBlaze>())
                item.shoot = ModContent.ProjectileType<LegacyEssenceFire>();
            else if (item.type == ModContent.ItemType<Shadethrower>())
                item.shoot = ModContent.ProjectileType<LegacyShadeFire>();
            else if (item.type == ModContent.ItemType<SparkSpreader>())
                item.shoot = ModContent.ProjectileType<LegacySparkSpreaderFire>();
            else if (item.type == ModContent.ItemType<Leviatitan>())
            {
                item.shoot = ModContent.ProjectileType<LegacyAquaBlast>();
                item.UseSound = SoundID.Item92;
            }
            else if (item.type == ModContent.ItemType<SulphuricAcidCannon>())
            {
                item.shoot = ModContent.ProjectileType<LegacySulphuricBlast>();
                item.useAmmo = AmmoID.None;
                item.UseSound = SoundID.Item95;
            }
            else if (item.type == ModContent.ItemType<Svantechnical>())
            {
                item.useLimitPerAnimation = null;
                item.reuseDelay = 10;
                item.shootSpeed = 12f;
            }
            else if (item.type == ModContent.ItemType<PearlGod>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShockblastRound>();
                item.UseSound = SoundID.Item41;
            }
            else if (item.type == ModContent.ItemType<PolarisParrotfish>())
            {
                item.shoot = ModContent.ProjectileType<LegacyPolarStar>();
                item.UseSound = CalamityMod.Sounds.CommonCalamitySounds.LaserCannonSound;
                item.ArmorPenetration = 0;
            }
            else if (item.type == ModContent.ItemType<NullificationPistol>())
            {
                item.shoot = ModContent.ProjectileType<LegacyNullShot>();
                item.UseSound = SoundID.Item33;
            }
            else if (item.type == ModContent.ItemType<FlakKraken>())
            {
                // Still a held weapon (cannon of 2.0.1.005), without Calamity's rockets
                item.shoot = ModContent.ProjectileType<LegacyFlakKrakenGun>();
                item.useAmmo = AmmoID.None;
                item.UseSound = CalamityMod.Sounds.CommonCalamitySounds.LaserCannonSound;
                item.reuseDelay = 5;
                item.channel = true;
                item.noUseGraphic = true;
            }
            else if (item.type == ModContent.ItemType<Photoviscerator>())
            {
                // Flamethrower of 2.0.1.005 (fixed times set in CanUseItem)
                item.shoot = ModContent.ProjectileType<LegacyExoFire>();
                item.useTime = PhotoLeftUseTime;
                item.useAnimation = PhotoLeftUseAnimation;
                item.channel = false;
                item.noUseGraphic = false;
                item.autoReuse = true;
                item.UseSound = SoundID.Item34;
                item.shootSpeed = 18f;
            }
            else if (item.type == ModContent.ItemType<Starmada>())
            {
                // Held cannon of 2.0.1.005 (it fires by itself; sounds included)
                item.shoot = ModContent.ProjectileType<LegacyStarmadaGun>();
                item.useTime = item.useAnimation = 27;
                item.reuseDelay = 0;
                item.channel = true;
                item.noUseGraphic = true;
                item.UseSound = SoundID.Item92;
                item.shootSpeed = 16f;
            }
            else if (WasHoldout(item.type))
            {
                // Calamity only allows use with no Item.shoot in flight and only consumes ammo if there is one:
                // proxy shot never created, ammo consumed in Shoot
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.channel = false;
                item.noUseGraphic = false;
                item.UseSound = SoundID.Item11;
                if (item.type == ModContent.ItemType<DragonsBreath>())
                {
                    // The sound comes from Shoot; bullets instead of Calamity's gel
                    item.UseSound = null;
                    item.useAmmo = AmmoID.Bullet;
                    item.reuseDelay = DragonsBreathPause;
                }
                else if (item.type == ModContent.ItemType<Hellborn>())
                {
                    // Bullets; the barrel strikes on contact (area: CanHitNPC)
                    item.useAmmo = AmmoID.Bullet;
                    item.noMelee = false;
                }
                else if (item.type == ModContent.ItemType<FlakToxicannon>())
                {
                    item.useAmmo = AmmoID.None;
                    item.UseSound = SoundID.Item109;
                }
            }
        }

        // Photoviscerator of 2.0.1.005: fixed times (no modifier changes the fire rate, page notes)
        private const int PhotoLeftUseTime = 2;
        private const int PhotoLeftUseAnimation = 10;
        private const int PhotoRightUseTime = 27;

        // Dragon's Breath of 2.0.1.005
        private const int DragonsBreathPause = 15;
        private const int DragonsBreathPellets = 6;
        private const float DragonsBreathSpread = 0.018f;

        public override Vector2? HoldoutOffset(int type)
        {
            if (type == ModContent.ItemType<MagnaCannon>() || type == ModContent.ItemType<Seadragon>() || type == ModContent.ItemType<FirestormCannon>()
                || type == ModContent.ItemType<Hellborn>())
                return new Vector2(-10, 0);
            if (type == ModContent.ItemType<Leviatitan>() || type == ModContent.ItemType<Photoviscerator>())
                return new Vector2(-15, 0);
            if (type == ModContent.ItemType<FetidEmesis>() || type == ModContent.ItemType<Animosity>() || type == ModContent.ItemType<Svantechnical>()
                || type == ModContent.ItemType<PearlGod>() || type == ModContent.ItemType<NullificationPistol>())
                return new Vector2(-5, 0);
            return null;
        }

        // Firestorm Cannon's right click: spread of flares, three times slower
        public override bool AltFunctionUse(Item item, Player player) =>
            item.type == ModContent.ItemType<FirestormCannon>() || item.type == ModContent.ItemType<DragonsBreath>()
            || item.type == ModContent.ItemType<Photoviscerator>();

        public override float UseSpeedMultiplier(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<FirestormCannon>() && player.altFunctionUse == 2)
                return 1f / 3f;
            // Animosity: Calamity halves the speed of its right click, the times of 2.0.1.005 are set in CanUseItem
            if (item.type == ModContent.ItemType<Animosity>() && player.altFunctionUse == 2)
                return 2f;
            // Dragon's Breath: automatic fire slightly slower
            if (item.type == ModContent.ItemType<DragonsBreath>() && player.altFunctionUse == 2)
                return 0.8f;
            // Polaris Parrotfish: Calamity fires faster near enemies; not in 2.0.1.005
            // Nullification Pistol: speed depending on Calamity's fire mode; not in 2.0.1.005
            if ((item.type == ModContent.ItemType<PolarisParrotfish>() || item.type == ModContent.ItemType<NullificationPistol>()) && item.ModItem is not null)
            {
                float calamity = item.ModItem.UseSpeedMultiplier(player);
                return calamity > 0f ? 1f / calamity : 1f;
            }
            return 1f;
        }

        public override float UseTimeMultiplier(Item item, Player player)
        {
            // Hellborn: up to twice as fast after an explosion, decreasing over 10 s
            if (item.type == ModContent.ItemType<Hellborn>())
                return 1f - 0.5f * HellbornBoost(player);
            int shots = ShotsPerUse(item.type);
            return shots > 0 && item.useTime > 0 ? System.Math.Max(1, item.useAnimation / shots) / (float)item.useTime : 1f;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            // No right click (Calamity's Speed Blaster dash); Calamity resets its sound on each use
            if (item.type == ModContent.ItemType<SpeedBlaster>())
                item.UseSound = null;
            else if (item.type == ModContent.ItemType<Leviatitan>())
                item.UseSound = SoundID.Item92;
            else if (item.type == ModContent.ItemType<FirestormCannon>())
                return true;
            else if (item.type == ModContent.ItemType<Starmada>())
                return player.altFunctionUse != 2 && player.ownedProjectileCounts[item.shoot] <= 0;
            else if (item.type == ModContent.ItemType<Photoviscerator>())
            {
                bool flares = player.altFunctionUse == 2;
                item.shoot = flares ? ModContent.ProjectileType<LegacyExoFlareCluster>() : ModContent.ProjectileType<LegacyExoFire>();
                item.useTime = flares ? PhotoRightUseTime : PhotoLeftUseTime;
                item.useAnimation = flares ? PhotoRightUseTime : PhotoLeftUseAnimation;
                return true;
            }
            else if (item.type == ModContent.ItemType<DragonsBreath>())
            {
                // Right click: automatic fire without a pause between bursts
                item.reuseDelay = player.altFunctionUse == 2 ? 0 : DragonsBreathPause;
                return true;
            }
            else if (item.type == ModContent.ItemType<Animosity>())
            {
                // Fixed times of 2.0.1.005 (page notes): burst of three bullets or precision shot
                bool burst = player.altFunctionUse == 2;
                item.useTime = burst ? 4 : 35;
                item.useAnimation = burst ? 12 : 35;
                item.reuseDelay = burst ? 13 : 0;
                item.UseSound = burst ? SoundID.Item31 : SoundID.Item40;
                item.shootSpeed = burst ? 10f : 15f;
                return true;
            }
            return player.altFunctionUse != 2;
        }

        private static float HellbornBoost(Player player) => player.GetModPlayer<FullFandomRefontesPlayer>().HellbornBoost / 600f;

        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
        {
            if (item.type == ModContent.ItemType<Hellborn>())
                damage *= 1f + HellbornBoost(player);
        }

        public override void ModifyWeaponKnockback(Item item, Player player, ref StatModifier knockback)
        {
            if (item.type == ModContent.ItemType<Hellborn>())
                knockback *= 1f + HellbornBoost(player);
        }

        public override void HoldItem(Item item, Player player)
        {
            // Hellborn: no Calamity shot counter
            if (item.type == ModContent.ItemType<Hellborn>())
                player.Calamity().cooldowns.Remove(CalamityMod.Cooldowns.HellbornShots.ID);
        }

        // Hellborn: the barrel only strikes along its path (2.0.1.005)
        public override bool? CanHitNPC(Item item, Player player, NPC target)
        {
            if (item.type != ModContent.ItemType<Hellborn>())
                return null;
            float point = 0f;
            Vector2 end = player.MountedCenter + (player.itemRotation + (player.direction < 0 ? MathHelper.Pi : 0f)).ToRotationVector2() * 66f;
            return Collision.CheckAABBvLineCollision(target.Hitbox.TopLeft(), target.Hitbox.Size(), player.MountedCenter, end, 15f, ref point) ? null : false;
        }

        public override void ModifyHitNPC(Item item, Player player, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (item.type != ModContent.ItemType<Hellborn>())
                return;
            player.GetModPlayer<FullFandomRefontesPlayer>().HellbornBoost = 600;
            // [choix] 2.0.1.005: hit ×5 plus an extra hit of the weapon's damage, here a single hit ×6
            modifiers.SourceDamage *= 6f;
            HellbornExplosion(target);
        }

        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.type == ModContent.ItemType<Hellborn>())
                target.AddBuff(BuffID.OnFire, 360);
        }

        private static void HellbornExplosion(NPC target)
        {
            Vector2 drift = (target.rotation - MathHelper.PiOver2).ToRotationVector2() * target.velocity.Length();
            SoundEngine.PlaySound(SoundID.Item14, target.position);
            Vector2 Inside() => target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * (float)Main.rand.NextDouble() * target.width / 2f;
            for (int i = 0; i < 80; i++)
            {
                Dust dust = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 200, default, 3.4f);
                dust.position = Inside();
                dust.noGravity = true;
                dust.velocity.Y -= 6f;
                dust.velocity *= 3f;
                dust.velocity += drift * Main.rand.NextFloat();
                // 2.0.1.005 modified the same dust again instead of the second one
                Dust.NewDust(target.position, target.width, target.height, 174, 0f, 0f, 100, default, 1.6f);
                dust.position = Inside();
                dust.velocity.Y -= 6f;
                dust.velocity *= 2f;
                dust.fadeIn = 1f;
                dust.color = Color.Crimson * 0.5f;
                dust.velocity += drift * Main.rand.NextFloat();
            }
            for (int i = 0; i < 40; i++)
            {
                Dust dust = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 0, default, 4f);
                dust.position = target.Center + Vector2.UnitX.RotatedByRandom(MathHelper.Pi).RotatedBy(target.velocity.ToRotation()) * target.width / 3f;
                dust.noGravity = true;
                dust.velocity.Y -= 6f;
                dust.velocity *= 0.5f;
                dust.velocity += drift * (0.6f + 0.6f * Main.rand.NextFloat());
            }
        }

        public override bool CanConsumeAmmo(Item weapon, Item ammo, Player player)
        {
            // Ammo consumed by hand in Shoot (Calamity saves more than the page)
            if (weapon.type == ModContent.ItemType<Svantechnical>())
                return false;
            if (weapon.type == ModContent.ItemType<OverloadedBlaster>())
                return Main.rand.NextFloat() < 0.67f / (1f - OverloadedBlaster.AmmoSavedPercent / 100f); // + Calamity's 25% = 33%
            float saved = AmmoSaved(weapon.type);
            return saved <= 0f || Main.rand.NextFloat() >= saved;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ModContent.ItemType<MagnaCannon>())
            {
                for (int i = 0; i < 3; i++)
                    Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyMagnaBlast>(), damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<SpeedBlaster>())
            {
                // [technique] 2.0.1.005 fired the bullet with the non-normalized offset to the cursor: weapon speed here
                Vector2 v = velocity + new Vector2(Main.rand.Next(-1, 2), Main.rand.Next(-1, 2)) * 0.5f;
                Projectile.NewProjectile(source, position.X, position.Y - player.gravDir * 4f, v.X, v.Y, ProjectileID.PainterPaintball, damage, knockback, player.whoAmI, 0f, Main.rand.Next(12) / 6f);
            }
            else if (item.type == ModContent.ItemType<OverloadedBlaster>())
            {
                for (int i = 0; i < 5; i++)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-40, 41), Main.rand.Next(-40, 41)) * 0.05f;
                    Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacySlimeBolt>(), damage, knockback, player.whoAmI);
                }
            }
            else if (item.type == ModContent.ItemType<Meowthrower>())
            {
                int count = Main.rand.Next(1, 3);
                for (int i = 0; i < count; i++)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-15, 16), Main.rand.Next(-15, 16)) * 0.05f;
                    // 2.0.1.005: one chance in three of a pink flame (MeowFire2), blue otherwise
                    Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacyMeowFire>(), damage, knockback, player.whoAmI, 0f, Main.rand.NextBool(3) ? 1f : 0f);
                }
            }
            else if (item.type == ModContent.ItemType<AuroraBlazer>())
            {
                // Number of points of the star: 4 to 10, made odd by the flame
                Vector2 v = velocity + new Vector2(Main.rand.NextFloat(-15f, 15f), Main.rand.NextFloat(-15f, 15f)) * 0.05f;
                Projectile.NewProjectile(source, position, v, item.shoot, damage, knockback, player.whoAmI, Main.rand.Next(4, 11));
            }
            else if (item.type == ModContent.ItemType<CleansingBlaze>())
            {
                int count = Main.rand.Next(2, 4);
                for (int i = 0; i < count; i++)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-15, 16), Main.rand.Next(-15, 16)) * 0.05f;
                    Projectile.NewProjectile(source, position, v, item.shoot, damage, knockback, player.whoAmI);
                }
            }
            else if (item.type == ModContent.ItemType<Shadethrower>() || item.type == ModContent.ItemType<SparkSpreader>())
                Projectile.NewProjectile(source, position, velocity, item.shoot, damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<Barinade>())
            {
                int shot = CalamityUtils.CheckWoodenAmmo(type, player) ? ModContent.ProjectileType<LegacyBoltArrow>() : type;
                Projectile.NewProjectile(source, position, velocity, shot, damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<Leviatitan>())
            {
                Vector2 v = velocity + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)) * 0.05f;
                if (type == ProjectileID.Bullet)
                {
                    // Page: one chance in four of a poisoned jet (one in three in the old code)
                    if (Main.rand.NextBool(4))
                        Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacyAquaBlastToxic>(), (int)(damage * 1.5), knockback, player.whoAmI);
                    else
                        Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacyAquaBlast>(), damage, knockback, player.whoAmI);
                }
                else
                    Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<SulphuricAcidCannon>())
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacySulphuricBlast>(), damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<FetidEmesis>())
            {
                ConsumeAmmo(player, item, 0.4f);
                if (Main.rand.NextBool(8))
                {
                    Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<LegacyEmesisGore>(), damage, knockback, player.whoAmI);
                    for (int i = 0; i < 5; i++)
                    {
                        Dust dust = Dust.NewDustDirect(position, 10, 10, 27);
                        dust.velocity = Vector2.Normalize(velocity).RotatedByRandom(MathHelper.ToRadians(15f));
                        dust.noGravity = true;
                    }
                    if (player.Calamity().soundCooldown <= 0)
                    {
                        // Wall of Flesh vomit
                        Terraria.Audio.SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = SoundID.NPCDeath13.Volume * 0.5f }, position);
                        player.Calamity().soundCooldown = 120;
                    }
                }
                else
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<Seadragon>())
            {
                FullFandomRefontesPlayer state = player.GetModPlayer<FullFandomRefontesPlayer>();
                Vector2 v = velocity + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)) * 0.05f;
                if (state.SeadragonShot > 17)
                {
                    // 18th shot: rocket, without ammo
                    state.SeadragonShot = 1;
                    Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacySeaDragonRocket>(), damage * 5, knockback, player.whoAmI);
                }
                else
                {
                    if (state.SeadragonShot % 2 == 1)
                    {
                        ConsumeAmmo(player, item, 0f);
                        Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
                    }
                    else
                        Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacyArcherfishShot>(), damage, knockback, player.whoAmI);
                    state.SeadragonShot++;
                }
            }
            else if (item.type == ModContent.ItemType<FirestormCannon>())
            {
                ConsumeAmmo(player, item, 0.7f);
                // Calamity replaces the type with its held projectile: the flare comes from the ammo
                int flare = player.ChooseAmmo(item)?.shoot ?? ProjectileID.Flare;
                if (flare <= ProjectileID.None || flare == ModContent.ProjectileType<LegacyShootProxy>())
                    flare = ProjectileID.Flare;
                bool spread = player.altFunctionUse == 2;
                int count = spread ? Main.rand.Next(4, 6) : Main.rand.Next(1, 3);
                for (int i = 0; i < count; i++)
                {
                    int r = spread ? 50 : 40;
                    Vector2 v = (spread ? velocity * 2f : velocity) + new Vector2(Main.rand.Next(-r, r + 1), Main.rand.Next(-r, r + 1)) * 0.05f;
                    Projectile p = Projectile.NewProjectileDirect(source, position, v, flare, spread ? (int)(damage * 1.4) : damage, knockback, player.whoAmI);
                    p.DamageType = DamageClass.Ranged;
                    p.penetrate = spread ? 1 : 3;
                    p.timeLeft = spread ? 600 : 200;
                }
            }
            else if (item.type == ModContent.ItemType<Animosity>())
            {
                if (player.altFunctionUse == 2)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)) * 0.05f;
                    Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
                }
                else
                    Projectile.NewProjectile(source, position, velocity, ProjectileID.BulletHighVelocity, (int)(damage * 5.8f), knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<Svantechnical>())
            {
                ConsumeAmmo(player, item, 0.7f);
                // [technique] 2.0.1.005 fired the stream's bullet with the non-normalized offset to the cursor: weapon speed here
                Vector2 v = velocity + new Vector2(Main.rand.Next(-1, 2), Main.rand.Next(-1, 2)) * 0.5f;
                Projectile.NewProjectile(source, position.X, position.Y - player.gravDir * 4f, v.X, v.Y, type, damage, knockback, player.whoAmI, 0f, Main.rand.Next(12) / 6f);
                // Spread from the cursor, if it is in sight
                Vector2 from = Collision.CanHitLine(player.Center, 0, 0, Main.MouseWorld, 0, 0) ? Main.MouseWorld : player.RotatedRelativePoint(player.MountedCenter, true);
                int count = Main.rand.Next(2, 4);
                for (int i = 0; i < count; i++)
                {
                    Vector2 s = velocity + new Vector2(Main.rand.Next(-60, 61), Main.rand.Next(-60, 61)) * 0.05f;
                    Projectile.NewProjectile(source, from, s, type, damage, knockback, player.whoAmI);
                }
            }
            else if (item.type == ModContent.ItemType<PearlGod>())
            {
                FullFandomRefontesPlayer state = player.GetModPlayer<FullFandomRefontesPlayer>();
                int shockblast = ModContent.ProjectileType<LegacyShockblastRound>();
                if (state.PearlGodSpread > 6)
                {
                    // Seventh shot: three big shockwaves
                    state.PearlGodSpread = 1;
                    for (int i = 0; i < 3; i++)
                        Projectile.NewProjectileDirect(source, position, velocity, shockblast, damage * 2, knockback * 2f, player.whoAmI, 0f, 10f).extraUpdates += 9;
                }
                else
                {
                    int spread = state.PearlGodSpread;
                    float rotation = MathHelper.ToRadians(spread);
                    int loops = spread <= 2 ? 1 : spread <= 4 ? 2 : 3;
                    for (int i = 0; i < loops; i++)
                    {
                        Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(-rotation * (i + 1)), type, (int)(damage * 0.5), knockback * 0.5f, player.whoAmI).extraUpdates += spread;
                        Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(rotation * (i + 1)), type, (int)(damage * 0.5), knockback * 0.5f, player.whoAmI).extraUpdates += spread;
                    }
                    Projectile.NewProjectileDirect(source, position, velocity, shockblast, damage, knockback, player.whoAmI, 0f, spread).extraUpdates += spread;
                    state.PearlGodSpread++;
                }
            }
            else if (item.type == ModContent.ItemType<PolarisParrotfish>())
            {
                int level = player.GetModPlayer<FullFandomRefontesPlayer>().PolarisLevel;
                Projectile.NewProjectile(source, position, velocity, item.shoot, level == 1 ? (int)(damage * 1.25) : damage, knockback, player.whoAmI, 0f, level);
            }
            else if (item.type == ModContent.ItemType<NullificationPistol>())
                Projectile.NewProjectile(source, position, velocity, item.shoot, damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<DragonsBreath>())
                ShootDragonsBreath(item, player, source, position, velocity, type, damage, knockback);
            else if (item.type == ModContent.ItemType<Hellborn>())
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-15, 16), Main.rand.Next(-15, 16)) * 0.05f;
                    if (type == ProjectileID.Bullet)
                    {
                        Projectile bullet = Projectile.NewProjectileDirect(source, position, v, ProjectileID.ExplosiveBullet, damage, knockback, player.whoAmI);
                        bullet.usesLocalNPCImmunity = true;
                        bullet.localNPCHitCooldown = 10;
                    }
                    else
                        Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
                }
            }
            else if (item.type == ModContent.ItemType<FlakKraken>())
                Projectile.NewProjectile(source, position, velocity, item.shoot, damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<Starmada>())
                Projectile.NewProjectile(source, position, velocity, item.shoot, 0, 0f, player.whoAmI);
            else if (item.type == ModContent.ItemType<Photoviscerator>())
            {
                if (player.altFunctionUse == 2)
                {
                    // Cluster of flares (speed 17), a little in front of the barrel
                    Vector2 start = position + velocity.SafeNormalize(Vector2.UnitX) * 80f;
                    Projectile.NewProjectile(source, start, velocity.SafeNormalize(Vector2.UnitX) * 17f, ModContent.ProjectileType<LegacyExoFlareCluster>(), damage, knockback, player.whoAmI);
                }
                else
                {
                    for (int i = 0; i < 2; i++)
                        Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyExoFire>(), damage, knockback, player.whoAmI);
                    // [choix] Two light bombs one time in eight per shot (page: 12.5%; the old code: on the last shot of
                    // each use, one time in five)
                    if (Main.rand.NextBool(8))
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            int yDirection = (i == 0).ToDirectionInt();
                            Vector2 start = position + velocity.SafeNormalize(Vector2.UnitX) * 64f * (i + 1);
                            Projectile bomb = Projectile.NewProjectileDirect(source, start, velocity.RotatedBy(0.2f * yDirection), ModContent.ProjectileType<LegacyExoLight>(), damage, knockback, player.whoAmI);
                            bomb.localAI[1] = yDirection;
                            bomb.netUpdate = true;
                        }
                    }
                }
            }
            else if (item.type == ModContent.ItemType<FlakToxicannon>())
            {
                // Only within a 45° cone above the player
                float angle = velocity.ToRotation() + MathHelper.PiOver2;
                if (angle > -MathHelper.PiOver4 && angle < MathHelper.PiOver4)
                    Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyToxicannonShot>(), damage, knockback, player.whoAmI);
            }
            return false;
        }

        private static void ShootDragonsBreath(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            ConsumeAmmo(player, item, 0.66f);
            SoundEngine.PlaySound(SoundID.Item38, position);
            int round = ModContent.ProjectileType<LegacyDragonsBreathRound>();
            int[] bullets = new int[DragonsBreathPellets];
            float spreadFactor = 1f;
            bool blast = false;
            if (player.altFunctionUse == 2)
            {
                // Automatic fire: three bullets and three Dragon's Breath mixed at random, wider spread
                damage = (int)(damage * 0.8f);
                for (int i = 0; i < bullets.Length; i++)
                    bullets[i] = type;
                for (int added = 0; added < bullets.Length / 2;)
                {
                    int i = Main.rand.Next(bullets.Length);
                    if (bullets[i] != round)
                    {
                        bullets[i] = round;
                        added++;
                    }
                }
                spreadFactor = 1.52f;
            }
            else if (player.itemAnimation >= player.itemAnimationMax - 1)
            {
                // First shot of the burst: six bullets
                for (int i = 0; i < bullets.Length; i++)
                    bullets[i] = type;
            }
            else
            {
                // Second shot: six Dragon's Breath, tight spread, puff of smoke
                SoundEngine.PlaySound(SoundID.Item74, position);
                for (int i = 0; i < bullets.Length; i++)
                    bullets[i] = round;
                spreadFactor = 0.5f;
                blast = true;
            }
            float angle = DragonsBreathSpread * -0.5f * (bullets.Length - 1) * spreadFactor;
            for (int i = 0; i < bullets.Length; i++)
            {
                Vector2 v = velocity.RotatedBy(angle);
                Projectile.NewProjectile(source, position, v, bullets[i], damage, knockback, player.whoAmI);
                angle += DragonsBreathSpread * spreadFactor;
                if (blast)
                    DragonsBreathSmoke(item, position, v);
            }
        }

        private static void DragonsBreathSmoke(Item item, Vector2 position, Vector2 velocity)
        {
            position += velocity.SafeNormalize(Vector2.Zero) * item.width * item.scale * 0.71f;
            for (int i = 0; i < 30; i++)
            {
                int roll = Main.rand.Next(6);
                int dustID = roll == 0 ? 262 : roll <= 2 ? 54 : 53;
                Vector2 v = new Vector2(Main.rand.NextFloat(3f, 13f), 0f).RotatedBy(velocity.ToRotation()).RotatedBy(-0.06f).RotatedByRandom(0.12f);
                if (Main.rand.NextBool(4))
                    v = Vector2.Lerp(v, -Vector2.UnitY * v.Length(), Main.rand.NextFloat(0.6f, 0.85f)) * 0.6f;
                Dust dust = Dust.NewDustDirect(position, 1, 1, dustID, v.X, v.Y, 0, default, Main.rand.NextFloat(0.5f, 1.6f));
                dust.noGravity = true;
                dust.position = position;
            }
        }

        /// <summary>
        /// [technique] Ammo consumed by hand for the former held-projectile weapons (their CanConsumeAmmo only
        /// consumes with that projectile in flight): share saved from the page, then Terraria's reductions.
        /// </summary>
        internal static void ConsumeAmmo(Player player, Item weapon, float saved)
        {
            if (saved > 0f && Main.rand.NextFloat() < saved)
                return;
            Item ammo = player.ChooseAmmo(weapon);
            if (ammo == null || ammo.IsAir || !ammo.consumable)
                return;
            if (player.ammoBox && Main.rand.NextBool(5) || player.ammoPotion && Main.rand.NextBool(5) || player.ammoCost80 && Main.rand.NextBool(5)
                || player.ammoCost75 && Main.rand.NextBool(4) || player.huntressAmmoCost90 && Main.rand.NextBool(10) || player.chloroAmmoCost80 && Main.rand.NextBool(5))
                return;
            if (--ammo.stack <= 0)
                ammo.TurnToAir();
        }

        // Page tooltip instead of Calamity's
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            string key = "Mods.CalamityFandom.FullFandomRefontes." + item.ModItem.Name + ".Tooltip";
            if (!Language.Exists(key))
                return;
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            string[] lines = Language.GetTextValue(key).Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }

    /// <summary>
    /// Starmada: the current Starmada refuses any use (everything goes through its held rifle); Photoviscerator: it only consumes
    /// ammo with its held beam in flight. Skipped in Full Fandom.
    /// </summary>
    public class FullFandomRefontesHooks : ModSystem
    {
        private delegate bool orig_StarmadaCanUseItem(Starmada self, Player player);
        private delegate bool orig_PhotoCanConsumeAmmo(Photoviscerator self, Item ammo, Player player);

        public override void Load()
        {
            MonoModHooks.Add(typeof(Starmada).GetMethod(nameof(Starmada.CanUseItem)),
                (orig_StarmadaCanUseItem orig, Starmada self, Player player) => FandomMode.IsFull || orig(self, player));
            // Current Photoviscerator: no ammo to create its held beam; in Full Fandom, 90% saved (FullFandomRefontes)
            MonoModHooks.Add(typeof(Photoviscerator).GetMethod(nameof(Photoviscerator.CanConsumeAmmo)),
                (orig_PhotoCanConsumeAmmo orig, Photoviscerator self, Item ammo, Player player) => FandomMode.IsFull || orig(self, ammo, player));
        }
    }

    /// <summary>State of the weapons of 2.0.1.005 in Full Fandom: Seadragon counter, Firestorm Cannon right click.</summary>
    public class FullFandomRefontesPlayer : ModPlayer
    {
        public int SeadragonShot = 1;
        public int PearlGodSpread = 1;

        /// <summary>Polaris Parrotfish hits since the last lost Polaris Boost (10: tier 1, 20: tier 2).</summary>
        public int PolarisHits;

        /// <summary>Hellborn: frames left of the bonus after a contact explosion (600 = 10 s).</summary>
        public int HellbornBoost;

        public override void UpdateDead() => HellbornBoost = 0;

        public int PolarisLevel => PolarisHits >= 20 ? 2 : PolarisHits >= 10 ? 1 : 0;

        public override void PostUpdateMiscEffects()
        {
            if (HellbornBoost > 0)
                HellbornBoost--;
            // Polaris Boost lost (end of the buff or another item in hand): tiers reset
            int boost = ModContent.BuffType<Content.Legacy.Buffs.StatBuffs.PolarisBoost>();
            if (!FandomMode.IsFull || !Player.HasBuff(boost) || Player.HeldItem.type != ModContent.ItemType<PolarisParrotfish>())
            {
                Player.ClearBuff(boost);
                PolarisHits = 0;
            }
        }

        public override void UpdateLifeRegen()
        {
            if (Player.HasBuff(ModContent.BuffType<Content.Legacy.Buffs.StatBuffs.PolarisBoost>()))
            {
                Player.lifeRegen += 1;
                Player.lifeRegenTime += 1;
            }
        }

        // Page: "Buffs are removed on hit" (2.0.1.005 only removed one tier)
        public override void OnHurt(Player.HurtInfo info)
        {
            Player.ClearBuff(ModContent.BuffType<Content.Legacy.Buffs.StatBuffs.PolarisBoost>());
            PolarisHits = 0;
        }

        // Svantechnical scope on right click (2.0.1.005: Calamity's list of scoped weapons)
        public override void PostUpdateEquips()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<Svantechnical>())
                Player.scope = true;
            // Starmada: no Calamity held rifle (created as soon as the weapon is held if there is none)
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<Starmada>())
            {
                int holdout = ModContent.ProjectileType<CalamityMod.Projectiles.Ranged.StarmadaHoldout>();
                Player.ownedProjectileCounts[holdout] = System.Math.Max(1, Player.ownedProjectileCounts[holdout]);
            }
        }

        public override bool PreItemCheck()
        {
            // Calamity refuses to use the Firestorm Cannon while right click is held (its held projectile handles it):
            // right click becomes the page's spread of flares again
            if (FandomMode.IsFull && Player.whoAmI == Main.myPlayer && Player.HeldItem.type == ModContent.ItemType<FirestormCannon>())
                Player.Calamity().mouseRight = false;
            return true;
        }
    }
}
