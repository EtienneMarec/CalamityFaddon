using System;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityFandom.Content.Shortstrike;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Shortstrike
{
    /// <summary>
    /// Wiki: Shortstrike.txt — the player's meter and the Shortflurry in progress.
    /// - 1 point per 10 shortsword damage, 1 point per thrust that hits; 100 at most, kept when switching
    ///   weapons (and saved with the character).
    /// - While holding a shortsword: +1% damage per 5 points, +1 defense per 3 (Calamity++: Balance/).
    /// - Full meter: sound, orange aura; right click with a shortsword = Shortflurry (the meter drops back to 0).
    /// </summary>
    public class ShortstrikePlayer : ModPlayer
    {
        /// <summary>Clone thrusts since the Shortflurry started ("every N thrusts" effects).</summary>
        public int FlurryStabs;

        public int Points;
        private int damageCarry;
        private bool swingHit;

        // Shortflurry in progress
        public ShortstrikeData.Attack Flurry;
        private Item flurryItem;
        private int flurryTimer, flurryDuration, flurryHitsLeft, flurryNextHit;
        private int regenTimer, regenValue, immuneAllTimer;
        private int unconsumableTimer;

        /// <summary>"unconsumable" effect in progress (Wulfrum Leech Dagger): the weapon is not consumed.</summary>
        public bool Unconsumable => unconsumableTimer > 0;
        // Sahara Slicers (Calamity++): quiver shards fired one by one during the Shortflurry
        private ShortstrikeData.Effect quiverEffect;
        private int quiverInterval, quiverTimer;
        private readonly System.Collections.Generic.Dictionary<int, int> immuneTimers = new();

        public bool Full => Points >= ShortstrikeData.Current.MaxPoints;
        public bool FlurryActive => flurryTimer > 0;
        /// <summary>Share of the Shortflurry still to come (1 → 0): the meter empties at the same pace.</summary>
        public float FlurryRemaining => FlurryActive ? flurryTimer / (float)flurryDuration : 0f;

        private static ShortstrikeData.Rules Rules => ShortstrikeData.Current;

        // ------------------------------------------------------------------ points

        /// <summary>Points gained by a shortsword hit (not by the Shortflurry clones).</summary>
        public void AddHit(int damageDone)
        {
            if (FlurryActive)
                return;
            bool wasFull = Full;
            damageCarry += damageDone;
            int gained = damageCarry / Rules.DamagePerPoint;
            damageCarry %= Rules.DamagePerPoint;
            if (!swingHit)
            {
                swingHit = true;
                gained += Rules.PointPerHitSwing;
            }
            Points = Math.Min(Rules.MaxPoints, Points + gained);
            if (Full && !wasFull && Player.whoAmI == Main.myPlayer)
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f, Pitch = 0.3f }, Player.Center);
        }

        public override void PostItemCheck()
        {
            // New swing: it can again earn its "hit that lands" point
            if (Player.itemAnimation == Player.itemAnimationMax)
                swingHit = false;
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ShortstrikeData.IsShortsword(item))
                AddHit(damageDone);
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Thrust of a Calamity shortsword and everything it fires (beams, shards...): "damage dealt using a shortsword"
            if (proj.GetGlobalProjectile<ShortstrikeProjectile>().FromShortsword)
                AddHit(damageDone);
        }

        // ------------------------------------------------------------------ bonus passifs

        public override void PostUpdateEquips()
        {
            if (ShortstrikeData.IsShortsword(Player.HeldItem))
            {
                Player.GetDamage(DamageClass.Generic) += Points / Rules.PointsPerDamagePercent / 100f;
                Player.statDefense += Points / Rules.PointsPerDefense;
            }
            if (FlurryActive)
                ApplyFlurryStats();
            if (unconsumableTimer > 0)
                unconsumableTimer--;
            if (regenTimer > 0)
            {
                regenTimer--;
                Player.lifeRegen += regenValue * 2; // lifeRegen counts in half HP per second
            }
            if (immuneAllTimer > 0)
            {
                immuneAllTimer--;
                for (int buff = 0; buff < BuffLoader.BuffCount; buff++)
                    if (Main.debuff[buff] && !BuffID.Sets.NurseCannotRemoveDebuff[buff])
                        Player.buffImmune[buff] = true;
            }
            foreach (int buff in immuneTimers.Keys.ToList())
            {
                Player.buffImmune[buff] = true;
                if (--immuneTimers[buff] <= 0)
                    immuneTimers.Remove(buff);
            }
        }

        private void ApplyFlurryStats()
        {
            foreach (var effect in Flurry.Effects)
            {
                switch (effect.Type)
                {
                    case "defense":
                        Player.statDefense += (int)effect.Value;
                        break;
                    case "defensePercent":
                        Player.statDefense += (int)(Player.statDefense * effect.Value);
                        break;
                    case "damageReduction":
                        Player.endurance += effect.Value;
                        break;
                    case "moveSpeed":
                        Player.moveSpeed += effect.Value;
                        break;
                    case "meleeSpeed":
                        Player.GetAttackSpeed(DamageClass.Melee) += effect.Value;
                        break;
                    case "meleeCrit":
                        Player.GetCritChance(DamageClass.Melee) += effect.Value;
                        break;
                }
            }
        }

        // ------------------------------------------------------------------ Shortflurry

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!Full || FlurryActive || Player.mouseInterface || !PlayerInput.Triggers.JustPressed.MouseRight)
                return;
            if (Player.dead || Player.CCed || !ShortstrikeData.IsShortsword(Player.HeldItem))
                return;
            StartFlurry(Player.HeldItem);
        }

        public void StartFlurry(Item item)
        {
            Flurry = ShortstrikeData.For(item);
            flurryItem = item;
            Points = 0;
            damageCarry = 0;
            flurryDuration = flurryTimer = Math.Max(1, (int)(Flurry.Seconds * 60));
            FlurryStabs = 0;
            flurryHitsLeft = Flurry.Hits;
            flurryNextHit = 0;
            SoundEngine.PlaySound(FlurryStartSound, Player.Center);
            Player.AddBuff(ModContent.BuffType<ShortflurryBuff>(), flurryDuration);
            foreach (var effect in Flurry.Effects)
            {
                int ticks = (int)((effect.Seconds ?? 0f) * 60);
                switch (effect.Type)
                {
                    case "gainBuff" when effect.BuffType > 0:
                        Player.AddBuff(effect.BuffType, ticks);
                        break;
                    case "immune" when effect.BuffType > 0:
                        immuneTimers[effect.BuffType] = ticks;
                        Player.ClearBuff(effect.BuffType);
                        break;
                    case "immuneAll":
                        immuneAllTimer = ticks;
                        break;
                    case "unconsumable":
                        unconsumableTimer = ticks;
                        break;
                    case "lifeRegen":
                        regenTimer = ticks;
                        regenValue = (int)effect.Value;
                        break;
                    case "saharaQuiver" when effect.ProjectileType > 0:
                        // The whole quiver (shards on the back) goes out over the duration, regularly
                        quiverEffect = effect;
                        quiverInterval = Math.Max(1, flurryDuration / Math.Max(1, Player.Calamity().saharaSlicersBolts));
                        quiverTimer = 0;
                        break;
                    case "throwClone" when Player.whoAmI == Main.myPlayer:
                        // Clone thrown towards the cursor, bursting into stars (Projectile) on each enemy it passes through
                        Vector2 aim = (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction) * effect.Speed;
                        int damage = (int)(Player.GetWeaponDamage(item) * (1f + Flurry.DamageBoost));
                        var thrown = Projectile.NewProjectileDirect(Player.GetSource_ItemUse(item), Player.Center, aim,
                            ModContent.ProjectileType<ShortflurryThrown>(), damage, Player.GetWeaponKnockback(item), Player.whoAmI,
                            item.type, effect.ProjectileType, effect.Count);
                        thrown.DamageType = item.DamageType;
                        break;
                }
            }
        }

        /// <summary>Start sound picked in the client config (Calamity: sounds of its armor abilities).</summary>
        private static SoundStyle FlurryStartSound => (FandomClientConfig.Instance?.ShortflurrySound ?? FandomClientConfig.FlurrySound.SilvaActivation) switch
        {
            FandomClientConfig.FlurrySound.ShortswordStab => SoundID.Item71,
            FandomClientConfig.FlurrySound.OmegaBlueAbility => new SoundStyle("CalamityMod/Sounds/Custom/AbilitySounds/OmegaBlueAbility"),
            FandomClientConfig.FlurrySound.PlagueReaperAbility => new SoundStyle("CalamityMod/Sounds/Custom/AbilitySounds/PlagueReaperAbility"),
            FandomClientConfig.FlurrySound.BrimflameAbility => new SoundStyle("CalamityMod/Sounds/Custom/AbilitySounds/BrimflameAbility"),
            FandomClientConfig.FlurrySound.SonicBoomBlade => SoundID.DD2_SonicBoomBladeSlash,
            _ => new SoundStyle("CalamityMod/Sounds/Custom/AbilitySounds/SilvaActivation"),
        };

        public override void PostUpdate()
        {
            if (!FlurryActive)
                return;
            // The clones' hits, spread over the duration
            if (Player.whoAmI == Main.myPlayer && flurryHitsLeft > 0 && flurryDuration - flurryTimer >= flurryNextHit)
            {
                SpawnClone();
                flurryHitsLeft--;
                flurryNextHit = (Flurry.Hits - flurryHitsLeft) * flurryDuration / Math.Max(1, Flurry.Hits);
            }
            if (quiverEffect != null && Player.whoAmI == Main.myPlayer && ++quiverTimer >= quiverInterval)
            {
                quiverTimer = 0;
                FireQuiverBolt();
            }
            if (--flurryTimer <= 0)
            {
                Flurry = null;
                quiverEffect = null;
            }
        }

        /// <summary>Fires a shard from the Sahara Slicers' quiver towards the cursor, like their right click (without consuming more).</summary>
        private void FireQuiverBolt()
        {
            ref int bolts = ref Player.Calamity().saharaSlicersBolts;
            if (bolts <= 0 || flurryItem == null || flurryItem.IsAir)
                return;
            bolts--; // the shard on the back disappears by itself
            Vector2 aim = (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction).RotatedByRandom(quiverEffect.Spread) * quiverEffect.Speed;
            int damage = (int)(Player.GetWeaponDamage(flurryItem) * (1f + Flurry.DamageBoost));
            SoundEngine.PlaySound(SoundID.DD2_GhastlyGlaivePierce with { Pitch = 1.5f }, Player.Center);
            Projectile.NewProjectile(Player.GetSource_ItemUse(flurryItem), Player.Center, aim, quiverEffect.ProjectileType, damage,
                Player.GetWeaponKnockback(flurryItem), Player.whoAmI, 1f);
        }

        private void SpawnClone()
        {
            Item item = flurryItem;
            if (item == null || item.IsAir)
                return;
            Vector2 direction = (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction).RotatedByRandom(0.35f);
            int damage = (int)(Player.GetWeaponDamage(item) * (1f + Flurry.DamageBoost));
            // Real clone: the weapon's attack projectile ("cloneProjectile" if it has several: Sahara Slicers)
            var choices = Flurry.Effects.Where(e => e.Type == "cloneProjectile" && e.ProjectileType > 0).ToList();
            int attackType = choices.Count > 0 ? choices[Main.rand.Next(choices.Count)].ProjectileType : item.shoot;
            if (ShortflurryRealClone.CanClone(attackType))
            {
                ShortflurryRealClone.Spawn(Player, item, attackType, direction, damage);
                return;
            }
            Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.Center, direction, ModContent.ProjectileType<ShortflurryClone>(),
                damage, Player.GetWeaponKnockback(item), Player.whoAmI, item.type);
        }

        // ------------------------------------------------------------------ aura and saving

        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            if (!Full || drawInfo.shadow != 0f)
                return;
            // "an orange pulsing aura around themselves"
            float pulse = 0.5f + 0.5f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f);
            Lighting.AddLight(Player.Center, 0.9f * pulse, 0.45f * pulse, 0.05f);
            if (Main.rand.NextFloat() < 0.35f * pulse)
            {
                var dust = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.OrangeTorch, 0f, -1f, 100, default, 1.2f);
                dust.noGravity = true;
                dust.velocity *= 0.5f;
            }
        }

        public override void SaveData(TagCompound tag) => tag["shortstrike"] = Points;

        public override void LoadData(TagCompound tag) => Points = tag.GetInt("shortstrike");
    }

    /// <summary>
    /// Marks the projectiles fired by a shortsword (and their children): they fill the meter ([choix] of 28/10:
    /// the Cosmic Shiv's beams and the Sahara Slicers' shards did not count). The Shortflurry clones and what
    /// they create stay excluded.
    /// </summary>
    public class ShortstrikeProjectile : GlobalProjectile
    {
        public bool FromShortsword;
        /// <summary>Projectile that falls from the sky on the enemy hit (Galileo Gladius Shortflurry crescents, Full Fandom).</summary>
        public int RainType = -1;

        public override bool InstancePerEntity => true;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.ModProjectile is ShortflurryClone or ShortflurryThrown)
                return;
            FromShortsword = source switch
            {
                EntitySource_ItemUse use => ShortstrikeData.IsShortsword(use.Item),
                EntitySource_Parent { Entity: Projectile parent } => parent.GetGlobalProjectile<ShortstrikeProjectile>().FromShortsword,
                _ => false,
            };
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            // "crescent moons will drop down planetoids on enemy hits": same delay as the weapon's planets
            if (RainType > 0)
                Content.Legacy.Projectiles.Melee.GalileoPlanetPlayer.TryRain(Main.player[projectile.owner], projectile.GetSource_FromThis(),
                    target.Center, projectile.damage * 2, RainType);
        }
    }

    /// <summary>
    /// Full meter or Shortflurry in progress: right click belongs to the Shortflurry, not to the weapon's secondary attack
    /// (Galileo Gladius throw, Sahara Slicers shards; decision of 28/10).
    /// </summary>
    public class ShortstrikeAltBlock : GlobalItem
    {
        public override bool CanUseItem(Item item, Player player)
        {
            if (player.altFunctionUse != 2 || !ShortstrikeData.IsShortsword(item))
                return true;
            var modPlayer = player.GetModPlayer<ShortstrikePlayer>();
            return !modPlayer.Full && !modPlayer.FlurryActive;
        }
    }
}
