using System.Security.Cryptography;
using System.Text;

namespace TimetableTelegramBot.Model.Timetable;

public static class BinaryTransformableExtensions
{
    public static Guid ComputeId(this IBinaryTransformable transformable)
    {
        if (transformable is null) throw new NullReferenceException();
        
        using var md5 = MD5.Create();
        using MemoryStream stream = new MemoryStream();
        using BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, true);
        
        transformable.WriteTo(writer);

        byte[] hash = md5.ComputeHash(stream.GetBuffer());
        return new Guid(hash);
    }
}