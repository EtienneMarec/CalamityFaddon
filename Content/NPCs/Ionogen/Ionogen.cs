using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Ionogen
{
    /// <summary>
    /// Wiki : Ionogen.txt — boss Hardmode de la Sulphurous Sea (route élémentaire). Mécanique de « capacité » : les dégâts reçus
    /// pendant chaque fenêtre de 2 s (1,33 s en Expert) fixent sa réduction des dégâts pour la suivante (0, 20, 40 ou
    /// 100 %) et débloquent ses attaques ; à 100 % il tombe mort. Pendant tout le combat, l'eau électrifiée tue les joueurs
    /// et PNJ qui la touchent. Batteries en orbite tirées sur le joueur, éclairs au sol ; à 20 % : gerbes d'acide de
    /// batterie et arcs électriques ; à 40 % : il s'enflamme et fonce sans bien tourner, impulsions qui attirent le joueur,
    /// éclairs plus fréquents. Pas de colère, on peut l'emmener hors du biome. Death : se téléporte. Seuils et valeurs
    /// choisis : `docs/decisions.md`, lot du 30/11 (6). Butin par WikiLoot (infobox).
    /// </summary>
    [AutoloadBossHead]
    public class Ionogen : ModNPC
    {
        public const string TamingKey = "Ionogen";

        /// <summary>[choix] Seuils de la capacité : part de la vie maximale reçue dans une fenêtre.</summary>
        public const float Level1Share = 0.015f, Level2Share = 0.03f, Level3Share = 0.08f;

        private const int BatteryCount = 4;

        // ai[0] : niveau (0 à 3) ; ai[1] : minuteur d'attaque ; ai[2] : minuteur de fenêtre ; ai[3] : ruée (images restantes)
        private ref float Level => ref NPC.ai[0];
        private ref float AttackTimer => ref NPC.ai[1];
        private ref float WindowTimer => ref NPC.ai[2];
        private ref float ChargeTime => ref NPC.ai[3];

        private int damageInWindow;
        private int batteriesLeft = BatteryCount;
        private int teleportTimer;

        private Player Target => Main.player[NPC.target];

        private int Window => Main.expertMode ? 80 : 120;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<PearlAura>(), ModContent.BuffType<Buffs.ExoFreeze>(), BuffID.Electrified })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 110;
            NPC.height = 110;
            NPC.lifeMax = 50000;
            NPC.damage = 70;
            NPC.defense = 24;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit5;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.value = Item.buyPrice(gold: 20) / 5;
            NPC.npcSlots = 10f;
            if (!Main.dedServ)
                Music = MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(50000, 60000, 65600, 65600) * balance);
            NPC.damage = Dv.Dv(70, 130, 145, 172);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Ionogen.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(batteriesLeft);
            writer.Write(teleportTimer);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            batteriesLeft = reader.ReadInt32();
            teleportTimer = reader.ReadInt32();
        }

        /// <summary>Réduction des dégâts du niveau en cours.</summary>
        public float CurrentDR => Level switch { 1f => 0.2f, 2f => 0.4f, >= 3f => 1f, _ => 0f };

        private float SpeedMult => (CalamityWorld.revenge ? 1.15f : 1f) * (CalamityWorld.death ? 1.1f : 1f);

        /// <summary>Dégâts de projectile selon la difficulté (normal, Expert, Revengeance, Death), divisés comme le jeu les multiplie.</summary>
        private static int ProjDamage(int normal, int expert, int rev, int death) => Dv.ProjDamage(normal, expert, rev, death);

        public override void AI()
        {
            NPC.TargetClosest(false);
            if (!Target.active || Target.dead)
            {
                NPC.velocity.Y -= 0.3f;
                if (NPC.timeLeft > 120)
                    NPC.timeLeft = 120;
                return;
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 0.3f, 0.6f, 1f);
            ElectrifyWater();
            UpdateCapacitance();
            if (Level >= 3f)
                return;

            Vector2 toTarget = Target.Center - NPC.Center;
            float distance = toTarget.Length();
            Vector2 direction = toTarget.SafeNormalize(Vector2.UnitY);
            AttackTimer++;

            if (Level >= 2f)
            {
                // 40 % : enflammé, il fonce sur le joueur et tourne mal
                NPC.velocity = Vector2.Lerp(NPC.velocity, direction * 14f * SpeedMult, 0.025f);
                if (Main.rand.NextBool(2))
                    Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Electric, -NPC.velocity.X * 0.3f, -NPC.velocity.Y * 0.3f, 100, default, 1.4f).noGravity = true;
                if (AttackTimer % 150 == 0)
                    Pulse();
            }
            else
                NPC.velocity = Vector2.Lerp(NPC.velocity, direction * Math.Min(4f, distance / 120f) * SpeedMult, 0.05f);

            // Batteries tirées une à une (une revient toutes les 2 s)
            if (AttackTimer % (Level >= 1f ? 70 : 100) == 0 && batteriesLeft > 0)
                FireBattery(direction);
            if (AttackTimer % 120 == 0 && batteriesLeft < BatteryCount)
                batteriesLeft++;
            // Éclairs au sol, plus fréquents à 40 %
            int strikeRate = Level >= 2f ? 45 : 120;
            if (AttackTimer % strikeRate == 0)
                Strike(Target.Center.X + Main.rand.NextFloat(-500f, 500f));
            if (Level >= 1f)
            {
                if (AttackTimer % 200 == 100)
                    AcidBurst();
                if (AttackTimer % 90 == 45)
                    RandomArcs();
            }
            // Death : téléportation
            if (CalamityWorld.death && ++teleportTimer >= 600)
            {
                teleportTimer = 0;
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Electric, 0f, 0f, 100, default, 1.5f);
                NPC.Center = Target.Center + Main.rand.NextVector2CircularEdge(500f, 350f);
                NPC.velocity = Vector2.Zero;
                NPC.netUpdate = true;
            }
            NPC.rotation = NPC.velocity.X * 0.03f;
        }

        /// <summary>Capacité : fin de fenêtre → nouveau niveau selon les dégâts reçus ; à 100 %, il tombe mort.</summary>
        private void UpdateCapacitance()
        {
            NPC.Calamity().DR = CurrentDR >= 1f ? 0.999f : CurrentDR;
            if (++WindowTimer < Window)
                return;
            WindowTimer = 0f;
            float share = damageInWindow / (float)NPC.lifeMax;
            damageInWindow = 0;
            float newLevel = share >= Level3Share ? 3f : share >= Level2Share ? 2f : share >= Level1Share ? 1f : 0f;
            if (newLevel != Level)
            {
                Level = newLevel;
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item93 with { Pitch = -0.3f + 0.2f * Level }, NPC.Center);
            }
            if (Level >= 3f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                // « Eventually drops dead, ending the fight »
                NPC.dontTakeDamage = false;
                NPC.life = 0;
                NPC.HitEffect();
                NPC.checkDead();
            }
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => damageInWindow += damageDone;

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => damageInWindow += damageDone;

        /// <summary>« Electrifies and instantly kills any players or NPCs in contact with water for the entire fight ».</summary>
        private void ElectrifyWater()
        {
            foreach (var player in Main.ActivePlayers)
            {
                if (player.dead || !player.wet || player.lavaWet || player.honeyWet || player.Distance(NPC.Center) > 4000f)
                    continue;
                if (player.whoAmI == Main.myPlayer && !player.immune)
                {
                    player.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), player.statLifeMax2 * 2, 0, dodgeable: false);
                    player.AddBuff(BuffID.Electrified, 20 * 60);
                }
            }
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (var other in Main.ActiveNPCs)
            {
                if (other.whoAmI == NPC.whoAmI || !other.wet || other.boss || other.dontTakeDamage || other.Distance(NPC.Center) > 4000f)
                    continue;
                other.StrikeInstantKill();
            }
        }

        private void FireBattery(Vector2 direction)
        {
            batteriesLeft--;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            float angle = MathHelper.TwoPi * batteriesLeft / BatteryCount + Main.GlobalTimeWrappedHourly;
            Vector2 from = NPC.Center + angle.ToRotationVector2() * 90f;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), from, (Target.Center - from).SafeNormalize(direction) * 11f * SpeedMult,
                ModContent.ProjectileType<IonogenBattery>(), ProjDamage(46, 80, 96, 108), 0f, Main.myPlayer);
            SoundEngine.PlaySound(SoundID.Item28, from);
        }

        /// <summary>Éclair qui frappe le sol : avertissement d'une seconde, puis la colonne.</summary>
        private void Strike(float x)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            // [choix] Mode normal (pas de valeur sur la page) : 200
            int damage = CalamityWorld.death ? 6666 : CalamityWorld.revenge ? 500 : Main.expertMode ? 300 : 200;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(x, Target.Center.Y), Vector2.Zero, ModContent.ProjectileType<IonogenStrike>(),
                ProjDamage(damage, damage, damage, damage), 0f, Main.myPlayer);
        }

        /// <summary>Gerbe d'acide de batterie (comme une Toxic Minnow) : 12 gouttes dans toutes les directions.</summary>
        private void AcidBurst()
        {
            SoundEngine.PlaySound(SoundID.Item111, NPC.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int i = 0; i < 12; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 12f).ToRotationVector2() * 7f * SpeedMult,
                    ModContent.ProjectileType<IonogenAcid>(), ProjDamage(42, 54, 78, 112), 0f, Main.myPlayer);
        }

        /// <summary>Arcs électriques dans des directions au hasard.</summary>
        private void RandomArcs()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int damage = CalamityWorld.death ? 6666 : CalamityWorld.revenge ? 500 : Main.expertMode ? 300 : 200;
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Unit() * 16f, ModContent.ProjectileType<IonogenArc>(),
                    ProjDamage(damage / 2, damage / 2, damage / 2, damage / 2), 0f, Main.myPlayer);
        }

        /// <summary>Impulsion électromagnétique : attire le joueur pendant une demi-seconde.</summary>
        private void Pulse()
        {
            SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
            for (int i = 0; i < 40; i++)
                Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2CircularEdge(300f, 300f), DustID.Electric, Vector2.Zero, 100, default, 1.2f).noGravity = true;
            foreach (var player in Main.ActivePlayers)
                if (player.Distance(NPC.Center) < 900f)
                    player.velocity += player.DirectionTo(NPC.Center) * 7f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Electrified, 20 * 60);

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                IonogenSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Electric, hit.HitDirection * 2f, -2f, 100, default, 1.2f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            // Batteries en orbite
            Texture2D battery = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/Ionogen/IonogenBattery").Value;
            for (int i = 0; i < batteriesLeft; i++)
            {
                float angle = MathHelper.TwoPi * i / BatteryCount + Main.GlobalTimeWrappedHourly;
                spriteBatch.Draw(battery, NPC.Center + angle.ToRotationVector2() * 90f - screenPos, null, Color.White, angle, battery.Size() / 2f, 1.2f, SpriteEffects.None, 0f);
            }
            // Halo selon le niveau de capacité
            Color glow = Level switch { 1f => new Color(120, 200, 255), 2f => new Color(255, 160, 60), _ => Color.White };
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, glow, 0.6f), NPC.rotation, tex.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Ionogen est-il vaincu dans ce monde (sauvegardé).</summary>
    public class IonogenSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedIonogen"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedIonogen");

        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);

        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    /// <summary>
    /// Invocation (page : « fishing in the Sulphurous Sea without any bait, during a Thunderstorm, after the Angler has been
    /// fed to the Trasher »). [choix] Le jeu ne permet pas de pêcher sans appât : une prise sur dix dans la Sulphurous Sea
    /// pendant un orage en Hardmode fait sortir Ionogen ; la condition du Trasher n'est pas faite.
    /// </summary>
    public class IonogenFishing : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (!Main.hardMode || attempt.inLava || attempt.inHoney || !Main.IsItStorming || !Player.Calamity().ZoneSulphur
                || NPC.AnyNPCs(ModContent.NPCType<Ionogen>()) || !Main.rand.NextBool(10))
                return;
            npcSpawn = ModContent.NPCType<Ionogen>();
            itemDrop = -1;
        }
    }

    /// <summary>Batterie tirée par Ionogen : file tout droit, Electrified 3 s.</summary>
    public class IonogenBattery : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Ionogen/IonogenBattery";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.scale = 1.2f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 0f, 0f, 100, default, 0.8f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Electrified, 180);
    }

    /// <summary>Goutte d'acide de batterie : retombe, Irradiated 3 s ([choix] l'acide de la Sulphurous Sea).</summary>
    public class IonogenAcid : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 10f);
            var dust = Dust.NewDustPerfect(Projectile.Center, DustID.GreenTorch, Vector2.Zero, 100, default, 1.4f);
            dust.noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Irradiated>(), 180);
    }

    /// <summary>Arc électrique : file loin en zigzag, traverse les blocs.</summary>
    public class IonogenArc : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 80;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (Projectile.timeLeft % 8 == 0)
                Projectile.velocity = Projectile.velocity.RotatedByRandom(0.6f);
            Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Vector2.Zero, 0, default, 1.2f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Electrified, 180);
    }

    /// <summary>
    /// Éclair d'Ionogen : ligne d'avertissement pendant 1 s à l'abscisse visée, puis colonne de foudre de 30 blocs jusqu'au
    /// sol (0,25 s).
    /// </summary>
    public class IonogenStrike : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private const int Warning = 60;
        private const int Bolt = 15;

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30 * 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Warning + Bolt;
        }

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft <= Bolt;

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                // Le bas de la colonne sur le premier bloc sous la cible
                int x = (int)(Projectile.Center.X / 16f), y = (int)(Projectile.Center.Y / 16f);
                for (int k = 0; k < 60 && !WorldGen.SolidTile(x, y); k++)
                    y++;
                Projectile.position.Y = y * 16f - Projectile.height;
            }
            bool striking = Projectile.timeLeft <= Bolt;
            if (Projectile.timeLeft == Bolt)
                SoundEngine.PlaySound(SoundID.Thunder, Projectile.Bottom);
            for (int i = 0; i < (striking ? 12 : 2); i++)
            {
                var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 0f, 0f, striking ? 0 : 150, default,
                    striking ? 1.6f : 0.6f);
                dust.noGravity = true;
                dust.velocity *= 0.2f;
            }
            if (striking)
                Lighting.AddLight(Projectile.Center, 0.6f, 0.8f, 1f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Electrified, 300);
    }
}
