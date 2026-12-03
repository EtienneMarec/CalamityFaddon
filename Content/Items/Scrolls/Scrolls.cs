using System;
using System.Collections.Generic;
using System.Linq;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace CalamityFandom.Content.Items.Scrolls
{
    /// <summary>Effets élémentaires des parchemins (un parchemin composé en réunit plusieurs).</summary>
    public enum ScrollEffect
    {
        Innovation, Aeroscript, Sticky, Night, Light, Clone, Troposphere, BlackDeath, Abzu, MainSequence, Selene, Elysian,
        Sacrificial, Voidlands, Viral, Edda, Sickly, Rebirth,
    }

    /// <summary>
    /// Wiki : Scrolls.txt — outils fabriqués à la Scroll Press (Blank Scroll + objet de lore) : effet permanent activé ou
    /// coupé à l'usage ; deux au plus à la fois (indicateurs près de la barre de vie). À deux, les effets positifs valent
    /// 85 % et les négatifs 130 % (valeurs entre crochets de la page). Les 8 parchemins « WIP » de la page n'ont pas encore
    /// d'effet (propositions dans docs/OBJETS_CITES.md, section 5). Choix : docs/decisions.md, « Parchemins ».
    /// </summary>
    public abstract class ScrollItem : ModItem
    {
        public abstract ScrollEffect[] Effects { get; }
        public abstract int Rarity { get; }
        public abstract string Icon { get; }
        public virtual bool Wip => false;

        public override string Texture => "CalamityFandom/Content/Items/Scrolls/" + Name;

        public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 22;
            Item.useTime = Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item119;
            Item.rare = Rarity;
            Item.value = Item.sellPrice(gold: Math.Max(1, Rarity < 0 ? 1 : Math.Min(Rarity, 11) * 2));
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                player.GetModPlayer<ScrollPlayer>().Toggle(Type);
            return true;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            var sp = Main.LocalPlayer.GetModPlayer<ScrollPlayer>();
            string key = sp.Active.Contains(Type) ? "Active" : "Inactive";
            tooltips.Add(new TooltipLine(Mod, "ScrollState", Language.GetTextValue("Mods.CalamityFandom.Scrolls." + key))
            { OverrideColor = sp.Active.Contains(Type) ? new Color(120, 255, 140) : new Color(170, 170, 170) });
            if (Wip)
                tooltips.Add(new TooltipLine(Mod, "ScrollWip", Language.GetTextValue("Mods.CalamityFandom.Scrolls.Wip")) { OverrideColor = new Color(170, 170, 170) });
        }
    }

    public class Innovation : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Innovation }; public override int Rarity => ItemRarityID.Blue; public override string Icon => "InnoInd"; public override bool Wip => true; }
    public class Aeroscript : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Aeroscript }; public override int Rarity => ItemRarityID.Orange; public override string Icon => "AeroInd"; }
    public class StickyParchment : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Sticky }; public override int Rarity => ItemRarityID.LightRed; public override string Icon => "StickyInd"; }
    public class ScrollofNight : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Night }; public override int Rarity => ItemRarityID.LightRed; public override string Icon => "SoNInd"; }
    public class ScrollofLight : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Light }; public override int Rarity => ItemRarityID.LightRed; public override string Icon => "SoLInd"; }
    public class WovenFragmentsoftheClone : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Clone }; public override int Rarity => ItemRarityID.Pink; public override string Icon => "WFotCInd"; public override bool Wip => true; }
    public class Troposphere : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Troposphere }; public override int Rarity => ItemRarityID.LightPurple; public override string Icon => "TropoInd"; public override bool Wip => true; }
    public class TheBlackDeath : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.BlackDeath }; public override int Rarity => ItemRarityID.Yellow; public override string Icon => "TBDInd"; public override bool Wip => true; }
    public class Abzu : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Abzu }; public override int Rarity => ItemRarityID.Yellow; public override string Icon => "AbzuInd"; }
    public class MainSequence : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.MainSequence }; public override int Rarity => ItemRarityID.Cyan; public override string Icon => "MainInd"; public override bool Wip => true; }
    public class Selene : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Selene }; public override int Rarity => ItemRarityID.Red; public override string Icon => "SeleneInd"; public override bool Wip => true; }
    public class ElysianScrawl : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Elysian }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.Turquoise>(); public override string Icon => "ElysInd"; }
    public class SacrificialWritings : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Sacrificial }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.Turquoise>(); public override string Icon => "SacriInd"; public override bool Wip => true; }
    public class TheVoidlands : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Voidlands }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.Turquoise>(); public override string Icon => "VoidInd"; }
    public class CarbonFiberFabric : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Abzu, ScrollEffect.MainSequence }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.PureGreen>(); public override string Icon => "CFFInd"; public override bool Wip => true; }
    public class Stratosphere : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Troposphere }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.PureGreen>(); public override string Icon => "StratInd"; public override bool Wip => true; }
    public class ViralPaper : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Viral }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.PureGreen>(); public override string Icon => "ViralInd"; public override bool Wip => true; }
    public class Edda : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Edda }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>(); public override string Icon => "EddaInd"; }
    public class SicklyParchment : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Sickly }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.CosmicPurple>(); public override string Icon => "SicklyInd"; }
    public class ScrollofRebirth : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Rebirth }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>(); public override string Icon => "SoRInd"; }
    public class Emperor : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Aeroscript, ScrollEffect.Voidlands, ScrollEffect.Innovation }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>(); public override string Icon => "EmpInd"; public override bool Wip => true; }
    public class WovenFragmentsofDestruction : ScrollItem { public override ScrollEffect[] Effects => new[] { ScrollEffect.Clone, ScrollEffect.Selene }; public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.BurnishedAuric>(); public override string Icon => "WFoDInd"; public override bool Wip => true; }

    public class WritingsoftheCreator : ScrollItem
    {
        // Alien Carbon Fiber Fabric, Emperor, Edda, Scroll of Rebirth, Sickly Parchment, Stratosphere, Viral Paper, Woven Fragments of Destruction
        public override ScrollEffect[] Effects => new[]
        {
            ScrollEffect.Abzu, ScrollEffect.MainSequence, ScrollEffect.Aeroscript, ScrollEffect.Voidlands, ScrollEffect.Innovation, ScrollEffect.Edda,
            ScrollEffect.Rebirth, ScrollEffect.Sickly, ScrollEffect.Troposphere, ScrollEffect.Viral, ScrollEffect.Clone, ScrollEffect.Selene,
        };
        public override int Rarity => ModContent.RarityType<CalamityMod.Rarities.HotPink>();
        public override string Icon => "WotCInd";
        public override bool Wip => true;
    }

    public class ScrollPlayer : ModPlayer
    {
        public static ModKeybind AbilityKey;

        /// <summary>Types des parchemins actifs (2 au plus, le plus ancien en premier).</summary>
        public readonly List<int> Active = new();
        private readonly HashSet<ScrollEffect> effects = new();

        public int NightTime, LightTime, NightCooldown, LightCooldown, VoidCooldown, DashTime, AbzuOff, RebirthCooldown, EddaTimer;
        public Vector2 EddaTarget;
        public float ElysianSpeed;

        public override void Load() => AbilityKey = KeybindLoader.RegisterKeybind(Mod, "ScrollAbility", "Z");
        public override void Unload() => AbilityKey = null;

        public bool Has(ScrollEffect e) => effects.Contains(e);
        private bool Two => Active.Count >= 2;
        /// <summary>Effets positifs : 85 % à deux parchemins.</summary>
        public float Pos => Two ? 0.85f : 1f;
        /// <summary>Effets négatifs : 130 % à deux parchemins.</summary>
        public float Neg => Two ? 1.3f : 1f;

        public void Toggle(int type)
        {
            if (Active.Remove(type))
                return;
            // [choix] Un troisième parchemin remplace le plus ancien
            if (Active.Count >= 2)
                Active.RemoveAt(0);
            Active.Add(type);
        }

        public override void SaveData(TagCompound tag)
            => tag["scrolls"] = Active.Select(t => ItemLoader.GetItem(t)?.FullName).Where(n => n != null).ToList();

        public override void LoadData(TagCompound tag)
        {
            Active.Clear();
            foreach (string name in tag.GetList<string>("scrolls"))
                if (ModContent.TryFind<ModItem>(name, out var item) && item is ScrollItem)
                    Active.Add(item.Type);
        }

        public override void ResetEffects()
        {
            effects.Clear();
            foreach (int type in Active)
                if (ItemLoader.GetItem(type) is ScrollItem scroll)
                    foreach (var e in scroll.Effects)
                        effects.Add(e);
        }

        private static void Dec(ref int value)
        {
            if (value > 0)
                value--;
        }

        public override void PreUpdate()
        {
            Dec(ref NightTime); Dec(ref LightTime); Dec(ref NightCooldown); Dec(ref LightCooldown); Dec(ref VoidCooldown);
            Dec(ref DashTime); Dec(ref AbzuOff); Dec(ref RebirthCooldown);
            if (!Has(ScrollEffect.Night))
                NightTime = 0;
            if (!Has(ScrollEffect.Light))
                LightTime = 0;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (AbilityKey?.JustPressed != true || Player.dead || Player.CCed)
                return;
            // Scroll of Night : 10 s de puissance, Vaporfied ; recharge 1 min
            if (Has(ScrollEffect.Night) && NightCooldown <= 0)
            {
                NightTime = 600;
                NightCooldown = 3600;
                Player.AddBuff(ModContent.BuffType<Vaporfied>(), 600);
                SoundEngine.PlaySound(SoundID.Item104, Player.Center);
            }
            // Scroll of Light : 10 s de protection, Dazed ; recharge 1 min
            if (Has(ScrollEffect.Light) && LightCooldown <= 0)
            {
                LightTime = 600;
                LightCooldown = 3600;
                Player.AddBuff(BuffID.Dazed, 600);
                SoundEngine.PlaySound(SoundID.Item29, Player.Center);
            }
            // The Voidlands : ruée invulnérable vers le curseur ; recharge 7 s (9 à deux)
            if (Has(ScrollEffect.Voidlands) && VoidCooldown <= 0)
            {
                VoidCooldown = (int)(7 * 60 * Neg);
                DashTime = 12;
                Player.velocity = (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction) * 24f;
                Player.immune = true;
                Player.immuneTime = Math.Max(Player.immuneTime, 15);
                Player.immuneNoBlink = true;
                SoundEngine.PlaySound(SoundID.Item8, Player.Center);
            }
            // Edda : portail au curseur, téléportation 1,5 s plus tard ; pas sous Chaos State
            if (Has(ScrollEffect.Edda) && EddaTimer <= 0 && !Player.HasBuff(BuffID.ChaosState))
            {
                EddaTarget = Main.MouseWorld;
                EddaTimer = 90;
                SoundEngine.PlaySound(SoundID.Item117, EddaTarget);
            }
        }

        public override void PostUpdateEquips()
        {
            float pos = Pos, neg = Neg;
            if (Has(ScrollEffect.Aeroscript))
            {
                Player.jumpSpeedBoost += 5.01f * 0.13f * pos;
                Player.extraFall += (int)(30 * pos);
                Player.statDefense -= (int)Math.Round(3 * neg);
                Player.AddBuff(ModContent.BuffType<Warped>(), 2);
            }
            if (Has(ScrollEffect.Sticky))
            {
                Player.statDefense -= (int)Math.Round(7 * neg);
                Player.AddBuff(BuffID.Slimed, 2);
            }
            if (NightTime > 0)
            {
                Player.GetDamage<GenericDamageClass>() += 0.5f * pos;
                Player.GetCritChance<GenericDamageClass>() += 25f * pos;
                Player.statDefense.FinalMultiplier *= Math.Max(0f, 1f - 0.65f * neg);
                Player.endurance -= 0.05f * neg;
            }
            if (LightTime > 0)
            {
                Player.endurance += 0.1f * pos;
                Player.statDefense += (int)(65 * pos);
                Player.GetDamage<GenericDamageClass>() -= 0.3f * neg;
                Player.GetCritChance<GenericDamageClass>() -= 20f * neg;
            }
            if (Has(ScrollEffect.Sickly))
                Player.statDefense.FinalMultiplier *= Math.Max(0f, 1f - 0.35f * neg);
            if (Has(ScrollEffect.Abzu) && AbzuOff <= 0)
            {
                Lighting.AddLight(Player.Center, new Vector3(0.9f, 1.1f, 1.4f) * pos);
                // [choix] « Greatly reduced breath loss » : dans l'Abyss, 2 points de souffle rendus sur 3 perdus
                if (Player.Calamity().ZoneAbyss && Player.breath < Player.breathMax && Main.GameUpdateCount % 3 != 0)
                    Player.breath++;
            }
        }

        public override void UpdateLifeRegen()
        {
            if (NightTime > 0)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;
                Player.lifeRegenTime = 0;
            }
            if (LightTime > 0)
                Player.lifeRegen += (int)(2 * Pos); // comme le Honey
        }

        public override void PostUpdateRunSpeeds()
        {
            // Sickly Parchment : plus aucune inertie (départ et arrêt immédiats)
            if (Has(ScrollEffect.Sickly))
            {
                Player.runAcceleration *= 50f;
                Player.runSlowdown *= 50f;
            }
        }

        public override void PreUpdateMovement()
        {
            // Sticky Parchment : toutes les surfaces glissent comme le Frozen Slime Block
            if (Has(ScrollEffect.Sticky) && Player.velocity.Y == 0f)
                Player.slippy2 = true;
            // Elysian Scrawl : accélère de 1,25 % (1,0625 % à deux) par image jusqu'à un bloc, un coup ou 1 500 mph (1 050)
            if (Has(ScrollEffect.Elysian))
            {
                int dir = Player.controlRight && !Player.controlLeft ? 1 : Player.controlLeft && !Player.controlRight ? -1 : 0;
                if (dir == 0 || Math.Sign(Player.velocity.X) != dir)
                    ElysianSpeed = 0f;
                else
                {
                    float rate = Two ? 0.010625f : 0.0125f;
                    float capMph = Two ? 1050f : 1500f;
                    ElysianSpeed = Math.Max(ElysianSpeed, Math.Abs(Player.velocity.X)) * (1f + rate);
                    ElysianSpeed = Math.Min(ElysianSpeed, capMph / Mph);
                    Player.velocity.X = dir * ElysianSpeed;
                    if (ElysianSpeed * Mph >= (Two ? 595f : 850f))
                        Player.AddBuff(ModContent.BuffType<HolyInferno>(), 2);
                }
            }
        }

        /// <summary>1 pixel par image ≈ 5,11 mph (chronomètre du jeu).</summary>
        public const float Mph = 5.11f;

        public override void PostUpdate()
        {
            // Elysian Scrawl : un bloc touché arrête l'accélération
            if (ElysianSpeed > 4f && Math.Abs(Player.velocity.X) < 1f)
                ElysianSpeed = 0f;
            if (DashTime > 0)
            {
                Player.immune = true;
                Player.immuneTime = Math.Max(Player.immuneTime, 2);
                if (Main.rand.NextBool())
                    Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Shadowflame, 0f, 0f, 100, default, 1.3f).noGravity = true;
            }
            if (EddaTimer > 0)
            {
                Dust.NewDustPerfect(EddaTarget + Main.rand.NextVector2CircularEdge(30f, 30f), DustID.Torch, Vector2.Zero, 0, default, 1.6f).noGravity = true;
                if (--EddaTimer == 0 && Player.whoAmI == Main.myPlayer && Has(ScrollEffect.Edda))
                {
                    Player.Teleport(EddaTarget - Player.Size / 2f, TeleportationStyleID.RodOfDiscord);
                    NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, Player.whoAmI, EddaTarget.X - Player.width / 2f, EddaTarget.Y - Player.height / 2f, TeleportationStyleID.RodOfDiscord);
                    Player.AddBuff(BuffID.ChaosState, (int)(20 * 60 * Neg));
                    int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(150);
                    for (int i = 0; i < 8; i++)
                        Projectile.NewProjectile(Player.GetSource_Misc("Edda"), Player.Center, Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / 8f) * 9f,
                            ProjectileID.BallofFire, damage, 3f, Player.whoAmI);
                    SoundEngine.PlaySound(SoundID.Item14, Player.Center);
                }
            }
        }

        public override void OnHurt(Player.HurtInfo info)
        {
            ElysianSpeed = 0f;
            if (Has(ScrollEffect.Abzu))
                AbzuOff = (int)(25 * 60 * Neg);
        }

        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource)
        {
            // Scroll of Rebirth : se relève avec 150 PV (128 à deux), recharge 120 s (156 à deux)
            if (!Has(ScrollEffect.Rebirth) || RebirthCooldown > 0)
                return true;
            RebirthCooldown = (int)(120 * 60 * Neg);
            Player.statLife = Math.Min(Player.statLifeMax2, Two ? 128 : 150);
            Player.HealEffect(Player.statLife);
            Player.immune = true;
            Player.immuneTime = 120;
            SoundEngine.PlaySound(SoundID.Item4, Player.Center);
            return false;
        }
    }

    /// <summary>Deux indicateurs à gauche de la barre de vie : parchemins actifs (case vide sinon).</summary>
    public class ScrollHud : ModSystem
    {
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name == "Vanilla: Resource Bars");
            if (index < 0)
                return;
            layers.Insert(index + 1, new LegacyGameInterfaceLayer("CalamityFandom: Scrolls", () =>
            {
                Player player = Main.LocalPlayer;
                var sp = player.GetModPlayer<ScrollPlayer>();
                if (sp.Active.Count == 0 || Main.playerInventory && Main.mapFullscreen)
                    return true;
                Vector2 at = new(Main.screenWidth - 330f, 26f);
                for (int i = 0; i < 2; i++)
                {
                    string icon = i < sp.Active.Count && ItemLoader.GetItem(sp.Active[i]) is ScrollItem s ? s.Icon : "BlankInd";
                    Texture2D tex = ModContent.Request<Texture2D>("CalamityFandom/Content/Items/Scrolls/Icons/" + icon).Value;
                    Main.spriteBatch.Draw(tex, at + new Vector2(i * 22f, 0f), null, Color.White, 0f, tex.Size() / 2f, 1.2f, SpriteEffects.None, 0f);
                }
                return true;
            }, InterfaceScaleType.UI));
        }
    }
}
