using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Items.Fishing;
using CalamityFandom.Content.Projectiles.Pets;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

// Batch of 30/11 (5): wiki pets and bag fish. Missing sources (TODO): The Starborn Moth (Celestial Clump),
// the Esserwyrm (Cute Scales), the Microbial Cluster (Disgusting Seawater), Exodygen (Suspicious Looking Chicken Nugget),
// The Forbidden Lantern (Shattered Carp: done on 30/11, batch 21).

namespace CalamityFandom.Content.Items.Pets.Lot1130
{
    /// <summary>Wiki: Celestial Clump.txt — an astral creature that follows the player on foot. Wiki recipe.</summary>
    public class CelestialClump : WikiPetItem
    {
        protected override int PetType => ModContent.ProjectileType<AstralCreature>();
        protected override int PetBuff => ModContent.BuffType<AstralCreatureBuff>();
        protected override int Rarity => ModContent.RarityType<PureGreen>();
        protected override int SellCopper => 30000;
    }

    /// <summary>Wiki: Cute Scales.txt — a cuter Esserwyrm that flies around the player.</summary>
    public class CuteScales : WikiPetItem
    {
        protected override int PetType => ModContent.ProjectileType<Essewwywm>();
        protected override int PetBuff => ModContent.BuffType<EssewwywmBuff>();
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 1000000 * 100;
    }

    /// <summary>
    /// Wiki: Disgusting Seawater.txt — a Microbial Cluster (no image: only its dust) that follows the player and
    /// lights them up a little.
    /// </summary>
    public class DisgustingSeawater : WikiPetItem
    {
        protected override int PetType => ModContent.ProjectileType<MicrobialCluster>();
        protected override int PetBuff => ModContent.BuffType<MicrobialClusterBuff>();
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int SellCopper => 2000;
    }

