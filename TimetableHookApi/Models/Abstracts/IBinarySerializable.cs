namespace TimetableHookApi.Models.Abstracts;

public interface IBinarySerializable
{
    public void WriteTo(BinaryWriter writer);
    public void ReadFrom(BinaryReader reader);
}