namespace Dto.Converters;

public enum DtoType
{
    Group = 0,
    Teacher = 1,
    Room = 2,
    Week = 3,
    [Obsolete] Timetable = 4, //LEGACY, use DtoType.Lesson instead
    Lesson = 5,
    LessonTime = 6,
    MetaFilter = 60,
    RoleFilter = 70,
    DifferenceList = 80,
    About = 100,
    Privacy = 101
}