using CalamityMod.Systems.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Debug
{
    /// <summary>
    /// Test dummy: huge HP pool, motionless, harmless, neutral to all elements. It regenerates
    /// before dying and shows Calamity's debuffs above it like a boss. Placed with FandomDummySpawner.
    /// </summary>
    public class FandomTestDummy : ModNPC
    {
        public const int Life = 1_000_000;

        public override string Texture => $"Terraria/Images/NPC_{NPCID.TargetDummy}";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.TargetDummy];
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            CalamityNPCSets.ForceDrawDebuffDisplay[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 36;
            NPC.height = 96;
            NPC.lifeMax = Life;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit15;
            NPC.value = 0f;
            NPC.npcSlots = 0f;
        }

        // No Expert/Revengeance scaling: always 1 million HP
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.lifeMax = Life;

        public override void AI()
        {
            NPC.velocity = Vector2.Zero;
            NPC.timeLeft = 2;
            // Regenerates before dying: it's a damage sponge, not a target to kill
            if (NPC.life < Life / 10)
            {
                NPC.life = NPC.lifeMax;
                NPC.HealEffect(NPC.lifeMax);
                NPC.netUpdate = true;
            }
        }

        public override bool CheckActive() => false;

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        // No forced "true" here: it would bypass immunity after a hit (a thrust hit 4 times per pass)

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            // Vanilla image stretched over the hitbox, standing on the ground: scaling through NPC.scale left it half
            // the size of the hitbox
            Texture2D texture = TextureAssets.Npc[Type].Value;
            Rectangle frame = NPC.frame.Height > 0 ? NPC.frame : texture.Frame(1, Main.npcFrameCount[Type]);
            float scale = NPC.height / (float)frame.Height;
            Vector2 origin = new(frame.Width / 2f, frame.Height);
            spriteBatch.Draw(texture, NPC.Bottom - screenPos + new Vector2(0f, NPC.gfxOffY), frame, NPC.GetAlpha(drawColor), 0f, origin,
                scale, NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }
    }

    /// <summary>Debug item: left click = places a dummy at the cursor, right click = removes all dummies.</summary>
    public class FandomDummySpawner : ModItem
    {
        public override string Texture => $"Terraria/Images/Item_{ItemID.TargetDummy}";

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 36;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = Item.useTime = 20;
            Item.rare = ItemRarityID.Quest;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool? UseItem(Player player)
        {
            // NPC creation/removal: only where the world is simulated (single player or server)
            if (player.whoAmI != Main.myPlayer || Main.netMode == NetmodeID.MultiplayerClient)
                return true;
            int type = ModContent.NPCType<FandomTestDummy>();
            if (player.altFunctionUse == 2)
            {
                foreach (var npc in Main.ActiveNPCs)
                    if (npc.type == type)
                        npc.active = false;
                return true;
            }
            NPC.NewNPC(player.GetSource_ItemUse(Item), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, type);
            return true;
        }
    }
}
