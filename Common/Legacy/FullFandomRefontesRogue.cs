using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Rogue;
using CalamityMod;
using CalamityMod.Items.Weapons.Rogue;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Armes Rogue (Spy) que Calamity a refaites après 2.0.1.005 : même règle que <see cref="FullFandomRefontes"/> (Full
    /// Fandom seulement, fonctionnement de 2.0.1.005 que décrit la page ; Calamity++ garde l'arme actuelle ; stats :
    /// WikiStats). Projectiles dans Content/Legacy/Projectiles/Rogue/LegacyRogueRefontes1205.cs. Les frappes furtives
    /// restent gérées par Calamity (consommation) ; on remplace seulement les multiplicateurs de l'arme actuelle
    /// (RogueWeapon.ModifyShootStats) par ceux de 2.0.1.005. Infobulle de la page.
    /// Lot du 05/12 (151) :
    /// - Wiki : Glaive.txt — boomerang empilable par 3 (autant de lancers en vol que d'exemplaires) ; frappe furtive 80 %
    ///   plus rapide qui traverse tout.
    /// - Wiki : Blazing Star.txt — boomerang empilable par 4 ; frappe furtive : toutes les étoiles de la pile d'un coup, 155 %
    ///   des dégâts, traversent tout.
    /// - Wiki : Toxicant Twister.txt — un seul boomerang lent qui vise une cible au bout d'un moment (tiers des dégâts avant) ;
    ///   frappe furtive 135 % : vise plus vite et lâche du sable.
    /// </summary>
    public class FullFandomRefontesRogue : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<Glaive>() || entity.type == ModContent.ItemType<BlazingStar>()
            || entity.type == ModContent.ItemType<ToxicantTwister>());

        /// <summary>Multiplicateurs furtifs de 2.0.1.005 (dégâts, vitesse).</summary>
        private static (float damage, float velocity) OldStealth(int type)
        {
            if (type == ModContent.ItemType<Glaive>())
                return (1f, 1.8f);
            if (type == ModContent.ItemType<BlazingStar>())
                return (1.55f, 1f);
            if (type == ModContent.ItemType<ToxicantTwister>())
                return (1.35f, 1f);
            return (1f, 1f);
        }

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<Glaive>())
            {
                item.maxStack = 3;
                item.shoot = ModContent.ProjectileType<LegacyGlaive>();
            }
            else if (item.type == ModContent.ItemType<BlazingStar>())
            {
                item.maxStack = 4;
                item.shoot = ModContent.ProjectileType<LegacyBlazingStar>();
            }
            else if (item.type == ModContent.ItemType<ToxicantTwister>())
                item.shoot = ModContent.ProjectileType<LegacyToxicantTwister>();
        }

        // Autant de boomerangs en vol que d'exemplaires dans la pile
        public override bool CanUseItem(Item item, Player player) =>
            item.type == ModContent.ItemType<ToxicantTwister>() || player.ownedProjectileCounts[item.shoot] < item.stack;

        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (item.ModItem is not RogueWeapon rogue || !player.Calamity().StealthStrikeAvailable())
                return;
            var (oldDamage, oldVelocity) = OldStealth(item.type);
            if (rogue.StealthDamageMultiplier > 0f)
                damage = (int)(damage / rogue.StealthDamageMultiplier * oldDamage);
            if (rogue.StealthVelocityMultiplier > 0f)
                velocity = velocity / rogue.StealthVelocityMultiplier * oldVelocity;
            if (rogue.StealthKnockbackMultiplier > 0f)
                knockback /= rogue.StealthKnockbackMultiplier;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = player.Calamity().StealthStrikeAvailable();
            if (item.type == ModContent.ItemType<BlazingStar>() && stealth && item.stack > 1)
            {
                // Toutes les étoiles de la pile, en éventail de ±8°
                for (int i = 0; i < item.stack; i++)
                {
                    Vector2 spread = velocity.RotatedBy(MathHelper.Lerp(-MathHelper.ToRadians(8f), MathHelper.ToRadians(8f), i / (float)(item.stack - 1)));
                    Projectile.NewProjectileDirect(source, position, spread, item.shoot, damage, knockback, player.whoAmI).Calamity().stealthStrike = true;
                }
                return false;
            }
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, item.shoot, damage, knockback, player.whoAmI);
            proj.Calamity().stealthStrike = stealth;
            return false;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            string key = "Mods.CalamityFandom.FullFandomRefontes." + item.ModItem.Name + ".Tooltip";
            if (!Language.Exists(key))
                return;
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            string[] lines = Language.GetTextValue(key).Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }
}
