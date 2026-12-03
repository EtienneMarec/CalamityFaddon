using System;
using CalamityFandom.Common.Modes;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.Items.CalamityPlus
{
    /// <summary>
    /// Wiki : Death Candle.txt — page écrite pour le mod (citée par la page Demon Potion, sans page sur le Fandom) :
    /// Calamity++ seulement. Bougie posée : près d'elle, buff « Death Candle » = effet de l'Evil de la Demon Potion
    /// (apparitions ×11). [choix] Effet, recette (Water Candle + Demon Potion, Demon Altar), prix ; image de la Water Candle
    /// teintée de rouge (pas d'image sur le wiki).
    /// </summary>
    public class DeathCandle : ModItem, ICalamityPlusOnly
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.WaterCandle;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.WaterCandle);
            Item.createTile = ModContent.TileType<DeathCandleTile>();
            Item.placeStyle = 0;
            Item.maxStack = 9999;
            Item.useTime = Item.useAnimation = 15;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(silver: 20);
            Item.color = new Color(255, 90, 90);
        }
    }

    public class DeathCandleTile : ModTile
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.WaterCandle;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.StyleOnTable1x1);
            TileObjectData.newTile.CoordinateHeights = new[] { 20 };
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(200, 50, 50), Language.GetText("Mods.CalamityFandom.Items.DeathCandle.DisplayName"));
            DustType = DustID.Torch;
        }

        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (closer && !Main.LocalPlayer.dead)
                Main.LocalPlayer.AddBuff(ModContent.BuffType<DeathCandleBuff>(), 2);
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.9f;
            g = 0.2f;
            b = 0.2f;
        }

        public override void DrawEffects(int i, int j, Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            drawData.colorTint = new Color(255, 90, 90);
            if (Main.rand.NextBool(40))
                Dust.NewDustDirect(new Vector2(i * 16 + 4, j * 16 - 6), 6, 6, DustID.Blood, 0f, -1f).noGravity = true;
        }
    }

    public class DeathCandleBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Battle;

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
    }

    /// <summary>Même effet que l'Evil de la Demon Potion (sans cumul avec lui).</summary>
    public class DeathCandleSpawns : GlobalNPC
    {
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (player.HasBuff(ModContent.BuffType<DeathCandleBuff>()) && !player.HasBuff(ModContent.BuffType<Buffs.Evil>()))
            {
                spawnRate = Math.Max(1, spawnRate / 11);
                maxSpawns *= 11;
            }
        }
    }
}
