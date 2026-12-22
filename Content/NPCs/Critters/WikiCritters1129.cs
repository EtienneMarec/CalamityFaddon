using System;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

// Batch BK (29/11): wiki critters and their baits. Biomes not in the game yet (no spawn):
// Frozen Hell (Arctic Lacewing, Snow Fly, Scaly Foot Snail), Aether (Shimmer Skimmer, Aerbunny, Aerwhale, Phyg),
// Sky Abyss (Enchanted Jellyfish, Weaverbug).

namespace CalamityFandom.Content.NPCs.Critters
{
    /// <summary>
    /// Wiki critter: AI of a Terraria critter (copied), still image flipped by direction, catchable if it has an
    /// item. The infobox stats are set by each class.
    /// </summary>
    public abstract class WikiCritter : ModNPC
    {
        /// <summary>Terraria NPC whose AI is reused.</summary>
        protected abstract int Clone { get; }
        protected abstract int Life { get; }
        protected virtual int Defense => 0;
        /// <summary>Item of the caught critter (0: it cannot be caught).</summary>
        protected virtual int CatchItem => 0;
        protected virtual int Money => 0;
        protected virtual float Scale => 1f;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            Main.npcCatchable[Type] = CatchItem > 0;
        }

        public override void SetDefaults()
        {
            NPC.CloneDefaults(Clone);
            AIType = Clone;
            AnimationType = 0;
            NPC.lifeMax = Life;
            NPC.defense = Defense;
            NPC.damage = 0;
            NPC.value = Money;
            NPC.catchItem = CatchItem;
            NPC.scale = Scale;
        }

