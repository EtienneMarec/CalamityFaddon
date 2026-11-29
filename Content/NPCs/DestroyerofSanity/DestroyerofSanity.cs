using System;
using System.IO;
using System.Linq;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Lot BF (29/11) : Destroyer of Sanity, super-défi pré-Hardmode (page Destroyer of Sanity), son invocation et ses debuffs.

namespace CalamityFandom.Content.NPCs.DestroyerofSanity
{
    /// <summary>
    /// Wiki : Destroyer of Sanity.txt — super-défi pré-Hardmode, Brain of Cthulhu devenu méconnaissable ; Fleshly Horn dans le
    /// Crimson ou la Corruption. Un Chaotic Podium le protège (défense 9999, 99 % de réduction) tant qu'il existe ; sans
    /// podium, il en refait un toutes les 6 s ({{Death|4}}). Phase 1, en haut de l'écran, d'un côté à l'autre : anneaux
    /// d'énergie sombre qui partent en spirale (Chaos Tendril), salves de lasers qui repartent vers le joueur 1
    /// ({{Revengeance|2}}) fois, pluie de pointes qui explosent sur les blocs ; tous les 4 cycles, des lignes blanches
    /// croisées puis ses mirages qui les tranchent ; après trois fois ({{Revengeance|deux}}) la même attaque, sa version
    /// renforcée (boules d'ombre qui éclatent en énergies puis en piliers ; charge horizontale qui sème des explosifs et
    /// finit par un laser chercheur ; 3 ({{Death|5}}) boules à pointes qui projettent). Phase 2 à 50 % : 6 podiums (plus de
    /// nouveaux), rouge, se déplace comme le Brain of Cthulhu ; Confused et Obstructed sur les boules et les piliers, 2 lasers
    /// au bout de la charge, pointes qui rebondissent 2 fois ; tous les 8 cycles un écrasement (projeté, plus d'ailes
    /// quelques instants) puis des projectiles qui retombent ; tous les 12 cycles, 3 ({{Death|5}}) yeux sombres autour du
    /// joueur. Expert : Sacrumentic Screamers tous les 6 ({{Death|3}}) cycles, {{Expert|1}}/{{Revengeance|2}} au plus en
    /// phase 1, {{Expert|2}}/{{Revengeance|4}} en phase 2. Revengeance : le podium tire 3 lasers.
    /// [choix] Chiffres que la page ne donne pas dans docs/decisions.md (lot BF). Pas de Taming : c'est un superboss.
    /// </summary>
    [AutoloadBossHead]
    public class DestroyerofSanity : ModNPC
    {
        private ref float Attack => ref NPC.ai[1];
        private ref float Timer => ref NPC.ai[2];
        private ref float Cycles => ref NPC.ai[3];

