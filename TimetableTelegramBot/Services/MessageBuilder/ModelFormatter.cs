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
                    if (!valueType.IsPrimitive && !valueType.IsAssignableTo(typeof(string)))
                    {
                        if (value is IEnumerable enumerable)
                        {
                            StringBuilder builder = new StringBuilder();
                            foreach (var valueInArr in enumerable)
                            {
                                if (valueInArr != null)
                                {
                                    ModelFormatOptions? valueInFormatOptions = modelsSection
                                        .GetSection(valueInArr.GetType().Name)
                                        .Get<ModelFormatOptions>();
                                    if (valueInFormatOptions != null)
                                        builder.Append(BuildModel(valueInArr, valueInFormatOptions));
                                }
                            }

                            value = builder.ToString();
                        }
                        else
                        {
                            ModelFormatOptions? modelFormatOptions = modelsSection
                                .GetSection(valueType.Name)
                                .Get<ModelFormatOptions>();
                            value = modelFormatOptions != null ? BuildModel(value, modelFormatOptions) : value.ToString();
                        }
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