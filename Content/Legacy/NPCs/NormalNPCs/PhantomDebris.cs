// Adapted from Calamity Mod (2022-06-11 version, 82427fa2a0), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.Legacy.NPCs.NormalNPCs
{
    /// <summary>
    /// Wiki: Phantom Debris.txt — phantom stone of the caverns (removed from Calamity on 11/06/2022, before 2.0.1.005; it
    /// still existed as a generic enemy). 2022 AI: walks toward the player, very fast from afar and slower and slower
    /// as it gets closer (speed 1.2 + 0.005 × distance, ×1.5 in Death), magenta glow. Page stats:
    /// 120 / 240 HP and 30 / 60 contact before the Moon Lord, 1600 / 3200 and 60 / 120 after; 20 defense, 10% DR,
    /// immune to knockback, 2 silver coins, War Cleave 2 s, immune to Kami Flu. Loot (Ancient Bone Dust, Phantoplasm
    /// after the Moon Lord) and elements: WikiLoot and ElementData, by name. Banner: the mod's own.
    /// [choix] 2022 spawn kept: Underground and Cavern in Hardmode, 2% of the base weight, outside the Abyss and Sunken
    /// Sea. Condensed AI (climbing steps through Collision.StepUp, jumps in front of a wall); the 2022 door-opening
    /// code was never used and is not reused.
    /// </summary>
    public class PhantomDebris : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<KamiFlu>()] = true;
        }

        public override void SetDefaults()
        {
            global::CalamityFandom.Content.Items.WikiBannerItem.Apply(this, "Phantom Debris");
            NPC.damage = 30;
            NPC.width = 44;
            NPC.height = 22;
            NPC.defense = 20;
            NPC.lifeMax = 120;
            NPC.aiStyle = -1;
            AIType = -1;
            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(silver: 2);
            NPC.HitSound = SoundID.NPCHit2;
            NPC.DeathSound = SoundID.NPCDeath36;
            NPC.Calamity().DR = 0.1f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            bool post = NPC.downedMoonlord;
            NPC.lifeMax = post ? Dv.Dv(1600, 3200, 3200, 3200) : Dv.Dv(120, 240, 240, 240);
            NPC.damage = post ? Dv.Dv(60, 120, 120, 120) : Dv.Dv(30, 60, 60, 60);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Underground);

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!Main.hardMode || spawnInfo.PlayerSafe || spawnInfo.Player.Calamity().ZoneAbyss || spawnInfo.Player.Calamity().ZoneSunkenSea)
                return 0f;
            return SpawnCondition.Underground.Chance * 0.02f;
        }

        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 0.35f, 0f, 0.15f);

            // Stuck too long (ai[3]): it forgets the player and turns around, like Terraria's walkers.
            const int Bored = 60;
            bool turning = NPC.velocity.Y == 0f && ((NPC.velocity.X > 0f && NPC.direction < 0) || (NPC.velocity.X < 0f && NPC.direction > 0));
            if (NPC.position.X == NPC.oldPosition.X || NPC.ai[3] >= Bored || turning)
                NPC.ai[3]++;
            else if (Math.Abs(NPC.velocity.X) > 0.9f && NPC.ai[3] > 0f)
                NPC.ai[3]--;
            if (NPC.ai[3] > Bored * 10 || NPC.justHit)
                NPC.ai[3] = 0f;
            if (NPC.ai[3] == Bored)
                NPC.netUpdate = true;
            if (NPC.ai[3] < Bored)
                NPC.TargetClosest(true);
            else if (NPC.velocity.X == 0f && NPC.velocity.Y == 0f && ++NPC.ai[0] >= 2f)
            {
                NPC.direction *= -1;
                NPC.spriteDirection = NPC.direction;
                NPC.ai[0] = 0f;
            }
            if (NPC.direction == 0)
                NPC.direction = 1;

            // Speed and acceleration that grow with the distance to the player.
            float distance = Vector2.Distance(Main.player[NPC.target].Center, NPC.Center);
            float max = 1.2f + distance * 0.005f;
            float accel = 0.12f + distance * 0.0005f;
            if (CalamityWorld.death)
            {
                max *= 1.5f;
                accel *= 1.5f;
            }
            if (Math.Abs(NPC.velocity.X) > max)
            {
                if (NPC.velocity.Y == 0f)
                    NPC.velocity *= 0.7f;
            }
            else
                NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X + accel * NPC.direction, -max, max);

            Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);

            // Jump in front of a wall (height depending on the blocks in front of it).
            if (NPC.velocity.Y == 0f && NPC.collideX)
            {
                int x = (int)((NPC.Center.X + 15f * NPC.direction) / 16f);
                int y = (int)((NPC.position.Y + NPC.height - 15f) / 16f);
                bool solid(int i, int j) => WorldGen.InWorld(i, j) && Main.tile[i, j].HasUnactuatedTile && Main.tileSolid[Main.tile[i, j].TileType];
                NPC.velocity.Y = solid(x, y - 2) ? -8f : solid(x, y - 1) ? -6f : -5f;
                NPC.netUpdate = true;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (NPC.velocity.Y == 0f)
                NPC.spriteDirection = NPC.direction;
            if (NPC.velocity.Y != 0f || NPC.velocity.X == 0f)
            {
                NPC.frameCounter = 0.0;
                NPC.frame.Y = 0;
                return;
            }
            NPC.frameCounter += Math.Abs(NPC.velocity.X);
            if (NPC.frameCounter > 6.0)
            {
                NPC.frameCounter = 0.0;
                NPC.frame.Y += frameHeight;
            }
            if (NPC.frame.Y > frameHeight * 3)
                NPC.frame.Y = 0;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<WarCleave>(), 120);

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 25 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.ShadowbeamStaff, hit.HitDirection, -1f);
        }
    }
}
