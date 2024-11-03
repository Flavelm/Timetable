using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Commands.About;

public class AboutCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "about";
    public string Description => "Starts a bot";
    public string Regex => "about|оботе";
    public bool IsVisible => true;
    public ReadOnlyCollection<CommandArgument>? Arguments { get; }
}