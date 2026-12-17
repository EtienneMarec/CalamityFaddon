using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// Skeletron (Taming page: "Arm Wrestle the Old Man. The 'Arm Wrestle' option can be accessed by going down 3 options,
    /// permanently revealing it"). [choix] The "Arm Wrestle" button appears after 3 conversations with the Old Man, for
    /// good (per character). Winning the arm wrestle spawns Skeletron, tamed at once (like the
    /// curse, but without a fight: dungeon open, Clothier).
    /// </summary>
    public class OldManWrestle : GlobalNPC
    {
        public const string Key = "Skeletron";
        public const int TalksToReveal = 3;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.OldMan;

        private static bool Available()
        {
            var e = TamingSystem.Get(Key);
            return e != null && !TamingSystem.Untamable.Contains(Key) && TamingSystem.FindMain(e) == null
                && Main.LocalPlayer.GetModPlayer<WrestlePlayer>().Talks >= TalksToReveal;
        }

        /// <summary>The Old Man's second button (TamingChatButtons).</summary>
        public static string SecondButton() => Available() ? Language.GetTextValue("Mods.CalamityFandom.Taming.Wrestle.Button") : null;

        public override void GetChat(NPC npc, ref string chat)
        {
            var player = Main.LocalPlayer.GetModPlayer<WrestlePlayer>();
            if (player.Talks < TalksToReveal && ++player.Talks == TalksToReveal && Available())
                chat = Language.GetTextValue("Mods.CalamityFandom.Taming.Wrestle.Reveal");
        }

        public override bool PreChatButtonClicked(NPC npc, bool firstButton)
        {
            if (firstButton || !Available())
                return true;
            Main.LocalPlayer.SetTalkNPC(-1);
            Main.npcChatText = "";
            WrestleUISystem.Open();
            return false;
        }
    }

    /// <summary>Conversations with the Old Man (the button is revealed at the third), kept per character.</summary>
    public class WrestlePlayer : ModPlayer
    {
        public int Talks;

        public override void SaveData(TagCompound tag) => tag["oldManTalks"] = Talks;

        public override void LoadData(TagCompound tag) => Talks = tag.GetInt("oldManTalks");
    }

    /// <summary>
    /// Arm wrestle (the user's idea, validated on 31/10): a notch moves back and forth on a bar; clicking (or
    /// Space) while it is in the zone moves the arm wrestle forward by 5, by 10 in the ×2 zone (twice as narrow,
    /// in the middle). The Old Man pulls by 1 every half second. Won at +50, lost at -50.
    /// [choix] After a hit, 1/3 s without being able to click again (otherwise clicking nonstop wins for sure); after each
    /// successful hit, the zone moves and the notch speeds up by 5% (up to ×2). [validé 31/10] A missed hit moves back
    /// by 3 ([choix] within the 3-4 asked); everything is frozen during the arm wrestle, as in chess.
    /// </summary>
    public class WrestleSession : OldManGame
    {
        public const int Goal = 50, PullTicks = 30, Hit = 5, DoubleHit = 10, Miss = 3, Cooldown = 20;

        /// <summary>Push-back by the Old Man every half second, half-width of the zone, notch speed: 1, 0.1 and
        /// 1/60 per tick; [validé 08/12] harder in Calamity++ (Balance/taming.json, "wrestle").</summary>
        public static int OldManPull => TamingSystem.WrestlePull;
        public static float ZoneHalf => TamingSystem.WrestleZone;
        public static float BaseSpeed => TamingSystem.WrestleSpeed / 60f;
        /// <summary>Maximum notch speed (×1/60 per tick): 2; [validé 08/12] Calamity++ 1.82 (2.6 × 0.7).</summary>
        public static float MaxSpeed => TamingSystem.WrestleMaxSpeed / 60f;

        public int Meter;
        public float Cursor, Speed = BaseSpeed, Zone = 0.5f;
        private int direction = 1, pullTimer, cooldown;
        public int Flash;
        public Color FlashColor;

        public override int Result => Meter >= Goal ? 1 : Meter <= -Goal ? -1 : 0;
        public override string Title => Language.GetTextValue("Mods.CalamityFandom.Taming.Wrestle.Title");
        public override string Help => Language.GetTextValue("Mods.CalamityFandom.Taming.Wrestle.Help");

        public override void Update(OldManInput input)
        {
            bool click = input.Click || input.Space;
            Cursor += Speed * direction;
            if (Cursor > 1f || Cursor < 0f)
            {
                direction = -direction;
                Cursor = Math.Clamp(Cursor, 0f, 1f);
            }
            if (++pullTimer >= PullTicks)
            {
                pullTimer = 0;
                Meter -= OldManPull;
            }
            if (Flash > 0)
                Flash--;
            if (cooldown > 0)
            {
                cooldown--;
                return;
            }
            if (!click)
                return;
            cooldown = Cooldown;
            float distance = Math.Abs(Cursor - Zone);
            int gain = distance <= ZoneHalf / 2f ? DoubleHit : distance <= ZoneHalf ? Hit : 0;
            if (gain == 0)
            {
                Meter -= Miss;
                Flash = 15;
                FlashColor = Color.Red;
                SoundEngine.PlaySound(SoundID.Tink);
                return;
            }
            Meter += gain;
            Flash = 15;
            FlashColor = gain == DoubleHit ? Color.Orange : Color.Yellow;
            SoundEngine.PlaySound(gain == DoubleHit ? SoundID.Item37 : SoundID.Item1);
            Zone = Main.rand.NextFloat(ZoneHalf, 1f - ZoneHalf);
            Speed = Math.Min(Speed * 1.05f, MaxSpeed);
        }

        public override void Draw(SpriteBatch sb, Rectangle panel)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            string key = "Mods.CalamityFandom.Taming.Wrestle.";
            // Arm wrestle: the Old Man on the left, the player on the right
            var tug = new Rectangle(panel.X + 20, panel.Y + 40, panel.Width - 40, 18);
            sb.Draw(pixel, tug, new Color(90, 70, 60));
            float ratio = (Meter + Goal) / (2f * Goal);
            sb.Draw(pixel, new Rectangle(tug.X, tug.Y, (int)(tug.Width * Math.Clamp(ratio, 0f, 1f)), tug.Height), new Color(110, 190, 90));
            sb.Draw(pixel, new Rectangle(tug.Center.X - 1, tug.Y - 3, 2, tug.Height + 6), Color.White);
            Utils.DrawBorderString(sb, Language.GetTextValue(key + "OldMan"), new Vector2(tug.X, tug.Bottom + 2), Color.LightGray, 0.75f);
            string you = Language.GetTextValue(key + "You");
            Utils.DrawBorderString(sb, you, new Vector2(tug.Right - FontAssets.MouseText.Value.MeasureString(you).X * 0.75f, tug.Bottom + 2), Color.LightGray, 0.75f);

            // Notch bar: zone (yellow), x2 zone (orange), notch (white)
            var bar = new Rectangle(panel.X + 20, panel.Y + 90, panel.Width - 40, 22);
            sb.Draw(pixel, bar, Flash > 0 ? Color.Lerp(new Color(30, 30, 30), FlashColor, Flash / 30f) : new Color(30, 30, 30));
            int zoneX = bar.X + (int)(bar.Width * (Zone - ZoneHalf)), zoneW = (int)(bar.Width * ZoneHalf * 2f);
            sb.Draw(pixel, new Rectangle(zoneX, bar.Y, zoneW, bar.Height), new Color(220, 200, 60));
            sb.Draw(pixel, new Rectangle(zoneX + zoneW / 4, bar.Y, zoneW / 2, bar.Height), new Color(240, 130, 40));
            sb.Draw(pixel, new Rectangle(bar.X + (int)(bar.Width * Cursor) - 2, bar.Y - 4, 4, bar.Height + 8), Color.White);
        }
    }

    /// <summary>
    /// Window of the Old Man minigames (arm wrestle before Skeletron; in Calamity++, shell game then Simon during the
    /// fight). The world is frozen while a game is open (TamingSystem.ReportWrestling).
    /// </summary>
    [Autoload(Side = ModSide.Client)]
    public class WrestleUISystem : ModSystem
    {
        private static OldManGame session;
        /// <summary>Game started during the fight against Skeletron (the result goes to the fight, not to the boss's spawn).</summary>
        private static bool inFight;

        /// <summary>Game in progress; opening or closing it freezes or restarts the world (TamingSystem.ReportWrestling).</summary>
        public static OldManGame Session
        {
            get => session;
            private set
            {
                if ((session == null) != (value == null))
                    TamingSystem.ReportWrestling(value != null);
                session = value;
            }
        }
        private static int endTimer;
        private static bool mouseWasDown;
        private const int PanelWidth = 440, PanelHeight = 170;

        /// <summary>Panel, in interface coordinates (centered despite the interface scale).</summary>
        public static Rectangle Panel =>
            new((int)(Main.screenWidth / Main.UIScale / 2f) - PanelWidth / 2, (int)(Main.screenHeight / Main.UIScale / 2f) - PanelHeight / 2, PanelWidth, PanelHeight);

        /// <summary>0: arm wrestle, 1: shell game, 2: Simon; <paramref name="duringFight"/>: during the fight against Skeletron.</summary>
        public static void Open(int kind = 0, bool duringFight = false)
        {
            if (Session != null)
                return;
            Session = OldManGame.Create(kind);
            inFight = duringFight;
            endTimer = 0;
            // The click that started the game ("Arm Wrestle" button) does not count as a first hit
            mouseWasDown = true;
        }

        private static void Finish(bool won)
        {
            if (inFight)
                TamingSystem.ReportOldManGame(won);
            else if (won)
                TamingSystem.ReportArmWrestleWon();
        }

        public override void OnWorldUnload()
        {
            session = null;
            Main.LocalPlayer.GetModPlayer<Chess.ChessPlayer>().Wrestling = false;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            var s = Session;
            if (s == null)
                return;
            if (Main.LocalPlayer.dead || Main.keyState.IsKeyDown(Keys.Escape))
            {
                // Giving up during the fight: counts as a loss (the game comes back 30 s later)
                if (endTimer == 0 && inFight)
                    Finish(false);
                Session = null;
                return;
            }
            Main.LocalPlayer.mouseInterface = true;
            if (endTimer > 0)
            {
                if (--endTimer == 0)
                    Session = null;
                return;
            }
            // [validé 31/10] Left click or Space: we detect the moment the button goes down ourselves (mouseLeftRelease
            // is already reset to false when the interface updates, the click did not get through)
            bool mouse = Main.mouseLeft;
            var input = new OldManInput
            {
                Click = mouse && !mouseWasDown,
                Mouse = Main.MouseScreen,
                Space = Pressed(Keys.Space),
                Key = Pressed(Keys.D1) || Pressed(Keys.Left) ? 1 : Pressed(Keys.D2) || Pressed(Keys.Up) ? 2
                    : Pressed(Keys.D3) || Pressed(Keys.Down) ? 3 : Pressed(Keys.D4) || Pressed(Keys.Right) ? 4 : 0,
            };
            mouseWasDown = mouse;
            s.Update(input);
            if (s.Result == 0)
                return;
            endTimer = 90;
            // The result stays shown for 1.5 s; the world only restarts when the window closes (feedback of 08/12:
            // the fight resumed under the window)
            if (s is WrestleSession)
                SoundEngine.PlaySound(s.Result > 0 ? SoundID.Item4 : SoundID.NPCHit2);
            Finish(s.Result > 0);
        }

        private static bool Pressed(Keys key) => Main.keyState.IsKeyDown(key) && !Main.oldKeyState.IsKeyDown(key);

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0 || Session == null)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Old Man games", () =>
            {
                Draw(Main.spriteBatch, Session);
                return true;
            }, InterfaceScaleType.UI));
        }

        private static void Draw(SpriteBatch sb, OldManGame s)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle panel = Panel;
            sb.Draw(pixel, panel, new Color(40, 25, 15, 230));
            string key = "Mods.CalamityFandom.Taming.Wrestle.";
            string title = s is WrestleSession && s.Result > 0 ? Language.GetTextValue(key + "Won")
                : s is WrestleSession && s.Result < 0 ? Language.GetTextValue(key + "Lost") : s.Title;
            Utils.DrawBorderString(sb, title, panel.TopLeft() + new Vector2(10, 6), s.Result < 0 ? Color.OrangeRed : Color.Wheat);
            s.Draw(sb, panel);
            Utils.DrawBorderString(sb, s.Help, new Vector2(panel.X + 10, panel.Bottom - 26), Color.Gray, 0.75f);
        }
    }
}
