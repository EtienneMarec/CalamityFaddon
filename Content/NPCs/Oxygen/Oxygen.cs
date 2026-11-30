using System;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Taming;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Items.LabFinders;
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

namespace CalamityFandom.Content.NPCs.Oxygen
{
    /// <summary>
    /// Wiki : Oxygen.txt — boss Hardmode de l'Espace (route élémentaire), cinq phases comme Cryogen (par tranche de 20 % de
    /// vie) : 1) satellites qui foncent un par un sur le joueur (invulnérables), vents froids (Chilled), blocs de glace qui
    /// tombent ; 2) + deux Diviner Valkyries (parfois une Aether Valkyrie, des Sunskaters) ; 3) illusions qui absorbent les
    /// projectiles, déplacement par téléportations comme le Brain of Cthulhu ; 4) reprend tout avec un vent qui couvre le
    /// son ; 5) « Blows you » : un souffle qui repousse. Hors de l'Espace : furieux. Expert : Frostburn ; Revengeance : le
    /// joueur étouffe loin de lui ; Death : se téléporte. Invocation : un Lab Seeking Mechanism utilisé dans l'Espace un jour
    /// de vent. Choix : `docs/decisions.md`, lot du 30/11 (9).
    /// </summary>
    [AutoloadBossHead]
    public class Oxygen : ModNPC
    {
        public const string TamingKey = "Oxygen";
        private const int Satellites = 4;

        // ai[0] : phase (1 à 5) ; ai[1] : minuteur ; ai[2] : satellite en vol (-1 : aucun) ; ai[3] : téléportation
        private ref float Phase => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float FlyingSatellite => ref NPC.ai[2];

        private bool valkyriesSummoned;
        private int satelliteTimer;
        private Vector2 satellitePos;

        private Player Target => Main.player[NPC.target];

