using System;
using System.IO;
using CalamityMod;
using CalamityFandom.Common.Events;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Hydrabots
{
    /// <summary>
    /// Robots of the Hydrabots Invasion (Common/Events/HydrabotsInvasion.cs). The wiki describes what they do, not their numbers:
    /// life, damage and defense are on the level of the Skyline Shark, another enemy after Umbrus
    /// (docs/decisions.md). Their loot is on their pages (WikiLoot).
    /// </summary>
    public abstract class Hydrabot : ModNPC
    {
        public virtual bool OnGround => false;
        /// <summary>1 Micron, 2 Advanctory, 3 Hydrastatic.</summary>
        protected virtual int Tier => 2;
        protected abstract int Life { get; }
        /// <summary>Contact damage in normal mode (x1.4 / 1.7 / 2 in Expert, Revengeance and Death).</summary>
        protected abstract int Contact { get; }

        private bool boosted;
        /// <summary>"Enemies have 50% more HP and damage" from wave 8 (set on spawn, synchronized).</summary>
        protected float Boost => NPC.ai[3] == 1f ? 1.5f : 1f;
        protected Player Target => Main.player[NPC.target];

        public override void SetStaticDefaults()
        {
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
        }

        public override void SetDefaults()
        {
            NPC.lifeMax = Life;
            NPC.damage = Contact;
            NPC.defense = 60 + 20 * Tier;
            NPC.knockBackResist = OnGround ? 0.1f : 0.3f / Tier;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(0, 10 * Tier);
            NPC.noGravity = NPC.noTileCollide = !OnGround;
            NPC.npcSlots = 0f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(Life, Life * 13 / 10, Life * 3 / 2, Life * 17 / 10) * balance);
            NPC.damage = Scaled(Contact);
        }

        private static int Scaled(int damage) => Dv.Dv(damage, damage * 14 / 10, damage * 17 / 10, damage * 2);

        protected int ShotDamage(int damage) =>
            (int)(Dv.ProjDamage(damage, damage * 14 / 10, damage * 17 / 10, damage * 2) * Boost);

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) => bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
        {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
            new FlavorTextBestiaryInfoElement(this.GetLocalizationKey("Bestiary")),
        });

        public override void OnSpawn(IEntitySource source)
        {
            if (HydrabotsInvasion.Active && HydrabotsInvasion.Wave >= 8)
                NPC.ai[3] = 1f;
        }

        public override void OnKill() => HydrabotsInvasion.Killed(Type);

        public override void AI()
        {
            if (!boosted)
            {
                boosted = true;
                if (Boost > 1f)
                {
                    bool full = NPC.life >= NPC.lifeMax;
                    NPC.lifeMax = (int)(NPC.lifeMax * Boost);
                    NPC.damage = NPC.defDamage = (int)(NPC.damage * Boost);
                    if (full)
                        NPC.life = NPC.lifeMax;
                }
            }
            if (NPC.target < 0 || NPC.target >= Main.maxPlayers || !Target.active || Target.dead)
                NPC.TargetClosest(false);
            Lighting.AddLight(NPC.Center, 0.05f * Tier, 0.2f * Tier, 0.3f * Tier);
            if (Target.dead || !Target.active)
            {
                // Invasion over: they leave upwards
                NPC.noTileCollide = NPC.noGravity = true;
                NPC.velocity.Y = Math.Max(NPC.velocity.Y - 0.3f, -16f);
                NPC.EncourageDespawn(60);
                return;
            }
            NPC.timeLeft = 600;
            Behave();
        }

        protected abstract void Behave();

        protected void Shoot<T>(Vector2 from, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f) where T : ModProjectile
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), from, velocity, ModContent.ProjectileType<T>(), ShotDamage(damage), 0f, Main.myPlayer, ai0, ai1);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 24 : 3); i++)
            {
                var dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, i % 2 == 0 ? DustID.Electric : DustID.Iron, 0f, 0f, 0, default, 0.9f);
                dust.velocity *= NPC.life <= 0 ? 2.5f : 1f;
                dust.noGravity = i % 2 == 0;
            }
        }

        public override Color? GetAlpha(Color light) => Color.Lerp(light, Color.White, 0.45f) * NPC.Opacity;
    }

    /// <summary>"UFOs hover above the ground and shoot projectiles that move in wave-like patterns."</summary>
    public abstract class HydrabotUFO : Hydrabot
    {
        protected override void Behave()
        {
            ref float timer = ref NPC.ai[0];
            ref float side = ref NPC.ai[1];
            if (side == 0f)
                side = NPC.Center.X < Target.Center.X ? -1f : 1f;
            Vector2 goal = Target.Center + new Vector2(side * (260f + 60f * Tier) + (NPC.whoAmI % 5 - 2) * 50f, -230f - 20f * Tier + MathF.Sin(timer * 0.05f) * 30f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(9f + 2f * Tier, NPC.Distance(goal) * 0.06f), 0.08f);
            NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.03f, -0.4f, 0.4f);
            if (++timer < 110f - 15f * Tier || NPC.Distance(goal) > 500f)
                return;
            timer = 0f;
            if (Main.rand.NextBool(3))
                side = -side;
            NPC.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item12 with { Pitch = -0.3f }, NPC.Center);
            Vector2 aim = NPC.SafeDirectionTo(Target.Center) * (8f + Tier);
            for (int i = 0; i < Tier; i++)
                Shoot<HydrabotWave>(NPC.Bottom, aim.RotatedBy((i - (Tier - 1) / 2f) * 0.22f), 150 + 30 * Tier, i % 2 == 0 ? 1f : -1f);
        }
    }

    /// <summary>"They circle around the player and shoot lasers at them."</summary>
    public abstract class HydrabotTesseracta : Hydrabot
    {
        protected override void Behave()
        {
            ref float timer = ref NPC.ai[0];
            ref float angle = ref NPC.ai[1];
            ref float turn = ref NPC.ai[2];
            if (turn == 0f)
            {
                angle = Target.SafeDirectionTo(NPC.Center).ToRotation();
                turn = NPC.whoAmI % 2 == 0 ? 1f : -1f;
            }
            angle += turn * 0.018f;
            Vector2 goal = Target.Center + angle.ToRotationVector2() * (300f + 50f * Tier);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center) * 0.09f, 0.12f);
            float limit = 16f + 2f * Tier;
            if (NPC.velocity.Length() > limit)
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * limit;
            NPC.rotation = NPC.rotation.AngleLerp(NPC.SafeDirectionTo(Target.Center).ToRotation(), 0.2f);
            // One laser per rank, 8 updates apart; the prongs glow before the first one
            timer++;
            float ready = 130f - 15f * Tier;
            if (timer > ready - 25f && timer < ready && !Main.dedServ)
            {
                Vector2 tip = NPC.Center + NPC.rotation.ToRotationVector2() * NPC.width * 0.4f;
                var dust = Dust.NewDustPerfect(tip + Main.rand.NextVector2CircularEdge(20f, 20f), DustID.Electric, Vector2.Zero, 0, default, 0.6f);
                dust.velocity = (tip - dust.position) * 0.1f;
                dust.noGravity = true;
            }
            if (timer < ready || (timer - ready) % 8f != 0f)
                return;
            SoundEngine.PlaySound(SoundID.Item33 with { Volume = 0.6f }, NPC.Center);
            Vector2 way = NPC.rotation.ToRotationVector2();
            Shoot<HydrabotLaser>(NPC.Center + way * NPC.width * 0.4f, way * (13f + Tier), 170 + 30 * Tier);
            if (timer >= ready + 8f * (Tier - 1))
                timer = 0f;
        }
    }

    /// <summary>Ground robots: walk, climb one or two blocks, jump over walls and up to a player who is higher.</summary>
    public abstract class HydrabotWalker : Hydrabot
    {
        public override bool OnGround => true;

        protected void Walk(int direction, float speed)
        {
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, direction * speed, 0.08f);
            Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);
            bool grounded = NPC.velocity.Y == 0f;
            if (!grounded)
                return;
            bool above = Target.Bottom.Y < NPC.position.Y - 60f && Math.Abs(Target.Center.X - NPC.Center.X) < 220f;
            if (NPC.collideX || above && Main.rand.NextBool(30))
            {
                NPC.velocity.Y = above ? -12f : -9f;
                NPC.netUpdate = true;
            }
        }

        public override bool? CanFallThroughPlatforms() => Target.active && Target.position.Y > NPC.Bottom.Y;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            // No walking frames on the wiki: a light sway follows the steps
            float sway = NPC.velocity.Y == 0f ? MathF.Sin(NPC.position.X * 0.12f) * 0.06f * Math.Min(1f, Math.Abs(NPC.velocity.X)) : 0.1f * NPC.direction;
            spriteBatch.Draw(texture, NPC.Bottom + new Vector2(0f, NPC.gfxOffY + 2f) - screenPos, null, NPC.GetAlpha(drawColor), sway,
                new Vector2(texture.Width / 2f, texture.Height), NPC.scale, NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Wiki: Micron UFO.txt — wave 1 to 5 and 10.</summary>
    public class MicronUFO : HydrabotUFO
    {
        protected override int Tier => 1;
        protected override int Life => 9000;
        protected override int Contact => 160;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 30;
            NPC.height = 22;
        }
    }

    /// <summary>Wiki: Advanctory UFO.txt</summary>
    public class AdvanctoryUFO : HydrabotUFO
    {
        protected override int Life => 18000;
        protected override int Contact => 200;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 46;
            NPC.height = 32;
        }
    }

    /// <summary>Wiki: Hydrastatic UFO.txt</summary>
    public class HydrastaticUFO : HydrabotUFO
    {
        protected override int Tier => 3;
        protected override int Life => 26000;
        protected override int Contact => 240;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 64;
            NPC.height = 46;
        }
    }

    /// <summary>Wiki: Micron Tesseracta.txt</summary>
    public class MicronTesseracta : HydrabotTesseracta
    {
        protected override int Tier => 1;
        protected override int Life => 9000;
        protected override int Contact => 160;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = NPC.height = 28;
        }
    }

    /// <summary>Wiki: Advanctory Tesseracta.txt</summary>
    public class AdvanctoryTesseracta : HydrabotTesseracta
    {
        protected override int Life => 18000;
        protected override int Contact => 200;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = NPC.height = 42;
        }
    }

    /// <summary>Wiki: Hydrastatic Tesseracta.txt</summary>
    public class HydrastaticTesseracta : HydrabotTesseracta
    {
        protected override int Tier => 3;
        protected override int Life => 26000;
        protected override int Contact => 240;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = NPC.height = 58;
        }
    }

    /// <summary>Wiki: Walkbot.txt — "walk towards the player and punch them".</summary>
    public class Walkbot : HydrabotWalker
    {
        protected override int Life => 28000;
        protected override int Contact => 260;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 26;
            NPC.height = 38;
        }

        protected override void Behave()
        {
            ref float punch = ref NPC.ai[0];
            NPC.direction = NPC.spriteDirection = Target.Center.X < NPC.Center.X ? -1 : 1;
            Vector2 gap = Target.Center - NPC.Center;
            if (punch > 0f)
                punch--;
            else if (Math.Abs(gap.X) < 130f && Math.Abs(gap.Y) < 70f)
            {
                // Punch: a short lunge
                punch = 60f;
                NPC.velocity = new Vector2(NPC.direction * 13f, -2.5f);
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.5f, Pitch = 0.4f }, NPC.Center);
            }
            if (punch > 42f)
            {
                if (!Main.dedServ)
                    Dust.NewDustPerfect(NPC.Center + new Vector2(NPC.direction * 14f, 2f), DustID.Electric, Vector2.Zero, 0, default, 0.8f).noGravity = true;
                return;
            }
            Walk(NPC.direction, 6.5f);
        }
    }

    /// <summary>Wiki: Maskbot.txt — "keep distance from the player and attack with a flamethrower".</summary>
    public class Maskbot : HydrabotWalker
    {
        protected override int Life => 22000;
        protected override int Contact => 200;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = 26;
            NPC.height = 44;
        }

        protected override void Behave()
        {
            ref float timer = ref NPC.ai[0];
            NPC.direction = NPC.spriteDirection = Target.Center.X < NPC.Center.X ? -1 : 1;
            float gap = Math.Abs(Target.Center.X - NPC.Center.X);
            Walk(gap > 300f ? NPC.direction : gap < 200f ? -NPC.direction : 0, gap < 200f ? 5f : 6f);
            bool reach = NPC.Distance(Target.Center) < 460f && Collision.CanHitLine(NPC.position, NPC.width, NPC.height, Target.position, Target.width, Target.height);
            if (timer < 60f)
            {
                timer++;
                return;
            }
            if (timer == 60f && !reach)
                return;
            // One second and a half of flames, then one second of rest
            timer++;
            if (timer % 5f == 0f)
            {
                Vector2 mouth = NPC.Center + new Vector2(NPC.direction * 12f, -10f);
                Shoot<HydrabotFlame>(mouth, mouth.SafeDirectionTo(Target.Center).RotatedByRandom(0.1f) * 11f, 190);
                if (timer % 10f == 0f)
                    SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.7f }, NPC.Center);
            }
            if (timer >= 150f)
                timer = 0f;
        }
    }

    public abstract class HydrabotShot : ModProjectile
    {
        public override string Texture => "Terraria/Images/Extra_98"; // [technique] glow of Terraria, tinted
        public override string LocalizationCategory => "Projectiles.Enemy";
        protected static readonly Color Blue = new(60, 190, 255);

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 240;
        }

        protected void DrawGlow(Vector2 at, float rotation, Vector2 scale, float opacity)
        {
            Texture2D glow = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(glow, at - Main.screenPosition, null, (Blue with { A = 0 }) * opacity, rotation, glow.Size() / 2f, scale, SpriteEffects.None);
            Main.EntitySpriteDraw(glow, at - Main.screenPosition, null, (Color.White with { A = 0 }) * opacity, rotation, glow.Size() / 2f, scale * 0.55f, SpriteEffects.None);
        }
    }

    /// <summary>Shot of the UFOs: flies straight while swinging from one side to the other.</summary>
    public class HydrabotWave : HydrabotShot
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            // The swing is added to the position: the velocity keeps the general direction
            Vector2 across = Projectile.velocity.SafeNormalize(Vector2.UnitY).RotatedBy(MathHelper.PiOver2);
            float before = MathF.Sin(Projectile.ai[1] * 0.16f), after = MathF.Sin(++Projectile.ai[1] * 0.16f);
            Projectile.position += across * (after - before) * 44f * Projectile.ai[0];
            Lighting.AddLight(Projectile.Center, 0.1f, 0.4f, 0.6f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)
                if (Projectile.oldPos[i] != Vector2.Zero)
                    DrawGlow(Projectile.oldPos[i] + Projectile.Size / 2f, 0f, new Vector2(0.45f, 0.3f) * (1f - i / 12f), 0.7f - i * 0.06f);
            DrawGlow(Projectile.Center, 0f, new Vector2(0.7f, 0.42f), 1f);
            return false;
        }
    }

    /// <summary>Laser of the Tesseractas.</summary>
    public class HydrabotLaser : HydrabotShot
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 10;
            Projectile.extraUpdates = 1;
            Projectile.tileCollide = false;
        }

        public override void AI() => Lighting.AddLight(Projectile.Center, 0.1f, 0.4f, 0.6f);

        public override bool PreDraw(ref Color lightColor)
        {
            DrawGlow(Projectile.Center, Projectile.velocity.ToRotation() + MathHelper.PiOver2, new Vector2(0.5f, 1.1f), 1f);
            return false;
        }
    }

    /// <summary>Blue flames of the Maskbot (stopped by blocks).</summary>
    public class HydrabotFlame : HydrabotShot
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 22;
            Projectile.timeLeft = 45;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.985f;
            Lighting.AddLight(Projectile.Center, 0.1f, 0.35f, 0.5f);
            if (Main.dedServ)
                return;
            float age = 1f - Projectile.timeLeft / 45f;
            for (int i = 0; i < 2; i++)
            {
                var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch, 0f, 0f, 80, default, 1.4f + age * 1.8f);
                dust.velocity = Projectile.velocity * 0.4f + Main.rand.NextVector2Circular(1.5f, 1.5f);
                dust.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}
