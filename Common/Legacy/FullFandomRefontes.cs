using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityMod;
using CalamityMod.Items.Weapons.Ranged;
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
    /// Lot du 04/12 (136), armes à feu (projectiles dans LegacyGunProjectiles1204.cs) :
    /// - Wiki : Leviatitan.txt — les balles de mousquet deviennent des jets d'eau, un sur quatre empoisonné (Poisoned et Venom
    ///   5 s, 150 % des dégâts) ; plus de clic droit ni d'aberrations.
    /// - Wiki : Sulphuric Acid Cannon.txt — boule acide sans munitions qui traverse les blocs, se dirige vers les ennemis et
    ///   s'y colle deux secondes (lance-roquettes chez Calamity).
    /// - Wiki : Fetid Emesis.txt — mitrailleuse (plus de projectile tenu) : une chance sur huit d'un morceau pourri collant
    ///   (Sulphuric Poisoning 1 s) à la place de la balle ; 40 % de munitions économisées.
    /// - Wiki : Seadragon.txt — un tir sur deux est un jet d'eau (Wet 4 s) qui ne consomme rien, une roquette à tête
    ///   chercheuse tous les 18 tirs (500 % des dégâts) qui éclate en éclats de feu (On Fire! 3 à 6 s).
    /// - Wiki : Firestorm Cannon.txt — un ou deux fusées éclairantes perçantes (3 ennemis) ; clic droit : gerbe de quatre ou
    ///   cinq fusées à 140 % des dégâts, trois fois plus lente ; 70 % de fusées économisées.
    /// Lot du 04/12 (137) :
    /// - Wiki : Animosity.txt — clic gauche lent (35) : balle à haute vélocité à 580 % des dégâts ; clic droit : rafale de
    ///   trois balles (12, 4 par balle) ; 50 % de munitions économisées.
    /// - Wiki : Svantechnical.txt — flot de balles (douze par usage) et gerbe de deux ou trois balles qui part du curseur ;
    ///   clic droit : lunette (zoom) ; 70 % de munitions économisées.
    /// - Wiki : Pearl God.txt — balle à onde de choc qui vole de la vie, avec des balles de plus en éventail qui s'élargit
    ///   à chaque tir ; le septième tir : trois grosses ondes de choc à 200 % des dégâts.
    /// Lot du 05/12 (138) :
    /// - Wiki : Polaris Parrotfish.txt — lasers sans munitions ; chaque ennemi touché donne le Polaris Boost
    ///   (Content/Legacy/Buffs/StatBuffs/PolarisBoost.cs) ; 10 coups de suite : lasers plus forts (125 %) qui se divisent,
    ///   20 : lasers à tête chercheuse qui explosent ; tout se perd si le joueur est touché ou change d'objet.
    /// - Wiki : Nullification Pistol.txt — balle nulle sans munitions qui change au hasard une caractéristique de l'ennemi.
    /// - Wiki : Dragon_s Breath.txt (141) — fusil à balles (lance-flammes à gel tenu chez Calamity) : clic gauche, rafale de
    ///   deux tirs de six balles (normales, puis Dragon's Breath qui explosent, serrées) ; clic droit, tir automatique qui
    ///   mêle trois de chaque, 80 % des dégâts ; éventails sans hasard ; 66 % de munitions économisées.
    /// Lot du 05/12 (142) :
    /// - Wiki : Hellborn.txt — trois balles (les balles de mousquet deviennent explosives) ; le canon blesse au contact :
    ///   grosse explosion, On Fire! 6 s, puis dégâts, cadence et recul augmentés pendant 10 s, en baisse progressive.
    /// - Wiki : Flak Toxicannon.txt — obus d'acide sans munitions, seulement vers le haut (cône de 45°) ; ils éclatent au
    ///   sommet de leur course, parfois en gouttes à tête chercheuse.
    /// Lot du 05/12 (143) :
    /// - Wiki : Flak Kraken.txt — sans munitions : canon tenu tant qu'on maintient le tir et réticule jaune au curseur qui
    ///   blesse tout ce qu'il touche, de plus en plus gros et fort (lance-obus à roquettes chez Calamity).
    /// Lot du 06/12 (182) (projectiles dans LegacyStarmada1206.cs) :
    /// - Wiki : Starmada.txt — canon tenu tant qu'on maintient le tir : salves de cinq étoiles au hasard (Plasma Blast,
    ///   Astral Star, Galactica Comet, Fallen Star, étoile de la Starfury), de plus en plus rapides (fusil à pompe tenu à
    ///   deux tirs chez Calamity).
    /// Lot du 06/12 (183) (projectiles dans LegacyPhotoviscerator1206.cs) :
    /// - Wiki : Photoviscerator.txt — lance-flammes : flammes Exo et bombes de lumière qui tournent au curseur puis éclatent
    ///   en étincelles chercheuses ; clic droit : grappe de fusées qui se colle aux ennemis (rayon tenu chez Calamity).
    /// </summary>
    public class FullFandomRefontes : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            FandomMode.IsFull && (entity.type == ModContent.ItemType<MagnaCannon>() || entity.type == ModContent.ItemType<SpeedBlaster>()
                || entity.type == ModContent.ItemType<OverloadedBlaster>() || entity.type == ModContent.ItemType<Meowthrower>()
                || entity.type == ModContent.ItemType<Barinade>() || entity.type == ModContent.ItemType<AuroraBlazer>()
                || entity.type == ModContent.ItemType<CleansingBlaze>() || entity.type == ModContent.ItemType<Shadethrower>()
                || entity.type == ModContent.ItemType<SparkSpreader>() || entity.type == ModContent.ItemType<Leviatitan>()
                || entity.type == ModContent.ItemType<SulphuricAcidCannon>() || entity.type == ModContent.ItemType<FetidEmesis>()
                || entity.type == ModContent.ItemType<Seadragon>() || entity.type == ModContent.ItemType<FirestormCannon>()
                || entity.type == ModContent.ItemType<Animosity>() || entity.type == ModContent.ItemType<Svantechnical>()
                || entity.type == ModContent.ItemType<PearlGod>() || entity.type == ModContent.ItemType<PolarisParrotfish>()
                || entity.type == ModContent.ItemType<NullificationPistol>() || entity.type == ModContent.ItemType<DragonsBreath>()
                || entity.type == ModContent.ItemType<Hellborn>() || entity.type == ModContent.ItemType<FlakToxicannon>()
                || entity.type == ModContent.ItemType<FlakKraken>() || entity.type == ModContent.ItemType<Starmada>()
                || entity.type == ModContent.ItemType<Photoviscerator>());

        /// <summary>Armes à projectile tenu chez Calamity qui redeviennent des armes à tir direct (munitions consommées à la main).</summary>
        private static bool WasHoldout(int type) => type == ModContent.ItemType<FetidEmesis>() || type == ModContent.ItemType<Seadragon>()
            || type == ModContent.ItemType<FirestormCannon>() || type == ModContent.ItemType<DragonsBreath>()
            || type == ModContent.ItemType<Hellborn>() || type == ModContent.ItemType<FlakToxicannon>();

        /// <summary>Tirs par usage en 2.0.1.005 (useTime = useAnimation / tirs), quel que soit le temps d'utilisation de la page.</summary>
        private static int ShotsPerUse(int type)
        {
            if (type == ModContent.ItemType<SpeedBlaster>())
                return 6;
            if (type == ModContent.ItemType<CleansingBlaze>())
                return 4;
            if (type == ModContent.ItemType<SparkSpreader>())
                return 3;
            if (type == ModContent.ItemType<Svantechnical>())
                return 12;
            if (type == ModContent.ItemType<DragonsBreath>())
                return 2;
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
            if (type == ModContent.ItemType<Animosity>())
                return 0.5f;
            if (type == ModContent.ItemType<Photoviscerator>())
                return 0.9f;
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
            else if (item.type == ModContent.ItemType<Leviatitan>())
            {
                item.shoot = ModContent.ProjectileType<LegacyAquaBlast>();
                item.UseSound = SoundID.Item92;
            }
            else if (item.type == ModContent.ItemType<SulphuricAcidCannon>())
            {
                item.shoot = ModContent.ProjectileType<LegacySulphuricBlast>();
                item.useAmmo = AmmoID.None;
                item.UseSound = SoundID.Item95;
            }
            else if (item.type == ModContent.ItemType<Svantechnical>())
            {
                item.useLimitPerAnimation = null;
                item.reuseDelay = 10;
                item.shootSpeed = 12f;
            }
            else if (item.type == ModContent.ItemType<PearlGod>())
            {
                item.shoot = ModContent.ProjectileType<LegacyShockblastRound>();
                item.UseSound = SoundID.Item41;
            }
            else if (item.type == ModContent.ItemType<PolarisParrotfish>())
            {
                item.shoot = ModContent.ProjectileType<LegacyPolarStar>();
                item.UseSound = CalamityMod.Sounds.CommonCalamitySounds.LaserCannonSound;
                item.ArmorPenetration = 0;
            }
            else if (item.type == ModContent.ItemType<NullificationPistol>())
            {
                item.shoot = ModContent.ProjectileType<LegacyNullShot>();
                item.UseSound = SoundID.Item33;
            }
            else if (item.type == ModContent.ItemType<FlakKraken>())
            {
                // Toujours une arme tenue (canon de 2.0.1.005), sans les roquettes de Calamity
                item.shoot = ModContent.ProjectileType<LegacyFlakKrakenGun>();
                item.useAmmo = AmmoID.None;
                item.UseSound = CalamityMod.Sounds.CommonCalamitySounds.LaserCannonSound;
                item.reuseDelay = 5;
                item.channel = true;
                item.noUseGraphic = true;
            }
            else if (item.type == ModContent.ItemType<Photoviscerator>())
            {
                // Lance-flammes de 2.0.1.005 (temps fixes posés dans CanUseItem)
                item.shoot = ModContent.ProjectileType<LegacyExoFire>();
                item.useTime = PhotoLeftUseTime;
                item.useAnimation = PhotoLeftUseAnimation;
                item.channel = false;
                item.noUseGraphic = false;
                item.autoReuse = true;
                item.UseSound = SoundID.Item34;
                item.shootSpeed = 18f;
            }
            else if (item.type == ModContent.ItemType<Starmada>())
            {
                // Canon tenu de 2.0.1.005 (il tire lui-même ; sons compris)
                item.shoot = ModContent.ProjectileType<LegacyStarmadaGun>();
                item.useTime = item.useAnimation = 27;
                item.reuseDelay = 0;
                item.channel = true;
                item.noUseGraphic = true;
                item.UseSound = SoundID.Item92;
                item.shootSpeed = 16f;
            }
            else if (WasHoldout(item.type))
            {
                // Calamity n'autorise l'usage que sans Item.shoot en vol et ne consomme des munitions que s'il y en a un :
                // tir mandataire jamais créé, munitions consommées dans Shoot
                item.shoot = ModContent.ProjectileType<LegacyShootProxy>();
                item.channel = false;
                item.noUseGraphic = false;
                item.UseSound = SoundID.Item11;
                if (item.type == ModContent.ItemType<DragonsBreath>())
                {
                    // Le son part de Shoot ; balles au lieu du gel de Calamity
                    item.UseSound = null;
                    item.useAmmo = AmmoID.Bullet;
                    item.reuseDelay = DragonsBreathPause;
                }
                else if (item.type == ModContent.ItemType<Hellborn>())
                {
                    // Balles ; le canon frappe au contact (zone : CanHitNPC)
                    item.useAmmo = AmmoID.Bullet;
                    item.noMelee = false;
                }
                else if (item.type == ModContent.ItemType<FlakToxicannon>())
                {
                    item.useAmmo = AmmoID.None;
                    item.UseSound = SoundID.Item109;
                }
            }
        }

        // Photoviscerator de 2.0.1.005 : temps fixes (aucun modificateur ne change la cadence, notes de la page)
        private const int PhotoLeftUseTime = 2;
        private const int PhotoLeftUseAnimation = 10;
        private const int PhotoRightUseTime = 27;

        // Dragon's Breath de 2.0.1.005
        private const int DragonsBreathPause = 15;
        private const int DragonsBreathPellets = 6;
        private const float DragonsBreathSpread = 0.018f;

        public override Vector2? HoldoutOffset(int type)
        {
            if (type == ModContent.ItemType<MagnaCannon>() || type == ModContent.ItemType<Seadragon>() || type == ModContent.ItemType<FirestormCannon>()
                || type == ModContent.ItemType<Hellborn>())
                return new Vector2(-10, 0);
            if (type == ModContent.ItemType<Leviatitan>() || type == ModContent.ItemType<Photoviscerator>())
                return new Vector2(-15, 0);
            if (type == ModContent.ItemType<FetidEmesis>() || type == ModContent.ItemType<Animosity>() || type == ModContent.ItemType<Svantechnical>()
                || type == ModContent.ItemType<PearlGod>() || type == ModContent.ItemType<NullificationPistol>())
                return new Vector2(-5, 0);
            return null;
        }

        // Clic droit du Firestorm Cannon : gerbe de fusées, trois fois plus lente
        public override bool AltFunctionUse(Item item, Player player) =>
            item.type == ModContent.ItemType<FirestormCannon>() || item.type == ModContent.ItemType<DragonsBreath>()
            || item.type == ModContent.ItemType<Photoviscerator>();

        public override float UseSpeedMultiplier(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<FirestormCannon>() && player.altFunctionUse == 2)
                return 1f / 3f;
            // Animosity : Calamity ralentit de moitié son clic droit, les temps de 2.0.1.005 sont posés dans CanUseItem
            if (item.type == ModContent.ItemType<Animosity>() && player.altFunctionUse == 2)
                return 2f;
            // Dragon's Breath : tir automatique un peu plus lent
            if (item.type == ModContent.ItemType<DragonsBreath>() && player.altFunctionUse == 2)
                return 0.8f;
            // Polaris Parrotfish : Calamity tire plus vite près des ennemis ; pas en 2.0.1.005
            // Nullification Pistol : vitesse selon le mode de tir de Calamity ; pas en 2.0.1.005
            if ((item.type == ModContent.ItemType<PolarisParrotfish>() || item.type == ModContent.ItemType<NullificationPistol>()) && item.ModItem is not null)
            {
                float calamity = item.ModItem.UseSpeedMultiplier(player);
                return calamity > 0f ? 1f / calamity : 1f;
            }
            return 1f;
        }

        public override float UseTimeMultiplier(Item item, Player player)
        {
            // Hellborn : jusqu'à deux fois plus rapide après une explosion, en baisse sur 10 s
            if (item.type == ModContent.ItemType<Hellborn>())
                return 1f - 0.5f * HellbornBoost(player);
            int shots = ShotsPerUse(item.type);
            return shots > 0 && item.useTime > 0 ? System.Math.Max(1, item.useAnimation / shots) / (float)item.useTime : 1f;
        }

        public override bool CanUseItem(Item item, Player player)
        {
            // Pas de clic droit (ruée du Speed Blaster de Calamity) ; Calamity remet son son à chaque usage
            if (item.type == ModContent.ItemType<SpeedBlaster>())
                item.UseSound = null;
            else if (item.type == ModContent.ItemType<Leviatitan>())
                item.UseSound = SoundID.Item92;
            else if (item.type == ModContent.ItemType<FirestormCannon>())
                return true;
            else if (item.type == ModContent.ItemType<Starmada>())
                return player.altFunctionUse != 2 && player.ownedProjectileCounts[item.shoot] <= 0;
            else if (item.type == ModContent.ItemType<Photoviscerator>())
            {
                bool flares = player.altFunctionUse == 2;
                item.shoot = flares ? ModContent.ProjectileType<LegacyExoFlareCluster>() : ModContent.ProjectileType<LegacyExoFire>();
                item.useTime = flares ? PhotoRightUseTime : PhotoLeftUseTime;
                item.useAnimation = flares ? PhotoRightUseTime : PhotoLeftUseAnimation;
                return true;
            }
            else if (item.type == ModContent.ItemType<DragonsBreath>())
            {
                // Clic droit : tir automatique sans pause entre les rafales
                item.reuseDelay = player.altFunctionUse == 2 ? 0 : DragonsBreathPause;
                return true;
            }
            else if (item.type == ModContent.ItemType<Animosity>())
            {
                // Temps fixes de 2.0.1.005 (notes de la page) : rafale de trois balles ou tir de précision
                bool burst = player.altFunctionUse == 2;
                item.useTime = burst ? 4 : 35;
                item.useAnimation = burst ? 12 : 35;
                item.reuseDelay = burst ? 13 : 0;
                item.UseSound = burst ? SoundID.Item31 : SoundID.Item40;
                item.shootSpeed = burst ? 10f : 15f;
                return true;
            }
            return player.altFunctionUse != 2;
        }

        private static float HellbornBoost(Player player) => player.GetModPlayer<FullFandomRefontesPlayer>().HellbornBoost / 600f;

        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
        {
            if (item.type == ModContent.ItemType<Hellborn>())
                damage *= 1f + HellbornBoost(player);
        }

        public override void ModifyWeaponKnockback(Item item, Player player, ref StatModifier knockback)
        {
            if (item.type == ModContent.ItemType<Hellborn>())
                knockback *= 1f + HellbornBoost(player);
        }

        public override void HoldItem(Item item, Player player)
        {
            // Hellborn : pas de compteur de tirs de Calamity
            if (item.type == ModContent.ItemType<Hellborn>())
                player.Calamity().cooldowns.Remove(CalamityMod.Cooldowns.HellbornShots.ID);
        }

        // Hellborn : le canon ne frappe que le long de son tracé (2.0.1.005)
        public override bool? CanHitNPC(Item item, Player player, NPC target)
        {
            if (item.type != ModContent.ItemType<Hellborn>())
                return null;
            float point = 0f;
            Vector2 end = player.MountedCenter + (player.itemRotation + (player.direction < 0 ? MathHelper.Pi : 0f)).ToRotationVector2() * 66f;
            return Collision.CheckAABBvLineCollision(target.Hitbox.TopLeft(), target.Hitbox.Size(), player.MountedCenter, end, 15f, ref point) ? null : false;
        }

        public override void ModifyHitNPC(Item item, Player player, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (item.type != ModContent.ItemType<Hellborn>())
                return;
            player.GetModPlayer<FullFandomRefontesPlayer>().HellbornBoost = 600;
            // [choix] 2.0.1.005 : coup ×5 plus un coup supplémentaire des dégâts de l'arme, ici un seul coup ×6
            modifiers.SourceDamage *= 6f;
            HellbornExplosion(target);
        }

        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.type == ModContent.ItemType<Hellborn>())
                target.AddBuff(BuffID.OnFire, 360);
        }

        private static void HellbornExplosion(NPC target)
        {
            Vector2 drift = (target.rotation - MathHelper.PiOver2).ToRotationVector2() * target.velocity.Length();
            SoundEngine.PlaySound(SoundID.Item14, target.position);
            Vector2 Inside() => target.Center + Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * (float)Main.rand.NextDouble() * target.width / 2f;
            for (int i = 0; i < 80; i++)
            {
                Dust dust = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 200, default, 3.4f);
                dust.position = Inside();
                dust.noGravity = true;
                dust.velocity.Y -= 6f;
                dust.velocity *= 3f;
                dust.velocity += drift * Main.rand.NextFloat();
                // 2.0.1.005 retouchait la même poussière au lieu de la seconde
                Dust.NewDust(target.position, target.width, target.height, 174, 0f, 0f, 100, default, 1.6f);
                dust.position = Inside();
                dust.velocity.Y -= 6f;
                dust.velocity *= 2f;
                dust.fadeIn = 1f;
                dust.color = Color.Crimson * 0.5f;
                dust.velocity += drift * Main.rand.NextFloat();
            }
            for (int i = 0; i < 40; i++)
            {
                Dust dust = Dust.NewDustDirect(target.position, target.width, target.height, 174, 0f, 0f, 0, default, 4f);
                dust.position = target.Center + Vector2.UnitX.RotatedByRandom(MathHelper.Pi).RotatedBy(target.velocity.ToRotation()) * target.width / 3f;
                dust.noGravity = true;
                dust.velocity.Y -= 6f;
                dust.velocity *= 0.5f;
                dust.velocity += drift * (0.6f + 0.6f * Main.rand.NextFloat());
            }
        }

        public override bool CanConsumeAmmo(Item weapon, Item ammo, Player player)
        {
            // Munitions consommées à la main dans Shoot (Calamity économise plus que la page)
            if (weapon.type == ModContent.ItemType<Svantechnical>())
                return false;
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
            else if (item.type == ModContent.ItemType<Leviatitan>())
            {
                Vector2 v = velocity + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)) * 0.05f;
                if (type == ProjectileID.Bullet)
                {
                    // Page : une chance sur quatre d'un jet empoisonné (une sur trois dans le vieux code)
                    if (Main.rand.NextBool(4))
                        Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacyAquaBlastToxic>(), (int)(damage * 1.5), knockback, player.whoAmI);
                    else
                        Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacyAquaBlast>(), damage, knockback, player.whoAmI);
                }
                else
                    Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<SulphuricAcidCannon>())
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacySulphuricBlast>(), damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<FetidEmesis>())
            {
                ConsumeAmmo(player, item, 0.4f);
                if (Main.rand.NextBool(8))
                {
                    Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<LegacyEmesisGore>(), damage, knockback, player.whoAmI);
                    for (int i = 0; i < 5; i++)
                    {
                        Dust dust = Dust.NewDustDirect(position, 10, 10, 27);
                        dust.velocity = Vector2.Normalize(velocity).RotatedByRandom(MathHelper.ToRadians(15f));
                        dust.noGravity = true;
                    }
                    if (player.Calamity().soundCooldown <= 0)
                    {
                        // Vomissement du Mur de chair
                        Terraria.Audio.SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = SoundID.NPCDeath13.Volume * 0.5f }, position);
                        player.Calamity().soundCooldown = 120;
                    }
                }
                else
                    Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<Seadragon>())
            {
                FullFandomRefontesPlayer state = player.GetModPlayer<FullFandomRefontesPlayer>();
                Vector2 v = velocity + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)) * 0.05f;
                if (state.SeadragonShot > 17)
                {
                    // 18e tir : roquette, sans munition
                    state.SeadragonShot = 1;
                    Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacySeaDragonRocket>(), damage * 5, knockback, player.whoAmI);
                }
                else
                {
                    if (state.SeadragonShot % 2 == 1)
                    {
                        ConsumeAmmo(player, item, 0f);
                        Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
                    }
                    else
                        Projectile.NewProjectile(source, position, v, ModContent.ProjectileType<LegacyArcherfishShot>(), damage, knockback, player.whoAmI);
                    state.SeadragonShot++;
                }
            }
            else if (item.type == ModContent.ItemType<FirestormCannon>())
            {
                ConsumeAmmo(player, item, 0.7f);
                // Calamity remplace le type par son projectile tenu : la fusée vient de la munition
                int flare = player.ChooseAmmo(item)?.shoot ?? ProjectileID.Flare;
                if (flare <= ProjectileID.None || flare == ModContent.ProjectileType<LegacyShootProxy>())
                    flare = ProjectileID.Flare;
                bool spread = player.altFunctionUse == 2;
                int count = spread ? Main.rand.Next(4, 6) : Main.rand.Next(1, 3);
                for (int i = 0; i < count; i++)
                {
                    int r = spread ? 50 : 40;
                    Vector2 v = (spread ? velocity * 2f : velocity) + new Vector2(Main.rand.Next(-r, r + 1), Main.rand.Next(-r, r + 1)) * 0.05f;
                    Projectile p = Projectile.NewProjectileDirect(source, position, v, flare, spread ? (int)(damage * 1.4) : damage, knockback, player.whoAmI);
                    p.DamageType = DamageClass.Ranged;
                    p.penetrate = spread ? 1 : 3;
                    p.timeLeft = spread ? 600 : 200;
                }
            }
            else if (item.type == ModContent.ItemType<Animosity>())
            {
                if (player.altFunctionUse == 2)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-10, 11), Main.rand.Next(-10, 11)) * 0.05f;
                    Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
                }
                else
                    Projectile.NewProjectile(source, position, velocity, ProjectileID.BulletHighVelocity, (int)(damage * 5.8f), knockback, player.whoAmI);
            }
            else if (item.type == ModContent.ItemType<Svantechnical>())
            {
                ConsumeAmmo(player, item, 0.7f);
                // [technique] 2.0.1.005 lançait la balle du flot avec l'écart au curseur non normalisé : vitesse de l'arme ici
                Vector2 v = velocity + new Vector2(Main.rand.Next(-1, 2), Main.rand.Next(-1, 2)) * 0.5f;
                Projectile.NewProjectile(source, position.X, position.Y - player.gravDir * 4f, v.X, v.Y, type, damage, knockback, player.whoAmI, 0f, Main.rand.Next(12) / 6f);
                // Gerbe qui part du curseur, s'il est en vue
                Vector2 from = Collision.CanHitLine(player.Center, 0, 0, Main.MouseWorld, 0, 0) ? Main.MouseWorld : player.RotatedRelativePoint(player.MountedCenter, true);
                int count = Main.rand.Next(2, 4);
                for (int i = 0; i < count; i++)
                {
                    Vector2 s = velocity + new Vector2(Main.rand.Next(-60, 61), Main.rand.Next(-60, 61)) * 0.05f;
                    Projectile.NewProjectile(source, from, s, type, damage, knockback, player.whoAmI);
                }
            }
            else if (item.type == ModContent.ItemType<PearlGod>())
            {
                FullFandomRefontesPlayer state = player.GetModPlayer<FullFandomRefontesPlayer>();
                int shockblast = ModContent.ProjectileType<LegacyShockblastRound>();
                if (state.PearlGodSpread > 6)
                {
                    // Septième tir : trois grosses ondes de choc
                    state.PearlGodSpread = 1;
                    for (int i = 0; i < 3; i++)
                        Projectile.NewProjectileDirect(source, position, velocity, shockblast, damage * 2, knockback * 2f, player.whoAmI, 0f, 10f).extraUpdates += 9;
                }
                else
                {
                    int spread = state.PearlGodSpread;
                    float rotation = MathHelper.ToRadians(spread);
                    int loops = spread <= 2 ? 1 : spread <= 4 ? 2 : 3;
                    for (int i = 0; i < loops; i++)
                    {
                        Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(-rotation * (i + 1)), type, (int)(damage * 0.5), knockback * 0.5f, player.whoAmI).extraUpdates += spread;
                        Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(rotation * (i + 1)), type, (int)(damage * 0.5), knockback * 0.5f, player.whoAmI).extraUpdates += spread;
                    }
                    Projectile.NewProjectileDirect(source, position, velocity, shockblast, damage, knockback, player.whoAmI, 0f, spread).extraUpdates += spread;
                    state.PearlGodSpread++;
                }
            }
            else if (item.type == ModContent.ItemType<PolarisParrotfish>())
            {
                int level = player.GetModPlayer<FullFandomRefontesPlayer>().PolarisLevel;
                Projectile.NewProjectile(source, position, velocity, item.shoot, level == 1 ? (int)(damage * 1.25) : damage, knockback, player.whoAmI, 0f, level);
            }
            else if (item.type == ModContent.ItemType<NullificationPistol>())
                Projectile.NewProjectile(source, position, velocity, item.shoot, damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<DragonsBreath>())
                ShootDragonsBreath(item, player, source, position, velocity, type, damage, knockback);
            else if (item.type == ModContent.ItemType<Hellborn>())
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 v = velocity + new Vector2(Main.rand.Next(-15, 16), Main.rand.Next(-15, 16)) * 0.05f;
                    if (type == ProjectileID.Bullet)
                    {
                        Projectile bullet = Projectile.NewProjectileDirect(source, position, v, ProjectileID.ExplosiveBullet, damage, knockback, player.whoAmI);
                        bullet.usesLocalNPCImmunity = true;
                        bullet.localNPCHitCooldown = 10;
                    }
                    else
                        Projectile.NewProjectile(source, position, v, type, damage, knockback, player.whoAmI);
                }
            }
            else if (item.type == ModContent.ItemType<FlakKraken>())
                Projectile.NewProjectile(source, position, velocity, item.shoot, damage, knockback, player.whoAmI);
            else if (item.type == ModContent.ItemType<Starmada>())
                Projectile.NewProjectile(source, position, velocity, item.shoot, 0, 0f, player.whoAmI);
            else if (item.type == ModContent.ItemType<Photoviscerator>())
            {
                if (player.altFunctionUse == 2)
                {
                    // Grappe de fusées (17 de vitesse), un peu devant le canon
                    Vector2 start = position + velocity.SafeNormalize(Vector2.UnitX) * 80f;
                    Projectile.NewProjectile(source, start, velocity.SafeNormalize(Vector2.UnitX) * 17f, ModContent.ProjectileType<LegacyExoFlareCluster>(), damage, knockback, player.whoAmI);
                }
                else
                {
                    for (int i = 0; i < 2; i++)
                        Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyExoFire>(), damage, knockback, player.whoAmI);
                    // [choix] Deux bombes de lumière une fois sur huit par tir (page : 12,5 % ; le vieux code : au dernier tir de
                    // chaque utilisation, une fois sur cinq)
                    if (Main.rand.NextBool(8))
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            int yDirection = (i == 0).ToDirectionInt();
                            Vector2 start = position + velocity.SafeNormalize(Vector2.UnitX) * 64f * (i + 1);
                            Projectile bomb = Projectile.NewProjectileDirect(source, start, velocity.RotatedBy(0.2f * yDirection), ModContent.ProjectileType<LegacyExoLight>(), damage, knockback, player.whoAmI);
                            bomb.localAI[1] = yDirection;
                            bomb.netUpdate = true;
                        }
                    }
                }
            }
            else if (item.type == ModContent.ItemType<FlakToxicannon>())
            {
                // Seulement dans un cône de 45° au-dessus du joueur
                float angle = velocity.ToRotation() + MathHelper.PiOver2;
                if (angle > -MathHelper.PiOver4 && angle < MathHelper.PiOver4)
                    Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<LegacyToxicannonShot>(), damage, knockback, player.whoAmI);
            }
            return false;
        }

        private static void ShootDragonsBreath(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            ConsumeAmmo(player, item, 0.66f);
            SoundEngine.PlaySound(SoundID.Item38, position);
            int round = ModContent.ProjectileType<LegacyDragonsBreathRound>();
            int[] bullets = new int[DragonsBreathPellets];
            float spreadFactor = 1f;
            bool blast = false;
            if (player.altFunctionUse == 2)
            {
                // Tir automatique : trois balles et trois Dragon's Breath mêlées au hasard, éventail plus large
                damage = (int)(damage * 0.8f);
                for (int i = 0; i < bullets.Length; i++)
                    bullets[i] = type;
                for (int added = 0; added < bullets.Length / 2;)
                {
                    int i = Main.rand.Next(bullets.Length);
                    if (bullets[i] != round)
                    {
                        bullets[i] = round;
                        added++;
                    }
                }
                spreadFactor = 1.52f;
            }
            else if (player.itemAnimation >= player.itemAnimationMax - 1)
            {
                // Premier tir de la rafale : six balles
                for (int i = 0; i < bullets.Length; i++)
                    bullets[i] = type;
            }
            else
            {
                // Second tir : six Dragon's Breath, éventail serré, souffle de fumée
                SoundEngine.PlaySound(SoundID.Item74, position);
                for (int i = 0; i < bullets.Length; i++)
                    bullets[i] = round;
                spreadFactor = 0.5f;
                blast = true;
            }
            float angle = DragonsBreathSpread * -0.5f * (bullets.Length - 1) * spreadFactor;
            for (int i = 0; i < bullets.Length; i++)
            {
                Vector2 v = velocity.RotatedBy(angle);
                Projectile.NewProjectile(source, position, v, bullets[i], damage, knockback, player.whoAmI);
                angle += DragonsBreathSpread * spreadFactor;
                if (blast)
                    DragonsBreathSmoke(item, position, v);
            }
        }

        private static void DragonsBreathSmoke(Item item, Vector2 position, Vector2 velocity)
        {
            position += velocity.SafeNormalize(Vector2.Zero) * item.width * item.scale * 0.71f;
            for (int i = 0; i < 30; i++)
            {
                int roll = Main.rand.Next(6);
                int dustID = roll == 0 ? 262 : roll <= 2 ? 54 : 53;
                Vector2 v = new Vector2(Main.rand.NextFloat(3f, 13f), 0f).RotatedBy(velocity.ToRotation()).RotatedBy(-0.06f).RotatedByRandom(0.12f);
                if (Main.rand.NextBool(4))
                    v = Vector2.Lerp(v, -Vector2.UnitY * v.Length(), Main.rand.NextFloat(0.6f, 0.85f)) * 0.6f;
                Dust dust = Dust.NewDustDirect(position, 1, 1, dustID, v.X, v.Y, 0, default, Main.rand.NextFloat(0.5f, 1.6f));
                dust.noGravity = true;
                dust.position = position;
            }
        }

        /// <summary>
        /// [technique] Munition consommée à la main pour les anciennes armes à projectile tenu (leur CanConsumeAmmo ne
        /// consomme qu'avec ce projectile en vol) : part économisée de la page, puis les réductions de Terraria.
        /// </summary>
        private static void ConsumeAmmo(Player player, Item weapon, float saved)
        {
            if (saved > 0f && Main.rand.NextFloat() < saved)
                return;
            Item ammo = player.ChooseAmmo(weapon);
            if (ammo == null || ammo.IsAir || !ammo.consumable)
                return;
            if (player.ammoBox && Main.rand.NextBool(5) || player.ammoPotion && Main.rand.NextBool(5) || player.ammoCost80 && Main.rand.NextBool(5)
                || player.ammoCost75 && Main.rand.NextBool(4) || player.huntressAmmoCost90 && Main.rand.NextBool(10) || player.chloroAmmoCost80 && Main.rand.NextBool(5))
                return;
            if (--ammo.stack <= 0)
                ammo.TurnToAir();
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

    /// <summary>
    /// Starmada : le Starmada actuel refuse toute utilisation (tout passe par son fusil tenu) ; Photoviscerator : il ne consomme
    /// des munitions qu'avec son rayon tenu en vol. Sautés en Full Fandom.
    /// </summary>
    public class FullFandomRefontesHooks : ModSystem
    {
        private delegate bool orig_StarmadaCanUseItem(Starmada self, Player player);
        private delegate bool orig_PhotoCanConsumeAmmo(Photoviscerator self, Item ammo, Player player);

        public override void Load()
        {
            MonoModHooks.Add(typeof(Starmada).GetMethod(nameof(Starmada.CanUseItem)),
                (orig_StarmadaCanUseItem orig, Starmada self, Player player) => FandomMode.IsFull || orig(self, player));
            // Photoviscerator actuel : pas de munitions pour créer son rayon tenu ; en Full Fandom, 90 % d'économie (FullFandomRefontes)
            MonoModHooks.Add(typeof(Photoviscerator).GetMethod(nameof(Photoviscerator.CanConsumeAmmo)),
                (orig_PhotoCanConsumeAmmo orig, Photoviscerator self, Item ammo, Player player) => FandomMode.IsFull || orig(self, ammo, player));
        }
    }

    /// <summary>État des armes de 2.0.1.005 en Full Fandom : compteur du Seadragon, clic droit du Firestorm Cannon.</summary>
    public class FullFandomRefontesPlayer : ModPlayer
    {
        public int SeadragonShot = 1;
        public int PearlGodSpread = 1;

        /// <summary>Coups du Polaris Parrotfish depuis le dernier Polaris Boost perdu (10 : palier 1, 20 : palier 2).</summary>
        public int PolarisHits;

        /// <summary>Hellborn : images restantes du bonus après une explosion au contact (600 = 10 s).</summary>
        public int HellbornBoost;

        public override void UpdateDead() => HellbornBoost = 0;

        public int PolarisLevel => PolarisHits >= 20 ? 2 : PolarisHits >= 10 ? 1 : 0;

        public override void PostUpdateMiscEffects()
        {
            if (HellbornBoost > 0)
                HellbornBoost--;
            // Polaris Boost perdu (fin du buff ou autre objet en main) : paliers remis à zéro
            int boost = ModContent.BuffType<Content.Legacy.Buffs.StatBuffs.PolarisBoost>();
            if (!FandomMode.IsFull || !Player.HasBuff(boost) || Player.HeldItem.type != ModContent.ItemType<PolarisParrotfish>())
            {
                Player.ClearBuff(boost);
                PolarisHits = 0;
            }
        }

        public override void UpdateLifeRegen()
        {
            if (Player.HasBuff(ModContent.BuffType<Content.Legacy.Buffs.StatBuffs.PolarisBoost>()))
            {
                Player.lifeRegen += 1;
                Player.lifeRegenTime += 1;
            }
        }

        // Page : « Buffs are removed on hit » (2.0.1.005 ne retirait qu'un palier)
        public override void OnHurt(Player.HurtInfo info)
        {
            Player.ClearBuff(ModContent.BuffType<Content.Legacy.Buffs.StatBuffs.PolarisBoost>());
            PolarisHits = 0;
        }

        // Lunette du Svantechnical au clic droit (2.0.1.005 : liste des armes à lunette de Calamity)
        public override void PostUpdateEquips()
        {
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<Svantechnical>())
                Player.scope = true;
            // Starmada : pas de fusil tenu de Calamity (créé dès qu'on tient l'arme s'il n'y en a pas)
            if (FandomMode.IsFull && Player.HeldItem.type == ModContent.ItemType<Starmada>())
            {
                int holdout = ModContent.ProjectileType<CalamityMod.Projectiles.Ranged.StarmadaHoldout>();
                Player.ownedProjectileCounts[holdout] = System.Math.Max(1, Player.ownedProjectileCounts[holdout]);
            }
        }

        public override bool PreItemCheck()
        {
            // Calamity refuse l'usage du Firestorm Cannon tant que le clic droit est enfoncé (son projectile tenu le gère) :
            // le clic droit redevient la gerbe de fusées de la page
            if (FandomMode.IsFull && Player.whoAmI == Main.myPlayer && Player.HeldItem.type == ModContent.ItemType<FirestormCannon>())
                Player.Calamity().mouseRight = false;
            return true;
        }
    }
}
