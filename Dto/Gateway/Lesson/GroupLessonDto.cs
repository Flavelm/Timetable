using System.Text.Json.Serialization;
using Dto.Converters;
using Dto.Timetable;

namespace Dto.Gateway.Lesson;

/// <summary>
///  Presents a lesson for the group
/// </summary>
public class GroupLessonDto : LessonDto
{
    [JsonPropertyName(IDto.TypePropertyName)] public override DtoType Type => DtoType.GroupLesson;
}