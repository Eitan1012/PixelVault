using System.Text;


namespace PixelVault.Core.Payloads;

public static class PayloadFactory
{
    public static Payload FromText(string text)
    {
        byte[] data = Encoding.UTF8.GetBytes(text);
        return new Payload(PayloadType.Text, "Message.txt", data);
    }

    public static Payload FromFile(string filePath)
    {
        string fileName = Path.GetFileName(filePath);
        byte[] data = File.ReadAllBytes(filePath);
        return new Payload(PayloadType.File, fileName, data);
    }
}