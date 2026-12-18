using System;
using CalamityFandom.Common.Debug;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Subworlds.TheVoid
{
    /// <summary>
    /// Light in The Void (The Void page, "Light"): "Any non-transparent block with collision will block light from
    /// penetrating past it" and "Any tile that is not directly lit by a light source will remain pitch black, even if the
    /// global brightness of the game is raised". Glowmasks are not lighting, so they stay visible.
    /// - Blocks: the engine multiplies its decay through light-blocking tiles by <see cref="Player.solidLightDecay"/>;
    ///   at 0 the first block is still lit (the decay applies when light leaves a tile) and nothing behind it is.
    ///   The game moves that value back toward 1 by 0.005 per tick, so it is set again on every update of the local
    ///   player, and reset to 1 when leaving.
    /// - Brightness: the Night Owl boost (x1.03 on both decays) is cancelled.
    /// [technique] Retro and Trippy lighting use the legacy engine, which ignores solidLightDecay: there, only the
    /// Night Owl boost is cancelled. Light still spreads through air around corners (no line-of-sight test).
    /// </summary>
    public class VoidLighting : ModSystem
    {
        /// <summary>Multiplier of the decay through solid tiles while in The Void.</summary>
        public const float SolidDecay = 0f;

        private static bool applied;

        /// <summary>Scale that cancels the Night Owl boost: the new engine multiplies by it, the legacy subtractive
        /// engine (Retro/Trippy) turns scale - 1 into an offset of -0.013 / -0.04, the exact opposite of Night Owl.</summary>
        public static float NightVisionCancel(bool notRetro) => notRetro ? 1f / 1.03f : 0.97f;

        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                // New engine: 1.03 * cancel = 1. Legacy engine: negLight -= (scale - 1) / 2.3076923, negLight2 -= (scale - 1) / 0.75.
                float retro = NightVisionCancel(false) - 1f;
                t.Expect(Math.Abs(1.03f * NightVisionCancel(true) - 1f) < 1e-5f && Math.Abs(retro / 2.3076923f + 0.013f) < 1e-4f && Math.Abs(retro / 0.75f + 0.04f) < 1e-4f,
                    "The Void : Night Owl annulé dans les deux moteurs d'éclairage");
                t.Expect(SolidDecay == 0f, "The Void : la lumière s'arrête au premier bloc");
            });
        }

        public override void ModifyLightingBrightness(ref float scale)
        {
            if (TheVoid.Active && Main.LocalPlayer.nightVision)
                scale *= NightVisionCancel(Lighting.NotRetro);
        }

        public override void PostUpdatePlayers()
        {
            if (Main.dedServ)
                return;
            if (TheVoid.Active)
            {
                Player.solidLightDecay = SolidDecay;
                applied = true;
            }
            else if (applied)
            {
                Player.solidLightDecay = 1f;
                applied = false;
            }
        }

        public override void OnWorldUnload()
        {
            if (applied)
            {
                Player.solidLightDecay = 1f;
                applied = false;
            }
        }
    }
}
