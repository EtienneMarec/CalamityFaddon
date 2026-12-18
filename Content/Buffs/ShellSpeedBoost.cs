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
    /// Wiki: Shell Speed Boost.txt — 5 s of +90% speed when hit with the Giant Shell or the Flame-Licked
    /// Shell, except with an accessory that gives Panic! (Panic Necklace and its upgrades).
    /// Full Fandom only: both shells take back the wiki's effect (Calamity reworked them: slowed dash
    /// until the first hit, parry). Calamity++ keeps Calamity's. Choices: docs/decisions.md, "Shell Speed Boost".
    /// </summary>
    public class ShellSpeedBoost : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed += 0.9f;
            // Flame-Licked Shell: -18 defense for the first 3 seconds (tooltip; the buff lasts 5 s)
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
            // Flame-Licked Shell: speed and acceleration -35%
            if (FlameLicked)
            {
                Player.maxRunSpeed *= 0.65f;
                Player.accRunSpeed *= 0.65f;
                Player.runAcceleration *= 0.65f;
            }
        }
    }

    /// <summary>The wiki's two shells (Full Fandom): stats, on-hit effect and tooltip from their page.</summary>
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
                // "15% reduced movement speed and 5% damage reduction" (the 6 defense comes from WikiStats)
                cal.gShell = false;
                shell.Giant = true;
                player.moveSpeed -= 0.15f;
                player.endurance += 0.05f;
            }
            else
            {
                // No parry: reflects 25% of the damage, lava 4 s (the 36 defense comes from WikiStats)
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
