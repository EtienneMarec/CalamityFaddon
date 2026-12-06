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
    /// Lot du 05/12 (152) :
    /// - Wiki : Star of Destruction.txt — une grosse mine lente qui traverse les blocs et éclate en éclairs à tête chercheuse,
    ///   un par ennemi touché (jusqu'à 16) ; frappe furtive : toujours 16 éclairs.
    /// - Wiki : Molten Amputator.txt — faux boomerang qui lâche des globes de lave sur les ennemis touchés ; frappe furtive : des
    ///   globes en vol et davantage à l'impact. Le clic droit (« focus » de Calamity) est neutralisé.
    /// Lot du 05/12 (153) :
    /// - Wiki : Spear of Destiny.txt — trois lances (−7°, 0°, +7°) : les deux extérieures visent les ennemis, celle du centre
    ///   est une Ichor Spear ; frappe furtive : les trois visent, traversent les blocs et deux ennemis de plus.
    /// - Wiki : Exorcism.txt — croix qui tombe, de plus en plus forte, et explose en éclair (plus fort près du centre) ; frappe
    ///   furtive (115 %) : chargée d'emblée, des étoiles tombent du ciel.
    /// - Wiki : Cinquedea.txt — dague qui tombe, traverse un ennemi ; frappe furtive : vise les ennemis après en avoir touché un.
    /// Lot du 05/12 (154) :
    /// - Wiki : Meteor Fist.txt — poing qui explose ; frappe furtive : ricoche d'ennemi en ennemi jusqu'à 4 fois.
    /// - Wiki : Deep Wounder.txt — hachette (Armor Crunch, Marked for Death) ; frappe furtive 50 % plus rapide avec traîne
    ///   d'eau, Crush Depth en plus.
    /// Lot du 05/12 (155) :
    /// - Wiki : Cranium Smasher.txt — disques qui roulent (traversent 4 ennemis), un sur 5 explosif ; frappe furtive (175 %) :
    ///   disque qui explose sur chaque ennemi, en traverse 9 et explose sur les blocs.
    /// - Wiki : Contaminated Bile.txt — flacon qui éclate en explosion de bile (75 %) ; frappe furtive : explosion plus grande
    ///   et plus longue.
    /// Lot du 05/12 (156) :
    /// - Wiki : Scourge of the Desert.txt — javelot qui accélère ; frappe furtive : traverse 19 ennemis, +20 % par ennemi touché.
    /// - Wiki : Stormfront Razor.txt — dague qui sème des étincelles ; frappe furtive plus rapide, beaucoup plus d'étincelles.
    /// Lot du 06/12 (157) :
    /// - Wiki : Brackish Flask.txt — (Whitewater dans Calamity) flacon qui éclate en eau saumâtre (8 jets et nuages à 50 %,
    ///   Venom + Poisoned 5 s) ; frappe furtive (85 %) : une lance d'Atlantis jaillit vers le haut (Venom + Poisoned 10 s).
    /// - Wiki : Duststorm in a Bottle.txt — bouteille qui éclate en nuages de poussière ; frappe furtive : deux fois plus de
    ///   nuages, plus durables. L'arme actuelle (tenue pour charger, sans furtivité ordinaire) est neutralisée.
    /// Lot du 06/12 (158) :
    /// - Wiki : Slick Cane.txt — (Walking Cane dans Calamity) canne balayée qui fait tomber des pièces à chaque coup ; frappe
    ///   furtive : 1 chance sur 15 d'y ajouter 1 à 3 or. Sans le bonus de vitesse de la Walking Cane.
    /// Lot du 06/12 (159) :
    /// - Wiki : Equanimity.txt — disque rapide qui revient (Confused) : éclats de lumière sur les ennemis touchés à l'aller,
    ///   éclats d'ombre à tête chercheuse au retour ; frappe furtive : les deux sortes à chaque fois.
    /// Lot du 06/12 (160) :
    /// - Wiki : Profaned Partisan.txt — lance qui traverse 5 ennemis et explose (Holy Flames 3 s) ; frappe furtive : petites
    ///   Profaned Spears qui l'accompagnent, rebondissent puis visent les ennemis.
    /// Lot du 06/12 (161) :
    /// - Wiki : Shard of Antumbra.txt — javelots consommables (pile de 9999) qui traversent tout en perdant la moitié de leurs
    ///   dégâts par ennemi, récupérés une fois sur deux ; frappe furtive (150 %) : étoiles à tête chercheuse.
    /// Lot du 06/12 (162) :
    /// - Wiki : Sealed Singularity.txt — flacon qui se brise en trou noir (5 s) qui attire les ennemis, et 3 éclats ; frappe
    ///   furtive (72 %) : trou noir de 8 s qui attire de plus loin et plus fort. L'arme actuelle (tenue pour charger) est
    ///   neutralisée comme le Duststorm in a Bottle.
    /// Lot du 06/12 (163) :
    /// - Wiki : Phantasmal Ruin.txt — lance fantôme qui laisse des âmes perdues (25 %, s'arrêtent sur les blocs) et éclate en
    ///   esprits fantasmagoriques (10 %) ; frappe furtive (122 %) : des clones de la lance à tête chercheuse à la place des âmes.
    /// Lot du 06/12 (164) :
    /// - Wiki : Supernova.txt — bombe qui tombe et explose en grande explosion, 3 ou 4 pointes (60 %) et 6 énergies à tête
    ///   chercheuse (50 %), débuffs Exo ; frappe furtive (108 %) : des énergies tout au long du vol. L'arme actuelle (tenue pour
    ///   charger, clic droit) est neutralisée.
    /// Lot du 06/12 (165) :
    /// - Wiki : Eclipse_s Fall.txt — javelot qui traverse tout et fait tomber 3 à 5 petites lances à chaque coup ; frappe
    ///   furtive : se plante 10 s dans l'ennemi et fait tomber des lances en continu.
    /// Lot du 06/12 (166) :
    /// - Wiki : Dynamic Pursuer.txt — disque rapide qui revient en accélérant et lance des éclairs (25 %, petite zone
    ///   d'effet) ; frappe furtive (15 % des dégâts, 120 % de la vitesse) : ricoche 4 fois, explosion de plasma, lasers au retour.
    /// </summary>
    public class FullFandomRefontesRogue : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<Glaive>() || entity.type == ModContent.ItemType<BlazingStar>()
            || entity.type == ModContent.ItemType<ToxicantTwister>() || entity.type == ModContent.ItemType<StarofDestruction>()
            || entity.type == ModContent.ItemType<MoltenAmputator>() || entity.type == ModContent.ItemType<SpearofDestiny>()
            || entity.type == ModContent.ItemType<Exorcism>() || entity.type == ModContent.ItemType<Cinquedea>()
            || entity.type == ModContent.ItemType<MeteorFist>() || entity.type == ModContent.ItemType<DeepWounder>()
            || entity.type == ModContent.ItemType<CraniumSmasher>() || entity.type == ModContent.ItemType<ContaminatedBile>()
            || entity.type == ModContent.ItemType<ScourgeoftheDesert>() || entity.type == ModContent.ItemType<StormfrontRazor>()
            || entity.type == ModContent.ItemType<Whitewater>() || entity.type == ModContent.ItemType<DuststormInABottle>()
            || entity.type == ModContent.ItemType<WalkingCane>() || entity.type == ModContent.ItemType<Equanimity>()
            || entity.type == ModContent.ItemType<ProfanedPartisan>() || entity.type == ModContent.ItemType<ShardofAntumbra>()
            || entity.type == ModContent.ItemType<SealedSingularity>() || entity.type == ModContent.ItemType<PhantasmalRuin>() || entity.type == ModContent.ItemType<Supernova>() || entity.type == ModContent.ItemType<EclipsesFall>() || entity.type == ModContent.ItemType<DynamicPursuer>());

        /// <summary>Multiplicateurs furtifs de 2.0.1.005 (dégâts, vitesse).</summary>
        private static (float damage, float velocity) OldStealth(int type)
        {
            if (type == ModContent.ItemType<Glaive>())
                return (1f, 1.8f);
            if (type == ModContent.ItemType<BlazingStar>())
                return (1.55f, 1f);
            if (type == ModContent.ItemType<ToxicantTwister>())
                return (1.35f, 1f);
            if (type == ModContent.ItemType<StarofDestruction>())
                return (0.8f, 1f);
            if (type == ModContent.ItemType<MoltenAmputator>())
                return (1.07f, 1f);
            if (type == ModContent.ItemType<Exorcism>())
                return (1.15f, 1f);
            if (type == ModContent.ItemType<DeepWounder>())
                return (1f, 1.5f);
            if (type == ModContent.ItemType<CraniumSmasher>())
                return (1.75f, 1f);
            if (type == ModContent.ItemType<StormfrontRazor>())
                return (1.1f, 1.6f);
            if (type == ModContent.ItemType<Whitewater>())
                return (0.85f, 1f);
            if (type == ModContent.ItemType<ShardofAntumbra>())
                return (1.5f, 1f);
            if (type == ModContent.ItemType<SealedSingularity>())
                return (0.72f, 1f);
            if (type == ModContent.ItemType<PhantasmalRuin>())
                return (1.22f, 1f);
            if (type == ModContent.ItemType<Supernova>())
                return (1.08f, 1f);
            if (type == ModContent.ItemType<DynamicPursuer>())
                return (0.15f, 1.2f);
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
            else if (item.type == ModContent.ItemType<StarofDestruction>())
                item.shoot = ModContent.ProjectileType<LegacyDestructionStar>();
            else if (item.type == ModContent.ItemType<MoltenAmputator>())
            {
                item.shoot = ModContent.ProjectileType<LegacyMoltenAmputator>();
                item.UseSound = Terraria.ID.SoundID.Item1;
            }
            else if (item.type == ModContent.ItemType<SpearofDestiny>())
            {
                item.shoot = ModContent.ProjectileType<LegacySpearofDestiny>();
                item.UseSound = Terraria.ID.SoundID.Item1;
            }
            else if (item.type == ModContent.ItemType<Exorcism>())
            {
                item.shoot = ModContent.ProjectileType<LegacyExorcism>();
                item.UseSound = Terraria.ID.SoundID.Item1;
            }
            else if (item.type == ModContent.ItemType<Cinquedea>())
                item.shoot = ModContent.ProjectileType<LegacyCinquedea>();
            else if (item.type == ModContent.ItemType<MeteorFist>())
                item.shoot = ModContent.ProjectileType<LegacyMeteorFist>();
            else if (item.type == ModContent.ItemType<DeepWounder>())
                item.shoot = ModContent.ProjectileType<LegacyDeepWounder>();
            else if (item.type == ModContent.ItemType<CraniumSmasher>())
                item.shoot = ModContent.ProjectileType<LegacyCraniumDisk>();
            else if (item.type == ModContent.ItemType<ContaminatedBile>())
                item.shoot = ModContent.ProjectileType<LegacyContaminatedBile>();
            else if (item.type == ModContent.ItemType<ScourgeoftheDesert>())
                item.shoot = ModContent.ProjectileType<LegacyScourgeoftheDesert>();
            else if (item.type == ModContent.ItemType<StormfrontRazor>())
                item.shoot = ModContent.ProjectileType<LegacyStormfrontRazor>();
            else if (item.type == ModContent.ItemType<Whitewater>())
            {
                item.shoot = ModContent.ProjectileType<LegacyBrackishFlask>();
                item.UseSound = Terraria.ID.SoundID.Item106;
            }
            else if (item.type == ModContent.ItemType<DuststormInABottle>())
            {
                item.shoot = ModContent.ProjectileType<LegacyDuststormBottle>();
                item.channel = false;
            }
            else if (item.type == ModContent.ItemType<WalkingCane>())
            {
                item.shoot = ModContent.ProjectileType<LegacySlickCane>();
                item.useStyle = Terraria.ID.ItemUseStyleID.Swing;
                item.shootSpeed = 22f;
            }
            else if (item.type == ModContent.ItemType<Equanimity>())
                item.shoot = ModContent.ProjectileType<LegacyEquanimity>();
            else if (item.type == ModContent.ItemType<ProfanedPartisan>())
                item.shoot = ModContent.ProjectileType<LegacyProfanedPartisan>();
            else if (item.type == ModContent.ItemType<ShardofAntumbra>())
            {
                item.shoot = ModContent.ProjectileType<LegacyAntumbraShard>();
                item.consumable = true;
                item.maxStack = 9999;
            }
            else if (item.type == ModContent.ItemType<SealedSingularity>())
            {
                item.shoot = ModContent.ProjectileType<LegacySealedSingularity>();
                item.channel = false;
                item.UseSound = Terraria.ID.SoundID.Item106;
            }
            else if (item.type == ModContent.ItemType<PhantasmalRuin>())
                item.shoot = ModContent.ProjectileType<LegacyPhantasmalRuin>();
            else if (item.type == ModContent.ItemType<Supernova>())
            {
                item.shoot = ModContent.ProjectileType<LegacySupernovaBomb>();
                item.channel = false;
                item.UseSound = Terraria.ID.SoundID.Item15;
            }
            else if (item.type == ModContent.ItemType<EclipsesFall>())
                item.shoot = ModContent.ProjectileType<LegacyEclipsesFall>();
            else if (item.type == ModContent.ItemType<DynamicPursuer>())
                item.shoot = ModContent.ProjectileType<LegacyDynamicPursuer>();
        }

        // Autant de boomerangs en vol que d'exemplaires dans la pile ; Supernova : pas de clic droit (charge de l'arme actuelle)
        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<Supernova>())
                return player.altFunctionUse != 2;
            return item.type != ModContent.ItemType<Glaive>() && item.type != ModContent.ItemType<BlazingStar>()
                || player.ownedProjectileCounts[item.shoot] < item.stack;
        }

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
            if (item.type == ModContent.ItemType<SpearofDestiny>())
            {
                // Trois lances ; celle du centre est une Ichor Spear, sauf en frappe furtive
                for (int angle = -7; angle <= 7; angle += 7)
                {
                    int spear = angle != 0 || stealth ? item.shoot : ModContent.ProjectileType<LegacyIchorSpear>();
                    Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(MathHelper.ToRadians(angle)), spear, damage, knockback, player.whoAmI)
                        .Calamity().stealthStrike = stealth;
                }
                return false;
            }
            // Exorcism : ai[0] = charge (1, ou 2 en frappe furtive), ai[1] = dégâts de base ; Cinquedea : ai[1] = 1 en frappe furtive
            float ai0 = 0f, ai1 = 0f;
            if (item.type == ModContent.ItemType<Exorcism>())
            {
                ai0 = stealth ? 2f : 1f;
                ai1 = damage;
            }
            else if (item.type == ModContent.ItemType<Cinquedea>() && stealth)
                ai1 = 1f;
            else if (item.type == ModContent.ItemType<MeteorFist>() && stealth)
                ai1 = 4f;
            else if (item.type == ModContent.ItemType<StormfrontRazor>())
                ai1 = stealth ? 10f : 1f;
            else if (item.type == ModContent.ItemType<WalkingCane>())
                ai0 = Main.rand.NextFloat() * item.shootSpeed * 0.75f * player.direction; // amplitude du balayage
            int shoot = item.shoot;
            if (item.type == ModContent.ItemType<CraniumSmasher>())
            {
                // Frappe furtive : disque furtif ; sinon un disque explosif sur 5, à 125 % des dégâts
                if (stealth)
                    shoot = ModContent.ProjectileType<LegacyCraniumStealth>();
                else if (Main.rand.NextBool(5))
                {
                    shoot = ModContent.ProjectileType<LegacyCraniumExplosive>();
                    damage = (int)(damage * 1.25f);
                }
            }
            else if (item.type == ModContent.ItemType<EclipsesFall>() && stealth)
                shoot = ModContent.ProjectileType<LegacyEclipsesStealth>();
            Projectile proj = Projectile.NewProjectileDirect(source, position, velocity, shoot, damage, knockback, player.whoAmI, ai0, ai1);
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

    /// <summary>
    /// Molten Amputator en Full Fandom : le clic droit de l'arme actuelle (« focus », qui consomme la furtivité) n'existe pas
    /// en 2.0.1.005 ; on efface le clic droit lu par Calamity (PreUpdate) avant l'utilisation de l'objet (HoldItem).
    /// Duststorm in a Bottle, Sealed Singularity, Supernova : l'arme actuelle remet la furtivité à zéro (HoldItem) tant que son
    /// projectile tenu n'existe pas ; on compte un projectile pour ce test (le compte est refait à chaque mise à jour du joueur).
    /// Slick Cane : pas de bonus de vitesse (+20 % de Calamity quand on tient la Walking Cane, retiré après lui).
    /// </summary>
    public class FullFandomRefontesRoguePlayer : ModPlayer
    {
        public override void PostUpdateMiscEffects()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<WalkingCane>())
                Player.moveSpeed -= WalkingCane.MoveSpeedBoost;
        }

        public override bool PreItemCheck()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<MoltenAmputator>())
                Player.Calamity().mouseRight = false;
            if (FandomMode.IsFull && (Player.HeldItem.type == ModContent.ItemType<DuststormInABottle>() || Player.HeldItem.type == ModContent.ItemType<SealedSingularity>()
                || Player.HeldItem.type == ModContent.ItemType<Supernova>()))
            {
                int shoot = Player.HeldItem.shoot;
                Player.ownedProjectileCounts[shoot] = System.Math.Max(1, Player.ownedProjectileCounts[shoot]);
            }
            return true;
        }
    }

    /// <summary>
    /// Wiki : Elephant Killer.txt — (lot du 06/12, 167) en Full Fandom, l'Elephant Killer de 2.0.1.005 : pistolet sans classe
    /// de la famille du Magnum (<see cref="Content.Legacy.Items.Weapons.Typeless.FiniteUseGun"/>) qui tire des Magnum Rounds,
    /// 3 tirs seulement par combat de boss, coups critiques fixes (66 %). Calamity en a fait une arme Rogue lancée (clic
    /// droit pour tirer) : en Full Fandom, l'objet de Calamity est transformé (classe, munitions, tir, infobulle de la page) ;
    /// Calamity++ garde l'arme actuelle. Stats : WikiStats ({{mode}} de la page).
    /// </summary>
    public class FullFandomElephantKiller : GlobalItem
    {
        public int TimesUsed;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && entity.type == ModContent.ItemType<ElephantKiller>();

        public override void SetDefaults(Item item)
        {
            item.DamageType = DamageClass.Default;
            item.useStyle = Terraria.ID.ItemUseStyleID.Shoot;
            item.noUseGraphic = false;
            item.noMelee = true;
            item.autoReuse = true;
            item.UseSound = Terraria.ID.SoundID.Item41;
            // Le tir réel est celui de la munition (MagnumRound) ; Item.shoot ne sert qu'au test de l'arme actuelle
            // (CanUseItem : aucun projectile Item.shoot du joueur en vol), d'où une balle ordinaire qu'elle ne tire jamais.
            item.shoot = Terraria.ID.ProjectileID.Bullet;
            item.useAmmo = ModContent.ItemType<Content.Legacy.Items.Ammo.MagnumRounds>();
        }

        public override void ModifyWeaponCrit(Item item, Player player, ref float crit) => crit = 66f;

        // Pas de clic droit (tir de l'arme actuelle) ; 3 tirs par combat de boss
        public override bool CanUseItem(Item item, Player player) =>
            player.altFunctionUse != 2 && (!CalamityMod.CalPlayer.CalamityPlayer.areThereAnyDamnBosses || TimesUsed < Content.Legacy.Items.Weapons.Typeless.FiniteUseGun.UsesPerBoss);

        public override void UpdateInventory(Item item, Player player)
        {
            if (!CalamityMod.CalPlayer.CalamityPlayer.areThereAnyDamnBosses)
                TimesUsed = 0;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (CalamityMod.CalPlayer.CalamityPlayer.areThereAnyDamnBosses)
            {
                foreach (Item other in player.inventory)
                    if (other.type == item.type && other.TryGetGlobalItem(out FullFandomElephantKiller gun))
                        gun.TimesUsed++;
            }
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false;
        }

        public override Vector2? HoldoutOffset(int type) => new Vector2(-5f, 0f);

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            string[] lines = Language.GetTextValue("Mods.CalamityFandom.FullFandomRefontes.ElephantKiller.Tooltip").Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }
}
