using System;
using System.Collections.Generic;
using System.IO;
using CalamityFandom.Content.NPCs.UnstableCalamity;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Misc
{
    /// <summary>
    /// Wiki : Calamitous Certificate.txt — butin de The Calamity : clic droit dans l'inventaire, l'image complète du
    /// certificat (galerie de la page) est envoyée dans le dossier Documents ; déjà là : « You were already mailed a
    /// certificate ». Infobulle au nom du joueur. Bleu, sans valeur.
    /// [choix] Fichier « Calamitous Certificate.png » ; message de réussite écrit ici ; l'objet n'est pas consommé.
    /// </summary>
    public class CalamitousCertificate : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 22;
            Item.rare = ItemRarityID.Blue;
            Item.value = 0;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            foreach (TooltipLine line in tooltips)
                if (line.Mod == "Terraria" && line.Name.StartsWith("Tooltip"))
                    line.Text = line.Text.Replace("{0}", Main.LocalPlayer.name);
        }

        public override bool CanRightClick() => true;

        public override bool ConsumeItem(Player player) => false;

        public override void RightClick(Player player)
        {
            if (player.whoAmI != Main.myPlayer || Main.dedServ)
                return;
            string key = "Mods.CalamityFandom.Items.CalamitousCertificate.";
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Calamitous Certificate.png");
                if (File.Exists(path))
                {
                    Main.NewText(Language.GetTextValue(key + "Already"), new Color(255, 40, 40));
                    return;
                }
                Texture2D full = ModContent.Request<Texture2D>("CalamityFandom/Content/Items/Misc/CalamitousCertificateFull", AssetRequestMode.ImmediateLoad).Value;
                using (FileStream stream = File.Create(path))
                    full.SaveAsPng(stream, full.Width, full.Height);
                Main.NewText(Language.GetTextValue(key + "Mailed"), new Color(255, 40, 40));
                SoundEngine.PlaySound(SoundID.Item4, player.Center);
            }
            catch (Exception e)
            {
                Mod.Logger.Warn("Calamitous Certificate : " + e.Message);
            }
        }
    }

    /// <summary>
    /// Wiki : Calamitous Certificate EX.txt — butin de l'Unstable Calamity : « Use to summon The Unstable Calamity ». Rouge
    /// (10), vendu 1 cuivre. Pas d'image envoyée (Trivia).
    /// [choix] Non consommé (objet unique du boss, comme l'Awakening) ; inutilisable pendant un combat contre une Calamity.
    /// </summary>
    public class CalamitousCertificateEX : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 20;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 22;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(copper: 1);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = Item.useAnimation = 30;
        }

        public override bool CanUseItem(Player player)
            => !NPC.AnyNPCs(ModContent.NPCType<UnstableCalamity>()) && !NPC.AnyNPCs(ModContent.NPCType<TheCalamity>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            int type = ModContent.NPCType<UnstableCalamity>();
            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }
}
