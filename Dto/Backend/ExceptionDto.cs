namespace Dto.Backend;

public class ExceptionDto(Exception exception, string serviceName)
{
    public string Type { get; private init; } = exception.GetType().Name;
    public string Message { get; private init; } = exception.Message;
    public string ServiceName { get; private init; } = serviceName;
    public ExceptionDto? Inner { get; private init; } =
        exception.InnerException is not null 
            ? new ExceptionDto(exception.InnerException, serviceName)
            : null;
}