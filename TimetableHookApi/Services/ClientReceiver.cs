using TimetableHookApi.Client;
using TimetableHookApi.Client.Filter;
using TimetableHookApi.Models.Timetable;

namespace TimetableHookApi.Services;

public class ClientReceiver(IServiceScopeFactory scopeFactory) : IChangeTrackerReceiver
{
    public async Task<IEnumerable<T>> ReceiveAsync<T>(IClientFilter filter, CancellationToken cancellationToken)
    {
        using var sp = scopeFactory.CreateScope();
        var client = sp.ServiceProvider.GetRequiredService<ITimetableClient>();
        Type ofT = typeof(T);
        if (ofT.IsAssignableTo(typeof(LessonModel)) && filter is TimetableClientFilter typedFilter)
            return (await client.ReceiveTimetableBy(typedFilter, cancellationToken)).Select(LessonModel.FromDto).OfType<T>();
        if (ofT.IsAssignableTo(typeof(GroupModel)))
            return (await client.ReceiveGroups(cancellationToken)).Select(GroupModel.FromDto).OfType<T>();
        if (ofT.IsAssignableTo(typeof(RoomModel)))
            return (await client.ReceiveRooms(cancellationToken)).Select(RoomModel.FromDto).OfType<T>();
        if (ofT.IsAssignableTo(typeof(TeacherModel)))
            return (await client.ReceiveTeachers(cancellationToken)).Select(TeacherModel.FromDto).OfType<T>();
        if (ofT.IsAssignableTo(typeof(WeekModel)))
            return (await client.ReceiveWeeks(cancellationToken)).Select(WeekModel.FromDto).OfType<T>();
        
        return await client.ReceiveBy<T>(filter, cancellationToken);
    }
}