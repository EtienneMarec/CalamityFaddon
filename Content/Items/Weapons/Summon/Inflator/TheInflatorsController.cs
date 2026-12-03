using System;
using System.Collections.Generic;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Items.Weapons.Summon.Inflator
{
    /// <summary>
    /// Wiki : The Inflator_s Controller.txt — arme d'invocation de Hardmode lâchée par The Plaguebringer Goliath (butin de
    /// la page). Tenue, Bloonarius flotte au-dessus du joueur ; maintenir le clic charge 30 bloons (Bloonarius tremble une
    /// fois plein) qui sont crachés au relâchement. Le type des bloons dépend de la vie du joueur (tableau de la page).
    /// [choix] Un bloon stocké toutes les 10 images (temps d'utilisation) : charge complète en 5 s ; relâché avant, il
    /// crache ce qu'il a. 50 de mana au début de la charge. Les bloons ne se divisent qu'en touchant un ennemi (pas un
    /// bloc) et plus aucun petit bloon n'apparaît au-delà de 250 bloons du joueur. DDT : +45 dégâts des sbires contre la
    /// cible pendant 5 s. Images des bloons : dessins provisoires (docs/SPRITES.md).
    /// </summary>
    public class TheInflatorsController : ModItem
    {
        public const int MaxBloons = 30, TicksPerBloon = 10;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 36;
            Item.damage = 150;
            Item.knockBack = 3f;
            Item.mana = 50;
            Item.useTime = TicksPerBloon;
            Item.useAnimation = TicksPerBloon;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.channel = true;
            Item.noMelee = true;
            Item.autoReuse = false;
            Item.DamageType = DamageClass.Summon;
            Item.shoot = ModContent.ProjectileType<InflatorCharge>();
            Item.shootSpeed = 1f;
            Item.UseSound = SoundID.Item34;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(gold: 20);
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[ModContent.ProjectileType<InflatorCharge>()] == 0;

        public override void HoldItem(Player player)
        {
            player.AddBuff(ModContent.BuffType<BloonariusPresence>(), 2);
            int type = ModContent.ProjectileType<BloonariusMinion>();
            if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[type] == 0)
                Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center - new Vector2(0f, 120f), Vector2.Zero, type, 0, 0f, player.whoAmI);
        }

        /// <summary>Chances de la page (100 %, 75 %, 50 %, 25 % de vie) et limites, par type : MOAB, BFB, ZOMG, DDT, BAD.</summary>
        private static readonly (Bloon.Kind kind, int limit, float[] chance)[] Table =
        {
            (Bloon.Kind.BAD, 1, new[] { 0f, 0.0243f, 0.0861f, 0.1212f }),
            (Bloon.Kind.ZOMG, 5, new[] { 0.05f, 0.111f, 0.235f, 0.268f }),
            (Bloon.Kind.DDT, 3, new[] { 0.0133f, 0.1033f, 0.2133f, 0.3333f }),
            (Bloon.Kind.BFB, 10, new[] { 0.10f, 0.254f, 0.186f, 0.129f }),
            (Bloon.Kind.MOAB, 30, new[] { 0.50f, 0.303f, 0.157f, 0.0666f }),
        };

        private static float Chance(float[] c, float life)
        {
            float pos = Math.Clamp((1f - life) / 0.25f, 0f, 3f);
            int a = (int)Math.Floor(pos), b = Math.Min(a + 1, 3);
            return MathHelper.Lerp(c[a], c[b], pos - a);
        }

        /// <summary>Tire le type de chaque bloon stocké (céramiques remplacées selon la vie du joueur).</summary>
        public static List<Bloon.Kind> Roll(int count, float lifeRatio)
        {
            var result = new List<Bloon.Kind>();
            var used = new Dictionary<Bloon.Kind, int>();
            for (int n = 0; n < count; n++)
            {
                Bloon.Kind kind = Bloon.Kind.Ceramic;
                foreach (var (k, limit, chance) in Table)
                    if (used.GetValueOrDefault(k) < limit && Main.rand.NextFloat() < Chance(chance, lifeRatio))
                    {
                        kind = k;
                        break;
                    }
                used[kind] = used.GetValueOrDefault(kind) + 1;
                result.Add(kind);
            }
            void Guarantee(Bloon.Kind k)
            {
                if (count == 0 || result.Contains(k))
                    return;
                int i = result.IndexOf(Bloon.Kind.Ceramic);
                result[i >= 0 ? i : 0] = k;
            }
            // Au moins un DDT, et au moins un ZOMG à 25 % de vie ou moins (page).
            Guarantee(Bloon.Kind.DDT);
            if (lifeRatio <= 0.25f)
                Guarantee(Bloon.Kind.ZOMG);
            return result;
        }
    }

    public class BloonariusPresence : ModBuff
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Summon/Inflator/BloonariusPresence";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
    }

    /// <summary>Bloonarius : flotte au-dessus du joueur tant que l'arme est tenue ; grossit en se remplissant, tremble plein.</summary>
    public class BloonariusMinion : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Summon/Inflator/Bloonarius";

        public override void SetDefaults()
        {
            Projectile.width = 102;
            Projectile.height = 82;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.netImportant = true;
        }

        public static int Stored(Player owner)
        {
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == owner.whoAmI && p.type == ModContent.ProjectileType<InflatorCharge>())
                    return (int)p.ai[0];
            return 0;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<TheInflatorsController>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Vector2 home = owner.Center + new Vector2(0f, -110f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) * 6f);
            Projectile.Center = Vector2.Lerp(Projectile.Center, home, 0.2f);
            int stored = Stored(owner);
            Projectile.scale = 0.85f + 0.25f * stored / TheInflatorsController.MaxBloons;
            if (stored >= TheInflatorsController.MaxBloons)
                Projectile.position += Main.rand.NextVector2Circular(3f, 3f);
            Projectile.spriteDirection = owner.direction;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor * 0.95f, 0f, tex.Size() / 2f, Projectile.scale,
                Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
        }
    }

    /// <summary>Charge invisible : compte les bloons stockés (ai[0]) tant que le clic est tenu, puis les crache.</summary>
    public class InflatorCharge : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Summon/Inflator/BloonSmall";

        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.hide = true;
            Projectile.timeLeft = 2;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<TheInflatorsController>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = owner.Center;
            owner.itemTime = owner.itemAnimation = 2;
            owner.heldProj = Projectile.whoAmI;
            Projectile.timeLeft = 2;
            if (owner.channel && !owner.noItems && !owner.CCed)
            {
                if (++Projectile.ai[1] >= TheInflatorsController.TicksPerBloon && Projectile.ai[0] < TheInflatorsController.MaxBloons)
                {
                    Projectile.ai[1] = 0f;
                    Projectile.ai[0]++;
                    Projectile.netUpdate = true;
                }
                return;
            }
            if (Projectile.owner == Main.myPlayer)
                Spew(owner, (int)Projectile.ai[0], owner.GetWeaponDamage(owner.HeldItem), owner.GetWeaponKnockback(owner.HeldItem));
            Projectile.Kill();
        }

        private void Spew(Player owner, int count, int damage, float knockback)
        {
            Vector2 from = owner.Center - new Vector2(0f, 110f);
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == owner.whoAmI && p.type == ModContent.ProjectileType<BloonariusMinion>())
                    from = p.Center + new Vector2(0f, 20f);
            Vector2 aim = (Main.MouseWorld - from).SafeNormalize(Vector2.UnitX * owner.direction);
            SoundEngine.PlaySound(SoundID.Item95, from);
            float life = owner.statLife / (float)Math.Max(1, owner.statLifeMax2);
            foreach (Bloon.Kind kind in TheInflatorsController.Roll(count, life))
            {
                Vector2 velocity = aim.RotatedByRandom(0.45f) * Main.rand.NextFloat(9f, 14f);
                Bloon.Spawn(Projectile.GetSource_FromThis(), owner.whoAmI, kind, from, velocity, damage, knockback);
            }
        }
    }

    /// <summary>Bloon craché par Bloonarius ; ai[0] = type, ai[1] = dégâts de l'arme (pour les bloons qui en sortent).</summary>
    public class Bloon : ModProjectile
    {
        public enum Kind { Small, Ceramic, MOAB, BFB, ZOMG, DDT, BAD }

        public const int ChildCap = 250;
        public override string Texture => "CalamityFandom/Content/Items/Weapons/Summon/Inflator/BloonSmall";

        private Kind Type_ => (Kind)(int)Projectile.ai[0];
        private bool hitEnemy;

        private static readonly Color[] SmallColors = { Color.Red, Color.DeepSkyBlue, Color.LimeGreen, Color.Yellow, Color.HotPink, Color.White, Color.Black };

        public static float Multiplier(Kind kind) => kind switch
        {
            Kind.Small => 0.5f,
            Kind.Ceramic => 0.65f,
            Kind.MOAB => 1.25f,
            Kind.BFB => 2f,
            Kind.ZOMG => 1.5f,
            Kind.DDT => 1.25f,
            _ => 3f,
        };

        public static void Spawn(Terraria.DataStructures.IEntitySource source, int owner, Kind kind, Vector2 position, Vector2 velocity, int baseDamage, float knockback)
        {
            int dmg = Math.Max(1, (int)(baseDamage * Multiplier(kind)));
            Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<Bloon>(), dmg, knockback, owner, (int)kind, baseDamage, Main.rand.Next(SmallColors.Length));
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        private float Scale => Type_ switch
        {
            Kind.Small => 0.8f,
            Kind.Ceramic => 1.1f,
            Kind.MOAB => 1f,
            Kind.BFB => 1.4f,
            Kind.ZOMG => 1.8f,
            Kind.DDT => 0.9f,
            _ => 2.4f,
        };

        private bool Blimp => Type_ >= Kind.MOAB;

        private Color Tint => Type_ switch
        {
            Kind.Small => SmallColors[(int)Projectile.ai[2] % SmallColors.Length],
            Kind.Ceramic => new Color(170, 100, 50),
            Kind.MOAB => new Color(70, 130, 255),
            Kind.BFB => new Color(230, 50, 50),
            Kind.ZOMG => new Color(150, 230, 60),
            Kind.DDT => new Color(70, 75, 70),
            _ => new Color(160, 60, 210),
        };

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Vector2 size = Blimp ? new Vector2(40f, 20f) * Scale : new Vector2(14f, 16f) * Scale;
                Projectile.Resize((int)size.X, (int)size.Y);
            }
            // BFB et DDT cherchent un ennemi (page).
            if (Type_ == Kind.BFB || Type_ == Kind.DDT)
            {
                NPC target = Projectile.FindTargetWithinRange(600f);
                if (target != null)
                {
                    float speed = Math.Max(8f, Projectile.velocity.Length());
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * speed, 0.08f);
                }
            }
            else if (!Blimp)
                Projectile.velocity *= 0.99f;
            Projectile.rotation = Blimp ? Projectile.velocity.ToRotation() : Projectile.velocity.X * 0.05f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            hitEnemy = true;
            if (Type_ == Kind.DDT)
                target.GetGlobalNPC<BloonDDTMark>().Timer = 5 * 60;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item112 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
            for (int i = 0; i < 6; i++)
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.TintableDust, 0f, 0f, 0, Tint).noGravity = true;
            if (!hitEnemy || Projectile.owner != Main.myPlayer)
                return;
            int baseDamage = (int)Projectile.ai[1];
            var source = Projectile.GetSource_FromThis();
            int mine = 0;
            foreach (Projectile p in Main.ActiveProjectiles)
                if (p.owner == Projectile.owner && p.type == Projectile.type)
                    mine++;
            void Children(Kind kind, int count)
            {
                for (int i = 0; i < count && (kind != Kind.Small || mine < ChildCap); i++, mine++)
                    Spawn(source, Projectile.owner, kind, Projectile.Center, Main.rand.NextVector2CircularEdge(6f, 6f), baseDamage, Projectile.knockBack);
            }
            switch (Type_)
            {
                case Kind.Ceramic:
                    Children(Kind.Small, 3);
                    break;
                case Kind.MOAB:
                case Kind.DDT:
                    Children(Kind.Ceramic, 4);
                    break;
                case Kind.BFB:
                    Children(Kind.MOAB, 2);
                    break;
                case Kind.ZOMG:
                    for (int i = 0; i < 4; i++)
                        Projectile.NewProjectile(source, Projectile.Center, Main.rand.NextVector2Circular(2f, 2f), ModContent.ProjectileType<BloonPlagueCloud>(),
                            (int)(baseDamage * 0.8f), 0f, Projectile.owner);
                    Children(Kind.BFB, 2);
                    break;
                case Kind.BAD:
                    for (int i = 0; i < 10; i++)
                        Projectile.NewProjectile(source, Projectile.Center, Main.rand.NextVector2CircularEdge(9f, 9f), ModContent.ProjectileType<BloonShrapnel>(),
                            (int)(baseDamage * 0.9f), 1f, Projectile.owner);
                    Children(Kind.ZOMG, 2);
                    Children(Kind.DDT, 3);
                    break;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Blimp ? "CalamityFandom/Content/Items/Weapons/Summon/Inflator/BloonBlimp" : Texture).Value;
            Color color = Tint.MultiplyRGB(lightColor);
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, color, Projectile.rotation, tex.Size() / 2f, Scale,
                Blimp && Projectile.velocity.X < 0f ? SpriteEffects.FlipVertically : SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Nuage de peste du ZOMG : 80 % des dégâts, Plague et Sulphuric Poisoning 3 s.</summary>
    public class BloonPlagueCloud : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.ToxicCloud}";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 120;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            Projectile.alpha = 100;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.96f;
            Projectile.rotation += 0.02f;
            if (Projectile.timeLeft < 30)
                Projectile.alpha = Math.Min(255, Projectile.alpha + 6);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(120, 200, 60, 150) * Projectile.Opacity;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Plague>(), 3 * 60);
            target.AddBuff(ModContent.BuffType<SulphuricPoisoning>(), 3 * 60);
        }
    }

    /// <summary>Éclat du BAD : ralentit et reste sur place 3 s (90 % des dégâts).</summary>
    public class BloonShrapnel : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.CrystalShard}";

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 4;
            Projectile.timeLeft = 180;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.93f;
            Projectile.rotation += 0.2f;
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 140, 255, 200);
    }

    /// <summary>Marque du DDT : +45 dégâts des sbires contre la cible.</summary>
    public class BloonDDTMark : GlobalNPC
    {
        public int Timer;
        public override bool InstancePerEntity => true;

        public override void ResetEffects(NPC npc)
        {
            if (Timer > 0)
                Timer--;
        }

        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (Timer > 0 && (projectile.minion || ProjectileID.Sets.MinionShot[projectile.type] || projectile.sentry))
                modifiers.FlatBonusDamage += 45;
        }
    }
}
