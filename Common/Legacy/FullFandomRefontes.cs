using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityMod;
using CalamityMod.Items.Weapons.Ranged;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Armes que Calamity a refaites après 2.0.1.005 : en Full Fandom, elles retrouvent le fonctionnement de 2.0.1.005 que
    /// décrit leur page (règle du Galileo Gladius, validée le 28/10 ; liste dans docs/DIFF_FANDOM.md) ; Calamity++ garde
    /// l'arme actuelle. Stats : WikiStats (valeurs de la page, {{mode}}). Projectiles portés dans
    /// Content/Legacy/Projectiles/Ranged/LegacyRefonteProjectiles1204.cs et LegacyFlames1204.cs. Infobulle de la page en Full Fandom.
    /// Lot du 04/12 (133) :
    /// - Wiki : Magna Cannon.txt — arme magique (12 de mana) : trois charges bleues superposées, qui grossissent, un ennemi.
    /// - Wiki : Speed Blaster.txt — rafales de six balles de peinture (Paintball Gun), sans munitions.
    /// - Wiki : Overloaded Blaster.txt — cinq boulettes de slime en éventail, un rebond, Slimed 3 s ; 33 % de gel économisé.
    /// - Wiki : Meowthrower.txt — flammes bleues (Frostburn) et roses (On Fire!) qui traversent et miaulent ; 50 % de gel
    ///   économisé (85 % dans le code de 2.0.1.005 : valeur de la page).
    /// - Wiki : Barinade.txt — une flèche ; les flèches en bois deviennent des flèches électriques qui explosent.
    /// Lot du 04/12 (134), lance-flammes (flammes dans LegacyFlames1204.cs) :
    /// - Wiki : Aurora Blazer.txt — une flamme astrale qui trace une étoile (5 à 11 branches), Astral Infection 5 s ; 60 % de
    ///   gel économisé.
    /// - Wiki : Cleansing Blaze.txt — deux ou trois flammes cosmilite, God Slayer Inferno 4 s ; 90 % de gel économisé.
    /// - Wiki : Shadethrower.txt — flamme d'ombre qui traverse tout, courte portée ; 66 % de gel économisé.
    /// - Wiki : Spark Spreader.txt — flamme orange qui traverse trois ennemis, On Fire! 1 à 3 s ; 70 % de gel économisé.
    /// </summary>
    public class FullFandomRefontes : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<MagnaCannon>() || entity.type == ModContent.ItemType<SpeedBlaster>()
                || entity.type == ModContent.ItemType<OverloadedBlaster>() || entity.type == ModContent.ItemType<Meowthrower>()
                || entity.type == ModContent.ItemType<Barinade>() || entity.type == ModContent.ItemType<AuroraBlazer>()
                || entity.type == ModContent.ItemType<CleansingBlaze>() || entity.type == ModContent.ItemType<Shadethrower>()
                || entity.type == ModContent.ItemType<SparkSpreader>());

        /// <summary>Tirs par usage en 2.0.1.005 (useTime = useAnimation / tirs), quel que soit le temps d'utilisation de la page.</summary>
        private static int ShotsPerUse(int type)
        {
            if (type == ModContent.ItemType<SpeedBlaster>())
                return 6;
            if (type == ModContent.ItemType<CleansingBlaze>())
                return 4;
            if (type == ModContent.ItemType<SparkSpreader>())
                return 3;
            if (type == ModContent.ItemType<AuroraBlazer>() || type == ModContent.ItemType<Shadethrower>())
                return 1;
            return 0;
        }

        /// <summary>Gel économisé selon la page (0 : rien de changé).</summary>
        private static float AmmoSaved(int type)
        {
            if (type == ModContent.ItemType<Meowthrower>())
                return 0.5f;
            if (type == ModContent.ItemType<AuroraBlazer>())
                return 0.6f;
            if (type == ModContent.ItemType<CleansingBlaze>())
                return 0.9f;
            if (type == ModContent.ItemType<Shadethrower>())
                return 0.66f;
            if (type == ModContent.ItemType<SparkSpreader>())
                return 0.7f;
            return 0f;
        }

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<MagnaCannon>())
            {
                // Arme chargée à distance chez Calamity (projectile tenu) : redevient le canon magique de la page
                item.DamageType = DamageClass.Magic;
                item.mana = 12;
                item.useStyle = ItemUseStyleID.Shoot;
                item.noUseGraphic = false;
                item.channel = false;
                item.UseSound = SoundID.Item117;
                item.autoReuse = true;
                item.shootSpeed = 12f;
                // Calamity n'autorise l'usage que sans Item.shoot en vol : le vrai tir part de Shoot
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
            }
            else if (item.type == ModContent.ItemType<SpeedBlaster>())
            {
                item.shoot = ProjectileID.PainterPaintball;
                item.shootSpeed = 20f;
                item.reuseDelay = 9;
                item.UseSound = null;
                item.useAmmo = AmmoID.None;
            }
            else if (item.type == ModContent.ItemType<OverloadedBlaster>())
            {
                item.shoot = ModContent.ProjectileType<LegacySlimeBolt>();
                item.UseSound = SoundID.Item9;
            }
            else if (item.type == ModContent.ItemType<Meowthrower>())
            {
                item.shoot = ModContent.ProjectileType<LegacyMeowFire>();
                item.UseSound = SoundID.Item34;
            }
            else if (item.type == ModContent.ItemType<Barinade>())
                item.shoot = ModContent.ProjectileType<LegacyBoltArrow>();
            else if (item.type == ModContent.ItemType<AuroraBlazer>())
                item.shoot = ModContent.ProjectileType<LegacyAuroraFire>();
            else if (item.type == ModContent.ItemType<CleansingBlaze>())
                item.shoot = ModContent.ProjectileType<LegacyEssenceFire>();
            else if (item.type == ModContent.ItemType<Shadethrower>())
                item.shoot = ModContent.ProjectileType<LegacyShadeFire>();
            else if (item.type == ModContent.ItemType<SparkSpreader>())
                item.shoot = ModContent.ProjectileType<LegacySparkSpreaderFire>();
        }

        public override Vector2? HoldoutOffset(int type) => type == ModContent.ItemType<MagnaCannon>() ? new Vector2(-10, 0) : null;

        public override float UseTimeMultiplier(Item item, Player player)
        {
            int shots = ShotsPerUse(item.type);
            return shots > 0 && item.useTime > 0 ? System.Math.Max(1, item.useAnimation / shots) / (float)item.useTime : 1f;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            // Pas de clic droit (ruée du Speed Blaster de Calamity) ; Calamity remet son son à chaque usage
            if (item.type == ModContent.ItemType<SpeedBlaster>())
                item.UseSound = null;
            return player.altFunctionUse != 2;
        }

        public override bool CanConsumeAmmo(Item weapon, Item ammo, Player player)
        {
            if (weapon.type == ModContent.ItemType<OverloadedBlaster>())
                return Main.rand.NextFloat() < 0.67f / (1f - OverloadedBlaster.AmmoSavedPercent / 100f); // + les 25 % de Calamity = 33 %
            float saved = AmmoSaved(weapon.type);
            return saved <= 0f || Main.rand.NextFloat() >= saved;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ModContent.ItemType<MagnaCannon>())
            {
                for (int i = 0; i < 3; i++)
                    Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyMagnaBlast>(), damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<SpeedBlaster>())
            {
                // [technique] 2.0.1.005 lançait la balle avec l'écart au curseur non normalisé : vitesse de l'arme ici
                Vector2 v = velocity + new Vector2(Main.rand.Next(-1, 2), Main.rand.Next(-1, 2)) * 0.5f;
                Projectile.NewProjectile(source, position.X, position.Y - player.gravDir * 4f, v.X, v.Y, ProjectileID.PainterPaintball, damage, knockback, player.whoAmI, 0f, Main.rand.Next(12) / 6f);
            }
            else if (item.type == ModContent.ItemType<OverloadedBlaster>())
            {
                for (int i = 0; i < 5; i++)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-40, 41), Main.rand.Next(-40, 41)) * 0.05f;
                    Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacySlimeBolt>(), damage, knockback, player.whoAmI);
                }
            }
            else if (item.type == ModContent.ItemType<Meowthrower>())
            {
                int count = Main.rand.Next(1, 3);
                for (int i = 0; i < count; i++)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-15, 16), Main.rand.Next(-15, 16)) * 0.05f;
                    // 2.0.1.005 : une chance sur trois d'une flamme rose (MeowFire2), bleue sinon
                    Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacyMeowFire>(), damage, knockback, player.whoAmI, 0f, Main.rand.NextBool(3) ? 1f : 0f);
                }
            }
            else if (item.type == ModContent.ItemType<AuroraBlazer>())
            {
                // Nombre de branches de l'étoile : 4 à 10, rendu impair par la flamme
                Vector2 v = velocity + new Vector2(Main.rand.NextFloat(-15f, 15f), Main.rand.NextFloat(-15f, 15f)) * 0.05f;
                Projectile.NewProjectile(source, position, v, item.shoot, damage, knockback, player.whoAmI, Main.rand.Next(4, 11));
            }
            else if (item.type == ModContent.ItemType<CleansingBlaze>())
            {
                int count = Main.rand.Next(2, 4);
                for (int i = 0; i < count; i++)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-15, 16), Main.rand.Next(-15, 16)) * 0.05f;
                    Projectile.NewProjectile(source, position, v, item.shoot, damage, knockback, player.whoAmI);
                }
            }
            else if (item.type == ModContent.ItemType<Shadethrower>() || item.type == ModContent.ItemType<SparkSpreader>())
                Projectile.NewProjectile(source, position, velocity, item.shoot, damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<Barinade>())
            {
                int shot = CalamityUtils.CheckWoodenAmmo(type, player) ? ModContent.ProjectileType<LegacyBoltArrow>() : type;
                Projectile.NewProjectile(source, position, velocity, shot, damage, knockback, player.whoAmI);
            }
            return false;
        }

        // Infobulle de la page à la place de celle de Calamity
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
