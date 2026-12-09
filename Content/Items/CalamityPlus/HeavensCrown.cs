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
    /// Wiki : Heaven's Crown.txt — page écrite pour le mod (butin du Heavenly Ogsculite, 10 %, sans page sur le Fandom) :
    /// Calamity++ seulement. [validé 09/12, idée de l'utilisateur] Covering « troll » de fin de jeu : en la portant, on
    /// attrape le soleil ou la lune avec le pointeur et on les déplace dans le ciel, comme dans le menu principal de
    /// Terraria ; [validé 09/12, choix A] l'heure suit (vers la droite le temps avance, vers la gauche il recule, sans
    /// passer du jour à la nuit), pour tout le monde en multijoueur. [choix] Impossible pendant un combat de boss.
    /// Sprite du wiki (Heaven's_Crown.png). Butin : WikiLoot (infobox du Heavenly Ogsculite).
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

        // Un clic commencé sur le soleil ou la lune ne sert pas l'objet en main (une attaque commencée ailleurs continue)
        public override bool CanUseItem(Item item) => !(Player.whoAmI == Main.myPlayer && HeavensCrownSystem.Busy);
    }

    public class HeavensCrownSystem : ModSystem
    {
        /// <summary>[choix 09/12] Rayon d'attrape : disque de 40 % de la taille de l'astre dessiné (le menu prend tout le
        /// carré de l'image, halo compris : trop large, retour de l'utilisateur).</summary>
        public const float GrabRadius = 0.4f;

        /// <summary>Clic commencé sur le soleil ou la lune et toujours tenu (joueur local) : l'astre est attrapé.</summary>
        public static bool Busy => pressOnSky;
        private static bool hovering, grabbing, pressOnSky, prevLeft;
        private static uint lastSend;
        private static double pending = -1;

        public override void Load() => On_Main.DrawSunAndMoon += DrawSunAndMoon;

        // [validé 09/12] On n'attrape l'astre que si le clic commence dessus : un clic commencé ailleurs (attaque en cours)
        // qui passe sur le soleil continue l'attaque. Lu avant la mise à jour des joueurs, donc avant l'usage de l'objet.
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
            // [choix] Pas pendant un combat de boss (garder la nuit pour un boss de nuit, fuir le jour de l'Empress...)
            return !Main.CurrentFrameFlags.AnyActiveBossNPC;
        }

        // Même calcul que Main.DrawSunAndMoon (position de l'astre selon l'heure) et que la prise au menu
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
            // En multijoueur : l'heure part au serveur 10 fois par seconde au plus, et au lâcher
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

        /// <summary>Serveur : applique l'heure demandée (même période de jour ou de nuit, pas pendant un boss).</summary>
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
