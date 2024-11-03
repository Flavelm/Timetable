using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Commands.Subscribe;

public class SubscribeCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "subscribe";
    public string Description => "Subscribe to a timetable";
    public string Regex => "subscribe|подписаться";
    public bool IsVisible => true;
    
    public ReadOnlyCollection<CommandArgument> Arguments => new(
        [
            new()
            {
                Name = "group",
                Regex = @"group|группа",
                IsRequired = false
            },
            new()
            {
                Name = "teacher",
                Regex = @"teacher|преподаватель",
                IsRequired = false
            },
            new()
            {
                Name = "room",
                Regex = @"room|аудитория",
                IsRequired = false
            }
        ]
    );
}