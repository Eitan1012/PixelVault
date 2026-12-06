using System.Text;
using System.Buffers.Binary;

namespace PixelVault.Core.Steganography;

public static class TextSteganography
{
    public static void InsertText(string text, byte[] rgb)
    {
        byte[] textBytes = Encoding.UTF8.GetBytes(text);
        DataSteganography.InsertBytes(textBytes, rgb);

    }



    public static string ExtractText(byte[] rgb)
    {
        byte[] textBytes = DataSteganography.ExtractBytes(rgb);
       return new UTF8Encoding(false, true).GetString(textBytes);
    }

}