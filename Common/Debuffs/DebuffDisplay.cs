using System.Linq;
using CalamityFandom.Common.Elements;
using CalamityMod.NPCs;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debuffs
{
    /// <summary>
    /// Icons of our debuffs above bosses, mini-bosses and the Fandom Test Dummy (Calamity's debuff display,
    /// which only knows its own debuffs and those registered with it). Feedback of 30/11: Abyssal Flames (Calamitas' Brew) was
    /// not shown. [technique] All our debuffs are registered there, except element statuses (no icon, decision of
    /// 22/10: particles and tint only).
    /// </summary>
    public class DebuffDisplay : ModSystem
    {
        public override void PostSetupContent()
        {
            var list = CalamityGlobalNPC.moddedDebuffTextureList;
            foreach (var buff in Mod.GetContent<ModBuff>())
            {
                if (!Main.debuff[buff.Type] || buff is ElementStatus)
                    continue;
                int type = buff.Type;
                if (list.Any(entry => entry.Item1 == buff.Texture))
                    continue;
                list.Add((buff.Texture, npc => npc.HasBuff(type)));
            }
        }

        public override void Unload() =>
            CalamityGlobalNPC.moddedDebuffTextureList?.RemoveAll(entry => entry.Item1.StartsWith("CalamityFandom/"));
    }
}
