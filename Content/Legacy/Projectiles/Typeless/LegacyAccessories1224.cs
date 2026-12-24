// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using CalamityFandom.Common.Legacy;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles.Typeless
{
    /// <summary>Gladiator's Locket: two swords circle the player in opposite directions, at slightly different speeds (ai[0]: which one).</summary>
    public class LegacyGladiatorSword : ModProjectile
    {
        public const int BaseDamage = 30;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead || !player.active || !player.GetModPlayer<AccessoryPlayer2>().Swords)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            if (Projectile.owner == Main.myPlayer)
                Projectile.damage = FullFandomAccessories2.AverageDamage(player, BaseDamage);

            Projectile.ai[1] = MathHelper.WrapAngle(Projectile.ai[1] + (Projectile.ai[0] == 0f ? 0.1f : -0.09f));
            Projectile.Center = player.Center + new Vector2(80f, 0f).RotatedBy(Projectile.ai[1]);
            Vector2 toPlayer = player.Center - Projectile.Center;
            Projectile.rotation = toPlayer.ToRotation() - MathHelper.PiOver2;
            Projectile.velocity.X = toPlayer.X > 0f ? -0.000001f : 0f; // side of the knockback
            Lighting.AddLight(Projectile.Center, 0.15f, 0.15f, 0f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Projectile.ai[0] == 0f ? Texture : Texture + "2").Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation,
                texture.Size() / 2f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Explosion of the dash of Asgard's Valor.</summary>
    public class LegacyHolyExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            for (int i = 0; i < 60; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldCoin, 0f, 0f, 100, default, i < 20 ? 2f : 3f);
                dust.velocity *= i < 20 ? 3f : 5f;
                dust.noGravity = i >= 20;
            }
        }
    }
}
