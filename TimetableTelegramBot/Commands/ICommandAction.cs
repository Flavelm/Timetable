using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace TimetableTelegramBot.Commands;

public interface ICommandAction
{
    Task ExecuteAsync(Message message, UpdateType updateType);
}