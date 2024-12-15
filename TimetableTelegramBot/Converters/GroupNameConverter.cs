using System.Text.Json;
using System.Text.Json.Serialization;
using TimetableTelegramBot.Model.Timetable;

namespace TimetableTelegramBot.Converters;

public class GroupNameConverter : JsonConverter<GroupNameModel>
{
    public override GroupNameModel? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return GroupNameModel.Parse(reader.GetString());
    }

    public override void Write(Utf8JsonWriter writer, GroupNameModel value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}