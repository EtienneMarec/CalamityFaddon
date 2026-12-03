using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityMod.Items.LoreItems;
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
using OgsculeItem = CalamityFandom.Content.Items.Weapons.Typeless.Ogscule;

namespace CalamityFandom.Content.NPCs.UnstableCalamity
{
    /// <summary>
    /// Wiki : Unstable Calamity.txt — boss de survie d'après la Moon Lord, appelé par un clic droit sur l'Awakening : 44 PV,
    /// insensible à tout ; vaincu quand les joueurs ont survécu 3 minutes. Tout ce qui touche tue, à travers les frames
    /// d'invincibilité, la prévention de mort et le mode dieu. Phase 1 (immobile) : une Singularity au-dessus du joueur
    /// (demi-cercle de Death Lasers), 3 salves de Calamity Lasers en 8 directions, un cercle de Death Lasers. Phase 2 (1:30) :
    /// 5 téléportations + ruées (Calamity Lasers en 8 directions à chaque téléportation), 5 Darkscules qui suivent le
    /// joueur 5 s puis explosent en 4 Death Lasers, 3 x 3 Singularities à Calamity Lasers, puis on recommence. À 2:45 :
    /// téléportation près du joueur, bordure de Calamity Lasers, 8 Giga Beams qui tournent pendant 10 s. Répliques de la page.
    /// Butin de la page (WikiLoot). Musiques : « Otherworldly » de Terraria (Trivia : Otherworldly Space / Calamity).
    /// [choix] Rythme des attaques (voir les constantes), bordure = cercle de 45 blocs de rayon, Giga Beams de 0,01 rad par
    /// image ; « tous les joueurs ont survécu » : au moins un joueur en vie à 3:00 (s'ils sont tous morts, il repart avec le
    /// message de Boss Checklist de la page) ; la réplique « 225 s » ne peut pas sortir (le combat finit à 180 s).
    /// Taming [choix, à valider] (absent de la page Taming) : « Lv wkdw... ph? » (« Is that... me? ») quand un joueur tient
    /// un Ogscule : le tenir à moins de 50 blocs 30 s cumulées. L'Ogscule vient du Demon Eye : aucun boss à tuer.
    /// </summary>
    [AutoloadBossHead]
    public class UnstableCalamity : ModNPC
    {
        public const string TamingKey = "Unstable Calamity";
        public const int Phase2Start = 90 * 60, FinalStart = 165 * 60, VictoryAt = 180 * 60;
        public const int Phase1Cycle = 360, DashTime = 70, Dashes = 5, DarksculeTime = 330, SingularityWave = 140, SingularityWaves = 3;
        public const float BorderRadius = 45 * 16f;

        private int Timer
        {
            get => (int)NPC.ai[0];
            set => NPC.ai[0] = value;
        }

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 70;
            NPC.height = 70;
            NPC.lifeMax = 44;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.value = 0f;
            NPC.npcSlots = 50f;
            NPC.HitSound = SoundID.NPCHit54;
            NPC.DeathSound = SoundID.NPCDeath52;
            if (!Main.dedServ)
                Music = MusicID.OtherworldlyBoss1;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.UnstableCalamity.Bestiary"));

        public override bool CheckActive() => false;

        public override bool? CanBeHitByItem(Player player, Item item) => false;

        public override bool? CanBeHitByProjectile(Projectile projectile) => false;

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public static void Say(string key) => Say(nameof(UnstableCalamity), key);

        /// <summary>Réplique de la page (rouge) d'un des deux Calamity, envoyée par le serveur ou affichée en solo.</summary>
        public static void Say(string npc, string key)
        {
            Color color = new Color(255, 40, 40);
            key = $"Mods.CalamityFandom.NPCs.{npc}.Quotes.{key}";
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
        }

