using Terraria;
using Terraria.ModLoader;
using CalamityFandom.Content.Legacy.Projectiles.DraedonsArsenal;
using CalamityFandom.Content.Legacy.Projectiles.Summon;

namespace CalamityFandom.Content.Legacy.Buffs.Summon
{
    /// <summary>Belladonna Spirit.</summary>
    public class LegacyBelladonnaSpiritBuff : SlimeBuff<LegacyBelladonnaSpirit>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/BelladonnaSpiritBuff";
    }

    /// <summary>Calamari.</summary>
    public class LegacyCalamariMinionBuff : SlimeBuff<LegacyCalamariMinion>
    {
    }

    /// <summary>Cinder Blossom.</summary>
    public class LegacyCinderBlossomBuff : SlimeBuff<LegacyCinderBlossom>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/CinderBlossomBuff";
    }

    /// <summary>Cosmic Energy.</summary>
    public class LegacyCosmicEnergySpiralBuff : SlimeBuff<LegacyCosmicEnergySpiral>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/CosmicEnergy";
    }

    /// <summary>Dazzling Stabber.</summary>
    public class LegacyDazzlingStabberBuff : SlimeBuff<LegacyDazzlingStabber>
    {
    }

    /// <summary>Phantom.</summary>
    public class LegacyPhantomGuyBuff : SlimeBuff<LegacyPhantomGuy>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/Phantom";
    }

    /// <summary>Herring.</summary>
    public class LegacyHerringMinionBuff : SlimeBuff<LegacyHerringMinion>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/Herring";
    }

    /// <summary>Tundra Flame Blossom.</summary>
    public class LegacyTundraFlameBlossomBuff : SlimeBuff<LegacyTundraFlameBlossom>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/TundraFlameBlossomsBuff";
    }

    /// <summary>Igneous Blade.</summary>
    public class LegacyIgneousBladeBuff : SlimeBuff<LegacyIgneousBlade>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/IgneousExaltationBuff";
    }

    /// <summary>Plantation.</summary>
    public class LegacyPlantSummonBuff : SlimeBuff<LegacyPlantSummon>
    {
    }

    /// <summary>Saros Possession.</summary>
    public class LegacySarosAuraBuff : SlimeBuff<LegacySarosAura>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/SarosPossessionBuff";
    }

    /// <summary>Sirius.</summary>
    public class LegacySiriusMinionBuff : SlimeBuff<LegacySiriusMinion>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/SiriusBuff";
    }

    /// <summary>Solar Spirit.</summary>
    public class LegacySolarPixieBuff : SlimeBuff<LegacySolarPixie>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/SolarSpirit";
    }

    /// <summary>Concentrated Void.</summary>
    public class LegacyVoidConcentrationAuraBuff : SlimeBuff<LegacyVoidConcentrationAura>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/VoidConcentrationBuff";

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Summon) += 0.05f;
            base.Update(player, ref buffIndex);
        }
    }

    /// <summary>Caustic Dragon.</summary>
    public class LegacyCausticStaffSummonBuff : SlimeBuff<LegacyCausticStaffSummon>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/CausticStaffBuff";
    }

    /// <summary>Snake Eyes.</summary>
    public class LegacySnakeEyesSummonBuff : SlimeBuff<LegacySnakeEyesSummon>
    {
        public override string Texture => "CalamityMod/Buffs/Summon/SnakeEyesBuff";
    }
}
