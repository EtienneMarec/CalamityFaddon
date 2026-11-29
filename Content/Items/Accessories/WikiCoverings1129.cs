using System;
using System.Linq;
using CalamityFandom.Common.Debug;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using CalamityFandom.Common.WikiData;
using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader;

// Lot BI (29/11) : 14 « coverings » du wiki (valeurs des infobox, effets de la prose). Sources pas encore dans le jeu
// (TODO avec elles) : Exodygen (Exo Gel), The Forbidden Lantern (Shattered Module), Pathogen, Carcinogen, Hydrogen, Oxygen,
// Ionogen, Phytogen (leurs âmes) ; quête Elemental et Archmage pas faites.

namespace CalamityFandom.Content.Items.Accessories
{
    /// <summary>Wiki : The Progression.txt — +10 % de mana max ; chaque dégât reçu rend la moitié en mana (Storm Weaver, 10 %).</summary>
    public class TheProgression : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<Turquoise>();
        protected override int SellCopper => 240000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statManaMax2 += player.statManaMax / 10;
            player.GetModPlayer<WikiCoverings1129Player>().Progression = true;
        }
    }

    /// <summary>
    /// [technique] The Progression : `gen_loot.py` ne lit que la première infobox d'une page et le butin du Storm Weaver
    /// est sur la seconde (« Unarmored ») ; ajouté à la main, 10 % sur la tête (pas dans le sac), gardé en Full Fandom.
    /// </summary>
    public class TheProgressionDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
            => entity.type == ModContent.NPCType<CalamityMod.NPCs.StormWeaver.StormWeaverHead>();

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            var rule = ItemDropRule.Common(ModContent.ItemType<TheProgression>(), 10);
            npcLoot.Add(rule);
            WikiLoot.Keep.Add(rule);
        }
    }

    /// <summary>
    /// Orbites (Elementary / Calamitous Orbit) : 5 sbires d'essence, un emplacement chacun, qui tirent des traits rapides
    /// ignorant la défense ; Vaporfied à 10 %.
    /// </summary>
    public abstract class EssenceOrbitCovering : WikiCovering
    {
        /// <summary>Dégâts d'un trait, images entre deux traits, durée de Vaporfied.</summary>
        public abstract int BoltDamage { get; }
        public abstract int BoltDelay { get; }
        public abstract int VaporTicks { get; }

        protected void KeepOrbiters(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            int type = ModContent.ProjectileType<Projectiles.WikiBI.EssenceOrbiter>();
            player.AddBuff(ModContent.BuffType<Buffs.EssenceOrbitBuff>(), 2);
            for (int i = 0; i < 5; i++)
            {
                if (Main.projectile.Any(p => p.active && p.owner == player.whoAmI && p.type == type && (int)p.ai[0] == i))
                    continue;
                int p = Projectile.NewProjectile(player.GetSource_Accessory(Item), player.Center, Vector2.Zero, type,
                    (int)player.GetTotalDamage<SummonDamageClass>().ApplyTo(BoltDamage), 0f, player.whoAmI, i, BoltDelay, VaporTicks);
                if (Main.projectile.IndexInRange(p))
                    Main.projectile[p].originalDamage = BoltDamage;
            }
        }
    }

    /// <summary>
    /// Wiki : Elementary Orbit.txt — +10 % de vie et de mana max ; 5 sbires d'essence (1 emplacement chacun), traits rapides,
    /// ~55 DPS sans défense, Vaporfied 1,5 s (10 %). [choix] 11 dégâts toutes les 12 images par sbire.
    /// </summary>
    public class ElementaryOrbit : EssenceOrbitCovering
    {
        protected override int Rarity => ItemRarityID.Red;
        protected override int SellCopper => 500000;
        public override int BoltDamage => 11;
        public override int BoltDelay => 12;
        public override int VaporTicks => 90;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += player.statLifeMax / 10;
            player.statManaMax2 += player.statManaMax / 10;
            KeepOrbiters(player);
        }
    }

    /// <summary>
    /// Wiki : Calamitous Orbit.txt — 5 sbires d'essence (1 emplacement chacun), ~44 DPS, Vaporfied 10 % (1 s dans l'infobox,
    /// 4 s dans le texte : infobox). [choix] 11 dégâts toutes les 15 images. Recette en modèle `Crafting recipe` (Ancient
    /// Minipulator) : pas dans les registres, pas de source.
    /// </summary>
    public class CalamitousOrbit : EssenceOrbitCovering
    {
        protected override int Rarity => ItemRarityID.LightPurple;
        protected override int SellCopper => 20000;
        public override int BoltDamage => 11;
        public override int BoltDelay => 15;
        public override int VaporTicks => 60;

        public override void UpdateAccessory(Player player, bool hideVisual) => KeepOrbiters(player);
    }

    /// <summary>
    /// Wiki : Bloodred Alliance.txt — 15 défense, +20 % de dégâts, +2 sbires, +25 % de régénération, de vie et de mana max,
    /// -25 % de dégâts de contact reçus, potions de soin +20 % ; un Blood Demon qui frappe vite (200 par coup, Bleeding).
    /// [choix] Un coup toutes les 10 images ; Bleeding des ennemis = Heavy Bleeding de Calamity. Rareté « C2 » → 0.
    /// </summary>
    public class BloodredAlliance : WikiCovering
    {
        protected override int Rarity => ItemRarityID.White;
        protected override int SellCopper => 2000000;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.defense = 15;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 0.2f;
            player.maxMinions += 2;
            player.statLifeMax2 += player.statLifeMax / 4;
            player.statManaMax2 += player.statManaMax / 4;
            player.GetModPlayer<WikiCoverings1129Player>().Bloodred = true;
            Weapons.Summon.WikiWeapons1120bPlayer.KeepMinion(player, Item, ModContent.ProjectileType<Projectiles.WikiBI.BloodDemon>(), ModContent.BuffType<Buffs.BloodDemonBuff>(), 200);
        }
    }

    /// <summary>
    /// Wiki : Exo Gel.txt — Expert (Exodygen) : +50 défense, +200 PV, +2 sbires, +1 chance, +50 furtivité, vol infini,
    /// respiration infinie sous l'eau, -25 % de coût en mana, un peu de lumière. [choix] « +50 stealth » = +50 % de
    /// furtivité max ; vol infini = ailes toujours pleines (il faut des ailes).
    /// </summary>
    public class ExoGel : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Expert;
        protected override int SellCopper => 10000000;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.defense = 50;
            Item.expert = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += 200;
            player.maxMinions += 2;
            player.luck += 1f;
            player.Calamity().rogueStealthMax += 0.5f;
            player.wingTime = player.wingTimeMax;
            player.gills = true;
            player.manaCost -= 0.25f;
            Lighting.AddLight(player.Center, 0.4f, 0.4f, 0.4f);
        }
    }

    /// <summary>
    /// Wiki : Treasured Family Pendant.txt — +50 % d'accélération et de décélération, +8 % de réduction des dégâts appliquée
    /// après tout le reste, un peu de lumière ; 1 coffre d'or souterrain sur 30. [choix] Ajouté aux coffres d'or à la
    /// génération du monde (mondes neufs seulement).
    /// </summary>
    public class TreasuredFamilyPendant : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Green;
        protected override int SellCopper => 10000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<WikiCoverings1129Player>().Pendant = true;
            Lighting.AddLight(player.Center, 0.5f, 0.4f, 0.2f);
        }
    }

    /// <summary>
    /// Wiki : Lul.txt — « lul » : invulnérable à presque tout (pas à la noyade ni aux Infernadoes de Yharon). Sans source.
    /// [technique] Les dégâts passés par Player.Hurt sont annulés ; la noyade ne passe pas par là.
    /// </summary>
    public class Lul : WikiCovering
    {
        protected override int Rarity => ModContent.RarityType<HotPink>();
        protected override int SellCopper => 0;

        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Lul = true;
    }

    /// <summary>
    /// Wiki : Shattered Module.txt — -8 % de dégâts ; toutes les attaques infligent Shattered Mechanism 1 s (pas avant qu'il
    /// finisse) : -50 % de résistance au recul et l'ennemi est immobilisé ; plus faible contre les boss (pas de changement de
    /// recul). [choix] Les boss ne sont pas immobilisés, seulement ralentis ; « -50 % de résistance » = recul x1,5.
    /// </summary>
    public class ShatteredModule : WikiCovering
    {
        protected override int Rarity => ItemRarityID.LightPurple;
        protected override int SellCopper => 20000;

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) -= 0.08f;
            player.GetModPlayer<WikiCoverings1129Player>().Shattered = true;
        }
    }

    /// <summary>Âmes de la quête Elemental (rareté Quest) : objets de quête qui se portent.</summary>
    public abstract class ElementalSoul : WikiCovering
    {
        protected override int Rarity => ItemRarityID.Quest;
        protected override int SellCopper => 50000;
    }

    /// <summary>
    /// Wiki : Soul of Pathogen.txt — un filet de sang draine le joueur ou le PNJ de ville le plus proche et soigne le porteur,
    /// jusqu'à sa mort. [choix] PNJ de ville seulement (pas d'autres joueurs), à moins de 50 blocs : 2 PV toutes les 20 images.
    /// </summary>
    public class SoulofPathogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Pathogen = true;
    }

    /// <summary>Wiki : Soul of Carcinogen.txt — le joueur a une cigarette à la bouche. [choix] De la fumée près de la tête.</summary>
    public class SoulofCarcinogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!hideVisual && Main.rand.NextBool(12))
                Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 10f, -14f), DustID.Smoke, new Vector2(0f, -0.8f), 120, default, 0.7f).noGravity = true;
        }
    }

    /// <summary>Wiki : Soul of Hydrogen.txt — la lave et le miel que touche le joueur deviennent de l'eau.</summary>
    public class SoulofHydrogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            Point a = (player.position - new Vector2(16f)).ToTileCoordinates(), b = (player.BottomRight + new Vector2(16f)).ToTileCoordinates();
            for (int x = a.X; x <= b.X; x++)
                for (int y = a.Y; y <= b.Y; y++)
                {
                    if (!WorldGen.InWorld(x, y, 1))
                        continue;
                    Tile t = Main.tile[x, y];
                    if (t.LiquidAmount > 0 && (t.LiquidType == LiquidID.Lava || t.LiquidType == LiquidID.Honey))
                    {
                        t.LiquidType = LiquidID.Water;
                        WorldGen.SquareTileFrame(x, y);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                            NetMessage.sendWater(x, y);
                    }
                }
        }
    }

    /// <summary>
    /// Wiki : Soul of Oxygen.txt — utiliser une arme d'invocation lance des rafales de vent qui repoussent fort, sans dégâts.
    /// [choix] 3 rafales vers le curseur ; pas les boss.
    /// </summary>
    public class SoulofOxygen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Oxygen = true;
    }

    /// <summary>
    /// Wiki : Soul of Ionogen.txt — en vol, la foudre frappe parfois le joueur et blesse les PNJ à l'écran autour de lui (dégâts
    /// de base de l'objet tenu) ; pas sous terre. [choix] Une fois toutes les 3 s de vol ; le joueur n'est pas blessé.
    /// </summary>
    public class SoulofIonogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Ionogen = true;
    }

    /// <summary>Wiki : Soul of Phytogen.txt — miner un minerai donne +20 % de dégâts à la pioche pendant 10 s.</summary>
    public class SoulofPhytogen : ElementalSoul
    {
        public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<WikiCoverings1129Player>().Phytogen = true;
    }

    public class WikiCoverings1129Player : ModPlayer
    {
        public bool Progression, Bloodred, Pendant, Lul, Shattered, Pathogen, Oxygen, Ionogen, Phytogen;
        public int PhytoTime, IonoTimer, DrainTimer;

        public override void ResetEffects() => Progression = Bloodred = Pendant = Lul = Shattered = Pathogen = Oxygen = Ionogen = Phytogen = false;

        public override void PostUpdateRunSpeeds()
        {
            if (Pendant)
            {
                Player.runAcceleration *= 1.5f;
                Player.runSlowdown *= 1.5f;
            }
        }

        public override void UpdateLifeRegen()
        {
            if (Bloodred && Player.lifeRegen > 0)
                Player.lifeRegen += Player.lifeRegen / 4;
        }

        public override void GetHealLife(Item item, bool quickHeal, ref int healValue)
        {
            if (Bloodred)
                healValue = (int)(healValue * 1.2f);
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (Bloodred)
                modifiers.FinalDamage *= 0.75f;
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (Pendant)
                modifiers.FinalDamage *= 0.92f;
        }

        public override bool FreeDodge(Player.HurtInfo info) => Lul;

        public override void OnHurt(Player.HurtInfo info)
        {
            if (!Progression)
                return;
            int mana = info.Damage / 2;
            Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + mana);
            if (Player.whoAmI == Main.myPlayer)
                Player.ManaEffect(mana);
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => Shatter(target);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) => Shatter(target);

        private void Shatter(NPC target)
        {
            int buff = ModContent.BuffType<Buffs.ShatteredMechanism>();
            if (Shattered && !target.HasBuff(buff))
                target.AddBuff(buff, 60);
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (PhytoTime > 0 && item.pick > 0)
                damage *= 1.2f;
        }

        public override void PostUpdate()
        {
            if (PhytoTime > 0)
                PhytoTime--;
            if (Player.whoAmI != Main.myPlayer)
                return;
            if (Oxygen && Player.itemAnimation == Player.itemAnimationMax && Player.itemAnimationMax > 0 && Player.HeldItem.CountsAsClass(DamageClass.Summon))
                for (int i = -1; i <= 1; i++)
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Player.SafeDirectionTo(Main.MouseWorld).RotatedBy(i * 0.25f) * 12f,
                        ModContent.ProjectileType<Projectiles.WikiBI.OxygenGust>(), 0, 0f, Player.whoAmI);
            if (Ionogen && Player.velocity.Y != 0f && Player.wingTime < Player.wingTimeMax && (Player.ZoneOverworldHeight || Player.ZoneSkyHeight))
            {
                if (++IonoTimer >= 180)
                {
                    IonoTimer = 0;
                    Lightning();
                }
            }
            if (Pathogen && ++DrainTimer >= 20)
            {
                DrainTimer = 0;
                Drain();
            }
        }

        private void Lightning()
        {
            SoundEngine.PlaySound(SoundID.Thunder, Player.Center);
            for (int i = 0; i < 30; i++)
                Dust.NewDustPerfect(Player.Center - new Vector2(Main.rand.NextFloat(-8f, 8f), i * 20f), DustID.Electric, Vector2.Zero, 0, default, 1.4f).noGravity = true;
            int damage = Player.HeldItem.damage;
            if (damage <= 0)
                return;
            var screen = new Rectangle((int)Player.Center.X - Main.screenWidth / 2, (int)Player.Center.Y - Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            foreach (NPC n in Main.ActiveNPCs)
                if (n.CanBeChasedBy() && screen.Intersects(n.Hitbox))
                {
                    n.SimpleStrikeNPC(damage, 0, false, 0f, DamageClass.Default);
                    n.AddBuff(BuffID.Electrified, 60);
                }
        }

        private void Drain()
        {
            NPC victim = Main.npc.Where(n => n.active && n.townNPC && n.Distance(Player.Center) < 800f).OrderBy(n => n.Distance(Player.Center)).FirstOrDefault();
            if (victim == null)
                return;
            victim.SimpleStrikeNPC(2, 0, false, 0f, DamageClass.Default, true);
            Player.Heal(2);
            for (int i = 0; i < 8; i++)
                Dust.NewDustPerfect(Vector2.Lerp(victim.Center, Player.Center, i / 8f), DustID.Blood, Vector2.Zero, 0, default, 1f).noGravity = true;
        }
    }

    /// <summary>Soul of Phytogen : un minerai miné par le joueur local lance le bonus de 10 s.</summary>
    public class PhytogenTile : GlobalTile
    {
        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (fail || effectOnly || Main.netMode == NetmodeID.Server || !TileID.Sets.Ore[type])
                return;
            Player p = Main.LocalPlayer;
            var mp = p.GetModPlayer<WikiCoverings1129Player>();
            if (mp.Phytogen && p.Distance(new Vector2(i * 16 + 8, j * 16 + 8)) < 400f)
                mp.PhytoTime = 600;
        }
    }

    /// <summary>Treasured Family Pendant : 1 coffre d'or souterrain sur 30 (mondes neufs).</summary>
    public class PendantChests : ModSystem
    {
        public override void PostWorldGen()
        {
            foreach (Chest chest in Main.chest)
            {
                if (chest == null || chest.y < Main.worldSurface)
                    continue;
                Tile t = Main.tile[chest.x, chest.y];
                if (t.TileType != TileID.Containers || t.TileFrameX / 36 != 1 || !WorldGen.genRand.NextBool(30))
                    continue;
                for (int s = 0; s < Chest.maxItems; s++)
                    if (chest.item[s].IsAir)
                    {
                        chest.item[s].SetDefaults(ModContent.ItemType<TreasuredFamilyPendant>());
                        break;
                    }
            }
        }
    }
}

