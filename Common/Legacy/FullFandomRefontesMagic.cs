using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityMod;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Sounds;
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
    /// Lot du 05/12 (145) :
    /// - Wiki : Ion Blaster.txt et Apoctosis Array.txt — boules d'ions qui accélèrent et explosent (Brimstone Flames 2 s) ;
    ///   dégâts de 20 % à 160 % et taille de 75 % à 150 % selon la mana, au plus 111 % et 123,75 % avec Astral Injection
    ///   (armes tenues à charge chez Calamity).
    /// - Wiki : Purge Guzzler.txt — trois rayons sacrés serrés qui traversent deux ennemis, explosion de feu sur chaque ennemi.
    /// - Wiki : Vitriolic Viper.txt — neuf crachats rapides et cinq crocs perçants (trois ennemis) en éventail serré.
    /// Lot du 05/12 (146) :
    /// - Wiki : Primordial Ancient.txt — énorme souffle de poussière qui traverse les blocs et cinq ennemis, avec de petits
    ///   souffles en éventail (pierres qui donnent des bonus chez Calamity).
    /// </summary>
    public class FullFandomRefontesMagic : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<Downpour>() || entity.type == ModContent.ItemType<BurningSea>()
                || entity.type == ModContent.ItemType<PrimordialEarth>() || entity.type == ModContent.ItemType<Wingman>()
                || IsIon(entity.type) || entity.type == ModContent.ItemType<PurgeGuzzler>() || entity.type == ModContent.ItemType<VitriolicViper>()
                || entity.type == ModContent.ItemType<PrimordialAncient>());

        private static bool IsIon(int type) => type == ModContent.ItemType<IonBlaster>() || type == ModContent.ItemType<ApoctosisArray>();

        /// <summary>Ion Blaster : part de mana, plafonnée à 65 % avec Astral Injection (2.0.1.005).</summary>
        private static float IonManaRatio(Player player)
        {
            float ratio = player.statManaMax2 > 0 ? (float)player.statMana / player.statManaMax2 : 0f;
            return player.Calamity().astralInjection ? MathHelper.Min(ratio, 0.65f) : ratio;
        }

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
            else if (IsIon(item.type))
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = SoundID.Item91;
            }
            else if (item.type == ModContent.ItemType<PurgeGuzzler>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = CommonCalamitySounds.LaserCannonSound;
            }
            else if (item.type == ModContent.ItemType<VitriolicViper>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.UseSound = SoundID.Item46;
            }
            else if (item.type == ModContent.ItemType<PrimordialAncient>())
            {
                item.shoot = ModContent.ProjectileType<LegacyAncient>();
                item.UseSound = SoundID.Item20;
            }
        }

        public override Vector2? HoldoutOffset(int type)
        {
            if (type == ModContent.ItemType<IonBlaster>())
                return new Vector2(-5f, 0f);
            if (type == ModContent.ItemType<ApoctosisArray>())
                return new Vector2(-25f, 0f);
            return null;
        }

        // Purge Guzzler : Calamity rend la mana quand son projectile tenu n'existe pas (toujours, avec le mandataire)
        public override void OnConsumeMana(Item item, Player player, int manaConsumed)
        {
            if (item.type == ModContent.ItemType<PurgeGuzzler>() && player.ownedProjectileCounts[item.shoot] <= 0)
                player.statMana -= manaConsumed;
        }

        public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (IsIon(item.type))
                damage = (int)(damage * (0.2f + 1.4f * IonManaRatio(player)));
        }

        // Burning Sea : pas de tir sous l'eau (note de la page) ; plus de clic droit (Ion Blaster, Apoctosis Array)
        public override bool CanUseItem(Item item, Player player) => player.altFunctionUse != 2
            && (item.type != ModContent.ItemType<BurningSea>() || !(player.wet && !player.lavaWet && !player.honeyWet));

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
            else if (IsIon(item.type))
                Projectile.NewProjectileDirect(source, position, velocity, ModContent.ProjectileType<LegacyIonBlast>(), damage, knockback, player.whoAmI).scale
                    = 0.75f + 0.75f * IonManaRatio(player);
            else if (item.type == ModContent.ItemType<PurgeGuzzler>())
            {
                // Rayon central et deux rayons à ±0,025 rad
                for (int i = -1; i <= 1; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(0.025f * i), ModContent.ProjectileType<LegacyHolyLaser>(), damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<VitriolicViper>())
            {
                // Neuf crachats (165 % de vitesse, 70 % des dégâts et du recul) puis cinq crocs, un degré d'écart
                for (int i = -4; i <= 4; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(i)) * 1.65f, ModContent.ProjectileType<LegacyViperSpit>(),
                        (int)(damage * 0.7f), knockback * 0.7f, player.whoAmI);
                for (int i = -2; i <= 2; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(i)), ModContent.ProjectileType<LegacyViperFang>(), damage, knockback, player.whoAmI);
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
