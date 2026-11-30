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

namespace CalamityFandom.Content.NPCs.Hydrogen
{
    /// <summary>
    /// Wiki : Hydrogen.txt — boss Hardmode du Sunken Sea (route élémentaire), peu de vie mais des projectiles très
    /// destructeurs : 1) bombes de son bouclier aux explosions de tailles diverses (les bombes rouillées et les obus coulent
    /// parfois sans exploser) ; il vise aussi les PNJ vivants des environs (sauf ceux du Sunken Sea) ; 2) des bulles annoncent
    /// la phase, et les bombes qui explosent lâchent des bulles qui montent ; 3) à 0 PV, lui et ses bombes clignotent en rouge,
    /// il rassemble l'hydrogène et explose : 9999 dégâts à tout ce qui est à moins de 1000 blocs. Expert : des Clams ;
    /// Death : téléportation. Invocation : balancer son arme sans arrêt pendant une minute dans le Sunken Sea.
    /// Choix : `docs/decisions.md`, lot du 30/11 (13).
    /// </summary>
    [AutoloadBossHead]
    public class Hydrogen : ModNPC
    {
        public const string TamingKey = "Hydrogen";
        private const int FinalCountdown = 3 * 60;

        // Valeurs propres (Dihydrogen Monoxide les remplace)
        protected virtual int[] LifeDv => new[] { 50000, 65000, 70440, 70440 };
        protected virtual int[] ContactDv => new[] { 100, 120, 140, 220 };
        protected virtual int[] BombDv => new[] { 200, 350, 370, 400 };
        protected virtual int[] ShellDv => new[] { 100, 110, 130, 140 };
        protected virtual int FinalDamage => 9999;
        protected virtual float FinalRadius => 1000 * 16f;
        protected virtual int TeleportRate => 600;
        protected virtual int BubbleFactor => 1;
        protected virtual Color FlashColor => Color.Red;
        protected virtual bool Spares(NPC other) => false;

        private ref float Phase => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        /// <summary>Compte à rebours de l'explosion finale (0 : pas commencée).</summary>
        private ref float Final => ref NPC.ai[2];

        private Player Target => Main.player[NPC.target];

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
            NPC.width = NPC.height = 120;
            NPC.lifeMax = 50000;
            NPC.damage = 100;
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
                Music = MusicID.OtherworldlyOcean;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(LifeDv[0], LifeDv[1], LifeDv[2], LifeDv[3]) * balance);
            NPC.damage = Dv.Dv(ContactDv[0], ContactDv[1], ContactDv[2], ContactDv[3]);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Hydrogen.Bestiary"));

        private float Speed => (Main.expertMode ? 1.1f : 1f) * (CalamityWorld.revenge ? 1.15f : 1f);

