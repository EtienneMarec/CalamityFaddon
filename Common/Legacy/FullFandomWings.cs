using System;
using System.Collections.Generic;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityMod.Buffs.StatBuffs;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Accessories.Wings;
using CalamityMod.Items.Armor.Empyrean;
using CalamityMod.Projectiles.Rogue;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Wings of Calamity in Full Fandom: flight time, speed and acceleration of their page (WikiData/wings.json, tools/gen_wings.py),
    /// and the bonuses they gave with a full armor set, which Calamity removed since.
    /// Calamity++ keeps the wings of Calamity. Tooltips: WikiData/tooltips.json.
    /// - Wiki: Aureate Booster.txt, Celestial Tracers.txt, Drew's Wings.txt, Elysian Tracers.txt, Elysian Wings.txt, Exodus Wings.txt
    /// - Wiki: Hadal Mantle.txt, Hadarian Wings.txt, Silva Wings.txt, Skyline Wings.txt, Soul of Cryogen.txt, Starlight Wings.txt
    /// - Wiki: Tarragon Wings.txt
    /// </summary>
    public class FullFandomWings : GlobalItem
    {
        public class Data
        {
            public int Flight { get; set; }
            public float Speed { get; set; }
            public float Acceleration { get; set; }
            public string Vertical { get; set; }
        }

        private class WingsFile
        {
            public Dictionary<string, Data> Full { get; set; } = new();
        }

        /// <summary>Highest rising speed (times the jump speed) behind the wiki's words, from the old Calamity.</summary>
        private static readonly Dictionary<string, float> MaxAscent = new() { ["good"] = 2.5f, ["great"] = 3f, ["excellent"] = 3.25f };

        private static readonly Dictionary<int, float> Ascents = new();
        private static readonly Dictionary<int, Action<Player>> Effects = new();

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void SetStaticDefaults()
        {
            Effects[ModContent.ItemType<SkylineWings>()] = player => WithSet(player, "Aerospec", () => player.jumpSpeedBoost += 0.5f);
            Effects[ModContent.ItemType<AureateBooster>()] = player => WithSet(player, "Reaver", () => player.moveSpeed += 0.1f);
            Effects[ModContent.ItemType<StarlightWings>()] = player => WithSet(player, "Daedalus", () =>
            {
                player.GetDamage(DamageClass.Generic) += 0.05f;
                player.GetCritChance(DamageClass.Generic) += 5;
            });
            Effects[ModContent.ItemType<HadalMantle>()] = player => WithSet(player, "Hydrothermic", () => player.GetDamage(DamageClass.Generic) += 0.05f);
            Effects[ModContent.ItemType<HadarianWings>()] = player => WithSet(player, "Astral", () =>
            {
                player.moveSpeed += 0.1f;
                player.jumpSpeedBoost += 0.5f;
            });
            Effects[ModContent.ItemType<TarragonWings>()] = player => WithSet(player, "Tarragon", () =>
            {
                player.statDefense += 15;
                player.lifeRegen += 2;
            });
            Effects[ModContent.ItemType<SilvaWings>()] = player => WithSet(player, "Silva", () => player.GetModPlayer<WingsPlayer>().SilvaHeal = true);
            Effects[ModContent.ItemType<ExodusWings>()] = player => WithSet(player, "Empyrean", () => Exodus(player));
            Effects[ModContent.ItemType<SoulofCryogen>()] = player =>
            {
                player.GetDamage(DamageClass.Generic) += 0.07f;
                player.GetModPlayer<WingsPlayer>().SoulBurn = true;
            };
            Effects[ModContent.ItemType<ElysianWings>()] = player =>
            {
                player.moveSpeed += 0.15f;
                player.lavaMax += 240;
            };

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var file = JsonSerializer.Deserialize<WingsFile>(Mod.GetFileBytes("WikiData/wings.json"), options);
            Mod calamity = ModContent.GetInstance<CalamityMod.CalamityMod>();
            int found = 0;
            foreach ((string name, Data data) in file.Full)
            {
                int slot = EquipLoader.GetEquipSlot(calamity, name, EquipType.Wings);
                if (slot <= 0 || !calamity.TryFind(name, out ModItem item))
                    continue;
                WingStats old = ArmorIDs.Wing.Sets.Stats[slot];
                ArmorIDs.Wing.Sets.Stats[slot] = new WingStats(data.Flight, data.Speed, data.Acceleration, old.HasDownHoverStats,
                    old.DownHoverSpeedOverride, old.DownHoverAccelerationMult);
                if (MaxAscent.TryGetValue(data.Vertical, out float ascent))
                    Ascents[item.Type] = ascent;
                found++;
            }

            SelfTest.ExtraChecks.Add(test =>
            {
                test.Expect(found == file.Full.Count, $"wiki wings: {found}/{file.Full.Count} Calamity wings found");
                WingStats stats = ArmorIDs.Wing.Sets.Stats[ContentSamples.ItemsByType[ModContent.ItemType<WingsofRebirth>()].wingSlot];
                test.Expect(stats.FlyTime == 361 && stats.AccRunSpeedOverride == 12f, $"Drew's Wings: flight {stats.FlyTime}, speed {stats.AccRunSpeedOverride}");
                // A new player has a defense multiplier of 0 until its first update
                var player = new Player { statDefense = Player.DefenseStat.Default };
                player.armor[0] = new Item(ModContent.ItemType<CalamityMod.Items.Armor.Tarragon.TarragonHeadMelee>());
                player.armor[1] = new Item(ModContent.ItemType<CalamityMod.Items.Armor.Tarragon.TarragonBreastplate>());
                int before = player.statDefense;
                Effects[ModContent.ItemType<TarragonWings>()](player);
                test.Expect(player.statDefense == before, "Tarragon Wings: no bonus without the leggings");
                player.armor[2] = new Item(ModContent.ItemType<CalamityMod.Items.Armor.Tarragon.TarragonLeggings>());
                Effects[ModContent.ItemType<TarragonWings>()](player);
                test.Expect(player.statDefense == before + 15 && player.lifeRegen == 2, $"Tarragon Wings: {(int)player.statDefense - before} defense with the armor");
            });
        }

        public override void Unload()
        {
            Ascents.Clear();
            Effects.Clear();
        }

        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            if (Effects.TryGetValue(item.type, out var effect))
                effect(player);
        }

        public override void VerticalWingSpeeds(Item item, Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            // Up (Aureate Booster) and down (Hadarian Wings) keep the movement of the wings themselves
            if (item.wingSlot > 0 && !player.TryingToHoverUp && !player.TryingToHoverDown && Ascents.TryGetValue(item.type, out float ascent))
                maxAscentMultiplier = ascent;
        }

        private static void WithSet(Player player, string prefix, Action bonus)
        {
            for (int i = 0; i < 3; i++)
                if (player.armor[i].ModItem is not { Mod.Name: "CalamityMod" } piece || !piece.Name.StartsWith(prefix, StringComparison.Ordinal))
                    return;
            bonus();
        }

        /// <summary>The page's 5% replaces Calamity's permanent Empyrean Wrath; the armor still gives it on hit and at low life.</summary>
        private static void Exodus(Player player)
        {
            int wrath = player.FindBuffIndex(ModContent.BuffType<EmpyreanWrath>());
            if (wrath >= 0 && player.buffTime[wrath] <= 2 && player.statLife > (int)(player.statLifeMax2 * EmpyreanMask.PermanentWrathHealthRatio))
                player.DelBuff(wrath);
            player.GetDamage<ThrowingDamageClass>() += 0.05f;
            player.GetCritChance<ThrowingDamageClass>() += 5;
        }
    }

    /// <summary>Soul of Cryogen: "icicle shards [...] dealing 25 base damage" (32 in Calamity).</summary>
    public class CryogenShards : GlobalProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ModContent.ProjectileType<FrostShardFriendly>();

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is IEntitySource_WithStatsFromItem { Item: { } item } && item.type == ModContent.ItemType<SoulofCryogen>())
                projectile.damage = (int)Math.Round(projectile.damage * 25 / 32f);
        }
    }

    /// <summary>
    /// Silva Wings: "healed to 50% of their max life when the Silva revive procs".
    /// Soul of Cryogen: melee attacks inflict Frostburn, 25% for 6 seconds, 37.5% for 4 and 37.5% for 2.
    /// </summary>
    public class WingsPlayer : ModPlayer
    {
        public bool SilvaHeal, SoulBurn;
        private bool reviving;

        public override void ResetEffects() => SilvaHeal = SoulBurn = false;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (SoulBurn && hit.DamageType.CountsAsClass(DamageClass.Melee))
                target.AddBuff(BuffID.Frostburn, 60 * (Main.rand.NextBool(4) ? 6 : Main.rand.NextBool() ? 4 : 2));
        }

        public override void PostUpdateMiscEffects()
        {
            CalamityPlayer calamity = Player.Calamity();
            bool revived = calamity.hasSilvaEffect && !reviving;
            reviving = calamity.hasSilvaEffect;
            int missing = Player.statLifeMax2 / 2 - Player.statLife;
            if (revived && SilvaHeal && missing > 0 && Player.whoAmI == Main.myPlayer)
                Player.Heal(missing);
        }
    }
}
