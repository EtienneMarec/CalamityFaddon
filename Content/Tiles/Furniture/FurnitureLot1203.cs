using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Tiles.Furniture
{
    /// <summary>Meuble 2 × 4 posé au sol (Condenser, effigies) : tuile tirée de l'image « (placed) » du wiki.</summary>
    public abstract class Furniture2x4Tile : ModTile
    {
        protected abstract Color MapColor { get; }
        protected abstract string ItemName { get; }

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(0, 3);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.Table, 2, 0);
            TileObjectData.addTile(Type);
            AddMapEntry(MapColor, Language.GetText("Mods.CalamityFandom.Items." + ItemName + ".DisplayName"));
            DustType = DustID.Stone;
            Extra();
        }

        protected virtual void Extra()
        {
        }
    }

    public abstract class Furniture2x4Item : ModItem
    {
        protected abstract int TileType { get; }
        protected virtual int Rarity => ItemRarityID.White;
        protected virtual int Value => 0;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 32;
            Item.maxStack = 9999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = Item.useTime = 14;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = TileType;
            Item.rare = Rarity;
            Item.value = Value;
        }
    }

    /// <summary>
    /// Wiki : Condenser.txt — station de fabrication d'avant le Hardmode (2 × 4) qui « condense » des matériaux (recettes de
    /// `Recipes/Condenser`). [choix] La page n'a pas de recette : 8 Iron/Lead Bar, 5 Glass et 1 Bottle à l'enclume (ajoutée à
    /// notre wiki).
    /// </summary>
    public class Condenser : Furniture2x4Item
    {
        protected override int TileType => ModContent.TileType<CondenserTile>();
    }

    public class CondenserTile : Furniture2x4Tile
    {
        protected override Color MapColor => new(184, 142, 111);
        protected override string ItemName => nameof(Condenser);

        protected override void Extra() => DustType = DustID.Iron;
    }

    /// <summary>
    /// Wiki : Astral Effigy.txt — posée, les joueurs proches ne subissent plus la faible gravité de l'espace (buff « Astral
    /// Effigy »). Trouvée dans le sanctuaire de l'Astral Infection (Content/Biomes/HardmodeShrines.cs). [choix] « Proche » = à l'écran.
    /// </summary>
    public class AstralEffigy : Furniture2x4Item
    {
        protected override int TileType => ModContent.TileType<AstralEffigyTile>();
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int Value => Item.sellPrice(gold: 2) * 1;
    }

    public class AstralEffigyTile : Furniture2x4Tile
    {
        protected override Color MapColor => new(135, 107, 129);
        protected override string ItemName => nameof(AstralEffigy);

        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!Main.LocalPlayer.dead)
                Main.LocalPlayer.AddBuff(ModContent.BuffType<AstralEffigyBuff>(), 2);
        }
    }

    /// <summary>
    /// Wiki : Hallow Effigy.txt — posée, les joueurs proches ont +25 % de dégâts, de critique et de vitesse, +20 défense, 8 %
    /// de réduction des dégâts et +20 % de PV, mais Chaos State en permanence. Trouvée dans le sanctuaire du Hallow (Content/Biomes/HardmodeShrines.cs).
    /// [choix] « Proche » = à l'écran.
    /// </summary>
    public class HallowEffigy : Furniture2x4Item
    {
        protected override int TileType => ModContent.TileType<HallowEffigyTile>();
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int Value => Item.sellPrice(gold: 2);
    }

    public class HallowEffigyTile : Furniture2x4Tile
    {
        protected override Color MapColor => new(232, 121, 197);
        protected override string ItemName => nameof(HallowEffigy);

        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!Main.LocalPlayer.dead)
                Main.LocalPlayer.AddBuff(ModContent.BuffType<HallowEffigyBuff>(), 2);
        }
    }

    public class AstralEffigyBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex) => player.GetModPlayer<EffigyPlayer>().Astral = true;
    }

    public class HallowEffigyBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage<GenericDamageClass>() += 0.25f;
            player.GetCritChance<GenericDamageClass>() += 25f;
            player.moveSpeed += 0.25f;
            player.statDefense += 20;
            player.endurance += 0.08f;
            player.statLifeMax2 += player.statLifeMax / 5;
            player.AddBuff(BuffID.ChaosState, 2);
        }
    }

    public class EffigyPlayer : ModPlayer
    {
        public bool Astral;

        public override void ResetEffects() => Astral = false;

        /// <summary>Astral Effigy : la gravité de l'espace redevient normale.</summary>
        public override void PostUpdateMiscEffects()
        {
            if (Astral && Player.ZoneSkyHeight)
                Player.gravity = Player.defaultGravity;
        }
    }

    /// <summary>
    /// Wiki : Plague Torch.txt — torche de Hardmode à la lumière vert citron, étincelles vertes posée ou tenue ; 3 Torch +
    /// 1 Plague Cell Canister → 3 (recette du wiki). [technique] Tuile : la torche du jeu teintée de vert (pas d'image posée
    /// sur le wiki).
    /// </summary>
    public class PlagueTorch : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.Torches[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.Torch);
            Item.width = 14;
            Item.height = 16;
            Item.createTile = ModContent.TileType<PlagueTorchTile>();
            Item.placeStyle = 0;
            Item.value = 5;
            Item.holdStyle = ItemHoldStyleID.HoldFront;
        }

        public override void HoldItem(Player player)
        {
            if (Main.rand.NextBool(player.itemAnimation > 0 ? 40 : 80))
                Dust.NewDustDirect(new Vector2(player.itemLocation.X + 16f * player.direction, player.itemLocation.Y - 14f * player.gravDir), 4, 4, DustID.GreenTorch).noGravity = true;
            Lighting.AddLight(player.RotatedRelativePoint(new Vector2(player.itemLocation.X + 12f * player.direction, player.itemLocation.Y - 14f)), 0.83f, 0.99f, 0.01f);
        }

        public override void PostUpdate() => Lighting.AddLight(Item.Center, 0.83f, 0.99f, 0.01f);
    }

    public class PlagueTorchTile : ModTile
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.Torches;

        public override void SetStaticDefaults()
        {
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileWaterDeath[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.Torch[Type] = true;
            AdjTiles = new int[] { TileID.Torches };
            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);
            TileObjectData.newTile.CopyFrom(TileObjectData.StyleTorch);
            TileObjectData.newSubTile.CopyFrom(TileObjectData.newTile);
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(211, 252, 3), Language.GetText("Mods.CalamityFandom.Items.PlagueTorch.DisplayName"));
            DustType = DustID.GreenTorch;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            if (Main.tile[i, j].TileFrameX < 66)
            {
                r = 0.83f;
                g = 0.99f;
                b = 0.01f;
            }
        }

        public override void DrawEffects(int i, int j, Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            drawData.colorTint = new Color(200, 255, 80);
            if (Main.tile[i, j].TileFrameX < 66 && Main.rand.NextBool(30))
                Dust.NewDustDirect(new Vector2(i * 16 + 4, j * 16), 8, 8, DustID.GreenTorch, 0f, -1f).noGravity = true;
        }
    }
}
