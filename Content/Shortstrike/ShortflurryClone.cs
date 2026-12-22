using System;
using System.Linq;
using CalamityMod;
using CalamityFandom.Common.Shortstrike;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Shortstrike
{
    /// <summary>
    /// Wiki: Shortstrike.txt — "magic clone" of a Shortflurry, for weapons without a reusable attack projectile
    /// (vanilla shortswords, Umbrella...): the item (ai[0] = its type) goes from the player toward the cursor and comes back, with
    /// the boosted damage and the effects of its Shortflurry. The others have a real clone (ShortflurryRealClone).
    /// </summary>
    public class ShortflurryClone : ModProjectile
    {
        private const int Lifetime = 14;
        private const float Reach = 56f;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private Item Weapon => ContentSamples.ItemsByType.TryGetValue((int)Projectile.ai[0], out var item) ? item : null;

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Lifetime;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1; // one hit per clone and per enemy
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.localAI[1] = Projectile.velocity.ToRotation();
                if (Weapon != null)
                    Projectile.DamageType = Weapon.DamageType;
                Projectile.velocity = Vector2.Zero;
                ShortflurryEffects.FireOnStab(Projectile, Attack, Projectile.localAI[1].ToRotationVector2());
            }
            // Thrust out and back
            float progress = 1f - Projectile.timeLeft / (float)Lifetime;
            float distance = Reach * (float)Math.Sin(progress * MathHelper.Pi);
            Vector2 direction = Projectile.localAI[1].ToRotationVector2();
            Projectile.Center = owner.MountedCenter + direction * (16f + distance);
            Projectile.rotation = Projectile.localAI[1] + MathHelper.PiOver4;
        }

        private ShortstrikeData.Attack Attack => Weapon != null ? ShortstrikeData.For(Weapon) : ShortstrikeData.Generic;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => ShortflurryEffects.ModifyHit(Projectile, Attack, target, ref modifiers);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ShortflurryEffects.OnHit(Projectile, Attack, target);

        public override bool PreDraw(ref Color lightColor)
        {
            if (Weapon == null)
                return false;
            // Like a vanilla shortsword's normal attack: the item itself, lit by the surroundings
            Main.instance.LoadItem(Weapon.type);
            Texture2D texture = TextureAssets.Item[Weapon.type].Value;
            Rectangle frame = Main.itemAnimations[Weapon.type]?.GetFrame(texture) ?? texture.Frame();
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, lightColor, Projectile.rotation,
                frame.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>
    /// Grapple of a Shortflurry (Calamity++, Galileo Gladius: its throw and its pull, free, without Stratus Starburst;
    /// test feedback of 28/10). A clone of the weapon (ai[0] = its type) flies toward the cursor and sticks into the first
    /// enemy hit (star burst, ai[1] = type, ai[2] = count); it then pulls the player to it, strikes a
    /// last time at x5 damage with a second burst, and the player bounces back. With no enemy, it comes back by itself.
    /// </summary>
    public class ShortflurryThrown : ModProjectile
    {
        private const float MaxDistance = 700f;
        private const int MaxPullTicks = 40;
        private const float PullSpeed = 18f;
        private const int FinalDamageMultiplier = 5;

        private enum Phase { Flying, Pulling, Returning }

        private Phase phase = Phase.Flying;
        private int stuckNPC = -1;
        private Vector2 stuckOffset;
        private int pullTicks;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private Item Weapon => ContentSamples.ItemsByType.TryGetValue((int)Projectile.ai[0], out var item) ? item : null;
        private Player Owner => Main.player[Projectile.owner];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 36;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.DamageType = DamageClass.Melee;
        }

        // Once stuck, it only strikes on the final hit
        public override bool? CanDamage() => phase == Phase.Flying ? null : false;

        public override void AI()
        {
            switch (phase)
            {
                case Phase.Flying:
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
                    if (Projectile.Distance(Owner.Center) > MaxDistance)
                        phase = Phase.Returning;
                    break;
                case Phase.Pulling:
                    Pull();
                    break;
                case Phase.Returning:
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(Owner.Center) * 16f, 0.1f);
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4 + MathHelper.Pi;
                    if (Projectile.Distance(Owner.Center) < 24f)
                        Projectile.Kill();
                    break;
            }
        }

        private void Pull()
        {
            NPC target = stuckNPC >= 0 ? Main.npc[stuckNPC] : null;
            if (target == null || !target.active || Owner.dead)
            {
                phase = Phase.Returning;
                return;
            }
            Projectile.Center = target.Center + stuckOffset;
            Projectile.velocity = Vector2.Zero;
            if (Projectile.owner != Main.myPlayer)
                return;
            // The player is pulled toward the stuck weapon, invulnerable during the trip
            Owner.mount.Dismount(Owner);
            Owner.RemoveAllGrapplingHooks();
            Owner.SetImmuneTimeForAllTypes(6);
            Owner.velocity = Owner.SafeDirectionTo(Projectile.Center) * PullSpeed;
            Owner.fallStart = (int)(Owner.position.Y / 16f);
            bool blocked = Collision.SolidCollision(Owner.position + Owner.velocity, Owner.width, Owner.height);
            if (Projectile.Distance(Owner.Center) < 56f || ++pullTicks >= MaxPullTicks || blocked)
                FinalStrike(target);
        }

        private void FinalStrike(NPC target)
        {
            // Final hit: x5 damage on the stuck enemy, star burst, player bounces back
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Owner.Center);
            SoundEngine.PlaySound(SoundID.DD2_SonicBoomBladeSlash, Owner.Center);
            Burst();
            Owner.ApplyDamageToNPC(target, Projectile.damage * FinalDamageMultiplier, Projectile.knockBack, Owner.direction, false, Projectile.DamageType);
            Owner.velocity = target.SafeDirectionTo(Owner.Center).SafeNormalize(-Vector2.UnitX * Owner.direction) * 10f;
            Owner.SetImmuneTimeForAllTypes(Owner.longInvince ? 40 : 20);
            Projectile.Kill();
        }

        /// <summary>Star burst like the one from Calamity's throw: backward, scattered, then homing.</summary>
        private void Burst()
        {
            int starType = (int)Projectile.ai[1];
            if (Projectile.owner != Main.myPlayer || starType <= 0)
                return;
            Vector2 back = -(Projectile.rotation - MathHelper.PiOver4).ToRotationVector2();
            for (int i = 0; i < (int)Projectile.ai[2]; i++)
            {
                var star = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, back.RotatedByRandom(0.4f) * Main.rand.NextFloat(0.75f, 1.25f),
                    starType, Projectile.damage / 2, Projectile.knockBack, Projectile.owner, 0f, Main.rand.Next(5, 15));
                star.DamageType = Projectile.DamageType;
                star.usesIDStaticNPCImmunity = false;
                star.usesLocalNPCImmunity = true;
                star.localNPCHitCooldown = 20;
                star.timeLeft = star.MaxUpdates * 600;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (phase != Phase.Flying)
                return;
            // Stuck in the enemy: first burst, then the pull
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.Center);
            Burst();
            phase = Phase.Pulling;
            stuckNPC = target.whoAmI;
            stuckOffset = Projectile.Center - target.Center;
            Projectile.netUpdate = true;
        }

        public override void SendExtraAI(System.IO.BinaryWriter writer)
        {
            writer.Write((byte)phase);
            writer.Write((short)stuckNPC);
            writer.WriteVector2(stuckOffset);
        }

        public override void ReceiveExtraAI(System.IO.BinaryReader reader)
        {
            phase = (Phase)reader.ReadByte();
            stuckNPC = reader.ReadInt16();
            stuckOffset = reader.ReadVector2();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Weapon == null)
                return false;
            Main.instance.LoadItem(Weapon.type);
            Texture2D texture = TextureAssets.Item[Weapon.type].Value;
            Rectangle frame = Main.itemAnimations[Weapon.type]?.GetFrame(texture) ?? texture.Frame();
            // Glowing thread between the player and the stuck weapon during the pull
            if (phase == Phase.Pulling)
            {
                Vector2 start = Owner.MountedCenter, end = Projectile.Center;
                for (float t = 0f; t < 1f; t += 12f / Math.Max(12f, Vector2.Distance(start, end)))
                    Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Vector2.Lerp(start, end, t) - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                        new Color(135, 206, 250, 0) * 0.8f, 0f, new Vector2(0.5f), 3f, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, lightColor, Projectile.rotation,
                frame.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>
    /// Stationary cloud of a Shortflurry (Submarine Shocker: "stationary clouds" that inflict Sulphuric Poisoning):
    /// ai[0] = debuff, ai[1] = duration in ticks; hits every half second ([choix]). Drawn with the clouds of the
    /// vanilla Toxic Flask (test feedback of 28/10: the sparks didn't look like a cloud).
    /// </summary>
    public class ShortflurryCloud : ModProjectile
    {
        private const int Puffs = 4;
        private const int FadeTicks = 20;
        private static readonly int[] CloudTypes = { ProjectileID.ToxicCloud, ProjectileID.ToxicCloud2, ProjectileID.ToxicCloud3 };

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 64;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                if (Projectile.ai[1] > 0f)
                    Projectile.timeLeft = (int)Projectile.ai[1];
                Projectile.localAI[1] = Projectile.timeLeft;
            }
            Projectile.rotation += 0.01f;
            Lighting.AddLight(Projectile.Center, 0.1f * Projectile.Opacity, 0.4f * Projectile.Opacity, 0.05f);
            if (Main.rand.NextBool(6))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch, 0f, -0.5f, 150, default, 0.9f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] > 0f)
                target.AddBuff((int)Projectile.ai[0], 180);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // Fade in and out; a few wisps slowly turning around the center
            float age = Projectile.localAI[1] - Projectile.timeLeft;
            float opacity = MathHelper.Clamp(age / FadeTicks, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / (float)FadeTicks, 0f, 1f);
            var random = new Terraria.Utilities.UnifiedRandom(Projectile.identity);
            for (int i = 0; i < Puffs; i++)
            {
                int type = CloudTypes[random.Next(CloudTypes.Length)];
                Main.instance.LoadProjectile(type);
                Texture2D texture = TextureAssets.Projectile[type].Value;
                Rectangle frame = texture.Frame(1, Main.projFrames[type] > 0 ? Main.projFrames[type] : 1);
                float angle = MathHelper.TwoPi * i / Puffs + Projectile.rotation * (i % 2 == 0 ? 1f : -1f);
                Vector2 offset = angle.ToRotationVector2() * random.NextFloat(6f, 16f);
                float scale = Projectile.width / (float)frame.Width * random.NextFloat(0.8f, 1.1f);
                Color color = Lighting.GetColor((Projectile.Center + offset).ToTileCoordinates(), new Color(150, 255, 120)) * (0.3f * opacity);
                Main.EntitySpriteDraw(texture, Projectile.Center + offset - Main.screenPosition, frame, color, Projectile.rotation + angle,
                    frame.Size() / 2f, scale, SpriteEffects.None, 0);
            }
            return false;
        }
    }

    /// <summary>
    /// Thorn of a Shortflurry (Spore Knife: "Vilethorn-like thorns sprout out in random directions from hit enemies,
    /// spanning 4 tiles each"): starts from the enemy's center in direction ai[1] and grows over ai[0] blocks (Calamity's
    /// ThornBase/ThornTip images), 2 s, Poisoned; 1 to 3 per hit (test feedback of 28/10).
    /// </summary>
    public class ShortflurryVine : ModProjectile
    {
        private const int GrowTicks = 8;
        private const int FadeTicks = 15;
        private const int SegmentLength = 32;
        private const float Width = 16f;

        public override string Texture => "CalamityMod/Projectiles/Melee/ThornBase";

        private float Length => 16f * Math.Max(1f, Projectile.ai[0]);
        private Vector2 Direction => Projectile.ai[1].ToRotationVector2();
        private float Grown => MathHelper.Clamp(Projectile.localAI[0] / GrowTicks, 0f, 1f);

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                for (int i = 0; i < 6; i++)
                    Dust.NewDustPerfect(Projectile.Center, DustID.JunglePlants, Direction.RotatedByRandom(0.5f) * Main.rand.NextFloat(1f, 3f)).noGravity = true;
            }
            Projectile.localAI[0]++;
        }

        // The thorn hits along its whole length already out
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Direction * Length * Grown, Width, ref collisionPoint);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 120);

        public override bool PreDraw(ref Color lightColor)
        {
            float opacity = MathHelper.Clamp(Projectile.timeLeft / (float)FadeTicks, 0f, 1f);
            float visible = Length * Grown;
            if (visible <= 0f)
                return false;
            Texture2D stem = TextureAssets.Projectile[Type].Value;
            Texture2D tip = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Melee/ThornTip").Value;
            // Segments laid end to end from the enemy, the tip at the end; the image goes up (-Y): rotation = direction + 90°
            float rotation = Projectile.ai[1] + MathHelper.PiOver2;
            float done = 0f;
            bool flip = false;
            while (done < visible)
            {
                float segment = Math.Min(SegmentLength, visible - done);
                Texture2D texture = done + segment >= visible ? tip : stem;
                var source = new Rectangle(0, 0, texture.Width, (int)segment);
                Vector2 start = Projectile.Center + Direction * done;
                Color color = Lighting.GetColor((start + Direction * segment / 2f).ToTileCoordinates()) * opacity;
                Main.EntitySpriteDraw(texture, start - Main.screenPosition, source, color, rotation, new Vector2(texture.Width / 2f, segment), 1f,
                    flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
                done += segment;
                flip = !flip;
            }
            return false;
        }
    }

    /// <summary>Shows the duration of a running Shortflurry (its effects are applied by ShortstrikePlayer).</summary>
    public class ShortflurryBuff : ModBuff
    {
        public override string Texture => $"Terraria/Images/Buff_{BuffID.Sharpened}";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = false;
        }
    }
}
