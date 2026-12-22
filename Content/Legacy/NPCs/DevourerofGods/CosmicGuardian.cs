// Adapted from Calamity Mod (2022 version, 3ec8f553ed), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using System.Collections.Generic;
using System.IO;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.NPCs;
using CalamityMod.NPCs.DevourerofGods;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.Legacy.NPCs.DevourerofGods
{
    /// <summary>
    /// Wiki: Cosmic Guardian.txt — flying worm that behaves like a Wyvern, only much faster. Rare enemy
    /// underground (Godseeker); servant of The Devourer of Gods (Revengeance: one at 60%, two at 20%; three at 30% in the
    /// last phase, all difficulties; those of the first phase fly away and disappear when it ends);
    /// called by the Chibii Devourer's knife stab; circles around a Distortion Essence Sphere. 50,000 / 100,000 HP,
    /// 0 defense; contact: head 180 (God Slayer Inferno and Darkness 3 s), body 130 / 260 (2 s), tail 100 / 200 (1.5 s).
    /// Neither damage nor wounds for 3 s after it spawns. Expert: damage of piercing projectiles (except minions)
    /// divided by their number of pierces (half for infinite pierces); grenades -80%; a hit for more than
    /// half its life does nothing. Cosmilite Slag after The Devourer of Gods (WikiLoot, note added to our wiki); those
    /// of DoG and of the Chibii Devourer drop nothing. Choices: docs/decisions.md, "Cosmic Guardian".
    /// </summary>
    public class CosmicGuardianHead : ModNPC
    {
        public const int BodySegments = 10;

        /// <summary>0 free, 1 DoG servant (phase 1), 2 DoG servant (last phase), 3 around an NPC (ai[1]), 4 Chibii.</summary>
        public enum Mode { Free, DoGFirst, DoGFinal, Orbit, Pet }

        public Mode mode;
        public int invince = 180;
        private float orbitAngle;

        public bool NoLoot => mode != Mode.Free && mode != Mode.Orbit;

        public static int ContactHead => Dv.Dv(180, 198, 216, 234);
        public static int Life => Dv.Dv(50000, 100000, 100000, 100000);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.ImmuneToAllBuffs[Type] = true; // "immuneall = yes"
        }

        public override void SetDefaults()
        {
            NPC.width = 64;
            NPC.height = 64;
            NPC.defense = 0;
            NPC.lifeMax = 50000;
            NPC.damage = 180;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.behindTiles = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.canGhostHeal = false;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.netAlways = true;
            NPC.value = Item.buyPrice(gold: 25, silver: 50) / 5;
            NPC.Calamity().canBreakPlayerDefense = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Life * balance);
            NPC.damage = ContactHead;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.CosmicGuardianHead.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)mode);
            writer.Write(invince);
            writer.Write(orbitAngle);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            mode = (Mode)reader.ReadByte();
            invince = reader.ReadInt32();
            orbitAngle = reader.ReadSingle();
        }

        /// <summary>Spawns a Cosmic Guardian (server or single player); owner: NPC it circles around (Orbit mode).</summary>
        public static int Spawn(Terraria.DataStructures.IEntitySource source, Vector2 at, Mode mode, int owner = -1)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return -1;
            int id = NPC.NewNPC(source, (int)at.X, (int)at.Y, ModContent.NPCType<CosmicGuardianHead>(), 0, 0f, owner);
            if (id >= Main.maxNPCs)
                return -1;
            if (Main.npc[id].ModNPC is CosmicGuardianHead g)
            {
                g.mode = mode;
                if (mode != Mode.Free && mode != Mode.Orbit)
                    Main.npc[id].value = 0;
            }
            Main.npc[id].netUpdate = true;
            return id;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            // "spawns rarely underground": after the Moon Lord (Godseeker Mode), underground layers
            var cal = spawnInfo.Player.Calamity();
            if (!NPC.downedMoonlord || spawnInfo.PlayerSafe || cal.ZoneAbyss || cal.ZoneSunkenSea || spawnInfo.Player.ZoneUnderworldHeight
                || !(spawnInfo.Player.ZoneDirtLayerHeight || spawnInfo.Player.ZoneRockLayerHeight) || NPC.AnyNPCs(Type))
                return 0f;
            return 0.004f;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int previous = NPC.whoAmI;
            for (int i = 1; i <= BodySegments + 1; i++)
            {
                int type = i == BodySegments + 1 ? ModContent.NPCType<CosmicGuardianTail>() : ModContent.NPCType<CosmicGuardianBody>();
                int segment = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, 0f, previous, NPC.whoAmI, i);
                if (segment >= Main.maxNPCs)
                    break;
                Main.npc[segment].realLife = NPC.whoAmI;
                Main.npc[segment].netUpdate = true;
                previous = segment;
            }
        }

        public override void AI()
        {
            if (invince > 0)
                invince--;
            NPC.dontTakeDamage = invince > 0;
            Lighting.AddLight(NPC.Center, 0.2f, 0.05f, 0.2f);

            Vector2 goal;
            float speed = 18f, accel = 0.35f;
            switch (mode)
            {
                case Mode.DoGFirst:
                case Mode.DoGFinal:
                {
                    NPC dog = CalamityGlobalNPC.DoGHead >= 0 ? Main.npc[CalamityGlobalNPC.DoGHead] : null;
                    bool dogAlive = dog != null && dog.active && dog.ModNPC is DevourerofGodsHead;
                    // Those of the first phase leave when it ends; all of them leave with DoG
                    if (!dogAlive || (mode == Mode.DoGFirst && ((DevourerofGodsHead)dog.ModNPC).Phase2Started))
                    {
                        FlyAway();
                        return;
                    }
                    NPC.target = dog.target;
                    goal = Main.player[NPC.target].Center;
                    speed = 23f;
                    accel = 0.5f;
                    break;
                }
                case Mode.Orbit:
                {
                    NPC owner = Main.npc[Math.Clamp((int)NPC.ai[1], 0, Main.maxNPCs - 1)];
                    if (!owner.active)
                    {
                        mode = Mode.Free;
                        NPC.netUpdate = true;
                        goto default;
                    }
                    NPC.target = owner.target;
                    orbitAngle += 0.035f;
                    goal = owner.Center + orbitAngle.ToRotationVector2() * 320f;
                    speed = 24f;
                    accel = 0.7f;
                    break;
                }
                default:
                {
                    NPC.TargetClosest();
                    Player p = Main.player[NPC.target];
                    if (!p.active || p.dead)
                    {
                        FlyAway();
                        return;
                    }
                    goal = p.Center;
                    break;
                }
            }
            Steer(goal, speed, accel);
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
        }

        private void FlyAway()
        {
            NPC.velocity.Y -= 1f;
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
            if (NPC.position.Y < Main.topWorld + 16f * 20 || NPC.timeLeft > 300)
                NPC.timeLeft = Math.Min(NPC.timeLeft, 300);
            if (NPC.position.Y < Main.topWorld + 16f * 20)
                NPC.active = false;
        }

        // Worm steering (taken from the 2022 AI: speeds up toward the target, turns faster when it overshoots it)
        private void Steer(Vector2 goal, float speed, float accel)
        {
            float max = speed * 1.3f, min = speed * 0.7f;
            float len = NPC.velocity.Length();
            if (len > max)
                NPC.velocity *= max / len;
            else if (len > 0f && len < min)
                NPC.velocity *= min / len;
            Vector2 to = goal - NPC.Center;
            float dist = Math.Max(to.Length(), 1f);
            Vector2 want = to * (speed / dist);
            bool sameWay = (NPC.velocity.X > 0f && want.X > 0f) || (NPC.velocity.X < 0f && want.X < 0f) || (NPC.velocity.Y > 0f && want.Y > 0f) || (NPC.velocity.Y < 0f && want.Y < 0f);
            if (sameWay)
            {
                NPC.velocity.X += Math.Sign(want.X - NPC.velocity.X) * accel;
                NPC.velocity.Y += Math.Sign(want.Y - NPC.velocity.Y) * accel;
                if (Math.Abs(want.Y) < speed * 0.2f && Math.Sign(NPC.velocity.X) != Math.Sign(want.X))
                    NPC.velocity.Y += Math.Sign(NPC.velocity.Y == 0f ? 1f : NPC.velocity.Y) * accel * 2f;
                if (Math.Abs(want.X) < speed * 0.2f && Math.Sign(NPC.velocity.Y) != Math.Sign(want.Y))
                    NPC.velocity.X += Math.Sign(NPC.velocity.X == 0f ? 1f : NPC.velocity.X) * accel * 2f;
            }
            else if (Math.Abs(to.X) > Math.Abs(to.Y))
            {
                NPC.velocity.X += Math.Sign(want.X - NPC.velocity.X) * accel * 1.1f;
                if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < speed * 0.5f)
                    NPC.velocity.Y += Math.Sign(NPC.velocity.Y == 0f ? 1f : NPC.velocity.Y) * accel;
            }
            else
            {
                NPC.velocity.Y += Math.Sign(want.Y - NPC.velocity.Y) * accel * 1.1f;
                if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < speed * 0.5f)
                    NPC.velocity.X += Math.Sign(NPC.velocity.X == 0f ? 1f : NPC.velocity.X) * accel;
            }
        }

        public override bool CheckActive() => mode == Mode.Free;

        public override bool PreKill() => !NoLoot;

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            cooldownSlot = ImmunityCooldownID.Bosses;
            return invince <= 0;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => CosmicGuardianBody.Debuffs(target, 180);

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) => CosmicGuardianBody.Resist(NPC, ref modifiers);

        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers) => CosmicGuardianBody.ResistProjectile(projectile, ref modifiers);

        public override void HitEffect(NPC.HitInfo hit) => CosmicGuardianBody.Dusts(NPC);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            CosmicGuardianBody.Draw(NPC, spriteBatch, screenPos, drawColor, "CosmicGuardianHeadGlow", "CosmicGuardianHeadGlow2");
            return false;
        }
    }

    /// <summary>Segment: follows the previous one (ai[1]), head ai[2], rank ai[3].</summary>
    public class CosmicGuardianBody : ModNPC
    {
        protected virtual float Spacing => 36f;
        protected virtual int DebuffTime => 120;
        protected virtual string Glow => "CosmicGuardianBodyGlow";

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true; // "immuneall = yes"
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 34;
            NPC.defense = 0;
            NPC.lifeMax = 50000;
            NPC.damage = 130;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.behindTiles = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.canGhostHeal = false;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.netAlways = true;
            NPC.dontCountMe = true;
            NPC.Calamity().canBreakPlayerDefense = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(CosmicGuardianHead.Life * balance);
            NPC.damage = Dv.Dv(130, 260, 260, 260);
        }

        public override bool CheckActive() => false;

        public override void AI()
        {
            NPC previous = Main.npc[(int)NPC.ai[1]];
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (!head.active || head.ModNPC is not CosmicGuardianHead guardian || !previous.active)
            {
                Content.NPCs.WormSegment.Lose(NPC);
                return;
            }
            Content.NPCs.WormSegment.Link(NPC, head);
            NPC.dontTakeDamage = guardian.invince > 0;
            Vector2 toPrevious = previous.Center - NPC.Center;
            NPC.rotation = toPrevious.ToRotation() + MathHelper.PiOver2;
            float gap = previous.ModNPC is CosmicGuardianHead ? 48f : Spacing;
            NPC.Center = previous.Center - toPrevious.SafeNormalize(Vector2.UnitY) * gap;
            NPC.velocity = Vector2.Zero;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            cooldownSlot = ImmunityCooldownID.Bosses;
            NPC head = Main.npc[(int)NPC.ai[2]];
            return head.ModNPC is CosmicGuardianHead g && g.invince <= 0;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => Debuffs(target, DebuffTime);

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) => Resist(NPC, ref modifiers);

        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers) => ResistProjectile(projectile, ref modifiers);

        public override void HitEffect(NPC.HitInfo hit) => Dusts(NPC);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Draw(NPC, spriteBatch, screenPos, drawColor, Glow, null);
            return false;
        }

        public static void Debuffs(Player target, int time)
        {
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), time);
            target.AddBuff(BuffID.Darkness, time);
        }

        private static readonly HashSet<int> Grenades = new()
        {
            ProjectileID.Grenade, ProjectileID.StickyGrenade, ProjectileID.BouncyGrenade, ProjectileID.Beenade, ProjectileID.PartyGirlGrenade,
            ProjectileID.GrenadeI, ProjectileID.GrenadeII, ProjectileID.GrenadeIII, ProjectileID.GrenadeIV, ProjectileID.ClusterGrenadeI,
            ProjectileID.ClusterGrenadeII, ProjectileID.MiniNukeGrenadeI, ProjectileID.MiniNukeGrenadeII, ProjectileID.DryGrenade,
            ProjectileID.WetGrenade, ProjectileID.LavaGrenade, ProjectileID.HoneyGrenade, ProjectileID.MolotovCocktail,
        };

        /// <summary>"cannot be hurt by any attack that would deal more than 1/2 of their health in one hit".</summary>
        public static void Resist(NPC npc, ref NPC.HitModifiers modifiers)
        {
            int lifeMax = npc.realLife >= 0 ? Main.npc[npc.realLife].lifeMax : npc.lifeMax;
            modifiers.ModifyHitInfo += (ref NPC.HitInfo info) =>
            {
                if (info.Damage > lifeMax / 2)
                    info.Damage = 0;
            };
        }

        public static void ResistProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (Grenades.Contains(projectile.type))
                modifiers.FinalDamage *= 0.2f;
            if (!Main.expertMode || projectile.minion || projectile.sentry || ProjectileID.Sets.MinionShot[projectile.type] || ProjectileID.Sets.SentryShot[projectile.type])
                return;
            if (projectile.maxPenetrate < 0)
                modifiers.FinalDamage *= 0.5f;
            else if (projectile.maxPenetrate > 1)
                modifiers.FinalDamage /= projectile.maxPenetrate;
        }

        public static void Dusts(NPC npc)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (npc.life <= 0 ? 25 : 3); i++)
            {
                Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, (int)CalamityMod.Dusts.CalamityDusts.PurpleCosmilite, 0f, 0f, 100, default, 2f);
                d.noGravity = true;
                d.velocity *= 3f;
            }
        }

        public static void Draw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor, string glow, string glow2)
        {
            Texture2D tex = TextureAssets.Npc[npc.type].Value;
            Vector2 origin = tex.Size() / 2f;
            Color c = npc.GetAlpha(drawColor);
            if (npc.ModNPC is CosmicGuardianHead g && g.invince > 0)
                c *= 1f - g.invince / 180f * 0.6f;
            spriteBatch.Draw(tex, npc.Center - screenPos, null, c, npc.rotation, origin, npc.scale, SpriteEffects.None, 0f);
            const string dir = "CalamityFandom/Content/Legacy/NPCs/DevourerofGods/";
            spriteBatch.Draw(ModContent.Request<Texture2D>(dir + glow).Value, npc.Center - screenPos, null, Color.Lerp(Color.White, Color.Fuchsia, 0.5f) * (c.A / 255f),
                npc.rotation, origin, npc.scale, SpriteEffects.None, 0f);
            if (glow2 != null)
                spriteBatch.Draw(ModContent.Request<Texture2D>(dir + glow2).Value, npc.Center - screenPos, null, Color.Lerp(Color.White, Color.Cyan, 0.5f) * (c.A / 255f),
                    npc.rotation, origin, npc.scale, SpriteEffects.None, 0f);
        }
    }

    public class CosmicGuardianTail : CosmicGuardianBody
    {
        protected override float Spacing => 42f;
        protected override int DebuffTime => 90;
        protected override string Glow => "CosmicGuardianTailGlow";

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(CosmicGuardianHead.Life * balance);
            NPC.damage = Dv.Dv(100, 200, 200, 200);
        }
    }

    /// <summary>
    /// The Devourer of Gods calls its Cosmic Guardians: Revengeance, one at 60% and two at 20% of the first phase; three at
    /// 30% of the last phase, all difficulties.
    /// </summary>
    public class CosmicGuardianDoG : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        private bool at60, at20, at30;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<DevourerofGodsHead>();

        public override void PostAI(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.ModNPC is not DevourerofGodsHead dog)
                return;
            float ratio = npc.life / (float)npc.lifeMax;
            if (!dog.Phase2Started)
            {
                if (CalamityMod.World.CalamityWorld.revenge)
                {
                    if (!at60 && ratio <= 0.6f)
                    {
                        at60 = true;
                        Call(npc, 1, CosmicGuardianHead.Mode.DoGFirst);
                    }
                    if (!at20 && ratio <= 0.2f)
                    {
                        at20 = true;
                        Call(npc, 2, CosmicGuardianHead.Mode.DoGFirst);
                    }
                }
            }
            else if (!at30 && ratio <= 0.3f)
            {
                at30 = true;
                Call(npc, 3, CosmicGuardianHead.Mode.DoGFinal);
            }
        }

        private static void Call(NPC dog, int count, CosmicGuardianHead.Mode mode)
        {
            Player p = Main.player[dog.target];
            for (int i = 0; i < count; i++)
                CosmicGuardianHead.Spawn(dog.GetSource_FromAI(), p.Center + new Vector2(Main.rand.NextFloat(-1200f, 1200f), 1100f), mode);
        }
    }

    /// <summary>"can also be spawned by getting stabbed by the Chibii Devourer": 500-damage hit from Calamity's pet.</summary>
    public class CosmicGuardianChibii : ModPlayer
    {
        public override void OnHurt(Player.HurtInfo info)
        {
            if (Player.whoAmI != Main.myPlayer || info.SourceDamage != 500 || !Player.HasBuff(ModContent.BuffType<CalamityMod.Buffs.Pets.ChibiiDoGBuff>()))
                return;
            if (Main.netMode == NetmodeID.SinglePlayer)
                Summon(Player);
            else
            {
                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)CalamityFandom.ExtraPacket.GuardianFromPet);
                packet.Write((byte)Player.whoAmI);
                packet.Send();
            }
        }

        public static void Summon(Player player)
            => CosmicGuardianHead.Spawn(player.GetSource_FromThis(), player.Center + new Vector2(Main.rand.NextBool() ? -1000f : 1000f, 900f), CosmicGuardianHead.Mode.Pet);

        public static void Receive(BinaryReader reader)
        {
            int who = reader.ReadByte();
            if (Main.netMode == NetmodeID.Server && who < Main.maxPlayers && Main.player[who].active)
                Summon(Main.player[who]);
        }
    }
}
