using System;
using System.Collections.Generic;
using CalamityFandom.Common.Debug;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.ExoEnemies
{
    /// <summary>
    /// Pages (the NPCs themselves come from WikiData/enemies.json): Exo Armada.txt, Exo Cube.txt, Exo Landmaster.txt, Exo Mine.txt, Exo Obelisk.txt, Exo Sentry.txt, Exo Sphere.txt.
    /// The enemies themselves are generated (WikiEnemy); this gives them the attacks of their pages, and the supercharge
    /// of the Exo Obelisk. Timers, ranges and speeds are ours (docs/decisions.md).
    /// </summary>
    public class ExoEnemy : GlobalNPC
    {
        public enum Kind { Armada, Cube, Landmaster, Mine, Obelisk, Sentry, Sphere }

        public const float AuraRadius = 560f;
        private const float WakeRange = 900f;

        private static readonly Dictionary<string, Kind> Kinds = new()
        {
            ["ExoArmada"] = Kind.Armada, ["ExoCube"] = Kind.Cube, ["ExoLandmaster"] = Kind.Landmaster, ["ExoMine"] = Kind.Mine,
            ["ExoObelisk"] = Kind.Obelisk, ["ExoSentry"] = Kind.Sentry, ["ExoSphere"] = Kind.Sphere,
        };

        private Kind kind;
        private int charge; // time left with the Obelisk's energy; every side runs the Obelisk, nothing to sync

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC npc, bool lateInstantiation) =>
            lateInstantiation && npc.ModNPC is WikiEnemy enemy && Kinds.ContainsKey(enemy.Name);

        /// <summary>Powered by an Exo Obelisk (or by itself for a damaged Exo Mine): condition of some of their drops.</summary>
        public bool Supercharged => charge > 0;

        private bool Shielded(NPC npc) => kind == Kind.Armada ? npc.ai[0] == 2f : Armored;

        /// <summary>Permanent energy shield of a supercharged Landmaster or Sphere: more defense.</summary>
        private bool Armored => Supercharged && kind is (Kind.Landmaster or Kind.Sphere);

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public override void SetDefaults(NPC npc)
        {
            kind = Kinds[npc.ModNPC.Name];
            npc.aiStyle = -1;
            npc.HitSound = SoundID.NPCHit4;
            npc.DeathSound = SoundID.NPCDeath14;
            npc.noGravity = kind is Kind.Armada or Kind.Mine or Kind.Sentry;
            if (kind is Kind.Cube or Kind.Mine or Kind.Obelisk)
                npc.knockBackResist = 0f;
        }

        // Their pages list no contact damage: the Obelisk has its ray, the Mine its blasts and its explosion
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => kind is not (Kind.Mine or Kind.Obelisk);

        public override bool PreAI(NPC npc)
        {
            if (charge > 0)
                charge--;
            npc.TargetClosest(false);
            Player player = Main.player[npc.target];
            bool near = player.active && !player.dead && npc.Distance(player.Center) < (kind == Kind.Armada ? 2f : 1f) * WakeRange;
            npc.reflectsProjectiles = false;
            switch (kind)
            {
                case Kind.Armada: Armada(npc, player, near); break;
                case Kind.Landmaster: Landmaster(npc, player, near); break;
                case Kind.Mine: Mine(npc, near); break;
                case Kind.Obelisk: Obelisk(npc, player, near); break;
                case Kind.Sentry: Sentry(npc, player, near); break;
                case Kind.Sphere: Sphere(npc, player, near); break;
                default: npc.velocity.X = 0f; break;
            }
            npc.defense = npc.defDefense + (Armored ? 40 : 0);
            Color light = Supercharged ? new Color(255, 200, 60) : new Color(80, 170, 255);
            Lighting.AddLight(npc.Center, light.ToVector3() * 0.6f);
            return false;
        }

        private static void SetState(NPC npc, int state)
        {
            npc.ai[0] = state;
            npc.ai[1] = 0f;
            npc.netUpdate = true;
        }

        private static void Shoot<T>(NPC npc, Vector2 from, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f) where T : ModProjectile
        {
            if (Server)
                Projectile.NewProjectile(npc.GetSource_FromAI(), from, velocity, ModContent.ProjectileType<T>(), damage, 0f, Main.myPlayer, ai0, ai1);
        }

        /// <summary>Hovers above the ground, dives, then charges behind an energy shield that deflects projectiles.</summary>
        private void Armada(NPC npc, Player player, bool near)
        {
            float speed = Supercharged ? 1.6f : 1f;
            npc.ai[1]++;
            switch ((int)npc.ai[0])
            {
                case 0: // hover
                    Vector2 want = near ? player.Center + new Vector2(npc.Center.X < player.Center.X ? -220f : 220f, -260f) : npc.Center;
                    npc.velocity = Vector2.Lerp(npc.velocity, (want - npc.Center).SafeNormalize(Vector2.Zero) * Math.Min(9f * speed, npc.Distance(want) / 12f), 0.08f);
                    if (near && npc.ai[1] > 110f / speed && npc.Center.Y < player.Center.Y - 80f)
                        SetState(npc, 1);
                    break;
                case 1: // dive to the player's height
                    npc.velocity = Vector2.Lerp(npc.velocity, new Vector2(0f, 14f * speed), 0.15f);
                    if (npc.Center.Y >= player.Center.Y - 10f || npc.collideY || npc.ai[1] > 60f)
                    {
                        SetState(npc, 2);
                        npc.velocity = Vector2.Zero;
                        npc.direction = npc.Center.X < player.Center.X ? 1 : -1;
                        SoundEngine.PlaySound(SoundID.Item93, npc.Center);
                    }
                    break;
                default: // shield, then charge
                    npc.reflectsProjectiles = true;
                    if (npc.ai[1] == 20f)
                        npc.velocity = new Vector2(npc.direction * 17f * speed, 0f);
                    if (npc.ai[1] > 20f + 45f / speed || npc.ai[1] > 22f && npc.collideX)
                        SetState(npc, 0);
                    break;
            }
            npc.rotation = npc.velocity.X * 0.015f;
        }

        /// <summary>Slides towards the player; sometimes stops to fire 3 homing Exo Rockets (5 when supercharged).</summary>
        private void Landmaster(NPC npc, Player player, bool near)
        {
            npc.ai[1]++;
            if (npc.ai[0] == 1f)
            {
                npc.velocity.X *= 0.85f;
                int rockets = Supercharged ? 5 : 3;
                if (npc.ai[1] >= 30f && (npc.ai[1] - 30f) % 12f == 0f)
                {
                    SoundEngine.PlaySound(SoundID.Item11, npc.Center);
                    Shoot<ExoRocket>(npc, npc.Top, new Vector2(npc.spriteDirection * 3f, -7f).RotatedBy((npc.ai[2] - 1f) * 0.25f), Dv.ProjDamage(60, 250, 250, 250));
                    if (++npc.ai[2] >= rockets)
                    {
                        npc.ai[2] = 0f;
                        SetState(npc, 0);
                    }
                }
                return;
            }
            Roll(npc, player, near, 7f, 0.15f, 8f);
            if (near && npc.ai[1] > 240f && npc.velocity.Y == 0f && Collision.CanHitLine(npc.Center, 1, 1, player.Center, 1, 1))
                SetState(npc, 1);
        }

        /// <summary>Rolls fast, jumps on the player and explodes a little on landing; much faster when supercharged.</summary>
        private void Sphere(NPC npc, Player player, bool near)
        {
            npc.ai[1]++;
            if (npc.ai[0] == 1f)
            {
                if (npc.ai[1] > 8f && npc.velocity.Y == 0f)
                {
                    SetState(npc, 0);
                    Shoot<ExoLanding>(npc, npc.Bottom, Vector2.Zero, Dv.ProjDamage(150, 300, 300, 300));
                }
            }
            else
            {
                Roll(npc, player, near, Supercharged ? 14f : 9f, Supercharged ? 0.35f : 0.2f, 7f);
                if (near && npc.ai[1] > 80f && npc.velocity.Y == 0f && Math.Abs(player.Center.X - npc.Center.X) < 280f)
                {
                    npc.velocity = new Vector2(MathHelper.Clamp((player.Center.X - npc.Center.X) / 38f, -12f, 12f), -10f);
                    SetState(npc, 1);
                }
            }
            npc.rotation += npc.velocity.X / (npc.width / 2f);
        }

        private static void Roll(NPC npc, Player player, bool near, float max, float acceleration, float jump)
        {
            if (!near)
            {
                npc.velocity.X *= 0.95f;
                return;
            }
            npc.direction = npc.spriteDirection = npc.Center.X < player.Center.X ? 1 : -1;
            npc.velocity.X = MathHelper.Clamp(npc.velocity.X + npc.direction * acceleration, -max, max);
            Collision.StepUp(ref npc.position, ref npc.velocity, npc.width, npc.height, ref npc.stepSpeed, ref npc.gfxOffY);
            if (npc.collideX && npc.velocity.Y == 0f)
                npc.velocity.Y = -jump;
        }

        /// <summary>Keeps its distance and fires three quick Tesla Bolts; closer and far more often when supercharged.</summary>
        private void Sentry(NPC npc, Player player, bool near)
        {
            npc.ai[1]++;
            if (!near)
            {
                npc.velocity *= 0.95f;
                npc.ai[1] = 0f;
                return;
            }
            float distance = Supercharged ? 180f : 380f;
            Vector2 away = (npc.Center - player.Center).SafeNormalize(-Vector2.UnitY);
            if (away.Y > -0.25f)
                away = new Vector2(away.X, -0.25f).SafeNormalize(-Vector2.UnitY);
            Vector2 want = player.Center + away * distance;
            npc.velocity = Vector2.Lerp(npc.velocity, (want - npc.Center) / 40f, 0.06f);
            float max = Supercharged ? 9f : 4f;
            if (npc.velocity.Length() > max)
                npc.velocity *= max / npc.velocity.Length();
            npc.spriteDirection = npc.Center.X < player.Center.X ? 1 : -1;

            int pause = Supercharged ? 55 : 150;
            float shot = npc.ai[1] - pause;
            if (shot >= 0f && shot % 8f == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item91, npc.Center);
                Shoot<TeslaBolt>(npc, npc.Center, npc.SafeDirectionTo(player.Center) * 11f, Dv.ProjDamage(230, 400, 400, 400));
                if (shot >= 16f)
                    npc.ai[1] = 0f;
            }
        }

        /// <summary>
        /// Floats in place: four plasma blasts in a cross, its turrets turn by 45°, and again. Below half life it
        /// supercharges, then glows white and explodes.
        /// </summary>
        private void Mine(NPC npc, bool near)
        {
            npc.velocity = Vector2.Zero;
            if (npc.life < npc.lifeMax / 2)
            {
                charge = 2;
                if (++npc.ai[2] >= FuseTime)
                {
                    Shoot<ExoMineExplosion>(npc, npc.Center, Vector2.Zero, Dv.ProjDamage(90000, 490000, 490000, 490000));
                    npc.active = false; // no loot: it destroyed itself
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc.whoAmI);
                    return;
                }
            }
            if (!near && !Supercharged)
                return;
            float cycle = Supercharged ? 35f : 100f;
            if (++npc.ai[1] <= cycle * 0.4f)
                npc.rotation += MathHelper.PiOver4 / (float)Math.Floor(cycle * 0.4f);
            if (npc.ai[1] < cycle)
                return;
            npc.ai[1] = 0f;
            SoundEngine.PlaySound(SoundID.Item33, npc.Center);
            for (int i = 0; i < 4; i++)
            {
                Vector2 dir = (npc.rotation + MathHelper.PiOver2 * i).ToRotationVector2();
                Shoot<VolatilePlasmaBlast>(npc, npc.Center + dir * 28f, dir * 9f, Dv.ProjDamage(300, 700, 700, 700));
            }
        }

        private const int FuseTime = 420;

        /// <summary>Motionless; awake near a player: supercharges the Exo Enemies around it and fires a deathray.</summary>
        private void Obelisk(NPC npc, Player player, bool near)
        {
            npc.velocity.X = 0f;
            if (!near)
            {
                npc.ai[1] = 0f;
                return;
            }
            charge = 2;
            foreach (NPC other in Main.ActiveNPCs)
            {
                if (other.whoAmI != npc.whoAmI && other.Distance(npc.Center) < AuraRadius && other.TryGetGlobalNPC(out ExoEnemy exo)
                    && exo.kind is not (Kind.Cube or Kind.Mine or Kind.Obelisk))
                    exo.charge = 30;
            }
            if (++npc.ai[1] < 300f)
                return;
            npc.ai[1] = 0f;
            Shoot<ExoDeathray>(npc, npc.Top + Vector2.UnitY * 6f, npc.SafeDirectionTo(player.Center), Dv.ProjDamage(500, 1000, 1000, 1000), npc.whoAmI, player.whoAmI);
        }

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            // "Found on the Surface during daytime" (the Mine: Underground): once the Exo Mechs are defeated
            Player p = spawnInfo.Player;
            if (!DownedBossSystem.downedExoMechs || spawnInfo.PlayerSafe || spawnInfo.Invasion || Subworlds.Exosphere.TheExosphere.Active || pool.Count == 0)
                return;
            bool surface = Main.dayTime && p.ZoneForest, underground = p.ZoneDirtLayerHeight && p.ZonePurity;
            if (!surface && !underground)
                return;
            foreach (var (name, value) in Kinds)
                if (value == Kind.Mine ? underground : surface)
                    pool[ModContent.Find<ModNPC>("CalamityFandom/" + name).Type] = 0.01f;
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy)
                return true;
            Vector2 at = npc.Center - screenPos + new Vector2(0f, npc.gfxOffY);
            if (kind == Kind.Obelisk && Supercharged)
            {
                Texture2D ring = ModContent.Request<Texture2D>("CalamityMod/Particles/HighResHollowCircleHardEdge").Value;
                float pulse = 1f + 0.02f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
                spriteBatch.Draw(ring, at, null, new Color(255, 200, 60, 0) * 0.25f, 0f, ring.Size() / 2f, AuraRadius * 2f * pulse / ring.Width, SpriteEffects.None, 0f);
            }
            bool sheet = Supercharged && kind is not (Kind.Mine or Kind.Cube);
            Texture2D tex = sheet ? ModContent.Request<Texture2D>($"CalamityFandom/Content/NPCs/ExoEnemies/{npc.ModNPC.Name}Charged").Value : TextureAssets.Npc[npc.type].Value;
            var flip = npc.spriteDirection == -1 && kind != Kind.Mine ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            // Feet of the ground enemies on the ground: their hitbox is a little smaller than their picture
            if (!npc.noGravity)
                at.Y += npc.height / 2f - tex.Height / 2f + 2f;
            Color color = kind == Kind.Mine ? Color.Lerp(drawColor, Color.White, Supercharged ? 1f : 0.3f) : Color.Lerp(drawColor, Color.White, 0.4f);
            spriteBatch.Draw(tex, at, null, color, npc.rotation, tex.Size() / 2f, npc.scale, flip, 0f);
            float white = kind == Kind.Mine ? MathHelper.Clamp((npc.ai[2] - FuseTime + 90f) / 90f, 0f, 1f) : 0f;
            for (int i = 0; i < 4 && white > 0f; i++)
                spriteBatch.Draw(tex, at, null, new Color(255, 255, 255, 0) * white, npc.rotation, tex.Size() / 2f, npc.scale * (1f + 0.15f * white), flip, 0f);
            if (Shielded(npc))
            {
                Texture2D shield = ModContent.Request<Texture2D>("CalamityMod/Particles/BloomRing").Value;
                Color c = Supercharged ? new Color(255, 200, 60, 0) : new Color(80, 190, 255, 0);
                spriteBatch.Draw(shield, at, null, c * 0.8f, 0f, shield.Size() / 2f, Math.Max(tex.Width, tex.Height) * 1.7f / shield.Width, SpriteEffects.None, 0f);
            }
            return false;
        }

        public override void Load() => SelfTest.ExtraChecks.Add(t =>
        {
            foreach (var (name, value) in Kinds)
            {
                bool found = ModContent.TryFind("CalamityFandom/" + name, out ModNPC npc);
                t.Expect(found && ContentSamples.NpcsByNetId[npc.Type].TryGetGlobalNPC(out ExoEnemy exo) && exo.kind == value,
                    $"{name} : comportement de sa page");
            }
        });
    }

    /// <summary>Exo Rocket of the Exo Landmaster: rises, then follows the nearest player for a while.</summary>
    public class ExoRocket : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.RocketSkeleton;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.RocketSkeleton];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Player player = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
            if (Projectile.timeLeft < 220 && Projectile.timeLeft > 100 && player.active && !player.dead)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(player.Center) * 12f, 0.06f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Dust.NewDustPerfect(Projectile.Center - Projectile.velocity, DustID.Torch, -Projectile.velocity * 0.2f, 0, default, 1.3f).noGravity = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 16; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.6f).noGravity = true;
        }
    }

    /// <summary>Tesla Bolt of the Exo Sentry: fast and straight.</summary>
    public class TeslaBolt : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.MartianTurretBolt;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.MartianTurretBolt];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.timeLeft = 200;
            Projectile.extraUpdates = 1;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 100);

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.frameCounter > 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Vector2.Zero, 0, default, 0.6f).noGravity = true;
        }
    }

    /// <summary>Volatile Plasma Blast of the Exo Mine (picture of the wiki).</summary>
    public class VolatilePlasmaBlast : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 6;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 26;
            Projectile.hostile = true;
            Projectile.timeLeft = 180;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            Projectile.frame = Projectile.timeLeft / 5 % 6;
            Lighting.AddLight(Projectile.Center, 0.3f, 0.9f, 0.3f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle frame = tex.Frame(1, 6, 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation,
                new Vector2(frame.Width / 2f, frame.Height - 18f), 1f, SpriteEffects.None);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.6f }, Projectile.Center);
            for (int i = 0; i < 14; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.GreenTorch, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.7f).noGravity = true;
        }
    }

    /// <summary>Small explosion of the Exo Sphere when it lands.</summary>
    public class ExoLanding : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 110;
            Projectile.height = 60;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 8;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ > 0f)
                return;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 26; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, i % 2 == 0 ? DustID.Smoke : DustID.Torch, 0f, -2f, 0, default, 1.6f).noGravity = true;
        }
    }

    /// <summary>Explosion of the Exo Mine: kills around it and breaks the blocks (the page: "39,916,800 block radius").</summary>
    public class ExoMineExplosion : ModProjectile
    {
        public const int Radius = 11;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = Radius * 32;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 12;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            targetHitbox.Distance(Projectile.Center) < Radius * 16f;

        public override void AI()
        {
            if (Projectile.localAI[0]++ > 0f)
                return;
            SoundEngine.PlaySound(SoundID.Item62 with { Volume = 1.2f }, Projectile.Center);
            for (int i = 0; i < 120; i++)
            {
                Vector2 v = Main.rand.NextVector2Circular(18f, 18f);
                Dust.NewDustPerfect(Projectile.Center + v, i % 3 == 0 ? DustID.Smoke : DustID.GreenTorch, v, 0, default, 2.4f).noGravity = true;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            Point at = Projectile.Center.ToTileCoordinates();
            // Same rules as the explosives of the game: chests, Dungeon, Temple... stay
            Projectile.ExplodeTiles(Projectile.Center, Radius, Math.Max(at.X - Radius, 1), Math.Min(at.X + Radius, Main.maxTilesX - 1),
                Math.Max(at.Y - Radius, 1), Math.Min(at.Y + Radius, Main.maxTilesY - 1), false);
        }
    }

    /// <summary>Prismatic Deathray of the Exo Obelisk (ai[0]), aimed at a player (ai[1]) then almost locked.</summary>
    public class ExoDeathray : ModProjectile
    {
        private const int Telegraph = 70, Duration = 70;
        private const float Length = 1500f;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2000;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Telegraph + Duration;
        }

        private bool Live => Projectile.timeLeft <= Duration;

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            NPC obelisk = Main.npc[(int)Projectile.ai[0]];
            if (!obelisk.active || obelisk.ModNPC is not WikiEnemy)
            {
                Projectile.Kill();
                return;
            }
            // ai[1] < 0: fixed ray that leaves the head of the Asura
            if (Projectile.ai[1] < 0f)
                Projectile.Center = obelisk.Top + Vector2.UnitY * 8f;
            Player player = Main.player[Math.Max(0, (int)Projectile.ai[1])];
            if (Projectile.ai[1] >= 0f)
                Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards((player.Center - Projectile.Center).ToRotation(), Live ? 0.004f : 0.05f).ToRotationVector2();
            if (Projectile.timeLeft == Duration)
                SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.7f }, Projectile.Center);
        }

        public override bool CanHitPlayer(Player target) => Live;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.velocity * Length, 26f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color prism = Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.7f % 1f, 1f, 0.6f) with { A = 0 };
            if (!Live)
            {
                Line(3f, prism * (0.2f + 0.5f * (1f - (Projectile.timeLeft - Duration) / (float)Telegraph)));
                return false;
            }
            float fade = Math.Min(1f, Math.Min(Projectile.timeLeft, Duration - Projectile.timeLeft + 1) / 8f);
            Line(40f * fade, prism * 0.5f);
            Line(26f * fade, prism);
            Line(10f * fade, new Color(255, 255, 255, 0));
            return false;
        }

        private void Line(float width, Color color) =>
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), color,
                Projectile.velocity.ToRotation(), new Vector2(0f, 0.5f), new Vector2(Length, width), SpriteEffects.None);
    }
}
