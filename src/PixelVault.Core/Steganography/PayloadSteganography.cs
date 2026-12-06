using PixelVault.Core.Payloads;

namespace PixelVault.Core.Steganography;

public static class PayloadSteganography
{
    public static void InsertPayload(Payload payload, byte[] rgb)
    {
        byte[] serialized = PayloadSerializer.Serialize(payload);
        DataSteganography.InsertBytes(serialized, rgb);
    }

    public static Payload ExtractPayload(byte[] rgb)
    {
        byte[] serialized = DataSteganography.ExtractBytes(rgb);
        return PayloadSerializer.Deserialize(serialized);
    }
        }
