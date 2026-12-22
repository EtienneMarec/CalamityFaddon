using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Content.Buffs;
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
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.Umbrus
{
    /// <summary>
    /// Wiki: Purgatory Arbiter_ Umbrus.txt — Epilogue superboss, after the Boss Rush, summoned with Genesis (which glows
    /// until it falls from the sky). Phase 1, fixed cycle: teleports that leave Nox Explosions; telegraphed fall
    /// with the paths of the Nox Spikes; dash at the player shooting Nox Comets in a wave; Nox Rifts that shoot Nox
    /// Blasts. Phase 2: 3 dashes after teleporting (trail of explosions); fan of Nox Spikes from the side; back and forth
    /// above the player raining comets; motionless, its hands go up and down from the corners
    /// shooting spikes and Nox Fireballs; circles the player shooting homing Nox Shards. Thresholds
    /// (normal / Expert / Revengeance / Death): on spawn, 5 rings of spikes on the player; 85/90/95/100%: invincible
    /// while 3 Chaos Constructs are defeated; 75/80/85/90%: two phase 1 attacks at once; 60/65/70/80%: phase 2
    /// (dark veil); 45/50/55/80%: 1/1/1/2 Chaos Constructs invincible until the end; 10/10/10/20%: Nox Ray.
    /// Umbric Fumes (10 s on contact, explosions, ray; 5 s the rest). Damage doubled if it is enraged.
    /// Choices: `docs/decisions.md`, batch of 01/12 (5). Superboss: no Taming.
    /// </summary>
    [AutoloadBossHead]
    public class Umbrus : ModNPC
    {
        private enum Move { Teleports, Fall, Comets, Rifts, Charges, SideSpikes, RainComets, Hands, Revolve, Ray, Constructs }

        private Move move;
        private int timer, cycleIndex, secondary = -1;
        private bool phase2, constructsDone, permanentDone, rayUnlocked, doubleAttacks;
        private Vector2 arena, aim;

        private Player Target => Main.player[NPC.target];
        private static bool Rev => CalamityWorld.revenge;
        private static bool DeathMode => CalamityWorld.death;
        private float Speed => (Rev ? 1.3f : 1f) * (Main.getGoodWorld ? 1.15f : 1f);
        public static float ProjSpeed => (Rev ? 1.15f : 1f) * (Main.getGoodWorld ? 1.25f : 1f);
        private float ArenaRadius => (DeathMode ? 110 : 150) * 16f;
        public bool Enraged => Target.active && Target.Distance(arena) > ArenaRadius;
        public static bool Phase2Active;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            foreach (int b in new[] { BuffID.Confused, ModContent.BuffType<PearlAura>(), ModContent.BuffType<HolyFlames>(), ModContent.BuffType<GodSlayerInferno>(), ModContent.BuffType<AstralInfectionDebuff>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][b] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 200;
            NPC.height = 260;
            NPC.lifeMax = 3750440;
            NPC.damage = 430;
            NPC.defense = 130;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath59;
            NPC.value = Item.buyPrice(platinum: 50) / 5;
            NPC.npcSlots = 30f;
            NPC.netAlways = true;
            NPC.Calamity().DR = 0.23f;
            if (!Main.dedServ)
                Music = MusicID.LunarBoss;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(3750440, 5630000, 7120500, 9331000) * balance);
            NPC.damage = Dv.Dv(430, 671, 715, 833);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Umbrus.Bestiary"));

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)move);
            writer.Write(timer);
            writer.Write(cycleIndex);
            writer.Write(secondary);
            writer.Write(phase2);
            writer.Write(constructsDone);
            writer.Write(permanentDone);
            writer.Write(rayUnlocked);
            writer.Write(doubleAttacks);
            writer.WriteVector2(arena);
            writer.WriteVector2(aim);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            move = (Move)reader.ReadByte();
            timer = reader.ReadInt32();
            cycleIndex = reader.ReadInt32();
            secondary = reader.ReadInt32();
            phase2 = reader.ReadBoolean();
            constructsDone = reader.ReadBoolean();
            permanentDone = reader.ReadBoolean();
            rayUnlocked = reader.ReadBoolean();
            doubleAttacks = reader.ReadBoolean();
            arena = reader.ReadVector2();
            aim = reader.ReadVector2();
        }

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        public override void OnSpawn(IEntitySource source)
        {
            if (Main.getGoodWorld)
                NPC.scale = 0.55f;
            NPC.TargetClosest();
            arena = Target.Center;
            NPC.velocity = new Vector2(0f, 20f);
            timer = -120;
            SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.6f }, NPC.Center);
            // Death: 3 Chaos Constructs right away
            if (DeathMode && Server)
                SummonConstructs(3, false);
        }

        // ------------------------------------------------------------- damage and projectiles

        private int Big => Dmg(430, 671, 715, 833);
        private int Small => Dmg(350, 560, 592, 608);

        /// <summary>Projectile damage from the wiki, Death +33%, doubled if it is enraged.</summary>
        private int Dmg(int n, int e, int r, int d) =>
            (int)(Dv.ProjDamage(n, e, r, d) * (DeathMode ? 1.33f : 1f) * (Enraged ? 2f : 1f));

        private void Shoot<T>(Vector2 pos, Vector2 vel, int damage, float ai0 = 0f, float ai1 = 0f) where T : ModProjectile
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, vel * ProjSpeed, ModContent.ProjectileType<T>(), damage, 0f, Main.myPlayer, ai0, ai1);
        }

        private void SummonConstructs(int n, bool invincible)
        {
            if (Main.masterMode)
                n++;
            for (int i = 0; i < n; i++)
            {
                Vector2 at = Target.Center + new Vector2((i - (n - 1) / 2f) * 260f, -400f);
                NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, ModContent.NPCType<ChaosConstruct>(), 0, NPC.whoAmI, invincible ? 1f : 0f);
            }
        }

        private int VulnerableConstructs() => Main.npc.Count(n => n.active && n.type == ModContent.NPCType<ChaosConstruct>() && n.ai[1] == 0f);

        // ------------------------------------------------------------- IA

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target == 255 || Target.dead || !Target.active)
            {
                NPC.TargetClosest();
                if (Target.dead || !Target.active)
                {
                    NPC.velocity.Y -= 0.6f;
                    NPC.EncourageDespawn(10);
                    return;
                }
            }
            Player p = Target;
            Phase2Active = phase2;
            NPC.damage = (int)(Dv.Dv(430, 671, 715, 833) * (Enraged ? 2f : 1f));
            Lighting.AddLight(NPC.Center, 0.5f, 0.2f, 0.7f);
            if (Main.rand.NextBool(4) && !Main.dedServ)
            {
                Vector2 edge = arena + Main.rand.NextVector2CircularEdge(ArenaRadius, ArenaRadius);
                if (Main.LocalPlayer.Distance(edge) < 1400f)
                    Dust.NewDustPerfect(edge, DustID.Shadowflame, Vector2.Zero, 0, default, 2f).noGravity = true;
            }

            // Life thresholds (normal / Expert / Revengeance / Death)
            float life = NPC.life / (float)NPC.lifeMax * 100f;
            if (Server)
            {
                if (!constructsDone && life <= Dv.Dv(85, 90, 95, 100) && move != Move.Constructs && !DeathMode)
                {
                    constructsDone = true;
                    SummonConstructs(3, false);
                    NewMove(Move.Constructs);
                }
                if (DeathMode)
                    constructsDone = true;
                if (!doubleAttacks && life <= Dv.Dv(75, 80, 85, 90))
                    doubleAttacks = true;
                if (!phase2 && life <= Dv.Dv(60, 65, 70, 80))
                {
                    phase2 = true;
                    ServerSound.Play(SoundID.Roar with { Pitch = -0.8f }, NPC.Center);
                    cycleIndex = 0;
                    if (DeathMode && !permanentDone)
                    {
                        permanentDone = true;
                        SummonConstructs(Dv.Dv(1, 1, 1, 2), true);
                    }
                    NewMove(Move.Charges);
                }
                if (!permanentDone && life <= Dv.Dv(45, 50, 55, 80))
                {
                    permanentDone = true;
                    SummonConstructs(Dv.Dv(1, 1, 1, 2), true);
                }
                if (!rayUnlocked && life <= Dv.Dv(10, 10, 10, 20))
                    rayUnlocked = true;
            }
            NPC.dontTakeDamage = move == Move.Constructs;

            timer++;
            if (timer < 0)
            {
                // Spawn fall then 5 rings of spikes on the player
                NPC.velocity *= 0.96f;
                if (timer > -110 && timer % 20 == 0 && timer < 0 && Server)
                    SpikeRing(p.Center, 8, 70f);
                return;
            }
            switch (move)
            {
                case Move.Teleports: Teleports(p); break;
                case Move.Fall: Fall(p); break;
                case Move.Comets: Comets(p); break;
                case Move.Rifts: Rifts(p); break;
                case Move.Charges: Charges(p); break;
                case Move.SideSpikes: SideSpikes(p); break;
                case Move.RainComets: RainComets(p); break;
                case Move.Hands: Hands(p); break;
                case Move.Revolve: Revolve(p); break;
                case Move.Ray: Ray(p); break;
                case Move.Constructs:
                    NPC.velocity *= 0.9f;
                    if (VulnerableConstructs() == 0 && timer > 60)
                        NextMove();
                    break;
            }
            // 75/80/85/90%: a second phase 1 attack at the same time
            if (doubleAttacks && !phase2 && secondary >= 0 && move != Move.Constructs)
                Secondary(p);
            NPC.spriteDirection = p.Center.X > NPC.Center.X ? 1 : -1;
        }

        private void NewMove(Move m)
        {
            move = m;
            timer = 0;
            NPC.netUpdate = true;
        }

        private void NextMove()
        {
            if (!Server)
                return;
            Move[] cycle = phase2
                ? new[] { Move.Charges, Move.SideSpikes, Move.RainComets, Move.Hands, Move.Revolve }
                : new[] { Move.Teleports, Move.Fall, Move.Comets, Move.Rifts };
            if (phase2 && rayUnlocked && move != Move.Ray && cycleIndex % cycle.Length == 0)
            {
                NewMove(Move.Ray);
                return;
            }
            Move next = cycle[cycleIndex++ % cycle.Length];
            secondary = doubleAttacks ? Main.rand.Next(4) : -1;
            NewMove(next);
            timer = -(int)(30 / Speed);
        }

        private void Hover(Vector2 spot, float lerp = 0.08f) => NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * lerp * Speed, 0.2f);

        private void Teleport(Vector2 to)
        {
            Shoot<UmbrusNoxExplosion>(NPC.Center, Vector2.Zero, Big);
            NPC.Center = to;
            NPC.velocity = Vector2.Zero;
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            if (!Main.dedServ)
                for (int i = 0; i < 40; i++)
                    Dust.NewDustPerfect(NPC.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(10f, 10f), 0, default, 2f).noGravity = true;
            NPC.netUpdate = true;
        }

        private void SpikeRing(Vector2 center, int n, float radius)
        {
            for (int i = 0; i < n; i++)
            {
                Vector2 dir = (MathHelper.TwoPi * i / n).ToRotationVector2();
                Shoot<NoxSpike>(center + dir * radius, dir * 0.01f, Small, 90f);
            }
        }

        // ------------------------------------------------------------- phase 1

        private void Teleports(Player p)
        {
            int every = (int)(45 / Speed);
            if (timer % every == 0 && Server)
                Teleport(p.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(300f, 450f));
            NPC.velocity *= 0.9f;
            if (timer >= every * 3 + 20)
                NextMove();
        }

        private void Fall(Player p)
        {
            int telegraph = (int)(60 / Speed);
            if (timer < telegraph)
            {
                Hover(p.Center + new Vector2(0f, -420f), 0.12f);
                aim = p.Center;
                if (!Main.dedServ && timer % 2 == 0)
                    for (int k = -3; k <= 3; k++)
                    {
                        Vector2 path = new Vector2(k * 0.35f, 1f).SafeNormalize(Vector2.UnitY);
                        Dust.NewDustPerfect(NPC.Center + path * Main.rand.NextFloat(80f, 700f), DustID.Shadowflame, Vector2.Zero, 0, default, 1.2f).noGravity = true;
                    }
                return;
            }
            if (timer == telegraph)
            {
                SoundEngine.PlaySound(SoundID.Item74, NPC.Center);
                for (int k = -3; k <= 3; k++)
                    Shoot<NoxSpike>(NPC.Center, new Vector2(k * 0.35f, 1f).SafeNormalize(Vector2.UnitY) * 13f, Small);
            }
            NPC.velocity = new Vector2(0f, 30f * Speed);
            if (timer >= telegraph + 35)
            {
                Shoot<UmbrusNoxExplosion>(NPC.Center, Vector2.Zero, Big);
                NPC.velocity = Vector2.Zero;
                NextMove();
            }
        }

        private void Comets(Player p)
        {
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(p.Center) * 13f * Speed, 0.05f);
            if (timer % (int)(15 / Speed) == 0)
                Shoot<NoxComet>(NPC.Center, NPC.SafeDirectionTo(p.Center) * 10f, Small, Main.rand.NextBool() ? 1f : -1f);
            if (timer >= 150)
                NextMove();
        }

        private void Rifts(Player p)
        {
            Hover(p.Center + new Vector2(0f, -380f));
            if (timer == 1 && Server)
            {
                int rifts = Rev ? 4 : 3;
                for (int i = 0; i < rifts; i++)
                {
                    Vector2 at = p.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(380f, 520f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<NoxRift>(), Big, 0f, Main.myPlayer, NPC.target);
                }
            }
            if (timer >= 200)
                NextMove();
        }

        /// <summary>Second simultaneous attack (75/80/85/90%): trail of explosions, comets, spikes or shards.</summary>
        private void Secondary(Player p)
        {
            switch (secondary)
            {
                case 0:
                    if (timer % 20 == 0)
                        Shoot<UmbrusNoxExplosion>(NPC.Center, Vector2.Zero, Big);
                    break;
                case 1:
                    if (timer % 40 == 20)
                        Shoot<NoxComet>(NPC.Center, NPC.SafeDirectionTo(p.Center) * 9f, Small, 1f);
                    break;
                case 2:
                    if (timer % 60 == 30 && Server)
                        SpikeRing(NPC.Center, 10, 40f);
                    break;
                default:
                    if (timer % 30 == 15)
                        Shoot<NoxShard>(NPC.Center, Main.rand.NextVector2Unit() * 8f, Small);
                    break;
            }
        }

        // ------------------------------------------------------------- phase 2

        private void Charges(Player p)
        {
            int each = (int)(60 / Speed);
            int local = timer % each;
            if (local == 0 && Server)
            {
                Teleport(p.Center + new Vector2(Main.rand.NextBool() ? -600f : 600f, Main.rand.NextFloat(-200f, 200f)));
                aim = p.Center - NPC.Center;
            }
            if (local < 15)
                NPC.velocity *= 0.8f;
            else
            {
                NPC.velocity = aim.SafeNormalize(Vector2.UnitX) * 30f * Speed;
                if (local % 6 == 0)
                    Shoot<UmbrusNoxExplosion>(NPC.Center, Vector2.Zero, Big);
            }
            if (timer >= each * 3)
                NextMove();
        }

        private void SideSpikes(Player p)
        {
            float side = NPC.Center.X < p.Center.X ? -1f : 1f;
            Hover(p.Center + new Vector2(side * 620f, -60f));
            if (timer % (int)(45 / Speed) == 20)
            {
                SoundEngine.PlaySound(SoundID.Item72, NPC.Center);
                Vector2 dir = NPC.SafeDirectionTo(p.Center);
                int n = Rev ? 19 : 15;
                for (int i = 0; i < n; i++)
                    Shoot<NoxSpike>(NPC.Center, dir.RotatedBy(MathHelper.ToRadians(-60f + 120f * i / (n - 1))) * 11f, Small);
            }
            if (timer >= 150)
                NextMove();
        }

        private void RainComets(Player p)
        {
            Hover(p.Center + new Vector2((float)Math.Sin(timer * 0.03f * Speed) * 620f, -460f), 0.15f);
            if (timer % (int)(8 / Speed) == 0)
                Shoot<NoxComet>(NPC.Center, new Vector2(0f, 9f), Small, Main.rand.NextBool() ? 1f : -1f);
            if (timer >= 200)
                NextMove();
        }

        private void Hands(Player p)
        {
            NPC.velocity *= 0.9f;
            float y = (float)Math.Sin(timer * 0.04f) * Main.screenHeight * 0.4f;
            Vector2 left = p.Center + new Vector2(-Main.screenWidth * 0.55f, y), right = p.Center + new Vector2(Main.screenWidth * 0.55f, -y);
            if (!Main.dedServ)
            {
                Dust.NewDustPerfect(left, DustID.Shadowflame, Vector2.Zero, 0, default, 3f).noGravity = true;
                Dust.NewDustPerfect(right, DustID.Shadowflame, Vector2.Zero, 0, default, 3f).noGravity = true;
            }
            if (timer % (int)(25 / Speed) == 0)
            {
                foreach (Vector2 hand in new[] { left, right })
                {
                    Vector2 dir = (p.Center - hand).SafeNormalize(Vector2.UnitX);
                    Shoot<NoxSpike>(hand, dir * 12f, Small);
                    Shoot<NoxFireball>(hand, dir.RotatedByRandom(0.2f) * 9f, Big);
                }
            }
            if (timer >= 220)
                NextMove();
        }

        private void Revolve(Player p)
        {
            float a = timer * 0.035f * Speed;
            Hover(p.Center + a.ToRotationVector2() * 520f, 0.2f);
            if (timer % (int)(12 / Speed) == 0)
                Shoot<NoxShard>(NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedByRandom(0.6f) * 9f, Small);
            if (timer >= 220)
                NextMove();
        }

        /// <summary>Nox Ray (10/10/10/20%): charged 1.5 s (fixed aim), fired 1 s slowly following the player; the screen shakes.</summary>
        private void Ray(Player p)
        {
            NPC.velocity *= 0.9f;
            if (timer == 1)
            {
                aim = (p.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
                SoundEngine.PlaySound(SoundID.Zombie104, NPC.Center);
            }
            if (timer < 90)
            {
                if (!Main.dedServ)
                    Dust.NewDustPerfect(NPC.Center + aim * Main.rand.NextFloat(60f, 1600f), DustID.Shadowflame, Vector2.Zero, 0, default, 1f).noGravity = true;
                return;
            }
            if (timer == 90)
            {
                Shoot<NoxRay>(NPC.Center, aim, Dmg(940, 1021, 1170, 1350), NPC.whoAmI);
                if (!Main.dedServ && Main.LocalPlayer.Distance(NPC.Center) < 3000f)
                    Main.LocalPlayer.Calamity().GeneralScreenShakePower = 14f;
            }
            if (timer >= 160)
                NextMove();
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => NoxProjectile.Afflict(target, 600);

        // Noxcalibur: "defeating Umbrus with nothing but the Unloxcalibur". [technique] The server only sees the item
        // held at each hit; the projectiles are seen where they hit (always the case in single player).
        private bool otherWeapon;

        private static int Unloxcalibur => ModContent.ItemType<Items.Weapons.Melee.Unloxcalibur>();

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.lastInteraction is >= 0 and < Main.maxPlayers && Main.player[NPC.lastInteraction].HeldItem.type != Unloxcalibur)
                otherWeapon = true;
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => otherWeapon = true;

        private class OnlyUnloxcalibur : IItemDropRuleCondition
        {
            public bool CanDrop(DropAttemptInfo info) => info.npc?.ModNPC is Umbrus { otherWeapon: false };
            public bool CanShowItemDropInUI() => true;
            public string GetConditionDescription() => "When defeated with nothing but the Unloxcalibur";
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) =>
            npcLoot.Add(ItemDropRule.ByCondition(new OnlyUnloxcalibur(), ModContent.ItemType<global::CalamityFandom.Content.Items.Weapons.Lot1130.Noxcalibur>()));

        public override void OnKill()
        {
            Phase2Active = false;
            UmbrusSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.OmegaHealingPotion>();

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color c = Color.Lerp(drawColor, Color.White, 0.4f);
            if (Enraged)
                c = Color.Lerp(c, Color.Red, 0.4f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, c, NPC.rotation, tex.Size() / 2f, NPC.scale * 0.8f,
                NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Chaos Construct: like the Astrageldon Slime; ai[0] = Umbrus, ai[1] = 1: invincible (until the end of the fight).
    /// Jumps toward the player, teleports above them to crush them, 9 Nox Spikes in irregular shapes, spikes toward
    /// the player faster and faster as its life drops, teleports near the player if they are too far.
    /// [technique] The mist platforms are not done. [choix] Crush every 6 s, volley every 4 s.
    /// </summary>
    public class ChaosConstruct : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            foreach (int b in new[] { BuffID.Confused, ModContent.BuffType<GodSlayerInferno>(), ModContent.BuffType<AstralInfectionDebuff>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][b] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 160;
            NPC.height = 100;
            NPC.lifeMax = 550440;
            NPC.damage = 350;
            NPC.defense = 81;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.netAlways = true;
            NPC.Calamity().DR = 0.21f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(550440, 748000, 748000, 748000) * balance * (Main.masterMode ? 1.33f : 1f));
            NPC.damage = Dv.Dv(350, 560, 560, 560);
        }

        public override bool CheckActive() => false;

        public override void AI()
        {
            NPC owner = Main.npc[(int)NPC.ai[0]];
            if (!owner.active || owner.type != ModContent.NPCType<Umbrus>())
            {
                NPC.active = false;
                return;
            }
            if (Main.getGoodWorld)
                NPC.scale = 1.6f;
            NPC.dontTakeDamage = NPC.ai[1] == 1f;
            NPC.TargetClosest();
            Player p = Main.player[NPC.target];
            NPC.ai[2]++;
            bool server = Main.netMode != NetmodeID.MultiplayerClient;
            int small = Dv.ProjDamage(350, 560, 560, 560);
            float speed = Main.getGoodWorld ? 1.25f : 1f;

            // Too far: teleports near the player
            if (NPC.Distance(p.Center) > 1400f && server)
            {
                NPC.Center = p.Center + new Vector2(Main.rand.NextFloat(-300f, 300f), -200f);
                NPC.netUpdate = true;
            }
            // Crush: above the player, then fall
            if (NPC.ai[2] % 360 == 300 && server)
            {
                NPC.Center = p.Center + new Vector2(0f, -500f);
                NPC.velocity = new Vector2(0f, 2f);
                NPC.netUpdate = true;
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            }
            if (NPC.ai[2] % 360 > 300)
                NPC.velocity.Y = Math.Min(NPC.velocity.Y + 1.2f, 28f);
            else if (NPC.velocity.Y == 0f && NPC.ai[2] % 50 == 0)
                NPC.velocity = new Vector2(Math.Sign(p.Center.X - NPC.Center.X) * 7f * speed, -11f);
            NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.35f, 20f);
            if (NPC.velocity.Y == 0f)
                NPC.velocity.X *= 0.85f;

            // 9 spikes in an irregular shape
            if (NPC.ai[2] % 240 == 120 && server)
                for (int i = 0; i < 9; i++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 9 + Main.rand.NextFloat(-0.3f, 0.3f)).ToRotationVector2() * Main.rand.NextFloat(5f, 12f) * Umbrus.ProjSpeed,
                        ModContent.ProjectileType<NoxSpike>(), small, 0f, Main.myPlayer);
            // Spikes toward the player, faster as its life drops
            int rate = (int)MathHelper.Lerp(30f, 90f, NPC.life / (float)NPC.lifeMax);
            if (NPC.ai[2] % rate == 0 && server && Collision.CanHitLine(NPC.Center, 1, 1, p.Center, 1, 1))
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 12f * Umbrus.ProjSpeed, ModContent.ProjectileType<NoxSpike>(), small, 0f, Main.myPlayer);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => NoxProjectile.Afflict(target, 300);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color c = NPC.ai[1] == 1f ? Color.Lerp(drawColor, new Color(120, 60, 200), 0.5f) : drawColor;
            spriteBatch.Draw(tex, NPC.Bottom - screenPos + new Vector2(0f, 4f), null, c, 0f, new Vector2(tex.Width / 2f, tex.Height), NPC.scale * 0.75f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Umbrus projectile: Umbric Fumes (5 s; 10 s for explosions and the ray); For the worthy: Astral Infection and God Slayer Inferno.</summary>
    public abstract class NoxProjectile : ModProjectile
    {
        protected virtual int FumeTime => 300;
        protected virtual int Frames => 1;

        public static void Afflict(Player target, int time)
        {
            target.AddBuff(ModContent.BuffType<UmbricFumes>(), time);
            if (Main.getGoodWorld)
            {
                target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), time);
                target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), time);
            }
        }

        public override void SetStaticDefaults() => Main.projFrames[Type] = Frames;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            if (Main.getGoodWorld)
                Projectile.scale = 1.15f;
        }

        protected void Animate(int speed = 5)
        {
            if (Frames > 1 && ++Projectile.frameCounter >= speed)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Frames;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => Afflict(target, FumeTime);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Nox Spike: ai[0] > 0: motionless and harmless for ai[0] frames, then flies outward (rings).</summary>
    public class NoxSpike : NoxProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 10;
        }

        public override void AI()
        {
            if (Projectile.ai[0] > 0f)
            {
                if (--Projectile.ai[0] <= 0f)
                    Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitY) * 11f * Umbrus.ProjSpeed;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override bool CanHitPlayer(Player target) => Projectile.ai[0] <= 0f;
    }

    /// <summary>Nox Comet: moves in a wave (ai[0] = direction of the undulation).</summary>
    public class NoxComet : NoxProjectile
    {
        public override void AI()
        {
            Projectile.localAI[0]++;
            Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            Projectile.position += side * (float)Math.Cos(Projectile.localAI[0] * 0.15f) * 3f * Projectile.ai[0];
            Projectile.rotation = Projectile.velocity.ToRotation();
        }
    }

    public class NoxShard : NoxProjectile
    {
        protected override int Frames => 4;

        public override void AI()
        {
            Animate();
            if (++Projectile.localAI[0] > 20 && Projectile.localAI[0] < 120)
            {
                Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 11f * Umbrus.ProjSpeed, 0.04f);
            }
        }
    }

    /// <summary>Nox Fireball: explodes (Nox Explosion) on contact with a player or after 600 px.</summary>
    public class NoxFireball : NoxProjectile
    {
        protected override int Frames => 6;

        public override void AI()
        {
            Animate();
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            Projectile.localAI[0] += Projectile.velocity.Length();
            if (Projectile.localAI[0] > 600f)
                Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<UmbrusNoxExplosion>(), Projectile.damage, 0f, Main.myPlayer);
        }
    }

    public class UmbrusNoxExplosion : NoxProjectile
    {
        protected override int Frames => 4;
        protected override int FumeTime => 600;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 80;
            Projectile.timeLeft = 24;
        }

        public override void AI()
        {
            Animate(6);
            if (Projectile.timeLeft == 23)
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
        }
    }

    public class UmbrusNoxBlast : NoxProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 36;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();
    }

    /// <summary>Nox Rift: rift near the player that shoots Nox Blasts (ai[0] = targeted player).</summary>
    public class NoxRift : NoxProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 190;
            Projectile.alpha = 255;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Projectile.alpha = Math.Max(0, Projectile.alpha - 15);
            Player p = Main.player[(int)Projectile.ai[0]];
            Projectile.rotation = Projectile.AngleTo(p.Center);
            if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.timeLeft % 40 == 0 && Projectile.timeLeft < 170)
            {
                ServerSound.Play(SoundID.Item117, Projectile.Center);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(p.Center) * 14f * Umbrus.ProjSpeed,
                    ModContent.ProjectileType<UmbrusNoxBlast>(), Projectile.damage, 0f, Main.myPlayer);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White * (1f - Projectile.alpha / 255f), Projectile.rotation,
                tex.Size() / 2f, 0.4f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Nox Ray: 2400 px ray from Umbrus (ai[0]) that slowly follows the player; 10 s of Umbric Fumes.</summary>
    public class NoxRay : NoxProjectile
    {
        private const float Length = 2400f;
        protected override int FumeTime => 600;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 70;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            NPC owner = Main.npc[(int)Projectile.ai[0]];
            if (!owner.active)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = owner.Center;
            Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
            float want = Projectile.AngleTo(p.Center), now = Projectile.velocity.ToRotation();
            Projectile.velocity = now.AngleTowards(want, 0.012f).ToRotationVector2();
            Lighting.AddLight(Projectile.Center + Projectile.velocity * 400f, 0.6f, 0.2f, 0.9f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.velocity * Length, 40f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            float rot = Projectile.velocity.ToRotation();
            for (float d = 0f; d < Length; d += tex.Width)
                Main.EntitySpriteDraw(tex, Projectile.Center + Projectile.velocity * d - Main.screenPosition, null, Color.White, rot, new Vector2(0f, tex.Height / 2f), new Vector2(1f, 2f), SpriteEffects.None);
            return false;
        }
    }

    public class UmbrusSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld()
        {
            Downed = false;
            Umbrus.Phase2Active = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedUmbrus"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedUmbrus");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();

        public override void PostUpdateWorld()
        {
            if (!NPC.AnyNPCs(ModContent.NPCType<Umbrus>()))
                Umbrus.Phase2Active = false;
        }

        /// <summary>Phase 2: "the background becomes covered in a dark veil of smoke" ([choix] dark purple veil at 35%).</summary>
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            if (!Umbrus.Phase2Active)
                return;
            layers.Insert(0, new LegacyGameInterfaceLayer("CalamityFandom: Umbrus Veil", () =>
            {
                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), new Color(20, 5, 30) * 0.35f);
                return true;
            }, InterfaceScaleType.UI));
        }
    }

    /// <summary>
    /// Summoning: Genesis (Calamity's weapon) used after the Boss Rush; it glows like Terminus until it falls
    /// from the sky. [choix] 3 s of continuous use, then it falls 40 blocks above the player.
    /// </summary>
    public class UmbrusSummon : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ModContent.ItemType<CalamityMod.Items.Weapons.Magic.Genesis>();

        public override void HoldItem(Item item, Player player)
        {
            var mp = player.GetModPlayer<UmbrusSummonPlayer>();
            if (player.whoAmI != Main.myPlayer || !DownedBossSystem.downedBossRush || NPC.AnyNPCs(ModContent.NPCType<Umbrus>()))
            {
                mp.Charge = 0;
                return;
            }
            mp.Charge = player.itemAnimation > 0 ? mp.Charge + 1 : 0;
            if (mp.Charge > 0 && Main.rand.NextBool(2))
                Dust.NewDustPerfect(player.Center + Main.rand.NextVector2Circular(30f, 30f), DustID.Shadowflame, Vector2.Zero, 0, default, 1.5f).noGravity = true;
            if (mp.Charge < 180)
                return;
            mp.Charge = 0;
            int type = ModContent.NPCType<Umbrus>();
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.NewNPC(player.GetSource_ItemUse(item), (int)player.Center.X, (int)player.Center.Y - 640, type, 0, 0f, 0f, 0f, 0f, player.whoAmI);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
        }
    }

    public class UmbrusSummonPlayer : ModPlayer
    {
        public int Charge;
    }
}
