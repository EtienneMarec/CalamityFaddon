using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Wiki : Embers of Duality.txt — joueur : -7 % de défense et de DR ; toutes les 2 s un Celestial Portal s'ouvre près
    /// de lui et tire un trait (65) ou fait sortir un Celestial Spirit. Ennemi : -35 PV/s (-44 avec Oiled), -10 % de DR ;
    /// toutes les 2 s un portail ami tire trois traits (70, sans classe), un par seconde. Flammes jaune/rose le jour,
    /// cyan/rose la nuit (icône de nuit). Choix : docs/decisions.md, « The Starborn Moth ».
    /// </summary>
    public class EmbersOfDuality : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Buffs/EmbersOfDuality";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.pvpBuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<EmbersPlayer>().Active = true;
            player.statDefense -= (int)(player.statDefense * 0.07f);
            player.endurance -= 0.07f;
        }

        public override void Update(NPC npc, ref int buffIndex) => npc.GetGlobalNPC<EmbersNPC>().Active = true;

        public override bool PreDraw(SpriteBatch spriteBatch, int buffIndex, ref BuffDrawParams drawParams)
        {
            if (!Main.dayTime)
                drawParams.Texture = ModContent.Request<Texture2D>(Texture + "_Night").Value;
            return true;
        }

        public static Color Flame => Main.dayTime ? (Main.rand.NextBool() ? new Color(255, 230, 110) : new Color(255, 130, 200))
            : (Main.rand.NextBool() ? new Color(110, 230, 255) : new Color(255, 130, 200));

        public static void Flames(Entity e)
        {
            if (Main.dedServ || !Main.rand.NextBool(3))
                return;
            Dust d = Dust.NewDustDirect(e.position, e.width, e.height, DustID.RainbowMk2, 0f, -2f, 0, Flame, 1.1f);
            d.noGravity = true;
        }
    }

    public class EmbersPlayer : ModPlayer
    {
        public bool Active;
        private int timer;

        public override void ResetEffects() => Active = false;

        public override void PostUpdate()
        {
            if (!Active)
            {
                timer = 0;
                return;
            }
            EmbersOfDuality.Flames(Player);
            if (Main.netMode == NetmodeID.MultiplayerClient || ++timer % 120 != 0)
                return;
            Vector2 at = Player.Center + Main.rand.NextVector2CircularEdge(260f, 200f);
            Projectile.NewProjectile(Player.GetSource_Buff(Player.FindBuffIndex(ModContent.BuffType<EmbersOfDuality>())), at, Vector2.Zero,
                ModContent.ProjectileType<CelestialPortal>(), Dv.ProjDamage(65, 65, 65, 65), 0f, Main.myPlayer, Player.whoAmI);
        }
    }

    public class EmbersNPC : GlobalNPC
    {
        public const float DRReduction = 0.10f;
        public bool Active;
        private int timer;

        public override bool InstancePerEntity => true;

        public override void ResetEffects(NPC npc) => Active = false;

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (!Active)
                return;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            int perSecond = npc.HasBuff(BuffID.Oiled) ? 44 : 35;
            npc.lifeRegen -= perSecond * 2;
            if (damage < perSecond / 5)
                damage = perSecond / 5;
        }

        // Calamity multiplie les dégâts par (1 - réduction) : on compense pour 10 points de moins
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            float dr = npc.Calamity().DR;
            if (!Active || dr <= 0f || dr >= 1f)
                return;
            modifiers.FinalDamage *= (1f - Math.Max(0f, dr - DRReduction)) / (1f - dr);
        }

        public override void PostAI(NPC npc)
        {
            if (!Active)
            {
                timer = 0;
                return;
            }
            EmbersOfDuality.Flames(npc);
            if (Main.netMode == NetmodeID.MultiplayerClient || ++timer % 120 != 0)
                return;
            Vector2 at = npc.Center + Main.rand.NextVector2CircularEdge(npc.width / 2f + 140f, npc.height / 2f + 120f);
            Projectile.NewProjectile(npc.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<CelestialPortalFriendly>(), 70, 0f, Main.myPlayer, npc.whoAmI);
        }
    }

    /// <summary>Celestial Portal (joueur touché) : au bout d'une demi-seconde, un trait vers lui ou un Celestial Spirit, puis il se ferme.</summary>
    public class CelestialPortal : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/StarbornMoth/CelestialPortal";

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 62;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.alpha = Math.Max(0, Projectile.alpha - 25);
            if (Projectile.timeLeft != 30 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            Player p = Main.player[(int)Projectile.ai[0]];
            int spirit = ModContent.NPCType<NPCs.StarbornMoth.CelestialSpirit>();
            if (Main.rand.NextBool() && NPC.CountNPCS(spirit) < 4)
            {
                int n = NPC.NewNPC(Projectile.GetSource_FromAI(), (int)Projectile.Center.X, (int)Projectile.Center.Y, spirit);
                if (Main.netMode == NetmodeID.Server && n < Main.maxNPCs)
                    NetMessage.SendData(MessageID.SyncNPC, number: n);
            }
            else
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.SafeDirectionTo(p.Center) * 5f,
                    ModContent.ProjectileType<PortalBolt>(), Projectile.damage, 0f, Main.myPlayer);
            SoundEngine.PlaySound(SoundID.Item8, Projectile.Center);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity * (Projectile.timeLeft < 15 ? Projectile.timeLeft / 15f : 1f);
    }

    /// <summary>Portail ami (ennemi touché) : trois traits vers lui, un par seconde.</summary>
    public class CelestialPortalFriendly : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/StarbornMoth/CelestialPortalFriendly";

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 62;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.alpha = Math.Max(0, Projectile.alpha - 25);
            if (Projectile.timeLeft % 60 != 20 || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            NPC target = Main.npc[Math.Clamp((int)Projectile.ai[0], 0, Main.maxNPCs - 1)];
            if (!target.active)
                return;
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 9f,
                ModContent.ProjectileType<PortalBoltFriendly>(), Projectile.damage, 0f, Main.myPlayer);
            SoundEngine.PlaySound(SoundID.Item8, Projectile.Center);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity * (Projectile.timeLeft < 15 ? Projectile.timeLeft / 15f : 1f);
    }

    /// <summary>Trait lent d'un Celestial Portal.</summary>
    public class PortalBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
        }

        public override void AI()
        {
            if (Main.dedServ)
                return;
            Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Vector2.Zero, 0, EmbersOfDuality.Flame, 1.4f);
            d.noGravity = true;
        }
    }

    /// <summary>Trait d'un portail ami : 70 dégâts sans classe.</summary>
    public class PortalBoltFriendly : PortalBolt
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = 1;
        }
    }
}
