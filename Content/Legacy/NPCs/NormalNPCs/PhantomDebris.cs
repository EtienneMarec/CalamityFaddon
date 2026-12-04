// Adapté de Calamity Mod (version du 11/06/2022, 82427fa2a0), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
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
    /// Wiki : Phantom Debris.txt — pierre fantôme des cavernes (retirée de Calamity le 11/06/2022, avant 2.0.1.005 ; elle
    /// existait encore comme ennemi générique). IA de 2022 : marche vers le joueur, très vite de loin et de plus en plus
    /// lentement en approchant (vitesse 1,2 + 0,005 × distance, ×1,5 en Death), lueur magenta. Stats de la page :
    /// 120 / 240 PV et 30 / 60 de contact avant le Moon Lord, 1600 / 3200 et 60 / 120 après ; 20 défense, 10 % de DR,
    /// insensible au recul, 2 pièces d'argent, War Cleave 2 s, immunisée à Kami Flu. Butin (Ancient Bone Dust, Phantoplasm
    /// après le Moon Lord) et éléments : WikiLoot et ElementData, par le nom. Bannière : celle du mod.
    /// [choix] Apparition de 2022 gardée : Underground et Cavern en Hardmode, 2 % du poids de base, hors Abyss et Sunken
    /// Sea. IA condensée (montée des marches par Collision.StepUp, sauts devant un mur) ; le code d'ouverture des portes de
    /// 2022 ne servait jamais et n'est pas repris.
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

            // Bloquée trop longtemps (ai[3]) : elle oublie le joueur et fait demi-tour, comme les marcheurs de Terraria.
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

            // Vitesse et accélération qui grandissent avec la distance au joueur.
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

            // Saut devant un mur (hauteur selon les blocs devant elle).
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
