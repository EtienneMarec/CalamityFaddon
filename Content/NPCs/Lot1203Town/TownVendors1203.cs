using System;
using System.Collections.Generic;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.NPCs.WallofBronze;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

// Vendor NPCs of 03/12: The Turtle and Arc. Animation sheets made from the wiki's single image (docs/SPRITES.md).

namespace CalamityFandom.Content.NPCs.Lot1203Town
{
    /// <summary>Vendor NPC with a fixed name, shop from the page (names resolved in game; what does not exist is skipped).</summary>
    public abstract class WikiVendor : ModNPC
    {
        public const string ShopName = "Shop";
        protected abstract string FixedName { get; }
        protected abstract (string name, int price, Func<bool> cond)[] Stock { get; }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.DangerDetectRange[Type] = 700;
            NPCID.Sets.AttackType[Type] = 1;
            NPCID.Sets.AttackTime[Type] = 30;
            NPCID.Sets.AttackAverageChance[Type] = 20;
            NPCID.Sets.HatOffsetY[Type] = 4;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface);

        public override List<string> SetNPCNameList() => new() { FixedName };

        protected string Line(string key) => Language.GetTextValue($"Mods.CalamityFandom.NPCs.{Name}.Dialogue.{key}");

        public override void SetChatButtons(ref string button, ref string button2) => button = Language.GetTextValue("LegacyInterface.28");

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
                shopName = ShopName;
        }

        public override void AddShops() => new NPCShop(Type, ShopName).Register();

        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            int slot = 0;
            foreach (var (name, price, cond) in Stock)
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
                items[slot] = new Item(type) { shopCustomPrice = price };
            }
        }
    }

    /// <summary>
    /// Wiki: The Turtle.txt — vendor NPC (250 HP, 15 defense, knockback 50%) always named Mikey. Arrives in a free
    /// house after The Wall of Bronze if a player wears a full Spectre armor; defends himself with the Rocket Launcher.
    /// Shop: Rocket Launcher 10 gold, Iron Pickaxe 6 silver, Diamond Robe 5 gold, Rocket I 50 copper, Artisan Loaf 12 gold.
    /// [choix] 40-damage rockets every 30 frames; "wears a Spectre armor": helmet (mask or hood),
    /// Spectre robe and pants, checked on all players.
    /// </summary>
    [AutoloadHead]
    public class TheTurtle : WikiVendor
    {
        protected override string FixedName => "Mikey";

        protected override (string name, int price, Func<bool> cond)[] Stock => new (string, int, Func<bool>)[]
        {
            ("Rocket Launcher", 100000, null),
            ("Iron Pickaxe", 600, null),
            ("Diamond Robe", 50000, null),
            ("Rocket I", 50, null),
            ("Artisan Loaf", 120000, null),
        };

        public static bool WearsSpectre(Player p)
            => (p.armor[0].type == ItemID.SpectreMask || p.armor[0].type == ItemID.SpectreHood)
               && p.armor[1].type == ItemID.SpectreRobe && p.armor[2].type == ItemID.SpectrePants;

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
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Guide;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            if (!WallofBronzeSystem.Downed)
                return false;
            foreach (Player p in Main.ActivePlayers)
                if (WearsSpectre(p))
                    return true;
            return false;
        }

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            if (WearsSpectre(Main.LocalPlayer))
            {
                chat.Add(Line("Spectre0"));
                chat.Add(Line("Spectre1"));
                return chat;
            }
            for (int i = 0; i < 7; i++)
                chat.Add(Line("Any" + i));
            return chat;
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 40;
            knockback = 4f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 30;
            randExtraCooldown = 20;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ProjectileID.RocketI;
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 9f;
            randomOffset = 0.5f;
        }
    }

    /// <summary>
    /// Wiki: Arc.txt — "Polter-Arc", Hardmode vendor NPC (300,000 HP, 90 defense, no knockback) always named
    /// Polter: arrives after Polterghast if a Town Cat is there; defends herself with Phantom Blasts (Moon Burnt =
    /// Nightwither, 15 s). Shop from the page; Keelhaul after The Devourer of Gods.
    /// [choix] Phantom Blast: Terraria's lost soul, 120 damage, every 30 frames; Keelhaul price "{{value|0|0|0|0|1}}"
    /// read as 1 copper; lines: the page has none ("info request"): three short lines written here.
    /// </summary>
    [AutoloadHead]
    public class Arc : WikiVendor
    {
        protected override string FixedName => "Polter";

        protected override (string name, int price, Func<bool> cond)[] Stock => new (string, int, Func<bool>)[]
        {
            ("Ectoplasm", 2000, null),
            ("Phantoplasm", 5000, null),
            ("Ruinous Soul", 20000, null),
            ("Shadow Key", 500000, null),
            ("Shadow Chest", 10000, null),
            ("Cobalt Shield", 300000, null),
            ("Muramasa", 300000, null),
            ("Ancient Shiv", 300000, null),
            ("Blue Moon", 300000, null),
            ("Aqua Scepter", 300000, null),
            ("Staff of Necrosteocytes", 300000, null),
            ("Shinobi Blade", 300000, null),
            ("Keelhaul", 1, () => DownedBossSystem.downedDoG),
        };

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.DangerDetectRange[Type] = 900;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 90;
            NPC.lifeMax = 300000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            AnimationType = NPCID.Guide;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => DownedBossSystem.downedPolterghast && NPC.AnyNPCs(NPCID.TownCat);

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            for (int i = 0; i < 3; i++)
                chat.Add(Line("Any" + i));
            return chat;
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 120;
            knockback = 3f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 30;
            randExtraCooldown = 10;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<PhantomBlast>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 11f;
            randomOffset = 0.2f;
        }
    }

    /// <summary>Arc's Phantom Blast: ghostly soul that goes through blocks, Moon Burnt (Nightwither) 15 s.</summary>
    public class PhantomBlast : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.LostSoulFriendly;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.LostSoulFriendly];

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.alpha = 60;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.9f);
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.DungeonSpirit, 0f, 0f, 100, default, 1.1f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Nightwither>(), 15 * 60);

        public override Color? GetAlpha(Color lightColor) => new Color(140, 220, 255, 120);
    }
}
