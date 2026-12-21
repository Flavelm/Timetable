using Time.Model;

namespace Time.Service;

public interface ILessonTimeCache
{
    internal const string CachePrefix = "lesson_time";
    //Если это кэш, то может и строку отдавать, а не объект?
    public Task<LessonTime?> GetTimeAsync(Guid modelId);
    public Task<string?> GetTimeAsStringAsync(Guid modelId);
    public Task ClearTimeAsync(Guid[] id);
}