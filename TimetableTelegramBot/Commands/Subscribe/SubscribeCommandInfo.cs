namespace TimetableTelegramBot.Commands.Subscribe;

public class SubscribeCommandInfo : ICommandInfo
{
    public string Symbol => "/";
    public string Name => "subscribe";
    public string Description => "Subscribe to a timetable";
    public string Regex => "subscribe";
}