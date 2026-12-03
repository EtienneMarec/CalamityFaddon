using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Content.NPCs.TownSlimes;
using CalamityMod.Items.Armor.Statigel;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

// Goozmarie (03/12) : PNJ de ville qui se transforme en n'importe quel ennemi ou boss. Choix : docs/decisions.md, « Goozmarie ».

namespace CalamityFandom.Content.NPCs.Goozmarie
{
    /// <summary>
    /// Wiki : Goozmarie.txt — PNJ de ville (Godseeker Mode : après la Moon Lord) qui arrive quand tous les Town Slimes sont
    /// dans le monde. Se défend avec un rayon chromatique tiré de son œil. Se transforme en l'ennemi ou le boss choisi (sans
    /// butin, sans bannière ni Tally Counter), avec des buffs et débuffs choisis appliqués au joueur pendant la
    /// transformation ; elle revient quand la créature est vaincue ou disparaît. Pendant ce temps, aucun ennemi n'apparaît et
    /// aucun boss ne peut être invoqué. Titre au hasard parmi les deux listes de la page.
    /// </summary>
    [AutoloadHead]
    public class Goozmarie : ModNPC
    {
        public static readonly string[] Title1 = { "Slimey", "Gelatinous", "Sludge", "Goopy", "Jelly", "Slippery", "Squishy", "Chromatic" };
        public static readonly string[] Title2 = { "Princess", "Queen", "Monarch", "Herald", "Ambassador", "Lady", "Beauty", "Paladin" };

        /// <summary>Indice (dans Main.npc) et type de la créature en laquelle elle est transformée ; -1 sinon.</summary>
        public int Into = -1, IntoType;
        private int beamTimer;

        public bool Transformed => Into >= 0;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.ExtraFramesCount[Type] = 0;
            NPCID.Sets.AttackFrameCount[Type] = 0;
            NPCID.Sets.DangerDetectRange[Type] = 400;
            NPCID.Sets.AttackType[Type] = -1;
            NPCID.Sets.ShimmerTownTransform[Type] = false;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Shimmer] = true;
            NPCID.Sets.TownNPCBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 24;
            NPC.height = 62;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 20000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.2f;
            AnimationType = -1;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs.Goozmarie.Bestiary"));

        public override bool CanTownNPCSpawn(int numTownNPCs)
            => NPC.downedMoonlord && TownSlimeTypes.All(NPC.AnyNPCs);

        public static int[] TownSlimeTypes => new[]
        {
            ModContent.NPCType<NinjaSlime>(), ModContent.NPCType<Cataraslime>(), ModContent.NPCType<AstroSlime>(),
            ModContent.NPCType<ToxicSlime>(), ModContent.NPCType<StiriaticSlime>(), ModContent.NPCType<ThreateningSlime>(),
        };

        public override List<string> SetNPCNameList() => new() { "Goozmarie" };

        // « Goozmarie the <titre> » : deux mots tirés au sort une fois par monde
        public override void ModifyTypeName(ref string typeName)
            => typeName = Title1[GoozmarieSystem.Title % 8] + " " + Title2[GoozmarieSystem.Title / 8 % 8];

        public override void OnSpawn(IEntitySource source)
        {
            if (!GoozmarieSystem.TitleChosen)
            {
                GoozmarieSystem.Title = Main.rand.Next(64);
                GoozmarieSystem.TitleChosen = true;
            }
        }

