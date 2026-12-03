using System;
using System.Collections.Generic;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Accessories.Lot1203
{
    /// <summary>
    /// Wiki : Aegis Core.txt — covering défensif d'après Umbrus : 34 défense (+40 dans un liquide), immunité au recul et à
    /// la plupart des debuffs (liste des Notes), +50 PV max, +1 PV/s, +20 % de vitesse de saut, grimpe aux murs, saut
    /// constant ; esquive (recharge 40 s) ; ruée de 50 blocs qui fait 400 dégâts et laisse des faux (Reactive Flames et
    /// Evercold 5 s) ; touche « Abysscent Guard » : bonus de dégâts, critique et défense, mais moins de vitesse et plus
    /// d'aggro. Choix (valeurs du Guard, faux, ruée) : docs/decisions.md.
    /// </summary>
    public class AegisCore : WikiCovering
    {
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 20 * 1000000;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.defense = 34;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.noKnockback = true;
            player.statLifeMax2 += 50;
            player.lifeRegen += 2;
            player.jumpSpeedBoost += 5.01f * 0.2f;
            player.spikedBoots = 2;
            player.autoJump = true;
            if (player.wet || player.honeyWet || player.lavaWet)
                player.statDefense += 40;
            foreach (int buff in ImmuneTo)
                player.buffImmune[buff] = true;
            player.GetModPlayer<AegisCorePlayer>().Active = true;
        }

        private static IEnumerable<int> ImmuneTo
        {
            get
            {
                yield return BuffID.OnFire;
                yield return BuffID.Bleeding;
                yield return BuffID.BrokenArmor;
                yield return BuffID.Burning;
                yield return BuffID.Chilled;
                yield return BuffID.Confused;
                yield return BuffID.Cursed;
                yield return BuffID.Darkness;
                yield return BuffID.Frostburn;
                yield return BuffID.Poisoned;
                yield return BuffID.Silenced;
                yield return BuffID.Slow;
                yield return BuffID.Weak;
                yield return ModContent.BuffType<SearingLava>();
                yield return ModContent.BuffType<BrimstoneFlames>();
                yield return ModContent.BuffType<GodSlayerInferno>();
                yield return ModContent.BuffType<HolyFlames>();
                yield return ModContent.BuffType<Evercold>();
            }
        }
    }

    public class AbysscentGuard : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Ironskin;

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (!player.GetModPlayer<AegisCorePlayer>().Active)
            {
                player.DelBuff(buffIndex);
                buffIndex--;
                return;
            }
            player.buffTime[buffIndex] = 10;
            player.GetDamage<GenericDamageClass>() += 0.15f;
            player.GetCritChance<GenericDamageClass>() += 10f;
            player.statDefense += 20;
            player.moveSpeed -= 0.3f;
            player.maxRunSpeed *= 0.8f;
            player.aggro += 1000;
        }
    }

    public class AegisCorePlayer : ModPlayer
    {
        public const int DodgeCooldownMax = 40 * 60, DashFrames = 34, DashDamage = 400;
        public static ModKeybind GuardKey;

        public bool Active;
        public int DodgeCooldown;
        private int dashing, dashCooldown, dir;
        private readonly Dictionary<int, int> rammed = new();

        public override void Load() => GuardKey = KeybindLoader.RegisterKeybind(Mod, "AbysscentGuard", "V");
        public override void Unload() => GuardKey = null;

        public override void ResetEffects() => Active = false;

        public override void ProcessTriggers(Terraria.GameInput.TriggersSet triggersSet)
        {
            if (!Active || GuardKey?.JustPressed != true)
                return;
            int guard = ModContent.BuffType<AbysscentGuard>();
            if (Player.HasBuff(guard))
                Player.ClearBuff(guard);
            else
                Player.AddBuff(guard, 10);
            SoundEngine.PlaySound(SoundID.Item37, Player.Center);
        }

        /// <summary>Esquive : un coup évité toutes les 40 s (le texte de la page ; l'infobulle dit 20).</summary>
        public override bool ConsumableDodge(Player.HurtInfo info)
        {
            if (!Active || DodgeCooldown > 0 || Player.Calamity().disableAllDodges)
                return false;
            DodgeCooldown = DodgeCooldownMax;
            Player.SetImmuneTimeForAllTypes(Player.longInvince ? 100 : 60);
            for (int i = 0; i < 30; i++)
                Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Water_Desert, 0f, 0f, 100, default, 1.5f).noGravity = true;
            SoundEngine.PlaySound(SoundID.Item67, Player.Center);
            return true;
        }

        public override void PostUpdate()
        {
            if (DodgeCooldown > 0)
                DodgeCooldown--;
            if (dashCooldown > 0)
                dashCooldown--;
            if (dashing > 0)
            {
                dashing--;
                Player.velocity.X = dir * 24f;
                Player.velocity.Y *= 0.6f;
                Player.immuneNoBlink = true;
                if (Player.whoAmI == Main.myPlayer)
                {
                    if (dashing % 4 == 0)
                        Projectile.NewProjectile(Player.GetSource_Misc("AegisCoreDash"), Player.Center, Vector2.Zero, ModContent.ProjectileType<AegisScythe>(),
                            (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(100), 1f, Player.whoAmI);
                    // Bélier : 400 dégâts à chaque ennemi touché (une fois par ruée)
                    foreach (NPC npc in Main.ActiveNPCs)
                        if (npc.CanBeChasedBy() && npc.Hitbox.Intersects(Player.Hitbox) && !rammed.ContainsKey(npc.whoAmI))
                        {
                            rammed[npc.whoAmI] = 1;
                            Player.ApplyDamageToNPC(npc, (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(DashDamage), 9f, dir, false, DamageClass.Generic);
                        }
                }
                return;
            }
            if (!Active || dashCooldown > 0 || Player.whoAmI != Main.myPlayer || Player.mount.Active)
                return;
            int tap = Player.controlRight && Player.releaseRight && Player.doubleTapCardinalTimer[2] < 15 ? 1
                : Player.controlLeft && Player.releaseLeft && Player.doubleTapCardinalTimer[3] < 15 ? -1 : 0;
            if (tap == 0)
                return;
            dir = tap;
            dashing = DashFrames;
            dashCooldown = DashFrames + 60;
            rammed.Clear();
            SoundEngine.PlaySound(SoundID.Item74, Player.Center);
        }
    }

    /// <summary>Faux laissée par la ruée de l'Aegis Core : reste 1 s en tournant, Reactive Flames et Evercold 5 s.</summary>
    public class AegisScythe : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.DemonScythe}";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.alpha = 60;
        }

        public override void AI()
        {
            Projectile.rotation += 0.4f;
            if (Projectile.timeLeft < 15)
                Projectile.alpha = Math.Min(255, Projectile.alpha + 13);
            Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.8f);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(120, 200, 255, 120) * Projectile.Opacity;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<ReactiveFlames>(), 300);
            target.AddBuff(ModContent.BuffType<Evercold>(), 300);
        }
    }
}
