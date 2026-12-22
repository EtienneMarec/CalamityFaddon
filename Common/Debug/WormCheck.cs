using CalamityFandom.Content.Legacy.NPCs.DevourerofGods;
using CalamityFandom.Content.Legacy.NPCs.NormalNPCs;
using CalamityFandom.Content.NPCs.BronzeSerpent;
using CalamityFandom.Content.NPCs.LaRuga;
using CalamityFandom.Content.NPCs.Mechawyrm;
using CalamityFandom.Content.NPCs.Secretary;
using CalamityFandom.Content.NPCs.SkyAbyss;
using CalamityFandom.Content.NPCs.WulfrumExcavator;
using CalamityFandom.Content.NPCs.YharimWorm;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>Self-test: every worm keeps its whole body after a few ticks (four of them lost it for weeks, 22/12).</summary>
    public class WormCheck : ModSystem
    {
        public override void Load() => SelfTest.ExtraChecks.Add(test =>
        {
            Check<BronzeSerpentHead>(test, BronzeSerpentHead.Segments);
            Check<SecretaryHead>(test, SecretaryHead.Segments);
            Check<EsserwyrmHead>(test, EsserwyrmHead.Segments);
            Check<YharimWormHead>(test, YharimWormHead.Segments);
            Check<LaveRugamariusHead>(test, LaveRugamariusHead.Segments);
            Check<MechawyrmHead>(test, MechawyrmHead.Segments);
            Check<WulfrumExcavatorHead>(test, WulfrumExcavatorHead.BodyCount);
            Check<CosmicGuardianHead>(test, CosmicGuardianHead.BodySegments);
            Check<AquaticSeekerHead>(test, AquaticSeekerHead.BodyCount);
            Check<ArmoredDiggerHead>(test, ArmoredDiggerHead.BodyCount);
        });

        private static void Check<T>(SelfTest test, int expected) where T : ModNPC
        {
            foreach (NPC npc in Main.npc)
                npc.active = false;
            // The player next to it: some worms leave when nobody is near
            Vector2 place = Main.player[0].position;
            Main.player[0].Center = new Vector2(Main.maxTilesX * 8, Main.maxTilesY * 8 - 200);
            // Not at index 0: a wrong link to the head would go unseen
            int head = NPC.NewNPC(new EntitySource_WorldEvent(), Main.maxTilesX * 8, Main.maxTilesY * 8, ModContent.NPCType<T>(), 60);
            for (int tick = 0; tick < 4; tick++)
                for (int i = 0; i < Main.maxNPCs; i++)
                    if (Main.npc[i].active)
                        Main.npc[i].AI(); // not UpdateNPC: with no player in the self-test, it removes the heads at once
            Main.player[0].position = place;
            int pieces = 0;
            foreach (NPC npc in Main.ActiveNPCs)
                if (npc.whoAmI != head && npc.realLife == head)
                    pieces++;
            foreach (NPC npc in Main.npc)
                npc.active = false;
            test.Expect(pieces >= expected - 1, $"{typeof(T).Name} : corps complet ({pieces} morceaux pour {expected} attendus)");
        }
    }
}
