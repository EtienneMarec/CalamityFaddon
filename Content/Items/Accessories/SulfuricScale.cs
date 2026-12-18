using System;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Sulfuric Scale.txt — covering invented by the wiki (distinct from the Sulphuric Scale material), dropped by the
    /// Nuclear Terror (WikiLoot): immunity to Poisoned, Venom and Sulphuric Poisoning; under a debuff that drains
    /// life: +10% damage and +5% crit; per 25% of life lost: +6% and +3% (at most 18% and
    /// 9%, below 25% life). Rarity 13, sells for 26 gold.
    /// </summary>
    public class SulfuricScale : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 26;
            Item.rare = ModContent.RarityType<PureGreen>();
            Item.value = Item.sellPrice(gold: 26);
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[BuffID.Poisoned] = true;
            player.buffImmune[BuffID.Venom] = true;
            player.buffImmune[ModContent.BuffType<SulphuricPoisoning>()] = true;

            float bonus = 0f;
            int crit = 0;
            if (player.GetModPlayer<SulfuricScalePlayer>().LosingLife)
            {
                bonus += 0.1f;
                crit += 5;
            }
            int tiers = Math.Clamp((int)((1f - (float)player.statLife / player.statLifeMax2) / 0.25f), 0, 3);
            bonus += tiers * 0.06f;
            crit += tiers * 3;
            player.GetDamage(DamageClass.Generic) += bonus;
            player.GetCritChance(DamageClass.Generic) += crit;
        }
    }

    public class SulfuricScalePlayer : ModPlayer
    {
        /// <summary>[technique] A debuff drains life (negative regeneration on the previous tick).</summary>
        public bool LosingLife;

        public override void UpdateBadLifeRegen() => LosingLife = Player.lifeRegen < 0;
    }
}
