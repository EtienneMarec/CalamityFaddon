// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using Terraria.ID;

namespace CalamityFandom.Content.Legacy.Items.TreasureBags.MiscGrabBags
{
    /// <summary>
    /// Wiki: Sandy Angling Kit.txt — dropped by the Desert Scourge (wiki loot, WikiLoot). Chances identical to the old
    /// code and to the page; stack of 9999 and no value, as in the infobox.
    /// </summary>
    public class SandyAnglingKit : AnglingKit
    {
        protected override int Rarity => ItemRarityID.Blue;

        protected override Row[] Table => new Row[]
        {
            new(Gear, 15, 12),
            new(Tools, 10, 9),
            new(Clothes, 5, 4),
            new(Potions, 5, 4, 2, 3),
            new(new int[] { ItemID.GoldenBugNet }, 20, 18, Condition: new SkeletronDefeated()), // "If Skeletron has been defeated"
        };
    }
}
