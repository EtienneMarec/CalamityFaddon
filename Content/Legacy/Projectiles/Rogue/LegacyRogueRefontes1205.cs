// Adapté de Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Rogue
{
    /// <summary>
    /// Boomerangs Rogue de 2.0.1.005 (Glaive, Blazing Star ; lot du 05/12, 151 ; refaits par Calamity) : tournent, rebondissent
    /// sur les blocs puis reviennent au joueur après un temps fixe ou après 4 ennemis touchés (page ; traversent alors tout au
    /// retour). Frappe furtive : traverse tout. Sprite de l'arme (inchangé).
    /// </summary>
    public abstract class LegacyRogueBoomerang : ModProjectile
    {
        protected abstract int Lifetime { get; }
        protected abstract int ReboundTime { get; }
        protected abstract float ReturnSpeed { get; }
        protected abstract float ReturnAcceleration { get; }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Projectile.rotation += 0.4f * Projectile.direction;
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 8;
                SoundEngine.PlaySound(SoundID.Item7, Projectile.position);
            }
            if (Projectile.timeLeft < Lifetime - ReboundTime)
                Projectile.ai[0] = 1f;
            if (Projectile.ai[0] == 0f)
                return;

            Projectile.tileCollide = false;
            float speed = ReturnSpeed, accel = ReturnAcceleration;
            if (Projectile.Calamity().stealthStrike)
            {
                speed *= StealthReturnMultiplier;
                accel *= StealthReturnMultiplier;
            }
            Player owner = Main.player[Projectile.owner];
            float distance = Projectile.Distance(owner.Center);
            if (distance > 3000f)
            {
                Projectile.Kill();
                return;
            }
            Vector2 wanted = (owner.Center - Projectile.Center) / System.Math.Max(distance, 1f) * speed;
            Projectile.velocity.X = Approach(Projectile.velocity.X, wanted.X, accel);
            Projectile.velocity.Y = Approach(Projectile.velocity.Y, wanted.Y, accel);
            if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(owner.Hitbox))
                Projectile.Kill();
        }

        /// <summary>Retour plus rapide des frappes furtives (Glaive).</summary>
        protected virtual float StealthReturnMultiplier => 1f;

        internal static float Approach(float v, float wanted, float accel)
        {
            if (v < wanted)
            {
                v += accel;
                if (v < 0f && wanted > 0f)
                    v += accel;
            }
            else if (v > wanted)
            {
                v -= accel;
                if (v > 0f && wanted < 0f)
                    v -= accel;
            }
            return v;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Quatre ennemis touchés : retour (hors frappe furtive, qui traverse tout)
            if (!Projectile.Calamity().stealthStrike && ++Projectile.localAI[1] >= 4f)
                Projectile.ai[0] = 1f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            Projectile.ai[0] = 1f;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>Glaive (GlaiveProj) : revient après 45 images ; frappe furtive 80 % plus rapide, aussi au retour.</summary>
    public class LegacyGlaive : LegacyRogueBoomerang
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/Glaive";
        protected override int Lifetime => 180;
        protected override int ReboundTime => 45;
        protected override float ReturnSpeed => 10f * 1.6f;
        protected override float ReturnAcceleration => 1.4f;
        protected override float StealthReturnMultiplier => 1.8f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 16;
            Projectile.height = 16;
            DrawOffsetX = -10;
        }
    }

    /// <summary>Blazing Star (BlazingStarProj) : revient après 40 images, plus vite que la Glaive.</summary>
    public class LegacyBlazingStar : LegacyRogueBoomerang
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/BlazingStar";
        protected override int Lifetime => 1540;
        protected override int ReboundTime => 40;
        protected override float ReturnSpeed => 13f * 2.5f;
        protected override float ReturnAcceleration => 2f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 32;
            Projectile.ignoreWater = true;
        }
    }

    /// <summary>
    /// Toxicant Twister (ToxicantTwisterTwoPointZero, retiré de Calamity) : ralentit, puis après 40 images choisit la cible la
    /// plus proche et fonce dessus ; traverse blocs et ennemis ; un tiers des dégâts avant de viser ; revient au joueur après
    /// avoir touché sa cible. Frappe furtive : vise plus vite et lâche du sable (LegacyToxicantDust) toutes les 20 images.
    /// Sulphuric Poisoning 3 s.
    /// </summary>
    public class LegacyToxicantTwister : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/ToxicantTwister";
        private int targetIndex = -1;

        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 46;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
        }

        public override void AI()
        {
            if (Projectile.Calamity().stealthStrike)
            {
                if (Projectile.timeLeft % 20 == 0 && Main.myPlayer == Projectile.owner)
                {
                    for (int i = 0; i < 2; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedByRandom(0.1f) * -0.6f,
                            ModContent.ProjectileType<LegacyToxicantDust>(), (int)(Projectile.damage * 0.35), 0f, Projectile.owner);
                }
                Projectile.rotation += 0.06f * (Projectile.velocity.X > 0).ToDirectionInt();
            }
            Projectile.rotation += 0.4f * Projectile.direction;
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 8;
                SoundEngine.PlaySound(SoundID.Item7, Projectile.position);
            }
            Projectile.ai[1]++;
            if (Projectile.ai[0] != 0f)
            {
                Player owner = Main.player[Projectile.owner];
                float distance = Projectile.Distance(owner.Center);
                if (distance > 3000f)
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 wanted = (owner.Center - Projectile.Center) / System.Math.Max(distance, 1f) * 30f;
                Projectile.velocity.X = LegacyRogueBoomerang.Approach(Projectile.velocity.X, wanted.X, 1.4f);
                Projectile.velocity.Y = LegacyRogueBoomerang.Approach(Projectile.velocity.Y, wanted.Y, 1.4f);
                if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(owner.Hitbox))
                    Projectile.Kill();
            }
            else if (Projectile.ai[1] > 40f)
            {
                NPC target = Projectile.Center.ClosestNPCAt(1769f, true, true);
                if (target != null)
                {
                    Projectile.extraUpdates = 1;
                    targetIndex = target.whoAmI;
                    float homingVelocity = Projectile.Calamity().stealthStrike ? 30f : 20f;
                    Vector2 direction = Projectile.SafeDirectionTo(target.Center, Vector2.UnitY);
                    Projectile.velocity = (Projectile.velocity * 20f + direction * homingVelocity) / 21f;
                }
            }
            else
                Projectile.velocity *= 0.985f;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.ai[1] <= 40f && Projectile.ai[0] != 1f)
                modifiers.SourceDamage /= 3f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (targetIndex == target.whoAmI)
                Projectile.ai[0] = 1f;
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 180);
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            for (int k = 0; k < 10; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, (int)CalamityDusts.SulphurousSeaAcid,
                    Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }
    }

    /// <summary>Sable des frappes furtives de la Toxicant Twister (ToxicantTwisterDust de 2.0.1.005) : Sulphuric Poisoning 2 s.</summary>
    public class LegacyToxicantDust : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            int idx = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 85, 0f, 0f, 100, default, 1f);
            Main.dust[idx].noGravity = true;
            Main.dust[idx].velocity *= 0f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 120);
    }

    /// <summary>
    /// Star of Destruction (DestructionStar de 2.0.1.005, refait) : grosse mine lente qui tourne, traverse les blocs et éclate
    /// au bout de 5 s ou à son 16e coup ; un éclair (LegacyDestructionBolt, demi-dégâts) par coup porté, de 4 à 16 ; frappe
    /// furtive : toujours 16.
    /// </summary>
    public class LegacyDestructionStar : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Rogue/StarofDestruction";
        private const float Radius = 47f;

        public override void SetDefaults()
        {
            Projectile.width = 94;
            Projectile.height = 94;
            Projectile.friendly = true;
            Projectile.penetrate = 16;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            if (Main.rand.NextBool(8))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 191, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            Projectile.rotation += Math.Sign(Projectile.velocity.X) * MathHelper.ToRadians(8f);
            if (Projectile.Calamity().stealthStrike || Projectile.localAI[0] > 16f)
                Projectile.localAI[0] = 16f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.localAI[0]++;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CalamityUtils.CircularHitboxCollision(Projectile.Center, Radius, targetHitbox);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Vector2 size = new Vector2(20f, 20f);
            for (int i = 0; i < 10; i++)
                Main.dust[Dust.NewDust(Projectile.Center - size / 2f, (int)size.X, (int)size.Y, 31, 0f, 0f, 100, default, 1.5f)].velocity *= 1.4f;
            if (Projectile.owner != Main.myPlayer)
                return;
            int bolts = Math.Clamp((int)Projectile.localAI[0], 4, 16);
            for (int i = 0; i < bolts; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, CalamityUtils.RandomVelocity(100f, 70f, 100f),
                    ModContent.ProjectileType<LegacyDestructionBolt>(), (int)(Projectile.damage * 0.5), 0f, Projectile.owner);
        }
    }

    /// <summary>Éclair de la Star of Destruction (DestructionBolt de 2.0.1.005, refait) : vise un ennemi visible à 300 px et explose.</summary>
    public class LegacyDestructionBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Rogue/DestructionBolt";
        private const int DustType = 191;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 300;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Main.rand.NextBool(8))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            if (Projectile.alpha > 0)
                Projectile.alpha -= 8;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            const float lockDelay = 5f;
            if (Projectile.ai[1] == 0f)
                Projectile.ai[1] = 1f;
            else if (Projectile.ai[1] == 1f && Projectile.owner == Main.myPlayer)
            {
                if (Projectile.alpha < 128)
                {
                    int target = -1;
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC npc = Main.npc[i];
                        if (npc.active && npc.CanBeChasedBy(Projectile) && Vector2.Distance(npc.Center, Projectile.Center) < 300f
                            && Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1))
                        {
                            target = i;
                            break;
                        }
                    }
                    if (target != -1)
                    {
                        Projectile.ai[1] = lockDelay + 1f;
                        Projectile.ai[0] = target;
                        Projectile.netUpdate = true;
                    }
                }
            }
            else if (Projectile.ai[1] > lockDelay)
            {
                Projectile.ai[1] += 1f;
                NPC npc = Main.npc[(int)Projectile.ai[0]];
                if (!npc.active || !npc.CanBeChasedBy(Projectile))
                {
                    Projectile.ai[1] = 1f;
                    Projectile.ai[0] = 0f;
                    Projectile.netUpdate = true;
                }
                else
                {
                    Vector2 toTarget = npc.Center - Projectile.Center;
                    if (toTarget.Length() < 10f)
                    {
                        Projectile.Kill();
                        return;
                    }
                    toTarget = toTarget.SafeNormalize(Vector2.Zero) * 6f;
                    Projectile.velocity = (Projectile.velocity * 29f + toTarget) / 30f;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }

        public override bool? CanDamage() => Projectile.alpha < 128 ? null : false;

        public override void OnKill(int timeLeft)
        {
            Projectile.ExpandHitboxBy(50);
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            for (int i = 0; i < 20; i++)
            {
                Dust smoke = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 31, 0f, 0f, 100, default, 2f)];
                smoke.velocity *= 3f;
                if (Main.rand.NextBool())
                {
                    smoke.scale = 0.5f;
                    smoke.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 45; i++)
            {
                Dust d = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100, default, 3f)];
                d.noGravity = true;
                d.velocity *= 5f;
                Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100, default, 2f)].velocity *= 2f;
            }
        }
    }

    /// <summary>
    /// Molten Amputator (MoltenAmputatorProj de 2.0.1.005, refait) : faux qui revient après 15 images ; 2 globes de lave par
    /// ennemi touché (4 en frappe furtive) ; frappe furtive : un globe toutes les 8 images en vol. Sprite de 2.0.1.005.
    /// </summary>
    public class LegacyMoltenAmputator : ModProjectile
    {
        private const int FramesBeforeReturning = 15;
        private const int FramesPerBlob = 8;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 74;
            Projectile.height = 74;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
            Projectile.timeLeft = 180;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }

        private void SpawnBlobs(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Unit() * Main.rand.Next(70, 101) * 0.1f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<LegacyMoltenBlob>(),
                    (int)(Projectile.damage * 0.25), 0f, Projectile.owner);
            }
        }

        public override void AI()
        {
            if (Projectile.Calamity().stealthStrike && Main.myPlayer == Projectile.owner)
            {
                if (Projectile.ai[1] == 0f)
                    Projectile.ai[1] = FramesPerBlob;
                else if (--Projectile.ai[1] <= 0f)
                {
                    SpawnBlobs(1);
                    Projectile.ai[1] = FramesPerBlob;
                }
            }
            if (Projectile.ai[0] == 0f)
                Projectile.spriteDirection = Projectile.direction;
            Lighting.AddLight(Projectile.Center, 0.65f, 0.45f, 0f);
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 8;
                SoundEngine.PlaySound(SoundID.Item7, Projectile.position);
            }
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] == FramesBeforeReturning)
                Projectile.netUpdate = true;
            if (Projectile.ai[0] >= FramesBeforeReturning)
            {
                Player owner = Main.player[Projectile.owner];
                float distance = Projectile.Distance(owner.Center);
                if (distance > 3000f)
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 wanted = (owner.Center - Projectile.Center) / Math.Max(distance, 1f) * 42f;
                Projectile.velocity.X = LegacyRogueBoomerang.Approach(Projectile.velocity.X, wanted.X, 1.15f);
                Projectile.velocity.Y = LegacyRogueBoomerang.Approach(Projectile.velocity.Y, wanted.Y, 1.15f);
                if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(owner.Hitbox))
                    Projectile.Kill();
            }
            Projectile.rotation += (Projectile.spriteDirection <= 0 ? -1f : 1f) * 0.38f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner == Main.myPlayer)
                SpawnBlobs(Projectile.Calamity().stealthStrike ? 4 : 2);
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            for (int k = 0; k < 10; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 244, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }
    }

    /// <summary>Globe de lave de la Molten Amputator (MoltenBlobThrown de 2.0.1.005, retiré) : tombe, reste au sol 3 s, touche une fois.</summary>
    public class LegacyMoltenBlob : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            Projectile.velocity.X *= 0.95f;
            if (Projectile.wet || Projectile.lavaWet)
                Projectile.velocity.Y = 0f;
            else
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.1f, 5f);
            if (++Projectile.frameCounter > 6)
            {
                Projectile.frame = (Projectile.frame + 1) % 2;
                Projectile.frameCounter = 0;
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override Color? GetAlpha(Color lightColor) => new Color(250, 150, 0, Projectile.alpha);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
            Projectile.ExpandHitboxBy(10);
            for (int i = 0; i < 3; i++)
            {
                Dust d = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 244, 0f, 0f, 100, default, 2f)];
                if (Main.rand.NextBool())
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 5; i++)
            {
                Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 244, 0f, 0f, 100, default, 3f)].noGravity = true;
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 244, 0f, 0f, 100, default, 2f);
            }
        }
    }
}
