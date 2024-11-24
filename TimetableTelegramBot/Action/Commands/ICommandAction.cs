using System;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Action.Commands;

public interface ICommandAction : IAction
{
    public void Configure(CommandMessage update, Lazy<UserSettingsModel?> settingsModel);
}