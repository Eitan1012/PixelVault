using System.Text;
using System.Buffers.Binary;

namespace PixelVault.Core.Steganography;

public static class DataSteganography
{
    public static void InsertBytes(byte[] payload, byte[] rgb)
    {
        if (payload.Length > (rgb.Length / 8) - 8)
        {
            throw new ArgumentException("Data is too large to fit in the provided RGB data.");

        }
        byte[] data = new byte[8 + payload.Length];
        Encoding.ASCII.GetBytes("PV01").CopyTo(data, 0);
        BinaryPrimitives.WriteInt32BigEndian(data.AsSpan(4, 4), payload.Length);
        payload.CopyTo(data, 8);
        for (int i = 0; i < data.Length * 8; i++)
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
        for (int i = 0; i < length; i++)
        {
            int value = 0;
            for (int j = 0; j < 8; j++)
            {
                int index = (offset + i) * 8 + j;
                int bit = BitHelper.GetLastBit(rgb[index]);
                value = (value << 1) | bit;
            }
            data[i] = (byte)value;
        }
        return data;
    }

    public static byte[] ExtractBytes(byte[] rgb)
    {
        int capacity = rgb.Length / 8;
        if (capacity < 8)
        {
            throw new ArgumentException("RGB data is too small to contain any hidden data.");
        }
        byte[] header = ReadBytes(rgb, 0, 8);
        string identifier = Encoding.ASCII.GetString(header, 0, 4);
        if (identifier != "PV01")
        {
            throw new ArgumentException("RGB data does not contain hidden data.");
        }
        int length = BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(4, 4));
        if (length < 0 || length > capacity - 8)
        {
            throw new ArgumentException("RGB data contains invalid hidden data length.");
        }
        return ReadBytes(rgb, 8, length);
    }

}