using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Dto.Converters;

public interface IDtoConverter; //all inheritors MUST implement JsonConverter

public class DtoConverter<TDto, TModel>(
    DtoMapper<TDto, TModel> mapper
    ) : JsonConverter<TModel>, IDtoConverter where TDto : IDto
{
    private const string LegacyPropertyName = "$type";

    public override bool CanConvert(Type typeToConvert) => typeToConvert == mapper.OfTModel;
    
    public override TModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        JsonElement element;
        if (!root.TryGetProperty(IDto.TypePropertyName, out element)
            && !root.TryGetProperty(LegacyPropertyName, out element))
            throw new JsonException($"Missing '{IDto.TypePropertyName}' property in DTO");

        string dtoTypeAsString;
        if (element.ValueKind == JsonValueKind.String)
            dtoTypeAsString = element.GetString() ?? throw new JsonException("String? What?");
        else
            dtoTypeAsString = element.GetInt32().ToString();

        dtoTypeAsString = dtoTypeAsString == "Timetable" ? "Lesson" : dtoTypeAsString;
        dtoTypeAsString = dtoTypeAsString == "4" ? "Lesson" : dtoTypeAsString;
        
        if (!Enum.TryParse<DtoType>(dtoTypeAsString, out var dtoType))
            throw new JsonException($"Unknown DtoType: {element.GetString()}");

        if (IDto.Dtos[dtoType] != mapper.OfTDto)
            throw new JsonException("Mapper dto and type field not equals");
        
        var dto = (TDto)root.Deserialize(mapper.OfTDto, options)!;
        return mapper.Convert(dto);
    }

    public override void Write(Utf8JsonWriter writer, TModel value, JsonSerializerOptions options)
    {
        var dto = mapper.ConvertBack(value);
        
        writer.WriteStartObject();
        
        writer.WriteString(IDto.TypePropertyName, dto.Type.ToString());

        foreach (var prop in dto.GetType().GetProperties())
        {
            if (prop.Name == nameof(IDto.Type)) continue;

            var valueObj = prop.GetValue(dto);
            var propName = prop.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? prop.Name;

            writer.WritePropertyName(propName);
            JsonSerializer.Serialize(writer, valueObj, valueObj?.GetType() ?? typeof(object), options);
        }

        writer.WriteEndObject();
    }
}