using System;
using System.Linq;
using CalamityMod.Systems.Collections;
using CalamityMod.TileEntities;
using CalamityMod.UI.DraedonSummoning;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.World
{
    /// <summary>
    /// Wiki: Reclaimed Flah.txt — a Desolate Flah placed in the schematic slot of a complete Codebreaker (with its Auric Quantum
    /// Cooling Cell) is decoded into 3 Reclaimed Flah for 5000 Draedon Power Cells.
    /// </summary>
    public class CodebreakerFlah : ModSystem
    {
        // Negative on purpose: Calamity's UI looks positive ids up without checking, which would crash if this mod was removed
        private const int FlahId = -7411;
        private const int CellCost = 5000, Amount = 3;

        // Not WikiRecipes.ResolveItem: its names are only known once the recipes are added
        private static int Desolate => ModContent.ItemType<Content.Items.Materials.DesolateFlah>();
        private static int Reclaimed => ModContent.TryFind("CalamityFandom/ReclaimedFlah", out ModItem item) ? item.Type : 0;

        private static bool Complete(TECodebreaker machine) => machine.ContainsDecryptionComputer && machine.ContainsSensorArray
            && machine.ContainsAdvancedDisplay && machine.ContainsVoltageRegulationSystem && machine.ContainsCoolingCell;

        private delegate void orig_Learn(TECodebreaker self, out bool anythingChanged);

        private static void Learn(orig_Learn orig, TECodebreaker self, out bool anythingChanged)
        {
            if (self.HeldSchematicID != FlahId)
            {
                orig(self, out anythingChanged);
                return;
            }
            anythingChanged = false;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return; // the server gives the items and empties the slot
            self.HeldSchematicID = 0;
            int index = Item.NewItem(new Terraria.DataStructures.EntitySource_TileEntity(self), self.Center, Reclaimed, Amount);
            if (Main.netMode == NetmodeID.Server && index < Main.maxItems)
                NetMessage.SendData(MessageID.SyncItem, number: index);
        }

        public override void Load()
        {
            Type machine = typeof(TECodebreaker);
            MonoModHooks.Add(machine.GetProperty(nameof(TECodebreaker.DecryptionCellCost)).GetMethod,
                (Func<Func<TECodebreaker, int>, TECodebreaker, int>)((orig, self) => self.HeldSchematicID == FlahId ? CellCost : orig(self)));
            MonoModHooks.Add(machine.GetProperty(nameof(TECodebreaker.CanDecryptHeldSchematic)).GetMethod,
                (Func<Func<TECodebreaker, bool>, TECodebreaker, bool>)((orig, self) => self.HeldSchematicID == FlahId ? Complete(self) : orig(self)));
            MonoModHooks.Add(machine.GetProperty(nameof(TECodebreaker.UnderlyingSchematicText)).GetMethod,
                (Func<Func<TECodebreaker, string>, TECodebreaker, string>)((orig, self) =>
                    self.HeldSchematicID == FlahId ? Language.GetTextValue("Mods.CalamityFandom.Codebreaker.DecodedFlah") : orig(self)));
            MonoModHooks.Add(machine.GetMethod(nameof(TECodebreaker.LearnFromHeldSchematic)), Learn);
            if (!Main.dedServ)
                MonoModHooks.Add(typeof(CodebreakerUI).GetMethod(nameof(CodebreakerUI.HandleSchematicSlotInteractions)),
                    (Action<Action<TECodebreaker, Vector2, Vector2>, TECodebreaker, Vector2, Vector2>)SchematicSlot);
            Debug.SelfTest.ExtraChecks.Add(Check);
        }

        public override void PostSetupContent()
        {
            if (Reclaimed > 0)
                EncryptedSchematicIDRelationshipDict.Dict[FlahId] = Desolate;
        }

        /// <summary>Calamity only draws its own schematics, and takes the whole stack: draw the Flah, and put one at a time.</summary>
        private static void SchematicSlot(Action<TECodebreaker, Vector2, Vector2> orig, TECodebreaker machine, Vector2 center, Vector2 area)
        {
            if (machine.HeldSchematicID == FlahId)
            {
                Main.instance.LoadItem(Desolate);
                var icon = TextureAssets.Item[Desolate].Value;
                Rectangle frame = Main.itemAnimations[Desolate]?.GetFrame(icon) ?? icon.Frame();
                Main.spriteBatch.Draw(icon, center, frame, Color.White, 0f, frame.Size() * 0.5f, CodebreakerUI.GeneralScale, 0, 0f);
            }
            Item held = Main.mouseItem;
            if (held.type != Desolate || held.stack <= 1)
            {
                orig(machine, center, area);
                return;
            }
            if (machine.HeldSchematicID != 0 || machine.DecryptionCountdown > 0 || !Main.mouseLeft || !Main.mouseLeftRelease
                || !CodebreakerUI.MouseScreenArea.Intersects(Utils.CenteredRectangle(center, area)))
                return;
            machine.HeldSchematicID = FlahId;
            held.stack--;
            machine.SyncContainedStuff();
            SoundEngine.PlaySound(SoundID.Grab);
        }

        private static void Check(Debug.SelfTest test)
        {
            test.Expect(EncryptedSchematicIDRelationshipDict.TryGetKey(Desolate, out int id) && id == FlahId, "Codebreaker: Desolate Flah accepted in the schematic slot");
            var machine = new TECodebreaker { HeldSchematicID = FlahId, InputtedCellCount = 6000 };
            test.Expect(!machine.CanDecryptHeldSchematic, "Codebreaker: Desolate Flah refused by an incomplete machine");
            machine.ContainsDecryptionComputer = machine.ContainsSensorArray = machine.ContainsAdvancedDisplay = true;
            machine.ContainsVoltageRegulationSystem = machine.ContainsCoolingCell = true;
            machine.InitialCellCountBeforeDecrypting = machine.InputtedCellCount;
            machine.DecryptionCountdown = machine.DecryptionTotalTime;
            bool accepted = machine.CanDecryptHeldSchematic && machine.DecryptionCellCost == CellCost;
            for (int i = 0; i < 2000 && machine.DecryptionCountdown > 0; i++)
                machine.UpdateTime();
            Item given = Main.item.FirstOrDefault(i => i.active && i.type == Reclaimed);
            test.Expect(accepted && machine.InputtedCellCount == 1000 && machine.HeldSchematicID == 0 && given?.stack == Amount,
                $"Codebreaker: Desolate Flah + 5000 cells = 3 Reclaimed Flah (cells left {machine.InputtedCellCount}, given {given?.stack ?? 0})");
            given?.TurnToAir();
        }
    }
}
