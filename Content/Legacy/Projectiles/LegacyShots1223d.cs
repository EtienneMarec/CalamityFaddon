// Star Swallower, Rusty Drone, Young Duke: adapted from Calamity Mod 2.0.1.005 and earlier, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using System.IO;
using CalamityFandom.Common.Legacy;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Items.Weapons.Melee;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles
{
    #region Exoblade
    /// <summary>Shared effects of the Exoblade: debuffs, colors and what each beam does when it hits.</summary>
    public static class ExobladeEffects
    {
        /// <summary>Damage of the effects, as shares of the beam that causes them.</summary>
        public const float SwordShare = 0.3f, FlareShare = 0.3f, OrbitShotShare = 0.25f, BlastShare = 0.6f;
        /// <summary>Page: the blade causes every effect with a 230% damage modifier.</summary>
        public const float TrueMeleeModifier = 2.3f;
        /// <summary>Page: a kill freezes every enemy within 40 tiles for 30 seconds.</summary>
        public const float FreezeRadius = 640f;
        public const int FreezeTime = 1800;

        public const int Green = 0, Red = 1, Blue = 2, Mint = 3, Orange = 4, Kinds = 5;

        public static Color Tint(int kind) => kind switch
        {
            Green => new Color(60, 255, 70),
            Red => new Color(255, 60, 50),
            Blue => new Color(70, 140, 255),
            Mint => new Color(140, 255, 205),
            _ => new Color(255, 160, 40),
        };

        public static void Inflict(NPC target)
        {
            GravitonomyPike.Inflict(target);
            target.AddBuff(ModContent.BuffType<Plague>(), 180);
            target.AddBuff(BuffID.Ichor, 180);
            target.AddBuff(BuffID.CursedInferno, 180);
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180);
        }

        /// <summary>What the beam of this color does to the enemy it hits. The owner only.</summary>
        public static void OnHit(Projectile source, int kind, NPC target, float modifier = 1f)
        {
            if (Main.myPlayer != source.owner)
                return;
            int Share(float share) => Math.Max(1, (int)(source.damage * share * modifier));
            void Fire<T>(Vector2 position, Vector2 velocity, float share, float ai0 = 0f) where T : ModProjectile
                => Projectile.NewProjectile(source.GetSource_FromThis(), position, velocity, ModContent.ProjectileType<T>(), Share(share), 0f, source.owner, ai0, target.whoAmI);
            switch (kind)
            {
                case Green:
                    float start = Main.rand.NextFloat(MathHelper.TwoPi);
                    for (int i = 0; i < 2; i++)
                        Fire<LegacyExoSword>(target.Center, (start + i * MathHelper.Pi).ToRotationVector2() * 14f, SwordShare);
                    break;
                case Mint:
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 position = target.Center + new Vector2(Main.rand.NextFloat(-160f, 160f), -Main.rand.NextFloat(500f, 640f));
                        Fire<LegacyExoLunarFlare>(position, (target.Center - position).SafeNormalize(Vector2.UnitY) * 24f, FlareShare);
                    }
                    break;
                case Orange:
                    Fire<LegacyExoBlast>(target.Center, Vector2.Zero, BlastShare);
                    break;
                default:
                    // Only for the blade: the beams of these two colors orbit instead of hitting
                    Vector2 side = Main.rand.NextVector2CircularEdge(200f, 200f);
                    Fire<LegacyExoOrbitShot>(target.Center + side, -side.SafeNormalize(Vector2.UnitY) * 16f, OrbitShotShare, kind);
                    break;
            }
        }
    }

    /// <summary>Hitbox of the blade during a swing: true melee damage, with every effect of the beams.</summary>
    public class LegacyExobladeSwing : ModProjectile
    {
        /// <summary>Hitbox of the swung item, given by <see cref="FullFandomOldWeapons3.MeleeEffects"/> on the owner's side.</summary>
        public Rectangle Blade;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 60;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            Projectile.Center = owner.MountedCenter;
            if (Projectile.localAI[0]++ > 1f && !owner.ItemAnimationActive)
                Projectile.Kill();
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Blade.Width > 0 && Blade.Intersects(targetHitbox);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ExobladeEffects.Inflict(target);
            for (int kind = 0; kind < ExobladeEffects.Kinds; kind++)
                ExobladeEffects.OnHit(Projectile, kind, target, ExobladeEffects.TrueMeleeModifier);
            if (target.life <= 0 && Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<LegacyExoFreezeBlast>(), 0, 0f, Projectile.owner);
        }
    }

    /// <summary>One of the five beams of a swing. ai[0]: color; ai[1]: index of the enemy it orbits, plus one.</summary>
    public class LegacyExoBeam : ModProjectile
    {
        private const float OrbitRadius = 210f;
        private const int OrbitTime = 120;

        private int Kind => (int)Projectile.ai[0];
        private bool Orbits => Kind is ExobladeEffects.Red or ExobladeEffects.Blue;

        public override string Texture => "CalamityMod/Projectiles/Melee/Exobeam";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
        }

        // The two orbiting beams hurt through what they fire
        public override bool? CanDamage() => Orbits && Projectile.ai[1] > 0f ? false : null;

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, ExobladeEffects.Tint(Kind).ToVector3() * 0.6f);
            if (Orbits)
                Orbit();
            else if (Kind == ExobladeEffects.Green && Projectile.timeLeft < 220)
                CalamityUtils.HomeInOnNPC(Projectile, true, 1200f, 18f, 18f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }

        private void Orbit()
        {
            if (Projectile.ai[1] == 0f)
            {
                if (Projectile.timeLeft < 232 && Projectile.Center.ClosestNPCAt(900f) is NPC found)
                {
                    Projectile.ai[1] = found.whoAmI + 1;
                    Projectile.ai[2] = (Projectile.Center - found.Center).ToRotation();
                    Projectile.timeLeft = OrbitTime * Projectile.MaxUpdates;
                    Projectile.netUpdate = true;
                }
                return;
            }
            NPC target = Main.npc[(int)Projectile.ai[1] - 1];
            if (!target.CanBeChasedBy(Projectile))
            {
                Projectile.Kill();
                return;
            }
            // Red orbits faster than blue
            bool red = Kind == ExobladeEffects.Red;
            Projectile.ai[2] += red ? 0.05f : 0.028f;
            Vector2 spot = target.Center + Projectile.ai[2].ToRotationVector2() * (OrbitRadius + Math.Max(target.width, target.height) * 0.4f);
            Projectile.velocity = (spot - Projectile.Center) * 0.18f;
            if (++Projectile.localAI[0] % (red ? 36f : 48f) != 0f || Projectile.owner != Main.myPlayer)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * (red ? 18f : 14f), ModContent.ProjectileType<LegacyExoOrbitShot>(),
                Math.Max(1, (int)(Projectile.damage * ExobladeEffects.OrbitShotShare)), 0f, Projectile.owner, Kind, target.whoAmI);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ExobladeEffects.Inflict(target);
            if (!Orbits)
                ExobladeEffects.OnHit(Projectile, Kind, target);
        }

        public override Color? GetAlpha(Color lightColor) => ExobladeEffects.Tint(Kind) with { A = 0 };

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            float fade = Math.Min(1f, Projectile.timeLeft / 20f);
            for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                    continue;
                float strength = (1f - i / (float)Projectile.oldPos.Length) * fade;
                Main.EntitySpriteDraw(texture, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, Projectile.GetAlpha(lightColor) * strength * 0.7f, Projectile.oldRot[i],
                    texture.Size() / 2f, 0.6f, SpriteEffects.None);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, new Color(255, 255, 255, 0) * fade * 0.8f, Projectile.rotation, texture.Size() / 2f, 0.55f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Fireball (red) or icicle (blue) fired at the enemy in the middle of the orbit.</summary>
    public class LegacyExoOrbitShot : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 45;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            bool fire = Projectile.ai[0] == ExobladeEffects.Red;
            for (int i = 0; i < 3; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5f, 5f) - Projectile.velocity * i / 3f, fire ? DustID.Torch : DustID.IceTorch, Projectile.velocity * 0.15f, 0,
                    default, fire ? 2f : 1.6f);
                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ExobladeEffects.Inflict(target);
    }

    /// <summary>Homing sword of the green beam: leaves a lingering slash where it hits.</summary>
    public class LegacyExoSword : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/Exobeam";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override bool? CanHitNPC(NPC target) => Projectile.timeLeft < 105 ? null : false;

        public override void AI()
        {
            if (Projectile.timeLeft < 105)
                CalamityUtils.HomeInOnNPC(Projectile, true, 900f, 20f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ExobladeEffects.Inflict(target);
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2Unit(0f, MathHelper.TwoPi), ModContent.ProjectileType<LegacyExoSlash>(),
                    Math.Max(1, Projectile.damage / 3), 0f, Projectile.owner);
        }

        public override Color? GetAlpha(Color lightColor) => ExobladeEffects.Tint(ExobladeEffects.Green) with { A = 0 } * Math.Min(1f, Projectile.timeLeft / 20f);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2f, 0.35f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Lingering slash left by the homing swords.</summary>
    public class LegacyExoSlash : LegacyDeathRip
    {
        protected override Color Tint => ExobladeEffects.Tint(ExobladeEffects.Green);
    }

    /// <summary>Lunar flare of the mint beam: falls on the enemy and bursts.</summary>
    public class LegacyExoLunarFlare : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * i / 4f, DustID.Vortex, Projectile.velocity * 0.05f, 0, default, 1.5f);
                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ExobladeEffects.Inflict(target);

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 14; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Vortex, Main.rand.NextVector2Circular(7f, 7f), 0, default, 1.6f).noGravity = true;
        }
    }

    /// <summary>Colossal explosion of the orange beam: 25 blocks wide.</summary>
    public class LegacyExoBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 400;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 12;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Main.dedServ || Projectile.localAI[0]++ > 0f)
                return;
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, MaxInstances = 3 }, Projectile.Center);
            for (int i = 0; i < 12; i++)
                GeneralParticleHandler.SpawnParticle(new HeavySmokeParticle(Projectile.Center, Main.rand.NextVector2Circular(24f, 24f), Color.Lerp(Color.OrangeRed, Color.Gold, Main.rand.NextFloat()), 26,
                    1.6f, 0.8f, 0.03f, true, 0.02f));
            for (int i = 0; i < 24; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2Circular(16f, 16f), 0, default, 2.4f).noGravity = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CalamityUtils.CircularHitboxCollision(Projectile.Center, 200f, targetHitbox);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ExobladeEffects.Inflict(target);
    }

    /// <summary>Colorful explosion of an enemy killed by the blade: no damage, Exo Freeze within 40 tiles.</summary>
    public class LegacyExoFreezeBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.timeLeft = 30;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            if (Projectile.localAI[0]++ > 0f)
                return;
            if (Projectile.owner == Main.myPlayer)
                Freeze(Projectile.Center);
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
            for (int i = 0; i < 90; i++)
            {
                Color color = CalamityUtils.MulticolorLerp(Main.rand.NextFloat(), CalamityUtils.ExoPalette);
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(8f, 26f), 0, color, 2f);
                dust.noGravity = true;
            }
        }

        /// <summary>Freezes the enemies within the radius of the page. Returns how many.</summary>
        internal static int Freeze(Vector2 center)
        {
            int frozen = 0;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy() || npc.Hitbox.Distance(center) > ExobladeEffects.FreezeRadius)
                    continue;
                npc.AddBuff(ModContent.BuffType<ExoFreeze>(), ExobladeEffects.FreezeTime);
                frozen++;
            }
            return frozen;
        }
    }
    #endregion

    #region Summons
    /// <summary>Rusty Drone: follows the cursor slowly, is stopped by blocks and irradiates what is around it.</summary>
    public class LegacyRustyDrone : ModProjectile
    {
        /// <summary>Page: 5 tiles, 20 when the drone is within 2 tiles of the cursor.</summary>
        public const float Radius = 80f, NearRadius = 320f, NearCursor = 32f;
        private const float Speed = 4f;

        private bool Near => Projectile.ai[0] == 1f;

        public override string Texture => "CalamityMod/Projectiles/Summon/RustyDrone";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 12;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 30;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
        }

        public override bool? CanDamage() => false;

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.dead || !owner.active || !owner.HasBuff<LegacyRustyDroneBuff>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Lighting.AddLight(Projectile.Center, 0.75f, 0.9f, 0.5f);

            if (Projectile.owner == Main.myPlayer)
            {
                if (Projectile.Distance(owner.Center) > 2400f)
                    Projectile.Center = owner.Center;
                Vector2 toCursor = Main.MouseWorld - Projectile.Center;
                Vector2 wanted = toCursor.Length() > Speed ? toCursor.SafeNormalize(Vector2.Zero) * Speed : toCursor;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, wanted, 0.08f);
                Projectile.ai[0] = toCursor.Length() <= NearCursor ? 1f : 0f;
                if (++Projectile.ai[1] % 10f == 0f)
                    Projectile.netUpdate = true;
            }

            if (++Projectile.localAI[0] % 20f == 0f && Projectile.owner == Main.myPlayer)
                Irradiate(Projectile.Center, Near ? NearRadius : Radius);
            Ring(Near ? NearRadius : Radius);

            Projectile.spriteDirection = (Projectile.velocity.X > 0f).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.X * 0.05f;
            if (++Projectile.frameCounter > 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 8;
            }
        }

        /// <summary>Irradiates the enemies in range for one second. Returns how many.</summary>
        internal static int Irradiate(Vector2 center, float radius)
        {
            int touched = 0;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy() || npc.Hitbox.Distance(center) > radius)
                    continue;
                npc.AddBuff(ModContent.BuffType<Irradiated>(), 60);
                touched++;
            }
            return touched;
        }

        private void Ring(float radius)
        {
            for (int i = 0; i < (Near ? 3 : 1); i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(radius, radius), DustID.GreenTorch, Vector2.Zero, 120, default, 0.9f);
                dust.noGravity = true;
            }
        }
    }

    /// <summary>Star Swallower: hops along the ground and spits arcs of acid.</summary>
    public class LegacyStarSwallowerSummon : ModProjectile
    {
        private const float Range = 800f;
        private float hopCooldown, acidTimer, fallThroughY;
        private bool flying;

        private bool Spitting
        {
            get => Projectile.ai[0] != 0f;
            set => Projectile.ai[0] = value.ToInt();
        }

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 12;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 30;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
        }

        public override bool? CanDamage() => false;

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(hopCooldown);
            writer.Write(acidTimer);
            writer.Write(flying);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            hopCooldown = reader.ReadSingle();
            acidTimer = reader.ReadSingle();
            flying = reader.ReadBoolean();
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.dead || !owner.active || !owner.HasBuff<LegacyStarSwallowerBuff>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Spitting = false;

            NPC target = flying ? null : Projectile.Center.MinionHoming(Range, owner);
            fallThroughY = (target ?? (Entity)owner).Top.Y;
            if (target != null)
                Attack(target);
            else
                Follow(owner);

            if (!flying)
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 11f);
            Projectile.tileCollide = !flying;
            KeepApart();
            Animate();
        }

        /// <summary>Pushes frogs on top of each other apart.</summary>
        private void KeepApart()
        {
            foreach (Projectile other in Main.ActiveProjectiles)
                if (other.type == Type && other.owner == Projectile.owner && other.whoAmI != Projectile.whoAmI && other.Hitbox.Intersects(Projectile.Hitbox))
                    Projectile.velocity.X += other.whoAmI < Projectile.whoAmI ? 0.05f : -0.05f;
        }

        private void Attack(NPC target)
        {
            Vector2 offset = target.Center - Projectile.Center;
            bool inReach = Math.Abs(offset.X) < 380f && Math.Abs(offset.Y) < 300f && Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, target.position, target.width, target.height);
            if (!inReach)
            {
                acidTimer = 0f;
                Hop(target.Center);
                return;
            }
            Hop(null);
            // Five droplets in a row, then a pause
            Projectile.spriteDirection = (offset.X > 0f).ToDirectionInt();
            if (++acidTimer > 58f)
                acidTimer = 0f;
            Spitting = acidTimer is >= 16f and <= 44f;
            if (acidTimer is < 20f or > 44f || acidTimer % 6f != 0f)
                return;
            Vector2 mouth = Projectile.Center + Vector2.UnitX * 8f * Projectile.spriteDirection;
            SoundEngine.PlaySound(SoundID.Item13, mouth);
            if (Projectile.owner != Main.myPlayer)
                return;
            Vector2 velocity = CalamityUtils.GetProjectilePhysicsFiringVelocity(mouth, target.Center, LegacyStarSwallowerAcid.Gravity, 14f);
            int acid = Projectile.NewProjectile(Projectile.GetSource_FromThis(), mouth, velocity, ModContent.ProjectileType<LegacyStarSwallowerAcid>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            if (Main.projectile.IndexInRange(acid))
                Main.projectile[acid].originalDamage = Projectile.originalDamage;
        }

        private void Follow(Player owner)
        {
            float distance = Projectile.Distance(owner.Center);
            if (distance > 1900f)
            {
                Projectile.Center = owner.Center;
                Projectile.netUpdate = true;
            }
            if (distance > 1200f)
                flying = true;
            else if (distance < 120f && flying && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                flying = false;

            if (flying)
                Projectile.velocity = (Projectile.velocity * 29f + Projectile.SafeDirectionTo(owner.Center) * 18f) / 30f;
            else
                Hop(distance > 90f ? owner.Center : null);
        }

        /// <summary>Jumps towards the destination when it is on the ground; slides to a stop without one.</summary>
        private void Hop(Vector2? destination)
        {
            bool grounded = Projectile.oldPosition.Y == Projectile.position.Y;
            if (destination is Vector2 to && hopCooldown <= 0f && grounded)
            {
                Vector2 offset = to - Projectile.Center;
                Projectile.velocity = new Vector2(MathHelper.Lerp(4f, 17f, Utils.GetLerpValue(50f, 500f, Math.Abs(offset.X), true)) * Math.Sign(offset.X),
                    -MathHelper.Lerp(6f, 13f, Utils.GetLerpValue(40f, 300f, -offset.Y, true)));
                Projectile.spriteDirection = (offset.X > 0f).ToDirectionInt();
                hopCooldown = 25f;
                Projectile.netUpdate = true;
                return;
            }
            Projectile.velocity.X *= grounded ? 0.8f : 0.96f;
            if (hopCooldown > 0f)
                hopCooldown--;
        }

        private void Animate()
        {
            if (flying)
            {
                if (++Projectile.frameCounter > 6 || Projectile.frame < 7)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame = Projectile.frame is < 7 or >= 11 ? 7 : Projectile.frame + 1;
                }
                return;
            }
            bool grounded = Projectile.oldPosition.Y == Projectile.position.Y;
            Projectile.frame = grounded ? 0 : hopCooldown switch { > 21f => 5, > 12f => 4, > 6f => 3, > 0f => 2, _ => 1 };
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = Projectile.Bottom.Y < fallThroughY - 40f;
            return true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(2, Main.projFrames[Type], Spitting.ToInt(), Projectile.frame);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, lightColor, Projectile.rotation, frame.Size() / 2f, Projectile.scale,
                Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
    }

    /// <summary>Acid droplet of the Star Swallower: Irradiated for 3 seconds.</summary>
    public class LegacyStarSwallowerAcid : ModProjectile
    {
        public const float Gravity = 0.25f;

        public override string Texture => "CalamityMod/Projectiles/Environment/AcidDrop";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            if (Projectile.velocity.Y <= 10f)
                Projectile.velocity.Y += Gravity;
            Projectile.alpha = Math.Max(0, Projectile.alpha - 26);
            Projectile.tileCollide = Projectile.timeLeft <= 260;
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Irradiated>(), 180);

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch, 0f, 0f, 60, default, 1.3f);
                dust.noGravity = true;
                dust.velocity *= 0.6f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, 0, new Color(255, 255, 255, 127) * Projectile.Opacity, 2);
            return false;
        }
    }

    /// <summary>Mini Old Duke of the Mutated Truffle: rams enemies, faster and with gassy clouds below half life.</summary>
    public class LegacyYoungDuke : ModProjectile
    {
        private const float ChargeDistance = 420f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 16;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override bool MinionContactDamage() => true;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (owner.dead || !owner.active || !owner.GetModPlayer<OldCoveringsPlayer>().Truffle)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            bool enraged = Enraged(owner);

            // The second half of the sheet has the yellow eyes
            if (++Projectile.frameCounter > 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
            }
            Projectile.frame = Projectile.frame % 8 + (enraged ? 8 : 0);

            if (Projectile.Center.MinionHoming(1600f, owner) is NPC target)
            {
                if (Projectile.Distance(target.Center) < ChargeDistance)
                {
                    if (++Projectile.ai[0] >= (enraged ? 25f : 35f))
                    {
                        Projectile.velocity = Projectile.SafeDirectionTo(target.Center) * (enraged ? 25f : 20f);
                        Projectile.ai[0] = 0f;
                        Projectile.netUpdate = true;
                    }
                    else
                        Projectile.velocity *= 0.9825f;
                }
                else
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * (enraged ? 38f : 32f), 0.06f);
            }
            else if (Projectile.Distance(owner.Center) > 2400f)
                Projectile.Center = owner.Center;
            else if (!Projectile.WithinRange(owner.Center, 140f))
                Projectile.velocity = (Projectile.velocity * 30f + Projectile.SafeDirectionTo(owner.Center) * 16f) / 31f;
            Projectile.direction = Projectile.spriteDirection = (Projectile.velocity.X > 0f).ToDirectionInt();
        }

        internal static bool Enraged(Player owner) => owner.statLife <= owner.statLifeMax2 / 2;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer || !Enraged(Main.player[Projectile.owner]))
                return;
            for (int i = 0; i < 2; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2Circular(4f, 4f), ModContent.ProjectileType<LegacyGassyCloud>(), Math.Max(1, Projectile.damage / 4), 0f,
                    Projectile.owner);
        }
    }

    /// <summary>Gassy cloud of the enraged mini Old Duke: floats in place for three seconds.</summary>
    public class LegacyGassyCloud : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.SporeCloud}";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Main.projFrames[ProjectileID.SporeCloud];
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 4;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.95f;
            Projectile.rotation += Projectile.velocity.X * 0.02f;
            if (Projectile.timeLeft < 40)
                Projectile.alpha = Math.Min(255, Projectile.alpha + 5);
            if (++Projectile.frameCounter > 7)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
        }
    }
    #endregion

    /// <summary>
    /// Wulfrum Digging Turtle thrown as an enemy-seeking mine. ai[0]: 0 = walks and hops at enemies, 1 = decoy that draws the enemies in its shell.
    /// </summary>
    public class LegacyWulfrumTurtle : ModProjectile
    {
        public const int MaxActive = 4;
        private const float Sight = 480f, BlastRadius = 90f;

        private bool Decoy => Projectile.ai[0] == 1f;

        public override string Texture => "CalamityMod/Items/Tools/WulfrumDiggingTurtle";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3600;
            Projectile.netImportant = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        // The explosion does the damage (OnKill)
        public override bool? CanDamage() => Projectile.localAI[1] == 1f ? null : false;

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // Turns around at walls
            if (!Decoy && Projectile.velocity.X != oldVelocity.X && Projectile.ai[1] == 0f)
                Projectile.direction = -Math.Sign(oldVelocity.X);
            return false;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            bool grounded = Projectile.velocity.Y == 0f;
            if (Projectile.localAI[0]++ == 0f)
                Projectile.direction = Projectile.velocity.X < 0f ? -1 : 1;

            NPC target = null;
            float best = Sight;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                if (npc.Hitbox.Intersects(Projectile.Hitbox))
                {
                    Projectile.Kill();
                    return;
                }
                float distance = Projectile.Distance(npc.Center);
                if (distance < best && Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height))
                {
                    best = distance;
                    target = npc;
                }
            }

            Projectile.ai[1] = 0f;
            if (Decoy)
            {
                Projectile.velocity.X *= grounded ? 0.7f : 0.98f;
                // Vanilla's decoy slot (Stardust Guardian): enemies aim at this projectile when it is closer than its owner
                if (owner.active && !owner.dead && Projectile.Distance(owner.Center) < 1600f)
                {
                    owner.tankPet = Projectile.whoAmI;
                    owner.tankPetReset = false;
                }
            }
            else if (grounded && target != null)
            {
                Projectile.ai[1] = 1f;
                Projectile.direction = Math.Sign(target.Center.X - Projectile.Center.X) is var side and not 0 ? side : 1;
                Projectile.velocity = new Vector2(Projectile.direction * MathHelper.Clamp(Math.Abs(target.Center.X - Projectile.Center.X) / 24f, 2f, 9f),
                    -MathHelper.Clamp(5f + (Projectile.Center.Y - target.Center.Y) / 24f, 5f, 12f));
            }
            else if (grounded)
            {
                Projectile.velocity.X = Projectile.direction * 1.5f;
                // Walks back and forth: turns every two seconds and a half
                if (Projectile.localAI[0] % 150f == 0f)
                    Projectile.direction *= -1;
                Collision.StepUp(ref Projectile.position, ref Projectile.velocity, Projectile.width, Projectile.height, ref Projectile.stepSpeed, ref Projectile.gfxOffY);
            }
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 14f);
            Projectile.spriteDirection = Projectile.direction;
            Projectile.rotation = Decoy ? 0f : grounded || target != null ? MathHelper.PiOver2 * Projectile.direction : Projectile.rotation + 0.2f * Projectile.direction;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 25; i++)
                Dust.NewDustPerfect(Projectile.Center, i % 2 == 0 ? DustID.Smoke : DustID.GreenTorch, Main.rand.NextVector2Circular(8f, 8f), 0, default, 1.8f).noGravity = i % 2 == 1;
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile.localAI[1] = 1f;
            Projectile.Resize((int)BlastRadius * 2, (int)BlastRadius * 2);
            Projectile.Damage();
        }
    }
}