        public override string GetChat()
        {
            string Q(string k) => Language.GetTextValue("Mods.CalamityFandom.NPCs.Goozmarie." + k);
            if (NPC.homeless)
                return Q("Homeless" + Main.rand.Next(2));
            var lines = new List<string>();
            for (int i = 0; i < 4; i++)
                lines.Add(Q("Anytime" + i));
            if (BirthdayParty.PartyIsUp)
                lines.AddRange(new[] { Q("Party0"), Q("Party1") });
            if (Main.bloodMoon)
                lines.AddRange(new[] { Q("BloodMoon0"), Q("BloodMoon1") });
            if (Main.slimeRain)
                lines.Add(Q("SlimeRain"));
            if (!DownedBossSystem.downedSlimeGod && !NPC.downedQueenSlime)
                lines.Add(Q("Titans"));
            if (DownedBossSystem.downedAstrumDeus)
                lines.Add(Q("AstrumDeus"));
            Player p = Main.LocalPlayer;
            if (p.armor[1].type == ModContent.ItemType<StatigelArmor>() && p.armor[2].type == ModContent.ItemType<StatigelGreaves>()
                && p.armor[0].ModItem?.GetType().Namespace == typeof(StatigelArmor).Namespace)
                lines.Add(Q("Statigel"));
            if (p.armor[0].type == ItemID.NinjaHood && p.armor[1].type == ItemID.NinjaShirt && p.armor[2].type == ItemID.NinjaPants)
                lines.Add(Q("Ninja"));
            return Main.rand.Next(lines);
        }

