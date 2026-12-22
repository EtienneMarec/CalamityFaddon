using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.TheCauldron
{
    /// <summary>
    /// Infernal: "Losing life" (The Cauldron.txt, 1 s with Molten Spray; no page). [choix] 10 life per second, icon: Molten.png.
    /// </summary>
    public class Infernal : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/NPCs/TheCauldron/Infernal";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex) => player.GetModPlayer<InfernalPlayer>().Burning = true;

        public override void Update(NPC npc, ref int buffIndex)
        {
            if (Main.rand.NextBool(3))
                Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Lava, 0f, -1f, 0, default, 1.3f).noGravity = true;
        }
    }

    public class InfernalPlayer : ModPlayer
    {
        public bool Burning;

        public override void ResetEffects() => Burning = false;

        public override void UpdateBadLifeRegen()
        {
            if (!Burning)
                return;
            if (Player.lifeRegen > 0)
                Player.lifeRegen = 0;
            Player.lifeRegenTime = 0;
            Player.lifeRegen -= 20;
        }
    }

    /// <summary>The weapons of the boss inflict it too: 10 life per second to enemies.</summary>
    public class InfernalNPC : GlobalNPC
    {
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (!npc.HasBuff<Infernal>())
                return;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            npc.lifeRegen -= 20;
            if (damage < 2)
                damage = 2;
        }
    }

    /// <summary>Shot of the Melt Blobs: Cursed Inferno 1 s.</summary>
    public class BurningBlob : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame ^= 1;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.7f, 0.4f, 0.1f);
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.2f, 0, default, 1.3f).noGravity = true;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.CursedInferno, 60);
    }

    /// <summary>Drop of magma: falls, Infernal 1 s.</summary>
    public class MoltenSpray : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/TheCauldron/BurningBlob";

        public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
            Projectile.scale = 0.8f;
        }

        public override void AI()
        {
            Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.12f, 11f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.05f);
            if (Main.rand.NextBool(4))
                Dust.NewDustPerfect(Projectile.Center, DustID.Lava, Vector2.Zero, 0, default, 0.9f).noGravity = true;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
        public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<Infernal>(), 60);
    }

    /// <summary>Magma Spray: cloud that lasts 6 s and rains magma every 0.75 s. No image on the wiki: rain cloud tinted.</summary>
    public class MagmaSpray : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.RainCloudRaining;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.RainCloudRaining];

        public override void SetDefaults()
        {
            Projectile.width = 54;
            Projectile.height = 28;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 6 * 60;
        }

        public override bool CanHitPlayer(Player target) => false;

        public override void AI()
        {
            Projectile.velocity *= 0.95f;
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            Projectile.Opacity = Utils.GetLerpValue(0f, 30f, Projectile.timeLeft, true);
            Lighting.AddLight(Projectile.Center, new Vector3(0.8f, 0.4f, 0.1f) * Projectile.Opacity);
            if (++Projectile.localAI[0] < 45f)
                return;
            Projectile.localAI[0] = 0f;
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(Main.rand.NextFloat(-18f, 18f), 12f), new Vector2(0f, 4f),
                    ModContent.ProjectileType<MoltenSpray>(), Projectile.damage, 0f, Main.myPlayer);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 140, 50) * Projectile.Opacity;
    }
}
