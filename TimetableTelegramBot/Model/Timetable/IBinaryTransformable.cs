namespace TimetableTelegramBot.Model.Timetable;

public interface IBinaryTransformable
{
    public void WriteTo(BinaryWriter writer);
}