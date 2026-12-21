using System;
using System.IO;
using CalamityFandom.Common.Taming;
using CalamityFandom.Content.NPCs.Inventors;
using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Content.NPCs.Sigmund
{
    /// <summary>
    /// Wiki: Sigmund.txt — post-Moon Lord boss, summoned by the Kos Fragment in the Underworld: walks toward the player
    /// (contact, Whispering Death 7 s) and jumps to reach them. 297,000 / 475,200 / 570,240 HP, 60 defense; immune to
    /// Confused, Pearl Aura and Whispering Death; Steel Kunai: 90% of damage. Loot from the page (WikiLoot).
    /// [choix] 150 contact damage (not in the page), speed 6; Death = Revengeance value. Fixed image from the wiki.
    /// Taming [choix, to be validated]: stay 90 s within 20 blocks of it without hitting it (60 s in Calamity++).
    /// </summary>
    [AutoloadBossHead]
    public class Sigmund : ModNPC
    {
        public const string TamingKey = "Sigmund";
        private int lastHurt = 9999;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<WhisperingDeath>()] = true;
            if (ModContent.TryFind<ModBuff>("CalamityMod", "PearlAura", out var pearl))
                NPCID.Sets.SpecificDebuffImmunity[Type][pearl.Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            NPC.width = 70;
            NPC.height = 170;
            NPC.lifeMax = 297000;
            NPC.damage = 150;
            NPC.defense = 60;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            NPC.HitSound = SoundID.NPCHit49;
            NPC.DeathSound = SoundID.NPCDeath51;
            NPC.value = Item.buyPrice(gold: 35) / 5;
            NPC.npcSlots = 10f;
            if (!Main.dedServ)
                Music = MusicID.Boss4;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
            => NPC.lifeMax = (int)(InventorBase.Dv(297000, 475200, 570240, 570240) * balance);

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Sigmund.Bestiary"),
            });
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player target = Main.player[NPC.target];
            if (!target.active || target.dead || NPC.Distance(target.Center) > 6000f)
            {
                NPC.EncourageDespawn(10);
                NPC.velocity.X *= 0.9f;
                return;
            }
            lastHurt++;
            // Taming: the player stays near it without hitting it
            if (Main.netMode != NetmodeID.MultiplayerClient && lastHurt > 300 && NPC.Distance(target.Center) < 20 * 16f && Main.GameUpdateCount % 60 == 0)
                TamingSystem.AddProgress(TamingKey, 1f);
            int dir = Math.Sign(target.Center.X - NPC.Center.X);
            NPC.direction = NPC.spriteDirection = dir == 0 ? NPC.direction : dir;
            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, dir * 6f, 0.08f);
            bool onGround = NPC.velocity.Y == 0f;
            if (onGround && Main.netMode != NetmodeID.MultiplayerClient)
            {
                float dy = NPC.Bottom.Y - target.Bottom.Y;
                if (dy > 4 * 16f || NPC.collideX)
                {
                    NPC.velocity.Y = -Math.Min(20f, (float)Math.Sqrt(2f * 0.3f * Math.Max(dy, 6 * 16f)) + 2f);
                    NPC.netUpdate = true;
                }
            }
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, 0f, -1f, 150, default, 1f).noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) => target.AddBuff(ModContent.BuffType<WhisperingDeath>(), 7 * 60);

        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            int kunai = Common.WikiData.WikiRecipes.ResolveItem("Steel Kunai");
            if (kunai > 0 && projectile.type == ContentSamples.ItemsByType[kunai].shoot)
                modifiers.FinalDamage *= 0.9f;
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => lastHurt = 0;

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => lastHurt = 0;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            spriteBatch.Draw(tex, NPC.Bottom - screenPos + new Vector2(0f, 4f), null, drawColor, 0f, new Vector2(tex.Width / 2f, tex.Height), 1f,
                NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }

        public override void OnKill()
        {
            if (!TamingSystem.TamingNow)
                SigmundSystem.Downed = true;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void BossLoot(ref string name, ref int potionType) => potionType = ModContent.ItemType<CalamityMod.Items.Potions.SupremeHealingPotion>();

        // Expert item listed under the bag line of the infobox ("In Revengeance Mode only"), which WikiLoot does not read
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            var expert = new LeadingConditionRule(new Conditions.IsExpert());
            expert.OnSuccess(ItemDropRule.ByCondition(DropHelper.If(() => CalamityMod.World.CalamityWorld.revenge, true, "In Revengeance Mode"),
                ModContent.ItemType<Items.PermanentBoosters.EverInk>()));
            npcLoot.Add(expert);
            Common.WikiData.WikiLoot.Keep.Add(expert); // kept in Full Fandom (WikiLoot removes the drops missing from the infobox)
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 60 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, hit.HitDirection * 2f, -2f);
        }
    }

    public class SigmundSystem : ModSystem
    {
        public static bool Downed;

        public override void ClearWorld() => Downed = false;

        public override void SaveWorldData(TagCompound tag)
        {
            if (Downed)
                tag["downedSigmund"] = true;
        }

        public override void LoadWorldData(TagCompound tag) => Downed = tag.ContainsKey("downedSigmund");
        public override void NetSend(BinaryWriter writer) => writer.Write(Downed);
        public override void NetReceive(BinaryReader reader) => Downed = reader.ReadBoolean();
    }
}
