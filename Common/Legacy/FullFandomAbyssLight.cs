using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Full Fandom: "Light pets affect the light levels in the Abyss" (Pets, Chromatic Orb, Enchanted Butterfly, Radiating Crystal...).
    /// Calamity only kept it for a few of its own pets. The amounts follow the light levels that each pet had in 2.0.1.005.
    /// </summary>
    public class FullFandomAbyssLight : ModPlayer
    {
        /// <summary>[choix] Darkness removed for a small, moderate and large amount of light (Calamity: 0.1 to 0.4 for its pets).</summary>
        public const float Small = 0.1f, Moderate = 0.2f, Large = 0.4f;

        public override void Load() => SelfTest.ExtraChecks.Add(Check);

        public override void PostUpdateEquips()
        {
            if (FandomMode.IsFull)
                Player.Calamity().abyssDarkness -= PetLight(Player);
        }

        public static float PetLight(Player player)
        {
            CalamityPlayer calamity = player.Calamity();
            float light = 0f;
            void Add(bool active, float amount) => light += active ? amount : 0f;

            Add(player.lightOrb, Small);
            Add(player.crimsonHeart, Small);
            Add(player.magicLantern, Small);
            Add(calamity.radiator, Small);
            Add(calamity.bendyPet, Small);
            Add(calamity.sparks, Small);
            Add(calamity.aquaticEmblem && player.IsUnderwater(), Small);
            // Calamity already gives these two the rest of their light underwater
            Add(calamity.babyGhostBell, Small);
            Add(calamity.sirenPet, Moderate);
            Add(player.redFairy || player.greenFairy || player.blueFairy, Moderate);
            Add(player.petFlagDD2Ghost, Moderate);
            Add(player.petFlagPumpkingPet, Large);
            Add(player.petFlagGolemPet, Large);
            Add(player.petFlagFairyQueenPet, Large);
            Add(player.wisp, Large);
            Add(player.suspiciouslookingTentacle, Large);
            return light;
        }

        private static void Check(SelfTest test)
        {
            Player player = new() { wisp = true };
            player.Calamity().radiator = true;
            test.Expect(System.Math.Abs(PetLight(player) - Small - Large) < 0.001f, $"abyss light of light pets ({PetLight(player)})");
        }
    }
}
