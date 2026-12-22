using System;
using CalamityMod;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.YggdrasilEnt
{
    /// <summary>
    /// Wiki: Crackling.txt — called by the Yggdrasil Ent (three below 50% of its life): 99,999 HP, 0 defense, 90 damage,
    /// Holy Flames 6 s, immune to Confused, Kami Flu, Holy Flames and Moon Burnt (Nightwither). Floats toward the player and
    /// stops when the player looks in its direction; invincible as long as its Ent lives, it dies shortly after it.
    /// [choix] 4 px/frame through blocks; "looks" = the player faces it; dies 1 s after the Ent (or
    /// right away if it has none: it does not spawn alone).
    /// </summary>
    public class Crackling : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<KamiFlu>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<HolyFlames>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Nightwither>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 60;
            NPC.height = 120;
            NPC.lifeMax = 99999;
            NPC.damage = 90;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = 0f;
            NPC.npcSlots = 0f;
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath39;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow);

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 360);

        public override void AI()
        {
            // ai[0] = index of the Ent + 1
            int owner = (int)NPC.ai[0] - 1;
            bool alive = owner >= 0 && Main.npc[owner].active && Main.npc[owner].type == ModContent.NPCType<YggdrasilEnt>();
            NPC.dontTakeDamage = alive;
            if (!alive)
            {
                NPC.velocity *= 0.9f;
                if (++NPC.ai[1] >= 60f && Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.StrikeInstantKill();
                return;
            }
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            bool watched = target.direction == Math.Sign(NPC.Center.X - target.Center.X);
            Vector2 want = watched ? Vector2.Zero : NPC.SafeDirectionTo(target.Center) * 4f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, watched ? 0.2f : 0.05f);
            if (NPC.velocity.X != 0f)
                NPC.spriteDirection = Math.Sign(NPC.velocity.X);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Color color = NPC.GetAlpha(drawColor);
            if (NPC.dontTakeDamage)
                color = Color.Lerp(color, new Color(255, 240, 180), 0.25f);
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, color, 0f, tex.Size() / 2f, 1f,
                NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }
}
