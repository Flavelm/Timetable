using System.Text.Json.Serialization;
using Dto.Converters;
using Dto.Timetable;

namespace Dto.Gateway.Lesson;

/// <summary>
///  Presents a lesson for the room
/// </summary>
public class RoomLessonDto : LessonDto
{
    [JsonPropertyName(IDto.TypePropertyName)] public override DtoType Type => DtoType.RoomLesson;
}