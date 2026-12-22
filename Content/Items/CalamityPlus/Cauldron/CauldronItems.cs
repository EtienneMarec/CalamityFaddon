using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Modes;
using CalamityFandom.Content.NPCs.TheCauldron;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// Items cited by The Cauldron.txt that have no page on the Fandom (22/12): Calamity++ only (docs/OBJETS_CITES.md, section 10).
// [choix] All their values. No image on the wiki: Terraria images, tinted.

namespace CalamityFandom.Content.Items.CalamityPlus.Cauldron
{
    public abstract class CauldronItem : ModItem, ICalamityPlusOnly
    {
        protected abstract int Image { get; }
        protected virtual Color Tint => new Color(255, 170, 90);
        protected virtual int Research => 1;
        public override string Texture => "Terraria/Images/Item_" + Image;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = Research;

        public override void SetDefaults()
        {
            Item.width = Item.height = 24;
            Item.rare = ItemRarityID.Orange;
            Item.color = Tint;
        }
    }

    /// <summary>
    /// Wiki: Burning Brand.txt (page written for the mod). Summons The Cauldron in the Underworld, not consumed.
    /// Recipe (register of the Hellforge): 10 Hellstone, 20 Obsidian, 3 Fireblossom: nothing that drops from a boss.
    /// </summary>
    public class BurningBrand : CauldronItem
    {
        protected override int Image => ItemID.WandofSparking;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 5;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.useAnimation = Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.value = 0;
        }

        public override bool CanUseItem(Player player) => player.ZoneUnderworldHeight && !NPC.AnyNPCs(ModContent.NPCType<TheCauldron>());

        public override bool? UseItem(Player player)
        {
            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            if (player.whoAmI != Main.myPlayer)
                return true;
            int type = ModContent.NPCType<TheCauldron>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }

