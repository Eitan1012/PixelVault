namespace PixelVault.Core.Steganography;

public static class CapacityCalculator
{
    public static long GetCapacity(int Width, int Height)
    {
        if (Width <= 0 || Height <= 0)
        {
            throw new ArgumentException("Width and Height must be positive integers.");
        }
        long pixels = (long)Width * Height;
        return checked(pixels * 3 / 8);
    }
}
