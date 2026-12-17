using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.Items.Weapons.Rogue;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Official weapons remade by Calamity after the wiki was abandoned: in Full Fandom, they get back the behavior of
    /// 2.0.1.005 described by their page (projectiles ported in Content/Legacy). Calamity++ keeps Calamity's version.
    /// - Galileo Gladius: Calamity's animation, scaled down; crescent moon if the thrust misses, planet on a direct hit;
    ///   no more right-click throw.
    /// - Cosmic Shiv: cosmic orb that calls blades and a rain of stars.
    /// - Spore Knife (removed before 2.0.1.005, then remade as a rogue weapon): melee shortsword, spore cloud on hit.
    /// Stats (damage, use...): WikiStats, as for any official weapon.
    /// </summary>
    public class FullFandomLegacyWeapons : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<GalileoGladius>() || entity.type == ModContent.ItemType<CosmicShiv>()
                || entity.type == ModContent.ItemType<SporeKnife>());

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<GalileoGladius>())
            {
                // Calamity's animation (held sword), scaled down, with the behavior of 2.0.1.005
                item.shoot = ModContent.ProjectileType<GalileoGladiusHeldProj>();
            }
            else if (item.type == ModContent.ItemType<SporeKnife>())
            {
                // Rogue throwing knife in Calamity: becomes the page's melee shortsword again
                item.useStyle = ItemUseStyleID.Rapier;
                item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
                item.shoot = ModContent.ProjectileType<SporeKnifeShortsword>();
                item.shootSpeed = 2f;
                item.useTurn = false;
                item.UseSound = SoundID.Item1;
            }
            else
            {
                item.shoot = ModContent.ProjectileType<CosmicShivProj>();
                item.shootSpeed = 2.4f;
            }
            item.noUseGraphic = true;
            item.noMelee = true;
            item.autoReuse = true;
        }

        /// <summary>
        /// Calamity restarts the Stratus Starburst timer while the Galileo Gladius is held, which shows the counter
        /// at the top left; the Starburst does not exist on the wiki: the previous value is restored (test feedback of 28/10).
        /// </summary>
        public override void HoldItem(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<GalileoGladius>())
                player.Calamity().StratusStarburstResetTimer = player.GetModPlayer<StarburstTimerPlayer>().TimerBeforeItemCheck;
        }

        // The Galileo Gladius throw (right click, Stratus) does not exist on the wiki
        public override bool CanUseItem(Item item, Player player)
        {
            if (player.altFunctionUse == 2)
                return false;
            // One thrust at a time (Calamity only checks it for its own projectile)
            return item.type != ModContent.ItemType<GalileoGladius>() || player.ownedProjectileCounts[ModContent.ProjectileType<GalileoGladiusHeldProj>()] == 0;
        }
    }

    /// <summary>Stratus Starburst timer before items are used (see FullFandomLegacyWeapons.HoldItem).</summary>
    public class StarburstTimerPlayer : ModPlayer
    {
        public int TimerBeforeItemCheck;

        public override bool PreItemCheck()
        {
            TimerBeforeItemCheck = Player.Calamity().StratusStarburstResetTimer;
            return true;
        }
    }
}
