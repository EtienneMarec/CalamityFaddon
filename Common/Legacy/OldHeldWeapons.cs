using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Projectiles.Melee;
using CalamityMod.Projectiles.Ranged;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Calamity's player makes the current Grand Dad and Starfleet appear as soon as they are held, without asking the item. It only does so
    /// when none is out: in Full Fandom, one is counted.
    /// </summary>
    public class OldHeldWeapons : ModPlayer
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => SelfTest.ExtraChecks.Add(Check);

        // Runs before the PostUpdateMiscEffects of Calamity; the counts are made again on every tick
        public override void PostUpdateEquips()
        {
            if (Player.HeldItem.type == ModContent.ItemType<GrandDad>())
                Player.ownedProjectileCounts[ModContent.ProjectileType<GrandDadHoldout>()] = 1;
            else if (Player.HeldItem.type == ModContent.ItemType<Starfleet>())
                Player.ownedProjectileCounts[ModContent.ProjectileType<StarfleetHoldout>()] = 1;
        }

        private static void Check(SelfTest test)
        {
            Player old = Main.player[Main.myPlayer];
            Player player = Main.player[Main.myPlayer] = new Player { whoAmI = Main.myPlayer, active = true, Center = new Vector2(4000f, 3200f) };
            foreach ((int item, int holdout) in new[]
            {
                (ModContent.ItemType<GrandDad>(), ModContent.ProjectileType<GrandDadHoldout>()),
                (ModContent.ItemType<Starfleet>(), ModContent.ProjectileType<StarfleetHoldout>()),
            })
            {
                player.inventory[0] = new Item(item);
                player.selectedItem = 0;
                PlayerLoader.PostUpdateEquips(player);
                PlayerLoader.PostUpdateMiscEffects(player);
                bool found = false;
                foreach (Projectile projectile in Main.ActiveProjectiles)
                    if (projectile.type == holdout)
                    {
                        found = true;
                        projectile.active = false;
                    }
                test.Expect(!found, $"{player.inventory[0].Name}: Calamity's held version stays away");
            }
            Main.player[Main.myPlayer] = old;
        }
    }
}
