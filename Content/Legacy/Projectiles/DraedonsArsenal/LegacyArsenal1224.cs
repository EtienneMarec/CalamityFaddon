// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityMod;
using CalamityFandom.Content.Legacy.Projectiles.Summon;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.DraedonsArsenal
{
    /// <summary>Claret Cannon, as in the 2022 version of the ClaretCannon class.</summary>
    public class LegacyClaretCannonProj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.alpha = 255;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.extraUpdates = 1;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.Bullet;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.5f / 255f, (255 - Projectile.alpha) * 0f / 255f, (255 - Projectile.alpha) * 0f / 255f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 2; k++)
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, (int)CalamityDusts.Brimstone, Projectile.oldVelocity.X * 0.15f, Projectile.oldVelocity.Y * 0.15f);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180);

            if (!target.canGhostHeal || Main.player[Projectile.owner].moonLeech)
                return;

            Player player = Main.player[Projectile.owner];
            if (Main.rand.NextBool(2))
            {
                player.statLife += 1;
                player.HealEffect(1);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Projectile.type], lightColor, 1);
            return false;
        }
    }

    /// <summary>Beam, as in the 2022 version of the EyeofMagnus class.</summary>
    public class LegacyMagnusBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Typeless/MagnusBeam";
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 2;
            Projectile.alpha = 0;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            float limit = 5f;
            float scaleFactor = 6f;
            if (Projectile.ai[1] == 0f)
            {
                Projectile.ai[1] = 1f;
                Projectile.localAI[0] = (float)-(float)Main.rand.Next(48);
            }
            else if (Projectile.ai[1] == 1f && Projectile.owner == Main.myPlayer)
            {
                int targetIdx = -1;
                float npcRange = 150f;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (Main.npc[i].active && Main.npc[i].CanBeChasedBy(Projectile, false))
                    {
                        Vector2 npcPos = Main.npc[i].Center;
                        float npcDist = Vector2.Distance(npcPos, Projectile.Center);
                        if (npcDist < npcRange && targetIdx == -1 && Collision.CanHitLine(Projectile.Center, 1, 1, npcPos, 1, 1))
                        {
                            npcRange = npcDist;
                            targetIdx = i;
                        }
                    }
                }
                if (npcRange < 8f)
                {
                    Projectile.Kill();
                    return;
                }
                if (targetIdx != -1)
                {
                    Projectile.ai[1] = limit + 1f;
                    Projectile.ai[0] = (float)targetIdx;
                    Projectile.netUpdate = true;
                }
            }
            else if (Projectile.ai[1] > limit)
            {
                Projectile.ai[1] += 1f;
                int idx = (int)Projectile.ai[0];
                if (!Main.npc[idx].active || !Main.npc[idx].CanBeChasedBy(Projectile, false))
                {
                    Projectile.ai[1] = 1f;
                    Projectile.ai[0] = 0f;
                    Projectile.netUpdate = true;
                }
                else
                {
                    Projectile.velocity.ToRotation();
                    Vector2 toNPC = Main.npc[idx].Center - Projectile.Center;
                    if (toNPC.Length() < 20f)
                    {
                        Projectile.Kill();
                        return;
                    }
                    if (toNPC != Vector2.Zero)
                    {
                        toNPC.Normalize();
                        toNPC *= scaleFactor;
                    }
                    float homingSpeed = 30f;
                    Projectile.velocity = (Projectile.velocity * (homingSpeed - 1f) + toNPC) / homingSpeed;
                }
            }
            if (Projectile.ai[1] >= 1f && Projectile.ai[1] < limit)
            {
                Projectile.ai[1] += 1f;
                if (Projectile.ai[1] == limit)
                {
                    Projectile.ai[1] = 1f;
                }
            }

            int dustTypeRand = Utils.SelectRandom(Main.rand, new int[]
            {
                56,
                92,
                229,
                206,
                181
            });
            int dustType = 261;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] == 48f)
            {
                Projectile.localAI[0] = 0f;
            }
            else if (Projectile.alpha == 0)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 offset = Vector2.UnitX * -30f;
                    offset = -Vector2.UnitY.RotatedBy((double)(Projectile.localAI[0] * 0.1308997f + i * MathHelper.Pi), default) * new Vector2(10f, 20f) - Projectile.rotation.ToRotationVector2() * 10f;
                    int idx = Dust.NewDust(Projectile.Center, 0, 0, dustType, 0f, 0f, 160, default, 1f);
                    Main.dust[idx].scale = 1f;
                    Main.dust[idx].noGravity = true;
                    Main.dust[idx].position = Projectile.Center + offset + Projectile.velocity * 2f;
                    Main.dust[idx].velocity = Vector2.Normalize(Projectile.Center + Projectile.velocity * 2f * 8f - Main.dust[idx].position) * 2f + Projectile.velocity * 2f;
                }
            }
            if (Main.rand.NextBool(12))
            {
                Vector2 offset = -Vector2.UnitX.RotatedByRandom(0.2).RotatedBy((double)Projectile.velocity.ToRotation(), default);
                int idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 234, 0f, 0f, 100, default, 1f);
                Main.dust[idx].velocity *= 0.1f;
                Main.dust[idx].position = Projectile.Center + offset * (float)Projectile.width / 2f + Projectile.velocity * 2f;
                Main.dust[idx].fadeIn = 0.9f;
            }
            if (Main.rand.NextBool(64))
            {
                Vector2 offset = -Vector2.UnitX.RotatedByRandom(0.4).RotatedBy((double)Projectile.velocity.ToRotation(), default);
                int idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 234, 0f, 0f, 155, default, 0.8f);
                Main.dust[idx].velocity *= 0.3f;
                Main.dust[idx].position = Projectile.Center + offset * (float)Projectile.width / 2f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[idx].fadeIn = 1.4f;
                }
            }
            if (Main.rand.NextBool(4))
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 offset = -Vector2.UnitX.RotatedByRandom(0.8).RotatedBy((double)Projectile.velocity.ToRotation(), default);
                    int idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dustTypeRand, 0f, 0f, 0, default, 1.2f);
                    Main.dust[idx].velocity *= 0.3f;
                    Main.dust[idx].noGravity = true;
                    Main.dust[idx].position = Projectile.Center + offset * (float)Projectile.width / 2f;
                    if (Main.rand.NextBool(2))
                    {
                        Main.dust[idx].fadeIn = 1.4f;
                    }
                }
            }
            if (Main.rand.NextBool(3))
            {
                Vector2 offset = -Vector2.UnitX.RotatedByRandom(0.2).RotatedBy((double)Projectile.velocity.ToRotation(), default);
                int idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dustType, 0f, 0f, 100, default, 1f);
                Main.dust[idx].velocity *= 0.3f;
                Main.dust[idx].position = Projectile.Center + offset * (float)Projectile.width / 2f;
                Main.dust[idx].fadeIn = 1.2f;
                Main.dust[idx].scale = 1.5f;
                Main.dust[idx].noGravity = true;
            }
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.25f / 255f, (255 - Projectile.alpha) * 0f / 255f, (255 - Projectile.alpha) * 0.25f / 255f);
            for (int i = 0; i < 2; i++)
            {
                int sizeFactor = 14;
                int idx = Dust.NewDust(Projectile.position, Projectile.width - sizeFactor * 2, Projectile.height - sizeFactor * 2, 263, 0f, 0f, 100, default, 1.35f);
                Main.dust[idx].noGravity = true;
                Main.dust[idx].velocity *= 0.1f;
                Main.dust[idx].velocity += Projectile.velocity * 0.5f;
            }
            if (Main.rand.NextBool(8))
            {
                int sizeFactor = 16;
                int idx = Dust.NewDust(Projectile.position, Projectile.width - sizeFactor * 2, Projectile.height - sizeFactor * 2, 263, 0f, 0f, 100, default, 1f);
                Main.dust[idx].velocity *= 0.25f;
                Main.dust[idx].noGravity = true;
                Main.dust[idx].velocity += Projectile.velocity * 0.5f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<MarkedforDeath>(), 480);

            if (!target.canGhostHeal || Main.player[Projectile.owner].moonLeech)
                return;

            Player player = Main.player[Projectile.owner];
            player.statLife += 1;
            player.statMana += 25;
            player.HealEffect(1);
            player.ManaEffect(25);
        }

        public override void OnKill(int timeLeft)
        {
            int dustType1 = 263;
            int dustType2 = 263;
            int height = 50;
            float scale1 = 1.7f;
            float scale2 = 0.8f;
            float scale3 = 2f;
            Vector2 value3 = (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2();
            Vector2 velocity = value3 * Projectile.velocity.Length() * (float)Projectile.MaxUpdates;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
			Projectile.ExpandHitboxBy(height);
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            for (int i = 0; i < 40; i++)
            {
                int dustType = Utils.SelectRandom(Main.rand, new int[]
                {
                    56,
                    92,
                    229,
                    206,
                    181
                });
                int idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dustType, 0f, 0f, 200, default, scale1);
                Dust dust = Main.dust[idx];
                dust.position = Projectile.Center + Vector2.UnitY.RotatedByRandom(Math.PI) * (float)Main.rand.NextDouble() * (float)Projectile.width / 2f;
                dust.noGravity = true;
                dust.velocity *= 3f;
                dust.velocity += velocity * Main.rand.NextFloat();
                idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dustType1, 0f, 0f, 100, default, scale2);
                dust.position = Projectile.Center + Vector2.UnitY.RotatedByRandom(Math.PI) * (float)Main.rand.NextDouble() * (float)Projectile.width / 2f;
                dust.velocity *= 2f;
                dust.noGravity = true;
                dust.fadeIn = 1f;
                dust.color = Color.Crimson * 0.5f;
                dust.velocity += velocity * Main.rand.NextFloat();
            }
            for (int i = 0; i < 20; i++)
            {
                int idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, dustType2, 0f, 0f, 0, default, scale3);
                Dust dust = Main.dust[idx];
                dust.position = Projectile.Center + Vector2.UnitX.RotatedByRandom(Math.PI).RotatedBy((double)Projectile.velocity.ToRotation(), default) * (float)Projectile.width / 3f;
                dust.noGravity = true;
                dust.velocity *= 0.5f;
                dust.velocity += velocity * (0.6f + 0.6f * Main.rand.NextFloat());
            }
        }
    }

    /// <summary>Beam, as in the 2022 version of the LunicEye class.</summary>
    public class LegacyLunicBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 2;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            float num29 = 5f;
            float num30 = 150f;
            float scaleFactor = 6f;
            Vector2 value7 = new Vector2(10f, 20f);
            float num31 = 1f;
            int num32 = 3 * Projectile.MaxUpdates;
            int num33 = Utils.SelectRandom(Main.rand, new int[]
            {
                246,
                244,
                229,
                262,
                247
            });
            int num34 = 259;
            if (Projectile.ai[1] == 0f)
            {
                Projectile.ai[1] = 1f;
                Projectile.localAI[0] = (float)-(float)Main.rand.Next(48);
            }
            else if (Projectile.ai[1] == 1f && Projectile.owner == Main.myPlayer)
            {
                int num35 = -1;
                float num36 = num30;
                for (int num37 = 0; num37 < 200; num37++)
                {
                    if (Main.npc[num37].active && Main.npc[num37].CanBeChasedBy(Projectile, false))
                    {
                        Vector2 center3 = Main.npc[num37].Center;
                        float num38 = Vector2.Distance(center3, Projectile.Center);
                        if (num38 < num36 && num35 == -1 && Collision.CanHitLine(Projectile.Center, 1, 1, center3, 1, 1))
                        {
                            num36 = num38;
                            num35 = num37;
                        }
                    }
                }
                if (num36 < 8f)
                {
                    Projectile.Kill();
                    return;
                }
                if (num35 != -1)
                {
                    Projectile.ai[1] = num29 + 1f;
                    Projectile.ai[0] = (float)num35;
                    Projectile.netUpdate = true;
                }
            }
            else if (Projectile.ai[1] > num29)
            {
                Projectile.ai[1] += 1f;
                int num39 = (int)Projectile.ai[0];
                if (!Main.npc[num39].active || !Main.npc[num39].CanBeChasedBy(Projectile, false))
                {
                    Projectile.ai[1] = 1f;
                    Projectile.ai[0] = 0f;
                    Projectile.netUpdate = true;
                }
                else
                {
                    Projectile.velocity.ToRotation();
                    Vector2 vector6 = Main.npc[num39].Center - Projectile.Center;
                    if (vector6.Length() < 20f)
                    {
                        Projectile.Kill();
                        return;
                    }
                    if (vector6 != Vector2.Zero)
                    {
                        vector6.Normalize();
                        vector6 *= scaleFactor;
                    }
                    float num40 = 30f;
                    Projectile.velocity = (Projectile.velocity * (num40 - 1f) + vector6) / num40;
                }
            }
            if (Projectile.ai[1] >= 1f && Projectile.ai[1] < num29)
            {
                Projectile.ai[1] += 1f;
                if (Projectile.ai[1] == num29)
                {
                    Projectile.ai[1] = 1f;
                }
            }
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] == 48f)
            {
                Projectile.localAI[0] = 0f;
            }
            else if (Projectile.alpha == 0)
            {
                for (int num41 = 0; num41 < 2; num41++)
                {
                    Vector2 value8 = Vector2.UnitX * -30f;
                    value8 = -Vector2.UnitY.RotatedBy((double)(Projectile.localAI[0] * 0.1308997f + (float)num41 * 3.14159274f), default) * value7 - Projectile.rotation.ToRotationVector2() * 10f;
                    int num42 = Dust.NewDust(Projectile.Center, 0, 0, num34, 0f, 0f, 160, default, 1f);
                    Main.dust[num42].scale = num31;
                    Main.dust[num42].noGravity = true;
                    Main.dust[num42].position = Projectile.Center + value8 + Projectile.velocity * 2f;
                    Main.dust[num42].velocity = Vector2.Normalize(Projectile.Center + Projectile.velocity * 2f * 8f - Main.dust[num42].position) * 2f + Projectile.velocity * 2f;
                }
            }
            if (Main.rand.NextBool(12))
            {
                for (int num43 = 0; num43 < 1; num43++)
                {
                    Vector2 value9 = -Vector2.UnitX.RotatedByRandom(0.19634954631328583).RotatedBy((double)Projectile.velocity.ToRotation(), default);
                    int num44 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 31, 0f, 0f, 100, default, 1f);
                    Main.dust[num44].velocity *= 0.1f;
                    Main.dust[num44].position = Projectile.Center + value9 * (float)Projectile.width / 2f + Projectile.velocity * 2f;
                    Main.dust[num44].fadeIn = 0.9f;
                }
            }
            if (Main.rand.NextBool(64))
            {
                for (int num45 = 0; num45 < 1; num45++)
                {
                    Vector2 value10 = -Vector2.UnitX.RotatedByRandom(0.39269909262657166).RotatedBy((double)Projectile.velocity.ToRotation(), default);
                    int num46 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 31, 0f, 0f, 155, default, 0.8f);
                    Main.dust[num46].velocity *= 0.3f;
                    Main.dust[num46].position = Projectile.Center + value10 * (float)Projectile.width / 2f;
                    if (Main.rand.NextBool(2))
                    {
                        Main.dust[num46].fadeIn = 1.4f;
                    }
                }
            }
            if (Main.rand.NextBool(4))
            {
                for (int num47 = 0; num47 < 2; num47++)
                {
                    Vector2 value11 = -Vector2.UnitX.RotatedByRandom(0.78539818525314331).RotatedBy((double)Projectile.velocity.ToRotation(), default);
                    int num48 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num33, 0f, 0f, 0, default, 1.2f);
                    Main.dust[num48].velocity *= 0.3f;
                    Main.dust[num48].noGravity = true;
                    Main.dust[num48].position = Projectile.Center + value11 * (float)Projectile.width / 2f;
                    if (Main.rand.NextBool(2))
                    {
                        Main.dust[num48].fadeIn = 1.4f;
                    }
                }
            }
            if (Main.rand.NextBool(3))
            {
                Vector2 value13 = -Vector2.UnitX.RotatedByRandom(0.19634954631328583).RotatedBy((double)Projectile.velocity.ToRotation(), default);
                int num50 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, num34, 0f, 0f, 100, default, 1f);
                Main.dust[num50].velocity *= 0.3f;
                Main.dust[num50].position = Projectile.Center + value13 * (float)Projectile.width / 2f;
                Main.dust[num50].fadeIn = 1.2f;
                Main.dust[num50].scale = 1.5f;
                Main.dust[num50].noGravity = true;
            }
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.25f / 255f, (255 - Projectile.alpha) * 0f / 255f, (255 - Projectile.alpha) * 0.25f / 255f);
            for (int num151 = 0; num151 < 3; num151++)
            {
                int num154 = 14;
                int num155 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width - num154 * 2, Projectile.height - num154 * 2, 259, 0f, 0f, 100, default, 1.35f);
                Main.dust[num155].noGravity = true;
                Main.dust[num155].velocity *= 0.1f;
                Main.dust[num155].velocity += Projectile.velocity * 0.5f;
            }
            if (Main.rand.NextBool(8))
            {
                int num156 = 16;
                int num157 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width - num156 * 2, Projectile.height - num156 * 2, 259, 0f, 0f, 100, default, 1f);
                Main.dust[num157].velocity *= 0.25f;
                Main.dust[num157].noGravity = true;
                Main.dust[num157].velocity += Projectile.velocity * 0.5f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<MarkedforDeath>(), 480);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<MarkedforDeath>(), 480);
        }

        public override void OnKill(int timeLeft)
        {
            int num47 = Utils.SelectRandom(Main.rand, new int[]
            {
                246,
                244,
                229,
                262,
                247
            });
            int num48 = 259;
            int num49 = 259;
            int height = 50;
            float num50 = 1.7f;
            float num51 = 0.8f;
            float num52 = 2f;
            Vector2 value3 = (Projectile.rotation - 1.57079637f).ToRotationVector2();
            Vector2 value4 = value3 * Projectile.velocity.Length() * (float)Projectile.MaxUpdates;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = height;
            Projectile.Center = Projectile.position;
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            int num3;
            for (int num53 = 0; num53 < 40; num53 = num3 + 1)
            {
                num47 = Utils.SelectRandom(Main.rand, new int[]
                {
                    246,
                    244,
                    229,
                    262,
                    247
                });
                int num54 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, num47, 0f, 0f, 200, default, num50);
                Dust dust = Main.dust[num54];
                dust.position = Projectile.Center + Vector2.UnitY.RotatedByRandom(3.1415927410125732) * (float)Main.rand.NextDouble() * (float)Projectile.width / 2f;
                dust.noGravity = true;
                dust.velocity *= 3f;
                dust.velocity += value4 * Main.rand.NextFloat();
                num54 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, num48, 0f, 0f, 100, default, num51);
                dust.position = Projectile.Center + Vector2.UnitY.RotatedByRandom(3.1415927410125732) * (float)Main.rand.NextDouble() * (float)Projectile.width / 2f;
                dust.velocity *= 2f;
                dust.noGravity = true;
                dust.fadeIn = 1f;
                dust.color = Color.Crimson * 0.5f;
                dust.velocity += value4 * Main.rand.NextFloat();
                num3 = num53;
            }
            for (int num55 = 0; num55 < 20; num55 = num3 + 1)
            {
                int num56 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, num49, 0f, 0f, 0, default, num52);
                Dust dust = Main.dust[num56];
                dust.position = Projectile.Center + Vector2.UnitX.RotatedByRandom(3.1415927410125732).RotatedBy((double)Projectile.velocity.ToRotation(), default) * (float)Projectile.width / 3f;
                dust.noGravity = true;
                dust.velocity *= 0.5f;
                dust.velocity += value4 * (0.6f + 0.6f * Main.rand.NextFloat());
                num3 = num55;
            }
        }
    }

    /// <summary>Pulse Bolt, as in the 2022 version of the PulsePistol class.</summary>
    public class LegacyPulseRifleShot : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private int dust1 = 27; //purple
        private int dust2 = 173; //shortlived purple
        private int dust3 = 234; //cyan and pink
        private bool hasHit = false;

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 100;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            bool notSplitProjectile = Projectile.ai[1] == 0f;

            Lighting.AddLight(Projectile.Center, 0.3f, 0f, 0.5f);

            float createDustVar = 10f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] > createDustVar)
            {
                for (int num447 = 0; num447 < 2; num447++)
                {
                    Vector2 vector33 = Projectile.position;
                    vector33 -= Projectile.velocity * (num447 * 0.25f);
                    int num448 = Dust.NewDust(vector33, 1, 1, dust1, 0f, 0f, 0, default, 1f);
                    Main.dust[num448].noGravity = true;
                    Main.dust[num448].position = vector33;
                    Main.dust[num448].scale = Main.rand.Next(70, 110) * 0.013f;

                    int num449 = Dust.NewDust(vector33, 1, 1, dust3, 0f, 0f, 0, default, 1f);
                    Main.dust[num449].noGravity = true;
                    Main.dust[num449].position = vector33;
                    Main.dust[num449].scale = Main.rand.Next(70, 110) * 0.013f;
                }

                if (notSplitProjectile)
                {
                    Vector2 value7 = new Vector2(5f, 10f);
                    Vector2 value8 = Vector2.UnitX * -12f;

                    for (int num41 = 0; num41 < 2; num41++)
                    {
                        value8 = -Vector2.UnitY.RotatedBy(24f * 0.1308997f + 0f * MathHelper.Pi) * value7;
                        int num42 = Dust.NewDust(Projectile.Center, 0, 0, dust2, 0f, 0f, 160, default, 1f);
                        Main.dust[num42].scale = 1.5f;
                        Main.dust[num42].noGravity = true;
                        Main.dust[num42].position = Projectile.Center + value8;
                    }

                    for (int num41 = 0; num41 < 2; num41++)
                    {
                        value8 = -Vector2.UnitY.RotatedBy(24f * 0.1308997f + 1f * MathHelper.Pi) * value7;
                        int num42 = Dust.NewDust(Projectile.Center, 0, 0, dust2, 0f, 0f, 160, default, 1f);
                        Main.dust[num42].scale = 1.5f;
                        Main.dust[num42].noGravity = true;
                        Main.dust[num42].position = Projectile.Center + value8;
                    }
                }
            }

            if (Projectile.localAI[0] == createDustVar && notSplitProjectile)
                PulseBurst(4f, 5f);
        }

        public override bool? CanHitNPC(NPC target) => Projectile.timeLeft < 280 && target.CanBeChasedBy(Projectile);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[1] < 5f && !hasHit && Main.myPlayer == Projectile.owner)
            {
                hasHit = true;

                int alreadyTargetedNPCType = 0;
                if (Projectile.ai[1] > 0f)
                    alreadyTargetedNPCType = (int)Projectile.ai[0];
                else
                    alreadyTargetedNPCType = target.whoAmI;

                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (!Main.npc[i].CanBeChasedBy(Projectile, false) || !Collision.CanHit(Projectile.Center, 1, 1, Main.npc[i].Center, 1, 1))
                        continue;

                    if (alreadyTargetedNPCType != Main.npc[i].whoAmI && Projectile.Center.ManhattanDistance(Main.npc[i].Center) < 600f)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(Main.npc[i].Center) * 5f, Projectile.type, Projectile.damage / 2, 0f, Projectile.owner, Main.npc[i].whoAmI, Projectile.ai[1] + 1f);
                        break;
                    }
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            int timesSplit = (int)Projectile.ai[1];

            int height = 40;
            int totalDust = 400;
            float speed1 = 10f;
            switch (timesSplit)
            {
                case 1:
                    height = 35;
                    totalDust = 350;
                    speed1 = 8.5f;
                    break;
                case 2:
                    height = 30;
                    totalDust = 300;
                    speed1 = 7f;
                    break;
                case 3:
                    height = 25;
                    totalDust = 250;
                    speed1 = 5.5f;
                    break;
                case 4:
                    height = 20;
                    totalDust = 200;
                    speed1 = 4f;
                    break;
                case 5:
                    height = 15;
                    totalDust = 150;
                    speed1 = 2.5f;
                    break;
                default:
                    break;
            }

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = height;
            Projectile.Center = Projectile.position;
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();

            SoundEngine.PlaySound(SoundID.Item93, Projectile.Center);

            int fourth = totalDust / 4;
            int half = totalDust / 2;
            int x = (int)(totalDust * 0.625f);

            for (int num647 = 0; num647 < totalDust; num647++)
            {
                float num648 = 2f * (num647 / (float)fourth);
                int dustType = dust1;
                if (num647 > fourth)
                {
                    num648 = speed1;
                }
                if (num647 > x)
                {
                    num648 = speed1 * 1.3f;
                    dustType = dust3;
                }

                int num650 = Dust.NewDust(Projectile.Center, 6, 6, dustType, 0f, 0f, 100, default, 1f);
                float num651 = Main.dust[num650].velocity.X;
                float num652 = Main.dust[num650].velocity.Y;
                if (num651 == 0f && num652 == 0f)
                {
                    num651 = 1f;
                }

                float num653 = (float)Math.Sqrt(num651 * num651 + num652 * num652);
                num653 = num648 / num653;
                if (num647 <= half)
                {
                    num651 *= num653;
                    num652 *= num653;
                }
                else
                {
                    num651 = num651 * num653 * 1.25f;
                    num652 = num652 * num653 * 0.75f;
                }

                Dust dust2 = Main.dust[num650];
                dust2.velocity *= 0.5f;
                dust2.velocity.X = dust2.velocity.X + num651;
                dust2.velocity.Y = dust2.velocity.Y + num652;

                if (num647 > fourth)
                {
                    dust2.scale = 1.3f;
                }

                dust2.noGravity = true;
            }
        }

        private void PulseBurst(float speed1, float speed2)
        {
            float angleRandom = 0.05f;

            for (int num53 = 0; num53 < 50; num53++)
            {
                float dustSpeed = Main.rand.NextFloat(speed1, speed2);
                Vector2 dustVel = new Vector2(dustSpeed, 0.0f).RotatedBy(Projectile.velocity.ToRotation());
                dustVel = dustVel.RotatedBy(-angleRandom);
                dustVel = dustVel.RotatedByRandom(2.0f * angleRandom);

                int num54 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, dust3, dustVel.X, dustVel.Y, 200, default, 1.7f);
                Main.dust[num54].position = Projectile.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * (float)Main.rand.NextDouble() * Projectile.width / 2f;
                Main.dust[num54].noGravity = true;

                Dust dust = Main.dust[num54];
                dust.velocity *= 3f;
                dust = Main.dust[num54];

                num54 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, dust1, dustVel.X, dustVel.Y, 100, default, 1f);
                Main.dust[num54].position = Projectile.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * (float)Main.rand.NextDouble() * Projectile.width / 2f;

                dust = Main.dust[num54];
                dust.velocity *= 2f;

                Main.dust[num54].noGravity = true;
                Main.dust[num54].fadeIn = 1f;
                Main.dust[num54].color = Color.Green * 0.5f;

                dust = Main.dust[num54];
            }
            for (int num55 = 0; num55 < 25; num55++)
            {
                float dustSpeed = Main.rand.NextFloat(speed1, speed2);
                Vector2 dustVel = new Vector2(dustSpeed, 0.0f).RotatedBy(Projectile.velocity.ToRotation());
                dustVel = dustVel.RotatedBy(-angleRandom);
                dustVel = dustVel.RotatedByRandom(2.0f * angleRandom);

                int num56 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, dust2, dustVel.X, dustVel.Y, 0, default, 3f);
                Main.dust[num56].position = Projectile.Center + Vector2.UnitX.RotatedByRandom(3.1415927410125732).RotatedBy(Projectile.velocity.ToRotation()) * Projectile.width / 3f;
                Main.dust[num56].noGravity = true;

                Dust dust = Main.dust[num56];
                dust.velocity *= 0.5f;
                dust = Main.dust[num56];
            }
        }
    }

    /// <summary>Pulse Bolt, as in the 2022 version of the PulsePistol class.</summary>
    public class LegacyPulsePistolShot : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public NPC Target
        {
            get => Main.npc[(int)Projectile.ai[0]];
            set => Projectile.ai[0] = value.whoAmI;
        }
        public float Time
        {
            get => Projectile.ai[1];
            set => Projectile.ai[1] = value;
        }
        public List<NPC> NPCsAlreadyHit = new List<NPC>();
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 10;
            Projectile.timeLeft = 120 * (1 + Projectile.extraUpdates);
        }

        public override void AI()
        {
            Time++;
            if (Time >= 10f || NPCsAlreadyHit.Count > 0)
            {
                if (NPCsAlreadyHit.Count > 0)
                {
                    float angleOffset = MathHelper.WrapAngle(Projectile.AngleTo(Target.Center) - Projectile.velocity.ToRotation());
                    angleOffset = MathHelper.Clamp(angleOffset, -0.2f, 0.2f);
                    Projectile.velocity = Projectile.velocity.RotatedBy(angleOffset);
                }
                float radiusFactor = MathHelper.Lerp(0f, 1f, Utils.GetLerpValue(10f, 50f, Time, true));

                Dust dust = Dust.NewDustPerfect(Projectile.Center, 234);
                dust.noGravity = true;
                dust.velocity = Vector2.Zero;
                dust.scale = 1.6f;

                // Only the initial shot should have a circle of dust, to prevent potential dust overload.
                if (NPCsAlreadyHit.Count == 0)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        float offsetRotationAngle = Projectile.velocity.ToRotation() + Time / 20f;
                        float radius = (14f + (float)Math.Cos(Time / 13f) * 6f) * radiusFactor;
                        Vector2 dustPosition = Projectile.Center;
                        dustPosition += offsetRotationAngle.ToRotationVector2().RotatedBy(i / 5f * MathHelper.TwoPi) * radius;
                        dust = Dust.NewDustPerfect(dustPosition, Main.rand.NextBool(3) ? 234 : 173);
                        dust.noGravity = true;
                        dust.velocity = -Projectile.velocity;
                        dust.scale = 0.8f;
                    }
                }
            }
        }
        public override bool? CanDamage() => Time > Projectile.MaxUpdates;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!NPCsAlreadyHit.Contains(target))
                NPCsAlreadyHit.Add(target);

            // If the maximum amount of targets have already been hit, die early.
            if (Projectile.frameCounter >= 4)
            {
                Projectile.Kill();
                return;
            }

            float minDistance = 600f;
            List<NPC> potentialTargets = new List<NPC>();
            for (int i = 0; i < Main.npc.Length; i++)
            {
                bool legalTarget = Main.npc[i] != target && Main.npc[i].active && Main.npc[i].CanBeChasedBy(null);
                float distanceToTarget = Projectile.Distance(Main.npc[i].Center);
                if (legalTarget && distanceToTarget < minDistance && !NPCsAlreadyHit.Contains(Main.npc[i]))
                {
                    minDistance = distanceToTarget;
                    // The NPCs at the bottom will always be at the bottom of the list because it works via a minimum distance.
                    potentialTargets.Add(Main.npc[i]);
                }
            }

            if (potentialTargets.Count == 0)
            {
                Projectile.Kill();
                return;
            }

            potentialTargets.Reverse(); // Move the closest NPCs to the top for convenience when indexing.
            int maxIndex = Math.Min(potentialTargets.Count, 2); // Pick 1 out of the 2 closest NPCs.
            NPC toHit = potentialTargets[Main.rand.Next(0, maxIndex)];

            // A netcode block such as Main.myPlayer == projectile.owner is not required. OnHitNPC is only run client-side.
            Projectile splitShot = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center,
                                                                  Projectile.velocity,
                                                                  Projectile.type,
                                                                  Projectile.damage,
                                                                  Projectile.knockBack,
                                                                  Projectile.owner,
                                                                  toHit.whoAmI);
            splitShot.frameCounter = Projectile.frameCounter + 1;
            ((LegacyPulsePistolShot)splitShot.ModProjectile).NPCsAlreadyHit.AddRange(NPCsAlreadyHit);
            ((LegacyPulsePistolShot)splitShot.ModProjectile).NPCsAlreadyHit.Add(toHit);
            Projectile.Kill();
        }
    }

    /// <summary>Snake Eyes, as in the 2022 version of the SnakeEyes class.</summary>
    public class LegacySnakeEyesSummon : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/DraedonsArsenal/SnakeEyesSummon";
        public bool SufferingFromSeparationAnxiety = false;
        public Vector2 OldCenter;
        public Vector2 Destination;

        public float Time
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }

        public float EyeOutwardness = 1f;
        public float EyeRotation = 0f;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.minionSlots = 1;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.timeLeft *= 5;
            Projectile.minion = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(SufferingFromSeparationAnxiety);
            writer.Write(EyeOutwardness);
            writer.Write(EyeRotation);
            writer.WriteVector2(OldCenter);
            writer.WriteVector2(Destination);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            SufferingFromSeparationAnxiety = reader.ReadBoolean();
            EyeOutwardness = reader.ReadSingle();
            EyeRotation = reader.ReadSingle();
            OldCenter = reader.ReadVector2();
            Destination = reader.ReadVector2();
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.localAI[0] == 0f)
            {
                Initialize(player);
                Projectile.localAI[0] = 1f;
            }
            GrantBuffs(player);
            NPC potentialTarget = Projectile.Center.MinionHoming(820f, player);
            if (potentialTarget == null || SufferingFromSeparationAnxiety)
            {
                Projectile.ai[1] = 0f;
                if (Projectile.localAI[1] == 1f)
                {
                    Time = 0f;
                    Projectile.localAI[1] = 0f;
                }
                PlayerMovement(player);
            }
            else
            {
                if (Projectile.localAI[1] == 0f)
                {
                    Time = 0f;
                    Projectile.localAI[1] = 1f;
                }
                NPCMovement(potentialTarget);
            }
            if (!SufferingFromSeparationAnxiety && Projectile.Distance(player.Center) > (potentialTarget is null ? 360f : 1800f))
            {
                SufferingFromSeparationAnxiety = true;
                Projectile.netUpdate = true;
            }
            else if (SufferingFromSeparationAnxiety && Projectile.Distance(player.Center) < (potentialTarget is null ? 10f : 120f))
            {
                SufferingFromSeparationAnxiety = false;
                Projectile.netUpdate = true;
            }
            if (!Main.dedServ)
            {
                GenerateAfterimageDust();
            }
            Time++;
        }

        public void Initialize(Player player)
        {
            Destination = Projectile.Center - Vector2.UnitY * 180f;
            for (int i = 0; i < 45; i++)
            {
                float angle = MathHelper.TwoPi / 45f * i;
                Vector2 velocity = angle.ToRotationVector2() * 4f;
                Dust dust = Dust.NewDustPerfect(Projectile.Center + velocity * 2.75f, 39, velocity);
                dust.noGravity = true;
            }
        }

        public void GrantBuffs(Player player)
        {
            LegacyMinions.Stay<LegacySnakeEyesSummonBuff>(Projectile);
        }

        public void PlayerMovement(Player player)
        {
            Projectile.velocity = Vector2.Zero;
            if (!SufferingFromSeparationAnxiety)
            {
                Projectile.Center = player.Center - Vector2.UnitY * (80f + (float)Math.Sin(Time / 120f * MathHelper.TwoPi) * 30f);
                EyeOutwardness = MathHelper.Lerp(EyeOutwardness, 0f, 0.15f);
                return;
            }
            if (Time % 150f == 0f)
            {
                OldCenter = Projectile.Center;
            }
            else if (Time % 150f <= 35f)
            {
                EyeRotation = Projectile.AngleTo(player.Center);
                EyeOutwardness = MathHelper.Lerp(EyeOutwardness, 1f, 0.15f);
                Projectile.Center = Vector2.SmoothStep(OldCenter, player.Center - Vector2.UnitY * 80f, Utils.GetLerpValue(0f, 35f, Time % 150f));
            }
            else
            {
                Projectile.Center = player.Center - Vector2.UnitY * (80f + (float)Math.Sin((Time % 150f - 35f) / 115f * MathHelper.TwoPi) * 30f);
            }
            EyeOutwardness = MathHelper.Lerp(EyeOutwardness, 0f, 0.15f);
        }

        public void NPCMovement(NPC npc)
        {
            Projectile.velocity = Vector2.Zero;
            Vector2 offsetMultiplier = Vector2.UnitX;
            switch ((int)Projectile.ai[1] % 4)
            {
                case 0:
                    offsetMultiplier = new Vector2(-1f, -1f);
                    break;
                case 1:
                    offsetMultiplier = new Vector2(-1f, 1f);
                    break;
                case 2:
                    offsetMultiplier = new Vector2(1f, 1f);
                    break;
                case 3:
                    offsetMultiplier = new Vector2(1f, -1f);
                    break;
            }
            if (Time % 20f == 0f)
            {
                if (Projectile.ai[1] > 0 && Main.myPlayer == Projectile.owner)
                {
                    Vector2 shootPosition = Projectile.Center + Utils.Vector2FromElipse(EyeRotation.ToRotationVector2(), Projectile.Size * 0.5f * EyeOutwardness);
                    Vector2 shootVelocity = Projectile.SafeDirectionTo(npc.Center, Main.rand.NextVector2Unit()) * 4f;
                    int laser = Projectile.NewProjectile(Projectile.GetSource_FromThis(), shootPosition, shootVelocity, ProjectileID.UFOLaser, Projectile.damage, Projectile.knockBack, Projectile.owner);
                    if (laser.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[laser].timeLeft *= 2;
                        Main.projectile[laser].originalDamage = Projectile.originalDamage;
                        Main.projectile[laser].tileCollide = false;
                        Main.projectile[laser].netUpdate = true;
                        Main.projectile[laser].DamageType = DamageClass.Summon;
                    }
                }
                Projectile.ai[1]++;
                OldCenter = Projectile.Center;
            }
            else
            {
                EyeOutwardness = MathHelper.Lerp(EyeOutwardness, 1f, 0.15f);
                EyeRotation = EyeRotation.AngleTowards(Projectile.AngleTo(npc.Center), MathHelper.TwoPi / 20f);
                Projectile.Center = Vector2.SmoothStep(OldCenter, npc.Center + (new Vector2(300f) + Projectile.Size * 0.5f) * offsetMultiplier, Time % 20f / 20f);
            }
        }

        public void GenerateAfterimageDust()
        {
            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (i == 1)
                {
                    for (int j = 0; j < 14; j++)
                    {
                        Dust dust = Dust.NewDustPerfect(Projectile.Center, 261);
                        dust.position += (j / 14f * MathHelper.TwoPi).ToRotationVector2() * Projectile.Size * 0.5f * 1.3f;
                        dust.velocity = Vector2.Zero;
                        dust.scale = 0.6f;
                        dust.noGravity = true;
                    }
                }
                if (Vector2.Distance(Projectile.oldPos[i - 1], Projectile.oldPos[i]) > 3f)
                {
                    for (int j = 0; j < 7; j++)
                    {
                        Dust dust = Dust.NewDustPerfect(Projectile.oldPos[i] + Projectile.Size * 0.5f, 261);
                        dust.position += (j / 7f * MathHelper.TwoPi).ToRotationVector2() * ((Projectile.oldPos.Length - i) * 1.2f + 3f);
                        dust.velocity = Vector2.Zero;
                        dust.scale = 0.6f;
                        dust.noGravity = true;
                    }
                }
            }
        }

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, 0, Color.White, ProjectileID.Sets.TrailCacheLength[Projectile.type]);
            Texture2D eyeTexture = ModContent.Request<Texture2D>("CalamityMod/Projectiles/DraedonsArsenal/SnakeEye").Value;
            Vector2 offsetVector = Utils.Vector2FromElipse(EyeRotation.ToRotationVector2(), Projectile.Size * 0.5f * EyeOutwardness);
            Main.EntitySpriteDraw(eyeTexture,
                             Projectile.Center + offsetVector - Main.screenPosition,
                             null,
                             Color.White,
                             0f,
                             eyeTexture.Size() * 0.5f,
                             1f,
                             SpriteEffects.None,
                             0);
            return false;
        }
    }

    /// <summary>Plasma Bolt, as in the 2022 version of the PlasmaCaster class.</summary>
    public class LegacyPlasmaCasterShot : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private int dust1 = 107; //160
        private int dust2 = 110; //187

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 6;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0.6f, 0f);

            int dustTypeOnTimer = dust1;

            float createDustVar = 10f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] > createDustVar)
            {
                for (int num447 = 0; num447 < 2; num447++)
                {
                    Vector2 vector33 = Projectile.position;
                    vector33 -= Projectile.velocity * (num447 * 0.25f);
                    int num448 = Dust.NewDust(vector33, 1, 1, dustTypeOnTimer, 0f, 0f, 0, default, 1f);
                    Main.dust[num448].noGravity = true;
                    Main.dust[num448].position = vector33;
                    Main.dust[num448].scale = Main.rand.Next(70, 110) * 0.013f;
                    Main.dust[num448].velocity *= 0.2f;
                }

                Projectile.ai[0] += 1f;
                if (Projectile.ai[0] == 48f)
                {
                    Projectile.ai[0] = 0f;

                    if (dustTypeOnTimer == dust1)
                        dustTypeOnTimer = dust2;
                    else
                        dustTypeOnTimer = dust1;
                }
                else
                {
                    Vector2 value7 = new Vector2(5f, 10f);

                    for (int num41 = 0; num41 < 2; num41++)
                    {
                        Vector2 value8 = Vector2.UnitX * -12f;
                        value8 = -Vector2.UnitY.RotatedBy(Projectile.ai[0] * 0.1308997f + num41 * MathHelper.Pi) * value7 * 0.75f;
                        int num42 = Dust.NewDust(Projectile.Center, 0, 0, dust1, 0f, 0f, 160, default, 1f);
                        Main.dust[num42].scale = 0.6f;
                        Main.dust[num42].noGravity = true;
                        Main.dust[num42].position = Projectile.Center + value8;
                        Main.dust[num42].velocity = Projectile.velocity;
                    }

                    for (int num41 = 0; num41 < 2; num41++)
                    {
                        Vector2 value8 = Vector2.UnitX * -12f;
                        value8 = -Vector2.UnitY.RotatedBy(Projectile.ai[0] * 0.1308997f + num41 * MathHelper.Pi) * value7 * 1.5f;
                        int num42 = Dust.NewDust(Projectile.Center, 0, 0, dust2, 0f, 0f, 160, default, 1f);
                        Main.dust[num42].scale = 0.6f;
                        Main.dust[num42].noGravity = true;
                        Main.dust[num42].position = Projectile.Center + value8;
                        Main.dust[num42].velocity = Projectile.velocity;
                    }
                }
            }

            if (Projectile.localAI[0] == createDustVar)
                PlasmaBurst(1f, 1.6f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.CursedInferno, 90);
        }

        public override void OnKill(int timeLeft)
        {
            int height = 90;
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = height;
            Projectile.Center = Projectile.position;
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();

            SoundEngine.PlaySound(SoundID.Item93, Projectile.Center);

            PlasmaBurst(1.8f, 3.6f); // 60 dusts

            int num3;
            for (int num640 = 0; num640 < 400; num640 = num3 + 1)
            {
                float num641 = 16f;
                if (num640 < 300)
                    num641 = 12f;
                if (num640 < 200)
                    num641 = 8f;
                if (num640 < 100)
                    num641 = 4f;

                int num643 = Dust.NewDust(Projectile.Center, 6, 6, Main.rand.Next(2) == 0 ? dust1 : dust2, 0f, 0f, 100, default, 1f);
                float num644 = Main.dust[num643].velocity.X;
                float num645 = Main.dust[num643].velocity.Y;

                if (num644 == 0f && num645 == 0f)
                    num644 = 1f;

                float num646 = (float)Math.Sqrt(num644 * num644 + num645 * num645);
                num646 = num641 / num646;
                num644 *= num646;
                num645 *= num646;

                float scale = 1f;
                switch ((int)num641)
                {
                    case 4:
                        scale = 1.2f;
                        break;
                    case 8:
                        scale = 1.1f;
                        break;
                    case 12:
                        scale = 1f;
                        break;
                    case 16:
                        scale = 0.9f;
                        break;
                    default:
                        break;
                }

                Dust dust = Main.dust[num643];
                dust.velocity *= 0.5f;
                dust.velocity.X = dust.velocity.X + num644;
                dust.velocity.Y = dust.velocity.Y + num645;
                dust.scale = scale;
                dust.noGravity = true;

                num3 = num640;
            }
        }

        private void PlasmaBurst(float speed1, float speed2)
        {
            float angleRandom = 0.35f;

            for (int num53 = 0; num53 < 40; num53++)
            {
                float dustSpeed = Main.rand.NextFloat(speed1, speed2);
                Vector2 dustVel = new Vector2(dustSpeed, 0.0f).RotatedBy(Projectile.velocity.ToRotation());
                dustVel = dustVel.RotatedBy(-angleRandom);
                dustVel = dustVel.RotatedByRandom(2.0f * angleRandom);
                int randomDustType = Main.rand.Next(2) == 0 ? dust1 : dust2;

                int num54 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, randomDustType, dustVel.X, dustVel.Y, 200, default, 1.7f);
                Main.dust[num54].position = Projectile.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * (float)Main.rand.NextDouble() * Projectile.width / 2f;
                Main.dust[num54].noGravity = true;

                Dust dust = Main.dust[num54];
                dust.velocity *= 3f;
                dust = Main.dust[num54];

                num54 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, randomDustType, dustVel.X, dustVel.Y, 100, default, 0.8f);
                Main.dust[num54].position = Projectile.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * (float)Main.rand.NextDouble() * Projectile.width / 2f;

                dust = Main.dust[num54];
                dust.velocity *= 2f;

                Main.dust[num54].noGravity = true;
                Main.dust[num54].fadeIn = 1f;
                Main.dust[num54].color = Color.Green * 0.5f;

                dust = Main.dust[num54];
            }
            for (int num55 = 0; num55 < 20; num55++)
            {
                float dustSpeed = Main.rand.NextFloat(speed1, speed2);
                Vector2 dustVel = new Vector2(dustSpeed, 0.0f).RotatedBy(Projectile.velocity.ToRotation());
                dustVel = dustVel.RotatedBy(-angleRandom);
                dustVel = dustVel.RotatedByRandom(2.0f * angleRandom);
                int randomDustType = Main.rand.Next(2) == 0 ? dust1 : dust2;

                int num56 = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, randomDustType, dustVel.X, dustVel.Y, 0, default, 2f);
                Main.dust[num56].position = Projectile.Center + Vector2.UnitX.RotatedByRandom(MathHelper.Pi).RotatedBy(Projectile.velocity.ToRotation()) * Projectile.width / 3f;
                Main.dust[num56].noGravity = true;

                Dust dust = Main.dust[num56];
                dust.velocity *= 0.5f;
                dust = Main.dust[num56];
            }
        }
    }
}
