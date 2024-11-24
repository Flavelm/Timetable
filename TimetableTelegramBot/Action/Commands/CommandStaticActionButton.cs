namespace TimetableTelegramBot.Action.Commands;

public class CommandStaticActionButton
{
    public string Symbol { get; set; }
    public string Command { get; set; }
    public string DisplayText { get; set; }
    public Dictionary<string, string>? Arguments { get; set; }
}