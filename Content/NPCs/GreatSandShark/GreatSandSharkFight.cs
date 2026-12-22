using System;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;
using Shark = CalamityMod.NPCs.GreatSandShark.GreatSandShark;

namespace CalamityFandom.Content.NPCs.GreatSandShark
{
    /// <summary>
    /// Wiki: Great Sand Shark.txt — the fight of the page on Calamity's boss: three phases (66% and 33% of its life), a horde of
    /// Sand Sharks between the first two, and nine attacks. Replaces the AI only; stats, loot and drawing stay where they are.
    /// Timers, speeds and counts that the page does not give are ours (docs/decisions.md).
    /// </summary>
    public class GreatSandSharkFight : GlobalNPC
    {
        private enum Move { Leap, Breach, Tail, Horde, BounceLeap, Shotgun, ToothBomb, Roar, ToothBall, Sandnados, Stream, SharkRain }

        private static readonly Move[][] Cycles =
        {
            new[] { Move.Leap, Move.Breach, Move.Tail },
            new[] { Move.BounceLeap, Move.Shotgun, Move.ToothBomb, Move.Leap },
            new[] { Move.ToothBall, Move.Sandnados, Move.Stream, Move.SharkRain, Move.BounceLeap },
        };

        private Move move = Move.Leap;
        private int timer, step, index, phase, side = 1, lost;
        private float ground, aimX;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => lateInstantiation && npc.ModNPC is Shark;

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        private static int ByMode(int normal, int expert, int rev) => CalamityWorld.revenge ? rev : Main.expertMode ? expert : normal;

        public override void SendExtraAI(NPC npc, BitWriter bits, BinaryWriter writer)
        {
            foreach (int value in new[] { (int)move, timer, step, index, phase, side })
                writer.Write((short)value);
            writer.Write(ground);
            writer.Write(aimX);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bits, BinaryReader reader)
        {
            move = (Move)reader.ReadInt16();
            timer = reader.ReadInt16();
            step = reader.ReadInt16();
            index = reader.ReadInt16();
            phase = reader.ReadInt16();
            side = reader.ReadInt16();
            ground = reader.ReadSingle();
            aimX = reader.ReadSingle();
        }

        public override bool PreAI(NPC npc)
        {
            npc.TargetClosest(false);
            Player player = Main.player[npc.target];
            if (!player.active || player.dead || npc.Distance(player.Center) > 6000f)
            {
                npc.velocity = Vector2.Lerp(npc.velocity, new Vector2(0f, 16f), 0.05f);
                if (++lost > 180)
                    npc.active = false;
                return false;
            }
            lost = 0;
            if (!Terraria.GameContent.Events.Sandstorm.Happening && Server)
                CalamityWorld.StartSandstorm();

            // "Enrages outside of the Desert biome, increasing its attack speed and damage drastically"
            bool enraged = !player.ZoneDesert && !player.ZoneUndergroundDesert;
            npc.damage = (int)(npc.defDamage * (enraged ? 2f : 1f));
            npc.dontTakeDamage = move == Move.Horde;
            // ai[0]: phase to start in (footage and tests)
            if (npc.ai[0] > phase)
            {
                phase = (int)npc.ai[0];
                move = Cycles[phase][index++];
            }
            // Its center is under the sand half of the time: without this it is drawn black
            if (npc.Top.Y < ground + 40f)
                Lighting.AddLight(npc.Center, 0.75f, 0.7f, 0.55f);
            if (timer == 0)
                ground = GroundBelow(player);
            timer++;
            Do(npc, player, enraged);
            if (enraged && move != Move.Horde && move != Move.Roar && timer > 0 && timer % 2 == 0)
                Do(npc, player, true, timer++ >= 0);
            Face(npc, player);
            return false;
        }

        /// <summary>Height of the sand under the player (40 blocks at most).</summary>
        private static float GroundBelow(Player player)
        {
            Point at = player.Bottom.ToTileCoordinates();
            for (int y = at.Y; y < at.Y + 40; y++)
                if (WorldGen.InWorld(at.X, y, 5) && WorldGen.SolidTile(at.X, y))
                    return y * 16f;
            return player.Bottom.Y + 160f;
        }

