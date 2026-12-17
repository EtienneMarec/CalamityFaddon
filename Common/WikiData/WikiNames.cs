using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Resolves wiki names to in-game NPC types, by English name. Translated names only exist
    /// from AddRecipeGroups on: only call from there (PostAddRecipes in practice).
    /// </summary>
    public static class WikiNames
    {
        private static Dictionary<string, List<int>> npcsByName;

        public static void Reset() => npcsByName = null;

        private static Dictionary<string, List<int>> NPCs
        {
            get
            {
                if (npcsByName != null)
                    return npcsByName;
                npcsByName = new();
                for (int type = 1; type < NPCLoader.NPCCount; type++)
                {
                    string n = WikiRecipes.Normalize(Lang.GetNPCNameValue(type));
                    if (n.Length == 0)
                        continue;
                    if (!npcsByName.TryGetValue(n, out var list))
                        npcsByName[n] = list = new();
                    list.Add(type);
                }
                return npcsByName;
            }
        }

        /// <summary>NPC types for a page title; otherwise, by the names redirecting to it.</summary>
        public static List<int> FindNPCs(string title, IEnumerable<string> aliases = null)
        {
            // "class:Mod/Class" aliases (glossary.json -> npcAliases): take precedence over the name, for two NPCs with the
            // same in-game name (Cataclysm of Calamitas and of Supreme Calamitas)
            var classes = aliases?.Where(a => a.StartsWith("class:", StringComparison.Ordinal)).ToList();
            if (classes != null && classes.Count > 0)
                return classes.Select(a => ModContent.TryFind<ModNPC>(a[6..], out var npc) ? npc.Type : -1).Where(t => t > 0).Distinct().ToList();
            var types = Lookup(title).ToList();
            if (types.Count == 0 && aliases != null)
                types = aliases.SelectMany(Lookup).Distinct().ToList();
            return types;
        }

        private static IEnumerable<int> Lookup(string title)
        {
            string n = WikiRecipes.Normalize(title);
            if (NPCs.TryGetValue(n, out var list))
                return list;
            // "Hive (Enemy)": wiki disambiguation
            int paren = n.LastIndexOf(" (", StringComparison.Ordinal);
            if (paren > 0 && n.EndsWith(')') && NPCs.TryGetValue(n[..paren], out list))
                return list;
            return Array.Empty<int>();
        }
    }

    /// <summary>Clears the name cache on every unload.</summary>
    public class WikiNamesSystem : ModSystem
    {
        public override void Unload() => WikiNames.Reset();
        public override void OnModLoad() => WikiNames.Reset();
    }
}
