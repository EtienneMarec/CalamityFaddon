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
using Terraria.UI;

namespace CalamityFandom.Common.Taming.Chess
{
    /// <summary>
    /// Chess session of the Holographic Chessboard: 3 solved puzzles tame the boss ("Beat the Brain of Cthulhu at
    /// chess using the Holographic Chessboard", "Defeat Hypnos at chess"). [choix] A wrong move loses the
    /// puzzle (another one is drawn, not counted); without a boss, the session is practice.
    /// </summary>
    public class ChessSession
    {
        /// <summary>Puzzles to solve according to the page ("3": validated choice); Calamity++: the Brain's goal (5).</summary>
        public const int DefaultNeeded = 3;
        public readonly int Needed;

        /// <summary>Boss to tame (key of the Taming page), or null in practice.</summary>
        public readonly string Boss;
        private readonly bool mateInTwo;
        /// <summary>[validé 31/10] Calamity++: the last puzzles against the boss are mates in two.</summary>
        public bool MateInTwo => mateInTwo || Boss != null && Solved >= Needed - TamingSystem.ChessMateInTwo;
        public int Solved;
        public ChessPosition Position;
        /// <summary>The player's side in the current puzzle (1 White, -1 Black).</summary>
        public int Player;
        /// <summary>0: the player's first move; 1: opponent's reply pending; 2: mating move.</summary>
        public int Phase;
        public int Selected = -1;
        public int ReplyTimer;
        /// <summary>Winning move shown after a mistake.</summary>
        public ChessMove? Hint;
        public string Status = "";
        public Color StatusColor = Color.White;
        private readonly HashSet<int> used = new();
        private int nextTimer;

        public ChessSession(string boss, bool mateInTwo)
        {
            Boss = boss;
            this.mateInTwo = mateInTwo;
            Needed = boss != null && TamingSystem.Get(boss) is { } e ? (int)e.Goal : DefaultNeeded;
            Next();
        }

        private List<ChessPuzzles.Puzzle> Pool => MateInTwo ? ChessPuzzles.Mate2 : ChessPuzzles.Mate1;

        private void Next()
        {
            var puzzle = Pool[ChessPuzzles.Pick(Pool, used)];
            Position = ChessPosition.FromFen(puzzle.Fen);
            Player = Position.Side;
            Phase = 0;
            Selected = -1;
            Hint = null;
        }

        public bool Waiting => nextTimer > 0 || ReplyTimer > 0;

        /// <summary>The player moves from <paramref name="from"/> to <paramref name="to"/> (promotion to queen).</summary>
        public void Play(int from, int to)
        {
            ChessMove? found = null;
            foreach (var m in Position.LegalMoves())
                if (m.From == from && m.To == to && (m.Promotion == 0 || m.Promotion == ChessPosition.Queen))
                    found = m;
            if (found is not ChessMove move)
                return;
            // An immediate mate also solves a mate-in-two puzzle
            bool mates = Position.Play(move).IsCheckmate();
            bool good = mates || MateInTwo && Phase == 0 && Position.ForcesMateInTwo(move);
            var start = Position;
            Position = Position.Play(move);
            Selected = -1;
            SoundEngine.PlaySound(SoundID.MenuTick);
            if (!good)
            {
                // [validé 31/10] Calamity++: a wrong move loses an already solved puzzle
                if (Boss != null && TamingSystem.ChessMissPenalty > 0 && Solved > 0)
                {
                    int lost = System.Math.Min(Solved, TamingSystem.ChessMissPenalty);
                    Solved -= lost;
                    TamingSystem.Report(Boss, -lost);
                }
                // Feedback of 08/12: the position goes back to before the move and a winning move is highlighted in green (3 s)
                var answers = MateInTwo && Phase == 0 ? start.MatesInTwo() : start.MatesInOne();
                Position = start;
                Hint = answers.Count > 0 ? answers[0] : null;
                Say("Failed", Color.OrangeRed);
                nextTimer = 180;
                return;
            }
            if (MateInTwo && Phase == 0 && !mates)
            {
                Phase = 1;
                ReplyTimer = 40;
                return;
            }
            Solved++;
            if (Boss != null)
                TamingSystem.Report(Boss, 1f);
            SoundEngine.PlaySound(SoundID.Item4);
            Say(Solved >= Needed ? "Won" : "Solved", Color.LightGreen, Solved, Needed);
            nextTimer = 90;
        }

