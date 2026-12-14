using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Systems
{
    /// <summary>
    /// Wiki : Secret player names.txt — noms de personnage secrets (14/12) ; les deux modes.
    /// « Jungle Jyrant Jharim » / « Jharim » : traînée permanente d'Auric Ore sous le joueur ; les coffres qu'il ouvre sont
    /// remplis d'Auric Bars (contenu écrasé) ; Auric Tesla armor en apparence, impossible à retirer.
    /// « YuH » : le joueur est un Aero Slime : vol infini, peu de PV, la plupart des accessoires de mouvement sans effet.
    /// « Dron » : PV max divisés par 2, déplacement et saut très rapides, lueur de 10 cases ; une arme de Miracle Matter au
    /// hasard au départ, très affaiblie, qui gagne en puissance avec les boss vaincus.
    /// [choix] Jharim : une case d'Auric Ore sous les pieds quand elle est vide (pas dans les dimensions) ; casque de mage.
    /// YuH : PV max 100 ; vol en maintenant le saut (comme des ailes sans fin) ; dessiné avec le sprite de l'Aero Slime de
    /// Calamity. Dron : vitesse et saut x2 ; arme donnée une fois par personnage, dégâts de 10 % à 100 % selon la part des
    /// boss principaux vaincus. Pas faits : le corps sans torse de 2 cases de haut (Dron), et les noms « Crab secret »
    /// (mort définitive), « Fanny » (IA qui joue) et « Xeroc » (fermeture du jeu, personnage supprimé, fond d'écran).
    /// </summary>
    public class SecretPlayerNames : ModPlayer
    {
        public bool Jharim => Player.name is "Jungle Jyrant Jharim" or "Jharim";
        public bool YuH => Player.name == "YuH";
        public bool Dron => Player.name == "Dron";

        /// <summary>Arme de Miracle Matter déjà donnée (Dron).</summary>
        public bool DronGift;

        private static readonly string[] MiracleWeapons = { "Exoblade", "HeavenlyGale", "MagnomalyCannon", "Photoviscerator", "Celestus", "Supernova",
            "VividClarity", "SubsumingVortex", "CosmicImmaterializer" };

        public override void SaveData(TagCompound tag)
        {
            if (DronGift)
                tag["dronGift"] = true;
        }

        public override void LoadData(TagCompound tag) => DronGift = tag.ContainsKey("dronGift");

        public override void OnEnterWorld()
        {
            if (Dron && !DronGift)
            {
                DronGift = true;
                string name = MiracleWeapons[Main.rand.Next(MiracleWeapons.Length)];
                if (ModContent.TryFind("CalamityMod", name, out ModItem weapon))
                    Player.QuickSpawnItem(Player.GetSource_Misc("Dron"), weapon.Type);
            }
        }

        // ---------------------------------------------------------------- Jharim

        private static int AuricOre => ModContent.TryFind("CalamityMod", "AuricOre", out ModTile t) ? t.Type : -1;

        private void JharimArmor()
        {
            string[] set = { "AuricTeslaHeadMagic", "AuricTeslaBodyArmor", "AuricTeslaCuisses" };
            for (int i = 0; i < 3; i++)
                if (ModContent.TryFind("CalamityMod", set[i], out ModItem piece) && Player.armor[10 + i].type != piece.Type)
                {
                    // Le vêtement d'avant revient dans l'inventaire (sinon perdu)
                    if (!Player.armor[10 + i].IsAir && Player.whoAmI == Main.myPlayer)
                        Player.QuickSpawnItem(Player.GetSource_Misc("Jharim"), Player.armor[10 + i].Clone(), Player.armor[10 + i].stack);
                    Player.armor[10 + i] = new Item(piece.Type);
                }
        }

        private void JharimTrail()
        {
            int ore = AuricOre;
            if (ore < 0 || SubworldLibrary.SubworldSystem.AnyActive() || Player.whoAmI != Main.myPlayer)
                return;
            Point below = (Player.Bottom + new Vector2(0f, 8f)).ToTileCoordinates();
            if (!WorldGen.InWorld(below.X, below.Y, 5) || Main.tile[below.X, below.Y].HasTile)
                return;
            WorldGen.PlaceTile(below.X, below.Y, ore, true, true);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendTileSquare(-1, below.X, below.Y, 1);
        }

        /// <summary>Coffre ouvert par Jharim : rempli d'Auric Bars.</summary>
        private void JharimChest()
        {
            if (Player.chest < 0 || Player.whoAmI != Main.myPlayer || !ModContent.TryFind("CalamityMod", "AuricBar", out ModItem bar))
                return;
            Item[] items = Player.chest == -2 ? Player.bank.item : Player.chest == -3 ? Player.bank2.item : Player.chest == -4 ? Player.bank3.item
                : Player.chest == -5 ? Player.bank4.item : Main.chest[Player.chest].item;
            if (Player.chest < 0 || items.All(i => i.type == bar.Type && i.stack == i.maxStack))
                return;
            for (int i = 0; i < items.Length; i++)
            {
                items[i] = new Item(bar.Type);
                items[i].stack = items[i].maxStack;
            }
            if (Main.netMode == NetmodeID.MultiplayerClient)
                for (int i = 0; i < items.Length; i++)
                    NetMessage.SendData(MessageID.SyncChestItem, number: Player.chest, number2: i);
        }

        // ---------------------------------------------------------------- effets

        public override void PostUpdateEquips()
        {
            if (Jharim)
                JharimArmor();
            if (YuH)
            {
                // « Most movement accessories won't work »
                Player.accRunSpeed = Player.maxRunSpeed;
                Player.rocketBoots = Player.vanityRocketBoots = 0;
                Player.blockExtraJumps = true;
                Player.dashType = 0;
                Player.noFallDmg = true;
            }
            if (Dron)
            {
                Player.maxRunSpeed *= 2f;
                Player.accRunSpeed *= 2f;
                Player.runAcceleration *= 2f;
                Player.jumpSpeedBoost += 5f;
            }
        }

        public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
        {
            health = StatModifier.Default;
            mana = StatModifier.Default;
            if (Dron)
                health *= 0.5f;
        }

        public override void PostUpdate()
        {
            if (YuH && Player.statLifeMax2 > 100)
                Player.statLifeMax2 = 100;
            if (YuH && Player.statLife > Player.statLifeMax2)
                Player.statLife = Player.statLifeMax2;
            if (Jharim)
            {
                JharimTrail();
                JharimChest();
            }
            if (Dron)
                Lighting.AddLight(Player.Center, 1.6f, 1.6f, 1.6f);
        }

        public override void PostUpdateRunSpeeds()
        {
            // YuH : vol sans fin en maintenant le saut
            if (!YuH || Player.dead || Player.mount.Active)
                return;
            if (Player.controlJump)
            {
                Player.velocity.Y = Math.Max(Player.velocity.Y - 0.6f, -7f);
                Player.fallStart = (int)(Player.position.Y / 16f);
            }
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (!Dron || item.ModItem?.Mod.Name != "CalamityMod" || Array.IndexOf(MiracleWeapons, item.ModItem.Name) < 0)
                return;
            damage *= 0.1f + 0.9f * BossProgress();
        }

        /// <summary>Part des boss principaux vaincus (Dron : puissance de l'arme de Miracle Matter).</summary>
        private static float BossProgress()
        {
            bool[] downed =
            {
                NPC.downedSlimeKing, NPC.downedBoss1, NPC.downedBoss2, NPC.downedQueenBee, NPC.downedBoss3, Main.hardMode,
                NPC.downedMechBoss1, NPC.downedMechBoss2, NPC.downedMechBoss3, NPC.downedPlantBoss, NPC.downedGolemBoss,
                NPC.downedFishron, NPC.downedAncientCultist, NPC.downedMoonlord, DownedBossSystem.downedProvidence,
                DownedBossSystem.downedPolterghast, DownedBossSystem.downedDoG, DownedBossSystem.downedYharon,
                DownedBossSystem.downedExoMechs, DownedBossSystem.downedCalamitas,
            };
            return downed.Count(d => d) / (float)downed.Length;
        }

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if (!YuH)
                return;
            // L'Aero Slime remplace le joueur (dessiné par AeroSlimeLayer)
            foreach (var layer in PlayerDrawLayerLoader.Layers)
                if (layer is not AeroSlimeLayer)
                    layer.Hide();
        }
    }

    /// <summary>« YuH » : sprite de l'Aero Slime de Calamity (4 images) à la place du joueur.</summary>
    public class AeroSlimeLayer : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.FrontAccFront);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetModPlayer<SecretPlayerNames>().YuH;

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            if (!ModContent.TryFind("CalamityMod", "AeroSlime", out ModNPC slime))
                return;
            Texture2D tex = TextureAssets.Npc[slime.Type].Value;
            if (!TextureAssets.Npc[slime.Type].IsLoaded)
                Main.instance.LoadNPC(slime.Type);
            int frameH = tex.Height / 4;
            int frame = (int)(Main.GameUpdateCount / 8 % 4);
            Player p = drawInfo.drawPlayer;
            Vector2 at = p.Bottom - Main.screenPosition - new Vector2(0f, frameH / 2f);
            drawInfo.DrawDataCache.Add(new DrawData(tex, at, new Rectangle(0, frame * frameH, tex.Width, frameH),
                Lighting.GetColor(p.Center.ToTileCoordinates()), 0f, new Vector2(tex.Width / 2f, frameH / 2f), 1f,
                p.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0));
        }
    }
}
