using System;
using System.Collections.Generic;
using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Buffs.Cooldowns;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Buffs.Summon;
using CalamityMod.CalPlayer;
using CalamityMod.Cooldowns;
using CalamityMod.Items.Accessories;
using CalamityMod.Items.Fishing.AstralCatches;
using CalamityMod.Projectiles.Summon;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Calamity accessories that the wiki describes with other effects, in Full Fandom. Calamity 2.2 reworked most of them; its version
    /// is kept in Calamity++. Tooltips: WikiData/tooltips.json.
    /// - Wiki: Abyssal Amulet.txt, Lumenous Amulet.txt, Blazing Core.txt, Bloody Worm Scarf.txt, Core of the Blood God.txt
    /// - Wiki: Corrupt Flask.txt, Crimson Flask.txt, Deadshot Brooch.txt, Eldritch Soul Artifact.txt, Elemental Quiver.txt
    /// - Wiki: Godly Soul Artifact.txt, Raider's Talisman.txt, Vampiric Talisman.txt, Rotten Dogtooth.txt, Spectral Veil.txt
    /// - Wiki: Ursa Sergeant.txt, Void of Extinction.txt, Yharim's Insignia.txt, Dark God's Sheath.txt, Grand Gelatin.txt
    /// - Wiki: Gravistar Sabaton.txt, Astral Arcanum.txt, Sand Shark Tooth Necklace.txt, Reaper Tooth Necklace.txt
    /// </summary>
    public class FullFandomAccessories : GlobalItem
    {
        private delegate void orig_Accessory<T>(T self, Player player, bool hideVisual);

        /// <summary>Item type to effect, for the self-test and for AppliesToEntity.</summary>
        private static readonly Dictionary<int, Action<Player>> Effects = new();

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => FandomMode.IsFull && Effects.ContainsKey(entity.type);

        public override void SetDefaults(Item item)
        {
            if (item.type == ModContent.ItemType<BloodyWormScarf>())
                item.defense = 7;
            else if (item.type == ModContent.ItemType<DeadshotBrooch>() || item.type == ModContent.ItemType<PlanebreakersPouch>())
                item.defense = 5;
        }

        /// <summary>"Cannot be equipped if the player is wearing the Void of Calamity covering, and vice versa."</summary>
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
        {
            int extinction = ModContent.ItemType<Apollyon>(), calamity = ModContent.ItemType<VoidofCalamity>();
            return !(equippedItem.type == extinction && incomingItem.type == calamity || equippedItem.type == calamity && incomingItem.type == extinction);
        }

        internal static void Add<T>(Action<Player> effect) where T : ModItem
        {
            Effects[ModContent.ItemType<T>()] = effect;
            MonoModHooks.Add(typeof(T).GetMethod(nameof(ModItem.UpdateAccessory)), (orig_Accessory<T> orig, T self, Player player, bool hideVisual) =>
            {
                if (FandomMode.IsFull)
                    effect(player);
                else
                    orig(self, player, hideVisual);
            });
        }

        private static AccessoryPlayer Of(Player player) => player.GetModPlayer<AccessoryPlayer>();

        private static void Artemis(Player player, float damage)
        {
            player.GetDamage(DamageClass.Ranged) += damage;
            player.GetCritChance(DamageClass.Ranged) += 5;
            player.Calamity().ammoCost *= 0.8f;
            player.lifeRegen += 2;
            player.pickSpeed -= 0.15f;
        }

        private static void Flask(Player player, bool inBiome)
        {
            if (!inBiome)
                return;
            player.statDefense += 3;
            player.endurance += 0.07f;
        }

        public override void Load()
        {
            Add<SeaSpiritAmulet>(p => Of(p).Amulet(p, 0.1f));
            Add<DiamondOfTheDeep>(p =>
            {
                Of(p).Amulet(p, 0.25f);
                p.Calamity().abyssDarkness -= AccessoryPlayer.AbyssLight;
            });
            Add<DivineProvidence>(p =>
            {
                p.endurance += 0.1f;
                p.Calamity().abyssDarkness -= AccessoryPlayer.AbyssLight;
                Of(p).BlazingCore = true;
            });
            Add<BloodyWormScarf>(p =>
            {
                p.endurance += 0.07f;
                p.GetDamage(DamageClass.Melee) += 0.07f;
                p.GetAttackSpeed(DamageClass.Melee) += 0.07f;
            });
            Add<ChaliceOfTheBloodGod>(p =>
            {
                p.GetDamage(DamageClass.Generic) += 0.08f;
                p.endurance += 0.08f;
                Of(p).BloodGod = true;
            });
            Add<FleshTotem>(p => Of(p).FleshTotem = true);
            Add<UnholyTonic>(p => Flask(p, p.ZoneCorrupt));
            Add<ViciousTonic>(p => Flask(p, p.ZoneCrimson));
            Add<DeadshotBrooch>(p => Artemis(p, 0.1f));
            Add<PlanebreakersPouch>(p =>
            {
                Artemis(p, 0.15f);
                p.magicQuiver = true;
            });
            Add<FragmentsOfAnotherWorld>(p =>
            {
                p.GetAttackSpeed(DamageClass.Melee) += 0.1f;
                p.GetDamage<RogueDamageClass>() += 0.15f;
                p.manaCost *= 0.85f;
                p.maxMinions += 2;
                Of(p).Eldritch = true;
            });
            Add<FadedIdolatry>(p =>
            {
                if (p.HasBuff<FieryDraconidBuff>())
                    p.maxMinions += p.ownedProjectileCounts[ModContent.ProjectileType<FieryDraconid>()];
            });
            Add<RaidersTalisman>(p =>
            {
                Of(p).Raider = true;
                p.GetDamage<RogueDamageClass>() += Of(p).RaiderCrits * 0.001f;
            });
            Add<VampiricTalisman>(p =>
            {
                p.GetDamage<RogueDamageClass>() += 0.12f;
                Of(p).Vampiric = true;
            });
            Add<RottenDogtooth>(p =>
            {
                p.Calamity().bonusStealthDamage += 0.1;
                p.Calamity().flatStealthLossReduction += 1;
                Of(p).Dogtooth = true;
            });
            Add<SpectralVeil>(p =>
            {
                p.moveSpeed += 0.1f;
                p.Calamity().stealthGenMoving += 0.2f;
                Of(p).Veil = true;
            });
            Add<UrsaSergeant>(p =>
            {
                p.moveSpeed -= 0.15f;
                p.buffImmune[ModContent.BuffType<AstralInfectionDebuff>()] = true;
                p.buffImmune[BuffID.Rabies] = true;
                Of(p).Ursa = true;
            });
            Add<Apollyon>(p =>
            {
                p.GetDamage(DamageClass.Generic) += p.lavaWet ? 0.4f : 0.15f;
                p.lavaRose = true;
                p.lavaMax += 240;
                Of(p).Extinction = true;
            });
            Add<AscendantInsignia>(p =>
            {
                p.GetAttackSpeed(DamageClass.Melee) += 0.1f;
                p.GetDamage(DamageClass.Melee) += 0.1f;
                p.GetDamage<TrueMeleeDamageClass>() += 0.1f;
                p.kbGlove = true;
                p.lavaMax += 240;
                Of(p).Insignia = true;
            });
            Add<DarkMatterSheath>(p =>
            {
                p.Calamity().rogueStealthMax += 0.2f;
                p.Calamity().rogueVelocity += 1f;
                if (p.ZoneSkyHeight)
                    p.GetCritChance<RogueDamageClass>() += 20;
                Of(p).Sheath = true;
            });
            Add<GrandGelatin>(p =>
            {
                p.moveSpeed += 0.1f;
                p.jumpSpeedBoost += 0.5f;
                p.statLifeMax2 += 20;
                p.statManaMax2 += 20;
                p.Calamity().flatStealthLossReduction += 5;
                if (p.StandingStill() && p.itemAnimation == 0)
                {
                    p.lifeRegen += 4;
                    p.manaRegenBonus += 4;
                }
            });
            Add<InterstellarStompers>(p => Of(p).Sabaton = true);
            Add<Radiance>(p =>
            {
                p.buffImmune[ModContent.BuffType<AstralInfectionDebuff>()] = true;
                Of(p).Arcanum = true;
            });
            Add<SandSharkToothNecklace>(p =>
            {
                Of(p).AllStats += 0.1f;
                Of(p).SandShark = true;
                p.GetArmorPenetration(DamageClass.Generic) += 10;
            });
            Add<ReaperToothNecklace>(p =>
            {
                Of(p).AllStats += 0.15f;
                Of(p).ReaperShark = true;
                p.GetArmorPenetration(DamageClass.Generic) += 15;
            });
            Debug.SelfTest.ExtraChecks.Add(Check);
        }

        public override void Unload() => Effects.Clear();

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;

            Player Wear<T>() where T : ModItem
            {
                Player player = new() { whoAmI = Main.maxPlayers };
                ItemLoader.UpdateAccessory(ContentSamples.ItemsByType[ModContent.ItemType<T>()].Clone(), player, true);
                return player;
            }
            static bool Near(float a, float b) => Math.Abs(a - b) < 0.001f;

            int expected = 25 + FullFandomAccessories2.Count + FullFandomAccessories3.Count;
            test.Expect(Effects.Count == expected, $"wiki accessories: {Effects.Count}/{expected} hooked");
            test.Expect(Of(Wear<FleshTotem>()).FleshTotem == full && Wear<FleshTotem>().Calamity().fleshTotem != full, "Flesh Totem: halves contact damage in Full Fandom only");
            Player blood = Wear<ChaliceOfTheBloodGod>();
            test.Expect(Of(blood).BloodGod == full && Near(blood.endurance, 0.08f) == full, $"Core of the Blood God: 8% damage reduction in Full Fandom only ({blood.endurance})");
            Player scarf = Wear<BloodyWormScarf>();
            int defense = ContentSamples.ItemsByType[ModContent.ItemType<BloodyWormScarf>()].defense;
            test.Expect(Near(scarf.endurance, full ? 0.07f : 0.1f) && defense == 7 == full, $"Bloody Worm Scarf: endurance {scarf.endurance}, defense {defense}");
            test.Expect(Wear<FragmentsOfAnotherWorld>().maxMinions == (full ? 3 : 1), "Eldritch Soul Artifact: 2 minions in Full Fandom only");
            test.Expect(Near(Wear<DarkMatterSheath>().Calamity().rogueVelocity, full ? 2f : 1f), "Dark God's Sheath: spy velocity doubled in Full Fandom only");
            test.Expect(Wear<DivineProvidence>().noKnockback != full, "Blazing Core: no parry in Full Fandom");
            test.Expect(Wear<AscendantInsignia>().kbGlove == full, "Yharim's Insignia: melee knockback in Full Fandom only");

            Player shark = Wear<ReaperToothNecklace>();
            test.Expect(Of(shark).ReaperShark == full && Near(shark.GetArmorPenetration(DamageClass.Generic), full ? 15f : 30f), $"Reaper Tooth Necklace: shark in Full Fandom only (armor penetration {shark.GetArmorPenetration(DamageClass.Generic)})");
            test.Expect(Of(Wear<Radiance>()).Arcanum == full, "Astral Arcanum: teleport menu in Full Fandom only");

            Player raider = new() { whoAmI = Main.maxPlayers };
            float before = raider.GetTotalDamage<RogueDamageClass>().ApplyTo(100f);
            Of(raider).RaiderCrits = AccessoryPlayer.MaxRaiderCrits;
            ItemLoader.UpdateAccessory(ContentSamples.ItemsByType[ModContent.ItemType<RaidersTalisman>()].Clone(), raider, true);
            float gain = raider.GetTotalDamage<RogueDamageClass>().ApplyTo(100f) - before;
            test.Expect(Math.Abs(gain - (full ? 15f : 0f)) < 0.01f, $"Raider's Talisman: {gain:0.#}% spy damage after 150 critical hits");

            Item extinction = ContentSamples.ItemsByType[ModContent.ItemType<Apollyon>()], calamity = ContentSamples.ItemsByType[ModContent.ItemType<VoidofCalamity>()];
            test.Expect(!full || !ItemLoader.CanAccessoryBeEquippedWith(raider, calamity, extinction), "Void of Extinction: not with the Void of Calamity in Full Fandom");
        }
    }

    /// <summary>Effects of the accessories above that need more than a stat.</summary>
    public class AccessoryPlayer : ModPlayer
    {
        public const int MaxRaiderCrits = 150;
        /// <summary>[choix] "a moderate amount of light in the Abyss": as much as a Night Owl Potion.</summary>
        public const float AbyssLight = 0.4f;
        private const int ContactCooldown = 60 * 20, VeilCooldown = 60 * 70, FallTime = 60 * 5, SabatonCooldown = 60 * 8, FireballDelay = 60 * 10;

        public bool Crush, BlazingCore, BloodGod, Eldritch, Raider, Vampiric, Dogtooth, Veil, Ursa, Extinction, Insignia, Sheath, Sabaton, Arcanum, SandShark, ReaperShark, FleshTotem;
        /// <summary>Tooth necklaces: "all of the player's stats will increase".</summary>
        public float AllStats;
        private float abyssLife;
        private int fallTimer, sabatonTimer, fireballTimer;

        /// <summary>Critical hits counted by the Raider's Talisman: kept without the talisman, lost on death and on leaving the world.</summary>
        public int RaiderCrits;

        public void Amulet(Player player, float life)
        {
            Crush = true;
            abyssLife = Math.Max(abyssLife, life);
            player.buffImmune[ModContent.BuffType<CrushDepth>()] = true;
        }

        public override void ResetEffects()
        {
            Crush = BlazingCore = BloodGod = Eldritch = Raider = Vampiric = Dogtooth = Veil = Ursa = Extinction = Insignia = Sheath = Sabaton = Arcanum = SandShark = ReaperShark = FleshTotem = false;
            abyssLife = AllStats = 0f;
        }

        public override void UpdateDead()
        {
            RaiderCrits = 0;
            fallTimer = 0;
        }

        public override void OnEnterWorld() => RaiderCrits = 0;

        public override void PostUpdateMiscEffects()
        {
            if (sabatonTimer > 0)
                sabatonTimer--;

            float life = (BloodGod ? 0.1f : 0f) + (Player.Calamity().ZoneAbyss ? abyssLife : 0f);
            Player.statLifeMax2 += (int)(Player.statLifeMax * life);
            if (Insignia && Player.statLife <= Player.statLifeMax2 / 2)
                Player.GetDamage(DamageClass.Generic) += 0.1f;

            if (AllStats > 0f)
                BoostStats();
            if (Extinction)
                RainFire();
            UpdateFall();
            UpdateShark<BabyReaperShark, ReaperSharkBuff>(ReaperShark, BabyReaperShark.Damage);
            UpdateShark<NecklaceSandShark, SandSharkBuff>(SandShark, NecklaceSandShark.Damage);
        }

        /// <summary>[choix] "All stats": damage, critical strike chance, melee speed, movement speed, maximum life and mana, and defense.</summary>
        private void BoostStats()
        {
            Player.GetDamage(DamageClass.Generic) += AllStats;
            Player.GetCritChance(DamageClass.Generic) += AllStats * 100f;
            Player.GetAttackSpeed(DamageClass.Melee) += AllStats;
            Player.moveSpeed += AllStats;
            Player.statLifeMax2 += (int)(Player.statLifeMax * AllStats);
            Player.statManaMax2 += (int)(Player.statManaMax * AllStats);
            Player.statDefense *= 1f + AllStats;
        }

        private void UpdateShark<TShark, TBuff>(bool worn, int damage) where TShark : NecklaceShark where TBuff : SharkBuff
        {
            if (!worn || Player.whoAmI != Main.myPlayer)
                return;
            Player.AddBuff(ModContent.BuffType<TBuff>(), 2);
            int type = ModContent.ProjectileType<TShark>();
            if (Player.ownedProjectileCounts[type] > 0)
                return;
            int shark = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, type, (int)Player.GetTotalDamage(DamageClass.Summon).ApplyTo(damage), 4f, Player.whoAmI);
            Main.projectile[shark].originalDamage = damage;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (Arcanum && ArcanumMenu.Toggle.JustPressed)
                ArcanumMenu.OnKey(Player);
            if ((SandShark || ReaperShark) && ArcanumMenu.SharkRecall.JustPressed)
                NecklaceShark.Recall(Player);
        }

        /// <summary>Share of the bosses defeated, as The Community counts it (internal to Calamity).</summary>
        private static readonly Func<bool, float> CommunityPower =
            typeof(TheCommunity).GetMethod("CalculatePower", BindingFlags.NonPublic | BindingFlags.Static).CreateDelegate<Func<bool, float>>();

        /// <summary>Runs after the damaging debuffs.</summary>
        public override void UpdateLifeRegen()
        {
            if (Arcanum)
            {
                bool suffering = Player.lifeRegen < 0, drunk = Player.Calamity().alcoholPoisonLevel > 0;
                Player.lifeRegen += drunk ? 2 : suffering ? 6 : 3;
                if (suffering)
                    Player.statDefense += 15;
            }
            CalamityPlayer calamity = Player.Calamity();
            // Page of The Community: an alcohol lowers its regeneration to 1. Calamity has just added the whole bonus, only to a negative regeneration.
            if (FandomMode.IsFull && calamity.community && calamity.alcoholPoisonLevel > 0 && Player.lifeRegen < 0)
                Player.lifeRegen -= (int)(CommunityPower(false) * TheCommunity.RegenMultiplier);
            if (!Ursa)
                return;
            float ratio = Player.statLife / (float)Player.statLifeMax2;
            int regen = ratio <= 0.15f ? 3 : ratio <= 0.25f ? 2 : ratio <= 0.5f ? 1 : 0;
            Player.lifeRegen += regen;
            Player.lifeRegenTime += regen;
        }

        public override void GetHealLife(Item item, bool quickHeal, ref int healValue)
        {
            if (BloodGod)
                healValue = (int)(healValue * 1.15f);
        }

        public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (Eldritch && item.CountsAsClass(DamageClass.Ranged))
                velocity *= 1.25f;
        }

        // Hits taken

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            int cooldown = ModContent.BuffType<FleshTotemCooldown>();
            if (!BloodGod && !FleshTotem || Player.HasBuff(cooldown))
                return;
            Player.AddBuff(cooldown, ContactCooldown);
            modifiers.FinalDamage *= 0.5f;
        }

        public override bool FreeDodge(Player.HurtInfo info)
        {
            if (!Veil || Player.HasCooldown(GlobalDodge.ID) || Player.Calamity().disableAllDodges)
                return false;
            Player.AddCooldown(GlobalDodge.ID, VeilCooldown);
            Player.SetImmuneTimeForAllTypes(Player.longInvince ? 100 : 60);
            SoundEngine.PlaySound(SoundID.Item8, Player.Center);
            for (int i = 0; i < 40; i++)
                Dust.NewDustPerfect(Player.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(8f, 8f), 100, default, 1.5f).noGravity = true;
            return true;
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            int sun = ModContent.ProjectileType<CoreSun>();
            if (BlazingCore && Player.whoAmI == Main.myPlayer && Player.ownedProjectileCounts[sun] < 1)
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, sun, CoreSun.Damage, 0f, Player.whoAmI);
        }

        // Hits dealt

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Crush)
                CalamityUtils.Inflict246DebuffsNPC(target, ModContent.BuffType<CrushDepth>());
            if (Insignia && hit.DamageType.CountsAsClass(DamageClass.Melee))
                CalamityUtils.Inflict246DebuffsNPC(target, ModContent.BuffType<HolyFlames>());
            if (Raider && hit.Crit && hit.DamageType.CountsAsClass<RogueDamageClass>() && target.damage >= 5 && !target.SpawnedFromStatue)
                RaiderCrits = Math.Min(RaiderCrits + 1, MaxRaiderCrits);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Dogtooth && proj.Calamity().stealthStrike)
                target.AddBuff(ModContent.BuffType<ArmorCrunch>(), 300);

            if (!Vampiric || !hit.Crit || !hit.DamageType.CountsAsClass<RogueDamageClass>() || Player.moonLeech || Player.whoAmI != Main.myPlayer)
                return;
            int heal = Math.Min((int)(damageDone * 0.015f), 6);
            if (heal > 0)
                Projectile.NewProjectile(proj.GetSource_OnHit(target), target.Center, Vector2.Zero, ProjectileID.VampireHeal, 0, 0f, Player.whoAmI, Player.whoAmI, heal);
        }

        // Dark God's Sheath

        /// <summary>Calamity marks the stealth strike earlier in the same update.</summary>
        public override void PostUpdate()
        {
            if (!Sheath || Player.whoAmI != Main.myPlayer || !Player.Calamity().stealthStrikeThisFrame)
                return;
            int damage = Player.GetWeaponDamage(Player.HeldItem) / 2;
            for (int i = 0; i < 3; i++)
            {
                Vector2 from = Main.MouseWorld + new Vector2(Main.rand.NextFloat(-200f, 200f), -600f);
                Vector2 to = Main.MouseWorld + Main.rand.NextVector2Circular(30f, 30f);
                Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), from, from.DirectionTo(to) * 18f, ModContent.ProjectileType<DarkMeteorBlast>(), damage, 4f, Player.whoAmI, to.Y);
            }
        }

        // Void of Extinction

        private void RainFire()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (Player.immune && Player.miscCounter % 10 == 0)
                Rain(ModContent.ProjectileType<ExtinctionFire>(), 40, 200f, 14f);
            if (++fireballTimer < FireballDelay)
                return;
            fireballTimer = 0;
            for (int i = 0; i < 2; i++)
                Rain(ModContent.ProjectileType<ExtinctionFireball>(), 70, 500f, 20f);
        }

        /// <summary>"Boosted by the average of the player's class bonuses", which AverageDamageClass is for.</summary>
        private void Rain(int type, int damage, float spread, float speed)
        {
            Vector2 from = Player.Center + new Vector2(Main.rand.NextFloat(-spread, spread), -800f);
            Vector2 velocity = from.DirectionTo(Player.Center + new Vector2(Main.rand.NextFloat(-spread, spread) * 0.5f, 0f)) * speed;
            damage = (int)Player.GetTotalDamage<AverageDamageClass>().ApplyTo(damage);
            Projectile.NewProjectile(Player.GetSource_FromThis(), from, velocity, type, damage, 5f, Player.whoAmI, Player.Center.Y);
        }

        // Gravistar Sabaton

        private void UpdateFall()
        {
            if (!Sabaton || Player.mount.Active || Player.pulley || Player.grappling[0] >= 0)
            {
                fallTimer = 0;
                return;
            }
            bool airborne = Player.velocity.Y != 0f;
            if (fallTimer == 0)
            {
                if (airborne && sabatonTimer == 0 && Player.controlDown && Player.releaseDown)
                {
                    fallTimer = FallTime;
                    sabatonTimer = SabatonCooldown;
                }
                return;
            }
            fallTimer--;
            if (airborne)
            {
                Player.gravity *= 2f;
                Player.maxFallSpeed *= 2f;
                Dust.NewDustPerfect(Player.Bottom, DustID.PurpleTorch, -Player.velocity * 0.2f, 100, default, 1.4f).noGravity = true;
                return;
            }
            fallTimer = 0;
            if (Player.whoAmI != Main.myPlayer)
                return;
            int damage = (int)Player.GetTotalDamage<RogueDamageClass>().ApplyTo(50);
            Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Bottom, Vector2.Zero, ModContent.ProjectileType<SabatonBlast>(), damage, 6f, Player.whoAmI);
        }
    }

    /// <summary>
    /// Sun of the Blazing Core: 10 s where the player was hit, 1270 damage that nothing raises, no critical hit; it draws enemies in.
    /// [choix] Bosses are not drawn in; one hit per enemy every 10 ticks; 600 px, as in the 2022 version of Calamity.
    /// </summary>
    public class CoreSun : ModProjectile
    {
        public const int Damage = 1270;
        private const float Reach = 600f;

        public override string Texture => "CalamityMod/Projectiles/Typeless/BlazingSun";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 130;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Projectile.alpha = Projectile.timeLeft > 50 ? Math.Max(Projectile.alpha - 5, 50) : Math.Min(Projectile.alpha + 5, 255);
            Projectile.rotation += 0.025f;
            Lighting.AddLight(Projectile.Center, 2.8f, 2.2f, 0.1f);
            if (Projectile.timeLeft > 40)
            {
                Vector2 offset = Main.rand.NextVector2CircularEdge(110f, 110f);
                Dust.NewDustPerfect(Projectile.Center + offset, DustID.GoldFlame, -offset * 0.05f, 0, default, 1.6f).noGravity = true;
            }
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.boss || npc.knockBackResist <= 0f || !npc.CanBeChasedBy(Projectile) || !npc.WithinRange(Projectile.Center, Reach))
                    continue;
                npc.velocity += npc.DirectionTo(Projectile.Center) * 0.15f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
    }

    /// <summary>Shared behaviour of the falling projectiles: they pass through blocks until the height in ai[0], then burst.</summary>
    public abstract class FallingBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        protected abstract int DustType { get; }
        protected virtual int BurstSize => 0;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 240;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            Projectile.tileCollide = Projectile.Center.Y >= Projectile.ai[0];
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            for (int i = 0; i < 2; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), DustType, -Projectile.velocity * 0.1f, 100, default, 1.5f).noGravity = true;
        }

        public override void OnKill(int timeLeft)
        {
            if (BurstSize == 0)
                return;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 25; i++)
                Dust.NewDustPerfect(Projectile.Center, DustType, Main.rand.NextVector2Circular(7f, 7f), 100, default, 1.8f).noGravity = true;
            Projectile.Resize(BurstSize, BurstSize);
            Projectile.Damage();
        }
    }

    /// <summary>Dark God's Sheath: [choix] 3 blasts per stealth strike, half of the weapon's damage each, from the sky to the cursor.</summary>
    public class DarkMeteorBlast : FallingBlast
    {
        protected override int DustType => DustID.Shadowflame;
        protected override int BurstSize => 90;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 1;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
        }

        public override void AI()
        {
            base.AI();
            // The cursor may be in the air
            if (Projectile.Center.Y >= Projectile.ai[0])
                Projectile.Kill();
        }
    }

    /// <summary>Void of Extinction: brimstone fire that rains while the player is invincible.</summary>
    public class ExtinctionFire : FallingBlast
    {
        protected override int DustType => DustID.LifeDrain;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180);
    }

    /// <summary>Void of Extinction: like the Inferno Fork's bolt, it bursts and leaves a lingering blaze.</summary>
    public class ExtinctionFireball : FallingBlast
    {
        protected override int DustType => DustID.LifeDrain;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180);

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);
            if (Projectile.owner == Main.myPlayer)
                Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ExtinctionBlaze>(), Projectile.damage, 0f, Projectile.owner);
        }
    }

    public class ExtinctionBlaze : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 120;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 90;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 1.2f, 0.2f, 0.2f);
            for (int i = 0; i < 6; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(60f, 60f), DustID.LifeDrain, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1.6f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 180);
    }

    /// <summary>Gravistar Sabaton: explosion on landing. [choix] 300 px wide, Astral Infection for 4 s.</summary>
    public class SabatonBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 300;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 10;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ > 0f)
                return;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 80; i++)
            {
                Vector2 velocity = (MathHelper.TwoPi * i / 80f).ToRotationVector2() * 14f;
                Dust.NewDustPerfect(Projectile.Center, i % 2 == 0 ? DustID.PurpleTorch : DustID.OrangeTorch, velocity, 100, default, 1.8f).noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 240);
    }
}