namespace CalamityFandom.Content.Buffs
{
    /// <summary>Buffs des sbires d'accessoire : entretenus par l'accessoire seulement (ils tombent quand on l'enlève).</summary>
    public class EssenceOrbitBuff : ModBuff
    {
        public override string Texture => "CalamityMod/Items/Materials/EssenceofSunlight";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
    }

    public class BloodDemonBuff : EssenceOrbitBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Bleeding;
    }

    /// <summary>Shattered Mechanism (Shattered Module) : immobilise 1 s (les boss : ralentis), recul x1,5 sauf boss.</summary>
    public class ShatteredMechanism : WikiDebuff
    {
        protected override void UpdateNPC(NPC npc, int buffTime)
        {
            if (npc.boss)
                npc.velocity *= 0.9f;
            else
                npc.GetGlobalNPC<ExoFreezeNPC>().Frozen = true;
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Electric, 0f, 0f, 0, default, 0.7f).noGravity = true;
        }
    }

    public class ShatteredMechanismNPC : GlobalNPC
    {
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (!npc.boss && npc.HasBuff(ModContent.BuffType<ShatteredMechanism>()))
                modifiers.Knockback *= 1.5f;
        }
    }
}

namespace CalamityFandom.Content.Projectiles.WikiBI
{
    /// <summary>Sbire d'essence : ai[0] = place (0-4), ai[1] = images entre deux traits, ai[2] = durée de Vaporfied.</summary>
    public class EssenceOrbiter : Weapons1119m.WikiMinion
    {
        private static readonly string[] Textures = { "EssenceofSunlight", "EssenceofEleum", "EssenceofHavoc", "AscendantSpiritEssence", "UnholyEssence" };

