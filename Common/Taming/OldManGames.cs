using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;

namespace CalamityFandom.Common.Taming
{
    /// <summary>What the player does during an Old Man minigame (click, mouse in interface coordinates, key 1 to 4).</summary>
    public struct OldManInput
    {
        public bool Click;
        public Vector2 Mouse;
        /// <summary>1 to 4 (keys 1-4 or arrows), 0 otherwise.</summary>
        public int Key;
        public bool Space;
    }

    /// <summary>
    /// Old Man minigame (Skeletron's Taming). [validé 31/10] Calamity++: three different minigames, with 30 s of
    /// fighting Skeletron between each (arm wrestling, shell game, Simon); the world is frozen during each game.
    /// </summary>
    public abstract class OldManGame
    {
        /// <summary>1 won, -1 lost, 0 in progress.</summary>
        public abstract int Result { get; }
        public abstract string Title { get; }
        public abstract string Help { get; }
        public abstract void Update(OldManInput input);
        public abstract void Draw(SpriteBatch sb, Rectangle panel);

        protected static string Text(string key, params object[] args) =>
            Language.GetTextValue("Mods.CalamityFandom.Taming.OldManGames." + key, args);

        public static OldManGame Create(int kind) => kind switch
        {
            1 => new ShellGame(),
            2 => new SimonGame(),
            _ => new WrestleSession(),
        };
    }

    /// <summary>
    /// Shell game: the Old Man shows the key under one of three skulls, shuffles them (10 swaps, faster and faster), then
    /// the right skull must be clicked (or 1, 2, 3). [choix] A single try.
    /// </summary>
    public class ShellGame : OldManGame
    {
        private const int ShowTicks = 90, Swaps = 10, RevealTicks = 75;
        private enum Phase { Show, Shuffle, Choose, Reveal }

        private Phase phase = Phase.Show;
        private int timer, swapsDone, swapDuration = 26, swapA, swapB, picked = -1;
        /// <summary>Skull placed on each slot; the key is under skull 0.</summary>
        private readonly int[] slotCup = { 0, 1, 2 };
        private bool won;

        public ShellGame()
        {
            // The key starts under a random slot
            int start = Main.rand.Next(3);
            (slotCup[0], slotCup[start]) = (slotCup[start], slotCup[0]);
        }

        public override int Result => phase == Phase.Reveal && timer >= RevealTicks ? (won ? 1 : -1) : 0;
        public override string Title => Text("ShellTitle");
        public override string Help => Text(phase == Phase.Choose ? "ShellChoose" : "ShellWatch");

        private static Vector2 SlotCenter(Rectangle panel, int slot) =>
            new Vector2(panel.X + panel.Width * (slot + 1) / 4f, panel.Y + 100f);

        public override void Update(OldManInput input)
        {
            timer++;
            switch (phase)
            {
                case Phase.Show:
                    if (timer >= ShowTicks)
                        NextSwap();
                    break;
                case Phase.Shuffle:
                    if (timer >= swapDuration)
                    {
                        (slotCup[swapA], slotCup[swapB]) = (slotCup[swapB], slotCup[swapA]);
                        if (++swapsDone >= Swaps)
                        {
                            phase = Phase.Choose;
                            timer = 0;
                        }
                        else
                            NextSwap();
                    }
                    break;
                case Phase.Choose:
                    int choice = input.Key is >= 1 and <= 3 ? input.Key - 1 : -1;
                    if (choice < 0 && input.Click)
                    {
                        Rectangle panel = WrestleUISystem.Panel;
                        for (int slot = 0; slot < 3; slot++)
                            if (Vector2.Distance(input.Mouse, SlotCenter(panel, slot)) < 34f)
                                choice = slot;
                    }
                    if (choice >= 0)
                    {
                        picked = choice;
                        won = slotCup[choice] == 0;
                        phase = Phase.Reveal;
                        timer = 0;
                        SoundEngine.PlaySound(won ? SoundID.Item4 : SoundID.NPCHit2);
                    }
                    break;
            }
        }

        private void NextSwap()
        {
            phase = Phase.Shuffle;
            timer = 0;
            swapA = Main.rand.Next(3);
            swapB = (swapA + 1 + Main.rand.Next(2)) % 3;
            swapDuration = Math.Max(10, 26 - swapsDone * 2);
            SoundEngine.PlaySound(SoundID.MenuTick);
        }

