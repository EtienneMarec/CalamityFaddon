using System;
using System.IO;
using CalamityFandom.Content.Biomes;
using CalamityFandom.Content.NPCs.Critters;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;
using EvercoldBuff = CalamityFandom.Content.Buffs.Evercold;

namespace CalamityFandom.Content.NPCs.SkyAbyss
{
    /// <summary>
    /// Wiki : Esserwyrm.txt — superboss-ver de la couche haute du Sky Abyss. Apparaît près des carrés 8 × 8 d'Esseric Ore,
    /// en fait deux fois le tour, puis chasse les créatures du Sky Abyss (cycle : tour du carré, pause de 5 s, ruée, tour
    /// d'une cible, retour au carré, 10 s d'attente) sans toucher le joueur tant qu'il ne l'a pas frappé ; les sbires ne le
    /// visent pas. Frappé : il finit son cycle, puis le combat commence (barre de vie). Phase 1 : poursuite lente avec du feu
    /// d'Evercold, spirale qui se resserre, 3 ruées qui laissent de la Scalar Stone (Revengeance). À 50 % : grossit 3 s,
    /// phase 2 très rapide, insensible aux débuffs : tour du joueur en laissant de la Scalar Stone, coins de l'écran d'où
    /// partent des boules d'Evercold chercheuses, pause de 5 s puis ruée énorme (Revengeance). Se soigne en tuant des
    /// créatures (table de la page). 6,8 / 8,6 / 10,4 / 12,2 millions de PV.
    /// Choix : docs/decisions.md, « Esserwyrm ».
    /// </summary>
    public class EsserwyrmHead : ModNPC
    {
        public const int Segments = 24;

        private ref float State => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        public bool Aggro => NPC.ai[2] == 1f;
        public bool Phase2 => NPC.ai[3] >= 2f;

        private Vector2 nest;
        private int preyIndex = -1;
        private int dashes;
        private float angle;
        private Vector2 corner;
        private static int phase2HeadSlot = -1;

        public override void Load() => phase2HeadSlot = Mod.AddBossHeadTexture(Texture + "2_Head_Boss");

        public override void SetStaticDefaults()
        {
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<EvercoldBuff>(), BuffID.OnFire, BuffID.CursedInferno,
                ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.HolyFlames>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            Hyperfish.EsserwyrmTypes.Add(Type);
            SkyAbyssFish.CrystalfishPrey.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 60;
            NPC.lifeMax = 6800000;
            NPC.damage = 700;
            NPC.defense = 60;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(platinum: 1);
            NPC.npcSlots = 10f;
            NPC.chaseable = false;
            SpawnModBiomes = new[] { ModContent.GetInstance<SkyAbyssUpperBiome>().Type };
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) =>
            NPC.lifeMax = (int)(Dv.Dv(6800000, 8600000, 10400000, 12200000) * balance);

