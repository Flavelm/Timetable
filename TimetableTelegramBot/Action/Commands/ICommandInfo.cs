using System.Collections.ObjectModel;
using Telegram.Bot.Types;

namespace TimetableTelegramBot.Action.Commands;

public interface ICommandInfo
{
    public string Symbol { get; }
    public string Name { get; }
    public string Description { get; }
    public string Regex { get; }
    public bool IsVisible { get; }
    public ReadOnlyCollection<CommandArgument>? Arguments { get; }
    
    public BotCommand AsBotCommand => new()
    {
        Command = Name,
        Description = Description
    };
}