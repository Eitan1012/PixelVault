
namespace PixelVault.Core.Payloads;

public enum PayloadType
{
    Text =1,
    File = 2
}

public class Payload
{
    public PayloadType Type { get; }
    public string FileName { get; }
    public byte[] Data { get; }
 
    public Payload(PayloadType type, string fileName, byte[] data)
    {
        Type = type;
        FileName = fileName;
        Data = data;
    }
}