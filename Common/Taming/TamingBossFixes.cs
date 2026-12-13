using System.IO;
using CalamityMod;
using CalamityMod.NPCs.AquaticScourge;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// The Twins (retour du 13/12) : « Stare at each twin » = garder le curseur de la souris sur l'œil. Le curseur n'existe
    /// que chez le client : chaque client envoie au serveur les yeux qu'il survole (TamingSystem.ReportStare).
    /// </summary>
    public static class TwinStare
    {
        /// <summary>Yeux survolés par joueur : bit 0 Retinazer, bit 1 Spazmatism.</summary>
        private static readonly byte[] masks = new byte[Main.maxPlayers + 1];

        public static void Set(int player, byte mask)
        {
            if (player >= 0 && player < masks.Length)
                masks[player] = mask;
        }

        /// <summary>Un joueur vivant garde le curseur sur cet œil (0 Retinazer, 1 Spazmatism).</summary>
        public static bool Seen(int twin)
        {
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead && (masks[p.whoAmI] & (1 << twin)) != 0)
                    return true;
            return false;
        }

        /// <summary>Calamity++ [validé 13/12] : le premier œil regardé jusqu'au bout devient enragé.</summary>
        public static void Enrage(NPC twin)
        {
            twin.GetGlobalNPC<TwinEnrageNPC>().Enraged = true;
            twin.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Roar, twin.Center);
        }
    }

    public class TwinStarePlayer : ModPlayer
    {
        private byte last;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Main.dedServ)
                return;
            byte mask = 0;
            if (!Player.dead)
            {
                Point mouse = Main.MouseWorld.ToPoint();
                foreach (NPC n in Main.ActiveNPCs)
                {
                    int bit = n.type == NPCID.Retinazer ? 1 : n.type == NPCID.Spazmatism ? 2 : 0;
                    if (bit == 0)
                        continue;
                    // [choix] Une marge d'un bloc autour de l'œil (il bouge vite)
                    Rectangle box = n.Hitbox;
                    box.Inflate(16, 16);
                    if (box.Contains(mouse))
                        mask |= (byte)bit;
                }
            }
            if (mask != last)
            {
                last = mask;
                TamingSystem.ReportStare(mask);
            }
        }
    }

    /// <summary>[choix 13/12] Œil enragé (Calamity++) : 40 % plus rapide, 25 % de dégâts de contact en plus, teinte rouge.</summary>
    public class TwinEnrageNPC : GlobalNPC
    {
        public const float ExtraSpeed = 0.4f, ExtraDamage = 1.25f;

        public override bool InstancePerEntity => true;
        public bool Enraged;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
            entity.type == NPCID.Retinazer || entity.type == NPCID.Spazmatism;

        public override void PostAI(NPC npc)
        {
            if (!Enraged)
                return;
            npc.position += npc.velocity * ExtraSpeed;
            if (Main.rand.NextBool(4))
                Dust.NewDust(npc.position, npc.width, npc.height, DustID.RedTorch, 0f, 0f, 100, default, 1.6f);
        }

        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (Enraged)
                modifiers.SourceDamage *= ExtraDamage;
        }

        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (Enraged)
                drawColor = Color.Lerp(drawColor, new Color(255, 70, 70), 0.45f);
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(Enraged);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => Enraged = bitReader.ReadBit();
    }

    /// <summary>
    /// Aquatic Scourge (retour du 13/12) : Calamity le fait apparaître passif, et passif il repart dès qu'il quitte l'océan ;
    /// il ne devient hostile qu'une fois touché, ce qui fait échouer le Taming. [choix] Pendant une tentative, il se réveille
    /// (poursuit le joueur, dégâts de contact) dès qu'un joueur est à moins de 25 blocs de sa tête, comme s'il avait été
    /// touché : on peut alors le mener à l'océan.
    /// </summary>
    public class AquaticScourgeTaming : GlobalNPC
    {
        public const float WakeRange = 25 * 16f;

        private static bool IsScourge(int type) =>
            type == ModContent.NPCType<AquaticScourgeHead>() || type == ModContent.NPCType<AquaticScourgeBody>()
            || type == ModContent.NPCType<AquaticScourgeBodyAlt>() || type == ModContent.NPCType<AquaticScourgeTail>();

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => IsScourge(entity.type);

        public override bool PreAI(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.type != ModContent.NPCType<AquaticScourgeHead>()
                || npc.Calamity().newAI[0] != 0f || TamingSystem.Active("Aquatic Scourge") == null)
                return true;
            foreach (Player p in Main.ActivePlayers)
            {
                if (p.dead || p.Distance(npc.Center) > WakeRange)
                    continue;
                foreach (NPC seg in Main.ActiveNPCs)
                {
                    if (!IsScourge(seg.type))
                        continue;
                    // Ce que fait Calamity quand on le touche la première fois
                    var g = seg.Calamity();
                    g.newAI[0] = 1f;
                    seg.npcSlots = 16f;
                    seg.damage = seg.defDamage;
                    seg.chaseable = true;
                    if (seg.whoAmI == npc.whoAmI)
                    {
                        seg.timeLeft *= 20;
                        seg.boss = true;
                    }
                    seg.netUpdate = true;
                }
                break;
            }
            return true;
        }

        // Réveillé sans être touché : son IA remet ses dégâts à 0 tant qu'il a toute sa vie
        public override void PostAI(NPC npc)
        {
            if (npc.Calamity().newAI[0] == 1f && npc.damage == 0)
                npc.damage = npc.defDamage;
        }
    }
}
