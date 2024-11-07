using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Action.Commands;

public class CommandList(
    ILogger<CommandList> logger,
    IServiceScopeFactory scopeFactory)    
{
    private readonly Dictionary<string, ICommandInfo?> _lastMatches = new();
    private readonly List<ICommandInfo> _commands = new();
    
    public ReadOnlyCollection<ICommandInfo> Commands => _commands.AsReadOnly();

    public void AddCommands(params ICommandInfo[] addCommands)
    {
        _commands.AddRange(addCommands);
    }
    
    public async Task ExecuteAsync(Update update)
    {
        string? messageText = null;
        switch (update)
        {
            case { Message: not null }:
                messageText = update.Message.Text;
                break;
            case { CallbackQuery: not null }:
                messageText = update.CallbackQuery.Data;
                break;
        }
        if (messageText is null)
        {
            logger.LogInformation("Received an unknown message type {}", messageText);
            return;
        }
        if (_lastMatches.TryGetValue(messageText, out ICommandInfo? cmd) && cmd is { } ncmd)
        {
            using var scope = scopeFactory.CreateScope();
            ICommandAction action = 
                scope.ServiceProvider.GetRequiredKeyedService<ICommandAction>($"{ncmd.Name}_command_action");
            UserContext context = 
                scope.ServiceProvider.GetRequiredService<UserContext>();
            try
            {
                CommandMessage? cm = update.ToCommandMessage();
                if (cm == null)
                    return;
                action.Configure(
                    cm, 
                    new Lazy<UserSettingsModel?>(() => 
                        cm.From is not null
                            ? context.UserSettings.FirstOrDefault(e => e.TelegramId == cm.From.Id)
                            : null
                    )
                );
                await action.ExecuteAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error executing command {} {}", ncmd.Name, ex);
            }
            return;
        }
        foreach (ICommandInfo command in _commands)
        {
            string withOutSymbol = messageText.StartsWith(command.Symbol) ? messageText.Substring(1) : messageText;
            if (Regex.IsMatch(withOutSymbol, command.Regex))
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();
                    ICommandAction action =
                        scope.ServiceProvider.GetRequiredKeyedService<ICommandAction>($"{command.Name}_command_action");
                    UserContext context = 
                        scope.ServiceProvider.GetRequiredService<UserContext>();
                    CommandMessage? cm = update.ToCommandMessage();
                    if (cm == null)
                        return;
                    action.Configure(
                        cm,
                        new Lazy<UserSettingsModel?>(() => 
                            cm.From is not null
                                ? context.UserSettings.FirstOrDefault(e => e.TelegramId == cm.From.Id)
                                : null
                        )
                    );
                    await action.ExecuteAsync();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error executing command {} {}", command.Name, ex);
                }
                _lastMatches.Add(messageText, command);
                return;
            }
        }
    }
}
