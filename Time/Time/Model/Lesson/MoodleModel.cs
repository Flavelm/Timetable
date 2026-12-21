using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Dto.Timetable;
using Dto.Types;

namespace Time.Model.Lesson;

public class MoodleModel
{
    public MoodleType Type { get; private set; }
    public string? Note { get; private set; }
    public DateOnly Date { get; private set; }
    public TimeOnly? Time { get; private set; }
    
    public DateTime DateTime => Date.ToDateTime(Time ?? default);  //Date of meeting start or due time
    
    public MoodleDto ToDto()
    {
        return new MoodleDto
        {
            MoodleType = Type,
            Note = Note ?? string.Empty,
            Date = Date.ToString("yyyy-MM-dd"),
            Time = Time?.ToString("HH:mm")
        };
    }

    public void FromDto(MoodleDto dto)
    {
        Type = dto.MoodleType;
        Note = dto.Note;
        Date = DateOnly.Parse(dto.Date);
        Time = string.IsNullOrWhiteSpace(dto.Time) ? null : TimeOnly.Parse(dto.Time);
    }

    public static MoodleModel From(MoodleDto dto)
    {
        var model = new MoodleModel();
        model.FromDto(dto);
        return model;
    }
    
    public static MoodleModel From(string? moodle)
    {
        if (moodle is null)
            throw new ArgumentException("Not valid moodle dto", nameof(moodle));
        MoodleDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<MoodleDto>(moodle, new JsonSerializerOptions());
        }
        catch (JsonException exception)
        {
            throw new AggregateException(new FormatException($"Invalid moodle format: {moodle}"), exception);
        }
        if (dto is null)
            throw new ArgumentException("Not valid moodle dto", nameof(moodle));
        return From(dto);
    }
    
    public static IEnumerable<MoodleModel> FromArray(string? moodle)
    {
        if (moodle is null)
            throw new ArgumentException("Not valid moodle dto", nameof(moodle));
        List<MoodleDto>? dto;
        try
        {
            dto = JsonSerializer.Deserialize<List<MoodleDto>>(moodle, new JsonSerializerOptions());
        }
        catch (JsonException exception)
        {
            throw new AggregateException(new FormatException($"Invalid moodle format: {moodle}"), exception);
        }
        if (dto is null)
            throw new ArgumentException("Not valid moodle dto", nameof(moodle));
        return dto.Select(From).ToArray();
    }
    
    public static string? ToString(params MoodleModel[]? models)
    {
        if (models is null or { Length: <= 0 })
            return null;
        return ToString(models);
    }
    
    public static string? ToString(IEnumerable<MoodleModel>? models)
    {
        if (models is null)
            return null;
        var options = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) }
        };
        return JsonSerializer.Serialize(models.Select(e => e.ToDto()), options);
    }
}
