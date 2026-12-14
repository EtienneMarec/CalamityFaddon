using System;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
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
using Terraria.ObjectData;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Olistene
{
    /// <summary>
    /// Wiki : Aetherial Guardian_ Olistene.txt — boss de Caelus, d'avant le premier boss mécanique, invoqué en mettant un Rotting
    /// Eyeball dans le Luminous Altar (au centre de Caelus, sur l'Aetherial Diamond). Vole autour du joueur. Phase 1 : vol,
    /// ruée en semant des mines (3 Light Bolts) ; phase 2 (80 %, 85 % en Rev.) : Incandescent Light Spear (se divise en 4 / 6
    /// lances à tête chercheuse) et coups d'épée de près ; phase 3 (60 / 70 %) : Lightning Orb (3 / 2 éclairs), Light Spheres
    /// (3 / 4) qui tournent autour du joueur puis éclatent en croix ; phase 4 (40 / 55 %) : ruée et Light Portal (sbires) :
    /// elle n'attaque plus tant qu'il vit ; phase 5 (15 / 30 %) : seulement des coups d'épée à moyenne portée et deux salves de
    /// 3 Light Spears en demi-cercle. À 1 % : elle se change en planétoïde et fonce ; au premier bloc touché, le combat finit.
    /// Expert : salves de Light Spears pendant le vol, portail qui éclate en Light Bolts, +15 % de vitesse (+30 % en Rev.).
    /// Rev. : le portail tire des Light Bolts, deux Lightning Orbs. Butin : WikiLoot (infobox).
    /// [choix] Valeurs de vitesse, de cadence et de portée ; sbires du portail (Light Pod, Light Floater, Light Cluster) faits
    /// simples ; « Light Cluster » (« Worm AI ») : une boule qui fonce, sans corps ; sprites provisoires sauf Olistene et l'autel
    /// (tools/gen_olistene_assets.py). TODO : Radiant Paladin (PNJ de ville sans page), trophée, objet de lore.
    /// Taming [choix, à valider] (absente de la page Taming) : « gardienne » de Caelus : rester 45 s cumulées dans une pièce
    /// fermée (logement valide) de Caelus pendant le combat, sans la blesser.
    /// </summary>
    [AutoloadBossHead]
    public class Olistene : ModNPC
    {
        public const string TamingKey = "Aetherial Guardian, Olistene";
        public const int TamingSeconds = 45;

        private enum Attack { Fly, DashMines, Spear, Slashes, LightningOrb, Spheres, Portal, SemiSpears, Desperation }

        private Attack Current { get => (Attack)NPC.ai[0]; set => NPC.ai[0] = (float)value; }
        private ref float Timer => ref NPC.ai[1];
        private ref float Count => ref NPC.ai[2];
        private ref float Phase => ref NPC.ai[3];
        private Attack last = Attack.Fly;
        private float flyAngle;
        private int portal = -1;
        private bool ended;

        private Player Target => Main.player[NPC.target];
        private static bool Rev => CalamityWorld.revenge;
        /// <summary>« All attacks are 15% faster » (Expert), 30 % en Revengeance.</summary>
        private static float Speed => Rev ? 1.3f : Main.expertMode ? 1.15f : 1f;
        private int T(int ticks) => (int)(ticks / Speed);

        public static int MineDamage => Dv.ProjDamage(50, 75, 100, 125);
        public static int BoltDamage => Dv.ProjDamage(40, 75, 90, 100);
        public static int BigSpearDamage => Dv.ProjDamage(50, 75, 100, 125);
        public static int HomingDamage => Dv.ProjDamage(30, 54, 76, 90);
        public static int SlashDamage => Dv.ProjDamage(55, 76, 86, 100);
        public static int OrbDamage => Dv.ProjDamage(50, 90, 100, 130);
        public static int LightSpearDamage => Dv.ProjDamage(65, 65, 85, 100);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<PearlAura>(), ModContent.BuffType<LaRuga.Scorinfestation>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 90;
            NPC.height = 48;
            NPC.lifeMax = 30000;
            NPC.damage = 50;
            NPC.defense = 15;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath7;
            NPC.value = Item.sellPrice(gold: 25);
            NPC.npcSlots = 10f;
            NPC.Calamity().DR = 0.15f;
            if (!Main.dedServ)
                Music = MusicID.Boss3;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(30000, 50000, 60000, 60000) * balance);
            NPC.damage = Mechawyrm.MechawyrmHead.Boost(50, 0.22f);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Olistene.Bestiary"),
            });

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)last);
            writer.Write(flyAngle);
            writer.Write((short)portal);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            last = (Attack)reader.ReadByte();
            flyAngle = reader.ReadSingle();
            portal = reader.ReadInt16();
        }

        /// <summary>Phase d'après la vie (seuils de la page, normal / Revengeance).</summary>
        private int PhaseFor(float life) =>
            life < (Rev ? 0.30f : 0.15f) ? 5 : life < (Rev ? 0.55f : 0.40f) ? 4 : life < (Rev ? 0.70f : 0.60f) ? 3 : life < (Rev ? 0.85f : 0.80f) ? 2 : 1;

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target == Main.maxPlayers || Target.dead || !Target.active)
                NPC.TargetClosest();
            if (Target.dead || !Target.active)
            {
                NPC.velocity.Y -= 0.4f;
                if (NPC.timeLeft > 60)
                    NPC.timeLeft = 60;
                return;
            }
            NPC.timeLeft = 1800;
            Lighting.AddLight(NPC.Center, 1f, 0.9f, 0.6f);
            if (Current != Attack.Desperation)
                Phase = PhaseFor(NPC.life / (float)NPC.lifeMax);
            NPC.spriteDirection = NPC.direction = Target.Center.X > NPC.Center.X ? 1 : -1;
            Timer++;
            switch (Current)
            {
                case Attack.Fly: Fly(); break;
                case Attack.DashMines: DashMines(); break;
                case Attack.Spear: Spear(); break;
                case Attack.Slashes: Slashes(Phase >= 5 ? 220f : 120f); break;
                case Attack.LightningOrb: LightningOrbAttack(); break;
                case Attack.Spheres: Spheres(); break;
                case Attack.Portal: PortalAttack(); break;
                case Attack.SemiSpears: SemiSpears(); break;
                case Attack.Desperation: Desperation(); break;
            }
        }

        private void Next(Attack a)
        {
            last = Current == Attack.Fly ? last : Current;
            Current = a;
            Timer = 0;
            Count = 0;
            NPC.netUpdate = true;
        }

        private void Hover(float distance, float speed)
        {
            flyAngle += 0.02f * Speed;
            Vector2 spot = Target.Center + flyAngle.ToRotationVector2() * distance;
            Vector2 want = (spot - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, NPC.Distance(spot) / 12f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.1f);
        }

        private void Shoot(Vector2 at, Vector2 velocity, int type, int damage, float ai0 = 0f, float ai1 = 0f)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), at, velocity, type, damage, 0f, Main.myPlayer, ai0, ai1);
        }

        /// <summary>« Flies around the player for 3 (1.5) seconds » ; Expert : salve de Light Spears toutes les 1 / 0,75 / 0,5 s.</summary>
        private void Fly()
        {
            Hover(380f, 14f * Speed);
            if (Main.expertMode && Phase < 5)
            {
                int every = Dv.Dv(60, 60, 45, 30);
                if ((int)Timer % every == 0)
                    for (int i = -1; i <= 1; i++)
                        Shoot(NPC.Center, NPC.DirectionTo(Target.Center).RotatedBy(0.25f * i) * 9f, ModContent.ProjectileType<LightSpear>(), LightSpearDamage);
            }
            if (Timer < (Rev ? 90 : 180))
                return;
            var pool = Phase >= 5 ? new[] { Attack.Slashes, Attack.SemiSpears } : new[] { Attack.DashMines }
                .Concat(Phase >= 2 ? new[] { Attack.Spear, Attack.Slashes } : Array.Empty<Attack>())
                .Concat(Phase >= 3 ? new[] { Attack.LightningOrb, Attack.Spheres } : Array.Empty<Attack>())
                .Concat(Phase >= 4 ? new[] { Attack.Portal } : Array.Empty<Attack>()).ToArray();
            var choices = pool.Where(a => a != last).ToArray();
            Next(choices.Length > 0 ? choices[Main.rand.Next(choices.Length)] : pool[0]);
        }

        /// <summary>Ruée vers le joueur en semant des mines (3 Light Bolts après 3 / 2 s).</summary>
        private void DashMines()
        {
            if (Timer == 1)
            {
                NPC.velocity = NPC.DirectionTo(Target.Center) * 22f * Speed;
                SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
            }
            if ((int)Timer % 6 == 0 && Timer <= 42)
            {
                Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<OlisteneMine>(), MineDamage, Rev ? 120 : 180);
                SoundEngine.PlaySound(SoundID.Item33, NPC.Center);
            }
            if (Timer > 42)
                NPC.velocity *= 0.92f;
            if (Timer > T(70))
            {
                Count++;
                Timer = 0;
                if (Count >= 2)
                    Next(Attack.Fly);
            }
        }

        /// <summary>Incandescent Light Spear : se divise en 4 (6 en Expert) lances à tête chercheuse après 1,5 s.</summary>
        private void Spear()
        {
            Hover(320f, 10f);
            if (Timer == T(30))
            {
                Shoot(NPC.Center, NPC.DirectionTo(Target.Center) * 13f, ModContent.ProjectileType<IncandescentLightSpear>(), BigSpearDamage);
                SoundEngine.PlaySound(SoundID.Item84, NPC.Center);
            }
            if (Timer > T(110))
                Next(Attack.Fly);
        }

        /// <summary>Coups d'épée : elle s'approche puis frappe (courte portée ; moyenne en phase 5).</summary>
        private void Slashes(float range)
        {
            Vector2 toward = NPC.DirectionTo(Target.Center);
            if (NPC.Distance(Target.Center) > range * 0.8f)
                NPC.velocity = Vector2.Lerp(NPC.velocity, toward * 16f * Speed, 0.08f);
            else
                NPC.velocity *= 0.9f;
            if ((int)Timer % T(40) == 0 && NPC.Distance(Target.Center) < range + 80f)
            {
                Shoot(NPC.Center + toward * 40f, toward * (range > 150f ? 10f : 4f), ModContent.ProjectileType<OlisteneSlash>(), SlashDamage, range);
                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                Count++;
            }
            if (Count >= 4 || Timer > T(300))
                Next(Attack.Fly);
        }

        /// <summary>Lightning Orb (deux en Revengeance, de chaque côté) : 3 (2) éclairs vers le joueur.</summary>
        private void LightningOrbAttack()
        {
            Hover(360f, 9f);
            if (Timer == T(20))
            {
                Vector2 side = NPC.DirectionTo(Target.Center).RotatedBy(MathHelper.PiOver2) * 140f;
                foreach (int s in Rev ? new[] { -1, 1 } : new[] { 0 })
                    Shoot(NPC.Center + side * s, Vector2.Zero, ModContent.ProjectileType<LightningOrb>(), OrbDamage, Rev ? 2 : 3);
                SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
            }
            if (Timer > T(200))
                Next(Attack.Fly);
        }

        /// <summary>3 (4) Light Spheres qui tournent autour du joueur puis éclatent en 4 Light Bolts en croix.</summary>
        private void Spheres()
        {
            Hover(400f, 9f);
            if (Timer == T(20))
            {
                int n = Rev ? 4 : 3;
                for (int i = 0; i < n; i++)
                    Shoot(Target.Center, Vector2.Zero, ModContent.ProjectileType<LightSphere>(), BoltDamage, Target.whoAmI, MathHelper.TwoPi * i / n);
                SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
            }
            if (Timer > T(220))
                Next(Attack.Fly);
        }

        /// <summary>Ruée et Light Portal : elle n'attaque plus tant que le portail vit.</summary>
        private void PortalAttack()
        {
            if (Timer == 1)
            {
                NPC.velocity = NPC.DirectionTo(Target.Center) * 20f * Speed;
                SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
            }
            if (Timer == 30 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                portal = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<LightPortal>(), 0, NPC.whoAmI);
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item117, NPC.Center);
            }
            if (Timer > 30)
            {
                NPC.velocity *= 0.9f;
                Hover(500f, 6f);
            }
            bool alive = portal >= 0 && portal < Main.maxNPCs && Main.npc[portal].active && Main.npc[portal].type == ModContent.NPCType<LightPortal>();
            if (Timer > 40 && (!alive || Timer > 1200))
            {
                portal = -1;
                Next(Attack.Fly);
            }
        }

        /// <summary>Phase 5 : deux salves de 3 Light Spears en demi-cercle.</summary>
        private void SemiSpears()
        {
            Hover(300f, 8f);
            if (Timer == T(30) || Timer == T(70))
            {
                Vector2 aim = NPC.DirectionTo(Target.Center);
                for (int i = -1; i <= 1; i++)
                    Shoot(NPC.Center, aim.RotatedBy(MathHelper.PiOver4 * i) * 10f, ModContent.ProjectileType<LightSpear>(), LightSpearDamage);
                SoundEngine.PlaySound(SoundID.Item60, NPC.Center);
            }
            if (Timer > T(110))
                Next(Attack.Fly);
        }

        /// <summary>À 1 % : planétoïde qui fonce ; au premier bloc touché, le combat finit.</summary>
        private void Desperation()
        {
            NPC.dontTakeDamage = true;
            NPC.damage = NPC.defDamage * 2;
            if (Timer < 60)
            {
                NPC.velocity *= 0.9f;
                return;
            }
            if (Timer == 60)
            {
                NPC.velocity = NPC.DirectionTo(Target.Center) * 18f;
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }
            NPC.rotation += 0.2f;
            if (Main.netMode != NetmodeID.MultiplayerClient && (Collision.SolidCollision(NPC.position, NPC.width, NPC.height) || Timer > 600))
            {
                ended = true;
                NPC.dontTakeDamage = false;
                NPC.life = 0;
                NPC.HitEffect();
                NPC.checkDead();
            }
        }

        public override bool CheckDead()
        {
            if (ended || TamingSystem.TamingNow)
                return true;
            // « Once Olistene's health is at 1% » : elle ne meurt pas avant la fin de la ruée
            NPC.life = Math.Max(1, NPC.lifeMax / 100);
            NPC.dontTakeDamage = true;
            if (Current != Attack.Desperation)
                Next(Attack.Desperation);
            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<Vaporfied>(), 120);
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 30);
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                OlisteneSystem.SetDowned();
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.GreaterHealingPotion;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = Current == Attack.Desperation
                ? TextureAssets.Projectile[ProjectileID.Meteor1].Value
                : TextureAssets.Npc[Type].Value;
            float scale = Current == Attack.Desperation ? 2.5f : NPC.scale;
            var effects = NPC.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, Color.White, 0.6f),
                Current == Attack.Desperation ? NPC.rotation : 0f, tex.Size() / 2f, scale, effects, 0f);
            return false;
        }
    }

    /// <summary>Olistene vaincue (sauvegardé ; copié entre le monde et Caelus) : l'autel peut alors se casser.</summary>
    public class OlisteneSystem : ModSystem
    {
        public static bool Downed;

        public static void SetDowned()
        {
            Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedOlistene"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedOlistene");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }

    // ------------------------------------------------------------------ projectiles

    public abstract class OlisteneProjectile : ModProjectile
    {
        protected virtual int Size => 16;
        protected virtual int Life => 300;
        protected virtual float HolySeconds => 0.5f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = Size;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = Life;
            Projectile.penetrate = -1;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 250, 230, 200) * Projectile.Opacity;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) =>
            target.AddBuff(ModContent.BuffType<HolyFlames>(), (int)(HolySeconds * 60));

        protected void Spawn(Vector2 velocity, int type, int damage, float ai0 = 0f, float ai1 = 0f)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, velocity, type, damage, 0f, Main.myPlayer, ai0, ai1);
        }
    }

    public class LightBolt : OlisteneProjectile
    {
        protected override int Size => 14;

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            Lighting.AddLight(Projectile.Center, 0.8f, 0.7f, 0.4f);
        }
    }

    /// <summary>Mine : explose en 3 Light Bolts régulièrement espacés au bout de ai[0] images.</summary>
    public class OlisteneMine : OlisteneProjectile
    {
        protected override int Size => 24;
        protected override int Life => 600;

        public override void AI()
        {
            Projectile.rotation += 0.05f;
            if (++Projectile.localAI[0] < Projectile.ai[0])
                return;
            float start = Main.rand.NextFloat(MathHelper.TwoPi);
            for (int i = 0; i < 3; i++)
                Spawn((start + MathHelper.TwoPi * i / 3f).ToRotationVector2() * 7f, ModContent.ProjectileType<LightBolt>(), Olistene.BoltDamage);
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Projectile.Kill();
        }
    }

    public class IncandescentLightSpear : OlisteneProjectile
    {
        protected override int Size => 14;

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.localAI[0] < 90)
                return;
            int n = Main.expertMode ? 6 : 4;
            for (int i = 0; i < n; i++)
                Spawn((MathHelper.TwoPi * i / n).ToRotationVector2() * 6f, ModContent.ProjectileType<HomingLightSpear>(), Olistene.HomingDamage);
            SoundEngine.PlaySound(SoundID.Item93, Projectile.Center);
            Projectile.Kill();
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);
            target.AddBuff(BuffID.OnFire, 120);
        }
    }

    public class HomingLightSpear : OlisteneProjectile
    {
        protected override int Size => 8;
        protected override int Life => 240;

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            int p = Player.FindClosest(Projectile.position, Projectile.width, Projectile.height);
            if (Projectile.timeLeft < 210 && Projectile.timeLeft > 60 && p >= 0)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(Main.player[p].Center) * 11f, 0.04f);
        }
    }

    public class LightSpear : OlisteneProjectile
    {
        protected override int Size => 8;

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
    }

    /// <summary>Coup d'épée : arc lumineux bref ; ai[0] = portée (le coup avance jusqu'à elle).</summary>
    public class OlisteneSlash : OlisteneProjectile
    {
        protected override int Size => 60;
        protected override int Life => 18;

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.Opacity = Projectile.timeLeft / 18f;
        }
    }

    /// <summary>Lightning Orb : ai[0] éclairs (rapides) vers le joueur, puis disparaît.</summary>
    public class LightningOrb : OlisteneProjectile
    {
        protected override int Size => 36;
        protected override int Life => 200;
        protected override float HolySeconds => 0f;

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.5f, 0.8f, 1f);
            int fired = (int)Projectile.localAI[1];
            if (++Projectile.localAI[0] % 45 != 0 || fired >= Projectile.ai[0])
                return;
            Projectile.localAI[1]++;
            int p = Player.FindClosest(Projectile.position, Projectile.width, Projectile.height);
            if (p >= 0)
                Spawn(Projectile.DirectionTo(Main.player[p].Center) * 16f, ModContent.ProjectileType<LightBolt>(), Olistene.OrbDamage);
            SoundEngine.PlaySound(SoundID.Item93, Projectile.Center);
        }
    }

    /// <summary>Light Sphere : tourne autour du joueur ai[0] (angle de départ ai[1]) 2 s, puis 4 Light Bolts lents en croix.</summary>
    public class LightSphere : OlisteneProjectile
    {
        protected override int Size => 24;

        public override void AI()
        {
            Player p = Main.player[(int)Projectile.ai[0]];
            float angle = Projectile.ai[1] + Projectile.localAI[0] * 0.04f;
            Projectile.Center = p.Center + angle.ToRotationVector2() * 300f;
            if (++Projectile.localAI[0] < 120)
                return;
            for (int i = 0; i < 4; i++)
                Spawn((MathHelper.PiOver2 * i).ToRotationVector2() * 4f, ModContent.ProjectileType<LightBolt>(), Olistene.BoltDamage);
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            Projectile.Kill();
        }
    }

    // ------------------------------------------------------------------ sbires du portail

    /// <summary>
    /// Light Portal (100 PV) : fait venir des Light Pods, Light Floaters et Light Clusters ; sa mort tue ses sbires. Expert :
    /// à sa mort, 6 (8 en Rev., 14 en Death) Light Bolts ; Rev. : 5 Light Bolts toutes les 2,5 s (2 s en Death).
    /// ai[0] : Olistene.
    /// </summary>
    public class LightPortal : ModNPC
    {
        public override void SetDefaults()
        {
            NPC.width = NPC.height = 70;
            NPC.lifeMax = 100;
            NPC.damage = 60;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit53;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = 0;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = 100;
            NPC.damage = Dv.Dv(60, 85, 90, 100);
        }

        public override void AI()
        {
            NPC.rotation += 0.05f;
            Lighting.AddLight(NPC.Center, 1f, 0.9f, 0.5f);
            NPC owner = Main.npc[(int)NPC.ai[0]];
            if (!owner.active || owner.type != ModContent.NPCType<Olistene>())
            {
                NPC.active = false;
                return;
            }
            NPC.velocity *= 0.9f;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            NPC.ai[1]++;
            if (NPC.ai[1] % 90 == 0 && Main.npc.Count(n => n.active && n.ai[0] == NPC.whoAmI && n.ModNPC is LightMinion) < 6)
            {
                int[] kinds = { ModContent.NPCType<LightPod>(), ModContent.NPCType<LightFloater>(), ModContent.NPCType<LightCluster>() };
                int id = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, kinds[Main.rand.Next(kinds.Length)], 0, NPC.whoAmI);
                if (id < Main.maxNPCs && Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: id);
                SoundEngine.PlaySound(SoundID.Item117, NPC.Center);
            }
            if (CalamityWorld.revenge && NPC.ai[1] % (CalamityWorld.death ? 120 : 150) == 0)
                Bolts(5);
        }

        private void Bolts(int n)
        {
            float start = Main.rand.NextFloat(MathHelper.TwoPi);
            for (int i = 0; i < n; i++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (start + MathHelper.TwoPi * i / n).ToRotationVector2() * 6f,
                    ModContent.ProjectileType<LightBolt>(), Olistene.BoltDamage, 0f, Main.myPlayer);
        }

        public override void OnKill()
        {
            foreach (NPC n in Main.ActiveNPCs)
                if (n.ModNPC is LightMinion && (int)n.ai[0] == NPC.whoAmI)
                {
                    n.life = 0;
                    n.HitEffect();
                    n.active = false;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: n.whoAmI);
                }
            if (Main.expertMode && Main.netMode != NetmodeID.MultiplayerClient)
                Bolts(Dv.Dv(6, 6, 8, 14));
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 60);

        public override Color? GetAlpha(Color drawColor) => Color.White * NPC.Opacity;
    }

    /// <summary>Sbire du portail : 100 PV, Holy Flames 0,5 s au contact ; ai[0] = portail.</summary>
    public abstract class LightMinion : ModNPC
    {
        public override void SetDefaults()
        {
            NPC.width = NPC.height = 26;
            NPC.lifeMax = 100;
            NPC.damage = 50;
            NPC.knockBackResist = 0.2f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit53;
            NPC.DeathSound = SoundID.NPCDeath7;
            NPC.value = 0;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = 100;
            NPC.damage = Dv.Dv(50, 75, 83, 90);
        }

        protected Player Target
        {
            get
            {
                if (NPC.target < 0 || NPC.target == Main.maxPlayers || Main.player[NPC.target].dead)
                    NPC.TargetClosest();
                return Main.player[NPC.target];
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 30);

        public override Color? GetAlpha(Color drawColor) => Color.White * NPC.Opacity;
    }

    /// <summary>Light Pod : comme un Demon Eye (IA de Terraria).</summary>
    public class LightPod : LightMinion
    {
        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 2;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.aiStyle = NPCAIStyleID.DemonEye;
            AIType = NPCID.DemonEye;
            AnimationType = NPCID.DemonEye;
            NPC.noTileCollide = false;
        }
    }

    /// <summary>Light Floater : flotte à distance et tire un rayon de lumière (« Light Beam ») toutes les 2 s.</summary>
    public class LightFloater : LightMinion
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.aiStyle = -1;
        }

        public override void AI()
        {
            Player p = Target;
            Vector2 spot = p.Center + new Vector2(Math.Sign(NPC.Center.X - p.Center.X + 0.1f) * 260f, -160f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center).SafeNormalize(Vector2.Zero) * 5f, 0.05f);
            NPC.rotation += 0.05f;
            if (Main.netMode != NetmodeID.MultiplayerClient && ++NPC.ai[1] % 120 == 0)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(p.Center) * 14f, ModContent.ProjectileType<LightSpear>(),
                    Dv.ProjDamage(36, 53, 67, 75), 0f, Main.myPlayer);
        }
    }

    /// <summary>Light Cluster : boule qui fonce vers le joueur et vire lentement.</summary>
    public class LightCluster : LightMinion
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.aiStyle = -1;
        }

        public override void AI()
        {
            Player p = Target;
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(p.Center) * 9f, 0.03f);
            NPC.rotation = NPC.velocity.ToRotation();
        }
    }

    // ------------------------------------------------------------------ autel

    /// <summary>
    /// Wiki : Luminous Altar.txt — meuble 3 × 2 (lumière) au centre de Caelus, sur l'Aetherial Diamond ; un Rotting Eyeball
    /// mis dedans (clic droit en l'ayant) invoque Olistene. Incassable tant qu'Olistene n'a pas été vaincue (pioche 100
    /// ensuite), insensible aux explosifs. [choix] Pas de recette : on le trouve dans Caelus ; le Bloody Vein (Monstro)
    /// n'est pas fait.
    /// </summary>
    public class LuminousAltarTile : ModTile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Olistene/LuminousAltarTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(255, 230, 140), CreateMapEntryName());
            MinPick = 100;
            DustType = DustID.GoldFlame;
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => OlisteneSystem.Downed;
        public override bool CanExplode(int i, int j) => false;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) => (r, g, b) = (1f, 0.9f, 0.6f);

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<CalamityMod.Items.Pets.RottingEyeball>();
        }

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int eyeball = ModContent.ItemType<CalamityMod.Items.Pets.RottingEyeball>();
            if (!player.HasItem(eyeball) || NPC.AnyNPCs(ModContent.NPCType<Olistene>()))
                return false;
            player.ConsumeItem(eyeball);
            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: ModContent.NPCType<Olistene>());
            else
                NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Olistene>());
            return true;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY) =>
            Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 48, 32, ModContent.ItemType<LuminousAltar>());

        /// <summary>Pose l'autel (coin haut gauche en x, y), sans vérifier le terrain.</summary>
        public static void PlaceAt(int x, int y)
        {
            for (int dx = 0; dx < 3; dx++)
                for (int dy = 0; dy < 2; dy++)
                {
                    Tile t = Main.tile[x + dx, y + dy];
                    t.ClearTile();
                    t.HasTile = true;
                    t.TileType = (ushort)ModContent.TileType<LuminousAltarTile>();
                    t.TileFrameX = (short)(dx * 18);
                    t.TileFrameY = (short)(dy * 18);
                }
        }
    }

    public class LuminousAltar : ModItem
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Olistene/LuminousAltar";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<LuminousAltarTile>());
            Item.width = 48;
            Item.height = 34;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.buyPrice(gold: 50);
        }
    }
}
