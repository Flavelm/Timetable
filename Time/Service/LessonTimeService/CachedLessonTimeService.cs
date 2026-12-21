using System.Text.Json;
using Dto.Timetable;
using Enyim.Caching;
using Microsoft.Extensions.Options;
using Time.Model;
using Time.Model.Lesson;
using Time.Model.Mapper;
using Time.Options;

namespace Time.Service.LessonTimeService;

public class CachedLessonTimeService(
    ILogger<CachedLessonTimeService> logger,
    IOptions<CacheOptions> options,
    [FromKeyedServices("Priority")] ILessonTimeService timeService,
    IMapper<LessonDto, LessonModel> mapper,
    IMapper<LessonTimeDto, LessonTime> timeMapper,
    IMemcachedClient memcached) //Похоже на сложность в тестировании, хрен сделать из этого mock, вынес бы отдельный сервис для кэширования только LessonTime
    : ILessonTimeService, ILessonTimeCache, IDisposable
{
    private string Key(Guid id) => $"{ILessonTimeCache.CachePrefix}:{id}";
    
    public async Task<LessonTime?> GetTimeAsync(LessonModel model)
    {
        model.NormalizeId(mapper);
        // Пробуем из кэша
        var cached = await GetTimeAsync(model.Id);
        if (cached != null)
            return cached;
        
        logger.LogInformation("Cache miss; calling upstream.GetTimeAsync");
        var time = await timeService.GetTimeAsync(model);
        if (time != null)
        {
            var serializable = timeMapper.Convert(time.Value);
            var value = JsonSerializer.Serialize(serializable);
            await memcached.SetAsync(Key(model.Id), value, options.Value.TimeCachePeriod);
        }

        return time;
    }

    public async Task<LessonTime?> GetTimeAsync(Guid modelId)
    {
        var timeAsString = await GetTimeAsStringAsync(modelId);
        if (timeAsString == null)
            return null;

        var dto = JsonSerializer.Deserialize<LessonTimeDto>(timeAsString);
        if (dto == null)
        {
            logger.LogError("GetTimeAsync failed deserialize: {}", timeAsString);
            return null;
        }
        
        return timeMapper.Convert(dto);
    }

    public async Task<string?> GetTimeAsStringAsync(Guid modelId)
    {
        var operation = 
            await memcached.GetAsync<string>(Key(modelId));
        if (!operation.Success)
        {
            if (operation.Exception != null)
            {
                throw operation.Exception;
            }
            return null;
        }

        return operation.Value;
    }

    public Task ClearTimeAsync(Guid[] ids)
    {
        return memcached.RemoveMultiAsync(ids.Select(Key).ToArray());
    }

    public void Dispose()
    {
        memcached.Dispose();
    }
}