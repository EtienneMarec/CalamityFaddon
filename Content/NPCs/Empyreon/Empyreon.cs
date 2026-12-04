using System;
using System.IO;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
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

namespace CalamityFandom.Content.NPCs.Empyreon
{
    /// <summary>
    /// Wiki : Empyreon.txt — mini-boss Godseeker de la Martian Madness d'après The Starborn Moth (vague 12), appelable à la
    /// surface hors de l'événement par l'Astral Communicator. 400 000 / 600 000 / 725 000 PV, 75 défense, 25 % DR, pas de
    /// dégâts de contact, 35 platine ; immunités de l'infobox. Une Celestial Energy toutes les 2 s (4 au plus) qui tourne
    /// autour de lui. Joueur à 40 blocs ou plus : enragé (attaque deux fois plus vite). Cinq attaques dans l'ordre de la page :
    /// cercles de Celestial Bolts en tournant autour du joueur (Martian Rockets en Revengeance) ; deux téléportations annoncées
    /// par un portail (au-dessus puis en dessous), deux Celestial Blasts à chaque fois (l'un vise où va le joueur), qui
    /// éclatent en Celestial Flares (roquettes autour de lui en Expert) ; téléportation à gauche ou à droite, deux Lightning
    /// Orbs (vers le joueur et à l'opposé) puis un long jet de Celestial Fire ; quatre lignes (visée anticipée, directe, et
    /// leurs opposées) qui deviennent des Celestial Beams (Embers of Duality 2 s) et lâchent des flares chercheuses (traits
    /// vers le joueur en Expert) ; Celestial Bombs près du joueur qui éclatent en 2 / 4 / 6 flares (et 3 / 4 Saucer Scraps
    /// en Expert). Expert, sous 10 % : immobile, huit lignes (une sur le joueur) en Celestial Deathbeams (Embers 3 s) et
    /// cercles de douze traits, toutes les 3 s (2 s en Death), plus de Celestial Energies. À sa mort, la Martian Madness
    /// s'arrête. Butin de la page (WikiLoot). Musique : Boss 1 (Otherworldly).
    /// [choix] Rythme, vitesses, rayons ; « boost » de Celestial Fire lu +12,5 % par difficulté. Pas de Taming : mini-boss
    /// d'événement (la page Taming n'en a aucun).
    /// </summary>
    [AutoloadBossHead]
    public class Empyreon : ModNPC
    {
        private const float EnrageDistance = 40 * 16f;

        private enum State { Bolts, Teleports, Lightning, Lines, Bombs, Desperation }

        private State state;
        private int timer, step, energyTimer;
        private Vector2 aim;
        private bool telegraph;

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        private static bool Expert => Main.expertMode;
        public bool Desperate => state == State.Desperation;

