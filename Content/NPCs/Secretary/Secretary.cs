using System;
using CalamityMod;
using CalamityFandom.Content.Subworlds.TheVoid;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.NPCs.Secretary
{
    /// <summary>
    /// Wiki : Secretary.txt — ver de The Void (5 000 000 PV partagés, défense 45, 20 % de réduction, immunisé à tout,
    /// tête et corps 1000 au contact, queue 100). Presque immobile ; attiré par les vibrations : tout bloc frappé avec
    /// une pioche dans The Void, où que ce soit (pas les murs), l'attire à toute vitesse ; il voit aussi un joueur éclairé
    /// sans bloc entre eux et le poursuit.
    /// [choix] 24 segments ; vitesse 16 vers une vibration, 13 en chasse ; un joueur « éclairé » tient une torche ou un
    /// bâton lumineux, a un familier lumineux, ou (hors serveur) se tient dans une lumière vive ; perdu de vue 3 s : il
    /// s'arrête ; vue jusqu'à 90 cases. Apparition rare dans toute The Void sauf le Nest (0,015 ; 0,05 dans The pure dark,
    /// « highest spawn rate »), un seul à la fois (VoidGlobalNPC).
    /// </summary>
    public class SecretaryHead : ModNPC
    {
        public const int Segments = 24;
        private ref float State => ref NPC.ai[0];        // 0 repos, 1 vers une vibration, 2 chasse
        private ref float LostSight => ref NPC.ai[1];
        private Vector2 goal;
        private uint goalTick;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Scale = 0.4f, PortraitScale = 0.4f };
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 110;
            NPC.lifeMax = 5000000;
            NPC.damage = 1000;
            NPC.defense = 45;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = new SoundStyle("CalamityMod/Sounds/NPCHit/AstrumAureusHit");
            NPC.DeathSound = SoundID.NPCDeath54;
            NPC.value = 15;
            NPC.rarity = 1;
            NPC.Calamity().DR = 0.2f;
            NPC.netAlways = true;
            Items.WikiBannerItem.Apply(this, "Secretary");
        }

        // {{dv|…}} à une seule valeur : la même en toute difficulté
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = 5000000;
            NPC.damage = 1000;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) =>
            bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.SecretaryHead.Bestiary"));

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int previous = NPC.whoAmI;
            for (int i = 1; i <= Segments; i++)
            {
                int type = i == Segments ? ModContent.NPCType<SecretaryTail>() : ModContent.NPCType<SecretaryBody>();
                int segment = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, previous, NPC.whoAmI, i);
                Main.npc[segment].realLife = NPC.whoAmI;
                Main.npc[segment].netUpdate = true;
                previous = segment;
            }
            goalTick = SecretarySystem.VibrationTick;
        }

        /// <summary>Joueur porteur de lumière : torche ou bâton lumineux en main, familier lumineux, ou lumière vive sur lui.</summary>
        public static bool Lit(Player p)
        {
            Item held = p.HeldItem;
            if (held != null && !held.IsAir && (ItemID.Sets.Torches[held.type] || ItemID.Sets.Glowsticks[held.type]))
                return true;
            for (int i = 0; i < Player.MaxBuffs; i++)
                if (p.buffTime[i] > 0 && Main.lightPet[p.buffType[i]])
                    return true;
            if (Main.netMode != NetmodeID.Server)
            {
                Point c = p.Center.ToTileCoordinates();
                return Lighting.Brightness(c.X, c.Y) > 0.45f;
            }
            return false;
        }

        public override void AI()
        {
            // Proie visible : un joueur éclairé, à portée, sans bloc entre lui et la tête
            Player prey = null;
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead && NPC.Distance(p.Center) < 90 * 16 && Lit(p) && Collision.CanHitLine(NPC.Center, 1, 1, p.Center, 1, 1)
                    && (prey == null || NPC.Distance(p.Center) < NPC.Distance(prey.Center)))
                    prey = p;
            if (prey != null)
            {
                if (State != 2f)
                {
                    SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                    NPC.netUpdate = true;
                }
                State = 2f;
                LostSight = 0f;
                NPC.target = prey.whoAmI;
                goal = prey.Center;
            }
            else if (State == 2f && ++LostSight > 180f)
            {
                State = 0f;
                NPC.netUpdate = true;
            }
            else if (State == 2f && NPC.target >= 0 && NPC.target < Main.maxPlayers && Main.player[NPC.target].active)
                goal = Main.player[NPC.target].Center;

            // Vibration plus récente que la dernière suivie : il y file
            if (State != 2f && SecretarySystem.VibrationTick != goalTick)
            {
                goalTick = SecretarySystem.VibrationTick;
                goal = SecretarySystem.Vibration;
                State = 1f;
                NPC.netUpdate = true;
            }

            if (State == 0f)
            {
                // Repos : presque immobile, il ondule à peine
                NPC.velocity *= 0.95f;
                if (NPC.velocity.Length() < 0.4f)
                    NPC.velocity = (NPC.rotation + MathF.Sin(Main.GlobalTimeWrappedHourly) * 0.6f).ToRotationVector2() * 0.4f;
            }
            else
            {
                float speed = State == 1f ? 16f : 13f;
                Vector2 to = goal - NPC.Center;
                if (State == 1f && to.Length() < 48f)
                    State = 0f;
                else
                {
                    Vector2 want = to.SafeNormalize(Vector2.UnitY) * speed;
                    NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.06f);
                }
            }
            if (NPC.velocity.LengthSquared() > 0.01f)
                NPC.rotation = NPC.velocity.ToRotation();
            NPC.timeLeft = Math.Max(NPC.timeLeft, 600);

            // Bruit de creusage en mouvement dans la roche
            if (NPC.velocity.Length() > 6f && Main.GameUpdateCount % 40 == 0 && Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                SoundEngine.PlaySound(SoundID.WormDig, NPC.Center);
        }

        public override bool CheckActive() => !TheVoid.Active;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => SecretaryBody.Draw(NPC, spriteBatch, screenPos, drawColor);
    }

    /// <summary>Segment : suit le précédent (ai[1]), tête ai[2], rang ai[3].</summary>
    public class SecretaryBody : ModNPC
    {
        protected virtual float Spacing => 74f;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = NPC.height = 76;
            NPC.lifeMax = 5000000;
            NPC.damage = 1000;
            NPC.defense = 45;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.behindTiles = true;
            NPC.HitSound = new SoundStyle("CalamityMod/Sounds/NPCHit/AstrumAureusHit");
            NPC.DeathSound = SoundID.NPCDeath54;
            NPC.dontCountMe = true;
            NPC.Calamity().DR = 0.2f;
            NPC.netAlways = true;
            Items.WikiBannerItem.Apply(this, "Secretary", ModContent.NPCType<SecretaryHead>());
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) => NPC.damage = this is SecretaryTail ? 100 : 1000;

        public override bool CheckActive() => false;

        public override void AI()
        {
            NPC previous = Main.npc[(int)NPC.ai[1]];
            NPC head = Main.npc[(int)NPC.ai[2]];
            if (!head.active || head.ModNPC is not SecretaryHead || !previous.active)
            {
                NPC.life = 0;
                NPC.active = false;
                return;
            }
            Vector2 toPrevious = previous.Center - NPC.Center;
            NPC.rotation = toPrevious.ToRotation();
            float gap = previous.ModNPC is SecretaryHead ? 100f : Spacing;
            NPC.Center = previous.Center - toPrevious.SafeNormalize(Vector2.UnitX) * gap;
            NPC.velocity = Vector2.Zero;
        }

        /// <summary>Sprites du wiki tournés vers le haut : rotation de la direction + 90°.</summary>
        public static bool Draw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[npc.type].Value;
            spriteBatch.Draw(tex, npc.Center - screenPos, null, npc.GetAlpha(drawColor), npc.rotation + MathHelper.PiOver2, tex.Size() / 2f, npc.scale,
                SpriteEffects.None, 0f);
            return false;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => Draw(NPC, spriteBatch, screenPos, drawColor);
    }

    public class SecretaryTail : SecretaryBody
    {
        protected override float Spacing => 88f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.width = NPC.height = 70;
            NPC.damage = 100;
        }
    }

    /// <summary>Vibrations de The Void : dernier bloc frappé à la pioche (case, moment), lu par toutes les Secretary.</summary>
    public class SecretarySystem : GlobalTile
    {
        public static Vector2 Vibration;
        public static uint VibrationTick;

        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!TheVoid.Active || WorldGen.generatingWorld || effectOnly)
                return;
            Vibration = new Vector2(i * 16 + 8, j * 16 + 8);
            VibrationTick = Main.GameUpdateCount;
        }
    }
}
