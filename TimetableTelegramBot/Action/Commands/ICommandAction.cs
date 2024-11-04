using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Action.Commands;

public interface ICommandAction
{
    public void Configure(Message message, UpdateType updateType, Lazy<UserSettingsModel?> settingsModel);
    Task ExecuteAsync();
}