        public override void FindFrame(int frameHeight) => NPC.frame = new Rectangle(0, 0, TextureAssets.Npc[Type].Width(), TextureAssets.Npc[Type].Height());

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            var fx = NPC.direction > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(tex, NPC.Bottom - screenPos + new Vector2(0f, NPC.gfxOffY + 2f), null, NPC.GetAlpha(drawColor), NPC.rotation,
                new Vector2(tex.Width / 2f, tex.Height), NPC.scale, fx, 0f);
            return false;
        }
    }

    /// <summary>Wiki: Arctic Lacewing.txt — rare butterfly of the Frozen Hell (bait 200).</summary>
    public class ArcticLacewing : WikiCritter
    {
        protected override int Clone => NPCID.Butterfly;
        protected override int Life => 5;
        protected override int CatchItem => ModContent.ItemType<Items.Critters.ArcticLacewingItem>();

        // [choix] Rare in the Frozen Hell (01/12, with the biome)
        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Player.InModBiome<Biomes.FrozenHellBiome>() ? 0.05f : 0f;
    }

    /// <summary>Wiki: Snow Fly.txt — firefly of the Frozen Hell, in swarms during blizzards (bait 90).</summary>
    public class SnowFly : WikiCritter
    {
        protected override int Clone => NPCID.Firefly;
        protected override int Life => 15;
        protected override int Defense => 1;
        protected override int CatchItem => ModContent.ItemType<Items.Critters.SnowFlyItem>();

        // [choix] Frozen Hell, more numerous during rain ("blizzards")
        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Player.InModBiome<Biomes.FrozenHellBiome>() ? (Main.raining ? 0.5f : 0.15f) : 0f;
    }

    /// <summary>Wiki: Scaly Foot Snail.txt — snail of the Frozen Hell, 50 defense (bait 120).</summary>
    public class ScalyFootSnail : WikiCritter
    {
        protected override int Clone => NPCID.Snail;
        protected override int Life => 10;
        protected override int Defense => 50;
        protected override int CatchItem => ModContent.ItemType<Items.Critters.ScalyFootSnailItem>();

        // [choix] Frozen Hell
        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Player.InModBiome<Biomes.FrozenHellBiome>() ? 0.15f : 0f;
    }

    /// <summary>Wiki: Shimmer Skimmer.txt — water strider of the Aether (bait 22).</summary>
    public class ShimmerSkimmer : WikiCritter
    {
        protected override int Clone => NPCID.WaterStrider;
        protected override int Life => 5;
        protected override int CatchItem => ModContent.ItemType<Items.Critters.ShimmerSkimmerItem>();
    }

    /// <summary>
    /// Wiki: Crocodile Herring.txt — Ocean fish after Leviathan and Anahita (bait 20), drops Crocodile Scales.
    /// [choix] Spawn 0.1 in Ocean water.
    /// </summary>
    public class CrocodileHerring : WikiCritter
    {
        protected override int Clone => NPCID.Goldfish;
        protected override int Life => 50;
        protected override int CatchItem => ModContent.ItemType<Items.Critters.CrocodileHerringItem>();

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => spawnInfo.Water && spawnInfo.Player.ZoneBeach && !spawnInfo.Player.Calamity().ZoneSulphur && DownedBossSystem.downedLeviathan ? 0.1f : 0f;
    }

    /// <summary>
    /// Wiki: Minnows Prime.txt — Dungeon fish after the Moon Lord (bait 1, 500 HP), drops Ectoplasm and Phantoplasm.
    /// [choix] Spawn 0.05 in Dungeon water.
    /// </summary>
    public class MinnowsPrime : WikiCritter
    {
        protected override int Clone => NPCID.Goldfish;
        protected override int Life => 500;
        protected override int CatchItem => ModContent.ItemType<Items.Critters.MinnowsPrimeItem>();

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Water && spawnInfo.Player.ZoneDungeon && NPC.downedMoonlord ? 0.05f : 0f;
    }

    /// <summary>Wiki: Aerbunny.txt — Aether bunny, during the day; White String (2.5%), no money.</summary>
    public class Aerbunny : WikiCritter
    {
        protected override int Clone => NPCID.Bunny;
        protected override int Life => 5;
    }

    /// <summary>Wiki: Aerwhale.txt — Aether sky whale, too big to be caught: scenery. [choix] Drifts slowly.</summary>
    public class Aerwhale : WikiCritter
    {
        protected override int Clone => NPCID.Bunny;
        protected override int Life => 100;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.aiStyle = -1;
            AIType = 0;
            NPC.width = 400;
            NPC.height = 120;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
        }

        public override void AI()
        {
            if (NPC.direction == 0)
                NPC.direction = Main.rand.NextBool() ? 1 : -1;
            NPC.velocity = new Vector2(NPC.direction * 1.2f, (float)Math.Sin(NPC.ai[0]++ * 0.02f) * 0.3f);
        }
    }

    /// <summary>
    /// Wiki: Barocrab.txt — rare crab of the Ocean floor, 2000 HP, 2 gold; Baroclaw (50%); it can be caught.
    /// [choix] Spawn 0.005 under Ocean water; the "Delicious Meat" ending is not done.
    /// </summary>
    public class Barocrab : WikiCritter
    {
        protected override int Clone => NPCID.Bunny;
        protected override int Life => 2000;
        protected override int Money => Item.buyPrice(gold: 2);
        protected override int CatchItem => ModContent.ItemType<Items.Critters.BarocrabItem>();
        protected override float Scale => 0.4f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.width = 120;
            NPC.height = 64;
            NPC.knockBackResist = 0.1f;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Water && spawnInfo.Player.ZoneBeach && !spawnInfo.Player.Calamity().ZoneSulphur ? 0.005f : 0f;
    }

    /// <summary>Wiki: Dust Mite.txt — tiny cave creature that flies around dirt; 1 copper. [choix] Spawn 0.05.</summary>
    public class DustMite : WikiCritter
    {
        protected override int Clone => NPCID.Firefly;
        protected override int Life => 10;
        protected override int Money => 1;
        protected override int CatchItem => ModContent.ItemType<Items.Critters.DustMiteItem>();
        protected override float Scale => 2f;

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => !spawnInfo.Water && spawnInfo.Player.ZoneRockLayerHeight && !spawnInfo.Player.ZoneDungeon ? 0.05f : 0f;
    }

    /// <summary>
    /// Wiki: Enchanted Jellyfish.txt — Sky Abyss jellyfish; in Death, its death drops Abyssal Jelly that inflicts Jellified
    /// (-10 defense, 10 s) on its killer. [choix] Jellified = Broken Armor 10 s.
    /// </summary>
    public class EnchantedJellyfish : WikiCritter
    {
        protected override int Clone => NPCID.Firefly;
        protected override int Life => 100;

        // [choix] Lower layer of the Sky Abyss (biome page) (03/12)
        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Player.InModBiome<Biomes.SkyAbyssLowerBiome>() ? 0.2f : 0f;

        public override void OnKill()
        {
            if (!CalamityMod.World.CalamityWorld.death)
                return;
            Player p = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
            p.AddBuff(BuffID.BrokenArmor, 600);
        }
    }

    /// <summary>Wiki: Phyg.txt — rare flying pig of the Aether, flies off when approached; Bacon 1-3, Feather 1-2, 5-10 gold.</summary>
    public class Phyg : WikiCritter
    {
        protected override int Clone => NPCID.Bird;
        protected override int Life => 1000;
        protected override int Money => Item.buyPrice(gold: 7);
    }

    /// <summary>Wiki: Weaverbug.txt — Sky Abyss insect that walks on the islands and flies off when an enemy approaches.</summary>
    public class Weaverbug : WikiCritter
    {
        protected override int Clone => NPCID.Bird;
        protected override int Life => 100;

        // [choix] Upper layer of the Sky Abyss (biome page) (03/12)
        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Player.InModBiome<Biomes.SkyAbyssUpperBiome>() ? 0.1f : 0f;
    }

    public class WikiCritters1129Checks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                t.Expect(ContentSamples.ItemsByType[ModContent.ItemType<Items.Critters.ArcticLacewingItem>()].bait == 200, "Arctic Lacewing : appât 200");
                t.Expect(ContentSamples.NpcsByNetId[ModContent.NPCType<MinnowsPrime>()].catchItem == ModContent.ItemType<Items.Critters.MinnowsPrimeItem>(), "Minnows Prime s'attrape");
                foreach (string n in new[] { "Barocrab" })
                    t.Expect(Common.WikiData.WikiLoot.Added.Any(a => Lang.GetNPCNameValue(a.npc) == n), $"butin du wiki : {n}");
            });
        }
    }
}

