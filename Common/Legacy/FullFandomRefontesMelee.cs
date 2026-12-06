using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Melee;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Weapons.Melee;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Armes de mêlée que Calamity a refaites après 2.0.1.005 : même règle que <see cref="FullFandomRefontes"/> (Full Fandom
    /// seulement, fonctionnement de 2.0.1.005 que décrit la page ; Calamity++ garde l'arme actuelle ; stats : WikiStats).
    /// Projectiles dans Content/Legacy/Projectiles/Melee/LegacyMeleeRefontes1206.cs. Infobulle de la page.
    /// Lot du 06/12 (168) :
    /// - Wiki : Abyss Blade.txt — épée (plus d'épée lancée) qui tire des tridents courts (67 % des dégâts, Crush Depth 2 s,
    ///   explosent) ; l'épée inflige Crush Depth 5 s.
    /// - Wiki : Depth Crusher.txt — marteau (70 %) qu'on balance, Crush Depth 3 s ; clic droit : sans casser les murs.
    /// Lot du 06/12 (169) :
    /// - Wiki : Basher.txt — épée qu'on balance (plus de projectile tenu ni de clic droit), Irradiated 5 s.
    /// Lot du 06/12 (170) :
    /// - Wiki : Fallen Paladin_s Hammer.txt — marteau-boomerang à courte portée qui traverse les blocs, Brimstone Flames 4 s,
    ///   petite explosion (On Fire! 3 s) à chaque coup.
    /// - Wiki : Galaxy Smasher.txt — marteau-boomerang très rapide, God Slayer Inferno 8 s et 5 lasers Nebula à chaque coup.
    /// Lot du 06/12 (171) :
    /// - Wiki : Feralthorn Claymore.txt — deux piliers d'épines sortent du sol près du joueur à chaque coup (une épine lancée
    ///   depuis l'ennemi chez Calamity), Venom 5 s.
    /// - Wiki : Mantis Claws.txt — griffes qu'on balance très vite (plus de projectile tenu ni de clic droit), petite
    ///   explosion visuelle à chaque coup.
    /// Lot du 06/12 (172) :
    /// - Wiki : Greentide.txt — épée sans projectile ; à chaque coup, des dents tombent du ciel vers le curseur (Poisoned et
    ///   Venom 5 s).
    /// - Wiki : Hellkite.txt — grande épée qu'on balance (plus d'épée tenue ni de clic droit) ; geyser de flammes sur chaque
    ///   ennemi touché (100 % des dégâts de base), On Fire! 5 s.
    /// Lot du 06/12 (173) :
    /// - Wiki : Mirror Blade.txt — épée qu'on balance (plus d'épée tenue ni de clic droit) qui tire des éclats s'incurvant
    ///   vers le joueur ; chaque coup d'épée fixe ses dégâts à dégâts de base + dégâts de contact de l'ennemi (750 au plus).
    /// Lot du 06/12 (174) : épées qu'on balance (plus de lame lancée ni de posture au clic droit) ; coups critiques : explosion
    /// d'ombre sur la cible (dégâts directs) ; On Fire! et Shadowflame.
    /// - Wiki : Forbidden Oathblade.txt — une faux démoniaque.
    /// - Wiki : True Forbidden Oathblade.txt — trois faux à 50 % des dégâts (ExaltedOathblade chez Calamity).
    /// - Wiki : Devil_s Devastation.txt — trois grandes faux et trois fourches qui montent de sous l'écran vers le curseur.
    /// Lot du 06/12 (175) :
    /// - Wiki : Gilded Proboscis.txt — lance (plus d'épée tenue ni de clic droit) qui rend 1 PV par coup.
    /// - Wiki : Insidious Impaler.txt — lance (plus de harpon lancé) qui lance un harpon collant et explosif.
    /// - Wiki : Lacerator.txt — yoyo sans scie de sang : chaque coup accélère la régénération naturelle.
    /// Lot du 06/12 (176) : épées balancées classiques (plus de grand coup ralenti ni de projectiles au coup d'épée).
    /// - Wiki : Greatsword of Judgement.txt — orbe blanche qui tire des orbes de côté puis laisse une pluie blanche 10 s.
    /// - Wiki : Greatsword of Blah.txt — épée arc-en-ciel, même principe, pluie arc-en-ciel 20 s (Orderbringer chez Calamity).
    /// Lot du 06/12 (177) :
    /// - Wiki : Crescent Moon.txt — fléau de 2.0.1.005 qui laisse des lunes chercheuses (40 % des dégâts).
    /// - Wiki : Evil Smasher.txt — marteau-épée balancé (plus d'arme tenue) : +10 % de dégâts, vitesse et recul par ennemi tué
    ///   (10 fois au plus), perdu en changeant d'objet, -1 quand on est touché ; tombe d'un autel démoniaque sur trois.
    /// Lot du 06/12 (178) :
    /// - Wiki : Excelsus.txt — épée balancée (plus d'épée tenue) qui lance trois lames tournoyantes (principale, bleue, rose)
    ///   et fait jaillir une fontaine de cinq lasers sur l'ennemi frappé (MawOfInfinity chez Calamity).
    /// Lot du 06/12 (179) :
    /// - Wiki : Neptune_s Bounty.txt — épée balancée (plus de trident lancé) qui tire un trident semant de petits tridents
    ///   chercheurs ; Crush Depth 5 s.
    /// - Wiki : Oblivion.txt, Pandemic.txt — yoyos de 2.0.1.005 qui tirent des lasers de soufre / des Plague Seekers.
    /// Lot du 06/12 (180) :
    /// - Wiki : The Mutilator.txt — grande épée balancée (plus d'épée tenue à jauge) : coup sur un ennemi sous 20 % de vie =
    ///   « bloodsplosion » qui fait tomber des cœurs.
    /// - Wiki : The Obliterator.txt — yoyo de 2.0.1.005 qui tire des lasers Nebula par ses quatre coins.
    /// - Wiki : Tumbleweed.txt — fléau de 2.0.1.005 qui lâche un buisson roulant au premier ennemi touché.
    /// Lot du 06/12 (181) :
    /// - Wiki : Tyrant Yharim_s Ultisword.txt — épée qui tire une Blazing Phantom Blade chercheuse (Blighted Cleaver chez
    ///   Calamity) ; l'épée inflige Poisoned 5 s et Venom 2,5 s.
    /// - Wiki : True Tyrant_s Ultisword.txt — une lame au hasard par coup : Blazing Phantom, Hyper ou Sunlight Blade
    ///   (Defiled Greatsword) ; mêmes débuffs. Tyrant's Fury : Content/Legacy/Buffs/StatBuffs/TyrantsFury.cs (deux modes).
    /// </summary>
    public class FullFandomRefontesMelee : GlobalItem
    {
        public const int DepthCrusherHammer = 70;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<AbyssBlade>() || entity.type == ModContent.ItemType<DepthCrusher>()
            || entity.type == ModContent.ItemType<Basher>() || entity.type == ModContent.ItemType<FallenPaladinsHammer>()
            || entity.type == ModContent.ItemType<GalaxySmasher>() || entity.type == ModContent.ItemType<FeralthornClaymore>()
            || entity.type == ModContent.ItemType<MantisClaws>() || entity.type == ModContent.ItemType<Greentide>()
            || entity.type == ModContent.ItemType<Hellkite>() || entity.type == ModContent.ItemType<MirrorBlade>()
            || IsOathblade(entity.type) || entity.type == ModContent.ItemType<GildedProboscis>()
            || entity.type == ModContent.ItemType<InsidiousImpaler>() || entity.type == ModContent.ItemType<Lacerator>()
            || entity.type == ModContent.ItemType<GreatswordofJudgement>() || entity.type == ModContent.ItemType<Orderbringer>()
            || entity.type == ModContent.ItemType<CrescentMoon>() || entity.type == ModContent.ItemType<EvilSmasher>()
            || entity.type == ModContent.ItemType<MawOfInfinity>() || entity.type == ModContent.ItemType<NeptunesBounty>()
            || entity.type == ModContent.ItemType<Oblivion>() || entity.type == ModContent.ItemType<Pandemic>()
            || entity.type == ModContent.ItemType<TheMutilator>() || entity.type == ModContent.ItemType<TheObliterator>()
            || entity.type == ModContent.ItemType<Tumbleweed>() || IsUltisword(entity.type));

        /// <summary>Tyrant Yharim's Ultisword (BlightedCleaver) et True Tyrant's Ultisword (DefiledGreatsword).</summary>
        public static bool IsUltisword(int type) => type == ModContent.ItemType<BlightedCleaver>() || type == ModContent.ItemType<DefiledGreatsword>();

        public const int EvilSmasherMaxBoost = 10;

        /// <summary>Lance de 2.0.1.005 (useStyle Shoot, projectile tenu qui avance puis revient).</summary>
        private static void Spear(Item item, int projectile, float speed)
        {
            item.useStyle = ItemUseStyleID.Shoot;
            item.noMelee = true;
            item.noUseGraphic = true;
            item.useTurn = true;
            item.channel = false;
            item.autoReuse = true;
            item.UseSound = SoundID.Item1;
            item.shoot = projectile;
            item.shootSpeed = speed;
        }

        /// <summary>Forbidden Oathblade, True Forbidden Oathblade (ExaltedOathblade) et Devil's Devastation.</summary>
        public static bool IsOathblade(int type) => type == ModContent.ItemType<ForbiddenOathblade>()
            || type == ModContent.ItemType<ExaltedOathblade>() || type == ModContent.ItemType<DevilsDevastation>();

        public const int MirrorBladeMaxDamage = 750;

        /// <summary>Épée ou outil qu'on balance (2.0.1.005) à la place d'une arme lancée ou tenue.</summary>
        private static void Swing(Item item)
        {
            item.useStyle = ItemUseStyleID.Swing;
            item.noMelee = false;
            item.noUseGraphic = false;
            item.useTurn = true;
            item.channel = false;
            item.UseSound = SoundID.Item1;
            item.shoot = ProjectileID.None;
            item.shootSpeed = 0f;
        }

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<AbyssBlade>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyDepthOrb>();
                item.shootSpeed = 9f;
            }
            else if (item.type == ModContent.ItemType<DepthCrusher>())
            {
                Swing(item);
                item.hammer = DepthCrusherHammer;
            }
            else if (item.type == ModContent.ItemType<Basher>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.scale = 1.05f;
            }
            else if (item.type == ModContent.ItemType<FallenPaladinsHammer>())
                item.shoot = ModContent.ProjectileType<LegacyFallenPaladinsHammer>();
            else if (item.type == ModContent.ItemType<GalaxySmasher>())
                item.shoot = ModContent.ProjectileType<LegacyGalaxySmasher>();
            else if (item.type == ModContent.ItemType<MantisClaws>() || item.type == ModContent.ItemType<Greentide>() || item.type == ModContent.ItemType<Hellkite>())
                Swing(item);
            else if (item.type == ModContent.ItemType<MirrorBlade>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.shoot = ModContent.ProjectileType<LegacyMirrorBlast>();
                item.shootSpeed = 9f;
            }
            else if (item.type == ModContent.ItemType<GildedProboscis>())
            {
                Spear(item, ModContent.ProjectileType<LegacyGildedProboscis>(), 13f);
                item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            }
            else if (item.type == ModContent.ItemType<InsidiousImpaler>())
            {
                Spear(item, ModContent.ProjectileType<LegacyInsidiousImpaler>(), 5f);
                item.DamageType = DamageClass.Melee;
            }
            else if (item.type == ModContent.ItemType<Lacerator>())
                item.shoot = ModContent.ProjectileType<LegacyLaceratorYoyo>();
            else if (item.type == ModContent.ItemType<NeptunesBounty>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyNeptuneOrb>();
                item.shootSpeed = 12f;
            }
            else if (item.type == ModContent.ItemType<TheMutilator>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.scale = 1.5f;
            }
            else if (item.type == ModContent.ItemType<TheObliterator>())
                item.shoot = ModContent.ProjectileType<LegacyObliteratorYoyo>();
            else if (item.type == ModContent.ItemType<Tumbleweed>())
                item.shoot = ModContent.ProjectileType<LegacyTumbleweedFlail>();
            else if (IsUltisword(item.type))
                item.shoot = ModContent.ProjectileType<LegacyBlazingPhantomBlade>();
            else if (item.type == ModContent.ItemType<Oblivion>())
                item.shoot = ModContent.ProjectileType<LegacyOblivionYoyo>();
            else if (item.type == ModContent.ItemType<Pandemic>())
                item.shoot = ModContent.ProjectileType<LegacyPandemicYoyo>();
            else if (item.type == ModContent.ItemType<MawOfInfinity>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyExcelsusMain>();
                item.shootSpeed = 12f;
            }
            else if (item.type == ModContent.ItemType<CrescentMoon>())
                item.shoot = ModContent.ProjectileType<LegacyCrescentMoonFlail>();
            else if (item.type == ModContent.ItemType<EvilSmasher>())
            {
                Swing(item);
                item.DamageType = DamageClass.Melee;
                item.scale = 2f;
            }
            else if (item.type == ModContent.ItemType<GreatswordofJudgement>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyJudgementOrb>();
                item.shootSpeed = 10f;
            }
            else if (item.type == ModContent.ItemType<Orderbringer>())
            {
                Swing(item);
                item.shoot = ModContent.ProjectileType<LegacyJudgementBlah>();
                item.shootSpeed = 6f;
            }
            else if (IsOathblade(item.type))
            {
                Swing(item);
                item.crit = 0;
                if (item.type == ModContent.ItemType<ForbiddenOathblade>())
                {
                    item.scale = 1.5f;
                    item.shoot = ModContent.ProjectileType<LegacyForbiddenScythe>();
                    item.shootSpeed = 10f;
                }
                else if (item.type == ModContent.ItemType<ExaltedOathblade>())
                {
                    item.shoot = ModContent.ProjectileType<LegacyForbiddenScythe>();
                    item.shootSpeed = 3f;
                }
                else
                {
                    item.shoot = ModContent.ProjectileType<LegacyOathblade>();
                    item.shootSpeed = 28f;
                }
            }
        }

        // Depth Crusher : clic droit pour frapper sans casser les murs
        public override bool AltFunctionUse(Item item, Player player) => item.type == ModContent.ItemType<DepthCrusher>();

        public override bool CanUseItem(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<DepthCrusher>())
                item.hammer = player.altFunctionUse == 2 ? 0 : DepthCrusherHammer;
            // Mantis Claws : pas de clic droit (charge de l'arme actuelle)
            if (item.type == ModContent.ItemType<MantisClaws>() || item.type == ModContent.ItemType<Hellkite>() || item.type == ModContent.ItemType<MirrorBlade>())
                return player.altFunctionUse != 2;
            // Lances : une seule à la fois (2.0.1.005) ; Gilded Proboscis : pas de clic droit
            if (item.type == ModContent.ItemType<GildedProboscis>() || item.type == ModContent.ItemType<InsidiousImpaler>())
                return player.altFunctionUse != 2 && player.ownedProjectileCounts[item.shoot] <= 0;
            return true;
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ModContent.ItemType<AbyssBlade>())
            {
                Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.67f), knockback, player.whoAmI);
                return false;
            }
            // True Forbidden Oathblade : trois faux (-8°, 0°, 8°) à 50 % ; Devil's Devastation : trois faux à 100 % et trois fourches
            if (item.type == ModContent.ItemType<ExaltedOathblade>() || item.type == ModContent.ItemType<DevilsDevastation>())
            {
                bool devil = item.type == ModContent.ItemType<DevilsDevastation>();
                for (int angle = -8; angle <= 8; angle += 8)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(angle)), type, devil ? damage : damage / 2, knockback, player.whoAmI);
                if (devil)
                    DevilsPitchforks(item, player, source, damage, knockback);
                return false;
            }
            // Ultiswords : une Blazing Phantom Blade ; True Tyrant's Ultisword : une des trois lames au hasard, une mise à jour
            // de plus (les armes actuelles tirent plusieurs vagues depuis le joueur)
            if (IsUltisword(item.type))
            {
                if (item.type == ModContent.ItemType<DefiledGreatsword>())
                {
                    int[] blades = [ModContent.ProjectileType<LegacyBlazingPhantomBlade>(), ModContent.ProjectileType<LegacyHyperBlade>(), ModContent.ProjectileType<LegacySunlightBlade>()];
                    int proj = Projectile.NewProjectile(source, position, velocity, blades[Main.rand.Next(3)], damage, knockback, player.whoAmI, 1f);
                    if (proj.WithinBounds(Main.maxProjectiles))
                        Main.projectile[proj].extraUpdates += 1;
                }
                else
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                return false;
            }
            // Excelsus : trois lames (principale, bleue, rose) à vitesse légèrement aléatoire
            if (item.type == ModContent.ItemType<MawOfInfinity>())
            {
                int[] blades = [ModContent.ProjectileType<LegacyExcelsusMain>(), ModContent.ProjectileType<LegacyExcelsusBlue>(), ModContent.ProjectileType<LegacyExcelsusPink>()];
                foreach (int blade in blades)
                    Projectile.NewProjectile(source, position, velocity + new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), Main.rand.NextFloat(-1.5f, 1.5f)), blade, damage, knockback, player.whoAmI);
                return false;
            }
            // Insidious Impaler : la lance (le Shoot de l'arme actuelle lance le harpon de 2.2.2) ; Greatswords : le Shoot des
            // armes actuelles ne tire rien (leurs vagues partent pendant le coup)
            if (item.type == ModContent.ItemType<InsidiousImpaler>() || item.type == ModContent.ItemType<GreatswordofJudgement>()
                || item.type == ModContent.ItemType<Orderbringer>())
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                return false;
            }
            // Mirror Blade : un éclat (le Shoot de l'arme actuelle, qui gère son bouclier d'éclats, n'est pas appelé)
            if (item.type == ModContent.ItemType<MirrorBlade>())
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
                return false;
            }
            return true;
        }

        public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
        {
            if (item.type == ModContent.ItemType<MantisClaws>() && Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 33);
            if (item.type == ModContent.ItemType<Greentide>() && Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, Main.rand.NextBool() ? 33 : 89);
            if (item.type == ModContent.ItemType<Hellkite>() && Main.rand.NextBool(4))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 174);
            if (IsOathblade(item.type) && Main.rand.NextBool(3))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 173);
            if (IsUltisword(item.type) && Main.rand.NextBool(5))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 106);
            if ((item.type == ModContent.ItemType<AbyssBlade>() || item.type == ModContent.ItemType<DepthCrusher>()
                || item.type == ModContent.ItemType<NeptunesBounty>()) && Main.rand.NextBool(3))
                Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, 33);
        }

        // Evil Smasher : +10 % de vitesse, de dégâts et de recul par cran
        private static float EvilSmasherBonus(Item item, Player player) =>
            item.type == ModContent.ItemType<EvilSmasher>() ? 1f + player.GetModPlayer<FullFandomRefontesMeleePlayer>().EvilSmasherBoost * 0.1f : 1f;

        public override float UseSpeedMultiplier(Item item, Player player) => EvilSmasherBonus(item, player);

        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage) => damage *= EvilSmasherBonus(item, player);

        public override void ModifyWeaponKnockback(Item item, Player player, ref StatModifier knockback) => knockback *= EvilSmasherBonus(item, player);

        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.type == ModContent.ItemType<MawOfInfinity>() && player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(item), target.Center, Vector2.Zero, ModContent.ProjectileType<LegacyLaserFountain>(), 0, 0f, player.whoAmI);
            if (item.type == ModContent.ItemType<NeptunesBounty>())
                target.AddBuff(ModContent.BuffType<CrushDepth>(), 300);
            if (IsUltisword(item.type))
            {
                target.AddBuff(BuffID.Poisoned, 300);
                target.AddBuff(BuffID.Venom, 150);
            }
            if (item.type == ModContent.ItemType<TheMutilator>() && target.life <= target.lifeMax * 0.2f && target.canGhostHeal)
                Bloodsplosion(player, target);
            if (item.type == ModContent.ItemType<EvilSmasher>() && target.life <= 0)
            {
                var modPlayer = player.GetModPlayer<FullFandomRefontesMeleePlayer>();
                modPlayer.EvilSmasherBoost = Math.Min(EvilSmasherMaxBoost, modPlayer.EvilSmasherBoost + 1);
            }
            if (IsOathblade(item.type))
            {
                bool forbidden = item.type == ModContent.ItemType<ForbiddenOathblade>();
                int fire = forbidden ? 240 : 300;
                int shadow = forbidden ? 120 : 150;
                target.AddBuff(BuffID.ShadowFlame, hit.Crit ? shadow * 3 : shadow);
                target.AddBuff(BuffID.OnFire, hit.Crit ? fire * 3 : fire);
                if (hit.Crit)
                {
                    // Explosion : 200 % (Forbidden : dégâts de mêlée du joueur, code ; True : dégâts de base, page) ou 400 % des
                    // dégâts de base (Devil's Devastation, page), sans critique ni recul
                    int burst = forbidden ? player.CalcIntDamage<MeleeDamageClass>(2 * item.damage)
                        : item.type == ModContent.ItemType<ExaltedOathblade>() ? 2 * item.damage : 4 * item.damage;
                    player.ApplyDamageToNPC(target, burst, 0f, 0, false);
                    ShadowflameBurst(target);
                }
            }
            // Mirror Blade (2.0.1.005) : dégâts de l'arme = dégâts de base + dégâts de contact de l'ennemi touché, 750 au plus
            // (jusqu'au prochain coup ; base = valeur de l'infobox, WikiStats)
            if (item.type == ModContent.ItemType<MirrorBlade>())
            {
                int baseDamage = ContentSamples.ItemsByType[item.type].damage;
                item.damage = Math.Clamp(target.damage + baseDamage, baseDamage, Math.Max(baseDamage, MirrorBladeMaxDamage));
            }
            if (item.type == ModContent.ItemType<FallenPaladinsHammer>() || item.type == ModContent.ItemType<GalaxySmasher>())
                return;
            if (item.type == ModContent.ItemType<FeralthornClaymore>())
            {
                target.AddBuff(BuffID.Venom, 300);
                FeralthornThorns(item, player, damageDone);
                return;
            }
            if (item.type == ModContent.ItemType<MantisClaws>())
            {
                MantisExplosion(item, player, target.Center);
                return;
            }
            if (item.type == ModContent.ItemType<Greentide>())
            {
                GreentideTeeth(item, player, 3);
                return;
            }
            if (item.type == ModContent.ItemType<Hellkite>())
            {
                target.AddBuff(BuffID.OnFire, 300);
                HellkiteGeyser(item, player, target);
                return;
            }
            if (item.type == ModContent.ItemType<Basher>())
                target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.Irradiated>(), 300);
            else
                target.AddBuff(ModContent.BuffType<CrushDepth>(), item.type == ModContent.ItemType<AbyssBlade>() ? 300 : 180);
        }

        public override void OnHitPvp(Item item, Player player, Player target, Player.HurtInfo hurtInfo)
        {
            if (item.type == ModContent.ItemType<FeralthornClaymore>())
            {
                target.AddBuff(BuffID.Venom, 300);
                FeralthornThorns(item, player, hurtInfo.Damage);
            }
            if (item.type == ModContent.ItemType<MantisClaws>())
                MantisExplosion(item, player, target.Center);
            if (item.type == ModContent.ItemType<Greentide>())
                GreentideTeeth(item, player, 4);
            if (item.type == ModContent.ItemType<MawOfInfinity>() && player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(item), target.Center, Vector2.Zero, ModContent.ProjectileType<LegacyLaserFountain>(), 0, 0f, player.whoAmI);
            if (item.type == ModContent.ItemType<NeptunesBounty>())
                target.AddBuff(ModContent.BuffType<CrushDepth>(), 300);
            if (IsUltisword(item.type))
            {
                target.AddBuff(BuffID.Poisoned, 300);
                target.AddBuff(BuffID.Venom, 150);
            }
            // Oathblades : Shadowflame (débuff de Calamity pour les joueurs) et On Fire! (pas de coup critique en JcJ dans 1.4.4)
            if (IsOathblade(item.type))
            {
                bool forbidden = item.type == ModContent.ItemType<ForbiddenOathblade>();
                target.AddBuff(ModContent.BuffType<Shadowflame>(), forbidden ? 120 : 150);
                target.AddBuff(BuffID.OnFire, forbidden ? 240 : 300);
            }
            if (item.type == ModContent.ItemType<Hellkite>())
            {
                target.AddBuff(BuffID.OnFire, 300);
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14, target.position);
            }
            if (item.type == ModContent.ItemType<AbyssBlade>() || item.type == ModContent.ItemType<DepthCrusher>())
                target.AddBuff(ModContent.BuffType<CrushDepth>(), item.type == ModContent.ItemType<AbyssBlade>() ? 300 : 180);
        }

        /// <summary>Feralthorn Claymore : deux piliers d'épines (25 % des dégâts infligés) qui sortent du sol de part et d'autre du joueur.</summary>
        private static void FeralthornThorns(Item item, Player player, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            var source = player.GetSource_ItemUse(item);
            int type = ModContent.ProjectileType<LegacyThornBase>();
            int damage = (int)(damageDone * 0.25f);
            Projectile.NewProjectile(source, player.position.X + 40f + Main.rand.Next(0, 151), player.position.Y + 36f, 0f, -18f, type, damage, 0f, player.whoAmI);
            Projectile.NewProjectile(source, player.position.X - 40f + Main.rand.Next(-150, 1), player.position.Y + 36f, 0f, -18f, type, damage, 0f, player.whoAmI);
        }

        /// <summary>Mantis Claws : petite explosion purement visuelle (FuckYou sans dégâts) sur l'ennemi touché.</summary>
        private static void MantisExplosion(Item item, Player player, Vector2 position)
        {
            if (player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(item), position, Vector2.Zero, ModContent.ProjectileType<CalamityMod.Projectiles.Typeless.FuckYou>(), 0, 0f,
                    player.whoAmI, 0f, 0.85f + Main.rand.NextFloat() * 1.15f);
        }

        /// <summary>
        /// Greentide : dents qui tombent du ciel (600 px au-dessus, de plus en plus haut) vers le curseur, chacune aux dégâts
        /// pleins de l'arme (3 au toucher d'un ennemi, 4 d'un joueur, comme dans le code de 2.0.1.005).
        /// </summary>
        private static void GreentideTeeth(Item item, Player player, int count)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            Vector2 mouse = Main.MouseWorld;
            float speed = 18f;
            float knockback = player.GetWeaponKnockback(item, item.knockBack);
            int damage = player.CalcIntDamage<MeleeDamageClass>(item.damage);
            for (int i = 0; i < count; i++)
            {
                Vector2 spawn = new Vector2(player.Center.X + Main.rand.Next(201) * -player.direction + (mouse.X - player.position.X), player.MountedCenter.Y - 600f);
                spawn.X = (spawn.X + player.Center.X) / 2f + Main.rand.Next(-200, 201);
                spawn.Y -= 100 * i;
                Vector2 toMouse = mouse - spawn;
                toMouse.Y = Math.Max(Math.Abs(toMouse.Y), 20f);
                Vector2 velocity = toMouse.SafeNormalize(Vector2.UnitY) * speed;
                velocity.Y += Main.rand.Next(-180, 181) * 0.02f;
                Projectile.NewProjectile(player.GetSource_ItemUse(item), spawn, velocity, ModContent.ProjectileType<LegacyGreenWater>(), damage, knockback, player.whoAmI, 0f, Main.rand.Next(10));
            }
        }

        /// <summary>
        /// Devil's Devastation : trois fourches qui partent de 600 px sous le joueur (une par rangée, 100 px d'écart), autour du
        /// milieu entre le joueur et le curseur, et montent vers le curseur (2.0.1.005 en tirait trois par rangée ; la page dit
        /// « three pitchforks »).
        /// </summary>
        private static void DevilsPitchforks(Item item, Player player, EntitySource_ItemUse_WithAmmo source, int damage, float knockback)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            Vector2 mouse = Main.MouseWorld;
            for (int i = 0; i < 3; i++)
            {
                Vector2 from = new(player.Center.X + Main.rand.Next(201) * -player.direction + (mouse.X - player.position.X), player.MountedCenter.Y + 600f);
                from.X = (from.X + player.Center.X) / 2f + Main.rand.Next(-200, 201);
                from.Y += 100f * i;
                Vector2 direction = mouse - from;
                direction.Y = Math.Max(Math.Abs(direction.Y), 20f);
                direction = direction.SafeNormalize(Vector2.UnitY) * item.shootSpeed;
                direction += new Vector2(Main.rand.NextFloat(-40f, 40f), Main.rand.NextFloat(-40f, 40f)) * 0.02f;
                direction.Y *= -1f;
                Projectile.NewProjectile(source, from, direction, ModContent.ProjectileType<LegacyDemonBlast>(), damage, knockback, player.whoAmI);
            }
        }

        /// <summary>
        /// The Mutilator (2.0.1.005) : « bloodsplosion » sur un ennemi sous 20 % de vie : 1 ou 2 cœurs (pendant un boss : 1 cœur,
        /// une fois sur deux) et une gerbe de sang.
        /// </summary>
        private static void Bloodsplosion(Player player, NPC target)
        {
            bool boss = CalamityMod.CalPlayer.CalamityPlayer.areThereAnyDamnBosses;
            if (Main.netMode != NetmodeID.MultiplayerClient && (!boss || Main.rand.NextBool()))
            {
                int hearts = boss ? 1 : Main.rand.Next(1, 3);
                for (int i = 0; i < hearts; i++)
                    Item.NewItem(player.GetSource_OnHit(target), target.Hitbox, ItemID.Heart);
            }
            SoundEngine.PlaySound(SoundID.Item14, target.position);
            for (int i = 0; i < 30; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Blood, 0f, 0f, 100, default, 2f);
                d.velocity *= 3f;
                if (Main.rand.NextBool())
                {
                    d.scale = 0.5f;
                    d.fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int i = 0; i < 50; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Blood, 0f, 0f, 100, default, 3f);
                d.noGravity = true;
                d.velocity *= 5f;
                d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Blood, 0f, 0f, 100, default, 2f);
                d.velocity *= 2f;
            }
        }

        /// <summary>Explosion d'ombre des coups critiques des Oathblades (poussière 173 de 2.0.1.005).</summary>
        private static void ShadowflameBurst(NPC target)
        {
            SoundEngine.PlaySound(SoundID.Item14, target.Center);
            Vector2 drift = (target.rotation - MathHelper.PiOver2).ToRotationVector2() * target.velocity.Length();
            for (int i = 0; i < 40; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 173, 0f, 0f, 200, default, 1.7f);
                d.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d.noGravity = true;
                d.velocity.Y -= 4.5f;
                d.velocity *= 3f;
                d.velocity += drift * Main.rand.NextFloat();
                d = Dust.NewDustDirect(target.position, target.width, target.height, 173, 0f, 0f, 100, default, 0.8f);
                d.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d.velocity.Y -= 3f;
                d.velocity *= 2f;
                d.noGravity = true;
                d.fadeIn = 1f;
                d.color = Color.Crimson * 0.5f;
                d.velocity += drift * Main.rand.NextFloat();
            }
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 173, 0f, 0f, 0, default, 2f);
                d.position = target.Center + Vector2.UnitX.RotatedByRandom(MathHelper.Pi).RotatedBy(target.velocity.ToRotation()) * target.width / 3f;
                d.noGravity = true;
                d.velocity.Y -= 1.5f;
                d.velocity *= 0.5f;
                d.velocity += drift * (0.6f + 0.6f * Main.rand.NextFloat());
            }
        }

        /// <summary>
        /// Hellkite : geyser de flammes sur l'ennemi touché, qui lui inflige 100 % des dégâts de base (sans critique ni recul,
        /// page et code de 2.0.1.005).
        /// </summary>
        private static void HellkiteGeyser(Item item, Player player, NPC target)
        {
            player.ApplyDamageToNPC(target, player.CalcIntDamage<MeleeDamageClass>(item.damage), 0f, 0, false);
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14, target.position);
            Vector2 drift = (target.rotation - MathHelper.PiOver2).ToRotationVector2() * target.velocity.Length();
            for (int i = 0; i < 40; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 200, default, 1.7f);
                d.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d.noGravity = true;
                d.velocity.Y -= 6f;
                d.velocity *= 3f;
                d.velocity += drift * Main.rand.NextFloat();
                Dust d2 = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 100, default, 0.8f);
                d2.position = target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat() * target.width / 2f;
                d2.velocity.Y -= 6f;
                d2.velocity *= 2f;
                d2.noGravity = true;
                d2.fadeIn = 1f;
                d2.color = Color.Crimson * 0.5f;
                d2.velocity += drift * Main.rand.NextFloat();
            }
            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 0, default, 2f);
                d.position = target.Center + Vector2.UnitX.RotatedByRandom(MathHelper.Pi).RotatedBy(target.velocity.ToRotation()) * target.width / 3f;
                d.noGravity = true;
                d.velocity.Y -= 6f;
                d.velocity *= 0.5f;
                d.velocity += drift * (0.6f + 0.6f * Main.rand.NextFloat());
            }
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
            // Infobulle « Maj » et texte d'ambiance de l'arme actuelle (Mirror Blade) : absents de la page
            tooltips.RemoveAll(l => l.Mod == "CalamityMod" && (l.Name.StartsWith("CalamityMod:HoldShift") || l.Name == "CalamityMod:FlavorTooltip"));
            string[] lines = Language.GetTextValue(key).Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }

    /// <summary>
    /// Débuffs annoncés dans l'infobulle par Calamity (CalamityItemSets.ExtraDebuffTooltip_Enemy) : en Full Fandom, ceux des
    /// armes de 2.0.1.005 (la config de mode demande un rechargement : réglé une fois au chargement).
    /// </summary>
    public class FullFandomRefontesMeleeSets : ModSystem
    {
        private delegate bool orig_BasherCanUseItem(Basher self, Player player);
        private delegate void orig_FeralthornOnHitNPC(FeralthornClaymore self, Player player, NPC target, NPC.HitInfo hit, int damageDone);
        private delegate void orig_FeralthornOnHitPvp(FeralthornClaymore self, Player player, Player target, Player.HurtInfo hurtInfo);
        private delegate void orig_GreentideOnHitNPC(Greentide self, Player player, NPC target, NPC.HitInfo hit, int damageDone);
        private delegate void orig_GreentideOnHitPvp(Greentide self, Player player, Player target, Player.HurtInfo hurtInfo);

        /// <summary>
        /// Oathblades : la posture au clic droit (HoldItem fait apparaître la lame tenue) et le refus d'utilisation (lame tenue
        /// présente, clic droit enfoncé) de l'arme actuelle sont sautés en Full Fandom.
        /// </summary>
        private static void SkipOathbladeStance<T>() where T : ModItem
        {
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.HoldItem)), (Action<Action<T, Player>, T, Player>)((orig, self, player) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.CanUseItem)), (Func<Func<T, Player, bool>, T, Player, bool>)((orig, self, player) =>
                FandomMode.IsFull || orig(self, player)));
        }

        private delegate void orig_UseItemHitbox<T>(T self, Player player, ref Rectangle hitbox, ref bool noHitbox);
        private delegate void hook_UseItemHitbox<T>(orig_UseItemHitbox<T> orig, T self, Player player, ref Rectangle hitbox, ref bool noHitbox);

        /// <summary>
        /// Greatswords : le grand coup des armes actuelles (zone de coup agrandie et limitée à une partie du coup, rotation et
        /// vague tirée pendant le coup, étoiles ou rayons au premier coup porté) est sauté en Full Fandom.
        /// </summary>
        private static void SkipGreatswordSwing<T>() where T : ModItem
        {
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.UseItemHitbox)), (hook_UseItemHitbox<T>)((orig_UseItemHitbox<T> orig, T self, Player player, ref Rectangle hitbox, ref bool noHitbox) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, ref hitbox, ref noHitbox);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.CanHitNPC)), (Func<Func<T, Player, NPC, bool?>, T, Player, NPC, bool?>)((orig, self, player, target) =>
                FandomMode.IsFull ? null : orig(self, player, target)));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.MeleeEffects)), (Action<Action<T, Player, Rectangle>, T, Player, Rectangle>)((orig, self, player, hitbox) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, hitbox);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.OnHitNPC)), (Action<Action<T, Player, NPC, NPC.HitInfo, int>, T, Player, NPC, NPC.HitInfo, int>)((orig, self, player, target, hit, damageDone) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, target, hit, damageDone);
            }));
        }

        /// <summary>
        /// Ultiswords : les débuffs (Venom et Hellfire) et la poussière des armes actuelles sont sautés en Full Fandom (ceux de
        /// 2.0.1.005 sont dans FullFandomRefontesMelee).
        /// </summary>
        private static void SkipHitEffects<T>() where T : ModItem
        {
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.MeleeEffects)), (Action<Action<T, Player, Rectangle>, T, Player, Rectangle>)((orig, self, player, hitbox) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, hitbox);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.OnHitNPC)), (Action<Action<T, Player, NPC, NPC.HitInfo, int>, T, Player, NPC, NPC.HitInfo, int>)((orig, self, player, target, hit, damageDone) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, target, hit, damageDone);
            }));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.OnHitPvp)), (Action<Action<T, Player, Player, Player.HurtInfo>, T, Player, Player, Player.HurtInfo>)((orig, self, player, target, hurtInfo) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player, target, hurtInfo);
            }));
        }

        public override void Load()
        {
            SkipHitEffects<BlightedCleaver>();
            SkipHitEffects<DefiledGreatsword>();
            SkipGreatswordSwing<GreatswordofJudgement>();
            SkipGreatswordSwing<Orderbringer>();
            SkipOathbladeStance<ForbiddenOathblade>();
            SkipOathbladeStance<ExaltedOathblade>();
            SkipOathbladeStance<DevilsDevastation>();
            // Le Basher actuel refuse toute utilisation (CanUseItem => false : tout passe par son projectile tenu)
            MonoModHooks.Add(typeof(Basher).GetMethod(nameof(Basher.CanUseItem)),
                (orig_BasherCanUseItem orig, Basher self, Player player) => FandomMode.IsFull || orig(self, player));
            // Feralthorn Claymore : en Full Fandom, ses épines de 2.0.1.005 remplacent celle de l'arme actuelle (FullFandomRefontesMelee)
            MonoModHooks.Add(typeof(FeralthornClaymore).GetMethod(nameof(FeralthornClaymore.OnHitNPC)),
                (orig_FeralthornOnHitNPC orig, FeralthornClaymore self, Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hit, damageDone);
                });
            MonoModHooks.Add(typeof(FeralthornClaymore).GetMethod(nameof(FeralthornClaymore.OnHitPvp)),
                (orig_FeralthornOnHitPvp orig, FeralthornClaymore self, Player player, Player target, Player.HurtInfo hurtInfo) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hurtInfo);
                });
            // Greentide : en Full Fandom, ses dents de 2.0.1.005 remplacent les rangées de dents de l'arme actuelle
            MonoModHooks.Add(typeof(Greentide).GetMethod(nameof(Greentide.OnHitNPC)),
                (orig_GreentideOnHitNPC orig, Greentide self, Player player, NPC target, NPC.HitInfo hit, int damageDone) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hit, damageDone);
                });
            MonoModHooks.Add(typeof(Greentide).GetMethod(nameof(Greentide.OnHitPvp)),
                (orig_GreentideOnHitPvp orig, Greentide self, Player player, Player target, Player.HurtInfo hurtInfo) =>
                {
                    if (!FandomMode.IsFull)
                        orig(self, player, target, hurtInfo);
                });
        }

        public override void PostSetupContent()
        {
            if (!FandomMode.IsFull)
                return;
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<DepthCrusher>()] = [ModContent.BuffType<CrushDepth>()];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<MantisClaws>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<Greentide>()] = [BuffID.Poisoned, BuffID.Venom];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<MirrorBlade>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<GildedProboscis>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ShowScalingCritDamageTooltip[ModContent.ItemType<GildedProboscis>()] = false;
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<InsidiousImpaler>()] = [ModContent.BuffType<SulphuricPoisoning>(), BuffID.Venom];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<Lacerator>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<Orderbringer>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<MawOfInfinity>()] = [BuffID.OnFire, BuffID.Frostburn];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<NeptunesBounty>()] = [ModContent.BuffType<CrushDepth>()];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<TheMutilator>()] = [];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<TheObliterator>()] = [BuffID.OnFire, BuffID.Frostburn];
            // Tumbleweed : Calamity 2.2.2 double les dégâts affichés pour sa masse ; pas pour le fléau de 2.0.1.005
            ItemID.Sets.ToolTipDamageMultiplier[ModContent.ItemType<Tumbleweed>()] = 1f;
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<BlightedCleaver>()] = [BuffID.Poisoned, BuffID.Venom];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<DefiledGreatsword>()] = [BuffID.Poisoned, BuffID.Venom];
            CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[ModContent.ItemType<Pandemic>()] = [ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.Plague>()];
            foreach (int oath in new[] { ModContent.ItemType<ForbiddenOathblade>(), ModContent.ItemType<ExaltedOathblade>(), ModContent.ItemType<DevilsDevastation>() })
                CalamityMod.Systems.Collections.CalamityItemSets.ExtraDebuffTooltip_Enemy[oath] = [BuffID.OnFire, BuffID.ShadowFlame];
        }
    }

    /// <summary>
    /// Basher en Full Fandom : Calamity fait apparaître son projectile tenu (BasherHoldout) dès qu'on tient l'arme et qu'il
    /// n'y en a pas (CalamityPlayer.PostUpdateMiscEffects) ; on en compte un avant (PostUpdateEquips) pour qu'il ne vienne pas.
    /// </summary>
    public class FullFandomRefontesMeleePlayer : ModPlayer
    {
        /// <summary>Crans de l'Evil Smasher (Full Fandom) : evilSmasherBoost de CalamityPlayer en 2.0.1.005.</summary>
        public int EvilSmasherBoost;

        public override void UpdateDead() => EvilSmasherBoost = 0;

        public override void OnHurt(Player.HurtInfo info)
        {
            if (EvilSmasherBoost > 0)
                EvilSmasherBoost--;
        }

        public override void PostUpdate()
        {
            // Perdu dès qu'on tient un autre objet
            if (EvilSmasherBoost > 0 && Player.HeldItem.type != ModContent.ItemType<EvilSmasher>())
                EvilSmasherBoost = 0;
        }

        public override void PostUpdateEquips()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<Basher>())
            {
                int holdout = ModContent.ProjectileType<CalamityMod.Projectiles.Melee.BasherHoldout>();
                Player.ownedProjectileCounts[holdout] = System.Math.Max(1, Player.ownedProjectileCounts[holdout]);
            }
        }
    }

    /// <summary>
    /// Evil Smasher en Full Fandom : tombe d'un autel démoniaque (ou carmin) sur trois brisés en Hardmode, comme en
    /// 2.0.1.005 (CalamityGlobalTile.Drop) ; le sacrifice d'un Pwnhammer sur un autel de Calamity 2.2.2 reste possible.
    /// </summary>
    public class FullFandomEvilSmasherAltar : GlobalTile
    {
        public override void Drop(int i, int j, int type)
        {
            if (!FandomMode.IsFull || type != TileID.DemonAltar || !Main.hardMode || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (WorldGen.altarCount % 3 == 0 && WorldGen.altarCount > 1)
                Item.NewItem(new EntitySource_TileBreak(i, j), new Vector2(i, j) * 16f, ModContent.ItemType<EvilSmasher>());
        }
    }
}
