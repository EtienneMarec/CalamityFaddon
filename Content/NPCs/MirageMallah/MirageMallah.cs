using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.MirageMallah
{
    /// <summary>
    /// Wiki: Mirage Mallah.txt — post-Golem boss, summoned in the desert (Canopic Jar, no page: Calamity++ only).
    /// 125,000 / 150,000 / 175,000 / 200,000 HP, 40 defense, 25% DR, fists {{dv|80|155|195|230}} + Holy Flames 2.5 / 4 s,
    /// immune to Confused, 60 gold. Two sand tornadoes bound the arena (damage over time inside; beyond them, the boss
    /// enrages, as outside the desert: speed and defense greatly increased).
    /// Phase 1: Greater Sandnado (2 tornadoes that shoot sandstone blocks and release Sand Sharks), Shadow Fists (the
    /// hands position themselves around the player's predicted position and strike 3 / 4 times, the last one faster and stuns
    /// 3 / 5 s), Mallah Shock (purple lightning toward the player's position), Sand Pillar (pillar that comes out under the player then
    /// tips toward them). Phase 2 (the mask flies off): Puppet Summon (2 Medjed on strings held by the hands,
    /// Holy Flames runes), Shadow Grab (2 / 3 lunges; grabbed: press the displayed directions, otherwise thrown into the
    /// tornado), Shadow Cloning (teleportation, clone that shoots lightning, longer and faster when it is low on
    /// HP). Phase 3: it bursts into shadow locusts; find and hit up close the red-eyed locust, 10 times, within
    /// 120 / 90 (Revengeance) / 60 (Death) s, otherwise the mask comes back and kills; the sandstorm fills the arena (leaving
    /// it: pushed back and Dazed) and carries debris (Sand Sharks, Great Sand Shark skeletons, palm trees, crates that
    /// explode into treasures, big sandstone, barrels of smoke bombs).
    /// [choix] Phase 2 at 2/3 HP, phase 3 at 1/3; arena 150 blocks wide centered on the player when summoned; pace,
    /// speeds, damage of the other attacks (constants); enraged: defense x3 and speed x1.6; stun = Stoned;
    /// "true form" under the mask: shadow face with red eyes (no image on the wiki); Medjed and locusts
    /// drawn for the mod (docs/SPRITES.md); music Otherworldly Boss 2.
    /// Taming [choix, to be validated] (missing from the Taming page): dodge the empowered strike that ends the Shadow Fists,
    /// 6 times (4 in Calamity++).
    /// </summary>
    [AutoloadBossHead]
    public class MirageMallah : ModNPC
    {
        public const string TamingKey = "Mirage Mallah";
        public const float ArenaHalf = 75 * 16f;
        public const float StormWidth = 96f;
        public const int Locusts = 10;

        public enum State { Sandnado, Fists, Shock, Pillar, Puppets, Grab, Clone, Swarm }

        private static readonly State[] Phase1Order = { State.Sandnado, State.Fists, State.Shock, State.Pillar };
        private static readonly State[] Phase2Order = { State.Fists, State.Puppets, State.Grab, State.Clone, State.Shock, State.Pillar };

        public State state;
        public int timer, step, orderIndex, phase = 1, kills, swarmTime;
        public Vector2 arena, aim;
        public bool enraged;
        /// <summary>Hands (0: left, 1: right): world position, computed the same way on every machine.</summary>
        public Vector2[] hands = new Vector2[2];
        public bool punching, empowered, grabbing;
        private bool dodgeHit;
        private int lifeAtPhase3;

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        public static int ShotDamage => Dv.ProjDamage(60, 110, 140, 165);
        public static int HeavyDamage => Dv.ProjDamage(90, 160, 200, 240);
        public static int FistDamage => Dv.Dv(80, 155, 195, 230);
        public static int HolyTime => Main.expertMode ? 240 : 150;
        public float Speed => enraged ? 1.6f : 1f;

        public static NPC Find()
        {
            int type = ModContent.NPCType<MirageMallah>();
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type)
                    return n;
            return null;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 2;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.TrailCacheLength[Type] = 6;
            NPCID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 220;
            NPC.height = 230;
            NPC.lifeMax = 125000;
            NPC.damage = 0;
            NPC.defense = 40;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath52;
            NPC.value = Item.buyPrice(gold: 60);
            NPC.npcSlots = 15f;
            NPC.Calamity().DR = 0.25f;
            if (!Main.dedServ)
                Music = MusicID.OtherworldlyBoss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(125000, 150000, 175000, 200000) * balance);
            NPC.damage = 0;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Desert,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.MirageMallah.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write(timer);
            writer.Write(step);
            writer.Write(orderIndex);
            writer.Write((byte)phase);
            writer.Write((byte)kills);
            writer.Write(swarmTime);
            writer.WriteVector2(arena);
            writer.WriteVector2(aim);
            writer.Write(lifeAtPhase3);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            step = reader.ReadInt32();
            orderIndex = reader.ReadInt32();
            phase = reader.ReadByte();
            kills = reader.ReadByte();
            swarmTime = reader.ReadInt32();
            arena = reader.ReadVector2();
            aim = reader.ReadVector2();
            lifeAtPhase3 = reader.ReadInt32();
        }

        public override void FindFrame(int frameHeight) => NPC.frame.Y = phase >= 2 ? frameHeight : 0;

        public override void AI()
        {
            if (arena == Vector2.Zero)
            {
                NPC.TargetClosest();
                arena = Target.Center;
                RestHands();
                if (Server)
                    for (int s = -1; s <= 1; s += 2)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(arena.X + s * ArenaHalf, arena.Y), Vector2.Zero,
                            ModContent.ProjectileType<MallahBorder>(), ShotDamage, 0f, Main.myPlayer, NPC.whoAmI, s);
                if (Main.netMode != NetmodeID.Server)
                    Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.MirageMallah.Spawn"), new Color(220, 180, 90));
            }
            if (NPC.target < 0 || NPC.target == 255 || Target.dead || !Target.active)
            {
                NPC.TargetClosest();
                if (Target.dead || !Target.active)
                {
                    NPC.velocity.Y -= 0.4f;
                    NPC.EncourageDespawn(10);
                    RestHands();
                    return;
                }
            }
            Player p = Target;
            Lighting.AddLight(NPC.Center, 0.6f, 0.45f, 0.2f);

            // Enraged outside the desert or beyond the tornadoes
            enraged = !(p.ZoneDesert || p.ZoneUndergroundDesert) || Math.Abs(p.Center.X - arena.X) > ArenaHalf;
            NPC.defense = enraged ? NPC.defDefense * 3 : NPC.defDefense;

            if (phase == 1 && NPC.life < NPC.lifeMax * 2 / 3)
                EnterPhase2(p);
            else if (phase == 2 && NPC.life < NPC.lifeMax / 3)
                EnterPhase3();

            punching = grabbing = false;
            timer++;
            switch (state)
            {
                case State.Sandnado: Sandnado(p); break;
                case State.Fists: Fists(p); break;
                case State.Shock: Shock(p); break;
                case State.Pillar: Pillar(p); break;
                case State.Puppets: Puppets(p); break;
                case State.Grab: Grab(p); break;
                case State.Clone: Clone(p); break;
                case State.Swarm: Swarm(p); break;
            }
            if (state != State.Swarm)
                HitWithHands();
        }

        // ---------- phases ----------

        private void EnterPhase2(Player p)
        {
            phase = 2;
            orderIndex = 0;
            Next(Phase2Order[0]);
            SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0f, -70f), new Vector2(Main.rand.NextFloat(-3f, 3f), -14f),
                    ModContent.ProjectileType<MallahMask>(), 0, 0f, Main.myPlayer);
            Say("Phase2");
        }

        private void EnterPhase3()
        {
            phase = 3;
            lifeAtPhase3 = NPC.life;
            kills = 0;
            swarmTime = 60 * (CalamityWorld.death ? 60 : CalamityWorld.revenge ? 90 : 120);
            NPC.dontTakeDamage = true;
            Next(State.Swarm);
            SoundEngine.PlaySound(SoundID.NPCDeath52, NPC.Center);
            for (int i = 0; i < 120; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, Main.rand.NextFloat(-8f, 8f), Main.rand.NextFloat(-8f, 8f), 0, default, 2f);
            if (Server)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                    if (proj.type == ModContent.ProjectileType<MallahClone>())
                        proj.Kill();
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.type == ModContent.NPCType<MallahMedjed>())
                        n.active = false;
                for (int i = 0; i < 40; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Circular(10f, 10f),
                        ModContent.ProjectileType<MallahSwarmLocust>(), ShotDamage / 2, 0f, Main.myPlayer, NPC.whoAmI, i);
                SpawnPossessed();
            }
            Say("Phase3");
        }

        private void SpawnPossessed()
        {
            Vector2 at = Target.Center + Main.rand.NextVector2CircularEdge(500f, 300f);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, ModContent.NPCType<MallahPossessedLocust>(), 0, NPC.whoAmI);
        }

        /// <summary>A possessed locust has fallen (server): a tenth of the remaining life removed, then the next one.</summary>
        public void LocustKilled()
        {
            kills++;
            NPC.netUpdate = true;
            if (kills >= Locusts)
            {
                NPC.dontTakeDamage = false;
                NPC.life = 1;
                NPC.StrikeInstantKill();
                return;
            }
            NPC.life = Math.Max(1, lifeAtPhase3 * (Locusts - kills) / Locusts);
            SpawnPossessed();
        }

        private void Say(string key)
        {
            if (Main.netMode != NetmodeID.Server)
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.MirageMallah." + key), new Color(220, 180, 90));
        }

        private void Next()
        {
            State[] order = phase >= 2 ? Phase2Order : Phase1Order;
            orderIndex = (orderIndex + 1) % order.Length;
            Next(order[orderIndex]);
        }

        private void Next(State s)
        {
            state = s;
            timer = step = 0;
            NPC.netUpdate = true;
        }

        private void Hover(Player p, Vector2 offset, float speed = 0.05f)
        {
            Vector2 spot = p.Center + offset;
            NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * speed * Speed, 0.12f);
        }

        private void Shoot(Vector2 from, Vector2 velocity, int type, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f, int damage = -1)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), from, velocity * Speed, type, damage < 0 ? ShotDamage : damage, 0f, Main.myPlayer, ai0, ai1, ai2);
        }

        private Vector2 Rest(int side) => NPC.Center + new Vector2(side == 0 ? -150f : 150f, 80f);

        private void RestHands(float lerp = 1f)
        {
            for (int s = 0; s < 2; s++)
                hands[s] = hands[s] == Vector2.Zero ? Rest(s) : Vector2.Lerp(hands[s], Rest(s), lerp);
        }

        // ---------- attaques ----------

        // Greater Sandnado: two tornadoes on either side of the player
        private void Sandnado(Player p)
        {
            Hover(p, new Vector2(0f, -320f));
            RestHands(0.2f);
            if (timer == 30)
            {
                SoundEngine.PlaySound(SoundID.Item45, NPC.Center);
                for (int s = -1; s <= 1; s += 2)
                    Shoot(new Vector2(p.Center.X + s * 520f, p.Center.Y), Vector2.Zero, ModContent.ProjectileType<MallahSandnado>(), NPC.whoAmI);
            }
            if (timer >= 420)
                Next();
        }

        // Shadow Fists: 3 / 4 strikes; the hands frame the player's predicted position, then close in
        private void Fists(Player p)
        {
            int count = CalamityWorld.revenge ? 4 : 3;
            int punch = step / 2;
            bool last = punch == count - 1;
            Hover(p, new Vector2(0f, -340f));
            if (step % 2 == 0)
            {
                // Placement
                if (timer == 1)
                    aim = p.Center + p.velocity * 18f;
                for (int s = 0; s < 2; s++)
                    hands[s] = Vector2.Lerp(hands[s], aim + new Vector2(s == 0 ? -260f : 260f, 0f), 0.18f * Speed);
                if (timer >= (last ? 40 : 30))
                {
                    step++;
                    timer = 0;
                    dodgeHit = false;
                    SoundEngine.PlaySound(SoundID.Item74, aim);
                }
                return;
            }
            // Frappe
            punching = true;
            empowered = last;
            float speed = (last ? 34f : 24f) * Speed;
            for (int s = 0; s < 2; s++)
            {
                Vector2 to = aim + new Vector2(s == 0 ? -40f : 40f, 0f);
                hands[s] += (to - hands[s]).SafeNormalize(Vector2.Zero) * Math.Min(speed, Vector2.Distance(to, hands[s]));
            }
            if (timer >= 14)
            {
                if (last && !dodgeHit)
                    DodgeReport(p);
                step++;
                timer = 0;
                if (punch + 1 >= count)
                    Next();
            }
        }

        /// <summary>Taming: the empowered strike was dodged by the local player, if they are in the arena.</summary>
        private void DodgeReport(Player p)
        {
            Player me = Main.LocalPlayer;
            if (Main.netMode == NetmodeID.Server || me.dead || me.Distance(aim) > 600f || !TamingSystem.TamingNow)
                return;
            TamingSystem.Report(TamingKey, 1f);
        }

        // Mallah Shock: purple lightning from the hands toward the player's position
        private void Shock(Player p)
        {
            Hover(p, new Vector2(0f, -320f));
            RestHands(0.2f);
            if (timer % 30 == 15 && timer < 120)
            {
                SoundEngine.PlaySound(SoundID.Item94, NPC.Center);
                for (int s = 0; s < 2; s++)
                    for (int i = -1; i <= 1; i++)
                        Shoot(hands[s], hands[s].SafeDirectionTo(p.Center).RotatedBy(i * 0.25f) * 11f, ModContent.ProjectileType<MallahLightning>(), p.Center.X, p.Center.Y);
            }
            if (timer >= 150)
                Next();
        }

        // Sand Pillar: two pillars under the player, one after the other
        private void Pillar(Player p)
        {
            Hover(p, new Vector2(0f, -360f));
            RestHands(0.2f);
            int count = phase >= 2 ? 3 : 2;
            if (timer % 70 == 10 && timer < 70 * count)
                Shoot(new Vector2(p.Center.X, p.Center.Y), Vector2.Zero, ModContent.ProjectileType<MallahPillar>(), damage: HeavyDamage);
            if (timer >= 70 * count + 120)
                Next();
        }

        // Puppet Summon: two Medjed come down, held by the hands (12 s)
        private void Puppets(Player p)
        {
            Hover(p, new Vector2(0f, -380f));
            int type = ModContent.NPCType<MallahMedjed>();
            if (timer == 20 && Server)
                for (int s = 0; s < 2; s++)
                    NPC.NewNPC(NPC.GetSource_FromAI(), (int)(p.Center.X + (s == 0 ? -320 : 320)), (int)(p.Center.Y - 700), type, 0, NPC.whoAmI, s);
            // The hands follow their puppets, above them
            for (int s = 0; s < 2; s++)
            {
                Vector2 to = Rest(s);
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.type == type && (int)n.ai[1] == s)
                        to = n.Center + new Vector2(0f, -200f);
                hands[s] = Vector2.Lerp(hands[s], to, 0.15f);
            }
            if (timer % 50 == 0 && timer > 60)
                Shoot(NPC.Center + new Vector2(0f, -60f), NPC.SafeDirectionTo(p.Center) * 10f, ModContent.ProjectileType<MallahLightning>(), p.Center.X, p.Center.Y);
            if (timer >= 720)
            {
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.type == type)
                        n.ai[2] = 1f; // repartent
                Next();
            }
        }

        // Shadow Grab: 2 / 3 lunges, one hand after the other; the grab is handled by the hit player (MallahGrabPlayer)
        private void Grab(Player p)
        {
            int count = CalamityWorld.revenge ? 3 : 2;
            Hover(p, new Vector2(0f, -340f));
            int s = step % 2;
            if (timer <= 40)
            {
                // Hands open, pulled back
                hands[s] = Vector2.Lerp(hands[s], NPC.Center + new Vector2(s == 0 ? -260f : 260f, -40f), 0.15f);
                hands[1 - s] = Vector2.Lerp(hands[1 - s], Rest(1 - s), 0.15f);
                if (timer == 40)
                {
                    aim = hands[s].SafeDirectionTo(p.Center + p.velocity * 10f) * 26f * Speed;
                    SoundEngine.PlaySound(SoundID.Item71, hands[s]);
                }
                return;
            }
            grabbing = true;
            hands[s] += aim;
            if (timer >= 70)
            {
                step++;
                timer = 0;
                if (step >= count)
                    Next();
            }
        }

        // Shadow Cloning: teleports, leaves a clone that shoots lightning; 3 times
        private void Clone(Player p)
        {
            RestHands(0.3f);
            NPC.velocity *= 0.9f;
            if (timer == 30)
            {
                float lifeRatio = NPC.life / (float)NPC.lifeMax;
                // Longer and faster when it is low on HP
                int duration = (int)MathHelper.Lerp(360f, 180f, (lifeRatio - 1f / 3f) * 3f);
                int rate = (int)MathHelper.Lerp(25f, 45f, (lifeRatio - 1f / 3f) * 3f);
                Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<MallahClone>(), duration, rate, NPC.whoAmI);
                for (int i = 0; i < 40; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, 0f, 0f, 0, default, 1.6f);
                if (Server)
                {
                    NPC.Center = p.Center + new Vector2(Main.rand.NextFloat(-450f, 450f), Main.rand.NextFloat(-380f, -260f));
                    NPC.velocity = Vector2.Zero;
                    NPC.netUpdate = true;
                }
                RestHands();
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            }
            if (timer >= 110)
            {
                step++;
                timer = 0;
                if (step >= 3)
                    Next();
            }
        }

        // Phase 3: invisible, the swarm circles the player; timer
        private void Swarm(Player p)
        {
            NPC.Center = p.Center + new Vector2(0f, -300f);
            NPC.velocity = Vector2.Zero;
            if (--swarmTime <= 0)
            {
                swarmTime = 0;
                if (timer % 60 == 1)
                {
                    // The mask comes back
                    if (Server && step == 0)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), p.Center + new Vector2(0f, -400f), new Vector2(0f, 6f),
                            ModContent.ProjectileType<MallahMask>(), 0, 0f, Main.myPlayer, 1f);
                    step = 1;
                }
                if (timer % 60 == 40)
                    foreach (Player pl in Main.ActivePlayers)
                        if (!pl.dead && Math.Abs(pl.Center.X - arena.X) < ArenaHalf + 600f)
                            Doom(pl);
            }
            // Storm debris, more and more of it
            float progress = 1f - swarmTime / (60f * (CalamityWorld.death ? 60 : CalamityWorld.revenge ? 90 : 120));
            int every = (int)MathHelper.Lerp(55f, 18f, progress);
            if (Server && timer % every == 0)
            {
                int side = Main.rand.NextBool() ? -1 : 1;
                Vector2 from = p.Center + new Vector2(side * 1100f, Main.rand.NextFloat(-450f, 350f));
                int kind = Main.rand.Next(6);
                if (kind == 0)
                {
                    if (NPC.CountNPCS(NPCID.SandShark) < 5)
                        NPC.NewNPC(NPC.GetSource_FromAI(), (int)from.X, (int)from.Y, NPCID.SandShark);
                }
                else
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), from, new Vector2(-side * Main.rand.NextFloat(9f, 14f), Main.rand.NextFloat(-1f, 1f)),
                        ModContent.ProjectileType<MallahDebris>(), kind == 1 ? HeavyDamage : ShotDamage, 0f, Main.myPlayer, kind);
            }
        }

        /// <summary>Time out: like the Dungeon Guardian, certain death (even in god mode).</summary>
        public static void Doom(Player p)
        {
            if (p.whoAmI != Main.myPlayer || !p.active || p.dead)
                return;
            p.immune = false;
            p.immuneTime = 0;
            p.creativeGodMode = false;
            p.statLife = 0;
            p.KillMe(PlayerDeathReason.ByCustomReason(Language.GetText("Mods.CalamityFandom.NPCs.MirageMallah.Death").ToNetworkText(p.name)), 9999999, 0);
        }

        // ---------- mains ----------

        public static Rectangle HandBox(Vector2 at) => new((int)at.X - 40, (int)at.Y - 50, 80, 100);

        /// <summary>Hand strikes, seen by the hit player's client (the hands are computed the same way everywhere).</summary>
        private void HitWithHands()
        {
            Player me = Main.LocalPlayer;
            if (Main.netMode == NetmodeID.Server || me.dead || !me.active || (!punching && !grabbing) || me.immune)
                return;
            for (int s = 0; s < 2; s++)
            {
                if (!HandBox(hands[s]).Intersects(me.Hitbox))
                    continue;
                if (grabbing && s == step % 2)
                {
                    me.GetModPlayer<MallahGrabPlayer>().Seize(NPC.whoAmI, s);
                    return;
                }
                if (!punching)
                    continue;
                me.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), FistDamage, me.Center.X < hands[s].X ? -1 : 1);
                me.AddBuff(ModContent.BuffType<HolyFlames>(), HolyTime);
                if (empowered)
                {
                    dodgeHit = true;
                    me.AddBuff(BuffID.Stoned, Main.expertMode ? 300 : 180);
                }
                return;
            }
        }

        // ---------- fin ----------

        public override bool CheckDead()
        {
            // Life only goes below 1/3 through the locusts: phase 3 must happen
            if (phase < 3 && !TamingSystem.TamingNow)
            {
                NPC.life = Math.Max(1, NPC.lifeMax / 3 - 1);
                return false;
            }
            return true;
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                MirageMallahSystem.Downed = true;
            Say("Defeat");
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 80 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Sand, hit.HitDirection * 2f, -2f, 0, default, 1.4f);
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (state == State.Swarm)
            {
                MallahDraw.Storm(this);
                return false;
            }
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 origin = NPC.frame.Size() / 2f;
            Color color = NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.3f));
            if (enraged)
                for (int i = 0; i < 4; i++)
                    spriteBatch.Draw(tex, NPC.Center - screenPos + (MathHelper.PiOver2 * i + Main.GlobalTimeWrappedHourly * 4f).ToRotationVector2() * 6f,
                        NPC.frame, new Color(255, 120, 40, 0) * 0.5f, 0f, origin, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, NPC.frame, color, 0f, origin, 1f, SpriteEffects.None, 0f);
            MallahDraw.Hands(this, drawColor);
            MallahGrabPlayer.DrawPrompt();
            return false;
        }
    }

    public class MirageMallahSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedMirageMallah"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.GetBool("downedMirageMallah");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>Shared drawing: hands, puppet strings, phase 3 storm.</summary>
    public static class MallahDraw
    {
        public static void Hands(MirageMallah boss, Color drawColor)
        {
            Texture2D hand = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/MirageMallah/MirageMallahHand").Value;
            for (int s = 0; s < 2; s++)
            {
                Vector2 at = boss.hands[s];
                SpriteEffects fx = s == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                float rot = boss.state == MirageMallah.State.Grab && boss.step % 2 == s ? (s == 0 ? -0.4f : 0.4f) : 0f;
                if (boss.punching)
                    for (int i = 1; i <= 3; i++)
                        Main.EntitySpriteDraw(hand, at - Main.screenPosition - (boss.state == MirageMallah.State.Fists ? (at - boss.aim).SafeNormalize(Vector2.Zero) * -i * 12f : Vector2.Zero),
                            null, new Color(120, 60, 160, 0) * 0.35f, rot, hand.Size() / 2f, 1f, fx);
                Main.EntitySpriteDraw(hand, at - Main.screenPosition, null, Lighting.GetColor(at.ToTileCoordinates()).MultiplyRGB(Color.White), rot, hand.Size() / 2f, 1f, fx);
            }
        }

        /// <summary>String between a hand and a puppet.</summary>
        public static void String(Vector2 from, Vector2 to)
        {
            Vector2 d = to - from;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, from - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(200, 190, 230) * 0.7f,
                d.ToRotation(), new Vector2(0f, 0.5f), new Vector2(d.Length(), 2f), SpriteEffects.None);
        }

        /// <summary>Phase 3: sand veil over the screen, thicker over time, and timer.</summary>
        public static void Storm(MirageMallah boss)
        {
            Player me = Main.LocalPlayer;
            if (Math.Abs(me.Center.X - boss.arena.X) > MirageMallah.ArenaHalf + 1200f)
                return;
            float total = 60f * (CalamityWorld.death ? 60 : CalamityWorld.revenge ? 90 : 120);
            float progress = 1f - boss.swarmTime / total;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Vector2.Zero, new Rectangle(0, 0, 1, 1), new Color(190, 150, 90) * MathHelper.Lerp(0.12f, 0.45f, progress),
                0f, Vector2.Zero, new Vector2(Main.screenWidth, Main.screenHeight), SpriteEffects.None);
            string text = Language.GetTextValue("Mods.CalamityFandom.NPCs.MirageMallah.Timer", boss.swarmTime / 60, MirageMallah.Locusts - boss.kills);
            Vector2 size = FontAssets.DeathText.Value.MeasureString(text) * 0.6f;
            Utils.DrawBorderStringBig(Main.spriteBatch, text, new Vector2(Main.screenWidth / 2f - size.X / 2f, 120f), new Color(255, 200, 120), 0.6f);
        }
    }
}
