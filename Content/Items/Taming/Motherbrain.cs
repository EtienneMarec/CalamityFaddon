using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.NPCs.Inventors;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Taming
{
    /// Wiki: Motherbrain.txt
    /// <summary>
    /// Motherbrain: reward of the Queen Bee Taming (Taming page, no page of its own). [validé 10/12, the
    /// user's idea] Calamity++ only (Full Fandom: keepsake with no effect): "FPV" drone shaped like a big bee,
    /// for exploring and fun (like golf). Using the item releases the bee: the movement keys fly it,
    /// the camera follows it, the player stays still; right-click to recall it. No attack, no range or
    /// battery limit (for now). The user's item sprite (13/12, remote control); the bee reuses the Giant Bee.
    /// </summary>
    public class Motherbrain : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = Item.useAnimation = 20;
            Item.noMelee = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);
            Item.UseSound = SoundID.Item97;
        }

        public override bool CanUseItem(Player player) =>
            !FandomMode.IsFull && player.GetModPlayer<MotherbrainPlayer>().DroneProjectile == null;

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, new Vector2(player.direction * 3f, -3f),
                    ModContent.ProjectileType<MotherbrainDrone>(), 0, 0f, player.whoAmI);
            return true;
        }

        // Full Fandom: keepsake (rule for Taming rewards without a page, 31/10)
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!FandomMode.IsFull)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            tooltips.Add(new TooltipLine(Mod, "Souvenir", Language.GetTextValue("Mods.CalamityFandom.Items.Motherbrain.Souvenir")));
        }
    }

    public class MotherbrainDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.QueenBee;

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            var tamed = new LeadingConditionRule(new TamedCondition());
            tamed.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Motherbrain>()));
            npcLoot.Add(tamed);
        }
    }

    public class MotherbrainPlayer : ModPlayer
    {
        /// <summary>Player controls, redirected to the bee while piloting (player's client).</summary>
        public bool Left, Right, Up, Down, Recall;

        public Projectile DroneProjectile
        {
            get
            {
                int type = ModContent.ProjectileType<MotherbrainDrone>();
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.owner == Player.whoAmI && p.type == type)
                        return p;
                return null;
            }
        }

        // While piloting, the character no longer moves or uses anything: its keys go to the bee
        public override void SetControls()
        {
            if (DroneProjectile == null)
            {
                Recall = false;
                return;
            }
            Left = Player.controlLeft;
            Right = Player.controlRight;
            Up = Player.controlUp || Player.controlJump;
            Down = Player.controlDown;
            Recall = Player.controlUseTile && Player.releaseUseTile;
            Player.controlLeft = Player.controlRight = Player.controlUp = Player.controlDown = Player.controlJump = false;
            Player.controlUseItem = Player.controlUseTile = Player.controlHook = Player.controlMount = Player.controlThrow = false;
        }

        // The camera follows the bee
        public override void ModifyScreenPosition()
        {
            Projectile drone = DroneProjectile;
            if (drone != null)
                Main.screenPosition = drone.Center - new Vector2(Main.screenWidth, Main.screenHeight) / 2f;
        }
    }

    /// <summary>The piloted bee: flies freely (inertia), bumps into blocks, gives a little light, hits nobody.</summary>
    public class MotherbrainDrone : ModProjectile
    {
        /// <summary>[choix 10/12] Acceleration per tick, max speed, braking with no key held.</summary>
        public const float Accel = 0.45f, MaxSpeed = 11f, Drag = 0.94f;
        /// <summary>[validé 10/12] Size: a bit under 2 blocks (32 px) high and long. 30 px drawing, 28 px
        /// hitbox (fits through a 2-block tunnel).</summary>
        public const int DrawSize = 30, HitboxSize = 28;
        /// <summary>[choix 11/12] FPV mode: rotation speed (rad/tick, no limit and no self-levelling), gravity, thrust
        /// (up / no key = level hover / down), air drag, max speed.</summary>
        public const float RollRate = 0.09f, Gravity = 0.25f,
            ThrustUp = 0.55f, ThrustDown = 0.08f, AirDrag = 0.985f, FpvMaxSpeed = 16f;

        /// <summary>FPV mode tilt (sent with the projectile so others see it).</summary>
        private ref float Tilt => ref Projectile.ai[0];
        /// <summary>Piloting mode (sent with the projectile): 0 simple, 1 FPV.</summary>
        private bool Fpv => Projectile.ai[1] != 0f;
        /// <summary>[choix 10/12] Slow mining: one pickaxe hit every 30 ticks on the block it pushes against, with the
        /// player's best pickaxe (at least 35, like the Copper Pickaxe): dirt gives way in ~1.5 s.</summary>
        public const int MineEvery = 30, MinPickPower = 35;
        /// <summary>[choix 10/12] A door opened by the bee closes again when it moves 4 blocks away.</summary>
        public const float DoorCloseDistance = 4 * 16f;

        private int mineTimer;
        private readonly System.Collections.Generic.List<Point> openedDoors = new();

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.GiantBee;

        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = HitboxSize;
            Projectile.friendly = Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.netImportant = true;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            if (Projectile.owner == Main.myPlayer)
            {
                var input = owner.GetModPlayer<MotherbrainPlayer>();
                if (input.Recall)
                {
                    input.Recall = false;
                    Projectile.Kill();
                    return;
                }
                Projectile.ai[1] = FandomClientConfig.Instance.MotherbrainControls switch
                {
                    FandomClientConfig.DroneControls.FPV => 1f,
                    _ => 0f,
                };
                Vector2 dir = Fpv ? FlyFpv(input) : FlySimple(input);
                PushBlocks(owner, dir);
                CloseDoorsBehind();
                if (Main.GameUpdateCount % 6 == 0)
                    Projectile.netUpdate = true;
            }
            // The server sends the pilot the terrain around the bee (otherwise it only gets it around the character)
            if (Main.netMode == NetmodeID.Server)
                Terraria.RemoteClient.CheckSection(Projectile.owner, Projectile.Center);

            // Honey light, wing beats (the bobbing is only drawn: it does not move the hitbox)
            Lighting.AddLight(Projectile.Center, 0.9f, 0.7f, 0.25f);
            float facing = Fpv ? (float)Math.Sin(Tilt) : Projectile.velocity.X;
            if (Math.Abs(facing) > (Fpv ? 0.05f : 0.2f))
                Projectile.spriteDirection = Projectile.direction = Math.Sign(facing);
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Projectile.rotation = Fpv ? Tilt : Projectile.velocity.X * 0.04f;
        }

        /// <summary>Simple piloting: the keys push the bee in their direction. Returns the pushed direction.</summary>
        private Vector2 FlySimple(MotherbrainPlayer input)
        {
            var dir = new Vector2((input.Right ? 1 : 0) - (input.Left ? 1 : 0), (input.Down ? 1 : 0) - (input.Up ? 1 : 0));
            if (dir != Vector2.Zero)
            {
                Projectile.velocity += Vector2.Normalize(dir) * Accel;
                if (Projectile.velocity.Length() > MaxSpeed)
                    Projectile.velocity = Vector2.Normalize(Projectile.velocity) * MaxSpeed;
            }
            else
                Projectile.velocity *= Drag;
            return dir;
        }

        /// <summary>FPV piloting [validé 13/12, the user's request: the old Acro mode, renamed FPV; the
        /// "angle" mode that levelled the bee is removed]: left/right spin it with no limit and no self-levelling
        /// (flips possible), up/down set the thrust, which comes from the top of the bee; gravity applies. With no key, the
        /// thrust keeps the bee level in the air, and when tilted it moves forward while losing altitude.</summary>
        private Vector2 FlyFpv(MotherbrainPlayer input)
        {
            int roll = (input.Right ? 1 : 0) - (input.Left ? 1 : 0);
            Tilt = MathHelper.WrapAngle(Tilt + roll * RollRate);
            float thrust = input.Up ? ThrustUp : input.Down ? ThrustDown : Gravity;
            Projectile.velocity += new Vector2((float)Math.Sin(Tilt), -(float)Math.Cos(Tilt)) * thrust;
            Projectile.velocity.Y += Gravity;
            Projectile.velocity *= AirDrag;
            if (Projectile.velocity.Length() > FpvMaxSpeed)
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * FpvMaxSpeed;
            // Pushed direction (mining, doors): the thrust's when accelerating, otherwise downwards when descending
            float sin = (float)Math.Sin(Tilt), cos = (float)Math.Cos(Tilt);
            int dy = input.Up ? (cos > 0.2f ? -1 : cos < -0.2f ? 1 : 0) : input.Down ? 1 : 0;
            return new Vector2(Math.Abs(sin) > 0.2f ? Math.Sign(sin) : 0, dy);
        }

        // Bumps into blocks without vanishing
        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        /// <summary>Block in front of the bee in the pushed direction: closed door → opened; solid block → mined
        /// slowly. [validé 10/12, the user's request]</summary>
        private void PushBlocks(Player owner, Vector2 dir)
        {
            Point? target = null;
            int doorDir = 0;
            foreach (Point t in FrontTiles(dir))
            {
                Tile tile = Framing.GetTileSafely(t);
                if (!tile.HasTile)
                    continue;
                if (dir.X != 0 && (tile.TileType == TileID.ClosedDoor || TileLoader.OpenDoorID(tile) >= 0))
                {
                    doorDir = Math.Sign(dir.X);
                    if (WorldGen.OpenDoor(t.X, t.Y, doorDir))
                    {
                        openedDoors.Add(t);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                            NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 0, t.X, t.Y, doorDir);
                    }
                    return;
                }
                if (target == null && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType] && !tile.IsActuated)
                    target = t;
            }
            if (target == null)
            {
                mineTimer = 0;
                return;
            }
            if (++mineTimer < MineEvery)
                return;
            mineTimer = 0;
            int power = Math.Max(MinPickPower, owner.GetBestPickaxe()?.pick ?? 0);
            owner.PickTile(target.Value.X, target.Value.Y, power);
        }

        /// <summary>Tiles just past the edge of the hitbox, on each axis being pushed.</summary>
        private System.Collections.Generic.IEnumerable<Point> FrontTiles(Vector2 dir)
        {
            Vector2 c = Projectile.Center;
            float edge = HitboxSize / 2f + 4f;
            foreach (float side in new[] { -HitboxSize / 2f + 2f, 0f, HitboxSize / 2f - 2f })
            {
                if (dir.X != 0)
                    yield return new Vector2(c.X + Math.Sign(dir.X) * edge, c.Y + side).ToTileCoordinates();
                if (dir.Y != 0)
                    yield return new Vector2(c.X + side, c.Y + Math.Sign(dir.Y) * edge).ToTileCoordinates();
            }
        }

        private void CloseDoorsBehind()
        {
            for (int i = openedDoors.Count - 1; i >= 0; i--)
            {
                Point d = openedDoors[i];
                if (Vector2.Distance(d.ToWorldCoordinates(), Projectile.Center) < DoorCloseDistance)
                    continue;
                if (WorldGen.CloseDoor(d.X, d.Y) && Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 1, d.X, d.Y);
                openedDoors.RemoveAt(i);
            }
        }

        // Drawing centred on the hitbox, at the wanted size (the default drawing at ×1.6 overflowed into flat floors and
        // ceilings: feedback of 10/12)
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            int frameHeight = tex.Height / Main.projFrames[Type];
            var frame = new Rectangle(0, frameHeight * Projectile.frame, tex.Width, frameHeight);
            float scale = DrawSize / (float)Math.Max(tex.Width, frameHeight);
            float bob = (float)Math.Sin(Main.GameUpdateCount * 0.15f) * 1.5f;
            Main.EntitySpriteDraw(tex, Projectile.Center + new Vector2(0f, bob) - Main.screenPosition, frame,
                Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2f, scale,
                Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item97 with { Pitch = -0.3f }, Projectile.Center);
            for (int i = 0; i < 8; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Bee);
        }
    }
}
