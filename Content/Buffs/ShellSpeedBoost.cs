using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Items.Accessories;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki : Shell Speed Boost.txt — 5 s de +90 % de vitesse quand on est touché avec la Giant Shell ou la Flame-Licked
    /// Shell, sauf avec un accessoire qui donne Panic! (Panic Necklace et ses améliorations).
    /// Full Fandom seulement : les deux coquilles reprennent l'effet du wiki (Calamity les a refaites : ruée ralentie
    /// jusqu'au premier coup, parade). Calamity++ garde celles de Calamity. Choix : docs/decisions.md, « Shell Speed Boost ».
    /// </summary>
    public class ShellSpeedBoost : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed += 0.9f;
            // Flame-Licked Shell : -18 défense les 3 premières secondes (infobulle ; le buff dure 5 s)
            if (player.GetModPlayer<ShellPlayer>().FlameLicked && player.buffTime[buffIndex] > 120)
                player.statDefense -= 18;
        }
    }

    public class ShellPlayer : ModPlayer
    {
        public bool Giant, FlameLicked;

        public override void ResetEffects() => Giant = FlameLicked = false;

        public override void OnHurt(Player.HurtInfo info)
        {
            if ((Giant || FlameLicked) && !Player.panic)
                Player.AddBuff(ModContent.BuffType<ShellSpeedBoost>(), 300);
        }

        public override void PostUpdateRunSpeeds()
        {
            // Flame-Licked Shell : vitesse et accélération -35 %
            if (FlameLicked)
            {
                Player.maxRunSpeed *= 0.65f;
                Player.accRunSpeed *= 0.65f;
                Player.runAcceleration *= 0.65f;
            }
        }
    }

    /// <summary>Les deux coquilles du wiki (Full Fandom) : stats, effet au coup reçu et infobulle de leur page.</summary>
    public class FandomShells : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
            => entity.type == ModContent.ItemType<GiantShell>() || entity.type == ModContent.ItemType<FlameLickedShell>();

        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            if (!FandomMode.IsFull)
                return;
            var cal = player.Calamity();
            var shell = player.GetModPlayer<ShellPlayer>();
            if (item.type == ModContent.ItemType<GiantShell>())
            {
                // « 15% reduced movement speed and 5% damage reduction » (la défense 6 vient de WikiStats)
                cal.gShell = false;
                shell.Giant = true;
                player.moveSpeed -= 0.15f;
                player.endurance += 0.05f;
            }
            else
            {
                // Pas de parade : renvoi de 25 % des dégâts, lave 4 s (la défense 36 vient de WikiStats)
                cal.flameLickedShell = false;
                if (cal.AccessoryParryItem == item)
                    cal.AccessoryParryItem = null;
                shell.FlameLicked = true;
                player.thorns += 0.25f;
                player.lavaMax += 240;
            }
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!FandomMode.IsFull)
                return;
            int at = tooltips.FindIndex(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip"));
            if (at < 0)
                return;
            tooltips.RemoveAll(t => t.Mod == "Terraria" && t.Name.StartsWith("Tooltip"));
            string key = item.type == ModContent.ItemType<GiantShell>() ? "GiantShell" : "FlameLickedShell";
            string[] lines = Language.GetTextValue("Mods.CalamityFandom.FandomShells." + key).Split('\n');
            for (int i = 0; i < lines.Length; i++)
                tooltips.Insert(at + i, new TooltipLine(Mod, "Tooltip" + i, lines[i]));
        }
    }
}
