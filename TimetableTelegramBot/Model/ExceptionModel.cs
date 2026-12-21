namespace TimetableTelegramBot.Model;

public class ExceptionModel(Exception exception)
{
    public string Type { get; private init; } = exception.GetType().Name;
    public string Message { get; private init; } = exception.Message;
    public ExceptionModel? Inner { get; private init; } =
        exception.InnerException is not null 
            ? new ExceptionModel(exception.InnerException)
            : null;
}