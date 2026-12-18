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
    /// Wiki: Bloated Gel.txt
    /// <summary>
    /// Bloated Gel: reward of the King Slime Taming (Taming page, no page of its own). [validé 09/12, the
    /// user's idea] Calamity++ only (Full Fandom: keepsake with no effect): "spectator" accessory for
    /// multiplayer. Bosses (and their parts, minions and projectiles) act as if the player did not exist, and the player
    /// cannot hit them. Not events or ordinary enemies. Safeguards against "support": state frozen
    /// for a whole fight, separate team (6, invisible) during the fight, Spectre healing blocked between spectators and
    /// fighters, PvP off, the spectator does not count in boss life. See SpectatorSystem.
    /// The user's sprite (13/12, 38×36, no worn look).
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

        // Full Fandom: keepsake (rule for Taming rewards without a page, 31/10)
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!FandomMode.IsFull)
            {
                // [choix 11/12] State shown during a fight, to know whether the gel is working (feedback of 11/12)
                // [choix 13/12] with what holds the fight: the boss, or the time left after it leaves (feedback of 13/12)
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
        /// <summary>Bloated Gel worn this tick (Calamity++).</summary>
        public bool Wants;
        /// <summary>Effective spectator: follows Wants outside fights, frozen during a fight. Decided by the player's client,
        /// synced.</summary>
        public bool Spectating;
        /// <summary>Team from before the fight, restored at the end (each machine keeps its own).</summary>
        public int SavedTeam = -1;

        public override void ResetEffects() => Wants = false;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            // [validé 09/12] State frozen for a whole fight (and a few seconds after: phase changes, a boss that
            // summons another), so roles cannot be switched midway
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
            // PvP off for the spectator (both ways)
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

        /// <summary>Received: client -> server (relayed to the others), or server -> clients.</summary>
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

    /// <summary>Tags NPCs and projectiles spawned by a boss (minions, hands, projectiles), synced with the NPC.</summary>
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
            // Spectre healing (Spirit Heal, ai[0] = healed player): not between a spectator and a fighter during a
            // fight; the healing goes back to whoever produced it. The Spectre ignores teams when nobody has
            // PvP on, hence this special case.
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
    /// Boss fight in progress, spectator team, and hooks that make spectators invisible to bosses: during
    /// the update of a boss NPC (or one of its projectiles), spectators are marked dead, which every
    /// AI (Terraria, Calamity, other mods) knows how to ignore: targeting, area debuffs, the boss leaving when nobody
    /// is left.
    /// </summary>
    public class SpectatorSystem : ModSystem
    {
        /// <summary>[validé 09/12] Separate team for spectators (Terraria has 6, from 0 to 5); white like "none".</summary>
        public const int Team = 6;
        /// <summary>[choix 13/12] The lock lasts 2 more seconds after the last boss (phases, a boss that summons another);
        /// 5 s before the feedback of 13/12, which found the end too slow.</summary>
        public const int GraceTicks = 120;
        /// <summary>[choix 13/12] A boss only holds the fight if a fighter (alive, without the gel) is within
        /// 6000 px (375 blocks): a boss that leaves (day, dead players, players gone far away) no longer blocks.</summary>
        public const float EngageRange = 6000f;

        public static bool Locked => graceTimer > 0;
        /// <summary>Ticks left on the lock (tooltip).</summary>
        public static int GraceLeft => graceTimer;
        /// <summary>Name of the boss holding the fight this tick, null during the delay that follows (tooltip).</summary>
        public static string FightCause;
        private static int graceTimer;
        private static int spectators;
        private static NPC scaling;
        private static int draedonType = -1;
        private static readonly bool[] savedDead = new bool[Main.maxPlayers + 1];

        /// <summary>Event mini-bosses (not affected, request of 09/12).</summary>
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

        // No fight carried over from another world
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

        /// <summary>Boss NPC: a boss, counted as a boss, a part (realLife) or, during the fight only, spawned by a boss;
        /// never during the Boss Rush nor for events.</summary>
        public static bool IsBossNPC(NPC npc) => IsBossNPC(npc, 0, Locked);

        /// <summary>
        /// What makes the fight last: the bosses themselves and their parts, not the NPCs they spawned. [technique,
        /// feedback of 11/12] Before, King Slime's slimes left after its death counted: the fight never ended,
        /// and the wearer's state stayed frozen (active after removing the gel, inactive after putting it on).
        /// </summary>
        public static bool IsFightNPC(NPC npc) => IsBossNPC(npc, 0, false) && !TamingLeave.IsLeaving(npc) && Engaged(npc);

        /// <summary>
        /// [technique, feedback of 13/12] A tamed boss leaving (up to 6 s of animation), or a boss fleeing or waiting
        /// far from every fighter, made the fight last long after its real end.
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
                // [validé 09/12] During a fight, the spectator moves to a separate team: team effects (Nebula
                // boosters, healing and buffs from other mods) no longer go from them to the fighters or the reverse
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

        // During the update of a boss NPC or projectile, spectators "do not exist"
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

        // The spectator is not counted in boss life in multiplayer ([validé 09/12])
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

        // For Calamity, the spectator is not in a boss fight (adrenaline, respawn time, defense floor)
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
