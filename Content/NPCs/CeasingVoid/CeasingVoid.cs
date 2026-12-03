using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.NPCs.CeasingVoid
{
    /// <summary>
    /// Wiki : Ceasing Void.txt — boss d'après la Moon Lord, appelé par le Kos Fragment dans le Donjon : roule vers le joueur
    /// en accélérant jusqu'à percuter un mur, et saute pour atteindre sa hauteur. 123 648 PV, 10 défense, 80 % de réduction
    /// des dégâts, 1 dégât de contact (Distorted 1 s). Butin de la page (WikiLoot).
    /// [choix] Accélération 0,15 par image jusqu'à 24 ; un choc contre un mur à plus de 10 de vitesse arrête la course ;
    /// image du wiki tournée comme une roue. Graine « For the Worthy » (Ceasing Voids multiples) : pas faite.
    /// Taming [choix, à valider] : le faire percuter 20 murs à pleine course (10 en Calamity++).
    /// </summary>
    [AutoloadBossHead]
    public class CeasingVoid : ModNPC
    {
        public const string TamingKey = "Ceasing Void";
        public const float Accel = 0.15f, MaxSpeed = 24f, CrashSpeed = 10f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = NPC.height = 100;
            NPC.lifeMax = 123648;
            NPC.damage = 1;
            NPC.defense = 10;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(gold: 25) / 5;
            NPC.npcSlots = 10f;
            NPC.Calamity().DR = 0.8f;
            if (!Main.dedServ)
                Music = MusicID.Boss3;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.CeasingVoid.Bestiary"),
            });
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead || NPC.Distance(target.Center) > 6000f)
            {
                NPC.velocity.Y += 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }
            bool onGround = NPC.collideY || NPC.velocity.Y == 0f;
            int dir = Math.Sign(target.Center.X - NPC.Center.X);
            // Choc contre un mur : la course s'arrête (compte pour le Taming à pleine vitesse)
            if (NPC.collideX && Math.Abs(NPC.oldVelocity.X) > 1f)
            {
                if (Math.Abs(NPC.oldVelocity.X) >= CrashSpeed)
                {
                    SoundEngine.PlaySound(SoundID.Item70, NPC.Center);
                    for (int i = 0; i < 20; i++)
                        Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, -NPC.oldVelocity.X * 0.2f, -2f, 100, default, 1.5f);
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        TamingSystem.AddProgress(TamingKey, 1f);
                }
                NPC.velocity.X = -Math.Sign(NPC.oldVelocity.X) * 2f;
            }
            else
                NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X + dir * Accel, -MaxSpeed, MaxSpeed);
            // Saute pour atteindre la hauteur du joueur
            float dy = NPC.Bottom.Y - target.Bottom.Y;
            if (onGround && dy > 5 * 16f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.velocity.Y = -Math.Min(22f, (float)Math.Sqrt(2f * 0.3f * dy) + 2f);
                NPC.netUpdate = true;
            }
            NPC.rotation += NPC.velocity.X / (NPC.width / 2f);
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, 0f, 0f, 150, default, 1.1f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.VortexDebuff, 60);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            float scale = NPC.width / (float)tex.Height * 1.1f;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, drawColor, NPC.rotation, tex.Size() / 2f, scale, SpriteEffects.None, 0f);
            return false;
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                CeasingVoidSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ItemID.HealingPotion;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, hit.HitDirection * 2f, -2f);
        }
    }

    public class CeasingVoidSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedCeasingVoid"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedCeasingVoid");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }
}
