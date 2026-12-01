using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.TileEntities;
using CalamityMod.Tiles.DraedonSummoner;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Hypnos
{
    /// <summary>
    /// Wiki : XP-00 Hypnos.txt — Exo Mech optionnel (cerveau cybernétique) : 12 Aergia Neurons reliés par 3 à 4 Plugs (2 de
    /// chaque côté) ; tant qu'un Plug vit, un champ de force protège le cerveau. Phase 1 (sous le joueur) : éventail de
    /// lasers bleus, mur de neurones qui tire vers le haut en balayant, neurones en cercle pendant ses ruées (une ruée
    /// prédictive sur 3, 2 en Revengeance), neurones qui foncent un à un depuis un coin ; neurones débranchés : lasers rouges
    /// 1,1 fois plus rapides. Expert : Large Tesla Sphere qui le suit toute la phase 1 ; neurones qui éclatent en lasers
    /// rouges quand une charge remonte leur fil. Phase 2 (plus de Plugs) : neurones posés et reliés par l'électricité puis
    /// ruées ; tour du joueur avec des anneaux de neurones qui tirent vers l'intérieur ; ruée prédictive dans un cercle
    /// électrique ; mur de neurones qui traverse l'écran. Revengeance : « Berserk » à 25 % (il disparaît, les neurones se
    /// referment en spirale et explosent, 4 fois) puis enragé. Death : Berserk à 75 % puis toutes les 5 attaques, enragé à
    /// 25 %. For the worthy : 75 % plus grand, plus rapide, 2 neurones par Plug.
    /// Invocation : la Codebreaker avec l'Auric Quantum Cooling Cell et une Bloody Vein dans l'emplacement de la Draedon Power
    /// Cell. Choix : `docs/decisions.md`, lot du 01/12 (4).
    /// </summary>
    [AutoloadBossHead]
    public class XP00Hypnos : ModNPC
    {
        public const string TamingKey = "XP-00 Hypnos";

        private enum Move { Fan, Wall, SpinCharge, NeuronCharge, WireBurst, Spots, Rings, PredictiveDash, Sweep, Berserk }

        private Move move;
        private int timer, lastMove = -1, attacksSinceBerserk, sub;
        private bool phase2, enraged, berserk75Done, berserk25Done;
        private readonly int[] plugs = { -1, -1, -1, -1 };
        private readonly List<int> neurons = new();
        private Vector2 dashDir;

        private Player Target => Main.player[NPC.target];
        private static bool Rev => CalamityWorld.revenge;
        private static bool Death => CalamityWorld.death;
        private float Speed => (Main.getGoodWorld ? 1.3f : 1f) * (enraged ? 1.25f : 1f);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<PearlAura>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 150;
            NPC.height = 110;
            NPC.lifeMax = 1320000;
            NPC.damage = 0;
            NPC.defense = 90;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(platinum: 14) / 5;
            NPC.npcSlots = 20f;
            NPC.netAlways = true;
            if (!Main.dedServ)
                Music = MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(1320000, 2112000, 3168000, 3168000) * balance);
            NPC.damage = 0;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.XP00Hypnos.Bestiary"));

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)move);
            writer.Write(timer);
            writer.Write(sub);
            writer.Write(phase2);
            writer.Write(enraged);
            writer.WriteVector2(dashDir);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            move = (Move)reader.ReadByte();
            timer = reader.ReadInt32();
            sub = reader.ReadInt32();
            phase2 = reader.ReadBoolean();
            enraged = reader.ReadBoolean();
            dashDir = reader.ReadVector2();
        }

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        /// <summary>Position d'un Plug (0-1 à gauche, 2-3 à droite) par rapport au cerveau.</summary>
        public Vector2 PlugSpot(int i) => NPC.Center + new Vector2((i < 2 ? -1 : 1) * 80f, (i % 2 == 0 ? -20f : 30f)) * NPC.scale;

        public override void OnSpawn(IEntitySource source)
        {
            if (Main.getGoodWorld)
                NPC.scale = 1.75f;
            if (!Server)
                return;
            int perPlug = Main.getGoodWorld ? 2 : 3;
            for (int i = 0; i < 4; i++)
            {
                Vector2 spot = PlugSpot(i);
                int plug = NPC.NewNPC(source, (int)spot.X, (int)spot.Y, ModContent.NPCType<HypnosPlug>(), NPC.whoAmI, NPC.whoAmI, i);
                plugs[i] = plug;
                for (int k = 0; k < perPlug; k++)
                {
                    int n = NPC.NewNPC(source, (int)spot.X, (int)spot.Y, ModContent.NPCType<AergiaNeuron>(), NPC.whoAmI, NPC.whoAmI, plug);
                    neurons.Add(n);
                }
            }
            SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
        }

        /// <summary>Neurones vivants de ce Hypnos (retrouvés si la liste est vide, côté client).</summary>
        private List<NPC> Neurons()
        {
            if (neurons.Count == 0 || neurons.Any(i => !Main.npc[i].active || Main.npc[i].type != ModContent.NPCType<AergiaNeuron>()))
            {
                neurons.Clear();
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.type == ModContent.NPCType<AergiaNeuron>() && (int)n.ai[0] == NPC.whoAmI)
                        neurons.Add(n.whoAmI);
            }
            return neurons.Select(i => Main.npc[i]).ToList();
        }

        private bool AnyPlug() => Main.npc.Any(n => n.active && n.type == ModContent.NPCType<HypnosPlug>() && (int)n.ai[0] == NPC.whoAmI);

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target == 255 || Target.dead || !Target.active)
            {
                NPC.TargetClosest();
                if (Target.dead || !Target.active)
                {
                    NPC.velocity.Y += 0.6f;
                    NPC.EncourageDespawn(10);
                    return;
                }
            }
            Player p = Target;
            var list = Neurons();
            NPC.damage = 0;
            NPC.alpha = Math.Max(0, NPC.alpha - 10);
            Lighting.AddLight(NPC.Center, 0.6f, 0.3f, 0.8f);

            // Phase 2 : plus de Plugs, le champ de force tombe
            if (!phase2 && !AnyPlug() && NPC.ai[3]++ > 30)
            {
                phase2 = true;
                foreach (NPC n in list)
                    n.ai[1] = -1f;
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.3f }, NPC.Center);
                NewMove(Move.Spots);
            }
            NPC.dontTakeDamage = !phase2 || move == Move.Berserk;

            // Berserk (Revengeance à 25 % ; Death à 75 % puis toutes les 5 attaques)
            float life = NPC.life / (float)NPC.lifeMax;
            if (Server && phase2 && move != Move.Berserk)
            {
                if (Death && !berserk75Done && life <= 0.75f)
                {
                    berserk75Done = true;
                    NewMove(Move.Berserk);
                }
                else if (Rev && !berserk25Done && life <= 0.25f)
                {
                    berserk25Done = true;
                    NewMove(Move.Berserk);
                }
            }

            // Expert, phase 1 : la Large Tesla Sphere
            if (Server && Main.expertMode && !phase2 && !Main.projectile.Any(pr => pr.active && pr.type == ModContent.ProjectileType<LargeTeslaSphere>()))
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<LargeTeslaSphere>(),
                    Dv.ProjDamage(500, 650, 800, 900), 0f, Main.myPlayer, NPC.whoAmI);

            timer++;
            switch (move)
            {
                case Move.Fan: Fan(p, list); break;
                case Move.Wall: Wall(p, list); break;
                case Move.SpinCharge: SpinCharge(p, list); break;
                case Move.NeuronCharge: NeuronCharge(p, list); break;
                case Move.WireBurst: WireBurst(p, list); break;
                case Move.Spots: Spots(p, list); break;
                case Move.Rings: Rings(p, list); break;
                case Move.PredictiveDash: PredictiveDash(p, list); break;
                case Move.Sweep: Sweep(p, list); break;
                case Move.Berserk: Berserk(p, list); break;
            }
            NPC.rotation = NPC.velocity.X * 0.01f;
        }

        // ----------------------------------------------------------------- outils

        private int Wait => (int)((Rev ? 30 : 50) * (Death ? 0.8f : 1f) * (enraged ? 0.6f : 1f));

        private float Dur(float seconds) => seconds * 60f * (enraged ? 0.7f : 1f);

        private void NewMove(Move m)
        {
            move = m;
            timer = 0;
            sub = 0;
            NPC.netUpdate = true;
        }

        private void Next()
        {
            if (!Server)
                return;
            attacksSinceBerserk++;
            if (Death && phase2 && berserk75Done && attacksSinceBerserk >= 5)
            {
                attacksSinceBerserk = 0;
                NewMove(Move.Berserk);
                return;
            }
            var options = phase2
                ? new List<Move> { Move.Spots, Move.Rings, Move.PredictiveDash, Move.Sweep }
                : new List<Move> { Move.Fan, Move.Wall, Move.SpinCharge, Move.NeuronCharge };
            if (!phase2 && Main.expertMode)
                options.Add(Move.WireBurst);
            options.Remove((Move)lastMove);
            Move next = options[Main.rand.Next(options.Count)];
            lastMove = (int)next;
            NewMove(next);
            timer = -Wait;
        }

        private void HoverBelow(Player p, float x = 0f, float lerp = 0.08f)
        {
            Vector2 spot = p.Center + new Vector2(x, 320f) + p.velocity * 10f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * lerp * Speed, 0.2f);
        }

        private static void Steer(NPC n, Vector2 spot, float lerp = 0.2f)
        {
            n.ai[2] = spot.X;
            n.ai[3] = spot.Y;
            n.localAI[0] = lerp;
        }

        private bool Plugged(NPC n) => n.ai[1] >= 0f && Main.npc[(int)n.ai[1]].active;

        private void Laser(Vector2 from, Vector2 dir, bool red, float speed = 10f)
        {
            if (!Server)
                return;
            bool r = red || enraged;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), from, dir.SafeNormalize(Vector2.UnitY) * speed * (r ? 1.1f : 1f) * Speed,
                r ? ModContent.ProjectileType<RedExoPulseLaser>() : ModContent.ProjectileType<BlueExoPulseLaser>(),
                r ? Dv.ProjDamage(410, 520, 580, 610) : Dv.ProjDamage(320, 480, 504, 532), 0f, Main.myPlayer);
        }

        private void Charge(Player p, Vector2 dir, float speed)
        {
            NPC.velocity = dir.SafeNormalize(Vector2.UnitY) * speed * Speed;
            NPC.damage = Dv.Dv(300, 500, 600, 650);
        }

        /// <summary>Électricité entre neurones voisins (liste fermée ou non) : blesse le joueur local qui la touche.</summary>
        private readonly List<(Vector2 a, Vector2 b)> links = new();

        private void Link(List<NPC> list, bool closed)
        {
            links.Clear();
            for (int i = 0; i < list.Count - (closed ? 0 : 1); i++)
                links.Add((list[i].Center, list[(i + 1) % list.Count].Center));
            Player me = Main.LocalPlayer;
            if (Main.dedServ || me.dead || me.immune)
                return;
            foreach (var (a, b) in links)
            {
                float _ = 0f;
                if (Collision.CheckAABBvLineCollision(me.TopLeft, me.Size, a, b, 12f, ref _))
                {
                    me.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), Dv.Dv(330, 528, 560, 576), Math.Sign(me.Center.X - a.X));
                    me.AddBuff(BuffID.Electrified, 120);
                    break;
                }
            }
        }

        // ----------------------------------------------------------------- phase 1

        /// <summary>Éventail vers le haut, 3/4/5/6 salves en 1 s.</summary>
        private void Fan(Player p, List<NPC> list)
        {
            HoverBelow(p);
            for (int i = 0; i < list.Count; i++)
            {
                float a = MathHelper.Lerp(-MathHelper.Pi * 0.85f, -MathHelper.Pi * 0.15f, list.Count == 1 ? 0.5f : i / (float)(list.Count - 1));
                Steer(list[i], NPC.Center + a.ToRotationVector2() * 190f * NPC.scale, 0.25f);
            }
            int volleys = Dv.Dv(3, 4, 5, 6);
            int step = Math.Max(1, 60 / volleys);
            if (timer >= 40 && timer < 40 + volleys * step && (timer - 40) % step == 0)
            {
                SoundEngine.PlaySound(SoundID.Item12, NPC.Center);
                foreach (NPC n in list)
                    Laser(n.Center, n.Center - NPC.Center, !Plugged(n));
            }
            if (timer >= 40 + volleys * step + 30)
                Next();
        }

        /// <summary>Mur tourné vers le haut ; il balaie sous le joueur de gauche à droite, de plus en plus vite.</summary>
        private void Wall(Player p, List<NPC> list)
        {
            float dur = Dur(Dv.Dv(5, 6, 7, 8));
            float t = Math.Max(0, timer) / dur;
            float side = (float)Math.Sin(timer * (0.02f + 0.06f * t * t));
            HoverBelow(p, side * 420f, 0.12f);
            for (int i = 0; i < list.Count; i++)
                Steer(list[i], NPC.Center + new Vector2((i - (list.Count - 1) / 2f) * 60f, -90f) * NPC.scale, 0.3f);
            if (timer > 20 && Main.rand.NextBool(6) && list.Count > 0)
            {
                NPC n = list[Main.rand.Next(list.Count)];
                Laser(n.Center, -Vector2.UnitY, !Plugged(n), 10f + Math.Max(0f, -p.velocity.Y));
            }
            if (timer >= dur)
                Next();
        }

        /// <summary>Neurones en cercle qui tournent pendant ses ruées (prédictive toutes les 3, 2 en Revengeance).</summary>
        private void SpinCharge(Player p, List<NPC> list)
        {
            for (int i = 0; i < list.Count; i++)
                Steer(list[i], NPC.Center + (MathHelper.TwoPi * i / list.Count + timer * 0.12f).ToRotationVector2() * 130f * NPC.scale, 0.5f);
            int shot = (int)(Dv.Dv(60, 48, 45, 42) * (enraged ? 0.7f : 1f));
            if (timer > 0 && timer % shot == 0)
                foreach (NPC n in list)
                    Laser(n.Center, n.Center - NPC.Center, !Plugged(n));
            int cycle = timer % 70;
            int charge = timer / 70;
            bool predictive = (charge + 1) % (Rev ? 2 : 3) == 0;
            if (timer < 0 || cycle < 25)
            {
                NPC.velocity *= 0.9f;
                if (predictive && !Main.dedServ)
                    Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2CircularEdge(90f, 90f), DustID.PurpleTorch, Vector2.Zero, 0, default, 2f).noGravity = true;
                if (cycle == 24)
                {
                    dashDir = (predictive ? p.Center + p.velocity * 25f : p.Center) - NPC.Center;
                    if (predictive)
                        SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.3f }, NPC.Center);
                    NPC.netUpdate = true;
                }
            }
            else
                Charge(p, dashDir, 22f);
            if (charge >= 3)
                Next();
        }

        /// <summary>Neurones haut perchés, fils électrifiés ; ils attendent dans un coin du joueur puis foncent un par un.</summary>
        private void NeuronCharge(Player p, List<NPC> list)
        {
            HoverBelow(p);
            if (timer == 1)
                sub = Main.rand.Next(4);
            Vector2 corner = p.Center + new Vector2(sub % 2 == 0 ? -520f : 520f, sub < 2 ? -340f : 340f);
            for (int i = 0; i < list.Count; i++)
            {
                NPC n = list[i];
                int go = 40 + i * 20;
                if (timer < go)
                    Steer(n, corner + new Vector2(0f, (i - list.Count / 2f) * 30f), 0.15f);
                else if (timer == go)
                {
                    n.velocity = n.DirectionTo(p.Center) * 20f * Speed;
                    n.localAI[0] = 0f;
                }
            }
            if (timer >= 40 + list.Count * 20 + 60)
                Next();
        }

        /// <summary>Expert : neurones écartés autour de lui, une charge remonte chaque fil puis le neurone éclate en lasers rouges.</summary>
        private void WireBurst(Player p, List<NPC> list)
        {
            HoverBelow(p, 0f, 0.05f);
            int count = Dv.Dv(7, 9, 9, 10);
            for (int i = 0; i < list.Count; i++)
            {
                NPC n = list[i];
                Vector2 spot = NPC.Center + (MathHelper.TwoPi * i / list.Count + timer * 0.004f).ToRotationVector2() * 240f * NPC.scale;
                if (!Plugged(n))
                {
                    // Débranché : bondit vers le joueur comme le Slime God
                    if (timer % 60 == i * 5 % 60)
                    {
                        n.velocity = n.DirectionTo(p.Center) * 16f;
                        n.localAI[0] = 0f;
                    }
                    continue;
                }
                Steer(n, spot, 0.08f);
                n.localAI[1] = (timer - i * 15) / 40f;  // avancée de la charge sur le fil (dessin)
                if (timer - i * 15 == 40)
                {
                    SoundEngine.PlaySound(SoundID.Item93, n.Center);
                    for (int k = 0; k < count; k++)
                        Laser(n.Center, (MathHelper.TwoPi * k / count).ToRotationVector2(), true, 8f);
                }
            }
            if (timer >= list.Count * 15 + 90)
            {
                foreach (NPC n in list)
                    n.localAI[1] = 0f;
                Next();
            }
        }

        // ----------------------------------------------------------------- phase 2

        /// <summary>Neurones posés au hasard puis reliés ; il fonce 1/2/3/4 fois ; recommence 2/3/4 fois.</summary>
        private void Spots(Player p, List<NPC> list)
        {
            int repeats = Dv.Dv(2, 3, 4, 4);
            int rushes = Dv.Dv(1, 2, 3, 4);
            int cycle = 90 + rushes * 50;
            int local = Math.Max(0, timer) % cycle;
            if (local == 1 && Server)
            {
                foreach (NPC n in list)
                    Steer(n, p.Center + new Vector2(Main.rand.NextFloat(-650f, 650f), Main.rand.NextFloat(-380f, 380f)), 0.1f);
                NPC.netUpdate = true;
            }
            if (local >= 90)
            {
                Link(list, false);
                int r = (local - 90) % 50;
                if (r < 15)
                {
                    NPC.velocity *= 0.85f;
                    if (r == 14)
                        dashDir = p.Center - NPC.Center;
                }
                else
                    Charge(p, dashDir, 24f);
            }
            else
                NPC.velocity = Vector2.Lerp(NPC.velocity, (p.Center + new Vector2(0f, -300f) - NPC.Center) * 0.05f, 0.1f);
            if (timer >= cycle * repeats)
                Next();
        }

        /// <summary>Il tourne loin autour du joueur ; anneaux de neurones (2 de 6, 4 de 3 en Revengeance) qui tirent vers l'intérieur ; ruée finale.</summary>
        private void Rings(Player p, List<NPC> list)
        {
            float dur = Dur(Dv.Dv(6, 7, 7, 8));
            float angle = timer * (0.01f + 0.03f * Math.Min(1f, Math.Max(0, timer) / dur));
            if (timer < dur)
                NPC.velocity = Vector2.Lerp(NPC.velocity, (p.Center + angle.ToRotationVector2() * 760f - NPC.Center) * 0.1f, 0.3f);
            int rings = Rev ? 4 : 2;
            int per = Math.Max(1, list.Count / rings);
            for (int i = 0; i < list.Count; i++)
            {
                int ring = i / per;
                float a = -angle * 1.5f * (ring % 2 == 0 ? 1 : -1) + MathHelper.TwoPi * (i % per) / per;
                Steer(list[i], p.Center + a.ToRotationVector2() * (300f + ring * 60f), 0.3f);
            }
            if (timer > 0 && timer % 50 == 0 && timer < dur && Server)
            {
                int ring = Main.rand.Next(rings);
                for (int i = ring * per; i < Math.Min(list.Count, (ring + 1) * per); i++)
                    Laser(list[i].Center, p.Center - list[i].Center, true, 9f);
            }
            if (timer == (int)dur)
                dashDir = p.Center - NPC.Center;
            if (timer > dur)
                Charge(p, dashDir, 28f);
            if (timer > dur + 40)
                Next();
        }

        /// <summary>Ruée prédictive à forte inertie dans un cercle électrique de neurones (20/15/10 blocs).</summary>
        private void PredictiveDash(Player p, List<NPC> list)
        {
            float dur = Dur(Dv.Dv(3, 4, 4, 5));
            Vector2 aim = p.Center + p.velocity * 30f;
            NPC.velocity += (aim - NPC.Center).SafeNormalize(Vector2.Zero) * 0.6f * Speed;
            if (NPC.velocity.Length() > 26f * Speed)
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * 26f * Speed;
            NPC.damage = Dv.Dv(300, 500, 600, 650);
            float radius = Dv.Dv(20, 17, 15, 10) * 16f;
            for (int i = 0; i < list.Count; i++)
                Steer(list[i], NPC.Center + (MathHelper.TwoPi * i / list.Count + timer * 0.03f).ToRotationVector2() * radius, 0.4f);
            if (timer > 20)
                Link(list, true);
            if (Rev && timer > 0 && Main.rand.NextBool(20) && list.Count > 0)
            {
                NPC n = list[Main.rand.Next(list.Count)];
                Laser(n.Center, NPC.Center - n.Center, true, 8f);
            }
            if (timer >= dur)
                Next();
        }

        /// <summary>Mur vertical de neurones qui traverse l'écran 3/4/4/5 fois ; il avance vers le joueur comme la Tesla Sphere.</summary>
        private void Sweep(Player p, List<NPC> list)
        {
            int sweeps = Dv.Dv(3, 4, 4, 5);
            int each = (int)(80 * (enraged ? 0.7f : 1f));
            int local = Math.Max(0, timer) % each;
            int index = Math.Max(0, timer) / each;
            if (local == 0 && Server)
            {
                sub = Death && Main.rand.NextBool() ? -1 : 1;
                NPC.netUpdate = true;
            }
            float dir = sub == 0 ? 1 : sub;
            float x = -dir * 760f + dir * 1520f * (local / (float)each) * (local / (float)each);
            for (int i = 0; i < list.Count; i++)
            {
                list[i].Center = new Vector2(p.Center.X + x, p.Center.Y + (i - (list.Count - 1) / 2f) * 70f);
                list[i].localAI[0] = 0f;
                list[i].velocity = Vector2.Zero;
            }
            Vector2 to = p.Center - NPC.Center;
            NPC.velocity = Vector2.Lerp(NPC.velocity, to.SafeNormalize(Vector2.Zero) * (2f + to.Length() * 0.006f) * Speed, 0.05f);
            if (index >= sweeps)
                Next();
        }

        /// <summary>Berserk : il disparaît, les neurones se referment en spirale autour du joueur et explosent, 4 fois.</summary>
        private void Berserk(Player p, List<NPC> list)
        {
            NPC.alpha = 255;
            NPC.velocity *= 0.9f;
            int cycle = 100;
            int local = Math.Max(0, timer) % cycle;
            if (local == 1 && Server)
            {
                NPC.localAI[1] = Main.rand.NextFloat(-0.08f, 0.08f);
                NPC.localAI[2] = p.Center.X;
                NPC.localAI[3] = p.Center.Y;
                NPC.netUpdate = true;
            }
            Vector2 center = new(NPC.localAI[2], NPC.localAI[3]);
            float radius = MathHelper.Lerp(650f, 10f, local / (float)(cycle - 10));
            for (int i = 0; i < list.Count; i++)
            {
                list[i].Center = center + (MathHelper.TwoPi * i / list.Count + timer * NPC.localAI[1]).ToRotationVector2() * radius;
                list[i].localAI[0] = 0f;
            }
            if (local == cycle - 10)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 1.5f }, center);
                if (Server)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), center, Vector2.Zero, ModContent.ProjectileType<NeuronBlast>(), Dv.ProjDamage(615, 780, 870, 915), 0f, Main.myPlayer);
            }
            if (timer >= cycle * 4)
            {
                NPC.alpha = 0;
                NPC.Center = p.Center + new Vector2(0f, 360f);
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                // Revengeance : enragé après le Berserk ; Death : seulement à 25 %
                if (!Death || NPC.life <= NPC.lifeMax * 0.25f)
                    enraged = true;
                Next();
            }
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => NPC.damage > 0 && NPC.alpha < 200;

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                HypnosSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.OmegaHealingPotion>();

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            // Fils des neurones branchés
            foreach (NPC n in Neurons())
            {
                if (n.ai[1] < 0f || !Main.npc[(int)n.ai[1]].active)
                    continue;
                Vector2 a = Main.npc[(int)n.ai[1]].Center, b = n.Center;
                Color wire = move == Move.NeuronCharge ? new Color(120, 220, 255) : new Color(90, 80, 100);
                spriteBatch.Draw(px, a - screenPos, new Rectangle(0, 0, 1, 1), wire, (b - a).ToRotation(), new Vector2(0f, 0.5f), new Vector2((b - a).Length(), 3f), SpriteEffects.None, 0f);
                float charge = n.localAI[1];
                if (charge > 0f && charge < 1f)
                    spriteBatch.Draw(px, Vector2.Lerp(a, b, charge) - screenPos, new Rectangle(0, 0, 1, 1), new Color(120, 200, 255), 0f, new Vector2(0.5f), 10f, SpriteEffects.None, 0f);
            }
            // Électricité
            foreach (var (a, b) in links)
            {
                Vector2 jitter = Main.rand.NextVector2Circular(3f, 3f);
                spriteBatch.Draw(px, a - screenPos + jitter, new Rectangle(0, 0, 1, 1), new Color(150, 230, 255), (b - a).ToRotation(), new Vector2(0f, 0.5f),
                    new Vector2((b - a).Length(), 4f), SpriteEffects.None, 0f);
            }
            if (move != Move.Spots && move != Move.PredictiveDash)
                links.Clear();
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color c = (enraged ? Color.Lerp(drawColor, Color.Red, 0.4f) : drawColor) * (1f - NPC.alpha / 255f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, c, NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            // Champ de force tant qu'un Plug vit
            if (!phase2 && NPC.alpha < 200)
                for (int i = 0; i < 40; i++)
                {
                    Vector2 edge = NPC.Center + (MathHelper.TwoPi * i / 40f + Main.GlobalTimeWrappedHourly).ToRotationVector2() * 110f * NPC.scale;
                    spriteBatch.Draw(px, edge - screenPos, new Rectangle(0, 0, 1, 1), new Color(120, 180, 255) * 0.6f, 0f, new Vector2(0.5f), 5f, SpriteEffects.None, 0f);
                }
            return false;
        }
    }

    /// <summary>Plug : ai[0] = Hypnos, ai[1] = place (0-3). Sa mort débranche ses neurones.</summary>
    public class HypnosPlug : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 20;
            NPC.lifeMax = 250000;
            NPC.damage = 0;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.Item14;
            NPC.netAlways = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = (int)(Dv.Dv(250000, 400000, 525000, 525000) * balance);

        public override bool CheckActive() => false;

        public override void AI()
        {
            NPC hypnos = Main.npc[(int)NPC.ai[0]];
            if (!hypnos.active || hypnos.ModNPC is not XP00Hypnos h)
            {
                NPC.active = false;
                return;
            }
            NPC.Center = h.PlugSpot((int)NPC.ai[1]);
            NPC.velocity = Vector2.Zero;
            NPC.scale = hypnos.scale;
        }

        public override void OnKill()
        {
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == ModContent.NPCType<AergiaNeuron>() && (int)n.ai[1] == NPC.whoAmI)
                {
                    n.ai[1] = -1f;
                    n.netUpdate = true;
                }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, drawColor, NPC.ai[1] < 2 ? MathHelper.Pi : 0f, tex.Size() / 2f, NPC.scale * 1.4f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Aergia Neuron : invulnérable ; ai[0] = Hypnos, ai[1] = Plug (-1 : débranché), ai[2..3] = position voulue,
    /// localAI[0] = vitesse de rapprochement (0 : il garde sa vitesse, pour les ruées).
    /// </summary>
    public class AergiaNeuron : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 36;
            NPC.lifeMax = 200;
            NPC.damage = 330;
            NPC.defense = 22;
            NPC.dontTakeDamage = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.Item14;
            NPC.netAlways = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(200, 320, 320, 320);
            NPC.damage = Dv.Dv(330, 528, 560, 576);
        }

        public override bool CheckActive() => false;

        public override void AI()
        {
            NPC hypnos = Main.npc[(int)NPC.ai[0]];
            if (!hypnos.active || hypnos.type != ModContent.NPCType<XP00Hypnos>())
            {
                NPC.active = false;
                return;
            }
            NPC.scale = hypnos.scale;
            NPC.rotation += 0.05f;
            float lerp = NPC.localAI[0];
            if (lerp > 0f)
                NPC.velocity = (new Vector2(NPC.ai[2], NPC.ai[3]) - NPC.Center) * lerp;
            else
                NPC.velocity *= 0.99f;
            Lighting.AddLight(NPC.Center, NPC.ai[1] < 0f ? 0.6f : 0.2f, 0.3f, NPC.ai[1] < 0f ? 0.3f : 0.8f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color c = NPC.ai[1] < 0f ? Color.Lerp(drawColor, new Color(255, 120, 120), 0.4f) : drawColor;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, c, NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Laser à impulsion exo (bleu ; rouge pour les neurones débranchés et en rage), image animée du wiki.</summary>
    public class BlueExoPulseLaser : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
            Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.9f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle frame = tex.Frame(1, 4, 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, new Vector2(frame.Width * 0.75f, frame.Height / 2f), 0.8f, SpriteEffects.None);
            return false;
        }
    }

    public class RedExoPulseLaser : BlueExoPulseLaser
    {
    }

    /// <summary>Large Tesla Sphere (Expert, phase 1) : suit le joueur lentement, d'autant plus vite qu'il est loin.</summary>
    public class LargeTeslaSphere : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 6;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 70;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            NPC owner = Main.npc[(int)Projectile.ai[0]];
            if (!owner.active || owner.type != ModContent.NPCType<XP00Hypnos>() || owner.dontTakeDamage == false)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 600;
            Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
            Vector2 to = p.Center - Projectile.Center;
            float speed = Math.Min(30f, 1.5f * (float)Math.Exp(to.Length() / 900f));
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.Zero) * speed, 0.05f);
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 6;
            }
            Lighting.AddLight(Projectile.Center, 0.4f, 0.7f, 1f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Explosion des neurones (Berserk).</summary>
    public class NeuronBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 480;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 10;
        }

        public override void AI()
        {
            if (Main.dedServ || Projectile.timeLeft != 9)
                return;
            for (int i = 0; i < 80; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Main.rand.NextVector2Circular(16f, 16f), 0, default, 1.8f).noGravity = true;
        }
    }

    public class HypnosSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedHypnos"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedHypnos");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>
    /// Invocation (page) : la Codebreaker avec l'Auric Quantum Cooling Cell et une Bloody Vein à la place de la Draedon Power
    /// Cell. [choix] Clic droit sur une Codebreaker dans cet état (l'interface de Calamity s'ouvre aussi) ; pas de Draedon
    /// ni de choix d'Exo Mech ; la Bloody Vein reste dans la machine (la Rotting Eyeball de la page n'est pas gérée).
    /// </summary>
    public class HypnosSummon : GlobalTile
    {
        public override void RightClick(int i, int j, int type)
        {
            if (type != ModContent.TileType<CodebreakerTile>() || NPC.AnyNPCs(ModContent.NPCType<XP00Hypnos>()))
                return;
            TECodebreaker te = CalamityUtils.FindTileEntity<TECodebreaker>(i, j, CodebreakerTile.Width, CodebreakerTile.Height, CodebreakerTile.SheetSquare);
            if (te == null || !te.ContainsCoolingCell || !te.ContainsBloodyVein || te.InputtedCellCount <= 0)
                return;
            Player player = Main.LocalPlayer;
            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            int npc = ModContent.NPCType<XP00Hypnos>();
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, npc);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: npc);
        }
    }
}
