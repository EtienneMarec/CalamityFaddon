using CalamityMod;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.Ores;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

// Bag fish invented by the wiki (19/11): fished in a zone, opened with a right click. Values from the pages.

namespace CalamityFandom.Content.Items.Fishing
{
    public abstract class WikiFishBag : ModItem
    {
        protected abstract int Rarity { get; }
        protected abstract int SellCopper { get; }

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 10;
            ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.maxStack = 9999;
            Item.consumable = true;
            Item.width = Item.height = 40;
            Item.rare = Rarity;
            Item.value = SellCopper * 5;
        }

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup) =>
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.GoodieBags;

        public override bool CanRightClick() => true;
    }

    /// <summary>Wiki: Front Gar.txt — Sulphurous Sea after Polterghast, 10%; 5 to 15 Reaper Teeth.</summary>
    public class FrontGar : WikiFishBag
    {
        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.PureGreen>();
        protected override int SellCopper => 50000;

        public override void ModifyItemLoot(ItemLoot itemLoot) => itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<ReaperTooth>(), 1, 5, 15));
    }

    /// <summary>Wiki: Rear Gar.txt — Jungle after Providence, 10%; 5 to 15 Tarragon Ore (Uelibloom Ore).</summary>
    public class RearGar : WikiFishBag
    {
        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.Turquoise>();
        protected override int SellCopper => 10000;

        public override void ModifyItemLoot(ItemLoot itemLoot) => itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<UelibloomOre>(), 1, 5, 15));
    }

    /// <summary>Wiki: Side Gar.txt — Planetoids and sky islands after the Moon Lord, 10%; 5 to 15 Galactica Singularities.</summary>
    public class SideGar : WikiFishBag
    {
        protected override int Rarity => ItemRarityID.Red;
        protected override int SellCopper => 10000;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            if (ModContent.TryFind<ModItem>("CalamityFandom", "GalacticaSingularity", out var singularity))
                itemLoot.Add(ItemDropRule.Common(singularity.Type, 1, 5, 15));
        }
    }

    /// <summary>
    /// Wiki: Flahr.txt — Brimstone Crag water after Calamitas and Plantera, during a Blood Moon or an eclipse, 10%;
    /// 1 to 5 Flah and 5 to 15 Flah Seeds.
    /// </summary>
    public class Flahr : WikiFishBag
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 50000;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            if (ModContent.TryFind<ModItem>("CalamityFandom", "Flah", out var flah))
                itemLoot.Add(ItemDropRule.Common(flah.Type, 1, 1, 5));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<global::CalamityFandom.Content.Tiles.Flah.FlahSeeds>(), 1, 5, 15));
        }
    }

    /// <summary>Wiki: Tar Gar.txt — often fished in the Corruption or the Crimson at night; right click: starts a Slime Rain.</summary>
    public class TarGar : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 3;

        public override void SetDefaults()
        {
            Item.maxStack = 9999;
            Item.consumable = true;
            Item.width = 46;
            Item.height = 42;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = 0;
        }

        public override bool CanRightClick() => !Main.slimeRain;

        public override void RightClick(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                // The server starts the rain
                var p = ModContent.GetInstance<CalamityFandom>().GetPacket();
                p.Write((byte)CalamityFandom.ExtraPacket.SlimeRain);
                p.Send();
                return;
            }
            // Rain kept for Goozma (Content/NPCs/Goozma)
            global::CalamityFandom.Content.NPCs.Goozma.GoozmaSystem.StartTarGarRain();
        }
    }

    /// <summary>Bag fish fishing (pages): 10% of uncommon catches in their zone; Tar Gar common (1 in 4).</summary>
    public class WikiFishCatch : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            var cal = Player.Calamity();
            // Charm Gar.txt: mini boss "summoned by fishing during a Blood Moon" after Providence; [choix] 1 rare catch in 6
            int gar = ModContent.Find<ModNPC>("CalamityFandom/CharmGar").Type;
            if (Main.bloodMoon && DownedBossSystem.downedProvidence && attempt.rare && !attempt.inLava && !attempt.inHoney && npcSpawn <= 0
                && Main.rand.NextBool(6) && !NPC.AnyNPCs(gar))
            {
                npcSpawn = gar;
                itemDrop = 0;
                return;
            }
            // Brimstone Fish.txt: in the lava of the Brimstone Crag, 40%, -10% with a Crate Potion, +10% before
            // Providence, +11% before Hardmode; crates and quest fish keep their turn
            if (attempt.inLava && cal.ZoneCalamity && !attempt.crate && npcSpawn <= 0 && itemDrop != attempt.questFish)
            {
                if (Common.Legacy.WolfRamPlayer.CatchesChaoticFish(Player))
                {
                    itemDrop = ModContent.ItemType<CalamityMod.Items.Fishing.BrimstoneCragCatches.Havocfish>();
                    return;
                }
                int percent = 40 - (Player.cratePotion ? 10 : 0) + (DownedBossSystem.downedProvidence ? 0 : 10) + (Main.hardMode ? 0 : 11);
                if (Main.rand.Next(100) < percent)
                    itemDrop = ModContent.Find<ModItem>("CalamityFandom/BrimstoneFish").Type;
                return;
            }
            if (attempt.inLava || attempt.inHoney || attempt.crate || npcSpawn > 0 || itemDrop == attempt.questFish)
                return;
            // Coralskin Foolfish.txt and Scarred Angelfish.txt (Hardmode): Sunken Sea; the pages give no rate
            if (cal.ZoneSunkenSea && attempt.uncommon && Main.rand.NextBool(3))
            {
                itemDrop = Main.hardMode && Main.rand.NextBool() ? ModContent.Find<ModItem>("CalamityFandom/ScarredAngelfish").Type
                    : ModContent.Find<ModItem>("CalamityMod/CoralskinFoolfish").Type;
                return;
            }
            if (attempt.common && !Main.dayTime && (Player.ZoneCorrupt || Player.ZoneCrimson) && Main.rand.NextBool(4))
            {
                itemDrop = ModContent.ItemType<TarGar>();
                return;
            }
            if (!attempt.uncommon || !Main.rand.NextBool(10))
                return;
            if (cal.ZoneSulphur && DownedBossSystem.downedPolterghast)
                itemDrop = ModContent.ItemType<FrontGar>();
            else if (Player.ZoneJungle && DownedBossSystem.downedProvidence)
                itemDrop = ModContent.ItemType<RearGar>();
            else if (Player.ZoneSkyHeight && NPC.downedMoonlord)
                itemDrop = ModContent.ItemType<SideGar>();
            else if (cal.ZoneCalamity && DownedBossSystem.downedCalamitasClone && NPC.downedPlantBoss && (Main.bloodMoon || Main.eclipse))
                itemDrop = ModContent.ItemType<Flahr>();
        }
    }
}
