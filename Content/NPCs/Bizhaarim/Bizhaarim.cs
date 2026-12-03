using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityFandom.Content.NPCs.Profusion;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.World;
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

namespace CalamityFandom.Content.NPCs.Bizhaarim
{
    /// <summary>
    /// Wiki : Twisted Tyrant_ Bizhaarim.txt — boss Godseeker venu de la Distortion. 100 000 / 200 000 / 280 000 / 320 000 PV,
    /// 80 défense, immunisé à Pearl Aura et Confused ; Slash {{dv|200|350|480|500}}, Spinning Blade {{dv|150|200|250|500}},
    /// Kunai {{dv|100|120|150|300}}, Devastation Ray {{dv|500|700|1200|7000}}, Shadowflames {{dv|30|30|30|100}}.
    /// Apparition : 30 % de chances chaque jour à minuit si un joueur porte l'armure Auric Tesla complète, 5 % une fois
    /// vaincu ; il sort d'un portail de la Distortion (scène, répliques). Attaques : ruée finie par 3 coups d'épée ; temps
    /// ralenti + 6 téléportations qui laissent des kunais immobiles, claquement de doigts : le temps repart et les kunais
    /// filent ; épée lancée derrière le joueur qui revient en tournoyant ; temps ralenti + 6 téléportations-coups d'épée ;
    /// Devastation Ray chargé, qui laisse des Shadowflames 10 s sur les blocs traversés. S'enfuir : le temps s'arrête et il
    /// frappe à coup sûr. Vaincu : à genoux, répliques, puis il bondit dans le ciel en laissant son butin. Musique : celle
    /// de Duke Fishron (Trivia, sans l'addon de musique).
    /// [choix] Rythme, ordre des attaques ; « temps ralenti » : les joueurs proches se déplacent deux fois moins vite et
    /// l'écran se teinte ; fuite : plus de 120 blocs ; épée = texture de la Void Edge de Calamity, kunais = Cosmic Kunai ;
    /// aucun butin dans l'infobox (seul l'argent, 0) ; potion : Supreme Healing Potion.
    /// Taming [choix, à valider] (absent de la page Taming) : « Fed me to the sharks » : lui offrir sa revanche sur les
    /// requins, 10 Shark Fins posées au sol près de lui (5 en Calamity++).
    /// </summary>
    [AutoloadBossHead]
    public class Bizhaarim : ModNPC
    {
        public const string TamingKey = "Twisted Tyrant, Bizhaarim";
        public const float RunAway = 120 * 16f;

        public enum State { Intro, Dash, Kunai, Throw, Slashes, Ray, Punish, Defeat }

        private static readonly State[] Order = { State.Dash, State.Kunai, State.Throw, State.Dash, State.Slashes, State.Ray };

        public State state;
        public int timer, step, orderIndex;
        public Vector2 aim;
        public bool TimeSlowed;
        private int quoteFlags, hurtQuoteCooldown;
        private bool firstMeeting;

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        public static int SlashDamage => Dv.ProjDamage(200, 350, 480, 500);
        public static int BladeDamage => Dv.ProjDamage(150, 200, 250, 500);
        public static int KunaiDamage => Dv.ProjDamage(100, 120, 150, 300);
        public static int RayDamage => Dv.ProjDamage(500, 700, 1200, 7000);
        public static int FlameDamage => Dv.ProjDamage(30, 30, 30, 100);

