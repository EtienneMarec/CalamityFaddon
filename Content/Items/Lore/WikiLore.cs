using CalamityMod.Items.LoreItems;
using CalamityMod.Rarities;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

// Objets de lore des boss du mod (page Lore items, butin « Always on first kill » des infobox, déjà dans loot.json ; recettes
// Bookcase du wiki : trophée + 10 Conquest Fragment, appliquées par WikiRecipes). Même fonctionnement que ceux de Calamity
// (classe LoreItem : texte avec Maj, flotte, ne s'utilise pas).

namespace CalamityFandom.Content.Items.Lore
{
    /// <summary>Objet de lore : nom affiché = titre de la page sans « (Lore) », texte de la page Lore items (clé « Lore »).</summary>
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

    /// <summary>Wiki : The Inventors.txt — lore des Inventors (page Lore items).</summary>
    public class LoreInventors : WikiLore { protected override int Rarity => ItemRarityID.Blue; }

    /// <summary>Wiki : Wulfrum Excavator.txt — lore du Wulfrum Excavator.</summary>
    public class LoreWulfrumExcavator : WikiLore { protected override int Rarity => ItemRarityID.Blue; }

    /// <summary>Wiki : Destroyer of Sanity.txt — lore du Destroyer of Sanity.</summary>
    public class LoreDestroyerofSanity : WikiLore { protected override int Rarity => ItemRarityID.LightRed; }

    /// <summary>Wiki : The Forbidden Lantern.txt — lore de The Forbidden Lantern.</summary>
    public class LoreForbiddenLantern : WikiLore { protected override int Rarity => ItemRarityID.Pink; }

    /// <summary>Lore de Pandora, the Hypnotized Witch.</summary>
    public class LorePandora : WikiLore { protected override int Rarity => ItemRarityID.Pink; }

    /// <summary>Lore de The Derellect.</summary>
    public class LoreDerellect : WikiLore { protected override int Rarity => ItemRarityID.LightPurple; }

    /// <summary>Lore de The Wall of Bronze.</summary>
    public class LoreWallofBronze : WikiLore { protected override int Rarity => ModContent.RarityType<BurnishedAuric>(); }

    /// <summary>Lore de Goozma.</summary>
    public class LoreGoozma : WikiLore { protected override int Rarity => ModContent.RarityType<BurnishedAuric>(); }

    /// <summary>Lore de l'Exosphere (Exo Mechs, « The Fabricational Quartet »).</summary>
    public class LoreExosphere : WikiLore { protected override int Rarity => ModContent.RarityType<BurnishedAuric>(); }

    /// <summary>[choix] Lore de Profusion : pas de texte sur le wiki ; rareté Turquoise (entre The Starborn Moth et DoG).</summary>
    public class LoreProfusion : WikiLore { protected override int Rarity => ModContent.RarityType<Turquoise>(); }

    /// <summary>[choix] Lore de The Starborn Moth : pas de texte sur le wiki ; rareté Purple (après le Moon Lord).</summary>
    public class LoreStarbornMoth : WikiLore { protected override int Rarity => ItemRarityID.Purple; }

    /// <summary>[choix] Lore de Pyrogen : pas de texte sur le wiki ; rareté Pink (Hardmode).</summary>
    public class LorePyrogen : WikiLore { protected override int Rarity => ItemRarityID.Pink; }

    /// <summary>[choix] Lore de Phytogen : pas de texte sur le wiki ; rareté Lime (Hardmode).</summary>
    public class LorePhytogen : WikiLore { protected override int Rarity => ItemRarityID.Lime; }

    /// <summary>[choix] Lore de la Cumulomenace : pas de texte sur le wiki ; rareté Orange.</summary>
    public class LoreCumulomenace : WikiLore { protected override int Rarity => ItemRarityID.Orange; }

    /// <summary>[choix] Lore de Yald'xoroath (« False Deity God ») : pas de texte sur le wiki ; rareté CalamityRed.</summary>
    public class LoreFalseDeityGod : WikiLore { protected override int Rarity => ModContent.RarityType<CalamityRed>(); }
}

namespace CalamityFandom.Content.Items.Lore
{
    /// <summary>
    /// Lore dont le butin n'est pas dans loot.json (infobox imbriquées ou groupe de boss) : The Forbidden Lantern, The Starborn
    /// Moth et l'Exosphere (Exo Mechs). Premier kill seulement, comme les autres. [choix] Exosphere : lâchée par le dernier
    /// Exo Mech tué (Ares, Thanatos ou Apollo) tant que les Exo Mechs n'ont jamais été vaincus.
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
