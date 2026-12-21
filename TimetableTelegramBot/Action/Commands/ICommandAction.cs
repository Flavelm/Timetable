using Microsoft.Extensions.Logging;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Services;

namespace TimetableTelegramBot.Action.Commands;

public interface ICommandAction : IAction
{
    public void Configure(CommandMessage update, Lazy<UserSettingsModel?> settingsModel, ILogger logger, IExceptionReport report);
}