using System.Linq;
using CalamityFandom.Common.Elements;
using CalamityMod.NPCs;
using Terraria;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debuffs
{
    /// <summary>
    /// Icônes de nos debuffs au-dessus des boss, des mini-boss et du Fandom Test Dummy (affichage des debuffs de Calamity,
    /// qui ne connaît que ses debuffs et ceux qu'on lui inscrit). Retour du 30/11 : Abyssal Flames (Calamitas' Brew) ne
    /// s'affichait pas. [technique] Tous nos debuffs y sont inscrits, sauf les statuts d'éléments (sans icône, décision du
    /// 22/10 : particules et teinte seulement).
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
