using System;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Items.SummonItems;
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

// Goozma (04/12) : boss de la page, en trois versions (Pre-Hardmode, Godseeker Mode, Unfulfilled). Lot 1 : apparition,
// versions, vassaux et phase 1. Choix : docs/decisions.md, « Goozma ».

namespace CalamityFandom.Content.NPCs.Goozma
{
    /// <summary>
    /// Wiki : Goozma.txt — appelé en jetant 10 Overloaded Sludge sur King Slime pendant une Slime Rain lancée par un Tar
    /// Gar (sinon : version Unfulfilled, sans butin). Pre-Hardmode avant la Moon Lord, Godseeker Mode après. Phase 1 :
    /// invulnérable tant que vivent ses quatre vassaux, qui attaquent chacun leur tour dans un ordre au hasard ; lui reste
    /// au-dessus du joueur, lâche des mines de slime (explosion de 20 cases après 3 s) et crache des Goozma Blobs des deux
    /// côtés du joueur, plus vite à chaque vassal tué (1 tous les 5 ticks une fois les quatre morts).
    /// Taming [choix, à valider] : lui faire absorber 100 Gel jetées sur lui.
    /// </summary>
    [AutoloadBossHead]
    public class GoozmaBoss : ModNPC
    {
        public const string TamingKey = "Goozma";
        public const int TamingGel = 100;
        public const int FlagUnfulfilled = 1, FlagGodseeker = 2;

        /// <summary>ai[0] : emplacement du vassal qui attaque (-1 : aucun) ; ai[1] : temps du tour ; ai[3] : drapeaux de version.</summary>
        public int Attacker => (int)NPC.ai[0];
        private ref float TurnTimer => ref NPC.ai[1];
        public int Flags => (int)NPC.ai[3];
        public bool Unfulfilled => (Flags & FlagUnfulfilled) != 0;
        public bool Godseeker => (Flags & FlagGodseeker) != 0;

        private bool initialized;
        private int mineTimer, blobTimer, blobSide = 1, lastSlot = -1, age;
        // Phases 2 et 3 (GoozmaPhases.cs) : phase, attaque en cours (-1 : aucune), temps, étape du script de la phase 3
        private int phase = 1, attack = -1, lastAttack = -1, attackTimer, step, stepTimer;
        private Vector2 dashVelocity;
        public int Phase => phase;

        public static readonly int[] VassalTypes = new int[4];

        public static float DrawScale(int flags) => (flags & FlagGodseeker) != 0 ? 1.3f : 0.5f;

        /// <summary>Défense : 100 (page) ; [choix, à valider] 10 en Calamity++ pour la version Pre-Hardmode.</summary>
        public static int Defense(int flags) => (flags & FlagGodseeker) == 0 && !FandomMode.IsFull ? 10 : 100;

        /// <summary>Couleur des tirs : vert (Pre-Hardmode), arc-en-ciel (Godseeker), gris (Unfulfilled).</summary>
        public static Color Tint(int flags) => (flags & FlagUnfulfilled) != 0 ? new Color(160, 160, 170)
            : (flags & FlagGodseeker) != 0 ? Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.4f % 1f, 1f, 0.6f) : new Color(90, 255, 100);

        /// <summary>Dégâts des tirs de Goozma : {{dv|10|20}} Pre-Hardmode, {{dv|300|600}} Godseeker.</summary>
        public int ShotDamage => (int)((Godseeker ? Dv.ProjDamage(300, 600, 600, 600) : Dv.ProjDamage(10, 20, 20, 20)) * Bonus(Flags));

        /// <summary>
        /// « the stat buffs after defeating a boss make it significantly harder » : [choix] +10 % de vie et de dégâts par
        /// boss vaincu, pour la version Pre-Hardmode (Goozma, vassaux et invocations).
        /// </summary>
        public static float Bonus(int flags) => (flags & FlagGodseeker) != 0 ? 1f : 1f + 0.1f * DownedBosses();

        public static int DownedBosses() => new[]
        {
            NPC.downedSlimeKing, NPC.downedBoss1, NPC.downedBoss2, NPC.downedBoss3, NPC.downedQueenBee, NPC.downedDeerclops, Main.hardMode,
            NPC.downedQueenSlime, NPC.downedMechBoss1, NPC.downedMechBoss2, NPC.downedMechBoss3, NPC.downedPlantBoss, NPC.downedGolemBoss,
            NPC.downedFishron, NPC.downedEmpressOfLight, NPC.downedAncientCultist,
            DownedBossSystem.downedDesertScourge, DownedBossSystem.downedCrabulon, DownedBossSystem.downedHiveMind || DownedBossSystem.downedPerforator,
            DownedBossSystem.downedSlimeGod, DownedBossSystem.downedCryogen, DownedBossSystem.downedAquaticScourge, DownedBossSystem.downedBrimstoneElemental,
            DownedBossSystem.downedCalamitasClone, DownedBossSystem.downedLeviathan, DownedBossSystem.downedAstrumAureus, DownedBossSystem.downedPlaguebringer,
            DownedBossSystem.downedRavager, DownedBossSystem.downedAstrumDeus,
        }.Count(b => b);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.MPAllowedEnemies[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 80;
            NPC.height = 120;
            NPC.lifeMax = 4000;
            NPC.damage = 0;
            NPC.defense = 100;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.Item14;
            NPC.value = Item.buyPrice(gold: 35);
            NPC.npcSlots = 15f;
            NPC.ai[0] = -1f;
            Music = MusicID.Boss1;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.GoozmaBoss.Bestiary"));

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(lastSlot);
            writer.Write(blobSide);
            writer.Write((byte)phase);
            writer.Write((sbyte)attack);
            writer.Write(attackTimer);
            writer.Write((byte)step);
            writer.Write(stepTimer);
            writer.WriteVector2(dashVelocity);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            lastSlot = reader.ReadInt32();
            blobSide = reader.ReadInt32();
            phase = reader.ReadByte();
            attack = reader.ReadSByte();
            attackTimer = reader.ReadInt32();
            step = reader.ReadByte();
            stepTimer = reader.ReadInt32();
            dashVelocity = reader.ReadVector2();
        }

