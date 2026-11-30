using System;
using System.IO;
using System.Linq;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Items.Weapons.Summon;
using CalamityFandom.Content.Projectiles.Weapons1119m;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

// Lot du 30/11 (21) : Exactory Dartshooter, Planetarium, Corrupt Hypno Flute, Quadlens Staff, Vitreomance.
// Sources absentes : XP-00 Hypnos (Planetarium), Pandora, the Hypnotized Witch (Corrupt Hypno Flute) : TODO avec eux.

namespace CalamityFandom.Content.Items.Weapons.Lot1130
{
    /// <summary>Debuffs de feu des boules de l'Exactory Dartshooter (« presque tous »).</summary>
    internal static class ExoFire
    {
        public static void Inflict(NPC target, int time)
        {
            target.AddBuff(BuffID.OnFire, time);
            target.AddBuff(BuffID.OnFire3, time);
            target.AddBuff(BuffID.CursedInferno, time);
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), time);
            target.AddBuff(ModContent.BuffType<HolyFlames>(), time);
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), time);
            target.AddBuff(ModContent.BuffType<Dragonfire>(), time);
        }
    }

    /// <summary>
    /// Wiki : Exactory Dartshooter.txt — fusil à fléchettes : tir normal + 10 boules de feu qui cherchent en courbes (On Fire!,
    /// Hellfire, Cursed Inferno, Brimstone Flames, Holy Flames, God Slayer Inferno, Dragon Fire). Clic droit : fléchette
    /// rapide à 2 × les dégâts, 3 fois plus lente à tirer, qui fait pleuvoir 8 à 16 Exo Fireballs du haut de l'écran (selon
    /// le zoom) : elles traversent tout et suivent des courbes au hasard.
    /// [choix] Boules à 20 % des dégâts (pluie : 50 %), debuffs 3 s ; pluie de 12 boules autour du curseur.
    /// </summary>
    public class ExactoryDartshooter : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 90;
            Item.height = 34;
            Item.damage = 220;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item98;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(platinum: 10);
            Item.useAmmo = AmmoID.Dart;
            Item.shoot = ProjectileID.PoisonDartBlowgun;
            Item.shootSpeed = 32f;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / 3f : 1f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int fire = ModContent.ProjectileType<ExactoryFireball>();
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity * 1.5f, type, damage * 2, knockback, player.whoAmI);
                Vector2 top = new Vector2(Main.MouseWorld.X, Main.screenPosition.Y - 40f);
                for (int i = 0; i < 12; i++)
                    Projectile.NewProjectile(source, top + new Vector2(Main.rand.NextFloat(-500f, 500f), Main.rand.NextFloat(-120f, 0f)),
                        new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(12f, 16f)), fire, damage, knockback, player.whoAmI, 1f);
                return false;
            }
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            for (int i = 0; i < 10; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.6f) * Main.rand.NextFloat(0.3f, 0.5f), fire,
                    Math.Max(1, damage / 5), knockback * 0.3f, player.whoAmI, 0f, Main.rand.NextFloat(-1f, 1f));
            return false;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-14f, 0f);
    }

    /// <summary>Boule de feu exo : ai[0] = 0 tir (cherche, courbe), 1 pluie (traverse tout, courbe au hasard) ; ai[1] = sens de la courbe.</summary>
    public class ExactoryFireball : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[0] == 1f)
            {
                Projectile.penetrate = -1;
                Projectile.tileCollide = false;
                Projectile.timeLeft = 240;
            }
        }

        public override void AI()
        {
            Projectile.localAI[0]++;
            float curve = (float)Math.Sin(Projectile.localAI[0] * 0.15f + Projectile.whoAmI) * 0.06f;
            if (Projectile.ai[0] == 1f)
                Projectile.velocity = Projectile.velocity.RotatedBy(curve);
            else
            {
                Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[1] * 0.03f + curve);
                if (Projectile.localAI[0] > 10)
                    CalamityUtils.HomeInOnNPC(Projectile, false, 700f, Math.Max(12f, Projectile.velocity.Length()), 18f);
            }
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, 0.9f, 0.5f, 0.2f);
            if (Main.rand.NextBool(3))
                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.1f, 0, default, 1.3f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ExoFire.Inflict(target, 180);

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }

    /// <summary>
    /// Wiki : Planetarium.txt — baguette : rafale de lasers qui montent tout droit (traversent les ennemis au-dessus du
    /// joueur) ; sortis par le haut de l'écran, chacun choisit un ennemi au hasard (le boss s'il y en a un à l'écran) et
    /// redescend du haut de l'écran à sa verticale jusqu'à toucher, puis explose (3 blocs de rayon). Vaporfied, Holy Flames,
    /// Brimstone Flames : 25 % chacun, 1,5 s. Lâché par XP-00 Hypnos (25 %, TODO).
    /// [choix] Écart de 6° entre les lasers ; sans cible, le laser disparaît.
    /// </summary>
    public class Planetarium : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = Item.height = 64;
            Item.scale = 0.6f;
            Item.damage = 300;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 5;
            Item.useTime = Item.useAnimation = 5;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item12 with { Volume = 0.5f };
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(gold: 30);
            Item.shoot = ModContent.ProjectileType<PlanetariumLaser>();
            Item.shootSpeed = 16f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, player.Center, new Vector2(0f, -16f).RotatedByRandom(MathHelper.ToRadians(6f)), type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    /// <summary>Laser du Planetarium : ai[0] = 0 monte, 1 descend sur ai[1] (indice du PNJ).</summary>
    public class PlanetariumLaser : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 0f && Projectile.Center.Y < Main.screenPosition.Y - 60f && Main.myPlayer == Projectile.owner)
            {
                var screen = new Rectangle((int)Main.screenPosition.X, (int)Main.screenPosition.Y, Main.screenWidth, Main.screenHeight);
                var candidates = Main.npc.Where(n => n.active && n.CanBeChasedBy() && screen.Intersects(n.Hitbox)).ToList();
                var bosses = candidates.Where(n => n.boss).ToList();
                if (bosses.Count > 0)
                    candidates = bosses;
                if (candidates.Count == 0)
                {
                    Projectile.Kill();
                    return;
                }
                NPC t = candidates[Main.rand.Next(candidates.Count)];
                Projectile.ai[0] = 1f;
                Projectile.ai[1] = t.whoAmI;
                Projectile.Center = new Vector2(t.Center.X, Main.screenPosition.Y - 40f);
                Projectile.velocity = new Vector2(0f, 16f);
                Projectile.penetrate = 1;
                Projectile.timeLeft = 300;
                Projectile.ResetLocalNPCHitImmunity();
                Projectile.netUpdate = true;
            }
            Lighting.AddLight(Projectile.Center, 0.9f, 0.3f, 0.3f);
        }

        public override bool? CanHitNPC(NPC target) => Projectile.ai[0] == 0f && target.Center.Y > Projectile.Center.Y + 400f ? false : null;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Planetary(target);
            if (Projectile.ai[0] == 1f && Main.myPlayer == Projectile.owner)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PlanetariumBlast>(), Projectile.damage, 0f, Projectile.owner);
        }

        public static void Planetary(NPC target)
        {
            if (Main.rand.NextBool(4))
                target.AddBuff(ModContent.BuffType<Vaporfied>(), 90);
            if (Main.rand.NextBool(4))
                target.AddBuff(ModContent.BuffType<HolyFlames>(), 90);
            if (Main.rand.NextBool(4))
                target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 90);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color c = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.5f + Projectile.whoAmI * 0.13f) % 1f, 1f, 0.65f);
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), c,
                Projectile.velocity.ToRotation(), new Vector2(1f, 0.5f), new Vector2(60f, 5f), SpriteEffects.None);
            return false;
        }
    }

    public class PlanetariumBlast : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 96;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.4f }, Projectile.Center);
            for (int i = 0; i < 16; i++)
                Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(5f, 5f), 0,
                    Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 1.2f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => PlanetariumLaser.Planetary(target);
    }

    /// <summary>
    /// Wiki : Corrupt Hypno Flute.txt — notes rouges qui rebondissent et traversent tout pendant 5 s ; Corrupt Hypnotization
    /// 7 s (60 PV/s). Un ennemi tué sous ce debuff revient en fantôme hypnotisé : même IA, 75 % des dégâts de base de
    /// l'arme, plus lent, ne prend plus de dégâts et meurt au bout de 80 s. Boss, mini-boss et ennemis de Godseeker Mode
    /// immunisés. Lâché par Pandora, the Hypnotized Witch (TODO).
    /// [choix] « Ennemi de Godseeker Mode » = plus de 5000 PV de base ; le fantôme frappe les ennemis qu'il touche (une fois
    /// par 20 images) et ses projectiles deviennent amicaux ; 40 % plus lent ; pas de butin.
    /// </summary>
    public class CorruptHypnoFlute : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 28;
            Item.damage = 95;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 15;
            Item.useTime = Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item26;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 15);
            Item.shoot = ModContent.ProjectileType<RedMusicNote>();
            Item.shootSpeed = 6f;
        }
    }

    public class RedMusicNote : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.QuarterNote;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.X * 0.05f;

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<CorruptHypnotization>(), 420);
            target.GetGlobalNPC<HypnoGhost>().FluteDamage = Math.Max(1, (int)(ModContent.GetInstance<CorruptHypnoFlute>().Item.damage * 0.75f));
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 40, 60);
    }

    /// <summary>Fantôme hypnotisé (Corrupt Hypno Flute) : attaque les ennemis, 80 s, ne prend plus de dégâts.</summary>
    public class HypnoGhost : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public int Timer, FluteDamage;
        public bool Ghost => Timer > 0;
        private readonly int[] cooldowns = new int[Main.maxNPCs];

        public static bool Eligible(NPC npc) => !npc.boss && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type] && !npc.townNPC && !npc.friendly
            && !NPCID.Sets.CountsAsCritter[npc.type] && npc.realLife < 0 && ContentSamples.NpcsByNetId.TryGetValue(npc.type, out var sample)
            && sample.lifeMax <= 5000;

        public override void OnKill(NPC npc)
        {
            if (Ghost || Main.netMode == NetmodeID.MultiplayerClient || !npc.HasBuff(ModContent.BuffType<CorruptHypnotization>()) || !Eligible(npc))
                return;
            int id = NPC.NewNPC(npc.GetSource_Death(), (int)npc.Center.X, (int)npc.Bottom.Y, npc.type);
            if (id < 0 || id >= Main.maxNPCs)
                return;
            NPC g = Main.npc[id];
            var gg = g.GetGlobalNPC<HypnoGhost>();
            gg.Timer = 80 * 60;
            gg.FluteDamage = FluteDamage > 0 ? FluteDamage : 71;
            g.friendly = true;
            g.dontTakeDamage = true;
            g.value = 0f;
            g.SpawnedFromStatue = true;
            g.netUpdate = true;
        }

        public override bool PreKill(NPC npc) => !Ghost;

        public override void PostAI(NPC npc)
        {
            if (!Ghost)
                return;
            npc.friendly = true;
            npc.dontTakeDamage = true;
            npc.position -= npc.velocity * 0.4f;
            if (--Timer <= 0)
            {
                npc.active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
                return;
            }
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (NPC other in Main.ActiveNPCs)
            {
                if (cooldowns[other.whoAmI] > 0)
                    cooldowns[other.whoAmI]--;
                if (other.whoAmI == npc.whoAmI || other.friendly || other.dontTakeDamage || other.GetGlobalNPC<HypnoGhost>().Ghost
                    || cooldowns[other.whoAmI] > 0 || !other.Hitbox.Intersects(npc.Hitbox))
                    continue;
                other.SimpleStrikeNPC(FluteDamage, Math.Sign(other.Center.X - npc.Center.X));
                cooldowns[other.whoAmI] = 20;
            }
        }

        public override Color? GetAlpha(NPC npc, Color drawColor) => Ghost ? new Color(255, 80, 120, 120) * 0.75f : null;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(Timer);
            binaryWriter.Write(FluteDamage);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Timer = binaryReader.ReadInt32();
            FluteDamage = binaryReader.ReadInt32();
        }
    }

    /// <summary>Projectiles des fantômes hypnotisés : amicaux.</summary>
    public class HypnoGhostProjectile : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is EntitySource_Parent { Entity: NPC npc } && npc.active && npc.GetGlobalNPC<HypnoGhost>().Ghost && projectile.hostile)
            {
                projectile.hostile = false;
                projectile.friendly = true;
            }
        }
    }

    /// <summary>
    /// Clic droit maintenu sur un ennemi avec le Quadlens Staff ou la Vitreomance : un sceau grandit sur lui (le sbire lit
    /// <see cref="Progress"/>). [choix] 2 s pour le Quadlens Staff, 5 s pour la Vitreomance (page) ; l'assaut dure 10 s.
    /// </summary>
    public class SigilPlayer : ModPlayer
    {
        public int Target = -1, Progress, Assault;

        public static int Needed(int itemType) => itemType == ModContent.ItemType<Vitreomance>() ? 300 : 120;

        public override void PostUpdate()
        {
            if (Assault > 0)
            {
                Assault--;
                if (Target < 0 || !Main.npc[Target].active)
                    Assault = 0;
                return;
            }
            if (Player.whoAmI != Main.myPlayer)
                return;
            int held = Player.HeldItem.type;
            bool staff = held == ModContent.ItemType<QuadlensStaff>() || held == ModContent.ItemType<Vitreomance>();
            NPC hovered = staff && Main.mouseRight && !Player.mouseInterface
                ? Main.npc.FirstOrDefault(n => n.active && n.CanBeChasedBy() && n.Hitbox.Contains(Main.MouseWorld.ToPoint()))
                : null;
            if (hovered == null)
            {
                Progress = 0;
                return;
            }
            if (hovered.whoAmI != Target)
                Progress = 0;
            Target = hovered.whoAmI;
            Progress++;
            float size = 20f + 40f * Progress / Needed(held);
            var d = Dust.NewDustPerfect(hovered.Center + Main.rand.NextVector2CircularEdge(size, size), DustID.RainbowMk2, Vector2.Zero, 0,
                Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 1f);
            d.noGravity = true;
            if (Progress >= Needed(held))
            {
                Progress = 0;
                Assault = 600;
                SoundEngine.PlaySound(SoundID.Item29, hovered.Center);
            }
        }
    }

    /// <summary>
    /// Wiki : Quadlens Staff.txt — 4 places de sbire pour une masse d'yeux soudés qui tire sur les ennemis ; clic droit
    /// maintenu sur un ennemi : un sceau grandit ; plein, la masse se sépare en 5 yeux qui assaillent la cible en lâchant
    /// des feux follets. Une seule masse. [choix] Tir toutes les 25 images (4 éléments à tour de rôle) ; pendant l'assaut,
    /// chaque œil tire toutes les 20 images et un feu follet part toutes les 30 images ; feux follets à 50 %.
    /// </summary>
    public class QuadlensStaff : WikiMinionStaff
    {
        protected override int Damage => 129;
        protected override int Rarity => ItemRarityID.Purple;
        protected override int SellCopper => 40000;
        protected override int BuffType => ModContent.BuffType<ElementalEyeMassBuff>();
        protected override int MinionType => ModContent.ProjectileType<ElementalEyeMass>();
        protected override float Knockback => 1f;
        protected override int UseTime => 29;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = Item.height = 62;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;
    }

    /// <summary>
    /// Wiki : Vitreomance.txt — 5 places de sbire pour 5 Miracle Blighted Eyes qui alternent : foncer en ligne, tirer des
    /// traits exo qui cherchent, tourner près des ennemis avec des pétales (hitbox plus grande). Clic droit maintenu 5 s sur
    /// un ennemi : les yeux se placent en étoile autour de lui et tirent de grands rayons exo vers l'intérieur. Un seul
    /// essaim. [choix] Chaque mode dure 4 s ; rayons toutes les 40 images pendant 10 s.
    /// </summary>
    public class Vitreomance : WikiMinionStaff
    {
        protected override int Damage => 213;
        protected override int Rarity => ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
        protected override int SellCopper => 210000;
        protected override int BuffType => ModContent.BuffType<MiracleBlightedEyesBuff>();
        protected override int MinionType => ModContent.ProjectileType<MiracleBlightedEye>();
        protected override float Knockback => 3f;
        protected override int UseTime => 16;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = Item.height = 82;
            Item.mana = 20;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);
            for (int i = 0; i < 5; i++)
            {
                int p = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI, 0f, i);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = Item.damage;
            }
            return false;
        }
    }

    /// <summary>Masse d'yeux élémentaires (Quadlens Staff). Pendant l'assaut, elle se dessine en 5 yeux autour de la cible.</summary>
    public class ElementalEyeMass : WikiMinion
    {
        protected override int BuffType => ModContent.BuffType<ElementalEyeMassBuff>();
        protected override float Slots => 4f;

        private SigilPlayer Sigil => Owner.GetModPlayer<SigilPlayer>();

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 40;
        }

        public override void AI()
        {
            if (!KeepAlive())
                return;
            Projectile.ai[0]++;
            int dmg = Projectile.damage;
            if (Sigil.Assault > 0 && Sigil.Target >= 0)
            {
                NPC t = Main.npc[Sigil.Target];
                Projectile.velocity = (t.Center - Projectile.Center) * 0.15f;
                if (Main.myPlayer == Projectile.owner)
                {
                    if (Projectile.ai[0] % 20 == 0)
                        for (int i = 0; i < 5; i++)
                        {
                            Vector2 eye = EyePos(t, i);
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), eye, (t.Center - eye).SafeNormalize(Vector2.UnitY) * 14f,
                                ModContent.ProjectileType<EyeBolt>(), dmg, 1f, Projectile.owner, i % 4);
                        }
                    if (Projectile.ai[0] % 30 == 0)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), t.Center + Main.rand.NextVector2CircularEdge(120f, 120f), Main.rand.NextVector2Circular(4f, 4f),
                            ModContent.ProjectileType<EyeWisp>(), dmg / 2, 0f, Projectile.owner);
                }
                return;
            }
            NPC target = Projectile.Center.MinionHoming(900f, Owner);
            Idle();
            if (target != null && Projectile.ai[0] % 25 == 0 && Main.myPlayer == Projectile.owner)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 14f,
                    ModContent.ProjectileType<EyeBolt>(), dmg, 1f, Projectile.owner, (int)(Projectile.ai[0] / 25) % 4);
        }

        private Vector2 EyePos(NPC t, int i) => t.Center + new Vector2(t.width / 2f + 70f, 0f).RotatedBy(MathHelper.TwoPi * i / 5 + Projectile.ai[0] * 0.03f);

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            if (Sigil.Assault > 0 && Sigil.Target >= 0)
            {
                NPC t = Main.npc[Sigil.Target];
                for (int i = 0; i < 5; i++)
                    Main.EntitySpriteDraw(tex, EyePos(t, i) - Main.screenPosition, null, lightColor, 0f, tex.Size() / 2f, 0.55f, SpriteEffects.None);
                return false;
            }
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, 0f, tex.Size() / 2f, 1f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Trait d'un œil élémentaire : ai[0] = élément (0 feu, 1 glace, 2 poison, 3 électricité).</summary>
    public class EyeBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        private static readonly Color[] Colors = { new(255, 120, 40), new(120, 200, 255), new(120, 230, 80), new(255, 240, 90) };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 90;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            var d = Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Vector2.Zero, 0, Colors[(int)Projectile.ai[0] % 4], 1.1f);
            d.noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            switch ((int)Projectile.ai[0] % 4)
            {
                case 0: target.AddBuff(BuffID.OnFire, 120); break;
                case 1: target.AddBuff(BuffID.Frostburn, 120); break;
                case 2: target.AddBuff(BuffID.Poisoned, 120); break;
                default: target.AddBuff(BuffID.Electrified, 120); break;
            }
        }
    }

    /// <summary>Feu follet de l'assaut du Quadlens Staff : cherche la cible.</summary>
    public class EyeWisp : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 900f, 11f, 15f);
            var d = Dust.NewDustPerfect(Projectile.Center, DustID.Wraith, Vector2.Zero, 100, default, 1.3f);
            d.noGravity = true;
        }
    }

    /// <summary>Miracle Blighted Eye (Vitreomance) : ai[1] = rang dans l'essaim (0-4).</summary>
    public class MiracleBlightedEye : WikiMinion
    {
        protected override int BuffType => ModContent.BuffType<MiracleBlightedEyesBuff>();

        private SigilPlayer Sigil => Owner.GetModPlayer<SigilPlayer>();
        private int Mode => (int)(Projectile.ai[0] / 240) % 3;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 36;
        }

        public override void AI()
        {
            if (!KeepAlive())
                return;
            Projectile.ai[0]++;
            int rank = (int)Projectile.ai[1];
            Projectile.scale = 1f;
            if (Sigil.Assault > 0 && Sigil.Target >= 0)
            {
                // Étoile autour de la cible, rayons vers l'intérieur
                NPC t = Main.npc[Sigil.Target];
                Vector2 spot = t.Center + new Vector2(0f, -(t.height / 2f + 180f)).RotatedBy(MathHelper.TwoPi * rank / 5);
                Projectile.velocity = (spot - Projectile.Center) * 0.2f;
                Projectile.rotation = (t.Center - Projectile.Center).ToRotation();
                if (Projectile.ai[0] % 40 == 0 && Main.myPlayer == Projectile.owner)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitY),
                        ModContent.ProjectileType<VitreoBeam>(), Projectile.damage * 2, 0f, Projectile.owner);
                return;
            }
            NPC target = Projectile.Center.MinionHoming(1000f, Owner);
            if (target == null)
            {
                Idle();
                Projectile.rotation = Projectile.velocity.X * 0.05f;
                return;
            }
            switch (Mode)
            {
                case 0: // fonce en ligne
                    if (Projectile.ai[0] % 40 == rank * 8)
                        Projectile.velocity = Projectile.SafeDirectionTo(target.Center) * 22f;
                    Projectile.rotation = Projectile.velocity.ToRotation();
                    break;
                case 1: // traits exo qui cherchent
                {
                    Vector2 spot = target.Center + new Vector2(260f, 0f).RotatedBy(MathHelper.TwoPi * rank / 5);
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, (spot - Projectile.Center) * 0.1f, 0.2f);
                    Projectile.rotation = (target.Center - Projectile.Center).ToRotation();
                    if (Projectile.ai[0] % 30 == rank * 6 && Main.myPlayer == Projectile.owner)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 12f,
                            ModContent.ProjectileType<VitreoBolt>(), Projectile.damage, 1f, Projectile.owner);
                    break;
                }
                default: // tourne près de l'ennemi, pétales
                {
                    Vector2 spot = target.Center + new Vector2(target.width / 2f + 50f, 0f).RotatedBy(Projectile.ai[0] * 0.08f + MathHelper.TwoPi * rank / 5);
                    Projectile.velocity = (spot - Projectile.Center) * 0.3f;
                    Projectile.rotation += 0.2f;
                    Projectile.scale = 1.5f;
                    break;
                }
            }
        }

        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            if (Projectile.scale > 1f)
                hitbox.Inflate(18, 18);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            if (Projectile.scale > 1f)
                for (int i = 0; i < 6; i++)
                {
                    Vector2 petal = new Vector2(26f, 0f).RotatedBy(Projectile.rotation + MathHelper.TwoPi * i / 6);
                    Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center + petal - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                        new Color(255, 150, 210, 160), petal.ToRotation(), new Vector2(0.5f), new Vector2(22f, 10f), SpriteEffects.None);
                }
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, tex.Size() / 2f, 0.8f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Trait exo d'un Miracle Blighted Eye : cherche les ennemis.</summary>
    public class VitreoBolt : EyeWisp
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 120;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 900f, 14f, 12f);
            var d = Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Vector2.Zero, 0, Main.hslToRgb((Main.GlobalTimeWrappedHourly + Projectile.whoAmI * 0.1f) % 1f, 1f, 0.6f), 1f);
            d.noGravity = true;
        }
    }

    /// <summary>Grand rayon exo (Vitreomance) : trait de 600 px vers la cible pendant 20 images, traverse.</summary>
    public class VitreoBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";
        private const float Length = 600f;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 20;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();

        public override bool ShouldUpdatePosition() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitY) * Length, 18f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color c = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.7f) % 1f, 1f, 0.7f) * (Projectile.timeLeft / 20f);
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), c,
                Projectile.rotation, new Vector2(0f, 0.5f), new Vector2(Length, 14f), SpriteEffects.None);
            return false;
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    using global::CalamityFandom.Content.Items.Weapons.Lot1130;

    public class ElementalEyeMassBuff : WikiMinionBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/ElementalEyeMassBuff";
        protected override int MinionType => ModContent.ProjectileType<ElementalEyeMass>();
    }

    public class MiracleBlightedEyesBuff : WikiMinionBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Lot1130/MiracleBlightedEyesBuff";
        protected override int MinionType => ModContent.ProjectileType<MiracleBlightedEye>();
    }

    /// <summary>Wiki : Corrupt Hypno Flute.txt — Corrupt Hypnotization : 60 PV/s.</summary>
    public class CorruptHypnotization : WikiDebuff
    {
        protected override int NPCLoss => 60;
        protected override int PlayerLoss => 60;
    }
}
