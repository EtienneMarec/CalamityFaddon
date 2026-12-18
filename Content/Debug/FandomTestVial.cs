using System.Collections.Generic;
using CalamityFandom.Common.Elements;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Debug
{
    /// <summary>
    /// Test item (no recipe, get it through Cheat Sheet): applies a chosen debuff to the player and to the nearest
    /// enemy, to check its name, icon and description in game (player buff bar, Calamity's display
    /// above bosses). Right click: next debuff.
    /// </summary>
    public class FandomTestVial : ModItem
    {
        public override string Texture => $"Terraria/Images/Item_{ItemID.BottledWater}";

        private int selected;

        /// <summary>Testable debuffs: those the wiki renames or draws differently, then the element statuses.</summary>
        private static List<int> Debuffs
        {
            get
            {
                var list = new List<int>();
                foreach (string name in new[] { "Nightwither", "MarkedforDeath" })
                    if (ModContent.TryFind<ModBuff>("CalamityMod", name, out var buff))
                        list.Add(buff.Type);
                foreach (int status in ElementData.StatusBuffs)
                    if (status >= 0)
                        list.Add(status);
                return list;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 26;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useAnimation = Item.useTime = 20;
            Item.UseSound = SoundID.Item3;
            Item.rare = ItemRarityID.Quest;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool? UseItem(Player player)
        {
            var debuffs = Debuffs;
            if (debuffs.Count == 0 || player.whoAmI != Main.myPlayer)
                return true;
            selected %= debuffs.Count;
            if (player.altFunctionUse == 2)
            {
                selected = (selected + 1) % debuffs.Count;
                CombatText.NewText(player.Hitbox, Color.LightSkyBlue, Lang.GetBuffName(debuffs[selected]));
                return true;
            }
            int buff = debuffs[selected];
            player.AddBuff(buff, 600);
            NPC target = null;
            float best = 800f;
            foreach (var npc in Main.ActiveNPCs)
            {
                float dist = npc.Distance(player.Center);
                if (!npc.friendly && npc.lifeMax > 5 && dist < best)
                {
                    best = dist;
                    target = npc;
                }
            }
            target?.AddBuff(buff, 600);
            Main.NewText(Language.GetTextValue("Mods.CalamityFandom.Items.FandomTestVial.Applied", Lang.GetBuffName(buff),
                target != null ? target.FullName : "-"), Color.LightSkyBlue);
            return true;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            var debuffs = Debuffs;
            if (debuffs.Count > 0)
                tooltips.Add(new TooltipLine(Mod, "Selected", Language.GetTextValue("Mods.CalamityFandom.Items.FandomTestVial.Selected",
                    Lang.GetBuffName(debuffs[selected % debuffs.Count]))));
        }
    }
}