        public bool Enraged => !Target.ZoneSkyHeight;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<PearlAura>(), ModContent.BuffType<Buffs.ExoFreeze>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = NPC.height = 110;
            NPC.lifeMax = 55000;
            NPC.damage = 100;
            NPC.defense = 59;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.value = Item.buyPrice(gold: 59) / 5;
            NPC.npcSlots = 10f;
            NPC.coldDamage = true;
            if (!Main.dedServ)
                Music = MusicID.Boss4;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(55000, 65000, 70600, 70600) * balance);
            NPC.damage = Dv.Dv(100, 120, 140, 160);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Oxygen.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(valkyriesSummoned);
            writer.WriteVector2(satellitePos);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            valkyriesSummoned = reader.ReadBoolean();
            satellitePos = reader.ReadVector2();
        }

        private float Speed => (Main.expertMode ? 1.1f : 1f) * (CalamityWorld.revenge ? 1.15f : 1f) * (Enraged ? 2f : 1f);

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead)
            {
                NPC.velocity.Y -= 0.4f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.5f, 0.8f, 1f);
            float lifeShare = NPC.life / (float)NPC.lifeMax;
            float newPhase = lifeShare > 0.8f ? 1f : lifeShare > 0.6f ? 2f : lifeShare > 0.4f ? 3f : lifeShare > 0.2f ? 4f : 5f;
            if (newPhase != Phase)
            {
                Phase = newPhase;
                Timer = 0f;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item120, NPC.Center);
            }
            Timer++;
            // Phase 4 : reprend les attaques des phases 1 à 3 tour à tour
            int pattern = Phase == 4f ? (int)(Timer / 600 % 3) + 1 : (int)Math.Min(Phase, 3f);
            if (Phase == 5f)
                pattern = 1;

            if (pattern == 3)
                IllusionMovement();
            else
                Hover();

            Satellite();
            if (Timer % (int)(140 / Speed) == 0)
                ColdWind();
            if (Timer % (int)(110 / Speed) == 60)
                DropIce();
            if (Phase >= 2f && !valkyriesSummoned)
                SummonValkyries();
            if (Phase == 5f)
                Blow();
            if (CalamityWorld.revenge)
                Suffocate();
            if (CalamityWorld.death && Timer % 600 == 300 && pattern != 3)
                Teleport(Target.Center + Main.rand.NextVector2CircularEdge(420f, 300f));
            NPC.rotation += 0.01f;
        }

        private void Hover()
        {
            Vector2 target = Target.Center + new Vector2(0f, -280f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (target - NPC.Center) * 0.02f * Speed, 0.08f);
        }

        /// <summary>Phase 3 : se téléporte autour du joueur et crée des illusions (IllusionOxygen) qui absorbent les projectiles.</summary>
        private void IllusionMovement()
        {
            NPC.velocity *= 0.9f;
            if (Timer % 150 != 1)
                return;
            Teleport(Target.Center + Main.rand.NextVector2CircularEdge(380f, 380f));
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int illusion = ModContent.ProjectileType<OxygenIllusion>();
            foreach (var p in Main.ActiveProjectiles)
                if (p.type == illusion)
                    p.Kill();
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), Target.Center + Main.rand.NextVector2CircularEdge(380f, 380f), Vector2.Zero, illusion, 0, 0f, Main.myPlayer, NPC.whoAmI);
        }

        private void Teleport(Vector2 to)
        {
            for (int i = 0; i < 25; i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Cloud, 0f, 0f, 100, default, 1.5f);
            NPC.Center = to;
            NPC.velocity = Vector2.Zero;
            NPC.netUpdate = true;
        }

        /// <summary>Satellites : un à la fois fonce sur le joueur puis revient (dessiné, invulnérable : projectile qui blesse).</summary>
        private void Satellite()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (++satelliteTimer < (int)(120 / Speed))
                return;
            satelliteTimer = 0;
            Vector2 from = NPC.Center + (Main.GlobalTimeWrappedHourly * 1.5f).ToRotationVector2() * 120f;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), from, (Target.Center - from).SafeNormalize(Vector2.UnitY) * 13f * Speed,
                ModContent.ProjectileType<OxygenSatellite>(), Dv.ProjDamage(100, 120, 140, 160), 0f, Main.myPlayer, NPC.whoAmI);
        }

        /// <summary>Vent froid : une ligne de brume qui traverse l'écran vers le joueur (Chilled 20 s).</summary>
        private void ColdWind()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int side = Main.rand.NextBool() ? -1 : 1;
            for (int i = -2; i <= 2; i++)
            {
                Vector2 from = Target.Center + new Vector2(side * 1000f, i * 70f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), from, new Vector2(-side * 12f * Speed, 0f), ModContent.ProjectileType<OxygenWind>(),
                    Dv.ProjDamage(2, 5, 7, 10), 0f, Main.myPlayer);
            }
        }

        /// <summary>Blocs de glace (« Junk ») qui tombent sur le joueur.</summary>
        private void DropIce()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < 3; i++)
            {
                Vector2 from = Target.Center + new Vector2(Main.rand.NextFloat(-500f, 500f), -700f);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), from, new Vector2(0f, 8f * Speed), ModContent.ProjectileType<OxygenJunk>(),
                    Dv.ProjDamage(100, 200, 400, 600), 0f, Main.myPlayer);
            }
        }

        /// <summary>Phase 2 : deux Diviner Valkyries ; [choix] une chance sur trois pour une Aether Valkyrie et deux Sunskaters.</summary>
        private void SummonValkyries()
        {
            valkyriesSummoned = true;
            NPC.netUpdate = true;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int diviner = WikiNames.FindNPCs("Diviner Valkyrie").FirstOrDefault();
            if (diviner > 0)
                for (int i = 0; i < 2; i++)
                    NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + (i == 0 ? -150 : 150), (int)NPC.Center.Y, diviner);
            if (!Main.rand.NextBool(3))
                return;
            int aether = WikiNames.FindNPCs("Aether Valkyrie").FirstOrDefault();
            if (aether > 0)
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y - 150, aether);
            for (int i = 0; i < 2; i++)
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + Main.rand.Next(-300, 300), (int)NPC.Center.Y, ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.Sunskater>());
        }

        /// <summary>Phase 5 : « Blows you » — un souffle qui repousse le joueur.</summary>
        private void Blow()
        {
            foreach (var player in Main.ActivePlayers)
            {
                if (player.Distance(NPC.Center) > 1400f)
                    continue;
                player.velocity += player.DirectionFrom(NPC.Center) * 0.35f;
                if (Main.rand.NextBool(3))
                    Dust.NewDustPerfect(player.Center + Main.rand.NextVector2Circular(60f, 60f), DustID.Cloud, player.DirectionFrom(NPC.Center) * 6f, 150).noGravity = true;
            }
        }

        /// <summary>Revengeance : le joueur étouffe à plus de 60 blocs ([choix]) d'Oxygen.</summary>
        private void Suffocate()
        {
            foreach (var player in Main.ActivePlayers)
            {
                if (player.whoAmI != Main.myPlayer || player.Distance(NPC.Center) < 60 * 16f)
                    continue;
                player.breath = Math.Max(0, player.breath - 2);
                player.breathCD = 0;
                if (player.breath == 0 && Timer % 20 == 0)
                    player.Hurt(Terraria.DataStructures.PlayerDeathReason.ByNPC(NPC.whoAmI), 20, 0, dodgeable: false);
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Chilled, 20 * 60);
            if (Main.expertMode)
                target.AddBuff(BuffID.Frostburn, 180);
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                OxygenSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 50 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Cloud, hit.HitDirection * 2f, -2f, 100, default, 1.4f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            // Satellites en orbite (Probe vanilla)
            Main.instance.LoadNPC(NPCID.Probe);
            Texture2D probe = TextureAssets.Npc[NPCID.Probe].Value;
            for (int i = 0; i < Satellites; i++)
            {
                float angle = Main.GlobalTimeWrappedHourly * 1.5f + MathHelper.TwoPi * i / Satellites;
                spriteBatch.Draw(probe, NPC.Center + angle.ToRotationVector2() * 120f - screenPos, null, new Color(200, 230, 255), angle, probe.Size() / 2f, 0.8f, SpriteEffects.None, 0f);
            }
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, Color.White, 0.5f), NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    public class OxygenSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedOxygen"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedOxygen");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>
    /// Invocation : un Lab Seeking Mechanism (n'importe lequel) utilisé dans l'Espace un jour de vent (vent d'au moins 40 % ;
    /// [choix] la jauge de vent du jeu) ; Hardmode.
    /// </summary>
    public class OxygenSummon : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            ModContent.GetModItem(entity.type) is LabSeekingMechanism or CyanSeekingMechanism or GreenSeekingMechanism or OnyxSeekingMechanism or RedSeekingMechanism;

        public override bool? UseItem(Item item, Player player)
        {
            if (player.whoAmI != Main.myPlayer || !Main.hardMode || !player.ZoneSkyHeight || Math.Abs(Main.windSpeedCurrent) < 0.4f
                || NPC.AnyNPCs(ModContent.NPCType<Oxygen>()))
                return null;
            int type = ModContent.NPCType<Oxygen>();
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return null;
        }
    }

    /// <summary>Satellite d'Oxygen : fonce sur le joueur puis revient au boss ; invulnérable.</summary>
    public class OxygenSatellite : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.Probe;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.timeLeft < 160)
            {
                NPC boss = Main.npc[(int)Projectile.ai[0]];
                if (!boss.active)
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(boss.Center) * 14f, 0.08f);
                if (Projectile.Distance(boss.Center) < 40f)
                    Projectile.Kill();
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Main.expertMode)
                target.AddBuff(BuffID.Frostburn, 180);
        }
    }

    /// <summary>Vent froid : brume qui traverse l'écran, Chilled 20 s.</summary>
    public class OxygenWind : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Snow, Projectile.velocity.X * 0.3f, 0f, 150, default, 1.1f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Chilled, 20 * 60);
            if (Main.expertMode)
                target.AddBuff(BuffID.Frostburn, 180);
        }
    }

    /// <summary>Bloc de glace qui tombe (« Junk »).</summary>
    public class OxygenJunk : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.IceBlock;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
            Projectile.scale = 1.5f;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 16f);
            Projectile.rotation += 0.05f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Main.expertMode)
                target.AddBuff(BuffID.Frostburn, 180);
        }
    }

    /// <summary>Illusion d'Oxygen (phase 3) : copie immobile qui absorbe les projectiles du joueur, sans dégâts ; 2,5 s.</summary>
    public class OxygenIllusion : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Oxygen/Oxygen";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 100;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
            Projectile.alpha = 100;
        }

        public override void AI()
        {
            Projectile.rotation += 0.01f;
            foreach (var other in Main.ActiveProjectiles)
                if (other.friendly && !other.minion && other.damage > 0 && other.Hitbox.Intersects(Projectile.Hitbox))
                    other.Kill();
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * 0.6f;
    }
}
