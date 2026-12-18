using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Weapons.Rogue;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

// Batch O (19/11): wiki items dropped by enemies already in the game (generated enemies: Yggdrasil Ent, Diviner
// Valkyrie, Floating Biomass). Values from the pages.

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>
    /// Wiki: Yggdrasil Core.txt — 10 defense and an aura of holy flames around the player (Holy Flames 2 s). Loot of
    /// the Yggdrasil Ent. [choix] Aura with a 12-block radius, checked every 30 frames.
    /// </summary>
    public class YggdrasilCore : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.sellPrice(gold: 50);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 10;
            if (!hideVisual && Main.rand.NextBool(4))
                Dust.NewDustPerfect(player.Center + Main.rand.NextVector2CircularEdge(192f, 192f), DustID.GoldFlame, Vector2.Zero, 100, default, 1.2f).noGravity = true;
            if (player.whoAmI != Main.myPlayer || Main.GameUpdateCount % 30 != 0)
                return;
            foreach (NPC npc in Main.ActiveNPCs)
                if (!npc.friendly && npc.lifeMax > 5 && !npc.dontTakeDamage && npc.Distance(player.Center) < 192f)
                {
                    npc.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                        NetMessage.SendData(MessageID.AddNPCBuff, number: npc.whoAmI, number2: ModContent.BuffType<HolyFlames>(), number3: 120);
                }
        }
    }

    /// <summary>
    /// Wiki: Babil Destruction Core.txt — after each hit taken, for 5 s: +100% mining speed, +20% movement
    /// speed, -20% damage reduction. Loot of the Floating Biomasses.
    /// </summary>
    public class BabilDestructionCore : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(gold: 10);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var mp = player.GetModPlayer<BabilCorePlayer>();
            mp.Equipped = true;
            if (mp.Timer > 0)
            {
                player.pickSpeed -= 0.5f;
                player.moveSpeed += 0.2f;
                player.endurance -= 0.2f;
            }
        }
    }

    public class BabilCorePlayer : ModPlayer
    {
        public bool Equipped;
        public int Timer;

        public override void ResetEffects() => Equipped = false;

        public override void PostUpdate()
        {
            if (Timer > 0)
                Timer--;
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            if (Equipped)
                Timer = 300;
        }
    }
}

namespace CalamityFandom.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// Wiki: Spear of Liberty.txt — three spears: the middle one like the Cursed Spear, the other two strongly homing;
    /// each pierces once (Cursed Inferno 2 s); stealth strike: all three home, go through blocks and pierce two
    /// more times. Wiki recipe, rare loot of Corruption enemies (1.4%) and of the Diviner Valkyrie.
    /// </summary>
    public class SpearofLiberty : RogueWeapon
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.damage = 26;
            Item.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Item.useTime = Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = Item.noUseGraphic = true;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.width = Item.height = 48;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(gold: 7, silver: 20);
            Item.shoot = ModContent.ProjectileType<Projectiles.Weapons1119k.CursedSpearProj>();
            Item.shootSpeed = 20f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealth = player.Calamity().StealthStrikeAvailable();
            for (int i = -1; i <= 1; i++)
            {
                bool homing = stealth || i != 0;
                int p = Projectile.NewProjectile(source, position, velocity.RotatedBy(0.2f * i) * (i != 0 ? 1.3f : 1f), ModContent.ProjectileType<LibertySpear>(),
                    damage, knockback, player.whoAmI, homing ? 1f : 0f, stealth ? 1f : 0f);
            }
            return false;
        }
    }

    /// <summary>Spear of Liberty spear: ai[0] = 1 homing; ai[1] = 1 (stealthy): goes through blocks, pierces two more times.</summary>
    public class LibertySpear : Projectiles.Weapons1119k.CursedSpearProj
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Rogue/SpearofLiberty";

        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[1] == 1f)
            {
                Projectile.penetrate = 4;
                Projectile.tileCollide = false;
            }
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 1f)
            {
                CalamityUtils.HomeInOnNPC(Projectile, !Projectile.tileCollide, 700f, 18f, 10f);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
                if (!Main.dedServ && Main.rand.NextBool(2))
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CursedTorch, 0f, 0f, 100, default, 1.2f).noGravity = true;
                return;
            }
            base.AI();
        }
    }
}
