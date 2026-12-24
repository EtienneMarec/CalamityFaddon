using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Legacy.Buffs;
using CalamityFandom.Content.Legacy.Projectiles.Magic;
using CalamityFandom.Content.Legacy.Projectiles.Typeless;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.CalPlayer;
using CalamityMod.CalPlayer.Dashes;
using CalamityMod.Items.Accessories;
using CalamityMod.Projectiles;
using CalamityMod.Projectiles.Ranged;
using CalamityMod.Projectiles.Rogue;
using CalamityMod.Projectiles.Typeless;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// More Calamity accessories with the effects of their wiki pages, in Full Fandom (hooked like those of <see cref="FullFandomAccessories"/>).
    /// - Wiki: Amalgamated Brain.txt, Asgard's Valor.txt, Blood Pact.txt, Deific Amulet.txt, Draedon's Heart.txt, Dragon Scales.txt
    /// - Wiki: Dynamo Stem Cells.txt, Electrician's Glove.txt, Elemental Gauntlet.txt, Ethereal Extorter.txt, Gladiator's Locket.txt
    /// - Wiki: Glove of Precision.txt
    /// </summary>
    public class FullFandomAccessories2 : ModSystem
    {
        /// <summary>Accessories hooked here, for the self-test.</summary>
        public const int Count = 11;

        private delegate void orig_NPCDebuffs(CalamityPlayer self, NPC target, bool melee, bool ranged, bool magic, bool summon, bool rogue, bool whip, bool crit, bool proj, bool noFlask);
        private delegate void orig_DashHit(AsgardsValorDash self, Player player, NPC npc, IEntitySource source, ref DashHitContext hitContext);

        private static readonly int[] ValorImmunities =
        {
            BuffID.OnFire, BuffID.Bleeding, BuffID.BrokenArmor, BuffID.Burning, BuffID.Chilled, BuffID.Confused, BuffID.Cursed, BuffID.Darkness,
            BuffID.Frostburn, BuffID.Poisoned, BuffID.Silenced, BuffID.Slow, BuffID.Weak, BuffID.WindPushed, BuffID.Stoned
        };

        private static AccessoryPlayer2 Of(Player player) => player.GetModPlayer<AccessoryPlayer2>();

        /// <summary>"Affected by the average of all damage bonuses."</summary>
        internal static int AverageDamage(Player player, float damage) =>
            (int)((player.GetTotalDamage(DamageClass.Melee).ApplyTo(damage) + player.GetTotalDamage(DamageClass.Ranged).ApplyTo(damage)
                + player.GetTotalDamage(DamageClass.Magic).ApplyTo(damage) + player.GetTotalDamage(DamageClass.Summon).ApplyTo(damage)
                + player.GetTotalDamage<RogueDamageClass>().ApplyTo(damage)) / 5f);

        public override void Load()
        {
            FullFandomAccessories.Add<AmalgamatedBrain>(p =>
            {
                p.GetDamage(DamageClass.Generic) += 0.1f;
                p.Calamity().aBrain = true; // confuses the enemies nearby
                p.brainOfConfusionItem = ContentSamples.ItemsByType[ModContent.ItemType<AmalgamatedBrain>()];
                if (p.immune && p.miscCounter % 6 == 0 && p.whoAmI == Main.myPlayer)
                {
                    Projectile rain = CalamityUtils.ProjectileRain(p.GetSource_FromThis(), p.Center, 400f, 100f, 500f, 800f, 22f,
                        ModContent.ProjectileType<AuraRain>(), AccessoryPlayer2.RainDamage, 2f, p.whoAmI);
                    rain.tileCollide = false;
                }
            });
            FullFandomAccessories.Add<AsgardsValor>(p =>
            {
                p.Calamity().DashID = AsgardsValorDash.ID;
                p.dashType = 0;
                p.noKnockback = true;
                p.fireWalk = true;
                foreach (int buff in ValorImmunities)
                    p.buffImmune[buff] = true;
                p.buffImmune[ModContent.BuffType<SearingLava>()] = true;
                p.buffImmune[ModContent.Find<ModBuff>("CalamityFandom/GlacialState").Type] = true;
                p.statLifeMax2 += 20;
                if (Collision.DrownCollision(p.position, p.width, p.height, p.gravDir))
                    p.statDefense += 16;
                Of(p).Valor = true;
            });
            FullFandomAccessories.Add<BloodPact>(p => Of(p).BloodPact = true);
            FullFandomAccessories.Add<DeificAmulet>(p =>
            {
                p.longInvince = true;
                p.lifeRegen += 1;
                p.pStone = true;
                Of(p).Deific = true;
            });
            FullFandomAccessories.Add<DraedonsHeart>(p => Of(p).Heart = true);
            FullFandomAccessories.Add<DynamoStemCells>(p =>
            {
                p.moveSpeed += 0.1f;
                Of(p).StemCells = true;
            });
            FullFandomAccessories.Add<ElectriciansGlove>(p =>
            {
                p.Calamity().bonusStealthDamage += 0.1;
                Of(p).Electrician = true;
            });
            FullFandomAccessories.Add<ElementalGauntlet>(p =>
            {
                CalamityPlayer calamity = p.Calamity();
                calamity.eGauntlet = true; // 15% melee damage, 5% critical strike chance, visuals
                calamity.eGauntletVisuals = true;
                calamity.gloveLevel = 5; // 15% melee speed, without the bonus of the other gloves
                p.kbGlove = p.autoReuseGlove = p.meleeScaleGlove = true;
                p.GetDamage<TrueMeleeDamageClass>() += 0.2f;
                p.lavaMax += 240;
            });
            FullFandomAccessories.Add<EtherealExtorter>(p =>
            {
                p.Calamity().etherealExtorter = true;
                p.Calamity().rogueStealthMax += 0.1f;
                p.GetDamage<RogueDamageClass>() += 0.1f;
                p.lifeRegen -= 1;
            });
            FullFandomAccessories.Add<GladiatorsLocket>(p => Of(p).Swords = true);
            FullFandomAccessories.Add<GloveOfPrecision>(p =>
            {
                p.GetDamage<RogueDamageClass>() += 0.12f;
                p.GetCritChance<RogueDamageClass>() += 12;
                p.GetAttackSpeed<RogueDamageClass>() -= 0.2f;
                p.Calamity().rogueVelocity += 0.25f;
            });

            // Elemental Gauntlet: three debuffs in place of Elemental Mix
            MonoModHooks.Add(typeof(CalamityPlayer).GetMethod(nameof(CalamityPlayer.NPCDebuffs)),
                (orig_NPCDebuffs orig, CalamityPlayer self, NPC target, bool melee, bool ranged, bool magic, bool summon, bool rogue, bool whip, bool crit, bool proj, bool noFlask) =>
                {
                    bool gauntlet = self.eGauntlet;
                    if (gauntlet && FandomMode.IsFull)
                    {
                        self.eGauntlet = false;
                        if (melee && !noFlask)
                        {
                            target.AddBuff(BuffID.OnFire, 300);
                            target.AddBuff(BuffID.Frostburn, 300);
                            target.AddBuff(ModContent.BuffType<HolyFlames>(), 300);
                        }
                    }
                    orig(self, target, melee, ranged, magic, summon, rogue, whip, crit, proj, noFlask);
                    self.eGauntlet = gauntlet;
                });
            // Asgard's Valor: a weaker dash, with an explosion
            MonoModHooks.Add(typeof(AsgardsValorDash).GetMethod(nameof(AsgardsValorDash.OnHitEffects)),
                (orig_DashHit orig, AsgardsValorDash self, Player player, NPC npc, IEntitySource source, ref DashHitContext hitContext) =>
                {
                    orig(self, player, npc, source, ref hitContext);
                    if (!FandomMode.IsFull)
                        return;
                    hitContext.BaseDamage = 100;
                    if (hitContext.PlayerImmunityFrames > 0)
                    {
                        hitContext.PlayerImmunityFrames = 6;
                        Projectile.NewProjectile(source, player.Center, Vector2.Zero, ModContent.ProjectileType<LegacyHolyExplosion>(), 60, 15f, Main.myPlayer);
                    }
                });
            Debug.SelfTest.ExtraChecks.Add(Check);
        }

        public override void PostSetupContent()
        {
            if (!FandomMode.IsFull)
                return;
            DragonScales.ShitBaseDamage = 80;
            DragonScales.TornadoBaseDamage = 550;
        }

        private static void Check(Debug.SelfTest test)
        {
            bool full = FandomMode.IsFull;

            Player Wear<T>(Player player = null) where T : ModItem
            {
                player ??= new Player { whoAmI = Main.maxPlayers };
                ItemLoader.UpdateAccessory(ContentSamples.ItemsByType[ModContent.ItemType<T>()].Clone(), player, true);
                return player;
            }
            static bool Near(float a, float b) => System.Math.Abs(a - b) < 0.001f;

            float brain = Wear<AmalgamatedBrain>().GetDamage(DamageClass.Generic).Additive;
            test.Expect(Near(brain, full ? 1.1f : 1f), $"Amalgamated Brain: {brain} damage");
            Player valor = Wear<AsgardsValor>();
            test.Expect(valor.buffImmune[BuffID.Weak] && valor.buffImmune[ModContent.Find<ModBuff>("CalamityFandom/GlacialState").Type] == full || !full, "Asgard's Valor: immunities of the page in Full Fandom");
            Player pact = Wear<BloodPact>();
            test.Expect(pact.Calamity().bloodPact != full && Of(pact).BloodPact == full, "Blood Pact: double life and critical hits taken in Full Fandom only");
            test.Expect(Wear<DeificAmulet>().pStone == full, "Deific Amulet: potion cooldown in Full Fandom only");
            test.Expect(Wear<DraedonsHeart>().Calamity().draedonsHeart != full, "Draedon's Heart: no Nanomachines in Full Fandom");
            Player extorter = Wear<EtherealExtorter>();
            test.Expect(Near(extorter.Calamity().rogueStealthMax - new Player().Calamity().rogueStealthMax, full ? 0.1f : 0.05f) && extorter.lifeRegen == (full ? -1 : 0), $"Ethereal Extorter: {extorter.lifeRegen} life regeneration");
            Player glove = Wear<GloveOfPrecision>();
            test.Expect(Near(glove.Calamity().rogueVelocity, full ? 1.25f : 1.15f), $"Glove of Precision: velocity {glove.Calamity().rogueVelocity}");
            Player gauntlet = Wear<ElementalGauntlet>();
            float trueMelee = gauntlet.GetDamage<TrueMeleeDamageClass>().Additive;
            test.Expect(Near(trueMelee, full ? 1.2f : 1.1f) && gauntlet.lavaMax == (full ? 240 : 0), $"Elemental Gauntlet: {trueMelee} true melee damage, lava {gauntlet.lavaMax}");
            test.Expect(DragonScales.TornadoBaseDamage == (full ? 550 : 210), $"Dragon Scales: infernado of {DragonScales.TornadoBaseDamage}");

            // The three debuffs of the gauntlet, on a real enemy
            int index = NPC.NewNPC(new EntitySource_Misc("SelfTest"), Main.spawnTileX * 16, Main.spawnTileY * 16 - 200, NPCID.BlueSlime);
            NPC slime = Main.npc[index];
            gauntlet.Calamity().NPCDebuffs(slime, true, false, false, false, false, false, false);
            test.Expect(slime.HasBuff(ModContent.BuffType<HolyFlames>()) == full && slime.HasBuff(BuffID.Frostburn) == full && gauntlet.Calamity().eGauntlet,
                "Elemental Gauntlet: On Fire!, Frostburn and Holy Flames in Full Fandom only");
            slime.active = false;
        }
    }

    /// <summary>Effects of the accessories above that need more than a stat.</summary>
    public class AccessoryPlayer2 : ModPlayer
    {
        /// <summary>"The shade rain has a base damage of 60", "its damage cannot be increased through any means".</summary>
        public const int RainDamage = 60;
        private const int BloodyBoostTime = 60 * 10, SparkHits = 5, SparkDamage = 20, SoulDamage = 25;

        public bool Valor, BloodPact, Boost, Deific, Heart, StemCells, Electrician, Swords;

        public override void ResetEffects() => Valor = BloodPact = Boost = Deific = Heart = StemCells = Electrician = Swords = false;

        public override void PostUpdateMiscEffects()
        {
            if (BloodPact)
                Player.statLifeMax2 += Player.statLifeMax;
            if (Boost)
            {
                Player.GetDamage(DamageClass.Generic) += 0.05f;
                Player.statDefense += 20;
                Player.endurance += 0.1f;
                Player.longInvince = true;
                Player.crimsonRegen = true;
                Player.lifeRegen += 2;
                Player.Calamity().healingPotionMultiplier += 0.5f;
            }
            if (Heart && Player.StandingStill())
            {
                Player.GetDamage(DamageClass.Generic) *= 0.5f;
                if (Player.itemAnimation == 0)
                {
                    Player.statDefense *= 1.75f;
                    Player.shinyStone = true; // [choix] "regenerates your life quickly"
                }
            }
            if (Swords && Player.whoAmI == Main.myPlayer && !Player.dead)
                UpdateSwords();
        }

        private void UpdateSwords()
        {
            int type = ModContent.ProjectileType<LegacyGladiatorSword>();
            if (Player.ownedProjectileCounts[type] >= 2)
                return;
            foreach (Projectile sword in Main.ActiveProjectiles)
                if (sword.owner == Player.whoAmI && sword.type == type)
                    return;
            int damage = FullFandomAccessories2.AverageDamage(Player, LegacyGladiatorSword.BaseDamage);
            for (int i = 0; i < 2; i++)
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, type, damage, 2f, Player.whoAmI, i);
        }

        /// <summary>Asgard's Valor: "reduces the damage over time effect for Brimstone Flames by 50%".</summary>
        public override void UpdateBadLifeRegen()
        {
            if (Valor && Player.Calamity().brimstoneFlames)
                Player.lifeRegen += 15;
        }

        // Hits taken

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers) => BloodCrit(ref modifiers);

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers) => BloodCrit(ref modifiers);

        private void BloodCrit(ref Player.HurtModifiers modifiers)
        {
            if (!BloodPact || !Main.rand.NextBool(4))
                return;
            modifiers.FinalDamage *= 2.25f;
            Player.AddBuff(ModContent.BuffType<BloodyBoost>(), BloodyBoostTime);
            SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Custom/BloodPactCrit"), Player.Center);
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            if (!Deific)
                return;
            int frames = info.Damage > 1 ? 10 : 5;
            if (info.CooldownCounter >= 0)
                Player.hurtCooldowns[info.CooldownCounter] += frames;
            else
                Player.immuneTime += frames;

            // "cannot stack with the Rampart of Deities"
            if (Player.whoAmI != Main.myPlayer || Player.Calamity().rampartOfDeities)
                return;
            int damage = FullFandomAccessories2.AverageDamage(Player, 130f);
            for (int i = 0; i < 3; i++)
            {
                Projectile star = CalamityUtils.ProjectileRain(Player.GetSource_FromThis(), Player.Center, 400f, 100f, 500f, 800f, 29f, ProjectileID.HallowStar, damage, 4f, Player.whoAmI);
                star.DamageType = DamageClass.Generic;
                star.usesLocalNPCImmunity = true;
                star.localNPCHitCooldown = 5;
            }
        }

        // Attacks

        public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (StemCells && item.CountsAsClass(DamageClass.Ranged) && Main.rand.NextBool(5))
            {
                // Page: "up to a maximum of 70% of the weapon's base damage for weapons with a use time of 10.5 or higher", "softcapped at 1000"
                int swarmer = CalamityUtils.DamageSoftCap(damage * 0.7 * System.Math.Min(item.useTime / 10.5, 1.0), 1000);
                Projectile.NewProjectile(source, position, velocity * 1.25f, ModContent.ProjectileType<MiniatureFolly>(), swarmer, 2f, Player.whoAmI);
            }
            return true;
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Electrician && proj.Calamity().stealthStrike)
                modifiers.ArmorPenetration += 10;
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Electrician || !proj.Calamity().stealthStrike || Player.whoAmI != Main.myPlayer)
                return;
            Player.SpawnLifeStealProjectile(target, proj, ProjectileID.VampireHeal, 1, 0f);
            if (!proj.GetGlobalProjectile<StealthSparks>().Spend(SparkHits))
                return;
            int damage = (int)Player.GetTotalDamage<RogueDamageClass>().ApplyTo(SparkDamage);
            for (int i = 0; i < 3; i++)
            {
                Projectile spark = Projectile.NewProjectileDirect(proj.GetSource_OnHit(target), target.Center, CalamityUtils.RandomVelocity(50f, 30f, 60f),
                    ModContent.ProjectileType<EGloveSpark>(), damage, 0f, Player.whoAmI);
                spark.DamageType = DamageClass.Generic;
                spark.localNPCHitCooldown = -1;
            }
        }

        /// <summary>Electrician's Glove: "sparks can be released on up to five enemy hits per projectile". Ethereal Extorter: souls of 25 damage.</summary>
        private class StealthSparks : GlobalProjectile
        {
            private int sparkHits;

            public override bool InstancePerEntity => true;

            public bool Spend(int max) => sparkHits++ < max;

            public override void OnSpawn(Projectile projectile, IEntitySource source)
            {
                if (!FandomMode.IsFull || projectile.type != ModContent.ProjectileType<LostSoulFriendly>() || projectile.owner != Main.myPlayer)
                    return;
                Player player = Main.player[projectile.owner];
                if (player.Calamity().etherealExtorter && source is EntitySource_Parent { Entity: Projectile parent } && parent.CountsAsClass<RogueDamageClass>())
                    projectile.damage = (int)player.GetTotalDamage<RogueDamageClass>().ApplyTo(SoulDamage);
            }
        }
    }
}
