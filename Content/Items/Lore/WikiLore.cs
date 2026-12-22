using CalamityMod.Items.LoreItems;
using CalamityMod.Rarities;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

// Lore items of the mod's bosses (Lore items page, "Always on first kill" loot from the infoboxes, already in loot.json; wiki
// Bookcase recipes: trophy + 10 Conquest Fragment, applied by WikiRecipes). Same behavior as Calamity's
// (LoreItem class: text with Shift, floats, cannot be used).

namespace CalamityFandom.Content.Items.Lore
{
    /// <summary>Lore item: displayed name = page title without "(Lore)", text from the Lore items page ("Lore" key).</summary>
    public abstract class WikiLore : LoreItem
    {
        public override string Texture => "CalamityFandom/Content/Items/Lore/" + Name;

        protected abstract int Rarity { get; }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.rare = Rarity;
            Item.consumable = false;
        }
    }

    /// <summary>Wiki: The Inventors.txt — lore of the Inventors (Lore items page).</summary>
    public class LoreInventors : WikiLore { protected override int Rarity => ItemRarityID.Blue; }

    /// <summary>Wiki: Wulfrum Excavator.txt — lore of the Wulfrum Excavator.</summary>
    public class LoreWulfrumExcavator : WikiLore { protected override int Rarity => ItemRarityID.Blue; }

    /// <summary>Wiki: Destroyer of Sanity.txt — lore of the Destroyer of Sanity.</summary>
    public class LoreDestroyerofSanity : WikiLore { protected override int Rarity => ItemRarityID.LightRed; }

    /// <summary>Wiki: The Forbidden Lantern.txt — lore of The Forbidden Lantern.</summary>
    public class LoreForbiddenLantern : WikiLore { protected override int Rarity => ItemRarityID.Pink; }

    /// <summary>Lore of Pandora, the Hypnotized Witch.</summary>
    public class LorePandora : WikiLore { protected override int Rarity => ItemRarityID.Pink; }

    /// <summary>Lore of The Derellect.</summary>
    public class LoreDerellect : WikiLore { protected override int Rarity => ItemRarityID.LightPurple; }

    /// <summary>Lore of The Wall of Bronze.</summary>
    public class LoreWallofBronze : WikiLore { protected override int Rarity => ModContent.RarityType<BurnishedAuric>(); }

    /// <summary>Lore of Goozma.</summary>
    public class LoreGoozma : WikiLore { protected override int Rarity => ModContent.RarityType<BurnishedAuric>(); }

    /// <summary>Lore of the Exosphere (Exo Mechs, "The Fabricational Quartet").</summary>
    public class LoreExosphere : WikiLore { protected override int Rarity => ModContent.RarityType<BurnishedAuric>(); }

    /// <summary>[choix] Lore of the Astrageldon Slime: no text on the wiki; Lime rarity (Hardmode).</summary>
    public class LoreAstrageldon : WikiLore { protected override int Rarity => ItemRarityID.Lime; }

    /// <summary>[choix] Lore of The Cauldron: no text on the wiki; Orange rarity, like the rest of its loot.</summary>
    public class LoreTheCauldron : WikiLore { protected override int Rarity => ItemRarityID.Orange; }

    /// <summary>[choix] Lore of Profusion: no text on the wiki; Turquoise rarity (between The Starborn Moth and DoG).</summary>
    public class LoreProfusion : WikiLore { protected override int Rarity => ModContent.RarityType<Turquoise>(); }

    /// <summary>[choix] Lore of The Starborn Moth: no text on the wiki; Purple rarity (after the Moon Lord).</summary>
    public class LoreStarbornMoth : WikiLore { protected override int Rarity => ItemRarityID.Purple; }

    /// <summary>[choix] Lore of Pyrogen: no text on the wiki; Pink rarity (Hardmode).</summary>
    public class LorePyrogen : WikiLore { protected override int Rarity => ItemRarityID.Pink; }

    /// <summary>[choix] Lore of Phytogen: no text on the wiki; Lime rarity (Hardmode).</summary>
    public class LorePhytogen : WikiLore { protected override int Rarity => ItemRarityID.Lime; }

    /// <summary>[choix] Lore of the Cumulomenace: no text on the wiki; Orange rarity.</summary>
    public class LoreCumulomenace : WikiLore { protected override int Rarity => ItemRarityID.Orange; }

    /// <summary>[choix] Lore of Yald'xoroath ("False Deity God"): no text on the wiki; CalamityRed rarity.</summary>
    public class LoreFalseDeityGod : WikiLore { protected override int Rarity => ModContent.RarityType<CalamityRed>(); }
}

namespace CalamityFandom.Content.Items.Lore
{
    /// <summary>
    /// Lore whose loot is not in loot.json (nested infoboxes or boss group): The Forbidden Lantern, The Starborn
    /// Moth and the Exosphere (Exo Mechs). First kill only, like the others. [choix] Exosphere: dropped by the last
    /// Exo Mech killed (Ares, Thanatos or Apollo) as long as the Exo Mechs have never been defeated.
    /// </summary>
    public class WikiLoreDrops : Terraria.ModLoader.GlobalNPC
    {
        private static int[] ExoMechs => new[] { ModContent.NPCType<CalamityMod.NPCs.ExoMechs.Ares.AresBody>(),
            ModContent.NPCType<CalamityMod.NPCs.ExoMechs.Thanatos.ThanatosHead>(), ModContent.NPCType<CalamityMod.NPCs.ExoMechs.Apollo.Apollo>() };

        public override void ModifyNPCLoot(Terraria.NPC npc, Terraria.ModLoader.NPCLoot npcLoot)
        {
            int item = -1;
            Terraria.GameContent.ItemDropRules.IItemDropRuleCondition cond = null;
            if (npc.type == ModContent.NPCType<NPCs.ForbiddenLantern.TheForbiddenLantern>())
                item = ModContent.ItemType<LoreForbiddenLantern>();
            else if (npc.type == ModContent.NPCType<NPCs.StarbornMoth.StarbornMoth>())
                item = ModContent.ItemType<LoreStarbornMoth>();
            else if (System.Array.IndexOf(ExoMechs, npc.type) >= 0)
            {
                item = ModContent.ItemType<LoreExosphere>();
                cond = CalamityMod.DropHelper.If(info => !CalamityMod.DownedBossSystem.downedExoMechs && !OtherExoMechAlive(info.npc));
            }
            if (item < 0)
                return;
            cond ??= CalamityMod.DropHelper.If(info => info.npc != null && Terraria.Main.BestiaryTracker.Kills.GetKillCount(info.npc) <= 1);
            var rule = new Terraria.GameContent.ItemDropRules.LeadingConditionRule(cond);
            rule.OnSuccess(Terraria.GameContent.ItemDropRules.ItemDropRule.Common(item));
            npcLoot.Add(rule);
            Common.WikiData.WikiLoot.Keep.Add(rule);
        }

        private static bool OtherExoMechAlive(Terraria.NPC dying)
        {
            foreach (Terraria.NPC n in Terraria.Main.ActiveNPCs)
                if (n.whoAmI != dying?.whoAmI && System.Array.IndexOf(ExoMechs, n.type) >= 0 && n.life > 0)
                    return true;
            return false;
        }
    }
}