        public override bool CheckDead()
        {
            // Phase 3 : à 0 PV, il rassemble l'hydrogène avant d'exploser
            if (Final > 0f && Final >= FinalCountdown)
                return true;
            if (Final == 0f)
            {
                Final = 1f;
                NPC.life = 1;
                NPC.dontTakeDamage = true;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item117, NPC.Center);
            }
            NPC.life = Math.Max(1, NPC.life);
            return false;
        }

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (Final > 0f)
            {
                FinalBlast();
                return;
            }
            if (!Target.active || Target.dead)
            {
                NPC.velocity.Y -= 0.3f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.4f, 0.6f, 1f);
            Timer++;
            if (Phase == 0f)
                Phase = 1f;
            if (Phase == 1f && NPC.life < NPC.lifeMax / 2)
            {
                Phase = 2f;
                NPC.netUpdate = true;
                Bubbles(NPC.Center, 16 * BubbleFactor);
            }

            // Cible : le joueur, ou parfois un PNJ vivant des environs (pas ceux du Sunken Sea)
            Vector2 aim = Target.Center;
            if (Timer % 600 < 180)
            {
                NPC other = Main.npc.Where(n => n.active && n.whoAmI != NPC.whoAmI && !n.boss && n.lifeMax > 5 && n.Distance(NPC.Center) < 900f
                    && ModContent.GetModNPC(n.type)?.GetType().Namespace != "CalamityMod.NPCs.SunkenSea" && !Spares(n)).OrderBy(n => n.Distance(NPC.Center)).FirstOrDefault();
                if (other != null)
                    aim = other.Center;
            }
            Vector2 hover = Target.Center + new Vector2((float)Math.Sin(Timer * 0.02f) * 300f, -220f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (hover - NPC.Center) * 0.02f * Speed, 0.08f);

            if (Timer % (int)(70 / Speed) == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int kind = Main.rand.Next(3); // 0 bombe, 1 bombe rouillée, 2 obus
                int damage = kind == 2 ? Dv.ProjDamage(ShellDv[0], ShellDv[1], ShellDv[2], ShellDv[3]) : Dv.ProjDamage(BombDv[0], BombDv[1], BombDv[2], BombDv[3]);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (aim - NPC.Center).SafeNormalize(Vector2.UnitY) * 9f * Speed,
                    ModContent.ProjectileType<HydrogenBomb>(), damage, 0f, Main.myPlayer, kind, Phase * BubbleFactor);
            }
            if (Main.expertMode && Timer % 480 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<CalamityMod.NPCs.SunkenSea.Clam>());
            if (CalamityWorld.death && Timer % TeleportRate == TeleportRate / 2)
            {
                Bubbles(NPC.Center, 10);
                NPC.Center = Target.Center + Main.rand.NextVector2CircularEdge(420f, 300f);
                NPC.netUpdate = true;
            }
        }

        /// <summary>3 s de clignotement rouge, puis 9999 dégâts à tout à moins de 1000 blocs.</summary>
        private void FinalBlast()
        {
            NPC.velocity *= 0.9f;
            Final++;
            if (Main.rand.NextBool(2))
                Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2CircularEdge(400f, 400f), DustID.Cloud, (NPC.Center - (NPC.Center + Main.rand.NextVector2CircularEdge(400f, 400f))) * 0.02f, 100, default, 1.4f).noGravity = true;
            if (Final < FinalCountdown)
                return;
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 2f, Pitch = -0.6f }, NPC.Center);
            for (int i = 0; i < 200; i++)
                Dust.NewDustPerfect(NPC.Center, DustID.Torch, Main.rand.NextVector2Circular(40f, 40f), 0, default, 3f).noGravity = true;
            float radius = FinalRadius;
            foreach (var player in Main.ActivePlayers)
                if (player.whoAmI == Main.myPlayer && player.Distance(NPC.Center) < radius)
                    player.Hurt(Terraria.DataStructures.PlayerDeathReason.ByNPC(NPC.whoAmI), FinalDamage, 0, dodgeable: false);
            if (Main.netMode != NetmodeID.MultiplayerClient)
                foreach (var other in Main.ActiveNPCs)
                    if (other.whoAmI != NPC.whoAmI && !other.dontTakeDamage && other.Distance(NPC.Center) < radius)
                        other.SimpleStrikeNPC(FinalDamage, 0, noPlayerInteraction: true);
            NPC.dontTakeDamage = false;
            NPC.life = 0;
            NPC.HitEffect();
            NPC.checkDead();
        }

        public static void Bubbles(Vector2 at, int count)
        {
            SoundEngine.PlaySound(SoundID.Item85, at);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(new Terraria.DataStructures.EntitySource_Misc("Hydrogen"), at, Main.rand.NextVector2CircularEdge(5f, 5f),
                    ModContent.ProjectileType<HydrogenBubble>(), Dv.ProjDamage(40, 60, 70, 80), 0f, Main.myPlayer);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Wet, 20 * 60);

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow && Type == ModContent.NPCType<Hydrogen>())
                HydrogenSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Water, hit.HitDirection * 2f, -2f, 0, default, 1.4f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color color = Final > 0f && (int)(Final / 6) % 2 == 0 ? (Main.GameUpdateCount / 12 % 2 == 0 ? FlashColor : Color.Red) : Color.Lerp(drawColor, Color.White, 0.4f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, color, NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    public class HydrogenSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedHydrogen"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedHydrogen");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>
    /// Invocation : [choix] « swings their weapon for one minute » : une minute cumulée à attaquer (arme tenue en usage) dans
    /// le Sunken Sea, en Hardmode (la page ajoute des réserves de gaz percées : non faites).
    /// </summary>
    public class HydrogenSummon : ModPlayer
    {
        private int swinging;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || !Main.hardMode || !Player.Calamity().ZoneSunkenSea)
                return;
            if (Player.itemAnimation > 0 && Player.HeldItem.damage > 0)
                swinging++;
            if (swinging < 60 * 60 || NPC.AnyNPCs(ModContent.NPCType<Hydrogen>()))
                return;
            swinging = 0;
            int type = ModContent.NPCType<Hydrogen>();
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(Player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: Player.whoAmI, number2: type);
        }
    }

    /// <summary>
    /// Bombe d'Hydrogen. ai[0] : 0 bombe, 1 bombe rouillée, 2 obus ; ai[1] : phase. Les bombes rouillées et les obus coulent
    /// sans exploser une fois sur deux ; l'explosion casse les blocs ; en phase 2, elle lâche des bulles.
    /// </summary>
    public class HydrogenBomb : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bomb;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.timeLeft = 180;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            // [choix] Une sur deux des bombes rouillées et des obus est un raté qui coule
            Projectile.localAI[1] = Projectile.ai[0] > 0f && Main.rand.NextBool(2) ? 1f : 0f;
        }

        private bool Dud => Projectile.localAI[1] == 1f;

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + (Dud ? 0.3f : 0.12f), 12f);
            Projectile.rotation += 0.15f;
            if (!Dud && Main.rand.NextBool(3))
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);
        }

        public override Color? GetAlpha(Color lightColor) => Projectile.ai[0] == 1f ? new Color(170, 100, 60) : Projectile.ai[0] == 2f ? Color.Gray : lightColor;

        public override bool OnTileCollide(Vector2 oldVelocity) => true;

        public override void OnKill(int timeLeft)
        {
            if (Dud)
            {
                for (int i = 0; i < 6; i++)
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke);
                return;
            }
            // Tailles variées : rayon de 3 à 6 blocs
            int radius = Projectile.ai[0] == 2f ? 3 : Main.rand.Next(3, 7);
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 20 * radius; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2Circular(radius * 1.6f, radius * 1.6f), 0, default, 2f).noGravity = true;
            Projectile.Resize(radius * 32, radius * 32);
            Projectile.Damage();
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int cx = (int)(Projectile.Center.X / 16f), cy = (int)(Projectile.Center.Y / 16f);
                for (int x = cx - radius; x <= cx + radius; x++)
                    for (int y = cy - radius; y <= cy + radius; y++)
                        if (Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) <= radius && WorldGen.InWorld(x, y) && WorldGen.CanKillTile(x, y))
                            WorldGen.KillTile(x, y, noItem: Main.rand.NextBool(2));
            }
            if (Projectile.ai[1] >= 2f)
                Hydrogen.Bubbles(Projectile.Center, 4 * (int)(Projectile.ai[1] / 2f));
        }
    }

    /// <summary>Bulle d'Hydrogen : s'écarte puis remonte vers la surface.</summary>
    public class HydrogenBubble : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Bubble;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile.velocity.X *= 0.98f;
            Projectile.velocity.Y = Math.Max(Projectile.velocity.Y - 0.08f, -4f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Wet, 600);
    }
}

