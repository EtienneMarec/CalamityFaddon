using System;
using System.Linq;
using CalamityMod;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Entry = CalamityFandom.Common.Taming.TamingSystem.Entry;
using Fight = CalamityFandom.Common.Taming.TamingSystem.Fight;

namespace CalamityFandom.Common.Taming
{
    /// <summary>
    /// Méthodes de la page Taming vérifiées à chaque tick (serveur ou solo). Les méthodes vues par un client (nourriture,
    /// livres, ruées, chat, dégâts reçus) sont dans <see cref="TamingPlayer"/> et <see cref="TamingGlobalTile"/>.
    /// </summary>
    public static class TamingMethods
    {
        /// <summary>Projectile tiré par l'objet (repli sur les ID connus si l'échantillon n'en a pas).</summary>
        public static int Shoot(int item)
        {
            int shoot = ContentSamples.ItemsByType[item].shoot;
            if (shoot > ProjectileID.None)
                return shoot;
            return item switch
            {
                ItemID.SlimeGun => ProjectileID.SlimeGun,
                ItemID.GelBalloon => ProjectileID.GelBalloon,
                ItemID.GreenSolution => ProjectileID.PureSpray,
                _ => ProjectileID.None,
            };
        }

        /// <summary>Golem : délai minimal entre deux coups comptés pour un même ballon (une demi-seconde).</summary>
        public const int BeachBallCooldown = 30;

        /// <summary>Queen Slime : nombre de ballons qui la font passer en phase 2 (page Taming).</summary>
        public const int QueenSlimePhase2 = 50;

        /// <summary>[choix] Durée minimale du Slimed posé par un jet de Slime Gun sur King Slime (3 s).</summary>
        public const int SlimedTicks = 3 * 60;

        public static readonly int[] Boulders =
            { ProjectileID.Boulder, ProjectileID.BouncyBoulder, ProjectileID.LifeCrystalBoulder, ProjectileID.MoonBoulder, ProjectileID.MiniBoulder };

        /// <summary>Projectiles d'une méthode qui ne doivent pas blesser ce boss (sinon la tentative échoue).</summary>
        public static bool IsMethodProjectile(int projType, int npcType)
        {
            var e = TamingSystem.EntryOf(npcType);
            return e?.Key switch
            {
                "King Slime" => projType == Shoot(ItemID.SlimeGun),
                "Queen Slime" => projType == Shoot(ItemID.GelBalloon),
                "The Plaguebringer Goliath" => projType == Shoot(ItemID.GreenSolution),
                "Astrum Deus" => projType == ProjectileID.FallingStar,
                "Ceaseless Void" => Boulders.Contains(projType),
                _ => false,
            };
        }

        /// <summary>Tours autour du boss (Eye of Cthulhu, Polyphemalus) : f.Progress = tours complets dans le même sens.</summary>
        private static void Laps(Entry e, Fight f, NPC npc, Player p)
        {
            // [validé 31/10] Seul le mouvement du joueur compte : angle de son ancienne et de sa nouvelle position,
            // vues depuis la même position de l'œil (ses charges ne font ni tourner ni annuler le compteur).
            // f.B : angle cumulé (signé), f.C : plus grand |f.B| atteint dans ce sens.
            Vector2 oldCenter = p.oldPosition + p.Size / 2f;
            float turned = MathHelper.WrapAngle((p.Center - npc.Center).ToRotation() - (oldCenter - npc.Center).ToRotation());
            f.B += turned;
            f.C = Math.Max(f.C, Math.Abs(f.B));
            // [validé 31/10] Changement de sens : un tour entier en arrière remet le compteur à zéro (un quart de tour
            // laissait les esquives des charges de l'œil effacer les tours)
            if (Math.Abs(f.B) < f.C - MathHelper.TwoPi)
            {
                bool hadProgress = f.Progress > 0f || f.C > MathHelper.Pi;
                f.B = f.C = 0f;
                f.Progress = 0f;
                f.ShownQuarter = 0;
                if (hadProgress)
                    CombatText.NewText(npc.Hitbox, Color.OrangeRed, $"↺ 0/{(int)e.Goal}", true);
                return;
            }
            float circles = (float)Math.Floor(Math.Abs(f.B) / MathHelper.TwoPi);
            if (circles > f.Progress)
                CombatText.NewText(npc.Hitbox, Color.HotPink, $"{(int)circles}/{(int)e.Goal}");
            f.Progress = circles;
        }

