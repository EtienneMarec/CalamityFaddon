using System;
using System.Linq;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

// Batch of 04/12 (122): Yggdrasil Ent, rare mini-boss of the Hallow and the Underworld after the Moon Lord. Loot and elements:
// WikiLoot and ElementData, by name.

namespace CalamityFandom.Content.NPCs.YggdrasilEnt
{
    /// <summary>
    /// Wiki: Yggdrasil Ent.txt — 38,000 / 76,000 HP, 20 defense, 10% DR, 180 contact damage, Holy Flames 2 s,
    /// immune to Confused, Poisoned and Holy Flames. Motionless; it attacks when hit or if the player has a Bloody
    /// Vein equipped: long thorns (roots, 120 / 240) come from random directions off screen toward the
    /// player. Below 50% life, it calls three Cracklings. Drops the Profaned Shard (WikiLoot).
    /// [choix] Spawn: Hallow or Underworld after the Moon Lord, weight 0.01, only one at a time. Bloody Vein: as for
    /// The Derellect (pet slot or inventory), within 100 blocks. One thorn every 0.75 s (0.5 s below
    /// 50%), 16 px/frame, Holy Flames 2 s too; it calms down if the player dies or moves more than 250 blocks away.
    /// [technique] Thorns: Terraria's Vilethorn textures tinted Pearlwood color (no image on the wiki).
    /// </summary>
    public class YggdrasilEnt : ModNPC
    {
        public bool Enraged => NPC.ai[0] == 1f;

        public static int ThornDamage => Dv.ProjDamage(120, 240, 240, 240);

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<HolyFlames>()] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 150;
            NPC.height = 210;
            NPC.lifeMax = 38000;
            NPC.damage = 180;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(gold: 60);
            NPC.HitSound = SoundID.NPCHit7;
            NPC.DeathSound = SoundID.NPCDeath5;
            NPC.rarity = 4;
            NPC.npcSlots = 5f;
            NPC.Calamity().DR = 0.1f;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = Dv.Dv(38000, 76000, 76000, 76000);

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow,
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
            });

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
            => NPC.downedMoonlord && (spawnInfo.Player.ZoneHallow || spawnInfo.Player.ZoneUnderworldHeight) && !spawnInfo.PlayerSafe
                && !spawnInfo.Water && !NPC.AnyNPCs(Type) ? 0.01f : 0f;

        private void Enrage()
        {
            if (Enraged)
                return;
            NPC.ai[0] = 1f;
            NPC.netUpdate = true;
            SoundEngine.PlaySound(SoundID.NPCHit43, NPC.Center);
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => Enrage();

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => Enrage();

        private static bool HasBloodyVein(Player player)
        {
            int vein = ModContent.ItemType<CalamityMod.Items.Pets.BloodyVein>();
            return player.HasItem(vein) || player.miscEquips.Any(i => i.type == vein);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);

        public override void AI()
        {
            NPC.velocity.X = 0f;
            NPC.TargetClosest(false);
            Player target = Main.player[NPC.target];
            if (!Enraged && target.active && !target.dead && target.Distance(NPC.Center) < 1600f && HasBloodyVein(target))
                Enrage();
            if (Enraged && (!target.active || target.dead || target.Distance(NPC.Center) > 4000f))
            {
                NPC.ai[0] = 0f;
                NPC.netUpdate = true;
            }
            if (!Enraged || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            bool low = NPC.life < NPC.lifeMax / 2;
            if (low && NPC.ai[2] == 0f)
            {
                NPC.ai[2] = 1f;
                for (int i = 0; i < 3; i++)
                    NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + (i - 1) * 80, (int)NPC.Center.Y, ModContent.NPCType<Crackling>(), 0, NPC.whoAmI + 1);
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }
            if (++NPC.ai[1] >= (low ? 30f : 45f))
            {
                NPC.ai[1] = 0f;
                Vector2 from = target.Center + Main.rand.NextVector2Unit() * 1100f;
                Vector2 velocity = (target.Center - from).SafeNormalize(Vector2.UnitY) * 16f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), from, velocity, ModContent.ProjectileType<EntThorn>(), ThornDamage, 0f, Main.myPlayer);
                SoundEngine.PlaySound(SoundID.NPCHit43 with { Volume = 0.6f }, target.Center);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Bottom - screenPos + new Vector2(0f, 4f), null, NPC.GetAlpha(drawColor), 0f,
                new Vector2(tex.Width / 2f, tex.Height), 1f, SpriteEffects.None, 0f);
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 50 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Pearlwood, hit.HitDirection * 2f, -1f);
        }
    }

    /// <summary>Yggdrasil Ent thorn (root): long, goes through blocks, hurts along its whole length; Holy Flames 2 s.</summary>
    public class EntThorn : ModProjectile
    {
        private const int Segments = 9;
        private const float Spacing = 26f;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.VilethornTip;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 150;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.Pearlwood, -Projectile.velocity * 0.1f).noGravity = true;
        }

        private Vector2 Tail => Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * Spacing * Segments;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Tail, Projectile.Center, 16f, ref _);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tip = TextureAssets.Projectile[Type].Value;
            Main.instance.LoadProjectile(ProjectileID.VilethornBase);
            Texture2D body = TextureAssets.Projectile[ProjectileID.VilethornBase].Value;
            Color tint = new Color(255, 225, 190).MultiplyRGB(lightColor);
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitY);
            for (int i = Segments; i >= 1; i--)
            {
                Vector2 pos = Projectile.Center - dir * Spacing * i - Main.screenPosition;
                Main.EntitySpriteDraw(body, pos, null, tint, Projectile.rotation, body.Size() / 2f, 1f, SpriteEffects.None);
            }
            Main.EntitySpriteDraw(tip, Projectile.Center - Main.screenPosition, null, tint, Projectile.rotation, tip.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }
}
