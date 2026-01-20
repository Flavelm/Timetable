using System.Collections;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.Configuration;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Services.MessageBuilder;

public class ModelFormatter(IConfiguration configuration)
{
    /// <summary>
    /// Main entry point.
    /// Logic:
    /// 1. If List -> Process elements.
    /// 2. If Config exists -> Format according to config.
    /// 3. Otherwise -> Return raw object (pass to string.Format).
    /// </summary>
    public string? BuildModel(object? instance, Func<PropertiesFormatOptions, bool>? isInvalid = null)
    {
        if (instance == null) return null;

        // 1. Handle Lists (Exception to the "no type guessing" rule)
        // We exclude string because it is IEnumerable<char>, but usually treated as a scalar value.
        if (instance is IEnumerable collection and not string)
        {
            return ProcessCollection(collection);
        }

        Type type = instance.GetType();

        // 2. Search in Options
        ModelFormatOptions? formatOptions = GetFormatOptions(type);

        // 3. If found -> Assemble according to format
        if (formatOptions != null)
        {
            return ProcessConfiguredObject(instance, type, formatOptions, isInvalid);
        }

        // 4. If NOT found -> Pass the object further as is
        // This allows string.Format to handle primitives or types without explicit config.
        return $"{instance}";
    }

    /// <summary>
    /// Handles the object assembly based on the retrieved configuration.
    /// </summary>
    private string ProcessConfiguredObject(object instance, Type type, ModelFormatOptions options, Func<PropertiesFormatOptions, bool>? isInvalid)
    {
        var formattedParts = new List<object?>();

        foreach (var propertyBatch in options.Properties)
        {
            // Skip if invalid based on the predicate
            if (isInvalid != null && isInvalid(propertyBatch))
                continue;

            var batchValues = new List<object?>();

            foreach (var propertyName in propertyBatch.Property)
            {
                object? value = ExtractAndProcessValue(instance, type, propertyName, propertyBatch.Map);
                batchValues.Add(value);
            }

            // Call string.Format for the fields (batch)
            // We pass raw objects, so if format is "{0:N2}", it works on the raw number.
            string formattedBatch = string.Format(propertyBatch.Format, batchValues.ToArray());
            formattedParts.Add(formattedBatch);
        }

        // Call string.Format for the final object
        return string.Format(options.Format, formattedParts.ToArray());
    }

    /// <summary>
    /// Extracts value via Reflection, applies recursion, and handles Mapping.
    /// </summary>
    private object? ExtractAndProcessValue(object instance, Type type, string propertyName, Dictionary<string, string>? map)
    {
        PropertyInfo? propInfo = type.GetProperty(propertyName);
        if (propInfo == null)
        {
            // Error handling: Property name from config does not exist in class
            throw new ArgumentException($"Property '{propertyName}' not found in type '{type.FullName}'");
        }

        object? rawValue = propInfo.GetValue(instance);

        // Recursive call:
        // If rawValue has a config, it returns a formatted string.
        // If not, it returns the raw object.
        object? processedValue = BuildModel(rawValue);

        // Apply Mapping if defined
        if (processedValue != null && map != null)
        {
            // We use ToString() only to look up the key in the dictionary
            string lookupKey = processedValue.ToString() ?? string.Empty;
            
            if (map.TryGetValue(lookupKey, out var mappedValue))
            {
                return mappedValue;
            }
        }

        return processedValue;
    }

    /// <summary>
    /// Iterates through a collection and formats its items.
    /// </summary>
    private string ProcessCollection(IEnumerable collection)
    {
        StringBuilder builder = new StringBuilder();
        foreach (var item in collection)
        {
            if (item != null)
            {
                // Recursive call for item
                object? result = BuildModel(item);
                if (result != null)
                {
                    builder.Append(result);
                }
            }
        }
        return builder.ToString();
    }

    private ModelFormatOptions? GetFormatOptions(Type type)
    {
        var section = configuration.GetSection($"Model:Format:{type.Name}");
        return section.Exists() ? section.Get<ModelFormatOptions>() : null;
    }
}