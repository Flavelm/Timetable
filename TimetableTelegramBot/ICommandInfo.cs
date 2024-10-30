using Telegram.Bot.Types;

namespace TimetableTelegramBot;

public interface ICommandInfo
{
    public string Symbol { get; }
    public string Name { get; }
    public string Description { get; }
    public string Regex { get; }
    
    public BotCommand AsBotCommand => new()
    {
        Command = Name,
        Description = Description
    };
}