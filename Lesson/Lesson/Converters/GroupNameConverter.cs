using System.Text.Json;
using System.Text.Json.Serialization;
using Lesson.Model.Lesson;

namespace Lesson.Converters;

public class GroupNameConverter : JsonConverter<GroupName>
{
    public override GroupName? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return GroupName.Parse(reader.GetString());
    }

    public override void Write(Utf8JsonWriter writer, GroupName value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}