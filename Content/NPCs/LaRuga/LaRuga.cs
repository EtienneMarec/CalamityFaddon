using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.Items.Accessories.Wings;
using CalamityMod.Items.Armor.Hydrothermic;
using CalamityMod.Items.Fishing.FishingRods;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.Ores;
using CalamityMod.Items.Tools;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Items.Weapons.Rogue;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// La Ruga and Lav'e Rugamarius (Godseeker mini-bosses; Lav'e: Polyphemalus addon), Scorinfestation debuff.
// Loot and elements: wiki data (WikiLoot, element system).

namespace CalamityFandom.Content.NPCs.LaRuga
{
    /// <summary>
    /// Wiki: La Ruga.txt — Godseeker mini-boss: 110,000 / 220,000 HP, 0 defense, immune to everything, 22 copper; contact
    /// 4% / 8% of the player's life. Passive at first; within 20 blocks or if hit, it screams then runs toward the player
    /// without gravity. Three hits in 2 s: it latches on and strikes 22 times (1% / 1.5%). Below 50%: it cracks its neck and
    /// screams, Obstructed 5 s; during Obstructed it floats toward the player instead of running, and its contact has a 5% chance
    /// to inflict Scorinfestation (5 min). Rare spawn in the 4th layer of the Abyss; after its first defeat or The
    /// Hive Mind, very rare on the surface at night, and then harmless as long as it is not attacked. Right-click with
    /// Scoria Ore: Lav'e Rugamarius. Not with a Deadflower equipped (DeadflowerLaRuga). Death: it fades away screaming.
    /// [choix] Abyss after the Moon Lord ("Godseeker Mode"), weight 0.01; surface 0.002; only one at a time; it
    /// cracks its neck every 10 s below 50%; jerky run at 7, flight at 4; Obstructed up to 60 blocks.
    /// </summary>
    public class LaRuga : ModNPC
    {
        private enum State { Passive, Scream, Scuttle, Crack }

        private State state { get => (State)(int)NPC.ai[0]; set => NPC.ai[0] = (int)value; }
        private ref float Timer => ref NPC.ai[1];
        /// <summary>Came to the surface: only wakes up if attacked.</summary>
        private bool Surface { get => NPC.ai[2] == 1f; set => NPC.ai[2] = value ? 1f : 0f; }

