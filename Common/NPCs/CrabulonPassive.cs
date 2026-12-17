using System.IO;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.NPCs.MushroomElemental;
using CalamityMod.Buffs.StatBuffs;
using CalamityMod.Items.Potions.Food;
using CalamityMod.NPCs.Crabulon;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki: Crabulon.txt (Behavior) — Full Fandom: on arrival, Crabulon is passive (motionless, no damage) and gives the
    /// Mushy buff to nearby players; it turns hostile as soon as it is hit. Left alone for 30 s, it drops 4 to 7
    /// Delicious Meat and burrows, without counting as defeated; only once per world (afterwards, it stays passive until the
    /// first hit). Calamity++: Calamity's Crabulon. Choices: docs/decisions.md, "Crabulon : apparition et phase passive".
    /// </summary>
    public class CrabulonPassive : GlobalNPC
    {
        public const int LeaveAfter = 30 * 60;
        public const float MushyRange = 40 * 16f;

        public bool Passive;
        public int Timer;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<Crabulon>();

        /// <summary>Is a passive Crabulon there (Taming: "while Crabulon is passive right after spawning")?</summary>
        public static bool AnyPassive()
        {
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == ModContent.NPCType<Crabulon>() && n.GetGlobalNPC<CrabulonPassive>().Passive)
                    return true;
            return false;
        }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (!FandomMode.IsFull || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Passive = true;
            Timer = 0;
            npc.netUpdate = true;
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(Passive);
            binaryWriter.Write(Timer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Passive = bitReader.ReadBit();
            Timer = binaryReader.ReadInt32();
        }

        public override bool PreAI(NPC npc)
        {
            // Intoxicated Crabulon (meat route): "skips the passive phase"
            if (Passive && npc.GetGlobalNPC<CrabulonIntoxicated>().Intoxicated)
                Passive = false;
            if (!Passive)
                return true;
            bool server = Main.netMode != NetmodeID.MultiplayerClient;
            // Hit: hostile for the rest of the fight
            if (server && (npc.justHit || npc.life < npc.lifeMax))
            {
                Passive = false;
                npc.netUpdate = true;
                return true;
            }
            Timer++;
            npc.TargetClosest(false);
            npc.velocity.X *= 0.8f;
            npc.timeLeft = 1800;
            // Mushy: +5 defense, +1 HP/s to nearby players (applied by each client to its player)
            if (Main.netMode != NetmodeID.Server && !Main.LocalPlayer.dead && Main.LocalPlayer.Distance(npc.Center) < MushyRange)
                Main.LocalPlayer.AddBuff(ModContent.BuffType<Mushy>(), 2);
            if (CrabulonSpawnSystem.CrabulonLeft)
                return false;
            // Last second: it burrows (dust), then leaves, leaving the meat behind
            if (Timer > LeaveAfter - 60 && !Main.dedServ)
                for (int k = 0; k < 4; k++)
                    Dust.NewDust(npc.BottomLeft - new Vector2(0f, 12f), npc.width, 12, DustID.Dirt, Main.rand.NextFloat(-3f, 3f), -3f);
            if (server && Timer >= LeaveAfter)
                Leave(npc);
            return false;
        }

        private void Leave(NPC npc)
        {
            int meat = Main.rand.Next(4, 8);
            int item = Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ModContent.ItemType<DeliciousMeat>(), meat);
            if (Main.netMode == NetmodeID.Server && item < Main.maxItems)
                NetMessage.SendData(MessageID.SyncItem, number: item, number2: 1f);
            CrabulonMeatSystem.Say("QuoteLeft", new Color(120, 160, 255));
            CrabulonSpawnSystem.CrabulonLeft = true;
            npc.active = false;
            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
                NetMessage.SendData(MessageID.WorldData);
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.CrabulonPassive.Left"), new Color(120, 160, 255));
            }
            else
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.CrabulonPassive.Left"), new Color(120, 160, 255));
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !Passive;
    }

    /// <summary>Full Fandom: Mushy gives +5 defense (Mushy page; Calamity: +3), and the page's tooltip.</summary>
    public class MushyFandom : GlobalBuff
    {
        public override void Update(int type, Player player, ref int buffIndex)
        {
            if (type == ModContent.BuffType<Mushy>() && FandomMode.IsFull)
                player.statDefense += 5 - Mushy.DefenseBoost;
        }

        public override void ModifyBuffText(int type, ref string buffName, ref string tip, ref int rare)
        {
            if (type == ModContent.BuffType<Mushy>() && FandomMode.IsFull)
                tip = Language.GetTextValue("Mods.CalamityFandom.CrabulonPassive.Mushy");
        }
    }
}
