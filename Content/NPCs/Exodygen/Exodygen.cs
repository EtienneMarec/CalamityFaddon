using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Content.Buffs;
using CalamityMod;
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

namespace CalamityFandom.Content.NPCs.Exodygen
{
    /// <summary>
    /// Wiki: Exodygen.txt — Epilogue superboss, "a god that takes the appearance of a slime", summoned by the Eschaton.
    /// Phase 1: teleports with a fan of Exoblade beams that speed up; left-right dashes with a circle of Exolights
    /// around the player; random fans of Exolights from above. Phase 2 (75%): two crosses on the player from which
    /// turrets shoot; 3 rays (horizontal then vertical) that it crosses while rushing; slow and fast Gauss Nukes.
    /// Phase 3 (50%): Omega Sighter, to be killed to continue (teleports and beams, cross dashes, Exolight bombs).
    /// Phase 4: giant star under the player; beams that close in then a blast; bubble (outside the bubble: Exo
    /// Annihilate) and a stream of Exolights. Phase 5 (25%): shockwaves and aura; Exo slayer swords; diagonal ray and 4 dashes
    /// that leave swords; 4 teleports that place Neutron Stars (spinning rays); invincible, a
    /// Singularity sucks in the Exolights then spins with a giant ray. Exo Annihilate 1.1 s on all projectiles; infinite
    /// flight during the fight. Choices: `docs/decisions.md`, batch of 01/12 (9). Superboss: no Taming.
    /// </summary>
    [AutoloadBossHead]
    public class Exodygen : ModNPC
    {
        private enum Move
        {
            Intro, BladeFan, SideDash, LightRain,          // phase 1
            Crosses, BeamDash, Nukes,                       // phase 2
            SighterWait,                                     // phase 3 (avec l'Omega Sighter)
            Star, ClosingBlades, Bubble,                    // phase 4
            Swords, DiagonalDash, NeutronStars, Singularity // phase 5
        }

        private Move move;
        private int timer, phase = 1, sub, cycle;
        private Vector2 anchor;
        public static bool Active;

        private Player Target => Main.player[NPC.target];
        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;
        private float Speed => (CalamityWorld.revenge ? 1.15f : 1f) * (CalamityWorld.death ? 1.1f : 1f);

