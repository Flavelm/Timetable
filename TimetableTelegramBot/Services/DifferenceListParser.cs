using System;
using System.Text.Json;
using Dto.Converters;
using Dto.Hook;
using Dto.Source;

namespace TimetableTelegramBot.Services;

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

        throw new JsonException("Unable to determine difference payload type from json.");
    }

    private static bool TryResolveFromArray(JsonElement element, out DtoType dtoType)
    {
        if (element.ValueKind != JsonValueKind.Array)
        {
            dtoType = default;
            return false;
        }

        foreach (var item in element.EnumerateArray())
        {
            if (!item.TryGetProperty(IDto.TypePropertyName, out var typeProperty) ||
                typeProperty.ValueKind != JsonValueKind.String)
                continue;
            if (Enum.TryParse(typeProperty.GetString(), true, out dtoType) && dtoType != DtoType.DifferenceList)
                return true;
        }

        dtoType = default;
        return false;
    }
}
