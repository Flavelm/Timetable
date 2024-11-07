using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Action.Commands.About;

public class AboutCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "about";
    public string Description => "Sends a description of the bot";
    public string Regex => "about|оботе";
    public bool IsVisible => true;
    public ReadOnlyCollection<CommandArgument>? Arguments { get; }
}