        public static int BoltDamage => Dv.ProjDamage(110, 175, 184, 184);
        public static int RocketDamage => Dv.ProjDamage(200, 200, 200, 200);
        public static int BlastDamage => Dv.ProjDamage(150, 225, 250, 250);
        public static int FlareDamage => Dv.ProjDamage(90, 150, 170, 190);
        public static int OrbDamage => Dv.ProjDamage(125, 200, 215, 215);
        public static int FireDamage => Dv.ProjDamage(95, 107, 119, 131);
        public static int BeamDamage => Dv.ProjDamage(150, 225, 250, 250);
        public static int BombDamage => Dv.ProjDamage(125, 205, 212, 212);
        public static int ScrapDamage => Dv.ProjDamage(90, 150, 170, 170);
        public static int DeathbeamDamage => Dv.ProjDamage(200, 350, 350, 350);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Electrified] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<PearlAura>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<GodSlayerInferno>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<HolyFlames>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Nightwither>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<EmbersOfDuality>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 180;
            NPC.height = 80;
            NPC.lifeMax = 400000;
            NPC.damage = 0;
            NPC.defense = 75;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(platinum: 35);
            NPC.npcSlots = 15f;
            NPC.Calamity().DR = 0.25f;
            if (!Main.dedServ)
                Music = MusicID.OtherworldlyBoss1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(400000, 600000, 725000, 725000) * balance);
            NPC.damage = 0;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions.Martian,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Empyreon.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write(timer);
            writer.Write(step);
            writer.Write(energyTimer);
            writer.WriteVector2(aim);
            writer.Write(telegraph);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            step = reader.ReadInt32();
            energyTimer = reader.ReadInt32();
            aim = reader.ReadVector2();
            telegraph = reader.ReadBoolean();
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(SoundID.NPCDeath7, NPC.Center);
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
            Lighting.AddLight(NPC.Center, 0.5f, 0.7f, 1f);
            NPC.rotation = NPC.velocity.X * 0.02f;

            if (Expert && !Desperate && NPC.life < NPC.lifeMax * 0.1f && Server)
            {
                Switch(State.Desperation);
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
            }
            if (!Desperate && Server && ++energyTimer >= 120)
            {
                energyTimer = 0;
                SpawnEnergy();
            }

            // « drastically increasing its attack speed » : l'attaque avance deux fois par image
            bool enraged = NPC.Distance(p.Center) >= EnrageDistance && !Desperate;
            if (enraged && Main.GameUpdateCount % 60 == 0 && !Main.dedServ)
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
            for (int i = 0; i < (enraged ? 2 : 1); i++)
                Attack(p);
        }

        private void Attack(Player p)
        {
            timer++;
            switch (state)
            {
                case State.Bolts: Bolts(p); break;
                case State.Teleports: Teleports(p); break;
                case State.Lightning: Lightning(p); break;
                case State.Lines: Lines(p); break;
                case State.Bombs: Bombs(p); break;
                case State.Desperation: Desperation(p); break;
            }
        }

        private void Switch(State s)
        {
            state = s;
            timer = 0;
            step = 0;
            telegraph = false;
            NPC.netUpdate = true;
        }

        private void Next() => Switch(state == State.Bombs ? State.Bolts : state + 1);

        private void MoveTo(Vector2 where, float speed, float inertia)
        {
            Vector2 want = (where - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(where) / 8f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, inertia);
        }

        private Vector2 Predict(Player p, float speed) => p.Center + p.velocity * (NPC.Distance(p.Center) / speed);

        private int Shoot(Vector2 at, Vector2 vel, int type, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f)
            => Server ? Projectile.NewProjectile(NPC.GetSource_FromAI(), at, vel, type, damage, 0f, Main.myPlayer, ai0, ai1, ai2) : -1;

        private void Ring(int count, float speed, float offset)
        {
            for (int i = 0; i < count; i++)
                Shoot(NPC.Center, (MathHelper.TwoPi * i / count + offset).ToRotationVector2() * speed, ModContent.ProjectileType<PortalBolt>(), BoltDamage);
        }

        private void Rockets(int count)
        {
            for (int i = 0; i < count; i++)
                Shoot(NPC.Center, (MathHelper.TwoPi * i / count).ToRotationVector2() * 6f, ProjectileID.SaucerMissile, RocketDamage);
            SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
        }

        private void SpawnEnergy()
        {
            int type = ModContent.NPCType<CelestialEnergy>();
            int count = 0;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type && n.ai[0] == NPC.whoAmI)
                    count++;
            if (count >= 4)
                return;
            int id = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, type, 0, NPC.whoAmI, Main.rand.NextFloat(MathHelper.TwoPi));
            if (Main.netMode == NetmodeID.Server && id < Main.maxNPCs)
                NetMessage.SendData(MessageID.SyncNPC, number: id);
            SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
        }

        /// <summary>Trois cercles de traits en tournant lentement autour du joueur ; roquettes en Revengeance.</summary>
        private void Bolts(Player p)
        {
            float angle = (NPC.Center - p.Center).ToRotation() + 0.012f;
            MoveTo(p.Center + angle.ToRotationVector2() * 460f, 12f, 0.08f);
            if (timer % 60 == 0)
            {
                Ring(Dv.Dv(10, 12, 10, 12), 7f, step * 0.2f);
                SoundEngine.PlaySound(SoundID.NPCHit53, NPC.Center);
                step++;
            }
            if (CalamityWorld.revenge && timer % 30 == 15)
                Shoot(NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedByRandom(0.6f) * 7f, ProjectileID.SaucerMissile, RocketDamage);
            if (timer >= 190)
                Next();
        }

        /// <summary>Portail, téléportation au-dessus puis en dessous du joueur, deux Celestial Blasts à chaque fois.</summary>
        private void Teleports(Player p)
        {
            int t = timer - step * 110;
            if (t == 1)
            {
                aim = p.Center + new Vector2(0f, step == 0 ? -380f : 380f);
                telegraph = true;
                SoundEngine.PlaySound(SoundID.Item117, aim);
                NPC.netUpdate = true;
            }
            NPC.velocity *= 0.9f;
            if (t == 60)
            {
                telegraph = false;
                NPC.Center = aim;
                NPC.velocity = Vector2.Zero;
                SoundEngine.PlaySound(SoundID.Item124, NPC.Center);
                SoundEngine.PlaySound(CalamityMod.Projectiles.Boss.HolyBlast.ShootSound, NPC.Center);
                Shoot(NPC.Center, NPC.SafeDirectionTo(Predict(p, 11f)) * 11f, ModContent.ProjectileType<CelestialBlast>(), BlastDamage);
                Shoot(NPC.Center, NPC.SafeDirectionTo(p.Center) * 11f, ModContent.ProjectileType<CelestialBlast>(), BlastDamage);
                if (Expert)
                    Rockets(6);
                NPC.netUpdate = true;
            }
            if (t >= 110)
            {
                step++;
                if (step >= 2)
                    Next();
            }
        }

        /// <summary>Téléportation sur le côté, deux Lightning Orbs, puis un long jet de Celestial Fire.</summary>
        private void Lightning(Player p)
        {
            if (timer == 1)
            {
                aim = p.Center + new Vector2(Main.rand.NextBool() ? -520f : 520f, -40f);
                telegraph = true;
                SoundEngine.PlaySound(SoundID.Item117, aim);
                NPC.netUpdate = true;
            }
            if (timer < 60)
            {
                NPC.velocity *= 0.9f;
                return;
            }
            if (timer == 60)
            {
                telegraph = false;
                NPC.Center = aim;
                NPC.velocity = Vector2.Zero;
                SoundEngine.PlaySound(SoundID.Item124, NPC.Center);
                SoundEngine.PlaySound(SoundID.Item121, NPC.Center);
                Vector2 dir = NPC.SafeDirectionTo(p.Center);
                Shoot(NPC.Center, dir * 3.5f, ModContent.ProjectileType<EmpyreonLightningOrb>(), OrbDamage);
                Shoot(NPC.Center, -dir * 3.5f, ModContent.ProjectileType<EmpyreonLightningOrb>(), OrbDamage);
                NPC.netUpdate = true;
            }
            MoveTo(new Vector2(aim.X, p.Center.Y - 40f), 6f, 0.05f);
            if (timer > 80 && timer < 230 && timer % 4 == 0)
            {
                Shoot(NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedByRandom(0.12f) * 15f, ModContent.ProjectileType<CelestialFire>(), FireDamage);
                if (timer % 16 == 0)
                    SoundEngine.PlaySound(SoundID.Item34, NPC.Center);
            }
            if (timer >= 260)
                Next();
        }

        /// <summary>Quatre lignes qui deviennent des Celestial Beams au bout de 2 s ; traits vers le joueur en Expert.</summary>
        private void Lines(Player p)
        {
            NPC.velocity *= 0.9f;
            if (timer == 20)
            {
                float direct = NPC.SafeDirectionTo(p.Center).ToRotation();
                float predict = NPC.SafeDirectionTo(Predict(p, 18f)).ToRotation();
                foreach (float r in new[] { direct, predict, direct + MathHelper.Pi, predict + MathHelper.Pi })
                    Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<CelestialBeam>(), BeamDamage, 120f, r, 0f);
                SoundEngine.PlaySound(SoundID.Item68, NPC.Center);
            }
            if (Expert && timer > 20 && timer < 140 && timer % 24 == 0)
                Shoot(NPC.Center, NPC.SafeDirectionTo(p.Center) * 9f, ModContent.ProjectileType<PortalBolt>(), BoltDamage);
            if (timer >= 190)
                Next();
        }

        /// <summary>Celestial Bombs près du joueur, qui éclatent au bout d'une seconde.</summary>
        private void Bombs(Player p)
        {
            MoveTo(p.Center + new Vector2(0f, -340f), 10f, 0.06f);
            if (timer % 20 == 0 && timer <= 100)
            {
                Vector2 at = p.Center + Main.rand.NextVector2CircularEdge(220f, 160f);
                Shoot(at, Vector2.Zero, ModContent.ProjectileType<CelestialBomb>(), BombDamage);
                SoundEngine.PlaySound(SoundID.Item33, at);
            }
            if (timer >= 180)
                Next();
        }

        /// <summary>Expert sous 10 % : immobile, huit Celestial Deathbeams et cercles de douze traits, en boucle.</summary>
        private void Desperation(Player p)
        {
            NPC.velocity *= 0.85f;
            int period = Dv.Dv(180, 180, 180, 120);
            int t = timer % period;
            if (t == 1)
            {
                float start = NPC.SafeDirectionTo(p.Center).ToRotation();
                for (int i = 0; i < 8; i++)
                    Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<CelestialBeam>(), DeathbeamDamage, 60f, start + MathHelper.TwoPi * i / 8f, 1f);
                SoundEngine.PlaySound(SoundID.Item68, NPC.Center);
            }
            if (t == 61 || t == 71 || t == 81)
                Ring(12, 6f + (t - 61) * 0.1f, (t - 61) * 0.13f);
        }

        public override void OnKill()
        {
            if (!Server)
                return;
            EmpyreonSystem.Downed = true;
            // « When defeated, the Martian Madness event will end »
            if (Main.invasionType == InvasionID.MartianMadness)
            {
                Main.invasionSize = 0;
                Main.invasionType = 0;
                Main.invasionDelay = 0;
                NPC.downedMartians = true;
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.SupremeHealingPotion>();

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 3); i++)
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.RainbowMk2, hit.HitDirection * 3f, -2f, 0, EmbersOfDuality.Flame, 1.4f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color c = NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.5f));
            if (Desperate)
                c = Color.Lerp(c, new Color(255, 120, 200), 0.3f + 0.2f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f));
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, c, NPC.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0f);
            // Portail de téléportation (« telegraphed with a portal similar to The Devourer of Gods »)
            if (telegraph)
            {
                Texture2D portal = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/StarbornMoth/CelestialPortal").Value;
                float s = 1.5f + 0.2f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 10f);
                spriteBatch.Draw(portal, aim - screenPos, null, Color.White * 0.9f, Main.GlobalTimeWrappedHourly * 2f, portal.Size() / 2f, s, SpriteEffects.None, 0f);
            }
            return false;
        }
    }

    /// <summary>
    /// Celestial Energy (infobox de la page Empyreon) : tourne autour d'Empyreon, 10 000 / 12 500 / 15 000 PV (Death),
    /// 100 / 180 dégâts de contact (dégâts à la défense), Embers of Duality 3 s. Disparaît avec lui.
    /// </summary>
    public class CelestialEnergy : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<EmbersOfDuality>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 60;
            NPC.lifeMax = 10000;
            NPC.damage = 100;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit53;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = 0;
            NPC.Calamity().canBreakPlayerDefense = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(10000, 12500, 12500, 15000);
            NPC.damage = Dv.Dv(100, 180, 180, 180);
        }

        public override void AI()
        {
            NPC owner = Main.npc[Math.Clamp((int)NPC.ai[0], 0, Main.maxNPCs - 1)];
            if (!owner.active || owner.type != ModContent.NPCType<Empyreon>())
            {
                NPC.life = 0;
                NPC.HitEffect();
                NPC.active = false;
                return;
            }
            NPC.ai[1] += 0.025f;
            Vector2 where = owner.Center + NPC.ai[1].ToRotationVector2() * 170f;
            NPC.velocity = (where - NPC.Center) * 0.2f;
            NPC.rotation += 0.05f;
            Lighting.AddLight(NPC.Center, 0.4f, 0.6f, 1f);
            EmbersOfDuality.Flames(NPC);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<EmbersOfDuality>(), 180);

        public override Color? GetAlpha(Color drawColor) => Color.White * NPC.Opacity;
    }

    /// <summary>Projectile animé (feuille verticale de Calamity, version de nuit : cyan).</summary>
    public abstract class EmpyreonShot : ModProjectile
    {
        protected abstract int Frames { get; }

        public override void SetStaticDefaults() => Main.projFrames[Type] = Frames;

        public override void SetDefaults()
        {
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
        }

        protected void Animate()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Frames;
            }
        }

        protected void Flares(int count, float speed, bool homing)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            float offset = Main.rand.NextFloat(MathHelper.TwoPi);
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / count + offset).ToRotationVector2() * speed,
                    ModContent.ProjectileType<CelestialFlare>(), Empyreon.FlareDamage, 0f, Main.myPlayer, homing ? 1f : 0f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Rectangle frame = tex.Frame(1, Frames, 0, Projectile.frame);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(lightColor), Projectile.rotation,
                frame.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    /// <summary>Celestial Blast : comme les Holy Blasts de Providence ; éclate en Celestial Flares.</summary>
    public class CelestialBlast : EmpyreonShot
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/HolyBlastNight";
        protected override int Frames => 4;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 90;
            Projectile.scale = 0.6f;
            Projectile.timeLeft = 130;
        }

        public override void AI()
        {
            Animate();
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.4f, 0.7f, 1f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<EmbersOfDuality>(), 90);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCHit53, Projectile.Center);
            Flares(Dv.Dv(5, 6, 7, 8), 6f, false);
        }
    }

    /// <summary>Celestial Flare : petite flamme ; ai0 = 1 → elle suit le joueur le plus proche un moment.</summary>
    public class CelestialFlare : EmpyreonShot
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/HolyFlareNight";
        protected override int Frames => 4;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 18;
            Projectile.scale = 0.8f;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Animate();
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.ai[0] == 1f && Projectile.timeLeft > 120)
            {
                Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                if (p.active && !p.dead)
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 9f, 0.04f);
            }
            if (Projectile.timeLeft < 20)
                Projectile.Opacity = Projectile.timeLeft / 20f;
        }
    }

    /// <summary>Celestial Bomb : posée près du joueur, éclate au bout d'une seconde en flares (et Saucer Scraps en Expert).</summary>
    public class CelestialBomb : EmpyreonShot
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/HolyBombNight";
        protected override int Frames => 4;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 36;
            Projectile.timeLeft = 60;
        }

        public override void AI()
        {
            Animate();
            Projectile.scale = 0.7f + 0.3f * (1f - Projectile.timeLeft / 60f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item9, Projectile.Center);
            Flares(Dv.Dv(2, 4, 6, 6), 5f, false);
            int scraps = Dv.Dv(0, 3, 4, 4);
            if (Main.netMode != NetmodeID.MultiplayerClient)
                for (int i = 0; i < scraps; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(6f, 6f) + new Vector2(0f, -2f),
                        ProjectileID.SaucerScrap, Empyreon.ScrapDamage, 0f, Main.myPlayer);
            if (!Main.dedServ)
                for (int i = 0; i < 20; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.RainbowMk2, 0f, 0f, 0, EmbersOfDuality.Flame, 1.5f);
                    d.velocity *= 3f;
                    d.noGravity = true;
                }
        }
    }

    /// <summary>Celestial Fire : jet de flammes célestes.</summary>
    public class CelestialFire : EmpyreonShot
    {
        public override string Texture => "CalamityMod/Projectiles/Boss/HolyFire2Night";
        protected override int Frames => 4;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 20;
            Projectile.timeLeft = 70;
        }

        public override void AI()
        {
            Animate();
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.scale = 0.8f + (70 - Projectile.timeLeft) * 0.01f;
            if (Projectile.timeLeft < 15)
                Projectile.Opacity = Projectile.timeLeft / 15f;
        }
    }

    /// <summary>Lightning Orb : avance lentement et lance un éclair vers le joueur toutes les secondes.</summary>
    public class EmpyreonLightningOrb : EmpyreonShot
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Empyreon/LightningOrb";
        protected override int Frames => 4;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 20;
            Projectile.scale = 1.6f;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Animate();
            Lighting.AddLight(Projectile.Center, 0.5f, 0.8f, 1f);
            if (Main.netMode == NetmodeID.MultiplayerClient || Projectile.timeLeft % 60 != 30)
                return;
            Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
            if (!p.active || p.dead || p.Distance(Projectile.Center) > 1200f)
                return;
            Vector2 dir = Projectile.SafeDirectionTo(p.Center) * 7f;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, dir, ProjectileID.CultistBossLightningOrbArc,
                Projectile.damage, 0f, Main.myPlayer, dir.ToRotation(), Main.rand.Next(100));
            SoundEngine.PlaySound(SoundID.Item121, Projectile.Center);
        }
    }

    /// <summary>
    /// Ligne annoncée puis rayon : ai0 = durée de l'annonce, ai1 = angle, ai2 = 0 Celestial Beam (court, Embers 2 s, flares
    /// chercheuses à la fin) ou 1 Celestial Deathbeam (0,5 s, Embers 3 s).
    /// </summary>
    public class CelestialBeam : ModProjectile
    {
        private const float Length = 2400f;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private bool Death => Projectile.ai[2] == 1f;
        private int Warn => (int)Projectile.ai[0];
        private int FireTime => Death ? 30 : 20;
        private int Age => (int)Projectile.localAI[0];
        private bool Firing => Age >= Warn;
        private float Width => Death ? 56f : 30f;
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
            Projectile.localAI[0]++;
            if (Age == Warn)
                SoundEngine.PlaySound(Death ? SoundID.Item72 : SoundID.Item68, Projectile.Center);
            if (Age >= Warn + FireTime)
            {
                if (!Death && Main.netMode != NetmodeID.MultiplayerClient)
                    for (int i = 1; i <= 3; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + Projectile.ai[1].ToRotationVector2() * 300f * i,
                            Main.rand.NextVector2CircularEdge(3f, 3f), ModContent.ProjectileType<CelestialFlare>(), Empyreon.FlareDamage, 0f, Main.myPlayer, 1f);
                Projectile.Kill();
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Firing)
                return false;
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, Width, ref _);
        }

        public override bool CanHitPlayer(Player target) => Firing;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<EmbersOfDuality>(), Death ? 180 : 120);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 start = Projectile.Center - Main.screenPosition;
            float rot = Projectile.ai[1];
            if (!Firing)
            {
                float a = 0.3f + 0.4f * Age / Math.Max(1f, Warn);
                Main.EntitySpriteDraw(px, start, new Rectangle(0, 0, 1, 1), new Color(255, 140, 220, 0) * a, rot, new Vector2(0f, 0.5f), new Vector2(Length, 3f), SpriteEffects.None, 0);
                return false;
            }
            float f = 1f - (Age - Warn) / (float)FireTime;
            Main.EntitySpriteDraw(px, start, new Rectangle(0, 0, 1, 1), new Color(110, 220, 255, 0) * f, rot, new Vector2(0f, 0.5f), new Vector2(Length, Width), SpriteEffects.None, 0);
            Main.EntitySpriteDraw(px, start, new Rectangle(0, 0, 1, 1), new Color(255, 255, 255, 0) * f, rot, new Vector2(0f, 0.5f), new Vector2(Length, Width * 0.4f), SpriteEffects.None, 0);
            return false;
        }
    }

    public class EmpyreonSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedEmpyreon"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedEmpyreon");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }
}
