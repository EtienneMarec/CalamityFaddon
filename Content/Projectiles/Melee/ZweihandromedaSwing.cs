using CalamityFandom.Content.Items.Weapons.Melee;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Projectiles.Melee
{
    /// <summary>
    /// Held sword of the Zweihandromeda: sweeps an arc toward the cursor, alternately top to bottom
    /// then bottom to top ("swings in a back and forth pattern"). ai[0] = swing direction (1 or -1).
    /// </summary>
    public class ZweihandromedaSwing : ModProjectile
    {
        public override string Texture => ModContent.GetInstance<Zweihandromeda>().Texture;

        // Grip point on the sprite (bottom of the hilt, pommel side) and blade length from that point
        private static readonly Vector2 GripOrigin = new(14f, 216f);
        private const float BladeLength = 306f;
        // Half-angle swept on each side of the aimed direction
        private const float ArcHalf = 1.9f;

        private Player Owner => Main.player[Projectile.owner];
        private float SwingSide => Projectile.ai[0] == 0f ? 1f : Projectile.ai[0];
        private float Timer
        {
            get => Projectile.localAI[0];
            set => Projectile.localAI[0] = value;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = true;
            // Each enemy is only hit once per swing
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 2;
        }

        public override void AI()
        {
            Player owner = Owner;
            if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<Zweihandromeda>())
            {
                Projectile.Kill();
                return;
            }

            int swingTime = owner.itemAnimationMax;
            Timer++;
            if (Timer > swingTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;

            // The initial velocity only stores the aimed direction
            float aim = Projectile.velocity.ToRotation();
            float direction = Projectile.velocity.X >= 0f ? 1f : -1f;
            float progress = MathHelper.SmoothStep(0f, 1f, Timer / swingTime);
            float start = aim - ArcHalf * SwingSide * direction;
            float end = aim + ArcHalf * SwingSide * direction;
            Projectile.rotation = MathHelper.Lerp(start, end, progress);

            Projectile.scale = owner.GetAdjustedItemScale(owner.HeldItem);
            Projectile.direction = Projectile.spriteDirection = (int)direction;

            owner.ChangeDir((int)direction);
            owner.heldProj = Projectile.whoAmI;
            float armRotation = Projectile.rotation - MathHelper.PiOver2;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRotation);
            // The sword is anchored in the hand (end of the outstretched arm), not at the player's center
            Projectile.Center = owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, armRotation);

            Lighting.AddLight(Projectile.Center + Projectile.rotation.ToRotationVector2() * BladeLength * 0.6f, 0.3f, 0.5f, 0.9f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 start = Projectile.Center;
            Vector2 end = start + Projectile.rotation.ToRotationVector2() * BladeLength * Projectile.scale;
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, 40f * Projectile.scale, ref _);
        }

        public override void CutTiles()
        {
            Vector2 end = Projectile.Center + Projectile.rotation.ToRotationVector2() * BladeLength * Projectile.scale;
            Utils.PlotTileLine(Projectile.Center, end, 40f * Projectile.scale, DelegateMethods.CutTiles);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Nightwither>(), 180);

            // Stratus stars falling from the sky onto the target
            for (int i = 0; i < Zweihandromeda.StarsPerHit; i++)
            {
                Vector2 spawn = target.Center + new Vector2(Main.rand.NextFloat(-200f, 200f), -800f);
                Vector2 velocity = (target.Center - spawn).SafeNormalize(Vector2.UnitY) * 22f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawn, velocity, ModContent.ProjectileType<StratusStar>(),
                    Projectile.damage / 2, 0f, Projectile.owner);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            bool flip = Projectile.spriteDirection < 0;
            // The sprite points up-right (-45°); flipped, it points up-left (-135°)
            SpriteEffects effects = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = flip ? new Vector2(texture.Width - GripOrigin.X, GripOrigin.Y) : GripOrigin;
            float spriteAngle = flip ? -3f * MathHelper.PiOver4 : -MathHelper.PiOver4;
            Vector2 position = Projectile.Center - Main.screenPosition;

            // Trail: old rotations, more and more transparent
            for (int i = Projectile.oldRot.Length - 1; i > 0; i--)
            {
                if (Projectile.oldRot[i] == 0f)
                    continue;
                Color trail = new Color(80, 140, 255, 0) * (0.35f * (1f - i / (float)Projectile.oldRot.Length));
                Main.EntitySpriteDraw(texture, position, null, trail, Projectile.oldRot[i] - spriteAngle, origin, Projectile.scale, effects);
            }

            Main.EntitySpriteDraw(texture, position, null, Projectile.GetAlpha(lightColor), Projectile.rotation - spriteAngle, origin, Projectile.scale, effects);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f);
    }
}
