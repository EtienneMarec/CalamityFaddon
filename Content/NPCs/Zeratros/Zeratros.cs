using System;
using CalamityFandom.Content.NPCs.Lot1203Town;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.LoreItems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.Zeratros
{
    /// <summary>
    /// Wiki: Zeratros.txt — "the Albatross", Hardmode vendor NPC (2,000 HP, 90 defense, no knockback) always named
    /// Zeratros: arrives in a free house after the Moon Lord if a player has an Ogscule in their inventory; defends itself
    /// with sound waves that pierce 3 times and inflict Crush Depth 15 s. Shop: Lunatic Cultist (Lore) 20 gold,
    /// Moon Lord (Lore) 50 gold.
    /// [choix] Wave of 90 damage every 40 frames; lines: the page has none ("info request"): four lines
    /// written here from its story (Zeratros took the form of a harmless creature to flee). Animation sheet
    /// made from the wiki's only image (docs/SPRITES.md).
    /// </summary>
    [AutoloadHead]
    public class Zeratros : WikiVendor
    {
        protected override string FixedName => "Zeratros";

        // Calamity's lore items are renamed ("Lunatic Cultist", "Moon Lord"): taken by their class
        protected override (string name, int price, Func<bool> cond)[] Stock => Array.Empty<(string, int, Func<bool>)>();

        public override void AddShops() => new NPCShop(Type, ShopName)
            .Add(new Item(ModContent.ItemType<LorePrelude>()) { shopCustomPrice = Item.buyPrice(gold: 20) })
            .Add(new Item(ModContent.ItemType<LoreRequiem>()) { shopCustomPrice = Item.buyPrice(gold: 50) })
            .Register();

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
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
            NPC.defense = 90;
            NPC.lifeMax = 2000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            AnimationType = NPCID.Guide;
        }

        public static bool SomeoneHasOgscule()
        {
            int ogscule = ModContent.ItemType<Items.Weapons.Typeless.Ogscule>();
            foreach (Player p in Main.ActivePlayers)
                if (p.HasItem(ogscule))
                    return true;
            return false;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => NPC.downedMoonlord && SomeoneHasOgscule();

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            for (int i = 0; i < 4; i++)
                chat.Add(Line("Any" + i));
            return chat;
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 90;
            knockback = 2f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 40;
            randExtraCooldown = 20;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<ZeratrosSoundWave>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 8f;
            randomOffset = 0.1f;
        }
    }

    /// <summary>Zeratros sound wave: growing ring, pierces 3 enemies, Crush Depth 15 s.</summary>
    public class ZeratrosSoundWave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 75;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.6f, Volume = 0.6f }, Projectile.Center);
            float radius = 10f + Projectile.localAI[0] * 0.4f;
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            // Arc of a circle facing forward
            for (int i = -3; i <= 3; i++)
            {
                if (!Main.rand.NextBool(2))
                    continue;
                Vector2 at = Projectile.Center + dir.RotatedBy(i * 0.25f) * radius;
                Dust d = Dust.NewDustPerfect(at, DustID.Clentaminator_Cyan, Projectile.velocity * 0.3f, 100, default, 0.9f);
                d.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 15 * 60);
    }
}
