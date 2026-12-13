using System;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Cumulomenace
{
    /// <summary>
    /// Wiki : Cumulomenace.txt — boss optionnel du début du Hardmode (avant Cryogen et Pyrogen), nuage à un œil. Arrive avec la
    /// Puffy Abomination à l'altitude des îles flottantes ; ne se met pas en colère et ne part pas si le joueur redescend.
    /// Attaques A (téléportations et balles de nuage), B (ruée annoncée par une ligne, gerbe en étoile), C (volée en spirale
    /// pendant qu'il tourne), D (ruées horizontales puis éventail), E (nuages de pluie, phase 2), F (nuages ou orbes en orbite
    /// qui tirent, phase 2), G (rangées de foudre annoncées, phase 3). Phase 2 à 66 % (pluie), phase 3 à 33 % (orage, la
    /// foudre bleue remplace les balles) ; à 0 PV, phase de désespoir puis mort. Choix : `docs/decisions.md`, lot du 30/11 (16).
    /// Taming (page) : l'attirer dix fois dans un tas de blocs de nuage pendant une ruée, pas en phase 3.
    /// </summary>
    [AutoloadBossHead]
    public class Cumulomenace : ModNPC
    {
        public const string TamingKey = "Cumulomenace";

        private enum Attack { Intro, A, B, C, D, E, F, G, Transition, Desperation }

        // ai[0] : attaque ; ai[1] : minuteur ; ai[2] : compteur ; ai[3] : phase (1 à 3)
        private Attack Current { get => (Attack)(int)NPC.ai[0]; set => NPC.ai[0] = (int)value; }
        private ref float Timer => ref NPC.ai[1];
        private ref float Count => ref NPC.ai[2];
        private ref float Phase => ref NPC.ai[3];

        private Vector2 chargeTarget;
        private bool desperate;
        private bool chargeCounted;

        private Player Target => Main.player[NPC.target];

        public bool Charging => Current is Attack.B or Attack.D && Timer > 0f && NPC.velocity.Length() > 8f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 200;
            NPC.height = 110;
            NPC.lifeMax = 28500;
            NPC.damage = 45;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit30;
            NPC.DeathSound = SoundID.NPCDeath39;
            NPC.value = Item.buyPrice(gold: 8) / 5;
            NPC.npcSlots = 10f;
            Phase = 1f;
            if (!Main.dedServ)
                Music = MusicID.UndergroundHallow;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(28500, 45000, 54500, 54500) * balance);
            NPC.damage = Dv.Dv(45, 105, 126, 145);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Cumulomenace.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(chargeTarget);
            writer.Write(desperate);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            chargeTarget = reader.ReadVector2();
            desperate = reader.ReadBoolean();
        }

        private bool Expert => Main.expertMode;
        private bool Rev => CalamityWorld.revenge;
        private bool Death => CalamityWorld.death;
        private bool Bolts => Phase >= 3f;

        private int BulletDamage => Dv.ProjDamage(40, 98, 122, 138);
        private int BoltDamage => Dv.ProjDamage(36, 92, 116, 130);
        private int BurstDamage => Dv.ProjDamage(50, 113, 136, 160);

        public override bool CheckDead()
        {
            if (desperate && Current == Attack.Desperation && Timer >= 600)
                return true;
            if (!desperate)
            {
                desperate = true;
                Current = Attack.Desperation;
                Timer = 0f;
                NPC.dontTakeDamage = true;
                NPC.netUpdate = true;
            }
            NPC.life = 1;
            return false;
        }

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead)
            {
                NPC.velocity.Y -= 0.4f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.5f, 0.5f, 0.6f);
            if (!desperate)
                CheckPhase();
            Timer++;
            switch (Current)
            {
                case Attack.Intro: Intro(); break;
                case Attack.A: AttackA(); break;
                case Attack.B: AttackB(); break;
                case Attack.C: AttackC(); break;
                case Attack.D: AttackD(); break;
                case Attack.E: AttackE(); break;
                case Attack.F: AttackF(); break;
                case Attack.G: AttackG(); break;
                case Attack.Transition: Transition(); break;
                case Attack.Desperation: Desperation(); break;
            }
            if (!Charging)
                chargeCounted = false;
        }

        private void CheckPhase()
        {
            float share = NPC.life / (float)NPC.lifeMax;
            float wanted = share > 0.66f ? 1f : share > 0.33f ? 2f : 3f;
            if (wanted <= Phase || Current == Attack.Transition)
                return;
            Phase = wanted;
            Next(Attack.Transition);
        }

        private void Next(Attack attack)
        {
            Current = attack;
            Timer = 0f;
            Count = 0f;
            NPC.netUpdate = true;
        }

        /// <summary>Attaque suivante au hasard parmi celles de la phase (jamais deux fois la même).</summary>
        private void NextRandom()
        {
            var pool = new[] { Attack.A, Attack.B, Attack.C, Attack.D }.ToList();
            if (Phase >= 2f)
                pool.AddRange(new[] { Attack.E, Attack.F });
            if (Phase >= 3f)
                pool.Add(Attack.G);
            pool.Remove(Current);
            Next(pool[Main.rand.Next(pool.Count)]);
            // Death : un peu moins de pause entre les attaques
            Timer = Death ? 20f : 0f;
        }

        private void Hover(float speed = 6f)
        {
            Vector2 spot = Target.Center + new Vector2(0f, -260f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(spot) / 20f), 0.08f);
        }

        private void Puffs(int count)
        {
            for (int i = 0; i < count; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Cloud, Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-4f, 4f), 100, default, 1.8f);
        }

        // ---------------------------------------------------------------- attaques

        /// <summary>Descend, absorbe des nuages pendant quelques secondes, puis rejette un peu de nuages.</summary>
        private void Intro()
        {
            Hover(4f);
            if (Timer % 4 == 0)
            {
                Vector2 from = NPC.Center + Main.rand.NextVector2CircularEdge(300f, 300f);
                Dust.NewDustPerfect(from, DustID.Cloud, (NPC.Center - from) * 0.05f, 100, default, 2f).noGravity = true;
            }
            if (Timer >= 240)
            {
                Puffs(30);
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                NextRandom();
            }
        }

        /// <summary>A : téléportations autour du joueur, une balle à chaque fois (phase 1 : les précédentes reviennent vers lui).</summary>
        private void AttackA()
        {
            NPC.velocity *= 0.85f;
            int repeats = Expert && Phase == 1f ? 8 : 6;
            if (Timer % 40 != 20)
                return;
            if (Count >= repeats)
            {
                NextRandom();
                return;
            }
            Count++;
            Puffs(10);
            NPC.Center = Target.Center + Main.rand.NextVector2CircularEdge(360f, 280f);
            NPC.netUpdate = true;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (Phase == 1f)
            {
                foreach (var p in Main.ActiveProjectiles)
                    if (p.type == ModContent.ProjectileType<CloudBullet>() && p.ai[1] == NPC.whoAmI + 1)
                        p.ai[2] = 1f;
            }
            Vector2 aim = NPC.DirectionTo(Target.Center);
            int shots = Phase == 1f ? (Death ? 2 : 1) : Main.rand.Next(3, 5) + (Expert ? 1 : 0);
            for (int i = 0; i < shots; i++)
            {
                float spread = shots == 1 ? 0f : MathHelper.ToRadians(-12f + 24f * i / (shots - 1));
                Vector2 offset = Phase == 1f && shots == 2 ? aim.RotatedBy(MathHelper.PiOver2) * (i == 0 ? -14f : 14f) : Vector2.Zero;
                Shoot(NPC.Center + offset, aim.RotatedBy(spread) * 10f);
            }
        }

        /// <summary>B : ligne d'annonce 1 s, ruée vers le point visé, gerbe de 10 (16) balles.</summary>
        private void AttackB()
        {
            if (Timer < 60)
            {
                NPC.velocity *= 0.9f;
                chargeTarget = Target.Center;
                for (int i = 0; i < 6; i++)
                    Dust.NewDustPerfect(Vector2.Lerp(NPC.Center, chargeTarget, Main.rand.NextFloat()), DustID.Cloud, Vector2.Zero, 150, default, 0.8f).noGravity = true;
                return;
            }
            if (Timer == 60)
            {
                NPC.velocity = NPC.DirectionTo(chargeTarget) * 24f;
                SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
            }
            if (Timer < 60 + 30 && NPC.Distance(chargeTarget) > 40f)
                return;
            NPC.velocity *= 0.5f;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int count = Phase == 1f ? 10 : 16;
                for (int i = 0; i < count; i++)
                    Shoot(NPC.Center, (MathHelper.TwoPi * i / count).ToRotationVector2() * (Expert ? 11f : 9f));
            }
            if (Death && Count == 0f)
            {
                Count = 1f;
                Timer = 0f;
                return;
            }
            NextRandom();
        }

        /// <summary>C : recharge, puis volée en spirale (1, 2 ou 3 directions) pendant qu'il tourne en sens inverse.</summary>
        private void AttackC()
        {
            NPC.velocity *= 0.9f;
            if (Timer < 45)
            {
                Puffs(1);
                return;
            }
            int directions = (int)Phase;
            float angle = (Timer - 45) * 0.12f;
            NPC.rotation = -angle * 0.3f;
            if (Main.netMode != NetmodeID.MultiplayerClient && Timer % 5 == 0)
                for (int d = 0; d < directions; d++)
                    Shoot(NPC.Center, (angle + MathHelper.TwoPi * d / directions).ToRotationVector2() * 8f, forceBullet: true);
            if (Main.netMode != NetmodeID.MultiplayerClient && Bolts && Timer % 48 == 0)
                Bolt(NPC.Center, NPC.DirectionTo(Target.Center) * 12f);
            if (Main.netMode != NetmodeID.MultiplayerClient && Expert && Phase == 2f && Timer % 60 == 0)
                Shoot(NPC.Center, NPC.DirectionTo(Target.Center) * 10f, forceBullet: true);
            if (Timer < 45 + 180)
                return;
            NPC.rotation = 0f;
            // Revengeance : 8 balles 2 s après la fin
            if (Rev && Main.netMode != NetmodeID.MultiplayerClient)
                for (int i = 0; i < 8; i++)
                    Shoot(NPC.Center, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 9f, forceBullet: true);
            NextRandom();
        }

        /// <summary>D : 3 ruées horizontales (4 en Expert) depuis un côté du joueur, puis éventail de 4 / 7 / 9 projectiles.</summary>
        private void AttackD()
        {
            int charges = Expert ? 4 : 3;
            int cycle = Phase >= 2f ? 55 : 65;
            int step = (int)Timer % cycle;
            if (Count >= charges)
            {
                NPC.velocity *= 0.85f;
                if (step == 10 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int count = Phase == 1f ? 4 : Phase == 2f ? 7 : 9;
                    Vector2 aim = NPC.DirectionTo(Target.Center);
                    for (int i = 0; i < count; i++)
                        Shoot(NPC.Center, aim.RotatedBy(MathHelper.ToRadians(-30f + 60f * i / (count - 1))) * 10f);
                }
                if (step == 30)
                    NextRandom();
                return;
            }
            if (step == 0)
            {
                int side = Main.rand.NextBool() ? -1 : 1;
                Puffs(10);
                NPC.Center = Target.Center + new Vector2(side * 520f, 0f);
                Vector2 dir = Rev ? NPC.DirectionTo(Target.Center) : new Vector2(-side, 0f);
                NPC.velocity = dir * 4f;
                chargeTarget = dir;
                NPC.netUpdate = true;
            }
            else if (step == 15)
            {
                NPC.velocity = chargeTarget * 22f;
                SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
            }
            else if (step >= cycle - 5)
            {
                NPC.velocity *= 0.6f;
                if (step == cycle - 1)
                    Count++;
            }
        }

        /// <summary>E : passe au-dessus du joueur en posant des nuages de pluie (Rainclouds, 15 s).</summary>
        private void AttackE()
        {
            if (Timer == 1f)
            {
                chargeTarget = new Vector2(Main.rand.NextBool() ? -1 : 1, 0f);
                NPC.Center = Target.Center + new Vector2(-chargeTarget.X * 600f, -320f);
                NPC.netUpdate = true;
            }
            NPC.velocity = chargeTarget * 10f;
            if (Timer % 20 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y + 40, Bolts ? ModContent.NPCType<RaincloudAlt>() : ModContent.NPCType<Raincloud>());
            if (Timer >= 120)
                NextRandom();
        }

        /// <summary>F : quatre nuages (phase 3 : orbes de foudre) en orbite qui tirent sur le joueur.</summary>
        private void AttackF()
        {
            Hover();
            if (Timer == 1f && Main.netMode != NetmodeID.MultiplayerClient)
                for (int i = 0; i < 4; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<CumulomenaceOrbiter>(),
                        Bolts ? BoltDamage : BulletDamage, 0f, Main.myPlayer, NPC.whoAmI, i, Bolts ? 1f : 0f);
            if (Timer >= 300)
                NextRandom();
        }

        /// <summary>G : une rangée de marques de foudre suit le joueur un instant, s'arrête, puis éclate (Electrified 3 s).</summary>
        private void AttackG()
        {
            Hover();
            if (Timer == 1f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 dir = (Main.rand.Next(4) * MathHelper.PiOver4).ToRotationVector2();
                SpawnRow(dir);
                if (Rev)
                    SpawnRow(dir.RotatedBy(MathHelper.PiOver2));
            }
            if (Timer >= 150)
                NextRandom();
        }

        private void SpawnRow(Vector2 dir)
        {
            for (int i = -5; i <= 5; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), Target.Center + dir * 70f * i, Vector2.Zero, ModContent.ProjectileType<ShockTelegraph>(),
                    BurstDamage, 0f, Main.myPlayer, Target.whoAmI, dir.X * 70f * i, dir.Y * 70f * i);
        }

        /// <summary>Changement de phase : il tourne frénétiquement en lâchant des nuages ; pluie (phase 2) ou orage (phase 3).</summary>
        private void Transition()
        {
            NPC.velocity *= 0.9f;
            NPC.rotation += 0.35f;
            Puffs(2);
            if (Phase >= 3f && Timer == 60 && Main.netMode != NetmodeID.MultiplayerClient)
                for (int i = Main.rand.Next(8, 13); i > 0; i--)
                    Shoot(NPC.Center + Main.rand.NextVector2Circular(80f, 60f), Main.rand.NextVector2CircularEdge(9f, 9f), forceBullet: true);
            if (Timer < 90)
                return;
            NPC.rotation = 0f;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Main.StartRain();
                if (Phase >= 3f)
                {
                    Main.maxRaining = 1f;
                    Main.windSpeedTarget = Main.windSpeedCurrent = 0.8f;
                }
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
                if (Rev)
                    for (int i = 0; i < 16; i++)
                        Shoot(NPC.Center, (MathHelper.TwoPi * i / 16f).ToRotationVector2() * 14f);
            }
            NextRandom();
        }

        /// <summary>Désespoir : il absorbe des balles, tire un flot de foudre, puis des marques de foudre partout ; puis il meurt.</summary>
        private void Desperation()
        {
            NPC.velocity *= 0.9f;
            if (Timer < 180)
            {
                Vector2 from = NPC.Center + Main.rand.NextVector2CircularEdge(400f, 400f);
                if (Timer % 4 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), from, (NPC.Center - from) * 0.025f, ModContent.ProjectileType<CloudBullet>(), BulletDamage, 0f,
                        Main.myPlayer, 2f, NPC.whoAmI + 1);
            }
            else if (Timer < 360)
            {
                if (Timer % 4 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                    Bolt(NPC.Center, NPC.DirectionTo(Target.Center).RotatedByRandom(Death ? 0.05f : 0.12f) * 14f);
            }
            else if (Timer < 600)
            {
                if (Timer % 12 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + Main.rand.NextVector2Circular(600f, 400f), Vector2.Zero,
                        ModContent.ProjectileType<ShockTelegraph>(), BurstDamage, 0f, Main.myPlayer, -1f);
            }
            else
            {
                NPC.dontTakeDamage = false;
                NPC.life = 0;
                NPC.HitEffect();
                NPC.checkDead();
            }
        }

        // ---------------------------------------------------------------- projectiles

        /// <summary>Balle de nuage (texture selon la phase) ou, en phase 3, éclair bleu.</summary>
        private void Shoot(Vector2 from, Vector2 velocity, bool forceBullet = false)
        {
            if (Bolts && !forceBullet)
            {
                Bolt(from, velocity * 1.3f);
                return;
            }
            Projectile.NewProjectile(NPC.GetSource_FromAI(), from, velocity, ModContent.ProjectileType<CloudBullet>(), BulletDamage, 0f, Main.myPlayer,
                Phase - 1f, NPC.whoAmI + 1);
        }

        private void Bolt(Vector2 from, Vector2 velocity) =>
            Projectile.NewProjectile(NPC.GetSource_FromAI(), from, velocity, ModContent.ProjectileType<CumulomenaceBolt>(), BoltDamage, 0f, Main.myPlayer);

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                CumulomenaceSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            Puffs(NPC.life <= 0 ? 60 : 3);
        }

        /// <summary>
        /// Taming (page) : pendant une ruée, entrer dans un tas d'au moins 12 blocs de nuage compte une fois ; pas en phase 3.
        /// [validé 13/12, retour de l'utilisateur] Le tas de nuages l'arrête : il rebondit dessus (vitesse renvoyée à 30 %,
        /// assez lent pour que la ruée s'arrête), dans toutes les phases.
        /// </summary>
        public const float CloudBounce = 0.3f;

        public override void PostAI()
        {
            if (!Charging || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int clouds = 0;
            Point topLeft = NPC.position.ToTileCoordinates();
            for (int x = topLeft.X; x < topLeft.X + NPC.width / 16; x++)
                for (int y = topLeft.Y; y < topLeft.Y + NPC.height / 16; y++)
                    if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType is TileID.Cloud or TileID.RainCloud or TileID.SnowCloud)
                        clouds++;
            if (clouds < 12)
                return;
            // Rebond : la partie de la vitesse qui entre dans le tas est renvoyée
            NPC.position -= NPC.velocity;
            NPC.velocity = -NPC.velocity * CloudBounce;
            NPC.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item56, NPC.Center);
            if (chargeCounted || Phase >= 3f)
                return;
            chargeCounted = true;
            TamingSystem.AddProgress(TamingKey, 1f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            string path = Phase >= 3f ? "Cumulomenace3" : Phase >= 2f ? "Cumulomenace2" : "Cumulomenace";
            Texture2D tex = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/Cumulomenace/" + path).Value;
            var effects = NPC.velocity.X > 0.5f ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, Color.White, 0.4f), NPC.rotation, tex.Size() / 2f, NPC.scale, effects, 0f);
            return false;
        }
    }

    public class CumulomenaceSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedCumulomenace"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedCumulomenace");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>Wiki : Puffy Abomination.txt — invoque Cumulomenace à l'altitude des îles flottantes, en Hardmode ; pas consommée.</summary>
    public class PuffyAbomination : ModItem
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Cumulomenace/PuffyAbomination";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 17;
            Item.useTime = Item.useAnimation = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Pink;
            Item.value = 0;
        }

        public override bool CanUseItem(Player player) =>
            Main.hardMode && player.ZoneSkyHeight && !NPC.AnyNPCs(ModContent.NPCType<Cumulomenace>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            int type = ModContent.NPCType<Cumulomenace>();
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }

    /// <summary>Balle de nuage. ai[0] = phase - 1 (texture) ; ai[1] = Cumulomenace + 1 ; ai[2] = 1 : revient vers le boss (A, phase 1).</summary>
    public class CloudBullet : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 8;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 360;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 8;
            }
            Projectile.rotation = Projectile.velocity.ToRotation();
            int boss = (int)Projectile.ai[1] - 1;
            if (Projectile.ai[2] == 1f && boss >= 0 && Main.npc[boss].active)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(Main.npc[boss].Center) * 9f, 0.06f);
                if (Projectile.Distance(Main.npc[boss].Center) < 40f)
                    Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            string name = Projectile.ai[0] >= 2f ? "CloudBullet3" : Projectile.ai[0] >= 1f ? "CloudBullet2" : "CloudBullet";
            Texture2D tex = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/Cumulomenace/" + name).Value;
            Rectangle frame = tex.Frame(1, 8, 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, frame.Size() / 2f, 1f, SpriteEffects.None, 0);
            return false;
        }

        public override string Texture => "CalamityFandom/Content/NPCs/Cumulomenace/CloudBullet";
    }

    /// <summary>Éclair bleu (comme celui du Shockstorm Shuttle) : Electrified 2 s.</summary>
    public class CumulomenaceBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 1f);
            for (int i = 0; i < 2; i++)
                Dust.NewDustPerfect(Projectile.Center - Projectile.velocity * 0.5f * i, DustID.Electric, Vector2.Zero, 0, new Color(120, 170, 255), 1f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Electrified, 120);
    }

    /// <summary>
    /// Nuage (ou orbe de foudre) en orbite autour de Cumulomenace (attaque F) : tire un jet d'eau rapide (ou 5 éclairs) sur le
    /// joueur toutes les 1,5 s ; 5 s. ai[0] = boss, ai[1] = rang, ai[2] = 1 pour l'orbe.
    /// </summary>
    public class CumulomenaceOrbiter : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Cumulomenace/LightningOrb";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            NPC boss = Main.npc[(int)Projectile.ai[0]];
            if (!boss.active || boss.ModNPC is not Cumulomenace)
            {
                Projectile.Kill();
                return;
            }
            float angle = Main.GlobalTimeWrappedHourly * 2f + MathHelper.PiOver2 * Projectile.ai[1];
            Projectile.Center = boss.Center + angle.ToRotationVector2() * 160f;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
            if (Projectile.timeLeft % 90 != 45 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Player target = Main.player[boss.target];
            Vector2 aim = Projectile.DirectionTo(target.Center);
            if (Projectile.ai[2] == 1f)
            {
                for (int i = -2; i <= 2; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, aim.RotatedBy(0.12f * i) * 11f, ModContent.ProjectileType<CumulomenaceBolt>(),
                        Projectile.damage, 0f, Main.myPlayer);
            }
            else
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, aim * 16f, ProjectileID.WaterBolt, Projectile.damage, 0f, Main.myPlayer);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[2] == 1f)
                return true;
            // Nuage (phase 2) : petit nuage de pluie
            Texture2D cloud = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/Cumulomenace/Raincloud").Value;
            Rectangle frame = cloud.Frame(1, 6, 0, Projectile.frame % 6);
            Main.EntitySpriteDraw(cloud, Projectile.Center - Main.screenPosition, frame, Color.White, 0f, frame.Size() / 2f, 0.8f, SpriteEffects.None, 0);
            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Projectile.ai[2] == 1f)
                target.AddBuff(BuffID.Electrified, 180);
        }

        public override bool CanHitPlayer(Player target) => Projectile.ai[2] == 1f;
    }

    /// <summary>
    /// Marque de foudre (attaque G, désespoir) : suit le joueur 0,5 s (ai[0] = joueur, ai[1..2] = décalage ; -1 : fixe), s'arrête
    /// puis éclate 1 s plus tard (Electrified 3 s).
    /// </summary>
    public class ShockTelegraph : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Cumulomenace/ShockTelegraph";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 17;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 100;
        }

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft <= 12;

        public override void AI()
        {
            if (Projectile.ai[0] >= 0f && Projectile.timeLeft > 70)
            {
                Player target = Main.player[(int)Projectile.ai[0]];
                Projectile.Center = target.Center + new Vector2(Projectile.ai[1], Projectile.ai[2]);
            }
            Projectile.frame = Math.Min(16, (100 - Projectile.timeLeft) * 17 / 100);
            if (Projectile.timeLeft == 12)
            {
                SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.5f }, Projectile.Center);
                for (int i = 0; i < 12; i++)
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 0f, 0f, 0, default, 1.4f);
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * (Projectile.timeLeft <= 12 ? 1f : 0.6f);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Electrified, 180);
    }

    /// <summary>
    /// Nuage de pluie (attaque E) : immobile, fait tomber des gouttes ; un dégât par coup, quelques coups suffisent ; 15 s.
    /// Variante (phase 3) : éclate en 4 éclairs (diagonaux s'il disparaît seul, droits s'il est détruit ; Death : 8).
    /// </summary>
    public class Raincloud : ModNPC
    {
        protected virtual bool Alt => false;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
        }

        public override void SetDefaults()
        {
            NPC.width = 54;
            NPC.height = 24;
            NPC.lifeMax = 15;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.Item10;
            NPC.DeathSound = SoundID.Item10;
            NPC.value = 0;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) =>
            NPC.lifeMax = Alt ? Dv.Dv(17, 24, 32, 32) : Dv.Dv(15, 21, 28, 28);

        // « take one damage point per hit »
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) => modifiers.SetMaxDamage(1);

        public override void AI()
        {
            NPC.velocity *= 0.9f;
            if (++NPC.ai[0] >= 15 * 60)
            {
                Burst(diagonal: true);
                NPC.active = false;
                return;
            }
            if (NPC.ai[0] % 20 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, new Vector2(0f, 7f), ModContent.ProjectileType<RainDrop>(), Dv.ProjDamage(45, 75, 92, 92), 0f, Main.myPlayer);
        }

        public override void OnKill() => Burst(diagonal: false);

        private void Burst(bool diagonal)
        {
            if (!Alt || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int count = CalamityWorld.death ? 8 : 4;
            float offset = diagonal && count == 4 ? MathHelper.PiOver4 : 0f;
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (offset + MathHelper.TwoPi * i / count).ToRotationVector2() * 10f,
                    ModContent.ProjectileType<CumulomenaceBolt>(), Dv.ProjDamage(40, 98, 122, 122), 0f, Main.myPlayer);
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * 6);
            }
        }
    }

    public class RaincloudAlt : Raincloud
    {
        protected override bool Alt => true;
    }

    /// <summary>Goutte de pluie des nuages.</summary>
    public class RainDrop : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.RainNimbus;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 6;
            Projectile.hostile = true;
            Projectile.timeLeft = 150;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
    }
}
