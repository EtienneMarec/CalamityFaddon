using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityMod.Items.Armor.Wulfrum;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Armor
{
    /// <summary>
    /// Wiki : Wulfrum Armor.txt — l'armure Wulfrum actuelle de Calamity, telle qu'elle était peu après 2.0.1.005 : Hat &amp;
    /// Goggles 0 défense et +10 % de dégâts des sbires, Jacket +5 % de réduction des dégâts, Overalls +5 % de vitesse ;
    /// ensemble +1 sbire ; Wulfrum Bastion +13 défense ; canon de 10 dégâts d'invocation.
    /// Full Fandom seulement (Calamity++ garde l'armure de Calamity). Choix : docs/decisions.md, « Wulfrum Armor ».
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
            // Calamity : Hat +5 % de sbires, Jacket +1 sbire, Overalls +5 % de sbires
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
            // Bastion : +13 défense (Calamity : +12 et +10 % de réduction des dégâts)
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
