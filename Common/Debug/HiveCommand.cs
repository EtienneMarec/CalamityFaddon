using System;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Legacy;
using CalamityFandom.Content.Projectiles.Hive;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>Test command: "/wikihive Blight Nuke" makes The Hive fire only this rocket, "/wikihive" makes it random again.</summary>
    public class HiveCommand : ModCommand
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override CommandType Type => CommandType.Chat;
        public override string Command => "wikihive";
        public override string Usage => "/wikihive [rocket name]";
        public override string Description => "Chooses the rocket fired by The Hive (no name: random)";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            HivePlayer hive = caller.Player.GetModPlayer<HivePlayer>();
            hive.Forced = null;
            if (args.Length == 0)
            {
                caller.Reply("/wikihive: random rockets");
                return;
            }
            string name = string.Concat(args);
            HiveType[] found = Enum.GetValues<HiveType>().Where(t => t.ToString().Contains(name, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (found.Length == 0)
            {
                caller.Reply($"/wikihive: no rocket named {string.Join(' ', args)}", Color.Orange);
                return;
            }
            hive.Forced = found[0];
            caller.Reply($"/wikihive: {HiveRockets.Spec(found[0]).Name}");
        }
    }
}
