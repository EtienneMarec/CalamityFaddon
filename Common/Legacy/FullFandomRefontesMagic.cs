using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityMod.Items.Weapons.Magic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Armes magiques que Calamity a refaites après 2.0.1.005 : même règle que <see cref="FullFandomRefontes"/> (Full Fandom
    /// seulement, fonctionnement de 2.0.1.005 que décrit la page ; Calamity++ garde l'arme actuelle ; stats : WikiStats).
    /// Projectiles dans Content/Legacy/Projectiles/Magic/LegacyMagicRefontes1205.cs. Infobulle de la page
    /// (Mods.CalamityFandom.FullFandomRefontes.&lt;Nom&gt;.Tooltip). Les armes tenues de Calamity tirent un projectile
    /// mandataire jamais créé (<see cref="LegacyShootProxy"/>) : leur CanUseItem compte ce projectile.
    /// Lot du 05/12 (144) :
    /// - Wiki : Downpour.txt — jet d'eau qui laisse tomber des gouttes (jet de sable explosif chez Calamity).
    /// - Wiki : Burning Sea.txt — boule de feu qui rebondit et se change en flammes à tête chercheuse dans l'eau (boule de
    ///   feu géante tenue chez Calamity) ; inutilisable sous l'eau (note de la page).
    /// - Wiki : Primordial Earth.txt — grand nuage de poussière qui traverse les blocs et éclate sur les ennemis (deux
    ///   souffles de sable qui se rejoignent chez Calamity).
    /// - Wiki : Wingman.txt — pistolet : trois lasers superposés qui ne traversent pas (deux Wingmen en orbite chez Calamity).
    /// </summary>
    public class FullFandomRefontesMagic : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<Downpour>() || entity.type == ModContent.ItemType<BurningSea>()
                || entity.type == ModContent.ItemType<PrimordialEarth>() || entity.type == ModContent.ItemType<Wingman>());

        public override void SetDefaults(Item item)
        {
            item.useStyle = ItemUseStyleID.Shoot;
            item.noUseGraphic = false;
            item.channel = false;
            item.noMelee = true;
            if (item.type == ModContent.ItemType<Downpour>())
            {
                item.shoot = ModContent.ProjectileType<LegacyWaterStream>();
                item.UseSound = SoundID.Item13;
            }
            else if (item.type == ModContent.ItemType<BurningSea>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = SoundID.Item20;
            }
            else if (item.type == ModContent.ItemType<PrimordialEarth>())
            {
                item.shoot = ModContent.ProjectileType<LegacySupremeDust>();
                item.UseSound = SoundID.Item20;
            }
            else if (item.type == ModContent.ItemType<Wingman>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = SoundID.Item33;
            }
        }

        // Burning Sea : pas de tir sous l'eau (note de la page)
        public override bool CanUseItem(Item item, Player player) =>
            item.type != ModContent.ItemType<BurningSea>() || !(player.wet && !player.lavaWet && !player.honeyWet);

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ModContent.ItemType<BurningSea>())
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyBrimstoneFireball>(), damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<Wingman>())
            {
                // Trois lasers superposés qui ne traversent pas
                for (int i = 0; i < 3; i++)
                {
                    Projectile laser = Projectile.NewProjectileDirect(source, position, velocity, ProjectileID.LaserMachinegunLaser, damage, knockback, player.whoAmI);
                    laser.penetrate = laser.maxPenetrate = 1;
                }
            }
            else
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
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
