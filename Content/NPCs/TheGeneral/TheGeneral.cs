using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.Stamina;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Items.Weapons.Lot1130;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.TheGeneral
{
    /// <summary>
    /// Wiki : The General.txt — PNJ vendeur de Hardmode (30 000 PV, 25 de défense, insensible au recul). Arrive dans une
    /// maison libre si c'est décembre, janvier ou février, si Astrum Deus a été vaincu dans la neige, ou si The General
    /// (mini-boss) a été vaincu (TODO : le mini-boss n'existe pas). Se défend avec le Halberd of the Holidays. Parler avec
    /// lui en Revengeance remplit la Stamina (quand elle est active).
    /// [choix] Feuille d'animation faite à partir de l'unique image du wiki (docs/SPRITES.md) ; coups de 100 dégâts ; Astrum
    /// Deus « vaincu dans la neige » = sa tête meurt alors que sa cible est dans la neige. 22 Bullet Theory (Fluorescent
    /// Vodka) : TODO avec l'événement. Les répliques de « Nishikiyama » ne sont pas reprises (ce nom n'est pas dans la liste).
    /// </summary>
    [AutoloadHead]
    public class TheGeneral : ModNPC
    {
        public const string ShopName = "Shop";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 700;
            NPCID.Sets.AttackType[Type] = 3;
            NPCID.Sets.AttackTime[Type] = 12;
            NPCID.Sets.AttackAverageChance[Type] = 10;
            NPCID.Sets.HatOffsetY[Type] = 4;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 25;
            NPC.lifeMax = 30000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            AnimationType = NPCID.Guide;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs)
            => Main.hardMode && (DateTime.Now.Month is 12 or 1 or 2 || GeneralSystem.DeusInSnow);

        public override List<string> SetNPCNameList()
            => new() { "Cheng", "Daniel", "Daxia", "Libra", "Scorpio", "Cancer", "Sagittarius", "Aquarius", "Capricorn", "Taurus", "Leo", "Gemini" };

        private static string Line(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.NPCs.TheGeneral.Dialogue." + key, args);

        public override string GetChat()
        {
            var sp = StaminaPlayer.Get(Main.LocalPlayer);
            if (sp.Active)
                sp.Stamina = sp.Max;

            var chat = new WeightedRandom<string>();
            for (int i = 0; i < 5; i++)
                chat.Add(Line("Any" + i));
            string name = NPC.GivenName;
            string group = name switch
            {
                "Daxia" or "Daniel" or "Cheng" or "Libra" => "Daxia",
                "Scorpio" or "Cancer" or "Sagittarius" or "Aquarius" or "Capricorn" or "Taurus" or "Leo" => name,
                _ => null,
            };
            if (group != null)
            {
                int n = group is "Cancer" ? 3 : 2;
                for (int i = 0; i < n; i++)
                    chat.Add(Line(group + i), 2.0);
            }
            if (!Main.dayTime)
                for (int i = 0; i < 4; i++)
                    chat.Add(Line("Night" + i));
            if (Terraria.GameContent.Events.BirthdayParty.PartyIsUp)
                chat.Add(Line("Party"), 2.0);
            if (Main.raining)
                chat.Add(Line("Rain"), 2.0);
            if (Main.LocalPlayer.ZoneDungeon)
                chat.Add(Line("Dungeon"), 2.0);
            AddIfPresent(chat, NPCID.ArmsDealer, "ArmsDealer");
            AddIfPresent(chat, NPCID.GoblinTinkerer, "Goblin");
            AddIfPresent(chat, NPCID.TaxCollector, "TaxCollector");
            AddIfPresent(chat, NPCID.Pirate, "Pirate");
            if (NPC.AnyNPCs(ModContent.NPCType<CalamityMod.NPCs.TownNPCs.BrimstoneWitch>()))
                chat.Add(Line("Witch"));
            return chat;
        }

        private static void AddIfPresent(WeightedRandom<string> chat, int type, string key)
        {
            string other = NPC.GetFirstNPCNameOrNull(type);
            if (other != null)
                chat.Add(Line(key, other));
        }

        public override void SetChatButtons(ref string button, ref string button2) => button = Language.GetTextValue("LegacyInterface.28");

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
                shopName = ShopName;
        }

        public override void AddShops() => new NPCShop(Type, ShopName).Register();

        /// <summary>Boutique de la page (noms résolus en jeu ; ce qui n'existe pas encore est sauté : Frigid Bar, Pine's Penetrator, armure Winter Soldier).</summary>
        private static readonly (string name, int price, Func<bool> cond, bool cosmilite)[] Stock =
        {
            ("Delicious Meat", 20, null, false),
            ("Frigid Bar", 1000, null, false),
            ("Enchanted Metal", 200000, null, false),
            ("Treasure Bag (Cryogen)", 500000, null, false),
            ("Pine's Penetrator", 800000, null, false),
            ("Winter Breeze", 800000, null, false),
            ("Snowgrave", 800000, null, false),
            ("Christmas Carol", 800000, null, false),
            ("Wreath of Belial", 800000, null, false),
            ("Winter Soldier's Visage", 1000000, () => NPC.downedMoonlord, false),
            ("Winter Soldier's Chestplate", 2000000, () => NPC.downedMoonlord, false),
            ("Winter Soldier's Leggings", 1000000, () => NPC.downedMoonlord, false),
            ("Halberd of the Holidays", 1, () => DownedBossSystem.downedDoG, true),
        };

        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            int slot = 0;
            foreach (var (name, price, cond, cosmilite) in Stock)
            {
                if (cond != null && !cond())
                    continue;
                int type = WikiRecipes.ResolveItem(name);
                if (type <= 0)
                    continue;
                while (slot < items.Length && items[slot] != null && !items[slot].IsAir)
                    slot++;
                if (slot >= items.Length)
                    return;
                var item = new Item(type);
                item.shopCustomPrice = price;
                if (cosmilite)
                    item.shopSpecialCurrency = GeneralSystem.CosmiliteCurrency;
                items[slot] = item;
            }
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 100;
            knockback = 7.5f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 12;
            randExtraCooldown = 12;
        }

        public override void TownNPCAttackSwing(ref int itemWidth, ref int itemHeight) => itemWidth = itemHeight = 70;

        public override void DrawTownAttackSwing(ref Texture2D item, ref Rectangle itemFrame, ref int itemSize, ref float scale, ref Vector2 offset)
        {
            item = TextureAssets.Item[ModContent.ItemType<HalberdoftheHolidays>()].Value;
            itemFrame = item.Frame();
            itemSize = 84;
            scale = 0.8f;
        }
    }

    /// <summary>Astrum Deus vaincu dans la neige (condition d'arrivée) et monnaie Cosmilite Coin de la boutique.</summary>
    public class GeneralSystem : ModSystem
    {
        public static bool DeusInSnow;
        public static int CosmiliteCurrency = -1;

        public override void PostSetupContent()
            => CosmiliteCurrency = CustomCurrencyManager.RegisterCurrency(new CustomCurrencySingleCoin(ModContent.ItemType<Items.Ammo.CosmiliteCoin>(), 9999L));

        public override void OnWorldLoad() => DeusInSnow = false;
        public override void OnWorldUnload() => DeusInSnow = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (DeusInSnow)
                tag["deusInSnow"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => DeusInSnow = tag.ContainsKey("deusInSnow");

        public override void NetSend(BinaryWriter writer) => writer.Write(DeusInSnow);
        public override void NetReceive(BinaryReader reader) => DeusInSnow = reader.ReadBoolean();
    }

    public class GeneralDeusTracker : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<CalamityMod.NPCs.AstrumDeus.AstrumDeusHead>();

        public override void OnKill(NPC npc)
        {
            Player target = npc.target is >= 0 and < Main.maxPlayers ? Main.player[npc.target] : null;
            if (target != null && target.active && target.ZoneSnow && !GeneralSystem.DeusInSnow)
            {
                GeneralSystem.DeusInSnow = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }
    }
}
