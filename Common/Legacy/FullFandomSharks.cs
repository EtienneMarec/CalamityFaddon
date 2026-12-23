using System;
using System.Collections.Generic;
using CalamityMod;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Full Fandom: the shark of a tooth necklace. It follows the cursor while a summoning weapon is held, protects the player
    /// otherwise, and stays at the player's side after the Shark Recall key (pressed again, it goes back to work). It takes no minion slot.
    /// [choix] It bites what it touches 3 times per second and sees enemies 800 px around the player.
    /// </summary>
    public abstract class NecklaceShark : ModProjectile
    {
        private const float Sight = 800f, Speed = 22f, Leash = 2400f;

        protected abstract bool Worn(AccessoryPlayer player);

        private ref float Recalled => ref Projectile.ai[0];

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.timeLeft = 2;
        }

        public override bool MinionContactDamage() => true;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || !Worn(owner.GetModPlayer<AccessoryPlayer>()))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;

            if (!Projectile.WithinRange(owner.Center, Leash))
                Projectile.Center = owner.Center;

            Vector2 goal = owner.Center + new Vector2(-60f * owner.direction, -40f);
            bool working = false;
            if (Recalled == 0f)
            {
                bool guided = owner.HeldItem.damage > 0 && owner.HeldItem.CountsAsClass(DamageClass.Summon);
                if (guided)
                {
                    // Only the owner knows where the cursor is
                    if (Projectile.owner == Main.myPlayer && (Projectile.ai[1] != Main.MouseWorld.X || Projectile.ai[2] != Main.MouseWorld.Y))
                    {
                        (Projectile.ai[1], Projectile.ai[2]) = (Main.MouseWorld.X, Main.MouseWorld.Y);
                        if (Main.GameUpdateCount % 6 == 0)
                            Projectile.netUpdate = true;
                    }
                    goal = new Vector2(Projectile.ai[1], Projectile.ai[2]);
                    working = true;
                }
                else if (FindTarget(owner) is { } target)
                {
                    goal = target.Center;
                    working = true;
                }
            }

            Vector2 toGoal = goal - Projectile.Center;
            float distance = toGoal.Length();
            // At work it swims through its goal and turns back; at rest it slows down beside the player
            if (working && distance > 24f)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, toGoal / distance * Speed, 0.12f);
            else if (!working)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, toGoal * 0.08f, 0.15f).ClampMagnitude(0f, Speed * 1.5f);

            if (Math.Abs(Projectile.velocity.X) > 0.5f)
                Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
            else if (!working)
                Projectile.spriteDirection = owner.direction;
            Projectile.rotation = Projectile.velocity.Y * 0.03f * Projectile.spriteDirection;
        }

        private NPC FindTarget(Player owner)
        {
            if (owner.HasMinionAttackTargetNPC && Main.npc[owner.MinionAttackTargetNPC] is { } marked && marked.CanBeChasedBy(Projectile))
                return marked;
            NPC best = null;
            float closest = Sight;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                float distance = npc.Distance(owner.Center);
                if (distance >= closest || !npc.CanBeChasedBy(Projectile))
                    continue;
                (best, closest) = (npc, distance);
            }
            return best;
        }

        /// <summary>Toggles the recall of the player's sharks.</summary>
        internal static void Recall(Player player)
        {
            foreach (Projectile shark in Main.ActiveProjectiles)
            {
                if (shark.owner != player.whoAmI || shark.ModProjectile is not NecklaceShark)
                    continue;
                shark.ai[0] = shark.ai[0] == 0f ? 1f : 0f;
                shark.netUpdate = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, texture.Size() / 2f, Projectile.scale, effects);
            return false;
        }
    }

    /// <summary>200 damage (page).</summary>
    public class BabyReaperShark : NecklaceShark
    {
        public const int Damage = 200;

        public override string Texture => "CalamityFandom/Content/Projectiles/Sharks/BabyReaperShark";

        protected override bool Worn(AccessoryPlayer player) => player.ReaperShark;
    }

    /// <summary>[choix] 70 damage: the page gives none.</summary>
    public class NecklaceSandShark : NecklaceShark
    {
        public const int Damage = 70;

        public override string Texture => "CalamityFandom/Content/Projectiles/Sharks/MiniSandShark";

        protected override bool Worn(AccessoryPlayer player) => player.SandShark;
    }

    public abstract class SharkBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
    }

    public class ReaperSharkBuff : SharkBuff
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Sharks/ReaperSharkBuff";
    }

    public class SandSharkBuff : SharkBuff
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Sharks/SandSharkBuff";
    }

    /// <summary>
    /// Full Fandom: teleport menu of the Astral Arcanum (Underworld, Jungle, Dungeon, random place), opened at the cursor by a key.
    /// It has no cooldown; it does not work while a boss is alive, nor in multiplayer (page).
    /// </summary>
    public class ArcanumMenu : ModSystem
    {
        /// <summary>The image holds the four circles, 36 px from its center in both directions, and the arrow in the middle.</summary>
        private const int Offset = 36, Radius = 20, Border = 60;

        private static readonly string[] Places = { "Underworld", "Jungle", "Dungeon", "Random" };

        public static ModKeybind Toggle { get; private set; }
        public static ModKeybind SharkRecall { get; private set; }

        private static bool open;
        private static int hovered = -1;
        /// <summary>Set on the first frame drawn: the cursor only has the scale of the interface there.</summary>
        private static Vector2? opened;

        public override void Load()
        {
            Toggle = KeybindLoader.RegisterKeybind(Mod, "AstralArcanumUIToggle", "O");
            SharkRecall = KeybindLoader.RegisterKeybind(Mod, "SharkRecall", "U");
        }

        public override void Unload() => Toggle = SharkRecall = null;

        public override void OnWorldUnload() => open = false;

        private static bool Usable(Player player) => !player.dead && player.GetModPlayer<AccessoryPlayer>().Arcanum
            && !CalamityPlayer.areThereAnyDamnBosses && Main.netMode == NetmodeID.SinglePlayer;

        internal static void OnKey(Player player)
        {
            open = !open && Usable(player);
            opened = null;
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int mouse = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (mouse >= 0)
                layers.Insert(mouse, new LegacyGameInterfaceLayer("CalamityFandom: Astral Arcanum", Draw, InterfaceScaleType.UI));
        }

        private bool Draw()
        {
            Player player = Main.LocalPlayer;
            if (!open)
                return true;
            if (!Usable(player))
            {
                open = false;
                return true;
            }

            Vector2 center = opened ??= Vector2.Clamp(Main.MouseScreen, new Vector2(Border), new Vector2(Main.screenWidth, Main.screenHeight) - new Vector2(Border));
            Texture2D texture = ModContent.Request<Texture2D>("CalamityFandom/Content/Projectiles/Sharks/ArcanumMenu").Value;
            Main.spriteBatch.Draw(texture, center, null, Color.White, 0f, texture.Size() / 2f, 1f, SpriteEffects.None, 0f);

            int now = -1;
            for (int i = 0; i < Places.Length; i++)
            {
                var circle = center + new Vector2(i % 2 == 0 ? -Offset : Offset, i < 2 ? -Offset : Offset);
                if (Main.MouseScreen.WithinRange(circle, Radius))
                    now = i;
            }
            if (now != hovered && now >= 0)
                SoundEngine.PlaySound(SoundID.MenuTick);
            hovered = now;
            if (now < 0)
                return true;

            player.mouseInterface = true;
            string name = Mod.GetLocalization("ArcanumMenu." + Places[now], () => Places[now]).Value;
            Vector2 size = FontAssets.MouseText.Value.MeasureString(name);
            Utils.DrawBorderString(Main.spriteBatch, name, center + new Vector2(-size.X / 2f, Offset + Radius + 4f), Color.White);
            if (Main.mouseLeft && Main.mouseLeftRelease)
            {
                Main.mouseLeftRelease = false;
                open = false;
                Teleport(player, now);
            }
            return true;
        }

        private static void Teleport(Player player, int place)
        {
            switch (place)
            {
                case 0:
                    if (CalamityPlayer.GetUnderworldPosition(player) is { } hell)
                        CalamityPlayer.ModTeleport(player, hell, true, TeleportationStyleID.DemonConch);
                    break;
                case 1:
                    if (FindJungle() is { } jungle)
                        CalamityPlayer.ModTeleport(player, jungle);
                    break;
                case 2:
                    CalamityPlayer.ModTeleport(player, new Vector2(Main.dungeonX * 16, Main.dungeonY * 16 - 8));
                    break;
                default:
                    player.TeleportationPotion();
                    SoundEngine.PlaySound(SoundID.Item6, player.Center);
                    break;
            }
        }

        /// <summary>A free spot on jungle grass, as close as possible to the middle of the jungle. Null when the world has none.</summary>
        internal static Vector2? FindJungle()
        {
            var spots = new List<Point>();
            for (int x = 50; x < Main.maxTilesX - 50; x += 5)
                for (int y = (int)(Main.worldSurface * 0.35); y < Main.rockLayer; y++)
                    if (Main.tile[x, y] is { HasTile: true, TileType: TileID.JungleGrass } && !Collision.SolidTiles(x, x + 1, y - 3, y - 1))
                    {
                        spots.Add(new Point(x, y));
                        break;
                    }
            if (spots.Count == 0)
                return null;
            Point spot = spots[spots.Count / 2];
            return new Vector2(spot.X * 16, spot.Y * 16 - 48);
        }
    }
}
