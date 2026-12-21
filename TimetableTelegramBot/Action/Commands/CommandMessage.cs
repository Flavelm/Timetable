using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Action.Commands;

public class CommandMessage
{
    public required UpdateType SourceType { get; init; }
    public required int Id { get; init; }
    public string? QueryId { get; init; }
    public required Chat? Chat { get; init; }
    public required User? From { get; init; }
    public required string? Text { get; init; }
}

public static class MessageExtensions
{
    public static CommandMessage? ToCommandMessage(this Update update)
    {
        switch (update)
        {
            case { Message: not null } message:
                return message.Message.ToCommandMessage();
            case { CallbackQuery: not null } message:
                return message.CallbackQuery.ToCommandMessage();
            default:
                return null;
        }
    }
    
    public static CommandMessage ToCommandMessage(this Message message)
    {
        return new()
        {
            SourceType = UpdateType.Message,
            Id = message.MessageId,
            Chat = message.Chat,
            From = message.From,
            Text = message.Text
        };
    }
    
    public static CommandMessage ToCommandMessage(this CallbackQuery query)
    {
        return new()
        {
            SourceType = UpdateType.CallbackQuery,
            Id = query.Message.MessageId,
            QueryId = query.Id,
            Chat = query.Message.Chat,
            From = query.From,
            Text = query.Data
        };
    }
    
    public static TelegramProfileModel ToProfile(this User user)
    {
        return new TelegramProfileModel
        {
            CreatedTimestamp = DateTime.UtcNow,
            ProfileId = user.Id,
            Username = user.Username,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }
}

