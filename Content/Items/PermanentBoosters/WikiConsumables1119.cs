using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

// Batch AC (19/11): permanent Rage and Adrenaline bonuses, wiki potions (wiki recipes).

namespace CalamityFandom.Content.Items.PermanentBoosters
{
    /// <summary>
    /// Wiki: JOOZ.txt — Adrenaline charges 10% faster; in boss fights, hits only remove half
    /// of the Adrenaline they would remove.
    /// </summary>
    public class JOOZ : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 300000;
    }

    /// <summary>Wiki: SAUS.txt — +10% damage, forever.</summary>
    public class SAUS : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Red;
        protected override int SellCopper => 1000000;
    }

    /// <summary>Wiki: Potato Cat.txt — +45% Rage mode damage, forever (rarity "a" → 0).</summary>
    public class PotatoCat : WikiBooster
    {
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 300000;
    }

    /// <summary>
    /// Wiki: YashBrowns.txt — Rage +2 s, Adrenaline mode damage +25%, full Adrenaline damage reduction +7%.
    /// Stamina +250: Stamina Meter (`Common/Stamina/`, 30/11).
    /// </summary>
    public class YashBrowns : WikiBooster
    {
        protected override int Rarity => ItemRarityID.Yellow;
        protected override int SellCopper => 300000;
    }

    /// <summary>Wiki: Adrenaline of the Gods.txt — Adrenaline mode damage +45%, full Adrenaline damage reduction +15%.</summary>
    public class AdrenalineoftheGods : WikiBooster
    {
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 0;
    }

    /// <summary>Wiki: Rage of the Cosmos.txt — mode Rage +3 s.</summary>
    public class RageoftheCosmos : WikiBooster
    {
        protected override int Rarity => ModContent.RarityType<CosmicPurple>();
        protected override int SellCopper => 0;
    }

    /// <summary>Effects of the wiki's Rage and Adrenaline bonuses, added to Calamity's.</summary>
    public class RipperBoosterPlayer : ModPlayer
    {
        private float lastAdrenaline, adrenalineBeforeHit;

        private bool Has(string name) => Player.GetModPlayer<WikiBoosterPlayer>().Used.Contains(name);

        public float ExtraAdrenalineDamage => (Has(nameof(YashBrowns)) ? 0.25f : 0f) + (Has(nameof(AdrenalineoftheGods)) ? 0.45f : 0f)
            + (Has(nameof(Sunwitch)) ? 0.46f : 0f);
        private float ExtraAdrenalineDR => (Has(nameof(YashBrowns)) ? 0.07f : 0f) + (Has(nameof(AdrenalineoftheGods)) ? 0.15f : 0f)
            + (Has(nameof(Sunwitch)) ? 0.151f : 0f);

        public override void PostUpdateEquips()
        {
            var cal = Player.Calamity();
            if (Has(nameof(SAUS)))
                Player.GetDamage<GenericDamageClass>() += 0.1f;
            // Reset by Calamity every frame (ResetEffects), read afterwards (UpdateRippers)
            if (Has(nameof(PotatoCat)))
                cal.RageDamageBoost += 0.45f;
            if (Has(nameof(YashBrowns)))
                cal.RageDuration += 120;
            if (Has(nameof(RageoftheCosmos)))
                cal.RageDuration += 180;
            if (Has(nameof(Sunwitch)))
                cal.RageDuration += 186;
        }

        public override void PostUpdateMiscEffects()
        {
            var cal = Player.Calamity();
            // JOOZ: 10% more charge (Calamity charges Adrenaline just before, in the same hook)
            if (Has(nameof(JOOZ)) && !cal.adrenalineModeActive && cal.adrenaline > lastAdrenaline)
                cal.adrenaline = System.Math.Min(cal.adrenalineMax, cal.adrenaline + (cal.adrenaline - lastAdrenaline) * 0.1f);
            lastAdrenaline = cal.adrenaline;
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            var cal = Player.Calamity();
            adrenalineBeforeHit = cal.adrenaline;
            // Same condition as Calamity's full Adrenaline damage reduction
            float extra = ExtraAdrenalineDR;
            if (extra > 0f && cal.AdrenalineEnabled && !cal.draedonsHeart && cal.adrenaline == cal.adrenalineMax && !cal.adrenalineModeActive
                && cal.TotalEnergyShielding <= 0)
            {
                float dr = cal.GetAdrenalineDR();
                modifiers.IncomingDamageMultiplier *= System.Math.Max(0.05f, 1f - dr - extra) / System.Math.Max(0.05f, 1f - dr);
            }
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            var cal = Player.Calamity();
            if (Has(nameof(JOOZ)) && CalamityPlayer.areThereAnyDamnBosses && cal.adrenaline < adrenalineBeforeHit)
                cal.adrenaline += (adrenalineBeforeHit - cal.adrenaline) / 2f;
            lastAdrenaline = cal.adrenaline;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            var cal = Player.Calamity();
            float extra = ExtraAdrenalineDamage;
            // Fate (Wall of Flesh Taming): Adrenaline no longer gives damage
            if (extra > 0f && cal.adrenalineModeActive && !cal.draedonsHeart && !Player.GetModPlayer<Taming.FatePlayer>().Active)
                modifiers.SourceDamage *= 1f + extra / (1f + cal.GetAdrenalineDamage());
        }
    }
}

