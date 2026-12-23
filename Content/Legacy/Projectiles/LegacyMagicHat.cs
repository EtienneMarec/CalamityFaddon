// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles
{
    /// <summary>Wiki: Temporal Umbrella.txt — Magic Hat: hovers above the player and releases a random tool every 5 frames while an enemy is near.</summary>
    public class LegacyMagicHat : ModProjectile
    {
        internal const float Range = 1500f;
        internal const int Slots = 8;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = Slots;
            Projectile.timeLeft = 2;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanDamage() => false;

        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, 200);

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead || !player.active || !player.HasBuff<LegacyMagicHatBuff>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;

            bool upsideDown = player.gravDir == -1f;
            Projectile.Center = player.Center + Vector2.UnitY * (player.gfxOffY + (upsideDown ? 60f : -60f));
            Projectile.position = Projectile.position.Floor();
            Projectile.rotation = upsideDown ? MathHelper.Pi : 0f;
            Projectile.scale = 0.95f + (Main.mouseTextColor / 200f - 0.35f) * 0.2f;

            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                for (int i = 0; i < 50; i++)
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position + Vector2.UnitY * 16f, Projectile.width, Projectile.height - 16, DustID.BoneTorch);
                    dust.velocity *= 2f;
                    dust.scale *= 1.15f;
                }
            }

            if (Projectile.owner != Main.myPlayer || MagicTool.FindTarget(Projectile, player) == null || ++Projectile.ai[1] % 5f != 0f)
                return;
            int type = Main.rand.Next(5) switch
            {
                0 => ModContent.ProjectileType<LegacyMagicUmbrella>(),
                1 => ModContent.ProjectileType<LegacyMagicRifle>(),
                2 => ModContent.ProjectileType<LegacyMagicHammer>(),
                3 => ModContent.ProjectileType<LegacyMagicAxe>(),
                _ => ModContent.ProjectileType<LegacyMagicBird>(),
            };
            Vector2 velocity = new(Main.rand.NextFloat(-10f, 10f), Main.rand.NextFloat(-15f, -8f));
            Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, velocity, type, Projectile.damage, Projectile.knockBack, Projectile.owner)
                .originalDamage = Projectile.originalDamage;
        }
    }

    /// <summary>Tool out of the hat: flies up for half a second, then attacks; lasts 180 updates.</summary>
    public abstract class MagicTool : ModProjectile
    {
        /// <summary>Updates before the tool looks for an enemy.</summary>
        protected const int Delay = 30;

        protected int Counter;

        protected abstract Color Tint { get; }

        protected virtual int Trail => 0;

        public override string Texture => "CalamityMod/Projectiles/Summon/Umbrella/" + Name["Legacy".Length..];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
            if (Trail > 0)
            {
                ProjectileID.Sets.TrailCacheLength[Type] = Trail;
                ProjectileID.Sets.TrailingMode[Type] = 2;
            }
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 180;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        /// <summary>True once the tool may attack.</summary>
        protected bool Ready()
        {
            if (++Counter == Delay)
                Projectile.netUpdate = true;
            return Counter >= Delay;
        }

        /// <summary>Flies to its enemy, then rushes through it in a straight line for a while; waits above the player without an enemy.</summary>
        protected void Charge(float reach, float flySpeed, float chargeSpeed, int chargeTime)
        {
            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0]--;
                return;
            }
            Player player = Main.player[Projectile.owner];
            NPC target = FindTarget(Projectile, player);
            Vector2 goal = target?.Center ?? player.Center - Vector2.UnitY * 60f;
            if (target != null && Projectile.Distance(goal) <= reach)
            {
                Projectile.ai[0] = chargeTime;
                Projectile.velocity = Projectile.SafeDirectionTo(goal, Vector2.UnitY) * chargeSpeed;
                Projectile.netUpdate = true;
            }
            else
                Projectile.velocity = (Projectile.velocity * 40f + Projectile.SafeDirectionTo(goal, Vector2.UnitY) * flySpeed) / 41f;
        }

        /// <summary>The enemy marked by the player, or else the closest one, through walls.</summary>
        internal static NPC FindTarget(Projectile projectile, Player player)
        {
            bool InRange(NPC npc) => npc.CanBeChasedBy(projectile) && projectile.Distance(npc.Center) < LegacyMagicHat.Range + (npc.width + npc.height) / 2;

            if (player.HasMinionAttackTargetNPC && InRange(Main.npc[player.MinionAttackTargetNPC]))
                return Main.npc[player.MinionAttackTargetNPC];
            NPC closest = null;
            foreach (NPC npc in Main.ActiveNPCs)
                if (InRange(npc) && (closest == null || projectile.Distance(npc.Center) < projectile.Distance(closest.Center)))
                    closest = npc;
            return closest;
        }

        public override Color? GetAlpha(Color lightColor) => Tint with { A = (byte)Math.Clamp(Projectile.alpha, 0, 255) };

        public override bool PreDraw(ref Color lightColor)
        {
            if (Trail == 0)
                return true;
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.IceRod, Main.rand.NextVector2Square(-7f, 7f), 50, default, 1.2f).noGravity = true;
        }
    }

    /// <summary>Charges at enemies; Brimstone Flames, Frostburn and Holy Flames for 1.5 seconds.</summary>
    public class LegacyMagicAxe : MagicTool
    {
        protected override Color Tint => new(0, 255, 111);

        protected override int Trail => 5;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 52;
            Projectile.extraUpdates = 1;
            Projectile.localNPCHitCooldown = 8;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.rotation += 0.075f;
            Projectile.alpha = Math.Max(0, Projectile.alpha - 50);
            if (Ready())
                Charge(400f, 24f, 16f, 30);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 90);
            target.AddBuff(BuffID.Frostburn, 90);
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 90);
        }
    }

    /// <summary>Charges at enemies, 10 hits; one hit out of four drops 1 or 2 baseball bats.</summary>
    public class LegacyMagicUmbrella : MagicTool
    {
        protected override Color Tint => new(75, 255, 255);

        protected override int Trail => 10;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 14;
            Projectile.penetrate = 10;
            Projectile.localNPCHitCooldown = 10;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.rotation += 0.075f;
            Projectile.alpha = Math.Max(0, Projectile.alpha - 50);
            if (Ready())
                Charge(150f, 9f, 9f, 40);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(4))
                DropBats(target.Center);
        }

        internal int DropBats(Vector2 target)
        {
            int bats = Main.rand.Next(1, 3);
            for (int i = 0; i < bats; i++)
            {
                Vector2 source = target + new Vector2(Main.rand.Next(-400, 401), -Main.rand.Next(500, 801));
                Vector2 velocity = (target + Vector2.UnitX * Main.rand.Next(-100, 101) - source).SafeNormalize(Vector2.UnitY) * 29f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), source, velocity, ModContent.ProjectileType<LegacyMagicBat>(),
                    (int)(Projectile.damage * Main.rand.NextFloat(0.3f, 0.6f)), Projectile.knockBack * Main.rand.NextFloat(0.7f, 1f), Projectile.owner);
            }
            return bats;
        }
    }

    /// <summary>Baseball bat that falls from the sky.</summary>
    public class LegacyMagicBat : MagicTool
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/LegacyMagicBat";

        protected override Color Tint => new(80, 200, 120);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 20;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
    }

    /// <summary>Turns toward its enemy without slowing down, 6 hits.</summary>
    public class LegacyMagicHammer : MagicTool
    {
        protected override Color Tint => new(255, 56, 0);

        protected override int Trail => 5;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 60;
            Projectile.penetrate = 6;
            Projectile.extraUpdates = 1;
            Projectile.localNPCHitCooldown = 6;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            if (Counter > 10 && Main.rand.NextBool(3))
                Projectile.alpha = Math.Max(50, Projectile.alpha - 5);
            Projectile.rotation += 0.075f;
            if (!Ready())
                return;
            if (FindTarget(Projectile, Main.player[Projectile.owner]) is NPC target)
                Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.WrapAngle(Projectile.AngleTo(target.Center) - Projectile.velocity.ToRotation()) * 0.25f);
            Projectile.velocity += Projectile.velocity.SafeNormalize(Vector2.Zero) * 0.0025f;
        }
    }

    /// <summary>Homing bird, one hit.</summary>
    public class LegacyMagicBird : MagicTool
    {
        protected override Color Tint => new(255, 239, 0);

        protected override int Trail => 5;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Type] = 7;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 14;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0f).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi);
            if (++Projectile.frameCounter > 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Projectile.alpha = Math.Max(0, Projectile.alpha - 15);
            if (Ready() && FindTarget(Projectile, Main.player[Projectile.owner]) is NPC target)
                Projectile.velocity = (Projectile.velocity * 15f + Projectile.SafeDirectionTo(target.Center) * 32f) / 16f;
        }
    }

    /// <summary>Keeps 200 px away from its enemy and snipes it.</summary>
    public class LegacyMagicRifle : MagicTool
    {
        protected override Color Tint => new(148, 0, 211);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 30;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            // Rifles spread away from each other
            foreach (Projectile other in Main.ActiveProjectiles)
                if (other.type == Type && other.owner == Projectile.owner && other.whoAmI != Projectile.whoAmI && other.Distance(Projectile.Center) < Projectile.width)
                    Projectile.velocity += other.SafeDirectionTo(Projectile.Center) * 0.05f;
            if (!Ready())
                return;
            Player player = Main.player[Projectile.owner];
            NPC target = FindTarget(Projectile, player);
            Vector2 goal = target?.Center ?? player.Center - Vector2.UnitY * 120f;
            float speed = target == null ? 16f : Projectile.Distance(goal) > 200f ? 18f : -9f;
            Projectile.velocity = (Projectile.velocity * 40f + Projectile.SafeDirectionTo(goal) * speed) / 41f;

            float aim = target == null ? Projectile.velocity.ToRotation() : Projectile.AngleTo(goal);
            Projectile.spriteDirection = Projectile.direction = (Math.Cos(aim) > 0.0).ToDirectionInt();
            aim += Projectile.spriteDirection == 1 ? MathHelper.PiOver4 : MathHelper.PiOver4 * 3f;
            Projectile.rotation = target == null ? aim : Projectile.rotation.AngleTowards(aim, 0.1f);

            // One shot every 45 frames on average, for the owner only
            if (Projectile.ai[1] > 0f && (Projectile.ai[1] += Main.rand.Next(1, 4)) > 90f)
                Projectile.ai[1] = 0f;
            if (target == null || Projectile.ai[1] != 0f || Projectile.owner != Main.myPlayer)
                return;
            Projectile.ai[1] = 1f;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item40, Projectile.position);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(goal) * 6f,
                ModContent.ProjectileType<LegacyMagicBullet>(), Projectile.damage, 0f, Projectile.owner);
        }
    }

    /// <summary>Betsy's Curse, Ichor, Armor Crunch, War Cleave and Whispering Death for 3 seconds.</summary>
    public class LegacyMagicBullet : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Ranged/BloodClotFriendly";

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.light = 0.5f;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 7;
            Projectile.scale = 1.18f;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.BulletHighVelocity;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            foreach (int debuff in new[] { BuffID.BetsysCurse, BuffID.Ichor, ModContent.BuffType<ArmorCrunch>(), ModContent.BuffType<WarCleave>(), ModContent.BuffType<WhisperingDeath>() })
                target.AddBuff(debuff, 180);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(189, 51, 164, Projectile.alpha);

        public override bool PreDraw(ref Color lightColor) => Projectile.timeLeft < 600;
    }
}
