using System.Collections.Generic;
using Telegram.Bot.Types;

namespace TimetableTelegramBot.Action.Commands;

public class CommandInfo
{
    public string Action { get; set; }
    public string Symbol { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Regex { get; set; }
    public bool IsVisible { get; set; }
    public IList<CommandArgument>? Arguments { get; set; }
    public IList<IList<CommandActionButton>>? StaticButtons { get; set; }
    
    public BotCommand AsBotCommand => new()
    {
        Command = Name,
        Description = Description
    };
}
