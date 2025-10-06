using System.Text.Json.Serialization;
using Dto.Converters;
using Dto.Timetable;

namespace Dto.Gateway;

public class LessonDayResponseDto : IDto
{
    //TODO Подумай над тем, что пар не может быть вовсе
    [JsonPropertyName(IDto.TypePropertyName)] 
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DtoType Type => DtoType.LessonDay;
    [JsonPropertyName("date")] public DateOnly Date { get; set; }
    [JsonPropertyName("lessons")] public LessonDto[] Lessons { get; set; }
    [JsonPropertyName("roleName")] public string RoleName { get; set; }
}