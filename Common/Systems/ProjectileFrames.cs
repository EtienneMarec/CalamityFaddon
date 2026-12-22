using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Systems
{
    /// <summary>
    /// [technique] Projectiles of the mod that reuse an animated image of Terraria or of Calamity without saying how many frames
    /// it has: the game would draw the whole strip at once, as several pictures on top of each other. They get the frame
    /// count of the original projectile, and play the animation (5 ticks per frame).
    /// </summary>
    public class ProjectileFrames : GlobalProjectile
    {
        private const string Vanilla = "Terraria/Images/Projectile_";
        /// <summary>Images whose frames are variants of the same picture, not an animation: they stay on the first one.</summary>
        private static readonly HashSet<int> Variants = new() { ProjectileID.FrostShard, ProjectileID.SeedPlantera };
        private static readonly HashSet<int> Animated = new();

        /// <summary>Frame count of the projectile whose image is reused (1: none, or not animated).</summary>
        private static int FramesOf(string texture, out bool variants)
        {
            variants = false;
            if (texture.StartsWith(Vanilla) && int.TryParse(texture[Vanilla.Length..], out int image))
            {
                variants = Variants.Contains(image);
                return Main.projFrames[image];
            }
            return texture.StartsWith("CalamityMod/") && ModContent.TryFind("CalamityMod", texture.Split('/')[^1], out ModProjectile original)
                && original.Texture == texture ? Main.projFrames[original.Type] : 1;
        }

        /// <summary>After every SetStaticDefaults, which may give a frame count.</summary>
        internal static void Setup(Mod mod)
        {
            Animated.Clear();
            foreach (ModProjectile projectile in mod.GetContent<ModProjectile>())
            {
                int frames = FramesOf(projectile.Texture, out bool variants);
                if (frames <= 1 || Main.projFrames[projectile.Type] != 1)
                    continue;
                Main.projFrames[projectile.Type] = frames;
                if (!variants)
                    Animated.Add(projectile.Type);
            }
        }

        public override void PostAI(Projectile projectile)
        {
            if (!Animated.Contains(projectile.type) || ++projectile.frameCounter < 5)
                return;
            projectile.frameCounter = 0;
            projectile.frame = (projectile.frame + 1) % Main.projFrames[projectile.type];
        }
    }

    public class ProjectileFramesSystem : ModSystem
    {
        public override void PostSetupContent() => ProjectileFrames.Setup(Mod);
    }
}
