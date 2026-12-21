using Delta.Client;
using Delta.Models;
using Delta.Options;
using Dto.Converters;
using Dto.Delta;
using Dto.Timetable;
using Microsoft.Extensions.Options;

namespace Delta.Services;

public class ChangeCollector(
    ILogger<ChangeCollector> logger,
    [FromKeyedServices("Source")] ITimetableClient sourceClient,
    [FromKeyedServices("State")] ITimetableClient stateClient,
    IHookClient hookClient,
    IComparisonService comparisonService,
    IOptions<CollectorOptions> options
) : IChangeCollector
{
    public async Task Collect(TimetableClientFilter? clientFilter = null, CancellationToken cancellationToken = default)
    {
        if (clientFilter != null)
        {
            await CollectByFilter(clientFilter, cancellationToken);
            return;
        }

        await CollectFull(cancellationToken);
    }

    private async Task CollectByFilter(TimetableClientFilter filter, CancellationToken cancellationToken)
    {
        var comparison = await CollectInternal(filter, cancellationToken);
        await SendChangesSafely(comparison.Difference, cancellationToken);
    }

    private async Task CollectFull(CancellationToken cancellationToken)
    {
        var groupsComparison = await comparisonService.CompareAsync(
            await sourceClient.ReceiveGroups(cancellationToken),
            await stateClient.ReceiveGroups(cancellationToken),
            e => e != null ? new Hash.Group(e) : null,
            e => e.Dto,
            cancellationToken);

        var weeksComparison = await comparisonService.CompareAsync(
            await sourceClient.ReceiveWeeks(cancellationToken),
            await stateClient.ReceiveWeeks(cancellationToken),
            e => e != null ? new Hash.Week(e) : null,
            e => e.Dto,
            cancellationToken);

        if (!groupsComparison.NewList.Any() || !weeksComparison.NewList.Any())
        {
            logger.LogInformation("No new groups or weeks. Skipping full collection.");
            return;
        }
        
        var recentWeeks = weeksComparison.NewList
            .Select(w => new DateRangeModel(w))
            .OrderByDescending(w => w.StartDate.DayNumber)
            .Take(options.Value.WeeksCheckCount)
            .ToList();

        if (recentWeeks.Count == 0)
        {
            logger.LogWarning("Список recentWeeks пуст. Проверьте конфигурацию Collector:WeeksCheckCount.");
            return;
        }

        var dateRange = recentWeeks.Aggregate((acc, next) => acc.Extend(next));
        var filter = TimetableClientFilter.ByGroup(
            groupsComparison.NewList.Select(g => g.Id).ToArray(),
            dateRange);

        var lessonComparison = await CollectInternal(filter, cancellationToken);

        Task[] sends =
        [
            SendChangesSafely(groupsComparison.Difference, cancellationToken),
            SendChangesSafely(weeksComparison.Difference, cancellationToken),
            SendChangesSafely(lessonComparison.Difference, cancellationToken),
        ];

        await Task.WhenAll(sends);
        
        var teacherComparison = await Compare<TeacherDto, Hash.Teacher>(
            sourceClient.ReceiveTeachers(cancellationToken),
            stateClient.ReceiveTeachers(cancellationToken),
            e => e != null ? new Hash.Teacher(e) : null,
            e => e.Dto,
            cancellationToken);

        var roomComparison = await Compare<RoomDto, Hash.Room>(
            sourceClient.ReceiveRooms(cancellationToken),
            stateClient.ReceiveRooms(cancellationToken),
            e => e != null ? new Hash.Room(e) : null,
            e => e.Dto,
            cancellationToken);
        
        sends =
        [
            SendChangesSafely(teacherComparison.Difference, cancellationToken),
            SendChangesSafely(roomComparison.Difference, cancellationToken)
        ];

        await Task.WhenAll(sends);
        
        logger.LogInformation("Full collection completed.");
    }

    private async Task<ComparisonResult<LessonDto>> CollectInternal(TimetableClientFilter filter, CancellationToken cancellationToken)
    {
        return await comparisonService.CompareAsync(
            await sourceClient.ReceiveTimetableBy(filter, cancellationToken),
            await stateClient.ReceiveTimetableBy(filter, cancellationToken),
            e => e != null ? new Hash.Lesson(e) : null,
            e => e.Dto,
            cancellationToken);
    }
    
    private async Task<ComparisonResult<T>> Compare<T, TH>(
        Task<IAsyncEnumerable<T?>> newItemsTask,
        Task<IAsyncEnumerable<T?>> oldItemsTask,
        Func<T?, TH?> keySelector,
        Func<TH, T> dtoSelector,
        CancellationToken cancellationToken)
        where T : IDto
        where TH : IEquatable<TH>
    {
        var newItems = await newItemsTask;
        var oldItems = await oldItemsTask;

        return await comparisonService.CompareAsync(newItems, oldItems, keySelector, dtoSelector, cancellationToken);
    }

    private async Task SendChangesSafely<T>(DifferenceList<T> difference, CancellationToken cancellationToken) where T : IDto
    {
        try
        {
            await hookClient.SendChangesAsync(difference, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send changes for type {Type}: {Message}", typeof(T).Name, ex.Message);
        }
    }
}