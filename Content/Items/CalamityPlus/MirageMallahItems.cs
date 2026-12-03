using CalamityFandom.Common.Modes;
using CalamityFandom.Content.NPCs.MirageMallah;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.CalamityPlus
{
    /// <summary>
    /// Wiki : Canopic Jar.txt — page écrite pour le mod (citée par la page Mirage Mallah, sans page sur le Fandom) :
    /// Calamity++ seulement. Appelle Mirage Mallah dans le désert (surface ou souterrain), à toute heure ; pas consommé.
    /// [choix] Recette (Clay Pot, 10 Forbidden Fragments, 5 Ectoplasm, Lihzahrd Power Cell, Mythril Anvil : rien qui ne
    /// tombe d'un boss), rareté jaune (8, après Golem), image du Clay Pot teintée d'or (pas d'image sur le wiki).
    /// </summary>
    public class CanopicJar : ModItem, ICalamityPlusOnly
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.ClayPot;

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 14;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 28;
            Item.useAnimation = Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
            Item.rare = ItemRarityID.Yellow;
            Item.value = 0;
            Item.color = new Color(255, 210, 110);
        }

        public override bool CanUseItem(Player player)
            => (player.ZoneDesert || player.ZoneUndergroundDesert) && !NPC.AnyNPCs(ModContent.NPCType<MirageMallah>());

        public override bool? UseItem(Player player)
        {
            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            int type = ModContent.NPCType<MirageMallah>();
            if (Main.netMode != NetmodeID.MultiplayerClient)
                NPC.SpawnOnPlayer(player.whoAmI, type);
            else
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            return true;
        }
    }

    /// <summary>
    /// Wiki : Accursed Artifact.txt — page écrite pour le mod (butin de Mirage Mallah, sans page sur le Fandom) :
    /// Calamity++ seulement. [choix] Simple matériau pour l'instant (aucune recette ne le demande), rareté jaune, 1 or ;
    /// image de la Forbidden Fragment teintée de violet.
    /// </summary>
    public class AccursedArtifact : ModItem, ICalamityPlusOnly
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.AncientBattleArmorMaterial;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

        public override void SetDefaults()
        {
            Item.width = Item.height = 22;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 1);
            Item.color = new Color(190, 120, 255);
        }
    }
}
