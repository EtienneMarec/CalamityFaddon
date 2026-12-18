using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityMod;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

// Batch of 01/12 (12): the wiki's historical tools: Armageddon, Iron Heart, Daylight, Moonlight, Defiled Feather, Charger Test
// Item (wiki recipes when there are any).

namespace CalamityFandom.Content.Items.Tools.Lot1201
{
    /// <summary>World states (Armageddon, Iron Heart) and time change, sent to the server by packet.</summary>
    public class ToolsSystem1201 : ModSystem
    {
        public static bool Armageddon, IronHeart;
        public static HashSet<int> BeatenWithArmageddon = new();

        public override void ClearWorld()
        {
            Armageddon = IronHeart = false;
            BeatenWithArmageddon.Clear();
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["armageddon"] = Armageddon;
            tag["ironHeart"] = IronHeart;
            tag["armageddonBeaten"] = BeatenWithArmageddon.ToList();
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Armageddon = tag.GetBool("armageddon");
            IronHeart = tag.GetBool("ironHeart");
            BeatenWithArmageddon = new HashSet<int>(tag.GetList<int>("armageddonBeaten"));
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Armageddon);
            writer.Write(IronHeart);
        }

        public override void NetReceive(BinaryReader reader)
        {
            Armageddon = reader.ReadBoolean();
            IronHeart = reader.ReadBoolean();
        }

        private static void Send(CalamityFandom.ExtraPacket kind, Action<BinaryWriter> write)
        {
            var packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
            packet.Write((byte)kind);
            write(packet);
            packet.Send();
        }

