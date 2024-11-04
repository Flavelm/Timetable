using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Action.Commands.Start;

public class StartCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "start";
    public string Description => "Starts a bot";
    public string Regex => "start|начать";
    public bool IsVisible => true;
    public ReadOnlyCollection<CommandArgument>? Arguments { get; }
}