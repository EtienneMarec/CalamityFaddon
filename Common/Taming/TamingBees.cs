using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// Queen Bee: "Bring 100 bees into a hive biome. Upon doing so, Queen Bee will spawn, and will instantly be tamed".
    /// [validé 31/10] Small enemy bees and the player's bees count (Bee Gun, Beenade, Bee's Knees, Hive
    /// Pack...). [choix] 100 bees at the same time within 100 blocks of a player who is in a hive (ZoneHive).
    /// [validé 31/10] Calamity++ (Balance/taming.json): 40 bees, and only the small bees released by broken hive
    /// blocks and falling hanging hives (neither the player's nor the Queen Bee's); tools
    /// (pickaxes, axes, hammers, drills) do not hurt them, otherwise they get killed while digging.
    /// </summary>
    public static class TamingBees
    {
        /// <summary>Bees to gather: 100 according to the page; Calamity++: 40.</summary>
        public static int Goal = 100;
        /// <summary>Calamity++: only bees from hives (blocks and hanging hives).</summary>
        public static bool HiveOnly;
        public const string Key = "Queen Bee";
        private const float Range = 1600f;

        public static bool IsBee(Projectile p) => p.type is ProjectileID.Bee or ProjectileID.GiantBee;

        public static bool InHive(Vector2 position)
        {
            Point tile = position.ToTileCoordinates();
            return WorldGen.InWorld(tile.X, tile.Y) && Main.tile[tile.X, tile.Y].WallType is WallID.HiveUnsafe or WallID.Hive;
        }

        /// <summary>Bees around a player in a hive (0 if they are not in one).</summary>
        public static int CountAround(Player player)
        {
            if (!player.active || player.dead || !player.ZoneHive)
                return 0;
            int count = 0;
            foreach (var n in Main.ActiveNPCs)
                if (n.type is NPCID.Bee or NPCID.BeeSmall && n.WithinRange(player.Center, Range) && (!HiveOnly || n.GetGlobalNPC<HiveBee>().FromHive))
                    count++;
            if (!HiveOnly)
                foreach (var p in Main.ActiveProjectiles)
                    if (IsBee(p) && p.WithinRange(player.Center, Range))
                        count++;
            return count;
        }
    }

    /// <summary>
    /// Small enemy bee out of a hive: from a broken hive block (the game releases 1 or 2 half the time, when
    /// the block does not turn into honey) or from a falling hanging hive (2 to 5). Tools do not hurt it.
    /// </summary>
    public class HiveBee : GlobalNPC
    {
        public bool FromHive;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type is NPCID.Bee or NPCID.BeeSmall;

        public override void OnSpawn(NPC npc, IEntitySource source) =>
            FromHive = source is EntitySource_TileBreak || source is EntitySource_Parent { Entity: Projectile { type: ProjectileID.BeeHive } };

        public override void SendExtraAI(NPC npc, Terraria.ModLoader.IO.BitWriter bitWriter, System.IO.BinaryWriter binaryWriter) =>
            bitWriter.WriteBit(FromHive);

        public override void ReceiveExtraAI(NPC npc, Terraria.ModLoader.IO.BitReader bitReader, System.IO.BinaryReader binaryReader) =>
            FromHive = bitReader.ReadBit();

        private static bool IsTool(Item item) => item.pick > 0 || item.axe > 0 || item.hammer > 0;

        public override bool? CanBeHitByItem(NPC npc, Player player, Item item) =>
            TamingBees.HiveOnly && FromHive && IsTool(item) ? false : null;

        // Drills and chainsaws: held projectiles of the tool
        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile) =>
            TamingBees.HiveOnly && FromHive && projectile.aiStyle == ProjAIStyleID.Drill ? false : null;
    }

    /// <summary>
    /// [validé 31/10] In a hive (hive wall behind the bee, or owner in the biome), the player's bees
    /// bounce off blocks without losing penetration (instead of dying at the 3rd bounce). [choix] They also
    /// live 15 s there instead of 2.5 s, so that 100 can be gathered.
    /// </summary>
    public class HiveBeeProjectile : GlobalProjectile
    {
        private const int HiveLifetime = 3600;

        public override bool InstancePerEntity => true;
        private bool extended;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => TamingBees.IsBee(entity);

        private static bool InHive(Projectile projectile) =>
            TamingBees.InHive(projectile.Center) || Main.player[projectile.owner].ZoneHive;

        public override void AI(Projectile projectile)
        {
            if (!extended && InHive(projectile))
            {
                extended = true;
                projectile.timeLeft = System.Math.Max(projectile.timeLeft, HiveLifetime);
            }
        }

        public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
        {
            if (!InHive(projectile))
                return true;
            if (projectile.velocity.X != oldVelocity.X)
                projectile.velocity.X = -oldVelocity.X;
            if (projectile.velocity.Y != oldVelocity.Y)
                projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }
    }

    /// <summary>
    /// Bee count above the player in a hive: [validé 31/10] at each step of 5 reached (5, 10, 15...),
    /// instead of every second. During the Queen Bee's rest, the step shows the time left.
    /// </summary>
    public class TamingBeesPlayer : ModPlayer
    {
        private int shownStep;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Main.GameUpdateCount % 10 != 0 || TamingSystem.Untamable.Contains(TamingBees.Key))
                return;
            int count = TamingBees.CountAround(Player);
            int step = System.Math.Min(count, TamingBees.Goal) / 5;
            if (step > shownStep)
            {
                string text = TamingSystem.QueenBeeRest > 0
                    ? Language.GetTextValue("Mods.CalamityFandom.Taming.BeesResting", (TamingSystem.QueenBeeRest + 3599) / 3600)
                    : Language.GetTextValue("Mods.CalamityFandom.Taming.Bees", step * 5, TamingBees.Goal);
                CombatText.NewText(Player.Hitbox, Color.Gold, text);
            }
            shownStep = step;
        }
    }
}
