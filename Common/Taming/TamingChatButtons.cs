using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// Second dialogue buttons added to base game NPCs for Taming: Tax Collector (Draedon's taxes), Old
    /// Man (arm wrestle). [technique] tModLoader only lets the mod's own NPCs change their buttons (ModNPC.SetChatButtons):
    /// detour on the shared call NPCLoader.SetChatButtons; the click goes through GlobalNPC.PreChatButtonClicked.
    /// </summary>
    public class TamingChatButtons : ModSystem
    {
        private delegate void SetChatButtonsOrig(ref string button, ref string button2);
        private delegate void SetChatButtonsHook(SetChatButtonsOrig orig, ref string button, ref string button2);
        private static Hook hook;

        public override void Load() =>
            hook = new Hook(typeof(NPCLoader).GetMethod(nameof(NPCLoader.SetChatButtons)), (SetChatButtonsHook)OnSetChatButtons);

        public override void Unload()
        {
            hook?.Dispose();
            hook = null;
        }

        private static void OnSetChatButtons(SetChatButtonsOrig orig, ref string button, ref string button2)
        {
            orig(ref button, ref button2);
            string extra = Main.LocalPlayer.TalkNPC?.type switch
            {
                NPCID.TaxCollector => TamingTaxCollector.SecondButton(),
                NPCID.OldMan => OldManWrestle.SecondButton(),
                _ => null,
            };
            if (extra != null)
                button2 = extra;
        }
    }
}
