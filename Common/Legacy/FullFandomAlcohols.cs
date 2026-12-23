using System;
using System.Collections.Generic;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Buffs.Potions;
using CalamityMod;
using CalamityMod.Buffs.Alcohol;
using CalamityMod.Buffs.Potions;
using CalamityMod.Items.Potions.Alcohol;
using CalamityMod.Items.Potions.Food;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// The drinks of the Drunk Princess and of the Keg as the wiki describes them, in Full Fandom: plain bonuses paid with defense
    /// and life regeneration. Calamity 2.2 gave them other effects, kept in Calamity++. Alcohol Poisoning is Calamity's in both modes.
    /// - Wiki: Bloody Mary.txt, Caribbean Rum.txt, Cinnamon Roll.txt, Everclear.txt, Evergreen Gin.txt, Fireball.txt
    /// - Wiki: Fluorescent Vodka.txt, Grape Beer.txt, Margarita.txt, Moonshine.txt, Moscow Mule.txt, Red Wine.txt, Rum.txt
    /// - Wiki: Screwdriver.txt, Star Beam Rye.txt, Tequila.txt, Tequila Sunrise.txt, Vodka.txt, Whiskey.txt, White Wine.txt
    /// - Wiki: Baguette.txt — its buff strengthens the Red Wine.
    /// </summary>
    public class FullFandomAlcohols : GlobalItem
    {
        /// <summary>What a drink does. The bonuses may depend on a condition (Blood Moon, daytime); the price is always paid.</summary>
        public sealed class Drink
        {
            public int Seconds = 60 * 8, HealLife, HealMana;
            public float DefenseLoss;
            public int RegenLoss;
            public Func<bool> Condition;
            public Action<Player> Bonus;
            /// <summary>Drinks that heal are not for Quick Buff: the debuff is only given when the drink is consumed.</summary>
            public bool Heals => HealLife > 0;
            public int Buff;
        }

        public static readonly Dictionary<int, Drink> Drinks = new();

        private const float Half = 0.5f;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && Drinks.ContainsKey(entity.type);

        private static void Boost(Player player, float damage, int crit = 0, float knockback = 0f)
        {
            player.GetDamage(DamageClass.Generic) += damage;
            player.GetCritChance(DamageClass.Generic) += crit;
            player.GetKnockback(DamageClass.Generic) += knockback;
        }

        private static void Daytime(Player player, float bonus, int crit, int defense)
        {
            Boost(player, bonus, crit, bonus);
            player.endurance += bonus;
            player.statDefense += defense;
        }

        public override void Load()
        {
            Add<BloodyMary, BloodyMaryBuff>(new()
            {
                RegenLoss = 2, DefenseLoss = 0.04f, Condition = () => Main.bloodMoon,
                Bonus = p =>
                {
                    Boost(p, 0.15f, 7);
                    p.GetAttackSpeed(DamageClass.Melee) += 0.15f;
                    p.moveSpeed += 0.1f;
                },
            });
            Add<CaribbeanRum, CaribbeanRumBuff>(new()
            {
                DefenseLoss = 0.1f,
                Bonus = p =>
                {
                    p.lifeRegen += 2;
                    p.moveSpeed += 0.1f;
                    p.GetModPlayer<AlcoholPlayer>().CaribbeanRum = true;
                },
            });
            Add<CinnamonRoll, CinnamonRollBuff>(new()
            {
                DefenseLoss = 0.1f,
                Bonus = p =>
                {
                    p.manaRegenDelay--;
                    p.manaRegenBonus += 10;
                    p.Calamity().HeatDebuffMultiplier += Half;
                },
            });
            Add<Everclear, EverclearBuff>(new() { Seconds = 60, RegenLoss = 10, DefenseLoss = 0.3f, Bonus = p => Boost(p, 0.25f) });
            Add<EvergreenGin, EvergreenGinBuff>(new()
            {
                RegenLoss = 1,
                Bonus = p =>
                {
                    p.Calamity().SicknessDebuffMultiplier += Half;
                    p.Calamity().WaterDebuffMultiplier += Half;
                    p.endurance += 0.05f;
                },
            });
            Add<Fireball, FireballBuff>(new() { RegenLoss = 1, Bonus = p => p.Calamity().HeatDebuffMultiplier += Half });
            Add<PurpleHaze, PurpleHazeBuff>(new()
            {
                Seconds = 60 * 15, DefenseLoss = 0.1f,
                Bonus = p =>
                {
                    Boost(p, 0.08f);
                    p.GetModPlayer<AlcoholPlayer>().Fluorescent = true;
                },
            });
            Add<GrapeBeer, GrapeBeerBuff>(new() { Seconds = 15, HealLife = 100, HealMana = 100, DefenseLoss = 0.03f, Bonus = p => p.moveSpeed -= 0.05f });
            Add<Margarita, MargaritaBuff>(new()
            {
                Seconds = 60 * 3, HealLife = 200, HealMana = 200, RegenLoss = 1, DefenseLoss = 0.06f,
                Bonus = p => p.GetModPlayer<AlcoholPlayer>().Margarita = true,
            });
            Add<Moonshine, MoonshineBuff>(new()
            {
                RegenLoss = 1,
                Bonus = p =>
                {
                    p.statDefense += 10;
                    p.endurance += 0.05f;
                },
            });
            Add<MoscowMule, MoscowMuleBuff>(new() { RegenLoss = 2, Bonus = p => Boost(p, 0.09f, 3, 0.09f) });
            Add<RedWine, RedWineBuff>(new()
            {
                Seconds = 15, HealLife = 200, RegenLoss = 1,
                // The Baguette buff makes it 4
                Bonus = p => p.lifeRegen -= p.HasBuff<BaguetteBuff>() ? 3 : 0,
            });
            Add<Rum, RumBuff>(new()
            {
                DefenseLoss = 0.05f,
                Bonus = p =>
                {
                    p.lifeRegen += 2;
                    p.moveSpeed += 0.1f;
                },
            });
            Add<Screwdriver, ScrewdriverBuff>(new() { RegenLoss = 1, Bonus = p => p.GetModPlayer<AlcoholPlayer>().Screwdriver = true });
            Add<StarBeamRye, StarBeamRyeBuff>(new()
            {
                RegenLoss = 1, DefenseLoss = 0.06f,
                Bonus = p =>
                {
                    p.statManaMax2 += 50;
                    p.GetDamage(DamageClass.Magic) += 0.08f;
                    p.manaCost *= 0.9f;
                },
            });
            Add<Tequila, TequilaBuff>(new() { RegenLoss = 1, Condition = () => Main.dayTime, Bonus = p => Daytime(p, 0.03f, 2, 5) });
            Add<TequilaSunrise, TequilaSunriseBuff>(new() { RegenLoss = 1, Condition = () => Main.dayTime, Bonus = p => Daytime(p, 0.07f, 3, 10) });
            Add<Vodka, VodkaBuff>(new() { RegenLoss = 1, DefenseLoss = 0.05f, Bonus = p => Boost(p, 0.06f, 2) });
            Add<Whiskey, WhiskeyBuff>(new() { DefenseLoss = 0.05f, Bonus = p => Boost(p, 0.04f, 2, 0.04f) });
            Add<WhiteWine, WhiteWineBuff>(new()
            {
                Seconds = 60 * 5, HealMana = 400, RegenLoss = 1, DefenseLoss = 0.06f,
                Bonus = p => p.GetDamage(DamageClass.Magic) += 0.1f,
            });

            // The Baguette always gives its own buff, which does nothing without Red Wine
            MonoModHooks.Add(typeof(Baguette).GetMethod(nameof(Baguette.UpdateInventory)), (orig_Baguette orig, Baguette self, Player player) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, player);
            });
            MonoModHooks.Add(typeof(Baguette).GetMethod(nameof(Baguette.OnConsumeItem)), (orig_Baguette orig, Baguette self, Player player) =>
            {
                if (FandomMode.IsFull)
                    player.AddBuff(ModContent.BuffType<BaguetteBuff>(), self.Item.buffTime);
                else
                    orig(self, player);
            });
            HookUpdate<BaguetteBuff>(_ => { });
            Debug.SelfTest.ExtraChecks.Add(Check);
        }

        public override void Unload() => Drinks.Clear();

        private delegate void orig_Baguette(Baguette self, Player player);
        private delegate void orig_Update<T>(T self, Player player, ref int buffIndex);

        private static void Add<TItem, TBuff>(Drink drink) where TItem : ModItem where TBuff : ModBuff
        {
            drink.Buff = ModContent.BuffType<TBuff>();
            Drinks[ModContent.ItemType<TItem>()] = drink;
            HookUpdate<TBuff>(player => Apply(player, drink));
        }

        private static void HookUpdate<TBuff>(Action<Player> effect) where TBuff : ModBuff
        {
            void Update(orig_Update<TBuff> orig, TBuff self, Player player, ref int buffIndex)
            {
                if (FandomMode.IsFull)
                    effect(player);
                else
                    orig(self, player, ref buffIndex);
            }
            MonoModHooks.Add(typeof(TBuff).GetMethod(nameof(ModBuff.Update), new[] { typeof(Player), typeof(int).MakeByRefType() }), Update);
        }

        private static void Apply(Player player, Drink drink)
        {
            player.lifeRegen -= drink.RegenLoss;
            player.statDefense *= 1f - drink.DefenseLoss;
            if (drink.Condition?.Invoke() ?? true)
                drink.Bonus(player);
        }

        public override void SetDefaults(Item item)
        {
            Drink drink = Drinks[item.type];
            item.buffTime = 60 * drink.Seconds;
            item.healLife = drink.HealLife;
            item.healMana = drink.HealMana;
            item.potion = drink.Heals;
            if (drink.Heals)
                item.buffType = 0;
        }

        public override void OnConsumeItem(Item item, Player player)
        {
            Drink drink = Drinks[item.type];
            if (drink.Heals)
                player.AddBuff(drink.Buff, 60 * drink.Seconds);
        }

        public override void GetHealLife(Item item, Player player, bool quickHeal, ref int healValue)
        {
            if (item.type == ModContent.ItemType<RedWine>() && player.HasBuff<BaguetteBuff>())
                healValue += 50;
        }

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;
            bool day = Main.dayTime, moon = Main.bloodMoon;
            Main.dayTime = true;
            Main.bloodMoon = false;

            Player Drunk<T>(params int[] others) where T : ModBuff
            {
                var player = new Player { active = true };
                player.ResetEffects();
                player.statDefense += 100;
                foreach (int buff in others)
                    player.AddBuff(buff, 600);
                int index = 0;
                ModContent.GetInstance<T>().Update(player, ref index);
                return player;
            }

            Player vodka = Drunk<VodkaBuff>();
            float damage = vodka.GetTotalDamage(DamageClass.Generic).Additive;
            test.Expect((Math.Abs(damage - 1.06f) < 0.001f && vodka.statDefense == 95 && vodka.lifeRegen == -1) == full, $"Vodka: +6% damage, -5% defense, -1 regen in Full Fandom only ({damage}, {(int)vodka.statDefense}, {vodka.lifeRegen})");
            Player tequila = Drunk<TequilaSunriseBuff>();
            test.Expect((tequila.statDefense == 110 && Math.Abs(tequila.endurance - 0.07f) < 0.001f) == full, $"Tequila Sunrise by day: +10 defense, +7% damage reduction in Full Fandom only ({(int)tequila.statDefense}, {tequila.endurance})");
            Main.dayTime = false;
            tequila = Drunk<TequilaSunriseBuff>();
            test.Expect(!full || tequila.statDefense == 100 && tequila.endurance == 0f && tequila.lifeRegen == -1, $"Tequila Sunrise at night: only its price ({(int)tequila.statDefense}, {tequila.lifeRegen})");
            Player mary = Drunk<BloodyMaryBuff>();
            Main.bloodMoon = true;
            Player bloodMoon = Drunk<BloodyMaryBuff>();
            float gain = bloodMoon.GetTotalDamage(DamageClass.Generic).Additive - mary.GetTotalDamage(DamageClass.Generic).Additive;
            test.Expect(!full || Math.Abs(gain - 0.15f) < 0.001f && mary.statDefense == 96, $"Bloody Mary: +15% damage during a Blood Moon only ({gain})");
            int regen = Drunk<RedWineBuff>().lifeRegen, withBread = Drunk<RedWineBuff>(ModContent.BuffType<BaguetteBuff>()).lifeRegen;
            test.Expect(!full || regen == -1 && withBread == -4, $"Red Wine: -1 regen, -4 with a Baguette ({regen}, {withBread})");
            Main.dayTime = day;
            Main.bloodMoon = moon;

            foreach ((int type, Drink drink) in Drinks)
            {
                Item item = ContentSamples.ItemsByType[type];
                bool changed = item.buffTime == 60 * drink.Seconds && item.healLife == drink.HealLife && item.healMana == drink.HealMana && item.potion == drink.Heals;
                test.Expect(changed == full, $"{item.Name}: {(full ? "duration and healing of the page" : "Calamity's drink")} ({item.buffTime / 60} s, {item.healLife} life, {item.healMana} mana)");
            }
        }
    }

    public class AlcoholPlayer : ModPlayer
    {
        public bool CaribbeanRum, Fluorescent, Margarita, Screwdriver;

        public override void ResetEffects() => CaribbeanRum = Fluorescent = Margarita = Screwdriver = false;

        public override void PostUpdateEquips()
        {
            if (CaribbeanRum)
                Player.wingTimeMax = (int)(Player.wingTimeMax * 1.2f);
            if (!Margarita || Player.whoAmI != Main.myPlayer)
                return;
            // Twice as fast: "halves the duration of most debuffs", the list shared with the Purified Jam
            for (int i = 0; i < Player.MaxBuffs; i++)
                if (Player.buffTime[i] > 2 && Array.IndexOf(Invincible.Immunities, Player.buffType[i]) >= 0)
                    Player.buffTime[i]--;
        }

        public override void PreUpdateMovement()
        {
            if (!CaribbeanRum || Player.mount.Active)
                return;
            if (!Player.slowFall)
                Player.velocity.Y *= 1.01f; // the same as Warped
            else if (Player.controlUp)
                Player.velocity.Y = MathHelper.Lerp(Player.velocity.Y, -2f * Player.gravDir, 0.1f); // [choix] speed of the rise
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            if (Fluorescent && !info.PvP)
                Player.AddImmuneTime(info.CooldownCounter, info.Damage == 1 ? 5 : 10);
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Screwdriver && (proj.penetrate > 1 || proj.penetrate == -1))
                modifiers.SourceDamage *= 1.05f;
        }
    }
}
