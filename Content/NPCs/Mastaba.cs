using CalamityFandom.Common;
using CalamityFandom.Common.Debug;
using CalamityFandom.Common.NPCs;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Dusts;
using CalamityMod.NPCs;
using CalamityMod.NPCs.SupremeCalamitas;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs
{
    /// <summary>
    /// Wiki: Mastaba.txt — optional servant of Supreme Calamitas: Holy Water thrown on her first Sepulcher turns it into
    /// this hand, and the second Sepulcher (8% of her life) does not come. Intangible until she is defeated. Stays on one
    /// side of the arena, level with the player; 10 / 7 / 5 s after its last attack, charges for 3 / 1.5 s then punches
    /// through to the other side. Only hurts during the punch.
    /// [choix] Speeds, size, the line shown during the charge; the Brimstone Hearts vanish with the Sepulcher they feed.
    /// </summary>
    public class Mastaba : ModNPC
    {
        private static readonly int[] PunchDamage = { 300, 450, 500, 525 };
        private static readonly int[] Rest = { 600, 420, 300, 300 };
        private static readonly int[] Charge = { 180, 180, 90, 90 };
        private const float PunchSpeed = 52f;
        private const float Margin = 70f;

        /// <summary>0: rests, 1: charges, 2: punches.</summary>
        private ref float State => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        /// <summary>Side of the arena: -1 left, 1 right.</summary>
        private ref float Side => ref NPC.ai[2];

        public override string Texture => "CalamityFandom/Assets/WikiEnemies/Mastaba";

        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailCacheLength[Type] = 8;
            NPCID.Sets.TrailingMode[Type] = 1;
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 100;
            NPC.scale = 1.6f;
            NPC.lifeMax = 999999;
            NPC.damage = 0;
            NPC.defense = 100;
            NPC.Calamity().DR = 0.9999f;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.chaseable = false;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath52;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.lifeMax = 999999;

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new MoonLordPortraitBackgroundProviderBestiaryInfoElement(),
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Mastaba.Bestiary"),
            });

        public override bool CheckActive() => false;

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => State == 2f;

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<AbyssalFlames>(), 300);

        public override void AI()
        {
            NPC boss = CalamityGlobalNPC.SCal >= 0 ? Main.npc[CalamityGlobalNPC.SCal] : null;
            if (boss is not { active: true } || boss.ModNPC is not SupremeCalamitas calamitas)
            {
                Vanish();
                return;
            }
            // The second Sepulcher never comes
            calamitas.hasSummonedSepulcher2 = true;

            NPC.TargetClosest(false);
            Player player = Main.player[NPC.target];
            Rectangle arena = calamitas.safeBox.Width > 0 ? calamitas.safeBox : Utils.CenteredRectangle(boss.Center, new Vector2(2000f));
            if (Side == 0f)
                Side = NPC.Center.X < arena.Center.X ? -1f : 1f;
            float Wall(float side) => side < 0f ? arena.Left + Margin : arena.Right - Margin;

            Timer++;
            NPC.damage = 0;
            switch ((int)State)
            {
                case 0:
                case 1:
                    bool charging = State == 1f;
                    int charge = DifficultyScaling.Pick(Charge);
                    // Slower at the end of the charge, then the height of the punch no longer changes
                    float follow = !charging ? 0.09f : Timer < charge - 30 ? 0.05f : 0f;
                    float y = MathHelper.Clamp(player.Center.Y, arena.Top + Margin, arena.Bottom - Margin);
                    float x = Wall(Side) + (charging ? Side * 40f * Timer / charge : 0f);
                    NPC.velocity = new Vector2((x - NPC.Center.X) * 0.12f, MathHelper.Clamp((y - NPC.Center.Y) * follow, -24f, 24f));
                    if (charging && !Main.dedServ)
                        ChargeDust(Timer / charge);
                    if (!charging && Timer >= DifficultyScaling.Pick(Rest))
                        Next(1f);
                    else if (charging && Timer == charge - 1)
                        SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, NPC.Center);
                    else if (charging && Timer >= charge)
                    {
                        SoundEngine.PlaySound(SupremeCalamitas.HellblastSound, NPC.Center);
                        NPC.velocity = new Vector2(-Side * PunchSpeed, 0f);
                        Next(2f);
                    }
                    break;
                default:
                    NPC.damage = (int)(DifficultyScaling.Pick(PunchDamage) * (Main.masterMode ? 1.5f : 1f));
                    NPC.velocity = new Vector2(-Side * PunchSpeed, 0f);
                    if ((NPC.Center.X - Wall(-Side)) * -Side >= 0f)
                    {
                        Side = -Side;
                        NPC.velocity = Vector2.Zero;
                        Next(0f);
                    }
                    break;
            }
            NPC.spriteDirection = -(int)Side;

            // "Constantly drips blood out its open wrist"
            if (!Main.dedServ && Main.rand.NextBool(3))
                Dust.NewDustPerfect(NPC.Center + new Vector2(Side * 30f, 40f) + Main.rand.NextVector2Circular(12f, 8f), DustID.Blood,
                    Vector2.UnitY * Main.rand.NextFloat(1f, 3f), 0, default, 1.5f);
        }

        private void Next(float state)
        {
            State = state;
            Timer = 0f;
            NPC.netUpdate = true;
        }

        private void ChargeDust(float charge)
        {
            Vector2 offset = Main.rand.NextVector2CircularEdge(110f, 110f);
            Dust dust = Dust.NewDustPerfect(NPC.Center + offset, (int)CalamityDusts.Brimstone, -offset * 0.06f, 0, default, 1f + charge);
            dust.noGravity = true;
        }

        /// <summary>"Releases several passive souls similarly to the Sepulcher when defeated".</summary>
        private void Vanish()
        {
            SoundEngine.PlaySound(SoundID.NPCDeath52, NPC.Center);
            if (Main.netMode != NetmodeID.MultiplayerClient)
                for (int i = 0; i < 6; i++)
                    Projectile.NewProjectile(NPC.GetSource_Death(), NPC.Center, Main.rand.NextVector2Circular(6f, 6f) - Vector2.UnitY * 3f,
                        ModContent.ProjectileType<MastabaSoul>(), 0, 0f, Main.myPlayer);
            NPC.life = 0;
            NPC.active = false;
            NPC.netUpdate = true;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            SpriteEffects flip = NPC.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 shake = State == 1f ? Main.rand.NextVector2Circular(5f, 5f) * Timer / DifficultyScaling.Pick(Charge) : Vector2.Zero;
            if (State == 1f)
            {
                // Where the punch will pass
                float power = Timer / DifficultyScaling.Pick(Charge);
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, NPC.Center - screenPos, new Rectangle(0, 0, 1, 1), new Color(255, 40, 60, 0) * 0.25f * power,
                    0f, new Vector2(NPC.spriteDirection > 0 ? 0f : 1f, 0.5f), new Vector2(2600f, NPC.height * power), SpriteEffects.None, 0f);
            }
            if (State == 2f)
                for (int i = NPC.oldPos.Length - 1; i > 0; i--)
                    spriteBatch.Draw(tex, NPC.oldPos[i] + NPC.Size / 2f - screenPos, null, new Color(255, 60, 60, 0) * (0.5f - 0.05f * i), 0f, tex.Size() / 2f, NPC.scale, flip, 0f);
            spriteBatch.Draw(tex, NPC.Center + shake - screenPos, null, Color.Lerp(NPC.GetAlpha(drawColor), Color.White, 0.5f), 0f, tex.Size() / 2f, NPC.scale, flip, 0f);
            return false;
        }
    }

    /// <summary>Harmless soul that rises and fades.</summary>
    public class MastabaSoul : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 150;
        }

        public override void AI()
        {
            Projectile.velocity = new Vector2(Projectile.velocity.X * 0.97f, MathHelper.Lerp(Projectile.velocity.Y, -5f, 0.03f));
            if (Main.dedServ)
                return;
            for (int i = 0; i < 2; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), (int)CalamityDusts.Brimstone,
                    Projectile.velocity * 0.3f, 0, default, 1.6f * Projectile.timeLeft / 150f).noGravity = true;
        }
    }

    /// <summary>Holy Water on the Sepulcher of Supreme Calamitas.</summary>
    public class SepulcherHolyWater : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation) => projectile.type == ProjectileID.HolyWater;

        public override void Load() => SelfTest.ExtraChecks.Add(test =>
        {
            foreach (NPC npc in Main.npc)
                npc.active = false;
            // Placed by hand: NPC.NewNPC calls the other mods' OnSpawn, which crash without a world (Boss Checklist)
            int slot = 40;
            int Spawn<T>() where T : ModNPC
            {
                Main.npc[++slot] = new NPC();
                Main.npc[slot].SetDefaults(ModContent.NPCType<T>());
                Main.npc[slot].whoAmI = slot;
                Main.npc[slot].active = true;
                return slot;
            }
            int savedBoss = CalamityGlobalNPC.SCal;
            int boss = CalamityGlobalNPC.SCal = Spawn<SupremeCalamitas>();
            int head = Spawn<SepulcherHead>();
            Spawn<BrimstoneHeart>();
            var calamitas = (SupremeCalamitas)Main.npc[boss].ModNPC;
            calamitas.hasSummonedSepulcher2 = true;
            test.Expect(!Turn(Main.npc[head]) && Main.npc[head].active, "Mastaba : pas avec le second Sepulcher");
            calamitas.hasSummonedSepulcher2 = false;
            test.Expect(Turn(Main.npc[head]) && !NPC.AnyNPCs(ModContent.NPCType<SepulcherHead>()) && !NPC.AnyNPCs(ModContent.NPCType<BrimstoneHeart>())
                && calamitas.hasSummonedSepulcher2, "Mastaba : remplace le premier Sepulcher et ses coeurs");
            CalamityGlobalNPC.SCal = savedBoss;
            foreach (NPC npc in Main.npc)
                npc.active = false;
        });

        private static bool IsSepulcher(NPC npc) => npc.active && npc.ModNPC is SepulcherHead or SepulcherBody or SepulcherBodyEnergyBall or SepulcherTail or SepulcherArm;

        public override void PostAI(Projectile projectile)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || CalamityGlobalNPC.SCal < 0)
                return;
            foreach (NPC npc in Main.ActiveNPCs)
                if (IsSepulcher(npc) && npc.Hitbox.Intersects(projectile.Hitbox))
                {
                    projectile.Kill();
                    Touch(npc);
                    return;
                }
        }

        /// <summary>First Sepulcher: becomes the Mastaba. Second: only flashes white. Server or single player.</summary>
        public static void Touch(NPC part)
        {
            Vector2 at = part.Center;
            if (Turn(part))
                NPC.NewNPC(Main.npc[CalamityGlobalNPC.SCal].GetSource_FromAI(), (int)at.X, (int)at.Y + 50, ModContent.NPCType<Mastaba>());
        }

        /// <summary>Removes the first Sepulcher and its hearts; true when the Mastaba must take their place.</summary>
        private static bool Turn(NPC part)
        {
            NPC boss = CalamityGlobalNPC.SCal >= 0 ? Main.npc[CalamityGlobalNPC.SCal] : null;
            if (boss is not { active: true } || boss.ModNPC is not SupremeCalamitas calamitas)
                return false;
            if (calamitas.hasSummonedSepulcher2)
            {
                SepulcherFlash.Send();
                return false;
            }
            Vector2 at = part.Center;
            foreach (NPC npc in Main.ActiveNPCs)
                if (IsSepulcher(npc) || npc.ModNPC is BrimstoneHeart)
                {
                    npc.life = 0;
                    npc.active = false;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
                }
            calamitas.hasSummonedSepulcher2 = true;
            boss.netUpdate = true;
            ServerSound.Play(SepulcherHead.DeathSound, at);
            return true;
        }
    }

    /// <summary>"It will flash white down its segments, but do nothing else".</summary>
    public class SepulcherFlash : GlobalNPC
    {
        private static uint start;

        public override bool AppliesToEntity(NPC npc, bool lateInstantiation) =>
            lateInstantiation && npc.ModNPC is SepulcherHead or SepulcherBody or SepulcherBodyEnergyBall or SepulcherTail;

        public static void Send()
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Receive();
                return;
            }
            ModPacket packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
            packet.Write((byte)CalamityFandom.ExtraPacket.SepulcherFlash);
            packet.Send();
        }

        public static void Receive() => start = Main.GameUpdateCount;

        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            uint since = Main.GameUpdateCount - start;
            if (start == 0 || since > 90)
                return;
            // The segments follow each other in the order of their slots
            float order = npc.realLife >= 0 ? (npc.whoAmI - npc.realLife) * 0.8f : 0f;
            float light = 1f - System.Math.Abs(since - order) / 10f;
            if (light > 0f)
                drawColor = Color.Lerp(drawColor, Color.White, light);
        }
    }
}
