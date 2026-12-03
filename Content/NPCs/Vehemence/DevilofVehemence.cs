using System;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Taming;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Vehemence
{
    /// <summary>
    /// Wiki : Devil of Vehemence.txt — boss de l'Epilogue, dans l'Underworld (Vehement Prayer sacrifiée à l'Altar of the
    /// Accursed) : ailes et montures coupées, quitter l'Underworld tue. Flotte au-dessus du joueur avec 10/12/15/20 Calamity
    /// Lanterns en orbite. À 90 % et 30 % : invulnérable tant que les lanternes ne sont pas détruites (à 30 %, Vehement
    /// Imps en plus) ; dès 60 % : éclairs dans l'arène ; à 15 % : attire le joueur ; à 1 % : se jette sur le joueur 15 s
    /// puis explose. 1 750 000 / 3 500 000 / 5 220 220 / 8 000 000 PV, 125 défense, 70 % de DR. Attaques de la page
    /// regroupées (voir docs/decisions.md pour les choix : dégâts, rythmes, ce qui n'est pas fait).
    /// </summary>
    [AutoloadBossHead]
    public class DevilofVehemence : ModNPC
    {
        public const string TamingKey = "Devil of Vehemence";

        private Player Target => Main.player[NPC.target];
        /// <summary>0 : début, 1 : lanternes (90 %), 2 : vulnérable, 3 : lanternes et Imps (30 %), 4 : vulnérable, 5 : désespoir (1 %).</summary>
        private int Phase { get => (int)NPC.ai[0]; set => NPC.ai[0] = value; }
        private ref float Timer => ref NPC.ai[1];
        private ref float Attack => ref NPC.ai[2];
        private int dashes, lightningTimer;

        public static int LanternCount => Dv.Dv(10, 12, 15, 20);
        public static int Proj => Dv.ProjDamage(250, 300, 350, 400);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            if (ModContent.TryFind<ModBuff>("CalamityMod", "PearlAura", out var pearl))
                NPCID.Sets.SpecificDebuffImmunity[Type][pearl.Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 150;
            NPC.height = 150;
            NPC.lifeMax = 1750000;
            NPC.damage = 400;
            NPC.defense = 125;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.HitSound = SoundID.NPCHit41;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(platinum: 2, gold: 2, silver: 22, copper: 22) / 5;
            NPC.npcSlots = 20f;
            NPC.Calamity().DR = 0.7f;
            if (!Main.dedServ)
                Music = MusicID.Boss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = (int)(Dv.Dv(1750000, 3500000, 5220220, 8000000) * balance);

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.DevilofVehemence.Bestiary"),
            });
        }

        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        private void Shoot(Vector2 at, Vector2 velocity, int type, float ai0 = 0f, float ai1 = 0f)
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity, type, Proj, 0f, Main.myPlayer, ai0, ai1);
        }

        private void SpawnLanterns()
        {
            if (!Server)
                return;
            int n = LanternCount;
            for (int i = 0; i < n; i++)
            {
                int id = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<CalamityLantern>(), NPC.whoAmI, NPC.whoAmI, i, n);
                if (id < Main.maxNPCs)
                {
                    Main.npc[id].lifeMax = Main.npc[id].life = Math.Max(1000, NPC.lifeMax / 100);
                    Main.npc[id].netUpdate = true;
                }
            }
        }

        public static bool LanternsDepleted(NPC boss)
        {
            int type = ModContent.NPCType<CalamityLantern>();
            return !Main.npc.Any(n => n.active && n.type == type && (int)n.ai[0] == boss.whoAmI && n.life > 1);
        }

        private void RestoreLanterns()
        {
            int type = ModContent.NPCType<CalamityLantern>();
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type && (int)n.ai[0] == NPC.whoAmI)
                {
                    n.life = n.lifeMax;
                    n.netUpdate = true;
                }
        }

        public override void AI()
        {
            if (NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                SpawnLanterns();
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }
            NPC.TargetClosest();
            Player p = Target;
            if (!p.active || p.dead)
            {
                NPC.velocity.Y -= 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }
            // L'arène : ailes et montures coupées ; quitter l'Underworld tue
            foreach (Player pl in Main.ActivePlayers)
            {
                if (pl.dead || pl.Distance(NPC.Center) > 400 * 16f)
                    continue;
                pl.AddBuff(ModContent.BuffType<FlightCurse>(), 2);
                if (pl.mount.Active)
                    pl.mount.Dismount(pl);
                if (!pl.ZoneUnderworldHeight && pl.whoAmI == Main.myPlayer)
                    pl.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.NPCs.DevilofVehemence.Escape", pl.name)), 999999, 0);
            }
            float life = NPC.life / (float)NPC.lifeMax;
            // Changements de phase
            if (Phase == 0 && life <= 0.9f)
                EnterLanternPhase(1);
            else if ((Phase == 1 || Phase == 3) && LanternsDepleted(NPC))
            {
                Phase++;
                NPC.dontTakeDamage = false;
                Timer = 0;
                NPC.netUpdate = true;
            }
            else if (Phase == 2 && life <= 0.3f)
            {
                EnterLanternPhase(3);
                if (Server)
                    for (int i = 0; i < LanternCount; i++)
                        NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + Main.rand.Next(-300, 301), (int)NPC.Center.Y + Main.rand.Next(-200, 201), ModContent.NPCType<VehementImp>(), NPC.whoAmI);
            }
            else if (Phase == 4 && life <= 0.01f)
            {
                Phase = 5;
                Timer = 0;
                NPC.dontTakeDamage = true;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }

            if (Phase == 5)
            {
                Desperation(p);
                return;
            }
            // Éclairs dès 60 %
            if (life <= 0.6f && Server && ++lightningTimer >= 120)
            {
                lightningTimer = 0;
                Vector2 at = p.Center + new Vector2(Main.rand.NextFloat(-600f, 600f), 0f);
                Shoot(at, Vector2.Zero, ModContent.ProjectileType<VehLightningStrike>());
            }
            // 15 % : attire le joueur
            if (life <= 0.15f && (Phase == 4))
                foreach (Player pl in Main.ActivePlayers)
                    if (!pl.dead && pl.Distance(NPC.Center) < 1500f)
                        pl.velocity += pl.DirectionTo(NPC.Center) * 0.25f;

            Movement(p);
            Attacks(p);
        }

        private void EnterLanternPhase(int phase)
        {
            Phase = phase;
            Timer = 0;
            Attack = 0;
            NPC.dontTakeDamage = true;
            RestoreLanterns();
            NPC.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
        }

        private void Movement(Player p)
        {
            if (dashes > 0)
                return;
            float speed = CalamityMod.World.CalamityWorld.death ? 1.1f : 1f;
            Vector2 goal = p.Center + new Vector2(0f, -320f);
            Vector2 to = goal - NPC.Center;
            NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(to.X * 0.03f, to.Y * 0.05f) * speed, 0.08f);
            NPC.spriteDirection = p.Center.X > NPC.Center.X ? 1 : -1;
        }

        private void Attacks(Player p)
        {
            Timer++;
            float rate = CalamityMod.World.CalamityWorld.death ? 1.1f : 1f;
            // Ruées (3 à 6)
            if (dashes > 0)
            {
                if (Timer % 30 == 1)
                {
                    float dashSpeed = CalamityMod.World.CalamityWorld.revenge ? 30f : 24f;
                    NPC.velocity = NPC.DirectionTo(p.Center) * dashSpeed;
                    SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
                }
                if (Main.expertMode)
                    NPC.velocity = NPC.velocity.RotatedBy(MathHelper.WrapAngle(NPC.DirectionTo(p.Center).ToRotation() - NPC.velocity.ToRotation()) * 0.02f);
                if (Timer % 30 == 0 && --dashes == 0)
                    Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<VehShockwave>());
                return;
            }
            if (Timer < 150 / rate)
                return;
            Timer = 0;
            bool lanternPhase = Phase == 1 || Phase == 3;
            int[] pool = lanternPhase ? new[] { 3, 4, 5, 6 } : Phase == 0 ? new[] { 0, 1, 2 } : new[] { 0, 1, 2, 3, 4, 5, 6, 7 };
            int attack = pool[(int)Attack % pool.Length];
            Attack++;
            switch (attack)
            {
                case 0: // Sphère d'énergie qui suit le joueur puis éclate en éclairs ; les lanternes tirent des fléchettes
                    Shoot(NPC.Center, NPC.DirectionTo(p.Center) * 6f, ModContent.ProjectileType<VehEnergySphere>(), p.whoAmI);
                    LanternsDo(1);
                    break;
                case 1: // Les lanternes au-dessus du joueur tirent des rayons vers le bas ; rayon moyen du boss
                    LanternsDo(2);
                    Shoot(NPC.Center, NPC.DirectionTo(p.Center) * 2f, ModContent.ProjectileType<VehRay>(), 1f);
                    break;
                case 2: // Boules de feu qui tournent vers l'intérieur ou l'extérieur
                    for (int i = 0; i < 6; i++)
                        Shoot(NPC.Center, NPC.DirectionTo(p.Center).RotatedBy(MathHelper.ToRadians(-30 + 12 * i)) * 9f, ModContent.ProjectileType<VehFireball>(), i % 2 == 0 ? 0.012f : -0.012f);
                    break;
                case 3: // Bombes qui éclatent en + ou en X
                    int bombs = Dv.Dv(8, 10, 12, 14);
                    for (int i = 0; i < bombs; i++)
                        Shoot(NPC.Center, Main.rand.NextVector2CircularEdge(9f, 9f), ModContent.ProjectileType<VehBomb>(), Main.rand.Next(2));
                    break;
                case 4: // Hellblast qui éclate en 8 tirs en spirale
                    Shoot(NPC.Center, NPC.DirectionTo(p.Center) * 10f, ModContent.ProjectileType<VehHellblast>());
                    break;
                case 5: // Attire le joueur puis onde de choc et bombes
                    foreach (Player pl in Main.ActivePlayers)
                        if (!pl.dead && pl.Distance(NPC.Center) < 1500f)
                            pl.velocity += pl.DirectionTo(NPC.Center) * 6f;
                    Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<VehShockwave>());
                    for (int i = 0; i < Dv.Dv(6, 8, 10, 12); i++)
                        Shoot(NPC.Center, Main.rand.NextVector2CircularEdge(7f, 7f), ModContent.ProjectileType<VehBomb>(), 1f);
                    break;
                case 6: // Lance la Vehemence, qui éclate en crânes chercheurs
                    Shoot(NPC.Center, NPC.DirectionTo(p.Center) * 14f, ModContent.ProjectileType<VehemenceThrow>());
                    SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                    break;
                case 7: // Ruées
                    dashes = Dv.Dv(3, 4, 5, 6);
                    Timer = 0;
                    break;
            }
            NPC.netUpdate = true;
        }

        /// <summary>Ordre aux lanternes : ai[3] de chaque lanterne = n° d'attaque à jouer.</summary>
        private void LanternsDo(int order)
        {
            int type = ModContent.NPCType<CalamityLantern>();
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type && (int)n.ai[0] == NPC.whoAmI && n.life > 1)
                {
                    n.localAI[1] = order;
                    n.localAI[2] = 0;
                }
        }

        private void Desperation(Player p)
        {
            Timer++;
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(p.Center) * 12f, 0.05f);
            if (Timer % 40 == 0)
                Shoot(NPC.Center, NPC.DirectionTo(p.Center).RotatedByRandom(0.5f) * 8f, ModContent.ProjectileType<VehEnergySphere>(), p.whoAmI);
            if (Main.rand.NextBool())
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, 0f, 0f, 0, default, 2f).noGravity = true;
            if (Timer >= 15 * 60 && Server)
            {
                NPC.dontTakeDamage = false;
                NPC.StrikeInstantKill();
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color c = NPC.dontTakeDamage ? Color.Lerp(drawColor, Color.Red, 0.4f) * 0.8f : drawColor;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, c, NPC.velocity.X * 0.01f, tex.Size() / 2f, 0.55f,
                NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0f);
            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180);

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                VehemenceSystem.Downed = true;
            int type = ModContent.NPCType<CalamityLantern>(), imp = ModContent.NPCType<VehementImp>();
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type || n.type == imp)
                    n.active = false;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.OmegaHealingPotion>();

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(dashes);
            writer.Write(NPC.dontTakeDamage);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            dashes = reader.ReadInt32();
            NPC.dontTakeDamage = reader.ReadBoolean();
        }

        /// <summary>Taming [choix, à valider] : l'atteindre avec des Love Potions lancées (clin d'œil de la page).</summary>
        public static void LovePotionHit(NPC npc)
        {
            if (npc.type == ModContent.NPCType<DevilofVehemence>() && Main.netMode != NetmodeID.MultiplayerClient)
            {
                TamingSystem.AddProgress(TamingKey, 1f);
                CombatText.NewText(npc.Hitbox, Color.HotPink, Language.GetTextValue("Mods.CalamityFandom.NPCs.DevilofVehemence.Blush"));
            }
        }
    }

    /// <summary>Calamity Lantern : tourne autour du boss ; fléchettes, rayons ; ne peut être frappée que pendant les phases de lanternes.</summary>
    public class CalamityLantern : ModNPC
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.ChineseLantern;

        private NPC Boss => Main.npc[(int)NPC.ai[0]];

        public override void SetStaticDefaults() => NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 30;
            NPC.lifeMax = 30000;
            NPC.damage = 0;
            NPC.defense = 60;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.dontTakeDamage = true;
        }

        public override bool CheckDead()
        {
            // Une lanterne « détruite » reste là, éteinte, jusqu'à la prochaine phase de lanternes
            NPC.life = 1;
            NPC.dontTakeDamage = true;
            NPC.netUpdate = true;
            return false;
        }

        public override void AI()
        {
            NPC boss = Boss;
            if (!boss.active || boss.type != ModContent.NPCType<DevilofVehemence>())
            {
                NPC.active = false;
                return;
            }
            bool lit = NPC.life > 1;
            int phase = (int)boss.ai[0];
            NPC.dontTakeDamage = !lit || !(phase == 1 || phase == 3);
            int index = (int)NPC.ai[1], count = Math.Max(1, (int)NPC.ai[2]);
            Player p = Main.player[boss.target];
            Vector2 goal;
            int order = (int)NPC.localAI[1];
            if (order == 2)
                goal = p.Center + new Vector2((index - (count - 1) / 2f) * 70f, -420f); // en ligne au-dessus du joueur
            else
            {
                float radius = (phase == 1 || phase == 3) ? 260f : 200f;
                goal = boss.Center + (MathHelper.TwoPi * index / count + Main.GlobalTimeWrappedHourly * 1.2f).ToRotationVector2() * radius;
            }
            NPC.Center = Vector2.Lerp(NPC.Center, goal, 0.15f);
            if (!lit)
                return;
            Lighting.AddLight(NPC.Center, 1f, 0.3f, 0.2f);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int damage = DevilofVehemence.Proj;
            // Ordres du boss
            if (order == 1 && ++NPC.localAI[2] == 20 + index * 3)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(p.Center) * 5f, ModContent.ProjectileType<VehDart>(), damage, 0f, Main.myPlayer, 1f);
                NPC.localAI[1] = 0;
            }
            else if (order == 2 && ++NPC.localAI[2] == 60 + index * 4)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.UnitY * 2f, ModContent.ProjectileType<VehRay>(), damage, 0f, Main.myPlayer, 0f);
                NPC.localAI[1] = 0;
            }
            // Phases de lanternes : petites ondes de choc et esprits errants
            if ((phase == 1 || phase == 3) && Main.rand.NextBool(600))
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<VehShockwave>(), damage, 0f, Main.myPlayer, 0.5f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color c = NPC.life > 1 ? new Color(255, 80, 60) : new Color(60, 30, 30);
            if (!NPC.dontTakeDamage)
                c = Color.Lerp(c, Color.White, 0.3f + 0.2f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f));
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, c, 0f, tex.Size() / 2f, 1.4f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Vehement Imp : diablotin volant qui fonce sur le joueur (phase 30 %). [choix] 20 000 PV, 200 au contact.</summary>
    public class VehementImp : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.FireImp;

        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.FireImp];

        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 40;
            NPC.lifeMax = 20000;
            NPC.damage = 200;
            NPC.defense = 40;
            NPC.knockBackResist = 0.2f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player p = Main.player[NPC.target];
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(p.Center) * 9f, 0.04f);
            NPC.spriteDirection = NPC.direction = NPC.velocity.X > 0 ? 1 : -1;
            if (++NPC.frameCounter >= 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (NPC.frame.Y + NPC.frame.Height) % (NPC.frame.Height * Main.npcFrameCount[Type]);
            }
        }

        public override void FindFrame(int frameHeight) => NPC.frame.Height = frameHeight;

        public override void DrawEffects(ref Color drawColor) => drawColor = Color.Lerp(drawColor, new Color(255, 60, 60), 0.5f);
    }

    public class VehemenceSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedVehemence"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedVehemence");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>Taming : les Love Potions lancées qui touchent le Devil of Vehemence.</summary>
    public class VehemenceLovePotion : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ProjectileID.LovePotion;

        public override void AI(Projectile projectile)
        {
            if (projectile.localAI[1] != 0f)
                return;
            int type = ModContent.NPCType<DevilofVehemence>();
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.type == type && npc.Hitbox.Intersects(projectile.Hitbox))
                {
                    projectile.localAI[1] = 1f;
                    DevilofVehemence.LovePotionHit(npc);
                    projectile.Kill();
                    return;
                }
        }
    }

    /// <summary>
    /// Wiki : Vehement Prayer.txt — sacrifiée à l'Altar of the Accursed (dans l'Underworld) : appelle le Devil of Vehemence.
    /// [choix] Utilisée à moins de 15 blocs d'un Altar of the Accursed ; consommée à chaque combat (la page parle d'une option
    /// débloquée pour de bon : la première utilisation l'annonce). Recette ajoutée à notre wiki (la page n'en a pas).
    /// </summary>
    public class VehementPrayer : ModItem
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Vehemence/VehementPrayer";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 18;
        }

        public override void SetDefaults()
        {
            Item.width = Item.height = 26;
            Item.useAnimation = Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Lime;
            Item.value = 0;
        }

        private static bool NearAltar(Player player)
        {
            int altar = ModContent.TileType<CalamityMod.Tiles.Furniture.CraftingStations.SCalAltar>();
            Point c = player.Center.ToTileCoordinates();
            for (int x = c.X - 15; x <= c.X + 15; x++)
                for (int y = c.Y - 15; y <= c.Y + 15; y++)
                    if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == altar)
                        return true;
            return false;
        }

        public override bool CanUseItem(Player player) => player.ZoneUnderworldHeight && NearAltar(player) && !NPC.AnyNPCs(ModContent.NPCType<DevilofVehemence>());

        public override bool? UseItem(Player player)
        {
            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            int type = ModContent.NPCType<DevilofVehemence>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }
}
