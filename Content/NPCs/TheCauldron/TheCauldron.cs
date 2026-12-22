using System;
using System.Collections.Generic;
using System.IO;
using CalamityMod;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Taming;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.TheCauldron
{
    /// <summary>
    /// Wiki: The Cauldron.txt — boss of The Melt, summoned with the Burning Brand. 7,800 / 12,480 / 14,976 HP (the first number of
    /// the infobox is the life left at its second phase, 80%), 8 defense, contact {{dv|35|63|81|90}}, Molten Spray
    /// {{dv|36|56|68|76}}, 5 gold.
    /// Phase 1: does not move, surrounded by {{dv|5|6|7|15}} Melt Blobs, burrows and comes out near the player every {{dv|9|8|7|5}} s;
    /// 1/150 Meltwyrm and 1/60 Burner when hit; more Melt Blobs or Molten Creepers at 95, 90 and 85% life. In Expert, 99.99%
    /// damage reduction while a Molten Creeper is alive.
    /// Phase 2: drifts, dashes while fading out, appears elsewhere. Expert: lunge after circling the player, every two dashes
    /// (every dash in Revengeance). Revengeance: semicircle that leaves enemies behind below 53% life, horizontal dash that
    /// leaves 10 Magma Sprays below 27% (53% in Death).
    /// [choix] The Melt has no page: it is the Underworld. In phase 1 it rests on the ground or on the lava. Speeds, distances,
    /// caps on the enemies spawned by hits (6 Burners, 2 Meltwyrms), music (Boss 2).
    /// Taming [choix, to be validated] (missing from the Taming page): it smelts "its desired materials", give it 30 Hellstone.
    /// </summary>
    [AutoloadBossHead]
    public class TheCauldron : ModNPC
    {
        public const string TamingKey = "The Cauldron";
        private const int BurrowTime = 45;

        public enum State { Rest, Sink, Emerge, Drift, Dash, SpinLunge, Arc, RainDash }

        public State state = State.Emerge;
        public int timer, wait, dashes, thresholds, goneTimer, side = 1;
        public bool phase2, started;
        public Vector2 anchor;
        private State lastSpecial = State.Drift;

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        private static bool Rev => CalamityWorld.revenge || CalamityWorld.death;
        private Player Target => Main.player[NPC.target];
        private float LifeRatio => NPC.life / (float)NPC.lifeMax;
        public static int SprayDamage => Dv.ProjDamage(36, 56, 68, 76);

        /// <summary>"Enrages outside The Melt and on the Surface": 0, 1 or 2.</summary>
        private int Rage => (Target.ZoneUnderworldHeight ? 0 : 1) + (Target.ZoneOverworldHeight || Target.ZoneSkyHeight ? 1 : 0);

        /// <summary>Phase 2 speed: enraged, faster as its life drops (Expert), "very quickly" in Death.</summary>
        private float Speed => (1f + 0.25f * Rage) * (Main.expertMode ? MathHelper.Lerp(1.5f, 1f, LifeRatio / 0.8f) : 1f) * (CalamityWorld.death ? 1.35f : 1f);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            foreach (int buff in new[] { BuffID.Confused, BuffID.OnFire, BuffID.OnFire3, ModContent.BuffType<PearlAura>(), ModContent.BuffType<Infernal>() })
                NPCID.Sets.SpecificDebuffImmunity[Type][buff] = true;
            NPCID.Sets.TrailCacheLength[Type] = 7;
            NPCID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 120;
            NPC.height = 104;
            NPC.lifeMax = 7800;
            NPC.damage = 35;
            NPC.defense = 8;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = Item.buyPrice(gold: 5);
            NPC.npcSlots = 10f;
            NPC.netAlways = true;
            if (!Main.dedServ)
                Music = MusicID.Boss2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(7800, 12480, 14976, 14976) * balance);
            NPC.damage = Dv.Dv(35, 63, 81, 90);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.TheCauldron.Bestiary"),
            });
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)state);
            writer.Write((byte)lastSpecial);
            writer.Write(timer);
            writer.Write(wait);
            writer.Write((byte)dashes);
            writer.Write((sbyte)side);
            writer.Write(phase2);
            writer.Write(started);
            writer.WriteVector2(anchor);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            state = (State)reader.ReadByte();
            lastSpecial = (State)reader.ReadByte();
            timer = reader.ReadInt32();
            wait = reader.ReadInt32();
            dashes = reader.ReadByte();
            side = reader.ReadSByte();
            phase2 = reader.ReadBoolean();
            started = reader.ReadBoolean();
            anchor = reader.ReadVector2();
        }

        // ---------- main loop ----------

        public override void AI()
        {
            NPC.TargetClosest(false);
            Player p = Target;
            if (!p.active || p.dead || NPC.Distance(p.Center) > 7000f)
            {
                Leave();
                return;
            }
            goneTimer = 0;
            if (Server)
                Smelt();
            if (!started)
                Arrive(p);
            if (!phase2 && LifeRatio <= 0.8f)
                StartPhase2();

            timer++;
            switch (state)
            {
                case State.Rest: Rest(); break;
                case State.Sink: Sink(p); break;
                case State.Emerge: Emerge(); break;
                case State.Drift: Drift(p); break;
                case State.Dash: Dash(p); break;
                case State.SpinLunge: SpinLunge(p); break;
                case State.Arc: Arc(p); break;
                case State.RainDash: RainDash(p); break;
            }
            // Harmless and out of reach while it is hidden
            bool hidden = NPC.alpha > 140;
            NPC.damage = hidden ? 0 : Dv.Dv(35, 63, 81, 90);
            NPC.dontTakeDamage = hidden;
            NPC.rotation = phase2 ? MathHelper.Clamp(NPC.velocity.X * 0.02f, -0.3f, 0.3f) : 0f;
            Lighting.AddLight(NPC.Center, new Vector3(1.3f, 0.6f, 0.15f) * NPC.Opacity);
            if (!Main.dedServ && !hidden && Main.rand.NextBool(3))
                Dust.NewDustDirect(NPC.position, NPC.width, 40, DustID.Torch, 0f, -3f, 0, default, 1.6f).noGravity = true;
        }

        private void SetState(State next)
        {
            state = next;
            timer = 0;
            NPC.netUpdate = true;
        }

        private void Leave()
        {
            NPC.damage = 0;
            NPC.velocity = new Vector2(NPC.velocity.X * 0.95f, 2f);
            NPC.alpha = Math.Min(255, NPC.alpha + 3);
            if (++goneTimer < 120)
                return;
            Say("Despawn");
            NPC.active = false;
            NPC.netUpdate = true;
        }

        /// <summary>Taming: Hellstone on the ground near it.</summary>
        private void Smelt()
        {
            if (Main.GameUpdateCount % 10 != 0)
                return;
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item item = Main.item[i];
                if (!item.active || item.type != ItemID.Hellstone || item.Distance(NPC.Center) > 14 * 16f)
                    continue;
                TamingSystem.AddProgress(TamingKey, item.stack);
                for (int d = 0; d < 8; d++)
                    Dust.NewDust(item.position, item.width, item.height, DustID.Torch);
                item.TurnToAir();
                item.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncItem, number: i);
            }
        }

        // ---------- phase 1 ----------

        private void Arrive(Player p)
        {
            started = true;
            NPC.alpha = 255;
            if (!Server)
                return;
            NPC.Center = FindSpot(p);
            SetState(State.Emerge);
            for (int i = 0; i < Dv.Dv(5, 6, 7, 15); i++)
                Spawn(ModContent.NPCType<MeltBlob>(), i);
        }

        /// <summary>Ground or lava surface, 12 to 26 blocks beside the player; beside them in the air if there is none.</summary>
        private Vector2 FindSpot(Player p)
        {
            for (int tries = 0; tries < 60; tries++)
            {
                int x = (int)(p.Center.X / 16f) + Main.rand.Next(12, 27) * (Main.rand.NextBool() ? 1 : -1);
                int top = (int)(p.Center.Y / 16f) - 12;
                for (int y = top; y < top + 60; y++)
                {
                    if (!WorldGen.InWorld(x, y, 30))
                        break;
                    if (!Filled(x, y))
                        continue;
                    bool room = y > top;
                    for (int k = 1; k <= 5 && room; k++)
                        room = !Filled(x, y - k);
                    if (room)
                        return new Vector2(x * 16f + 8f, y * 16f - NPC.height / 2f + 14f);
                }
            }
            return p.Center + new Vector2(Main.rand.NextBool() ? 320f : -320f, 60f);
        }

        private static bool Filled(int x, int y) => Main.tile[x, y].LiquidAmount > 60 || WorldGen.SolidTile(x, y);

        private void Rest()
        {
            NPC.velocity = Vector2.Zero;
            NPC.alpha = 0;
            if (Server)
                Thresholds();
            if (timer >= Math.Max(120, (Dv.Dv(9, 8, 7, 5) - Rage) * 60))
                SetState(State.Sink);
        }

        private void Sink(Player p)
        {
            if (timer == 1)
                SoundEngine.PlaySound(SoundID.WormDig, NPC.Center);
            NPC.velocity = new Vector2(0f, 2.6f);
            NPC.alpha = Math.Min(255, timer * 255 / BurrowTime);
            Splash();
            if (timer < BurrowTime || !Server)
                return;
            NPC.Center = FindSpot(p);
            NPC.velocity = Vector2.Zero;
            SetState(State.Emerge);
        }

        private void Emerge()
        {
            if (timer == 1)
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            NPC.velocity = Vector2.Zero;
            NPC.alpha = Math.Max(0, 255 - timer * 255 / BurrowTime);
            Splash();
            if (timer >= BurrowTime && Server)
                SetState(State.Rest);
        }

        private void Splash()
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 5; i++)
                Dust.NewDustDirect(NPC.BottomLeft - new Vector2(0f, 20f), NPC.width, 20, DustID.Lava, Main.rand.NextFloat(-3f, 3f), -5f, 0, default, 1.7f).noGravity = Main.rand.NextBool();
        }

        /// <summary>Melt Blobs or Molten Creepers at 95, 90 and 85% life.</summary>
        private void Thresholds()
        {
            while (thresholds < 3 && LifeRatio <= 0.95f - 0.05f * thresholds)
            {
                thresholds++;
                int count = Dv.Dv(Main.rand.Next(2, 4), Main.rand.Next(3, 5), 4, 5);
                bool creepers = Main.rand.NextBool();
                int cap = Dv.Dv(1, Main.rand.Next(1, 3), 2, Main.rand.Next(2, 4));
                for (int i = 0; i < count; i++)
                {
                    bool creeper = creepers && NPC.CountNPCS(ModContent.NPCType<MoltenCreeper>()) < cap;
                    Spawn(creeper ? ModContent.NPCType<MoltenCreeper>() : ModContent.NPCType<MeltBlob>(), i);
                }
            }
        }

        private int Spawn(int type, int rank = 0)
        {
            int i = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + Main.rand.Next(-60, 61), (int)NPC.Center.Y + Main.rand.Next(-50, 30), type, NPC.whoAmI,
                NPC.whoAmI, rank, Target: NPC.target);
            if (i < Main.maxNPCs)
            {
                Main.npc[i].velocity = Main.rand.NextVector2CircularEdge(5f, 5f);
                Main.npc[i].netUpdate = true;
            }
            return i;
        }

        // ---------- phase 2 ----------

        private void StartPhase2()
        {
            phase2 = true;
            NPC.alpha = 0;
            SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
            if (Server)
                StartDrift();
        }

        private void StartDrift()
        {
            float seconds = CalamityWorld.death ? Main.rand.NextFloat(4f, 6f) : CalamityWorld.revenge ? Main.rand.NextFloat(4.5f, 6.5f)
                : Main.expertMode ? Main.rand.NextFloat(5f, 7f) : Main.rand.NextFloat(8f, 10f);
            wait = (int)(seconds * 60f / Speed);
            SetState(State.Drift);
        }

        private void Drift(Player p)
        {
            NPC.alpha = Math.Max(0, NPC.alpha - 8);
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(p.Center) * 3.4f * Speed, 0.05f);
            if (timer >= wait && Server)
                SetState(State.Dash);
        }

        /// <summary>Dash at the player while fading out, then the next attack from another place.</summary>
        private void Dash(Player p)
        {
            if (timer == 1)
            {
                SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                NPC.velocity = NPC.SafeDirectionTo(p.Center) * 13f * Speed;
                if (Server && !Rev)
                    Escort(ModContent.NPCType<MoltenCreeper>(), ModContent.NPCType<Meltwyrm>(), ModContent.NPCType<Burner>());
            }
            NPC.alpha = Math.Min(255, timer * 5);
            NPC.velocity *= 0.985f;
            if (timer < 55 || !Server)
                return;
            dashes++;
            NPC.velocity = Vector2.Zero;
            side = Main.rand.NextBool() ? 1 : -1;
            State special = NextSpecial();
            if (special != State.Drift)
            {
                anchor = p.Center;
                Vector2 from = special switch
                {
                    State.Arc => new Vector2(0f, 430f),
                    State.RainDash => new Vector2(-620f * side, -340f),
                    _ => new Vector2(360f * side, 0f),
                };
                NPC.Center = p.Center + from;
                lastSpecial = special;
                SetState(special);
                return;
            }
            NPC.Center = p.Center + new Vector2(620f * side, Main.rand.NextFloat(-320f, 120f));
            StartDrift();
        }

        /// <summary>Spin-lunge every two dashes in Expert, a special attack after each dash in Revengeance, never the same twice when it has a choice.</summary>
        private State NextSpecial()
        {
            if (!Main.expertMode || !Rev && dashes % 2 != 0)
                return State.Drift;
            var choices = new List<State> { State.SpinLunge };
            if (Rev && LifeRatio < 0.53f)
                choices.Add(State.Arc);
            if (Rev && LifeRatio < (CalamityWorld.death ? 0.53f : 0.27f))
                choices.Add(State.RainDash);
            if (choices.Count > 1)
                choices.Remove(lastSpecial);
            return Main.rand.Next(choices);
        }

        /// <summary>The enemies that are not alive already.</summary>
        private void Escort(params int[] types)
        {
            foreach (int type in types)
                if (!NPC.AnyNPCs(type))
                    Spawn(type);
        }

        /// <summary>Fades in while circling the player, lunges when fully visible.</summary>
        private void SpinLunge(Player p)
        {
            const int spin = 80;
            if (timer <= spin)
            {
                float angle = (side > 0 ? 0f : MathHelper.Pi) + side * MathHelper.TwoPi * 1.1f * timer / spin;
                NPC.Center = p.Center + angle.ToRotationVector2() * 360f;
                NPC.velocity = Vector2.Zero;
                NPC.alpha = Math.Max(0, 255 - timer * 255 / spin);
                return;
            }
            if (timer == spin + 1)
            {
                SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                NPC.velocity = NPC.SafeDirectionTo(p.Center) * 15f * MathF.Sqrt(Speed);
            }
            else if (timer > spin + 38)
                NPC.velocity *= 0.92f;
            if (timer >= spin + 65 && Server)
                StartDrift();
        }

        /// <summary>From below the player to above them, leaving four enemies on the way.</summary>
        private void Arc(Player p)
        {
            const int duration = 80;
            if (timer <= duration)
            {
                NPC.alpha = Math.Max(0, 255 - timer * 9);
                float angle = MathHelper.PiOver2 - side * MathHelper.Pi * timer / duration;
                Vector2 to = anchor + angle.ToRotationVector2() * 430f;
                NPC.velocity = to - NPC.Center;
                if (timer == 1)
                    SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                if (Server && timer % 18 == 0)
                    Escort((timer / 18) switch
                    {
                        1 => ModContent.NPCType<MoltenCreeper>(),
                        2 => ModContent.NPCType<BeatingFlame>(),
                        3 => ModContent.NPCType<Meltwyrm>(),
                        _ => ModContent.NPCType<Burner>(),
                    });
                return;
            }
            NPC.velocity *= 0.9f;
            if (timer >= duration + 25 && Server)
                StartDrift();
        }

        /// <summary>Horizontal dash above the player that leaves 10 Magma Sprays.</summary>
        private void RainDash(Player p)
        {
            const int duration = 62;
            if (timer <= duration)
            {
                NPC.alpha = Math.Max(0, 255 - timer * 12);
                if (timer == 1)
                    SoundEngine.PlaySound(SoundID.ForceRoarPitched, NPC.Center);
                NPC.velocity = new Vector2(20f * side, 0f);
                if (Server && timer % 6 == 0)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, new Vector2(0f, 0.6f), ModContent.ProjectileType<MagmaSpray>(), SprayDamage, 0f, Main.myPlayer);
                return;
            }
            NPC.velocity *= 0.9f;
            if (timer >= duration + 25 && Server)
                StartDrift();
        }

        // ---------- damage taken, end ----------

        /// <summary>Expert, phase 1: 99.99% damage reduction while a Molten Creeper is alive.</summary>
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (Shielded && !TamingSystem.TamingNow)
                modifiers.FinalDamage *= 0.0001f;
        }

        private bool Shielded => Main.expertMode && !phase2 && NPC.AnyNPCs(ModContent.NPCType<MoltenCreeper>());

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Server && NPC.life > 0 && !phase2)
            {
                if (Main.rand.NextBool(150) && NPC.CountNPCS(ModContent.NPCType<Meltwyrm>()) < 2)
                    Spawn(ModContent.NPCType<Meltwyrm>());
                if (Main.rand.NextBool(60) && NPC.CountNPCS(ModContent.NPCType<Burner>()) < 6)
                    Spawn(ModContent.NPCType<Burner>());
            }
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 90 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, Main.rand.NextBool() ? DustID.Lava : DustID.Torch, hit.HitDirection * 2f, -2f, 0, default, 1.6f);
        }

        public override void OnKill()
        {
            if (TamingSystem.TamingNow)
                return;
            if (!CauldronSystem.Downed && !FandomMode.IsFull)
            {
                Say("Aftermath");
                CauldronSystem.GenerateOre();
            }
            CauldronSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref int potionType) => potionType = ItemID.None;

        public static void Say(string key)
        {
            var text = NetworkText.FromKey("Mods.CalamityFandom.NPCs.TheCauldron." + key);
            var color = new Color(255, 150, 60);
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(text.ToString(), color);
            else if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(text, color);
        }

        // ---------- drawing ----------

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            float breath = MathF.Sin(Main.GlobalTimeWrappedHourly * 3f) * 0.02f;
            var scale = new Vector2(1f - breath, 1f + breath) * NPC.scale;
            Vector2 origin = tex.Size() / 2f;
            if (state is State.Dash or State.SpinLunge or State.Arc or State.RainDash)
                for (int i = NPC.oldPos.Length - 1; i > 0; i--)
                    if (NPC.oldPos[i] != Vector2.Zero && Vector2.Distance(NPC.oldPos[i], NPC.position) < 400f)
                        spriteBatch.Draw(tex, NPC.oldPos[i] + NPC.Size / 2f - screenPos, null, new Color(255, 110, 30, 0) * (NPC.Opacity * 0.4f * (1f - i / (float)NPC.oldPos.Length)),
                            NPC.rotation, origin, scale, SpriteEffects.None, 0f);
            if (Shielded)
                for (int i = 0; i < 6; i++)
                    spriteBatch.Draw(tex, NPC.Center - screenPos + (MathHelper.TwoPi * i / 6f + Main.GlobalTimeWrappedHourly * 2f).ToRotationVector2() * 6f, null,
                        new Color(255, 190, 60, 0) * (NPC.Opacity * 0.45f), NPC.rotation, origin, scale, SpriteEffects.None, 0f);
            // The molten metal lights the whole basin
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, Color.White, 0.6f) * NPC.Opacity, NPC.rotation, origin, scale, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Boss beaten, and the Molten Ore that it leaves in the Underworld.</summary>
    public class CauldronSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedTheCauldron"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.GetBool("downedTheCauldron");
        public override void NetSend(BinaryWriter writer) => writer.WriteFlags(Downed);
        public override void NetReceive(BinaryReader reader) => reader.ReadFlags(out Downed);

        /// <summary>[choix] About one vein every 10 columns, in the ash of the Underworld only. Returns the number of ore tiles.</summary>
        public static int GenerateOre()
        {
            int type = ModContent.TileType<Tiles.MoltenOreTile>(), placed = 0;
            for (int vein = 0; vein < Main.maxTilesX / 10; vein++)
            {
                int x = WorldGen.genRand.Next(60, Main.maxTilesX - 60), y = WorldGen.genRand.Next(Main.UnderworldLayer + 20, Main.maxTilesY - 20);
                int radius = WorldGen.genRand.Next(2, 4);
                bool changed = false;
                for (int i = x - radius; i <= x + radius; i++)
                    for (int j = y - radius; j <= y + radius; j++)
                    {
                        Tile tile = Main.tile[i, j];
                        if (!tile.HasTile || tile.TileType != TileID.Ash || Vector2.Distance(new Vector2(i, j), new Vector2(x, y)) > radius + WorldGen.genRand.NextFloat(-0.8f, 0.4f))
                            continue;
                        tile.TileType = (ushort)type;
                        changed = true;
                        placed++;
                    }
                if (!changed)
                    continue;
                WorldGen.RangeFrame(x - 5, y - 5, x + 5, y + 5);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, x - 4, y - 4, 9, 9);
            }
            return placed;
        }
    }
}
