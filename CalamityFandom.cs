using System.IO;
using CalamityFandom.Common.Taming;
using CalamityFandom.Content.Debug;
using CalamityFandom.Content.Items;
using Terraria.ModLoader;

namespace CalamityFandom
{
    public class CalamityFandom : Mod
    {
        public override void Load()
        {
            // Items generated from the wiki data (no C# class per item)
            WikiMaterial.LoadAll(this);
            Content.Tiles.Furniture.CTotAFurniture.LoadAll(this);
            Content.Subworlds.Caelus.QCSTTPart.LoadAll(this);
            Content.Subworlds.Caelus.CaelusMaterialTile.LoadAll(this);
            WikiWings.LoadAll(this);
            WikiTrophyItem.LoadAll(this);
            Content.Items.WikiBannerItem.LoadAll(this);
            Content.NPCs.WikiEnemy.LoadAll(this);
            // Debug items for in-game tests (docs/TESTS.md)
            TestSword.LoadAll(this);
        }

        /// <summary>Non-Taming packets (high numbers so they never collide with the Taming ones).</summary>
        public enum ExtraPacket : byte { WulfrumSignal = 200, SlimeRain = 201, WikiBoosters = 202, ExcavatorSummon = 203, HoneyCell = 204, GenesisSoul = 205, SnowmanBeaten = 206, SetTime = 207, WorldToggle = 208, GreedyChest = 209, GoozmarieTransform = 210, GuardianFromPet = 211, LaRugaTransform = 212, CrabulonMeat = 213, Spectator = 214, SetClock = 215, MechanicalHordeStart = 216, SanguineHealth = 217, BarocrawSwarm = 218, AstrageldonSummon = 219, CollectorBlueprint = 220, CarriesLight = 221, ServerSound = 222, SepulcherFlash = 223, Architectory = 224, LabTeleport = 225 }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            long start = reader.BaseStream.Position;
            byte kind = reader.ReadByte();
            if (kind == (byte)ExtraPacket.SanguineHealth)
            {
                Common.Shimmer.SanguinePlayer.Receive(reader, whoAmI);
                return;
            }
            if (kind == (byte)ExtraPacket.LabTeleport)
            {
                Content.Items.Tools.Lot1130.AurikiaMenu.Receive(reader, whoAmI);
                return;
            }
            if (kind == (byte)ExtraPacket.BarocrawSwarm)
            {
                if (Terraria.Main.netMode == Terraria.ID.NetmodeID.Server)
                    Content.NPCs.Olistene.LuminousAltarTile.SpawnBarocraws(Terraria.Main.player[whoAmI]);
                return;
            }
            if (kind == (byte)ExtraPacket.AstrageldonSummon)
            {
                bool secondPhase = reader.ReadBoolean();
                if (Terraria.Main.netMode == Terraria.ID.NetmodeID.Server)
                    Content.NPCs.AstrageldonSlime.AstrageldonSummon.Spawn(Terraria.Main.player[whoAmI], secondPhase);
                return;
            }
            if (kind == (byte)ExtraPacket.CollectorBlueprint)
            {
                Content.NPCs.Collector.CollectorSystem.Receive(reader);
                return;
            }
            if (kind == (byte)ExtraPacket.MechanicalHordeStart)
            {
                if (Terraria.Main.netMode == Terraria.ID.NetmodeID.Server && Common.Events.MechanicalHorde.CanStart(Terraria.Main.player[whoAmI]))
                    Common.Events.MechanicalHorde.Start(Terraria.Main.player[whoAmI]);
                return;
            }
            if (kind == (byte)ExtraPacket.SetTime)
            {
                Content.Items.Tools.Lot1201.ToolsSystem1201.SetDay(reader.ReadBoolean());
                return;
            }
            if (kind == (byte)ExtraPacket.WorldToggle)
            {
                Content.Items.Tools.Lot1201.ToolsSystem1201.Toggle(reader.ReadByte());
                return;
            }
            if (kind == (byte)ExtraPacket.GoozmarieTransform)
            {
                Content.NPCs.Goozmarie.GoozmarieSystem.Receive(reader);
                return;
            }
            if (kind == (byte)ExtraPacket.SetClock)
            {
                Content.Items.CalamityPlus.HeavensCrownSystem.Receive(reader, whoAmI);
                return;
            }
            if (kind == (byte)ExtraPacket.Spectator)
            {
                Content.Items.Taming.SpectatorPlayer.Receive(reader, whoAmI);
                return;
            }
            if (kind == (byte)ExtraPacket.SepulcherFlash)
            {
                Content.NPCs.SepulcherFlash.Receive();
                return;
            }
            if (kind == (byte)ExtraPacket.Architectory)
            {
                Content.Items.Accessories.Lot1222.ArchitectoryActions.Receive(reader, whoAmI);
                return;
            }
            if (kind == (byte)ExtraPacket.ServerSound)
            {
                ServerSound.Receive(reader);
                return;
            }
            if (kind == (byte)ExtraPacket.CarriesLight)
            {
                Content.NPCs.Secretary.CarriedLight.Receive(reader, whoAmI);
                return;
            }
            if (kind == (byte)ExtraPacket.CrabulonMeat)
            {
                Common.NPCs.CrabulonMeatSystem.Summon(whoAmI);
                return;
            }
            if (kind == (byte)ExtraPacket.LaRugaTransform)
            {
                Content.NPCs.LaRuga.LaRugaSystem.Receive(reader);
                return;
            }
            if (kind == (byte)ExtraPacket.GuardianFromPet)
            {
                Content.Legacy.NPCs.DevourerofGods.CosmicGuardianChibii.Receive(reader);
                return;
            }
            if (kind == (byte)ExtraPacket.GreedyChest)
            {
                Content.Items.Placeables.GreedyChestSystem.Receive(reader);
                return;
            }
            if (kind == (byte)ExtraPacket.SnowmanBeaten)
            {
                Content.NPCs.Snowman.SnowmanSystem.SetBeaten();
                return;
            }
            if (kind == (byte)ExtraPacket.GenesisSoul)
            {
                Common.Events.GenesisEvent.Sold(reader.ReadByte());
                return;
            }
            if (kind == (byte)ExtraPacket.HoneyCell)
            {
                Content.Items.Tools.HoneyCellSystem.Receive(reader);
                return;
            }
            if (kind == (byte)ExtraPacket.WulfrumSignal)
            {
                Content.Tiles.WulfrumSignal.Receive(reader);
                return;
            }
            if (kind == (byte)ExtraPacket.ExcavatorSummon)
            {
                Content.NPCs.WulfrumExcavator.ExcavatorSummon.Receive(reader);
                return;
            }
            if (kind == (byte)ExtraPacket.WikiBoosters)
            {
                Content.Items.PermanentBoosters.WikiBoosterPlayer.Receive(reader, whoAmI);
                return;
            }
            if (kind == (byte)ExtraPacket.SlimeRain)
            {
                // Tar Gar opened by a client
                if (Terraria.Main.netMode == Terraria.ID.NetmodeID.Server && !Terraria.Main.slimeRain)
                {
                    // Kept for Goozma (rain started by a Tar Gar)
                    Content.NPCs.Goozma.GoozmaSystem.StartTarGarRain();
                }
                return;
            }
            reader.BaseStream.Position = start;
            TamingSystem.HandlePacket(reader, whoAmI);
        }
    }
}
