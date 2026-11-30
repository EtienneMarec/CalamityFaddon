using System;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Taming;
using CalamityMod;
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

namespace CalamityFandom.Content.NPCs.Derellect
{
    /// <summary>
    /// Wiki : The Derellect.txt — boss mécanique optionnel (avec Plantera et Calamitas), cerveau robotique. Il suit le joueur
    /// en calant souvent et crache des étincelles ; ses Signal Drones le soignent tant qu'il est blessé et attaquent : rangées
    /// reliées par une impulsion puis ruée du boss, lasers depuis le drone le plus solide, salves depuis le bas de l'écran,
    /// ligne qui tourne et fonce. Phase 2 (la moitié des drones détruits) : lasers plus rapides, un drone à 1 PV fonce et
    /// explose. Phase 3 (plus de drones) : plus de soin, gerbes d'étincelles qui restent au sol, Signal Beam immobile pendant
    /// qu'il avance, vague de lasers qui descend. Expert : téléportations ; Revengeance : anneaux de drones, furieux sous
    /// 25 %. Invocation : un Mechanical Worm avec une Bloody Vein (familier) équipée. Taming (page) : 100 coups de vraie
    /// mêlée avec une clé à molette. Choix : `docs/decisions.md`, lot du 30/11 (18).
    /// </summary>
    [AutoloadBossHead]
    public class TheDerellect : ModNPC
    {
        public const string TamingKey = "The Derellect";

        private ref float Attack => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float Stall => ref NPC.ai[2];
        private ref float Count => ref NPC.ai[3];

        private int dronesAtStart;
        private Vector2 beamStart;

        private Player Target => Main.player[NPC.target];

        public int Drones => Main.npc.Count(n => n.active && n.type == ModContent.NPCType<SignalDrone>() && n.ai[0] == NPC.whoAmI);

        public int Phase => Drones == 0 ? 3 : Drones * 2 <= dronesAtStart ? 2 : 1;

        private bool Enraged => CalamityWorld.revenge && NPC.life < NPC.lifeMax / 4;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            foreach (int buff in new[] { BuffID.ShadowFlame, BuffID.CursedInferno, BuffID.Confused, BuffID.Poisoned, BuffID.Daybreak, BuffID.OnFire,
                BuffID.Webbed, BuffID.Venom, ModContent.BuffType<TimeDistortion>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 170;
            NPC.height = 150;
            NPC.lifeMax = 42000;
            NPC.damage = 124;
            NPC.defense = 90;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(platinum: 14) / 5;
            NPC.npcSlots = 10f;
            if (!Main.dedServ)
                Music = MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(42000, 55000, 67000, 67000) * balance);
            NPC.damage = Dv.Dv(124, 136, 148, 160);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.TheDerellect.Bestiary"));

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(dronesAtStart);
            writer.WriteVector2(beamStart);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            dronesAtStart = reader.ReadInt32();
            beamStart = reader.ReadVector2();
        }

