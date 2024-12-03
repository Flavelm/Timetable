using System.Text.Json;
using TimetableDto.Timetable;
using TimetableDto.Types;

namespace TimetableTelegramBot.Model.Timetable;

public class MoodleModel : ITimetableModel<MoodleDto>
{
    public MoodleType Type { get; private init; }
    public Uri Url { get; private init; }
    public DateOnly Date { get; private init; }
    public TimeOnly? Time { get; private init; }
    
    public DateTime DateTime => Date.ToDateTime(Time ?? default);  //Date of meeting start or due time
    
    public MoodleDto ToDto()
    {
        return new MoodleDto
        {
            Type = Type,
            Url = Url.ToString(),
            Date = Date.ToString("yyyy-MM-dd"),
            Time = Time?.ToString("HH:mm")
        };
    }

    public static MoodleModel From(MoodleDto dto)
    {
        return new MoodleModel
        {
            Type = dto.Type,
            Url = new Uri(dto.Url),
            Date = DateOnly.Parse(dto.Date),
            Time = string.IsNullOrWhiteSpace(dto.Time) ? null : TimeOnly.Parse(dto.Time)
        };
    }
    
    public static MoodleModel From(string? moodle)
    {
        if (moodle is null)
            throw new ArgumentException("Not valid moodle dto", nameof(moodle));
        MoodleDto? dto = JsonSerializer.Deserialize<MoodleDto>(moodle);
        if (dto is null)
            throw new ArgumentException("Not valid moodle dto", nameof(moodle));
        return From(dto);
    }
    
    public static MoodleModel[]? FromArray(string? moodle)
    {
        if (moodle is null)
            throw new ArgumentException("Not valid moodle dto", nameof(moodle));
        List<MoodleDto>? dto = JsonSerializer.Deserialize<List<MoodleDto>>(moodle);
        if (dto is null)
            throw new ArgumentException("Not valid moodle dto", nameof(moodle));
        return dto.Select(From).ToArray();
    }
}
