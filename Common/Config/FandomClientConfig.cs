using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace CalamityFandom.Common.Config
{
    /// <summary>Per-player settings (display). Positions are in % of the screen, like Calamity's bars.</summary>
    public class FandomClientConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        public static FandomClientConfig Instance;

        /// <summary>
        /// Defaults to the right of Calamity's flight bar (40.94%), at the height of rage (4.58%: feedback of 03/12;
        /// before 7.22%, the flight bar's height; below adrenaline, it went over NPC text, feedback of 22/10).
        /// </summary>
        public const float DefaultShortstrikePosX = 46.25f;
        public const float DefaultShortstrikePosY = 4.5761431f;
        private const float OldDefaultShortstrikePosY = 7.2222223f;

        /// <summary>
        /// Stamina Meter: just below the Shortstrike bar, at the same X (feedback of 30/11, 2nd feedback: size 1x,
        /// moved up; before 11.5).
        /// </summary>
        public const float DefaultStaminaPosX = 46.25f;
        public const float DefaultStaminaPosY = 7.1039208f;
        private const float OldDefaultStaminaPosY = 11.5f, OldDefaultStaminaPosY2 = 9.75f;

        /// <summary>First default position (below adrenaline): replaced if the player had not changed it.</summary>
        private const float OldDefaultPosX = 35.77406f, OldDefaultPosY = 13.117703f;

        [Header("Meters")]
        [Range(0f, 100f)]
        [DefaultValue(DefaultShortstrikePosX)]
        public float ShortstrikeMeterPosX { get; set; } = DefaultShortstrikePosX;

        [Range(0f, 100f)]
        [DefaultValue(DefaultShortstrikePosY)]
        public float ShortstrikeMeterPosY { get; set; } = DefaultShortstrikePosY;

        [Range(0f, 100f)]
        [DefaultValue(DefaultStaminaPosX)]
        public float StaminaMeterPosX { get; set; } = DefaultStaminaPosX;

        [Range(0f, 100f)]
        [DefaultValue(DefaultStaminaPosY)]
        public float StaminaMeterPosY { get; set; } = DefaultStaminaPosY;

        /// <summary>Sound played at the start of a Shortflurry: Silva by default (picked in game on 28/10), the others stay selectable.</summary>
        public enum FlurrySound
        {
            ShortswordStab,
            BrimflameAbility,
            OmegaBlueAbility,
            PlagueReaperAbility,
            SilvaActivation,
            SonicBoomBlade,
        }

        [DefaultValue(FlurrySound.SilvaActivation)]
        [DrawTicks]
        public FlurrySound ShortflurrySound { get; set; } = FlurrySound.SilvaActivation;

        /// <summary>Steering of the Motherbrain's bee (feedback of 11/12 and 13/12): simple (keys push it) or
        /// FPV (left and right turn it without limit, up and down set the thrust, gravity applies).</summary>
        public enum DroneControls
        {
            Simple,
            FPV,
        }

        [Header("Motherbrain")]
        [DefaultValue(DroneControls.Simple)]
        [DrawTicks]
        public DroneControls MotherbrainControls { get; set; } = DroneControls.Simple;

        public override void OnLoaded()
        {
            Instance = this;
            if (System.Math.Abs(ShortstrikeMeterPosX - OldDefaultPosX) < 0.001f && System.Math.Abs(ShortstrikeMeterPosY - OldDefaultPosY) < 0.001f)
            {
                ShortstrikeMeterPosX = DefaultShortstrikePosX;
                ShortstrikeMeterPosY = DefaultShortstrikePosY;
            }
            if (System.Math.Abs(ShortstrikeMeterPosX - DefaultShortstrikePosX) < 0.001f && System.Math.Abs(ShortstrikeMeterPosY - OldDefaultShortstrikePosY) < 0.001f)
                ShortstrikeMeterPosY = DefaultShortstrikePosY;
            if (System.Math.Abs(StaminaMeterPosX - DefaultStaminaPosX) < 0.001f
                && (System.Math.Abs(StaminaMeterPosY - OldDefaultStaminaPosY) < 0.001f || System.Math.Abs(StaminaMeterPosY - OldDefaultStaminaPosY2) < 0.001f))
                StaminaMeterPosY = DefaultStaminaPosY;
        }
    }
}
