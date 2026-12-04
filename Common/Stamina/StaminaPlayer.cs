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
    /// Wiki : Stamina Meter.txt — jauge d'endurance de la Revengeance, débloquée avec la Rage et l'Adrénaline par le
    /// Metabolic Converter. Pleine à l'apparition (base 100, jusqu'à 1852 avec les bonus), elle baisse selon les causes de la
    /// page ; à 0, Panic Attack : au moins 9 s (infobox), puis tant que la jauge reste à 0 ([validé] 30/11) ; la troisième
    /// fois dans la même vie, Dark Statis arrive 20 à 40 s plus tard. Remplie en mourant ou en revenant dans le monde.
    /// Calamity++ : allègements de <see cref="StaminaBalance"/> (Balance/stamina.json). Choix : `docs/decisions.md`,
    /// « Stamina Meter ».
    /// </summary>
    public class StaminaPlayer : ModPlayer
    {
        public const int BaseMax = 100;

        /// <summary>Bonus d'endurance maximale des objets permanents (page Stamina Meter, YashBrowns).</summary>
        public static readonly (string booster, int amount)[] Upgrades =
        {
            (nameof(DustBunny), 100), (nameof(MagmaBooster), 150), (nameof(EverInk), 250), (nameof(YashBrowns), 250),
            (nameof(StaminaoftheVengeful), 500), (nameof(Sunwitch), 502),
        };

        public float Stamina = BaseMax;
        public int ZeroesThisLife;
        /// <summary>Debug Stamina Disabler équipé : la mécanique est coupée (remis à faux chaque image).</summary>
        public bool Disabled;
        /// <summary>Images avant l'arrivée de Dark Statis (-1 : rien de prévu).</summary>
        public int StatisTimer = -1;

        private int flyFrames;
        private bool flightPenalty;
        private int snowballs;
        private int dustCheck;

        private WikiBoosterPlayer Boosters => Player.GetModPlayer<WikiBoosterPlayer>();

        public int Max => BaseMax + Upgrades.Where(u => Boosters.Used.Contains(u.booster)).Sum(u => u.amount);

        /// <summary>Revengeance, après le Metabolic Converter (comme la Rage et l'Adrénaline).</summary>
        public bool Active => !Disabled && CalamityWorld.revenge && Player.GetModPlayer<MetabolicPlayer>().Converted;

        /// <summary>
        /// Cookie Bunny : toutes les pertes divisées par deux (sauf le Stylist et la Zoologist) ; Calamity++ : divisées en plus
        /// par <see cref="StaminaBalance.LossDivisor"/>.
        /// </summary>
        private float LossFactor(bool alreadyReduced) => (Boosters.Used.Contains(nameof(CookieBunny)) ? 0.5f : 1f)
            / (alreadyReduced ? 1f : Math.Max(1f, StaminaBalance.Current.LossDivisor));

        public static StaminaPlayer Get(Player player) => player.GetModPlayer<StaminaPlayer>();

        /// <param name="alreadyReduced">Perte déjà allégée par Balance/stamina.json (vol, Stylist, poussières) : pas de
        /// division par LossDivisor en plus (décision du 03/12).</param>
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

        /// <summary>Gain d'endurance (PNJ, repos, potion) : possible même pendant une Panic Attack, qui s'arrête alors.</summary>
        public void Gain(float amount)
        {
            if (Active && amount > 0f)
                Stamina = Math.Min(Max, Stamina + amount);
        }

        public override void PostUpdateEquips()
        {
            if (Player.HasBuff<PanicAttack>())
            {
                // Plus aucun dash (Calamity et vanilla)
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
            // Panic Attack : au moins ses 9 s, puis tant que la jauge reste à 0 ([validé] 30/11, 2e retour : avant, la jauge
            // repartait pleine à la fin) ; seuls les PNJ, la mort, la reconnexion (et en Calamity++ le repos, la potion)
            // la font remonter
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
                    // « Hitting the dust cap of 1000 » : 1 point par demi-seconde tant qu'il y a 1000 poussières ou plus
                    // (Calamity++ : toutes les 5 s)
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

        /// <summary>[choix] « close proximity to enemies » : un ennemi hostile à moins de 20 blocs.</summary>
        private bool EnemyNear => Main.npc.Any(n => n.active && !n.friendly && !n.townNPC && n.lifeMax > 5 && n.damage > 0 && n.Distance(Player.Center) < 20 * 16f);

        /// <summary>
        /// Calamity++ : la jauge remonte au repos, sans ennemi proche ni boss ; plus vite assis, couché ou près d'un feu de
        /// camp (Balance/stamina.json). Rien en Full Fandom (la page ne connaît que les PNJ, la mort et la reconnexion).
        /// </summary>
        private void Rest()
        {
            var b = StaminaBalance.Current;
            if (b.RestPerSecond <= 0f || CalamityPlayer.areThereAnyDamnBosses || EnemyNear)
                return;
            bool comfy = Player.sitting.isSitting || Player.sleeping.isSleeping || Player.HasBuff(BuffID.Campfire);
            Gain((comfy ? b.ComfortPerSecond : b.RestPerSecond) / 60f);
        }

        /// <summary>Pertes continues, en points par seconde.</summary>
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
            // Dormant Brimseeker : 1 point par minute pour chaque Brimseeker au-delà du premier
            int seekers = Player.ownedProjectileCounts[ModContent.ProjectileType<DormantBrimseekerBab>()];
            if (seekers > 1)
                rate += seekers / 60f;
            return rate;
        }

        /// <summary>Discussion avec un PNJ : le Stylist et la Zoologist vident la jauge ; les autres la changent de 5 par seconde.</summary>
        private void Talk()
        {
            if (Player.talkNPC < 0)
                return;
            int type = Main.npc[Player.talkNPC].type;
            if (type is NPCID.Stylist or NPCID.BestiaryGirl)
            {
                // Calamity++ : baisse de quelques points par seconde au lieu de tout vider
                float drain = StaminaBalance.Current.StylistDrainPerSecond;
                if (drain > 0f)
                    Lose(drain / 60f, alreadyReduced: true);
                else
                    Stamina = 0f;
                return;
            }
            // [choix, à valider] La page dit « decreasing » sous le titre « Gaining Stamina » : Full Fandom tel quel,
            // Calamity++ remonte de 5 par seconde (le sens évident de la section)
            if (FandomMode.IsFull)
                Lose(5f / 60f);
            else
                Gain(5f / 60f);
        }

        /// <summary>« Flying for more than 1 second decreases Stamina by 90 points per life » : une fois par vie (Calamity++ : 20).</summary>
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

        /// <summary>Armes à rayon tenu de la page : Sparkling Empress, Last Prism, Cruel Jewel, Yharim's Crystal.</summary>
        private static HashSet<int> DrainingWeapons => drainingWeapons ??= new HashSet<int>(
            new[] { "Sparkling Empress", "Last Prism", "Cruel Jewel", "Yharim's Crystal" }.Select(WikiRecipes.ResolveItem).Where(t => t > 0));
    }

    /// <summary>
    /// Allègements de la Stamina en Calamity++ (Balance/stamina.json, [validé] 30/11, 2e retour) ; en Full Fandom et en
    /// Minimal, les valeurs de la page (celles par défaut ici).
    /// </summary>
    public class StaminaBalance
    {
        public float LossDivisor { get; set; } = 1f;
        public float FlightLoss { get; set; } = 90f;
        /// <summary>Stylist, Zoologist : points perdus par seconde de discussion ; 0 = la jauge est vidée d'un coup (page).</summary>
        public float StylistDrainPerSecond { get; set; }
        /// <summary>Images entre deux pertes d'un point au plafond de poussières (page : une demi-seconde).</summary>
        public int DustLossInterval { get; set; } = 30;
        public float RestPerSecond { get; set; }
        public float ComfortPerSecond { get; set; }
        /// <summary>La Stamina Draught (potion inventée) se fabrique.</summary>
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

    /// <summary>Boules de neige (1 point par 40) et minerai astral (1 point par 20 blocs).</summary>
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
