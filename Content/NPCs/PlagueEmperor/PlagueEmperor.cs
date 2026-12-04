using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Lot du 04/12 (121) : Plague Emperor, mini-boss rare de la Jungle après le Moon Lord, avec ses Plague Seekers et Plague
// Bees (section Summons de la page). Butin et éléments : WikiLoot et ElementData, par le nom.

namespace CalamityFandom.Content.NPCs.PlagueEmperor
{
    /// <summary>
    /// Wiki : Plague Emperor.txt — mini-boss rare de la Jungle (Godseeker Mode = après le Moon Lord), contrepartie de la
    /// Plague du Yggdrasil Ent : 420 000 / 840 000 PV, 40 défense, 20 % de DR, aucun dégât de contact, immunisé à Confused,
    /// Poisoned et Plague. Immobile au début, il fait naître des Plague Seekers passifs qui attaquent les ennemis qui ne
    /// sont pas de la Peste dans un rayon de 10 blocs. Si le joueur entre dans ce rayon (ou le touche : « a stray
    /// projectile... may enrage it »), ses yeux s'allument : les Seekers foncent sur le joueur, il fait naître des Plague
    /// Bees et tire des roquettes de la Peste à tête chercheuse (140 / 280 dégâts) qui explosent à la mort ou au contact.
    /// [choix] 1 Seeker par seconde (10 au plus), 1 Bee toutes les 2,5 s (6 au plus), 1 roquette toutes les 1,7 s ;
    /// apparition : Jungle, poids 0,01, un seul à la fois ; il se calme si le joueur meurt ou s'éloigne de plus de 250 blocs.
    /// [technique] Roquettes : les PlagueHomingMissile de The Plaguebringer Goliath (Calamity), dégâts de la page ; yeux :
    /// le sprite repassé en vert lumineux qui pulse (le wiki n'a pas d'image des yeux allumés).
    /// </summary>
    public class PlagueEmperor : ModNPC
    {
        public const float Radius = 160f; // 10 blocs
        public bool Enraged => NPC.ai[0] == 1f;

        private static HashSet<int> plagueTypes;

        /// <summary>PNJ « de la Peste » que les Seekers n'attaquent pas : ceux-ci et les ennemis de la Peste de Calamity.</summary>
        public static bool IsPlague(int type)
        {
            if (plagueTypes == null)
            {
                plagueTypes = new HashSet<int> { ModContent.NPCType<PlagueEmperor>(), ModContent.NPCType<PlagueSeeker>(), ModContent.NPCType<PlagueBee>() };
                for (int t = NPCID.Count; t < NPCLoader.NPCCount; t++)
                {
                    ModNPC m = NPCLoader.GetNPC(t);
                    if (m != null && m.Mod.Name == "CalamityMod" && (m.GetType().Namespace ?? "").Contains("Plague"))
                        plagueTypes.Add(t);
                }
            }
            return plagueTypes.Contains(type);
        }

        public override void Unload() => plagueTypes = null;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Plague>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 180;
            NPC.height = 260;
            NPC.lifeMax = 420000;
            NPC.damage = 0;
            NPC.defense = 40;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(gold: 40);
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.Item14;
            NPC.rarity = 4;
            NPC.npcSlots = 5f;
            NPC.Calamity().DR = 0.2f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = Dv.Dv(420000, 840000, 840000, 840000);

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle);

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => NPC.downedMoonlord && spawnInfo.Player.ZoneJungle && !spawnInfo.PlayerSafe && !spawnInfo.Water && !NPC.AnyNPCs(Type) ? 0.01f : 0f;

