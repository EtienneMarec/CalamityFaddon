using System.Collections.Generic;
using CalamityMod.Tiles.Astral;
using CalamityMod.Tiles.AstralDesert;
using CalamityMod.Tiles.AstralSnow;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.World
{
    /// <summary>
    /// Wiki: Meld Gunk.txt — unbreakable block that randomly replaces the Astral Infection blocks of the Caverns that have
    /// existed for more than 20 minutes. Choices: docs/decisions.md, "Meld Gunk".
    /// </summary>
    public class MeldGunkSystem : ModSystem
    {
        /// <summary>"existed for more than 20 minutes".</summary>
        public const int Delay = 20 * 60 * 60;
        /// <summary>[choix] A block gets a random update about every 18 minutes underground: 1 in 15 turns.</summary>
        public const int Chance = 15;

        /// <summary>[choix] One clock per world, started by the first infected Cavern block seen.</summary>
        public static int Age;

        public static readonly HashSet<int> Infected = new();

        public static bool Ready => Age > Delay;

        public override void PostSetupContent() => Infected.UnionWith(new[]
        {
            ModContent.TileType<AstralDirt>(), ModContent.TileType<AstralStone>(), ModContent.TileType<AstralClay>(), ModContent.TileType<AstralGrass>(),
            ModContent.TileType<NovaeSlag>(), ModContent.TileType<AstralSand>(), ModContent.TileType<AstralSandstone>(),
            ModContent.TileType<HardenedAstralSand>(), ModContent.TileType<AstralIce>(), ModContent.TileType<AstralSnow>(),
        });

        public override void Unload() => Infected.Clear();

        public override void ClearWorld() => Age = 0;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Age > 0)
                tag["meldGunkAge"] = Age;
        }

        public override void LoadWorldData(TagCompound tag) => Age = tag.GetInt("meldGunkAge");

        public override void PostUpdateWorld()
        {
            if (Age > 0 && !Ready)
                Age++;
        }

        public static bool InCaverns(int y) => y > Main.rockLayer && y < Main.UnderworldLayer;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(test =>
            test.Expect(Infected.Count == 10 && WikiOres.TileOf("MeldGunk") > 0, "Meld Gunk: block and infected blocks found"));
    }

    public class MeldGunkSpread : GlobalTile
    {
        public override void RandomUpdate(int i, int j, int type)
        {
            if (!Main.hardMode || Main.netMode == NetmodeID.MultiplayerClient || !MeldGunkSystem.Infected.Contains(type) || !MeldGunkSystem.InCaverns(j))
                return;
            if (MeldGunkSystem.Age == 0)
                MeldGunkSystem.Age = 1;
            if (!MeldGunkSystem.Ready || !Main.rand.NextBool(MeldGunkSystem.Chance) || WikiOres.TileOf("MeldGunk") is not (> 0 and int gunk))
                return;
            Main.tile[i, j].TileType = (ushort)gunk;
            WorldGen.SquareTileFrame(i, j);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, i, j);
        }
    }
}
