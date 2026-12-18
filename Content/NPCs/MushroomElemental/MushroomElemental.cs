using System.IO;
using CalamityFandom.Content.NPCs.Critters;
using CalamityMod.NPCs.Crabulon;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.NPCs.MushroomElemental
{
    /// <summary>
    /// Wiki: Mushroom Elemental.txt — flying elemental of the mushroom biome (Granite Elemental AI), once the Ocean has been
    /// visited in this world; hovers above the player dropping spores; Confused 3 s. Within 50 tiles
    /// of a Barocrab, it enters the crab (small animation) and turns it into Crabulon (Mushroom Elemental and
    /// Crabulon pages). Loot and elements: WikiData (infobox). Choices: docs/decisions.md, "Crabulon : apparition et phase passive".
    /// </summary>
    public class MushroomElemental : ModNPC
    {
        /// <summary>Targeted Barocrab (-1: none); once chosen, the elemental flies toward it without attacking.</summary>
        private int crab = -1;
        private int merge;

        public const float MergeRange = 50 * 16f;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 40;
            NPC.height = 34;
            NPC.lifeMax = 25;
            NPC.damage = 20;
            NPC.defense = 10;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = NPCAIStyleID.GraniteElemental;
            AIType = NPCID.GraniteFlyer;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            NPC.value = Item.buyPrice(silver: 3);
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(25, 50, 50, 50);
            NPC.damage = Dv.Dv(20, 40, 40, 40);
            NPC.knockBackResist = Main.expertMode ? 0.45f : 0.5f;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundMushroom);
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.MushroomElemental.Bestiary"));
        }

        // "spawns in the Glowing Mushroom biome if the player has entered the Ocean Biome previously in their world"
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => spawnInfo.Player.ZoneGlowshroom && CrabulonSpawnSystem.OceanVisited && !spawnInfo.PlayerInTown ? 0.12f : 0f;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((short)crab);
            writer.Write((short)merge);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            crab = reader.ReadInt16();
            merge = reader.ReadInt16();
        }

        public override bool PreAI()
        {
            Lighting.AddLight(NPC.Center, 0.1f, 0.3f, 0.6f);
            bool server = Main.netMode != NetmodeID.MultiplayerClient;
            int barocrab = ModContent.NPCType<Barocrab>();
            // Looks for a Barocrab within 50 tiles (once every half second), unless Crabulon is already there
            if (server && crab < 0 && NPC.whoAmI % 30 == Main.GameUpdateCount % 30 && !NPC.AnyNPCs(ModContent.NPCType<Crabulon>()))
            {
                foreach (NPC n in Main.ActiveNPCs)
                    if (n.type == barocrab && n.Distance(NPC.Center) < MergeRange)
                    {
                        crab = n.whoAmI;
                        NPC.netUpdate = true;
                        break;
                    }
            }
            if (crab < 0)
            {
                // Spores that fall when it hovers above the player
                if (server && NPC.HasValidTarget && ++NPC.localAI[3] >= 150)
                {
                    Player p = Main.player[NPC.target];
                    if (System.Math.Abs(p.Center.X - NPC.Center.X) < 240f && p.Center.Y > NPC.Center.Y)
                    {
                        NPC.localAI[3] = 0;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom, new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), 1f),
                            ModContent.ProjectileType<MushroomSpore>(), NPC.damage / 4, 0f, Main.myPlayer);
                    }
                }
                return true;
            }

            // Fusion: the elemental flies to the crab, shrinks and enters it; the crab stops moving
            NPC target = Main.npc[crab];
            if (!target.active || target.type != barocrab)
            {
                crab = -1;
                merge = 0;
                NPC.scale = 1f;
                NPC.netUpdate = true;
                return true;
            }
            merge++;
            NPC.damage = 0;
            NPC.noTileCollide = true;
            target.velocity *= 0.5f;
            Vector2 to = target.Center - NPC.Center;
            NPC.velocity = to.Length() < 8f ? Vector2.Zero : to.SafeNormalize(Vector2.Zero) * MathHelper.Clamp(to.Length() * 0.05f, 3f, 14f);
            if (to.Length() < 60f)
                NPC.scale = MathHelper.Max(0.2f, NPC.scale - 0.02f);
            NPC.rotation += 0.2f;
            if (!Main.dedServ)
                for (int k = 0; k < 2; k++)
                {
                    Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.GlowingMushroom, 0f, 0f, 100, default, 1.4f);
                    d.noGravity = true;
                    d.velocity = (target.Center - d.position) * 0.05f;
                }
            if (server && (to.Length() < 12f && NPC.scale <= 0.2f || merge > 600))
                Fuse(target);
            return false;
        }

        /// <summary>The elemental disappears into the crab, which becomes Crabulon.</summary>
        private void Fuse(NPC target)
        {
            Vector2 at = target.Bottom;
            target.active = false;
            NPC.active = false;
            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.SyncNPC, number: target.whoAmI);
                NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
            }
            if (NPC.AnyNPCs(ModContent.NPCType<Crabulon>()))
                return;
            int c = NPC.NewNPC(NPC.GetSource_FromAI(), (int)at.X, (int)at.Y, ModContent.NPCType<Crabulon>());
            if (c >= Main.maxNPCs)
                return;
            SoundEngine.PlaySound(SoundID.Roar, at);
            Main.npc[c].netUpdate = true;
            string name = Main.npc[c].TypeName;
            if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue("Announcement.HasAwoken", name), 175, 75, 255);
            else
                ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Announcement.HasAwoken", Main.npc[c].GetTypeNetName()), new Color(175, 75, 255));
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Confused, 180);

        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int k = 0; k < (NPC.life <= 0 ? 20 : 4); k++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GlowingMushroom, hit.HitDirection, -1f);
        }
    }

    /// <summary>Mushroom Elemental spore: slowly floats down; Confused 3 s.</summary>
    public class MushroomSpore : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.TruffleSpore;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 360;
            Projectile.alpha = 60;
        }

        public override void AI()
        {
            Projectile.velocity.X = (float)System.Math.Sin(Projectile.timeLeft * 0.05f) * 0.8f;
            Projectile.velocity.Y = 1.1f;
            Projectile.rotation += 0.05f;
            Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.35f);
            if (Projectile.timeLeft < 30)
                Projectile.alpha += 7;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Confused, 180);
    }

    /// <summary>World: has the Ocean been visited (Mushroom Elemental spawn condition)? Crabulon left well fed?</summary>
    public class CrabulonSpawnSystem : ModSystem
    {
        public static bool OceanVisited;
        /// <summary>Crabulon has already left once leaving Delicious Meat behind ("This event only occurs once").</summary>
        public static bool CrabulonLeft;

        public override void ClearWorld() => OceanVisited = CrabulonLeft = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (OceanVisited)
                tag["oceanVisited"] = true;
            if (CrabulonLeft)
                tag["crabulonLeft"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            OceanVisited = tag.ContainsKey("oceanVisited");
            CrabulonLeft = tag.ContainsKey("crabulonLeft");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(OceanVisited);
            writer.Write(CrabulonLeft);
        }

        public override void NetReceive(BinaryReader reader)
        {
            OceanVisited = reader.ReadBoolean();
            CrabulonLeft = reader.ReadBoolean();
        }

        public override void PostUpdatePlayers()
        {
            if (OceanVisited || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (Player p in Main.ActivePlayers)
                if (p.ZoneBeach)
                {
                    OceanVisited = true;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                    break;
                }
        }
    }
}