namespace CalamityFandom.Content.Items.Potions
{
    /// <summary>Wiki: Active Healing Potion.txt — heals 600 HP; Potion Sickness 40 s.</summary>
    public class ActiveHealingPotion : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 30;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 32;
            Item.useTime = Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.UseSound = SoundID.Item3;
            Item.useTurn = true;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.potion = true;
            Item.healLife = 600;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 20);
        }

        public override bool? UseItem(Player player)
        {
            player.GetModPlayer<ShortSicknessPlayer>().Pending = 40 * 60;
            return null;
        }
    }

    /// <summary>Sets the Potion Sickness duration of a wiki potion (applied by Terraria after use).</summary>
    public class ShortSicknessPlayer : ModPlayer
    {
        public int Pending;

        public override void PostUpdate()
        {
            if (Pending <= 0 || Player.potionDelay <= 0)
                return;
            Player.potionDelay = Pending;
            int i = Player.FindBuffIndex(BuffID.PotionSickness);
            if (i >= 0)
                Player.buffTime[i] = Pending;
            Pending = 0;
        }
    }

    /// <summary>Wiki: Cobalt Skin Potion.txt — Cobalt Skin 8 min: +14 defense.</summary>
    public class CobaltSkinPotion : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            Item.width = 12;
            Item.height = 30;
            Item.useTime = Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.UseSound = SoundID.Item3;
            Item.useTurn = true;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(silver: 20);
            Item.buffType = ModContent.BuffType<Buffs.CobaltSkin>();
            Item.buffTime = 8 * 60 * 60;
        }
    }

    /// <summary>
    /// Wiki: Sugars of Calamity.txt — Calamitous Euphoria 10 min (+30% speed, +50% damage, -30% crit,
    /// -10 defense); at the end: Calamitous Dysphoria 45 min (-10% speed, -20% damage, -20% crit, -40%
    /// mining speed, -10 defense). More than 2 doses in a row (during the Euphoria or the Dysphoria): Calamitous Anxiety
    /// 20 min (+15% speed, +5 defense, -50% damage, -90% crit). Taking more removes the Dysphoria, which comes back
    /// in full at the end of the Euphoria or the Anxiety.
    /// [choix] Crit in points; the Anxiety replaces the Euphoria of the dose that triggers it.
    /// </summary>
    public class SugarsofCalamity : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 20;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.useTime = Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.EatFood;
            Item.UseSound = SoundID.Item2;
            Item.useTurn = true;
            Item.consumable = true;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 50);
        }

        public override bool? UseItem(Player player)
        {
            var mp = player.GetModPlayer<SugarsPlayer>();
            int euphoria = ModContent.BuffType<Buffs.CalamitousEuphoria>(), dysphoria = ModContent.BuffType<Buffs.CalamitousDysphoria>();
            mp.Streak = player.HasBuff(euphoria) || player.HasBuff(dysphoria) ? mp.Streak + 1 : 1;
            player.ClearBuff(dysphoria);
            if (mp.Streak > 2)
            {
                player.ClearBuff(euphoria);
                player.AddBuff(ModContent.BuffType<Buffs.CalamitousAnxiety>(), 20 * 60 * 60);
            }
            else
                player.AddBuff(euphoria, 10 * 60 * 60);
            return true;
        }
    }

    public class SugarsPlayer : ModPlayer
    {
        public int Streak;

        public override void PostUpdateBuffs()
        {
            if (!Player.HasBuff(ModContent.BuffType<Buffs.CalamitousEuphoria>()) && !Player.HasBuff(ModContent.BuffType<Buffs.CalamitousDysphoria>())
                && !Player.HasBuff(ModContent.BuffType<Buffs.CalamitousAnxiety>()))
                Streak = 0;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    public class CobaltSkin : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/CobaltSkin";

        public override void Update(Player player, ref int buffIndex) => player.statDefense += 14;
    }

    /// <summary>Euphoria and Anxiety give the Dysphoria when they end.</summary>
    public abstract class SugarsBuff : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/" + Name;

        protected abstract void Apply(Player player);

        protected virtual bool EndsInDysphoria => true;

        public override void Update(Player player, ref int buffIndex)
        {
            Apply(player);
            if (EndsInDysphoria && player.buffTime[buffIndex] <= 1 && !player.dead)
                player.AddBuff(ModContent.BuffType<CalamitousDysphoria>(), 45 * 60 * 60);
        }
    }

    public class CalamitousEuphoria : SugarsBuff
    {
        protected override void Apply(Player player)
        {
            player.moveSpeed += 0.3f;
            player.GetDamage<GenericDamageClass>() += 0.5f;
            player.GetCritChance<GenericDamageClass>() -= 30;
            player.statDefense -= 10;
        }
    }

    public class CalamitousDysphoria : SugarsBuff
    {
        protected override bool EndsInDysphoria => false;

        public override void SetStaticDefaults() => Main.debuff[Type] = true;

        protected override void Apply(Player player)
        {
            player.moveSpeed -= 0.1f;
            player.GetDamage<GenericDamageClass>() -= 0.2f;
            player.GetCritChance<GenericDamageClass>() -= 20;
            player.pickSpeed += 0.4f;
            player.statDefense -= 10;
        }
    }

    public class CalamitousAnxiety : SugarsBuff
    {
        public override void SetStaticDefaults() => Main.debuff[Type] = true;

        protected override void Apply(Player player)
        {
            player.moveSpeed += 0.15f;
            player.statDefense += 5;
            player.GetDamage<GenericDamageClass>() -= 0.5f;
            player.GetCritChance<GenericDamageClass>() -= 90;
        }
    }
}
