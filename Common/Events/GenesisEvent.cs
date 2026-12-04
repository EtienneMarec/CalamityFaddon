using System;
using System.IO;
using System.Linq;
using CalamityFandom.Content.Items.Accessories;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Events
{
    /// <summary>
    /// Wiki : Genesis _event_.txt — l'événement Genesis commence quand les âmes de Carcinogen, Ionogen, Hydrogen, Phytogen,
    /// Pathogen et Oxygen ont été vendues à l'Archmage : ces six boss se suivent, puis Origen. Le vaincre débloque l'Elemental
    /// Ending (page Endings). [choix] Origen n'a pas de page : l'événement s'arrête après Oxygen ; chaque boss arrive 5 s
    /// après la mort du précédent, sur le joueur le plus proche du point d'apparition ; si tous les joueurs meurent ou que le
    /// boss part, il revient au bout de 10 s. Supreme Cryogen (boss final optionnel) : Content/NPCs/SupremeCryogen, invoqué ensuite.
    /// </summary>
    public class GenesisEvent : ModSystem
    {
        /// <summary>Âmes vendues (bit i = Order[i]).</summary>
        public static int SoldSouls;
        /// <summary>-1 : pas commencé ; 0 à 5 : boss en cours ; 6 : fini.</summary>
        public static int Stage = -1;
        public static bool Completed;
        private static int delay;

        public static readonly string[] Order = { "Carcinogen", "Ionogen", "Hydrogen", "Phytogen", "Pathogen", "Oxygen" };

        public static int[] SoulTypes => new[]
        {
            ModContent.ItemType<SoulofCarcinogen>(), ModContent.ItemType<SoulofIonogen>(), ModContent.ItemType<SoulofHydrogen>(),
            ModContent.ItemType<SoulofPhytogen>(), ModContent.ItemType<SoulofPathogen>(), ModContent.ItemType<SoulofOxygen>(),
        };

        public static int[] BossTypes => new[]
        {
            ModContent.NPCType<Content.NPCs.Carcinogen.Carcinogen>(), ModContent.NPCType<Content.NPCs.Ionogen.Ionogen>(),
            ModContent.NPCType<Content.NPCs.Hydrogen.Hydrogen>(), ModContent.NPCType<Content.NPCs.Phytogen.Phytogen>(),
            ModContent.NPCType<Content.NPCs.Pathogen.Pathogen>(), ModContent.NPCType<Content.NPCs.Oxygen.Oxygen>(),
        };

        public const int AllSouls = (1 << 6) - 1;

        public static bool Active => Stage >= 0 && Stage < Order.Length;

        public override void ClearWorld()
        {
            SoldSouls = 0;
            Stage = -1;
            Completed = false;
            delay = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["genesisSouls"] = SoldSouls;
            tag["genesisStage"] = Stage;
            tag["genesisDone"] = Completed;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            SoldSouls = tag.GetInt("genesisSouls");
            Stage = tag.ContainsKey("genesisStage") ? tag.GetInt("genesisStage") : -1;
            Completed = tag.GetBool("genesisDone");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write((byte)SoldSouls);
            writer.Write((sbyte)Stage);
            writer.Write(Completed);
        }

        public override void NetReceive(BinaryReader reader)
        {
            SoldSouls = reader.ReadByte();
            Stage = reader.ReadSByte();
            Completed = reader.ReadBoolean();
        }

        /// <summary>Une âme vendue (serveur ou solo).</summary>
        public static void Sold(int index)
        {
            if (index < 0 || (SoldSouls & (1 << index)) != 0)
                return;
            SoldSouls |= 1 << index;
            if (SoldSouls == AllSouls && Stage < 0 && !Completed)
            {
                Stage = 0;
                delay = 5 * 60;
                Say("Start", new Color(120, 220, 255));
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        private static void Say(string key, Color color) =>
            ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.CalamityFandom.Genesis." + key), color);

        public override void PostUpdateWorld()
        {
            if (!Active || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int boss = BossTypes[Stage];
            if (NPC.AnyNPCs(boss))
                return;
            if (--delay > 0)
                return;
            // Le boss précédent est mort (vaincu) : on passe au suivant ; sinon on le fait revenir
            if (bossSpawned)
            {
                bossSpawned = false;
                if (DefeatedSinceSpawn(boss))
                {
                    Stage++;
                    if (Stage >= Order.Length)
                    {
                        Completed = true;
                        Say("Ending", new Color(255, 220, 120));
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                        return;
                    }
                    delay = 5 * 60;
                    return;
                }
                delay = 10 * 60;
                return;
            }
            Player target = Main.player.Where(p => p.active && !p.dead).OrderBy(p => p.Distance(new Vector2(Main.spawnTileX, Main.spawnTileY) * 16f)).FirstOrDefault();
            if (target == null)
            {
                delay = 60;
                return;
            }
            NPC.SpawnOnPlayer(target.whoAmI, boss);
            bossSpawned = true;
            killsAtSpawn = BossKills(boss);
        }

        private static bool bossSpawned;
        private static int killsAtSpawn;

        private static int BossKills(int type) => GenesisKills.Kills.TryGetValue(type, out int k) ? k : 0;

        private static bool DefeatedSinceSpawn(int type) => BossKills(type) > killsAtSpawn;
    }

    /// <summary>Morts des boss de l'événement (vrais kills, pas les départs).</summary>
    public class GenesisKills : GlobalNPC
    {
        public static readonly System.Collections.Generic.Dictionary<int, int> Kills = new();

        public override void OnKill(NPC npc)
        {
            if (GenesisEvent.BossTypes.Contains(npc.type))
                Kills[npc.type] = (Kills.TryGetValue(npc.type, out int k) ? k : 0) + 1;
        }

        public override void Unload() => Kills.Clear();
    }

    public class GenesisChecks : ModSystem
    {
        public override void Load()
        {
            Debug.SelfTest.ExtraChecks.Add(t =>
            {
                t.Expect(GenesisEvent.SoulTypes.All(s => s > 0) && GenesisEvent.BossTypes.All(b => b > 0), "Genesis : six âmes et six boss");
                t.Expect(WikiData.WikiNames.FindNPCs("Archmage").Count > 0, "Genesis : l'Archmage est trouvé");
            });
        }
    }

    /// <summary>Vente d'une âme élémentaire à l'Archmage.</summary>
    public class GenesisSale : ModPlayer
    {
        public override void PostSellItem(NPC vendor, Item[] shopInventory, Item item)
        {
            if (!WikiData.WikiNames.FindNPCs("Archmage").Contains(vendor.type))
                return;
            int index = Array.IndexOf(GenesisEvent.SoulTypes, item.type);
            if (index < 0)
                return;
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var packet = Mod.GetPacket();
                packet.Write((byte)CalamityFandom.ExtraPacket.GenesisSoul);
                packet.Write((byte)index);
                packet.Send();
                return;
            }
            GenesisEvent.Sold(index);
        }
    }
}
