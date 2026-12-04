using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Content.NPCs.Xeroc;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// The Unimaginable Deity, Yald'xoroath (superboss Epilogue, addon « Wrath of the God's ») et le Nameless Fish of Light.
// Écrit d'après la page seulement (pas de code d'autres mods). Pas de Taming (superboss).

namespace CalamityFandom.Content.NPCs.Yaldxoroath
{
    /// <summary>
    /// Wiki : The Unimaginable Deity_ Yald_xoroath.txt — 16 000 000 / 25 666 000 / 38 666 000 / 47 666 000 PV, 6,6 % de
    /// DR, immunisé à tout ; contact 380 / 500 / 620, projectiles 120 / 240 / 360, Darklight Burst 320 / 532 / 643,
    /// Archonic Deathray 600 / 700 / 1000, Phantom Rift 666 / 742 / 850, Black Hole 213 / 582 / 698 ; Abyssal Light
    /// (50 %, 1,1 s) sur les projectiles ; mur cosmique à 240 blocs : en sortir donne Total Annihilation, et 20 s dehors
    /// font venir l'œil qui tue (« YOU CANNOT ESCAPE »). Phase 1 : vol avec des salves de blacklight bolts (parfois à tête
    /// chercheuse) ; trois téléportations puis formes géométriques qui se brisent ; trou blanc qui tourne autour du joueur
    /// puis percute un trou noir (explosion de pulsar) ; 4 murs de lumière ; trou noir lent qui lance des Slithering Bolts.
    /// Phase 2 (70 %) : vol rapide avec planète qui éclate et Distorted Spheres ; grand trou blanc dont les bolts tournent
    /// autour du joueur puis convergent ; 4 éclats de lumière devant et derrière le joueur, 6 fois ; cube qui éclate et
    /// dont les morceaux tournent puis s'écrasent ; lame du jugement (3 entailles de 3 blocs qui restent 2 s, bolts, puis
    /// 3 éclats). Phase 3 (40 %, message) : sphères qui éclatent en 6 spirales ; téléportations et pluie de projectiles
    /// puis trou blanc qui explose en 3 s ; Archonic Deathray de 5 s qui suit le joueur ; 5 Slithering Bolts au lieu de 3 ;
    /// attaques de la phase 2 plus rapides. 10 % : Archonic Deathray plus rapide avec bolts et sphères. Vaincu : il
    /// clignote 4 s puis explose, aurore arc-en-ciel. Ciel qui change à chaque phase. Répliques de la page.
    /// [choix] Voir docs/decisions.md, « Yald'xoroath » (chiffres des attaques, parade, ciel, butin sans page).
    /// </summary>
    [AutoloadBossHead]
    public class Yaldxoroath : ModNPC
    {
        public enum A { Fly, Shapes, Pulsar, Walls, BlackHole, Planet, WhiteHole, Bursts, Cube, Blade, Spirals, BulletHell, Deathray, Final, Dying }

        public A Attack { get => (A)(int)NPC.ai[0]; set => NPC.ai[0] = (int)value; }
        private ref float Timer => ref NPC.ai[1];
        private ref float Step => ref NPC.ai[2];
        private ref float Misc => ref NPC.ai[3];
        public Vector2 Arena;
        private A after = A.Shapes;
        private int quotes;
        private readonly List<A> bag = new();

        public const float WallRadius = 240 * 16f;

        public static int Contact => Dv.Dv(380, 500, 620, 620);
        public static int Bolt => Dv.ProjDamage(120, 240, 360, 360);
        public static int Burst => Dv.ProjDamage(320, 532, 643, 643);
        public static int Ray => Dv.ProjDamage(600, 700, 1000, 1000);
        public static int Rift => Dv.ProjDamage(666, 742, 850, 850);
        public static int Hole => Dv.ProjDamage(213, 582, 698, 698);

