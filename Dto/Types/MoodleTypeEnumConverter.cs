using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dto.Types;

public class MoodleTypeEnumConverter : JsonConverter<MoodleType>
{
    public override MoodleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? value = reader.GetString();
        switch (value)
        {
            case null: return MoodleType.Unknown;
            case "resource": return MoodleType.Resource;
            case "task": return MoodleType.Task;
            case "meeting": return MoodleType.Meeting;
            case "meeting_record": return MoodleType.MeetingRecord;
            default:
                if (Enum.TryParse<MoodleType>(value, out var moodleType))
                    return moodleType;
                return MoodleType.Unknown;
        }
    }

    public override void Write(Utf8JsonWriter writer, MoodleType value, JsonSerializerOptions options)
    {
        if (value == MoodleType.Unknown)
        {
            writer.WriteNullValue();
            return;
        }
        writer.WriteStringValue(value.ToString());
    }
}