using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Biomes
{
    /// <summary>
    /// Biome fait de taches dans la Jungle, posées une fois quand un boss est vaincu (et au chargement d'un monde où il
    /// l'est déjà). Les blocs de la Jungle des taches sont remplacés par ceux du biome ; on est dans le biome quand assez de
    /// ses blocs sont à l'écran.
    /// </summary>
    public abstract class JunglePatchSystem : ModSystem
    {
        public bool Generated;
        public int Tiles;

        protected abstract string Key { get; }
        protected abstract bool Unlocked { get; }
        protected abstract string Message { get; }
        protected abstract Color MessageColor { get; }
        public abstract int Threshold { get; }
        protected abstract int[] BiomeTiles { get; }
        protected abstract (int top, int bottom) Depth { get; }
        protected abstract int PatchCount { get; }
        protected abstract (int min, int max) Radius { get; }
        /// <summary>Remplace la case (x, y) de la Jungle ; renvoie vrai si elle a changé.</summary>
        protected abstract bool Convert(int x, int y, Tile t);
        protected virtual void Decorate(Point center, int radius) { }

        public override void ClearWorld() => Generated = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Generated)
                tag[Key] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Generated = tag.ContainsKey(Key);
        public override void NetSend(BinaryWriter writer) => writer.Write(Generated);
        public override void NetReceive(BinaryReader reader) => Generated = reader.ReadBoolean();

        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            Tiles = 0;
            foreach (int t in BiomeTiles)
                if (t >= 0)
                    Tiles += tileCounts[t];
        }

        public override void PostUpdateWorld()
        {
            if (Generated || Main.netMode == NetmodeID.MultiplayerClient || SubworldSystem.AnyActive() || Main.GameUpdateCount % 120 != 0 || !Unlocked)
                return;
            Generated = true;
            int changed = Generate();
            if (changed == 0)
                return;
            if (Main.netMode == NetmodeID.Server)
            {
                Netplay.ResetSections();
                NetMessage.SendData(MessageID.WorldData);
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(Message), MessageColor);
            }
            else
                Main.NewText(Message, MessageColor);
        }

        /// <summary>Pose les taches ; renvoie le nombre de cases changées.</summary>
        public int Generate()
        {
            var rand = Main.rand;
            int changed = 0, patches = 0;
            (int top, int bottom) = Depth;
            for (int attempt = 0; attempt < 6000 && patches < PatchCount; attempt++)
            {
                int x = rand.Next(100, Main.maxTilesX - 100), y = rand.Next(top, bottom);
                if (!IsJungle(Main.tile[x, y]) || JungleAround(x, y, 12) < 120)
                    continue;
                int radius = rand.Next(Radius.min, Radius.max + 1);
                int here = 0;
                for (int dx = -radius; dx <= radius; dx++)
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        float d = (dx * dx + dy * dy) / (float)(radius * radius);
                        if (d > 1f + rand.NextFloat(-0.15f, 0.1f) || !WorldGen.InWorld(x + dx, y + dy, 20))
                            continue;
                        if (Convert(x + dx, y + dy, Main.tile[x + dx, y + dy]))
                            here++;
                    }
                if (here == 0)
                    continue;
                Decorate(new Point(x, y), radius);
                for (int dx = -radius - 2; dx <= radius + 2; dx++)
                    for (int dy = -radius - 2; dy <= radius + 2; dy++)
                        if (WorldGen.InWorld(x + dx, y + dy, 20))
                            WorldGen.SquareTileFrame(x + dx, y + dy, false);
                changed += here;
                patches++;
            }
            return changed;
        }

        protected static bool IsJungle(Tile t) => t.HasTile && (t.TileType == TileID.Mud || t.TileType == TileID.JungleGrass);

        private static int JungleAround(int x, int y, int r)
        {
            int n = 0;
            for (int dx = -r; dx <= r; dx += 2)
                for (int dy = -r; dy <= r; dy += 2)
                    if (WorldGen.InWorld(x + dx, y + dy, 10) && IsJungle(Main.tile[x + dx, y + dy]))
                        n++;
            return n * 4;
        }

        protected static int TileOf(string name) => Subworlds.Caelus.CaelusGen.TileOf(name);
    }

    // ------------------------------------------------------------------ Plagued Jungle

    /// <summary>
    /// Wiki : Plagued Jungle.txt — biome du Hardmode en taches dans la Jungle après Golem : Plagued Mud et Plagued Grass ;
    /// les ennemis de la peste y apparaissent bien plus (Plague Charger, Plagueshell, Melter, Viruling, Pestilent Slime,
    /// Plaguebringer, et le Plague Emperor) ; en Death Mode, l'eau donne Plague.
    /// [choix] 8 taches (taille du monde), rayon 28 à 45, de la surface de la Jungle au début des cavernes ; plantes et
    /// lianes de la Jungle retirées des taches ; 150 blocs à l'écran pour y être ; ennemis de la peste × 4 dans le biome ;
    /// Plague 2 s par image dans l'eau en Death. Pas de Plagued Firefly (pas de page).
    /// Blocs (pages des blocs, 14/12) : Stone → Plagued Stone, pierre moussue → Overgrown Plagued Stone (« replaces Moss »),
    /// Clay → Plagued Clay, Sand → Plagued Sand, Silt → Plagued Silt, minerais → Sporezol (« replaces ore », incassable).
    /// Pas de Plagued Hive (citée sur la page, sans page à elle) : les ruches restent.
    /// </summary>
    public class PlaguedJungleSystem : JunglePatchSystem
    {
        public static PlaguedJungleSystem Instance => ModContent.GetInstance<PlaguedJungleSystem>();

        protected override string Key => "plaguedJungle";
        protected override bool Unlocked => NPC.downedGolemBoss;
        protected override string Message => "The jungle festers with a mechanical plague...";
        protected override Color MessageColor => new(120, 200, 60);
        public override int Threshold => 150;
        protected override int[] BiomeTiles => new[] { TileOf("Plagued Mud"), TileOf("Plagued Grass"), TileOf("Plagued Stone"),
            TileOf("Overgrown Plagued Stone"), TileOf("Plagued Clay"), TileOf("Plagued Sand"), TileOf("Plagued Silt") };

        /// <summary>Pierres moussues de Terraria (« replaces Moss »).</summary>
        private static readonly HashSet<ushort> Moss = new()
        {
            TileID.GreenMoss, TileID.BrownMoss, TileID.RedMoss, TileID.BlueMoss, TileID.PurpleMoss, TileID.LavaMoss,
            TileID.ArgonMoss, TileID.KryptonMoss, TileID.XenonMoss, TileID.VioletMoss, TileID.RainbowMoss,
        };
        protected override (int top, int bottom) Depth => ((int)Main.worldSurface - 120, (int)Main.rockLayer + 150);
        protected override int PatchCount => Math.Max(4, Main.maxTilesX / 525);
        protected override (int min, int max) Radius => (28, 45);

        protected override bool Convert(int x, int y, Tile t)
        {
            if (t.HasTile && (t.TileType == TileID.JunglePlants || t.TileType == TileID.JunglePlants2 || t.TileType == TileID.JungleVines
                || t.TileType == TileID.PlantDetritus || t.TileType == TileID.JungleThorns))
            {
                t.HasTile = false;
                return true;
            }
            if (!t.HasTile)
                return false;
            int to = t.TileType switch
            {
                TileID.JungleGrass => TileOf("Plagued Grass"),
                TileID.Mud => TileOf("Plagued Mud"),
                TileID.Stone => TileOf("Plagued Stone"),
                TileID.ClayBlock => TileOf("Plagued Clay"),
                TileID.Sand => TileOf("Plagued Sand"),
                TileID.Silt => TileOf("Plagued Silt"),
                _ when Moss.Contains(t.TileType) => TileOf("Overgrown Plagued Stone"),
                _ when TileID.Sets.Ore[t.TileType] && Main.tileSolid[t.TileType] => TileOf("Sporezol"),
                _ => -1,
            };
            if (to < 0 || to == t.TileType)
                return false;
            t.TileType = (ushort)to;
            return true;
        }
    }

    public class PlaguedJungleBiome : ModBiome
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;
        public override string BestiaryIcon => "CalamityMod/Items/Materials/PlagueCellCanister";
        public override string MapBackground => "Terraria/Images/MapBG9";
        public override bool IsBiomeActive(Player player) => player.ZoneJungle && PlaguedJungleSystem.Instance.Tiles >= PlaguedJungleSystem.Instance.Threshold;
    }

    // ------------------------------------------------------------------ Tarragon Remains

    /// <summary>
    /// Wiki : Tarragon Remains.txt — petit biome dans la Jungle souterraine après Providence : Tarraground et Tarragon Ore
    /// (Uelibloom Ore) ; Bloom Slime y apparaît ; à la pêche, Rear Gar.
    /// [choix] 4 taches (taille du monde), rayon 18 à 30, dans les cavernes de la Jungle ; la boue, l'herbe et la pierre
    /// deviennent du Tarraground, avec des veines de Tarragon Ore ; 100 blocs à l'écran pour y être ; Bloom Slime × 4 ;
    /// pêche : une prise sur quatre est un Rear Gar. Pas encore : Tarragon Trapper, Tarragon Eater, Tarragon Hopper,
    /// Fossilized Acorn, Tarragrass (sans page), Tarragon Carp.
    /// Caisses pêchées remplacées par des Bramble Crates (14/12). TODO : biome silencieux (musique).
    /// </summary>
    public class TarragonRemainsSystem : JunglePatchSystem
    {
        public static TarragonRemainsSystem Instance => ModContent.GetInstance<TarragonRemainsSystem>();

        protected override string Key => "tarragonRemains";
        protected override bool Unlocked => DownedBossSystem.downedProvidence;
        protected override string Message => "Fossilized tree bark is bursting through the jungle's mud";
        protected override Color MessageColor => new(110, 220, 120);
        public override int Threshold => 100;
        protected override int[] BiomeTiles => new[] { TileOf("Tarraground") };
        protected override (int top, int bottom) Depth => ((int)Main.rockLayer + 20, Main.maxTilesY - 260);
        protected override int PatchCount => Math.Max(2, Main.maxTilesX / 1050);
        protected override (int min, int max) Radius => (18, 30);

        protected override bool Convert(int x, int y, Tile t)
        {
            int ground = TileOf("Tarraground");
            if (ground < 0 || !t.HasTile || !(IsJungle(t) || t.TileType == TileID.Stone))
                return false;
            t.TileType = (ushort)ground;
            return true;
        }

        protected override void Decorate(Point center, int radius)
        {
            int ore = TileOf("Tarragon Ore"), ground = TileOf("Tarraground");
            if (ore < 0)
                return;
            for (int v = 0; v < radius / 3; v++)
            {
                int cx = center.X + Main.rand.Next(-radius + 3, radius - 2), cy = center.Y + Main.rand.Next(-radius + 3, radius - 2);
                int size = Main.rand.Next(2, 4);
                for (int dx = -size; dx <= size; dx++)
                    for (int dy = -size; dy <= size; dy++)
                    {
                        Tile t = Main.tile[cx + dx, cy + dy];
                        if (dx * dx + dy * dy <= size * size && t.HasTile && t.TileType == ground)
                            t.TileType = (ushort)ore;
                    }
            }
        }
    }

    public class TarragonRemainsBiome : ModBiome
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;
        public override string BestiaryIcon => "CalamityMod/Items/Placeables/Ores/UelibloomOre";
        public override string MapBackground => "Terraria/Images/MapBG9";
        public override bool IsBiomeActive(Player player) => player.ZoneJungle && player.ZoneRockLayerHeight
            && TarragonRemainsSystem.Instance.Tiles >= TarragonRemainsSystem.Instance.Threshold;
    }

    /// <summary>Apparitions renforcées dans les deux biomes.</summary>
    public class JunglePatchSpawns : GlobalNPC
    {
        private static readonly string[] Plague = { "Plague Charger", "Plagueshell", "Melter", "Viruling", "Pestilent Slime", "Plaguebringer", "Plague Emperor" };
        private static int[] plagueTypes, bloomTypes;

        public override void Unload() => plagueTypes = bloomTypes = null;

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            Player p = spawnInfo.Player;
            if (p.InModBiome<PlaguedJungleBiome>())
            {
                plagueTypes ??= Plague.Select(n => WikiNames.FindNPCs(n).FirstOrDefault(t => t > 0, -1)).Where(t => t > 0).ToArray();
                foreach (int t in plagueTypes)
                    if (pool.TryGetValue(t, out float w) && w > 0f)
                        pool[t] = w * 4f;
            }
            if (p.InModBiome<TarragonRemainsBiome>())
            {
                bloomTypes ??= WikiNames.FindNPCs("Bloom Slime").Where(t => t > 0).ToArray();
                foreach (int t in bloomTypes)
                    pool[t] = Math.Max(pool.TryGetValue(t, out float w) ? w * 4f : 0f, 0.4f);
            }
        }
    }

    public class JunglePatchPlayer : ModPlayer
    {
        /// <summary>Plagued Jungle en Death Mode : l'eau donne Plague.</summary>
        public override void PostUpdateEquips()
        {
            if (CalamityWorld.death && Player.wet && !Player.lavaWet && !Player.honeyWet && Player.InModBiome<PlaguedJungleBiome>())
                Player.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.Plague>(), 120);
        }

        /// <summary>Tarragon Remains : une prise sur quatre est un Rear Gar ; « Any crates caught in the Tarragon Remains will
        /// be instantly replaced by Bramble Crates » (page, 14/12).</summary>
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (npcSpawn > 0 || attempt.inLava || attempt.inHoney || !Player.InModBiome<TarragonRemainsBiome>())
                return;
            if (itemDrop > 0 && ItemID.Sets.IsFishingCrate[itemDrop])
            {
                itemDrop = ItemID.JungleFishingCrateHard;
                return;
            }
            if (!Main.rand.NextBool(4))
                return;
            int gar = WikiRecipes.ResolveItem("Rear Gar");
            if (gar > 0)
                itemDrop = gar;
        }
    }
}

