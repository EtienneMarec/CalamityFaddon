using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityFandom.Common.Legacy;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Cooldowns;
using CalamityMod.Items.Armor.FathomSwarmer;
using CalamityMod.Items.Armor.Hydrothermic;
using CalamityMod.Items.Armor.Reaver;
using CalamityMod.Items.Armor.Silva;
using CalamityMod.Items.Armor.Tarragon;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.WikiData
{
    /// <summary>
    /// Full Fandom: the armor of Calamity gives what its wiki page says. Numbers and texts: WikiData/armor.json (tools/gen_armor.py), added to
    /// what Calamity gives; effects with a condition: <see cref="FullFandomArmorPlayer"/>. Calamity++ keeps the armor of Calamity.
    /// </summary>
    public class WikiArmor : GlobalItem
    {
        private class Entry
        {
            public int? Defense { get; set; }
            public Dictionary<string, float> Stats { get; set; } = new();
            public string Text { get; set; }
        }

        private class ArmorFile
        {
            public Dictionary<string, Entry> Full { get; set; } = new();
            public Dictionary<string, Entry> FullSets { get; set; } = new();
        }

        private static ArmorFile file;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem is { Mod.Name: "CalamityMod" } && !entity.accessory;

        public override void Load()
        {
            file = JsonSerializer.Deserialize<ArmorFile>(Mod.GetFileBytes("WikiData/armor.json"), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            SelfTest.ExtraChecks.Add(Check);
        }

        public override void SetStaticDefaults()
        {
            // Values that Calamity reads while the set is worn
            TarragonHeadRogue.CritsToActivateImmunity = 25;
            TarragonHeadRogue.ImmunityDuration = CalamityUtils.SecondsToFrames(3);
            TarragonHeadRogue.ImmunityCooldown = CalamityUtils.SecondsToFrames(27); // 30 seconds with the immunity
            SilvaArmor.ReviveDuration = CalamityUtils.SecondsToFrames(8);
            HydrothermicHeadRogue.VolleyCooldown = CalamityUtils.SecondsToFrames(2.5f);
            FathomSwarmerVisage.SetBonusSubmergedSummonDamageBoost = 0.3f;
            FathomSwarmerVisage.SetBonusSubmergedDefenseBoost = 0;
            FathomSwarmerVisage.SetBonusSubmergedRegenBoost = 0;
            ReaverHeadExplore.PlacementSpeedBoost = 0.2f;
        }

        public override void Unload()
        {
            file = null;
            TarragonHeadRogue.CritsToActivateImmunity = 50;
            TarragonHeadRogue.ImmunityDuration = CalamityUtils.SecondsToFrames(2.5f);
            TarragonHeadRogue.ImmunityCooldown = CalamityUtils.SecondsToFrames(25);
            SilvaArmor.ReviveDuration = CalamityUtils.SecondsToFrames(5);
            HydrothermicHeadRogue.VolleyCooldown = CalamityUtils.SecondsToFrames(2);
            FathomSwarmerVisage.SetBonusSubmergedSummonDamageBoost = 0.2f;
            FathomSwarmerVisage.SetBonusSubmergedDefenseBoost = 10;
            FathomSwarmerVisage.SetBonusSubmergedRegenBoost = 5;
            ReaverHeadExplore.PlacementSpeedBoost = 0.5f;
        }

        public override void SetDefaults(Item item)
        {
            if (file.Full.TryGetValue(item.ModItem.Name, out Entry entry) && entry.Defense is int defense)
                item.defense = defense;
        }

        public override void UpdateEquip(Item item, Player player)
        {
            if (file.Full.TryGetValue(item.ModItem.Name, out Entry entry))
                Apply(player, entry.Stats);
            player.GetModPlayer<FullFandomArmorPlayer>().Pieces.Add(item.ModItem.Name);
        }

        public override string IsArmorSet(Item head, Item body, Item legs) =>
            head.ModItem is { Mod.Name: "CalamityMod" } piece && file.FullSets.ContainsKey(piece.Name) && piece.IsArmorSet(head, body, legs) ? piece.Name : "";

        public override void UpdateArmorSet(Player player, string set)
        {
            if (!file.FullSets.TryGetValue(set, out Entry entry))
                return;
            Apply(player, entry.Stats);
            player.GetModPlayer<FullFandomArmorPlayer>().Set = set;
            if (entry.Text != null)
                player.setBonus = entry.Text.Replace("<Armor Set Bonus>", Key(CalamityKeybinds.ArmorSetBonusHotKey)).Replace("<God Slayer Dash>", Key(CalamityKeybinds.GodSlayerDashHotKey));
        }

        private static string Key(ModKeybind key) => Main.dedServ || key == null ? "" : key.TooltipHotkeyString();

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (file.Full.TryGetValue(item.ModItem.Name, out Entry entry) && entry.Text != null)
                FullFandomMechanics.ReplaceTooltip(Mod, tooltips, entry.Text.Split('\n'));
        }

        // [choix] The chances to keep a Spy item are not in Calamity anymore
        public override bool ConsumeItem(Item item, Player player)
        {
            if (!item.CountsAsClass(DamageClass.Throwing))
                return true;
            float keep = 0f;
            foreach (string piece in player.GetModPlayer<FullFandomArmorPlayer>().Pieces)
                keep = Math.Max(keep, piece switch { "HydrothermicHeadRogue" => 0.5f, "TitanHeartMantle" => 0.45f, "StatigelHeadRogue" => 0.34f, _ => 0f });
            return Main.rand.NextFloat() >= keep;
        }

        private static void Apply(Player player, Dictionary<string, float> stats)
        {
            foreach (var (stat, value) in stats)
                Apply(player, stat, value);
        }

        private static void Apply(Player player, string stat, float value)
        {
            var calamity = player.Calamity();
            switch (stat)
            {
                case "defense": player.statDefense += (int)value; return;
                case "damage reduction": player.endurance += value / 100f; return;
                case "life regen": player.lifeRegen += (int)value; return;
                case "max life": player.statLifeMax2 += (int)value; return;
                case "max mana": player.statManaMax2 += (int)value; return;
                case "mana cost": player.manaCost += value / 100f; return;
                case "minions": player.maxMinions += (int)value; return;
                case "movement speed": player.moveSpeed += value / 100f; return;
                case "jump speed": player.jumpSpeedBoost += value; return;
                case "stealth": calamity.rogueStealthMax += value / 100f; return;
                case "spy velocity": calamity.rogueVelocity += value / 100f; return;
                case "ammo saved": calamity.ammoCost -= value / 100f; return;
                case "mining speed": player.pickSpeed += value / 100f; return;
                case "liquids": player.ignoreWater = true; return;
                case "lava": player.lavaMax += (int)value; return;
                case "gills": player.gills = true; return;
            }
            int split = stat.IndexOf(' ');
            DamageClass type = stat[..split] switch
            {
                "all" => DamageClass.Generic,
                "melee" => DamageClass.Melee,
                "ranged" => DamageClass.Ranged,
                "magic" => DamageClass.Magic,
                "summon" => DamageClass.Summon,
                "rogue" => DamageClass.Throwing,
                _ => throw new ArgumentException($"armor.json: unknown stat {stat}")
            };
            switch (stat[(split + 1)..])
            {
                case "damage": player.GetDamage(type) += value / 100f; break;
                case "flat": player.GetDamage(type).Flat += value; break;
                case "crit": player.GetCritChance(type) += value; break;
                case "speed": player.GetAttackSpeed(type) += value / 100f; break;
                case "knockback": player.GetKnockback(type) += value / 100f; break;
                case "armor penetration": player.GetArmorPenetration(type) += value; break;
                default: throw new ArgumentException($"armor.json: unknown stat {stat}");
            }
        }

        private static void Check(SelfTest test)
        {
            Mod calamity = ModContent.GetInstance<CalamityMod.CalamityMod>();
            string[] missing = file.Full.Keys.Concat(file.FullSets.Keys).Where(name => !calamity.TryFind<ModItem>(name, out _)).ToArray();
            test.Expect(missing.Length == 0, $"armures : pièces introuvables {string.Join(", ", missing)}");
            var player = new Player { statDefense = Player.DefenseStat.Default };
            foreach (Dictionary<string, float> stats in file.Full.Values.Concat(file.FullSets.Values).Select(e => e.Stats))
                Apply(player, stats); // throws on an unknown stat

            Item Piece(string name) => ContentSamples.ItemsByType[calamity.Find<ModItem>(name).Type];
            var tarragon = new Player { statDefense = Player.DefenseStat.Default };
            int minions = tarragon.maxMinions;
            ItemLoader.UpdateEquip(Piece("TarragonHeadSummon"), tarragon);
            ItemLoader.UpdateArmorSet(tarragon, Piece("TarragonHeadSummon"), Piece("TarragonBreastplate"), Piece("TarragonLeggings"));
            test.Expect(tarragon.maxMinions == minions + 3 && tarragon.setBonus.Contains("+3 max minions") && Piece("TarragonHeadSummon").defense == 3,
                $"armures : Tarragon Horned Helm, {tarragon.maxMinions - minions} sbires de plus (3), défense {Piece("TarragonHeadSummon").defense} (3), bonus « {tarragon.setBonus} »");
        }
    }

    /// <summary>Full Fandom: effects of the armor pages that depend on the state of the player.</summary>
    public class FullFandomArmorPlayer : ModPlayer
    {
        /// <summary>Calamity armor pieces worn this frame, and the head piece of the complete set.</summary>
        public readonly HashSet<string> Pieces = new();

        public string Set = "";

        private float stillness;
        private int magicHeal;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        private bool Wears(string head, string auric) => Set == head || Set == auric;

        private bool Submerged => Collision.DrownCollision(Player.position, Player.width, Player.height, Player.gravDir);

        public override void ResetEffects()
        {
            Pieces.Clear();
            Set = "";
        }

        public override void PostUpdateEquips()
        {
            var calamity = Player.Calamity();
            if (Pieces.Contains("SulphurousLeggings") && Submerged)
                Player.moveSpeed += 0.25f; // 35% instead of 10%
            if (Pieces.Contains("BloodflareBodyArmor") && Player.lavaWet)
            {
                Player.statDefense += 30;
                Player.lifeRegen += 10; // [choix] "quickly"
            }
            if (Set.StartsWith("Bloodflare") || Set.StartsWith("AuricTesla"))
                Player.crimsonRegen = true;
            if (Set.StartsWith("Tarragon"))
            {
                Player.calmed |= Set != "TarragonHeadMelee";
                Player.lifeMagnet = true;
            }
            if (Wears("BloodflareHeadRogue", "AuricTeslaHeadRogue"))
            {
                if (Player.statLife > Player.statLifeMax2 * 0.8f)
                {
                    Player.statDefense += 30;
                    Player.GetCritChance(DamageClass.Throwing) += 5;
                }
                else
                    Player.GetDamage(DamageClass.Throwing) += 0.1f;
            }
            if (Wears("BloodflareHeadSummon", "AuricTeslaHeadSummon"))
            {
                if (Player.statLife >= Player.statLifeMax2 * 0.9f)
                    Player.GetDamage(DamageClass.Summon) += 0.1f;
                else if (Player.statLife <= Player.statLifeMax2 * 0.5f)
                    Player.lifeRegen += 2; // the 20 defense are in Calamity
            }
            if (Wears("TarragonHeadRogue", "AuricTeslaHeadRogue"))
                for (int i = 0; i < Player.MaxBuffs; i++)
                    if (Player.buffTime[i] > 0 && Main.debuff[Player.buffType[i]] && !BuffID.Sets.NurseCannotRemoveDebuff[Player.buffType[i]])
                        Player.GetDamage(DamageClass.Throwing) += 0.1f;
            if (Set == "MolluskShellmet")
                Player.velocity.X *= 0.985f;

            // "Not moving gradually increases all damage by a maximum of 20%, critical strike chance by 10% and knockback by 50%"
            bool auric = Pieces.Any(p => p.StartsWith("AuricTeslaHead"));
            stillness = auric && Player.velocity.LengthSquared() < 0.01f ? Math.Min(1f, stillness + 1f / 120f) : Math.Max(0f, auric ? stillness - 1f / 30f : 0f);
            Player.GetDamage(DamageClass.Generic) += 0.2f * stillness;
            Player.GetCritChance(DamageClass.Generic) += 10f * stillness;
            Player.GetKnockback(DamageClass.Generic) += 0.5f * stillness;

            // The dash of the page has a 35 second cooldown
            if (calamity.cooldowns.TryGetValue(GodSlayerDash.ID, out CooldownInstance dash) && dash.duration > 35 * 60)
            {
                dash.timeLeft = Math.Min(dash.timeLeft, 35 * 60);
                dash.duration = 35 * 60;
            }
            if (magicHeal > 0)
                magicHeal--;
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (Wears("GodSlayerHeadMelee", "AuricTeslaHeadMelee"))
                modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) =>
                {
                    if (info.Damage <= 80)
                        info.Damage = 1;
                };
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            if (Set.StartsWith("Statigel") && info.Damage > 100)
            {
                Player.immuneTime += 30;
                for (int i = 0; i < Player.hurtCooldowns.Length; i++)
                    if (Player.hurtCooldowns[i] > 0)
                        Player.hurtCooldowns[i] += 30;
            }
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => Heal(target, item.CountsAsClass(DamageClass.Melee), false, hit, 0, damageDone);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) =>
            Heal(target, proj.CountsAsClass(ModContent.GetInstance<TrueMeleeDamageClass>()), proj.CountsAsClass(DamageClass.Magic), hit, proj.numHits, damageDone);

        private void Heal(NPC target, bool trueMelee, bool magic, NPC.HitInfo hit, int hits, int damage)
        {
            if (Set == "DemonshadeHelm")
                target.AddBuff(ModContent.BuffType<DemonicFlames>(), 120);
            if (Player.whoAmI != Main.myPlayer || target.damage <= 5 && !target.boss || target.SpawnedFromStatue || !target.canGhostHeal || Player.moonLeech)
                return;
            if (trueMelee && Wears("BloodflareHeadMelee", "AuricTeslaHeadMelee"))
                Player.Heal(Main.rand.Next(1, 3));
            if (hit.Crit && hit.DamageType.CountsAsClass(DamageClass.Throwing) && Player.lifeSteal > 0f && Main.rand.NextBool() && Wears("BloodflareHeadRogue", "AuricTeslaHeadRogue"))
            {
                Player.Heal(1);
                Player.lifeSteal -= damage * Math.Max(0f, 0.03f - hits * 0.015f) * 2f;
            }
            if (magic && magicHeal <= 0 && Player.lifeSteal > 0f && Wears("TarragonHeadMagic", "AuricTeslaHeadMagic"))
            {
                int heal = (int)Math.Min(damage * Math.Max(0f, 0.1f - hits * 0.05f), 80f);
                if (heal <= 0)
                    return;
                magicHeal = 90;
                Player.lifeSteal -= heal * 6f;
                Player.Heal(heal);
            }
        }
    }
}
