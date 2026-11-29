using System.Drawing.Imaging;

namespace PixelVault.App;

public static class ImageConverter
{
    public static byte[] GetRgb(Bitmap bitmap)
    {
     byte[] rgb = new byte[bitmap.Width * bitmap.Height * 3];
        int index = 0;
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
              Color pixelColor = bitmap.GetPixel(x, y);

                if(pixelColor.A != 255)
                {
                    throw new ArgumentException("Image must be fully opaque (no alpha channel).");
                }
                rgb[index++] = pixelColor.R;
                rgb[index++] = pixelColor.G;
                rgb[index++] = pixelColor.B;
            }   
        }
        return rgb;
    }

    public static Bitmap CreateBitmap(byte[] rgb, int width, int height)
    {
        Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        int index = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color pixel = Color.FromArgb(rgb[index++], rgb[index++], rgb[index++]);
                bitmap.SetPixel(x, y, pixel);
            }
        }
        return bitmap;
    }
}