using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Commande de test : « /wikigive Leeching Dagger, Bloody Rupture, ... » donne tous les objets nommés (noms anglais du
    /// wiki, redirections comprises). On peut coller une ligne de docs/TESTS.md telle quelle : le préfixe « Lot ... : »,
    /// le point final et le texte entre parenthèses sont ignorés. Les objets empilables sont donnés par 99.
    /// </summary>
    public class GiveCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;
        public override string Command => "wikigive";
        public override string Usage => "/wikigive Item One, Item Two, ...";
        public override string Description => "Gives every listed wiki item (comma-separated English names)";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            string text = input.Length > Command.Length + 1 ? input[(Command.Length + 2)..] : "";
            // « - [ ] Lot du 29/10 : A, B » → « A, B »
            int colon = text.IndexOf(" : ", StringComparison.Ordinal);
            if (colon >= 0 && colon < 40)
                text = text[(colon + 3)..];
            var names = text.Split(',').Select(n => n.Trim().TrimEnd('.').Trim()).Where(n => n.Length > 0).ToList();
            if (names.Count == 0)
            {
                caller.Reply(Usage, Color.Orange);
                return;
            }
            var missing = new List<string>();
            int given = 0;
            foreach (string raw in names)
            {
                // « Blood Relic (la nuit) » → « Blood Relic »
                string name = raw;
                int paren = name.IndexOf(" (", StringComparison.Ordinal);
                int type = WikiRecipes.ResolveItem(name);
                if (type <= 0 && paren > 0)
                    type = WikiRecipes.ResolveItem(name[..paren]);
                if (type <= 0)
                {
                    missing.Add(raw);
                    continue;
                }
                Item sample = ContentSamples.ItemsByType[type];
                caller.Player.QuickSpawnItem(caller.Player.GetSource_FromThis(), type, sample.maxStack > 1 ? Math.Min(sample.maxStack, 99) : 1);
                given++;
            }
            caller.Reply($"{given} objet(s) donné(s).", Color.LightGreen);
            if (missing.Count > 0)
                caller.Reply("Introuvables : " + string.Join(", ", missing), Color.Orange);
        }
    }
}