        private void Say(string key, Color color, params object[] args)
        {
            Status = Language.GetTextValue("Mods.CalamityFandom.Taming.Chess." + key, args);
            StatusColor = color;
        }

        /// <summary>Returns false when the session is over.</summary>
        public bool Update()
        {
            if (ReplyTimer > 0 && --ReplyTimer == 0)
            {
                var replies = Position.LegalMoves();
                Position = Position.Play(replies[Main.rand.Next(replies.Count)]);
                Phase = 2;
                SoundEngine.PlaySound(SoundID.MenuTick);
            }
            if (nextTimer > 0 && --nextTimer == 0)
            {
                if (Solved >= Needed && Boss != null)
                    return false;
                Status = "";
                Next();
            }
            return true;
        }
    }

    /// <summary>Chessboard shown in the middle of the screen.</summary>
    public class ChessBoardElement : UIElement
    {
        public const int Square = 44;
        private const int Header = 54, Footer = 30;

        public ChessBoardElement()
        {
            Width.Set(Square * 8 + 20, 0f);
            Height.Set(Square * 8 + Header + Footer, 0f);
            HAlign = VAlign = 0.5f;
        }

        private static ChessSession Session => ChessUISystem.Session;

        private Vector2 BoardOrigin => GetDimensions().Position() + new Vector2(10, Header);

        /// <summary>Square under the mouse (board seen from the player's side), or -1.</summary>
        private int SquareAt(Vector2 mouse)
        {
            Vector2 local = mouse - BoardOrigin;
            if (local.X < 0 || local.Y < 0 || local.X >= Square * 8 || local.Y >= Square * 8)
                return -1;
            int col = (int)(local.X / Square), row = (int)(local.Y / Square);
            return Session.Player > 0 ? (7 - row) * 8 + col : row * 8 + (7 - col);
        }

        private Vector2 ScreenOf(int sq)
        {
            int file = ChessPosition.File(sq), rank = ChessPosition.Rank(sq);
            int col = Session.Player > 0 ? file : 7 - file, row = Session.Player > 0 ? 7 - rank : rank;
            return BoardOrigin + new Vector2(col * Square, row * Square);
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            var s = Session;
            if (s == null || s.Waiting || s.Position.Side != s.Player)
                return;
            int sq = SquareAt(evt.MousePosition);
            if (sq < 0)
                return;
            if (s.Position.Board[sq] * s.Player > 0)
                s.Selected = sq;
            else if (s.Selected >= 0)
                s.Play(s.Selected, sq);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (IsMouseHovering)
                Main.LocalPlayer.mouseInterface = true;
        }

        protected override void DrawSelf(SpriteBatch sb)
        {
            var s = Session;
            if (s == null)
                return;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle panel = GetDimensions().ToRectangle();
            sb.Draw(pixel, panel, PanelColor);
            // Green frame like the item's sprite, lighter top edge
            Vector2 origin = BoardOrigin;
            var frame = new Rectangle((int)origin.X - 4, (int)origin.Y - 4, Square * 8 + 8, Square * 8 + 8);
            sb.Draw(pixel, frame, FrameColor);
            sb.Draw(pixel, new Rectangle(frame.X, frame.Y, frame.Width, 4), EdgeColor);

            string title = s.Boss != null
                ? Language.GetTextValue("Mods.CalamityFandom.Taming.Chess.Title", s.Boss, s.Solved, s.Needed)
                : Language.GetTextValue("Mods.CalamityFandom.Taming.Chess.Practice");
            Utils.DrawBorderString(sb, title, panel.TopLeft() + new Vector2(10, 6), EdgeColor);
            string side = Language.GetTextValue("Mods.CalamityFandom.Taming.Chess." + (s.Player > 0 ? "White" : "Black"));
            string goal = Language.GetTextValue("Mods.CalamityFandom.Taming.Chess." + (s.MateInTwo ? "MateIn2" : "MateIn1"), side);
            Utils.DrawBorderString(sb, goal, panel.TopLeft() + new Vector2(10, 28), Color.White, 0.9f);

            var legalTargets = new HashSet<int>();
            if (s.Selected >= 0)
                foreach (var m in s.Position.LegalMoves())
                    if (m.From == s.Selected)
                        legalTargets.Add(m.To);
            int hovered = SquareAt(Main.MouseScreen);
            for (int sq = 0; sq < 64; sq++)
            {
                Vector2 pos = ScreenOf(sq);
                var rect = new Rectangle((int)pos.X, (int)pos.Y, Square, Square);
                bool light = (ChessPosition.File(sq) + ChessPosition.Rank(sq)) % 2 == 1;
                Color color = light ? LightSquare : DarkSquare;
                if (s.Hint is ChessMove hint && (sq == hint.From || sq == hint.To))
                    color = new Color(255, 220, 90, 230);
                else if (sq == s.Selected)
                    color = new Color(EdgeColor.R, EdgeColor.G, EdgeColor.B, 200);
                else if (sq == hovered)
                    color = Color.Lerp(color, Color.White, 0.25f);
                sb.Draw(pixel, rect, color);
                if (legalTargets.Contains(sq))
                    sb.Draw(pixel, new Rectangle(rect.X + Square / 2 - 5, rect.Y + Square / 2 - 5, 10, 10), new Color(EdgeColor.R, EdgeColor.G, EdgeColor.B, 220));
                DrawPiece(sb, s.Position.Board[sq], rect);
            }
            if (s.Status.Length > 0)
                Utils.DrawBorderString(sb, s.Status, new Vector2(panel.X + 10, panel.Bottom - Footer + 4), s.StatusColor);
            else
                Utils.DrawBorderString(sb, Language.GetTextValue("Mods.CalamityFandom.Taming.Chess.Close"),
                    new Vector2(panel.X + 10, panel.Bottom - Footer + 4), Color.Gray, 0.8f);
        }

