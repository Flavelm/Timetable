using Lesson.Mapper;

namespace Lesson.Model;

public class WeekModel : IKeyable
{
    public TimetableType Type => TimetableType.Week;
    public Guid? Id { get; private set; }
    public DateOnly StartWeek { get; init; }
    public DateOnly EndWeek { get; init; }
        
    public void ComputeId() =>
        Id ??= new Hash.Week(new WeekMapper().Convert(this)).ComputeKey();
}