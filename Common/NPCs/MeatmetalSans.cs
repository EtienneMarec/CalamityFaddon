using System;
using CalamityMod.NPCs.Ravager;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Common.NPCs
{
    /// <summary>
    /// Wiki: Ravager.txt — the Ravager became "Meatmetal Sans" (parody of Undertale's Sans): it dodges everything;
    /// each attempted attack moves a counter up one notch (12 in phase 1, 23 in total); after each dodge, it
    /// throws the player far away ("BDSM"); all its attacks deal 1 damage and poison.
    /// Minimal version, all modes (decision of 21/10): 23 HP = the counter, one notch per hit, "MISS" instead
    /// of the damage, then 1.5 s of dodging ([choix], test of 28/10: 0.5 s was too short). Damage over time
    /// (debuffs) and direct hits outside the dodge do not count. The real fight (bones, Gaster Blasters, black screen,
    /// Handheld Tank...) is in docs/ROADMAP.md.
    /// </summary>
    public class MeatmetalSans : GlobalNPC
    {
        public const int HitsToKill = 23;
        public const int DodgeTicks = 90;
        /// <summary>[choix] Velocity given to the player thrown after a dodge.</summary>
        public const float LaunchSpeed = 12f;

        public override bool InstancePerEntity => true;

        private uint lastHit;
        /// <summary>Allowed life: only goes down through a counted hit.</summary>
        private int allowedLife = HitsToKill;

        public static bool IsSans(NPC npc) => npc.ModNPC is { Mod.Name: "CalamityMod", Name: "RavagerBody" };

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && IsSans(entity);

        /// <summary>Phase 1 while fewer than 12 hits have been counted (wiki page).</summary>
        public const int PhaseOneHits = 12;
        /// <summary>Sprite scale (test of 28/10): Sans almost human-sized (180 px tall -> 63, the player is
        /// 42), the remade Ravager at x0.64 of the wiki image (668 px wide -> 428, second reduction of 28/10).</summary>
        public const float PhaseOneScale = 0.35f, PhaseTwoScale = 0.64f;
        /// <summary>Phase 1 hitbox: Sans' sprite scaled down (120 x 180 x 0.35).</summary>
        private static readonly Point PhaseOneSize = new(40, 60);

        private Point phaseTwoSize;
        private bool swappedTextures;
        private Asset<Texture2D> savedLegLeft, savedLegRight, savedHead, savedGlow;

        public static bool InPhaseOne(NPC npc) => HitsToKill - npc.life < PhaseOneHits;

        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax = HitsToKill;
            npc.defense = 0;
            // Calamity's "vanilla" bar always adds the life of the Ravager's 5 parts (21,023 in the test of 28/10):
            // the game's standard bar, which counts only Sans
            npc.BossBar = null;
        }

        // The game scales life to the mode and the player count: we keep exactly 23 hits
        public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment) =>
            npc.lifeMax = HitsToKill;

        // Calamity's body creates head, claws and legs on its first AI (localAI[0] == 0): we prevent it. Otherwise
        // Calamity's health bar counts them (21,023 HP shown, test of 28/10) even if removed right away
        public override bool PreAI(NPC npc)
        {
            if (npc.localAI[0] == 0f)
                npc.localAI[0] = 1f;
            return true;
        }

        public override void PostAI(NPC npc)
        {
            if (npc.life < allowedLife && npc.life > 0)
                npc.life = allowedLife;

            // Hitbox of the current phase's sprite, placed at the same spot on the ground
            if (phaseTwoSize == Point.Zero)
                phaseTwoSize = new Point(npc.width, npc.height);
            Point size = InPhaseOne(npc) ? PhaseOneSize : phaseTwoSize;
            if (npc.width != size.X || npc.height != size.Y)
            {
                Vector2 bottom = npc.Bottom;
                npc.width = size.X;
                npc.height = size.Y;
                npc.Bottom = bottom;
            }
        }

        // Wiki sprites (all modes, decision of 28/10): Sans in phase 1, remade Ravager in phase 2. Calamity's body
        // also draws legs, head and glow in its PostDraw: their textures are emptied while drawing
        private static Asset<Texture2D> PhaseTexture(bool phaseOne) =>
            ModContent.Request<Texture2D>($"CalamityFandom/Assets/Bosses/MeatmetalSans_Phase{(phaseOne ? 1 : 2)}");

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy)
                return true;
            var empty = ModContent.Request<Texture2D>("CalamityMod/Projectiles/InvisibleProj");
            int legLeft = ModContent.NPCType<RavagerLegLeft>(), legRight = ModContent.NPCType<RavagerLegRight>(), head = ModContent.NPCType<RavagerHead>();
            (savedLegLeft, savedLegRight, savedHead, savedGlow) = (TextureAssets.Npc[legLeft], TextureAssets.Npc[legRight], TextureAssets.Npc[head], RavagerBody.GlowTexture);
            TextureAssets.Npc[legLeft] = TextureAssets.Npc[legRight] = TextureAssets.Npc[head] = empty;
            RavagerBody.GlowTexture = empty;
            swappedTextures = true;

            bool phaseOne = InPhaseOne(npc);
            Texture2D texture = PhaseTexture(phaseOne).Value;
            spriteBatch.Draw(texture, npc.Bottom - screenPos + new Vector2(0f, npc.gfxOffY), null, npc.GetAlpha(drawColor), 0f,
                new Vector2(texture.Width / 2f, texture.Height), phaseOne ? PhaseOneScale : PhaseTwoScale, SpriteEffects.None, 0f);
            return false;
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!swappedTextures)
                return;
            TextureAssets.Npc[ModContent.NPCType<RavagerLegLeft>()] = savedLegLeft;
            TextureAssets.Npc[ModContent.NPCType<RavagerLegRight>()] = savedLegRight;
            TextureAssets.Npc[ModContent.NPCType<RavagerHead>()] = savedHead;
            RavagerBody.GlowTexture = savedGlow;
            swappedTextures = false;
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (npc.lifeRegen < 0)
                npc.lifeRegen = 0;
            damage = 0;
        }

        private bool Dodging => Main.GameUpdateCount - lastHit < DodgeTicks;

        public override bool? CanBeHitByItem(NPC npc, Player player, Item item) => Dodging ? false : null;

        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile) => Dodging ? false : null;

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            modifiers.SetMaxDamage(1);
            modifiers.DisableCrit();
            modifiers.HideCombatText();
        }

        public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => Dodge(npc, player);

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) =>
            Dodge(npc, projectile.owner >= 0 && projectile.owner < Main.maxPlayers ? Main.player[projectile.owner] : null);

        /// <summary>Counted hit: "MISS", dodge, and the player is thrown far from Sans.</summary>
        private void Dodge(NPC npc, Player attacker)
        {
            lastHit = Main.GameUpdateCount;
            allowedLife = npc.life;
            CombatText.NewText(npc.Hitbox, Color.LightGray, "MISS", true);
            // End of phase 1: Sans teleports further from the player (wiki page); [choix] 600 px on the opposite side
            if (HitsToKill - npc.life == PhaseOneHits && Main.netMode != NetmodeID.MultiplayerClient)
            {
                float side = attacker != null && attacker.Center.X > npc.Center.X ? -1f : 1f;
                for (int i = 0; i < 30; i++)
                    Dust.NewDust(npc.position, npc.width, npc.height, DustID.BlueTorch, 0f, 0f, 100, default, 2f);
                npc.position.X += side * 600f;
                npc.netUpdate = true;
            }
            if (attacker is { active: true } && attacker.whoAmI == Main.myPlayer)
            {
                Vector2 away = (attacker.Center - npc.Center).SafeNormalize(Vector2.UnitX * attacker.direction);
                attacker.velocity = new Vector2(away.X * LaunchSpeed, Math.Min(away.Y * LaunchSpeed, -6f));
            }
        }

        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) => MeatmetalSansAttack.OneDamage(ref modifiers);

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo) => target.AddBuff(BuffID.Poisoned, 300);
    }

    /// <summary>Meatmetal Sans' attacks: exactly 1 damage (even with Calamity's damage reduction, which brought
    /// the hit down to 0, test of 28/10) and Poisoned for 5 s.</summary>
    public static class MeatmetalSansAttack
    {
        /// <summary>Full Fandom, Death: "Sans now deals 2 damage rather than 1".</summary>
        public static int Damage => Config.FandomMode.IsFull && CalamityMod.World.CalamityWorld.death ? 2 : 1;

        public static void OneDamage(ref Player.HurtModifiers modifiers) => modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) => info.Damage = Damage;

        public static bool FromSans(IEntitySource source) => source is EntitySource_Parent parent && parent.Entity switch
        {
            NPC npc => MeatmetalSans.IsSans(npc) || npc.TryGetGlobalNPC(out MeatmetalSansSummon summon) && summon.FromSans,
            _ => false,
        };
    }

    /// <summary>NPCs created by Sans (rock and flame pillars): 1 damage and poison too (200 damage in the test of 28/10).</summary>
    public class MeatmetalSansSummon : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool FromSans;

        public override void OnSpawn(NPC npc, IEntitySource source) => FromSans = MeatmetalSansAttack.FromSans(source);

        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (FromSans)
                MeatmetalSansAttack.OneDamage(ref modifiers);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            if (FromSans)
                target.AddBuff(BuffID.Poisoned, 300);
        }
    }

    /// <summary>
    /// Head, claws and legs of Calamity's Ravager: absent from the wiki's Meatmetal Sans ("he will stand in place");
    /// Sans no longer creates them (MeatmetalSans.PreAI), this removes any that would appear anyway, without loot.
    /// </summary>
    public class MeatmetalSansParts : GlobalNPC
    {
        private static readonly string[] Parts = { "RavagerHead", "RavagerHead2", "RavagerClawLeft", "RavagerClawRight", "RavagerLegLeft", "RavagerLegRight" };

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
            lateInstantiation && entity.ModNPC is { Mod.Name: "CalamityMod" } modNPC && Array.IndexOf(Parts, modNPC.Name) >= 0;

        public override bool PreAI(NPC npc)
        {
            npc.active = false;
            npc.life = 0;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
            return false;
        }
    }

    /// <summary>Projectiles of Meatmetal Sans (and of its pillars) also deal 1 damage and poison.</summary>
    public class MeatmetalSansProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        private bool fromSans;

        public override void OnSpawn(Projectile projectile, IEntitySource source) => fromSans = MeatmetalSansAttack.FromSans(source);

        public override void ModifyHitPlayer(Projectile projectile, Player target, ref Player.HurtModifiers modifiers)
        {
            if (fromSans)
                MeatmetalSansAttack.OneDamage(ref modifiers);
        }

        public override void OnHitPlayer(Projectile projectile, Player target, Player.HurtInfo info)
        {
            if (fromSans)
                target.AddBuff(BuffID.Poisoned, 300);
        }
    }
}
