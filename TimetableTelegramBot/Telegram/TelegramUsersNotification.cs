using TimetableDto.Hook;
using TimetableDto.Timetable;

namespace TimetableTelegramBot.Telegram;

public class TelegramUsersNotification()
{
    public async Task Notify(IUpdate update)
    {
        switch (update)
        {
            case DifferenceList<ITimetableDto> differenceList:
                break;
            case DifferenceList<GroupDto> differenceList:
                break;
            case DifferenceList<TeacherDto> differenceList:
                break;
            case DifferenceList<RoomDto> differenceList:
                break;
            case DifferenceList<WeekDto> differenceList:
                break;
            case DifferenceList<TimetableLessonDto> differenceList:
                break;
        }
    }
}