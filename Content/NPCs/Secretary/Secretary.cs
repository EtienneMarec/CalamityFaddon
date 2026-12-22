using System;
using System.IO;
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
    /// Wiki: Secretary.txt — worm of The Void (5,000,000 shared HP, defense 45, 20% reduction, immune to everything,
    /// head and body 1000 on contact, tail 100). Almost motionless; drawn by vibrations: any block hit with
    /// a pickaxe in The Void, anywhere (not walls), draws it at full speed; it also sees a lit player
    /// with no block between them and chases them.
    /// [choix] 24 segments; speed 16 toward a vibration, 13 when chasing; a "lit" player holds a torch or a
    /// glowstick, has a light pet, or stands in bright light; lost from sight for 3 s: it
    /// stops; sight up to 90 tiles. Rare spawn throughout The Void except the Nest (0.015; 0.05 in The pure dark,
    /// "highest spawn rate"), only one at a time (VoidGlobalNPC).
    /// </summary>
    public class SecretaryHead : ModNPC
    {
        public const int Segments = 24;
        private ref float State => ref NPC.ai[0];        // 0 rest, 1 toward a vibration, 2 chase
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
            NPC.HitSound = new SoundStyle("CalamityMod/Sounds/NPCHit/AureusHit", 4);
            NPC.DeathSound = SoundID.NPCDeath54;
            NPC.value = 15;
            NPC.rarity = 1;
            NPC.Calamity().DR = 0.2f;
            NPC.netAlways = true;
            Items.WikiBannerItem.Apply(this, "Secretary");
        }

        // {{dv|…}} with a single value: the same in every difficulty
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
                int segment = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, 0f, previous, NPC.whoAmI, i);
                Main.npc[segment].realLife = NPC.whoAmI;
                Main.npc[segment].netUpdate = true;
                previous = segment;
            }
            goalTick = SecretarySystem.VibrationTick;
        }

        /// <summary>Light-bearing player: torch or glowstick in hand, light pet, or bright light on them.</summary>
        public static bool Lit(Player p)
        {
            Item held = p.HeldItem;
            if (held != null && !held.IsAir && (ItemID.Sets.Torches[held.type] || ItemID.Sets.Glowsticks[held.type]))
                return true;
            for (int i = 0; i < Player.MaxBuffs; i++)
                if (p.buffTime[i] > 0 && Main.lightPet[p.buffType[i]])
                    return true;
            return p.GetModPlayer<CarriedLight>().Bright;
        }

        public override void SendExtraAI(BinaryWriter writer) => writer.WriteVector2(goal);

        public override void ReceiveExtraAI(BinaryReader reader) => goal = reader.ReadVector2();

        public override void AI()
        {
            // The server chooses what it follows; the clients receive the state and the goal
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Hunt();
            else if (State == 2f && NPC.HasValidTarget)
                goal = Main.player[NPC.target].Center;
            Move();
        }

        private void Hunt()
        {
            // Visible prey: a lit player, in range, with no block between them and the head
            Player prey = null;
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead && NPC.Distance(p.Center) < 90 * 16 && Lit(p) && Collision.CanHitLine(NPC.Center, 1, 1, p.Center, 1, 1)
                    && (prey == null || NPC.Distance(p.Center) < NPC.Distance(prey.Center)))
                    prey = p;
            if (prey != null)
            {
                if (State != 2f)
                    NPC.netUpdate = true;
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

            // Vibration more recent than the last one followed: it rushes there
            if (State != 2f && SecretarySystem.VibrationTick != goalTick)
            {
                goalTick = SecretarySystem.VibrationTick;
                goal = SecretarySystem.Vibration;
                State = 1f;
                NPC.netUpdate = true;
            }
        }

        private void Move()
        {
            if (State == 2f && NPC.localAI[0] != 2f)
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            NPC.localAI[0] = State;
            if (State == 0f)
            {
                // Rest: almost motionless, it barely undulates
                NPC.velocity *= 0.95f;
                if (NPC.velocity.Length() < 0.4f)
                    NPC.velocity = (NPC.rotation + MathF.Sin(Main.GlobalTimeWrappedHourly) * 0.6f).ToRotationVector2() * 0.4f;
            }
            else
            {
                float speed = State == 1f ? 16f : 13f;
                Vector2 to = goal - NPC.Center;
                if (State == 1f && to.Length() < 48f)
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        State = 0f;
                        NPC.netUpdate = true;
                    }
                }
                else
                {
                    Vector2 want = to.SafeNormalize(Vector2.UnitY) * speed;
                    NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.06f);
                }
            }
            if (NPC.velocity.LengthSquared() > 0.01f)
                NPC.rotation = NPC.velocity.ToRotation();
            NPC.timeLeft = Math.Max(NPC.timeLeft, 600);

            // Digging noise while moving through rock
            if (NPC.velocity.Length() > 6f && Main.GameUpdateCount % 40 == 0 && Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                SoundEngine.PlaySound(SoundID.WormDig, NPC.Center);
        }

        public override bool CheckActive() => !TheVoid.Active;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) => SecretaryBody.Draw(NPC, spriteBatch, screenPos, drawColor);
    }

    /// <summary>Segment: follows the previous one (ai[1]), head ai[2], rank ai[3].</summary>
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
            NPC.HitSound = new SoundStyle("CalamityMod/Sounds/NPCHit/AureusHit", 4);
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
                WormSegment.Lose(NPC);
                return;
            }
            WormSegment.Link(NPC, head);
            Vector2 toPrevious = previous.Center - NPC.Center;
            NPC.rotation = toPrevious.ToRotation();
            float gap = previous.ModNPC is SecretaryHead ? 100f : Spacing;
            NPC.Center = previous.Center - toPrevious.SafeNormalize(Vector2.UnitX) * gap;
            NPC.velocity = Vector2.Zero;
        }

        /// <summary>Wiki sprites facing up: direction rotation + 90°.</summary>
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

    /// <summary>Bright light on the player: only their own screen knows it, so it is sent to the server (The Void only).</summary>
    public class CarriedLight : ModPlayer
    {
        public bool Bright;

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Main.netMode == NetmodeID.Server || !TheVoid.Active || Main.GameUpdateCount % 10 != 0)
                return;
            Point c = Player.Center.ToTileCoordinates();
            bool bright = Lighting.Brightness(c.X, c.Y) > 0.45f;
            if (bright == Bright)
                return;
            Bright = bright;
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)CalamityFandom.ExtraPacket.CarriesLight);
            packet.Write(bright);
            packet.Send();
        }

        public static void Receive(BinaryReader reader, int sender)
        {
            bool bright = reader.ReadBoolean();
            if (Main.netMode == NetmodeID.Server)
                Main.player[sender].GetModPlayer<CarriedLight>().Bright = bright;
        }
    }

    /// <summary>Vibrations of The Void: last block hit with a pickaxe (tile, time), read by every Secretary.</summary>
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
