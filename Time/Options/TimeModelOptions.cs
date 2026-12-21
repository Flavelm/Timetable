namespace Time.Options;

public class TimeModelOptions
{
    /// <summary>
    /// Offset from server system time
    /// </summary>
    public string? ServerTimeOffset { get; set; }
    /// <summary>
    /// Bell schedule by day of the week
    /// </summary>
    /// <remarks>
    /// Key:
    /// <see cref="DayOfWeek"/>
    /// <br/>
    /// Key:
    /// <see cref="Dto.Timetable.LessonDto.OrdinalNumber"/>
    /// <br/>
    /// Value: <see cref="LessonTimeOptions"/>  
    /// </remarks>
    public Dictionary<string, Dictionary<string, LessonTimeOptions>> DayOfWeekLessonTime { get; set; }
    /// <summary>
    /// Bell schedule if <see cref="DayOfWeekLessonTime"/> not specified
    /// </summary>
    /// <remarks>
    /// Key:
    /// <see cref="Dto.Timetable.LessonDto.OrdinalNumber"/>
    /// <br/>
    /// Value: <see cref="LessonTimeOptions"/>  
    /// </remarks>
    public Dictionary<string, LessonTimeOptions> DefaultDayOfWeek { get; set; }
}

public class LessonTimeOptions
{
    /// <summary>
    /// What <see cref="TimeOnly"/> does the <see cref="Dto.Timetable.LessonDto"/> start?
    /// </summary>
    public string From { get; set; }
    /// <summary>
    /// What <see cref="TimeOnly"/> does the <see cref="Dto.Timetable.LessonDto"/> last?
    /// </summary>
    public string To { get; set; }
}


