using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityMod.Items.Armor.Wulfrum;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Armor
{
    /// <summary>
    /// Wiki: Wulfrum Armor.txt — Calamity's current Wulfrum armor, as it was shortly after 2.0.1.005: Hat &amp;
    /// Goggles 0 defense and +10% minion damage, Jacket +5% damage reduction, Overalls +5% speed;
    /// set +1 minion; Wulfrum Bastion +13 defense; cannon at 10 summon damage.
    /// Full Fandom only (Calamity++ keeps Calamity's armor). Choices: docs/decisions.md, "Wulfrum Armor".
    /// </summary>
    public class WulfrumFandom : GlobalItem
    {
        private static bool Is<T>(Item item) where T : ModItem => item.type == ModContent.ItemType<T>();

        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
            => Is<WulfrumHat>(entity) || Is<WulfrumJacket>(entity) || Is<WulfrumOveralls>(entity) || Is<WulfrumFusionCannon>(entity);

        public override void SetDefaults(Item item)
        {
            if (!FandomMode.IsFull)
                return;
            if (Is<WulfrumHat>(item))
                item.defense = 0;
            else if (Is<WulfrumFusionCannon>(item))
                item.damage = 10;
        }

        public override void UpdateEquip(Item item, Player player)
        {
            if (!FandomMode.IsFull)
                return;
            // Calamity: Hat +5% minion, Jacket +1 minion, Overalls +5% minion
            if (Is<WulfrumHat>(item))
                player.GetDamage(DamageClass.Summon) += 0.05f;
            else if (Is<WulfrumJacket>(item))
            {
                player.maxMinions -= WulfrumJacket.MinionSlotBoost;
                player.endurance += 0.05f;
            }
            else if (Is<WulfrumOveralls>(item))
            {
                player.GetDamage(DamageClass.Summon) -= WulfrumOveralls.SummonDamageBoost;
                player.moveSpeed += 0.05f;
            }
        }

        public override string IsArmorSet(Item head, Item body, Item legs)
            => FandomMode.IsFull && Is<WulfrumHat>(head) && Is<WulfrumJacket>(body) && Is<WulfrumOveralls>(legs) ? "WulfrumFandom" : "";

        public override void UpdateArmorSet(Player player, string set)
        {
            if (set != "WulfrumFandom")
                return;
            player.maxMinions += 1;
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WulfrumFandom.SetBonus") + "\n" + player.setBonus;
            // Bastion: +13 defense (Calamity: +12 and +10% damage reduction)
            if (WulfrumHat.PowerModeEngaged(player, out _))
            {
                player.statDefense += 13 - WulfrumHat.BastionDefenseBoost;
                player.endurance -= WulfrumHat.BastionDRBoost;
            }
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!FandomMode.IsFull || Is<WulfrumFusionCannon>(item))
                return;
            int at = tooltips.FindIndex(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip"));
            string key = Is<WulfrumHat>(item) ? "Hat" : Is<WulfrumJacket>(item) ? "Jacket" : "Overalls";
            tooltips.Insert(at, new TooltipLine(Mod, "Tooltip0", Language.GetTextValue("Mods.CalamityFandom.WulfrumFandom." + key)));
        }
    }
}