        private void Enrage()
        {
            if (Enraged)
                return;
            NPC.ai[0] = 1f;
            NPC.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => Enrage();

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => Enrage();

        private int Count(int type) => Main.npc.Count(n => n.active && n.type == type && (int)n.ai[0] == NPC.whoAmI);

        public override void AI()
        {
            NPC.velocity.X = 0f;
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            Lighting.AddLight(NPC.Center, Enraged ? new Vector3(0.3f, 0.6f, 0.1f) : new Vector3(0.05f, 0.15f, 0.02f));

            if (!Enraged)
            {
                Rectangle zone = NPC.Hitbox;
                zone.Inflate((int)Radius, (int)Radius);
                if (target.active && !target.dead && zone.Intersects(target.Hitbox))
                    Enrage();
            }
            else if (!target.active || target.dead || target.Distance(NPC.Center) > 4000f)
            {
                NPC.ai[0] = 0f;
                NPC.netUpdate = true;
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            var source = NPC.GetSource_FromAI();
            if (++NPC.ai[1] >= 60f)
            {
                NPC.ai[1] = 0f;
                if (Count(ModContent.NPCType<PlagueSeeker>()) < 10)
                    NPC.NewNPC(source, (int)NPC.Center.X + Main.rand.Next(-60, 61), (int)NPC.Center.Y - 40, ModContent.NPCType<PlagueSeeker>(), 0, NPC.whoAmI);
            }
            if (!Enraged)
                return;
            if (++NPC.ai[2] >= 150f)
            {
                NPC.ai[2] = 0f;
                if (Count(ModContent.NPCType<PlagueBee>()) < 6)
                    NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.position.Y + 40, ModContent.NPCType<PlagueBee>(), 0, NPC.whoAmI);
            }
            if (++NPC.ai[3] >= 100f)
            {
                NPC.ai[3] = 0f;
                int rocket = NPC.NewNPC(source, (int)NPC.Center.X + Main.rand.Next(-50, 51), (int)NPC.position.Y + 20,
                    ModContent.NPCType<CalamityMod.NPCs.PlaguebringerGoliath.PlagueHomingMissile>());
                if (rocket < Main.maxNPCs)
                {
                    Main.npc[rocket].damage = Dv.Dv(140, 280, 280, 280);
                    Main.npc[rocket].velocity = new Vector2(Main.rand.NextFloat(-3f, 3f), -6f);
                    Main.npc[rocket].netUpdate = true;
                }
                SoundEngine.PlaySound(SoundID.Item10, NPC.Center);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Vector2 pos = NPC.Bottom - screenPos + new Vector2(0f, 4f);
            Vector2 origin = new Vector2(tex.Width / 2f, tex.Height);
            spriteBatch.Draw(tex, pos, null, NPC.GetAlpha(drawColor), 0f, origin, 1f, SpriteEffects.None, 0f);
            if (Enraged)
            {
                float pulse = 0.25f + 0.15f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f);
                spriteBatch.Draw(tex, pos, null, new Color(120, 255, 60, 0) * pulse, 0f, origin, 1f, SpriteEffects.None, 0f);
            }
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GreenBlood, hit.HitDirection * 2f, -1f);
        }
    }

    /// <summary>
    /// Wiki : Plague Emperor.txt (section Summons) — Plague Seeker : 100 PV, 50 / 100 dégâts, immunisé à tout, Plague 2 s.
    /// Passif : tourne autour de l'empereur et attaque les ennemis qui ne sont pas de la Peste dans son rayon ; empereur
    /// en colère : fonce en courbe sur le joueur. [choix] Passif : aucun dégât au joueur ; un ennemi touché prend les
    /// dégâts du Seeker et Plague 2 s (une fois par demi-seconde) ; il meurt avec l'empereur.
    /// </summary>
    public class PlagueSeeker : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = value;
        }

        public override void SetDefaults()
        {
            NPC.width = 12;
            NPC.height = 12;
            NPC.lifeMax = 100;
            NPC.damage = 50;
            NPC.defense = 0;
            NPC.knockBackResist = 1f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = 0f;
            NPC.npcSlots = 0f;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.damage = Dv.Dv(50, 100, 100, 100);

        public override void AI()
        {
            NPC owner = Main.npc[(int)NPC.ai[0]];
            if (!owner.active || owner.type != ModContent.NPCType<PlagueEmperor>())
            {
                NPC.life = 0;
                NPC.HitEffect();
                NPC.active = false;
                return;
            }
            if (NPC.localAI[0] == 0f)
                NPC.localAI[0] = NPC.damage; // dégâts du mode, gardés pour la colère
            var emperor = (PlagueEmperor)owner.ModNPC;
            if (emperor.Enraged)
            {
                NPC.damage = (int)NPC.localAI[0];
                Player target = Main.player[owner.target];
                Vector2 want = NPC.DirectionTo(target.Center) * 9f;
                NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.04f);
            }
            else
            {
                NPC.damage = 0;
                if (NPC.localAI[1] > 0f)
                    NPC.localAI[1]--;
                NPC prey = FindPrey(owner);
                Vector2 goal;
                if (prey != null)
                {
                    goal = prey.Center;
                    if (NPC.localAI[1] <= 0f && NPC.Hitbox.Intersects(prey.Hitbox) && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        prey.SimpleStrikeNPC((int)NPC.localAI[0], Math.Sign(prey.Center.X - NPC.Center.X));
                        prey.AddBuff(ModContent.BuffType<Plague>(), 120);
                        NPC.localAI[1] = 30f;
                    }
                }
                else
                {
                    float angle = Main.GlobalTimeWrappedHourly * 1.5f + NPC.whoAmI * 0.7f;
                    goal = owner.Center + angle.ToRotationVector2() * (owner.width * 0.5f + 40f);
                }
                Vector2 want = (goal - NPC.Center).SafeNormalize(Vector2.Zero) * 7f;
                NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.08f);
            }
            NPC.rotation = NPC.velocity.ToRotation();
        }

        private static NPC FindPrey(NPC owner)
        {
            Rectangle zone = owner.Hitbox;
            zone.Inflate((int)PlagueEmperor.Radius, (int)PlagueEmperor.Radius);
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.friendly || n.townNPC || n.dontTakeDamage || n.lifeMax <= 5 || PlagueEmperor.IsPlague(n.type) || !zone.Intersects(n.Hitbox))
                    continue;
                return n;
            }
            return null;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<Plague>(), 120);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, tex.Size() / 2f, 1.5f, SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>
    /// Wiki : Plague Emperor.txt (section Summons) — Plague Bee : 100 / 200 PV et dégâts, 0 défense, immunisée à Confused,
    /// Pearl Aura et Plague ; Plague 6 s au contact ; « plus forte mais plus lente » qu'un Seeker, et on peut la tuer.
    /// [choix] 5 px/image vers le joueur, virage doux ; elle continue sans l'empereur.
    /// </summary>
    public class PlagueBee : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 4;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<PearlAura>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<Plague>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 16;
            NPC.height = 16;
            NPC.lifeMax = 100;
            NPC.damage = 100;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = 0f;
            NPC.npcSlots = 0f;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath4;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = Dv.Dv(100, 200, 200, 200);
            NPC.damage = Dv.Dv(100, 200, 200, 200);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle);

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            Vector2 want = NPC.DirectionTo(target.Center) * 5f;
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.03f);
            NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
            if (target.dead && ++NPC.localAI[0] > 300f)
                NPC.active = false;
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 4)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<Plague>(), 360);

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(drawColor), 0f, NPC.frame.Size() / 2f, 1.6f,
                NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }
}
