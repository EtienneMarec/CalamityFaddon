using System.Collections.Generic;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Deteriorating Lens.txt — 10% damage, 4% crit chance, an aura that inflicts Irradiated on nearby enemies, and
    /// an "AWFUL" screen effect that gets worse as life drops. Dropped by the Acidsighter (25%, 33.33% in Expert, from
    /// WikiData/loot.json). [choix] Aura radius 12 tiles, Irradiated for 2 s refreshed every half second; the screen effect
    /// is a flickering sickly green tint over the world (under the interface), 8% opaque at full life up to 50% near
    /// death, and it stays even when the accessory is hidden (it is the drawback). Placeholder sprite: Terraria's Lens
    /// (no image on the Fandom, `docs/SPRITES.md`).
    /// </summary>
    public class DeterioratingLens : ModItem
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Lens;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 2, silver: 40);
            Item.rare = ItemRarityID.Green;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.10f;
            player.GetCritChance(DamageClass.Generic) += 4f;
            var lens = player.GetModPlayer<DeterioratingLensPlayer>();
            lens.Active = true;
            lens.ShowAura = !hideVisual;
        }
    }

    public class DeterioratingLensPlayer : ModPlayer
    {
        public const float AuraRadius = 12 * 16f;
        public bool Active, ShowAura;

        public override void ResetEffects() => Active = ShowAura = false;

        public override void PostUpdateEquips()
        {
            if (!Active)
                return;
            if (ShowAura && Main.netMode != NetmodeID.Server && Main.rand.NextBool(3))
            {
                Vector2 offset = Main.rand.NextVector2CircularEdge(AuraRadius, AuraRadius);
                Dust d = Dust.NewDustPerfect(Player.Center + offset, DustID.CursedTorch, -offset * 0.004f, 100, default, 1.1f);
                d.noGravity = true;
            }
            // the owner applies the debuff: hits and buffs on NPCs are synced from there
            if (Player.whoAmI != Main.myPlayer || Player.miscCounter % 30 != 0)
                return;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.friendly && !npc.dontTakeDamage && npc.lifeMax > 5 && npc.Distance(Player.Center) < AuraRadius)
                    npc.AddBuff(ModContent.BuffType<Irradiated>(), 120);
            }
        }
    }

    /// <summary>Screen effect of the Deteriorating Lens, drawn over the world and under the interface.</summary>
    public class DeterioratingLensScreen : ModSystem
    {
        public override void Load() => Common.Debug.SelfTest.ExtraChecks.Add(t =>
            t.Expect(Common.WikiData.WikiRecipes.ResolveItem("Deteriorating Lens") == ModContent.ItemType<DeterioratingLens>(),
                "Deteriorating Lens : le butin de l'Acidsighter trouve l'objet"));

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            layers.Insert(0, new LegacyGameInterfaceLayer("CalamityFandom: Deteriorating Lens", () =>
            {
                Player player = Main.LocalPlayer;
                if (player.active && !player.dead && player.GetModPlayer<DeterioratingLensPlayer>().Active)
                {
                    float missing = 1f - Utils.Clamp(player.statLife / (float)player.statLifeMax2, 0f, 1f);
                    float flicker = 0.85f + 0.15f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 9f);
                    float alpha = (0.08f + 0.42f * missing) * flicker;
                    Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                        new Color(90, 140, 20) * alpha);
                }
                return true;
            }, InterfaceScaleType.None));
        }
    }
}
