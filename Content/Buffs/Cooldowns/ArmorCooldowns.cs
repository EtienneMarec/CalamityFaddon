using CalamityMod;
using CalamityMod.Cooldowns;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

// Débuffs « Cooldown » du wiki (03/12) : Calamity 2.2.2 les gère comme des temps de recharge (icônes de Calamity) ; le
// wiki en fait des débuffs. Ces débuffs reflètent le temps de recharge de Calamity (même durée restante), sans autre effet :
// c'est Calamity qui bloque la capacité. Choix : docs/decisions.md, « Débuffs de recharge ».
// Flesh Totem Cooldown : le Flesh Totem de Calamity 2.2.2 n'a plus de capacité de réduction des dégâts, pas de débuff.

namespace CalamityFandom.Content.Buffs.Cooldowns
{
    public abstract class ArmorCooldownBuff : ModBuff
    {
        /// <summary>Identifiant du temps de recharge de Calamity reflété.</summary>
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

    /// <summary>Wiki : Blood Frenzy Cooldown.txt — 30 s après Blood Frenzy (Bloodflare mêlée, Auric Tesla).</summary>
    public class BloodFrenzyCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => BloodflareFrenzy.ID;
    }

    /// <summary>Wiki : Bloodflare Soul Cooldown.txt — 30 s après Bloodflare Soul (Bloodflare distance, Auric Tesla).</summary>
    public class BloodflareSoulCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => BloodflareRangedSet.ID;
    }

    /// <summary>Wiki : God Slayer Cooldown.txt — 35 s après la ruée de God Slayer (Calamity : 45 s, ramené à 35 s).</summary>
    public class GodSlayerCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => GodSlayerDash.ID;
    }

    /// <summary>Wiki : Tarragon Cloak Cooldown.txt — 30 s après Tarragon Cloak (Tarragon mêlée, Auric Tesla).</summary>
    public class TarragonCloakCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => TarragonCloak.ID;
    }

    /// <summary>Wiki : Tarragon Immunity Cooldown.txt — 25 s après Tarragon Immunity (Tarragon voleur, Auric Tesla).</summary>
    public class TarragonImmunityCooldown : ArmorCooldownBuff
    {
        public override string CooldownID => TarragonImmunity.ID;
    }

    public class ArmorCooldownPlayer : ModPlayer
    {
        /// <summary>Recharge de la ruée de God Slayer : 45 s dans Calamity, 35 s sur la page.</summary>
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
