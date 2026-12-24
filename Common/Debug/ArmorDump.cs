using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityMod;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Writes what every armor piece and set of Calamity and of this mod really gives, measured on a player who wears it, during the
    /// self-test: compared with the armor pages of the wiki.
    /// </summary>
    public class ArmorDump : ModSystem
    {
        private static readonly (string name, Func<DamageClass> type)[] Classes =
        {
            ("all", () => DamageClass.Generic), ("melee", () => DamageClass.Melee), ("ranged", () => DamageClass.Ranged), ("magic", () => DamageClass.Magic),
            ("summon", () => DamageClass.Summon), ("rogue", () => ModContent.GetInstance<RogueDamageClass>()), ("throwing", () => DamageClass.Throwing), ("true melee", () => ModContent.GetInstance<TrueMeleeDamageClass>())
        };

        public override void Load() => SelfTest.ExtraChecks.Add(_ => Write());

        private static void Write()
        {
            string folder = Environment.GetEnvironmentVariable("CALFANDOM_DUMP");
            if (string.IsNullOrEmpty(folder))
                return;
            var armor = ModContent.GetContent<ModItem>().Where(i => i.Mod.Name is "CalamityMod" or "CalamityFandom").Select(i => ContentSamples.ItemsByType[i.Type])
                .Where(i => !i.accessory && (i.headSlot > 0 || i.bodySlot > 0 || i.legSlot > 0)).ToList();
            var pieces = new List<object>();
            foreach (Item item in armor.Where(i => i.defense > 0))
            {
                Player player = NewPlayer();
                pieces.Add(new { mod = item.ModItem.Mod.Name, cls = item.ModItem.Name, name = item.Name, item.defense, stats = Measure(player, p => ItemLoader.UpdateEquip(item, p)) });
            }

            var sets = new List<object>();
            var bodies = armor.Where(i => i.bodySlot > 0).ToList();
            var legs = armor.Where(i => i.legSlot > 0).ToList();
            foreach (Item head in armor.Where(i => i.headSlot > 0))
                foreach (Item body in bodies.Where(b => b.ModItem.Mod == head.ModItem.Mod))
                    foreach (Item leg in legs.Where(l => l.ModItem.Mod == head.ModItem.Mod && head.ModItem.IsArmorSet(head, body, l)))
                    {
                        Player player = NewPlayer();
                        player.armor[0] = head.Clone();
                        player.armor[1] = body.Clone();
                        player.armor[2] = leg.Clone();
                        player.head = head.headSlot;
                        player.body = body.bodySlot;
                        player.legs = leg.legSlot;
                        string error = null;
                        SortedDictionary<string, double> stats = null;
                        try
                        {
                            stats = Measure(player, p => ItemLoader.UpdateArmorSet(p, head, body, leg));
                        }
                        catch (Exception e)
                        {
                            error = e.GetType().Name;
                        }
                        sets.Add(new { mod = head.ModItem.Mod.Name, head = head.ModItem.Name, body = body.ModItem.Name, legs = leg.ModItem.Name, name = head.Name, bonus = player.setBonus, stats, error });
                    }
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, $"ingame_armor_{FandomMode.Current}.json"), JsonSerializer.Serialize(new { pieces, sets }));
        }

        private static Player NewPlayer() => new() { whoAmI = Main.maxPlayers, statDefense = Player.DefenseStat.Default };

        /// <summary>Stats that this effect changes: percentages for damage, critical strike chance, speeds; raw numbers for the rest.</summary>
        private static SortedDictionary<string, double> Measure(Player player, Action<Player> effect)
        {
            Dictionary<string, double> before = Read(player);
            effect(player);
            var changed = new SortedDictionary<string, double>();
            foreach (var (stat, value) in Read(player))
                if (Math.Abs(value - before[stat]) > 0.0005)
                    changed[stat] = Math.Round(value - before[stat], 3);
            return changed;
        }

        private static Dictionary<string, double> Read(Player player)
        {
            var calamity = player.Calamity();
            var stats = new Dictionary<string, double>
            {
                ["defense"] = (int)player.statDefense, ["damage reduction"] = player.endurance * 100, ["life regen"] = player.lifeRegen, ["max life"] = player.statLifeMax2,
                ["max mana"] = player.statManaMax2, ["mana cost"] = player.manaCost * 100, ["mana regen"] = player.manaRegenBonus, ["minions"] = player.maxMinions,
                ["sentries"] = player.maxTurrets, ["movement speed"] = player.moveSpeed * 100, ["jump speed"] = player.jumpSpeedBoost, ["aggro"] = player.aggro,
                ["stealth"] = calamity.rogueStealthMax * 100, ["spy velocity"] = calamity.rogueVelocity * 100,
                ["whip range"] = player.whipRangeMultiplier * 100, ["thorns"] = player.thorns * 100, ["mining speed"] = player.pickSpeed * 100, ["fishing"] = player.fishingSkill,
                ["ammo saved"] = (1f - calamity.ammoCost) * 100, ["liquids"] = player.ignoreWater ? 1 : 0, ["lava"] = player.lavaMax, ["gills"] = player.gills ? 1 : 0,
                ["run speed"] = player.maxRunSpeed, ["run acceleration"] = player.runAcceleration * 100, ["wing time"] = player.wingTimeMax
            };
            foreach (var (name, type) in Classes)
            {
                stats[name + " damage"] = (player.GetDamage(type()).Additive - 1f) * 100 + (player.GetDamage(type()).Multiplicative - 1f) * 100;
                stats[name + " crit"] = player.GetCritChance(type());
                stats[name + " speed"] = player.GetAttackSpeed(type()) * 100;
                stats[name + " knockback"] = (player.GetKnockback(type()).Additive - 1f) * 100 + player.GetKnockback(type()).Base;
                stats[name + " armor penetration"] = player.GetArmorPenetration(type());
            }
            for (int buff = 1; buff < player.buffImmune.Length; buff++)
                stats["immune " + Lang.GetBuffName(buff)] = player.buffImmune[buff] ? 1 : 0;
            return stats;
        }
    }
}
