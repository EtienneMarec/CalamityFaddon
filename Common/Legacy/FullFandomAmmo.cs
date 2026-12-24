using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Projectiles.Ranged;
using CalamityMod.Items.Ammo;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Ammo whose page describes the 2022 version (batch of 24/12): Full Fandom only, Calamity++ keeps Calamity's. Damage and speed come from
    /// WikiData/stats.json. Projectiles: Content/Legacy/Projectiles/Ranged/LegacyAmmo1224.cs. Tooltips: tools/gen_tooltips.py.
    /// - Wiki: Bloodfire Arrow.txt — one chance in three to heal 1 life, Brimstone Flames for 3 seconds; no life cost.
    /// - Wiki: Bloodfire Bullet.txt — flat bonus damage based on the life regeneration (formula of the page).
    /// - Wiki: Elysian Arrow.txt — a meteor falls on the point of impact for half the damage.
    /// - Wiki: Flash Round.txt — wide flash that confuses enemies for 5 seconds.
    /// - Wiki: God Slayer Slug.txt — after its last hit, comes back blue from behind the player and explodes for 28% of the damage.
    /// - Wiki: Holy Fire Bullet.txt — explosion for 33% of the damage, whatever the distance.
    /// - Wiki: Hyperius Bullet.txt — a second bullet comes from the side of the screen through the enemy.
    /// - Wiki: Icicle Arrow.txt — flies like an arrow and shatters into three shards for 60% of the damage.
    /// - Wiki: Vanquisher Arrow.txt — goes through tiles for 1.5 seconds; a homing clone appears halfway.
    /// </summary>
    public class FullFandomAmmo : GlobalItem
    {
        private static Dictionary<int, int> shots;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override void Unload() => shots = null;

        /// <summary>Ammo item → its 2022 projectile.</summary>
        private static Dictionary<int, int> Shots => shots ??= new()
        {
            [ModContent.ItemType<BloodfireArrow>()] = ModContent.ProjectileType<LegacyBloodfireArrowAmmo>(),
            [ModContent.ItemType<BloodfireBullet>()] = ModContent.ProjectileType<LegacyBloodfireBulletProj>(),
            [ModContent.ItemType<ElysianArrow>()] = ModContent.ProjectileType<LegacyElysianArrowProj>(),
            [ModContent.ItemType<FlashRound>()] = ModContent.ProjectileType<LegacyFlashRoundProj>(),
            [ModContent.ItemType<GodSlayerSlug>()] = ModContent.ProjectileType<LegacyGodSlayerSlugProj>(),
            [ModContent.ItemType<HolyFireBullet>()] = ModContent.ProjectileType<LegacyHolyFireBulletProj>(),
            [ModContent.ItemType<HyperiusBullet>()] = ModContent.ProjectileType<LegacyHyperiusBulletProj>(),
            [ModContent.ItemType<IcicleArrow>()] = ModContent.ProjectileType<LegacyIcicleArrowAmmo>(),
            [ModContent.ItemType<VanquisherArrow>()] = ModContent.ProjectileType<LegacyVanquisherArrowMain>(),
        };

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is BloodfireArrow
            or BloodfireBullet or ElysianArrow or FlashRound or GodSlayerSlug or HolyFireBullet or HyperiusBullet or IcicleArrow or VanquisherArrow;

        public override void SetDefaults(Item item) => item.shoot = Shots[item.type];

        /// <summary>Each ammo fires its 2022 projectile, and the Bloodfire Bullet gives the example of its page (14 bonus damage).</summary>
        private static void Check(Debug.SelfTest test)
        {
            foreach ((int type, int shot) in Shots)
                test.Expect(new Item(type).shoot == shot, $"ammo {ItemID.Search.GetName(type)} -> {ProjectileID.Search.GetName(shot)}");

            Player owner = new() { lifeRegen = 14, lifeRegenTime = 600 };
            int bonus = LegacyBloodfireBulletProj.OnHitEffect(owner);
            test.Expect(bonus == 14, $"Bloodfire Bullet, regeneration 14 and 10 s without a hit: +{bonus} damage (14)");
            owner.lifeRegen = -4;
            bonus = LegacyBloodfireBulletProj.OnHitEffect(owner);
            test.Expect(bonus == 0, $"Bloodfire Bullet, negative regeneration: +{bonus} damage (0)");
        }
    }
}
