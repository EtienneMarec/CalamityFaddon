// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using System.IO;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Placeables.Walls;
using CalamityMod.NPCs;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Summon
{
    /// <summary>Dreadmine Turret, as in the 2022 version of the DreadmineStaff class.</summary>
    public class LegacyDreadmineTurret : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Summon/DreadmineTurret";
        public float count = 0;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.sentry = true;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 6)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= Main.projFrames[Projectile.type])
            {
                Projectile.frame = 0;
            }
            Projectile.velocity = new Vector2(0f, (float)Math.Sin((double)(6.28318548f * Projectile.ai[0] / 300f)) * 0.5f);
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] >= 300f)
            {
                Projectile.ai[0] = 0f;
                Projectile.netUpdate = true;
            }
            if (Main.rand.NextBool(15))
            {
                int num = 0;
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    if (Main.projectile[i].active && Main.projectile[i].owner == Main.myPlayer && Main.projectile[i].type == ModContent.ProjectileType<LegacyDreadmine>())
                    {
                        num++;
                    }
                }
                if (Main.rand.Next(15) >= num && num < 10)
                {
                    int num2 = 50;
                    int num3 = 24;
                    int num4 = 90;
                    for (int j = 0; j < num2; j++)
                    {
                        int num5 = Main.rand.Next(200 - j * 2, 400 + j * 2);
                        Vector2 center = Projectile.Center;
                        center.X += (float)Main.rand.Next(-num5, num5 + 1);
                        center.Y += (float)Main.rand.Next(-num5, num5 + 1);
                        if (!Collision.SolidCollision(center, num3, num3))
                        {
                            center.X += (float)(num3 / 2);
                            center.Y += (float)(num3 / 2);
                            if (Collision.CanHit(new Vector2(Projectile.Center.X, Projectile.position.Y), 1, 1, center, 1, 1) ||
                                Collision.CanHit(new Vector2(Projectile.Center.X, Projectile.position.Y - 50f), 1, 1, center, 1, 1))
                            {
                                int num6 = (int)center.X / 16;
                                int num7 = (int)center.Y / 16;
                                bool flag = false;
                                if (Main.rand.NextBool(3) && Main.tile[num6, num7] != null && Main.tile[num6, num7].WallType > 0)
                                {
                                    flag = true;
                                }
                                else
                                {
                                    center.X -= (float)(num4 / 2);
                                    center.Y -= (float)(num4 / 2);
                                    if (Collision.SolidCollision(center, num4, num4))
                                    {
                                        center.X += (float)(num4 / 2);
                                        center.Y += (float)(num4 / 2);
                                        flag = true;
                                    }
                                }
                                if (flag)
                                {
                                    for (int k = 0; k < Main.maxProjectiles; k++)
                                    {
                                        if (Main.projectile[k].active && Main.projectile[k].owner == Main.myPlayer &&
                                            Main.projectile[k].type == ModContent.ProjectileType<LegacyDreadmine>() && (center - Main.projectile[k].Center).Length() < 48f)
                                        {
                                            flag = false;
                                            break;
                                        }
                                    }
                                    if (flag && Main.myPlayer == Projectile.owner)
                                    {
                                        int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), center, Vector2.Zero, ModContent.ProjectileType<LegacyDreadmine>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0f, 0f);
                                        if (Main.projectile.IndexInRange(p))
                                            Main.projectile[p].originalDamage = Projectile.originalDamage;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public override bool? CanDamage() => false;
    }

    /// <summary>Mine, as in the 2022 version of the DreadmineStaff class.</summary>
    public class LegacyDreadmine : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Summon/Dreadmine";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.SentryShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 58;
            Projectile.height = 58;
            Projectile.friendly = true;
            Projectile.alpha = 255;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 3600;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            float num945 = 1f;
            float num946 = 1f;
            if (Projectile.identity % 6 == 0)
            {
                num946 *= -1f;
            }
            if (Projectile.identity % 6 == 1)
            {
                num945 *= -1f;
            }
            if (Projectile.identity % 6 == 2)
            {
                num946 *= -1f;
                num945 *= -1f;
            }
            if (Projectile.identity % 6 == 3)
            {
                num946 = 0f;
            }
            if (Projectile.identity % 6 == 4)
            {
                num945 = 0f;
            }
            Projectile.localAI[1] += 1f;
            if (Projectile.localAI[1] > 60f)
            {
                Projectile.localAI[1] = -180f;
            }
            if (Projectile.localAI[1] >= -60f)
            {
                Projectile.velocity.X = Projectile.velocity.X + 0.002f * num946;
                Projectile.velocity.Y = Projectile.velocity.Y + 0.002f * num945;
            }
            else
            {
                Projectile.velocity.X = Projectile.velocity.X - 0.002f * num946;
                Projectile.velocity.Y = Projectile.velocity.Y - 0.002f * num945;
            }
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] > 5400f)
            {
                Projectile.ai[1] = 1f;
                if (Projectile.ai[0] < 5500f)
                {
                    return;
                }
                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.Kill();
                }
            }
            else
            {
                float num947 = (Projectile.Center - Main.player[Projectile.owner].Center).Length() / 100f;
                if (num947 > 4f)
                {
                    num947 *= 1.1f;
                }
                if (num947 > 5f)
                {
                    num947 *= 1.2f;
                }
                if (num947 > 6f)
                {
                    num947 *= 1.3f;
                }
                if (num947 > 7f)
                {
                    num947 *= 1.4f;
                }
                if (num947 > 8f)
                {
                    num947 *= 1.5f;
                }
                if (num947 > 9f)
                {
                    num947 *= 1.6f;
                }
                if (num947 > 10f)
                {
                    num947 *= 1.7f;
                }
                Projectile.ai[0] += num947;
                if (Projectile.alpha > 0)
                {
                    Projectile.alpha -= 25;
                    if (Projectile.alpha < 0)
                    {
                        Projectile.alpha = 0;
                    }
                }
            }
            bool flag49 = false;
            Vector2 center12 = new Vector2(0f, 0f);
            float num948 = 600f;
            if (Main.player[Projectile.owner].HasMinionAttackTargetNPC)
            {
                NPC npc = Main.npc[Main.player[Projectile.owner].MinionAttackTargetNPC];
                if (npc.CanBeChasedBy(Projectile, false))
                {
                    float num950 = npc.position.X + (float)(npc.width / 2);
                    float num951 = npc.position.Y + (float)(npc.height / 2);
                    float num952 = Math.Abs(Projectile.position.X + (float)(Projectile.width / 2) - num950) + Math.Abs(Projectile.position.Y + (float)(Projectile.height / 2) - num951);
                    if (num952 < num948)
                    {
                        num948 = num952;
                        center12 = npc.Center;
                        flag49 = true;
                    }
                }
            }
            if (!flag49)
            {
                for (int num949 = 0; num949 < Main.npc.Length; num949++)
                {
                    if (Main.npc[num949].CanBeChasedBy(Projectile, false))
                    {
                        float num950 = Main.npc[num949].position.X + (float)(Main.npc[num949].width / 2);
                        float num951 = Main.npc[num949].position.Y + (float)(Main.npc[num949].height / 2);
                        float num952 = Math.Abs(Projectile.position.X + (float)(Projectile.width / 2) - num950) + Math.Abs(Projectile.position.Y + (float)(Projectile.height / 2) - num951);
                        if (num952 < num948)
                        {
                            num948 = num952;
                            center12 = Main.npc[num949].Center;
                            flag49 = true;
                        }
                    }
                }
            }
            if (flag49)
            {
                Vector2 vector101 = center12 - Projectile.Center;
                vector101.Normalize();
                vector101 *= 0.75f;
                Projectile.velocity = (Projectile.velocity * 10f + vector101) / 10.8f; //11
                return;
            }
            if ((double)Projectile.velocity.Length() > 0.2)
            {
                Projectile.velocity *= 0.98f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 112;
            Projectile.position.X = Projectile.position.X - (float)(Projectile.width / 2);
            Projectile.position.Y = Projectile.position.Y - (float)(Projectile.height / 2);
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            for (int num621 = 0; num621 < 20; num621++)
            {
                int num622 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 31, 0f, 0f, 100, default, 2f);
                Main.dust[num622].velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[num622].scale = 0.5f;
                    Main.dust[num622].fadeIn = 1f + (float)Main.rand.Next(10) * 0.1f;
                }
            }
            for (int num623 = 0; num623 < 30; num623++)
            {
                int num624 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 100, default, 3f);
                Main.dust[num624].noGravity = true;
                Main.dust[num624].velocity *= 5f;
                num624 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 6, 0f, 0f, 100, default, 2f);
                Main.dust[num624].velocity *= 2f;
            }

            if (Main.netMode != NetmodeID.Server)
            {
                Vector2 goreSource = Projectile.Center;
                int goreAmt = 3;
                Vector2 source = new Vector2(goreSource.X - 24f, goreSource.Y - 24f);
                for (int goreIndex = 0; goreIndex < goreAmt; goreIndex++)
                {
                    float velocityMult = 0.33f;
                    if (goreIndex < (goreAmt / 3))
                    {
                        velocityMult = 0.66f;
                    }
                    if (goreIndex >= (2 * goreAmt / 3))
                    {
                        velocityMult = 1f;
                    }
                    Mod mod = ModLoader.GetMod("CalamityMod");
                    int type = Main.rand.Next(61, 64);
                    int smoke = Gore.NewGore(Projectile.GetSource_Death(), source, default, type, 1f);
                    Gore gore = Main.gore[smoke];
                    gore.velocity *= velocityMult;
                    gore.velocity.X += 1f;
                    gore.velocity.Y += 1f;
                    type = Main.rand.Next(61, 64);
                    smoke = Gore.NewGore(Projectile.GetSource_Death(), source, default, type, 1f);
                    gore = Main.gore[smoke];
                    gore.velocity *= velocityMult;
                    gore.velocity.X -= 1f;
                    gore.velocity.Y += 1f;
                    type = Main.rand.Next(61, 64);
                    smoke = Gore.NewGore(Projectile.GetSource_Death(), source, default, type, 1f);
                    gore = Main.gore[smoke];
                    gore.velocity *= velocityMult;
                    gore.velocity.X += 1f;
                    gore.velocity.Y -= 1f;
                    type = Main.rand.Next(61, 64);
                    smoke = Gore.NewGore(Projectile.GetSource_Death(), source, default, type, 1f);
                    gore = Main.gore[smoke];
                    gore.velocity *= velocityMult;
                    gore.velocity.X -= 1f;
                    gore.velocity.Y -= 1f;
                }
            }
        }
    }

    /// <summary>Igneous Blade, as in the 2022 version of the IgneousExaltation class.</summary>
    public class LegacyIgneousBlade : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Summon/IgneousBlade";
        public bool Firing = false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 7;
        }

        public override void SetDefaults()
        {
            Projectile.width = 52;
            Projectile.height = 86;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 1f;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 7;
            Projectile.tileCollide = false;
            Projectile.timeLeft *= 5;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Firing);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Firing = reader.ReadBoolean();
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!LegacyMinions.Stay<LegacyIgneousBladeBuff>(Projectile))
                return;

            // Orbiting. 1 = Shooting
            if (!Firing)
            {
                const float outwardPosition = 180f;
                Projectile.Center = player.Center + Projectile.ai[0].ToRotationVector2() * outwardPosition;
                Projectile.rotation = Projectile.ai[0] + MathHelper.PiOver2 + MathHelper.PiOver4;
                Projectile.ai[0] -= MathHelper.ToRadians(4f);
            }
            else
            {
                if (Projectile.penetrate == -1) //limit penetration for worm memes
                    Projectile.penetrate = 3;

                Projectile.ai[0]--;
                if (Projectile.ai[0] == 1)
                    Projectile.Kill();

                if (Projectile.ai[0] % 10f == 9f)
                {
                    for (int i = 0; i < 20; i++)
                    {
                        float angle = MathHelper.TwoPi / 20f * i;
                        Dust dust = Dust.NewDustPerfect(Projectile.position + angle.ToRotationVector2().RotatedBy(Projectile.rotation) * new Vector2(14f, 21f), 6);
                        dust.velocity = angle.ToRotationVector2().RotatedBy(Projectile.rotation) * 2f;
                        dust.noGravity = true;
                    }
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Firing)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    Projectile.ai[0] = 50;
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2 spawnPosition = target.Center - new Vector2(0f, 550f).RotatedByRandom(MathHelper.ToRadians(8f));
                        int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawnPosition, Vector2.Normalize(target.Center - spawnPosition) * 24f, ModContent.ProjectileType<LegacyIgneousBladeStrike>(),
                            (int)(Projectile.damage * 0.666), Projectile.knockBack, Projectile.owner);
                        if (Main.projectile.IndexInRange(p))
                            Main.projectile[p].originalDamage = Projectile.originalDamage;
                    }
                    for (int i = 0; i < Main.rand.Next(28, 41); i++)
                    {
                        Dust.NewDustPerfect(
                            Projectile.Center + Utils.NextVector2Unit(Main.rand) * Main.rand.NextFloat(10f),
                            6,
                            Utils.NextVector2Unit(Main.rand) * Main.rand.NextFloat(1f, 4f));
                    }
                    Projectile.netUpdate = true;
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int j = 0; j < 40; j++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 6);
                dust.velocity = Vector2.UnitY * Main.rand.NextFloat(3f, 5.5f) * Main.rand.NextBool(2).ToDirectionInt();
                dust.noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (Firing)
            {
                Texture2D texture = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Summon/IgneousBlade").Value;

                Rectangle rectangle = new Rectangle(0, 0, texture.Width, texture.Height);

                if (Lighting.NotRetro)
                {
                    for (int i = 0; i < Projectile.oldPos.Length; i++)
                    {
                        Vector2 drawPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
                        Color color = Color.Lerp(Color.White, Color.Red, i / (float)Projectile.oldPos.Length) *
                            ((Projectile.oldPos.Length - i) / (float)Projectile.oldPos.Length);
                        float scale = MathHelper.Lerp(Projectile.scale * 1.35f, Projectile.scale * 0.6f, i / (float)Projectile.oldPos.Length);
                        Main.EntitySpriteDraw(texture, drawPos, new Rectangle?(rectangle), color,
                            Projectile.rotation,
                            rectangle.Size() / 2f, scale, SpriteEffects.None, 0);
                    }
                }
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Color.White,
                           Projectile.rotation,
                           rectangle.Size() / 2f, 1.35f, SpriteEffects.None, 0);
                return false;
            }
            return true;
        }
    }

    /// <summary>Blade, as in the 2022 version of the IgneousExaltation class.</summary>
    public class LegacyIgneousBladeStrike : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Summon/IgneousBlade";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.width = 86;
            Projectile.height = 36;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
            Projectile.timeLeft = 360;
            Projectile.alpha = 127;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 + MathHelper.PiOver4;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < Main.rand.Next(28, 41); i++)
            {
                Dust.NewDustPerfect(
                    Projectile.Center + Utils.NextVector2Unit(Main.rand) * Main.rand.NextFloat(10f),
                    6,
                    Utils.NextVector2Unit(Main.rand) * Main.rand.NextFloat(1f, 4f));
            }
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
        }
    }

    /// <summary>Plantera, as in the 2022 version of the PlantationStaff class.</summary>
    public class LegacyPlantSummon : ModProjectile
    {
        private bool initialized = false;
        private bool enraged = false;
        private int pinkSeed = ModContent.ProjectileType<LegacyPlantSeed>();
        private int greenSeed = ModContent.ProjectileType<LegacyPlantSeedGreen>();
        private int thornBall = ModContent.ProjectileType<LegacyPlantThornBall>();
        private int sporeClouds = ModContent.ProjectileType<LegacyPlantSporeCloud>();

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 8;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            ProjectileID.Sets.NeedsUUID[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 38;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 3f;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft *= 5;
            Projectile.minion = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
            Projectile.extraUpdates = 0;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (player.statLife <= (int)(player.statLifeMax2 * 0.75))
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    enraged = true;
                }
            }
            else
            {
                enraged = false;
                Projectile.extraUpdates = 0;
            }

            Framing();

            if (!initialized)
            {
                SpawnDust();
                SpawnTentacles();
                initialized = true;
            }
            if (!LegacyMinions.Stay<LegacyPlantSummonBuff>(Projectile))
                return;

            float range = 1000f;

            //shouldn't need anti clump because there can only be one

            if (!enraged)
            {
                if (Projectile.ai[0] >= 2f)
                    Projectile.ai[0] = 0f;
                Vector2 targetVec = Projectile.position;
                bool foundTarget = false;
                if (player.HasMinionAttackTargetNPC)
                {
                    NPC npc = Main.npc[player.MinionAttackTargetNPC];
                    if (npc.CanBeChasedBy(Projectile, false))
                    {
                        float extraDist = (npc.width / 2) + (npc.height / 2);
                        //Calculate distance between target and the projectile to know if it's too far or not
                        float npcDist = Vector2.Distance(npc.Center, Projectile.Center);
                        if (!foundTarget && npcDist < (range + extraDist))
                        {
                            range = npcDist;
                            targetVec = npc.Center;
                            foundTarget = true;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC npc = Main.npc[i];
                        if (npc.CanBeChasedBy(Projectile, false))
                        {
                            float extraDist = (npc.width / 2) + (npc.height / 2);
                            //Calculate distance between target and the projectile to know if it's too far or not
                            float npcDist = Vector2.Distance(npc.Center, Projectile.Center);
                            if (!foundTarget && npcDist < (range + extraDist))
                            {
                                range = npcDist;
                                targetVec = npc.Center;
                                foundTarget = true;
                            }
                        }
                    }
                }

                CheckIfShouldReturnToPlayer(foundTarget);

                if (foundTarget && Projectile.ai[0] == 0f)
                {
                    StayCertainDistFromTarget(targetVec);
                }
                else
                {
                    PassiveAI();
                }

                HandleRotation(foundTarget, targetVec);

                IncrementAttackCounter();
                if (Projectile.ai[0] == 0f)
                {
                    float projSpeed = 6f;
                    int projType = Main.rand.NextBool(2) ? greenSeed : pinkSeed;
                    int projDmg = (int)(Projectile.damage * 0.7f);
                    float speedMult = 1f;
                    if (Main.rand.NextBool(4))
                    {
                        projType = thornBall;
                    }
                    if (projType == thornBall)
                    {
                        speedMult = 2f;
                        projDmg = (int)(Projectile.damage * 1.2f);
                    }
                    if (Projectile.ai[1] == 0f && foundTarget && range < 500f)
                    {
                        SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                        Projectile.ai[1] += 1f;
                        if (Main.myPlayer == Projectile.owner)
                        {
                            Vector2 velocity = targetVec - Projectile.Center;
                            if (projType != thornBall && Main.rand.NextBool(3))
                            {
                                FireShotgun(velocity, 0.7f);
                            }
                            else
                            {
                                velocity.Normalize();
                                velocity *= projSpeed;
                                velocity *= speedMult;
                                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, projType, projDmg, Projectile.knockBack, Projectile.owner, 0f, 0f);
                                if (Main.projectile.IndexInRange(p))
                                    Main.projectile[p].originalDamage = Projectile.originalDamage;
                            }
                            Projectile.netUpdate = true;
                        }
                    }
                }
            }
            else //enraged
            {
                bool charging = false;
                if (Projectile.ai[0] == 2f)
                {
                    Projectile.ai[1] += 1f;
                    Projectile.extraUpdates = 1;
                    if (Projectile.ai[1] > 30f)
                    {
                        Projectile.ai[1] = 1f;
                        Projectile.ai[0] = 0f;
                        Projectile.extraUpdates = 0;
                        Projectile.numUpdates = 0;
                        Projectile.netUpdate = true;
                    }
                    else
                    {
                        charging = true;
                    }
                }
                if (charging)
                {
                    return;
                }
                Vector2 targetVec = Projectile.position;
                bool foundTarget = false;
                if (player.HasMinionAttackTargetNPC)
                {
                    NPC npc = Main.npc[player.MinionAttackTargetNPC];
                    if (npc.CanBeChasedBy(Projectile, false))
                    {
                        float extraDist = (npc.width / 2) + (npc.height / 2);
                        //Calculate distance between target and the projectile to know if it's too far or not
                        float npcDist = Vector2.Distance(npc.Center, Projectile.Center);
                        if (!foundTarget && npcDist < (range + extraDist))
                        {
                            range = npcDist;
                            targetVec = npc.Center;
                            foundTarget = true;
                        }
                    }
                }
                if (!foundTarget)
                {
                    for (int num645 = 0; num645 < Main.maxNPCs; num645++)
                    {
                        NPC npc = Main.npc[num645];
                        if (npc.CanBeChasedBy(Projectile, false))
                        {
                            float extraDist = (npc.width / 2) + (npc.height / 2);
                            //Calculate distance between target and the projectile to know if it's too far or not
                            float npcDist = Vector2.Distance(npc.Center, Projectile.Center);
                            if (!foundTarget && npcDist < (range + extraDist))
                            {
                                range = npcDist;
                                targetVec = npc.Center;
                                foundTarget = true;
                            }
                        }
                    }
                }

                HandleRotation(foundTarget, targetVec);

                CheckIfShouldReturnToPlayer(foundTarget);

                if (foundTarget && Projectile.ai[0] == 0f)
                {
                    StayCertainDistFromTarget(targetVec);
                }
                else
                {
                    PassiveAI();
                }
                IncrementAttackCounter();
                if (Projectile.ai[0] == 0f)
                {
                    if (Projectile.ai[1] == 0f && foundTarget && range < 500f)
                    {
                        Projectile.ai[1] += 1f;
                        if (Main.myPlayer == Projectile.owner)
                        {
                            Projectile.ai[0] = 2f;
                            Vector2 whereIsTarget = targetVec - Projectile.Center;
                            whereIsTarget.Normalize();
                            int projType = thornBall;
                            if (Main.rand.NextBool(2))
                            {
                                Vector2 projVelocity = whereIsTarget * 2f;
                                int projDmg = (int)(Projectile.damage * 1.5f);
                                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, projVelocity, projType, projDmg, Projectile.knockBack, Projectile.owner, 0f, 1f);
                                if (Main.projectile.IndexInRange(p))
                                    Main.projectile[p].originalDamage = Projectile.originalDamage;
                            }
                            if (Main.rand.NextBool(3))
                            {
                                FireShotgun(whereIsTarget, 0.8f);
                            }
                            float chargeSpeed = 8f;
                            Projectile.velocity = whereIsTarget * chargeSpeed;
                            Projectile.netUpdate = true;
                        }
                    }
                }
            }
        }

        private void CheckIfShouldReturnToPlayer(bool targetLocated)
        {
            Player player = Main.player[Projectile.owner];
            float separationAnxietyDist = 1300f;
            if (targetLocated)
            {
                separationAnxietyDist = 2600f;
            }
            if (Vector2.Distance(player.Center, Projectile.Center) > separationAnxietyDist)
            {
                Projectile.ai[0] = 1f;
                Projectile.netUpdate = true;
            }
        }

        private void StayCertainDistFromTarget(Vector2 whereIsTarget)
        {
            Vector2 targetPos = whereIsTarget - Projectile.Center;
            float targetDist = targetPos.Length();
            targetPos.Normalize();
            if (targetDist > 200f)
            {
                float speedMult = 8f;
                targetPos *= speedMult;
                Projectile.velocity = (Projectile.velocity * 40f + targetPos) / 41f;
            }
            else
            {
                float reverseSpeedMult = 4f;
                targetPos *= -reverseSpeedMult;
                Projectile.velocity = (Projectile.velocity * 40f + targetPos) / 41f;
            }
        }

        private void PassiveAI()
        {
            Player player = Main.player[Projectile.owner];
            bool returningToPlayer = false;
            if (!returningToPlayer)
            {
                returningToPlayer = Projectile.ai[0] == 1f;
            }
            float returnSpeed = 12f;
            if (returningToPlayer)
            {
                returnSpeed = 30f;
            }
            Vector2 playerVec = player.Center - Projectile.Center + new Vector2(0f, -120f);
            float playerDist = playerVec.Length();
            if (playerDist > 200f && returnSpeed < 16f)
            {
                returnSpeed = 16f;
            }
            if (playerDist < 600f && returningToPlayer)
            {
                Projectile.ai[0] = 0f;
                Projectile.netUpdate = true;
            }
            if (playerDist > 2000f)
            {
                Projectile.position.X = player.Center.X - (float)(Projectile.width / 2);
                Projectile.position.Y = player.Center.Y - (float)(Projectile.height / 2);
                Projectile.netUpdate = true;
            }
            if (playerDist > 70f)
            {
                playerVec.Normalize();
                playerVec *= returnSpeed;
                Projectile.velocity = (Projectile.velocity * 40f + playerVec) / 41f;
            }
            else if (Projectile.velocity.X == 0f && Projectile.velocity.Y == 0f)
            {
                Projectile.velocity.X = -0.15f;
                Projectile.velocity.Y = -0.05f;
            }
        }

        private void IncrementAttackCounter()
        {
            if (Projectile.ai[1] > 0f)
            {
                Projectile.ai[1] += (float)Main.rand.Next(1, 4);
            }
            if (Projectile.ai[1] > 40f)
            {
                Projectile.ai[1] = 0f;
                Projectile.netUpdate = true;
            }
        }

        private void FireShotgun(Vector2 whereIsTarget, float attackMult)
        {
            whereIsTarget.Normalize();
            float projSpeedMult = 3f;
            int projType = pinkSeed;
            if (Main.rand.NextBool(2) && CalamityUtils.CountProjectiles(sporeClouds) < 9)
            {
                projType = sporeClouds;
                projSpeedMult = 10f;
            }
            else
            {
                projType = Main.rand.NextBool(2) ? greenSeed : pinkSeed;
            }
            int projDmg = (int)(Projectile.damage * attackMult);
            Vector2 projVelocity = whereIsTarget * projSpeedMult;
            for (int i = -8; i <= 8; i += 8)
            {
                Vector2 perturbedSpeed = projVelocity.RotatedBy(MathHelper.ToRadians(i));
                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, perturbedSpeed, projType, projDmg, Projectile.knockBack * attackMult, Projectile.owner, Main.rand.Next(3), 1f);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = Projectile.originalDamage;
            }
        }

        private void HandleRotation(bool targetFound, Vector2 whereIsTarget)
        {
            if (targetFound && !enraged)
            {
                Projectile.rotation = Projectile.rotation.AngleTowards(Projectile.AngleTo(whereIsTarget) + MathHelper.Pi, 0.1f);
            }
            else
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
            }
        }

        private void Framing()
        {
            if (Projectile.frameCounter++ % 8 == 7)
            {
                Projectile.frame++;
            }
            if (!enraged)
            {
                if (Projectile.frame >= 4)
                {
                    Projectile.frame = 0;
                }
            }
            else
            {
                if (Projectile.frame >= 8)
                {
                    Projectile.frame = 4;
                }
            }
        }

        private void SpawnDust()
        {
            int dustAmt = 36;
            for (int dustIndex = 0; dustIndex < dustAmt; dustIndex++)
            {
                Vector2 source = Vector2.Normalize(Projectile.velocity) * new Vector2((float)Projectile.width / 2f, (float)Projectile.height) * 0.75f;
                source = source.RotatedBy((double)((float)(dustIndex - (dustAmt / 2 - 1)) * MathHelper.TwoPi / (float)dustAmt), default) + Projectile.Center;
                Vector2 dustVel = source - Projectile.Center;
                int terra = Dust.NewDust(source + dustVel, 0, 0, 107, dustVel.X * 1.75f, dustVel.Y * 1.75f, 100, default, 1.1f);
                Main.dust[terra].noGravity = true;
                Main.dust[terra].velocity = dustVel;
            }
        }

        private void SpawnTentacles()
        {
            if (Projectile.owner == Main.myPlayer)
            {
                int tentacleAmt = 6;
                for (int tentacleIndex = 0; tentacleIndex < tentacleAmt; tentacleIndex++)
                {
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyPlantTentacle>(), Projectile.damage, Projectile.knockBack, Projectile.owner, tentacleIndex, Projectile.GetByUUID(Projectile.owner, Projectile.whoAmI));
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = Projectile.originalDamage;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 300);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 300);
        }

        public override bool? CanDamage() => enraged;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            int height = texture.Height / Main.projFrames[Projectile.type];
            int frameHeight = height * Projectile.frame;
            SpriteEffects spriteEffects = SpriteEffects.None;
            if (Projectile.spriteDirection == -1)
                spriteEffects = SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(new Rectangle(0, frameHeight, texture.Width, height)), Projectile.GetAlpha(lightColor), Projectile.rotation, new Vector2((float)texture.Width / 2f, (float)height / 2f), Projectile.scale, spriteEffects, 0);
            return false;
        }
    }

    /// <summary>Seed, as in the 2022 version of the PlantationStaff class.</summary>
    public class LegacyPlantSeed : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.light = 0.5f;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 2;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.BulletHighVelocity;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 8)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= 2)
            {
                Projectile.frame = 0;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Projectile.type], lightColor, 2);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 60);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 60);
        }
    }

    /// <summary>Seed, as in the 2022 version of the PlantationStaff class.</summary>
    public class LegacyPlantSeedGreen : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.light = 0.5f;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 3;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.BulletHighVelocity;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 8)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= 2)
            {
                Projectile.frame = 0;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Projectile.type], lightColor, 2);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 180);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 180);
        }
    }

    /// <summary>Thorn Ball, as in the 2022 version of the PlantationStaff class.</summary>
    public class LegacyPlantThornBall : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 300;
            Projectile.minion = true;
            Projectile.aiStyle = ProjAIStyleID.GroundProjectile;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            if (Main.rand.NextBool(12))
            {
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 44, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.velocity.X = -oldVelocity.X * 1.001f;
            }
            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                Projectile.velocity.Y = -oldVelocity.Y * 1.001f;
            }
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 180);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 180);
        }
    }

    /// <summary>Spore Cloud, as in the 2022 version of the PlantationStaff class.</summary>
    public class LegacyPlantSporeCloud : ModProjectile
    {
        private int counter = 0;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.alpha = 60;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Projectile.velocity.X *= 0.985f;
            Projectile.velocity.Y *= 0.985f;
            Projectile.rotation += Projectile.direction * 0.05f;

            if (counter % 5 == 0)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 107, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);

            counter++;
            if (counter > 300)
                Projectile.alpha += 5;
            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            if (Projectile.ai[0] == 1f)
                tex = ModContent.Request<Texture2D>("CalamityFandom/Content/Legacy/Projectiles/Summon/LegacyPlantSporeCloud2").Value;
            if (Projectile.ai[0] == 2f)
                tex = ModContent.Request<Texture2D>("CalamityFandom/Content/Legacy/Projectiles/Summon/LegacyPlantSporeCloud3").Value;

            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 180);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 180);
        }
    }

    /// <summary>Tentacle, as in the 2022 version of the PlantationStaff class.</summary>
    public class LegacyPlantTentacle : ModProjectile
    {
        private int counter = 0;
        private float desiredDistance = 150f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 24;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft *= 5;
            Projectile.minion = true;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 12;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.ai[1] < 0 || Projectile.ai[1] >= Main.maxProjectiles)
            {
                Projectile.Kill();
                return;
            }
            // If something has gone wrong with either the tentacle or the host plant, destroy the proj.
            Projectile hostPlant = Main.projectile[(int)Projectile.ai[1]];
            if (Projectile.type != ModContent.ProjectileType<LegacyPlantTentacle>() || !hostPlant.active || hostPlant.type != ModContent.ProjectileType<LegacyPlantSummon>())
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.frameCounter++ % 6 == 0)
            {
                Projectile.frame++;
            }
            if (Projectile.frame >= Main.projFrames[Projectile.type])
            {
                Projectile.frame = 0;
            }

            Projectile.timeLeft = 2;

            Projectile.rotation = (Projectile.Center - hostPlant.Center).ToRotation() + MathHelper.Pi;

            Projectile.MinionAntiClump(1f);

            counter++;
            if (counter % 30 == 0) //changes every half second
            {
                desiredDistance = Main.rand.NextFloat(175f, 225f);
            }
            Vector2 targetPos = hostPlant.Center - Projectile.Center;
            float targetDist = targetPos.Length();
            targetPos.Normalize();
            if (targetDist > desiredDistance)
            {
                float speedMult = 10f;
                speedMult += (targetDist - desiredDistance) * 0.2f; //+0.2f for every 1f away from the desired distance
                targetPos *= speedMult;
                Projectile.velocity = (Projectile.velocity * 40f + targetPos) / 41f;
            }
            else
            {
                float reverseSpeedMult = 5f;
                targetPos *= -reverseSpeedMult;
                Projectile.velocity = (Projectile.velocity * 40f + targetPos) / 41f;
            }

            if (targetDist > 2000f)
            {
                Projectile.position.X = hostPlant.Center.X - (float)(Projectile.width / 2);
                Projectile.position.Y = hostPlant.Center.Y - (float)(Projectile.height / 2);
                Projectile.netUpdate = true;
            }

            if (Projectile.ai[0] >= 3f)
            {
                if (hostPlant.Center.X - Projectile.Center.X > 0)
                {
                    Projectile.velocity.X += 0.05f;
                }
            }
            else
            {
                if (hostPlant.Center.X - Projectile.Center.X < 0)
                {
                    Projectile.velocity.X -= 0.05f;
                }
            }

            if (Projectile.ai[0] % 2f == 0f)
            {
                if (hostPlant.Center.Y - Projectile.Center.Y > 0)
                {
                    Projectile.velocity.Y += 0.05f;
                }
            }
            else
            {
                if (hostPlant.Center.Y - Projectile.Center.Y < 0)
                {
                    Projectile.velocity.Y -= 0.05f;
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 107);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[1] < 0 || Projectile.ai[1] >= Main.maxProjectiles)
            {
                return false;
            }

            // If something has gone wrong with either the tentacle or the host plant, return.
            Projectile hostPlant = Main.projectile[(int)Projectile.ai[1]];
            if (Projectile.type != ModContent.ProjectileType<LegacyPlantTentacle>() || !hostPlant.active || hostPlant.type != ModContent.ProjectileType<LegacyPlantSummon>())
            {
                return false;
            }

            Vector2 source = hostPlant.Center;
            Texture2D chain = ModContent.Request<Texture2D>("CalamityFandom/Content/Legacy/Projectiles/Summon/LegacyPlantationChain").Value;
            Vector2 goal = Projectile.Center;
            Rectangle? sourceRectangle = null;
            float textureHeight = (float)chain.Height;
            Vector2 drawVector = source - goal;
            float rotation = (float)Math.Atan2((double)drawVector.Y, (double)drawVector.X) - MathHelper.PiOver2;
            bool shouldDraw = true;
            if (float.IsNaN(goal.X) && float.IsNaN(goal.Y))
            {
                shouldDraw = false;
            }
            if (float.IsNaN(drawVector.X) && float.IsNaN(drawVector.Y))
            {
                shouldDraw = false;
            }
            while (shouldDraw)
            {
                if (drawVector.Length() < textureHeight + 1f)
                {
                    shouldDraw = false;
                }
                else
                {
                    Vector2 value2 = drawVector;
                    value2.Normalize();
                    goal += value2 * textureHeight;
                    drawVector = source - goal;
                    Color color = Lighting.GetColor((int)goal.X / 16, (int)(goal.Y / 16f));
                    Main.EntitySpriteDraw(chain, goal - Main.screenPosition, sourceRectangle, color, rotation, chain.Size() / 2f, 1f, SpriteEffects.None, 0);
                }
            }
            return true;
        }

        //It draws the host plant in here in order to have it draw over the tentacles
        public override void PostDraw(Color lightColor)
        {
            //Only 1 tentacle needs to draw this, the last one spawned because it's latest in the projectile array.
            if (Projectile.ai[0] < 5)
            {
                return;
            }

            if (Projectile.ai[1] < 0 || Projectile.ai[1] >= Main.maxProjectiles)
            {
                return;
            }

            // If something has gone wrong with either the tentacle or the host plant, return.
            Projectile hostPlant = Main.projectile[(int)Projectile.ai[1]];
            if (Projectile.type != ModContent.ProjectileType<LegacyPlantTentacle>() || !hostPlant.active || hostPlant.type != ModContent.ProjectileType<LegacyPlantSummon>())
            {
                return;
            }

            Texture2D texture = TextureAssets.Projectile[hostPlant.type].Value;
            int height = texture.Height / Main.projFrames[hostPlant.type];
            int frameHeight = height * hostPlant.frame;
            SpriteEffects spriteEffects = SpriteEffects.None;
            if (hostPlant.spriteDirection == -1)
                spriteEffects = SpriteEffects.FlipHorizontally;
            Color color = Lighting.GetColor((int)hostPlant.Center.X / 16, (int)(hostPlant.Center.Y / 16f));

            Main.EntitySpriteDraw(texture, hostPlant.Center - Main.screenPosition + new Vector2(0f, hostPlant.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(new Rectangle(0, frameHeight, texture.Width, height)), color, hostPlant.rotation, new Vector2((float)texture.Width / 2f, (float)height / 2f), hostPlant.scale, spriteEffects, 0);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 300);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 300);
        }
    }

    /// <summary>Saros Aura, as in the 2022 version of the SarosPossession class.</summary>
    public class LegacySarosAura : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float AllocatedSlots => ref Projectile.ai[0];
        public ref float GeneralTimer => ref Projectile.ai[1];

        public const float TargetCheckDistance = 1600f;
        public const int RadiantOrbAppearRateLowerBound = 7;
        public const int RadiantOrbDamageUpperBound = 10000;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 66;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 1f;
            Projectile.timeLeft = 90000;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            // Emit some light.
            Lighting.AddLight(Projectile.Center, Vector3.One * 1.2f);

            // Ensure that the projectile using this AI is the correct projectile and that the owner has the appropriate buffs.
            if (!LegacyMinions.Stay<LegacySarosAuraBuff>(Projectile))
                return;

            // Store the allocated slots in the minionSlots field so that the amount of slots the projectile is holding
            // is always correct.
            Projectile.minionSlots = Projectile.ai[0];

            // Stay near the target and spin around.
            Projectile.Center = Owner.Center - Vector2.UnitY * 16f;
            Projectile.rotation += MathHelper.ToRadians(AllocatedSlots * 0.85f + 3f);

            float damageMultiplier = (float)Math.Log(AllocatedSlots, 3D) + 1f;

            int radiantOrbDamage = (int)(Projectile.damage * damageMultiplier);
            int radiantOrbOriginalDamage = (int)(Projectile.originalDamage * damageMultiplier);
            int radiantOrbAppearRate = (int)(130 * Math.Pow(0.9, AllocatedSlots));

            // Hard-cap the orb appear rate and damage.
            // The latter is basically impossible to reach now due to rebalancing, but it shall remain for the time being.
            if (radiantOrbAppearRate < RadiantOrbAppearRateLowerBound)
                radiantOrbAppearRate = RadiantOrbAppearRateLowerBound;

            if (radiantOrbDamage > RadiantOrbDamageUpperBound)
                radiantOrbDamage = RadiantOrbDamageUpperBound;

            // Attack nearby targets.
            GeneralTimer++;
            NPC potentialTarget = Projectile.Center.MinionHoming(TargetCheckDistance, Owner);
            if (potentialTarget != null && Main.myPlayer == Projectile.owner)
                AttackTarget(potentialTarget, radiantOrbAppearRate, radiantOrbDamage, radiantOrbOriginalDamage);
        }

        public void AttackTarget(NPC target, int radiantOrbAppearRate, int radiantOrbDamage, int radiantOrbOriginalDamage)
        {
            if (GeneralTimer % 35f == 34f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float angle = MathHelper.Lerp(-MathHelper.ToRadians(20f), MathHelper.ToRadians(20f), i / 2f);
                    Vector2 fireVelocity = Projectile.SafeDirectionTo(target.Center).RotatedBy(angle) * 15f;
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, fireVelocity, ModContent.ProjectileType<LegacySarosSunfire>(), radiantOrbDamage / 2, Projectile.knockBack, Projectile.owner);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = radiantOrbOriginalDamage / 2;
                }
            }

            if (GeneralTimer % radiantOrbAppearRate == radiantOrbAppearRate - 1)
            {
                Vector2 spawnPosition = Projectile.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(100f, 360f);
                Vector2 bootlegRadianceOrbVelocity = Projectile.SafeDirectionTo(target.Center) * 2f;
                int p2 = Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawnPosition, bootlegRadianceOrbVelocity, ModContent.ProjectileType<LegacySarosMicrosun>(), radiantOrbDamage, Projectile.knockBack * 4f, Projectile.owner);
                if (Main.projectile.IndexInRange(p2))
                    Main.projectile[p2].originalDamage = radiantOrbOriginalDamage;
                for (int i = 0; i < 3; i++)
                {
                    float angle = MathHelper.Lerp(-MathHelper.ToRadians(30f), MathHelper.ToRadians(30f), i / 3f);
                    Vector2 fireVelocity = Projectile.SafeDirectionTo(target.Center).RotatedBy(angle) * 19f;
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, fireVelocity, ModContent.ProjectileType<LegacySarosSunfire>(), radiantOrbDamage / 2, Projectile.knockBack, Projectile.owner);
                    if (Main.projectile.IndexInRange(p))
                        Main.projectile[p].originalDamage = radiantOrbOriginalDamage / 2;
                }
            }
        }

        public override bool? CanDamage() => false;

        public override void PostDraw(Color lightColor)
        {
            Texture2D currentTexture = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(currentTexture,
                Projectile.Center - Main.screenPosition,
                null,
                lightColor,
                Projectile.rotation + MathHelper.PiOver2,
                currentTexture.Size() / 2f,
                1f,
                SpriteEffects.None,
                0);
        }
    }

    /// <summary>Saros Sunfire, as in the 2022 version of the SarosPossession class.</summary>
    public class LegacySarosSunfire : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.light = 1f;
            Projectile.timeLeft = 300;
            Projectile.minion = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Dust dust = Dust.NewDustPerfect(Projectile.Center, 244);
            dust.velocity = Vector2.One.RotatedByRandom(MathHelper.TwoPi);
            dust.noGravity = true;
            NPC potentialTarget = Projectile.Center.MinionHoming(1750f, player);
            if (potentialTarget != null)
                Projectile.velocity = (Projectile.velocity * 19f + Projectile.SafeDirectionTo(potentialTarget.Center) * 20f) / 20f;
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(60);
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.damage /= 3;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 20; i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, 244);
                dust.velocity = Vector2.One.RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(2f, 6f);
                dust.noGravity = true;
            }
        }
    }

    /// <summary>Saros Microsun, as in the 2022 version of the SarosPossession class.</summary>
    public class LegacySarosMicrosun : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Summon/SarosMicrosun";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 64;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            if (Projectile.alpha > 0)
            {
                Projectile.alpha -= 9;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
            }
            Player player = Main.player[Projectile.owner];
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 8)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= Main.projFrames[Projectile.type])
            {
                Projectile.frame = 0;
            }
            if (Projectile.ai[0]++ < 30f)
            {
                Projectile.velocity *= 1.01f;
            }
            else
            {
                NPC potentialTarget = Projectile.Center.MinionHoming(2000f, player);
                if (potentialTarget != null)
                    Projectile.velocity = (Projectile.velocity * 7f + Projectile.SafeDirectionTo(potentialTarget.Center) * 19f) / 8f;
            }
        }
    }

    /// <summary>Sirius, as in the 2022 version of the Sirius class.</summary>
    public class LegacySiriusMinion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 48;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 1f;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft *= 5;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!LegacyMinions.Stay<LegacySiriusMinionBuff>(Projectile))
                return;

            Projectile.minionSlots = Projectile.ai[0];
            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 1f);

            Projectile.Center = player.Center + Vector2.UnitY * (player.gfxOffY - 60f);
            if (player.gravDir == -1f)
            {
                Projectile.position.Y += 120f;
                Projectile.rotation = MathHelper.Pi;
            }
            else
            {
                Projectile.rotation = 0f;
            }
            Projectile.position.X = (int)Projectile.position.X;
            Projectile.position.Y = (int)Projectile.position.Y;

            float scalar = (float)Main.mouseTextColor / 200f - 0.35f;
            scalar *= 0.2f;
            Projectile.scale = scalar + 0.95f;

            if (Projectile.localAI[0] == 0f)
            {
                int dustAmt = 50;
                for (int d = 0; d < dustAmt; d++)
                {
                    int sirius = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y + 16f), Projectile.width, Projectile.height - 16, 20, 0f, 0f, 0, default, 1f);
                    Main.dust[sirius].velocity *= 2f;
                    Main.dust[sirius].scale *= 1.15f;
                }
                Projectile.localAI[0] += 1f;
            }

            if (Projectile.owner == Main.myPlayer)
            {
                if (Projectile.ai[1] != 0f)
                {
                    Projectile.ai[1] -= 1f;
                    return;
                }
                Vector2 targetVec = Projectile.position;
                float maxDistance = 7000f;
                bool hasTarget = false;
                if (player.HasMinionAttackTargetNPC)
                {
                    NPC npc = Main.npc[player.MinionAttackTargetNPC];
                    if (npc.CanBeChasedBy(Projectile, false))
                    {
                        float extraDistance = (npc.width / 2) + (npc.height / 2);

                        if (Vector2.Distance(npc.Center, Projectile.Center) < (maxDistance + extraDistance))
                        {
                            targetVec = npc.Center;
                            hasTarget = true;
                        }
                    }
                }
                if (!hasTarget)
                {
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC npc = Main.npc[i];
                        if (npc.CanBeChasedBy(Projectile, false))
                        {
                            float extraDistance = (npc.width / 2) + (npc.height / 2);

                            if (Vector2.Distance(npc.Center, Projectile.Center) < (maxDistance + extraDistance))
                            {
                                targetVec = npc.Center;
                                hasTarget = true;
                            }
                        }
                    }
                }
                if (hasTarget)
                {
                    float projSpeed = 15f;
                    Vector2 source = new Vector2(Projectile.Center.X - 4f, Projectile.Center.Y);
                    Vector2 velocity = targetVec - Projectile.Center;
                    float targetDist = velocity.Length();
                    targetDist = projSpeed / targetDist;
                    velocity.X *= targetDist;
                    velocity.Y *= targetDist;
                    float damageMult = ((float)Math.Log(Projectile.ai[0], MathHelper.E)) + 1f;
                    int beam = Projectile.NewProjectile(Projectile.GetSource_FromThis(), source, velocity, ModContent.ProjectileType<LegacySiriusBeam>(), (int)(Projectile.damage * damageMult), Projectile.knockBack, Projectile.owner);
                    if (Main.projectile.IndexInRange(beam))
                        Main.projectile[beam].originalDamage = (int)(Projectile.originalDamage * damageMult);
                    Main.projectile[beam].penetrate = (int)Projectile.ai[0];
                    Projectile.ai[1] = 30f;
                }
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, 200);

        public override bool? CanDamage() => false;
    }

    /// <summary>Beam, as in the 2022 version of the Sirius class.</summary>
    public class LegacySiriusBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.extraUpdates = 220;
            Projectile.timeLeft = 1000;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 110;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] > 3f)
            {
                for (int num447 = 0; num447 < 4; num447++)
                {
                    Vector2 vector33 = Projectile.position;
                    vector33 -= Projectile.velocity * ((float)num447 * 0.25f);
                    Projectile.alpha = 255;
                    int num448 = Dust.NewDust(vector33, 1, 1, 20, 0f, 0f, 0, default, 1f);
                    Main.dust[num448].position = vector33;
                    Main.dust[num448].scale = (float)Main.rand.Next(70, 110) * 0.013f;
                    Main.dust[num448].velocity *= 0.2f;
                    Main.dust[num448].noGravity = true;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Nightwither>(), 180);
            float x4 = Main.rgbToHsl(new Color(103, 203, Main.DiscoB)).X;
            int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacySiriusExplosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner, x4, Projectile.whoAmI);
            if (Main.projectile.IndexInRange(p))
                Main.projectile[p].originalDamage = Projectile.originalDamage;
        }
    }

    /// <summary>Explosion, as in the 2022 version of the Sirius class.</summary>
    public class LegacySiriusExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/StarProj";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.alpha = 255;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 900;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Color newColor2 = Main.hslToRgb(0.5f, 1f, Projectile.ai[0]);
            int num978 = (int)Projectile.ai[1];
            if (num978 < 0 || num978 >= 1000 || (!Main.projectile[num978].active))
            {
                Projectile.ai[1] = -1f;
            }
            else
            {
                DelegateMethods.v3_1 = newColor2.ToVector3() * 0.5f;
                Utils.PlotTileLine(Projectile.Center, Main.projectile[num978].Center, 8f, DelegateMethods.CastLight);
            }
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = Main.rand.NextFloat() * 0.8f + 0.8f;
                Projectile.direction = (Main.rand.Next(2) > 0) ? 1 : -1;
            }
            Projectile.rotation = Projectile.localAI[1] / 40f * 6.28318548f * (float)Projectile.direction;
            if (Projectile.alpha > 0)
            {
                Projectile.alpha -= 8;
            }
            if (Projectile.alpha < 0)
            {
                Projectile.alpha = 0;
            }
            if (Projectile.alpha == 0)
            {
                Lighting.AddLight(Projectile.Center, newColor2.ToVector3() * 0.5f);
            }
            int num3;
            for (int num979 = 0; num979 < 2; num979 = num3 + 1)
            {
                if (Main.rand.NextBool(10))
                {
                    Vector2 value55 = Vector2.UnitY.RotatedBy((double)((float)num979 * 3.14159274f), default).RotatedBy((double)Projectile.rotation, default);
                    Dust dust24 = Main.dust[Dust.NewDust(Projectile.Center, 0, 0, 267, 0f, 0f, 225, newColor2, 1.5f)];
                    dust24.noGravity = true;
                    dust24.noLight = true;
                    dust24.scale = Projectile.Opacity * Projectile.localAI[0];
                    dust24.position = Projectile.Center;
                    dust24.velocity = value55 * 2.5f;
                }
                num3 = num979;
            }
            for (int num980 = 0; num980 < 2; num980 = num3 + 1)
            {
                if (Main.rand.NextBool(10))
                {
                    Vector2 value56 = Vector2.UnitY.RotatedBy((double)((float)num980 * 3.14159274f), default);
                    Dust dust25 = Main.dust[Dust.NewDust(Projectile.Center, 0, 0, 267, 0f, 0f, 225, newColor2, 1.5f)];
                    dust25.noGravity = true;
                    dust25.noLight = true;
                    dust25.scale = Projectile.Opacity * Projectile.localAI[0];
                    dust25.position = Projectile.Center;
                    dust25.velocity = value56 * 2.5f;
                }
                num3 = num980;
            }
            if (Main.rand.NextBool(10))
            {
                float scaleFactor13 = 1f + Main.rand.NextFloat() * 2f;
                float fadeIn = 1f + Main.rand.NextFloat();
                float num981 = 1f + Main.rand.NextFloat();
                Vector2 vector136 = Utils.RandomVector2(Main.rand, -1f, 1f);
                if (vector136 != Vector2.Zero)
                {
                    vector136.Normalize();
                }
                vector136 *= 20f + Main.rand.NextFloat() * 100f;
                Vector2 vector137 = Projectile.Center + vector136;
                Point point3 = vector137.ToTileCoordinates();
                bool flag52 = true;
                if (!WorldGen.InWorld(point3.X, point3.Y, 0))
                {
                    flag52 = false;
                }
                if (flag52 && WorldGen.SolidTile(point3.X, point3.Y))
                {
                    flag52 = false;
                }
                if (flag52)
                {
                    Dust dust26 = Main.dust[Dust.NewDust(vector137, 0, 0, 267, 0f, 0f, 127, newColor2, 1f)];
                    dust26.noGravity = true;
                    dust26.position = vector137;
                    dust26.velocity = -Vector2.UnitY * scaleFactor13 * (Main.rand.NextFloat() * 0.9f + 1.6f);
                    dust26.fadeIn = fadeIn;
                    dust26.scale = num981;
                    dust26.noLight = true;
                    Dust dust27 = Dust.CloneDust(dust26);
                    Dust dust = dust27;
                    dust.scale *= 0.65f;
                    dust = dust27;
                    dust.fadeIn *= 0.65f;
                    dust27.color = new Color(255, 255, 255, 255);
                }
            }
            Projectile.scale = Projectile.Opacity / 2f * Projectile.localAI[0];
            Projectile.velocity = Vector2.Zero;
            Projectile.localAI[1] += 1f;
            if (Projectile.localAI[1] >= 60f)
            {
                Projectile.Kill();
                return;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color color25 = Lighting.GetColor((int)((double)Projectile.position.X + (double)Projectile.width * 0.5) / 16, (int)(((double)Projectile.position.Y + (double)Projectile.height * 0.5) / 16.0));
            Vector2 vector59 = Projectile.position + new Vector2((float)Projectile.width, (float)Projectile.height) / 2f + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition;
            Texture2D texture2D34 = ModContent.Request<Texture2D>(Texture).Value;
            Rectangle rectangle17 = texture2D34.Frame(1, Main.projFrames[Projectile.type], 0, Projectile.frame);
            Color alpha5 = Projectile.GetAlpha(color25);
            Vector2 origin11 = rectangle17.Size() / 2f;
            Color color60 = Main.hslToRgb(0.5f, 1f, Projectile.ai[0]).MultiplyRGBA(new Color(255, 255, 255, 0));
            Main.EntitySpriteDraw(texture2D34, vector59, new Microsoft.Xna.Framework.Rectangle?(rectangle17), color60, Projectile.rotation, origin11, Projectile.scale * 2f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture2D34, vector59, new Microsoft.Xna.Framework.Rectangle?(rectangle17), color60, 0f, origin11, Projectile.scale * 2f, SpriteEffects.None, 0);
            if (Projectile.ai[1] != -1f && Projectile.Opacity > 0.3f)
            {
                Vector2 vector61 = Main.projectile[(int)Projectile.ai[1]].Center - Projectile.Center;
                Vector2 vector62 = new Vector2(1f, vector61.Length() / (float)texture2D34.Height);
                float rotation27 = vector61.ToRotation() + 1.57079637f;
                float num279 = MathHelper.Distance(30f, Projectile.localAI[1]) / 20f;
                num279 = MathHelper.Clamp(num279, 0f, 1f);
                if (num279 > 0f)
                {
                    Main.EntitySpriteDraw(texture2D34, vector59 + vector61 / 2f, new Microsoft.Xna.Framework.Rectangle?(rectangle17), color60 * num279, rotation27, origin11, vector62, SpriteEffects.None, 0);
                    Main.EntitySpriteDraw(texture2D34, vector59 + vector61 / 2f, new Microsoft.Xna.Framework.Rectangle?(rectangle17), alpha5 * num279, rotation27, origin11, vector62 / 2f, SpriteEffects.None, 0);
                }
            }
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            Vector2 spinningpoint = new Vector2(0f, -3f).RotatedByRandom(3.1415927410125732);
            float num69 = (float)Main.rand.Next(7, 13);
            Vector2 value5 = new Vector2(2.1f, 2f);
            Color newColor = Main.hslToRgb(0.5f, 1f, Projectile.ai[0]);
            newColor.A = 255;
            float num72;
            for (float num70 = 0f; num70 < num69; num70 = num72 + 1f)
            {
                int num71 = Dust.NewDust(Projectile.Center, 0, 0, 267, 0f, 0f, 0, newColor, 1f);
                Main.dust[num71].position = Projectile.Center;
                Main.dust[num71].velocity = spinningpoint.RotatedBy((double)(6.28318548f * num70 / num69), default) * value5 * (0.8f + Main.rand.NextFloat() * 0.4f);
                Main.dust[num71].noGravity = true;
                Main.dust[num71].scale = 2f;
                Main.dust[num71].fadeIn = Main.rand.NextFloat() * 2f;
                Dust dust11 = Dust.CloneDust(num71);
                Dust dust = dust11;
                dust.scale /= 2f;
                dust = dust11;
                dust.fadeIn /= 2f;
                dust11.color = new Color(255, 255, 255, 255);
                num72 = num70;
            }
            for (float num73 = 0f; num73 < num69; num73 = num72 + 1f)
            {
                int num74 = Dust.NewDust(Projectile.Center, 0, 0, 267, 0f, 0f, 0, newColor, 1f);
                Main.dust[num74].position = Projectile.Center;
                Main.dust[num74].velocity = spinningpoint.RotatedBy((double)(6.28318548f * num73 / num69), default) * value5 * (0.8f + Main.rand.NextFloat() * 0.4f);
                Dust dust = Main.dust[num74];
                dust.velocity *= Main.rand.NextFloat() * 0.8f;
                Main.dust[num74].noGravity = true;
                Main.dust[num74].scale = Main.rand.NextFloat() * 1f;
                Main.dust[num74].fadeIn = Main.rand.NextFloat() * 2f;
                Dust dust12 = Dust.CloneDust(num74);
                dust = dust12;
                dust.scale /= 2f;
                dust = dust12;
                dust.fadeIn /= 2f;
                dust12.color = new Color(255, 255, 255, 255);
                num72 = num73;
            }
            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.friendly = true;
                int width = Projectile.width;
                int height2 = Projectile.height;
                int num75 = Projectile.penetrate;
                Projectile.position = Projectile.Center;
                Projectile.width = Projectile.height = 60;
                Projectile.Center = Projectile.position;
                Projectile.penetrate = -1;
                Projectile.maxPenetrate = -1;
                Projectile.usesLocalNPCImmunity = true;
                Projectile.localNPCHitCooldown = 10;
                Projectile.Damage();
                Projectile.penetrate = num75;
                Projectile.position = Projectile.Center;
                Projectile.width = width;
                Projectile.height = height2;
                Projectile.Center = Projectile.position;
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255 - Projectile.alpha, 255 - Projectile.alpha, 255 - Projectile.alpha, 0);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Nightwither>(), 180);
        }
    }

    /// <summary>Squirrel Squire, as in the 2022 version of the SquirrelSquireStaff class.</summary>
    public class LegacySquirrelSquireMinion : ModProjectile
    {
        public ref float AttackTimer => ref Projectile.ai[1];
        public bool Attacking
        {
            get => Projectile.localAI[1] == 1f;
            set => Projectile.localAI[1] = value.ToInt();
        }
        public bool OnSolidGround
        {
            get
            {
                bool groundSolid = false;
                for (int i = (int)Projectile.Left.X / 16 - 1; i < (int)Projectile.Right.X / 16 + 1; i++)
                {
                    bool bottomTileSolid = CalamityUtils.ParanoidTileRetrieval(i, (int)Projectile.Bottom.Y / 16).IsTileSolidGround();
                    bool firstTileDownSolid = CalamityUtils.ParanoidTileRetrieval(i, (int)Projectile.Bottom.Y / 16 + 1).IsTileSolidGround();
                    bool secondTileDownSolid = CalamityUtils.ParanoidTileRetrieval(i, (int)Projectile.Bottom.Y / 16 + 2).IsTileSolidGround();
                    groundSolid |= bottomTileSolid || firstTileDownSolid || secondTileDownSolid;
                }
                return groundSolid;
            }
        }
        public Player Owner => Main.player[Projectile.owner];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            Main.projFrames[Projectile.type] = 16;
        }

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 64;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.minion = true;
            Projectile.sentry = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                DoInitializationEffects();
                Projectile.localAI[0] = 1f;
            }

            Projectile.velocity.Y = MathHelper.Clamp(Projectile.velocity.Y + 0.004f, -12f, 12f);
            Projectile.frameCounter++;

            Attacking = false;
            NPC potentialTarget = Projectile.Center.MinionHoming(800f, Owner, false);
            if (potentialTarget is null)
            {
                if (OnSolidGround)
                {
                    if (Projectile.frameCounter > 3)
                    {
                        Projectile.frame++;
                        Projectile.frameCounter = 0;
                    }
                    if (Projectile.frame > 3)
                    {
                        Projectile.frame = 0;
                    }
                }
                else
                {
                    if (Projectile.frameCounter > 5)
                    {
                        Projectile.frame++;
                        Projectile.frameCounter = 0;
                    }
                    if (Projectile.frame < 8 || Projectile.frame > 11)
                    {
                        Projectile.frame = 9;
                    }
                }
            }
            else
            {
                Attacking = true;
                AttackTarget(potentialTarget);
            }

            Projectile.rotation = 0f;
            Projectile.tileCollide = true;
            Projectile.StickToTiles();
        }

        public void DoInitializationEffects()
        {
            int dustQuantity = 36;
            for (int d = 0; d < dustQuantity; d++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, 7);
                dust.scale = 1.4f;
                dust.velocity = (MathHelper.TwoPi * d / dustQuantity).ToRotationVector2() * 4f;
                dust.noGravity = true;
                dust.noLight = true;
            }
        }

        public void AttackTarget(NPC target)
        {
            AttackTimer++;

            // Pelt the target with acorns.
            if (!OnSolidGround)
                Projectile.frame = 12 + (int)(AttackTimer / 6.4) % 4;
            else
            {
                Projectile.velocity.Y = MathHelper.Clamp(Projectile.velocity.Y + 0.2f, -12f, 12f);
                Projectile.frame = 4 + (int)(AttackTimer / 6.4) % 4;
            }
            if (Main.myPlayer == Projectile.owner && AttackTimer % 30f == 27f)
            {
                Projectile.spriteDirection = (target.Center.X > Projectile.Center.X).ToDirectionInt();
                Vector2 acornSpawnPosition = Projectile.Center + new Vector2(Projectile.spriteDirection * 6f, 10f);
                float acornShootSpeed = MathHelper.Lerp(15f, 32f, Projectile.Distance(target.Center) / 800f);
                Vector2 acornShootVelocity = CalamityUtils.GetProjectilePhysicsFiringVelocity(acornSpawnPosition, target.Top + target.velocity * 25f, LegacySquirrelSquireAcorn.Gravity, acornShootSpeed);

                if (Projectile.WithinRange(target.Center, 200f))
                    acornShootVelocity = (target.Center - acornSpawnPosition).SafeNormalize(-Vector2.UnitY) * acornShootSpeed;

                int acorn = Projectile.NewProjectile(Projectile.GetSource_FromThis(), acornSpawnPosition, acornShootVelocity, ModContent.ProjectileType<LegacySquirrelSquireAcorn>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                if (Main.projectile.IndexInRange(acorn))
                    Main.projectile[acorn].originalDamage = Projectile.originalDamage;
            }
        }

        public override bool? CanDamage() => false;

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override void OnKill(int timeLeft)
        {
            if (Main.netMode != NetmodeID.Server)
            {
                int index = Gore.NewGore(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, Main.rand.Next(61, 64), Projectile.scale);
                Main.gore[index].velocity *= 0.1f;
            }
        }
    }

    /// <summary>Acorn, as in the 2022 version of the SquirrelSquireStaff class.</summary>
    public class LegacySquirrelSquireAcorn : ModProjectile
    {
        public const float Gravity = 0.5f;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.SentryShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 180;
            Projectile.MaxUpdates = 2;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Projectile.velocity.Y += Gravity;
            Projectile.rotation += (Projectile.velocity.X > 0f).ToDirectionInt() * 0.3f;
        }

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 5; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 7, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }
    }

    /// <summary>Solar Pixie, as in the 2022 version of the SunSpiritStaff class.</summary>
    public class LegacySolarPixie : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 1f;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft *= 5;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!LegacyMinions.Stay<LegacySolarPixieBuff>(Projectile))
                return;
            Projectile.Center = player.Center + Vector2.UnitY * (player.gfxOffY - 60f);
            if (player.gravDir == -1f)
            {
                Projectile.position.Y += 120f;
                Projectile.rotation = MathHelper.Pi;
            }
            else
            {
                Projectile.rotation = 0f;
            }
            Projectile.position.X = (int)Projectile.position.X;
            Projectile.position.Y = (int)Projectile.position.Y;
            float sizeScale = (float)Main.mouseTextColor / 200f - 0.35f;
            sizeScale *= 0.2f;
            Projectile.scale = sizeScale + 0.95f;
            Lighting.AddLight(Projectile.Center, (255 - Projectile.alpha) * 0.25f / 255f, (255 - Projectile.alpha) * 0.25f / 255f, (255 - Projectile.alpha) * 0f / 255f);
            if (Projectile.localAI[0] == 0f)
            {
                int dustAmt = 25;
                for (int d = 0; d < dustAmt; d++)
                {
                    int fire = Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y + 16f), Projectile.width, Projectile.height - 16, 244, 0f, 0f, 0, default, 1f);
                    Main.dust[fire].velocity *= 2f;
                    Main.dust[fire].scale *= 1.15f;
                }
                Projectile.localAI[0] += 1f;
            }
            if (Projectile.owner == Main.myPlayer)
            {
                if (Projectile.ai[0] != 0f)
                {
                    Projectile.ai[0] -= 1f;
                    return;
                }
                Vector2 targetPos = Projectile.position;
                float maxDistance = 700f;
                bool foundTarget = false;
                if (player.HasMinionAttackTargetNPC)
                {
                    NPC npc = Main.npc[player.MinionAttackTargetNPC];
                    if (npc.CanBeChasedBy(Projectile, false))
                    {
                        float npcDist = Vector2.Distance(Projectile.Center, npc.Center);
                        if (npcDist < maxDistance && Collision.CanHit(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height))
                        {
                            targetPos = npc.Center;
                            foundTarget = true;
                        }
                    }
                }
                if (!foundTarget)
                {
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC npc = Main.npc[i];
                        if (npc.CanBeChasedBy(Projectile, false))
                        {
                            float npcDist = Vector2.Distance(Projectile.Center, npc.Center);
                            if (npcDist < maxDistance && Collision.CanHit(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height))
                            {
                                maxDistance = npcDist;
                                targetPos = npc.Center;
                                foundTarget = true;
                            }
                        }
                    }
                }
                if (foundTarget)
                {
                    float shootSpeed = 30f;
                    Vector2 source = Projectile.Center;
                    Vector2 velocity = targetPos - source;
                    velocity.Normalize();
                    velocity *= shootSpeed;
                    int beam = Projectile.NewProjectile(Projectile.GetSource_FromThis(), source, velocity, ProjectileID.HeatRay, Projectile.damage, Projectile.knockBack, Projectile.owner);
                    if (beam.WithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[beam].DamageType = DamageClass.Summon;
                        Main.projectile[beam].originalDamage = Projectile.originalDamage;
                    }
                    Projectile.ai[0] = 50f;
                }
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, 200);

        public override bool? CanDamage() => false;
    }

    /// <summary>Concentrated Void Aura, as in the 2022 version of the VoidConcentrationStaff class.</summary>
    public class LegacyVoidConcentrationAura : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        public int timer = 0;

        public override void SetDefaults()
        {
            Projectile.width = 46;
            Projectile.height = 80;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 3f;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;

            Projectile.tileCollide = false;
            Projectile.timeLeft *= 5;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(timer);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            timer = reader.ReadInt32();
        }

        public override bool? CanCutTiles()
        {
            return true;
        }

        public void HandleRightClick()
        {
            Vector2 velocity = Main.MouseWorld - Main.player[Projectile.owner].Center;
            velocity.Normalize();
            velocity *= 2f;
            int blackHole = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Main.player[Projectile.owner].Center, velocity, ModContent.ProjectileType<LegacyVoidConcentrationBlackhole>(), (int)(Projectile.damage * 5f), 0f, Projectile.owner);
            Main.projectile[blackHole].originalDamage = Projectile.originalDamage * 5;

            Projectile.Kill();
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!LegacyMinions.Stay<LegacyVoidConcentrationAuraBuff>(Projectile))
                return;
            Projectile.Center = owner.Center;
            if (owner.whoAmI == Main.myPlayer && owner.ownedProjectileCounts[Projectile.type] <= 25 && timer > 0 && timer % 4 == 0)
            {
                NPC target = CalamityUtils.MinionHoming(Projectile.Center, 1800f, owner);
                if (target != null)
                {
                    Vector2 correctedVelocity = target.Center - owner.Center;
                    correctedVelocity.Normalize();
                    correctedVelocity *= 3f;
                    int perturbificator9000 = Main.rand.Next(-1, 2);
                    Vector2 perturbedspeed = new Vector2(correctedVelocity.X + perturbificator9000, correctedVelocity.Y + perturbificator9000).RotatedBy(MathHelper.ToRadians(Main.rand.Next(1, 3)));
                    int orb = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, perturbedspeed, ModContent.ProjectileType<LegacyVoidConcentrationOrb>(), (int)(Projectile.damage * 0.75f), 0f, owner.whoAmI);
                    Main.projectile[orb].originalDamage = (int)(Projectile.originalDamage * 0.75f);
                }
                timer = -1;
            }
            if (timer > 50 && timer % 4 == 0)
                return;
            timer++;
        }

        /// <summary>The aura that Calamity draws around its owner.</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            Texture2D aura = ModContent.Request<Texture2D>("CalamityMod/CalPlayer/DrawLayers/VoidConcentrationAura").Value;
            Rectangle frame = aura.Frame(1, 4, 0, (int)(Main.GameUpdateCount / 6 % 4));
            SpriteEffects flip = owner.direction != -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Main.EntitySpriteDraw(aura, owner.Center - Main.screenPosition + new Vector2(0f, owner.gfxOffY - 9f), frame, Color.White * 0.4f, 0f, frame.Size() / 2f, 1.75f, flip);
            return false;
        }
    }

    /// <summary>Black Hole, as in the 2022 version of the VoidConcentrationStaff class.</summary>
    public class LegacyVoidConcentrationBlackhole : ModProjectile
    {
        private int damage = 0;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(damage);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            damage = reader.ReadInt32();
        }

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 80; //32 base, 2.5x the normal (for hitbox purposes)
            Projectile.height = 85; //34 base, 2.5x the normal (for hitbox purposes)
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 1800;
            Projectile.penetrate = -1;

            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.scale = 0.01f;
            Projectile.DamageType = DamageClass.Summon;
        }

        private void ApplySucc(NPC npc)
        {
            float succStrength = 4f / Projectile.scale;
            succStrength *= Projectile.scale;
            Vector2 velocity = Projectile.Center - npc.Center;
            velocity *= 2f;
            velocity.SafeNormalize(Vector2.Zero);
            float num550 = 5f * Projectile.scale;
            Vector2 vector43 = new Vector2(npc.position.X + (float)npc.width * 0.5f, npc.position.Y + (float)npc.height * 0.5f);
            float num551 = Projectile.Center.X - vector43.X;
            float num552 = Projectile.Center.Y - vector43.Y;
            float num553 = (float)Math.Sqrt((double)(num551 * num551 + num552 * num552));
            if (num553 < 100f)
            {
                num550 = 28f; //14
            }
            num553 = num550 / num553;
            num551 *= num553;
            num552 *= num553;
            npc.velocity.X = (velocity.X * 15f + num551) / 16f;
            npc.velocity.Y = (velocity.Y * 15f + num552) / 16f;
            npc.velocity = (velocity / succStrength);
        }

        private void Death()
        {
            if (Projectile.scale >= 2.5f) //it's boom o' clock
            {
                Projectile.height *= 2;
                Projectile.width *= 2;
                Projectile.maxPenetrate = -1;
                Projectile.penetrate = -1;
                Projectile.usesLocalNPCImmunity = true;
                Projectile.localNPCHitCooldown = 10;
                Projectile.damage = damage;
                Projectile.Damage();
                Projectile.friendly = false;
                Projectile.Damage();
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int d = 0; d < 6; d++)
            {
                int shadow = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 100, new Color(0, 0, 0), 4f);
                Main.dust[shadow].velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[shadow].scale = 0.5f;
                    Main.dust[shadow].fadeIn = 1f + (float)Main.rand.Next(10) * 0.1f;
                }
            }
            for (int d = 0; d < 18; d++)
            {
                int shadow = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 100, new Color(0, 0, 0), 4f);
                Main.dust[shadow].noGravity = true;
                Main.dust[shadow].velocity *= 5f;
                shadow = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 100, new Color(0, 0, 0), 3f);
                Main.dust[shadow].velocity *= 2f;
            }
        }

        public override bool PreAI()
        {
            if (damage == 0)
            {
                damage = Projectile.damage;
                Projectile.damage = 0;
                Projectile.position = Main.player[Projectile.owner].position;
            }
            return true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
            int height = texture.Height / Main.projFrames[Projectile.type];
            int frameHeight = height * Projectile.frame;
            Rectangle rectangle = new Rectangle(0, frameHeight, texture.Width, height);
            Vector2 origin = new Vector2(texture.Width / 2f, height / 2f);
            Main.EntitySpriteDraw(texture, drawPos, new Microsoft.Xna.Framework.Rectangle?(rectangle), lightColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void AI()
        {
            Projectile.scale += 0.01f;
            if (Projectile.scale % 0.02f == 0)
            {
                Projectile.scale += 0.01f; //speeds up the projectile's growth to prevent it being too long
            }
            int radius = (int)(Projectile.scale * 100f); //0.01f; to a max of 2.5f; so radius of 1 to 250 by default
            if (Projectile.scale >= 2f)
                radius *= 2;

            int baseWidth = 32;
            int baseHeight = 34;
            int newWidth = (int)(baseWidth * Projectile.scale);
            int newHeight = (int)(baseHeight * Projectile.scale);
            Projectile.ExpandHitboxBy(newWidth, newHeight);

            if (Projectile.frameCounter > 6)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= Main.projFrames[Projectile.type] - 1)
            {
                Projectile.frame = 0;
            }
            Projectile.frameCounter++;

                for (int i = 0; i < Main.npc.Length; i++)
                {
                    if (Main.npc[i].active && !Main.npc[i].friendly && CalamityGlobalNPC.ShouldAffectNPC(Main.npc[i]))
                    {
                        if (Vector2.Distance(Projectile.Center, Main.npc[i].Center) <= radius)
                            ApplySucc(Main.npc[i]);
                    }
                }

            if (Projectile.scale >= 2.5f) //it's boom o' clock
            {
                Death();
            }
        }
    }

    /// <summary>Void Orb, as in the 2022 version of the VoidConcentrationStaff class.</summary>
    public class LegacyVoidConcentrationOrb : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 50;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 300;
            Projectile.penetrate = 1;

            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.scale = 0.01f;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.scale < 1f)
                return false;
            return null;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int d = 0; d < 6; d++)
            {
                int shadow = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 100, new Color(0, 0, 0), 2f);
                Main.dust[shadow].velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[shadow].scale = 0.5f;
                    Main.dust[shadow].fadeIn = 1f + (float)Main.rand.Next(10) * 0.1f;
                }
            }
            for (int d = 0; d < 10; d++)
            {
                int shadow = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 100, new Color(0, 0, 0), 3f);
                Main.dust[shadow].noGravity = true;
                Main.dust[shadow].velocity *= 5f;
                shadow = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 100, new Color(0, 0, 0), 2f);
                Main.dust[shadow].velocity *= 2f;
            }
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            NPC target = CalamityUtils.MinionHoming(Projectile.Center, 1800f, owner);

            if (Projectile.scale >= 1f)
            {
                if (target != null)
                {
                    float num550 = 40f;
                    Vector2 vector43 = new Vector2(Projectile.position.X + (float)Projectile.width * 0.5f, Projectile.position.Y + (float)Projectile.height * 0.5f);
                    float num551 = target.Center.X - vector43.X;
                    float num552 = target.Center.Y - vector43.Y;
                    float num553 = (float)Math.Sqrt((double)(num551 * num551 + num552 * num552));
                    if (num553 < 100f)
                    {
                        num550 = 28f; //14
                    }
                    num553 = num550 / num553;
                    num551 *= num553;
                    num552 *= num553;
                    Projectile.velocity.X = (Projectile.velocity.X * 25f + num551) / 26f;
                    Projectile.velocity.Y = (Projectile.velocity.Y * 25f + num552) / 26f;
                    if (Main.rand.NextBool(5))
                        Projectile.velocity *= 1.1f;
                }

            }
            else
            {
                Projectile.scale += 0.025f;
                Projectile.velocity *= 1.03f;
            }

            if (Projectile.frameCounter > 6)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame >= Main.projFrames[Projectile.type] - 1)
            {
                Projectile.frame = 0;
            }
            Projectile.frameCounter++;

            if (Projectile.timeLeft <= 60)
            {
                Projectile.alpha += 4;
            }
        }
    }
}