        /// <summary>[choix] Rare : 0,004 dans la couche haute (×3 avec Wyrm Alert), un seul à la fois.</summary>
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!spawnInfo.Water || !spawnInfo.Player.InModBiome<SkyAbyssUpperBiome>() || NPC.AnyNPCs(Type))
                return 0f;
            return spawnInfo.Player.HasBuff<WyrmAlert>() ? 0.012f : 0.004f;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            // Au carré d'Esseric Ore le plus proche
            nest = NPC.Center;
            float best = float.MaxValue;
            foreach (Point p in SkyAbyssSystem.Nests)
            {
                Vector2 c = p.ToWorldCoordinates();
                if (c.Distance(NPC.Center) < best)
                {
                    best = c.Distance(NPC.Center);
                    nest = c;
                }
            }
            if (best < 16 * 200)
                NPC.Center = nest + new Vector2(0f, 300f);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int previous = NPC.whoAmI;
            for (int i = 1; i <= Segments; i++)
            {
                int type = i == Segments ? ModContent.NPCType<EsserwyrmTail>() : ModContent.NPCType<EsserwyrmBody>();
                int segment = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, previous, NPC.whoAmI, i);
                Main.npc[segment].realLife = NPC.whoAmI;
                Main.npc[segment].netUpdate = true;
                previous = segment;
            }
            NPC.netUpdate = true;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.WriteVector2(nest);
            writer.WriteVector2(corner);
            writer.Write(preyIndex);
            writer.Write(dashes);
            writer.Write(angle);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            nest = reader.ReadVector2();
            corner = reader.ReadVector2();
            preyIndex = reader.ReadInt32();
            dashes = reader.ReadInt32();
            angle = reader.ReadSingle();
        }

        public override void BossHeadSlot(ref int index)
        {
            if (Phase2 && phase2HeadSlot >= 0)
                index = phase2HeadSlot;
        }

        public override void HitEffect(NPC.HitInfo hit) => EsserwyrmBody.Provoke(NPC);

        public override bool CheckActive() => !Aggro;

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => Aggro;

        private void Next(float state)
        {
            State = state;
            Timer = 0f;
            NPC.netUpdate = true;
        }

        private void Steer(Vector2 point, float speed, float turn)
        {
            Vector2 want = (point - NPC.Center).SafeNormalize(Vector2.UnitY) * speed;
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, turn);
        }

        /// <summary>Créature du Sky Abyss (ou autre ennemi) la plus proche, ni Hyperfish ni boss.</summary>
        private NPC FindPrey(float range)
        {
            NPC best = null;
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.realLife == NPC.whoAmI || n.whoAmI == NPC.whoAmI || n.boss || n.friendly || n.townNPC || n.dontTakeDamage
                    || n.type == ModContent.NPCType<Hyperfish>() || n.Distance(NPC.Center) > range)
                    continue;
                if (best == null || n.Distance(NPC.Center) < best.Distance(NPC.Center))
                    best = n;
            }
            return best;
        }

        public override void AI()
        {
            // État partagé : boss (barre de vie) et cible des sbires une fois provoqué ; dégâts et taille de la phase
            NPC.boss = Aggro;
            NPC.chaseable = Aggro;
            Music = Aggro ? ModContent.GetInstance<CalamityMod.BiomeManagers.AbyssLayer4Biome>().Music : -1;
            NPC.damage = Phase2 ? Dv.Dv(500, 700, 900, 1100) : Dv.Dv(700, 900, 1100, 1300);
            if (Phase2 && NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                EsserwyrmBody.ImmuneAll(NPC);
                NPC.Size = new Vector2(80f);
            }
            Timer++;
            if (NPC.localAI[1] > 0f)
                NPC.localAI[1]--;
            Player player = Main.player[NPC.target];
            if (Aggro)
            {
                NPC.TargetClosest(false);
                player = Main.player[NPC.target];
                if (!player.active || player.dead || player.Distance(NPC.Center) > 8000f)
                {
                    NPC.velocity.Y -= 0.6f;
                    NPC.EncourageDespawn(60);
                    if (NPC.timeLeft < 10)
                        NPC.active = false;
                    Rotate();
                    return;
                }
            }

            switch (State)
            {
                // --- Cycle tant qu'il n'est pas (encore) en combat ---
                case 0: // deux tours du carré
                    angle += 0.035f;
                    Steer(nest + angle.ToRotationVector2() * 240f, 14f, 0.12f);
                    if (Timer >= 360)
                        Next(1);
                    break;
                case 1: // ralentit, 5 s
                    NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.velocity.SafeNormalize(Vector2.UnitX) * 2f, 0.05f);
                    if (Timer >= 300)
                    {
                        NPC prey = FindPrey(1600f);
                        preyIndex = prey?.whoAmI ?? -1;
                        Next(2);
                    }
                    break;
                case 2: // ruée sur la cible la plus proche (créature, ou le joueur s'il l'a provoqué)
                {
                    Entity target = PassiveTarget();
                    if (Timer == 1 && target != null)
                    {
                        NPC.velocity = NPC.SafeDirectionTo(target.Center) * 24f;
                        SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.7f }, NPC.Center);
                    }
                    if (target is NPC victim)
                        Bite(victim);
                    if (Timer >= 60)
                        Next(3);
                    break;
                }
                case 3: // tour de la cible suivante
                {
                    if (Timer == 1)
                        preyIndex = FindPrey(1600f)?.whoAmI ?? -1;
                    Entity target = PassiveTarget();
                    Vector2 center = target?.Center ?? nest;
                    angle += 0.05f;
                    Steer(center + angle.ToRotationVector2() * 180f, 16f, 0.12f);
                    if (target is NPC victim)
                        Bite(victim);
                    if (Timer >= 180)
                        Next(4);
                    break;
                }
                case 4: // ruée vers le carré, puis 10 s d'attente
                    if (Timer < 70)
                        Steer(nest, 22f, 0.1f);
                    else
                    {
                        angle += 0.02f;
                        Steer(nest + angle.ToRotationVector2() * 160f, 4f, 0.05f);
                    }
                    if (Timer >= 70 + 600)
                        Next(Aggro ? 10 : 0);
                    break;

                // --- Phase 1 ---
                case 10: // poursuite lente + feu d'Evercold
                    Steer(player.Center, 10f, 0.05f);
                    if (Timer % 45 == 0)
                        Shoot(NPC.SafeDirectionTo(player.Center) * 11f, false);
                    if (Timer >= 300)
                        Next(11);
                    break;
                case 11: // spirale qui se resserre
                {
                    float radius = MathHelper.Lerp(650f, 160f, Timer / 240f);
                    angle += 0.06f;
                    Steer(player.Center + angle.ToRotationVector2() * radius, 24f, 0.2f);
                    if (Timer >= 240)
                        Next(CalamityWorld.revenge ? 12 : 10);
                    break;
                }
                case 12: // Revengeance : 3 ruées qui laissent de la Scalar Stone
                    DashAttack(player, 30, 40, 28f);
                    break;
                case 20: // grossit 3 s, puis phase 2
                    NPC.velocity *= 0.95f;
                    NPC.scale = 1f + 0.35f * Timer / 180f;
                    if (Timer >= 180)
                    {
                        NPC.scale = 1f;
                        NPC.ai[3] = 2f;
                        SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                        Next(21);
                    }
                    break;

                // --- Phase 2 ---
                case 21: // tour du joueur en laissant de la Scalar Stone
                    angle += 0.075f;
                    Steer(player.Center + angle.ToRotationVector2() * 380f, 32f, 0.25f);
                    if (Timer % 3 == 0)
                        ScalarStone.PlaceAt(NPC.Center);
                    if (Timer >= 240)
                    {
                        dashes = 0;
                        Next(22);
                    }
                    break;
                case 22: // coins de l'écran : boules d'Evercold chercheuses
                    if (Timer == 1)
                    {
                        corner = new Vector2(Main.rand.NextBool() ? -1 : 1, Main.rand.NextBool() ? -1 : 1) * new Vector2(900f, 500f);
                        NPC.netUpdate = true;
                    }
                    Steer(player.Center + corner, 36f, 0.2f);
                    if (Timer == 50)
                        for (int k = 0; k < 6; k++)
                            Shoot(NPC.SafeDirectionTo(player.Center).RotatedBy(MathHelper.Lerp(-0.6f, 0.6f, k / 5f)) * 5f, true);
                    if (Timer >= 70)
                    {
                        if (++dashes >= 3)
                            Next(CalamityWorld.revenge ? 23 : 21);
                        else
                            Next(22);
                    }
                    break;
                case 23: // Revengeance : 5 s sur place, puis ruée énorme
                    if (Timer < 300)
                    {
                        angle += 0.08f;
                        Steer(NPC.Center + angle.ToRotationVector2() * 60f, 4f, 0.1f);
                    }
                    else if (Timer == 300)
                    {
                        NPC.velocity = NPC.SafeDirectionTo(player.Center) * 42f;
                        SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                    }
                    if (Timer >= 300)
                        NPC.damage = Dv.Dv(1000, 1400, 1800, 2200);
                    if (Timer >= 360)
                        Next(21);
                    break;
            }

            // Frappé au milieu du cycle : il le finit (état 4 → 10), puis la phase 2 à 50 %
            if (Aggro && !Phase2 && State >= 10 && State < 20 && NPC.life < NPC.lifeMax / 2)
                Next(20);
            Rotate();
        }

        private void Rotate() => NPC.rotation = NPC.velocity.ToRotation() + MathHelper.Pi;

        private Entity PassiveTarget()
        {
            if (Aggro)
            {
                Player p = Main.player[NPC.target];
                if (p.active && !p.dead)
                {
                    NPC prey = preyIndex >= 0 ? Main.npc[preyIndex] : null;
                    if (prey == null || !prey.active || p.Distance(NPC.Center) < prey.Distance(NPC.Center))
                        return p;
                }
            }
            if (preyIndex >= 0 && Main.npc[preyIndex].active)
                return Main.npc[preyIndex];
            return null;
        }

        /// <summary>3 ruées (élan, ruée) qui laissent de la Scalar Stone ; dégâts de ruée.</summary>
        private void DashAttack(Player player, int windup, int dash, float speed)
        {
            int cycle = windup + dash;
            int t = (int)Timer % cycle;
            if (t < windup)
            {
                NPC.velocity *= 0.92f;
                NPC.damage = Dv.Dv(700, 900, 1100, 1300);
            }
            else
            {
                if (t == windup)
                {
                    NPC.velocity = NPC.SafeDirectionTo(player.Center) * speed;
                    SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.6f }, NPC.Center);
                }
                NPC.damage = Dv.Dv(1000, 1400, 1800, 2200);
                if (Timer % 2 == 0)
                    ScalarStone.PlaceAt(NPC.Center);
            }
            if (Timer >= cycle * 3)
                Next(10);
        }

        private void Shoot(Vector2 velocity, bool homing)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ModContent.ProjectileType<EsserwyrmFire>(),
                Dv.ProjDamage(200, 400, 600, 800), 0f, Main.myPlayer, homing ? 1f : 0f);
        }

        /// <summary>Morsure d'une créature (serveur) ; s'il la tue, il se soigne (table de la page).</summary>
        private void Bite(NPC victim)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || NPC.localAI[1] > 0f || !NPC.Hitbox.Intersects(victim.Hitbox))
                return;
            NPC.localAI[1] = 20f;
            int damage = NPC.damage;
            bool kills = victim.life <= damage;
            if (kills && victim.ModNPC is SkyAbyssFish fish)
                fish.killedByEnemy = true;
            victim.SimpleStrikeNPC(damage, Math.Sign(victim.Center.X - NPC.Center.X), noPlayerInteraction: true);
            if (kills)
                Heal(HealFor(victim));
        }

        private int HealFor(NPC victim)
        {
            if (Phase2)
            {
                int max = victim.lifeMax;
                return max < 10000 ? SkyAbyssFish.Lerp4(5000, 10000) : max < 100000 ? SkyAbyssFish.Lerp4(25000, 50000) : SkyAbyssFish.Lerp4(75000, 150000);
            }
            if (victim.type == ModContent.NPCType<SkylineShark>())
                return SkyAbyssFish.Lerp4(1500, 3000);
            if (victim.type == ModContent.NPCType<Weaverbug>())
                return SkyAbyssFish.Lerp4(375, 750);
            if (victim.ModNPC is SkyAbyssFish)
                return SkyAbyssFish.Lerp4(300, 500);
            return SkyAbyssFish.Lerp4(100, 200);
        }

        public void Heal(int amount)
        {
            NPC.life = Math.Min(NPC.lifeMax, NPC.life + amount);
            NPC.HealEffect(amount);
            NPC.netUpdate = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<EvercoldBuff>(), 300);
            EsserwyrmBody.HealOnPlayerKill(NPC, target);
        }

        public override void OnKill() => EsserwyrmSystem.Downed = true;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
            EsserwyrmBody.Draw(NPC, Phase2 ? "EsserwyrmHead2" : "EsserwyrmHead", spriteBatch, screenPos, drawColor);
    }

    /// <summary>Segment : suit le précédent (ai[1]), tête ai[2], rang ai[3].</summary>
    public class EsserwyrmBody : ModNPC
    {
        protected virtual string Sprite => "EsserwyrmBody";

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<EvercoldBuff>(), BuffID.OnFire, BuffID.CursedInferno,
                ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.HolyFlames>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
            Hyperfish.EsserwyrmTypes.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 50;
            NPC.lifeMax = 6800000;
            NPC.damage = 300;
            NPC.defense = 60;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.netAlways = true;
            NPC.dontCountMe = true;
            NPC.chaseable = false;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
        }

        protected virtual int Damage(bool phase2) => phase2 ? Dv.Dv(500, 700, 800, 1100) : Dv.Dv(300, 500, 700, 900);

        public override bool CheckActive() => false;

        public override void HitEffect(NPC.HitInfo hit)
        {
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (head.active && head.ModNPC is EsserwyrmHead)
                Provoke(head, NPC);
        }

        /// <summary>Un coup d'un joueur (pas d'un autre ennemi) provoque le ver.</summary>
        public static void Provoke(NPC head, NPC struck = null)
        {
            struck ??= head;
            if (head.ai[2] == 1f || Main.netMode == NetmodeID.MultiplayerClient || struck.lastInteraction == 255)
                return;
            head.ai[2] = 1f;
            head.netUpdate = true;
        }

        public static void ImmuneAll(NPC npc)
        {
            for (int k = 0; k < npc.buffImmune.Length; k++)
                npc.buffImmune[k] = true;
        }

        public static void HealOnPlayerKill(NPC npc, Player target)
        {
            if (target.statLife > 0 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            NPC head = npc.realLife >= 0 ? Main.npc[npc.realLife] : npc;
            if (head.ModNPC is EsserwyrmHead worm)
                worm.Heal(worm.Phase2 ? SkyAbyssFish.Lerp4(100000, 200000) : SkyAbyssFish.Lerp4(10000, 20000));
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) =>
            Main.npc[(int)NPC.ai[2]].ModNPC is EsserwyrmHead { Aggro: true };

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => HealOnPlayerKill(NPC, target);

        public override void AI()
        {
            NPC previous = Main.npc[(int)NPC.ai[1]];
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (!head.active || head.ModNPC is not EsserwyrmHead worm || !previous.active)
            {
                NPC.life = 0;
                NPC.active = false;
                return;
            }
            NPC.chaseable = worm.Aggro;
            NPC.damage = Damage(worm.Phase2);
            NPC.defense = worm.Phase2 ? 40 : 60;
            if (worm.Phase2 && NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                ImmuneAll(NPC);
                NPC.Size = new Vector2(66f);
            }
            NPC.scale = head.scale;
            Vector2 toPrevious = previous.Center - NPC.Center;
            NPC.rotation = toPrevious.ToRotation() + MathHelper.Pi;
            float gap = (previous.ModNPC is EsserwyrmHead ? (worm.Phase2 ? 88f : 62f) : (worm.Phase2 ? 70f : 54f)) * head.scale;
            NPC.Center = previous.Center - toPrevious.SafeNormalize(Vector2.UnitX) * gap;
            NPC.velocity = Vector2.Zero;
        }

        public static bool Draw(NPC npc, string sprite, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/SkyAbyss/" + sprite).Value;
            SpriteEffects fx = Math.Abs(MathHelper.WrapAngle(npc.rotation)) > MathHelper.PiOver2 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            spriteBatch.Draw(tex, npc.Center - screenPos, null, npc.GetAlpha(drawColor), npc.rotation, tex.Size() / 2f, npc.scale, fx, 0f);
            return false;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool phase2 = Main.npc[(int)NPC.ai[2]].ModNPC is EsserwyrmHead { Phase2: true };
            return Draw(NPC, Sprite + (phase2 ? "2" : ""), spriteBatch, screenPos, drawColor);
        }
    }

    public class EsserwyrmTail : EsserwyrmBody
    {
        protected override string Sprite => "EsserwyrmTail";

        protected override int Damage(bool phase2) => phase2 ? Dv.Dv(600, 800, 1000, 1200) : Dv.Dv(400, 600, 800, 1000);
    }

    /// <summary>Feu d'Evercold de l'Esserwyrm (ai0 = 1 : boule lente chercheuse de la phase 2).</summary>
    public class EsserwyrmFire : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 1f)
            {
                Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                if (p.active && !p.dead)
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 7f, 0.02f);
            }
            for (int k = 0; k < 2; k++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(9f, 9f), DustID.IceTorch, -Projectile.velocity * 0.2f, 0, default, 2f);
                d.noGravity = true;
            }
            Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 1f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<EvercoldBuff>(), 300);
    }

    /// <summary>
    /// Scalar Stone (page de l'Esserwyrm) : bloc plein laissé par l'Esserwyrm, pioche 200 %, rien ne tombe quand on le casse.
    /// [choix] Image de la Scalar Esseric Brick ; posé seulement dans le Sky Abyss, sur des cases vides, hors de la bordure.
    /// </summary>
    public class ScalarStone : ModTile
    {
        public override string Texture => "CalamityFandom/Assets/WikiTiles/ScalarEssericBrick";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            MinPick = 200;
            DustType = DustID.Stone;
            HitSound = SoundID.Tink;
            AddMapEntry(new Color(30, 60, 110), CreateMapEntryName());
        }

        public override bool CanDrop(int i, int j) => false;

        public static void PlaceAt(Vector2 world)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !SkyAbyssSystem.Generated)
                return;
            Point c = world.ToTileCoordinates();
            Rectangle inner = SkyAbyssSystem.Area;
            inner.Inflate(-3, -3);
            int type = ModContent.TileType<ScalarStone>();
            for (int x = c.X - 1; x <= c.X + 1; x++)
                for (int y = c.Y - 1; y <= c.Y + 1; y++)
                {
                    if (!inner.Contains(x, y) || Main.tile[x, y].HasTile)
                        continue;
                    WorldGen.PlaceTile(x, y, type, mute: true, forced: true);
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendTileSquare(-1, x, y, 1);
                }
        }
    }

    public class EsserwyrmSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedEsserwyrm"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedEsserwyrm");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }
}
