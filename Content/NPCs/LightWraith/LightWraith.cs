using System;
using System.Collections.Generic;
using CalamityFandom.Content.NPCs.Lot1203Town;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace CalamityFandom.Content.NPCs.LightWraith
{
    /// <summary>
    /// Wiki : Light Wraith.txt — PNJ de ville (1 000 000 PV, 0 défense, pas de recul) toujours nommé Guarian, qui arrive dès
    /// qu'une maison est libre. Se défend avec des orbes de lumière qui tirent sur les ennemis. Bouton « Next Target » :
    /// réplique sur le prochain boss de la progression (liste de la page, dans l'ordre). Répliques de la page.
    /// [choix] Purified n'a pas de page : les tirs infligent Holy Flames. Orbe : vole 2 s vers l'ennemi en tirant un trait de
    /// lumière toutes les 20 images. Next Target saute les boss du mod qui n'existent pas (Monstro, The Scrapyard Ensemble)
    /// et, une fois la liste finie (après le Wall of Flesh), dit une réplique écrite ici. Pas de Nightmare Mode (pas fait).
    /// </summary>
    [AutoloadHead]
    public class LightWraith : WikiVendor
    {
        protected override string FixedName => "Guarian";

        protected override (string name, int price, Func<bool> cond)[] Stock => Array.Empty<(string, int, Func<bool>)>();

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.AttackType[Type] = 2;
            NPCID.Sets.MagicAuraColor[Type] = new Color(255, 250, 200);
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
            NPC.defense = 0;
            NPC.lifeMax = 1000000;
            NPC.HitSound = SoundID.NPCHit54;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            AnimationType = NPCID.Guide;
        }

        public override bool CanTownNPCSpawn(int numTownNPCs) => true;

        public override void AddShops() { }

        public override void SetChatButtons(ref string button, ref string button2)
            => button = Language.GetTextValue("Mods.CalamityFandom.NPCs.LightWraith.NextTargetButton");

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
                Main.npcChatText = Line("Target." + NextTarget());
        }

        /// <summary>Clé de la réplique « Next Target » : premier boss de la liste de la page pas encore vaincu.</summary>
        public static string NextTarget()
        {
            (bool done, string key)[] list =
            {
                (UnstableCalamity.TheCalamitySystem.Downed, "TheCalamity"),
                (Inventors.InventorsDowned.Downed, "Inventors"),
                (WulfrumExcavator.ExcavatorSystem.Downed, "WulfrumExcavator"),
                (NPC.downedSlimeKing, "KingSlime"),
                (DownedBossSystem.downedDesertScourge, "DesertScourge"),
                (NPC.downedBoss1, "EyeofCthulhu"),
                (DownedBossSystem.downedCrabulon, "Crabulon"),
                (Acidsighter.AcidsighterSystem.Downed, "Acidsighter"),
                (NPC.downedBoss2, WorldGen.crimson ? "BrainofCthulhu" : "EaterofWorlds"),
                (DownedBossSystem.downedHiveMind || DownedBossSystem.downedPerforator, WorldGen.crimson ? "Perforators" : "HiveMind"),
                (NPC.downedQueenBee, "QueenBee"),
                (NPC.downedBoss3, "Skeletron"),
                (Goozma.GoozmaSystem.Downed, "Goozma"),
                (DownedBossSystem.downedAquaticScourge, "AquaticScourge"),
                (DownedBossSystem.downedSlimeGod, "SlimeGod"),
                (CeasingVoid.CeasingVoidSystem.Downed, "CeasingVoid"),
                (Main.hardMode, "WallofFlesh"),
            };
            foreach (var (done, key) in list)
                if (!done)
                    return key;
            return "Done";
        }

        public override string GetChat()
        {
            var chat = new WeightedRandom<string>();
            if (NPC.homeless)
            {
                for (int i = 0; i < 3; i++)
                    chat.Add(Line("Homeless" + i));
                return chat;
            }
            if (Main.CurrentFrameFlags.AnyActiveBossNPC)
                return Line("Boss");
            if (!Main.dayTime)
                chat.Add(Line("Night"), 2.0);
            for (int i = 0; i < 11; i++)
                chat.Add(Line("Any" + i));
            if (Main.LocalPlayer.ZoneSnow)
            {
                chat.Add(Line("Snow0"), 2.0);
                chat.Add(Line("Snow1"), 2.0);
            }
            if (Terraria.GameContent.Events.BirthdayParty.PartyIsUp)
            {
                chat.Add(Line("Party0"), 2.0);
                chat.Add(Line("Party1"), 2.0);
            }
            if (Main.bloodMoon)
            {
                if (NPC.downedMoonlord)
                    chat.Add(Line("BloodMoonML"), 3.0);
                else
                {
                    chat.Add(Line("BloodMoon0"), 2.0);
                    chat.Add(Line("BloodMoon1"), 2.0);
                }
            }
            if (Main.eclipse)
            {
                chat.Add(Line("Eclipse0"), 2.0);
                chat.Add(Line("Eclipse1"), 2.0);
            }
            if (NPC.AnyNPCs(NPCID.Angler))
                chat.Add(Line("Angler"));
            if (NPC.AnyNPCs(ModContent.NPCType<CalamityMod.NPCs.TownNPCs.BrimstoneWitch>()))
                chat.Add(Line("Witch"));
            if (NPC.AnyNPCs(ModContent.NPCType<ProfanedBirb.ProfanedBirb>()))
                chat.Add(Line("Birb"));
            return chat;
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 60;
            knockback = 1f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 60;
            randExtraCooldown = 30;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<LightWraithOrb>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 3f;
            randomOffset = 0.3f;
        }

        public override void TownNPCAttackMagic(ref float auraLightMultiplier) => auraLightMultiplier = 1.5f;
    }

    /// <summary>Orbe de lumière du Light Wraith : avance lentement 2 s et tire un trait de lumière sur l'ennemi le plus proche.</summary>
    public class LightWraithOrb : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.97f;
            Lighting.AddLight(Projectile.Center, 1f, 1f, 0.8f);
            for (int i = 0; i < 2; i++)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), DustID.WhiteTorch, Vector2.Zero, 0, default, 1.3f).noGravity = true;
            if (++Projectile.ai[0] % 20 != 0 || Projectile.owner != Main.myPlayer)
                return;
            NPC target = null;
            float best = 600f;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.CanBeChasedBy() && n.Distance(Projectile.Center) < best)
                {
                    best = n.Distance(Projectile.Center);
                    target = n;
                }
            if (target != null)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(target.Center) * 14f,
                    ModContent.ProjectileType<LightWraithBolt>(), Projectile.damage, 1f, Projectile.owner);
        }
    }

    /// <summary>Trait de lumière de l'orbe : Holy Flames 3 s (Purified n'a pas de page).</summary>
    public class LightWraithBolt : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.timeLeft = 60;
            Projectile.penetrate = 1;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Vector2.Zero, 0, default, 1.1f).noGravity = true;
            Lighting.AddLight(Projectile.Center, 0.8f, 0.8f, 0.5f);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<HolyFlames>(), 180);
    }
}
