using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Items.Weapons.Lot1130;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.CalPlayer;
using CalamityMod.Rarities;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// Batch of 30/11 (3): wiki coverings (addon pages treated like the others, rule of 29/10). Infobox values;
// both modes. Missing sources (TODO): fishing of the Catarachedrae; wiki recipes
// (WikiRecipes). Sanguine Shimmer (Sanguined Catarachedrae): Common/Shimmer/SanguineShimmer.cs (03/12).

namespace CalamityFandom.Content.Items.Accessories.Lot1130
{
    /// <summary>Covering of this batch: rarity, price, size.</summary>
    public abstract class Covering1130 : ModItem
    {
        protected abstract int Rarity { get; }
        protected abstract int SellCopper { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.accessory = true;
            Item.rare = Rarity;
            Item.value = SellCopper * 5;
        }

        protected static Covering1130Player Of(Player player) => player.GetModPlayer<Covering1130Player>();
    }

    /// <summary>
    /// Wiki: Slimy Wisdom Tooth.txt — +25% spy damage, +50 armor penetration; a stealth strike throws 4 wisdom
    /// teeth (150% of the weapon's damage) that inflict Infectious Breaks 6 s (damage over time x2, +15% damage
    /// taken) and Exo Annihilate 2 s, and give back 25% of their damage (120 HP at most).
    /// </summary>
    public class SlimyWisdomTooth : Covering1130
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 1000000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<RogueDamageClass>() += 0.25f;
            player.GetArmorPenetration<GenericDamageClass>() += 50;
            Of(player).WisdomTooth = true;
        }
    }

    /// <summary>Wiki: Yharim_s Curse.txt — 90% more damage taken, 20% more damage dealt.</summary>
    public class YharimsCurse : Covering1130
    {
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 300000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<GenericDamageClass>() *= 1.2f;
            Of(player).YharimsCurse = true;
        }
    }

    /// <summary>
    /// Wiki: Calamitous Soul Artifact.txt — the four soul artifacts together: +20% melee speed, +35% ranged
    /// projectile speed, +45% spy damage, +8 minions, -75% mana; one more minion slot per minion that
    /// takes 2 or more; damage rises near enemies (from 40 blocks, up to 700%); a killed enemy leaves a
    /// Brimstone Heart (explodes in 10 s: 6666 damage; stops 3 projectiles; touching it gives 10 HP).
    /// [technique] "Removes all negative effects from other coverings" is not done (no list of negative effects).
    /// </summary>
    public class CalamitousSoulArtifact : Covering1130
    {
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 300000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<MeleeDamageClass>() += 0.2f;
            player.GetDamage<RogueDamageClass>() += 0.45f;
            player.maxMinions += 8;
            player.manaCost -= 0.75f;
            // One slot per minion that takes at least two
            foreach (var projectile in Main.ActiveProjectiles)
                if (projectile.owner == player.whoAmI && projectile.minion && projectile.minionSlots >= 2f)
                    player.maxMinions++;
            Of(player).SoulArtifact = true;
        }
    }

    /// <summary>
    /// Wiki: Catarachedrae.txt — +5% damage reduction; 3-block aura around the cursor: -5 defense to enemies
    /// inside; clicking an enemy deals 1 damage (classless, goes through 3 enemies, knockback) and 1 more s of Hemophilia
    /// (10 s at most, 3 enemies per player, 3 clicks per second and per enemy); the player gains as much defense as the
    /// enemies lose. Dropped (1%) by Blood Moon enemies after the Hive Mind or the Perforators, in
    /// Revengeance. Thrown into the Shimmer: Drained Catarachedrae, and the Shimmer becomes sanguine (SanguineShimmer).
    /// </summary>
    public class Catarachedrae : Covering1130
    {
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 20000;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<DrainedCatarachedrae>();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.endurance += 0.05f;
            Of(player).Catarachedrae = true;
        }
    }

    /// <summary>
    /// Wiki: Drained Catarachedrae.txt — 4-block aura around the cursor; each click (30 per second at most) deals 12
    /// typeless damage (with the best class bonus) to each enemy inside and Slow 2 s. The Shimmer does not change it.
    /// </summary>
    public class DrainedCatarachedrae : Covering1130
    {
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 20000;

        public override void UpdateAccessory(Player player, bool hideVisual) => Of(player).DrainedCatarachedrae = true;
    }

    /// <summary>
    /// Wiki: Sanguined Catarachedrae.txt — an enemy hit bleeds for 4 s (6 damage per second, 5 times at most); on the 6th hit,
    /// 2-block blood explosion (50 damage, 80 in true melee, 20 from a minion, best class bonus), Slow and
    /// Obstructed 5 s. The bleeding is not a debuff (it even affects immune enemies). Source: the Sanguine
    /// Shimmer (Common/Shimmer/SanguineShimmer.cs).
    /// </summary>
    public class SanguinedCatarachedrae : Covering1130
    {
        protected override int Rarity => ItemRarityID.Orange;
        protected override int SellCopper => 20000;

        public override void UpdateAccessory(Player player, bool hideVisual) => Of(player).SanguinedCatarachedrae = true;
    }

    /// <summary>
    /// Wiki: Eternal Pillow.txt — Xun'Bakyr, necron elemental: her Phaerakh aura lowers nearby enemies' defense;
    /// knockback immunity; she fires orbs that heal the player. Fished in the Sulphurous Sea after Providence (WikiSources.cs).
    /// [choix] 20-block aura (-5 defense, like the Catarachedrae), one 5 HP orb every 3 s.
    /// </summary>
    public class EternalPillow : Covering1130
    {
        protected override int Rarity => ModContent.RarityType<PureGreen>();
        protected override int SellCopper => 90000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.noKnockback = true;
            Of(player).Elementals.Add(ModContent.ProjectileType<XunBakyr>());
        }
    }

    /// <summary>
    /// Wiki: Nameless Rat.txt — Ash, phase elemental: gives a phase dash (1 s without any damage taken) and slashes
    /// enemies, stunning them 0.5 s. Sometimes dropped when hitting an enemy with a "fighter" AI after Golem.
    /// [choix] Tabi dash (double tap), invincible for 1 s after it starts; Ash rushes at an enemy every 2 s
    /// (100 summon damage); drop: 1 in 1000 per hit.
    /// </summary>
    public class NamelessRat : Covering1130
    {
        protected override int Rarity => ItemRarityID.Yellow;
        protected override int SellCopper => 90000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (player.dashType == 0)
                player.dashType = 1;
            Of(player).PhaseDash = true;
            Of(player).Elementals.Add(ModContent.ProjectileType<Ash>());
        }
    }

    /// <summary>
    /// Wiki: Silver Heart.txt — Eleanor, agony elemental: every 15 s she absorbs an enemy's debuffs; for
    /// each, a random bonus for 20 s (regeneration +6, damage reduction +3%, +15 damage, +4% damage, +2%
    /// crit, +10% crit damage), different from those already active. 0.1% chance when picking up a soul or
    /// an essence (not those dropped by a player). [choix] "Defense Reduction by 3%" read as +3% damage
    /// reduction.
    /// </summary>
    public class SilverHeart : Covering1130
    {
        protected override int Rarity => ItemRarityID.Red;
        protected override int SellCopper => 90000;

        public override void UpdateAccessory(Player player, bool hideVisual) => Of(player).Elementals.Add(ModContent.ProjectileType<Eleanor>());
    }

    /// <summary>
    /// Wiki: Quantum Flahium Transcendental Device.txt — +40% magic damage, +15% magic crit (tooltip; the
    /// text says 20), -35% mana, +250 mana; picks up stars from afar; stronger mana regeneration as life
    /// drops; automatic mana potions if the item is visible; Mana Burn instead of Mana Sickness (Calamity's Chaos
    /// Stone). [choix] Magic hits inflict Flahmes 3 s (debuff from the infobox).
    /// </summary>
    public class QuantumFlahiumTranscendentalDevice : Covering1130
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 1000000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<MagicDamageClass>() += 0.4f;
            player.GetCritChance<MagicDamageClass>() += 15f;
            player.manaCost -= 0.35f;
            player.statManaMax2 += 250;
            player.manaMagnet = true;
            if (!hideVisual)
                player.manaFlower = true;
            player.Calamity().ChaosStone = true;
            player.manaRegenBonus += (int)(100f * (1f - player.statLife / (float)Math.Max(1, player.statLifeMax2)));
            Of(player).MagicFlahmes = true;
        }
    }

    /// <summary>
    /// Wiki: Thrower_s Gauntlet.txt — +30% melee speed and damage, +25% melee crit, +100% true melee
    /// damage, melee knockback, temporary lava immunity, Yoyo Bag effects; melee hits inflict
    /// Demon Flames, On Fire!, Frostburn and Holy Flames 5 s. [technique] Yoyos: those of the Yoyo Bag (2 yoyos, a counterweight,
    /// Yoyo String range), not 3 yoyos, 5 counterweights and x4 range.
    /// </summary>
    public class ThrowersGauntlet : Covering1130
    {
        protected override int Rarity => ModContent.RarityType<BurnishedAuric>();
        protected override int SellCopper => 280000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed<MeleeDamageClass>() += 0.3f;
            player.GetDamage<MeleeDamageClass>() += 0.3f;
            player.GetCritChance<MeleeDamageClass>() += 25f;
            player.GetDamage<TrueMeleeDamageClass>() += 1f;
            player.GetKnockback<MeleeDamageClass>() += 0.5f;
            player.lavaMax += 420;
            player.yoyoGlove = true;
            player.yoyoString = true;
            player.counterWeight = ProjectileID.BlackCounterweight + Main.rand.Next(6);
            Of(player).ThrowersGauntlet = true;
        }
    }

    public class Covering1130Player : ModPlayer
    {
        public bool WisdomTooth, YharimsCurse, SoulArtifact, Catarachedrae, DrainedCatarachedrae, SanguinedCatarachedrae, PhaseDash,
            MagicFlahmes, ThrowersGauntlet;
        public readonly HashSet<int> Elementals = new();

        /// <summary>Active Eleanor bonuses: index → frames left.</summary>
        public readonly int[] EleanorBoosts = new int[6];

        private int clickCooldown;
        private int phaseTime;

        public override void ResetEffects()
        {
            WisdomTooth = YharimsCurse = SoulArtifact = Catarachedrae = DrainedCatarachedrae = SanguinedCatarachedrae = PhaseDash = MagicFlahmes = ThrowersGauntlet = false;
            Elementals.Clear();
        }

        public override void PostUpdateEquips()
        {
            // Eleanor: active bonuses
            for (int i = 0; i < EleanorBoosts.Length; i++)
            {
                if (EleanorBoosts[i] <= 0)
                    continue;
                EleanorBoosts[i]--;
                switch (i)
                {
                    case 0: Player.lifeRegen += 6; break;
                    case 1: Player.endurance += 0.03f; break;
                    case 2: Player.GetDamage<GenericDamageClass>().Flat += 15f; break;
                    case 3: Player.GetDamage<GenericDamageClass>() += 0.04f; break;
                    case 4: Player.GetCritChance<GenericDamageClass>() += 2f; break;
                }
            }
            // Catarachedrae: defense equal to what the enemies under Hemophilia lose
            if (Catarachedrae)
            {
                int hemo = ModContent.BuffType<Hemophilia>();
                Player.statDefense += Main.npc.Where(n => n.active && n.HasBuff(hemo)).Take(3).Sum(n => n.buffTime[n.FindBuffIndex(hemo)] / 60);
            }
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            // Covering minions (elementals): one of each while the covering is worn
            foreach (int type in Elementals)
                if (Player.ownedProjectileCounts[type] <= 0)
                    Projectile.NewProjectile(Player.GetSource_Misc("Covering"), Player.Center, Vector2.Zero, type,
                        (int)Player.GetTotalDamage(DamageClass.Summon).ApplyTo(100), 2f, Player.whoAmI);
            // Ash phase dash: invincible for 1 s at the start of the dash
            if (PhaseDash && Player.dashDelay == -1 && phaseTime <= 0)
            {
                phaseTime = 60;
                Player.immune = true;
                Player.immuneTime = Math.Max(Player.immuneTime, 60);
                Player.immuneNoBlink = false;
            }
            if (phaseTime > 0)
                phaseTime--;
            CursorAura();
        }

        /// <summary>Catarachedrae / Drained Catarachedrae: aura and clicks at the cursor.</summary>
        private void CursorAura()
        {
            if (clickCooldown > 0)
                clickCooldown--;
            if (!Catarachedrae && !DrainedCatarachedrae)
                return;
            float radius = (DrainedCatarachedrae ? 4 : 3) * 16f;
            Vector2 cursor = Main.MouseWorld;
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(cursor + Main.rand.NextVector2CircularEdge(radius, radius), DustID.Blood, Vector2.Zero, 120, default, 0.9f).noGravity = true;
            var inAura = Main.npc.Where(n => n.active && !n.friendly && !n.dontTakeDamage && n.lifeMax > 5
                && n.Hitbox.Distance(cursor) < radius).ToList();
            if (Catarachedrae)
                foreach (var npc in inAura)
                    npc.GetGlobalNPC<Covering1130NPC>().AuraDefense = 2;
            bool click = Main.mouseLeft && Main.mouseLeftRelease && !Player.mouseInterface && !Main.LocalPlayer.mouseInterface;
            if (!click || clickCooldown > 0)
                return;
            int best = (int)Math.Max(Math.Max(Player.GetTotalDamage(DamageClass.Melee).Additive, Player.GetTotalDamage(DamageClass.Ranged).Additive),
                Math.Max(Player.GetTotalDamage(DamageClass.Magic).Additive, Player.GetTotalDamage(DamageClass.Summon).Additive)) * 100;
            if (DrainedCatarachedrae)
            {
                clickCooldown = 2;
                foreach (var npc in inAura)
                {
                    npc.SimpleStrikeNPC(Math.Max(1, 12 * best / 100), 0, false, 0f, DamageClass.Default);
                    npc.AddBuff(BuffID.Slow, 120);
                }
            }
            if (Catarachedrae)
            {
                clickCooldown = Math.Max(clickCooldown, 1);
                int hemo = ModContent.BuffType<Hemophilia>();
                foreach (var npc in inAura.Take(3))
                {
                    var self = npc.GetGlobalNPC<Covering1130NPC>();
                    if (self.HemoClicks >= 3)
                        continue;
                    self.HemoClicks++;
                    npc.SimpleStrikeNPC(1, Math.Sign(npc.Center.X - Player.Center.X), false, 3f, DamageClass.Default);
                    int current = npc.HasBuff(hemo) ? npc.buffTime[npc.FindBuffIndex(hemo)] : 0;
                    int marked = Main.npc.Count(n => n.active && n.HasBuff(hemo));
                    if (current > 0 || marked < 3)
                        npc.AddBuff(hemo, Math.Min(600, current + 60));
                }
            }
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (YharimsCurse)
                modifiers.FinalDamage *= 1.9f;
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            // Calamitous Soul Artifact: up to 700% damage on contact with an enemy, from 40 blocks
            if (!SoulArtifact)
                return;
            float nearest = float.MaxValue;
            foreach (var npc in Main.ActiveNPCs)
                if (npc.CanBeChasedBy())
                    nearest = Math.Min(nearest, npc.Distance(Player.Center));
            float closeness = 1f - Math.Clamp(nearest / (40 * 16f), 0f, 1f);
            damage *= 1f + 6f * closeness;
        }

        public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (SoulArtifact && item.CountsAsClass(DamageClass.Ranged))
                velocity *= 1.35f;
        }

        public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Slimy Wisdom Tooth: 4 teeth on each stealth strike
            if (WisdomTooth && item.CountsAsClass<RogueDamageClass>() && Player.Calamity().StealthStrikeAvailable())
            {
                for (int i = 0; i < 4; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(-15f + 10f * i)) * 1.1f, ModContent.ProjectileType<WisdomToothProj>(),
                        (int)(damage * 1.5f), knockback, Player.whoAmI);
            }
            return true;
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) =>
            OnAnyHit(target, item.DamageType, !item.noMelee && item.CountsAsClass(DamageClass.Melee) || item.CountsAsClass<TrueMeleeDamageClass>(), false);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) =>
            OnAnyHit(target, proj.DamageType, proj.CountsAsClass<TrueMeleeDamageClass>(), proj.minion || proj.sentry || ProjectileID.Sets.MinionShot[proj.type]);

        private void OnAnyHit(NPC target, DamageClass type, bool trueMelee, bool minion)
        {
            if (ThrowersGauntlet && type.CountsAsClass(DamageClass.Melee))
            {
                target.AddBuff(ModContent.BuffType<DemonFlames>(), 300);
                target.AddBuff(BuffID.OnFire, 300);
                target.AddBuff(BuffID.Frostburn, 300);
                target.AddBuff(ModContent.BuffType<HolyFlames>(), 300);
            }
            if (MagicFlahmes && type.CountsAsClass(DamageClass.Magic))
                target.AddBuff(ModContent.BuffType<Flahmes>(), 180);
            if (SanguinedCatarachedrae)
                target.GetGlobalNPC<Covering1130NPC>().Bleed(target, Player, trueMelee ? 80 : minion ? 20 : 50);
        }
    }

    public class Covering1130NPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        /// <summary>Frames left of the Catarachedrae aura (-5 defense).</summary>
        public int AuraDefense;
        /// <summary>Catarachedrae clicks in the current second.</summary>
        public int HemoClicks;
        private int hemoClickTimer;
        private int bleedStacks, bleedTime, hits;

        public override void ResetEffects(NPC npc)
        {
            if (AuraDefense > 0)
                AuraDefense--;
            if (++hemoClickTimer >= 60)
            {
                hemoClickTimer = 0;
                HemoClicks = 0;
            }
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (AuraDefense > 0)
                modifiers.Defense.Flat -= 5;
        }

        /// <summary>Sanguined Catarachedrae: one more bleed, or the explosion on the 6th hit.</summary>
        public void Bleed(NPC npc, Player player, int explosionDamage)
        {
            if (++hits >= 6)
            {
                hits = 0;
                bleedStacks = 0;
                bleedTime = 0;
                if (player.whoAmI == Main.myPlayer)
                {
                    float best = new[] { DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon, ModContent.GetInstance<RogueDamageClass>() }
                        .Max(c => player.GetTotalDamage(c).Additive);
                    Projectile.NewProjectile(player.GetSource_Misc("SanguinedCatarachedrae"), npc.Center, Vector2.Zero, ModContent.ProjectileType<SanguineExplosion>(),
                        (int)(explosionDamage * best), 0f, player.whoAmI);
                }
                return;
            }
            bleedStacks = Math.Min(5, bleedStacks + 1);
            bleedTime = 4 * 60;
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (bleedTime <= 0)
                return;
            bleedTime--;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            npc.lifeRegen -= bleedStacks * 6 * 2;
            damage = Math.Max(damage, bleedStacks * 2);
            if (Main.rand.NextBool(4))
                Dust.NewDust(npc.position, npc.width, npc.height, DustID.Blood);
        }

        public override void OnKill(NPC npc)
        {
            // Calamitous Soul Artifact: Brimstone Heart
            int closest = npc.FindClosestPlayer();
            if (closest < 0 || npc.friendly || npc.lifeMax <= 5 || NPCID.Sets.CountsAsCritter[npc.type])
                return;
            Player player = Main.player[closest];
            if (player.GetModPlayer<Covering1130Player>().SoulArtifact && player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(npc.GetSource_Death(), npc.Center, Vector2.Zero, ModContent.ProjectileType<BrimstoneHeart>(), 6666, 0f, player.whoAmI);
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            // Catarachedrae: Blood Moon enemies (1%, Revengeance, after the Hive Mind or the Perforators)
            if (npc.friendly || npc.townNPC || npc.boss)
                return;
            var rule = ItemDropRule.ByCondition(new CatarachedraeCondition(), ModContent.ItemType<Catarachedrae>(), 100);
            npcLoot.Add(rule);
            Common.WikiData.WikiLoot.Keep.Add(rule);
        }

        public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => NamelessRatDrop(npc, player);

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) => NamelessRatDrop(npc, Main.player[projectile.owner]);

        /// <summary>Nameless Rat: 1 in 1000 when hitting an enemy with a "fighter" AI, after Golem.</summary>
        private static void NamelessRatDrop(NPC npc, Player player)
        {
            if (npc.aiStyle == NPCAIStyleID.Fighter && NPC.downedGolemBoss && Main.netMode != NetmodeID.MultiplayerClient && Main.rand.NextBool(1000))
                Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ModContent.ItemType<NamelessRat>());
        }

        private class CatarachedraeCondition : IItemDropRuleCondition
        {
            public bool CanDrop(DropAttemptInfo info) => Main.bloodMoon && CalamityWorld.revenge && (DownedBossSystem.downedHiveMind || DownedBossSystem.downedPerforator);

            public bool CanShowItemDropInUI() => false;

            public string GetConditionDescription() => Language.GetTextValue("Mods.CalamityFandom.Conditions.Catarachedrae");
        }
    }

    /// <summary>Silver Heart: 0.1% chance when picking up a soul or an essence.</summary>
    public class SilverHeartPickup : GlobalItem
    {
        private static HashSet<int> souls;

        private static HashSet<int> Souls => souls ??= new HashSet<int>
        {
            ItemID.SoulofLight, ItemID.SoulofNight, ItemID.SoulofFlight, ItemID.SoulofMight, ItemID.SoulofSight, ItemID.SoulofFright,
            ModContent.ItemType<CalamityMod.Items.Materials.EssenceofHavoc>(), ModContent.ItemType<CalamityMod.Items.Materials.EssenceofEleum>(),
            ModContent.ItemType<CalamityMod.Items.Materials.EssenceofSunlight>(),
        };

        public override bool OnPickup(Item item, Player player)
        {
            // [technique] Souls dropped by a player are not told apart (the game does not keep it)
            if (Souls.Contains(item.type) && player.whoAmI == Main.myPlayer && Main.rand.NextBool(1000))
                player.QuickSpawnItem(player.GetSource_Misc("SilverHeart"), ModContent.ItemType<SilverHeart>());
            return true;
        }
    }

    /// <summary>Wisdom tooth: Infectious Breaks 6 s, Exo Annihilate 2 s, gives back 25% of its damage (120 HP at most).</summary>
    public class WisdomToothProj : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1130/SlimyWisdomTooth";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<RogueDamageClass>();
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.scale = 0.7f;
        }

        public override void AI()
        {
            Projectile.rotation += 0.3f;
            NPC target = Projectile.FindTargetWithinRange(500f);
            if (target != null)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 16f, 0.08f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<InfectiousBreaks>(), 360);
            target.AddBuff(ModContent.BuffType<ExoAnnihilate>(), 120);
            Player owner = Main.player[Projectile.owner];
            if (Projectile.owner == Main.myPlayer)
                owner.Heal(Math.Min(120, damageDone / 4));
        }
    }

    /// <summary>Brimstone Heart (Calamitous Soul Artifact): motionless, explodes in 10 s (6666), stops 3 projectiles, heals 10 HP.</summary>
    public class BrimstoneHeart : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1130/BrimstoneHeart";

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 34;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Generic;
        }

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.1f, 0.1f);
            Projectile.scale = 1f + 0.08f * (float)Math.Sin(Projectile.timeLeft * 0.2f);
            // Stops up to 3 enemy projectiles
            foreach (var other in Main.ActiveProjectiles)
            {
                if (Projectile.ai[0] >= 3f)
                    break;
                if (other.hostile && other.Hitbox.Intersects(Projectile.Hitbox))
                {
                    other.Kill();
                    Projectile.ai[0]++;
                }
            }
            Player owner = Main.player[Projectile.owner];
            if (owner.Hitbox.Intersects(Projectile.Hitbox))
            {
                if (Projectile.owner == Main.myPlayer)
                    owner.Heal(10);
                Projectile.timeLeft = 0;
                Projectile.active = false;
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (timeLeft > 0 || Projectile.owner != Main.myPlayer)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<BrimstoneHeartBlast>(), Projectile.damage, 0f, Projectile.owner);
        }
    }

    /// <summary>Brimstone Heart explosion: 6666 fixed damage, 80 px.</summary>
    public class BrimstoneHeartBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 160;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SetMaxDamage(6666);

        public override void AI()
        {
            if (Projectile.localAI[0]++ != 0f)
                return;
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int i = 0; i < 30; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.RedTorch, 0f, 0f, 0, default, 2f).noGravity = true;
        }
    }

    /// <summary>Sanguined Catarachedrae blood explosion: 2-block radius, once per enemy, Slow and Obstructed 5 s.</summary>
    public class SanguineExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 64;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ != 0f)
                return;
            SoundEngine.PlaySound(SoundID.NPCDeath1, Projectile.Center);
            for (int i = 0; i < 20; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, 0f, 0f, 0, default, 1.6f).velocity *= 2f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Slow, 300);
            target.AddBuff(BuffID.Obstructed, 300);
        }
    }

    /// <summary>Covering elemental: follows the player while the covering is worn (Covering1130Player.Elementals).</summary>
    public abstract class CoveringElemental : ModProjectile
    {
        protected abstract float DrawScale { get; }
        protected Player Owner => Main.player[Projectile.owner];

        public override string Texture => "CalamityFandom/Content/Items/Accessories/Lot1130/" + Name;

        public override void SetStaticDefaults() => ProjectileID.Sets.MinionTargettingFeature[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            if (!Owner.active || Owner.dead || !Owner.GetModPlayer<Covering1130Player>().Elementals.Contains(Type))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Behave();
        }

        protected abstract void Behave();

        /// <summary>Floats next to the player.</summary>
        protected void Hover(Vector2 offset)
        {
            Vector2 target = Owner.Center + new Vector2(offset.X * -Owner.direction, offset.Y);
            Vector2 to = target - Projectile.Center;
            if (to.Length() > 2000f)
                Projectile.Center = target;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, to * 0.1f, 0.2f);
            Projectile.spriteDirection = Owner.direction;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, Color.White, 0.4f), 0f, texture.Size() / 2f,
                DrawScale, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
            return false;
        }
    }

    /// <summary>Xun'Bakyr (Eternal Pillow): Phaerakh aura (-5 defense within 20 blocks), 5 HP healing orb every 3 s.</summary>
    public class XunBakyr : CoveringElemental
    {
        protected override float DrawScale => 0.4f;

        protected override void Behave()
        {
            Hover(new Vector2(60f, -70f));
            foreach (var npc in Main.ActiveNPCs)
                if (!npc.friendly && npc.Distance(Owner.Center) < 20 * 16f)
                    npc.GetGlobalNPC<Covering1130NPC>().AuraDefense = Math.Max(npc.GetGlobalNPC<Covering1130NPC>().AuraDefense, 2);
            if (++Projectile.ai[0] >= 180f && Projectile.owner == Main.myPlayer)
            {
                Projectile.ai[0] = 0f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(Owner.Center) * 6f,
                    ModContent.ProjectileType<PhaerakhOrb>(), 0, 0f, Projectile.owner);
            }
            if (Main.rand.NextBool(4))
            {
                Vector2 edge = Owner.Center + Main.rand.NextVector2CircularEdge(20 * 16f, 20 * 16f);
                Dust.NewDustPerfect(edge, DustID.GreenTorch, Vector2.Zero, 150, default, 0.8f).noGravity = true;
            }
        }
    }

    /// <summary>Xun'Bakyr orb: goes to the player and heals 5 HP.</summary>
    public class PhaerakhOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(owner.Center) * 10f, 0.1f);
            Dust.NewDustPerfect(Projectile.Center, DustID.GreenTorch, Vector2.Zero, 0, default, 1.3f).noGravity = true;
            if (Projectile.Hitbox.Intersects(owner.Hitbox))
            {
                if (Projectile.owner == Main.myPlayer)
                    owner.Heal(5);
                Projectile.Kill();
            }
        }
    }

    /// <summary>Ash (Nameless Rat): rushes at an enemy every 2 s, slashes (100 summon damage) and stuns it 0.5 s.</summary>
    public class Ash : CoveringElemental
    {
        protected override float DrawScale => 0.45f;

        public override bool? CanDamage() => Projectile.ai[1] > 0f ? null : false;

        protected override void Behave()
        {
            if (Projectile.ai[1] > 0f)
            {
                // Dash: 15 frames
                Projectile.ai[1]--;
                if (Main.rand.NextBool())
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 100).noGravity = true;
                return;
            }
            Hover(new Vector2(-60f, -50f));
            if (++Projectile.ai[0] < 120f)
                return;
            NPC target = Projectile.FindTargetWithinRange(500f);
            if (target == null)
                return;
            Projectile.ai[0] = 0f;
            Projectile.ai[1] = 15f;
            Projectile.velocity = Projectile.SafeDirectionTo(target.Center) * 24f;
            Projectile.netUpdate = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => PearlStunNPC.Stun(target, 30);
    }

    /// <summary>Eleanor (Silver Heart): every 15 s, absorbs a nearby enemy's debuffs and gives a bonus per debuff.</summary>
    public class Eleanor : CoveringElemental
    {
        protected override float DrawScale => 0.5f;

        protected override void Behave()
        {
            Hover(new Vector2(50f, -60f));
            if (++Projectile.ai[0] < 15 * 60 || Projectile.owner != Main.myPlayer)
                return;
            NPC target = null;
            foreach (var npc in Main.ActiveNPCs)
                if (!npc.friendly && npc.Distance(Owner.Center) < 600f && npc.buffType.Take(NPC.maxBuffs).Any(b => b > 0 && Main.debuff[b])
                    && (target == null || npc.Distance(Owner.Center) < target.Distance(Owner.Center)))
                    target = npc;
            if (target == null)
                return;
            Projectile.ai[0] = 0f;
            var boosts = Owner.GetModPlayer<Covering1130Player>().EleanorBoosts;
            for (int i = 0; i < NPC.maxBuffs; i++)
            {
                int buff = target.buffType[i];
                if (buff <= 0 || !Main.debuff[buff] || target.buffTime[i] <= 0)
                    continue;
                target.DelBuff(i);
                i--;
                // A bonus different from those already active (unless they all are)
                var free = Enumerable.Range(0, boosts.Length).Where(b => boosts[b] <= 0).ToList();
                int pick = free.Count > 0 ? free[Main.rand.Next(free.Count)] : Main.rand.Next(boosts.Length);
                boosts[pick] = 20 * 60;
            }
            for (int d = 0; d < 20; d++)
                Dust.NewDustPerfect(Vector2.Lerp(target.Center, Projectile.Center, d / 20f), DustID.SilverFlame, Vector2.Zero, 0, default, 1.2f).noGravity = true;
            SoundEngine.PlaySound(SoundID.Item29, Projectile.Center);
        }
    }

    /// <summary>Eleanor: +10% crit damage (bonus no. 5).</summary>
    public class EleanorCritDamage : ModPlayer
    {
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Player.GetModPlayer<Covering1130Player>().EleanorBoosts[5] > 0)
                modifiers.CritDamage += 0.1f;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki: Slimy Wisdom Tooth.txt (Infectious Breaks debuff) — damage over time hurts twice as much, +15%
    /// damage taken. [technique] Icon: Rabies' one (no image on the wiki).
    /// </summary>
    public class InfectiousBreaks : WikiDebuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Rabies;

        public override float NPCDamageTaken => 1.15f;
    }

    /// <summary>Doubling of life losses under Infectious Breaks.</summary>
    public class InfectiousBreaksNPC : GlobalNPC
    {
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (npc.HasBuff<InfectiousBreaks>() && npc.lifeRegen < 0)
            {
                npc.lifeRegen *= 2;
                damage *= 2;
            }
        }
    }

    /// <summary>Wiki: Slimy Wisdom Tooth.txt (Exo Annihilate debuff, "Your existence is quickly fading"). [choix] -100 HP/s.</summary>
    public class ExoAnnihilate : WikiDebuff
    {
        protected override int PlayerLoss => 100;
        protected override int NPCLoss => 100;
    }
}

namespace CalamityFandom.Content.Items.Accessories.Lot1130
{
    using global::CalamityFandom.Common.Debug;

    public class Coverings1130Checks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                foreach (int type in new[] { ModContent.ItemType<SlimyWisdomTooth>(), ModContent.ItemType<CalamitousSoulArtifact>(), ModContent.ItemType<Catarachedrae>(),
                    ModContent.ItemType<QuantumFlahiumTranscendentalDevice>() })
                    t.Expect(Main.recipe.Take(Recipe.numRecipes).Any(r => r.createItem.type == type && !r.Disabled), $"recette du wiki de {Lang.GetItemNameValue(type)}");
                t.Expect(ItemID.Sets.ShimmerTransformToItem[ModContent.ItemType<Catarachedrae>()] == ModContent.ItemType<DrainedCatarachedrae>(),
                    "Catarachedrae → Drained Catarachedrae dans le Shimmer");
            });
        }
    }
}
