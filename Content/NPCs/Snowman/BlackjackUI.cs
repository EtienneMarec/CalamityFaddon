using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityFandom.Content.NPCs.Snowman
{
    /// <summary>
    /// Wiki : Snowman.txt (Black Jack) — on mise jusqu'à 999 Chips ; gagner double la mise, perdre la fait perdre. Le joueur a
    /// les cartes bleues, le Snowman les rouges : « Hit » (une carte de plus) ou « Stand ». Quand les deux s'arrêtent, les
    /// cartes sont montrées : 22 gagne ; sinon le plus haut gagne ; au-dessus de 22, on saute et l'autre gagne ; égalité ou
    /// deux sauts : le Snowman gagne. 4 cartes de chaque valeur, 5 cartes en main au plus : tirer une 6e fait sauter.
    /// Images : table et cartes du wiki (« Blackjack UI », « Cards » : As 1 ou 11, figures 10).
    /// [choix] Deux cartes chacun au départ, celles du Snowman cachées jusqu'à la fin ; il tire tant qu'il a moins de 18 ;
    /// sa réplique s'affiche sur la table ; la table se ferme si on s'éloigne.
    /// </summary>
    public class BlackjackUI : ModSystem
    {
        private enum Phase { Closed, Betting, Playing, Reveal }

        private static Phase phase = Phase.Closed;
        private static int snowman = -1, bet = 10;
        private static readonly List<int> hand = new(), dealer = new();
        private static List<int> deck = new();
        private static bool playerBust;
        private static string line = "";
        private static Asset<Texture2D> table, cards;

        private const int TableW = 340, TableH = 312, CardW = 44, CardH = 64;
        private static readonly int[] SlotX = { 40, 94, 148, 202, 256 };
        private const int TopY = 14, BottomY = 232;

        public override void Load()
        {
            if (Main.dedServ)
                return;
            table = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/Snowman/BlackjackTable");
            cards = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/Snowman/BlackjackCards");
        }

        public override void Unload()
        {
            table = null;
            cards = null;
        }

        private static string Text(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.Blackjack." + key, args);

        public static void Open(int npc)
        {
            snowman = npc;
            phase = Phase.Betting;
            hand.Clear();
            dealer.Clear();
            line = Snowman.Line("Any0", Main.npc[npc].GivenName);
            Main.LocalPlayer.SetTalkNPC(-1);
            Main.npcChatText = "";
            Main.playerInventory = false;
        }

        private static void Close()
        {
            phase = Phase.Closed;
            snowman = -1;
        }

        public static int ChipCount(Player p)
        {
            int type = ModContent.ItemType<Chip>(), n = 0;
            foreach (Item i in p.inventory)
                if (i.type == type)
                    n += i.stack;
            return n;
        }

        private static void TakeChips(Player p, int amount)
        {
            int type = ModContent.ItemType<Chip>();
            foreach (Item i in p.inventory)
            {
                if (amount <= 0)
                    break;
                if (i.type != type)
                    continue;
                int take = Math.Min(i.stack, amount);
                i.stack -= take;
                amount -= take;
                if (i.stack <= 0)
                    i.TurnToAir();
            }
        }

        /// <summary>Valeur d'une main : figures 10, As 1 ou 11 (le meilleur sans dépasser 22).</summary>
        public static int Value(IReadOnlyList<int> cardsInHand)
        {
            int total = 0, aces = 0;
            foreach (int r in cardsInHand)
            {
                total += Math.Min(r, 10);
                if (r == 1)
                    aces++;
            }
            while (aces-- > 0 && total + 10 <= 22)
                total += 10;
            return total;
        }

        /// <summary>Le joueur gagne-t-il ? (règles de la page ; égalité et double saut : le Snowman)</summary>
        public static bool PlayerWins(int player, int house, bool bust)
        {
            bool pb = bust || player > 22, hb = house > 22;
            if (pb)
                return false;
            if (hb)
                return true;
            if (house == 22)
                return false;
            if (player == 22)
                return true;
            return player > house;
        }

        private static int Draw()
        {
            if (deck.Count == 0)
                Shuffle();
            int card = deck[^1];
            deck.RemoveAt(deck.Count - 1);
            return card;
        }

        private static void Shuffle()
        {
            deck = new List<int>();
            for (int r = 1; r <= 13; r++)
                for (int k = 0; k < 4; k++)
                    deck.Add(r);
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = Main.rand.Next(i + 1);
                (deck[i], deck[j]) = (deck[j], deck[i]);
            }
        }

        private static void Deal(Player p)
        {
            if (ChipCount(p) <= 0)
            {
                line = Snowman.Line("NoChips" + Main.rand.Next(4));
                return;
            }
            bet = Math.Clamp(bet, 1, Math.Min(999, ChipCount(p)));
            TakeChips(p, bet);
            Shuffle();
            hand.Clear();
            dealer.Clear();
            playerBust = false;
            hand.Add(Draw());
            hand.Add(Draw());
            dealer.Add(Draw());
            dealer.Add(Draw());
            phase = Phase.Playing;
            line = "";
            SoundEngine.PlaySound(SoundID.Grab);
        }

        private static void Hit()
        {
            SoundEngine.PlaySound(SoundID.Grab);
            if (hand.Count >= 5)
            {
                playerBust = true;
                Stand();
                return;
            }
            hand.Add(Draw());
            if (Value(hand) > 22)
                Stand();
        }

        private static void Stand()
        {
            while (Value(dealer) < 18 && dealer.Count < 5)
                dealer.Add(Draw());
            Player p = Main.LocalPlayer;
            var stats = p.GetModPlayer<BlackjackPlayer>();
            bool win = PlayerWins(Value(hand), Value(dealer), playerBust);
            if (win)
            {
                stats.Wins++;
                p.QuickSpawnItem(p.GetSource_FromThis(), ModContent.ItemType<Chip>(), bet * 2);
                SoundEngine.PlaySound(SoundID.CoinPickup);
                if (!SnowmanSystem.Beaten)
                {
                    SnowmanSystem.SetBeaten();
                    line = Snowman.Line("FirstLoss");
                }
                else
                    line = Snowman.Line("Payout" + Main.rand.Next(5));
            }
            else
            {
                stats.Losses++;
                line = Snowman.Line("Won" + Main.rand.Next(5));
            }
            phase = Phase.Reveal;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (phase == Phase.Closed)
                return;
            Player p = Main.LocalPlayer;
            if (snowman < 0 || !Main.npc[snowman].active || Main.npc[snowman].type != ModContent.NPCType<Snowman>() || p.dead
                || p.Distance(Main.npc[snowman].Center) > 400f || Main.playerInventory || p.talkNPC >= 0)
                Close();
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Black Jack", () =>
            {
                if (phase != Phase.Closed && table != null)
                    DrawTable(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.UI));
        }

        private static void DrawCard(SpriteBatch sb, Vector2 pos, int rank, bool red, bool faceUp)
        {
            int index = faceUp ? rank : 0;
            int col = index % 7, row = index / 7 + (red ? 0 : 2);
            int y = row switch { 0 => 0, 1 => 66, 2 => 142, _ => 208 };
            sb.Draw(cards.Value, pos, new Rectangle(col * 46, y, CardW, CardH), Color.White);
        }

        private static bool Button(SpriteBatch sb, Rectangle r, string label)
        {
            bool hover = r.Contains(Main.MouseScreen.ToPoint());
            sb.Draw(TextureAssets.MagicPixel.Value, r, hover ? new Color(120, 90, 140) : new Color(70, 50, 85));
            Vector2 size = FontAssets.MouseText.Value.MeasureString(label);
            Utils.DrawBorderString(sb, label, r.Center.ToVector2() - size / 2f + new Vector2(0f, 4f), Color.White);
            if (hover)
            {
                Main.LocalPlayer.mouseInterface = true;
                if (Main.mouseLeft && Main.mouseLeftRelease)
                {
                    Main.mouseLeftRelease = false;
                    SoundEngine.PlaySound(SoundID.MenuTick);
                    return true;
                }
            }
            return false;
        }

        private static void DrawTable(SpriteBatch sb)
        {
            Player p = Main.LocalPlayer;
            Vector2 origin = new((Main.screenWidth - TableW) / 2f, (Main.screenHeight - TableH) / 2f - 40f);
            var area = new Rectangle((int)origin.X, (int)origin.Y, TableW, TableH + 70);
            if (area.Contains(Main.MouseScreen.ToPoint()))
                p.mouseInterface = true;
            sb.Draw(table.Value, origin, Color.White);
            bool reveal = phase == Phase.Reveal;
            for (int i = 0; i < dealer.Count && i < 5; i++)
                DrawCard(sb, origin + new Vector2(SlotX[i], TopY), dealer[i], true, reveal);
            for (int i = 0; i < hand.Count && i < 5; i++)
                DrawCard(sb, origin + new Vector2(SlotX[i], BottomY), hand[i], false, true);

            // Mise et totaux
            string chips = Text("Chips", ChipCount(p), bet);
            Utils.DrawBorderString(sb, chips, origin + new Vector2(TableW / 2f, 196f), Color.Gold, 0.9f, 0.5f);
            if (hand.Count > 0)
                Utils.DrawBorderString(sb, Text("Total", playerBust ? "X" : Value(hand).ToString()), origin + new Vector2(TableW / 2f, 214f), new Color(130, 180, 255), 0.85f, 0.5f);
            if (reveal)
                Utils.DrawBorderString(sb, Text("Total", Value(dealer)), origin + new Vector2(TableW / 2f, 84f), new Color(255, 130, 130), 0.85f, 0.5f);
            if (!string.IsNullOrEmpty(line))
            {
                string wrapped = string.Join("\n", Utils.WordwrapString(line, FontAssets.MouseText.Value, 300, 4, out _).Where(s => !string.IsNullOrEmpty(s)));
                Utils.DrawBorderString(sb, wrapped, origin + new Vector2(TableW / 2f, 104f), Color.White, 0.8f, 0.5f);
            }

            // Boutons sous la table
            int y = (int)origin.Y + TableH + 8;
            int x = (int)origin.X;
            switch (phase)
            {
                case Phase.Betting:
                case Phase.Reveal:
                {
                    int[] steps = { -100, -10, -1, 1, 10, 100 };
                    for (int i = 0; i < steps.Length; i++)
                        if (Button(sb, new Rectangle(x + i * 57, y, 52, 26), (steps[i] > 0 ? "+" : "") + steps[i]))
                        {
                            bet = Math.Clamp(bet + steps[i], 1, 999);
                            phase = Phase.Betting;
                        }
                    if (Button(sb, new Rectangle(x, y + 32, 165, 28), Text("Deal")))
                        Deal(p);
                    if (Button(sb, new Rectangle(x + 175, y + 32, 165, 28), Text("Leave")))
                        Close();
                    break;
                }
                case Phase.Playing:
                    if (Button(sb, new Rectangle(x, y, 165, 30), Text("Hit")))
                        Hit();
                    if (Button(sb, new Rectangle(x + 175, y, 165, 30), Text("Stand")))
                        Stand();
                    break;
            }
        }
    }
}