        public int Phase => NPC.life > NPC.lifeMax * 0.7f ? 1 : NPC.life > NPC.lifeMax * 0.4f ? 2 : 3;
        private float Speedup => Phase == 3 ? 0.7f : 1f;
        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.MPAllowedEnemies[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 200;
            NPC.height = 260;
            NPC.lifeMax = 16000000;
            NPC.damage = 380;
            NPC.defense = 100;
            NPC.knockBackResist = 0f;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.npcSlots = 50f;
            NPC.value = Item.buyPrice(platinum: 100, gold: 50, silver: 90, copper: 10);
            NPC.HitSound = SoundID.NPCHit54;
            NPC.DeathSound = SoundID.NPCDeath59;
            NPC.Calamity().DR = 0.066f;
            NPC.netAlways = true;
            Music = MusicID.LunarBoss;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(16000000, 25666000, 38666000, 47666000);
            NPC.damage = Contact;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow });

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(Arena);
            writer.Write((byte)after);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Arena = reader.ReadVector2();
            after = (A)reader.ReadByte();
        }

        private static void Say(string key, Color? color = null)
        {
            Color c = color ?? new Color(235, 235, 255);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.Yaldxoroath." + key), c);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.NPCs.Yaldxoroath." + key), c);
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player p = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
            Arena = p.Center;
            Attack = A.Fly;
            after = A.Shapes;
            if (Server)
                Say(YaldSystem.KilledSomeone ? "QuoteAgain" : "QuoteSpawn");
            YaldSystem.KilledSomeone = false;
            SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.8f }, NPC.Center);
            NPC.netUpdate = true;
        }

        // ------------------------------------------------------------------ IA

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player p = Target;
            if (Attack != A.Dying && (p.dead || !p.active))
            {
                NPC.velocity.Y -= 0.6f;
                NPC.Opacity = Math.Max(0f, NPC.Opacity - 0.02f);
                NPC.EncourageDespawn(10);
                return;
            }
            Lighting.AddLight(NPC.Center, 1f, 1f, 1f);
            if (Server)
                Quotes();
            Timer++;
            switch (Attack)
            {
                case A.Fly: Fly(p); break;
                case A.Shapes: Shapes(p); break;
                case A.Pulsar: Pulsar(p); break;
                case A.Walls: Walls(p); break;
                case A.BlackHole: BlackHoleAttack(p); break;
                case A.Planet: Planet(p); break;
                case A.WhiteHole: WhiteHoleAttack(p); break;
                case A.Bursts: Bursts(p); break;
                case A.Cube: CubeAttack(p); break;
                case A.Blade: Blade(p); break;
                case A.Spirals: Spirals(p); break;
                case A.BulletHell: BulletHell(p); break;
                case A.Deathray: DeathrayAttack(p, false); break;
                case A.Final: DeathrayAttack(p, true); break;
                case A.Dying: Dying(); break;
            }
        }

        /// <summary>Répliques aux seuils de la page (98, 92, 85, 81, 77 %) et message de la phase 3.</summary>
        private void Quotes()
        {
            float r = NPC.life / (float)NPC.lifeMax;
            (float at, string key)[] list = { (0.98f, "Quote98"), (0.92f, "Quote92"), (0.85f, "Quote85"), (0.81f, "Quote81"), (0.77f, "Quote77"), (0.4f, "Phase3") };
            for (int i = 0; i < list.Length; i++)
                if ((quotes & (1 << i)) == 0 && r <= list[i].at)
                {
                    quotes |= 1 << i;
                    Say(list[i].key, i == 5 ? new Color(120, 170, 255) : null);
                    if (i == 4 && Attack == A.Fly)
                        after = A.BlackHole; // « before summoning a black hole »
                }
        }

        private void Go(A attack)
        {
            Attack = attack;
            Timer = 0f;
            Step = 0f;
            Misc = 0f;
            NPC.Opacity = 1f;
            NPC.netUpdate = true;
        }

        /// <summary>Vol de transition (salves de bolts) puis l'attaque suivante, au hasard dans la phase sans répétition.</summary>
        private void Done()
        {
            if (!Server)
                return;
            if (NPC.life <= NPC.lifeMax * 0.1f)
            {
                after = A.Final;
                Go(A.Fly);
                return;
            }
            if (bag.Count == 0)
            {
                switch (Phase)
                {
                    case 1: bag.AddRange(new[] { A.Shapes, A.Pulsar, A.Walls, A.BlackHole }); break;
                    case 2: bag.AddRange(new[] { A.Planet, A.WhiteHole, A.Bursts, A.Cube, A.Blade }); break;
                    default:
                        bag.AddRange(new[] { A.Spirals, A.BulletHell, A.Deathray, A.BlackHole });
                        A[] p2 = { A.Planet, A.WhiteHole, A.Bursts, A.Cube, A.Blade };
                        bag.Add(p2[Main.rand.Next(p2.Length)]);
                        bag.Add(p2[Main.rand.Next(p2.Length)]);
                        break;
                }
            }
            int i = Main.rand.Next(bag.Count);
            after = bag[i];
            bag.RemoveAt(i);
            Go(A.Fly);
        }

        private void Hover(Player p, float speed, float distance = 480f)
        {
            Vector2 goal = p.Center + (NPC.Center - p.Center).SafeNormalize(-Vector2.UnitY) * distance + new Vector2(0f, -120f);
            Vector2 want = (goal - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(goal) / 6f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.1f);
        }

        private void Fly(Player p)
        {
            Hover(p, 18f);
            if (Timer % 20 == 0 && Server)
            {
                bool homing = Main.rand.NextBool(3);
                for (int i = -1; i <= 1; i++)
                    Shoot<BlacklightBolt>(NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedBy(i * 0.25f) * 11f, Bolt, homing ? 1f : 0f, Main.rand.Next(2));
            }
            if (Timer >= 70 * Speedup && Server)
            {
                if (bag.Count == 0 && after == A.Fly)
                    Done();
                Go(after == A.Fly ? A.Shapes : after);
            }
        }

        private int Shoot<T>(Vector2 at, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) where T : ModProjectile =>
            Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<T>(), damage, 0f, Main.myPlayer, ai0, ai1, ai2);

        private void Teleport(Vector2 to)
        {
            for (int i = 0; i < 30 && !Main.dedServ; i++)
                Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(100f, 130f), DustID.WhiteTorch, Main.rand.NextVector2Circular(6f, 6f), 0, default, 2f).noGravity = true;
            NPC.Center = to;
            NPC.velocity = Vector2.Zero;
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            NPC.netUpdate = true;
        }

        // Phase 1 ------------------------------------------------------------

        // Trois téléportations autour du joueur, il disparaît, puis une forme (carré, triangle ou cercle) qui se brise
        private void Shapes(Player p)
        {
            if (Step < 3)
            {
                NPC.velocity *= 0.9f;
                if (Timer >= 30 * Speedup)
                {
                    if (Server)
                        Teleport(p.Center + Main.rand.NextVector2Unit() * 420f);
                    Step++;
                    Timer = 0;
                }
                return;
            }
            if (Step == 3)
            {
                NPC.Opacity = Math.Max(0f, NPC.Opacity - 0.08f);
                if (Timer == 20 && Server)
                {
                    int shape = Main.rand.Next(3);
                    foreach (Vector2 point in ShapePoints(shape, 360f, 24))
                        Shoot<BlacklightBolt>(p.Center + point, Vector2.Zero, Bolt, 3f, Main.rand.Next(2), 50f);
                    SoundEngine.PlaySound(SoundID.Item29, p.Center);
                }
                if (Timer >= 110)
                {
                    Step = 4;
                    Timer = 0;
                    if (Server)
                        Teleport(p.Center + new Vector2(0f, -480f));
                }
                return;
            }
            NPC.Opacity = Math.Min(1f, NPC.Opacity + 0.08f);
            if (Timer >= 20)
                Done();
        }

        /// <summary>Points d'une forme centrée : 0 carré, 1 triangle, 2 cercle.</summary>
        public static IEnumerable<Vector2> ShapePoints(int shape, float size, int count)
        {
            if (shape == 2)
            {
                for (int i = 0; i < count; i++)
                    yield return Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count) * size;
                yield break;
            }
            int sides = shape == 0 ? 4 : 3;
            float rot = Main.rand.NextFloat(MathHelper.TwoPi);
            int perSide = count / sides;
            for (int s = 0; s < sides; s++)
            {
                Vector2 a = Vector2.UnitX.RotatedBy(rot + MathHelper.TwoPi * s / sides) * size;
                Vector2 b = Vector2.UnitX.RotatedBy(rot + MathHelper.TwoPi * (s + 1) / sides) * size;
                for (int i = 0; i < perSide; i++)
                    yield return Vector2.Lerp(a, b, i / (float)perSide);
            }
        }

        // Immobile : un trou blanc tourne autour du joueur puis percute un trou noir -> explosion de pulsar
        private void Pulsar(Player p)
        {
            NPC.velocity *= 0.9f;
            if (Timer == 20 && Server)
            {
                Vector2 black = p.Center + Main.rand.NextVector2Unit() * 300f;
                int bh = Shoot<YaldBlackHole>(black, Vector2.Zero, Hole, 0f, 240f);
                Shoot<YaldWhiteHole>(p.Center + new Vector2(420f, 0f), Vector2.Zero, Hole, p.whoAmI, bh, 0f);
                SoundEngine.PlaySound(SoundID.Item117, NPC.Center);
            }
            if (Timer >= 280 * Speedup)
                Done();
        }

        // Quatre murs de lumière
        private void Walls(Player p)
        {
            Hover(p, 10f);
            if (Timer == 20 && Server)
            {
                float rot = Main.rand.NextFloat(MathHelper.Pi);
                for (int i = 0; i < 4; i++)
                {
                    Vector2 offset = (rot + MathHelper.PiOver2).ToRotationVector2() * (i - 1.5f) * 220f;
                    Shoot<LightLine>(p.Center + offset, rot.ToRotationVector2(), Burst, 3000f, 50f, 18f);
                }
            }
            if (Timer >= 110 * Speedup)
                Done();
        }

        // Trou noir lent qui lance des Slithering Bolts en ligne droite ; il le suit
        private void BlackHoleAttack(Player p)
        {
            if (Timer == 1 && Server)
            {
                Misc = Shoot<YaldBlackHole>(NPC.Center + NPC.SafeDirectionTo(p.Center) * 160f, NPC.SafeDirectionTo(p.Center) * 2.5f, Hole, Phase == 3 ? 5f : 3f, 300f);
                SoundEngine.PlaySound(SoundID.Item117, NPC.Center);
            }
            Projectile hole = Main.projectile[(int)Misc];
            if (hole.active && hole.type == ModContent.ProjectileType<YaldBlackHole>())
                NPC.velocity = Vector2.Lerp(NPC.velocity, (hole.Center - hole.velocity.SafeNormalize(Vector2.UnitY) * 260f - NPC.Center) * 0.08f, 0.2f);
            else
                NPC.velocity *= 0.9f;
            if (Timer >= 320)
                Done();
        }

        // Phase 2 ------------------------------------------------------------

        // Vol très rapide ; planète qui éclate en blacklight blasts ; Distorted Spheres qui explosent
        private void Planet(Player p)
        {
            Hover(p, 30f, 560f);
            if (Timer == 20 && Server)
                Shoot<DarkPlanet>(NPC.Center, NPC.SafeDirectionTo(p.Center) * 3f, Burst, 24f, 150f);
            if (Timer % (int)(45 * Speedup) == 0 && Server)
                Shoot<DistortedSphere>(NPC.Center, NPC.SafeDirectionTo(p.Center) * 8f, Bolt, 8f, 70f);
            if (Timer >= 240 * Speedup)
                Done();
        }

        // Grand trou blanc : des bolts tournent autour du joueur puis convergent en un éclair ; un trou noir de temps en temps
        private void WhiteHoleAttack(Player p)
        {
            NPC.velocity *= 0.92f;
            if (Timer == 20 && Server)
            {
                Shoot<YaldWhiteHole>(p.Center + new Vector2(0f, -360f), Vector2.Zero, Burst, -1f, -1f, 1f);
                for (int i = 0; i < 12; i++)
                    Shoot<BlacklightBolt>(p.Center + Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 12f) * 380f, Vector2.Zero, Bolt, 4f, i % 2, p.whoAmI);
                if (Main.rand.NextBool(2))
                    Shoot<YaldBlackHole>(p.Center + new Vector2(Main.rand.NextBool() ? -900f : 900f, -360f), Vector2.Zero, Hole, 0f, 200f, 1f);
                SoundEngine.PlaySound(SoundID.Item117 with { Pitch = -0.4f }, p.Center);
            }
            if (Timer >= 230 * Speedup)
                Done();
        }

        // 4 éclats de lumière depuis la direction où va le joueur et l'opposée, 6 fois
        private void Bursts(Player p)
        {
            Hover(p, 12f);
            int every = (int)(40 * Speedup);
            if (Timer % every == 0 && Step < 6 && Server)
            {
                Vector2 dir = p.velocity.LengthSquared() > 4f ? p.velocity.SafeNormalize(Vector2.UnitX) : Main.rand.NextVector2Unit();
                for (int side = -1; side <= 1; side += 2)
                    for (int i = 0; i < 2; i++)
                    {
                        Vector2 start = p.Center + dir * side * 700f + dir.RotatedBy(MathHelper.PiOver2) * (i - 0.5f) * 90f;
                        Shoot<LightBurst>(start, -dir * side * 14f, Burst, 52f);
                    }
                Step++;
            }
            if (Step >= 6 && Timer >= every * 6 + 60)
                Done();
        }

        // Il disparaît ; cube qui se fend et explose, ses morceaux tournent autour du joueur puis s'écrasent en éclats
        private void CubeAttack(Player p)
        {
            NPC.Opacity = Timer < 160 ? Math.Max(0f, NPC.Opacity - 0.06f) : Math.Min(1f, NPC.Opacity + 0.06f);
            NPC.velocity *= 0.9f;
            if (Timer == 20 && Server)
                Shoot<LightCube>(p.Center + new Vector2(0f, -260f), Vector2.Zero, Burst, p.whoAmI, 70f);
            if (Timer == 150 && Server)
                Teleport(p.Center + new Vector2(0f, -520f));
            if (Timer >= 200 * Speedup + 20)
                Done();
        }

        // Lame du jugement : 3 entailles (Phantom Rift) qui restent 2 s et lancent des bolts, puis 3 éclats de lumière
        private void Blade(Player p)
        {
            Hover(p, 8f, 420f);
            int every = (int)(45 * Speedup);
            if (Timer % every == 0 && Step < 3 && Server)
            {
                float rot = Main.rand.NextFloat(MathHelper.Pi);
                Shoot<RealityRift>(p.Center, rot.ToRotationVector2(), Rift, 1400f, 30f, 120f);
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.5f }, p.Center);
                Step++;
            }
            if (Step == 3 && Timer == every * 3 + 60 && Server)
            {
                Teleport(p.Center + Main.rand.NextVector2Unit() * 520f);
                for (int i = 0; i < 3; i++)
                {
                    float rot = MathHelper.Pi * i / 3f;
                    Shoot<LightLine>(p.Center, rot.ToRotationVector2(), Burst, 3000f, 45f, 18f);
                }
            }
            if (Timer >= every * 3 + 140)
                Done();
        }

        // Phase 3 ------------------------------------------------------------

        // Distorted Spheres fixes qui éclatent en 6 spirales de lumière
        private void Spirals(Player p)
        {
            Hover(p, 10f);
            if (Timer % (int)(50 * Speedup) == 10 && Timer < 200 && Server)
                Shoot<DistortedSphere>(p.Center + Main.rand.NextVector2Circular(420f, 300f), Vector2.Zero, Bolt, 6f, 60f, 0.03f);
            if (Timer >= 260)
                Done();
        }

        // Téléportations au hasard avec une pluie de projectiles qui se rejoignent, puis un trou blanc qui explose en 3 s
        private void BulletHell(Player p)
        {
            if (Timer % 40 == 1 && Timer < 200 && Server)
            {
                Teleport(p.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(360f, 560f));
                for (int i = 0; i < 16; i++)
                    Shoot<BlacklightBolt>(NPC.Center, Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 16f) * 6f, Bolt, 2f, i % 2, i % 2 == 0 ? 0.012f : -0.012f);
            }
            if (Timer == 210 && Server)
                Shoot<YaldWhiteHole>(p.Center + Main.rand.NextVector2Circular(200f, 200f), Vector2.Zero, Burst, -1f, -1f, 2f);
            NPC.velocity *= 0.9f;
            if (Timer >= 420)
                Done();
        }

        // Archonic Deathray de 5 s qui suit le joueur ; il se téléporte dans la direction où va le joueur.
        // Finale (10 %) : plus rapide, avec bolts et sphères, en boucle.
        private void DeathrayAttack(Player p, bool final)
        {
            NPC.velocity *= 0.85f;
            if (Timer == 20 && Server)
            {
                Misc = Shoot<ArchonicDeathray>(NPC.Center, NPC.SafeDirectionTo(p.Center), Ray, NPC.whoAmI, final ? 0.03f : 0.018f);
                SoundEngine.PlaySound(SoundID.Zombie104, NPC.Center);
            }
            if (Timer > 20 && Timer % 90 == 0 && Server && p.velocity.LengthSquared() > 9f)
                Teleport(p.Center + p.velocity.SafeNormalize(Vector2.UnitX) * 560f + new Vector2(0f, -100f));
            if (final && Timer % 30 == 0 && Server)
            {
                Shoot<BlacklightBolt>(NPC.Center, Main.rand.NextVector2Unit() * 9f, Bolt, 1f, Main.rand.Next(2));
                if (Timer % 90 == 0)
                    Shoot<DistortedSphere>(NPC.Center, NPC.SafeDirectionTo(p.Center) * 7f, Bolt, 8f, 70f);
            }
            if (Timer >= 20 + ArchonicDeathray.Duration + 30)
            {
                if (final && Server)
                    Go(A.Final);
                else
                    Done();
            }
        }

        // Fin -----------------------------------------------------------------

        public override bool CheckDead()
        {
            if (Attack == A.Dying && Timer > 240)
                return true;
            if (Attack != A.Dying)
            {
                Go(A.Dying);
                foreach (Projectile proj in Main.ActiveProjectiles)
                    if (proj.hostile && proj.ModProjectile is YaldProjectile)
                        proj.Kill();
            }
            NPC.life = 1;
            NPC.dontTakeDamage = true;
            return false;
        }

        // Clignote 4 s puis explose dans une lumière de toutes les couleurs
        private void Dying()
        {
            NPC.velocity *= 0.9f;
            NPC.Opacity = Timer % 10 < 5 ? 1f : 0.3f;
            if (!Main.dedServ && Timer % 4 == 0)
                Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(120f, 150f), DustID.RainbowMk2, Main.rand.NextVector2Circular(4f, 4f), 0,
                    Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.7f), 1.6f).noGravity = true;
            if (Timer > 240 && Server)
            {
                NPC.dontTakeDamage = false;
                NPC.life = 0;
                NPC.HitEffect();
                NPC.checkDead();
                NPC.netUpdate = true;
            }
        }

        public override void OnKill()
        {
            YaldSystem.Defeated();
            for (int i = 0; i < 120 && !Main.dedServ; i++)
                Dust.NewDustPerfect(NPC.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(18f, 18f), 0, Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.7f), 2.4f).noGravity = true;
            SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
        }

        public override void BossLoot(ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.OmegaHealingPotion>();

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => NPC.Opacity > 0.9f && Attack != A.Dying;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 at = NPC.Center - screenPos + new Vector2(0f, (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) * 6f);
            Color glow = Color.White * NPC.Opacity * 0.25f;
            glow.A = 0;
            for (int i = 0; i < 4; i++)
                spriteBatch.Draw(tex, at + (MathHelper.PiOver2 * i + Main.GlobalTimeWrappedHourly).ToRotationVector2() * 6f, null, glow, 0f, tex.Size() / 2f, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(tex, at, null, Color.White * NPC.Opacity, 0f, tex.Size() / 2f, 1f, SpriteEffects.None, 0f);
            return false;
        }

        public static bool Any(out NPC boss)
        {
            foreach (NPC n in Main.ActiveNPCs)
                if (n.ModNPC is Yaldxoroath)
                {
                    boss = n;
                    return true;
                }
            boss = null;
            return false;
        }
    }

    // ---------------------------------------------------------------------- Projectiles

    /// <summary>Base : Abyssal Light (50 %, 1,1 s) sur le joueur touché.</summary>
    public abstract class YaldProjectile : ModProjectile
    {
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Main.rand.NextBool())
                target.AddBuff(ModContent.BuffType<AbyssalLight>(), 66);
        }

        protected static void Glow(Texture2D tex, Vector2 at, Color color, float rotation, float scale, Rectangle? frame = null)
        {
            Vector2 origin = frame.HasValue ? frame.Value.Size() / 2f : tex.Size() / 2f;
            Main.EntitySpriteDraw(tex, at - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None);
        }

        protected static void Line(Vector2 start, float rotation, float length, float width, Color color)
        {
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, start - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, rotation,
                new Vector2(0f, 0.5f), new Vector2(length, width), SpriteEffects.None);
        }
    }

    /// <summary>
    /// Blacklight bolt : ai[0] = mode (0 droit, 1 tête chercheuse un moment, 2 droit qui tourne de ai[2] par image,
    /// 3 immobile ai[2] images puis part vers l'extérieur de sa forme, 4 tourne autour du joueur ai[2] puis converge) ;
    /// ai[1] = 0 blanc, 1 noir.
    /// </summary>
    public class BlacklightBolt : YaldProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PhantasmalBolt;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 360;
        }

        public override void AI()
        {
            switch ((int)Projectile.ai[0])
            {
                case 1:
                    if (Projectile.timeLeft > 300)
                    {
                        Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                        Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * Projectile.velocity.Length(), 0.04f);
                    }
                    break;
                case 2:
                    Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[2]);
                    if (Projectile.velocity.Length() < 12f)
                        Projectile.velocity *= 1.01f;
                    break;
                case 3:
                    if (Projectile.localAI[0] == 0f)
                        Projectile.localAI[1] = Projectile.Center.X;
                    Projectile.localAI[0]++;
                    if (Projectile.localAI[0] == Projectile.ai[2])
                    {
                        Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                        Projectile.velocity = (Projectile.Center - p.Center).SafeNormalize(Vector2.UnitY).RotatedByRandom(0.3) * 8f;
                    }
                    break;
                case 4:
                    {
                        Player p = Main.player[(int)Projectile.ai[2]];
                        Projectile.localAI[0]++;
                        Vector2 rel = Projectile.Center - p.Center;
                        if (Projectile.localAI[0] < 120)
                            Projectile.Center = p.Center + rel.RotatedBy(0.04f);
                        else if (Projectile.localAI[0] == 120)
                            Projectile.velocity = -rel.SafeNormalize(Vector2.UnitY) * 12f;
                        else if (rel.Length() < 20f)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
                                ModContent.ProjectileType<PulsarExplosion>(), Yaldxoroath.Burst, 0f, Main.myPlayer, 160f);
                            Projectile.Kill();
                        }
                        break;
                    }
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override bool CanHitPlayer(Player target) => Projectile.ai[0] != 3 || Projectile.localAI[0] >= Projectile.ai[2] - 10;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Color c = Projectile.ai[1] == 1f ? new Color(20, 20, 30, 255) : new Color(255, 255, 255, 0);
            if (Projectile.ai[1] == 1f)
                Glow(tex, Projectile.Center, new Color(255, 255, 255, 0) * 0.4f, Projectile.rotation, 1.4f);
            Glow(tex, Projectile.Center, c, Projectile.rotation, 1f);
            return false;
        }
    }

    /// <summary>Base des grands orbes (trous, planète, sphères, cube) : texture de sphère teintée, collision ronde.</summary>
    public abstract class YaldOrb : YaldProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PhantasmalSphere;
        protected abstract Color Tint { get; }
        protected virtual float Radius => 40f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Vector2.Distance(Projectile.Center, targetHitbox.ClosestPointInRect(Projectile.Center)) < Radius;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            float scale = Radius * 2f / tex.Width;
            Color halo = Tint * 0.35f;
            halo.A = 0;
            Glow(tex, Projectile.Center, halo, Projectile.rotation, scale * 1.4f);
            Glow(tex, Projectile.Center, Tint, Projectile.rotation, scale);
            return false;
        }

        protected void Ring(int count, float speed, int damage, float spin = 0f)
        {
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count) * speed,
                    ModContent.ProjectileType<BlacklightBolt>(), damage, 0f, Main.myPlayer, spin != 0f ? 2f : 0f, i % 2, spin);
        }
    }

    /// <summary>Trou noir : ai[0] = Slithering Bolts par salve (0 : aucun), ai[1] = durée, ai[2] = 1 : explose s'il touche le trou blanc.</summary>
    public class YaldBlackHole : YaldOrb
    {
        protected override Color Tint => new(10, 10, 15, 255);
        protected override float Radius => 70f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 140;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0)
                Projectile.timeLeft = (int)Projectile.ai[1];
            Projectile.rotation += 0.05f;
            if (Projectile.ai[0] > 0 && Projectile.localAI[0] % 24 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                int n = (int)Projectile.ai[0];
                for (int i = 0; i < n; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
                        Projectile.SafeDirectionTo(p.Center).RotatedBy((i - (n - 1) / 2f) * 0.35f) * 10f, ModContent.ProjectileType<SlitheringBolt>(),
                        Yaldxoroath.Bolt, 0f, Main.myPlayer);
            }
            if (Projectile.ai[2] == 1f)
            {
                // Poussé vers le trou blanc (attaque du grand trou blanc) ; collision = explosion massive
                foreach (Projectile o in Main.ActiveProjectiles)
                    if (o.ModProjectile is YaldWhiteHole)
                    {
                        Projectile.velocity = Projectile.SafeDirectionTo(o.Center) * 5f;
                        if (Projectile.Distance(o.Center) < 90f && Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), o.Center, Vector2.Zero, ModContent.ProjectileType<PulsarExplosion>(),
                                Yaldxoroath.Burst * 2, 0f, Main.myPlayer, 640f);
                            o.Kill();
                            Projectile.Kill();
                        }
                        break;
                    }
            }
            if (!Main.dedServ && Main.rand.NextBool(2))
            {
                Vector2 from = Projectile.Center + Main.rand.NextVector2CircularEdge(160f, 160f);
                Dust.NewDustPerfect(from, DustID.Smoke, (Projectile.Center - from) * 0.05f, 150, Color.Black, 1.5f).noGravity = true;
            }
        }
    }

    /// <summary>
    /// Trou blanc : ai[2] = 0 tourne autour du joueur ai[0] puis fonce sur le trou noir ai[1] (explosion de pulsar) ;
    /// 1 grand trou fixe (phase 2) qui disparaît au bout de 3,5 s ; 2 trou qui explose au bout de 3 s (phase 3).
    /// </summary>
    public class YaldWhiteHole : YaldOrb
    {
        protected override Color Tint => new(255, 255, 255, 0);
        protected override float Radius => Projectile.ai[2] == 1f ? 110f : 60f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 120;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 400;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            Projectile.rotation -= 0.05f;
            Lighting.AddLight(Projectile.Center, 1f, 1f, 1f);
            bool server = Main.netMode != NetmodeID.MultiplayerClient;
            if (Projectile.ai[2] == 0f)
            {
                Player p = Main.player[(int)Projectile.ai[0]];
                Projectile hole = Main.projectile[(int)Projectile.ai[1]];
                if (Projectile.localAI[0] < 180)
                    Projectile.Center = p.Center + (Projectile.Center - p.Center).SafeNormalize(Vector2.UnitX).RotatedBy(0.035f) * 420f;
                else if (hole.active && hole.ModProjectile is YaldBlackHole)
                {
                    Projectile.velocity = Projectile.SafeDirectionTo(hole.Center) * 16f;
                    if (Projectile.Distance(hole.Center) < 40f && server)
                    {
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), hole.Center, Vector2.Zero, ModContent.ProjectileType<PulsarExplosion>(),
                            Yaldxoroath.Burst, 0f, Main.myPlayer, 520f);
                        hole.Kill();
                        Projectile.Kill();
                    }
                }
                else
                    Projectile.Kill();
            }
            else if (Projectile.ai[2] == 1f)
            {
                if (Projectile.localAI[0] > 210)
                    Projectile.Kill();
            }
            else if (Projectile.localAI[0] >= 180 && server)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PulsarExplosion>(),
                    Yaldxoroath.Burst, 0f, Main.myPlayer, 420f);
                Projectile.Kill();
            }
        }
    }

    /// <summary>Explosion (pulsar, éclair) : anneau qui grandit jusqu'à ai[0] pixels en 20 images, télégraphiée 30 images.</summary>
    public class PulsarExplosion : YaldProjectile
    {
        private const int Telegraph = 30;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PhantasmalSphere;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Telegraph + 20;
        }

        private float Progress => Math.Max(0f, (Telegraph + 20 - Projectile.timeLeft - Telegraph) / 20f);

        public override void AI()
        {
            if (Projectile.timeLeft == 20)
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 1f, Pitch = -0.5f }, Projectile.Center);
            Lighting.AddLight(Projectile.Center, 2f, 2f, 2f);
        }

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft <= 20;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Vector2.Distance(Projectile.Center, targetHitbox.ClosestPointInRect(Projectile.Center)) < Projectile.ai[0] * Progress;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            float r = Projectile.timeLeft > 20 ? Projectile.ai[0] : Projectile.ai[0] * Progress;
            Color c = Projectile.timeLeft > 20 ? new Color(255, 255, 255, 0) * 0.15f : new Color(255, 255, 255, 0) * (1f - Progress * 0.6f);
            Glow(tex, Projectile.Center, c, 0f, r * 2f / tex.Width);
            return false;
        }
    }

    /// <summary>Slithering Bolt : trait sombre qui file droit en ondulant.</summary>
    public class SlitheringBolt : YaldProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ShadowBeamHostile;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            Projectile.position += side * (float)Math.Cos(Projectile.localAI[0] * 0.25f) * 2f;
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 0, default, 1.1f).noGravity = true;
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>
    /// Ligne de lumière (murs, éclats de fin) : ai[0] = longueur, ai[1] = télégraphe, ai[2] = durée du coup. Centrée sur
    /// sa position, orientée selon sa vitesse (qui ne la fait pas bouger).
    /// </summary>
    public class LightLine : YaldProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PhantasmalSphere;
        protected Vector2 dir;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
        }

        protected virtual float Width => 40f;
        protected int Age => (int)Projectile.localAI[0];
        protected bool Live => Age >= Projectile.ai[1];

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0)
            {
                dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
                Projectile.velocity = Vector2.Zero;
                Projectile.timeLeft = (int)(Projectile.ai[1] + Projectile.ai[2]);
            }
            if (Age == (int)Projectile.ai[1])
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f }, Projectile.Center);
        }

        public override bool CanHitPlayer(Player target) => Live;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            Vector2 half = dir * Projectile.ai[0] / 2f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - half, Projectile.Center + half, Width, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 half = dir * Projectile.ai[0] / 2f;
            Color c = Live ? new Color(255, 255, 255, 0) : new Color(255, 255, 255, 0) * 0.25f;
            Line(Projectile.Center - half, dir.ToRotation(), Projectile.ai[0], Live ? Width : 3f, c);
            return false;
        }
    }

    /// <summary>Phantom Rift : entaille de la lame du jugement, 3 blocs de large au centre, qui lance des bolts tant qu'elle reste.</summary>
    public class RealityRift : LightLine
    {
        protected override float Width => 48f;

        public override void AI()
        {
            base.AI();
            if (Live && Age % 20 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 along = Main.rand.NextFloat(-0.5f, 0.5f) * Projectile.ai[0] * dir;
                for (int s = -1; s <= 1; s += 2)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + along, dir.RotatedBy(MathHelper.PiOver2 * s) * 7f,
                        ModContent.ProjectileType<BlacklightBolt>(), Yaldxoroath.Bolt, 0f, Main.myPlayer, 0f, s == 1 ? 1 : 0);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 d = dir;
            Vector2 half = d * Projectile.ai[0] / 2f;
            Color c = Live ? new Color(20, 20, 25, 255) : new Color(255, 255, 255, 0) * 0.25f;
            if (Live)
                Line(Projectile.Center - half, d.ToRotation(), Projectile.ai[0], Width + 10f, new Color(255, 255, 255, 0) * 0.7f);
            Line(Projectile.Center - half, d.ToRotation(), Projectile.ai[0], Live ? Width : 3f, c);
            return false;
        }
    }

    /// <summary>Éclat de lumière : file droit et explose après avoir croisé l'autre (ai[0] = images avant d'exploser).</summary>
    public class LightBurst : YaldOrb
    {
        protected override Color Tint => new(255, 255, 255, 0);
        protected override float Radius => 22f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 44;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] >= Projectile.ai[0] + 8 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PulsarExplosion>(),
                    Projectile.damage, 0f, Main.myPlayer, 140f);
                Projectile.Kill();
            }
        }
    }

    /// <summary>Planète sombre à anneau : avance lentement et éclate en ai[0] blacklight blasts au bout de ai[1] images.</summary>
    public class DarkPlanet : YaldOrb
    {
        protected override Color Tint => new(60, 60, 70, 255);
        protected override float Radius => 80f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 160;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Projectile.rotation += 0.02f;
            if (++Projectile.localAI[0] >= Projectile.ai[1])
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Ring((int)Projectile.ai[0], 9f, Projectile.damage);
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color ring = new(255, 255, 255, 0);
            Line(Projectile.Center - new Vector2(130f, 0f).RotatedBy(-0.3f), -0.3f, 260f, 6f, ring * 0.7f);
            return base.PreDraw(ref lightColor);
        }
    }

    /// <summary>Distorted Sphere : éclate en ai[0] bolts au bout de ai[1] images (ai[2] : rotation des bolts, pour les spirales).</summary>
    public class DistortedSphere : YaldOrb
    {
        protected override Color Tint => new(230, 230, 255, 0);
        protected override float Radius => 28f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 56;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Projectile.rotation += 0.1f;
            Projectile.velocity *= 0.98f;
            if (++Projectile.localAI[0] >= Projectile.ai[1])
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Ring((int)Projectile.ai[0], 7f, Projectile.damage, Projectile.ai[2]);
                SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.6f }, Projectile.Center);
                Projectile.Kill();
            }
        }
    }

    /// <summary>Cube lumineux : se fend (ai[1] images), explose en bolts et laisse 4 morceaux qui tournent autour du joueur ai[0].</summary>
    public class LightCube : YaldProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PhantasmalSphere;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 80;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Projectile.rotation += 0.04f;
            if (++Projectile.localAI[0] >= Projectile.ai[1])
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int i = 0; i < 16; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 16f) * 8f,
                            ModContent.ProjectileType<BlacklightBolt>(), Yaldxoroath.Bolt, 0f, Main.myPlayer, 0f, i % 2);
                    for (int i = 0; i < 4; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CubeShard>(),
                            Projectile.damage, 0f, Main.myPlayer, Projectile.ai[0], MathHelper.PiOver2 * i);
                }
                SoundEngine.PlaySound(SoundID.Item27 with { Pitch = -0.5f }, Projectile.Center);
                Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float crack = Projectile.localAI[0] / Math.Max(1f, Projectile.ai[1]);
            Color c = new Color(255, 255, 255, 0) * (0.6f + 0.4f * crack);
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), c, Projectile.rotation,
                new Vector2(0.5f, 0.5f), new Vector2(80f, 80f), SpriteEffects.None);
            if (crack > 0.5f)
                Line(Projectile.Center - new Vector2(40f, 0f).RotatedBy(Projectile.rotation + 0.7f), Projectile.rotation + 0.7f, 80f, 3f, new Color(10, 10, 10, 255));
            return false;
        }
    }

    /// <summary>Morceau du cube : tourne autour du joueur ai[0] (angle ai[1]) 1,5 s, puis s'écrase au centre en éclat de lumière.</summary>
    public class CubeShard : YaldOrb
    {
        protected override Color Tint => new(255, 255, 255, 0);
        protected override float Radius => 18f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 36;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Player p = Main.player[(int)Projectile.ai[0]];
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] < 90)
            {
                Projectile.ai[1] += 0.05f;
                Projectile.Center = p.Center + Projectile.ai[1].ToRotationVector2() * 340f;
                Projectile.localAI[1] = p.Center.X;
                Projectile.velocity = Vector2.Zero;
                return;
            }
            if (Projectile.localAI[0] == 90)
                Projectile.velocity = Projectile.SafeDirectionTo(p.Center) * 16f;
            if (Projectile.localAI[0] >= 90 + 340f / 16f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PulsarExplosion>(),
                    Projectile.damage, 0f, Main.myPlayer, 120f);
                Projectile.Kill();
            }
        }
    }

    /// <summary>Archonic Deathray : rayon depuis le boss (ai[0]) qui suit le joueur (vitesse de rotation ai[1]) pendant 5 s.</summary>
    public class ArchonicDeathray : YaldProjectile
    {
        public const int Duration = 300;
        public const float Length = 3200f;
        private const int Telegraph = 40;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PhantasmalSphere;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Duration + Telegraph;
        }

        private bool Live => Duration + Telegraph - Projectile.timeLeft > Telegraph;

        public override void AI()
        {
            NPC boss = Main.npc[(int)Projectile.ai[0]];
            if (!boss.active || boss.ModNPC is not Yaldxoroath)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = boss.Center;
            Player p = Main.player[boss.target];
            float want = (p.Center - Projectile.Center).ToRotation();
            float now = Projectile.velocity.ToRotation();
            Projectile.velocity = now.AngleTowards(want, Live ? Projectile.ai[1] : 0.08f).ToRotationVector2();
            if (Projectile.timeLeft == Duration)
                SoundEngine.PlaySound(SoundID.Zombie104, Projectile.Center);
        }

        public override bool CanHitPlayer(Player target) => Live;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.velocity * Length, 70f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float rot = Projectile.velocity.ToRotation();
            if (!Live)
            {
                Line(Projectile.Center, rot, Length, 4f, new Color(255, 255, 255, 0) * 0.4f);
                return false;
            }
            float pulse = 1f + 0.1f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 30f);
            Line(Projectile.Center, rot, Length, 90f * pulse, new Color(20, 20, 30, 200));
            Line(Projectile.Center, rot, Length, 60f * pulse, new Color(255, 255, 255, 0));
            Line(Projectile.Center, rot, Length, 24f, new Color(255, 255, 255, 0));
            return false;
        }
    }

    // ---------------------------------------------------------------------- Debuffs

    /// <summary>Total Annihilation : hors du mur cosmique. [choix] 1 000 PV/s, mort annoncée « YOU CANNOT ESCAPE ».</summary>
    public class TotalAnnihilation : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Obstructed;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex) => player.GetModPlayer<YaldPlayer>().Annihilated = true;
    }

    /// <summary>Abyssal Light : « smited by dark light ». [choix] 60 PV/s pendant 1,1 s.</summary>
    public class AbyssalLight : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Darkness;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex) => player.GetModPlayer<YaldPlayer>().Smited = true;
    }

    /// <summary>Mur cosmique (côté joueur), dégâts des debuffs, message de mort.</summary>
    public class YaldPlayer : ModPlayer
    {
        public bool Annihilated, Smited;
        private int outside;

        public override void ResetEffects() => Annihilated = Smited = false;

        public override void UpdateBadLifeRegen()
        {
            if (Annihilated)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;
                Player.lifeRegenTime = 0;
                Player.lifeRegen -= 2000;
            }
            if (Smited)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;
                Player.lifeRegen -= 120;
            }
        }

        public override void PostUpdate()
        {
            if (!Yaldxoroath.Any(out NPC boss) || boss.ModNPC is not Yaldxoroath yald || Player.dead)
            {
                outside = 0;
                return;
            }
            // Mur de poussière cosmique sombre, visible près du joueur
            float dist = Player.Distance(yald.Arena);
            if (!Main.dedServ && Player.whoAmI == Main.myPlayer && Math.Abs(dist - Yaldxoroath.WallRadius) < 1600f)
            {
                float angle = (Player.Center - yald.Arena).ToRotation();
                for (int i = 0; i < 6; i++)
                {
                    Vector2 at = yald.Arena + (angle + Main.rand.NextFloat(-0.35f, 0.35f)).ToRotationVector2() * Yaldxoroath.WallRadius;
                    Dust d = Dust.NewDustPerfect(at, Main.rand.NextBool(4) ? DustID.WhiteTorch : DustID.Smoke, Main.rand.NextVector2Circular(1f, 1f), 120, Color.Black, 2.5f);
                    d.noGravity = true;
                }
            }
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (dist > Yaldxoroath.WallRadius)
            {
                Player.AddBuff(ModContent.BuffType<TotalAnnihilation>(), 2);
                // 20 s dehors : le ciel se fend, l'œil regarde, explosion
                if (++outside >= 20 * 60)
                {
                    SoundEngine.PlaySound(SoundID.Roar with { Pitch = -1f, Volume = 1f }, Player.Center);
                    Player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.NPCs.Yaldxoroath.CannotEscape")), 9999999, 0);
                    outside = 0;
                }
            }
            else
                outside = Math.Max(0, outside - 2);
        }

        public bool EyeComing => outside > 17 * 60;

        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource)
        {
            if (Annihilated)
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.NPCs.Yaldxoroath.CannotEscape"));
            return true;
        }

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            if (Yaldxoroath.Any(out _))
                YaldSystem.KilledSomeone = true;
        }
    }

    // ---------------------------------------------------------------------- Monde

    /// <summary>Victoire, ciel de chaque phase, aurore après la victoire.</summary>
    public class YaldSystem : ModSystem
    {
        public static bool Downed;
        public static bool KilledSomeone;
        public static int Aurora;
        private static int thunder;

        public override void ClearWorld()
        {
            Downed = false;
            KilledSomeone = false;
            Aurora = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["yaldDowned"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("yaldDowned");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();

        public static void Defeated()
        {
            Downed = true;
            Aurora = 60 * 60;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void PostUpdateEverything()
        {
            if (Aurora > 0)
                Aurora--;
            if (Main.dedServ || !Yaldxoroath.Any(out NPC boss) || boss.ModNPC is not Yaldxoroath yald || yald.Phase < 3)
                return;
            // Phase 3 : orage
            if (++thunder >= 300 && Main.rand.NextBool(60))
            {
                thunder = 0;
                SoundEngine.PlaySound(SoundID.Thunder, Main.LocalPlayer.Center);
            }
        }

        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            if (Yaldxoroath.Any(out NPC boss) && boss.ModNPC is Yaldxoroath yald)
            {
                float t = Main.GlobalTimeWrappedHourly;
                Color sky = yald.Phase switch
                {
                    1 => Color.Lerp(new Color(230, 230, 230), new Color(40, 40, 40), 0.5f + 0.5f * (float)Math.Sin(t * 0.8f)),
                    2 => Color.Lerp(new Color(120, 120, 120), new Color(15, 15, 20), 0.5f + 0.5f * (float)Math.Sin(t * 2.5f)),
                    _ => Color.Lerp(new Color(40, 90, 255), new Color(10, 20, 60), 0.5f + 0.5f * (float)Math.Sin(t * 1.5f)),
                };
                if (Main.LocalPlayer.GetModPlayer<YaldPlayer>().EyeComing)
                    sky = new Color(5, 5, 5);
                tileColor = Color.Lerp(tileColor, sky, 0.6f);
                backgroundColor = Color.Lerp(backgroundColor, sky, 0.85f);
            }
            else if (Aurora > 0)
            {
                Color aurora = Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.1f % 1f, 0.8f, 0.6f);
                float k = Math.Min(1f, Aurora / 600f) * 0.5f;
                backgroundColor = Color.Lerp(backgroundColor, aurora, k);
            }
        }
    }

    // ---------------------------------------------------------------------- Invocation

    /// <summary>
    /// Wiki : Nameless Fish of Light.txt — « Right click to bring forth The End » : pêché dans le Hallow souterrain en
    /// Hardmode, invoque Yald'xoroath. Rareté 16, 1 or à la revente, non empilable.
    /// [choix] 1 chance sur 150 par prise dans le Hallow souterrain en Hardmode ; l'appel ne marche qu'après Xeroc (page du
    /// boss ; « Dragon God Zeratros » n'existe pas) et n'est pas consommé sinon.
    /// </summary>
    public class NamelessFishofLight : ModItem
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Yaldxoroath/NamelessFishofLight";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 34;
            Item.maxStack = 1;
            Item.rare = ModContent.RarityType<HotPink>();
            Item.value = Item.sellPrice(gold: 1);
        }

        public override bool CanRightClick() => true;

        private static bool Ready => XerocSystem.Downed && !NPC.AnyNPCs(ModContent.NPCType<Yaldxoroath>());

        public override bool ConsumeItem(Player player) => Ready;

        public override void RightClick(Player player)
        {
            if (!Ready)
            {
                if (player.whoAmI == Main.myPlayer)
                    Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.Yaldxoroath.NotYet"), new Color(200, 200, 220));
                return;
            }
            SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.8f }, player.Center);
            int type = ModContent.NPCType<Yaldxoroath>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
        }
    }

    public class NamelessFishCatch : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (!attempt.inLava && !attempt.inHoney && Main.hardMode && Player.ZoneHallow && (Player.ZoneRockLayerHeight || Player.ZoneDirtLayerHeight)
                && attempt.rolledItemDrop > 0 && Main.rand.NextBool(150))
                itemDrop = ModContent.ItemType<NamelessFishofLight>();
        }
    }
}
