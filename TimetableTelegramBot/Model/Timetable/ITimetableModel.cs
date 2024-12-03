using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TimetableTelegramBot.Model.Timetable;

public interface ITimetableModel<out T>
{
    public T ToDto();
}

public static class TimetableModelExtensions
{
    public static string? ToJson<T>(this ITimetableModel<T>? model)
    {
        if (model is null)
            return null;
        return JsonSerializer.Serialize(model.ToDto(), new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
        });
    }
}