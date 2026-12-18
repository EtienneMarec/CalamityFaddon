using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Modes;
using CalamityFandom.Content.NPCs.Lot1203Town;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.BigCheese
{
    /// <summary>
    /// Wiki: The Big Cheese.txt — Godseeker Mode vendor NPC (500,000 HP, 60 defense, 20% knockback) made of cheese:
    /// moves into a free house when a player has at least 5 Deep Brie in their inventory; defends himself with Cheese
    /// Cutters. Shop: Cheese 5 gold, Deep Brie 3 gold (in the Abyss), Gouda Job 40 gold (after the Boss Rush). Names and
    /// quotes from the page (depending on the Party Girl, the night after Astrum Aureus, rain, thunderstorm, wind, Blood Moon,
    /// party, graveyard). Sounds: Item_2 on hit and death, Item_1 for the attack.
    /// [choix] Sword swings of 80 damage (Cutlass image: no image of the Cheese Cutters); two quotes left out
    /// (rudeness, parody of a real brand); no Culturing (minigame with no page: Emmental Alloy, Charcoal Cheddar and
    /// Blue Cheese are not sold). Animation sheet made from the wiki's single image (docs/SPRITES.md).
    /// Deep Brie belongs to Calamity++ (item cited with no page): in Full Fandom, he never comes (docs/OBJETS_CITES.md).
    /// </summary>
    [AutoloadHead]
    public class TheBigCheese : WikiVendor
    {
        public const int BrieNeeded = 5;

        protected override string FixedName => "Max";

        public override List<string> SetNPCNameList()
            => new() { "Max", "Alfa", "Zech", "Wallace", "Colby", "James", "Jack", "Gromit", "Jeff", "dave." };

        protected override (string name, int price, Func<bool> cond)[] Stock => new (string, int, Func<bool>)[]
        {
            ("Cheese", Item.buyPrice(gold: 5), null),
            ("Deep Brie", Item.buyPrice(gold: 3), () => Main.LocalPlayer.Calamity().ZoneAbyss),
            ("Gouda Job", Item.buyPrice(gold: 40), () => DownedBossSystem.downedBossRush),
        };

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            // Melee (the Cheese Cutters)
            NPCID.Sets.AttackType[Type] = 3;
            NPCID.Sets.AttackTime[Type] = 12;
            NPCID.Sets.AttackAverageChance[Type] = 10;
            NPCID.Sets.DangerDetectRange[Type] = 80;
            NPCID.Sets.HatOffsetY[Type] = 0;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 60;
            NPC.lifeMax = 500000;
            NPC.HitSound = SoundID.Item2;
            NPC.DeathSound = SoundID.Item2;
            NPC.knockBackResist = 0.2f;
            AnimationType = NPCID.Guide;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            if (!ModContent.TryFind("CalamityFandom/DeepBrie", out ModItem brie))
                return false;
            foreach (Player p in Main.ActivePlayers)
                if (p.CountItem(brie.Type, BrieNeeded) >= BrieNeeded)
                    return true;
            return false;
        }

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            for (int i = 0; i < 7; i++)
                chat.Add(Line("Any" + i));
            string partyGirl = NPC.GetFirstNPCNameOrNull(NPCID.PartyGirl);
            if (partyGirl != null)
                chat.Add(string.Format(Line("PartyGirl"), partyGirl), 1.5);
            if (!Main.dayTime && DownedBossSystem.downedAstrumAureus)
            {
                chat.Add(Line("Night0"), 1.5);
                chat.Add(Line("Night1"), 1.5);
            }
            if (Main.IsItStorming)
            {
                chat.Add(Line("Storm0"), 2.0);
                chat.Add(Line("Storm1"), 2.0);
            }
            else if (Main.raining)
            {
                chat.Add(Line("Rain0"), 2.0);
                chat.Add(Line("Rain1"), 2.0);
            }
            if (Main.IsItAHappyWindyDay)
            {
                chat.Add(Line("Windy0"), 2.0);
                chat.Add(Line("Windy1"), 2.0);
            }
            if (Main.bloodMoon)
                for (int i = 0; i < 5; i++)
                    chat.Add(Line("BloodMoon" + i), 2.0);
            if (Terraria.GameContent.Events.BirthdayParty.PartyIsUp)
            {
                chat.Add(Line("Party0"), 2.0);
                chat.Add(Line("Party1"), 2.0);
            }
            if (Main.LocalPlayer.ZoneGraveyard)
            {
                chat.Add(Line("Graveyard0"), 2.0);
                chat.Add(Line("Graveyard1"), 2.0);
            }
            return chat;
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 80;
            knockback = 6f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 20;
            randExtraCooldown = 10;
        }

        public override void TownNPCAttackSwing(ref int itemWidth, ref int itemHeight)
        {
            itemWidth = itemHeight = 40;
        }

        public override void DrawTownAttackSwing(ref Texture2D item, ref Rectangle itemFrame, ref int itemSize, ref float scale, ref Vector2 offset)
        {
            Main.instance.LoadItem(ItemID.Cutlass);
            item = TextureAssets.Item[ItemID.Cutlass].Value;
            itemFrame = item.Frame();
            itemSize = 40;
            scale = 1f;
            if (NPC.ai[1] == NPCID.Sets.AttackTime[Type] - 1)
                SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 30 : 5); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.YellowStarDust, hit.HitDirection * 2f, -1.5f, 0, new Color(245, 187, 93));
        }
    }

    /// <summary>
    /// Wiki: Deep Brie.txt — page written for the mod (cited by the Cheese and The Big Cheese pages, no page on the Fandom):
    /// Calamity++ only. A Cheese thrown into the deepest layer of the Abyss becomes Deep Brie (same count);
    /// having 5 on you brings The Big Cheese, who then sells it (3 gold, in the Abyss).
    /// [choix] Plain material (no buff), rarity and price of the Cheese; Cheese image tinted blue (no image on the
    /// wiki); "deepest layer" = item in water with at least 20 Voidstone blocks within 10 blocks.
    /// </summary>
    public class DeepBrie : ModItem, ICalamityPlusOnly
    {
        public override string Texture => "CalamityFandom/Assets/WikiItems/Cheese";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 32;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 30);
            Item.color = new Color(150, 190, 255);
        }
    }

    /// <summary>Cheese thrown into layer 4 of the Abyss → Deep Brie (Calamity++ only, see <see cref="DeepBrie"/>).</summary>
    public class DeepBrieTransform : GlobalItem
    {
        public override void Update(Item item, ref float gravity, ref float maxFallSpeed)
        {
            if (FandomMode.IsFull || !item.wet || Main.netMode == NetmodeID.MultiplayerClient || (Main.GameUpdateCount + item.whoAmI) % 30 != 0)
                return;
            if (!ModContent.TryFind("CalamityFandom/Cheese", out ModItem cheese) || item.type != cheese.Type)
                return;
            if (!InAbyssLayer4(item.Center))
                return;
            int stack = item.stack;
            item.SetDefaults(ModContent.ItemType<DeepBrie>());
            item.stack = stack;
            for (int i = 0; i < 12; i++)
                Dust.NewDust(item.position, item.width, item.height, DustID.BlueTorch, 0f, -1f);
            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.4f }, item.Center);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncItem, number: item.whoAmI);
        }

        public static bool InAbyssLayer4(Vector2 worldPos)
        {
            int voidstone = ModContent.TileType<CalamityMod.Tiles.Abyss.Voidstone>();
            Point c = worldPos.ToTileCoordinates();
            int count = 0;
            for (int x = c.X - 10; x <= c.X + 10; x++)
                for (int y = c.Y - 10; y <= c.Y + 10; y++)
                    if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == voidstone && ++count >= 20)
                        return true;
            return false;
        }
    }

    /// <summary>
    /// Wiki: Gouda Job.txt — sold by The Big Cheese (40 gold, after the Boss Rush). The page has no infobox: only the
    /// sentence "it's a job that's a gouda job...", used as the tooltip.
    /// [choix] Item with no effect (nothing describes one), stackable, purple rarity (after the Boss Rush).
    /// </summary>
    public class GoudaJob : ModItem
    {
        public override string Texture => "CalamityFandom/Content/NPCs/BigCheese/GoudaJob";

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 24;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 8);
        }
    }
}
