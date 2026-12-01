using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.Taming;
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

namespace CalamityFandom.Content.NPCs.Pandora
{
    /// <summary>
    /// Wiki : Pandora_ the Hypnotized Witch.txt — boss Hardmode, partout : invoquée par un Skeletron Mask dans un Ashen Chest
    /// renommé « Infernal_Fire.exe » pendant une Blood Moon. Se téléporte près du joueur pour attaquer. Salves de Shadow Balls
    /// (1/2/3) et de boules de feu (2/3/4) qui poursuivent un moment (Daybroken) ; après 5 (4 en Expert) salves : murs de
    /// lasers (gauche-droite, haut-bas, gauche-droite, haut-bas, les 4), puis lasers concentrés en éventail (3/6, Marked),
    /// puis pluie d'étoiles 5 s avec 2/4 Nebula Blazes. Nebula Blazes (1/2 par attaque, 10 au plus : à 10, elles partent dans
    /// toutes les directions puis poursuivent ; Shadowflame). Phase 2 à 50/60/70 % (rouge et noire) : étoiles pendant les
    /// murs et les lasers ; après la 3e salve, elle se place sous le joueur et tire 2/3 éventails de lasers qui visent devant
    /// lui. Expert : murs plus rapides et répétés 2 fois, lasers plus rapides. Revengeance : Baby Skeletron Head.exe en
    /// phase 2 après la 1re salve (1 à la fois, 2 en Death) ; lasers concentrés pendant les murs.
    /// Choix : `docs/decisions.md`, lot du 01/12 (1).
    /// </summary>
    [AutoloadBossHead]
    public class Pandora : ModNPC
    {
        public const string TamingKey = "Pandora, the Hypnotized Witch";

        private enum State { Barrage, LaserWalls, FocusedLasers, Starfall, FollowBelow }

        private State state;
        private int timer, rounds, specialIndex, wave;
        private bool phase2;

