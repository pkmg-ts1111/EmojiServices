using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace EmojiServices.Services
{
    public class EmojiRenderService
    {
        public void RenderEmojiToPNG(string emoji, string filePath, int size)
        {
            var textBlock = new TextBlock
            {
                Text = emoji,
                FontFamily = new System.Windows.Media.FontFamily("Segoe UI Emoji"),
                FontSize = size * 0.75,
                Width = size,
                Height = size,
                TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Background = System.Windows.Media.Brushes.Transparent
            };

            textBlock.Measure(new System.Windows.Size(size, size));
            textBlock.Arrange(new Rect(new System.Windows.Size(size, size)));

            var renderBitmap = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
            renderBitmap.Render(textBlock);

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(renderBitmap));

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                encoder.Save(stream);
            }
        }

        public void RenderEmojiToIcon(string emoji, string filePath, int size)
        {
            // 先渲染成 PNG
            string tempPngPath = Path.GetTempFileName() + ".png";
            RenderEmojiToPNG(emoji, tempPngPath, size);

            // 轉換 PNG 到 ICO
            using (var bitmap = new Bitmap(tempPngPath))
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    SaveAsIcon(bitmap, stream, size);
                }
            }

            // 刪除暫存檔
            File.Delete(tempPngPath);
        }

        private void SaveAsIcon(Bitmap bitmap, Stream stream, int size)
        {
            using (var resizedBitmap = new Bitmap(bitmap, new System.Drawing.Size(size, size)))
            {
                using (var ms = new MemoryStream())
                {
                    resizedBitmap.Save(ms, ImageFormat.Png);
                    byte[] pngData = ms.ToArray();

                    using (var bw = new BinaryWriter(stream))
                    {
                        // ICO Header
                        bw.Write((short)0); // Reserved
                        bw.Write((short)1); // Type (1 = ICO)
                        bw.Write((short)1); // Number of images

                        // Image Directory
                        bw.Write((byte)size); // Width
                        bw.Write((byte)size); // Height
                        bw.Write((byte)0);    // Color palette
                        bw.Write((byte)0);    // Reserved
                        bw.Write((short)1);   // Color planes
                        bw.Write((short)32);  // Bits per pixel
                        bw.Write(pngData.Length); // Image size
                        bw.Write(22);         // Image offset

                        // PNG Data
                        bw.Write(pngData);
                    }
                }
            }
        }
    }
}