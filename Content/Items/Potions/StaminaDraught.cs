using CalamityFandom.Common.Stamina;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Potions
{
    /// Wiki: Stamina Draught.txt
    /// <summary>
    /// Potion invented for Calamity++ (no page; requested on 30/11, 2nd feedback): restores half of the max Stamina
    /// (and so stops a Panic Attack), in exchange for Stamina Sickness 60 s, during which it cannot be drunk again.
    /// Craftable only in Calamity++ (Balance/stamina.json → draught). [choix] Name, effect, recipe (Bottled Water,
    /// Feather, Blinkroot, on a Placed Bottle: the feather of "The feather falls...") and placeholder sprite (the game's
    /// Featherfall Potion, `docs/SPRITES.md`).
    /// </summary>
    public class StaminaDraught : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.FeatherfallPotion;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 30;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useTime = Item.useAnimation = 17;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;
            Item.consumable = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 4);
        }

        public override bool CanUseItem(Player player) => StaminaPlayer.Get(player).Active && !player.HasBuff<StaminaSickness>();

        public override bool? UseItem(Player player)
        {
            var stamina = StaminaPlayer.Get(player);
            stamina.Gain(stamina.Max * 0.5f);
            player.AddBuff(ModContent.BuffType<StaminaSickness>(), 60 * 60);
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BottledWater)
                .AddIngredient(ItemID.Feather)
                .AddIngredient(ItemID.Blinkroot)
                .AddTile(TileID.Bottles)
                .AddCondition(new Condition(Language.GetText("Mods.CalamityFandom.Conditions.CalamityPlus"), () => StaminaBalance.Current.Draught))
                .Register();
        }
    }

    public class StaminaSickness : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.PotionSickness;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }
}
