using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.CalPlayer.Dashes;
using CalamityMod.Items.Accessories;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1203
{
    /// <summary>
    /// Wiki: Supreme Barrier.txt — Shadowspec covering: 30 defense (infobox), Asgardian Aegis "cosmic inferno" dash
    /// (God Slayer Inferno 5 s), immunity to knockback, fire blocks and the infobox's 32 debuffs, falling stars and
    /// extended invincibility when hit, 15% of allies' damage absorbed above 25% life, shell
    /// below 50% life, long invincibility after a hit of more than 200. Rarity 14, 40 gold. "A mudilaginous curse
    /// prevents you from using this item...."
    /// [validé 03/12] Full Fandom: the page's curse, it can never be equipped (and the page gives no
    /// recipe). Calamity++: can only be equipped when the game clock shows 13:12, then it stays equipped; recipe.
    /// [choix] Recipe (Calamity++): Asgardian Aegis + Rampart of Deities + 5 Shadowspec Bar at the Draedon's Forge (like the
    /// other Shadowspec accessories; the effects are those of these two items). Dash, stars, shell and paladin
    /// shield: Calamity effects (Asgardian Aegis, Rampart of Deities); hit of more than 200: 2 s of invincibility.
    /// </summary>
    public class SupremeBarrier : ModItem
    {
        private static readonly int[] VanillaImmunities =
        {
            BuffID.OnFire, BuffID.OnFire3, BuffID.Chilled, BuffID.Frozen, BuffID.Frostburn, BuffID.Frostburn2, BuffID.Weak,
            BuffID.BrokenArmor, BuffID.Bleeding, BuffID.Poisoned, BuffID.Venom, BuffID.Slow, BuffID.Confused, BuffID.Silenced,
            BuffID.Cursed, BuffID.Darkness, BuffID.Webbed, BuffID.WindPushed, BuffID.Stoned, BuffID.Blackout, BuffID.CursedInferno,
            BuffID.ShadowFlame, BuffID.Daybreak, BuffID.Burning,
        };

        private static readonly string[] CalamityImmunities =
        {
            "SulphuricPoisoning", "ArmorCrunch", "BrainRot", "BurningBlood", "BrimstoneFlames", "Nightwither", "HolyFlames", "GodSlayerInferno",
        };

        /// <summary>Does the game clock show 13:12? (one game minute = one real second)</summary>
        public static bool ClockAt1312()
        {
            double hours = (Main.dayTime ? 4.5 : 19.5) + Main.time / 3600.0;
            int minutes = (int)(hours * 60.0) % (24 * 60);
            return minutes == 13 * 60 + 12;
        }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 62;
            Item.height = 72;
            Item.accessory = true;
            Item.defense = 30;
            Item.rare = ModContent.RarityType<CosmicPurple>();
            Item.value = Item.sellPrice(gold: 40);
        }

        public override bool CanEquipAccessory(Player player, int slot, bool modded) => !FandomMode.IsFull && ClockAt1312();

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!FandomMode.IsFull)
                tooltips.Add(new TooltipLine(Mod, "Curse1312", Language.GetTextValue("Mods.CalamityFandom.SupremeBarrier.Clock"))
                    { OverrideColor = ClockAt1312() ? Color.LimeGreen : new Color(150, 120, 90) });
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Full Fandom: cursed, no effect even if it was already equipped
            if (FandomMode.IsFull)
                return;
            var cal = player.Calamity();
            cal.DashID = AsgardianAegisDash.ID;
            player.dashType = 0;
            player.noKnockback = true;
            player.fireWalk = true;
            player.longInvince = true;
            cal.dAmulet = true;
            cal.rampartOfDeities = true;
            foreach (int buff in VanillaImmunities)
                player.buffImmune[buff] = true;
            foreach (string name in CalamityImmunities)
                if (ModContent.TryFind("CalamityMod", name, out ModBuff buff))
                    player.buffImmune[buff.Type] = true;
            player.GetModPlayer<SupremeBarrierPlayer>().Equipped = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AsgardianAegis>()
                .AddIngredient<RampartofDeities>()
                .AddIngredient<ShadowspecBar>(5)
                .AddTile<DraedonsForge>()
                .AddCondition(new Condition(Language.GetText("Mods.CalamityFandom.Conditions.CalamityPlus"), () => !FandomMode.IsFull))
                .Register();
        }
    }

    /// <summary>Supreme Barrier: long invincibility after a hit of more than 200.</summary>
    public class SupremeBarrierPlayer : ModPlayer
    {
        public bool Equipped;

        public override void ResetEffects() => Equipped = false;

        public override void PostHurt(Player.HurtInfo info)
        {
            if (Equipped && info.Damage > 200)
                Player.immuneTime = Math.Max(Player.immuneTime, 120);
        }
    }
}
