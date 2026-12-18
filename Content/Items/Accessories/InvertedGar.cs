using CalamityFandom.Content.Buffs;
using CalamityMod;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Inverted Gar.txt — covering invented by the wiki, fished in the Abyss (5%, any fishing power): being
    /// hit by an enemy gives Gar Mana Boost 1 s (no mana consumed; not with spikes, Notes). Rarity 3, sells for
    /// 80 silver.
    /// </summary>
    public class InvertedGar : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 48;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 80);
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<InvertedGarPlayer>().Equipped = true;
    }

    public class InvertedGarPlayer : ModPlayer
    {
        public bool Equipped;

        public override void ResetEffects() => Equipped = false;

        public override void OnHurt(Player.HurtInfo info)
        {
            // Only hits from enemies (NPC or hostile projectile): not spikes or falls
            if (Equipped && (info.DamageSource.SourceNPCIndex >= 0 || info.DamageSource.SourceProjectileType > 0))
                Player.AddBuff(ModContent.BuffType<GarManaBoost>(), 60);
        }

        public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
        {
            if (Player.HasBuff<GarManaBoost>())
                mult = 0f;
        }

        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Microsoft.Xna.Framework.Vector2 sonarPosition)
        {
            if (!attempt.inLava && !attempt.inHoney && Player.InAbyss() && attempt.rolledItemDrop > 0 && Main.rand.NextFloat() < 0.05f)
                itemDrop = ModContent.ItemType<InvertedGar>();
        }
    }
}
