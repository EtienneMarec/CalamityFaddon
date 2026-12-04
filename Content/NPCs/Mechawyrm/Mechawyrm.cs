using System;
using System.IO;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Mechawyrm
{
    /// <summary>
    /// Wiki : Mechawyrm.txt — mini-boss Godseeker de la Martian Madness d'après The Starborn Moth (vague 8, puis vagues
    /// suivantes avec moins de vie), appelable hors de l'événement par l'Interplanetary Worm Food (page Martian Boss
    /// Summoning Items). Ver volant de 75 segments, vie commune 700 000 / 950 000 (450 000 / 600 500 après la vague 8),
    /// insensible à tous les debuffs, 25 platine. Tête : 15 défense, 25 % DR, contact 150 (dégâts à la défense, Embers of
    /// Duality 5 s), Deimian Fire 70 (Embers 2 s). Corps : 50 défense, 50 % DR, contact 65, God Slayer Fireball 55 (God
    /// Slayer Inferno 2 s), Holy Spear 60 (Holy Flames 2,5 s), Celestial Beam 75 (Holy Flames 2,5 s, God Slayer Inferno 2 s).
    /// Queue : 40 défense, 45 % DR, contact 65. Quatre attaques : poursuite rapide avec une charge toutes les 5 s ;
    /// poursuite lente, bouche ouverte près du joueur et grande gerbe de Deimian Fire ; au-dessus du joueur, pluie de Holy
    /// Spears et de God Slayer Fireballs depuis les segments ; cercle autour du joueur et Celestial Beams depuis les segments.
    /// Butin de la page (WikiLoot).
    /// [choix] Durées, vitesses, nombre de projectiles ; « boost » lu comme +X % par difficulté (Expert, Revengeance, Death).
    /// Pas de Taming : mini-boss d'événement.
    /// </summary>
    [AutoloadBossHead]
    public class MechawyrmHead : ModNPC
    {
        public const int Segments = 75;

        /// <summary>Vie réduite des vagues après la 8 (mise par la Martian Madness avant l'apparition).</summary>
        public static bool SpawnReduced;

        public enum State { Chase, Mouth, Rain, Circle }

        public State state;
        public int timer;
        private int charge;
        private bool reduced;

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public static int Boost(int baseDamage, float boost) => Dv.Dv(baseDamage, (int)(baseDamage * (1f + boost)), (int)(baseDamage * (1f + 2f * boost)), (int)(baseDamage * (1f + 3f * boost)));
        public static int FireDamage => Dv.ProjDamage(Boost(70, 0.125f), Boost(70, 0.125f), Boost(70, 0.125f), Boost(70, 0.125f));
        public static int FireballDamage => Dv.ProjDamage(Boost(55, 0.125f), Boost(55, 0.125f), Boost(55, 0.125f), Boost(55, 0.125f));
        public static int SpearDamage => Dv.ProjDamage(Boost(60, 0.125f), Boost(60, 0.125f), Boost(60, 0.125f), Boost(60, 0.125f));
        public static int BeamDamage => Dv.ProjDamage(Boost(75, 0.125f), Boost(75, 0.125f), Boost(75, 0.125f), Boost(75, 0.125f));

        public static int Life(bool reduced) => reduced ? Dv.Dv(450000, 600500, 600500, 600500) : Dv.Dv(700000, 950000, 950000, 950000);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = NPC.height = 80;
            NPC.lifeMax = 700000;
            NPC.damage = 150;
            NPC.defense = 15;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(platinum: 25);
            NPC.npcSlots = 10f;
            NPC.netAlways = true;
            NPC.Calamity().DR = 0.25f;
            NPC.Calamity().canBreakPlayerDefense = true;
            if (!Main.dedServ)
                Music = MusicID.OtherworldlyBoss1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Life(false) * balance);
            NPC.damage = Boost(150, 0.25f);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions.Martian,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.MechawyrmHead.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write(timer);
            writer.Write(charge);
            writer.Write(reduced);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            charge = reader.ReadInt32();
            reduced = reader.ReadBoolean();
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Zombie100, NPC.Center);
            if (!Server)
                return;
            if ((SpawnReduced || (Common.Events.MartianWaves.Active && Common.Events.MartianWaves.Wave > 8)))
            {
                reduced = true;
                SpawnReduced = false;
                float ratio = Life(true) / (float)Life(false);
                NPC.lifeMax = Math.Max(1, (int)(NPC.lifeMax * ratio));
                NPC.life = NPC.lifeMax;
            }
            int previous = NPC.whoAmI;
            for (int i = 1; i < Segments; i++)
            {
                int type = i == Segments - 1 ? ModContent.NPCType<MechawyrmTail>() : ModContent.NPCType<MechawyrmBody>();
                int segment = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, 0f, previous, NPC.whoAmI, i);
                if (segment >= Main.maxNPCs)
                    break;
                Main.npc[segment].realLife = NPC.whoAmI;
                Main.npc[segment].lifeMax = NPC.lifeMax;
                Main.npc[segment].life = NPC.life;
                Main.npc[segment].netUpdate = true;
                previous = segment;
            }
            NPC.netUpdate = true;
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player p = Target;
            if (!p.active || p.dead)
            {
                NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.5f, 30f);
                NPC.EncourageDespawn(60);
                NPC.rotation = NPC.velocity.ToRotation();
                return;
            }
            Lighting.AddLight(NPC.Center, 0.6f, 0.7f, 0.3f);
            timer++;
            switch (state)
            {
                case State.Chase:
                    if (charge > 0)
                        charge--;
                    else
                        Steer(p.Center, 20f, 0.05f);
                    if (timer % 300 == 150)
                    {
                        NPC.velocity = NPC.SafeDirectionTo(p.Center) * 34f;
                        charge = 45;
                        SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
                    }
                    if (timer >= 600)
                        Switch(State.Mouth);
                    break;
                case State.Mouth:
                    Steer(p.Center, 10f, 0.04f);
                    if (NPC.Distance(p.Center) < 480f && timer % 50 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Item34, NPC.Center);
                        if (Server)
                            for (int i = -5; i <= 5; i++)
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedBy(i * 0.11f) * 13f,
                                    ModContent.ProjectileType<DeimianFire>(), FireDamage, 0f, Main.myPlayer);
                    }
                    if (timer >= 480)
                        Switch(State.Rain);
                    break;
                case State.Rain:
                    if (timer == 1)
                        SoundEngine.PlaySound(SoundID.Item120, NPC.Center);
                    Steer(p.Center + new Vector2((float)Math.Sin(timer * 0.02f) * 900f, -560f), 24f, 0.08f);
                    if (timer >= 480)
                        Switch(State.Circle);
                    break;
                case State.Circle:
                    Steer(p.Center + (timer * 0.03f).ToRotationVector2() * 760f, 28f, 0.12f);
                    if (timer >= 540)
                        Switch(State.Chase);
                    break;
            }
            NPC.rotation = NPC.velocity.ToRotation();
        }

        private void Steer(Vector2 where, float speed, float turn)
        {
            Vector2 want = (where - NPC.Center).SafeNormalize(Vector2.UnitX) * speed;
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, turn);
            if (NPC.velocity.Length() < speed * 0.6f)
                NPC.velocity = NPC.velocity.SafeNormalize(want.SafeNormalize(Vector2.UnitX)) * speed * 0.6f;
        }

        private void Switch(State s)
        {
            state = s;
            timer = 0;
            charge = 0;
            NPC.netUpdate = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<EmbersOfDuality>(), 300);

        public override void BossLoot(ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.SupremeHealingPotion>();

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => MechawyrmBody.Draw(NPC, spriteBatch, screenPos, drawColor);
    }

    /// <summary>Segment : suit le précédent (ai[1]), tête ai[2], rang ai[3] ; tire selon l'attaque de la tête.</summary>
    public class MechawyrmBody : ModNPC
    {
        protected virtual float Spacing => 58f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 54;
            NPC.lifeMax = 700000;
            NPC.damage = 65;
            NPC.defense = 50;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.dontCountMe = true;
            NPC.netAlways = true;
            NPC.Calamity().DR = 0.5f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.damage = MechawyrmHead.Boost(65, 0.125f);

        public override bool CheckActive() => false;

        public override void AI()
        {
            NPC previous = Main.npc[(int)NPC.ai[1]];
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (!head.active || head.ModNPC is not MechawyrmHead worm || !previous.active)
            {
                NPC.life = 0;
                NPC.active = false;
                return;
            }
            Vector2 toPrevious = previous.Center - NPC.Center;
            NPC.rotation = toPrevious.ToRotation();
            float gap = previous.ModNPC is MechawyrmHead ? 84f : Spacing;
            NPC.Center = previous.Center - toPrevious.SafeNormalize(Vector2.UnitX) * gap;
            NPC.velocity = Vector2.Zero;
            if (this is MechawyrmTail || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int rank = (int)NPC.ai[3];
            Player p = Main.player[head.target];
            if (!p.active || p.dead)
                return;
            // Pluie : Holy Spears et God Slayer Fireballs vers le bas, depuis des segments qui changent
            if (worm.state == MechawyrmHead.State.Rain && worm.timer > 60 && worm.timer % 12 == 0 && (rank + worm.timer / 12) % 9 == 0)
            {
                bool spear = rank % 2 == 0;
                Vector2 vel = new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), spear ? 11f : 7f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
                    spear ? ModContent.ProjectileType<MechawyrmHolySpear>() : ModContent.ProjectileType<GodSlayerFireball>(),
                    spear ? MechawyrmHead.SpearDamage : MechawyrmHead.FireballDamage, 0f, Main.myPlayer);
                SoundEngine.PlaySound(spear ? SoundID.Item105 : SoundID.Item12, NPC.Center);
            }
            // Cercle : Celestial Beams vers le joueur
            if (worm.state == MechawyrmHead.State.Circle && worm.timer > 60 && worm.timer % 45 == 0 && (rank + worm.timer / 45) % 7 == 0
                && NPC.Distance(p.Center) < 1400f)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 14f,
                    ModContent.ProjectileType<MechawyrmBeam>(), MechawyrmHead.BeamDamage, 0f, Main.myPlayer);
                SoundEngine.PlaySound(SoundID.Item91, NPC.Center);
            }
        }

        /// <summary>Les images du wiki regardent vers la gauche : demi-tour pour suivre la rotation.</summary>
        public static bool Draw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[npc.type].Value;
            float rot = npc.rotation + MathHelper.Pi;
            SpriteEffects fx = Math.Abs(MathHelper.WrapAngle(npc.rotation)) < MathHelper.PiOver2 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            spriteBatch.Draw(tex, npc.Center - screenPos, null, npc.GetAlpha(drawColor), rot, tex.Size() / 2f, npc.scale, fx, 0f);
            return false;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => Draw(NPC, spriteBatch, screenPos, drawColor);
    }

    public class MechawyrmTail : MechawyrmBody
    {
        protected override float Spacing => 62f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.defense = 40;
            NPC.Calamity().DR = 0.45f;
        }
    }

    /// <summary>Deimian Fire : flamme céleste de la bouche, Embers of Duality 2 s.</summary>
    public class DeimianFire : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/HolyFire2Night";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.velocity *= 0.985f;
            if (Projectile.timeLeft < 20)
                Projectile.Opacity = Projectile.timeLeft / 20f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<EmbersOfDuality>(), 120);

        public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 240) * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle frame = tex.Frame(1, 4, 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2f, 1.1f, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>Holy Spear tombée d'un segment (image de Calamity), Holy Flames 2,5 s.</summary>
    public class MechawyrmHolySpear : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/HolySpear";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 150);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>God Slayer Fireball : boule de feu violette et cyan, God Slayer Inferno 2 s.</summary>
    public class GodSlayerFireball : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.05f, 12f);
            Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.9f);
            if (Main.dedServ)
                return;
            for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), DustID.RainbowMk2, -Projectile.velocity * 0.1f, 0,
                    Main.rand.NextBool() ? new Color(200, 80, 255) : new Color(80, 230, 255), 1.3f);
                d.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 120);
    }

    /// <summary>Celestial Beam d'un segment : trait rapide, Holy Flames 2,5 s et God Slayer Inferno 2 s.</summary>
    public class MechawyrmBeam : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DeathLaser;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
            Projectile.extraUpdates = 1;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 150);
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 120);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 150, 230, 0);
    }
}