        /// <summary>
        /// The user's pieces (14/12): slimes, blue for "white" and pink for "black" ([choix] pink
        /// for the opponents' side, like the Brain of Cthulhu), Assets/Chess/&lt;Piece&gt;_B|P.png, centered in
        /// the square at their own size (28 to 32 px wide, 30 to 36 high).
        /// </summary>
        private static readonly string[] PieceNames = { "Pawn", "Knight", "Bishop", "Rook", "Queen", "King" };

        private static void DrawPiece(SpriteBatch sb, int piece, Rectangle rect)
        {
            if (piece == 0)
                return;
            string path = "CalamityFandom/Assets/Chess/" + PieceNames[System.Math.Abs(piece) - 1] + (piece > 0 ? "_B" : "_P");
            Texture2D tex = ModContent.Request<Texture2D>(path, ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            Vector2 at = rect.Center.ToVector2() - tex.Size() / 2f;
            sb.Draw(tex, new Vector2((int)at.X, (int)at.Y), Color.White);
        }

        /// <summary>[validé 14/12] Colors of the item's sprite (made by the user): dark green and black squares, green
        /// frame, light edge; slightly transparent (hologram).</summary>
        private static readonly Color LightSquare = new(27, 74, 19, 220), DarkSquare = new(0, 0, 0, 220),
            FrameColor = new(28, 119, 33, 235), EdgeColor = new(122, 248, 92), PanelColor = new(4, 14, 4, 230);
    }

    /// <summary>Opens and closes the chessboard; tells the server the player is playing (the boss waits for the game to end).</summary>
    [Autoload(Side = ModSide.Client)]
    public class ChessUISystem : ModSystem
    {
        public static ChessSession Session { get; private set; }
        private static UserInterface ui;
        private static UIState state;

        public override void Load()
        {
            ui = new UserInterface();
            state = new UIState();
            state.Append(new ChessBoardElement());
        }

        public override void Unload()
        {
            ui = null;
            state = null;
            Session = null;
        }

        /// <summary>
        /// Opens the board: ChessScene's staging plays first (against <paramref name="opponent"/>, or an
        /// empty chair), and the board opens afterwards.
        /// </summary>
        public static void Open(string boss, bool mateInTwo, NPC opponent)
        {
            Session = new ChessSession(boss, mateInTwo);
            ui.SetState(state);
            ChessScene.Begin(opponent);
        }

        public static void Close()
        {
            if (Session != null)
                TamingSystem.ReportChess(false);
            Session = null;
            ui?.SetState(null);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (Session == null)
                return;
            if (Main.LocalPlayer.dead || Main.keyState.IsKeyDown(Keys.Escape))
            {
                Close();
                return;
            }
            // The board opens after the staging
            if (!ChessScene.IntroDone(Main.LocalPlayer))
                return;
            if (!Session.Update())
            {
                Close();
                return;
            }
            ui.Update(gameTime);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0 || Session == null || !ChessScene.IntroDone(Main.LocalPlayer))
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Holographic Chessboard", () =>
            {
                ui.Draw(Main.spriteBatch, new GameTime());
                return true;
            }, InterfaceScaleType.UI));
        }

        public override void OnWorldUnload() => Session = null;
    }
}
