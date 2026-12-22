using System.IO;
using System.Collections.Generic;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Items.Accessories.Lot1222
{
    /// <summary>
    /// Wiki: Architect Whirlhammer.txt — left click: a hammer goes to the cursor and spins there for 4 seconds; right click:
    /// 3x3 temporary ice blocks for 15 seconds.
    /// </summary>
    public class ArchitectWhirlhammer : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 50000;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<ArchitectoryPlayer>().Whirlhammer = Item;
    }

    /// <summary>
    /// Wiki: Illucenic Eye.txt — right click on a ground enemy to turn its gravity over (and again to put it back).
    /// Nothing on bosses, minibosses and flying enemies.
    /// </summary>
    public class IllucenicEye : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 100000;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<ArchitectoryPlayer>().Illucenic = true;
    }

    /// <summary>
    /// Wiki: Eye of Architectory.txt — right click: tags an enemy, then brings it upside down to the cursor with three lunar
    /// fireballs; away from any enemy, places 3x3 temporary blocks. Left click: 2 fireballs and 2 spinning hammers.
    /// </summary>
    public class EyeOfArchitectory : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellCopper => 150000;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<ArchitectoryPlayer>().Architectory = Item;
    }

    public class ArchitectoryPlayer : ModPlayer
    {
        private const int TagTime = 60 * 15;

        public bool Illucenic;
        public Item Architectory;
        public Item Whirlhammer;

        private int tagged = -1;
        private int tagType;
        private int tagTimer;
        private int cooldown;

        public override void ResetEffects()
        {
            Illucenic = false;
            Architectory = Whirlhammer = null;
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Player.dead)
                return;
            if (cooldown > 0)
                cooldown--;
            if (tagTimer > 0 && --tagTimer == 0 || tagged >= 0 && (!Main.npc[tagged].active || Main.npc[tagged].type != tagType))
                tagged = -1;
            if (Architectory == null)
                tagged = -1;
            if (!Illucenic && Architectory == null && Whirlhammer == null)
                return;
            if (tagged >= 0 && Main.rand.NextBool(3))
            {
                var dust = Dust.NewDustDirect(Main.npc[tagged].position, Main.npc[tagged].width, Main.npc[tagged].height, DustID.Vortex, 0f, -1f, 100);
                dust.noGravity = true;
            }
            bool busy = Player.mouseInterface || Main.LocalPlayer.talkNPC >= 0 || Main.playerInventory && Main.mouseItem.type > ItemID.None;
            if (busy || cooldown > 0)
                return;
            // The right click of a weapon, of a chest or of an NPC keeps its use
            if (Main.mouseRight && Main.mouseRightRelease && !Player.tileInteractionHappened && !ItemLoader.AltFunctionUse(Player.HeldItem, Player))
                RightClick();
            else if (Player.controlUseItem && (Architectory != null || Whirlhammer != null))
                LeftClick();
        }

        private void RightClick()
        {
            NPC target = null;
            foreach (NPC npc in Main.ActiveNPCs)
                if (!npc.friendly && !npc.dontTakeDamage && npc.lifeMax > 5 && npc.realLife < 0
                    && Utils.CenteredRectangle(npc.Center, npc.Size + new Vector2(24f)).Contains(Main.MouseWorld.ToPoint())
                    && (target == null || npc.DistanceSQ(Main.MouseWorld) < target.DistanceSQ(Main.MouseWorld)))
                    target = npc;

            if (Architectory == null)
            {
                if (Whirlhammer != null && (!Illucenic || target == null))
                {
                    PlaceBlocks();
                    return;
                }
                if (target == null || !UpsideDown.CanTurn(target))
                    return;
                cooldown = 15;
                SoundEngine.PlaySound(SoundID.Item8, target.Center);
                ArchitectoryActions.Send(ArchitectoryActions.Kind.Turn, target.whoAmI, target.Center);
            }
            else if (tagged >= 0)
            {
                NPC npc = Main.npc[tagged];
                Vector2 to = Main.MouseWorld;
                if (Collision.SolidCollision(to - npc.Size / 2f, npc.width, npc.height) || to.Distance(Player.Center) > 1200f)
                    return;
                cooldown = 30;
                tagged = -1;
                ArchitectoryActions.Send(ArchitectoryActions.Kind.Move, npc.whoAmI, to);
                SoundEngine.PlaySound(SoundID.Item8, to);
                for (int i = 0; i < 3; i++)
                    Shoot<LunarFireball>(to + Main.rand.NextVector2CircularEdge(180f, 180f), to, 12f, 150);
            }
            else if (target != null)
            {
                cooldown = 15;
                (tagged, tagType, tagTimer) = (target.whoAmI, target.type, TagTime);
                SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.5f }, target.Center);
            }
            else
                PlaceBlocks();
        }

        private void PlaceBlocks()
        {
            if (Player.Distance(Main.MouseWorld) > 800f)
                return;
            cooldown = 30;
            ArchitectoryActions.Send(ArchitectoryActions.Kind.Blocks, 0, Main.MouseWorld);
        }

        private void LeftClick()
        {
            cooldown = 45;
            if (Whirlhammer != null)
            {
                // Four seconds each: five hammers at most
                int p = Shoot<SpinningWhirlhammer>(Player.Center, Main.MouseWorld, 18f, 20, Whirlhammer);
                Main.projectile[p].ai[0] = Main.MouseWorld.X;
                Main.projectile[p].ai[1] = Main.MouseWorld.Y;
                Main.projectile[p].netUpdate = true;
            }
            if (Architectory == null)
                return;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 from = Player.Center + new Vector2(side * 28f, -20f);
                Shoot<LunarFireball>(from, Main.MouseWorld, 13f, 150);
                Shoot<ArchitectoryHammer>(from, Main.MouseWorld + new Vector2(0f, side * 60f), 16f, 200);
            }
        }

        private int Shoot<T>(Vector2 from, Vector2 to, float speed, int damage, Item source = null) where T : ModProjectile =>
            Projectile.NewProjectile(Player.GetSource_Accessory(source ?? Architectory), from, (to - from).SafeNormalize(Vector2.UnitX * Player.direction) * speed,
                ModContent.ProjectileType<T>(), (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(damage), 4f, Player.whoAmI);
    }

    /// <summary>What the right clicks do to the world: decided by the server.</summary>
    public static class ArchitectoryActions
    {
        public enum Kind : byte { Turn, Move, Blocks }

        public static void Send(Kind kind, int npc, Vector2 at)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Do(kind, npc, at, Main.LocalPlayer.GetModPlayer<ArchitectoryPlayer>().Architectory == null);
                return;
            }
            ModPacket packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
            packet.Write((byte)CalamityFandom.ExtraPacket.Architectory);
            packet.Write((byte)kind);
            packet.Write((byte)npc);
            packet.WriteVector2(at);
            packet.Send();
        }

        public static void Receive(BinaryReader reader, int sender)
        {
            var kind = (Kind)reader.ReadByte();
            int npc = reader.ReadByte();
            Vector2 at = reader.ReadVector2();
            if (Main.netMode != NetmodeID.Server)
                return;
            var player = Main.player[sender].GetModPlayer<ArchitectoryPlayer>();
            if ((player.Illucenic || player.Architectory != null || player.Whirlhammer != null) && at.Distance(player.Player.Center) < 2000f)
                Do(kind, npc, at, player.Architectory == null);
        }

        private static void Do(Kind kind, int index, Vector2 at, bool ice)
        {
            if (kind == Kind.Blocks)
            {
                TemporaryBlocks.Place(at.ToTileCoordinates(), ice);
                return;
            }
            if (index >= Main.maxNPCs || Main.npc[index] is not { active: true, friendly: false } npc)
                return;
            if (kind == Kind.Move)
            {
                npc.Center = at;
                npc.velocity = Vector2.Zero;
            }
            if (UpsideDown.CanTurn(npc))
            {
                var state = npc.GetGlobalNPC<UpsideDown>();
                state.Turned = kind == Kind.Move || !state.Turned;
            }
            npc.netUpdate = true;
        }
    }

    /// <summary>A ground enemy whose gravity goes up: it walks on ceilings, or flies off to the sky.</summary>
    public class UpsideDown : GlobalNPC
    {
        public bool Turned;
        private float lastFall;
        private (float rotation, int side, float offset) drawn;

        public override bool InstancePerEntity => true;

        public override void Load() => Common.Debug.SelfTest.ExtraChecks.Add(test =>
        {
            NPC Sample(int type) => ContentSamples.NpcsByNetId[type];
            test.Expect(CanTurn(Sample(NPCID.Zombie)), "Illucenic Eye: turns the zombies");
            test.Expect(!CanTurn(Sample(NPCID.KingSlime)) && !CanTurn(Sample(NPCID.Guide)), "Illucenic Eye: not the bosses and town NPCs");
            // Flying enemies often lose their gravity only in their AI
            NPC harpy = new();
            harpy.SetDefaults(NPCID.Harpy);
            harpy.noGravity = true;
            test.Expect(!CanTurn(harpy), "Illucenic Eye: not the flying enemies");
            foreach (string name in new[] { "Illucenic Eye", "Eye of Architectory", "Architect Whirlhammer", "Astral Arcanoid Base", "Lunar Arcanoid Base",
                "Godterminal Arcanoid Base", "Glittering Astral Eye", "Gel Sword", "Hell Burst", "Blood Relic", "Flaming Ice Bow" })
            {
                int type = Common.WikiData.WikiRecipes.ResolveItem(name);
                test.Expect(type > 0 && System.Array.Exists(Main.recipe, r => r is { Disabled: false } && r.createItem.type == type), $"{name}: has a recipe");
            }
        });

        /// <summary>Not the bosses, the minibosses (icon on the map), nor what flies.</summary>
        public static bool CanTurn(NPC npc) => !npc.boss && !npc.noGravity && !npc.noTileCollide && !npc.townNPC && npc.realLife < 0
            && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type] && npc.GetBossHeadTextureIndex() < 0;

        public override void PostAI(NPC npc)
        {
            if (!Turned || npc.noGravity)
                return;
            // A jump leaves the ceiling, downwards
            if (lastFall == 0f && npc.velocity.Y < -2f)
                npc.velocity.Y = -npc.velocity.Y;
            npc.GravityMultiplier *= -1f;
            npc.velocity.Y = MathHelper.Max(npc.velocity.Y, -npc.maxFallSpeed);
            lastFall = npc.velocity.Y;
            if (npc.position.Y < 16f * 45f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                // Above the world: gone, without loot
                npc.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
            }
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(Turned);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => Turned = bitReader.ReadBit();

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!Turned)
                return true;
            // Half a turn and the other side: upside down, still facing the same way, against the ceiling
            drawn = (npc.rotation, npc.spriteDirection, npc.gfxOffY);
            npc.rotation += MathHelper.Pi;
            npc.spriteDirection = -npc.spriteDirection;
            npc.gfxOffY += npc.frame.Height * npc.scale - npc.height;
            return true;
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Turned)
                (npc.rotation, npc.spriteDirection, npc.gfxOffY) = drawn;
        }
    }

    /// <summary>The 3x3 blocks: 15 seconds (ice of the Architect Whirlhammer, plates of the Eye of Architectory), never over another tile, nothing dropped.</summary>
    public class TemporaryBlocks : ModSystem
    {
        private const int Lifetime = 60 * 15;

        private static readonly Dictionary<Point, uint> Placed = new();

        public override void ClearWorld() => Placed.Clear();

        public static void Place(Point center, bool ice)
        {
            int type = ice ? ModContent.TileType<TemporaryIce>() : ModContent.TileType<TemporaryPlate>();
            for (int x = center.X - 1; x <= center.X + 1; x++)
                for (int y = center.Y - 1; y <= center.Y + 1; y++)
                {
                    var box = new Rectangle(x * 16, y * 16, 16, 16);
                    if (!WorldGen.InWorld(x, y, 10) || Main.tile[x, y].HasTile || Touches(box) || !WorldGen.PlaceTile(x, y, type, mute: true, forced: true))
                        continue;
                    Placed[new Point(x, y)] = Main.GameUpdateCount + Lifetime;
                }
            SoundEngine.PlaySound(SoundID.Dig, center.ToWorldCoordinates());
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, center.X - 1, center.Y - 1, 3, 3);
        }

        private static bool Touches(Rectangle box)
        {
            foreach (Player player in Main.ActivePlayers)
                if (player.Hitbox.Intersects(box))
                    return true;
            foreach (NPC npc in Main.ActiveNPCs)
                if (!npc.noTileCollide && npc.Hitbox.Intersects(box))
                    return true;
            return false;
        }

        public static bool Has(Point tile) => Placed.ContainsKey(tile);

        public override void PostUpdateWorld() => Remove(false);

        public override void PreSaveAndQuit() => Remove(true);

        private static void Remove(bool all)
        {
            if (Placed.Count == 0 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            List<Point> gone = null;
            foreach (var (tile, end) in Placed)
                if (all || end <= Main.GameUpdateCount)
                    (gone ??= new()).Add(tile);
            if (gone == null)
                return;
            foreach (Point tile in gone)
            {
                Placed.Remove(tile);
                if (!Main.tile[tile].HasTile || TileLoader.GetTile(Main.tile[tile].TileType) is not TemporaryPlate)
                    continue;
                WorldGen.KillTile(tile.X, tile.Y, noItem: true);
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendTileSquare(-1, tile.X, tile.Y);
            }
        }
    }

    /// <summary>"Temporary babilplate": Calamity has no Babilplate, its Elumplate is drawn in green.</summary>
    public class TemporaryPlate : ModTile
    {
        public override string Texture => "CalamityMod/Tiles/Plates/Elumplate";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = false;
            TileID.Sets.DoesntGetReplacedWithTileReplacement[Type] = true;
            DustType = DustID.GreenTorch;
            HitSound = SoundID.Tink;
            if (GetType() == typeof(TemporaryPlate))
                AddMapEntry(new Color(120, 220, 90));
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j) => null;

        // Left in a world saved by a crash: removed little by little
        public override void RandomUpdate(int i, int j)
        {
            if (!TemporaryBlocks.Has(new Point(i, j)))
                WorldGen.KillTile(i, j, noItem: true);
        }

        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref Terraria.DataStructures.TileDrawInfo drawData)
        {
            drawData.colorTint = new Color(140, 255, 110);
            drawData.finalColor = Color.Lerp(drawData.finalColor, new Color(140, 255, 110), 0.5f);
        }
    }

    /// <summary>Temporary ice of the Architect Whirlhammer.</summary>
    public class TemporaryIce : TemporaryPlate
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.IceBlock;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.tileShine2[Type] = true;
            DustType = DustID.Ice;
            HitSound = SoundID.Item50;
            AddMapEntry(new Color(144, 195, 232));
        }

        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref Terraria.DataStructures.TileDrawInfo drawData) { }
    }

    /// <summary>Lunar fireball: homes slightly after a third of a second.</summary>
    public class LunarFireball : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CultistBossFireBall;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.CultistBossFireBall];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.frameCounter % 5 == 0)
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
            if (++Projectile.ai[0] > 20f)
                CalamityUtils.HomeInOnNPC(Projectile, true, 500f, 13f, 20f);
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Vortex, 0f, 0f, 100).noGravity = true;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(150, 255, 220, 120);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f }, Projectile.Center);
            for (int i = 0; i < 14; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Vortex, 0f, 0f, 100, default, 1.4f).noGravity = true;
        }
    }

    /// <summary>Architect Whirlhammer: flies to the cursor, then spins there; 4 seconds in all.</summary>
    public class SpinningWhirlhammer : ArchitectoryHammer
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Vector2 to = new Vector2(Projectile.ai[0], Projectile.ai[1]) - Projectile.Center;
            Projectile.velocity = to.Length() < 18f ? to * 0.5f : to.SafeNormalize(Vector2.Zero) * 18f;
            Projectile.rotation += 0.45f;
        }
    }

    /// <summary>Spinning hammer: goes through 3 enemies.</summary>
    public class ArchitectoryHammer : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1222/ArchitectWhirlhammer";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.timeLeft = 120;
        }

        public override void AI() => Projectile.rotation += 0.35f * (Projectile.velocity.X < 0f ? -1 : 1);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() / 2f, 34f / tex.Width * 1.3f, SpriteEffects.None);
            return false;
        }

        public override void OnKill(int timeLeft) => SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
    }
}
