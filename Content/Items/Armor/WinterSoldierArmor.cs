using System;
using CalamityMod;
using CalamityMod.Systems.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

// Armure Winter Soldier (lot du 03/12). Le wiki n'a aucune image : icônes et rendu porté de la Snow Ruffian de Calamity
// (provisoire, docs/SPRITES.md).

namespace CalamityFandom.Content.Items.Armor
{
    /// <summary>
    /// Wiki : Winter Soldier armor.txt — vendue par The General après la Moon Lord (sa boutique la résout par nom).
    /// Pièces : Visage 19 déf. (+12 % dégâts, +8 % critique), Chestplate 28 (+2 serviteurs, +12 %, +8 %), Leggings 22
    /// (+12 % vitesse, +12 % dégâts et critique). Ensemble : +20 % de réduction des dégâts, plus de pénalité d'invocateur,
    /// Armor Set Bonus = cinq clones à 20 PV qui copient l'équipement et l'arme tenue, se déplacent seuls et esquivent ;
    /// le dernier tué, 1 min de recharge.
    /// [choix] La section « Stats » de la page (130 déf., +46 % dégâts, +38 % critique, ensemble compris) dépasse la somme des
    /// pièces : le bonus d'ensemble ajoute la différence (+61 déf., +10 % dégâts, +10 % critique).
    /// </summary>
    public abstract class WinterSoldierPiece : StandInArmor
    {
        protected override int Rarity => ItemRarityID.Purple;
        public override string Texture => "CalamityMod/Items/Armor/SnowRuffian/" + Worn.Split('/')[1];
    }

    public class WinterSoldiersVisage : WinterSoldierPiece
    {
        protected override EquipType Slot => EquipType.Head;
        protected override string Worn => "SnowRuffian/SnowRuffianMask";
        protected override int Defense => 19;
        protected override int SellCopper => 350000;

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<GenericDamageClass>() += 0.12f;
            player.GetCritChance<GenericDamageClass>() += 8;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
            => body.type == ModContent.ItemType<WinterSoldiersChestplate>() && legs.type == ModContent.ItemType<WinterSoldiersLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.CalamityFandom.WikiArmor.WinterSoldier");
            player.statDefense += 61;
            player.GetDamage<GenericDamageClass>() += 0.10f;
            player.GetCritChance<GenericDamageClass>() += 10;
            player.endurance += 0.20f;
            player.GetModPlayer<WinterSoldierPlayer>().Set = true;
        }