        public override void Draw(SpriteBatch sb, Rectangle panel)
        {
            Main.instance.LoadItem(ItemID.Skull);
            Main.instance.LoadItem(ItemID.GoldenKey);
            Texture2D skull = TextureAssets.Item[ItemID.Skull].Value, key = TextureAssets.Item[ItemID.GoldenKey].Value;
            for (int slot = 0; slot < 3; slot++)
            {
                Vector2 pos = SlotCenter(panel, slot);
                // During a swap, the two skulls slide towards each other in an arc (one above, the other below)
                if (phase == Phase.Shuffle && (slot == swapA || slot == swapB))
                {
                    int other = slot == swapA ? swapB : swapA;
                    float t = MathHelper.Clamp(timer / (float)swapDuration, 0f, 1f);
                    Vector2 target = SlotCenter(panel, other);
                    pos = Vector2.Lerp(pos, target, t) + new Vector2(0f, (slot == swapA ? -1 : 1) * 22f * MathF.Sin(t * MathHelper.Pi));
                }
                bool lifted = phase == Phase.Show || phase == Phase.Reveal && (slot == picked || slotCup[slot] == 0);
                if (lifted && slotCup[slot] == 0)
                    sb.Draw(key, pos + new Vector2(0f, 14f), null, Color.White, 0f, key.Size() / 2f, 1.5f, SpriteEffects.None, 0f);
                Color tint = phase == Phase.Reveal && slot == picked ? (won ? Color.LightGreen : Color.OrangeRed) : Color.White;
                sb.Draw(skull, pos - new Vector2(0f, lifted ? 26f : 0f), null, tint, 0f, skull.Size() / 2f, 2f, SpriteEffects.None, 0f);
                if (phase == Phase.Choose)
                    Utils.DrawBorderString(sb, (slot + 1).ToString(), pos + new Vector2(-4f, 30f), Color.Gray, 0.8f);
            }
            if (phase == Phase.Reveal)
                Utils.DrawBorderString(sb, Text(won ? "ShellWon" : "ShellLost"), new Vector2(panel.X + 10, panel.Y + 30),
                    won ? Color.LightGreen : Color.OrangeRed);
        }
    }

    /// <summary>
    /// Simon: four colored tiles light up in an order (6 times), then it must be repeated by clicking the tiles
    /// (or 1 to 4, or the left, up, down, right arrows). One mistake and it is lost. [choix] 6 elements, 0.5 s each.
    /// </summary>
    public class SimonGame : OldManGame
    {
        private const int Length = 6, LitTicks = 30, GapTicks = 12, EndTicks = 75;
        private static readonly Color[] Colors = { new(220, 60, 60), new(70, 130, 230), new(80, 190, 90), new(230, 200, 60) };

        private readonly int[] sequence = new int[Length];
        /// <summary>[validé 08/12] 1.5 s before the first element (the sequence started as soon as the window opened).</summary>
        private const int StartDelay = 90;
        private int shown, entered, timer = -StartDelay, flashPad = -1, flashTimer;
        private bool showing = true, ended, won;

        public SimonGame()
        {
            for (int i = 0; i < Length; i++)
                sequence[i] = Main.rand.Next(4);
        }

        public override int Result => ended && timer >= EndTicks ? (won ? 1 : -1) : 0;
        public override string Title => Text("SimonTitle");
        public override string Help => Text(showing ? "SimonWatch" : "SimonRepeat", entered, Length);

        private static Rectangle Pad(Rectangle panel, int i) =>
            new Rectangle(panel.X + 40 + i * ((panel.Width - 80) / 4), panel.Y + 60, (panel.Width - 80) / 4 - 12, 60);

        public override void Update(OldManInput input)
        {
            timer++;
            if (flashTimer > 0 && --flashTimer == 0)
                flashPad = -1;
            if (ended)
                return;
            if (showing)
            {
                // Each element: lit LitTicks, then off GapTicks
                if (timer == 1)
                    Light(sequence[shown], LitTicks);
                if (timer >= LitTicks + GapTicks)
                {
                    timer = 0;
                    if (++shown >= Length)
                        showing = false;
                }
                return;
            }
            int pad = input.Key is >= 1 and <= 4 ? input.Key - 1 : -1;
            if (pad < 0 && input.Click)
                for (int i = 0; i < 4; i++)
                    if (Pad(WrestleUISystem.Panel, i).Contains(input.Mouse.ToPoint()))
                        pad = i;
            if (pad < 0)
                return;
            Light(pad, 12);
            if (pad != sequence[entered])
                End(false);
            else if (++entered >= Length)
                End(true);
        }

        private void Light(int pad, int ticks)
        {
            flashPad = pad;
            flashTimer = ticks;
            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.4f + pad * 0.25f, Volume = 0.6f });
        }

        private void End(bool success)
        {
            ended = true;
            won = success;
            timer = 0;
            SoundEngine.PlaySound(success ? SoundID.Item4 : SoundID.NPCHit2);
        }

        public override void Draw(SpriteBatch sb, Rectangle panel)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            for (int i = 0; i < 4; i++)
            {
                Rectangle r = Pad(panel, i);
                Color c = Colors[i] * (flashPad == i ? 1f : 0.35f);
                sb.Draw(pixel, r, c);
                Utils.DrawBorderString(sb, (i + 1).ToString(), new Vector2(r.Center.X - 4, r.Bottom + 2), Color.Gray, 0.8f);
            }
            if (ended)
                Utils.DrawBorderString(sb, Text(won ? "SimonWon" : "SimonLost"), new Vector2(panel.X + 10, panel.Y + 30),
                    won ? Color.LightGreen : Color.OrangeRed);
        }
    }
}