        private void Face(NPC npc, Player player)
        {
            if (Math.Abs(npc.velocity.X) > 0.5f)
                npc.direction = Math.Sign(npc.velocity.X);
            else
                npc.direction = npc.Center.X < player.Center.X ? 1 : -1;
            npc.spriteDirection = -npc.direction;
            if (npc.velocity.Length() > 2f)
                npc.rotation = npc.rotation.AngleLerp(npc.velocity.ToRotation() + (npc.direction == -1 ? MathHelper.Pi : 0f), 0.25f);
            else
                npc.rotation = npc.rotation.AngleLerp(0f, 0.1f);
        }

        private void Next(NPC npc)
        {
            int wanted = npc.life > npc.lifeMax * 0.66f ? 0 : npc.life > npc.lifeMax * 0.33f ? 1 : 2;
            timer = step = 0;
            if (wanted > phase)
            {
                phase++;
                index = 0;
                move = phase == 1 ? Move.Horde : Move.Roar;
            }
            else
                move = Cycles[phase][index++ % Cycles[phase].Length];
            side = -side;
            npc.netUpdate = true;
        }

        private static void Swim(NPC npc, Vector2 to, float speed, float turn = 0.08f)
        {
            Vector2 d = to - npc.Center;
            npc.velocity = Vector2.Lerp(npc.velocity, d.SafeNormalize(Vector2.Zero) * Math.Min(speed, d.Length() / 6f), turn);
        }

        /// <summary>Launches the shark on an arc that passes over the player.</summary>
        private void Jump(NPC npc, Player player, float height)
        {
            aimX = player.Center.X;
            float vy = -(float)Math.Sqrt(2f * Gravity * Math.Max(200f, npc.Center.Y - (player.Center.Y - height)));
            npc.velocity = new Vector2(MathHelper.Clamp((aimX - npc.Center.X) / (-vy / Gravity), -20f, 20f), vy);
            Splash(npc, 0);
            npc.netUpdate = true;
        }

        private const float Gravity = 0.45f;