        public override void ArmorSetShadows(Player player)
        {
            if (Main.rand.NextBool(8))
                Dust.NewDustDirect(player.position, player.width, player.height, DustID.Snow, 0f, 1f, 100, default, 1f).noGravity = true;
        }
    }

    public class WinterSoldiersChestplate : WinterSoldierPiece
    {
        protected override EquipType Slot => EquipType.Body;
        protected override string Worn => "SnowRuffian/SnowRuffianChestplate";
        protected override int Defense => 28;
        protected override int SellCopper => 380000;

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 2;
            player.GetDamage<GenericDamageClass>() += 0.12f;
            player.GetCritChance<GenericDamageClass>() += 8;
        }
    }

    public class WinterSoldiersLeggings : WinterSoldierPiece
    {
        protected override EquipType Slot => EquipType.Legs;
        protected override string Worn => "SnowRuffian/SnowRuffianGreaves";
        protected override int Defense => 22;
        protected override int SellCopper => 352500;

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.12f;
            player.GetDamage<GenericDamageClass>() += 0.12f;
            player.GetCritChance<GenericDamageClass>() += 12;
        }
    }

    /// <summary>Bonus d'ensemble : touche, recharge et suppression de la pénalité d'invocateur de Calamity.</summary>
    public class WinterSoldierPlayer : ModPlayer
    {
        public const int Clones = 5, CooldownTicks = 60 * 60;
        /// <summary>[technique] BalancingConstants.SummonerCrossClassNerf de Calamity (interne) : 0,75.</summary>
        private const float SummonerCrossClassNerf = 0.75f;
        public bool Set;
        public int Cooldown;

        public override void ResetEffects() => Set = false;

        public int ActiveClones()
        {
            int type = ModContent.ProjectileType<WinterSoldierClone>(), n = 0;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.type == type && p.owner == Player.whoAmI)
                    n++;
            return n;
        }

        public override void PostUpdateEquips()
        {
            if (Cooldown > 0 && ActiveClones() == 0)
                Cooldown--;
            if (!Set || Player.whoAmI != Main.myPlayer || CalamityKeybinds.ArmorSetBonusHotKey?.JustPressed != true)
                return;
            if (Cooldown > 0 || ActiveClones() > 0)
                return;
            Item weapon = Player.HeldItem;
            int damage = weapon.damage > 0 ? Player.GetWeaponDamage(weapon) : 0;
            SoundEngine.PlaySound(SoundID.Item30, Player.Center);
            for (int i = 0; i < Clones; i++)
            {
                Vector2 offset = new((i - 2) * 40f, 0f);
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center + offset, Vector2.Zero,
                    ModContent.ProjectileType<WinterSoldierClone>(), damage, weapon.knockBack, Player.whoAmI, weapon.type, i);
            }
            // La recharge démarre quand le dernier clone meurt
            Cooldown = CooldownTicks;
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Set && proj.CountsAsClass<SummonDamageClass>() && CalamityUtils.ShouldTriggerSummonPenalty(Player, Player.HeldItem)
                && !CalamityProjectileSets.MinionWhichIgnoresSummonerNerf[proj.type])
                modifiers.FinalDamage /= SummonerCrossClassNerf;
        }

        public override void OnRespawn() => Cooldown = 0;
    }

    /// <summary>
    /// Clone du joueur (Winter Soldier) : 20 PV, copie l'apparence et l'arme tenue au moment de l'appel.
    /// [choix] Il erre près du joueur (sautille, 30 blocs au plus), s'écarte des ennemis et des projectiles hostiles à moins de
    /// 8 blocs ; tire le projectile de l'arme vers l'ennemi le plus proche à sa cadence (arme sans projectile ou à canaliser :
    /// il fonce dessus et frappe au contact) ; dégâts reçus = dégâts du coup − la moitié de la défense du joueur (au moins 1),
    /// 1/2 s d'invulnérabilité après un coup. Disparaît si le joueur meurt ou retire l'armure.
    /// </summary>
    public class WinterSoldierClone : ModProjectile
    {
        public const int MaxLife = 20;
        public override string Texture => "Terraria/Images/Projectile_0";

        private int Weapon => (int)Projectile.ai[0];
        private ref float Life => ref Projectile.localAI[0];
        private ref float Immune => ref Projectile.localAI[1];
        private ref float Reload => ref Projectile.ai[2];
        private bool initialized;
        private Player clone;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 42;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        /// <summary>L'arme tenue tire-t-elle un projectile utilisable par le clone ?</summary>
        private bool Shoots(out Item item)
        {
            item = Weapon > 0 && Weapon < ItemLoader.ItemCount ? ContentSamples.ItemsByType[Weapon] : null;
            return item != null && item.shoot > ProjectileID.None && !item.channel && item.shootSpeed > 0f
                && !ProjectileID.Sets.IsAWhip[item.shoot] && ContentSamples.ProjectilesByType[item.shoot].aiStyle != ProjAIStyleID.Spear;
        }

        public override bool? CanDamage() => Shoots(out _) || Projectile.damage <= 0 ? false : (bool?)null;

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = 0f;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = 0f;
            return false;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!initialized)
            {
                initialized = true;
                Life = MaxLife;
            }
            if (!owner.active || owner.dead || !owner.GetModPlayer<WinterSoldierPlayer>().Set)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            if (Immune > 0)
                Immune--;

            NPC target = null;
            float best = 50 * 16f;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.CanBeChasedBy(Projectile) && Projectile.Distance(n.Center) < best)
                {
                    best = Projectile.Distance(n.Center);
                    target = n;
                }

            // Esquive : s'écarte de la menace la plus proche
            Vector2? threat = null;
            float threatDist = 8 * 16f;
            foreach (NPC n in Main.ActiveNPCs)
                if (!n.friendly && n.damage > 0 && Projectile.Distance(n.Center) < threatDist)
                {
                    threatDist = Projectile.Distance(n.Center);
                    threat = n.Center;
                }
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.hostile && p.damage > 0 && Projectile.Distance(p.Center) < threatDist)
                {
                    threatDist = Projectile.Distance(p.Center);
                    threat = p.Center;
                }

            bool shoots = Shoots(out Item item);
            bool onGround = Projectile.velocity.Y == 0f;
            float goalX;
            if (threat is Vector2 t && !(target != null && !shoots))
                goalX = Projectile.Center.X + Math.Sign(Projectile.Center.X - t.X + 0.01f) * 200f;
            else if (target != null && !shoots)
                goalX = target.Center.X;
            else
                goalX = owner.Center.X + (Projectile.ai[1] - 2) * 48f;
            if (Math.Abs(Projectile.Center.X - owner.Center.X) > 30 * 16f)
                goalX = owner.Center.X;
            float dir = Math.Abs(goalX - Projectile.Center.X) < 12f ? 0f : Math.Sign(goalX - Projectile.Center.X);
            Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, dir * owner.maxRunSpeed * 1.1f, 0.15f);
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 12f);
            if (onGround && Projectile.owner == Main.myPlayer)
            {
                bool stuck = dir != 0f && Math.Abs(Projectile.velocity.X) < 0.5f;
                bool climb = owner.Bottom.Y < Projectile.Bottom.Y - 4 * 16f || (target != null && !shoots && target.Bottom.Y < Projectile.Bottom.Y - 3 * 16f);
                if (stuck || climb || (threat != null && threatDist < 5 * 16f))
                {
                    Projectile.velocity.Y = -9f;
                    Projectile.netUpdate = true;
                }
            }
            // Trop loin (téléportation, chute) : revient près du joueur
            if (Projectile.Distance(owner.Center) > 120 * 16f)
            {
                Projectile.Center = owner.Center;
                Projectile.velocity = Vector2.Zero;
                Projectile.netUpdate = true;
            }
            if (dir != 0f)
                Projectile.direction = (int)dir;
            if (target != null)
                Projectile.direction = Math.Sign(target.Center.X - Projectile.Center.X) == 0 ? Projectile.direction : Math.Sign(target.Center.X - Projectile.Center.X);
            Projectile.spriteDirection = Projectile.direction;

            if (Reload > 0)
                Reload--;
            if (shoots && target != null && Reload <= 0 && Projectile.owner == Main.myPlayer && Projectile.damage > 0)
            {
                Reload = Math.Max(item.useAnimation, 6);
                Vector2 vel = Projectile.DirectionTo(target.Center) * item.shootSpeed;
                int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, item.shoot, Projectile.damage, Projectile.knockBack, Projectile.owner);
                if (p >= 0 && p < Main.maxProjectiles)
                    Main.projectile[p].noDropItem = true;
                if (item.UseSound is SoundStyle s)
                    SoundEngine.PlaySound(s with { Volume = s.Volume * 0.5f }, Projectile.Center);
                Projectile.netUpdate = true;
            }

            if (Projectile.owner == Main.myPlayer)
                TakeHits(owner);
        }

        private void TakeHits(Player owner)
        {
            if (Immune > 0)
                return;
            Rectangle box = Projectile.Hitbox;
            int hit = 0;
            foreach (NPC n in Main.ActiveNPCs)
                if (!n.friendly && n.damage > 0 && n.Hitbox.Intersects(box))
                    hit = Math.Max(hit, n.damage);
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.hostile && p.damage > 0 && p.Colliding(p.Hitbox, box))
                    hit = Math.Max(hit, p.damage * (Main.expertMode ? 4 : 2));
            if (hit <= 0)
                return;
            int dmg = Math.Max(1, hit - owner.statDefense / 2);
            Life -= dmg;
            Immune = 30;
            CombatText.NewText(box, CombatText.DamagedFriendly, dmg);
            SoundEngine.PlaySound(SoundID.PlayerHit, Projectile.Center);
            if (Life <= 0)
                Projectile.Kill();
            Projectile.netUpdate = true;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 20; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Snow, Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-3f, 1f), 100, default, 1.2f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            clone ??= new Player();
            clone.CopyVisuals(owner);
            clone.ResetEffects();
            clone.ResetVisibleAccessories();
            clone.DisplayDollUpdate();
            clone.UpdateSocialShadow();
            clone.UpdateDyes();
            clone.position = Projectile.position;
            clone.velocity = Projectile.velocity;
            clone.direction = Projectile.direction;
            clone.PlayerFrame();
            if (Projectile.velocity.Y == 0f && Math.Abs(Projectile.velocity.X) < 0.3f)
                clone.legFrame.Y = 0;
            float fade = Immune > 0 && (int)Immune / 4 % 2 == 0 ? 0.6f : 0.15f;
            Main.PlayerRenderer.DrawPlayer(Main.Camera, clone, Projectile.position, 0f, clone.fullRotationOrigin, fade, 1f);
            if (Weapon > 0 && Weapon < ItemLoader.ItemCount)
            {
                Main.instance.LoadItem(Weapon);
                Texture2D tex = Terraria.GameContent.TextureAssets.Item[Weapon].Value;
                Vector2 hand = Projectile.Center + new Vector2(Projectile.direction * 8f, 4f) - Main.screenPosition;
                float scale = Math.Min(1f, 32f / Math.Max(tex.Width, tex.Height));
                Main.EntitySpriteDraw(tex, hand, null, Lighting.GetColor(Projectile.Center.ToTileCoordinates()) * 0.85f, 0f, tex.Size() / 2f, scale,
                    Projectile.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
            }
            return false;
        }
    }
}
