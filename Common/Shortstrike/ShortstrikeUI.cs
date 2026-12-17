using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityFandom.Common.Shortstrike
{
    /// <summary>
    /// Shortstrike meter, drawn by the user (Assets/UI/ShortstrikeMeter.png, 50 frames of 77×34:
    /// 0-36 filling, 37-49 the swords come out when it becomes full). Displayed like Calamity's rage and adrenaline:
    /// position in % of the screen (below adrenaline by default), movable with the mouse unless Calamity
    /// locks its bars ("MeterPosLock"), text on hover. Visible while holding a shortsword ([choix]).
    /// </summary>
    public class ShortstrikeUI : ModSystem
    {
        private const int Frames = 50;
        private const int LastFillFrame = 36;
        private const int FirstFullFrame = 37;
        private const int TicksPerFullFrame = 4;
        private const float DragEpsilon = 0.05f;
        /// <summary>Drawn at 2x (pixel art scaled up like Calamity's bars; test feedback of 22/10).</summary>
        private const float Scale = 2f;

        private static Asset<Texture2D> meter;
        private static Vector2? dragOffset;
        private static int fullTimer;

        public override void Load()
        {
            if (!Main.dedServ)
                meter = ModContent.Request<Texture2D>("CalamityFandom/Assets/UI/ShortstrikeMeter");
        }

        public override void Unload() => meter = null;

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Resource Bars");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Shortstrike", Draw, InterfaceScaleType.UI));
        }

        private static bool Draw()
        {
            Player player = Main.LocalPlayer;
            var config = FandomClientConfig.Instance;
            if (player.dead || meter == null || config == null || !ShortstrikeData.IsShortsword(player.HeldItem))
            {
                dragOffset = null;
                return true;
            }
            var modPlayer = player.GetModPlayer<ShortstrikePlayer>();
            Texture2D texture = meter.Value;
            int frameHeight = texture.Height / Frames;

            // Frame: filling, then the swords come out once full (and the last one is kept); during a Shortflurry,
            // the meter empties over the attack's duration while shaking, like Calamity's rage and adrenaline
            int frame;
            Vector2 shake = Vector2.Zero;
            if (modPlayer.FlurryActive)
            {
                fullTimer = 0;
                frame = (int)Math.Round(modPlayer.FlurryRemaining * LastFillFrame);
                float amount = CalamityClientConfig.Instance?.RipperMeterShake ?? 2f;
                shake = new Vector2(Main.rand.NextFloat(-amount, amount), Main.rand.NextFloat(-amount, amount));
            }
            else if (modPlayer.Full)
            {
                fullTimer++;
                frame = Math.Min(Frames - 1, FirstFullFrame + fullTimer / TicksPerFullFrame);
            }
            else
            {
                fullTimer = 0;
                frame = (int)Math.Round(modPlayer.Points / (float)ShortstrikeData.Current.MaxPoints * LastFillFrame);
            }

            Vector2 ratio = new(config.ShortstrikeMeterPosX, config.ShortstrikeMeterPosY);
            if (ratio.X is < 0f or > 100f)
                ratio.X = FandomClientConfig.DefaultShortstrikePosX;
            if (ratio.Y is < 0f or > 100f)
                ratio.Y = FandomClientConfig.DefaultShortstrikePosY;
            Vector2 screenPos = new((int)(ratio.X * 0.01f * Main.screenWidth), (int)(ratio.Y * 0.01f * Main.screenHeight));

            var source = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);
            Main.spriteBatch.Draw(texture, screenPos + shake, source, Color.White, 0f, source.Size() / 2f, Scale, SpriteEffects.None, 0f);

            // Hover: text; drag to move (like Calamity's bars)
            Rectangle area = Utils.CenteredRectangle(screenPos, new Vector2(texture.Width, frameHeight) * Scale);
            bool locked = CalamityClientConfig.Instance?.MeterPosLock ?? true;
            if (!area.Contains(Main.MouseScreen.ToPoint()) && !dragOffset.HasValue)
                return true;
            if (!locked)
                player.mouseInterface = true;
            Main.instance.MouseText(Language.GetTextValue("Mods.CalamityFandom.Shortstrike.Gauge", modPlayer.Points, ShortstrikeData.Current.MaxPoints));
            if (locked)
                return true;
            MouseState mouse = Mouse.GetState();
            if (mouse.LeftButton == ButtonState.Pressed)
            {
                dragOffset ??= Main.MouseScreen - screenPos;
                Vector2 corner = Main.MouseScreen - dragOffset.Value;
                Vector2 newRatio = new(100f * corner.X / Main.screenWidth, 100f * corner.Y / Main.screenHeight);
                if (Math.Abs(newRatio.X - ratio.X) >= DragEpsilon || Math.Abs(newRatio.Y - ratio.Y) >= DragEpsilon)
                {
                    config.ShortstrikeMeterPosX = newRatio.X;
                    config.ShortstrikeMeterPosY = newRatio.Y;
                }
            }
            else if (dragOffset.HasValue)
            {
                dragOffset = null;
                config.SaveChanges();
            }
            return true;
        }
    }
}
