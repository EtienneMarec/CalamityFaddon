using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityMod.Projectiles.Magic;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Projectiles.Melee.Yoyos;
using CalamityMod.Projectiles.Typeless;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Yoyos that already work like their page, except for the damage or the number of what they release. Full Fandom only.
    /// Wiki: Air Spinner.txt, Riptide.txt, Sulphurous Grabber.txt
    /// </summary>
    public class FullFandomYoyoShots : GlobalProjectile
    {
        private const int Bubbles = 7;
        private static int bubble;
        private static float firstAngle;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => SelfTest.ExtraChecks.Add(Check);

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is not EntitySource_Parent { Entity: Projectile yoyo })
                return;
            if (yoyo.type == ModContent.ProjectileType<AirSpinnerYoyo>() && projectile.type == ModContent.ProjectileType<Feather>())
                projectile.damage = yoyo.damage / 2;
            else if (yoyo.type == ModContent.ProjectileType<RiptideYoyo>() && projectile.type == ModContent.ProjectileType<AquaStream>())
                projectile.damage = (int)(yoyo.damage * 0.2222f);
            else if (yoyo.type == ModContent.ProjectileType<SulphurousGrabberYoyo>() && IsBubble(projectile))
                SpreadBubble(projectile, yoyo);
        }

        private static bool IsBubble(Projectile projectile) =>
            projectile.type == ModContent.ProjectileType<SulphurousGrabberBubble>() || projectile.type == ModContent.ProjectileType<SulphurousGrabberBubble2>();

        /// <summary>Calamity releases a ring of three: they take the first places of a ring of seven, the third one brings the four others.</summary>
        private static void SpreadBubble(Projectile projectile, Projectile yoyo)
        {
            if (bubble == 0)
                firstAngle = projectile.velocity.ToRotation();
            projectile.velocity = (firstAngle + MathHelper.TwoPi * bubble / Bubbles).ToRotationVector2() * projectile.velocity.Length();
            projectile.damage = yoyo.damage / 4;
            bubble++;
            if (bubble != 3)
                return;
            for (int i = bubble; i < Bubbles; i++)
                Projectile.NewProjectile(yoyo.GetSource_FromThis(), yoyo.Center, projectile.velocity,
                    Main.rand.NextBool(8) ? ModContent.ProjectileType<SulphurousGrabberBubble2>() : ModContent.ProjectileType<SulphurousGrabberBubble>(),
                    1, yoyo.knockBack / 4, yoyo.owner);
            bubble = 0;
        }

        private static void Check(SelfTest test)
        {
            var source = new EntitySource_WorldEvent();
            Projectile yoyo = Main.projectile[Projectile.NewProjectile(source, new Vector2(4000f, 3200f), Vector2.Zero, ModContent.ProjectileType<SulphurousGrabberYoyo>(), 100, 1f, Main.myPlayer)];
            bubble = 0;
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(yoyo.GetSource_FromThis(), yoyo.Center, Vector2.UnitX * 10f, ModContent.ProjectileType<SulphurousGrabberBubble>(), 50, 0f, Main.myPlayer);
            int count = 0;
            bool quarter = true;
            foreach (Projectile projectile in Main.ActiveProjectiles)
                if (IsBubble(projectile))
                {
                    count++;
                    quarter &= projectile.damage == 25;
                    projectile.active = false;
                }
            yoyo.active = false;
            test.Expect(count == Bubbles && quarter && bubble == 0, $"Sulphurous Grabber: ring of {count} bubbles at a quarter of the damage");
        }
    }
}