namespace CalamityFandom.Content.Biomes
{
    /// <summary>[technique] Test : /wikipatch plagued|tarragon pose les taches tout de suite (monde solo ou serveur).</summary>
    public class JunglePatchCommand : Terraria.ModLoader.ModCommand
    {
        public override Terraria.ModLoader.CommandType Type => Terraria.ModLoader.CommandType.World;
        public override string Command => "wikipatch";
        public override string Usage => "/wikipatch plagued|tarragon";
        public override string Description => "Generates Plagued Jungle or Tarragon Remains patches now (testing).";

        public override void Action(Terraria.ModLoader.CommandCaller caller, string input, string[] args)
        {
            JunglePatchSystem sys = args.Length > 0 && args[0].StartsWith("t", System.StringComparison.OrdinalIgnoreCase)
                ? Terraria.ModLoader.ModContent.GetInstance<TarragonRemainsSystem>()
                : Terraria.ModLoader.ModContent.GetInstance<PlaguedJungleSystem>();
            sys.Generated = true;
            int n = sys.Generate();
            if (Terraria.Main.netMode == Terraria.ID.NetmodeID.Server)
            {
                Terraria.Netplay.ResetSections();
                Terraria.NetMessage.SendData(Terraria.ID.MessageID.WorldData);
            }
            caller.Reply($"{sys.GetType().Name}: {n} tiles changed");
        }
    }
}
