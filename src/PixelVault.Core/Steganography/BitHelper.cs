namespace PixelVault.Core.Steganography;

public static class BitHelper
{
    public static int GetLastBit(byte value)
    {
        return value & 1;
    }
    public static byte SetLastBit(byte value, int bit)
    {
        if (bit != 0 && bit != 1)
        {
            throw new ArgumentException("Bit must be 0 or 1");
        }
        return (byte)((value & 254) | bit);
    }
}