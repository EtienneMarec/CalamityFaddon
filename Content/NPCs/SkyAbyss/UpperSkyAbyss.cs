using System;
using CalamityFandom.Content.Biomes;
using CalamityMod;
using CalamityMod.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Dv = CalamityFandom.Content.NPCs.Inventors.InventorBase;
using EvercoldBuff = CalamityFandom.Content.Buffs.Evercold;

// Couche haute du Sky Abyss (03/12) : Skyline Shark, Hyperfish (Wyrm Alert), Baby Skyline Shark.
// Choix : docs/decisions.md, « Ennemis du Sky Abyss : couche haute ».

namespace CalamityFandom.Content.NPCs.SkyAbyss
{
    /// <summary>
    /// Wiki : Skyline Shark.txt — requin de la couche haute qui cherche à gagner la couche basse ; attaque d'abord les petits
    /// poissons, puis le joueur : 3 ruées, Evercold 10 s. Les ennemis de la couche basse l'attaquent. Hors de l'eau, il
    /// continue de chasser en volant (sans ailes). Revengeance : attrape avec ses mains (200). S'il voit un Baby Skyline
    /// Shark, il enchaîne les ruées sur tout le monde autour. 22 000 → 30 000 PV, défense 120, insensible aux débuffs.
    /// </summary>
    public class SkylineShark : SkyAbyssFish
    {
        private ref float State => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float Dashes => ref NPC.ai[2];
        private int grabbed = -1;
        private int grabTime;
        private int enraged;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            SharkNPCs.Add(Type);
            CrystalfishPrey.Add(Type);
        }

        public override void SetDefaults()
        {
            BaseDefaults(90, 40);
            NPC.lifeMax = 22000;
            NPC.damage = 220;
            NPC.defense = 120;
            NPC.value = Item.buyPrice(silver: 20);
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            SpawnModBiomes = new[] { ModContent.GetInstance<SkyAbyssUpperBiome>().Type };
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(22000, 26000, 30000, 30000) * balance);
            NPC.damage = Dv.Dv(220, 330, 440, 440);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Water && spawnInfo.Player.InModBiome<SkyAbyssUpperBiome>() ? 0.08f : 0f;

        // Continue de chasser hors de l'eau, sans tomber
        protected override bool OutOfWater() => false;

        private static bool SmallFish(NPC n) => n.ModNPC is SkyAbyssFish && n.type != ModContent.NPCType<SkylineShark>()
            && n.type != ModContent.NPCType<IlluminalCrystalfishGhost>() && !n.dontTakeDamage;

        private Entity FindTarget(out bool baby)
        {
            baby = false;
            Entity best = null;
            float bestD = 640f;
            foreach (NPC n in Main.ActiveNPCs)
                if (BabyNPCs.Contains(n.type) && n.Distance(NPC.Center) < bestD)
                {
                    best = n;
                    bestD = n.Distance(NPC.Center);
                    baby = true;
                }
            if (best != null)
                return best;
            foreach (NPC n in Main.ActiveNPCs)
                if (SmallFish(n) && n.Distance(NPC.Center) < bestD)
                {
                    best = n;
                    bestD = n.Distance(NPC.Center);
                }
            if (best != null)
                return best;
            Player p = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
            return p.active && !p.dead && p.Distance(NPC.Center) < 960f ? p : null;
        }

