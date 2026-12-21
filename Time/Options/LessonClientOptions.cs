namespace Time.Options;

public class LessonClientOptions : ClientOptions
{
    /// <summary>
    /// Включен ли клиент для первого сбора времени
    /// </summary>
    public bool Enabled { get; set; }
    /// <summary>
    /// An endpoint that returns a list of all current <see cref="Dto.Timetable.LessonDto"/>
    /// </summary>
    public Uri LessonUrl { get; set; }
    /// <summary>
    /// ApiKey header value
    /// </summary>
    public string ApiKey { get; set; }
}
