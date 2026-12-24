using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Elements;
using CalamityFandom.Common.Legacy;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Debuffs really inflicted by the weapons and by the contact of the enemies, written in data/ingame_debuffs_&lt;mode&gt;.json for
    /// tools/check_debuffs.py. Slow: only with <c>python tools/selftest.py --debuffs</c>.
    /// </summary>
    public class DebuffDump : ModSystem
    {
        private static Dictionary<string, int> onNPC, onPlayer;
        private static readonly Dictionary<string, string> names = new();

        // After the other checks: it leaves traces that disturb them
        public override void PostSetupContent()
        {
            if (SelfTest.Enabled && Environment.GetEnvironmentVariable("CALFANDOM_DEBUFFS") == "1")
                SelfTest.ExtraChecks.Add(Check);
        }

        private static void Record(Dictionary<string, int> buffs, int type, int time)
        {
            // The status of the elements comes with every weapon
            if (BuffLoader.GetBuff(type) is ElementStatus)
                return;
            string name = BuffID.Search.GetName(type);
            names[name] = Lang.GetBuffName(type);
            buffs[name] = Math.Max(time, buffs.GetValueOrDefault(name));
        }

        private static void NPCBuff(On_NPC.orig_AddBuff orig, NPC self, int type, int time, bool quiet)
        {
            // This hook runs before the filter of the Full Fandom mode
            int kept = type;
            if (Legacy.FullFandomDebuffs.Kept(ref kept))
                Record(onNPC, kept, time);
            orig(self, type, time, quiet);
        }

        private static void PlayerBuff(On_Player.orig_AddBuff orig, Player self, int type, int timeToAdd, bool quiet, bool foodHack)
        {
            int kept = type;
            if (Legacy.FullFandomDebuffs.Kept(ref kept))
                Record(onPlayer, kept, timeToAdd);
            orig(self, type, timeToAdd, quiet, foodHack);
        }

        private static void Check(SelfTest test)
        {
            On_NPC.AddBuff += NPCBuff;
            On_Player.AddBuff += PlayerBuff;
            Player saved = Main.player[Main.myPlayer];
            Vector2 screen = Main.screenPosition;
            NPC[] others = Main.npc.Where(n => n.active).ToArray();
            foreach (NPC npc in others)
                npc.active = false;
            Vector2 start = new(Main.maxTilesX * 8f, 3200f);
            List<object> items = new(), npcs = new();
            try
            {
                foreach (ModItem mod in ModContent.GetContent<ModItem>().Where(i => i.Mod.Name is "CalamityMod" or "CalamityFandom"))
                {
                    Item item = new(mod.Type);
                    if (item.damage <= 0)
                        continue;
                    var results = new List<object>();
                    foreach (bool other in new[] { false, true })
                    {
                        onNPC = new();
                        onPlayer = new();
                        int dealt = -1;
                        try
                        {
                            dealt = OldWeapons.FireOnce(new Item(mod.Type), start, other);
                        }
                        catch (Exception e)
                        {
                            onPlayer["error " + e.GetType().Name] = 0;
                        }
                        results.Add(new { dealt, onNPC, onPlayer });
                    }
                    items.Add(new { mod = mod.Mod.Name, cls = mod.Name, name = item.Name, results });
                }
                foreach (ModNPC mod in ModContent.GetContent<ModNPC>().Where(n => n.Mod.Name is "CalamityMod" or "CalamityFandom"))
                {
                    onNPC = new();
                    onPlayer = new();
                    try
                    {
                        NPC npc = new();
                        npc.SetDefaults(mod.Type);
                        npc.Center = start;
                        Player player = Main.player[Main.myPlayer] = new Player { whoAmI = Main.myPlayer, active = true, Center = start };
                        player.statLife = player.statLifeMax2 = 500;
                        for (int i = 0; i < 40; i++) // some are only inflicted by chance
                            NPCLoader.OnHitPlayer(npc, player, new Player.HurtInfo { Damage = 50, SourceDamage = 50, DamageSource = PlayerDeathReason.ByNPC(0) });
                    }
                    catch (Exception e)
                    {
                        onPlayer["error " + e.GetType().Name] = 0;
                    }
                    npcs.Add(new { mod = mod.Mod.Name, cls = mod.Name, name = Lang.GetNPCNameValue(mod.Type), onPlayer });
                }
            }
            finally
            {
                On_NPC.AddBuff -= NPCBuff;
                On_Player.AddBuff -= PlayerBuff;
                foreach (Projectile projectile in Main.projectile)
                    projectile.active = false;
                foreach (NPC npc in others)
                    npc.active = true;
                Main.player[Main.myPlayer] = saved;
                Main.screenPosition = screen;
            }
            string folder = Environment.GetEnvironmentVariable("CALFANDOM_DUMP");
            if (!string.IsNullOrEmpty(folder))
                File.WriteAllText(Path.Combine(folder, $"ingame_debuffs_{FandomMode.Current}.json"), JsonSerializer.Serialize(new { items, npcs, names }));
            test.Expect(items.Count > 0, $"debuffs: {items.Count} weapons fired, {npcs.Count} NPCs touched");
        }
    }
}
