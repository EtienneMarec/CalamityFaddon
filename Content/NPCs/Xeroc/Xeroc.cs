using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityMod;
using CalamityMod.Events;
using CalamityMod.Items.SummonItems;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using CalamityFandom.Common.Config;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// The Fallen Ascended Master, Xeroc (03/12) : superboss de la page. Choix : docs/decisions.md, « Xeroc ».

namespace CalamityFandom.Content.NPCs.Xeroc
{
    /// <summary>
    /// Wiki : The Fallen Ascended Master_ Xeroc.txt — superboss (Godseeker Mode) invoqué par la Terminus la nuit avec un
    /// Chalice dans la barre. Arène : cercle de flammes de 120 cases (en sortir fait très mal), vol infini. Phase 1 : un
    /// Binding Wisp ; ruées, téléportations, coups de Guan Dao et Shadowspec Slashes, puis 25 Angry Spirits (95 % de
    /// réduction des dégâts tant qu'ils vivent). Phase 2 (67 %) : deuxième Wisp ; ruée en croix qui sème des Shadowspec
    /// Bolts, Wisps en orbite, éclairs violets. Phase 3 (33 %) : troisième Wisp, aura ; les Wisps tournent autour du joueur
    /// (22 % : trou noir qui enveloppe Xeroc), puis à 10 % il devient invulnérable, une silhouette qui monte en lançant
    /// des rayons statiques pendant 15 s, et disparaît dans les flammes sous l'œil de Xeroc.
    /// </summary>
    [AutoloadBossHead]
    public class XerocBoss : ModNPC
    {
        // États
        private const int Intro = 0, Charges = 1, Teleports = 2, GuanDao = 3, QuickCharges = 4, Spirits = 5,
            CrossCharge = 10, OrbitCharges = 11, Lightning = 12, Ending = 20;

        private ref float State => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float Counter => ref NPC.ai[2];
        public int Phase => (int)NPC.ai[3];

        private Vector2 arena, dashTarget;
        private readonly List<int> cycle = new();
        private int lastAttack = -1, side = 1, chargeLength;
        private float blackHoleRadius;

        public Vector2 Arena => arena;
        public const float ArenaRadius = 60 * 16f;
        public bool InFinal => State == Ending;
        public bool BlackHole => Phase == 3 && NPC.life < NPC.lifeMax * 0.22f && NPC.life >= NPC.lifeMax * 0.10f && !InFinal;
        public float BlackHoleRadius => blackHoleRadius;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.TrailCacheLength[Type] = 6;
            NPCID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 80;
            NPC.height = 150;
            NPC.lifeMax = 1000000;
            NPC.damage = 380;
            NPC.defense = 100;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit54;
            NPC.DeathSound = SoundID.NPCDeath52;
            NPC.value = Item.buyPrice(60, 40, 75, 45);
            NPC.npcSlots = 20f;
            Music = MusicID.LunarBoss;
            NPC.Calamity().DR = 0.056f;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.XerocBoss.Bestiary"));

        // Vie : 1 / 2 / 3 / 4 millions ; × 1,5 une fois The Devourer of Gods vaincu (page)
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = (int)(Dv.Dv(1000000, 2000000, 3000000, 4000000) * balance * (DownedBossSystem.downedDoG ? 1.5f : 1f));

        public override void OnSpawn(IEntitySource source)
        {
            arena = NPC.Center;
            NPC.dontTakeDamage = true;
            NPC.alpha = 255;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(arena);
            writer.WriteVector2(dashTarget);
            writer.Write(side);
            writer.Write(blackHoleRadius);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            arena = reader.ReadVector2();
            dashTarget = reader.ReadVector2();
            side = reader.ReadInt32();
            blackHoleRadius = reader.ReadSingle();
        }

        private Player Target => Main.player[NPC.target];
        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        private int Contact => Dv.Dv(380, 500, 620, 620);
        private int Proj => Dv.ProjDamage(120, 240, 360, 360);
        private int Slash => Dv.ProjDamage(566, 643, 875, 875);
        private int Shockwave => Dv.ProjDamage(600, 700, 800, 800);
        private int Deathray => Dv.ProjDamage(600, 700, 1000, 1000);
        private bool Strong => Phase >= 2;

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead)
            {
                NPC.TargetClosest(false);
                if (!Target.active || Target.dead)
                {
                    NPC.velocity.Y -= 0.6f;
                    if (NPC.timeLeft > 120)
                        NPC.timeLeft = 120;
                    return;
                }
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.8f, 0.7f, 0.4f);

            // Phases : un Binding Wisp de plus à 67 % et à 33 %
            if (Server)
            {
                int wanted = NPC.life < NPC.lifeMax * 0.33f ? 3 : NPC.life < NPC.lifeMax * 0.67f ? 2 : 1;
                if (State != Intro && Phase < wanted)
                {
                    NPC.ai[3] = wanted;
                    SummonWisp(wanted - 1);
                    cycle.Clear();
                    if (wanted == 2)
                        StartAttack(CrossCharge);
                    NPC.netUpdate = true;
                }
                if (NPC.life <= NPC.lifeMax * 0.10f && State != Ending && State != Intro)
                    StartAttack(Ending);
            }

            // Réduction des dégâts : 95 % tant que des Angry Spirits vivent
            NPC.Calamity().DR = NPC.AnyNPCs(ModContent.NPCType<AngrySpirit>()) ? 0.95f : 0.056f;
            NPC.damage = State is Intro or Ending ? 0 : Contact;