        private int SparkDamage => Dv.ProjDamage(80, 100, 120, 140);
        private int LaserDamage => Dv.ProjDamage(124, 136, 148, 148);
        private int BeamDamage => Dv.ProjDamage(240, 260, 280, 300);
        private float Speed => (CalamityWorld.revenge ? 1.15f : 1f) * (Enraged ? 1.6f : 1f) * (CalamityWorld.death ? 1.1f : 1f);

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            // {{dv|10|0|12}} : [choix] 10 drones, 12 en Revengeance (le « 0 » de l'Expert est une coquille)
            dronesAtStart = CalamityWorld.revenge ? 12 : 10;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < dronesAtStart; i++)
                NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y + 40, ModContent.NPCType<SignalDrone>(), NPC.whoAmI, NPC.whoAmI, i);
        }

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead)
            {
                NPC.velocity.Y += 0.4f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.6f, 0.3f, 0.3f);
            Timer++;

            // Suit le joueur en calant souvent (moteur abîmé)
            if (Stall > 0f)
            {
                Stall--;
                NPC.velocity *= 0.85f;
            }
            else
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(Target.Center) * 5f * Speed, 0.05f);
                if (Main.rand.NextBool(240))
                    Stall = 45f;
            }
            // Étincelles en crachotant
            if (Timer % 50 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Circular(6f, 6f) - Vector2.UnitY * 3f,
                    ModContent.ProjectileType<DerellectSpark>(), SparkDamage, 0f, Main.myPlayer, 0f);

            // Soin par les drones tant qu'il en reste ([choix] 0,05 % de sa vie par seconde et par drone)
            int drones = Drones;
            if (drones > 0 && NPC.life < NPC.lifeMax && Timer % 60 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int heal = NPC.lifeMax * drones / 2000;
                NPC.life = Math.Min(NPC.lifeMax, NPC.life + heal);
                NPC.HealEffect(heal);
            }

            // Expert : téléportation de temps en temps (jamais sur le joueur)
            if (Main.expertMode && Timer % 480 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                for (int i = 0; i < 25; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Electric, 0f, 0f, 0, default, 1.4f);
                NPC.Center = Target.Center + Main.rand.NextVector2CircularEdge(500f, 350f);
                NPC.netUpdate = true;
            }

            if (Phase == 3)
                PhaseThree();
            else
                DroneAttacks();
        }

        /// <summary>Attaques des drones (phases 1 et 2) : le boss choisit, les drones exécutent (SignalDrone.AI lit ai[0..3] du boss).</summary>
        private void DroneAttacks()
        {
            int length = Attack switch { 0 => 200, 1 => 150, 2 => 120 * (1 + (CalamityWorld.death ? 3 : CalamityWorld.revenge ? 2 : 1)), 3 => 160, _ => 220 };
            if (Attack == 0 && Timer == 150)
            {
                // Après la rangée reliée : ruée du boss
                NPC.velocity = NPC.DirectionTo(Target.Center) * 18f * Speed;
                SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
            }
            if (Timer < length / Speed)
                return;
            Timer = 0f;
            int options = CalamityWorld.revenge ? 5 : 4;
            float next;
            do
                next = Main.rand.Next(options);
            while (next == Attack);
            Attack = next;
            NPC.netUpdate = true;
        }

        /// <summary>Phase 3 : gerbes d'étincelles qui restent, Signal Beam immobile en avançant, vague de lasers qui descend.</summary>
        private void PhaseThree()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int cycle = (int)(Timer % (int)(600 / Speed));
            if (cycle == 30)
                for (int i = 0; i < 16; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 16f).ToRotationVector2() * 7f,
                        ModContent.ProjectileType<DerellectSpark>(), SparkDamage, 0f, Main.myPlayer, 1f);
            if (cycle == 200)
            {
                beamStart = NPC.Bottom;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), beamStart, Vector2.Zero, ModContent.ProjectileType<SignalBeam>(), BeamDamage, 0f, Main.myPlayer);
            }
            if (cycle > 200 && cycle < 320 && cycle % 20 == 0)
                foreach (int side in new[] { -1, 1 })
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, new Vector2(side * 10f, 0f), ModContent.ProjectileType<DerellectLaser>(), LaserDamage, 0f, Main.myPlayer);
            if (cycle == 380)
            {
                // Vague de lasers au-dessus du joueur avec des trous réguliers, qui descend
                int gap = Main.rand.Next(3, 9);
                for (int i = -8; i <= 8; i++)
                {
                    if (i == gap - 6 || i == gap - 5)
                        continue;
                    Vector2 at = Target.Center + new Vector2(i * 70f, -450f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), at, new Vector2(0f, 3.5f), ModContent.ProjectileType<DerellectLaser>(), LaserDamage, 0f, Main.myPlayer, 1f);
                }
            }
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                DerellectSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Electric, hit.HitDirection * 2f, -2f, 0, default, 1.2f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 shake = Stall > 0f ? Main.rand.NextVector2Circular(2f, 2f) : Vector2.Zero;
            spriteBatch.Draw(tex, NPC.Center - screenPos + shake, null, drawColor, NPC.rotation, tex.Size() / 2f, NPC.scale * 0.8f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Signal Drone. ai[0] = boss, ai[2] = rang. Suit l'attaque du boss : 0 rangées reliées autour du joueur, 1 un drone devant
    /// le joueur tire des lasers, les autres derrière, 2 salves depuis le bas de l'écran, 3 ligne qui tourne et fonce, 4
    /// (Revengeance) deux anneaux, lasers vers l'intérieur. Phase 2 : à 1 PV il devient invincible, fonce et explose.
    /// </summary>
    public class SignalDrone : ModNPC
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Derellect/SignalDrone";

        private bool kamikaze;

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 48;
            NPC.lifeMax = 1500;
            NPC.damage = 80;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = 0;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(1500, 2200, 2700, 3000);
            NPC.damage = Dv.Dv(80, 100, 120, 140);
        }

        public override bool CheckActive() => false;

        public override bool CheckDead()
        {
            // Phase 2 : à 0 PV, il devient invincible et fonce sur le joueur
            NPC boss = Main.npc[(int)NPC.ai[0]];
            if (boss.active && boss.ModNPC is TheDerellect d && d.Phase == 2 && !kamikaze)
            {
                kamikaze = true;
                NPC.life = 1;
                NPC.dontTakeDamage = true;
                NPC.netUpdate = true;
                return false;
            }
            return true;
        }

        public override void AI()
        {
            NPC boss = Main.npc[(int)NPC.ai[0]];
            if (!boss.active || boss.ModNPC is not TheDerellect)
            {
                NPC.active = false;
                return;
            }
            Player target = Main.player[boss.target];
            Lighting.AddLight(NPC.Center, 0.2f, 0.3f, 0.6f);
            if (kamikaze)
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(target.Center) * 16f, 0.08f);
                if (NPC.Hitbox.Intersects(target.Hitbox) || Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                    Explode();
                return;
            }
            int rank = (int)NPC.ai[2];
            float timer = boss.ai[1];
            float speedMult = Main.expertMode ? 1.25f : 1f;
            Vector2 spot = boss.Center + (MathHelper.TwoPi * rank / 10f + timer * 0.02f).ToRotationVector2() * 140f;
            switch ((int)boss.ai[0])
            {
                case 0:
                    // Rangées autour du joueur, le dernier droit sur lui ; impulsion entre voisins à mi-attaque
                    Vector2 line = (rank * 1.3f).ToRotationVector2();
                    spot = target.Center + line * (120f + 40f * (rank % 3)) * (rank % 2 == 0 ? 1 : -1);
                    if (timer == 90 && Main.netMode != NetmodeID.MultiplayerClient)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DronePulse>(),
                            Dv.ProjDamage(80, 100, 120, 140), 0f, Main.myPlayer, NPC.whoAmI, rank);
                    break;
                case 1:
                    bool leader = rank == 0;
                    Vector2 toPlayer = (target.Center - boss.Center).SafeNormalize(Vector2.UnitX);
                    spot = leader ? target.Center - toPlayer * 260f : target.Center - toPlayer * (360f + 30f * rank) + toPlayer.RotatedBy(MathHelper.PiOver2) * (rank - 5) * 20f;
                    if (leader && (timer == 60 || timer == 100) && Main.netMode != NetmodeID.MultiplayerClient)
                        Laser(boss, target, 9f);
                    break;
                case 2:
                    spot = new Vector2(target.Center.X + (rank - 5) * 60f, target.Center.Y + Main.screenHeight * 0.45f);
                    if (timer % 90 == 60 && Main.netMode != NetmodeID.MultiplayerClient)
                        Laser(boss, target, 8f);
                    break;
                case 3:
                    // Ligne qui tourne, puis fonce
                    Vector2 axis = (timer * 0.05f).ToRotationVector2();
                    spot = boss.Center + axis * (rank - 5) * 50f;
                    if (timer > 100)
                        spot += (target.Center - boss.Center) * Math.Min(1f, (timer - 100) / 40f);
                    break;
                case 4:
                    // Revengeance : deux anneaux autour du joueur, lasers vers l'intérieur
                    float radius = rank % 2 == 0 ? 260f : 400f;
                    spot = target.Center + (MathHelper.TwoPi * rank / 10f + timer * (rank % 2 == 0 ? 0.02f : -0.02f)).ToRotationVector2() * radius;
                    if (Main.rand.NextBool(150) && Main.netMode != NetmodeID.MultiplayerClient)
                        Laser(boss, target, 8f);
                    break;
            }
            NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * 0.08f * speedMult, 0.25f);
            NPC.rotation = NPC.velocity.X * 0.03f;
        }

        private void Laser(NPC boss, Player target, float speed)
        {
            bool fast = boss.ModNPC is TheDerellect d && d.Phase == 2;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(target.Center) * speed * (fast ? 1.25f : 1f),
                ModContent.ProjectileType<DerellectLaser>(), Dv.ProjDamage(124, 136, 148, 148), 0f, Main.myPlayer);
        }

        private void Explode()
        {
            SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            for (int i = 0; i < 30; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Torch, 0f, 0f, 0, default, 1.6f);
            NPC.dontTakeDamage = false;
            NPC.life = 0;
            NPC.active = false;
            NPC.netUpdate = true;
        }
    }

    public class DerellectSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedDerellect"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedDerellect");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>Invocation : le Mechanical Worm avec une Bloody Vein dans l'inventaire appelle The Derellect au lieu du Destroyer.</summary>
    public class DerellectSummon : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ItemID.MechanicalWorm;

        public override bool CanUseItem(Item item, Player player)
        {
            // « while having a Bloody Vein equipped » : le familier de Calamity, dans l'emplacement de familier (ou l'inventaire)
            int vein = ModContent.ItemType<CalamityMod.Items.Pets.BloodyVein>();
            if (!player.HasItem(vein) && !player.miscEquips.Any(i => i.type == vein))
                return true;
            if (player.whoAmI == Main.myPlayer && !NPC.AnyNPCs(ModContent.NPCType<TheDerellect>()) && player.itemAnimation == 0)
            {
                SoundEngine.PlaySound(SoundID.Roar, player.Center);
                int type = ModContent.NPCType<TheDerellect>();
                if (Main.netMode == NetmodeID.SinglePlayer)
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
                item.stack--;
                if (item.stack <= 0)
                    item.TurnToAir();
            }
            return false;
        }
    }

    /// <summary>
    /// Taming (page) : « Perform 100 true melee hits on the Derellect with a Wrench » : chaque coup de clé à molette (rouge,
    /// bleue, verte, jaune, multicolore) dont l'arc touche le boss compte une fois par coup.
    /// </summary>
    public class DerellectWrench : ModPlayer
    {
        private static readonly int[] Wrenches = { ItemID.Wrench, ItemID.BlueWrench, ItemID.GreenWrench, ItemID.YellowWrench, ItemID.MulticolorWrench };
        private bool counted;

        public override void PostItemCheck()
        {
            if (Player.itemAnimation <= 0)
            {
                counted = false;
                return;
            }
            if (counted || !Wrenches.Contains(Player.HeldItem.type))
                return;
            int boss = NPC.FindFirstNPC(ModContent.NPCType<TheDerellect>());
            if (boss < 0)
                return;
            Rectangle swing = new((int)Player.Center.X + (Player.direction > 0 ? 0 : -60), (int)Player.Center.Y - 40, 60, 80);
            if (!swing.Intersects(Main.npc[boss].Hitbox))
                return;
            counted = true;
            if (Main.netMode != NetmodeID.MultiplayerClient)
                TamingSystem.AddProgress(TheDerellect.TamingKey, 1f);
        }
    }

    /// <summary>Étincelle : ai[0] = 1 : elle reste au sol 10 s (20 s en Revengeance).</summary>
    public class DerellectSpark : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.timeLeft = 180;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (Projectile.ai[0] == 1f)
                Projectile.timeLeft = CalamityWorld.revenge ? 20 * 60 : 10 * 60;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.2f, 10f);
            Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Vector2.Zero, 0, default, 1.1f).noGravity = true;
            Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.1f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return Projectile.ai[0] != 1f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 120);
    }

    /// <summary>Laser de mort (rouge) ; ai[0] = 1 : vague qui descend.</summary>
    public class DerellectLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DeathLaser;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.8f, 0.1f, 0.1f);
        }
    }

    /// <summary>Signal Beam : rayon vertical immobile sous le boss, 2 s.</summary>
    public class SignalBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 900;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source) => Projectile.position = new Vector2(Projectile.Center.X - 20f, Projectile.Center.Y);

        public override void AI()
        {
            for (int i = 0; i < 6; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 0f, 0f, 0, new Color(150, 200, 255), 1.3f).noGravity = true;
            Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 1f);
        }
    }

    /// <summary>Impulsion entre deux drones voisins (attaque 0) : blesse le long de la liaison, 0,5 s.</summary>
    public class DronePulse : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
        }

        private NPC Neighbour(out NPC self)
        {
            self = Main.npc[(int)Projectile.ai[0]];
            int rank = (int)Projectile.ai[1];
            int boss = (int)self.ai[0];
            return Main.npc.FirstOrDefault(n => n.active && n.type == ModContent.NPCType<SignalDrone>() && (int)n.ai[0] == boss && (int)n.ai[2] == rank + 1);
        }

        public override void AI()
        {
            NPC other = Neighbour(out NPC self);
            if (other == null || !self.active)
                return;
            for (int i = 0; i < 4; i++)
                Dust.NewDustPerfect(Vector2.Lerp(self.Center, other.Center, Main.rand.NextFloat()), DustID.Electric, Vector2.Zero, 0, default, 0.9f).noGravity = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            NPC other = Neighbour(out NPC self);
            if (other == null || !self.active)
                return false;
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), self.Center, other.Center, 10f, ref point);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Electrified, 120);
    }
}
