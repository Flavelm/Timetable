using Microsoft.Extensions.Configuration;

namespace TimetableTelegramBot.Services.MessageBuilder;

public class TextBuilder(IConfiguration configuration, string path) //Idk, may be in the future
{
    public string Append<T, E>(T instance, params E[] conditionalValues) where E : Enum
    {
        Type type = typeof(T);
        foreach (var propertyOfType in type.GetProperties())
        {
            
        }

        return null;
    }
}