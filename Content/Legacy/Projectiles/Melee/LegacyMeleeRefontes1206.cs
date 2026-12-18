// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Melee
{
    // 2.0.1.005 projectiles of the melee weapons Calamity has remade since (batches of 06/12, 168 and later; Full Fandom,
    // Common/Legacy/FullFandomRefontesMelee.cs).

    /// <summary>
    /// Abyss Blade trident (DepthOrb from 2.0.1.005, removed): short beam (1/2 s), one enemy, Crush Depth 2 s; explodes
    /// at the end of its path or on a block (64 px area, half damage). Old sprite ("Depth Trident" on the page).
    /// </summary>
    public class LegacyDepthOrb : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 30;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0f, 0.5f);
            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 33, 0f, 0f, 100, default, 0.6f);
            d.noGravity = true;
            d.velocity = d.velocity * 0.5f + Projectile.velocity * 0.1f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 25)
                return false;
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(50, 50, 255, Projectile.alpha);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 64;
            Projectile.Center = Projectile.position;
            for (int i = 0; i < 30; i++)
            {
                Vector2 velocity = new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)).SafeNormalize(Vector2.UnitY) * Main.rand.Next(3, 9);
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 33, 0f, 0f, 100, default, 1.2f);
                d.noGravity = true;
                d.position = Projectile.Center + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                d.velocity = velocity;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile.maxPenetrate = Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.damage /= 2;
            Projectile.Damage();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 120);
    }

    /// <summary>
    /// Boomerang hammers from 2.0.1.005 (FallenPaladinsHammerProj, GalaxySmasherHammer; remade): spin, go through
    /// blocks and enemies, come back to the player after a fixed time (acceleration 3.2, disappear beyond 3000 px).
    /// </summary>
    public abstract class LegacyReturningHammer : ModProjectile
    {
        protected abstract float ReboundTime { get; }
        protected abstract float ReturnSpeed { get; }
        protected abstract float RotationIncrement { get; }

        public override void AI()
        {
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 8;
                SoundEngine.PlaySound(SoundID.Item7, Projectile.position);
            }
            if (Projectile.ai[0] == 0f)
            {
                if (++Projectile.ai[1] >= ReboundTime)
                {
                    Projectile.ai[0] = 1f;
                    Projectile.ai[1] = 0f;
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                Player owner = Main.player[Projectile.owner];
                Vector2 toPlayer = owner.Center - Projectile.Center;
                float distance = toPlayer.Length();
                if (distance > 3000f)
                {
                    Projectile.Kill();
                    return;
                }
                Vector2 ideal = toPlayer * (ReturnSpeed / Math.Max(distance, 1f));
                const float acceleration = 3.2f;
                if (Projectile.velocity.X < ideal.X)
                    Projectile.velocity.X += Projectile.velocity.X < 0f && ideal.X > 0f ? 2f * acceleration : acceleration;
                else if (Projectile.velocity.X > ideal.X)
                    Projectile.velocity.X -= Projectile.velocity.X > 0f && ideal.X < 0f ? 2f * acceleration : acceleration;
                if (Projectile.velocity.Y < ideal.Y)
                    Projectile.velocity.Y += Projectile.velocity.Y < 0f && ideal.Y > 0f ? 2f * acceleration : acceleration;
                else if (Projectile.velocity.Y > ideal.Y)
                    Projectile.velocity.Y -= Projectile.velocity.Y > 0f && ideal.Y < 0f ? 2f * acceleration : acceleration;
                if (Main.myPlayer == Projectile.owner && Projectile.Hitbox.Intersects(owner.Hitbox))
                    Projectile.Kill();
            }
            Projectile.rotation += RotationIncrement;
            Effects();
        }

        protected virtual void Effects()
        {
        }
    }

    /// <summary>
    /// Fallen Paladin's Hammer (FallenPaladinsHammerProj from 2.0.1.005): comes back after 30 updates; Brimstone Flames 4 s
    /// and small explosion (Calamity's FuckYou, same damage, On Fire! 3 s as in 2.0.1.005) on each hit. Weapon sprite.
    /// </summary>
    public class LegacyFallenPaladinsHammer : LegacyReturningHammer
    {
        public override string Texture => "CalamityMod/Items/Weapons/Melee/FallenPaladinsHammer";
        protected override float ReboundTime => 30f;
        protected override float ReturnSpeed => 16f;
        protected override float RotationIncrement => 0.5f;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 62;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 2;
        }

        protected override void Effects() => Lighting.AddLight(Projectile.Center, 0.35f, 0.35f, 0f);

        public override Color? GetAlpha(Color lightColor) => new Color(250, 250, 250, 50);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 240);
            Explode();
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 240);
            Explode();
        }

        private void Explode()
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            Projectile explosion = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CalamityMod.Projectiles.Typeless.FuckYou>(),
                Projectile.damage, Projectile.knockBack, Projectile.owner, 0f, 0.85f + Main.rand.NextFloat() * 1.15f);
            explosion.DamageType = DamageClass.MeleeNoSpeed;
            explosion.GetGlobalProjectile<LegacyHitDebuffs>().Add(BuffID.OnFire, 180);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>
    /// Galaxy Smasher (GalaxySmasherHammer from 2.0.1.005): very fast (3 extra updates), comes back after 26; on each
    /// hit, God Slayer Inferno 8 s (page; 4 s in the code), purple dust explosion and 5 Nebula lasers (page; 3
    /// in the code) at 20% damage that converge on the target (On Fire! 3 s, Frostburn 1.5 s as in 2.0.1.005). Old
    /// weapon sprite.
    /// </summary>
    public class LegacyGalaxySmasher : LegacyReturningHammer
    {
        protected override float ReboundTime => 26f;
        protected override float ReturnSpeed => 18f;
        protected override float RotationIncrement => 0.22f;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 62;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }

        protected override void Effects()
        {
            DrawOffsetX = -12;
            DrawOriginOffsetY = -5;
            for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, Main.rand.NextBool(6) ? 112 : 173);
                d.noGravity = true;
                d.velocity = Vector2.Zero;
                d.scale = 0.8f + Main.rand.NextFloat(0.6f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 480);
            Strike(target.Center);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 480);
            Strike(target.Center);
        }

        private void Strike(Vector2 targetPos)
        {
            Vector2 corner = targetPos - new Vector2(6f);
            int sets = Main.rand.Next(5, 8);
            for (int i = 0; i < sets; i++)
            {
                Dust orb = Dust.NewDustDirect(corner, 12, 12, 112);
                orb.noGravity = true;
                orb.velocity *= 4f;
                orb.scale = 1.2f + Main.rand.NextFloat(1f);
                for (int j = 0; j < 6; j++)
                {
                    Dust sparkle = Dust.NewDustDirect(corner, 12, 12, 173);
                    sparkle.noGravity = true;
                    sparkle.velocity = Main.rand.NextVector2Unit() * Main.rand.NextFloat(10f, 18f);
                    sparkle.scale = 0.8f + Main.rand.NextFloat(1.1f);
                }
            }
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = 0; i < 5; i++)
            {
                Vector2 direction = Main.rand.NextVector2Unit();
                Projectile laser = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), targetPos + direction * Main.rand.NextFloat(260f, 270f), direction * -Main.rand.NextFloat(15f, 18f),
                    ModContent.ProjectileType<CalamityMod.Projectiles.Melee.NebulaShot>(), (int)(0.2f * Projectile.damage), 2.5f, Projectile.owner);
                laser.DamageType = DamageClass.MeleeNoSpeed;
                laser.tileCollide = false;
                laser.timeLeft = 30;
                laser.GetGlobalProjectile<LegacyHitDebuffs>().Add(BuffID.OnFire, 180).Add(BuffID.Frostburn, 90);
            }
        }
    }

    /// <summary>
    /// 2.0.1.005 debuffs added to the reused Calamity projectiles that no longer inflict them (FuckYou explosion,
    /// NebulaShot lasers), only when our 2.0.1.005 weapons fire them.
    /// </summary>
    public class LegacyHitDebuffs : GlobalProjectile
    {
        private System.Collections.Generic.List<(int buff, int time)> buffs;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
            entity.type == ModContent.ProjectileType<CalamityMod.Projectiles.Typeless.FuckYou>()
            || entity.type == ModContent.ProjectileType<CalamityMod.Projectiles.Melee.NebulaShot>();

        public LegacyHitDebuffs Add(int buff, int time)
        {
            (buffs ??= new()).Add((buff, time));
            return this;
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (buffs != null)
                foreach (var (buff, time) in buffs)
                    target.AddBuff(buff, time);
        }

        public override void OnHitPlayer(Projectile projectile, Player target, Player.HurtInfo info)
        {
            if (buffs != null)
                foreach (var (buff, time) in buffs)
                    target.AddBuff(buff, time);
        }
    }

    /// <summary>
    /// Feralthorn Claymore thorn pillar (ThornBase from 2.0.1.005, remade): thorn that grows segment by segment (Vilethorn
    /// AI), 6 segments then a tip (<see cref="LegacyThornTip"/>), one enemy. Calamity's sprites (unchanged).
    /// </summary>
    public class LegacyThornBase : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/ThornBase";

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.aiStyle = ProjAIStyleID.Vilethorn;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.ai[0] == 0f)
            {
                Projectile.alpha -= 50;
                if (Projectile.alpha > 0)
                    return;
                Projectile.alpha = 0;
                Projectile.ai[0] = 1f;
                if (Projectile.ai[1] == 0f)
                {
                    Projectile.ai[1] += 1f;
                    Projectile.position += Projectile.velocity;
                }
                if (Main.myPlayer == Projectile.owner)
                {
                    int type = Projectile.ai[1] >= 6f ? ModContent.ProjectileType<LegacyThornTip>() : Type;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + Projectile.velocity, Projectile.velocity, type, Projectile.damage, Projectile.knockBack,
                        Projectile.owner, 0f, Projectile.ai[1] + 1f);
                }
            }
            else
            {
                if (Projectile.alpha < 170 && Projectile.alpha + 5 >= 170)
                {
                    for (int i = 0; i < 3; i++)
                        Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 18, Projectile.velocity.X * 0.025f, Projectile.velocity.Y * 0.025f, 170, default, 1.2f);
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 14, 0f, 0f, 170, default, 1.1f);
                }
                Projectile.alpha += 3;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
        }
    }

    /// <summary>Tip of the thorn pillar (ThornTip from 2.0.1.005, removed; VilethornTip AI). Calamity's sprite.</summary>
    public class LegacyThornTip : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/ThornTip";

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.aiStyle = ProjAIStyleID.Vilethorn;
            AIType = ProjectileID.VilethornTip;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Melee;
        }
    }

    /// <summary>
    /// Greentide tooth (GreenWater from 2.0.1.005, remade): falls from the sky toward the cursor, goes through blocks, one
    /// enemy; Poisoned and Venom 5 s (page; 3 s and 1.5 s in the code). Calamity's sprite (unchanged).
    /// </summary>
    public class LegacyGreenWater : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/GreenWater";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0.25f, 0.5f);
            Projectile.rotation = Projectile.velocity.ToRotation() + 0.785f;
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item21, Projectile.position);
                Projectile.localAI[0] = 1f;
            }
            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 5, 0f, 0f, 100, default, 1f);
            d.noGravity = true;
            d.velocity = d.velocity * 0.5f + Projectile.velocity * 0.1f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 145)
                return false;
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            for (int i = 4; i < 31; i++)
            {
                Vector2 offset = Projectile.oldVelocity * (30f / i);
                Dust d = Dust.NewDustDirect(Projectile.oldPosition - offset, 8, 8, 5, Projectile.oldVelocity.X, Projectile.oldVelocity.Y, 100, default, 1.8f);
                d.noGravity = true;
                d.velocity *= 0.5f;
                Dust.NewDustDirect(Projectile.oldPosition - offset, 8, 8, 5, Projectile.oldVelocity.X, Projectile.oldVelocity.Y, 100, default, 1.4f).velocity *= 0.05f;
            }
        }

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
    /// Mirror Blade shard (MirrorBlast from 2.0.1.005, since remade into shield shards): starts at 9, speeds up to 18 and,
    /// between 1/2 s and 2 s, curves toward the player ("moves according to the player's movements", page); one enemy,
    /// 5 s. Old sprite.
    /// </summary>
    public class LegacyMirrorBlast : ModProjectile
    {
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
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            // 2.0.1.005: toward the nearest player; here the owner (same in single player, docs/decisions.md)
            Player owner = Main.player[Projectile.owner];
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] < 110f && Projectile.ai[1] > 30f && owner.active && !owner.dead)
            {
                float speed = Projectile.velocity.Length();
                Vector2 toward = (owner.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * speed;
                Projectile.velocity = ((Projectile.velocity * 24f + toward) / 25f).SafeNormalize(Vector2.UnitY) * speed;
            }
            if (Projectile.velocity.Length() < 18f)
                Projectile.velocity *= 1.02f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0f, 0.35f, 0.35f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 295)
                return false;
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }
    }

    /// <summary>
    /// Demonic scythe of the Forbidden and True Forbidden Oathblade (ForbiddenOathbladeProjectile from 2.0.1.005, removed; its
    /// sprite stayed in Calamity): Demon Scythe AI, stopped by blocks, 3 enemies (pierces "two more targets",
    /// page), On Fire! 3 s and Shadowflame 1.5 s.
    /// </summary>
    public class LegacyForbiddenScythe : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/ForbiddenOathbladeProjectile";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 46;
            Projectile.height = 46;
            Projectile.aiStyle = ProjAIStyleID.Sickle;
            AIType = ProjectileID.DemonScythe;
            Projectile.alpha = 100;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = true;
            Projectile.penetrate = 3;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.35f, 0f, 0.35f);
            if (Main.rand.NextBool(3))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 173, Projectile.velocity.X * 0.25f, Projectile.velocity.Y * 0.25f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.ShadowFlame, 90);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }
    }

    /// <summary>
    /// Devil's Devastation scythe ("Devil's Scythe" on the page; Oathblade from 2.0.1.005, removed): like the scythe of the
    /// Oathblades, but bigger and a single enemy. Old sprite.
    /// </summary>
    public class LegacyOathblade : LegacyForbiddenScythe
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/Melee/LegacyOathblade";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 58;
            Projectile.height = 58;
            Projectile.penetrate = 1;
            Projectile.usesIDStaticNPCImmunity = false;
        }
    }

    /// <summary>
    /// Devil's Devastation pitchfork ("Devil's Pitchfork" on the page; DemonBlast from 2.0.1.005, removed): very fast (5
    /// updates per frame), goes through blocks, one enemy, Shadowflame 1.5 s and On Fire! 3 s. Old sprite.
    /// </summary>
    public class LegacyDemonBlast : ModProjectile
    {
        private static int RandomDust() => Utils.SelectRandom(Main.rand, 173, (int)CalamityMod.Dusts.CalamityDusts.Brimstone, 172);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 5;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.alpha = 180;
            Projectile.timeLeft = 300;
        }

        private bool InTile() => WorldGen.SolidTile(Framing.GetTileSafely((int)Projectile.position.X / 16, (int)Projectile.position.Y / 16));

        public override void AI()
        {
            if (Projectile.position.HasNaNs())
            {
                Projectile.Kill();
                return;
            }
            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, RandomDust());
            d.position = Projectile.Center;
            d.velocity = Vector2.Zero;
            d.noGravity = true;
            d.noLight = InTile();
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            bool inTile = InTile();
            for (int i = 0; i < 4; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, RandomDust(), 0f, 0f, 100, default, 1.5f);
            for (int i = 0; i < 4; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, RandomDust(), 0f, 0f, 0, default, 2.5f);
                d.noGravity = true;
                d.velocity *= 3f;
                d.noLight = inTile;
                d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, RandomDust(), 0f, 0f, 100, default, 1.5f);
                d.velocity *= 2f;
                d.noGravity = true;
                d.noLight = inTile;
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, Projectile.alpha);

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 90);
            target.AddBuff(BuffID.OnFire, 180);
        }
    }

    /// <summary>
    /// Gilded Proboscis spear (GildedProboscisProj from 2.0.1.005; today it is the held sword): standard spear that
    /// gives back 1 HP on each hit (not on enemies that do not heal, nor under Moon Bite). Sprite stayed in Calamity.
    /// </summary>
    public class LegacyGildedProboscis : CalamityMod.Projectiles.BaseProjectiles.BaseSpearProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/Spears/GildedProboscisProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.timeLeft = 90;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
        }

        public override float InitialSpeed => 3f;
        public override float ReelbackSpeed => 2.4f;
        public override float ForwardSpeed => 0.95f;

        public override void ExtraBehavior()
        {
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 60, Projectile.direction * 2, 0f, 150).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            if (!target.canGhostHeal || player.moonLeech)
                return;
            player.statLife = Math.Min(player.statLifeMax2, player.statLife + 1);
            player.HealEffect(1);
        }
    }

    /// <summary>
    /// Insidious Impaler spear (InsidiousImpalerProj from 2.0.1.005, removed): standard spear that throws a harpoon (50%
    /// damage) just before coming back; Sulphuric Poisoning and Venom 6 s (page). Old sprite.
    /// </summary>
    public class LegacyInsidiousImpaler : CalamityMod.Projectiles.BaseProjectiles.BaseSpearProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 90;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override float InitialSpeed => 3f;
        public override float ReelbackSpeed => 1.1f;
        public override float ForwardSpeed => 0.95f;

        public override Action<Projectile> EffectBeforeReelback => proj =>
        {
            if (proj.owner == Main.myPlayer)
                Projectile.NewProjectile(proj.GetSource_FromThis(), proj.Center + proj.velocity, proj.velocity * 3.5f, ModContent.ProjectileType<LegacyInsidiousHarpoon>(),
                    (int)(proj.damage * 0.5f), proj.knockBack * 0.85f, proj.owner);
        };

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 360);
            target.AddBuff(BuffID.Venom, 360);
        }
    }

    /// <summary>
    /// Insidious Impaler harpoon (InsidiousHarpoon from 2.0.1.005, since remade into toxic clouds): sticks into an
    /// enemy (8 hits) or a block (5 s), then explodes (50 px area); Sulphuric Poisoning and Venom 6 s (page). Sprite
    /// stayed in Calamity.
    /// </summary>
    public class LegacyInsidiousHarpoon : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/InsidiousHarpoon";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 8;
            Projectile.alpha = 255;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20 * Projectile.extraUpdates;
            Projectile.tileCollide = true;
        }

        private static int RandomDust() => Main.rand.NextBool(3) ? 46 : 171;

        public override void AI()
        {
            Projectile.alpha = Math.Max(0, Projectile.alpha - 25);
            if (Main.rand.NextBool(9))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, RandomDust(), Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
            if (Projectile.ai[0] == 0f)
            {
                Projectile.spriteDirection = Projectile.direction = (Projectile.velocity.X > 0).ToDirectionInt();
                Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0f : MathHelper.Pi);
                Projectile.rotation += Projectile.spriteDirection * MathHelper.ToRadians(45f);
            }
            Projectiles.Ranged.LegacySticky.StickyProjAI(Projectile, 15);
            if (Projectile.ai[0] == 2f)
                Projectile.velocity = Vector2.Zero;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => Projectiles.Ranged.LegacySticky.ModifyHitNPCSticky(Projectile, 20);

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.ai[0] = 2f;
            Projectile.timeLeft = 300;
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 50;
            Projectile.Center = Projectile.position;
            if (Projectile.owner == Main.myPlayer)
                Projectile.Damage();
            for (int i = 0; i < 15; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, RandomDust(), 0f, 0f, 100, default, 1.2f);
                d.velocity *= 3f;
                if (Main.rand.NextBool())
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 30; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, RandomDust(), 0f, 0f, 100, default, 1.7f);
                d.noGravity = true;
                d.velocity *= 5f;
                d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, RandomDust(), 0f, 0f, 100, default, 1f);
                d.velocity *= 2f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 2);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 360);
            target.AddBuff(BuffID.Venom, 360);
        }
    }

    /// <summary>
    /// Lacerator yoyo (LaceratorYoyo from 2.0.1.005; the blood saw and the healing orbs came later): infinite
    /// duration, 35-tile range, speed 18, no projectile; each hit advances the player's natural regeneration
    /// counter (+2, reset when hit: "+2 life regeneration", page). Sprite stayed in Calamity.
    /// </summary>
    public class LegacyLaceratorYoyo : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/Yoyos/LaceratorYoyo";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = -1f;
            ProjectileID.Sets.YoyosMaximumRange[Type] = 560f;
            ProjectileID.Sets.YoyosTopSpeed[Type] = 18f;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.width = Projectile.height = 16;
            Projectile.scale = 1.1f;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.MaxUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }

        public override void AI()
        {
            if ((Projectile.position - Main.player[Projectile.owner].position).Length() > 3200f)
                Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            if (!target.canGhostHeal || player.moonLeech)
                return;
            player.lifeRegenTime += 2;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>
    /// Projectiles of the Greatswords of Judgement and of Blah (2.0.1.005: JudgementProj, JudgementBlah, WhiteOrb(Blah),
    /// WhiteBoltAura(Blah), Whiterain(Blah), removed). White version (Judgement) or rainbow version (Blah).
    /// </summary>
    public static class LegacyJudgement
    {
        public static Color Disco => new(Main.DiscoR, Main.DiscoG, Main.DiscoB);

        public static void Light(Projectile projectile, bool rainbow)
        {
            if (rainbow)
                Lighting.AddLight(projectile.Center, Main.DiscoR / 200f, Main.DiscoG / 200f, Main.DiscoB / 200f);
            else
                Lighting.AddLight(projectile.Center, 0.2f, 0.2f, 0.2f);
        }

        public static void TrailDust(Projectile projectile, bool rainbow, int count = 2)
        {
            for (int i = 0; i < count; i++)
            {
                Dust d = rainbow ? Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, 66, 0f, 0f, 100, Disco, 1f)
                    : Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, 91, 0f, 0f, 100, default, 1.25f);
                d.noGravity = true;
                d.velocity *= 0.5f;
                d.velocity += projectile.velocity * 0.1f;
            }
        }

        /// <summary>Every 5 frames, two orbs on either side of the projectile (perpendicular to its path).</summary>
        public static void SideOrbs(Projectile projectile, ref int timer, int orbType, float speed)
        {
            if (--timer > 0)
                return;
            timer = 5;
            if (projectile.owner != Main.myPlayer)
                return;
            double angle = Math.Atan2(projectile.velocity.X, projectile.velocity.Y) - MathHelper.ToRadians(90f);
            Vector2 side = new((float)Math.Sin(angle) * speed, (float)Math.Cos(angle) * speed);
            Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, side, orbType, projectile.damage, projectile.knockBack, projectile.owner);
            Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, -side, orbType, projectile.damage, projectile.knockBack, projectile.owner);
        }
    }

    /// <summary>Greatsword of Judgement: small invisible orb (white trail), pierces everything, 1 s, seeks an enemy within 200 px.</summary>
    public class LegacyJudgementOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        private int orbTimer = 5;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            // 2.0.1.005: speed 5 x 0.1 for the side orbs
            LegacyJudgement.SideOrbs(Projectile, ref orbTimer, ModContent.ProjectileType<LegacyWhiteOrb>(), 0.5f);
            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.5f);
            LegacyJudgement.TrailDust(Projectile, false);
            CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 200f, 9f, 20f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item122, Projectile.position);
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(0f, 100f), Vector2.Zero, ModContent.ProjectileType<LegacyWhiteBoltAura>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
        }
    }

    /// <summary>Greatsword of Blah: rainbow sword (Blah Beam), one enemy, 2 s (4 updates), seeks an enemy within 200 px.</summary>
    public class LegacyJudgementBlah : ModProjectile
    {
        private int orbTimer = 5;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.extraUpdates = 3;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
            if (Projectile.ai[1] == 0f)
            {
                Projectile.ai[1] = 1f;
                SoundEngine.PlaySound(SoundID.Item60, Projectile.position);
            }
            // Pulsing (size and transparency)
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.scale -= 0.02f;
                Projectile.alpha += 30;
                if (Projectile.alpha >= 250)
                {
                    Projectile.alpha = 255;
                    Projectile.localAI[0] = 1f;
                }
            }
            else
            {
                Projectile.scale += 0.02f;
                Projectile.alpha -= 30;
                if (Projectile.alpha <= 0)
                {
                    Projectile.alpha = 0;
                    Projectile.localAI[0] = 0f;
                }
            }
            LegacyJudgement.Light(Projectile, true);
            LegacyJudgement.SideOrbs(Projectile, ref orbTimer, ModContent.ProjectileType<LegacyWhiteOrbBlah>(), 0.6f);
            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 66, 0f, 0f, 100, LegacyJudgement.Disco, 0.6f);
            d.noGravity = true;
            d.velocity = d.velocity * 0.5f + Projectile.velocity * 0.1f;
            CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 200f, 10f, 20f);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB, Projectile.alpha);

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 115)
                return false;
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
            for (int i = 0; i < 2; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 66, 0f, 0f, 100, LegacyJudgement.Disco, 1.5f).noGravity = true;
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 66, 0f, 0f, 100, LegacyJudgement.Disco, 2.5f);
                d.noGravity = true;
                d.velocity *= 3f;
                d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 66, 0f, 0f, 100, LegacyJudgement.Disco, 1.5f);
                d.velocity *= 2f;
                d.noGravity = true;
            }
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(0f, 100f), Vector2.Zero, ModContent.ProjectileType<LegacyWhiteBoltAuraBlah>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
        }
    }

    /// <summary>Side orb: invisible (trail), one enemy, 1 s.</summary>
    public class LegacyWhiteOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected virtual bool Rainbow => false;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.extraUpdates = Rainbow ? 2 : 1;
            Projectile.penetrate = 1;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            LegacyJudgement.Light(Projectile, Rainbow);
            LegacyJudgement.TrailDust(Projectile, Rainbow);
        }
    }

    public class LegacyWhiteOrbBlah : LegacyWhiteOrb
    {
        protected override bool Rainbow => true;
    }

    /// <summary>
    /// Invisible cloud (100 px wide) 100 px above the spot where the orb disappeared: drops a raindrop every
    /// 13 frames for 10 s (Blah: 20 s). Only one per player: the oldest fades away when another appears.
    /// </summary>
    public class LegacyWhiteBoltAura : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected virtual bool Rainbow => false;

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 2;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Rainbow ? 1200 : 600;
        }

        public override void AI()
        {
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] >= 7200f)
            {
                Projectile.alpha += 5;
                if (Projectile.alpha > 255)
                    Projectile.Kill();
            }
            else if (++Projectile.ai[0] > 12f)
            {
                Projectile.ai[0] = 0f;
                if (Projectile.owner == Main.myPlayer)
                {
                    float x = Projectile.position.X + 14f + Main.rand.Next(Projectile.width - 28);
                    float y = Projectile.position.Y + Projectile.height + 4f;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), x, y, 0f, Rainbow ? 10f : 5f,
                        Rainbow ? ModContent.ProjectileType<LegacyWhiterainBlah>() : ModContent.ProjectileType<LegacyWhiterain>(), Projectile.damage, 0f, Projectile.owner);
                }
            }
            // Only one cloud per player: the oldest reaches the end of its life
            if (++Projectile.localAI[0] >= 10f)
            {
                Projectile.localAI[0] = 0f;
                int count = 0, oldest = -1;
                float oldestAge = 0f;
                foreach (Projectile p in Main.ActiveProjectiles)
                {
                    if (p.owner == Projectile.owner && p.type == Type && p.ai[1] < 3600f)
                    {
                        count++;
                        if (p.ai[1] > oldestAge)
                        {
                            oldest = p.whoAmI;
                            oldestAge = p.ai[1];
                        }
                    }
                }
                if (count > 1 && oldest >= 0)
                {
                    Main.projectile[oldest].ai[1] = 36000f;
                    Main.projectile[oldest].netUpdate = true;
                }
            }
        }
    }

    public class LegacyWhiteBoltAuraBlah : LegacyWhiteBoltAura
    {
        protected override bool Rainbow => true;
    }

    /// <summary>Raindrop: invisible (trail), goes through blocks, 2 enemies, 2 s (Blah: 3 s), seeks an enemy within 200 px.</summary>
    public class LegacyWhiterain : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected virtual bool Rainbow => false;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.extraUpdates = Rainbow ? 2 : 1;
            Projectile.penetrate = 2;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Rainbow ? 180 : 120;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            if (Projectile.ai[1] == 0f)
            {
                Projectile.ai[1] = 1f;
                SoundEngine.PlaySound(SoundID.Item125, Projectile.Center);
            }
            LegacyJudgement.Light(Projectile, Rainbow);
            LegacyJudgement.TrailDust(Projectile, Rainbow);
            CalamityUtils.HomeInOnNPC(Projectile, true, 200f, 12f, 20f);
        }
    }

    public class LegacyWhiterainBlah : LegacyWhiterain
    {
        protected override bool Rainbow => true;
    }

    /// <summary>
    /// Crescent Moon flail (CrescentMoonFlail from 2.0.1.005, since remade): Solar Eruption-style whip that goes through
    /// blocks, Nightwither 4 s; every 6 frames, leaves a moon at 40% damage (page; 18% in the code). Sprite stayed
    /// in Calamity.
    /// </summary>
    public class LegacyCrescentMoonFlail : BaseProjectiles.LegacyWhipProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/CrescentMoonFlail";
        private int moonCounter = 6;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }

        public override Color SpecialDrawColor => default;
        public override int ExudeDustType => 176;
        public override int WhipDustType => 176;
        public override int HandleHeight => 56;
        public override int BodyType1StartY => 60;
        public override int BodyType1SectionHeight => 22;
        public override int BodyType2StartY => 86;
        public override int BodyType2SectionHeight => 18;
        public override int TailStartY => 108;
        public override int TailHeight => 50;

        public override void ExtraBehavior()
        {
            if (moonCounter > 0)
                moonCounter--;
            if (moonCounter > 0 || Projectile.owner != Main.myPlayer)
                return;
            Player player = Main.player[Projectile.owner];
            Vector2 hand = Main.OffsetsPlayerOnhand[player.bodyFrame.Y / 56] * 2f;
            if (player.direction != 1)
                hand.X = player.bodyFrame.Width - hand.X;
            if (player.gravDir != 1f)
                hand.Y = player.bodyFrame.Height - hand.Y;
            hand -= new Vector2(player.bodyFrame.Width - player.width, player.bodyFrame.Height - 42) / 2f;
            Vector2 at = player.RotatedRelativePoint(player.position + hand, true) + Projectile.velocity;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<LegacyCrescentMoonProj>(), (int)(Projectile.damage * 0.4f), 0f, Projectile.owner);
            moonCounter = 6;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Nightwither>(), 240);
            Projectile.localAI[1] = 4f;
        }
    }

    /// <summary>
    /// Crescent Moon moon (CrescentMoonProj from 2.0.1.005): Death Sickle AI, goes through blocks, 5 enemies, 3 s,
    /// seeks an enemy within 375 px; Nightwither 3 s. Sprite stayed in Calamity.
    /// </summary>
    public class LegacyCrescentMoonProj : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/CrescentMoonProj";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 50;
            Projectile.alpha = 100;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.tileCollide = false;
            Projectile.penetrate = 5;
            Projectile.timeLeft = 180;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.extraUpdates = 1;
            Projectile.aiStyle = ProjAIStyleID.Sickle;
            AIType = ProjectileID.DeathSickle;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0f, 0.6f);
            if (Projectile.soundDelay == 0)
            {
                Projectile.soundDelay = 30 + Main.rand.Next(50);
                if (Main.rand.NextBool(10))
                    SoundEngine.PlaySound(SoundID.Item9, Projectile.position);
            }
            CalamityUtils.HomeInOnNPC(Projectile, true, 375f, 12f, 20f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 180);
    }

    /// <summary>
    /// Excelsus spinning blades (ExcelsusMain / Blue / Pink from 2.0.1.005, removed): speed up to a speed
    /// specific to each color, 3 enemies; on the first hit or on a block, slow down and fade away (85 frames). Old
    /// sprites and glows.
    /// </summary>
    public abstract class LegacyExcelsusBlade : ModProjectile
    {
        protected abstract float MaxSpeed { get; }
        protected abstract int DustType();
        protected abstract void Debuffs(NPC target);

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 300;
            Projectile.alpha = 100;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        private float Speed => Math.Abs(Projectile.velocity.X) + Math.Abs(Projectile.velocity.Y);

        public override void AI()
        {
            if (Speed < MaxSpeed && Projectile.timeLeft > 85)
                Projectile.velocity *= 1.05f;
            if (Speed > 0f && Projectile.timeLeft <= 85)
                Projectile.velocity *= 0.98f;
            Projectile.rotation += Speed * 0.02f;
            if (Main.rand.NextBool(8))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, DustType(), Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.tileCollide = false;
            if (Projectile.timeLeft > 85)
                Projectile.timeLeft = 85;
            return false;
        }

        private Color FadeColor(Color full)
        {
            if (Projectile.timeLeft >= 85)
                return full;
            byte b = (byte)(Projectile.timeLeft * 3);
            return new Color(b, b, b, (byte)(100f * (b / 255f)));
        }

        public override Color? GetAlpha(Color lightColor) => FadeColor(default);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void PostDraw(Color lightColor)
        {
            Texture2D glow = ModContent.Request<Texture2D>(Texture + "Glow").Value;
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, FadeColor(new Color(255, 255, 255, 100)), Projectile.rotation, new Vector2(39f, 46f), Projectile.scale, SpriteEffects.None, 0);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.timeLeft > 85)
                Projectile.timeLeft = 85;
            Debuffs(target);
        }
    }

    /// <summary>Main blade: speed 20, On Fire! 3 s and Frostburn 1.5 s.</summary>
    public class LegacyExcelsusMain : LegacyExcelsusBlade
    {
        protected override float MaxSpeed => 20f;
        protected override int DustType() => Main.rand.NextBool(3) ? 56 : 242;
        protected override void Debuffs(NPC target)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.Frostburn, 90);
        }
    }

    /// <summary>Blue blade: speed 16, Frostburn 3 s.</summary>
    public class LegacyExcelsusBlue : LegacyExcelsusBlade
    {
        protected override float MaxSpeed => 16f;
        protected override int DustType() => 56;
        protected override void Debuffs(NPC target) => target.AddBuff(BuffID.Frostburn, 180);
    }

    /// <summary>Pink blade: speed 24, On Fire! 4 s.</summary>
    public class LegacyExcelsusPink : LegacyExcelsusBlade
    {
        protected override float MaxSpeed => 24f;
        protected override int DustType() => 242;
        protected override void Debuffs(NPC target) => target.AddBuff(BuffID.OnFire, 240);
    }

    /// <summary>
    /// Excelsus laser fountain (LaserFountain from 2.0.1.005): invisible, 1 s; every 12 frames, a Nebula laser
    /// (350 base damage modified by melee bonuses, arrow trajectory) shoots upward, five in total.
    /// </summary>
    public class LegacyLaserFountain : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        public const int LaserBaseDamage = 350;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] < 12f)
                return;
            Projectile.localAI[0] = 0f;
            if (Projectile.owner != Main.myPlayer)
                return;
            int damage = (int)Main.player[Projectile.owner].GetTotalDamage<MeleeDamageClass>().ApplyTo(LaserBaseDamage);
            Vector2 velocity = new(Main.rand.Next(-15, 15), Main.rand.Next(-20, -10));
            int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<CalamityMod.Projectiles.Melee.NebulaShot>(), damage, Projectile.knockBack, Projectile.owner);
            if (p.WithinBounds(Main.maxProjectiles))
            {
                Main.projectile[p].DamageType = DamageClass.Melee;
                Main.projectile[p].aiStyle = ProjAIStyleID.Arrow;
            }
        }
    }

    /// <summary>
    /// Neptune's Bounty trident (NeptuneOrb from 2.0.1.005, removed; sprite of the Abyss Blade trident): pierces everything, 5 s;
    /// every 20 frames, drops a small trident downward at 50% damage; explodes on a block (64 px, same
    /// damage). Crush Depth 3 s.
    /// </summary>
    public class LegacyNeptuneOrb : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/Melee/LegacyDepthOrb";
        protected virtual int FadeIn => 295;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0f, 1f);
            if (Projectile.timeLeft % 20 == 19 && Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(0f, 15f), ModContent.ProjectileType<LegacyDepthOrb2>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
            TrailDust(Projectile);
        }

        public static void TrailDust(Projectile projectile)
        {
            Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, 33, 0f, 0f, 100, default, 0.4f);
            d.noGravity = true;
            d.velocity = d.velocity * 0.5f + projectile.velocity * 0.1f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > FadeIn)
                return false;
            Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(50, 50, 255, Projectile.alpha);

        /// <summary>Water explosion (64 px, same damage) of the Neptune's Bounty tridents.</summary>
        public static void WaterBurst(Projectile projectile)
        {
            SoundEngine.PlaySound(SoundID.Item10, projectile.position);
            projectile.position = projectile.Center;
            projectile.width = projectile.height = 64;
            projectile.Center = projectile.position;
            for (int i = 0; i <= 30; i++)
            {
                Vector2 velocity = new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)).SafeNormalize(Vector2.UnitY) * Main.rand.Next(3, 9);
                Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, 33, 0f, 0f, 100, default, 1.2f);
                d.noGravity = true;
                d.position = projectile.Center + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11));
                d.velocity = velocity;
            }
            if (projectile.owner != Main.myPlayer)
                return;
            projectile.maxPenetrate = projectile.penetrate = -1;
            projectile.usesLocalNPCImmunity = true;
            projectile.localNPCHitCooldown = 10;
            projectile.Damage();
        }

        public override void OnKill(int timeLeft) => WaterBurst(Projectile);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 180);
    }

    /// <summary>
    /// Small Neptune's Bounty trident (DepthOrb2 from 2.0.1.005): one enemy, 1 s (2 updates), seeks an enemy within
    /// 200 px, explodes (64 px, same damage); Crush Depth 3 s.
    /// </summary>
    public class LegacyDepthOrb2 : LegacyNeptuneOrb
    {
        protected override int FadeIn => 115;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0f, 0.5f);
            TrailDust(Projectile);
            CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 200f, 12f, 20f);
        }
    }

    /// <summary>
    /// Oblivion yoyo (OblivionYoyo from 2.0.1.005, since remade): infinite duration, 25-tile range, speed 16.5; fires
    /// brimstone lasers (50%) at enemies within 300 px; Brimstone Flames 4 s. Sprite stayed in Calamity.
    /// </summary>
    public class LegacyOblivionYoyo : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/Yoyos/OblivionYoyo";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = -1f;
            ProjectileID.Sets.YoyosMaximumRange[Type] = 400f;
            ProjectileID.Sets.YoyosTopSpeed[Type] = 16.5f;
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.width = Projectile.height = 16;
            Projectile.scale = 1.1f;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.MaxUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            CalamityUtils.MagnetSphereHitscan(Projectile, 300f, 6f, 48f, 5, ModContent.ProjectileType<LegacyBrimstoneLaserFriendly>(), 0.5);
            if ((Projectile.position - Main.player[Projectile.owner].position).Length() > 3200f)
                Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 240);

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>
    /// Oblivion brimstone laser (BrimstoneLaserFriendly from 2.0.1.005, removed): Death Laser AI, speeds up, one enemy;
    /// Brimstone Flames 1 s. Old sprite.
    /// </summary>
    public class LegacyBrimstoneLaserFriendly : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.DeathLaser;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.scale = 2f;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.alpha = 120;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            float light = (255 - Projectile.alpha) / 255f;
            Lighting.AddLight(Projectile.Center, light * 0.5f, light * 0.05f, light * 0.05f);
            Projectile.velocity *= 1.05f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.velocity.Y += Projectile.ai[0];
            if (Main.rand.NextBool())
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, (int)CalamityMod.Dusts.CalamityDusts.Brimstone, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, (int)CalamityMod.Dusts.CalamityDusts.Brimstone, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 60);
    }

    /// <summary>
    /// Pandemic yoyo (PandemicYoyo from 2.0.1.005, since remade): infinite duration, 28-tile range, speed 16.5; launches
    /// Calamity's Plague Seekers (75%) at enemies within 300 px; Plague 4 s. Sprite stayed in Calamity.
    /// </summary>
    public class LegacyPandemicYoyo : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/Yoyos/PandemicYoyo";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = -1f;
            ProjectileID.Sets.YoyosMaximumRange[Type] = 450f;
            ProjectileID.Sets.YoyosTopSpeed[Type] = 16.5f;
        }

        public override void SetDefaults()
        {
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.MaxUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            CalamityUtils.MagnetSphereHitscan(Projectile, 300f, 6f, 180f, 5, ModContent.ProjectileType<CalamityMod.Projectiles.Melee.PlagueSeeker>(), 0.75);
            if ((Projectile.position - Main.player[Projectile.owner].position).Length() > 3200f)
                Projectile.Kill();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Plague>(), 240);
    }

    /// <summary>
    /// The Obliterator yoyo (ObliteratorYoyo from 2.0.1.005, since remade): infinite duration, 40-tile range, speed 13;
    /// every 5 frames, a Nebula laser (50%) leaves one of its four corners toward an enemy within 300 px (bosses are
    /// targeted first); On Fire! 3 s and Frostburn 1.5 s. Sprite and glow stayed in Calamity.
    /// </summary>
    public class LegacyObliteratorYoyo : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/Yoyos/ObliteratorYoyo";
        private const int FramesPerShot = 5;
        private const int UpdatesPerFrame = 2;
        private int extraUpdateCounter;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = -1f;
            ProjectileID.Sets.YoyosMaximumRange[Type] = 640f;
            ProjectileID.Sets.YoyosTopSpeed[Type] = 13f;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.width = Projectile.height = 16;
            Projectile.scale = 1.6f;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.MaxUpdates = UpdatesPerFrame;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 3 * UpdatesPerFrame;
        }

        public override void AI()
        {
            if ((Projectile.position - Main.player[Projectile.owner].position).Length() > 3200f)
                Projectile.Kill();
            // Only once per frame despite the extra updates
            extraUpdateCounter = (extraUpdateCounter + 1) % UpdatesPerFrame;
            if (extraUpdateCounter != UpdatesPerFrame - 1)
                return;
            Lighting.AddLight(Projectile.Center, 0.8f, 0.3f, 1f);
            if (++Projectile.localAI[1] >= 4 * FramesPerShot)
                Projectile.localAI[1] = 0f;
            if (Projectile.localAI[1] % FramesPerShot != 0f)
                return;
            System.Collections.Generic.List<int> targets = [];
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.CanBeChasedBy(Projectile) && n.Distance(Projectile.Center) <= 300f && Collision.CanHit(Projectile.Center, 1, 1, n.Center, 1, 1))
                {
                    targets.Add(n.whoAmI);
                    if (n.boss)
                        for (int j = 0; j < 4; j++)
                            targets.Add(n.whoAmI);
                }
            }
            if (targets.Count == 0 || Projectile.owner != Main.myPlayer)
                return;
            Vector2 offset = Projectile.localAI[1] < FramesPerShot ? new Vector2(7, 7) : Projectile.localAI[1] < 2 * FramesPerShot ? new Vector2(-7, 7)
                : Projectile.localAI[1] < 3 * FramesPerShot ? new Vector2(-7, -7) : new Vector2(7, -7);
            NPC target = Main.npc[targets[Main.rand.Next(targets.Count)]];
            Vector2 velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 6f;
            int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + offset.RotatedBy(Projectile.rotation), velocity,
                ModContent.ProjectileType<CalamityMod.Projectiles.Melee.NebulaShot>(), (int)(Projectile.damage * 0.5f), 3f, Projectile.owner);
            if (p.WithinBounds(Main.maxProjectiles))
                Main.projectile[p].DamageType = DamageClass.MeleeNoSpeed;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }

        public override void PostDraw(Color lightColor)
        {
            Texture2D glow = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Melee/Yoyos/ObliteratorYoyoGlow").Value;
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, new Vector2(10f, 10f), 2f, SpriteEffects.None, 0);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.Frostburn, 90);
        }
    }

    /// <summary>
    /// Tumbleweed flail (TumbleweedFlail from 2.0.1.005, since remade into a mace): standard flail that comes back beyond 400 px
    /// or against a block; on the first enemy hit, the chain breaks and drops a rolling bush (same damage). Old
    /// sprite, chain stayed in Calamity.
    /// </summary>
    public class LegacyTumbleweedFlail : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Vector2 toPlayer = player.Center - Projectile.Center;
            Projectile.rotation += (Math.Abs(Projectile.velocity.X) + Math.Abs(Projectile.velocity.Y)) * 0.01f * Projectile.direction;
            if (player.dead)
            {
                Projectile.Kill();
                return;
            }
            player.itemAnimation = 10;
            player.itemTime = 10;
            Projectile.direction = toPlayer.X < 0f ? 1 : -1;
            player.ChangeDir(Projectile.direction);
            player.itemRotation = (toPlayer * -1f * Projectile.direction).ToRotation();
            Projectile.spriteDirection = toPlayer.X > 0f ? -1 : 1;
            if (Projectile.ai[0] == 0f && toPlayer.Length() > 400f)
                Projectile.ai[0] = 1f;
            if (Projectile.ai[0] == 1f || Projectile.ai[0] == 2f)
            {
                float distance = toPlayer.Length();
                if (distance > 1500f)
                {
                    Projectile.Kill();
                    return;
                }
                if (distance > 600f)
                    Projectile.ai[0] = 2f;
                Projectile.tileCollide = false;
                float speed = Projectile.ai[0] == 2f ? 40f : 20f;
                Projectile.velocity = Vector2.Normalize(toPlayer) * speed;
                if (distance < speed)
                {
                    Projectile.Kill();
                    return;
                }
            }
            if (++Projectile.ai[1] > 5f)
                Projectile.alpha = 0;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            Projectile.ai[0] = 1f;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.NPCHit11, Projectile.position);
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 mountedCenter = Main.player[Projectile.owner].MountedCenter;
            Texture2D chain = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Melee/MaceFlails/TumbleweedFlailChain").Value;
            Vector2 position = Projectile.Center;
            Vector2 origin = chain.Size() / 2f;
            float step = chain.Height;
            Vector2 toPlayer = mountedCenter - position;
            float rotation = toPlayer.ToRotation() - MathHelper.PiOver2;
            if (toPlayer.HasNaNs() || position.HasNaNs())
                return true;
            while (toPlayer.Length() >= step + 1f)
            {
                position += Vector2.Normalize(toPlayer) * step;
                toPlayer = mountedCenter - position;
                Main.spriteBatch.Draw(chain, position - Main.screenPosition, null, Lighting.GetColor((int)position.X / 16, (int)(position.Y / 16f)), rotation, origin, 1f, SpriteEffects.None, 0);
            }
            return true;
        }

        public static void TumbleDust(Projectile projectile)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath15, projectile.position);
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, 32, 0f, 0f, 100, default, 1.2f);
                d.velocity *= 3f;
                if (Main.rand.NextBool())
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 30; i++)
            {
                Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, 85, 0f, 0f, 100, default, 1.7f);
                d.noGravity = true;
                d.velocity *= 5f;
                d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, 85, 0f, 0f, 100, default, 1f);
                d.velocity *= 2f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            TumbleDust(Projectile);
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, ModContent.ProjectileType<LegacyTumbleweedRolling>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            Projectile.Kill();
        }
    }

    /// <summary>
    /// Tumbleweed rolling bush (TumbleweedRolling from 2.0.1.005, since remade): travels in a straight line while spinning,
    /// 8 enemies, 5 s. Old flail sprite.
    /// </summary>
    public class LegacyTumbleweedRolling : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Projectiles/Melee/LegacyTumbleweedFlail";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 44;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 8;
            Projectile.timeLeft = 300;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override void AI() => Projectile.rotation += Projectile.velocity.X * 0.05f;

        public override void OnKill(int timeLeft) => LegacyTumbleweedFlail.TumbleDust(Projectile);
    }

    /// <summary>
    /// Tyrant's Ultiswords blades (BlazingPhantomBlade, HyperBlade, SunlightBlade from 2.0.1.005): Death Sickle scythes
    /// (slow down, then stop), go through blocks, 5 hits. The pages: no chasing an enemy behind a wall
    /// nor from inside a wall (the old code chased through blocks).
    /// </summary>
    public abstract class LegacyTyrantBlade : ModProjectile
    {
        protected abstract int Lifetime { get; }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.aiStyle = ProjAIStyleID.Sickle;
            AIType = ProjectileID.DeathSickle;
            Projectile.alpha = 100;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.tileCollide = false;
            Projectile.penetrate = 5;
            Projectile.timeLeft = Lifetime;
            Projectile.ignoreWater = true;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            if (Projectile.timeLeft < 85)
            {
                byte b = (byte)(Projectile.timeLeft * 3);
                return new Color(b, b, b, (byte)(100f * (b / 255f)));
            }
            return new Color(255, 255, 255, 100);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }

    /// <summary>
    /// Blazing Phantom Blade (red): light homing, On Fire! (ai[0] = 1: fired by the True Tyrant's Ultisword, 3 s
    /// according to its page; 2 s for the Tyrant Yharim's Ultisword according to its own; 3 s in the old code).
    /// </summary>
    public class LegacyBlazingPhantomBlade : LegacyTyrantBlade
    {
        protected override int Lifetime => 180;

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.6f, 0f, 0f);
            CalamityUtils.HomeInOnNPC(Projectile, false, 250f, 8f, 20f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 5;
            target.AddBuff(BuffID.OnFire, Projectile.ai[0] == 1f ? 180 : 120);
        }
    }

    /// <summary>Hyper Blade (green): strong homing, cooldown of 4 per enemy, Cursed Inferno 2 s.</summary>
    public class LegacyHyperBlade : LegacyTyrantBlade
    {
        protected override int Lifetime => 300;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0f, 0.5f, 0f);
            CalamityUtils.HomeInOnNPC(Projectile, false, 300f, 10f, 10f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.CursedInferno, 120);
    }

    /// <summary>Sunlight Blade (yellow): no homing, cooldown of 3 per enemy, Holy Flames 3 s.</summary>
    public class LegacySunlightBlade : LegacyTyrantBlade
    {
        protected override int Lifetime => 180;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 3;
        }

        public override void AI() => Lighting.AddLight(Projectile.Center, 0.25f, 0.25f, 0f);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
    }
}
