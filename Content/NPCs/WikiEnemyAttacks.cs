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
            ["Everquartz"] = (s, n, p) => s.Everquartz(n, p),
            ["Glitch"] = (s, n, p) => s.Every(n, p, 150, 900f, () => Corrupt(n)),
            ["CuboidCurse"] = (s, n, p) => s.CuboidCurse(n, p),
            ["FrostImp"] = (s, n, p) => s.FrostImp(n, p),
            ["CharmGar"] = (s, n, p) => s.CharmGar(n, p),
            ["BlueDemon"] = (s, n, p) => s.BlueDemon(n, p),
            ["CrimsonKaiju"] = (s, n, p) => s.CrimsonKaiju(n, p),
            ["MysteriousManager"] = (s, n, p) => Manager(n),
            ["ROST"] = (s, n, p) => s.Rost(n, p),
        };

        private int timer, count, state;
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
            // Their whole behavior is below (the vanilla caster would throw the Dark Caster's water spheres)
            if (npc.ModNPC.Name is "CuboidCurse" or "FrostImp" or "CharmGar" or "MysteriousManager" or "ROST")
                npc.aiStyle = -1;
            // "Stats double depending on the progression": after The Devourer of Gods, then in the Epilogue
            if (npc.ModNPC.Name == "ROST")
            {
                npc.lifeMax *= RostTier;
                npc.damage *= RostTier;
            }
            if (npc.ModNPC.Name == "CharmGar")
                npc.noGravity = npc.noTileCollide = true;
        }

        public override void PostAI(NPC npc)
        {
            if (npc.aiStyle == -1)
                npc.TargetClosest();
            Player player = Main.player[npc.target is >= 0 and < Main.maxPlayers ? npc.target : 0];
            if (player.active && !player.dead)
                Attacks[npc.ModNPC.Name](this, npc, player);
        }

        private static Vector2 Aim(NPC npc, Player player, float speed) => npc.SafeDirectionTo(player.Center) * speed;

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
                    Shoot(npc, EnemyShot.Look.Halberd, at.SafeDirectionTo(player.Center) * (rage ? 2.5f : 1.5f), 200, 360, 0f, at);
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
                    Shoot(npc, EnemyShot.Look.Wind, at.SafeDirectionTo(player.Center) * 7f, 100, 200, 0f, at);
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

        /// <summary>"When charging towards the player, she will charge rainbow-like magic at the player."</summary>
        private void Everquartz(NPC npc, Player player)
        {
            if (Math.Abs(npc.velocity.X) > 4f && Math.Sign(npc.velocity.X) == Math.Sign(player.Center.X - npc.Center.X))
                Every(npc, player, 45, 800f, () => Shoot(npc, EnemyShot.Look.Rainbow, Aim(npc, player, 13f), 105, 210));
        }

        /// <summary>Corruptions that home in slowly, 7 at once, gone with the Glitch.</summary>
        private static void Corrupt(NPC npc)
        {
            int alive = 0;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.ModProjectile is EnemyShot && p.ai[0] == (int)EnemyShot.Look.Corruption && p.ai[1] == npc.whoAmI)
                    alive++;
            if (alive < 7)
                Shoot(npc, EnemyShot.Look.Corruption, Main.rand.NextVector2CircularEdge(3f, 3f), 50, 90, npc.whoAmI);
        }

        /// <summary>Stands still between two teleports; faster under half life, with four pillars of flame around it.</summary>
        private void CuboidCurse(NPC npc, Player player)
        {
            bool rage = npc.life < npc.lifeMax / 2;
            npc.velocity.X = 0f;
            int cycle = rage ? 90 : 170;
            timer++;
            if (timer == cycle / 3 || timer == cycle * 2 / 3)
            {
                SoundEngine.PlaySound(SoundID.Item20, npc.Center);
                Fan(npc, EnemyShot.Look.Redstone, Aim(npc, player, 10f), 3, 0.2f, 90, 140);
            }
            if (timer < cycle)
                return;
            timer = 0;
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.Distance(player.Center) > 1800f)
                return;
            TeleportNear(npc, player, Main.rand.NextFloat(220f, 420f) * (Main.rand.NextBool() ? 1f : -1f));
            if (rage)
                foreach (float x in new[] { -150f, -75f, 75f, 150f })
                    Shoot(npc, EnemyShot.Look.Pillar, Vector2.Zero, 90, 140, 0f, npc.Bottom + new Vector2(x, -64f));
        }

        private const int BlizzardTime = 1200;

        /// <summary>Three ice clusters after each teleport; every third one, a blizzard that must be stopped within 20 seconds.</summary>
        private void FrostImp(NPC npc, Player player)
        {
            npc.velocity.X = 0f;
            timer++;
            if (state == 1)
            {
                float charge = timer / (float)BlizzardTime;
                Player me = Main.LocalPlayer;
                if (!Main.dedServ && me.Distance(npc.Center) < 2000f)
                {
                    Dust.NewDustPerfect(npc.Top - Vector2.UnitY * 30f + Main.rand.NextVector2CircularEdge(1f, 1f) * (12f + 50f * charge), DustID.IceTorch, Vector2.Zero, 0, default, 2f).noGravity = true;
                    for (int i = 0; i < 1 + (int)(charge * 14f); i++)
                        Dust.NewDustPerfect(me.Center + new Vector2(Main.rand.NextFloat(-1000f, 1000f), Main.rand.NextFloat(-600f, 600f)), DustID.Snow, new Vector2(-14f, 5f), 60, default, 1.4f).noGravity = true;
                    if (timer > BlizzardTime - 20)
                        Terraria.GameContent.Events.MoonlordDeathDrama.RequestLight(1f, me.Center);
                }
                if (timer < BlizzardTime)
                    return;
                if (!Main.dedServ && !me.dead && me.Distance(npc.Center) < 2000f)
                {
                    me.Hurt(PlayerDeathReason.ByNPC(npc.whoAmI), me.statLifeMax2 / 2, 0, dodgeable: false, armorPenetration: 9999f);
                    me.AddBuff(BuffID.Frozen, 720);
                }
                timer = state = 0;
                return;
            }
            if (timer is 50 or 80 or 110)
                Shoot(npc, EnemyShot.Look.Cluster, Aim(npc, player, 3f).RotatedBy((timer - 80) / 30f * 0.7f), 100, 200);
            if (timer < 240)
                return;
            timer = 0;
            if (++count % 3 == 0)
            {
                state = 1;
                SoundEngine.PlaySound(SoundID.Item120, npc.Center);
            }
            if (Main.netMode != NetmodeID.MultiplayerClient && npc.Distance(player.Center) < 1800f)
                TeleportNear(npc, player, Main.rand.NextFloat(240f, 420f) * (Main.rand.NextBool() ? 1f : -1f));
        }

        /// <summary>Four dashes ahead of the player, then a Bloodflare Bomb.</summary>
        private void CharmGar(NPC npc, Player player)
        {
            timer++;
            if (count < 4)
            {
                if (timer == 1)
                {
                    npc.velocity = npc.SafeDirectionTo(player.Center + player.velocity * 22f) * 21f;
                    npc.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Item84, npc.Center);
                }
                npc.velocity *= timer > 32 ? 0.93f : 1f;
                if (timer >= 55)
                {
                    timer = 0;
                    count++;
                }
            }
            else
            {
                npc.velocity = Vector2.Lerp(npc.velocity, npc.Distance(player.Center) > 420f ? npc.SafeDirectionTo(player.Center) * 8f : Vector2.Zero, 0.06f);
                if (timer == 30)
                    Shoot(npc, EnemyShot.Look.BloodBomb, Aim(npc, player, 5f), 120, 150);
                if (timer >= 190)
                    timer = count = 0;
            }
            npc.direction = npc.spriteDirection = npc.velocity.X < 0f ? -1 : 1;
            npc.rotation = npc.velocity.X * 0.02f + npc.velocity.Y * 0.03f * npc.direction;
        }

        /// <summary>Faster as its health drops; slow and sturdy under 40%, with arms from the ground and rotten teeth.</summary>
        private void BlueDemon(NPC npc, Player player)
        {
            float life = npc.life / (float)npc.lifeMax;
            bool last = life < 0.4f;
            int way = Math.Sign(player.Center.X - npc.Center.X);
            float speed = last ? 1.8f : MathHelper.Lerp(8f, 2.5f, (life - 0.4f) / 0.6f);
            if (Math.Abs(player.Center.X - npc.Center.X) > 30f)
                npc.velocity.X = MathHelper.Lerp(npc.velocity.X, way * speed, 0.1f);
            if (!last || ++timer % 90 != 0 || npc.Distance(player.Center) > 1400f)
                return;
            if (timer % 180 == 0)
                Fan(npc, EnemyShot.Look.RottenTooth, Aim(npc, player, 11f), 3, 0.2f, 100, 175);
            else
                for (int i = -1; i <= 1; i++)
                    Shoot(npc, EnemyShot.Look.Arm, new Vector2(0f, -9f), 110, 220, 0f, player.Bottom + new Vector2(player.velocity.X * 20f + i * 90f, 260f));
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (npc.ModNPC.Name == "BlueDemon" && npc.life < npc.lifeMax * 0.4f)
                modifiers.FinalDamage *= 0.4f;
        }

        /// <summary>Runs after the player, flies if they are too high, and swallows those it catches.</summary>
        private void CrimsonKaiju(NPC npc, Player player)
        {
            float far = npc.Distance(player.Center);
            Player me = Main.LocalPlayer;
            if (count == 0)
            {
                count = 1;
                if (!Main.dedServ)
                    CombatText.NewText(new Rectangle((int)me.Center.X - 40, (int)me.Center.Y - 330, 80, 20), Color.Red, "Run", true);
            }
            timer++;
            switch (state)
            {
                case 0: // the chase
                    bool fly = player.Center.Y < npc.Center.Y - 260f || npc.noGravity && !Collision.SolidCollision(npc.position, npc.width, npc.height) && player.Center.Y < npc.Center.Y - 40f;
                    npc.noGravity = fly;
                    npc.noTileCollide = fly || Collision.SolidCollision(npc.position, npc.width, npc.height - 16);
                    int way = Math.Sign(player.Center.X - npc.Center.X);
                    npc.velocity.X = MathHelper.Lerp(npc.velocity.X, way * (far > 700f ? 10f : 4.5f), 0.08f);
                    if (fly)
                        npc.velocity.Y = MathHelper.Lerp(npc.velocity.Y, MathHelper.Clamp((player.Center.Y - npc.Center.Y) * 0.05f, -9f, 9f), 0.1f);
                    if (far < 110f)
                        (state, timer) = (1, 0);
                    else if (timer > 720 && !fly)
                    {
                        (state, timer) = (2, 0);
                        if (!Main.dedServ && me.Distance(npc.Center) < 2500f)
                            me.Calamity().GeneralScreenShakePower = 10f;
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            TeleportNear(npc, player, way * 330f);
                    }
                    break;
                case 1: // stands still, then grabs
                    npc.velocity *= 0.8f;
                    if (timer == 1)
                        SoundEngine.PlaySound(SoundID.NPCDeath10, npc.Center);
                    if (timer == 40 && !Main.dedServ && !me.dead && me.Distance(npc.Center) < 130f)
                        me.KillMe(PlayerDeathReason.ByNPC(npc.whoAmI), 9999.0, npc.direction);
                    if (timer > 100)
                        (state, timer) = (0, 0);
                    break;
                default: // waits on the other side, its jaw ready
                    npc.velocity.X = 0f;
                    if (timer > 40 && far < 260f)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath13, npc.Center);
                        Shoot(npc, EnemyShot.Look.Jaw, Aim(npc, player, 20f), 1000, 1000);
                        (state, timer) = (0, 0);
                    }
                    else if (timer > 220)
                        (state, timer) = (0, 0);
                    break;
            }
        }

        private static int RostTier => DownedBossSystem.downedCalamitas && DownedBossSystem.downedExoMechs ? 4 : DownedBossSystem.downedDoG ? 2 : 1;

        /// <summary>Mysterious Manager: motionless until touched, then vanishes and leaves blasters around the player.</summary>
        private static void Manager(NPC npc)
        {
            npc.velocity.X = 0f;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.dead || !player.Hitbox.Intersects(npc.Hitbox))
                    continue;
                // {{dv|2-3|3-4|4-5|5-6|6-7}}
                int blasters = Main.rand.Next(2, 4) + (CalamityMod.World.CalamityWorld.death ? 3 : CalamityMod.World.CalamityWorld.revenge ? 2 : Main.expertMode ? 1 : 0) + (Main.masterMode ? 1 : 0);
                float start = Main.rand.NextFloat(MathHelper.TwoPi);
                for (int i = 0; i < blasters; i++)
                {
                    Vector2 at = player.Center + (start + MathHelper.TwoPi * i / blasters).ToRotationVector2() * 300f;
                    Projectile.NewProjectile(npc.GetSource_FromAI(), at, at.SafeDirectionTo(player.Center), ModContent.ProjectileType<Common.NPCs.SansBlaster>(),
                        Dv.ProjDamage(25, 29, 33, 38), 0f, Main.myPlayer, 4f);
                }
                ServerSound.Play(SoundID.NPCDeath51, npc.Center);
                npc.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
                return;
            }
        }

        /// <summary>R.OST: runs at the player at a moderately fast speed; now and then, a charge through the blocks.</summary>
        private void Rost(NPC npc, Player player)
        {
            Vector2 to = player.Center - npc.Center;
            timer++;
            if (state == 0)
            {
                npc.noTileCollide = npc.noGravity = false;
                int way = Math.Sign(to.X);
                // Runs past the player before turning back
                if (Math.Abs(to.X) > 260f || count == 0)
                    count = way == 0 ? 1 : way;
                npc.velocity.X = MathHelper.Lerp(npc.velocity.X, count * 9f, 0.05f);
                if (npc.collideX && npc.velocity.Y == 0f)
                    npc.velocity.Y = -9f;
                Collision.StepUp(ref npc.position, ref npc.velocity, npc.width, npc.height, ref npc.stepSpeed, ref npc.gfxOffY);
                if (timer > 480 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    timer = 0;
                    if (Main.rand.NextBool(3) || !Sees(npc, player))
                    {
                        npc.velocity = npc.SafeDirectionTo(player.Center) * 13f;
                        npc.netUpdate = true;
                        state = 1;
                    }
                }
            }
            else
            {
                npc.noTileCollide = npc.noGravity = true;
                if (timer > 70 && !Collision.SolidCollision(npc.position, npc.width, npc.height) || timer > 200)
                {
                    (state, timer) = (0, 0);
                    npc.netUpdate = true;
                }
            }
            npc.direction = npc.velocity.X < 0f ? -1 : 1;
            npc.spriteDirection = -npc.direction; // its picture faces right
        }

        public override void SendExtraAI(NPC npc, Terraria.ModLoader.IO.BitWriter bits, System.IO.BinaryWriter writer) => bits.WriteBit(npc.ModNPC.Name == "ROST" && state == 1);

        public override void ReceiveExtraAI(NPC npc, Terraria.ModLoader.IO.BitReader bits, System.IO.BinaryReader reader)
        {
            bool charge = bits.ReadBit();
            if (npc.ModNPC.Name == "ROST" && charge != (state == 1))
                (state, timer) = (charge ? 1 : 0, 0);
        }

        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (npc.ModNPC.Name != "ROST")
                return;
            // "Each hit has a 10% chance to do a "Crit" which doubles its damage, along with high defense damage and Inflict the Dazed debuff"
            bool crit = Main.rand.NextBool(10);
            npc.Calamity().canBreakPlayerDefense = crit;
            if (!crit)
                return;
            modifiers.SourceDamage *= 2f;
            target.AddBuff(BuffID.Dazed, 60);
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
            ("MysteriousManager", 0.02f, p => p.ZoneUnderworldHeight && !p.Calamity().ZoneCalamity),
            // "Mostly spawns during Godseeker Mode at anytime on the Surface"; "very rare chance to spawn in Pre-Hardmode"
            ("ROST", 0.02f, p => p.ZoneOverworldHeight && NPC.downedMoonlord),
            ("ROST", 0.0005f, p => p.ZoneOverworldHeight && !Main.hardMode && !NPC.downedMoonlord),
        };

        private static readonly HashSet<string> Alone = new() { "TallMan", "CrimsonKaiju", "BlueDemon", "GreenDemon", "MysteriousManager", "ROST" };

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
            Banana, Bullet, Pizza, Gore, Rainbow, Corruption, Redstone, Pillar, Cluster, BloodBomb, BloodFire, Arm, RottenTooth, Jaw, Slash,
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
            new(ProjectileID.PhantasmalBolt, Color.White, DustID.RainbowMk2, Scale: 1.2f),
            new(0, Color.White, DustID.Shadowflame, Ghost: true, Time: 3600),
            new(ProjectileID.Fireball, Color.Red, DustID.RedTorch),
            new(0, Color.Red, DustID.RedTorch, Ghost: true, Time: 110),
            new(ProjectileID.FrostShard, Color.White, DustID.IceTorch, Ghost: true, Scale: 2f, Time: 130, Spin: true),
            new(ProjectileID.Fireball, Color.Crimson, DustID.Blood, Ghost: true, Scale: 2.6f, Time: 120, Spin: true),
            new(ProjectileID.Fireball, Color.Crimson, DustID.Blood, Ghost: true),
            new(ProjectileID.InsanityShadowHostile, Color.RoyalBlue, DustID.BlueTorch, Ghost: true, Scale: 1.3f, Time: 80),
            new(ProjectileID.SkeletonBone, Color.DarkKhaki, DustID.Poisoned, 0.08f, Spin: true),
            new(ProjectileID.BloodShot, Color.White, DustID.Blood, Ghost: true, Scale: 2.4f, Time: 24),
            new(ProjectileID.DD2SquireSonicBoom, Color.Red, DustID.RedTorch, Ghost: true, Time: 40),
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
                else if (Kind == Look.Pillar)
                    Projectile.Resize(26, 128);
                else if (Kind is Look.Cluster or Look.BloodBomb or Look.Corruption or Look.Arm or Look.Jaw or Look.Slash)
                    Projectile.Resize(30, 30);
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
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(thrower.Center) * 15f, 0.12f);
                    if (Projectile.Distance(thrower.Center) < 24f)
                        Projectile.Kill();
                }
            }
            if (Kind == Look.Spear && Projectile.timeLeft > 150) // the spears chase the player for a while
            {
                Player player = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                Projectile.velocity = Projectile.velocity.ToRotation().AngleTowards((player.Center - Projectile.Center).ToRotation(), 0.035f).ToRotationVector2() * Projectile.localAI[1];
            }
            Player near = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
            switch (Kind)
            {
                case Look.Corruption: // slowly homes in, disappears with its Glitch
                    if (!Main.npc[(int)Projectile.ai[1]].active)
                        Projectile.Kill();
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(near.Center) * 2.6f, 0.03f);
                    break;
                case Look.BloodBomb:
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(near.Center) * 7f, 0.05f);
                    break;
                case Look.Cluster when Projectile.timeLeft is 85 or 60 or 35 && Projectile.owner == Main.myPlayer:
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.SafeDirectionTo(near.Center) * 13f, Type, Projectile.damage, 0f, Projectile.owner, (int)Look.Icicle);
                    break;
            }
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, s.Dust, 0f, 0f, 0, default, 1.1f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Kind == Look.Glacier && Main.rand.NextBool(4))
                target.AddBuff(BuffID.Frozen, 600); // the page: 25%, 10 seconds
            if (Kind == Look.Arm)
                target.AddBuff(BuffID.Webbed, 60);
            if (Kind == Look.RottenTooth)
                target.AddBuff(BuffID.Slow, 180);
            if (Kind == Look.Jaw) // "swallowed by the miniboss, killing them instantly"
                target.KillMe(info.DamageSource, 9999.0, info.HitDirection);
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Kind == Look.Slash)
                CyberDraedon.Percent(target, ref modifiers, CalamityMod.World.CalamityWorld.revenge ? 0.1f : Main.expertMode ? 0.05f : 0.025f);
        }

        // The pillars of flame rise for half a second before they burn
        public override bool CanHitPlayer(Player target) => Kind != Look.Pillar || Projectile.timeLeft < 80;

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
            if (Kind == Look.BloodBomb)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                for (int i = 0; i < 8; i++)
                    Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 8f, Type,
                        Dv.ProjDamage(75, 120, 120, 120), 0f, Projectile.owner, (int)Look.BloodFire);
            }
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
            if (Kind == Look.Corruption) // "Corruptions appear to be made of Terraria spritesheets"
            {
                int sheet = Projectile.whoAmI % 5;
                Main.instance.LoadTiles(sheet);
                Texture2D tiles = TextureAssets.Tile[sheet].Value;
                for (int i = 0; i < 4; i++)
                    Main.EntitySpriteDraw(tiles, at + new Vector2(i % 2 * 18 - 9 + Main.rand.Next(-1, 2), i / 2 * 18 - 9), new Rectangle((Projectile.identity * 7 + i * 5) % 14 * 18, (Projectile.identity + i * 3) % 12 * 18, 18, 18),
                        Color.White, 0f, new Vector2(9f), 1f, SpriteEffects.None);
                return false;
            }
            if (Kind == Look.Pillar)
            {
                Main.instance.LoadProjectile(ProjectileID.Fireball);
                Texture2D fire = TextureAssets.Projectile[ProjectileID.Fireball].Value;
                float risen = MathHelper.Clamp((110 - Projectile.timeLeft) / 30f, 0f, 1f);
                for (float y = 0f; y < 128f * risen; y += 14f)
                    Main.EntitySpriteDraw(fire, Projectile.Bottom - Main.screenPosition - new Vector2((float)Math.Sin(y * 0.1f + Projectile.timeLeft * 0.3f) * 4f, y + 8f), null, new Color(255, 40, 30, 120),
                        Projectile.timeLeft * 0.2f + y, fire.Size() / 2f, 1.5f, SpriteEffects.None);
                return false;
            }
            if (Kind == Look.Rainbow)
                s.Color = Main.hslToRgb((Main.GlobalTimeWrappedHourly + Projectile.identity * 0.13f) % 1f, 1f, 0.7f);
            Main.instance.LoadProjectile(s.Texture);
            Texture2D tex = TextureAssets.Projectile[s.Texture].Value;
            int frames = Math.Max(1, Main.projFrames[s.Texture]);
            Rectangle frame = tex.Frame(1, frames, 0, Projectile.timeLeft / 5 % frames);
            Main.EntitySpriteDraw(tex, at, frame, s.Color, Projectile.rotation, frame.Size() / 2f, s.Scale, SpriteEffects.None);
            return false;
        }
    }
}
