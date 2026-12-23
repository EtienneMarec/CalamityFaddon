using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Projectiles
{
    #region Cadaverous Carrion
    /// <summary>Wiki: Cadaverous Carrion.txt — geyser (a disguised Flak Crab) that rapidly fires homing sulphurous crosses at nearby enemies.</summary>
    public class CarrionGeyser : ModProjectile
    {
        /// <summary>[choix] The page says "rapidly" and "nearby": 5 shots per second, range of the sentry of Calamity.</summary>
        private const int ShootDelay = 12;
        internal const float Range = 845f;
        private static readonly Rectangle Frame = new(12, 32, 34, 36);

        public override string Texture => "CalamityMod/NPCs/AcidRain/FlakCrab";

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionTargettingFeature[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Frame.Width;
            Projectile.height = Frame.Height;
            Projectile.sentry = true;
            Projectile.netImportant = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanDamage() => false;

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false;
            return true;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.5f, 10f);
            Vector2 mouth = Projectile.Top + Vector2.UnitY * 4f;
            if (Main.rand.NextBool(4))
                Dust.NewDustPerfect(mouth, (int)CalamityDusts.SulphurousSeaAcid, new Vector2(Main.rand.NextFloat(-1f, 1f), -2f)).noGravity = true;
            if (Projectile.owner != Main.myPlayer || ++Projectile.ai[0] < ShootDelay)
                return;
            NPC target = mouth.MinionHoming(Range, Main.player[Projectile.owner]);
            if (target == null)
                return;
            Projectile.ai[0] = 0f;
            Vector2 velocity = (-Vector2.UnitY * 14f).RotatedByRandom(0.35f);
            int shot = Projectile.NewProjectile(Projectile.GetSource_FromThis(), mouth, velocity, ModContent.ProjectileType<CarrionFlakShot>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            if (Main.projectile.IndexInRange(shot))
                Main.projectile[shot].originalDamage = Projectile.originalDamage;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.Center - Main.screenPosition, Frame, lightColor, 0f, Frame.Size() * 0.5f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Wiki: Cadaverous Carrion.txt — "Flak Shot" of the infobox.</summary>
    public class CarrionFlakShot : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Enemy/FlakAcid";

        public override void SetStaticDefaults() => ProjectileID.Sets.SentryShot[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.localAI[0] > 12f)
                CalamityUtils.HomeInOnNPC(Projectile, true, CarrionGeyser.Range, 16f, 12f);
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, (int)CalamityDusts.SulphurousSeaAcid, Vector2.Zero).noGravity = true;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
                Dust.NewDustPerfect(Projectile.Center, (int)CalamityDusts.SulphurousSeaAcid, Main.rand.NextVector2Circular(4f, 4f)).noGravity = true;
        }
    }
    #endregion
}
