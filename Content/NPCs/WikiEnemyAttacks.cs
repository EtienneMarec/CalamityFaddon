using System;
using System.Collections.Generic;
using CalamityFandom.Common.Debug;
using CalamityFandom.Content.NPCs.ExoEnemies;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs
{
    /// <summary>
    /// Attacks and spawns that the wiki describes in prose for its generated enemies (WikiEnemy): added on top of their
    /// vanilla AI. Projectile damage: infobox of each page. Timers, ranges and spawn weights are ours (docs/decisions.md).
    /// </summary>
    public class WikiEnemyAttacks : GlobalNPC
    {
        private delegate void Attack(WikiEnemyAttacks self, NPC npc, Player player);

        private static readonly Dictionary<string, Attack> Attacks = new()
        {
            ["FamineSlime"] = (s, n, p) => s.Darts(n, p, EnemyShot.Look.Sulphur, 20, 40),
            ["WarSlime"] = (s, n, p) => s.Darts(n, p, EnemyShot.Look.Brimstone, 74, 148),
            ["DeathSlime"] = (s, n, p) => s.Darts(n, p, EnemyShot.Look.Phantom, 114, 228),
            ["PrimalAspid"] = (s, n, p) => s.Aspid(n, p),
            ["ClockworkBat"] = (s, n, p) => s.Every(n, p, 200, 700f, () => Shoot(n, EnemyShot.Look.Fireball, Aim(n, p, 9f), 100, 150)),
            ["SideMollusk"] = (s, n, p) => s.Burst(n, p, 160, 12, 2, () => Shoot(n, EnemyShot.Look.Phantasmal, Aim(n, p, 10f), 120, 240)),
            ["Frigidemon"] = (s, n, p) => s.Frigidemon(n, p),
            ["Asura"] = (s, n, p) => s.Every(n, p, 300, 900f, () => Ray(n, p)),
            ["KingOfConstellationsTenryu"] = (s, n, p) => s.Tenryu(n, p),
            ["DivinerValkyrie"] = (s, n, p) => s.Valkyrie(n, p),
            ["LifeSlime"] = (s, n, p) => s.LifeSlime(n, p),
            ["GlacialSlime"] = (s, n, p) => s.GlacialSlime(n),
            ["BananaClown"] = (s, n, p) => s.Every(n, p, 260, 500f, () => Shoot(n, EnemyShot.Look.Banana, Lob(n, p), 30, 60)),
            ["DepressedCephalopod"] = (s, n, p) => s.Every(n, p, 130, 650f, () => Fan(n, EnemyShot.Look.Bullet, Aim(n, p, 12f), 4, 0.14f, 90, 140)),
            ["EvilAnimatronic"] = (s, n, p) => s.Every(n, p, 170, 600f, () => Shoot(n, EnemyShot.Look.Pizza, Aim(n, p, 13f), 100, 200, n.whoAmI)),
            ["TallMan"] = (s, n, p) => s.TallMan(n, p),
        };

        private int timer, count;
        private bool airborne;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC npc, bool lateInstantiation) =>
            lateInstantiation && npc.ModNPC is WikiEnemy enemy && Attacks.ContainsKey(enemy.Name);

        public override void SetDefaults(NPC npc)
        {
            // Their "flier" AI is the Demon Eye's, which flees in daylight; the Aspid "will chase it relentlessly"
            if (npc.ModNPC.Name is "PrimalAspid" or "Frigidemon" or "SideMollusk")
            {
                npc.aiStyle = NPCAIStyleID.Flying;
                npc.ModNPC.AIType = NPCID.EaterofSouls;
            }
        }

        public override void PostAI(NPC npc)
        {
            Player player = Main.player[npc.target is >= 0 and < Main.maxPlayers ? npc.target : 0];
            if (player.active && !player.dead)
                Attacks[npc.ModNPC.Name](this, npc, player);
        }

        private static Vector2 Aim(NPC npc, Player player, float speed) => npc.DirectionTo(player.Center) * speed;

        private static Vector2 Lob(NPC npc, Player player) => new(MathHelper.Clamp((player.Center.X - npc.Center.X) / 45f, -9f, 9f), -7f);

        private static bool Sees(NPC npc, Player player) => Collision.CanHitLine(npc.position, npc.width, npc.height, player.position, player.width, player.height);

        // The timers live on the server (or in single player): the projectiles it creates are synced to everyone
        private static void Shoot(NPC npc, EnemyShot.Look look, Vector2 velocity, int normal, int expert, float extra = 0f, Vector2? from = null)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(npc.GetSource_FromAI(), from ?? npc.Center, velocity, ModContent.ProjectileType<EnemyShot>(),
                    Dv.ProjDamage(normal, expert, expert, expert), 0f, Main.myPlayer, (int)look, extra);
        }

        private static void Fan(NPC npc, EnemyShot.Look look, Vector2 velocity, int shots, float spread, int normal, int expert)
        {
            for (int i = 0; i < shots; i++)
                Shoot(npc, look, velocity.RotatedBy((i - (shots - 1) / 2f) * spread), normal, expert);
        }

        private void Every(NPC npc, Player player, int time, float range, Action attack)
        {
            if (++timer < time || npc.Distance(player.Center) > range || !Sees(npc, player))
                return;
            timer = 0;
            SoundEngine.PlaySound(SoundID.Item17, npc.Center);
            attack();
        }

        private void Burst(NPC npc, Player player, int time, int gap, int shots, Action attack)
        {
            timer++;
            if (timer < time || count == 0 && (npc.Distance(player.Center) > 800f || !Sees(npc, player)))
                return;
            if ((timer - time) % gap != 0)
                return;
            attack();
            SoundEngine.PlaySound(SoundID.Item12, npc.Center);
            if (++count >= shots)
                timer = count = 0;
        }

        /// <summary>"High-velocity darts whenever they get too close to it or travel above it".</summary>
        private void Darts(NPC npc, Player player, EnemyShot.Look look, int normal, int expert)
        {
            Vector2 d = player.Center - npc.Center;
            if (d.Length() < 260f || Math.Abs(d.X) < 120f && d.Y is < 0f and > -600f)
                Every(npc, player, 70, 700f, () => Shoot(npc, look, Aim(npc, player, 15f), normal, expert));
            else if (timer < 40)
                timer++;
        }

        private void Aspid(NPC npc, Player player)
        {
            if (timer > 150 && !Main.dedServ)
                Dust.NewDustPerfect(npc.Center + new Vector2(npc.direction * 14f, 6f), DustID.Torch, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.4f).noGravity = true;
            Every(npc, player, 190, 600f, () => Fan(npc, EnemyShot.Look.Aspid, Aim(npc, player, 8f), 3, 0.3f, 50, 100));
        }

        /// <summary>5 sets of 3 halberds near the player, 8 faster ones under 25% of its life.</summary>
        private void Frigidemon(NPC npc, Player player)
        {
            bool rage = npc.life < npc.lifeMax / 4;
            Burst(npc, player, rage ? 200 : 300, rage ? 16 : 26, rage ? 8 : 5, () =>
            {
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                for (int i = 0; i < 3; i++)
                {
                    Vector2 at = player.Center + (angle + i * 0.35f).ToRotationVector2() * 340f;
                    Shoot(npc, EnemyShot.Look.Halberd, at.DirectionTo(player.Center) * (rage ? 2.5f : 1.5f), 200, 360, 0f, at);
                }
            });
        }

        private static void Ray(NPC npc, Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Top + Vector2.UnitY * 8f, Vector2.UnitX * (player.Center.X < npc.Center.X ? -1f : 1f),
                    ModContent.ProjectileType<ExoDeathray>(), Dv.ProjDamage(100, 200, 200, 200), 0f, Main.myPlayer, npc.whoAmI, -1f);
        }

        /// <summary>Puts the enemy on the ground near the player, on the side given; false if there is no room.</summary>
        private static bool TeleportNear(NPC npc, Player player, float distance)
        {
            foreach (float side in new[] { distance, -distance })
            {
                Vector2 at = player.Center + new Vector2(side, -80f) - npc.Size / 2f;
                for (int i = 0; i < 14; i++, at.Y += 16f)
                {
                    if (Collision.SolidCollision(at, npc.width, npc.height) || !Collision.SolidCollision(at + Vector2.UnitY * 16f, npc.width, npc.height))
                        continue;
                    Poof(npc);
                    npc.position = at;
                    npc.velocity = Vector2.Zero;
                    npc.netUpdate = true;
                    Poof(npc);
                    return true;
                }
            }
            return false;
        }

        private static void Poof(NPC npc)
        {
            SoundEngine.PlaySound(SoundID.Item8, npc.Center);
            for (int i = 0; i < 20 && !Main.dedServ; i++)
                Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.BlueTorch, 0f, 0f, 0, default, 1.6f).noGravity = true;
        }

        private void Tenryu(NPC npc, Player player)
        {
            if (++timer < 300 || npc.Distance(player.Center) > 1400f || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            timer = 0;
            TeleportNear(npc, player, 220f);
            Shoot(npc, EnemyShot.Look.Stratus, Aim(npc, player, 12f), 200, 400);
        }

        /// <summary>Immobile, teleports every 10 seconds.</summary>
        private void TallMan(NPC npc, Player player)
        {
            npc.velocity.X = 0f;
            if (++timer < 600 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            timer = 0;
            TeleportNear(npc, player, Main.rand.NextFloat(200f, 420f));
        }

        private void Valkyrie(NPC npc, Player player)
        {
            Every(npc, player, 220, 900f, () =>
            {
                if (count++ % 2 == 0)
                {
                    Fan(npc, EnemyShot.Look.Spear, Aim(npc, player, 9f), 5, 0.4f, 100, 200);
                    return;
                }
                for (int i = 0; i < 6; i++) // gusts of wind from around the player
                {
                    Vector2 at = player.Center + (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 420f;
                    Shoot(npc, EnemyShot.Look.Wind, at.DirectionTo(player.Center) * 7f, 100, 200, 0f, at);
                }
            });
        }

        /// <summary>Icicles, thorns under the player, meteors that split: the three components of the Life Alloy.</summary>
        private void LifeSlime(NPC npc, Player player) => Every(npc, player, 130, 900f, () =>
        {
            switch (count++ % 3)
            {
                case 0: Fan(npc, EnemyShot.Look.Icicle, Aim(npc, player, 12f), 5, 0.16f, 100, 200); break;
                case 1:
                    for (int i = -2; i <= 2; i++)
                        Shoot(npc, EnemyShot.Look.Thorn, new Vector2(i * 0.6f, -13f), 100, 200, 0f, player.Bottom + new Vector2(i * 46f, 220f));
                    break;
                default:
                    for (int i = -1; i <= 1; i++)
                        Shoot(npc, EnemyShot.Look.Meteor, new Vector2(i * 1.5f, 9f), 100, 200, 0f, player.Center + new Vector2(i * 160f, -520f));
                    break;
            }
        });

        /// <summary>A high jump every 6 jumps, and a glacier where it lands.</summary>
        private void GlacialSlime(NPC npc)
        {
            bool ground = npc.velocity.Y == 0f;
            if (!ground && !airborne && npc.velocity.Y < 0f && ++count % 6 == 0)
            {
                npc.velocity.Y -= 7f;
                npc.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item28, npc.Center);
            }
            if (ground && airborne && count > 0 && count % 6 == 0)
                Shoot(npc, EnemyShot.Look.Glacier, Vector2.Zero, 90, 144, 0f, npc.Bottom - Vector2.UnitY * 36f);
            airborne = !ground;
        }

        public override void OnKill(NPC npc)
        {
            // "It will explode into bouncing gore projectiles"
            if (npc.ModNPC.Name == "DepressedCephalopod")
                for (int i = 0; i < 8; i++)
                    Shoot(npc, EnemyShot.Look.Gore, new Vector2(Main.rand.NextFloat(-7f, 7f), Main.rand.NextFloat(-9f, -4f)), 90, 140);
        }

        public override void Load() => SelfTest.ExtraChecks.Add(t =>
        {
            foreach (string name in Attacks.Keys)
                t.Expect(ModContent.TryFind("CalamityFandom/" + name, out ModNPC npc) && ContentSamples.NpcsByNetId[npc.Type].TryGetGlobalNPC(out WikiEnemyAttacks _),
                    $"{name} : attaques de sa page");
            foreach (var (name, _, _) in WikiEnemySpawns.Rules)
                t.Expect(ModContent.TryFind("CalamityFandom/" + name, out ModNPC _), $"{name} : apparition");
        });
    }

    /// <summary>Spawns written in the text of the pages, for the enemies whose infobox names an event or a boss.</summary>
    public class WikiEnemySpawns : GlobalNPC
    {
        private static bool Eclipse(Player p) => Main.eclipse && p.ZoneOverworldHeight && DownedBossSystem.downedDoG;

        public static readonly (string name, float weight, Func<Player, bool> when)[] Rules =
        {
            ("BananaClown", 0.03f, p => !Main.dayTime && !Main.hardMode && p.ZoneForest),
            ("Mosquito", 0.08f, p => !Main.hardMode && p.ZoneForest),
            ("DeathSlime", 0.05f, p => p.ZoneDungeon && DownedBossSystem.downedPolterghast),
            ("CuboidCurse", 0.06f, Eclipse), ("DepressedCephalopod", 0.06f, Eclipse), ("EvilAnimatronic", 0.06f, Eclipse),
            ("RodentTmod", 0.06f, Eclipse), ("Glitch", 0.03f, Eclipse), ("TallMan", 0.01f, Eclipse),
            ("CrimsonKaiju", 0.01f, Eclipse), ("BlueDemon", 0.004f, Eclipse),
            ("GreenDemon", 0.004f, p => Main.eclipse && p.ZoneOverworldHeight && DownedBossSystem.downedLeviathan),
        };

        private static readonly HashSet<string> Alone = new() { "TallMan", "CrimsonKaiju", "BlueDemon", "GreenDemon" };

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            // An emptied pool belongs to a dimension or an event
            if (spawnInfo.PlayerSafe || spawnInfo.Invasion || pool.Count == 0 || SubworldLibrary.SubworldSystem.AnyActive())
                return;
            foreach (var (name, weight, when) in Rules)
            {
                int type = ModContent.Find<ModNPC>("CalamityFandom/" + name).Type;
                if (when(spawnInfo.Player) && !(Alone.Contains(name) && NPC.AnyNPCs(type)))
                    pool[type] = weight;
            }
        }
    }

    /// <summary>Projectile of the generated enemies: ai[0] = its look and behavior, ai[1] = depends on the look.</summary>
    public class EnemyShot : ModProjectile
    {
        public enum Look
        {
            Sulphur, Brimstone, Phantom, Aspid, Fireball, Phantasmal, Halberd, Stratus, Spear, Wind, Icicle, Thorn, Meteor, Chunk, Glacier,
            Banana, Bullet, Pizza, Gore,
        }

        private record struct Style(int Texture, Color Color, int Dust, float Gravity = 0f, int Bounces = 0, bool Ghost = false, float Accel = 1f, float Scale = 1f, int Time = 240, bool Spin = false);

        private static readonly Style[] Styles =
        {
            new(ProjectileID.PoisonDart, Color.YellowGreen, DustID.GreenTorch),
            new(ProjectileID.PoisonDart, Color.OrangeRed, DustID.Torch),
            new(ProjectileID.PoisonDart, Color.LightBlue, DustID.BlueTorch),
            new(ProjectileID.GoldenShowerHostile, Color.Orange, DustID.Torch),
            new(ProjectileID.Fireball, Color.White, DustID.Torch, 0.2f, 4),
            new(ProjectileID.PhantasmalBolt, Color.White, DustID.Vortex),
            new(ProjectileID.FrostWave, Color.White, DustID.IceTorch, Ghost: true, Accel: 1.035f, Time: 200),
            new(ProjectileID.PhantasmalBolt, Color.CornflowerBlue, DustID.BlueTorch, Scale: 1.4f),
            new(ProjectileID.JavelinHostile, Color.White, DustID.GoldFlame, Ghost: true),
            new(ProjectileID.HarpyFeather, new Color(200, 240, 255, 60), DustID.Cloud, Ghost: true, Scale: 1.4f, Time: 130),
            new(ProjectileID.FrostShard, Color.White, DustID.IceTorch),
            new(ProjectileID.SeedPlantera, Color.White, DustID.JungleGrass, 0.25f, Ghost: true, Scale: 1.4f, Time: 110),
            new(ProjectileID.GreekFire1, Color.White, DustID.Torch, 0.05f, Scale: 2f),
            new(ProjectileID.GreekFire2, Color.White, DustID.Torch, 0.25f, 1),
            new(ProjectileID.FrostShard, Color.White, DustID.IceTorch, Scale: 1f, Time: 300, Ghost: true),
            new(ProjectileID.PoisonDart, Color.Yellow, DustID.YellowTorch, 0.25f, 2, Time: 150, Spin: true),
            new(ProjectileID.BulletDeadeye, Color.White, DustID.Smoke),
            new(ProjectileID.PoisonDart, Color.White, DustID.Torch, Ghost: true, Time: 120, Spin: true),
            new(ProjectileID.BloodShot, Color.White, DustID.Blood, 0.25f, 3, Time: 200),
        };

        private Look Kind => (Look)(int)Projectile.ai[0];

        private Style S => Styles[Math.Clamp((int)Projectile.ai[0], 0, Styles.Length - 1)];

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Style s = S;
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.timeLeft = s.Time;
                Projectile.tileCollide = !s.Ghost;
                Projectile.localAI[1] = Projectile.velocity.Length();
                if (Kind == Look.Glacier)
                    Projectile.Resize(56, 72);
            }
            Projectile.velocity.Y += s.Gravity;
            Projectile.velocity *= s.Accel;
            Projectile.rotation = s.Spin ? Projectile.rotation + 0.3f : Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Kind == Look.Pizza) // thrown like a boomerang: ai[1] = the thrower
            {
                NPC thrower = Main.npc[(int)Projectile.ai[1]];
                if (!thrower.active)
                    Projectile.Kill();
                else if (Projectile.timeLeft < 85)
                {
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(thrower.Center) * 15f, 0.12f);
                    if (Projectile.Distance(thrower.Center) < 24f)
                        Projectile.Kill();
                }
            }
            if (Kind == Look.Spear && Projectile.timeLeft > 150) // the spears chase the player for a while
            {
                Player player = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards((player.Center - Projectile.Center).ToRotation(), 0.035f).ToRotationVector2() * Projectile.localAI[1];
            }
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, s.Dust, 0f, 0f, 0, default, 1.1f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Kind == Look.Glacier && Main.rand.NextBool(4))
                target.AddBuff(BuffID.Frozen, 600); // the page: 25%, 10 seconds
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.localAI[2]++ >= S.Bounces)
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.8f;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.8f;
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
                Dust.NewDustPerfect(Projectile.Center, S.Dust, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.3f).noGravity = true;
            if (Projectile.owner != Main.myPlayer)
                return;
            if (Kind == Look.Meteor)
                for (int i = 0; i < 3; i++)
                    Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center - Vector2.UnitY * 8f, new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-7f, -3f)),
                        Type, Projectile.damage, 0f, Projectile.owner, (int)Look.Chunk);
            if (Kind == Look.Banana) // "banana bombs that destroy tiles"
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                Point at = Projectile.Center.ToTileCoordinates();
                Projectile.Resize(96, 96);
                Projectile.Damage();
                Projectile.ExplodeTiles(Projectile.Center, 3, Math.Max(at.X - 3, 1), Math.Min(at.X + 3, Main.maxTilesX - 1),
                    Math.Max(at.Y - 3, 1), Math.Min(at.Y + 3, Main.maxTilesY - 1), false);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Style s = S;
            Vector2 at = Projectile.Center - Main.screenPosition;
            int item = Kind switch { Look.Banana => ItemID.Banana, Look.Pizza => ItemID.Pizza, Look.Glacier => ItemID.IceBlock, _ => 0 };
            if (item > 0)
            {
                Main.instance.LoadItem(item);
                Texture2D icon = TextureAssets.Item[item].Value;
                Rectangle one = Main.itemAnimations[item]?.GetFrame(icon) ?? icon.Frame(1, item == ItemID.Pizza || item == ItemID.Banana ? 3 : 1);
                if (Kind == Look.Glacier) // a pile of ice, narrower at the top
                    for (int row = 0; row < 5; row++)
                        for (int i = 0; i < 4 - row * 3 / 4; i++)
                            Main.EntitySpriteDraw(icon, at + new Vector2((i - (3 - row * 3 / 4) / 2f) * 15f, 28f - row * 15f), one, Color.White * 0.9f, 0f, one.Size() / 2f, 1f, SpriteEffects.None);
                else
                    Main.EntitySpriteDraw(icon, at, one, Color.White, Projectile.rotation, one.Size() / 2f, 1f, SpriteEffects.None);
                return false;
            }
            Main.instance.LoadProjectile(s.Texture);
            Texture2D tex = TextureAssets.Projectile[s.Texture].Value;
            int frames = Math.Max(1, Main.projFrames[s.Texture]);
            Rectangle frame = tex.Frame(1, frames, 0, Projectile.timeLeft / 5 % frames);
            Main.EntitySpriteDraw(tex, at, frame, s.Color, Projectile.rotation, frame.Size() / 2f, s.Scale, SpriteEffects.None);
            return false;
        }
    }
}
