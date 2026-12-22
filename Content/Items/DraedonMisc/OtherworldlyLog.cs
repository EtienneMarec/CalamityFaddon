using System;
using System.Collections.Generic;
using CalamityMod.Projectiles.Typeless;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityFandom.Content.Items.DraedonMisc
{
    /// <summary>
    /// Wiki: Otherworldly Log.txt — shows a page written in Draedon's language. Same in both modes.
    /// TODO: reward of the Ultimate Boss Rush, whose bosses do not exist yet; until then the Boss Rush gives it.
    /// </summary>
    public class OtherworldlyLog : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 26;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ModContent.RarityType<HotPink>();
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer && player.ItemAnimationJustStarted)
                OtherworldlyLogScreen.Toggle();
            return true;
        }

        public override void Load() => Common.Debug.SelfTest.ExtraChecks.Add(test =>
        {
            test.Expect(Mod.FileExists("Content/Items/DraedonMisc/OtherworldlyLogPage.rawimg") || Mod.FileExists("Content/Items/DraedonMisc/OtherworldlyLogPage.png"), "Otherworldly Log: page image found");
            test.Expect(ContentSamples.ItemsByType[Type].value == 0 && ContentSamples.ItemsByType[Type].maxStack == 1, "Otherworldly Log: worth nothing, stack of 1");
        });
    }

    /// <summary>The page of the log, in the middle of the screen. A click or Escape closes it.</summary>
    public class OtherworldlyLogScreen : ModSystem
    {
        public const string PagePath = "CalamityFandom/Content/Items/DraedonMisc/OtherworldlyLogPage";
        private const float FadeTime = 20f;
        private static bool open, wasDown;
        private static float fade;

        public static bool IsOpen => open;

        public static void Toggle()
        {
            open = !open;
            wasDown = true; // the click that used the item does not close the page
            SoundEngine.PlaySound(open ? SoundID.MenuOpen : SoundID.MenuClose);
        }

        public static void Close()
        {
            if (open)
                Toggle();
        }

        public override void OnWorldUnload()
        {
            open = false;
            fade = 0f;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            fade = MathHelper.Clamp(fade + (open ? 1f : -1f) / FadeTime, 0f, 1f);
            if (open && (Main.LocalPlayer.dead || Main.mouseLeft && !wasDown))
                Close();
            wasDown = Main.mouseLeft;
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Otherworldly Log", () =>
            {
                if (fade > 0f)
                    Draw(Main.spriteBatch);
                return true;
            }, InterfaceScaleType.UI));
        }

        private static void Draw(SpriteBatch sb)
        {
            Texture2D page = ModContent.Request<Texture2D>(PagePath).Value;
            if (open)
                Main.LocalPlayer.mouseInterface = true;
            float scale = Math.Min(Main.screenHeight * 0.85f / page.Height, Main.screenWidth * 0.9f / page.Width);
            Vector2 center = new(Main.screenWidth / 2f, Main.screenHeight / 2f + (1f - fade) * 60f);
            sb.Draw(page, center, null, Color.White * fade, 0f, page.Size() / 2f, scale, SpriteEffects.None, 0f);
        }
    }

    public class OtherworldlyLogPlayer : ModPlayer
    {
        // Escape closes the page instead of opening the inventory
        public override void SetControls()
        {
            if (Player.whoAmI != Main.myPlayer || !OtherworldlyLogScreen.IsOpen || !Main.keyState.IsKeyDown(Keys.Escape))
                return;
            Player.controlInv = false;
            Player.releaseInventory = false;
            OtherworldlyLogScreen.Close();
        }
    }

    /// <summary>The end of the Boss Rush gives the log to every player, next to Calamity's Rock.</summary>
    public class OtherworldlyLogReward : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ModContent.ProjectileType<BossRushEndEffectThing>();

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (Player player in Main.ActivePlayers)
            {
                int log = Item.NewItem(player.GetSource_Misc("CalamityFandom_BossRushLog"), player.Hitbox, ModContent.ItemType<OtherworldlyLog>());
                if (Main.dedServ && log < Main.maxItems)
                {
                    // One log per player, seen by that player only
                    Main.timeItemSlotCannotBeReusedFor[log] = 54000;
                    NetMessage.SendData(MessageID.InstancedItem, player.whoAmI, -1, null, log);
                    Main.item[log].active = false;
                }
            }
        }
    }
}
