using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Telegram.Bot.Types;
using TimetableTelegramBot.Contexts;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Options;
using TimetableTelegramBot.Services;
using TimetableTelegramBot.Telegram;

namespace TimetableTelegramBot.Action.Commands;

public class CommandActionExecutor(
    ILogger<CommandActionExecutor> logger,
    IOptions<List<CommandTemplate>> templates,
    TelegramUserNotifier userNotifier,
    IServiceScopeFactory scopeFactory, 
    IExceptionReport report)    
{
    private readonly Dictionary<string, string> _lastTemplateMatches = new();
    private readonly Dictionary<string, CommandInfo?> _lastMatches = new();
    private readonly List<CommandInfo> _commands = new();
    
    public ReadOnlyCollection<CommandInfo> Commands => _commands.AsReadOnly();

    public void AddCommands(params CommandInfo[] addCommands)
    {
        _commands.AddRange(addCommands);
    }

    private async Task ExecuteActionAsync(Update update, CommandInfo command)
    {
        using var scope = scopeFactory.CreateScope();
        ICommandAction action = 
            scope.ServiceProvider.GetRequiredKeyedService<ICommandAction>($"{command.Action}_command_action");
        UserContext context = 
            scope.ServiceProvider.GetRequiredService<UserContext>();
        try
        {
            CommandMessage? cm = update.ToCommandMessage();
            if (cm == null)
                return;
            Stopwatch stopwatch = new();
            stopwatch.Start();
            logger.LogInformation("Configure action {}", action.GetType().Name);
            action.Configure(
                cm, 
                new Lazy<UserSettingsModel?>(() => 
                    cm.From is not null
                        ? context.Profile
                            .Include(e => e.Settings)
                            .Where(e => e.Type == ProfileType.Telegram)
                            .Where(e => ((TelegramProfileModel)e).ProfileId == cm.From.Id)
                            .Select(e => e.Settings)
                            .FirstOrDefault()
                        : null
                ),
                logger,
                report
            );
            if (cm.From is { Username: not null })
            {
                logger.LogInformation("Execute action {ActionName} by {Username} ({Id})",
                    action.GetType().Name,
                    cm.From.Username,
                    cm.From.Id);
            }
            else
            {
                logger.LogInformation("Execute action {ActionName} by {Username} ({Id})",
                    action.GetType().Name,
                    "(username not found)",
                    "id not found");
            }
            await action.ExecuteAsync();
            stopwatch.Stop();
            logger.LogInformation("Action {ActionName} finished in {ElapsedMilliseconds} milliseconds", action.GetType().Name, stopwatch.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while executing command {CommandName} {Exception}", command.Name, ex);
            await userNotifier.NotifyAdminsAsync($"Error while executing command {command.Name} {ex.Message}");
        }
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

        string? cacheTemplateKey = messageText;
        if (_lastTemplateMatches.TryGetValue(cacheTemplateKey, out var replace))
            messageText = replace;
        else 
            foreach (var template in templates.Value)
                if (Regex.IsMatch(cacheTemplateKey, template.FromRegex))
                    _lastTemplateMatches.TryAdd(cacheTemplateKey, messageText = template.To);

        string? cacheKey = messageText.Split(" ").FirstOrDefault();
        if (cacheKey is null)
            throw new UnreachableException("Key for command cache is null");
        
        switch (update)
        {
            case { Message: not null }:
                update.Message.Text = messageText;
                break;
            case { CallbackQuery: not null }:
                update.CallbackQuery.Data = messageText;
                break;
        }
        
        if (_lastMatches.TryGetValue(cacheKey, out CommandInfo? cmd) && cmd is { } ncmd)
        {
            await ExecuteActionAsync(update, ncmd);
            return;
        }
        foreach (CommandInfo command in _commands)
        {
            string? withOutSymbol = (messageText.StartsWith(command.Symbol) ? messageText.Substring(1) : messageText).Split(' ').FirstOrDefault();
            if (withOutSymbol == null)
                throw new UnreachableException();
            if (Regex.IsMatch(withOutSymbol, command.Regex))
            {
                await ExecuteActionAsync(update, command);
                _lastMatches.Add(cacheKey, command);
                return;
            }
        }
    }
}