        private Player Target => Main.player[NPC.target];
        private static bool Expert => Main.expertMode;
        private int BarrageRounds => Expert ? 4 : 5;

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
            NPC.width = 70;
            NPC.height = 110;
            NPC.lifeMax = 40000;
            NPC.damage = 100;
            NPC.defense = 50;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath39;
            NPC.value = Item.buyPrice(gold: 30) / 5;
            NPC.npcSlots = 10f;
            NPC.Calamity().DR = 0.15f;
            if (!Main.dedServ)
                Music = MusicID.Boss5;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(40000, 60500, 81000, 101500) * balance);
            NPC.damage = Dv.Dv(100, 215, 330, 460);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Pandora.Bestiary"));

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write(timer);
            writer.Write(rounds);
            writer.Write(specialIndex);
            writer.Write(wave);
            writer.Write(phase2);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            rounds = reader.ReadInt32();
            specialIndex = reader.ReadInt32();
            wave = reader.ReadInt32();
            phase2 = reader.ReadBoolean();
        }

        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;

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
            Lighting.AddLight(NPC.Center, phase2 ? 0.8f : 0.6f, 0.2f, phase2 ? 0.2f : 0.7f);

            // Phase 2
            float threshold = CalamityWorld.revenge ? 0.7f : Expert ? 0.6f : 0.5f;
            if (!phase2 && NPC.life < NPC.lifeMax * threshold)
            {
                phase2 = true;
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.3f }, NPC.Center);
                Burst(DustID.Blood, 50);
                NPC.netUpdate = true;
            }

            // Nebula Blazes à 10 : parties dans toutes les directions
            UpdateBlazes();

            timer++;
            switch (state)
            {
                case State.Barrage:
                    Hover(p, 320f);
                    if (timer == 1)
                        Teleport(p);
                    if (timer % 50 == 25 && Server)
                        BarrageRound(p);
                    if (timer >= 50 * BarrageRounds)
                        EndBarrage(p);
                    break;
                case State.LaserWalls:
                    Hover(p, 360f);
                    LaserWalls(p);
                    break;
                case State.FocusedLasers:
                    Hover(p, 360f);
                    if (phase2)
                        Stars(p);
                    if (timer == 30 && Server)
                        FocusedVolley(p, Expert ? 6 : 3, false);
                    if (timer >= 90)
                        Next(State.Barrage);
                    break;
                case State.Starfall:
                    Hover(p, 360f);
                    Stars(p);
                    if (timer == 60 && Server)
                        SpawnBlazes(Expert ? 4 : 2);
                    if (timer >= 300)
                        Next(State.Barrage);
                    break;
                case State.FollowBelow:
                {
                    // Phase 2, après la 3e salve : sous le joueur, éventails de lasers qui visent devant lui
                    Vector2 below = p.Center + new Vector2(0f, 280f);
                    NPC.velocity = (below - NPC.Center) * 0.12f;
                    Stars(p);
                    int volleys = Expert ? 3 : 2;
                    if (timer % 70 == 40 && timer / 70 < volleys && Server)
                        FocusedVolley(p, Expert ? 6 : 3, true);
                    if (timer >= volleys * 70 + 40)
                        Next(State.Barrage);
                    break;
                }
            }
        }

        private void Hover(Player p, float height)
        {
            Vector2 spot = p.Center + new Vector2(Math.Sign(NPC.Center.X - p.Center.X) * 220f, -height + (float)Math.Sin(timer * 0.04f) * 30f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * 0.06f, 0.15f);
            NPC.spriteDirection = NPC.direction = p.Center.X > NPC.Center.X ? 1 : -1;
        }

        private void Teleport(Player p)
        {
            if (!Server)
                return;
            Burst(DustID.Shadowflame, 30);
            NPC.Center = p.Center + new Vector2(Main.rand.NextBool() ? -320f : 320f, Main.rand.NextFloat(-260f, -160f));
            NPC.velocity = Vector2.Zero;
            Burst(DustID.Shadowflame, 30);
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            NPC.netUpdate = true;
        }

        private void Burst(int dust, int n)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < n; i++)
                Dust.NewDustPerfect(NPC.Center, dust, Main.rand.NextVector2Circular(8f, 8f), 0, default, 1.6f).noGravity = true;
        }

        private void BarrageRound(Player p)
        {
            SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
            int shadows = Dv.Dv(1, 2, 3, 3), fires = Dv.Dv(2, 3, 4, 4);
            for (int i = 0; i < shadows + fires; i++)
            {
                Vector2 v = (p.Center - NPC.Center).SafeNormalize(Vector2.UnitY).RotatedBy(MathHelper.ToRadians(-30f + 60f * i / Math.Max(1, shadows + fires - 1))) * 7f;
                bool shadow = i < shadows;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, shadow ? ModContent.ProjectileType<PandoraShadowBall>() : ModContent.ProjectileType<PandoraFireball>(),
                    shadow ? Dv.ProjDamage(100, 150, 200, 250) : Dv.ProjDamage(50, 75, 100, 125), 0f, Main.myPlayer);
            }
            // [choix] Nebula Blazes à partir de 80 % de vie : 1 (2 en Expert) par salve
            if (NPC.life < NPC.lifeMax * 0.8f)
                SpawnBlazes(Expert ? 2 : 1);
        }

        private void EndBarrage(Player p)
        {
            int special = specialIndex % 3;
            specialIndex++;
            // Revengeance, phase 2, après la 1re salve : Baby Skeletron Head.exe (1 à la fois, 2 en Death)
            if (CalamityWorld.revenge && phase2 && special == 0 && Server
                && NPC.CountNPCS(ModContent.NPCType<BabySkeletronHead>()) < (CalamityWorld.death ? 2 : 1))
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<BabySkeletronHead>());
            Next(special switch
            {
                0 => State.LaserWalls,
                1 => State.FocusedLasers,
                _ => phase2 ? State.FollowBelow : State.Starfall,
            });
            wave = 0;
        }

        private void Next(State s)
        {
            state = s;
            timer = 0;
            NPC.netUpdate = true;
        }

        /// <summary>Murs : vagues gauche-droite, haut-bas, gauche-droite, haut-bas, les 4 (2 fois en Expert).</summary>
        private void LaserWalls(Player p)
        {
            int gap = Expert ? 70 : 100;
            int waves = Expert ? 10 : 5;
            if (phase2)
                Stars(p);
            if (CalamityWorld.revenge && timer % 60 == 30 && Server)
                FocusedVolley(p, 1, false);
            if (timer % gap == 20 && wave < waves && Server)
            {
                int kind = wave % 5;
                float speed = Expert ? 8f : 5f;
                if (kind == 4)
                {
                    Wall(p, 0, speed);
                    Wall(p, 1, speed);
                }
                else
                    Wall(p, kind % 2, speed);
                wave++;
                SoundEngine.PlaySound(SoundID.Item33, p.Center);
            }
            if (wave >= waves && timer % gap == gap - 1)
                Next(State.Barrage);
        }

        /// <summary>Deux murs face à face (axis 0 : de gauche et de droite ; 1 : du haut et du bas), un trou de 4 lasers chacun.</summary>
        private void Wall(Player p, int axis, float speed)
        {
            const int count = 30;
            const float spacing = 40f;
            int damage = Dv.ProjDamage(80, 120, 240, 240);
            foreach (int side in new[] { -1, 1 })
            {
                int hole = Main.rand.Next(count / 2 - 6, count / 2 + 3);
                for (int i = 0; i < count; i++)
                {
                    if (i >= hole && i < hole + 4)
                        continue;
                    float along = (i - count / 2f) * spacing;
                    Vector2 start = axis == 0
                        ? p.Center + new Vector2(side * 900f, along)
                        : p.Center + new Vector2(along, side * 600f);
                    Vector2 v = axis == 0 ? new Vector2(-side * speed, 0f) : new Vector2(0f, -side * speed);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), start, v, ModContent.ProjectileType<PandoraWallLaser>(), damage, 0f, Main.myPlayer);
                }
            }
        }

        /// <summary>Lasers concentrés en éventail ; <paramref name="predict"/> : visent où le joueur va.</summary>
        private void FocusedVolley(Player p, int count, bool predict)
        {
            SoundEngine.PlaySound(SoundID.Item72, NPC.Center);
            float speed = Expert ? 20f : 14f;
            Vector2 aim = predict ? p.Center + p.velocity * (NPC.Distance(p.Center) / speed) : p.Center;
            Vector2 dir = (aim - NPC.Center).SafeNormalize(Vector2.UnitY);
            for (int i = 0; i < count; i++)
            {
                float spread = count == 1 ? 0f : MathHelper.ToRadians(-15f + 30f * i / (count - 1));
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, dir.RotatedBy(spread) * speed, ModContent.ProjectileType<PandoraFocusedLaser>(),
                    Dv.ProjDamage(150, 250, 325, 325), 0f, Main.myPlayer, Main.rand.Next(2));
            }
        }

        private void Stars(Player p)
        {
            if (timer % 6 != 0 || !Server)
                return;
            Vector2 top = new Vector2(p.Center.X + Main.rand.NextFloat(-900f, 900f), p.Center.Y - 700f);
            Projectile.NewProjectile(NPC.GetSource_FromAI(), top, new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(9f, 13f)),
                ModContent.ProjectileType<PandoraStar>(), Dv.ProjDamage(80, 120, 120, 120), 0f, Main.myPlayer);
        }

        private void SpawnBlazes(int n)
        {
            if (!Server)
                return;
            for (int i = 0; i < n; i++)
            {
                if (CountBlazes() >= 10)
                    break;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<NebulaBlaze>(),
                    Dv.ProjDamage(50, 75, 100, 125), 0f, Main.myPlayer, NPC.whoAmI, Main.rand.NextFloat(MathHelper.TwoPi));
            }
        }

        private static int CountBlazes()
        {
            int n = 0, type = ModContent.ProjectileType<NebulaBlaze>();
            foreach (Projectile proj in Main.ActiveProjectiles)
                if (proj.type == type && proj.localAI[1] == 0f)
                    n++;
            return n;
        }

        private void UpdateBlazes()
        {
            if (!Server || CountBlazes() < 10)
                return;
            int type = ModContent.ProjectileType<NebulaBlaze>();
            foreach (Projectile proj in Main.ActiveProjectiles)
                if (proj.type == type && proj.localAI[1] == 0f)
                {
                    proj.localAI[1] = 1f;
                    proj.velocity = (proj.Center - NPC.Center).SafeNormalize(Main.rand.NextVector2Unit()) * 9f;
                    proj.timeLeft = 300;
                    proj.netUpdate = true;
                }
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                PandoraSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 50 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, phase2 ? DustID.Blood : DustID.Shadowflame, hit.HitDirection * 2f, -2f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = phase2 ? ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/Pandora/PandoraPhase2").Value : TextureAssets.Npc[Type].Value;
            SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, Color.White, 0.3f), 0f, tex.Size() / 2f, NPC.scale, fx, 0f);
            return false;
        }
    }

    /// <summary>
    /// Wiki : Baby Skeletron Head_exe.txt — serviteur de Pandora (Revengeance) : 399 PV, 999 de défense, 80 % de réduction,
    /// insensible aux debuffs ; vole lentement vers le joueur comme le Dungeon Guardian en crachant du feu grégeois de
    /// près (Dragon Fire 3 s) et tire des lasers concentrés de loin ; contact : Whispering Death 1 s (5 s en Death).
    /// [technique] « Les projectiles à tête chercheuse le visent en priorité » n'est pas fait. [choix] Feu toutes les 8
    /// images à moins de 300 px, laser toutes les 90 images au-delà de 500 px.
    /// </summary>
    public class BabySkeletronHead : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 40;
            NPC.height = 44;
            NPC.lifeMax = 399;
            NPC.damage = 250;
            NPC.defense = 999;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit2;
            NPC.DeathSound = SoundID.NPCDeath2;
            NPC.Calamity().DR = 0.8f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = 399;
            NPC.damage = CalamityWorld.death ? 500 : 250;
        }

        public override void AI()
        {
            if (!NPC.AnyNPCs(ModContent.NPCType<Pandora>()))
            {
                NPC.active = false;
                return;
            }
            NPC.TargetClosest();
            Player p = Main.player[NPC.target];
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(p.Center) * 4f, 0.05f);
            NPC.rotation += 0.25f;
            float dist = NPC.Distance(p.Center);
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(NPC.Center, DustID.Torch, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.4f).noGravity = true;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (dist < 300f && ++NPC.ai[0] % 8 == 0)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Unit() * Main.rand.NextFloat(3f, 6f),
                    ModContent.ProjectileType<PandoraGreekFire>(), Dv.ProjDamage(50, 75, 125, 210), 0f, Main.myPlayer);
            if (dist > 500f && ++NPC.ai[1] % 90 == 0)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 14f, ModContent.ProjectileType<PandoraFocusedLaser>(),
                    Dv.ProjDamage(100, 100, 100, 200), 0f, Main.myPlayer, 1f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) =>
            target.AddBuff(ModContent.BuffType<WhisperingDeath>(), CalamityWorld.death ? 300 : 60);
    }

    /// <summary>Boule qui poursuit le joueur 1,5 s puis file droit ; dessinée en poussière.</summary>
    public abstract class PandoraHoming : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected abstract int DustType { get; }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] < 90)
            {
                Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 9f, 0.05f);
            }
            for (int i = 0; i < 2; i++)
            {
                var d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), DustType, -Projectile.velocity * 0.1f, 0, default, 1.6f);
                d.noGravity = true;
            }
        }
    }

    public class PandoraShadowBall : PandoraHoming
    {
        protected override int DustType => DustID.Shadowflame;
    }

    public class PandoraFireball : PandoraHoming
    {
        protected override int DustType => DustID.Torch;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) =>
            target.AddBuff(BuffID.Daybreak, Dv.Dv(90, 180, 360, 360));
    }

    /// <summary>Laser d'un mur : file droit, dessiné en trait rouge.</summary>
    public class PandoraWallLaser : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 400;
        }

        public override void AI() => Lighting.AddLight(Projectile.Center, 0.7f, 0.1f, 0.2f);

        public override bool PreDraw(ref Color lightColor)
        {
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 60, 90),
                Projectile.velocity.ToRotation(), new Vector2(0.5f), new Vector2(36f, 6f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Laser concentré (ai[0] : 0 violet, 1 rouge, couleur seulement) ; Marked.</summary>
    public class PandoraFocusedLaser : ModProjectile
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

        public override void OnHitPlayer(Player target, Player.HurtInfo info) =>
            target.AddBuff(ModContent.BuffType<MarkedforDeath>(), Dv.Dv(30, 120, 240, 240));

        public override bool PreDraw(ref Color lightColor)
        {
            Color c = Projectile.ai[0] == 1f ? new Color(255, 70, 70) : new Color(190, 90, 255);
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), c,
                Projectile.velocity.ToRotation(), new Vector2(1f, 0.5f), new Vector2(70f, 5f), SpriteEffects.None);
            return false;
        }
    }

    public class PandoraStar : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FallingStar;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.MagicMirror, Vector2.Zero).noGravity = true;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 255, 200);
    }

    /// <summary>
    /// Nebula Blaze : tourne autour de Pandora (ai[0] = elle, ai[1] = angle) ; à 10, part dans toutes les directions
    /// (localAI[1] = 1) puis poursuit le joueur après 1 s ; Shadowflame 2,5 s (4 s en Expert).
    /// </summary>
    public class NebulaBlaze : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.NebulaBlaze1;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 3600;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.6f, 0.2f, 0.7f);
            Projectile.rotation += 0.2f;
            if (Projectile.localAI[1] == 0f)
            {
                NPC owner = Main.npc[(int)Projectile.ai[0]];
                if (!owner.active || owner.type != ModContent.NPCType<Pandora>())
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.ai[1] += 0.03f;
                Projectile.Center = owner.Center + new Vector2(110f, 0f).RotatedBy(Projectile.ai[1]);
                Projectile.velocity = Vector2.Zero;
                Projectile.timeLeft = 3600;
                return;
            }
            if (++Projectile.localAI[0] > 60)
            {
                Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 10f, 0.04f);
            }
        }

        public override bool CanHitPlayer(Player target) => Projectile.localAI[1] == 1f;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.ShadowFlame, Main.expertMode ? 240 : 150);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Feu grégeois du Baby Skeletron Head.exe : tombe et brûle (Dragon Fire 3 s).</summary>
    public class PandoraGreekFire : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.2f, 10f);
            Projectile.velocity.X *= 0.98f;
            Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Vector2.Zero, 0, default, 1.5f).noGravity = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Dragonfire>(), 180);
    }

    /// <summary>
    /// Invocation : un Skeletron Mask dans un Ashen Chest renommé « Infernal_Fire.exe », pendant une Blood Moon (le masque est
    /// consommé). [choix] Coffres vérifiés toutes les secondes ; Pandora apparaît au-dessus du joueur le plus proche du coffre.
    /// </summary>
    public class PandoraSystem : ModSystem
    {
        public static bool Downed;
        public const string ChestName = "Infernal_Fire.exe";

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedPandora"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedPandora");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !Main.bloodMoon || !Main.hardMode || Main.GameUpdateCount % 60 != 0
                || NPC.AnyNPCs(ModContent.NPCType<Pandora>()))
                return;
            int ashen = ModContent.TileType<CalamityMod.Tiles.FurnitureAshen.AshenChest>();
            for (int c = 0; c < Main.maxChests; c++)
            {
                Chest chest = Main.chest[c];
                if (chest == null || chest.name != ChestName || Main.tile[chest.x, chest.y].TileType != ashen)
                    continue;
                for (int slot = 0; slot < chest.item.Length; slot++)
                {
                    Item item = chest.item[slot];
                    if (item == null || item.type != ItemID.SkeletronMask || item.stack <= 0)
                        continue;
                    item.stack--;
                    if (item.stack <= 0)
                        item.TurnToAir();
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncChestItem, number: c, number2: slot);
                    int player = Player.FindClosest(new Vector2(chest.x, chest.y) * 16f, 32, 32);
                    if (Main.player[player].active)
                        NPC.SpawnOnPlayer(player, ModContent.NPCType<Pandora>());
                    return;
                }
            }
        }
    }
}
