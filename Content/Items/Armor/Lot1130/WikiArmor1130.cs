using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// Lot du 30/11 (8) : ensembles d'armure du wiki. Comme le lot AN, le rendu porté reprend une armure de Calamity
// (provisoire, docs/SPRITES.md) : Corpulent = Bloodflare, Banana Clown = Prismatic, Grarble = Marnite Architect,
// Entropic = Demonshade, Animatronic = Lunic Corps, Abyssal = Fathom Swarmer, Hadopelagic = Omega Blue. Les pièces
// « Shoes / Boots » se portent en accessoire (pas d'emplacement de bottes). Recettes du wiki.

namespace CalamityFandom.Content.Items.Armor.Lot1130
{
    /// <summary>Pièce de ce lot : StandInArmor + bonus de pièce.</summary>
    public abstract class Armor1130 : StandInArmor
    {
        protected static Armor1130Player Of(Player player) => player.GetModPlayer<Armor1130Player>();
    }

    /// <summary>Bottes portées en accessoire (Corpulent Shoes, Banana Clown Boots).</summary>
    public abstract class Boots1130 : ModItem
    {
        protected abstract int Defense { get; }
        protected abstract int Rarity { get; }
        protected abstract int SellCopper { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 10;
            Item.accessory = true;
            Item.defense = Defense;
            Item.rare = Rarity;
            Item.value = SellCopper * 5;
        }
    }

    // ------------------------------------------------------------------ Corpulent

    /// <summary>
    /// Wiki : Corpulent coverings.txt — 4 pièces (7 Disgusting Meat en tout) : Mask +2 dégâts de mêlée, Chestplate +5, Pants
    /// +3 et +6 % de vitesse, Shoes (accessoire) +6 % de vitesse. Ensemble : toutes les attaques infligent Burning Blood 10 s ;
    /// « removes the melee speed cap » : **[technique]** Calamity 2.2.2 n'a plus de plafond de vitesse de mêlée.
    /// </summary>
    public abstract class CorpulentPiece : Armor1130
    {
        protected override int Rarity => ItemRarityID.Blue;
        protected override int SellCopper => 2000;
    }

    public class CorpulentMask : CorpulentPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "Bloodflare/BloodflareHeadMelee";
        protected override int Defense => 3;

        public override void UpdateEquip(Player player) => player.GetDamage<MeleeDamageClass>().Flat += 2;

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<CorpulentChestplate>() && legs.type == ModContent.ItemType<CorpulentPants>();

