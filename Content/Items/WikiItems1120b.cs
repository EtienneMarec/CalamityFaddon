using System;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityFandom.Content.Projectiles.Weapons1119;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.SummonItems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

// Batch AT (20/11): more wiki loot from existing NPCs (Skeletron, Moon Lord, Harpy, Glitch, Stiriatic Walkie).

namespace CalamityFandom.Content.Items.SummonItems
{
    /// <summary>
    /// Wiki: Kos Fragment.txt — bone relic dropped by Skeletron (100%), not consumed: in space, the Dungeon or the
    /// Underworld, it summons each of the three bosses (Cloud Pusher, Ceasing Void, Sigmund: Calamity's Storm Weaver, Ceaseless Void
    /// and Signus). [choix] Same rules as the Mark of Providence (Rune of Kos), whose use it takes over, but
    /// from pre-Hardmode as the page says. Since 03/12, the bosses from their own pages: the Ceasing Void in the Dungeon, Sigmund in the Underworld.
    /// </summary>
    public class KosFragment : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 17;
        }

        public override void SetDefaults()
        {
            Item.maxStack = 15; // "15.53" on the page
            Item.width = 22;
            Item.height = 30;
            Item.useAnimation = Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.Turquoise>();
            Item.value = Item.sellPrice(gold: 1);
        }

        public override bool CanUseItem(Player player)
            => player.ZoneDungeon ? !NPC.AnyNPCs(ModContent.NPCType<NPCs.CeasingVoid.CeasingVoid>())
            : player.ZoneUnderworldHeight ? !NPC.AnyNPCs(ModContent.NPCType<NPCs.Sigmund.Sigmund>())
            : ModContent.GetInstance<MarkofProvidence>().CanUseItem(player);

        /// <summary>Dungeon: Ceasing Void; Underworld: Sigmund (their pages, 03/12) instead of the Ceaseless Void and Signus.</summary>
        public override bool? UseItem(Player player)
        {
            if (!player.ZoneDungeon && !player.ZoneUnderworldHeight)
                return ModContent.GetInstance<MarkofProvidence>().UseItem(player);
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Roar, player.Center);
            int type = player.ZoneDungeon ? ModContent.NPCType<NPCs.CeasingVoid.CeasingVoid>() : ModContent.NPCType<NPCs.Sigmund.Sigmund>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }
}

namespace CalamityFandom.Content.Items.Pets
{
    /// <summary>Wiki: Everflute.txt — a funny bird that follows the player and flies to catch up (Glitch, 5%).</summary>
    public class Everflute : WikiPetItem
    {
        protected override int PetType => ModContent.ProjectileType<Projectiles.Pets.WeirdBird>();
        protected override int PetBuff => ModContent.BuffType<Buffs.WeirdBirdBuff>();
        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>();
        protected override int SellCopper => 150000;
    }

    /// <summary>Wiki: Crystallised Stiriatic Chunk.txt — a Stiriatic Walkie that follows the player (Stiriatic Walkie, 10%). Rarity "C2" → 0.</summary>
    public class CrystallisedStiriaticChunk : WikiPetItem
    {
        protected override int PetType => ModContent.ProjectileType<Projectiles.Pets.StiriaticWalkie>();
        protected override int PetBuff => ModContent.BuffType<Buffs.StiriaticWalkieBuff>();
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 15000000;
    }
}

namespace CalamityFandom.Content.Buffs
{
    public class WeirdBirdBuff : WikiPetBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/WeirdBirdBuff";
        protected override int PetType => ModContent.ProjectileType<Projectiles.Pets.WeirdBird>();
    }

    public class StiriaticWalkieBuff : WikiPetBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/Wiki/StiriaticWalkieBuff";
        protected override int PetType => ModContent.ProjectileType<Projectiles.Pets.StiriaticWalkie>();
    }
}