        private static void Splash(NPC npc, int sand)
        {
            SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.4f }, npc.Center);
            for (int i = 0; i < 40 && !Main.dedServ; i++)
                Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(120f, 30f), DustID.Sand, new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-10f, -2f)), 0, default, 1.8f);
            for (int i = 0; i < sand; i++)
                Shoot(npc, npc.Center, (MathHelper.TwoPi * i / sand).ToRotationVector2() * 8f, SandSharkShot.Kind.Sand);
        }

        private static void Shoot(NPC npc, Vector2 from, Vector2 velocity, SandSharkShot.Kind kind, float extra = 0f)
        {
            if (!Server)
                return;
            int damage = kind switch
            {
                SandSharkShot.Kind.Sand or SandSharkShot.Kind.HeavySand or SandSharkShot.Kind.Sandnado => Dv.ProjDamage(70, 150, 170, 190),
                SandSharkShot.Kind.Shark => Dv.ProjDamage(100, 160, 200, 260),
                _ => Dv.ProjDamage(100, 160, 200, 220),
            };
            Projectile.NewProjectile(npc.GetSource_FromAI(), from, velocity, ModContent.ProjectileType<SandSharkShot>(), npc.damage > npc.defDamage ? damage * 2 : damage,
                0f, Main.myPlayer, (int)kind, extra);
        }

        private void Do(NPC npc, Player player, bool enraged, bool _ = true)
        {
            Vector2 under = new(player.Center.X, ground + 160f);
            switch (move)
            {
                // Dives beside the player, then leaps over them and drops sand
                case Move.Leap:
                case Move.BounceLeap:
                    if (step == 0)
                    {
                        Vector2 start = under + new Vector2(side * 520f, 120f);
                        Swim(npc, start, 24f, 0.12f);
                        if (npc.Distance(start) < 90f && timer > 35 || timer > 130)
                        {
                            step = 1;
                            Jump(npc, player, 260f);
                            if (move == Move.BounceLeap)
                                Ring(npc, 16);
                        }
                        break;
                    }
                    npc.velocity.Y += Gravity;
                    if (move == Move.Leap && timer % 6 == 0 && npc.Center.Y < ground)
                        Shoot(npc, npc.Center, new Vector2(0f, 6f), SandSharkShot.Kind.Sand);
                    // The bounce, where the player was when the attack started
                    if (move == Move.BounceLeap && step == 1 && npc.velocity.Y > 0f && npc.Bottom.Y >= ground)
                    {
                        step = 2;
                        npc.velocity.Y = -14f;
                        Splash(npc, 0);
                        Ring(npc, 20);
                    }
                    if (npc.velocity.Y > 0f && npc.Center.Y > ground + 200f)
                        Next(npc);
                    break;

                // Out of the sand and back, one side after the other
                case Move.Breach:
                    if (step % 2 == 0)
                    {
                        Vector2 start = under + new Vector2(side * 380f, 60f);
                        Swim(npc, start, 26f, 0.16f);
                        if (npc.Distance(start) < 80f || timer > 90)
                        {
                            step++;
                            timer = 1;
                            npc.velocity = new Vector2(-side * 5f, -17f);
                            npc.netUpdate = true;
                        }
                        break;
                    }
                    float before = npc.Center.Y;
                    npc.velocity.Y += 0.6f;
                    if (before >= ground && before + npc.velocity.Y < ground || before <= ground && before + npc.velocity.Y > ground)
                        Splash(npc, 12);
                    if (npc.velocity.Y > 0f && npc.Center.Y > ground + 120f)
                    {
                        side = -side;
                        timer = 1;
                        if (++step >= 2 * (1 + ByMode(2, 3, 4)))
                            Next(npc);
                    }
                    break;

                // Only the tail comes out, and throws sand upward
                case Move.Tail:
                    Vector2 near = under + new Vector2(side * 260f, -60f);
                    Swim(npc, near, 22f, 0.12f);
                    if (timer is >= 60 and <= 140 && timer % 10 == 0)
                        for (int i = 0; i < 3; i++)
                            Shoot(npc, new Vector2(npc.Center.X, ground - 20f), new Vector2(Main.rand.NextFloat(-8f, 8f), Main.rand.NextFloat(-17f, -11f)), SandSharkShot.Kind.HeavySand);
                    if (timer > 170)
                        Next(npc);
                    break;

                // 66%: roars and waits below until its Sand Sharks are defeated
                case Move.Horde:
                    Swim(npc, under + new Vector2((float)Math.Sin(timer * 0.02f) * 500f, 420f), 14f);
                    if (timer == 1)
                    {
                        Roar(npc);
                        for (int i = 0; i < ByMode(5, 6, 8) && Server; i++)
                            NPC.NewNPC(npc.GetSource_FromAI(), (int)(player.Center.X + (i % 2 == 0 ? 1 : -1) * (400 + 90 * i)), (int)ground + 60, NPCID.SandShark, 0, 0f, 0f, 0f, 0f, npc.target);
                    }
                    bool left = Main.npc.Any(n => n.active && n.type == NPCID.SandShark && n.Distance(player.Center) < 3000f);
                    if (timer > 60 && !left || timer > 2700)
                    {
                        npc.dontTakeDamage = false;
                        Next(npc);
                    }
                    break;

                // Its head out of the sand: teeth, in a blast; the farther the player, the longer the warning
                case Move.Shotgun:
                    if (step == 0)
                    {
                        Vector2 spot = new(player.Center.X + side * 330f, ground - 10f);
                        Swim(npc, spot, 24f, 0.14f);
                        if (npc.Distance(spot) < 60f || timer > 90)
                        {
                            step = 1;
                            timer = 1;
                            Splash(npc, 0);
                            float longest = CalamityWorld.death ? 1.5f : CalamityWorld.revenge ? 2f : 3f;
                            aimX = 60f * longest * MathHelper.Clamp(npc.Distance(player.Center) / 1200f, 0.25f, 1f);
                        }
                        break;
                    }
                    npc.velocity *= 0.85f;
                    if (!Main.dedServ && timer < aimX)
                        Dust.NewDustPerfect(Mouth(npc) + Main.rand.NextVector2Circular(50f, 50f), DustID.GoldFlame, Vector2.Zero, 0, default, 1.5f).noGravity = true;
                    if (timer == (int)aimX + 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item38, npc.Center);
                        for (int i = 0; i < 11; i++)
                            Shoot(npc, Mouth(npc), Mouth(npc).SafeDirectionTo(player.Center).RotatedByRandom(0.35f) * Main.rand.NextFloat(11f, 17f), SandSharkShot.Kind.Tooth);
                    }
                    if (timer > aimX + 40f)
                        Next(npc);
                    break;

                case Move.ToothBomb:
                    Swim(npc, new Vector2(player.Center.X + side * 420f, ground - 10f), 22f, 0.12f);
                    if (timer == 80)
                        Shoot(npc, Mouth(npc), new Vector2(Math.Sign(player.Center.X - npc.Center.X) * 7f, -9f), SandSharkShot.Kind.Bomb, ByMode(2, 3, 4));
                    if (timer > 190)
                        Next(npc);
                    break;

                // 33%: the sandstorm rises
                case Move.Roar:
                    npc.velocity *= 0.9f;
                    if (timer == 20)
                        Roar(npc);
                    if (!Main.dedServ && Main.LocalPlayer.Distance(npc.Center) < 3000f)
                        for (int i = 0; i < 6; i++)
                            Dust.NewDustPerfect(Main.LocalPlayer.Center + new Vector2(Main.rand.NextFloat(-1000f, 1000f), Main.rand.NextFloat(-600f, 600f)), DustID.Sandnado, new Vector2(Main.windSpeedCurrent * 30f, 0f), 100, default, 1.5f).noGravity = true;
                    if (timer > 90)
                        Next(npc);
                    break;

                // A ball of teeth, struck by the tail
                case Move.ToothBall:
                    if (step == 0)
                    {
                        Vector2 at = player.Center + new Vector2(side * 520f, -160f);
                        Swim(npc, at, 26f, 0.12f);
                        if (timer == 70)
                            Shoot(npc, npc.Center + new Vector2(-side * 130f, -60f), new Vector2(0f, -1.5f), SandSharkShot.Kind.Ball, 25f);
                        if (timer == 95)
                        {
                            npc.velocity = npc.SafeDirectionTo(player.Center) * 12f;
                            SoundEngine.PlaySound(SoundID.Item71, npc.Center);
                            step = 1;
                        }
                        break;
                    }
                    npc.velocity *= 0.94f;
                    if (timer > 150)
                        Next(npc);
                    break;

                case Move.Sandnados:
                    Swim(npc, under + new Vector2(0f, -40f), 22f, 0.12f);
                    if (timer == 70)
                    {
                        Roar(npc);
                        foreach (int way in new[] { -1, 1 })
                            Shoot(npc, new Vector2(npc.Center.X + way * 200f, ground - SandSharkShot.NadoHeight / 2f), new Vector2(way * 7f, 0f), SandSharkShot.Kind.Sandnado);
                    }
                    if (timer > 150)
                        Next(npc);
                    break;

                case Move.Stream:
                    Swim(npc, player.Center + new Vector2(side * 560f, -220f), 18f, 0.07f);
                    if (timer is > 60 and < 150 && timer % 3 == 0)
                    {
                        if (timer % 9 == 0)
                            SoundEngine.PlaySound(SoundID.Item17, npc.Center);
                        Shoot(npc, Mouth(npc), Mouth(npc).SafeDirectionTo(player.Center).RotatedByRandom(0.08f) * 15f, SandSharkShot.Kind.Tooth);
                    }
                    if (timer > 180)
                        Next(npc);
                    break;

                // Lines first, then evenly spaced sharks, straight up and back down
                case Move.SharkRain:
                    Swim(npc, under + new Vector2(0f, 260f), 20f);
                    if (timer == 40)
                    {
                        Roar(npc);
                        for (int i = -6; i <= 6; i++)
                            Shoot(npc, new Vector2(player.Center.X + i * 190f, ground + 60f), Vector2.Zero, SandSharkShot.Kind.Shark);
                    }
                    if (timer > 210)
                        Next(npc);
                    break;
            }
        }

        private static Vector2 Mouth(NPC npc) => npc.Center + new Vector2(npc.direction * 120f, 0f).RotatedBy(npc.rotation);

        private static void Ring(NPC npc, int sand)
        {
            for (int i = 0; i < sand; i++)
                Shoot(npc, npc.Center, (MathHelper.TwoPi * i / sand).ToRotationVector2() * 9f, SandSharkShot.Kind.Sand);
        }

        private static void Roar(NPC npc)
        {
            SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.3f }, npc.Center);
            if (!Main.dedServ && Main.LocalPlayer.Distance(npc.Center) < 3000f)
                Main.LocalPlayer.Calamity().GeneralScreenShakePower = 8f;
        }

        public override void Load() => SelfTest.ExtraChecks.Add(t =>
            t.Expect(ContentSamples.NpcsByNetId[ModContent.NPCType<Shark>()].TryGetGlobalNPC(out GreatSandSharkFight _), "Great Sand Shark : combat de sa page"));
    }

    /// <summary>Projectiles of the Great Sand Shark: ai[0] = kind, ai[1] = bounces of the bomb or delay of the ball.</summary>
    public class SandSharkShot : ModProjectile
    {
        public enum Kind { Sand, HeavySand, Tooth, Bomb, Ball, Sandnado, Shark }

        public const float NadoHeight = 900f;
        private const int Warning = 60;

        private Kind What => (Kind)(int)Projectile.ai[0];

        public override string Texture => "CalamityMod/Projectiles/Boss/SandTooth";

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1200;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        private int Age => (int)Projectile.localAI[0];

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
            {
                if (What is Kind.Bomb or Kind.Ball)
                    Projectile.Resize(44, 44);
                else if (What == Kind.Sandnado)
                    Projectile.Resize(70, (int)NadoHeight);
                else if (What == Kind.Shark)
                    Projectile.Resize(50, 90);
                Projectile.localAI[1] = Projectile.Center.Y;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            switch (What)
            {
                case Kind.HeavySand:
                    Projectile.velocity.Y += 0.3f;
                    break;
                case Kind.Bomb:
                    Projectile.tileCollide = Age > 10;
                    Projectile.velocity.Y += 0.35f;
                    Projectile.rotation = Projectile.localAI[0] * 0.15f;
                    break;
                case Kind.Ball: // hit by the tail after ai[1]: very fast, then slower and slower
                    Projectile.rotation = Projectile.localAI[0] * 0.2f;
                    if (Age == (int)Projectile.ai[1])
                        Projectile.velocity = Projectile.SafeDirectionTo(Main.player[Player.FindClosest(Projectile.position, 1, 1)].Center) * 42f;
                    else if (Age > Projectile.ai[1])
                        Projectile.velocity *= 0.975f;
                    if (Age > Projectile.ai[1] + 140f)
                        Projectile.Kill();
                    break;
                case Kind.Sandnado: // follows the dunes, and stops at a wall of 7 blocks
                    Projectile.rotation = 0f;
                    if (Solid(-104f))
                        Projectile.Kill();
                    else if (Solid(-8f))
                        Projectile.position.Y -= 8f;
                    else if (!Solid(8f))
                        Projectile.position.Y += 8f;
                    break;
                case Kind.Shark:
                    Projectile.velocity.Y = Age < Warning ? 0f : Age == Warning ? -19f : Projectile.velocity.Y + 0.28f;
                    if (Age > Warning && Projectile.velocity.Y > 0f && Projectile.Center.Y > Projectile.localAI[1] + 60f)
                        Projectile.Kill();
                    break;
            }
            if (What <= Kind.HeavySand && Main.rand.NextBool(2))
                Dust.NewDustPerfect(Projectile.Center, DustID.Sand, Vector2.Zero, 0, default, 1.2f).noGravity = true;
        }

        private bool Solid(float offset)
        {
            Point at = (Projectile.Bottom + new Vector2(0f, offset)).ToTileCoordinates();
            return WorldGen.InWorld(at.X, at.Y, 5) && WorldGen.SolidTile(at.X, at.Y);
        }

        public override bool CanHitPlayer(Player target) => What != Kind.Shark || Age > Warning;

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (What != Kind.Bomb)
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y == oldVelocity.Y)
                return false;
            Projectile.velocity.Y = -Math.Max(9f, Math.Abs(oldVelocity.Y) * 0.9f);
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Projectile.owner == Main.myPlayer)
                for (int i = 0; i < 12; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, (MathHelper.TwoPi * i / 12f).ToRotationVector2() * 9f, Type, Projectile.damage, 0f, Projectile.owner, (int)Kind.Tooth);
            return --Projectile.ai[1] <= 0f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 at = Projectile.Center - Main.screenPosition;
            Color light = Color.Lerp(lightColor, Color.White, 0.5f);
            if (What == Kind.Shark)
            {
                if (Age < Warning)
                {
                    Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, at, new Rectangle(0, 0, 1, 1), new Color(255, 200, 90, 0) * (0.2f + 0.5f * Age / Warning), -MathHelper.PiOver2,
                        new Vector2(0f, 0.5f), new Vector2(720f, 3f), SpriteEffects.None);
                    return false;
                }
                Main.instance.LoadNPC(NPCID.SandShark);
                Texture2D shark = TextureAssets.Npc[NPCID.SandShark].Value;
                Rectangle one = shark.Frame(1, Main.npcFrameCount[NPCID.SandShark], 0, Age / 5 % Main.npcFrameCount[NPCID.SandShark]);
                Main.EntitySpriteDraw(shark, at, one, light, Projectile.velocity.Y < 0f ? MathHelper.PiOver2 : -MathHelper.PiOver2, one.Size() / 2f, 1f, SpriteEffects.None);
                return false;
            }
            if (What == Kind.Sandnado)
            {
                Main.instance.LoadProjectile(ProjectileID.SandnadoHostile);
                Texture2D swirl = TextureAssets.Projectile[ProjectileID.SandnadoHostile].Value;
                float fade = MathHelper.Clamp(Age / 20f, 0f, 1f);
                // A dark layer behind a bright one: it has to stand out against the sky of a sandstorm
                for (int layer = 0; layer < 2; layer++)
                    for (float y = 0f; y < NadoHeight; y += 10f)
                    {
                        float up = y / NadoHeight;
                        Main.EntitySpriteDraw(swirl, Projectile.Bottom - Main.screenPosition - new Vector2((float)Math.Sin(Age * 0.08f + y * 0.012f) * 14f, y), null,
                            (layer == 0 ? new Color(92, 58, 24) : new Color(255, 214, 120)) * (layer == 0 ? 0.8f : 0.6f) * fade, Age * 0.12f + y * 0.05f, swirl.Size() / 2f,
                            (0.7f + 1.1f * up) * (layer == 0 ? 1.25f : 0.9f), SpriteEffects.None);
                    }
                return false;
            }
            bool sand = What <= Kind.HeavySand, ball = What is Kind.Bomb or Kind.Ball;
            if (sand)
                Main.instance.LoadProjectile(ProjectileID.SandBallFalling);
            Texture2D tex = sand ? TextureAssets.Projectile[ProjectileID.SandBallFalling].Value
                : ball ? ModContent.Request<Texture2D>("CalamityMod/NPCs/OldDuke/OldDukeToothBall").Value : TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, at, null, ball ? Color.Lerp(light, Color.SandyBrown, 0.5f) : light, Projectile.rotation, tex.Size() / 2f, sand ? 1.3f : 1f, SpriteEffects.None);
            return false;
        }
    }
}
