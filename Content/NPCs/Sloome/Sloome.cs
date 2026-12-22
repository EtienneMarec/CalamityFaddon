using System;
using System.Collections.Generic;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.Sloome
{
    /// <summary>
    /// Wiki: Sloome.txt — Godseeker Mode NPC (10,000 HP, 10,000 defense), always named Bloop; arrives after Exodygen
    /// (Exodygen "turns into the Sloome" on its death: it appears where the boss died). Defends itself with a sloome ball.
    /// Shop from the page (Infinity Egg, Exodygen Music Box, Sloome Plush and Sloome Painting have no page: skipped).
    /// [choix] Animation sheet made from the wiki's single image; 200 damage balls; rare lines 10 times less
    /// frequent.
    /// </summary>
    [AutoloadHead]
    public class Sloome : ModNPC
    {
        public const string ShopName = "Shop";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 600;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 30;
            NPCID.Sets.AttackAverageChance[Type] = 10;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 30;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 10000;
            NPC.lifeMax = 10000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.2f;
            AnimationType = NPCID.Guide;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => Exodygen.ExodygenSystem.Downed;

        public override List<string> SetNPCNameList() => new() { "Bloop" };

        private static string Line(string key) => Language.GetTextValue("Mods.CalamityFandom.NPCs.Sloome.Dialogue." + key);

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            Player p = Main.LocalPlayer;
            if (NPC.homeless)
                for (int i = 0; i < 2; i++)
                    chat.Add(Line("Homeless" + i), 3.0);
            for (int i = 0; i < 22; i++)
                chat.Add(Line("Any" + i));
            for (int i = 0; i < 4; i++)
                chat.Add(Line("Rare" + i), 0.1);
            void If(bool cond, string key)
            {
                if (cond)
                    chat.Add(Line(key), 4.0);
            }
            If(NPC.AnyNPCs(ModContent.NPCType<CalamityMod.NPCs.TownNPCs.BrimstoneWitch>()), "Witch");
            If(Main.bloodMoon, "BloodMoon");
            If(Main.eclipse, "Eclipse");
            If(p.ZoneGraveyard, "Graveyard");
            If(p.ZoneMeteor, "Meteor");
            If(p.ZoneUnderworldHeight, "Underworld");
            If(p.ZoneLihzhardTemple, "Temple");
            If(p.ZoneHive || Main.notTheBeesWorld, "Bees");
            If(p.ZoneDungeon, "Dungeon");
            If(p.ZoneGlowshroom, "Mushroom");
            If(p.ZoneBeach, "Ocean");
            If(p.ZoneHallow, "Hallow");
            If(p.Calamity().ZoneCalamity, "Crag");
            If(Main.getGoodWorld, "Worthy");
            int tooth = WikiRecipes.ResolveItem("Slimy Wisdom Tooth");
            bool hasTooth = false;
            for (int i = 3; i < 10 && tooth > 0; i++)
                hasTooth |= p.armor[i].type == tooth;
            If(hasTooth, "Tooth");
            return chat;
        }

        public override void SetChatButtons(ref string button, ref string button2) => button = Language.GetTextValue("LegacyInterface.28");

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
                shopName = ShopName;
        }

        public override void AddShops() => new NPCShop(Type, ShopName).Register();

        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            var stock = new List<(string name, int type, int price)>
            {
                ("Coldheart Icicle", 0, Item.buyPrice(platinum: 20)),
                ("Elusive Feather", 0, Item.buyPrice(platinum: 20)),
                ("Infinity Egg", 0, Item.buyPrice(platinum: 20)),
                ("Exodygen Music Box", 0, Item.buyPrice(gold: 1)),
                ("Sloome Plush", 0, Item.buyPrice(silver: 6)),
                ("Sloome Painting", 0, Item.buyPrice(silver: 6)),
                (null, ModContent.ItemType<SloomeTotem>(), Item.buyPrice(gold: 84)),
                ("Shadowspec Bar", 0, Item.buyPrice(platinum: 8)),
                ("Miracle Matter", 0, Item.buyPrice(platinum: 27)),
            };
            int slot = 0;
            foreach (var (name, known, price) in stock)
            {
                int type = known > 0 ? known : WikiRecipes.ResolveItem(name);
                if (type <= 0)
                    continue;
                while (slot < items.Length && items[slot] != null && !items[slot].IsAir)
                    slot++;
                if (slot >= items.Length)
                    return;
                items[slot] = new Item(type) { shopCustomPrice = price };
            }
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 200;
            knockback = 4f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 20;
            randExtraCooldown = 10;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<SloomeBall>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 11f;
            gravityCorrection = 1f;
        }
    }

    /// <summary>Sloome ball (Sloome's attack): bounces once.</summary>
    public class SloomeBall : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SlimeGun;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.npcProj = true;
            Projectile.penetrate = 2;
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.2f;
            Projectile.rotation += 0.2f;
        }

        public override Color? GetAlpha(Color lightColor) => Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.4f) % 1f, 0.8f, 0.7f);
    }

    /// <summary>Exodygen "turns into the Sloome": on its death, the Sloome appears in its place if it is not already there.</summary>
    public class SloomeFromExodygen : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<Exodygen.Exodygen>();

        public override void OnKill(NPC npc)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient && !NPC.AnyNPCs(ModContent.NPCType<Sloome>()))
                NPC.NewNPC(npc.GetSource_Death(), (int)npc.Center.X, (int)npc.Center.Y, ModContent.NPCType<Sloome>());
        }
    }

    /// <summary>
    /// Wiki: Sloome Totem.txt — vanity: in a vanity slot, the player takes the appearance of the Sloome (wiki image
    /// "Sloome Vanity"). [technique] The player is no longer drawn; only the image is, turned to where they look.
    /// </summary>
    public class SloomeTotem : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 20;
            Item.accessory = true;
            Item.vanity = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 16);
        }

        public override void UpdateVanity(Player player) => player.GetModPlayer<SloomeTotemPlayer>().Active = true;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!hideVisual)
                player.GetModPlayer<SloomeTotemPlayer>().Active = true;
        }
    }

    public class SloomeTotemPlayer : ModPlayer
    {
        public bool Active;

        public override void ResetEffects() => Active = false;

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if (!Active)
                return;
            foreach (var layer in PlayerDrawLayerLoader.Layers)
                if (layer is not SloomeTotemLayer)
                    layer.Hide();
        }
    }

    public class SloomeTotemLayer : PlayerDrawLayer
    {
        // Not a child of a layer of the player: hiding the parent would hide it too
        public override Position GetDefaultPosition() => PlayerDrawLayers.AfterLastVanillaLayer;

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetModPlayer<SloomeTotemPlayer>().Active;

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player p = drawInfo.drawPlayer;
            Texture2D tex = ModContent.Request<Texture2D>("CalamityFandom/Content/NPCs/Sloome/SloomeVanity").Value;
            Vector2 pos = new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X + p.width / 2f), (int)(drawInfo.Position.Y - Main.screenPosition.Y + p.height - tex.Height / 2f + 2f));
            drawInfo.DrawDataCache.Add(new DrawData(tex, pos, null, Lighting.GetColor(p.Center.ToTileCoordinates()), 0f, tex.Size() / 2f, 1f,
                p.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0));
        }
    }
}
