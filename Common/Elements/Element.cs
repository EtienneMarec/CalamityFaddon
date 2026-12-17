using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace CalamityFandom.Common.Elements
{
    /// <summary>Wiki: Elemental System.txt — the 17 elements, in the page's order.</summary>
    /// <remarks>
    /// One page per element (a sentence and the list of weapons that carry it, from the infoboxes, WikiData/elements.json):
    /// Wiki: Cold (element).txt, Wiki: Fire (element).txt, Wiki: Wind (element).txt, Wiki: Water (element).txt,
    /// Wiki: Poison (element).txt, Wiki: Acid (element).txt, Wiki: Radioactive (element).txt,
    /// Wiki: Electricity (element).txt, Wiki: Stab (element).txt, Wiki: Slash (element).txt, Wiki: Smash (element).txt,
    /// Wiki: Bomb (element).txt, Wiki: Magic (element).txt, Wiki: Dark (element).txt, Wiki: Holy (element).txt,
    /// Wiki: Unholy (element).txt, Wiki: Machine (element).txt
    /// </remarks>
    public enum Element
    {
        Cold, Fire, Wind, Water, Poison, Acid, Radioactive, Electricity,
        Stab, Slash, Smash, Bomb, Magic, Dark, Holy, Unholy, Machine,
    }

    /// <summary>
    /// Lasting effect of an element on a struck NPC (status debuff), based on the sentence of the "Elemental System" page.
    /// The wiki gives no numbers: values chosen in docs/decisions.md.
    /// </summary>
    /// <param name="Dps">Damage per second by progression: pre-Hardmode, Hardmode, post-Moon Lord.</param>
    /// <param name="Slow">Fraction of speed removed (half as much on bosses).</param>
    /// <param name="DamageDown">Fraction of contact damage removed.</param>
    /// <param name="DefenseDown">Fraction of defense removed against hits.</param>
    /// <param name="Confuse">Vanilla confusion ("discombobulate").</param>
    /// <param name="MissChance">Chance to miss a contact hit.</param>
    /// <param name="NoRegen">Prevents regeneration.</param>
    public record ElementEffect(int[] Dps = null, float Slow = 0f, float DamageDown = 0f, float DefenseDown = 0f,
        bool Confuse = false, float MissChance = 0f, bool NoRegen = false);

    public static class ElementInfo
    {
        public const int Count = 17;

        /// <summary>Duration of the status applied on each hit (ticks).</summary>
        public const int StatusTime = 120;

        public static readonly Color[] Colors =
        {
            new(140, 220, 255), // Cold
            new(255, 120, 40),  // Fire
            new(200, 240, 220), // Wind
            new(60, 140, 255),  // Water
            new(120, 200, 60),  // Poison
            new(170, 230, 40),  // Acid
            new(120, 255, 90),  // Radioactive
            new(255, 230, 80),  // Electricity
            new(200, 200, 210), // Stab
            new(220, 60, 60),   // Slash
            new(170, 130, 90),  // Smash
            new(255, 160, 60),  // Bomb
            new(220, 110, 255), // Magic
            new(120, 90, 160),  // Dark
            new(255, 245, 170), // Holy
            new(170, 40, 70),   // Unholy
            new(150, 180, 200), // Machine
        };

        // Wind (knockback, handled on hit) and Bomb (crits, handled on hit) have no lasting status
        public static readonly ElementEffect[] Effects =
        {
            new(Slow: 0.20f, DamageDown: 0.10f),                                         // Cold: slows, weakens
            new(Dps: new[] { 6, 20, 60 }, DefenseDown: 0.10f),                           // Fire: burns, -defense
            null,                                                                        // Wind
            new(Dps: new[] { 3, 10, 30 }, Slow: 0.10f),                                  // Water: slows, drowns
            new(Dps: new[] { 5, 15, 45 }, DamageDown: 0.10f),                            // Poison: poisons, weakens
            new(Dps: new[] { 3, 10, 30 }, Slow: 0.10f, DamageDown: 0.10f, DefenseDown: 0.10f), // Acid: corrodes
            new(Dps: new[] { 8, 25, 80 }, DefenseDown: 0.15f, NoRegen: true),            // Radioactive: irradiates
            new(Dps: new[] { 6, 20, 60 }, Slow: 0.15f),                                  // Electricity: electrocutes
            new(Dps: new[] { 4, 12, 40 }, Slow: 0.10f),                                  // Stab: pierces
            new(Dps: new[] { 8, 25, 80 }),                                               // Slash: bleeding
            new(DefenseDown: 0.15f, Confuse: true),                                      // Smash: disorients
            null,                                                                        // Bomb
            new(Dps: new[] { 4, 12, 40 }, DamageDown: 0.10f),                            // Magic: hex
            new(MissChance: 0.20f),                                                      // Dark: makes it miss
            new(Dps: new[] { 10, 30, 100 }),                                             // Holy: smite
            new(Dps: new[] { 10, 30, 100 }),                                             // Unholy: curse
            new(DamageDown: 0.10f),                                                      // Machine: jams
        };

        /// <summary>Particles shown on an enemy hit by the element (the only visual feedback: no icon).</summary>
        public static readonly int[] Dusts =
        {
            DustID.IceTorch,      // Cold
            DustID.Torch,         // Fire
            DustID.Cloud,         // Wind (no lasting status)
            DustID.Water,         // Water
            DustID.Poisoned,      // Poison
            DustID.CursedTorch,   // Acid
            DustID.GreenTorch,    // Radioactive
            DustID.Electric,      // Electricity
            DustID.Blood,         // Stab
            DustID.Blood,         // Slash
            DustID.Stone,         // Smash
            DustID.Smoke,         // Bomb (no lasting status)
            DustID.PinkTorch,     // Magic
            DustID.Shadowflame,   // Dark
            DustID.GoldFlame,     // Holy
            DustID.CrimsonTorch,  // Unholy
            DustID.Iron,          // Machine
        };

        public static string Hex(Element e) => Colors[(int)e].Hex3();
    }
}