            // Aura de la phase 3 : flammes multicolores qui grossissent quand la vie baisse
            if (Phase >= 3 && !Main.dedServ)
            {
                float intensity = 1f - NPC.life / (NPC.lifeMax * 0.33f);
                for (int k = 0; k < 1 + (int)(intensity * 4); k++)
                {
                    Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.RainbowMk2, 0f, -2f, 0,
                        Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 1.2f + intensity);
                    d.noGravity = true;
                }
            }

            switch ((int)State)
            {
                case Intro: DoIntro(); break;
                case Charges: DoCharges(6, Strong ? 45 : 60, Strong ? 44f : 36f, true); break;
                case QuickCharges: DoQuickCharges(); break;
                case Teleports: DoTeleports(); break;
                case GuanDao: DoGuanDao(); break;
                case Spirits: DoSpirits(); break;
                case CrossCharge: DoCrossCharge(); break;
                case OrbitCharges: DoOrbitCharges(); break;
                case Lightning: DoLightning(); break;
                case Ending: DoEnding(); break;
            }
            if (BlackHole)
                DoBlackHole();
            NPC.spriteDirection = NPC.direction = Target.Center.X > NPC.Center.X ? 1 : -1;
        }

        // ------------------------------------------------------------------ Déroulé

        private void StartAttack(int attack)
        {
            State = attack;
            Timer = 0;
            Counter = 0;
            lastAttack = attack;
            NPC.netUpdate = true;
        }

        private void NextAttack()
        {
            if (!Server)
                return;
            if (cycle.Count == 0)
                BuildCycle();
            int next = cycle[0];
            cycle.RemoveAt(0);
            StartAttack(next);
        }

        /// <summary>
        /// Phase 1 : les quatre attaques dans un ordre au hasard (les ruées rapides parfois deux fois), jamais deux fois de
        /// suite, puis les Angry Spirits. Phases 2-3 : ruée en croix d'abord (au passage en phase 2), puis cinq attaques au
        /// hasard parmi celles de la phase 2 et les versions renforcées de la phase 1.
        /// </summary>
        private void BuildCycle()
        {
            var pool = Phase == 1
                ? new List<int> { Charges, Teleports, GuanDao, QuickCharges }
                : new List<int> { OrbitCharges, Lightning, Charges, Teleports, GuanDao, QuickCharges, CrossCharge };
            int count = Phase == 1 ? 4 + (Main.rand.NextBool() ? 1 : 0) : 5;
            int prev = lastAttack;
            for (int i = 0; i < count; i++)
            {
                var options = pool.Where(a => a != prev && (Phase > 1 || a == QuickCharges || !cycle.Contains(a))).ToList();
                int pick = Main.rand.Next(options);
                cycle.Add(pick);
                prev = pick;
            }
            if (Phase == 1)
                cycle.Add(Spirits);
        }

        private void DoIntro()
        {
            Timer++;
            NPC.velocity *= 0.9f;
            // Brume qui se dissipe (2 s), main levée et Guan Dao qui apparaît (1 s), puis une seconde d'attente
            if (Timer < 120)
            {
                NPC.alpha = (int)MathHelper.Lerp(255, 0, Timer / 120f);
                if (!Main.dedServ)
                    for (int k = 0; k < 6; k++)
                    {
                        Dust d = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(160f, 160f), DustID.Smoke,
                            Main.rand.NextVector2Circular(1.5f, 1.5f), 120, new Color(200, 190, 230), 2.5f);
                        d.noGravity = true;
                    }
            }
            if (Timer == 120 && !Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
                for (int k = 0; k < 50; k++)
                    Dust.NewDustPerfect(NPC.Top + new Vector2(NPC.direction * 30f, -40f), DustID.GoldFlame, Main.rand.NextVector2Circular(8f, 8f), 0, default, 2f).noGravity = true;
                if (Main.netMode != NetmodeID.Server)
                    Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.XerocBoss.Quote"), new Color(255, 220, 120));
            }
            if (Timer >= 240 && Server)
            {
                NPC.dontTakeDamage = false;
                NPC.ai[3] = 1;
                SummonWisp(0);
                NextAttack();
            }
        }

        /// <summary>Ruées vers le joueur : élan, ruée, freinage. Le Wisp fait une onde de choc (100 cases) après chacune.</summary>
        private void DoCharges(int total, int period, float speed, bool shockwave)
        {
            int t = (int)Timer % period;
            if (t < period / 3)
            {
                NPC.velocity *= 0.9f;
                if (t == 0)
                    dashTarget = Target.Center + Target.velocity * 10f;
            }
            else if (t == period / 3)
            {
                NPC.velocity = NPC.SafeDirectionTo(dashTarget) * speed;
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
            }
            else if (t > period * 2 / 3)
                NPC.velocity *= 0.85f;
            if (t == period - 1)
            {
                Counter++;
                if (shockwave && Server)
                    foreach (NPC w in Led())
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), w.Center, Vector2.Zero, ModContent.ProjectileType<XerocShockwave>(), Shockwave, 0f, Main.myPlayer);
            }
            Timer++;
            HoverWisps(NPC.Center, 140f);
            if (Counter >= total)
                NextAttack();
        }

        /// <summary>Immobile un moment, puis six ruées très rapides à la suite.</summary>
        private void DoQuickCharges()
        {
            if (Timer < 50)
            {
                NPC.velocity *= 0.85f;
                Timer++;
                HoverWisps(NPC.Center, 140f);
                return;
            }
            int period = Strong ? 24 : 30;
            int t = ((int)Timer - 50) % period;
            if (t == 0)
            {
                NPC.velocity = NPC.SafeDirectionTo(Target.Center + Target.velocity * 6f) * (Strong ? 42f : 36f);
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
            }
            else if (t > period / 2)
                NPC.velocity *= 0.8f;
            if (t == period - 1)
                Counter++;
            Timer++;
            HoverWisps(NPC.Center, 140f);
            if (Counter >= 6)
                NextAttack();
        }

        /// <summary>Une à trois téléportations autour du joueur (nuages de fumée), puis une ruée de 20, 40 ou 60 cases.</summary>
        private void DoTeleports()
        {
            if (Counter == 0 && Timer == 0)
            {
                Counter = -Main.rand.Next(1, 4); // téléportations restantes (négatif)
                chargeLength = Main.rand.Next(1, 4) * 20 * 16;
                NPC.netUpdate = true;
            }
            Timer++;
            if (Counter < 0)
            {
                NPC.velocity *= 0.8f;
                if (Timer % (Strong ? 30 : 40) == 0)
                {
                    Smoke(NPC.Center, 90);
                    Vector2 to = Target.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * 420f;
                    NPC.Center = ClampToArena(to);
                    Smoke(NPC.Center, 90);
                    foreach (NPC w in Led())
                        Smoke(w.Center, 90);
                    SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                    Counter++;
                    if (Counter == 0)
                    {
                        Timer = 0;
                        dashTarget = NPC.Center + NPC.SafeDirectionTo(Target.Center) * chargeLength;
                    }
                    NPC.netUpdate = true;
                }
                HoverWisps(NPC.Center, 140f);
                return;
            }
            // Ruée de la longueur choisie
            float speed = Strong ? 40f : 32f;
            if (Timer == 10)
                NPC.velocity = NPC.SafeDirectionTo(dashTarget) * speed;
            if (Timer > 10 && (NPC.Distance(dashTarget) < speed || Timer > 10 + chargeLength / speed + 2))
                NPC.velocity *= 0.8f;
            if (Timer % 6 == 0)
                Smoke(NPC.Center, 90);
            HoverWisps(NPC.Center, 140f);
            if (Timer > 10 + chargeLength / speed + 30)
                NextAttack();
        }

        /// <summary>9 s : Xeroc suit le joueur et frappe de sa Guan Dao (Shadowspec Slash) ; le Wisp, de l'autre côté, tire des éventails de 35°.</summary>
        private void DoGuanDao()
        {
            if (Timer == 0)
                side = Main.rand.NextBool() ? 1 : -1;
            Timer++;
            if (Server && Timer % 150 == 0 && Main.rand.NextBool(3))
            {
                side = -side;
                NPC.netUpdate = true;
            }
            Vector2 spot = Target.Center + new Vector2(side * 340f, -40f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * 0.08f, 0.2f);
            int swing = Strong ? 45 : 60;
            if (Timer % swing == 0 && Server)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(Target.Center) * 14f,
                    ModContent.ProjectileType<ShadowspecSlash>(), Slash, 0f, Main.myPlayer);
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.4f }, NPC.Center);
            }
            var wisps = Led().ToList();
            for (int i = 0; i < wisps.Count; i++)
            {
                Vector2 opposite = Target.Center + new Vector2(-side * 360f, -60f + i * 120f);
                MoveWisp(wisps[i], opposite, 0.1f);
                if (Server && (Timer + i * 15) % 50 == 0)
                    for (int b = -2; b <= 2; b++)
                    {
                        Vector2 v = wisps[i].SafeDirectionTo(Target.Center).RotatedBy(MathHelper.ToRadians(35f / 4f * b)) * 11f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), wisps[i].Center, v, ModContent.ProjectileType<ShadowspecBolt>(),
                            Proj, 0f, Main.myPlayer, Main.rand.NextBool(3) ? 1f : 0f);
                    }
            }
            if (Timer >= 540)
                NextAttack();
        }

        /// <summary>
        /// 25 Angry Spirits à 110 cases, qui se rapprochent et tirent des Shadowspec Bolts rapides ; le Wisp suit le joueur
        /// avec du retard et explose (14 cases) s'il passe à moins de 7 cases. Fin quand les esprits sont tous morts.
        /// </summary>
        private void DoSpirits()
        {
            int spirit = ModContent.NPCType<AngrySpirit>();
            if (Timer == 0 && Server)
                for (int i = 0; i < 25; i++)
                {
                    Vector2 at = NPC.Center + (MathHelper.TwoPi * i / 25f).ToRotationVector2() * 110f * 16f;
                    int s = NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, spirit, 0, NPC.whoAmI, i);
                    if (s < Main.maxNPCs)
                        Main.npc[s].netUpdate = true;
                }
            Timer++;
            Vector2 hover = Target.Center + new Vector2(0f, -320f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (hover - NPC.Center) * 0.04f, 0.1f);
            foreach (NPC w in Led())
            {
                MoveWisp(w, Target.Center, 0.025f);
                if (Server && w.Distance(Target.Center) < 7 * 16f && w.ai[3] <= 0f)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), w.Center, Vector2.Zero, ModContent.ProjectileType<ShadowExplosion>(), Proj, 0f, Main.myPlayer);
                    w.ai[3] = 90f;
                    w.Center = NPC.Center;
                    w.netUpdate = true;
                }
            }
            if (Timer > 60 && !NPC.AnyNPCs(spirit))
                NextAttack();
        }

        /// <summary>
        /// Phase 2, d'abord : à droite du joueur, ruée horizontale de 90 cases qui sème des Shadowspec Bolts verticaux tous
        /// les 6 cases ; les Wisps lancent 3-4 Shadowspec Meteors. Puis la même chose à la verticale.
        /// </summary>
        private void DoCrossCharge()
        {
            bool vertical = Counter == 1;
            if (Timer == 0)
            {
                Smoke(NPC.Center, 90);
                NPC.Center = Target.Center + (vertical ? new Vector2(0f, -720f) : new Vector2(720f, 0f));
                Smoke(NPC.Center, 90);
                NPC.velocity = Vector2.Zero;
                dashTarget = NPC.Center;
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                if (Server)
                {
                    foreach (NPC w in Led())
                    {
                        int meteors = Main.rand.Next(3, 5);
                        for (int m = 0; m < meteors; m++)
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), w.Center,
                                w.SafeDirectionTo(Target.Center).RotatedByRandom(0.4f) * Main.rand.NextFloat(8f, 11f),
                                ModContent.ProjectileType<ShadowspecMeteor>(), Proj, 0f, Main.myPlayer);
                    }
                    NPC.netUpdate = true;
                }
            }
            Timer++;
            float speed = 36f;
            if (Timer == 30)
                NPC.velocity = vertical ? new Vector2(0f, speed) : new Vector2(-speed, 0f);
            if (Timer > 30 && Timer <= 30 + 90 * 16 / speed)
            {
                if (Server && NPC.Distance(dashTarget) >= 6 * 16f)
                {
                    dashTarget = NPC.Center;
                    Vector2 a = vertical ? Vector2.UnitX : Vector2.UnitY;
                    foreach (int s in new[] { -1, 1 })
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, a * s * 9f, ModContent.ProjectileType<ShadowspecBolt>(), Proj, 0f, Main.myPlayer);
                }
            }
            else if (Timer > 30)
                NPC.velocity *= 0.85f;
            HoverWisps(NPC.Center, 160f);
            if (Timer > 30 + 90 * 16 / speed + 30)
            {
                Counter++;
                Timer = 0;
                if (Counter >= 2)
                    NextAttack();
            }
        }

        /// <summary>
        /// Les Wisps tournent autour de Xeroc (un tour en 2 s, ils effacent les projectiles du joueur) ; Xeroc fait 8 ruées
        /// de 30 cases ou 6 ruées de 100 cases, en laissant de la fumée (0,4 s).
        /// </summary>
        private void DoOrbitCharges()
        {
            if (Timer == 0 && Server)
            {
                chargeLength = Main.rand.NextBool() ? 30 : 100;
                NPC.netUpdate = true;
            }
            bool shortOnes = chargeLength == 30;
            int total = shortOnes ? 8 : 6;
            float speed = shortOnes ? 40f : 50f;
            int dash = (int)(chargeLength * 16 / speed);
            int period = dash + (shortOnes ? 12 : 20);
            int t = (int)Timer % period;
            if (t == 0)
            {
                NPC.velocity = NPC.SafeDirectionTo(Target.Center + Target.velocity * 8f) * speed;
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
            }
            else if (t > dash)
                NPC.velocity *= 0.75f;
            if (t < dash && Timer % 3 == 0 && Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<XerocSmoke>(), Proj, 0f, Main.myPlayer, 24f);
            if (t == period - 1)
                Counter++;
            Timer++;
            var wisps = Led().ToList();
            for (int i = 0; i < wisps.Count; i++)
            {
                float angle = Timer / 120f * MathHelper.TwoPi + MathHelper.TwoPi * i / wisps.Count;
                wisps[i].Center = NPC.Center + angle.ToRotationVector2() * 170f;
                wisps[i].damage = Contact;
                // Efface les projectiles du joueur qui passent près d'eux
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.friendly && !p.hostile && p.damage > 0 && !p.minion && p.Distance(wisps[i].Center) < 50f)
                        p.Kill();
            }
            if (Counter >= total)
            {
                foreach (NPC w in wisps)
                    w.damage = 0;
                NextAttack();
            }
        }

        /// <summary>12 s : des marques au-dessus du joueur, puis des éclairs violets ; les Wisps suivent Xeroc et tirent 2-3 bolts toutes les 1,5 s.</summary>
        private void DoLightning()
        {
            Timer++;
            Vector2 hover = Target.Center + new Vector2(side * 380f, -300f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (hover - NPC.Center) * 0.05f, 0.1f);
            if (Server && Timer % 18 == 0)
            {
                Vector2 at = new(Target.Center.X + Main.rand.NextFloat(-640f, 640f) + Target.velocity.X * 20f, Target.Center.Y - 640f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.UnitY, ModContent.ProjectileType<XerocLightning>(), Proj, 0f, Main.myPlayer);
            }
            var wisps = Led().ToList();
            for (int i = 0; i < wisps.Count; i++)
            {
                MoveWisp(wisps[i], NPC.Center + new Vector2((i - (wisps.Count - 1) / 2f) * 120f, -100f), 0.1f);
                if (Server && (Timer + i * 20) % 90 == 0)
                {
                    int n = Main.rand.Next(2, 4);
                    for (int b = 0; b < n; b++)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), wisps[i].Center,
                            wisps[i].SafeDirectionTo(Target.Center).RotatedBy((b - (n - 1) / 2f) * 0.15f) * 12f,
                            ModContent.ProjectileType<ShadowspecBolt>(), Proj, 0f, Main.myPlayer);
                }
            }
            if (Timer >= 720)
                NextAttack();
        }

        /// <summary>
        /// Phase 3 (33 % à 22 %) : les Wisps tournent autour du joueur à 120 cases et tirent ; touchés à 0 PV, ils retournent
        /// auprès de Xeroc. 22 % à 10 % : trou noir autour de Xeroc, plus petit et plus lent quand sa vie baisse.
        /// </summary>
        private void PhaseThreeWisps()
        {
            var wisps = Wisps().ToList();
            for (int i = 0; i < wisps.Count; i++)
            {
                NPC w = wisps[i];
                if (w.ai[2] == 1f)
                {
                    MoveWisp(w, NPC.Center + new Vector2((i - 1) * 90f, -120f), 0.1f);
                    continue;
                }
                float angle = Main.GameUpdateCount / 300f * MathHelper.TwoPi + MathHelper.TwoPi * i / wisps.Count;
                MoveWisp(w, Target.Center + angle.ToRotationVector2() * 60f * 16f, 0.08f);
                if (Server && (Main.GameUpdateCount + i * 13) % 45 == 0)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), w.Center, w.SafeDirectionTo(Target.Center) * 22f,
                        ModContent.ProjectileType<ShadowspecBolt>(), Proj, 0f, Main.myPlayer);
                if (Server && (Main.GameUpdateCount + i * 40) % 150 == 0)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), w.Center, w.SafeDirectionTo(Target.Center) * 16f,
                        ModContent.ProjectileType<ShadowspecMeteor>(), Proj, 0f, Main.myPlayer);
            }
        }

        public override void PostAI()
        {
            if (Phase == 3 && !BlackHole && !InFinal && NPC.life >= NPC.lifeMax * 0.22f)
                PhaseThreeWisps();
        }

        private void DoBlackHole()
        {
            float hp = (NPC.life / (float)NPC.lifeMax - 0.10f) / 0.12f; // 1 à 22 %, 0 à 10 %
            blackHoleRadius = MathHelper.Lerp(120f, 420f, MathHelper.Clamp(hp, 0f, 1f));
            float speed = MathHelper.Lerp(3f, 9f, MathHelper.Clamp(hp, 0f, 1f));
            // Xeroc est pris dans le trou noir, qui va vers le joueur et l'attire
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(Target.Center) * speed, 0.05f);
            foreach (NPC w in Wisps())
                MoveWisp(w, NPC.Center + (Main.GameUpdateCount / 40f + w.ai[1] * 2f).ToRotationVector2() * (blackHoleRadius + 40f), 0.2f);
            foreach (Player p in Main.ActivePlayers)
            {
                if (p.dead)
                    continue;
                float d = p.Distance(NPC.Center);
                if (d < blackHoleRadius * 3f)
                    p.velocity += p.SafeDirectionTo(NPC.Center) * 0.25f;
                if (d < blackHoleRadius && p.whoAmI == Main.myPlayer && p.immuneTime <= 0)
                    p.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), Contact, 0);
            }
            if (!Main.dedServ)
                for (int k = 0; k < 6; k++)
                {
                    Vector2 at = NPC.Center + Main.rand.NextVector2CircularEdge(blackHoleRadius * 1.6f, blackHoleRadius * 1.6f);
                    Dust d = Dust.NewDustPerfect(at, DustID.Shadowflame, (NPC.Center - at) * 0.04f, 0, default, 1.6f);
                    d.noGravity = true;
                }
        }

        /// <summary>10 % : invulnérable, la vie s'écoule en 15 s, silhouette noire qui monte en lançant des rayons statiques de plus en plus gros.</summary>
        private void DoEnding()
        {
            NPC.dontTakeDamage = true;
            Timer++;
            NPC.velocity = new Vector2(0f, -1.2f);
            int start = (int)(NPC.lifeMax * 0.10f);
            NPC.life = Math.Max(1, (int)(start * (1f - Timer / 900f)));
            if (Server && Timer % 60 == 1 && Timer < 900)
            {
                float width = MathHelper.Lerp(30f, 260f, Timer / 900f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.UnitY, ModContent.ProjectileType<StaticDeathray>(), Deathray, 0f, Main.myPlayer, width, NPC.whoAmI);
            }
            foreach (NPC w in Wisps())
                MoveWisp(w, NPC.Center, 0.1f);
            if (Timer == 900 && !Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item119 with { Pitch = -0.5f }, NPC.Center);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0f, -260f), Vector2.Zero, ModContent.ProjectileType<XerocEyeManifest>(), 0, 0f, Main.myPlayer);
            }
            if (Timer > 900 && !Main.dedServ)
                for (int k = 0; k < 10; k++)
                    Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.RainbowMk2, 0f, -4f, 0, Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 2f).noGravity = true;
            if (Timer >= 960 && Server)
            {
                NPC.dontTakeDamage = false;
                foreach (NPC w in Wisps())
                    w.active = false;
                NPC.life = 0;
                NPC.HitEffect();
                NPC.checkDead();
                NPC.netUpdate = true;
            }
        }

        // ------------------------------------------------------------------ Outils

        public IEnumerable<NPC> Wisps()
        {
            int type = ModContent.NPCType<BindingWisp>();
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (n.active && n.type == type && (int)n.ai[0] == NPC.whoAmI)
                    yield return n;
            }
        }

        /// <summary>Wisps que dirigent les attaques : aucun pendant la ronde de la phase 3 (ils tournent autour du joueur).</summary>
        private IEnumerable<NPC> Led() => Phase == 3 && !BlackHole && !InFinal && NPC.life >= NPC.lifeMax * 0.22f ? Enumerable.Empty<NPC>() : Wisps();

        private void SummonWisp(int index)
        {
            if (!Server)
                return;
            int w = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<BindingWisp>(), 0, NPC.whoAmI, index);
            if (w < Main.maxNPCs)
                Main.npc[w].netUpdate = true;
            Smoke(NPC.Center, 60);
        }

        private void HoverWisps(Vector2 around, float distance)
        {
            int i = 0;
            foreach (NPC w in Led())
            {
                MoveWisp(w, around + new Vector2(-NPC.direction * distance, -80f + i * 70f), 0.08f);
                i++;
            }
        }

        private static void MoveWisp(NPC w, Vector2 to, float lerp)
        {
            if (w.ai[3] > 0f)
                w.ai[3]--;
            w.velocity = (to - w.Center) * lerp;
        }

        private Vector2 ClampToArena(Vector2 at)
        {
            Vector2 off = at - arena;
            float max = ArenaRadius - 120f;
            return off.Length() > max ? arena + off.SafeNormalize(Vector2.Zero) * max : at;
        }

        private void Smoke(Vector2 at, int life)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<XerocSmoke>(), Proj, 0f, Main.myPlayer, life);
        }

        public override bool CheckDead()
        {
            if (State == Ending && Timer >= 960)
                return true;
            // Un coup qui passe sous 10 % d'un seul coup : la fin se joue quand même
            NPC.life = 1;
            NPC.dontTakeDamage = true;
            if (State != Ending && Server)
                StartAttack(Ending);
            return false;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // Butin sans page (Guan Dao, Primordial Soul, Ascension, Grand Rock, sac) : docs/OBJETS_CITES.md, section 10
            npcLoot.Add(ItemDropRule.ByCondition(new Conditions.IsExpert(), ModContent.ItemType<InfinityOrb>(), 10));
        }

        public override void OnKill() => XerocSystem.Downed = true;

        public override void BossLoot(ref int potionType) => potionType = ItemID.SuperHealingPotion;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            // L'image regarde vers la gauche ; le corps est à ~64 % de sa largeur
            SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = new(NPC.spriteDirection == 1 ? tex.Width * 0.36f : tex.Width * 0.64f, tex.Height * 0.55f);
            Color color = NPC.GetAlpha(drawColor);
            if (InFinal)
                color = Color.Black * 0.95f;
            if (BlackHole)
                DrawBlackHole(spriteBatch, screenPos);
            for (int i = NPC.oldPos.Length - 1; i > 0 && NPC.velocity.Length() > 12f; i--)
                spriteBatch.Draw(tex, NPC.oldPos[i] + NPC.Size / 2f - screenPos, null, color * (0.3f - i * 0.05f), 0f, origin, 0.5f, fx, 0f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, color, 0f, origin, 0.5f, fx, 0f);
            return false;
        }

        private void DrawBlackHole(SpriteBatch sb, Vector2 screenPos)
        {
            Texture2D circle = TextureAssets.Extra[ExtrasID.ThePerfectGlow].Value;
            float s = blackHoleRadius * 2.4f / circle.Width;
            sb.Draw(circle, NPC.Center - screenPos, null, new Color(120, 40, 200, 0) * 0.8f, Main.GlobalTimeWrappedHourly, circle.Size() / 2f, s * 1.3f, SpriteEffects.None, 0f);
            sb.Draw(circle, NPC.Center - screenPos, null, Color.Black, 0f, circle.Size() / 2f, s, SpriteEffects.None, 0f);
        }
    }

    // ------------------------------------------------------------------ Sbires

    /// <summary>
    /// Binding Wisp : lanterne qui suit Xeroc et que Xeroc dirige (ai[0] = Xeroc, ai[1] = rang). Invulnérable, sauf en
    /// phase 3 quand les Wisps tournent autour du joueur : à 0 PV, il retourne auprès de Xeroc (ai[2] = 1).
    /// </summary>
    public class BindingWisp : ModNPC
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 44;
            NPC.lifeMax = 100000;
            NPC.damage = 0;
            NPC.defense = 80;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.netAlways = true;
            NPC.npcSlots = 0f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = (int)(Dv.Dv(100000, 150000, 200000, 250000) * balance);

        public override void AI()
        {
            NPC boss = Main.npc[(int)NPC.ai[0]];
            if (!boss.active || boss.ModNPC is not XerocBoss x)
            {
                NPC.active = false;
                return;
            }
            // Vulnérable seulement pendant la ronde de la phase 3
            NPC.dontTakeDamage = !(x.Phase == 3 && !x.BlackHole && !x.InFinal && NPC.ai[2] == 0f);
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.6f, 0.2f, 0.8f);
            if (!Main.dedServ && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, 0f, -1f, 0, default, 1.3f);
                d.noGravity = true;
            }
        }

        public override bool CheckDead()
        {
            // Ne meurt pas : retourne auprès de Xeroc
            NPC.life = 1;
            NPC.ai[2] = 1f;
            NPC.dontTakeDamage = true;
            NPC.netUpdate = true;
            return false;
        }

        public override bool CheckActive() => false;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            // Lanterne dorée (comme celle de l'image de Xeroc) dans un tourbillon violet
            Texture2D glow = TextureAssets.Extra[ExtrasID.ThePerfectGlow].Value;
            float pulse = 1f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 5f + NPC.whoAmI) * 0.1f;
            spriteBatch.Draw(glow, NPC.Center - screenPos, null, new Color(150, 60, 220, 0), Main.GlobalTimeWrappedHourly * 2f, glow.Size() / 2f, 0.5f * pulse, SpriteEffects.None, 0f);
            spriteBatch.Draw(glow, NPC.Center - screenPos, null, new Color(255, 210, 110, 0), 0f, glow.Size() / 2f, 0.22f * pulse, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Angry Spirit : esprit qui part à 110 cases de Xeroc, se rapproche du joueur et tire parfois un Shadowspec Bolt rapide.</summary>
    public class AngrySpirit : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.DungeonSpirit;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.DungeonSpirit];
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 40;
            NPC.lifeMax = 15000;
            NPC.damage = 200;
            NPC.defense = 40;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath39;
            NPC.netAlways = true;
            NPC.npcSlots = 0f;
            NPC.alpha = 60;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = (int)(Dv.Dv(15000, 22000, 30000, 36000) * balance);

        public override void AI()
        {
            NPC boss = Main.npc[(int)NPC.ai[0]];
            if (!boss.active || boss.ModNPC is not XerocBoss)
            {
                NPC.active = false;
                return;
            }
            NPC.TargetClosest(false);
            Player p = Main.player[NPC.target];
            // Se rapproche jusqu'à ~30 cases, puis tourne lentement autour du joueur
            float angle = NPC.ai[1] / 25f * MathHelper.TwoPi + Main.GameUpdateCount / 600f;
            Vector2 spot = p.Center + angle.ToRotationVector2() * 480f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(spot) * Math.Min(18f, NPC.Distance(spot) * 0.05f), 0.08f);
            NPC.spriteDirection = NPC.direction = p.Center.X > NPC.Center.X ? 1 : -1;
            if (Main.netMode != NetmodeID.MultiplayerClient && ++NPC.ai[2] >= 180 + NPC.ai[1] * 7 % 120)
            {
                NPC.ai[2] = 0;
                if (NPC.Distance(p.Center) < 900f)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 24f,
                        ModContent.ProjectileType<ShadowspecBolt>(), Dv.ProjDamage(120, 240, 360, 360), 0f, Main.myPlayer);
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
            }
        }

        public override Color? GetAlpha(Color drawColor) => new Color(200, 120, 255, 160);

        public override bool CheckActive() => false;
    }

    // ------------------------------------------------------------------ Projectiles

    /// <summary>Shadowspec Bolt : trait d'ombre violet ; ai[0] = 1 : il s'incurve vers le joueur au début.</summary>
    public class ShadowspecBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 1f && Projectile.timeLeft > 240)
            {
                Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.WrapAngle(Projectile.SafeDirectionTo(p.Center).ToRotation() - Projectile.velocity.ToRotation()) * 0.03f);
            }
            Lighting.AddLight(Projectile.Center, 0.5f, 0.1f, 0.7f);
            if (!Main.dedServ && Main.rand.NextBool(2))
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, -Projectile.velocity * 0.2f, 0, default, 1.1f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<PutridAnnihilation>(), 66);

        public override bool PreDraw(ref Color lightColor) => XerocDraw.Glow(Projectile.Center, Projectile.velocity, new Color(150, 60, 230), 0.35f, 2.2f);
    }

    /// <summary>Shadowspec Meteor : grosse boule d'ombre qui explose au bout de 2 s ou contre un bloc (anneau de 8 bolts).</summary>
    public class ShadowspecMeteor : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 34;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            Lighting.AddLight(Projectile.Center, 0.7f, 0.2f, 0.9f);
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 14f), DustID.Shadowflame, -Projectile.velocity * 0.3f, 0, default, 1.5f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<PutridAnnihilation>(), 66);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < 8; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 7f,
                    ModContent.ProjectileType<ShadowspecBolt>(), Projectile.damage, 0f, Main.myPlayer);
        }

        public override bool PreDraw(ref Color lightColor) => XerocDraw.Glow(Projectile.Center, Vector2.Zero, new Color(170, 70, 255), 0.7f, 1f);
    }

    /// <summary>Shadowspec Slash : grand croissant doré et noir lancé par la Guan Dao.</summary>
    public class ShadowspecSlash : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 90;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.timeLeft > 100)
                Projectile.velocity *= 1.05f;
            Lighting.AddLight(Projectile.Center, 0.9f, 0.7f, 0.3f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<PutridAnnihilation>(), 66);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D arc = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Vector2 at = Projectile.Center - Main.screenPosition;
            for (int i = -3; i <= 3; i++)
            {
                float r = Projectile.rotation + MathHelper.PiOver2 + i * 0.18f;
                Vector2 off = (Projectile.rotation + i * 0.25f).ToRotationVector2() * 30f;
                Main.EntitySpriteDraw(arc, at + off, null, (i % 2 == 0 ? new Color(255, 200, 90, 0) : new Color(60, 20, 90, 0)) * 0.9f, r,
                    arc.Size() / 2f, new Vector2(0.6f, 1.6f - Math.Abs(i) * 0.2f), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Onde de choc du Wisp : anneau qui s'étend jusqu'à 100 cases ; seul son bord fait mal.</summary>
    public class XerocShockwave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        public float Radius => (60 - Projectile.timeLeft) * 1600f / 60f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float d = Vector2.Distance(targetHitbox.Center.ToVector2(), Projectile.Center);
            return Math.Abs(d - Radius) < 24f;
        }

        public override void AI()
        {
            if (Main.dedServ)
                return;
            for (int k = 0; k < 24; k++)
            {
                Vector2 at = Projectile.Center + Main.rand.NextVector2Unit() * Radius;
                if (Vector2.Distance(at, Main.LocalPlayer.Center) < 1400f)
                    Dust.NewDustPerfect(at, DustID.Shadowflame, Vector2.Zero, 0, default, 1.4f).noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<PutridAnnihilation>(), 66);

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>Fumée de Xeroc et des Wisps : nuage qui s'étend et fait mal pendant ai[0] images (1,5 s, 0,4 s pour les grandes ruées).</summary>
    public class XerocSmoke : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 90;
        }

        public override void OnSpawn(IEntitySource source) => Projectile.timeLeft = Math.Max(10, (int)Projectile.ai[0]);

        public override void AI()
        {
            float life = Math.Max(1f, Projectile.ai[0]);
            float grow = 1f - Projectile.timeLeft / life;
            int size = (int)(40 + grow * 120);
            Projectile.Resize(size, size);
            if (!Main.dedServ && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 120, new Color(80, 60, 110), 2f);
                d.noGravity = true;
                d.velocity *= 0.5f;
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>Explosion d'ombre du Wisp : 14 cases de large.</summary>
    public class ShadowExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 224;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 12;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item62, Projectile.Center);
            if (Main.dedServ)
                return;
            for (int k = 0; k < 60; k++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(12f, 12f), 0, default, 2.2f).noGravity = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
            => Vector2.Distance(targetHitbox.Center.ToVector2(), Projectile.Center) < 112f;

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>Éclair violet : une marque pendant 3/4 s, puis la foudre tombe (colonne de 1 200 px).</summary>
    public class XerocLightning : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft <= 15;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Vector2.UnitY * 1200f, 40f, ref _);
        }

        public override void AI()
        {
            if (Projectile.timeLeft == 15)
                SoundEngine.PlaySound(SoundID.Thunder, Projectile.Center);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<PutridAnnihilation>(), 66);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 top = Projectile.Center - Main.screenPosition;
            if (Projectile.timeLeft > 15)
            {
                Main.EntitySpriteDraw(px, top, new Rectangle(0, 0, 1, 1), new Color(170, 80, 255, 0) * 0.5f, 0f, new Vector2(0.5f, 0f), new Vector2(4f, 1200f), SpriteEffects.None);
                return false;
            }
            float w = 40f * (Projectile.timeLeft / 15f);
            for (int s = 0; s < 12; s++)
            {
                Vector2 a = top + new Vector2((float)Math.Sin(s * 2.3f + Projectile.whoAmI) * 20f, s * 100f);
                Main.EntitySpriteDraw(px, a, new Rectangle(0, 0, 1, 1), new Color(220, 160, 255, 0), 0f, new Vector2(0.5f, 0f), new Vector2(w, 100f), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Rayon statique de la fin : colonne vers le bas depuis Xeroc (ai[0] = largeur, ai[1] = Xeroc), 1/2 s.</summary>
    public class StaticDeathray : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 40;
        }

        public override void AI()
        {
            NPC x = Main.npc[(int)Projectile.ai[1]];
            if (x.active)
                Projectile.Center = x.Bottom;
            if (Projectile.timeLeft == 40)
                SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.6f }, Projectile.Center);
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Vector2.UnitY * 2400f, Projectile.ai[0], ref _);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<PutridAnnihilation>(), 66);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 top = Projectile.Center - Main.screenPosition;
            float fade = Math.Min(1f, Projectile.timeLeft / 10f);
            // Rayon « statique » : bandes qui tremblent, en couleurs changeantes
            for (int s = 0; s < 24; s++)
            {
                float jitter = Main.rand.NextFloat(-0.2f, 0.2f) * Projectile.ai[0];
                Color c = Main.hslToRgb(Main.rand.NextFloat(), 0.6f, 0.75f) * fade;
                c.A = 0;
                Main.EntitySpriteDraw(px, top + new Vector2(jitter, s * 100f), new Rectangle(0, 0, 1, 1), c, 0f, new Vector2(0.5f, 0f), new Vector2(Projectile.ai[0], 100f), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>L'œil de Xeroc qui se manifeste dans la statique, une seconde avant la fin.</summary>
    public class XerocEyeManifest : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Xeroc/XerocEye";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 75;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            float a = Projectile.timeLeft > 60 ? (75 - Projectile.timeLeft) / 15f : Projectile.timeLeft / 60f;
            Vector2 shake = Main.rand.NextVector2Circular(3f, 3f);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition + shake, null, Color.White * a, 0f, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    internal static class XerocDraw
    {
        public static bool Glow(Vector2 center, Vector2 velocity, Color color, float scale, float stretch)
        {
            Texture2D glow = TextureAssets.Extra[ExtrasID.ThePerfectGlow].Value;
            float rot = velocity == Vector2.Zero ? 0f : velocity.ToRotation();
            Color c = color;
            c.A = 0;
            Vector2 s = new(scale * (velocity == Vector2.Zero ? 1f : stretch), scale);
            Main.EntitySpriteDraw(glow, center - Main.screenPosition, null, c, rot, glow.Size() / 2f, s * 0.5f, SpriteEffects.None);
            Main.EntitySpriteDraw(glow, center - Main.screenPosition, null, new Color(20, 0, 30, 200), rot, glow.Size() / 2f, s * 0.25f, SpriteEffects.None);
            return false;
        }
    }

    // ------------------------------------------------------------------ Débuff, arène, invocation

    /// <summary>Putrid Annihilation (infobox : « You are decaying from this world ») : -40 PV/s.</summary>
    public class PutridAnnihilation : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.ShadowFlame;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.lifeRegen > 0)
                player.lifeRegen = 0;
            player.lifeRegenTime = 0;
            player.lifeRegen -= 80;
        }
    }

    /// <summary>Pendant le combat : vol infini, et le cercle de flammes de 120 cases fait très mal à qui en sort.</summary>
    public class XerocPlayer : ModPlayer
    {
        private int burn;

        public override void PostUpdateEquips()
        {
            NPC x = XerocSystem.Boss;
            if (x == null || Player.Distance(x.Center) > 8000f)
                return;
            Player.Calamity().infiniteFlight = true;
            Player.wingTime = Player.wingTimeMax;
            Vector2 arena = ((XerocBoss)x.ModNPC).Arena;
            float d = Player.Distance(arena);
            if (d > XerocBoss.ArenaRadius && Player.whoAmI == Main.myPlayer && ++burn % 20 == 1)
            {
                Player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.NPCs.XerocBoss.ArenaDeath", Player.name)), 500, 0);
                Player.velocity = Player.SafeDirectionTo(arena) * 12f;
            }
            // Flammes du cercle, autour de l'écran du joueur
            if (!Main.dedServ && Player.whoAmI == Main.myPlayer)
                for (int k = 0; k < 20; k++)
                {
                    Vector2 at = arena + Main.rand.NextVector2Unit() * XerocBoss.ArenaRadius;
                    if (Vector2.Distance(at, Player.Center) < 1100f)
                        Dust.NewDustPerfect(at, DustID.GoldFlame, new Vector2(0f, -2f), 0, default, 2f).noGravity = true;
                }
        }
    }

    public class XerocSystem : ModSystem
    {
        public static bool Downed;
        public static NPC Boss { get; private set; }

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["xerocDowned"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("xerocDowned");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();

        public override void PreUpdateNPCs()
        {
            Boss = null;
            int type = ModContent.NPCType<XerocBoss>();
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type)
                    Boss = n;
        }
    }

    /// <summary>
    /// Terminus : la nuit, avec un Chalice dans la barre d'objets, elle appelle Xeroc (à 25 cases devant le joueur) au lieu
    /// de la Boss Rush. En Full Fandom, la Boss Rush (« Challenge-rush ») demande que Xeroc soit vaincu.
    /// </summary>
    public class XerocTerminus : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ModContent.ItemType<Terminus>();

        private static bool Calls(Player player)
        {
            if (Main.dayTime)
                return false;
            for (int i = 0; i < 10; i++)
                if (player.inventory[i].type == ItemID.SteampunkCup)
                    return true;
            return false;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            if (Calls(player))
            {
                if (player.whoAmI == Main.myPlayer && player.itemAnimation == 0 && !NPC.AnyNPCs(ModContent.NPCType<XerocBoss>()) && !BossRushEvent.BossRushActive)
                {
                    SoundEngine.PlaySound(SoundID.Roar, player.Center);
                    int type = ModContent.NPCType<XerocBoss>();
                    if (Main.netMode == NetmodeID.SinglePlayer)
                        NPC.NewNPC(player.GetSource_ItemUse(item), (int)(player.Center.X + player.direction * 400), (int)player.Center.Y, type);
                    else
                        NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                    player.itemAnimation = player.itemAnimationMax = player.itemTime = 30;
                }
                return false;
            }
            // Full Fandom : la Boss Rush attend Xeroc
            if (FandomMode.IsFull && !XerocSystem.Downed && !BossRushEvent.BossRushActive)
            {
                if (player.whoAmI == Main.myPlayer && player.itemAnimation == 0 && Main.mouseLeftRelease)
                    Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.XerocBoss.RushLocked"), new Color(255, 220, 120));
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Wiki : Infinity Orb.txt — « Orb of Infinity » (texte de la page) : accessoire dont personne ne connaît l'effet. Il dégage parfois une
    /// aura indéfinissable ; pendant un combat de boss, le boss s'arrête parfois un instant ou laisse échapper un rire.
    /// Butin de Xeroc (Expert, 10 %). Sprite provisoire : l'œil de Xeroc réduit (docs/SPRITES.md).
    /// </summary>
    public class InfinityOrb : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 30;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.CalamityRed>();
            Item.value = 0;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<InfinityOrbPlayer>().Orb = true;
    }

    public class InfinityOrbPlayer : ModPlayer
    {
        public bool Orb;
        private int aura;

        public override void ResetEffects() => Orb = false;

        public override void PostUpdate()
        {
            if (!Orb)
                return;
            // Aura : parfois, 2 s de lueurs aux couleurs impossibles
            if (aura > 0)
            {
                aura--;
                if (!Main.dedServ)
                    Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2CircularEdge(50f, 50f), DustID.RainbowMk2, Vector2.Zero, 0,
                        Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.5f), 1.2f).noGravity = true;
            }
            else if (Main.rand.NextBool(900))
                aura = 120;
            // Pendant un combat de boss, une fois de temps en temps : le boss s'arrête un instant, ou rit
            if (Main.netMode != NetmodeID.MultiplayerClient && Main.rand.NextBool(1200))
            {
                NPC boss = Main.npc.FirstOrDefault(n => n.active && n.boss && n.Distance(Player.Center) < 3000f);
                if (boss != null)
                {
                    if (Main.rand.NextBool())
                        boss.GetGlobalNPC<InfinityOrbPause>().Pause = 40;
                    else
                        SoundEngine.PlaySound(SoundID.Zombie105 with { Pitch = 0.4f }, boss.Center);
                }
            }
        }
    }

    public class InfinityOrbPause : GlobalNPC
    {
        public int Pause;

        public override bool InstancePerEntity => true;

        public override bool PreAI(NPC npc)
        {
            if (Pause <= 0)
                return true;
            Pause--;
            npc.velocity *= 0.5f;
            if (Pause == 0)
                npc.netUpdate = true;
            return false;
        }
    }
}