    /// <summary>Wiki: Molten Matter.txt. Material (25-30, 30-40 in Expert), 50 Hot Balls with a Molten Bar.</summary>
    public class MoltenMatter : CauldronItem
    {
        protected override int Image => ItemID.Gel;
        protected override Color Tint => new Color(255, 120, 30);
        protected override int Research => 25;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 5);
        }
    }

    /// <summary>Wiki: Molten Bar.txt. Dropped by the boss, found in lava crates after it, made of 4 Molten Ore.</summary>
    public class MoltenBar : CauldronItem
    {
        protected override int Image => ItemID.HellstoneBar;
        protected override Color Tint => new Color(255, 225, 120);
        protected override int Research => 25;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 45);
        }
    }

    /// <summary>Wiki: Molten Ore.txt. Generated in the ash of the Underworld when the boss is beaten for the first time.</summary>
    public class MoltenOre : CauldronItem
    {
        protected override int Image => ItemID.Hellstone;
        protected override Color Tint => new Color(255, 225, 120);
        protected override int Research => 100;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.MoltenOreTile>());
            base.SetDefaults();
            Item.width = Item.height = 16;
            Item.value = Item.sellPrice(silver: 7);
        }
    }

    /// <summary>
    /// Wiki: Flame.txt. "In Hardmode" (10-20, 15-30 in Expert), like the Cursed Flames and the Ichor of the evil bosses.
    /// Material of the Flask of Fire.
    /// </summary>
    public class Flame : CauldronItem
    {
        protected override int Image => ItemID.CursedFlame;
        protected override Color Tint => new Color(255, 255, 255);
        protected override int Research => 25;
        public override string Texture => "CalamityFandom/Content/NPCs/TheCauldron/Infernal";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 9);
        }
    }

    /// <summary>
    /// Wiki: Cauldron's Contents.txt. Always dropped. When its wearer is hurt, five drops of magma rain on the enemies around;
    /// +5% damage, +10% under 50% life.
    /// </summary>
    public class CauldronsContents : CauldronItem
    {
        protected override int Image => ItemID.LavaBucket;
        protected override Color Tint => Color.White;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<CauldronPlayer>().Contents = true;
            player.GetDamage(DamageClass.Generic) += player.statLife <= player.statLifeMax2 / 2 ? 0.10f : 0.05f;
        }
    }

    /// <summary>Wiki: Kevlar Glove.txt. +8% rogue damage, +10% rogue velocity, 2 defense.</summary>
    public class KevlarGlove : CauldronItem
    {
        protected override int Image => ItemID.TitanGlove;
        protected override Color Tint => new Color(150, 150, 160);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.accessory = true;
            Item.defense = 2;
            Item.value = Item.sellPrice(gold: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<RogueDamageClass>() += 0.08f;
            player.Calamity().rogueVelocity += 0.10f;
        }
    }

    /// <summary>
    /// Wiki: Scorched Worm Tooth.txt. "The Dryad will begin selling the Scorched Worm Tooth in Expert Mode" after the boss. Attacks
    /// set enemies on fire for 3 s; 5% damage reduction, +5% movement speed.
    /// </summary>
    public class ScorchedWormTooth : CauldronItem
    {
        protected override int Image => ItemID.WormTooth;
        protected override Color Tint => new Color(255, 140, 60);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.accessory = true;
            Item.expert = true;
            Item.value = Item.buyPrice(gold: 10);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<CauldronPlayer>().Tooth = true;
            player.endurance += 0.05f;
            player.moveSpeed += 0.05f;
        }
    }

    public class CauldronPlayer : ModPlayer
    {
        public bool Contents, Tooth;

        public override void ResetEffects() => Contents = Tooth = false;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Tooth)
                target.AddBuff(BuffID.OnFire, 3 * 60);
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!Contents || Player.whoAmI != Main.myPlayer)
                return;
            for (int i = 0; i < 5; i++)
                Projectile.NewProjectile(Player.GetSource_OnHurt(info.DamageSource), Player.Center + new Vector2(Main.rand.NextFloat(-180f, 180f), -420f),
                    new Vector2(Main.rand.NextFloat(-1f, 1f), 8f), ModContent.ProjectileType<Projectiles.Cauldron.HellrainDrop>(), 25, 1f, Player.whoAmI);
        }
    }

    /// <summary>The Dryad's Scorched Worm Tooth; Molten Bars in the "Melt Crates" (no page: the lava crates).</summary>
    public class CauldronAftermath : GlobalNPC
    {
        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType == NPCID.Dryad)
                shop.Add(ModContent.ItemType<ScorchedWormTooth>(), new Condition("Mods.CalamityFandom.Conditions.CauldronDowned",
                    () => CauldronSystem.Downed && Main.expertMode && !FandomMode.IsFull));
        }
    }

    public class CauldronCrates : GlobalItem
    {
        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type is ItemID.LavaCrate or ItemID.LavaCrateHard && !FandomMode.IsFull)
                itemLoot.Add(ItemDropRule.ByCondition(DropHelper.If(() => CauldronSystem.Downed, () => CauldronSystem.Downed,
                    Language.GetTextValue("Mods.CalamityFandom.Conditions.CauldronCrate")), ModContent.ItemType<MoltenBar>(), 3, 4, 9));
        }
    }

    /// <summary>Wiki: Burnt Eyeball.txt. Pet (10%): a charred eye that floats beside the player.</summary>
    public class BurntEyeball : CauldronItem
    {
        protected override int Image => ItemID.SuspiciousLookingEye;
        protected override Color Tint => new Color(120, 80, 70);

        public override void SetDefaults()
        {
            Item.DefaultToVanitypet(ModContent.ProjectileType<Projectiles.Cauldron.BurntEyeballPet>(), ModContent.BuffType<BurntEyeballBuff>());
            base.SetDefaults();
            Item.value = Item.sellPrice(gold: 1);
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                player.AddBuff(Item.buffType, 3600);
            return true;
        }
    }

    public class BurntEyeballBuff : Buffs.WikiPetBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.EyeballSpring;
        protected override int PetType => ModContent.ProjectileType<Projectiles.Cauldron.BurntEyeballPet>();
    }
}

namespace CalamityFandom.Content.Tiles
{
    /// <summary>Molten Ore of The Cauldron: 65% pickaxe power like Hellstone. Terraria's Hellstone, tinted gold.</summary>
    public class MoltenOreTile : ModTile
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.Hellstone;

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 460;
            Main.tileMerge[Type][TileID.Ash] = Main.tileMerge[TileID.Ash][Type] = true;
            TileID.Sets.Ore[Type] = true;
            TileID.Sets.OreMergesWithMud[Type] = true;
            AddMapEntry(new Color(255, 200, 70), Language.GetText("Mods.CalamityFandom.Items.MoltenOre.DisplayName"));
            DustType = DustID.Torch;
            HitSound = SoundID.Tink;
            MinPick = 65;
            MineResist = 2f;
            RegisterItemDrop(ModContent.ItemType<Items.CalamityPlus.Cauldron.MoltenOre>());
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) => (r, g, b) = (0.6f, 0.4f, 0.1f);

        public override void DrawEffects(int i, int j, Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref Terraria.DataStructures.TileDrawInfo drawData)
            => drawData.finalColor = new Color(255, 235, 130);
    }
}
