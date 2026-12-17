// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Ranged
{
    // Projectiles de 2.0.1.005 des armes à feu que Calamity a refaites depuis (lot du 04/12, 136 ; Full Fandom,
    // Common/Legacy/FullFandomRefontes.cs). Les classes de Calamity du même nom ont changé : on porte les versions de
    // 2.0.1.005, avec les valeurs des pages là où elles diffèrent.

    /// <summary>
    /// Projectiles qui se collent aux ennemis : copie des méthodes de Calamity (CommonProjectileAI, internes depuis 2.0.1.005,
    /// publiques dans CalamityUtils à l'époque). StickyProjAI dans AI, ModifyHitNPCSticky dans ModifyHitNPC.
    /// </summary>
    public static class LegacySticky
    {
        public static void ModifyHitNPCSticky(this Projectile projectile, int maxStick)
        {
            Player player = Main.player[projectile.owner];
            Rectangle myRect = projectile.Hitbox;

            if (projectile.owner == Main.myPlayer)
            {
                for (int npcIndex = 0; npcIndex < Main.maxNPCs; npcIndex++)
                {
                    NPC npc = Main.npc[npcIndex];
                    //covers most edge cases like voodoo dolls
                    if (npc.active && !npc.dontTakeDamage &&
                        ((projectile.friendly && (!npc.friendly || (npc.type == NPCID.Guide && projectile.owner < Main.maxPlayers && player.killGuide) || (npc.type == NPCID.Clothier && projectile.owner < Main.maxPlayers && player.killClothier))) ||
                        (projectile.hostile && npc.friendly && !npc.dontTakeDamageFromHostiles)) && (projectile.owner < 0 || npc.immune[projectile.owner] == 0 || projectile.maxPenetrate == 1))
                    {
                        if (npc.noTileCollide || !projectile.ownerHitCheck)
                        {
                            bool stickingToNPC;
                            //Solar Crawltipede tail has special collision
                            if (npc.type == NPCID.SolarCrawltipedeTail)
                            {
                                Rectangle rect = npc.Hitbox;
                                int crawltipedeHitboxMod = 8;
                                rect.X -= crawltipedeHitboxMod;
                                rect.Y -= crawltipedeHitboxMod;
                                rect.Width += crawltipedeHitboxMod * 2;
                                rect.Height += crawltipedeHitboxMod * 2;
                                stickingToNPC = projectile.Colliding(myRect, rect);
                            }
                            else
                            {
                                stickingToNPC = projectile.Colliding(myRect, npc.Hitbox);
                            }
                            if (stickingToNPC)
                            {
                                //reflect projectile if the npc can reflect it (like Selenians)
                                if (npc.reflectsProjectiles && projectile.CanBeReflected())
                                {
                                    npc.ReflectProjectile(projectile);
                                    return;
                                }

                                //let the projectile know it is sticking and the npc it is sticking too
                                projectile.ai[0] = 1f;
                                projectile.ai[1] = (float)npcIndex;

                                //follow the NPC
                                projectile.velocity = (npc.Center - projectile.Center);

                                projectile.netUpdate = true;

                                //Count how many projectiles are attached, delete as necessary
                                Point[] array2 = new Point[maxStick];
                                int projCount = 0;
                                for (int projIndex = 0; projIndex < Main.maxProjectiles; projIndex++)
                                {
                                    Projectile proj = Main.projectile[projIndex];
                                    if (projIndex != projectile.whoAmI && proj.active && proj.owner == Main.myPlayer && proj.type == projectile.type && proj.ai[0] == 1f && proj.ai[1] == (float)npcIndex)
                                    {
                                        array2[projCount++] = new Point(projIndex, proj.timeLeft);
                                        if (projCount >= array2.Length)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (projCount >= array2.Length)
                                {
                                    int stuckProjAmt = 0;
                                    for (int m = 1; m < array2.Length; m++)
                                    {
                                        if (array2[m].Y < array2[stuckProjAmt].Y)
                                        {
                                            stuckProjAmt = m;
                                        }
                                    }
                                    Main.projectile[array2[stuckProjAmt].X].Kill();
                                }
                            }
                        }
                    }
                }
            }
        }

        public static void StickyProjAI(this Projectile projectile, int timeLeft, bool findNewNPC = false)
        {
            if (projectile.ai[0] == 1f)
            {
                int seconds = timeLeft;
                bool killProj = false;
                bool spawnDust = false;

                //the projectile follows the NPC, even if it goes into blocks
                projectile.tileCollide = false;

                //timer for triggering hit effects
                projectile.localAI[0]++;
                if (projectile.localAI[0] % 30f == 0f)
                {
                    spawnDust = true;
                }

                //So AI knows what NPC it is sticking to
                int npcIndex = (int)projectile.ai[1];
                NPC npc = Main.npc[npcIndex];

                //Kill projectile after so many seconds or if the NPC it is stuck to no longer exists
                if (projectile.localAI[0] >= (float)(60 * seconds))
                {
                    killProj = true;
                }
                else if (!npcIndex.WithinBounds(Main.maxNPCs))
                {
                    killProj = true;
                }

                else if (npc.active && !npc.dontTakeDamage)
                {
                    //follow the NPC
                    projectile.Center = npc.Center - projectile.velocity * 2f;
                    projectile.gfxOffY = npc.gfxOffY;

                    //if attached to npc, trigger npc hit effects every half a second
                    if (spawnDust)
                    {
                        npc.HitEffect(0, 1.0);
                    }
                }
                else
                {
                    killProj = true;
                }

                //Kill the projectile or reset stats if needed
                if (killProj)
                {
                    if (findNewNPC)
                        projectile.ai[0] = 0f;
                    else
                        projectile.Kill();
                }
            }
        }
    }

    /// <summary>Leviatitan (AquaBlast) : jet d'eau de mer animé, un ennemi.</summary>
    public class LegacyAquaBlast : ModProjectile
    {
        protected virtual int DustType => 33;
        protected virtual Vector3 Light => new Vector3(0f, 0f, 0.75f);

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter > 5)
            {
                Projectile.frame = (Projectile.frame + 1) % 4;
                Projectile.frameCounter = 0;
            }
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi) + MathHelper.PiOver2 * Projectile.direction;
            Lighting.AddLight(Projectile.Center, Light * Projectile.Opacity);
            for (int i = 0; i < 2; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity = -Projectile.velocity * Main.rand.NextFloat(0.4f);
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100);
        }
    }

    /// <summary>Leviatitan (AquaBlastToxic) : jet empoisonné, Poisoned et Venom 5 s (page ; 3 s et 1,5 s dans le vieux code).</summary>
    public class LegacyAquaBlastToxic : LegacyAquaBlast
    {
        protected override int DustType => 89;
        protected override Vector3 Light => new Vector3(0f, 0.35f, 0.4f);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Venom, 300);
            target.AddBuff(BuffID.Poisoned, 300);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Venom, 300);
            target.AddBuff(BuffID.Poisoned, 300);
        }
    }

    /// <summary>
    /// Sulphuric Acid Cannon (SulphuricBlast) : boule acide qui traverse les blocs, se dirige vers les ennemis, s'y colle et
    /// les blesse sans arrêt ; disparaît deux secondes après s'être collée (page ; 2,7 s dans le vieux code).
    /// </summary>
    public class LegacySulphuricBlast : ModProjectile
    {
        // Secondes de mises à jour (StickyProjAI compte les mises à jour, 3 par image) : 6 / 3 = 2 s
        private const int StickUpdates = 6;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 20;

        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.MaxUpdates = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = Projectile.MaxUpdates * 12;
        }

        public override void AI()
        {
            if (Projectile.FinalExtraUpdate())
                Projectile.frameCounter++;
            Projectile.frame = Projectile.frameCounter / 4 % Main.projFrames[Type];
            LegacySticky.StickyProjAI(Projectile, StickUpdates);
            Projectile.Opacity = Utils.GetLerpValue(StickUpdates * 60, StickUpdates * 30, Projectile.localAI[0], true);

            // Gaz sulfureux
            if (Main.netMode != NetmodeID.Server && Projectile.FinalExtraUpdate() && Projectile.velocity.Length() > 3f)
            {
                Vector2 gasVelocity = (Projectile.velocity * 1.2f + Projectile.velocity.RotatedBy(0.75f) * 0.3f) * Main.rand.NextFloat(0.24f, 0.6f);
                GeneralParticleHandler.SpawnParticle(new MediumMistParticle(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), gasVelocity,
                    new Color(136, 211, 113, 127), new Color(165, 165, 86), Main.rand.NextFloat(0.5f, 1f), 205 - Main.rand.Next(50), 0.02f));
            }

            if (Projectile.ai[0] != 1f)
            {
                CalamityUtils.HomeInOnNPC(Projectile, true, 720f, 16f, Projectile.MaxUpdates * 20f);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => LegacySticky.ModifyHitNPCSticky(Projectile, 2);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int frameHeight = texture.Height / Main.projFrames[Type];
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
                new Rectangle(0, frameHeight * Projectile.frame, texture.Width, frameHeight), Projectile.GetAlpha(lightColor),
                Projectile.rotation, new Vector2(texture.Width / 2f, frameHeight / 2f), Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>Fetid Emesis (EmesisGore) : morceau pourri lent qui se colle aux ennemis, Sulphuric Poisoning 1 s.</summary>
    public class LegacyEmesisGore : ModProjectile
    {
        private int hurtCounter;

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.penetrate = 10;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        public override void AI()
        {
            LegacySticky.StickyProjAI(Projectile, 15);
            if (Projectile.ai[0] == 1f)
            {
                // Remplace les effets de coup de StickyProjAI : un toutes les 10 images
                Projectile.localAI[0] = 5f;
                Projectile.velocity = Vector2.Zero;
                if (++hurtCounter % 10 == 0 && Projectile.active)
                    Main.npc[(int)Projectile.ai[1]].HitEffect(0, 50.0);
            }
            else
                Projectile.rotation += (Projectile.velocity.X > 0).ToDirectionInt() * MathHelper.ToRadians(8f);

            if (Projectile.timeLeft % 12 == 11)
            {
                for (int i = 0; i < (Projectile.ai[0] == 1f ? 3 : 1); i++)
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position, 10, 10, 27);
                    dust.velocity = Vector2.One.RotatedByRandom(MathHelper.TwoPi);
                    dust.noGravity = true;
                }
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => LegacySticky.ModifyHitNPCSticky(Projectile, 8);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 60);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 60);
    }

    /// <summary>Seadragon (ArcherfishShot) : jet d'eau invisible fait de poussière acide, traverse un ennemi, Wet 4 s.</summary>
    public class LegacyArcherfishShot : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = 2;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
            Projectile.extraUpdates = 2;
        }

        private static void Fade(Dust dust)
        {
            for (int i = 0; i < 3; i++)
                if (Main.rand.NextBool(2))
                    dust.alpha += 25;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] < 5f)
            {
                Projectile.localAI[0]++;
                return;
            }
            for (int i = 0; i < 6; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position + new Vector2(6f), Projectile.width - 12, Projectile.height - 12, 211, 0f, 0f, 75, default, 1.2f);
                Fade(dust);
                dust.noGravity = true;
                dust.velocity = (dust.velocity * 0.3f + Projectile.velocity * 0.5f) * 0.2f;
                dust.position = Projectile.Center - Projectile.velocity / 6f * i;
            }
            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position + new Vector2(6f), Projectile.width - 12, Projectile.height - 12, 211, 0f, 0f, 75, default, 0.65f);
                dust.velocity = dust.velocity * 0.5f + Projectile.velocity * 0.5f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            Vector2 velocity = Projectile.oldVelocity * 0.2f;
            for (int i = 0; i < 100; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 211, 0f, 0f, 75, default, 1.2f);
                Fade(dust);
                if (Main.rand.NextBool(2))
                    dust.scale = 0.6f;
                else
                    dust.noGravity = true;
                dust.velocity = (dust.velocity * 0.3f + velocity) * (1f + Main.rand.Next(-100, 101) * 0.01f);
                dust.velocity += new Vector2(Main.rand.Next(-50, 51), Main.rand.Next(-50, 51)) * 0.015f;
                dust.position = Projectile.Center;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Wet, 240);
    }

    /// <summary>Seadragon (SeaDragonRocket) : roquette à tête chercheuse qui explose en deux ou trois éclats de feu.</summary>
    public class LegacySeaDragonRocket : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 95;
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override void AI()
        {
            if (Projectile.ai[1] == 0f)
            {
                for (int i = 0; i < 5; i++)
                {
                    Dust fire = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 2f);
                    fire.velocity *= 3f;
                    if (Main.rand.NextBool(2))
                    {
                        fire.scale = 0.5f;
                        fire.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                    }
                }
                Projectile.ai[1] = 1f;
                SoundEngine.PlaySound(SoundID.Item109, Projectile.position);
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft <= 3)
            {
                Projectile.tileCollide = false;
                Projectile.alpha = 255;
                Projectile.ExpandHitboxBy(200);
                Projectile.knockBack = 10f;
            }
            else if (System.Math.Abs(Projectile.velocity.X) >= 8f || System.Math.Abs(Projectile.velocity.Y) >= 8f)
            {
                for (int j = 0; j < 2; j++)
                {
                    Vector2 offset = j == 1 ? Projectile.velocity * 0.5f : Vector2.Zero;
                    Vector2 at = Projectile.position + new Vector2(3f) + offset - Projectile.velocity * 0.5f;
                    Dust fire = Dust.NewDustDirect(at, Projectile.width - 8, Projectile.height - 8, DustID.Torch, 0f, 0f, 100);
                    fire.scale *= 2f + Main.rand.Next(10) * 0.1f;
                    fire.velocity *= 0.2f;
                    fire.noGravity = true;
                    Dust water = Dust.NewDustDirect(at, Projectile.width - 8, Projectile.height - 8, DustID.Water, 0f, 0f, 100, default, 0.5f);
                    water.fadeIn = 1f + Main.rand.Next(5) * 0.1f;
                    water.velocity *= 0.05f;
                }
            }
            CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 200f, 12f, 20f);
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(192);
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item110, Projectile.position);
            for (int i = 0; i < 15; i++)
            {
                Dust smoke = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0f, 0f, 100, default, 2f);
                smoke.velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    smoke.scale = 0.5f;
                    smoke.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int j = 0; j < 25; j++)
            {
                Dust fire = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 3f);
                fire.noGravity = true;
                fire.velocity *= 5f;
                fire = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 2f);
                fire.velocity *= 2f;
            }
            if (Projectile.owner == Main.myPlayer)
            {
                int shards = Main.rand.Next(2, 4);
                for (int k = 0; k < shards; k++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, CalamityUtils.RandomVelocity(100f, 70f, 100f),
                        ModContent.ProjectileType<LegacyRocketFire>(), (int)(Projectile.damage * 0.33), 0f, Projectile.owner);
            }
        }
    }

    /// <summary>
    /// Seadragon (RocketFire) : éclat de feu qui tombe et rebondit, traverse trois ennemis, On Fire! 3 à 6 s (page ; 2 s dans
    /// le vieux code, Daybreak et Oiled chez Calamity aujourd'hui).
    /// </summary>
    public class LegacyRocketFire : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/TotalityFire";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
            ProjectileID.Sets.TrailCacheLength[Type] = 2;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source) => Projectile.frame = Main.rand.Next(Main.projFrames[Type]);

        public override void AI()
        {
            Projectile.rotation = Projectile.ai[1] > 0f ? -Projectile.velocity.X * 0.05f + MathHelper.PiOver2 : Projectile.velocity.ToRotation();
            Projectile.ai[1]--;
            if (++Projectile.frameCounter > 6)
            {
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
                Projectile.frameCounter = 0;
            }

            Projectile.ai[0]++;
            if (Projectile.ai[0] > 5f)
            {
                Projectile.ai[0] = 5f;
                if (Projectile.velocity.Y == 0f && Projectile.velocity.X != 0f)
                {
                    Projectile.velocity.X *= 0.97f;
                    if (Projectile.velocity.X > -0.01f && Projectile.velocity.X < 0.01f)
                    {
                        Projectile.velocity.X = 0f;
                        Projectile.netUpdate = true;
                    }
                }
                Projectile.velocity.Y += 0.2f;
            }
            if (Projectile.velocity.Y < 0.25f && Projectile.velocity.Y > 0.15f)
                Projectile.velocity.X *= 0.8f;
            if (Projectile.velocity.Y > 16f)
                Projectile.velocity.Y = 16f;

            if (Main.rand.NextBool(4))
                Flame(Main.rand.Next(50) * 0.01f).velocity.Y -= 2f;
            if (Main.rand.NextBool(10))
                Flame(0.3f + Main.rand.Next(50) * 0.01f).velocity *= 0.1f;
        }

        private Dust Flame(float extraScale)
        {
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100);
            dust.position += new Vector2(-2f, 2f);
            dust.scale += extraScale;
            dust.noGravity = true;
            return dust;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.ai[1] = 10f;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, Main.rand.Next(180, 361));

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, Main.rand.Next(180, 361));

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>
    /// Pearl God (ShockblastRound, lot 137) : balle qui éclate en onde de choc (Shockblast) contre un ennemi ou un bloc et
    /// vole de la vie (5 % des dégâts, système de vol de vie actuel de Calamity). ai[1] = taille de l'onde.
    /// </summary>
    public class LegacyShockblastRound : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.light = 0.5f;
            Projectile.extraUpdates = 3;
            AIType = ProjectileID.Bullet;
        }

        private void Blast()
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile blast = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LegacyShockblast>(),
                Projectile.damage, 0f, Projectile.owner, 0f, Projectile.ai[1]);
            blast.scale = Projectile.ai[1] * 0.5f + 1f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Blast();
            return true;
        }

        public override bool PreAI()
        {
            Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi) + MathHelper.PiOver2 * Projectile.direction;
            if (++Projectile.localAI[0] > 4f)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 at = Projectile.Center - Projectile.velocity / 10f * i;
                    Dust dust = Dust.NewDustDirect(at, 1, 1, 185);
                    dust.alpha = Projectile.alpha;
                    dust.position = at;
                    dust.velocity = -Projectile.velocity * Main.rand.NextFloat(0.5f, 0.7f);
                    dust.noGravity = true;
                }
            }
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Blast();
            Main.player[Projectile.owner].SpawnLifeStealProjectile(target, Projectile, ModContent.ProjectileType<CalamityMod.Projectiles.Healing.TransfusionTrail>(),
                (int)System.Math.Round(hit.Damage * 0.05));
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>Pearl God (Shockblast) : onde de choc de poussière bleue, touche tout ce qui est autour pendant 10 images.</summary>
    public class LegacyShockblast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 10;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0f, 0.25f);
            float count = 25f;
            if (Projectile.ai[0] > 180f)
                count -= (Projectile.ai[0] - 180f) / 2f;
            if (count <= 0f)
            {
                count = 0f;
                Projectile.Kill();
            }
            count *= 0.7f;
            Projectile.ai[0] += 4f;
            float size = Projectile.ai[1] * 0.5f + 1f;
            for (int i = 0; i < count; i++)
            {
                Vector2 v = new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)) * size;
                float speed = Main.rand.Next(3, 9) * size;
                v = v == Vector2.Zero ? Vector2.Zero : v * (speed / v.Length());
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 185);
                dust.scale = size;
                dust.noGravity = true;
                dust.position = Projectile.Center + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                dust.velocity = v;
            }
        }
    }

    /// <summary>
    /// Polaris Parrotfish (PolarStar, lot 138) : laser. ai[1] = palier : 0 normal, 1 se divise en deux à quatre éclairs qui
    /// rebondissent (85 % des dégâts), 2 se dirige vers les ennemis et explose (moitié des dégâts autour). Chaque ennemi
    /// touché donne le Polaris Boost et compte pour le palier (Full Fandom, FullFandomRefontesPlayer).
    /// </summary>
    public class LegacyPolarStar : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/LaserProj";
        private const int Dust1 = 86;
        private const int Dust2 = 91;

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.alpha = 255;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 300;
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override void AI()
        {
            if (Projectile.ai[1] == 2f || Projectile.ai[1] == 1f)
            {
                Lighting.AddLight(Projectile.Center, 0.25f, 0f, 0.25f);
                Projectile.localAI[0]++;
                if (Projectile.localAI[0] == 48f)
                    Projectile.localAI[0] = 0f;
                else
                {
                    for (int d = 0; d < 2; d++)
                    {
                        int dustType = d == 0 ? Dust1 : Dust2;
                        Vector2 offset = -Vector2.UnitY.RotatedBy(Projectile.localAI[0] * 0.1308997f + d * MathHelper.Pi) * new Vector2(5f, 10f);
                        Dust spiral = Dust.NewDustDirect(Projectile.Center, 0, 0, dustType, 0f, 0f, 160);
                        spiral.scale = dustType == Dust1 ? 1.5f : 1f;
                        spiral.noGravity = true;
                        spiral.position = Projectile.Center + offset;
                        spiral.velocity = Projectile.velocity;
                        Dust trail = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustType, 0f, 0f, 100, default, 0.8f);
                        trail.noGravity = true;
                        trail.velocity *= 0f;
                    }
                }
            }

            if (Projectile.ai[1] == 2f)
                CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 200f, 12f, 20f);
            else
            {
                if (Projectile.alpha > 0)
                    Projectile.alpha = System.Math.Max(0, Projectile.alpha - 25);
                float max = Projectile.ai[1] == 1f ? 30f : 40f;
                Projectile.localAI[0] = System.Math.Min(max, Projectile.localAI[0] + (Projectile.ai[1] == 1f ? 1f : 1.5f));
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, Projectile.alpha);

        public override bool PreDraw(ref Color lightColor) => Projectile.DrawBeam(40f, 1.5f, lightColor);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Player player = Main.player[Projectile.owner];
            if ((target.damage > 5 || target.boss) && !target.SpawnedFromStatue)
                player.AddBuff(ModContent.BuffType<Buffs.StatBuffs.PolarisBoost>(), 180);
            player.GetModPlayer<Common.Legacy.FullFandomRefontesPlayer>().PolarisHits++;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item62 with { Volume = SoundID.Item62.Volume * 0.5f }, Projectile.position);
            if (Projectile.ai[1] == 1f && Projectile.owner == Main.myPlayer)
            {
                int count = Main.rand.Next(2, 5);
                for (int k = 0; k < count; k++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.position, new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)) * 2f,
                        ModContent.ProjectileType<LegacyChargedBlast>(), (int)(Projectile.damage * 0.85), (int)(Projectile.knockBack * 0.5), Projectile.owner);
            }
            if (Projectile.ai[1] == 2f)
            {
                Projectile.ExpandHitboxBy(150);
                Projectile.maxPenetrate = -1;
                Projectile.penetrate = -1;
                Projectile.usesLocalNPCImmunity = true;
                Projectile.localNPCHitCooldown = 10;
                Projectile.damage /= 2;
                Projectile.Damage();
                const int ring = 36;
                for (int d = 0; d < ring; d++)
                {
                    Vector2 at = (Vector2.Normalize(Projectile.velocity) * new Vector2(Projectile.width / 2f, Projectile.height) * 0.3f)
                        .RotatedBy((d - (ring / 2 - 1)) * MathHelper.TwoPi / ring) + Projectile.Center;
                    Vector2 v = at - Projectile.Center;
                    foreach (float f in new[] { 0.3f, 0.2f, 0.1f })
                        Dust.NewDustDirect(at + v, 0, 0, Main.rand.NextBool(2) ? Dust1 : Dust2, v.X * f, v.Y * f, 100, default, 2f).noGravity = true;
                }
                bool alt = Main.rand.NextBool();
                float start = Main.rand.NextFloat(0f, MathHelper.TwoPi);
                for (float angle = 0f; angle < MathHelper.TwoPi; angle += 0.05f)
                {
                    alt = !alt;
                    Vector2 v = angle.ToRotationVector2() * (2f + (float)(System.Math.Sin(start + angle * 3f) + 1) * 2.5f) * Main.rand.NextFloat(0.95f, 1.05f);
                    Dust d = Dust.NewDustPerfect(Projectile.Center, alt ? Dust1 : Dust2, v);
                    d.noGravity = true;
                    d.customData = 0.025f;
                    d.scale = 2f;
                }
            }
        }
    }

    /// <summary>Polaris Parrotfish (ChargedBlast2, retiré de Calamity) : éclair bleu qui rebondit deux fois et traverse trois ennemis.</summary>
    public class LegacyChargedBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/LaserProj";

        public override void SetDefaults()
        {
            Projectile.width = 5;
            Projectile.height = 5;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 3;
            Projectile.extraUpdates = 2;
            Projectile.alpha = 255;
            Projectile.timeLeft = 200;
        }

        public override void AI()
        {
            if (Projectile.alpha > 0)
                Projectile.alpha = System.Math.Max(0, Projectile.alpha - 25);
            Lighting.AddLight(Projectile.Center, 0f, 0.3f, 0.7f);
            Projectile.localAI[0] = System.Math.Min(30f, Projectile.localAI[0] + 1f);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(100, 100, 255, 0);

        public override bool PreDraw(ref Color lightColor) => Projectile.DrawBeam(100f, 3f, lightColor);

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            if (--Projectile.penetrate <= 0)
                Projectile.Kill();
            else
            {
                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y;
            }
            return false;
        }

        public override void OnKill(int timeLeft) =>
            Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 160, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.immune[Projectile.owner] = 3;
    }

    /// <summary>
    /// Nullification Pistol (NullShot, lot 139) : balle invisible à traînée de poussière qui change au hasard une
    /// caractéristique d'un ennemi qui n'est pas un boss : taille ×2 ou ×0,5, dégâts de contact ±10, insensible au recul ou
    /// tout à fait sensible, défense ±5 (huit effets à chances égales : page ; le vieux code n'en tirait que sept).
    /// </summary>
    public class LegacyNullShot : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.DamageType = DamageClass.Ranged;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] <= 3f)
                return;
            for (int i = 0; i < 10; i++)
            {
                Vector2 at = Projectile.position - Projectile.velocity / 10f * i;
                Dust dust = Dust.NewDustDirect(at, 1, 1, 160, 0f, 0f, 0, default, 2f);
                dust.alpha = Projectile.alpha;
                dust.position = at;
                dust.velocity *= 0f;
                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.type == NPCID.TargetDummy || target.boss)
                return;
            switch (Main.rand.Next(8))
            {
                case 0: target.scale *= 2f; break;
                case 1: target.scale *= 0.5f; break;
                case 2: target.damage += 10; break;
                case 3: target.damage -= 10; break;
                case 4: target.knockBackResist = 0f; break;
                case 5: target.knockBackResist = 1f; break;
                case 6: target.defense += 5; break;
                default: target.defense -= 5; break;
            }
        }
    }
}
