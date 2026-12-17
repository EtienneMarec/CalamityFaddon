// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Ranged
{
    // Projectiles de 2.0.1.005 des armes que Calamity a refaites depuis (Full Fandom, Common/Legacy/FullFandomRefontes.cs).
    // Les classes de Calamity du même nom existent encore mais ont changé : on porte les versions de 2.0.1.005.

    /// <summary>
    /// Type de tir jamais créé : Item.shoot des armes dont Calamity limite l'usage à un projectile à la fois
    /// (Magna Cannon : CanUseItem compte Item.shoot) ; le vrai tir part de GlobalItem.Shoot.
    /// </summary>
    public class LegacyShootProxy : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.timeLeft = 1;
        }
    }

    /// <summary>Magna Cannon (2.0.1.005, MagnaBlast) : charge bleue qui grossit, magique, un seul ennemi.</summary>
    public class LegacyMagnaBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            if (Projectile.scale <= 1.6f)
            {
                Projectile.scale *= 1.01f;
                Projectile.width = (int)(16f * Projectile.scale);
                Projectile.height = (int)(32f * Projectile.scale);
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.1f, 0.1f, 1f);
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] > 4f)
            {
                for (int i = 0; i < 3; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 59, 0f, 0f, 100, default, Projectile.scale);
                    d.noGravity = true;
                    d.velocity *= 0f;
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 10; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 59, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
        }
    }

    /// <summary>
    /// Overloaded Blaster (2.0.1.005, SlimeBolt) : rebondit une fois (vitesse x0,75) puis disparaît au deuxième contact ;
    /// Slimed 3 s. La page dit « Slime (debuff) » : c'est le Slimed de Terraria.
    /// </summary>
    public class LegacySlimeBolt : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 400;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.01f, 0.05f, 0.25f);
            if (Main.rand.NextBool(5))
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 20, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.penetrate--;
            if (Projectile.penetrate <= 0)
                Projectile.Kill();
            else
            {
                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y;
                Projectile.velocity *= 0.75f;
            }
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            for (int k = 0; k < 5; k++)
                Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 20, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Slimed, 180);
    }

    /// <summary>
    /// Meowthrower (2.0.1.005, MeowFire et MeowFire2 réunis) : flamme qui traverse tout ; ai[1] = 0 bleue (Frostburn 3 s,
    /// poussière 56), 1 rose (On Fire! 3 s, poussière 73) ; miaulement du Meowmere à chaque coup.
    /// </summary>
    public class LegacyMeowFire : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private bool Pink => Projectile.ai[1] == 1f;
        private int DustType => Pink ? 73 : 56;

        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            if (Projectile.ai[0] > 7f)
            {
                float scale = Projectile.ai[0] switch { 8f => 0.25f, 9f => 0.5f, 10f => 0.75f, _ => 1f };
                Projectile.ai[0] += 1f;
                for (int i = 0; i < 2; i++)
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default, 1f);
                    if (Main.rand.NextBool(3))
                    {
                        dust.noGravity = true;
                        dust.scale *= 1.75f;
                        dust.velocity *= 2f;
                    }
                    else
                        dust.scale *= 0.5f;
                    dust.velocity *= 1.2f;
                    dust.scale *= scale;
                    dust.velocity += Projectile.velocity;
                    if (!dust.noGravity)
                        dust.velocity *= 0.5f;
                }
            }
            else
                Projectile.ai[0] += 1f;
            Projectile.rotation += 0.3f * Projectile.direction;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 8;
            SoundEngine.PlaySound(Pink ? SoundID.Item58 : SoundID.Item57, Projectile.position);
            Projectile.Resize(10, 10);
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100, default, 1f);
                d.velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100, default, 1.5f);
                d.noGravity = true;
                d.velocity *= 5f;
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100, default, 1f).velocity *= 2f;
            }
            target.AddBuff(Pink ? BuffID.OnFire : BuffID.Frostburn, 180);
        }
    }

    /// <summary>
    /// Barinade (2.0.1.005, BoltArrow) : flèche électrique (Electrified 1 s) qui explose à l'impact (rayon 16 px, 60 % des
    /// dégâts, contre les blocs comme contre les ennemis).
    /// </summary>
    public class LegacyBoltArrow : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.arrow = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Electrified, 60);

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] == 15f)
            {
                Projectile.localAI[0] = 0f;
                for (int l = 0; l < 12; l++)
                {
                    Vector2 offset = Vector2.UnitX * -Projectile.width / 2f;
                    offset += -Vector2.UnitY.RotatedBy(l * MathHelper.Pi / 6f) * new Vector2(8f, 16f);
                    offset = offset.RotatedBy(Projectile.rotation - MathHelper.PiOver2);
                    Dust d = Dust.NewDustDirect(Projectile.Center, 0, 0, 221, 0f, 0f, 160, default, 1f);
                    d.scale = 1.1f;
                    d.noGravity = true;
                    d.position = Projectile.Center + offset;
                    d.velocity = Vector2.Normalize(Projectile.Center - Projectile.velocity * 3f - d.position) * 1.25f;
                }
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            Projectile.Resize(32, 32);
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.damage = (int)(Projectile.damage * 0.6f);
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item92, Projectile.Center);
            int count = Main.rand.Next(10, 20);
            for (int i = 0; i < count; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.Center - Projectile.velocity / 2f, 0, 0, 135, 0f, 0f, 100, default, 2f);
                d.velocity *= 2f;
                d.noGravity = true;
            }
        }
    }
}
