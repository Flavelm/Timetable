using System;
using TimetableDto.Hook;
using TimetableDto.Timetable;

namespace TimetableTelegramBot.Model.Filter;

public class EventFilterByLesson(Role role, int roleId) : IEventFilter
{
    public const byte Id = 0;

    public DtoType Type => DtoType.Timetable;
    public Role Role { get; } = role;
    public int RoleId { get; } = roleId;

    public bool Filter(ITimetableDto dto)
    {
        if (dto is not TimetableLessonDto lessonDto)
            return false;
        
        bool idIsEquals;
        
        switch (Role)
        {
            case Role.Student:
                idIsEquals = lessonDto.GroupId == RoleId;
                break;
            case Role.Teacher:
                idIsEquals = lessonDto.TeacherId == RoleId;
                break;
            case Role.Room:
                idIsEquals = lessonDto.RoomId == RoleId;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        
        return idIsEquals;
    }
    
    public byte[] ToBlob()
    {
        //role 0, roleId 1-5
        return [Id, (byte)Role, ..BitConverter.GetBytes(RoleId)];
    }
    
    internal static EventFilterByLesson Parse(byte[] blob)
    {
        if (blob.Length != 5)
            throw new FormatException();
        
        int roleId = BitConverter.ToInt32(blob, 1);

        return new EventFilterByLesson((Role) blob[0], roleId);
    }

    public bool Equals(IEventFilter? other)
    {
        return other is EventFilterByLesson byLesson
               && Type == byLesson.Type 
               && Role == byLesson.Role
               && RoleId == byLesson.RoleId;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((EventFilterByLesson)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine((int)Role, RoleId);
    }
}

public enum Role
{
    Student = 0,
    Teacher = 1,
    Room = 2
}
