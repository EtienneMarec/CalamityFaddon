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
            // Objets générés depuis les données du wiki (pas de classe C# par objet)
            WikiMaterial.LoadAll(this);
            Content.Tiles.Furniture.CTotAFurniture.LoadAll(this);
            Content.Subworlds.Caelus.QCSTTPart.LoadAll(this);
            Content.Subworlds.Caelus.CaelusMaterialTile.LoadAll(this);
            WikiWings.LoadAll(this);
            WikiTrophyItem.LoadAll(this);
            Content.Items.WikiBannerItem.LoadAll(this);
            Content.NPCs.WikiEnemy.LoadAll(this);
            // Objets de debug pour les tests en jeu (docs/TESTS.md)
            TestSword.LoadAll(this);
        }

        /// <summary>Paquets hors Taming (numéros hauts pour ne pas croiser ceux du Taming).</summary>
        public enum ExtraPacket : byte { WulfrumSignal = 200, SlimeRain = 201, WikiBoosters = 202, ExcavatorSummon = 203, HoneyCell = 204, GenesisSoul = 205, SnowmanBeaten = 206, SetTime = 207, WorldToggle = 208, GreedyChest = 209, GoozmarieTransform = 210, GuardianFromPet = 211, LaRugaTransform = 212, CrabulonMeat = 213, Spectator = 214, SetClock = 215, MechanicalHordeStart = 216, SanguineHealth = 217 }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            long start = reader.BaseStream.Position;
            byte kind = reader.ReadByte();
            if (kind == (byte)ExtraPacket.SanguineHealth)
            {
                Common.Shimmer.SanguinePlayer.Receive(reader, whoAmI);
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
                // Tar Gar ouvert par un client
                if (Terraria.Main.netMode == Terraria.ID.NetmodeID.Server && !Terraria.Main.slimeRain)
                {
                    // Retenue pour Goozma (pluie lancée par un Tar Gar)
                    Content.NPCs.Goozma.GoozmaSystem.StartTarGarRain();
                }
                return;
            }
            reader.BaseStream.Position = start;
            TamingSystem.HandlePacket(reader, whoAmI);
        }
    }
}