        public static void Tick(Entry e, Fight f, NPC npc)
        {
            Player p = TamingSystem.Nearest(npc);
            switch (e.Key)
            {
                // « Spray King Slime with the Slime Gun for a combined total of 5 minutes » : [validé 31/10] temps passé
                // Slimed, quand ce Slimed vient du Slime Gun (f.Flag). Chaque jet qui le touche applique au moins
                // SlimedTicks de Slimed (le jeu garde la durée la plus longue).
                case "King Slime":
                    if (Touching(npc, Shoot(ItemID.SlimeGun), countOnce: false, kill: false) > 0)
                    {
                        npc.AddBuff(BuffID.Slimed, SlimedTicks);
                        f.Flag = true;
                    }
                    if (!npc.HasBuff(BuffID.Slimed))
                        f.Flag = false;
                    else if (f.Flag)
                        f.Progress++;
                    break;
                // [validé 31/10] Calamity++ (objectif 3) : un mini-jeu de l'Old Man toutes les 30 s de combat, chez le joueur qui
                // a gagné le bras de fer (sinon le plus proche) : 1 bonneteau, 2 Simon (0 bras de fer, si Skeletron est venu
                // autrement). f.Flag : jeu ouvert ; f.A : temps de combat depuis le dernier.
                case OldManWrestle.Key:
                    // Pas de nouveau jeu pendant le calme final
                    if (e.Goal <= 1 || f.Progress >= e.Goal)
                        break;
                    if (f.Flag)
                    {
                        // Sécurité : réponse jamais reçue (déconnexion) au bout de 2 min
                        if (++f.A > 120 * 60)
                            f.Flag = false;
                        break;
                    }
                    if (++f.A < TamingSystem.SkeletronFightGap * 60)
                        break;
                    Player gamer = f.Ints[0] >= 0 && Main.player[f.Ints[0]].active && !Main.player[f.Ints[0]].dead ? Main.player[f.Ints[0]] : p;
                    if (gamer == null)
                        break;
                    f.Flag = true;
                    f.A = 0f;
                    TamingSystem.OpenOldManGame(gamer.whoAmI, (int)f.Progress % 3);
                    break;
                // « Lead ... to the Ocean » : [validé 31/10] la vraie mer, pas la Sulphurous Sea (l'Aquatic Scourge y apparaît :
                // il faut le ramener de l'autre côté du monde)
                case "Desert Scourge":
                case "Aquatic Scourge":
                    if (p != null && p.ZoneBeach && !p.Calamity().ZoneSulphur)
                        f.Progress++;
                    break;
                case "Cryogen":
                    if (p != null && p.Calamity().ZoneCalamity)
                        f.Progress++;
                    break;
                // « Lead Pyrogen into the Surface Snow biome » : la neige en surface seulement (pas la toundra souterraine)
                // [choix] Acidsighter : l'Océan propre « soigne » l'œil (pas sur la page Taming : proposition à valider)
                case "Grand Thunder Cnidrion":
                case "Acidsighter":
                    if (p != null && p.ZoneBeach && !p.Calamity().ZoneSulphur)
                        f.Progress++;
                    break;
                // « Lead the Wall of Bronze to the opposite side of the world » : [choix] il arrive à 100 blocs du bord opposé
                case "The Wall of Bronze":
                    if (npc.ai[0] != 0f && (npc.ai[0] > 0f ? npc.Center.X > Main.maxTilesX * 16f - 1600f : npc.Center.X < 1600f))
                        f.Progress = e.Goal;
                    break;
                case "Pyrogen":
                    if (p != null && p.ZoneSnow && p.ZoneOverworldHeight)
                        f.Progress++;
                    break;
                // [choix, à valider] Ionogen : le mener dans le Désert (surface ou souterrain)
                // [choix, à valider] Oxygen : le mener dans la forêt en surface
                case Content.NPCs.Oxygen.Oxygen.TamingKey:
                    if (p != null && p.ZoneForest && p.ZoneOverworldHeight)
                        f.Progress++;
                    break;
                // [choix, à valider] Scramodogen : le mener dans la Jungle en surface
                case Content.NPCs.Scramodogen.Scramodogen.TamingKey:
                    if (p != null && p.ZoneJungle && p.ZoneOverworldHeight)
                        f.Progress++;
                    break;
                // [choix, à valider] Supreme Cryogen : le mener dans l'Underworld
                case Content.NPCs.SupremeCryogen.SupremeCryogen.TamingKey:
                    if (p != null && p.ZoneUnderworldHeight)
                        f.Progress++;
                    break;
                // [choix, à valider] Pathogen : le joueur reste à moins de 15 blocs de la Nurse
                case Content.NPCs.Pathogen.Pathogen.TamingKey:
                    if (p != null && Main.npc.Any(n => n.active && n.type == NPCID.Nurse && n.Distance(p.Center) < 15 * 16f))
                        f.Progress++;
                    break;
                // [choix, à valider] Carcinogen : le joueur dans l'eau, le boss à moins de 30 blocs
                case Content.NPCs.Carcinogen.Carcinogen.TamingKey:
                    if (p != null && p.wet && !p.lavaWet && !p.honeyWet && p.Distance(npc.Center) < 30 * 16f)
                        f.Progress++;
                    break;
                // [choix, à valider] Hydrogen : le joueur dans l'eau du Sunken Sea, le boss à moins de 30 blocs
                case Content.NPCs.Hydrogen.Hydrogen.TamingKey:
                case Content.NPCs.Hydrogen.DihydrogenMonoxide.TamingKey:
                    if (p != null && p.wet && !p.lavaWet && !p.honeyWet && p.Calamity().ZoneSunkenSea && p.Distance(npc.Center) < 30 * 16f)
                        f.Progress++;
                    break;
                // [choix, à valider] Pandora : une note d'instrument (début d'utilisation) à moins de 40 blocs
                case Content.NPCs.Pandora.Pandora.TamingKey:
                    if (p != null && p.itemAnimation > 0 && p.itemAnimation == p.itemAnimationMax && p.Distance(npc.Center) < 40 * 16f
                        && p.HeldItem.type is ItemID.Harp or ItemID.Bell or ItemID.IvyGuitar or ItemID.DrumSet or ItemID.MagicalHarp)
                        f.Progress++;
                    break;
                // [choix, à valider] The Forbidden Lantern : le joueur tient une torche à moins de 40 blocs
                case Content.NPCs.ForbiddenLantern.TheForbiddenLantern.TamingKey:
                    if (p != null && ItemID.Sets.Torches[p.HeldItem.type] && p.Distance(npc.Center) < 40 * 16f)
                        f.Progress++;
                    break;
                case Content.NPCs.Ionogen.Ionogen.TamingKey:
                    if (p != null && (p.ZoneDesert || p.ZoneUndergroundDesert))
                        f.Progress++;
                    break;
                // « Make 30 circles around the Eye of Cthulhu. All circles must be in the same direction »
                case "Eye of Cthulhu":
                // « Perform 70 laps around polyphemalus » (page Taming, 30/11 ; avant : concours de regards proposé faute de l'avoir vu)
                case "Polyphemalus":
                    if (p != null)
                        Laps(e, f, npc, p);
                    break;
                // « Lead the Wall of Flesh to the Guide ... at most 50 blocks from each other ... the eyes and/or the mouth »
                case "Wall of Flesh":
                    foreach (var guide in Main.ActiveNPCs)
                        if (guide.type == NPCID.Guide && Main.npc.Any(w => w.active && e.Types.Contains(w.type) && w.Distance(guide.Center) <= 50 * 16))
                            f.Progress = e.Goal;
                    break;
                // « Throw 100 Sparkle Slime Balloons at Queen Slime ... At 50 balloons, she will enter phase 2 »
                case "Queen Slime":
                    f.Progress += Touching(npc, Shoot(ItemID.GelBalloon), countOnce: true, kill: true);
                    // [technique, retour du 13/12] Son IA (Terraria et Calamity) passe en vol sous la moitié de sa vie : elle
                    // est mise juste sous la moitié, sans que ça compte comme une blessure (vie retenue mise à jour)
                    if (f.Progress >= QueenSlimePhase2 && npc.life >= npc.lifeMax / 2)
                    {
                        npc.life = npc.lifeMax / 2 - 1;
                        f.LastLife[npc.whoAmI] = npc.life;
                        npc.netUpdate = true;
                    }
                    break;
                // [choix, à valider] Olistene : un joueur dans une pièce fermée (logement valide) de Caelus, contrôle toutes les
                // 30 images (comme le souffle de Caelus)
                case Content.NPCs.Olistene.Olistene.TamingKey:
                    if (Main.GameUpdateCount % 30 == 0 && Content.Subworlds.Caelus.Caelus.Active
                        && Main.player.Any(pl => pl.active && !pl.dead && InRoom(pl)))
                        f.Progress += 30;
                    break;
                // « Stare at each twin for at least 1 minute. You cannot break line of sight for more then 1 second » :
                // [validé 13/12] regarder = garder le curseur de la souris sur l'œil (TwinStare). Un œil fini le reste.
                // Calamity++ : 40 s chacun, 3 s de répit, et [validé 13/12] le premier fini passe en phase 2 (TwinsEnrage) : sa
                // vie est mise juste sous 40 % (seuil de Terraria ; Calamity change d'œil plus tôt), sans compter comme une blessure
                case "The Twins":
                    for (int i = 0; i < 2; i++)
                    {
                        NPC twin = Main.npc.FirstOrDefault(n => n.active && n.type == e.Types[i]);
                        if (f.Ints[i] >= (int)e.Goal || twin == null)
                            continue;
                        if (TwinStare.Seen(i))
                        {
                            f.Ints[i] = Math.Min(f.Ints[i] + 1, (int)e.Goal);
                            f.Ints[i + 2] = 0;
                            if (f.Ints[i] >= (int)e.Goal)
                            {
                                CombatText.NewText(twin.Hitbox, Color.HotPink, "♥", true);
                                if (TamingSystem.TwinsEnrage && f.A == 0f)
                                {
                                    f.A = i + 1;
                                    int life = (int)(twin.lifeMax * TwinStare.Phase2Life) - 1;
                                    if (twin.life > life)
                                    {
                                        twin.life = life;
                                        f.LastLife[twin.whoAmI] = life;
                                        twin.netUpdate = true;
                                    }
                                }
                            }
                        }
                        else if (++f.Ints[i + 2] > TamingSystem.TwinsResetTicks && f.Ints[i] > 0)
                        {
                            f.Ints[i] = 0;
                            CombatText.NewText(twin.Hitbox, Color.OrangeRed, "↺", true);
                        }
                    }
                    f.Progress = Math.Min(f.Ints[0], f.Ints[1]);
                    break;
                // « Have the Skull equipped » (pendant une minute d'affilée)
                case "Skeletron Prime":
                    if (Main.player.Any(pl => pl.active && !pl.dead && pl.Distance(npc.Center) < 1600f && HasSkull(pl)))
                        f.Progress++;
                    else
                        f.Progress = 0;
                    break;
                // « Survive on the surface with Plantera for 3 minutes »
                case "Plantera":
                    if (p != null && (p.ZoneOverworldHeight || p.ZoneSkyHeight))
                        f.Progress++;
                    else
                        f.Progress = 0;
                    break;
                // « Give Calamitas a hug » : une seconde au contact
                case "Calamitas":
                    if (p != null && p.Hitbox.Intersects(npc.Hitbox))
                        f.Progress++;
                    else
                        f.Progress = 0;
                    break;
                // « Use 200 Green Solution with the Clentaminator on the Plaguebringer Goliath »
                case "The Plaguebringer Goliath":
                    f.Progress += Touching(npc, Shoot(ItemID.GreenSolution), countOnce: true, kill: false);
                    break;
                // « Bring Duke Fishron to one naturally spawning Truffle Worm »
                case "Duke Fishron":
                    foreach (var worm in Main.ActiveNPCs)
                        if ((worm.type == NPCID.TruffleWorm || worm.type == NPCID.TruffleWormDigger) && worm.releaseOwner == 255
                            && worm.Distance(npc.Center) < 160f)
                            f.Progress = e.Goal;
                    break;
                // « Survive from dawn to dusk »
                case "Empress of Light":
                    if (Main.dayTime && !f.WasDay)
                        f.Flag = true;
                    if (!Main.dayTime && f.WasDay && f.Flag)
                        f.Progress = e.Goal;
                    f.WasDay = Main.dayTime;
                    break;
                // « Cause Ravager to fall into a pool of Shimmer »
                // [validé 31/10] Un bassin naturel de l'Aether, pas un bassin fait à la main : [choix] au moins 30 blocs
                // d'Aetherium à moins de 30 blocs du Ravager
                case "Ravager":
                    if (npc.shimmerWet && NaturalAether(npc.Center))
                        f.Progress = e.Goal;
                    break;
                // « Have Astrum Deus be hit by a fallen star »
                case "Astrum Deus":
                    // Chaque étoile compte (une dans la page ; Calamity++ : 3)
                    foreach (var seg in Main.ActiveNPCs)
                        if (e.Types.Contains(seg.type))
                            f.Progress += Touching(seg, ProjectileID.FallingStar, countOnce: true, kill: true);
                    break;
                // « Give the Dragonfolly a Yharon Soul Fragment » : le fragment lâché au sol doit toucher l'oiseau
                case "The Dragonfolly":
                    if (Give(npc, ModContent.ItemType<YharonSoulFragment>()))
                        f.Progress = e.Goal;
                    break;
                // « Bring Moon Lord to the 4th layer of the abyss, and wait for a Colossal Squid to spawn » (f.Flag :
                // calmar apparu pendant le combat, TamingGlobalNPC.OnSpawn)
                case "Moon Lord":
                    if (f.Flag && Main.player.Any(pl => pl.active && !pl.dead && pl.Calamity().ZoneAbyssLayer4 && pl.Distance(npc.Center) < 4000f))
                        f.Progress = e.Goal;
                    break;
                // « Take Providence to all 4 corners of the world »
                case "Providence, the Profaned Goddess":
                    int corner = Corner(npc.Center);
                    if (corner >= 0)
                        f.Ints[0] |= 1 << corner;
                    f.Progress = System.Numerics.BitOperations.PopCount((uint)f.Ints[0]);
                    break;
                // « Hit a beach ball 50 times while Golem is alive. Beachball hits by Golem will count towards this
                // total » : [validé 31/10] un coup = le ballon entre en contact avec un joueur ou avec Golem (tête,
                // poings, corps) ; au plus un coup par ballon toutes les demi-secondes. Le ballon ne blesse pas Golem.
                // « Have both slime gods absorb 20 of their respective Blight Slime » : une Blight Slime qui touche le
                // Paladin de sa couleur disparaît et compte pour lui (Ints[0] ébène, Ints[1] crimulan) ; le progrès est le
                // plus petit des deux
                case TamingGlobalNPC.SlimeGodKey:
                    Absorb(ModContent.NPCType<CalamityMod.NPCs.SlimeGod.EbonianPaladin>(), ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.EbonianBlightSlime>(), ref f.Ints[0]);
                    Absorb(ModContent.NPCType<CalamityMod.NPCs.SlimeGod.CrimulanPaladin>(), ModContent.NPCType<CalamityMod.NPCs.NormalNPCs.CrimulanBlightSlime>(), ref f.Ints[1]);
                    f.Progress = Math.Min(f.Ints[0], f.Ints[1]);
                    break;
                // « Have five new Town NPCs move into the brimstone crag while the Brimstone Elemental is alive. Note that if
                // the player doesn't have any remaining npcs that have not moved in yet, that respawning npcs will count » :
                // un PNJ de ville qui prend une maison dans la Brimstone Crag pendant la tentative compte (une fois par PNJ ;
                // un PNJ mort qui revient est un nouveau PNJ). Ceux qui y vivaient déjà au début ne comptent pas (f.Flag).
                // Les arrivées sont accélérées pendant la tentative (TamingProgression).
                case "Brimstone Elemental":
                    foreach (var town in Main.ActiveNPCs)
                    {
                        if (!town.townNPC || town.homeless)
                            continue;
                        var home = new Point(town.homeTileX, town.homeTileY);
                        if (f.Homes.TryGetValue(town.whoAmI, out var known) && known == home)
                            continue;
                        f.Homes[town.whoAmI] = home;
                        if (!InCrag(home) || !f.Seen.Add(town.whoAmI))
                            continue;
                        if (f.Flag)
                            f.Progress++;
                    }
                    // Premier passage : on vient de noter ceux qui vivaient déjà dans la Crag
                    f.Flag = true;
                    break;
                // « Spawn 100 goldfish and allow Leviathan to kill them » : un Goldfish touché par Leviathan meurt et compte
                case TamingGlobalNPC.LeviathanKey:
                    foreach (var levi in Main.ActiveNPCs)
                    {
                        if (levi.type != ModContent.NPCType<CalamityMod.NPCs.Leviathan.Leviathan>())
                            continue;
                        foreach (var fish in Main.ActiveNPCs)
                        {
                            if (fish.type != NPCID.Goldfish && fish.type != NPCID.GoldfishWalker || !fish.Hitbox.Intersects(levi.Hitbox))
                                continue;
                            fish.StrikeInstantKill();
                            f.Progress++;
                        }
                    }
                    break;
                case "Golem":
                    foreach (var ball in Main.ActiveProjectiles)
                    {
                        if (ball.type != ProjectileID.BeachBall)
                            continue;
                        var g = ball.GetGlobalProjectile<TamingGlobalProjectile>();
                        bool player = Main.player.Any(pl => pl.active && !pl.dead && pl.Hitbox.Intersects(ball.Hitbox));
                        bool golem = Main.npc.Any(n => n.active && e.Types.Contains(n.type) && n.Hitbox.Intersects(ball.Hitbox));
                        if (g.HitCooldown > 0)
                            g.HitCooldown--;
                        else if (player && !g.TouchedPlayer || golem && !g.TouchedGolem)
                        {
                            f.Progress++;
                            g.HitCooldown = BeachBallCooldown;
                        }
                        g.TouchedPlayer = player;
                        g.TouchedGolem = golem;
                    }
                    break;
                // « Allow Ceaseless Void to absorb 50 rolling Boulders »
                case "Ceaseless Void":
                    foreach (int boulder in Boulders)
                        f.Progress += Touching(npc, boulder, countOnce: true, kill: true);
                    break;
                // « Feed 10 Wyverns »
                case "Storm Weaver":
                    foreach (var wyvern in Main.ActiveNPCs)
                    {
                        if (wyvern.type != NPCID.WyvernHead || !wyvern.Hitbox.Intersects(npc.Hitbox))
                            continue;
                        foreach (var seg in Main.ActiveNPCs)
                            if (seg.realLife == wyvern.whoAmI && seg.whoAmI != wyvern.whoAmI)
                                Despawn(seg);
                        Despawn(wyvern);
                        f.Progress++;
                    }
                    break;
                case TamingSystem.SupremeCalamitasKey:
                    SupremeCalamitasQuit.Tick(f, npc);
                    break;
                // « Survive for 8 (Signus) / 5 (Yharon) minutes without taking damage » : TamingSystem.ReportHurt remet à zéro
                case "Signus, Envoy of the Devourer":
                case "Jungle Dragon, Yharon":
                    if (p != null)
                        f.Progress++;
                    break;
            }
        }

