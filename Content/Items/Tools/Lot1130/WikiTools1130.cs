using System;
using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityFandom.Content.Items.Accessories.Lot1130;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.UI.CalamitasEnchants;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// Lot du 30/11 (4) : outils du wiki. Sources absentes (TODO) : Umbrus (Umbren Sprayer).

namespace CalamityFandom.Content.Items.Tools.Lot1130
{
    /// <summary>
    /// Wiki : Rod of Harmony.txt — forme « Exhume » de la Rod of Discord (Brimstone Locus de Calamity) : téléporte au curseur,
    /// seulement après la Boss Rush ; Chaos State 15 s (pas d'autre téléportation, -30 % de dégâts, chute accélérée) ; une
    /// fois sur cinq, un effet au hasard parmi les 15 de la page ; dans l'Abysse, tue sur le coup.
    /// </summary>
    public class RodofHarmony : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 38;
            Item.useTime = Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item6;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.HotPink>();
            Item.value = Item.sellPrice(gold: 32);
        }

        public override bool CanUseItem(Player player) => DownedBossSystem.downedBossRush && !player.HasBuff(BuffID.ChaosState);

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            Vector2 destination = Main.MouseWorld - new Vector2(player.width / 2f, player.height);
            if (Collision.SolidCollision(destination, player.width, player.height))
                return true;
            player.Teleport(destination, TeleportationStyleID.RodOfDiscord);
            NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, player.whoAmI, destination.X, destination.Y, TeleportationStyleID.RodOfDiscord);
            player.AddBuff(BuffID.ChaosState, 15 * 60);
            player.GetModPlayer<HarmonyPlayer>().Chaos = true;
            if (player.Calamity().ZoneAbyss)
            {
                // Trivia : la tige tue dans l'Abysse
                player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.RodofHarmony.Abyss", player.name)), 9999, 0);
                return true;
            }
            if (Main.rand.NextBool(5))
                HarmonyPlayer.RandomEffect(player);
            return true;
        }
    }

    /// <summary>
    /// Wiki : Umbren Sprayer.txt — jet de brume du chaos (40 blocs, très rapide, à travers les blocs et les ennemis) qui ne
    /// blesse pas : tout PNJ touché (ennemi, bestiole, PNJ de ville, boss) disparaît en fumée violette, sans butin, et un boss
    /// n'est pas compté comme vaincu. Sans munitions ni mana. Lâché par Umbrus (TODO).
    /// </summary>
    public class UmbrenSprayer : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 34;
            Item.useTime = Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item34;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.HotPink>();
            Item.value = 10 * 5;
            Item.shoot = ModContent.ProjectileType<ChaosMist>();
            Item.shootSpeed = 16f;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-2f, 0f);
    }

    /// <summary>
    /// Wiki : Aurikia-5220.txt — réunit le Shellphone, l'Asgardian Aegis, les Seeking Mechanisms, le XO-Tell, le Q.C.S.T.T. et
    /// le Stat Meter. Dans l'inventaire : toutes les informations du Shellphone ; mis en favori : effets de l'Asgardian Aegis
    /// (dont son dash). Utilisé : retour au point d'apparition. [technique] Le menu de téléportation (laboratoires,
    /// sous-mondes) et le journal de messages (XO-Tell, pas encore fait) ne sont pas là ; un exemplaire par joueur et l'interdiction de
    /// le jeter ne sont pas imposés.
    /// </summary>
    public class Aurikia5220 : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 56;
            Item.height = 58;
            Item.useTime = Item.useAnimation = 90;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item6;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = 0;
        }

        public override bool? UseItem(Player player)
        {
            if (player.itemAnimation == player.itemAnimationMax / 2 && player.whoAmI == Main.myPlayer)
                player.Spawn(PlayerSpawnContext.RecallFromItem);
            return true;
        }

        public override void UpdateInfoAccessory(Player player) => player.RefreshInfoAccsFromItemType(ContentSamples.ItemsByType[ItemID.Shellphone]);

        public override void UpdateInventory(Player player)
        {
            if (!Item.favorited)
                return;
            int aegis = ModContent.ItemType<CalamityMod.Items.Accessories.AsgardianAegis>();
            ItemLoader.GetItem(aegis)?.UpdateAccessory(player, true);
        }
    }
}

namespace CalamityFandom.Content.Items.Tools.Lot1130
{
    /// <summary>Formes « Exhume » ajoutées à celles de Calamity (page Enchantment) quand les deux objets existent.</summary>
    public class WikiExhumes : ModSystem
    {
        private static readonly (string from, string to)[] Exhumes =
        {
            ("Rod of Discord", "Rod of Harmony"),
            ("Reassembled Electronics", "Broken Modem"),
            ("Yharim's Gift", "Yharim's Curse"),
            ("Exo Box", "Flame Cube"),
        };

