using System.Text.Json;

namespace Dto.Converters;

public static class SerializerOptions
{
    public static void ApplyDtoOptions(this JsonSerializerOptions options)
    {
        if (options is null)
            throw new ArgumentNullException(nameof(options));
        
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    }
}