        public override void UpdateArmorSet(Player player)
        {
            if (!Of(player).CorpulentShoes)
                return;
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WikiArmor.Corpulent");
            Of(player).CorpulentSet = true;
        }
    }

    public class CorpulentChestplate : CorpulentPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "Bloodflare/BloodflareBodyArmor";
        protected override int Defense => 6;

        public override void UpdateEquip(Player player) => player.GetDamage<MeleeDamageClass>().Flat += 5;
    }

    public class CorpulentPants : CorpulentPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "Bloodflare/BloodflareCuisses";
        protected override int Defense => 4;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<MeleeDamageClass>().Flat += 3;
            player.moveSpeed += 0.06f;
        }
    }

    public class CorpulentShoes : Boots1130
    {
        protected override int Defense => 1;
        protected override int Rarity => ItemRarityID.Blue;
        protected override int SellCopper => 2000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed += 0.06f;
            player.GetModPlayer<Armor1130Player>().CorpulentShoes = true;
        }
    }

    // ------------------------------------------------------------------ Banana Clown

    /// <summary>
    /// Wiki : Banana Clown armor.txt — lâchées par les Banana Clowns (33 % par pièce, butin du wiki) : Mask, Sleeves, Pants +2
    /// dégâts magiques chacune, Pants et Boots (accessoire) +7 % de vitesse. Ensemble : manger un fruit donne 10 s de mana
    /// illimité et +10 % de dégâts magiques, une fois par minute.
    /// </summary>
    public abstract class BananaClownPiece : Armor1130
    {
        protected override int Rarity => ItemRarityID.Blue;
        protected override int SellCopper => 2000;

        public override void UpdateEquip(Player player) => player.GetDamage<MagicDamageClass>().Flat += 2;
    }

    public class BananaClownMask : BananaClownPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "Prismatic/PrismaticHelmet";
        protected override int Defense => 1;

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<BananaClownSleeves>() && legs.type == ModContent.ItemType<BananaClownPants>();

        public override void UpdateArmorSet(Player player)
        {
            if (!Of(player).BananaBoots)
                return;
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WikiArmor.BananaClown");
            Of(player).BananaSet = true;
        }
    }

    public class BananaClownSleeves : BananaClownPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "Prismatic/PrismaticRegalia";
        protected override int Defense => 2;
    }

    public class BananaClownPants : BananaClownPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "Prismatic/PrismaticGreaves";
        protected override int Defense => 2;

        public override void UpdateEquip(Player player)
        {
            base.UpdateEquip(player);
            player.moveSpeed += 0.07f;
        }
    }

    public class BananaClownBoots : Boots1130
    {
        protected override int Defense => 1;
        protected override int Rarity => ItemRarityID.Blue;
        protected override int SellCopper => 2000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed += 0.07f;
            player.GetModPlayer<Armor1130Player>().BananaBoots = true;
        }
    }

    // ------------------------------------------------------------------ Grarble

    /// <summary>
    /// Wiki : Grarble coverings.txt — Weighted Helm +5 % de dégâts à distance, Platemail +3 % de critique à distance, Greaves
    /// +7 % de vitesse. Ensemble : des coups à distance qui s'enchaînent sans être touché donnent jusqu'à 10 défense, perdue
    /// au premier coup reçu. [choix] +1 défense par seconde de coups enchaînés (un coup à distance toutes les 1,5 s au plus).
    /// </summary>
    public abstract class GrarblePiece : Armor1130
    {
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 20 * 100;
    }

    public class GrarbleWeightedHelm : GrarblePiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "MarniteArchitect/MarniteArchitectHeadgear";
        protected override int Defense => 3;

        public override void UpdateEquip(Player player) => player.GetDamage<RangedDamageClass>() += 0.05f;

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<GrarblePlatemail>() && legs.type == ModContent.ItemType<GrarbleGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WikiArmor.Grarble");
            Of(player).GrarbleSet = true;
        }
    }

    public class GrarblePlatemail : GrarblePiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "MarniteArchitect/MarniteArchitectToga";
        protected override int Defense => 4;

        public override void UpdateEquip(Player player) => player.GetCritChance<RangedDamageClass>() += 3f;
    }

    public class GrarbleGreaves : GrarblePiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "MarniteArchitect/MarniteArchitectToga";
        protected override int Defense => 2;

        public override void UpdateEquip(Player player) => player.moveSpeed += 0.07f;
    }

    // ------------------------------------------------------------------ Entropic

    /// <summary>
    /// Wiki : Entropic Armor.txt — multiclasse, après Umbrus (qui en lâche une pièce, 50 % : TODO avec le boss). Skull 30
    /// défense, +40 % de dégâts, +140 PV et mana ; Tunic 20, +20 %, +60 PV et mana, 40 % de chances de ne pas consommer
    /// munitions, mana ou armes de spy ; Boots 30, +60 % de vitesse, 40 % de même. Ensemble : +80 % de dégâts et de vitesse,
    /// toutes les attaques infligent Umbric Fumes (« Umbrus Fumes » du wiki). [technique] Le mana économisé est une baisse
    /// du coût de 40 % par pièce.
    /// </summary>
    public abstract class EntropicPiece : Armor1130
    {
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 1000000;
    }

    public class EntropicSkull : EntropicPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "Demonshade/DemonshadeHelm";
        protected override int Defense => 30;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<GenericDamageClass>() += 0.4f;
            player.statLifeMax2 += 140;
            player.statManaMax2 += 140;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<EntropicTunic>() && legs.type == ModContent.ItemType<EntropicBoots>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WikiArmor.Entropic");
            player.GetDamage<GenericDamageClass>() += 0.8f;
            player.moveSpeed += 0.8f;
            Of(player).EntropicSet = true;
        }
    }

    public class EntropicTunic : EntropicPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "Demonshade/DemonshadeBreastplate";
        protected override int Defense => 20;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<GenericDamageClass>() += 0.2f;
            player.statLifeMax2 += 60;
            player.statManaMax2 += 60;
            player.manaCost -= 0.4f;
            Of(player).SaveChance += 0.4f;
        }
    }

    public class EntropicBoots : EntropicPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "Demonshade/DemonshadeGreaves";
        protected override int Defense => 30;

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.6f;
            player.manaCost -= 0.4f;
            Of(player).SaveChance += 0.4f;
        }
    }

    // ------------------------------------------------------------------ Animatronic

    /// <summary>
    /// Wiki : Animatronic Armor.txt — 30 défense par pièce, lâchée par l'Evil Animatronic. Ensemble : +120 % de dégâts de spy,
    /// +30 % de vitesse, +50 % de critique ; à discrétion pleine, dash d'ombre (double appui) qui traverse ennemis et
    /// projectiles ; sortir de la discrétion rend Confused les ennemis proches. Un coup de plus de 100, l'eau ou la pluie
    /// dehors déclenchent les ressorts : Springlocked 60 s (vide la vie jusqu'à 1 PV).
    /// [choix] Dash du Tabi, invincible pendant 0,5 s ; Confused 3 s à 15 blocs ; chute : 10 % par pièce.
    /// [technique] Le dash ne traverse pas les murs.
    /// </summary>
    public abstract class AnimatronicPiece : Armor1130
    {
        protected override int Rarity => ModContent.RarityType<CosmicPurple>();
        protected override int SellCopper => 12000;
    }

    public class AnimatronicHead : AnimatronicPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "LunicCorps/LunicCorpsHelmet";
        protected override int Defense => 30;

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<AnimatronicTorso>() && legs.type == ModContent.ItemType<AnimatronicLegs>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WikiArmor.Animatronic");
            player.GetDamage<RogueDamageClass>() += 1.2f;
            player.moveSpeed += 0.3f;
            player.GetCritChance<GenericDamageClass>() += 50f;
            var cal = player.Calamity();
            cal.wearingRogueArmor = true;
            cal.rogueStealthMax += 1f;
            Of(player).AnimatronicSet = true;
        }
    }

    public class AnimatronicTorso : AnimatronicPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "LunicCorps/LunicCorpsVest";
        protected override int Defense => 30;
    }

    public class AnimatronicLegs : AnimatronicPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "LunicCorps/LunicCorpsBoots";
        protected override int Defense => 30;
    }

    // ------------------------------------------------------------------ Abyssal / Hadopelagic

    /// <summary>
    /// Wiki : Abyssal armor.txt — Helmet 25 et Body Armor 30 : moins de souffle perdu dans l'Abysse (Depth Charm de Calamity) ;
    /// Greaves 25 : nage libre, glace. Ensemble : +3 % de vitesse dans l'eau, -50 % hors de l'eau, immunité à Irradiated.
    /// [technique] « Removes the bleed effect » et « -30 dégâts par seconde sans souffle » : non faits (effets internes de
    /// Calamity).
    /// </summary>
    public abstract class AbyssalPiece : Armor1130
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 96000;
    }

    public class AbyssalHelmet : AbyssalPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "FathomSwarmer/FathomSwarmerVisage";
        protected override int Defense => 25;

        public override void UpdateEquip(Player player) => player.Calamity().depthCharm = true;

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<AbyssalBodyArmor>() && legs.type == ModContent.ItemType<AbyssalGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WikiArmor.Abyssal");
            player.moveSpeed += player.wet ? 0.03f : -0.5f;
            player.buffImmune[ModContent.BuffType<Irradiated>()] = true;
        }
    }

    public class AbyssalBodyArmor : AbyssalPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "FathomSwarmer/FathomSwarmerBreastplate";
        protected override int Defense => 30;

        public override void UpdateEquip(Player player) => player.Calamity().depthCharm = true;
    }

    public class AbyssalGreaves : AbyssalPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "FathomSwarmer/FathomSwarmerBoots";
        protected override int Defense => 25;

        public override void UpdateEquip(Player player)
        {
            player.accFlipper = true;
            player.iceSkate = true;
        }
    }

    /// <summary>
    /// Wiki : Hadopelagic armor.txt — Helmet 33 et Body Armor 34 : souffle (Depth Charm), le corps a aussi l'Anechoic Plating ;
    /// Greaves 33 : nage, glace, chute plus rapide dans les liquides. Ensemble : +5 % de vitesse dans l'eau, -60 % hors de
    /// l'eau, immunité à Irradiated et Sulphuric Poisoning ; plaques : -15 % de dégâts subis (-3 % par point d'usure),
    /// usées par un coup de plus de 50, cassées après 3, refaites en 3 minutes.
    /// </summary>
    public abstract class HadopelagicPiece : Armor1130
    {
        protected override int Rarity => ModContent.RarityType<Turquoise>();
        protected override int SellCopper => 240000;
    }

    public class HadopelagicHelmet : HadopelagicPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "OmegaBlue/OmegaBlueHelmet";
        protected override int Defense => 33;

        public override void UpdateEquip(Player player) => player.Calamity().depthCharm = true;

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<HadopelagicBodyArmor>() && legs.type == ModContent.ItemType<HadopelagicGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WikiArmor.Hadopelagic");
            player.moveSpeed += player.wet ? 0.05f : -0.6f;
            player.buffImmune[ModContent.BuffType<Irradiated>()] = true;
            player.buffImmune[ModContent.BuffType<SulphuricPoisoning>()] = true;
            Of(player).HadopelagicSet = true;
        }
    }

    public class HadopelagicBodyArmor : HadopelagicPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "OmegaBlue/OmegaBlueChestplate";
        protected override int Defense => 34;

        public override void UpdateEquip(Player player)
        {
            player.Calamity().depthCharm = true;
            player.Calamity().anechoicPlating = true;
        }
    }

    public class HadopelagicGreaves : HadopelagicPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "OmegaBlue/OmegaBlueTentacles";
        protected override int Defense => 33;

        public override void UpdateEquip(Player player)
        {
            player.accFlipper = true;
            player.iceSkate = true;
            if (player.wet && !player.controlJump)
                player.velocity.Y = Math.Min(player.velocity.Y + 0.3f, 12f);
        }
    }

    // ------------------------------------------------------------------ effets

    public class Armor1130Player : ModPlayer
    {
        public bool CorpulentShoes, CorpulentSet, BananaBoots, BananaSet, GrarbleSet, EntropicSet, AnimatronicSet, HadopelagicSet;
        public float SaveChance;

        private int bananaTime, bananaCooldown;
        private int grarbleDefense, grarbleTimer, grarbleLastHit;
        private int plates = 3, plateRegen;
        private bool wasStealthFull;
        private int phaseTime;

        public override void ResetEffects()
        {
            CorpulentShoes = CorpulentSet = BananaBoots = BananaSet = GrarbleSet = EntropicSet = AnimatronicSet = HadopelagicSet = false;
            SaveChance = 0f;
        }

        public override void PostUpdateEquips()
        {
            if (bananaCooldown > 0)
                bananaCooldown--;
            if (bananaTime > 0)
            {
                bananaTime--;
                Player.manaCost = 0f;
                Player.GetDamage<MagicDamageClass>() += 0.1f;
            }
            if (GrarbleSet)
            {
                if (++grarbleLastHit > 90)
                {
                    grarbleTimer = 0;
                    grarbleDefense = 0;
                }
                else if (++grarbleTimer >= 60)
                {
                    grarbleTimer = 0;
                    grarbleDefense = Math.Min(10, grarbleDefense + 1);
                }
                Player.statDefense += grarbleDefense;
            }
            if (HadopelagicSet && plates <= 0 && ++plateRegen >= 3 * 60 * 60)
            {
                plates = 3;
                plateRegen = 0;
            }
            if (AnimatronicSet)
                Animatronic();
        }

        private void Animatronic()
        {
            var cal = Player.Calamity();
            bool full = cal.rogueStealth >= cal.rogueStealthMax && cal.rogueStealthMax > 0f;
            if (full && Player.dashType == 0)
                Player.dashType = 1;
            if (full && Player.dashDelay == -1 && phaseTime <= 0)
            {
                phaseTime = 30;
                Player.immune = true;
                Player.immuneTime = Math.Max(Player.immuneTime, 30);
            }
            if (phaseTime > 0)
                phaseTime--;
            // Sortie de discrétion : ennemis proches Confused
            if (wasStealthFull && cal.rogueStealth < cal.rogueStealthMax * 0.5f && Player.whoAmI == Main.myPlayer)
                foreach (var npc in Main.ActiveNPCs)
                    if (!npc.friendly && npc.Distance(Player.Center) < 15 * 16f)
                        npc.AddBuff(BuffID.Confused, 180);
            wasStealthFull = full;
            // L'eau, ou la pluie dehors, déclenchent les ressorts
            if (Player.wet && !Player.lavaWet || Main.raining && Player.ZoneOverworldHeight && !Player.behindBackWall)
                Player.AddBuff(ModContent.BuffType<Springlocked>(), 60 * 60);
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (HadopelagicSet && plates > 0)
                modifiers.FinalDamage *= 1f - (0.15f - 0.03f * (3 - plates));
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            grarbleDefense = 0;
            grarbleTimer = 0;
            if (HadopelagicSet && info.Damage > 50 && plates > 0)
                plates--;
            if (AnimatronicSet && info.Damage > 100)
                Player.AddBuff(ModContent.BuffType<Springlocked>(), 60 * 60);
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnAnyHit(target, item.DamageType);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) => OnAnyHit(target, proj.DamageType);

        private void OnAnyHit(NPC target, DamageClass type)
        {
            if (CorpulentSet)
                target.AddBuff(ModContent.BuffType<BurningBlood>(), 600);
            if (EntropicSet)
                target.AddBuff(ModContent.BuffType<UmbricFumes>(), 180);
            if (GrarbleSet && type.CountsAsClass(DamageClass.Ranged))
                grarbleLastHit = 0;
        }

        public override bool CanConsumeAmmo(Item weapon, Item ammo) => SaveChance <= 0f || Main.rand.NextFloat() >= SaveChance;

        /// <summary>Banana Clown : manger un fruit.</summary>
        public override void PostItemCheck()
        {
            if (!BananaSet || bananaCooldown > 0 || Player.itemAnimation != 1 || !Fruits.Contains(Player.HeldItem.type))
                return;
            bananaTime = 10 * 60;
            bananaCooldown = 60 * 60;
        }

        private static readonly HashSet<int> Fruits = new()
        {
            ItemID.Apple, ItemID.Apricot, ItemID.Banana, ItemID.BlackCurrant, ItemID.BloodOrange, ItemID.Cherry, ItemID.Coconut, ItemID.Dragonfruit,
            ItemID.Elderberry, ItemID.Grapefruit, ItemID.Lemon, ItemID.Mango, ItemID.Peach, ItemID.Pineapple, ItemID.Plum, ItemID.Rambutan,
            ItemID.Starfruit, ItemID.SpicyPepper, ItemID.Pomegranate,
        };
    }

    /// <summary>Armes de spy consommables : chances de ne pas être consommées (Entropic).</summary>
    public class EntropicRogueSave : GlobalItem
    {
        public override bool ConsumeItem(Item item, Player player)
        {
            float chance = player.GetModPlayer<Armor1130Player>().SaveChance;
            return !(chance > 0f && item.consumable && item.CountsAsClass<RogueDamageClass>() && Main.rand.NextFloat() < chance);
        }
    }

    /// <summary>Animatronic Armor : 10 % par pièce sur l'Evil Animatronic ([choix], la page ne donne pas de chance).</summary>
    public class AnimatronicDrop : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            // Ennemi généré (WikiData/enemies.json) : nom interne, la table des noms n'existe pas encore à ce moment
            if (!ModContent.TryFind<ModNPC>("CalamityFandom", "EvilAnimatronic", out var animatronic) || npc.type != animatronic.Type)
                return;
            foreach (int piece in new[] { ModContent.ItemType<AnimatronicHead>(), ModContent.ItemType<AnimatronicTorso>(), ModContent.ItemType<AnimatronicLegs>() })
            {
                var rule = ItemDropRule.Common(piece, 10);
                npcLoot.Add(rule);
                WikiLoot.Keep.Add(rule);
            }
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Wiki : Animatronic Armor.txt (debuff « Springlocked! ») — vide la vie (-30 PV/s) sans descendre sous 1 PV.</summary>
    public class Springlocked : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/Springlocked";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.statLife <= 1)
                return;
            if (player.lifeRegen > 0)
                player.lifeRegen = 0;
            player.lifeRegenTime = 0;
            player.lifeRegen -= 60;
        }
    }

    public class SpringlockedPlayer : ModPlayer
    {
        public override void UpdateBadLifeRegen()
        {
            if (Player.HasBuff<Springlocked>() && Player.statLife <= 1 && Player.lifeRegen < 0)
                Player.lifeRegen = 0;
        }
    }
}
