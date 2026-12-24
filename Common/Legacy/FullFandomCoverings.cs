using System;
using System.Collections.Generic;
using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Accessories;
using CalamityMod.Items.Accessories.Wings;
using CalamityMod.Items.Armor.Daedalus;
using CalamityMod.Items.Armor.Reaver;
using CalamityMod.Items.Fishing.AstralCatches;
using CalamityMod.Items.Fishing.BrimstoneCragCatches;
using CalamityMod.Items.Fishing.SunkenSeaCatches;
using CalamityMod.Projectiles.Healing;
using CalamityMod.Projectiles.Rogue;
using CalamityMod.Projectiles.Typeless;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// More Calamity accessories that the wiki describes as they were in 2022, in Full Fandom. Calamity++ keeps the effects of Calamity 2.2.
    /// Tooltips: WikiData/tooltips.json; defense: WikiData/stats.json.
    /// - Wiki: Aero Stone.txt, Alluring Bait.txt, Ambrosial Ampoule.txt, Ancient Fossil.txt, Angel Treads.txt, Archaic Powder.txt
    /// - Wiki: Badge of Bravery.txt, Bloodstained Glove.txt, Bloody Worm Tooth.txt, Coin of Deceit.txt, Craw Carapace.txt
    /// - Wiki: Crown Jewel.txt, Deep Diver.txt, Ethereal Talisman.txt, Frost Barrier.txt, Frost Flare.txt, Giant Tortoise Shell.txt
    /// - Wiki: Glove of Recklessness.txt, Harpy Ring.txt, Honey Dew.txt, Ink Bomb.txt, Iron Boots.txt, Life Jelly.txt, Living Dew.txt
    /// - Wiki: Mana Polarizer.txt, Mirage Mirror.txt, Necklace of Vexation.txt, Nucleogenesis.txt, Ocean Crest.txt, Ornate Shield.txt
    /// - Wiki: Radiant Ooze.txt, Rotten Brain.txt, Ruin Medallion.txt, Sand Cloak.txt, Sigil of Calamitas.txt, Spelunker's Amulet.txt
    /// - Wiki: Statis' Blessing.txt, Statis' Curse.txt, Statis' Ninja Belt.txt, Statis' Void Sash.txt, Toxic Heart.txt
    /// - Wiki: Trinket of Chi.txt, Vital Jelly.txt, Voltaic Jelly.txt, Affliction.txt
    /// </summary>
    public partial class FullFandomCoverings : ModSystem
    {
        private delegate void orig_Accessory<T>(T self, Player player, bool hideVisual);
        private delegate bool orig_StealthAvailable(CalamityPlayer self);
        private delegate void orig_ConsumeStealth(CalamityPlayer self);

        private const float CoinCost = 0.85f;

        public static ModKeybind SandCloakKey { get; private set; }
        private static int hooked;

        private static void Add<T>(Action<Player, CoveringPlayer, CalamityPlayer> effect) where T : ModItem => Add<T>((p, c, calamity, _, _) => effect(p, c, calamity));

        private static void Add<T>(Action<Player, CoveringPlayer, CalamityPlayer, T, bool> effect) where T : ModItem
        {
            hooked++;
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.UpdateAccessory)), (orig_Accessory<T> orig, T self, Player player, bool hideVisual) =>
            {
                if (FandomMode.IsFull)
                    effect(player, player.GetModPlayer<CoveringPlayer>(), player.Calamity(), self, hideVisual);
                else
                    orig(self, player, hideVisual);
            });
        }

        /// <summary>Wall climbing, which Calamity lets the player turn off with a shift + right click on the belts.</summary>
        private static void Climb<T>(Player player, T belt) where T : ModItem
        {
            if (typeof(T).GetField("toggleEnabled", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(belt) is not false)
                player.spikedBoots = 2;
        }

        /// <summary>"Underground, Cavern", and "or in the Underworld" for the Archaic Powder.</summary>
        private static bool Underground(Player player) => player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight;

        private static bool Wears(Player player, int body, int legs, params int[] heads) =>
            player.armor[1].type == body && player.armor[2].type == legs && Array.IndexOf(heads, player.armor[0].type) >= 0;

        public static bool WearsReaver(Player player) => Wears(player, ModContent.ItemType<ReaverScaleMail>(), ModContent.ItemType<ReaverCuisses>(),
            ModContent.ItemType<ReaverHeadExplore>(), ModContent.ItemType<ReaverHeadMobility>(), ModContent.ItemType<ReaverHeadTank>());

        private static bool WearsDaedalus(Player player) => Wears(player, ModContent.ItemType<DaedalusBreastplate>(), ModContent.ItemType<DaedalusLeggings>(),
            ModContent.ItemType<DaedalusHeadMagic>(), ModContent.ItemType<DaedalusHeadMelee>(), ModContent.ItemType<DaedalusHeadRanged>(),
            ModContent.ItemType<DaedalusHeadRogue>(), ModContent.ItemType<DaedalusHeadSummon>());

        private static void Immune(Player player, params int[] buffs)
        {
            foreach (int buff in buffs)
                player.buffImmune[buff] = true;
        }

        private static void Minions(Player player, float damage, float knockback)
        {
            player.GetDamage<SummonDamageClass>() += damage;
            player.GetKnockback<SummonDamageClass>() += knockback;
        }

        private static void Magic(Player player, int mana)
        {
            player.manaMagnet = true;
            player.statManaMax2 += mana;
            player.manaCost *= 0.9f;
            player.GetDamage(DamageClass.Magic) += 0.15f;
        }

        public override void Load()
        {
            hooked = 0;
            SandCloakKey = KeybindLoader.RegisterKeybind(Mod, "SandCloakEffect", "C");
            Debug.SelfTest.ExtraChecks.Add(Check);
            MonoModHooks.Add(typeof(CalamityPlayer).GetMethod(nameof(CalamityPlayer.StealthStrikeAvailable)), (orig_StealthAvailable orig, CalamityPlayer self) =>
                orig(self) || PaysCoinCost(self) && self.rogueStealthMax > 0f && self.rogueStealth >= self.rogueStealthMax * CoinCost);
            MonoModHooks.Add(typeof(CalamityPlayer).GetMethod(nameof(CalamityPlayer.ConsumeStealthByAttacking)), (orig_ConsumeStealth orig, CalamityPlayer self) =>
            {
                float before = self.rogueStealth;
                orig(self);
                // The original has just lowered the stealth to what the attack always leaves
                if (PaysCoinCost(self))
                    self.rogueStealth = Math.Max(self.rogueStealth, before - CoinCost * (self.rogueStealthMax - self.rogueStealth));
            });

            AddMobility();
            AddDefense();
            AddOffense();
            AddClasses();
            AddReworked();
        }

        private static bool PaysCoinCost(CalamityPlayer self) => self.Player.GetModPlayer<CoveringPlayer>().Coin
            && !self.stealthStrikeHalfCost && !self.stealthStrike75Cost && !self.stealthStrike90Cost;

        private static void AddMobility()
        {
            Add<AeroStone>((p, c, _) =>
            {
                c.AeroStone = true;
                p.moveSpeed += 0.1f;
                p.jumpSpeedBoost += 0.5f;
                Lighting.AddLight(p.Center, 0f, 0.3f, 0.45f);
            });
            Add<HarpyRing>((p, _, calamity) =>
            {
                calamity.harpyRing = true;
                p.moveSpeed += 0.1f;
            });
            Add<AngelTreads>((p, c, calamity) =>
            {
                calamity.angelTreads = c.AngelTreads = true;
                p.accRunSpeed = 7.5f;
                p.rocketBoots = p.vanityRocketBoots = 3;
                p.moveSpeed += 0.12f;
                p.iceSkate = p.waterWalk = p.fireWalk = true;
                p.lavaMax += 240;
                Immune(p, BuffID.OnFire);
            });
            Add<VitalJelly>((p, _, _) =>
            {
                p.moveSpeed += 0.1f;
                p.jumpSpeedBoost += 0.5f;
            });
            Add<DeepDiver>((p, c, calamity) =>
            {
                if (!p.IsUnderwater())
                    return;
                c.DeepDiver = true;
                calamity.DashID = CalamityMod.CalPlayer.Dashes.DeepDiverDash.ID;
                p.dashType = 0;
                p.statDefense += 15;
                p.GetDamage(DamageClass.Generic) += 0.15f;
            });
            Add<IronBoots>((p, c, _) => c.IronBoots = true);
            Add<StatisNinjaBelt>((p, _, calamity, belt, _) =>
            {
                p.autoJump = p.blackBelt = p.accFlipper = true;
                p.jumpSpeedBoost += 0.3f;
                p.extraFall += 35;
                // Dash of the Master Ninja Gear
                p.dashType = 1;
                calamity.DashID = string.Empty;
                Climb(p, belt);
            });
            Add<StatisVoidSash>((p, c, calamity, sash, hideVisual) =>
            {
                calamity.voidSashVisuals = !hideVisual;
                p.autoJump = p.blackBelt = p.noFallDmg = true;
                p.jumpSpeedBoost += 0.6f;
                p.dashType = 0;
                calamity.DashID = CalamityMod.CalPlayer.Dashes.StatisVoidSashDash.ID;
                Climb(p, sash);
                c.VoidSash = true;
            });
            Add<AlluringBait>((p, c, _) =>
            {
                p.fishingSkill += Main.eclipse ? 60 : Main.dayTime ? 30 : 45;
                c.AlluringBait = true;
            });
            Add<AncientFossil>((p, _, _) =>
            {
                if (Underground(p))
                    p.pickSpeed -= 0.15f;
            });
            Add<ArchaicPowder>((p, _, _) =>
            {
                if (!Underground(p) && !p.ZoneUnderworldHeight)
                    return;
                p.statDefense += 10;
                p.endurance += 0.05f;
                p.pickSpeed -= 0.2f;
            });
            Add<SpelunkersAmulet>((p, _, _) =>
            {
                p.pickSpeed -= 0.15f;
                p.findTreasure = true;
            });
        }

        private static void AddDefense()
        {
            Add<RadiantOoze>((p, c, _) =>
            {
                Lighting.AddLight(p.Center, 1f, 1f, 0.6f);
                if (Main.dayTime)
                    return;
                p.statDefense += 8;
                c.Regen(8);
            });
            Add<AmbrosialAmpoule>((p, c, _) =>
            {
                Lighting.AddLight(p.Center, 1.2f, 1.2f, 0.72f);
                p.statDefense += 8;
                p.endurance += 0.07f;
                c.Regen(8);
                Immune(p, BuffID.Frozen, BuffID.Chilled, BuffID.Frostburn);
            });
            Add<CrawCarapace>((p, _, _) =>
            {
                p.endurance += 0.05f;
                p.thorns += 0.25f;
            });
            Add<GiantTortoiseShell>((p, _, _) =>
            {
                p.moveSpeed -= 0.1f;
                p.thorns += 0.25f;
            });
            Add<CrownJewel>((_, c, _) => c.CrownJewel = true);
            Add<LivingDew>((p, _, _) =>
            {
                Immune(p, BuffID.Poisoned);
                if (!p.ZoneJungle)
                    return;
                p.lifeRegen += 2;
                p.statDefense += 5;
                p.endurance += 0.05f;
            });
            Add<HoneyDew>((p, c, _) =>
            {
                Immune(p, BuffID.Poisoned, BuffID.Venom);
                c.HoneyDew = true;
                if (!p.ZoneJungle)
                    return;
                p.lifeRegen += 1;
                p.statDefense += 9;
                p.endurance += 0.05f;
            });
            Add<LifeJelly>((p, _, _) =>
            {
                p.statLifeMax2 += 20;
                if (p.StandingStill() && p.itemAnimation == 0)
                    p.lifeRegen += 4;
            });
            Add<FrostBarrier>((p, _, calamity) =>
            {
                calamity.fBarrier = true;
                Immune(p, BuffID.Chilled);
            });
            Add<OrnateShield>((p, _, calamity) =>
            {
                calamity.DashID = CalamityMod.CalPlayer.Dashes.OrnateShieldDash.ID;
                p.dashType = 0;
                if (!WearsDaedalus(p))
                    return;
                p.endurance += 0.08f;
                p.statLifeMax2 += 20;
            });
            Add<OceanCrest>((p, _, _) =>
            {
                p.gills = true;
                foreach (int type in new int[] { NPCID.Shark, NPCID.SeaSnail, NPCID.PinkJellyfish, NPCID.Crab, NPCID.Squid })
                    p.npcTypeNoAggro[type] = true;
            });
            Add<SandCloak>((p, c, _) =>
            {
                p.statDefense += 1;
                p.moveSpeed += 0.05f;
                c.SandCloak = true;
            });
        }

        private static void AddOffense()
        {
            Add<BadgeofBravery>((p, _, _) =>
            {
                p.GetAttackSpeed(DamageClass.Melee) += 0.15f;
                p.GetDamage(DamageClass.Melee) += 0.05f;
                p.GetCritChance(DamageClass.Melee) += 5;
                p.GetArmorPenetration(DamageClass.Melee) += 5;
            });
            Add<BloodyWormTooth>((p, _, _) =>
            {
                float bonus = p.statLife < p.statLifeMax2 / 2 ? 0.1f : 0.05f;
                p.endurance += bonus;
                p.GetDamage(DamageClass.Melee) += bonus;
                p.GetAttackSpeed(DamageClass.Melee) += bonus;
            });
            Add<RottenBrain>((p, _, calamity) =>
            {
                // Rain when the player is hit
                calamity.rBrain = true;
                if (p.statLife < p.statLifeMax2 * 0.75f)
                    p.GetDamage(DamageClass.Generic) += 0.1f;
                if (p.statLife < p.statLifeMax2 * 0.5f)
                    p.moveSpeed -= 0.05f;
            });
            Add<FrostFlare>((p, c, _) =>
            {
                c.FrostFlare = true;
                p.resistCold = true;
                Immune(p, BuffID.Frostburn, BuffID.Chilled, BuffID.Frozen);
                if (p.statLife > p.statLifeMax2 * 0.75f)
                    p.GetDamage(DamageClass.Generic) += 0.1f;
                else if (p.statLife < p.statLifeMax2 * 0.25f)
                    p.statDefense += 20;
            });
            Add<NecklaceofVexation>((p, c, _) =>
            {
                c.Vexation = WearsReaver(p);
                if (p.statLife < p.statLifeMax2 / 2)
                    p.GetDamage(DamageClass.Generic) += 0.2f;
            });
            Add<TrinketofChi>((_, c, _) => c.Chi = true);
            Add<ToxicHeart>((p, c, _) =>
            {
                c.ToxicHeart = true;
                Immune(p, ModContent.BuffType<Plague>());
                Lighting.AddLight(p.Center, 0.05f, 1f, 0.1f);
            });
        }

        private static void AddClasses()
        {
            // Mage
            Add<SigilofCalamitas>((p, _, _) => Magic(p, 100));
            Add<EtherealTalisman>((p, _, _, _, hideVisual) =>
            {
                Magic(p, 150);
                p.GetCritChance(DamageClass.Magic) += 5;
                p.manaFlower |= !hideVisual;
            });
            Add<ManaPolarizer>((p, c, _) =>
            {
                c.ManaPolarizer = true;
                p.statManaMax2 += 50;
                p.GetDamage(DamageClass.Magic) += 0.06f;
            });

            // Summoner. Calamity counts the slots from these flags, so that the upgrades do not stack with their components.
            Add<StatisBlessing>((p, c, calamity) =>
            {
                calamity.statisMinions = c.HolyMinions = true;
                Minions(p, 0.1f, 2.5f);
            });
            Add<StatisCurse>((p, c, calamity) =>
            {
                calamity.statisMinions = calamity.shadowMinions = c.HolyMinions = true;
                Minions(p, 0.1f, 2.75f);
                Immune(p, ModContent.BuffType<Shadowflame>());
            });
            Add<Nucleogenesis>((p, c, calamity) =>
            {
                calamity.nucleogenesis = calamity.shadowMinions = calamity.starTaintedGenerator = c.HolyMinions = true;
                calamity.voltaicJelly = c.ElectricMinions = true;
                Minions(p, 0.15f, 4f);
                Immune(p, ModContent.BuffType<Shadowflame>(), ModContent.BuffType<Irradiated>());
            });
            Add<VoltaicJelly>((_, c, calamity) => calamity.voltaicJelly = c.ElectricMinions = true);

            // Spy
            Add<CoinofDeceit>((p, c, _) =>
            {
                c.Coin = true;
                p.GetCritChance<ThrowingDamageClass>() += 6;
            });
            Add<RuinMedallion>((p, _, calamity) =>
            {
                calamity.stealthStrikeHalfCost = true;
                p.GetCritChance<ThrowingDamageClass>() += 6;
                p.GetDamage<ThrowingDamageClass>() += 0.06f;
            });
            Add<BloodstainedGlove>((_, c, _) => c.BloodyGlove = true);
            Add<GloveOfRecklessness>((p, _, calamity) =>
            {
                // Random deviation of the shots
                calamity.gloveOfRecklessness = true;
                p.GetDamage<RogueDamageClass>() -= 0.1f;
                p.GetAttackSpeed<RogueDamageClass>() += 0.12f;
            });
            Add<MirageMirror>((p, _, calamity) =>
            {
                calamity.stealthGenStandstill += 0.3f;
                calamity.stealthGenMoving += 0.2f;
                if (!calamity.ZoneAbyss)
                    p.aggro -= 200;
            });
            Add<InkBomb>((_, _, calamity) => calamity.inkBomb = true);
        }

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;
            static Player Wear<T>(Action<Player> prepare = null) where T : ModItem
            {
                Player player = new() { whoAmI = Main.maxPlayers };
                player.statLifeMax2 = player.statLife = 400;
                prepare?.Invoke(player);
                ItemLoader.UpdateAccessory(ContentSamples.ItemsByType[ModContent.ItemType<T>()].Clone(), player, true);
                return player;
            }
            static bool Near(float a, float b) => Math.Abs(a - b) < 0.001f;
            static float Damage(Player player, DamageClass type) => player.GetTotalDamage(type).ApplyTo(100f) - 100f;

            test.Expect(hooked == 54, $"2022 coverings: {hooked}/54 hooked");
            test.Expect(Near(Wear<BloodyWormTooth>().endurance, full ? 0.05f : 0f) && Near(Wear<BloodyWormTooth>(p => p.statLife = 100).endurance, full ? 0.1f : 0f),
                "Bloody Worm Tooth: damage reduction doubled under half life, in Full Fandom only");
            Player badge = Wear<BadgeofBravery>();
            test.Expect(Near(badge.GetAttackSpeed(DamageClass.Melee), full ? 1.15f : 1f) && Near(Damage(badge, DamageClass.Melee), full ? 5f : 10f), "Badge of Bravery: melee speed in Full Fandom only");
            test.Expect(Wear<SigilofCalamitas>().statManaMax2 - new Player().statManaMax2 == (full ? 100 : SigilofCalamitas.MaxManaBoost), "Sigil of Calamitas: 100 mana in Full Fandom only");
            test.Expect(Wear<RuinMedallion>().Calamity().stealthStrikeHalfCost == full, "Ruin Medallion: half of the stealth in Full Fandom only");
            test.Expect(Near(Wear<AncientFossil>(p => p.ZoneRockLayerHeight = true).pickSpeed, full ? 0.85f : 0.9f), "Ancient Fossil: 15% mining speed underground in Full Fandom");
            test.Expect(Near(Wear<AncientFossil>().pickSpeed, full ? 1f : 0.9f), "Ancient Fossil: nothing on the surface in Full Fandom");
            test.Expect(Wear<OceanCrest>().npcTypeNoAggro[NPCID.Shark] == full, "Ocean Crest: friendly sharks in Full Fandom only");
            float vexed = Damage(Wear<NecklaceofVexation>(p => p.statLife = 100), DamageClass.Generic);
            test.Expect(Near(vexed, full ? 20f : 0f), $"Necklace of Vexation: {vexed:0.#}% damage under half life");
            test.Expect(Near(Wear<TrinketofChi>().lifeRegen, 0f) && Wear<TrinketofChi>().GetModPlayer<CoveringPlayer>().Chi == full, "Trinket of Chi: 2022 buff in Full Fandom only");

            test.Expect(Wear<LuxorsGift>().GetModPlayer<ReworkedCoveringPlayer>().Luxor == full && Wear<LuxorsGift>().Calamity().luxorsGift != full, "Luxor's Gift: shots of 2022 in Full Fandom, scarab in Calamity++");
            test.Expect(Wear<BloodflareCore>().noKnockback != full, "Bloodflare Core: no knockback immunity in Full Fandom");
            test.Expect(Wear<Abaddon>().Calamity().abaddon != full, "Abaddon: no curse in Full Fandom");
            test.Expect(Near(Wear<MoonstoneCrown>().Calamity().rogueVelocity, full ? 1.15f : 1f), "Moonstone Crown: spy velocity in Full Fandom only");
            test.Expect(Wear<ChaosStone>().Calamity().ChaosStone != full, "Chaos Stone: no negative mana in Full Fandom");
            test.Expect(ReworkedCoveringPlayer.ManaBurn(1f) == 72 && ReworkedCoveringPlayer.ManaBurn(0f) == 0, "Chaos Stone: Mana Burn deals up to 36 damage per second");

            // Stealth strikes with the Coin of Deceit: 85% of the stealth is enough, and it is all they take
            CalamityPlayer spy = Wear<CoinofDeceit>().Calamity();
            spy.rogueStealthMax = 1f;
            spy.rogueStealth = 0.86f;
            test.Expect(spy.StealthStrikeAvailable() == full, "Coin of Deceit: stealth strike at 86% in Full Fandom only");
            spy.rogueStealth = 1f;
            spy.ConsumeStealthByAttacking();
            test.Expect(Near(spy.rogueStealth, full ? 0.15f : 0.1f), $"Coin of Deceit: {spy.rogueStealth:0.###} stealth left after a stealth strike");
        }
    }

    /// <summary>Effects of the accessories above that need more than a stat.</summary>
    public class CoveringPlayer : ModPlayer
    {
        private const int ChiDelay = 60, AuraDelay = 60, AuraDamage = 50, ScytheDamage = 375, ScytheCount = 3, ScytheDelay = 5, SandCloakCooldown = 60 * 30;
        private const float AuraReach = 300f, SandCloakCost = 0.25f;

        public bool AeroStone, AngelTreads, DeepDiver, IronBoots, VoidSash, AlluringBait, CrownJewel, HoneyDew, SandCloak, FrostFlare, Vexation, Chi, ToxicHeart, ManaPolarizer,
            HolyMinions, ElectricMinions, Coin, BloodyGlove;
        private int regen, chiTimer, chiAttack, auraTimer, scytheTimer;

        /// <summary>Regeneration that still works under a damaging debuff; the Ooze and the Ampoule made from it do not stack.</summary>
        public void Regen(int amount) => regen = Math.Max(regen, amount);

        public override void ResetEffects()
        {
            AeroStone = AngelTreads = DeepDiver = IronBoots = VoidSash = AlluringBait = CrownJewel = HoneyDew = SandCloak = FrostFlare = Vexation = Chi = ToxicHeart = ManaPolarizer
                = HolyMinions = ElectricMinions = Coin = BloodyGlove = false;
            regen = 0;
        }

        public override void PostUpdateMiscEffects()
        {
            if (AeroStone)
                Player.wingTimeMax = (int)(Player.wingTimeMax * 1.1f);
            if (IronBoots && Player.wet)
                Player.maxFallSpeed = Math.Max(Player.maxFallSpeed, 9f);
            // Calamity gives 9
            if (FandomMode.IsFull && (Player.Calamity().affliction || Player.Calamity().afflicted))
                Player.statDefense += 13 - Affliction.DefenseBoost;
            UpdateChi();
            UpdateAura();
        }

        public override void PostUpdateRunSpeeds()
        {
            float speed = 1f, acceleration = 1f;
            if (DeepDiver)
            {
                speed += 0.15f;
                acceleration += 0.15f;
            }
            if (FrostFlare && Player.statLife < Player.statLifeMax2 * 0.25f)
            {
                speed += 0.15f;
                acceleration += 0.15f;
            }
            if (AngelTreads)
                acceleration += 0.36f;
            Player.maxRunSpeed *= speed;
            Player.accRunSpeed *= speed;
            Player.runAcceleration *= acceleration;
        }

        /// <summary>Runs after the damaging debuffs.</summary>
        public override void UpdateLifeRegen()
        {
            if (HoneyDew)
            {
                // "The effect of the Honey buff anywhere", as Terraria writes it
                if (!Player.honey && Player.lifeRegen < 0)
                    Player.lifeRegen = Math.Min(Player.lifeRegen + 2, 0);
                Player.lifeRegenTime += 1f;
                Player.lifeRegen += 2;
            }
            if (CrownJewel)
            {
                bool suffering = Player.lifeRegen < 0;
                if (suffering)
                    Player.statDefense += 8;
                if (Player.Calamity().alcoholPoisonLevel <= 0)
                    Player.lifeRegen += suffering ? 6 : 2;
            }
            if (ManaPolarizer && Player.statMana > Player.statManaMax2 / 2)
                Player.lifeRegen -= 3;
            Player.lifeRegen += regen;
        }

        // Trinket of Chi

        /// <summary>The boost covers the whole attack that ends it, melee swings included.</summary>
        private void UpdateChi()
        {
            if (!Chi || !Player.StandingStill())
            {
                chiTimer = chiAttack = 0;
                return;
            }
            if (chiAttack > 0 && --chiAttack == 0)
                chiTimer = 0;
            else if (Player.itemAnimation > 0 && chiAttack == 0)
            {
                if (chiTimer < ChiDelay)
                {
                    chiTimer = 0;
                    return;
                }
                chiAttack = Player.itemAnimation;
            }
            if (chiTimer < ChiDelay)
                chiTimer++;
            if (chiTimer < ChiDelay)
                return;
            Player.GetDamage(DamageClass.Generic) += 0.5f;
            Player.endurance += 0.15f;
            Player.AddBuff(ModContent.BuffType<ReadyChiBuff>(), 2);
        }

        // Toxic Heart

        private void UpdateAura()
        {
            if (!ToxicHeart || Player.whoAmI != Main.myPlayer)
                return;
            Vector2 edge = Player.Center + Main.rand.NextVector2CircularEdge(AuraReach, AuraReach);
            Dust.NewDustPerfect(edge, DustID.GreenTorch, edge.DirectionTo(Player.Center) * 2f, 100, default, 1.3f).noGravity = true;
            if (++auraTimer < AuraDelay)
                return;
            auraTimer = 0;
            int damage = (int)Player.GetBestClassDamage().ApplyTo(AuraDamage);
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy() || !npc.WithinRange(Player.Center, AuraReach))
                    continue;
                npc.AddBuff(ModContent.BuffType<Plague>(), 120);
                Projectile.NewProjectile(Player.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<DirectStrike>(), damage, 0f, Player.whoAmI, npc.whoAmI);
            }
        }

        // Statis' Void Sash and Sand Cloak

        public override void PostUpdate()
        {
            if (!VoidSash || Player.dashDelay != -1)
            {
                scytheTimer = 0;
                return;
            }
            if (Player.whoAmI == Main.myPlayer && scytheTimer % ScytheDelay == 0 && scytheTimer < ScytheCount * ScytheDelay)
            {
                int damage = (int)Player.GetBestClassDamage().ApplyTo(ScytheDamage);
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ModContent.ProjectileType<SashScythe>(), damage, 5f, Player.whoAmI);
            }
            scytheTimer++;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            CalamityPlayer calamity = Player.Calamity();
            if (!SandCloak || !FullFandomCoverings.SandCloakKey.JustPressed || Player.dead || Player.HasCooldown(CalamityMod.Cooldowns.SandCloak.ID))
                return;
            float cost = calamity.rogueStealthMax * SandCloakCost;
            if (cost <= 0f || calamity.rogueStealth < cost)
                return;
            calamity.rogueStealth -= cost;
            Player.AddCooldown(CalamityMod.Cooldowns.SandCloak.ID, SandCloakCooldown);
            Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ModContent.ProjectileType<DustVeil>(), DustVeil.Damage, 8f, Player.whoAmI);
            SoundEngine.PlaySound(SoundID.Item45, Player.Center);
        }

        // Hits taken

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (HoneyDew && BeeResistance.Enemies.Contains(npc.type))
                modifiers.SourceDamage *= 0.75f;
        }

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            if (HoneyDew && BeeResistance.Projectiles.Contains(proj.type))
                modifiers.SourceDamage *= 0.75f;
        }

        // Hits dealt

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (BloodyGlove && proj.Calamity().stealthStrike)
                modifiers.ArmorPenetration += 10;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (FrostFlare && hit.DamageType.CountsAsClass(DamageClass.Melee))
                CalamityUtils.Inflict246DebuffsNPC(target, BuffID.Frostburn);
            if (!Vexation)
                return;
            target.AddBuff(BuffID.CursedInferno, 90);
            target.AddBuff(BuffID.Venom, 120);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hit.DamageType.CountsAsClass<SummonDamageClass>() && !ProjectileID.Sets.IsAWhip[proj.type])
            {
                if (HolyMinions)
                    target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
                if (ElectricMinions)
                    target.AddBuff(BuffID.Electrified, 60);
            }
            if (BloodyGlove && proj.Calamity().stealthStrike && proj.numHits < 1)
                Player.SpawnLifeStealProjectile(target, proj, ProjectileID.VampireHeal, 1);
            if (!ManaPolarizer || !hit.DamageType.CountsAsClass(DamageClass.Magic) || !Player.HeldItem.CountsAsClass(DamageClass.Magic))
                return;
            float heal = damageDone * (0.2f - proj.numHits * 0.05f) * Player.statMana / Math.Max(Player.statManaMax2, 1);
            Player.SpawnLifeStealProjectile(target, proj, ModContent.ProjectileType<ManaPolarizerHealOrb>(), (int)heal, 3f);
        }

        // Alluring Bait

        /// <summary>"Increases the chance to catch potion fish through the formula (Fishing Power/10)%, capping the chance at 33.33%."</summary>
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (!AlluringBait || npcSpawn > 0 || attempt.crate || attempt.inHoney || itemDrop > 0 && itemDrop == attempt.questFish)
                return;
            if (Main.rand.NextFloat(100f) >= Math.Min(attempt.fishingLevel / 10f, 100f / 3f))
                return;
            List<int> fish = PotionFish(attempt);
            if (fish.Count > 0)
                itemDrop = Main.rand.Next(fish);
        }

        private List<int> PotionFish(FishingAttempt attempt)
        {
            CalamityPlayer calamity = Player.Calamity();
            List<int> fish = new();
            if (attempt.inLava)
            {
                if (!attempt.CanFishInLava)
                    return fish;
                fish.AddRange(calamity.ZoneCalamity
                    ? new int[] { ModContent.ItemType<CoastalDemonfish>(), ModContent.ItemType<Shadowfish>() }
                    : new int[] { ItemID.FlarefinKoi, ItemID.Obsidifish });
                return fish;
            }
            if (calamity.ZoneSunkenSea)
                fish.AddRange(new int[] { ModContent.ItemType<CoralskinFoolfish>(), ModContent.ItemType<SunkenSailfish>() });
            if (calamity.ZoneAstral)
                fish.Add(ModContent.ItemType<AldebaranAlewife>());
            if (attempt.heightLevel == 0)
                fish.Add(ItemID.Damselfish);
            if (attempt.heightLevel >= 2)
                fish.AddRange(new int[] { ItemID.ArmoredCavefish, ItemID.SpecularFish, ItemID.Stinkfish });
            if (Player.ZoneCorrupt)
                fish.Add(ItemID.Ebonkoi);
            if (Player.ZoneCrimson)
                fish.AddRange(new int[] { ItemID.CrimsonTigerfish, ItemID.Hemopiranha });
            if (Player.ZoneHallow)
            {
                fish.AddRange(new int[] { ItemID.PrincessFish, ItemID.Prismite });
                if (attempt.heightLevel >= 2)
                    fish.Add(ItemID.ChaosFish);
            }
            if (Player.ZoneSnow)
                fish.Add(ItemID.FrostMinnow);
            if (Player.ZoneJungle)
                fish.AddRange(new int[] { ItemID.VariegatedLardfish, ItemID.DoubleCod });
            return fish;
        }
    }

    /// <summary>"Your next attack is boosted and you are more resilient": the bonuses are in CoveringPlayer.</summary>
    public class ReadyChiBuff : ModBuff
    {
        public override string Texture => "CalamityMod/Buffs/StatBuffs/ChiBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
    }

    /// <summary>Statis' Void Sash: scythe left by the dash.</summary>
    public class SashScythe : CosmicScythe
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Generic;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 60);
    }

    /// <summary>Sand Cloak: "large, stationary damaging dust veil" for 15 s; 7 damage that nothing raises; 6 defense and 2 life regen inside.</summary>
    public class DustVeil : SandCloakVeil
    {
        public const int Damage = 7;
        private const float Reach = 360f;

        public override string Texture => "CalamityMod/Projectiles/Typeless/SandCloakVeil";

        public override void AI()
        {
            Projectile.rotation += 0.025f;
            Player player = Main.LocalPlayer;
            if (player.WithinRange(Projectile.Center, Reach))
            {
                player.statDefense += 6;
                player.lifeRegen += 2;
            }
            Vector2 offset = Main.rand.NextVector2Circular(Reach, Reach);
            Dust.NewDustPerfect(Projectile.Center + offset, DustID.Sand, offset.RotatedBy(-MathHelper.PiOver4) * 0.04f, 0, default, 1f).noGravity = true;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.DisableCrit();
        }

        /// <summary>The cooldown started with the veil.</summary>
        public override void OnKill(int timeLeft)
        {
        }
    }

    /// <summary>Honey Dew: page List of Bee resistances.</summary>
    public class BeeResistance : ModSystem
    {
        public static readonly HashSet<int> Enemies = new(), Projectiles = new();

        public override void PostSetupContent()
        {
            foreach (int hornet in new int[] { NPCID.Bee, NPCID.BeeSmall, NPCID.QueenBee, NPCID.VortexHornetQueen, NPCID.VortexHornet, NPCID.Hornet, NPCID.HornetFatty, NPCID.HornetHoney,
                NPCID.HornetLeafy, NPCID.HornetSpikey, NPCID.HornetStingy, NPCID.MossHornet })
                Enemies.Add(hornet);
            // Sizes of the hornets are negative types: their type is that of the hornet itself
            foreach (string name in new[] { "PlagueCharger", "PlagueChargerLarge", "Plaguebringer", "PlaguebringerMiniboss", "PlaguebringerGoliath" })
                if (ModContent.TryFind("CalamityMod", name, out ModNPC npc))
                    Enemies.Add(npc.Type);
            Projectiles.Add(ProjectileID.Stinger);
            foreach (string name in new[] { "PlagueStingerGoliath", "PlagueStingerGoliathV2", "PlagueExplosion" })
                if (ModContent.TryFind("CalamityMod", name, out ModProjectile projectile))
                    Projectiles.Add(projectile.Type);
        }

        public override void Unload()
        {
            Enemies.Clear();
            Projectiles.Clear();
        }
    }
}
