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
    /// Wiki: Aetherial Guardian_ Olistene.txt — boss of Caelus, before the first mechanical boss, summoned by putting a Rotting
    /// Eyeball in the Luminous Altar (at the center of Caelus, on the Aetherial Diamond). Flies around the player. Phase 1: flight,
    /// dash sowing mines (3 Light Bolts); phase 2 (80%, 85% in Rev.): Incandescent Light Spear (splits into 4 / 6
    /// homing spears) and close sword strikes; phase 3 (60 / 70%): Lightning Orb (3 / 2 lightning bolts), Light Spheres
    /// (3 / 4) that circle the player then burst in a cross; phase 4 (40 / 55%): dash and Light Portal (minions):
    /// she stops attacking as long as it lives; phase 5 (15 / 30%): only mid-range sword strikes and two volleys of
    /// 3 Light Spears in a half circle. At 1%: she turns into a planetoid and rushes; at the first block hit, the fight ends.
    /// Expert: volleys of Light Spears during flight, portal that bursts into Light Bolts, +15% speed (+30% in Rev.).
    /// Rev.: the portal shoots Light Bolts, two Lightning Orbs. Loot: WikiLoot (infobox).
    /// [choix] Speed, rate and range values; portal minions (Light Pod, Light Floater, Light Cluster) made
    /// simple; "Light Cluster" ("Worm AI"): a ball that rushes, no body; placeholder sprites except Olistene and the altar
    /// (tools/gen_olistene_assets.py). TODO: Radiant Paladin (town NPC with no page), trophy, lore item.
    /// Taming [choix, to be validated] (missing from the Taming page): "guardian" of Caelus: stay 45 cumulative s in a closed
    /// room (valid housing) of Caelus during the fight, without hurting her.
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
        /// <summary>"All attacks are 15% faster" (Expert), 30% in Revengeance.</summary>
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

        /// <summary>Phase based on life (page thresholds, normal / Revengeance).</summary>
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

        /// <summary>"Flies around the player for 3 (1.5) seconds"; Expert: volley of Light Spears every 1 / 0.75 / 0.5 s.</summary>
        private void Fly()
        {
            Hover(380f, 14f * Speed);
            if (Main.expertMode && Phase < 5)
            {
                int every = Dv.Dv(60, 60, 45, 30);
                if ((int)Timer % every == 0)
                    for (int i = -1; i <= 1; i++)
                        Shoot(NPC.Center, NPC.SafeDirectionTo(Target.Center).RotatedBy(0.25f * i) * 9f, ModContent.ProjectileType<LightSpear>(), LightSpearDamage);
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

        /// <summary>Dash toward the player sowing mines (3 Light Bolts after 3 / 2 s).</summary>
        private void DashMines()
        {
            if (Timer == 1)
            {
                NPC.velocity = NPC.SafeDirectionTo(Target.Center) * 22f * Speed;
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

        /// <summary>Incandescent Light Spear: splits into 4 (6 in Expert) homing spears after 1.5 s.</summary>
        private void Spear()
        {
            Hover(320f, 10f);
            if (Timer == T(30))
            {
                Shoot(NPC.Center, NPC.SafeDirectionTo(Target.Center) * 13f, ModContent.ProjectileType<IncandescentLightSpear>(), BigSpearDamage);
                SoundEngine.PlaySound(SoundID.Item84, NPC.Center);
            }
            if (Timer > T(110))
                Next(Attack.Fly);
        }

        /// <summary>Sword strikes: she approaches then strikes (short range; medium in phase 5).</summary>
        private void Slashes(float range)
        {
            Vector2 toward = NPC.SafeDirectionTo(Target.Center);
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

        /// <summary>Lightning Orb (two in Revengeance, one on each side): 3 (2) lightning bolts toward the player.</summary>
        private void LightningOrbAttack()
        {
            Hover(360f, 9f);
            if (Timer == T(20))
            {
                Vector2 side = NPC.SafeDirectionTo(Target.Center).RotatedBy(MathHelper.PiOver2) * 140f;
                foreach (int s in Rev ? new[] { -1, 1 } : new[] { 0 })
                    Shoot(NPC.Center + side * s, Vector2.Zero, ModContent.ProjectileType<LightningOrb>(), OrbDamage, Rev ? 2 : 3);
                SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
            }
            if (Timer > T(200))
                Next(Attack.Fly);
        }

        /// <summary>3 (4) Light Spheres that circle the player then burst into 4 Light Bolts in a cross.</summary>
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

        /// <summary>Dash and Light Portal: she stops attacking as long as the portal lives.</summary>
        private void PortalAttack()
        {
            if (Timer == 1)
            {
                NPC.velocity = NPC.SafeDirectionTo(Target.Center) * 20f * Speed;
                SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
            }
            if (Timer == 30 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                portal = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<LightPortal>(), 0, NPC.whoAmI);
                NPC.netUpdate = true;
                ServerSound.Play(SoundID.Item117, NPC.Center);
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

        /// <summary>Phase 5: two volleys of 3 Light Spears in a half circle.</summary>
        private void SemiSpears()
        {
            Hover(300f, 8f);
            if (Timer == T(30) || Timer == T(70))
            {
                Vector2 aim = NPC.SafeDirectionTo(Target.Center);
                for (int i = -1; i <= 1; i++)
                    Shoot(NPC.Center, aim.RotatedBy(MathHelper.PiOver4 * i) * 10f, ModContent.ProjectileType<LightSpear>(), LightSpearDamage);
                SoundEngine.PlaySound(SoundID.Item60, NPC.Center);
            }
            if (Timer > T(110))
                Next(Attack.Fly);
        }

        /// <summary>At 1%: planetoid that rushes; at the first block hit, the fight ends.</summary>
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
                NPC.velocity = NPC.SafeDirectionTo(Target.Center) * 18f;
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
            // "Once Olistene's health is at 1%": she does not die before the end of the dash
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

    /// <summary>Olistene defeated (saved; copied between the world and Caelus): the altar can then be broken.</summary>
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

    /// <summary>Mine: explodes into 3 evenly spaced Light Bolts after ai[0] frames.</summary>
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
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(Main.player[p].Center) * 11f, 0.04f);
        }
    }

    public class LightSpear : OlisteneProjectile
    {
        protected override int Size => 8;

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
    }

    /// <summary>Sword strike: brief luminous arc; ai[0] = range (the strike moves out to it).</summary>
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

    /// <summary>Lightning Orb: ai[0] (fast) lightning bolts toward the player, then disappears.</summary>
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
                Spawn(Projectile.SafeDirectionTo(Main.player[p].Center) * 16f, ModContent.ProjectileType<LightBolt>(), Olistene.OrbDamage);
            SoundEngine.PlaySound(SoundID.Item93, Projectile.Center);
        }
    }

    /// <summary>Light Sphere: circles player ai[0] (starting angle ai[1]) for 2 s, then 4 slow Light Bolts in a cross.</summary>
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

    // ------------------------------------------------------------------ portal minions

    /// <summary>
    /// Light Portal (100 HP): brings Light Pods, Light Floaters and Light Clusters; its death kills its minions. Expert:
    /// on its death, 6 (8 in Rev., 14 in Death) Light Bolts; Rev.: 5 Light Bolts every 2.5 s (2 s in Death).
    /// ai[0]: Olistene.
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
                ServerSound.Play(SoundID.Item117, NPC.Center);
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

    /// <summary>Portal minion: 100 HP, Holy Flames 0.5 s on contact; ai[0] = portal.</summary>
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

    /// <summary>Light Pod: like a Demon Eye (Terraria AI).</summary>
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

    /// <summary>Light Floater: floats at a distance and shoots a ray of light ("Light Beam") every 2 s.</summary>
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
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 14f, ModContent.ProjectileType<LightSpear>(),
                    Dv.ProjDamage(36, 53, 67, 75), 0f, Main.myPlayer);
        }
    }

    /// <summary>Light Cluster: ball that rushes at the player and turns slowly.</summary>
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
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(p.Center) * 9f, 0.03f);
            NPC.rotation = NPC.velocity.ToRotation();
        }
    }

    // ------------------------------------------------------------------ autel

    /// <summary>
    /// Wiki: Luminous Altar.txt — 3 × 2 furniture (light) at the center of Caelus, on the Aetherial Diamond; a Rotting Eyeball
    /// put inside (right-click while holding it) summons Olistene. Unbreakable as long as Olistene has not been defeated (pickaxe 100
    /// afterwards), immune to explosives. [choix] No recipe: it is found in Caelus.
    /// A Bloody Vein put inside "will instead summon as many Barocraws as can be spawned": [choix] the held item decides
    /// when the player has both (otherwise the Rotting Eyeball); Barocraws fill every free NPC slot but 20, around the
    /// altar.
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
            player.cursorItemIconID = UsesVein(player) ? ModContent.ItemType<CalamityMod.Items.Pets.BloodyVein>()
                : ModContent.ItemType<CalamityMod.Items.Pets.RottingEyeball>();
        }

        private static bool UsesVein(Player player)
        {
            int vein = ModContent.ItemType<CalamityMod.Items.Pets.BloodyVein>();
            return player.HeldItem.type == vein || (player.HasItem(vein) && !player.HasItem(ModContent.ItemType<CalamityMod.Items.Pets.RottingEyeball>()));
        }

        /// <summary>[choix] Free NPC slots left untouched by the Bloody Vein.</summary>
        public const int FreeSlotsKept = 20;

        /// <summary>Barocraws around the player (server or single player); returns how many appeared.</summary>
        public static int SpawnBarocraws(Player player)
        {
            int type = Common.WikiData.WikiNames.FindNPCs("Barocraw").FirstOrDefault(t => t > 0, -1);
            if (type <= 0)
                return 0;
            int free = 0;
            for (int i = 0; i < Main.maxNPCs; i++)
                if (!Main.npc[i].active)
                    free++;
            int count = 0;
            for (int n = 0; n < free - FreeSlotsKept; n++)
            {
                Vector2 at = player.Center + Main.rand.NextVector2Circular(600f, 360f);
                int id = NPC.NewNPC(new EntitySource_WorldEvent(), (int)at.X, (int)at.Y, type);
                if (id >= Main.maxNPCs)
                    break;
                count++;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: id);
            }
            return count;
        }

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (UsesVein(player))
            {
                player.ConsumeItem(ModContent.ItemType<CalamityMod.Items.Pets.BloodyVein>());
                SoundEngine.PlaySound(SoundID.NPCDeath13, player.Center);
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    ModPacket packet = Mod.GetPacket();
                    packet.Write((byte)CalamityFandom.ExtraPacket.BarocrawSwarm);
                    packet.Send();
                }
                else
                    SpawnBarocraws(player);
                return true;
            }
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

        /// <summary>Places the altar (top-left corner at x, y), without checking the terrain.</summary>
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