        protected override void FishAI()
        {
            if (grabbed >= 0 && Grab())
                return;
            Entity target = FindTarget(out bool baby);
            // Un bébé en vue : enragé, ruées sur les joueurs autour
            if (baby)
                enraged = 600;
            if (enraged > 0)
            {
                enraged--;
                Player p = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
                if (p.active && !p.dead && p.Distance(NPC.Center) < 960f)
                    target = p;
            }
            if (target == null)
            {
                // Descend vers la couche basse
                if (SkyAbyssSystem.Generated)
                    SwimTo(new Vector2(NPC.Center.X + NPC.direction * 200f, (SkyAbyssSystem.Middle + 20) * 16f), 4f, 30f);
                else
                    Wander(3f);
                return;
            }
            Timer++;
            int windup = enraged > 0 ? 12 : 30;
            switch (State)
            {
                case 0: // approche
                    SwimTo(target.Center, 6f, 20f);
                    if (Timer > 60 && NPC.Distance(target.Center) < 500f)
                    {
                        State = 1;
                        Timer = 0;
                        Dashes = 0;
                    }
                    break;
                case 1: // élan
                    NPC.velocity *= 0.9f;
                    NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
                    if (Timer >= windup)
                    {
                        State = 2;
                        Timer = 0;
                        NPC.velocity = NPC.SafeDirectionTo(target.Center) * (enraged > 0 ? 20f : 16f);
                        SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.5f, Volume = 0.6f }, NPC.Center);
                        NPC.netUpdate = true;
                    }
                    break;
                case 2: // ruée
                    if (target is NPC victim)
                        HitNPC(victim, NPC.damage);
                    if (Timer >= 25)
                    {
                        Timer = 0;
                        if (++Dashes >= 3 && enraged <= 0)
                            State = 0;
                        else
                            State = 1;
                    }
                    break;
            }
        }

        /// <summary>Revengeance : tient le joueur 1 s puis le relâche (200 dégâts).</summary>
        private bool Grab()
        {
            Player p = Main.player[grabbed];
            if (!p.active || p.dead || --grabTime <= 0)
            {
                if (p.active && !p.dead && p.whoAmI == Main.myPlayer)
                    p.Hurt(PlayerDeathReason.ByNPC(NPC.whoAmI), Dv.Dv(200, 200, 200, 200), NPC.spriteDirection, knockback: 8f);
                grabbed = -1;
                return false;
            }
            NPC.velocity *= 0.9f;
            if (p.whoAmI == Main.myPlayer)
            {
                p.Center = NPC.Center + new Vector2(NPC.spriteDirection * 50f, 0f);
                p.velocity = Vector2.Zero;
            }
            return true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<EvercoldBuff>(), 600);
            if (CalamityWorld.revenge && State == 2 && grabbed < 0)
            {
                grabbed = target.whoAmI;
                grabTime = 60;
            }
        }
    }

    /// <summary>
    /// Wiki : Hyperfish.txt — aide de l'Esserwyrm dans la couche haute : Wyrm Alert à moins de 10 cases (l'Esserwyrm vient
    /// trois fois plus souvent, jusqu'à la mort des Hyperfish voisins) ; se bat contre tous les ennemis sauf l'Esserwyrm,
    /// chasse rarement le joueur. Hors de l'eau, des ailes lui poussent et il fuit le Sky Abyss sans attaquer. 10 000 /
    /// 12 000 / 14 000 PV, contact 200 / 240 / 280, défense 12.
    /// </summary>
    public class Hyperfish : SkyAbyssFish
    {
        private bool Winged => NPC.ai[3] == 1f;
        private int aggro;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<EvercoldBuff>()] = true;
            CrystalfishPrey.Add(Type);
        }

        public override void SetDefaults()
        {
            BaseDefaults(84, 36);
            NPC.lifeMax = 10000;
            NPC.damage = 200;
            NPC.defense = 12;
            SpawnModBiomes = new[] { ModContent.GetInstance<SkyAbyssUpperBiome>().Type };
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(Dv.Dv(10000, 12000, 14000, 14000) * balance);
            NPC.damage = Dv.Dv(200, 240, 280, 280);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => spawnInfo.Water && spawnInfo.Player.InModBiome<SkyAbyssUpperBiome>() ? 0.12f : 0f;

        protected override Texture2D DrawTexture => Winged ? ModContent.Request<Texture2D>(Texture + "_Winged").Value : base.DrawTexture;

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitByItem(player, item, hit, damageDone);
            aggro = 300;
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitByProjectile(projectile, hit, damageDone);
            if (projectile.friendly)
                aggro = 300;
        }

        // Hors de l'eau : des ailes, et il s'éloigne du Sky Abyss
        protected override bool OutOfWater()
        {
            if (!Winged)
            {
                NPC.ai[3] = 1f;
                NPC.netUpdate = true;
            }
            float away = SkyAbyssSystem.Generated ? Math.Sign(NPC.Center.X / 16f - SkyAbyssSystem.Area.Center.X) : NPC.direction;
            if (away == 0)
                away = 1;
            NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(away * 9f, -1.5f), 0.05f);
            NPC.spriteDirection = (int)away;
            NPC.rotation = NPC.velocity.X * 0.02f;
            if (SkyAbyssSystem.Generated && Math.Abs(NPC.Center.X / 16f - SkyAbyssSystem.Area.Center.X) > SkyAbyssSystem.Area.Width + 200)
                NPC.active = false;
            return true;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => !Winged;

        public override bool CanHitNPC(NPC target) => !Winged;

        protected override void FishAI()
        {
            if (Winged)
            {
                NPC.ai[3] = 0f;
                NPC.netUpdate = true;
            }
            // Wyrm Alert à moins de 10 cases
            foreach (Player p in Main.ActivePlayers)
                if (!p.dead && p.Distance(NPC.Center) < 160f)
                    p.AddBuff(ModContent.BuffType<WyrmAlert>(), 120);
            if (aggro > 0)
                aggro--;
            // [choix] « rarely chases the player » : seulement après un coup (5 s), ou 1 chance sur 1 200 par image
            else if (Main.rand.NextBool(1200))
                aggro = 300;
            Entity target = null;
            float best = 400f;
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type != Type && !n.friendly && !n.townNPC && !n.CountsAsACritter && !n.dontTakeDamage && n.lifeMax > 5
                    && !EsserwyrmTypes.Contains(n.type) && n.Distance(NPC.Center) < best)
                {
                    target = n;
                    best = n.Distance(NPC.Center);
                }
            if (target == null && aggro > 0)
            {
                Player p = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
                if (p.active && !p.dead && p.Distance(NPC.Center) < 800f)
                    target = p;
            }
            if (target == null)
            {
                Wander(2.5f);
                return;
            }
            SwimTo(target.Center, 9f, 18f);
            if (target is NPC victim)
                HitNPC(victim, NPC.damage);
        }

        /// <summary>Types de l'Esserwyrm (lot de l'Esserwyrm), que l'Hyperfish n'attaque pas.</summary>
        public static readonly System.Collections.Generic.HashSet<int> EsserwyrmTypes = new();
    }

    /// <summary>
    /// « a giant Aquatic creature is informed of your presence » (infobox de l'Hyperfish) : l'Esserwyrm vient trois fois plus
    /// souvent ; dure tant qu'un Hyperfish vit à moins de 60 cases.
    /// </summary>
    public class WyrmAlert : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            int fish = ModContent.NPCType<Hyperfish>();
            foreach (NPC n in Main.ActiveNPCs)
                if (n.type == fish && n.Distance(player.Center) < 960f)
                {
                    player.buffTime[buffIndex] = Math.Max(player.buffTime[buffIndex], 30);
                    return;
                }
        }
    }

    /// <summary>
    /// Wiki : Baby Skyline Shark.txt — pêché dans la couche haute du Sky Abyss ; lâché dans le Sky Abyss, il devient une
    /// bestiole que tous les ennemis qui attaquent les Skyline Sharks visent en premier (utile contre les Stratosouls en
    /// Death) ; un Skyline Shark qui le voit enchaîne les ruées sur les joueurs autour.
    /// </summary>
    public class BabySkylineShark : ModItem
    {
        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 5;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 44;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = Item.useAnimation = 20;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.consumable = true;
            Item.maxStack = 1;
            Item.makeNPC = ModContent.NPCType<BabySkylineSharkCritter>();
            Item.rare = ItemRarityID.White;
            Item.value = Item.sellPrice(silver: 20);
        }

        // « It can be tossed inside Sky Abyss »
        public override bool CanUseItem(Player player) => SkyAbyssSystem.Layer(Main.MouseWorld.ToTileCoordinates()) > 0;
    }

    public class BabySkylineSharkCritter : SkyAbyssFish
    {
        public override string Texture => "CalamityFandom/Content/NPCs/SkyAbyss/BabySkylineSharkCritter";

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.npcCatchable[Type] = true;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;
            BabyNPCs.Add(Type);
        }

        public override void SetDefaults()
        {
            BaseDefaults(46, 22);
            NPC.lifeMax = 40;
            NPC.damage = 0;
            NPC.defense = 4;
            NPC.knockBackResist = 1f;
            NPC.value = 0;
            NPC.catchItem = ModContent.ItemType<BabySkylineShark>();
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            SpawnModBiomes = new[] { ModContent.GetInstance<SkyAbyssUpperBiome>().Type };
        }

        protected override void FishAI() => Wander(2f);
    }

    /// <summary>[choix] Pêche : 6 % des prises peu communes ou communes dans la couche haute (pas de Noxus pour l'instant).</summary>
    public class BabySkylineSharkCatch : ModPlayer
    {
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (attempt.inLava || attempt.inHoney || attempt.crate || npcSpawn > 0 || itemDrop == attempt.questFish
                || !(attempt.uncommon || attempt.common) || !Player.InModBiome<SkyAbyssUpperBiome>() || Main.rand.NextFloat() >= 0.06f)
                return;
            itemDrop = ModContent.ItemType<BabySkylineShark>();
        }
    }
}
