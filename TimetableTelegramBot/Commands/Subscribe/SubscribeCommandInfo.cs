using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Commands.Subscribe;

public class SubscribeCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "subscribe";
    public string Description => "Subscribe to a timetable";
    public string Regex => "subscribe";
    
    public ReadOnlyCollection<CommandArgument> Arguments => new(
        [
            new()
            {
                Name = "group",
                IsRequired = false
            },
            new()
            {
                Name = "teacher",
                IsRequired = false
            },
            new()
            {
                Name = "room",
                IsRequired = false
            }
        ]
    );
}