using System.Collections.Generic;
using System.Linq;
using CalamityFandom.Common.Config;
using CalamityFandom.Content.Buffs;
using CalamityFandom.Content.Projectiles.Weapons1119e;
using CalamityMod.Buffs.DamageOverTime;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Wiki: Celestus.txt, Cosmic Immaterializer.txt, Magnomaly Cannon.txt, Vivid Clarity.txt and the other Exo weapons — in Full Fandom they
    /// inflict Exo Freeze (0.5 s), Holy Flames (2 s), Frostburn (2.5 s) and On Fire! (3 s); Calamity replaced them with Miracle Blight.
    /// </summary>
    public class FullFandomExoDebuffs : GlobalProjectile
    {
        private static readonly string[] Names =
        {
            "VividBeam", "VividBolt", "VividClarityBeam", "VividExplosion", "VividLaser2",
            "CelestusProj", "CelestusMiniScythe",
            "MagnomalyBeam", "MagnomalyExplosion", "MagnomalyRocket",
            "CosmicBlast", "CosmicBlastBig",
            "ExoCrystalArrow", "ExoLightningBolt",
            "ExoFire", "ExoFlareCluster", "ExoLight",
            "SupernovaBomb", "SupernovaBoom", "SupernovaStealthBoom",
        };

        private static HashSet<int> types;
        private static bool wasImmune;

        public override bool IsLoadingEnabled(Mod mod) => FandomMode.IsFull;

        public override void Load() => Debug.SelfTest.ExtraChecks.Add(Check);

        public override void Unload() => types = null;

        private static HashSet<int> Types => types ??= Names.Where(n => ModContent.TryFind<ModProjectile>("CalamityMod/" + n, out _))
            .Select(n => ModContent.Find<ModProjectile>("CalamityMod/" + n).Type).ToHashSet();

        // Immune for the length of the hit only: the Miracle Blight of another weapon is kept, and nothing is sent to the server
        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!Types.Contains(projectile.type))
                return;
            wasImmune = target.buffImmune[ModContent.BuffType<MiracleBlight>()];
            target.buffImmune[ModContent.BuffType<MiracleBlight>()] = true;
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Types.Contains(projectile.type))
                return;
            target.buffImmune[ModContent.BuffType<MiracleBlight>()] = wasImmune;
            ExoDebuffs.Apply(target);
        }

        private static void Check(Debug.SelfTest test)
        {
            test.Expect(Types.Count == Names.Length, $"Exo weapons: {Types.Count} projectiles of Calamity out of {Names.Length}");

            NPC dummy = new();
            dummy.SetDefaults(NPCID.Zombie);
            Projectile disk = new();
            disk.SetDefaults(ModContent.Find<ModProjectile>("CalamityMod/CelestusMiniScythe").Type);
            NPC.HitModifiers modifiers = dummy.GetIncomingStrikeModifiers(disk.DamageType, 1);
            bool before = dummy.buffImmune[ModContent.BuffType<MiracleBlight>()];
            ModContent.GetInstance<FullFandomExoDebuffs>().ModifyHitNPC(disk, dummy, ref modifiers);
            dummy.AddBuff(ModContent.BuffType<MiracleBlight>(), 180, true);
            ModContent.GetInstance<FullFandomExoDebuffs>().OnHitNPC(disk, dummy, default, 1);
            bool blight = dummy.HasBuff<MiracleBlight>(), freeze = dummy.HasBuff<ExoFreeze>(), fire = dummy.HasBuff(BuffID.OnFire) && dummy.HasBuff(BuffID.Frostburn);
            test.Expect(!blight && freeze && fire && dummy.buffImmune[ModContent.BuffType<MiracleBlight>()] == before,
                $"Celestus: debuffs of the page, no Miracle Blight ({blight}, {freeze}, {fire})");
        }
    }
}