    /// <summary>Wiki: Suspicious Looking Chicken Nugget.txt — Nugget in its bubble, flying around the player.</summary>
    public class SuspiciousLookingChickenNugget : WikiPetItem
    {
        protected override int PetType => ModContent.ProjectileType<Nuggy>();
        protected override int PetBuff => ModContent.BuffType<NuggyBuff>();
        protected override int Rarity => ModContent.RarityType<Turquoise>();
        protected override int SellCopper => 0;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.useTime = Item.useAnimation = 30;
        }
    }

    /// <summary>
    /// Wiki: Violet Heart of Calamity.txt — a Belling that floats behind the player and dashes to them if left behind.
    /// In Supreme Calamitas' bag in Revengeance (wiki loot).
    /// </summary>
    public class VioletHeartofCalamity : WikiPetItem
    {
        protected override int PetType => ModContent.ProjectileType<Belling>();
        protected override int PetBuff => ModContent.BuffType<BellingBuff>();
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 40000;
    }

    public class AstralCreatureBuff : WikiPetBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Pets/Lot1130/AstralCreatureBuff";
        protected override int PetType => ModContent.ProjectileType<AstralCreature>();
    }

    public class EssewwywmBuff : WikiPetBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Pets/Lot1130/EssewwywmBuff";
        protected override int PetType => ModContent.ProjectileType<Essewwywm>();
    }

    public class MicrobialClusterBuff : WikiPetBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Pets/Lot1130/MicrobialClusterBuff";
        protected override int PetType => ModContent.ProjectileType<MicrobialCluster>();

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.vanityPet[Type] = false;
            Main.lightPet[Type] = true;
        }
    }

    public class NuggyBuff : WikiPetBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Pets/Lot1130/NuggyBuff";
        protected override int PetType => ModContent.ProjectileType<Nuggy>();
    }

    public class BellingBuff : WikiPetBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Pets/Lot1130/BellingBuff";
        protected override int PetType => ModContent.ProjectileType<Belling>();
    }

    /// <summary>Wiki: Babilfish.txt — Jungle in Hardmode, 8%; 5 to 10 Essence of Babil.</summary>
    public class Babilfish : WikiFishBag
    {
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int SellCopper => 1000;

        public override void ModifyItemLoot(ItemLoot itemLoot) => AddMaterial(itemLoot, "EssenceOfBabil", 5, 10);

        /// <summary>
        /// Generated material (WikiData/items.json) by its internal name. [technique] No WikiRecipes.ResolveItem here: the loot
        /// is built before the name table exists.
        /// </summary>
        public static void AddMaterial(ItemLoot itemLoot, string internalName, int min, int max)
        {
            if (ModContent.TryFind<ModItem>("CalamityFandom", internalName, out var material))
                itemLoot.Add(ItemDropRule.Common(material.Type, 1, min, max));
        }
    }

    /// <summary>Wiki: Contusion Fish.txt — Desert and Dungeon in Hardmode, 8%; 5 to 10 Essence of Rend.</summary>
    public class ContusionFish : WikiFishBag
    {
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 1000;

        public override void ModifyItemLoot(ItemLoot itemLoot) => Babilfish.AddMaterial(itemLoot, "EssenceOfRend", 5, 10);
    }

    /// <summary>Wiki: Robo Puffer.txt — Ocean in Hardmode; a random mechanical boss summon item. [choix] 8% like the others.</summary>
    public class RoboPuffer : WikiFishBag
    {
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int SellCopper => 3000;

        public override void ModifyItemLoot(ItemLoot itemLoot) =>
            itemLoot.Add(ItemDropRule.OneFromOptions(1, ItemID.MechanicalEye, ItemID.MechanicalWorm, ItemID.MechanicalSkull));
    }

    /// <summary>
    /// Wiki: Shattered Carp.txt — Sunken Sea after The Forbidden Lantern; 2 to 5 Shatterite Ore. [choix] 8% like the
    /// others (only after the boss since 30/11, batch 21).
    /// </summary>
    public class ShatteredCarp : WikiFishBag
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 10000;

        public override void ModifyItemLoot(ItemLoot itemLoot) => Babilfish.AddMaterial(itemLoot, "ShatteriteOre", 2, 5);
    }

    /// <summary>Fishing for this batch's bag fish: 8% of uncommon catches (not crates, nor the quest fish).</summary>
    public class FishBags1130Catch : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (!Main.hardMode || attempt.inLava || attempt.inHoney || attempt.crate || npcSpawn > 0 || itemDrop == attempt.questFish
                || !(attempt.uncommon || attempt.common) || Main.rand.NextFloat() >= 0.08f)
                return;
            if (Player.ZoneJungle)
                itemDrop = ModContent.ItemType<Babilfish>();
            else if (Player.ZoneDesert || Player.ZoneUndergroundDesert || Player.ZoneDungeon)
                itemDrop = ModContent.ItemType<ContusionFish>();
            else if (Player.Calamity().ZoneSunkenSea && global::CalamityFandom.Content.NPCs.ForbiddenLantern.LanternSystem.Downed)
                itemDrop = ModContent.ItemType<ShatteredCarp>();
            else if (Player.ZoneBeach)
                itemDrop = ModContent.ItemType<RoboPuffer>();
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Pets
{
    using global::CalamityFandom.Content.Items.Pets.Lot1130;

    public class AstralCreature : WikiPet
    {
        public override string Texture => "CalamityFandom/Content/Items/Pets/Lot1130/AstralCreature";
        protected override int PetBuff => ModContent.BuffType<AstralCreatureBuff>();
        protected override bool Flying => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.scale = 0.7f;
        }
    }

    public class Essewwywm : WikiPet
    {
        public override string Texture => "CalamityFandom/Content/Items/Pets/Lot1130/Essewwywm";
        protected override int PetBuff => ModContent.BuffType<EssewwywmBuff>();
        protected override bool Flying => true;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.scale = 0.6f;
        }
    }

    public class Nuggy : WikiPet
    {
        public override string Texture => "CalamityFandom/Content/Items/Pets/Lot1130/Nuggy";
        protected override int PetBuff => ModContent.BuffType<NuggyBuff>();
        protected override bool Flying => true;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.scale = 0.7f;
        }
    }

    public class Belling : WikiPet
    {
        public override string Texture => "CalamityFandom/Content/Items/Pets/Lot1130/Belling";
        protected override int PetBuff => ModContent.BuffType<BellingBuff>();
        protected override bool Flying => true;
        protected override bool Dashes => true;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.scale = 0.6f;
        }

        public override void PostAI()
        {
            // "If the player outruns it, it will quickly dash towards the player"
            Player owner = Main.player[Projectile.owner];
            if (Projectile.Distance(owner.Center) > 400f)
                Projectile.velocity = Projectile.DirectionTo(owner.Center) * 20f;
        }
    }

    /// <summary>Microbial Cluster: no image, only a greenish dust and a little light.</summary>
    public class MicrobialCluster : WikiPet
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        protected override int PetBuff => ModContent.BuffType<MicrobialClusterBuff>();
        protected override bool Flying => true;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projPet[Type] = true;
            ProjectileID.Sets.LightPet[Type] = true;
        }

        public override void PostAI()
        {
            Lighting.AddLight(Projectile.Center, 0.25f, 0.4f, 0.2f);
            if (Main.rand.NextBool(2))
            {
                var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GreenMoss, 0f, 0f, 120, default, 0.9f);
                dust.noGravity = true;
                dust.velocity *= 0.3f;
            }
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}
