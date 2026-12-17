using System;
using System.IO;
using CalamityMod.NPCs.SupremeCalamitas;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Fight = CalamityFandom.Common.Taming.TamingSystem.Fight;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// Supreme Calamitas (Taming page: "Tame all previous bosses, and then press alt-f4 once Calamitas is at 5% HP").
    /// [validé 31/10] If every other tamable boss is tamed in this world, her life drops by itself as long as
    /// she is not hit, down to 5%. Quitting the game at that moment (alt-f4, or Save &amp; Exit) tames her: on
    /// the next load of the world, she appears and is tamed at once (loot, Brimstone Witch).
    /// The "quit" is recorded in a separate file, written as soon as 5% is reached and deleted if the fight ends otherwise.
    /// </summary>
    public class SupremeCalamitasQuit : ModSystem
    {
        /// <summary>[choix] From 100% to 5% in 5 minutes.</summary>
        public const int DrainTicks = 5 * 60 * 60;
        public const float Floor = 0.05f;
        private static bool pending;

        private static string MarkerPath => Path.Combine(Main.SavePath, "CalamityFandom_SupremeCalamitasTamed.txt");

        private static string WorldId => Main.ActiveWorldFileData?.UniqueId.ToString() ?? "";

        public static void Remember()
        {
            try
            {
                File.WriteAllText(MarkerPath, WorldId);
            }
            catch (IOException) { }
        }

        public static void Forget()
        {
            try
            {
                if (File.Exists(MarkerPath))
                    File.Delete(MarkerPath);
            }
            catch (IOException) { }
        }

        public override void OnWorldLoad()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            try
            {
                pending = File.Exists(MarkerPath) && File.ReadAllText(MarkerPath).Trim() == WorldId;
            }
            catch (IOException)
            {
                pending = false;
            }
            if (pending)
                Forget();
        }

        public override void PostUpdateWorld()
        {
            if (!pending)
                return;
            foreach (var p in Main.ActivePlayers)
            {
                if (p.dead)
                    continue;
                pending = false;
                TamingSystem.TameOnSpawn(TamingSystem.SupremeCalamitasKey);
                NPC.SpawnOnPlayer(p.whoAmI, ModContent.NPCType<SupremeCalamitas>());
                return;
            }
        }

        /// <summary>Called on each tick of the fight (server or single player).</summary>
        public static void Tick(Fight f, NPC scal)
        {
            if (!TamingSystem.AllOthersTamed())
                return;
            int floor = (int)(scal.lifeMax * Floor);
            if (scal.life > floor)
            {
                // Fractional loss accumulated in f.A
                f.A += scal.lifeMax * (1f - Floor) / DrainTicks;
                int loss = (int)f.A;
                f.A -= loss;
                scal.life = Math.Max(floor, scal.life - loss);
                // It is not the player who hurts her
                f.LastLife[scal.whoAmI] = scal.life;
                if (Main.netMode == NetmodeID.Server && Main.GameUpdateCount % 30 == 0)
                    scal.netUpdate = true;
            }
            f.Progress = Math.Min(99f, (1f - scal.life / (float)scal.lifeMax) * 100f);
            if (scal.life <= floor && !f.Flag)
            {
                f.Flag = true;
                Remember();
                const string key = "Mods.CalamityFandom.Taming.SupremeCalamitasQuit";
                if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), Color.Orange);
                else
                    Main.NewText(Language.GetTextValue(key), Color.Orange);
            }
        }
    }

    /// <summary>
    /// The Fabricational Quartet (Exo Mechs): "File Draedons Taxes". [validé 31/10] During the fight only, the Tax
    /// Collector has a second button that charges 1 platinum: Draedon's taxes are filed, the mechs tamed.
    /// </summary>
    public class TamingTaxCollector : GlobalNPC
    {
        public const string Key = "The Fabricational Quartet";
        public static readonly int Price = Item.buyPrice(platinum: 1);
        private static uint lastPaid;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.TaxCollector;

        /// <summary>A tamable Exo Mech is fighting (seen from the client: the list of defeated bosses is synchronized).</summary>
        private static bool FightOn()
        {
            var e = TamingSystem.Get(Key);
            return e != null && !TamingSystem.Untamable.Contains(Key) && TamingSystem.FindMain(e) != null;
        }

        /// <summary>Second button (TamingChatButtons): only during the fight.</summary>
        public static string SecondButton() => FightOn() ? Language.GetTextValue("Mods.CalamityFandom.Taming.Taxes.Button") : null;

        public override void GetChat(NPC npc, ref string chat)
        {
            if (FightOn())
                chat = Language.GetTextValue("Mods.CalamityFandom.Taming.Taxes.Chat");
        }

        public override bool PreChatButtonClicked(NPC npc, bool firstButton)
        {
            if (firstButton || !FightOn())
                return true;
            var player = Main.LocalPlayer;
            // [validé 31/10] Calamity++: one tax per Exo Mech (3), the next one at least 60 s later
            if (lastPaid != 0 && Main.GameUpdateCount - lastPaid < TamingSystem.TaxGap * 60)
            {
                Main.npcChatText = Language.GetTextValue("Mods.CalamityFandom.Taming.Taxes.Wait",
                    (TamingSystem.TaxGap * 60 - (Main.GameUpdateCount - lastPaid) + 59) / 60);
                return false;
            }
            if (player.BuyItem(Price))
            {
                lastPaid = Main.GameUpdateCount;
                TamingSystem.Report(Key, 1f);
                Main.npcChatText = Language.GetTextValue("Mods.CalamityFandom.Taming.Taxes.Paid");
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Coins);
            }
            else
                Main.npcChatText = Language.GetTextValue("Mods.CalamityFandom.Taming.Taxes.Poor");
            return false;
        }
    }
}