        private static void Absorb(int paladinType, int slimeType, ref int count)
        {
            foreach (var paladin in Main.ActiveNPCs)
            {
                if (paladin.type != paladinType)
                    continue;
                foreach (var slime in Main.ActiveNPCs)
                {
                    if (slime.type != slimeType || !slime.Hitbox.Intersects(paladin.Hitbox))
                        continue;
                    Despawn(slime);
                    count++;
                }
            }
        }

        /// <summary>
        /// Maison dans la Brimstone Crag : en enfer, et plus de 500 blocs de Brimstone Slag ou d'Infernal Suevite autour
        /// (la règle de Calamity pour un joueur, BrimstoneCragsBiome, appliquée à une zone de 120 × 80 blocs).
        /// </summary>
        private static bool NaturalAether(Vector2 center)
        {
            Point c = center.ToTileCoordinates();
            int count = 0;
            for (int x = c.X - 30; x <= c.X + 30; x++)
                for (int y = c.Y - 30; y <= c.Y + 30; y++)
                    if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.ShimmerBlock && ++count >= 30)
                        return true;
            return false;
        }

        public static bool InCrag(Point home)
        {
            if (home.Y < Main.maxTilesY - 200)
                return false;
            int slag = ModContent.TileType<CalamityMod.Tiles.Crags.BrimstoneSlag>(), suevite = ModContent.TileType<CalamityMod.Tiles.Ores.InfernalSuevite>();
            int count = 0;
            for (int x = Math.Max(0, home.X - 60); x < Math.Min(Main.maxTilesX, home.X + 60); x++)
            {
                for (int y = Math.Max(0, home.Y - 40); y < Math.Min(Main.maxTilesY, home.Y + 40); y++)
                {
                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile && (tile.TileType == slag || tile.TileType == suevite) && ++count > 500)
                        return true;
                }
            }
            return false;
        }

        /// <summary>[validé 13/12] Le Skull porté en vrai casque (case de tête de l'armure), pas en apparence : il faut se
        /// séparer du bonus d'ensemble de son armure. (Avant : seules les cases d'accessoires étaient regardées.)</summary>
        private static bool HasSkull(Player p) => p.armor[0].type == ItemID.Skull;

        private static bool InRoom(Player p)
        {
            Point t = p.Center.ToTileCoordinates();
            return WorldGen.InWorld(t.X, t.Y, 10) && Main.tile[t.X, t.Y].WallType > 0 && WorldGen.StartRoomCheck(t.X, t.Y);
        }

        /// <summary>Coin du monde (0 haut gauche, 1 haut droit, 2 bas gauche, 3 bas droit) où se trouve la position, ou -1.</summary>
        public static int Corner(Vector2 pos)
        {
            int x = (int)(pos.X / 16f), y = (int)(pos.Y / 16f);
            const int edge = 250;
            int col = x < edge ? 0 : x > Main.maxTilesX - edge ? 1 : -1;
            int row = y < Main.worldSurface * 0.35 ? 0 : y > Main.maxTilesY - 200 ? 1 : -1;
            return col < 0 || row < 0 ? -1 : row * 2 + col;
        }

        /// <summary>Projectiles de ce type qui touchent le PNJ ; countOnce : chacun ne compte qu'une fois.</summary>
        private static int Touching(NPC npc, int projType, bool countOnce, bool kill)
        {
            if (projType <= 0)
                return 0;
            int count = 0;
            foreach (var proj in Main.ActiveProjectiles)
            {
                if (proj.type != projType || !proj.Hitbox.Intersects(npc.Hitbox))
                    continue;
                var g = proj.GetGlobalProjectile<TamingGlobalProjectile>();
                if (countOnce && g.Counted)
                    continue;
                g.Counted = true;
                count++;
                if (kill)
                {
                    proj.Kill();
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.KillProjectile, number: proj.identity, number2: proj.owner);
                }
            }
            return count;
        }

        /// <summary>Un objet de ce type, au sol, touche le PNJ : il est consommé (un exemplaire).</summary>
        private static bool Give(NPC npc, int itemType)
        {
            for (int i = 0; i < Main.maxItems; i++)
            {
                Item item = Main.item[i];
                if (!item.active || item.type != itemType || !item.Hitbox.Intersects(npc.Hitbox))
                    continue;
                if (--item.stack <= 0)
                    item.TurnToAir();
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.SyncItem, number: i);
                return true;
            }
            return false;
        }

        private static void Despawn(NPC n)
        {
            n.life = 0;
            n.active = false;
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncNPC, number: n.whoAmI);
        }
    }
}
