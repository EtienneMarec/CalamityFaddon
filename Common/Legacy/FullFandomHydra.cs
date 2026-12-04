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
    /// Wiki : Hydra.txt — en Full Fandom, le Hydra de la page : arme sans classe qui tire quinze balles très rapides
    /// (Explosive Shotgun Shells seulement) qui explosent ; chaque balle et chaque explosion ajoutent 0,25 % des PV max de la
    /// cible ; jamais de critique ; un seul tir par combat de boss (jusqu'à la défaite du boss ou son départ).
    /// Calamity++ garde le Hydra de Calamity (balles, têtes de serpent). Stats : WikiStats ({{mode}} de la page).
    /// [technique] Calamity tire 3 balles avec Item.shoot : on en ajoute 12, même dispersion ; ses têtes ne naissent plus.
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

        // Infobulle de la page (« Uses Explosive Shotgun Shells », « Can be used once per boss battle »)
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
            // Pas de têtes de serpent : le minuteur de Calamity ne monte jamais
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
            return true; // Calamity tire les 3 autres
        }
    }

    /// <summary>Tirs de Hydra pendant le combat de boss en cours (remis à zéro quand il n'y a plus de boss).</summary>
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