        public static float Contact => CalamityWorld.revenge || Main.expertMode ? 0.08f : 0.04f;
        public static float Bite => Main.expertMode ? 0.015f : 0.01f;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 120;
            NPC.height = 140;
            NPC.lifeMax = 110000;
            NPC.damage = 1;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.value = 22;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.ScaryScream with { Volume = 0.35f, Pitch = -0.4f };
            NPC.npcSlots = 5f;
            NPC.rarity = 2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(110000, 220000, 220000, 220000);
            NPC.damage = 1;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime });

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.PlayerSafe || spawnInfo.Invasion || NPC.AnyNPCs(Type) || NPC.AnyNPCs(ModContent.NPCType<LaveRugamariusHead>()))
                return 0f;
            if (NPC.downedMoonlord && spawnInfo.Player.Calamity().ZoneAbyssLayer4)
                return 0.01f;
            if ((LaRugaSystem.Defeats > 0 || DownedBossSystem.downedHiveMind) && spawnInfo.Player.ZoneOverworldHeight && !Main.dayTime)
                return 0.002f;
            return 0f;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player near = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
            Surface = !near.Calamity().ZoneAbyss;
            NPC.netUpdate = true;
        }

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            if (state != State.Passive && (target.dead || !target.active))
            {
                NPC.velocity.Y += 0.3f;
                NPC.EncourageDespawn(60);
                return;
            }
            switch (state)
            {
                case State.Passive:
                    NPC.velocity *= 0.9f;
                    if (NPC.justHit || !Surface && NPC.Distance(target.Center) < 20 * 16f)
                        Go(State.Scream);
                    break;
                case State.Scream:
                    NPC.velocity *= 0.9f;
                    if (Timer == 1f)
                        SoundEngine.PlaySound(SoundID.ScaryScream, NPC.Center);
                    if (Timer >= 40f)
                        Go(State.Scuttle);
                    break;
                case State.Scuttle:
                    Face(target);
                    if (target.HasBuff(BuffID.Obstructed))
                        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target.Center) * 4f, 0.05f);
                    else
                    {
                        // Jerky run ("scuttling")
                        float burst = 0.55f + 0.45f * (float)Math.Abs(Math.Sin(Timer * 0.35f));
                        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(target.Center) * 7f * burst, 0.12f);
                    }
                    if (NPC.life < NPC.lifeMax / 2 && Timer >= 600f)
                        Go(State.Crack);
                    break;
                case State.Crack:
                    NPC.velocity *= 0.85f;
                    if (Timer == 1f)
                        SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = -0.5f }, NPC.Center);
                    if (Timer == 30f)
                    {
                        SoundEngine.PlaySound(SoundID.ScaryScream with { Pitch = 0.2f }, NPC.Center);
                        if (Main.LocalPlayer.active && !Main.LocalPlayer.dead && Main.LocalPlayer.Distance(NPC.Center) < 60 * 16f)
                            Main.LocalPlayer.AddBuff(BuffID.Obstructed, 300);
                    }
                    if (Timer >= 50f)
                        Go(State.Scuttle);
                    break;
            }
            Timer++;
        }

        private void Go(State s)
        {
            state = s;
            Timer = 0f;
            NPC.netUpdate = true;
        }

        private void Face(Player target)
        {
            if (Math.Abs(target.Center.X - NPC.Center.X) > 8f)
                NPC.spriteDirection = NPC.direction = target.Center.X > NPC.Center.X ? 1 : -1;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => state == State.Scuttle;

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.SourceDamage.Base = target.statLifeMax2 * Contact;
            modifiers.ScalingArmorPenetration += 1f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (target.HasBuff(BuffID.Obstructed) && Main.rand.NextBool(20))
                target.AddBuff(ModContent.BuffType<Scorinfestation>(), 5 * 60 * 60);
        }

        public override void OnKill() => LaRugaSystem.Defeated();

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 shake = state == State.Crack || state == State.Scream ? Main.rand.NextVector2Circular(2f, 2f) : Vector2.Zero;
            spriteBatch.Draw(tex, NPC.Center + new Vector2(0f, -10f) + shake - screenPos, null, NPC.GetAlpha(drawColor), NPC.velocity.X * 0.02f,
                tex.Size() / 2f, NPC.scale, NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }

        /// <summary>Right-click with Scoria Ore on a passive La Ruga: Lav'e Rugamarius in its place (server).</summary>
        public void Transform()
        {
            if (state != State.Passive)
                return;
            int head = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<LaveRugamariusHead>());
            if (head < Main.maxNPCs)
                Main.npc[head].velocity = new Vector2(0f, -10f);
            SoundEngine.PlaySound(SoundID.ScaryScream with { Pitch = -0.7f }, NPC.Center);
            NPC.active = false;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, NPC.whoAmI);
        }
    }

    /// <summary>
    /// Wiki: Lav_e Rugamarius.txt — 22-segment worm, 600,000 / 645,000 HP (Revengeance), 22 defense, 20% DR,
    /// immune to everything. Crawls toward the player without gravity with tight turns. If the player narrowly dodges it but stays
    /// within reach of the arms, the arms of the nearest segment crack and extend, then slap (5% / 9.5% of life).
    /// At 50%: loud scream, screen darkened until the end; the arms then grab the player and pull them into the mouth,
    /// where they are stuck and bitten 22 times (1% / 1.5%), 0.02% / 0.04% per tick during the grab. Head: 4% / 8% on
    /// contact; tail: 22. Scorinfestation at 5%. Defeated, it does not die: it circles, dives and disappears.
    /// [choix] Arms drawn folded (60% width) then extended in 0.4 s; arm reach 9 blocks, one attack every
    /// 1.5 s; speed 15 (17 below 50%); grab: 40 ticks of pulling then a bite every 6 ticks;
    /// weakened segments ("Weak" sprite) below 50%; "the lights go out" = brightness reduced by 55%.
    /// </summary>
    public class LaveRugamariusHead : ModNPC
    {
        public const int Segments = 22;
        public const float Reach = 9 * 16f;

        public bool Leaving => NPC.ai[0] == 1f;
        private ref float Cooldown => ref NPC.ai[1];
        /// <summary>Striking segment (+1, 0 = none) and its wind-up.</summary>
        public ref float Arming => ref NPC.ai[2];
        public ref float Windup => ref NPC.ai[3];
        public bool Weak => NPC.life < NPC.lifeMax / 2 || Leaving;

        public static float Contact => Main.expertMode ? 0.08f : 0.04f;
        public static float Slap => Main.expertMode ? 0.095f : 0.05f;
        public static float Bite => Main.expertMode ? 0.015f : 0.01f;
        public static float Drain => Main.expertMode ? 0.0004f : 0.0002f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 44;
            NPC.lifeMax = 600000;
            NPC.damage = 1;
            NPC.defense = 22;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.ScaryScream;
            NPC.npcSlots = 10f;
            NPC.netAlways = true;
            NPC.Calamity().DR = 0.2f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(600000, 600000, 645000, 645000);
            NPC.damage = 1;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime });

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.ScaryScream with { Pitch = -0.7f }, NPC.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int previous = NPC.whoAmI;
            for (int i = 1; i < Segments; i++)
            {
                int type = i == Segments - 1 ? ModContent.NPCType<LaveRugamariusTail>() : ModContent.NPCType<LaveRugamariusBody>();
                int segment = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, 0f, previous, NPC.whoAmI, i);
                if (segment >= Main.maxNPCs)
                    break;
                Main.npc[segment].realLife = NPC.whoAmI;
                Main.npc[segment].lifeMax = NPC.lifeMax;
                Main.npc[segment].life = NPC.life;
                Main.npc[segment].netUpdate = true;
                previous = segment;
            }
            NPC.netUpdate = true;
        }

        public override void AI()
        {
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            if (Leaving)
            {
                // Circles, dives, disappears
                NPC.localAI[1]++;
                if (NPC.localAI[1] < 120f)
                    NPC.velocity = NPC.velocity.SafeNormalize(Vector2.UnitY).RotatedBy(0.11f) * 14f;
                else
                    NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(0f, 22f), 0.08f);
                if (NPC.localAI[1] > 260f)
                    NPC.active = false;
                return;
            }

            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            if (target.dead || !target.active || NPC.Distance(target.Center) > 400 * 16f)
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(0f, 24f), 0.05f);
                NPC.EncourageDespawn(120);
                return;
            }
            if (Weak && NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                SoundEngine.PlaySound(SoundID.ScaryScream with { Volume = 1f, Pitch = -0.6f }, NPC.Center);
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.5f }, NPC.Center);
            }

            float speed = Weak ? 17f : 15f;
            Vector2 want = NPC.SafeDirectionTo(target.Center) * speed;
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.06f);
            if (NPC.velocity.Length() < speed * 0.7f)
                NPC.velocity = NPC.velocity.SafeNormalize(want.SafeNormalize(Vector2.UnitY)) * speed * 0.7f;

            // Arms: the segment nearest the player, when they narrowly dodge the head
            if (Arming > 0f)
            {
                Windup++;
                NPC seg = Main.npc[(int)Arming - 1];
                if (Windup == 1f)
                    SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = -0.6f, Volume = 0.9f }, seg.Center);
                if (Windup >= 24f)
                {
                    if (Main.myPlayer == NPC.target && seg.active && target.Distance(seg.Center) < Reach)
                    {
                        if (Weak)
                            target.GetModPlayer<GrabPlayer>().Start(NPC.whoAmI, 40, Bite, Drain);
                        else
                        {
                            int dmg = Math.Max(1, (int)(target.statLifeMax2 * Slap));
                            target.Hurt(PlayerDeathReason.ByNPC(seg.whoAmI), dmg, Math.Sign(target.Center.X - seg.Center.X), armorPenetration: 9999f);
                        }
                    }
                    Arming = 0f;
                    Windup = 0f;
                    Cooldown = 90f;
                }
            }
            else if (--Cooldown <= 0f && Main.netMode != NetmodeID.MultiplayerClient && NPC.Distance(target.Center) > 80f
                && target.GetModPlayer<GrabPlayer>().Grabber < 0)
            {
                NPC nearest = null;
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.ModNPC is LaveRugamariusBody and not LaveRugamariusTail && n.realLife == NPC.whoAmI && n.Distance(target.Center) < Reach
                        && (nearest == null || n.Distance(target.Center) < nearest.Distance(target.Center)))
                        nearest = n;
                if (nearest != null)
                {
                    Arming = nearest.whoAmI + 1;
                    Windup = 0f;
                    NPC.netUpdate = true;
                }
            }
        }

        public override bool CheckDead() => Defeat(NPC);

        /// <summary>Defeated: it does not die, it leaves (HP at 1, no more damage taken).</summary>
        public static bool Defeat(NPC head)
        {
            if (head.ai[0] != 1f)
            {
                head.ai[0] = 1f;
                head.ai[2] = 0f;
                head.localAI[1] = 0f;
                LaRugaSystem.Defeated();
                head.netUpdate = true;
            }
            head.life = 1;
            head.dontTakeDamage = true;
            return false;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => !Leaving;

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.SourceDamage.Base = target.statLifeMax2 * Contact;
            modifiers.ScalingArmorPenetration += 1f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (Main.rand.NextBool(20))
                target.AddBuff(ModContent.BuffType<Scorinfestation>(), 5 * 60 * 60);
        }

        public override bool CheckActive() => false;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => LaveRugamariusBody.Draw(NPC, spriteBatch, screenPos, drawColor, 1f, null);
    }

    /// <summary>Segment: follows the previous one (ai[1]), head ai[2], rank ai[3]; no contact (arms only).</summary>
    public class LaveRugamariusBody : ModNPC
    {
        protected virtual float Gap(NPC previous) => previous.ModNPC is LaveRugamariusHead ? 40f : 36f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 44;
            NPC.lifeMax = 600000;
            NPC.damage = 0;
            NPC.defense = 22;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.dontCountMe = true;
            NPC.netAlways = true;
            NPC.Calamity().DR = 0.2f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.damage = 0;

        public override bool CheckActive() => false;

        public override bool CheckDead()
        {
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (head.active && head.ModNPC is LaveRugamariusHead)
                LaveRugamariusHead.Defeat(head);
            NPC.life = 1;
            return false;
        }

        public override void AI()
        {
            NPC previous = Main.npc[(int)NPC.ai[1]];
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (!head.active || head.ModNPC is not LaveRugamariusHead || !previous.active)
            {
                WormSegment.Lose(NPC);
                return;
            }
            WormSegment.Link(NPC, head);
            NPC.dontTakeDamage = head.dontTakeDamage;
            Vector2 toPrevious = previous.Center - NPC.Center;
            NPC.rotation = toPrevious.ToRotation() + MathHelper.PiOver2;
            NPC.Center = previous.Center - toPrevious.SafeNormalize(Vector2.UnitY) * Gap(previous);
            NPC.velocity = Vector2.Zero;
        }

        /// <summary>Folded arms (60% width), extended during the striking segment's wind-up.</summary>
        public float ArmStretch()
        {
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (head.ModNPC is LaveRugamariusHead worm && worm.Arming == NPC.whoAmI + 1)
                return MathHelper.Lerp(0.6f, 1f, Math.Min(1f, worm.Windup / 24f));
            return 0.6f;
        }

        public static bool Draw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor, float stretchX, Texture2D texture)
        {
            Texture2D tex = texture ?? TextureAssets.Npc[npc.type].Value;
            spriteBatch.Draw(tex, npc.Center - screenPos, null, npc.GetAlpha(drawColor), npc.rotation, tex.Size() / 2f,
                new Vector2(stretchX, 1f) * npc.scale, SpriteEffects.None, 0f);
            return false;
        }

        private static Asset<Texture2D> weak;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPC head = Main.npc[(int)NPC.ai[2]];
            Texture2D tex = null;
            if (head.ModNPC is LaveRugamariusHead worm && worm.Weak)
                tex = (weak ??= ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/LaRuga/LaveRugamariusBodyWeak")).Value;
            return Draw(NPC, spriteBatch, screenPos, drawColor, ArmStretch(), tex);
        }

        public override void Unload() => weak = null;
    }

    /// <summary>Tail: 22 contact damage (wiki), drawn without arms.</summary>
    public class LaveRugamariusTail : LaveRugamariusBody
    {
        protected override float Gap(NPC previous) => 48f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.damage = 22;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.damage = 22;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => Draw(NPC, spriteBatch, screenPos, drawColor, 1f, null);
    }

    /// <summary>
    /// Grab (La Ruga latched on, Lav'e Rugamarius's arms) on the player's side: they are pulled toward the mouth, then stuck and bitten
    /// 22 times. [technique] Handled by the grabbed player's client (position and life belong to it); direct damage (no
    /// invincibility frames between the 22 bites).
    /// </summary>
    public class GrabPlayer : ModPlayer
    {
        public int Grabber = -1;
        private int timer, drag, cooldown;
        private float bite, drain, drained;
        private Vector2 start;
        private readonly Queue<int> laRugaHits = new();

        public void Start(int npc, int dragTicks, float bitePercent, float drainPercent)
        {
            if (Grabber >= 0 || cooldown > 0)
                return;
            Grabber = npc;
            timer = 0;
            drag = dragTicks;
            bite = bitePercent;
            drain = drainPercent;
            drained = 0f;
            start = Player.Center;
        }

        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            if (npc.type != ModContent.NPCType<LaRuga>())
                return;
            laRugaHits.Enqueue((int)Main.GameUpdateCount);
            while (laRugaHits.Count > 0 && Main.GameUpdateCount - laRugaHits.Peek() > 120)
                laRugaHits.Dequeue();
            if (laRugaHits.Count >= 3)
            {
                laRugaHits.Clear();
                Start(npc.whoAmI, 0, LaRuga.Bite, 0f);
            }
        }

        public override void PostUpdate()
        {
            if (cooldown > 0)
                cooldown--;
            if (Grabber < 0 || Player.whoAmI != Main.myPlayer)
                return;
            NPC n = Main.npc[Grabber];
            bool alive = n.active && (n.ModNPC is LaRuga || n.ModNPC is LaveRugamariusHead head && !head.Leaving);
            if (!alive || Player.dead || timer >= drag + 22 * 6)
            {
                Release();
                return;
            }
            timer++;
            if (timer <= drag)
            {
                Player.Center = Vector2.Lerp(start, n.Center, timer / (float)drag);
                drained += Player.statLifeMax2 * drain;
                if (drained >= 1f)
                {
                    int d = (int)drained;
                    drained -= d;
                    Pain(d, false);
                }
            }
            else
            {
                Player.Center = n.Center;
                if ((timer - drag) % 6 == 0)
                    Pain(Math.Max(1, (int)(Player.statLifeMax2 * bite)), true);
            }
            Player.velocity = Vector2.Zero;
            Player.fallStart = (int)(Player.position.Y / 16f);
        }

        private void Pain(int dmg, bool loud)
        {
            Player.statLife -= dmg;
            CombatText.NewText(Player.Hitbox, CombatText.DamagedFriendly, dmg, false, !loud);
            if (loud)
                SoundEngine.PlaySound(SoundID.NPCHit1, Player.Center);
            if (Player.statLife <= 0)
            {
                Player.statLife = 0;
                Player.KillMe(PlayerDeathReason.ByNPC(Grabber), dmg, 0);
            }
        }

        private void Release()
        {
            if (Grabber >= 0 && Main.npc[Grabber].active)
                Player.velocity = -Player.SafeDirectionTo(Main.npc[Grabber].Center, Vector2.UnitY) * 8f + new Vector2(0f, -4f);
            Grabber = -1;
            cooldown = 120;
        }

        public override void OnRespawn() => Grabber = -1;
    }

    /// <summary>
    /// Wiki: La Ruga.txt ("Scorinfestation transformations") — "gradually converts the player's items into equivalent
    /// Scoria items until La Ruga is defeated": swords → Hellfire Flamberge, other melee weapons → Vulcanite Lance, bows
    /// → Continental Greatbow, other ranged weapons → Helstorm, magic → Forbidden Sun, Spy → Subduction Slicer, summon
    /// and classless → Fault Line, blocks → Chaotic Brick, walls → Chaotic Brick Wall, pickaxes and hammers → Seismic
    /// Hampick, axes → Tectonic Truncator, fishing rods → Rift Reeler, Coverings → Hadal Mantle, helmets → a random
    /// Hydrothermic one, chestplates → Hydrothermic Armor, leggings → Hydrothermic Subligar, potions → Scoria Ore,
    /// the rest → Scoria Bar. 5 minutes.
    /// [choix] One item every 10 s (inventory and worn equipment, no coins nor item held by the mouse); "until La
    /// Ruga is defeated" read as reversible: the original items are kept (saved with the character) and given back
    /// at the next defeat of La Ruga or Lav'e Rugamarius (in place if the Scoria item is still there, otherwise the Scoria
    /// item is taken back elsewhere in the inventory and the original given).
    /// </summary>
    public class Scorinfestation : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = false;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex) => player.GetModPlayer<ScorinfestationPlayer>().Infested = true;
    }

    public class ScorinfestationPlayer : ModPlayer
    {
        public bool Infested;
        private int timer;
        private readonly List<(bool armor, int slot, Item original, int converted)> taken = new();
        private Guid world;
        private int baseline;

        public override void ResetEffects() => Infested = false;

        public override void OnEnterWorld()
        {
            Guid id = Main.ActiveWorldFileData.UniqueId;
            if (id != world)
            {
                world = id;
                baseline = LaRugaSystem.Defeats;
            }
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (taken.Count > 0 && LaRugaSystem.Defeats > baseline)
                Restore();
            if (!Infested)
                return;
            if (taken.Count == 0)
            {
                world = Main.ActiveWorldFileData.UniqueId;
                baseline = LaRugaSystem.Defeats;
            }
            if (++timer < 600)
                return;
            timer = 0;
            var slots = new List<(bool, int)>();
            for (int i = 0; i < 50; i++)
                if (Eligible(Player.inventory[i]) && i != Player.selectedItem)
                    slots.Add((false, i));
            for (int i = 0; i < 10; i++)
                if (Eligible(Player.armor[i]))
                    slots.Add((true, i));
            if (slots.Count == 0)
                return;
            var (armor, slot) = slots[Main.rand.Next(slots.Count)];
            Item[] where = armor ? Player.armor : Player.inventory;
            Item original = where[slot];
            int type = ScoriaFor(original);
            if (type <= 0 || type == original.type)
                return;
            Item replacement = new(type);
            if (replacement.maxStack > 1)
                replacement.stack = Math.Min(replacement.maxStack, original.stack);
            taken.Add((armor, slot, original.Clone(), type));
            where[slot] = replacement;
            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.5f, Pitch = -0.4f }, Player.Center);
            for (int d = 0; d < 12; d++)
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.Torch, 0f, -2f, 0, default, 1.4f);
        }

        private static bool Eligible(Item item) =>
            !item.IsAir && !item.IsACoin && !ScoriaTypes.Contains(item.type) && item.type != ModContent.ItemType<ScoriaOre>();

        private static HashSet<int> scoriaTypes;
        private static HashSet<int> ScoriaTypes => scoriaTypes ??= new HashSet<int>(new[]
        {
            ModContent.ItemType<HellfireFlamberge>(), ModContent.ItemType<VulcaniteLance>(), ModContent.ItemType<ContinentalGreatbow>(),
            ModContent.ItemType<Helstorm>(), ModContent.ItemType<ForbiddenSun>(), ModContent.ItemType<SubductionSlicer>(),
            ModContent.ItemType<FaultLine>(), ModContent.ItemType<SeismicHampick>(), ModContent.ItemType<TectonicTruncator>(),
            ModContent.ItemType<RiftReeler>(), ModContent.ItemType<HadalMantle>(), ModContent.ItemType<HydrothermicArmor>(),
            ModContent.ItemType<HydrothermicSubligar>(), ModContent.ItemType<ScoriaBar>(), ModContent.ItemType<HydrothermicHeadMelee>(),
            ModContent.ItemType<HydrothermicHeadRanged>(), ModContent.ItemType<HydrothermicHeadMagic>(), ModContent.ItemType<HydrothermicHeadRogue>(),
            ModContent.ItemType<HydrothermicHeadSummon>(), WikiRecipes.ResolveItem("Chaotic Brick"), WikiRecipes.ResolveItem("Chaotic Brick Wall"),
        });

        /// <summary>Scoria equivalent of an item (table from the La Ruga page).</summary>
        public static int ScoriaFor(Item item)
        {
            if (item.headSlot >= 0 && !item.vanity)
                return Main.rand.Next(5) switch
                {
                    0 => ModContent.ItemType<HydrothermicHeadMelee>(),
                    1 => ModContent.ItemType<HydrothermicHeadRanged>(),
                    2 => ModContent.ItemType<HydrothermicHeadMagic>(),
                    3 => ModContent.ItemType<HydrothermicHeadRogue>(),
                    _ => ModContent.ItemType<HydrothermicHeadSummon>(),
                };
            if (item.bodySlot >= 0 && !item.vanity)
                return ModContent.ItemType<HydrothermicArmor>();
            if (item.legSlot >= 0 && !item.vanity)
                return ModContent.ItemType<HydrothermicSubligar>();
            if (item.accessory)
                return ModContent.ItemType<HadalMantle>();
            if (item.fishingPole > 0)
                return ModContent.ItemType<RiftReeler>();
            if (item.pick > 0 || item.hammer > 0)
                return ModContent.ItemType<SeismicHampick>();
            if (item.axe > 0)
                return ModContent.ItemType<TectonicTruncator>();
            if (item.damage > 0 && item.ammo == AmmoID.None && item.useStyle != ItemUseStyleID.None && !item.consumable)
            {
                if (item.CountsAsClass(DamageClass.Melee))
                    return item.useStyle == ItemUseStyleID.Swing && !item.noMelee ? ModContent.ItemType<HellfireFlamberge>() : ModContent.ItemType<VulcaniteLance>();
                if (item.CountsAsClass(DamageClass.Ranged))
                    return item.useAmmo == AmmoID.Arrow ? ModContent.ItemType<ContinentalGreatbow>() : ModContent.ItemType<Helstorm>();
                if (item.CountsAsClass(DamageClass.Magic))
                    return ModContent.ItemType<ForbiddenSun>();
                if (item.CountsAsClass(ModContent.GetInstance<RogueDamageClass>()))
                    return ModContent.ItemType<SubductionSlicer>();
                return ModContent.ItemType<FaultLine>();
            }
            if (item.createWall > 0)
                return WikiRecipes.ResolveItem("Chaotic Brick Wall");
            if (item.createTile >= 0 && Main.tileSolid[item.createTile])
                return WikiRecipes.ResolveItem("Chaotic Brick");
            if (item.potion || item.consumable && (item.buffType > 0 || item.healLife > 0 || item.healMana > 0))
                return ModContent.ItemType<ScoriaOre>();
            return ModContent.ItemType<ScoriaBar>();
        }

        private void Restore()
        {
            foreach (var (armor, slot, original, converted) in taken)
            {
                Item[] where = armor ? Player.armor : Player.inventory;
                if (where[slot].type == converted)
                {
                    where[slot] = original.Clone();
                    continue;
                }
                // Scoria item moved: take it back where it is (if it is there), then give back the original
                Item moved = Player.inventory.Concat(Player.armor).FirstOrDefault(i => i.type == converted);
                if (moved != null)
                    moved.TurnToAir();
                Player.QuickSpawnItem(Player.GetSource_Misc("Scorinfestation"), original.Clone(), original.stack);
            }
            taken.Clear();
            Player.ClearBuff(ModContent.BuffType<Scorinfestation>());
            baseline = LaRugaSystem.Defeats;
            CombatText.NewText(Player.Hitbox, new Color(255, 140, 60), "Scorinfestation lifted");
        }

        public override void SaveData(TagCompound tag)
        {
            if (taken.Count == 0)
                return;
            tag["scoriaArmor"] = taken.Select(t => t.armor).ToList();
            tag["scoriaSlot"] = taken.Select(t => t.slot).ToList();
            tag["scoriaItem"] = taken.Select(t => ItemIO.Save(t.original)).ToList();
            tag["scoriaType"] = taken.Select(t => t.converted).ToList();
            tag["scoriaWorld"] = world.ToString();
            tag["scoriaBaseline"] = baseline;
        }

        public override void LoadData(TagCompound tag)
        {
            taken.Clear();
            if (!tag.ContainsKey("scoriaItem"))
                return;
            var armor = tag.GetList<bool>("scoriaArmor");
            var slot = tag.GetList<int>("scoriaSlot");
            var items = tag.GetList<TagCompound>("scoriaItem");
            var types = tag.GetList<int>("scoriaType");
            for (int i = 0; i < items.Count; i++)
                taken.Add((armor[i], slot[i], ItemIO.Load(items[i]), types[i]));
            Guid.TryParse(tag.GetString("scoriaWorld"), out world);
            baseline = tag.GetInt("scoriaBaseline");
        }

        public override void Unload() => scoriaTypes = null;
    }

    /// <summary>Defeats of La Ruga (and Lav'e Rugamarius), Lav'e's darkening below 50%, right-click with Scoria Ore.</summary>
    public class LaRugaSystem : ModSystem
    {
        public static int Defeats;
        public static bool LaveDefeated;

        public override void ClearWorld()
        {
            Defeats = 0;
            LaveDefeated = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Defeats > 0)
                tag["laRugaDefeats"] = Defeats;
            if (LaveDefeated)
                tag["laveDefeated"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Defeats = tag.GetInt("laRugaDefeats");
            LaveDefeated = tag.ContainsKey("laveDefeated");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Defeats);
            writer.Write(LaveDefeated);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Defeats = reader.ReadInt32();
            LaveDefeated = reader.ReadBoolean();
        }

        public static void Defeated()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Defeats++;
            if (NPC.AnyNPCs(ModContent.NPCType<LaveRugamariusHead>()))
                LaveDefeated = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        private static bool Dark()
        {
            foreach (NPC n in Main.ActiveNPCs)
                if (n.ModNPC is LaveRugamariusHead head && head.Weak && !head.Leaving)
                    return true;
            return false;
        }

        public override void ModifyLightingBrightness(ref float scale)
        {
            if (Dark())
                scale *= 0.45f;
        }

        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            if (Dark())
            {
                tileColor *= 0.3f;
                backgroundColor *= 0.3f;
            }
        }

        /// <summary>Client: asks the server for the transformation (in single player, directly).</summary>
        public static void Request(int npcIndex)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                if (Main.npc[npcIndex].ModNPC is LaRuga ruga)
                    ruga.Transform();
                return;
            }
            ModPacket p = ModContent.GetInstance<CalamityFandom>().GetPacket();
            p.Write((byte)CalamityFandom.ExtraPacket.LaRugaTransform);
            p.Write((short)npcIndex);
            p.Send();
        }

        public static void Receive(BinaryReader reader)
        {
            int index = reader.ReadInt16();
            if (Main.netMode == NetmodeID.Server && index >= 0 && index < Main.maxNPCs && Main.npc[index].active && Main.npc[index].ModNPC is LaRuga ruga)
                ruga.Transform();
        }
    }

    /// <summary>Right-click on a passive La Ruga with Scoria Ore in hand: one ore consumed, Lav'e Rugamarius.</summary>
    public class LaRugaScoriaPlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || !Main.mouseRight || !Main.mouseRightRelease || Player.mouseInterface
                || Player.HeldItem.type != ModContent.ItemType<ScoriaOre>())
                return;
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.ModNPC is not LaRuga || n.ai[0] != 0f || !n.Hitbox.Contains(Main.MouseWorld.ToPoint()) || Player.Distance(n.Center) > 25 * 16f)
                    continue;
                Player.HeldItem.stack--;
                if (Player.HeldItem.stack <= 0)
                    Player.HeldItem.TurnToAir();
                Main.mouseRightRelease = false;
                LaRugaSystem.Request(n.whoAmI);
                return;
            }
        }
    }
}
