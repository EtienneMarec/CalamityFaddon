using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Biomes;
using CalamityFandom.Content.NPCs.WallofBronze;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.Snowman
{
    /// <summary>
    /// Wiki : Snowman.txt — PNJ de Godseeker Mode (250 PV, 15 de défense) : après The Wall of Bronze, il apparaît au hasard
    /// dans le Frozen Hell comme un marchand ambulant et ne s'installe dans une maison libre qu'une fois battu au Black Jack.
    /// Se défend à la mitraillette. Boutique payée en Chips (sauf les Chips, 10 or). Black Jack : <see cref="BlackjackUI"/>.
    /// [choix] Feuille d'animation faite de l'image unique du wiki ; apparition 0,05 dans le Frozen Hell tant qu'il n'est pas
    /// battu (il reste ensuite sans maison jusqu'à ce qu'on le batte) ; tirs de 40 dégâts, image de l'Uzi.
    /// </summary>
    [AutoloadHead]
    public class Snowman : ModNPC
    {
        public const string ShopName = "Shop";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 600;
            NPCID.Sets.AttackType[Type] = 1;
            NPCID.Sets.AttackTime[Type] = 20;
            NPCID.Sets.AttackAverageChance[Type] = 10;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 250;
            NPC.HitSound = SoundID.NPCHit11;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Guide;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => WallofBronzeSystem.Downed && SnowmanSystem.Beaten;

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => WallofBronzeSystem.Downed && !SnowmanSystem.Beaten && spawnInfo.Player.InModBiome<FrozenHellBiome>() && !NPC.AnyNPCs(Type) ? 0.05f : 0f;

        public override List<string> SetNPCNameList()
            => new() { "Frosty", "Tinsel Tony", "Ice Creamcone", "Icenberg", "Big S", "Snow \"The Big Chiller\" Mcghee", "Snowton" };

        public static string Line(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.NPCs.Snowman.Dialogue." + key, args);

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            var stats = Main.LocalPlayer.GetModPlayer<BlackjackPlayer>();
            if (!SnowmanSystem.Beaten)
            {
                for (int i = 0; i < 3; i++)
                    chat.Add(Line("Before" + i));
                return chat;
            }
            for (int i = 0; i < 5; i++)
                chat.Add(Line("Any" + i, NPC.GivenName));
            if (NPC.homeless)
                for (int i = 0; i < 3; i++)
                    chat.Add(Line("Homeless" + i), 2.0);
            if (Main.bloodMoon)
                for (int i = 0; i < 2; i++)
                    chat.Add(Line("BloodMoon" + i), 2.0);
            if (BirthdayParty.PartyIsUp)
                for (int i = 0; i < 2; i++)
                    chat.Add(Line("Party" + i), 2.0);
            if (Main.invasionType == InvasionID.SnowLegion)
                for (int i = 0; i < 4; i++)
                    chat.Add(Line("FrostLegion" + i), 5.0);
            string bandit = BanditName();
            if (bandit != null)
            {
                chat.Add(Line("Bandit0", bandit));
                chat.Add(Line("Bandit1", bandit));
                chat.Add(Line("Plush"));
            }
            string tax = NPC.GetFirstNPCNameOrNull(NPCID.TaxCollector);
            if (tax != null)
                chat.Add(Line("TaxCollector", tax));
            if (stats.Losses >= 50)
                chat.Add(Line("Mint"));
            if (stats.Wins >= 50)
                chat.Add(Line("Midas"));
            if (NPC.GivenName == "Snowton" && Main.LocalPlayer.HasItemInAnyInventory(ModContent.ItemType<Items.Accessories.IcicleRing>()))
                chat.Add(Line("IcicleRing"), 10.0);
            return chat;
        }

        private static string BanditName() =>
            ModContent.TryFind<ModNPC>("CalamityMod", "Bandit", out var bandit) ? NPC.GetFirstNPCNameOrNull(bandit.Type) : null;

        public override void SetChatButtons(ref string button, ref string button2)
        {
            if (SnowmanSystem.Beaten)
                button = Language.GetTextValue("LegacyInterface.28");
            button2 = Language.GetTextValue("Mods.CalamityFandom.Blackjack.Title");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton && SnowmanSystem.Beaten)
            {
                shopName = ShopName;
                return;
            }
            if (!firstButton)
                BlackjackUI.Open(NPC.whoAmI);
        }

        public override void AddShops() => new NPCShop(Type, ShopName).Register();

        /// <summary>Boutique (prix en Chips sauf les Chips) ; ce qui n'existe pas encore (Greedy Chest) est sauté.</summary>
        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            var stats = Main.LocalPlayer.GetModPlayer<BlackjackPlayer>();
            int plush = ModContent.ItemType<RaggedyPlush>();
            var stock = new List<(int type, int price, bool chips)>
            {
                (ModContent.ItemType<Chip>(), Item.buyPrice(gold: 10), false),
                (WikiRecipes.ResolveItem("Delicious Meat"), 1, true),
            };
            if (BanditName() != null && !Main.LocalPlayer.HasItemInAnyInventory(plush))
                stock.Add((plush, 10, true));
            if (stats.Losses >= 50)
                stock.Add((ModContent.ItemType<ComplimentaryMint>(), 20, true));
            stock.Add((ItemID.GoldRing, 60, true));
            stock.Add((ItemID.TreasureMagnet, 100, true));
            stock.Add((ItemID.LuckyCoin, 100, true));
            stock.Add((ItemID.DiscountCard, 500, true));
            stock.Add((WikiRecipes.ResolveItem("Greedy Chest"), 1000, true));
            stock.Add((WikiRecipes.ResolveItem("Hailstorm"), 1000, true));
            if (stats.Wins >= 50)
                stock.Add((WikiRecipes.ResolveItem("Midas' Handshake"), 100000, true));
            int slot = 0;
            foreach (var (type, price, chips) in stock)
            {
                if (type <= 0)
                    continue;
                while (slot < items.Length && items[slot] != null && !items[slot].IsAir)
                    slot++;
                if (slot >= items.Length)
                    return;
                var item = new Item(type) { shopCustomPrice = price };
                if (chips)
                    item.shopSpecialCurrency = SnowmanSystem.ChipCurrency;
                items[slot] = item;
            }
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 40;
            knockback = 2f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 6;
            randExtraCooldown = 4;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ProjectileID.Bullet;
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 12f;
            randomOffset = 0.15f;
        }

        public override void DrawTownAttackGun(ref Texture2D item, ref Rectangle itemFrame, ref float scale, ref int horizontalHoldoutOffset)
        {
            Main.GetItemDrawFrame(ItemID.Uzi, out item, out itemFrame);
            scale = 0.9f;
            horizontalHoldoutOffset = -4;
        }
    }

    /// <summary>Le Snowman battu au Black Jack (il peut s'installer) ; monnaie Chip de sa boutique.</summary>
    public class SnowmanSystem : ModSystem
    {
        public static bool Beaten;
        public static int ChipCurrency = -1;

        public override void PostSetupContent()
            => ChipCurrency = CustomCurrencyManager.RegisterCurrency(new CustomCurrencySingleCoin(ModContent.ItemType<Chip>(), 999999L));

        public override void ClearWorld() => Beaten = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Beaten)
                tag["snowmanBeaten"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Beaten = tag.ContainsKey("snowmanBeaten");
        public override void NetSend(BinaryWriter writer) => writer.Write(Beaten);
        public override void NetReceive(BinaryReader reader) => Beaten = reader.ReadBoolean();

        /// <summary>Première défaite du Snowman : le serveur l'apprend par paquet en multijoueur.</summary>
        public static void SetBeaten()
        {
            if (Beaten)
                return;
            Beaten = true;
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
                packet.Write((byte)CalamityFandom.ExtraPacket.SnowmanBeaten);
                packet.Send();
            }
            else if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }
    }

    /// <summary>Parties gagnées et perdues par joueur (débloquent la Complimentary Mint et Midas' Handshake).</summary>
    public class BlackjackPlayer : ModPlayer
    {
        public int Wins, Losses;

        public override void SaveData(TagCompound tag)
        {
            tag["blackjackWins"] = Wins;
            tag["blackjackLosses"] = Losses;
        }

        public override void LoadData(TagCompound tag)
        {
            Wins = tag.GetInt("blackjackWins");
            Losses = tag.GetInt("blackjackLosses");
        }
    }

    /// <summary>Wiki : Chip.txt — monnaie du Black Jack et de la boutique du Snowman (999 par pile).</summary>
    public class Chip : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 100;

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 24;
            Item.maxStack = 999;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>();
            Item.value = 0;
        }
    }

    /// <summary>
    /// Wiki : Raggedy Plush.txt — objet de quête vendu par le Snowman quand le Bandit est là ; à donner au Bandit contre le
    /// Bandits Gift (TODO : objet sans page). [choix] Plus vendu tant que le joueur en a un.
    /// </summary>
    public class RaggedyPlush : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
            Item.questItem = true;
        }
    }

    /// <summary>Wiki : Complimentary Mint.txt — aliment : Somewhat Fulfilled 1 minute (un Well Fed plus faible).</summary>
    public class ComplimentaryMint : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
            ItemID.Sets.IsFood[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.DefaultToFood(18, 14, ModContent.BuffType<SomewhatFulfilled>(), 60 * 60);
            Item.useTime = Item.useAnimation = 17;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(copper: 5);
        }
    }

    /// <summary>[choix] Somewhat Fulfilled : la moitié du Well Fed (+1 défense, +1 % critique, +2,5 % dégâts et vitesse de mêlée,
    /// +0,25 recul des sbires, +10 % vitesse, +2,5 % vitesse de minage).</summary>
    public class SomewhatFulfilled : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.WellFed;

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 1;
            player.GetCritChance(DamageClass.Generic) += 1f;
            player.GetDamage(DamageClass.Generic) += 0.025f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.025f;
            player.GetKnockback(DamageClass.Summon) += 0.25f;
            player.moveSpeed += 0.1f;
            player.pickSpeed -= 0.025f;
        }
    }
}
