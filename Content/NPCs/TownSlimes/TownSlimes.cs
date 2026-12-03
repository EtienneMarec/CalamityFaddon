using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;

// Town Slimes (lot du 03/12). Le wiki n'a qu'une image fixe par slime : on la dessine en sautillant (écrasée / étirée).

namespace CalamityFandom.Content.NPCs.TownSlimes
{
    /// <summary>
    /// Slime de ville du wiki : PNJ de ville (maison, carte, caresses comme les Town Slimes de Terraria), noms et répliques
    /// de la page. Débloqué une fois pour toutes par l'événement de la page, puis il revient comme un PNJ de ville.
    /// </summary>
    [AutoloadHead]
    public abstract class TownSlime : ModNPC
    {
        /// <summary>Noms de la page.</summary>
        protected abstract string[] Names { get; }
        protected virtual int QuoteCount => 3;
        public abstract int Index { get; }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.IsTownSlime[Type] = true;
            NPCID.Sets.IsTownPet[Type] = true;
            NPCID.Sets.ExtraFramesCount[Type] = 0;
            NPCID.Sets.AttackFrameCount[Type] = 0;
            NPCID.Sets.DangerDetectRange[Type] = 250;
            NPCID.Sets.AttackType[Type] = -1;
            NPCID.Sets.NPCFramingGroup[Type] = 7;
            NPCID.Sets.ShimmerTownTransform[Type] = false;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Shimmer] = true;
            NPCID.Sets.PlayerDistanceWhilePetting[Type] = 28;
            NPCID.Sets.IsPetSmallForPetting[Type] = true;
            NPCID.Sets.TownNPCBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 26;
            NPC.height = 22;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 250;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
            => bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement("Mods.CalamityFandom.NPCs." + Name + ".Bestiary"));

        public override bool CanTownNPCSpawn(int numTownNPCs) => TownSlimeSystem.Unlocked[Index];

        public override List<string> SetNPCNameList() => Names.ToList();

        public override string GetChat() => Language.GetTextValue($"Mods.CalamityFandom.NPCs.{Name}.Quote{Main.rand.Next(QuoteCount)}");

        public override void SetChatButtons(ref string button, ref string button2) { }

        public override void FindFrame(int frameHeight) => NPC.frame.Y = 0;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            // Sautillement : écrasé au sol, étiré en l'air
            float stretch = MathHelper.Clamp(-NPC.velocity.Y * 0.04f, -0.15f, 0.2f);
            if (NPC.velocity.Y == 0f)
                stretch = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f + NPC.whoAmI) * 0.04f;
            Vector2 scale = new(1f - stretch, 1f + stretch);
            spriteBatch.Draw(tex, NPC.Bottom - screenPos + new Vector2(0f, NPC.gfxOffY + 2f), null, NPC.GetAlpha(drawColor), 0f,
                new Vector2(tex.Width / 2f, tex.Height), scale, NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (Main.dedServ)
                return;
            for (int i = 0; i < (NPC.life <= 0 ? 20 : 4); i++)
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType, hit.HitDirection, -1f, 100, DustColor, 1f);
        }

        protected virtual int DustType => DustID.TintableDust;
        protected virtual Color DustColor => Color.White;
    }

    /// <summary>Wiki : Town Slimes.txt — Ninja Slime : lancer un Shuriken sur un Blight Slime (pré-Hardmode).</summary>
    [AutoloadHead]
    public class NinjaSlime : TownSlime
    {
        public override int Index => 0;
        protected override string[] Names => new[] { "Slipstream Sam", "Sasuke", "Sine", "Sekiro", "Sakura", "Slash", "Shadow", "Shade", "Shatter", "Strike" };
        protected override Color DustColor => new(60, 60, 70);
    }

    /// <summary>Cataraslime : peut apparaître quand on tue un slime pendant une Blood Moon en Revengeance (pré-Hardmode).</summary>
    [AutoloadHead]
    public class Cataraslime : TownSlime
    {
        public override int Index => 1;
        protected override string[] Names => new[] { "Sanguine", "Slaughter", "Sacrifice", "Scarlet" };
        protected override Color DustColor => new(160, 20, 30);
    }

    /// <summary>Astro Slime : casser le Strange Meteorite de l'Astral Infection (Hardmode).</summary>
    [AutoloadHead]
    public class AstroSlime : TownSlime
    {
        public override int Index => 2;
        protected override string[] Names => new[] { "Spacey", "Star", "Sky", "Sagittarius", "Saga", "Shuttle", "Saturn", "Solaris", "Spiral", "Supernova", "Sedna", "SOS", "Susy" };
        protected override Color DustColor => new(120, 90, 200);
    }

    /// <summary>Toxic Slime : ouvrir une caisse du Sulphurous Sea dans ce biome après l'Aquatic Scourge (Hardmode).</summary>
    [AutoloadHead]
    public class ToxicSlime : TownSlime
    {
        public override int Index => 3;
        protected override string[] Names => new[] { "Snatcher", "Snapper", "Sulphur", "Slobber", "Sanguinos", "Splooge", "Sediment", "Scrappy", "Scratch", "Slop" };
        protected override Color DustColor => new(140, 170, 60);
    }

    /// <summary>Stiriatic Slime : lancer une Stiriatic Bar sur un Stiriatic Walkie (après la Moon Lord).</summary>
    [AutoloadHead]
    public class StiriaticSlime : TownSlime
    {
        public override int Index => 4;
        protected override string[] Names => new[] { "Stiry", "Suffery", "Stony" };
        protected override Color DustColor => new(150, 150, 160);
    }

    /// <summary>Threatening Slime : un slime de ville qui subit Eradication (après la Moon Lord).</summary>
    [AutoloadHead]
    public class ThreateningSlime : TownSlime
    {
        public override int Index => 5;
        protected override string[] Names => new[] { "Surge", "Scatter", "Spore", "Silicon", "Siligone", "Swarmer", "Salvo", "Smite", "Serpulo", "Scorch", "Spectre", "Sceptre", "Sublimate", "Segment" };
        protected override Color DustColor => new(230, 170, 60);
    }

    /// <summary>
    /// Déblocage des slimes de ville (sauvegardé par monde) et événements de la page.
    /// [choix] Chaque événement fait apparaître le slime sur place (ou transforme la créature visée) s'il n'est pas déjà là ;
    /// Cataraslime : 1 chance sur 20 par slime tué ; Toxic Slime : la « Suspicious Crate » n'a pas de page
    /// (docs/OBJETS_CITES.md), on prend la caisse du Sulphurous Sea (Abyssal Crate) en attendant ; Stiriatic Slime : la barre
    /// lancée (objet au sol) qui touche le Walkie est consommée ; Threatening Slime : Eradication sur un slime de ville,
    /// quelle que soit la source (aucune arme du wiki ne l'inflige pour l'instant).
    /// </summary>
    public class TownSlimeSystem : ModSystem
    {
        public const int Count = 6;
        public static bool[] Unlocked = new bool[Count];

        public override void ClearWorld() => Unlocked = new bool[Count];

        public override void SaveWorldData(TagCompound tag)
        {
            var list = new List<int>();
            for (int i = 0; i < Count; i++)
                if (Unlocked[i])
                    list.Add(i);
            if (list.Count > 0)
                tag["townSlimes"] = list;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            Unlocked = new bool[Count];
            foreach (int i in tag.GetList<int>("townSlimes"))
                if (i is >= 0 and < Count)
                    Unlocked[i] = true;
        }

        public override void NetSend(BinaryWriter writer)
        {
            for (int i = 0; i < Count; i++)
                writer.Write(Unlocked[i]);
        }

        public override void NetReceive(BinaryReader reader)
        {
            for (int i = 0; i < Count; i++)
                Unlocked[i] = reader.ReadBoolean();
        }

        /// <summary>Débloque le slime et le fait apparaître à cet endroit s'il n'existe pas encore (serveur / solo).</summary>
        public static void Unlock<T>(Vector2 at, NPC transform = null) where T : TownSlime
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int type = ModContent.NPCType<T>();
            Unlocked[((TownSlime)NPCLoader.GetNPC(type)).Index] = true;
            if (!NPC.AnyNPCs(type))
            {
                if (transform != null)
                    transform.Transform(type);
                else
                    NPC.NewNPC(new EntitySource_WorldEvent(), (int)at.X, (int)at.Y, type);
                for (int i = 0; i < 25; i++)
                    Dust.NewDust(at - new Vector2(16f), 32, 32, DustID.MagicMirror, 0f, -2f);
                SoundEngine.PlaySound(SoundID.Item4, at);
            }
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % 10 != 0)
                return;
            // Stiriatic Bar lancée sur un Stiriatic Walkie
            int bar = WikiRecipes.ResolveItem("Stiriatic Bar");
            if (bar <= 0)
                return;
            List<int> walkies = null;
            foreach (Item item in Main.ActiveItems)
            {
                if (item.type != bar)
                    continue;
                walkies ??= WikiNames.FindNPCs("Stiriatic Walkie");
                foreach (NPC npc in Main.ActiveNPCs)
                    if (walkies.Contains(npc.type) && npc.Hitbox.Intersects(item.Hitbox))
                    {
                        if (--item.stack <= 0)
                            item.TurnToAir();
                        NetMessage.SendData(MessageID.SyncItem, -1, -1, null, item.whoAmI);
                        Unlock<StiriaticSlime>(npc.Center, npc);
                        return;
                    }
            }
        }
    }

    public class TownSlimeGlobalNPC : GlobalNPC
    {
        private static bool IsBlightSlime(NPC npc)
            => npc.ModNPC is { Mod.Name: "CalamityMod" } m && (m.Name == "CrimulanBlightSlime" || m.Name == "EbonianBlightSlime");

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.type == ProjectileID.Shuriken && IsBlightSlime(npc))
                TownSlimeSystem.Unlock<NinjaSlime>(npc.Center, npc.life > 0 ? npc : null);
        }

        public override void OnKill(NPC npc)
        {
            if (npc.aiStyle == NPCAIStyleID.Slime && !npc.friendly && !npc.townNPC && Main.bloodMoon && CalamityWorld.revenge && Main.rand.NextBool(20))
                TownSlimeSystem.Unlock<Cataraslime>(npc.Center);
        }

        public override void PostAI(NPC npc)
        {
            if (NPCID.Sets.IsTownSlime[npc.type] && npc.type != ModContent.NPCType<ThreateningSlime>()
                && npc.HasBuff(ModContent.BuffType<global::CalamityFandom.Content.Buffs.Eradication>()))
                TownSlimeSystem.Unlock<ThreateningSlime>(npc.Center, npc);
        }
    }

    public class TownSlimeGlobalItem : GlobalItem
    {
        public override void RightClick(Item item, Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !DownedBossSystem.downedAquaticScourge || !player.Calamity().ZoneSulphur)
                return;
            if (ModContent.TryFind<ModItem>("CalamityMod", "SulphurousCrate", out var crate) && item.type == crate.Type)
                TownSlimeSystem.Unlock<ToxicSlime>(player.Center + new Vector2(player.direction * 48f, 0f));
        }
    }

    // ------------------------------------------------------------------ Strange Meteorite

    /// <summary>
    /// Wiki : Strange Meteorite.txt — tombe du ciel dans l'Astral Infection la nuit (jamais pendant un boss), inflige 9999
    /// dégâts aux ennemis qu'il touche en tombant ; cassé, il libère l'Astro Slime. Il flotte un peu au-dessus du sol.
    /// [choix] Une chance sur 20 000 par image et par joueur dans l'Astral Infection (une chute toutes les ~5-6 min de nuit),
    /// un seul à la fois dans le monde ; il tombe à 40-70 blocs du joueur. Ne donne aucun objet.
    /// </summary>
    public class StrangeMeteoriteFall : ModProjectile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/TownSlimes/StrangeMeteoriteFall";

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.damage = 9999;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 600;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Projectile.rotation += 0.1f;
            if (Main.rand.NextBool())
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, 0f, -2f, 100, default, 1.5f).noGravity = true;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DefenseEffectiveness *= 0f;
            modifiers.DisableCrit();
        }

        public override bool? CanHitNPC(NPC target) => target.friendly || target.townNPC ? false : null;

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Point p = Projectile.Bottom.ToTileCoordinates();
                for (int dy = -2; dy <= 2; dy++)
                    if (WorldGen.PlaceObject(p.X, p.Y + dy - 1, ModContent.TileType<StrangeMeteoriteTile>(), mute: true))
                    {
                        NetMessage.SendTileSquare(-1, p.X - 1, p.Y + dy - 2, 3, 3);
                        break;
                    }
            }
            SoundEngine.PlaySound(SoundID.Item89, Projectile.Center);
            for (int i = 0; i < 30; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, Main.rand.NextFloat(-4f, 4f), -3f, 100, default, 1.6f);
            return true;
        }
    }

    public class StrangeMeteoriteTile : ModTile
    {
        public override string Texture => "CalamityFandom/Content/NPCs/TownSlimes/StrangeMeteoriteTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            Main.tileSpelunker[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Origin = new Point16(0, 1);
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16 };
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(120, 90, 200), CreateMapEntryName());
            DustType = DustID.PurpleTorch;
            HitSound = SoundID.Tink;
            MinPick = 0;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.35f;
            g = 0.2f;
            b = 0.5f;
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j) => Array.Empty<Item>();

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
            => TownSlimeSystem.Unlock<AstroSlime>(new Vector2(i * 16 + 16, j * 16 + 16));
    }

    public class StrangeMeteoriteSystem : ModSystem
    {
        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || Main.dayTime || Main.CurrentFrameFlags.AnyActiveBossNPC)
                return;
            int proj = ModContent.ProjectileType<StrangeMeteoriteFall>();
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.dead || !player.Calamity().ZoneAstral || !Main.rand.NextBool(20000))
                    continue;
                if (Main.projectile.Any(p => p.active && p.type == proj) || AnyMeteoriteNear(player))
                    return;
                float x = player.Center.X + Main.rand.NextFloat(40f, 70f) * 16f * (Main.rand.NextBool() ? 1 : -1);
                float y = player.Center.Y - 900f;
                Projectile.NewProjectile(new EntitySource_WorldEvent(), new Vector2(x, y), new Vector2(Main.rand.NextFloat(-2f, 2f), 12f), proj, 9999, 0f);
                return;
            }
        }

        /// <summary>Un seul Strange Meteorite posé à la fois près du joueur (200 blocs).</summary>
        private static bool AnyMeteoriteNear(Player player)
        {
            int type = ModContent.TileType<StrangeMeteoriteTile>();
            Point c = player.Center.ToTileCoordinates();
            for (int x = Math.Max(0, c.X - 200); x < Math.Min(Main.maxTilesX, c.X + 200); x++)
                for (int y = Math.Max(0, c.Y - 150); y < Math.Min(Main.maxTilesY, c.Y + 150); y++)
                    if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == type)
                        return true;
            return false;
        }
    }
}
