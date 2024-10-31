using TimetableDto.Timetable;

namespace TimetableTelegramBot.Model.Filter;

public class EventFilterByLesson(Role role, int roleId) : IEventFilter
{
    public const byte Id = 0;
    
    public Func<ITimetableDto, bool> Filter => FilterImpl;

    private bool FilterImpl(ITimetableDto dto)
    {
        if (dto is not TimetableLessonDto lessonDto)
            return false;
        
        bool idIsEquals;
        
        switch (role)
        {
            case Role.Student:
                idIsEquals = lessonDto.GroupId == roleId;
                break;
            case Role.Teacher:
                idIsEquals = lessonDto.TeacherId == roleId;
                break;
            case Role.Room:
                idIsEquals = lessonDto.RoomId == roleId;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        
        return idIsEquals;
    }
    
    public byte[] ToBlob()
    {
        //role 0, roleId 1-5
        return [(byte)role, ..BitConverter.GetBytes(roleId)];
    }
    
    internal static EventFilterByLesson Parse(byte[] blob)
    {
        if (blob.Length != 6)
            throw new FormatException();
        
        int roleId = BitConverter.ToInt32(blob, 2);

        return new EventFilterByLesson((Role) blob[1], roleId);
    }
}

public enum Role
{
    Student = 0,
    Teacher = 1,
    Room = 2
}
