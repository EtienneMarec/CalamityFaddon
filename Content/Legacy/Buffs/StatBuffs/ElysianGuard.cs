// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic
// SPDX-FileCopyrightText: Azafure, LLC
// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)
// SPDX-License-Identifier: LicenseRef-Calamity
using CalamityMod.Items.Accessories;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom.Content.Legacy.Buffs.StatBuffs
{
    /// <summary>
    /// Wiki: Elysian Gar.txt — « Elysian Guard » : touche Elysian Guard avec l'Elysian Aegis ou l'Asgardian Aegis ;
    /// vitesse -15 %, accélération -50 %, aggro jusqu'à +1100, dégâts +15 %, critique +10 %, défense +40 ; coupé par les
    /// montures. Montée et descente progressives sur ~1 s comme dans le vieux code (shieldInvinc de 5 à 0).
    /// [technique] Touche par défaut N (celle de Calamity en 2022) ; l'accélération -50 % vient de la page (le vieux code
    /// ne touchait qu'à la vitesse).
    /// </summary>
    public class ElysianGuard : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }

    public class ElysianGuardItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
            => entity.type == ModContent.ItemType<ElysianAegis>() || entity.type == ModContent.ItemType<AsgardianAegis>();

        public override void UpdateAccessory(Item item, Player player, bool hideVisual) => player.GetModPlayer<ElysianGuardPlayer>().Aegis = true;
    }

    public class ElysianGuardPlayer : ModPlayer
    {
        public static ModKeybind Key;
        public bool Aegis, Guard;
        /// <summary>De 5 (inactif) à 0 (pleine garde), comme le shieldInvinc du vieux code.</summary>
        private float shield = 5f;

        public override void Load() => Key = KeybindLoader.RegisterKeybind(Mod, "ElysianGuard", "N");
        public override void Unload() => Key = null;

        public override void ResetEffects() => Aegis = false;

        public override void ProcessTriggers(Terraria.GameInput.TriggersSet triggersSet)
        {
            if (Aegis && Key?.JustPressed == true && !Player.mount.Active)
            {
                Guard = !Guard;
                SoundEngine.PlaySound(Guard ? SoundID.Item29 : SoundID.Item28, Player.Center);
            }
        }

        public override void PostUpdateEquips()
        {
            if (!Aegis || Player.mount.Active)
                Guard = false;
            shield = Guard ? System.Math.Max(0f, shield - 0.08f) : System.Math.Min(5f, shield + 0.08f);
            if (!Aegis || shield >= 5f)
                return;
            if (Guard && Player.whoAmI == Main.myPlayer)
                Player.AddBuff(ModContent.BuffType<ElysianGuard>(), 2, false);
            float k = 5f - shield; // 0 à 5
            Player.GetDamage(DamageClass.Generic) += k * 0.03f;
            Player.GetCritChance(DamageClass.Generic) += (int)(k * 2f);
            Player.aggro += (int)(k * 220f);
            Player.statDefense += (int)(k * 8f);
            if (Main.rand.NextBool(4))
                Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.GoldFlame, 0f, 0f, 100, default, 1.1f).noGravity = true;
        }

        public override void PostUpdateRunSpeeds()
        {
            if (!Aegis || shield >= 5f)
                return;
            float k = (5f - shield) / 5f;
            Player.maxRunSpeed *= 1f - 0.15f * k;
            Player.accRunSpeed *= 1f - 0.15f * k;
            Player.runAcceleration *= 1f - 0.5f * k;
        }
    }
}
