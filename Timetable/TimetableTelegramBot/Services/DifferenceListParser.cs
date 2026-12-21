using System.Text.Json;
using Dto.Converters;
using Dto.Delta;
using Dto.Source;

namespace TimetableTelegramBot.Services;

//TODO: Delete, violates Dto package conversion
public static class DifferenceListParser
{
    public static (DifferenceList<IDto> Difference, DtoType Type) Parse(JsonElement element)
    {
        DtoType dtoType = ResolveDtoType(element);
        DifferenceList<IDto> difference = dtoType switch
        {
            DtoType.SourceLesson => JsonSerializer.Deserialize<DifferenceList<LessonDto>>(element.GetRawText())!.Cast<IDto>(),
            DtoType.SourceGroup => JsonSerializer.Deserialize<DifferenceList<GroupDto>>(element.GetRawText())!.Cast<IDto>(),
            DtoType.SourceTeacher => JsonSerializer.Deserialize<DifferenceList<TeacherDto>>(element.GetRawText())!.Cast<IDto>(),
            DtoType.SourceRoom => JsonSerializer.Deserialize<DifferenceList<RoomDto>>(element.GetRawText())!.Cast<IDto>(),
            DtoType.SourceWeek => JsonSerializer.Deserialize<DifferenceList<WeekDto>>(element.GetRawText())!.Cast<IDto>(),
            _ => throw new NotSupportedException($"Unsupported difference payload type {dtoType}")
        };
        return (difference, dtoType);
    }

    private static DtoType ResolveDtoType(JsonElement element)
    {
        if (!element.TryGetProperty("added", out var added))
            added = default;
        if (!element.TryGetProperty("removed", out var removed))
            removed = default;

        if (TryResolveFromArray(added, out var dtoType) || TryResolveFromArray(removed, out dtoType))
            return dtoType;

        return DtoType.SourceLesson;
    }

    private static bool TryResolveFromArray(JsonElement element, out DtoType dtoType)
    {
        dtoType = default;
        if (element.ValueKind != JsonValueKind.Array) return false;

        foreach (var item in element.EnumerateArray())
        {
            if (item.TryGetProperty(IDto.TypePropertyName, out var typeProp))
            {
                // Обработка чисел (самый частый случай для Enum в JSON)
                if (typeProp.ValueKind == JsonValueKind.Number && typeProp.TryGetInt32(out int val))
                {
                    dtoType = (DtoType)val;
                    if (dtoType != DtoType.DifferenceList) return true;
                }
                // Обработка строк
                if (typeProp.ValueKind == JsonValueKind.String && 
                    Enum.TryParse(typeProp.GetString(), true, out dtoType))
                {
                    if (dtoType != DtoType.DifferenceList) return true;
                }
            }
        }
        return false;
    }
}
