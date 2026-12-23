using CalamityFandom.Content.Buffs;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Projectiles.Hive
{
    /// <summary>The 52 rows of the "Rocket Types" table of The Hive, in the order of the page (and of the frames of HiveRocket.png).</summary>
    public enum HiveType
    {
        BeeRPG, HiveMissile, GoliathRocket, HiveBomb, BeeBomb, GoliathBomb, HiveRPG, StingerRocket, HiveNuke, GoliathRPG, StingerOrdnance, PlagueMortar, BeeOrdnance,
        BeeMortar, BlightBomb, StingerWarhead, SilverRocket, GoliathMissile, StingerMissile, BlightRPG, StingerNuke, DiseaseOrdnance, PlagueRPG, HiveMortar, FlareRocket, StingerRPG,
        GoliathWarhead, BeeWarhead, DiseaseBomb, GoliathMortar, PestilentMissile, HiveGrenade, PlagueHomingMissile, RadioactiveRocket, HiveRocket, StingerBomb, StingerMortar, TaintedBeeRPG, BlightMissile,
        PlagueRocket, BeeRocket, PlagueWarhead, PinkDiseaseOrdnance, Golgotha, PlagueGrenade, PestilentWarhead, StingerGrenade, PestilentOrdnance, MeteorRocket, DiseaseRPG, BlightNuke, BeeMissile
    }

    /// <summary>What a cloud does to the enemies (or the world) it covers.</summary>
    public enum HiveCloudEffect { None, Plague, Bees, HomingBees, Explode, Crimson, Critters, Bounce }

    /// <summary>What the friendly bees of a rocket do on top of their damage.</summary>
    public enum HiveBeeEffect { None, Plague, Explode, Intercept }

    /// <param name="Name">Title of the row.</param>
    /// <param name="Speed">Velocity as a multiple of the weapon's.</param>
    /// <param name="Cloud">Color of the cloud (null: none).</param>
    /// <param name="Debuff">Debuff of the rocket and of its explosion (0: none), for 3 seconds.</param>
    /// <param name="Bees">Friendly bees released by the explosion.</param>
    /// <param name="Blast">Size of the explosion, in pixels.</param>
    public readonly record struct HiveSpec(string Name, float Speed, Color? Cloud = null, int Debuff = 0, int Bees = 0, int Blast = 120,
        HiveCloudEffect Effect = HiveCloudEffect.None, HiveBeeEffect BeeEffect = HiveBeeEffect.None);

    public static class HiveRockets
    {
        // Velocities of the page. [choix] Numbers: the page only gives words
        private const float Zero = 0f, VeryLow = 0.35f, Low = 0.6f, Medium = 1f, High = 1.5f, VeryHigh = 2f, Incredible = 3f;

        private static readonly Color Orange = new(255, 140, 40), Red = new(225, 45, 45), Green = new(90, 210, 70), Purple = new(150, 70, 215), Grey = new(140, 140, 140),
            White = new(235, 235, 235), Yellow = new(250, 220, 60), Blue = new(70, 130, 240), Pink = new(255, 130, 200), Pollen = new(255, 225, 130);

        private static HiveSpec[] specs;

        public static HiveSpec Spec(HiveType type) => (specs ??= Build())[(int)type];

        public static int Count => (specs ??= Build()).Length;

        private static HiveSpec[] Build()
        {
            int plague = ModContent.BuffType<Plague>();
            return new HiveSpec[]
            {
                new("Bee RPG", High, Orange, plague, 8),
                new("Hive Missile", Medium, Red, 0, 3),
                new("Goliath Rocket", Low, Orange, plague),
                new("Hive Bomb", Low, Green, plague, Effect: HiveCloudEffect.Plague),
                new("Bee Bomb", High, Red, plague, 5, BeeEffect: HiveBeeEffect.Plague),
                new("Goliath Bomb", Medium, null, plague),
                new("Hive RPG", Low, Green, plague, Effect: HiveCloudEffect.Bees),
                new("Stinger Rocket", High, null, plague),
                new("Hive Nuke", Low, null, plague, 10, 200),
                new("Goliath RPG", Low, Pollen),
                new("Stinger Ordnance", Medium, Grey, 0, 3),
                new("Plague Mortar", Medium, Green, BuffID.Poisoned, Effect: HiveCloudEffect.Plague),
                new("Bee Ordnance", Zero),
                new("Bee Mortar", Low, null, 0, 6, BeeEffect: HiveBeeEffect.Explode),
                new("Blight Bomb", High, Purple, Effect: HiveCloudEffect.HomingBees),
                new("Stinger Warhead", Medium),
                new("Silver Rocket", Medium),
                new("Goliath Missile", Medium),
                new("Stinger Missile", High),
                new("Blight RPG", Incredible, Green, Blast: 40),
                new("Stinger Nuke", Medium),
                new("Disease Ordnance", Medium, null, BuffID.Venom, 5, BeeEffect: HiveBeeEffect.Plague),
                new("Plague RPG", High, Red, Effect: HiveCloudEffect.Explode),
                new("Hive Mortar", Medium),
                new("Flare Rocket", High, null, ModContent.BuffType<HolyFlames>()),
                new("Stinger RPG", Low),
                new("Goliath Warhead", Low, White),
                new("Bee Warhead", VeryHigh, Yellow),
                new("Disease Bomb", High, Green),
                new("Goliath Mortar", High, Blast: 200),
                new("Pestilent Missile", Medium, Red),
                new("Hive Grenade", High, Purple),
                new("Plague Homing Missile", Medium, null, plague),
                new("Radioactive Rocket", Medium, Green, ModContent.BuffType<SulphuricPoisoning>()),
                new("Hive Rocket", High, null, plague),
                new("Stinger Bomb", VeryLow, Blue),
                new("Stinger Mortar", High, Green, plague, Effect: HiveCloudEffect.Plague),
                new("Tainted Bee RPG", Zero, Red, ModContent.BuffType<Shred>()),
                new("Blight Missile", Medium, Purple),
                new("Plague Rocket", High, Red),
                new("Bee Rocket", Medium, BeeEffect: HiveBeeEffect.Intercept),
                new("Plague Warhead", Low, Orange, plague, Effect: HiveCloudEffect.Plague),
                new("Disease Ordnance", Low, Pink, Effect: HiveCloudEffect.Bounce),
                new("Golgotha", Medium),
                new("Plague Grenade", High),
                new("Pestilent Warhead", Medium, Pink, Effect: HiveCloudEffect.Crimson),
                new("Stinger Grenade", Low, Blue, ModContent.BuffType<AncientAstralBlight>()),
                new("Pestilent Ordnance", Low),
                new("Meteor Rocket", High),
                new("Disease RPG", Medium, Color.Transparent, plague),
                new("Blight Nuke", High, Green, Effect: HiveCloudEffect.Critters),
                new("Bee Missile", Medium, null, BuffID.Oiled),
            };
        }

        /// <summary>A rocket the weapon can fire here: the Hive Mortar is unused, the Silver Rocket or the Goliath Missile depends on the ore of the world.</summary>
        public static bool Available(HiveType type) => type switch
        {
            HiveType.HiveMortar => false,
            HiveType.SilverRocket => WorldGen.SavedOreTiers.Silver != TileID.Tungsten && (Main.hardMode || Main.bloodMoon),
            HiveType.GoliathMissile => WorldGen.SavedOreTiers.Silver == TileID.Tungsten && (Main.hardMode || Main.bloodMoon),
            _ => true
        };
    }
}