        private int phase = 1, sameCount, lastAttack = -1, podiumTimer;
        private Vector2 dash;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 130;
            NPC.height = 120;
            NPC.lifeMax = 45000;
            NPC.damage = 80;
            NPC.defense = 60;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit9;
            NPC.DeathSound = SoundID.NPCDeath11;
            NPC.value = Item.buyPrice(gold: 50);
            NPC.npcSlots = 10f;
            if (!Main.dedServ)
                Music = MusicID.Boss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(45000, 47500, 50000, 50000) * balance);
            NPC.damage = Dv.Dv(80, 100, 120, 120);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)phase);
            writer.Write(sameCount);
            writer.Write(lastAttack);
            writer.WriteVector2(dash);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            phase = reader.ReadByte();
            sameCount = reader.ReadInt32();
            lastAttack = reader.ReadInt32();
            dash = reader.ReadVector2();
        }

        private Player Target => Main.player[NPC.target];
        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        private static bool Rev => CalamityWorld.revenge;
        private static bool Death => CalamityWorld.death;
        private static int Proj(int n, int e, int r) => Dv.ProjDamage(n, e, r, r);

        public static bool Shielded() => Main.npc.Any(n => n.active && n.type == ModContent.NPCType<ChaoticPodium>());

        public override void AI()
        {
            NPC.TargetClosest();
            if (!Target.active || Target.dead)
            {
                NPC.velocity.Y -= 0.5f;
                if (NPC.timeLeft > 60)
                    NPC.timeLeft = 60;
                return;
            }
            Lighting.AddLight(NPC.Center, phase == 2 ? 0.7f : 0.4f, 0.1f, phase == 2 ? 0.1f : 0.4f);
            if (Server)
                Podiums();
            if (phase == 1 && NPC.life < NPC.lifeMax / 2)
            {
                phase = 2;
                NPC.defense = 45;
                if (Server)
                    for (int i = 0; i < 6; i++)
                        SpawnPodium(NPC.Center + (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 260f);
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                NPC.netUpdate = true;
            }
            Timer++;
            switch ((int)Attack)
            {
                case 0: Hoops(); break;
                case 1: Lasers(); break;
                case 2: Spikes(); break;
                case 3: CrissCross(); break;
                case 4: EmpoweredHoops(); break;
                case 5: EmpoweredCharge(); break;
                case 6: EmpoweredSpikes(); break;
                case 7: Slam(); break;
                default: DarkEyes(); break;
            }
        }

        private void Podiums()
        {
            if (phase == 2 || Shielded())
            {
                podiumTimer = 0;
                return;
            }
            if (++podiumTimer >= (Death ? 240 : 360))
            {
                podiumTimer = 0;
                SpawnPodium(NPC.Center + new Vector2(0f, 220f));
            }
        }

        private void SpawnPodium(Vector2 at) => NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, ModContent.NPCType<ChaoticPodium>(), 0, NPC.whoAmI);

        /// <summary>Phase 1 : en haut de l'écran, d'un côté à l'autre ; phase 2 : comme le Brain of Cthulhu (plus lent près du joueur).</summary>
        private void Move()
        {
            if (phase == 1)
            {
                Vector2 spot = Target.Center + new Vector2((float)Math.Sin(Main.GlobalTimeWrappedHourly * 0.8f) * 420f, -330f);
                NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * 0.05f, 0.1f);
            }
            else
            {
                float dist = NPC.Distance(Target.Center);
                float speed = MathHelper.Clamp(dist / 60f, 1f, 9f);
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(Target.Center) * speed, 0.05f);
            }
        }

        /// <summary>Fin d'une des trois attaques de base : renforcée après 3 ({{Revengeance|2}}) fois la même, croisement tous les 4 cycles...</summary>
        private void EndBasic(int done)
        {
            Timer = 0;
            sameCount = done == lastAttack ? sameCount + 1 : 1;
            lastAttack = done;
            if (done == 2)
                Cycles++;
            if (sameCount >= (Rev ? 2 : 3))
            {
                sameCount = 0;
                Attack = 4 + done;
            }
            else if (done == 2 && phase == 2 && Cycles % 12 == 0)
                Attack = 8;
            else if (done == 2 && phase == 2 && Cycles % 8 == 0)
                Attack = 7;
            else if (done == 2 && Cycles % 4 == 0)
                Attack = 3;
            else
                Attack = (done + 1) % 3;
            if (done == 2 && Main.expertMode && Cycles % (Death ? 3 : 6) == 0 && Server)
            {
                int max = phase == 1 ? (Rev ? 2 : 1) : (Rev ? 4 : 2);
                if (Main.npc.Count(n => n.active && n.type == ModContent.NPCType<SacrumenticScreamer>()) < max)
                    NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<SacrumenticScreamer>());
            }
            NPC.netUpdate = true;
        }

        private void Fire(int type, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, type, damage, 0f, Main.myPlayer, ai0, ai1);
        }

        private Vector2 ToTarget(float speed) => NPC.SafeDirectionTo(Target.Center) * speed;

        /// <summary>Anneaux d'énergie sombre qui partent en spirale (Chaos Tendril) : 3 anneaux de 10.</summary>
        private void Hoops()
        {
            Move();
            if (Timer % 40 == 0)
            {
                for (int i = 0; i < 10; i++)
                    Fire(ModContent.ProjectileType<DarkEnergy>(), (MathHelper.TwoPi * i / 10f + Timer).ToRotationVector2() * 4f, Proj(100, 110, 125), 0.02f);
                SoundEngine.PlaySound(SoundID.Item103, NPC.Center);
            }
            if (Timer >= 120)
                EndBasic(0);
        }

        /// <summary>Salves de lasers qui repartent vers le joueur 1 ({{Revengeance|2}}) fois.</summary>
        private void Lasers()
        {
            Move();
            if (Timer % 30 == 0)
            {
                for (int i = -2; i <= 2; i++)
                    Fire(ModContent.ProjectileType<SanityLaser>(), ToTarget(9f).RotatedBy(i * 0.25f), Proj(100, 110, 125), Rev ? 2 : 1);
                SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
            }
            if (Timer >= 120)
                EndBasic(1);
        }

        /// <summary>Pluie de pointes qui explosent sur les blocs (rebondissent 2 fois en phase 2).</summary>
        private void Spikes()
        {
            Move();
            if (Timer % 8 == 0)
                Fire(ModContent.ProjectileType<SanitySpike>(), new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-2f, 2f)), Proj(90, 105, 120), phase == 2 ? 2 : 0);
            if (Timer >= 120)
                EndBasic(2);
        }

        /// <summary>Lignes blanches croisées sur l'écran du joueur, puis les mirages qui les tranchent (une seconde plus tard).</summary>
        private void CrissCross()
        {
            NPC.velocity *= 0.9f;
            if (Timer == 1 && Server)
            {
                int lines = Rev ? 8 : 6;
                for (int i = 0; i < lines; i++)
                {
                    float angle = MathHelper.Pi * i / lines + Main.rand.NextFloat(0.2f);
                    Vector2 at = Target.Center + Main.rand.NextVector2Circular(120f, 120f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), at, angle.ToRotationVector2(), ModContent.ProjectileType<SanityLine>(), Proj(80, 100, 120), 0f);
                }
                if (Rev)
                    Fire(ModContent.ProjectileType<DarkEnergy>(), Vector2.Zero, Proj(100, 110, 125), 0f, 1f);
            }
            if (Timer >= 100)
            {
                Timer = 0;
                Attack = 0;
                NPC.netUpdate = true;
            }
        }

        /// <summary>Renforcée : 3 boules d'ombre qui éclatent en 4 ({{Death|6}}) énergies, qui finissent en piliers.</summary>
        private void EmpoweredHoops()
        {
            Move();
            if (Timer == 20)
                for (int i = -1; i <= 1; i++)
                    Fire(ModContent.ProjectileType<ShadowOrb>(), ToTarget(5f).RotatedBy(i * 0.5f), Proj(100, 110, 125), phase);
            if (Timer >= 150)
                Next();
        }

        /// <summary>Renforcée : à hauteur du joueur, charge horizontale en semant des explosifs, puis 1 (phase 2 : 2) lasers chercheurs.</summary>
        private void EmpoweredCharge()
        {
            int t = (int)Timer;
            if (t < 50)
            {
                Vector2 spot = Target.Center + new Vector2(Target.Center.X < NPC.Center.X ? 500f : -500f, 0f);
                NPC.velocity = (spot - NPC.Center) * 0.1f;
                if (t == 49)
                {
                    dash = new Vector2(Math.Sign(Target.Center.X - NPC.Center.X) * 18f, 0f);
                    SoundEngine.PlaySound(SoundID.ForceRoar, NPC.Center);
                    NPC.netUpdate = true;
                }
                return;
            }
            if (t < 110)
            {
                NPC.velocity = dash;
                if (t % 6 == 0)
                    Fire(ModContent.ProjectileType<SanityMine>(), Vector2.Zero, Proj(100, 110, 125));
                return;
            }
            NPC.velocity *= 0.9f;
            if (t == 120 || (phase == 2 && t == 145))
                Fire(ModContent.ProjectileType<TrackingLaser>(), ToTarget(6f), Proj(100, 110, 125));
            if (t >= 170)
                Next();
        }

        /// <summary>Renforcée : 3 ({{Death|5}}) boules à pointes lancées en cloche, qui projettent même sans recul.</summary>
        private void EmpoweredSpikes()
        {
            Move();
            if (Timer == 20)
                for (int i = 0; i < (Death ? 5 : 3); i++)
                    Fire(ModContent.ProjectileType<SpikedBall>(), ToTarget(9f).RotatedBy((i - (Death ? 2 : 1)) * 0.3f) + new Vector2(0f, -4f), Proj(90, 105, 120));
            if (Timer >= 90)
                Next();
        }

        /// <summary>Phase 2, tous les 8 cycles : au-dessus du joueur, plonge ; le joueur proche est projeté et perd ses ailes 2 s ; puis projectiles qui retombent.</summary>
        private void Slam()
        {
            int t = (int)Timer;
            if (t < 50)
            {
                NPC.velocity = (Target.Center + new Vector2(0f, -400f) - NPC.Center) * 0.12f;
                return;
            }
            if (t < 80)
            {
                NPC.velocity = new Vector2(0f, 24f);
                if (t == 79)
                {
                    SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                    foreach (Player p in Main.player)
                        if (p.active && !p.dead && p.Distance(NPC.Center) < 400f)
                        {
                            p.velocity.Y = -10f;
                            p.GetModPlayer<SanityPlayer>().NoWings = 120;
                        }
                    for (int i = 0; i < 12; i++)
                        Fire(ModContent.ProjectileType<FallingGoo>(), new Vector2(Main.rand.NextFloat(-7f, 7f), Main.rand.NextFloat(-10f, -5f)), Proj(60, 80, 100));
                }
                return;
            }
            NPC.velocity *= 0.9f;
            if (t >= 120)
                Next();
        }

        /// <summary>Phase 2, tous les 12 cycles : 3 ({{Death|5}}) yeux sombres qui entourent le joueur.</summary>
        private void DarkEyes()
        {
            NPC.velocity *= 0.9f;
            if (Timer == 1 && Server)
                for (int i = 0; i < (Death ? 5 : 3); i++)
                    NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<SanityEye>(), 0, i, Death ? 5 : 3);
            if (Timer >= 60)
                Next();
        }

        private void Next()
        {
            Timer = 0;
            Attack = 0;
            NPC.netUpdate = true;
        }

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            // Champ de force des Chaotic Podiums : défense 9999, 99 % de réduction
            if (Shielded())
            {
                modifiers.Defense.Flat += 9999;
                modifiers.FinalDamage *= 0.01f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<Buffs.ChaosTendril>(), 600);

        public override void OnKill()
        {
            SanitySystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.HealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, hit.HitDirection * 2f, -1f, 100, default, 1.4f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = phase == 2 ? ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/DestroyerofSanity/DestroyerofSanityPhase2").Value : TextureAssets.Npc[Type].Value;
            if (Shielded())
                for (int i = 0; i < 4; i++)
                    spriteBatch.Draw(tex, NPC.Center - screenPos + (MathHelper.PiOver2 * i + Main.GlobalTimeWrappedHourly).ToRotationVector2() * 6f, null,
                        new Color(180, 80, 255, 0) * 0.5f, NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Chaotic Podium : protège le Destroyer of Sanity tant qu'il existe ; en Revengeance, tire lentement 3 lasers en éventail.
    /// [choix] 2000 PV ({{dv}} des Inventors), immobile.
    /// </summary>
    public class ChaoticPodium : ModNPC
    {
        public override void SetDefaults()
        {
            NPC.width = 60;
            NPC.height = 64;
            NPC.lifeMax = 2000;
            NPC.damage = 0;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.lifeMax = (int)(Dv.Dv(2000, 2500, 3000, 3000) * balance);

        public override void AI()
        {
            NPC.velocity = Vector2.Zero;
            NPC boss = Main.npc[(int)NPC.ai[0]];
            if (!boss.active || boss.type != ModContent.NPCType<DestroyerofSanity>())
            {
                NPC.active = false;
                return;
            }
            // Fil d'énergie vers le boss
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Vector2.Lerp(NPC.Center, boss.Center, Main.rand.NextFloat()), DustID.Shadowflame, Vector2.Zero, 100, default, 1f).noGravity = true;
            if (CalamityWorld.revenge && ++NPC.ai[1] % 150 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Player t = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
                for (int i = -1; i <= 1; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(t.Center).RotatedBy(i * 0.25f) * 6f, ModContent.ProjectileType<SanityLaser>(), Dv.ProjDamage(80, 90, 100, 100), 0f, Main.myPlayer, 0f);
            }
        }

        public override bool CheckActive() => false;
    }

    /// <summary>
    /// Sacrumentic Screamer (Expert) : comme un Dank Creeper ; toutes les {{Expert|4}}/{{Revengeance|3}} s une attaque :
    /// charge prédite, laser chargé, rempart devant le boss, onde stridente qui ignore défense et réduction.
    /// [choix] 600 PV ; onde = 15 % de la vie max.
    /// </summary>
    public class SacrumenticScreamer : ModNPC
    {
        public override void SetDefaults()
        {
            NPC.width = 44;
            NPC.height = 56;
            NPC.lifeMax = 600;
            NPC.damage = 40;
            NPC.defense = 10;
            NPC.knockBackResist = 0.3f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player t = Main.player[NPC.target];
            NPC boss = Main.npc.FirstOrDefault(n => n.active && n.type == ModContent.NPCType<DestroyerofSanity>());
            if (boss == null || t.dead)
            {
                NPC.active = false;
                return;
            }
            int every = CalamityWorld.revenge ? 180 : 240;
            int step = (int)(++NPC.ai[0] / every) % 4;
            int t0 = (int)NPC.ai[0] % every;
            bool server = Main.netMode != NetmodeID.MultiplayerClient;
            switch (step)
            {
                case 0:
                    if (t0 == 30)
                        NPC.velocity = (t.Center + t.velocity * 25f - NPC.Center).SafeNormalize(Vector2.UnitY) * 14f;
                    else if (t0 < 30)
                        NPC.velocity *= 0.9f;
                    break;
                case 1:
                    NPC.velocity *= 0.9f;
                    if (t0 == 60 && server)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(t.Center + t.velocity * 20f) * 10f, ModContent.ProjectileType<SanityLaser>(), Dv.ProjDamage(60, 70, 80, 80), 0f, Main.myPlayer, 0f);
                    break;
                case 2:
                    NPC.velocity = (boss.Center + boss.SafeDirectionTo(t.Center) * 120f - NPC.Center) * 0.1f;
                    break;
                default:
                    NPC.velocity *= 0.9f;
                    if (t0 == 40 && server)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(t.Center) * 14f, ModContent.ProjectileType<Soundwave>(), 1, 0f, Main.myPlayer);
                    break;
            }
            NPC.rotation = NPC.velocity.X * 0.05f;
        }
    }

    /// <summary>Œil sombre (phase 2) : tourne autour du joueur, tire 1/2/3 ({{Revengeance|2/4/6}}) lasers en éventail, puis fonce.</summary>
    public class SanityEye : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.ServantofCthulhu;

        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 2;

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 26;
            NPC.lifeMax = 400;
            NPC.damage = 50;
            NPC.defense = 5;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.color = new Color(60, 0, 60);
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player t = Main.player[NPC.target];
            if (t.dead || !Main.npc.Any(n => n.active && n.type == ModContent.NPCType<DestroyerofSanity>()))
            {
                NPC.active = false;
                return;
            }
            int count = (int)NPC.ai[1];
            int t0 = (int)++NPC.ai[2];
            // Une volée de lasers puis une charge, chacun son tour (un à la fois, {{Death|deux}})
            int slot = (t0 / 90) % (count + 1);
            bool mine = slot == (int)NPC.ai[0] % (count + 1);
            float angle = NPC.ai[0] / count * MathHelper.TwoPi + t0 * 0.02f;
            if (!mine)
                NPC.velocity = (t.Center + angle.ToRotationVector2() * 300f - NPC.Center) * 0.1f;
            else if (t0 % 90 == 30 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int lasers = ((t0 / 90 / (count + 1)) % 3 + 1) * (CalamityWorld.revenge ? 2 : 1);
                for (int i = 0; i < lasers; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(t.Center).RotatedBy((i - (lasers - 1) / 2f) * 0.15f) * 8f,
                        ModContent.ProjectileType<SanityLaser>(), Dv.ProjDamage(60, 70, 80, 80), 0f, Main.myPlayer, 0f);
            }
            else if (t0 % 90 == 60)
                NPC.velocity = NPC.SafeDirectionTo(t.Center) * 14f;
            NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
            if (t0 > 900)
                NPC.active = false;
        }

        public override void FindFrame(int frameHeight) => NPC.frame.Y = (int)(Main.GlobalTimeWrappedHourly * 8f) % 2 * frameHeight;
    }

    public class SanityPlayer : ModPlayer
    {
        public int NoWings;

        public override void PostUpdateEquips()
        {
            if (NoWings > 0)
            {
                NoWings--;
                Player.wingTime = 0;
                Player.wingTimeMax = 0;
            }
        }
    }

    public class SanitySystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedDestroyerofSanity"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedDestroyerofSanity");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    // ---------------------------------------------------------------- Projectiles du boss

    /// <summary>Énergie sombre : part en spirale (ai[0] = vitesse de rotation) ; ai[1] = 1 : ombre qui fonce sur le joueur. Chaos Tendril.</summary>
    public class DarkEnergy : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.ai[1] == 1f)
            {
                if (++Projectile.localAI[0] == 90)
                {
                    Player p = Main.player[Player.FindClosest(Projectile.position, 1, 1)];
                    Projectile.velocity = Projectile.SafeDirectionTo(p.Center) * 12f;
                }
            }
            else
                Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[0]) * 1.005f;
            for (int i = 0; i < 2; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 1.4f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Buffs.ChaosTendril>(), 600);
    }

    /// <summary>Laser violet : repart vers le joueur ai[0] fois (toutes les 45 images).</summary>
    public class SanityLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.EyeLaser;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (Projectile.ai[0] > 0f && ++Projectile.localAI[0] % 90 == 0)
            {
                Projectile.ai[0]--;
                Player p = Main.player[Player.FindClosest(Projectile.position, 1, 1)];
                Projectile.velocity = Projectile.SafeDirectionTo(p.Center) * Projectile.velocity.Length();
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 80, 255, 0);
    }

    /// <summary>Pointe qui tombe et explose sur les blocs ; ai[0] = rebonds (phase 2 : 2, vers le joueur à chaque rebond).</summary>
    public class SanitySpike : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Stinger;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 400;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.2f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0]-- > 0f)
            {
                Player p = Main.player[Player.FindClosest(Projectile.position, 1, 1)];
                Projectile.velocity = Projectile.SafeDirectionTo(p.Center) * 9f + new Vector2(0f, -4f);
                return false;
            }
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f }, Projectile.Center);
            for (int i = 0; i < 10; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Blood, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.3f);
        }
    }

    /// <summary>Ligne blanche croisée : prévient 60 images, puis le mirage la tranche (blesse 20 images).</summary>
    public class SanityLine : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public const float Half = 1200f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 80;
            Projectile.tileCollide = false;
        }

        public override void AI() => Projectile.localAI[0]++;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.localAI[0] < 60)
                return false;
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - Projectile.velocity * Half, Projectile.Center + Projectile.velocity * Half, 14f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            bool cutting = Projectile.localAI[0] >= 60;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Projectile.velocity * Half - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                (cutting ? new Color(255, 60, 120) : Color.White) * (cutting ? 0.9f : 0.4f), Projectile.velocity.ToRotation(), new Vector2(0f, 0.5f),
                new Vector2(Half * 2f, cutting ? 10f : 2f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Boule d'ombre renforcée : éclate en 4 ({{Death|6}}) énergies qui finissent en piliers noirs (phase 2 : Confused).</summary>
    public class ShadowOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 70;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.velocity = Projectile.velocity.RotatedBy(0.04f);
            for (int i = 0; i < 3; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(12f, 12f), DustID.Shadowflame, Vector2.Zero, 100, default, 1.8f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Projectile.ai[0] == 2f)
                target.AddBuff(BuffID.Confused, Main.expertMode ? 240 : 120);
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int n = CalamityWorld.death ? 6 : 4;
            for (int i = 0; i < n; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / n).ToRotationVector2() * 5f, ModContent.ProjectileType<PillarSeed>(),
                    Projectile.damage, 0f, Main.myPlayer, Projectile.ai[0]);
        }
    }

    /// <summary>Énergie qui tourne puis devient un pilier vertical (phase 2 : Obstructed 5 s).</summary>
    public class PillarSeed : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = false;
        }

        private bool Pillar => Projectile.timeLeft < 50;

        public override void AI()
        {
            if (!Pillar)
            {
                Projectile.velocity = Projectile.velocity.RotatedBy(0.05f) * 0.98f;
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, default, 1.3f).noGravity = true;
            }
            else
            {
                Projectile.velocity = Vector2.Zero;
                for (int i = 0; i < 4; i++)
                    Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-10f, 10f), Main.rand.NextFloat(-500f, 500f)), DustID.Smoke, Vector2.Zero, 200, Color.Black, 1.6f).noGravity = true;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
            => Pillar ? targetHitbox.Intersects(new Rectangle((int)Projectile.Center.X - 14, (int)Projectile.Center.Y - 500, 28, 1000)) : projHitbox.Intersects(targetHitbox);

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Projectile.ai[0] == 2f)
                target.AddBuff(BuffID.Obstructed, 300);
        }
    }

    /// <summary>Explosif semé pendant la charge : explose au bout d'une seconde.</summary>
    public class SanityMine : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SpikyBallTrap;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f }, Projectile.Center);
            Projectile.Resize(90, 90);
            for (int i = 0; i < 15; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.5f).noGravity = true;
            Projectile.Damage();
        }
    }

    /// <summary>Laser sombre chercheur (fin de la charge) : Chaos Tendril.</summary>
    public class TrackingLaser : SanityLaser
    {
        public override void AI()
        {
            Player p = Main.player[Player.FindClosest(Projectile.position, 1, 1)];
            if (Projectile.timeLeft > 180)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 9f, 0.04f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Buffs.ChaosTendril>(), 600);

        public override Color? GetAlpha(Color lightColor) => new Color(80, 0, 80, 0);
    }

    /// <summary>Boule à pointes lancée en cloche : projette le joueur même avec l'immunité au recul.</summary>
    public class SpikedBall : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SpikyBallTrap;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 26;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.scale = 1.6f;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
            Projectile.rotation += Projectile.velocity.X * 0.05f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.6f;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 14f;
    }

    /// <summary>Projectile qui retombe après l'écrasement, reste un moment au sol.</summary>
    public class FallingGoo : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BloodShot;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
        }

        public override void AI() => Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }
    }

    /// <summary>Onde stridente du Sacrumentic Screamer : 15 % de la vie max, sans défense ni réduction.</summary>
    public class Soundwave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            for (int i = 0; i < 3; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(15f, 15f), DustID.Smoke, Vector2.Zero, 100, Color.Pink, 1f).noGravity = true;
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.SourceDamage.Base = target.statLifeMax2 * 0.15f;
            modifiers.ScalingArmorPenetration += 1f;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Chaos Tendril (Destroyer of Sanity) : « jusqu'à ce que le joueur tombe à 1 % de vie ». [choix] -20 PV/s, jamais
    /// mortel : s'arrête à 1 % de la vie max.
    /// </summary>
    public class ChaosTendril : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/ChaosTendril";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.buffTime[buffIndex] = 2;
            if (player.statLife <= player.statLifeMax2 / 100)
            {
                player.DelBuff(buffIndex);
                buffIndex--;
                return;
            }
            if (player.lifeRegen > 0)
                player.lifeRegen = 0;
            player.lifeRegenTime = 0;
            player.lifeRegen -= 40;
        }
    }
}

