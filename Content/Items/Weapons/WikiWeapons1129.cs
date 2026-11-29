using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityFandom.Content.Projectiles.WikiBG;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

// Lot BG (29/11) : 18 armes du wiki à page courte (valeurs des infobox, comportements de la prose).
// Sources pas encore dans le jeu (TODO avec elles) : le Collector et ses Blueprints (Hand Hook, Wrenching whip,
// Wrecking Ball, Flint), The General (Winter Breeze, Christmas Carol), le Wet Rat (The Watered Pew Pew), le Sloome
// (Elusive Feather), The Wall of Bronze (A M S), XP-00 Hypnos (Neuraze), Sodis (Reactor Accelerator).

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki : Plumage Pow.txt — fléau Godseeker : lance une tête de Yharim tranchée qui tire des cercles de traits auriques.
    /// [choix] 8 traits (30 % des dégâts) toutes les 15 images tant que la tête est sortie ; 18 images à l'aller.
    /// </summary>
    public class PlumagePow : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 400;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 10f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 32;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(platinum: 2);
            Item.shoot = ModContent.ProjectileType<PlumageHead>();
            Item.shootSpeed = 30f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;
    }

    /// <summary>
    /// Wiki : Venus Flytrap.txt — glaive Hardmode ; chaque coup inflige Accelerated Photosynthesis 3 s (l'infobulle dit
    /// « Accelerated Metamorphosis », l'infobox Accelerated Photosynthesis). Page sans source.
    /// </summary>
    public class VenusFlytrap : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 225;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 44;
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.sellPrice(gold: 15);
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.RainbowMk2, 0f, 0f, 100, Main.hslToRgb(Main.GlobalTimeWrappedHourly % 1f, 1f, 0.6f), 0.8f).noGravity = true;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Buffs.AcceleratedPhotosynthesis>(), 180);
    }

    /// <summary>
    /// Wiki : Wrecking Ball.txt — boule de démolition balancée comme une épée ; chaque coup fait tomber d'autres boules du
    /// ciel, à dégâts de lanceur ou à distance. [choix] 2 boules à 50 %, une chance sur deux pour chaque classe.
    /// </summary>
    public class WreckingBall : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 247;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 48;
            Item.rare = ModContent.RarityType<Turquoise>();
            Item.value = Item.sellPrice(gold: 25);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            for (int i = 0; i < 2; i++)
            {
                Vector2 from = target.Center + new Vector2(Main.rand.NextFloat(-120f, 120f), -600f);
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), from, (target.Center - from).SafeNormalize(Vector2.UnitY) * 16f,
                    ModContent.ProjectileType<FallingWreckingBall>(), Item.damage / 2, 6f, player.whoAmI, Main.rand.Next(2));
            }
        }
    }

    /// <summary>
    /// Wiki : Hand Hook.txt — les ennemis touchés sont projetés derrière le joueur ; s'ils heurtent un bloc pendant ce
    /// temps, ils reprennent deux fois les dégâts de l'arme. [choix] Vitesse 16, fenêtre de 1 s, pas les boss ni les
    /// ennemis insensibles au recul. [technique] Calculé chez le joueur qui frappe.
    /// </summary>
    public class HandHook : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 63;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 48;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 10);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.boss || target.knockBackResist <= 0f || player.whoAmI != Main.myPlayer)
                return;
            target.velocity = new Vector2(-player.direction * 16f, -5f);
            target.netUpdate = true;
            var fling = target.GetGlobalNPC<HandHookFling>();
            fling.Time = 60;
            fling.Damage = player.GetWeaponDamage(Item) * 2;
        }
    }

    public class HandHookFling : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public int Time, Damage;

        public override void PostAI(NPC npc)
        {
            if (Time <= 0)
                return;
            Time--;
            if (npc.noTileCollide || !(npc.collideX || (npc.collideY && Time < 55)))
                return;
            Time = 0;
            npc.SimpleStrikeNPC(Damage, -Math.Sign(npc.velocity.X), false, 0f, DamageClass.Melee);
            SoundEngine.PlaySound(SoundID.NPCHit18, npc.Center);
        }
    }

    /// <summary>
    /// Wiki : Gel Sword.txt — l'épée et sa vague de gel violette infligent Slime 5 s ; la vague perce une fois, traverse
    /// les blocs et ralentit après le premier ennemi. Page « craftable » sans recette dans les registres : pas de source.
    /// </summary>
    public class GelSword : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 14;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 29;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5.25f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 62;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(silver: 2, copper: 40);
            Item.shoot = ModContent.ProjectileType<GelSlash>();
            Item.shootSpeed = 9f;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.t_Slime, 0f, 0f, 120, new Color(170, 90, 255), 1.1f);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Slimed, 300);
    }

    /// <summary>
    /// Wiki : Flint.txt — une flamme naît aux pieds du joueur à chaque coup (On Fire! 5 s) ; tenu, il charge une attaque à
    /// 156 de dégâts qui lance une vague de feu sur le sol. Armor Crunch 2 s au contact. [choix] Charge = bouton tenu
    /// 1,5 s : le coup suivant est chargé (dégâts x2 et vague), puis la charge repart de zéro ; flamme à 50 %.
    /// La page dit que la Flint ouvre The Exosphere (pas encore dans le jeu).
    /// </summary>
    public class Flint : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 78;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 27;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 48;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 7, silver: 20);
            Item.shoot = ModContent.ProjectileType<FlintFlame>();
            Item.shootSpeed = 12f;
        }

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            if (player.GetModPlayer<FlintPlayer>().ChargedSwing)
                damage *= 2f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var fp = player.GetModPlayer<FlintPlayer>();
            Projectile.NewProjectile(source, player.Bottom - new Vector2(0f, 12f), Vector2.Zero, type, damage / 2, 0f, player.whoAmI);
            if (fp.ChargedSwing)
            {
                Projectile.NewProjectile(source, player.Bottom - new Vector2(0f, 16f), new Vector2(player.direction * 10f, 0f), ModContent.ProjectileType<FlintWave>(), damage, knockback, player.whoAmI);
                SoundEngine.PlaySound(SoundID.Item74, player.Center);
                fp.Hold = 0;
                fp.ChargedSwing = false;
            }
            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.StatDebuffs.ArmorCrunch>(), 120);
    }

    public class FlintPlayer : ModPlayer
    {
        public int Hold;
        public bool ChargedSwing;

        public override void PostUpdate()
        {
            if (Player.HeldItem.type != ModContent.ItemType<Flint>() || !Player.controlUseItem)
            {
                Hold = 0;
                return;
            }
            if (++Hold >= 90 && !ChargedSwing)
            {
                ChargedSwing = true;
                for (int i = 0; i < 12; i++)
                    Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2CircularEdge(30f, 30f), DustID.Torch, Vector2.Zero, 0, default, 1.6f).noGravity = true;
            }
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Summon
{
    /// <summary>
    /// Wiki : Ore Spawner Staff.txt — sentinelle : un antlion enfoui qui ne fait pas de dégâts ; toutes les 20 s, il creuse
    /// et ressort en lâchant un minerai au hasard, de n'importe quel moment de la progression. [choix] 3 à 8 minerais ;
    /// liste : minerais vanilla et de Calamity. Recette du wiki (Antlion Bars, pas encore dans le jeu).
    /// </summary>
    public class OreSpawnerStaff : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 0;
            Item.DamageType = DamageClass.Summon;
            Item.sentry = true;
            Item.mana = 10;
            Item.useTime = Item.useAnimation = 34;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item44;
            Item.width = 18;
            Item.height = 15;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(copper: 20);
            Item.shoot = ModContent.ProjectileType<AntlionBurrower>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, 0, 0f, player.whoAmI);
            player.UpdateMaxTurrets();
            return false;
        }
    }

    /// <summary>
    /// Wiki : Christmas Carol.txt — sentinelle : une cloche flotte sur place ; frappée par un fouet, elle lance une onde
    /// sonore circulaire qui grandit jusqu'à 300 blocs et blesse vite les ennemis qu'elle contient. [choix] Une onde par
    /// seconde au plus ; l'onde atteint 300 blocs en 2 s, un coup toutes les 6 images.
    /// </summary>
    public class ChristmasCarol : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 205;
            Item.DamageType = DamageClass.Summon;
            Item.sentry = true;
            Item.mana = 10;
            Item.useTime = Item.useAnimation = 13;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 10f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item44;
            Item.width = Item.height = 58;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 10);
            Item.shoot = ModContent.ProjectileType<CarolBell>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int p = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
            if (Main.projectile.IndexInRange(p))
                Main.projectile[p].originalDamage = Item.damage;
            player.UpdateMaxTurrets();
            return false;
        }
    }

    /// <summary>
    /// Wiki : Wrenching whip.txt — fouet : 12 de marque ; tire les ennemis qui ne sont pas des boss vers le joueur.
    /// [choix] Rareté absente de l'infobox : Pink (Hardmode, Collector) ; vitesse de traction 12.
    /// </summary>
    public class WrenchingWhip : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<WrenchingWhipProj>(), 46, 5f, 4f, 14);
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 5);
            Item.autoReuse = true;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// Wiki : Winter Breeze.txt — arc automatique : la flèche tirée et une gerbe de 5 flèches de glace qui éclatent à
    /// l'impact (Frostburn 5 s). [choix] Gerbe de ±0,25 rad, flèches de glace à 50 %.
    /// </summary>
    public class WinterBreeze : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 120;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item5;
            Item.width = 42;
            Item.height = 98;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.buyPrice(gold: 80);
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 16f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 5; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.Lerp(-0.25f, 0.25f, i / 4f)) * Main.rand.NextFloat(0.9f, 1.05f),
                    ModContent.ProjectileType<WinterIcicle>(), damage / 2, knockback, player.whoAmI);
            return true;
        }
    }

    /// <summary>
    /// Wiki : Dart Sun.txt (Godterminal Infernatory Blaster dans les recettes) — tire une fléchette et 5 boules de feu qui
    /// tournent au hasard pendant 3 s puis cherchent les ennemis (God Slayer Inferno 5 s). [choix] Boules à 50 % ; la
    /// fléchette tirée est la munition (pas de « God Slayer Dart » dans le jeu).
    /// </summary>
    public class DartSun : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 140;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item63;
            Item.width = 76;
            Item.height = 54;
            Item.scale = 0.6f;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(platinum: 5);
            Item.useAmmo = AmmoID.Dart;
            Item.shoot = ProjectileID.PoisonDartBlowgun;
            Item.shootSpeed = 32f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 5; i++)
                Projectile.NewProjectile(source, position, velocity.SafeNormalize(Vector2.UnitX).RotatedByRandom(1.2f) * 9f, ModContent.ProjectileType<GodterminalFireball>(),
                    damage / 2, knockback / 2f, player.whoAmI, 0f, Main.rand.NextFloat(-0.05f, 0.05f));
            return true;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-10f, 0f);
    }

    /// <summary>
    /// Wiki : Reactor Accelerator.txt — arc : la flèche tirée, une flèche de glace cyan qui tourne autour d'elle et laisse
    /// une Reactive Explosion à son contact (Reactive Flames 4 s), et 2 pierres qui tournent autour de la flèche de glace et
    /// ricochent. [choix] Explosion de 80 px aux dégâts pleins ; pierres à 50 %, lâchées à la mort de la flèche de glace,
    /// 3 rebonds. Rareté « C3 » = CalamityRed (comme la Ghoststreaker).
    /// </summary>
    public class ReactorAccelerator : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1400;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 20f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item5;
            Item.width = 52;
            Item.height = 61;
            Item.scale = 0.7f;
            Item.rare = ModContent.RarityType<CalamityRed>();
            Item.value = Item.sellPrice(platinum: 1);
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 50f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int main = Projectile.NewProjectile(source, position, velocity * 0.5f, type, damage, knockback, player.whoAmI);
            int ice = Projectile.NewProjectile(source, position, velocity * 0.5f, ModContent.ProjectileType<WaterfreezeArrow>(), damage, knockback, player.whoAmI, main);
            for (int i = 0; i < 2; i++)
                Projectile.NewProjectile(source, position, velocity * 0.5f, ModContent.ProjectileType<ReactorStone>(), damage / 2, knockback / 2f, player.whoAmI, ice, i * MathHelper.Pi);
            return false;
        }
    }

    /// <summary>
    /// Wiki : Outplanetary Dartshooter.txt — 4 fléchettes chercheuses : Holy Flames, Frostburn, Plague et Brimstone Flames,
    /// plus Elemental Mix 2 s (infobox). [choix] Une fléchette par debuff, 3 s chacun ; gerbe de ±0,12 rad.
    /// </summary>
    public class OutplanetaryDartshooter : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 60;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item63;
            Item.width = 84;
            Item.height = 34;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(platinum: 1);
            Item.useAmmo = AmmoID.Dart;
            Item.shoot = ProjectileID.PoisonDartBlowgun;
            Item.shootSpeed = 32f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 4; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.Lerp(-0.12f, 0.12f, i / 3f)) * 0.5f, ModContent.ProjectileType<OutplanetaryDart>(), damage, knockback, player.whoAmI, i);
            return false;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-12f, 0f);
    }
}

