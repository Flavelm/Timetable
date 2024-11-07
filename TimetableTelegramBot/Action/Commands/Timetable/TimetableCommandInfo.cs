using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Action.Commands.Timetable;

public class TimetableCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "timetable";
    public string Description => "Show timetable";
    public string Regex => "timetable|расписание";
    public bool IsVisible => true;

    public ReadOnlyCollection<CommandArgument>? Arguments { get; } =
        new(new List<CommandArgument>
        {
            new()
            {
                Name = "dayOfWeek",
                Regex = "dayOfWeek",
                IsRequired = false
            }
        });
}