using System;
using System.Collections.Generic;
using CalamityFandom.Content.Biomes;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;
using EvercoldBuff = CalamityFandom.Content.Buffs.Evercold;

// Lower layer of the Sky Abyss (03/12): Illuminal Crystalfish, Sky Lacian, Skylac Dustfish, Stratosoul; Shark
// Mistake and Soul Circle debuffs. Choices: docs/decisions.md, "Ennemis du Sky Abyss".
// [choix] Missing infobox values (Expert, Revengeance): interpolated between Normal and Death.

namespace CalamityFandom.Content.NPCs.SkyAbyss
{
    /// <summary>Base of the Sky Abyss fish: swims in water, falls out of water, fights between enemies without loot.</summary>
    public abstract class SkyAbyssFish : ModNPC
    {
        /// <summary>NPC types that the fish take for sharks (Skyline Shark, next batch).</summary>
        public static readonly HashSet<int> SharkNPCs = new();

        /// <summary>Baby sharks (Baby Skyline Shark): targeted before sharks and the player (page).</summary>
        public static readonly HashSet<int> BabyNPCs = new();

        /// <summary>Other prey of the Illuminal Crystalfish (Hyperfish, Esserwyrm: next batches).</summary>
        public static readonly HashSet<int> CrystalfishPrey = new();

        /// <summary>Killed by another enemy: no loot (biome page).</summary>
        internal bool killedByEnemy;

        protected int HitCooldown
        {
            get => (int)NPC.localAI[3];
            set => NPC.localAI[3] = value;
        }

