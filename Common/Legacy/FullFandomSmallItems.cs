// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Legacy.Projectiles.SmallItems;
using CalamityMod;
using CalamityMod.Balancing;
using CalamityMod.Buffs.Placeables;
using CalamityMod.Buffs.Potions;
using CalamityMod.CalPlayer;
using CalamityMod.Items.Pets;
using CalamityMod.Items.PermanentBoosters;
using CalamityMod.Items.Placeables.Furniture;
using CalamityMod.Items.Potions;
using CalamityMod.Items.Tools;
using CalamityMod.Items.Tools.SpawnBlocker;
using CalamityMod.NPCs.SupremeCalamitas;
using CalamityMod.Projectiles.Rogue;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Tiles = CalamityMod.Tiles.Furniture;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Potions, candles, effigies, boosters and tools of Calamity with the effects of their page, in Full Fandom.
    /// Calamity++ keeps the effects of Calamity 2.2. Texts of the items and buffs: WikiData/tooltips.json.
    /// - Wiki: Resilient Candle.txt, Spiteful Candle.txt, Vigorous Candle.txt, Weightless Candle.txt, Corruption Effigy.txt, Crimson Effigy.txt
    /// - Wiki: Soaring Potion.txt, Photosynthesis Potion.txt, Calcium Potion.txt, Astral Injection.txt, Bounding Potion.txt, Shadow Potion.txt
    /// - Wiki: Bloodfin.txt, Relic of Convergence.txt, Thief's Dime.txt, Anti-Cyst Ointment.txt, Anti-Tumor Ointment.txt, Bleach Ball.txt
    /// - Wiki: Broken Water Filter.txt, Sirenproof Earmuffs.txt, Voodoo Demon Voodoo Doll.txt, Altar of the Accursed.txt
    /// - Wiki: Comet Shard.txt, Ethereal Core.txt, Phantom Heart.txt, Ectoheart.txt, Electrolyte Gel Pack.txt, Starlight Fuel Cell.txt
    /// </summary>
    public class FullFandomSmallItems : ModSystem
    {
        private delegate void orig_Buff<T>(T self, Player player, ref int buffIndex);
        private delegate void Effect(Player player, SmallItemsPlayer small, CalamityPlayer calamity);
        private delegate void orig_Inventory<T>(T self, Player player);
        private delegate bool orig_CanRightClick<T>(T self);
        private delegate bool orig_TileClick<T>(T self, int i, int j);
        private delegate void orig_TileOver<T>(T self, int i, int j);
        private delegate bool orig_TileInteract<T>(T self, int i, int j, SmartInteractScanSettings settings);
        private delegate void orig_Consume(AstralInjection self, Player player);
        private delegate float orig_Adrenaline(CalamityPlayer player);
        private delegate void orig_Spite(ref NPC.HitInfo info);

        public const int ManaPerBooster = 50;
        public const float AdrenalinePerBooster = 0.15f, CandleDefense = 0.05f, CandleDamage = 0.05f, CandleAcceleration = 0.05f;

        /// <summary>Tile that gives its buff to the players around it -> that buff.</summary>
        internal static readonly Dictionary<int, int> Auras = new();
        /// <summary>Spy weapon -> its type (WikiData/spy_types.json, tools/gen_spy_types.py).</summary>
        internal static readonly Dictionary<int, string> SpyTypes = new();
        private static int missingWeapons;
        private const BindingFlags AnyStatic = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        public override void Load()
        {
            Buff<CalciumBuff>((p, _, _) => p.noFallDmg = true);
            Buff<BoundingBuff>((p, _, _) =>
            {
                p.jumpSpeedBoost += 0.25f;
                Player.jumpHeight += 10;
                p.extraFall += 25;
            });
            Buff<Soaring>((_, small, calamity) => calamity.soaring = small.Soaring = true);
            Buff<PhotosynthesisBuff>((_, small, calamity) => calamity.photosynthesis = small.Photosynthesis = true);
            Buff<BloodfinBoost>((_, small, _) => small.Bloodfin = true);
            Buff<AstralInjectionBuff>((_, small, _) => small.AstralInjection = true);
            Buff<ShadowBuff>((p, small, calamity) => small.StartShadow(p, calamity));

            Buff<CorruptionEffigyBuff>((p, _, calamity) =>
            {
                calamity.corrEffigy = true;
                p.endurance += CorruptionEffigy.DamageReductionLoss - 0.05f;
            });
            Buff<CrimsonEffigyBuff>((p, _, calamity) =>
            {
                calamity.crimEffigy = true;
                p.GetDamage(DamageClass.Generic) += 0.15f - CrimsonEffigy.DamageBoost;
                p.statDefense += 10 - CrimsonEffigy.DefenseBoost;
            });
            Buff<PurpleCandleBuff>((p, _, _) => p.DefenseEffectiveness *= (p.DefenseEffectiveness.Value + CandleDefense) / p.DefenseEffectiveness.Value);
            Buff<BlueCandleBuff>((p, small, calamity) =>
            {
                p.moveSpeed += 0.1f;
                calamity.blueCandle = small.BlueCandle = true;
            });
            MonoModHooks.Add(typeof(YellowCandleBuff).GetMethod("ModifyHitInfo_Spite", AnyStatic), (orig_Spite orig, ref NPC.HitInfo info) =>
            {
                if (FandomMode.IsFull)
                    info.Damage += (int)(info.SourceDamage * CandleDamage);
                else
                    orig(ref info);
            });

            NoClick<Tiles.BlueCandle>();
            NoClick<Tiles.PinkCandle>();
            NoClick<Tiles.PurpleCandle>();
            NoClick<Tiles.YellowCandle>();
            NoClick<Tiles.CorruptionEffigy>();
            NoClick<Tiles.CrimsonEffigy>();

            Favorite<AntiCystOintment>((i, on) => i.Enabled = on);
            Favorite<AntiTumorOintment>((i, on) => i.Enabled = on);
            Favorite<BleachBall>((i, on) => i.Enabled = on);
            Favorite<BrokenWaterFilter>((i, on) => i.Enabled = on);
            Favorite<SirenproofEarMuffs>((i, on) => i.Enabled = on);
            Favorite<VoodooDemonVoodooDoll>((i, on) => i.Enabled = on);

            MonoModHooks.Add(typeof(AstralInjection).GetMethod(nameof(ModItem.OnConsumeItem)), (orig_Consume orig, AstralInjection self, Player player) =>
            {
                if (FandomMode.IsFull)
                    Inject(player);
                else
                    orig(self, player);
            });
            MonoModHooks.Add(typeof(CalamityUtils).GetMethod(nameof(CalamityUtils.GetAdrenalineDamage)), (orig_Adrenaline orig, CalamityPlayer player) =>
            {
                float boost = orig(player);
                if (!FandomMode.IsFull)
                    return boost;
                int boosters = (player.adrenalineBoostOne ? 1 : 0) + (player.adrenalineBoostTwo ? 1 : 0) + (player.adrenalineBoostThree ? 1 : 0);
                return boost + boosters * (AdrenalinePerBooster - CalamityBooster);
            });
            SelfTest.ExtraChecks.Add(Check);
        }

        /// <summary>What Calamity gives for each booster of the Adrenaline (BalancingConstants, internal).</summary>
        private static readonly float CalamityBooster = (float)typeof(BalancingConstants).GetField("AdrenalineDamagePerBooster", AnyStatic).GetValue(null);

        private static void Buff<T>(Effect effect) where T : ModBuff
        {
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModBuff.Update), [typeof(Player), typeof(int).MakeByRefType()]), (orig_Buff<T> orig, T self, Player player, ref int buffIndex) =>
            {
                if (FandomMode.IsFull)
                    effect(player, player.GetModPlayer<SmallItemsPlayer>(), player.Calamity());
                else
                    orig(self, player, ref buffIndex);
            });
        }

        /// <summary>The candles and effigies work around them: nothing to click on.</summary>
        private static void NoClick<T>() where T : ModTile
        {
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModTile.RightClick)), (orig_TileClick<T> orig, T self, int i, int j) => !FandomMode.IsFull && orig(self, i, j));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModTile.HasSmartInteract)),
                (orig_TileInteract<T> orig, T self, int i, int j, SmartInteractScanSettings settings) => !FandomMode.IsFull && orig(self, i, j, settings));
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModTile.MouseOver)), (orig_TileOver<T> orig, T self, int i, int j) =>
            {
                if (!FandomMode.IsFull)
                    orig(self, i, j);
            });
        }

        /// <summary>"Favorite this item to prevent..."</summary>
        private static void Favorite<T>(Action<T, bool> enable) where T : ModItem
        {
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.UpdateInventory)), (orig_Inventory<T> orig, T self, Player player) =>
            {
                if (FandomMode.IsFull)
                    enable(self, self.Item.favorited);
                orig(self, player);
            });
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.CanRightClick)), (orig_CanRightClick<T> orig, T self) => !FandomMode.IsFull && orig(self));
        }

        /// <summary>"at the cost of the player losing 5 health and being inflicted with the Mana Sickness debuff" (3 seconds)</summary>
        private static void Inject(Player player)
        {
            player.AddBuff(BuffID.ManaSickness, 180);
            player.statLife -= 5;
            if (player.whoAmI != Main.myPlayer)
                return;
            player.HealEffect(-5);
            if (player.statLife <= 0)
                player.KillMe(PlayerDeathReason.ByCustomReason(ModContent.GetInstance<FullFandomSmallItems>().Mod.GetLocalization("AstralInjectionDeath").ToNetworkText(player.name)), 1000, 0);
        }

        public override void PostSetupContent()
        {
            Auras.Clear();
            if (!FandomMode.IsFull)
                return;
            Auras[ModContent.TileType<Tiles.BlueCandle>()] = ModContent.BuffType<BlueCandleBuff>();
            Auras[ModContent.TileType<Tiles.PinkCandle>()] = ModContent.BuffType<PinkCandleBuff>();
            Auras[ModContent.TileType<Tiles.PurpleCandle>()] = ModContent.BuffType<PurpleCandleBuff>();
            Auras[ModContent.TileType<Tiles.YellowCandle>()] = ModContent.BuffType<YellowCandleBuff>();
            Auras[ModContent.TileType<Tiles.CorruptionEffigy>()] = ModContent.BuffType<CorruptionEffigyBuff>();
            Auras[ModContent.TileType<Tiles.CrimsonEffigy>()] = ModContent.BuffType<CrimsonEffigyBuff>();
            foreach (int buff in Auras.Values)
            {
                // Calamity keeps these buffs until the player leaves the world
                BuffID.Sets.TimeLeftDoesNotDecrease[buff] = false;
                Main.persistentBuff[buff] = false;
                Main.buffNoSave[buff] = true;
            }
        }

        public override void PostAddRecipes()
        {
            SpyTypes.Clear();
            missingWeapons = 0;
            var types = JsonSerializer.Deserialize<Dictionary<string, string[]>>(Mod.GetFileBytes("WikiData/spy_types.json"));
            foreach ((string kind, string[] names) in types)
                foreach (string name in names)
                {
                    int type = WikiRecipes.ResolveItem(name);
                    if (type > 0)
                        SpyTypes.TryAdd(type, kind);
                    else
                        missingWeapons++;
                }
        }

        public override void Unload()
        {
            Auras.Clear();
            SpyTypes.Clear();
        }

        private static void Check(SelfTest test)
        {
            bool full = FandomMode.IsFull;
            static Player With<T>(Action<Player> prepare = null) where T : ModBuff
            {
                Player player = new() { whoAmI = Main.maxPlayers };
                player.statLifeMax2 = player.statLife = 400;
                prepare?.Invoke(player);
                int index = 0;
                ModContent.GetInstance<T>().Update(player, ref index);
                return player;
            }
            static bool Near(float a, float b) => Math.Abs(a - b) < 0.001f;

            test.Expect(With<CalciumBuff>().noFallDmg == full, "Calcium Potion: no fall damage in Full Fandom only");
            test.Expect(With<BoundingBuff>().extraFall == (full ? 25 : 0), "Bounding Potion: 25 more blocks of fall in Full Fandom only");
            Player still = With<PhotosynthesisBuff>();
            int regen = SmallItemsPlayer.PhotosynthesisRegen(true) - SmallItemsPlayer.PhotosynthesisRegen(false);
            test.Expect(still.GetModPlayer<SmallItemsPlayer>().Photosynthesis == full && regen == 28, "Photosynthesis Potion: life regen of the wiki in Full Fandom only");
            test.Expect(Near(With<CrimsonEffigyBuff>().GetDamage(DamageClass.Generic).Additive, full ? 1.05f : 1f), "Crimson Effigy: 5% more damage than in Calamity, in Full Fandom only");
            float effect = With<PurpleCandleBuff>(p => p.DefenseEffectiveness = MultipliableFloat.One * 0.5f).DefenseEffectiveness.Value - 0.5f;
            test.Expect(Near(effect, full ? CandleDefense : ResilientCandle.DefenseRatioBonus), $"Resilient Candle: {effect:0.###} more of the defense");
            test.Expect(Auras.Count == (full ? 6 : 0) && Auras.Values.All(b => !BuffID.Sets.TimeLeftDoesNotDecrease[b]), "candles and effigies: buff around them in Full Fandom only");

            CalamityPlayer angry = new Player().Calamity();
            float before = angry.GetAdrenalineDamage();
            angry.adrenalineBoostOne = angry.adrenalineBoostThree = true;
            float gained = angry.GetAdrenalineDamage() - before;
            test.Expect(Near(gained, full ? 0.3f : 0.4f), $"Adrenaline: +{gained:0.##} damage with two boosters");

            Item ball = new(ModContent.ItemType<BleachBall>());
            Player careful = new() { whoAmI = Main.maxPlayers };
            ItemLoader.UpdateInventory(ball, careful);
            test.Expect(careful.Calamity().disableNaturalScourgeSpawns != full, "Bleach Ball: needs to be a favorite in Full Fandom");
            test.Expect(ItemLoader.CanRightClick(ball) != full, "Bleach Ball: no toggle in Full Fandom");

            Item dime = new(ModContent.ItemType<ThiefsDime>()), relic = new(ModContent.ItemType<RelicOfConvergence>());
            test.Expect(dime.accessory == full && dime.buffType > 0 != full, "Thief's Dime: covering in Full Fandom, pet in Calamity++");
            test.Expect(relic.shoot == ModContent.ProjectileType<ConvergingCrystal>() == full, "Relic of Convergence: crystal of 2022 in Full Fandom only");
            foreach (string kind in new[] { "Boomerangs", "Javelins", "Bombs", "Spiky balls", "Daggers" })
                test.Expect(SpyTypes.Values.Count(k => k == kind) >= 10, $"Shadow Potion: {SpyTypes.Values.Count(k => k == kind)} {kind} known");
            test.Expect(missingWeapons == 0, $"Shadow Potion: {missingWeapons} spy weapons of the wiki not found");
        }
    }

    /// <summary>Auras of the candles and effigies: "nearby players".</summary>
    public class SmallItemsTiles : GlobalTile
    {
        public override void NearbyEffects(int i, int j, int type, bool closer)
        {
            if (FullFandomSmallItems.Auras.TryGetValue(type, out int buff) && Main.LocalPlayer is { active: true, dead: false } player)
                player.AddBuff(buff, 20);
        }
    }

    public class SmallItemsItem : GlobalItem
    {
        public const int DimeDamage = 100;
        private const float DimeKnockback = 6f;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<AstralInjection>())
                item.buffTime = 300;
            else if (item.type == ModContent.ItemType<RelicOfConvergence>())
                item.shoot = ModContent.ProjectileType<ConvergingCrystal>();
            else if (item.type == ModContent.ItemType<ThiefsDime>())
            {
                item.accessory = true;
                item.useStyle = item.shoot = item.buffType = item.useTime = item.useAnimation = 0;
                item.UseSound = null;
            }
        }

        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            if (item.type != ModContent.ItemType<ThiefsDime>())
                return;
            player.GetModPlayer<SmallItemsPlayer>().Dime = true;
            int coin = ModContent.ProjectileType<OrbitingDime>();
            if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[coin] < 1)
                Projectile.NewProjectile(player.GetSource_Accessory(item), player.Center, Vector2.Zero, coin,
                    (int)player.GetTotalDamage<RogueDamageClass>().ApplyTo(DimeDamage), DimeKnockback, player.whoAmI);
        }

        /// <summary>"increases wing flight time and horizontal flight speed by 10%"</summary>
        public override void HorizontalWingSpeeds(Item item, Player player, ref float speed, ref float acceleration)
        {
            if (player.GetModPlayer<SmallItemsPlayer>().Soaring)
                speed *= 1.1f;
        }

        /// <summary>Altar of the Accursed: "During the battle, heart pickups only heal for half as much".</summary>
        public override bool OnPickup(Item item, Player player)
        {
            if (item.type is not (ItemID.Heart or ItemID.CandyApple or ItemID.CandyCane) || !NPC.AnyNPCs(ModContent.NPCType<SupremeCalamitas>()))
                return true;
            SoundEngine.PlaySound(SoundID.Grab, player.Center);
            player.Heal(10);
            return false;
        }
    }

    public class SmallItemsPlayer : ModPlayer
    {
        private const int ShadowDelay = 30;

        public bool Soaring, Photosynthesis, Bloodfin, AstralInjection, BlueCandle, Dime, Shadow;
        private int shadowCooldown;

        public override void ResetEffects() => Soaring = Photosynthesis = Bloodfin = AstralInjection = BlueCandle = Dime = Shadow = false;

        /// <summary>"provides 6 additional life regen when the player isn't moving. The regeneration increases to 34 during the daytime"</summary>
        internal static int PhotosynthesisRegen(bool day) => day ? 34 : 6;

        public override void UpdateLifeRegen()
        {
            if (Photosynthesis && Player.StandingStill() && Player.itemAnimation == 0)
            {
                Player.lifeRegen += PhotosynthesisRegen(Main.dayTime);
                if (Player.statLife < Player.statLifeMax2 && Main.rand.NextBool(2))
                {
                    Vector2 offset = Main.rand.NextVector2CircularEdge(34f, 34f);
                    Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.CopperCoin, offset * -0.06f, 200);
                    dust.noGravity = true;
                    dust.fadeIn = 1.3f;
                }
            }
            // "boosts the player's life regen by 5, and an additional 5 while the player is suffering from a damage over time debuff.
            // [...] If the player is below 75% life, they receive an additional 4 life regen."
            if (Bloodfin)
                Player.lifeRegen += 5 + (Player.lifeRegen < 0 ? 5 : 0) + (Player.statLife < Player.statLifeMax2 * 0.75f ? 4 : 0);
        }

        public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
        {
            base.ModifyMaxStats(out health, out mana);
            if (!FandomMode.IsFull)
                return;
            CalamityPlayer calamity = Player.Calamity();
            mana.Base = (calamity.cShard ? FullFandomSmallItems.ManaPerBooster - CometShard.ManaBoost : 0)
                + (calamity.eCore ? FullFandomSmallItems.ManaPerBooster - EtherealCore.ManaBoost : 0)
                + (calamity.pHeart ? FullFandomSmallItems.ManaPerBooster - PhantomHeart.ManaBoost : 0);
        }

        /// <summary>"+180 mana regen per second"</summary>
        public override void PostUpdateMiscEffects()
        {
            if (shadowCooldown > 0)
                shadowCooldown--;
            if (AstralInjection)
                Player.statMana = Math.Min(Player.statMana + 3, Player.statManaMax2);
        }

        public override void PostUpdateRunSpeeds()
        {
            if (BlueCandle)
                Player.runAcceleration *= (1f + FullFandomSmallItems.CandleAcceleration) / (1f + WeightlessCandle.AccelerationBoost);
            // Relic of Convergence: "it slows the player's movement speed by 50%"
            if (FandomMode.IsFull && Player.ownedProjectileCounts[ModContent.ProjectileType<ConvergingCrystal>()] > 0)
            {
                Player.maxRunSpeed *= 0.5f;
                Player.accRunSpeed *= 0.5f;
                Player.runAcceleration *= 0.5f;
            }
        }

        /// <summary>Soaring Potion: "restores a fraction of the player's wing time whenever an enemy is hit by a true melee weapon".</summary>
        private void RestoreFlight()
        {
            if (!Soaring || Player.wingTimeMax <= 0)
                return;
            float swing = 0.85f + Player.HeldItem.useTime * Player.HeldItem.useAnimation / 3600f;
            float stats = Player.GetTotalDamage<MeleeDamageClass>().Additive * Player.GetTotalCritChance<MeleeDamageClass>() / 10f;
            Player.wingTime = Math.Min(Player.wingTime + (int)(swing * (Player.wingTimeMax / 20f + stats)), Player.wingTimeMax);
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (item.IsTrueMelee())
                RestoreFlight();
        }

        // Shadow Potion

        internal void StartShadow(Player player, CalamityPlayer calamity)
        {
            Shadow = calamity.shadow = true;
            // 10%, of which Calamity gives 8
            calamity.accStealthGenBoost += 0.02f;
            player.buffImmune[BuffID.Invisibility] = true;
            // "invisible and reduces aggro while not attacking", "The player will turn visible if any bosses are alive"
            if (player.itemAnimation == 0 && !CalamityPlayer.areThereAnyDamnBosses)
            {
                player.invis = true;
                player.aggro -= 400;
            }
            switch (FullFandomSmallItems.SpyTypes.GetValueOrDefault(player.HeldItem.type))
            {
                case "Boomerangs":
                    player.GetDamage<RogueDamageClass>() += 0.1f;
                    break;
                case "Javelins":
                    player.GetArmorPenetration<RogueDamageClass>() += 5;
                    break;
                case "Bombs":
                    calamity.rogueVelocity += 0.1f;
                    break;
                case "Spiky balls":
                    player.GetCritChance<RogueDamageClass>() += 10;
                    break;
                case "Daggers":
                    calamity.accStealthGenBoost += 0.08f;
                    break;
            }
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (proj.IsTrueMelee())
                RestoreFlight();
            // "For stealth strikes, the additional projectiles only trigger for the first five enemies hit."
            if (!Shadow || shadowCooldown > 0 || Player.whoAmI != Main.myPlayer || !proj.CountsAsClass<RogueDamageClass>()
                || proj.Calamity().stealthStrike && proj.Calamity().stealthStrikeHitCount > 5)
                return;
            (int type, float ratio, float speed) = FullFandomSmallItems.SpyTypes.GetValueOrDefault(Player.HeldItem.type) switch
            {
                "Boomerangs" => (ProjectileID.SpectreWrath, 0.2f, 6f),
                "Javelins" => (ModContent.ProjectileType<PenumbraSoul>(), 0.1f, 18f),
                "Bombs" => (ModContent.ProjectileType<ShadowBlackHole>(), 0.05f, 0f),
                "Spiky balls" => (ModContent.ProjectileType<CosmicScythe>(), 0.05f, 6f),
                "Daggers" => (ModContent.ProjectileType<EquanimityDarkShard>(), 0.15f, 10f),
                _ => (0, 0f, 0f),
            };
            if (type == 0)
                return;
            shadowCooldown = ShadowDelay;
            // "They have a damage softcap of 60, any higher is 90% less effective."
            int damage = Math.Max(1, CalamityUtils.DamageSoftCap(proj.damage * ratio, 60));
            Projectile shot = Projectile.NewProjectileDirect(Player.GetSource_OnHit(target), proj.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * speed, type, damage, 3f, Player.whoAmI);
            shot.DamageType = DamageClass.Generic;
        }
    }
}
