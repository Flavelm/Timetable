namespace Time.Options;

public class TimetableClientOptions : ClientOptions
{
    /// <summary>
    /// Link to the JS script for determining the time
    /// </summary>
    public string? ScriptUrl { get; set; }
    /// <summary>
    /// Update once at the specified time
    /// </summary>
    public TimeSpan? UpdatePeriod { get; set; }
}