        public static void RequestDay(bool day)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                Send(CalamityFandom.ExtraPacket.SetTime, w => w.Write(day));
            else
                SetDay(day);
        }

        public static void SetDay(bool day)
        {
            Main.dayTime = day;
            Main.time = 0;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        /// <summary>which: 0 Armageddon, 1 Iron Heart.</summary>
        public static void RequestToggle(byte which)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                Send(CalamityFandom.ExtraPacket.WorldToggle, w => w.Write(which));
            else
                Toggle(which);
        }

        public static void Toggle(byte which)
        {
            bool on;
            if (which == 0)
                on = Armageddon = !Armageddon;
            else
                on = IronHeart = !IronHeart;
            string key = "Mods.CalamityFandom.WorldToggles." + (which == 0 ? "Armageddon" : "IronHeart") + (on ? "On" : "Off");
            if (Main.netMode == NetmodeID.Server)
            {
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), Color.OrangeRed);
                NetMessage.SendData(MessageID.WorldData);
            }
            else
                Main.NewText(Language.GetTextValue(key), Color.OrangeRed);
        }

        private static bool AnyBoss() => Main.npc.Any(n => n.active && n.boss);

        public static bool CanChangeTime => !AnyBoss();
    }

    /// <summary>Simple tool that is used (no combat effect).</summary>
    public abstract class ToggleTool : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.useTime = Item.useAnimation = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item119;
            Item.value = 0;
        }
    }

    /// <summary>
    /// Wiki: Armageddon.txt (historical content) — toggles Armageddon: any hit taken while a boss is alive
    /// kills; a boss defeated for the first time in this mode drops 5 more treasure bags (even outside Expert); right-click:
    /// toggles dodges (independent of Armageddon). [choix] Armageddon applies to everyone (as in
    /// Calamity); dodges are per player.
    /// </summary>
    public class Armageddon : ToggleTool
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 30;
            Item.height = 36;
            Item.rare = ItemRarityID.Purple;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            if (player.altFunctionUse == 2)
            {
                var tp = player.GetModPlayer<ToolsPlayer1201>();
                tp.NoDodges = !tp.NoDodges;
                Main.NewText(Language.GetTextValue("Mods.CalamityFandom.WorldToggles.Dodges" + (tp.NoDodges ? "Off" : "On")), Color.OrangeRed);
            }
            else
                ToolsSystem1201.RequestToggle(0);
            return true;
        }
    }

    /// <summary>
    /// Wiki: Iron Heart.txt (historical content) — in Expert: no natural regeneration above 0, no healing
    /// potions, and each direct hit deals at least 40 + 10% of max life. Turned off by using it again.
    /// </summary>
    public class IronHeart : ToggleTool
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 40;
            Item.height = 42;
            Item.rare = ItemRarityID.Expert;
        }

        public override bool CanUseItem(Player player) => Main.expertMode;

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                ToolsSystem1201.RequestToggle(1);
            return true;
        }
    }

    /// <summary>Wiki: Daylight.txt (historical content) — at night, switches to day; not during a boss.</summary>
    public class Daylight : ToggleTool
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 26;
            Item.height = 50;
            Item.useTime = Item.useAnimation = 20;
            Item.rare = ItemRarityID.Pink;
        }

        public override bool CanUseItem(Player player) => !Main.dayTime && ToolsSystem1201.CanChangeTime;

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                ToolsSystem1201.RequestDay(true);
            return true;
        }
    }

    /// <summary>Wiki: Moonlight.txt (historical content) — by day, switches to night; not during a boss.</summary>
    public class Moonlight : ToggleTool
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 38;
            Item.height = 28;
            Item.useTime = Item.useAnimation = 20;
            Item.rare = ItemRarityID.Pink;
        }

        public override bool CanUseItem(Player player) => Main.dayTime && ToolsSystem1201.CanChangeTime;

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                ToolsSystem1201.RequestDay(false);
            return true;
        }
    }

    /// <summary>Wiki: Defiled Feather.txt (historical content) — favorited in the inventory, wings no longer work.</summary>
    public class DefiledFeather : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(6, 8));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 43;
            Item.height = 48;
            Item.rare = ItemRarityID.Green;
            Item.value = 0;
        }

        public override void UpdateInventory(Player player)
        {
            if (Item.favorited)
                player.GetModPlayer<ToolsPlayer1201>().Wingless = true;
        }
    }

    /// <summary>Wiki: Charger Test Item.txt (historical content, test item) — fills the charge of the Draedon's Arsenal weapons in the inventory.</summary>
    public class ChargerTestItem : ToggleTool
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 42;
            Item.height = 26;
            Item.useTime = Item.useAnimation = 20;
            Item.rare = ItemRarityID.Quest;
        }

        public override bool? UseItem(Player player)
        {
            foreach (Item i in player.inventory)
            {
                if (i.IsAir)
                    continue;
                var g = i.Calamity();
                if (g.UsesCharge)
                    g.Charge = g.MaxCharge;
            }
            return true;
        }
    }

    public class ToolsPlayer1201 : ModPlayer
    {
        public bool NoDodges, Wingless;

        public override void ResetEffects() => Wingless = false;

        public override void SaveData(TagCompound tag) => tag["noDodges"] = NoDodges;
        public override void LoadData(TagCompound tag) => NoDodges = tag.GetBool("noDodges");

        public override void PostUpdateEquips()
        {
            if (NoDodges)
                Player.Calamity().disableAllDodges = true;
            if (Wingless)
            {
                Player.wingTimeMax = 0;
                Player.wingTime = 0;
            }
        }

        public override void PostUpdateMiscEffects()
        {
            // Iron Heart: no more natural regeneration above 0
            if (ToolsSystem1201.IronHeart && Main.expertMode && Player.lifeRegen > 0)
                Player.lifeRegen = 0;
        }

        public override bool CanUseItem(Item item) => !(ToolsSystem1201.IronHeart && Main.expertMode && item.healLife > 0 && item.potion);

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            // Armageddon: a hit during a boss kills
            if (ToolsSystem1201.Armageddon && Main.npc.Any(n => n.active && n.boss))
                modifiers.FinalDamage += 1e7f;
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            // Iron Heart: at least 40 + 10% of max life per direct hit
            if (!ToolsSystem1201.IronHeart || !Main.expertMode || Player.dead)
                return;
            int floor = 40 + Player.statLifeMax2 / 10;
            if (info.Damage < floor)
            {
                Player.statLife -= floor - info.Damage;
                if (Player.statLife <= 0 && Player.whoAmI == Main.myPlayer)
                    Player.KillMe(PlayerDeathReason.ByOther(1), floor, 0);
            }
        }
    }

    /// <summary>Armageddon: 5 more treasure bags for a boss defeated for the first time in this mode.</summary>
    public class ArmageddonLoot : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            if (!ToolsSystem1201.Armageddon || !npc.boss || Main.netMode == NetmodeID.MultiplayerClient || !ToolsSystem1201.BeatenWithArmageddon.Add(npc.type))
                return;
            int bag = FindBag(Main.ItemDropsDB.GetRulesForNPCID(npc.type, false));
            if (bag > 0)
                for (int i = 0; i < 5; i++)
                    Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, bag);
        }

        private static int FindBag(IEnumerable<IItemDropRule> rules)
        {
            foreach (var rule in rules)
            {
                var list = new List<DropRateInfo>();
                rule.ReportDroprates(list, new DropRateInfoChainFeed(1f));
                foreach (var info in list)
                    if (ItemID.Sets.BossBag[info.itemId])
                        return info.itemId;
            }
            return 0;
        }
    }
}