namespace CalamityFandom.Content.Items.SummonItems
{
    /// <summary>
    /// Wiki : Fleshly Horn.txt — invoque le Destroyer of Sanity dans le Crimson ou la Corruption ; non consommé. Après le
    /// Wall of Flesh, il pourrit et ne sert plus si le Destroyer of Sanity n'a pas été vaincu avant (page du boss : on peut le
    /// rappeler après le Wall of Flesh s'il a déjà été vaincu).
    /// </summary>
    public class FleshlyHorn : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 11;
        }

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 32;
            Item.useTime = Item.useAnimation = 100;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ItemRarityID.LightRed;
            Item.value = 0;
        }

        public static bool Rotten => Main.hardMode && !NPCs.DestroyerofSanity.SanitySystem.Downed;

        public override bool CanUseItem(Player player) => !Rotten && (player.ZoneCrimson || player.ZoneCorrupt)
            && !NPC.AnyNPCs(ModContent.NPCType<NPCs.DestroyerofSanity.DestroyerofSanity>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            SoundEngine.PlaySound(SoundID.Item113, player.Center);
            int type = ModContent.NPCType<NPCs.DestroyerofSanity.DestroyerofSanity>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }

        public override Color? GetAlpha(Color lightColor) => Rotten ? lightColor.MultiplyRGB(new Color(120, 140, 90)) : null;
    }
}
