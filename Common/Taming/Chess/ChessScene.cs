using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Taming.Chess
{
    /// <summary>
    /// Chess game against an opponent (Holographic Chessboard): the Brain of Cthulhu (Taming), or [validé 31/10]
    /// any other NPC within 10 blocks, town NPCs included, bosses excluded (it does nothing, it is just for
    /// fun); nobody in range: same staging, "Sit at the chessboard and play with yourself" in place of
    /// the opponent. Everything stops
    /// during the game (players, enemies, the boss and its attacks, projectiles). [validé 31/10] Staging, in
    /// order: the table, the player's chair then the opponent's appear one by one (drawn over
    /// the scenery); the player goes to sit down; the opponent goes to its chair, pushed back by its sprite's width; they
    /// shake hands (a Creeper, "eye" of the Brain of Cthulhu, comes to the player's hand; any other opponent
    /// hops); then the board opens. The table stays until the end of a boss fight, and disappears at the
    /// end of the game against another NPC. [choix] Durations below; everyone is frozen, in multiplayer too.
    /// </summary>
    public class ChessScene : ModSystem
    {
        public const int TableAt = 0, PlayerChairAt = 15, OpponentChairAt = 30;
        public const int PlayerMoveAt = 45, OpponentMoveAt = 105, HandshakeAt = 155, IntroTicks = 215;
        /// <summary>[validé 31/10] The table appears 7 blocks in front of the player (5 to 10 asked), standing on the ground.</summary>
        public const float TableDistance = 7 * 16f;
        /// <summary>Seat height: player and opponent sit on it, at the same height.</summary>
        public const float SeatHeight = 12f;
        /// <summary>Distance between the table's center and the player's chair.</summary>
        public const float ChairOffset = 40f;
        /// <summary>Range for an opponent that is not a boss: 10 blocks.</summary>
        public const float MobRange = 160f;
        /// <summary>[validé 31/10] Brain of Cthulhu's chair pushed back 7.5 more blocks: its aura hid the scene.</summary>
        public const float BrainExtraReach = 120f;

        /// <summary>Starting position of each opponent (per player), where NPCs are handled.</summary>
        private static readonly Dictionary<int, Vector2> opponentFrom = new();

        /// <summary>A player is playing chess against an opponent, or arm wrestling the Old Man: the world is frozen.</summary>
        public static bool Frozen
        {
            get
            {
                foreach (var p in Main.ActivePlayers)
                    if (!p.dead && (p.GetModPlayer<ChessPlayer>().Open || p.GetModPlayer<ChessPlayer>().Wrestling))
                        return true;
                return false;
            }
        }

        public override void Load()
        {
            On_NPC.UpdateNPC += (orig, self, i) =>
            {
                if (!Frozen)
                    orig(self, i);
            };
            On_Projectile.Update += (orig, self, i) =>
            {
                if (!Frozen || self.type == ModContent.ProjectileType<ChessTable>())
                    orig(self, i);
            };
        }

        public override void ClearWorld() => opponentFrom.Clear();

        /// <summary>
        /// [validé 31/10] No game against a boss before its spawn is over. Calamity gives the Brain of Cthulhu a
        /// spawn animation (shaking, rising from the ground or the sky, roar after 4 s, end around 7 s; 2 s less
        /// when summoned by an item), in state 0 or 1 of its AI (ai[0]): the board waits until it is over. Without this AI:
        /// 2 s after it spawned (the Roar_0 roar lasts 1.98 s, <see cref="ChessBossAge"/>).
        /// </summary>
        public const int RoarTicks = 120;

        public static bool BossStillRoaring(Player player)
        {
            foreach (var n in Main.ActiveNPCs)
            {
                if (n.type != NPCID.BrainofCthulhu || !n.WithinRange(player.Center, 3000f))
                    continue;
                bool calamityAI = n.TryGetGlobalNPC<CalamityMod.NPCs.CalamityVanillaAIOverrideNPC>(out var ai)
                    && ai.AIOverride is CalamityMod.NPCs.VanillaNPCAIOverrides.Bosses.BrainOfCthulhu.BrainOfCthulhuAI;
                if (calamityAI ? n.ai[0] <= 1f : n.GetGlobalNPC<ChessBossAge>().Age < RoarTicks)
                    return true;
            }
            return false;
        }

        /// <summary>An NPC can play chess for fun (town NPCs included): not a boss nor a piece of a Taming boss.</summary>
        public static bool CanPlay(NPC npc) =>
            npc.active && !npc.boss && !NPCID.Sets.ProjectileNPC[npc.type] && npc.lifeMax > 5
            && (npc.realLife < 0 || npc.realLife == npc.whoAmI) && TamingSystem.EntryOf(npc.type) == null;

        /// <summary>Push-back of the opponent's chair: half its sprite's width, plus half the table.</summary>
        public static float ReachFor(NPC npc)
        {
            float width = npc.frame.Width > 0 ? npc.frame.Width * npc.scale : npc.width;
            return 24f + System.MathF.Max(width, npc.width) / 2f + (npc.type == NPCID.BrainofCthulhu ? BrainExtraReach : 0f);
        }

        /// <summary>
        /// The local player starts the game against <paramref name="opponent"/> (called by the board); null: nobody,
        /// the opposite chair stays empty.
        /// </summary>
        public static void Begin(NPC opponent)
        {
            Player player = Main.LocalPlayer;
            int opponentIndex = opponent?.whoAmI ?? -1;
            float reach = opponent != null ? ReachFor(opponent) : ChairOffset;
            Vector2 table = Ground(player.Bottom + new Vector2(player.direction * TableDistance, 0f));
            int preAge = 0;
            int tableType = ModContent.ProjectileType<ChessTable>();
            foreach (var p in Main.ActiveProjectiles)
            {
                if (p.type != tableType || p.owner != player.whoAmI)
                    continue;
                // Same opponent: the table is already there (furniture placement skipped); otherwise, it is put away
                if ((int)p.ai[1] == opponentIndex)
                {
                    table = p.Center;
                    reach = p.ai[0];
                    preAge = PlayerMoveAt;
                }
                else
                    p.Kill();
            }
            if (preAge == 0)
                Projectile.NewProjectile(player.GetSource_Misc("ChessTable"), table, Vector2.Zero, tableType, 0, 0f, player.whoAmI, reach, opponentIndex);
            player.GetModPlayer<ChessPlayer>().From = player.Bottom;
            TamingSystem.ReportChess(true, table, preAge, opponentIndex, reach);
        }

        /// <summary>A player's state (local, or received from the network).</summary>
        public static void Set(int who, bool open, Vector2 table, int preAge, int opponent, float reach)
        {
            var chess = Main.player[who].GetModPlayer<ChessPlayer>();
            chess.Open = open;
            chess.Table = table;
            chess.Start = Main.GameUpdateCount - (uint)preAge;
            chess.Opponent = opponent;
            chess.Reach = reach;
            if (open && opponent >= 0 && opponent < Main.maxNPCs)
                opponentFrom[who] = Main.npc[opponent].Center;
        }

        /// <summary>The board opens when the staging is over.</summary>
        public static bool IntroDone(Player player)
        {
            var chess = player.GetModPlayer<ChessPlayer>();
            return !chess.Open || chess.Age >= IntroTicks;
        }

        /// <summary>Where the opponent sits: centered on its chair, the bottom of its sprite on the seat.</summary>
        public static Vector2 OpponentSeat(ChessPlayer chess, NPC npc) =>
            new Vector2(chess.Table.X + chess.Reach, chess.Table.Y - SeatHeight - npc.height / 2f);

        public static Vector2 PlayerSeat(ChessPlayer chess) => chess.Table + new Vector2(-ChairOffset, -SeatHeight);

        /// <summary>
        /// Ground under a point: first solid block under air, searched from 4 blocks above to 16 below (otherwise the
        /// point itself: the table may float, it does not matter).
        /// </summary>
        private static Vector2 Ground(Vector2 point)
        {
            int x = (int)(point.X / 16f);
            bool air = false;
            for (int y = (int)(point.Y / 16f) - 4, end = y + 20; y < end; y++)
            {
                if (!WorldGen.InWorld(x, y, 2))
                    break;
                Tile tile = Main.tile[x, y];
                bool solid = tile.HasTile && !tile.IsActuated && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]);
                if (solid && air)
                    return new Vector2(point.X, y * 16f);
                air = !solid;
            }
            return point;
        }

        /// <summary>The player's hand during the handshake (same computation everywhere).</summary>
        public static Vector2 HandPosition(Player player, uint age) =>
            player.MountedCenter + new Vector2(player.direction * 24f, 4f + 5f * System.MathF.Sin(age * 0.5f));

        private static float Smooth(uint age, int from, int to)
        {
            float t = MathHelper.Clamp((age - (float)from) / (to - from), 0f, 1f);
            return t * t * (3f - 2f * t);
        }

        // Opponent movement and handshake (NPCs are frozen: we place them ourselves)
        public override void PostUpdateNPCs()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (var p in Main.ActivePlayers)
            {
                var chess = p.GetModPlayer<ChessPlayer>();
                uint age = chess.Age;
                if (!chess.Open || age > IntroTicks || chess.Opponent < 0 || chess.Opponent >= Main.maxNPCs)
                    continue;
                NPC opponent = Main.npc[chess.Opponent];
                if (!opponent.active || age < OpponentMoveAt)
                    continue;
                Vector2 from = opponentFrom.TryGetValue(p.whoAmI, out var f) ? f : opponent.Center;
                Vector2 seat = OpponentSeat(chess, opponent);
                bool brain = opponent.type == NPCID.BrainofCthulhu;
                Vector2 before = opponent.Center;
                opponent.Center = Vector2.Lerp(from, seat, Smooth(age, OpponentMoveAt, HandshakeAt));
                if (age >= HandshakeAt && !brain)
                    opponent.Center += new Vector2(0f, 4f * System.MathF.Sin(age * 0.5f));
                opponent.velocity = Vector2.Zero;
                MoveParts(opponent, opponent.Center - before, age);
                if (brain && age >= HandshakeAt)
                    ShakeWithCreeper(p, age);
                if (age % 6 == 0 || age == IntroTicks)
                    opponent.netUpdate = true;
            }
        }

        /// <summary>
        /// [validé 31/10] Enemies made of several pieces (Wyvern, worms): the pieces (realLife = the opponent) follow the
        /// head by the same movement.
        /// </summary>
        private static void MoveParts(NPC opponent, Vector2 delta, uint age)
        {
            foreach (var n in Main.ActiveNPCs)
            {
                if (n.whoAmI == opponent.whoAmI || n.realLife != opponent.whoAmI)
                    continue;
                n.Center += delta;
                n.velocity = Vector2.Zero;
                if (age % 6 == 0 || age == IntroTicks)
                    n.netUpdate = true;
            }
        }

        /// <summary>The nearest Creeper (an eye of the Brain of Cthulhu) comes to shake the player's hand.</summary>
        private static void ShakeWithCreeper(Player player, uint age)
        {
            NPC eye = null;
            foreach (var n in Main.ActiveNPCs)
                if (n.type == NPCID.Creeper && (eye == null || n.DistanceSQ(player.Center) < eye.DistanceSQ(player.Center)))
                    eye = n;
            if (eye == null)
                return;
            eye.Center = HandPosition(player, age) + new Vector2(player.direction * eye.width / 2f, 0f);
            eye.velocity = Vector2.Zero;
            if (age % 6 == 0 || age == IntroTicks)
                eye.netUpdate = true;
        }
    }

    /// <summary>
    /// [validé 31/10] No enemy spawns during a game: the world is frozen, but the game kept spawning them,
    /// and they all arrived at once at the end.
    /// </summary>
    public class ChessNoSpawns : GlobalNPC
    {
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (ChessScene.Frozen)
                maxSpawns = 0;
        }
    }

    /// <summary>Age of the bosses that play chess (counted everywhere, server and clients).</summary>
    public class ChessBossAge : GlobalNPC
    {
        public int Age;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.BrainofCthulhu;

        public override void PostAI(NPC npc) => Age++;
    }

    /// <summary>State of a player's chess game: controls cut, walk to the chair, arm stretched out.</summary>
    public class ChessPlayer : ModPlayer
    {
        public bool Open;
        /// <summary>Arm wrestle with the Old Man in progress (Skeletron): the world is frozen too, without staging.</summary>
        public bool Wrestling;
        /// <summary>Start of the staging (Main.GameUpdateCount).</summary>
        public uint Start;
        /// <summary>Middle of the table's bottom.</summary>
        public Vector2 Table;
        public int Opponent = -1;
        /// <summary>Distance from the table's center to the opponent's chair.</summary>
        public float Reach;
        /// <summary>Where the (local) player stood before going to sit down.</summary>
        public Vector2 From;

        public uint Age => Main.GameUpdateCount - Start;

        public override void SetControls()
        {
            if (!ChessScene.Frozen)
                return;
            Player.controlLeft = Player.controlRight = Player.controlUp = Player.controlDown = false;
            Player.controlJump = Player.controlUseItem = Player.controlUseTile = Player.controlThrow = false;
            Player.controlHook = Player.controlMount = Player.controlQuickHeal = Player.controlQuickMana = false;
            Player.controlSmart = Player.controlTorch = false;
        }

        public override void PreUpdateMovement()
        {
            if (!ChessScene.Frozen)
                return;
            Player.velocity = Vector2.Zero;
            PlaceOnSeat();
        }

        /// <summary>
        /// The local player goes to their chair, facing the opponent. Called before and after the game's movement (the
        /// collision corrections happen in between), without the walking offset (gfxOffY) that stayed frozen.
        /// </summary>
        private void PlaceOnSeat()
        {
            if (!Open || Player.whoAmI != Main.myPlayer)
                return;
            float t = MathHelper.Clamp((Age - (float)ChessScene.PlayerMoveAt) / (ChessScene.OpponentMoveAt - ChessScene.PlayerMoveAt), 0f, 1f);
            Player.Bottom = Vector2.Lerp(From, ChessScene.PlayerSeat(this), t * t * (3f - 2f * t));
            Player.velocity = Vector2.Zero;
            Player.gfxOffY = 0f;
            Player.direction = 1;
        }

        // No hits during the game, without the game's invulnerability (which makes the player blink)
        public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot) => !ChessScene.Frozen;

        public override bool CanBeHitByProjectile(Projectile proj) => !ChessScene.Frozen;

        public override void PostUpdate()
        {
            PlaceOnSeat();
            // Nobody opposite: the message appears above the empty chair, at the moment the opponent would come
            if (Open && Opponent < 0 && Age == ChessScene.OpponentMoveAt && Player.whoAmI == Main.myPlayer)
            {
                var chair = new Rectangle((int)(Table.X + Reach) - 40, (int)Table.Y - 80, 80, 40);
                CombatText.NewText(chair, Color.Gold, Terraria.Localization.Language.GetTextValue("Mods.CalamityFandom.Taming.Chess.Alone"), true);
            }
            // Handshake: the front arm stretches towards the eye (Brain of Cthulhu) or towards the opponent
            if (!Open || Opponent < 0 || Age < ChessScene.HandshakeAt || Age > ChessScene.IntroTicks)
                return;
            Vector2 target = ChessScene.HandPosition(Player, Age);
            if (Opponent >= 0 && Opponent < Main.maxNPCs && Main.npc[Opponent].active && Main.npc[Opponent].type != NPCID.BrainofCthulhu)
                target = Main.npc[Opponent].Center;
            Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (target - Player.MountedCenter).ToRotation() - MathHelper.PiOver2);
        }
    }

    /// <summary>
    /// Wooden table and chairs of the chess game (drawing only): ai[0] = push-back of the opponent's chair,
    /// ai[1] = opponent. The furniture appears one piece at a time; removed at the end of the fight (boss) or of the game.
    /// </summary>
    public class ChessTable : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.WoodenTable;

        private ref float Age => ref Projectile.localAI[0];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.timeLeft = 2;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;
            Age++;
            // Each piece of furniture placed: sound and wood dust
            float x = Age == ChessScene.TableAt + 1 ? 0f : Age == ChessScene.PlayerChairAt + 1 ? -ChessScene.ChairOffset
                : Age == ChessScene.OpponentChairAt + 1 ? Projectile.ai[0] : float.NaN;
            if (!float.IsNaN(x))
            {
                Vector2 spot = Projectile.Center + new Vector2(x, -16f);
                SoundEngine.PlaySound(SoundID.Dig, spot);
                for (int i = 0; i < 8; i++)
                    Dust.NewDust(spot - new Vector2(12f), 24, 24, DustID.WoodFurniture);
            }
            // Kept while the game lasts; against a boss, until the end of the fight
            int index = (int)Projectile.ai[1];
            Player owner = Main.player[Projectile.owner];
            var chess = owner.GetModPlayer<ChessPlayer>();
            bool playing = owner.active && chess.Open && chess.Opponent == index;
            bool keep = index < 0 ? playing
                : Main.npc[index].active && (Main.npc[index].boss && owner.active || playing);
            if (keep)
                Projectile.timeLeft = 2;
        }

        public override bool? CanDamage() => false;

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles,
            List<int> overPlayers, List<int> overWiresUI) => behindNPCs.Add(index);

        public override bool PreDraw(ref Color lightColor)
        {
            Main.instance.LoadTiles(TileID.Tables);
            Main.instance.LoadTiles(TileID.Chairs);
            Texture2D table = TextureAssets.Tile[TileID.Tables].Value;
            Texture2D chair = TextureAssets.Tile[TileID.Chairs].Value;
            // Projectile.Center = middle of the table's bottom
            Vector2 floor = Projectile.Center;
            // Wooden table: 3 × 2 tiles (rows of 16 and 18 px, frames 18 px apart)
            if (Age > ChessScene.TableAt)
                for (int x = 0; x < 3; x++)
                    for (int y = 0; y < 2; y++)
                        DrawPiece(table, new Rectangle(x * 18, y * 18, 16, y == 0 ? 16 : 18), floor + new Vector2(-24 + x * 16, -32 + y * 16));
            // Wooden chairs: 1 × 2 tiles (16 and 18 px); frame 0 faces left, 18 faces right
            for (int y = 0; y < 2; y++)
            {
                if (Age > ChessScene.PlayerChairAt)
                    DrawPiece(chair, new Rectangle(18, y * 18, 16, y == 0 ? 16 : 18), floor + new Vector2(-ChessScene.ChairOffset - 8, -32 + y * 16));
                if (Age > ChessScene.OpponentChairAt)
                    DrawPiece(chair, new Rectangle(0, y * 18, 16, y == 0 ? 16 : 18), floor + new Vector2(Projectile.ai[0] - 8, -32 + y * 16));
            }
            return false;
        }

        private static void DrawPiece(Texture2D texture, Rectangle source, Vector2 topLeft)
        {
            Color light = Lighting.GetColor((topLeft + new Vector2(8f)).ToTileCoordinates());
            Main.EntitySpriteDraw(texture, topLeft - Main.screenPosition, source, light, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0);
        }
    }
}
