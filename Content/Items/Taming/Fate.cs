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
    /// Wiki : Fate.txt
    /// <summary>
    /// Fate : récompense du Taming du Wall of Flesh (page Taming, sans page à elle). [validé 08/12, idée de l'utilisateur]
    /// Calamity++ seulement (Full Fandom : souvenir sans effet) : la Rage et l'Adrénaline ne donnent plus de dégâts, pour
    /// servir aux autres Taming. Rage : même durée, son bonus de dégâts devient une réduction des dégâts subis, de 35 % à
    /// 60 % (linéaire entre le bonus de base et le bonus le plus fort possible). Adrénaline : son bonus de dégâts devient
    /// autant de vitesse de déplacement et de temps de vol. Sprite de l'utilisateur (13/12, ankh, 40×40).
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

        // Full Fandom : souvenir (règle des récompenses du Taming sans page, 31/10)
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
        /// <summary>Bonus de dégâts de la Rage de base (BalancingConstants.DefaultRageDamageBoost, interne à Calamity) et le
        /// plus fort possible : + Shattered Community niveau 25 (0,25), Potato Cat (0,45), bonus de Shimmer (0,05).</summary>
        public const float BaseRage = 0.35f, MaxRage = 1.10f, BaseDR = 0.35f, MaxDR = 0.60f;

        public bool Active;
        private float lastWingTime;

        public override void ResetEffects() => Active = false;

        /// <summary>Réduction des dégâts de la Rage avec Fate : 35 % au bonus de base, 60 % au plus fort, linéaire.</summary>
        public static float RageDR(float rageDamage) =>
            System.Math.Clamp(BaseDR + (rageDamage - BaseRage) * (MaxDR - BaseDR) / (MaxRage - BaseRage), 0f, 0.95f);

        /// <summary>Bonus de dégâts de l'Adrénaline (Calamity + bonus du wiki), qui devient de la vitesse avec Fate.</summary>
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

        // Temps de vol : pendant l'Adrénaline, les ailes s'usent (1 + bonus) fois moins vite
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

    /// <summary>Retire les bonus de dégâts de la Rage et de l'Adrénaline (CalamityUtils.ApplyRippersToDamage) avec Fate.</summary>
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

    /// <summary>Le Wall of Flesh apprivoisé laisse Fate (page Taming).</summary>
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
