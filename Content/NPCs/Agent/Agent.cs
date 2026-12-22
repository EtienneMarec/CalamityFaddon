using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.TileEntities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.Agent
{
    /// <summary>
    /// Wiki: Agent.txt — merchant who comes one night near The Codebreaker (with the Long Ranged Sensor Array): 5%
    /// chance each night at 8 PM (10% during a Blood Moon, none during another event), leaves at 2 AM. He is
    /// not a town NPC. "Receive Items": the best harpoon of the progression and another item from the list.
    /// [choix] Once per visit and per player; defends himself with a javelin (damage based on the current harpoon); still
    /// image from the wiki (no animation).
    /// </summary>
    public class Agent : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;
            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.SpawnsWithCustomName[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.townNPC = false;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 600;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Guide;
        }

        public override bool CanChat() => true;

        public override List<string> SetNPCNameList() => new()
        {
            "Lincoln", "Garfield", "McKinley", "Kennedy", "Mueller", "Scully", "Mulder", "Hoover", "Schrader", "Fitzgerald", "Snowden", "Comey",
        };

        private static string Line(string key) => Language.GetTextValue("Mods.CalamityFandom.NPCs.Agent.Dialogue." + key);

        public override string GetChat()
        {
            if (!AgentSystem.CodebreakerReady())
                return Line("NoCodebreaker");
            var chat = new WeightedRandom<string>();
            for (int i = 0; i < 8; i++)
                chat.Add(Line("Any" + i));
            if (Main.bloodMoon)
                for (int i = 0; i < 2; i++)
                    chat.Add(Line("BloodMoon" + i), 3.0);
            if (Main.IsItStorming)
                for (int i = 0; i < 2; i++)
                    chat.Add(Line("Storm" + i), 3.0);
            else if (Main.raining)
                for (int i = 0; i < 2; i++)
                    chat.Add(Line("Rain" + i), 3.0);
            return chat;
        }

        public override void SetChatButtons(ref string button, ref string button2) => button = Language.GetTextValue("Mods.CalamityFandom.NPCs.Agent.Receive");

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (!firstButton)
                return;
            var p = Main.LocalPlayer.GetModPlayer<AgentPlayer>();
            if (p.LastVisit == AgentSystem.Visit)
            {
                Main.npcChatText = Line("Already");
                return;
            }
            p.LastVisit = AgentSystem.Visit;
            foreach (int type in Gifts(Main.LocalPlayer))
                Main.LocalPlayer.QuickSpawnItem(NPC.GetSource_GiftOrReward(), type);
            Main.npcChatText = Line("Given" + Main.rand.Next(2));
        }

        /// <summary>The best possible harpoon, then another random item from the list (if there is one).</summary>
        public static List<int> Gifts(Player player)
        {
            var gifts = new List<int>();
            string harpoon = DownedBossSystem.downedExoMechs ? "Twenty-Twloon" : DownedBossSystem.downedDoG ? "Twentloon"
                : DownedBossSystem.downedCalamitasClone ? "Triploon" : NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3 ? "Dualpoon" : "Harpoon";
            int h = harpoon == "Harpoon" ? ItemID.Harpoon : WikiRecipes.ResolveItem(harpoon);
            if (h > 0)
                gifts.Add(h);
            var others = new List<string>();
            if (NPC.downedMechBossAny && !NPC.downedPlantBoss)
                others.Add("Portabulb");
            int remote = WikiRecipes.ResolveItem("Draedon's Remote");
            if (remote > 0 && player.HasItem(remote))
                others.Add("Ocram's Razor");
            if (NPC.downedGolemBoss && !player.inventory.Any(i => !i.IsAir && i.pick > 210))
                others.Add("Picksaw");
            if (DownedBossSystem.downedPlaguebringer && !NPC.downedAncientCultist)
                others.Add("Eidolon Tablet");
            if (others.Count > 0)
            {
                string pick = others[Main.rand.Next(others.Count)];
                int type = pick == "Picksaw" ? ItemID.Picksaw : WikiRecipes.ResolveItem(pick);
                if (type > 0)
                    gifts.Add(type);
            }
            return gifts;
        }

        public override void AI()
        {
            // Leaves at 2 AM (or at daybreak)
            if (Main.netMode != NetmodeID.MultiplayerClient && (Main.dayTime || Main.time >= AgentSystem.LeaveTime))
            {
                NPC.active = false;
                NPC.netSkip = -1;
                NPC.life = 0;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                return;
            }
            // Defends himself: javelin at the nearby enemy every 1.5 s
            if (Main.netMode == NetmodeID.MultiplayerClient || ++NPC.localAI[3] < 90)
                return;
            NPC target = null;
            foreach (NPC n in Main.ActiveNPCs)
                if (!n.friendly && n.CanBeChasedBy() && n.Distance(NPC.Center) < 25 * 16f && (target == null || n.Distance(NPC.Center) < target.Distance(NPC.Center)))
                    target = n;
            if (target == null)
                return;
            NPC.localAI[3] = 0f;
            int damage = DownedBossSystem.downedExoMechs ? 150 : NPC.downedMoonlord ? 80 : 30;
            int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(target.Center) * 14f, ProjectileID.JavelinFriendly, damage, 3f, Main.myPlayer);
            if (Main.projectile.IndexInRange(p))
                Main.projectile[p].npcProj = true;
            NPC.direction = NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
        }
    }

    public class AgentPlayer : ModPlayer
    {
        public int LastVisit = -1;

        public override void SaveData(TagCompound tag) => tag["agentVisit"] = LastVisit;
        public override void LoadData(TagCompound tag) => LastVisit = tag.ContainsKey("agentVisit") ? tag.GetInt("agentVisit") : -1;
    }

    public class AgentSystem : ModSystem
    {
        /// <summary>8 PM = 30 min after nightfall (7:30 PM); 2 AM = 6 h 30 after.</summary>
        public const double ArriveTime = 30 * 60, LeaveTime = 6.5 * 3600;
        public static int Visit;
        private static bool rolledTonight;

        public override void ClearWorld()
        {
            Visit = 0;
            rolledTonight = false;
        }

        public override void SaveWorldData(TagCompound tag) => tag["agentVisit"] = Visit;
        public override void LoadWorldData(TagCompound tag) => Visit = tag.GetInt("agentVisit");

        /// <summary>A Codebreaker with the Long Ranged Sensor Array exists in the world.</summary>
        public static bool CodebreakerReady() => TileEntity.ByID.Values.OfType<TECodebreaker>().Any(c => c.ContainsSensorArray);

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            if (Main.dayTime)
            {
                rolledTonight = false;
                return;
            }
            if (rolledTonight || Main.time < ArriveTime)
                return;
            rolledTonight = true;
            bool otherEvent = Main.invasionType != 0 || Main.pumpkinMoon || Main.snowMoon || Main.eclipse;
            if (otherEvent || NPC.AnyNPCs(ModContent.NPCType<Agent>()))
                return;
            var codebreaker = TileEntity.ByID.Values.OfType<TECodebreaker>().FirstOrDefault(c => c.ContainsSensorArray);
            if (codebreaker == null || !Main.rand.NextBool(Main.bloodMoon ? 10 : 20))
                return;
            Visit++;
            Vector2 at = codebreaker.Position.ToWorldCoordinates() + new Vector2(64f, 0f);
            int n = NPC.NewNPC(new EntitySource_SpawnNPC(), (int)at.X, (int)at.Y, ModContent.NPCType<Agent>());
            if (n < Main.maxNPCs && Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: n);
            if (Main.netMode == NetmodeID.Server)
                Terraria.Chat.ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.NPCs.Agent.Arrived"), new Color(120, 120, 160));
            else
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.NPCs.Agent.Arrived"), 120, 120, 160);
        }
    }
}
