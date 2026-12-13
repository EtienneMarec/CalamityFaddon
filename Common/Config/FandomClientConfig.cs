using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace CalamityFandom.Common.Config
{
    /// <summary>Réglages propres à chaque joueur (affichage). Les positions sont en % de l'écran, comme les jauges de Calamity.</summary>
    public class FandomClientConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        public static FandomClientConfig Instance;

        /// <summary>
        /// Par défaut à droite de la jauge de vol de Calamity (40,94 %), à la hauteur de la rage (4,58 % : retour du 03/12 ;
        /// avant 7,22 %, hauteur de la jauge de vol ; sous l'adrénaline, elle passait sur le texte des PNJ, retour du 22/10).
        /// </summary>
        public const float DefaultShortstrikePosX = 46.25f;
        public const float DefaultShortstrikePosY = 4.5761431f;
        private const float OldDefaultShortstrikePosY = 7.2222223f;

        /// <summary>
        /// Jauge d'endurance (Stamina Meter) : juste sous la jauge de Shortstrike, au même X (retour du 30/11, 2e retour : taille 1×,
        /// remontée ; avant 11,5).
        /// </summary>
        public const float DefaultStaminaPosX = 46.25f;
        public const float DefaultStaminaPosY = 7.1039208f;
        private const float OldDefaultStaminaPosY = 11.5f, OldDefaultStaminaPosY2 = 9.75f;

        /// <summary>Première position par défaut (sous l'adrénaline) : remplacée si le joueur ne l'avait pas changée.</summary>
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

        /// <summary>Son joué au début d'un Shortflurry : Silva par défaut (choisi en jeu le 28/10), les autres restent au choix.</summary>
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

        /// <summary>Pilotage de l'abeille du Motherbrain (retours du 11/12 et du 13/12) : simple (les touches la poussent) ou
        /// FPV (gauche et droite la font tourner sans limite, haut et bas règlent la poussée, la gravité agit).</summary>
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
