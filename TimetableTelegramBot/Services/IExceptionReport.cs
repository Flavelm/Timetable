namespace TimetableTelegramBot.Services;

public interface IExceptionReport
{
    public Task Report(object exception);
}