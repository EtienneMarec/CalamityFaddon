using System.Collections.Generic;
using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Items.PermanentBoosters;
using CalamityFandom.Content.NPCs.Inventors;
using CalamityMod;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Taming
{
    /// Wiki: Fate.txt
    /// <summary>
    /// Fate: reward of the Wall of Flesh Taming (Taming page, no page of its own). [validé 08/12, the user's idea]
    /// Calamity++ only (Full Fandom: keepsake with no effect): Rage and Adrenaline no longer give damage, so they
    /// serve the other Tamings. Rage: same duration, its damage bonus becomes damage reduction, from 35% to
    /// 60% (linear between the base bonus and the strongest possible bonus). Adrenaline: its damage bonus becomes
    /// as much movement speed and flight time. The user's sprite (13/12, ankh, 40×40).
    /// </summary>
    public class Fate : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 40;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!FandomMode.IsFull)
                player.GetModPlayer<FatePlayer>().Active = true;
        }

        // Full Fandom: keepsake (rule for Taming rewards without a page, 31/10)
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!FandomMode.IsFull)
                return;
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            tooltips.Add(new TooltipLine(Mod, "Souvenir", Language.GetTextValue("Mods.CalamityFandom.Items.Fate.Souvenir")));
        }
    }

    public class FatePlayer : ModPlayer
    {
        /// <summary>Base Rage damage bonus (BalancingConstants.DefaultRageDamageBoost, internal to Calamity) and the
        /// strongest possible: + Shattered Community level 25 (0.25), Potato Cat (0.45), Shimmer bonus (0.05).</summary>
        public const float BaseRage = 0.35f, MaxRage = 1.10f, BaseDR = 0.35f, MaxDR = 0.60f;

        public bool Active;
        private float lastWingTime;

        public override void ResetEffects() => Active = false;

        /// <summary>Rage damage reduction with Fate: 35% at the base bonus, 60% at the strongest, linear.</summary>
        public static float RageDR(float rageDamage) =>
            System.Math.Clamp(BaseDR + (rageDamage - BaseRage) * (MaxDR - BaseDR) / (MaxRage - BaseRage), 0f, 0.95f);

        /// <summary>Adrenaline damage bonus (Calamity + wiki bonuses), which becomes speed with Fate.</summary>
        private float AdrenalineBonus(CalamityPlayer cal) =>
            cal.GetAdrenalineDamage() + Player.GetModPlayer<RipperBoosterPlayer>().ExtraAdrenalineDamage;

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            var cal = Player.Calamity();
            if (Active && cal.rageModeActive)
                modifiers.IncomingDamageMultiplier *= 1f - RageDR(cal.RageDamageBoost);
        }

        public override void PostUpdateRunSpeeds()
        {
            var cal = Player.Calamity();
            if (!Active || !cal.adrenalineModeActive)
                return;
            float mult = 1f + AdrenalineBonus(cal);
            Player.maxRunSpeed *= mult;
            Player.accRunSpeed *= mult;
            Player.runAcceleration *= mult;
        }

        // Flight time: during Adrenaline, wings wear out (1 + bonus) times slower
        public override void PostUpdate()
        {
            var cal = Player.Calamity();
            if (Active && cal.adrenalineModeActive && Player.wingTime < lastWingTime)
            {
                float bonus = AdrenalineBonus(cal);
                Player.wingTime += (lastWingTime - Player.wingTime) * bonus / (1f + bonus);
            }
            lastWingTime = Player.wingTime;
        }
    }

    /// <summary>Removes the Rage and Adrenaline damage bonuses (CalamityUtils.ApplyRippersToDamage) with Fate.</summary>
    public class FateRippers : ModSystem
    {
        private delegate void OrigApply(CalamityPlayer mp, bool trueMelee, ref float damageMult);
        private delegate void HookApply(OrigApply orig, CalamityPlayer mp, bool trueMelee, ref float damageMult);

        public override void Load() =>
            MonoModHooks.Add(typeof(CalamityUtils).GetMethod(nameof(CalamityUtils.ApplyRippersToDamage), BindingFlags.Public | BindingFlags.Static),
                (HookApply)SkipWithFate);

        private static void SkipWithFate(OrigApply orig, CalamityPlayer mp, bool trueMelee, ref float damageMult)
        {
            if (mp.Player.GetModPlayer<FatePlayer>().Active)
                return;
            orig(mp, trueMelee, ref damageMult);
        }
    }

    /// <summary>The tamed Wall of Flesh leaves Fate (Taming page).</summary>
    public class FateDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.WallofFlesh;

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            var tamed = new LeadingConditionRule(new TamedCondition());
            tamed.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Fate>()));
            npcLoot.Add(tamed);
        }
    }
}