namespace CalamityFandom.Content.NPCs.Hydrogen
{
    /// <summary>
    /// Wiki : Dihydrogen Monoxide.txt — Hydrogen en plus fort (« secret boss » optionnel de la route élémentaire) : vie, dégâts,
    /// défense 48, réduction des dégâts 40 % ; dix fois plus de bulles ; il épargne l'Angler (« they drink tea every
    /// thursday ») ; explosion finale de 19 998 sur 2000 blocs, clignote rouge et bleu ; Death : téléportation très rapide.
    /// Invocation : cinq minutes à attaquer dans le Sunken Sea (« More Sunkener Sea » n'existe pas), après Hydrogen. Butin de
    /// la page : objets sans page (Better Sea Prism, Surf Clam but Better...) ; une pièce de cuivre.
    /// </summary>
    [AutoloadBossHead]
    public class DihydrogenMonoxide : Hydrogen
    {
        public new const string TamingKey = "Dihydrogen Monoxide";

        public override string Texture => "CalamityFandom/Content/NPCs/Hydrogen/DihydrogenMonoxide";
        public override string BossHeadTexture => "CalamityFandom/Content/NPCs/Hydrogen/DihydrogenMonoxide_Head_Boss";

        protected override int[] LifeDv => new[] { 100000, 130000, 140880, 140880 };
        protected override int[] ContactDv => new[] { 200, 240, 280, 440 };
        protected override int[] BombDv => new[] { 400, 700, 740, 800 };
        protected override int[] ShellDv => new[] { 200, 220, 260, 280 };
        protected override int FinalDamage => 19998;
        protected override float FinalRadius => 2000 * 16f;
        protected override int TeleportRate => 90;
        protected override int BubbleFactor => 10;
        protected override Color FlashColor => Color.Blue;
        protected override bool Spares(NPC other) => other.type == NPCID.Angler;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.defense = 48;
            NPC.Calamity().DR = 0.4f;
            NPC.value = 1;
        }
    }

    /// <summary>[choix] Cinq minutes cumulées à attaquer dans le Sunken Sea, une fois Hydrogen vaincu.</summary>
    public class DihydrogenSummon : ModPlayer
    {
        private int swinging;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || !HydrogenSystem.Downed || !Player.Calamity().ZoneSunkenSea)
                return;
            if (Player.itemAnimation > 0 && Player.HeldItem.damage > 0)
                swinging++;
            int type = ModContent.NPCType<DihydrogenMonoxide>();
            if (swinging < 5 * 60 * 60 || NPC.AnyNPCs(type))
                return;
            swinging = 0;
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(Player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: Player.whoAmI, number2: type);
        }
    }
}