        public static int Small => Dv.ProjDamage(120, 240, 360, 360);
        public static int Big => Dv.ProjDamage(150, 300, 450, 450);
        public static int Huge => Dv.ProjDamage(200, 400, 600, 600);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 260;
            NPC.height = 160;
            NPC.lifeMax = 10000000;
            NPC.damage = 300;
            NPC.defense = 50;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit49;
            NPC.DeathSound = SoundID.NPCDeath61;
            NPC.value = Item.buyPrice(platinum: 200) / 5;
            NPC.npcSlots = 30f;
            NPC.netAlways = true;
            NPC.Calamity().DR = 0.1f;
            if (!Main.dedServ)
                Music = MusicID.LunarBoss;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(10000000, 10500000, 11000000, 15500000) * balance);
            NPC.damage = Dv.Dv(300, 600, 900, 900);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Exodygen.Bestiary"));

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)move);
            writer.Write(timer);
            writer.Write(phase);
            writer.Write(sub);
            writer.Write(cycle);
            writer.WriteVector2(anchor);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            move = (Move)reader.ReadByte();
            timer = reader.ReadInt32();
            phase = reader.ReadInt32();
            sub = reader.ReadInt32();
            cycle = reader.ReadInt32();
            anchor = reader.ReadVector2();
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 2f, Pitch = -0.5f }, NPC.Center);
            if (!Main.dedServ && Main.LocalPlayer.Distance(NPC.Center) < 4000f)
                Main.LocalPlayer.Calamity().GeneralScreenShakePower = 20f;
        }

        // ------------------------------------------------------------- outils

        private void Shoot<T>(Vector2 pos, Vector2 vel, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) where T : ModProjectile
        {
            if (Server)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, vel, ModContent.ProjectileType<T>(), damage, 0f, Main.myPlayer, ai0, ai1, ai2);
        }

        private void Ring(Vector2 center, int n, float speed, float mode = 0f, float offset = 0f)
        {
            for (int i = 0; i < n; i++)
                Shoot<ExoLight>(center, (MathHelper.TwoPi * i / n + offset).ToRotationVector2() * speed, Small, mode);
        }

        private void Teleport(Vector2 to)
        {
            Burst();
            NPC.Center = to;
            NPC.velocity = Vector2.Zero;
            Burst();
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            NPC.netUpdate = true;
        }

        private void Burst()
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < 40; i++)
                Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(120f, 70f), DustID.RainbowMk2, Main.rand.NextVector2Circular(8f, 8f), 0,
                    Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 1.6f).noGravity = true;
        }

        private void NewMove(Move m)
        {
            move = m;
            timer = 0;
            sub = 0;
            NPC.netUpdate = true;
        }

        private void Next()
        {
            if (!Server)
                return;
            Move[] list = phase switch
            {
                1 => new[] { Move.BladeFan, Move.SideDash, Move.LightRain },
                2 => new[] { Move.Crosses, Move.BeamDash, Move.Nukes },
                4 => new[] { Move.Star, Move.ClosingBlades, Move.Bubble },
                _ => new[] { Move.Swords, Move.DiagonalDash, Move.NeutronStars, Move.Singularity },
            };
            NewMove(list[cycle++ % list.Length]);
            timer = -(int)(40 / Speed);
        }

        private void Hover(Vector2 spot, float lerp = 0.1f) => NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * lerp, 0.2f);

        // ------------------------------------------------------------- IA

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target == 255 || Target.dead || !Target.active)
            {
                NPC.TargetClosest();
                if (Target.dead || !Target.active)
                {
                    NPC.velocity.Y -= 0.5f;
                    NPC.EncourageDespawn(10);
                    return;
                }
            }
            Player p = Target;
            Active = true;
            Lighting.AddLight(NPC.Center, 0.8f, 0.8f, 1f);
            NPC.Calamity().DR = move == Move.NeutronStars ? 0.3f : 0.1f;
            NPC.dontTakeDamage = move == Move.SighterWait || move == Move.Singularity || move == Move.Intro;

            float life = NPC.life / (float)NPC.lifeMax;
            if (Server)
            {
                if (phase == 1 && life <= 0.75f)
                {
                    phase = 2;
                    cycle = 0;
                    NewMove(Move.Crosses);
                }
                else if (phase == 2 && life <= 0.5f)
                {
                    phase = 3;
                    NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y - 300, ModContent.NPCType<OmegaSighter>(), 0, NPC.whoAmI);
                    NewMove(Move.SighterWait);
                }
                else if (phase == 3 && move == Move.SighterWait && timer > 60 && !NPC.AnyNPCs(ModContent.NPCType<OmegaSighter>()))
                {
                    phase = 4;
                    cycle = 0;
                    Next();
                }
                else if (phase == 4 && life <= 0.25f)
                {
                    phase = 5;
                    cycle = 0;
                    ServerSound.Play(SoundID.Item122 with { Volume = 1.5f }, NPC.Center);
                    for (int i = 0; i < 4; i++)
                        Ring(NPC.Center, 24, 6f + i * 2f, 0f, i * 0.13f);
                    Next();
                }
            }

            timer++;
            switch (move)
            {
                case Move.Intro:
                    NPC.velocity *= 0.9f;
                    if (timer > 120)
                        Next();
                    break;
                case Move.BladeFan: BladeFan(p); break;
                case Move.SideDash: SideDash(p); break;
                case Move.LightRain: LightRain(p); break;
                case Move.Crosses: Crosses(p); break;
                case Move.BeamDash: BeamDash(p); break;
                case Move.Nukes: Nukes(p); break;
                case Move.SighterWait: SighterWait(p); break;
                case Move.Star: Star(p); break;
                case Move.ClosingBlades: ClosingBlades(p); break;
                case Move.Bubble: Bubble(p); break;
                case Move.Swords: Swords(p); break;
                case Move.DiagonalDash: DiagonalDash(p); break;
                case Move.NeutronStars: NeutronStars(p); break;
                case Move.Singularity: Singularity(p); break;
            }
            if (phase >= 5 && !Main.dedServ && Main.rand.NextBool(2))
            {
                float a = Main.GlobalTimeWrappedHourly * 4f + Main.rand.NextFloat(MathHelper.TwoPi);
                Dust.NewDustPerfect(NPC.Center + a.ToRotationVector2() * 150f, DustID.RainbowMk2, a.ToRotationVector2().RotatedBy(MathHelper.PiOver2) * 4f, 0,
                    Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 1.4f).noGravity = true;
            }
        }

        // phase 1 ------------------------------------------------------

        private void BladeFan(Player p)
        {
            NPC.velocity *= 0.9f;
            if (timer > 0 && timer % 40 == 1)
            {
                Teleport(p.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * 520f);
                Vector2 dir = NPC.SafeDirectionTo(p.Center);
                for (int i = -3; i <= 3; i++)
                    Shoot<ExoBlade>(NPC.Center, dir.RotatedBy(i * 0.18f) * 4f, Small, 1f);
            }
            if (timer >= 40 * 4)
                Next();
        }

        private void SideDash(Player p)
        {
            int each = (int)(50 / Speed);
            int local = Math.Max(0, timer) % each;
            if (local == 1)
            {
                Teleport(p.Center + new Vector2((timer / each) % 2 == 0 ? -650f : 650f, 0f));
                anchor = p.Center - NPC.Center;
                Ring(p.Center, 16, 0.01f, 1f);
            }
            if (local > 15)
                NPC.velocity = anchor.SafeNormalize(Vector2.UnitX) * 32f * Speed;
            else
                NPC.velocity *= 0.85f;
            if (timer >= each * 6)
                Next();
        }

        private void LightRain(Player p)
        {
            if (timer == 1)
                Teleport(p.Center + new Vector2(0f, -420f));
            Hover(p.Center + new Vector2(0f, -420f), 0.06f);
            if (timer > 0 && timer % 20 == 0)
            {
                float a = Main.rand.NextFloat(MathHelper.TwoPi);
                for (int i = 0; i < 8; i++)
                    Shoot<ExoLight>(NPC.Center, (a + i * 0.25f).ToRotationVector2() * 9f, Small);
            }
            if (timer >= 200)
                Next();
        }

        // phase 2 ------------------------------------------------------

        private void Crosses(Player p)
        {
            Hover(p.Center + new Vector2(0f, -380f));
            if (timer == 1)
                for (int c = 0; c < 2; c++)
                {
                    // A straight cross then an X cross: announced rays, then streams of bullets from the off-screen "turrets"
                    float rot = c * MathHelper.PiOver4;
                    for (int k = 0; k < 4; k++)
                        Shoot<ExoRay>(p.Center, (rot + k * MathHelper.PiOver2).ToRotationVector2(), Small, 60 + c * 50, 0f, 900f);
                }
            if (timer >= 200)
                Next();
        }

        private void BeamDash(Player p)
        {
            if (timer == 1)
            {
                anchor = p.Center;
                for (int i = -1; i <= 1; i++)
                {
                    Shoot<ExoRay>(anchor + new Vector2(-1200f, i * 220f), Vector2.UnitX, Big, 50, 1f, 2400f);
                    Shoot<ExoRay>(anchor + new Vector2(i * 220f, -1200f), Vector2.UnitY, Big, 90, 1f, 2400f);
                }
            }
            int each = (int)(45 / Speed);
            if (timer > 0 && timer % each == 1)
            {
                Teleport(p.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * 600f);
                sub++;
                Ring(NPC.Center, 12, 7f);
            }
            if (timer > 0 && timer % each > 12)
                NPC.velocity = NPC.SafeDirectionTo(p.Center) * 30f * Speed;
            if (timer >= each * 4)
                Next();
        }

        private void Nukes(Player p)
        {
            if (timer == 1)
                Teleport(p.Center + new Vector2(0f, -450f));
            Hover(p.Center + new Vector2(0f, -450f), 0.05f);
            if (timer == 20)
                Shoot<ExoNuke>(NPC.Center, NPC.SafeDirectionTo(p.Center) * 3f, Big, 1f);
            if (timer > 30 && timer % 25 == 0 && timer < 180)
                Shoot<ExoNuke>(NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedByRandom(0.3f) * 13f, Big, 0f);
            if (timer >= 230)
                Next();
        }

        // phase 3 ------------------------------------------------------

        /// <summary>The Omega Sighter reads this position: Exodygen on the right / on the left, or in a cross during the dashes.</summary>
        private void SighterWait(Player p)
        {
            int local = Math.Max(0, timer) % 360;
            if (local < 120)
            {
                Vector2 side = p.Center + new Vector2(local < 60 ? 600f : -600f, 0f);
                if (local == 1 || local == 60)
                    Teleport(side);
                NPC.velocity *= 0.8f;
            }
            else if (local < 280)
            {
                int dash = (local - 120) / 40;
                if ((local - 120) % 40 == 0)
                {
                    Teleport(p.Center + new Vector2(dash % 2 == 0 ? -620f : 620f, 0f));
                    Ring(p.Center, 10, 0.01f, 1f);
                }
                if ((local - 120) % 40 > 10)
                    NPC.velocity = new Vector2(Math.Sign(p.Center.X - NPC.Center.X) * 34f, 0f);
            }
            else
            {
                Hover(p.Center + new Vector2(150f, -420f));
                if (local % 30 == 0)
                    Shoot<ExoLight>(NPC.Center, NPC.SafeDirectionTo(p.Center) * 7f, Small, 2f);
            }
        }

        // phase 4 ------------------------------------------------------

        private void Star(Player p)
        {
            if (timer == 1)
            {
                Teleport(p.Center + new Vector2(0f, 800f));
                Shoot<ExoStar>(p.Center + new Vector2(0f, 420f), Vector2.Zero, Big, NPC.target);
            }
            NPC.velocity *= 0.9f;
            if (timer >= 330)
                Next();
        }

        private void ClosingBlades(Player p)
        {
            int half = 150;
            int local = Math.Max(0, timer) % half;
            bool top = timer < half;
            if (local == 1)
            {
                Teleport(p.Center + new Vector2(0f, top ? -460f : 460f));
                anchor = p.Center;
                for (int i = 0; i < 12; i++)
                {
                    Vector2 from = anchor + (MathHelper.TwoPi * i / 12).ToRotationVector2() * 900f;
                    Shoot<ExoBlade>(from, (anchor - from).SafeNormalize(Vector2.UnitY) * 6f, Small, 0f);
                }
            }
            NPC.velocity *= 0.9f;
            if (local == 110)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.3f }, NPC.Center);
                Shoot<ExodygenBlast>(NPC.Center, Vector2.Zero, Big);
                Ring(NPC.Center, 20, 8f);
            }
            if (timer >= half * 2)
                Next();
        }

        private void Bubble(Player p)
        {
            if (timer == 1)
            {
                Teleport(p.Center + new Vector2(0f, -360f));
                anchor = (p.Center + NPC.Center) / 2f;
            }
            NPC.velocity *= 0.85f;
            const float radius = 600f;
            // Outside the bubble: Exo Annihilate until the player comes back
            Player me = Main.LocalPlayer;
            if (!Main.dedServ && !me.dead && me.Distance(anchor) > radius && timer > 0)
                me.AddBuff(ModContent.BuffType<ExoAnnihilate>(), 30);
            if (!Main.dedServ && timer % 2 == 0)
                for (int i = 0; i < 6; i++)
                {
                    float a = Main.rand.NextFloat(MathHelper.TwoPi);
                    Dust.NewDustPerfect(anchor + a.ToRotationVector2() * radius, DustID.RainbowMk2, Vector2.Zero, 0, Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.7f), 1.2f).noGravity = true;
                }
            if (timer > 30 && timer % 5 == 0)
                Shoot<ExoLight>(NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedByRandom(0.15f) * 12f, Small);
            if (timer >= 300)
                Next();
        }

        // phase 5 ------------------------------------------------------

        private void Swords(Player p)
        {
            if (timer == 1)
                Teleport(p.Center + new Vector2(0f, -420f));
            Hover(p.Center + new Vector2(0f, -420f), 0.06f);
            if (timer > 0 && timer % 12 == 0 && timer < 150)
                Shoot<ExoSword>(NPC.Center, -NPC.SafeDirectionTo(p.Center).RotatedByRandom(0.8f) * 9f, Small);
            if (timer >= 220)
                Next();
        }

        private void DiagonalDash(Player p)
        {
            if (timer == 1)
                Shoot<ExoRay>(p.Center + new Vector2(-1200f, -1200f), new Vector2(1f, 1f).SafeNormalize(Vector2.UnitX), Huge, 60, 1f, 3400f);
            int each = (int)(50 / Speed);
            int local = Math.Max(0, timer) % each;
            if (local == 1)
            {
                Teleport(p.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * 620f);
                anchor = p.Center - NPC.Center;
            }
            if (local > 12)
            {
                NPC.velocity = anchor.SafeNormalize(Vector2.UnitX) * 32f * Speed;
                if (local % 5 == 0)
                {
                    Shoot<ExoSword>(NPC.Center, Vector2.Zero, Small, 1f);
                    Shoot<ExoLight>(NPC.Center, Main.rand.NextVector2Unit() * 4f, Small);
                }
            }
            if (timer >= each * 4)
                Next();
        }

        private void NeutronStars(Player p)
        {
            int each = 60;
            if (timer > 0 && timer % each == 1 && timer / each < 4)
            {
                Teleport(p.Center + (MathHelper.PiOver2 * (timer / each)).ToRotationVector2() * 520f);
                Shoot<ExoNeutronStar>(NPC.Center, Vector2.Zero, Big, Main.rand.NextBool() ? 1f : -1f);
                Ring(NPC.Center, 10, 6f);
            }
            NPC.velocity *= 0.9f;
            if (timer >= each * 4 + 120)
                Next();
        }

        private void Singularity(Player p)
        {
            if (timer == 1)
            {
                Teleport(p.Center + new Vector2(0f, -420f));
                Shoot<ExoSingularity>(NPC.Center + new Vector2(0f, 200f), Vector2.Zero, Huge, Main.rand.NextBool() ? 1f : -1f);
            }
            NPC.velocity *= 0.9f;
            if (timer >= 420)
                Next();
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<ExoAnnihilate>(), 66);

        public override void OnKill()
        {
            Active = false;
            ExodygenSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.OmegaHealingPotion>();

        // Expert item listed under the bag line of the infobox, which WikiLoot does not read (no Exodygen bag yet);
        // kept in Full Fandom, where WikiLoot removes the drops missing from the infobox
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            var rule = Terraria.GameContent.ItemDropRules.ItemDropRule.ByCondition(new Terraria.GameContent.ItemDropRules.Conditions.IsExpert(),
                ModContent.ItemType<Items.Accessories.ExoGel>());
            npcLoot.Add(rule);
            Common.WikiData.WikiLoot.Keep.Add(rule);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color c = Color.Lerp(drawColor, Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.2f) % 1f, 0.6f, 0.8f), 0.4f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, c, 0f, tex.Size() / 2f, NPC.scale * 0.7f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Omega Sighter (phase 3): above then below the player, big beam on each teleport; cross dashes; Exolight bombs.</summary>
    public class OmegaSighter : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 170;
            NPC.lifeMax = 1250000;
            NPC.damage = 100;
            NPC.defense = 50;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.netAlways = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(1250000, 1500000, 1750000, 2000000) * balance);
            NPC.damage = Dv.Dv(100, 200, 300, 300);
        }

        public override bool CheckActive() => false;

        public override void AI()
        {
            NPC owner = Main.npc[(int)NPC.ai[1]];
            if (!owner.active || owner.type != ModContent.NPCType<Exodygen>())
            {
                NPC.active = false;
                return;
            }
            NPC.TargetClosest();
            Player p = Main.player[NPC.target];
            int local = (int)(NPC.ai[0]++ % 360);
            bool server = Main.netMode != NetmodeID.MultiplayerClient;
            NPC.rotation = NPC.AngleTo(p.Center) - MathHelper.PiOver2;
            if (local < 120)
            {
                Vector2 spot = p.Center + new Vector2(0f, local < 60 ? -560f : 560f);
                if (local == 1 || local == 60)
                {
                    NPC.Center = spot;
                    if (server)
                        for (int i = -1; i <= 1; i++)
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedBy(i * 0.15f) * 6f, ModContent.ProjectileType<ExoBlade>(), Exodygen.Small, 0f, Main.myPlayer, 1f);
                }
                NPC.velocity *= 0.8f;
            }
            else if (local < 280)
            {
                int dash = (local - 120) / 40;
                if ((local - 120) % 40 == 0)
                    NPC.Center = p.Center + new Vector2(0f, dash % 2 == 0 ? -620f : 620f);
                if ((local - 120) % 40 > 10)
                    NPC.velocity = new Vector2(0f, Math.Sign(p.Center.Y - NPC.Center.Y) * 34f);
            }
            else
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, (p.Center + new Vector2(-150f, -420f) - NPC.Center) * 0.1f, 0.2f);
                if (local % 30 == 15 && server)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center) * 7f, ModContent.ProjectileType<ExoLight>(), Exodygen.Small, 0f, Main.myPlayer, 2f);
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<ExoAnnihilate>(), 66);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, Color.Lerp(drawColor, Color.White, 0.3f), NPC.rotation, tex.Size() / 2f, 0.7f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Exodygen projectile: Exo Annihilate 1.1 s.</summary>
    public abstract class ExoProjectile : ModProjectile
    {
        public override string Texture => "CalamityMod/Particles/BloomCircle";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<ExoAnnihilate>(), 66);

        protected Color Rainbow => Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.5f + Projectile.whoAmI * 0.07f) % 1f, 1f, 0.65f);

        protected void DrawBloom(float scale)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Rainbow with { A = 0 }, 0f, tex.Size() / 2f, scale, SpriteEffects.None);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White with { A = 0 }, 0f, tex.Size() / 2f, scale * 0.5f, SpriteEffects.None);
        }
    }

    /// <summary>Exolight: ai[0] = 0 straight, 1 motionless then outward (circle), 2 bomb that bursts into 8.</summary>
    public class ExoLight : ExoProjectile
    {
        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.ai[0] == 1f && Projectile.localAI[0] == 40)
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitY) * 9f;
            if (Projectile.ai[0] == 2f && Projectile.localAI[0] == 50)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    for (int i = 0; i < 8; i++)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / 8).ToRotationVector2() * 7f,
                            Type, Projectile.damage, 0f, Main.myPlayer);
                Projectile.Kill();
            }
            Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.6f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawBloom(Projectile.ai[0] == 2f ? 0.35f : 0.15f);
            return false;
        }
    }

    /// <summary>Enlarged Exoblade beam: ai[0] = 1 speeds up.</summary>
    public class ExoBlade : ExoProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Melee/Exobeam";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 40;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 1f && Projectile.velocity.Length() < 26f)
                Projectile.velocity *= 1.04f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            // The texture has an opaque black background: additive only (A = 0), or it shows as a dark square
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White with { A = 0 }, Projectile.rotation, tex.Size() / 2f, 1.3f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Ray: announced for ai[0] frames, then dangerous for 40 frames; ai[1] = 0: turret ray (stream of bullets along the
    /// line), 1: solid ray; ai[2] = length. From its position, in its direction (velocity).
    /// </summary>
    public class ExoRay : ExoProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 400;
        }

        public override bool ShouldUpdatePosition() => false;

        private bool Live => Projectile.localAI[0] >= Projectile.ai[0];

        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] > Projectile.ai[0] + 40)
            {
                Projectile.Kill();
                return;
            }
            // Turret: bullets arrive from afar along the line toward its origin
            if (Live && Projectile.ai[1] == 0f && Projectile.localAI[0] % 4 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + dir * Projectile.ai[2], -dir * 22f, ModContent.ProjectileType<ExoLight>(), Projectile.damage, 0f, Main.myPlayer);
            }
        }

        public override bool CanHitPlayer(Player target) => Live && Projectile.ai[1] == 1f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitX) * Projectile.ai[2], 30f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            float width = Live ? (Projectile.ai[1] == 1f ? 30f : 4f) : 2f;
            Color c = Live ? Rainbow : Rainbow * 0.4f;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), c, dir.ToRotation(),
                new Vector2(0f, 0.5f), new Vector2(Projectile.ai[2], width), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Gauss Nuke: ai[0] = 1 slow and huge; explodes into a circle of Exolights.</summary>
    public class ExoNuke : ExoProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Exodygen/ExodygenNuke";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 12;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 50;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 1f)
                Projectile.scale = 2f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 12;
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int n = Projectile.ai[0] == 1f ? 24 : 8;
            for (int i = 0; i < n; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / n).ToRotationVector2() * 8f, ModContent.ProjectileType<ExoLight>(), Exodygen.Small, 0f, Main.myPlayer);
        }

        public override bool PreDraw(ref Color lightColor) => true;

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Blast (phase 4): large motionless explosion.</summary>
    public class ExodygenBlast : ExoProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 400;
            Projectile.timeLeft = 15;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawBloom(3f * Projectile.timeLeft / 15f);
            return false;
        }
    }

    /// <summary>Giant star (phase 4): 5 volleys of huge Exolights in all directions, and 5 small ones toward the player (ai[0]).</summary>
    public class ExoStar : ExoProjectile
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 160;
            Projectile.timeLeft = 320;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] % 55 == 0 && Projectile.localAI[0] <= 275 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Player p = Main.player[(int)Projectile.ai[0]];
                float off = Main.rand.NextFloat(MathHelper.TwoPi);
                for (int i = 0; i < 12; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (off + MathHelper.TwoPi * i / 12).ToRotationVector2() * 6f, ModContent.ProjectileType<ExoLight>(), Exodygen.Big, 0f, Main.myPlayer, 2f);
                for (int i = 0; i < 5; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(p.Center).RotatedBy((i - 2) * 0.1f) * 10f, ModContent.ProjectileType<ExoLight>(), Exodygen.Small, 0f, Main.myPlayer);
            }
            Lighting.AddLight(Projectile.Center, 1f, 1f, 1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawBloom(1.4f + 0.1f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f));
            return false;
        }
    }

    /// <summary>Exo slayer sword: slow, seeks the player, then flies straight while speeding up (ai[0] = 1: placed by a dash).</summary>
    public class ExoSword : ExoProjectile
    {
        public override string Texture => "CalamityMod/Items/Weapons/Melee/Exoblade";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 30;
            Projectile.timeLeft = 260;
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            Player p = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
            if (Projectile.localAI[0] < 70)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(p.Center) * 4f, 0.05f);
            else if (Projectile.velocity.Length() < 28f)
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitY) * (Projectile.velocity.Length() + 0.8f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, tex.Size() / 2f, 0.4f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Neutron Star: 4 rays that spin (ai[0] = direction) for 3 s.</summary>
    public class ExoNeutronStar : ExoProjectile
    {
        private const float Length = 900f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 60;
            Projectile.timeLeft = 200;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI() => Projectile.rotation += 0.02f * Projectile.ai[0] * (Projectile.timeLeft < 180 ? 1f : 0f);

        public override bool CanHitPlayer(Player target) => Projectile.timeLeft < 180;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < 4; i++)
            {
                float _ = 0f;
                Vector2 dir = (Projectile.rotation + MathHelper.PiOver2 * i).ToRotationVector2();
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + dir * Length, 24f, ref _))
                    return true;
            }
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawBloom(0.6f);
            for (int i = 0; i < 4; i++)
            {
                Vector2 dir = (Projectile.rotation + MathHelper.PiOver2 * i).ToRotationVector2();
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), Rainbow * (Projectile.timeLeft < 180 ? 1f : 0.3f),
                    dir.ToRotation(), new Vector2(0f, 0.5f), new Vector2(Length, Projectile.timeLeft < 180 ? 20f : 3f), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>
    /// Singularity (phase 5): sucks in the Exolights for 2 s while glowing more and more, then a small ray spins (ai[0] = direction)
    /// and becomes giant and deadly; a few slow Exolights leave the center; everything fades after 7 s.
    /// </summary>
    public class ExoSingularity : ExoProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/Exodygen/ExodygenSingularity";
        private const float Length = 1600f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 50;
            Projectile.timeLeft = 420;
        }

        public override bool ShouldUpdatePosition() => false;

        private float T => 420 - Projectile.timeLeft;

        public override void AI()
        {
            if (T < 120)
            {
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.type == ModContent.ProjectileType<ExoLight>() && p.Distance(Projectile.Center) < 900f)
                    {
                        p.velocity = Vector2.Lerp(p.velocity, p.SafeDirectionTo(Projectile.Center) * 10f, 0.08f);
                        if (p.Distance(Projectile.Center) < 30f)
                            p.Kill();
                    }
            }
            else
                Projectile.rotation += 0.012f * Projectile.ai[0];
            if (T > 160 && T % 25 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Unit() * 3f, ModContent.ProjectileType<ExoLight>(), Exodygen.Small, 0f, Main.myPlayer);
        }

        private float BeamWidth => T < 120 ? 0f : T < 180 ? 6f : 60f;

        public override bool CanHitPlayer(Player target) => T >= 180;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            Vector2 dir = Projectile.rotation.ToRotationVector2();
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - dir * Length, Projectile.Center + dir * Length, BeamWidth, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            float glow = Math.Min(1f, T / 120f);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White * (0.6f + glow * 0.4f), 0f, tex.Size() / 2f, 1f + glow, SpriteEffects.None);
            if (BeamWidth > 0f)
            {
                Vector2 dir = Projectile.rotation.ToRotationVector2();
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - dir * Length - Main.screenPosition, new Rectangle(0, 0, 1, 1), Rainbow,
                    dir.ToRotation(), new Vector2(0f, 0.5f), new Vector2(Length * 2f, BeamWidth), SpriteEffects.None);
            }
            return false;
        }
    }

    public class ExodygenSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedExodygen"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedExodygen");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();

        public override void PostUpdateWorld()
        {
            if (!NPC.AnyNPCs(ModContent.NPCType<Exodygen>()))
                Exodygen.Active = false;
        }
    }

    /// <summary>"The player having infinite flight" during the fight.</summary>
    public class ExodygenFlight : ModPlayer
    {
        public override void PostUpdateEquips()
        {
            if (Exodygen.Active)
                Player.wingTime = Math.Max(Player.wingTime, Player.wingTimeMax);
        }
    }

    /// <summary>
    /// Wiki: Eschaton.txt — summons Exodygen (not consumable) if the Vision of the Tyrant has been defeated. [choix] The Vision of the
    /// Tyrant does not exist yet: after the Boss Rush (Exodygen's page: "meant after the Boss Rush"). Recipe through
    /// WikiRecipes.
    /// </summary>
    public class Eschaton : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 20;
        }

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 58;
            Item.useTime = Item.useAnimation = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
        }

        public override bool CanUseItem(Player player) => DownedBossSystem.downedBossRush && !NPC.AnyNPCs(ModContent.NPCType<Exodygen>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            int type = ModContent.NPCType<Exodygen>();
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }
}