        public static readonly List<(int from, int to)> Added = new();

        // Après PostAddRecipes de WikiRecipes (la table des noms) : on attend la fin des recettes
        public override void PostSetupRecipes() => Register();

        /// <summary>Ajoute les formes manquantes (une seule fois ; appelé aussi par l'auto-test, dont l'ordre n'est pas garanti).</summary>
        public static void Register()
        {
            if (Added.Count > 0)
                return;
            foreach (var (from, to) in Exhumes)
            {
                int a = WikiRecipes.ResolveItem(from), b = WikiRecipes.ResolveItem(to);
                if (a <= 0 || b <= 0 || EnchantmentManager.ItemUpgradeRelationship.ContainsKey(a))
                    continue;
                EnchantmentManager.ItemUpgradeRelationship[a] = b;
                Added.Add((a, b));
            }
        }

        public override void Unload() => Added.Clear();
    }

    /// <summary>Chaos State de la Rod of Harmony et ses effets au hasard.</summary>
    public class HarmonyPlayer : ModPlayer
    {
        public bool Chaos;
        public int LifeCuts;
        public bool MinionBoost;

        public override void OnRespawn()
        {
            LifeCuts = 0;
            Chaos = MinionBoost = false;
        }

        public override void PostUpdateEquips()
        {
            if (Chaos && !Player.HasBuff(BuffID.ChaosState))
                Chaos = MinionBoost = false;
            if (Chaos)
            {
                Player.GetDamage<GenericDamageClass>() *= 0.7f;
                Player.gravity *= 1.6f;
                Player.maxFallSpeed *= 1.4f;
            }
            if (MinionBoost)
                Player.maxMinions += 30;
            if (LifeCuts > 0)
                Player.statLifeMax2 = (int)(Player.statLifeMax2 * Math.Pow(0.9, LifeCuts));
        }

        /// <summary>Un des 15 effets de la page, au hasard.</summary>
        public static void RandomEffect(Player player)
        {
            var source = player.GetSource_Misc("RodofHarmony");
            var harmony = player.GetModPlayer<HarmonyPlayer>();
            switch (Main.rand.Next(15))
            {
                case 0:
                    // [technique] The Devourer of Gods : le combat normal (pas directement sa seconde phase)
                    Summon(player, ModContent.NPCType<CalamityMod.NPCs.DevourerofGods.DevourerofGodsHead>());
                    break;
                case 1:
                    Summon(player, ModContent.NPCType<Legacy.NPCs.NormalNPCs.ArmoredDiggerHead>());
                    break;
                case 2:
                    player.velocity.Y = -24f;
                    break;
                case 3:
                    SoundEngine.PlaySound(SoundID.ScaryScream, player.Center);
                    break;
                case 4:
                    Projectile.NewProjectile(source, player.Center, new Vector2(0f, 2f), ModContent.ProjectileType<HarmonyDynamite>(), 0, 0f, player.whoAmI);
                    break;
                case 5:
                    Projectile.NewProjectile(source, player.Center - new Vector2(Main.rand.NextFloat(-200f, 200f), 900f), new Vector2(0f, 14f),
                        ModContent.ProjectileType<HarmonyMeteor>(), Main.expertMode ? 260 : 260, 0f, Main.myPlayer);
                    break;
                case 6:
                    player.AddBuff(BuffID.VortexDebuff, 60 * 60);
                    break;
                case 7:
                    harmony.LifeCuts++;
                    break;
                case 8:
                    NPC victim = Main.npc.Where(n => n.active && !n.friendly && !n.boss && n.lifeMax > 5 && !n.dontTakeDamage)
                        .OrderBy(n => n.Distance(player.Center)).FirstOrDefault();
                    victim?.StrikeInstantKill();
                    break;
                case 9:
                    RandomDifficulty();
                    break;
                case 10:
                    long coins = Utils.CoinsCount(out _, player.inventory);
                    int[] split = Utils.CoinsSplit(coins);
                    int[] types = { ItemID.CopperCoin, ItemID.SilverCoin, ItemID.GoldCoin, ItemID.PlatinumCoin };
                    for (int i = 0; i < 4; i++)
                        if (split[i] > 0)
                            player.QuickSpawnItem(source, types[i], split[i]);
                    break;
                case 11:
                    harmony.MinionBoost = true;
                    break;
                case 12:
                    player.QuickSpawnItem(source, ModContent.ItemType<CalamityMod.Items.Weapons.Typeless.ColdheartIcicle>());
                    break;
                case 13:
                    Vector2 aim = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX * player.direction);
                    for (int i = 0; i < 15; i++)
                        Projectile.NewProjectile(source, player.Center, aim.RotatedByRandom(0.2f) * Main.rand.NextFloat(10f, 14f), ProjectileID.Bullet, 30, 2f, player.whoAmI);
                    break;
                default:
                    int[] sprays = { ProjectileID.PureSpray, ProjectileID.HallowSpray, ProjectileID.CorruptSpray, ProjectileID.CrimsonSpray, ProjectileID.MushroomSpray };
                    for (int i = 0; i < 12; i++)
                        Projectile.NewProjectile(source, player.Center, Main.rand.NextVector2CircularEdge(8f, 8f), sprays[Main.rand.Next(sprays.Length)], 0, 0f, player.whoAmI);
                    break;
            }
        }

