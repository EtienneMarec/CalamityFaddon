using System;
using System.IO;
using CalamityFandom.Common.Config;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki: Ravager.txt (Attacks, regular attacks) — Full Fandom: Meatmetal Sans no longer does the jumps and pillars of
    /// Calamity's Ravager. It stays in place and: makes bones burst from the ground under "!" marks (sometimes after throwing
    /// the player against a wall, the floor or the ceiling in BDSM: the bones come out of that surface), summons Gaster Blasters
    /// (every 20 s, 10 s in phase 2; large ones: 6.25%, 50% in phase 2), spits Metal Cogs that bounce 4 times
    /// (which split in two in phase 2), fires slow colored lasers (blue: hits if you move; orange: if you don't
    /// move; burgundy: maybe if you move; forest green: maybe not if you move; brown: mixed rules;
    /// phase 2: random effect) or fireballs (On Fire). Phase 2: giant bone that spins 3 times at the center of
    /// the screen, teleport every 10 s, explosive metal bones. All attacks: 1 damage, Poisoned, and they
    /// almost go through invincibility. Choices: docs/decisions.md, "Meatmetal Sans : attaques".
    /// </summary>
    public class MeatmetalSansFight : GlobalNPC
    {
        public override void Load() => Debug.SelfTest.ExtraChecks.Add(t =>
        {
            // Attack intervals of the Modes section (pure arithmetic on the hit counter), world mode restored afterwards
            int mode = Main.GameMode;
            bool death = CalamityMod.World.CalamityWorld.death;
            try
            {
                NPC Sans(int hits) => new() { life = MeatmetalSans.HitsToKill - hits };
                Main.GameMode = GameModeID.Normal;
                CalamityMod.World.CalamityWorld.death = false;
                int normal = Every(Sans(13), 120);
                Main.GameMode = GameModeID.Expert;
                int expertOne = Every(Sans(3), 120), expertTwo = Every(Sans(13), 120), lasers = Every(Sans(13), 120, true);
                CalamityMod.World.CalamityWorld.death = true;
                int deathEarly = Every(Sans(13), 120), deathLate = Every(Sans(18), 120);
                int damage = MeatmetalSansAttack.Damage;
                // expected values computed like Every (float rates), so that rounding cannot differ
                float two = 1.2f, fast = two * 1.25f, beams = two * 1.3f;
                int eTwo = (int)(120 / two), eFast = (int)(120 / fast), eBeams = (int)(120 / beams);
                t.Expect(normal == 120 && expertOne == 120 && expertTwo == eTwo && lasers == eBeams && deathEarly == eTwo && deathLate == eFast
                    && damage == (FandomMode.IsFull ? 2 : 1),
                    $"Meatmetal Sans, modes : intervalles {normal}/{expertOne}/{expertTwo}/{lasers}/{deathEarly}/{deathLate} (attendus 120/120/{eTwo}/{eBeams}/{eTwo}/{eFast}), dégâts en Death {damage}");
            }
            finally
            {
                Main.GameMode = mode;
                CalamityMod.World.CalamityWorld.death = death;
            }
        });

        public override bool InstancePerEntity => true;

        private int timer;
        private int nextBlaster = 300;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && MeatmetalSans.IsSans(entity);

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => binaryWriter.Write(timer);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => timer = binaryReader.ReadInt32();

        public override bool PreAI(NPC npc)
        {
            if (!FandomMode.IsFull)
                return true;
            // "Meatmetal Sans will stand in place": no more Ravager AI
            npc.noGravity = false;
            npc.noTileCollide = false;
            npc.velocity.X = 0f;
            npc.TargetClosest(false);
            Player p = Main.player[npc.target];
            if (!p.active || p.dead || p.Distance(npc.Center) > 6000f)
            {
                npc.EncourageDespawn(10);
                return false;
            }
            npc.timeLeft = 1800;
            // Phase 1.5 (speech) and betrayal: no more regular attacks (MeatmetalSansTalk)
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.GetGlobalNPC<MeatmetalSansTalk>().Paused(npc))
                return false;
            timer++;
            bool two = !MeatmetalSans.InPhaseOne(npc);
            var src = npc.GetSource_FromAI();
            Vector2 eyes = npc.Top + new Vector2(0f, two ? 60f : 14f);

            // Ground bones: a "!" mark under the player, then the bones; sometimes after a BDSM throw
            if (timer % Every(npc, two ? 100 : 180) == 0)
            {
                if (Main.rand.NextFloat() < (two ? 0.5f : 0.2f))
                    Projectile.NewProjectile(src, p.Center, Vector2.Zero, ModContent.ProjectileType<SansThrow>(), 1, 0f, Main.myPlayer, p.whoAmI, Main.rand.Next(4));
                else
                    SansWarning.Spawn(src, Ground(p.Center) , -Vector2.UnitY);
            }
            // Gaster Blasters: every 20 s (10 s in phase 2), 2 s of charge, 5 s of beam; large ones: 4 s and 4 s
            if (--nextBlaster <= 0)
            {
                nextBlaster = Every(npc, two ? 600 : 1200);
                bool big = Main.rand.NextFloat() < (two ? 0.5f : 0.0625f);
                Vector2 at = p.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * (big ? 520f : 380f);
                Projectile.NewProjectile(src, at, Vector2.Zero, ModContent.ProjectileType<SansBlaster>(), 1, 0f, Main.myPlayer, big ? 1f : 0f, p.whoAmI);
            }
            // Metal Cog spat from the mouth
            if ((timer + 60) % Every(npc, two ? 150 : 240) == 0)
                Projectile.NewProjectile(src, eyes, npc.SafeDirectionTo(p.Center).RotatedByRandom(0.3) * 8f, ModContent.ProjectileType<SansCog>(), 1, 0f, Main.myPlayer, two ? 1f : 0f);
            // Eye lasers, or fireballs
            if ((timer + 30) % Every(npc, two ? 110 : 160, true) == 0)
            {
                Vector2 v = npc.SafeDirectionTo(p.Center) * 3.5f;
                if (Main.rand.NextBool(3))
                    Projectile.NewProjectile(src, eyes, v * 1.6f, ModContent.ProjectileType<SansFireball>(), 1, 0f, Main.myPlayer);
                else
                {
                    int color = Main.rand.Next(5);
                    Projectile.NewProjectile(src, eyes, v, ModContent.ProjectileType<SansLaser>(), 1, 0f, Main.myPlayer, color, SansLaser.RuleFor(two ? Main.rand.Next(5) : color));
                }
            }
            if (two)
            {
                // Giant bone that spins 3 times at the center of the screen (the player's)
                if ((timer + 450) % Every(npc, 900) == 0)
                    Projectile.NewProjectile(src, p.Center, Vector2.Zero, ModContent.ProjectileType<SansSpinBone>(), 1, 0f, Main.myPlayer);
                // Explosive metal bones thrown in the air
                if ((timer + 100) % Every(npc, 200) == 0)
                    for (int i = 0; i < 3; i++)
                        Projectile.NewProjectile(src, eyes, new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-12f, -8f)), ModContent.ProjectileType<SansMetalBone>(), 1, 0f, Main.myPlayer);
                // Teleport every 10 s, anywhere around the player
                // Revengeance: "teleports more frequently" (7.5 s)
                if (timer % (CalamityMod.World.CalamityWorld.revenge ? 450 : 600) == 0)
                {
                    for (int i = 0; i < 30; i++)
                        Dust.NewDust(npc.position, npc.width, npc.height, DustID.BlueTorch, 0f, 0f, 100, default, 2f);
                    npc.Bottom = Ground(p.Center + new Vector2(Main.rand.NextFloat(-900f, 900f), -200f));
                    npc.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Item8, npc.Center);
                }
            }
            return false;
        }

        /// <summary>
        /// Interval of an attack depending on the mode: Expert, phase 2 "faster" (x1.2); Death, phase 2 half done
        /// (18 hits): +25%; lasers and fireballs in Expert: rate x1.3.
        /// </summary>
        public static int Every(NPC npc, int ticks, bool lasers = false)
        {
            float rate = 1f;
            bool two = !MeatmetalSans.InPhaseOne(npc);
            if (Main.expertMode && two)
                rate *= 1.2f;
            if (CalamityMod.World.CalamityWorld.death && MeatmetalSansTalk.Hits(npc) >= MeatmetalSans.PhaseOneHits + 6)
                rate *= 1.25f;
            if (lasers && Main.expertMode)
                rate *= 1.3f;
            return Math.Max(1, (int)(ticks / rate));
        }

        /// <summary>Ground below a point (60 tiles at most), otherwise the point.</summary>
        public static Vector2 Ground(Vector2 from)
        {
            Point t = from.ToTileCoordinates();
            for (int y = Math.Max(10, t.Y); y < t.Y + 60 && y < Main.maxTilesY - 10; y++)
                if (WorldGen.SolidTile(t.X, y))
                    return new Vector2(from.X, y * 16f);
            return from + new Vector2(0f, 200f);
        }
    }

    /// <summary>Base of Sans' attacks: 1 damage, Poisoned for 5 s, and invincibility reduced to 1/10 s after the hit.</summary>
    public abstract class SansProjectile : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers) => MeatmetalSansAttack.OneDamage(ref modifiers);

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 300);
            // "ignore the player's invulnerability frames": [choix] only 6 frames
            target.immuneTime = Math.Min(target.immuneTime, 6);
            for (int i = 0; i < target.hurtCooldowns.Length; i++)
                target.hurtCooldowns[i] = Math.Min(target.hurtCooldowns[i], 6);
            ExtraHit(target);
        }

        protected virtual void ExtraHit(Player target) { }

        protected static void DrawBone(Vector2 a, Vector2 b, float width, Color color)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 d = b - a;
            float rot = d.ToRotation();
            Main.EntitySpriteDraw(px, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, rot, new Vector2(0f, 0.5f), new Vector2(d.Length(), width), SpriteEffects.None);
            // Rounded ends of the bone (two bumps at each end)
            Vector2 n = d.SafeNormalize(Vector2.UnitY).RotatedBy(MathHelper.PiOver2) * width * 0.45f;
            foreach (Vector2 end in new[] { a, b })
                foreach (int s in new[] { -1, 1 })
                    Main.EntitySpriteDraw(px, end + n * s - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, rot, new Vector2(0.5f, 0.5f), new Vector2(width * 0.9f, width * 0.9f), SpriteEffects.None);
        }
    }

    /// <summary>"!" on the ground for 1 s (ai[0], ai[1] = direction of the bones), then a row of bones bursting from it.</summary>
    public class SansWarning : SansProjectile
    {
        public static void Spawn(IEntitySource src, Vector2 at, Vector2 up)
            => Projectile.NewProjectile(src, at, up, ModContent.ProjectileType<SansWarning>(), 1, 0f, Main.myPlayer);

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void OnKill(int timeLeft)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Vector2 up = Projectile.velocity.SafeNormalize(-Vector2.UnitY);
            Vector2 along = up.RotatedBy(MathHelper.PiOver2);
            for (int i = -4; i <= 4; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + along * i * 22f, up, ModContent.ProjectileType<SansGroundBone>(), 1, 0f, Main.myPlayer);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 up = Projectile.velocity.SafeNormalize(-Vector2.UnitY);
            Vector2 along = up.RotatedBy(MathHelper.PiOver2);
            if (Projectile.timeLeft / 6 % 2 == 0)
                for (int i = -4; i <= 4; i += 2)
                {
                    Vector2 at = Projectile.Center + along * i * 22f + up * 18f - Main.screenPosition;
                    Utils.DrawBorderString(Main.spriteBatch, "!", at, Color.Red, 1.4f, 0.5f, 0.5f);
                }
            return false;
        }
    }

    /// <summary>Bone that comes out of the ground (direction = velocity), stays 1/2 s then goes back in.</summary>
    public class SansGroundBone : SansProjectile
    {
        private const float Length = 110f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }

        public override bool ShouldUpdatePosition() => false;

        private float Out => Projectile.timeLeft > 50 ? (60 - Projectile.timeLeft) / 10f : Projectile.timeLeft < 15 ? Projectile.timeLeft / 15f : 1f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            Vector2 up = Projectile.velocity.SafeNormalize(-Vector2.UnitY);
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + up * Length * Out, 12f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 up = Projectile.velocity.SafeNormalize(-Vector2.UnitY);
            DrawBone(Projectile.Center, Projectile.Center + up * Length * Out, 10f, Color.White);
            return false;
        }
    }

    /// <summary>BDSM: the player (ai[0]) is thrown in a direction (ai[1]: 0 down, 1 up, 2 left, 3 right), without flight;
    /// bones burst from the surface hit.</summary>
    public class SansThrow : SansProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
        }

        private Vector2 Dir => (int)Projectile.ai[1] switch { 0 => Vector2.UnitY, 1 => -Vector2.UnitY, 2 => -Vector2.UnitX, _ => Vector2.UnitX };

        public override void AI()
        {
            Player p = Main.player[(int)Projectile.ai[0]];
            if (!p.active || p.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = p.Center;
            p.AddBuff(ModContent.BuffType<BlueDyedSoul>(), 30);
            if (p.whoAmI == Main.myPlayer)
                p.velocity = Dir * 18f;
            // Against a surface: the bones come out of it (towards the player)
            Vector2 probe = p.Center + Dir * (Dir.X != 0 ? p.width / 2f + 6f : p.height / 2f + 6f);
            if (Projectile.localAI[0] == 0 && WorldGen.SolidTile(probe.ToTileCoordinates()) && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.localAI[0] = 1;
                Vector2 surface = probe - Dir * 6f;
                SansWarning.Spawn(Projectile.GetSource_FromThis(), surface, -Dir);
                Projectile.timeLeft = 2;
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>Blue Dyed Soul Mode: blue soul, no flight or wings.</summary>
    public class BlueDyedSoul : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Slow;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.wingTime = 0;
            player.rocketTime = 0;
            player.mount.Dismount(player);
            player.gravity *= 1.5f;
        }
    }

    /// <summary>Gaster Blaster (ai[0] = 1: large, 2: fast, 3: fast and horizontal, 4: fixed, of the Mysterious Manager): aims at the player (ai[1]) while charging (2 s / 4 s), then fires a beam (5 s / 4 s).</summary>
    public class SansBlaster : SansProjectile
    {
        private bool Big => Projectile.ai[0] == 1f;
        /// <summary>ai[0] = 2: fast Gaster Blaster of the circle (phase 2 special attack).</summary>
        private bool Quick => Projectile.ai[0] is 2f or 3f;
        /// <summary>ai[0] = 3: fast and fixed, facing its velocity (platform rows).</summary>
        private bool Fixed => Projectile.ai[0] >= 3f;
        /// <summary>Stationary blaster of the Mysterious Manager: 2 s, then a 1 s ray in the direction it faces.</summary>
        private bool Manager => Projectile.ai[0] == 4f;
        private int Charge => Quick ? 40 : Big ? 240 : 120;
        private int Fire => Quick ? 30 : Manager ? 60 : Big ? 240 : 300;
        private bool Firing => Projectile.localAI[0] >= Charge;
        private float Width => Big ? 70f : 34f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2000;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool CanHitPlayer(Player target) => Firing;

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            // Mysterious Manager.txt: "Moon Burnt", 50% chance, 2 seconds
            if (Manager && Main.rand.NextBool())
                target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.Nightwither>(), 120);
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Fixed)
                Projectile.rotation = Projectile.velocity.ToRotation();
            else if (!Firing)
            {
                Player p = Main.player[(int)Projectile.ai[1]];
                if (p.active)
                    Projectile.rotation = Projectile.rotation.AngleLerp((p.Center - Projectile.Center).ToRotation(), 0.08f);
            }
            if (Projectile.localAI[0] == Charge)
                SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.7f, Pitch = Big ? -0.4f : 0f }, Projectile.Center);
            if (Projectile.localAI[0] >= Charge + Fire)
                Projectile.Kill();
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.rotation.ToRotationVector2() * 3000f, Width, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // Placeholder image: Skeletron's head (docs/SPRITES.md), mouth towards the target
            Main.instance.LoadNPC(NPCID.SkeletronHead);
            Texture2D skull = TextureAssets.Npc[NPCID.SkeletronHead].Value;
            Rectangle frame = new(0, 0, skull.Width, skull.Height / 2);
            float scale = Big ? 1.6f : 1f;
            float charge = Math.Min(1f, Projectile.localAI[0] / Charge);
            Main.EntitySpriteDraw(skull, Projectile.Center - Main.screenPosition, frame, Color.White * Math.Min(1f, charge * 3f),
                Projectile.rotation - MathHelper.PiOver2, frame.Size() / 2f, scale, SpriteEffects.None);
            if (Firing)
            {
                float left = 1f - (Projectile.localAI[0] - Charge) / Fire;
                Texture2D px = TextureAssets.MagicPixel.Value;
                float w = Width * (0.7f + 0.3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 30f)) * Math.Min(1f, left * 4f);
                Main.EntitySpriteDraw(px, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.White, Projectile.rotation,
                    new Vector2(0f, 0.5f), new Vector2(3000f, w), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Metal Cog: bounces 4 times on blocks; ai[0] = 1 (phase 2): splits into two small ones on the first bounce.</summary>
    public class SansCog : SansProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Cog;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 600;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.15f;
            Projectile.rotation += Projectile.velocity.X * 0.05f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (++Projectile.localAI[0] > 4)
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.9f;
            SoundEngine.PlaySound(SoundID.Dig with { Pitch = 0.5f }, Projectile.Center);
            if (Projectile.ai[0] == 1f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.ai[0] = 0f;
                Projectile.scale = 0.7f;
                Projectile.netUpdate = true;
                int c = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedBy(0.6), Type, 1, 0f, Main.myPlayer);
                if (c < Main.maxProjectiles)
                {
                    Main.projectile[c].scale = 0.7f;
                    Main.projectile[c].localAI[0] = Projectile.localAI[0];
                }
            }
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() / 2f, Projectile.scale * 1.4f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Slow eye laser (ai[0] = color: 0 orange, 1 blue, 2 burgundy, 3 forest green, 4 brown; ai[1] = rule rolled at
    /// creation: 0 hits if you move, 1 if you don't move, 2 never, 3 always).
    /// </summary>
    public class SansLaser : SansProjectile
    {
        private static readonly Color[] Colors = { new(255, 150, 30), new(40, 160, 255), new(128, 0, 32), new(34, 110, 34), new(130, 80, 40) };

        /// <summary>Rule of a color (burgundy / forest green: "might", 1 chance in 2; brown: one of the rules at random).</summary>
        public static float RuleFor(int color) => color switch
        {
            0 => 1f,
            1 => 0f,
            2 => Main.rand.NextBool() ? 0f : 2f,
            3 => Main.rand.NextBool() ? 3f : 1f,
            _ => Main.rand.Next(4),
        };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 360;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();

        public override bool CanHitPlayer(Player target)
        {
            bool moving = target.velocity.Length() > 0.5f;
            return (int)Projectile.ai[1] switch { 0 => moving, 1 => !moving, 2 => false, _ => true };
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Color c = Colors[(int)Projectile.ai[0] % Colors.Length];
            Main.EntitySpriteDraw(px, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), c, Projectile.rotation, new Vector2(0.5f, 0.5f), new Vector2(48f, 8f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Eye fireball: On Fire for 3 s.</summary>
    public class SansFireball : SansProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Fireball;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.rotation += 0.3f;
            Lighting.AddLight(Projectile.Center, 1f, 0.5f, 0.1f);
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch).noGravity = true;
        }

        protected override void ExtraHit(Player target) => target.AddBuff(BuffID.OnFire, 180);
    }

    /// <summary>Phase 2: giant bone at the center of the screen that makes 3 turns (6 s) then disappears.</summary>
    public class SansSpinBone : SansProjectile
    {
        private const float Half = 420f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 420;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft <= 360;

        public override void AI()
        {
            // 1 s of motionless appearance, then 3 turns in 6 s
            if (Projectile.timeLeft <= 360)
                Projectile.rotation += MathHelper.TwoPi * 3f / 360f;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            Vector2 d = Projectile.rotation.ToRotationVector2() * Half;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - d, Projectile.Center + d, 18f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 d = Projectile.rotation.ToRotationVector2() * Half;
            DrawBone(Projectile.Center - d, Projectile.Center + d, 16f, Color.White * (Projectile.timeLeft > 360 ? 0.4f : 1f));
            return false;
        }
    }

    /// <summary>Phase 2: metal bone thrown in the air; once on the ground, it explodes 5 s later.</summary>
    public class SansMetalBone : SansProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 900;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] > 0)
            {
                Projectile.velocity = Vector2.Zero;
                // Last 4 frames: 6-tile explosion (players test contact themselves)
                if (Projectile.localAI[0] == 4)
                {
                    Projectile.Resize(96, 96);
                    SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                    for (int i = 0; i < 30; i++)
                        Dust.NewDust(Projectile.position, 96, 96, DustID.Smoke, 0f, 0f, 100, default, 1.5f);
                }
                if (--Projectile.localAI[0] <= 0)
                    Projectile.Kill();
                if (Projectile.localAI[0] < 60 && Main.rand.NextBool(3))
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);
                return;
            }
            Projectile.velocity.Y += 0.3f;
            Projectile.rotation += 0.2f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.localAI[0] <= 0)
                Projectile.localAI[0] = 300;
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 d = Projectile.rotation.ToRotationVector2() * 16f;
            Color c = Projectile.localAI[0] > 0 && Projectile.localAI[0] < 60 && Projectile.localAI[0] / 5 % 2 == 0 ? Color.OrangeRed : Color.Silver;
            DrawBone(Projectile.Center - d, Projectile.Center + d, 8f, c);
            return false;
        }
    }
}
