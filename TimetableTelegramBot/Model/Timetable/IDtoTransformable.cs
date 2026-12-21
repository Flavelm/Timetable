namespace TimetableTelegramBot.Model.Timetable;

public interface IDtoTransformable<T>
{
    public T ToDto();
}