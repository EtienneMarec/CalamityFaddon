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
    /// Test command (single player): "/wikispawn Mega Flocko, Green Phantom" spawns the named NPCs (wiki page titles,
    /// redirects included) 20 blocks from the player. Same format as /wikigive ("Lot ... :" prefix ignored).
    /// </summary>
    public class SpawnCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;
        public override string Command => "wikispawn";
        public override string Usage => "/wikispawn NPC One, NPC Two, ...";
        public override string Description => "Spawns every listed wiki NPC near you (single player)";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                caller.Reply("/wikispawn: single player only", Color.Orange);
                return;
            }
            string text = input.Length > Command.Length + 1 ? input[(Command.Length + 2)..] : "";
            int colon = text.IndexOf(" : ", StringComparison.Ordinal);
            if (colon >= 0 && colon < 40)
                text = text[(colon + 3)..];
            var names = text.Split(',').Select(n => n.Trim().TrimEnd('.').Trim()).Where(n => n.Length > 0).ToList();
            if (names.Count == 0)
            {
                caller.Reply(Usage, Color.Orange);
                return;
            }
            Player player = caller.Player;
            var missing = new List<string>();
            int k = 0;
            foreach (string name in names)
            {
                List<int> types = WikiNames.FindNPCs(name);
                if (types.Count == 0)
                {
                    missing.Add(name);
                    continue;
                }
                Vector2 at = player.Center + new Vector2((k++ % 2 == 0 ? 1 : -1) * 20 * 16f, -4 * 16f);
                NPC.NewNPC(player.GetSource_FromThis(), (int)at.X, (int)at.Y, types[0]);
            }
            caller.Reply($"/wikispawn: {k} NPC(s)" + (missing.Count > 0 ? " ; introuvables : " + string.Join(", ", missing) : ""),
                missing.Count > 0 ? Color.Orange : Color.LightGreen);
        }
    }

    /// <summary>Test command (single player): "/wikievent giant skeletons" starts one of the mod's events.</summary>
    public class EventCommand : ModCommand
    {
        internal static readonly Dictionary<string, Action> Events = new(StringComparer.OrdinalIgnoreCase)
        {
            ["giant skeletons"] = () => Content.NPCs.Lot1203.GiantSkeletonEvent.Start(),
            ["ogswarm"] = () => Content.NPCs.Ogswarm.OgswarmEvent.Start(Math.Max(1, Content.NPCs.Ogswarm.OgswarmEvent.Unlocked)),
            // King Slime counts as defeated from then on
            ["jelly monsoon"] = () =>
            {
                NPC.downedSlimeKing = true;
                Main.StartSlimeRain();
            },
            // Baron Strait on the Ocean side nearest the player (without Duke Fishron)
            // Mechanical Horde: in The Exosphere (by day or night for the test)
            ["hydrabots"] = () => Common.Events.HydrabotsInvasion.Start(Main.LocalPlayer),
            ["mechanical horde"] = () => Common.Events.MechanicalHorde.Start(Main.LocalPlayer),
            // Hallow and Astral sanctuaries: placed now, coordinates in the chat (in tiles)
            ["shrines"] = () =>
            {
                Content.Biomes.HardmodeShrines.Place(true, out Point h);
                Content.Biomes.HardmodeShrines.Place(false, out Point a);
                Main.NewText($"Hallow shrine: {h.X}, {h.Y} / Astral shrine: {a.X}, {a.Y} (you: {(int)(Main.LocalPlayer.Center.X / 16)}, {(int)(Main.LocalPlayer.Center.Y / 16)})", Color.LightGreen);
            },
            ["baron strait"] = () => Content.Biomes.BaronStraitSystem.Generate(Main.LocalPlayer.Center.X < Main.maxTilesX * 8f ? -1 : 1),
        };

        public override CommandType Type => CommandType.Chat;
        public override string Command => "wikievent";
        public override string Usage => "/wikievent " + string.Join(" | ", Events.Keys);
        public override string Description => "Starts one of the mod's events (single player)";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            string name = string.Join(" ", args).Trim();
            if (Main.netMode != NetmodeID.SinglePlayer || !Events.TryGetValue(name, out var start))
            {
                caller.Reply(Usage, Color.Orange);
                return;
            }
            start();
        }
    }
}
