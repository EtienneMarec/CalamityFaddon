using System.Collections.Generic;
using CalamityFandom.Common.WikiData;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1203
{
    /// <summary>
    /// Wiki : Flower of Happiness.txt — covering d'avant le Hardmode : +5 % de PV max et Happy! permanent. Bleu, 20 argent.
    /// « crafted from Sunflowers and Fallen stars » : recette ajoutée à notre wiki ([choix] 1 Sunflower + 5 Fallen Stars, à
    /// la main). Dans la Sanguine Shimmer : Deadflower (Common/Shimmer).
    /// </summary>
    public class FlowerofHappiness : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 44;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 20);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += player.statLifeMax / 20;
            player.AddBuff(BuffID.Sunflower, 2);
        }
    }

    /// <summary>
    /// Wiki : Deadflower.txt — variante de la Flower of Happiness (Sanguine Shimmer) : +5 % de dégâts, Happy! permanent ;
    /// toucher un ennemi en fait sortir une goutte de sang qui revient sur lui (33 % des dégâts du coup, ne perce pas, ne
    /// traverse pas les blocs). Empêche La Ruga d'apparaître naturellement (Notes). Vert, 50 argent. Shimmer : redevient une
    /// Flower of Happiness (WikiRecipes).
    /// [choix] Une goutte par coup (pas par les gouttes elles-mêmes), sans classe ; elle s'écarte 1/4 s puis revient.
    /// </summary>
    public class Deadflower : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 44;
            Item.accessory = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 50);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.05f;
            player.AddBuff(BuffID.Sunflower, 2);
            player.GetModPlayer<DeadflowerPlayer>().Equipped = true;
        }
    }

    public class DeadflowerPlayer : ModPlayer
    {
        public bool Equipped;

        public override void ResetEffects() => Equipped = false;

        private void Bleed(NPC target, int damageDone)
        {
            if (!Equipped || Player.whoAmI != Main.myPlayer || target.life <= 0 || damageDone <= 2)
                return;
            Projectile.NewProjectile(Player.GetSource_Accessory(Player.armor[0]), target.Center, Main.rand.NextVector2Unit() * 6f,
                ModContent.ProjectileType<DeadflowerBlood>(), (int)(damageDone * 0.33f), 0f, Player.whoAmI, target.whoAmI);
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => Bleed(target, damageDone);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (proj.type != ModContent.ProjectileType<DeadflowerBlood>())
                Bleed(target, damageDone);
        }
    }

    /// <summary>Goutte de sang du Deadflower : s'écarte puis revient sur l'ennemi touché (ai0).</summary>
    public class DeadflowerBlood : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = true;
        }

        public override void AI()
        {
            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (++Projectile.localAI[0] > 15 && target.active && target.CanBeChasedBy())
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 10f, 0.15f);
            else
                Projectile.velocity *= 0.95f;
            Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Blood, Vector2.Zero, 0, default, 1.2f);
            d.noGravity = true;
        }

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;
    }

    /// <summary>« The Deadflower ... prevents La Ruga from spawning naturally » (Notes).</summary>
    public class DeadflowerLaRuga : GlobalNPC
    {
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (!spawnInfo.Player.GetModPlayer<DeadflowerPlayer>().Equipped)
                return;
            foreach (int type in WikiNames.FindNPCs("La Ruga"))
                pool.Remove(type);
        }
    }
}