        /// <summary>Linear interpolation Normal → Death for values the infobox does not give.</summary>
        public static int Lerp4(int normal, int death) =>
            Dv.Dv(normal, normal + (death - normal) / 3, normal + 2 * (death - normal) / 3, death);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<CrushDepth>()] = true;
        }

        protected void BaseDefaults(int w, int h)
        {
            NPC.width = w;
            NPC.height = h;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.knockBackResist = 0.5f;
            NPC.HitSound = SoundID.NPCHit25;
            NPC.DeathSound = SoundID.NPCDeath28;
            NPC.value = Item.buyPrice(silver: 1);
            SpawnModBiomes = new[] { ModContent.GetInstance<SkyAbyssLowerBiome>().Type };
        }

        public static bool IsShark(Player p) => p.active && !p.dead && p.HasBuff<SharkMistake>();

        /// <summary>Nearest shark (player with Shark Mistake or shark NPC), or null.</summary>
        public static Entity FindShark(Vector2 from, float range, bool players = true, Func<NPC, bool> extra = null)
        {
            Entity best = null;
            float bestD = range;
            foreach (NPC n in Main.ActiveNPCs)
                if (BabyNPCs.Contains(n.type) && Vector2.Distance(from, n.Center) < bestD)
                {
                    best = n;
                    bestD = Vector2.Distance(from, n.Center);
                }
            if (best != null)
                return best;
            if (players)
                foreach (Player p in Main.ActivePlayers)
                    if (IsShark(p) && Vector2.Distance(from, p.Center) < bestD)
                    {
                        best = p;
                        bestD = Vector2.Distance(from, p.Center);
                    }
            foreach (NPC n in Main.ActiveNPCs)
                if ((SharkNPCs.Contains(n.type) || extra?.Invoke(n) == true) && Vector2.Distance(from, n.Center) < bestD)
                {
                    best = n;
                    bestD = Vector2.Distance(from, n.Center);
                }
            return best;
        }

        /// <summary>Contact hit on another NPC (server), 1 every half second.</summary>
        protected void HitNPC(NPC victim, int damage)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || HitCooldown > 0 || !NPC.Hitbox.Intersects(victim.Hitbox))
                return;
            HitCooldown = 30;
            if (victim.ModNPC is SkyAbyssFish fish && victim.life <= damage)
                fish.killedByEnemy = true;
            victim.SimpleStrikeNPC(damage, Math.Sign(victim.Center.X - NPC.Center.X), noPlayerInteraction: true);
        }

        /// <summary>Hunt of the Illuminal Crystalfish (and its ghost): sharks and other prey, otherwise back and forth.</summary>
        protected void Chase(float speed)
        {
            Entity target = FindShark(NPC.Center, 900f, true, n => CrystalfishPrey.Contains(n.type));
            if (target == null)
            {
                Wander(2f);
                return;
            }
            SwimTo(target.Center, speed, 15f);
            if (target is NPC victim)
                HitNPC(victim, NPC.damage);
        }

        /// <summary>Swims toward a position (inertia).</summary>
        protected void SwimTo(Vector2 target, float speed, float inertia)
        {
            Vector2 want = NPC.SafeDirectionTo(target) * speed;
            NPC.velocity = (NPC.velocity * (inertia - 1f) + want) / inertia;
        }

        /// <summary>Slow back and forth, turns around at walls.</summary>
        protected void Wander(float speed)
        {
            if (NPC.direction == 0)
                NPC.direction = Main.rand.NextBool() ? 1 : -1;
            if (NPC.collideX)
                NPC.direction = -NPC.direction;
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, NPC.direction * speed, 0.05f);
            NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, (float)Math.Sin(NPC.whoAmI + Main.GameUpdateCount / 40f) * 0.6f, 0.05f);
        }

        public sealed override void AI()
        {
            if (HitCooldown > 0)
                HitCooldown--;
            if (!NPC.wet && OutOfWater())
                return;
            NPC.rotation = NPC.velocity.X * 0.03f;
            FishAI();
            if (Math.Abs(NPC.velocity.X) > 0.2f)
                NPC.spriteDirection = NPC.velocity.X > 0 ? 1 : -1;
        }

        protected abstract void FishAI();

        /// <summary>Out of water; true = the swimming AI is skipped. By default: falls and flops around.</summary>
        protected virtual bool OutOfWater()
        {
            NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.3f, 10f);
            NPC.velocity.X *= 0.95f;
            NPC.rotation += NPC.velocity.X * 0.02f;
            return true;
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => killedByEnemy = false;

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.friendly)
                killedByEnemy = false;
        }

        public override bool PreKill() => !killedByEnemy;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = DrawTexture;
            SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, tex.Size() / 2f, NPC.scale, fx, 0f);
            return false;
        }

        protected virtual Texture2D DrawTexture => TextureAssets.Npc[Type].Value;
    }

    /// <summary>
    /// Wiki: Illuminal Crystalfish.txt — crystal fish of the lower layer: rushes at its enemies (contact
    /// 320 → 620 in Death, Moon Burnt 5 → 20 s); does not attack the player (biome page) but the Hyperfish, the Esserwyrm,
    /// the Skyline Sharks and anything the Sky Lacians take for a shark. Death: a ghost every 5 s, with infinite
    /// life, that dies with it. 4,000 → 12,000 HP, defense 60.
    /// </summary>
    public class IlluminalCrystalfish : SkyAbyssFish
    {
        public override void SetDefaults()
        {
            BaseDefaults(70, 32);
            NPC.lifeMax = 4000;
            NPC.damage = 320;
            NPC.defense = 60;
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Nightwither>()] = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Lerp4(4000, 12000) * balance);
            NPC.damage = Lerp4(320, 620);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Water && spawnInfo.Player.InModBiome<SkyAbyssLowerBiome>() ? 0.15f : 0f;

        protected override void FishAI() => Chase(11f);

        public override void PostAI()
        {
            // Death: a ghost every 5 s ([choix] 6 at most)
            if (!CalamityWorld.death || Main.netMode == NetmodeID.MultiplayerClient || ++NPC.ai[1] < 300f)
                return;
            NPC.ai[1] = 0f;
            int ghost = ModContent.NPCType<IlluminalCrystalfishGhost>();
            int count = 0;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == ghost && (int)n.ai[0] == NPC.whoAmI)
                    count++;
            if (count < 6)
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y + 16, ghost, ai0: NPC.whoAmI);
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => IsShark(target);

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) =>
            target.AddBuff(ModContent.BuffType<Nightwither>(), CalamityWorld.death ? 1200 : 300);
    }

    /// <summary>Illuminal Crystalfish ghost (Death): infinite life, dies with its fish.</summary>
    public class IlluminalCrystalfishGhost : SkyAbyssFish
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
        }

        public override void SetDefaults()
        {
            BaseDefaults(70, 32);
            NPC.lifeMax = 1;
            NPC.damage = 320;
            NPC.dontTakeDamage = true;
            NPC.immortal = true;
            NPC.alpha = 110;
            NPC.value = 0;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.damage = Lerp4(320, 620);

        protected override void FishAI()
        {
            NPC parent = Main.npc[(int)NPC.ai[0]];
            if (!parent.active || parent.type != ModContent.NPCType<IlluminalCrystalfish>())
            {
                NPC.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                return;
            }
            Chase(10f);
        }

        public override bool CheckActive() => false;

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => IsShark(target);

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<Nightwither>(), 1200);
    }

    /// <summary>
    /// Wiki: Sky Lacian.txt — rushes at Skyline Sharks and Skylac Dustfish (contact 180 → 480); does not attack the
    /// player, unless they attack it: they become a "shark" (Shark Mistake as long as the fish lives) for the Sky Lacians and
    /// the Illuminal Crystalfish. Death: faster, Evercold flames (120, 5 s); below 30% life, the flames
    /// circle it and give it 30 defense. 8,000 → 22,000 HP, defense 60. On June 1st: "Baby Eater".
    /// </summary>
    public class SkyLacian : SkyAbyssFish
    {
        private int accuser = -1;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<EvercoldBuff>()] = true;
        }

        public override void SetDefaults()
        {
            BaseDefaults(70, 34);
            NPC.lifeMax = 8000;
            NPC.damage = 180;
            NPC.defense = 60;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Lerp4(8000, 22000) * balance);
            NPC.damage = Lerp4(180, 480);
        }

        public override void ModifyTypeName(ref string typeName)
        {
            if (DateTime.Now.Month == 6 && DateTime.Now.Day == 1)
                typeName = "Baby Eater";
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Water && spawnInfo.Player.InModBiome<SkyAbyssLowerBiome>() ? 0.2f : 0f;

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitByItem(player, item, hit, damageDone);
            Accuse(player.whoAmI);
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitByProjectile(projectile, hit, damageDone);
            if (projectile.friendly && projectile.owner >= 0 && projectile.owner < Main.maxPlayers)
                Accuse(projectile.owner);
        }

        private void Accuse(int player)
        {
            accuser = player;
            Main.player[player].AddBuff(ModContent.BuffType<SharkMistake>(), 120);
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => IsShark(target);

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (CalamityWorld.death)
                target.AddBuff(ModContent.BuffType<EvercoldBuff>(), 300);
        }

        protected override void FishAI()
        {
            // Shark Mistake as long as the fish lives ([choix] renewed every second, 2 s)
            if (accuser >= 0 && Main.GameUpdateCount % 60 == 0)
            {
                Player a = Main.player[accuser];
                if (a.active && !a.dead && a.Distance(NPC.Center) < 3000f)
                    a.AddBuff(ModContent.BuffType<SharkMistake>(), 120);
                else
                    accuser = -1;
            }
            bool death = CalamityWorld.death;
            bool low = death && NPC.life < NPC.lifeMax * 0.3f;
            NPC.defense = NPC.defDefense + (low ? 30 : 0);
            Entity target = FindShark(NPC.Center, 1000f, true, n => n.type == ModContent.NPCType<SkylacDustfish>());
            if (target == null)
            {
                Wander(2f);
                return;
            }
            // Dashes: wind-up every 50 frames
            float speed = death ? 16f : 12f;
            if (++NPC.ai[0] >= 50f)
            {
                NPC.ai[0] = 0f;
                NPC.velocity = NPC.SafeDirectionTo(target.Center) * speed;
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.4f }, NPC.Center);
            }
            NPC.velocity *= 0.98f;
            if (target is NPC victim)
                HitNPC(victim, NPC.damage);
            if (!death || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int flame = ModContent.ProjectileType<LacianEvercoldFlame>();
            int dmg = Dv.ProjDamage(120, 120, 120, 120);
            if (low)
            {
                // Below 30%: 3 orbiting flames
                int orbiting = 0;
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.type == flame && (int)p.ai[0] == NPC.whoAmI && p.ai[1] >= 0f)
                        orbiting++;
                for (int k = orbiting; k < 3; k++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, flame, dmg, 0f, Main.myPlayer, NPC.whoAmI, k * MathHelper.TwoPi / 3f);
            }
            else if (++NPC.ai[1] >= 90f && target is Player)
            {
                NPC.ai[1] = 0f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(target.Center) * 9f, flame, dmg, 0f, Main.myPlayer, NPC.whoAmI, -1f);
            }
        }
    }

    /// <summary>Sky Lacian's Evercold flame: fired (ai1 &lt; 0) or orbiting around it (ai1 = starting angle).</summary>
    public class LacianEvercoldFlame : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FrostBlastHostile;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.timeLeft = 300;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.ai[1] >= 0f)
            {
                NPC owner = Main.npc[(int)Projectile.ai[0]];
                if (!owner.active || owner.type != ModContent.NPCType<SkyLacian>())
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.timeLeft = 2;
                float angle = Projectile.ai[1] + Main.GameUpdateCount * 0.06f;
                Projectile.Center = owner.Center + angle.ToRotationVector2() * 70f;
            }
            Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), DustID.IceTorch, Vector2.Zero, 0, default, 1.6f);
            d.noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<EvercoldBuff>(), 300);

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>
    /// Wiki: Skylac Dustfish.txt — swims left to right until it is hit, then drops clouds of Skylac Sand
    /// that hurt (200 → 800). Death: invisible for 4 s and swims toward the player after a hit. 4,000 → 12,000 HP, defense 0.
    /// </summary>
    public class SkylacDustfish : SkyAbyssFish
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Nightwither>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<EvercoldBuff>()] = true;
        }

        public override void SetDefaults()
        {
            BaseDefaults(30, 22);
            NPC.lifeMax = 4000;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0.8f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) =>
            NPC.lifeMax = (int)(Lerp4(4000, 12000) * balance);

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Water && spawnInfo.Player.InModBiome<SkyAbyssLowerBiome>() ? 0.2f : 0f;

        public override void HitEffect(NPC.HitInfo hit)
        {
            // [choix] A cloud of 3 balls at most every 1/2 s
            if (NPC.ai[1] > 0f || Main.netMode == NetmodeID.MultiplayerClient || NPC.life <= 0)
                return;
            NPC.ai[1] = 30f;
            for (int k = 0; k < 3; k++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Circular(2.5f, 2.5f),
                    ModContent.ProjectileType<SkylacSandCloud>(), Dv.ProjDamage(200, 400, 600, 800), 0f, Main.myPlayer);
            if (CalamityWorld.death)
                NPC.ai[2] = 240f;
            NPC.netUpdate = true;
        }

        protected override void FishAI()
        {
            if (NPC.ai[1] > 0f)
                NPC.ai[1]--;
            // Death: invisible for 4 s and rushes at the player
            if (NPC.ai[2] > 0f)
            {
                NPC.ai[2]--;
                NPC.alpha = 255;
                NPC.TargetClosest(false);
                SwimTo(Main.player[NPC.target].Center, 6f, 20f);
                return;
            }
            NPC.alpha = 0;
            Wander(2.5f);
        }
    }

    /// <summary>Skylac Sand cloud: drifts slowly for 3 s.</summary>
    public class SkylacSandCloud : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SandnadoHostileMark;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.hostile = true;
            Projectile.timeLeft = 180;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.97f;
            for (int k = 0; k < 2; k++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 120, new Color(80, 130, 230), 1.8f);
                d.noGravity = true;
                d.velocity *= 0.3f;
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>
    /// Wiki: Stratosoul.txt — small soul that circles the Sky Lacians; if it sees a player or a Skyline Shark,
    /// circles them and gives them Shark Mistake (20 s). Death: also slows, Soul Circle (motionless as long as the souls
    /// around live), more life and defense; wanders in groups of 5 at the border of the two layers. 400 → 3,600 HP,
    /// defense 5 → 60, immune to knockback.
    /// </summary>
    public class Stratosoul : SkyAbyssFish
    {
        public override void SetDefaults()
        {
            BaseDefaults(16, 26);
            NPC.lifeMax = 400;
            NPC.damage = 0;
            NPC.defense = 5;
            NPC.knockBackResist = 0f;
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath39;
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<SharkMistake>()] = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Lerp4(400, 3600) * balance);
            NPC.defense = NPC.defDefense = Lerp4(5, 60);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!spawnInfo.Water)
                return 0f;
            if (CalamityWorld.death)
                // Death: in groups, near the border of the layers
                return SkyAbyssSystem.Layer(new Point(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY)) > 0
                    && Math.Abs(spawnInfo.SpawnTileY - SkyAbyssSystem.Middle) < 25 ? 0.15f : 0f;
            return spawnInfo.Player.InModBiome<SkyAbyssLowerBiome>() ? 0.25f : 0f;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            // Death: 4 other souls with the first one
            if (CalamityWorld.death && source is not Terraria.DataStructures.EntitySource_Parent && Main.netMode != NetmodeID.MultiplayerClient)
                for (int k = 0; k < 4; k++)
                    NPC.NewNPC(NPC.GetSource_FromThis(), (int)NPC.Center.X + Main.rand.Next(-40, 41), (int)NPC.Center.Y + Main.rand.Next(-40, 41), Type);
        }

        private bool Angry => NPC.ai[0] == 1f;

        protected override Texture2D DrawTexture =>
            Angry ? ModContent.Request<Texture2D>(Texture + "_Evil").Value : base.DrawTexture;

        protected override void FishAI()
        {
            NPC.spriteDirection = 1;
            // Target: a player in sight within 25 tiles, or a shark
            Entity target = null;
            Player p = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
            if (p.active && !p.dead && p.Distance(NPC.Center) < 400f && Collision.CanHitLine(NPC.Center, 1, 1, p.Center, 1, 1))
                target = p;
            target ??= FindShark(NPC.Center, 400f, false);
            NPC.ai[0] = target != null ? 1f : 0f;
            if (target == null && !CalamityWorld.death)
            {
                // Circles the nearest Sky Lacian
                NPC lacian = null;
                float best = 800f;
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.type == ModContent.NPCType<SkyLacian>() && n.Distance(NPC.Center) < best)
                    {
                        lacian = n;
                        best = n.Distance(NPC.Center);
                    }
                target = lacian;
            }
            if (target == null)
            {
                Wander(1.5f);
                return;
            }
            float angle = NPC.whoAmI * 1.3f + Main.GameUpdateCount * 0.04f;
            SwimTo(target.Center + angle.ToRotationVector2() * 80f, 8f, 10f);
            if (target is Player player && NPC.Distance(player.Center) < 140f)
            {
                if (!player.HasBuff<SharkMistake>())
                    player.AddBuff(ModContent.BuffType<SharkMistake>(), 1200);
                if (CalamityWorld.death)
                {
                    player.AddBuff(BuffID.Slow, 60);
                    player.AddBuff(ModContent.BuffType<SoulCircle>(), 45);
                }
            }
        }
    }

    /// <summary>
    /// Wiki: (Shark Mistake) — "everyone thinks youre a shark, accept it": the Sky Lacians and Illuminal Crystalfish
    /// attack you. Debuff of the Sky Lacian and the Stratosoul.
    /// </summary>
    public class SharkMistake : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }

    /// <summary>"abyssal powers arent letting you move": motionless as long as Stratosouls circle around (Death).</summary>
    public class SoulCircle : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.velocity = Vector2.Zero;
            player.controlLeft = player.controlRight = player.controlUp = player.controlDown = player.controlJump = false;
            player.gravity = 0f;
        }
    }
}
