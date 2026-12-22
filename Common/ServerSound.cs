using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityFandom
{
    /// <summary>
    /// Sound of an attack that only the server decides: a server has no speakers, so it asks every client to play it.
    /// Alone or on a client, the same as SoundEngine.PlaySound.
    /// </summary>
    public static class ServerSound
    {
        public static void Play(SoundStyle style, Vector2 position)
        {
            if (Main.netMode != NetmodeID.Server)
            {
                SoundEngine.PlaySound(style, position);
                return;
            }
            var variants = style.Variants;
            string path = variants.Length > 0 ? style.SoundPath + variants[Main.rand.Next(variants.Length)] : style.SoundPath;
            ModPacket packet = ModContent.GetInstance<CalamityFandom>().GetPacket();
            packet.Write((byte)CalamityFandom.ExtraPacket.ServerSound);
            packet.Write(path);
            packet.Write(style.Volume);
            packet.Write(style.Pitch);
            packet.Write(style.PitchVariance);
            packet.WriteVector2(position);
            packet.Send();
        }

        public static void Receive(BinaryReader reader)
        {
            string path = reader.ReadString();
            float volume = reader.ReadSingle(), pitch = reader.ReadSingle(), variance = reader.ReadSingle();
            Vector2 position = reader.ReadVector2();
            // Only a server sends it: ignored when it comes from a client
            if (Main.netMode == NetmodeID.MultiplayerClient)
                SoundEngine.PlaySound(new SoundStyle(path) { Volume = volume, Pitch = pitch, PitchVariance = variance }, position);
        }
    }
}
