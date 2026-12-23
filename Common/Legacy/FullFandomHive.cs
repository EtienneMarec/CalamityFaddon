using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Projectiles.Hive;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.Weapons.Ranged;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// The Hive in Full Fandom: every shot fires one of the rockets of the page's table instead of Calamity's charged shot (kept in Calamity++).
    /// Rockets: <see cref="HiveRockets"/> and <see cref="HiveRocket"/>. Wiki: The Hive.txt
    /// </summary>
    public class FullFandomHive : GlobalItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is TheHive;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override void SetDefaults(Item item)
        {
            item.channel = false;
            item.noUseGraphic = false;
            item.UseSound = SoundID.Item61;
            // Not the rocket itself: Calamity refuses to fire while one of these is in the air
            item.shoot = ProjectileID.PurificationPowder;
        }

        public override Vector2? HoldoutOffset(int type) => type == ModContent.ItemType<TheHive>() ? new Vector2(-10, 0) : null;

        public override bool CanUseItem(Item item, Player player) => player.GetModPlayer<HivePlayer>().Jam <= 0;

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            HivePlayer hive = player.GetModPlayer<HivePlayer>();
            HiveType rocket = hive.Next();
            // Calamity only consumes ammo while its held launcher is out
            FullFandomRefontes.ConsumeAmmo(player, item, rocket == HiveType.StingerOrdnance ? 0.5f : 0f);
            Projectile.NewProjectile(source, position, velocity * HiveRockets.Spec(rocket).Speed, ModContent.ProjectileType<HiveRocket>(), damage, knockback, player.whoAmI, (float)rocket);
            hive.Fired(rocket);
            return false;
        }

        private static void Check(Debug.SelfTest test)
        {
            Item hive = ContentSamples.ItemsByType[ModContent.ItemType<TheHive>()];
            test.Expect(hive.useAmmo == AmmoID.Rocket && !hive.channel && !hive.noUseGraphic, "The Hive: fires rockets directly");
            test.Expect(HiveRockets.Count == Enum.GetValues<HiveType>().Length && HiveRockets.Count == 52, "The Hive: one entry per row of the page");
            string[] wrong = Enum.GetValues<HiveType>().Where(t => !Matches(t)).Select(t => t.ToString()).ToArray();
            test.Expect(wrong.Length == 0, "The Hive: rows out of order: " + string.Join(", ", wrong));
            int available = Enum.GetValues<HiveType>().Count(HiveRockets.Available);
            test.Expect(available is 49 or 50, $"The Hive: {available} rockets available");

            // Every rocket flies and explodes without an error
            foreach (HiveType type in Enum.GetValues<HiveType>())
            {
                int index = Projectile.NewProjectile(new EntitySource_Misc("SelfTest"), new Vector2(Main.spawnTileX, Main.spawnTileY - 40) * 16f, Vector2.UnitX, ModContent.ProjectileType<HiveRocket>(),
                    10, 1f, Main.myPlayer, (float)type);
                Projectile rocket = Main.projectile[index];
                test.Expect(rocket.active && rocket.ModProjectile is HiveRocket { Kind: var kind } && kind == type, $"The Hive: {type} fired");
                rocket.ModProjectile.AI();
                rocket.active = false;
            }
            HiveSystem.BeeWarheads = 0;
        }

        private static bool Matches(HiveType type) => type == HiveType.PinkDiseaseOrdnance
            ? HiveRockets.Spec(type).Name == "Disease Ordnance"
            : HiveRockets.Spec(type).Name.Replace(" ", "") == type.ToString();
    }

    /// <summary>State of The Hive for a player: last rockets (echoes), jam, lock of the Plague Warhead.</summary>
    public class HivePlayer : ModPlayer
    {
        /// <summary>The last three rockets, oldest first.</summary>
        public readonly List<HiveType> Previous = new();

        /// <summary>Rocket chosen with /wikihive (tests).</summary>
        public HiveType? Forced;

        public int Jam;

        // [choix] "Permanently": until the player leaves the world
        private bool locked;

        public HiveType Next()
        {
            if (Forced is HiveType forced)
                return forced;
            if (locked)
                return HiveType.PlagueWarhead;
            return Main.rand.Next(Enum.GetValues<HiveType>().Where(HiveRockets.Available).ToArray());
        }

        public void Fired(HiveType rocket)
        {
            if (rocket == HiveType.PlagueWarhead && Forced is null)
                locked = true;
            if (rocket == HiveType.BlightMissile)
            {
                Jam = 120;
                SoundEngine.PlaySound(SoundID.Item149, Player.Center);
            }
            // An echo does not repeat another echo
            if (rocket == HiveType.PestilentOrdnance)
                return;
            Previous.Add(rocket);
            if (Previous.Count > 3)
                Previous.RemoveAt(0);
        }

        public override void OnEnterWorld()
        {
            locked = false;
            Previous.Clear();
        }

        public override void PostUpdate()
        {
            if (Jam > 0)
                Jam--;
        }

        public override void ModifyLuck(ref float luck)
        {
            // Pink clouds. [choix] 0.1, half of a Lesser Luck Potion... in reverse
            if (Player.ownedProjectileCounts[ModContent.ProjectileType<HiveCloud>()] > 0 && Main.projectile.Any(p => p.active && p.ModProjectile is HiveCloud { Effect: HiveCloudEffect.Bounce }))
                luck -= 0.1f;
        }
    }

    /// <summary>Count of Bee Warheads fired in the world (each one makes friendly bees 0.02% faster), enemy bees and biome spread.</summary>
    public class HiveSystem : ModSystem
    {
        private const int MaxEnemyBees = 20;

        public static int BeeWarheads;

        public static float BeeSpeed => BeeWarheads * 0.0002f;

        public override void ClearWorld() => BeeWarheads = 0;

        public override void SaveWorldData(TagCompound tag)
        {
            if (BeeWarheads > 0)
                tag["beeWarheads"] = BeeWarheads;
        }

        public override void LoadWorldData(TagCompound tag) => BeeWarheads = tag.GetInt("beeWarheads");

        public override void NetSend(BinaryWriter writer) => writer.Write(BeeWarheads);

        public override void NetReceive(BinaryReader reader) => BeeWarheads = reader.ReadInt32();

        public static bool IsEnemyBee(NPC npc) => npc.type is NPCID.Bee or NPCID.BeeSmall;

        /// <summary>Enemy bee next to a rocket; <paramref name="pestilent"/>: the kind that the bees of the Bee Rocket intercept.</summary>
        public static void EnemyBee(Projectile rocket, bool pestilent)
        {
            if (Main.npc.Count(n => n.active && IsEnemyBee(n)) >= MaxEnemyBees)
                return;
            int bee = NPC.NewNPC(rocket.GetSource_FromThis(), (int)rocket.Center.X, (int)rocket.Center.Y, Main.rand.NextBool() ? NPCID.Bee : NPCID.BeeSmall);
            if (bee < Main.maxNPCs)
                Main.npc[bee].GetGlobalNPC<HiveNPC>().Pestilent = pestilent;
        }

        /// <summary>Spreads a biome around an explosion. [choix] Three blocks, like the splash of an Unholy Water.</summary>
        public static void Convert(Vector2 center, int conversion)
        {
            Point tile = center.ToTileCoordinates();
            WorldGen.Convert(tile.X, tile.Y, conversion, 3);
        }
    }

    /// <summary>Pollen on an enemy: friendly bees deal 25% more damage to it; plague pollen also draws the enemy bees to its side.</summary>
    public class HiveNPC : GlobalNPC
    {
        public const int PollenTime = 300;

        public int Pollen;
        public int PlaguePollen;
        public bool Pestilent;

        public override bool InstancePerEntity => true;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public void Pollinate(bool plague)
        {
            if (plague)
                PlaguePollen = PollenTime;
            else
                Pollen = PollenTime;
        }

        public override void PostAI(NPC npc)
        {
            if (Pollen > 0)
                Pollen--;
            if (PlaguePollen > 0)
                PlaguePollen--;
            if ((Pollen > 0 || PlaguePollen > 0) && Main.rand.NextBool(4))
                Dust.NewDustDirect(npc.position, npc.width, npc.height, PlaguePollen > 0 ? DustID.GreenTorch : DustID.YellowTorch, 0f, 0f, 100, default, 1.2f).noGravity = true;
            if (PlaguePollen <= 0)
                return;
            foreach (NPC bee in Main.ActiveNPCs)
                if (HiveSystem.IsEnemyBee(bee) && bee.WithinRange(npc.Center, 600f) && !bee.WithinRange(npc.Center, 60f))
                    bee.velocity += bee.DirectionTo(npc.Center) * 0.25f;
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (PlaguePollen > 0 && Main.npc.Any(n => n.active && HiveSystem.IsEnemyBee(n) && n.WithinRange(npc.Center, 160f)))
                modifiers.Knockback *= 0.5f;
        }
    }

    /// <summary>Friendly bees: effects of the rocket that released them, pollen, speed of the Bee Warheads.</summary>
    public class HiveBee : GlobalProjectile
    {
        private HiveBeeEffect effect;

        public override bool InstancePerEntity => true;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => IsBee(entity);

        public static bool IsBee(Projectile projectile) => projectile.type is ProjectileID.Bee or ProjectileID.GiantBee;

        /// <summary>Friendly bees around a projectile (a third of its damage, like Calamity's old rockets); on the owner's side only.</summary>
        public static void Release(Projectile from, int count, HiveBeeEffect effect)
        {
            Player owner = Main.player[from.owner];
            for (int i = 0; i < count; i++)
            {
                Projectile bee = Projectile.NewProjectileDirect(from.GetSource_FromThis(), from.Center, Main.rand.NextVector2Circular(4f, 4f), owner.beeType(),
                    owner.beeDamage(Math.Max(1, from.damage / 3)), owner.beeKB(0f), from.owner);
                bee.penetrate = 2;
                bee.DamageType = DamageClass.Ranged;
                bee.GetGlobalProjectile<HiveBee>().effect = effect;
            }
        }

        public override void PostAI(Projectile projectile)
        {
            projectile.position += projectile.velocity * HiveSystem.BeeSpeed;
            NPC target = null;
            float best = 600f;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                HiveNPC hive = npc.GetGlobalNPC<HiveNPC>();
                bool wanted = hive.Pollen > 0 || hive.PlaguePollen > 0 || effect == HiveBeeEffect.Intercept && hive.Pestilent;
                float distance = projectile.Distance(npc.Center);
                if (!wanted || distance >= best || !npc.CanBeChasedBy(projectile))
                    continue;
                best = distance;
                target = npc;
            }
            if (target != null)
                projectile.velocity = Vector2.Lerp(projectile.velocity, projectile.DirectionTo(target.Center) * 7f, 0.08f);
        }

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.GetGlobalNPC<HiveNPC>().Pollen > 0)
                modifiers.SourceDamage *= 1.25f;
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (effect == HiveBeeEffect.Plague || target.GetGlobalNPC<HiveNPC>().PlaguePollen > 0)
                target.AddBuff(ModContent.BuffType<Plague>(), 180);
        }

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            if (effect == HiveBeeEffect.Explode && projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, Vector2.Zero, ModContent.ProjectileType<HiveBlast>(), projectile.damage, 1f, projectile.owner);
        }
    }
}
