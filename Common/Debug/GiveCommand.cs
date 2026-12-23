using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Test command: "/wikigive Leeching Dagger, Bloody Rupture, ..." gives every named item (English wiki
    /// names, redirects included). A line of docs/TESTS.md can be pasted as is: the "Lot ... :" prefix,
    /// the final period and the text in parentheses are ignored. Stackable items are given by 99, weapons that use charge
    /// are full.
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
            // "- [ ] Lot du 29/10 : A, B" → "A, B"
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
            for (int i = 0; i < names.Count; i++)
            {
                // "Blood Relic (la nuit)" → "Blood Relic"
                string raw = names[i];
                string name = raw;
                int paren = name.IndexOf(" (", StringComparison.Ordinal);
                int type = WikiRecipes.ResolveItem(name);
                if (type <= 0 && paren > 0)
                    type = WikiRecipes.ResolveItem(name[..paren]);
                // Name with a comma ("War, Horseman of the Apocalypse", 07/12): piece joined back to the next one
                if (type <= 0 && i + 1 < names.Count && WikiRecipes.ResolveItem(raw + ", " + names[i + 1]) is > 0 and var joined)
                {
                    type = joined;
                    i++;
                }
                if (type <= 0)
                {
                    missing.Add(raw);
                    continue;
                }
                Item sample = ContentSamples.ItemsByType[type];
                Item item = new(type, sample.maxStack > 1 ? Math.Min(sample.maxStack, 99) : 1);
                if (item.type >= ItemID.Count && item.Calamity().UsesCharge)
                    item.Calamity().Charge = item.Calamity().MaxCharge;
                caller.Player.QuickSpawnItem(caller.Player.GetSource_FromThis(), item, item.stack);
                given++;
            }
            caller.Reply($"{given} objet(s) donné(s).", Color.LightGreen);
            if (missing.Count > 0)
                caller.Reply("Introuvables : " + string.Join(", ", missing), Color.Orange);
        }
    }
}
