using System.Net.Http.Json;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableDto.Timetable;
using TimetableTelegramBot.Backend;
using TimetableTelegramBot.Client;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Commands.Timetable;

public class TimetableCommandAction(ITelegramBotClient tg, IBackendResponseCache cache) : ICommandAction
{
    public async Task ExecuteAsync(Message message, UpdateType updateType)
    {
        tg.SendTextMessageAsync(message.Chat.Id, "Эта команда на доработке");
        
        return;
        
        DateOnly now = DateOnly.FromDateTime(DateTime.Now);
        
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Расписание на {now}");

        List<TimetableLessonDto> f = cache.Timetable
            .Where(e => e.GroupId == 416 && DateOnly.Parse(e.Date) == now)
            .ToList();
        f.Sort((e, e1) => e.SerialNumber - e1.SerialNumber);
        
        foreach (var lesson in f)
        {
            sb.AppendLine();
            sb.Append("Предмет: ");
            sb.AppendLine(lesson.SubjectName);
            sb.Append("Преподаватель: ");
            sb.AppendLine(lesson.TeacherName);
            sb.Append("Аудитория: ");
            sb.AppendLine(lesson.RoomName);
            sb.Append("Начинается в ");
            sb.AppendLine(lesson.SerialNumber.ToString());
        }
        
        tg.SendTextMessageAsync(message.Chat.Id, sb.ToString());
    }
}