namespace CalamityFandom.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Wiki : Vehement Gemstone.txt — tire 15 rayons de toutes les couleurs vers les ennemis, jusqu'à 10 ennemis dans un
    /// rayon d'un écran ; 66 mana par attaque, aucun s'il n'y a pas d'ennemi. [choix] Rayon de 1000 px ; sans ennemi, la
    /// gerbe part vers le curseur. Rareté « C4 » du wiki.
    /// </summary>
    public class VehementGemstone : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 6666;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 66;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item72;
            Item.width = 34;
            Item.height = 28;
            Item.rare = ModContent.RarityType<Rarities.RarityC4>();
            Item.value = Item.sellPrice(platinum: 66, gold: 66);
            Item.shoot = ModContent.ProjectileType<GemRay>();
            Item.shootSpeed = 1f;
        }

        public static List<NPC> Targets(Player player) => Main.npc.Where(n => n.CanBeChasedBy() && n.Distance(player.Center) < 1000f)
            .OrderBy(n => n.Distance(player.Center)).Take(10).ToList();

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (Targets(player).Count == 0)
                mult = 0f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var targets = Targets(player);
            for (int i = 0; i < 15; i++)
            {
                Vector2 aim = targets.Count > 0 ? targets[i % targets.Count].Center : Main.MouseWorld;
                Vector2 dir = (aim - position).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.Lerp(-0.3f, 0.3f, i / 14f));
                Projectile.NewProjectile(source, position, dir * 14f, type, damage, knockback, player.whoAmI, targets.Count > 0 ? targets[i % targets.Count].whoAmI : -1, i / 15f);
            }
            return false;
        }
    }

    /// <summary>
    /// Wiki : Neuraze.txt — se charge tant qu'on tient le bouton ; au relâchement, un rayon dont la taille et les dégâts
    /// croissent avec la charge, jusqu'à une minute : ~2000 fois les dégâts et ~10 blocs de large à pleine charge.
    /// [choix] Dégâts x(1 + 1999 t/60 s), largeur de 16 à 160 px, linéaires ; 20 mana au début de la charge.
    /// </summary>
    public class Neuraze : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 125;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 20;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.knockBack = 8f;
            Item.UseSound = SoundID.Item13;
            Item.width = 65;
            Item.height = 30;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<NeurazeHold>();
            Item.shootSpeed = 1f;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;
    }

    /// <summary>
    /// Wiki : A M S.txt — bombe réutilisable (mêmes propriétés qu'une Bomb), seulement du mana ; stats inaltérables, pas de
    /// modificateur.
    /// </summary>
    public class AMS : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 100;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 12;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 0f;
            Item.UseSound = SoundID.Item1;
            Item.width = 36;
            Item.height = 34;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(silver: 30, copper: 24);
            Item.shoot = ProjectileID.Bomb;
            Item.shootSpeed = 5f;
        }

        public override bool? PrefixChance(int pre, UnifiedRandom rand) => false;

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage) => damage = StatModifier.Default;

        public override void ModifyWeaponKnockback(Player player, ref StatModifier knockback) => knockback = StatModifier.Default;

        public override void ModifyWeaponCrit(Player player, ref float crit) => crit = 0f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int p = Projectile.NewProjectile(source, position, velocity, type, 100, 0f, player.whoAmI);
            if (Main.projectile.IndexInRange(p))
                Main.projectile[p].DamageType = DamageClass.Magic;
            return false;
        }
    }

    /// <summary>
    /// Wiki : The Watered Pew Pew.txt — tire très vite une large gerbe de petites bulles à courte portée (Crush Depth 5 s).
    /// [choix] 3 bulles par tir, ±0,35 rad, 20 images de vie.
    /// </summary>
    public class TheWateredPewPew : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 32;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 12;
            Item.useTime = Item.useAnimation = 2;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 0.5f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item85 with { Volume = 0.3f, MaxInstances = 3 };
            Item.width = 30;
            Item.height = 18;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(platinum: 25);
            Item.shoot = ModContent.ProjectileType<WateredPopPop>();
            Item.shootSpeed = 13f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.35f) * Main.rand.NextFloat(0.8f, 1.2f), type, damage, knockback, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Classless
{
    /// <summary>
    /// Wiki : Elusive Feather.txt — une aura autour du joueur pendant une demi-seconde : chaque ennemi touché reçoit presque
    /// tous les debuffs qui font des dégâts (5 s). [choix] use 20 (absent de l'infobox) ; aura de 120 px ; debuffs : ceux
    /// de Calamity qui font des dégâts et les vanilla (feu, givre, poisons, Shadowflame...). Exo Annihilate n'a pas de
    /// page et n'existe nulle part : pas infligé.
    /// </summary>
    public class ElusiveFeather : ModItem
    {
        private static readonly string[] CalamityDebuffs =
        {
            "AstralInfectionDebuff", "BanishingFire", "BrainRot", "BrimstoneFlames", "BurningBlood", "CrushDepth", "Dragonfire", "ElementalMix",
            "GodSlayerInferno", "HolyFlames", "HolyInferno", "Irradiated", "MiracleBlight", "Nightwither", "Plague", "RiptideDebuff", "SagePoison",
            "Shadowflame", "SulphuricPoisoning", "Vaporfied", "VulnerabilityHex", "Voidfrost", "Laceration", "HeavyBleeding", "Shred", "Withered",
            "DemonicFlames", "SearingLava", "StaticDischarge", "VermillionFlux",
        };

        private static readonly int[] VanillaDebuffs =
        {
            BuffID.OnFire, BuffID.OnFire3, BuffID.Frostburn, BuffID.Frostburn2, BuffID.CursedInferno, BuffID.Poisoned, BuffID.Venom,
            BuffID.ShadowFlame, BuffID.Daybreak, BuffID.Bleeding,
        };

        public static IEnumerable<int> Debuffs()
        {
            foreach (int b in VanillaDebuffs)
                yield return b;
            foreach (string n in CalamityDebuffs)
                if (ModContent.TryFind<ModBuff>("CalamityMod", n, out var buff))
                    yield return buff.Type;
        }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 1;
            Item.DamageType = DamageClass.Default;
            Item.crit = -3;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item8;
            Item.width = 34;
            Item.height = 46;
            Item.rare = ItemRarityID.Cyan;
            Item.value = 0;
            Item.shoot = ModContent.ProjectileType<ElusiveAura>();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, 0f, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki : Reactive Flames.txt — pas de régénération ; joueur -45 PV/s et -50 % de réduction des dégâts ; ennemi
    /// -350 PV/s. Infligé pour l'instant par le Reactor Accelerator.
    /// </summary>
    public class ReactiveFlames : WikiDebuff
    {
        protected override int PlayerLoss => 45;
        protected override int NPCLoss => 350;

        protected override void UpdatePlayer(Player player) => player.endurance -= 0.5f;

        protected override void UpdateNPC(NPC npc, int buffTime)
        {
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.IceTorch, 0f, -1.5f, 100, default, 1.2f).noGravity = true;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.WikiBG
{
    /// <summary>Tête de Yharim du Plumage Pow : aller, retour, cercles de traits auriques.</summary>
    public class PlumageHead : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.timeLeft = 600;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.ai[0]++;
            if (Projectile.ai[0] > 18f)
            {
                Projectile.velocity = Projectile.SafeDirectionTo(owner.Center) * 30f;
                if (Projectile.Distance(owner.Center) < 30f)
                    Projectile.Kill();
            }
            else
                Projectile.velocity *= 0.93f;
            Projectile.rotation += 0.3f * owner.direction;
            owner.itemTime = owner.itemAnimation = 2;
            owner.ChangeDir(Projectile.Center.X > owner.Center.X ? 1 : -1);
            if (Projectile.owner == Main.myPlayer && Projectile.ai[0] % 15f == 1f)
                for (int i = 0; i < 8; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (i / 8f * MathHelper.TwoPi).ToRotationVector2() * 8f, ModContent.ProjectileType<AuricBolt>(),
                        (int)(Projectile.damage * 0.3f), 1f, Projectile.owner);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            Vector2 diff = Projectile.Center - owner.MountedCenter;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, owner.MountedCenter - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 200, 80),
                diff.ToRotation(), new Vector2(0f, 0.5f), new Vector2(diff.Length(), 3f), SpriteEffects.None);
            return true;
        }
    }

    /// <summary>Trait aurique (Plumage Pow) : légèrement chercheur.</summary>
    public class AuricBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 400f, 10f, 30f);
            Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Vector2.Zero, 0, default, 1.2f);
            d.noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Electrified, 120);
    }

    /// <summary>Boule qui tombe du ciel (Wrecking Ball) : ai[0] = 0 lanceur, 1 distance.</summary>
    public class FallingWreckingBall : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Melee/WreckingBall";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.scale = 0.7f;
        }

        public override void OnSpawn(IEntitySource source) => Projectile.DamageType = Projectile.ai[0] == 0f ? ModContent.GetInstance<RogueDamageClass>() : DamageClass.Ranged;

        public override void AI()
        {
            Projectile.rotation += 0.2f;
            if (Projectile.timeLeft < 90)
                Projectile.tileCollide = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item70 with { Volume = 0.5f }, Projectile.Center);
            for (int i = 0; i < 8; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Iron);
        }
    }

    /// <summary>Vague de gel (Gel Sword) : perce une fois, traverse les blocs, ralentit après le premier ennemi, Slime 5 s.</summary>
    public class GelSlash : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.alpha = 60;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.t_Slime, 0f, 0f, 120, new Color(170, 90, 255), 1f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Slimed, 300);
            Projectile.velocity *= 0.5f;
        }
    }

    /// <summary>Flamme aux pieds du joueur (Flint) : On Fire! 5 s.</summary>
    public class FlintFlame : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 45;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            for (int i = 0; i < 2; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, -2f, 0, default, 1.5f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 300);
    }

    /// <summary>Vague de feu de la Flint chargée : court sur le sol (gravité), meurt contre un mur.</summary>
    public class FlintWave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 90;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.6f, 12f);
            for (int i = 0; i < 3; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, -3f, 0, default, 2f).noGravity = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                return true;
            Projectile.velocity.Y = 0f;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 300);
    }

    /// <summary>Antlion de l'Ore Spawner Staff : posé au sol ; toutes les 20 s, creuse 1 s puis ressort avec un minerai.</summary>
    public class AntlionBurrower : ModProjectile
    {
        private static readonly int[] VanillaOres =
        {
            ItemID.CopperOre, ItemID.TinOre, ItemID.IronOre, ItemID.LeadOre, ItemID.SilverOre, ItemID.TungstenOre, ItemID.GoldOre, ItemID.PlatinumOre,
            ItemID.Meteorite, ItemID.DemoniteOre, ItemID.CrimtaneOre, ItemID.Hellstone, ItemID.CobaltOre, ItemID.PalladiumOre, ItemID.MythrilOre,
            ItemID.OrichalcumOre, ItemID.AdamantiteOre, ItemID.TitaniumOre, ItemID.ChlorophyteOre, ItemID.LunarOre,
        };

        private static readonly string[] CalamityOres =
            { "AerialiteOre", "CryonicOre", "PerennialOre", "ScoriaOre", "AstralOre", "UelibloomOre", "AuricOre", "HallowedOre", "InfernalSuevite", "ExodiumCluster" };

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.sentry = true;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
        }

        public override bool? CanDamage() => false;

        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        public override void AI()
        {
            Projectile.velocity.X = 0f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 10f);
            Projectile.ai[0]++;
            if (Projectile.ai[0] >= 1200f)
            {
                // Creuse : disparaît une seconde
                Projectile.alpha = Math.Min(255, Projectile.alpha + 20);
                if (Main.rand.NextBool(2))
                    Dust.NewDust(Projectile.BottomLeft - new Vector2(0f, 8f), Projectile.width, 8, DustID.Sand);
                if (Projectile.ai[0] >= 1260f)
                {
                    Projectile.ai[0] = 0f;
                    Projectile.alpha = 0;
                    DropOre();
                }
            }
        }

        private void DropOre()
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            var pool = new List<int>(VanillaOres);
            foreach (string n in CalamityOres)
                if (ModContent.TryFind<ModItem>("CalamityMod", n, out var ore))
                    pool.Add(ore.Type);
            int idx = Item.NewItem(Projectile.GetSource_FromThis(), Projectile.Hitbox, Main.rand.Next(pool), Main.rand.Next(3, 9));
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, idx, 1f);
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
        }
    }

    /// <summary>Cloche de la Christmas Carol : frappée par un fouet du propriétaire, lance une onde.</summary>
    public class CarolBell : ModProjectile
    {
        public override void SetStaticDefaults() => ProjectileID.Sets.MinionTargettingFeature[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 50;
            Projectile.sentry = true;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Summon;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f) * 0.1f;
            if (Projectile.localAI[0] > 0f)
            {
                Projectile.localAI[0]--;
                return;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            Rectangle box = Projectile.Hitbox;
            box.Inflate(8, 8);
            var points = new List<Vector2>();
            foreach (Projectile whip in Main.ActiveProjectiles)
            {
                if (whip.owner != Projectile.owner || !ProjectileID.Sets.IsAWhip[whip.type])
                    continue;
                points.Clear();
                Projectile.FillWhipControlPoints(whip, points);
                if (points.Any(p => box.Contains(p.ToPoint())))
                {
                    Projectile.localAI[0] = 60f;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CarolPulse>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.3f }, Projectile.Center);
                    break;
                }
            }
        }
    }

    /// <summary>Onde de la Christmas Carol : cercle qui grandit jusqu'à 300 blocs en 2 s puis s'efface.</summary>
    public class CarolPulse : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 2;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 140;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }

        private float Radius => Math.Min(4800f, (140 - Projectile.timeLeft) * 40f);

        public override void AI() => Projectile.velocity = Vector2.Zero;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => targetHitbox.Center.ToVector2().Distance(Projectile.Center) < Radius;

        public override bool PreDraw(ref Color lightColor)
        {
            float r = Radius;
            int n = 96;
            Color c = new Color(255, 230, 150) * (Projectile.timeLeft / 140f) * 0.8f;
            for (int i = 0; i < n; i++)
            {
                Vector2 pos = Projectile.Center + (i / (float)n * MathHelper.TwoPi).ToRotationVector2() * r - Main.screenPosition;
                if (pos.X < -20 || pos.Y < -20 || pos.X > Main.screenWidth + 20 || pos.Y > Main.screenHeight + 20)
                    continue;
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, pos, new Rectangle(0, 0, 1, 1), c, 0f, new Vector2(0.5f), 4f, SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Fouet Wrenching whip : 12 de marque, tire vers le joueur les ennemis qui ne sont pas des boss.</summary>
    public class WrenchingWhipProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/WikiBG/Whiphook";

        public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.WhipSettings.Segments = 16;
            Projectile.WhipSettings.RangeMultiplier = 1f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player owner = Main.player[Projectile.owner];
            owner.MinionAttackTargetNPC = target.whoAmI;
            target.GetGlobalNPC<Buffs.WikiWhipTag>().Mark(12);
            if (!target.boss && target.knockBackResist > 0f)
            {
                target.velocity = target.SafeDirectionTo(owner.Center) * 12f;
                target.netUpdate = true;
            }
            Projectile.damage = (int)(Projectile.damage * 0.85f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var points = new List<Vector2>();
            Projectile.FillWhipControlPoints(Projectile, points);
            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector2 diff = points[i + 1] - points[i];
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, points[i] - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(190, 130, 70),
                    diff.ToRotation(), new Vector2(0f, 0.5f), new Vector2(diff.Length() + 1f, 3f), SpriteEffects.None);
            }
            Texture2D tip = TextureAssets.Projectile[Type].Value;
            Vector2 last = points[^1];
            float rot = (points[^1] - points[^2]).ToRotation();
            Main.EntitySpriteDraw(tip, last - Main.screenPosition, null, Lighting.GetColor(last.ToTileCoordinates()), rot, tip.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Flèche de glace (Winter Breeze) : Frostburn 5 s, éclate à l'impact.</summary>
    public class WinterIcicle : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Ammo/IcicleArrow";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.arrow = true;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 15f)
                Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.1f, 16f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Frostburn, 300);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.4f }, Projectile.Center);
            for (int i = 0; i < 8; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Ice, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f));
        }
    }

    /// <summary>Boule de feu du Dart Sun : tourne 3 s (ai[1] = virage par image), puis cherche ; God Slayer Inferno 5 s.</summary>
    public class GodterminalFireball : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 360;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] < 180f)
                Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[1]);
            else
                CalamityUtils.HomeInOnNPC(Projectile, true, 1500f, 16f, 15f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Main.rand.NextBool(2))
                Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Vector2.Zero, 0, default, 1.2f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.GodSlayerInferno>(), 300);
    }

    /// <summary>Flèche de glace du Reactor Accelerator : tourne autour de la flèche ai[0] ; Reactive Explosion au contact.</summary>
    public class WaterfreezeArrow : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/Ammo/IcicleArrow";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
        }

        public override void AI()
        {
            Projectile main = Main.projectile[(int)Projectile.ai[0]];
            Projectile.localAI[0] += 0.3f;
            if (main.active && main.owner == Projectile.owner && main.arrow)
            {
                Vector2 target = main.Center + Projectile.localAI[0].ToRotationVector2() * 24f;
                Projectile.velocity = target - Projectile.Center;
            }
            Projectile.rotation = (main.active ? main.velocity : Projectile.velocity).ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.2f, 0.7f, 0.9f);
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<WikiDarts.DartBlast>(), Projectile.damage, 8f,
                    Projectile.owner, 80f, DustID.IceTorch, ModContent.BuffType<Buffs.ReactiveFlames>());
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f }, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(120, 240, 255), Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Pierre du Reactor Accelerator : tourne autour de la flèche de glace ai[0] (angle ai[1]), puis ricoche 3 fois.</summary>
    public class ReactorStone : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Boulder;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 4;
            Projectile.timeLeft = 300;
            Projectile.scale = 0.35f;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        private bool Free => Projectile.localAI[1] == 1f;

        public override void AI()
        {
            Projectile.rotation += 0.3f;
            if (Free)
                return;
            Projectile ice = Main.projectile[(int)Projectile.ai[0]];
            if (!ice.active || ice.type != ModContent.ProjectileType<WaterfreezeArrow>() || ice.owner != Projectile.owner)
            {
                Projectile.localAI[1] = 1f;
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 16f;
                return;
            }
            Projectile.ai[1] += 0.25f;
            Projectile.velocity = ice.Center + Projectile.ai[1].ToRotationVector2() * 36f - Projectile.Center;
            Projectile.tileCollide = false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (--Projectile.penetrate <= 0)
                return true;
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Free)
                Projectile.velocity = -Projectile.velocity.RotatedByRandom(0.5f);
            else
                Projectile.tileCollide = true;
        }

        public override void PostAI()
        {
            if (Free)
                Projectile.tileCollide = true;
        }
    }

    /// <summary>Fléchette de l'Outplanetary Dartshooter : ai[0] = debuff (Holy Flames, Frostburn, Plague, Brimstone Flames).</summary>
    public class OutplanetaryDart : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PoisonDartBlowgun;

        private static readonly Color[] Colors = { new(255, 220, 80), new(120, 220, 255), new(120, 255, 80), new(255, 80, 60) };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (++Projectile.localAI[0] > 8f)
                CalamityUtils.HomeInOnNPC(Projectile, false, 800f, 16f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, Colors[(int)Projectile.ai[0] % 4].ToVector3() * 0.4f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int buff = (int)Projectile.ai[0] switch
            {
                0 => ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.HolyFlames>(),
                1 => BuffID.Frostburn,
                2 => ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.Plague>(),
                _ => ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.BrimstoneFlames>(),
            };
            target.AddBuff(buff, 180);
            target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.ElementalMix>(), 120);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Colors[(int)Projectile.ai[0] % 4], Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Rayon du Vehement Gemstone : file vers sa cible ai[0] (ou tout droit), couleur ai[1].</summary>
    public class GemRay : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 12;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 4;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            int t = (int)Projectile.ai[0];
            if (t >= 0 && Main.npc[t].active && Main.npc[t].CanBeChasedBy())
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(Main.npc[t].Center) * 14f, 0.1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color c = Main.hslToRgb((Projectile.ai[1] + Main.GlobalTimeWrappedHourly) % 1f, 1f, 0.65f);
            for (int i = 0; i < Projectile.oldPos.Length - 1; i++)
            {
                if (Projectile.oldPos[i + 1] == Vector2.Zero)
                    break;
                Vector2 a = Projectile.oldPos[i] + Projectile.Size / 2f, b = Projectile.oldPos[i + 1] + Projectile.Size / 2f;
                Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, a - Main.screenPosition, new Rectangle(0, 0, 1, 1), c * (1f - i / 12f), (b - a).ToRotation(),
                    new Vector2(0f, 0.5f), new Vector2((b - a).Length() + 1f, 4f), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Charge du Neuraze : suit le joueur tant que le bouton est tenu ; au relâchement, le rayon.</summary>
    public class NeurazeHold : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Magic/Neuraze";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (Projectile.owner == Main.myPlayer)
            {
                Vector2 aim = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX);
                if (aim != Projectile.velocity)
                    Projectile.netUpdate = true;
                Projectile.velocity = aim;
            }
            Projectile.Center = owner.MountedCenter + Projectile.velocity * 30f;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X > 0 ? 1 : -1;
            owner.ChangeDir(Projectile.direction);
            owner.heldProj = Projectile.whoAmI;
            owner.itemTime = owner.itemAnimation = 2;
            owner.itemRotation = (Projectile.velocity * owner.direction).ToRotation();
            if (owner.channel && !owner.noItems && !owner.CCed)
            {
                Projectile.timeLeft = 2;
                Projectile.ai[0] = Math.Min(3600f, Projectile.ai[0] + 1f);
                float charge = Projectile.ai[0] / 3600f;
                if (Main.rand.NextFloat() < 0.3f + charge)
                    Dust.NewDustPerfect(Projectile.Center + Projectile.velocity * 30f + Main.rand.NextVector2Circular(20f, 20f) * (1f + charge), DustID.Torch, Vector2.Zero, 0, default, 1f + charge).noGravity = true;
                return;
            }
            if (Projectile.owner == Main.myPlayer)
            {
                float t = Projectile.ai[0] / 3600f;
                int damage = (int)Math.Min(int.MaxValue / 2, Projectile.damage * (1f + 1999f * t));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, ModContent.ProjectileType<NeurazeBeam>(), damage, Projectile.knockBack,
                    Projectile.owner, MathHelper.Lerp(16f, 160f, t));
                SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.6f }, Projectile.Center);
            }
            Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation + (Projectile.spriteDirection < 0 ? MathHelper.Pi : 0f),
                tex.Size() / 2f, 0.5f, Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Rayon du Neuraze : ai[0] = largeur ; 2400 px, un coup par ennemi.</summary>
    public class NeurazeBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private const float Length = 2400f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI() => Projectile.Center = Main.player[Projectile.owner].MountedCenter + Projectile.velocity.SafeNormalize(Vector2.UnitX) * 40f - Projectile.velocity;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + dir * Length, Projectile.ai[0], ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            float fade = Projectile.timeLeft / 30f;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(255, 120, 40) * fade,
                dir.ToRotation(), new Vector2(0f, 0.5f), new Vector2(Length, Projectile.ai[0]), SpriteEffects.None);
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.White * fade,
                dir.ToRotation(), new Vector2(0f, 0.5f), new Vector2(Length, Projectile.ai[0] * 0.4f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Bulle de The Watered Pew Pew : courte portée, Crush Depth 5 s.</summary>
    public class WateredPopPop : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 20;
            Projectile.alpha = 40;
        }

        public override void AI() => Projectile.velocity *= 0.97f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.CrushDepth>(), 300);

        public override void OnKill(int timeLeft) => Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Blue);
    }

    /// <summary>Aura de l'Elusive Feather : suit le joueur une demi-seconde ; tous les debuffs qui font des dégâts, 5 s.</summary>
    public class ElusiveAura : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 240;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 30;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.Center = Main.player[Projectile.owner].Center;
            for (int i = 0; i < 4; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(120f, 120f), DustID.RainbowMk2, Vector2.Zero, 0,
                    Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 1f).noGravity = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => targetHitbox.Center.ToVector2().Distance(Projectile.Center) < 120f + targetHitbox.Width / 2f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            foreach (int b in Items.Weapons.Classless.ElusiveFeather.Debuffs())
                target.AddBuff(b, 300);
        }
    }

    public class WikiWeapons1129Checks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                t.Expect(Items.Weapons.Classless.ElusiveFeather.Debuffs().Count() >= 30, "Elusive Feather : debuffs de Calamity trouvés par leur nom");
                foreach (string n in new[] { "AerialiteOre", "AuricOre", "ExodiumCluster" })
                    t.Expect(ModContent.TryFind<ModItem>("CalamityMod", n, out _), $"Ore Spawner Staff : minerai {n}");
                int dart = ModContent.ItemType<Items.Weapons.Ranged.OutplanetaryDartshooter>();
                t.Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == dart && !r.Disabled), "recette du wiki de l'Outplanetary Dartshooter");
            });
        }
    }
}
