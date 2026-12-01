using System;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Projectiles.Weapons1119m;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

// Lot du 01/12 (11) : coverings du wiki : Determination Breaker, Brain of the Legendary, Jewel Core, Void Artifact, Butcher's
// Glove. Sources absentes : l'Esserwyrm (Jewel Core).

namespace CalamityFandom.Content.Items.Accessories.Lot1201
{
    /// <summary>
    /// Wiki : Determination Breaker.txt (contenu historique, recette du wiki) — plus d'invincibilité après un coup ; toucher la
    /// lave tue d'un coup.
    /// </summary>
    public class DeterminationBreaker : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(silver: 80);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<CoveringsPlayer1201>().Determination = true;
    }

    /// <summary>
    /// Wiki : Brain of the Legendary.txt (contenu historique) — +25 défense, +20 % dégâts, +25 % réduction des dégâts, Rage +2 s,
    /// +20 % vie max, +50 % vitesse de minage, +4 sbires, les sbires ont 5 % de chances de Confused, +40 % dégâts d'invocation,
    /// des Little Blood Demons (40 dégâts de contact) pour chaque place de sbire, dégâts de l'Adrénaline +20 %.
    /// [choix] Un Little Blood Demon par place de sbire maximale (« for every minion slot »), qui ne prend pas de place ; ils tournent autour du joueur et foncent sur l'ennemi le plus proche.
    /// </summary>
    public class BrainoftheLegendary : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 46;
            Item.height = 44;
            Item.accessory = true;
            Item.defense = 25;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(platinum: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.2f;
            player.endurance += 0.25f;
            player.statLifeMax2 += player.statLifeMax / 5;
            player.pickSpeed -= 0.5f;
            player.maxMinions += 4;
            player.GetDamage(DamageClass.Summon) += 0.4f;
            var cal = player.Calamity();
            cal.RageDuration += 120;
            if (cal.adrenalineModeActive)
                player.GetDamage(DamageClass.Generic) += 0.2f;
            var mp = player.GetModPlayer<CoveringsPlayer1201>();
            mp.Brain = true;
            mp.Demons = Math.Max(mp.Demons, player.maxMinions);
        }
    }

    /// <summary>Wiki : Jewel Core.txt (contenu historique) — 20 % de chances d'Evercold 3 s à chaque attaque. Lâché par l'Esserwyrm (TODO).</summary>
    public class JewelCore : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = Item.height = 48;
            Item.accessory = true;
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(gold: 30);
        }

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<CoveringsPlayer1201>().Jewel = true;
    }

    /// <summary>
    /// Wiki : Void Artifact.txt (contenu historique) — +100 % vie max, les « elementals » ne l'attaquent plus, un allié (Void Man)
    /// lance des orbes du vide qui infligent Nullified (= Envoidment) 3 s. [choix] « Elementals » : les Granite Elementals, Sand
    /// Elementals et Cosmic Elementals ne lui font plus de dégâts ; le « double xp » de la prose ne correspond à rien dans
    /// Terraria (pas fait) ; orbe toutes les 40 images à 200 dégâts.
    /// </summary>
    public class VoidArtifact : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 52;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>();
            Item.value = Item.sellPrice(platinum: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += player.statLifeMax;
            player.GetModPlayer<CoveringsPlayer1201>().Void = true;
        }
    }

    /// <summary>
    /// Wiki : Butcher's Glove.txt — un coup de mêlée fait saigner 3 s (30 PV/s) ; chaque coup ajoute au saignement jusqu'à un
    /// seuil (150 de base) ; au seuil, explosion sanguine (8 blocs, traverse tout, 150 dégâts fixes, puis le reste du saignement
    /// × 1,5 d'un coup) ; plus l'arme est lente, plus le saignement est fort et le seuil bas. Touche « Machete » : machette sur
    /// une chaîne (peu de gravité, ne blesse pas) ; elle tire le joueur vers ce qu'elle touche ; sur un ennemi, il le traverse et
    /// provoque une explosion plus forte (12 blocs, 750 × bonus de mêlée, Vulnerability Hex 2 s) ; maintenir jusqu'à 2 s
    /// augmente dégâts, durée et vitesse ; rappuyer la ramène ; au retour, Weak Hands 2 s (plus de machette). Revengeance.
    /// [choix] Saignement par coup = 30 × (temps d'utilisation / 20) ; seuil = 150 × 20 / temps d'utilisation (au moins 60).
    /// </summary>
    public class ButchersGlove : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 40;
            Item.accessory = true;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 2);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (CalamityWorld.revenge)
                player.GetModPlayer<CoveringsPlayer1201>().Butcher = true;
        }
    }

    public class CoveringsPlayer1201 : ModPlayer
    {
        public bool Determination, Brain, Jewel, Void, Butcher;
        public int Demons, MacheteCharge;
        public static ModKeybind MacheteKey;

        public override void Load() => MacheteKey = KeybindLoader.RegisterKeybind(Mod, "ButcherMachete", "Q");
        public override void Unload() => MacheteKey = null;

        public override void ResetEffects()
        {
            Determination = Brain = Jewel = Void = Butcher = false;
            Demons = 0;
        }

        public override void PostUpdateEquips()
        {
            if (Determination)
            {
                Player.immuneTime = Math.Min(Player.immuneTime, 0);
                if (Player.lavaWet && !Player.dead && Player.whoAmI == Main.myPlayer)
                    Player.KillMe(PlayerDeathReason.ByOther(2), 9999, 0);
            }
            if (Player.whoAmI != Main.myPlayer)
                return;
            Summon(Brain, ModContent.ProjectileType<LittleBloodDemon>(), Demons, 40);
            Summon(Void, ModContent.ProjectileType<VoidManAlly>(), 1, 200);
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            if (Determination)
                Player.immuneTime = 0;
        }

        private void Summon(bool on, int type, int count, int damage)
        {
            int have = Player.ownedProjectileCounts[type];
            if (!on || have >= count)
                return;
            for (int i = have; i < count; i++)
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, type, damage, 2f, Player.whoAmI, i);
        }

        public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot)
        {
            // Void Artifact : les « elementals » ne l'attaquent plus
            if (Void && (npc.type is NPCID.GraniteFlyer or NPCID.SandElemental || npc.type == ModContent.NPCType<Legacy.NPCs.NormalNPCs.CosmicElemental>()))
                return false;
            return true;
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnAnyHit(target, item.DamageType, item.useAnimation);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) =>
            OnAnyHit(target, proj.DamageType, Player.HeldItem.useAnimation);

        private void OnAnyHit(NPC target, DamageClass type, int useTime)
        {
            if (Jewel && Main.rand.NextBool(5))
                target.AddBuff(ModContent.BuffType<Evercold>(), 180);
            if (Butcher && type.CountsAsClass(DamageClass.Melee))
                target.GetGlobalNPC<ButcherBleed>().Add(target, Player, useTime);
            if (Brain && type.CountsAsClass(DamageClass.Summon) && Main.rand.NextBool(20))
                target.AddBuff(BuffID.Confused, 180);
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!Butcher || MacheteKey == null)
                return;
            int machete = ModContent.ProjectileType<ButcherMachete>();
            if (MacheteKey.JustPressed && Player.ownedProjectileCounts[machete] > 0)
            {
                // Rappuyer : la machette revient tout de suite
                foreach (Projectile p in Main.ActiveProjectiles)
                    if (p.owner == Player.whoAmI && p.type == machete)
                        p.ai[0] = 2f;
                return;
            }
            if (MacheteKey.Current && !Player.HasBuff<WeakHands>() && Player.ownedProjectileCounts[machete] == 0)
                MacheteCharge = Math.Min(120, MacheteCharge + 1);
            if (MacheteKey.JustReleased && MacheteCharge > 0)
            {
                float power = 1f + MacheteCharge / 120f;
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX) * 16f * power,
                    machete, 0, 0f, Player.whoAmI, 0f, power);
                MacheteCharge = 0;
            }
        }
    }

    /// <summary>Saignement du Butcher's Glove : s'accumule jusqu'au seuil, puis explosion sanguine.</summary>
    public class ButcherBleed : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public float Stored;
        public int Timer, Owner = -1;

        public void Add(NPC npc, Player player, int useTime)
        {
            float slow = Math.Max(0.5f, useTime / 20f);
            Stored += 30f * slow;
            Timer = 180;
            Owner = player.whoAmI;
            float threshold = Math.Max(60f, 150f / slow);
            if (Stored >= threshold && Main.myPlayer == player.whoAmI)
            {
                Projectile.NewProjectile(player.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<ButcherSanguineExplosion>(), 150, 0f, player.whoAmI, 8 * 16f);
                npc.SimpleStrikeNPC((int)(Stored * 1.5f), 0, false, 0f, null, false, 0, true);
                Stored = 0f;
            }
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (Timer <= 0)
                return;
            Timer--;
            if (npc.lifeRegen > 0)
                npc.lifeRegen = 0;
            npc.lifeRegen -= 60;
            if (damage < 10)
                damage = 10;
            if (Timer == 0)
                Stored = 0f;
        }
    }

    /// <summary>Explosion sanguine (ai[0] = rayon ; ai[1] = 1 : la forte, avec Vulnerability Hex).</summary>
    public class ButcherSanguineExplosion : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 4;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Vector2 c = Projectile.Center;
            Projectile.width = Projectile.height = (int)(Projectile.ai[0] * 2f);
            Projectile.Center = c;
            SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = -0.4f, Volume = 1.2f }, c);
            for (int i = 0; i < 50; i++)
                Dust.NewDustPerfect(c, DustID.Blood, Main.rand.NextVector2Circular(Projectile.ai[0] / 12f, Projectile.ai[0] / 12f), 0, default, 2f);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DisableCrit();

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[1] > 0f)
                target.AddBuff(ModContent.BuffType<VulnerabilityHex>(), (int)(120 * Projectile.ai[1]));
        }
    }

    /// <summary>Machette sur une chaîne : ai[0] = 0 lancée, 1 accrochée (bloc), 2 retour ; ai[1] = puissance (1 à 2).</summary>
    public class ButcherMachete : ModProjectile
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.BladeofGrass;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        private Player Owner => Main.player[Projectile.owner];

        public override bool? CanDamage() => Projectile.ai[0] == 0f ? null : false;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SetMaxDamage(1);

        public override void AI()
        {
            Player p = Owner;
            Projectile.rotation += 0.4f;
            switch (Projectile.ai[0])
            {
                case 0:
                    Projectile.velocity.Y += 0.08f;
                    if (Projectile.Distance(p.Center) > 600f)
                        Projectile.ai[0] = 2f;
                    break;
                case 1:
                    // Accrochée à un bloc : tire le joueur comme un grappin
                    Projectile.velocity = Vector2.Zero;
                    p.velocity = p.DirectionTo(Projectile.Center) * 16f;
                    p.fallStart = (int)(p.position.Y / 16f);
                    if (p.Distance(Projectile.Center) < 40f)
                        Projectile.ai[0] = 2f;
                    break;
                default:
                    Projectile.tileCollide = false;
                    Projectile.velocity = Projectile.DirectionTo(p.Center) * 22f;
                    if (Projectile.Distance(p.Center) < 30f)
                    {
                        p.AddBuff(ModContent.BuffType<WeakHands>(), 120);
                        Projectile.Kill();
                    }
                    break;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[0] == 0f)
            {
                Projectile.ai[0] = 1f;
                SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            }
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Sur un ennemi : le joueur est lancé à travers lui, forte explosion sanguine
            Player p = Owner;
            p.velocity = p.DirectionTo(target.Center) * 24f;
            p.immune = true;
            p.immuneTime = Math.Max(p.immuneTime, 30);
            if (Main.myPlayer == Projectile.owner)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<ButcherSanguineExplosion>(),
                    (int)(p.GetTotalDamage(DamageClass.Melee).ApplyTo(750) * Projectile.ai[1]), 0f, Projectile.owner, 12 * 16f, Projectile.ai[1]);
            Projectile.ai[0] = 2f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player p = Owner;
            Vector2 to = Projectile.Center - p.MountedCenter;
            Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, p.MountedCenter - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(120, 120, 130),
                to.ToRotation(), new Vector2(0f, 0.5f), new Vector2(to.Length(), 2f), SpriteEffects.None);
            return true;
        }
    }

    /// <summary>Little Blood Demon : tourne autour du joueur et fonce sur l'ennemi proche (contact 40) ; ne prend pas de place de sbire.</summary>
    public class LittleBloodDemon : ModProjectile
    {
        public override void SetStaticDefaults() => ProjectileID.Sets.MinionTargettingFeature[Type] = true;

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.scale = 0.6f;
        }

        protected virtual bool Keep(CoveringsPlayer1201 mp) => mp.Brain && Projectile.ai[0] < mp.Demons;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            var mp = owner.GetModPlayer<CoveringsPlayer1201>();
            if (owner.dead || !Keep(mp))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            NPC target = Projectile.Center.MinionHoming(600f, owner);
            if (target != null)
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 14f, 0.08f);
            else
            {
                Vector2 spot = owner.Center + (Main.GlobalTimeWrappedHourly * 2f + Projectile.ai[0] * 0.8f).ToRotationVector2() * 70f;
                Projectile.velocity = (spot - Projectile.Center) * 0.15f;
            }
            Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
        }
    }

    /// <summary>Void Man (Void Artifact) : flotte près du joueur et lance des orbes du vide (Nullified / Envoidment 3 s).</summary>
    public class VoidManAlly : LittleBloodDemon
    {
        protected override bool Keep(CoveringsPlayer1201 mp) => mp.Void;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.scale = 0.8f;
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            var mp = owner.GetModPlayer<CoveringsPlayer1201>();
            if (owner.dead || !Keep(mp))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Vector2 spot = owner.Center + new Vector2(-owner.direction * 50f, -50f);
            Projectile.velocity = (spot - Projectile.Center) * 0.12f;
            Projectile.spriteDirection = owner.direction;
            NPC target = Projectile.Center.MinionHoming(800f, owner);
            if (target != null && Main.myPlayer == Projectile.owner && ++Projectile.localAI[0] % 40 == 0)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionTo(target.Center) * 10f, ModContent.ProjectileType<VoidOrb>(),
                    Projectile.damage, 1f, Projectile.owner);
        }
    }

    public class VoidOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            CalamityUtils.HomeInOnNPC(Projectile, true, 800f, 10f, 15f);
            Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Vector2.Zero, 100, Color.Black, 1.4f).noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Envoidment>(), 180);
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Weak Hands (Butcher's Glove) : plus de machette pendant 2 s.</summary>
    public class WeakHands : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Weak;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
    }

    /// <summary>
    /// Wiki : Envoidment.txt (« Nullified » du Void Artifact) — défense et réduction des dégâts à 0 ; après 3 s, perte de vie
    /// qui monte d'un point par image (1 PV/s au départ, 900 PV/s au plus après 15 s).
    /// </summary>
    public class Envoidment : WikiDebuff
    {
        public override int NPCDefenseLoss(NPC npc, int buffTime) => npc.defense;

        protected override void UpdateNPC(NPC npc, int buffTime)
        {
            npc.Calamity().DR = 0f;
            var g = npc.GetGlobalNPC<EnvoidmentNPC>();
            g.Time++;
            if (g.Time > 180)
            {
                int loss = Math.Min(900, g.Time - 180);
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= loss * 2;
            }
        }
    }

    public class EnvoidmentNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public int Time;

        public override void ResetEffects(NPC npc)
        {
            if (!npc.HasBuff(ModContent.BuffType<Envoidment>()))
                Time = 0;
        }
    }
}
