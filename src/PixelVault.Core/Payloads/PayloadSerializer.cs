using System.Text;
using System.Buffers.Binary;

namespace PixelVault.Core.Payloads;

public static class PayloadSerializer
{
    public static byte[] Serialize(Payload payload)
    {
        byte[] fileNameBytes = Encoding.UTF8.GetBytes(payload.FileName);
        byte[] result = new byte[checked(9 + fileNameBytes.Length + payload.Data.Length)];
        result[0] = (byte)payload.Type;
        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan(1, 4), fileNameBytes.Length);
        fileNameBytes.CopyTo(result, 5);
        int offset = 5 + fileNameBytes.Length;
        BinaryPrimitives.WriteInt32BigEndian(result.AsSpan(offset, 4), payload.Data.Length);
        payload.Data.CopyTo(result, offset + 4);
        return result;
    }

    public static Payload Deserialize(byte[] data)
    {
        if (data.Length < 9)
        {
            throw new ArgumentException("Data is too short to be a valid payload.");
        }
        PayloadType type = (PayloadType)data[0];
        if (type != PayloadType.Text && type != PayloadType.File)
        {
            throw new ArgumentException("Invalid payload type.");
        }
        int fileNameLength = BinaryPrimitives.ReadInt32BigEndian(data.AsSpan(1, 4));
        if (fileNameLength < 0 || fileNameLength > data.Length - 9)
        {
            throw new ArgumentException("Invalid file name length.");
        }
        string fileName = new UTF8Encoding(false, true).GetString(data, 5, fileNameLength);
        int offset = 5 + fileNameLength;
        int dataLength = BinaryPrimitives.ReadInt32BigEndian(data.AsSpan(offset, 4));
        if (dataLength < 0 || dataLength != data.Length - offset - 4)
        {
            throw new ArgumentException("Invalid data length.");
        }
        byte[] content = data.AsSpan(offset + 4, dataLength).ToArray();
        return new Payload(type, fileName, content);
    }
}
