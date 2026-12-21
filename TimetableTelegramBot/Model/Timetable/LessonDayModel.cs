using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Model.Timetable;

public class LessonDayModel
{
    //int is OrdinalNumber
    public Dictionary<int, LessonTimeModel> TimeModels { get; private init; }

    public static LessonDayModel From(IDictionary<string, LessonTimeOptions> timeOptionsMap)
    {
        return new LessonDayModel
        {
            TimeModels = timeOptionsMap
                .ToDictionary(e => int.Parse(e.Key), e => LessonTimeModel.From(e.Value))
        };
    }
}