// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using System.IO;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Ranged
{
    // Photoviscerator from 2.0.1.005 (batch of 06/12, 183; Full Fandom, Common/Legacy/FullFandomRefontes.cs).

    /// <summary>Exo debuffs from 2.0.1.005: Exo Freeze 0.5 s, Holy Flames 2 s, Frostburn 2.5 s, On Fire! 3 s (x multiplier).</summary>
    public static class LegacyExo
    {
        public static void Debuffs(NPC target, float multiplier = 1f)
        {
            target.AddBuff(ModContent.BuffType<global::CalamityFandom.Content.Buffs.ExoFreeze>(), (int)(30 * multiplier));
            target.AddBuff(ModContent.BuffType<HolyFlames>(), (int)(120 * multiplier));
            target.AddBuff(BuffID.Frostburn, (int)(150 * multiplier));
            target.AddBuff(BuffID.OnFire, (int)(180 * multiplier));
        }

        // [technique] Exo Freeze only exists (Content/Buffs/ExoFreeze.cs) for NPCs
        public static void Debuffs(Player target, float multiplier = 1f)
        {
            target.AddBuff(ModContent.BuffType<HolyFlames>(), (int)(120 * multiplier));
            target.AddBuff(BuffID.Frostburn, (int)(150 * multiplier));
            target.AddBuff(BuffID.OnFire, (int)(180 * multiplier));
        }

        public static readonly Color[] LightColors = [Color.PaleGreen, Color.Violet, Color.SlateGray];

        /// <summary>Glowing trail (SmallGreyscaleCircle) of the lights and rockets.</summary>
        public static void DrawTrail(Projectile projectile, Func<float, Color> colorAt, float baseScale)
        {
            Texture2D light = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/SmallGreyscaleCircle").Value;
            for (int i = 0; i < projectile.oldPos.Length; i++)
            {
                float interpolation = (float)Math.Cos(projectile.timeLeft / 16f + Main.GlobalTimeWrappedHourly / 20f + i / (float)projectile.oldPos.Length * MathHelper.Pi) * 0.5f + 0.5f;
                Color color = colorAt(interpolation);
                color.A = 0;
                Vector2 drawPosition = projectile.oldPos[i] + light.Size() * 0.5f - Main.screenPosition + new Vector2(0f, projectile.gfxOffY);
                float intensity = 0.9f + 0.15f * (float)Math.Cos(Main.GlobalTimeWrappedHourly % 60f * MathHelper.TwoPi);
                intensity *= MathHelper.Lerp(0.15f, 1f, 1f - i / (float)projectile.oldPos.Length);
                Color outer = color * intensity;
                Color inner = color * 0.5f * intensity;
                Main.EntitySpriteDraw(light, drawPosition, null, outer, 0f, light.Size() * 0.5f, baseScale * intensity * 0.6f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(light, drawPosition, null, inner, 0f, light.Size() * 0.5f, baseScale * intensity * 0.7f * 0.6f, SpriteEffects.None, 0);
            }
        }
    }

    /// <summary>Exo flames (left click): invisible (dust), pierce everything, cooldown of 5 shared by all shots.</summary>
    public class LegacyExoFire : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.MaxUpdates = 3;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 5;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] <= 3f)
                return;
            float dustScale = Projectile.ai[0] switch
            {
                8f => 0.25f,
                9f => 0.5f,
                10f => 0.75f,
                _ => 1f
            };
            int dustID = Main.rand.NextBool() ? 107 : 234;
            if (Main.rand.NextBool(4))
                dustID = 269;
            if (Main.rand.NextBool())
            {
                for (int i = 0; i < 2; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustID, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default, 0.6f);
                    if (Main.rand.NextBool(3))
                    {
                        d.scale *= 1.5f;
                        d.velocity *= 1.2f;
                    }
                    else
                        d.scale *= 0.75f;
                    d.noGravity = true;
                    d.velocity *= 0.8f;
                    d.scale *= dustScale;
                    d.velocity += Projectile.velocity;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => LegacyExo.Debuffs(target);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => LegacyExo.Debuffs(target);
    }

    /// <summary>
    /// Exo light bomb: waves to the cursor (1.5 s), circles there (1.5 s), explodes on contact (blocks, enemies)
    /// or after 3 s into three homing sparks (not in multiplayer, like the old code and the page).
    /// </summary>
    public class LegacyExoLight : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public const float MaxRadius = 90f;
        public Vector2 InitialCenter;
        public Vector2 Destination;

        public float Time
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }

        public float YDirection
        {
            get => Projectile.localAI[1];
            set => Projectile.localAI[1] = value;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.TrailCacheLength[Type] = 15;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.alpha = 127;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(YDirection);
            writer.WriteVector2(Destination);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            YDirection = reader.ReadSingle();
            Destination = reader.ReadVector2();
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Color.DarkSlateGray.ToVector3());
            Projectile.alpha = (int)MathHelper.Lerp(255, 127, Utils.GetLerpValue(0f, 25f, Time, true));
            Projectile.scale = MathHelper.Lerp(0.001f, 1f, Utils.GetLerpValue(0f, 25f, Time, true));
            if (Projectile.localAI[0] == 0f)
            {
                InitialCenter = Projectile.Center;
                if (Main.myPlayer == Projectile.owner)
                {
                    Destination = Main.MouseWorld;
                    Projectile.netUpdate = true;
                }
                Projectile.localAI[0] = 1f;
            }
            if (Destination == Vector2.Zero)
                return;

            if (Time <= 90f)
            {
                Projectile.position = Vector2.Lerp(InitialCenter, Destination, Time / 90f);
                Projectile.position.Y += (float)Math.Sin(Time / 90f * MathHelper.TwoPi) * 75f;
            }
            else if (Time < 180f)
            {
                float radius = MaxRadius * Utils.GetLerpValue(90f, 115f, Time, true) * Utils.GetLerpValue(180f, 165f, Time, true);
                radius *= 1f + (float)Math.Cos(Main.GlobalTimeWrappedHourly / 24f) * 0.25f;
                if (radius < 5f)
                    radius = 5f;
                Projectile.Center = Destination + ((Time - 90) / 90f * MathHelper.ToRadians(720f) + (YDirection == -1).ToInt() * MathHelper.Pi).ToRotationVector2() * radius;
            }
            else if (Time == 180f)
                Projectile.Kill();

            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            Time++;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float opacity = Projectile.Opacity;
            float scale = Projectile.scale;
            LegacyExo.DrawTrail(Projectile, t => CalamityUtils.MulticolorLerp(MathHelper.Clamp(t, 0f, 0.99f), LegacyExo.LightColors) * opacity * scale, 1.25f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 vel = Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi) * 16f;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, ModContent.ProjectileType<LegacyExoSpark>(), Projectile.damage, Projectile.knockBack * 0.3f, Projectile.owner);
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => LegacyExo.Debuffs(target, 1.5f);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => LegacyExo.Debuffs(target, 1.5f);
    }

    /// <summary>Exo spark (purple, green or yellow): chases the nearest enemy (750 px), one hit.</summary>
    public class LegacyExoSpark : ModProjectile
    {
        public static readonly int[] FrameToDustIDTable = [107, 234, 269];

        public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.frame = Main.rand.Next(3);
                Projectile.localAI[0] = 1f;
                Projectile.netUpdate = true;
            }
            NPC target = Projectile.Center.ClosestNPCAt(750f);
            if (target != null)
                Projectile.velocity = (Projectile.velocity * 9f + Projectile.SafeDirectionTo(target.Center) * 16f) / 10f;
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (!Main.dedServ)
            {
                for (int i = 0; i < 12; i++)
                {
                    float angle = i / 12f * MathHelper.TwoPi;
                    Vector2 spawnPosition = Projectile.Center + angle.ToRotationVector2().RotatedBy(Projectile.rotation) * new Vector2(10f, 6f);
                    Dust dust = Dust.NewDustPerfect(spawnPosition, FrameToDustIDTable[Projectile.frame]);
                    dust.velocity = Vector2.Zero;
                    dust.scale = 0.5f;
                    dust.noGravity = true;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => LegacyExo.Debuffs(target);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => LegacyExo.Debuffs(target);
    }

    /// <summary>
    /// Exo rocket cluster (right click): invisible, surrounded by four rockets (60% damage), veers toward the nearest
    /// enemy (350 px) through blocks, sticks to it; 3 s.
    /// </summary>
    public class LegacyExoFlareCluster : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults() => ProjectileID.Sets.NeedsUUID[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            // localAI[0] is used by the sticky AI: localAI[1] to create the rockets
            if (Projectile.localAI[1] == 0f)
            {
                // [technique] Rockets created by the owner only (the old code created them on every client)
                if (Projectile.owner == Main.myPlayer)
                {
                    int flareDamage = (int)(0.6f * Projectile.damage);
                    for (int i = 0; i < 4; i++)
                    {
                        Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyExoFlare>(), flareDamage, Projectile.knockBack, Projectile.owner);
                        p.localAI[1] = Projectile.GetByUUID(Projectile.owner, Projectile.whoAmI);
                    }
                }
                Projectile.localAI[1] = 1f;
            }

            if (Projectile.ai[0] == 0f)
            {
                NPC target = Projectile.Center.ClosestNPCAt(350f, true, true);
                if (target != null && Projectile.Distance(target.Center) > 45f)
                {
                    float angleOffset = MathHelper.WrapAngle(Projectile.AngleTo(target.Center) - Projectile.velocity.ToRotation());
                    Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.Clamp(angleOffset, -0.1f, 0.1f));
                }
            }
            Projectile.StickyProjAI(5);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => Projectile.ModifyHitNPCSticky(4);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.width == 50)
                Projectile.ExpandHitboxBy((int)MathHelper.Min(target.Hitbox.Width, 60), (int)MathHelper.Min(target.Hitbox.Height, 60));
            LegacyExo.Debuffs(target, 2f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => LegacyExo.Debuffs(target, 2f);
    }

    /// <summary>Exo rocket: circles its cluster (green and pink trail), cooldown of 16 per enemy.</summary>
    public class LegacyExoFlare : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public float OffsetSpeed
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }

        public float OffsetRotation
        {
            get => Projectile.ai[1];
            set => Projectile.ai[1] = value;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 16;
            Projectile.timeLeft = 160;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                OffsetRotation = Main.rand.NextFloat(MathHelper.TwoPi);
                OffsetSpeed = Main.rand.NextFloat(MathHelper.ToRadians(2.5f), MathHelper.ToRadians(4f)) * Main.rand.NextBool().ToDirectionInt();
                Projectile.localAI[0] = 1f;
            }
            if (!Main.projectile.IndexInRange((int)Projectile.localAI[1]))
            {
                Projectile.Kill();
                return;
            }
            Projectile owner = Main.projectile[(int)Projectile.localAI[1]];
            if (!owner.active || owner.type != ModContent.ProjectileType<LegacyExoFlareCluster>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = owner.Center + OffsetRotation.ToRotationVector2() * (float)Math.Cos(OffsetRotation * 0.3f) * owner.Size * 0.5f;
            Projectile.rotation = (Projectile.position - Projectile.oldPos[1]).ToRotation();
            OffsetRotation += OffsetSpeed;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            LegacyExo.DrawTrail(Projectile, t => Color.Lerp(Color.LightGreen, Color.LightPink, t) * 0.4f, 1.65f);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => LegacyExo.Debuffs(target, 2f);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => LegacyExo.Debuffs(target, 2f);
    }
}
