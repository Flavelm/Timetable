using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using TimetableDto.Timetable;
using TimetableDto.Types;

namespace TimetableTelegramBot.Model.Timetable;

//[Table("Moodle")]
public class MoodleModel : IDtoTransformable<MoodleDto>, IEquatable<MoodleModel>, IBinaryTransformable
{
    [JsonIgnore] public Guid Id { get; private set; } 
    //[JsonIgnore] public ICollection<LessonModel> Lesson { get; private set; }
    public MoodleType Type { get; private set; }
    public string? Url { get; private set; }
    public DateOnly Date { get; private set; }
    public TimeOnly? Time { get; private set; }
    
    public DateTime DateTime => Date.ToDateTime(Time ?? default);  //Date of meeting start or due time
    
    public MoodleDto ToDto()
    {
        return new MoodleDto
        {
            Type = Type,
            Url = Url ?? string.Empty,
            Date = Date.ToString("yyyy-MM-dd"),
            Time = Time?.ToString("HH:mm")
        };
    }

    public void FromDto(MoodleDto dto)
    {
        Type = dto.Type;
        Url = dto.Url;
        Date = DateOnly.Parse(dto.Date);
        Time = string.IsNullOrWhiteSpace(dto.Time) ? null : TimeOnly.Parse(dto.Time);

        Id = this.ComputeId();
    }

    public static MoodleModel From(MoodleDto dto)
    {
        var model = Uri.IsWellFormedUriString(dto.Url, UriKind.RelativeOrAbsolute) 
            ? new MoodleModel() 
            : new NoteMoodleModel();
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

    public bool Equals(MoodleModel? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Type == other.Type 
               && Url == other.Url 
               && Date.Equals(other.Date) 
               && Nullable.Equals(Time, other.Time);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((MoodleModel)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine((int)Type, Url, Date, Time);
    }

    public void WriteTo(BinaryWriter writer)
    {
        writer.Write((int)Type);
        if (Url != null) writer.Write(Url);
        writer.Write(Date.ToString("d", CultureInfo.InvariantCulture));
        if (Time != null) writer.Write(Time.Value.ToString("t", CultureInfo.InvariantCulture));
    }
}
