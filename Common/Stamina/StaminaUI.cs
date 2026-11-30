using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityFandom.Common.Stamina
{
    /// <summary>
    /// Jauge d'endurance (image « Stamina bar » du wiki, 100×20, dessinée à 1× : de la largeur de la jauge de Shortstrike,
    /// retour du 30/11, 2e retour ; à 2× elle était deux fois trop grande) : cadre vide
    /// assombri, puis la partie pleine coupée à la proportion d'endurance. Déplaçable comme la jauge de Shortstrike.
    /// Panic Attack : écran teinté de violet sombre avec des fissures (page : « dark purple shader with purely visual
    /// cracks »), et fortement déformé (« heavily distort ») : le shader de distorsion de chaleur du jeu (celui des déserts
    /// et de l'Underworld), poussé à l'intensité 16 au lieu de 4 ([choix] ; il ne marche qu'avec les effets d'écran du jeu,
    /// éclairage « Color » ou « White »).
    /// </summary>
    public class StaminaUI : ModSystem
    {
        private const float Scale = 1f;
        private const float DragEpsilon = 0.05f;

        private static Asset<Texture2D> bar;
        private static Vector2? dragOffset;
        private static readonly List<(Vector2 a, Vector2 b)> cracks = new();

        public const string PanicFilter = "CalamityFandom:PanicAttack";

        public override void Load()
        {
            if (Main.dedServ)
                return;
            bar = ModContent.Request<Texture2D>("CalamityFandom/Assets/UI/StaminaBar");
            Filters.Scene[PanicFilter] = new Filter(new ScreenShaderData("FilterHeatDistortion").UseImage("Images/Misc/noise").UseIntensity(16f),
                EffectPriority.VeryHigh);
        }

        public override void PostUpdateEverything()
        {
            if (Main.dedServ || Filters.Scene[PanicFilter] == null)
                return;
            bool panic = !Main.gameMenu && Main.LocalPlayer.active && !Main.LocalPlayer.dead && Main.LocalPlayer.HasBuff<PanicAttack>();
            if (panic && !Filters.Scene[PanicFilter].IsActive())
                Filters.Scene.Activate(PanicFilter);
            else if (!panic && Filters.Scene[PanicFilter].IsActive())
                Filters.Scene.Deactivate(PanicFilter);
        }

        public override void Unload() => bar = null;

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Resource Bars");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Stamina", DrawMeter, InterfaceScaleType.UI));
            layers.Insert(0, new LegacyGameInterfaceLayer("CalamityFandom: Panic Attack", DrawPanic, InterfaceScaleType.UI));
        }

        private static bool DrawPanic()
        {
            Player player = Main.LocalPlayer;
            if (!player.HasBuff<PanicAttack>())
            {
                cracks.Clear();
                return true;
            }
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            float pulse = 0.35f + 0.05f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
            Main.spriteBatch.Draw(pixel, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), new Color(40, 0, 60) * pulse);
            // Fissures : quelques lignes brisées partant des bords, tirées une fois par crise
            if (cracks.Count == 0)
            {
                var rand = new Random(Main.rand.Next());
                for (int c = 0; c < 7; c++)
                {
                    Vector2 point = c % 2 == 0
                        ? new Vector2(rand.Next(Main.screenWidth), c % 4 == 0 ? 0 : Main.screenHeight)
                        : new Vector2(c % 3 == 0 ? 0 : Main.screenWidth, rand.Next(Main.screenHeight));
                    Vector2 toward = (new Vector2(Main.screenWidth, Main.screenHeight) / 2f - point).SafeNormalize(Vector2.UnitY);
                    for (int s = 0; s < 6; s++)
                    {
                        Vector2 next = point + toward.RotatedBy(rand.NextDouble() - 0.5) * rand.Next(40, 110);
                        cracks.Add((point, next));
                        point = next;
                    }
                }
            }
            foreach (var (a, b) in cracks)
            {
                Vector2 d = b - a;
                Main.spriteBatch.Draw(pixel, a, new Rectangle(0, 0, 1, 1), new Color(200, 150, 255) * 0.6f, d.ToRotation(), Vector2.Zero,
                    new Vector2(d.Length(), 2f), SpriteEffects.None, 0f);
            }
            return true;
        }

        private static bool DrawMeter()
        {
            Player player = Main.LocalPlayer;
            var stamina = StaminaPlayer.Get(player);
            var config = FandomClientConfig.Instance;
            if (player.dead || bar == null || config == null || !stamina.Active)
            {
                dragOffset = null;
                return true;
            }
            Texture2D texture = bar.Value;
            Vector2 ratio = new(config.StaminaMeterPosX, config.StaminaMeterPosY);
            if (ratio.X is < 0f or > 100f)
                ratio.X = FandomClientConfig.DefaultStaminaPosX;
            if (ratio.Y is < 0f or > 100f)
                ratio.Y = FandomClientConfig.DefaultStaminaPosY;
            Vector2 center = new((int)(ratio.X * 0.01f * Main.screenWidth), (int)(ratio.Y * 0.01f * Main.screenHeight));
            Vector2 origin = texture.Size() / 2f;
            bool panic = player.HasBuff<PanicAttack>();
            Vector2 shake = panic ? Main.rand.NextVector2Circular(2f, 2f) : Vector2.Zero;

            // Vide : l'image assombrie ; plein : l'image coupée à droite selon la proportion
            Main.spriteBatch.Draw(texture, center + shake, null, new Color(60, 60, 70), 0f, origin, Scale, SpriteEffects.None, 0f);
            float fill = stamina.Max > 0 ? stamina.Stamina / stamina.Max : 0f;
            var source = new Rectangle(0, 0, (int)Math.Round(texture.Width * fill), texture.Height);
            if (source.Width > 0)
                Main.spriteBatch.Draw(texture, center + shake, source, Color.White, 0f, origin, Scale, SpriteEffects.None, 0f);

            Rectangle area = Utils.CenteredRectangle(center, texture.Size() * Scale);
            bool locked = CalamityClientConfig.Instance?.MeterPosLock ?? true;
            if (!area.Contains(Main.MouseScreen.ToPoint()) && !dragOffset.HasValue)
                return true;
            if (!locked)
                player.mouseInterface = true;
            Main.instance.MouseText(Language.GetTextValue("Mods.CalamityFandom.Stamina.Gauge", (int)Math.Ceiling(stamina.Stamina), stamina.Max));
            if (locked)
                return true;
            if (Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
                dragOffset ??= Main.MouseScreen - center;
                Vector2 corner = Main.MouseScreen - dragOffset.Value;
                Vector2 newRatio = new(100f * corner.X / Main.screenWidth, 100f * corner.Y / Main.screenHeight);
                if (Math.Abs(newRatio.X - ratio.X) >= DragEpsilon || Math.Abs(newRatio.Y - ratio.Y) >= DragEpsilon)
                {
                    config.StaminaMeterPosX = newRatio.X;
                    config.StaminaMeterPosY = newRatio.Y;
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
