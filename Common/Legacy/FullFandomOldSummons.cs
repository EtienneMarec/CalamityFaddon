using System;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Buffs.Summon;
using CalamityFandom.Content.Legacy.Projectiles;
using CalamityMod;
using CalamityMod.Items.Weapons.Summon;
using CalamityMod.Projectiles.Healing;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Summon weapons whose page describes another version: Full Fandom only, same rule as <see cref="FullFandomOldShots"/>.
    /// - Wiki: Sun God Staff.txt — a single spirit above the head of the player (Calamity made it a minion that grows with the slots).
    /// - Wiki: Infected Remote.txt — takes all the remaining minion slots, stronger with more slots (Calamity: always 3 slots).
    /// - Wiki: Cadaverous Carrion.txt — geyser that fires homing crosses (Calamity: head of the Old Duke).
    /// - Wiki: Temporal Umbrella.txt — one magic hat for 8 minion slots, which releases random tools (Calamity: a set of tools for 5 slots).
    /// </summary>
    public class FullFandomOldSummons : GlobalItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is VengefulSunStaff or InfectedRemote or CadaverousCarrion or TemporalUmbrella;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.StaffMinionSlotsRequired[ModContent.ItemType<InfectedRemote>()] = 1f;
            ItemID.Sets.StaffMinionSlotsRequired[ModContent.ItemType<TemporalUmbrella>()] = LegacyMagicHat.Slots;
        }

        public override void SetDefaults(Item item)
        {
            switch (item.ModItem)
            {
                case VengefulSunStaff:
                    item.shoot = ModContent.ProjectileType<LegacySolarGod>();
                    item.buffType = ModContent.BuffType<LegacySolarGodBuff>();
                    break;
                case InfectedRemote:
                    item.useTime = item.useAnimation = 19;
                    break;
                case CadaverousCarrion:
                    item.shoot = ModContent.ProjectileType<CarrionGeyser>();
                    break;
                case TemporalUmbrella:
                    item.shoot = ModContent.ProjectileType<LegacyMagicHat>();
                    item.buffType = ModContent.BuffType<LegacyMagicHatBuff>();
                    break;
            }
        }

        public override bool CanUseItem(Item item, Player player) => item.ModItem switch
        {
            VengefulSunStaff => player.ownedProjectileCounts[item.shoot] <= 0,
            InfectedRemote => FreeSlots(player) >= 1,
            TemporalUmbrella => player.ownedProjectileCounts[item.shoot] <= 0 && player.maxMinions >= LegacyMagicHat.Slots,
            _ => true,
        };

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            switch (item.ModItem)
            {
                case CadaverousCarrion:
                    player.FindSentryRestingSpot(type, out int floorX, out int floorY, out _);
                    Vector2 ground = new(floorX, floorY - ContentSamples.ProjectilesByType[type].height * 0.5f);
                    Projectile.NewProjectileDirect(source, ground, Vector2.Zero, type, damage, knockback, player.whoAmI).originalDamage = item.damage;
                    player.UpdateMaxTurrets();
                    return false;
                case VengefulSunStaff or TemporalUmbrella:
                    player.AddBuff(item.buffType, 2);
                    Projectile.NewProjectileDirect(source, player.Center - Vector2.UnitY * 60f, Vector2.Zero, type, damage, knockback, player.whoAmI).originalDamage = item.damage;
                    return false;
            }
            player.AddBuff(item.buffType, 2);
            int slots = Math.Max(1, FreeSlots(player));
            float power = Power(slots);
            Projectile elemental = Projectile.NewProjectileDirect(source, player.ClampedMouseWorld(), Vector2.Zero, type, (int)(damage * power), knockback, player.whoAmI);
            elemental.originalDamage = (int)(item.damage * power);
            elemental.minionSlots = slots;
            return false;
        }

        /// <summary>Whole minion slots left, counted from the projectiles: <see cref="Player.slotsMinions"/> is one frame late.</summary>
        internal static int FreeSlots(Player player)
        {
            float used = 0f;
            foreach (Projectile projectile in Main.ActiveProjectiles)
                if (projectile.owner == player.whoAmI && projectile.minion)
                    used += projectile.minionSlots;
            return (int)(player.maxMinions - used);
        }

        /// <summary>[choix] The page gives no rate: its damage up to the 3 slots of Calamity, then the same damage per slot.</summary>
        internal static float Power(int slots) => Math.Max(1f, slots / InfectedRemote.MinionSlotRequirement);

        private static void Check(Debug.SelfTest test)
        {
            Item staff = ContentSamples.ItemsByType[ModContent.ItemType<VengefulSunStaff>()], remote = ContentSamples.ItemsByType[ModContent.ItemType<InfectedRemote>()];
            test.Expect(staff.shoot == ModContent.ProjectileType<LegacySolarGod>() && staff.damage == 210, $"Sun God Staff: spirit of the page ({staff.damage})");
            test.Expect(Power(1) == 1f && Power(3) == 1f && Power(9) == 3f, "Infected Remote: stronger with more minion slots");

            // The empty player of the server has no data: a new one takes its place for the test
            Player saved = Main.player[Main.myPlayer], player = Main.player[Main.myPlayer] = new Player { whoAmI = Main.myPlayer };
            bool[] before = Main.projectile.Select(p => p.active).ToArray();
            player.Center = new Vector2(3200f, 3200f);
            player.maxMinions = 6;
            ItemLoader.Shoot(new Item(remote.type), player, new EntitySource_ItemUse_WithAmmo(player, remote, 0), player.Center, Vector2.Zero, remote.shoot, remote.damage, 1f);
            Projectile elemental = Main.projectile.Where((p, i) => i < before.Length && p.active && !before[i]).FirstOrDefault(p => p.type == remote.shoot);
            float slots = elemental?.minionSlots ?? 0f;
            int power = elemental?.originalDamage ?? 0, left = FreeSlots(player);

            // The hat picks a tool every 5 frames when an enemy is near, and a hammer turns toward it
            NPC prey = Main.npc[NPC.NewNPC(new EntitySource_WorldEvent(), (int)player.Center.X + 300, (int)player.Center.Y, NPCID.Zombie)];
            player.active = true;
            player.AddBuff(ModContent.BuffType<LegacyMagicHatBuff>(), 60);
            Projectile hat = Projectile.NewProjectileDirect(new EntitySource_WorldEvent(), player.Center, Vector2.Zero, ModContent.ProjectileType<LegacyMagicHat>(), 151, 1f, player.whoAmI);
            for (int i = 0; i < 20; i++)
                hat.ModProjectile.AI();
            int tools = Main.projectile.Count(p => p.active && p.ModProjectile is MagicTool);
            Projectile hammer = Projectile.NewProjectileDirect(new EntitySource_WorldEvent(), player.Center, new Vector2(0f, -10f), ModContent.ProjectileType<LegacyMagicHammer>(), 151, 1f, player.whoAmI);
            for (int i = 0; i < 60; i++)
                hammer.ModProjectile.AI();
            float turned = hammer.velocity.X;
            prey.active = false;

            foreach (Projectile projectile in Main.projectile.Where((p, i) => i < before.Length && p.active && !before[i]).ToArray())
                projectile.active = false;
            Main.player[Main.myPlayer] = saved;
            test.Expect(ContentSamples.ItemsByType[ModContent.ItemType<CadaverousCarrion>()].shoot == ModContent.ProjectileType<CarrionGeyser>(), "Cadaverous Carrion: geyser of the page");
            test.Expect(hat.minionSlots == 8f && tools == 4 && turned > 8f, $"Temporal Umbrella: 8 slots ({hat.minionSlots}), {tools} tools in 20 frames, the hammer turns to the enemy ({turned:0.#})");
            test.Expect(slots == 6f && left == 0 && power == remote.damage * 2, $"Infected Remote: takes the 6 free slots ({slots}, {left} left, {power} damage)");
        }
    }

    /// <summary>Wiki: Rare Elemental in a Bottle.txt — its healing orbs restore 15 health (Calamity: 10). Full Fandom only.</summary>
    public class RareElementalOrbs : GlobalProjectile
    {
        internal const int Healing = 15;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => lateInstantiation && entity.ModProjectile is CactusHealOrb;

        public override bool PreAI(Projectile projectile)
        {
            // Same contact as Calamity, one step earlier: the orb is gone before it heals its own amount
            Player player = Main.player[projectile.owner];
            if (projectile.Distance(player.Center) < 50f && projectile.Hitbox.Intersects(player.Hitbox))
            {
                if (projectile.owner == Main.myPlayer && !player.moonLeech)
                    player.Heal(Healing);
                projectile.Kill();
            }
            return projectile.active;
        }
    }
}
