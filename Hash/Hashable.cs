using System.Security.Cryptography;
using System.Text;

namespace Hash;

public interface IHashable
{
    protected void WriteTo(BinaryWriter writer);
    
    public byte[] ComputeHash()
    {
        using var md5 = MD5.Create();
        using MemoryStream stream = new MemoryStream();
        using BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, true);

        WriteTo(writer);

        return md5.ComputeHash(stream.GetBuffer());
    }

    public Guid ComputeKey() => new(ComputeHash());
}
