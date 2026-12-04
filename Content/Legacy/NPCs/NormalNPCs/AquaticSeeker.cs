// Adapté de Calamity Mod (version du 27/05/2022, e90d7450ed), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.Buffs.StatDebuffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.Legacy.NPCs.NormalNPCs
{
    /// <summary>
    /// Wiki : Aquatic Seeker.txt — petit ver du Sulphurous Sea (retiré de Calamity le 11/06/2022, avant 2.0.1.005 ; il
    /// existait encore comme ennemi générique volant). Tête, 3 corps et une queue ; IA de 2022 (vole vers le joueur à
    /// travers les blocs, trois fois plus vite en Hardmode). Stats des infobox de segments : 69 / 264 PV (vie commune),
    /// tête 20 (+25 % par difficulté) Venom et Bleeding 2 s, corps 15 / 30, queue 5 / 10 ; défense 5 / 10 / 20 ;
    /// 5 pièces d'argent ; immunisé à Confused, Kami Flu, Irradiated et Sulphuric Poisoning. Bannière : celle du mod.
    /// [choix] Apparition de 2022 gardée : dans l'eau du Sulphurous Sea, poids 0,01, un seul à la fois. Pas de gore (les
    /// morceaux de 2022 ne sont pas repris) : du sang seulement.
    /// </summary>
    public class AquaticSeekerHead : ModNPC
    {
        public const int BodyCount = 3;
        private bool tailSpawned;

        public static void Immunities(int type)
        {
            foreach (int buff in new[] { BuffID.Confused, ModContent.BuffType<KamiFlu>(), ModContent.BuffType<Irradiated>(), ModContent.BuffType<SulphuricPoisoning>() })
                NPCID.Sets.SpecificDebuffImmunity[type][buff] = true;
        }

        public override void SetStaticDefaults() => Immunities(Type);

        public override void SetDefaults()
        {
            global::CalamityFandom.Content.Items.WikiBannerItem.Apply(this, "Aquatic Seeker");
            NPC.damage = 20;
            NPC.width = 22;
            NPC.height = 28;
            NPC.defense = 5;
            NPC.lifeMax = 69;
            NPC.aiStyle = -1;
            AIType = -1;
            NPC.knockBackResist = 0f;
            NPC.value = 500f;
            NPC.behindTiles = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.netAlways = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(69, 264, 264, 264);
            NPC.damage = Dv.Dv(20, 25, 30, 35);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean);

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target == Main.maxPlayers || Main.player[NPC.target].dead)
                NPC.TargetClosest(true);
            if (Main.netMode != NetmodeID.MultiplayerClient && !tailSpawned && NPC.ai[0] == 0f)
            {
                int previous = NPC.whoAmI;
                for (int i = 0; i <= BodyCount; i++)
                {
                    int type = i < BodyCount ? ModContent.NPCType<AquaticSeekerBody>() : ModContent.NPCType<AquaticSeekerTail>();
                    int segment = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI);
                    Main.npc[segment].realLife = NPC.whoAmI;
                    Main.npc[segment].ai[2] = NPC.whoAmI;
                    Main.npc[segment].ai[1] = previous;
                    Main.npc[previous].ai[0] = segment;
                    NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, segment);
                    previous = segment;
                }
                tailSpawned = true;
            }
            if (NPC.velocity.X < 0f)
                NPC.spriteDirection = 1;
            else if (NPC.velocity.X > 0f)
                NPC.spriteDirection = -1;
            if (Main.player[NPC.target].dead)
                NPC.TargetClosest(false);
            NPC.alpha = Math.Max(0, NPC.alpha - 42);
            Player target = Main.player[NPC.target];
            if (Vector2.Distance(target.Center, NPC.Center) > 5600f)
                NPC.active = false;

            float speed = 3f * (Main.hardMode ? 3f : 1f);
            float turn = 0.05f * (Main.hardMode ? 3f : 1f);
            Vector2 center = NPC.Center;
            float tx = target.Center.X, ty = target.Center.Y;
            // Loin du joueur : vise au-dessus de lui et le dépasse pour revenir en boucle
            if ((target.Center - NPC.Center).Length() > 200f)
            {
                ty -= 160f;
                if (Math.Abs(NPC.Center.X - target.Center.X) < 250f)
                    tx = target.Center.X + (NPC.velocity.X > 0f ? 300f : -300f);
            }
            float max = speed * 1.3f, min = speed * 0.7f, current = NPC.velocity.Length();
            if (current > 0f)
            {
                if (current > max)
                    NPC.velocity = Vector2.Normalize(NPC.velocity) * max;
                else if (current < min)
                    NPC.velocity = Vector2.Normalize(NPC.velocity) * min;
            }
            tx = (int)(tx / 16f) * 16 - (int)(center.X / 16f) * 16;
            ty = (int)(ty / 16f) * 16 - (int)(center.Y / 16f) * 16;
            float dist = (float)Math.Sqrt(tx * tx + ty * ty);
            float absX = Math.Abs(tx), absY = Math.Abs(ty);
            float scale = speed / Math.Max(dist, 1f);
            tx *= scale;
            ty *= scale;
            if ((NPC.velocity.X > 0f && tx > 0f) || (NPC.velocity.X < 0f && tx < 0f) || (NPC.velocity.Y > 0f && ty > 0f) || (NPC.velocity.Y < 0f && ty < 0f))
            {
                NPC.velocity.X += NPC.velocity.X < tx ? turn : NPC.velocity.X > tx ? -turn : 0f;
                NPC.velocity.Y += NPC.velocity.Y < ty ? turn : NPC.velocity.Y > ty ? -turn : 0f;
                if (Math.Abs(ty) < speed * 0.2f && ((NPC.velocity.X > 0f && tx < 0f) || (NPC.velocity.X < 0f && tx > 0f)))
                    NPC.velocity.Y += NPC.velocity.Y > 0f ? turn * 2f : -turn * 2f;
                if (Math.Abs(tx) < speed * 0.2f && ((NPC.velocity.Y > 0f && ty < 0f) || (NPC.velocity.Y < 0f && ty > 0f)))
                    NPC.velocity.X += NPC.velocity.X > 0f ? turn * 2f : -turn * 2f;
            }
            else if (absX > absY)
            {
                NPC.velocity.X += NPC.velocity.X < tx ? turn * 1.1f : NPC.velocity.X > tx ? -turn * 1.1f : 0f;
                if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < speed * 0.5f)
                    NPC.velocity.Y += NPC.velocity.Y > 0f ? turn : -turn;
            }
            else
            {
                NPC.velocity.Y += NPC.velocity.Y < ty ? turn * 1.1f : NPC.velocity.Y > ty ? -turn * 1.1f : 0f;
                if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < speed * 0.5f)
                    NPC.velocity.X += NPC.velocity.X > 0f ? turn : -turn;
            }
            NPC.rotation = (float)Math.Atan2(NPC.velocity.Y, NPC.velocity.X) + MathHelper.PiOver2;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => !spawnInfo.PlayerSafe && spawnInfo.Player.Calamity().ZoneSulphur && spawnInfo.Water && !NPC.AnyNPCs(Type) ? 0.01f : 0f;

        public override void HitEffect(NPC.HitInfo hit) => AquaticSeekerSegment.Blood(NPC, hit);

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Venom, 120);
            target.AddBuff(BuffID.Bleeding, 120);
        }
    }

    /// <summary>Segment de l'Aquatic Seeker (corps et queue de 2022 : même code, stats différentes) ; suit le segment précédent.</summary>
    public abstract class AquaticSeekerSegment : ModNPC
    {
        protected abstract int Height { get; }
        protected abstract int Defense { get; }
        protected abstract int DamageNormal { get; }

        public static void Blood(NPC npc, NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int k = 0; k < (npc.life <= 0 ? 13 : 3); k++)
                Dust.NewDust(npc.position, npc.width, npc.height, DustID.Blood, hit.HitDirection, -1f);
        }

        public override void SetStaticDefaults()
        {
            AquaticSeekerHead.Immunities(Type);
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
        }

        public override void SetDefaults()
        {
            global::CalamityFandom.Content.Items.WikiBannerItem.Apply(this, "Aquatic Seeker", ModContent.NPCType<AquaticSeekerHead>());
            NPC.damage = DamageNormal;
            NPC.width = 16;
            NPC.height = Height;
            NPC.defense = Defense;
            NPC.lifeMax = 69;
            NPC.aiStyle = -1;
            AIType = -1;
            NPC.knockBackResist = 0f;
            NPC.alpha = 255;
            NPC.behindTiles = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.netAlways = true;
            NPC.dontCountMe = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(69, 264, 264, 264);
            NPC.damage = Dv.Dv(DamageNormal, DamageNormal * 2, DamageNormal * 2, DamageNormal * 2);
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;

        public override bool CheckActive() => false;

        public override void HitEffect(NPC.HitInfo hit) => Blood(NPC, hit);

        public override void AI()
        {
            if (NPC.ai[2] > 0f)
                NPC.realLife = (int)NPC.ai[2];
            if (NPC.target < 0 || NPC.target == Main.maxPlayers || Main.player[NPC.target].dead)
                NPC.TargetClosest(true);
            // La tête ou le segment précédent a disparu : il meurt aussi
            int previous = (int)NPC.ai[1];
            if (!NPC.AnyNPCs(ModContent.NPCType<AquaticSeekerHead>()) || previous <= 0 || previous >= Main.maxNPCs
                || !Main.npc[previous].active || Main.npc[previous].life <= 0)
            {
                NPC.life = 0;
                NPC.HitEffect();
                NPC.checkDead();
                NPC.active = false;
                return;
            }
            NPC ahead = Main.npc[previous];
            if (ahead.alpha < 128)
                NPC.alpha = Math.Max(0, NPC.alpha - 42);
            Vector2 offset = ahead.Center - NPC.Center;
            NPC.rotation = (float)Math.Atan2(offset.Y, offset.X) + MathHelper.PiOver2;
            float length = offset.Length();
            if (length > 0f)
                NPC.position += offset * ((length - NPC.width) / length);
            NPC.velocity = Vector2.Zero;
            if (offset.X < 0f)
                NPC.spriteDirection = 1;
            else if (offset.X > 0f)
                NPC.spriteDirection = -1;
        }
    }

    public class AquaticSeekerBody : AquaticSeekerSegment
    {
        protected override int Height => 16;
        protected override int Defense => 10;
        protected override int DamageNormal => 15;
    }

    public class AquaticSeekerTail : AquaticSeekerSegment
    {
        protected override int Height => 22;
        protected override int Defense => 20;
        protected override int DamageNormal => 5;
    }
}
