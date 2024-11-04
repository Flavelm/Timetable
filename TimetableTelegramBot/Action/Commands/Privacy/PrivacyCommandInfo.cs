using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Action.Commands.Privacy;

public class PrivacyCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "privacy";
    public string Description => "Starts a bot";
    public string Regex => "privacy|приватность";
    public bool IsVisible => false;
    public ReadOnlyCollection<CommandArgument>? Arguments { get; }
}