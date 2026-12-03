using System;
using System.IO;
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
    /// Wiki : The Calamity.txt — premier « challenge » (avant le Hardmode), appelé n'importe où par un clic droit sur
    /// l'Awakening : 22 PV, insensible à tout, immobile ; vaincu quand les joueurs ont survécu 1:30. Contact sans dégâts,
    /// lasers mortels (à travers les frames d'invincibilité, la prévention de mort et le mode dieu). Phase 1 : 2 Dark Veins
    /// à des endroits au hasard tirent un éventail de Death Lasers. Phase 2 : des Calamity Lasers annoncés (plus rapides)
    /// remplacent les Dark Veins, l'œil tire des Death Lasers sur le joueur le plus proche, des Darkscules flottent autour
    /// du joueur et explosent en Calamity Lasers (tout de suite s'il s'approche). Répliques de la page ; butin : Calamitous
    /// Certificate (posé ici, voir ModifyNPCLoot). Secret Encounter (Finality, Shimmer, Unknown Space) : TODO.
    /// [choix] Phase 2 à 45 s (« Things are about to get Calamitous! ») ; rythme : Dark Veins toutes les 2,5 s (5 lasers sur
    /// 60°), puis 2 Calamity Lasers annoncés toutes les 1,5 s (0,67 s d'alerte, 16 px/image), un Death Laser de l'œil toutes
    /// les 50 images, 3 Darkscules toutes les 2 s à 15-28 blocs du joueur ; sprite à l'échelle 0,6 (1000 px de haut), l'œil
    /// au centre ; musique Boss 3 de Terraria (Trivia : « Stained Smeared Calamity »).
    /// Taming [choix, à valider] (absent de la page Taming) : « Is that... me? » devant un Ogscule : en tenir un à moins de
    /// 50 blocs, 30 s cumulées, comme l'Unstable Calamity.
    /// </summary>
    [AutoloadBossHead]
    public class TheCalamity : ModNPC
    {
        public const string TamingKey = "The Calamity";
        public const int Phase2Start = 45 * 60, VictoryAt = 90 * 60;
        public const float DrawScale = 0.6f;
        /// <summary>Position de l'œil dans le sprite (380 x 1000).</summary>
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
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(target.Center) * 8f, ModContent.ProjectileType<UnstableLaser>(),
                    0, 0f, Main.myPlayer, UnstableLaser.Death);
                SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
            }
            if (c % 120 == 60)
                for (int i = 0; i < 3; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(15 * 16f, 28 * 16f),
                        Main.rand.NextVector2Circular(1f, 1f), ModContent.ProjectileType<UnstableDarkscule>(), 0, 0f, Main.myPlayer, 1f);
        }

        /// <summary>« Is that... me? » (une fois par combat) et Taming : un joueur tient un Ogscule à moins de 50 blocs.</summary>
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

        // [technique] Le nom de l'infobox est du HTML (police « thecalamity ») : gen_loot.py ne la lit pas, butin posé ici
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

    /// <summary>Dark Vein de The Calamity : apparaît, vise le joueur le plus proche et tire 5 Death Lasers sur 60°.</summary>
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

    /// <summary>Calamity Laser annoncé (phase 2 de The Calamity) : trait d'alerte 40 images, puis laser à 16 px/image (ai0 : angle).</summary>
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
            SoundEngine.PlaySound(SoundID.Item33, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = 1f - Projectile.timeLeft / (float)Warning;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                new Color(255, 30, 30, 0) * (0.3f + 0.5f * fade), Projectile.ai[0], new Vector2(0f, 0.5f), new Vector2(1400f, 2f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>The Calamity vaincue au moins une fois (« All other challenges are able to be summoned » : en attente).</summary>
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
