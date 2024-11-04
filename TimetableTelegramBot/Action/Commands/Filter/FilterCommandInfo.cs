using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Action.Commands.Filter;

public class FilterCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "filter";
    public string Description => "Set filters on notifications";
    public string Regex => "filter|фильтр";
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