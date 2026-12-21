namespace Dto.Converters;

public enum DtoType
{
    Group = 0,
    Teacher = 1,
    Room = 2,
    Week = 3,
    Lesson = 5,
    LessonTime = 6,
    Moodle = 7,
    MetaFilter = 60,
    RoleFilter = 70,
    LessonQuery = 71,
    DifferenceList = 80,
    //Gateway
    About = 100,
    Privacy = 101,
    LessonDay = 102,
    GroupLesson = 103,
    TeacherLesson = 105,
    RoomLesson = 104,
    //Source
    SourceGroup = 1000,
    SourceTeacher = 1001,
    SourceRoom = 1002,
    SourceWeek = 1003,
    SourceLesson = 1005,
}