        private static void Summon(Player player, int type)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
        }

        /// <summary>
        /// [choix] « Changing the world's difficulty mode at random » : hors combat de boss et en Expert ou Master, tire au
        /// hasard Expert seul, Revengeance ou Death (seul le joueur solo ou le serveur le change).
        /// </summary>
        private static void RandomDifficulty()
        {
            if (CalamityPlayer.areThereAnyDamnBosses || !Main.expertMode || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int pick = Main.rand.Next(3);
            CalamityWorld.revenge = pick >= 1;
            CalamityWorld.death = pick == 2;
            string key = pick switch { 2 => "Death", 1 => "Revengeance", _ => "Expert" };
            ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.RodofHarmony." + key), new Color(200, 80, 255));
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }
    }

    /// <summary>Dynamite de la Rod of Harmony : se divise deux fois en 4 (21 en tout), puis chaque morceau explose comme une Dynamite.</summary>
    public class HarmonyDynamite : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Dynamite;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.timeLeft = 60;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.2f, 12f);
            Projectile.rotation += Projectile.velocity.X * 0.1f;
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, -1f);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity *= 0.5f;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.3f;
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            if (Projectile.ai[0] < 2f)
            {
                for (int i = 0; i < 4; i++)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(-4.5f + 3f * i, -5f), Type, 0, 0f, Projectile.owner, Projectile.ai[0] + 1f);
                return;
            }
            var dynamite = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, ProjectileID.Dynamite, 250, 10f, Projectile.owner);
            dynamite.timeLeft = 3;
        }
    }

    /// <summary>Météore de Leviathan (Rod of Harmony) : tombe du ciel à travers les blocs, 260 dégâts (520 en Expert).</summary>
    public class HarmonyMeteor : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Meteor1;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Projectile.rotation += 0.1f;
            Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0f, 0f, 100, default, 1.4f).noGravity = true;
        }
    }

    /// <summary>Brume du chaos de l'Umbren Sprayer : 40 blocs, traverse tout ; tout PNJ touché disparaît sans butin.</summary>
    public class ChaosMist : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 14;
        }

        public override void AI()
        {
            for (int i = 0; i < 2; i++)
            {
                var dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, Projectile.velocity.X * 0.2f,
                    Projectile.velocity.Y * 0.2f, 100, default, 1.6f);
                dust.noGravity = true;
            }
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (var npc in Main.ActiveNPCs)
            {
                if (!npc.Hitbox.Intersects(Projectile.Hitbox))
                    continue;
                Vaporize(npc);
            }
        }

        /// <summary>Fait disparaître le PNJ (et tous les segments d'un ver) sans butin ni victoire.</summary>
        public static void Vaporize(NPC npc)
        {
            int root = npc.realLife >= 0 ? npc.realLife : npc.whoAmI;
            foreach (var other in Main.ActiveNPCs)
            {
                if (other.whoAmI != root && other.realLife != root)
                    continue;
                for (int i = 0; i < 25; i++)
                    Dust.NewDust(other.position, other.width, other.height, DustID.Shadowflame, 0f, -1f, 100, default, 1.8f);
                other.active = false;
                other.life = 0;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: other.whoAmI);
            }
            SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.5f }, npc.Center);
        }
    }

    public class Tools1130Checks : ModSystem
    {
        public override void Load()
        {
            Common.Debug.SelfTest.ExtraChecks.Add(t =>
            {
                WikiExhumes.Register();
                int rod = ModContent.ItemType<RodofHarmony>();
                t.Expect(EnchantmentManager.ItemUpgradeRelationship.TryGetValue(ItemID.RodofDiscord, out int result) && result == rod,
                    "Rod of Discord → Rod of Harmony (Exhume)");
                t.Expect(EnchantmentManager.ItemUpgradeRelationship.ContainsValue(ModContent.ItemType<YharimsCurse>()), "Yharim's Gift → Yharim's Curse (Exhume)");
                t.Expect(EnchantmentManager.ItemUpgradeRelationship.TryGetValue(ModContent.ItemType<CalamityMod.Items.Mounts.ExoThrone>(), out int cube)
                    && cube == ModContent.ItemType<Mounts.FlameCube>(), "Exo Box → Flame Cube (Exhume)");
            });
        }
    }
}