        /// <summary>Tue le joueur local : ni frames d'invincibilité, ni esquive, ni mode dieu (Notes de la page).</summary>
        public static void Annihilate(Player p)
        {
            if (p.whoAmI != Main.myPlayer || !p.active || p.dead)
                return;
            p.immune = false;
            p.immuneTime = 0;
            p.creativeGodMode = false;
            p.statLife = 0;
            string by = NPC.AnyNPCs(ModContent.NPCType<UnstableCalamity>()) ? nameof(UnstableCalamity) : nameof(TheCalamity);
            p.KillMe(PlayerDeathReason.ByCustomReason(Language.GetText($"Mods.CalamityFandom.NPCs.{by}.Death").ToNetworkText(p.name)), 9999999, 0);
        }

        private bool AnyoneAlive()
        {
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead)
                    return true;
            return false;
        }

        public override void AI()
        {
            if (NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                NPC.lifeMax = NPC.life = 44;
                NPC.TargetClosest(false);
                if (Server)
                {
                    NPC.Center = Main.player[NPC.target].Center - new Vector2(0f, 300f);
                    NPC.netUpdate = true;
                    Say("Summon");
                }
            }
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            if (!AnyoneAlive() || target.dead || !target.active)
            {
                if (Server)
                {
                    Say("Leave");
                    NPC.active = false;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                }
                return;
            }

            int t = ++Timer;
            if (!Main.dedServ)
                Music = t < Phase2Start ? MusicID.OtherworldlyBoss1 : MusicID.OtherworldlyBoss2;
            if (Server)
            {
                if (t == 45 * 60)
                    Say("Q45");
                else if (t == 90 * 60)
                    Say("Q90");
                Ogscules();
            }
            if (t >= VictoryAt)
            {
                Victory();
                return;
            }

            if (t < Phase2Start)
                Phase1(t, target);
            else if (t < FinalStart)
                Phase2(t - Phase2Start, target);
            else
                Final(t - FinalStart, target);

            if (NPC.Hitbox.Intersects(Main.LocalPlayer.Hitbox))
                Annihilate(Main.LocalPlayer);
            Lighting.AddLight(NPC.Center, 0.8f, 0.05f, 0.05f);
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(NPC.Center - new Vector2(100f), 200, 200, DustID.Smoke, 0f, 0f, 150, Color.Black, 1.4f).noGravity = true;
        }

