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
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.ForbiddenLantern
{
    /// <summary>
    /// Wiki : The Forbidden Lantern.txt — boss Hardmode du Sunken Sea, presque immobile ; attaques au hasard (jamais deux
    /// fois la même), 3 s d'attente entre elles : 4 rayons de lumière annoncés tirés du haut de l'écran ; 3 Seashine Mines qui
    /// ralentissent 2 s puis explosent 1 s plus tard en 5 Sea Prisms ; une Sunken Lantern (comme un Granite Elemental, tire
    /// des Prism Shards toutes les 3 s). Joueur trop près : il s'efface et se téléporte à 20-30 blocs (une fois par 20 s ;
    /// sinon, onde qui repousse de ~12 blocs et étourdit). Expert : phase 2 à 50 % (invulnérable le temps d'une onde sonore
    /// qui étourdit et réduit la vue à 14 blocs). Revengeance : 3 ondes sonores en rafale, 4 fois. Death : phase 3 à 15 %
    /// (vue à 11 blocs, séisme toutes les 3 attaques, 5 rayons, 6 prismes, lanternes toutes les 2 s). For the worthy : phase 2
    /// tout de suite, phase 3 à 35 %, séisme toutes les 2 attaques, lanternes plus rapides. Après lui : Shatterite Ore dans
    /// le Sunken Sea. Choix : `docs/decisions.md`, lot du 30/11 (20). Malice Mode n'existe pas dans Calamity 2.2.2.
    /// </summary>
    [AutoloadBossHead]
    public class TheForbiddenLantern : ModNPC
    {
        public const string TamingKey = "The Forbidden Lantern";
        private const int TeleportCooldown = 20 * 60;

        private ref float Attack => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float Phase => ref NPC.ai[2];
        private ref float TeleportTimer => ref NPC.ai[3];
        private int lastAttack = -1, attacksDone, fade, outside;

        private Player Target => Main.player[NPC.target];
        private static bool Death => CalamityWorld.death || Main.getGoodWorld;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 120;
            NPC.height = 160;
            NPC.lifeMax = 54000;
            NPC.damage = 112;
            NPC.defense = 30;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(gold: 15) / 5;
            NPC.npcSlots = 10f;
            NPC.Calamity().DR = 0.15f;
            if (!Main.dedServ)
                Music = MusicID.Boss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(54000, 68000, 80000, 91000) * balance);
            NPC.damage = Dv.Dv(112, 130, 155, 175);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.TheForbiddenLantern.Bestiary"));

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(lastAttack);
            writer.Write(attacksDone);
            writer.Write(fade);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            lastAttack = reader.ReadInt32();
            attacksDone = reader.ReadInt32();
            fade = reader.ReadInt32();
        }

        /// <summary>Rayon de la vue réduite (en blocs) selon la phase, 0 sans.</summary>
        public float VisionRadius => Phase >= 3f ? 11f : Phase >= 2f ? 14f : 0f;

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target == 255 || Target.dead || !Target.active)
                NPC.TargetClosest();
            Player p = Target;
            NPC.alpha = Math.Clamp(fade * 255 / 30, 0, 255);

            // Part vite hors du Sunken Sea
            outside = p.dead || !p.Calamity().ZoneSunkenSea ? outside + 1 : 0;
            if (outside > 180)
            {
                NPC.velocity.Y -= 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }

            // Vue réduite (client)
            if (VisionRadius > 0f && !Main.dedServ && Main.LocalPlayer.Distance(NPC.Center) < 6000f)
                LanternVision.Set(VisionRadius);

            // Phases
            bool expert = Main.expertMode || Main.getGoodWorld;
            float life = NPC.life / (float)NPC.lifeMax;
            if (Phase == 0f)
                Phase = 1f;
            if (Phase == 1f && expert && (Main.getGoodWorld || life <= 0.5f))
                EnterPhase(2f);
            if (Phase == 2f && CalamityWorld.death && life <= (Main.getGoodWorld ? 0.35f : 0.15f))
                EnterPhase(3f);
            if (NPC.dontTakeDamage)
            {
                if (++Timer >= 90f)
                {
                    NPC.dontTakeDamage = false;
                    Timer = 0f;
                }
                return;
            }

            // Lévite doucement
            NPC.velocity = new Vector2(0f, (float)Math.Sin(Main.GameUpdateCount * 0.03f) * 0.6f);

            // Trop près : s'efface et se téléporte, ou onde qui repousse pendant l'attente
            if (TeleportTimer > 0f)
                TeleportTimer--;
            if (fade > 0)
            {
                fade++;
                if (fade == 30 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Vector2 off = Main.rand.NextVector2Unit() * Main.rand.NextFloat(20f, 30f) * 16f;
                    NPC.Center = p.Center + new Vector2(off.X, -Math.Abs(off.Y));
                    NPC.netUpdate = true;
                }
                if (fade >= 60)
                    fade = 0;
                return;
            }
            if (p.Distance(NPC.Center) < 8 * 16f)
            {
                if (TeleportTimer <= 0f)
                {
                    fade = 1;
                    TeleportTimer = TeleportCooldown;
                    SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                    NPC.netUpdate = true;
                    return;
                }
                if (Main.GameUpdateCount % 45 == 0)
                    PushWave(p);
            }

            // Attaques
            Timer++;
            int wait = Phase >= 3f ? 120 : 180;
            switch ((int)Attack)
            {
                case 0: // attente puis choix
                    if (Timer >= wait)
                        NextAttack();
                    break;
                case 1: // rayons de lumière
                {
                    int rays = Death ? 5 : 4;
                    if (Timer % 30 == 1 && Timer / 30 < rays && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        Vector2 top = new Vector2(p.Center.X + Main.rand.NextFloat(-200f, 200f), p.Center.Y - Main.screenHeight / 2f - 40f);
                        Vector2 aim = (p.Center + new Vector2(Main.rand.NextFloat(-80f, 80f), 0f) - top).SafeNormalize(Vector2.UnitY);
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), top, aim, ModContent.ProjectileType<LanternLightRay>(),
                            Dv.ProjDamage(146, 168, 184, 201), 0f, Main.myPlayer);
                    }
                    if (Timer >= rays * 30 + 60)
                        EndAttack();
                    break;
                }
                case 2: // Seashine Mines
                    if (Timer == 1 && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        SoundEngine.PlaySound(SoundID.Item61, NPC.Center);
                        for (int i = 0; i < 3; i++)
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Unit() * Main.rand.NextFloat(10f, 14f),
                                ModContent.ProjectileType<SeashineMine>(), Dv.ProjDamage(104, 118, 143, 156), 0f, Main.myPlayer, Death ? 6f : 5f);
                    }
                    if (Timer >= 200)
                        EndAttack();
                    break;
                case 3: // Sunken Lantern
                    if (Timer == 1 && Main.netMode != NetmodeID.MultiplayerClient && NPC.CountNPCS(ModContent.NPCType<SunkenLantern>()) < 5)
                    {
                        SoundEngine.PlaySound(SoundID.Item44, NPC.Center);
                        NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Bottom.Y, ModContent.NPCType<SunkenLantern>());
                    }
                    if (Timer >= 30)
                        EndAttack();
                    break;
                case 4: // ondes sonores (Revengeance, phase 2)
                    if (Timer % 40 < 24 && Timer % 8 == 1 && Timer < 160 && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        SoundEngine.PlaySound(SoundID.Item103, NPC.Center);
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (p.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 11f,
                            ModContent.ProjectileType<LanternSoundWave>(), Dv.ProjDamage(104, 118, 143, 156), 0f, Main.myPlayer);
                    }
                    if (Timer >= 200)
                        EndAttack();
                    break;
            }
        }

        private void NextAttack()
        {
            var options = new List<int> { 1, 2, 3 };
            if (CalamityWorld.revenge && Phase >= 2f)
                options.Add(4);
            options.Remove(lastAttack);
            int next = Main.netMode == NetmodeID.MultiplayerClient ? options[0] : options[Main.rand.Next(options.Count)];
            Attack = next;
            lastAttack = next;
            Timer = 0f;
            attacksDone++;
            // Séisme (Death, phase 3 ; For the worthy : toutes les 2 attaques), en même temps que l'attaque
            if (Phase >= 3f && attacksDone % (Main.getGoodWorld ? 2 : 3) == 0)
                Earthquake();
            NPC.netUpdate = true;
        }

        private void EndAttack()
        {
            Attack = 0f;
            Timer = 0f;
            NPC.netUpdate = true;
        }

        private void EnterPhase(float phase)
        {
            Phase = phase;
            Attack = 0f;
            Timer = 0f;
            NPC.dontTakeDamage = true;
            NPC.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Roar with { Pitch = phase >= 3f ? -0.5f : -0.2f }, NPC.Center);
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead && p.Distance(NPC.Center) < 3000f)
                    p.AddBuff(BuffID.Frozen, 45);
            if (!Main.dedServ)
                for (int i = 0; i < 60; i++)
                    Dust.NewDustPerfect(NPC.Center, DustID.BlueTorch, new Vector2(12f, 0f).RotatedBy(MathHelper.TwoPi * i / 60), 0, default, 2f).noGravity = true;
        }

        /// <summary>Onde qui ne blesse pas : repousse de ~12 blocs à l'opposé de là où le joueur regarde, et l'étourdit.</summary>
        private void PushWave(Player p)
        {
            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.6f }, NPC.Center);
            if (!Main.dedServ)
                for (int i = 0; i < 30; i++)
                    Dust.NewDustPerfect(NPC.Center, DustID.Water, new Vector2(9f, 0f).RotatedBy(MathHelper.TwoPi * i / 30), 0, default, 1.5f).noGravity = true;
            if (p.whoAmI == Main.myPlayer)
            {
                p.velocity = new Vector2(-p.direction * 15f, -4f);
                p.AddBuff(BuffID.Dazed, 40);
            }
        }

        private void Earthquake()
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.8f }, NPC.Center);
            Player me = Main.LocalPlayer;
            if (!Main.dedServ && me.Distance(NPC.Center) < 3000f)
            {
                me.Calamity().GeneralScreenShakePower = 8f;
                if (me.velocity.Y == 0f)
                    me.AddBuff(BuffID.Frozen, 30);
            }
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => fade == 0;

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                LanternSystem.Defeat();
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.BlueCrystalShard, hit.HitDirection * 2f, -2f, 0, default, 1.4f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color color = Color.Lerp(drawColor, Color.White, 0.5f) * (1f - NPC.alpha / 255f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, color, NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            Lighting.AddLight(NPC.Center, 0.3f, 0.6f, 0.9f);
            return false;
        }
    }

    /// <summary>
    /// Sunken Lantern : se déplace comme un Granite Elemental, tire des Prism Shards toutes les 3 s (2 s en Death) ; Expert :
    /// 2 à la fois toutes les 3 attaques ; Revengeance : toutes les 2 attaques.
    /// </summary>
    public class SunkenLantern : ModNPC
    {
        private int shot, volleys;

        public override void SetStaticDefaults() => NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };

        public override void SetDefaults()
        {
            NPC.width = 22;
            NPC.height = 36;
            NPC.lifeMax = 200;
            NPC.damage = 65;
            NPC.defense = 10;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = NPCAIStyleID.GraniteElemental;
            AIType = NPCID.GraniteFlyer;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.Calamity().DR = 0.07f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(200, 400, 500, 500);
            NPC.damage = Dv.Dv(65, 83, 102, 125);
        }

        public override void AI()
        {
            if (!NPC.AnyNPCs(ModContent.NPCType<TheForbiddenLantern>()))
            {
                NPC.active = false;
                return;
            }
            if (Main.getGoodWorld)
                NPC.position += NPC.velocity * 0.5f;
            int interval = CalamityWorld.death ? 120 : 180;
            if (++shot < interval || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            shot = 0;
            volleys++;
            Player p = Main.player[NPC.target];
            int count = CalamityWorld.revenge ? (volleys % 2 == 0 ? 2 : 1) : Main.expertMode ? (volleys % 3 == 0 ? 2 : 1) : 1;
            for (int i = 0; i < count; i++)
            {
                Vector2 v = (p.Center - NPC.Center).SafeNormalize(Vector2.UnitY).RotatedBy(count == 1 ? 0f : (i - 0.5f) * 0.25f) * 9f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, ModContent.ProjectileType<LanternPrismShard>(), Dv.ProjDamage(58, 72, 95, 109), 0f, Main.myPlayer);
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (!Main.dedServ)
                for (int i = 0; i < (NPC.life <= 0 ? 15 : 3); i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.BlueCrystalShard);
        }
    }

    /// <summary>Rayon de lumière : annoncé par une ligne 40 images, puis file très vite (ai[0] = temps).</summary>
    public class LanternLightRay : ModProjectile
    {
        private const int Telegraph = 40;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Telegraph * 2 + 240;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] < Telegraph * 2)
            {
                if (Projectile.ai[1] == 0f)
                {
                    Projectile.ai[1] = 1f;
                    Projectile.localAI[0] = Projectile.velocity.X;
                    Projectile.localAI[1] = Projectile.velocity.Y;
                    Projectile.velocity = Vector2.Zero;
                }
                return;
            }
            if (Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = new Vector2(Projectile.localAI[0], Projectile.localAI[1]) * 18f;
                SoundEngine.PlaySound(SoundID.Item12, Projectile.Center);
            }
            Lighting.AddLight(Projectile.Center, 0.8f, 0.9f, 1f);
        }

        public override bool CanHitPlayer(Player target) => Projectile.velocity != Vector2.Zero;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            if (Projectile.velocity == Vector2.Zero)
            {
                Vector2 dir = new Vector2(Projectile.localAI[0], Projectile.localAI[1]);
                float a = 0.25f + 0.35f * (Projectile.ai[0] / (Telegraph * 2f));
                Main.EntitySpriteDraw(px, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(150, 220, 255) * a,
                    dir.ToRotation(), new Vector2(0f, 0.5f), new Vector2(2400f, 2f), SpriteEffects.None);
                return false;
            }
            Main.EntitySpriteDraw(px, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(220, 245, 255),
                Projectile.velocity.ToRotation(), new Vector2(1f, 0.5f), new Vector2(90f, 8f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Seashine Mine : ralentit et s'arrête en 2 s, explose 1 s plus tard en ai[0] Sea Prisms.</summary>
    public class SeashineMine : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.scale = 0.8f;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.95f;
            if (Projectile.timeLeft <= 60)
                Projectile.velocity = Vector2.Zero;
            Projectile.rotation += Projectile.velocity.Length() * 0.02f;
            Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.7f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int n = Math.Max(1, (int)Projectile.ai[0]);
            float start = Main.rand.NextFloat(MathHelper.TwoPi);
            for (int i = 0; i < n; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(7f, 0f).RotatedBy(start + MathHelper.TwoPi * i / n),
                    ModContent.ProjectileType<LanternSeaPrism>(), Dv.ProjDamage(98, 113, 127, 142), 0f, Main.myPlayer);
        }

        public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
    }

    public class LanternSeaPrism : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    public class LanternPrismShard : LanternSeaPrism
    {
    }

    /// <summary>Onde sonore (Revengeance, phase 2).</summary>
    public class LanternSoundWave : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 26;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.alpha = 60;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();

        public override Color? GetAlpha(Color lightColor) => Color.White * 0.85f;
    }

    /// <summary>
    /// Wiki : Lantern Shard.txt — invoque The Forbidden Lantern dans le Sunken Sea ; non consommable. Recette par WikiRecipes.
    /// </summary>
    public class LanternShard : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.rare = ItemRarityID.LightPurple;
            Item.useTime = Item.useAnimation = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
        }

        public override bool CanUseItem(Player player)
            => player.Calamity().ZoneSunkenSea && !NPC.AnyNPCs(ModContent.NPCType<TheForbiddenLantern>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                LanternSystem.Summon(player);
            return true;
        }
    }

    /// <summary>Victoire (Shatterite Ore), vue réduite, apparition naturelle.</summary>
    public class LanternSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedForbiddenLantern"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedForbiddenLantern");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();

        /// <summary>Apparaît « aussi près que possible de la géode au centre du Sunken Sea » : [choix] 25 blocs au-dessus du joueur.</summary>
        public static void Summon(Player player)
        {
            int type = ModContent.NPCType<TheForbiddenLantern>();
            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
        }

        /// <summary>Première victoire : « The walls of the Sunken Sea are shattering! » et filons de Shatterite Ore dans la Navystone.</summary>
        public static void Defeat()
        {
            bool first = !Downed;
            Downed = true;
            if (first && Main.netMode != NetmodeID.MultiplayerClient)
            {
                string msg = Language.GetTextValue("Mods.CalamityFandom.NPCs.TheForbiddenLantern.Shattering");
                if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(msg, 70, 130, 255);
                else
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(msg), new Color(70, 130, 255));
                GenerateOre();
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        /// <summary>[choix] 1 tentative sur 2000 blocs du monde ; un filon là où tombe de la Navystone (pioche 200, WikiTile).</summary>
        public static int GenerateOre()
        {
            if (!ModContent.TryFind<ModTile>("CalamityFandom", "ShatteriteOreTile", out var ore))
                return 0;
            int navystone = ModContent.TileType<CalamityMod.Tiles.SunkenSea.Navystone>();
            int veins = 0, tries = Main.maxTilesX * Main.maxTilesY / 2000;
            for (int i = 0; i < tries; i++)
            {
                int x = WorldGen.genRand.Next(50, Main.maxTilesX - 50);
                int y = WorldGen.genRand.Next((int)Main.worldSurface, Main.maxTilesY - 200);
                Tile t = Main.tile[x, y];
                if (!t.HasTile || t.TileType != navystone)
                    continue;
                WorldGen.OreRunner(x, y, WorldGen.genRand.Next(3, 6), WorldGen.genRand.Next(3, 7), (ushort)ore.Type);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, x, y, 12);
                veins++;
            }
            return veins;
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            if (LanternVision.Timer <= 0)
                return;
            layers.Insert(0, new LegacyGameInterfaceLayer("CalamityFandom: Lantern Vision", () =>
            {
                LanternVision.Draw(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.Game));
        }

        public override void PostUpdateEverything()
        {
            if (LanternVision.Timer > 0)
                LanternVision.Timer--;
        }
    }

    /// <summary>Vue réduite à un cercle autour du joueur (phases 2 et 3).</summary>
    public static class LanternVision
    {
        public static int Timer;
        private static float radius;
        private static Texture2D hole;

        public static void Set(float tiles)
        {
            radius = tiles * 16f;
            Timer = 5;
        }

        public static void Draw(SpriteBatch sb)
        {
            if (hole == null || hole.IsDisposed)
            {
                const int size = 256;
                hole = new Texture2D(Main.instance.GraphicsDevice, size, size);
                var data = new Color[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size / 2f)) / (size / 2f);
                        float a = MathHelper.Clamp((d - 0.8f) / 0.2f, 0f, 1f);
                        data[y * size + x] = Color.Black * a;
                    }
                hole.SetData(data);
            }
            Texture2D px = TextureAssets.MagicPixel.Value;
            Vector2 c = Main.LocalPlayer.Center - Main.screenPosition;
            int r = (int)radius;
            var box = new Rectangle((int)c.X - r, (int)c.Y - r, r * 2, r * 2);
            int w = Main.screenWidth, h = Main.screenHeight;
            var black = Color.Black;
            sb.Draw(px, new Rectangle(-50, -50, w + 100, box.Top + 50), black);
            sb.Draw(px, new Rectangle(-50, box.Bottom, w + 100, h - box.Bottom + 50), black);
            sb.Draw(px, new Rectangle(-50, box.Top, box.Left + 50, box.Height), black);
            sb.Draw(px, new Rectangle(box.Right, box.Top, w - box.Right + 50, box.Height), black);
            sb.Draw(hole, box, Color.White);
        }
    }

    /// <summary>
    /// Apparition naturelle : dans le Sunken Sea dès qu'un boss mécanique est vaincu. [choix] 1 chance sur 36 000 par
    /// seconde de jeu… soit environ une fois par 10 minutes passées dans le Sunken Sea (vérifié une fois par seconde, 1/600).
    /// </summary>
    public class LanternNaturalSpawn : ModPlayer
    {
        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Main.GameUpdateCount % 60 != 0 || !Main.hardMode || !NPC.downedMechBossAny
                || !Player.Calamity().ZoneSunkenSea || NPC.AnyNPCs(ModContent.NPCType<TheForbiddenLantern>()) || Main.rand.Next(600) != 0)
                return;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.boss)
                    return;
            LanternSystem.Summon(Player);
        }
    }
}
