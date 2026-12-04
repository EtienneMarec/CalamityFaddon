using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Garon
{
    /// <summary>
    /// Wiki : Garon.txt — « le gardien loyal de la Dark Sea », boss post-Moon Lord (après The Devourer of Gods) du Baron Strait,
    /// pêché avec un Delicious Worm (<see cref="GaronFishing"/>). Charges très rapides, arène bornée par deux piliers d'acide
    /// ({{dv|218,75|187,5}} blocs du joueur) et hauteur d'enrage (660 blocs, 555 en Revengeance) ; Delicious Meat mangée pendant
    /// le combat : trêve de 5 s une fois par combat (lui et les joueurs invulnérables, il ne fait rien et regagne 5 % de sa vie).
    /// Deux phases, six sous-phases (sept en Revengeance) avec les seuils de la page ; anneau de 3 cercles d'Acid Dust au début
    /// des sous-phases 4 à 6 en Expert ; à la mort, un anneau d'Acid Bombs qui explosent plus loin. Butin : infobox (WikiLoot).
    /// Choix : `docs/decisions.md`, « Garon ».
    /// </summary>
    [AutoloadBossHead]
    public class Garon : ModNPC
    {
        public const string TamingKey = "Garon";
        public const int TamingMeat = 10;

        private enum Attack
        {
            Charge, SlowCharge, FastCharge, TeleportFastCharge, TeleportSide, Wait, Wait3, BombLine, Tornadoes, HomingTornado, HomingGarnado,
            BigTornado, BulletHell, BulletHellStar, HomingRing, GunSpread, FishDustWall, Acidballs, MassiveRings,
        }

        private static readonly Attack[][] Patterns =
        {
            new[] { Attack.Charge, Attack.Charge, Attack.BombLine, Attack.Charge, Attack.FastCharge, Attack.Tornadoes },
            new[] { Attack.Charge, Attack.Charge, Attack.Wait, Attack.FastCharge, Attack.BulletHell, Attack.Wait3, Attack.SlowCharge, Attack.SlowCharge,
                Attack.HomingRing, Attack.HomingGarnado, Attack.GunSpread },
            new[] { Attack.Charge, Attack.FastCharge, Attack.FastCharge, Attack.HomingRing, Attack.BombLine, Attack.Charge, Attack.FastCharge,
                Attack.HomingTornado, Attack.BulletHellStar },
            new[] { Attack.BigTornado, Attack.Charge, Attack.Charge, Attack.FishDustWall, Attack.FastCharge, Attack.FastCharge, Attack.Acidballs,
                Attack.Charge, Attack.Charge, Attack.BulletHell },
            new[] { Attack.BigTornado, Attack.FastCharge, Attack.FastCharge, Attack.BulletHell, Attack.FastCharge, Attack.FastCharge, Attack.Acidballs,
                Attack.FastCharge, Attack.FastCharge, Attack.FishDustWall },
            new[] { Attack.BigTornado, Attack.TeleportFastCharge, Attack.TeleportFastCharge, Attack.FishDustWall, Attack.TeleportFastCharge,
                Attack.TeleportFastCharge, Attack.Acidballs, Attack.TeleportFastCharge, Attack.BulletHellStar },
            new[] { Attack.TeleportSide, Attack.FastCharge, Attack.FastCharge, Attack.BulletHell, Attack.Wait3 },
        };

        private ref float Step => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float Counter => ref NPC.ai[2];
        private ref float Subphase => ref NPC.ai[3];

        private Vector2 arenaCenter;
        private bool initialized, truceUsed, telegraph, noContact, expertRings;
        private int truce;
        private Vector2 stored;
        private float circleAngle;

        private Player Target => Main.player[NPC.target];
        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        public bool Enraged { get; private set; }

        private static float ArenaHalfWidth => (CalamityWorld.revenge ? 187.5f : 218.75f) * 16f;
        private static float EnrageHeight => (CalamityWorld.revenge ? 555f : 660f) * 16f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.TrailCacheLength[Type] = 6;
            NPCID.Sets.TrailingMode[Type] = 1;
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.PearlAura>(), BuffID.Venom })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 90;
            NPC.height = 64;
            NPC.lifeMax = 1085000;
            NPC.damage = 330;
            NPC.defense = 90;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Item.buyPrice(platinum: 1);
            NPC.npcSlots = 15f;
            NPC.scale = 1.5f;
            NPC.Calamity().DR = 0.22f;
            if (!Main.dedServ)
                Music = MusicID.Boss4;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(1085000, 1736000, 2080000, 2080000) * balance);
            NPC.damage = Dv.Dv(330, 528, 660, 759);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Garon.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(arenaCenter);
            writer.Write(initialized);
            writer.Write(truceUsed);
            writer.Write(truce);
            writer.WriteVector2(stored);
            writer.Write(circleAngle);
            writer.Write(expertRings);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            arenaCenter = reader.ReadVector2();
            initialized = reader.ReadBoolean();
            truceUsed = reader.ReadBoolean();
            truce = reader.ReadInt32();
            stored = reader.ReadVector2();
            circleAngle = reader.ReadSingle();
            expertRings = reader.ReadBoolean();
        }

        // Dégâts des projectiles de la page, x5 pendant l'enrage, +10 % dans la 7e sous-phase
        private int Dmg(int n, int e, int r, int d)
        {
            float mult = (Enraged ? 5f : 1f) * (Subphase == 6f ? 1.1f : 1f);
            return (int)(Dv.ProjDamage(n, e, r, d) * mult);
        }

        private int BombDamage => Dmg(180, 300, 332, 348);
        private int FishnadoDamage => Dmg(200, 340, 376, 396);
        private int GarnadoDamage => Dmg(300, 520, 548, 564);
        private int DustDamage => Subphase >= 3f ? Dmg(250, 440, 464, 476) : Dmg(180, 300, 332, 348);
        private int AcidballDamage => Dmg(250, 440, 464, 476);
        public int DeathRingDamage => Dmg(300, 500, 550, 632);

        /// <summary>Sous-phase (0 à 6) d'après la vie : seuils {{dv}} de la page (Death : commence en sous-phase 2 et 5).</summary>
        private int WantedSubphase()
        {
            float life = NPC.life / (float)NPC.lifeMax;
            bool death = CalamityWorld.death;
            if (life > 0.55f)
            {
                if (life > Dv.Dv(75, 85, 90, 90) / 100f && !death)
                    return 0;
                return life > (death ? 0.6f : Dv.Dv(625, 700, 750, 800) / 1000f) ? 1 : 2;
            }
            if (CalamityWorld.revenge && life <= (death ? 0.3f : 0.11f))
                return 6;
            if (life > (death ? 0.65f : Dv.Dv(275, 385, 440, 440) / 1000f) && !death)
                return 3;
            return life > (death ? 0.3f : Dv.Dv(138, 220, 275, 358) / 1000f) ? 4 : 5;
        }

        private float Speed => (1f + (Main.expertMode ? 0.15f : 0f) + (CalamityWorld.revenge ? 0.1f : 0f) + (CalamityWorld.death ? 0.1f : 0f)) * (Enraged ? 1.6f : 1f);

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead || NPC.Distance(Target.Center) > 10000f)
            {
                NPC.velocity.Y += 0.5f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            if (!initialized)
            {
                initialized = true;
                arenaCenter = Target.Center;
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                NPC.netUpdate = true;
            }
            Lighting.AddLight(NPC.Center, 0.3f, 0.7f, 0.2f);
            PillarsAndEnrage();
            if (Truce())
                return;
            if (CheckTaming())
                return;

            int wanted = WantedSubphase();
            if (wanted != (int)Subphase)
            {
                if (wanted >= 3 && Subphase < 3f && !Main.dedServ)
                    Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.CalamityFandom.NPCs.Garon.Phase2"), 120, 220, 90);
                Subphase = wanted;
                Step = Timer = Counter = 0f;
                expertRings = Main.expertMode && wanted >= 3 && wanted <= 5;
                NPC.netUpdate = true;
            }
            telegraph = false;
            noContact = false;
            Timer++;
            Attack attack = expertRings ? Attack.MassiveRings : Patterns[(int)Subphase][(int)Step % Patterns[(int)Subphase].Length];
            if (Run(attack))
            {
                if (expertRings)
                    expertRings = false;
                else
                    Step++;
                Timer = Counter = 0f;
                NPC.netUpdate = true;
            }
            NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
            NPC.rotation = NPC.velocity.Length() > 2f ? NPC.velocity.ToRotation() + (NPC.spriteDirection == 1 ? 0f : MathHelper.Pi) : 0f;
        }

        /// <summary>Piliers d'acide aux bords de l'arène (dégâts énormes au contact) ; enrage hors de l'arène ou trop haut.</summary>
        private void PillarsAndEnrage()
        {
            float left = arenaCenter.X - ArenaHalfWidth, right = arenaCenter.X + ArenaHalfWidth;
            bool enraged = false;
            foreach (Player p in Main.ActivePlayers)
            {
                if (p.dead)
                    continue;
                if (p.Center.X < left || p.Center.X > right || p.Center.Y < arenaCenter.Y - EnrageHeight)
                    enraged = true;
                if ((Math.Abs(p.Center.X - left) < 40f || Math.Abs(p.Center.X - right) < 40f) && p.whoAmI == Main.myPlayer && !p.immune)
                {
                    p.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), Dmg(600, 900, 1000, 1100), 0);
                    p.AddBuff(ModContent.BuffType<DragonAcid>(), 3 * 60);
                }
            }
            Enraged = enraged;
            if (!Main.dedServ)
                foreach (float x in new[] { left, right })
                    for (int i = 0; i < 6; i++)
                    {
                        Vector2 pos = new(x + Main.rand.NextFloat(-30f, 30f), Main.screenPosition.Y + Main.rand.NextFloat(Main.screenHeight));
                        if (Math.Abs(pos.X - Main.LocalPlayer.Center.X) < Main.screenWidth)
                            Dust.NewDustPerfect(pos, DustID.GreenTorch, new Vector2(0f, -3f), 100, default, 2.2f).noGravity = true;
                    }
        }

        /// <summary>Delicious Meat mangée pendant le combat : 5 s de trêve, une fois par combat.</summary>
        private bool Truce()
        {
            if (!truceUsed)
            {
                int meat = ModContent.ItemType<CalamityMod.Items.Potions.Food.DeliciousMeat>();
                foreach (Player p in Main.ActivePlayers)
                    if (!p.dead && p.itemAnimation > 0 && p.itemAnimation == p.itemAnimationMax - 1 && p.HeldItem.type == meat)
                    {
                        truceUsed = true;
                        truce = 300;
                        NPC.netUpdate = true;
                        if (!Main.dedServ)
                            Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.CalamityFandom.NPCs.Garon.Truce"), 120, 220, 90);
                        break;
                    }
            }
            if (truce <= 0)
            {
                NPC.dontTakeDamage = false;
                return false;
            }
            truce--;
            NPC.dontTakeDamage = true;
            NPC.velocity *= 0.9f;
            NPC.life = Math.Min(NPC.lifeMax, NPC.life + (int)Math.Ceiling(NPC.lifeMax * 0.05f / 300f));
            foreach (Player p in Main.ActivePlayers)
            {
                p.immune = true;
                p.immuneTime = Math.Max(p.immuneTime, 2);
            }
            return true;
        }

        /// <summary>Taming : les Delicious Meat jetées sur lui sont mangées (10 pour l'apprivoiser).</summary>
        private bool CheckTaming()
        {
            if (!Server)
                return false;
            Rectangle box = NPC.Hitbox;
            box.Inflate(60, 60);
            int meat = ModContent.ItemType<CalamityMod.Items.Potions.Food.DeliciousMeat>(), eaten = 0;
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item it = Main.item[i];
                if (!it.active || it.type != meat || !it.Hitbox.Intersects(box))
                    continue;
                eaten += it.stack;
                it.TurnToAir();
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncItem, number: i);
            }
            if (eaten > 0)
            {
                SoundEngine.PlaySound(SoundID.Item2, NPC.Center);
                TamingSystem.AddProgress(TamingKey, eaten);
            }
            return false;
        }

        private void Shoot(Vector2 pos, Vector2 vel, int type, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, vel, type, damage, 0f, Main.myPlayer, ai0, ai1, ai2);
        }

        private void Hover(Vector2 destination, float speed, float inertia)
        {
            Vector2 want = (destination - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(destination) / 6f + 2f);
            NPC.velocity = (NPC.velocity * (inertia - 1f) + want) / inertia;
        }

        /// <summary>Vitesse de charge selon la distance (« difficile à distancer »).</summary>
        private float ChargeSpeed(float mult) => (24f + Math.Min(NPC.Distance(Target.Center) / 60f, 16f)) * Speed * mult;

        private bool Charge(float mult, int windup, int length)
        {
            if (Timer < windup)
            {
                NPC.velocity *= 0.9f;
                NPC.velocity += NPC.SafeDirectionTo(Target.Center) * 0.6f;
                return false;
            }
            if (Timer == windup)
            {
                NPC.velocity = NPC.SafeDirectionTo(Target.Center + Target.velocity * 10f) * ChargeSpeed(mult);
                SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
            }
            return Timer >= windup + length;
        }

        private void Teleport(Vector2 to)
        {
            if (!Server)
                return;
            for (int i = 0; i < 30; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GreenTorch, 0f, 0f, 100, default, 2f);
            NPC.Center = to;
            NPC.velocity = Vector2.Zero;
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            NPC.netUpdate = true;
        }

        private bool Run(Attack attack)
        {
            float death = CalamityWorld.death ? 0.75f : 1f;
            switch (attack)
            {
                case Attack.Charge:
                    return Charge(1f, (int)(25 * death / Speed), 45);
                case Attack.SlowCharge:
                    return Charge(0.6f, (int)(30 * death), 60);
                case Attack.TeleportFastCharge:
                case Attack.FastCharge:
                    // Une seconde immobile et un rugissement (40 % de réduction de dégâts), puis deux fois plus vite et loin
                    if (Timer == 1f)
                    {
                        if (attack == Attack.TeleportFastCharge)
                            Teleport(Target.Center + new Vector2(Main.rand.NextBool() ? -500f : 500f, -200f));
                        SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                    }
                    if (Timer < 60f * death)
                    {
                        telegraph = true;
                        NPC.velocity *= 0.85f;
                        return false;
                    }
                    if (Timer < 60f * death + 1f)
                    {
                        NPC.velocity = NPC.SafeDirectionTo(Target.Center + Target.velocity * 12f) * ChargeSpeed(2f);
                        SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
                    }
                    return Timer >= 60f * death + 50f;
                case Attack.TeleportSide:
                    if (Timer == 1f)
                        Teleport(Target.Center + new Vector2(Main.rand.NextBool() ? -650f : 650f, 0f));
                    return Timer >= 20f;
                case Attack.Wait:
                    NPC.velocity *= 0.95f;
                    return Timer >= 40f * death;
                case Attack.Wait3:
                    Hover(Target.Center + new Vector2(0f, -350f), 10f, 20f);
                    return Timer >= 180f * death;
                case Attack.BombLine:
                    // Ligne d'Acid Bombs : lentes, puis accélèrent et suivent le joueur en tournant mal
                    Hover(Target.Center + new Vector2(0f, -400f), 14f * Speed, 15f);
                    if (Timer == 30f)
                    {
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                        Vector2 dir = NPC.SafeDirectionTo(Target.Center), side = dir.RotatedBy(MathHelper.PiOver2);
                        for (int i = -4; i <= 4; i++)
                            Shoot(NPC.Center + side * i * 60f, dir * 2f, ModContent.ProjectileType<GaronAcidBomb>(), BombDamage);
                    }
                    return Timer >= 70f;
                case Attack.Tornadoes:
                    // Deux Acid Tornadoes qui tombent en diagonale et deviennent des Fishnadoes
                    NPC.velocity *= 0.95f;
                    if (Timer == 20f)
                    {
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                        for (int s = -1; s <= 1; s += 2)
                            Shoot(NPC.Center, new Vector2(s * 7f, 7f), ModContent.ProjectileType<AcidTornado>(), FishnadoDamage, 0f);
                    }
                    return Timer >= 60f;
                case Attack.HomingTornado:
                case Attack.HomingGarnado:
                case Attack.BigTornado:
                    // Acid Tornado qui suit le joueur : Fishnado, ou Garnado à la position du joueur (gros en phase 2)
                    NPC.velocity *= 0.95f;
                    if (Timer == 20f)
                    {
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                        float mode = attack == Attack.HomingTornado ? 1f : attack == Attack.HomingGarnado ? 2f : 3f;
                        Shoot(NPC.Center, NPC.SafeDirectionTo(Target.Center) * 9f, ModContent.ProjectileType<AcidTornado>(),
                            mode == 1f ? FishnadoDamage : GarnadoDamage, mode);
                    }
                    return Timer >= 60f;
                case Attack.BulletHell:
                case Attack.BulletHellStar:
                    // Téléporté au-dessus du joueur, tourne en cercle en tirant des anneaux d'Acid Dust avec des ouvertures
                    noContact = true;
                    telegraph = true;
                    if (Timer == 1f)
                    {
                        Teleport(Target.Center + new Vector2(0f, -420f));
                        stored = Target.Center + new Vector2(0f, -420f);
                        circleAngle = 0f;
                    }
                    circleAngle += 0.06f;
                    NPC.velocity = (stored + circleAngle.ToRotationVector2() * 220f - NPC.Center) * 0.3f;
                    if (Timer > 20f && Timer % (int)Math.Max(6f, 14f * death) == 0f)
                    {
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                        int count = 24;
                        int gap = Main.rand.Next(count), gapSize = Main.rand.Next(2, 5);
                        float start = Main.rand.NextFloat(MathHelper.TwoPi);
                        for (int i = 0; i < count; i++)
                        {
                            if ((i - gap + count) % count < gapSize)
                                continue;
                            float angle = start + MathHelper.TwoPi * i / count;
                            float speed = attack == Attack.BulletHellStar ? 5f * (1f + 0.45f * (float)Math.Cos(5f * (angle - start))) : 6f;
                            Shoot(NPC.Center, angle.ToRotationVector2() * speed, ModContent.ProjectileType<AcidDust>(), DustDamage);
                        }
                    }
                    return Timer >= 240f;
                case Attack.HomingRing:
                case Attack.MassiveRings:
                    // Anneau d'Acid Dust qui file vers la position du joueur au début de l'attaque, après un long moment
                    if (attack == Attack.HomingRing)
                    {
                        circleAngle += 0.12f;
                        NPC.velocity = circleAngle.ToRotationVector2().RotatedBy(MathHelper.PiOver2) * 16f * Speed;
                    }
                    else
                        Hover(Target.Center + new Vector2(0f, -450f), 12f, 15f);
                    if (Timer == 1f)
                    {
                        stored = Target.Center;
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                        if (attack == Attack.HomingRing)
                            for (int i = 0; i < 24; i++)
                                Shoot(NPC.Center + (MathHelper.TwoPi * i / 24f).ToRotationVector2() * 160f, Vector2.Zero, ModContent.ProjectileType<AcidDust>(),
                                    DustDamage, 1f, stored.X, stored.Y);
                        else
                            for (int ring = 1; ring <= 3; ring++)
                                for (int i = 0; i < 30; i++)
                                    Shoot(Target.Center + (MathHelper.TwoPi * i / 30f).ToRotationVector2() * (300f + ring * 220f), Vector2.Zero,
                                        ModContent.ProjectileType<AcidDust>(), DustDamage, 2f, Target.Center.X, Target.Center.Y);
                    }
                    return Timer >= (attack == Attack.HomingRing ? 80f : 200f);
                case Attack.GunSpread:
                    // « Creates a Gun which Acids bullets in a spread motion »
                    Hover(Target.Center + new Vector2(NPC.Center.X < Target.Center.X ? -450f : 450f, -150f), 14f, 12f);
                    if (Timer % 30f == 0f && Timer <= 90f)
                    {
                        SoundEngine.PlaySound(SoundID.Item11, NPC.Center);
                        Vector2 dir = NPC.SafeDirectionTo(Target.Center);
                        for (int i = -3; i <= 3; i++)
                            Shoot(NPC.Center, dir.RotatedBy(i * 0.12f) * 12f, ModContent.ProjectileType<AcidDust>(), DustDamage);
                    }
                    return Timer >= 110f;
                case Attack.FishDustWall:
                case Attack.Acidballs:
                    // Vol horizontal : mur de Homing Fish Dust, ou Garon Acidballs soumises à la gravité qui éclatent en trois
                    if (Timer == 1f)
                    {
                        float side = NPC.Center.X < Target.Center.X ? -1f : 1f;
                        Teleport(Target.Center + new Vector2(side * 900f, -350f));
                        stored = Target.Center;
                        NPC.velocity = new Vector2(-side * 20f * Speed, 0f);
                    }
                    if (attack == Attack.FishDustWall && Timer % 5f == 0f)
                        Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<AcidDust>(), DustDamage, 1f, stored.X, stored.Y);
                    if (attack == Attack.Acidballs && Timer % (CalamityWorld.death ? 7f : 10f) == 0f)
                        Shoot(NPC.Center, new Vector2(NPC.velocity.X * 0.3f, 2f), ModContent.ProjectileType<GaronAcidball>(), AcidballDamage);
                    return Timer >= 90f;
            }
            return true;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => !noContact && truce <= 0;

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (telegraph)
                modifiers.FinalDamage *= 0.6f;
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Enraged)
                modifiers.SourceDamage *= 5f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<DragonAcid>(), 3 * 60);

        public override void OnKill()
        {
            // Anneau d'Acid Bombs qui s'éloignent puis explosent (le temps de ramasser le butin)
            for (int i = 0; i < 24; i++)
                Shoot(NPC.Center, (MathHelper.TwoPi * i / 24f).ToRotationVector2() * 9f, ModContent.ProjectileType<GaronAcidBomb>(), DeathRingDamage, 1f);
            if (!TamingSystem.TamingNow)
                GaronSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.None;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 80 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, NPC.life <= 0 ? DustID.GreenTorch : DustID.Blood, hit.HitDirection * 2f, -2f, 0, default, 1.5f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 origin = tex.Size() / 2f;
            if (NPC.velocity.Length() > 15f)
                for (int i = 0; i < NPC.oldPos.Length; i++)
                    spriteBatch.Draw(tex, NPC.oldPos[i] + NPC.Size / 2f - screenPos, null, drawColor * (0.4f - i * 0.06f), NPC.rotation, origin, NPC.scale, fx, 0f);
            Color color = truce > 0 ? Color.Lerp(drawColor, Color.LightGreen, 0.5f) : Enraged ? Color.Lerp(drawColor, Color.Red, 0.4f) : drawColor;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, color, NPC.rotation, origin, NPC.scale, fx, 0f);
            return false;
        }
    }

    /// <summary>Acid Bomb : lente puis accélère vers le joueur en tournant mal ; ai[0] = 1 : anneau de mort (pas de suivi, explose).</summary>
    public class GaronAcidBomb : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Garon/GaronAcidBomb";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.scale = 1.6f;
        }

        public override void AI()
        {
            Projectile.rotation += 0.15f;
            Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.1f);
            if (Projectile.ai[0] == 1f)
            {
                Projectile.velocity *= 0.97f;
                if (Projectile.timeLeft > 150)
                    Projectile.timeLeft = 150;
                if (Projectile.timeLeft == 1)
                    Explode();
                return;
            }
            Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
            float speed = Math.Min(Projectile.velocity.Length() * 1.04f, 20f);
            Vector2 want = Projectile.SafeDirectionTo(target.Center) * speed;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity.SafeNormalize(Vector2.UnitY) * speed, want, 0.025f);
        }

        private void Explode()
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Projectile.Resize(120, 120);
            Projectile.Damage();
            for (int i = 0; i < 25; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch, 0f, 0f, 100, default, 2.2f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<DragonAcid>(), 3 * 60);
    }

    /// <summary>
    /// Acid Dust (en poussière) ; ai[0] = 0 : tout droit ; 1 : immobile 75 images puis file vers (ai[1], ai[2]) ; 2 : immobile
    /// 3 s puis file vers (ai[1], ai[2]) (anneaux de l'Expert).
    /// </summary>
    public class AcidDust : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Garon/GaronAcidBomb";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 420;
        }

        public override void AI()
        {
            if (Projectile.ai[0] != 0f)
            {
                int delay = Projectile.ai[0] == 2f ? 180 : 75;
                int age = 420 - Projectile.timeLeft;
                if (age == delay)
                    Projectile.velocity = (new Vector2(Projectile.ai[1], Projectile.ai[2]) - Projectile.Center).SafeNormalize(Vector2.UnitY) * 13f;
            }
            if (!Main.dedServ)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GreenTorch, Projectile.velocity * 0.2f, 100, default, 1.6f);
                d.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<DragonAcid>(), 3 * 60);
    }

    /// <summary>Garon Acidball : tombe, puis au sol ou au bout d'1 s relance trois Acidballs en l'air qui ne se divisent pas (ai[0] = 1).</summary>
    public class GaronAcidball : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Garon/GaronAcidBomb";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 400;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.GreenTorch, Vector2.Zero, 100, default, 2f).noGravity = true;
            if (Projectile.ai[0] == 0f && ++Projectile.ai[1] >= 60f)
                Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Projectile.ai[0] != 0f || Main.myPlayer != Projectile.owner)
                return;
            for (int i = -1; i <= 1; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(0f, 10f), new Vector2(i * 3f, -10f), Type,
                    Projectile.damage, 0f, Projectile.owner, 1f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<DragonAcid>(), 3 * 60);
    }

    /// <summary>
    /// Acid Tornado ; ai[0] = 0 : tombe en diagonale, Fishnado au sol ou au bout d'1 s ; 1 : suit le joueur, Fishnado au contact ;
    /// 2 : suit le joueur, Garnado sur lui ; 3 : gros, Garnado. Les Garnadoes de la phase 2 sont plus petits et durent plus.
    /// </summary>
    public class AcidTornado : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Garon/GaronAcidBomb";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.scale = Projectile.ai[0] == 3f ? 2f : 1f;
            if (Projectile.ai[0] == 0f)
            {
                if (++Projectile.ai[1] >= 60f)
                    Projectile.Kill();
            }
            else
            {
                Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 11f, 0.04f);
                if (target.Hitbox.Intersects(Projectile.Hitbox))
                    Projectile.Kill();
            }
            if (!Main.dedServ)
                for (int i = 0; i < 3; i++)
                {
                    Vector2 pos = Projectile.Center + new Vector2((float)Math.Sin(Main.GameUpdateCount * 0.3f + i * 2f) * 14f * Projectile.scale, (i - 1) * 10f * Projectile.scale);
                    Dust.NewDustPerfect(pos, DustID.GreenTorch, Vector2.Zero, 100, default, 1.5f * Projectile.scale).noGravity = true;
                }
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public override void OnKill(int timeLeft)
        {
            if (Main.myPlayer != Projectile.owner)
                return;
            bool garnado = Projectile.ai[0] >= 2f;
            Vector2 at = Projectile.Center;
            if (garnado)
                at = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)].Center;
            bool phase2 = NPC.AnyNPCs(ModContent.NPCType<Garon>()) && Main.npc[NPC.FindFirstNPC(ModContent.NPCType<Garon>())].ai[3] >= 3f;
            float scale = garnado ? (phase2 && Projectile.ai[0] == 2f ? 1.4f : 2f) : 1f;
            int life = garnado ? (phase2 ? 600 : 360) : 300;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<Fishnado>(), Projectile.damage, 0f, Projectile.owner,
                scale, life, garnado ? 1f : 0f);
        }
    }

    /// <summary>Fishnado (ou Garnado, ai[2] = 1) : tornade qui reste en place ; ai[0] = taille, ai[1] = durée.</summary>
    public class Fishnado : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Sharknado;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 6;

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 180;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.timeLeft = (int)Math.Max(60f, Projectile.ai[1]);
                Vector2 center = Projectile.Center;
                Projectile.scale = Math.Max(1f, Projectile.ai[0]);
                Projectile.width = (int)(60 * Projectile.scale);
                Projectile.height = (int)(180 * Projectile.scale);
                Projectile.Center = center;
                SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
            }
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Projectile.velocity = Vector2.Zero;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            int fh = tex.Height / Main.projFrames[Type];
            var frame = new Rectangle(0, fh * Projectile.frame, tex.Width, fh);
            Color color = (Projectile.ai[2] == 1f ? new Color(120, 220, 90) : new Color(150, 230, 170)) * 0.85f;
            float fade = Math.Min(1f, Projectile.timeLeft / 30f);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, color * fade, 0f, new Vector2(tex.Width / 2f, fh / 2f),
                new Vector2(Projectile.width / (float)tex.Width, Projectile.height / (float)fh), SpriteEffects.None);
            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) =>
            target.AddBuff(ModContent.BuffType<DragonAcid>(), (Projectile.ai[2] == 1f ? 7 : 5) * 60);
    }

    /// <summary>
    /// Dragon Acid (infobox de Garon : « Losing life, reduced movement speed »). [choix] -20 PV/s, -15 % de vitesse ; icône du
    /// Venom de Terraria (pas d'image sur le wiki).
    /// </summary>
    public class DragonAcid : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Venom;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.lifeRegen > 0)
                player.lifeRegen = 0;
            player.lifeRegenTime = 0;
            player.lifeRegen -= 40;
            player.moveSpeed -= 0.15f;
        }
    }

    /// <summary>Garon est-il vaincu dans ce monde (sauvegardé).</summary>
    public class GaronSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedGaron"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedGaron");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>Pêcher avec un Delicious Worm dans le Baron Strait fait venir Garon (« Spawn »).</summary>
    public class GaronFishing : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (attempt.playerFishingConditions.BaitItemType != ModContent.ItemType<DeliciousWorm>() || !Player.InModBiome<Biomes.BaronStraitBiome>()
                || attempt.inLava || attempt.inHoney || NPC.AnyNPCs(ModContent.NPCType<Garon>()))
                return;
            npcSpawn = ModContent.NPCType<Garon>();
            itemDrop = -1;
        }
    }
}
