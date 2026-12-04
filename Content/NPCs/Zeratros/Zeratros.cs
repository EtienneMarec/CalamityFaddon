using System;
using CalamityFandom.Content.NPCs.Lot1203Town;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Items.LoreItems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.Zeratros
{
    /// <summary>
    /// Wiki : Zeratros.txt — « l'Albatros », PNJ vendeur de Hardmode (2 000 PV, 90 de défense, pas de recul) toujours nommé
    /// Zeratros : arrive dans une maison libre après le Moon Lord si un joueur a un Ogscule dans son inventaire ; se défend
    /// avec des ondes sonores qui traversent 3 fois et infligent Crush Depth 15 s. Boutique : Lunatic Cultist (Lore) 20 or,
    /// Moon Lord (Lore) 50 or.
    /// [choix] Onde de 90 dégâts toutes les 40 images ; répliques : la page n'en a pas (« info request ») : quatre lignes
    /// écrites ici d'après son histoire (Zeratros a pris la forme d'une créature inoffensive pour fuir). Feuille d'animation
    /// faite de l'unique image du wiki (docs/SPRITES.md).
    /// </summary>
    [AutoloadHead]
    public class Zeratros : WikiVendor
    {
        protected override string FixedName => "Zeratros";

        // Les lore de Calamity sont renommées (« Lunatic Cultist », « Moon Lord ») : prises par leur classe
        protected override (string name, int price, Func<bool> cond)[] Stock => Array.Empty<(string, int, Func<bool>)>();

        public override void AddShops() => new NPCShop(Type, ShopName)
            .Add(new Item(ModContent.ItemType<LorePrelude>()) { shopCustomPrice = Item.buyPrice(gold: 20) })
            .Add(new Item(ModContent.ItemType<LoreRequiem>()) { shopCustomPrice = Item.buyPrice(gold: 50) })
            .Register();

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.HatOffsetY[Type] = 0;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 90;
            NPC.lifeMax = 2000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            AnimationType = NPCID.Guide;
        }

        public static bool SomeoneHasOgscule()
        {
            int ogscule = ModContent.ItemType<Items.Weapons.Typeless.Ogscule>();
            foreach (Player p in Main.ActivePlayers)
                if (p.HasItem(ogscule))
                    return true;
            return false;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => NPC.downedMoonlord && SomeoneHasOgscule();

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            for (int i = 0; i < 4; i++)
                chat.Add(Line("Any" + i));
            return chat;
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 90;
            knockback = 2f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 40;
            randExtraCooldown = 20;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<ZeratrosSoundWave>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 8f;
            randomOffset = 0.1f;
        }
    }

    /// <summary>Onde sonore de Zeratros : anneau qui grandit, traverse 3 ennemis, Crush Depth 15 s.</summary>
    public class ZeratrosSoundWave : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 75;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0]++ == 0f)
                Terraria.Audio.SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.6f, Volume = 0.6f }, Projectile.Center);
            float radius = 10f + Projectile.localAI[0] * 0.4f;
            Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            // Arc de cercle tourné vers l'avant
            for (int i = -3; i <= 3; i++)
            {
                if (!Main.rand.NextBool(2))
                    continue;
                Vector2 at = Projectile.Center + dir.RotatedBy(i * 0.25f) * radius;
                Dust d = Dust.NewDustPerfect(at, DustID.Clentaminator_Cyan, Projectile.velocity * 0.3f, 100, default, 0.9f);
                d.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<CrushDepth>(), 15 * 60);
    }
}
