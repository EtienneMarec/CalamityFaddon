using CalamityMod;
using CalamityMod.Cooldowns;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

// "Cooldown" debuffs from the wiki (03/12): Calamity 2.2.2 handles them as cooldowns (Calamity's icons); the
// wiki makes them debuffs. These debuffs mirror Calamity's cooldown (same remaining time), with no other effect:
// Calamity is what blocks the ability. Choices: docs/decisions.md, "Débuffs de recharge".
// Flesh Totem Cooldown: Full Fandom only, where the Flesh Totem halves contact damage again (Common/Legacy/FullFandomAccessories.cs).

namespace CalamityFandom.Content.Buffs.Cooldowns
{
    public abstract class ArmorCooldownBuff : ModBuff
    {
        /// <summary>ID of the mirrored Calamity cooldown.</summary>
        public abstract string CooldownID { get; }

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
            All.Add(this);
        }

        public static readonly System.Collections.Generic.List<ArmorCooldownBuff> All = new();

        public override void Unload() => All.Clear();
    }

    /// <summary>Wiki: Blood Frenzy Cooldown.txt — 30 s after Blood Frenzy (Bloodflare melee, Auric Tesla).</summary>
    public class BloodFrenzyCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => BloodflareFrenzy.ID;
    }

    /// <summary>Wiki: Bloodflare Soul Cooldown.txt — 30 s after Bloodflare Soul (Bloodflare ranged, Auric Tesla).</summary>
    public class BloodflareSoulCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => BloodflareRangedSet.ID;
    }

    /// <summary>Wiki: God Slayer Cooldown.txt — 35 s after the God Slayer dash (Calamity: 45 s, brought down to 35 s).</summary>
    public class GodSlayerCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => GodSlayerDash.ID;
    }

    /// <summary>Wiki: Tarragon Cloak Cooldown.txt — 30 s after Tarragon Cloak (Tarragon melee, Auric Tesla).</summary>
    public class TarragonCloakCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => TarragonCloak.ID;
    }

    /// <summary>Wiki: Tarragon Immunity Cooldown.txt — 25 s after Tarragon Immunity (Tarragon rogue, Auric Tesla).</summary>
    public class TarragonImmunityCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => TarragonImmunity.ID;
    }

    /// <summary>Wiki: Flesh Totem Cooldown.txt — 20 s after a halved contact hit (Flesh Totem, Core of the Blood God).</summary>
    public class FleshTotemCooldown : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
        }
    }

    public class ArmorCooldownPlayer : ModPlayer
    {
        /// <summary>God Slayer dash cooldown: 45 s in Calamity, 35 s on the page.</summary>
        public const int GodSlayerCalamity = 45 * 60, GodSlayerWiki = 35 * 60;

        public override void PostUpdate()
        {
            var cooldowns = Player.Calamity().cooldowns;
            if (cooldowns.TryGetValue(GodSlayerDash.ID, out CooldownInstance dash) && dash.duration == GodSlayerCalamity)
            {
                dash.duration = GodSlayerWiki;
                dash.timeLeft = System.Math.Max(1, dash.timeLeft - (GodSlayerCalamity - GodSlayerWiki));
            }
            foreach (ArmorCooldownBuff cd in ArmorCooldownBuff.All)
            {
                if (cooldowns.TryGetValue(cd.CooldownID, out CooldownInstance inst) && inst.timeLeft > 0)
                    Player.AddBuff(cd.Type, inst.timeLeft, quiet: true);
                else
                    Player.ClearBuff(cd.Type);
            }
        }
    }
}
