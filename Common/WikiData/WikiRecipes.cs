using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using CalamityFandom.Common.Config;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Recettes du wiki (WikiData/recipes.json, généré par tools/gen_recipes.py) appliquées aux objets de Calamity, de
    /// ce mod et de Terraria. Les noms sont résolus par leur nom anglais en jeu (donc après nos renommages).
    /// Une recette existante est modifiée sur place (ses conditions et callbacks sont conservés) ; rien n'est touché si
    /// elle est déjà identique ou si un ingrédient / une station du wiki n'existe pas encore.
    /// </summary>
    public class WikiRecipes : ModSystem
    {
        private class IngredientData
        {
            public List<string> Items { get; set; } = new();
            public int Stack { get; set; }
        }

        private class RecipeData
        {
            public string Result { get; set; }
            public int Amount { get; set; } = 1;
            public List<string> Stations { get; set; } = new();
            public List<IngredientData> Ingredients { get; set; } = new();
            public string Page { get; set; }
            /// <summary>Recette propre à un mode (« fandom » / « plus »), tirée d'un {{mode}} ; vide = les deux.</summary>
            public List<string> Modes { get; set; }
        }

        private class ShimmerData
        {
            public string From { get; set; }
            public string To { get; set; }
            public string Station { get; set; }
            public List<string> Modes { get; set; }
        }

        private class RecipesFile
        {
            public List<RecipeData> Recipes { get; set; } = new();
            public List<ShimmerData> Shimmer { get; set; } = new();
            public Dictionary<string, string> Aliases { get; set; } = new();
            /// <summary>Groupes de la page « Alternative crafting ingredients » (« Any Evil Flesh » : Shadow Scale, Tissue Sample).</summary>
            public Dictionary<string, List<string>> Groups { get; set; } = new();
        }

        /// <summary>Recette résolue : types d'objets, groupes, tuiles et conditions prêts à appliquer.</summary>
        public class Resolved
        {
            public int Result;
            public int Amount;
            public List<(HashSet<int> accepted, int groupId, int stack)> Ingredients = new();
            public List<int> Tiles = new();
            public bool NeedsWater;
            public string Page;
            /// <summary>Objet de Terraria : ses recettes absentes du wiki sont toujours gardées (le wiki ne les liste pas toutes).</summary>
            public bool Vanilla;
        }

        private class BalanceFile
        {
            /// <summary>Objets de Terraria dont Calamity++ garde l'ancienne recette, la recette du wiki venant en plus.</summary>
            public Dictionary<string, string> KeepVanilla { get; set; } = new();
        }

        /// <summary>Calamity++ : objets dont l'ancienne recette est gardée (Balance/recipes.json).</summary>
        private static HashSet<int> keepVanilla = new();
        /// <summary>Objets de Terraria dont la recette du wiki a été appliquée (pour le rapport et l'auto-test).</summary>
        public static HashSet<int> VanillaApplied { get; } = new();
        /// <summary>Calamity++ : objets de Terraria dont l'ancienne recette a été gardée à côté de celle du wiki.</summary>
        public static HashSet<int> VanillaKeptOld { get; } = new();
        private static bool quiet;

        private static RecipesFile data;
        private static Dictionary<string, int> itemsByName;
        private static Dictionary<string, int> groupsByText;
        private static Dictionary<string, string> aliases;

        /// <summary>Résultats modifiés et recettes attendues, pour l'auto-test.</summary>
        public static Dictionary<int, List<Resolved>> Applied { get; } = new();
        /// <summary>Noms introuvables (objets, stations) → nombre de recettes bloquées.</summary>
        public static Dictionary<string, int> Missing { get; } = new();
        public static int Unchanged, Edited, Created, Kept, DisabledNotOnWiki, ShimmerSet;
        /// <summary>Détail lisible des changements (objet, avant, après) pour le rapport.</summary>
        public static List<(int result, string before, string after)> Changes { get; } = new();

        // Stations vanilla dont le nom du wiki ne correspond pas à un objet qui pose la bonne tuile
        private static readonly Dictionary<string, int> SpecialStations = new()
        {
            ["iron anvil"] = TileID.Anvils,
            ["mythril anvil"] = TileID.MythrilAnvil,
            ["adamantite forge"] = TileID.AdamantiteForge,
            ["furnace"] = TileID.Furnaces,
            ["work bench"] = TileID.WorkBenches,
            ["cooking pot"] = TileID.CookingPots,
            ["bookcase"] = TileID.Bookcases,
            ["placed bottle"] = TileID.Bottles,
            ["alchemy table only"] = TileID.AlchemyTable,
            ["demon altar"] = TileID.DemonAltar,
            ["ancient manipulator"] = TileID.LunarCraftingStation,
            ["tinkerer's workshop"] = TileID.TinkerersWorkbench,
            ["hellforge"] = TileID.Hellforge,
        };

        public static string Normalize(string name) =>
            string.Join(' ', name.Replace('’', '\'').Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));

        public override void Load()
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            data = JsonSerializer.Deserialize<RecipesFile>(Mod.GetFileBytes("WikiData/recipes.json"), options);
            aliases = data.Aliases.ToDictionary(kv => Normalize(kv.Key), kv => kv.Value);
        }

        public override void Unload()
        {
            data = null;
            ourTiles = null;
            itemsByName = null;
            groupsByText = null;
            Applied.Clear();
            Missing.Clear();
            Changes.Clear();
            Unchanged = Edited = Created = Kept = DisabledNotOnWiki = ShimmerSet = 0;
        }

        public override void AddRecipeGroups()
        {
            BuildItemNames();
            // Groupes « A/B » du wiki : réutilise un groupe existant qui contient exactement ces objets, sinon en crée un
            groupsByText = new();
            foreach (var group in RecipeGroup.recipeGroups.Values)
                groupsByText.TryAdd(Normalize(group.GetText()), group.RegisteredId);

            foreach (var ingredient in data.Recipes.SelectMany(r => r.Ingredients).Where(i => i.Items.Count > 1))
            {
                string key = string.Join("/", ingredient.Items.Select(Normalize));
                if (groupsByText.ContainsKey(key))
                    continue;
                var types = ingredient.Items.Select(ResolveItem).ToList();
                if (types.Any(t => t <= 0))
                    continue;
                var set = types.ToHashSet();
                var existing = RecipeGroup.recipeGroups.Values.FirstOrDefault(g => g.ValidItems.SetEquals(set));
                int id = existing?.RegisteredId ?? RecipeGroup.RegisterGroup($"CalamityFandom:{key}",
                    new RecipeGroup(() => string.Join(" / ", types.Select(Lang.GetItemNameValue)), types.ToArray()));
                groupsByText[key] = id;
            }

            // Groupes « Any X » du wiki que le jeu n'a pas sous ce nom (ni par alias) : créés depuis leur liste sur la page
            // « Alternative crafting ingredients » (Any Evil Flesh = Shadow Scale / Tissue Sample)
            foreach (var (name, items) in data.Groups)
            {
                string n = Normalize(name);
                if (groupsByText.ContainsKey(n) || aliases.TryGetValue(n, out string alias) && groupsByText.ContainsKey(Normalize(alias)))
                    continue;
                var types = items.Select(ResolveItem).Where(t => t > 0).Distinct().ToArray();
                if (types.Length == 0)
                    continue;
                string text = name;
                groupsByText[n] = RecipeGroup.RegisterGroup($"CalamityFandom:{n}", new RecipeGroup(() => text, types));
            }
        }

        public override void PostAddRecipes()
        {
            LoadBalance();
            VanillaApplied.Clear();
            VanillaKeptOld.Clear();
            var byResult = new Dictionary<int, List<Resolved>>();
            foreach (var recipe in data.Recipes)
            {
                if (!FandomMode.Applies(recipe.Modes))
                    continue;
                var resolved = Resolve(recipe);
                if (resolved == null)
                    continue;
                if (!byResult.TryGetValue(resolved.Result, out var list))
                    byResult[resolved.Result] = list = new();
                list.Add(resolved);
            }

            foreach (var (result, wanted) in byResult)
            {
                // Une recette du wiki produit cet objet : le wiki le connaît, il ne doit pas être masqué en Full Fandom
                // (cas des noms que tools/gen_baseline.py ne sait pas lire hors du jeu, ex. objets de lore)
                Modes.FullFandomHiding.HiddenItems.Remove(result);
                ApplyToResult(result, wanted, wanted[0].Vanilla);
            }

            ApplyShimmer();
        }

        /// <summary>
        /// Calamity++ : Balance/recipes.json → objets de Terraria dont la recette du wiki casserait la progression ou serait
        /// trop pénible (décision du 31/10 : au cas par cas) ; l'ancienne recette reste, celle du wiki s'y ajoute.
        /// </summary>
        private void LoadBalance()
        {
            keepVanilla = new();
            if (!FandomMode.IsPlus || !Mod.FileExists("Balance/recipes.json"))
                return;
            var balance = JsonSerializer.Deserialize<BalanceFile>(Mod.GetFileBytes("Balance/recipes.json"),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            foreach (string name in balance.KeepVanilla.Keys)
            {
                int type = ResolveItem(name);
                if (type > 0)
                    keepVanilla.Add(type);
                else
                    Missing["Balance/recipes.json : " + name] = 1;
            }
        }

        public static string Describe(Resolved r)
        {
            var parts = r.Ingredients.Select(i => $"{i.stack} " + (i.groupId >= 0 ? RecipeGroup.recipeGroups[i.groupId].GetText()
                : Lang.GetItemNameValue(i.accepted.First())));
            var tiles = r.Tiles.Select(t => TileLoader.GetTile(t)?.Name ?? TileID.Search.GetName(t));
            return $"{string.Join(", ", parts)} @ {string.Join(", ", tiles.DefaultIfEmpty("main"))}{(r.NeedsWater ? " + eau" : "")} → {r.Amount}";
        }

        private static void BuildItemNames()
        {
            // Priorité en cas d'homonymes : ce mod, puis Calamity, puis vanilla, puis le reste
            static int Rank(int type) => ItemLoader.GetItem(type)?.Mod.Name switch
            {
                "CalamityFandom" => 0,
                "CalamityMod" => 1,
                null => 2,
                _ => 3,
            };

            itemsByName = new();
            var ranks = new Dictionary<string, int>();
            for (int type = 1; type < ItemLoader.ItemCount; type++)
            {
                string name = Normalize(Lang.GetItemNameValue(type));
                if (name.Length == 0)
                    continue;
                // Un objet masqué dans ce mode passe après son homonyme (Night's Gaze : notre portage en Full Fandom, la
                // Vega de Calamity renommée en Calamity++)
                int rank = Rank(type) + (Modes.FullFandomHiding.HiddenItems.Contains(type) ? 10 : 0);
                if (!ranks.TryGetValue(name, out int best) || rank < best)
                {
                    ranks[name] = rank;
                    itemsByName[name] = type;
                }
            }
        }

        public static int ResolveItem(string name)
        {
            // Table des noms construite en PostAddRecipes : avant, rien n'est trouvé (avant le 30/11 : exception au
            // chargement, le serveur de l'auto-test restait bloqué)
            if (itemsByName == null)
                return -1;
            string n = Normalize(name);
            if (itemsByName.TryGetValue(n, out int type))
                return type;
            // « Elemental Disk (Rogue) » : désambiguïsation du wiki
            int paren = n.LastIndexOf(" (", StringComparison.Ordinal);
            if (paren > 0 && n.EndsWith(')') && itemsByName.TryGetValue(n[..paren], out type))
                return type;
            // Ancien nom encore utilisé par le wiki : on suit sa redirection
            if (aliases.TryGetValue(n, out string target) && Normalize(target) != n)
                return ResolveItem(target);
            return -1;
        }

        /// <summary>Objet propre à Calamity++ en mode Full Fandom : compte comme introuvable pour les recettes.</summary>
        private static bool PlusOnlyInFull(int type) => FandomMode.IsFull && Modes.FullFandomHiding.PlusOnlyItems.Contains(type);

        private static void NoteMissing(string what)
        {
            if (quiet)
                return;
            Missing.TryGetValue(what, out int count);
            Missing[what] = count + 1;
        }

        private static Resolved Resolve(RecipeData recipe)
        {
            int result = ResolveItem(recipe.Result);
            if (result <= 0 || PlusOnlyInFull(result))
                return null; // contenu pas encore créé (ou propre à Calamity++ en Full Fandom) : rien à faire
            string owner = ItemLoader.GetItem(result)?.Mod.Name;
            // Objets de Terraria : appliqués aussi (décision du 31/10) ; leurs noms introuvables ne sont pas comptés dans le
            // rapport (ils ne bloquent pas de contenu du wiki)
            bool vanilla = owner != "CalamityMod" && owner != "CalamityFandom";
            if (vanilla && ItemLoader.GetItem(result) != null)
                return null; // objet d'un autre mod
            quiet = vanilla;

            var resolved = new Resolved { Result = result, Amount = Math.Max(1, recipe.Amount), Page = recipe.Page, Vanilla = vanilla };
            bool ok = true;
            foreach (var ingredient in recipe.Ingredients)
            {
                if (ingredient.Items.Count == 1)
                {
                    string n = Normalize(ingredient.Items[0]);
                    int type = ResolveItem(n);
                    if (type > 0 && !PlusOnlyInFull(type))
                    {
                        resolved.Ingredients.Add((new HashSet<int> { type }, -1, ingredient.Stack));
                        continue;
                    }
                    if (groupsByText.TryGetValue(n, out int groupId)
                        || aliases.TryGetValue(n, out string groupAlias) && groupsByText.TryGetValue(Normalize(groupAlias), out groupId))
                    {
                        resolved.Ingredients.Add((RecipeGroup.recipeGroups[groupId].ValidItems.ToHashSet(), groupId, ingredient.Stack));
                        continue;
                    }
                    NoteMissing("objet : " + ingredient.Items[0]);
                    ok = false;
                }
                else
                {
                    string key = string.Join("/", ingredient.Items.Select(Normalize));
                    if (groupsByText.TryGetValue(key, out int groupId))
                    {
                        resolved.Ingredients.Add((RecipeGroup.recipeGroups[groupId].ValidItems.ToHashSet(), groupId, ingredient.Stack));
                        continue;
                    }
                    foreach (string alt in ingredient.Items.Where(a => ResolveItem(a) <= 0))
                        NoteMissing("objet : " + alt);
                    ok = false;
                }
            }

            foreach (string station in recipe.Stations)
            {
                string n = Normalize(station);
                if (n == "by hand")
                    continue;
                if (n == "water")
                {
                    resolved.NeedsWater = true;
                    continue;
                }
                if (SpecialStations.TryGetValue(n, out int tile))
                {
                    resolved.Tiles.Add(tile);
                    continue;
                }
                // Stations à étapes de ce mod (Aquatic Hypercomputer Static...) : la tuile qui porte le nom, sans espaces.
                // Avant les redirections du wiki, qui ramènent toutes les étapes à la première.
                if (OurStationTile(station) is int ourTile)
                {
                    resolved.Tiles.Add(ourTile);
                    continue;
                }
                int stationItem = ResolveItem(n);
                if (stationItem > 0 && ContentSamples.ItemsByType[stationItem].createTile >= 0)
                {
                    resolved.Tiles.Add(ContentSamples.ItemsByType[stationItem].createTile);
                    continue;
                }
                NoteMissing("station : " + station);
                ok = false;
            }
            quiet = false;
            return ok ? resolved : null;
        }

        private static Dictionary<string, int> ourTiles;

        /// <summary>Tuile de ce mod dont le nom de classe est le nom de la station (lettres seulement, sans la casse).</summary>
        private static int? OurStationTile(string station)
        {
            static string Key(string s) => new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
            if (ourTiles == null)
            {
                ourTiles = new();
                foreach (ModTile t in ModContent.GetInstance<CalamityFandom>().GetContent<ModTile>())
                    ourTiles.TryAdd(Key(t.Name), t.Type);
            }
            return ourTiles.TryGetValue(Key(station), out int type) ? type : null;
        }

        /// <summary>Signature comparable d'une recette : (objets acceptés, quantité) + tuiles + eau.</summary>
        public static string Signature(int amount, IEnumerable<(HashSet<int> accepted, int stack)> ingredients, IEnumerable<int> tiles, bool water)
        {
            var sb = new StringBuilder().Append(amount).Append('|');
            foreach (string part in ingredients.Select(i => string.Join(",", i.accepted.OrderBy(t => t)) + "x" + i.stack).OrderBy(s => s))
                sb.Append(part).Append(';');
            sb.Append('|').Append(string.Join(",", tiles.Distinct().OrderBy(t => t))).Append('|').Append(water);
            return sb.ToString();
        }

        public static string Signature(Resolved r) =>
            Signature(r.Amount, r.Ingredients.Select(i => (i.accepted, i.stack)), r.Tiles, r.NeedsWater);

        public static string Signature(Recipe recipe)
        {
            var ingredients = recipe.requiredItem.Select(item =>
            {
                // Un ingrédient de groupe est représenté par l'objet iconique du groupe
                foreach (int groupId in recipe.acceptedGroups)
                {
                    var group = RecipeGroup.recipeGroups[groupId];
                    if (group.ContainsItem(item.type))
                        return (group.ValidItems.ToHashSet(), item.stack);
                }
                return (new HashSet<int> { item.type }, item.stack);
            });
            bool water = recipe.Conditions.Contains(Condition.NearWater);
            return Signature(recipe.createItem.stack, ingredients, recipe.requiredTile, water);
        }

        private static void ApplyToResult(int result, List<Resolved> wanted, bool vanilla)
        {
            // Calamity++ : ancienne recette gardée, celle du wiki ajoutée à côté
            bool keepOld = vanilla && keepVanilla.Contains(result);
            // Le wiki liste parfois la même recette sur deux pages
            wanted = wanted.GroupBy(Signature).Select(g => g.First()).ToList();
            var existing = Main.recipe.Take(Recipe.numRecipes).Where(r => r.createItem.type == result && !r.Disabled).ToList();

            // Recettes déjà identiques : gardées telles quelles
            var remainingWanted = new List<Resolved>();
            var unmatched = existing.ToList();
            foreach (var target in wanted)
            {
                string sig = Signature(target);
                var same = unmatched.FirstOrDefault(r => Signature(r) == sig);
                if (same != null)
                {
                    unmatched.Remove(same);
                    Unchanged++;
                }
                else
                    remainingWanted.Add(target);
            }
            if (remainingWanted.Count == 0 && (unmatched.Count == 0 || !FandomMode.IsFull))
                return;

            Applied[result] = wanted;
            if (vanilla && remainingWanted.Count > 0)
            {
                VanillaApplied.Add(result);
                if (keepOld)
                    VanillaKeptOld.Add(result);
            }
            var template = existing.FirstOrDefault();
            foreach (var target in remainingWanted)
            {
                // On réécrit la recette existante la plus proche (ingrédients ou station en commun) ; s'il n'y en a
                // qu'une de chaque côté, c'est forcément la même recette remaniée. Sinon on en crée une nouvelle.
                // Objets de Terraria : seulement une recette qui partage un ingrédient (sinon la recette du wiki est une
                // autre façon de le faire, ajoutée : Glass en Astral Clay ne remplace pas Glass en sable)
                var best = unmatched.Where(r => !vanilla || SharedIngredients(r, target) > 0)
                    .Select(r => (recipe: r, score: Similarity(r, target)))
                    .OrderByDescending(x => x.score).FirstOrDefault();
                bool reuse = !keepOld && best.recipe != null
                    && (best.score > 0 || (!vanilla && unmatched.Count == 1 && remainingWanted.Count == 1));

                Recipe recipe;
                string before;
                if (reuse)
                {
                    recipe = best.recipe;
                    unmatched.Remove(recipe);
                    before = Describe(recipe);
                    Edited++;
                }
                else
                {
                    recipe = template != null ? template.Clone() : Recipe.Create(result);
                    recipe.Register();
                    before = "(nouvelle)";
                    Created++;
                }
                Rewrite(recipe, target);
                Changes.Add((result, before, Describe(recipe)));
            }
            // Recettes du jeu absentes du wiki (souvent des recettes inverses mur -> bloc) : conservées, sauf en Full
            // Fandom où seul ce qui est écrit sur le wiki existe ; toujours conservées pour les objets de Terraria, dont
            // le wiki de Calamity ne liste pas les recettes de base
            if (FandomMode.IsFull && !vanilla)
            {
                foreach (var extra in unmatched)
                {
                    Changes.Add((result, Describe(extra), "(désactivée : absente du wiki)"));
                    extra.DisableRecipe();
                    DisabledNotOnWiki++;
                }
            }
            else if (!vanilla)
                Kept += unmatched.Count; // les recettes de base de Terraria, toujours gardées, ne comptent pas ici
        }

        private static int SharedIngredients(Recipe recipe, Resolved target)
        {
            var types = target.Ingredients.SelectMany(i => i.accepted).ToHashSet();
            return recipe.requiredItem.Count(item => types.Contains(item.type));
        }

        private static int Similarity(Recipe recipe, Resolved target) =>
            SharedIngredients(recipe, target) + recipe.requiredTile.Count(target.Tiles.Contains);

        public static string Describe(Recipe recipe)
        {
            var parts = recipe.requiredItem.Select(item =>
            {
                int groupId = recipe.acceptedGroups.FirstOrDefault(g => RecipeGroup.recipeGroups[g].ContainsItem(item.type), -1);
                string name = groupId >= 0 ? RecipeGroup.recipeGroups[groupId].GetText() : Lang.GetItemNameValue(item.type);
                return $"{item.stack} {name}";
            });
            var tiles = recipe.requiredTile.Select(t => TileLoader.GetTile(t)?.Name ?? TileID.Search.GetName(t));
            string water = recipe.Conditions.Contains(Condition.NearWater) ? " + eau" : "";
            return $"{string.Join(", ", parts)} @ {string.Join(", ", tiles.DefaultIfEmpty("main"))}{water} → {recipe.createItem.stack}";
        }

        private static void Rewrite(Recipe recipe, Resolved target)
        {
            recipe.createItem.stack = target.Amount;
            recipe.requiredItem.Clear();
            recipe.acceptedGroups.Clear();
            foreach (var (accepted, groupId, stack) in target.Ingredients)
            {
                if (groupId >= 0)
                    recipe.AddRecipeGroup(groupId, stack);
                else
                    recipe.AddIngredient(accepted.First(), stack);
            }
            recipe.requiredTile.Clear();
            foreach (int tile in target.Tiles.Distinct())
                recipe.AddTile(tile);
            recipe.Conditions.RemoveAll(c => c == Condition.NearWater);
            if (target.NeedsWater)
                recipe.AddCondition(Condition.NearWater);
        }

        /// <summary>Transmutations de la Sanguine Shimmer (Common/Shimmer/SanguineShimmer.cs) : noms du wiki.</summary>
        public static IEnumerable<(string from, string to)> SanguineShimmer()
        {
            foreach (var s in data.Shimmer)
                if (FandomMode.Applies(s.Modes) && Normalize(s.Station ?? "") == "sanguine shimmer")
                    yield return (s.From, s.To);
        }

        private static void ApplyShimmer()
        {
            foreach (var s in data.Shimmer)
            {
                if (!FandomMode.Applies(s.Modes))
                    continue;
                string station = Normalize(s.Station ?? "");
                if (station != "shimmer" && station != "shimmer transmutation")
                    continue; // « Sanguine Shimmer » est une mécanique inventée : pas le Shimmer vanilla
                int from = ResolveItem(s.From), to = ResolveItem(s.To);
                if (from <= 0 || to <= 0)
                    continue;
                bool ours = ItemLoader.GetItem(from)?.Mod.Name is "CalamityMod" or "CalamityFandom"
                    || ItemLoader.GetItem(to)?.Mod.Name is "CalamityMod" or "CalamityFandom";
                if (!ours || ItemID.Sets.ShimmerTransformToItem[from] == to)
                    continue;
                ItemID.Sets.ShimmerTransformToItem[from] = to;
                ShimmerSet++;
            }
        }

        /// <summary>Écrit le bilan (appelé par l'auto-test) dans le dossier indiqué par CALFANDOM_REPORTS.</summary>
        public static void WriteReport(string folder)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Recettes du wiki appliquées en jeu").AppendLine();
            sb.AppendLine("_Généré par l'auto-test (`tools/selftest.py`) à partir de `WikiData/recipes.json`._").AppendLine();
            sb.AppendLine($"- {Applied.Count} objets dont les recettes ont changé : {Edited} recettes modifiées, {Created} créées");
            sb.AppendLine($"- {Kept} recettes du jeu absentes du wiki conservées (ex. recettes inverses mur → bloc) ; désactivées en Full Fandom");
            sb.AppendLine($"- {Unchanged} recettes du wiki déjà identiques au jeu");
            sb.AppendLine($"- {ShimmerSet} transmutations Shimmer ajoutées");
            sb.AppendLine($"- {Missing.Count} noms introuvables (contenu à créer ou nom à corriger), qui bloquent {Missing.Values.Sum()} recettes").AppendLine();
            sb.AppendLine("## Recettes changées").AppendLine();
            sb.AppendLine("| Objet | Avant | Après |").AppendLine("|---|---|---|");
            foreach (var (result, before, after) in Changes.OrderBy(c => Lang.GetItemNameValue(c.result)))
                sb.AppendLine($"| {Lang.GetItemNameValue(result)} | {before} | {after} |");
            sb.AppendLine().AppendLine($"## Objets de Terraria ({VanillaApplied.Count} avec une recette du wiki ; ancienne recette gardée en plus en Calamity++ : {VanillaKeptOld.Count})").AppendLine();
            sb.AppendLine(string.Join(", ", VanillaApplied.Select(t => Lang.GetItemNameValue(t) + (VanillaKeptOld.Contains(t) ? " (ancienne gardée)" : ""))
                .OrderBy(n => n)));
            sb.AppendLine().AppendLine("## Noms introuvables (par nombre de recettes bloquées)").AppendLine();
            foreach (var (name, count) in Missing.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key))
                sb.AppendLine($"- {name} — {count}");
            File.WriteAllText(Path.Combine(folder, "recipes.md"), sb.ToString());
        }
    }
}
