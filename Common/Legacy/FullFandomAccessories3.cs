using System;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatBuffs;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Accessories;
using CalamityMod.NPCs.Abyss;
using CalamityMod.NPCs.NormalNPCs;
using CalamityMod.NPCs.SunkenSea;
using CalamityMod.Projectiles.Boss;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Projectiles.Rogue;
using CalamityMod.Projectiles.Summon;
using CalamityMod.Projectiles.Typeless;
using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using CooldownIDs = CalamityMod.Cooldowns;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Third batch of Calamity accessories with the effects of their wiki pages, in Full Fandom.
    /// - Wiki: Calamity.txt, Hallowed Rune.txt, Heart of Darkness.txt, Nebulous Core.txt, Old Die.txt, Plagued Fuel Pack.txt
    /// - Wiki: Rover Drive.txt, Spirit Glyph.txt, Stress Pills.txt, Supreme Bait Tackle Box Fishing Station.txt, The Transformer.txt
    /// - Wiki: Venerated Locket.txt, Void of Calamity.txt, Yharim's Gift.txt
    /// </summary>
    public class FullFandomAccessories3 : ModSystem
    {
        /// <summary>Accessories hooked here, for the self-test.</summary>
        public const int Count = 10;

        /// <summary>Calamity: damage of the burning sigil on the page (12 hits per second, as in the game).</summary>
        private const float SigilDamage = 212f;
        private static bool sigilPatched;

        private static AccessoryPlayer3 Of(Player player) => player.GetModPlayer<AccessoryPlayer3>();

        public override void Load()
        {
            FullFandomAccessories.Add<HeartofDarkness>(p =>
            {
                p.Calamity().heartOfDarkness = true;
                Of(p).SlowRage = true;
            });
            FullFandomAccessories.Add<StressPills>(p =>
            {
                p.statDefense += 4;
                Of(p).StressPills = true;
            });
            FullFandomAccessories.Add<NebulousCore>(p =>
            {
                p.GetDamage(DamageClass.Generic) += 0.1f;
                p.Calamity().nebulousCore = true;
                Of(p).Nebulous = true;
                Of(p).SpawnNebulaStar();
            });
            FullFandomAccessories.Add<OldDie>(p => Of(p).Die = true);
            FullFandomAccessories.Add<PlaguedFuelPack>(p =>
            {
                CalamityPlayer calamity = p.Calamity();
                calamity.rogueDashItem = ContentSamples.ItemsByType[ModContent.ItemType<PlaguedFuelPack>()];
                calamity.plaguedFuelPack = true;
                calamity.rogueVelocity += 0.15f;
                calamity.stealthGenStandstill += 0.1f;
                calamity.stealthGenMoving += 0.1f;
                p.GetDamage<RogueDamageClass>() += 0.05f;
                Of(p).FuelPack = true;
            });
            FullFandomAccessories.Add<RoverDrive>(p => Of(p).UpdateRoverShield());
            FullFandomAccessories.Add<SupremeBaitTackleBoxFishingStation>(p =>
            {
                p.fishingSkill += 80;
                p.accFishingLine = p.accTackleBox = p.accLavaFishing = p.sonarPotion = true;
                Of(p).FishingStation = true;
            });
            FullFandomAccessories.Add<TheTransformer>(p =>
            {
                p.buffImmune[BuffID.Electrified] = true;
                Of(p).Transformer = true;
            });
            FullFandomAccessories.Add<VoidofCalamity>(p =>
            {
                p.GetDamage(DamageClass.Generic) += 0.15f;
                p.endurance -= 0.1f;
                if (p.immune && p.miscCounter % 10 == 0 && p.whoAmI == Main.myPlayer)
                    CalamityUtils.ProjectileRain(p.GetSource_FromThis(), p.Center, 400f, 100f, 500f, 800f, 5.5f, ModContent.ProjectileType<StandingFire>(),
                        FullFandomAccessories2.AverageDamage(p, 30f), 5f, p.whoAmI);
            });
            FullFandomAccessories.Add<YharimsGift>(p =>
            {
                p.moveSpeed += 0.15f;
                p.GetDamage(DamageClass.Generic) += 0.15f;
                Of(p).UpdateGift();
            });

            // Calamity: damage of the sigil
            MonoModHooks.Modify(typeof(CalamityPlayer).GetMethod("HandleBlazingMouseEffects", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance), il =>
            {
                ILCursor cursor = new(il);
                if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdcR4(CalamityMod.Items.Accessories.Calamity.BaseDamage)))
                    return;
                cursor.EmitDelegate<Func<float, float>>(damage => FandomMode.IsFull ? SigilDamage : damage);
                sigilPatched = true;
            });
            Debug.SelfTest.ExtraChecks.Add(Check);
        }

        public override void PostSetupContent()
        {
            if (!FandomMode.IsFull)
                return;
            HallowedRune.DefenseBoost = 8;
            HallowedRune.RegenBoost = 3;
            SpiritGlyph.DefenseBoost = 10;
            SpiritGlyph.RegenBoost = 5;
            SpiritGlyph.SummonDamageBoost = 0.2f;
        }

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;

            static Player Wear<T>() where T : ModItem
            {
                Player player = new() { whoAmI = Main.maxPlayers, statDefense = Player.DefenseStat.Default };
                ItemLoader.UpdateAccessory(ContentSamples.ItemsByType[ModContent.ItemType<T>()].Clone(), player, true);
                return player;
            }
            static bool Near(float a, float b) => Math.Abs(a - b) < 0.001f;

            Player calamity = Wear<VoidofCalamity>();
            test.Expect(Near(calamity.endurance, full ? -0.1f : 0f) && Near(calamity.GetDamage(DamageClass.Generic).Additive, full ? 1.15f : 1.12f), $"Void of Calamity: {calamity.endurance} damage reduction");
            Player gift = Wear<YharimsGift>();
            test.Expect(Near(gift.GetDamage(DamageClass.Generic).Additive, full ? 1.15f : 1.1f) && gift.noKnockback != full, "Yharim's Gift: 15% damage in Full Fandom");
            Player station = Wear<SupremeBaitTackleBoxFishingStation>();
            test.Expect(station.fishingSkill == (full ? 80 : 50) && station.sonarPotion == full, $"Supreme Bait Tackle Box Fishing Station: {station.fishingSkill} fishing skill");
            Player rover = Wear<RoverDrive>();
            test.Expect((int)rover.statDefense == (full ? 15 : 0) && rover.Calamity().roverDrive != full, $"Rover Drive: {(int)rover.statDefense} defense");
            test.Expect(Wear<TheTransformer>().Calamity().transformer != full, "The Transformer: no blobs in Full Fandom");
            Player pack = Wear<PlaguedFuelPack>();
            test.Expect(pack.Calamity().plaguedFuelPack && Near(pack.Calamity().rogueVelocity, 1.15f), "Plagued Fuel Pack: velocity");
            test.Expect(SpiritGlyph.DefenseBoost == (full ? 10 : 2) && HallowedRune.DefenseBoost == (full ? 8 : 5), "Spirit Glyph and Hallowed Rune: buffs of their pages in Full Fandom");
            test.Expect(sigilPatched, "Calamity: damage of the sigil found");

            float low = 1f, high = 1f;
            for (int i = 0; i < 500; i++)
            {
                float roll = AccessoryPlayer3.RollDie(false);
                low = Math.Min(low, roll);
                high = Math.Max(high, roll);
            }
            test.Expect(low is >= 0.9215f and < 0.94f && high is <= 1.1205f and > 1.1f, $"Old Die: from {low} to {high}");
        }
    }

    /// <summary>Effects of the accessories above that need more than a stat.</summary>
    public class AccessoryPlayer3 : ModPlayer
    {
        private const int ShieldTime = 60 * 10, ShieldRecharge = 60 * 20, FuelPackCooldown = 60 * 3, ReviveLife = 100, StarDamage = 1500, MeteorDamage = 750, DragonDustDamage = 175;

        public bool SlowRage, StressPills, Nebulous, Die, FuelPack, Rover, FishingStation, Transformer;
        private int roverTimer, dragonTimer;
        private float lastRage, adrenalineBeforeHit;

        public override void ResetEffects()
        {
            if (!Rover)
                roverTimer = 0;
            SlowRage = StressPills = Nebulous = Die = FuelPack = Rover = FishingStation = Transformer = false;
        }

        public override void PostUpdateMiscEffects()
        {
            CalamityPlayer calamity = Player.Calamity();
            // Heart of Darkness: 1% of the Rage meter per second, where Calamity gives 2%
            float generated = calamity.rage - lastRage, constant = calamity.rageMax * HeartofDarkness.RagePerSecond / 60f;
            if (SlowRage && !calamity.rageModeActive && !calamity.shatteredCommunity && generated > 0f && generated <= constant * 1.01f && calamity.rage < calamity.rageMax)
                calamity.rage -= generated * 0.5f;
            lastRage = calamity.rage;

            if (FuelPack && calamity.cooldowns.TryGetValue(CooldownIDs.RogueBooster.ID, out var booster) && booster.duration < FuelPackCooldown)
            {
                booster.timeLeft += FuelPackCooldown - booster.duration;
                booster.duration = FuelPackCooldown;
            }

            if (!FandomMode.IsFull)
                return;
            if (Player.HasBuff<HallowedRuneDefense>())
                Player.endurance += 0.04f;
            if (Player.HasBuff<SpiritDefense>())
                Player.endurance += 0.05f;
        }

        public override void PostUpdateRunSpeeds()
        {
            if (!StressPills)
                return;
            Player.maxRunSpeed *= 1.05f;
            Player.accRunSpeed *= 1.05f;
            Player.runAcceleration *= 1.05f;
        }

        /// <summary>15 defense for 10 seconds, then 20 seconds of recharge. The shield drawn is the one Calamity shows in a vanity slot.</summary>
        public void UpdateRoverShield()
        {
            Rover = true;
            if (roverTimer < ShieldTime)
            {
                Player.statDefense += 15;
                Player.Calamity().roverDriveShieldVisible = true;
                if (Player.whoAmI == Main.myPlayer && roverTimer == 1)
                    SoundEngine.PlaySound(RoverDrive.ActivationSound, Player.Center);
            }
            else if (Player.whoAmI == Main.myPlayer && roverTimer == ShieldTime)
                SoundEngine.PlaySound(RoverDrive.BreakSound, Player.Center);
            roverTimer = (roverTimer + 1) % (ShieldTime + ShieldRecharge);
        }

        public void SpawnNebulaStar()
        {
            int type = ModContent.ProjectileType<NebulaStar>();
            if (Player.whoAmI != Main.myPlayer || !Main.rand.NextBool(45) || Player.ownedProjectileCounts[type] >= NebulousCore.MaxStars || Main.rand.Next(15) < Player.ownedProjectileCounts[type])
                return;
            for (int i = 0; i < 50; i++)
            {
                float range = Main.rand.NextFloat(200 - i * 2, 400 + i * 2);
                Vector2 center = Player.Center + new Vector2(Main.rand.NextFloat(-range, range), Main.rand.NextFloat(-range, range));
                if (Collision.SolidCollision(center, 24, 24) || Collision.WetCollision(center, 24, 24) || !Collision.CanHit(Player.Center, 1, 1, center, 1, 1))
                    continue;
                int damage = (int)Player.GetBestClassDamage().ApplyTo(StarDamage);
                Projectile.NewProjectile(Player.GetSource_FromThis(), center, Vector2.Zero, type, damage, 3f, Player.whoAmI);
                return;
            }
        }

        /// <summary>Yharim's Gift: dragon dust once per second while moving, meteors while invincible.</summary>
        public void UpdateGift()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (Player.StandingStill())
                dragonTimer = 60;
            else if (--dragonTimer <= 0)
            {
                int damage = (int)Player.GetBestClassDamage().ApplyTo(DragonDustDamage);
                Projectile.NewProjectileDirect(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ModContent.ProjectileType<DragonDust>(), damage, 5f, Player.whoAmI).timeLeft = 60;
                dragonTimer = 60;
            }
            if (Player.immune && Player.miscCounter % 8 == 0)
            {
                int damage = (int)Player.GetBestClassDamage().ApplyTo(MeteorDamage);
                CalamityUtils.ProjectileRain(Player.GetSource_FromThis(), Player.Center, 400f, 100f, 500f, 800f, 22f, ModContent.ProjectileType<SkyFlareFriendly>(), damage, 9f, Player.whoAmI);
            }
        }

        // Nebulous Core: Calamity has just revived the player with 300 life

        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource)
        {
            if (Nebulous && Player.Calamity().cooldowns.TryGetValue(CooldownIDs.NebulousCore.ID, out var revive) && revive.timeLeft >= NebulousCore.ReviveCooldown && Player.statLife > ReviveLife)
                Player.statLife = ReviveLife;
            return true;
        }

        // Hits taken

        private static bool IsBullet(int type) => type is ProjectileID.BulletSnowman or ProjectileID.BulletDeadeye or ProjectileID.SniperBullet or ProjectileID.VortexLaser;

        private static bool IsElectric(int type) =>
            type is ProjectileID.MartianTurretBolt or ProjectileID.GigaZapperSpear or ProjectileID.CultistBossLightningOrbArc or ProjectileID.VortexLightning
            || type == ModContent.ProjectileType<DestroyerElectricLaser>();

        private static bool IsElectric(NPC npc) =>
            npc.type is NPCID.BlueJellyfish or NPCID.PinkJellyfish or NPCID.GreenJellyfish or NPCID.FungoFish or NPCID.BloodJelly or NPCID.AngryNimbus or NPCID.GigaZapper or NPCID.MartianTurret
            || npc.type == ModContent.NPCType<Stormlion>() || npc.type == ModContent.NPCType<GhostBell>() || npc.type == ModContent.NPCType<BoxJellyfish>();

        public override void ModifyHurt(ref Player.HurtModifiers modifiers) => adrenalineBeforeHit = Player.Calamity().adrenaline;

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (Transformer && IsElectric(npc))
                modifiers.FinalDamage *= 0.5f;
        }

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            if (Transformer && (IsBullet(proj.type) || IsElectric(proj.type)))
                modifiers.FinalDamage *= 0.5f;
        }

        public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
        {
            if (!Transformer || !IsBullet(proj.type) || !proj.hostile)
                return;
            proj.hostile = false;
            proj.friendly = true;
            proj.owner = Player.whoAmI;
            proj.velocity *= -1f;
            proj.damage *= 8;
            proj.penetrate = 1;
            proj.netUpdate = true;
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            CalamityPlayer calamity = Player.Calamity();
            if (StressPills && !calamity.adrenalineModeActive && calamity.adrenaline < adrenalineBeforeHit)
                calamity.adrenaline = Math.Max(calamity.adrenaline, adrenalineBeforeHit - calamity.adrenalineMax * 0.5f);

            if (!Transformer || Player.whoAmI != Main.myPlayer)
                return;
            SoundEngine.PlaySound(SoundID.Item93, Player.Center);
            int damage = (int)Player.GetBestClassDamage().ApplyTo(8f);
            for (int i = 0; i < 8; i++)
            {
                Projectile spark = Projectile.NewProjectileDirect(Player.GetSource_FromThis(), Player.Center, (MathHelper.TwoPi * i / 8f + Main.rand.NextFloat(0.4f)).ToRotationVector2() * 5f,
                    ModContent.ProjectileType<EGloveSpark>(), damage, 1.25f, Player.whoAmI);
                spark.timeLeft = 120;
                spark.DamageType = DamageClass.Generic;
            }
        }

        // Attacks

        /// <summary>Old Die: "-7.85% to +12.05%", the best of two rolls with a Spy weapon.</summary>
        public static float RollDie(bool spy)
        {
            float roll = Main.rand.NextFloat(0.9215f, 1.1205f);
            return spy ? Math.Max(roll, Main.rand.NextFloat(0.9215f, 1.1205f)) : roll;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!Die)
                return;
            modifiers.DamageVariationScale *= 0f;
            modifiers.SourceDamage *= RollDie(modifiers.DamageType.CountsAsClass<RogueDamageClass>() || Player.HeldItem.CountsAsClass<RogueDamageClass>());
        }

        public override void ModifyFishingAttempt(ref FishingAttempt attempt)
        {
            if (FishingStation && !attempt.crate && Main.rand.NextBool(10))
                attempt.crate = true;
        }

        /// <summary>Venerated Locket: 15 knives of 35 damage in place of 12, copies at 6.5% in place of 7%. Hallowed Rune: stars of 30 damage.</summary>
        private class AccessoryProjectiles : GlobalProjectile
        {
            private const int Knives = 15, CalamityKnives = 12;
            private static bool addingKnives;

            public override void OnSpawn(Projectile projectile, IEntitySource source)
            {
                if (!FandomMode.IsFull || projectile.owner != Main.myPlayer || addingKnives)
                    return;
                Player player = Main.player[projectile.owner];
                if (projectile.type == ModContent.ProjectileType<HallowedStarSummon>() && player.HasBuff<HallowedRunePower>())
                    projectile.damage = (int)player.GetTotalDamage(DamageClass.Summon).ApplyTo(30f);
                if (source is not EntitySource_ItemUse { Item: Item item } || item.type != ModContent.ItemType<VeneratedLocket>())
                    return;
                if (projectile.type != ModContent.ProjectileType<VeneratedKnife>())
                {
                    projectile.damage = (int)Math.Round(projectile.damage * 6.5f / 7f);
                    return;
                }

                projectile.damage = (int)player.GetTotalDamage<RogueDamageClass>().ApplyTo(35f);
                float speed = projectile.velocity.Length();
                float angle = MathHelper.WrapAngle(projectile.velocity.ToRotation() - MathHelper.PiOver2);
                int index = (int)Math.Round((angle < -0.01f ? angle + MathHelper.TwoPi : angle) / MathHelper.TwoPi * CalamityKnives) % CalamityKnives;
                projectile.velocity = new Vector2(0f, speed).RotatedBy(MathHelper.TwoPi * index / Knives);
                if (index != CalamityKnives - 1)
                    return;
                addingKnives = true;
                for (int i = CalamityKnives; i < Knives; i++)
                    Projectile.NewProjectile(source, projectile.Center, new Vector2(0f, speed).RotatedBy(MathHelper.TwoPi * i / Knives), projectile.type, projectile.damage, 0f, player.whoAmI, Main.rand.Next(2));
                addingKnives = false;
            }
        }
    }
}
