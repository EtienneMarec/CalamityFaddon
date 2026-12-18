// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Ranged
{
    /// <summary>
    /// Flak Kraken (FlakKrakenGun, batch of 05/12, 143; remade by Calamity): the cannon held as long as fire is held,
    /// which slowly follows the cursor; on the first tick, it creates the reticle (LegacyFlakKrakenProj) at the cursor. Texture:
    /// the weapon's sprite in 2.0.1.005. Does not hurt by itself.
    /// </summary>
    public class LegacyFlakKrakenGun : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 152;
            Projectile.height = 58;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Vector2 center = player.RotatedRelativePoint(player.MountedCenter, true);
            Projectile.damage = (int)player.GetTotalDamage<RangedDamageClass>().ApplyTo(player.HeldItem.damage);
            Projectile.ai[0]++;

            if (Main.myPlayer == Projectile.owner)
            {
                // The cannon turns toward the cursor, with a delay
                Vector2 aim = Main.MouseWorld - center;
                Vector2 dir = aim == Vector2.Zero ? -Vector2.UnitY : Vector2.Normalize(aim);
                dir = Vector2.Normalize(Vector2.Lerp(dir, Vector2.Normalize(Projectile.velocity), 0.92f)) * player.HeldItem.shootSpeed * Projectile.scale;
                if (dir != Projectile.velocity)
                    Projectile.netUpdate = true;
                Projectile.velocity = dir;

                if (player.channel && !player.noItems && !player.CCed)
                {
                    if (Projectile.ai[0] == 1f)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<LegacyFlakKrakenProj>(),
                            Projectile.damage, Projectile.knockBack, Projectile.owner, 0f, Projectile.whoAmI);
                        Projectile.netUpdate = true;
                    }
                }
                else
                    Projectile.Kill();
            }

            if (Projectile.soundDelay <= 0)
            {
                Projectile.soundDelay = 20;
                if (Projectile.ai[0] != 1f && Projectile.ai[0] <= 500f)
                    SoundEngine.PlaySound(SoundID.Item15, Projectile.position);
            }

            Projectile.position = center - Projectile.Size / 2f;
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.Pi : 0f);
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            player.itemRotation = (float)System.Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);
        }

        public override bool? CanDamage() => false;
    }

    /// <summary>
    /// Flak Kraken (FlakKrakenProj): yellow reticle that follows the cursor, spins, grows and hurts everything it touches
    /// (every 4 frames); its damage rises from almost nothing to the maximum as it grows. Disappears with the cannon.
    /// </summary>
    public class LegacyFlakKrakenProj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 54;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.scale = 0.002f;
            Projectile.timeLeft = 36000;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
        }

        public override void AI()
        {
            Projectile gun = Main.projectile[(int)Projectile.ai[1]];
            if (!gun.active || gun.type != ModContent.ProjectileType<LegacyFlakKrakenGun>())
            {
                Projectile.Kill();
                return;
            }
            if (Main.myPlayer != Projectile.owner)
                return;

            Projectile.rotation += 0.2f;
            if (Projectile.localAI[0] < 1f)
            {
                Projectile.localAI[0] += 0.002f;
                Projectile.scale += 0.002f;
                Projectile.width = Projectile.height = (int)(50f * Projectile.scale);
            }
            else
                Projectile.width = Projectile.height = 50;

            // Follows the cursor: fast from afar, slow up close
            Vector2 target = Main.MouseWorld;
            float distance = Vector2.Distance(target, Projectile.Center);
            float speed = distance < 10f ? 1f : distance < 30f ? 3f : distance < 90f ? 10f : 30f;
            float accel = distance < 10f ? 0.1f : distance < 30f ? 0.3f : distance < 90f ? 1f : 3f;
            Vector2 wanted = target - Projectile.Center;
            wanted = wanted == Vector2.Zero ? Vector2.Zero : wanted * (speed / wanted.Length());
            Projectile.velocity.X = Approach(Projectile.velocity.X, wanted.X, accel);
            Projectile.velocity.Y = Approach(Projectile.velocity.Y, wanted.Y, accel);
        }

        private static float Approach(float v, float wanted, float accel)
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

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= Projectile.localAI[0];

        public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 50, Projectile.alpha);

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(Projectile, ProjectileID.Sets.TrailingMode[Type], lightColor, 1);
            return false;
        }
    }
}
