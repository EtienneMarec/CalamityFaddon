using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace CalamityFandom.Content.Subworlds.Exosphere
{
    /// <summary>
    /// The Exosphere : dimension du combat des Exo Mechs. On y entre en jetant une Auric Bar dans un portail de Rusted
    /// Pipes de 4 × 5 cases avec une Flint dans l'inventaire. Vide, sauf des rangées d'Exo Platforms, sous un orage
    /// éternel ; peu après l'entrée, le Draedon de Calamity apparaît, parle et fait choisir l'Exo Mech. Jamais sauvegardée.
    /// Liquides : Electrified même immunisé. Tous les joueurs morts : retour au monde principal. Tout autre PNJ que Draedon,
    /// les Exo Mechs et la faune de la page disparaît aussitôt.
    /// Mechanical Horde : Common/Events/MechanicalHorde.cs ; La Ruga sur la veine de Scoria une fois la Horde finie.
    /// TODO : Wulfrum Megamechwyrm, La Ruga qui mange le minerai, la musique.
    /// Wiki : The Exosphere.txt
    /// </summary>
    public class TheExosphere : Subworld
    {
        public const int W = 1400, H = 520;
        // [choix] 8 rangées d'Exo Platforms, de 1000 cases, toutes les 28 lignes
        public const int FirstRow = 150, RowGap = 28, Rows = 8, RowLeft = 200, RowRight = 1200;

        public override int Width => W;
        public override int Height => H;
        public override bool ShouldSave => false;
        public override bool NormalUpdates => true;
        public override List<GenPass> Tasks => new() { new PassLegacy("The Exosphere", (progress, _) => Generate(progress)) };

        public static bool Active => SubworldSystem.IsActive<TheExosphere>();

        public override void CopyMainWorldData() => SubworldProgress.Copy();
        public override void ReadCopiedMainWorldData() => SubworldProgress.Read();
        public override void CopySubworldData() => SubworldProgress.CopyBack();
        public override void ReadCopiedSubworldData() => SubworldProgress.ReadBack();

        public override void OnLoad() => ExosphereSystem.Reset();

        public static void Generate(GenerationProgress progress)
        {
            progress.Message = "Charging the Exosphere";
            Main.worldSurface = H - 20;
            Main.rockLayer = H - 10;
            for (int x = 0; x < W; x++)
                for (int y = 0; y < H; y++)
                    Main.tile[x, y].ClearEverything();
            int platform = ModContent.Find<ModTile>("CalamityMod/ExoPlatformTile").Type;
            int aeroplate = Caelus.CaelusGen.TileOf("Aeroplate");
            for (int row = 0; row < Rows; row++)
            {
                int y = FirstRow + row * RowGap;
                for (int x = RowLeft; x <= RowRight; x++)
                    WorldGen.PlaceTile(x, y, platform, true, true);
                // [choix] Ancres d'Aeroplate aux deux bouts de chaque rangée (« From terrain : Aeroplate »)
                if (aeroplate >= 0)
                    foreach (int x0 in new[] { RowLeft - 3, RowRight + 1 })
                        for (int dx = 0; dx < 3; dx++)
                            for (int dy = -1; dy <= 1; dy++)
                            {
                                Tile t = Main.tile[x0 + dx, y + dy];
                                t.HasTile = true;
                                t.TileType = (ushort)aeroplate;
                            }
            }
            // Petite veine de Scoria Ore dans le coin en bas à gauche (fantag Polyphemalus)
            int scoria = Caelus.CaelusGen.TileOf("Scoria Ore");
            if (scoria >= 0)
                for (int x = 60; x < 72; x++)
                    for (int y = H - 80; y < H - 75; y++)
                        if (Math.Abs(x - 66) + Math.Abs(y - (H - 78)) < 7)
                        {
                            Tile t = Main.tile[x, y];
                            t.HasTile = true;
                            t.TileType = (ushort)scoria;
                        }
            for (int x = 0; x < W; x++)
                for (int y = 0; y < H; y++)
                    if (Main.tile[x, y].HasTile)
                        WorldGen.SquareTileFrame(x, y, false);
            Main.spawnTileX = W / 2;
            Main.spawnTileY = FirstRow + (Rows / 2) * RowGap;
        }
    }

    public class ExosphereSystem : ModSystem
    {
        private static int timer;
        private static bool draedonCalled;

        public static void Reset()
        {
            timer = 0;
            draedonCalled = false;
        }

        public override void PostUpdateWorld()
        {
            if (!TheExosphere.Active)
                return;
            // « A land of eternal storm » : pluie et nuages permanents
            if (!Main.raining)
                Main.StartRain();
            Main.maxRaining = Math.Max(Main.maxRaining, 0.8f);
            Main.cloudAlpha = Main.maxRaining;
            // « Shortly after entering the subworld, Draedon will spawn in »
            if (++timer == 180 && !draedonCalled)
            {
                draedonCalled = true;
                int draedon = ModContent.Find<ModNPC>("CalamityMod/Draedon").Type;
                Player player = Main.player[Player.FindClosest(new Vector2(TheExosphere.W * 8f, TheExosphere.H * 8f), 1, 1)];
                if (player.active && !player.dead && !NPC.AnyNPCs(draedon))
                {
                    SoundEngine.PlaySound(SoundID.Item122, player.Center);
                    NPC.NewNPC(new Terraria.DataStructures.EntitySource_WorldEvent(), (int)player.Center.X - 8, (int)player.Center.Y - 100, draedon);
                }
            }
            // « Completion also allows La Ruga to spawn in the Exosphere » : [choix] une fois par visite, sur la veine de
            // Scoria du coin en bas à gauche (« with La Ruga on top of it »)
            if (timer == 240 && Common.Events.MechanicalHorde.Done && Main.netMode != NetmodeID.MultiplayerClient
                && ModContent.TryFind("CalamityFandom", "LaRuga", out ModNPC ruga) && !NPC.AnyNPCs(ruga.Type))
                NPC.NewNPC(new Terraria.DataStructures.EntitySource_WorldEvent(), 66 * 16, (TheExosphere.H - 84) * 16, ruga.Type);
        }
    }

    /// <summary>
    /// PNJ de The Exosphere. Autorisés : Draedon et les Exo Mechs (tout CalamityMod.NPCs.ExoMechs), Asura, et après les
    /// Exo Mechs les ennemis Exo de la page. Tout autre PNJ disparaît aussitôt. Apparitions : [choix] Asura dès le début,
    /// les ennemis Exo après la défaite des Exo Mechs ; ceux de la Mechanical Horde attendent l'événement (pas fait).
    /// </summary>
    public class ExosphereGlobalNPC : GlobalNPC
    {
        public static readonly string[] ExoEnemies = { "Blockhound", "Exo Landmaster", "Exo Sentry", "Exo Sphere", "Exo Armada", "Exo Obelisk",
            "Exo Cube", "Exo Mine", "Exoquartz" };

        private static HashSet<int> exoTypes;
        private static int asura = -2;

        private static HashSet<int> ExoTypes => exoTypes ??= ExoEnemies.SelectMany(n => WikiNames.FindNPCs(n)).Where(t => t > 0).ToHashSet();
        private static int Asura => asura == -2 ? asura = WikiNames.FindNPCs("Asura").FirstOrDefault(t => t > 0, -1) : asura;

        public override void Unload()
        {
            exoTypes = null;
            asura = -2;
        }

        public static bool Allowed(NPC npc) =>
            (npc.ModNPC?.Mod.Name == "CalamityMod" && (npc.ModNPC.GetType().Namespace ?? "").StartsWith("CalamityMod.NPCs.ExoMechs", StringComparison.Ordinal))
            || ExoTypes.Contains(npc.type) || npc.type == Asura || npc.type == LaRugaType;

        private static int LaRugaType => ModContent.TryFind("CalamityFandom", "LaRuga", out ModNPC n) ? n.Type : -1;

        public override bool PreAI(NPC npc)
        {
            // Pendant la Mechanical Horde, ses ennemis, ses boss et leurs sbires restent
            if (TheExosphere.Active && !Common.Events.MechanicalHorde.Active && !Allowed(npc))
            {
                npc.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc.whoAmI);
                return false;
            }
            return true;
        }

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!TheExosphere.Active)
                return;
            pool.Clear();
            // Pendant un combat d'Exo Mechs, rien
            if (NPC.AnyNPCs(ModContent.Find<ModNPC>("CalamityMod/Draedon").Type) || Main.npc.Any(n => n.active && n.boss))
                return;
            if (Asura > 0)
                pool[Asura] = 0.3f;
            if (DownedBossSystem.downedExoMechs)
                foreach (int t in ExoTypes)
                    if (!ContentSamples.NpcsByNetId[t].dontCountMe)
                        pool[t] = 0.4f;
        }
    }

    public class ExospherePlayer : ModPlayer
    {
        private bool leaving;

        public override void OnEnterWorld() => leaving = false;

        /// <summary>Liquides : Electrified « regardless of any immunities ».</summary>
        public override void PostUpdateEquips()
        {
            if (!TheExosphere.Active || !(Player.wet || Player.lavaWet || Player.honeyWet || Player.shimmerWet))
                return;
            Player.buffImmune[BuffID.Electrified] = false;
            Player.AddBuff(BuffID.Electrified, 120);
        }

        /// <summary>« If all players are killed, the subworld will be closed and all players will be sent back ».</summary>
        public override void UpdateDead()
        {
            if (!TheExosphere.Active || leaving || Player.whoAmI != Main.myPlayer || Main.player.Any(p => p.active && !p.dead))
                return;
            if (Player.respawnTimer > 60)
                return;
            leaving = true;
            SubworldSystem.Exit();
        }
    }

    /// <summary>
    /// Portail : une Auric Bar posée par terre au milieu d'un cadre de Rusted Pipes de 4 × 5 cases (intérieur libre de
    /// 2 × 3), avec une Flint dans l'inventaire du joueur le plus proche : la barre est consommée et ce joueur entre.
    /// </summary>
    public class ExospherePortal : GlobalItem
    {
        private static int pipes = -2, auricBar = -2, flint = -2;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => true;

        public override void Unload() => pipes = auricBar = flint = -2;

        public override void PostUpdate(Item item)
        {
            if (Main.netMode == NetmodeID.Server || SubworldSystem.AnyActive() || Main.GameUpdateCount % 10 != 0)
                return;
            if (auricBar == -2)
            {
                auricBar = WikiRecipes.ResolveItem("Auric Bar");
                flint = WikiRecipes.ResolveItem("Flint");
            }
            if (item.type != auricBar || auricBar <= 0 || flint <= 0 || Pipes < 0)
                return;
            Point c = item.Center.ToTileCoordinates();
            if (!InPortal(c.X, c.Y))
                return;
            Player p = Main.player[Main.myPlayer];
            if (!p.active || p.dead || p.Distance(item.Center) > 40 * 16 || !p.HasItem(flint))
                return;
            SoundEngine.PlaySound(SoundID.Item122, item.Center);
            for (int i = 0; i < 30; i++)
                Dust.NewDustPerfect(item.Center, DustID.Electric, Main.rand.NextVector2Circular(4f, 4f)).noGravity = true;
            item.stack--;
            if (item.stack <= 0)
                item.TurnToAir();
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, item.whoAmI);
            SubworldSystem.Enter<TheExosphere>();
        }

        /// <summary>La case est dans l'intérieur (2 × 3) d'un cadre de Rusted Pipes de 4 × 5.</summary>
        public static bool InPortal(int x, int y)
        {
            for (int x0 = x - 2; x0 <= x - 1; x0++)
                for (int y0 = y - 3; y0 <= y - 1; y0++)
                    if (Frame(x0, y0))
                        return true;
            return false;
        }

        private static int Pipes => pipes == -2 ? pipes = ModContent.TryFind<ModTile>("CalamityMod/RustedPipes", out var t) ? t.Type : -1 : pipes;

        private static bool Frame(int x0, int y0)
        {
            for (int dx = 0; dx < 4; dx++)
                for (int dy = 0; dy < 5; dy++)
                {
                    if (!WorldGen.InWorld(x0 + dx, y0 + dy, 2))
                        return false;
                    Tile t = Main.tile[x0 + dx, y0 + dy];
                    bool edge = dx == 0 || dx == 3 || dy == 0 || dy == 4;
                    if (edge && (!t.HasTile || t.TileType != Pipes))
                        return false;
                    if (!edge && t.HasTile && Main.tileSolid[t.TileType])
                        return false;
                }
            return true;
        }
    }

    /// <summary>[technique] Test : /wikiexo entre dans The Exosphere ou en sort.</summary>
    public class ExosphereCommand : ModCommand
    {
        public override CommandType Type => CommandType.Chat;
        public override string Command => "wikiexo";
        public override string Usage => "/wikiexo";
        public override string Description => "Enters or leaves The Exosphere (testing).";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (TheExosphere.Active)
                SubworldSystem.Exit();
            else
                SubworldSystem.Enter<TheExosphere>();
        }
    }
}
