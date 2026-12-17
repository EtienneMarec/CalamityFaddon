using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Items.PermanentBoosters;
using CalamityFandom.Content.NPCs.DarkStatis;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Projectiles.Summon;
using CalamityMod.World;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Stamina
{
    /// <summary>
    /// Wiki: Stamina Meter.txt — Revengeance stamina meter, unlocked together with Rage and Adrenaline by the
    /// Metabolic Converter. Full on spawn (base 100, up to 1852 with bonuses), it drops for the causes on the
    /// page; at 0, Panic Attack: at least 9 s (infobox), then as long as the meter stays at 0 ([validé] 30/11); the third
    /// time in the same life, Dark Statis comes 20 to 40 s later. Refilled on death or when coming back into the world.
    /// Calamity++: reductions of <see cref="StaminaBalance"/> (Balance/stamina.json). Choices: `docs/decisions.md`,
    /// "Stamina Meter".
    /// </summary>
    public class StaminaPlayer : ModPlayer
    {
        public const int BaseMax = 100;

        /// <summary>Max stamina bonus from permanent items (Stamina Meter page, YashBrowns).</summary>
        public static readonly (string booster, int amount)[] Upgrades =
        {
            (nameof(DustBunny), 100), (nameof(MagmaBooster), 150), (nameof(EverInk), 250), (nameof(YashBrowns), 250),
            (nameof(StaminaoftheVengeful), 500), (nameof(Sunwitch), 502),
        };

        public float Stamina = BaseMax;
        public int ZeroesThisLife;
        /// <summary>Debug Stamina Disabler equipped: the mechanic is off (reset to false every frame).</summary>
        public bool Disabled;
        /// <summary>Frames before Dark Statis arrives (-1: nothing planned).</summary>
        public int StatisTimer = -1;

        private int flyFrames;
        private bool flightPenalty;
        private int snowballs;
        private int dustCheck;

        private WikiBoosterPlayer Boosters => Player.GetModPlayer<WikiBoosterPlayer>();

        public int Max => BaseMax + Upgrades.Where(u => Boosters.Used.Contains(u.booster)).Sum(u => u.amount);

        /// <summary>Revengeance, after the Metabolic Converter (like Rage and Adrenaline).</summary>
        public bool Active => !Disabled && CalamityWorld.revenge && Player.GetModPlayer<MetabolicPlayer>().Converted;

        /// <summary>
        /// Cookie Bunny: all losses halved (except the Stylist and the Zoologist); Calamity++: further divided
        /// by <see cref="StaminaBalance.LossDivisor"/>.
        /// </summary>
        private float LossFactor(bool alreadyReduced) => (Boosters.Used.Contains(nameof(CookieBunny)) ? 0.5f : 1f)
            / (alreadyReduced ? 1f : Math.Max(1f, StaminaBalance.Current.LossDivisor));

        public static StaminaPlayer Get(Player player) => player.GetModPlayer<StaminaPlayer>();

        /// <param name="alreadyReduced">Loss already reduced by Balance/stamina.json (flight, Stylist, dust): no
        /// extra division by LossDivisor (decision of 03/12).</param>
        public void Lose(float amount, bool alreadyReduced = false)
        {
            if (!Active || Player.HasBuff<PanicAttack>() || amount <= 0f)
                return;
            Stamina = Math.Max(0f, Stamina - amount * LossFactor(alreadyReduced));
        }

        public override void OnEnterWorld() => Refill();

        public override void ResetEffects() => Disabled = false;

        public override void OnRespawn()
        {
            Refill();
            ZeroesThisLife = 0;
            StatisTimer = -1;
            flightPenalty = false;
        }

        private void Refill() => Stamina = Max;

        /// <summary>Stamina gain (NPC, rest, potion): possible even during a Panic Attack, which then stops.</summary>
        public void Gain(float amount)
        {
            if (Active && amount > 0f)
                Stamina = Math.Min(Max, Stamina + amount);
        }

        public override void PostUpdateEquips()
        {
            if (Player.HasBuff<PanicAttack>())
            {
                // No dash at all (Calamity and vanilla)
                Player.Calamity().blockAllDashes = true;
                Player.dashType = 0;
                Player.dashDelay = Math.Max(Player.dashDelay, 2);
            }
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (!Active)
            {
                Stamina = Max;
                if (Disabled)
                {
                    Player.ClearBuff(ModContent.BuffType<PanicAttack>());
                    StatisTimer = -1;
                }
                return;
            }
            Stamina = Math.Min(Stamina, Max);
            bool panicking = Player.HasBuff<PanicAttack>();
            // Panic Attack: at least its 9 s, then as long as the meter stays at 0 ([validé] 30/11, 2nd feedback: before, the meter
            // came back full at the end); only NPCs, death, reconnecting (and in Calamity++ rest, the potion)
            // bring it back up
            if (panicking && Stamina <= 0f)
            {
                int index = Player.FindBuffIndex(ModContent.BuffType<PanicAttack>());
                if (index >= 0 && Player.buffTime[index] < 2)
                    Player.buffTime[index] = 2;
            }

            if (StatisTimer > 0 && --StatisTimer == 0)
                DarkStatis.SpawnFor(Player);

            if (!Player.dead)
            {
                Talk();
                Rest();
            }
            if (!panicking && !Player.dead)
            {
                Lose(LossPerSecond() / 60f);
                Flight();
                if (++dustCheck >= StaminaBalance.Current.DustLossInterval)
                {
                    dustCheck = 0;
                    // "Hitting the dust cap of 1000": 1 point per half second while there are 1000 dust or more
                    // (Calamity++: every 5 s)
                    if (Main.dust.Count(d => d.active) >= 1000)
                        Lose(1f, alreadyReduced: true);
                }
            }

            if (Stamina <= 0f && !panicking)
            {
                Player.AddBuff(ModContent.BuffType<PanicAttack>(), 9 * 60);
                ZeroesThisLife++;
                if (ZeroesThisLife == 3 && StatisTimer < 0)
                    StatisTimer = Main.rand.Next(20 * 60, 40 * 60 + 1);
            }
        }

        /// <summary>[choix] "close proximity to enemies": a hostile enemy within 20 blocks.</summary>
        private bool EnemyNear => Main.npc.Any(n => n.active && !n.friendly && !n.townNPC && n.lifeMax > 5 && n.damage > 0 && n.Distance(Player.Center) < 20 * 16f);

        /// <summary>
        /// Calamity++: the meter goes back up at rest, with no enemy nearby and no boss; faster when sitting, lying down or near a
        /// campfire (Balance/stamina.json). Nothing in Full Fandom (the page only knows NPCs, death and reconnecting).
        /// </summary>
        private void Rest()
        {
            var b = StaminaBalance.Current;
            if (b.RestPerSecond <= 0f || CalamityPlayer.areThereAnyDamnBosses || EnemyNear)
                return;
            bool comfy = Player.sitting.isSitting || Player.sleeping.isSleeping || Player.HasBuff(BuffID.Campfire);
            Gain((comfy ? b.ComfortPerSecond : b.RestPerSecond) / 60f);
        }

        /// <summary>Continuous losses, in points per second.</summary>
        private float LossPerSecond()
        {
            var cal = Player.Calamity();
            float rate = 0f;
            if (EnemyNear)
                rate += cal.ZoneCalamity ? 2f : 1f;
            if (CalamityPlayer.areThereAnyDamnBosses)
                rate += 1f;
            if (Player.gem >= 0)
                rate += 1f / 70f;
            if (Player.ZoneUnderworldHeight || Player.ZoneSnow || Player.ZoneSkyHeight)
                rate += 1f / 80f;
            if (Player.channel && Player.itemAnimation > 0 && DrainingWeapons.Contains(Player.HeldItem.type))
                rate += 1f;
            // Dormant Brimseeker: 1 point per minute for each Brimseeker beyond the first
            int seekers = Player.ownedProjectileCounts[ModContent.ProjectileType<DormantBrimseekerBab>()];
            if (seekers > 1)
                rate += seekers / 60f;
            return rate;
        }

        /// <summary>Talking with an NPC: the Stylist and the Zoologist empty the meter; the others change it by 5 per second.</summary>
        private void Talk()
        {
            if (Player.talkNPC < 0)
                return;
            int type = Main.npc[Player.talkNPC].type;
            if (type is NPCID.Stylist or NPCID.BestiaryGirl)
            {
                // Calamity++: drops by a few points per second instead of emptying it all
                float drain = StaminaBalance.Current.StylistDrainPerSecond;
                if (drain > 0f)
                    Lose(drain / 60f, alreadyReduced: true);
                else
                    Stamina = 0f;
                return;
            }
            // [choix, to be validated] The page says "decreasing" under the "Gaining Stamina" title: Full Fandom as is,
            // Calamity++ goes up by 5 per second (the obvious meaning of the section)
            if (FandomMode.IsFull)
                Lose(5f / 60f);
            else
                Gain(5f / 60f);
        }

        /// <summary>"Flying for more than 1 second decreases Stamina by 90 points per life": once per life (Calamity++: 20).</summary>
        private void Flight()
        {
            bool flying = Player.wingsLogic > 0 && Player.controlJump && Player.velocity.Y != 0f && Player.wingTime < Player.wingTimeMax
                && !Player.mount.Active;
            flyFrames = flying ? flyFrames + 1 : 0;
            if (flyFrames > 60 && !flightPenalty)
            {
                flightPenalty = true;
                Lose(StaminaBalance.Current.FlightLoss, alreadyReduced: true);
            }
        }

        public void ThrewSnowball()
        {
            if (++snowballs % 40 == 0)
                Lose(1f);
        }

        private static HashSet<int> drainingWeapons;

        /// <summary>Held beam weapons from the page: Sparkling Empress, Last Prism, Cruel Jewel, Yharim's Crystal.</summary>
        private static HashSet<int> DrainingWeapons => drainingWeapons ??= new HashSet<int>(
            new[] { "Sparkling Empress", "Last Prism", "Cruel Jewel", "Yharim's Crystal" }.Select(WikiRecipes.ResolveItem).Where(t => t > 0));
    }

    /// <summary>
    /// Stamina reductions in Calamity++ (Balance/stamina.json, [validé] 30/11, 2nd feedback); in Full Fandom and in
    /// Minimal, the page's values (the defaults here).
    /// </summary>
    public class StaminaBalance
    {
        public float LossDivisor { get; set; } = 1f;
        public float FlightLoss { get; set; } = 90f;
        /// <summary>Stylist, Zoologist: points lost per second of talking; 0 = the meter is emptied at once (page).</summary>
        public float StylistDrainPerSecond { get; set; }
        /// <summary>Frames between two one-point losses at the dust cap (page: half a second).</summary>
        public int DustLossInterval { get; set; } = 30;
        public float RestPerSecond { get; set; }
        public float ComfortPerSecond { get; set; }
        /// <summary>The Stamina Draught (invented potion) can be crafted.</summary>
        public bool Draught { get; set; }

        public static StaminaBalance Current { get; private set; } = new();

        public static void Load(Mod mod)
        {
            Current = new StaminaBalance();
            if (!FandomMode.IsPlus || !mod.FileExists("Balance/stamina.json"))
                return;
            Current = System.Text.Json.JsonSerializer.Deserialize<StaminaBalance>(mod.GetFileBytes("Balance/stamina.json"),
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = System.Text.Json.JsonCommentHandling.Skip }) ?? new();
        }
    }

    public class StaminaBalanceSystem : ModSystem
    {
        public override void PostSetupContent() => StaminaBalance.Load(Mod);
    }

    /// <summary>Snowballs (1 point per 40) and astral ore (1 point per 20 blocks).</summary>
    public class StaminaSources : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.type == ProjectileID.SnowBallFriendly && source is EntitySource_ItemUse use && use.Player.whoAmI == Main.myPlayer)
                StaminaPlayer.Get(use.Player).ThrewSnowball();
        }
    }

    public class StaminaAstralOre : GlobalTile
    {
        private static int mined;

        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (fail || effectOnly || Main.netMode == NetmodeID.Server || type != ModContent.TileType<CalamityMod.Tiles.Ores.AstralOre>())
                return;
            if (Main.LocalPlayer.Distance(new Microsoft.Xna.Framework.Vector2(i, j) * 16f) > 30 * 16f)
                return;
            if (++mined % 20 == 0)
                StaminaPlayer.Get(Main.LocalPlayer).Lose(1f);
        }
    }
}
