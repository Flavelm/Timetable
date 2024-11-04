using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Action.Commands;

public class CommandRegistry(
    ILogger<CommandRegistry> logger,
    IServiceScopeFactory scopeFactory)    
{
    private readonly Dictionary<string, ICommandInfo?> _lastMatches = new();
    private readonly List<ICommandInfo> _commands = new();
    
    public ReadOnlyCollection<ICommandInfo> Commands => _commands.AsReadOnly();

    public void AddCommands(params ICommandInfo[] addCommands)
    {
        _commands.AddRange(addCommands);
    }

    public async Task Execute(Message message, UpdateType type)
    {
        if (message.Type != MessageType.Text || message.Text is null)
        {
            logger.LogInformation("Received an unknown message type {}", message.Type);
            return;
        }
        if (_lastMatches.TryGetValue(message.Text, out ICommandInfo? cmd) && cmd is { } ncmd)
        {
            using var scope = scopeFactory.CreateScope();
            ICommandAction action = 
                scope.ServiceProvider.GetRequiredKeyedService<ICommandAction>($"{ncmd.Name}_action");
            UserContext context = 
                scope.ServiceProvider.GetRequiredService<UserContext>();
            try
            {
                
                action.Configure(
                    message, 
                    type,
                    new Lazy<UserSettingsModel?>(() => 
                        message is { From: not null }
                            ? context.UserSettings.FirstOrDefault(e => e.TelegramId == message.From.Id)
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
            string withOutSymbol = message.Text.StartsWith(command.Symbol) ? message.Text.Substring(1) : message.Text;
            if (Regex.IsMatch(withOutSymbol, command.Regex))
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();
                    ICommandAction action =
                        scope.ServiceProvider.GetRequiredKeyedService<ICommandAction>($"{command.Name}_action");
                    UserContext context = 
                        scope.ServiceProvider.GetRequiredService<UserContext>();
                    action.Configure(
                        message,
                        type, 
                        new Lazy<UserSettingsModel?>(() => 
                            message is { From: not null }
                                ? context.UserSettings.FirstOrDefault(e => e.TelegramId == message.From.Id)
                                : null
                        )
                    );
                    await action.ExecuteAsync();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error executing command {} {}", command.Name, ex);
                }
                _lastMatches.Add(message.Text, command);
                return;
            }
        }
    }
}
