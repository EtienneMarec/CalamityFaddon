using System;
using CalamityFandom.Content.Buffs;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

// Lot du 01/12 (6) : Star Flare, Helios Partisan, Deicide. Source absente : la Starborn Princess (Star Flare, TODO).
// « Embers of Duality » = God Slayer Inferno de Calamity (décision du lot BH, section 11).

namespace CalamityFandom.Content.Items.Weapons.Lot1201
{
    /// <summary>
    /// Wiki : Star Flare.txt — yoyo de l'Épilogue (portée 50, durée infinie) qui lâche sans arrêt des têtes célestes rapides
    /// qui cherchent les ennemis à travers les blocs : 200 000 % des dégâts du yoyo, toujours critiques ; Holy Flames et God
    /// Slayer Inferno 2 s, Embers of Duality 6 s. Lâché par la Starborn Princess après Umbrus (TODO). [choix] Une tête toutes
    /// les 20 images.
    /// </summary>
    public class StarFlare : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.Yoyo[Type] = true;
            ItemID.Sets.GamepadExtraRange[Type] = 15;
            ItemID.Sets.GamepadSmartQuickReach[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 26;
            Item.damage = 12;
            Item.crit = 4;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 2.5f;
            Item.UseSound = SoundID.Item1;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.HotPink>();
            Item.value = Item.sellPrice(silver: 20);
            Item.shoot = ModContent.ProjectileType<StarFlareYoyo>();
            Item.shootSpeed = 16f;
        }
    }

    public class StarFlareYoyo : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = -1f;
            ProjectileID.Sets.YoyosMaximumRange[Type] = 50 * 16f;
            ProjectileID.Sets.YoyosTopSpeed[Type] = 18f;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.8f, 0.5f, 0.9f);
            if (Main.myPlayer == Projectile.owner && ++Projectile.localAI[1] % 20 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Unit() * 14f, ModContent.ProjectileType<DecapAttack>(),
                    Projectile.damage * 2000, 0f, Projectile.owner);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Tête céleste (« Decap Attack ») : cherche à travers les blocs, toujours critique.</summary>
    public class DecapAttack : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 1200f, 20f, 10f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SetCrit();

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<HolyFlames>(), 120);
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 120);
            target.AddBuff(ModContent.BuffType<global::CalamityFandom.Content.Buffs.EmbersOfDuality>(), 360);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>
    /// Wiki : Helios Partisan.txt — lance de l'Épilogue : coup vers le bas puis vers le haut, chacun lâchant des diapasons qui
    /// cherchent (Sunscreamed 1 s), puis estoc qui tire un rayon solaire (Sunscreamed 2 s, contact aussi). Tenue, elle inflige
    /// Irradiated au porteur. Rareté « C1 » inventée : 0 (règle des stats). [choix] 3 diapasons par coup, rayon de 1200 px
    /// pendant 30 images qui traverse tout ; le coup « vers le haut » est un coup normal (animation propre non faite).
    /// </summary>
    public class HeliosPartisan : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 112;
            Item.damage = 7684;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 70f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(platinum: 20);
            Item.shoot = ModContent.ProjectileType<Solarfork>();
            Item.shootSpeed = 12f;
        }

        public override void HoldItem(Player player) => player.AddBuff(ModContent.BuffType<Irradiated>(), 2);

        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            // 3e temps : estoc
            if (player.GetModPlayer<HeliosPlayer>().Step == 2)
                player.itemRotation = (Main.MouseWorld - player.Center).ToRotation() + (player.direction == 1 ? MathHelper.PiOver4 : MathHelper.Pi * 0.75f);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var hp = player.GetModPlayer<HeliosPlayer>();
            int step = hp.Step;
            hp.Step = (hp.Step + 1) % 3;
            if (step < 2)
            {
                for (int i = -1; i <= 1; i++)
                    Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.3f), type, damage / 2, knockback, player.whoAmI);
                return false;
            }
            SoundEngine.PlaySound(SoundID.Item122, player.Center);
            Projectile.NewProjectile(source, player.Center, velocity.SafeNormalize(Vector2.UnitX), ModContent.ProjectileType<SolarRay>(), damage, knockback, player.whoAmI);
            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Sunscreamed>(), 120);
    }

    public class HeliosPlayer : ModPlayer
    {
        public int Step;
    }

    /// <summary>Diapason solaire : cherche les ennemis ; Sunscreamed 1 s.</summary>
    public class Solarfork : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (++Projectile.ai[0] > 10)
                CalamityUtils.HomeInOnNPC(Projectile, true, 900f, 16f, 12f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 1f, 0.6f, 0.2f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Sunscreamed>(), 60);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>Rayon solaire du Helios Partisan : 1200 px depuis le joueur vers le curseur, 30 images ; Sunscreamed 2 s.</summary>
    public class SolarRay : ModProjectile
    {
        private const float Length = 1200f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            Projectile.Center = owner.Center;
            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.velocity = (Main.MouseWorld - owner.Center).SafeNormalize(Vector2.UnitX);
                Projectile.netUpdate = true;
            }
            Lighting.AddLight(Projectile.Center + Projectile.velocity * 300f, 1f, 0.7f, 0.2f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.velocity * Length, 30f, ref _);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Sunscreamed>(), 120);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            float rot = Projectile.velocity.ToRotation();
            float fade = Projectile.timeLeft / 30f;
            for (float d = 0f; d < Length; d += tex.Width)
                Main.EntitySpriteDraw(tex, Projectile.Center + Projectile.velocity * d - Main.screenPosition, null, Color.White * fade, rot, new Vector2(0f, tex.Height / 2f),
                    new Vector2(1f, 2f), SpriteEffects.None);
            return false;
        }
    }

    /// <summary>
    /// Wiki : Deicide.txt — poings lents qui accélèrent vite (environ 20 par seconde après 8 s de coups sans arrêt) ; après
    /// 10 s, chaque coup lance aussi un poing sacrilège qui cherche (20 % des dégâts) ; après 30 s, une couronne sombre
    /// augmente les dégâts de mêlée ; le joueur rougit, fume après 50 s et meurt d'un coup à 60 s (il éclate en liquide
    /// orange, « SoupDrop ») ; il faut arrêter toute arme pour que la rougeur parte. La Rage activée avec l'arme en main tire
    /// une balle .22 Hornet vers le curseur (22 × les dégâts, ricoche sur 21 ennemis). Vraie mêlée. [choix] +30 % de dégâts de
    /// mêlée (la prose ; l'infobulle dit 22 %) ; la rougeur retombe après 1 s sans aucune arme utilisée.
    /// </summary>
    public class Deicide : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 68;
            Item.damage = 5022;
            Item.crit = 18;
            Item.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Item.useTime = Item.useAnimation = 42;
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 12f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<DeicidePunch>();
            Item.shootSpeed = 2f;
        }

        public override float UseSpeedMultiplier(Player player) => 1f + 13f * Math.Min(1f, player.GetModPlayer<DeicidePlayer>().Time / (8f * 60f));

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 dir = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX * player.direction);
            Projectile.NewProjectile(source, player.Center + dir * 30f + Main.rand.NextVector2Circular(10f, 10f), dir * 2f, type, damage, knockback, player.whoAmI);
            if (player.GetModPlayer<DeicidePlayer>().Time >= 10 * 60)
                Projectile.NewProjectile(source, player.Center, dir.RotatedByRandom(0.5f) * 14f, ModContent.ProjectileType<SacrilegiousFist>(), damage / 5, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>Temps de coups continus (Deicide) : vitesse, poings, couronne, rougeur, mort à 60 s ; balle .22 à l'activation de la Rage.</summary>
    public class DeicidePlayer : ModPlayer
    {
        public int Time, Rest;
        private bool wasRaging;

        public override void PostUpdate()
        {
            bool holding = Player.HeldItem.type == ModContent.ItemType<Deicide>();
            if (Player.itemAnimation > 0 && holding)
            {
                Time++;
                Rest = 0;
            }
            else if (Player.itemAnimation == 0 && ++Rest > 60)
                Time = 0;
            if (Time >= 30 * 60)
                Player.GetDamage(DamageClass.Melee) += 0.3f;
            if (Time >= 50 * 60 && Main.rand.NextBool(3))
                Dust.NewDustPerfect(Player.Top + Main.rand.NextVector2Circular(10f, 4f), DustID.Smoke, new Vector2(0f, -2f), 120, default, 1.4f);
            if (Time >= 60 * 60 && Player.whoAmI == Main.myPlayer && !Player.dead)
            {
                for (int i = 0; i < 60; i++)
                    Dust.NewDustPerfect(Player.Center, DustID.OrangeTorch, Main.rand.NextVector2Circular(8f, 8f), 0, default, 2f);
                Player.KillMe(Terraria.DataStructures.PlayerDeathReason.ByCustomReason(Terraria.Localization.Language.GetTextValue("Mods.CalamityFandom.Deicide.Death", Player.name)), 9999, 0);
                Time = 0;
            }

            bool raging = Player.Calamity().rageModeActive;
            if (raging && !wasRaging && holding && Player.whoAmI == Main.myPlayer)
            {
                var shot = Projectile.NewProjectileDirect(Player.GetSource_ItemUse(Player.HeldItem), Player.Center, (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX) * 16f,
                    ModContent.ProjectileType<Projectiles.Weapons1119f.HornetRoundBullet>(), Player.GetWeaponDamage(Player.HeldItem) * 22, 4f, Player.whoAmI);
                shot.DamageType = DamageClass.Melee;
                SoundEngine.PlaySound(SoundID.Item40, Player.Center);
            }
            wasRaging = raging;
        }

        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            if (Time <= 0)
                return;
            float red = Math.Min(1f, Time / (50f * 60f));
            g *= 1f - red * 0.7f;
            b *= 1f - red * 0.7f;
            if (Time >= 30 * 60 && Main.rand.NextBool(4))
                Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2CircularEdge(40f, 40f), DustID.Shadowflame, Vector2.Zero, 0, default, 1.2f).noGravity = true;
        }
    }

    /// <summary>Coup de poing du Deicide (vraie mêlée, très court).</summary>
    public class DeicidePunch : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 6;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.timeLeft == 6 && !Main.dedServ)
                for (int i = 0; i < 6; i++)
                    Dust.NewDustPerfect(Projectile.Center, DustID.Blood, Projectile.velocity.RotatedByRandom(0.6f) * 3f, 0, default, 1.3f).noGravity = true;
        }
    }

    /// <summary>Poing sacrilège : cherche les ennemis (20 % des dégâts).</summary>
    public class SacrilegiousFist : ModProjectile
    {
        public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.scale = 0.6f;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 900f, 16f, 10f);
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = 1;
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>
    /// Sunscreamed (Helios Partisan, sans page : « a five thousand degree burn from pure light and radiation »). [choix] Brûlure
    /// de 150 PV/s et -20 défense pour un ennemi, 150 PV/s pour un joueur.
    /// </summary>
    public class Sunscreamed : WikiDebuff
    {
        protected override int NPCLoss => 150;
        protected override int PlayerLoss => 150;

        public override int NPCDefenseLoss(NPC npc, int buffTime) => 20;
    }
}