        /// <summary>Réplique de l'Ogscule (une fois par combat) et Taming : un joueur tient un Ogscule à moins de 50 blocs.</summary>
        private void Ogscules()
        {
            bool holding = false;
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead && p.HeldItem.type == ModContent.ItemType<OgsculeItem>() && p.Distance(NPC.Center) < 50 * 16f)
                    holding = true;
            if (!holding)
                return;
            if (NPC.localAI[1] == 0f)
            {
                NPC.localAI[1] = 1f;
                Say("Ogscule");
            }
            if (Timer % 60 == 0)
                TamingSystem.AddProgress(TamingKey, 1f);
        }

        private void Victory()
        {
            if (!Server)
                return;
            Say("Q180");
            Say("Defeat");
            NPC.dontTakeDamage = false;
            NPC.StrikeInstantKill();
        }

        private void Ring(int count, int kind, float speed, float offset)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 v = (MathHelper.TwoPi * i / count + offset).ToRotationVector2() * speed;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, ModContent.ProjectileType<UnstableLaser>(), 0, 0f, Main.myPlayer, kind);
            }
            SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
        }

        private void Teleport(Vector2 to)
        {
            for (int i = 0; i < 30; i++)
                Dust.NewDustDirect(NPC.Center - new Vector2(60f), 120, 120, DustID.RedTorch, 0f, 0f, 0, default, 2f).noGravity = true;
            NPC.Center = to;
            NPC.velocity = Vector2.Zero;
            NPC.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
        }

        private void Singularity(Vector2 at, int kind)
            => Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<UnstableSingularity>(), 0, 0f, Main.myPlayer, kind);

        private void Phase1(int t, Player target)
        {
            NPC.velocity = Vector2.Zero;
            if (!Server)
                return;
            int c = t % Phase1Cycle;
            if (c == 0)
                Singularity(target.Center - new Vector2(0f, 320f), UnstableLaser.Death);
            else if (c == 150 || c == 180 || c == 210)
                Ring(8, UnstableLaser.Calamity, 9f, c == 180 ? MathHelper.Pi / 8f : 0f);
            else if (c == 270)
                Ring(16, UnstableLaser.Death, 7f, 0f);
        }

        private void Phase2(int t, Player target)
        {
            const int dashPart = DashTime * Dashes, cycle = dashPart + DarksculeTime + SingularityWave * SingularityWaves;
            int c = t % cycle;
            if (c < dashPart)
            {
                int d = c % DashTime;
                if (d == 0 && Server)
                {
                    Teleport(target.Center + Main.rand.NextVector2Unit() * 360f);
                    Ring(8, UnstableLaser.Calamity, 9f, Main.rand.NextFloat(MathHelper.PiOver4));
                }
                else if (d == 20)
                {
                    NPC.velocity = NPC.DirectionTo(target.Center) * 24f;
                    SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                }
                else if (d >= 50)
                    NPC.velocity *= 0.85f;
                return;
            }
            NPC.velocity *= 0.9f;
            int e = c - dashPart;
            if (e < DarksculeTime)
            {
                if (e == 10 && Server)
                    for (int i = 0; i < 5; i++)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 5f).ToRotationVector2() * 6f,
                            ModContent.ProjectileType<UnstableDarkscule>(), 0, 0f, Main.myPlayer);
                return;
            }
            e -= DarksculeTime;
            if (e % SingularityWave == 0 && Server)
                for (int i = -1; i <= 1; i++)
                    Singularity(target.Center + new Vector2(i * 260f, i == 0 ? -340f : -300f), UnstableLaser.Calamity);
        }

        private void Final(int t, Player target)
        {
            NPC.velocity = Vector2.Zero;
            if (t != 0 || !Server)
                return;
            Teleport(target.Center - new Vector2(0f, 220f));
            // Bordure de Calamity Lasers immobiles (jusqu'à la fin des Giga Beams)
            const int border = 64;
            int life = UnstableGigaBeam.Telegraph + UnstableGigaBeam.Duration + 30;
            for (int i = 0; i < border; i++)
            {
                float a = MathHelper.TwoPi * i / border;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + a.ToRotationVector2() * BorderRadius, (a + MathHelper.PiOver2).ToRotationVector2(),
                    ModContent.ProjectileType<UnstableLaser>(), 0, 0f, Main.myPlayer, UnstableLaser.Calamity, 1f, life);
            }
            for (int i = 0; i < 8; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<UnstableGigaBeam>(), 0, 0f, Main.myPlayer,
                    MathHelper.TwoPi * i / 8f, NPC.whoAmI);
        }

        public override void OnKill()
        {
            UnstableCalamitySystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref int potionType) => potionType = ItemID.None;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 pos = NPC.Center - screenPos;
            // Gribouillis noir qui tremble (« Unstable »), symbole rouge au centre
            Vector2 shake = Main.rand.NextVector2Circular(2f, 2f);
            spriteBatch.Draw(tex, pos + shake, null, Color.White, 0f, tex.Size() / 2f, 1f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Death Laser (rouge) ou Calamity Laser (noir bordé de rouge) : tue au contact. ai1 = 1 : immobile (bordure).</summary>
    public class UnstableLaser : ModProjectile
    {
        public const int Death = 0, Calamity = 1;
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DeathLaser;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                if (Projectile.ai[2] > 0f)
                    Projectile.timeLeft = (int)Projectile.ai[2];
            }
            if (Projectile.ai[1] == 1f)
                Projectile.position -= Projectile.velocity;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.05f, 0.05f);
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitY) * 15f;
            float _ = 0f;
            Player me = Main.LocalPlayer;
            if (Collision.CheckAABBvLineCollision(me.position, me.Size, Projectile.Center - dir, Projectile.Center + dir, 8f, ref _))
                UnstableCalamity.Annihilate(me);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 pos = Projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2f;
            if (Projectile.ai[0] == Calamity)
                DrawCalamityLaser(Projectile, tex);
            else
                Main.EntitySpriteDraw(tex, pos, null, new Color(255, 60, 60, 0), Projectile.rotation, origin, 1f, SpriteEffects.None);
            return false;
        }
        /// <summary>Calamity Laser : laser de Terraria noir, bordé de rouge.</summary>
        public static void DrawCalamityLaser(Projectile projectile, Texture2D tex)
        {
            Vector2 pos = projectile.Center - Main.screenPosition;
            Vector2 origin = tex.Size() / 2f;
            for (int i = 0; i < 4; i++)
                Main.EntitySpriteDraw(tex, pos + (MathHelper.PiOver2 * i).ToRotationVector2() * 2f, null, new Color(255, 30, 30, 0), projectile.rotation, origin, 1.1f, SpriteEffects.None);
            Main.EntitySpriteDraw(tex, pos, null, Color.Black, projectile.rotation, origin, 1f, SpriteEffects.None);
        }
    }

    /// <summary>Singularity : apparaît, vise le joueur le plus proche et tire un demi-cercle de 9 lasers (ai0 : leur type).</summary>
    public class UnstableSingularity : ModProjectile
    {
        protected virtual int Count => 9;
        protected virtual float Arc => MathHelper.Pi;

        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 78;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 100;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            int age = 100 - Projectile.timeLeft;
            Projectile.alpha = age < 30 ? 255 - age * 8 : Projectile.timeLeft < 20 ? 255 - Projectile.timeLeft * 12 : 0;
            Lighting.AddLight(Projectile.Center, 0.7f, 0.1f, 0.1f);
            if (age == 50 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                float aim = (p.Center - Projectile.Center).ToRotation();
                for (int i = 0; i < Count; i++)
                {
                    float a = aim - Arc / 2f + Arc * i / (Count - 1);
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, a.ToRotationVector2() * 8f, ModContent.ProjectileType<UnstableLaser>(),
                        0, 0f, Main.myPlayer, Projectile.ai[0]);
                }
                SoundEngine.PlaySound(SoundID.Item33, Projectile.Center);
            }
            if (Projectile.alpha < 128 && Projectile.Hitbox.Intersects(Main.LocalPlayer.Hitbox))
                UnstableCalamity.Annihilate(Main.LocalPlayer);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
    }

    /// <summary>
    /// Darkscule de la phase 2 : suit le joueur 5 s puis explose en 4 Death Lasers. ai0 = 1 (The Calamity) : flotte sur
    /// place 3 s puis explose en 4 Calamity Lasers, ou tout de suite en 8 si un joueur arrive à 5 blocs.
    /// </summary>
    public class UnstableDarkscule : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 40;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
            if (Projectile.ai[0] == 1f)
            {
                if (Projectile.timeLeft > 180)
                    Projectile.timeLeft = 180;
                Projectile.velocity *= 0.97f;
                if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.Distance(p.Center) < 5 * 16f)
                {
                    Projectile.ai[1] = 1f;
                    Projectile.Kill();
                }
            }
            else
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(p.Center) * 6.5f, 0.04f);
            Projectile.rotation = Projectile.velocity.X * 0.05f;
            Lighting.AddLight(Projectile.Center, 0.4f, 0f, 0f);
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 100, Color.Black, 1.2f).noGravity = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath52, Projectile.Center);
            for (int i = 0; i < 20; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.RedTorch, 0f, 0f, 0, default, 1.6f).noGravity = true;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int count = Projectile.ai[1] == 1f ? 8 : 4;
            int kind = Projectile.ai[0] == 1f ? UnstableLaser.Calamity : UnstableLaser.Death;
            float offset = Main.rand.NextFloat(MathHelper.TwoPi / count);
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, (MathHelper.TwoPi * i / count + offset).ToRotationVector2() * 7f,
                    ModContent.ProjectileType<UnstableLaser>(), 0, 0f, Main.myPlayer, kind);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Giga Beam de la fin : 1 s de trait d'alerte sans danger, puis 10 s à tourner autour du boss (ai0 : angle, ai1 : boss).</summary>
    public class UnstableGigaBeam : ModProjectile
    {
        public const int Telegraph = 60, Duration = 600;
        public const float Spin = 0.01f, Length = UnstableCalamity.BorderRadius + 40f, Width = 36f;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Telegraph + Duration;
            Projectile.penetrate = -1;
        }

        private int Age => Telegraph + Duration - Projectile.timeLeft;
        private float Angle => Projectile.ai[0] + Spin * Math.Max(0, Age - Telegraph);

        public override void AI()
        {
            NPC boss = Main.npc[(int)Projectile.ai[1]];
            if (!boss.active || boss.type != ModContent.NPCType<UnstableCalamity>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = boss.Center;
            if (Age == Telegraph)
                SoundEngine.PlaySound(SoundID.Zombie104, Projectile.Center);
            if (Age < Telegraph)
                return;
            Vector2 end = Projectile.Center + Angle.ToRotationVector2() * Length;
            DelegateMethods.v3_1 = new Vector3(0.8f, 0.1f, 0.1f);
            Utils.PlotTileLine(Projectile.Center, end, Width, DelegateMethods.CastLight);
            float _ = 0f;
            Player me = Main.LocalPlayer;
            if (Collision.CheckAABBvLineCollision(me.position, me.Size, Projectile.Center, end, Width, ref _))
                UnstableCalamity.Annihilate(me);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle src = new Rectangle(0, 0, 1, 1);
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float rot = Angle;
            if (Age < Telegraph)
            {
                Main.EntitySpriteDraw(pixel, pos, src, new Color(255, 40, 40, 0) * 0.5f, rot, new Vector2(0f, 0.5f), new Vector2(Length, 2f), SpriteEffects.None);
                return false;
            }
            float pulse = 1f + 0.1f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 30f);
            Main.EntitySpriteDraw(pixel, pos, src, new Color(255, 20, 20, 0), rot, new Vector2(0f, 0.5f), new Vector2(Length, Width * pulse), SpriteEffects.None);
            Main.EntitySpriteDraw(pixel, pos, src, Color.Black, rot, new Vector2(0f, 0.5f), new Vector2(Length, Width * 0.55f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Vaincu (survécu ou apprivoisé) : l'Awakening n'appelle plus l'Unstable Calamity.</summary>
    public class UnstableCalamitySystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedUnstableCalamity"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedUnstableCalamity");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>
    /// « right-clicking the Awakening lore item after defeating the Moon Lord » : l'objet n'est pas consommé (« non-renewable »).
    /// Avant la Moon Lord, et après l'Unstable Calamity (« The lore item will revert to spawning The Calamity »), il appelle
    /// The Calamity (page The Calamity : « can be spawned in any biome by right clicking the Awakening »). Seconde rencontre de
    /// l'Unstable Calamity : son Calamitous Certificate EX (FreakyBob : Depressed Cephalopod exclu, référence).
    /// </summary>
    public class AwakeningSummon : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ModContent.ItemType<LoreAwakening>();

        public override bool CanRightClick(Item item)
            => !NPC.AnyNPCs(ModContent.NPCType<UnstableCalamity>()) && !NPC.AnyNPCs(ModContent.NPCType<TheCalamity>());

        public override void RightClick(Item item, Player player)
        {
            int type = NPC.downedMoonlord && !UnstableCalamitySystem.Downed ? ModContent.NPCType<UnstableCalamity>() : ModContent.NPCType<TheCalamity>();
            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
        }

        public override bool ConsumeItem(Item item, Player player) => false;
    }
}
