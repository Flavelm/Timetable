using System.Net.Http.Json;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableDto.Timetable;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Commands.Timetable;

public class TimetableCommandAction(TgBotHolder tg) : ICommandAction
{
    public async Task ExecuteAsync(Message message, UpdateType updateType)
    {
        HttpClient client = new HttpClient()
        {
            Timeout = TimeSpan.FromSeconds(5)
        };
        var resp = client.Send(new HttpRequestMessage()
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri("http://127.0.0.1:5184/Timetable"),
            Headers = { { "ApiKey", "1" } }
        });

        if (!resp.IsSuccessStatusCode)
            throw new Exception();
            
        List<TimetableLessonDto> respObj = await resp.Content.ReadFromJsonAsync<List<TimetableLessonDto>>();

        DateOnly now = DateOnly.FromDateTime(DateTime.Now);
        
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Расписание на {now}");

        List<TimetableLessonDto> f = respObj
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
        
        tg.Client.SendTextMessageAsync(message.Chat.Id, sb.ToString());
    }
}