namespace CalamityFandom.Content.Projectiles.Pets
{
    public class WeirdBird : WikiPet
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Pets/WeirdBird";
        protected override int PetBuff => ModContent.BuffType<Buffs.WeirdBirdBuff>();
        protected override bool Flying => false;
    }

    public class StiriaticWalkie : WikiPet
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Pets/StiriaticWalkie";
        protected override int PetBuff => ModContent.BuffType<Buffs.StiriaticWalkieBuff>();
        protected override bool Flying => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 40;
            Projectile.height = 28;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Typeless
{
    /// <summary>
    /// Wiki: Devious Aestheticus.txt — classless weapon (Moon Lord, 5%): a spray of crystals whose number follows the
    /// empty minion slots (8 at most); Vaporfied 7 s (main shot), 4 s (shards, weapon hit).
    /// [choix] 20 frames; one crystal + one per empty slot, fanned out 10° per crystal; the main crystal bursts into
    /// 3 homing crystals (the Aestheticus's, 1/3 of the damage); the weapon also hits on contact.
    /// </summary>
    public class DeviousAestheticus : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 266;
            Item.DamageType = ModContent.GetInstance<AverageDamageClass>();
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 1f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item109;
            Item.width = Item.height = 72;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 1);
            Item.shoot = ModContent.ProjectileType<Projectiles.Typeless.DeviousCrystal>();
            Item.shootSpeed = 12f;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Vaporfied>(), 240);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int empty = (int)Math.Clamp(player.maxMinions - player.slotsMinions, 0f, 8f);
            int count = 1 + empty;
            float spread = MathHelper.ToRadians(10f);
            for (int i = 0; i < count; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(spread * (i - (count - 1) / 2f)), type, damage, knockback, player.whoAmI);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.Typeless
{
    /// <summary>Main crystal of the Devious Aestheticus: Vaporfied 7 s, bursts into 3 homing crystals (the Aestheticus's).</summary>
    public class DeviousCrystal : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Projectiles/Typeless/AestheticusCrystal";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<AverageDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.scale = 1.4f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.8f, 0.4f, 0.9f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Vaporfied>(), 420);
            if (Projectile.owner != Main.myPlayer)
                return;
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2Unit() * 7f, ModContent.ProjectileType<AestheticusCrystal>(),
                    Math.Max(1, Projectile.damage / 3), 0f, Projectile.owner);
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Wiki: Wakasagihime.txt — sword (Harpies, 5%, after Duke Fishron): an enemy hit (not a boss) loses defense and
    /// knockback resistance; slammed into a block, it takes damage based on its horizontal speed.
    /// [choix] -2 defense per hit (down to 0), +10% knockback taken per hit; impact = 12 x speed, within the second after
    /// the hit. [technique] The "Karma" (bosses summoned by killing in the ocean) is not done.
    /// </summary>
    public class Wakasagihime : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 84;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 35f;
            Item.autoReuse = true;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item1;
            Item.width = 94;
            Item.height = 96;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 9, silver: 99, copper: 99);
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.boss)
                return;
            target.defense = Math.Max(0, target.defense - 2);
            target.knockBackResist = Math.Min(1f, target.knockBackResist * 1.1f + 0.02f);
            target.GetGlobalNPC<WakasagihimeNPC>().SlamTime = 60;
        }
    }

    public class WakasagihimeNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public int SlamTime;
        private float lastSpeed;

        public override void PostAI(NPC npc)
        {
            if (SlamTime <= 0)
                return;
            SlamTime--;
            // Impact against a wall: the horizontal speed drops at once
            if (npc.collideX && Math.Abs(lastSpeed) > 4f && Math.Abs(npc.velocity.X) < 1f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                npc.SimpleStrikeNPC((int)(Math.Abs(lastSpeed) * 12f), Math.Sign(lastSpeed));
                SlamTime = 0;
            }
            lastSpeed = npc.velocity.X;
        }
    }

    public class WikiItems1120bChecks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                foreach (string name in new[] { "Kos Fragment", "Everflute", "Crystallised Stiriatic Chunk", "Devious Aestheticus", "Wakasagihime" })
                    t.Expect(Common.WikiData.WikiLoot.Added.Any(a => a.what.StartsWith(name)), $"butin du wiki : {name}");
            });
        }
    }
}
