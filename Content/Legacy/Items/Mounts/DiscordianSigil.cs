// Adapted from Calamity Mod (items removed before 2.0.1.005), © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using System;
using CalamityFandom.Content.Legacy.NPCs.TownNPCs;
using CalamityMod;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Items.Mounts
{
    /// <summary>
    /// Wiki: Discordian Sigil.txt — invoque l'Alicorn : court à 107 mph, vole 8,33 s (61 mph à la verticale), pas de
    /// double saut, plane avec Bas + Saut ; charge les ennemis à pleine vitesse au sol (800 dégâts, bonus d'invocateur).
    /// Lâché par The Devourer of Gods quand le joueur a le Permafrost's Concoction (ou la Fluorescent Vodka, page du boss).
    /// Reprend le mount « Princess Spirit in a Bottle » du code d'origine (Cirrus, la Drunk Princess, se transforme).
    /// </summary>
    public class DiscordianSigil : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 48;
            Item.useTime = 19;
            Item.useAnimation = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item3;
            Item.noMelee = true;
            Item.mountType = ModContent.MountType<AlicornMount>();
            Item.value = Item.sellPrice(gold: 60);
            Item.rare = ModContent.RarityType<CosmicPurple>();
        }
    }

    public class AlicornBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<AlicornMount>(), player);
            player.buffTime[buffIndex] = 10;
        }
    }

    public class AlicornMount : ModMount
    {
        /// <summary>107 mph au sol, 61 mph en montée (1 pixel par tick ≈ 5,11 mph).</summary>
        public const float GroundSpeed = 107f / 5.11f, ClimbSpeed = 61f / 5.11f;
        public const int ChargeDamage = 800;

        public override void SetStaticDefaults()
        {
            MountData.spawnDust = 234;
            MountData.spawnDustNoGravity = true;
            MountData.buff = ModContent.BuffType<AlicornBuff>();
            MountData.heightBoost = 35;
            MountData.fallDamage = 0f;
            MountData.runSpeed = 5.6f;
            MountData.dashSpeed = GroundSpeed;
            MountData.flightTimeMax = 500;
            MountData.fatigueMax = 0;
            MountData.jumpHeight = 12;
            MountData.acceleration = 0.4f;
            MountData.jumpSpeed = ClimbSpeed;
            MountData.swimSpeed = 4f;
            MountData.blockExtraJumps = true;
            MountData.totalFrames = 15;
            MountData.constantJump = false;
            int[] offsets = new int[MountData.totalFrames];
            for (int i = 0; i < offsets.Length; i++)
                offsets[i] = 26;
            offsets[1] = offsets[3] = offsets[5] = offsets[7] = offsets[12] = 24;
            MountData.playerYOffsets = offsets;
            MountData.xOffset = -4;
            MountData.bodyFrame = 3;
            MountData.yOffset = 5;
            MountData.playerHeadOffset = 36;
            MountData.standingFrameCount = 1;
            MountData.standingFrameDelay = 12;
            MountData.standingFrameStart = 0;
            MountData.runningFrameCount = 8;
            MountData.runningFrameDelay = 42;
            MountData.runningFrameStart = 1;
            MountData.flyingFrameCount = 6;
            MountData.flyingFrameDelay = 4;
            MountData.flyingFrameStart = 9;
            MountData.inAirFrameCount = 1;
            MountData.inAirFrameDelay = 12;
            MountData.inAirFrameStart = 10;
            MountData.idleFrameCount = 1;
            MountData.idleFrameDelay = 12;
            MountData.idleFrameStart = 5;
            MountData.idleFrameLoop = true;
            MountData.swimFrameCount = MountData.inAirFrameCount;
            MountData.swimFrameDelay = MountData.inAirFrameDelay;
            MountData.swimFrameStart = MountData.inAirFrameStart;
            if (!Main.dedServ)
            {
                MountData.frontTextureExtra = ModContent.Request<Texture2D>("CalamityFandom/Content/Legacy/Items/Mounts/AlicornMountExtra");
                MountData.textureWidth = MountData.backTexture.Width();
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }

        /// <summary>Monter transforme Cirrus (la Drunk Princess disparaît), descendre la fait revenir (code d'origine).</summary>
        public override void SetMount(Player player, ref bool skipDust)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int cirrus = NPC.FindFirstNPC(ModContent.NPCType<DrunkPrincess>());
            if (cirrus != -1)
            {
                Main.npc[cirrus].active = false;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncNPC, number: cirrus);
            }
        }

        public override void Dismount(Player player, ref bool skipDust)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            foreach (Player other in Main.ActivePlayers)
                if (other.whoAmI != player.whoAmI && other.mount.Active && other.mount.Type == Type)
                    return;
            if (!NPC.AnyNPCs(ModContent.NPCType<DrunkPrincess>()))
                NPC.NewNPC(NPC.GetSource_TownSpawn(), (int)player.Center.X, (int)player.Center.Y, ModContent.NPCType<DrunkPrincess>());
        }

        public override void UpdateEffects(Player player)
        {
            // [choix] Bonus du code d'origine : +10 % de dégâts sous Fluorescent Vodka.
            if (player.Calamity().purpleHaze)
                player.GetDamage<GenericDamageClass>() += 0.1f;

            if (player.velocity.Length() > 9f)
            {
                Color color = Main.rand.NextBool() ? new Color(255, 68, 242) : new Color(25, 105, 255);
                Dust dust = Dust.NewDustDirect(player.position, player.width, player.height, 234, 0f, 0f, 0, color);
                dust.noGravity = true;
            }

            // Plane avec Bas + Saut (comme le Hoverboard, d'après la page).
            if (player.velocity.Y != 0f && player.controlDown && player.controlJump)
            {
                player.velocity.Y = 0f;
                player.gravity = 0f;
                player.fallStart = (int)(player.position.Y / 16f);
            }

            if (player.velocity.Y != 0f)
            {
                if (player.mount.PlayerOffset == 28)
                {
                    if (!player.flapSound)
                        SoundEngine.PlaySound(SoundID.Item32, player.position);
                    player.flapSound = true;
                }
                else
                    player.flapSound = false;
            }

            // Charge : au sol, à pleine vitesse.
            bool charging = player.velocity.Y == 0f && Math.Abs(player.velocity.X) >= GroundSpeed * 0.9f;
            int chargeType = ModContent.ProjectileType<AlicornCharge>();
            if (charging && player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[chargeType] == 0)
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero, chargeType,
                    (int)player.GetTotalDamage(DamageClass.Summon).ApplyTo(ChargeDamage), 8f, player.whoAmI);

            // Prance : immobile depuis 20 s (Trivia).
            var alicorn = player.GetModPlayer<AlicornPlayer>();
            alicorn.IdleTime = player.velocity == Vector2.Zero ? alicorn.IdleTime + 1 : 0;
        }

        public override bool UpdateFrame(Player mountedPlayer, int state, Vector2 velocity)
        {
            if (mountedPlayer.GetModPlayer<AlicornPlayer>().IdleTime < 20 * 60)
                return true;
            // [choix] Pas d'image de prance dans la feuille : les pas de la course, sur place et au ralenti.
            Mount mount = mountedPlayer.mount;
            if (++mount._frameCounter >= 10f)
            {
                mount._frameCounter = 0f;
                mount._frame = mount._frame < 1 || mount._frame >= 8 ? 1 : mount._frame + 1;
            }
            return false;
        }
    }

    public class AlicornPlayer : ModPlayer
    {
        public int IdleTime;
    }

    /// <summary>Zone de contact de l'Alicorn lancé à pleine vitesse (800 dégâts, bonus d'invocateur).</summary>
    public class AlicornCharge : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/Legacy/Items/Mounts/AlicornBuff";

        public override void SetDefaults()
        {
            Projectile.width = 90;
            Projectile.height = 70;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            Projectile.hide = true;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            bool charging = owner.active && !owner.dead && owner.mount.Active && owner.mount.Type == ModContent.MountType<AlicornMount>()
                && owner.velocity.Y == 0f && Math.Abs(owner.velocity.X) >= AlicornMount.GroundSpeed * 0.9f;
            if (!charging)
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;
            Projectile.Center = owner.Center + new Vector2(owner.direction * 16f, 10f);
            Projectile.damage = (int)owner.GetTotalDamage(DamageClass.Summon).ApplyTo(AlicornMount.ChargeDamage);
            Projectile.direction = owner.direction;
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }

    /// <summary>
    /// The Devourer of Gods lâche le Discordian Sigil (100 %) si le joueur a le Permafrost's Concoction équipé (page du
    /// sigil) ou est sous Fluorescent Vodka (page du boss, « Fabsol's Vodka »).
    /// </summary>
    public class DiscordianSigilDrop : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == ModContent.NPCType<CalamityMod.NPCs.DevourerofGods.DevourerofGodsHead>();

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.ByCondition(new SigilCondition(), ModContent.ItemType<DiscordianSigil>()));

        public class SigilCondition : IItemDropRuleCondition
        {
            public bool CanDrop(DropAttemptInfo info) => info.player != null && (info.player.Calamity().permafrostsConcoction || info.player.Calamity().purpleHaze);
            public bool CanShowItemDropInUI() => true;
            public string GetConditionDescription() => Language.GetTextValue("Mods.CalamityFandom.Conditions.DiscordianSigil");
        }
    }
}
