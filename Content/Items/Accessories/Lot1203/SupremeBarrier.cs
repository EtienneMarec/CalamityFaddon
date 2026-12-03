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
    /// Wiki : Supreme Barrier.txt — covering Shadowspec : 30 défense (infobox), dash « cosmic inferno » de l'Asgardian Aegis
    /// (God Slayer Inferno 5 s), immunité au recul, aux blocs de feu et aux 32 debuffs de l'infobox, étoiles qui tombent et
    /// invincibilité prolongée quand on est touché, 15 % des dégâts des alliés absorbés au-dessus de 25 % de vie, carapace
    /// sous 50 % de vie, longue invincibilité après un coup de plus de 200. Rareté 14, 40 or. « A mudilaginous curse
    /// prevents you from using this item.... »
    /// [validé 03/12] Full Fandom : la malédiction de la page, on ne peut jamais l'équiper (et la page ne donne pas de
    /// recette). Calamity++ : équipable seulement quand l'horloge du jeu affiche 13:12, puis il reste équipé ; recette.
    /// [choix] Recette (Calamity++) : Asgardian Aegis + Rampart of Deities + 5 Shadowspec Bar au Draedon's Forge (comme les
    /// autres accessoires Shadowspec ; les effets sont ceux de ces deux objets). Dash, étoiles, carapace et bouclier de
    /// paladin : effets de Calamity (Asgardian Aegis, Rampart of Deities) ; coup de plus de 200 : 2 s d'invincibilité.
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

        /// <summary>L'horloge du jeu affiche-t-elle 13:12 ? (une minute du jeu = une seconde réelle)</summary>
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
            // Full Fandom : maudit, sans effet même s'il était déjà équipé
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

    /// <summary>Supreme Barrier : longue invincibilité après un coup de plus de 200.</summary>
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
