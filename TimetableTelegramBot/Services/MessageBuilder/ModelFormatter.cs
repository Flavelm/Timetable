using System.Collections;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.Configuration;
using TimetableTelegramBot.Options;

namespace TimetableTelegramBot.Services.MessageBuilder;

public class ModelFormatter(IConfiguration configuration)
{
    public string BuildModel<T>(T instance, ModelFormatOptions formatOptions, Func<PropertiesFormatOptions, bool>? isInvalid = null)
    {
        IConfigurationSection modelsSection = configuration.GetRequiredSection("Model:Format");
        
        Type _tType = instance!.GetType();
        
        List<object?> forFinalFormat = new List<object?>();
        
        foreach (var property in formatOptions.Properties)
        {
            if (isInvalid is not null 
                && isInvalid.Invoke(property))
                continue;
            
            List<object?> forPropertyFormat = new List<object?>();
            foreach (var propertyName in property.Property)
            {
                if (isInvalid is not null
                    && isInvalid.Invoke(property))
                    continue;
                
                PropertyInfo? modelProperty = _tType.GetProperty(propertyName);
                if (modelProperty is null)
                    throw new ArgumentException($"Property {string.Join(' ', property.Property)} not found in {_tType.FullName}");
                
                object? value = modelProperty.GetValue(instance);
                if (value != null)
                {
                    Type valueType = value.GetType();
                    string key = valueType.Name;
                    key = key.EndsWith("[]") ? key.Substring(0, key.Length - 2) : key;
                    ModelFormatOptions? modelFormatOptions = modelsSection
                            .GetSection(key)
                            .Get<ModelFormatOptions>();
                    if (modelFormatOptions != null)
                    {
                        if (!valueType.IsAssignableTo(typeof(IEnumerable)))
                        {
                            value = BuildModel(value, modelFormatOptions);
                        }
                        else
                        {
                            StringBuilder builder = new StringBuilder();
                            foreach (var valueInArr in (IEnumerable)value)
                            {
                                builder.Append(BuildModel(valueInArr, modelFormatOptions));
                            }

                            value = builder.ToString();
                        }
                    }
                    else
                    {
                        value = value.ToString();
                    }
                    if (property.Map != null
                        && value != null
                        && value.ToString() is { } valueStr
                        && property.Map.TryGetValue(valueStr, out var newValue))
                    {
                        value = newValue;
                    }
                }
                    
                forPropertyFormat.Add(value);
            }
            string finalPart = string.Format(property.Format, forPropertyFormat.ToArray());
            forFinalFormat.Add(finalPart);
        }

        object?[] obj = forFinalFormat.ToArray();
        return string.Format(formatOptions.Format, obj);
    }

}