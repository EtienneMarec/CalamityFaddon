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
    /// Wiki : The Big Cheese.txt — PNJ vendeur de Godseeker Mode (500 000 PV, 60 de défense, recul 20 %) fait de fromage :
    /// arrive dans une maison libre quand un joueur a au moins 5 Deep Brie dans son inventaire ; se défend avec des Cheese
    /// Cutters. Boutique : Cheese 5 or, Deep Brie 3 or (dans l'Abyss), Gouda Job 40 or (après la Boss Rush). Noms et
    /// répliques de la page (selon la Party Girl, la nuit après Astrum Aureus, la pluie, l'orage, le vent, la Blood Moon, la
    /// fête, le cimetière). Sons : Item_2 au coup et à la mort, Item_1 pour l'attaque.
    /// [choix] Coups d'épée de 80 dégâts (image de la Cutlass : pas d'image des Cheese Cutters) ; deux répliques écartées
    /// (grossièreté, parodie de marque réelle) ; pas de Culturing (mini-jeu sans page : Emmental Alloy, Charcoal Cheddar et
    /// Blue Cheese ne sont pas vendus). Feuille d'animation faite de l'unique image du wiki (docs/SPRITES.md).
    /// Deep Brie est propre à Calamity++ (objet cité sans page) : en Full Fandom, il n'arrive jamais (docs/OBJETS_CITES.md).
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
            // Corps à corps (les Cheese Cutters)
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
    /// Wiki : Deep Brie.txt — page écrite pour le mod (citée par les pages Cheese et The Big Cheese, sans page sur le Fandom) :
    /// Calamity++ seulement. Un Cheese jeté dans la couche la plus profonde de l'Abyss devient du Deep Brie (même nombre) ;
    /// en avoir 5 sur soi fait venir The Big Cheese, qui en vend ensuite (3 or, dans l'Abyss).
    /// [choix] Simple matériau (pas de buff), rareté et prix du Cheese ; image du Cheese teintée de bleu (pas d'image sur le
    /// wiki) ; « couche la plus profonde » = objet dans l'eau avec au moins 20 blocs de Voidstone à moins de 10 blocs.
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

    /// <summary>Cheese jeté dans la couche 4 de l'Abyss → Deep Brie (Calamity++ seulement, voir <see cref="DeepBrie"/>).</summary>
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
    /// Wiki : Gouda Job.txt — vendu par The Big Cheese (40 or, après la Boss Rush). La page n'a pas d'infobox : seulement la
    /// phrase « it's a job that's a gouda job... », reprise en infobulle.
    /// [choix] Objet sans effet (rien ne le décrit), empilable, rareté violette (après la Boss Rush).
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
