using System;
using System.Collections.Generic;
using System.Linq;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Model.Timetable;

public abstract class LessonVisionModel(LessonModel source) : LessonModel(source);

public sealed class GroupLessonModel : LessonVisionModel
{
    private GroupLessonModel(LessonModel source) : base(source) { }

    public static GroupLessonModel From(LessonModel source) => new(source);
}

public sealed class TeacherLessonModel : LessonVisionModel
{
    private TeacherLessonModel(LessonModel source) : base(source) { }

    public static TeacherLessonModel From(LessonModel source) => new(source);
}

public sealed class RoomLessonModel : LessonVisionModel
{
    private RoomLessonModel(LessonModel source) : base(source) { }

    public static RoomLessonModel From(LessonModel source) => new(source);
}

public static class LessonVisionModelFactory
{
    public static LessonModel Create(IReadOnlyCollection<LessonRole> roles, LessonModel lesson)
    {
        if (lesson == null) throw new ArgumentNullException(nameof(lesson));

        if (roles != null && roles.Any())
        {
            // Return the first matching role – adjust logic if you need more.
            foreach (var role in roles.Distinct())
            {
                return role switch
                {
                    LessonRole.Student => GroupLessonModel.From(lesson),
                    LessonRole.Teacher => TeacherLessonModel.From(lesson),
                    LessonRole.Room    => RoomLessonModel.From(lesson),
                    _                  => throw new ArgumentOutOfRangeException(
                                            nameof(role), role, "Unknown lesson role")
                };
            }
        }

        // Fallback when no roles are supplied
        return GroupLessonModel.From(lesson);
    }
}