namespace CalamityFandom.Content.Items.Critters
{
    /// <summary>Caught critter: can be released, serves as bait if the page gives a power.</summary>
    public abstract class WikiCritterItem : ModItem
    {
        protected abstract int Critter { get; }
        protected virtual int Bait => 0;
        protected abstract int Rarity { get; }
        protected abstract int SellCopper { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 5;

        public override void SetDefaults()
        {
            Item.DefaultToCapturedCritter(Critter);
            Item.bait = Bait;
            Item.useTime = Item.useAnimation = 14;
            Item.rare = Rarity;
            Item.value = SellCopper * 5;
        }
    }

    public class ArcticLacewingItem : WikiCritterItem
    {
        protected override int Critter => ModContent.NPCType<NPCs.Critters.ArcticLacewing>();
        protected override int Bait => 200;
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 150000;
    }

    public class SnowFlyItem : WikiCritterItem
    {
        protected override int Critter => ModContent.NPCType<NPCs.Critters.SnowFly>();
        protected override int Bait => 90;
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 18000;
    }

    public class ScalyFootSnailItem : WikiCritterItem
    {
        protected override int Critter => ModContent.NPCType<NPCs.Critters.ScalyFootSnail>();
        protected override int Bait => 120;
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 45000;
    }

    public class ShimmerSkimmerItem : WikiCritterItem
    {
        protected override int Critter => ModContent.NPCType<NPCs.Critters.ShimmerSkimmer>();
        protected override int Bait => 22;
        protected override int Rarity => ItemRarityID.Expert;
        protected override int SellCopper => 400;
    }

    public class CrocodileHerringItem : WikiCritterItem
    {
        protected override int Critter => ModContent.NPCType<NPCs.Critters.CrocodileHerring>();
        protected override int Bait => 20;
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellCopper => 60000;
    }

    public class MinnowsPrimeItem : WikiCritterItem
    {
        protected override int Critter => ModContent.NPCType<NPCs.Critters.MinnowsPrime>();
        protected override int Bait => 1;
        protected override int Rarity => ItemRarityID.Purple;
        protected override int SellCopper => 100000;
    }

    /// <summary>[choix] Caught Barocrab: no item page; value and rarity from its 2 gold and its loot (Green).</summary>
    public class BarocrabItem : WikiCritterItem
    {
        protected override int Critter => ModContent.NPCType<NPCs.Critters.Barocrab>();
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 20000;
    }

    /// <summary>[choix] Caught Dust Mite: no item page.</summary>
    public class DustMiteItem : WikiCritterItem
    {
        protected override int Critter => ModContent.NPCType<NPCs.Critters.DustMite>();
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 1;
    }
}
