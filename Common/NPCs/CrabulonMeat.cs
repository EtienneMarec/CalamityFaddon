using System;
using System.IO;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Taming;
using CalamityMod;
using CalamityMod.Buffs.Alcohol;
using CalamityMod.Items.Potions.Food;
using CalamityMod.NPCs.Crabulon;
using CalamityFandom.Content.NPCs.Critters;
using CalamityMod.Projectiles.Boss;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki: Crabulon.txt (Spawn, "In Delicious Meat Ending route", Notes) and Delicious Meat Ending.txt — "intoxicated"
    /// Crabulon: summoned by standing within 15 tiles of a Barocrab in a mushroom field with 2,147,483,647 Delicious
    /// Meat (inventory and personal chests), only if it has already been tamed. No passive phase, it flies, changes
    /// the hue of itself and its surroundings, summons Pigrons; life, defense and damage depend on progression. Above
    /// 69%: Falling Mushrooms then three dashes; fall with horizontal Mushroom Shots then two circles of lasers and it
    /// burrows; circle around the player with Spore Clouds and Pigrons then a rotating Mushy Deathray; homing missile
    /// impossible to shake off (1 damage, Trippy) with Spore Clouds that come back towards the center; Mushroom Shield
    /// and five Pigrons that circle and explode into Delicious Meat. Below 69%: pause and a line. Eating Delicious
    /// Meat during the fight: damage dealt and taken x1.3. Defeated, it explodes into Glowing Mushrooms; afterwards, Crabulon
    /// can no longer be summoned in this world.
    /// Choices (attacks below 69% empty on the page, numbers, Delicious Key without a page...): docs/decisions.md,
    /// "Crabulon intoxiqué".
    /// </summary>
    public class CrabulonIntoxicated : GlobalNPC
    {
        public const long MeatNeeded = int.MaxValue;
        /// <summary>The next Crabulon to appear is intoxicated (set just before the summon).</summary>
        public static bool SpawnNext;

        private const int Volley = 0, Slam = 1, Circle = 2, Missile = 3, Shield = 4, Pause = 5, Count = 5;

        public bool Intoxicated;
        public int Attack, Timer, Step;
        public bool Phase2;
        private Vector2 anchor;
        private int shield = -1;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<Crabulon>();

        public static bool Any(out NPC crab)
        {
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == ModContent.NPCType<Crabulon>() && n.GetGlobalNPC<CrabulonIntoxicated>().Intoxicated)
                {
                    crab = n;
                    return true;
                }
            crab = null;
            return false;
        }

        /// <summary>
        /// [choix] Progression: one tier per milestone passed (Hardmode, one Mech, Plantera, Golem, Moon Lord, Providence,
        /// Polterghast, Devourer of Gods, Yharon, Exo Mechs / Calamitas); life x(1 + 0.8 tier)², damage x(1 + 0.5
        /// tier), +6 defense per tier.
        /// </summary>
        public static int Tier()
        {
            bool[] steps = { Main.hardMode, NPC.downedMechBossAny, NPC.downedPlantBoss, NPC.downedGolemBoss, NPC.downedMoonlord,
                DownedBossSystem.downedProvidence, DownedBossSystem.downedPolterghast, DownedBossSystem.downedDoG,
                DownedBossSystem.downedYharon, DownedBossSystem.downedExoMechs || DownedBossSystem.downedCalamitas };
            int t = 0;
            foreach (bool s in steps)
                if (s)
                    t++;
            return t;
        }

        public static float DamageScale => 1f + 0.5f * Tier();
        private static int Shot => Math.Max(1, (int)(InventorShot() * DamageScale));
        private static int InventorShot() => Content.NPCs.Inventors.InventorBase.ProjDamage(32, 48, 60, 68);

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (CrabulonMeatSystem.RouteDone)
            {
                // "After defeating Crabulon in the meat route, it will not be possible to summon the boss again"
                npc.active = false;
                CrabulonMeatSystem.Say("Gone", new Color(120, 160, 255));
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
                return;
            }
            if (!SpawnNext)
                return;
            SpawnNext = false;
            Intoxicated = true;
            int tier = Tier();
            float life = (1f + 0.8f * tier) * (1f + 0.8f * tier);
            npc.lifeMax = (int)Math.Min(int.MaxValue / 2, npc.lifeMax * life);
            npc.life = npc.lifeMax;
            npc.defense += 6 * tier;
            npc.damage = (int)(npc.damage * DamageScale);
            npc.noGravity = true;
            npc.noTileCollide = true;
            Attack = Volley;
            Timer = 0;
            npc.netUpdate = true;
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(Intoxicated);
            bitWriter.WriteBit(Phase2);
            binaryWriter.Write((byte)Attack);
            binaryWriter.Write((short)Timer);
            binaryWriter.Write((byte)Step);
            binaryWriter.WriteVector2(anchor);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Intoxicated = bitReader.ReadBit();
            Phase2 = bitReader.ReadBit();
            Attack = binaryReader.ReadByte();
            Timer = binaryReader.ReadInt16();
            Step = binaryReader.ReadByte();
            anchor = binaryReader.ReadVector2();
        }

        private float Pace => Phase2 ? 0.75f : 1f;

        public override bool PreAI(NPC npc)
        {
            if (!Intoxicated)
                return true;
            bool server = Main.netMode != NetmodeID.MultiplayerClient;
            npc.noGravity = true;
            npc.noTileCollide = true;
            npc.TargetClosest(false);
            Player p = Main.player[npc.target];
            if (p.dead || !p.active)
            {
                npc.velocity.Y -= 0.4f;
                npc.EncourageDespawn(30);
                return false;
            }
            npc.timeLeft = 1800;
            npc.ai[0] = 0f;
            npc.ai[1] = 0f;
            npc.spriteDirection = npc.direction = p.Center.X > npc.Center.X ? 1 : -1;
            if (shield >= 0 && (!Main.npc[shield].active || Main.npc[shield].type != ModContent.NPCType<MushroomShield>()))
                shield = -1;
            npc.dontTakeDamage = shield >= 0 || npc.Opacity < 0.5f;

            if (!Phase2 && npc.life < npc.lifeMax * 0.69f && server)
            {
                Phase2 = true;
                Go(npc, Pause);
            }
            Timer++;
            switch (Attack)
            {
                case Pause:
                    npc.velocity *= 0.9f;
                    if (Timer == 20 && server)
                        CrabulonMeatSystem.Say("Phase2", new Color(140, 170, 255));
                    if (Timer >= 150 && server)
                        Go(npc, Volley);
                    break;
                case Volley:
                    DoVolley(npc, p, server);
                    break;
                case Slam:
                    DoSlam(npc, p, server);
                    break;
                case Circle:
                    DoCircle(npc, p, server);
                    break;
                case Missile:
                    Hover(npc, p, 9f);
                    if (Timer == 30 && server)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, npc.SafeDirectionTo(p.Center) * 6f,
                            ModContent.ProjectileType<CrabMissile>(), 1, 0f, Main.myPlayer, npc.target);
                        for (int i = 0; i < 16; i++)
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 16f) * 9f,
                                ModContent.ProjectileType<MushySporeCloud>(), Shot, 0f, Main.myPlayer, npc.Center.X, npc.Center.Y);
                        SoundEngine.PlaySound(SoundID.Item61, npc.Center);
                    }
                    if (Timer >= 150 * Pace && server)
                        Next(npc);
                    break;
                case Shield:
                    npc.velocity *= 0.9f;
                    if (Timer == 90 && server)
                    {
                        int s = NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, ModContent.NPCType<MushroomShield>(), 0, npc.whoAmI);
                        if (s < Main.maxNPCs)
                            shield = s;
                        for (int i = 0; i < 5; i++)
                            SpawnPigron(npc, MathHelper.TwoPi * i / 5f);
                        SoundEngine.PlaySound(SoundID.Item4, npc.Center);
                    }
                    if (Timer >= 150 && server)
                        Next(npc);
                    break;
            }
            return false;
        }

        private void Go(NPC npc, int attack)
        {
            Attack = attack;
            Timer = 0;
            Step = 0;
            npc.Opacity = 1f;
            npc.netUpdate = true;
        }

        private void Next(NPC npc) => Go(npc, (Attack + 1) % Count);

        private static void Hover(NPC npc, Player p, float speed)
        {
            Vector2 goal = p.Center + new Vector2(-npc.direction * 260f, -280f);
            Vector2 want = (goal - npc.Center).SafeNormalize(Vector2.Zero) * Math.Min(speed, npc.Distance(goal) / 8f);
            npc.velocity = Vector2.Lerp(npc.velocity, want, 0.08f);
        }

        // Falling Mushrooms shot towards the sky (and Fungi Bombs in Expert), then three dashes
        private void DoVolley(NPC npc, Player p, bool server)
        {
            if (Step == 0)
            {
                Hover(npc, p, 10f);
                if (Timer == 30 && server)
                {
                    for (int i = 0; i < 14; i++)
                    {
                        Vector2 at = p.Center + new Vector2(Main.rand.NextFloat(-640f, 640f), -620f - Main.rand.NextFloat(160f));
                        Projectile.NewProjectile(npc.GetSource_FromAI(), at, new Vector2(Main.rand.NextFloat(-1f, 1f), 1f),
                            ModContent.ProjectileType<MushBombFall>(), Shot, 0f, Main.myPlayer, 0f, p.Center.Y - 100f);
                    }
                    if (Main.expertMode)
                        for (int i = 0; i < 3; i++)
                            Projectile.NewProjectile(npc.GetSource_FromAI(), p.Center + new Vector2(Main.rand.NextFloat(-400f, 400f), Main.rand.NextFloat(-200f, 60f)),
                                Vector2.Zero, ModContent.ProjectileType<FungiBomb>(), Shot, 0f, Main.myPlayer, 90f);
                    SoundEngine.PlaySound(SoundID.Item42, npc.Center);
                }
                if (Timer >= 60)
                {
                    Step = 1;
                    Timer = 0;
                }
                return;
            }
            // Dashes: 15 frames of wind-up, dash, slowdown
            int t = Timer;
            if (t < 15)
                npc.velocity *= 0.85f;
            else if (t == 15)
            {
                npc.velocity = npc.SafeDirectionTo(p.Center) * 19f;
                SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.3f }, npc.Center);
            }
            else
                npc.velocity *= 0.97f;
            if (t >= 15 + 40 * Pace)
            {
                Timer = 0;
                if (++Step > 3 && server)
                    Next(npc);
            }
        }

        // Above the player, fall with horizontal Mushroom Shots; at the bottom, two circles of lasers, then it burrows
        private void DoSlam(NPC npc, Player p, bool server)
        {
            switch (Step)
            {
                case 0:
                    Vector2 goal = p.Center + new Vector2(0f, -420f);
                    npc.velocity = Vector2.Lerp(npc.velocity, (goal - npc.Center).SafeNormalize(Vector2.Zero) * Math.Min(16f, npc.Distance(goal) / 6f), 0.15f);
                    if (Timer >= 60 * Pace)
                    {
                        Step = 1;
                        Timer = 0;
                        npc.velocity = new Vector2(0f, 4f);
                    }
                    break;
                case 1:
                    npc.velocity.X *= 0.9f;
                    npc.velocity.Y = Math.Min(npc.velocity.Y + 0.6f, 16f);
                    if (Timer % 6 == 0 && server)
                        for (int side = -1; side <= 1; side += 2)
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, new Vector2(side * 9f, -1f),
                                ModContent.ProjectileType<MushBomb>(), Shot, 0f, Main.myPlayer, 0f, p.Center.Y + 400f);
                    bool bottom = npc.Center.Y > p.Center.Y + 480f || Timer > 20 && Collision.SolidCollision(npc.position, npc.width, npc.height);
                    if (bottom || Timer > 150)
                    {
                        Step = 2;
                        Timer = 0;
                        npc.velocity = Vector2.Zero;
                    }
                    break;
                case 2:
                    if ((Timer == 1 || Timer == 20) && server)
                    {
                        float offset = Timer == 20 ? MathHelper.Pi / 16f : 0f;
                        for (int i = 0; i < 16; i++)
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 16f + offset) * 7f,
                                ModContent.ProjectileType<MushroomLaser>(), Shot, 0f, Main.myPlayer);
                        SoundEngine.PlaySound(SoundID.Item33, npc.Center);
                    }
                    if (Timer > 30)
                        npc.Opacity = Math.Max(0f, npc.Opacity - 0.05f);
                    if (Timer >= 60)
                    {
                        // Comes out elsewhere, 30 blocks from the player
                        if (server)
                            npc.Center = p.Center + Main.rand.NextVector2Unit(-MathHelper.Pi, MathHelper.Pi) * 480f + new Vector2(0f, -200f);
                        Step = 3;
                        Timer = 0;
                        npc.netUpdate = true;
                    }
                    break;
                default:
                    npc.velocity *= 0.9f;
                    npc.Opacity = Math.Min(1f, npc.Opacity + 0.05f);
                    if (Timer >= 30 && server)
                        Next(npc);
                    break;
            }
            if (!Main.dedServ && Step == 2)
                Dust.NewDust(npc.BottomLeft - new Vector2(0f, 12f), npc.width, 12, DustID.GlowingMushroom, Main.rand.NextFloat(-3f, 3f), -3f);
        }

        // Circles the player (Spore Clouds, Pigrons), then a rotating Mushy Deathray with volleys of Falling Mushrooms
        private void DoCircle(NPC npc, Player p, bool server)
        {
            if (Step == 0)
            {
                if (Timer == 1)
                    anchor = new Vector2((npc.Center - p.Center).ToRotation(), 0f);
                anchor.X += 0.05f / Pace;
                Vector2 goal = p.Center + anchor.X.ToRotationVector2() * 420f;
                npc.velocity = (goal - npc.Center) * 0.2f;
                if (Timer % 15 == 0 && server)
                    Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<MushySporeCloud>(), Shot, 0f, Main.myPlayer, float.NaN);
                if (Timer % 80 == 40 && server)
                    SpawnPigron(npc, float.NaN);
                if (Timer >= 240)
                {
                    Step = 1;
                    Timer = 0;
                    npc.velocity = Vector2.Zero;
                    if (server)
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, npc.SafeDirectionTo(p.Center).RotatedBy(-0.75f),
                            ModContent.ProjectileType<MushyDeathray>(), (int)(Shot * 1.5f), 0f, Main.myPlayer, npc.whoAmI);
                }
                return;
            }
            npc.velocity *= 0.9f;
            if (Timer % 40 == 39 && server)
                for (int i = 0; i < 5; i++)
                    Projectile.NewProjectile(npc.GetSource_FromAI(), p.Center + new Vector2(Main.rand.NextFloat(-500f, 500f), -560f),
                        new Vector2(Main.rand.NextFloat(-1f, 1f), 1f), ModContent.ProjectileType<MushBombFall>(), Shot, 0f, Main.myPlayer, 0f, p.Center.Y - 100f);
            if (Timer >= 30 + MushyDeathray.Duration && server)
                Next(npc);
        }

        /// <summary>Pigron (corruption, crimson or hallowed) with life and damage based on progression; angle = circles Crabulon.</summary>
        private static void SpawnPigron(NPC crab, float orbitAngle)
        {
            int type = Main.rand.Next(new[] { (int)NPCID.PigronCorruption, NPCID.PigronCrimson, NPCID.PigronHallow });
            int n = NPC.NewNPC(crab.GetSource_FromAI(), (int)crab.Center.X, (int)crab.Center.Y, type);
            if (n >= Main.maxNPCs)
                return;
            NPC pig = Main.npc[n];
            float scale = 1f + 0.5f * Tier();
            pig.lifeMax = (int)(pig.lifeMax * scale);
            pig.life = pig.lifeMax;
            pig.damage = (int)(pig.damage * scale);
            var g = pig.GetGlobalNPC<CrabulonPigron>();
            g.Crab = crab.whoAmI;
            g.Orbit = !float.IsNaN(orbitAngle);
            g.Angle = float.IsNaN(orbitAngle) ? 0f : orbitAngle;
            pig.netUpdate = true;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !Intoxicated || npc.Opacity > 0.8f;

        // "Aggressively changes the hue of itself and its surroundings"
        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (Intoxicated)
                drawColor = Color.Lerp(drawColor, Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.6f % 1f, 1f, 0.6f), 0.6f) * npc.Opacity;
        }

        public override void OnKill(NPC npc)
        {
            if (!Intoxicated)
                return;
            // Explodes into Glowing Mushrooms; the meat route is over
            for (int i = 0; i < 60 && !Main.dedServ; i++)
                Dust.NewDustPerfect(npc.Center, DustID.GlowingMushroom, Main.rand.NextVector2Circular(12f, 12f), 0, default, 2f).noGravity = true;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ItemID.GlowingMushroom, Main.rand.Next(40, 81));
                CrabulonMeatSystem.RouteDone = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
            SoundEngine.PlaySound(SoundID.Item14, npc.Center);
        }
    }

    /// <summary>Pigron summoned by the intoxicated Crabulon: circles it (shield) and explodes into Delicious Meat on death.</summary>
    public class CrabulonPigron : GlobalNPC
    {
        public int Crab = -1;
        public bool Orbit;
        public float Angle;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
            entity.type is NPCID.PigronCorruption or NPCID.PigronCrimson or NPCID.PigronHallow;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write((short)Crab);
            bitWriter.WriteBit(Orbit);
            binaryWriter.Write(Angle);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Crab = binaryReader.ReadInt16();
            Orbit = bitReader.ReadBit();
            Angle = binaryReader.ReadSingle();
        }

        public override bool PreAI(NPC npc)
        {
            if (Crab < 0)
                return true;
            NPC crab = Main.npc[Crab];
            if (!crab.active || crab.type != ModContent.NPCType<Crabulon>())
            {
                npc.StrikeInstantKill();
                return false;
            }
            if (!Orbit)
                return true;
            Angle += 0.04f;
            npc.Center = crab.Center + Angle.ToRotationVector2() * 220f;
            npc.velocity = Vector2.Zero;
            npc.direction = npc.spriteDirection = Math.Sin(Angle) > 0 ? -1 : 1;
            return false;
        }

        public override bool PreKill(NPC npc) => Crab < 0;

        public override void OnKill(NPC npc)
        {
            if (Crab < 0 || !Orbit || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Projectile.NewProjectile(npc.GetSource_Death(), npc.Center, Vector2.Zero, ModContent.ProjectileType<MeatExplosion>(),
                Math.Max(1, (int)(Content.NPCs.Inventors.InventorBase.ProjDamage(40, 60, 72, 80) * CrabulonIntoxicated.DamageScale)), 0f, Main.myPlayer);
        }

        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            if (Crab >= 0 && Orbit && npc.life <= 0)
                SoundEngine.PlaySound(SoundID.Item14, npc.Center);
        }
    }

    /// <summary>Mushroom Shield: Crabulon takes no damage while it is there. [choix] 2,000 life and 20 defense, x tier.</summary>
    public class MushroomShield : ModNPC
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.GlowingMushroom;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 300;
            NPC.lifeMax = 2000;
            NPC.damage = 0;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.Item27;
            NPC.dontCountMe = true;
            NPC.chaseable = true;
        }

        public override void OnSpawn(IEntitySource source)
        {
            int tier = CrabulonIntoxicated.Tier();
            NPC.lifeMax = (int)(NPC.lifeMax * (1f + 0.8f * tier) * (1f + 0.8f * tier));
            NPC.life = NPC.lifeMax;
            NPC.defense += 6 * tier;
            NPC.netUpdate = true;
        }

        public override void AI()
        {
            NPC crab = Main.npc[(int)NPC.ai[0]];
            if (!crab.active || crab.type != ModContent.NPCType<Crabulon>())
            {
                NPC.active = false;
                return;
            }
            NPC.Center = crab.Center;
            NPC.timeLeft = 600;
            Lighting.AddLight(NPC.Center, 0.1f, 0.3f, 0.7f);
        }

        public override bool CheckActive() => false;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Item[ItemID.GlowingMushroom].Value;
            float spin = Main.GlobalTimeWrappedHourly * 1.5f;
            for (int i = 0; i < 16; i++)
            {
                Vector2 at = NPC.Center + (spin + MathHelper.TwoPi * i / 16f).ToRotationVector2() * 140f;
                spriteBatch.Draw(tex, at - screenPos, null, Color.White * 0.9f, spin + i, tex.Size() / 2f, 1.3f, SpriteEffects.None, 0f);
            }
            return false;
        }
    }

    /// <summary>Mushroom laser (circles of the fall): blue line in a straight line.</summary>
    public class MushroomLaser : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.EyeLaser;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.1f, 0.3f, 0.8f);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(90, 160, 255, 0);
    }

    /// <summary>
    /// Spore Cloud: cloud that stays in place (ai[0] = NaN), or that goes outwards then slowly comes back towards the
    /// center (ai[0], ai[1]) during the missile attack.
    /// </summary>
    public class MushySporeCloud : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SporeGas;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 34;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.alpha = 80;
        }

        public override void AI()
        {
            Projectile.rotation += 0.03f;
            if (float.IsNaN(Projectile.ai[0]))
                Projectile.velocity *= 0.9f;
            else
            {
                Vector2 center = new(Projectile.ai[0], Projectile.ai[1]);
                Projectile.velocity *= 0.97f;
                if (Projectile.timeLeft < 260)
                    Projectile.velocity += Projectile.SafeDirectionTo(center) * 0.12f;
            }
            if (Projectile.timeLeft < 30)
                Projectile.alpha += 6;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Poisoned, 120);

        public override Color? GetAlpha(Color lightColor) => new Color(120, 170, 255, 100) * Projectile.Opacity;
    }

    /// <summary>Missile: follows the player perfectly (cannot be shaken off), 1 damage, Trippy; triggers the dodges.</summary>
    public class CrabMissile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.RocketI;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 900;
        }

        public override void AI()
        {
            Player p = Main.player[(int)Projectile.ai[0]];
            if (!p.active || p.dead)
            {
                Projectile.Kill();
                return;
            }
            float speed = Math.Max(Projectile.velocity.Length() + 0.15f, p.velocity.Length() + 4f);
            Projectile.velocity = Projectile.SafeDirectionTo(p.Center) * Math.Min(speed, 40f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (!Main.dedServ)
                Dust.NewDustPerfect(Projectile.Center, DustID.GlowingMushroom, -Projectile.velocity * 0.2f, 0, default, 1.2f).noGravity = true;
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers) => modifiers.SetMaxDamage(1);

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Trippy>(), 600);
    }

    /// <summary>Mushy Deathray: beam starting from Crabulon (ai[0]) that turns 1.5 radians over 3 s.</summary>
    public class MushyDeathray : ModProjectile
    {
        public const int Duration = 180;
        public const float Length = 2200f;
        private const int Telegraph = 30;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.EyeLaser;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Duration + Telegraph;
        }

        public override void AI()
        {
            NPC crab = Main.npc[(int)Projectile.ai[0]];
            if (!crab.active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = crab.Center;
            int age = Duration + Telegraph - Projectile.timeLeft;
            if (age > Telegraph)
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(1.5f / Duration);
            if (age == Telegraph)
                SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.7f }, Projectile.Center);
        }

        public override bool CanHitPlayer(Player target) => Duration + Telegraph - Projectile.timeLeft > Telegraph;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            Vector2 end = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitX) * Length;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, end, 36f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            bool live = Duration + Telegraph - Projectile.timeLeft > Telegraph;
            Texture2D px = TextureAssets.MagicPixel.Value;
            float rot = Projectile.velocity.ToRotation();
            Color c = Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.6f % 1f, 1f, 0.65f) * (live ? 0.85f : 0.3f);
            c.A = 0;
            float width = live ? 36f : 4f;
            Main.EntitySpriteDraw(px, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), c, rot, new Vector2(0f, 0.5f),
                new Vector2(Length, width), SpriteEffects.None);
            if (live)
                Main.EntitySpriteDraw(px, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 255, 255, 0) * 0.8f, rot,
                    new Vector2(0f, 0.5f), new Vector2(Length, width * 0.35f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Delicious Meat explosion (shield Pigron killed).</summary>
    public class MeatExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Potions/Food/DeliciousMeat";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 120;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 12;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0 && !Main.dedServ)
                for (int i = 0; i < 30; i++)
                    Dust.NewDustPerfect(Projectile.Center, Main.rand.NextBool() ? DustID.Blood : DustID.Torch, Main.rand.NextVector2Circular(8f, 8f), 0, default, 1.6f);
        }
    }

    /// <summary>
    /// Meat route: summon of the intoxicated Crabulon, lines, Delicious Meat x1.3, Yharic Delights replaced; world:
    /// route finished (Crabulon cannot come back).
    /// </summary>
    public class CrabulonMeatSystem : ModSystem
    {
        public static bool RouteDone;

        public override void ClearWorld() => RouteDone = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (RouteDone)
                tag["crabulonMeatRoute"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => RouteDone = tag.ContainsKey("crabulonMeatRoute");

        public override void NetSend(BinaryWriter writer) => writer.Write(RouteDone);

        public override void NetReceive(BinaryReader reader) => RouteDone = reader.ReadBoolean();

        public static void Say(string key, Color color)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.CrabulonMeat." + key), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.CrabulonMeat." + key), color);
        }

        public static long MeatHeld(Player p)
        {
            int meat = ModContent.ItemType<DeliciousMeat>();
            long n = 0;
            foreach (Item[] list in new[] { p.inventory, p.bank.item, p.bank2.item, p.bank3.item, p.bank4.item })
                foreach (Item i in list)
                    if (i.type == meat)
                        n += i.stack;
            return n;
        }

        /// <summary>Summon (server or single player): intoxicated Crabulon above the player.</summary>
        public static void Summon(int player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || NPC.AnyNPCs(ModContent.NPCType<Crabulon>()) || RouteDone)
                return;
            CrabulonIntoxicated.SpawnNext = true;
            NPC.SpawnOnPlayer(player, ModContent.NPCType<Crabulon>());
            CrabulonIntoxicated.SpawnNext = false;
        }

        public static void Request()
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Summon(Main.myPlayer);
                return;
            }
            ModPacket p = ModContent.GetInstance<CalamityFandom>().GetPacket();
            p.Write((byte)CalamityFandom.ExtraPacket.CrabulonMeat);
            p.Send();
        }
    }

    public class CrabulonMeatPlayer : ModPlayer
    {
        /// <summary>Delicious Meat eaten during the fight (damage x1.3 each, 5 at most).</summary>
        public int Frenzy;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (Frenzy > 0 && !CrabulonIntoxicated.Any(out _))
                Frenzy = 0;
            if (Main.GameUpdateCount % 60 != 0 || !Player.ZoneGlowshroom || CrabulonMeatSystem.RouteDone
                || !TamingSystem.Tamed.Contains("Crabulon") || NPC.AnyNPCs(ModContent.NPCType<Crabulon>()))
                return;
            int baro = ModContent.NPCType<Barocrab>();
            bool near = false;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == baro && n.Distance(Player.Center) < 15 * 16f)
                    near = true;
            if (near && CrabulonMeatSystem.MeatHeld(Player) >= CrabulonIntoxicated.MeatNeeded)
                CrabulonMeatSystem.Request();
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (Frenzy > 0)
                damage *= (float)Math.Pow(1.3, Frenzy);
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (Frenzy > 0)
                modifiers.FinalDamage *= (float)Math.Pow(1.3, Frenzy);
        }
    }

    /// <summary>Delicious Meat (Frenzy) and Yharic Delight ("replace all Yharic Delights ... with Delicious Meat").</summary>
    public class CrabulonMeatItems : GlobalItem
    {
        public override void OnConsumeItem(Item item, Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            if (item.type == ModContent.ItemType<DeliciousMeat>() && CrabulonIntoxicated.Any(out _))
            {
                var mp = player.GetModPlayer<CrabulonMeatPlayer>();
                mp.Frenzy = Math.Min(5, mp.Frenzy + 1);
            }
            int delight = WikiData.WikiRecipes.ResolveItem("Yharic Delight");
            if (item.type == delight && delight > 0 && FandomMode.IsFull && NPC.AnyNPCs(ModContent.NPCType<Crabulon>()))
            {
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.CrabulonMeat.Delight"), new Color(140, 170, 255));
                int meat = ModContent.ItemType<DeliciousMeat>();
                foreach (Item i in player.inventory)
                    if (i.type == delight && i != item)
                    {
                        int stack = i.stack;
                        i.SetDefaults(meat);
                        i.stack = Math.Min(stack, i.maxStack);
                    }
            }
        }
    }

    /// <summary>
    /// Crabulon's lines (Quotes section). Both modes: arrival, 75%, defeat; Full Fandom (passive phase and the
    /// page's second phase): attacked, left alone, second phase. [choix] Said in the chat, in blue.
    /// </summary>
    public class CrabulonQuotes : GlobalNPC
    {
        private bool said75, saidAttacked, saidPhase2;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<Crabulon>();

        private static readonly Color Blue = new(120, 160, 255);

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || CrabulonMeatSystem.RouteDone)
                return;
            bool fools = DateTime.Now.Month == 4 && DateTime.Now.Day == 1 && Main.rand.NextBool(100);
            CrabulonMeatSystem.Say(fools ? "QuoteFools" : "QuoteSummon", Blue);
        }

        public override void PostAI(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.GetGlobalNPC<CrabulonIntoxicated>().Intoxicated)
                return;
            if (FandomMode.IsFull && !saidAttacked && npc.life < npc.lifeMax && !npc.GetGlobalNPC<CrabulonPassive>().Passive)
            {
                saidAttacked = true;
                CrabulonMeatSystem.Say("QuoteAttacked", Blue);
            }
            if (!said75 && npc.life < npc.lifeMax * 0.75f)
            {
                said75 = true;
                CrabulonMeatSystem.Say("Quote75", Blue);
            }
            if (FandomMode.IsFull && !saidPhase2 && npc.GetGlobalNPC<CrabulonBurrow>().Step != 0)
            {
                saidPhase2 = true;
                CrabulonMeatSystem.Say("Phase2", Blue);
            }
        }

        public override void OnKill(NPC npc)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                CrabulonMeatSystem.Say("QuoteDefeated", Blue);
        }
    }
}
