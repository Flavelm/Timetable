namespace MessagingBotProto.MessageContent;

public class ButtonsContent : IContent
{
    public IEnumerable<IEnumerable<Button>> Button { get; init; }
}

public class Button
{
    public string DisplayText { get; init; }
    public string Callback { get; init; }
}