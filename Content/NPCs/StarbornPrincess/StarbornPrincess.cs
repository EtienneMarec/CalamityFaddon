using System;
using System.Collections.Generic;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.StarbornPrincess
{
    /// <summary>
    /// Wiki : Starborn Princess.txt — PNJ vendeuse de Godseeker Mode (200 000 PV, 60 de défense), toujours nommée Deimos ; arrive
    /// après Providence ; se défend avec des lances sacrées (Holy Flames 3 s, God Slayer Inferno 3,5 s). Boutique de la page,
    /// Transmogrification (second bouton, <see cref="TransmogUI"/>). Après Umbrus, elle lâche la Star Flare (page de l'arme).
    /// [choix] Feuille d'animation faite de l'image unique du wiki ; lances de 150 dégâts ; Bloodstone après Polterghast (la
    /// condition « Charm Gar et Necromantic Geode » n'existe pas encore) ; Darksun Fragment après The Devourer of Gods (éclipse
    /// améliorée de Calamity).
    /// </summary>
    [AutoloadHead]
    public class StarbornPrincess : ModNPC
    {
        public const string ShopName = "Shop";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 700;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 30;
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
            NPC.defense = 60;
            NPC.lifeMax = 200000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.2f;
            AnimationType = NPCID.Guide;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => DownedBossSystem.downedProvidence || StarbornMoth.StarbornMothSystem.Downed;

        public override List<string> SetNPCNameList() => new() { "Deimos" };

        private static string Line(string key, params object[] args) => Language.GetTextValue("Mods.CalamityFandom.NPCs.StarbornPrincess.Dialogue." + key, args);

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            if (NPC.homeless)
            {
                for (int i = 0; i < 3; i++)
                    chat.Add(Line("Homeless" + i), 3.0);
            }
            for (int i = 0; i < 6; i++)
                chat.Add(Line("Any" + i));
            if (Main.LocalPlayer.ZoneHallow)
                for (int i = 0; i < 2; i++)
                    chat.Add(Line("Hallow" + i), 2.0);
            if (BirthdayParty.PartyIsUp)
                for (int i = 0; i < 2; i++)
                    chat.Add(Line("Party" + i), 2.0);
            if (Main.bloodMoon)
                for (int i = 0; i < 6; i++)
                    chat.Add(Line("BloodMoon" + i), 3.0);
            string angler = NPC.GetFirstNPCNameOrNull(NPCID.Angler);
            if (angler != null)
                chat.Add(Line("Angler", angler));
            if (DownedBossSystem.downedDoG)
                for (int i = 0; i < 4; i++)
                    chat.Add(Line("DoG" + i));
            if (NPC.AnyNPCs(ModContent.NPCType<CalamityMod.NPCs.TownNPCs.BrimstoneWitch>()))
                for (int i = 0; i < 2; i++)
                    chat.Add(Line("Witch" + i));
            return chat;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("LegacyInterface.28");
            button2 = Language.GetTextValue("Mods.CalamityFandom.Transmog.Title");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
                shopName = ShopName;
            else
                TransmogUI.Open(NPC.whoAmI);
        }

        public override void AddShops() => new NPCShop(Type, ShopName).Register();

        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            Player p = Main.LocalPlayer;
            bool aegis = HasAny(p, "Elysian Aegis", "Asgardian Aegis", "Rampart of Deities");
            var stock = new List<(string name, int type, int price, bool cosmilite)>
            {
                ("Profaned Crucible", 0, Item.buyPrice(gold: 60), false),
                ("Divine Bar", 0, Item.buyPrice(gold: 6), false),
            };
            if (DownedBossSystem.downedPolterghast)
                stock.Add(("Bloodstone", 0, Item.buyPrice(gold: 9), false));
            stock.Add(("Martian Distress Beacon", 0, Item.buyPrice(gold: 50), false));
            if (DownedBossSystem.downedDoG)
            {
                stock.Add(("Nightmare Fuel", 0, Item.buyPrice(gold: 12), false));
                stock.Add(("Endothermic Energy", 0, Item.buyPrice(gold: 12), false));
                stock.Add(("Darksun Fragment", 0, Item.buyPrice(gold: 12), false));
            }
            if (DownedBossSystem.downedCalamitas && DownedBossSystem.downedExoMechs)
                stock.Add(("Profaned Soul Crystal", 0, 10, true));
            if (aegis)
                stock.Add(("Rune of Kos", 0, Item.buyPrice(platinum: 2), false));
            stock.Add((null, ModContent.ItemType<DivineCore>(), Item.buyPrice(platinum: 5), false));
            stock.Add((null, ModContent.ItemType<DeimosPlushie>(), Item.buyPrice(gold: 1), false));
            stock.Add(("The Everquartz", 0, Item.buyPrice(platinum: 2, gold: 50), false));
            stock.Add(("Mars Bars", 0, Item.buyPrice(gold: 1), false));
            int slot = 0;
            foreach (var (name, known, price, cosmilite) in stock)
            {
                int type = known > 0 ? known : WikiRecipes.ResolveItem(name);
                if (type <= 0)
                    continue;
                while (slot < items.Length && items[slot] != null && !items[slot].IsAir)
                    slot++;
                if (slot >= items.Length)
                    return;
                var item = new Item(type) { shopCustomPrice = price };
                if (cosmilite)
                    item.shopSpecialCurrency = TheGeneral.GeneralSystem.CosmiliteCurrency;
                items[slot] = item;
            }
        }

        private static bool HasAny(Player p, params string[] names)
        {
            foreach (string n in names)
            {
                int t = WikiRecipes.ResolveItem(n);
                if (t > 0 && p.HasItemInAnyInventory(t))
                    return true;
                for (int i = 3; i < 10; i++)
                    if (t > 0 && p.armor[i].type == t)
                        return true;
            }
            return false;
        }

        public override void OnKill()
        {
            // Page de la Star Flare : « drops from the Starborn Princess after Purgatory Arbiter, Umbrus has been defeated »
            if (Umbrus.UmbrusSystem.Downed && Main.netMode != NetmodeID.MultiplayerClient)
                Item.NewItem(NPC.GetSource_Death(), NPC.Hitbox, ModContent.ItemType<Items.Weapons.Lot1201.StarFlare>());
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 150;
            knockback = 4f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 20;
            randExtraCooldown = 10;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<HolySpear>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 14f;
            randomOffset = 0.1f;
        }
    }

    /// <summary>Lance sacrée de la Starborn Princess : Holy Flames 3 s, God Slayer Inferno 3,5 s.</summary>
    public class HolySpear : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Daybreak;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 120;
            Projectile.npcProj = true;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.HolyFlames>(), 180);
            target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.GodSlayerInferno>(), 210);
        }
    }

    /// <summary>Wiki : Divine Core.txt — objet acheté à la Starborn Princess ; sert à fabriquer le Profaned Soul Crystal.</summary>
    public class DivineCore : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 102;
            Item.scale = 0.5f;
            Item.maxStack = 1;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.Turquoise>();
            Item.value = Item.sellPrice(copper: 1);
        }
    }

    /// <summary>Wiki : Deimos Plushie.txt — meuble de 3 × 3 vendu par la Starborn Princess.</summary>
    public class DeimosPlushie : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<DeimosPlushieTile>());
            Item.width = 40;
            Item.height = 64;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>();
            Item.value = Item.sellPrice(silver: 26);
        }
    }

    public class DeimosPlushieTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.LavaDeath = true;
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(200, 160, 220));
            DustType = DustID.PinkTorch;
        }
    }
}
