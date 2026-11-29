using System.Text;
using System.Buffers.Binary;

namespace PixelVault.Core.Steganography;

public static class TextSteganography
{
    public static void InsertText(string text, byte[] rgb)
    {
        byte[] textBytes = Encoding.UTF8.GetBytes(text);
        if (textBytes.Length > rgb.Length / 8 - 8)
        {
            throw new ArgumentException("Text is too long to be hidden in the provided RGB data.");
        }
        byte[] data = new byte[textBytes.Length + 8];
        Encoding.ASCII.GetBytes("PV01").CopyTo(data, 0);
        BinaryPrimitives.WriteInt32BigEndian(data.AsSpan(4, 4), textBytes.Length);
        textBytes.CopyTo(data, 8);
        for(int i = 0; i < data.Length * 8; i++)
        {
            int byteIndex = i / 8;
            int bitIndex = 7 - (i % 8);
            int bit = (data[byteIndex] >> bitIndex) & 1;
            rgb[i] = BitHelper.SetLastBit(rgb[i], bit);
        }
    }
    private static byte[] ReadBytes(byte[] rgb, int offset, int length)
    {
        byte[] data = new byte[length];
        for(int i = 0; i < length; i++)
        {
            int value = 0;
            for(int j = 0; j < 8; j++)
            {
                int index = (offset + i) * 8 + j;
                int bit = BitHelper.GetLastBit(rgb[index]);
                value = (value << 1) | bit;
            }
            data[i] = (byte)value;
        }
        return data;
    }
    public static string ExtractText(byte[] rgb)
    {
        int capacity = rgb.Length / 8;
        if (capacity < 8)
        {
            throw new ArgumentException("RGB data is too small to contain any hidden text.");
        }
        byte[] header = ReadBytes(rgb, 0, 8);
        string identifier = Encoding.ASCII.GetString(header, 0, 4);
        if (identifier != "PV01")
        {
            throw new ArgumentException("No hidden text found in the provided RGB data.");
        }
        int length = BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(4, 4));
        if (length < 0 || length > capacity - 8)
        {
            throw new ArgumentException("Invalid hidden text length.");
        }
        byte[] textBytes = ReadBytes(rgb, 8, length);
        return new UTF8Encoding(false, true).GetString(textBytes);
    }
}