        /// <summary>Vie et taille selon la version (ai[3] n'est connu qu'après SetDefaults) ; même calcul partout.</summary>
        private void Init()
        {
            initialized = true;
            Vector2 c = NPC.Center;
            NPC.width = Godseeker ? 210 : 80;
            NPC.height = Godseeker ? 210 : 120;
            NPC.Center = c;
            NPC.lifeMax = (int)((Godseeker ? Dv.Dv(5000000, 7500000, 10000000, 10000000) : Dv.Dv(4000, 6000, 8000, 8000)) * Bonus(Flags));
            NPC.life = NPC.lifeMax;
            NPC.defense = NPC.defDefense = Defense(Flags);
            if (Godseeker)
                Music = MusicID.Boss3;
        }

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public static bool IsVassal(NPC n) => Array.IndexOf(VassalTypes, n.type) >= 0;

        /// <summary>Vassaux encore vivants liés à ce Goozma (bit = emplacement).</summary>
        public int AliveVassals(out int mask)
        {
            mask = 0;
            int count = 0;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.ModNPC is GoozmaVassal v && (int)n.ai[0] == NPC.whoAmI && n.life > 0)
                {
                    mask |= 1 << v.Slot;
                    count++;
                }
            return count;
        }

        /// <summary>Le vassal a fini son attaque : Goozma choisira le suivant.</summary>
        public void EndTurn()
        {
            NPC.ai[0] = -1f;
            TurnTimer = 0f;
            NPC.netUpdate = true;
        }

        public override void AI()
        {
            if (!initialized)
                Init();
            age++;
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead || NPC.Distance(Target.Center) > 8000f)
            {
                NPC.TargetClosest(false);
                if (!Target.active || Target.dead)
                {
                    NPC.velocity.Y -= 0.4f;
                    NPC.EncourageDespawn(60);
                    return;
                }
            }
            Player p = Target;
            if (Server && age == 2)
                SpawnVassals();
            int alive = AliveVassals(out int mask);
            NPC.dontTakeDamage = alive > 0 || age < 30;

            // « Triggers at 50% HP remaining » (une fois les vassaux morts) ; phase 3 à 25 %
            if (Server)
                CheckPhase(alive);
            if (phase >= 2)
            {
                NPC.dontTakeDamage = RingNeurons() > 0;
                if (Server && age % 10 == 0)
                    AbsorbGel();
                if (phase == 2)
                    PhaseTwo(p);
                else
                    PhaseThree(p);
                NPC.rotation = NPC.velocity.X * 0.02f;
                return;
            }

            Hover(p);

            if (!Server)
                return;

            // Taming : la Gel jetée sur lui est absorbée
            if (age % 10 == 0)
                AbsorbGel();

            // Tours des vassaux, dans un ordre au hasard
            if (Attacker < 0)
            {
                if (alive > 0 && ++TurnTimer >= 50)
                {
                    int slot;
                    do
                        slot = Main.rand.Next(4);
                    while ((mask & 1 << slot) == 0 || alive > 1 && slot == lastSlot);
                    NPC.ai[0] = slot;
                    lastSlot = slot;
                    TurnTimer = 0f;
                    NPC.netUpdate = true;
                }
            }
            else if (++TurnTimer > 1200 || (mask & 1 << Attacker) == 0)
                EndTurn();

            // Mines de slime vers le bas
            if (++mineTimer >= (alive > 0 ? 240 : 180))
            {
                mineTimer = 0;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, new Vector2(Main.rand.NextFloat(-3f, 3f), 7f),
                    ModContent.ProjectileType<GoozmaSlimeMine>(), ShotDamage, 0f, Main.myPlayer, Flags);
                SoundEngine.PlaySound(SoundID.Item155, NPC.Center);
            }

            // Goozma Blobs des deux côtés du joueur : « as if N slimes have already been killed » selon la difficulté
            int interval = 5;
            if (alive > 0)
            {
                int k = Math.Min(3, 4 - alive + Difficulty);
                interval = new[] { 50, 36, 24, 14 }[k];
            }
            if (++blobTimer >= interval)
            {
                blobTimer = 0;
                Vector2 target = p.Center + new Vector2(blobSide * Main.rand.NextFloat(180f, 380f), Main.rand.NextFloat(-200f, 60f));
                blobSide = -blobSide;
                const float T = 45f;
                Vector2 v = (target - NPC.Center) / T;
                v.Y -= 0.5f * GoozmaBlob.Gravity * T;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, ModContent.ProjectileType<GoozmaBlob>(), ShotDamage, 0f, Main.myPlayer, Flags);
                if (age % 3 == 0)
                    SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.5f }, NPC.Center);
            }
        }

        /// <summary>Au-dessus du joueur.</summary>
        private void Hover(Player p)
        {
            Vector2 want = p.Center + new Vector2(0f, Godseeker ? -420f : -300f);
            Vector2 to = want - NPC.Center;
            NPC.velocity = Vector2.Lerp(NPC.velocity, to.SafeNormalize(Vector2.Zero) * Math.Min(to.Length() / 12f, 16f), 0.08f);
            NPC.rotation = NPC.velocity.X * 0.02f;
        }

        private void CheckPhase(int alive)
        {
            if (phase == 1 && alive == 0 && NPC.life <= NPC.lifeMax / 2)
            {
                phase = 2;
                attack = -1;
                attackTimer = 0;
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                NPC.netUpdate = true;
            }
            else if (phase == 2 && NPC.life <= NPC.lifeMax / 4)
            {
                // « remains stationary and summons an evenly spaced out ring of Goozma Neurons attatched to itself »
                phase = 3;
                step = stepTimer = 0;
                attack = -1;
                for (int i = 0; i < 12; i++)
                    Neuron(MathHelper.TwoPi * i / 12f, true);
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                NPC.netUpdate = true;
            }
        }

        private void Neuron(float angle, bool ring)
        {
            Vector2 at = NPC.Center + angle.ToRotationVector2() * GoozmaNeuron.RingRadius(Godseeker);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, ModContent.NPCType<GoozmaNeuron>(), NPC.whoAmI + 1, NPC.whoAmI, ring ? 1f : 0f, angle);
        }

        /// <summary>Neurones de l'anneau encore vivants : Goozma reste invulnérable.</summary>
        public int RingNeurons()
        {
            int type = ModContent.NPCType<GoozmaNeuron>(), count = 0;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type && (int)n.ai[0] == NPC.whoAmI && n.ai[1] == 1f)
                    count++;
            return count;
        }

        private void Servant(int kind)
        {
            int type = ModContent.NPCType<ServantOfGoozma>();
            if (NPC.CountNPCS(type) >= 8)
                return;
            Vector2 at = NPC.Center + Main.rand.NextVector2Circular(60f, 60f);
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, type, NPC.whoAmI + 1, NPC.whoAmI, kind);
        }

        private void Laser(float angle) => Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
            ModContent.ProjectileType<GoozmaLaser>(), ShotDamage, 0f, Main.myPlayer, angle, Flags, NPC.whoAmI + 1);

        private void Mine(Vector2 at, Vector2 velocity) => Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity,
            ModContent.ProjectileType<GoozmaSlimeMine>(), ShotDamage, 0f, Main.myPlayer, Flags, 1f);

        private void EndAttack()
        {
            lastAttack = attack;
            attack = -1;
            attackTimer = 0;
            NPC.netUpdate = true;
        }

        /// <summary>
        /// Phase 2 : lasers signalés dans des directions au hasard, 5 Homing Blobs à la suite, Servants of Goozma, ruées qui
        /// sèment des mines et finissent en éclats chromatiques (comme Cryogen). Une attaque au hasard à la fois.
        /// </summary>
        private void PhaseTwo(Player p)
        {
            const int Lasers = 0, Homing = 1, Servants = 2, Dash = 3;
            if (attack < 0)
            {
                Hover(p);
                if (Server && ++attackTimer >= 40)
                {
                    do
                        attack = Main.rand.Next(4);
                    while (attack == lastAttack);
                    attackTimer = 0;
                    NPC.netUpdate = true;
                }
                return;
            }
            attackTimer++;
            switch (attack)
            {
                case Lasers:
                    Hover(p);
                    if (Server && attackTimer % 15 == 1 && attackTimer < 90)
                        Laser(Main.rand.NextFloat(MathHelper.TwoPi));
                    if (attackTimer >= 90 + GoozmaLaser.Warn + GoozmaLaser.Fire)
                        EndAttack();
                    break;
                case Homing:
                    Hover(p);
                    if (Server && attackTimer % 12 == 1 && attackTimer <= 49)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 8f,
                            ModContent.ProjectileType<GoozmaHomingBlob>(), ShotDamage, 0f, Main.myPlayer, Flags);
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                    }
                    if (attackTimer >= 120)
                        EndAttack();
                    break;
                case Servants:
                    Hover(p);
                    if (Server && attackTimer == 20)
                        for (int i = 0; i < 3; i++)
                            Servant(ServantOfGoozma.Plain);
                    if (attackTimer >= 80)
                        EndAttack();
                    break;
                case Dash:
                {
                    int t = attackTimer % 75;
                    if (attackTimer >= 150)
                    {
                        EndAttack();
                        break;
                    }
                    if (t < 30)
                    {
                        // Il ralentit et tremble avant de foncer
                        NPC.velocity *= 0.85f;
                        NPC.position += Main.rand.NextVector2Circular(2f, 2f);
                        if (Server && t == 29)
                        {
                            dashVelocity = NPC.SafeDirectionTo(p.Center) * (Godseeker ? 30f : 22f);
                            NPC.netUpdate = true;
                            SoundEngine.PlaySound(SoundID.ForceRoar, NPC.Center);
                        }
                        break;
                    }
                    NPC.velocity = dashVelocity;
                    if (Server && t % 6 == 0)
                        Mine(NPC.Center, Vector2.Zero);
                    if (Server && t == 74)
                    {
                        for (int i = 0; i < 12; i++)
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 12f).ToRotationVector2() * 8f,
                                ModContent.ProjectileType<ChromaticShard>(), ShotDamage, 0f, Main.myPlayer, Flags);
                        SoundEngine.PlaySound(SoundID.Item27, NPC.Center);
                    }
                    break;
                }
            }
        }

        /// <summary>
        /// Phase 3 (immobile) : anneau de 12 Neurons à détruire, puis en boucle : salves de blobs en éventail avec des Servants
        /// qui éclatent en Entropic Shards et des lasers ; rayon de la mort (Servants à éclats chromatiques et mines) ; lasers
        /// plus rapides ; rayon de la mort avec des Neurons.
        /// </summary>
        private void PhaseThree(Player p)
        {
            NPC.velocity *= 0.9f;
            if (NPC.Distance(p.Center) > 2400f)
                NPC.velocity = NPC.SafeDirectionTo(p.Center) * 12f;
            if (!Server || RingNeurons() > 0)
                return;
            int[] durations = { 600, GoozmaDeathray.Duration, 420, GoozmaDeathray.Duration };
            stepTimer++;
            switch (step % 4)
            {
                case 0:
                    if (stepTimer % 40 == 0)
                    {
                        float aim = (p.Center - NPC.Center).ToRotation();
                        for (int i = -3; i <= 3; i++)
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (aim + i * 0.12f).ToRotationVector2() * 11f,
                                ModContent.ProjectileType<GoozmaBlob>(), ShotDamage, 0f, Main.myPlayer, Flags, 1f);
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                    }
                    if (stepTimer % 120 == 60)
                        for (int i = 0; i < 2; i++)
                            Servant(ServantOfGoozma.Entropic);
                    if (stepTimer % 60 == 30)
                        Laser(Main.rand.NextFloat(MathHelper.TwoPi));
                    break;
                case 1:
                case 3:
                    if (stepTimer == 1)
                    {
                        float dir = Main.rand.NextBool() ? 1f : -1f;
                        // « It can start moving in the opposite direction halfway through » : une fois sur deux
                        if (Main.rand.NextBool())
                            dir *= 2f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<GoozmaDeathray>(),
                            ShotDamage, 0f, Main.myPlayer, NPC.whoAmI, (p.Center - NPC.Center).ToRotation(), dir);
                    }
                    if (step % 4 == 1)
                    {
                        if (stepTimer % 90 == 45)
                            Servant(ServantOfGoozma.Chromatic);
                        if (stepTimer % 45 == 0)
                            Mine(p.Center + new Vector2(Main.rand.NextFloat(-500f, 500f), Main.rand.NextFloat(-300f, 100f)), Vector2.Zero);
                    }
                    else if (stepTimer % 100 == 50 && NPC.CountNPCS(ModContent.NPCType<GoozmaNeuron>()) < 6)
                        Neuron(Main.rand.NextFloat(MathHelper.TwoPi), false);
                    break;
                case 2:
                    if (stepTimer % 20 == 0)
                        Laser(Main.rand.NextFloat(MathHelper.TwoPi));
                    break;
            }
            if (stepTimer >= durations[step % 4])
            {
                step++;
                stepTimer = 0;
                NPC.netUpdate = true;
            }
        }

        /// <summary>Expert : comme si un vassal était déjà mort ; Revengeance : deux ; Death : trois.</summary>
        public static int Difficulty => CalamityMod.World.CalamityWorld.death ? 3 : CalamityMod.World.CalamityWorld.revenge ? 2 : Main.expertMode ? 1 : 0;

        private void SpawnVassals()
        {
            for (int slot = 0; slot < 4; slot++)
            {
                Vector2 at = NPC.Center + new Vector2(slot % 2 == 0 ? -1f : 1f, slot < 2 ? 0.5f : -0.5f) * 120f;
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, VassalTypes[slot], NPC.whoAmI + 1, NPC.whoAmI);
            }
        }

        private void AbsorbGel()
        {
            Rectangle box = NPC.Hitbox;
            box.Inflate(40, 40);
            int eaten = 0;
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item it = Main.item[i];
                if (!it.active || it.type != ItemID.Gel || !it.Hitbox.Intersects(box))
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
        }

        // « If either conditions for spawning are unfulfilled ... will drop no loot upon their defeat »
        public override bool PreKill() => !Unfulfilled;

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                GoozmaSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            string path = Unfulfilled ? Texture + "_Unfulfilled" : Godseeker ? Texture + "_Godseeker" : Texture;
            Texture2D tex = ModContent.Request<Texture2D>(path).Value;
            Color color = NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.5f));
            if (NPC.dontTakeDamage && age > 30)
                color *= 0.85f;
            float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) * 4f;
            spriteBatch.Draw(tex, NPC.Center - screenPos + new Vector2(0f, bob), null, color, NPC.rotation, tex.Size() / 2f, DrawScale(Flags), SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Vassal de Goozma : attend près de lui puis attaque quand c'est son tour (ai[0] : Goozma, ai[1] : temps, ai[2] :
    /// sous-état, ai[3] : 1 pendant son tour). Vie et défense de la page ; [choix] dégâts de la page en Godseeker Mode et
    /// au dixième en Pre-Hardmode (la page ne donne qu'une valeur).
    /// </summary>
    public abstract class GoozmaVassal : ModNPC
    {
        public abstract int Slot { get; }
        /// <summary>Dégâts de contact Godseeker en mode normal (page) ; 0 : aucun.</summary>
        protected abstract int Contact { get; }

        protected ref float Timer => ref NPC.ai[1];
        protected ref float Sub => ref NPC.ai[2];
        protected bool Attacking => NPC.ai[3] == 1f;

        protected int Flags;
        protected bool Godseeker => (Flags & GoozmaBoss.FlagGodseeker) != 0;
        protected bool Unfulfilled => (Flags & GoozmaBoss.FlagUnfulfilled) != 0;
        protected float Scale => Godseeker ? 1.6f : 0.45f;
        private bool initialized;

        protected static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        protected static bool Expert => Main.expertMode;
        protected static bool Revenge => CalamityMod.World.CalamityWorld.revenge;
        protected static bool Death => CalamityMod.World.CalamityWorld.death;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            int[] immune = { BuffID.OnFire, BuffID.OnFire3, BuffID.Ichor, BuffID.CursedInferno, BuffID.Poisoned, BuffID.Confused,
                ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.PearlAura>(), ModContent.BuffType<Buffs.Flahmes>() };
            foreach (int b in immune)
                NPCID.Sets.SpecificDebuffImmunity[Type][b] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers hide = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, hide);
        }

        public override void SetDefaults()
        {
            NPC.width = 64;
            NPC.height = 42;
            NPC.lifeMax = 4000;
            NPC.damage = 0;
            NPC.defense = 100;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Item.buyPrice(gold: 5);
            NPC.npcSlots = 2f;
        }

        protected NPC Goozma
        {
            get
            {
                NPC g = Main.npc[Math.Clamp((int)NPC.ai[0], 0, Main.maxNPCs - 1)];
                return g.active && g.ModNPC is GoozmaBoss ? g : null;
            }
        }

        /// <summary>Dégâts d'un tir : valeur de la page en Godseeker Mode, au dixième en Pre-Hardmode.</summary>
        protected int Shot(int godseekerNormal)
        {
            int n = Godseeker ? godseekerNormal : Math.Max(1, godseekerNormal / 10);
            return (int)(Dv.ProjDamage(n, n * 2, n * 2, n * 2) * GoozmaBoss.Bonus(Flags));
        }

        private void Init(GoozmaBoss g)
        {
            initialized = true;
            Flags = g.Flags;
            Vector2 c = NPC.Center;
            NPC.width = (int)(140 * Scale);
            NPC.height = (int)(92 * Scale);
            NPC.Center = c;
            NPC.lifeMax = (int)((Godseeker ? Dv.Dv(5000000, 7500000, 10000000, 10000000) : Dv.Dv(4000, 6000, 8000, 8000)) * GoozmaBoss.Bonus(Flags));
            NPC.life = NPC.lifeMax;
            NPC.defense = NPC.defDefense = GoozmaBoss.Defense(Flags);
            // DR 50 % (page) ; [choix, à valider] 10 % en Calamity++ pour la version Pre-Hardmode
            NPC.Calamity().DR = !Godseeker && !FandomMode.IsFull ? 0.1f : 0.5f;
            int contact = Godseeker ? Contact : Contact / 10;
            NPC.damage = NPC.defDamage = (int)(Dv.Dv(contact, contact * 2, contact * 2, contact * 2) * GoozmaBoss.Bonus(Flags));
        }

        public override void AI()
        {
            NPC g = Goozma;
            if (g == null)
            {
                if (Server)
                {
                    NPC.active = false;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                }
                return;
            }
            var boss = (GoozmaBoss)g.ModNPC;
            if (!initialized)
                Init(boss);
            NPC.target = g.target;
            Player p = Main.player[NPC.target];
            bool turn = boss.Attacker == Slot;
            if (turn && !Attacking)
            {
                NPC.ai[3] = 1f;
                Timer = 0f;
                Sub = 0f;
                StartTurn(p);
            }
            else if (!turn && Attacking)
            {
                NPC.ai[3] = 0f;
                StopTurn();
            }
            if (Attacking)
            {
                Timer++;
                Attack(boss, p);
                if (Server && Timer % 20 == 0)
                    NPC.netUpdate = true;
            }
            else
                Idle(g);
            NPC.spriteDirection = p.Center.X > NPC.Center.X ? 1 : -1;
        }

        protected virtual void StartTurn(Player p) { }

        protected virtual void StopTurn()
        {
            NPC.noTileCollide = true;
            NPC.noGravity = true;
        }

        protected abstract void Attack(GoozmaBoss boss, Player p);

        protected void Finish(GoozmaBoss boss)
        {
            NPC.ai[3] = 0f;
            StopTurn();
            if (Server)
                boss.EndTurn();
        }

        /// <summary>En attendant son tour : autour de Goozma.</summary>
        protected void Idle(NPC g)
        {
            float dist = Godseeker ? 380f : 150f;
            Vector2 offset = new Vector2(Slot % 2 == 0 ? -1.2f : 1.2f, Slot < 2 ? 0.4f : -0.6f) * dist;
            MoveTo(g.Center + offset, 14f, 10f);
        }

        protected void MoveTo(Vector2 want, float max, float smooth)
        {
            Vector2 to = want - NPC.Center;
            NPC.velocity = Vector2.Lerp(NPC.velocity, to.SafeNormalize(Vector2.Zero) * Math.Min(to.Length() / smooth, max), 0.15f);
        }

        public override bool PreKill() => !Unfulfilled;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Unfulfilled ? Texture + "_Unfulfilled" : Texture).Value;
            float scale = Scale * (Unfulfilled ? 1.25f : 1f);
            SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.35f)), NPC.rotation, tex.Size() / 2f, scale, fx, 0f);
            return false;
        }
    }

    /// <summary>Ebonmuck Vassal (Corruption) : se tient loin à l'horizontale et tire des boulettes rapides, renvoyables d'un coup d'arme.</summary>
    [AutoloadBossHead]
    public class EbonmuckVassal : GoozmaVassal
    {
        public override int Slot => 0;
        protected override int Contact => 50;

        protected override void StartTurn(Player p) => Sub = NPC.Center.X < p.Center.X ? -1f : 1f;

        protected override void Attack(GoozmaBoss boss, Player p)
        {
            // Distance : réduite en Expert et en Revengeance, très augmentée en Death (page)
            float dist = Death ? 900f : Revenge ? 450f : Expert ? 520f : 600f;
            MoveTo(p.Center + new Vector2(Sub * dist, -60f), 22f, 8f);
            int rate = Expert ? 20 : 24;
            if (Server && Timer > 30 && Timer % rate == 0)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 12f,
                    ModContent.ProjectileType<EbonmuckSludge>(), Shot(100), 0f, Main.myPlayer, NPC.whoAmI);
                SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
            }
            if (Timer >= 330)
                Finish(boss);
        }
    }

    /// <summary>Divingoop Vassal (Hallow) : tourne autour du joueur en semant des boules de lumière reliées par des éclairs.</summary>
    [AutoloadBossHead]
    public class DivingoopVassal : GoozmaVassal
    {
        public override int Slot => 3;
        protected override int Contact => 0;
        private int life;
        private Vector2 lastBall;

        public override void AI()
        {
            base.AI();
            // Death : « instantly explodes into lightning and dies »
            if (Death && Server && ++life == 40 && NPC.active)
            {
                for (int i = 0; i < 16; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 16f).ToRotationVector2() * 14f,
                        ModContent.ProjectileType<DivingoopBolt>(), Shot(110), 0f, Main.myPlayer);
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                NPC.life = 0;
                NPC.HitEffect();
                NPC.checkDead();
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
            }
        }

        protected override void StartTurn(Player p)
        {
            Sub = (NPC.Center - p.Center).ToRotation();
            lastBall = Vector2.Zero;
        }

        protected override void Attack(GoozmaBoss boss, Player p)
        {
            float speed = Revenge ? 0.05f : Expert ? 0.04f : 0.03f;
            Sub += speed;
            float radius = Godseeker ? 520f : 380f;
            Vector2 want = p.Center + Sub.ToRotationVector2() * radius;
            NPC.velocity = (want - NPC.Center) * 0.25f;
            if (NPC.velocity.Length() > 30f)
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * 30f;
            if (Server && Timer % 20 == 0)
            {
                bool linked = lastBall != Vector2.Zero;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DivingoopLightBall>(),
                    Shot(110), 0f, Main.myPlayer, lastBall.X, lastBall.Y, linked ? 1f : 0f);
                lastBall = NPC.Center;
                SoundEngine.PlaySound(SoundID.Item60 with { Volume = 0.6f }, NPC.Center);
            }
            if (Timer >= 420)
                Finish(boss);
        }
    }

    /// <summary>
    /// Crimglop Vassal (Crimson) : saute au-dessus du joueur et retombe en l'enfermant, puis trois coups au sol qui font
    /// tomber des Crimulan Blight Slimes signalées. Death : se téléporte au sol au lieu de tomber.
    /// </summary>
    [AutoloadBossHead]
    public class CrimglopVassal : GoozmaVassal
    {
        public override int Slot => 2;
        protected override int Contact => 200;
        private const int Rise = 0, Fall = 1, Pounds = 2;
        private int pounds, wait;
        private bool airborne;

        protected override void StartTurn(Player p)
        {
            Sub = Rise;
            pounds = 0;
            wait = 0;
            airborne = false;
        }

        protected override void Attack(GoozmaBoss boss, Player p)
        {
            switch ((int)Sub)
            {
                case Rise:
                    MoveTo(p.Center + new Vector2(0f, -500f), 26f, 6f);
                    if (Timer >= 45)
                    {
                        if (Death)
                        {
                            // Directement au sol sous le joueur
                            NPC.Bottom = Ground(p);
                            NPC.velocity = Vector2.Zero;
                            Land(p, false);
                            Sub = Pounds;
                        }
                        else
                            Sub = Fall;
                        NPC.noTileCollide = false;
                        NPC.noGravity = true;
                    }
                    break;
                case Fall:
                    NPC.velocity = new Vector2(0f, Revenge ? 17f : Expert ? 15.5f : 14f);
                    // « trapping the player inside it » : chaque client tient son joueur dedans
                    Player me = Main.LocalPlayer;
                    if (Main.netMode != NetmodeID.Server && !me.dead && me.Hitbox.Intersects(NPC.Hitbox))
                    {
                        me.Center = NPC.Center;
                        me.velocity = NPC.velocity;
                    }
                    if (NPC.collideY && Timer > 50 || Timer > 45 + 200)
                    {
                        Land(p, false);
                        Sub = Pounds;
                        NPC.noGravity = false;
                    }
                    break;
                case Pounds:
                    NPC.noGravity = false;
                    NPC.velocity.X *= 0.9f;
                    bool onGround = NPC.collideY || NPC.velocity.Y == 0f;
                    if (airborne && onGround && NPC.velocity.Y >= 0f)
                    {
                        airborne = false;
                        Land(p, true);
                    }
                    if (!airborne && onGround && ++wait >= 25)
                    {
                        wait = 0;
                        if (pounds >= 3)
                        {
                            Finish(boss);
                            return;
                        }
                        NPC.velocity.Y = -9f;
                        NPC.velocity.X = Math.Sign(p.Center.X - NPC.Center.X) * 3f;
                        airborne = true;
                    }
                    if (Timer > 900)
                        Finish(boss);
                    break;
            }
        }

        private static Vector2 Ground(Player p)
        {
            Point t = p.Bottom.ToTileCoordinates();
            for (int y = t.Y; y < t.Y + 60 && y < Main.maxTilesY - 1; y++)
                if (WorldGen.SolidTile(t.X, y))
                    return new Vector2(p.Center.X, y * 16f);
            return p.Bottom;
        }

        /// <summary>Atterrissage ; un coup au sol (pound) fait tomber 3 Crimulan Blight Slimes signalées.</summary>
        private void Land(Player p, bool pound)
        {
            SoundEngine.PlaySound(SoundID.Item62, NPC.Center);
            if (!pound)
                return;
            pounds++;
            if (!Server)
                return;
            int slime = ModContent.NPCType<CalamityMod.NPCs.SlimeGod.CrimsonSlimeSpawn>();
            if (NPC.CountNPCS(slime) >= 12)
                return;
            for (int i = 0; i < 3; i++)
            {
                Vector2 at = new(p.Center.X + Main.rand.NextFloat(-420f, 420f), p.Center.Y - 640f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<CrimulanTelegraph>(), 0, 0f, Main.myPlayer);
            }
        }
    }

    /// <summary>
    /// Asgeliath Vassal (Astral) : flotte sur place en crachant étoiles et météores au hasard ; après 5 s, sous 75 % de
    /// vie, un trou noir qui suit le joueur 5 s (Death : un second vers l'arrière).
    /// </summary>
    [AutoloadBossHead]
    public class AsgeliathVassal : GoozmaVassal
    {
        public override int Slot => 1;
        protected override int Contact => 60;
        private Vector2 spot;

        protected override void StartTurn(Player p)
        {
            float side = NPC.Center.X < p.Center.X ? -1f : 1f;
            spot = p.Center + new Vector2(side * 320f, -260f);
        }

        protected override void Attack(GoozmaBoss boss, Player p)
        {
            if (Timer < 40)
                MoveTo(spot, 20f, 6f);
            else
                NPC.velocity *= 0.9f;
            if (Timer < 300)
            {
                // Expert : une étoile de plus par salve ; Revengeance : trois de plus
                int stars = 3 + (Revenge ? 3 : Expert ? 1 : 0);
                if (Server && Timer > 30 && Timer % 18 == 0)
                {
                    for (int i = 0; i < stars; i++)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Unit() * Main.rand.NextFloat(6f, 9f),
                            ModContent.ProjectileType<AsgeliathStar>(), Shot(20), 0f, Main.myPlayer);
                    SoundEngine.PlaySound(SoundID.Item9, NPC.Center);
                }
                if (Server && Timer > 30 && Timer % 50 == 0)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Unit() * 5f,
                        ModContent.ProjectileType<AsgeliathMeteor>(), Shot(20), 0f, Main.myPlayer);
                    SoundEngine.PlaySound(SoundID.Item28, NPC.Center);
                }
                return;
            }
            if (Timer == 300 && NPC.life < NPC.lifeMax * 0.75f)
            {
                if (Server)
                {
                    Vector2 dir = NPC.SafeDirectionTo(p.Center);
                    int type = ModContent.ProjectileType<AsgeliathBlackHole>();
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, dir * 5f, type, Shot(350), 0f, Main.myPlayer, Godseeker ? 1f : 0f);
                    if (Death)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, -dir * 5f, type, Shot(350), 0f, Main.myPlayer, Godseeker ? 1f : 0f);
                }
                SoundEngine.PlaySound(SoundID.Item15, NPC.Center);
            }
            if (Timer >= 340)
                Finish(boss);
        }
    }

    /// <summary>Projectile de Goozma dessiné comme une boule (cercle de Calamity teinté).</summary>
    public abstract class GoozmaOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/ExtraTextures/BasicCircle";

        protected void DrawOrb(Color color, float diameter, float alpha = 1f)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 at = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(tex, at, null, color * alpha, 0f, tex.Size() / 2f, diameter / tex.Width, SpriteEffects.None);
            Main.EntitySpriteDraw(tex, at, null, Color.White * 0.6f * alpha, 0f, tex.Size() / 2f, diameter * 0.45f / tex.Width, SpriteEffects.None);
        }
    }

    /// <summary>
    /// Mine de slime : descend, s'arrête, explose au bout de 3 s sur 20 cases (cercle d'avertissement). ai[1] = 1 : Goozma
    /// Mine des phases 2 et 3 ([choix] 6 cases, 1,5 s).
    /// </summary>
    public class GoozmaSlimeMine : GoozmaOrb
    {
        public const int Fuse = 180, SmallFuse = 90;
        private bool Small => Projectile.ai[1] == 1f;
        private float Radius => (Small ? 6 : 20) * 16f;
        private int FuseTicks => Small ? SmallFuse : Fuse;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Fuse;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f && Small)
                Projectile.timeLeft = SmallFuse;
            Projectile.velocity *= 0.95f;
            if (Projectile.timeLeft == 1)
            {
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                if (!Main.dedServ)
                    for (int i = 0; i < 60; i++)
                        Dust.NewDustPerfect(Projectile.Center, DustID.TintableDust, Main.rand.NextVector2Circular(16f, 16f), 100, GoozmaBoss.Tint((int)Projectile.ai[0]), 2f).noGravity = true;
            }
        }

        // Inoffensive jusqu'à l'explosion, qui touche tout le cercle
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.timeLeft > 3)
                return false;
            Vector2 closest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
            return Vector2.Distance(closest, Projectile.Center) < Radius;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color tint = GoozmaBoss.Tint((int)Projectile.ai[0]);
            float t = 1f - Projectile.timeLeft / (float)FuseTicks;
            Texture2D ring = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleOpenCircle").Value;
            Main.EntitySpriteDraw(ring, Projectile.Center - Main.screenPosition, null, tint * (0.25f + 0.35f * t), 0f, ring.Size() / 2f,
                Radius * 2f / ring.Width, SpriteEffects.None);
            float pulse = 1f + 0.15f * (float)Math.Sin(Projectile.timeLeft * (0.2f + t * 0.6f));
            DrawOrb(tint, (Small ? 18f : 26f) * pulse);
            return false;
        }
    }

    /// <summary>Goozma Blob : boulette lancée en cloche d'un côté ou de l'autre du joueur.</summary>
    public class GoozmaBlob : GoozmaOrb
    {
        public const float Gravity = 0.18f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
        }

        public override void AI()
        {
            if (Projectile.ai[1] == 0f)
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + Gravity, 14f);
            Projectile.alpha = Projectile.timeLeft < 20 ? (int)((20 - Projectile.timeLeft) * 12.75f) : 0;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawOrb(GoozmaBoss.Tint((int)Projectile.ai[0]), 20f, Projectile.Opacity);
            return false;
        }
    }

    /// <summary>Boulette de l'Ebonmuck Vassal : un coup d'arme (ou un projectile du joueur) la renvoie vers le vassal.</summary>
    public class EbonmuckSludge : GoozmaOrb
    {
        private bool Deflected => Projectile.friendly;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.penetrate = 1;
        }

        public override void AI()
        {
            if (Deflected)
            {
                // Vers l'Ebonmuck Vassal qui l'a tirée
                NPC shooter = Main.npc[Math.Clamp((int)Projectile.ai[0], 0, Main.maxNPCs - 1)];
                if (shooter.active && shooter.ModNPC is EbonmuckVassal)
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(shooter.Center) * 16f, 0.1f);
                return;
            }
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead && p.Distance(Projectile.Center) < 260f && Swinging(p))
                {
                    Deflect(p.whoAmI);
                    return;
                }
            foreach (Projectile other in Main.ActiveProjectiles)
                if (other.friendly && !other.hostile && other.damage > 0 && other.whoAmI != Projectile.whoAmI && other.Hitbox.Intersects(Projectile.Hitbox))
                {
                    Deflect(other.owner);
                    return;
                }
        }

        /// <summary>Coup d'arme de mêlée en cours qui couvre la boulette (zone devant le joueur).</summary>
        private bool Swinging(Player p)
        {
            Item item = p.HeldItem;
            if (p.itemAnimation <= 0 || item.damage <= 0 || item.noMelee)
                return false;
            int reach = (int)(Math.Max(item.width, item.height) * p.GetAdjustedItemScale(item)) + 16;
            Rectangle swing = new((int)(p.direction > 0 ? p.Center.X : p.Center.X - reach), (int)(p.Center.Y - reach), reach, reach * 2);
            return swing.Intersects(Projectile.Hitbox);
        }

        private void Deflect(int player)
        {
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.damage *= 4;
            Projectile.owner = Main.netMode == NetmodeID.SinglePlayer ? player : Projectile.owner;
            Projectile.velocity = -Projectile.velocity * 1.3f;
            Projectile.timeLeft = 180;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item150, Projectile.Center);
        }

        public override bool? CanHitNPC(NPC target) => Deflected && target.ModNPC is EbonmuckVassal ? null : false;

        public override bool PreDraw(ref Color lightColor)
        {
            DrawOrb(Deflected ? new Color(255, 230, 120) : new Color(140, 70, 200), 22f);
            return false;
        }
    }

    /// <summary>Boule de lumière du Divingoop Vassal : inoffensive, mais l'éclair qui la relie à la précédente (ai[0], ai[1]) blesse.</summary>
    public class DivingoopLightBall : GoozmaOrb
    {
        private Vector2 Previous => new(Projectile.ai[0], Projectile.ai[1]);
        private bool Linked => Projectile.ai[2] == 1f && Projectile.timeLeft > 20 && Projectile.localAI[0] > 15f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI() => Projectile.localAI[0]++;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Linked)
                return false;
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Previous, 10f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawOrb(new Color(255, 240, 170), 22f, Projectile.timeLeft < 20 ? Projectile.timeLeft / 20f : 1f);
            if (Projectile.ai[2] == 1f && Projectile.timeLeft > 20)
                DrawLightning(Projectile.Center, Previous, Projectile.identity * 31 + (int)(Main.GameUpdateCount / 4),
                    Projectile.localAI[0] > 15f ? new Color(255, 250, 200) : new Color(255, 250, 200) * 0.3f);
            return false;
        }

        /// <summary>Éclair en zigzag entre deux points (segments de pixels).</summary>
        public static void DrawLightning(Vector2 from, Vector2 to, int seed, Color color)
        {
            var rand = new Terraria.Utilities.UnifiedRandom(seed);
            int parts = Math.Max(2, (int)(Vector2.Distance(from, to) / 24f));
            Vector2 normal = (to - from).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            Vector2 last = from;
            Texture2D px = TextureAssets.MagicPixel.Value;
            for (int i = 1; i <= parts; i++)
            {
                Vector2 next = Vector2.Lerp(from, to, i / (float)parts) + (i < parts ? normal * rand.NextFloat(-10f, 10f) : Vector2.Zero);
                Vector2 d = next - last;
                Main.EntitySpriteDraw(px, last - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, d.ToRotation(), new Vector2(0f, 0.5f), new Vector2(d.Length(), 3f), SpriteEffects.None);
                last = next;
            }
        }
    }

    /// <summary>Éclair du Divingoop Vassal qui explose (Death).</summary>
    public class DivingoopBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 90;
            Projectile.extraUpdates = 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DivingoopLightBall.DrawLightning(Projectile.Center - Projectile.velocity * 4f, Projectile.Center, Projectile.identity + (int)Main.GameUpdateCount, new Color(255, 250, 200));
            return false;
        }
    }

    /// <summary>Ligne rouge d'avertissement : une Crimulan Blight Slime tombe au bout d'une seconde.</summary>
    public class CrimulanTelegraph : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 4;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int n = NPC.NewNPC(Projectile.GetSource_FromAI(), (int)Projectile.Center.X, (int)Projectile.Center.Y, ModContent.NPCType<CalamityMod.NPCs.SlimeGod.CrimsonSlimeSpawn>());
            if (n < Main.maxNPCs)
            {
                Main.npc[n].velocity.Y = 8f;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: n);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            float a = 0.3f + 0.5f * (1f - Projectile.timeLeft / 60f);
            Main.EntitySpriteDraw(px, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 40, 60) * a,
                MathHelper.PiOver2, new Vector2(0f, 0.5f), new Vector2(760f, 4f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Étoile de l'Asgeliath Vassal.</summary>
    public class AsgeliathStar : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FallingStar;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
        }

        public override void AI() => Projectile.rotation += 0.2f;

        public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 255, 160);
    }

    /// <summary>Météore de l'Asgeliath Vassal.</summary>
    public class AsgeliathMeteor : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Meteor1;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.rotation += 0.05f;
            if (!Main.dedServ && Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1.4f).noGravity = true;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Trou noir de l'Asgeliath Vassal : suit mollement le joueur pendant 5 s puis s'en va.</summary>
    public class AsgeliathBlackHole : GoozmaOrb
    {
        private const int Homing = 300;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 70;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Homing + 120;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f && Projectile.ai[0] == 1f)
                Projectile.Resize(150, 150);
            if (Projectile.localAI[0] < Homing)
            {
                Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 6f, 0.03f);
            }
            if (Projectile.timeLeft < 60)
                Projectile.alpha = (int)((60 - Projectile.timeLeft) * 4.25f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float d = Projectile.width * 1.2f;
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Vector2 at = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(tex, at, null, new Color(150, 80, 255) * 0.6f * Projectile.Opacity, 0f, tex.Size() / 2f, d * 1.3f / tex.Width, SpriteEffects.None);
            Main.EntitySpriteDraw(tex, at, null, Color.Black * Projectile.Opacity, 0f, tex.Size() / 2f, d / tex.Width, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Monde : Goozma vaincu (version complète), Slime Rain lancée par un Tar Gar.</summary>
    public class GoozmaSystem : ModSystem
    {
        public static bool Downed;
        public static bool TarGarRain;

        public override void PostSetupContent()
        {
            GoozmaBoss.VassalTypes[0] = ModContent.NPCType<EbonmuckVassal>();
            GoozmaBoss.VassalTypes[1] = ModContent.NPCType<AsgeliathVassal>();
            GoozmaBoss.VassalTypes[2] = ModContent.NPCType<CrimglopVassal>();
            GoozmaBoss.VassalTypes[3] = ModContent.NPCType<DivingoopVassal>();
        }

        public override void ClearWorld() => Downed = TarGarRain = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["goozmaDowned"] = true;
            if (TarGarRain)
                tag["goozmaTarGarRain"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Downed = tag.ContainsKey("goozmaDowned");
            TarGarRain = tag.ContainsKey("goozmaTarGarRain");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Downed);
            writer.Write(TarGarRain);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Downed = reader.ReadBoolean();
            TarGarRain = reader.ReadBoolean();
        }

        /// <summary>Tar Gar : lance la Slime Rain et retient qu'elle vient de lui (serveur ou solo).</summary>
        public static void StartTarGarRain()
        {
            Main.StartSlimeRain(true);
            TarGarRain = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void PostUpdateWorld()
        {
            if (TarGarRain && !Main.slimeRain)
            {
                TarGarRain = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }
    }

    /// <summary>
    /// Pendant une Slime Rain, King Slime absorbe les Overloaded Sludge jetées sur lui ; 3 s après la dernière, il devient
    /// Goozma : complet avec 10 sludges au moins et une pluie du Tar Gar, sinon Unfulfilled.
    /// </summary>
    public class GoozmaSummon : GlobalNPC
    {
        public const int Needed = 10;
        public const int Delay = 180;

        public override bool InstancePerEntity => true;
        private int sludges, idle;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.KingSlime;

        public override void PostAI(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !Main.slimeRain)
                return;
            int type = ModContent.ItemType<OverloadedSludge>();
            Rectangle box = npc.Hitbox;
            box.Inflate(16, 16);
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item it = Main.item[i];
                if (!it.active || it.type != type || !it.Hitbox.Intersects(box))
                    continue;
                sludges += it.stack;
                idle = 0;
                it.TurnToAir();
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncItem, number: i);
                SoundEngine.PlaySound(SoundID.Item2, npc.Center);
                CombatText.NewText(npc.Hitbox, sludges >= Needed ? new Color(120, 255, 120) : new Color(200, 120, 255), $"{sludges}/{Needed}");
            }
            if (sludges > 0 && ++idle >= Delay)
                Transform(npc);
        }

        private void Transform(NPC npc)
        {
            sludges = Math.Max(sludges, 0);
            int goozma = ModContent.NPCType<GoozmaBoss>();
            if (NPC.AnyNPCs(goozma))
            {
                sludges = idle = 0;
                return;
            }
            bool fulfilled = sludges >= Needed && GoozmaSystem.TarGarRain;
            int flags = (fulfilled ? 0 : GoozmaBoss.FlagUnfulfilled) | (NPC.downedMoonlord ? GoozmaBoss.FlagGodseeker : 0);
            int n = NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, goozma, 0, -1f, 0f, 0f, flags, npc.target);
            sludges = idle = 0;
            if (n >= Main.maxNPCs)
                return;
            SoundEngine.PlaySound(SoundID.Roar, npc.Center);
            string key = fulfilled ? "Announcement.HasAwoken" : "Mods.CalamityFandom.NPCs.GoozmaBoss.UnfulfilledAwoken";
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(key, Main.npc[n].TypeName), 175, 75, 255);
            else
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key, Main.npc[n].GetTypeNetName()), new Color(175, 75, 255));
            if (!Main.dedServ)
                for (int i = 0; i < 50; i++)
                    Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.t_Slime, 0f, -3f, 100, new Color(90, 255, 100), 2f);
            npc.active = false;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
        }
    }
}
