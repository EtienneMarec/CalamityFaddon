using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Items.Ammo;
using CalamityFandom.Content.Legacy.Projectiles.Typeless;
using CalamityMod.Items.Weapons.Ranged;
using CalamityMod.Projectiles.Ranged;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Wiki: Hydra.txt — in Full Fandom, the page's Hydra: classless weapon that fires fifteen very fast bullets
    /// (Explosive Shotgun Shells only) that explode; each bullet and each explosion adds 0.25% of the target's max
    /// HP; never crits; a single shot per boss fight (until the boss is defeated or leaves).
    /// Calamity++ keeps Calamity's Hydra (bullets, snake heads). Stats: WikiStats ({{mode}} of the page).
    /// [technique] Calamity fires 3 bullets with Item.shoot: we add 12, same spread; its heads no longer spawn.
    /// </summary>
    public class FullFandomHydra : GlobalItem
    {
        public const int Bullets = 15;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && entity.type == ModContent.ItemType<Hydra>();

        public override void SetDefaults(Item item)
        {
            item.DamageType = DamageClass.Default;
            item.useAmmo = ModContent.ItemType<ExplosiveShells>();
            item.shoot = ModContent.ProjectileType<ExplosiveShotgunShell>();
        }

        public override void ModifyWeaponCrit(Item item, Player player, ref float crit) => crit = 0f;

        public override bool AltFunctionUse(Item item, Player player) => false;

        // Tooltip of the page ("Uses Explosive Shotgun Shells", "Can be used once per boss battle")
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            tooltips.Insert(at, new TooltipLine(Mod, "Tooltip0", Language.GetTextValue("Mods.CalamityFandom.FullFandomHydra.Tooltip")));
        }

        public override bool CanUseItem(Item item, Player player) =>
            player.altFunctionUse != 2 && (!Main.CurrentFrameFlags.AnyActiveBossNPC || player.GetModPlayer<HydraPlayer>().BossShots < 1);

        public override void UpdateInventory(Item item, Player player)
        {
            // No snake heads: Calamity's timer never goes up
            if (item.ModItem is Hydra hydra)
                hydra.HeadSpawnTimer = 0;
        }

        public override void HoldItem(Item item, Player player)
        {
            if (item.ModItem is Hydra hydra)
                hydra.HeadSpawnTimer = 0;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.type == ModContent.ProjectileType<HydraHead>() && p.owner == player.whoAmI)
                    p.Kill();
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Main.CurrentFrameFlags.AnyActiveBossNPC)
                player.GetModPlayer<HydraPlayer>().BossShots++;
            Vector2 dir = velocity.SafeNormalize(Vector2.UnitX * player.direction);
            for (int i = 0; i < Bullets - Hydra.BulletsPerShot; i++)
            {
                Vector2 v = dir.RotatedByRandom(MathHelper.ToRadians(Hydra.ShotSpread / 2f)) * item.shootSpeed * Main.rand.NextFloat(1f, 1.4f);
                Projectile.NewProjectile(source, player.MountedCenter + dir * 50f, v, item.shoot, damage, knockback, player.whoAmI);
            }
            return true; // Calamity fires the other 3
        }
    }

    /// <summary>Hydra shots during the current boss fight (reset when there is no boss anymore).</summary>
    public class HydraPlayer : ModPlayer
    {
        public int BossShots;

        public override void PostUpdate()
        {
            if (!Main.CurrentFrameFlags.AnyActiveBossNPC)
                BossShots = 0;
        }
    }
}