        public static NPC Find()
        {
            int type = ModContent.NPCType<Bizhaarim>();
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type)
                    return n;
            return null;
        }

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<PearlAura>()] = true;
            NPCID.Sets.TrailCacheLength[Type] = 8;
            NPCID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 54;
            NPC.height = 90;
            NPC.scale = 1.4f;
            NPC.lifeMax = 100000;
            NPC.damage = 0;
            NPC.defense = 80;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = null;
            NPC.value = 0;
            NPC.npcSlots = 15f;
            NPC.dontTakeDamage = true;
            if (!Main.dedServ)
                Music = MusicID.DukeFishron;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = (int)(Dv.Dv(100000, 200000, 280000, 320000) * balance);

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Bizhaarim.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write(timer);
            writer.Write(step);
            writer.Write(orderIndex);
            writer.WriteVector2(aim);
            writer.Write(TimeSlowed);
            writer.Write(quoteFlags);
            writer.Write(firstMeeting);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            step = reader.ReadInt32();
            orderIndex = reader.ReadInt32();
            aim = reader.ReadVector2();
            TimeSlowed = reader.ReadBoolean();
            quoteFlags = reader.ReadInt32();
            firstMeeting = reader.ReadBoolean();
        }

        public override void OnSpawn(IEntitySource source) => firstMeeting = !BizhaarimSystem.Downed && !BizhaarimSystem.Met;

        // ---------- répliques ----------

        /// <summary>Réplique (Mods.CalamityFandom.NPCs.Bizhaarim.Quotes.N), envoyée par le serveur ou dite en solo.</summary>
        private void Say(int n)
        {
            string key = "Mods.CalamityFandom.NPCs.Bizhaarim.Quotes." + n;
            Color color = new(190, 90, 255);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
        }

        private void SayOnce(int flag, int n)
        {
            if ((quoteFlags & (1 << flag)) != 0)
                return;
            quoteFlags |= 1 << flag;
            Say(n);
            NPC.netUpdate = true;
        }

        /// <summary>Le joueur a été touché par Bizhaarim (client du joueur) : une moquerie, au plus toutes les 5 s.</summary>
        public void PlayerHit()
        {
            if (hurtQuoteCooldown > 0 || Main.netMode == NetmodeID.Server)
                return;
            hurtQuoteCooldown = 300;
            Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.Bizhaarim.Quotes." + Main.rand.Next(6, 9)), new Color(190, 90, 255));
        }

        // ---------- IA ----------

        public override void AI()
        {
            if (hurtQuoteCooldown > 0)
                hurtQuoteCooldown--;
            if (Server && state != State.Defeat)
                AbsorbFins();
            if (NPC.target < 0 || NPC.target == 255 || Target.dead || !Target.active)
            {
                NPC.TargetClosest();
                if ((Target.dead || !Target.active) && state != State.Defeat)
                {
                    if (NPC.timeLeft > 30)
                    {
                        NPC.timeLeft = 30;
                        if (Server)
                            BizhaarimSystem.Announce("Mods.CalamityFandom.NPCs.Bizhaarim.Despawn");
                    }
                    TimeSlowed = false;
                    NPC.velocity.Y -= 0.5f;
                    return;
                }
            }
            Player p = Target;
            NPC.spriteDirection = p.Center.X > NPC.Center.X ? 1 : -1;
            Lighting.AddLight(NPC.Center, 0.5f, 0.2f, 0.7f);
            NPC.damage = 0;

            if (state != State.Intro && state != State.Defeat && state != State.Punish)
            {
                if (NPC.life < NPC.lifeMax * 0.5f)
                    SayOnce(1, 10);
                if (NPC.life < NPC.lifeMax * 0.25f)
                    SayOnce(2, 11);
                if (NPC.life < NPC.lifeMax * 0.1f)
                    SayOnce(3, 12);
                if (NPC.Distance(p.Center) > RunAway)
                    Next(State.Punish);
            }

            timer++;
            switch (state)
            {
                case State.Intro: Intro(p); break;
                case State.Dash: Dash(p); break;
                case State.Kunai: Kunai(p); break;
                case State.Throw: Throw(p); break;
                case State.Slashes: Slashes(p); break;
                case State.Ray: Ray(p); break;
                case State.Punish: Punish(p); break;
                case State.Defeat: Defeat(); break;
            }
        }

        private void Next()
        {
            orderIndex = (orderIndex + 1) % Order.Length;
            Next(Order[orderIndex]);
        }

        private void Next(State s)
        {
            state = s;
            timer = step = 0;
            TimeSlowed = false;
            NPC.netUpdate = true;
        }

        private void Hover(Player p, Vector2 offset, float speed = 0.08f)
        {
            NPC.velocity = Vector2.Lerp(NPC.velocity, (p.Center + offset - NPC.Center) * speed, 0.15f);
        }

        private void Shoot(Vector2 from, Vector2 velocity, int type, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), from, velocity, type, damage, 0f, Main.myPlayer, ai0, ai1, ai2);
        }

        private void Teleport(Vector2 to)
        {
            for (int i = 0; i < 25; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, 0f, 0f, 0, default, 1.6f);
            NPC.Center = to;
            NPC.velocity = Vector2.Zero;
            for (int i = 0; i < 25; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.CursedTorch, 0f, 0f, 0, default, 1.4f);
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            NPC.netUpdate = true;
        }

        /// <summary>Taming : Shark Fins posées au sol à moins de 10 blocs, qu'il ramasse.</summary>
        private void AbsorbFins()
        {
            if (Main.GameUpdateCount % 10 != 0)
                return;
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item item = Main.item[i];
                if (!item.active || item.type != ItemID.SharkFin || item.Distance(NPC.Center) > 10 * 16f)
                    continue;
                TamingSystem.AddProgress(TamingKey, item.stack);
                for (int d = 0; d < 8; d++)
                    Dust.NewDust(item.position, item.width, item.height, DustID.Shadowflame);
                item.TurnToAir();
                item.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncItem, number: i);
            }
        }

        // Sortie du portail de la Distortion et répliques ; intouchable pendant ce temps
        private void Intro(Player p)
        {
            NPC.velocity = Vector2.Zero;
            if (timer == 1)
            {
                aim = p.Center + new Vector2(p.direction * 240f, -40f);
                NPC.Center = aim;
                NPC.alpha = 255;
                if (Server)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), aim, Vector2.Zero, ModContent.ProjectileType<BizhaarimPortal>(), 0, 0f, Main.myPlayer);
                if (firstMeeting)
                    Say(0);
            }
            NPC.alpha = Math.Max(0, 255 - Math.Max(0, timer - 60) * 6);
            int[] lines = firstMeeting ? new[] { 1, 2, 3, 4 } : new[] { 1, 4 };
            int gap = 150;
            for (int i = 0; i < lines.Length; i++)
                if (timer == 120 + i * gap)
                    Say(lines[i]);
            if (timer >= 120 + (lines.Length - 1) * gap + 60)
            {
                NPC.dontTakeDamage = false;
                BizhaarimSystem.Met = true;
                Next(State.Dash);
            }
        }

        // Ruée, puis trois coups d'épée
        private void Dash(Player p)
        {
            if (step == 0)
            {
                Hover(p, new Vector2(-NPC.spriteDirection * 360f, -60f), 0.1f);
                if (timer >= 30)
                {
                    step = 1;
                    timer = 0;
                    NPC.velocity = NPC.DirectionTo(p.Center) * 30f;
                    SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                }
                return;
            }
            if (step == 1)
            {
                NPC.damage = Dv.Dv(200, 350, 480, 500);
                if (timer >= 18 || NPC.Distance(p.Center) < 90f)
                {
                    step = 2;
                    timer = 0;
                }
                return;
            }
            NPC.velocity *= 0.85f;
            if (timer % 12 == 1 && timer < 36)
            {
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                Shoot(NPC.Center, NPC.DirectionTo(p.Center), ModContent.ProjectileType<BizhaarimSlash>(), SlashDamage, NPC.whoAmI, timer / 12);
            }
            if (timer >= 60)
                Next();
        }

        // Temps ralenti, 6 téléportations qui laissent des kunais ; claquement de doigts : ils filent
        private void Kunai(Player p)
        {
            TimeSlowed = true;
            NPC.velocity = Vector2.Zero;
            if (timer == 1)
                Say(9);
            if (timer % 22 == 0 && step < 6)
            {
                float angle = MathHelper.TwoPi * step / 6f + Main.rand.NextFloat(-0.3f, 0.3f);
                if (Server)
                    Teleport(p.Center + angle.ToRotationVector2() * 320f);
                Shoot(NPC.Center, NPC.DirectionTo(p.Center), ModContent.ProjectileType<BizhaarimKunai>(), KunaiDamage, NPC.whoAmI);
                step++;
            }
            if (step >= 6 && timer >= 22 * 6 + 30)
            {
                // Claquement de doigts
                SoundEngine.PlaySound(SoundID.Item37, NPC.Center);
                foreach (Projectile proj in Main.ActiveProjectiles)
                    if (proj.type == ModContent.ProjectileType<BizhaarimKunai>() && (int)proj.ai[0] == NPC.whoAmI && proj.ai[1] == 0f)
                    {
                        proj.ai[1] = 1f;
                        proj.netUpdate = true;
                    }
                Next();
            }
        }

        // Épée lancée derrière le joueur, qui revient en tournoyant
        private void Throw(Player p)
        {
            Hover(p, new Vector2(-NPC.spriteDirection * 420f, -180f));
            if (timer == 20)
            {
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                Vector2 behind = p.Center + NPC.DirectionTo(p.Center) * 450f;
                Shoot(NPC.Center, NPC.DirectionTo(behind) * 22f, ModContent.ProjectileType<BizhaarimBlade>(), BladeDamage, NPC.whoAmI, behind.X, behind.Y);
            }
            if (timer >= 170)
                Next();
        }

        // Temps ralenti, 6 téléportations près du joueur suivies d'un coup d'épée
        private void Slashes(Player p)
        {
            TimeSlowed = true;
            NPC.velocity = Vector2.Zero;
            if (timer == 1)
                Say(9);
            if (timer % 28 == 0 && step < 6)
            {
                if (Server)
                    Teleport(p.Center + new Vector2((Main.rand.NextBool() ? -1 : 1) * 130f, Main.rand.NextFloat(-60f, 20f)));
                step++;
            }
            if (timer % 28 == 14 && step <= 6 && step > 0)
            {
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                Shoot(NPC.Center, NPC.DirectionTo(p.Center), ModContent.ProjectileType<BizhaarimSlash>(), SlashDamage, NPC.whoAmI, 3f);
            }
            if (step >= 6 && timer >= 28 * 6 + 30)
                Next();
        }

        // Devastation Ray : charge, puis rayon fixe vers la position du joueur à la fin de la charge
        private void Ray(Player p)
        {
            if (step == 0)
            {
                Hover(p, new Vector2(-NPC.spriteDirection * 520f, -260f), 0.05f);
                if (timer == 1)
                    SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.8f }, NPC.Center);
                Vector2 from = NPC.Center + Main.rand.NextVector2CircularEdge(120f, 120f);
                Dust d = Dust.NewDustPerfect(from, DustID.CursedTorch, (NPC.Center - from) * 0.08f, 0, default, 1.6f);
                d.noGravity = true;
                if (timer >= 100)
                {
                    step = 1;
                    timer = 0;
                    NPC.velocity = Vector2.Zero;
                    Shoot(NPC.Center, NPC.DirectionTo(p.Center), ModContent.ProjectileType<BizhaarimRay>(), RayDamage, NPC.whoAmI);
                }
                return;
            }
            NPC.velocity = Vector2.Zero;
            if (timer >= 100)
                Next();
        }

        // Fuite : le temps s'arrête, il apparaît à côté du joueur et frappe sans qu'on puisse esquiver
        private void Punish(Player p)
        {
            TimeSlowed = true;
            if (timer == 1)
            {
                if (Server)
                    Teleport(p.Center + new Vector2(-p.direction * 80f, 0f));
                Say(9);
            }
            NPC.Center = p.Center + new Vector2(-p.direction * 80f, 0f);
            if (timer % 8 == 0 && timer <= 40)
            {
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                Player me = Main.LocalPlayer;
                if (me.whoAmI == p.whoAmI && !me.dead && Main.netMode != NetmodeID.Server)
                {
                    me.immune = false;
                    me.immuneTime = 0;
                    me.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), Dv.Dv(200, 350, 480, 500), NPC.spriteDirection, dodgeable: false);
                }
            }
            if (timer >= 60)
                Next();
        }

        // Vaincu : à genoux, répliques, puis bond vers le ciel ; le butin tombe à l'endroit où il s'est agenouillé
        private void Defeat()
        {
            TimeSlowed = false;
            NPC.dontTakeDamage = true;
            if (timer == 1)
            {
                Say(13);
                aim = NPC.Center;
            }
            if (step == 0)
            {
                NPC.velocity.X *= 0.9f;
                NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.4f, 10f);
                float ground = ProfusionUtils.GroundBelow(NPC.Center, 40) - NPC.height / 2f;
                if (NPC.Center.Y >= ground)
                {
                    NPC.Center = new Vector2(NPC.Center.X, ground);
                    NPC.velocity = Vector2.Zero;
                }
                for (int i = 0; i < 4; i++)
                    if (timer == 90 + i * 140)
                        Say(14 + i);
                if (timer >= 90 + 4 * 140)
                {
                    step = 1;
                    timer = 0;
                    aim = NPC.Center;
                    SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
                }
                return;
            }
            NPC.velocity = new Vector2(0f, -30f);
            if (timer >= 40 && Server)
            {
                // Le butin à l'endroit du bond
                NPC.Center = aim;
                NPC.dontTakeDamage = false;
                NPC.life = 0;
                NPC.HitEffect();
                NPC.checkDead();
            }
        }

        public override bool CheckDead()
        {
            if (state == State.Defeat && step == 1)
                return true;
            if (TamingSystem.TamingNow)
                return true;
            NPC.life = 1;
            NPC.dontTakeDamage = true;
            if (state != State.Defeat)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                    if (proj.hostile && proj.ModProjectile?.Mod == Mod && proj.Name.StartsWith("Bizhaarim"))
                        proj.Kill();
                Next(State.Defeat);
            }
            return false;
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                BizhaarimSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.SupremeHealingPotion>();

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => PlayerHit();

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 3; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, hit.HitDirection * 2f, -2f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 origin = tex.Size() / 2f;
            SpriteEffects fx = NPC.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (NPC.velocity.Length() > 8f)
                for (int i = 1; i < NPC.oldPos.Length; i++)
                    spriteBatch.Draw(tex, NPC.oldPos[i] + NPC.Size / 2f - screenPos, null, new Color(140, 60, 220, 0) * (0.5f - i * 0.06f), 0f, origin, NPC.scale, fx, 0f);
            float kneel = state == State.Defeat && step == 0 ? 0.85f : 1f;
            spriteBatch.Draw(tex, NPC.Center - screenPos + new Vector2(0f, (1f - kneel) * tex.Height * NPC.scale / 2f), null, NPC.GetAlpha(drawColor), 0f, origin,
                new Vector2(NPC.scale, NPC.scale * kneel), fx, 0f);
            if (TimeSlowed && Main.LocalPlayer.Distance(NPC.Center) < 2500f)
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Vector2.Zero, new Rectangle(0, 0, 1, 1), new Color(60, 30, 90) * 0.25f, 0f, Vector2.Zero,
                    new Vector2(Main.screenWidth, Main.screenHeight), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Temps ralenti par Bizhaarim : [choix] les joueurs à moins de 150 blocs se déplacent deux fois moins vite.</summary>
    public class BizhaarimTimePlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            NPC boss = Bizhaarim.Find();
            if (boss?.ModNPC is Bizhaarim { TimeSlowed: true } && Player.Distance(boss.Center) < 150 * 16f)
                Player.position -= Player.velocity * 0.5f;
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (Player.whoAmI == Main.myPlayer && info.DamageSource.SourceNPCIndex >= 0 && Main.npc[info.DamageSource.SourceNPCIndex].ModNPC is Bizhaarim b)
                b.PlayerHit();
            else if (Player.whoAmI == Main.myPlayer && info.DamageSource.SourceProjectileType > 0 && ModContent.GetModProjectile(info.DamageSource.SourceProjectileType) is ModProjectile mp
                && mp.Name.StartsWith("Bizhaarim") && Bizhaarim.Find()?.ModNPC is Bizhaarim b2)
                b2.PlayerHit();
        }
    }

    /// <summary>Apparition à minuit (30 %, 5 % une fois vaincu) si un joueur porte l'Auric Tesla complète.</summary>
    public class BizhaarimSystem : ModSystem
    {
        public static bool Downed, Met;
        private static bool wasBeforeMidnight;

        public static void Announce(string key)
        {
            Color color = new(190, 90, 255);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            bool before = !Main.dayTime && Main.time < 16200.0;
            if (wasBeforeMidnight && !Main.dayTime && !before && !NPC.AnyNPCs(ModContent.NPCType<Bizhaarim>()))
            {
                foreach (Player p in Main.ActivePlayers)
                {
                    if (p.dead || !p.Calamity().auricSet)
                        continue;
                    if (Main.rand.NextFloat() < (Downed ? 0.05f : 0.3f))
                        NPC.SpawnOnPlayer(p.whoAmI, ModContent.NPCType<Bizhaarim>());
                    break;
                }
            }
            wasBeforeMidnight = before;
        }

        public override void ClearWorld() => Downed = Met = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedBizhaarim"] = true;
            if (Met)
                tag["metBizhaarim"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Downed = tag.GetBool("downedBizhaarim");
            Met = tag.GetBool("metBizhaarim");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Downed);
            writer.Write(Met);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Downed = reader.ReadBoolean();
            Met = reader.ReadBoolean();
        }
    }
}
