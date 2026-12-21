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
                throw new JsonException($"Unknown MoodleType: {value}");
        }
    }

    public override void Write(Utf8JsonWriter writer, MoodleType value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case MoodleType.Unknown: writer.WriteNullValue(); break;
            case MoodleType.Resource: writer.WriteStringValue("resource"); break;
            case MoodleType.Task: writer.WriteStringValue("task"); break;
            case MoodleType.Meeting: writer.WriteStringValue("meeting"); break;
            case MoodleType.MeetingRecord: writer.WriteStringValue("meeting_record"); break;
            default:
                throw new JsonException($"Unknown MoodleType: {value}");
        }
    }
}