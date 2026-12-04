using System;
using CalamityFandom.Common.Config;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki : Ravager.txt (Revengeance Mode, Death Mode) — Full Fandom. Revengeance : 10 % de chances, à chaque tir des yeux,
    /// de tirer un obus-flèche (APFSDS) au Handheld Tank : invincibilité normale, pas de poison, mais il coupe la vie
    /// actuelle en deux. Death : 0,01 % de chances par image qu'un Minuteman-III s'abatte : il tue les joueurs, Sans et
    /// tous les ennemis, sans butin ni victoire. Choix : docs/decisions.md, « Meatmetal Sans : modes ».
    /// </summary>
    public class MeatmetalSansModes : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private int timer;
        private bool missile;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && MeatmetalSans.IsSans(entity);

        public override bool PreAI(NPC npc)
        {
            if (!FandomMode.IsFull || Main.netMode == NetmodeID.MultiplayerClient || npc.GetGlobalNPC<MeatmetalSansTalk>().Paused(npc))
                return true;
            Player p = Main.player[npc.target];
            if (!p.active || p.dead)
                return true;
            timer++;
            bool two = !MeatmetalSans.InPhaseOne(npc);
            // Même cadence que les lasers (MeatmetalSansFight), décalée
            if (CalamityWorld.revenge && (timer + 70) % MeatmetalSansFight.Every(npc, two ? 110 : 160, true) == 0 && Main.rand.NextFloat() < 0.1f)
            {
                Vector2 from = npc.Top + new Vector2(0f, two ? 60f : 14f);
                Projectile.NewProjectile(npc.GetSource_FromAI(), from, npc.SafeDirectionTo(p.Center) * 26f, ModContent.ProjectileType<SansTankShell>(), 1, 0f, Main.myPlayer);
                SoundEngine.PlaySound(SoundID.Item62, from);
            }
            if (CalamityWorld.death && !missile && Main.rand.NextBool(10000))
            {
                missile = true;
                Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center - new Vector2(0f, 1200f), new Vector2(0f, 20f), ModContent.ProjectileType<SansMinuteman>(), 0, 0f, Main.myPlayer, npc.whoAmI);
            }
            return true;
        }
    }

    /// <summary>Obus APFSDS du Handheld Tank : coupe la vie actuelle du joueur en deux (invincibilité normale, pas de poison).</summary>
    public class SansTankShell : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/Ranged/HandheldTankShell";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.extraUpdates = 1;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            int half = Math.Max(1, target.statLife / 2);
            modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) => info.Damage = half;
        }
    }

    /// <summary>Minuteman-III : tombe sur Sans (ai[0]) puis tout disparaît dans l'explosion.</summary>
    public class SansMinuteman : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.RocketIII;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.scale = 3f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Projectile.timeLeft == 119)
                SoundEngine.PlaySound(SoundID.Item11 with { Pitch = -0.8f }, Projectile.Center);
            if (!Main.dedServ)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, -3f, 100, default, 2f).noGravity = true;
            NPC sans = Main.npc[(int)Projectile.ai[0]];
            if (sans.active && Projectile.Center.Y >= sans.Top.Y)
                Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 1.5f, Pitch = -0.6f }, Projectile.Center);
            if (!Main.dedServ)
                for (int i = 0; i < 200; i++)
                    Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2Circular(30f, 30f), 0, default, 3f).noGravity = true;
            // Chaque client tue son propre joueur
            Player me = Main.LocalPlayer;
            if (Main.netMode != NetmodeID.Server && me.active && !me.dead)
                me.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.CalamityFandom.MeatmetalSansTalk.Nuked", me.name)), 99999, 0);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            // Sans et tous les ennemis : retirés sans butin (« does not count as defeating the boss »)
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.townNPC || NPCID.Sets.CountsAsCritter[n.type] || n.friendly && !MeatmetalSans.IsSans(n))
                    continue;
                n.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: n.whoAmI);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.instance.LoadProjectile(ProjectileID.RocketIII);
            Texture2D tex = TextureAssets.Projectile[ProjectileID.RocketIII].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, tex.Size() / 2f, Projectile.scale, SpriteEffects.None);
            return false;
        }
    }
}
