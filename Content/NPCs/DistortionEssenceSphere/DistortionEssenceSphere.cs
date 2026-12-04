using System;
using System.IO;
using CalamityFandom.Content.Legacy.NPCs.DevourerofGods;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.DistortionEssenceSphere
{
    /// <summary>
    /// Wiki : Distortion Essence Sphere.txt — mini-boss Godseeker de la Martian Madness d'après The Starborn Moth (vague 5,
    /// puis vagues suivantes avec moins de vie), appelable hors de l'événement par le Cosmic Entangler (page Martian Boss
    /// Summoning Items). 125 000 / 175 000 PV (70 000 / 100 000 après la vague 5), 35 défense, 33,33 % DR, pas de contact,
    /// 15 platine ; immunisée à Confused, God Slayer Inferno, Whispering Death. Attaques de la page : un Cosmic Guardian (2 au
    /// plus, ils tournent autour d'elle) puis ruées vers le joueur ; salves de 8 / 10 Laser Beams en étoile en s'approchant ;
    /// recul et Black Hole qui chasse le joueur 3 s puis éclate en 12 / 16 Laser Beams ; approche lente et 3 / 4 lignes qui
    /// deviennent au bout de 1,5 / 1 s des Deathbeams qui tournent dans le sens des aiguilles d'une montre. Laser Beams 75,
    /// Black Hole 100, Deathbeams 150 (« boost » +25 % par difficulté) ; God Slayer Inferno 3 s, Whispering Death 2 s
    /// (Deathbeams, Black Hole). Butin de la page (WikiLoot).
    /// [choix] Rythme, vitesses, durées ; pas de Taming (mini-boss d'événement).
    /// </summary>
    [AutoloadBossHead]
    public class DistortionEssenceSphere : ModNPC
    {
        /// <summary>Vie réduite des vagues après la 5 (mise par la Martian Madness avant l'apparition).</summary>
        public static bool SpawnReduced;

        private enum State { Guardian, Lasers, BlackHole, Deathbeams }

        private State state;
        private int timer, step;
        private bool reduced;

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public static int LaserDamage => Dv.ProjDamage(Boost(75), Boost(75), Boost(75), Boost(75));
        public static int HoleDamage => Dv.ProjDamage(Boost(100), Boost(100), Boost(100), Boost(100));
        public static int BeamDamage => Dv.ProjDamage(Boost(150), Boost(150), Boost(150), Boost(150));
        private static int Boost(int d) => Mechawyrm.MechawyrmHead.Boost(d, 0.25f);

        public static int Life(bool reduced) => reduced ? Dv.Dv(70000, 100000, 100000, 100000) : Dv.Dv(125000, 175000, 175000, 175000);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<GodSlayerInferno>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<WhisperingDeath>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 140;
            NPC.height = 92;
            NPC.lifeMax = 125000;
            NPC.damage = 0;
            NPC.defense = 35;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit53;
            NPC.DeathSound = SoundID.NPCDeath56;
            NPC.value = Item.buyPrice(platinum: 15);
            NPC.npcSlots = 10f;
            NPC.Calamity().DR = 1f / 3f;
            if (!Main.dedServ)
                Music = MusicID.OtherworldlyBoss1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Life(false) * balance);
            NPC.damage = 0;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions.Martian,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.DistortionEssenceSphere.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write(timer);
            writer.Write(step);
            writer.Write(reduced);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            step = reader.ReadInt32();
            reduced = reader.ReadBoolean();
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath10, NPC.Center);
            if (Server && (SpawnReduced || (Common.Events.MartianWaves.Active && Common.Events.MartianWaves.Wave > 5)))
            {
                reduced = true;
                SpawnReduced = false;
                NPC.lifeMax = Math.Max(1, (int)(NPC.lifeMax * (Life(true) / (float)Life(false))));
                NPC.life = NPC.lifeMax;
                NPC.netUpdate = true;
            }
        }

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target == 255 || Target.dead || !Target.active)
            {
                NPC.TargetClosest();
                if (Target.dead || !Target.active)
                {
                    NPC.velocity.Y -= 0.4f;
                    NPC.EncourageDespawn(10);
                    return;
                }
            }
            Player p = Target;
            Lighting.AddLight(NPC.Center, 0.6f, 0.2f, 0.6f);
            timer++;
            switch (state)
            {
                case State.Guardian: Guardian(p); break;
                case State.Lasers: Lasers(p); break;
                case State.BlackHole: BlackHole(p); break;
                case State.Deathbeams: Deathbeams(p); break;
            }
            NPC.rotation = NPC.velocity.X * 0.02f;
        }

        private void Switch(State s)
        {
            state = s;
            timer = 0;
            step = 0;
            NPC.netUpdate = true;
        }

        private void MoveTo(Vector2 where, float speed, float inertia)
        {
            Vector2 want = (where - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(where) / 8f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, inertia);
        }

        private void Star(int count, float speed, float offset, Vector2 from)
        {
            if (!Server)
                return;
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), from, (MathHelper.TwoPi * i / count + offset).ToRotationVector2() * speed,
                    ModContent.ProjectileType<DistortionLaser>(), LaserDamage, 0f, Main.myPlayer);
        }

        /// <summary>Un Cosmic Guardian (2 au plus autour d'elle), puis trois ruées vers le joueur.</summary>
        private void Guardian(Player p)
        {
            if (timer == 1)
            {
                int alive = 0;
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.ModNPC is CosmicGuardianHead g && g.mode == CosmicGuardianHead.Mode.Orbit && (int)n.ai[1] == NPC.whoAmI)
                        alive++;
                if (alive < 2)
                {
                    CosmicGuardianHead.Spawn(NPC.GetSource_FromAI(), NPC.Center, CosmicGuardianHead.Mode.Orbit, NPC.whoAmI);
                    SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                }
            }
            int t = (timer - 40) % 70;
            if (timer < 40)
                NPC.velocity *= 0.9f;
            else if (t == 0)
            {
                NPC.velocity = NPC.SafeDirectionTo(p.Center) * 22f;
                SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
            }
            else if (t > 40)
                NPC.velocity *= 0.9f;
            if (timer >= 40 + 70 * 3)
                Switch(State.Lasers);
        }

        /// <summary>Salves de Laser Beams en étoile en s'approchant.</summary>
        private void Lasers(Player p)
        {
            MoveTo(p.Center, 6f, 0.05f);
            if (timer % 45 == 0)
            {
                Star(Dv.Dv(8, 10, 10, 10), 9f, step * 0.25f, NPC.Center);
                SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
                step++;
            }
            if (timer >= 45 * 5 + 20)
                Switch(State.BlackHole);
        }

        /// <summary>Recule, crée un Black Hole qui chasse le joueur 3 s puis éclate en Laser Beams.</summary>
        private void BlackHole(Player p)
        {
            if (timer < 30)
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionFrom(p.Center) * 16f, 0.2f);
            else
                NPC.velocity *= 0.92f;
            if (timer == 30 && Server)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 4f,
                    ModContent.ProjectileType<DistortionBlackHole>(), HoleDamage, 0f, Main.myPlayer, Dv.Dv(12, 16, 16, 16));
                SoundEngine.PlaySound(SoundID.Item117, NPC.Center);
            }
            if (timer >= 30 + 180 + 60)
                Switch(State.Deathbeams);
        }

        /// <summary>Approche lente ; 3 / 4 lignes qui deviennent des Deathbeams tournant dans le sens des aiguilles d'une montre.</summary>
        private void Deathbeams(Player p)
        {
            MoveTo(p.Center, 2.5f, 0.04f);
            if (timer == 20 && Server)
            {
                int count = Dv.Dv(3, 4, 4, 4);
                float start = NPC.SafeDirectionTo(p.Center).ToRotation() + MathHelper.Pi / count;
                int warn = Main.expertMode ? 60 : 90;
                for (int i = 0; i < count; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DistortionDeathbeam>(),
                        BeamDamage, 0f, Main.myPlayer, warn, start + MathHelper.TwoPi * i / count, NPC.whoAmI);
                SoundEngine.PlaySound(SoundID.Item72, NPC.Center);
            }
            if (timer >= 20 + 90 + 240 + 30)
                Switch(State.Guardian);
        }

        public override void BossLoot(ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.SupremeHealingPotion>();

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 50 : 3); i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, (int)CalamityMod.Dusts.CalamityDusts.PurpleCosmilite, hit.HitDirection * 2f, -1f, 100, default, 1.6f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            float pulse = 1f + 0.03f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.4f)), NPC.rotation, tex.Size() / 2f,
                new Vector2(pulse, 2f - pulse), SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Laser Beam : trait violet, God Slayer Inferno 3 s.</summary>
    public class DistortionLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DeathLaser;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 180);

        public override Color? GetAlpha(Color lightColor) => new Color(220, 90, 255, 0);
    }

    /// <summary>Black Hole : chasse le joueur 3 s puis éclate en Laser Beams (ai0 = nombre) ; Whispering Death 2 s.</summary>
    public class DistortionBlackHole : ModProjectile
    {
        public override string Texture => "CalamityMod/ExtraTextures/BasicCircle";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 70;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
            if (p.active && !p.dead)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 9f, 0.04f);
            Projectile.rotation += 0.2f;
            Lighting.AddLight(Projectile.Center, 0.4f, 0.1f, 0.5f);
            if (!Main.dedServ)
            {
                Vector2 at = Projectile.Center + Main.rand.NextVector2CircularEdge(90f, 90f);
                Dust d = Dust.NewDustPerfect(at, (int)CalamityMod.Dusts.CalamityDusts.PurpleCosmilite, (Projectile.Center - at) * 0.06f, 100, default, 1.2f);
                d.noGravity = true;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<WhisperingDeath>(), 120);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath56, Projectile.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int count = Math.Max(1, (int)Projectile.ai[0]);
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / count).ToRotationVector2() * 8f,
                    ModContent.ProjectileType<DistortionLaser>(), DistortionEssenceSphere.LaserDamage, 0f, Main.myPlayer);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 at = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(tex, at, null, new Color(180, 60, 255, 0) * 0.7f, 0f, tex.Size() / 2f, 110f / tex.Width, SpriteEffects.None);
            Main.EntitySpriteDraw(tex, at, null, Color.Black, 0f, tex.Size() / 2f, 70f / tex.Width, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Ligne puis Deathbeam : ai0 = annonce, ai1 = angle, ai2 = sphère ; tourne dans le sens des aiguilles d'une montre
    /// pendant 4 s ; Whispering Death 2 s.
    /// </summary>
    public class DistortionDeathbeam : ModProjectile
    {
        private const float Length = 2200f, Width = 40f;
        private const int FireTime = 240;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private int Age => (int)Projectile.localAI[0];
        private bool Firing => Age >= (int)Projectile.ai[0];
        private Vector2 End => Projectile.Center + Projectile.ai[1].ToRotationVector2() * Length;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            NPC owner = Main.npc[Math.Clamp((int)Projectile.ai[2], 0, Main.maxNPCs - 1)];
            if (!owner.active || owner.ModNPC is not DistortionEssenceSphere)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = owner.Center;
            Projectile.localAI[0]++;
            if (Age == (int)Projectile.ai[0])
                SoundEngine.PlaySound(SoundID.Zombie104, Projectile.Center);
            if (Firing)
                Projectile.ai[1] += 0.012f; // sens des aiguilles d'une montre (y vers le bas)
            if (Age >= (int)Projectile.ai[0] + FireTime)
                Projectile.Kill();
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Firing)
                return false;
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, Width, ref _);
        }

        public override bool CanHitPlayer(Player target) => Firing;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<WhisperingDeath>(), 120);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 start = Projectile.Center - Main.screenPosition;
            float rot = Projectile.ai[1];
            if (!Firing)
            {
                float a = 0.3f + 0.5f * Age / Math.Max(1f, Projectile.ai[0]);
                Main.EntitySpriteDraw(px, start, new Rectangle(0, 0, 1, 1), new Color(220, 90, 255, 0) * a, rot, new Vector2(0f, 0.5f), new Vector2(Length, 3f), SpriteEffects.None, 0);
                return false;
            }
            Main.EntitySpriteDraw(px, start, new Rectangle(0, 0, 1, 1), new Color(170, 60, 255, 0) * 0.9f, rot, new Vector2(0f, 0.5f), new Vector2(Length, Width), SpriteEffects.None, 0);
            Main.EntitySpriteDraw(px, start, new Rectangle(0, 0, 1, 1), new Color(255, 220, 255, 0), rot, new Vector2(0f, 0.5f), new Vector2(Length, Width * 0.35f), SpriteEffects.None, 0);
            return false;
        }
    }
}
