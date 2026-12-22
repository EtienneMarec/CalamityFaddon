using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace CalamityFandom.Common.Debug
{
    /// <summary>
    /// Saves the inventory icon of every item of the mod, drawn by the game (tint and own drawing included), for the wiki pages
    /// without a picture: tools/showcase/icons.py starts the game with the folder in CALFANDOM_ICONS.
    /// </summary>
    internal static class ItemIcons
    {
        public static readonly string Folder = Environment.GetEnvironmentVariable("CALFANDOM_ICONS");

        /// <summary>Draws the icons and returns how many were saved. Main thread only.</summary>
        public static int Save(Mod mod, List<string> errors)
        {
            Directory.CreateDirectory(Folder);
            var names = new SortedDictionary<string, string>();
            GraphicsDevice device = Main.graphics.GraphicsDevice;
            var batch = Main.spriteBatch;
            foreach (ModItem modItem in mod.GetContent<ModItem>())
            {
                Item item = new Item(modItem.Type);
                try
                {
                    Main.instance.LoadItem(item.type);
                    Texture2D texture = TextureAssets.Item[item.type].Value;
                    Rectangle frame = Main.itemAnimations[item.type]?.GetFrame(texture) ?? texture.Frame();
                    if (frame.Width <= 1 || frame.Height <= 1 || frame.Width > 400 || frame.Height > 400)
                        continue;
                    using var target = new RenderTarget2D(device, frame.Width, frame.Height, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
                    device.SetRenderTarget(target);
                    device.Clear(Color.Transparent);
                    batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, Matrix.Identity);
                    Vector2 origin = frame.Size() / 2f;
                    Color drawColor = item.GetAlpha(Color.White), itemColor = item.GetColor(Color.White);
                    if (ItemLoader.PreDrawInInventory(item, batch, origin, frame, drawColor, itemColor, origin, 1f))
                    {
                        batch.Draw(texture, origin, frame, drawColor, 0f, origin, 1f, SpriteEffects.None, 0f);
                        if (item.color != Color.Transparent)
                            batch.Draw(texture, origin, frame, itemColor, 0f, origin, 1f, SpriteEffects.None, 0f);
                    }
                    ItemLoader.PostDrawInInventory(item, batch, origin, frame, drawColor, itemColor, origin, 1f);
                    batch.End();
                    device.SetRenderTarget(null);

                    // The game draws with premultiplied colors, a PNG doesn't
                    var data = new Color[frame.Width * frame.Height];
                    target.GetData(data);
                    for (int i = 0; i < data.Length; i++)
                        if (data[i].A is > 0 and < 255)
                            data[i] = new Color(Math.Min(255, data[i].R * 255 / data[i].A), Math.Min(255, data[i].G * 255 / data[i].A), Math.Min(255, data[i].B * 255 / data[i].A), data[i].A);
                    if (data.All(c => c.A == 0))
                        continue;
                    using var straight = new Texture2D(device, frame.Width, frame.Height);
                    straight.SetData(data);
                    using (var file = File.Create(Path.Combine(Folder, modItem.Name + ".png")))
                        straight.SaveAsPng(file, frame.Width, frame.Height);
                    names[modItem.Name] = item.Name;
                }
                catch (Exception e)
                {
                    errors.Add($"{modItem.Name}: {e.GetType().Name} {e.Message}");
                    try { batch.End(); } catch (InvalidOperationException) { }
                    device.SetRenderTarget(null);
                }
            }
            File.WriteAllText(Path.Combine(Folder, "names.json"), JsonSerializer.Serialize(names, new JsonSerializerOptions { WriteIndented = true }));
            return names.Count;
        }
    }
}
