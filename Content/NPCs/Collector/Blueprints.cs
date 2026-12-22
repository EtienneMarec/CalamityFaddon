using System.Linq;
using CalamityFandom.Content.Items.Weapons.Melee;
using CalamityFandom.Content.Items.Weapons.Summon;
using CalamityMod;
using CalamityMod.NPCs.ProfanedGuardians;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace CalamityFandom.Content.NPCs.Collector
{
    /// <summary>
    /// Wiki: Blueprint.txt — brought to the Collector to unlock one of his items. Where each one comes from is written on the page
    /// of its item (BlueprintDrops). Pictures: ours, provisional (docs/SPRITES.md).
    /// </summary>
    public abstract class Blueprint : ModItem
    {
        /// <summary>Place in CollectorSystem.Stock.</summary>
        public abstract int Index { get; }

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 34;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Quest;
        }
    }

    // Names: "Blueprint (Swift Sword)"
    public class SwiftSwordBlueprint : Blueprint { public override int Index => 0; }
    public class WrenchingWhipBlueprint : Blueprint { public override int Index => 1; }
    public class HandHookBlueprint : Blueprint { public override int Index => 2; }
    public class WreckingBallBlueprint : Blueprint { public override int Index => 3; }
    public class EmergencyDoorBlueprint : Blueprint { public override int Index => 4; }
    public class FlintBlueprint : Blueprint { public override int Index => 5; }

    /// <summary>"Once this is done the respective blueprint will stop being able to drop." Rates: [choix] (the pages say "rarely").</summary>
    public class BlueprintDrops : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            if (npc.friendly || npc.SpawnedFromStatue)
                return;
            Player killer = npc.lastInteraction is >= 0 and < Main.maxPlayers ? Main.player[npc.lastInteraction] : null;

            // "killing Puff enemies with an Aspect of the End": the only enemy with this name is the Chaotic Puffer
            if (!CollectorSystem.Unlocked[0] && npc.ModNPC?.Name.Contains("Puff") == true && killer?.HeldItem.type == ModContent.ItemType<AspectoftheEnd>() && Main.rand.NextBool(10))
                Drop<SwiftSwordBlueprint>(npc);
            // "worm AI enemies after Ravager has been defeated": the head only
            if (!CollectorSystem.Unlocked[1] && !npc.boss && npc.aiStyle == NPCAIStyleID.Worm && (npc.realLife < 0 || npc.realLife == npc.whoAmI)
                && DownedBossSystem.downedRavager && Main.rand.NextBool(50))
                Drop<WrenchingWhipBlueprint>(npc);
            // The page of the Hand Hook gives no source: Hardmode enemies of the Dungeon, where the Collector comes from
            if (!CollectorSystem.Unlocked[2] && Main.hardMode && !npc.boss && npc.value > 0f && killer?.ZoneDungeon == true && Main.rand.NextBool(100))
                Drop<HandHookBlueprint>(npc);
            // "the Guardian Defender if it is the last Profaned Guardian alive"
            if (!CollectorSystem.Unlocked[3] && npc.type == ModContent.NPCType<ProfanedGuardianDefender>()
                && !NPC.AnyNPCs(ModContent.NPCType<ProfanedGuardianCommander>()) && !NPC.AnyNPCs(ModContent.NPCType<ProfanedGuardianHealer>()))
                Drop<WreckingBallBlueprint>(npc);
        }

        private static void Drop<T>(NPC npc) where T : Blueprint =>
            Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ModContent.ItemType<T>());
    }

    /// <summary>Flint.txt: "obtained rarely by putting Silt Blocks through an Extractinator" ([choix] 1 in 200).</summary>
    public class FlintBlueprintExtractinator : GlobalItem
    {
        public override void ExtractinatorUse(int extractType, int extractinatorBlockType, ref int resultType, ref int resultStack)
        {
            if (extractType != ItemID.Sets.ExtractinatorMode[ItemID.SiltBlock] || CollectorSystem.Unlocked[5] || !Main.rand.NextBool(200)
                || Main.LocalPlayer.inventory.Any(i => i.type == ModContent.ItemType<FlintBlueprint>()))
                return;
            resultType = ModContent.ItemType<FlintBlueprint>();
            resultStack = 1;
        }
    }

    /// <summary>Wiki: Emergency Door.txt — a door, sold by the Collector.</summary>
    public class EmergencyDoor : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<EmergencyDoorClosed>());
            Item.width = Item.height = 48;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Orange;
            Item.value = 0;
        }
    }

    public class EmergencyDoorClosed : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.OpenDoorID[Type] = ModContent.TileType<EmergencyDoorOpen>();
            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
            AdjTiles = new int[] { TileID.ClosedDoor };
            DustType = DustID.PinkTorch;
            AddMapEntry(new Color(200, 30, 150), Terraria.Localization.Language.GetText("MapObject.Door"));
            TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.ClosedDoor, 0));
            TileObjectData.addTile(Type);
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void MouseOver(int i, int j) => EmergencyDoorOpen.Hover();
    }

    public class EmergencyDoorOpen : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileLavaDeath[Type] = true;
            Main.tileNoSunLight[Type] = true;
            TileID.Sets.HousingWalls[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.CloseDoorID[Type] = ModContent.TileType<EmergencyDoorClosed>();
            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
            AdjTiles = new int[] { TileID.OpenDoor };
            DustType = DustID.PinkTorch;
            RegisterItemDrop(ModContent.ItemType<EmergencyDoor>(), 0);
            AddMapEntry(new Color(200, 30, 150), Terraria.Localization.Language.GetText("MapObject.Door"));
            TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.OpenDoor, 0));
            TileObjectData.addTile(Type);
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void MouseOver(int i, int j) => Hover();

        internal static void Hover()
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<EmergencyDoor>();
        }
    }
}