        public override string Texture => "CalamityMod/Items/Materials/EssenceofSunlight";
        protected override int BuffType => ModContent.BuffType<Buffs.EssenceOrbitBuff>();

        public override void AI()
        {
            if (!KeepAlive())
                return;
            float angle = Projectile.ai[0] / 5f * MathHelper.TwoPi + Main.GlobalTimeWrappedHourly * 1.5f;
            Projectile.Center = Owner.Center + angle.ToRotationVector2() * 70f;
            Projectile.velocity = Vector2.Zero;
            NPC target = Projectile.Center.MinionHoming(800f, Owner);
            if (target != null && Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] >= Projectile.ai[1])
            {
                Projectile.localAI[0] = 0f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 18f, ModContent.ProjectileType<OrbitBolt>(),
                    Projectile.damage, 0f, Projectile.owner, Projectile.ai[2], Projectile.ai[0]);
            }
        }

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = ModContent.Request<Texture2D>("CalamityMod/Items/Materials/" + Textures[(int)Projectile.ai[0] % 5]).Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, 0f, tex.Size() / 2f, 0.8f, SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Trait d'essence : ignore la défense, Vaporfied ai[0] images (10 %).</summary>
    public class OrbitBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        private static readonly int[] Dusts = { DustID.GoldFlame, DustID.IceTorch, DustID.RedTorch, DustID.PurpleTorch, DustID.Shadowflame };

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 2;
            Projectile.tileCollide = false;
        }

        public override void AI() => Dust.NewDustPerfect(Projectile.Center, Dusts[(int)Projectile.ai[1] % 5], Vector2.Zero, 0, default, 1f).noGravity = true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DefenseEffectiveness *= 0f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(10))
                target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.Vaporfied>(), (int)Projectile.ai[0]);
        }
    }

    /// <summary>Blood Demon (Bloodred Alliance) : fonce sur la cible et la frappe vite (200, Heavy Bleeding).</summary>
    public class BloodDemon : Weapons1119m.WikiMinion
    {
        protected override int BuffType => ModContent.BuffType<Buffs.BloodDemonBuff>();
        protected override float Slots => 0f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 40;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (!KeepAlive())
                return;
            NPC target = Projectile.Center.MinionHoming(900f, Owner);
            if (target == null)
                Idle();
            else
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(target.Center) * 16f, 0.15f);
            Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CalamityMod.Buffs.DamageOverTime.HeavyBleeding>(), 180);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, 0f, tex.Size() / 2f, 0.6f,
                Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            return false;
        }
    }

    /// <summary>Rafale de vent (Soul of Oxygen) : repousse fort les ennemis qui ne sont pas des boss, sans dégâts.</summary>
    public class OxygenGust : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 40;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(12f, 12f), DustID.Cloud, Projectile.velocity * 0.3f, 150, default, 1f).noGravity = true;
            foreach (NPC n in Main.ActiveNPCs)
                if (!n.friendly && !n.boss && n.knockBackResist > 0f && n.Hitbox.Intersects(Projectile.Hitbox) && Projectile.localAI[0] != n.whoAmI + 1)
                {
                    n.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 14f * n.knockBackResist + new Vector2(0f, -3f);
                    n.netUpdate = true;
                }
        }
    }

    public class WikiCoverings1129Checks : ModSystem
    {
        public override void Load()
        {
            SelfTest.ExtraChecks.Add(t =>
            {
                Mod cal = ModLoader.GetMod("CalamityMod");
                foreach (string n in new[] { "EssenceofSunlight", "EssenceofEleum", "EssenceofHavoc", "AscendantSpiritEssence", "UnholyEssence" })
                    t.Expect(cal.FileExists("Items/Materials/" + n + ".rawimg") || cal.FileExists("Items/Materials/" + n + ".png"), $"texture d'essence {n}");
                var rates = new List<DropRateInfo>();
                foreach (var r in Main.ItemDropsDB.GetRulesForNPCID(ModContent.NPCType<CalamityMod.NPCs.StormWeaver.StormWeaverHead>(), false))
                    r.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                t.Expect(rates.Any(r => r.itemId == ModContent.ItemType<Items.Accessories.TheProgression>()), "le Storm Weaver lâche The Progression");
            });
        }
    }
}
