using System;
using System.Collections.Generic;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

// Armure Cyber (lot du 03/12). Icônes du wiki ; rendu porté de la Wulfrum de Calamity (provisoire, docs/SPRITES.md).

namespace CalamityFandom.Content.Items.Armor
{
    /// <summary>
    /// Wiki : Cyber Armor.txt — ensemble Hardmode fabricable (Cyber Head 9 déf. +3 % critique, rails ; Cyber Booster 5,
    /// +5 %, dash ; Cyber Skates 6, +2 %, course et glissade sur les murs). Ensemble : boost en tenant une direction
    /// après un dash, figures (Armor Set Bonus) qui donnent +5 % de critique (25 % au plus) et du boost.
    /// Vitesses des Notes : 40 mph en courant, 55 sur les rails, 70 en boost (1 px/image = 5,11 mph).
    /// </summary>
    public abstract class CyberPiece : StandInArmor
    {
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int SellCopper => 21000;
    }

    public class CyberHead : CyberPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "Wulfrum/WulfrumHat";
        protected override int Defense => 9;

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<GenericDamageClass>() += 3;
            player.GetModPlayer<CyberPlayer>().Rails = true;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<CyberBooster>() && legs.type == ModContent.ItemType<CyberSkates>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WikiArmor.Cyber");
            player.GetModPlayer<CyberPlayer>().Set = true;
        }
    }

    public class CyberBooster : CyberPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "Wulfrum/WulfrumJacket";
        protected override int Defense => 5;

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<GenericDamageClass>() += 5;
            if (player.dashType == 0)
                player.dashType = 1;
        }
    }

    public class CyberSkates : CyberPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "Wulfrum/WulfrumOveralls";
        protected override int Defense => 6;

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance<GenericDamageClass>() += 2;
            player.GetModPlayer<CyberPlayer>().Skates = true;
            player.spikedBoots += 1;
        }
    }

    /// <summary>
    /// Effets de l'armure Cyber.
    /// [choix] Rails : en tombant sur un rail de wagonnet avec la Cyber Head, on « glisse » (monture-wagonnet invisible) ;
    /// on ne peut ni s'arrêter ni faire demi-tour ; Bas : on quitte le rail (pas de nouvelle glisse pendant 1/2 s).
    /// Boost : jauge de 100, -1 par image, 70 mph ; il commence pendant un dash si l'on tient une direction et dure tant qu'on
    /// la tient ; tenir l'autre direction fait tourner lentement (0,35 px/image²) ; 5 s après le boost, la jauge remonte de
    /// 0,4 par image. Figure : vrille de 1/3 s, en l'air ou sur un rail, +5 % de critique (25 % au plus) et +15 de boost ;
    /// ce critique retombe à 0 au sol hors rail.
    /// </summary>
    public class CyberPlayer : ModPlayer
    {
        public const float MphPerPixel = 5.11f;
        public const float RunSpeed = 40f / MphPerPixel, RailSpeed = 55f / MphPerPixel, BoostSpeed = 70f / MphPerPixel;
        public const float MaxBoostMeter = 100f;
        public const int TrickTime = 20;

        public bool Rails, Skates, Set;
        public float Boost = MaxBoostMeter;
        public bool Boosting;
        public int SinceBoost, TrickTimer, TrickCrit, RailDelay;

        public bool Grinding => Player.mount.Active && Player.mount.Type == ModContent.MountType<global::CalamityFandom.Content.Mounts.CyberGrindMount>();

        public override void ResetEffects()
        {
            Rails = Skates = Set = false;
        }

        public override void PostUpdateEquips()
        {
            if (!Set)
            {
                Boosting = false;
                TrickCrit = 0;
                TrickTimer = 0;
            }
            if (TrickCrit > 0)
                Player.GetCritChance<GenericDamageClass>() += TrickCrit;
        }

        public override void PostUpdateRunSpeeds()
        {
            if (Skates && !Player.mount.Active)
                Player.accRunSpeed = Math.Max(Player.accRunSpeed, RunSpeed);
            if (Boosting)
                Player.maxRunSpeed = Player.accRunSpeed = BoostSpeed;
        }

        public override void SetControls()
        {
            // Sur un rail : impossible de s'arrêter ou de tourner
            if (Grinding)
            {
                int dir = Player.velocity.X != 0f ? Math.Sign(Player.velocity.X) : Player.direction;
                Player.controlLeft = dir < 0;
                Player.controlRight = dir > 0;
            }
        }

        public override void PreUpdateMovement()
        {
            if (!Set || Player.mount.Active)
            {
                Boosting = false;
                return;
            }
            int input = Player.controlRight ? 1 : Player.controlLeft ? -1 : 0;
            if (!Boosting && Player.dashDelay < 0 && input != 0 && Boost > 0f)
                Boosting = true;
            if (Boosting && (input == 0 || Boost <= 0f))
                Boosting = false;
            if (!Boosting)
                return;
            int dir = Player.velocity.X != 0f ? Math.Sign(Player.velocity.X) : input;
            if (input != dir)
                Player.velocity.X += input * 0.35f;
            else
                Player.velocity.X = dir * BoostSpeed;
            Boost = Math.Max(0f, Boost - 1f);
            SinceBoost = 0;
            if (Main.rand.NextBool(2))
                Dust.NewDustDirect(Player.BottomLeft - new Vector2(0f, 8f), Player.width, 8, DustID.Electric, -Player.velocity.X * 0.2f, 0f, 100, default, 0.8f).noGravity = true;
        }

        public override void PostUpdate()
        {
            if (RailDelay > 0)
                RailDelay--;
            // Rails
            if (Grinding && (!Rails || Player.controlDown))
            {
                Player.mount.Dismount(Player);
                RailDelay = 30;
            }
            else if (Rails && !Player.mount.Active && RailDelay == 0 && !Player.controlDown && Player.velocity.Y >= 0f
                && Player.whoAmI == Main.myPlayer && Minecart.OnTrack(Player.position, Player.width, Player.height))
                Player.AddBuff(ModContent.BuffType<global::CalamityFandom.Content.Buffs.CyberGrindBuff>(), 2);

            if (!Set)
                return;
            // Recharge du boost
            if (!Boosting)
            {
                SinceBoost++;
                if (SinceBoost > 5 * 60)
                    Boost = Math.Min(MaxBoostMeter, Boost + 0.4f);
            }
            // Figures
            bool airborne = Player.velocity.Y != 0f && !Player.mount.Active;
            if (!airborne && !Grinding)
                TrickCrit = 0;
            if (TrickTimer > 0)
            {
                TrickTimer--;
                Player.fullRotationOrigin = Player.Size / 2f;
                Player.fullRotation = (1f - TrickTimer / (float)TrickTime) * MathHelper.TwoPi * Player.direction;
                if (TrickTimer == 0)
                    Player.fullRotation = 0f;
            }
            else if (Player.whoAmI == Main.myPlayer && (airborne || Grinding) && CalamityKeybinds.ArmorSetBonusHotKey?.JustPressed == true)
            {
                TrickTimer = TrickTime;
                TrickCrit = Math.Min(25, TrickCrit + 5);
                Boost = Math.Min(MaxBoostMeter, Boost + 15f);
                SoundEngine.PlaySound(SoundID.Item24 with { Pitch = 0.3f }, Player.Center);
                CombatText.NewText(Player.Hitbox, Color.Cyan, $"+{TrickCrit}%");
            }
        }
    }

    /// <summary>Jauge de boost sous le joueur (ensemble Cyber).</summary>
    public class CyberBoostHud : ModSystem
    {
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Entity Health Bars");
            if (index < 0)
                return;
            layers.Insert(index + 1, new LegacyGameInterfaceLayer("CalamityFandom: Cyber Boost", () =>
            {
                Player player = Main.LocalPlayer;
                var cp = player.GetModPlayer<CyberPlayer>();
                if (!cp.Set || player.dead || cp.Boost >= CyberPlayer.MaxBoostMeter && !cp.Boosting)
                    return true;
                Vector2 at = player.Bottom + new Vector2(-24f, 14f) - Main.screenPosition;
                Texture2D px = TextureAssets.MagicPixel.Value;
                Main.spriteBatch.Draw(px, new Rectangle((int)at.X - 1, (int)at.Y - 1, 50, 6), Color.Black * 0.7f);
                int w = (int)(48 * cp.Boost / CyberPlayer.MaxBoostMeter);
                Main.spriteBatch.Draw(px, new Rectangle((int)at.X, (int)at.Y, w, 4), cp.Boosting ? Color.Cyan : Color.DeepSkyBlue);
                return true;
            }, InterfaceScaleType.Game));
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Glisse sur un rail (Cyber Head) : buff de la monture-wagonnet invisible.</summary>
    public class CyberGrindBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.MinecartLeft;

        public override void SetStaticDefaults()
        {
            BuffID.Sets.BasicMountData[Type] = new BuffID.Sets.BuffMountData { mountID = ModContent.MountType<global::CalamityFandom.Content.Mounts.CyberGrindMount>() };
        }
    }
}

namespace CalamityFandom.Content.Mounts
{
    /// <summary>Monture-wagonnet invisible de la Cyber Head : on glisse sur le rail à 55 mph. [technique]</summary>
    public class CyberGrindMount : ModMount
    {
        public override void SetStaticDefaults()
        {
            MountID.Sets.Cart[Type] = true;
            MountID.Sets.FacePlayersVelocity[Type] = true;
            Mount.SetAsMinecart(MountData, ModContent.BuffType<global::CalamityFandom.Content.Buffs.CyberGrindBuff>(), MountData.frontTexture);
            MountData.runSpeed = MountData.dashSpeed = global::CalamityFandom.Content.Items.Armor.CyberPlayer.RailSpeed;
            MountData.MinecartUpgradeRunSpeed = MountData.MinecartUpgradeDashSpeed = global::CalamityFandom.Content.Items.Armor.CyberPlayer.RailSpeed;
            MountData.acceleration = 0.12f;
            MountData.spawnDust = DustID.Electric;
            MountData.delegations.MinecartDust = DelegateMethods.Minecart.Sparks;
        }
    }
}
