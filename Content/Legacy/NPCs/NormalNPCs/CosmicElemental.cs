// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace CalamityFandom.Content.Legacy.NPCs.NormalNPCs
{
    /// <summary>
    /// Wiki: Cosmic Elemental.txt — rare pre-Hardmode cavern enemy that behaves like a Granite Elemental
    /// (goes through walls, curls into a ball when hit in Expert); Confused 3 s on contact; rare swords as loot
    /// (Bone Sword 4%, Starfury 2%, Enchanted Sword 1%, Arkhalis 0.5%).
    /// TODO: Cosmic Stone and Arcanoid Orb (not in the mod yet; WikiLoot will add them from the infobox).
    /// </summary>
    public class CosmicElemental : ModNPC
    {
        public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 11;

        public override void SetDefaults()
        {
            global::CalamityFandom.Content.Items.WikiBannerItem.Apply(this, "Cosmic Elemental");
            NPC.npcSlots = 0.5f;
            // Own AI (feedback of 30/11: with the vanilla Granite Elemental AI, it got stuck in walls, even
            // with noTileCollide): see AI()
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.damage = 20;
            NPC.width = NPC.height = 30;
            NPC.defense = 10;
            NPC.lifeMax = 25;
            NPC.knockBackResist = 0.5f;
            NPC.value = Item.buyPrice(silver: 3);
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.buffImmune[BuffID.Confused] = true;
            NPC.buffImmune[BuffID.Poisoned] = true;
            NPC.buffImmune[ModContent.BuffType<KamiFlu>()] = true;
            NPC.Calamity().VulnerableToSickness = false;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.CosmicElemental.Bestiary"),
            });
        }

        /// <summary>
        /// Like a Granite Elemental, through walls: flies gently toward the player with inertia and wobbles; in
        /// Expert, when hit, it curls into a ball for 1.5 s (ai[0] = -1): it slows down and takes less ([choix] damage / 4).
        /// With no target, it rises and leaves.
        /// </summary>
        public override void AI()
        {
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            if (NPC.ai[0] == -1f)
            {
                NPC.velocity *= 0.95f;
                if (++NPC.ai[1] >= 90f)
                {
                    NPC.ai[0] = 0f;
                    NPC.ai[1] = 0f;
                    NPC.netUpdate = true;
                }
                return;
            }
            NPC.TargetClosest();
            Player p = Main.player[NPC.target];
            Vector2 desired;
            if (!p.active || p.dead)
            {
                desired = new Vector2(0f, -4f);
                NPC.EncourageDespawn(10);
            }
            else
            {
                Vector2 to = p.Center - NPC.Center;
                desired = to.SafeNormalize(Vector2.UnitY) * 3.5f;
                desired.Y += (float)System.Math.Sin(++NPC.ai[2] * 0.05f) * 1.2f;
            }
            NPC.velocity = (NPC.velocity * 40f + desired) / 41f;
            NPC.spriteDirection = NPC.direction = NPC.velocity.X >= 0f ? 1 : -1;
        }

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (NPC.ai[0] == -1f)
                modifiers.FinalDamage *= 0.25f;
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter > 6)
            {
                NPC.frame.Y += frameHeight;
                NPC.frameCounter = 0;
            }
            if (NPC.ai[0] == -1f)
            {
                // En boule
                if (NPC.frame.Y >= frameHeight * 11)
                    NPC.frame.Y = frameHeight * 10;
                else if (NPC.frame.Y <= frameHeight * 5)
                    NPC.frame.Y = frameHeight * 6;
                NPC.rotation += NPC.velocity.X * 0.2f;
            }
            else
            {
                if (NPC.frame.Y >= frameHeight * 6)
                    NPC.frame.Y = 0;
                NPC.rotation = NPC.velocity.X * 0.1f;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            int height = texture.Height / Main.npcFrameCount[Type];
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(texture, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation,
                new Vector2(texture.Width / 2f, height / 2f), NPC.scale, effects, 0f);
            return false;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            var cal = spawnInfo.Player.Calamity();
            if (spawnInfo.PlayerSafe || cal.ZoneAbyss || cal.ZoneSunkenSea)
                return 0f;
            return SpawnCondition.Cavern.Chance * 0.01f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (hurtInfo.Damage > 0)
                target.AddBuff(BuffID.Confused, 180, true);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int k = 0; k < (NPC.life <= 0 ? 25 : 5); k++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, 70, hit.HitDirection, -1f);
            // Expert: curls into a ball when hit
            if (Main.expertMode && NPC.life > 0 && NPC.ai[0] != -1f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.ai[0] = -1f;
                NPC.ai[1] = 0f;
                NPC.netUpdate = true;
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.BoneSword, 25));
            npcLoot.Add(ItemDropRule.Common(ItemID.Starfury, 50));
            npcLoot.Add(ItemDropRule.Common(ItemID.EnchantedSword, 100));
            npcLoot.Add(ItemDropRule.Common(ItemID.Arkhalis, 200));
        }
    }
}
