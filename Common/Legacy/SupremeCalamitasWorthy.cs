using System;
using System.Linq;
using System.Reflection;
using CalamityFandom.Common.Config;
using CalamityFandom.Common.Debug;
using CalamityFandom.Common.WikiData;
using CalamityMod;
using CalamityMod.Events;
using CalamityMod.NPCs;
using CalamityMod.NPCs.SupremeCalamitas;
using CalamityMod.Projectiles.Boss;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace CalamityFandom.Common.Legacy
{
    /// <summary>
    /// Supreme Calamitas in a For the Worthy world, Full Fandom only (section "On the For the worthy seed" of her page): smaller
    /// arena and forcefield, faster projectiles, and a last bullet hell at 6% life. During that attack Calamity's AI is kept in
    /// its "casting" state, which handles the arena and the invincibility but attacks nobody; the attacks come from here.
    /// </summary>
    public class SupremeCalamitasWorthy : GlobalNPC
    {
        // Steps of the attack, in ticks: 22 rings every 0.5 s, 9 rings every second, then the final attack of the page
        internal const int FirstRings = 60, SlowRings = FirstRings + 22 * 30, Final = SlowRings + 9 * 60;
        internal const int Sepulcher = Final + 300, Blasts = Sepulcher + 300, Brothers = Blasts + 300, OwnAttacks = Brothers + 300;
        internal const int FastMonsters = OwnAttacks + 600, Seekers = FastMonsters + 300, Skulls = Seekers + 300, End = Skulls + 900;
        private const float Threshold = 0.06f;

        // Inner area of the arena on the page: 91 x 88 blocks (Calamity: 125 blocks a side, or 156 below Death)
        private static readonly Vector2 arenaHalf = new(728f, 704f);
        private static bool arenaPatched;

        /// <summary>0: not started; End: over.</summary>
        private int timer;

        public override bool InstancePerEntity => true;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && entity.ModNPC is SupremeCalamitas;

        internal static bool Worthy => FandomMode.IsFull && Main.getGoodWorld;

        /// <summary>Time of the attack in progress, or -1.</summary>
        internal static int Current()
        {
            if (!Worthy || !Main.npc.IndexInRange(CalamityGlobalNPC.SCal))
                return -1;
            NPC calamitas = Main.npc[CalamityGlobalNPC.SCal];
            return calamitas.active && calamitas.TryGetGlobalNPC(out SupremeCalamitasWorthy attack) && attack.Running ? attack.timer : -1;
        }

        private bool Running => timer > 0 && timer < End;

        public override void Load()
        {
            // Local function of AI: in the class or in one of its closures, as the compiler likes
            const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
            MethodInfo arena = typeof(SupremeCalamitas).GetNestedTypes(all).Append(typeof(SupremeCalamitas))
                .SelectMany(t => t.GetMethods(all)).FirstOrDefault(m => m.Name.Contains("g__GetArenaSize"));
            if (arena != null)
                MonoModHooks.Modify(arena, il =>
                {
                    ILCursor cursor = new(il);
                    while (cursor.TryGotoNext(MoveType.Before, i => i.MatchRet()))
                    {
                        cursor.EmitDelegate<Func<Vector4, Vector4>>(ArenaSize);
                        cursor.Index++;
                        arenaPatched = true;
                    }
                });
        }

        public override void SetStaticDefaults() => SelfTest.ExtraChecks.Add(test =>
        {
            test.Expect(arenaPatched, "Supreme Calamitas (For the Worthy) : taille de l'arène");
            test.Expect(End == 4560 && typeof(SupremeCalamitas).GetMethod("DespawnProjectiles", BindingFlags.NonPublic | BindingFlags.Static) != null,
                "Supreme Calamitas (For the Worthy) : déroulé de l'attaque de 6 %");
            bool worthy = Main.getGoodWorld;
            Main.getGoodWorld = true;
            NPC calamitas = new();
            calamitas.SetDefaults(ModContent.NPCType<SupremeCalamitas>());
            test.Expect(calamitas.TryGetGlobalNPC(out SupremeCalamitasWorthy _), "Supreme Calamitas (For the Worthy) : suivie");
            test.Expect(ArenaSize(new Vector4(Usual)).X == (FandomMode.IsFull ? arenaHalf.X : Usual), "Supreme Calamitas (For the Worthy) : arène de 91 x 88 blocs (Full Fandom)");
            Main.getGoodWorld = worthy;
        });

        /// <summary>Half size of Calamity's arena.</summary>
        private static float Usual => CalamityMod.World.CalamityWorld.death || BossRushEvent.BossRushActive ? 1000f : 1250f;

        /// <summary>Same proportions as Calamity during each phase; her last stand (400 and 500 px) is left alone.</summary>
        private static Vector4 ArenaSize(Vector4 size)
        {
            if (!Worthy || size.Y == 500f)
                return size;
            return size * new Vector4(arenaHalf.X, arenaHalf.Y, arenaHalf.X, arenaHalf.Y) / Usual;
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, System.IO.BinaryWriter binaryWriter) => binaryWriter.Write(timer);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, System.IO.BinaryReader binaryReader) => timer = binaryReader.ReadInt32();

        public override bool PreAI(NPC npc)
        {
            SupremeCalamitas calamitas = (SupremeCalamitas)npc.ModNPC;
            if (!Worthy || calamitas.permafrost || BossRushEvent.BossRushActive)
                return true;

            if (timer == 0 && Main.netMode != NetmodeID.MultiplayerClient && npc.life <= npc.lifeMax * Threshold && calamitas.IsAtSep2 && calamitas.startFifthAttack
                && calamitas.hasSummonedSepulcher2 && calamitas.attackCastDelay <= 0 && !calamitas.gettingTired5 && !NPC.AnyNPCs(ModContent.NPCType<SepulcherHead>()))
            {
                timer = 1;
                npc.netUpdate = true;
                if (WikiBossQuotes.ByType.TryGetValue(npc.type, out WikiBossQuotes.BossLines boss))
                    WikiBossQuotes.Say(boss, boss.Lines.Where(l => l.On == (DownedBossSystem.downedCalamitas ? "finalAgain" : "final")));
            }
            if (Running)
            {
                // A big hit may have taken her lower: she is vulnerable again at 6% after the attack
                npc.life = Math.Max(npc.life, (int)(npc.lifeMax * Threshold));
                calamitas.attackCastDelay = 2;
            }
            return true;
        }

        public override void PostAI(NPC npc)
        {
            SupremeCalamitas calamitas = (SupremeCalamitas)npc.ModNPC;
            if (!Worthy || calamitas.permafrost)
                return;

            // Forcefield 30% smaller, back to its size during a dash
            if (npc.ai[1] == 2f)
                calamitas.forcefieldScale = MathHelper.Lerp(calamitas.forcefieldScale, 1f, 0.16f);
            else
                calamitas.forcefieldScale = Math.Min(calamitas.forcefieldScale, 0.7f);

            if (!Running)
                return;
            Player player = Main.player[npc.target];
            if (!player.active || player.dead)
                return; // Calamity makes her leave

            Vector2 center = calamitas.ArenaBox == null ? calamitas.initialRitualPosition : (calamitas.ArenaBox.TopLeft + calamitas.ArenaBox.BottomRight) * 0.5f;
            Vector2 goal = timer < OwnAttacks ? center : player.Center - Vector2.UnitY * 380f;
            npc.velocity = Vector2.Lerp(npc.velocity, (goal - npc.Center) * 0.06f, 0.2f);
            if (npc.velocity.Length() > 14f)
                npc.velocity = Vector2.Normalize(npc.velocity) * 14f;

            if (Main.netMode != NetmodeID.MultiplayerClient)
                Attack(npc, player, center);
            timer++;
            if (timer >= End)
                Finish(npc);
        }

        private void Attack(NPC npc, Player player, Vector2 center)
        {
            bool Every(int from, int ticks) => timer >= from && (timer - from) % ticks == 0;

            if (timer < SlowRings ? Every(FirstRings, 30) : timer < Final && Every(SlowRings, 60))
            {
                float start = Main.rand.NextFloat(MathHelper.TwoPi);
                for (int i = 0; i < 12; i++)
                    Shoot<BrimstoneBarrage>(npc, npc.Center, (start + i * MathHelper.TwoPi / 12f).ToRotationVector2() * 4f, SupremeCalamitas.DartDamage, 0f, 6f);
                SoundEngine.PlaySound(SupremeCalamitas.BrimstoneShotSound, npc.Center);
            }
            if (timer == SlowRings && !Main.projectile.Any(p => p.active && p.ModProjectile is BrimstoneMonster))
                Projectile.NewProjectile(npc.GetSource_FromAI(), center, Vector2.Zero, ModContent.ProjectileType<BrimstoneMonster>(), 100, 0f, Main.myPlayer);

            // Same rhythm as the fifth bullet hell of Calamity
            if (Every(Final, 14))
            {
                Shoot<BrimstoneHellblast2>(npc, player.Center + new Vector2(Main.rand.Next(-1000, 1001), -1000f), Vector2.UnitY * 3f, SupremeCalamitas.HellblastDamage);
                Shoot<BrimstoneHellblast2>(npc, player.Center + new Vector2(1000f, Main.rand.Next(-1000, 1001)), Vector2.UnitX * -3f, SupremeCalamitas.HellblastDamage);
                Shoot<BrimstoneHellblast2>(npc, player.Center + new Vector2(-1000f, Main.rand.Next(-1000, 1001)), Vector2.UnitX * 3f, SupremeCalamitas.HellblastDamage);
            }
            if (timer == Sepulcher)
            {
                // Sepulcher dies without a heart: one that nobody sees nor hits keeps it alive
                Spawn<BrimstoneHeart>(npc, center);
                Spawn<SepulcherHead>(npc, center + Vector2.UnitY * arenaHalf.Y);
            }
            if (Every(Blasts, 240))
                Shoot<SCalBrimstoneFireblast>(npc, player.Center + new Vector2(Main.rand.Next(-1000, 1001), -1000f), Vector2.UnitY * 5f, SupremeCalamitas.FireblastDamage);
            if (Every(Blasts, 360))
                Shoot<SCalBrimstoneGigablast>(npc, player.Center + new Vector2(Main.rand.Next(-1000, 1001), -1000f), Vector2.UnitY * 10f, SupremeCalamitas.GigablastDamage);
            if (timer == Brothers)
            {
                Spawn<SupremeCatastrophe>(npc, center - Vector2.UnitX * 500f, -1f);
                Spawn<SupremeCataclysm>(npc, center + Vector2.UnitX * 500f, 1f);
            }
            if (Every(OwnAttacks, 80))
            {
                Vector2 aim = npc.DirectionTo(player.Center) * 10f;
                Shoot<BrimstoneHellblast>(npc, npc.Center + aim * 4f, aim, SupremeCalamitas.HellblastDamage);
                SoundEngine.PlaySound(SupremeCalamitas.BrimstoneShotSound, npc.Center);
            }
            if (timer == Seekers)
                for (int i = 0; i < 10; i++)
                {
                    int index = Spawn<SoulSeekerSupreme>(npc, npc.Center + (i * MathHelper.TwoPi / 10f).ToRotationVector2() * 225f, i * 36f);
                    if (Main.npc.IndexInRange(index))
                        Main.npc[index].ai[3] = i * 36f;
                }
            if (Every(Skulls, 30))
            {
                int offset = Main.rand.Next(-500, 501);
                Shoot<BrimstoneWave>(npc, player.Center + new Vector2(1000f, offset), Vector2.UnitX * -5f, SupremeCalamitas.SkullDamage);
                Shoot<BrimstoneWave>(npc, player.Center + new Vector2(-1000f, -offset), Vector2.UnitX * 5f, SupremeCalamitas.SkullDamage);
            }
        }

        private static void Shoot<T>(NPC npc, Vector2 position, Vector2 velocity, int damage, float ai1 = 2f, float ai2 = 0f) where T : ModProjectile =>
            Projectile.NewProjectile(npc.GetSource_FromAI(), position, velocity, ModContent.ProjectileType<T>(), damage, 0f, Main.myPlayer, 0f, ai1, ai2);

        private static int Spawn<T>(NPC npc, Vector2 position, float ai0 = 0f) where T : ModNPC =>
            NPC.NewNPC(npc.GetSource_FromAI(), (int)position.X, (int)position.Y, ModContent.NPCType<T>(), npc.whoAmI, ai0);

        private static void Finish(NPC npc)
        {
            SoundEngine.PlaySound(SupremeCalamitas.BulletHellEndSound, npc.Center);
            foreach (NPC minion in Main.ActiveNPCs)
                if (SupremeCalamitasMinions.IsMinion(minion))
                {
                    for (int i = 0; i < 10; i++)
                        Dust.NewDust(minion.position, minion.width, minion.height, (int)CalamityMod.Dusts.CalamityDusts.Brimstone, 0f, 0f, 100, default, 2f);
                    minion.active = false;
                }
            typeof(SupremeCalamitas).GetMethod("DespawnProjectiles", BindingFlags.NonPublic | BindingFlags.Static)?.Invoke(null, new object[] { true });
            npc.velocity = Vector2.Zero;
            npc.netUpdate = true;
        }
    }

    /// <summary>The minions of the last attack: nothing hurts them and the brothers live at half speed.</summary>
    public class SupremeCalamitasMinions : GlobalNPC
    {
        internal static bool IsMinion(NPC npc) => npc.ModNPC is SepulcherHead or SepulcherBody or SepulcherBodyEnergyBall or SepulcherArm or SepulcherTail
            or BrimstoneHeart or SupremeCataclysm or SupremeCatastrophe or SoulSeekerSupreme;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && IsMinion(entity);

        private static bool Brother(NPC npc) => npc.ModNPC is SupremeCataclysm or SupremeCatastrophe;

        public override bool PreAI(NPC npc)
        {
            int time = SupremeCalamitasWorthy.Current();
            return time < 0 || !Brother(npc) || time % 2 == 0;
        }

        public override void PostAI(NPC npc)
        {
            if (SupremeCalamitasWorthy.Current() < 0)
                return;
            npc.dontTakeDamage = true;
            if (Brother(npc))
                npc.position -= npc.velocity * 0.5f;
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) =>
            npc.ModNPC is not BrimstoneHeart || SupremeCalamitasWorthy.Current() < 0;

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) =>
            npc.ModNPC is not BrimstoneHeart || SupremeCalamitasWorthy.Current() < 0;
    }

    /// <summary>Projectiles of Supreme Calamitas and of her minions 50% faster; pace of the Brimstone Monster during the last attack.</summary>
    public class SupremeCalamitasProjectiles : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (!SupremeCalamitasWorthy.Worthy || !projectile.hostile || source is not EntitySource_Parent { Entity: NPC npc }
                || !(npc.ModNPC is SupremeCalamitas || SupremeCalamitasMinions.IsMinion(npc)))
                return;
            projectile.velocity *= 1.5f;
            if (projectile.ModProjectile is BrimstoneBarrage)
                projectile.ai[2] *= 1.5f; // the speed it accelerates to
        }

        public override void PostAI(Projectile projectile)
        {
            if (projectile.ModProjectile is not BrimstoneMonster)
                return;
            int time = SupremeCalamitasWorthy.Current();
            if (time >= SupremeCalamitasWorthy.SlowRings && time < SupremeCalamitasWorthy.Final)
                projectile.position += projectile.velocity;
            else if (time >= SupremeCalamitasWorthy.Final && time < SupremeCalamitasWorthy.FastMonsters)
                projectile.position -= projectile.velocity * 0.5f;
        }
    }
}
