using System;
using System.IO;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.AstrageldonSlime
{
    /// <summary>
    /// Wiki: Astrageldon Slime.txt — Hardmode boss of the Astral Infection, summoned with the Astral Chunk by day (see
    /// <see cref="AstrageldonSummon"/>). 105,000 / 156,000 / 200,000 HP, 40 defense, contact {{dv|10-200|16-216||24-324}}
    /// (246 at most in Revengeance, 275 in Death), Astral Infection 4 s, fireballs {{dv|90|140||210}}, 1 platinum.
    /// Its damage, speed and rate of fire grow as its life drops. Jumps toward the player, teleports near them when they are
    /// too far. Phase 1: star of 8 fireballs, aimed fireballs, crush from the air (shockwaves; rocks below 40% / 50% / 75%
    /// life), Nova Slime rain (1 more per wave in Death) followed in Revengeance by 3 jumps with a floral pattern of stars, Asteroid
    /// Belt, 10 / 12 laser spokes, 5 / 6 Nebula Residue Mines, Astral Slimes as it takes damage.
    /// Phase 2 (336,000 HP in Revengeance, damage reduction against bursts): arena bordered by Interstellar Corruption, dashes
    /// across the border, grid of mines, 9 / 10 pairs of Nova Slimers. Once phase 1 has been beaten, the Astral
    /// Chunk calls phase 2 directly, and phase 1 with its right click.
    /// [choix] Phase 2 HP out of Revengeance (same ratio), order and pace of the attacks, arena radius, other damage numbers,
    /// looks of phase 2 (sprite of 1.1.7.905), music (Otherworldly Boss 1, then the Moon Lord's as the page says).
    /// After the Moon Lord ("major stat boost", Superbosses page): Full Fandom: fireballs at 10,500 in Death (infobox);
    /// Calamity++: HP x2.5 and damage x1.75.
    /// Taming [choix, to be validated] (missing from the Taming page): it "consumed many universes", feed it 30 Fallen Stars.
    /// </summary>
    [AutoloadBossHead]
    public class AstrageldonSlime : ModNPC
    {
        public const string TamingKey = "Astrageldon Slime";
        public const float ArenaRadius = 1150f;

        public enum State { Hop, Nova, Crush, SlimeRain, Floral, Belt, Lasers, Mines, Transform, Dash, Grid, Slimers }

        private static readonly State[] Phase1Order = { State.Hop, State.Nova, State.Crush, State.SlimeRain, State.Floral, State.Belt, State.Hop, State.Lasers, State.Mines };
        private static readonly State[] Phase2Order = { State.Dash, State.Lasers, State.Grid, State.Nova, State.Slimers, State.Mines, State.Belt };

        public State state;
        public int timer, orderIndex, step, fightTime, slimesSpawned, goneTimer;
        public bool phase2;
        public Vector2 arena, aim;

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        private Player Target => Main.player[NPC.target];
        private float LifeRatio => NPC.life / (float)NPC.lifeMax;
        /// <summary>1 at full life, 1.7 when nearly dead.</summary>
        private float Fury => MathHelper.Lerp(1.7f, 1f, LifeRatio);
        private static bool Rev => CalamityWorld.revenge || CalamityWorld.death;
        /// <summary>Stronger after the Moon Lord (Calamity++).</summary>
        public static float Boost => NPC.downedMoonlord && !FandomMode.IsFull ? 1.75f : 1f;
        public static int FireDamage => FandomMode.IsFull && NPC.downedMoonlord && CalamityWorld.death ? Dv.ProjDamage(10500, 10500, 10500, 10500)
            : (int)(Dv.ProjDamage(90, 140, 140, 210) * Boost);
        public static int HeavyDamage => (int)(Dv.ProjDamage(120, 180, 200, 240) * Boost);
        public static int Phase1Life => (int)(Dv.Dv(105000, 156000, 200000, 200000) * (Boost > 1f ? 2.5f : 1f));
        public static int Phase2Life => (int)(Dv.Dv(176000, 262000, 336000, 336000) * (Boost > 1f ? 2.5f : 1f));

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<AstralInfectionDebuff>()] = true;
            NPCID.Sets.TrailCacheLength[Type] = 6;
            NPCID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 150;
            NPC.height = 96;
            NPC.lifeMax = 105000;
            NPC.damage = 10;
            NPC.defense = 40;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Item.buyPrice(platinum: 1);
            NPC.npcSlots = 15f;
            NPC.netAlways = true;
            if (!Main.dedServ)
                Music = MusicID.OtherworldlyBoss1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Phase1Life * balance);
            NPC.damage = 10;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Meteor,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.AstrageldonSlime.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write(timer);
            writer.Write((byte)orderIndex);
            writer.Write((byte)step);
            writer.Write(fightTime);
            writer.Write(NPC.lifeMax);
            writer.Write(phase2);
            writer.Write(NPC.noGravity);
            writer.Write(NPC.noTileCollide);
            writer.WriteVector2(arena);
            writer.WriteVector2(aim);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            orderIndex = reader.ReadByte();
            step = reader.ReadByte();
            fightTime = reader.ReadInt32();
            NPC.lifeMax = reader.ReadInt32();
            phase2 = reader.ReadBoolean();
            NPC.noGravity = reader.ReadBoolean();
            NPC.noTileCollide = reader.ReadBoolean();
            arena = reader.ReadVector2();
            aim = reader.ReadVector2();
        }

        // ---------- main loop ----------

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player p = Target;
            if (!p.active || p.dead || NPC.Distance(p.Center) > 9000f)
            {
                Leave();
                return;
            }
            goneTimer = 0;
            fightTime++;
            if (Server)
            {
                StopEvents();
                AbsorbStars();
            }
            // ai[0] = 1: summoned directly in its second phase
            if (NPC.ai[0] == 1f && state != State.Transform && !phase2)
                StartTransform();

            NPC.damage = ContactDamage();
            if (phase2)
                Border();
            else if (state != State.Transform)
                SpawnSlimes(p);

            timer++;
            switch (state)
            {
                case State.Hop: Hop(p); break;
                case State.Nova: Nova(p); break;
                case State.Crush: Crush(p); break;
                case State.SlimeRain: SlimeRain(p); break;
                case State.Floral: Floral(p); break;
                case State.Belt: Belt(p); break;
                case State.Lasers: Lasers(p); break;
                case State.Mines: Mines(p); break;
                case State.Transform: Transform(p); break;
                case State.Dash: Dash(p); break;
                case State.Grid: Grid(p); break;
                case State.Slimers: Slimers(p); break;
            }
            if (!Main.dedServ && phase2)
                Music = MusicID.LunarBoss;
            NPC.rotation = NPC.noGravity ? MathHelper.Clamp(NPC.velocity.X * 0.015f, -0.35f, 0.35f) : 0f;
            Lighting.AddLight(NPC.Center, phase2 ? new Vector3(1f, 0.6f, 0.2f) : new Vector3(0.7f, 0.3f, 1f));
        }

        /// <summary>The infobox range: the first value at full life, the second one when nearly dead.</summary>
        private int ContactDamage()
        {
            if (state == State.Transform)
                return 0;
            int low = Dv.Dv(10, 16, 24, 24), high = Dv.Dv(200, 216, 246, phase2 ? 324 : 275);
            return (int)(MathHelper.Lerp(high, low, LifeRatio) * Boost);
        }

        private void Leave()
        {
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.damage = 0;
            NPC.velocity = new Vector2(NPC.velocity.X * 0.95f, NPC.velocity.Y - 0.4f);
            if (++goneTimer < 150)
                return;
            Say("Despawn");
            NPC.active = false;
            NPC.netUpdate = true;
        }

        private void Next()
        {
            State[] order = phase2 ? Phase2Order : Phase1Order;
            orderIndex = (orderIndex + 1) % order.Length;
            // The floral jumps only exist in Revengeance
            if (order[orderIndex] == State.Floral && !Rev)
                orderIndex = (orderIndex + 1) % order.Length;
            state = order[orderIndex];
            timer = step = 0;
            Settle();
            NPC.netUpdate = true;
        }

        /// <summary>Back to its usual movement: a slime in phase 1, floating in phase 2.</summary>
        private void Settle()
        {
            NPC.noGravity = phase2;
            NPC.noTileCollide = phase2;
        }

        private static void StopEvents()
        {
            if (Main.raining)
                Main.StopRain();
            if (Main.slimeRain)
                Main.StopSlimeRain();
            if (Sandstorm.Happening)
                Sandstorm.StopSandstorm();
            if (BirthdayParty.PartyIsUp)
                BirthdayParty.GenuineParty = BirthdayParty.ManualParty = false;
        }

        /// <summary>Taming: Fallen Stars on the ground near it.</summary>
        private void AbsorbStars()
        {
            if (Main.GameUpdateCount % 10 != 0)
                return;
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item item = Main.item[i];
                if (!item.active || item.type != ItemID.FallenStar || item.Distance(NPC.Center) > 14 * 16f)
                    continue;
                TamingSystem.AddProgress(TamingKey, item.stack);
                for (int d = 0; d < 8; d++)
                    Dust.NewDust(item.position, item.width, item.height, DustID.YellowStarDust);
                item.TurnToAir();
                item.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncItem, number: i);
            }
        }

        /// <summary>"Spawns Astral Slimes as it took damage": one every 10% of life lost, 4 at once at most.</summary>
        private void SpawnSlimes(Player p)
        {
            if (!Server || slimesSpawned >= (int)((1f - LifeRatio) * 10f))
                return;
            slimesSpawned++;
            int type = ModContent.NPCType<CalamityMod.NPCs.Astral.AstralSlime>();
            if (NPC.CountNPCS(type) < 4)
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, type, Target: p.whoAmI);
        }

        // ---------- movement ----------

        private bool Grounded => NPC.velocity.Y == 0f && !NPC.noGravity;

        /// <summary>Slime jumps, higher when the player is above; in phase 2, floats above the player.</summary>
        private void Move(Player p, float strength = 1f)
        {
            if (phase2)
            {
                Vector2 goal = p.Center + new Vector2(0f, -330f) - NPC.Center;
                NPC.velocity = Vector2.Lerp(NPC.velocity, goal.SafeNormalize(Vector2.Zero) * Math.Min(goal.Length() * 0.05f, 13f * strength), 0.06f);
                return;
            }
            TooFar(p);
            if (!Grounded)
                return;
            NPC.velocity.X *= 0.8f;
            if (timer % Math.Max(18, (int)(40 / Fury)) != 0)
                return;
            float up = MathHelper.Clamp((NPC.Center.Y - p.Center.Y) / 30f, 0f, 9f);
            NPC.velocity = new Vector2(Math.Sign(p.Center.X - NPC.Center.X) * 8f * Fury * strength, -10f - up);
            NPC.netUpdate = true;
        }

        private void TooFar(Player p)
        {
            if (!Server || NPC.Distance(p.Center) < 1500f)
                return;
            Teleport(p.Center + new Vector2(Main.rand.NextBool() ? 420f : -420f, -300f));
        }

        private void Teleport(Vector2 to)
        {
            Burst(30);
            NPC.Center = to;
            NPC.velocity = Vector2.Zero;
            NPC.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item109, NPC.Center);
            Burst(30);
        }

        private void Burst(int count)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < count; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, phase2 ? DustID.YellowStarDust : DustID.PurpleTorch, 0f, -1f, 0, default, 1.8f);
        }

        // ---------- attacks ----------

        private void Shoot(Vector2 at, Vector2 velocity, int type, int damage, float ai0 = 0f, float ai1 = 0f)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity, type, damage, 0f, Main.myPlayer, ai0, ai1);
        }

        /// <summary>Jumps and aimed fireballs, faster as its life drops.</summary>
        private void Hop(Player p)
        {
            Move(p);
            if (timer % Math.Max(14, (int)(48 / Fury)) == 0)
            {
                SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
                Shoot(NPC.Center, NPC.SafeDirectionTo(p.Center) * 11f * Fury, ModContent.ProjectileType<AstrageldonFireball>(), FireDamage);
            }
            if (timer >= 300)
                Next();
        }

        /// <summary>"Eight fireballs of varying speeds in a symmetrical, star-like shape", 4 times.</summary>
        private void Nova(Player p)
        {
            Move(p, 0.6f);
            int rate = Math.Max(30, (int)(60 / Fury));
            if (timer % rate == 0)
            {
                SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
                float turn = step * MathHelper.PiOver4 / 2f;
                for (int i = 0; i < 8; i++)
                    Shoot(NPC.Center, (turn + MathHelper.PiOver4 * i).ToRotationVector2() * (i % 2 == 0 ? 13f : 8f), ModContent.ProjectileType<AstrageldonFireball>(), FireDamage);
                step++;
            }
            if (step >= 4 && timer % rate == rate - 1)
                Next();
        }

        /// <summary>Teleports above the player, waits a moment, then falls: shockwaves, and rocks when its life is low.</summary>
        private void Crush(Player p)
        {
            if (Slam(p, 40) && ++step >= 3)
                Next();
        }

        /// <summary>One crush of the current attack; true on the frame it lands.</summary>
        private bool Slam(Player p, int wait)
        {
            if (timer == 1)
            {
                NPC.noGravity = NPC.noTileCollide = true;
                if (Server)
                    Teleport(p.Center + new Vector2(p.velocity.X * 12f, -460f));
            }
            if (timer < wait)
            {
                // Follows the player, a little, before the fall
                NPC.velocity = new Vector2(MathHelper.Clamp((p.Center.X - NPC.Center.X) * 0.08f, -10f, 10f), 0f);
                return false;
            }
            NPC.velocity.X *= 0.9f;
            NPC.velocity.Y = Math.Min(NPC.velocity.Y + 1.4f, 26f);
            NPC.noGravity = true;
            NPC.noTileCollide = NPC.Bottom.Y < p.Top.Y;
            bool landed = !NPC.noTileCollide && Collision.SolidCollision(NPC.BottomLeft, NPC.width, 18, true);
            if (!landed && timer < wait + 90)
                return false;
            Land();
            timer = 0;
            return true;
        }

        private void Land()
        {
            NPC.velocity = Vector2.Zero;
            SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            Burst(40);
            // Shockwaves 10% longer in Revengeance, and again in Death
            float reach = CalamityWorld.death ? 1.2f : Rev ? 1.1f : 1f;
            foreach (int side in new[] { -1, 1 })
                Shoot(NPC.Bottom + new Vector2(side * NPC.width * 0.4f, -24f), new Vector2(side * 9f, 0f), ModContent.ProjectileType<AstrageldonShockwave>(), FireDamage, reach);
            if (LifeRatio <= (CalamityWorld.death ? 0.75f : Rev ? 0.5f : 0.4f))
                for (int i = 0; i < 6; i++)
                    Shoot(NPC.Bottom + new Vector2((i - 2.5f) * 30f, -30f), new Vector2((i - 2.5f) * 2.4f, -11f - Main.rand.NextFloat(3f)),
                        ModContent.ProjectileType<AstrageldonRock>(), FireDamage);
        }

        /// <summary>3 waves of Nova Slimes that fall around the player.</summary>
        private void SlimeRain(Player p)
        {
            Move(p, 0.5f);
            if (timer % 90 == 30 && step < 3)
            {
                step++;
                SoundEngine.PlaySound(SoundID.Item8, p.Center);
                if (Server)
                    for (int i = 0, n = CalamityWorld.death ? 5 : 4; i < n; i++)
                    {
                        var at = p.Center + new Vector2((i - (n - 1) / 2f) * 190f + Main.rand.NextFloat(-40f, 40f), -620f - Main.rand.NextFloat(80f));
                        int slime = NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, ModContent.NPCType<NovaSlime>(), ai3: 1f, Target: p.whoAmI);
                        if (slime < Main.maxNPCs)
                            Main.npc[slime].velocity.Y = 9f;
                    }
            }
            if (timer >= 330)
                Next();
        }

        /// <summary>Revengeance: jump, floral pattern of stars, then crush while chasing the player; 3 times.</summary>
        private void Floral(Player p)
        {
            if (timer == 20)
            {
                SoundEngine.PlaySound(SoundID.Item9, NPC.Center);
                for (int i = 0; i < 20; i++)
                {
                    float angle = MathHelper.TwoPi * i / 20f;
                    // 5 petals
                    Shoot(NPC.Center, angle.ToRotationVector2() * (6f + 3.5f * MathF.Abs(MathF.Cos(angle * 2.5f))), ModContent.ProjectileType<AstrageldonStar>(), FireDamage);
                }
            }
            if (Slam(p, 50) && ++step >= 3)
                Next();
        }

        /// <summary>Asteroid Belt: rocks that turn around it, the circle opens then closes.</summary>
        private void Belt(Player p)
        {
            Move(p, 0.7f);
            if (timer == 1)
            {
                SoundEngine.PlaySound(SoundID.Item69, NPC.Center);
                for (int i = 0; i < 12; i++)
                    Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<AstrageldonAsteroid>(), HeavyDamage, NPC.whoAmI, MathHelper.TwoPi * i / 12f);
            }
            if (timer % 60 == 0)
                Shoot(NPC.Center, NPC.SafeDirectionTo(p.Center) * 12f, ModContent.ProjectileType<AstrageldonFireball>(), FireDamage);
            if (timer >= AstrageldonAsteroid.Life)
                Next();
        }

        /// <summary>10 spokes of lasers (12 in Death), announced by a thin line, that turn slowly.</summary>
        private void Lasers(Player p)
        {
            NPC.velocity *= 0.9f;
            if (timer % 130 == 20 && step < 2)
            {
                int spokes = CalamityWorld.death ? 12 : 10;
                float first = Main.rand.NextFloat(MathHelper.TwoPi);
                for (int i = 0; i < spokes; i++)
                    Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<AstrageldonSpoke>(), HeavyDamage, NPC.whoAmI, (first + MathHelper.TwoPi * i / spokes) * (step == 0 ? 1f : -1f));
                step++;
            }
            if (timer >= 290)
                Next();
        }

        /// <summary>Nebula Residue Mines: 5 per volley, 6 in Revengeance.</summary>
        private void Mines(Player p)
        {
            Move(p, 0.6f);
            if (timer % 70 == 20)
            {
                SoundEngine.PlaySound(SoundID.Item61, NPC.Center);
                int n = Rev ? 6 : 5;
                for (int i = 0; i < n; i++)
                    Shoot(NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedBy((i - (n - 1) / 2f) * 0.32f) * 14f, ModContent.ProjectileType<NebulaResidueMine>(), FireDamage);
            }
            if (timer >= 240)
                Next();
        }

        // ---------- phase 2 ----------

        private void StartTransform()
        {
            state = State.Transform;
            timer = step = 0;
            NPC.dontTakeDamage = true;
            NPC.life = Math.Max(NPC.life, 1);
            NPC.noGravity = NPC.noTileCollide = true;
            NPC.netUpdate = true;
            Say("Phase2");
            if (Server)
                foreach (Projectile projectile in Main.ActiveProjectiles)
                    if (projectile.hostile && projectile.ModProjectile is AstrageldonProjectile)
                        projectile.Kill();
        }

        private void Transform(Player p)
        {
            NPC.velocity = Vector2.Lerp(NPC.velocity, (p.Center + new Vector2(0f, -300f) - NPC.Center) * 0.03f, 0.1f);
            Burst(3);
            if (timer == 1)
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            int full = (int)(Phase2Life * (NPC.lifeMax / (float)Math.Max(1, Phase1Life)));
            if (timer < 120)
            {
                NPC.life = Math.Max(1, (int)(NPC.lifeMax * (timer / 120f)));
                return;
            }
            NPC.lifeMax = full;
            NPC.life = full;
            NPC.dontTakeDamage = false;
            phase2 = true;
            fightTime = 0;
            arena = p.Center;
            orderIndex = Phase2Order.Length - 1;
            SoundEngine.PlaySound(SoundID.Item62, NPC.Center);
            Burst(80);
            Next();
        }

        /// <summary>The border of the arena: outside of it, Interstellar Corruption.</summary>
        private void Border()
        {
            Player me = Main.LocalPlayer;
            if (!Main.dedServ && me.active && !me.dead && me.Distance(arena) > ArenaRadius && me.Distance(arena) < ArenaRadius + 3000f)
                me.AddBuff(ModContent.BuffType<InterstellarCorruption>(), 60);
            if (Main.dedServ)
                return;
            for (int i = 0; i < 10; i++)
            {
                Vector2 at = arena + Main.rand.NextVector2CircularEdge(ArenaRadius, ArenaRadius);
                if (Main.LocalPlayer.Distance(at) < 1400f)
                    Dust.NewDustPerfect(at, DustID.PurpleTorch, Main.rand.NextVector2Circular(1f, 1f), 0, default, 2.4f).noGravity = true;
            }
        }

        /// <summary>Dashes from one side of the arena to the other, through the player.</summary>
        private void Dash(Player p)
        {
            Charge(p, 4);
        }

        /// <summary>Goes to the border, waits, crosses the arena; true when the given number of dashes is done (and moves on).</summary>
        private bool Charge(Player p, int dashes)
        {
            const int prepare = 45, dash = 50;
            if (timer == 1)
            {
                Vector2 away = (NPC.Center - p.Center).SafeNormalize(-Vector2.UnitY);
                aim = arena + away.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f)) * (ArenaRadius + 60f);
                NPC.netUpdate = Server;
            }
            if (timer < prepare)
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, (aim - NPC.Center) * 0.09f, 0.25f);
                return false;
            }
            if (timer == prepare)
            {
                SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                NPC.velocity = NPC.SafeDirectionTo(p.Center) * 34f * MathHelper.Lerp(1.15f, 1f, LifeRatio);
                NPC.netUpdate = true;
            }
            if (timer < prepare + dash)
                return false;
            NPC.velocity *= 0.85f;
            if (timer < prepare + dash + 12)
                return false;
            timer = 0;
            if (++step < dashes)
                return false;
            Next();
            return true;
        }

        /// <summary>Grid of mines over the whole arena, one step apart at each dash.</summary>
        private void Grid(Player p)
        {
            if (timer == 1 && Server)
            {
                const float gap = 230f;
                Vector2 shift = step % 2 == 0 ? Vector2.Zero : new Vector2(gap / 2f);
                for (float x = -ArenaRadius; x <= ArenaRadius; x += gap)
                    for (float y = -ArenaRadius; y <= ArenaRadius; y += gap)
                    {
                        Vector2 at = new Vector2(x, y) + shift;
                        if (at.Length() < ArenaRadius)
                            Shoot(arena + at, Vector2.Zero, ModContent.ProjectileType<AstrageldonGridMine>(), HeavyDamage);
                    }
            }
            Charge(p, 3);
        }

        /// <summary>Pairs of Nova Slimers that cross the arena from two opposite points of the border.</summary>
        private void Slimers(Player p)
        {
            Move(p, 0.7f);
            int pairs = CalamityWorld.death ? 10 : 9;
            if (timer % 32 == 0 && step < pairs)
            {
                Vector2 from = (step * 2.4f).ToRotationVector2() * ArenaRadius;
                SoundEngine.PlaySound(SoundID.Item24, p.Center);
                foreach (int side in new[] { -1, 1 })
                    Shoot(arena + from * side, (p.Center - arena - from * side).SafeNormalize(Vector2.UnitY) * 10f, ModContent.ProjectileType<NovaSlimer>(), HeavyDamage);
                step++;
            }
            if (timer >= pairs * 32 + 100)
                Next();
        }

        // ---------- damage taken, end ----------

        /// <summary>Revengeance: phase 2 resists what would end it in less than 70 s ("time-based reactive damage reduction").</summary>
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (!phase2 || !Rev || TamingSystem.TamingNow)
                return;
            float early = 1f - fightTime / (70f * 60f) - LifeRatio;
            if (early > 0f)
                modifiers.FinalDamage *= MathHelper.Lerp(1f, 0.35f, MathHelper.Clamp(early * 4f, 0f, 1f));
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 4 * 60);

        public override bool CheckDead()
        {
            if (phase2 || TamingSystem.TamingNow)
                return true;
            if (state != State.Transform)
            {
                AstrageldonSystem.Phase1Beaten = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
                StartTransform();
            }
            NPC.life = 1;
            return false;
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
            {
                if (!AstrageldonSystem.Downed)
                    Say("Aftermath");
                AstrageldonSystem.Phase1Beaten = AstrageldonSystem.Downed = true;
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // "In Revengeance Mode only, Godseeker Mode"; the fragments: Superbosses page
            npcLoot.Add(ItemDropRule.ByCondition(DropHelper.If(() => NPC.downedMoonlord && CalamityWorld.revenge, () => CalamityWorld.revenge,
                Language.GetTextValue("Mods.CalamityFandom.NPCs.AstrageldonSlime.JellyBeanDrop")), ModContent.ItemType<CalamityMod.Items.Mounts.SuspiciousLookingJellyBean>()));
            foreach (int fragment in new[] { ItemID.FragmentSolar, ItemID.FragmentVortex, ItemID.FragmentNebula, ItemID.FragmentStardust })
                npcLoot.Add(ItemDropRule.ByCondition(DropHelper.If(() => NPC.downedMoonlord, () => true,
                    Language.GetTextValue("Mods.CalamityFandom.NPCs.AstrageldonSlime.FragmentDrop")), fragment, 1, 10, 20));
        }

        public override void BossLoot(ref int potionType) => potionType = ItemID.None;

        public static void Say(string key)
        {
            var text = NetworkText.FromKey("Mods.CalamityFandom.NPCs.AstrageldonSlime." + key);
            var color = new Color(200, 120, 255);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(text.ToString(), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(text, color);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 80 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, phase2 ? DustID.YellowStarDust : DustID.PurpleTorch, hit.HitDirection * 2f, -2f, 0, default, 1.4f);
        }

        // ---------- drawing ----------

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D first = TextureAssets.Npc[Type].Value;
            Texture2D second = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/AstrageldonSlime/AstrageldonSlime_Phase2").Value;
            Texture2D tex = phase2 ? second : first;
            // Squashes on the ground, stretches in the air
            float stretch = MathHelper.Clamp(NPC.velocity.Y * 0.008f, -0.12f, 0.12f);
            var scale = new Vector2(1f - Math.Abs(stretch), 1f + Math.Abs(stretch)) * NPC.scale;
            Vector2 origin = new Vector2(tex.Width / 2f, tex.Height);
            Vector2 at = NPC.Bottom - screenPos + new Vector2(0f, 4f);
            if (phase2 || state == State.Crush || state == State.Floral)
                for (int i = NPC.oldPos.Length - 1; i > 0; i--)
                    if (NPC.oldPos[i] != Vector2.Zero)
                        spriteBatch.Draw(tex, NPC.oldPos[i] - NPC.position + at, null, (phase2 ? new Color(255, 150, 40, 0) : new Color(170, 70, 255, 0)) * (0.35f * (1f - i / (float)NPC.oldPos.Length)),
                            NPC.rotation, origin, scale, SpriteEffects.None, 0f);
            Color color = NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.5f));
            spriteBatch.Draw(tex, at, null, color, NPC.rotation, origin, scale, SpriteEffects.None, 0f);
            if (state == State.Transform)
                spriteBatch.Draw(second, at, null, color * (timer / 120f), NPC.rotation, new Vector2(second.Width / 2f, second.Height), scale, SpriteEffects.None, 0f);
            if (phase2)
                DrawBorder(spriteBatch, screenPos);
            return false;
        }

        private void DrawBorder(SpriteBatch spriteBatch, Vector2 screenPos)
        {
            const int parts = 180;
            float length = MathHelper.TwoPi * ArenaRadius / parts + 2f;
            for (int i = 0; i < parts; i++)
            {
                float angle = MathHelper.TwoPi * i / parts;
                Vector2 at = arena + angle.ToRotationVector2() * ArenaRadius - screenPos;
                if (at.X < -100f || at.Y < -100f || at.X > Main.screenWidth + 100f || at.Y > Main.screenHeight + 100f)
                    continue;
                float pulse = 0.6f + 0.4f * MathF.Sin(Main.GlobalTimeWrappedHourly * 4f + angle * 12f);
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, at, new Rectangle(0, 0, 1, 1), new Color(190, 80, 255, 0) * 0.35f, angle + MathHelper.PiOver2, new Vector2(0.5f), new Vector2(length, 26f), SpriteEffects.None, 0f);
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, at, new Rectangle(0, 0, 1, 1), new Color(255, 170, 90, 0) * pulse, angle + MathHelper.PiOver2, new Vector2(0.5f), new Vector2(length, 6f), SpriteEffects.None, 0f);
            }
        }
    }

    /// <summary>First phase beaten, boss beaten, and the message when the Moon Lord locks the fight.</summary>
    public class AstrageldonSystem : ModSystem
    {
        public static bool Phase1Beaten, Downed;
        private static bool moonLordWasAlive;

        /// <summary>"The lock on spawning Astrageldon": never beaten before the Moon Lord's defeat.</summary>
        public static bool Locked => NPC.downedMoonlord && !Downed;

        public override void ClearWorld()
        {
            Phase1Beaten = Downed = false;
            moonLordWasAlive = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Phase1Beaten)
                tag["astrageldonPhase1"] = true;
            if (Downed)
                tag["downedAstrageldon"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Phase1Beaten = tag.GetBool("astrageldonPhase1");
            Downed = tag.GetBool("downedAstrageldon");
        }

        public override void NetSend(BinaryWriter writer) => writer.WriteFlags(Phase1Beaten, Downed);
        public override void NetReceive(BinaryReader reader) => reader.ReadFlags(out Phase1Beaten, out Downed);

        public override void PostUpdateWorld()
        {
            if (moonLordWasAlive && Locked)
                AstrageldonSlime.Say("Locked");
            moonLordWasAlive = !NPC.downedMoonlord;
        }
    }
}
