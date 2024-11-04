using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Action.Commands.Subscribe;

public class SubscribeCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "subscribe";
    public string Description => "Subscribe to a timetable";
    public string Regex => "subscribe|подписаться";
    public bool IsVisible => true;
    
    public ReadOnlyCollection<CommandArgument> Arguments { get; }
}