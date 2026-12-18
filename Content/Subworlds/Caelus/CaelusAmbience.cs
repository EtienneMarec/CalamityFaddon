using System;
using CalamityFandom.Common.Debug;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Subworlds.Caelus
{
    /// <summary>
    /// Ambience of Caelus that depends on altitude (Caelus page, altitude table, 7.5%: "The sun fully fades to white"
    /// and "Depth Hair Dye starts dying the player's hair black").
    /// - Sun: between 0% and 7.5% of the local player's altitude, the vanilla sun fades into "Caelus Sun" (white);
    ///   fully white from 7.5% up. [choix] The fade is linear; eclipses keep the vanilla eclipse sun.
    /// - Depth Hair Dye: above 7.5%, the hair turns black ([choix] RGB 25, 25, 25, to keep a little of the hair's
    ///   shading), still affected by light. Below, the vanilla depth colors apply.
    /// </summary>
    public class CaelusAmbience : ModSystem
    {
        /// <summary>Altitude at which the sun is fully white and Depth Hair Dye turns black.</summary>
        public const float WhiteAltitude = 0.075f;

        public static readonly Color BlackHair = new(25, 25, 25);

        private static Asset<Texture2D> sun;
        private static int depthDye = -2;

        /// <summary>Share of Caelus Sun in the sun's look at this altitude (0 = vanilla sun, 1 = white sun).</summary>
        public static float SunWhiteness(float altitude) => Math.Clamp(altitude / WhiteAltitude, 0f, 1f);

        /// <summary>Whether Depth Hair Dye dyes the hair black at this altitude.</summary>
        public static bool BlackHairAt(float altitude) => altitude > WhiteAltitude;

        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                t.Expect(SunWhiteness(0f) == 0f && Math.Abs(SunWhiteness(0.0375f) - 0.5f) < 1e-4f && SunWhiteness(WhiteAltitude) == 1f && SunWhiteness(0.6f) == 1f,
                    "Caelus : soleil blanc progressif de 0 à 7,5 % d'altitude");
                t.Expect(!BlackHairAt(0.05f) && !BlackHairAt(WhiteAltitude) && BlackHairAt(0.08f), "Caelus : Depth Hair Dye noire au-dessus de 7,5 %");
                // The server does not load textures: the file is checked in the .tmod (PNG converted to .rawimg)
                t.Expect(Mod.FileExists("Assets/Caelus/CaelusSun.rawimg") || Mod.FileExists("Assets/Caelus/CaelusSun.png"), "Caelus : image Caelus Sun présente");
            });
            if (Main.dedServ)
                return;
            sun = ModContent.Request<Texture2D>("CalamityFandom/Assets/Caelus/CaelusSun");
            On_Main.DrawSunAndMoon += DrawSun;
            On_Player.GetHairColor += HairColor;
        }

        public override void Unload()
        {
            sun = null;
            depthDye = -2;
        }

        private static void DrawSun(On_Main.orig_DrawSunAndMoon orig, Main self, Main.SceneArea sceneArea, Color moonColor, Color sunColor, float tempMushroomInfluence)
        {
            float white = Main.gameMenu || !Main.dayTime || Main.eclipse || !Caelus.Active ? 0f : SunWhiteness(Caelus.Altitude(Main.LocalPlayer.Center.Y / 16f));
            if (white <= 0f || sun == null)
            {
                orig(self, sceneArea, moonColor, sunColor, tempMushroomInfluence);
                return;
            }
            // The sun's opacity is 1 - tempMushroomInfluence (minus clouds): it serves as the fade of each layer.
            float keep = 1f - tempMushroomInfluence;
            if (white < 1f)
                orig(self, sceneArea, moonColor, sunColor, 1f - keep * (1f - white));
            Asset<Texture2D> vanilla = TextureAssets.Sun;
            TextureAssets.Sun = sun;
            try
            {
                orig(self, sceneArea, moonColor, Color.White, 1f - keep * white);
            }
            finally
            {
                TextureAssets.Sun = vanilla;
            }
        }

        private static Color HairColor(On_Player.orig_GetHairColor orig, Player self, bool useLighting)
        {
            if (depthDye == -2)
                depthDye = GameShaders.Hair.GetShaderIdFromItemId(ItemID.DepthHairDye);
            if (depthDye <= 0 || self.hairDye != depthDye || !Caelus.Active || !BlackHairAt(Caelus.Altitude(self.Center.Y / 16f)))
                return orig(self, useLighting);
            Color light = useLighting ? Lighting.GetColor((int)(self.position.X + self.width * 0.5f) / 16, (int)((self.position.Y + self.height * 0.25f) / 16f)) : Color.White;
            return new Color(BlackHair.ToVector4() * light.ToVector4());
        }
    }
}
