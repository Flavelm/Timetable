using System.Text.Json;
using System.Text.Json.Serialization;
using TimetableHookApi.JsonConverters;

namespace TimetableHookApi.Services;

public class JsonSerializerOptionsHolder : IJsonSerializerOptions
{
    private static readonly List<JsonConverter> Converters = 
    [
        new TimetableModelConverter(),
        new GroupModelConverter(),
        new TeacherModelConverter(),
        new RoomModelConverter(),
        new WeekModelConverter(),
        new LessonModelConverter(),
        new TimetableClientFilterModelConverter(),
        new MetaClientFilterModelConverter(),
        new DifferenceListConverter(),
        new JsonStringEnumConverter()
    ];
    
    public JsonSerializerOptions Options { get; } = new()
    {
        Converters = {
            new TimetableModelConverter(),
            new GroupModelConverter(),
            new TeacherModelConverter(),
            new RoomModelConverter(),
            new WeekModelConverter(),
            new LessonModelConverter(),
            new TimetableClientFilterModelConverter(),
            new MetaClientFilterModelConverter(),
            new DifferenceListConverter(),
            new JsonStringEnumConverter()
        },
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public void AppendTo(JsonSerializerOptions options)
    {
        foreach (var converter in Converters)
            options.Converters.Add(converter);
        options.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
    }
}