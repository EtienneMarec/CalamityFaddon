using System;
using System.Collections.Generic;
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

namespace CalamityFandom.Content.NPCs.Pathogen
{
    /// <summary>
    /// Wiki : Pathogen.txt — boss Hardmode de la Blood Moon (route élémentaire) : arrive quand deux PNJ de ville meurent pendant
    /// une Blood Moon. Il se cache derrière les blocs ; il possède deux PNJ de ville (trois en Expert ; pas le Wizard ni
    /// l'Archmage) qui attaquent le joueur et deviennent des Red Blood Cells après 40 s ; les ennemis tués pendant le combat
    /// deviennent des White Blood Cells (foncent comme des Cryocores), les bestioles et PNJ passifs des Platelets qui le
    /// soignent si on ne les tue pas à temps. Bleeding 20 s au contact. Death : se téléporte.
    /// Choix : `docs/decisions.md`, lot du 30/11 (10).
    /// </summary>
    [AutoloadBossHead]
    public class Pathogen : ModNPC
    {
        public const string TamingKey = "Pathogen";

        private ref float MoveTimer => ref NPC.ai[0];
        private ref float PossessTimer => ref NPC.ai[1];

        private Vector2 hideSpot;

        private Player Target => Main.player[NPC.target];

        public static int Alive => NPC.FindFirstNPC(ModContent.NPCType<Pathogen>());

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
            NPC.width = 130;
            NPC.height = 116;
            NPC.lifeMax = 60000;
            NPC.damage = 200;
            NPC.defense = 24;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.value = Item.buyPrice(gold: 20) / 5;
            NPC.npcSlots = 10f;
            NPC.Calamity().DR = 0.2f;
            if (!Main.dedServ)
                Music = MusicID.Eerie;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(60000, 75000, 80600, 80600) * balance);
            NPC.damage = Dv.Dv(200, 320, 440, 460);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events.BloodMoon,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Pathogen.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer) => writer.WriteVector2(hideSpot);

        public override void ReceiveExtraAI(BinaryReader reader) => hideSpot = reader.ReadVector2();

        private float Speed => (CalamityWorld.revenge ? 1.2f : 1f) * (CalamityWorld.death ? 1.1f : 1f);

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead || Main.dayTime)
            {
                NPC.velocity.Y -= 0.3f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.6f, 0.1f, 0.1f);

            // Se cache derrière les blocs : un nouveau point toutes les 5 s, dans la roche si possible
            if (--MoveTimer <= 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                MoveTimer = 300f;
                hideSpot = FindHideSpot();
                NPC.netUpdate = true;
                if (CalamityWorld.death && Main.rand.NextBool(2))
                {
                    for (int i = 0; i < 20; i++)
                        Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, 0f, 0f, 0, default, 1.5f);
                    NPC.Center = hideSpot;
                }
            }
            Vector2 to = hideSpot - NPC.Center;
            NPC.velocity = Vector2.Lerp(NPC.velocity, to.SafeNormalize(Vector2.Zero) * Math.Min(8f * Speed, to.Length() / 20f), 0.06f);
            bool hidden = Collision.SolidCollision(NPC.position, NPC.width, NPC.height);
            NPC.alpha = hidden ? 120 : 0;
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Blood, 0f, 0f, 0, default, 1.2f).velocity *= 0.3f;

            // Possession des PNJ de ville
            if (++PossessTimer >= 60f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                PossessTimer = 0f;
                PathogenNPC.KeepPossessed(Main.expertMode ? 3 : 2);
            }
        }

        private Vector2 FindHideSpot()
        {
            Vector2 best = Target.Center + Main.rand.NextVector2CircularEdge(380f, 300f);
            for (int i = 0; i < 20; i++)
            {
                Vector2 spot = Target.Center + Main.rand.NextVector2CircularEdge(380f, 300f);
                if (Collision.SolidCollision(spot - new Vector2(40f), 80, 80))
                    return spot;
            }
            return best;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Bleeding, 20 * 60);

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                PathogenSystem.Downed = true;
            PathogenNPC.ReleaseAll();
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 5); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, hit.HitDirection * 2f, -2f, 0, default, 1.4f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(Color.Lerp(drawColor, Color.White, 0.3f)), NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    public class PathogenSystem : ModSystem
    {
        public static bool Downed;
        /// <summary>PNJ de ville morts pendant la Blood Moon en cours.</summary>
        public static int TownDeaths;

        public override void ClearWorld()
        {
            Downed = false;
            TownDeaths = 0;
        }

        public override void PostUpdateWorld()
        {
            if (!Main.bloodMoon)
                TownDeaths = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedPathogen"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedPathogen");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>Possession des PNJ de ville, cellules nées des morts pendant le combat, invocation.</summary>
    public class PathogenNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        /// <summary>Images de possession (0 : libre).</summary>
        public int Possessed;

        private static HashSet<int> immune;

        private static bool Immune(NPC npc)
        {
            immune ??= new HashSet<int>(new int[] { NPCID.Wizard }.Concat(Common.WikiData.WikiNames.FindNPCs("Archmage")));
            return immune.Contains(npc.type);
        }

        public static void KeepPossessed(int count)
        {
            int current = Main.npc.Count(n => n.active && n.townNPC && n.GetGlobalNPC<PathogenNPC>().Possessed > 0);
            foreach (var npc in Main.npc.Where(n => n.active && n.townNPC && !Immune(n) && n.GetGlobalNPC<PathogenNPC>().Possessed == 0).OrderBy(_ => Main.rand.Next()))
            {
                if (current >= count)
                    break;
                npc.GetGlobalNPC<PathogenNPC>().Possessed = 1;
                npc.netUpdate = true;
                current++;
            }
        }

        public static void ReleaseAll()
        {
            foreach (var npc in Main.ActiveNPCs)
                if (npc.TryGetGlobalNPC<PathogenNPC>(out var p))
                    p.Possessed = 0;
        }

        public override void PostAI(NPC npc)
        {
            if (Possessed <= 0)
                return;
            if (Pathogen.Alive < 0)
            {
                Possessed = 0;
                return;
            }
            Possessed++;
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Blood, 0f, -1f, 0, default, 1.2f);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            // [choix] Le PNJ possédé lance un caillot de sang sur le joueur le plus proche toutes les 1,5 s
            if (Possessed % 90 == 0)
            {
                Player target = Main.player[npc.FindClosestPlayer()];
                if (target.Distance(npc.Center) < 800f)
                    Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, npc.DirectionTo(target.Center) * 9f, ModContent.ProjectileType<PathogenClot>(),
                        Dv.ProjDamage(50, 60, 70, 80), 0f, Main.myPlayer);
            }
            // 40 s : il meurt et devient une Red Blood Cell
            if (Possessed >= 40 * 60)
            {
                Possessed = 0;
                npc.StrikeInstantKill();
                NPC.NewNPC(npc.GetSource_Death(), (int)npc.Center.X, (int)npc.Center.Y, ModContent.NPCType<RedBloodCell>());
            }
        }

        public override void OnKill(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            // Invocation : deux PNJ de ville morts pendant une Blood Moon, en Hardmode
            if (npc.townNPC && Main.bloodMoon && Main.hardMode && Pathogen.Alive < 0 && ++PathogenSystem.TownDeaths >= 2)
            {
                PathogenSystem.TownDeaths = 0;
                int player = npc.FindClosestPlayer();
                if (player >= 0)
                    NPC.SpawnOnPlayer(player, ModContent.NPCType<Pathogen>());
                return;
            }
            if (Pathogen.Alive < 0 || npc.type == ModContent.NPCType<Pathogen>() || npc.ModNPC is BloodCell || npc.boss)
                return;
            // Pendant le combat : ennemis → White Blood Cells, bestioles et PNJ passifs → Platelets
            if (npc.friendly || NPCID.Sets.CountsAsCritter[npc.type] || npc.lifeMax <= 5 || npc.damage == 0)
            {
                if (!npc.townNPC)
                    NPC.NewNPC(npc.GetSource_Death(), (int)npc.Center.X, (int)npc.Center.Y, ModContent.NPCType<Platelet>());
            }
            else
                NPC.NewNPC(npc.GetSource_Death(), (int)npc.Center.X, (int)npc.Center.Y, ModContent.NPCType<WhiteBloodCell>());
        }
    }

    /// <summary>Cellule de Pathogen (bulle teintée, pas de sprite sur le wiki).</summary>
    public abstract class BloodCell : ModNPC
    {
        protected abstract Color Tint { get; }

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bubble;

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 30;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0.3f;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit13;
            NPC.DeathSound = SoundID.NPCDeath12;
            NPC.value = 0;
        }

        protected Player Target => Main.player[NPC.target];

        public override Color? GetAlpha(Color drawColor) => Tint;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Tint, 0f, tex.Size() / 2f, NPC.width / (float)tex.Width * 1.2f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Red Blood Cell : tourne autour du joueur et lance des caillots. [choix] 500 PV, un caillot toutes les 2 s.</summary>
    public class RedBloodCell : BloodCell
    {
        protected override Color Tint => new(220, 40, 40);

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.lifeMax = 500;
            NPC.damage = 50;
            NPC.defense = 10;
        }

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (Pathogen.Alive < 0)
            {
                NPC.active = false;
                return;
            }
            NPC.ai[0] += 0.03f;
            Vector2 spot = Target.Center + NPC.ai[0].ToRotationVector2() * 250f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * 0.1f, 0.2f);
            if (++NPC.ai[1] >= 120f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.ai[1] = 0f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(Target.Center) * 8f, ModContent.ProjectileType<PathogenClot>(),
                    Dv.ProjDamage(50, 60, 70, 80), 0f, Main.myPlayer);
            }
        }
    }

    /// <summary>White Blood Cell : fonce sur le joueur comme un Cryocore. [choix] 400 PV.</summary>
    public class WhiteBloodCell : BloodCell
    {
        protected override Color Tint => new(235, 235, 235);

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.lifeMax = 400;
            NPC.damage = 100;
            NPC.defense = 10;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.damage = Dv.Dv(100, 150, 170, 200);

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (Pathogen.Alive < 0)
            {
                NPC.active = false;
                return;
            }
            NPC.velocity += NPC.DirectionTo(Target.Center) * 0.25f;
            if (NPC.velocity.Length() > 11f)
                NPC.velocity = NPC.velocity.SafeNormalize(Vector2.Zero) * 11f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Bleeding, 300);
    }

    /// <summary>Platelet : file vers Pathogen et le soigne de 2 % de sa vie s'il l'atteint. [choix] 100 PV, sans dégâts.</summary>
    public class Platelet : BloodCell
    {
        protected override Color Tint => new(240, 200, 90);

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = NPC.height = 18;
            NPC.lifeMax = 100;
            NPC.damage = 0;
        }

        public override void AI()
        {
            int boss = Pathogen.Alive;
            if (boss < 0)
            {
                NPC.active = false;
                return;
            }
            NPC pathogen = Main.npc[boss];
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(pathogen.Center) * 4f, 0.1f);
            if (NPC.Hitbox.Intersects(pathogen.Hitbox) && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int heal = pathogen.lifeMax / 50;
                pathogen.life = Math.Min(pathogen.lifeMax, pathogen.life + heal);
                pathogen.HealEffect(heal);
                pathogen.netUpdate = true;
                NPC.active = false;
            }
        }
    }

    /// <summary>Caillot de sang (Red Blood Cells, PNJ possédés) : Bleeding 5 s.</summary>
    public class PathogenClot : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Pathogen/PathogenClot";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.timeLeft = 240;
            Projectile.scale = 0.7f;
        }

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            if (Main.rand.NextBool(3))
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Bleeding, 300);
    }
}
