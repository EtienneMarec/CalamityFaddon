using CalamityFandom.Content.Items.Lot1201b;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Mounts
{
    /// <summary>
    /// Wiki : Flame Cube.txt — forme exhumée de l'Exo Box (Exhume, Brimstone Locus : déjà déclaré dans WikiTools1130).
    /// Invoque le Brimthrone, chaise volante comme l'UFO du Cosmic Car Key : 51 mph horizontalement et verticalement, 62 mph
    /// au plus en diagonale ; « Exo Chair Speed Up » maintenue : la vitesse monte de façon exponentielle, sans plafond ;
    /// toucher un bloc au-delà de 80 mph tue le joueur.
    /// [choix] Speed Up : × 1,02 par image (≈ 80 mph après 0,4 s), retour à la normale à × 0,95 quand on lâche.
    /// [technique] 1 pixel par image ≈ 5,11 mph : 51 mph = 10, 62 mph = 12,1, 80 mph = 15,65 ; vitesse limitée à 200 px par
    /// image (≈ 1 000 mph) pour que le jeu suive ; le crash est vérifié sur tout le trajet de l'image (pas de traversée).
    /// </summary>
    public class FlameCube : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 34;
            Item.useTime = Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(platinum: 1);
            Item.UseSound = SoundID.Item79;
            Item.mountType = ModContent.MountType<BrimthroneMount>();
        }
    }

    public class BrimthroneBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<BrimthroneMount>(), player);
            player.buffTime[buffIndex] = 10;
        }
    }

    public class BrimthroneMount : ModMount
    {
        public const float AxisSpeed = 10f;      // 51 mph
        public const float NormalMax = 12.1f;    // 62 mph
        public const float CrashSpeed = 15.65f;  // 80 mph
        public const float HardCap = 200f;

        public override void SetStaticDefaults()
        {
            MountData.buff = ModContent.BuffType<BrimthroneBuff>();
            MountData.heightBoost = 14;
            MountData.fallDamage = 0f;
            MountData.runSpeed = AxisSpeed;
            MountData.dashSpeed = AxisSpeed;
            MountData.acceleration = 1f;
            MountData.flightTimeMax = int.MaxValue;
            MountData.fatigueMax = int.MaxValue;
            MountData.jumpHeight = 10;
            MountData.jumpSpeed = AxisSpeed;
            MountData.blockExtraJumps = true;
            MountData.usesHover = true;
            MountData.totalFrames = 1;
            MountData.playerYOffsets = new[] { 14 };
            MountData.xOffset = 0;
            MountData.yOffset = -6;
            MountData.playerHeadOffset = 14;
            MountData.bodyFrame = 3;
            MountData.standingFrameCount = 1;
            MountData.standingFrameDelay = 12;
            MountData.runningFrameCount = 1;
            MountData.runningFrameDelay = 12;
            MountData.flyingFrameCount = 1;
            MountData.flyingFrameDelay = 12;
            MountData.inAirFrameCount = 1;
            MountData.inAirFrameDelay = 12;
            MountData.idleFrameCount = 1;
            MountData.idleFrameDelay = 12;
            MountData.idleFrameLoop = true;
            MountData.swimFrameCount = 1;
            MountData.swimFrameDelay = 12;
            if (!Main.dedServ)
            {
                MountData.textureWidth = MountData.backTexture.Width();
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }

        public override void UpdateEffects(Player player)
        {
            var state = player.GetModPlayer<BrimthronePlayer>();
            if (PlagueThroneMount.SpeedUp?.Current == true && player.whoAmI == Main.myPlayer)
                state.Boost = System.Math.Min(state.Boost * 1.02f, HardCap / AxisSpeed);
            else
                state.Boost = System.Math.Max(1f, state.Boost * 0.95f);

            Vector2 want = Vector2.Zero;
            if (player.controlLeft) want.X -= 1f;
            if (player.controlRight) want.X += 1f;
            if (player.controlUp || player.controlJump) want.Y -= 1f;
            if (player.controlDown) want.Y += 1f;
            Vector2 target = want * AxisSpeed * state.Boost;
            float max = NormalMax * state.Boost;
            if (target.Length() > max)
                target = Vector2.Normalize(target) * max;
            player.velocity = Vector2.Lerp(player.velocity, target, 0.35f);
            player.gravity = 0f;
            player.maxFallSpeed = System.Math.Max(AxisSpeed, player.velocity.Length());
            player.noFallDmg = true;

            // Crash : un bloc sur le trajet de cette image au-delà de 80 mph
            if (player.whoAmI == Main.myPlayer && player.velocity.Length() > CrashSpeed && Blocked(player))
            {
                state.Boost = 1f;
                player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.FlameCube.Crash", player.name)), 9999, 0);
                return;
            }
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(player.Bottom + new Vector2(Main.rand.NextFloat(-8f, 8f), 10f), DustID.Torch, -player.velocity * 0.1f + new Vector2(0f, 2f), 0, default, 1.3f).noGravity = true;
        }

        private static bool Blocked(Player player)
        {
            float length = player.velocity.Length();
            int steps = System.Math.Max(1, (int)(length / 8f));
            for (int i = 1; i <= steps; i++)
            {
                Vector2 pos = player.position + player.velocity * (i / (float)steps);
                if (Collision.SolidCollision(pos, player.width, player.height))
                    return true;
            }
            return false;
        }
    }

    public class BrimthronePlayer : ModPlayer
    {
        public float Boost = 1f;

        public override void ResetEffects()
        {
            if (!Player.mount.Active || Player.mount.Type != ModContent.MountType<BrimthroneMount>())
                Boost = 1f;
        }
    }
}
