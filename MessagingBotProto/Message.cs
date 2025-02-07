using MessagingBotProto.MessageContent;

namespace MessagingBotProto;

public class Message
{
    public required Guid Id { get; init; }
    public required Chat Chat { get; init; }
    public required User From { get; init; }
    //Can be one each type of content
    public required IEnumerable<IContent> Contents { get; set; }
}

public class Chat
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
}

public class User
{
    public required Guid Id { get; init; }
    public required string Username { get; init; }
    public string? FirstName { get; init; }
    public string? SecondName { get; init; }
}