        public override void SetChatButtons(ref string button, ref string button2)
            => button = Language.GetTextValue("Mods.CalamityFandom.NPCs.Goozmarie.Transform");

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (!firstButton)
                return;
            Main.npcChatText = "";
            Main.LocalPlayer.SetTalkNPC(-1);
            GoozmarieUISystem.Open(NPC.whoAmI);
        }

        public override bool CanChat() => !Transformed;

        public override bool PreAI()
        {
            if (!Transformed)
                return true;
            // Transformée : invisible, intouchable, suit la créature pour réapparaître là où elle disparaît
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.velocity = Vector2.Zero;
            NPC current = Main.npc[Into];
            bool gone = !current.active || current.type != IntoType || current.life <= 0;
            if (!gone)
                NPC.Center = current.Center;
            if (gone && Main.netMode != NetmodeID.MultiplayerClient)
                EndTransformation();
            return false;
        }

        public override void PostAI()
        {
            NPC.dontTakeDamage = false;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            // Rayon chromatique tiré de l'œil sur l'ennemi le plus proche
            if (Main.netMode == NetmodeID.MultiplayerClient || ++beamTimer < 45)
                return;
            NPC target = null;
            float best = 400f;
            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.friendly || n.lifeMax <= 5 || n.dontTakeDamage || !n.CanBeChasedBy())
                    continue;
                float d = n.Distance(NPC.Center);
                if (d < best && Collision.CanHitLine(NPC.Center, 1, 1, n.Center, 1, 1))
                {
                    best = d;
                    target = n;
                }
            }
            if (target == null)
                return;
            beamTimer = 0;
            NPC.direction = NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
            Vector2 eye = Eye;
            Projectile.NewProjectile(NPC.GetSource_FromAI(), eye, (target.Center - eye).SafeNormalize(Vector2.UnitX), ModContent.ProjectileType<ChromaticBeam>(),
                150, 2f, Main.myPlayer, Math.Min(target.Distance(eye) + 40f, 600f));
        }

        public Vector2 Eye => NPC.Top + new Vector2(NPC.spriteDirection * 4f, 14f);

        /// <summary>Serveur / solo : se transforme en <paramref name="type"/>, à sa place.</summary>
        public void Transform(int type)
        {
            if (Transformed || type <= 0 || type >= NPCLoader.NPCCount)
                return;
            // Marquage dès la création (certains boss créent leurs segments pendant leur apparition)
            GoozmarieSpawn.Spawning = true;
            int i = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Bottom.Y, type, 0);
            GoozmarieSpawn.Spawning = false;
            if (i < 0 || i >= Main.maxNPCs)
                return;
            NPC n = Main.npc[i];
            n.GetGlobalNPC<GoozmarieSpawn>().FromGoozmarie = true;
            n.value = 0;
            if (n.boss)
                n.target = NPC.FindClosestPlayer();
            Into = i;
            IntoType = type;
            Smoke();
            NPC.netUpdate = true;
        }

        private void EndTransformation()
        {
            Into = -1;
            NPC.position.X = MathHelper.Clamp(NPC.position.X, 800f, Main.maxTilesX * 16f - 800f);
            NPC.position.Y = MathHelper.Clamp(NPC.position.Y, 800f, Main.maxTilesY * 16f - 800f);
            Smoke();
            NPC.netUpdate = true;
        }

        private void Smoke()
        {
            if (Main.netMode == NetmodeID.Server)
                return;
            SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
            for (int k = 0; k < 40; k++)
                Dust.NewDustPerfect(NPC.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(6f, 6f), 0, Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.6f), 1.4f).noGravity = true;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((short)Into);
            writer.Write(IntoType);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            int was = Into;
            Into = reader.ReadInt16();
            IntoType = reader.ReadInt32();
            if ((was >= 0) != (Into >= 0))
                Smoke();
        }

        public override void FindFrame(int frameHeight) => NPC.frame.Y = 0;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Transformed)
                return false;
            Texture2D tex = TextureAssets.Npc[Type].Value;
            float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f + NPC.whoAmI) * 1.5f;
            spriteBatch.Draw(tex, NPC.Bottom - screenPos + new Vector2(0f, NPC.gfxOffY + 2f + bob), null, NPC.GetAlpha(drawColor), 0f,
                new Vector2(tex.Width / 2f, tex.Height), 0.75f, NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 30 : 5); i++)
                Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.TintableDust, hit.HitDirection, -1f, 100, Main.hslToRgb(Main.rand.NextFloat(), 0.8f, 0.6f));
        }
    }

    /// <summary>Rayon chromatique : trait aux couleurs de l'arc-en-ciel, 1/4 s, chaque ennemi touché une fois (ai[0] = longueur).</summary>
    public class ChromaticBeam : ModProjectile
    {
        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.npcProj = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 15;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.timeLeft == 15)
                SoundEngine.PlaySound(SoundID.Item12 with { Pitch = 0.3f }, Projectile.Center);
            Lighting.AddLight(Projectile.Center, 0.6f, 0.6f, 0.8f);
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.velocity * Projectile.ai[0], 10f, ref _);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            float fade = Projectile.timeLeft / 15f;
            float rot = Projectile.velocity.ToRotation();
            int segments = 24;
            float step = Projectile.ai[0] / segments;
            for (int s = 0; s < segments; s++)
            {
                Vector2 at = Projectile.Center + Projectile.velocity * (s * step) - Main.screenPosition;
                Color c = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.8f + s / (float)segments) % 1f, 1f, 0.65f) * fade;
                c.A = 0;
                Main.EntitySpriteDraw(px, at, new Rectangle(0, 0, 1, 1), c, rot, new Vector2(0f, 0.5f), new Vector2(step + 1f, 8f * fade), SpriteEffects.None);
            }
            return false;
        }
    }

    /// <summary>Créatures nées d'une transformation (et leurs sbires / segments) : ni butin, ni bannière, ni boss vaincu.</summary>
    public class GoozmarieSpawn : GlobalNPC
    {
        public bool FromGoozmarie;
        public static bool Spawning;

        public override bool InstancePerEntity => true;

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (Spawning || source is EntitySource_Parent { Entity: NPC parent } && parent.active && parent.GetGlobalNPC<GoozmarieSpawn>().FromGoozmarie)
            {
                FromGoozmarie = true;
                npc.value = 0;
            }
        }

        public override bool PreKill(NPC npc) => !FromGoozmarie;

        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (GoozmarieSystem.AnyTransformed)
                maxSpawns = 0;
        }
    }

    /// <summary>Pas d'invocation de boss pendant une transformation.</summary>
    public class GoozmarieSummonBlock : GlobalItem
    {
        public override bool CanUseItem(Item item, Player player)
            => !(GoozmarieSystem.AnyTransformed && ItemID.Sets.SortingPriorityBossSpawns[item.type] > -1);
    }

    /// <summary>Buffs et débuffs choisis : appliqués au joueur tant qu'une Goozmarie est transformée.</summary>
    public class GoozmariePlayer : ModPlayer
    {
        public readonly HashSet<int> Chosen = new();

        public override void PostUpdateBuffs()
        {
            if (!GoozmarieSystem.AnyTransformed)
            {
                Chosen.Clear();
                return;
            }
            foreach (int b in Chosen)
                if (b > 0 && b < BuffLoader.BuffCount)
                    Player.AddBuff(b, 2, true);
        }
    }

    public class GoozmarieSystem : ModSystem
    {
        public static int Title;
        public static bool TitleChosen;
        public static bool AnyTransformed { get; private set; }

        public override void ClearWorld()
        {
            Title = 0;
            TitleChosen = false;
            AnyTransformed = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (TitleChosen)
                tag["goozmarieTitle"] = Title;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            TitleChosen = tag.ContainsKey("goozmarieTitle");
            Title = tag.GetInt("goozmarieTitle");
        }

        public override void NetSend(BinaryWriter writer) => writer.Write((byte)Title);

        public override void NetReceive(BinaryReader reader) => Title = reader.ReadByte();

        public override void PostUpdateNPCs()
        {
            int type = ModContent.NPCType<Goozmarie>();
            AnyTransformed = false;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == type && n.ModNPC is Goozmarie g && g.Transformed)
                    AnyTransformed = true;
        }

        /// <summary>Client : demande la transformation au serveur (en solo, directement).</summary>
        public static void Request(int npcIndex, int type)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                if (Main.npc[npcIndex].ModNPC is Goozmarie g)
                    g.Transform(type);
                return;
            }
            ModPacket p = ModContent.GetInstance<CalamityFandom>().GetPacket();
            p.Write((byte)CalamityFandom.ExtraPacket.GoozmarieTransform);
            p.Write((short)npcIndex);
            p.Write(type);
            p.Send();
        }

        public static void Receive(BinaryReader reader)
        {
            int index = reader.ReadInt16();
            int type = reader.ReadInt32();
            if (Main.netMode == NetmodeID.Server && index >= 0 && index < Main.maxNPCs && Main.npc[index].active && Main.npc[index].ModNPC is Goozmarie g)
                g.Transform(type);
        }
    }

    // ------------------------------------------------------------------ Fenêtre de transformation

    [Autoload(Side = ModSide.Client)]
    public class GoozmarieUISystem : ModSystem
    {
        private static UserInterface ui;
        private static UIState state;
        public static int NpcIndex = -1;

        public override void Load()
        {
            ui = new UserInterface();
            state = new UIState();
            state.Append(new GoozmariePanel());
        }

        public override void Unload()
        {
            ui = null;
            state = null;
        }

        public static void Open(int npc)
        {
            NpcIndex = npc;
            GoozmariePanel.Reset();
            ui.SetState(state);
        }

        public static void Close()
        {
            NpcIndex = -1;
            ui?.SetState(null);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (NpcIndex < 0)
                return;
            NPC n = Main.npc[NpcIndex];
            if (!n.active || n.ModNPC is not Goozmarie g || g.Transformed || Main.LocalPlayer.dead || Main.LocalPlayer.Distance(n.Center) > 400f
                || Main.keyState.IsKeyDown(Keys.Escape) || Main.playerInventory)
            {
                Close();
                return;
            }
            ui.Update(gameTime);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
            if (index < 0 || NpcIndex < 0)
                return;
            layers.Insert(index, new LegacyGameInterfaceLayer("CalamityFandom: Goozmarie", () =>
            {
                ui.Draw(Main.spriteBatch, new GameTime());
                return true;
            }, InterfaceScaleType.UI));
        }
    }

    /// <summary>
    /// Deux colonnes avec recherche : la créature (ennemis et boss, par nom) et les buffs / débuffs à recevoir pendant la
    /// transformation ; bouton « Transform! ».
    /// </summary>
    public class GoozmariePanel : UIElement
    {
        private const int Rows = 12;
        private static List<(int type, string name, bool boss)> creatures;
        private static List<(int type, string name)> buffs;
        private static string creatureSearch = "", buffSearch = "";
        private static int focus; // 0 : rien, 1 : créature, 2 : buffs
        private static int creatureScroll, buffScroll, chosenType;

        public static void Reset()
        {
            creatureSearch = buffSearch = "";
            focus = 1;
            creatureScroll = buffScroll = 0;
            chosenType = 0;
            Build();
        }

        private static void Build()
        {
            if (creatures != null)
                return;
            // Un type par nom ; pour les vers, la tête (« Head » dans le nom interne), sinon le boss, sinon le premier
            var byName = new Dictionary<string, (int type, bool boss, int score)>();
            int gooz = ModContent.NPCType<Goozmarie>();
            for (int t = 1; t < NPCLoader.NPCCount; t++)
            {
                if (t == gooz || !ContentSamples.NpcsByNetId.TryGetValue(t, out NPC s) || s.townNPC || s.friendly || s.lifeMax <= 5 || s.CountsAsACritter)
                    continue;
                string name = Lang.GetNPCNameValue(t);
                if (string.IsNullOrWhiteSpace(name) || name.StartsWith("Mods."))
                    continue;
                string internalName = NPCID.Search.TryGetName(t, out string n) ? n : "";
                int score = (internalName.Contains("Head") ? 4 : 0) + (s.boss ? 2 : 0) - (internalName.Contains("Body") || internalName.Contains("Tail") ? 4 : 0);
                if (!byName.TryGetValue(name, out var old) || score > old.score)
                    byName[name] = (t, s.boss, score);
            }
            creatures = byName.Select(kv => (kv.Value.type, kv.Key, kv.Value.boss)).OrderBy(c => c.Key).ToList();
            buffs = new();
            for (int b = 1; b < BuffLoader.BuffCount; b++)
            {
                string name = Lang.GetBuffName(b);
                if (!string.IsNullOrWhiteSpace(name) && !name.StartsWith("Mods."))
                    buffs.Add((b, name));
            }
            buffs = buffs.GroupBy(b => b.name).Select(g => g.First()).OrderBy(b => b.name).ToList();
        }

        private static string T(string k) => Language.GetTextValue("Mods.CalamityFandom.NPCs.Goozmarie.UI." + k);

        protected override void DrawSelf(SpriteBatch sb)
        {
            Build();
            var font = FontAssets.MouseText.Value;
            int w = 640, h = 470;
            Rectangle panel = new(Main.screenWidth / 2 - w / 2, Main.screenHeight / 2 - h / 2, w, h);
            Utils.DrawInvBG(sb, panel, new Color(63, 65, 151, 255) * 0.92f);
            if (panel.Contains(Main.MouseScreen.ToPoint()))
                Main.LocalPlayer.mouseInterface = true;
            Utils.DrawBorderString(sb, T("Title"), new Vector2(panel.X + 16, panel.Y + 10), Color.White);

            var gp = Main.LocalPlayer.GetModPlayer<GoozmariePlayer>();
            // Colonne gauche : créature
            Rectangle left = new(panel.X + 14, panel.Y + 40, 296, 360);
            Rectangle right = new(panel.X + 330, panel.Y + 40, 296, 360);
            DrawSearch(sb, new Rectangle(left.X, left.Y, left.Width, 28), ref creatureSearch, 1, T("Creature"));
            DrawSearch(sb, new Rectangle(right.X, right.Y, right.Width, 28), ref buffSearch, 2, T("Buffs"));

            var cList = creatures.Where(c => c.name.Contains(creatureSearch, StringComparison.OrdinalIgnoreCase)).ToList();
            var bList = buffs.Where(b => b.name.Contains(buffSearch, StringComparison.OrdinalIgnoreCase)).ToList();
            Scroll(left, ref creatureScroll, cList.Count);
            Scroll(right, ref buffScroll, bList.Count);
            for (int i = 0; i < Rows && i + creatureScroll < cList.Count; i++)
            {
                var c = cList[i + creatureScroll];
                Rectangle row = new(left.X, left.Y + 34 + i * 26, left.Width, 24);
                if (Row(sb, row, c.name + (c.boss ? " " + T("Boss") : ""), c.type == chosenType, c.boss ? new Color(255, 190, 90) : Color.White))
                    chosenType = c.type;
            }
            for (int i = 0; i < Rows && i + buffScroll < bList.Count; i++)
            {
                var b = bList[i + buffScroll];
                Rectangle row = new(right.X, right.Y + 34 + i * 26, right.Width, 24);
                if (Row(sb, row, b.name, gp.Chosen.Contains(b.type), Main.debuff[b.type] ? new Color(255, 130, 130) : new Color(140, 255, 140)))
                {
                    if (!gp.Chosen.Remove(b.type))
                        gp.Chosen.Add(b.type);
                }
            }

            // Bas : choix courant et bouton
            string chosen = chosenType > 0 ? Lang.GetNPCNameValue(chosenType) : T("None");
            Utils.DrawBorderString(sb, T("Chosen") + " " + chosen + "   " + T("BuffCount") + " " + gp.Chosen.Count,
                new Vector2(panel.X + 16, panel.Bottom - 56), Color.White, 0.85f);
            Rectangle go = new(panel.Right - 170, panel.Bottom - 40, 150, 30);
            if (Button(sb, go, T("Go"), chosenType > 0))
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                GoozmarieSystem.Request(GoozmarieUISystem.NpcIndex, chosenType);
                GoozmarieUISystem.Close();
            }
            Rectangle close = new(panel.Right - 330, panel.Bottom - 40, 150, 30);
            if (Button(sb, close, T("Close"), true))
            {
                gp.Chosen.Clear();
                GoozmarieUISystem.Close();
            }
        }

        private static void DrawSearch(SpriteBatch sb, Rectangle box, ref string text, int id, string label)
        {
            bool hover = box.Contains(Main.MouseScreen.ToPoint());
            if (hover && Main.mouseLeft && Main.mouseLeftRelease)
                focus = id;
            Utils.DrawInvBG(sb, box, focus == id ? new Color(40, 40, 90) : new Color(25, 25, 60));
            if (focus == id)
            {
                PlayerInput.WritingText = true;
                Main.instance.HandleIME();
                text = Main.GetInputText(text);
                if (text.Length > 30)
                    text = text[..30];
            }
            string shown = text.Length == 0 && focus != id ? label : text + (focus == id && Main.GlobalTimeWrappedHourly % 1f < 0.5f ? "|" : "");
            Utils.DrawBorderString(sb, shown, new Vector2(box.X + 8, box.Y + 5), text.Length == 0 && focus != id ? Color.Gray : Color.White, 0.9f);
        }

        private static void Scroll(Rectangle area, ref int scroll, int count)
        {
            if (area.Contains(Main.MouseScreen.ToPoint()))
            {
                int wheel = PlayerInput.ScrollWheelDeltaForUI;
                if (wheel != 0)
                    scroll -= Math.Sign(wheel) * 3;
                PlayerInput.LockVanillaMouseScroll("CalamityFandom/Goozmarie");
            }
            scroll = Math.Clamp(scroll, 0, Math.Max(0, count - Rows));
        }

        private static bool Row(SpriteBatch sb, Rectangle row, string text, bool selected, Color color)
        {
            bool hover = row.Contains(Main.MouseScreen.ToPoint());
            if (selected || hover)
                sb.Draw(TextureAssets.MagicPixel.Value, row, selected ? new Color(120, 120, 220) * 0.6f : Color.White * 0.12f);
            Utils.DrawBorderString(sb, text, new Vector2(row.X + 6, row.Y + 3), color, 0.85f);
            bool click = hover && Main.mouseLeft && Main.mouseLeftRelease;
            if (click)
                SoundEngine.PlaySound(SoundID.MenuTick);
            return click;
        }

        private static bool Button(SpriteBatch sb, Rectangle box, string text, bool enabled)
        {
            bool hover = enabled && box.Contains(Main.MouseScreen.ToPoint());
            Utils.DrawInvBG(sb, box, hover ? new Color(90, 90, 200) : new Color(50, 50, 120) * (enabled ? 1f : 0.5f));
            Vector2 size = FontAssets.MouseText.Value.MeasureString(text);
            Utils.DrawBorderString(sb, text, box.Center.ToVector2() - size / 2f + new Vector2(0, 4), enabled ? Color.White : Color.Gray);
            return hover && Main.mouseLeft && Main.mouseLeftRelease;
        }
    }
}
