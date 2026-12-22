using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.Lot1203
{
    /// <summary>
    /// Wiki: Gem Devourer.txt — mini-boss near the Shimmer (13% chance), 550 / 880 / 1220 HP (classic / Expert /
    /// "Legendary" = Master). Dashes at the player then back (15 damage), gems shot at the player (25 damage);
    /// drops the Gem Sword.
    /// [choix] Only one at a time; "13%" = share of spawns near the Shimmer (Terraria's Shimmer biome); rigid
    /// body (the wiki image is in one piece) turned in the direction of movement; 3 volleys of 3 gems; fixed damage in
    /// all difficulties (the page gives only one); Gem Sword at 100%; defense 10, value 2 gold.
    /// </summary>
    public class GemDevourer : ModNPC
    {
        public static readonly int[] Gems = { ItemID.Amethyst, ItemID.Topaz, ItemID.Sapphire, ItemID.Emerald, ItemID.Ruby, ItemID.Diamond, ItemID.Amber };

        private ref float State => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];

        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailCacheLength[Type] = 5;
            NPCID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 90;
            NPC.height = 50;
            NPC.lifeMax = 550;
            NPC.damage = 15;
            NPC.defense = 10;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.value = Item.buyPrice(gold: 2);
            NPC.rarity = 2;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)((Main.masterMode ? 1220 : Main.expertMode ? 880 : 550) * balance);
            NPC.damage = 15;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
                new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.GemDevourer.Bestiary"),
            });
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!spawnInfo.Player.ZoneShimmer || NPC.AnyNPCs(Type))
                return 0f;
            // 13% of spawns: weight = 0.13 / 0.87 of the others' (an enemy's base weight is 1)
            return 0.15f;
        }

        public override void AI()
        {
            NPC.TargetClosest();
            Player p = Main.player[NPC.target];
            if (p.dead || !p.active)
            {
                NPC.velocity.Y -= 0.3f;
                NPC.EncourageDespawn(30);
                return;
            }
            Timer++;
            switch ((int)State)
            {
                case 0: // circles the player
                    Vector2 spot = p.Center + (Timer * 0.03f).ToRotationVector2() * 260f;
                    NPC.velocity = Vector2.Lerp(NPC.velocity, (spot - NPC.Center) * 0.05f, 0.1f);
                    if (Timer >= 120)
                        Switch(Main.rand.NextBool() ? 1 : 3, p);
                    break;
                case 1: // dash
                    if (Timer == 1)
                    {
                        NPC.localAI[0] = NPC.Center.X;
                        NPC.localAI[1] = NPC.Center.Y;
                        NPC.velocity = NPC.SafeDirectionTo(p.Center) * 15f;
                        SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.4f }, NPC.Center);
                    }
                    if (Timer >= 32)
                        Switch(2, p);
                    break;
                case 2: // retour
                    Vector2 back = new(NPC.localAI[0], NPC.localAI[1]);
                    NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(back) * 13f, 0.15f);
                    if (Timer >= 32 || NPC.Distance(back) < 30f)
                        Switch(0, p);
                    break;
                case 3: // gemmes
                    NPC.velocity *= 0.92f;
                    if (Timer % 30 == 10 && Main.netMode != NetmodeID.MultiplayerClient)
                        for (int i = -1; i <= 1; i++)
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.SafeDirectionTo(p.Center).RotatedBy(i * 0.2f) * 9f,
                                ModContent.ProjectileType<GemDevourerGem>(), Inventors.InventorBase.ProjDamage(25, 25, 25, 25), 0f, Main.myPlayer, Main.rand.Next(Gems));
                    if (Timer >= 100)
                        Switch(0, p);
                    break;
            }
            NPC.rotation = NPC.velocity.Length() > 0.5f ? NPC.velocity.ToRotation() : NPC.rotation;
            Lighting.AddLight(NPC.Center, 0.4f, 0.3f, 0.5f);
        }

        private void Switch(int state, Player p)
        {
            State = state;
            Timer = 0;
            NPC.netUpdate = true;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Weapons.Melee.GemSword>()));

        public override void HitEffect(NPC.HitInfo hit)
        {
            for (int i = 0; i < (NPC.life <= 0 ? 30 : 3); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GemDiamond + Main.rand.Next(6), hit.HitDirection, -1f);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            // The image faces right, head on the right: origin at the middle of the body
            Vector2 origin = new(tex.Width * 0.75f, tex.Height / 2f);
            bool left = System.Math.Abs(NPC.rotation) > MathHelper.PiOver2;
            spriteBatch.Draw(tex, NPC.Center - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, origin, 1f,
                left ? SpriteEffects.FlipVertically : SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Thrown gem (ai0: drawn item); also fired by the Gem Sword (friendly).</summary>
    public class GemDevourerGem : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Diamond;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            Projectile.rotation += 0.25f;
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GemDiamond, 0f, 0f, 100, default, 0.8f).noGravity = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int item = (int)Projectile.ai[0];
            if (item <= 0)
                item = ItemID.Diamond;
            Main.instance.LoadItem(item);
            Texture2D tex = TextureAssets.Item[item].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }
}
