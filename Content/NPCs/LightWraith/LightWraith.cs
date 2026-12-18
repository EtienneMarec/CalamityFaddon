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
    /// Wiki: Light Wraith.txt — town NPC (1,000,000 HP, 0 defense, no knockback) always named Guarian, who arrives as soon as
    /// a house is free. Defends himself with light orbs that shoot at enemies. "Next Target" button:
    /// line about the next boss in the progression (list from the page, in order). Lines from the page.
    /// [choix] Purified has no page: the shots inflict Holy Flames. Orb: flies 2 s toward the enemy, firing a light
    /// beam every 20 frames. Next Target skips the mod's bosses that do not exist (Monstro, The Scrapyard Ensemble)
    /// and, once the list is done (after the Wall of Flesh), says a line written here. No Nightmare Mode (not done).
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

        /// <summary>Key of the "Next Target" line: first boss in the page's list not yet defeated.</summary>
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

    /// <summary>Light Wraith light orb: moves slowly for 2 s and fires a light beam at the nearest enemy.</summary>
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

    /// <summary>Orb light beam: Holy Flames 3 s (Purified has no page).</summary>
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
