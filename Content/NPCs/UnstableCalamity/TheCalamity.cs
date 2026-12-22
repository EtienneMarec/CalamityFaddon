using System;
using System.IO;
using CalamityMod;
using CalamityFandom.Common.Taming;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using OgsculeItem = CalamityFandom.Content.Items.Weapons.Typeless.Ogscule;

namespace CalamityFandom.Content.NPCs.UnstableCalamity
{
    /// <summary>
    /// Wiki: The Calamity.txt — first "challenge" (before Hardmode), summoned anywhere by right-clicking
    /// the Awakening: 22 HP, immune to everything, motionless; defeated when the players have survived 1:30. Contact without damage,
    /// deadly lasers (through invincibility frames, death prevention and god mode). Phase 1: 2 Dark Veins
    /// at random spots shoot a fan of Death Lasers. Phase 2: telegraphed Calamity Lasers (faster)
    /// replace the Dark Veins, the eye shoots Death Lasers at the nearest player, Darkscules float around
    /// the player and explode into Calamity Lasers (right away if they get close). Lines from the page; loot: Calamitous
    /// Certificate (set here, see ModifyNPCLoot). Secret Encounter (Finality, Shimmer, Unknown Space): TODO.
    /// [choix] Phase 2 at 45 s ("Things are about to get Calamitous!"); pace: Dark Veins every 2.5 s (5 lasers over
    /// 60°), then 2 telegraphed Calamity Lasers every 1.5 s (0.67 s warning, 16 px/frame), a Death Laser from the eye every
    /// 50 frames, 3 Darkscules every 2 s at 15-28 blocks from the player; sprite at 0.6 scale (1000 px tall), the eye
    /// in the center; Terraria's Boss 3 music (Trivia: "Stained Smeared Calamity").
    /// Taming [choix, to be validated] (missing from the Taming page): "Is that... me?" in front of an Ogscule: hold one within
    /// 50 blocks, 30 cumulative s, like the Unstable Calamity.
    /// </summary>
    [AutoloadBossHead]
    public class TheCalamity : ModNPC
    {
        public const string TamingKey = "The Calamity";
        public const int Phase2Start = 45 * 60, VictoryAt = 90 * 60;
        public const float DrawScale = 0.6f;
        /// <summary>Position of the eye in the sprite (380 x 1000).</summary>
        private static readonly Vector2 Eye = new Vector2(160f, 355f);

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
            NPC.width = NPC.height = 40;
            NPC.lifeMax = 22;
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
                Music = MusicID.Boss3;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.TheCalamity.Bestiary"));

        public override bool CheckActive() => false;
        public override bool? CanBeHitByItem(Player player, Item item) => false;
        public override bool? CanBeHitByProjectile(Projectile projectile) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        private static void Say(string key) => UnstableCalamity.Say(nameof(TheCalamity), key);

        public override void AI()
        {
            if (NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                NPC.lifeMax = NPC.life = 22;
                NPC.TargetClosest(false);
                if (Server)
                {
                    NPC.Center = Main.player[NPC.target].Center - new Vector2(0f, 260f);
                    NPC.netUpdate = true;
                    Say("Summon");
                }
            }
            NPC.velocity = Vector2.Zero;
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            bool anyoneAlive = false;
            foreach (Player p in Main.ActivePlayers)
                anyoneAlive |= !p.dead;
            if (!anyoneAlive || target.dead || !target.active)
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
            Lighting.AddLight(NPC.Center, 0.9f, 0.05f, 0.05f);
            if (!Server)
                return;
            if (t == 25 * 60)
                Say("Q25");
            else if (t == Phase2Start)
                Say("Q45");
            else if (t == 60 * 60)
                Say("Q60");
            Ogscules();
            if (t >= VictoryAt)
            {
                Say("Defeat");
                NPC.dontTakeDamage = false;
                NPC.StrikeInstantKill();
                return;
            }
            if (t < Phase2Start)
            {
                if (t % 150 == 30)
                    for (int i = 0; i < 2; i++)
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(320f, 480f), Vector2.Zero,
                            ModContent.ProjectileType<DarkVein>(), 0, 0f, Main.myPlayer, UnstableLaser.Death);
                return;
            }
            int c = t - Phase2Start;
            if (c % 90 == 0)
                for (int i = 0; i < 2; i++)
                {
                    Vector2 from = target.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(500f, 650f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), from, Vector2.Zero, ModContent.ProjectileType<CalamityLaserWarning>(), 0, 0f, Main.myPlayer,
                        (target.Center - from).ToRotation());
                }
            if (c % 50 == 25)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(target.Center) * 8f, ModContent.ProjectileType<UnstableLaser>(),
                    0, 0f, Main.myPlayer, UnstableLaser.Death);
                ServerSound.Play(SoundID.Item33, NPC.Center);
            }
            if (c % 120 == 60)
                for (int i = 0; i < 3; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(15 * 16f, 28 * 16f),
                        Main.rand.NextVector2Circular(1f, 1f), ModContent.ProjectileType<UnstableDarkscule>(), 0, 0f, Main.myPlayer, 1f);
        }

        /// <summary>"Is that... me?" (once per fight) and Taming: a player holds an Ogscule within 50 blocks.</summary>
        private void Ogscules()
        {
            bool holding = false;
            foreach (Player p in Main.ActivePlayers)
                holding |= !p.dead && p.HeldItem.type == ModContent.ItemType<OgsculeItem>() && p.Distance(NPC.Center) < 50 * 16f;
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

        public override void OnKill()
        {
            TheCalamitySystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref int potionType) => potionType = ItemID.None;

        // [technique] The infobox name is HTML ("thecalamity" font): gen_loot.py does not read it, loot set here
        public override void ModifyNPCLoot(NPCLoot npcLoot)
            => npcLoot.Add(Terraria.GameContent.ItemDropRules.ItemDropRule.Common(ModContent.ItemType<Items.Misc.CalamitousCertificate>()));

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 sway = new Vector2((float)Math.Sin(Main.GlobalTimeWrappedHourly * 1.3f) * 3f, 0f);
            spriteBatch.Draw(tex, NPC.Center - screenPos + sway, null, Color.White, 0f, Eye, DrawScale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Dark Vein of The Calamity: appears, aims at the nearest player and shoots 5 Death Lasers over 60°.</summary>
    public class DarkVein : UnstableSingularity
    {
        protected override int Count => 5;
        protected override float Arc => MathHelper.Pi / 3f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 24;
            Projectile.height = 48;
        }
    }

    /// <summary>Telegraphed Calamity Laser (phase 2 of The Calamity): warning line 40 frames, then laser at 16 px/frame (ai0: angle).</summary>
    public class CalamityLaserWarning : ModProjectile
    {
        public const int Warning = 40;
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Warning;
            Projectile.penetrate = -1;
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.ai[0].ToRotationVector2() * 16f,
                ModContent.ProjectileType<UnstableLaser>(), 0, 0f, Main.myPlayer, UnstableLaser.Calamity);
            ServerSound.Play(SoundID.Item33, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = 1f - Projectile.timeLeft / (float)Warning;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                new Color(255, 30, 30, 0) * (0.3f + 0.5f * fade), Projectile.ai[0], new Vector2(0f, 0.5f), new Vector2(1400f, 2f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>The Calamity defeated at least once ("All other challenges are able to be summoned": pending).</summary>
    public class TheCalamitySystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedTheCalamity"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedTheCalamity");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }
}
