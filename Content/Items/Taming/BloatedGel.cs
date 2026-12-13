using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Taming;
using CalamityFandom.Content.NPCs.Inventors;
using CalamityMod.CalPlayer;
using CalamityMod.Events;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Items.Taming
{
    /// Wiki : Bloated Gel.txt
    /// <summary>
    /// Bloated Gel : récompense du Taming de King Slime (page Taming, sans page à elle). [validé 09/12, idée de
    /// l'utilisateur] Calamity++ seulement (Full Fandom : souvenir sans effet) : accessoire « spectateur » pour le
    /// multijoueur. Les boss (et leurs morceaux, sbires et projectiles) font comme si le joueur n'existait pas, et il ne
    /// peut pas les toucher. Pas les événements ni les ennemis ordinaires. Garde-fous contre le « support » : état figé
    /// pendant tout un combat, équipe à part (6, invisible) pendant le combat, soin du Spectre bloqué entre spectateurs et
    /// combattants, PvP coupé, le spectateur ne compte pas dans la vie des boss. Voir SpectatorSystem.
    /// Sprite de l'utilisateur (13/12, 38×36, pas de rendu porté).
    /// </summary>
    public class BloatedGel : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 36;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 50);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!FandomMode.IsFull)
                player.GetModPlayer<SpectatorPlayer>().Wants = true;
        }

        // Full Fandom : souvenir (règle des récompenses du Taming sans page, 31/10)
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!FandomMode.IsFull)
            {
                // [choix 11/12] État affiché pendant un combat, pour savoir si la gelée agit (retour du 11/12)
                // [choix 13/12] avec ce qui tient le combat : le boss, ou le temps qui reste après son départ (retour du 13/12)
                if (SpectatorSystem.Locked)
                {
                    bool on = Main.LocalPlayer.GetModPlayer<SpectatorPlayer>().Spectating;
                    string cause = SpectatorSystem.FightCause ?? Language.GetTextValue("Mods.CalamityFandom.Items.BloatedGel.Ending",
                        (SpectatorSystem.GraceLeft + 59) / 60);
                    tooltips.Add(new TooltipLine(Mod, "SpectatorState", Language.GetTextValue(
                        "Mods.CalamityFandom.Items.BloatedGel." + (on ? "LockedOn" : "LockedOff"), cause)) { OverrideColor = Color.LightGray });
                }
                return;
            }
            tooltips.RemoveAll(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
            tooltips.Add(new TooltipLine(Mod, "Souvenir", Language.GetTextValue("Mods.CalamityFandom.Items.BloatedGel.Souvenir")));
        }
    }

    public class BloatedGelDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.KingSlime;

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            var tamed = new LeadingConditionRule(new TamedCondition());
            tamed.OnSuccess(ItemDropRule.Common(ModContent.ItemType<BloatedGel>()));
            npcLoot.Add(tamed);
        }
    }

    public class SpectatorPlayer : ModPlayer
    {
        /// <summary>Bloated Gel portée ce tick (Calamity++).</summary>
        public bool Wants;
        /// <summary>Spectateur effectif : suit Wants hors combat, figé pendant un combat. Décidé par le client du joueur,
        /// synchronisé.</summary>
        public bool Spectating;
        /// <summary>Équipe d'avant le combat, rendue à la fin (chaque machine garde la sienne).</summary>
        public int SavedTeam = -1;

        public override void ResetEffects() => Wants = false;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            // [validé 09/12] État figé pendant tout un combat (et quelques secondes après : changements de phase, boss qui
            // en appelle un autre), pour qu'on ne puisse pas changer de rôle au milieu
            if (!SpectatorSystem.Locked)
                Spectating = Wants;
        }

        public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot) => !(Spectating && SpectatorSystem.IsBossNPC(npc));

        public override bool CanBeHitByProjectile(Projectile proj)
        {
            if (!Spectating)
                return true;
            if (proj.hostile && SpectatorSystem.FromBoss(proj))
                return false;
            // PvP coupé pour le spectateur (les deux sens)
            return !(proj.friendly && proj.owner != Player.whoAmI && proj.owner < Main.maxPlayers);
        }

        public override bool CanHitPvp(Item item, Player target) =>
            !Spectating && !target.GetModPlayer<SpectatorPlayer>().Spectating;

        public override bool CanHitPvpWithProj(Projectile proj, Player target) =>
            !Spectating && !target.GetModPlayer<SpectatorPlayer>().Spectating;

        public override void CopyClientState(ModPlayer targetCopy) => ((SpectatorPlayer)targetCopy).Spectating = Spectating;

        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            if (((SpectatorPlayer)clientPlayer).Spectating != Spectating)
                SyncPlayer(-1, Main.myPlayer, false);
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket p = Mod.GetPacket();
            p.Write((byte)CalamityFandom.ExtraPacket.Spectator);
            p.Write((byte)Player.whoAmI);
            p.Write(Spectating);
            p.Send(toWho, fromWho);
        }

        /// <summary>Reçu : client -> serveur (relayé aux autres), ou serveur -> clients.</summary>
        public static void Receive(BinaryReader reader, int whoAmI)
        {
            int who = reader.ReadByte();
            bool spectating = reader.ReadBoolean();
            if (Main.netMode == NetmodeID.Server)
                who = whoAmI;
            var sp = Main.player[who].GetModPlayer<SpectatorPlayer>();
            sp.Spectating = spectating;
            if (Main.netMode == NetmodeID.Server)
                sp.SyncPlayer(-1, whoAmI, false);
        }
    }

    /// <summary>Marque les PNJ et projectiles nés d'un boss (sbires, mains, projectiles), synchronisée avec le PNJ.</summary>
    public class SpectatorNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool FromBoss;

        public override void OnSpawn(NPC npc, IEntitySource source) => FromBoss = SpectatorSystem.SourceIsBoss(source);

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(FromBoss);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => FromBoss = bitReader.ReadBit();

        public override bool? CanBeHitByItem(NPC npc, Player player, Item item) =>
            player.GetModPlayer<SpectatorPlayer>().Spectating && SpectatorSystem.IsBossNPC(npc) ? false : null;

        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            if (projectile.owner >= 0 && projectile.owner < Main.maxPlayers && (projectile.friendly || projectile.minion)
                && Main.player[projectile.owner].GetModPlayer<SpectatorPlayer>().Spectating && SpectatorSystem.IsBossNPC(npc))
                return false;
            return null;
        }
    }

    public class SpectatorProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool FromBoss;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            FromBoss = SpectatorSystem.SourceIsBoss(source);
            // Soin du Spectre (Spirit Heal, ai[0] = joueur soigné) : pas entre un spectateur et un combattant pendant un
            // combat ; le soin revient à celui qui l'a produit. Le Spectre ne regarde pas les équipes quand personne n'a
            // le PvP, d'où ce cas à part.
            if (projectile.type == ProjectileID.SpiritHeal && SpectatorSystem.Locked)
            {
                int target = (int)projectile.ai[0];
                if (target >= 0 && target < Main.maxPlayers && projectile.owner < Main.maxPlayers
                    && SpectatorSystem.Spectating(target) != SpectatorSystem.Spectating(projectile.owner))
                    projectile.ai[0] = projectile.owner;
            }
        }

        public override void SendExtraAI(Projectile projectile, BitWriter bitsByte, BinaryWriter binaryWriter) => bitsByte.WriteBit(FromBoss);

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader) => FromBoss = bitReader.ReadBit();
    }

    /// <summary>
    /// Combat de boss en cours, équipe des spectateurs, et crochets qui rendent les spectateurs invisibles aux boss : pendant
    /// la mise à jour d'un PNJ de boss (ou d'un de ses projectiles), les spectateurs sont marqués morts, ce que toutes les
    /// IA (Terraria, Calamity, autres mods) savent ignorer : ciblage, debuffs de zone, départ du boss s'il ne reste
    /// personne.
    /// </summary>
    public class SpectatorSystem : ModSystem
    {
        /// <summary>[validé 09/12] Équipe à part des spectateurs (Terraria en a 6, de 0 à 5) ; blanche comme « aucune ».</summary>
        public const int Team = 6;
        /// <summary>[choix 13/12] Le verrou dure encore 2 s après le dernier boss (phases, boss qui en appelle un autre) ;
        /// 5 s avant le retour du 13/12, qui trouvait la fin trop lente.</summary>
        public const int GraceTicks = 120;
        /// <summary>[choix 13/12] Un boss ne tient le combat que si un combattant (vivant, sans la gelée) est à moins de
        /// 6000 px (375 blocs) : un boss qui s'en va (jour, joueurs morts, joueurs partis loin) ne bloque plus.</summary>
        public const float EngageRange = 6000f;

        public static bool Locked => graceTimer > 0;
        /// <summary>Ticks restants du verrou (infobulle).</summary>
        public static int GraceLeft => graceTimer;
        /// <summary>Nom du boss qui tient le combat ce tick, null pendant le délai qui suit (infobulle).</summary>
        public static string FightCause;
        private static int graceTimer;
        private static int spectators;
        private static NPC scaling;
        private static int draedonType = -1;
        private static readonly bool[] savedDead = new bool[Main.maxPlayers + 1];

        /// <summary>Mini-boss d'événements (pas concernés, demande du 09/12).</summary>
        private static readonly HashSet<int> EventBosses = new()
        {
            NPCID.MourningWood, NPCID.Pumpking, NPCID.Everscream, NPCID.SantaNK1, NPCID.IceQueen, NPCID.HeadlessHorseman,
            NPCID.MartianSaucerCore, NPCID.MartianSaucer, NPCID.MartianSaucerCannon, NPCID.MartianSaucerTurret,
            NPCID.DD2Betsy, NPCID.DD2DarkMageT1, NPCID.DD2DarkMageT3, NPCID.DD2OgreT2, NPCID.DD2OgreT3,
            NPCID.PirateShip, NPCID.PirateShipCannon, NPCID.GoblinSummoner,
        };

        public static bool Spectating(int player) =>
            Main.player[player].active && Main.player[player].GetModPlayer<SpectatorPlayer>().Spectating;

        public override void Load()
        {
            if (Main.teamColor.Length <= Team)
            {
                Array.Resize(ref Main.teamColor, Team + 1);
                Main.teamColor[Team] = Color.White;
            }
            On_NPC.UpdateNPC += UpdateNPC;
            On_Projectile.Update += UpdateProjectile;
            On_NPC.ScaleStats += ScaleStats;
            On_NPC.GetActivePlayerCount += GetActivePlayerCount;
            On_Player.Update += UpdatePlayer;
            On_Player.TeamChangeAllowed += TeamChangeAllowed;
        }

        public override void Unload()
        {
            if (Main.teamColor != null && Main.teamColor.Length > Team)
                Array.Resize(ref Main.teamColor, Team);
        }

        // Pas de combat hérité d'un autre monde
        public override void ClearWorld()
        {
            graceTimer = 0;
            FightCause = null;
        }

        public override void PostSetupContent()
        {
            if (ModContent.TryFind<ModNPC>("CalamityMod", "Draedon", out var draedon))
                draedonType = draedon.Type;
        }

        /// <summary>PNJ de boss : boss, compté comme boss, morceau (realLife) ou, pendant le combat seulement, né d'un boss ;
        /// jamais pendant la Boss Rush ni pour les événements.</summary>
        public static bool IsBossNPC(NPC npc) => IsBossNPC(npc, 0, Locked);

        /// <summary>
        /// Ce qui fait durer le combat : les boss eux-mêmes et leurs morceaux, pas les PNJ qu'ils ont fait naître. [technique,
        /// retour du 11/12] Avant, les slimes de King Slime restés après sa mort comptaient : le combat ne finissait jamais,
        /// et l'état du porteur restait figé (actif après avoir retiré la gelée, inactif après l'avoir mise).
        /// </summary>
        public static bool IsFightNPC(NPC npc) => IsBossNPC(npc, 0, false) && !TamingLeave.IsLeaving(npc) && Engaged(npc);

        /// <summary>
        /// [technique, retour du 13/12] Un boss apprivoisé qui part (jusqu'à 6 s d'animation), ou un boss qui fuit ou attend
        /// loin de tout combattant, faisait durer le combat bien après sa vraie fin.
        /// </summary>
        private static bool Engaged(NPC npc)
        {
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead && !p.GetModPlayer<SpectatorPlayer>().Spectating
                    && p.DistanceSQ(npc.Center) < EngageRange * EngageRange)
                    return true;
            return false;
        }

        private static bool IsBossNPC(NPC npc, int depth, bool children)
        {
            if (npc == null || !npc.active || BossRushEvent.BossRushActive || IsEventNPC(npc.type))
                return false;
            if (npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type] || npc.type == draedonType)
                return true;
            if (children && npc.TryGetGlobalNPC(out SpectatorNPC g) && g.FromBoss)
                return true;
            return depth < 3 && npc.realLife >= 0 && npc.realLife != npc.whoAmI && IsBossNPC(Main.npc[npc.realLife], depth + 1, children);
        }

        private static bool IsEventNPC(int type) =>
            EventBosses.Contains(type) || NPCID.Sets.BelongsToInvasionOldOnesArmy[type] || NPCID.Sets.BelongsToInvasionGoblinArmy[type]
            || NPCID.Sets.BelongsToInvasionFrostLegion[type] || NPCID.Sets.BelongsToInvasionPirate[type]
            || NPCID.Sets.BelongsToInvasionMartianMadness[type];

        public static bool FromBoss(Projectile proj) => proj.TryGetGlobalProjectile(out SpectatorProjectile g) && g.FromBoss;

        public static bool SourceIsBoss(IEntitySource source) => source is EntitySource_Parent p && p.Entity switch
        {
            NPC n => IsBossNPC(n),
            Projectile pr => pr.hostile && FromBoss(pr),
            _ => false,
        };

        public override void PostUpdateNPCs()
        {
            NPC holder = null;
            foreach (NPC npc in Main.ActiveNPCs)
                if (IsFightNPC(npc)) { holder = npc; break; }
            if (holder != null && holder.realLife >= 0 && holder.realLife < Main.maxNPCs && Main.npc[holder.realLife].active)
                holder = Main.npc[holder.realLife];
            FightCause = holder?.FullName;
            graceTimer = holder != null ? GraceTicks : Math.Max(0, graceTimer - 1);
        }

        public override void PostUpdatePlayers()
        {
            spectators = 0;
            foreach (Player p in Main.ActivePlayers)
            {
                var sp = p.GetModPlayer<SpectatorPlayer>();
                bool inTeam = sp.Spectating && Locked;
                if (sp.Spectating)
                    spectators++;
                // [validé 09/12] Pendant un combat, le spectateur passe dans une équipe à part : les effets d'équipe (boosters
                // Nebula, soins et buffs des autres mods) ne vont plus de lui aux combattants ni l'inverse
                if (inTeam && p.team != Team)
                {
                    sp.SavedTeam = p.team;
                    p.team = Team;
                }
                else if (!inTeam && p.team == Team)
                {
                    p.team = Math.Max(0, sp.SavedTeam);
                    sp.SavedTeam = -1;
                }
            }
        }

        private static bool TeamChangeAllowed(On_Player.orig_TeamChangeAllowed orig, Player self) =>
            orig(self) && !(self.GetModPlayer<SpectatorPlayer>().Spectating && Locked);

        // Pendant la mise à jour d'un PNJ ou d'un projectile de boss, les spectateurs « n'existent pas »
        private static void UpdateNPC(On_NPC.orig_UpdateNPC orig, NPC self, int i)
        {
            if (spectators == 0 || !IsBossNPC(self))
            {
                orig(self, i);
                return;
            }
            HideSpectators();
            try { orig(self, i); }
            finally { ShowSpectators(); }
        }

        private static void UpdateProjectile(On_Projectile.orig_Update orig, Projectile self, int i)
        {
            if (spectators == 0 || !self.active || !self.hostile || !FromBoss(self))
            {
                orig(self, i);
                return;
            }
            HideSpectators();
            try { orig(self, i); }
            finally { ShowSpectators(); }
        }

        private static void HideSpectators()
        {
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player p = Main.player[i];
                savedDead[i] = p.dead;
                if (p.active && p.GetModPlayer<SpectatorPlayer>().Spectating)
                    p.dead = true;
            }
        }

        private static void ShowSpectators()
        {
            for (int i = 0; i < Main.maxPlayers; i++)
                Main.player[i].dead = savedDead[i];
        }

        // Le spectateur n'est pas compté dans la vie des boss en multijoueur ([validé 09/12])
        private static void ScaleStats(On_NPC.orig_ScaleStats orig, NPC self, int? activePlayersCount, GameModeData gameModeData, float? strengthOverride)
        {
            scaling = self;
            try { orig(self, activePlayersCount, gameModeData, strengthOverride); }
            finally { scaling = null; }
        }

        private static int GetActivePlayerCount(On_NPC.orig_GetActivePlayerCount orig)
        {
            int count = orig();
            if (Main.netMode == NetmodeID.SinglePlayer || scaling == null || !(scaling.boss || NPCID.Sets.ShouldBeCountedAsBoss[scaling.type]))
                return count;
            int specs = 0;
            foreach (Player p in Main.ActivePlayers)
                if (p.GetModPlayer<SpectatorPlayer>().Spectating)
                    specs++;
            return Math.Max(1, count - specs);
        }

        // Pour Calamity, le spectateur n'est pas en combat de boss (adrénaline, temps de réapparition, plancher de défense)
        private static void UpdatePlayer(On_Player.orig_Update orig, Player self, int i)
        {
            if (!self.GetModPlayer<SpectatorPlayer>().Spectating || !CalamityPlayer.areThereAnyDamnBosses)
            {
                orig(self, i);
                return;
            }
            CalamityPlayer.areThereAnyDamnBosses = false;
            try { orig(self, i); }
            finally { CalamityPlayer.areThereAnyDamnBosses = true; }
        }
    }
}
