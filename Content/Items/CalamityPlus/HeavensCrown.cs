using System;
using System.IO;
using CalamityFandom.Common.Modes;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.CalamityPlus
{
    /// <summary>
    /// Wiki: Heaven's Crown.txt — page written for the mod (Heavenly Ogsculite loot, 10%, no page on the Fandom):
    /// Calamity++ only. [validé 09/12, user's idea] Endgame "troll" covering: while wearing it, you
    /// grab the sun or the moon with the pointer and move them across the sky, as in Terraria's main
    /// menu; [validé 09/12, option A] the time follows (to the right time moves forward, to the left it goes back, without
    /// switching from day to night), for everyone in multiplayer. [choix] Impossible during a boss fight.
    /// Wiki sprite (Heaven's_Crown.png). Loot: WikiLoot (Heavenly Ogsculite infobox).
    /// </summary>
    public class HeavensCrown : ModItem, ICalamityPlusOnly
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 30;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.Turquoise>();
            Item.value = Item.sellPrice(gold: 15);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) =>
            player.GetModPlayer<HeavensCrownPlayer>().Active = true;
    }

    public class HeavensCrownPlayer : ModPlayer
    {
        public bool Active;

        public override void ResetEffects() => Active = false;

        // A click started on the sun or the moon does not use the held item (an attack started elsewhere goes on)
        public override bool CanUseItem(Item item) => !(Player.whoAmI == Main.myPlayer && HeavensCrownSystem.Busy);
    }

    public class HeavensCrownSystem : ModSystem
    {
        /// <summary>[choix 09/12] Grab radius: disc of 40% of the drawn body's size (the menu takes the whole
        /// square of the image, halo included: too wide, user feedback).</summary>
        public const float GrabRadius = 0.4f;

        /// <summary>Click started on the sun or the moon and still held (local player): the body is grabbed.</summary>
        public static bool Busy => pressOnSky;
        private static bool hovering, grabbing, pressOnSky, prevLeft;
        private static uint lastSend;
        private static double pending = -1;

        public override void Load() => On_Main.DrawSunAndMoon += DrawSunAndMoon;

        // [validé 09/12] The body is only grabbed if the click starts on it: a click started elsewhere (attack in progress)
        // that passes over the sun goes on attacking. Read before the players update, so before the item is used.
        public override void PostUpdateInput()
        {
            bool left = Main.mouseLeft && Main.hasFocus;
            if (left && !prevLeft)
                pressOnSky = hovering && CanGrab();
            else if (!left)
                pressOnSky = false;
            prevLeft = left;
        }

        public static bool CanGrab()
        {
            if (Main.gameMenu || Main.dedServ || !Main.hasFocus || Main.LocalPlayer.dead)
                return false;
            if (!Main.LocalPlayer.GetModPlayer<HeavensCrownPlayer>().Active)
                return false;
            // [choix] Not during a boss fight (keep the night for a night boss, flee the day of the Empress...)
            return !Main.CurrentFrameFlags.AnyActiveBossNPC;
        }

        // Same computation as Main.DrawSunAndMoon (body position from the time) and as the grab in the menu
        private static void DrawSunAndMoon(On_Main.orig_DrawSunAndMoon orig, Main self, Main.SceneArea sceneArea, Color moonColor, Color sunColor, float tempMushroomInfluence)
        {
            orig(self, sceneArea, moonColor, sunColor, tempMushroomInfluence);
            if (!CanGrab() || (Main.dayTime && Main.remixWorld))
            {
                if (grabbing)
                    Release();
                hovering = grabbing = pressOnSky = false;
                return;
            }
            bool day = Main.dayTime;
            double length = day ? Main.dayLength : Main.nightLength;
            int moon = Utils.Clamp(Main.moonType, 0, TextureAssets.Moon.Length - 1);
            int width = day ? TextureAssets.Sun.Width() : TextureAssets.Moon[moon].Width();
            int x = (int)(Main.time / length * (sceneArea.totalWidth + width * 2)) - width;
            double curve = Main.time < length / 2 ? Math.Pow(1.0 - Main.time / length * 2.0, 2.0) : Math.Pow((Main.time / length - 0.5) * 2.0, 2.0);
            int y = (int)(sceneArea.bgTopY + curve * 250.0 + 180.0);
            float scale = (float)(1.2 - curve * 0.4) * Main.ForcedMinimumZoom * (day ? 1.1f : 1f);
            int size = (int)(width * scale);
            var center = new Vector2(x, y + (day ? Main.sunModY : Main.moonModY)) + sceneArea.SceneLocalScreenPositionOffset;
            hovering = Vector2.Distance(center, new Vector2(Main.mouseX, Main.mouseY)) <= size * GrabRadius;
            if (pressOnSky)
                Main.LocalPlayer.mouseInterface = true;
            if (!Main.mouseLeft || !pressOnSky)
            {
                if (grabbing)
                    Release();
                grabbing = false;
                return;
            }
            grabbing = true;
            double time = (day ? Main.dayLength : Main.nightLength) * ((Main.mouseX + width) / (float)(Main.screenWidth + width * 2));
            time = Math.Clamp(time, 10.0, length - 10.0);
            if (day)
                Main.sunModY = (short)(Main.mouseY - y);
            else
                Main.moonModY = (short)(Main.mouseY - y);
            Main.time = time;
            pending = time;
            // In multiplayer: the time goes to the server 10 times per second at most, and on release
            if (Main.netMode == NetmodeID.MultiplayerClient && Main.GameUpdateCount - lastSend >= 6)
                Send();
        }

        private static void Release()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient && pending >= 0)
                Send();
            pending = -1;
        }

        private static void Send()
        {
            lastSend = Main.GameUpdateCount;
            var packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
            packet.Write((byte)CalamityFandom.ExtraPacket.SetClock);
            packet.Write(Main.dayTime);
            packet.Write(pending);
            packet.Send();
        }

        /// <summary>Server: applies the requested time (same day or night period, not during a boss).</summary>
        public static void Receive(BinaryReader reader, int whoAmI)
        {
            bool day = reader.ReadBoolean();
            double time = reader.ReadDouble();
            if (Main.netMode != NetmodeID.Server || day != Main.dayTime || Main.CurrentFrameFlags.AnyActiveBossNPC)
                return;
            Player p = Main.player[whoAmI];
            if (!p.active || !p.GetModPlayer<HeavensCrownPlayer>().Active)
                return;
            Main.time = Math.Clamp(time, 10.0, (day ? Main.dayLength : Main.nightLength) - 10.0);
            NetMessage.SendData(MessageID.WorldData);
        }
    }
}
