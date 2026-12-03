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

// PNJ vendeurs du 03/12 : The Turtle et Arc. Feuilles d'animation faites de l'unique image du wiki (docs/SPRITES.md).

namespace CalamityFandom.Content.NPCs.Lot1203Town
{
    /// <summary>PNJ vendeur au nom fixe, boutique de la page (noms résolus en jeu ; ce qui n'existe pas est sauté).</summary>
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
    /// Wiki : The Turtle.txt — PNJ vendeur (250 PV, 15 défense, recul 50 %) toujours nommé Mikey. Arrive dans une maison
    /// libre après The Wall of Bronze si un joueur porte une armure Spectre complète ; se défend au Rocket Launcher.
    /// Boutique : Rocket Launcher 10 or, Iron Pickaxe 6 argent, Diamond Robe 5 or, Rocket I 50 cuivre, Artisan Loaf 12 or.
    /// [choix] Roquettes de 40 dégâts toutes les 30 images ; « porte une armure Spectre » : casque (masque ou capuche),
    /// robe et pantalon de Spectre, vérifiés sur tous les joueurs.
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
    /// Wiki : Arc.txt — « Polter-Arc », PNJ vendeuse de Hardmode (300 000 PV, 90 défense, pas de recul) toujours nommée
    /// Polter : arrive après Polterghast si un Town Cat est là ; se défend avec des Phantom Blasts (Moon Burnt =
    /// Nightwither, 15 s). Boutique de la page ; Keelhaul après The Devourer of Gods.
    /// [choix] Phantom Blast : âme perdue de Terraria, 120 dégâts, toutes les 30 images ; prix « {{value|0|0|0|0|1}} » du
    /// Keelhaul lu comme 1 cuivre ; répliques : la page n'en a pas (« info request ») : trois lignes courtes écrites ici.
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

    /// <summary>Phantom Blast de l'Arc : âme fantôme qui traverse les blocs, Moon Burnt (Nightwither) 15 s.</summary>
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
