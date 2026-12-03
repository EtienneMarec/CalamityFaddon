using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CalamityFandom.Common.Config;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Modes
{
    /// <summary>
    /// Mode Full Fandom : masque le contenu ajouté à Calamity après l'abandon du wiki (2.0.1.005) et qui n'a pas de page
    /// (WikiData/baseline.json, généré par tools/gen_baseline.py). Masquer = plus de recette, plus de butin, plus
    /// d'apparition naturelle, plus de vente. Les PNJ créés en combat ne sont pas touchés : un boss retravaillé peut
    /// dépendre d'un sbire récent.
    /// Calamity++ (et Minimal) : masque nos portages d'objets que Calamity a seulement renommés ou refaits depuis
    /// (« plusHidden » : Night's Gaze = Vega...) : l'objet actuel les remplace, sous le nom du wiki (décision du 23/10).
    /// </summary>
    /// <summary>
    /// Objet propre à Calamity++ : cité par une page du wiki sans avoir de page à lui (règle du 03/12 ; sa page est dans
    /// notre wiki, marquée {{Calamity++ only}}). En Full Fandom, il est masqué et les recettes du wiki qui le demandent
    /// ne s'appliquent pas (comme un nom introuvable).
    /// </summary>
    public interface ICalamityPlusOnly
    {
    }

    public class FullFandomHiding : ModSystem
    {
        private class BaselineFile
        {
            public HiddenData Hidden { get; set; } = new();
            public HiddenData PlusHidden { get; set; } = new();
        }

        private class HiddenData
        {
            public List<string> Items { get; set; } = new();
            public List<string> Npcs { get; set; } = new();
        }

        public static HashSet<int> HiddenItems { get; } = new();
        /// <summary>Objets propres à Calamity++ (<see cref="ICalamityPlusOnly"/>) : masqués en Full Fandom.</summary>
        public static HashSet<int> PlusOnlyItems { get; } = new();
        public static HashSet<int> HiddenNPCs { get; } = new();
        public static int DisabledRecipes, RemovedDrops;

        public override void Unload()
        {
            HiddenItems.Clear();
            PlusOnlyItems.Clear();
            HiddenNPCs.Clear();
            DisabledRecipes = RemovedDrops = 0;
        }

        public override void PostSetupContent()
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var file = JsonSerializer.Deserialize<BaselineFile>(Mod.GetFileBytes("WikiData/baseline.json"), options);
            // Full Fandom : contenu de Calamity ; sinon : nos portages remplacés par l'objet actuel de Calamity
            var (data, owner) = FandomMode.IsFull ? (file.Hidden, "CalamityMod") : (file.PlusHidden, Mod.Name);
            foreach (string name in data.Items)
                if (ModContent.TryFind<ModItem>(owner, name, out var item))
                    HiddenItems.Add(item.Type);
            foreach (string name in data.Npcs)
                if (ModContent.TryFind<ModNPC>(owner, name, out var npc))
                    HiddenNPCs.Add(npc.Type);
            // Objets cités par le wiki sans page à eux (règle du 03/12) : Calamity++ seulement
            foreach (ModItem item in Mod.GetContent<ModItem>())
                if (item is ICalamityPlusOnly)
                {
                    PlusOnlyItems.Add(item.Type);
                    if (FandomMode.IsFull)
                        HiddenItems.Add(item.Type);
                }
        }

        public override void PostAddRecipes()
        {
            foreach (var recipe in Main.recipe.Take(Recipe.numRecipes))
            {
                if (!recipe.Disabled && HiddenItems.Contains(recipe.createItem.type))
                {
                    recipe.DisableRecipe();
                    DisabledRecipes++;
                }
            }

            // Butin : on retire une règle seulement si tout ce qu'elle peut donner est masqué
            for (int npc = 1; npc < NPCLoader.NPCCount; npc++)
                foreach (var rule in Main.ItemDropsDB.GetRulesForNPCID(npc, false).ToList())
                    if (OnlyHidden(rule))
                    {
                        Main.ItemDropsDB.RemoveFromNPC(npc, rule);
                        RemovedDrops++;
                    }
            for (int item = 1; item < ItemLoader.ItemCount; item++)
                foreach (var rule in Main.ItemDropsDB.GetRulesForItemID(item).ToList())
                    if (OnlyHidden(rule))
                    {
                        Main.ItemDropsDB.RemoveFromItem(item, rule);
                        RemovedDrops++;
                    }
        }

        public static bool OnlyHidden(IItemDropRule rule)
        {
            var rates = new List<DropRateInfo>();
            rule.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
            return rates.Count > 0 && rates.All(r => HiddenItems.Contains(r.itemId));
        }
    }

    public class FullFandomHidingNPC : GlobalNPC
    {
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            foreach (int type in FullFandomHiding.HiddenNPCs)
                pool.Remove(type);
        }

        public override void ModifyActiveShop(NPC npc, string shopName, Item[] items)
        {
            // Les objets masqués sont retirés et les suivants remontent (pas de case vide au milieu du magasin, test du 28/10)
            var kept = items.Where(i => i != null && !i.IsAir && !FullFandomHiding.HiddenItems.Contains(i.type)).ToList();
            if (kept.Count == items.Count(i => i != null && !i.IsAir))
                return;
            for (int slot = 0; slot < items.Length; slot++)
                items[slot] = slot < kept.Count ? kept[slot] : null;
        }
    }
}
