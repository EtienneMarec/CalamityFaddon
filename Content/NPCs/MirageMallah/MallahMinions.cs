using System;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.MirageMallah
{
    /// <summary>
    /// Medjed de Puppet Summon : marionnette tenue par une main de Mirage Mallah (ai0 : boss, ai1 : main, ai2 = 1 : repart),
    /// entité à part qui tire des runes (Holy Flames). [choix] {{dv|3000|4500|5500|6500}} PV, une rune par seconde un quart.
    /// </summary>
    public class MallahMedjed : ModNPC
    {
        public override string Texture => "CalamityFandom/Content/NPCs/MirageMallah/MirageMallahMedjed";

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 26;
            NPC.height = 40;
            NPC.lifeMax = 3000;
            NPC.damage = 0;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit54;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.value = 0;
            NPC.scale = 1.6f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = (int)(Dv.Dv(3000, 4500, 5500, 6500) * balance);

        public override void AI()
        {
            int b = (int)NPC.ai[0];
            if (b < 0 || b >= Main.maxNPCs || Main.npc[b].ModNPC is not MirageMallah boss || boss.phase >= 3)
            {
                NPC.active = false;
                return;
            }
            Player p = Main.player[Main.npc[b].target];
            if (NPC.ai[2] == 1f)
            {
                NPC.velocity.Y -= 0.6f;
                if (NPC.Center.Y < p.Center.Y - 1200f)
                    NPC.active = false;
                return;
            }
            Vector2 to = p.Center + new Vector2(NPC.ai[1] == 0 ? -320f : 320f, -230f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f + NPC.ai[1]) * 30f);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (to - NPC.Center) * 0.06f, 0.15f);
            if (++NPC.localAI[0] % 75 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(p.Center) * 9f, ModContent.ProjectileType<MallahRune>(),
                    MirageMallah.ShotDamage, 0f, Main.myPlayer);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            int b = (int)NPC.ai[0];
            if (b >= 0 && b < Main.maxNPCs && Main.npc[b].ModNPC is MirageMallah boss && NPC.ai[2] == 0f)
                MallahDraw.String(boss.hands[(int)NPC.ai[1]] + new Vector2(0f, 40f), NPC.Top);
            return true;
        }
    }

    /// <summary>
    /// Criquet possédé de la phase 3 (ai0 : boss) : yeux rouges vifs, ne peut être frappé que de près (12 blocs) ; mort, il
    /// retire un dixième de la vie du boss et un autre prend sa place. [choix] PV : 1/30 des PV max du boss ; il change de
    /// place autour du joueur toutes les 1,5 s.
    /// </summary>
    public class MallahPossessedLocust : ModNPC
    {
        public const float Reach = 12 * 16f;

        public override string Texture => "CalamityFandom/Content/NPCs/MirageMallah/MirageMallahLocust";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 2;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 20;
            NPC.lifeMax = 4000;
            NPC.damage = 0;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit45;
            NPC.DeathSound = SoundID.NPCDeath52;
            NPC.value = 0;
            NPC.scale = 1.4f;
        }

        public override void AI()
        {
            int b = (int)NPC.ai[0];
            if (b < 0 || b >= Main.maxNPCs || Main.npc[b].ModNPC is not MirageMallah { state: MirageMallah.State.Swarm })
            {
                NPC.active = false;
                return;
            }
            if (NPC.localAI[0] == 0f)
            {
                NPC.localAI[0] = 1f;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    NPC.lifeMax = NPC.life = Math.Max(1000, Main.npc[b].lifeMax / 30);
                    NPC.netUpdate = true;
                }
            }
            Player p = Main.player[Main.npc[b].target];
            if (++NPC.ai[1] % 90 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.ai[2] = Main.rand.NextFloat(MathHelper.TwoPi);
                NPC.ai[3] = Main.rand.NextFloat(200f, 460f);
                NPC.netUpdate = true;
            }
            Vector2 to = p.Center + NPC.ai[2].ToRotationVector2() * Math.Max(200f, NPC.ai[3]);
            NPC.velocity = Vector2.Lerp(NPC.velocity, (to - NPC.Center).SafeNormalize(Vector2.Zero) * Math.Min(11f, NPC.Distance(to) * 0.1f), 0.12f);
            NPC.spriteDirection = NPC.velocity.X > 0 ? 1 : -1;
            Lighting.AddLight(NPC.Center, 0.6f, 0.05f, 0.05f);
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 4)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = NPC.frame.Y == 0 ? frameHeight : 0;
            }
        }

        public override bool? CanBeHitByItem(Player player, Item item) => player.Distance(NPC.Center) <= Reach ? null : false;

        public override bool? CanBeHitByProjectile(Projectile projectile)
            => projectile.owner >= 0 && projectile.owner < Main.maxPlayers && Main.player[projectile.owner].Distance(NPC.Center) <= Reach ? null : false;

        public override void OnKill()
        {
            int b = (int)NPC.ai[0];
            if (Main.netMode != NetmodeID.MultiplayerClient && b >= 0 && b < Main.maxNPCs && Main.npc[b].ModNPC is MirageMallah boss)
                boss.LocustKilled();
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 origin = NPC.frame.Size() / 2f;
            SpriteEffects fx = NPC.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            bool near = Main.LocalPlayer.Distance(NPC.Center) <= Reach;
            spriteBatch.Draw(tex, NPC.Center - screenPos, NPC.frame, near ? Color.White : new Color(200, 170, 220), 0f, origin, NPC.scale, fx, 0f);
            // Yeux rouges vifs
            Vector2 eye = NPC.Center + new Vector2((NPC.spriteDirection > 0 ? 7f : -7f) * NPC.scale, -1f * NPC.scale);
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, eye - screenPos, new Rectangle(0, 0, 1, 1), new Color(255, 40, 40, 0), 0f, new Vector2(0.5f), 5f, SpriteEffects.None, 0f);
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, eye - screenPos, new Rectangle(0, 0, 1, 1), new Color(255, 60, 60, 0) * 0.4f, 0f, new Vector2(0.5f), 12f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Shadow Grab : le joueur saisi suit la main ; il doit appuyer 3 fois sur la direction affichée (1,25 s chacune).
    /// Raté (mauvaise touche ou temps écoulé) : jeté vers la tornade la plus proche et frappé. [choix] 3 directions, délai.
    /// </summary>
    public class MallahGrabPlayer : ModPlayer
    {
        public int Boss = -1, Side, Dir, Left, Time;
        private bool pl, pr, pu, pd;

        public static readonly string[] Names = { "Left", "Right", "Up", "Down" };

        public void Seize(int boss, int side)
        {
            if (Boss >= 0)
                return;
            Boss = boss;
            Side = side;
            Left = 3;
            Dir = Main.rand.Next(4);
            Time = 75;
            pl = pr = pu = pd = true; // pas de touche « déjà appuyée » au moment de la saisie
            SoundEngine.PlaySound(SoundID.Item71, Player.Center);
        }

        private MirageMallah Holder()
        {
            if (Boss < 0 || Boss >= Main.maxNPCs || Main.npc[Boss].ModNPC is not MirageMallah m || !Main.npc[Boss].active)
                return null;
            return m;
        }

        public override void SetControls()
        {
            if (Boss < 0 || Player.whoAmI != Main.myPlayer)
                return;
            MirageMallah m = Holder();
            if (m == null || Player.dead)
            {
                Boss = -1;
                return;
            }
            bool[] now = { Player.controlLeft, Player.controlRight, Player.controlUp, Player.controlDown };
            bool[] before = { pl, pr, pu, pd };
            (pl, pr, pu, pd) = (now[0], now[1], now[2], now[3]);
            int pressed = -1;
            for (int i = 0; i < 4; i++)
                if (now[i] && !before[i])
                    pressed = i;
            if (pressed == Dir)
            {
                SoundEngine.PlaySound(SoundID.MenuTick, Player.Center);
                if (--Left <= 0)
                {
                    Boss = -1;
                    Player.immune = true;
                    Player.immuneTime = 60;
                    Player.velocity = new Vector2(0f, -8f);
                    return;
                }
                Dir = Main.rand.Next(4);
                Time = 75;
            }
            else if (pressed >= 0 || --Time <= 0)
                Throw(m);
            Player.controlLeft = Player.controlRight = Player.controlUp = Player.controlDown = false;
            Player.controlJump = Player.controlUseItem = Player.controlUseTile = Player.controlHook = Player.controlMount = false;
        }

        private void Throw(MirageMallah m)
        {
            Boss = -1;
            float border = Player.Center.X < m.arena.X ? m.arena.X - MirageMallah.ArenaHalf : m.arena.X + MirageMallah.ArenaHalf;
            Player.velocity = new Vector2(Math.Sign(border - Player.Center.X) * 30f, -6f);
            Player.Hurt(PlayerDeathReason.ByNPC(m.NPC.whoAmI), MirageMallah.FistDamage, Math.Sign(border - Player.Center.X));
        }

        public override void PostUpdate()
        {
            if (Boss < 0 || Holder() is not MirageMallah m)
                return;
            Player.Center = m.hands[Side] + new Vector2(0f, 20f);
            Player.velocity = Vector2.Zero;
            Player.fallStart = (int)(Player.position.Y / 16f);
        }

        public override void UpdateDead() => Boss = -1;

        /// <summary>Direction à presser, au-dessus du joueur local (dessinée par le boss).</summary>
        public static void DrawPrompt()
        {
            var g = Main.LocalPlayer.GetModPlayer<MallahGrabPlayer>();
            if (g.Boss < 0)
                return;
            string text = Language.GetTextValue("Mods.CalamityFandom.NPCs.MirageMallah.Grab." + Names[g.Dir], g.Left);
            Vector2 size = FontAssets.MouseText.Value.MeasureString(text);
            Vector2 at = Main.LocalPlayer.Top - Main.screenPosition + new Vector2(-size.X / 2f, -50f);
            Utils.DrawBorderString(Main.spriteBatch, text, at, Color.Lerp(Color.Gold, Color.Red, 1f - g.Time / 75f), 1f);
        }
    }
}
