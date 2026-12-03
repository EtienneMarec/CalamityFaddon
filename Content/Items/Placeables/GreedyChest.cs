using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.Items.Placeables
{
    /// <summary>
    /// Wiki : Greedy Chest.txt — piège post-Moon Lord vendu par le Snowman : clic droit sur un coffre avec l'objet en main
    /// pour l'y poser. À la prochaine ouverture, un Greedy Mimic mord le joueur, qui perd 25 % de ses pièces, mises dans le
    /// coffre. On l'enlève avec les Wire Cutters ; le coffre ne s'ouvre pas tant que le mimic est là. Rareté 15, 20 or.
    /// [choix] Le piège reste jusqu'aux Wire Cutters : chaque ouverture fait mordre le mimic (« il revient souvent ») et
    /// referme le coffre ; pièces de l'inventaire seulement (pas des tirelires) ; la morsure ne blesse pas. Les Wire Cutters
    /// rendent la Greedy Chest. Le Greedy Mimic n'a pas de page : dessiné avec le Mimic de Terraria, teinté d'or.
    /// </summary>
    public class GreedyChest : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 24;
            Item.maxStack = 9999;
            Item.consumable = true;
            Item.useTime = Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 20);
        }
    }

    /// <summary>Clic droit sur un coffre avec la Greedy Chest en main : pose le piège.</summary>
    public class GreedyChestTile : GlobalTile
    {
        public override void RightClick(int i, int j, int type)
        {
            Player player = Main.LocalPlayer;
            if (player.HeldItem.type != ModContent.ItemType<GreedyChest>() || !TileID.Sets.BasicChest[type])
                return;
            Point16 top = GreedyChestSystem.ChestTopLeft(i, j);
            if (Chest.FindChest(top.X, top.Y) < 0 || GreedyChestSystem.Trapped.Contains(top))
                return;
            GreedyChestSystem.Set(top, true);
            player.GetModPlayer<GreedyChestPlayer>().JustArmed = top;
            player.ConsumeItem(ModContent.ItemType<GreedyChest>());
            SoundEngine.PlaySound(SoundID.Unlock, new Vector2(i * 16, j * 16));
        }
    }

    /// <summary>Wire Cutters sur un coffre piégé : enlève le piège et rend la Greedy Chest.</summary>
    public class GreedyChestCutters : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ItemID.WireCutter;

        public override bool? UseItem(Item item, Player player)
        {
            if (player.whoAmI != Main.myPlayer || !player.IsTargetTileInItemRange(item))
                return null;
            Tile tile = Main.tile[Player.tileTargetX, Player.tileTargetY];
            if (!tile.HasTile || !TileID.Sets.BasicChest[tile.TileType])
                return null;
            Point16 top = GreedyChestSystem.ChestTopLeft(Player.tileTargetX, Player.tileTargetY);
            if (!GreedyChestSystem.Trapped.Contains(top))
                return null;
            GreedyChestSystem.Set(top, false);
            player.QuickSpawnItem(player.GetSource_ItemUse(item), ModContent.ItemType<GreedyChest>());
            SoundEngine.PlaySound(SoundID.Item156, player.Center);
            return true;
        }
    }

    /// <summary>Ouverture d'un coffre piégé : morsure, 25 % des pièces dans le coffre, coffre refermé.</summary>
    public class GreedyChestPlayer : ModPlayer
    {
        public Point16 JustArmed = Point16.NegativeOne;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Player.chest < 0)
                return;
            Chest chest = Main.chest[Player.chest];
            if (chest == null)
                return;
            Point16 top = new Point16(chest.x, chest.y);
            if (JustArmed == top)
            {
                // Le clic qui pose le piège a aussi ouvert le coffre : on le referme sans mordre
                JustArmed = Point16.NegativeOne;
                Close();
                return;
            }
            if (!GreedyChestSystem.Trapped.Contains(top))
                return;
            int index = Player.chest;
            Close();
            Bite(index, top);
        }

        private void Close()
        {
            Player.chest = -1;
            Recipe.FindRecipes();
            SoundEngine.PlaySound(SoundID.MenuClose);
        }

        private void Bite(int index, Point16 top)
        {
            Vector2 at = new Vector2(top.X * 16 + 16, top.Y * 16 + 16);
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.4f }, at);
            Projectile.NewProjectile(Player.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<GreedyMimicBite>(), 0, 0f, Player.whoAmI);
            long coins = Utils.CoinsCount(out _, Player.inventory, 58);
            long take = coins / 4;
            if (take <= 0 || !Player.BuyItem(take))
                return;
            CombatText.NewText(Player.Hitbox, Color.Gold, Language.GetTextValue("Mods.CalamityFandom.GreedyChest.Bite", Main.ValueToCoins(take)));
            Chest chest = Main.chest[index];
            int[] split = Utils.CoinsSplit(take);
            int[] types = { ItemID.CopperCoin, ItemID.SilverCoin, ItemID.GoldCoin, ItemID.PlatinumCoin };
            for (int c = 3; c >= 0; c--)
            {
                int amount = split[c];
                for (int slot = 0; slot < Chest.maxItems && amount > 0; slot++)
                {
                    Item it = chest.item[slot];
                    if (it.type == types[c] && it.stack < it.maxStack)
                    {
                        int add = Math.Min(amount, it.maxStack - it.stack);
                        it.stack += add;
                        amount -= add;
                    }
                    else if (it.IsAir)
                    {
                        it.SetDefaults(types[c]);
                        int add = Math.Min(amount, it.maxStack);
                        it.stack = add;
                        amount -= add;
                    }
                    else
                        continue;
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                        NetMessage.SendData(MessageID.SyncChestItem, -1, -1, null, index, slot);
                }
                // Coffre plein : les pièces qui ne rentrent pas tombent au pied du coffre
                if (amount > 0)
                    Item.NewItem(Player.GetSource_FromThis(), at, types[c], amount);
            }
        }
    }

    /// <summary>Coffres piégés (sauvegardés avec le monde, synchronisés en multijoueur).</summary>
    public class GreedyChestSystem : ModSystem
    {
        public static HashSet<Point16> Trapped { get; } = new();

        public static Point16 ChestTopLeft(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            return new Point16(i - tile.TileFrameX % 36 / 18, j - tile.TileFrameY % 36 / 18);
        }

        public static void Set(Point16 top, bool trapped, bool fromNet = false)
        {
            if (trapped)
                Trapped.Add(top);
            else
                Trapped.Remove(top);
            if (Main.netMode == NetmodeID.SinglePlayer || fromNet && Main.netMode == NetmodeID.MultiplayerClient)
                return;
            ModPacket packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
            packet.Write((byte)CalamityFandom.ExtraPacket.GreedyChest);
            packet.Write(trapped);
            packet.Write(top.X);
            packet.Write(top.Y);
            packet.Send();
        }

        public static void Receive(BinaryReader reader)
        {
            bool trapped = reader.ReadBoolean();
            Point16 top = new Point16(reader.ReadInt16(), reader.ReadInt16());
            Set(top, trapped, fromNet: true);
        }

        public override void ClearWorld() => Trapped.Clear();

        public override void SaveWorldData(TagCompound tag)
        {
            if (Trapped.Count > 0)
                tag["greedyChests"] = Trapped.Select(p => new Vector2(p.X, p.Y)).ToList();
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Trapped.Clear();
            foreach (Vector2 v in tag.GetList<Vector2>("greedyChests"))
                Trapped.Add(new Point16((int)v.X, (int)v.Y));
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(Trapped.Count);
            foreach (Point16 p in Trapped)
            {
                writer.Write(p.X);
                writer.Write(p.Y);
            }
        }

        public override void NetReceive(BinaryReader reader)
        {
            Trapped.Clear();
            int count = reader.ReadInt32();
            for (int k = 0; k < count; k++)
                Trapped.Add(new Point16(reader.ReadInt16(), reader.ReadInt16()));
        }
    }

    /// <summary>Morsure du Greedy Mimic : le Mimic de Terraria, doré, qui surgit du coffre et claque des dents (1/2 s).</summary>
    public class GreedyMimicBite : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.Mimic;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.timeLeft = 30;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            if (Projectile.timeLeft == 30)
                Projectile.position.Y -= 8f;
            Projectile.velocity = Vector2.Zero;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.instance.LoadNPC(NPCID.Mimic);
            Texture2D tex = TextureAssets.Npc[NPCID.Mimic].Value;
            int frames = Main.npcFrameCount[NPCID.Mimic];
            int frame = 1 + (30 - Projectile.timeLeft) / 5 % Math.Max(1, Math.Min(frames - 1, 5));
            Rectangle rect = tex.Frame(1, frames, 0, frame);
            float pop = Math.Min(1f, (30 - Projectile.timeLeft) / 6f);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition - new Vector2(0f, 6f * pop), rect,
                Color.Lerp(lightColor, Color.Gold, 0.5f), 0f, rect.Size() / 2f, 0.8f + 0.2f * pop, SpriteEffects.None);
            return false;
        }
    }
}
